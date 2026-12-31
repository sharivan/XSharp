# B404 · Select the rematch stage before the first graphics job

[Early observer](../../../tools/parity/linux_x2_gator_entry.py) ·
[Checks](../../../tools/parity/test_linux_x2_gator_entry.py) ·
[Report](b404-gator-entry.json) · [Late control](b404-gator-flash.md)

The [shaft investigation](b275-sigma-shaft-video.md) showed why two
identical recordings can still use the wrong scenery. Here the stage
selector is read at $00:9761 on display 1100. At $00:9769 the accumulator
already contains $011C. The first $00:979A comes on display 1119.
Selecting stage 12 at $00:979A in the older route missed this job.

On X2 USA, descriptor $1C requests resource $6C. The CPU replay produces
the $1100 word destination and 12,288 bytes from the $7F:0000 buffer.
Every byte agrees with VRAM at displays 1310, 2600 and 2761, including
the hub and the Gator room. The controlled teleport selector and the
one-HP setup are the same as in the earlier experiment. After reloading
the state, both replays send the same scripted jump and shot inputs.

| Observation | Before preload | Late selection |
| --- | ---: | ---: |
| Saved display | 2545 | 2575 |
| Display range | 2546–3390 | 2576–3420 |
| First change in working memory | 2627 | 2657 |
| First change in CGRAM | 2629 | 2659 |
| First two white displays | 2731–2732 | 2761–2762 |
| Last restoration in CGRAM | 3324 | 3354 |
| Pixels affected by masking BG3 | 2,162,543 | 2,157,795 |

All 845 native RGB24 images and the five memory-domain logs agree between
the new normal and paused replays. Hiding BG3 changes pixels inside the
oil on every display. The old RGB24 digest and the old BG3 footprint both
fail this capture. Keep the early recording as the visual reference.
The two experiments use their own counters. There is no alignment search.

The independent interrupt replay confirms 169 full transfers and 130
changes to colors 1–3. The 131 ordered color runs agree with the 521-step
CPU calculation. There are 695 non-base displays. Five updates take one
display to reach CGRAM, 112 take two and 13 take three. This preserves
the previous palette finding. The observation concerns the original
and does not establish the elapsed timing of an XSharp fight.

## Reproduction

Use the isolated project launcher through
`python -B tools/parity/linux_x2_gator_entry.py PRIVATE --emulator EMU --rom ROM --cx4 CX4`
with a new private directory. BizHawk 2.11 uses BSNESv115+, muted audio,
100% clock throttle and no frame skipping. All five processes logged two
X11 BadMatch events each and no Waterbox hash mismatch. Rerun with just
the private path to check the report. Use `--write` for regeneration.
Set `XSHARP_TEST_B404_ENTRY` to the same directory for the live test.
Keep all states, frames and logs outside both repositories.
