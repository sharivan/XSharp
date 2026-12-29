# B72 • Isolating the Kuwanger follow controller

The [archived Iceless capture](../iceless/README.md) covers 418
inputs from a checkpoint 1 save state in stage 07. Its 419 low-WRAM
samples came from BSNESv115+ with X1 USA **Rev 1**, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`.
The [target CPU check](../../../tools/parity/test_x1_iceless_camera.py)
uses X1 USA **1.0**, SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`.
The archive supplies observed positions. All instruction addresses
below belong to the target. The test checks the archived identity,
scene length and hash before using the observations.

## What this interval tests

| Quantity | Start | End |
|---|---:|---:|
| X, in 1/256 pixel | 440468 | 417224 |
| Y, in 1/256 pixel | 284670 | 220966 |
| Left scroll in pixels | 1536 | 1501 |
| Top scroll in pixels | 991 | 765 |

Every gameplay counter advances once. The camera stays in phase 2
with no pulse. Both requested and effective limits remain
1280–1536 horizontally and 0–2560 vertically. All 419 samples
retain the 96–128 vertical band and the 128 horizontal target.
Consequently this interval tests following inside one region.
The [region boundary checks](../native-x1-kuwanger-locks/README.md)
exercise the event operations separately.

After the initial alignment the CPU receives only each observed
player position and the preceding integer position. It runs
[$80:DDF1](../native-code/x1/x1-camera-scroll.md) through publication
at $80:DE28. The optional foreground transfer at $80:B5E6 is skipped
and counted. All 418 resulting origins, previous origins, publication
words, effective limits and requests agree with the history. The
horizontal clip preserves the supplied player position throughout.

Horizontal scrolling first changes on input 95 and vertical scrolling
on 113. The horizontal origin moves on 86 visits and the vertical on
69, including 63 simultaneous changes. In total 92 updates move at
least one axis.

## Managed control

The [managed test](../../../tools/parity/test_x1_iceless_camera_managed.py)
uses the strict X1 player fixture and `Camera.PostThink` at
`999a448e642383ac27becbd99b747a622864db12`. Only the controller
runs. Each of three independent starts preserves its own camera
history. Supplying the exact positions or flooring them to whole
pixels reproduces the observed sequence. A negative control gives
the camera the preceding position instead. It reproduces the
preceding scroll and misses all 92 moving updates, starting at 95.

This is a comparison conditioned on known player positions. The
[existing replay runner](../../../tools/parity/run_x1_validated_replay.py)
covers playback from inputs. Neither procedure establishes the
positions in the two separate before and after clips. The probes
here do not run player physics, rendering or a Rev 1 emulator.

## Reproduction

Use the approved USA 1.0 image in `XSHARP_TEST_ROM_X1` and
the [matching local build](../native-field-controls/README.md) in
`XSHARP_TEST_CLOCK_BUILD`. The historical consistency check needs
only the existing compressed scene and metadata.

```sh
python tools/parity/test_x1_iceless_camera.py
python tools/parity/test_x1_iceless_camera_managed.py
```
