# X2 from the opening copy to the end of the first demo

On the USA cartridge, the first demonstration uses **stage 00, checkpoint
two**. From frame 5684 through 11560 there
are 5,877 video frames and 5,833 input calls.
The 44 frames without a new call preserve the dispatch
index, logical input state, count, cursor and saved seed. Use the reader
counter to align input. A frame number alone will drift. See the
[list of gaps](x2-playback.json) and [reader study](x2.md).

| Frame or inclusive range | Zero-based `$00:8E21` visit | Observed event |
| --- | ---: | --- |
| 5383 | before | `$00:8C2C` starts the copy with clock 228 and seed `$0EFB` |
| 5432–5434 | 0 | Initialization sets the checkpoint to two |
| 5435–5509 | 1 | `$00:8E98` loads the seed, camera top ends at −256 |
| 5510–5517 | 2–9 | Eight camera steps bring the top to zero |
| 5518 | 10 | The player appears at (7304, 0) |
| 5519–5683 | 11–175 | READY sequence leaves phase four and `$1F39 = 1` |
| 5684 | 176 | First `$00:E28B`. The reader sets the clock and saves `$8EEE` |
| 5809 | 301 | Player (7304, 736), camera (7168, 544), seed `$B261` |
| 11560 | 6008 | Last call returns with state four and cursor 622 |
| 11561 | 6009 | `$00:9015` starts at clock 38. `$00:902E` sees 40 and 2 HP |
| 11573 | no new visit | Brightness shadow eight, no further reader calls |

## What the CPU comparison measures

[The setup control](../../../tools/parity/test_x2_demo_route.py)
uses the measured clock, seed, residual count, old seed and saved camera
word from the entry callback. It compares the last frame-end sample of
each visit through 301. All 6,718 checks agree after
excluding the inherited fields until their first replacement. The
external video clock, selector, worker states and brightness are outside
this comparison. Graphics work and queue draining use controlled inputs.

The [reader](../native-code/x2/x2-shared-008fdb.md) is executed from
the project image across the whole stream. The comparison checks
122,483 values at entry and return, excluding the first
inputs and the 5,832 subsequent seeds provided by
gameplay. These are separate tests and their totals overlap.

On the final visit the caller enters `$00:E28B` with clock 37, seed
`$213D`, cursor 620 and count one. At `$00:8F9A` the saved seed is
restored. At `$00:8FCE` it has already changed to `$AC9A` and the
clock is 38. The independent two-pass control checks 26
more values with empty actor pools and external player, camera, map and
OAM work omitted. It predicts the second increment pair even without a
reader on visit 6009. Frame-end brightness drops every other frame for
the 13 recorded exit samples.

## Repeat with the project X2 revision

Two private BizHawk 2.11 Linux processes started the cartridge on
BSNESv115+ with CX4, Lua 5.4, muted audio, a 100% throttled clock and
zero frame skip. Neither injected any controller input. Each used its
own Xvfb display with MIT-SHM disabled. A continuous run and a second
run paused before each sample agreed on all 6,191 images
(PNG and decoded RGBA), 29,523 bus callbacks and one hash
per frame for WRAM, VRAM, CGRAM, OAM and APURAM. The normal and paused
logs contain 2 and 2 X11 BadMatch warnings, respectively.
Waterbox hash warnings total 0. This checks repeatability on
one core. No full XSharp scene was compared.

Run from the repository root with Python and Pillow. Use a new private
directory outside Git. Replace `--capture` with `--write` on an existing
capture to regenerate the public report. For the optional regression,
set `XSHARP_TEST_X2_TITLE_PAIR` to this directory.

```sh
p=tools/parity/linux_x2_attract.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Keep all ROMs, firmware, states, inputs, images and raw logs private.
