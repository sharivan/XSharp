# X2 — Projectile $2F from stage 05 actor $67, paired spawners and completion signals

X2 USA maps $80:FA37 ID $2F to seven subtypes through $2A:EA40. The verified external parent is stage $05 placement 50, type 3 ID $67. Its intro sends 13 pairs toward X $0EC0 using a shared down-counter. A later pattern can generate four inward movers, each adding one to the same byte after 16 movement visits. The parent tests equality with two. Neither the parent nor the paired spawners check how many allocations succeeded. The projectile pool itself has no direct stage family.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F26 | 1 | Projectile pass gate, read before the pass and after every slot. | `80:CECA`, `80:D169`, `80:D197` |
| Projectile at D | +$00 | 1 | Nonzero activity admits the ordinary pass. Negative activity admits the restricted update. Allocation requires a zero word including state. | `80:D162`, `80:D184`, `00:DB21`, `2A:E5B1` |
| Projectile at D | +$0A | 1 | Pool-local ID $2F copied from the caller's A byte. | `80:D1BA`, `2A:E5A2`, `2A:E5B7` |
| Projectile at D | +$0E | 1 | Presentation bit 7 is cleared before dispatch and tested on the restricted fallback. | `80:D18F`, `80:D1B8`, `00:DB6D` |
| Projectile at D | +$22 | 2 | Prior integer X snapshot made only by the ordinary pass. | `80:D1AC`, `80:D1AE` |
| Projectile at D | +$24 | 2 | Prior integer Y snapshot made only by the ordinary pass. | `80:D1B0`, `80:D1B2` |
| Absolute scratch | $0000 | 3 | Saved ID, subtype and parameter in order. These bytes survive the physical allocation scan. | `2A:E5A2`, `2A:E5A5`, `2A:E5A8`, `2A:E5B4`, `2A:E5BA`, `2A:E5C0` |
| Projectile at D | +$0B | 1 | Even byte offset from the caller's X. Seven words cover $00 through $0C. No range test occurs at dispatch. | `2A:E5A5`, `2A:E5BD`, `2A:EA40`, `2A:EA42` |
| Projectile at D | +$11 | 1 | Inherited caller flags, copied through both generations. | `2A:E5D0`, `2A:E5D2` |
| Projectile at D | +$16 | 1 | Inherited control family used with subtype-specific selectors. | `2A:E5CB`, `2A:E5CD`, `2A:EA63`, `2A:EAAC`, `2A:EAF7`, `2A:EBAF`, `2A:EC19` |
| Projectile at D | +$18 | 1 | Inherited caller byte. Its presentation role is not needed to determine direction. | `2A:E5C6`, `2A:E5C8` |
| Projectile at D | +$05 | 2 | Integer X copied from the producer. Some subtypes replace or shift it before motion. Low fraction at +$04 survives the copy. | `2A:E5D7`, `2A:E5D9`, `2A:EB8A`, `2A:EBA9`, `2A:EBFD`, `2A:EC3B` |
| Projectile at D | +$08 | 2 | Integer Y copied from the producer. All three moving branches explicitly zero vertical velocity. | `2A:E5DC`, `2A:E5DE`, `2A:EAED`, `2A:EBA3`, `2A:EC13` |
| Projectile at D | +$01 | 1 | Even state displacement. Common setup enters two. Four clears the record on the next dispatch. | `2A:EE5F`, `2A:EA53`, `2A:EA8D`, `2A:EAB6`, `2A:EB09`, `2A:EB45`, `2A:EB73`, `2A:EBCA`, `2A:EC44` |
| Projectile at D | +$02 | 1 | Subtype zero's local marker or wait substate. Cleared on every subtype's setup. | `2A:EE61`, `2A:EA67`, `2A:EA83` |
| Projectile at D | +$0F | 1 | Control marker. Subtype zero tests bit 7 after updating the control timer. | `2A:EA74`, `2A:EA78`, `2A:EA7A` |
| Projectile at D | +$12 | 1 | Presentation queue. Common setup clears it and the visible moving or blinking variants choose six. | `2A:EE4D`, `2A:EAA4`, `2A:EADD`, `2A:EB86`, `2A:EBDF` |
| Projectile at D | +$1A | 2 | Signed 8.8 X speed. Outward and return movers use magnitude $0800. The fixed-center route reads the magnitude from the data bank. | `2A:EAEB`, `2A:EBA1`, `2A:EC05`, `2A:EC11` |
| Projectile at D | +$1C | 2 | Upward speed explicitly cleared for all three moving subtypes. | `2A:EAED`, `2A:EBA3`, `2A:EC13` |
| Projectile at D | +$1E | 2 | Both byte acceleration magnitudes cleared together by separate byte stores. | `2A:EE59`, `2A:EE5B` |
| Projectile at D | +$26 | 3 | Setup assigns the consecutive bytes 1, 1 and 0. Their consumers are outside this controller. | `2A:EE51`, `2A:EE53`, `2A:EE57` |
| Projectile at D | +$30 | 1 | Cleared in every subtype's setup. | `2A:EE55` |
| Projectile at D | +$37 | 1 | Original Y parameter. Controls parity and direction. For subtype $0C the upper even part is a byte offset and the low bit chooses the side. | `2A:E5C3`, `2A:EABD`, `2A:EAE4`, `2A:EB94`, `2A:EBE1`, `2A:EBFF`, `2A:EE77` |
| Projectile at D | +$38 | 1 | Predecrement timer. Ten for subtype two, 24 for four. Pair producers start at one and reload fifteen. | `2A:EAA8`, `2A:EAB0`, `2A:EAF3`, `2A:EB03`, `2A:EB22`, `2A:EB2B`, `2A:EB59` |
| Projectile at D | +$39 | 1 | Remaining pair attempts. Starts at two and falls even if the pool was full. | `2A:EB1E`, `2A:EB3F`, `2A:EB6D` |
| Projectile at D | +$3E | 2 | Inherited integer goal X, compared after each subtype $0A motion step. | `2A:EB8C`, `2A:EBBF` |
| WRAM | $09CC | 1 | Global phase byte. Its bottom bit gates presentations only. Its bottom two bits govern the parent subtype-two requests. | `2A:EAB9`, `2A:EABC`, `2A:EE73`, `2A:EE76`, `2A:E60C`, `2A:E60F` |
| ROM bank $06 | $E254 | 26 | Thirteen speed words indexed by parameters $00,$02,...,$18 after masking. With inherited X fractions, the first qualifying updates for the pairs are 18,17,15,14,13,12,12,11,10,10,9,9,9 respectively on both sides. | `2A:EC01`, `2A:EC05`, `2A:EC2B`, `2A:EC33` |
| WRAM | $1F60 | 1 | Phase-local shared byte. Subtype $0C decrements from two, subtype zero writes one and waits for $FF, and subtype $0A increments from zero. Parent waits respectively for zero, nonzero or exactly two. | `2A:E098`, `2A:EC3F`, `2A:E0A0`, `2A:E16C`, `2A:EA7E`, `2A:E174`, `2A:E1A4`, `2A:EA86`, `2A:E486`, `2A:EBC5`, `2A:E4A0` |
| Parent $67 | +$01 | 1 | Lifetime state index in the type 3 record. State zero covers the introduction and two covers active attacks. | `2A:DF28`, `2A:E1A9` |
| Parent $67 | +$02 | 1 | Even action offset within the selected lifetime table. | `2A:DF35`, `2A:E0D6`, `2A:E1AB`, `2A:E1BF` |
| Parent $67 | +$03 | 1 | Even substate offset selecting the next request, wait or advance. | `2A:E042`, `2A:E09D`, `2A:E0C3`, `2A:E139`, `2A:E171`, `2A:E240`, `2A:E38A`, `2A:E49D`, `2A:E4B8` |
| Parent $67 | +$34 | 1 | Rotating three-byte index during fixed-center pairs. Later reused for byte delays. | `2A:E051`, `2A:E0A9`, `2A:E0B9`, `2A:E17B`, `2A:E182`, `2A:E41B`, `2A:E426`, `2A:E449`, `2A:E456` |
| Parent $67 | +$35 | 1 | Even pair parameter 0 through 24 on introduction. Later reused as an alternating bit for subtype two. | `2A:E04D`, `2A:E087`, `2A:E090`, `2A:E0A5`, `2A:E0A7`, `2A:E0BD`, `2A:E272`, `2A:E617`, `2A:E620` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA95` | `83 FB` | `80` | `80:FB83` | `80:D1BE` | $FA37 + 2 * $2F in program bank $80. |
| `80:FB84` | `40 EA 2A` | encoded | `2A:EA40` | `80:FB83` | 24-bit projectile handler operand. |
| `2A:EA45` | `53 EA` | `2A` | `2A:EA53` | `2A:EA42` | $00 waits for a marker then a parent release. |
| `2A:EA47` | `94 EA` | `2A` | `2A:EA94` | `2A:EA42` | $02 alternates presentation by parity. |
| `2A:EA49` | `CD EA` | `2A` | `2A:EACD` | `2A:EA42` | $04 moves outward. |
| `2A:EA4B` | `0E EB` | `2A` | `2A:EB0E` | `2A:EA42` | $06 emits two pairs of outward movers. |
| `2A:EA4D` | `48 EB` | `2A` | `2A:EB48` | `2A:EA42` | $08 emits two pairs of inward movers. |
| `2A:EA4F` | `76 EB` | `2A` | `2A:EB76` | `2A:EA42` | $0A returns toward the inherited origin. |
| `2A:EA51` | `CF EB` | `2A` | `2A:EBCF` | `2A:EA42` | $0C approaches fixed X $0EC0. |
| `2A:EA58` | `5E EA` | `2A` | `2A:EA5E` | `2A:EA55` | Marker exchange setup. |
| `2A:EA5A` | `67 EA` | `2A` | `2A:EA67` | `2A:EA55` | Marker exchange update. |
| `2A:EA5C` | `90 EA` | `2A` | `2A:EA90` | `2A:EA55` | Pending state four clears the slot. |
| `2A:EA99` | `9F EA` | `2A` | `2A:EA9F` | `2A:EA96` | Stationary parity setup. |
| `2A:EA9B` | `B0 EA` | `2A` | `2A:EAB0` | `2A:EA96` | Stationary parity update. |
| `2A:EA9D` | `90 EA` | `2A` | `2A:EA90` | `2A:EA96` | Pending state four clears the slot. |
| `2A:EAD2` | `D8 EA` | `2A` | `2A:EAD8` | `2A:EACF` | Outward travel setup. |
| `2A:EAD4` | `FF EA` | `2A` | `2A:EAFF` | `2A:EACF` | Outward travel update. |
| `2A:EAD6` | `90 EA` | `2A` | `2A:EA90` | `2A:EACF` | Pending state four clears the slot. |
| `2A:EB13` | `19 EB` | `2A` | `2A:EB19` | `2A:EB10` | Outward pair producer setup. |
| `2A:EB15` | `25 EB` | `2A` | `2A:EB25` | `2A:EB10` | Outward pair producer update. |
| `2A:EB17` | `90 EA` | `2A` | `2A:EA90` | `2A:EB10` | Pending state four clears the slot. |
| `2A:EB4D` | `19 EB` | `2A` | `2A:EB19` | `2A:EB4A` | Inward pair producer setup. |
| `2A:EB4F` | `53 EB` | `2A` | `2A:EB53` | `2A:EB4A` | Inward pair producer update. |
| `2A:EB51` | `90 EA` | `2A` | `2A:EA90` | `2A:EB4A` | Pending state four clears the slot. |
| `2A:EB7B` | `81 EB` | `2A` | `2A:EB81` | `2A:EB78` | Return to origin setup. |
| `2A:EB7D` | `B7 EB` | `2A` | `2A:EBB7` | `2A:EB78` | Return to origin update. |
| `2A:EB7F` | `90 EA` | `2A` | `2A:EA90` | `2A:EB78` | Pending state four clears the slot. |
| `2A:EBD4` | `DA EB` | `2A` | `2A:EBDA` | `2A:EBD1` | Fixed center approach setup. |
| `2A:EBD6` | `21 EC` | `2A` | `2A:EC21` | `2A:EBD1` | Fixed center approach update. |
| `2A:EBD8` | `90 EA` | `2A` | `2A:EA90` | `2A:EBD1` | Pending state four clears the slot. |
| `2A:EA70` | `74 EA` | `2A` | `2A:EA74` | `2A:EA69` | Advance and test the control marker. |
| `2A:EA72` | `86 EA` | `2A` | `2A:EA86` | `2A:EA69` | Wait for a negative parent signal. |
| `80:FC5C` | `54 FE` | `80` | `80:FE54` | `80:D225` | Parent word $FB8E + 2 * $67. |
| `80:FE55` | `28 DF 2A` | encoded | `2A:DF28` | `80:FE54` | Long parent operand. |
| `2A:DF2D` | `35 DF` | `2A` | `2A:DF35` | `2A:DF2A` | Introduction. |
| `2A:DF2F` | `B0 E1` | `2A` | `2A:E1B0` | `2A:DF2A` | Active phase. |
| `2A:DF31` | `4E E5` | `2A` | `2A:E54E` | `2A:DF2A` | Defeat poll outside these producers. |
| `2A:DF33` | `68 E5` | `2A` | `2A:E568` | `2A:DF2A` | Replacement outside these producers. |
| `2A:DF3A` | `44 DF` | `2A` | `2A:DF44` | `2A:DF37` | Initial request. |
| `2A:DF3C` | `85 DF` | `2A` | `2A:DF85` | `2A:DF37` | Preliminary sequence. |
| `2A:DF3E` | `42 E0` | `2A` | `2A:E042` | `2A:DF37` | Fixed-center pairs. |
| `2A:DF40` | `DE E0` | `2A` | `2A:E0DE` | `2A:DF37` | Intervening transition. |
| `2A:DF42` | `39 E1` | `2A` | `2A:E139` | `2A:DF37` | Marker exchange. |
| `2A:E047` | `4D E0` | `2A` | `2A:E04D` | `2A:E044` | Initialize the sequence. |
| `2A:E049` | `83 E0` | `2A` | `2A:E083` | `2A:E044` | Request two subtype $0C slots. |
| `2A:E04B` | `A0 E0` | `2A` | `2A:E0A0` | `2A:E044` | Await the pair. |
| `2A:E142` | `4A E1` | `2A` | `2A:E14A` | `2A:E13B` | Start selector two. |
| `2A:E144` | `55 E1` | `2A` | `2A:E155` | `2A:E13B` | Produce a subtype-zero child. |
| `2A:E146` | `74 E1` | `2A` | `2A:E174` | `2A:E13B` | Await its signal. |
| `2A:E148` | `82 E1` | `2A` | `2A:E182` | `2A:E13B` | Timed release. |
| `2A:E1D3` | `DF E1` | `2A` | `2A:E1DF` | `2A:E1C1` | Choose an action. |
| `2A:E1D5` | `40 E2` | `2A` | `2A:E240` | `2A:E1C1` | Periodic subtype-two path. |
| `2A:E1D7` | `BF E2` | `2A` | `2A:E2BF` | `2A:E1C1` | Other action. |
| `2A:E1D9` | `EF E2` | `2A` | `2A:E2EF` | `2A:E1C1` | Other action. |
| `2A:E1DB` | `8A E3` | `2A` | `2A:E38A` | `2A:E1C1` | Pair-producing actions. |
| `2A:E1DD` | `EA E4` | `2A` | `2A:E4EA` | `2A:E1C1` | Different projectile ID $30. |
| `2A:E245` | `49 E2` | `2A` | `2A:E249` | `2A:E242` | Initialize the alternation. |
| `2A:E247` | `7F E2` | `2A` | `2A:E27F` | `2A:E242` | Call the periodic producer after moving. |
| `2A:E38F` | `9F E3` | `2A` | `2A:E39F` | `2A:E38C` | Initial movement. |
| `2A:E391` | `D7 E3` | `2A` | `2A:E3D7` | `2A:E38C` | Motion update. |
| `2A:E393` | `FA E3` | `2A` | `2A:E3FA` | `2A:E38C` | Wait for marker. |
| `2A:E395` | `22 E4` | `2A` | `2A:E422` | `2A:E38C` | Request subtype six. |
| `2A:E397` | `56 E4` | `2A` | `2A:E456` | `2A:E38C` | Request subtype eight. |
| `2A:E399` | `A0 E4` | `2A` | `2A:E4A0` | `2A:E38C` | Test exact arrival count. |
| `2A:E39B` | `BB E4` | `2A` | `2A:E4BB` | `2A:E38C` | Continue movement. |
| `2A:E39D` | `DD E4` | `2A` | `2A:E4DD` | `2A:E38C` | Finish. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | A nonzero gate selects the restricted loop. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Scan from the first physical slot. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Call the restricted pass. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Children created here miss the earlier projectile scan. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Save the old coordinates before dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Dispatch negative activity without a fresh coordinate snapshot. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Present without advancing the subtype. |
| `2A:E5AC` | `1C DB 00` | encoded | `00:DB1C` | `2A:E5AB` | Allocation returns M8 X16 with Z indicating success. |
| `2A:EA5F` | `4D EE` | `2A` | `2A:EE4D` | `2A:EA5E` | Run common setup. |
| `2A:EA64` | `90 C6 08` | encoded | `08:C690` | `2A:EA63` | Start selector three. The far service restores DB and P before returning. |
| `2A:EA6D` | `59 D8 00` | encoded | `00:D859` | `2A:EA6C` | Present after either local return, including a pending retirement. |
| `2A:EA75` | `73 C6 08` | encoded | `08:C673` | `2A:EA74` | Advance control first, preserving register widths. |
| `2A:EA91` | `67 DB 00` | encoded | `00:DB67` | `2A:EA90` | Clear this slot on the dispatch after state four was written. |
| `2A:EAA0` | `4D EE` | `2A` | `2A:EE4D` | `2A:EA9F` | Run common setup. |
| `2A:EAAD` | `90 C6 08` | encoded | `08:C690` | `2A:EAAC` | Start selector four without a presentation call here. |
| `2A:EAC4` | `59 D8 00` | encoded | `00:D859` | `2A:EAC3` | Present on odd ticks. |
| `2A:EACA` | `59 D8 00` | encoded | `00:D859` | `2A:EAC9` | Present on even ticks. |
| `2A:EAD9` | `4D EE` | `2A` | `2A:EE4D` | `2A:EAD8` | Run common setup. |
| `2A:EAF8` | `90 C6 08` | encoded | `08:C690` | `2A:EAF7` | Start selector four. |
| `2A:EAFC` | `59 D8 00` | encoded | `00:D859` | `2A:EAFB` | Present immediately without a movement step. |
| `2A:EB00` | `AF D9 00` | encoded | `00:D9AF` | `2A:EAFF` | Integrate then restore P. |
| `2A:EB0C` | `73 EE` | `2A` | `2A:EE73` | `2A:EB0B` | Test parity even on the last movement. |
| `2A:EB1A` | `4D EE` | `2A` | `2A:EE4D` | `2A:EB19` | Reset the slot. |
| `2A:EB34` | `A2 E5` | `2A` | `2A:E5A2` | `2A:EB33` | First independent allocation. |
| `2A:EB3D` | `A2 E5` | `2A` | `2A:E5A2` | `2A:EB3C` | Attempt the second even if the first failed. |
| `2A:EB62` | `A2 E5` | `2A` | `2A:E5A2` | `2A:EB61` | Request the negative starting offset with positive speed. |
| `2A:EB6B` | `A2 E5` | `2A` | `2A:E5A2` | `2A:EB6A` | Request the positive starting offset with negative speed. |
| `2A:EB82` | `4D EE` | `2A` | `2A:EE4D` | `2A:EB81` | Run common setup. |
| `2A:EBB0` | `90 C6 08` | encoded | `08:C690` | `2A:EBAF` | Initialize selector ten. |
| `2A:EBB4` | `59 D8 00` | encoded | `00:D859` | `2A:EBB3` | Present the initial displaced position. |
| `2A:EBB8` | `AF D9 00` | encoded | `00:D9AF` | `2A:EBB7` | Integrate before the test. |
| `2A:EBCD` | `73 EE` | `2A` | `2A:EE73` | `2A:EBCC` | Apply the same parity rule as the outward mover. |
| `2A:EE7E` | `59 D8 00` | encoded | `00:D859` | `2A:EE7D` | Tail-call presentation. |
| `2A:EBDB` | `4D EE` | `2A` | `2A:EE4D` | `2A:EBDA` | Run common setup. |
| `2A:EC1A` | `90 C6 08` | encoded | `08:C690` | `2A:EC19` | Start selector zero. |
| `2A:EC1E` | `59 D8 00` | encoded | `00:D859` | `2A:EC1D` | Present at the displaced X. |
| `2A:EC22` | `AF D9 00` | encoded | `00:D9AF` | `2A:EC21` | Integrate before the distance test. |
| `2A:EC49` | `59 D8 00` | encoded | `00:D859` | `2A:EC48` | Present even on the snap visit. |
| `2A:E08A` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E089` | Request the left side. |
| `2A:E094` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E093` | Request the right side. |
| `2A:E0DB` | `59 D8 00` | encoded | `00:D859` | `2A:E0DA` | Present the actor. |
| `2A:E13F` | `59 D8 00` | encoded | `00:D859` | `2A:E13E` | Present after the selected routine returns. |
| `2A:E156` | `73 C6 08` | encoded | `08:C673` | `2A:E155` | Advance the parent control timer. |
| `2A:E160` | `1E 85 00` | encoded | `00:851E` | `2A:E15F` | Queue the control request. |
| `2A:E16A` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E169` | Attempt the allocation. |
| `2A:E19A` | `1E 85 00` | encoded | `00:851E` | `2A:E199` | Queue a control request. |
| `2A:E19F` | `02 DD 08` | encoded | `08:DD02` | `2A:E19E` | Call the player status service. |
| `2A:E1CD` | `52 D7 08` | encoded | `08:D752` | `2A:E1CC` | JSL direct operand. |
| `2A:E1D1` | `44 E6` | `2A` | `2A:E644` | `2A:E1D0` | Continue outside the child producers. |
| `2A:E280` | `5A B7 29` | encoded | `29:B75A` | `2A:E27F` | Update the parent position. |
| `2A:E284` | `0C E6` | `2A` | `2A:E60C` | `2A:E283` | Test the global phase before the subsequent proximity logic. |
| `2A:E61A` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E619` | Attempt one slot. |
| `2A:E423` | `19 D9 00` | encoded | `00:D919` | `2A:E422` | Apply the parent's motion. |
| `2A:E431` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E430` | Request it with parameter zero. |
| `2A:E440` | `42 CB 08` | encoded | `08:CB42` | `2A:E43F` | Read the random byte. |
| `2A:E44E` | `1E 85 00` | encoded | `00:851E` | `2A:E44D` | Queue a control request. |
| `2A:E472` | `BA E6` | `2A` | `2A:E6BA` | `2A:E471` | Install the parent descriptor. |
| `2A:E475` | `23 E6` | `2A` | `2A:E623` | `2A:E474` | Adjust X for side contact. |
| `2A:E484` | `A2 E5` | `2A` | `2A:E5A2` | `2A:E483` | Request the child with parameter zero. |
| `2A:E498` | `1E 85 00` | encoded | `00:851E` | `2A:E497` | Queue a control request. |
| `2A:E4B3` | `90 C6 08` | encoded | `08:C690` | `2A:E4B2` | Reset the control selector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E254` | `036254` | `2A:EC05` | 13 | 2 | 2 | 26 | Each pair uses one 16-bit speed. Odd ordinals negate it. |
| `06:DC5F` | `035C5F` | `2A:E446` | 8 | 1 | 1 | 8 | Delay after the outgoing subtype-six copy. The index is a draw masked with seven. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Schedule the projectile pass before the type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; A clear gate selects ordinary processing.
80:CECF   8   8   JSR $D17C         ; A nonzero gate selects the restricted loop.
80:CED2   8   8   BRA $80:CED7      ; Skip the ordinary call.
```

