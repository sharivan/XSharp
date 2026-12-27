# X1 from title copy to the next title task

The first demonstration plays stage 03 on the project's USA revision.
The reader advances on **8,976 of 9,587 active video frames**.
Snes9x exposes WRAM and VRAM at the end of each frame here. An execution
callback pilot gave no instruction visits. Reader counts here are
inferred from state, cursor, remaining time and logic clock. They are
less direct than the bus observations in [X2](x2-playback.md) and
[X3](exit.md).

## Separate the clocks

| Video frame | Observation |
| --- | --- |
| 8577 | First sample with index six, stage three and the copied header. The reader state still holds $55 |
| 8604 | Reader state cleared. The duration and saved seed still hold the old values |
| 8658–8666 | Loader endpoint followed by eight camera steps |
| 8667 | The $70 worker has already run. Brightness at $B3 is two |
| 8668 | First accepted input. The life display has converted $A0 to 32 HP |
| 8693, 8695 | Brightness reaches 15, then the light worker retires |
| 12191–12375 | Fire Wave adds 93 rising edges after the reader |
| 14678 | Second approach advances the checkpoint from zero to one |
| 16514–16549 | Longest stretch with unchanged reader fields, 36 frames |
| 18254 | State four, cursor 1818, clock 33 and all input words clear |
| 18255 | Phase zero and clock 34. The first brightness decrease leaves 14 |
| 18283, 18285, 18287 | Zero, then forced blank, then title index two |

The byte at `$B3` controls display brightness. The word at `$B4`
holds the horizontal BG1 scroll, still 1922 at the end. Separate the
[slot installer and shadows](../native-code/x1/x1-shared-80891b.md)
from the worker's first chance to run. The
[CPU test](../../../tools/parity/test_x1_attract_edges.py) compares
426 fields across 13 setup points, then
58 values across 29 light visits. Its inputs include
seed $52EF, logic clock 97 and a residue of $55. It supplies the loader
completions. At `$81:8246` it stops before the device access. A separate
orientation store and HUD pass produce the first displayed state.

After setup, a new cursor or a changed countdown agrees with a one-step
logic clock advance. The cursor catches 64 changes with equal durations.
The 611 holds form 399 runs. All nine tracked fields agree for
each inferred visit and each hold, including the adjustments below.
Within-frame writes are predictions from the CPU tests. End-of-frame
agreement alone cannot exclude an unobserved intermediate change.

## One held button and two independent counters

Run the [reader](../native-code/x1/x1-shared-80e3df.md), then the
[Fire Wave repeat logic](../native-code/x1/x1-shared-819fd7.md), then
charge, then a separate post-contact health pickup. The test supplies
weapon eight, 30 HP, action four at the pickup and the starting reader
position. `$81:9FF7` sets bit six of the high edge byte on every other
visit from 12191 through 12375. The charge state reaches three at 12218,
two at 12297 and one at 12375. The pickup keeps `$1F18` active from
12275 through 12283. HP rises at 12279 and 12283. The nine held charge
updates leave repetition active. Removing that hold moves the last
charge change to 12366 and yields 88 extra edges.
The 3,030 checks on 202 consecutive frames agree. Either pickup
size reaches the cap here, so these values do not identify its size.

## A checkpoint can leave and return

[Event 152](../native-code/x1/x1-event-0b.md) at `$85:8E9F` is type
two, ID $0B, parameter one, at (8016, 1392). It claims `$FCFA` and
uses `$1D28` on both approaches. The first admission is frame 13716,
with the mode set one frame later. The retreat to camera X 7695 at
14007 releases it without saving. Re-entry at 14602 arms it again at
14603. The checkpoint changes as player X moves from 8014 to 8018.
The equality case at 8016 is a separate CPU test. The two intervals
occupy 367 frames. Supplying sampled camera and player positions,
with two earlier events taking the first two slots, gives 40 matching
fields at 8 boundaries.

## Ending seed and fade

The [last input](../native-code/x1/x1-shared-809126.md) starts at
clock 32 with 31 HP and seed `$EB84`. The CPU reader restores
`$52EF`. After `$84:9086` the value is already `$F8E7`,
which is the seed observed at frame end. The release test supplies
the last state, runs a separate interrupt prefix for `$1E08` and
omits gameplay and camera callbacks. It checks 42 fields at three
points and 62 more over 31 scheduler visits. The changes of
player Y from 2410 to 2415 and 2416 are recorded separately.

## Reproduction

BizHawk 2.11 for Linux, Snes9x, Lua 5.4 and a separate Xvfb display per
process with MIT-SHM disabled. Audio was muted, speed 100% and frame
skip zero. Each of the two windows ran once continuously and once with
a pause at each frame. The 12,360 pairs agree on the selected fields,
WRAM and VRAM hashes, PNG bytes and decoded RGBA pixels. Of these,
2,641 overlap and also agree across windows. The four processes
reported 8 X11 BadMatch warnings in total and
0 Waterbox hash warnings. This
uses a cold boot. No Rev 1 recording or full XSharp scene was used.

Use Python with Pillow and two new directories outside Git. Omit
`--capture` to check existing results. Use `--write` to regenerate
the [aggregate](x1-playback.json) and this guide. Set `XSHARP_TEST_X1_TITLE_PAIR`
and `XSHARP_TEST_X1_MARKER_PAIR` to run the optional private regression.

```sh
p=tools/parity/linux_x1_attract.py
python -B "$p" --output "$MAIN" --marker "$DETAIL" --capture --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X1"
python -B "$p" --output "$MAIN" --marker "$DETAIL"
```

Keep the cartridge, raw logs and all images private.
