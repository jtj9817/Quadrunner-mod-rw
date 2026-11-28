# Plan 0013: GitHub release presentation

## Goal

A polished GitHub landing page for the v0.2.0 release: demo GIFs recorded from the existing scenarios, a banner made from the mod's own artwork, and a README rewritten as a landing page. Presentation only: gameplay code, Defs, balance and the scenarios' assertions stay unchanged.

## Decisions

| Area | Decision |
| --- | --- |
| Demo mode | A hook in `Scenario.cs`/`AutoTest.cs`, active only when `QR_DEMO_SPEED` is set: UI hidden, unpaused scenarios held at that speed (their own capture pauses kept), a smoothed follow camera on the scenario's spawned tracked pawns and corpses (no closer than `QR_DEMO_ZOOM`), 10:00 in clear weather, no plant sway or screen shake (user, 2026-11-28). |
| Reloads in demos | Demo runs use live mode (`testSaveLoad: false`, as the in-game Run all does), so GIFs show no loading screen. Save/load stays covered by ordinary autotest runs (user, 2026-11-28). |
| Recorder | Port `tools/record-demo.sh` from rimworld-modding-center with Quadrunner's `QR_` variable names instead of migrating the whole toolkit to `MOD_*` (2026-11-28). |
| Demos | All 11 proposed: Haul and clean (hero), Ride and dismount, Carry home, Hose: broad spray footprint, Rescue animation, Mass-casualty raid, Medirunner firefighting, Combat animation, Tier 4 weapon demo, Tier 4 tear gas and smoke cluster, Stable auto rebuild (user, 2026-11-28). |
| License | MIT, for code and art; a `LICENSE` file replaces the README's "no open-source license" statement (user, 2026-11-28). |
| Package contents | `dist/Quadrunner` also ships `README.md`, `LICENSE`, `docs/banner.png` and `docs/demos/*.gif`, so the README renders fully inside the packaged mod (user, 2026-11-28). |

## Targets

### P1: Demo GIFs

- [x] Demo-mode hook built with zero warnings; ordinary runs unaffected (no `QR_DEMO_SPEED`)
- [x] Each approved scenario recorded with `tools/record-demo.sh`, its run PASS, frames inspected, under about 8 MB (10 of 11 in the README; Stable auto rebuild passed but shows no visible change, so it is parked pending the user; triage is 8.4 MB; runs in `docs/test-runs.md`, 2026-11-28)

### P2: Artwork and README

- [x] `Art/Docs/banner.svg` exported to `docs/banner.png` (about 1280×400), derived only from the mod's own art
- [x] README rewritten as a landing page; every number traced to Defs or C#; every link, anchor and image path resolves
- [x] `tools/package.sh` ships README, LICENSE and the README images; lint clean (`38e568a.20261128T232326Z`, 0 problems, 0 warnings; no pkg-run, by request)

## Open questions

- **Stable auto rebuild demo:** the scenario passes, but the rebuilt dog appears docked, so the clip shows no visible change. Drop it, or record a different shot?