### 80:CED4

Ordinary projectile call.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Scan from the first physical slot.
```

### 80:CEE4

Type 3 selection later in the same scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; A zero gate selects the full type 3 pass.
80:CEE9   8   8   JSR $D1E3         ; Call the restricted pass.
80:CEEC   8   8   BRA $80:CEF1      ; Skip the ordinary call.
```

### 80:CEEE

Ordinary parent pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Children created here miss the earlier projectile scan.
```

### 80:D15A

Full projectile pass over eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin at $1318.
80:D15F  16   8   TCD               ; Install D.
80:D160  16   8   SEP #$30          ; Byte registers at each slot.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Bypass inactive slots.
80:D166   8   8   JSR $D1AA         ; Save the old coordinates before dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A gate change switches the advance path.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Add the $40 stride.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Continue below $1518 exclusive.
80:D179  16   8   SEP #$30          ; Return in byte mode.
80:D17B   8   8   RTS
```

### 80:D17C

Restricted pass over the same records.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Use byte registers.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty records.
80:D188   8   8   BPL $80:D18F      ; Positive activity bypasses logic.
80:D18A   8   8   JSR $D1B4         ; Dispatch negative activity without a fresh coordinate snapshot.
80:D18D   8   8   BRA $80:D197      ; Rejoin the loop test.
```

### 80:D18F

Restricted presentation fallback and loop advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip presentation unless status bit 7 is set.
80:D193   8   8   JSL $00D859       ; Present without advancing the subtype.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A cleared gate resumes ordinary progression.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Add $40.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Repeat through base $14D8.
80:D1A7  16   8   SEP #$30          ; Restore byte widths.
80:D1A9   8   8   RTS
```

