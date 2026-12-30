# B72 · Crystal Snail, right ledge and first door

**The largest step in this 180-visit control is 3 pixels in X and
2 in Y.** The stage asks for a vertical limit after follow. The door
asks for its horizontal limits before follow. Treating both writes as
one immediate change would move the view by 63 pixels at entry or
256 at door release. Check those two boundaries separately.

This is a controlled approach in the USA X2 revision used by XSharp.
The [receipt](b72-snail-cliff.json) records representative samples
and a digest of all the observed fields. The screenshot in the
[December 27 register](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/cloud-reviews/field-reports-2026-12-27.md)
does not supply the prior controller history. The test establishes
a native reference for one possible entry on the right.
[Two longer routes](b72-snail-passage.md) now cross the gap from the
left and isolate the effect of the optional X2 camera controller.

## Scene and event links

Start from checkpoint 2. After READY and 55 neutral visits X stands
at (3184,879). For this experiment move the initial window once to
(4832,575), place X at (4960,671) with the idle substate intact and
set both sets of limits to (4624,4864,512,1280). These are top-left
limits for a 256 by 224 viewport. The left and top assumptions are
the values from $0D and $07. The stage can request 1280 via $08.
Clear the other object pools and rebuild the actual event directory
via $00:DB74 and $00:DB8B. Run the $97EB initialization and eight
$9803 strips. The [scanner](../native-code/x2/x2-proximity.md) chooses
the slots. The test checks all 514 directory bytes through the run.
The stage foreground, event sources and checkpoint are read-only.

| Row | Bus | File, unheadered | Selector | Native center | Slot | Link in bank $7E |
|---:|---|---|---|---|---|---|
| 117 | $29:EC90 | $14EC90 | 2 · $00/08 | 4928,720 | $1D28 | $FC4B |
| 118 | $29:EC98 | $14EC98 | 3 · $44/05 | 4966,638 | $0D18 | $FC50 |
| 119 | $29:EC9F | $14EC9F | 3 · $51/03 | 4960,751 | $0D58 | $FC55 |
| 120 | $29:ECA7 | $14ECA7 | 2 · $00/09 | 4992,656 | $1D18 | $FC5A |
| 121 | $29:ECAF | $14ECAF | 0 · $07/0A | 5112,679 | $1518 | $FC5F |

The word at slot +$0C points to $FA02 + 5 times the row index.
For family 2, +$01 advances from 0 to 2 and +$04 caches the
[rectangle pointer](../native-code/x2/x2-event-00.md). The bank
$02 list words $ED35/$ED37 select $F48E/$F498 (file $01748E and
$017498). $02:EB1C enters with byte A and indexes, D at the slot.
It preserves DBR, using $02 for the lookups. $EB53 selects M16/X16.
Unsigned CMP and BCS reject right and bottom equality. BCC rejects
coordinates below left or top. Both dimensions must pass.

| Parameter | Half-open X | Half-open Y | Command | Destination |
|---|---|---|---|---|
| $08 | [4864,4992) | [704,736) | $41 | $1E7E ← 1280 |
| $09 | [4960,5024) | [608,704) | $02 | $1E7E ← 512 |

The tests check all 32 corner combinations with fractions $FF,
including both sides of the shared Y boundary at 704.
On success $02:EB74 writes step 2 and $02:EB8F stores the word
from the one-based command table. The same request can repeat.

## What to compare in XSharp

One visit starts at $00:9785. Give neutral pad through 9, then hold
Right through 180. The player, background tasks inside the bounded
probe, terrain, enemies, locks and door run without further placement.
Track $09DD/$09E0 plus fractions $09DC/$09DF, scroll $1E5D/$1E60,
current limits $1E66..6D and requests $1E6E/$1E70/$1E78/$1E7E.

| Visit | Native observation |
|---:|---|
| 1 | $00:E166 precedes $00:CF3C. $09 writes 512. Maximum Y stays 1280 and scroll Y stays 575. |
| 2 | Follow still sees 1280. $00:E26A writes 573 after the clamp. |
| 3 | Scroll reaches 573. Maximum Y advances to 571. |
| 33–34 | Maximum Y reaches 512 on 33, scroll Y on 34. |
| 49 | The crystal changes from shake to slide. The first horizontal pulse timer is already 29 after follow. |
| 55–56 | X moves from 5023 to 5024. The 55th write is the last. No automatic reset follows the exit. |
| 99–101 | The block reaches its stop, renews the pulse on 99, installs terrain and leaves its slot. |
| 103–104 | Door phase changes from 2 to 4 at X=5093. Player action $18 follows on 104. The second pulse is still active. |
| 155 | Door phase 6 writes both X requests to 5120 before follow. Scroll stays 4864. Both effective X limits reach 4866. |
| 156 | Action $1C. Scroll X reaches 4866. Effective X limits are 4868 and 4869. |
| 180 | X=5105. Scroll X=4925. Effective X limits are 4927 and 4928. The room transfer is in progress. |

The [follow path](../native-code/x2/x2-camera-scroll.md) uses D=$1E58,
A16/X8. $00:DE41 applies the 8-pixel per-axis cap with vertical targets
96 and 128. $00:E08F clamps first. $00:E229..E26A can contract the
maximum from **current scroll minus 2**, bounded by the destination.
Moving 1280 toward 512 by two each time would give a different answer.
The door writes $1E70 at $01:E0C3 (file $00E0C3) and $1E6E at
$01:E0C6. Those stores precede $00:DDDE on the same visit.

The [block](../native-code/x2/x2-actor-51.md) uses 49 command $10
projections at angle $0127 with scalar 0..768 in steps of 16.
$08:DF87 requests a 30-visit horizontal pulse on 49 and 99.
[The pulse routine](../native-code/x2/x2-gator-scroll.md) at
$00:E104 (file $006104) decrements $1E89, toggles the sign bit at
$1E94 and adds **positive** 3 at $00:E12B on even visits 50..76
and 100..126. The stored X can therefore be 4867 after a clamp to
4864. The 28 offsets are absent on expiry. Compare the screen offset
and the logical camera separately. Do not interpret the difference
alone as a door or lock defect.

## Rebuild

From XSharp with `XSHARP_TEST_ROM_X2` pointing to the verified private
image, run the following commands. Optionally set `XSHARP_TEST_CX4`
to the privately verified firmware to check all 49 scalar projections
against the CX4 program as well.

```sh
python -B tools/parity/native_x2_snail_cliff.py > /tmp/b72-snail-cliff.json
cmp /tmp/b72-snail-cliff.json docs/parity/cloud-reviews/b72-snail-cliff.json
python -B tools/parity/test_x2_snail_cliff.py -v
```

The harness reuses the X2 rematch presentation and audio hooks, supplies
NTSC status and drains transfer cursors between READY passes and play
visits. Omitting the READY drain can let $00:B458 overwrite the event
directory in this CPU-only harness. These are logic visits, with
no asserted mapping to video frames or backend pixels.
