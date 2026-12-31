# B409. Two independent burst producers at the X2 floor opening

Zero continues to emit explosions **after** the floor marker.
A second, optional small actor covers a higher band. In both
controlled routes, Zero produces eight children and the small
actor produces four. With the prior-change flag set the eight
from Zero remain. The tremor starts on all four paths.

## Clocks and positions

Let H be the visit that sees bit 6 of Zero's `+$0F`. With
`$7F:CD91` clear, Zero applies foreground program 9 and requests
a `$3F/06` actor. In either case Zero applies program 11, decrements
`+$27`, requests a tremor with A/X/Y = 60/6/1 and loads `+$33`
with 60. The region checks use the global byte `$09CC`.
All offsets and coordinates in the next table are decimal.

| Owner | Visits to `$08:E10B` | Clock condition | Integer X | Integer Y |
|---|---|---|---|---|
| Zero, D = `$0D18` | H+1 through H+61 | `(clock & 7) == 0` | `Zero.X − 64 + (rX & 32)` | `Zero.Y + 38 + (rY & 20)` |
| Auxiliary, D = `$1818` here | H through H+58 | `(clock & 15) == 0` | `3688 + (rX & 48)` | `437 + (rY & 16)` |

Zero is at (3754,441) after the duel or (3754,442) with all
parts. The lower band's Y variation has values 0, 4, 16 or 20.
The upper producer decrements `+$1A` on creation and releases
on H+59 at zero. Zero's countdown reaches zero on H+60.
On H+61 it wraps to `$FF`. Program 13, then message request
`$14`, precede a final region check on that same visit.
For the all-parts fixture this last check succeeds on 1880.
The duel's last successful one is 1704, with its last check on 1705.

The 65C816 executes Zero first, then the small pool. On a common
clock boundary each caller consumes one extra draw before two
independent position draws. At clock residue 8 modulo 16 only
Zero samples the two positions. Masking makes this different from
drawing a uniform coordinate inside a rectangle. The first available
small slot is tested after sampling. Pool exhaustion preserves the
same random advance. All 16 low nibbles were checked separately
with room available and with the pool full.

## Controlled runs

Start with stage 5 event `$29:E704`, player active from visit 4
and the Start-held text fixture. The duel injects the
[2 → 1 contact](b408-zero-receiver.md) on 922. The all-parts route
requires no hit. Fork each route immediately before H, changing
only `$7F:CD91` to one in the control. This isolates the branch.
It does not replay an earlier strike. Visits and allocations
depend on the input clock, previous pool use and RNG state.
Draw counts cover the two region services only.

| Parts | Prior | H | Region calls | Zero children | Auxiliary children | Draws | Child updates | Last RNG |
|---|---|---:|---:|---:|---:|---:|---:|---|
| 0 | 0 | 1644 | 120 | 8 | 4 | 32 | 264 | `8BF9` |
| 0 | 1 | 1644 | 61 | 8 | 0 | 20 | 176 | `1349` |
| 7 | 0 | 1819 | 120 | 8 | 4 | 32 | 264 | `1ECD` |
| 7 | 1 | 1819 | 61 | 8 | 0 | 20 | 176 | `3D82` |

The following records are the runs with the prior-change flag
clear. Source, destination, fractions and RNG words are hex.
The allocator retains the two old fractions at `+$04/07`.
Each RNG pair is sampled on region entry and exit at `$09D6`.

| Parts | Visit | D | Slot | X, Y | Fractions | RNG | First free visit |
|---|---:|---|---|---|---|---|---:|
| 0 | 1648 | `0D18` | `1898` | 3722, 483 | `00/00` | `634B → 7666` | 1670 |
| 0 | 1648 | `1818` | `18D8` | 3736, 453 | `00/00` | `7666 → 8377` | 1670 |
| 0 | 1656 | `0D18` | `1878` | 3690, 499 | `00/00` | `8377 → 9E9F` | 1678 |
| 0 | 1664 | `0D18` | `1858` | 3690, 479 | `00/00` | `9E9F → B6C2` | 1686 |
| 0 | 1664 | `1818` | `1938` | 3704, 453 | `00/00` | `B6C2 → 4A9E` | 1686 |
| 0 | 1672 | `0D18` | `1838` | 3722, 495 | `00/00` | `4A9E → 9E1B` | 1694 |
| 0 | 1680 | `0D18` | `1878` | 3690, 499 | `00/00` | `9E1B → B136` | 1702 |
| 0 | 1680 | `1818` | `18D8` | 3688, 437 | `00/00` | `B136 → AC2E` | 1702 |
| 0 | 1688 | `0D18` | `1858` | 3722, 499 | `00/00` | `AC2E → 0C3E` | 1710 |
| 0 | 1696 | `0D18` | `1838` | 3690, 495 | `00/00` | `0C3E → 4918` | 1718 |
| 0 | 1696 | `1818` | `1938` | 3688, 437 | `00/00` | `4918 → BA40` | 1718 |
| 0 | 1704 | `0D18` | `1818` | 3722, 495 | `80/58` | `BA40 → 8BF9` | 1726 |
| 7 | 1824 | `0D18` | `1838` | 3690, 500 | `00/00` | `9E1B → B136` | 1846 |
| 7 | 1824 | `1818` | `1858` | 3688, 437 | `80/58` | `B136 → AC2E` | 1846 |
| 7 | 1832 | `0D18` | `1878` | 3722, 500 | `80/60` | `AC2E → 0C3E` | 1854 |
| 7 | 1840 | `0D18` | `1898` | 3690, 496 | `80/20` | `0C3E → 4918` | 1862 |
| 7 | 1840 | `1818` | `18B8` | 3688, 437 | `00/80` | `4918 → BA40` | 1862 |
| 7 | 1848 | `0D18` | `1838` | 3722, 496 | `00/00` | `BA40 → 8BF9` | 1870 |
| 7 | 1856 | `0D18` | `1858` | 3690, 484 | `80/58` | `8BF9 → BF45` | 1878 |
| 7 | 1856 | `1818` | `1878` | 3736, 437 | `80/60` | `BF45 → 2862` | 1878 |
| 7 | 1864 | `0D18` | `1898` | 3690, 480 | `80/20` | `2862 → 6D48` | 1886 |
| 7 | 1872 | `0D18` | `1838` | 3722, 480 | `00/00` | `6D48 → 83E8` | 1894 |
| 7 | 1872 | `1818` | `18B8` | 3704, 453 | `00/80` | `83E8 → E6FB` | 1894 |
| 7 | 1880 | `0D18` | `1878` | 3722, 484 | `80/60` | `E6FB → 1ECD` | 1902 |