### 80:D1AA

Shared pool jump in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y.
80:D1B4  16   8   SEP #$20          ; Restricted calls enter here with X8. Both paths select byte A.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear presentation bit 7.
80:D1BA   8   8   LDA $0A           ; Load the local ID.
80:D1BC   8   8   ASL A             ; Double it to get a word offset.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; ID $2F reads $80:FA95.
```

### 80:FB83

Far bridge from the projectile word table.

```asm
; Source    M   X   Instruction       Interpretation
80:FB83   8   8   JSL $2AEA40       ; Enter $2A:EA40 with D on this projectile and M8 X8.
80:FB87   8   8   RTS               ; After the long return, resume the outstanding local scan call.
```

### 00:DB1C

Search the projectile pool for the first zero activity and state word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Widen both registers.
00:DB1E  16  16   LDX #$1318        ; Start with $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; On success leave X on the free base.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop at $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1 and Z clear with X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared success return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. X remains 16 bits.
00:DB01   8  16   RTL
```

### 2A:E5A2

Spawn interface used by the actor and the projectile spawners.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5A2   8   8   STA $0000         ; Save the byte ID in absolute scratch.
2A:E5A5   8   8   STX $0001         ; Save the even subtype from X.
2A:E5A8   8   8   STY $0002         ; Save the parameter from Y.
2A:E5AB   8   8   JSL $00DB1C       ; Allocation returns M8 X16 with Z indicating success.
```

### 2A:E5AF

Create the child only on success.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5AF   8  16   BNE $2A:E5E1      ; Exhaustion bypasses every slot write.
2A:E5B1   8  16   INC $0000,X       ; Activate the free record.
2A:E5B4   8  16   LDA $0000
2A:E5B7   8  16   STA $000A,X       ; Install the requested ID.
2A:E5BA   8  16   LDA $0001
2A:E5BD   8  16   STA $000B,X       ; Install subtype.
2A:E5C0   8  16   LDA $0002
2A:E5C3   8  16   STA $0037,X       ; Save the caller parameter in +$37.
2A:E5C6   8  16   LDA $18
2A:E5C8   8  16   STA $0018,X       ; Copy +$18.
2A:E5CB   8  16   LDA $16
2A:E5CD   8  16   STA $0016,X       ; Inherit the control family.
2A:E5D0   8  16   LDA $11
2A:E5D2   8  16   STA $0011,X       ; Copy the caller flags.
2A:E5D5   8  16   REP #$20
2A:E5D7  16  16   LDA $05
2A:E5D9  16  16   STA $0005,X       ; Copy integer X only.
2A:E5DC  16  16   LDA $08
2A:E5DE  16  16   STA $0008,X       ; Copy integer Y only.
2A:E5E1  16  16   SEP #$30          ; Success arrives M16 X16 and failure M8 X16. Both return in byte mode.
```

