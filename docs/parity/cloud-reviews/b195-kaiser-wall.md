# B195 · Two release windows for a full charge against Kaiser

The right-facing shot can reach the body at 1888,2688 on the first
landing. In this X3 USA control, release Y on visits **184–187**
or **201–208** to take two HP. One visit after the second interval,
part `$44/02` reflects the shot. X starts grounded. The wall kick,
weapon flight and all rectangle tests run through the room update.
The boss has 32 HP and keeps the three linked actors.

## Ground to wall

Use the [opening control](../native-code/x3/x3-shared-059948.md)
with the stage 13 foreground and its three original allocations.
Follow [the attack](../native-code/x3/x3-shared-059c9d.md) from the first
combat update after opening visit 827. Supply X at 1857,2735 with 11 HP,
no upgrades and no stored shot. Set `$09CB` to the visit number modulo
256 and `$09CC` to the preceding count. Clear the transfer count,
six list counts, `$09D3` and `$1F38` before each pass. Run from
`$00:9C40` (file `$001C40`) to `$00:9C54` exclusive.

Hold left from 1 through 171, jump on 146–165 and 170–201,
and hold right on 176–186. Hold Y from 1 until the visit before
the chosen release. Release all other buttons. Only the Y release
changes between trials. The table follows the shared charge or
the still-held branch. Coordinates are integer positions at
`$09DD,$09E0`. The action is the little-endian word at `$09DA`,
facing is bit 6 of `$09E9` and speed words are the raw values
at `$09F2,$09F4`.

| Visit | X,Y | Action | Facing | Speeds |
| ---: | --- | --- | --- | --- |
| 145 | 1814,2735 | `0200` | `00` | `0000,0000` |
| 146 | 1814,2735 | `0006` | `00` | `0000,0553` |
| 165 | 1814,2681 | `0206` | `00` | `FE88,0093` |
| 166 | 1814,2681 | `0012` | `00` | `FE88,FFC0` |
| 170 | 1814,2681 | `0010` | `00` | `FF00,0000` |
| 175 | 1814,2681 | `0410` | `00` | `0178,0553` |
| 182 | 1825,2651 | `0410` | `00` | `0178,0393` |
| 183 | 1825,2651 | `0206` | `00` | `0178,0393` |
| 184 | 1826,2647 | `0206` | `40` | `0178,0353` |
| 201 | 1829,2629 | `0208` | `40` | `0000,FF40` |

## Contact boundaries

Sweep all 27 releases from 183 through 209. For each, stop after
its first response or 15 room updates including release. Release 183 still sends
the shot left. All 980 rectangle returns agree with the independent
box calculation. The gap is
the absolute center separation minus the sum of half extents in each
axis. A positive value misses. Zero still touches. The two misses
shown below use the body check five visits after release. The other
rows record the actual first response. Positions come from the
weapon slot `$10D8` before impact processing.

| Release | Check | Shot X,Y | Gaps X,Y | Receiver | Boss HP byte |
| ---: | ---: | --- | --- | --- | --- |
| 184 | 189 | 1859,2630 | -6,-6 | Body | `$9E` |
| 185 | 190 | 1859,2628 | -6,-4 | Body | `$9E` |
| 186 | 191 | 1859,2626 | -6,-2 | Body | `$9E` |
| 187 | 192 | 1859,2624 | -6,0 | Body | `$9E` |
| 188 | 193 | 1859,2622 | -6,2 | Miss | `$20` |
| 200 | 205 | 1860,2623 | -7,1 | Miss | `$20` |
| 201 | 206 | 1860,2624 | -7,0 | Body | `$9E` |
| 208 | 213 | 1860,2643 | -7,-19 | Body | `$9E` |
| 209 | 212 | 1852,2646 | -31,0 | Part 2 | `$20` |

The upward boundary is vertical. At release 187 the shot's lower
edge reaches 2640 exactly. At 188 it stays two pixels above. The
descending shot first reaches 2640 again at release 201.

At release 209, on visit 212, the shot's integer X is 1852.
Its center is 1847. The head is centered at 1876, so the separation
is 29 against a half-width sum of 28. The last part is centered at
1852,2684. Its vertical separation is 38 against a sum of 38.
That part accepts the overlap while the shot is still following
the muzzle. Release 208 holds the shot at Y 2643 before the first
eight-pixel advance. The part misses by three pixels and the next
X position, 1860, reaches the head.

## What the CPU reads

D selects the current receiver. X is `$10D8` at the weapon checks,
DBR is `$06`, and `+$20` on each actor is a 16-bit bank-relative
box pointer. The four bytes give signed displacements and unsigned
half extents. Bit 6 of the right-facing shot negates the stored +5.

| Source | Bus / headerless file | Raw displacement | Half extents |
| --- | --- | --- | --- |
| Full charge `$03` | `06:B867 / 033867` | +5,0 | 20,16 |
| Body `$0D18` | `06:EDA8 / 036DA8` | −12,−32 | 8,16 |
| Last part `$0DD8` | `06:EA3D / 036A3D` | −36,−4 | 16,22 |

The [rectangle routine](../native-code/x3/x3-buster-hit.md#04cc5c)
at `$04:CC5C` (file `$024C5C`) returns carry to
`$04:CBAE` (file `$024BAE`). The vertical comparison uses
16-bit A, X and Y, with D temporarily zero.

```asm
04:CD4D  LDA $02      ; sum of vertical half extents
04:CD4F  SEC
04:CD50  SBC $06      ; carry survives equality
04:CD52  INC A        ; count the touching pixel without changing carry
04:CD53  STA $06      ; inclusive vertical overlap
```

At `$04:CF0E` (file `$024F0E`) A is eight bits and X/Y are sixteen.
The [row reader](../native-code/x3/x3-shared-05953b.md) uses
`$06:E4A5,Y`. The body supplies Y `$04BD`. Column 3 at
`$06:E962` (file `$036962`) subtracts 2, leaving 30 HP with
the dirty bit and a 60-visit flash. The last part supplies Y
`$01C5`. Its `$06:E66A` (file `$03666A`) value `$80`
selects offset zero at `$04:CFE4` and the `$04:CFEC`
reflection handler. Weapon mode becomes 4. Body HP stays at 32.

## Engine comparison and limits

In XSharp `8a7af9301` the
[stage test](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Tests/DopplerSigmaStageTests.cs#L90-L122)
checks the four exposed responses and supplies both defeats.
The [head](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigma.cs#L134-L138),
[part 2](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigmaPart.cs#L75-L82)
and [inclusive comparison](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Players/X3BusterControl.cs#L99-L105)
agree with these box checks in source. The facing change, the last muzzle
Y and the first receiver at 187/188 and 208/209 still need a
managed test. PPU timing and complete battle parity remain open. X1 and
X2 use different final encounters and are outside this control.

Run `python -B tools/parity/native_x3_kaiser_wall.py` with the pinned
USA image in `XSHARP_TEST_ROM_X3`. Add `--write` to regenerate.
SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
