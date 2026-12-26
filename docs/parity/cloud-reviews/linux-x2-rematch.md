# X2 USA stage 12, the two pads to Bubble Crab

The first shared water height in the rematch is 1263. The reader consumes it one gameplay visit later. On this route the prior shared word is zero. A retained low byte equal to 112 in the [isolated control](../native-crab-waterline/README.md) is still a separate condition.

## Route and clock

Use Linux BizHawk 2.11 BSNESv115+ with the pinned X2 USA image and the matching CX4. Start from power on. On the first `$00:979A` at counter 1148 set stage `$1FAD=12` (decimal), `$1FAE=3` and eight weapon words `$1FBA..1FC9` to `$DC00`. The title path leaves `$09CC` at decimal 58. This prepares access to the fortress. It does not supply either checkpoint selector, the rematch mask, actor positions, movement, water height, transfer request or resource completion.

Count t from the first `$00:98F6` in each room. A PC observation sees the advance counter before the corresponding image. The first counters are 1391, 1905 and 2286. For room 0 hold Right on t40–394 and add B from t45 except when t modulo 28 is 16. For room 1 hold Left on t40–239 and B on t40–69, 72–98 and 165–172. Use neutral inputs in room 4.

| From | Pad WRAM | t | Advance | PC | X at PC | X after advance | Selector | Request |
| ---: | --- | ---: | ---: | --- | --- | --- | ---: | --- |
| 0 | `1518` | 344 | 1736 | `2A:F06E` | (192, 415) | (200, 410) | 0 | `00` |
| 0 | `1518` | 346 | 1738 | `2A:F084` | (200, 415) | (200, 415) | 0 | `00` |
| 0 | `1518` | 370 | 1762 | `2A:F0A0` | (223, 415) | (223, 415) | 0 | `00` |
| 0 | `1518` | 394 | 1786 | `2A:F0DB` | (224, 415) | (224, 415) | 1 | `80` |
| 1 | `15D8` | 182 | 2088 | `2A:F06E` | (352, 894) | (344, 890) | 1 | `00` |
| 1 | `15D8` | 191 | 2097 | `2A:F084` | (344, 895) | (344, 895) | 1 | `00` |
| 1 | `15D8` | 215 | 2121 | `2A:F0A0` | (367, 895) | (367, 895) | 1 | `00` |
| 1 | `15D8` | 239 | 2145 | `2A:F0DB` | (368, 895) | (368, 895) | 4 | `80` |

Each `$2A:F0DB` (file `$1570DB`) writes `$1FB4` and `$2A:F0E0` writes `$1F36=$80`. `$00:9932` follows in the same advance and `$D2` becomes `$0E`. The first pad is `$0D/01` at (200,410), the second `$0D/04` at (344,890). The last position in each group reflects the shake sequence. The mask `$1FD9` stays clear. The `$00:DA55..DA6D` observations bracket the clear at counters 1817–1818 and 2176–2177. Both preserve the selector, clear the request and show shared `$1F40=0` at both ends. That last observation alone cannot distinguish clearing zero from preserving it.

## Room 4

The homes are (128,768), (512,768) and (304,1088), with cameras (0,768), (384,768) and (256,1024). The destination uses `$1F18=4`. The first reader visit at counter 2257 precedes admission of the boss at `$07:C0BF` (file `$03C0BF`). On advance 2286 the latch `$1F39` changes from 0 to 1. The body at `$0D18` starts despite `$1FBD=$DC`.

On advances 2287–2316 `$09CC` stays at 182, player action `$22`, shared height zero, reader height 626 and scroll 8. The frontend lag flag stays clear on all 30. During this interval `$02:E389` is observed at counter 2314. Do not equate its visit or the display counter with a new controller tick. On counter 2316 the order is `$07:C0FC`, `$07:C1A5`, `$02:E389` and `$04:D924`.