### 2A:E5E3

Return with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
2A:E5E3   8   8   RTS               ; No owner address or acknowledgment counter is installed by this helper.
```

### 00:DB67

Final retirement after a pending state change.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and state.
00:DB6B  16   8   STZ $02           ; Clear both substates.
00:DB6D  16   8   STZ $0E           ; Clear status and marker.
00:DB6F  16   8   STZ $2C           ; Clear the word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL               ; Return in byte mode to the bridge.
```

### 2A:EA40

Dispatch seven even projectile subtypes.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA40   8   8   LDX $0B           ; Load +$0B without scaling.
2A:EA42   8   8   JMP ($EA45,X)     ; Resolve the word in program bank $2A.
```

### 2A:EA53

Marker exchange state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA53   8   8   LDX $01           ; Read the even state offset.
2A:EA55   8   8   JMP ($EA58,X)     ; Select the local initialization, active or release word.
```

### 2A:EA94

Stationary parity state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA94   8   8   LDX $01           ; Read the even state offset.
2A:EA96   8   8   JMP ($EA99,X)     ; Select the local initialization, active or release word.
```

### 2A:EACD

Outward travel state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EACD   8   8   LDX $01           ; Read the even state offset.
2A:EACF   8   8   JMP ($EAD2,X)     ; Select the local initialization, active or release word.
```

### 2A:EB0E

Outward pair producer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB0E   8   8   LDX $01           ; Read the even state offset.
2A:EB10   8   8   JMP ($EB13,X)     ; Select the local initialization, active or release word.
```

### 2A:EB48

Inward pair producer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB48   8   8   LDX $01           ; Read the even state offset.
2A:EB4A   8   8   JMP ($EB4D,X)     ; Select the local initialization, active or release word.
```

### 2A:EB76

Return to origin state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB76   8   8   LDX $01           ; Read the even state offset.
2A:EB78   8   8   JMP ($EB7B,X)     ; Select the local initialization, active or release word.
```

### 2A:EBCF

Fixed center approach state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:EBCF   8   8   LDX $01           ; Read the even state offset.
2A:EBD1   8   8   JMP ($EBD4,X)     ; Select the local initialization, active or release word.
```

### 2A:EE4D

