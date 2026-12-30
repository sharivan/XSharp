# Checkpoint base copies and selector histories

B89. A stage load copies the base before applying the checkpoint's
selector. The [marker comparison](../native-stage-palettes/README.md)
starts from a different state, usually a bank already modified by other
selectors. The [checkpoint directory](../native-checkpoints/README.md)
provides the physical records for this check.

Run the [tests](../../../tools/parity/test_native_checkpoint_colors.py)
with the approved local USA images in the three `XSHARP_TEST_ROM_X*`
variables. Each game is independently guarded.

```sh
python tools/parity/test_native_checkpoint_colors.py
```

## Windows and results

The test runs the checkpoint lookup, the following base window and the
dynamic selector call on the same CPU state. Each base copy writes all
256 bytes of $0300 through $03FF in order. The row service verifies the
read order, ordered stores, request increment and restored registers.
End addresses in this table are exclusive.

| Game | Base window | Service | Dynamic call |
|---|---|---|---|
| X1 | $80:9DEF to $80:9DFB | $82:8011 | $80:9E72 |
| X2 | $00:9E66 to $00:9E72 | $01:8011 | $00:9F2A |
| X3 | $00:A260 to $00:A272 | $01:805B | $00:A2E6 |

Compare the lower map palette against one packaged binding for the
same stage, selector and inventory. The other binding combinations
were checked in the marker comparison. Both map layers agree. Counts
exclude the first entry of each 16-entry row.

| Game | Physical records | Trials | Equal | Differ | No matching palette binding |
|---|---:|---:|---:|---:|---:|
| X1 | 44 | 50 | 47 | 3 | 0 |
| X2 | 63 | 63 | 57 | 3 | 3 |
| X3 | 53 | 53 | 48 | 1 | 4 |
| Total | 160 | 166 | 152 | 7 | 7 |

Both X1 inventory states run in stages 04 and 06. The seven missing
bindings are X2 03/4, 05/5, 0C/2 and X3 00/3, 0E/0, 0E/1, 0E/2.
Stage numbers are hexadecimal. Checkpoint numbers are decimal. Some
physical records serve other sequences or use a stage variant. The
binding test uses the default archives, without inferring availability
from the physical directory.

## The seven differences

Only rows retained by the final request differ. Every tested position
in a row the selector wrote agrees with the package. The last column
counts differing positions by row, indexed from zero.

| Game and checkpoint | Record | Selector | Rows written | Differing positions |
|---|---|---:|---|---|
| X1 04/2, Shotgun Ice owned | $86:A9A5 | 4 | 2, 5, 6 | 4 in row 1 and 13 in row 3 |
| X1 09/2 | $86:AB58 | 4 | 3, 5, 6, 7 | 15 in row 4 |
| X1 09/3 | $86:AB75 | 5 | 5 | 14 in row 3 and 15 each in rows 4, 6 and 7 |
| X2 00/2 | $06:A59B | 3 | 1, 2, 4, 6 | 15 in row 7 |
| X2 00/4 | $06:A5D9 | 3 | 1, 2, 4, 6 | 15 in row 7 |
| X2 03/1 | $06:A72E | 9 | 1, 3, 4, 5 | 6 in row 0 and 15 each in rows 2, 6 and 7 |
| X3 04/2 | $06:ABAC | 7 | 7 | 7 in row 3, 13 in row 5 and 5 in row 6 |

A second control starts from the same base and issues every selector
from zero through the recorded index in ascending order. For the X1
alternate, run the primary sequence first, then the same range with the
five-word inventory displacement. This order recreates the packaged
bank in all seven cases.

At `999a448e642383ac27becbd99b747a622864db12`,
`MegaEDXCore/MegaEDX/MMXCore.cs` lines 1844–1874 iterate through
the requested index. `ROMExporter/MegaEDX/MMXCoreLoader.cs` lines
232–247 build the alternate from a copy of the primary bank.
`XSharp/Engine/IO/JsonLevelLoader.cs` lines 778–802 distinguish a
direct snapshot binding from an in-stage row update. The cumulative
control explains the observed snapshots. It does not establish which
records the managed game actually reaches.

## Marker controls

* **X1 stage 06.** Start at checkpoint zero and cross marker 4 at
  X 416, Y 800. Without Storm Tornado, selector four writes only row
  seven and leaves the projected entry bank unchanged. It differs from
  the selector-four snapshot at 12 positions in row two and 15 in row
  six. With Storm Tornado it writes rows two, three and seven and differs
  only at the 15 positions in row six.
* **X2 stage 07.** The [rocket transfer](../native-ostrich-transfer/README.md)
  and checkpoint three agree on every projected position. Each uses
  both writers. Applying the dynamic mask alone after the measured
  silo selectors leaves a different bank.
* **X3 stage 01.** Starting at checkpoint zero, cross markers 39 and
  46 at X 2688 and 2944. After the first, 30 positions differ from
  checkpoint one. The second overwrites rows one through seven and
  matches the entire projected restart bank. These isolated handlers
  leave the checkpoint byte alone. For the independent progress marker,
  doors and entrance programs see the [Hornet route](../../../tools/parity/test_x3_stage01_checkpoint.py)
  and [first room](../../levels/x3-hornet-first-room.md).

## Limits

The CPU windows omit independent resource jobs, interrupts, animated
overlays and presentation. The short marker controls supply positions
on either side of the listed boundaries. Palette agreement alone
does not ensure equal camera, background pages or visible output.
