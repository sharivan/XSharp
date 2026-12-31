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

## Full-scene trace on Direct3D 9

On Windows, point `XSHARP_TEST_GRAPHICS_HOST` at a complete built
LevelSandbox directory. Run this in the repository root with the same
driver and adapter as the affected installation.

```powershell
$env:XSHARP_TEST_CRAWFISH_TRACE = Join-Path $env:TEMP 'XSharp-Crawfish'
try {
    ./tools/Test-Regressions.ps1 -TestProject XSharp.Render.Tests -TestFilter 'FullyQualifiedName~Dx9CrawfishTraceTests'
} finally {
    Remove-Item Env:XSHARP_TEST_CRAWFISH_TRACE
}
```

The opt-in run creates two CSV files with unique names in that directory.
The shader and forced readback paths run separately in fresh hosts with
output muted from construction. Both use a 1024 by 896 target, X2 with
all four armor parts, and the full X3 stage. The script places X in the
room, waits for the receiver to activate, warms up for 30 frames, then
samples 60 stationary frames and 410 visits after calling `Break()`.
The automatic walk, explosions, camera movement, palette effects,
layers and HUD run normally. No frame capture is added to this interval.

Each row contains the controller visit, frame number, phase, five-bit
white level, camera X, elapsed milliseconds around `RunSingleFrame`,
milliseconds inside `Present`, successful presents, white shader draws
and pass readbacks. A blank level means no flash. The numbers in
`present_ms` are included in `frame_ms`. These are elapsed times on the
calling thread with vertical sync disabled. They include any driver waits
and do not measure GPU execution time or the refresh rate of the display.
The test runs without the normal game loop's frame limiter.

Compare the median, p95, p99, maximum and count above the 60 Hz budget for
the baseline, sequence and flash under the same load. A trace with a lost
present, missed visit or unexpected fallback fails validation. No timing
threshold determines pass or fail. The portable `CrawfishTraceTests`
exercise both routes with a simulated graphics device at 256 by 224.
They verify all 470 visits and 393 flash levels, including the transfer
and the final removal, plus the CSV structure and percentile arithmetic.
The portable tests do not substitute for measurements on Windows.
