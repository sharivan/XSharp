# B195 · The first visible Kaiser body on X3 USA

ENG-20261229-16, R48. **Display 6035 is the first with color in
the replacement body.** Its horizontal scroll is 716 (204 modulo
256) and vertical scroll is −512. The map is already present at
5493, the page changes at 5597 and the four records first reach
physical OAM on 6028. A screenshot alone cannot separate these
events. The BG and OBJ colors at the overlap are still identical
when the fade first becomes visible.

## From Cap to the second map

This is a controlled private BSNESv115+ run. Keep display numbers
separate from the [isolated opening clock](b195-doppler-final.md).
Follow the [ascent](b194-doppler-ascent.md) from a cold start.
On display 828 at `$00:9ABC` set the stage, checkpoint and selector
bytes `$1FAE/$1FAF/$1FB5` to 13/1/0. Match the ascent's five memory
domains and all RGBA images through 4088. Advance each dialogue
by holding A while bit 7 of `$1F3F` is set. Tap Y on the 50th
display from Cap entering primary state 2 and every 15 displays
after that while in combat.

At display 4647 the ordinary shot in `$1118` reaches (1975,2731).
The CPU has already selected positive damage before the only HP
intervention. At `$04:CF38` (file `$024F38`) D=`$0D58`, X=`$1118`,
Y=`$0494`, P=`$A4` (A8, X/Y16). Column zero selects
`$06:E4A5+$0494 = $06:E939`. The observer records 32 HP and writes
1 to `$0D7F`. At `$04:CF5C` the recorded HP is 1. The game handles
the lethal response. This shortens Cap's fight. The collision,
linked allocations, scroll, palette and video output are untouched.

The owner `$1F1F=$0D58` and placement `$0D64=$FA98` persist from
4088 through 6547. At 5455 the [palette save](../native-code/x3/x3-shared-05979c.md)
widens A and X/Y with `REP #$30`. At `$05:97A8` (file `$0297A8`)
`MVN $00,$7F` copies 256 bytes, A=`$00FF`, from `$0300` to
`$7F:CB40`. The saved BG row 5 at `$7F:CBE0` matches **all 16
words** from the [ascent source](b195-kaiser-layers.md)
`$0C:E4E8`. The fade had changed this row after Cap's hit and
restored it before the save. The target `$7F:C9E0` is zero on
5455–5534 and equals the saved row on 5535–6348.

The slot becomes `$5F/08` at `$05:97F1` on 5488. Its first
`$05:9948` visit on 5489 requests selector `$DA`. At 5492 the
physical page still differs from the replacement. At 5493 all
1,024 words at VRAM byte `$B000` match the private expansion
of resource `$C2`, descriptor `$06:FAFC` (file `$037AFC`),
stream `$29:C989` (file `$14C989`). Every occupied cell in the
upper and lower sections is high BG2, palette 5. The 123 occupied
cells reference characters 299–418. Both sections share one
32×32 screen at VRAM word `$5800`.

## Selection, scroll and admission

All the following callbacks have D=`$0D58` with 8-bit A, X and Y.
The [opening](../native-code/x3/x3-shared-059948.md) requests the
parts at `$05:9A26` on 5536. The actor and link addresses in
submission order are `$0D58`, `$0D98`, `$0DD8`, `$0E18`. The
three children have IDs `$44/04`, `$44/00`, `$44/02`. Each
`+$3E` points back to `$0D58`. While bit 0 of `+$36` is set the
body has selector `+$12=$0C` and none of the four reach OAM.

```asm
05:9A6E  STA $2108    ; A=$58 selects the single page at $06:2108
05:9A71  LDA #$4C
05:9A73  STA $1EA2    ; $FF80 becomes $FF4C, high byte retained
05:9A76  LDA #$00
05:9A78  STA $1EA4    ; $F400 keeps its high byte
05:9ADA  DEC $39      ; after dialogue, count through zero to $FF
05:9ADC  BPL $9AF5    ; return while N is clear
05:9ADE  LDA #$06
05:9AE0  STA $03      ; palette convergence on later visits
05:9AE2  LDA #$01
05:9AE4  TRB $36      ; clear the child hold
05:9AE6  LDA #$06
05:9AE8  STA $12      ; queue 6 in this same actor pass
```

At 5597 the NMI writes `$210F` low/high `$00/$03` and `$2110`
`$00/$FE` at V=229. The direct `$2108` write at V=260, H=318
comes **after** those pairs. The new horizontal shadow `$B9`
is 752. Display 5598 is the first with that value on the port.
At 5601 the scroll has settled. With foreground (1792,2560),
`$00:E28E` adds half X to `$FF4C` modulo 65536. The map's occupied
columns project to [132,228). See [the camera and NMI instructions](b195-kaiser-layers.md)
at `$00:E118` and `$7E:20D2–20E3`.

On 6027 the child hold clears. `$03:8F70` records all four actors
in queue 6 with low attributes `$39/$39/$39/$29`. There are 24
reserved OAM entries. The first matching transfer at `$7E:2043`
is on 6028. Both palette rows remain black in physical CGRAM
through 6034. The following table uses all 16 words to establish
the final row match and excludes transparent entry zero from
the first black and first nonblack tests.

| Row | Black WRAM | Black CGRAM | First WRAM color | First CGRAM color | WRAM target | CGRAM target |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| BG2 row 5 | 5485 | 5486 | 6034 | 6035 | 6266 | 6267 |
| OBJ row 4 | 5636 | 5637 | 6034 | 6035 | 6266 | 6267 |

WRAM rows `$03A0/$0480` correspond to CGRAM byte offsets
`$A0/$180`. `$05:9AF6` runs on 6028–6283. The HP writes at
`$05:9B25` occur every two displays on 6285–6347. The next
check sees 32 already stored. State 2 starts at 6349, **860**
displays after 5489. The isolated control reached it at visit
827 under different resource, dialog and palette grants.

