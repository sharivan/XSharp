# X3 submarine color passes

The [stage $06 receiver](native-code/x3/x3-actor-2a.md) runs the flash at
$07:EF10..EFAF. Visits 17 through 409 add a uniform five-bit amount.
TM is $13, CGWSEL is zero and CGADSUB is $37. BG3 is absent on the
main screen. The backdrop, BG1, BG2 and OBJ palettes 4 through 7 can
use this operation. X, small explosions and the HUD retain their colors.

## Rendering contract

On an opaque backdrop, transform one sample and clear the current stage
target. For each selected transparent layer, convert premultiplied channels
back to straight RGB, truncate to five bits, add the level, saturate at 31
and replicate the top three bits. A transparent sample stays transparent.
Level zero still quantizes RGB. The shader and the portable path leave the
alpha and the order of passes intact. No second fade is applied.

A Direct3D 9 pass now samples the existing texture on the device. The
render target is detached before sampling it and the sampler is released
before the next pass. The portable path uses packed vectors for opaque
and transparent runs, with scalar conversion for fractional coverage and
the tail. Other register combinations keep the window and subscreen
implementation.

## Checks

* `SnesWindowColorTests` compares the two CPU paths at all 32 levels, for
  all byte pairs of alpha and one channel, with and without premultiplication.
  The reference enables an unused BG4 window. Repeat with
  `DOTNET_EnableHWIntrinsic=0` for the scalar path.
* `CrawfishFlashClearsTheBackdropAndKeepsSupportedPassesOnTheDevice`
  breaks the receiver in the packaged level and checks the clear, pass
  submission and number of readbacks with and without the capability.
  `CrawfishControlUnitCoversTheTransferAndRestoresOnlyTheDestinationCells`
  checks the 410 simulation updates. The corresponding ROM test is
  [test_x3_crawfish_control.py](../../tools/parity/test_x3_crawfish_control.py).
* On Windows with the graphics host, `CrawfishFixedWhiteMatchesSoftwareWithoutPassReadback`
  freezes one presentation and checks the entire stage surface against
  the CPU path at six levels. The test counts the pass reads separately
  from its own final capture. This device test has not run on the Linux host.

## Local measurements

One .NET 9 Release microbenchmark measured filling or copying a 1024 by
896 array and applying one color pass. Each input held 4 by 4 blocks of
the same source pixel. The object plane had about 5% opaque coverage.
Each median uses 50 iterations after warmup, with tiered compilation off.

| Pass | Previous median (ms) | Vector path (ms) |
| --- | ---: | ---: |
| Flat backdrop | 4.63 | 0.77 |
| Opaque map | 6.46 | 1.38 |
| Sparse objects | 1.41 | 1.03 |

These are individual buffer timings. The actual opaque backdrop now
bypasses that full buffer. Copies to and from the graphics device are
excluded. The packaged update test without a display showed no
repeatable peak at a particular visit. Machine load and the mocked
device affect its timing. No target frame rate is inferred from these
measurements. A frame-time trace on the target graphics driver remains
necessary to quantify the change in gameplay.
