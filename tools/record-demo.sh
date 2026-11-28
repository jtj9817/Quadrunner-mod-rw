#!/usr/bin/env bash
# Record one scenario of the test instance as a demo GIF (e.g. for the mod's README, docs/demos/).
# Starts a fresh instance with QR_DEMO_SPEED / QR_DEMO_ZOOM in its environment (demo mode: hide the UI, follow the
# scenario's pawns, play at that speed, 10:00 in clear weather, live mode without save/reload steps), captures its
# private Xvfb display with ffmpeg from the scenario's `SCENARIO <name>: start` log line to its verdict, then encodes
# a palette-optimized GIF with a caption bar. Ported from rimworld-modding-center with Quadrunner's QR_ variable names
# (QR_SCREEN, QR_RENDER_THREADS); the game side is Scenario.DemoSpeed and AutoTest.DemoDaylight.
# Only ever captures the test instance's own Xvfb display, never the user's desktop.
set -euo pipefail
source "$(dirname "$0")/env.sh"

usage() {
  cat <<'EOF'
usage: record-demo.sh "<exact scenario name>" <out.gif> ["caption"]

  Records the scenario on the test instance (demo mode) and writes <out.gif>. The raw capture stays in
  .devlog/demos/. Each recording starts a fresh instance (new quicktest map), so no fire, scorch or leftover
  from an earlier run shows up in the GIF.

environment (defaults):
  DEMO_SPEED=Normal        game speed during the scenario (Normal, Fast, Superfast); passed to the game as
                           QR_DEMO_SPEED, which Scenario.cs reads
  DEMO_ZOOM=14             camera root size (smaller is closer); passed as QR_DEMO_ZOOM
  DEMO_MAXZOOM=           widest camera root size (empty: twice DEMO_ZOOM); subjects beyond it leave the shot
  DEMO_SCREEN=1280x720     test instance window while recording (as QR_SCREEN); Unity renders 1280x720 here
                           whatever the window size, so a smaller screen captures only the view's top-left corner
  DEMO_RENDER_THREADS=16   llvmpipe threads while recording (as QR_RENDER_THREADS)
  DEMO_SPEEDUP=1           playback speed-up of the GIF (e.g. 2 doubles the speed)
  DEMO_SKIP=0              seconds of the capture to drop from the start
  DEMO_MAX=                cap the GIF at this many seconds (after speed-up); empty: whole scenario
  DEMO_FPS=12  DEMO_WIDTH=800  GIF frame rate and width
  DEMO_FONT=…/DejaVuSans-Bold.ttf  caption font
  DEMO_REENCODE=1          don't record: encode the last raw capture of the scenario again (new trim, speed, caption)
EOF
}
[[ "${1:-}" == -h* || "${1:-}" == --help ]] && { usage; exit 0; }
(( $# >= 2 )) || { usage >&2; exit 1; }

name="$1" out="$2" caption="${3:-}"
export QR_DEMO_SPEED="${DEMO_SPEED:-Normal}" QR_DEMO_ZOOM="${DEMO_ZOOM:-14}" QR_DEMO_MAXZOOM="${DEMO_MAXZOOM:-}"
export QR_SCREEN="${DEMO_SCREEN:-1280x720}" QR_RENDER_THREADS="${DEMO_RENDER_THREADS:-16}"
speedup="${DEMO_SPEEDUP:-1}" skip="${DEMO_SKIP:-0}" max="${DEMO_MAX:-}" fps="${DEMO_FPS:-12}" width="${DEMO_WIDTH:-800}"
font="${DEMO_FONT:-/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf}"
for t in ffmpeg ffprobe xdotool; do command -v "$t" >/dev/null || die "$t is not installed"; done

mkdir -p "$DEVLOG/demos"
slug="$(tr 'A-Z ' 'a-z-' <<< "$name" | tr -cd 'a-z0-9-')"
raw="$DEVLOG/demos/$slug.mkv"

if [[ -z "${DEMO_REENCODE:-}" ]]; then
# A fresh map every time: earlier scenarios leave burned ground and corpses behind.
"$HERE/autotest.py" stop >/dev/null || true
"$HERE/autotest.py" start
pid="$(test_pid)"
[[ -n "$pid" ]] || die "the test instance didn't start"
display="$(tr '\0' '\n' < "/proc/$pid/environ" | sed -n 's/^DISPLAY=//p')"
[[ -n "$display" ]] || die "no DISPLAY in the test instance's environment"
# Park the (invisible) pointer mid-window so it never triggers edge scrolling.
DISPLAY="$display" xdotool mousemove $(( ${QR_SCREEN%x*} / 2 )) $(( ${QR_SCREEN#*x} / 2 ))
offset="$(stat -c %s "$RW_LOG")"

"$HERE/autotest.py" run --no-build "$name" > "$DEVLOG/demos/$slug.run.log" 2>&1 &
run_pid=$!
# Start capturing on the scenario's start line.
until tail -c +"$((offset + 1))" "$RW_LOG" | grep -qF "SCENARIO $name: start"; do
  kill -0 "$run_pid" 2>/dev/null || { cat "$DEVLOG/demos/$slug.run.log"; die "the run ended before '$name' started"; }
  sleep 0.2
done
ffmpeg -hide_banner -loglevel error -y -f x11grab -draw_mouse 0 -framerate 30 -video_size "$QR_SCREEN" -i "$display" \
  -c:v libx264rgb -preset ultrafast -qp 0 "$raw" < /dev/null &
ff_pid=$!
wait "$run_pid" && status=0 || status=$?
sleep 0.3   # Quadrunner destroys a scenario's things at its verdict: no end state worth keeping
kill -INT "$ff_pid"; wait "$ff_pid" || true
cat "$DEVLOG/demos/$slug.run.log"
(( status == 0 )) || echo "warning: the run exited $status; check the verdict above before using the GIF" >&2
fi
[[ -f "$raw" ]] || die "no raw capture at $raw"

# Caption bar on top, then a two-pass palette for a small, clean GIF.
filters="setpts=PTS/$speedup,fps=$fps,scale=$width:-2:flags=lanczos"
if [[ -n "$caption" ]]; then
  esc="$(sed -e 's/\\/\\\\/g' -e "s/'/\\\\'/g" -e 's/:/\\:/g' -e 's/%/\\%/g' <<< "$caption")"
  filters+=",drawbox=x=0:y=0:w=iw:h=34:color=black@0.6:t=fill"
  filters+=",drawtext=fontfile=$font:text='$esc':fontcolor=white:fontsize=18:x=12:y=8"
fi
trim=(-ss "$skip"); [[ -n "$max" ]] && trim+=(-t "$(awk "BEGIN { print $max * $speedup }")")
ffmpeg -hide_banner -loglevel error -y "${trim[@]}" -i "$raw" \
  -vf "$filters,split[a][b];[a]palettegen=max_colors=192:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle" \
  -loop 0 "$out"
echo "$out ($(du -h "$out" | cut -f1), $(ffprobe -v error -show_entries format=duration -of csv=p=0 "$out") s)"