## Physical priority and the delayed first movement

Each selected display uses the last complete producer admitted
by the OAM transfer. Every entry from that producer and the
hidden tail match physical OAM throughout 5597–6547. `$2102/03`
are zero on transfer. Compare screen (x,y) against BG2 source
(x+HOFS, y+VOFS+1) modulo 256. Count the first opaque physical
OBJ, including reserved slots, and check BG1, BG2 and OBJ
priority in mode `$09` with main mask `$13`, no subscreen and
no color math. The occupancy and tile reads use actual VRAM.
The script checks the winner's CGRAM value against the displayed
RGB at 279,456 points across 48 sampled displays. All fit the
conservative per-line limits. This checks the resulting colors.
Equal-color ties alone give no evidence about which layer won.

`Shared` counts map points covered by one of the four actors
after first-object selection. `Hidden` counts those where high
BG2 wins, all from `$44/02`. `Distinct` requires different RGB
between that object and BG2. The two BG2 columns count all its
winning points and the subset with nonzero color.

| Display | Producer | HOFS,VOFS | BG2 | BG2 colored | Shared | Hidden | Distinct |
| ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 5597 | 5596 | 768,-512 | 5822 | 0 | 0 | 0 | 0 |
| 5598 | 5597 | 752,-512 | 5820 | 0 | 0 | 0 | 0 |
| 5599 | 5598 | 736,-512 | 5820 | 0 | 0 | 0 | 0 |
| 5600 | 5599 | 720,-512 | 5820 | 0 | 0 | 0 | 0 |
| 5601 | 5600 | 716,-512 | 5820 | 0 | 0 | 0 | 0 |
| 6027 | 6026 | 716,-512 | 5781 | 0 | 0 | 0 | 0 |
| 6028 | 6027 | 716,-512 | 4406 | 0 | 1520 | 145 | 0 |
| 6034 | 6033 | 716,-512 | 4406 | 0 | 1520 | 145 | 0 |
| 6035 | 6034 | 716,-512 | 4406 | 4406 | 1520 | 145 | 0 |
| 6347 | 6346 | 716,-512 | 4447 | 4447 | 1530 | 155 | 132 |
| 6350 | 6348 | 716,-512 | 4447 | 4447 | 1530 | 155 | 132 |
| 6417 | 6416 | 716,-496 | 4356 | 4356 | 1621 | 155 | 132 |
| 6501 | 6500 | 751,-447 | 4525 | 4525 | 1452 | 155 | 132 |
| 6542 | 6541 | 792,-447 | 4525 | 4525 | 1452 | 155 | 132 |
| 6543 | 6542 | 793,-447 | 4525 | 4525 | 1447 | 150 | 130 |

On 6035 the earlier `$38/05` record at `$1898` covers 41 map
points, ten in front of `$44/02`. This explains the change
from [1,530 isolated intersections](b195-kaiser-occlusion.md)
to 1,520. At 6347, screen (140,96) has slot 84 from `$44/02`
with CGRAM index 207 behind BG2 index 90. At (163,93) slot 32
from the owner wins over BG2. On 6543 the shot in `$10D8`
precedes the last child at five points.

The last producer before the hold starts at 6348. No further
DMA admission occurs on 6350–6398. The clock `$09CC` stays 162,
the player action stays `$0866`, and the first new list starts at
6398 for display 6399. Then `$09CC` becomes 163 and the action
becomes `$0200`. Counting from the state change advances input
by 49 updates relative to [the isolated wall route](b195-kaiser-wall.md).
The unadjusted release at 6534 misses the body. X reaches zero HP
on 6547 with Kaiser still at 32. This run does not reach
`$05:9E04` or `$05:9E1E` and cannot date Kaiser's defeat.

## Engine checks and reproduction

At XSharp `8a7af9301`, compare the
[hull camera](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigmaHull.cs#L14-L17)
with [the initial 76](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/Controllers/DopplerSigmaBattle.cs#L31).
Using 76 as the complete scroll shifts the page by 128 pixels.
The [builder](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/build/StageEffectResources.targets#L574-L581)
uses `$0C:E40E`, which differs in all 16 words from the observed
target. [All three linked priorities](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X3/DopplerSigmaPart.cs#L26)
are 3 there. Check the two different-color points above after
fixing the page and palette. This is source inspection. No Windows
rendering or equivalent X1 or X2 scene is asserted.

Set `XSHARP_TEST_ROM_X3` to the private USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. From `tools/parity`
use a fresh private directory outside Git and the pinned Linux
BizHawk 2.11 installation.

```sh
python -B linux_x3_kaiser_live.py --base "$XSHARP_TEST_KAISER_LIVE" --capture \
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B linux_x3_kaiser_display.py --base "$XSHARP_TEST_KAISER_LIVE"
```

Add `--write` to the second command to regenerate. The two fresh
starts use Xvfb, muted sound, 100% speed, no skipping, one normal
and one paused after each advance. All 7,501 RGBA images including
frame 0 and every WRAM, VRAM, CGRAM, OAM and APURAM digest match.
Both private runs logged two X11 BadMatch warnings and zero
Waterbox hash mismatches. The comparison pins 375 CPU callbacks,
89,123 device and submission rows, the input sequence, 63 VRAM
snapshots and the room samples. The ROM and CX4 files stay private.

- RGBA sequence SHA-256 `A06060B63C4717D9CB6047AF31636BEC3E1D36B1ADD476BB6B1DE4F8D895591F`
- Domain CSV SHA-256 `1725C4B53CA7B1437DA3676DC20DCD70E4226FB02645848B7920ADE3C884F346`
