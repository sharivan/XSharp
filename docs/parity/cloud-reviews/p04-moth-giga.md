# P04 • X2 Moth, the capsule demonstration

**Sample 824 advances a stage clock while the player stays fixed.**
The dedicated paired clock at `999a448e` accepts 823 inputs of
*Moth Stage (capsule)*, including 743 scripted inputs and holds
at 737 and 739. It rejects 824. The only change in
$09D0–1E61 there is $182B, from 2 to 1. This is the timer at +$13
in the first [type 1 slot](../native-code/x2/x2-pool-f653-33.md),
ID $33, selector $20. The [Giga Crush ambient objects](../native-code/x2/x2-pool-f9ea-00.md)
use a different pool at $0B48.
The changed byte is outside the health exception at $09FF.

The stage clock itself follows a third schedule. A separate
$00:D02D control starts after 735 and agrees on the 32-byte
slot through 847. Supply 105 restricted visits, skipping 737,
739, **823**, 825, 827, 829 and 831. $1F29 stays set, $1F2C
stays clear and the negative status $81 permits the visit.
At 824, $01:F1BB passes the bounds check and $08:C933
decrements $182B. Setting only $1F2C in a fork suppresses the
decrement. At 826 the real countdown expires and $08:C942
advances the cursor from $812E to $8131. The new duration
is 12.

The [control](../../../tools/parity/test_x2_capsule_giga.py)
checks the compiled clock with two inputs. A temporary
memory copy keeps just that timer at 2 for sample 824. The
clock now accepts 825 with holds at 737, 739 and 824. It rejects
826. This change isolates a guard. Neither the movie nor the
original memory recording is edited.

## Admission and completion

The [capsule](p04-moth-exit.md) requests a shot at 702. The
player reads it at 703 and starts action $58 on 704. The attack
moves X 7½ pixels left and 15 pixels up in 30 translating
updates. The world flag $1F25 is set on 735–847. It clears on
848 as the capsule body consumes its end marker. The attack
itself continues through phase $16 on 939 and hands back
control to action $08 on 940.

Of the 237 displays from 704 through 940, 230 advance $09CB.
Here the player state can complete on a later display than
its counter increment. Columns use decimal radii at $0A26
and $0A71, timer $09EB and a hexadecimal phase at $09DB.

| Sample | $09CB | Phase | Radius | Inner | Timer |
|---|---:|---:|---:|---:|---:|
| 823 | 233 | 0C | 54 | 40 | 2 |
| 824 | 233 | 0C | 54 | 40 | 2 |
| 825 | 234 | 0C | 54 | 40 | 2 |
| 826 | 234 | 0C | 76 | 64 | 1 |
| 827 | 235 | 0C | 76 | 64 | 1 |
| 828 | 235 | 0C | 98 | 88 | 1 |
| 829 | 236 | 0C | 98 | 88 | 1 |
| 830 | 236 | 0C | 120 | 112 | 3 |
| 831 | 237 | 0C | 120 | 112 | 3 |
| 832 | 237 | 0E | 127 | 126 | 2 |

* Stepping per display already fails at 737 with radius 94
  against 110.
* Stepping once per $09CB increment disagrees on 825, 827,
  829 and 831. Each following repeat finishes the player state.
  Changes within $09D0–1E61 on 826, 828, 830 and 832 span
  41, 62, 69 and 56 bytes.
* In a separate alignment test, skip steps on 737, 739, 824,
  825, 827, 829 and 831. All 236 active samples agree with the
  compiled `X2GigaCrushControl` on phase, position, velocity,
  both radii, attack timer, image index, flags, image timer,
  script address and world freeze. The next update deactivates it.

This last alignment uses observed completion boundaries.
It tests the player rule independently of the timing model.
It does not authorize suppressing an actor pass whenever
the player's measured fields happen to repeat.

## Window controls

Camera (1408, 1024) and the extended-window selector stay
fixed. On 833 the expansion retains center 144. Radius 144
still touches the left edge, 160 passes it and the following
test releases the freeze. The first channel is enabled for
735–847 and the second for 814–832. These are prepared
commands. The NMI consumes them separately.

With the measured pre-attack shadow, `X2GigaWindowControl`
matches the selected seven register fields, two window masks
and each channel's enable and mode on all 237 displays.
The separate initialization in `Player.UpdateGigaCrush`
starts $C1/$C8 at $13/$00. The stage starts at $17/$02.
During the freeze the two contexts agree on this pair.
On release at 848 each restores its own prior values. Check
the surrounding stage state before interpreting this as a
presentation difference. This control covers neither pixel
output nor a complete managed replay.

From `tools/parity` run `python -m unittest test_x2_capsule_giga`
with `XSHARP_TEST_ROM_X2` set to the USA game,
`XSHARP_TEST_SCENE_DIR` set to the verified capture root and
`XSHARP_TEST_CLOCK_BUILD` set to the .NET 9 test directory.