All children have ID `$02`, subtype `$05` and group `$08`.
The small scan advances them on their allocation visit. In this
fixture all 24 remain active for 22 updates each. The low seven
bits of `+$17` on those visits are `05 06 06 05 05 05 07 07 07 08 08 08 09 09 09 0A 0A 0A 0B 0B 0D 0D`.
Each route with the flag clear has 264 child submissions to
selector 0 and 1,092 child OBJ pieces. The CPU packer and resident
CX4 program agree on every piece. Each piece intersects the
256 × 224 viewport at camera (3584,272) even when the center
is below the last line. This comparison counts geometry only.
Opacity, the shaking display, background priority and full
XSharp output remain separate checks.

## Selected instructions

Offsets use the headerless X2 USA image. M/X are accumulator and
index widths in bits. DBR is `$06` at the region entries. Scratch
words `$0000/02` carry offsets then integer positions. Words
`$0004/06` carry masks before `$0004` becomes `$0508`.
Byte `$0008` selects the cadence. See the [marker and wall](../native-code/x2/x2-shared-29c2e4.md),
[auxiliary](../native-code/x2/x2-pool-f653-3f.md) and
[child](../native-code/x2/x2-pool-f653-02.md) records.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
| `29:C321` | `14C321` | 8/8 | `BIT $0F` | Copy marker bit 6 into V. V clear waits. |
| `29:C325` | `14C325` | 8/8 | `LDA $7FCD91` | A nonzero previous change skips program 9 and subtype 6. |
| `29:C336` | `14C336` | 8/8 | `JSL $29C60D` | Try to reserve the auxiliary producer. |
| `29:C33C` | `14C33C` | 8/8 | `JSL $2AA800` | Apply foreground program 11 on both paths. |
| `29:C348` | `14C348` | 8/8 | `JSL $08DFB2` | Start a separate 60/6/1 tremor. |
| `29:C352` | `14C352` | 8/8 | `STA $33` | Start the main countdown at 60. |
| `29:C358` | `14C358` | 8/8 | `DEC $33` | Decrement the main countdown before the branch. |
| `29:C35A` | `14C35A` | 8/8 | `BPL $29:C37B` | Zero still goes straight to the region call. |
| `29:C36E` | `14C36E` | 8/8 | `JSL $2AA811` | On underflow apply program 13 at (3824,416). |
| `29:C378` | `14C378` | 8/8 | `JSR $C7AC` | Request the last window before the last burst check. |
| `29:C39C` | `14C39C` | 8/8 | `JSL $08E10B` | Run with D pointing at Zero. |
| `02:EA5E` | `016A5E` | 8/8 | `DEC $1A` | Decrement the producer countdown, including the setup visit. |
| `02:EA62` | `016A62` | 8/8 | `JML $00DB5C` | On zero release the producer instead of sampling again. |
| `02:EA81` | `016A81` | 8/8 | `JML $08E10B` | Tail-call with D pointing at the small slot. |
| `08:E126` | `046126` | 8/8 | `BIT $0008` | Test the global clock against the caller's byte mask. |
| `08:E131` | `046131` | 16/8 | `AND $0004` | Mask the first position draw. |
| `08:E148` | `046148` | 16/8 | `AND $0006` | Mask a separate draw for Y. |
| `08:E161` | `046161` | 16/8 | `JSL $08E0BE` | Try a small allocation after both draws. |
| `08:E0C7` | `0460C7` | 8/16 | `BNE $08:E0EE` | Z clear means no free slot. Skip all child stores. |
| `08:E0EB` | `0460EB` | 16/16 | `STA $0008,X` | Finish the integer coordinates without clearing fractions. |

## Engine handoff

At `12d90e3ea87b48a14846a9298e24379a6834dbf2`
`X2FinalZeroControl.cs` lines 347–366 set the marker results,
decrement the debris timer and open the right side on underflow.
`X2FinalZero.cs` lines 142–149 create `Rubble` on `ClearFloor`.
`X2FinalEffect.cs` lines 55 and 125–134 use the upper origin
and the modulo-16 mask. There is no corresponding per-visit
request from Zero in `Phase.Debris`. Check the lower band on
every debris visit, including the transition to farewell, with
the previous phase available to the caller. Keep the auxiliary
allocation conditional. Verify reservation order on visits 1824
and 1880 before comparing the two bands on screen. The subsequent
drop to Sigma is tracked separately under B275.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless image. Run `python -B -m unittest test_x2_zero_floor`
or regenerate with `python -B native_x2_zero_floor.py --write`.