Shared setup for all seven subtypes.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE4D   8   8   STZ $12           ; Reset the queue selector.
2A:EE4F   8   8   LDA #$01
2A:EE51   8   8   STA $26           ; Set +$26 and +$27 to one.
2A:EE53   8   8   STA $27
2A:EE55   8   8   STZ $30           ; Clear +$30 and +$28.
2A:EE57   8   8   STZ $28
2A:EE59   8   8   STZ $1F           ; Zero both acceleration bytes.
2A:EE5B   8   8   STZ $1E
2A:EE5D   8   8   LDA #$02
2A:EE5F   8   8   STA $01           ; Arm state two.
2A:EE61   8   8   STZ $02           ; Clear the substate. Return in byte mode.
2A:EE63   8   8   RTS
```

### 2A:EA5E

Subtype zero initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA5E   8   8   JSR $EE4D         ; Run common setup.
2A:EA61   8   8   LDA #$03
2A:EA63   8   8   JML $08C690       ; Start selector three. The far service restores DB and P before returning.
```

### 2A:EA67

Subtype zero active.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA67   8   8   LDX $02
2A:EA69   8   8   JSR ($EA70,X)     ; Use an even substate as an offset into two words.
2A:EA6C   8   8   JML $00D859       ; Present after either local return, including a pending retirement.
```

### 2A:EA74

Notify the parent once.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA74   8   8   JSL $08C673       ; Advance control first, preserving register widths.
2A:EA78   8   8   LDA $0F
2A:EA7A   8   8   BPL $2A:EA85      ; Positive or zero marker keeps this substate.
2A:EA7C   8   8   LDA #$01
2A:EA7E   8   8   STA $1F60         ; Publish one to the shared byte.
2A:EA81   8   8   LDA #$02
2A:EA83   8   8   STA $02           ; Switch to the wait substate.
2A:EA85   8   8   RTS
```

### 2A:EA86

Wait for release.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA86   8   8   LDA $1F60
2A:EA89   8   8   BPL $2A:EA8F      ; Ignore nonnegative values.
2A:EA8B   8   8   LDA #$04
2A:EA8D   8   8   STA $01           ; Schedule state four after the parent publishes $FF.
2A:EA8F   8   8   RTS
```

### 2A:EA90

Retirement common to all subtypes.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA90   8   8   JML $00DB67       ; Clear this slot on the dispatch after state four was written.
```

### 2A:EA9F

Subtype two initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:EA9F   8   8   JSR $EE4D         ; Run common setup.
2A:EAA2   8   8   LDA #$06
2A:EAA4   8   8   STA $12           ; Select queue six.
2A:EAA6   8   8   LDA #$0A
2A:EAA8   8   8   STA $38           ; Load ten active visits.
2A:EAAA   8   8   LDA #$04
2A:EAAC   8   8   JML $08C690       ; Start selector four without a presentation call here.
```

### 2A:EAB0

Countdown before any parity test.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAB0   8   8   DEC $38           ; Predecrement the byte.
2A:EAB2   8   8   BNE $2A:EAB9      ; Values nine through one permit a parity test.
2A:EAB4   8   8   LDA #$04
2A:EAB6   8   8   STA $01           ; Zero schedules retirement.
2A:EAB8   8   8   RTL               ; Return directly on expiry or a skipped parity.
```

### 2A:EAB9

Parameter zero permits odd counter values.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAB9   8   8   LDA $09CC
2A:EABC   8   8   LSR A             ; Isolate bit zero in carry.
2A:EABD   8   8   LDX $37
2A:EABF   8   8   BNE $2A:EAC7      ; Nonzero parameter uses the opposite parity.
2A:EAC1   8   8   BCC $2A:EAB8      ; Skip even ticks.
2A:EAC3   8   8   JML $00D859       ; Present on odd ticks.
```

### 2A:EAC7

Nonzero parameter permits even values.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAC7   8   8   BCS $2A:EAB8      ; Skip odd ticks.
2A:EAC9   8   8   JML $00D859       ; Present on even ticks.
```

### 2A:EAD8

Subtype four chooses an outward velocity.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAD8   8   8   JSR $EE4D         ; Run common setup.
2A:EADB   8   8   LDA #$06
2A:EADD   8   8   STA $12           ; Select queue six.
2A:EADF   8   8   REP #$20
2A:EAE1  16   8   LDA #$0800
2A:EAE4  16   8   LDX $37           ; X remains byte width under REP $20.
2A:EAE6  16   8   BEQ $2A:EAEB      ; Parameter zero keeps +8 pixels per visit.
2A:EAE8  16   8   LDA #$F800        ; Nonzero selects -8.
2A:EAEB  16   8   STA $1A           ; Install signed speed.
2A:EAED  16   8   STZ $1C           ; No vertical motion.
2A:EAEF  16   8   SEP #$20          ; Restore byte A.
```

### 2A:EAF1

Prepare 24 outbound moves.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAF1   8   8   LDA #$18
2A:EAF3   8   8   STA $38           ; Set the movement countdown to 24.
2A:EAF5   8   8   LDA #$04
2A:EAF7   8   8   JSL $08C690       ; Start selector four.
2A:EAFB   8   8   JML $00D859       ; Present immediately without a movement step.
```

### 2A:EAFF

Move before testing the lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2A:EAFF   8   8   JSL $00D9AF       ; Integrate then restore P.
2A:EB03   8   8   DEC $38
2A:EB05   8   8   BNE $2A:EB0B      ; Keep moving while nonzero.
2A:EB07   8   8   LDA #$04
2A:EB09   8   8   STA $01           ; Schedule release after exactly 24 moves, or 192 pixels in the chosen direction.
2A:EB0B   8   8   JMP $EE73         ; Test parity even on the last movement.
```

### 2A:EB19

Shared setup for subtypes six and eight.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB19   8   8   JSR $EE4D         ; Reset the slot.
2A:EB1C   8   8   LDA #$02
2A:EB1E   8   8   STA $39           ; Two pairs are attempted.
2A:EB20   8   8   LDA #$01
2A:EB22   8   8   STA $38           ; The first pair is due on active visit one.
2A:EB24   8   8   RTL
```

### 2A:EB25

Subtype six emits outward pairs.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB25   8   8   DEC $38
2A:EB27   8   8   BNE $2A:EB47      ; Return until expiration.
2A:EB29   8   8   LDA #$0F
2A:EB2B   8   8   STA $38           ; Reload fifteen, making the next pair due on active visit 16.
2A:EB2D   8   8   LDA #$2F
2A:EB2F   8   8   LDX #$04          ; Request subtype four with parameter zero.
2A:EB31   8   8   LDY #$00
2A:EB33   8   8   JSR $E5A2         ; First independent allocation.
2A:EB36   8   8   LDA #$2F
2A:EB38   8   8   LDX #$04
2A:EB3A   8   8   LDY #$01          ; Request the opposite direction.
2A:EB3C   8   8   JSR $E5A2         ; Attempt the second even if the first failed.
2A:EB3F   8   8   DEC $39           ; Consume a pair attempt regardless of success.
2A:EB41   8   8   BNE $2A:EB47      ; Remain active until both attempts are spent.
2A:EB43   8   8   LDA #$04
2A:EB45   8   8   STA $01           ; Schedule retirement.
2A:EB47   8   8   RTL
```

### 2A:EB53

Subtype eight emits inward pairs.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB53   8   8   DEC $38
2A:EB55   8   8   BNE $2A:EB75      ; Skip until due.
2A:EB57   8   8   LDA #$0F
2A:EB59   8   8   STA $38           ; Reload fifteen.
2A:EB5B   8   8   LDA #$2F
2A:EB5D   8   8   LDX #$0A          ; Choose subtype $0A.
2A:EB5F   8   8   LDY #$00
2A:EB61   8   8   JSR $E5A2         ; Request the negative starting offset with positive speed.
2A:EB64   8   8   LDA #$2F
2A:EB66   8   8   LDX #$0A
2A:EB68   8   8   LDY #$01          ; Select the other side.
2A:EB6A   8   8   JSR $E5A2         ; Request the positive starting offset with negative speed.
2A:EB6D   8   8   DEC $39           ; Both failures still consume this pair attempt.
2A:EB6F   8   8   BNE $2A:EB75      ; Wait for the next pair if one remains.
2A:EB71   8   8   LDA #$04
2A:EB73   8   8   STA $01           ; Retire after the second pair.
2A:EB75   8   8   RTL
```