| t | Advance | $09CC | Prior $1F40 | $182C | BG3 VOFS | Private $1840 | Shared $1F40 |
| ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: |
| 1 | 2317 | 183 | 0 | 626 | `0008` | 1264 | 0 |
| 2 | 2318 | 184 | 0 | 626 | `0008` | 1263 | 1263 |
| 3 | 2319 | 185 | 1263 | 1263 | `FF11` | 1262 | 1262 |
| 4 | 2320 | 186 | 1262 | 1262 | `FF12` | 1261 | 1261 |
| 128 | 2444 | 54 | 1138 | 1138 | `FF8E` | 1137 | 1137 |
| 129 | 2445 | 55 | 1137 | 1137 | `FF8F` | 1136 | 1136 |
| 130 | 2446 | 56 | 1136 | 1136 | `FF90` | 1136 | 1136 |
| 131 | 2447 | 57 | 1136 | 1136 | `FF90` | 1136 | 1136 |
| 176 | 2492 | 102 | 1136 | 1136 | `FF90` | 1136 | 1136 |

The writer `$1C/04` at `$1838` starts beside reader `$20` at `$1818`. On t1 the body is (464,1088), image 14, marker `$80`. Its barrier at `$0D58` links back to `$0D18`. X is (304,1088), image 27, marker `$82`. On t2 the reader still sees zero. At `$04:DA2D` (file `$025A2D`) the new private integer is 1263, the old shared value is zero and the following state has 1263 in both fields. There are 128 consecutive stores through t129. At t130 writer phase 4 becomes 2. Image numbers in the [receipt](linux-x2-rematch.json) use the low seven bits of `+$17`. Markers are the entire byte at `+$0F`. These are slot observations.

## Image alignment

A separate route disables only BG3. The game state log and all sampled WRAM, VRAM, CGRAM, OAM and APURAM hashes must agree. Compare the 256×224 RGB5 images at normal speed. Use the preceding BG3 scroll, screen masks and BG2 positions with the current tiles and colors. The vertical address includes the one-line PPU offset. A transparent BG3 texel leaves the observed lower color. A visible one mixes by per-channel floor average with a nontransparent lower layer. A missing second operand leaves the full water color. In these samples the backdrop has no equal solid palette entry.

On 2317 TM/TS are still `$15/$13` on screen. BG2 can be the second operand even where the view without BG3 shows the backdrop. At 658 such pixels use BG2 scroll (0,1024), before the change to (16,1176). Another 1,264 show full water. On 2318 TS is `$11`. On 2319 the newly calculated vertical scroll is still one image early.

| Advance | Prior VOFS | Current VOFS | First changed row | Changed dots | Prior misses | Current misses |
| ---: | --- | --- | ---: | ---: | ---: | ---: |
| 2317 | `0008` | `0008` | 0 | 56,596 | 0 | 0 |
| 2318 | `0008` | `0008` | 0 | 56,606 | 0 | 0 |
| 2319 | `0008` | `FF11` | 0 | 56,606 | 0 | 56,606 |
| 2320 | `FF11` | `FF12` | none | 0 | 0 | 0 |
| 2321 | `FF12` | `FF13` | none | 0 | 0 | 0 |
| 2322 | `FF13` | `FF14` | none | 0 | 0 | 0 |
| 2323 | `FF14` | `FF15` | none | 0 | 0 | 0 |
| 2442 | `FF8B` | `FF8C` | 116 | 27,155 | 0 | 1,387 |
| 2443 | `FF8C` | `FF8D` | 115 | 27,397 | 0 | 1,389 |
| 2444 | `FF8D` | `FF8E` | 114 | 27,648 | 0 | 1,389 |
| 2445 | `FF8E` | `FF8F` | 113 | 27,914 | 0 | 1,390 |
| 2446 | `FF8F` | `FF90` | 112 | 28,172 | 0 | 1,394 |
| 2447 | `FF90` | `FF90` | 111 | 28,429 | 0 | 0 |
| 2448 | `FF90` | `FF90` | 111 | 28,429 | 0 | 0 |

The prior-scroll calculation matches 802,816 sampled dots. Substituting the current BG3 scroll alone misses 63,555. This comparison uses the no-BG3 image as a measured input. It does not model every priority case or compare a complete scene to XSharp.

## Reproduction

Use `python -B tools/parity/linux_x2_rematch.py FIRST --repeat SECOND` on two separate private directories. Add `--markdown` for this guide. To collect each directory use `--capture --private-recipes RECIPES --emulator PATH/EmuHawk.exe --rom X2 --cx4 CX4 --timeout 2600`. The directory must be new and outside Git. The reviewed private recipes are `pads.lua` and `no-water.lua`. Do not publish the emulator, ROM, firmware, images or memory blocks.
