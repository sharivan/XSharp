# Overdrive Ostrich, arena transfer and retry

B85 and B89, X2 USA stage 07. The rocket and checkpoint three both load
all eight lower palette rows, then replace rows one and six. Applying
only the second request to the incoming bank produces a different result.

Run the [CPU tests](../../../tools/parity/test_x2_ostrich_transfer.py)
with the approved local image in `XSHARP_TEST_ROM_X2`.

```sh
python tools/parity/test_x2_ostrich_transfer.py
```

## From the silo to the arena

Checkpoint two starts with object, background and palette selectors
9, 0 and 4. The test admits each listed marker on one side, then moves
the player one pixel across it. Each visit runs the original event
service. The palette and request counter persist between markers.

| Marker | Location | Crossing | Selector |
|---|---|---|---:|
| 94 | $29:EFAB | X 5887 to 5888 | 5 |
| 123 | $29:F08A | X 7423 to 7424 | 6 |
| 127 | $29:F0A8 | Y 4864 to 4863 | 7 |

The two transfer controls use the bank after marker 123 and after marker
127. Start the rocket at the [post-braking state](../native-code/x2/x2-shared-01cc61.md).
On white-phase visit 64, [the actor](../native-code/x2/x2-shared-01cc88.md)
writes checkpoint one at $01:CC83. The next instructions run both calls
before changing the player or camera coordinates.

| Purpose | Transfer | Checkpoint three |
|---|---|---|
| Select base directory index | $01:CC86 loads $6E | $00:9E66 doubles the stage and adds $60 |
| Copy the base | $01:CC88 calls $01:8011 | $00:9E6E calls $01:8011 |
| Choose palette two | $01:CC8E assigns $1F1A | $00:9D87 reads $06:AA18 before the base copy |
| Run the row list | $01:CC91 uses the wrapper at $00:B1A8 | $00:9F2A calls $00:B1B2 directly |

With DBR six, both base calls read the word at $06:81E8 pointing to
$06:848F. The resulting 128 word stores cover $0300 to $03FF. The
selector-two list then replaces $0320 to $033F and $03C0 to $03DF.
The incoming request word is four or five. The first call sets its
low byte to one. The second increments the word to two. Both outcomes
agree with checkpoint three and the packaged lower bank.

These palette results do not depend on equal camera positions.
For a player 143 pixels from the left, the transfer puts the player at
(6127,96), the camera at (5984,0), with requested minimum X 6048 and
current minimum X zero. The [checkpoint](../native-code/x2/x2-additional-checkpoints-07.md)
instead gives camera (6056,792), initial minimum X 6056, background
(0,256) and mode $0C. The rocket's temporary checkpoint one and the
later body write of three are separate events.

## Isolated XSharp control

Reference `999a448e642383ac27becbd99b747a622864db12`. With the packaged
resource available, `XSharp.Bosses.X2/OverdriveRocket.cs` lines 121–123
sets `Engine.Palette` to two. `XSharp/Engine/BaseEngine.cs` lines
646–655 and 2915–2922 forward a dynamic palette request. For active
native controllers with two 256-entry banks, `XSharp/Engine/IO/JsonLevelLoader.cs`
lines 770–813 uses row mask $42. A direct load binds the prepared
snapshot. `XSharp/Engine/IO/LevelPackage.cs` lines 212–218 supply the
arena alias (0,0,2). Its source (1,0,2) has the same resource path as
(9,0,2) and (12,0,2).

An isolated .NET 9 check matched the relevant sources to the revision
and the assemblies' portable symbols. To reproduce the comparison,
read the stage 07 metadata with `StagePaletteWrites.Read`, then call
`TryGetRows(2, false, out rows)`. Initialize a 256-entry in-memory bank
using the lower entries from the indicated prior selector. Use the
selector-two `PaletteSource` and call `WriteRows(previous, target, rows)`
with either the same or a separate bank. Compare to a fresh binding of
selector two and repeat with all eight row bits set. The control uses
the in-memory palette and texture from `XSharp.Tests/LevelReaderTests.cs`.

| Previous selector | Differences per row, zero through seven | Total with $42 | Total with $FF |
|---|---|---:|---:|
| 4 or 5 | 0, 0, 15, 13, 12, 0, 0, 0 | 40 | 0 |
| 6 | 0, 0, 15, 13, 12, 15, 0, 15 | 70 | 0 |
| 7 | 10, 0, 15, 13, 12, 15, 0, 15 | 80 | 0 |

Counts exclude the first entry of each row. Every case agrees across
both layers, object bindings 9 and 12 and both target choices. The
32 managed checks exercise the row writer in isolation. The Python
tests also compare the CPU with the same masks and package inputs.

## Limits

The marker controls and rocket start are selected inputs. The stage
loader runs separate windows around resource jobs. The comparison
does not model the complete approach, the managed gameplay loop,
displayed-color preservation, active animations, page residency or
interrupt timing. The missing base copy can explain a bank mismatch
under these conditions. The location and appearance of any visible
artifacts require separate evidence. This finding applies to the rocket
handoff. The [ordinary marker transitions](../native-stage-palettes/README.md)
retain rows by design.