### 2A:EB81

Subtype $0A stores the inherited goal before offsetting X.

```asm
; Source    M   X   Instruction       Interpretation
2A:EB81   8   8   JSR $EE4D         ; Run common setup.
2A:EB84   8   8   LDA #$06
2A:EB86   8   8   STA $12           ; Set queue six.
2A:EB88   8   8   REP #$30          ; Widen A and both indices.
2A:EB8A  16  16   LDA $05
2A:EB8C  16  16   STA $3E           ; Save the target integer X.
2A:EB8E  16  16   LDX #$0800
2A:EB91  16  16   LDY #$FF80        ; Start 128 pixels left and move right by eight.
2A:EB94  16  16   LDA $37
2A:EB96  16  16   AND #$00FF        ; Keep just the parameter byte.
2A:EB99  16  16   BEQ $2A:EBA1      ; Zero retains the first direction.
2A:EB9B  16  16   LDX #$F800
2A:EB9E  16  16   LDY #$0080        ; Nonzero starts 128 pixels right with speed -8.
2A:EBA1  16  16   STX $1A           ; Install speed.
2A:EBA3  16  16   STZ $1C           ; No vertical motion.
2A:EBA5  16  16   TYA
2A:EBA6  16  16   CLC
2A:EBA7  16  16   ADC $05
2A:EBA9  16  16   STA $05           ; Apply the signed offset.
2A:EBAB  16  16   SEP #$30          ; Restore byte registers.
```

### 2A:EBAD

Start the inward mover.

```asm
; Source    M   X   Instruction       Interpretation
2A:EBAD   8   8   LDA #$0A
2A:EBAF   8   8   JSL $08C690       ; Initialize selector ten.
2A:EBB3   8   8   JML $00D859       ; Present the initial displaced position.
```

### 2A:EBB7

Count each arrival independently.

```asm
; Source    M   X   Instruction       Interpretation
2A:EBB7   8   8   JSL $00D9AF       ; Integrate before the test.
2A:EBBB   8   8   REP #$20
2A:EBBD  16   8   LDA $05
2A:EBBF  16   8   CMP $3E           ; Compare integer X with the saved goal.
2A:EBC1  16   8   SEP #$20          ; SEP changes M without altering Z.
2A:EBC3   8   8   BNE $2A:EBCC      ; Keep moving unless exactly equal.
2A:EBC5   8   8   INC $1F60         ; Increment the shared counter once, normally on movement visit 16.
2A:EBC8   8   8   LDA #$04
2A:EBCA   8   8   STA $01           ; Schedule release.
2A:EBCC   8   8   JMP $EE73         ; Apply the same parity rule as the outward mover.
```

### 2A:EE73

Shared post-motion parity filter.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE73   8   8   LDA $09CC
2A:EE76   8   8   LSR A             ; Capture global counter bit zero.
2A:EE77   8   8   LDX $37
2A:EE79   8   8   BNE $2A:EE81      ; Nonzero parameter reverses parity.
2A:EE7B   8   8   BCC $2A:EE83      ; Parameter zero skips even ticks.
2A:EE7D   8   8   JML $00D859       ; Tail-call presentation.
```

### 2A:EE81

Opposite post-motion parity.

```asm
; Source    M   X   Instruction       Interpretation
2A:EE81   8   8   BCC $2A:EE7D      ; Nonzero parameter presents on even ticks.
2A:EE83   8   8   RTL               ; Otherwise return directly.
```

### 2A:EBDA

Subtype $0C constructs a mirrored approach toward a fixed center.

```asm
; Source    M   X   Instruction       Interpretation
2A:EBDA   8   8   JSR $EE4D         ; Run common setup.
2A:EBDD   8   8   LDA #$06
2A:EBDF   8   8   STA $12           ; Set queue six.
2A:EBE1   8   8   LDA $37
2A:EBE3   8   8   AND #$01          ; Extract side bit.
2A:EBE5   8   8   STA $0000
2A:EBE8   8   8   STZ $0001         ; Zero-extend the scratch copy.
2A:EBEB   8   8   REP #$30          ; Widen A and indices.
2A:EBED  16  16   LDX #$FFA0
2A:EBF0  16  16   LDA $0000
2A:EBF3  16  16   BEQ $2A:EBF8      ; Side zero selects -96.
2A:EBF5  16  16   LDX #$0060        ; Side one selects +96.
2A:EBF8  16  16   TXA
2A:EBF9  16  16   CLC
2A:EBFA  16  16   ADC #$0EC0
2A:EBFD  16  16   STA $05           ; Start at $0E60 or $0F20.
2A:EBFF  16  16   LDA $37
2A:EC01  16  16   AND #$00FE        ; Remove the side bit and adjacent byte.
2A:EC04  16  16   TAX
2A:EC05  16  16   LDA $E254,X       ; DB $06 supplies thirteen speed words increasing from $0500 to $0B00 by $0080. Program bank $2A holds code at that offset.
2A:EC08  16  16   LDX $0000
2A:EC0B  16  16   BEQ $2A:EC11      ; Side zero keeps the positive speed.
2A:EC0D  16  16   EOR #$FFFF
2A:EC10  16  16   INC A             ; Negate on the other side.
2A:EC11  16  16   STA $1A           ; Store signed X speed.
2A:EC13  16  16   STZ $1C           ; Zero vertical speed.
2A:EC15  16  16   SEP #$30          ; Restore byte widths.
```

### 2A:EC17

Initialize the fixed-center mover.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC17   8   8   LDA #$00
2A:EC19   8   8   JSL $08C690       ; Start selector zero.
2A:EC1D   8   8   JML $00D859       ; Present at the displaced X.
```

### 2A:EC21

Snap to the center only when the integer distance is below eight.

```asm
; Source    M   X   Instruction       Interpretation
2A:EC21   8   8   JSL $00D9AF       ; Integrate before the distance test.
2A:EC25   8   8   REP #$20
2A:EC27  16   8   LDA #$0EC0
2A:EC2A  16   8   SEC
2A:EC2B  16   8   SBC $05           ; Subtract integer X from $0EC0.
2A:EC2D  16   8   BPL $2A:EC33      ; Nonnegative differences skip negation.
2A:EC2F  16   8   EOR #$FFFF
2A:EC32  16   8   INC A             ; Complete the magnitude calculation.
2A:EC33  16   8   CMP #$0008
2A:EC36  16   8   BCS $2A:EC46      ; A distance of eight still waits.
2A:EC38  16   8   LDA #$0EC0
2A:EC3B  16   8   STA $05           ; Snap only the integer word.
2A:EC3D  16   8   SEP #$20
2A:EC3F   8   8   DEC $1F60         ; Decrement the parent's shared byte once.
2A:EC42   8   8   LDA #$04
2A:EC44   8   8   STA $01           ; Schedule retirement.
2A:EC46   8   8   SEP #$20          ; The far path arrives with M16 and the snap path M8. Both leave M8.
2A:EC48   8   8   JML $00D859       ; Present even on the snap visit.
```

### 80:D221

Separate type 3 parent dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Read actor ID $67.
80:D223   8   8   ASL A             ; Double it.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use $80:FB8E, distinct from the projectile pool.
```

### 80:FE54

Stage 05 parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE54   8   8   JSL $2ADF28       ; Stage $05 index 50 at $29:E71A has type 3, ID $67, parameter zero, X $0E80 and Y $0800.
80:FE58   8   8   RTS               ; Return to the actor scan.
```

### 2A:DF28

