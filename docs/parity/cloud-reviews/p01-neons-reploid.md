# P01 · X2 USA · Neons, the older Hanged Reploid on 515

**The landing marker changes the next step on 515.** For slot `$0D98`
measure **3,934 master clocks** from `$00:FCB3` through the RTS at
`$00:FCB7`. Keep the body still at (644, 927.5). Choose its heading
and prepare the jump on 516. The jump command occurs on 531 and
the first position change on 532. This is a different actor from the
[one whose support breaks on 530](p01-neons-invisible-satellite.md).

## Managed boundary

At `654638a98`, [the continuous check](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x2-moth-interrupt-boundary.md#disk-boy-raises-the-shield-during-the-landing-exit)
reaches 514. Two calls isolate [`X2ReploidWork.Landing`](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2ReploidWork.cs#L9-L20).
The first accepts the 514 input and returns 3,774 clocks, script
`ADC3` and flags `80`. The next raises `A finished landing selects Hanged Reploid's next action.`
before measuring the work on 515.

The [motion controller](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs#L182-L254)
already handles this transition. Starting at the placement (643, 880)
on 377, the controller matches 14 fields on each of 197 observations
through 573. Those fields are two raw positions, action, step, two
velocities, HP, script, countdown, frame index, frame flags, heading,
hop index and wait. Use the existing transition when extending the work
calculation. Continue charging both contact gates even with no submitted
sprite. Keep actor lifetime separate from motion.

## Steps, markers and slot lifetime

All addresses refer to the unheadered X2 USA revision. D is `0D98`
and DBR is `06` on actor entry. Native velocity Y is positive up.
The table shows selected instructions. The two dispatch tables take
even byte offsets. Action `+02` stays 04 while the body is released.

| SNES | ROM | Decoded operation and evidence |
|---|---|---|
| `00:D221` | `005221` | `LDA $0A / ASL / TAX / JMP ($FB8E,X)`. ID 11 selects `$00:FBB0 → FCB3`. `JSL $01:BDE2` dispatches `+01` through `BDE7`. |
| `01:BE28` | `00BE28` | `LDX $02 / JSR ($BE45,X)` selects `BF3C`. `LDX $03 / JSR ($BF63,X)` maps steps 04, 06, 08, 0A and 0C to `BFAE, BFB8, BFFC, C00C, C043`. |
| `01:BFAE` | `00BFAE` | A8. `LDA $0F / BMI $BFB3` takes the prior marker. `LDA #$06 / STA $03 / RTS` defers preparation to 516. No motion or command. |
| `08:C677` | `044677` | `DEC $13` reaches zero. With DBR 2F and A16, add three to `+14`. The negative flag at `+0F` selects the signed loop displacement at `ADC6`. This revisits `ADC3` on 515 with one tick. |
| `01:BFB8` | `00BFB8` | `TRB $11` clears bit 6. `REP #$20 / LDA $C30E / STA $1A` sets −384. `LDA $09DD / CMP $05 / BCC` keeps left only for strictly smaller X. Otherwise negate VX and set bit 6. Copy VX to `+3A`. |
| `01:BFE2` | `00BFE2` | `SEP #$30 / STZ $1F / STZ $35`. Load word `$06:C310` into `+1C` for +512. `LDA #$04 / JSL $08:C690` starts `ADC8`. Step 08 then waits for another negative marker. |
| `01:BFFC` | `00BFFC` | `LDA $0F / BMI $C001` consumes the marker produced on 530. `JSL $00:851E` takes command 08. Store step 0A and return. |
| `01:C00C` | `00C00C` | `JSL $00:D98D` subtracts gravity 64 from VY before integrating X and Y. `JSL $08:CD5E` checks `C2FE` afterwards. `BIT #$04` tests floor before `BIT #$0B` for other contacts. |
| `01:C02B` | `00C02B` | On 544 post command 09, load selector 05, read wait from `$06:C312,X` using hop index `+35` and enter 0C. Floor correction keeps fraction 64. |
| `01:C043` | `00C043` | An ending marker, zero wait and hop index 0 allow the next hop. On 559 five increments select the next five-byte row at `$06:C313`. Reuse the heading and return to 08. |
| `01:BE31` | `00BE31` | `JSL $00:D813 / BCS $BE3B` fails the wider lifetime window on 573. Y 927 minus camera Y 636 is 291. `$C2AC` finds no support link. `+01` becomes 04 while `+03` remains 08. |
| `01:C294` | `00C294` | On 574 `JML $00:DB4B` uses X16 for event link `FA16`. The temporary bank switch clears `$7E:FA16` before the header and flag words clear. |

## Work per call

The [receipt](p01-neons-reploid.json) contains every call from 514
through 574. Costs exclude the 360 clocks from `$00:D211` to the
trampoline and exclude refresh. Split at `$01:BF41`, `$01:BE2D`
and `$01:BE31`. A is the action path including the trampoline entry,
B the contact work, C the animation tick, D the lifetime and submission
path including return. The release call bypasses all three split points.

| Display | +01/03 | Raw X | Raw Y | VY | Script | Ticks | A | B | C | D | Total |
|---:|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|
| 514 | 02/04 | 164864 | 237440 | 0 | ADC3 | 1 | 816 | 1,068 | 868 | 1,022 | **3,774** |
| 515 | 02/06 | 164864 | 237440 | 0 | ADC3 | 1 | 868 | 1,068 | 976 | 1,022 | **3,934** |
| 516 | 02/08 | 164864 | 237440 | 512 | ADC8 | 7 | 2,868 | 1,068 | 294 | 1,022 | **5,252** |
| 517 | 02/08 | 164864 | 237440 | 512 | ADC8 | 6 | 816 | 1,068 | 294 | 1,022 | **3,200** |
| 523 | 02/08 | 164864 | 237440 | 512 | ADCB | 4 | 816 | 1,068 | 868 | 1,022 | **3,774** |
| 527 | 02/08 | 164864 | 237440 | 512 | ADCE | 3 | 816 | 1,068 | 868 | 1,022 | **3,774** |
| 530 | 02/08 | 164864 | 237440 | 512 | ADD1 | 6 | 816 | 1,068 | 868 | 858 | **3,610** |
| 531 | 02/0A | 164864 | 237440 | 512 | ADD1 | 5 | 1,712 | 1,068 | 294 | 858 | **3,932** |
| 532 | 02/0A | 165248 | 236992 | 448 | ADD1 | 4 | 23,436 | 1,068 | 294 | 858 | **25,656** |
| 536 | 02/0A | 166784 | 235840 | 192 | ADD1 | 6 | 23,436 | 1,068 | 976 | 858 | **26,338** |
| 538 | 02/0A | 167552 | 235648 | 64 | ADD1 | 4 | 23,502 | 1,068 | 294 | 858 | **25,722** |
| 539 | 02/0A | 167936 | 235648 | 0 | ADD1 | 3 | 25,096 | 1,068 | 294 | 858 | **27,316** |
| 540 | 02/0A | 168320 | 235712 | -64 | ADD1 | 2 | 25,114 | 1,068 | 294 | 858 | **27,334** |
| 541 | 02/0A | 168704 | 235840 | -128 | ADD1 | 1 | 25,038 | 1,068 | 294 | 858 | **27,258** |
| 542 | 02/0A | 169088 | 236032 | -192 | ADD1 | 6 | 25,038 | 1,068 | 976 | 858 | **27,940** |
| 543 | 02/0A | 169472 | 236288 | -256 | ADD1 | 5 | 25,038 | 1,068 | 294 | 858 | **27,258** |
| 544 | 02/0C | 169856 | 237376 | -320 | ADD6 | 7 | 20,224 | 1,068 | 294 | 858 | **22,444** |
| 545 | 02/0C | 169856 | 237376 | -320 | ADD6 | 6 | 838 | 1,068 | 294 | 858 | **3,058** |
| 546 | 02/0C | 169856 | 237376 | -320 | ADD6 | 5 | 838 | 1,068 | 294 | 1,022 | **3,222** |
| 551 | 02/0C | 169856 | 237376 | -320 | ADD9 | 7 | 838 | 1,068 | 868 | 1,022 | **3,796** |
| 558 | 02/0C | 169856 | 237376 | -320 | ADDC | 1 | 838 | 1,068 | 868 | 1,022 | **3,796** |
| 559 | 02/08 | 169856 | 237376 | 512 | ADC8 | 7 | 2,766 | 1,068 | 294 | 1,022 | **5,150** |
| 560 | 02/08 | 169856 | 237376 | 512 | ADC8 | 6 | 816 | 1,068 | 294 | 858 | **3,036** |
| 569 | 02/08 | 169856 | 237376 | 512 | ADCB | 1 | 816 | 1,068 | 294 | 1,022 | **3,200** |
| 573 | 04/08 | 169856 | 237376 | 512 | ADD1 | 6 | 816 | 1,068 | 868 | 878 | **3,630** |
| 574 | 00/00 | 169856 | 237376 | 512 | ADD1 | 6 | 742 | 0 | 0 | 0 | **742** |

* The 160 extra clocks on 515 over 514 are 52 for the marker branch
  plus 108 for the animation loop. A simple decrement costs 294,
  advancing to the next entry 868, following a loop 976.
* `+0E` is zero on these live calls. The `$08:D79A` and `$08:D752`
  gates cost 356 and 264 including their JSLs. With descriptor setup
  and returns, the contact section always costs 1,068.
* The first hop makes 13 steps at VX 384. For step n from 1 to 12,
  X = 164864 + 384n and Y = 237440 − 512n + 32n(n + 1), in 1/256
  pixels. On step 13 the floor check leaves X 169856 and Y 237376.
  The stored speeds remain +384 and −320 through the landing.
* A hidden sprite can still occupy its slot. When the narrow X test
  fails, the final section costs 858. An X pass and Y rejection costs
  1,022. Controls with body X 644 place camera X at 676 and 677 to
  cross the narrow boundary, then 708 and 709 to cross the wide one.
  At Y 927 the corresponding camera thresholds are 688/687 and 640/639.
  The linked release costs 742 on the following visit.

## Evidence and reproduction

The [full native replay](p01-moth-full.md) starts at the private
recording's initial state. Across displays 189–574, 386 low WRAM
samples of 8,192 bytes, DMA requests and 14,925 ordinary callbacks
match. The paired recording contains 31,396 callbacks including
weapon hooks across the full route. A second actor-only replay starts
from 513 with event link restored. It takes just the live pre-scroll
camera and player coordinates on entry. All 61 sets of 64 actor
bytes and section timestamps match the integrated path.
The managed check uses initial placement, the player's integer X,
the level's 28 local collision cells and the two blocked displays
484 and 491. Its commands agree on 531 and 544. Lifetime and the
remaining scheduler work need separate implementation checks.

Rows store display, total, four sections, major routine, step, raw X/Y,
signed VX/VY, script, remaining ticks, flags, hop index, wait, command
and both pre-scroll camera coordinates. The 574 position and script
cells are residual data in an inactive slot.

Run `python -B tools/parity/native_x2_neons_reploid.py --verify`
offline and append `--rom` for independent CPU checks with the approved
`XSHARP_TEST_ROM_X2`. Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_reploid.py`.
For full replay append `--private PATH --reference-dir PATH --build PATH`
with the same capture parents as [the satellite control](p01-neons-invisible-satellite.md)
and a trusted Release .NET 9 build including the X2 enemy assembly and
both Hanged Reploid metadata resources. The check verifies the symbols,
nine source files and both embedded metadata digests at `654638a98`.
The local gameplay and shared build uses an XSharp base reference
from `ce0f310a6` and existing source-checked enemy libraries.
Use `--write` instead of `--verify` to regenerate. Keep recordings,
builds and original game data private.
