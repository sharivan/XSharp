# X3 USA · Blast Hornet orbit and empty swarm capacity

**With four bees out and no tracker notification the owner waits.**
A later notification ends that wait. A full projectile pool with
positive capacity has a different effect. It postpones the next request
without spending capacity.

The [earlier listing](../native-code/x3/x3-blast-hornet.md) left this
as a comparison to check. The isolated CPU and the compiled control
agree on 2,048 flight updates and all 48 measured dispatch decisions.
These tests address the X3 boss only. The X1 and X2 games have no
instance of this encounter.

## Orbit input, registers and result

Use the X3 USA image `b226f7ec59283b05c1e276e2f433893f45027cac`. At $39:A160 set D to
$0D18, A and index widths to eight bits, DBR to $06 and Y to $58.
The initial position is $1FA7 plus 101/256 horizontally and $0866
plus 229/256 vertically. Cross all 256 input phases at +$3A with
main phase +$02 equal to 2 or 8, both values of bit zero in +$3C
and both parities of $09CC. Sample **after** the phase change.

| Mode | Odd counter | Even counter | Return of phase and parity |
|---|---:|---:|---:|
| Forward, main 2 | +1 | +1 | 256 |
| Reverse, main 2 | −1 | −2 | 512 |
| Tracking, main 8, either reversal bit | +1 | +2 | 512 |

The last column composes the measured transitions from phase 0
with alternating counter parity. It assumes the mode stays fixed.
A live boss can change its mode before closing this orbit.

X comes from $06:EAE5 (file $036AE5, 256 bytes). Y comes from
$06:EBE5 (file $036BE5, 128 bytes) plus eight. The high integer
byte and the fractional byte of each coordinate survive. On return X
holds the masked index, Y is still $58 and low A contains the new
low Y coordinate. C, N and Z reflect the vertical addition. The
separate return-to-path target at $39:9F50 uses raw Y.

## Signal decision at $39:A091

Set local +$03 to 8. Cross +$3F values $00, $40, $80 and $C0
with +$3B values $00…$04 and $84, each with zero or one free
projectile record. In the managed fixture represent $84 by capacity
four with the all-returned flag already set. Some combinations are
independent branch controls and may never arise in the room.

| Notification | Raw count | Result | Cases |
|---|---|---|---:|
| Neither bit | $00 | Remain in dispatch, no attempt | 2 |
| Neither bit with nonzero count, or a notification with exactly $04 | See condition | Attempt and enter delay | 16 |
| Either bit | Any tested value except $04 | End signal | 30 |

Of the 16 attempts, 8 succeed. A successful
slot at $1318 receives ID $21, role 2, owner $0D18 and the decremented
capacity OR $80 as its argument. A rejected attempt still enters delay.
The comparison checks substate, low seven capacity bits, attempts, writes
and the argument only when allocated. Tracking movement is a separate
test. The managed call advances the body before making this decision,
so spawn coordinates are excluded from that comparison.

The [projectile and enemy passes](../../../tools/parity/test_x3_banks08_3f.py)
also exercise a missed tracker then four actual launches at 66, 93, 120
and 147. With no return or expiry, 174 through 199 stay in dispatch.
Setting $40 on the following visit reaches substate twelve. For live
child callbacks see the [tracker checks](../../../tools/parity/test_x3_hornet_tracker.py).

## Selected instructions

The listed instructions enter with A8 and X8. The child allocator
widens the index registers and restores byte widths before returning.

| SNES | File | Instruction | Role |
|---|---|---|---|
| `39:A162` | `1CA162` | `CMP #$08` | Phase $08 uses the tracking clock regardless of reversal. |
| `39:A16F` | `1CA16F` | `INC $3A` | Even tracking visits add a second step. |
| `39:A17C` | `1CA17C` | `DEC $3A` | Even reversed visits decrement a second time. |
| `39:A186` | `1CA186` | `INC $3A` | Ordinary forward flight takes one step on either parity. |
| `39:A18E` | `1CA18E` | `LDA $EAE5,X` | Read the new whole-byte phase in DBR $06. |
| `39:A195` | `1CA195` | `AND #$7F` | Fold the vertical phase to seven bits. |
| `39:A198` | `1CA198` | `LDA $EBE5,X` | Use the folded index to read raw Y. |
| `39:A19C` | `1CA19C` | `ADC #$08` | C clear on entry. Retain the other coordinate bytes. |
| `39:A093` | `1CA093` | `BIT #$C0` | Test either lock or expiry in the owner byte. |
| `39:A099` | `1CA099` | `CMP #$04` | Compare the entire capacity byte, including bit seven. |
| `39:A09F` | `1CA09F` | `BEQ $39:A0A8` | With Z set, wait at substate eight. |
| `39:A0A1` | `1CA0A1` | `JSR $A1A1` | Request a free shot before changing to delay. |
| `39:A0A9` | `1CA0A9` | `LDA #$0B` | Install the closing signal before substate twelve. |

## Reproduction and limits

The [compiled build](https://github.com/sharivan/XSharp/blob/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7/XSharp.Bosses.X3/Controllers/BlastHornetControl.cs#L357-L418) is pinned to
`ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7`. Portable symbols check the control and both fixed-point
sources. These three files agree with `ce0f310a6cdcdf87e155493f6df2f85840e8997f`, including the
[flight helper](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/XSharp.Bosses.X3/Controllers/BlastHornetControl.cs#L457-L465). The comparison
invokes Fly and AdvanceTracker in isolation. Room admission, full
projectile lifetimes, hit resolution and rendered frames are separate.

In `tools/parity` set the approved private X3 image path. Use a local
.NET 9 integration build with portable symbols for the optional check.

```sh
python -B native_x3_hornet_orbit.py --write
python -B native_x3_hornet_orbit.py --assemblies "$XSHARP_TEST_HORNET_ASSEMBLIES"
python -B -m unittest test_x3_hornet_orbit test_x3_hornet_orbit_host
```