Parent lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF28   8   8   LDX $01           ; Read actor state.
2A:DF2A   8   8   JMP ($DF2D,X)     ; States zero and two contain the relevant producers.
```

### 2A:DF35

Parent introduction actions.

```asm
; Source    M   X   Instruction       Interpretation
2A:DF35   8   8   LDX $02           ; Read +$02.
2A:DF37   8   8   JMP ($DF3A,X)     ; Actions four and eight lead to two distinct signals.
```

### 2A:E042

Select the parent pair phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:E042   8   8   LDX $03           ; Read +$03.
2A:E044   8   8   JMP ($E047,X)     ; Use three local words.
```

### 2A:E04D

Start the pair index at zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:E04D   8   8   STZ $35           ; Clear the even pair parameter.
2A:E04F   8   8   LDA #$02
2A:E051   8   8   STA $34           ; Initialize the rotating three-byte index.
```

### 2A:E07E

After the parent's other setup requests.

```asm
; Source    M   X   Instruction       Interpretation
2A:E07E   8   8   LDA #$02
2A:E080   8   8   STA $03           ; Select the pair request.
2A:E082   8   8   RTL
```

### 2A:E083

Issue the two sides using the same parent base.

```asm
; Source    M   X   Instruction       Interpretation
2A:E083   8   8   LDA #$2F
2A:E085   8   8   LDX #$0C          ; Select $0C.
2A:E087   8   8   LDY $35           ; Load the even parameter.
2A:E089   8   8   JSR $E5A2         ; Request the left side.
2A:E08C   8   8   LDA #$2F
2A:E08E   8   8   LDX #$0C
2A:E090   8   8   LDY $35
2A:E092   8   8   INY               ; Use the adjacent odd parameter.
2A:E093   8   8   JSR $E5A2         ; Request the right side.
2A:E096   8   8   LDA #$02
2A:E098   8   8   STA $1F60         ; Write two regardless of allocation outcomes.
2A:E09B   8   8   LDA #$04
2A:E09D   8   8   STA $03           ; Enter the zero wait.
2A:E09F   8   8   RTL
```

### 2A:E0A0

Advance only after the global count reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:E0A0   8   8   LDA $1F60
2A:E0A3   8   8   BNE $2A:E0C5      ; No local timeout while nonzero.
2A:E0A5   8   8   INC $35
2A:E0A7   8   8   INC $35           ; Advance parameter by two.
2A:E0A9   8   8   LDX $34
2A:E0AB   8   8   LDA $00CB,X
2A:E0AE   8   8   SEC
2A:E0AF   8   8   SBC #$04
2A:E0B1   8   8   STA $00CB,X       ; Decrease the selected global byte by four.
2A:E0B4   8   8   DEX
2A:E0B5   8   8   BPL $2A:E0B9      ; Wrap the index when needed.
2A:E0B7   8   8   LDX #$02
2A:E0B9   8   8   STX $34
2A:E0BB   8   8   LDA $35
2A:E0BD   8   8   CMP #$1A
2A:E0BF   8   8   BEQ $2A:E0C6      ; Stop on $1A after the thirteenth pair.
2A:E0C1   8   8   LDA #$02
2A:E0C3   8   8   STA $03           ; Otherwise request the next pair.
2A:E0C5   8   8   RTL
```

### 2A:E0C6

Finish the thirteen pairs.

```asm
; Source    M   X   Instruction       Interpretation
2A:E0C6   8   8   LDA #$10
2A:E0C8   8   8   STA $00CA
2A:E0CB   8   8   STZ $00CB
2A:E0CE   8   8   STZ $00CC
2A:E0D1   8   8   STZ $00CD
2A:E0D4   8   8   LDA #$06
2A:E0D6   8   8   STA $02           ; Advance action to six.
2A:E0D8   8   8   STZ $03           ; Reset the substate.
2A:E0DA   8   8   JML $00D859       ; Present the actor.
```

### 2A:E139

Parent marker exchange dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
2A:E139   8   8   LDX $03
2A:E13B   8   8   JSR ($E142,X)     ; Select an even local substate.
2A:E13E   8   8   JML $00D859       ; Present after the selected routine returns.
```

### 2A:E155

Request subtype zero on a negative parent marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:E155   8   8   JSL $08C673       ; Advance the parent control timer.
2A:E159   8   8   LDA $0F
2A:E15B   8   8   BPL $2A:E173      ; Wait while the marker is nonnegative.
2A:E15D   8   8   LDA #$7A
2A:E15F   8   8   JSL $00851E       ; Queue the control request.
2A:E163   8   8   LDA #$2F
2A:E165   8   8   LDX #$00          ; Subtype zero with parameter zero.
2A:E167   8   8   LDY #$00
2A:E169   8   8   JSR $E5A2         ; Attempt the allocation.
2A:E16C   8   8   STZ $1F60         ; Clear the shared byte even on failure.
2A:E16F   8   8   LDA #$04
2A:E171   8   8   STA $03           ; Select the first wait.
2A:E173   8   8   RTS
```

### 2A:E174

Wait for the child's nonzero marker signal.

```asm
; Source    M   X   Instruction       Interpretation
2A:E174   8   8   LDA $1F60
2A:E177   8   8   BEQ $2A:E181      ; A zero value continues waiting.
2A:E179   8   8   LDA #$1E
2A:E17B   8   8   STA $34           ; Load 30 visits.
2A:E17D   8   8   LDA #$06
2A:E17F   8   8   STA $03           ; Select the timed phase.
2A:E181   8   8   RTS
```

### 2A:E182

Delay then step the low seven bits of +$27.

```asm
; Source    M   X   Instruction       Interpretation
2A:E182   8   8   DEC $34
2A:E184   8   8   BNE $2A:E1AF      ; Wait for the countdown to expire.
2A:E186   8   8   LDA #$02
2A:E188   8   8   STA $34           ; Subsequent tests are two visits apart.
2A:E18A   8   8   LDA $27
2A:E18C   8   8   AND #$7F
2A:E18E   8   8   CMP #$20
2A:E190   8   8   BEQ $2A:E19E      ; Value $20 permits release.
2A:E192   8   8   INC A
2A:E193   8   8   ORA #$80
2A:E195   8   8   STA $27           ; Otherwise increase the low value and set bit 7.
2A:E197   8   8   LDA #$15
2A:E199   8   8   JSL $00851E       ; Queue a control request.
2A:E19D   8   8   RTS
```

### 2A:E19E

Publish release and enter the main actor phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:E19E   8   8   JSL $08DD02       ; Call the player status service.
2A:E1A2   8   8   LDA #$FF
2A:E1A4   8   8   STA $1F60         ; Store $FF for the child's negative test.
2A:E1A7   8   8   LDA #$02
2A:E1A9   8   8   STA $01           ; Enter state two.
2A:E1AB   8   8   STZ $02
2A:E1AD   8   8   STZ $03           ; Clear action and substate.
2A:E1AF   8   8   RTS
```

### 2A:E1B0

Type 3 active-phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E1B0   8   8   LDA $09FF
2A:E1B3   8   8   AND #$7F
2A:E1B5   8   8   BNE $2A:E1BB      ; A nonzero low player status skips the local gate write.
2A:E1B7   8   8   LDA #$01
2A:E1B9   8   8   STA $30
2A:E1BB   8   8   LDA $33
2A:E1BD   8   8   TSB $11
2A:E1BF   8   8   LDX $02
2A:E1C1   8   8   JSR ($E1D3,X)     ; Select an action using +$02.
2A:E1C4   8   8   LDA $03
2A:E1C6   8   8   BEQ $2A:E1BF      ; A cleared +$03 immediately redispatches the action.
2A:E1C8   8   8   LDA $36
2A:E1CA   8   8   BNE $2A:E1D0      ; Skip the extra helper while +$36 is nonzero.
2A:E1CC   8   8   JSL $08D752
2A:E1D0   8   8   JMP $E644         ; Continue outside the child producers.
```

