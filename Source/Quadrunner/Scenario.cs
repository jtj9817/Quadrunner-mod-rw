using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Quadrunner
{
    /// <summary>
    /// A dev-mode test run (ported from Queen Bee): the setup spawns things, then the steps are checked in order every
    /// frame until all pass (PASS) or the tick timeout hits (FAIL), and the game pauses. Static and never saved, so it
    /// leaves nothing in save files and survives a <see cref="SaveAndReload"/> step: things are tracked by ThingID and
    /// looked up again with <see cref="ById"/>, because references from before a load are stale.
    /// </summary>
    public class Scenario
    {
        public const string SaveName = "QR_autotest";

        /// <summary>Ultrafast when true (the default), otherwise normal speed.</summary>
        public static bool fast = true;

        /// <summary>
        /// Demo capture (tools/record-demo.sh), off unless the game was started with QR_DEMO_SPEED (Normal, Fast or
        /// Superfast): the UI is hidden, an unpaused scenario plays at that speed and the camera follows its tracked
        /// pawns, no closer than QR_DEMO_ZOOM (default 14) and no wider than QR_DEMO_MAXZOOM (default twice that). Presentation only: steps count ticks, and a scenario's own
        /// pauses (for its captures) and framing while paused are left alone.
        /// </summary>
        public static readonly TimeSpeed? DemoSpeed =
            Enum.TryParse(Environment.GetEnvironmentVariable("QR_DEMO_SPEED") ?? "", out TimeSpeed demo) && demo != TimeSpeed.Paused
                ? demo : (TimeSpeed?)null;

        private static readonly float DemoZoom =
            float.TryParse(Environment.GetEnvironmentVariable("QR_DEMO_ZOOM") ?? "", System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float zoom) ? zoom : 14f;

        private static readonly float DemoMaxZoom = Mathf.Max(DemoZoom,
            float.TryParse(Environment.GetEnvironmentVariable("QR_DEMO_MAXZOOM") ?? "", System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float max) ? max : Mathf.Min(DemoZoom * 2f, 40f));

        // The demo camera's smoothed position and root size, and the shot it eases toward; null until it frames something.
        private static Vector3? demoPos;
        private static float demoSize;
        private static Vector3 demoGoal;
        private static float demoGoalSize;

        private static Scenario current;

        private static readonly HarmonyLib.AccessTools.FieldRef<Pawn_DraftController, AutoUndrafter> AutoUndrafterOf =
            HarmonyLib.AccessTools.FieldRefAccess<Pawn_DraftController, AutoUndrafter>("autoUndrafter");

        /// <summary>A scenario is running (Run all included, between its scenarios).</summary>
        public static bool Running => current != null;

        // Run all: the scenarios still to start and each one's verdict so far.
        private static readonly Queue<(string name, Action setUp)> runAllQueue = new Queue<(string, Action)>();
        private static readonly List<string> runAllVerdicts = new List<string>();
        private static Action<int, List<string>> runAllDone;
        private static bool runningAll;
        private static bool reloadSaves;

        private readonly string name;
        private readonly int timeoutTicks;
        private readonly List<(string label, Func<bool> done)> steps = new List<(string, Func<bool>)>();
        private readonly List<string> tracked = new List<string>();
        private readonly List<Action> cleanups = new List<Action>();
        private Func<string> summary;
        private int stepIndex;
        private int startTick;
        private float startRealtime;
        private int startFrame;
        private int stepStartTick;
        private bool prevNeverForceNormalSpeed;
        private bool prevStoryteller;

        public Scenario(string name, int timeoutTicks)
        {
            this.name = name;
            this.timeoutTicks = timeoutTicks;
        }

        private static int Now => Find.TickManager.TicksGame;

        /// <summary>The spawned thing with this ThingID on the current map, or a pawn held there (docked, carried), or null.</summary>
        public static Thing ById(string thingId) =>
            Find.CurrentMap?.listerThings.AllThings.FirstOrDefault(t => t.ThingID == thingId)
            ?? Find.CurrentMap?.mapPawns.AllPawns.FirstOrDefault(p => p.ThingID == thingId);

        /// <summary>Destroyed when the scenario ends, also after a reload.</summary>
        public T Track<T>(T thing) where T : Thing
        {
            tracked.Add(thing.ThingID);
            return thing;
        }

        /// <summary>Runs when the scenario ends, PASS or FAIL, after the tracked things are destroyed.</summary>
        public Scenario OnFinish(Action cleanup)
        {
            cleanups.Add(cleanup);
            return this;
        }

        /// <summary>Waits until <paramref name="done"/> returns true.</summary>
        public Scenario Expect(string label, Func<bool> done)
        {
            steps.Add((label, done));
            return this;
        }

        /// <summary>Runs <paramref name="action"/> once, then moves on in the same frame.</summary>
        public Scenario Do(string label, Action action) => Expect(label, () => { action(); return true; });

        public Scenario Wait(int ticks) => Expect($"wait {ticks} ticks", () => Now - stepStartTick >= ticks);

        /// <summary>Checks persistence in automated runs, or when explicitly requested; live scenarios keep the map.</summary>
        public Scenario SaveAndReload(bool always = false)
        {
            if (!reloadSaves && !always)
                return this;
            Game before = null;
            return Do("save and load", () =>
                {
                    before = Current.Game;
                    GameDataSaveLoader.SaveGame(SaveName);
                    GameDataSaveLoader.LoadGame(SaveName);
                })
                .Expect("loaded", () => Current.Game != before && AutoTest.MapReady)
                .Expect("resumed", Resume);
        }

        /// <summary>Appended to the PASS/FAIL line.</summary>
        public Scenario Summary(Func<string> summary)
        {
            this.summary = summary;
            return this;
        }

        /// <summary>Starts each scenario when the previous one ends, then calls <paramref name="done"/>.</summary>
        public static void RunAll(IEnumerable<(string name, Action setUp)> scenarios, bool testSaveLoad,
            Action<int, List<string>> done)
        {
            runningAll = false;
            runAllQueue.Clear();
            current?.Finish("aborted: Run all started");
            runAllVerdicts.Clear();
            reloadSaves = testSaveLoad;
            foreach ((string, Action) s in scenarios)
                runAllQueue.Enqueue(s);
            runAllDone = done;
            runningAll = true;
            QR.Log($"SCENARIO Run all: start, {runAllQueue.Count} scenarios ({(testSaveLoad ? "with save/load" : "live, no automatic reloads")})");
            StartNext();
        }

        /// <summary>Sets up the next queued scenario, skipping (as FAIL) any whose setup didn't start it.</summary>
        private static void StartNext()
        {
            while (runAllQueue.Count > 0)
            {
                (string name, Action setUp) = runAllQueue.Dequeue();
                try
                {
                    setUp();
                }
                catch (Exception e)
                {
                    QR.Error($"SCENARIO {name}: setup threw {e}");
                }
                if (current != null)
                    return;
                runAllVerdicts.Add($"{name} FAIL (didn't start)");
                AutoTest.Event("scenario", ("name", name), ("verdict", "FAIL"), ("detail", "didn't start"));
            }
            runningAll = false;
            reloadSaves = false;
            int passed = runAllVerdicts.Count(v => v.EndsWith(" PASS"));
            QR.Log($"SCENARIO Run all: {passed}/{runAllVerdicts.Count} PASS: {string.Join(", ", runAllVerdicts)}");
            Action<int, List<string>> done = runAllDone;
            runAllDone = null;
            done?.Invoke(passed, new List<string>(runAllVerdicts));
        }

        public void Start()
        {
            if (current != null && runningAll)
            {
                // Started by hand in the middle of Run all (Run all itself starts each one after the last finished).
                runningAll = false;
                runAllQueue.Clear();
                QR.Log("SCENARIO Run all: cancelled, a scenario was started by hand");
            }
            current?.Finish("aborted: another scenario started");
            current = this;
            startTick = stepStartTick = Now;
            startRealtime = UnityEngine.Time.realtimeSinceStartup;
            startFrame = UnityEngine.Time.frameCount;
            // Hostiles make vanilla force normal speed; this dev setting turns that off for the run.
            prevNeverForceNormalSpeed = DebugViewSettings.neverForceNormalSpeed;
            DebugViewSettings.neverForceNormalSpeed = true;
            // No incidents during a run: scenarios stage their own events, and a random one (a short circuit, a quest
            // whose pawns get discarded) would make results depend on luck.
            prevStoryteller = DebugSettings.enableStoryteller;
            DebugSettings.enableStoryteller = false;
            RefreshColonists();
            Resume();
            if (DemoSpeed != null)
            {
                Find.UIRoot.screenshotMode.Active = true;
                demoPos = null;
            }
            QR.Log($"SCENARIO {name}: start ({(DemoSpeed != null ? $"demo, {DemoSpeed}" : fast ? "Ultrafast" : "normal speed")}), {steps.Count} steps, timeout {timeoutTicks} ticks");
        }

        /// <summary>
        /// Every colonist starts a scenario fed, rested and unhurt: scenarios keep them drafted, so in a long Run all they
        /// would never eat or sleep, and malnutrition slowed later ones.
        /// </summary>
        private static void RefreshColonists()
        {
            foreach (Pawn p in Find.CurrentMap?.mapPawns.FreeColonistsSpawned ?? new List<Pawn>())
            {
                foreach (Need need in p.needs?.AllNeeds ?? new List<Need>())
                    need.CurLevelPercentage = 1f;
                foreach (Hediff h in p.health.hediffSet.hediffs.Where(h => h.def == HediffDefOf.Malnutrition
                             || h.def == HediffDefOf.BloodLoss || h is Hediff_Injury injury && !injury.IsPermanent()).ToList())
                    p.health.RemoveHediff(h);
            }
        }

        /// <summary>
        /// Sets the scenario speed; false while the game ignores it: the setter drops any value while
        /// <c>Game.PlayerHasControl</c> is false, as during a loaded game's fade-in, which left reloaded scenarios at Normal.
        /// </summary>
        public static bool Resume()
        {
            TimeSpeed speed = DemoSpeed ?? (fast ? TimeSpeed.Ultrafast : TimeSpeed.Normal);
            Find.TickManager.CurTimeSpeed = speed;
            return Find.TickManager.CurTimeSpeed == speed;
        }

        /// <summary>Called every frame by <see cref="AutoTest"/>; steps only run while a map is up.</summary>
        public static void Update()
        {
            if (current != null && AutoTest.MapReady)
                current.Check();
            if (DemoSpeed != null && current != null && AutoTest.MapReady)
                current.DemoCamera();
        }

        /// <summary>
        /// Demo mode only: while the game runs, holds it at <see cref="DemoSpeed"/> and eases the camera onto the
        /// scenario's spawned tracked pawns and corpses (stables when there are none). While paused it does nothing, so
        /// a capture's own framing stays, and the next unpaused frame continues from there.
        /// </summary>
        private void DemoCamera()
        {
            TickManager ticks = Find.TickManager;
            if (ticks.Paused)
            {
                demoPos = null;
                return;
            }
            if (ticks.CurTimeSpeed != DemoSpeed.Value)
                ticks.CurTimeSpeed = DemoSpeed.Value;
            List<Thing> things = tracked.Select(ById).Where(t => t != null && t.Spawned).ToList();
            List<Thing> subjects = things.Where(t => t is Pawn || t is Corpse).ToList();
            if (subjects.Count == 0)
                subjects = things.Where(t => t is Building_Stable).ToList();
            if (subjects.Count == 0)
                return;
            // The root size is half the view's height in cells; keep three cells to spare around the subjects.
            float aspect = (float)UI.screenWidth / Math.Max(1, UI.screenHeight);
            float minX = 0f, maxX = 0f, minZ = 0f, maxZ = 0f;
            float Need(Vector3 c) => Mathf.Max(Mathf.Max(maxZ - c.z, c.z - minZ) + 3f, Mathf.Max(maxX - c.x, c.x - minX) / aspect + 3f);
            // When they don't all fit within QR_DEMO_MAXZOOM, keep the subjects nearest the current shot (at first the
            // stable) that do, and let the others leave it: a far survey trip shouldn't shrink everything to specks.
            Vector3 anchor = demoPos != null ? demoGoal
                : things.OfType<Building_Stable>().FirstOrDefault()?.DrawPos ?? subjects[0].DrawPos;
            var kept = new List<Vector3>();
            foreach (Vector3 p in subjects.Select(t => t.DrawPos).OrderBy(p => (p.x - anchor.x) * (p.x - anchor.x) + (p.z - anchor.z) * (p.z - anchor.z)))
            {
                float x0 = minX, x1 = maxX, z0 = minZ, z1 = maxZ;
                minX = kept.Count == 0 ? p.x : Mathf.Min(minX, p.x);
                maxX = kept.Count == 0 ? p.x : Mathf.Max(maxX, p.x);
                minZ = kept.Count == 0 ? p.z : Mathf.Min(minZ, p.z);
                maxZ = kept.Count == 0 ? p.z : Mathf.Max(maxZ, p.z);
                if (kept.Count > 0 && Need(new Vector3((minX + maxX) / 2f, 0f, (minZ + maxZ) / 2f)) > DemoMaxZoom)
                {
                    (minX, maxX, minZ, maxZ) = (x0, x1, z0, z1);
                    continue;
                }
                kept.Add(p);
            }
            var center = new Vector3((minX + maxX) / 2f, 0f, (minZ + maxZ) / 2f);
            float fit = Mathf.Clamp(Need(center), DemoZoom, DemoMaxZoom);
            // A new shot only when a subject would leave the current one or it is far too wide: a still camera keeps
            // most pixels unchanged between frames, which keeps the GIF small.
            bool first = demoPos == null;
            if (first || Need(demoGoal) > demoGoalSize || fit < demoGoalSize * 0.6f)
            {
                demoGoal = center;
                demoGoalSize = Mathf.Min(fit * 1.15f, DemoMaxZoom);
            }
            if (first)
            {
                demoPos = demoGoal;
                demoSize = demoGoalSize;
            }
            else if ((demoPos.Value - demoGoal).sqrMagnitude > 0.0025f || Mathf.Abs(demoSize - demoGoalSize) > 0.05f)
            {
                // About a second to settle on the new shot.
                float k = 1f - Mathf.Exp(-3f * UnityEngine.Time.unscaledDeltaTime);
                demoPos = Vector3.Lerp(demoPos.Value, demoGoal, k);
                demoSize = Mathf.Lerp(demoSize, demoGoalSize, k);
            }
            else
                demoPos = demoGoal;
            // Every unpaused frame, so a scenario's own unpaused framing doesn't stick.
            Find.CameraDriver.SetRootPosAndSize(demoPos.Value, demoSize);
        }

        private void Check()
        {
            try
            {
                // Several steps can pass in the same frame; a load in progress stops the run until the map is back.
                while (stepIndex < steps.Count && AutoTest.MapReady && steps[stepIndex].done())
                {
                    QR.Log($"SCENARIO {name}: t={Now - startTick} step {stepIndex + 1}/{steps.Count} ok: {steps[stepIndex].label} (+{Now - stepStartTick}, {UnityEngine.Time.realtimeSinceStartup - startRealtime:F0} s)");
                    stepIndex++;
                    stepStartTick = Now;
                }
            }
            catch (Exception e)
            {
                Finish($"FAIL at step {stepIndex + 1}/{steps.Count} '{steps[stepIndex].label}': {e}");
                return;
            }
            if (!AutoTest.MapReady)
                return;
            // Vanilla undrafts a colonist after 10000 ticks of waiting with no hostile around; scenarios keep them
            // drafted so that only the dogs work.
            foreach (Pawn p in Find.CurrentMap.mapPawns.FreeColonistsSpawned)
                if (p.Drafted)
                    AutoUndrafterOf(p.drafter).Notify_Drafted();
            if (stepIndex == steps.Count)
                Finish($"PASS in {Now - startTick} ticks");
            else if (Now - startTick >= timeoutTicks)
                Finish($"FAIL at step {stepIndex + 1}/{steps.Count} '{steps[stepIndex].label}' after {Now - startTick} ticks");
        }

        private void Finish(string verdict)
        {
            string extra = summary != null ? $"; {summary()}" : "";
            // Wall time, to compare test-instance speed (map size, load beside the user's game); includes reloads.
            float secs = UnityEngine.Time.realtimeSinceStartup - startRealtime;
            extra += $"; {secs:F0} s, {(Now - startTick) / Math.Max(secs, 0.001f):F0} ticks/s, " +
                $"{(UnityEngine.Time.frameCount - startFrame) / Math.Max(secs, 0.001f):F0} fps, tick {Find.TickManager.MeanTickTime:F1} ms, " +
                $"{Find.TickManager.CurTimeSpeed} x{Find.TickManager.TickRateMultiplier}";
            QR.Log($"SCENARIO {name}: {verdict}{extra}");
            foreach (string id in tracked)
                ById(id)?.Destroy();
            foreach (Action cleanup in cleanups)
            {
                try
                {
                    cleanup();
                }
                catch (Exception e)
                {
                    QR.Error($"SCENARIO {name}: cleanup failed: {e}");
                }
            }
            DebugViewSettings.neverForceNormalSpeed = prevNeverForceNormalSpeed;
            DebugSettings.enableStoryteller = prevStoryteller;
            Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
            current = null;
            bool pass = verdict.StartsWith("PASS");
            AutoTest.Event("scenario", ("name", name), ("verdict", pass ? "PASS" : "FAIL"), ("detail", verdict + extra));
            if (runningAll)
            {
                runAllVerdicts.Add($"{name} {(pass ? "PASS" : "FAIL")}");
                StartNext();
            }
        }
    }
}
