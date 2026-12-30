# B168 · Core color bounds and the collision rectangle

This companion to [the shot controls](b168-quartz-contact.md) checks
alignment in the private `ca446c28` Magna Quartz object bank. On a
stationary, eligible ordinary shot, **a bullet centered on any sampled
red-dominant pixel reaches the inset**, including under the stricter
managed edge test. A miss near the edge can still happen when the
bullet is tangent, before contact becomes eligible, or after a drone
has changed its state.

The [alignment control](../../../tools/parity/test_x2_quartz_alignment.py)
uses the compiled `NativeObjectArt.ReadGroup` and first palette selected
by `MagnaQuartz.Precache`. It considers the three normal frames and the
additional reaction frame. It counts a nontransparent sample as
red-dominant if its red component exceeds both its green and its blue
component. This classification excludes neutral highlights and does
not identify every part of the crystal by appearance.

The origin is (2992,908). Relative bounds below include both endpoints.
The shot receiver remains dx=−10..10, dy=−16..8 for either direction.
The mirror control maps a pixel column x to −1−x, reflecting the pixel's
unit interval about the draw origin with zero offset and unit scale.
The synthetic mirror tests the opposite facing independently of whether
the actor chooses it during play.

| Pose | Red count | dx | Mirrored dx | dy | Inside inset, normal / mirrored |
| --- | ---: | --- | --- | --- | --- |
| 0 | 111 | −13..8 | −9..12 | −18..9 | 76 / 83 |
| 1 | 83 | −13..8 | −9..12 | −18..9 | 56 / 60 |
| 2 | 59 | −11..8 | −9..10 | −18..9 | 42 / 43 |
| 3 | 63 | −9..9 | −10..8 | −19..8 | 53 / 53 |

A point sample may lie up to three pixels beyond one receiver edge on
either axis. The ordinary shot adds four pixels on each axis.
Consequently all sampled centers lie strictly inside the combined
limits dx=−14..14, dy=−20..12. The discrepancy at exact tangency from
the shot study remains. This check does not determine where a shot
was in the user's screenshot, whether a receiver had priority, which
phase was active, or which pixels survived final background composition.

Use the private test assemblies and symbols in XSHARP_TEST_CA_BUILD
and the locally produced `MagnaQuartz.bin` in
XSHARP_TEST_X2_QUARTZ_BANK. Only aggregate extents and counts leave
the control process.

```sh
cd tools/parity
python -m unittest -v test_x2_quartz_alignment
```

The second projection with the private actor banks passed all ten
Magna Quartz fixture cases, including both values of `mounted` in
`MagnaQuartzDrawsAndTakesDamageAtTheMovingCore`. The projection without
banks had stopped before firing in those two cases. To run the full
fixture set, point XSHARP_TEST_CA_BUILD at the assembly folder of the
bank-enabled build.

```sh
dotnet vstest "$XSHARP_TEST_CA_BUILD/XSharp.Tests.dll" \
    --TestCaseFilter:FullyQualifiedName~MagnaQuartz --ResultsDirectory:"${TMPDIR:-/tmp}/quartz-results"
```