### 2A:E240

Periodic producer substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:E240   8   8   LDX $03
2A:E242   8   8   JMP ($E245,X)     ; Select setup or movement.
```

### 2A:E270

Initialize the periodic producer.

```asm
; Source    M   X   Instruction       Interpretation
2A:E270   8   8   INC $36
2A:E272   8   8   STZ $35           ; Begin with parameter zero.
```

### 2A:E27F

Parent movement and periodic request.

```asm
; Source    M   X   Instruction       Interpretation
2A:E27F   8   8   JSL $29B75A       ; Update the parent position.
2A:E283   8   8   JSR $E60C         ; Test the global phase before the subsequent proximity logic.
```

### 2A:E60C

Attempt subtype two once per four counter phases while this action runs.

```asm
; Source    M   X   Instruction       Interpretation
2A:E60C   8   8   LDA $09CC
2A:E60F   8   8   AND #$03
2A:E611   8   8   BNE $2A:E622      ; Skip unless both low counter bits are clear.
2A:E613   8   8   LDA #$2F
2A:E615   8   8   LDX #$02          ; Select subtype two.
2A:E617   8   8   LDY $35           ; Supply the current alternation bit.
2A:E619   8   8   JSR $E5A2         ; Attempt one slot.
2A:E61C   8   8   LDA $35
2A:E61E   8   8   EOR #$01
2A:E620   8   8   STA $35           ; Toggle the bit even when exhausted.
2A:E622   8   8   RTS
```

### 2A:E38A

Parent substate table for paired requests.

```asm
; Source    M   X   Instruction       Interpretation
2A:E38A   8   8   LDX $03
2A:E38C   8   8   JMP ($E38F,X)     ; Substates 6, 8 and 10 issue and observe the relevant children.
```

### 2A:E419

Arm the subtype-six delay after the preceding control setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:E419   8   8   LDA #$14
2A:E41B   8   8   STA $34           ; Set twenty visits.
2A:E41D   8   8   LDA #$06
2A:E41F   8   8   STA $03           ; Select substate six.
2A:E421   8   8   RTS
```

### 2A:E422

Spawn the outward producer before changing parent Y.

```asm
; Source    M   X   Instruction       Interpretation
2A:E422   8   8   JSL $00D919       ; Apply the parent's motion.
2A:E426   8   8   DEC $34
2A:E428   8   8   BNE $2A:E455      ; Wait for countdown zero.
2A:E42A   8   8   LDA #$2F
2A:E42C   8   8   LDX #$06          ; Select subtype six.
2A:E42E   8   8   LDY #$00
2A:E430   8   8   JSR $E5A2         ; Request it with parameter zero.
2A:E433   8   8   REP #$20
2A:E435  16   8   LDA $08
2A:E437  16   8   SEC
2A:E438  16   8   SBC #$0100
2A:E43B  16   8   STA $08           ; Subtract 256 from the parent Y after the child copy.
2A:E43D  16   8   SEP #$20
2A:E43F   8   8   JSL $08CB42       ; Read the random byte.
2A:E443   8   8   AND #$07
2A:E445   8   8   TAX
2A:E446   8   8   LDA $DC5F,X       ; Choose the next delay from DB $06.
2A:E449   8   8   STA $34
2A:E44B   8   8   LDA #$73
2A:E44D   8   8   JSL $00851E       ; Queue a control request.
2A:E451   8   8   LDA #$08
2A:E453   8   8   STA $03           ; Advance to substate eight.
2A:E455   8   8   RTS
```

### 2A:E456

Create the inward producer before moving the parent away again.

```asm
; Source    M   X   Instruction       Interpretation
2A:E456   8   8   DEC $34
2A:E458   8   8   BNE $2A:E49F      ; Wait for the chosen delay.
2A:E45A   8   8   REP #$20
2A:E45C  16   8   LDA $09DD
2A:E45F  16   8   STA $05           ; Sample player X.
2A:E461  16   8   LDA #$0D40
2A:E464  16   8   STA $08           ; Use Y $0D40.
2A:E466  16   8   STZ $1A
2A:E468  16   8   LDA #$FB80
2A:E46B  16   8   STA $1C
2A:E46D  16   8   SEP #$20
2A:E46F   8   8   LDA #$28
2A:E471   8   8   JSR $E6BA         ; Install the parent descriptor.
2A:E474   8   8   JSR $E623         ; Adjust X for side contact.
2A:E477   8   8   STZ $1F
2A:E479   8   8   LDA #$40
2A:E47B   8   8   STA $1E
2A:E47D   8   8   LDA #$2F
2A:E47F   8   8   LDX #$08          ; Select subtype eight.
2A:E481   8   8   LDY #$00
2A:E483   8   8   JSR $E5A2         ; Request the child with parameter zero.
2A:E486   8   8   STZ $1F60         ; Reset the arrival byte even on failure.
2A:E489   8   8   REP #$20
2A:E48B  16   8   LDA $08
2A:E48D  16   8   SEC
2A:E48E  16   8   SBC #$0100
2A:E491  16   8   STA $08           ; Subtract 256 from the parent Y.
2A:E493  16   8   SEP #$20
2A:E495   8   8   LDA #$74
2A:E497   8   8   JSL $00851E       ; Queue a control request.
2A:E49B   8   8   LDA #$0A
2A:E49D   8   8   STA $03           ; Enter the exact-count wait.
2A:E49F   8   8   RTS
```

### 2A:E4A0

Test equality with two, without consuming the count.

```asm
; Source    M   X   Instruction       Interpretation
2A:E4A0   8   8   LDA $1F60
2A:E4A3   8   8   CMP #$02
2A:E4A5   8   8   BNE $2A:E4BA      ; Values below or above two continue waiting.
2A:E4A7   8   8   REP #$20
2A:E4A9  16   8   LDA #$0D40
2A:E4AC  16   8   STA $08           ; Restore Y $0D40.
2A:E4AE  16   8   SEP #$20
2A:E4B0   8   8   LDA #$0A
2A:E4B2   8   8   JSL $08C690       ; Reset the control selector.
2A:E4B6   8   8   LDA #$0C
2A:E4B8   8   8   STA $03           ; Advance to substate twelve.
2A:E4BA   8   8   RTS
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-actor-blecker.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `EnemyExtractor/Cpu65816.cs`
- `tools/parity/test_x2_bank2a_neo_combat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`

## Open questions

- Static analysis of the supplied USA image. Counts refer to admitted object updates. Gates, allocation order and outside writes can alter elapsed time and completion. No runtime observation establishes that a missed request actually stalls play.
- Parent evidence follows only the specific producers. The scan covers all twelve literal JSR $E5A2 sites in bank $2A. Other indirect producers are not excluded. No specific visual identity is assigned.
- The waiting paths use an unowned global byte. Writes from outside this phase, interrupted lifetimes and slot reuse were not traced. Child positions inherit integer words. The allocator does not explicitly initialize coordinate fractions.
- CPU probes extend the static analysis. At $2A:EC05 the thirteen words give speed magnitudes 1280..2816 in steps of 128. All 26 ordinals reach that read. Even ordinals start at X=3680 with positive speed, odd at X=3872 with negative speed. The stage 05 scan in test_x2_bank2a_neo checks paired arrival and the shared countdown in projectile-then-parent order. The first pair posts on visit 199 and both decrements arrive on 218. With one slot available the same wait still has one remaining after 64 admitted scans. With no slots there are still two remaining. The measured controls do not establish a natural stall.
- For $2A:E446, low nibbles 0..15 each select a delay of 60,70,90,120,80,60,100 or 150 visits by their low three bits. The initial Y=3000 is copied to a $2F/$06 slot before the parent Y becomes 2744. In the complete action-eight control, the parent resumes the later plunge at shared value two on visit 141. The direct equality check rejects one, three and four. These clocks have no implemented counterpart in the NeoSigma class here.
