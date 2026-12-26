# X2 — Gigantic Mechaniloid CF-0, six linked roles and defeat gates

The X2 boss inventory identifies Gigantic Mechaniloid CF-0. The single stage 00 event at $29:D616 is ordinal 72, column $E4, type 3, ID $0E, argument zero, X=7296 and Y=864. The owner resets position to player X+120 and Y=688 after setup. It first requests six enemy slots in the order $0C,$0A,$08,$06,$04,$02. Each one holds a raw owner address. The shared commands use bits $01,$02,$04,$08,$10,$20 in $1F53 to acknowledge distinct roles. Parts A, B, C, D and F request groups of 4, 4, 5, 5 and 2 slots from nine-byte specifications. The other role, subtype $0A, requests small $1D. With all allocations successful, setup uses 11 of 15 enemy slots and 17 of 40 small slots including the owner and opening child. Group failure rolls back that group. The outer six-role loop has no matching rollback. The opening meter and the damageable child are separate. Small $1D supplies $1F5C=2 after its sequence completes. The owner waits for this value and fills its own low seven HP bits on a two-visit cadence. The owner action logic uses selective completion masks, an independent gate at $1F5B and a one-bit random override. Missing roles can therefore leave a required acknowledgement unsatisfied in the reviewed code. On action 4 the tracked HP source moves to $0A. Its negative weapon result sets $1F5A=2. Defeat includes 20 pulses over 229 visits followed by a 60-visit parity phase. Testing all 256 clamped centers gives 13..21 expansion visits and 26..31 reduction visits. From defeat action zero through the two final writes this is 764..777 owner visits plus any time in the optional drop. The X2 boss module has no registration for this encounter. The review covers the supplied X2 USA revision 637079014421563283cded6aeaa0604597b2e33c. The target weapon test at $07:9FB7, file $039FB7, and owner defeat at $07:989D, file $03989D, now have CPU evidence with DBR=$06, D at each actor, M8 X8 and decimal clear. This case replaces the ordinary task and burst clock with a local palette row, expanding window and fragment release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $08 motion records | +$00 | 1 | Duration in controller visits, decremented in the waiting path. A zero initial byte wraps to 255 on DEC. | `07:A34A`, `07:9573`, `07:969B` |
| Bank $08 motion records | +$04 | 2 | Signed 8.8 horizontal speed. Actions 4 and $0A negate it after loading. | `07:A354`, `07:A356`, `07:A373` |
| Bank $08 motion records | +$06 | 2 | Signed 8.8 upward speed. The next record starts $23 bytes after this record base. | `07:A35A`, `07:A35C`, `07:A366` |
| Type 3 $0E slot | +$00 | 1 | Occupation. A free flag and zero lifecycle form a free word. | `07:93FE` |
| Type 3 $0E slot | +$01 | 1 | Even lifecycle mode, owner offsets 0 through $0C. | `07:933C`, `07:9351`, `07:9386`, `07:93E2`, `07:93E7`, `07:93EC`, `07:944D` |
| Type 3 $0E slot | +$02 | 1 | Action offset. Separate tables for ordinary control, linked roles and defeat. | `07:9457`, `07:989D`, `07:A2D3` |
| Type 3 $0E slot | +$03 | 1 | Nested step. Some handlers merely test for zero. Table-dispatched ones use even byte offsets. | `07:A2D5`, `07:94C7`, `07:94E5`, `07:957B` |
| Type 3 $0E slot | +$04 | 3 | X, fractional byte then unsigned integer word. The follower copies only integer displacement. | `07:9675`, `07:93AF`, `07:A2E7` |
| Type 3 $0E slot | +$07 | 3 | Y, fractional byte then integer word. | `07:93B4`, `07:A2F3` |
| Type 3 $0E slot | +$0A | 1 | ID $0E on owner and all six immediate children. | `80:D221`, `07:9403` |
| Type 3 $0E slot | +$0B | 1 | Unscaled byte offset. Zero selects owner. Roles A, B, C, D, target and F use offsets $02, $04, $06, $08, $0A and $0C respectively. The part letters are local labels for this review. | `07:9329`, `07:9408` |
| Immediate child | +$0C | 2 | Raw owner slot address used for integer follow. No generation check in that helper. | `07:9418`, `07:A2DB` |
| Type 3 $0E slot | +$11 | 1 | Attribute copy on initial allocation. | `07:9410`, `07:9412` |
| Type 3 $0E slot | +$18 | 1 | Additional byte inherited on initial allocation. | `07:940B`, `07:940D` |
| Owner subtype zero | +$1A | 2 | Horizontal 8.8 velocity. The launch path swaps bytes after six arithmetic shifts. | `07:A356`, `07:A373`, `07:9609` |
| Owner subtype zero | +$1C | 2 | Upward 8.8 speed. The movement helper subtracts it from Y. | `07:A35C`, `07:960E`, `07:962B` |
| Owner subtype zero | +$1E | 1 | Vertical speed reduction 64 subpixels per movement update. | `07:943B` |
| Type 3 $0E slot | +$22 | 4 | Pre-update integer X then Y. A follower reads these through its owner address. | `80:D215`, `80:D219`, `07:A2E1`, `07:A2EC` |
| Owner subtype zero | +$27 | 1 | Opening meter, low seven bits counted to 32 and bit 7 marked on each increment. | `07:943D`, `07:949A`, `07:94BA` |
| Owner subtype zero | +$2B | 1 | Boundary bits 1 right, 2 left, 4 floor. The OR writes are word wide with zero high mask. | `07:A2F9`, `07:A30F`, `07:A324`, `07:A339` |
| Owner subtype zero | +$33 | 1 | Mode-specific delay or motion record duration. Defeat temporarily reuses it for the pulse countdown. | `07:93D0`, `07:A34C`, `07:9936` |
| Owner subtype zero | +$34 | 2 | Motion cursor in bank $08. During defeat the first byte becomes pulse spacing. | `07:9548`, `07:A34A`, `07:A366`, `07:98F8`, `07:9946` |
| Owner subtype zero | +$36 | 1 | Next action after 6. Zero selects $0C, otherwise use the stored offset. | `07:9435`, `07:968D`, `07:97AF`, `07:9835` |
| Owner subtype zero | +$37 | 2 | Defeat radius, tested before expansion. | `07:99A7`, `07:99BF`, `07:99D3`, `07:9A10` |
| Owner subtype zero | +$39 | 2 | Growth rate starts at one and increases by two to 16. | `07:99AC`, `07:9A06`, `07:9A20` |
| Owner subtype zero | +$3B | 2 | Relative X clamped to 0..255 at the end of parity pulses. | `07:99A5`, `07:99BC`, `07:99D0` |
| Low WRAM | $1F53 | 1 | Completion bits for C, D, A, B, target and F in ascending bit order. After defeat clears the byte, small $01 records reuse it as an index. | `07:94C9`, `07:9556`, `07:96F3`, `07:971D`, `07:973B`, `07:94D2`, `01:E5E5`, `01:E605`, `07:A05A` |
| Low WRAM | $1F54 | 6 | Six role command bytes. Bit 7 marks a new command. Lower bits are the requested even action. | `07:9397`, `07:93A6`, `07:9651`, `07:9654`, `07:9719` |
| Low WRAM | $1F5A | 1 | Defeat trigger and phase bits. Bit 7 is pulsed. Bit 6 rises when expansion covers both limits. | `07:9429`, `07:9446`, `07:993A`, `07:9964`, `07:99FA`, `07:9FC1`, `01:E5AD`, `07:A12C` |
| Low WRAM | $1F5B | 1 | Bit 7 controls delta following by parts A and B. Low six bits gate the continuation from action 6. | `07:9426`, `07:9553`, `07:9812`, `07:982E`, `01:BAB9`, `01:BAE7` |
| Low WRAM | $1F5C | 1 | Opening handshake. First landing changes zero to one and action $16 requires two. | `07:955F`, `07:9564`, `07:947C`, `02:E34E`, `02:E372` |
| Low WRAM | $1F1F | 2 | Current slot supplying the tracked health byte. | `07:948C`, `07:A11B`, `00:D6E5`, `00:D73D`, `00:D748` |
| Low WRAM | $00CB | 3 | Three parallel transition counters. Increment by two up to 31 and later decrement together. | `07:9987`, `07:9A30`, `07:9A36`, `07:9A4D` |
| Low WRAM | $1F36 | 1 | Set to 1 after the final 255 decrements. | `07:9A61` |
| Low WRAM | $1FD2 | 1 | Set alongside $1F36. | `07:9A64` |
| Low WRAM | $1F56 | 1 | Part A command. Completion sets bit $04 of $1F53. | `07:9A8C`, `07:9A98`, `07:9AEB` |
| Low WRAM | $1F57 | 1 | Part B command. Completion sets bit $08 of $1F53. | `07:9BB3`, `07:9BBF`, `07:9C12` |
| Low WRAM | $1F54 | 1 | Part C command. Completion sets bit $01 of $1F53. | `07:9CD9`, `07:9CE5`, `07:9D31` |
| Low WRAM | $1F55 | 1 | Part D command. Completion sets bit $02 of $1F53. | `07:9E27`, `07:9E33`, `07:9E7F` |
| Low WRAM | $1F59 | 1 | Part F command. Completion sets bit $20 of $1F53. | `07:A234`, `07:A240`, `07:A293` |
| Linked part | +$10 | 1 | Start offset in the packed group link vector. Saved during group construction. | `08:C7E1`, `08:C8FF` |
| Linked part | +$13 | 1 | Sequence duration byte compared against +$19 on the completion path. | `07:9AE1`, `07:9C08`, `07:9D29`, `07:9E77`, `07:A289` |
| Linked part | +$19 | 1 | Compared with +$13 after advancing. Part D uses only its low nibble on selected actions. | `07:9AE3`, `07:9C0A`, `07:9D27`, `07:9E75`, `07:9EDB`, `07:A28B` |
| WRAM | $1F65 | 2 | Next byte offset into the link vector. The start and capacity checks use the low byte. Successful insertions increment the word twice. | `08:C7DE`, `08:C7F3`, `08:C841`, `08:C844`, `08:C85C` |
| Extended WRAM | $7FBE00 | 64 | Up to 32 little-endian slot addresses with two-byte stride. | `08:C84B`, `08:C8E3`, `08:C905` |
| Bank $06 | $A15D | 2 | Relative offset to the selector words for group family zero. The first five selectors resolve to $A16F, $A194, $A1B9, $A1E7 and $A215. | `08:C7C6`, `08:C7CE` |
| Group specification | +$00 | 1 | Count 4,4,5,5,2 for parts A,B,C,D,F in that order. | `08:C7D2`, `08:C7D9` |
| Nine-byte group row | +$00 | 3 | Pool offset, child ID and subtype. Six selects enemies and two selects small records. | `08:C7E5`, `08:C802`, `08:C809` |
| Nine-byte group row | +$03 | 2 | Inherited attribute OR mask then +$12 selector. | `08:C810`, `08:C819` |
| Nine-byte group row | +$05 | 4 | Two signed word displacements, relative X and Y. | `08:C822`, `08:C82D` |
| Target subtype $0A | +$20 | 2 | Geometry offset $C2BA in bank $06. | `07:9F67` |
| Target subtype $0A | +$26 | 1 | Contact damage 2. | `07:9F79` |
| Target subtype $0A | +$27 | 1 | Initial health 32. The weapon service supplies the result used for defeat. | `07:9F75`, `07:9FB7` |
| Target subtype $0A | +$28 | 1 | Weapon response 3 normally, 5 during recovery. | `07:9F6D`, `07:9FD8`, `07:A00A` |
| Target subtype $0A | +$33 | 1 | 60-count recovery on positive weapon result. | `07:9FD4`, `07:A000` |
| Target subtype $0A | +$34 | 1 | Saved target attributes. | `07:9F89`, `07:9FF6`, `07:A004` |
| Target subtype $0A | +$35 | 1 | Private phase 0, 6, 2 or 4 during action $14. | `07:A037`, `07:A046`, `07:9FE8`, `07:A062` |
| Target subtype $0A | +$36 | 1 | Direction bits for response. | `07:A08D`, `07:A018` |
| Target subtype $0A | +$37 | 1 | 60-count response window, then 16-count reversal delay on a hit. | `07:A04A`, `07:A04D`, `07:A095`, `07:A0C7` |
| Low WRAM | $1F58 | 1 | Target command. Completion mask $10. | `07:9FA0`, `07:9FAC`, `07:A055`, `07:A058` |
| Small $1D | +$0C | 2 | Target link. Also used to change target draw selector from 6 to 4 after the opening. | `07:A204`, `02:E328`, `02:E340`, `02:E377`, `02:E37B` |
| Low WRAM | $1F21 | 1 | Meter mode, already a word-table byte offset. | `00:D6F7`, `00:D6FB` |
| Low WRAM | $1F25 | 2 | Two adjacent pass controls held at 1 during the opening 60-visit defeat hold. | `07:98C2`, `07:98C5`, `07:98D1`, `07:98D4` |
| Low WRAM | $1F4F | 1 | Encounter phase marker set to $0C on the transition to defeat. | `07:9453` |
| Owner geometry in bank $06 | $C2C2 | 4 | Installed by writing $C2 to both pointer bytes before the player contact check. | `07:A37A`, `07:A37E`, `07:A380` |
| Target geometry in bank $06 | $C2BA | 4 | Signed offsets 0 and 10 followed by horizontal and vertical half extents 17 and 19. | `07:9F64`, `07:9F67` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBAA` | `A4 FC` | `80` | `80:FCA4` | `80:D225` | Type 3 ID $0E word at $FB8E+2*$0E. |
| `80:FCA5` | `29 93 07` | encoded | `07:9329` | `80:FCA4` | Call the seven-way controller in bank $07 with byte accumulator and indexes. |
| `07:932E` | `3C 93` | `07` | `07:933C` | `07:932B` | Offset $00. Encounter owner. |
| `07:9330` | `68 9A` | `07` | `07:9A68` | `07:932B` | Offset $02. Part A, completion $04. |
| `07:9332` | `8D 9B` | `07` | `07:9B8D` | `07:932B` | Offset $04. Part B, completion $08. |
| `07:9334` | `B5 9C` | `07` | `07:9CB5` | `07:932B` | Offset $06. Part C, completion $01. |
| `07:9336` | `01 9E` | `07` | `07:9E01` | `07:932B` | Offset $08. Part D, completion $02. |
| `07:9338` | `47 9F` | `07` | `07:9F47` | `07:932B` | Offset $0A. Damageable role, completion $10. |
| `07:933A` | `0E A2` | `07` | `07:A20E` | `07:932B` | Offset $0C. Part F, completion $20. |
| `07:9341` | `4F 93` | `07` | `07:934F` | `07:933E` | Offset $00. Request setup. |
| `07:9343` | `7B 93` | `07` | `07:937B` | `07:933E` | Offset $02. Wait for ready. |
| `07:9345` | `D8 93` | `07` | `07:93D8` | `07:933E` | Offset $04. 33 visits. |
| `07:9347` | `E5 93` | `07` | `07:93E5` | `07:933E` | Offset $06. Advance one phase. |
| `07:9349` | `EA 93` | `07` | `07:93EA` | `07:933E` | Offset $08. Allocate linked records. |
| `07:934B` | `46 94` | `07` | `07:9446` | `07:933E` | Offset $0A. Fight. |
| `07:934D` | `9D 98` | `07` | `07:989D` | `07:933E` | Offset $0C. Defeat. |
| `07:9363` | `18 AD 00` | encoded | `00:AD18` | `07:9362` | Run shared setup. |
| `07:9374` | `57 84 00` | encoded | `00:8457` | `07:9373` | Optional shared command. |
| `07:9378` | `A8 B1 00` | encoded | `00:B1A8` | `07:9377` | Tail-call transition service. |
| `07:9381` | `22 DA 00` | encoded | `00:DA22` | `07:9380` | Initialize common enemy defaults. |
| `07:93D9` | `6D E2 00` | encoded | `00:E26D` | `07:93D8` | Publish this slot to the shared service. |
| `07:93F1` | `D3 A2` | `07` | `07:A2D3` | `07:93F0` | Set initial action 2 and clear step. |
| `07:93F9` | `E5 DA 00` | encoded | `00:DAE5` | `07:93F8` | Scan the 15 enemy slots in $40-byte steps. Return X16 and Z set for a free slot. |
| `07:941C` | `D4 E2 08` | encoded | `08:E2D4` | `07:941B` | With A16, copy integer X and Y to the child. |
| `07:945D` | `6D E2 00` | encoded | `00:E26D` | `07:945C` | Publish owner tracking after action handling. |
| `07:9460` | `02 95` | `07` | `07:9502` | `07:9459` | Offset $00. No operation. |
| `07:9462` | `E5 94` | `07` | `07:94E5` | `07:9459` | Offset $02. Descend and land. |
| `07:9464` | `35 96` | `07` | `07:9635` | `07:9459` | Offset $04. Translate. |
| `07:9466` | `C3 97` | `07` | `07:97C3` | `07:9459` | Offset $06. Pair action and wait. |
| `07:9468` | `3F 98` | `07` | `07:983F` | `07:9459` | Offset $08. Four-recipient request. |
| `07:946A` | `48 97` | `07` | `07:9748` | `07:9459` | Offset $0A. Translate with a branch on player side. |
| `07:946C` | `A6 96` | `07` | `07:96A6` | `07:9459` | Offset $0C. Wait on mask $13. |
| `07:946E` | `7B 95` | `07` | `07:957B` | `07:9459` | Offset $0E. Launch and rise. |
| `07:9470` | `0B 97` | `07` | `07:970B` | `07:9459` | Offset $10. Wait on mask 3. |
| `07:9472` | `2C 97` | `07` | `07:972C` | `07:9459` | Offset $12. Wait on mask 1. |
| `07:9474` | `C3 94` | `07` | `07:94C3` | `07:9459` | Offset $14. Damageable-role request. |
| `07:9476` | `78 94` | `07` | `07:9478` | `07:9459` | Offset $16. Opening meter. |
| `07:94EA` | `F0 94` | `07` | `07:94F0` | `07:94E7` | Offset $00. Arm descent. |
| `07:94EC` | `03 95` | `07` | `07:9503` | `07:94E7` | Offset $02. Move to floor. |
| `07:94EE` | `51 95` | `07` | `07:9551` | `07:94E7` | Offset $04. Wait for A and B. |
| `07:9504` | `19 D9 00` | encoded | `00:D919` | `07:9503` | Subtract acceleration bytes and integrate both axes. |
| `07:9508` | `F7 A2` | `07` | `07:A2F7` | `07:9507` | Apply encounter boundaries. |
| `07:9513` | `F7 A2` | `07` | `07:A2F7` | `07:9512` | Test the bounds again before checking contact. |
| `07:9522` | `1E 85 00` | encoded | `00:851E` | `07:9521` | Landing command. |
| `07:9528` | `A9 DF 08` | encoded | `08:DFA9` | `07:9527` | Request feedback for 72. |
| `07:954E` | `3E A3` | `07` | `07:A33E` | `07:954D` | Read initial motion record. |
| `07:956A` | `D3 A2` | `07` | `07:A2D3` | `07:9569` | Select action $16 and reset phase. |
| `07:956D` | `78 A3` | `07` | `07:A378` | `07:956C` | Choose a new action. |
| `07:9570` | `02 DA 00` | encoded | `00:DA02` | `07:956F` | Apply signed vertical velocity alone. |
| `07:9578` | `3E A3` | `07` | `07:A33E` | `07:9577` | Refresh motion only on countdown expiry. |
| `07:94A3` | `02 DD 08` | encoded | `08:DD02` | `07:94A2` | Restore player context. |
| `07:94AF` | `57 84 00` | encoded | `00:8457` | `07:94AE` | Optional shared command. |
| `07:94B5` | `D3 A2` | `07` | `07:A2D3` | `07:94B4` | Enter action 4. From zero this takes 33 checks after arming. |
| `07:94BF` | `1E 85 00` | encoded | `00:851E` | `07:94BE` | Issue increment command. |
| `07:9678` | `3E A3` | `07` | `07:A33E` | `07:9677` | Load duration and velocities. |
| `07:967B` | `6B A3` | `07` | `07:A36B` | `07:967A` | Negate horizontal speed. |
| `07:967E` | `E3 D9 00` | encoded | `00:D9E3` | `07:967D` | Move X immediately. |
| `07:9692` | `D3 A2` | `07` | `07:A2D3` | `07:9691` | Enter action 6. |
| `07:9695` | `E3 D9 00` | encoded | `00:D9E3` | `07:9694` | Advance X. |
| `07:9699` | `F7 A2` | `07` | `07:A2F7` | `07:9698` | Constrain to arena. |
| `07:96A0` | `3E A3` | `07` | `07:A33E` | `07:969F` | Read next motion record. |
| `07:96A3` | `6B A3` | `07` | `07:A36B` | `07:96A2` | Reverse the horizontal word again. |
| `07:97C8` | `CE 97` | `07` | `07:97CE` | `07:97C5` | Offset $00. Request. |
| `07:97CA` | `10 98` | `07` | `07:9810` | `07:97C5` | Offset $02. Wait for mask $0C. |
| `07:97CC` | `2E 98` | `07` | `07:982E` | `07:97C5` | Offset $04. Test independent low gate bits. |
| `07:97E5` | `1E 85 00` | encoded | `00:851E` | `07:97E4` | Issue paired action command. |
| `07:97EB` | `A9 DF 08` | encoded | `08:DFA9` | `07:97EA` | Request feedback. |
| `07:980D` | `3E A3` | `07` | `07:A33E` | `07:980C` | Load first record. |
| `07:9823` | `02 DA 00` | encoded | `00:DA02` | `07:9822` | Move vertically even on that dispatch. |
| `07:982B` | `3E A3` | `07` | `07:A33E` | `07:982A` | Advance motion record on zero. |
| `07:983C` | `D3 A2` | `07` | `07:A2D3` | `07:983B` | Otherwise default to action $0C. |
| `07:9785` | `3E A3` | `07` | `07:A33E` | `07:9784` | Load motion. |
| `07:9788` | `6B A3` | `07` | `07:A36B` | `07:9787` | Negate horizontal word. |
| `07:978B` | `E3 D9 00` | encoded | `00:D9E3` | `07:978A` | Move immediately. |
| `07:979B` | `D3 A2` | `07` | `07:A2D3` | `07:979A` | Enter action 6. |
| `07:97B2` | `E3 D9 00` | encoded | `00:D9E3` | `07:97B1` | Apply horizontal movement. |
| `07:97B6` | `F7 A2` | `07` | `07:A2F7` | `07:97B5` | Test arena limits. |
| `07:97BD` | `3E A3` | `07` | `07:A33E` | `07:97BC` | Refresh on zero. |
| `07:97C0` | `6B A3` | `07` | `07:A36B` | `07:97BF` | Reverse refreshed speed. |
| `07:987A` | `3E A3` | `07` | `07:A33E` | `07:9879` | Load first record. |
| `07:988E` | `D3 A2` | `07` | `07:A2D3` | `07:988D` | Select action $0E after both. |
| `07:9891` | `02 DA 00` | encoded | `00:DA02` | `07:9890` | Advance vertical position on either path. |
| `07:9899` | `3E A3` | `07` | `07:A33E` | `07:9898` | Read another record at expiry. |
| `07:9580` | `86 95` | `07` | `07:9586` | `07:957D` | Offset $00. Post requests. |
| `07:9582` | `C2 95` | `07` | `07:95C2` | `07:957D` | Offset $02. Compute launch. |
| `07:9584` | `1F 96` | `07` | `07:961F` | `07:957D` | Offset $04. Check vertical sign. |
| `07:95BF` | `3E A3` | `07` | `07:A33E` | `07:95BE` | Load first motion. |
| `07:95D5` | `02 DA 00` | encoded | `00:DA02` | `07:95D4` | Apply one more vertical move. |
| `07:9614` | `02 DA 00` | encoded | `00:DA02` | `07:9613` | Move Y. |
| `07:961C` | `3E A3` | `07` | `07:A33E` | `07:961B` | Refresh on zero. |
| `07:9625` | `19 D9 00` | encoded | `00:D919` | `07:9624` | Integrate with acceleration. |
| `07:9629` | `F7 A2` | `07` | `07:A2F7` | `07:9628` | Constrain to arena. |
| `07:9632` | `D3 A2` | `07` | `07:A2D3` | `07:9631` | Enter descent on first negative value. |
| `07:9729` | `D3 A2` | `07` | `07:A2D3` | `07:9728` | Enter action $0C. |
| `07:96E7` | `3E A3` | `07` | `07:A33E` | `07:96E6` | Load first record. |
| `07:96EA` | `E3 D9 00` | encoded | `00:D9E3` | `07:96E9` | Advance X without reversing the horizontal word. |
| `07:96FD` | `78 A3` | `07` | `07:A378` | `07:96FC` | Choose again. |
| `07:9700` | `E3 D9 00` | encoded | `00:D9E3` | `07:96FF` | Move on X. |
| `07:9708` | `3E A3` | `07` | `07:A33E` | `07:9707` | Refresh on zero. |
| `07:9745` | `78 A3` | `07` | `07:A378` | `07:9744` | Choose again. |
| `07:94DA` | `78 A3` | `07` | `07:A378` | `07:94D9` | Choose another action and inspect the returned byte. |
| `07:A381` | `52 D7 08` | encoded | `08:D752` | `07:A380` | Shared player interaction service returns with byte indexes. |
| `07:A3B5` | `D3 A2` | `07` | `07:A2D3` | `07:A3B4` | Commit and clear step. |
| `07:A3B8` | `42 CB 08` | encoded | `08:CB42` | `07:A3B7` | One random draw. |
| `07:953A` | `DD 85` | `08` | `08:85DD` | `07:9539` | DBR $08. Read base $85DF. Add the relative word at base+$00 and $1B for cursor $08:8646. |
| `07:965E` | `DD 85` | `08` | `08:85DD` | `07:965D` | DBR $08. Read base $85DF. Add the relative word at base+$06 and $03 for cursor $08:87DE. |
| `07:97F5` | `DD 85` | `08` | `08:85DD` | `07:97F4` | DBR $08. Read base $85DF. Add the relative word at base+$08 and $1B for cursor $08:888A. |
| `07:9862` | `DD 85` | `08` | `08:85DD` | `07:9861` | DBR $08. Read base $85DF. Add the relative word at base+$12 and $1B for cursor $08:8A88. |
| `07:95A7` | `DD 85` | `08` | `08:85DD` | `07:95A6` | DBR $08. Read base $85DF. Add the relative word at base+$16 and $1B for cursor $08:8B1C. |
| `07:96CF` | `DD 85` | `08` | `08:85DD` | `07:96CE` | DBR $08. Read base $85DF. Add the relative word at base+$30 and $1B for cursor $08:8DA7. |
| `07:976B` | `DD 85` | `08` | `08:85DD` | `07:976A` | DBR $08. Read base $85DF. Add the relative word at base+$06 and $03 for cursor $08:87DE. |
| `07:98A3` | `6D E2 00` | encoded | `00:E26D` | `07:98A2` | Continue the shared tracking service. |
| `07:98A6` | `B8 98` | `07` | `07:98B8` | `07:989F` | Offset $00. Hold. |
| `07:98A8` | `CD 98` | `07` | `07:98CD` | `07:989F` | Offset $02. Wait and branch. |
| `07:98AA` | `03 99` | `07` | `07:9903` | `07:989F` | Offset $04. Optional drop. |
| `07:98AC` | `27 99` | `07` | `07:9927` | `07:989F` | Offset $06. Timed pulses. |
| `07:98AE` | `B7 99` | `07` | `07:99B7` | `07:989F` | Offset $08. Expand bounds. |
| `07:98B0` | `3A 9A` | `07` | `07:9A3A` | `07:989F` | Offset $0A. 120-count hold. |
| `07:98B2` | `47 9A` | `07` | `07:9A47` | `07:989F` | Offset $0C. Reduce three counters. |
| `07:98B4` | `5B 9A` | `07` | `07:9A5B` | `07:989F` | Offset $0E. 255-count finish. |
| `07:98B6` | `53 99` | `07` | `07:9953` | `07:989F` | Offset $10. Parity pulses. |
| `07:98C9` | `64 DC 08` | encoded | `08:DC64` | `07:98C8` | Call player-state helper. |
| `07:98D8` | `9C DC 08` | encoded | `08:DC9C` | `07:98D7` | Call first recovery helper. |
| `07:98DC` | `DD DC 08` | encoded | `08:DCDD` | `07:98DB` | Call second recovery helper. |
| `07:9904` | `19 D9 00` | encoded | `00:D919` | `07:9903` | Accelerate then integrate. |
| `07:9910` | `F7 A2` | `07` | `07:A2F7` | `07:990F` | Check all bounds. |
| `07:9919` | `1E 85 00` | encoded | `00:851E` | `07:9918` | Issue impact command. |
| `07:991F` | `A9 DF 08` | encoded | `08:DFA9` | `07:991E` | Request feedback. |
| `07:992D` | `A8 B1 00` | encoded | `00:B1A8` | `07:992C` | Shared transition service. |
| `07:9940` | `1E 85 00` | encoded | `00:851E` | `07:993F` | Issue shared command. |
| `07:9944` | `C4 A3` | `07` | `07:A3C4` | `07:9943` | Invoke local feedback helper. |
| `07:9959` | `A8 B1 00` | encoded | `00:B1A8` | `07:9958` | Shared transition service. |
| `07:996A` | `1E 85 00` | encoded | `00:851E` | `07:9969` | Odd-count request. |
| `07:996E` | `C4 A3` | `07` | `07:A3C4` | `07:996D` | Local feedback helper. |
| `07:99B3` | `1E 85 00` | encoded | `00:851E` | `07:99B2` | Issue transition command. |
| `07:9A6D` | `73 9A` | `07` | `07:9A73` | `07:9A6A` | Offset $00. Set up part A. |
| `07:9A6F` | `81 9A` | `07` | `07:9A81` | `07:9A6A` | Offset $02. Check defeat and commands. |
| `07:9A71` | `84 9B` | `07` | `07:9B84` | `07:9A6A` | Offset $04. Follow without further command dispatch. |
| `07:9A7E` | `B1 C7 08` | encoded | `08:C7B1` | `07:9A7D` | Request 4 linked records via the group constructor. |
| `07:9A94` | `D3 A2` | `07` | `07:A2D3` | `07:9A93` | Reset the step and install the low seven bits. |
| `07:9AA6` | `D8 A2` | `07` | `07:A2D8` | `07:9AA5` | Add owner displacement to this part. |
| `07:9AAB` | `F6 C8 08` | encoded | `08:C8F6` | `07:9AAA` | Propagate this part displacement to 4 records. |
| `07:9AAE` | `0D 9B` | `07` | `07:9B0D` | `07:9A9D` | Offset $00. Idle return. |
| `07:9AB0` | `F4 9A` | `07` | `07:9AF4` | `07:9A9D` | Offset $02. Linked part handler at $9AF4. |
| `07:9AB2` | `22 9B` | `07` | `07:9B22` | `07:9A9D` | Offset $04. Linked part handler at $9B22. |
| `07:9AB4` | `56 9B` | `07` | `07:9B56` | `07:9A9D` | Offset $06. Linked part handler at $9B56. |
| `07:9AB6` | `6A 9B` | `07` | `07:9B6A` | `07:9A9D` | Offset $08. Linked part handler at $9B6A. |
| `07:9AB8` | `3C 9B` | `07` | `07:9B3C` | `07:9A9D` | Offset $0A. Linked part handler at $9B3C. |
| `07:9ABA` | `C3 9A` | `07` | `07:9AC3` | `07:9A9D` | Offset $0C. Linked part handler at $9AC3. |
| `07:9ABC` | `0E 9B` | `07` | `07:9B0E` | `07:9A9D` | Offset $0E. Linked part handler at $9B0E. |
| `07:9ABE` | `C2 9A` | `07` | `07:9AC2` | `07:9A9D` | Offset $10. Idle return. |
| `07:9AC0` | `C2 9A` | `07` | `07:9AC2` | `07:9A9D` | Offset $12. Idle return. |
| `07:9B85` | `D8 A2` | `07` | `07:A2D8` | `07:9B84` | Track the owner without checking $1F5B. |
| `07:9B8A` | `F6 C8 08` | encoded | `08:C8F6` | `07:9B89` | Propagate displacement to the group. |
| `07:9AC8` | `CC 9A` | `07` | `07:9ACC` | `07:9AC5` | Offset $00. Start this sequence. |
| `07:9ACA` | `DD 9A` | `07` | `07:9ADD` | `07:9AC5` | Offset $02. Check for completion. |
| `07:9AD3` | `61 C8 08` | encoded | `08:C861` | `07:9AD2` | Reset linked positions from the selected group. |
| `07:9AD9` | `05 C7 08` | encoded | `08:C705` | `07:9AD8` | Start the selected part sequence. |
| `07:9AF9` | `FD 9A` | `07` | `07:9AFD` | `07:9AF6` | Offset $00. Start this sequence. |
| `07:9AFB` | `DD 9A` | `07` | `07:9ADD` | `07:9AF6` | Offset $02. Check for completion. |
| `07:9B04` | `61 C8 08` | encoded | `08:C861` | `07:9B03` | Reset linked positions from the selected group. |
| `07:9B0A` | `05 C7 08` | encoded | `08:C705` | `07:9B09` | Start the selected part sequence. |
| `07:9B13` | `17 9B` | `07` | `07:9B17` | `07:9B10` | Offset $00. Start this sequence. |
| `07:9B15` | `DD 9A` | `07` | `07:9ADD` | `07:9B10` | Offset $02. Check for completion. |
| `07:9B1E` | `05 C7 08` | encoded | `08:C705` | `07:9B1D` | Start the selected part sequence. |
| `07:9B27` | `2B 9B` | `07` | `07:9B2B` | `07:9B24` | Offset $00. Start this sequence. |
| `07:9B29` | `DD 9A` | `07` | `07:9ADD` | `07:9B24` | Offset $02. Check for completion. |
| `07:9B32` | `61 C8 08` | encoded | `08:C861` | `07:9B31` | Reset linked positions from the selected group. |
| `07:9B38` | `05 C7 08` | encoded | `08:C705` | `07:9B37` | Start the selected part sequence. |
| `07:9B41` | `45 9B` | `07` | `07:9B45` | `07:9B3E` | Offset $00. Start this sequence. |
| `07:9B43` | `DD 9A` | `07` | `07:9ADD` | `07:9B3E` | Offset $02. Check for completion. |
| `07:9B4C` | `61 C8 08` | encoded | `08:C861` | `07:9B4B` | Reset linked positions from the selected group. |
| `07:9B52` | `05 C7 08` | encoded | `08:C705` | `07:9B51` | Start the selected part sequence. |
| `07:9B5B` | `5F 9B` | `07` | `07:9B5F` | `07:9B58` | Offset $00. Start this sequence. |
| `07:9B5D` | `DD 9A` | `07` | `07:9ADD` | `07:9B58` | Offset $02. Check for completion. |
| `07:9B66` | `05 C7 08` | encoded | `08:C705` | `07:9B65` | Start the selected part sequence. |
| `07:9B6F` | `73 9B` | `07` | `07:9B73` | `07:9B6C` | Offset $00. Start this sequence. |
| `07:9B71` | `DD 9A` | `07` | `07:9ADD` | `07:9B6C` | Offset $02. Check for completion. |
| `07:9B7A` | `61 C8 08` | encoded | `08:C861` | `07:9B79` | Reset linked positions from the selected group. |
| `07:9B80` | `05 C7 08` | encoded | `08:C705` | `07:9B7F` | Start the selected part sequence. |
| `07:9ADE` | `DB C6 08` | encoded | `08:C6DB` | `07:9ADD` | Advance sequence. |
| `07:9B92` | `98 9B` | `07` | `07:9B98` | `07:9B8F` | Offset $00. Set up part B. |
| `07:9B94` | `A8 9B` | `07` | `07:9BA8` | `07:9B8F` | Offset $02. Check defeat and commands. |
| `07:9B96` | `AC 9C` | `07` | `07:9CAC` | `07:9B8F` | Offset $04. Follow without further command dispatch. |
| `07:9BA5` | `B1 C7 08` | encoded | `08:C7B1` | `07:9BA4` | Request 4 linked records via the group constructor. |
| `07:9BBB` | `D3 A2` | `07` | `07:A2D3` | `07:9BBA` | Reset the step and install the low seven bits. |
| `07:9BCD` | `D8 A2` | `07` | `07:A2D8` | `07:9BCC` | Add owner displacement to this part. |
| `07:9BD2` | `F6 C8 08` | encoded | `08:C8F6` | `07:9BD1` | Propagate this part displacement to 4 records. |
| `07:9BD5` | `34 9C` | `07` | `07:9C34` | `07:9BC4` | Offset $00. Idle return. |
| `07:9BD7` | `1B 9C` | `07` | `07:9C1B` | `07:9BC4` | Offset $02. Linked part handler at $9C1B. |
| `07:9BD9` | `49 9C` | `07` | `07:9C49` | `07:9BC4` | Offset $04. Linked part handler at $9C49. |
| `07:9BDB` | `7D 9C` | `07` | `07:9C7D` | `07:9BC4` | Offset $06. Linked part handler at $9C7D. |
| `07:9BDD` | `91 9C` | `07` | `07:9C91` | `07:9BC4` | Offset $08. Linked part handler at $9C91. |
| `07:9BDF` | `63 9C` | `07` | `07:9C63` | `07:9BC4` | Offset $0A. Linked part handler at $9C63. |
| `07:9BE1` | `EA 9B` | `07` | `07:9BEA` | `07:9BC4` | Offset $0C. Linked part handler at $9BEA. |
| `07:9BE3` | `35 9C` | `07` | `07:9C35` | `07:9BC4` | Offset $0E. Linked part handler at $9C35. |
| `07:9BE5` | `E9 9B` | `07` | `07:9BE9` | `07:9BC4` | Offset $10. Idle return. |
| `07:9BE7` | `E9 9B` | `07` | `07:9BE9` | `07:9BC4` | Offset $12. Idle return. |
| `07:9CAD` | `D8 A2` | `07` | `07:A2D8` | `07:9CAC` | Track the owner without checking $1F5B. |
| `07:9CB2` | `F6 C8 08` | encoded | `08:C8F6` | `07:9CB1` | Propagate displacement to the group. |
| `07:9BEF` | `F3 9B` | `07` | `07:9BF3` | `07:9BEC` | Offset $00. Start this sequence. |
| `07:9BF1` | `04 9C` | `07` | `07:9C04` | `07:9BEC` | Offset $02. Check for completion. |
| `07:9BFA` | `61 C8 08` | encoded | `08:C861` | `07:9BF9` | Reset linked positions from the selected group. |
| `07:9C00` | `05 C7 08` | encoded | `08:C705` | `07:9BFF` | Start the selected part sequence. |
| `07:9C20` | `24 9C` | `07` | `07:9C24` | `07:9C1D` | Offset $00. Start this sequence. |
| `07:9C22` | `04 9C` | `07` | `07:9C04` | `07:9C1D` | Offset $02. Check for completion. |
| `07:9C2B` | `61 C8 08` | encoded | `08:C861` | `07:9C2A` | Reset linked positions from the selected group. |
| `07:9C31` | `05 C7 08` | encoded | `08:C705` | `07:9C30` | Start the selected part sequence. |
| `07:9C3A` | `3E 9C` | `07` | `07:9C3E` | `07:9C37` | Offset $00. Start this sequence. |
| `07:9C3C` | `04 9C` | `07` | `07:9C04` | `07:9C37` | Offset $02. Check for completion. |
| `07:9C45` | `05 C7 08` | encoded | `08:C705` | `07:9C44` | Start the selected part sequence. |
| `07:9C4E` | `52 9C` | `07` | `07:9C52` | `07:9C4B` | Offset $00. Start this sequence. |
| `07:9C50` | `04 9C` | `07` | `07:9C04` | `07:9C4B` | Offset $02. Check for completion. |
| `07:9C59` | `61 C8 08` | encoded | `08:C861` | `07:9C58` | Reset linked positions from the selected group. |
| `07:9C5F` | `05 C7 08` | encoded | `08:C705` | `07:9C5E` | Start the selected part sequence. |
| `07:9C68` | `6C 9C` | `07` | `07:9C6C` | `07:9C65` | Offset $00. Start this sequence. |
| `07:9C6A` | `04 9C` | `07` | `07:9C04` | `07:9C65` | Offset $02. Check for completion. |
| `07:9C73` | `61 C8 08` | encoded | `08:C861` | `07:9C72` | Reset linked positions from the selected group. |
| `07:9C79` | `05 C7 08` | encoded | `08:C705` | `07:9C78` | Start the selected part sequence. |
| `07:9C82` | `86 9C` | `07` | `07:9C86` | `07:9C7F` | Offset $00. Start this sequence. |
| `07:9C84` | `04 9C` | `07` | `07:9C04` | `07:9C7F` | Offset $02. Check for completion. |
| `07:9C8D` | `05 C7 08` | encoded | `08:C705` | `07:9C8C` | Start the selected part sequence. |
| `07:9C96` | `9A 9C` | `07` | `07:9C9A` | `07:9C93` | Offset $00. Start this sequence. |
| `07:9C98` | `04 9C` | `07` | `07:9C04` | `07:9C93` | Offset $02. Check for completion. |
| `07:9CA1` | `61 C8 08` | encoded | `08:C861` | `07:9CA0` | Reset linked positions from the selected group. |
| `07:9CA7` | `05 C7 08` | encoded | `08:C705` | `07:9CA6` | Start the selected part sequence. |
| `07:9C05` | `DB C6 08` | encoded | `08:C6DB` | `07:9C04` | Advance sequence. |
| `07:9CBA` | `C0 9C` | `07` | `07:9CC0` | `07:9CB7` | Offset $00. Set up part C. |
| `07:9CBC` | `CE 9C` | `07` | `07:9CCE` | `07:9CB7` | Offset $02. Check defeat and commands. |
| `07:9CBE` | `F8 9D` | `07` | `07:9DF8` | `07:9CB7` | Offset $04. Follow without further command dispatch. |
| `07:9CCB` | `B1 C7 08` | encoded | `08:C7B1` | `07:9CCA` | Request 5 linked records via the group constructor. |
| `07:9CE1` | `D3 A2` | `07` | `07:A2D3` | `07:9CE0` | Reset the step and install the low seven bits. |
| `07:9CEE` | `D8 A2` | `07` | `07:A2D8` | `07:9CED` | Add owner displacement to this part. |
| `07:9CF3` | `F6 C8 08` | encoded | `08:C8F6` | `07:9CF2` | Propagate this part displacement to 5 records. |
| `07:9CF6` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Offset $00. Idle return. |
| `07:9CF8` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Offset $02. Idle return. |
| `07:9CFA` | `C4 9D` | `07` | `07:9DC4` | `07:9CEA` | Offset $04. Linked part handler at $9DC4. |
| `07:9CFC` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Offset $06. Idle return. |
| `07:9CFE` | `3A 9D` | `07` | `07:9D3A` | `07:9CEA` | Offset $08. Linked part handler at $9D3A. |
| `07:9D00` | `DE 9D` | `07` | `07:9DDE` | `07:9CEA` | Offset $0A. Linked part handler at $9DDE. |
| `07:9D02` | `AA 9D` | `07` | `07:9DAA` | `07:9CEA` | Offset $0C. Linked part handler at $9DAA. |
| `07:9D04` | `0F 9D` | `07` | `07:9D0F` | `07:9CEA` | Offset $0E. Linked part handler at $9D0F. |
| `07:9D06` | `90 9D` | `07` | `07:9D90` | `07:9CEA` | Offset $10. Linked part handler at $9D90. |
| `07:9D08` | `76 9D` | `07` | `07:9D76` | `07:9CEA` | Offset $12. Linked part handler at $9D76. |
| `07:9D0A` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Offset $14. Linked part handler at $9D54. |
| `07:9D0C` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Offset $16. Linked part handler at $9D54. |
| `07:9DF9` | `D8 A2` | `07` | `07:A2D8` | `07:9DF8` | Track the owner without checking $1F5B. |
| `07:9DFE` | `F6 C8 08` | encoded | `08:C8F6` | `07:9DFD` | Propagate displacement to the group. |
| `07:9D14` | `18 9D` | `07` | `07:9D18` | `07:9D11` | Offset $00. Start this sequence. |
| `07:9D16` | `23 9D` | `07` | `07:9D23` | `07:9D11` | Offset $02. Check for completion. |
| `07:9D1F` | `05 C7 08` | encoded | `08:C705` | `07:9D1E` | Start the selected part sequence. |
| `07:9D3F` | `43 9D` | `07` | `07:9D43` | `07:9D3C` | Offset $00. Start this sequence. |
| `07:9D41` | `23 9D` | `07` | `07:9D23` | `07:9D3C` | Offset $02. Check for completion. |
| `07:9D4A` | `61 C8 08` | encoded | `08:C861` | `07:9D49` | Reset linked positions from the selected group. |
| `07:9D50` | `05 C7 08` | encoded | `08:C705` | `07:9D4F` | Start the selected part sequence. |
| `07:9D59` | `5D 9D` | `07` | `07:9D5D` | `07:9D56` | Offset $00. Start this sequence. |
| `07:9D5B` | `23 9D` | `07` | `07:9D23` | `07:9D56` | Offset $02. Check for completion. |
| `07:9D64` | `61 C8 08` | encoded | `08:C861` | `07:9D63` | Reset linked positions from the selected group. |
| `07:9D72` | `05 C7 08` | encoded | `08:C705` | `07:9D71` | Start the selected part sequence. |
| `07:9D7B` | `7F 9D` | `07` | `07:9D7F` | `07:9D78` | Offset $00. Start this sequence. |
| `07:9D7D` | `23 9D` | `07` | `07:9D23` | `07:9D78` | Offset $02. Check for completion. |
| `07:9D86` | `61 C8 08` | encoded | `08:C861` | `07:9D85` | Reset linked positions from the selected group. |
| `07:9D8C` | `05 C7 08` | encoded | `08:C705` | `07:9D8B` | Start the selected part sequence. |
| `07:9D95` | `99 9D` | `07` | `07:9D99` | `07:9D92` | Offset $00. Start this sequence. |
| `07:9D97` | `23 9D` | `07` | `07:9D23` | `07:9D92` | Offset $02. Check for completion. |
| `07:9DA0` | `61 C8 08` | encoded | `08:C861` | `07:9D9F` | Reset linked positions from the selected group. |
| `07:9DA6` | `05 C7 08` | encoded | `08:C705` | `07:9DA5` | Start the selected part sequence. |
| `07:9DAF` | `B3 9D` | `07` | `07:9DB3` | `07:9DAC` | Offset $00. Start this sequence. |
| `07:9DB1` | `23 9D` | `07` | `07:9D23` | `07:9DAC` | Offset $02. Check for completion. |
| `07:9DBA` | `61 C8 08` | encoded | `08:C861` | `07:9DB9` | Reset linked positions from the selected group. |
| `07:9DC0` | `05 C7 08` | encoded | `08:C705` | `07:9DBF` | Start the selected part sequence. |
| `07:9DC9` | `CD 9D` | `07` | `07:9DCD` | `07:9DC6` | Offset $00. Start this sequence. |
| `07:9DCB` | `23 9D` | `07` | `07:9D23` | `07:9DC6` | Offset $02. Check for completion. |
| `07:9DD4` | `61 C8 08` | encoded | `08:C861` | `07:9DD3` | Reset linked positions from the selected group. |
| `07:9DDA` | `05 C7 08` | encoded | `08:C705` | `07:9DD9` | Start the selected part sequence. |
| `07:9DE3` | `E7 9D` | `07` | `07:9DE7` | `07:9DE0` | Offset $00. Start this sequence. |
| `07:9DE5` | `23 9D` | `07` | `07:9D23` | `07:9DE0` | Offset $02. Check for completion. |
| `07:9DEE` | `61 C8 08` | encoded | `08:C861` | `07:9DED` | Reset linked positions from the selected group. |
| `07:9DF4` | `05 C7 08` | encoded | `08:C705` | `07:9DF3` | Start the selected part sequence. |
| `07:9D24` | `DB C6 08` | encoded | `08:C6DB` | `07:9D23` | Advance sequence. |
| `07:9E06` | `0C 9E` | `07` | `07:9E0C` | `07:9E03` | Offset $00. Set up part D. |
| `07:9E08` | `1C 9E` | `07` | `07:9E1C` | `07:9E03` | Offset $02. Check defeat and commands. |
| `07:9E0A` | `3E 9F` | `07` | `07:9F3E` | `07:9E03` | Offset $04. Follow without further command dispatch. |
| `07:9E19` | `B1 C7 08` | encoded | `08:C7B1` | `07:9E18` | Request 5 linked records via the group constructor. |
| `07:9E2F` | `D3 A2` | `07` | `07:A2D3` | `07:9E2E` | Reset the step and install the low seven bits. |
| `07:9E3C` | `D8 A2` | `07` | `07:A2D8` | `07:9E3B` | Add owner displacement to this part. |
| `07:9E41` | `F6 C8 08` | encoded | `08:C8F6` | `07:9E40` | Propagate this part displacement to 5 records. |
| `07:9E44` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Offset $00. Idle return. |
| `07:9E46` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Offset $02. Idle return. |
| `07:9E48` | `0A 9F` | `07` | `07:9F0A` | `07:9E38` | Offset $04. Linked part handler at $9F0A. |
| `07:9E4A` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Offset $06. Idle return. |
| `07:9E4C` | `88 9E` | `07` | `07:9E88` | `07:9E38` | Offset $08. Linked part handler at $9E88. |
| `07:9E4E` | `24 9F` | `07` | `07:9F24` | `07:9E38` | Offset $0A. Linked part handler at $9F24. |
| `07:9E50` | `F0 9E` | `07` | `07:9EF0` | `07:9E38` | Offset $0C. Linked part handler at $9EF0. |
| `07:9E52` | `5D 9E` | `07` | `07:9E5D` | `07:9E38` | Offset $0E. Linked part handler at $9E5D. |
| `07:9E54` | `C4 9E` | `07` | `07:9EC4` | `07:9E38` | Offset $10. Linked part handler at $9EC4. |
| `07:9E56` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Offset $12. Idle return. |
| `07:9E58` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Offset $14. Linked part handler at $9EA2. |
| `07:9E5A` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Offset $16. Linked part handler at $9EA2. |
| `07:9F3F` | `D8 A2` | `07` | `07:A2D8` | `07:9F3E` | Track the owner without checking $1F5B. |
| `07:9F44` | `F6 C8 08` | encoded | `08:C8F6` | `07:9F43` | Propagate displacement to the group. |
| `07:9E62` | `66 9E` | `07` | `07:9E66` | `07:9E5F` | Offset $00. Start this sequence. |
| `07:9E64` | `71 9E` | `07` | `07:9E71` | `07:9E5F` | Offset $02. Check for completion. |
| `07:9E6D` | `05 C7 08` | encoded | `08:C705` | `07:9E6C` | Start the selected part sequence. |
| `07:9E8D` | `91 9E` | `07` | `07:9E91` | `07:9E8A` | Offset $00. Start this sequence. |
| `07:9E8F` | `71 9E` | `07` | `07:9E71` | `07:9E8A` | Offset $02. Check for completion. |
| `07:9E98` | `61 C8 08` | encoded | `08:C861` | `07:9E97` | Reset linked positions from the selected group. |
| `07:9E9E` | `05 C7 08` | encoded | `08:C705` | `07:9E9D` | Start the selected part sequence. |
| `07:9EA7` | `AB 9E` | `07` | `07:9EAB` | `07:9EA4` | Offset $00. Start this sequence. |
| `07:9EA9` | `71 9E` | `07` | `07:9E71` | `07:9EA4` | Offset $02. Check for completion. |
| `07:9EB2` | `61 C8 08` | encoded | `08:C861` | `07:9EB1` | Reset linked positions from the selected group. |
| `07:9EC0` | `05 C7 08` | encoded | `08:C705` | `07:9EBF` | Start the selected part sequence. |
| `07:9EF5` | `F9 9E` | `07` | `07:9EF9` | `07:9EF2` | Offset $00. Start this sequence. |
| `07:9EF7` | `D7 9E` | `07` | `07:9ED7` | `07:9EF2` | Offset $02. Check for completion. |
| `07:9F00` | `61 C8 08` | encoded | `08:C861` | `07:9EFF` | Reset linked positions from the selected group. |
| `07:9F06` | `05 C7 08` | encoded | `08:C705` | `07:9F05` | Start the selected part sequence. |
| `07:9F0F` | `13 9F` | `07` | `07:9F13` | `07:9F0C` | Offset $00. Start this sequence. |
| `07:9F11` | `71 9E` | `07` | `07:9E71` | `07:9F0C` | Offset $02. Check for completion. |
| `07:9F1A` | `61 C8 08` | encoded | `08:C861` | `07:9F19` | Reset linked positions from the selected group. |
| `07:9F20` | `05 C7 08` | encoded | `08:C705` | `07:9F1F` | Start the selected part sequence. |
| `07:9F29` | `2D 9F` | `07` | `07:9F2D` | `07:9F26` | Offset $00. Start this sequence. |
| `07:9F2B` | `D7 9E` | `07` | `07:9ED7` | `07:9F26` | Offset $02. Check for completion. |
| `07:9F34` | `61 C8 08` | encoded | `08:C861` | `07:9F33` | Reset linked positions from the selected group. |
| `07:9F3A` | `05 C7 08` | encoded | `08:C705` | `07:9F39` | Start the selected part sequence. |
| `07:9E72` | `DB C6 08` | encoded | `08:C6DB` | `07:9E71` | Advance sequence. |
| `07:A213` | `19 A2` | `07` | `07:A219` | `07:A210` | Offset $00. Set up part F. |
| `07:A215` | `29 A2` | `07` | `07:A229` | `07:A210` | Offset $02. Check defeat and commands. |
| `07:A217` | `CA A2` | `07` | `07:A2CA` | `07:A210` | Offset $04. Follow without further command dispatch. |
| `07:A226` | `B1 C7 08` | encoded | `08:C7B1` | `07:A225` | Request 2 linked records via the group constructor. |
| `07:A23C` | `D3 A2` | `07` | `07:A2D3` | `07:A23B` | Reset the step and install the low seven bits. |
| `07:A249` | `D8 A2` | `07` | `07:A2D8` | `07:A248` | Add owner displacement to this part. |
| `07:A24E` | `F6 C8 08` | encoded | `08:C8F6` | `07:A24D` | Propagate this part displacement to 2 records. |
| `07:A251` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $00. Idle return. |
| `07:A253` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $02. Idle return. |
| `07:A255` | `B0 A2` | `07` | `07:A2B0` | `07:A245` | Offset $04. Linked part handler at $A2B0. |
| `07:A257` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $06. Idle return. |
| `07:A259` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $08. Idle return. |
| `07:A25B` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $0A. Idle return. |
| `07:A25D` | `9C A2` | `07` | `07:A29C` | `07:A245` | Offset $0C. Linked part handler at $A29C. |
| `07:A25F` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $0E. Idle return. |
| `07:A261` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $10. Idle return. |
| `07:A263` | `69 A2` | `07` | `07:A269` | `07:A245` | Offset $12. Idle return. |
| `07:A265` | `6A A2` | `07` | `07:A26A` | `07:A245` | Offset $14. Linked part handler at $A26A. |
| `07:A267` | `6A A2` | `07` | `07:A26A` | `07:A245` | Offset $16. Linked part handler at $A26A. |
| `07:A2CB` | `D8 A2` | `07` | `07:A2D8` | `07:A2CA` | Track the owner without checking $1F5B. |
| `07:A2D0` | `F6 C8 08` | encoded | `08:C8F6` | `07:A2CF` | Propagate displacement to the group. |
| `07:A2A1` | `A5 A2` | `07` | `07:A2A5` | `07:A29E` | Offset $00. Start this sequence. |
| `07:A2A3` | `85 A2` | `07` | `07:A285` | `07:A29E` | Offset $02. Check for completion. |
| `07:A2AC` | `05 C7 08` | encoded | `08:C705` | `07:A2AB` | Start the selected part sequence. |
| `07:A2B5` | `B9 A2` | `07` | `07:A2B9` | `07:A2B2` | Offset $00. Start this sequence. |
| `07:A2B7` | `85 A2` | `07` | `07:A285` | `07:A2B2` | Offset $02. Check for completion. |
| `07:A2C0` | `61 C8 08` | encoded | `08:C861` | `07:A2BF` | Reset linked positions from the selected group. |
| `07:A2C6` | `05 C7 08` | encoded | `08:C705` | `07:A2C5` | Start the selected part sequence. |
| `07:A286` | `DB C6 08` | encoded | `08:C6DB` | `07:A285` | Advance sequence. |
| `07:9ECD` | `61 C8 08` | encoded | `08:C861` | `07:9ECC` | Reset linked positions. |
| `07:9ED3` | `05 C7 08` | encoded | `08:C705` | `07:9ED2` | Select the sequence. |
| `07:9ED8` | `DB C6 08` | encoded | `08:C6DB` | `07:9ED7` | Advance sequence. |
| `07:A273` | `61 C8 08` | encoded | `08:C861` | `07:A272` | Reset group 4. |
| `07:A281` | `05 C7 08` | encoded | `08:C705` | `07:A280` | Start sequence. |
| `08:C7EE` | `70 DA 00` | encoded | `00:DA70` | `08:C7ED` | Returns A8 X16. Z reports success. |
| `08:C7C7` | `5D A1` | `06` | `06:A15D` | `08:C7C6` | Group table base. Apply two relative offsets before reading a count. |
| `08:C858` | `D1 C8` | `08` | `08:C8D1` | `08:C857` | Clear only records already registered by this group. Returns A8 X8. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Offset 2, small slots at $1818 with 32-byte stride. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Offset 6, enemy slots at $0D18 with 64-byte stride. |
| `80:F655` | `E0 F6` | `80` | `80:F6E0` | `80:D01C` | Small ID $01, secondary records. |
| `80:F68D` | `68 F7` | `80` | `80:F768` | `80:D01C` | Small ID $1D, opening handshake. |
| `80:FBAC` | `A9 FC` | `80` | `80:FCA9` | `80:D225` | Enemy ID $0F, secondary contact records. |
| `80:F6E1` | `60 E5 01` | encoded | `01:E560` | `80:F6E0` | Enter small secondary controller. |
| `80:F769` | `09 E3 02` | encoded | `02:E309` | `80:F768` | Enter opening handshake controller. |
| `80:FCAA` | `EF B8 01` | encoded | `01:B8EF` | `80:FCA9` | Enter contact secondary controller. |
| `01:E565` | `6B E5` | `01` | `01:E56B` | `01:E562` | Offset $00. Set up small role. |
| `01:E567` | `84 E5` | `01` | `01:E584` | `01:E562` | Offset $02. Move or observe defeat. |
| `01:E569` | `A2 E5` | `01` | `01:E5A2` | `01:E562` | Offset $04. Defeat action. |
| `01:E581` | `90 C6 08` | encoded | `08:C690` | `01:E580` | Initialize sequence. |
| `01:E59B` | `AF D9 00` | encoded | `00:D9AF` | `01:E59A` | Integrate. |
| `01:E59F` | `59 D8 00` | encoded | `00:D859` | `01:E59E` | Common visibility path. |
| `01:E5A7` | `AD E5` | `01` | `01:E5AD` | `01:E5A4` | Offset $00. Wait for bit 6. |
| `01:E5A9` | `33 E6` | `01` | `01:E633` | `01:E5A4` | Offset $02. First motion phase. |
| `01:E5AB` | `81 E6` | `01` | `01:E681` | `01:E5A4` | Offset $04. Later phase. |
| `01:E5B5` | `42 CB 08` | encoded | `08:CB42` | `01:E5B4` | Draw a position relative to camera X. |
| `01:E5F4` | `42 CB 08` | encoded | `08:CB42` | `01:E5F3` | Consume another random value. |
| `01:E602` | `90 C6 08` | encoded | `08:C690` | `01:E601` | Start secondary sequence. |
| `01:E60D` | `42 CB 08` | encoded | `08:CB42` | `01:E60C` | Consume a velocity draw. |
| `01:B8F7` | `FB B8` | `01` | `01:B8FB` | `01:B8F4` | Offset $00. C and D contact secondary. |
| `01:B8F9` | `68 BA` | `01` | `01:BA68` | `01:B8F4` | Offset $02. A and B gate secondary. |
| `01:B900` | `06 B9` | `01` | `01:B906` | `01:B8FD` | Offset $00. Configure. |
| `01:B902` | `25 B9` | `01` | `01:B925` | `01:B8FD` | Offset $02. Check hits. |
| `01:B904` | `A1 B9` | `01` | `01:B9A1` | `01:B8FD` | Offset $04. Defeat. |
| `01:B922` | `90 C6 08` | encoded | `08:C690` | `01:B921` | Start sequence. |
| `01:B93D` | `AF D9 00` | encoded | `00:D9AF` | `01:B93C` | Integrate if remaining motion is nonzero. |
| `01:B945` | `9A D7 08` | encoded | `08:D79A` | `01:B944` | Weapon service. |
| `01:B949` | `52 D7 08` | encoded | `08:D752` | `01:B948` | Player contact. |
| `01:B95C` | `59 D8 00` | encoded | `00:D859` | `01:B95B` | Visibility service. |
| `01:B95F` | `A0 B9` | `01` | `01:B9A0` | `01:B958` | Offset $00. Idle. |
| `01:B961` | `63 B9` | `01` | `01:B963` | `01:B958` | Offset $02. Contact response. |
| `01:BA6D` | `73 BA` | `01` | `01:BA73` | `01:BA6A` | Offset $00. Configure. |
| `01:BA6F` | `92 BA` | `01` | `01:BA92` | `01:BA6A` | Offset $02. Gate and check hits. |
| `01:BA71` | `F3 BA` | `01` | `01:BAF3` | `01:BA6A` | Offset $04. Defeat. |
| `01:BA8F` | `90 C6 08` | encoded | `08:C690` | `01:BA8E` | Select sequence 5. |
| `01:BAAA` | `AF D9 00` | encoded | `00:D9AF` | `01:BAA9` | Move before testing the shared byte. |
| `01:BAC8` | `9A D7 08` | encoded | `08:D79A` | `01:BAC7` | Weapon service. |
| `01:BACC` | `52 D7 08` | encoded | `08:D752` | `01:BACB` | Player contact. |
| `01:BAD0` | `34 D8 00` | encoded | `00:D834` | `01:BACF` | Draw service. |
| `01:BAD3` | `F2 BA` | `01` | `01:BAF2` | `01:BAC4` | Offset $00. Idle. |
| `01:BAD5` | `D7 BA` | `01` | `01:BAD7` | `01:BAC4` | Offset $02. Wait for completion. |
| `01:BAD8` | `73 C6 08` | encoded | `08:C673` | `01:BAD7` | Advance sequence. |
| `01:BAEF` | `90 C6 08` | encoded | `08:C690` | `01:BAEE` | Restart idle sequence. |
| `07:9F4C` | `52 9F` | `07` | `07:9F52` | `07:9F49` | Offset $00. Initialize target. |
| `07:9F4E` | `A0 9F` | `07` | `07:9FA0` | `07:9F49` | Offset $02. Receive commands and hits. |
| `07:9F50` | `21 A1` | `07` | `07:A121` | `07:9F49` | Offset $04. Defeat. |
| `07:9F53` | `22 DA 00` | encoded | `00:DA22` | `07:9F52` | Initialize common enemy state. |
| `07:9F94` | `EE A1` | `07` | `07:A1EE` | `07:9F93` | Request a small $1D record. |
| `07:9F9D` | `90 C6 08` | encoded | `08:C690` | `07:9F9C` | Select idle sequence. |
| `07:9F65` | `BA C2` | `06` | `06:C2BA` | `07:9F64` | Target contact geometry in the normal data bank. |
| `07:9FA8` | `D3 A2` | `07` | `07:A2D3` | `07:9FA7` | Set action and reset step. |
| `07:9FB5` | `D8 A2` | `07` | `07:A2D8` | `07:9FB4` | Apply integer owner displacement. |
| `07:9FB8` | `9A D7 08` | encoded | `08:D79A` | `07:9FB7` | Weapon service tested before player contact. |
| `07:9FCD` | `1E 85 00` | encoded | `00:851E` | `07:9FCC` | Submit command before common tail. |
| `07:A020` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $00. Idle. |
| `07:A022` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $02. Idle. |
| `07:A024` | `05 A1` | `07` | `07:A105` | `07:9FB1` | Offset $04. Select tracked HP slot. |
| `07:A026` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $06. Idle. |
| `07:A028` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $08. Idle. |
| `07:A02A` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $0A. Idle. |
| `07:A02C` | `DC A0` | `07` | `07:A0DC` | `07:9FB1` | Offset $0C. Wait for target sequence. |
| `07:A02E` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $0E. Idle. |
| `07:A030` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $10. Idle. |
| `07:A032` | `36 A0` | `07` | `07:A036` | `07:9FB1` | Offset $12. Idle. |
| `07:A034` | `37 A0` | `07` | `07:A037` | `07:9FB1` | Offset $14. Vulnerability window. |
| `07:9FDD` | `1E 85 00` | encoded | `00:851E` | `07:9FDC` | Request hit feedback. |
| `07:A00D` | `52 D7 08` | encoded | `08:D752` | `07:A00C` | Player contact test. |
| `07:A011` | `B8 C9 08` | encoded | `08:C9B8` | `07:A010` | Update shared state. |
| `07:A01D` | `34 D8 00` | encoded | `00:D834` | `07:A01C` | Use large draw window. |
| `07:A03C` | `44 A0` | `07` | `07:A044` | `07:A039` | Offset $00. Start. |
| `07:A03E` | `60 A0` | `07` | `07:A060` | `07:A039` | Offset $02. Hit response. |
| `07:A040` | `9E A0` | `07` | `07:A09E` | `07:A039` | Offset $04. Move and finish. |
| `07:A042` | `4D A0` | `07` | `07:A04D` | `07:A039` | Offset $06. Wait for hit. |
| `07:A09A` | `90 C6 08` | encoded | `08:C690` | `07:A099` | Select response sequence. |
| `07:A0C0` | `90 C6 08` | encoded | `08:C690` | `07:A0BF` | Reset target sequence. |
| `07:A0C4` | `73 C6 08` | encoded | `08:C673` | `07:A0C3` | Advance even on the completion path. |
| `07:A0D8` | `E3 D9 00` | encoded | `00:D9E3` | `07:A0D7` | Move X before the caller adds any owner delta. |
| `07:A0E1` | `E5 A0` | `07` | `07:A0E5` | `07:A0DE` | Offset $00. Choose sequence. |
| `07:A0E3` | `F0 A0` | `07` | `07:A0F0` | `07:A0DE` | Offset $02. Wait and report. |
| `07:A0EC` | `90 C6 08` | encoded | `08:C690` | `07:A0EB` | Choose sequence 6. |
| `07:A101` | `73 C6 08` | encoded | `08:C673` | `07:A100` | Advance after the check. |
| `07:A10A` | `0E A1` | `07` | `07:A10E` | `07:A107` | Offset $00. Transfer tracked HP source. |
| `07:A10C` | `F0 A0` | `07` | `07:A0F0` | `07:A107` | Offset $02. Wait and report. |
| `07:A115` | `90 C6 08` | encoded | `08:C690` | `07:A114` | Select sequence 2. |
| `07:A126` | `2C A1` | `07` | `07:A12C` | `07:A123` | Offset $00. Await release. |
| `07:A128` | `92 A1` | `07` | `07:A192` | `07:A123` | Offset $02. First motion. |
| `07:A12A` | `E0 A1` | `07` | `07:A1E0` | `07:A123` | Offset $04. Later motion or free. |
| `07:A134` | `42 CB 08` | encoded | `08:CB42` | `07:A133` | Draw a random X within the camera band. |
| `07:A161` | `90 C6 08` | encoded | `08:C690` | `07:A160` | Select detached sequence. |
| `07:A165` | `B8 C9 08` | encoded | `08:C9B8` | `07:A164` | Update shared state. |
| `07:A16D` | `42 CB 08` | encoded | `08:CB42` | `07:A16C` | Second draw. |
| `07:A18C` | `D8 A2` | `07` | `07:A2D8` | `07:A18B` | Follow the moving owner. |
| `07:A18F` | `34 D8 00` | encoded | `00:D834` | `07:A18E` | Visibility test. |
| `07:A198` | `19 D9 00` | encoded | `00:D919` | `07:A197` | Move and accelerate. |
| `07:A1AF` | `42 CB 08` | encoded | `08:CB42` | `07:A1AE` | Choose a lateral velocity. |
| `07:A1CA` | `1E 85 00` | encoded | `00:851E` | `07:A1C9` | Impact command. |
| `07:A1D0` | `A9 DF 08` | encoded | `08:DFA9` | `07:A1CF` | Feedback request. |
| `07:A1DC` | `34 D8 00` | encoded | `00:D834` | `07:A1DB` | Visibility test. |
| `07:A1E5` | `5C DB 00` | encoded | `00:DB5C` | `07:A1E4` | Otherwise free the record. |
| `07:A1E9` | `19 D9 00` | encoded | `00:D919` | `07:A1E8` | Integrate before the parity check. |
| `07:A1EF` | `97 DA 00` | encoded | `00:DA97` | `07:A1EE` | Search the small pool. Return A8 X16. |
| `07:A208` | `D4 E2 08` | encoded | `08:E2D4` | `07:A207` | Copy integer coordinates. |
| `02:E30E` | `14 E3` | `02` | `02:E314` | `02:E30B` | Offset $00. Initialize. |
| `02:E310` | `26 E3` | `02` | `02:E326` | `02:E30B` | Offset $02. Follow target. |
| `02:E312` | `85 E3` | `02` | `02:E385` | `02:E30B` | Offset $04. Free. |
| `02:E323` | `90 C6 08` | encoded | `08:C690` | `02:E322` | Set initial sequence. |
| `02:E337` | `34 D8 00` | encoded | `00:D834` | `02:E336` | Use the large draw window. |
| `02:E33A` | `3E E3` | `02` | `02:E33E` | `02:E333` | Offset $00. Copy target position. |
| `02:E33C` | `58 E3` | `02` | `02:E358` | `02:E333` | Offset $02. Wait for sequence completion. |
| `02:E365` | `1E 85 00` | encoded | `00:851E` | `02:E364` | Issue only when the extra condition also passes. |
| `02:E381` | `73 C6 08` | encoded | `08:C673` | `02:E380` | Advance sequence after testing. |
| `02:E386` | `5C DB 00` | encoded | `00:DB5C` | `02:E385` | Free without resetting the stage marker. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Dispatch only occupied records with A8 and X8. |
| `00:D6FE` | `08 D7` | `00` | `00:D708` | `00:D6FB` | Offset $00. Initialization leads to the HP high-bit write. |
| `00:D700` | `48 D7` | `00` | `00:D748` | `00:D6FB` | Offset $02. Read the selected actor. |
| `00:D702` | `E7 D7` | `00` | `00:D7E7` | `00:D6FB` | Offset $04. Clear path. |
| `00:D704` | `FF D7` | `00` | `00:D7FF` | `00:D6FB` | Offset $06. Alternate transition. |
| `00:D706` | `E4 D6` | `00` | `00:D6E4` | `00:D6FB` | Offset $08. Return. |
| `00:D751` | `E6 D7` | `00` | `00:D7E6` | `00:D750` | Otherwise return. |
| `08:85DD` | `DF 85` | `08` | `08:85DF` | `07:9539` | The word read with DBR $08 is the base used for relative motion references. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E735` | `036735` | `01:E5E8` | 16 | 1 | 1 | 16 | With all sixteen small ID $01 slots admitted in order, the first read maps the shared counter to the attribute selector. $01:E5FE repeats it for the pose. |
| `06:E750` | `036750` | `01:E5EC` | 5 | 1 | 1 | 5 | Operand `06:E74D`, first byte index 3. Only selectors three through seven occur in these sixteen records. Selector four contributes bit one before the random high bits are merged. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Enemy dispatcher in the upper LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Snapshot integer X for the linked roles.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Snapshot integer Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the draw marker.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double the ID byte, so $0E selects byte offset $1C.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Read the program-bank word at $80:FBAA.
```

### 80:FCA4

Local bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA4   8   8   JSL $079329       ; Call the seven-way controller in bank $07 with byte accumulator and indexes.
80:FCA8   8   8   RTS               ; Return to the enemy sweep.
```

### 07:9329

Role dispatch shared by all seven records.

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B           ; Use subtype +$0B directly as a byte offset. Placement supplies zero and the owner creates 2 through 12 in reverse order.
07:932B   8   8   JMP ($932E,X)     ; No further scaling or bounds check here.
```

### 07:933C

Owner lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:933C   8   8   LDX $01
07:933E   8   8   JMP ($9341,X)     ; Seven little-endian words indexed by even mode.
```

### 07:934F

Enter the encounter.

```asm
; Source    M   X   Instruction       Interpretation
07:934F   8   8   LDA #$02
07:9351   8   8   STA $01           ; Switch to the ready check for the next dispatch.
07:9353   8   8   LDA #$30
07:9355   8   8   TSB $0A7A         ; Set player-context bits 4 and 5.
07:9358   8   8   LDA #$0A
07:935A   8   8   STA $1F18
07:935D   8   8   LDA #$05
07:935F   8   8   STA $1F1A         ; Supply the pair 10 and 5.
07:9362   8   8   JSL $00AD18       ; Run shared setup.
07:9366   8   8   LDA #$02
07:9368   8   8   STA $00CF
07:936B   8   8   LDA $001F39
07:936F   8   8   BEQ $07:9377      ; Skip the optional request when zero.
07:9371   8   8   LDA #$26
07:9373   8   8   JSL $008457       ; Optional shared command.
07:9377   8   8   JML $00B1A8       ; Tail-call transition service.
```

### 07:937B

Ready gate and starting coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:937B   8   8   LDA $0040
07:937E   8   8   BNE $07:93D7      ; Any nonzero $0040 leaves mode 2 pending.
07:9380   8   8   JSL $00DA22       ; Initialize common enemy defaults.
07:9384   8   8   LDA #$04
07:9386   8   8   STA $01           ; Select mode 4.
07:9388   8   8   LDA #$0A
07:938A   8   8   STA $1E99
07:938D   8   8   STA $1EAA
07:9390   8   8   LDA #$40
07:9392   8   8   STA $0A41
07:9395   8   8   REP #$21
07:9397  16   8   STZ $1F54         ; Overlapping word clears cover $1F54 through $1F5A.
07:939A  16   8   STZ $1F55
07:939D  16   8   STZ $1F56
07:93A0  16   8   STZ $1F57
07:93A3  16   8   STZ $1F58
07:93A6  16   8   STZ $1F59
07:93A9  16   8   LDA $09DD
07:93AC  16   8   ADC #$0078        ; REP #$21 supplied clear carry. Place owner 120 pixels to the right of player X.
07:93AF  16   8   STA $05
07:93B1  16   8   LDA #$02B0
07:93B4  16   8   STA $08           ; Set Y=688, replacing the event coordinate.
07:93B6  16   8   LDA #$0670
07:93B9  16   8   STA $12
07:93BB  16   8   LDA #$0758
07:93BE  16   8   STA $14           ; Store word pair $0670 and $0758 in +$12 and +$14.
07:93C0  16   8   LDA #$E6D0
07:93C3  16   8   STA $1E62
07:93C6  16   8   LDA #$00A8
07:93C9  16   8   STA $1E62         ; Second write to $1E62 replaces $E6D0 with $00A8.
07:93CC  16   8   SEP #$20
07:93CE   8   8   LDA #$21
07:93D0   8   8   STA $33           ; Set countdown 33.
07:93D2   8   8   LDA #$02
07:93D4   8   8   TRB $00C1
07:93D7   8   8   RTL
```

### 07:93D8

Pre-assembly delay.

```asm
; Source    M   X   Instruction       Interpretation
07:93D8   8   8   JSL $00E26D       ; Publish this slot to the shared service.
07:93DC   8   8   DEC $33           ; Decrement before testing. Select mode 6 on the 33rd visit.
07:93DE   8   8   BNE $07:93E4
07:93E0   8   8   LDA #$06
07:93E2   8   8   STA $01
07:93E4   8   8   RTL
```

### 07:93E5

Single intervening visit.

```asm
; Source    M   X   Instruction       Interpretation
07:93E5   8   8   LDA #$08
07:93E7   8   8   STA $01           ; Select assembly for a later dispatch.
07:93E9   8   8   RTL
```

### 07:93EA

Allocate six linked enemy slots in descending role order.

```asm
; Source    M   X   Instruction       Interpretation
07:93EA   8   8   LDA #$0A
07:93EC   8   8   STA $01           ; Enter fight mode unconditionally.
07:93EE   8   8   LDA #$02
07:93F0   8   8   JSR $A2D3         ; Set initial action 2 and clear step.
07:93F3   8   8   REP #$10
07:93F5   8  16   LDY #$0006        ; Use Y=6 down through 1.
07:93F8   8  16   JSL $00DAE5       ; Scan the 15 enemy slots in $40-byte steps. Return X16 and Z set for a free slot.
07:93FC   8  16   BNE $07:9424      ; First miss ends this loop without rollback or retry.
07:93FE   8  16   INC $0000,X
07:9401   8  16   LDA #$0E
07:9403   8  16   STA $000A,X       ; Reuse ID $0E.
07:9406   8  16   TYA
07:9407   8  16   ASL A
07:9408   8  16   STA $000B,X       ; Subtype is 2*Y, yielding $0C,$0A,$08,$06,$04,$02.
07:940B   8  16   LDA $18
07:940D   8  16   STA $0018,X
07:9410   8  16   LDA $11
07:9412   8  16   STA $0011,X       ; Inherit owner attributes.
07:9415   8  16   REP #$20
07:9417  16  16   TDC
07:9418  16  16   STA $000C,X       ; Store the raw 16-bit owner direct page at child +$0C.
07:941B  16  16   JSL $08E2D4       ; With A16, copy integer X and Y to the child.
07:941F  16  16   SEP #$20
07:9421   8  16   DEY
07:9422   8  16   BNE $07:93F8
07:9424   8  16   SEP #$10          ; Normalize indexes even after failure.
07:9426   8   8   STZ $1F5B
07:9429   8   8   STZ $1F5A         ; Clear both shared gating bytes.
07:942C   8   8   LDA #$02
07:942E   8   8   TSB $00C1
07:9431   8   8   STZ $1A
07:9433   8   8   STZ $1B
07:9435   8   8   STZ $36
07:9437   8   8   STZ $26
07:9439   8   8   LDA #$40
07:943B   8   8   STA $1E           ; Set vertical decrement to 64 subpixels.
07:943D   8   8   STZ $27           ; Start owner HP at zero. The linked target has its own health.
07:943F   8   8   STZ $30
07:9441   8   8   LDA #$01
07:9443   8   8   STA $0E           ; Set draw marker to one.
07:9445   8   8   RTL
```

### 07:9446

Defeat has priority over every fight action.

```asm
; Source    M   X   Instruction       Interpretation
07:9446   8   8   LDA $1F5A
07:9449   8   8   BEQ $07:9457      ; Zero continues into action dispatch.
07:944B   8   8   LDA #$0C
07:944D   8   8   STA $01           ; Nonzero switches to mode $0C.
07:944F   8   8   STZ $02
07:9451   8   8   STZ $03
07:9453   8   8   STA $1F4F         ; Publish $0C after clearing action and step.
07:9456   8   8   RTL
```

### 07:9457

Fight action dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:9457   8   8   LDX $02
07:9459   8   8   JSR ($9460,X)     ; Use action as a byte offset into twelve words.
07:945C   8   8   JML $00E26D       ; Publish owner tracking after action handling.
```

### 07:A2D3

Shared action setter.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02           ; Install the requested action.
07:A2D5   8   8   STZ $03           ; Clear its nested phase.
07:A2D7   8   8   RTS
```

### 07:A2D8

Follow the owner by integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D8   8   8   PHP
07:A2D9   8   8   REP #$30
07:A2DB  16  16   LDX $0C           ; Read the full owner direct page through X16.
07:A2DD  16  16   LDA $0005,X
07:A2E0  16  16   SEC
07:A2E1  16  16   SBC $0022,X       ; Owner X minus its scheduler snapshot.
07:A2E4  16  16   CLC
07:A2E5  16  16   ADC $05
07:A2E7  16  16   STA $05           ; Add this delta to child integer X without copying owner fractions.
07:A2E9  16  16   LDA $0008,X
07:A2EC  16  16   SEC               ; Analogous Y delta.
07:A2ED  16  16   SBC $0024,X
07:A2F0  16  16   CLC
07:A2F1  16  16   ADC $08
07:A2F3  16  16   STA $08           ; Apply to child integer Y.
07:A2F5  16  16   PLP               ; Restore entry mode.
```

### 07:A2F6

Follower return.

```asm
; Source    M   X   Instruction       Interpretation
07:A2F6   8   8   RTS               ; Byte modes at the reviewed callers.
```

### 08:E2D4

Owner-to-child integer copy.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; A16 stores two X bytes.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Likewise for Y. Fractions are untouched.
08:E2DE  16  16   RTL
```

### 07:94E5

Action 2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:94E5   8   8   LDX $03
07:94E7   8   8   JMP ($94EA,X)     ; Three phases indexed by step.
```

### 07:94F0

Arm descent.

```asm
; Source    M   X   Instruction       Interpretation
07:94F0   8   8   LDA #$02
07:94F2   8   8   STA $03
07:94F4   8   8   STZ $1F53         ; Clear completion bits.
07:94F7   8   8   LDA #$80
07:94F9   8   8   TRB $1F5B         ; Clear bit 7 to let A and B follow.
07:94FC   8   8   REP #$20
07:94FE  16   8   STZ $1C           ; Zero upward speed. Horizontal speed survives.
07:9500  16   8   SEP #$20
```

### 07:9502

Shared idle return.

```asm
; Source    M   X   Instruction       Interpretation
07:9502   8   8   RTS               ; Action zero points here. Also reached by descent setup.
```

### 07:9503

Integrate descent and process landing.

```asm
; Source    M   X   Instruction       Interpretation
07:9503   8   8   JSL $00D919       ; Subtract acceleration bytes and integrate both axes.
07:9507   8   8   JSR $A2F7         ; Apply encounter boundaries.
07:950A   8   8   LDA #$F8
07:950C   8   8   CMP $1D
07:950E   8   8   BMI $07:9512
07:9510   8   8   STA $1D           ; Clamp high byte at $F8 on the ordinary negative-speed path.
07:9512   8   8   JSR $A2F7         ; Test the bounds again before checking contact.
07:9515   8   8   LDA $2B
07:9517   8   8   BIT #$04
07:9519   8   8   BEQ $07:9550      ; Require floor bit 2.
07:951B   8   8   LDA #$04
07:951D   8   8   STA $03
07:951F   8   8   LDA #$25
07:9521   8   8   JSL $00851E       ; Landing command.
07:9525   8   8   LDA #$48
07:9527   8   8   JSL $08DFA9       ; Request feedback for 72.
07:952B   8   8   LDA #$82
07:952D   8   8   STA $1F57
07:9530   8   8   STA $1F56         ; Post $82 to A and B.
07:9533   8   8   REP #$30
07:9535  16  16   PEA $0608
07:9538  16  16   PLB               ; PEA $0608 and PLB select DBR $08, leaving $06 for restoration.
07:9539  16  16   LDA $85DD
07:953C  16  16   STA $34           ; Store the $85DF base from $08:85DD.
07:953E  16  16   LDA ($34)
07:9540  16  16   CLC
07:9541  16  16   ADC #$001B
07:9544  16  16   CLC
07:9545  16  16   ADC $85DD
07:9548  16  16   STA $34           ; Cursor = base + word[base] + 27.
07:954A  16  16   PLB
07:954B  16  16   SEP #$30
07:954D   8   8   JSR $A33E         ; Read initial motion record.
07:9550   8   8   RTS
```

### 07:9551

Wait for both part acknowledgements.

```asm
; Source    M   X   Instruction       Interpretation
07:9551   8   8   LDA #$83
07:9553   8   8   TSB $1F5B         ; Set bit 7 and both low gate bits.
07:9556   8   8   LDA $1F53
07:9559   8   8   AND #$0C
07:955B   8   8   CMP #$0C
07:955D   8   8   BNE $07:956F      ; Mask all other bits before requiring bits 2 and 3.
07:955F   8   8   LDA $1F5C
07:9562   8   8   BNE $07:956C      ; Nonzero selects the ordinary post-landing path.
07:9564   8   8   INC $1F5C         ; First landing increments this byte to one if it began at zero.
07:9567   8   8   LDA #$16
07:9569   8   8   JMP $A2D3         ; Select action $16 and reset phase.
```

### 07:956C

Post-landing motion.

```asm
; Source    M   X   Instruction       Interpretation
07:956C   8   8   JSR $A378         ; Choose a new action.
07:956F   8   8   JSL $00DA02       ; Apply signed vertical velocity alone.
07:9573   8   8   DEC $33
07:9575   8   8   BNE $07:957A
07:9577   8   8   JSR $A33E         ; Refresh motion only on countdown expiry.
07:957A   8   8   RTS
```

### 07:9478

Action $16 waits for a small child.

```asm
; Source    M   X   Instruction       Interpretation
07:9478   8   8   LDX $03
07:947A   8   8   BNE $07:9492
07:947C   8   8   LDA $1F5C         ; External handshake must equal 2.
07:947F   8   8   CMP #$02
07:9481   8   8   BNE $07:9491      ; No timeout here.
07:9483   8   8   INC $03
07:9485   8   8   LDA #$02
07:9487   8   8   STA $33           ; Arm a two-visit cadence.
07:9489   8   8   REP #$20
07:948B  16   8   TDC
07:948C  16   8   STA $1F1F         ; Publish the owner direct page at $1F1F.
07:948F  16   8   SEP #$20
07:9491   8   8   RTS
```

### 07:9492

Opening meter timing.

```asm
; Source    M   X   Instruction       Interpretation
07:9492   8   8   DEC $33
07:9494   8   8   BNE $07:94C2      ; Every second visit only.
07:9496   8   8   LDA #$02
07:9498   8   8   STA $33
07:949A   8   8   LDA $27
07:949C   8   8   AND #$7F          ; Ignore bit 7.
07:949E   8   8   CMP #$20
07:94A0   8   8   BNE $07:94B7      ; Exit only after low seven bits already equal 32.
07:94A2   8   8   JSL $08DD02       ; Restore player context.
07:94A6   8   8   LDA $001F39
07:94AA   8   8   BEQ $07:94B2
07:94AC   8   8   LDA #$1B
07:94AE   8   8   JSL $008457       ; Optional shared command.
07:94B2   8   8   LDA #$04
07:94B4   8   8   JMP $A2D3         ; Enter action 4. From zero this takes 33 checks after arming.
```

### 07:94B7

Meter increment.

```asm
; Source    M   X   Instruction       Interpretation
07:94B7   8   8   INC A
07:94B8   8   8   ORA #$80
07:94BA   8   8   STA $27           ; Store incremented value with bit 7 set.
07:94BC   8   8   LDA #$15
07:94BE   8   8   JSL $00851E       ; Issue increment command.
07:94C2   8   8   RTS
```

### 07:9635

Action 4, translate with six requests.

```asm
; Source    M   X   Instruction       Interpretation
07:9635   8   8   LDX $03
07:9637   8   8   BNE $07:9682
07:9639   8   8   INC $03
07:963B   8   8   LDA #$80
07:963D   8   8   TRB $1F5B
07:9640   8   8   STZ $1F53         ; Clear acknowledgements.
07:9643   8   8   LDA #$84
07:9645   8   8   STA $1F56
07:9648   8   8   STA $1F57
07:964B   8   8   STA $1F54
07:964E   8   8   STA $1F55
07:9651   8   8   STA $1F58
07:9654   8   8   STA $1F59         ; All six command bytes now contain $84.
07:9657   8   8   REP #$30
07:9659  16  16   PEA $0608
07:965C  16  16   PLB
07:965D  16  16   LDA $85DD
07:9660  16  16   CLC
07:9661  16  16   ADC #$0006
07:9664  16  16   STA $34
07:9666  16  16   LDA ($34)
07:9668  16  16   CLC
07:9669  16  16   ADC #$0003
07:966C  16  16   CLC
07:966D  16  16   ADC $85DD
07:9670  16  16   STA $34           ; Use relative word at base+6, with motion starting three bytes into that script.
07:9672  16  16   PLB
07:9673  16  16   SEP #$30
07:9675   8   8   STZ $04           ; Clear horizontal fraction.
07:9677   8   8   JSR $A33E         ; Load duration and velocities.
07:967A   8   8   JSR $A36B         ; Negate horizontal speed.
07:967D   8   8   JSL $00D9E3       ; Move X immediately.
07:9681   8   8   RTS
```

### 07:9682

Only completion from A and B is required.

```asm
; Source    M   X   Instruction       Interpretation
07:9682   8   8   LDA $1F53
07:9685   8   8   AND #$0C
07:9687   8   8   CMP #$0C
07:9689   8   8   BNE $07:9694      ; Continue until mask $0C is present.
07:968B   8   8   LDA #$0A
07:968D   8   8   STA $36           ; Save action $0A as continuation.
07:968F   8   8   LDA #$06
07:9691   8   8   JMP $A2D3         ; Enter action 6.
```

### 07:9694

Translation continuation.

```asm
; Source    M   X   Instruction       Interpretation
07:9694   8   8   JSL $00D9E3       ; Advance X.
07:9698   8   8   JSR $A2F7         ; Constrain to arena.
07:969B   8   8   DEC $33
07:969D   8   8   BNE $07:96A5
07:969F   8   8   JSR $A33E         ; Read next motion record.
07:96A2   8   8   JSR $A36B         ; Reverse the horizontal word again.
07:96A5   8   8   RTS
```

### 07:97C3

Action 6 phases.

```asm
; Source    M   X   Instruction       Interpretation
07:97C3   8   8   LDX $03
07:97C5   8   8   JMP ($97C8,X)     ; Select issue, wait, then continuation.
```

### 07:97CE

Pair request.

```asm
; Source    M   X   Instruction       Interpretation
07:97CE   8   8   LDA #$02
07:97D0   8   8   STA $03
07:97D2   8   8   LDA #$80
07:97D4   8   8   TRB $1F5B
07:97D7   8   8   STZ $1F53
07:97DA   8   8   LDA #$86
07:97DC   8   8   STA $1F56
07:97DF   8   8   STA $1F57         ; Post $86 to A and B.
07:97E2   8   8   LDA #$25
07:97E4   8   8   JSL $00851E       ; Issue paired action command.
07:97E8   8   8   LDA #$3C
07:97EA   8   8   JSL $08DFA9       ; Request feedback.
07:97EE   8   8   REP #$30
07:97F0  16  16   PEA $0608
07:97F3  16  16   PLB
07:97F4  16  16   LDA $85DD
07:97F7  16  16   CLC
07:97F8  16  16   ADC #$0008
07:97FB  16  16   STA $34
07:97FD  16  16   LDA ($34)
07:97FF  16  16   CLC
07:9800  16  16   ADC #$001B
07:9803  16  16   CLC
07:9804  16  16   ADC $85DD
07:9807  16  16   STA $34           ; Cursor uses base+8 relative word and additional 27.
07:9809  16  16   PLB
07:980A  16  16   SEP #$30
07:980C   8   8   JSR $A33E         ; Load first record.
07:980F   8   8   RTS
```

### 07:9810

Wait on the first pair.

```asm
; Source    M   X   Instruction       Interpretation
07:9810   8   8   LDA #$80
07:9812   8   8   TSB $1F5B         ; Temporarily stop their owner-delta copying.
07:9815   8   8   LDA $1F53
07:9818   8   8   AND #$0C
07:981A   8   8   CMP #$0C
07:981C   8   8   BNE $07:9822
07:981E   8   8   LDA #$04
07:9820   8   8   STA $03           ; Switch step when both report.
07:9822   8   8   JSL $00DA02       ; Move vertically even on that dispatch.
07:9826   8   8   DEC $33
07:9828   8   8   BNE $07:982D
07:982A   8   8   JSR $A33E         ; Advance motion record on zero.
07:982D   8   8   RTS
```

### 07:982E

Low-bit gate.

```asm
; Source    M   X   Instruction       Interpretation
07:982E   8   8   LDA $1F5B
07:9831   8   8   AND #$3F
07:9833   8   8   BNE $07:983E      ; Stay here while any low six bits in $1F5B are set.
07:9835   8   8   LDA $36
07:9837   8   8   BNE $07:983B      ; Nonzero continuation wins.
07:9839   8   8   LDA #$0C
07:983B   8   8   JMP $A2D3         ; Otherwise default to action $0C.
```

### 07:983E

Wait exit.

```asm
; Source    M   X   Instruction       Interpretation
07:983E   8   8   RTS               ; No decrement or timeout.
```

### 07:9748

Action $0A, reverse translation.

```asm
; Source    M   X   Instruction       Interpretation
07:9748   8   8   LDX $03
07:974A   8   8   BNE $07:978F
07:974C   8   8   INC $03
07:974E   8   8   LDA #$80
07:9750   8   8   TRB $1F5B
07:9753   8   8   STZ $1F53
07:9756   8   8   LDA #$8A
07:9758   8   8   STA $1F56
07:975B   8   8   STA $1F57
07:975E   8   8   STA $1F54
07:9761   8   8   STA $1F55         ; Post $8A to four roles.
07:9764   8   8   REP #$30
07:9766  16  16   PEA $0608
07:9769  16  16   PLB
07:976A  16  16   LDA $85DD
07:976D  16  16   CLC
07:976E  16  16   ADC #$0006
07:9771  16  16   STA $34
07:9773  16  16   LDA ($34)
07:9775  16  16   CLC
07:9776  16  16   ADC #$0003
07:9779  16  16   CLC
07:977A  16  16   ADC $85DD
07:977D  16  16   STA $34           ; Use the same +6 and +3 motion lookup as action 4.
07:977F  16  16   PLB
07:9780  16  16   SEP #$30
07:9782   8   8   STZ $04
07:9784   8   8   JSR $A33E         ; Load motion.
07:9787   8   8   JSR $A36B         ; Negate horizontal word.
07:978A   8   8   JSL $00D9E3       ; Move immediately.
07:978E   8   8   RTS
```

### 07:978F

Complete translation using player side.

```asm
; Source    M   X   Instruction       Interpretation
07:978F   8   8   LDA $1F53
07:9792   8   8   AND #$0C
07:9794   8   8   CMP #$0C
07:9796   8   8   BNE $07:97B1      ; Only bits 2 and 3 matter.
07:9798   8   8   LDA #$06
07:979A   8   8   JSR $A2D3         ; Enter action 6.
07:979D   8   8   REP #$20
07:979F  16   8   LDA $09DD
07:97A2  16   8   CMP $05
07:97A4  16   8   SEP #$20
07:97A6   8   8   BCC $07:97AC      ; Player left sets continuation $10.
07:97A8   8   8   LDX #$00          ; Otherwise continuation zero means default $0C.
07:97AA   8   8   BRA $07:97AE
```

### 07:97AC

Action $0A tail.

```asm
; Source    M   X   Instruction       Interpretation
07:97AC   8   8   LDX #$10
07:97AE   8   8   TXA
07:97AF   8   8   STA $36           ; Remember continuation.
07:97B1   8   8   JSL $00D9E3       ; Apply horizontal movement.
07:97B5   8   8   JSR $A2F7         ; Test arena limits.
07:97B8   8   8   DEC $33
07:97BA   8   8   BNE $07:97C2
07:97BC   8   8   JSR $A33E         ; Refresh on zero.
07:97BF   8   8   JSR $A36B         ; Reverse refreshed speed.
07:97C2   8   8   RTS
```

### 07:983F

Action 8, four recipients.

```asm
; Source    M   X   Instruction       Interpretation
07:983F   8   8   LDX $03
07:9841   8   8   BNE $07:987D
07:9843   8   8   INC $03
07:9845   8   8   STZ $1F53
07:9848   8   8   LDA #$80
07:984A   8   8   TRB $1F5B
07:984D   8   8   LDA #$88
07:984F   8   8   STA $1F56
07:9852   8   8   STA $1F57
07:9855   8   8   STA $1F54
07:9858   8   8   STA $1F55         ; Post $88 to A, B, C and D.
07:985B   8   8   REP #$30
07:985D  16  16   PEA $0608
07:9860  16  16   PLB
07:9861  16  16   LDA $85DD
07:9864  16  16   CLC
07:9865  16  16   ADC #$0012
07:9868  16  16   STA $34
07:986A  16  16   LDA ($34)
07:986C  16  16   CLC
07:986D  16  16   ADC #$001B
07:9870  16  16   CLC
07:9871  16  16   ADC $85DD
07:9874  16  16   STA $34           ; Use relative word at base+$12 and add 27.
07:9876  16  16   PLB
07:9877  16  16   SEP #$30
07:9879   8   8   JSR $A33E         ; Load first record.
07:987C   8   8   RTS
```

### 07:987D

Wait for A and B.

```asm
; Source    M   X   Instruction       Interpretation
07:987D   8   8   LDA #$80
07:987F   8   8   TSB $1F5B
07:9882   8   8   LDA $1F53
07:9885   8   8   AND #$0C
07:9887   8   8   CMP #$0C
07:9889   8   8   BNE $07:9890      ; Test mask $0C.
07:988B   8   8   LDA #$0E
07:988D   8   8   JSR $A2D3         ; Select action $0E after both.
07:9890   8   8   JSL $00DA02       ; Advance vertical position on either path.
07:9894   8   8   DEC $33
07:9896   8   8   BNE $07:989B
07:9898   8   8   JSR $A33E         ; Read another record at expiry.
07:989B   8   8   RTS
```

### 07:957B

Action $0E leap.

```asm
; Source    M   X   Instruction       Interpretation
07:957B   8   8   LDX $03
07:957D   8   8   JMP ($9580,X)     ; Three-step dispatch.
```

### 07:9586

Prepare leap.

```asm
; Source    M   X   Instruction       Interpretation
07:9586   8   8   LDA #$02
07:9588   8   8   STA $03
07:958A   8   8   STZ $1F53
07:958D   8   8   LDA #$8E
07:958F   8   8   STA $1F56
07:9592   8   8   STA $1F57
07:9595   8   8   STA $1F54
07:9598   8   8   STA $1F55         ; Post $8E to A through D.
07:959B   8   8   LDA #$80
07:959D   8   8   TRB $1F5B
07:95A0   8   8   REP #$30
07:95A2  16  16   PEA $0608
07:95A5  16  16   PLB
07:95A6  16  16   LDA $85DD
07:95A9  16  16   CLC
07:95AA  16  16   ADC #$0016
07:95AD  16  16   STA $34
07:95AF  16  16   LDA ($34)
07:95B1  16  16   CLC
07:95B2  16  16   ADC #$001B
07:95B5  16  16   CLC
07:95B6  16  16   ADC $85DD
07:95B9  16  16   STA $34           ; Use relative word at base+$16 and add 27.
07:95BB  16  16   PLB
07:95BC  16  16   SEP #$30
07:95BE   8   8   JSR $A33E         ; Load first motion.
07:95C1   8   8   RTS
```

### 07:95C2

Leap launch and byte-swapped velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:95C2   8   8   LDA #$80
07:95C4   8   8   TSB $1F5B
07:95C7   8   8   LDA $1F53
07:95CA   8   8   AND #$0C
07:95CC   8   8   CMP #$0C
07:95CE   8   8   BNE $07:9613      ; Wait for A and B.
07:95D0   8   8   LDA #$04
07:95D2   8   8   STA $03
07:95D4   8   8   JSL $00DA02       ; Apply one more vertical move.
07:95D8   8   8   REP #$20
07:95DA  16   8   LDA #$8000
07:95DD  16   8   STA $0000
07:95E0  16   8   LDA $09DD
07:95E3  16   8   SEC
07:95E4  16   8   SBC $05           ; Signed player X minus owner X.
07:95E6  16   8   BMI $07:95EB
07:95E8  16   8   STZ $0000         ; Nonnegative clears the sign-fill mask.
07:95EB  16   8   LSR A
07:95EC  16   8   ORA $0000
07:95EF  16   8   LSR A
07:95F0  16   8   ORA $0000
07:95F3  16   8   LSR A
07:95F4  16   8   ORA $0000
07:95F7  16   8   LSR A
07:95F8  16   8   ORA $0000
07:95FB  16   8   LSR A
07:95FC  16   8   ORA $0000
07:95FF  16   8   LSR A
07:9600  16   8   ORA $0000         ; Six sign-preserving right shifts in total.
07:9603  16   8   BNE $07:9608
07:9605  16   8   LDA #$8000        ; A zero quotient is replaced by $8000 before XBA.
07:9608  16   8   XBA
07:9609  16   8   STA $1A           ; Swap bytes, giving $0080 for that zero case and $FFFF for a delta of -1.
07:960B  16   8   LDA #$0A00
07:960E  16   8   STA $1C           ; Set upward speed to 10 pixels per update.
07:9610  16   8   SEP #$20
07:9612   8   8   RTS
```

### 07:9613

Continue vertical motion before launch.

```asm
; Source    M   X   Instruction       Interpretation
07:9613   8   8   JSL $00DA02       ; Move Y.
07:9617   8   8   DEC $33
07:9619   8   8   BNE $07:961E
07:961B   8   8   JSR $A33E         ; Refresh on zero.
07:961E   8   8   RTS
```

### 07:961F

Leap movement.

```asm
; Source    M   X   Instruction       Interpretation
07:961F   8   8   LDA #$80
07:9621   8   8   TRB $1F5B
07:9624   8   8   JSL $00D919       ; Integrate with acceleration.
07:9628   8   8   JSR $A2F7         ; Constrain to arena.
07:962B   8   8   LDA $1D
07:962D   8   8   BPL $07:9634      ; Keep moving while signed upward velocity remains nonnegative.
07:962F   8   8   LDA #$02
07:9631   8   8   JMP $A2D3         ; Enter descent on first negative value.
```

### 07:9634

Leap return.

```asm
; Source    M   X   Instruction       Interpretation
07:9634   8   8   RTS               ; Do not change step.
```

### 07:970B

Action $10.

```asm
; Source    M   X   Instruction       Interpretation
07:970B   8   8   LDX $03
07:970D   8   8   BNE $07:971D
07:970F   8   8   INC $03
07:9711   8   8   STZ $1F53
07:9714   8   8   LDA #$90
07:9716   8   8   STA $1F55
07:9719   8   8   STA $1F54         ; Issue $90 only to C and D.
07:971C   8   8   RTS
```

### 07:971D

Completion of action $10.

```asm
; Source    M   X   Instruction       Interpretation
07:971D   8   8   LDA $1F53
07:9720   8   8   AND #$03
07:9722   8   8   CMP #$03
07:9724   8   8   BNE $07:972B      ; Require low bits 0 and 1.
07:9726   8   8   LDA #$0C
07:9728   8   8   JMP $A2D3         ; Enter action $0C.
```

### 07:972B

Wait for both.

```asm
; Source    M   X   Instruction       Interpretation
07:972B   8   8   RTS               ; No timer.
```

### 07:96A6

Action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:96A6   8   8   LDX $03
07:96A8   8   8   BNE $07:96EE
07:96AA   8   8   INC $03
07:96AC   8   8   STZ $1F53
07:96AF   8   8   LDA #$80
07:96B1   8   8   TRB $1F5B
07:96B4   8   8   LDA #$8C
07:96B6   8   8   STA $1F56
07:96B9   8   8   STA $1F57
07:96BC   8   8   STA $1F54
07:96BF   8   8   STA $1F55
07:96C2   8   8   STA $1F58
07:96C5   8   8   STA $1F59         ; Send $8C to all six roles.
07:96C8   8   8   REP #$30
07:96CA  16  16   PEA $0608
07:96CD  16  16   PLB
07:96CE  16  16   LDA $85DD
07:96D1  16  16   CLC
07:96D2  16  16   ADC #$0030
07:96D5  16  16   STA $34
07:96D7  16  16   LDA ($34)
07:96D9  16  16   CLC
07:96DA  16  16   ADC #$001B
07:96DD  16  16   CLC
07:96DE  16  16   ADC $85DD
07:96E1  16  16   STA $34           ; Use relative word at base+$30 and add 27.
07:96E3  16  16   PLB
07:96E4  16  16   SEP #$30
07:96E6   8   8   JSR $A33E         ; Load first record.
07:96E9   8   8   JSL $00D9E3       ; Advance X without reversing the horizontal word.
07:96ED   8   8   RTS
```

### 07:96EE

Wait for C, D and the target.

```asm
; Source    M   X   Instruction       Interpretation
07:96EE   8   8   LDA #$80
07:96F0   8   8   TSB $1F5B
07:96F3   8   8   LDA $1F53
07:96F6   8   8   AND #$13
07:96F8   8   8   CMP #$13
07:96FA   8   8   BNE $07:96FF      ; Require mask $13. The other three contributions are optional.
07:96FC   8   8   JMP $A378         ; Choose again.
```

### 07:96FF

Action $0C motion.

```asm
; Source    M   X   Instruction       Interpretation
07:96FF   8   8   JSL $00D9E3       ; Move on X.
07:9703   8   8   DEC $33
07:9705   8   8   BNE $07:970A
07:9707   8   8   JSR $A33E         ; Refresh on zero.
07:970A   8   8   RTS
```

### 07:972C

Action $12.

```asm
; Source    M   X   Instruction       Interpretation
07:972C   8   8   LDX $03
07:972E   8   8   BNE $07:973B
07:9730   8   8   INC $03
07:9732   8   8   STZ $1F53
07:9735   8   8   LDA #$92
07:9737   8   8   STA $1F54         ; Post $92 only to C.
07:973A   8   8   RTS
```

### 07:973B

Action $12 completion.

```asm
; Source    M   X   Instruction       Interpretation
07:973B   8   8   LDA $1F53
07:973E   8   8   AND #$01
07:9740   8   8   CMP #$01
07:9742   8   8   BNE $07:9747      ; Check bit zero only.
07:9744   8   8   JMP $A378         ; Choose again.
```

### 07:9747

Wait for C.

```asm
; Source    M   X   Instruction       Interpretation
07:9747   8   8   RTS               ; Return without choosing.
```

### 07:94C3

Action $14.

```asm
; Source    M   X   Instruction       Interpretation
07:94C3   8   8   LDX $03
07:94C5   8   8   BNE $07:94D2
07:94C7   8   8   INC $03
07:94C9   8   8   STZ $1F53
07:94CC   8   8   LDA #$94
07:94CE   8   8   STA $1F58         ; Request $94 only on the damageable role.
07:94D1   8   8   RTS
```

### 07:94D2

Action $14 completion.

```asm
; Source    M   X   Instruction       Interpretation
07:94D2   8   8   LDA $1F53
07:94D5   8   8   AND #$10
07:94D7   8   8   BEQ $07:94E4      ; Wait for bit 4.
07:94D9   8   8   JSR $A378         ; Choose another action and inspect the returned byte.
07:94DC   8   8   CMP #$14          ; Only if A equals $14 overwrite action with $12. Odd RNG returns A=1 regardless of the initial choice.
07:94DE   8   8   BNE $07:94E4
07:94E0   8   8   LDA #$12
07:94E2   8   8   STA $02
07:94E4   8   8   RTS
```

### 07:A378

Action chooser with contact branch.

```asm
; Source    M   X   Instruction       Interpretation
07:A378   8   8   LDA #$C2
07:A37A   8   8   STA $20
07:A37C   8   8   LDA #$C2
07:A37E   8   8   STA $21           ; Set geometry to $06:C2C2.
07:A380   8   8   JSL $08D752       ; Shared player interaction service returns with byte indexes.
07:A384   8   8   BEQ $07:A399      ; Zero follows the position branch.
07:A386   8   8   REP #$20
07:A388  16   8   LDA $09DD
07:A38B  16   8   SEC
07:A38C  16   8   SBC $05
07:A38E  16   8   CMP #$0080
07:A391  16   8   SEP #$20
07:A393   8   8   BCC $07:A399      ; Use unsigned player-minus-owner delta. Left-side wrap is significant.
07:A395   8   8   LDX #$12          ; Delta at least 128 on this path preselects $12.
07:A397   8   8   BRA $07:A3B3
```

### 07:A399

Position choice followed by random override.

```asm
; Source    M   X   Instruction       Interpretation
07:A399   8   8   REP #$20
07:A39B  16   8   LDA $05
07:A39D  16   8   CMP #$1AA0
07:A3A0  16   8   SEP #$20
07:A3A2   8   8   BCC $07:A3B1      ; Owner X below $1AA0 selects 8.
07:A3A4   8   8   LDX #$04
07:A3A6   8   8   REP #$20
07:A3A8  16   8   LDA $09DD
07:A3AB  16   8   CMP $05
07:A3AD  16   8   SEP #$20
07:A3AF   8   8   BCC $07:A3B3      ; Else player strictly left selects 4.
07:A3B1   8   8   LDX #$08          ; Equality or right selects 8.
07:A3B3   8   8   TXA
07:A3B4   8   8   JSR $A2D3         ; Commit and clear step.
07:A3B7   8   8   JSL $08CB42       ; One random draw.
07:A3BB   8   8   AND #$01
07:A3BD   8   8   BNE $07:A3C3      ; Odd leaves that choice intact and A=1.
07:A3BF   8   8   LDA #$14
07:A3C1   8   8   STA $02           ; Even overrides action to $14 and returns A=$14.
07:A3C3   8   8   RTS
```

### 07:A2F7

World bounds and contact bits.

```asm
; Source    M   X   Instruction       Interpretation
07:A2F7   8   8   SEP #$20
07:A2F9   8   8   STZ $2B           ; Clear the contact byte only.
07:A2FB   8   8   REP #$20
07:A2FD  16   8   LDA $05
07:A2FF  16   8   ADC #$0050        ; No CLC before adding 80 here. Incoming carry can change the right threshold by one.
07:A302  16   8   CMP #$1DC0
07:A305  16   8   BCC $07:A311
07:A307  16   8   LDA #$1D70
07:A30A  16   8   STA $05           ; Right clamp X=$1D70.
07:A30C  16   8   LDA #$0001
07:A30F  16   8   TSB $2B           ; Set bit 0 with a word TSB.
07:A311  16   8   LDA $05
07:A313  16   8   CLC
07:A314  16   8   ADC #$FFB0
07:A317  16   8   CMP #$1A40
07:A31A  16   8   BCS $07:A326
07:A31C  16   8   LDA #$1A90
07:A31F  16   8   STA $05           ; X-80 below $1A40 clamps X to $1A90.
07:A321  16   8   LDA #$0002
07:A324  16   8   TSB $2B           ; Set bit 1.
07:A326  16   8   LDA $08
07:A328  16   8   CLC
07:A329  16   8   ADC #$0110
07:A32C  16   8   CMP #$05C0
07:A32F  16   8   BCC $07:A33B
07:A331  16   8   LDA #$04B0
07:A334  16   8   STA $08           ; Y+272 at least $05C0 clamps Y to $04B0.
07:A336  16   8   LDA #$0004
07:A339  16   8   TSB $2B           ; Bit 2 indicates floor contact.
07:A33B  16   8   SEP #$20
07:A33D   8   8   RTS
```

### 07:A33E

Advance the motion cursor.

```asm
; Source    M   X   Instruction       Interpretation
07:A33E   8   8   PHP
07:A33F   8   8   PEA $0608
07:A342   8   8   PLB               ; Use DBR $08 and retain $06 for return.
07:A343   8   8   SEP #$20
07:A345   8   8   REP #$10
07:A347   8  16   LDY #$0000
07:A34A   8  16   LDA ($34),Y       ; Byte at +0 of the current record.
07:A34C   8  16   STA $33           ; Install duration.
07:A34E   8  16   INY
07:A34F   8  16   INY
07:A350   8  16   INY
07:A351   8  16   INY
07:A352   8  16   REP #$20
07:A354  16  16   LDA ($34),Y       ; Signed velocity word at +4.
07:A356  16  16   STA $1A
07:A358  16  16   INY
07:A359  16  16   INY
07:A35A  16  16   LDA ($34),Y       ; Signed upward word at +6.
07:A35C  16  16   STA $1C
07:A35E  16  16   TYA
07:A35F  16  16   CLC
07:A360  16  16   ADC #$001D        ; Y is 6, so 6+$1D is a $23-byte stride.
07:A363  16  16   CLC
07:A364  16  16   ADC $34
07:A366  16  16   STA $34           ; Advance cursor in the same bank.
07:A368  16  16   PLB               ; Restore DBR $06.
07:A369  16  16   PLP               ; Restore caller widths.
```

### 07:A36A

Motion record return.

```asm
; Source    M   X   Instruction       Interpretation
07:A36A   8   8   RTS               ; Byte registers on these calls.
```

### 07:A36B

Mirror horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:A36B   8   8   REP #$20
07:A36D  16   8   LDA $1A
07:A36F  16   8   EOR #$FFFF
07:A372  16   8   INC A
07:A373  16   8   STA $1A           ; Store the 16-bit two's complement of horizontal velocity.
07:A375  16   8   SEP #$20
07:A377   8   8   RTS
```

### 07:989D

Owner defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:989D   8   8   LDX $02
07:989F   8   8   JSR ($98A6,X)     ; Action restarts at zero. The table includes index $10 after the ordinary sequence.
07:98A2   8   8   JML $00E26D       ; Continue the shared tracking service.
```

### 07:98B8

Enter hold.

```asm
; Source    M   X   Instruction       Interpretation
07:98B8   8   8   LDA #$02
07:98BA   8   8   STA $02
07:98BC   8   8   LDA #$3C
07:98BE   8   8   STA $33           ; Set countdown 60.
07:98C0   8   8   LDA #$01
07:98C2   8   8   STA $1F25
07:98C5   8   8   STA $1F26         ; Set both $1F25 and $1F26.
07:98C8   8   8   JSL $08DC64       ; Call player-state helper.
07:98CC   8   8   RTS
```

### 07:98CD

Release and test vertical position.

```asm
; Source    M   X   Instruction       Interpretation
07:98CD   8   8   DEC $33
07:98CF   8   8   BNE $07:9902      ; Only run on expiration.
07:98D1   8   8   STZ $1F25
07:98D4   8   8   STZ $1F26         ; Clear both pass switches.
07:98D7   8   8   JSL $08DC9C       ; Call first recovery helper.
07:98DB   8   8   JSL $08DCDD       ; Call second recovery helper.
07:98DF   8   8   LDX #$06
07:98E1   8   8   REP #$20
07:98E3  16   8   LDA $08
07:98E5  16   8   CLC
07:98E6  16   8   ADC #$0110
07:98E9  16   8   CMP #$05C0
07:98EC  16   8   SEP #$20
07:98EE   8   8   BCS $07:98F2      ; Skip optional drop if Y+272 already reaches $05C0.
07:98F0   8   8   LDX #$04
07:98F2   8   8   STX $02
07:98F4   8   8   LDA #$14
07:98F6   8   8   STA $33
07:98F8   8   8   STA $34           ; Initialize both pulse counters to 20.
07:98FA   8   8   STZ $1A
07:98FC   8   8   STZ $1B
07:98FE   8   8   STZ $1C
07:9900   8   8   STZ $1D           ; Begin stationary.
07:9902   8   8   RTS
```

### 07:9903

Drop to encounter boundary if necessary.

```asm
; Source    M   X   Instruction       Interpretation
07:9903   8   8   JSL $00D919       ; Accelerate then integrate.
07:9907   8   8   LDA #$FB
07:9909   8   8   CMP $1D
07:990B   8   8   BMI $07:990F
07:990D   8   8   STA $1D           ; Limit falling speed high byte to $FB.
07:990F   8   8   JSR $A2F7         ; Check all bounds.
07:9912   8   8   LDA $2B
07:9914   8   8   BEQ $07:9926      ; Any nonzero contact byte suffices here.
07:9916   8   8   LDA #$25
07:9918   8   8   JSL $00851E       ; Issue impact command.
07:991C   8   8   LDA #$3C
07:991E   8   8   JSL $08DFA9       ; Request feedback.
07:9922   8   8   LDA #$06
07:9924   8   8   STA $02           ; Advance to timed pulses.
07:9926   8   8   RTS
```

### 07:9927

Twenty accelerating pulses.

```asm
; Source    M   X   Instruction       Interpretation
07:9927   8   8   LDA #$80
07:9929   8   8   TRB $1F5A         ; Clear pulse bit 7 at the start of each visit.
07:992C   8   8   JSL $00B1A8       ; Shared transition service.
07:9930   8   8   DEC $33
07:9932   8   8   BNE $07:9952
07:9934   8   8   LDA $34
07:9936   8   8   STA $33           ; Reload the current spacing before decrement. The waits are 20,20,19 through 2.
07:9938   8   8   LDA #$80
07:993A   8   8   TSB $1F5A         ; Raise the pulse bit.
07:993D   8   8   LDA #$75
07:993F   8   8   JSL $00851E       ; Issue shared command.
07:9943   8   8   JSR $A3C4         ; Invoke local feedback helper.
07:9946   8   8   DEC $34           ; Reduce spacing after pulse. The twentieth pulse occurs on visit 229.
07:9948   8   8   BNE $07:9952
07:994A   8   8   LDA #$10
07:994C   8   8   STA $02           ; Select $10, outside the linear action order.
07:994E   8   8   LDA #$3C
07:9950   8   8   STA $33           ; Next phase lasts 60 visits.
07:9952   8   8   RTS
```

### 07:9953

Parity-gated phase and bounded center.

```asm
; Source    M   X   Instruction       Interpretation
07:9953   8   8   LDA #$80
07:9955   8   8   TRB $1F5A         ; Clear pulse on entry.
07:9958   8   8   JSL $00B1A8       ; Shared transition service.
07:995C   8   8   LDA $09CC
07:995F   8   8   LSR A
07:9960   8   8   BCC $07:9970      ; Even logic counts skip pulse.
07:9962   8   8   LDA #$80
07:9964   8   8   TSB $1F5A
07:9967   8   8   LDA #$75
07:9969   8   8   JSL $00851E       ; Odd-count request.
07:996D   8   8   JSR $A3C4         ; Local feedback helper.
07:9970   8   8   DEC $33           ; Both parities spend a tick.
07:9972   8   8   BNE $07:99B6
07:9974   8   8   LDA #$08
07:9976   8   8   STA $02           ; Select expansion.
07:9978   8   8   LDA #$80
07:997A   8   8   STA $00C8
07:997D   8   8   LDA #$10
07:997F   8   8   STA $00C9
07:9982   8   8   LDA #$37
07:9984   8   8   STA $00CA
07:9987   8   8   STZ $00CB
07:998A   8   8   STZ $00CC
07:998D   8   8   STZ $00CD
07:9990   8   8   REP #$30
07:9992  16  16   LDA $05
07:9994  16  16   SEC
07:9995  16  16   SBC $1E5D         ; Owner integer X minus camera X.
07:9998  16  16   BPL $07:999D
07:999A  16  16   LDA #$0000
07:999D  16  16   CMP #$00FF
07:99A0  16  16   BCC $07:99A5
07:99A2  16  16   LDA #$00FF
07:99A5  16  16   STA $3B           ; Clamp relative X to 0..255.
07:99A7  16  16   STZ $37           ; Initial radius zero.
07:99A9  16  16   LDA #$0001
07:99AC  16  16   STA $39           ; Initial growth 1.
07:99AE  16  16   SEP #$30
07:99B0   8   8   LDA #$29
07:99B2   8   8   JSL $00851E       ; Issue transition command.
07:99B6   8   8   RTS
```

### 07:99B7

Expand until both horizontal limits are reached.

```asm
; Source    M   X   Instruction       Interpretation
07:99B7   8   8   REP #$21
07:99B9  16   8   STZ $0000
07:99BC  16   8   LDA $3B
07:99BE  16   8   SEC
07:99BF  16   8   SBC $37
07:99C1  16   8   BPL $07:99C9      ; Left equality at zero does not increment the limit counter. Require negative center-radius.
07:99C3  16   8   INC $0000
07:99C6  16   8   LDA #$0000
07:99C9  16   8   SEP #$20
07:99CB   8   8   STA $2128
07:99CE   8   8   REP #$20
07:99D0  16   8   LDA $3B
07:99D2  16   8   CLC
07:99D3  16   8   ADC $37
07:99D5  16   8   CMP #$00FF
07:99D8  16   8   BCC $07:99E0      ; Right equality at 255 already increments it.
07:99DA  16   8   INC $0000
07:99DD  16   8   LDA #$00FF
07:99E0  16   8   SEP #$20
07:99E2   8   8   STA $2129
07:99E5   8   8   LDA $0000
07:99E8   8   8   CMP #$02
07:99EA   8   8   BNE $07:9A01      ; Transition requires both limits, radius >= max(center+1,255-center).
07:99EC   8   8   LDA #$0A
07:99EE   8   8   STA $02
07:99F0   8   8   STZ $1F53         ; Clear acknowledgements.
07:99F3   8   8   LDA #$02
07:99F5   8   8   TRB $00C1
07:99F8   8   8   LDA #$40
07:99FA   8   8   TSB $1F5A         ; Open the detach gate. The tested zero-busy pass runs one target, four enemy endpoints and sixteen small parts after this store.
07:99FD   8   8   LDA #$78
07:99FF   8   8   STA $33           ; Next wait is 120 visits.
07:9A01   8   8   REP #$20
07:9A03  16   8   LDA $37
07:9A05  16   8   CLC
07:9A06  16   8   ADC $39
07:9A08  16   8   CMP #$FFFF
07:9A0B  16   8   BCC $07:9A10
07:9A0D  16   8   LDA #$FFFF
07:9A10  16   8   STA $37           ; Grow radius after testing it.
07:9A12  16   8   LDA $39
07:9A14  16   8   CLC
07:9A15  16   8   ADC #$0002
07:9A18  16   8   CMP #$0010
07:9A1B  16   8   BCC $07:9A20
07:9A1D  16   8   LDA #$0010
07:9A20  16   8   STA $39           ; Increase speed by two, capped at 16.
07:9A22  16   8   SEP #$20
07:9A24   8   8   LDA $00CB
07:9A27   8   8   CLC
07:9A28   8   8   ADC #$02
07:9A2A   8   8   CMP #$20
07:9A2C   8   8   BCC $07:9A30
07:9A2E   8   8   LDA #$1F
07:9A30   8   8   STA $00CB         ; All three counters rise by two, capped at 31. Update even on transition.
07:9A33   8   8   STA $00CC
07:9A36   8   8   STA $00CD
07:9A39   8   8   RTS
```

### 07:9A3A

Fixed hold.

```asm
; Source    M   X   Instruction       Interpretation
07:9A3A   8   8   DEC $33
07:9A3C   8   8   BNE $07:9A46      ; Stay until 120 decrements have elapsed.
07:9A3E   8   8   LDA #$01
07:9A40   8   8   STA $33
07:9A42   8   8   LDA #$0C
07:9A44   8   8   STA $02           ; Move to reduction.
07:9A46   8   8   RTS
```

### 07:9A47

Reduce the three counters together.

```asm
; Source    M   X   Instruction       Interpretation
07:9A47   8   8   DEC $00CB
07:9A4A   8   8   DEC $00CC
07:9A4D   8   8   DEC $00CD
07:9A50   8   8   BNE $07:9A5A      ; Branch on the last decrement. Depending on the clamped center this takes 26 through 31 visits.
07:9A52   8   8   LDA #$0E
07:9A54   8   8   STA $02
07:9A56   8   8   LDA #$FF
07:9A58   8   8   STA $33           ; Load 255.
07:9A5A   8   8   RTS
```

### 07:9A5B

Final delay.

```asm
; Source    M   X   Instruction       Interpretation
07:9A5B   8   8   DEC $33
07:9A5D   8   8   BNE $07:9A67      ; Wait for the byte to expire.
07:9A5F   8   8   LDA #$01
07:9A61   8   8   STA $1F36         ; Set $1F36 to 1.
07:9A64   8   8   STA $1FD2         ; Also set $1FD2. No owner removal occurs in this handler.
07:9A67   8   8   RTS
```

### 07:9A68

Part A lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:9A68   8   8   LDX $01
07:9A6A   8   8   JMP ($9A6D,X)     ; Index by even mode.
```

### 07:9A73

Part A setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9A73   8   8   LDA #$02
07:9A75   8   8   STA $01           ; Enter mode 2.
07:9A77   8   8   STZ $12
07:9A79   8   8   STZ $16
07:9A7B   8   8   LDA #$00          ; Select group 0.
07:9A7D   8   8   JML $08C7B1       ; Request 4 linked records via the group constructor.
```

### 07:9A81

Part A defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:9A81   8   8   LDA $1F5A
07:9A84   8   8   BEQ $07:9A8C      ; Process commands only while $1F5A is zero.
07:9A86   8   8   LDA #$04
07:9A88   8   8   STA $01           ; Otherwise enter mode 4.
07:9A8A   8   8   BRA $07:9AA0
```

### 07:9A8C

Part A active pass.

```asm
; Source    M   X   Instruction       Interpretation
07:9A8C   8   8   LDA $1F56         ; Read part A command.
07:9A8F   8   8   BPL $07:9A9B      ; Ignore a byte with bit 7 clear.
07:9A91   8   8   AND #$7F
07:9A93   8   8   JSR $A2D3         ; Reset the step and install the low seven bits.
07:9A96   8   8   LDA #$80
07:9A98   8   8   TRB $1F56         ; Consume just the high bit.
07:9A9B   8   8   LDX $02
07:9A9D   8   8   JSR ($9AAE,X)     ; Run the selected action during this same visit.
07:9AA0   8   8   LDA $1F5B
07:9AA3   8   8   BMI $07:9AA8      ; Bit 7 of $1F5B skips owner displacement.
07:9AA5   8   8   JSR $A2D8         ; Add owner displacement to this part.
07:9AA8   8   8   LDA #$04
07:9AAA   8   8   JML $08C8F6       ; Propagate this part displacement to 4 records.
```

### 07:9B84

Part A defeated.

```asm
; Source    M   X   Instruction       Interpretation
07:9B84   8   8   JSR $A2D8         ; Track the owner without checking $1F5B.
07:9B87   8   8   LDA #$04
07:9B89   8   8   JML $08C8F6       ; Propagate displacement to the group.
```

### 07:9AC2

Part A idle.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC2   8   8   RTS               ; No acknowledgement produced.
```

### 07:9AC3

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC3   8   8   LDX $03
07:9AC5   8   8   JMP ($9AC8,X)     ; Select setup or completion test.
```

### 07:9ACC

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9ACC   8   8   LDA #$02
07:9ACE   8   8   STA $03           ; Advance to step 2.
07:9AD0   8   8   LDA #$05
07:9AD2   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9AD6   8   8   LDA #$18
07:9AD8   8   8   JSL $08C705       ; Start the selected part sequence.
07:9ADC   8   8   RTS
```

### 07:9AF4

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9AF4   8   8   LDX $03
07:9AF6   8   8   JMP ($9AF9,X)     ; Select setup or completion test.
```

### 07:9AFD

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9AFD   8   8   LDA #$02
07:9AFF   8   8   STA $03           ; Advance to step 2.
07:9B01   8   8   LDA #$00
07:9B03   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9B07   8   8   LDA #$00
07:9B09   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B0D   8   8   RTS
```

### 07:9B0E

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9B0E   8   8   LDX $03
07:9B10   8   8   JMP ($9B13,X)     ; Select setup or completion test.
```

### 07:9B17

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B17   8   8   LDA #$02
07:9B19   8   8   STA $03           ; Advance to step 2.
07:9B1B   8   8   LDA #$0C
07:9B1D   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B21   8   8   RTS
```

### 07:9B22

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9B22   8   8   LDX $03
07:9B24   8   8   JMP ($9B27,X)     ; Select setup or completion test.
```

### 07:9B2B

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B2B   8   8   LDA #$02
07:9B2D   8   8   STA $03           ; Advance to step 2.
07:9B2F   8   8   LDA #$00
07:9B31   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9B35   8   8   LDA #$02
07:9B37   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B3B   8   8   RTS
```

### 07:9B3C

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9B3C   8   8   LDX $03
07:9B3E   8   8   JMP ($9B41,X)     ; Select setup or completion test.
```

### 07:9B45

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B45   8   8   LDA #$02
07:9B47   8   8   STA $03           ; Advance to step 2.
07:9B49   8   8   LDA #$01
07:9B4B   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9B4F   8   8   LDA #$06
07:9B51   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B55   8   8   RTS
```

### 07:9B56

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9B56   8   8   LDX $03
07:9B58   8   8   JMP ($9B5B,X)     ; Select setup or completion test.
```

### 07:9B5F

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B5F   8   8   LDA #$02
07:9B61   8   8   STA $03           ; Advance to step 2.
07:9B63   8   8   LDA #$04
07:9B65   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B69   8   8   RTS
```

### 07:9B6A

Part A action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9B6A   8   8   LDX $03
07:9B6C   8   8   JMP ($9B6F,X)     ; Select setup or completion test.
```

### 07:9B73

Part A sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B73   8   8   LDA #$02
07:9B75   8   8   STA $03           ; Advance to step 2.
07:9B77   8   8   LDA #$00
07:9B79   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9B7D   8   8   LDA #$0A
07:9B7F   8   8   JSL $08C705       ; Start the selected part sequence.
07:9B83   8   8   RTS
```

### 07:9ADD

Part A acknowledges completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9ADD   8   8   JSL $08C6DB       ; Advance sequence.
07:9AE1   8   8   LDA $13
07:9AE3   8   8   CMP $19
07:9AE5   8   8   BNE $07:9AF3      ; Compare current duration and status. Continue while unequal.
07:9AE7   8   8   STZ $02
07:9AE9   8   8   STZ $03
07:9AEB   8   8   STZ $1F56         ; Clear command byte.
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; Set bit $04 in $1F53.
07:9AF3   8   8   RTS
```

### 07:9B8D

Part B lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:9B8D   8   8   LDX $01
07:9B8F   8   8   JMP ($9B92,X)     ; Index by even mode.
```

### 07:9B98

Part B setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9B98   8   8   LDA #$02
07:9B9A   8   8   STA $01           ; Enter mode 2.
07:9B9C   8   8   LDA #$04
07:9B9E   8   8   STA $12
07:9BA0   8   8   STZ $16
07:9BA2   8   8   LDA #$01          ; Select group 1.
07:9BA4   8   8   JML $08C7B1       ; Request 4 linked records via the group constructor.
```

### 07:9BA8

Part B defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:9BA8   8   8   LDA $1F5A
07:9BAB   8   8   BEQ $07:9BB3      ; Process commands only while $1F5A is zero.
07:9BAD   8   8   LDA #$04
07:9BAF   8   8   STA $01           ; Otherwise enter mode 4.
07:9BB1   8   8   BRA $07:9BC7
```

### 07:9BB3

Part B active pass.

```asm
; Source    M   X   Instruction       Interpretation
07:9BB3   8   8   LDA $1F57         ; Read part B command.
07:9BB6   8   8   BPL $07:9BC2      ; Ignore a byte with bit 7 clear.
07:9BB8   8   8   AND #$7F
07:9BBA   8   8   JSR $A2D3         ; Reset the step and install the low seven bits.
07:9BBD   8   8   LDA #$80
07:9BBF   8   8   TRB $1F57         ; Consume just the high bit.
07:9BC2   8   8   LDX $02
07:9BC4   8   8   JSR ($9BD5,X)     ; Run the selected action during this same visit.
07:9BC7   8   8   LDA $1F5B
07:9BCA   8   8   BMI $07:9BCF      ; Bit 7 of $1F5B skips owner displacement.
07:9BCC   8   8   JSR $A2D8         ; Add owner displacement to this part.
07:9BCF   8   8   LDA #$04
07:9BD1   8   8   JML $08C8F6       ; Propagate this part displacement to 4 records.
```

### 07:9CAC

Part B defeated.

```asm
; Source    M   X   Instruction       Interpretation
07:9CAC   8   8   JSR $A2D8         ; Track the owner without checking $1F5B.
07:9CAF   8   8   LDA #$04
07:9CB1   8   8   JML $08C8F6       ; Propagate displacement to the group.
```

### 07:9BE9

Part B idle.

```asm
; Source    M   X   Instruction       Interpretation
07:9BE9   8   8   RTS               ; No acknowledgement produced.
```

### 07:9BEA

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9BEA   8   8   LDX $03
07:9BEC   8   8   JMP ($9BEF,X)     ; Select setup or completion test.
```

### 07:9BF3

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   LDA #$02
07:9BF5   8   8   STA $03           ; Advance to step 2.
07:9BF7   8   8   LDA #$01
07:9BF9   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9BFD   8   8   LDA #$17
07:9BFF   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C03   8   8   RTS
```

### 07:9C1B

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C1B   8   8   LDX $03
07:9C1D   8   8   JMP ($9C20,X)     ; Select setup or completion test.
```

### 07:9C24

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C24   8   8   LDA #$02
07:9C26   8   8   STA $03           ; Advance to step 2.
07:9C28   8   8   LDA #$01
07:9C2A   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9C2E   8   8   LDA #$01
07:9C30   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C34   8   8   RTS
```

### 07:9C35

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C35   8   8   LDX $03
07:9C37   8   8   JMP ($9C3A,X)     ; Select setup or completion test.
```

### 07:9C3E

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C3E   8   8   LDA #$02
07:9C40   8   8   STA $03           ; Advance to step 2.
07:9C42   8   8   LDA #$0B
07:9C44   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C48   8   8   RTS
```

### 07:9C49

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C49   8   8   LDX $03
07:9C4B   8   8   JMP ($9C4E,X)     ; Select setup or completion test.
```

### 07:9C52

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C52   8   8   LDA #$02
07:9C54   8   8   STA $03           ; Advance to step 2.
07:9C56   8   8   LDA #$01
07:9C58   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9C5C   8   8   LDA #$03
07:9C5E   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C62   8   8   RTS
```

### 07:9C63

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C63   8   8   LDX $03
07:9C65   8   8   JMP ($9C68,X)     ; Select setup or completion test.
```

### 07:9C6C

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C6C   8   8   LDA #$02
07:9C6E   8   8   STA $03           ; Advance to step 2.
07:9C70   8   8   LDA #$00
07:9C72   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9C76   8   8   LDA #$07
07:9C78   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C7C   8   8   RTS
```

### 07:9C7D

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C7D   8   8   LDX $03
07:9C7F   8   8   JMP ($9C82,X)     ; Select setup or completion test.
```

### 07:9C86

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C86   8   8   LDA #$02
07:9C88   8   8   STA $03           ; Advance to step 2.
07:9C8A   8   8   LDA #$05
07:9C8C   8   8   JSL $08C705       ; Start the selected part sequence.
07:9C90   8   8   RTS
```

### 07:9C91

Part B action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9C91   8   8   LDX $03
07:9C93   8   8   JMP ($9C96,X)     ; Select setup or completion test.
```

### 07:9C9A

Part B sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9A   8   8   LDA #$02
07:9C9C   8   8   STA $03           ; Advance to step 2.
07:9C9E   8   8   LDA #$01
07:9CA0   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9CA4   8   8   LDA #$09
07:9CA6   8   8   JSL $08C705       ; Start the selected part sequence.
07:9CAA   8   8   RTS
```

### 07:9C04

Part B acknowledges completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9C04   8   8   JSL $08C6DB       ; Advance sequence.
07:9C08   8   8   LDA $13
07:9C0A   8   8   CMP $19
07:9C0C   8   8   BNE $07:9C1A      ; Compare current duration and status. Continue while unequal.
07:9C0E   8   8   STZ $02
07:9C10   8   8   STZ $03
07:9C12   8   8   STZ $1F57         ; Clear command byte.
07:9C15   8   8   LDA #$08
07:9C17   8   8   TSB $1F53         ; Set bit $08 in $1F53.
07:9C1A   8   8   RTS
```

### 07:9CB5

Part C lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB5   8   8   LDX $01
07:9CB7   8   8   JMP ($9CBA,X)     ; Index by even mode.
```

### 07:9CC0

Part C setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9CC0   8   8   LDA #$02
07:9CC2   8   8   STA $01           ; Enter mode 2.
07:9CC4   8   8   STZ $12
07:9CC6   8   8   STZ $16
07:9CC8   8   8   LDA #$02          ; Select group 2.
07:9CCA   8   8   JML $08C7B1       ; Request 5 linked records via the group constructor.
```

### 07:9CCE

Part C defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:9CCE   8   8   LDA $1F5A
07:9CD1   8   8   BEQ $07:9CD9      ; Process commands only while $1F5A is zero.
07:9CD3   8   8   LDA #$04
07:9CD5   8   8   STA $01           ; Otherwise enter mode 4.
07:9CD7   8   8   BRA $07:9CED
```

### 07:9CD9

Part C active pass.

```asm
; Source    M   X   Instruction       Interpretation
07:9CD9   8   8   LDA $1F54         ; Read part C command.
07:9CDC   8   8   BPL $07:9CE8      ; Ignore a byte with bit 7 clear.
07:9CDE   8   8   AND #$7F
07:9CE0   8   8   JSR $A2D3         ; Reset the step and install the low seven bits.
07:9CE3   8   8   LDA #$80
07:9CE5   8   8   TRB $1F54         ; Consume just the high bit.
07:9CE8   8   8   LDX $02
07:9CEA   8   8   JSR ($9CF6,X)     ; Run the selected action during this same visit.
07:9CED   8   8   JSR $A2D8         ; Add owner displacement to this part.
07:9CF0   8   8   LDA #$05
07:9CF2   8   8   JML $08C8F6       ; Propagate this part displacement to 5 records.
```

### 07:9DF8

Part C defeated.

```asm
; Source    M   X   Instruction       Interpretation
07:9DF8   8   8   JSR $A2D8         ; Track the owner without checking $1F5B.
07:9DFB   8   8   LDA #$05
07:9DFD   8   8   JML $08C8F6       ; Propagate displacement to the group.
```

### 07:9D0E

Part C idle.

```asm
; Source    M   X   Instruction       Interpretation
07:9D0E   8   8   RTS               ; No acknowledgement produced.
```

### 07:9D0F

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9D0F   8   8   LDX $03
07:9D11   8   8   JMP ($9D14,X)     ; Select setup or completion test.
```

### 07:9D18

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9D18   8   8   LDA #$02
07:9D1A   8   8   STA $03           ; Advance to step 2.
07:9D1C   8   8   LDA #$25
07:9D1E   8   8   JSL $08C705       ; Start the selected part sequence.
07:9D22   8   8   RTS
```

### 07:9D3A

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9D3A   8   8   LDX $03
07:9D3C   8   8   JMP ($9D3F,X)     ; Select setup or completion test.
```

### 07:9D43

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9D43   8   8   LDA #$02
07:9D45   8   8   STA $03           ; Advance to step 2.
07:9D47   8   8   LDA #$02
07:9D49   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9D4D   8   8   LDA #$24
07:9D4F   8   8   JSL $08C705       ; Start the selected part sequence.
07:9D53   8   8   RTS
```

### 07:9D54

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9D54   8   8   LDX $03
07:9D56   8   8   JMP ($9D59,X)     ; Select setup or completion test.
```

### 07:9D5D

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9D5D   8   8   LDA #$02
07:9D5F   8   8   STA $03           ; Advance to step 2.
07:9D61   8   8   LDA #$02
07:9D63   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9D67   8   8   LDA #$1C
07:9D69   8   8   LDX $02
07:9D6B   8   8   CPX #$14
07:9D6D   8   8   BEQ $07:9D71      ; Action $14 keeps the first selector, $16 chooses the other.
07:9D6F   8   8   LDA #$1E
07:9D71   8   8   JSL $08C705       ; Start the selected part sequence.
07:9D75   8   8   RTS
```

### 07:9D76

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9D76   8   8   LDX $03
07:9D78   8   8   JMP ($9D7B,X)     ; Select setup or completion test.
```

### 07:9D7F

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9D7F   8   8   LDA #$02
07:9D81   8   8   STA $03           ; Advance to step 2.
07:9D83   8   8   LDA #$02
07:9D85   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9D89   8   8   LDA #$1B
07:9D8B   8   8   JSL $08C705       ; Start the selected part sequence.
07:9D8F   8   8   RTS
```

### 07:9D90

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9D90   8   8   LDX $03
07:9D92   8   8   JMP ($9D95,X)     ; Select setup or completion test.
```

### 07:9D99

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9D99   8   8   LDA #$02
07:9D9B   8   8   STA $03           ; Advance to step 2.
07:9D9D   8   8   LDA #$07
07:9D9F   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9DA3   8   8   LDA #$19
07:9DA5   8   8   JSL $08C705       ; Start the selected part sequence.
07:9DA9   8   8   RTS
```

### 07:9DAA

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9DAA   8   8   LDX $03
07:9DAC   8   8   JMP ($9DAF,X)     ; Select setup or completion test.
```

### 07:9DB3

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9DB3   8   8   LDA #$02
07:9DB5   8   8   STA $03           ; Advance to step 2.
07:9DB7   8   8   LDA #$07
07:9DB9   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9DBD   8   8   LDA #$14
07:9DBF   8   8   JSL $08C705       ; Start the selected part sequence.
07:9DC3   8   8   RTS
```

### 07:9DC4

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9DC4   8   8   LDX $03
07:9DC6   8   8   JMP ($9DC9,X)     ; Select setup or completion test.
```

### 07:9DCD

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9DCD   8   8   LDA #$02
07:9DCF   8   8   STA $03           ; Advance to step 2.
07:9DD1   8   8   LDA #$02
07:9DD3   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9DD7   8   8   LDA #$0D
07:9DD9   8   8   JSL $08C705       ; Start the selected part sequence.
07:9DDD   8   8   RTS
```

### 07:9DDE

Part C action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9DDE   8   8   LDX $03
07:9DE0   8   8   JMP ($9DE3,X)     ; Select setup or completion test.
```

### 07:9DE7

Part C sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9DE7   8   8   LDA #$02
07:9DE9   8   8   STA $03           ; Advance to step 2.
07:9DEB   8   8   LDA #$06
07:9DED   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9DF1   8   8   LDA #$0F
07:9DF3   8   8   JSL $08C705       ; Start the selected part sequence.
07:9DF7   8   8   RTS
```

### 07:9D23

Part C acknowledges completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9D23   8   8   JSL $08C6DB       ; Advance sequence.
07:9D27   8   8   LDA $19
07:9D29   8   8   CMP $13
07:9D2B   8   8   BNE $07:9D39      ; Compare current duration and status. Continue while unequal.
07:9D2D   8   8   STZ $02
07:9D2F   8   8   STZ $03
07:9D31   8   8   STZ $1F54         ; Clear command byte.
07:9D34   8   8   LDA #$01
07:9D36   8   8   TSB $1F53         ; Set bit $01 in $1F53.
07:9D39   8   8   RTS
```

### 07:9E01

Part D lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:9E01   8   8   LDX $01
07:9E03   8   8   JMP ($9E06,X)     ; Index by even mode.
```

### 07:9E0C

Part D setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9E0C   8   8   LDA #$02
07:9E0E   8   8   STA $01           ; Enter mode 2.
07:9E10   8   8   LDA #$04
07:9E12   8   8   STA $12
07:9E14   8   8   STZ $16
07:9E16   8   8   LDA #$03          ; Select group 3.
07:9E18   8   8   JML $08C7B1       ; Request 5 linked records via the group constructor.
```

### 07:9E1C

Part D defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:9E1C   8   8   LDA $1F5A
07:9E1F   8   8   BEQ $07:9E27      ; Process commands only while $1F5A is zero.
07:9E21   8   8   LDA #$04
07:9E23   8   8   STA $01           ; Otherwise enter mode 4.
07:9E25   8   8   BRA $07:9E3B
```

### 07:9E27

Part D active pass.

```asm
; Source    M   X   Instruction       Interpretation
07:9E27   8   8   LDA $1F55         ; Read part D command.
07:9E2A   8   8   BPL $07:9E36      ; Ignore a byte with bit 7 clear.
07:9E2C   8   8   AND #$7F
07:9E2E   8   8   JSR $A2D3         ; Reset the step and install the low seven bits.
07:9E31   8   8   LDA #$80
07:9E33   8   8   TRB $1F55         ; Consume just the high bit.
07:9E36   8   8   LDX $02
07:9E38   8   8   JSR ($9E44,X)     ; Run the selected action during this same visit.
07:9E3B   8   8   JSR $A2D8         ; Add owner displacement to this part.
07:9E3E   8   8   LDA #$05
07:9E40   8   8   JML $08C8F6       ; Propagate this part displacement to 5 records.
```

### 07:9F3E

Part D defeated.

```asm
; Source    M   X   Instruction       Interpretation
07:9F3E   8   8   JSR $A2D8         ; Track the owner without checking $1F5B.
07:9F41   8   8   LDA #$05
07:9F43   8   8   JML $08C8F6       ; Propagate displacement to the group.
```

### 07:9E5C

Part D idle.

```asm
; Source    M   X   Instruction       Interpretation
07:9E5C   8   8   RTS               ; No acknowledgement produced.
```

### 07:9E5D

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9E5D   8   8   LDX $03
07:9E5F   8   8   JMP ($9E62,X)     ; Select setup or completion test.
```

### 07:9E66

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9E66   8   8   LDA #$02
07:9E68   8   8   STA $03           ; Advance to step 2.
07:9E6A   8   8   LDA #$23
07:9E6C   8   8   JSL $08C705       ; Start the selected part sequence.
07:9E70   8   8   RTS
```

### 07:9E88

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9E88   8   8   LDX $03
07:9E8A   8   8   JMP ($9E8D,X)     ; Select setup or completion test.
```

### 07:9E91

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9E91   8   8   LDA #$02
07:9E93   8   8   STA $03           ; Advance to step 2.
07:9E95   8   8   LDA #$03
07:9E97   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9E9B   8   8   LDA #$22
07:9E9D   8   8   JSL $08C705       ; Start the selected part sequence.
07:9EA1   8   8   RTS
```

### 07:9EA2

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9EA2   8   8   LDX $03
07:9EA4   8   8   JMP ($9EA7,X)     ; Select setup or completion test.
```

### 07:9EAB

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9EAB   8   8   LDA #$02
07:9EAD   8   8   STA $03           ; Advance to step 2.
07:9EAF   8   8   LDA #$03
07:9EB1   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9EB5   8   8   LDA #$1D
07:9EB7   8   8   LDX $02
07:9EB9   8   8   CPX #$14
07:9EBB   8   8   BEQ $07:9EBF      ; Action $14 keeps the first selector, $16 chooses the other.
07:9EBD   8   8   LDA #$1F
07:9EBF   8   8   JSL $08C705       ; Start the selected part sequence.
07:9EC3   8   8   RTS
```

### 07:9EF0

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF0   8   8   LDX $03
07:9EF2   8   8   JMP ($9EF5,X)     ; Select setup or completion test.
```

### 07:9EF9

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF9   8   8   LDA #$02
07:9EFB   8   8   STA $03           ; Advance to step 2.
07:9EFD   8   8   LDA #$06
07:9EFF   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9F03   8   8   LDA #$15
07:9F05   8   8   JSL $08C705       ; Start the selected part sequence.
07:9F09   8   8   RTS
```

### 07:9F0A

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9F0A   8   8   LDX $03
07:9F0C   8   8   JMP ($9F0F,X)     ; Select setup or completion test.
```

### 07:9F13

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9F13   8   8   LDA #$02
07:9F15   8   8   STA $03           ; Advance to step 2.
07:9F17   8   8   LDA #$03
07:9F19   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9F1D   8   8   LDA #$0E
07:9F1F   8   8   JSL $08C705       ; Start the selected part sequence.
07:9F23   8   8   RTS
```

### 07:9F24

Part D action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:9F24   8   8   LDX $03
07:9F26   8   8   JMP ($9F29,X)     ; Select setup or completion test.
```

### 07:9F2D

Part D sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:9F2D   8   8   LDA #$02
07:9F2F   8   8   STA $03           ; Advance to step 2.
07:9F31   8   8   LDA #$07
07:9F33   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:9F37   8   8   LDA #$12
07:9F39   8   8   JSL $08C705       ; Start the selected part sequence.
07:9F3D   8   8   RTS
```

### 07:9E71

Part D acknowledges completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9E71   8   8   JSL $08C6DB       ; Advance sequence.
07:9E75   8   8   LDA $19
07:9E77   8   8   CMP $13
07:9E79   8   8   BNE $07:9E87      ; Compare current duration and status. Continue while unequal.
07:9E7B   8   8   STZ $02
07:9E7D   8   8   STZ $03
07:9E7F   8   8   STZ $1F55         ; Clear command byte.
07:9E82   8   8   LDA #$02
07:9E84   8   8   TSB $1F53         ; Set bit $02 in $1F53.
07:9E87   8   8   RTS
```

### 07:A20E

Part F lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:A20E   8   8   LDX $01
07:A210   8   8   JMP ($A213,X)     ; Index by even mode.
```

### 07:A219

Part F setup.

```asm
; Source    M   X   Instruction       Interpretation
07:A219   8   8   LDA #$02
07:A21B   8   8   STA $01           ; Enter mode 2.
07:A21D   8   8   LDA #$04
07:A21F   8   8   STA $12
07:A221   8   8   STZ $16
07:A223   8   8   LDA #$04          ; Select group 4.
07:A225   8   8   JML $08C7B1       ; Request 2 linked records via the group constructor.
```

### 07:A229

Part F defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
07:A229   8   8   LDA $1F5A
07:A22C   8   8   BEQ $07:A234      ; Process commands only while $1F5A is zero.
07:A22E   8   8   LDA #$04
07:A230   8   8   STA $01           ; Otherwise enter mode 4.
07:A232   8   8   BRA $07:A248
```

### 07:A234

Part F active pass.

```asm
; Source    M   X   Instruction       Interpretation
07:A234   8   8   LDA $1F59         ; Read part F command.
07:A237   8   8   BPL $07:A243      ; Ignore a byte with bit 7 clear.
07:A239   8   8   AND #$7F
07:A23B   8   8   JSR $A2D3         ; Reset the step and install the low seven bits.
07:A23E   8   8   LDA #$80
07:A240   8   8   TRB $1F59         ; Consume just the high bit.
07:A243   8   8   LDX $02
07:A245   8   8   JSR ($A251,X)     ; Run the selected action during this same visit.
07:A248   8   8   JSR $A2D8         ; Add owner displacement to this part.
07:A24B   8   8   LDA #$02
07:A24D   8   8   JML $08C8F6       ; Propagate this part displacement to 2 records.
```

### 07:A2CA

Part F defeated.

```asm
; Source    M   X   Instruction       Interpretation
07:A2CA   8   8   JSR $A2D8         ; Track the owner without checking $1F5B.
07:A2CD   8   8   LDA #$02
07:A2CF   8   8   JML $08C8F6       ; Propagate displacement to the group.
```

### 07:A269

Part F idle.

```asm
; Source    M   X   Instruction       Interpretation
07:A269   8   8   RTS               ; No acknowledgement produced.
```

### 07:A29C

Part F action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:A29C   8   8   LDX $03
07:A29E   8   8   JMP ($A2A1,X)     ; Select setup or completion test.
```

### 07:A2A5

Part F sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:A2A5   8   8   LDA #$02
07:A2A7   8   8   STA $03           ; Advance to step 2.
07:A2A9   8   8   LDA #$16
07:A2AB   8   8   JSL $08C705       ; Start the selected part sequence.
07:A2AF   8   8   RTS
```

### 07:A2B0

Part F action steps.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B0   8   8   LDX $03
07:A2B2   8   8   JMP ($A2B5,X)     ; Select setup or completion test.
```

### 07:A2B9

Part F sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B9   8   8   LDA #$02
07:A2BB   8   8   STA $03           ; Advance to step 2.
07:A2BD   8   8   LDA #$04
07:A2BF   8   8   JSL $08C861       ; Reset linked positions from the selected group.
07:A2C3   8   8   LDA #$13
07:A2C5   8   8   JSL $08C705       ; Start the selected part sequence.
07:A2C9   8   8   RTS
```

### 07:A285

Part F acknowledges completion.

```asm
; Source    M   X   Instruction       Interpretation
07:A285   8   8   JSL $08C6DB       ; Advance sequence.
07:A289   8   8   LDA $13
07:A28B   8   8   CMP $19
07:A28D   8   8   BNE $07:A29B      ; Compare current duration and status. Continue while unequal.
07:A28F   8   8   STZ $02
07:A291   8   8   STZ $03
07:A293   8   8   STZ $1F59         ; Clear command byte.
07:A296   8   8   LDA #$20
07:A298   8   8   TSB $1F53         ; Set bit $20 in $1F53.
07:A29B   8   8   RTS
```

### 07:9EC4

Part D action $10.

```asm
; Source    M   X   Instruction       Interpretation
07:9EC4   8   8   LDX $03
07:9EC6   8   8   BNE $07:9ED7      ; Use nonzero step directly as the wait condition.
07:9EC8   8   8   INC $03
07:9ECA   8   8   LDA #$06
07:9ECC   8   8   JSL $08C861       ; Reset linked positions.
07:9ED0   8   8   LDA #$1A
07:9ED2   8   8   JSL $08C705       ; Select the sequence.
07:9ED6   8   8   RTS
```

### 07:9ED7

Part D alternate completion test.

```asm
; Source    M   X   Instruction       Interpretation
07:9ED7   8   8   JSL $08C6DB       ; Advance sequence.
07:9EDB   8   8   LDA $19
07:9EDD   8   8   AND #$0F          ; Use only the low nibble of status +$19.
07:9EDF   8   8   CMP $13
07:9EE1   8   8   BNE $07:9EEF
07:9EE3   8   8   STZ $02
07:9EE5   8   8   STZ $03
07:9EE7   8   8   STZ $1F55         ; Clear D command.
07:9EEA   8   8   LDA #$02
07:9EEC   8   8   TSB $1F53         ; Set bit 1.
07:9EEF   8   8   RTS
```

### 07:A26A

Part F actions $14 and $16.

```asm
; Source    M   X   Instruction       Interpretation
07:A26A   8   8   LDX $03
07:A26C   8   8   BNE $07:A285      ; Nonzero step polls completion.
07:A26E   8   8   INC $03
07:A270   8   8   LDA #$04
07:A272   8   8   JSL $08C861       ; Reset group 4.
07:A276   8   8   LDA #$20
07:A278   8   8   LDX $02
07:A27A   8   8   CPX #$14
07:A27C   8   8   BEQ $07:A280      ; Select $20 for $14, otherwise $21.
07:A27E   8   8   LDA #$21
07:A280   8   8   JSL $08C705       ; Start sequence.
07:A284   8   8   RTS
```

### 08:C7B1

Build a secondary group from selector A.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B1   8   8   PHP
08:C7B2   8   8   PEA $0606
08:C7B5   8   8   PLB               ; Switch to bank $06.
08:C7B6   8   8   REP #$30
08:C7B8  16  16   AND #$00FF
08:C7BB  16  16   ASL A
08:C7BC  16  16   STA $000E         ; Store twice the group selector.
08:C7BF  16  16   LDA $16
08:C7C1  16  16   AND #$00FF
08:C7C4  16  16   ASL A
08:C7C5  16  16   TAY
08:C7C6  16  16   LDA $A15D,Y       ; All five callers clear +$16. The first word of $06:A15D is offset 2.
08:C7C9  16  16   CLC
08:C7CA  16  16   ADC $000E
08:C7CD  16  16   TAY
08:C7CE  16  16   LDA $A15D,Y       ; Second offset is relative to $06:A15D.
08:C7D1  16  16   TAY
08:C7D2  16  16   LDA $A15D,Y       ; Byte count followed by nine-byte slot specifications.
08:C7D5  16  16   INY
08:C7D6  16  16   AND #$00FF
08:C7D9  16  16   STA $0000
08:C7DC  16  16   SEP #$20
08:C7DE   8  16   LDA $1F65
08:C7E1   8  16   STA $10           ; Keep the starting byte index in the role.
08:C7E3   8  16   REP #$20
08:C7E5  16  16   LDA $A15D,Y
08:C7E8  16  16   INY
08:C7E9  16  16   AND #$00FF
08:C7EC  16  16   TAX               ; Each record begins with a pool-table byte offset.
08:C7ED  16  16   JSL $00DA70       ; Returns A8 X16. Z reports success.
```

### 08:C7F1

Create one secondary and append its link.

```asm
; Source    M   X   Instruction       Interpretation
08:C7F1   8  16   BNE $08:C857      ; Roll back on failed slot search.
08:C7F3   8  16   LDA $1F65
08:C7F6   8  16   CMP #$40
08:C7F8   8  16   BCS $08:C857      ; The link array permits offsets through $3E.
08:C7FA   8  16   INC $0000,X
08:C7FD   8  16   LDA $18
08:C7FF   8  16   STA $0018,X
08:C802   8  16   LDA $A15D,Y
08:C805   8  16   INY
08:C806   8  16   STA $000A,X       ; Store child ID from record byte 1.
08:C809   8  16   LDA $A15D,Y
08:C80C   8  16   INY
08:C80D   8  16   STA $000B,X       ; Subtype is record byte 2.
08:C810   8  16   LDA $A15D,Y
08:C813   8  16   INY
08:C814   8  16   ORA $11
08:C816   8  16   STA $0011,X       ; Combine byte 3 with inherited attributes.
08:C819   8  16   LDA $A15D,Y
08:C81C   8  16   INY
08:C81D   8  16   STA $0012,X       ; Byte 4 becomes child +$12.
08:C820   8  16   REP #$20
08:C822  16  16   LDA $A15D,Y
08:C825  16  16   INY
08:C826  16  16   INY
08:C827  16  16   CLC
08:C828  16  16   ADC $05
08:C82A  16  16   STA $0005,X       ; Signed word at +5 added to role X.
08:C82D  16  16   LDA $A15D,Y
08:C830  16  16   INY
08:C831  16  16   INY
08:C832  16  16   CLC
08:C833  16  16   ADC $08
08:C835  16  16   STA $0008,X       ; Signed word at +7 added to role Y.
08:C838  16  16   LDA $1F65
08:C83B  16  16   AND #$00FF
08:C83E  16  16   STA $0002
08:C841  16  16   INC $1F65
08:C844  16  16   INC $1F65         ; Increment link cursor twice with A16.
08:C847  16  16   TXA
08:C848  16  16   LDX $0002
08:C84B  16  16   STA $7FBE00,X     ; Append child direct-page word at $7F:BE00 plus the old offset.
08:C84F  16  16   DEC $0000
08:C852  16  16   BNE $08:C7E5      ; Repeat for remaining records.
08:C854  16  16   PLB
08:C855  16  16   PLP               ; Restore caller widths.
```

### 08:C856

Group setup return.

```asm
; Source    M   X   Instruction       Interpretation
08:C856   8   8   RTL               ; Byte registers restored.
```

### 08:C857

Group failure.

```asm
; Source    M   X   Instruction       Interpretation
08:C857   8  16   JSR $C8D1         ; Clear only records already registered by this group. Returns A8 X8.
```

### 08:C85A

Restore group cursor.

```asm
; Source    M   X   Instruction       Interpretation
08:C85A   8   8   LDA $10
08:C85C   8   8   STA $1F65         ; Restore low cursor from the role. No change to the owner allocation loop.
08:C85F   8   8   BRA $08:C854
```

### 08:C8D1

Rollback of the current group.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D1   8  16   REP #$30
08:C8D3  16  16   LDA $10
08:C8D5  16  16   AND #$00FF
08:C8D8  16  16   STA $0002         ; Start at the saved index.
08:C8DB  16  16   LDX $0002
08:C8DE  16  16   CPX $1F65
08:C8E1  16  16   BEQ $08:C8F3      ; Stop at the current end.
08:C8E3  16  16   LDA $7FBE00,X
08:C8E7  16  16   TAX
08:C8E8  16  16   STZ $0000,X       ; Clear the occupation and mode word without clearing the vector cell.
08:C8EB  16  16   INC $0002
08:C8EE  16  16   INC $0002
08:C8F1  16  16   BRA $08:C8DB      ; Advance by two.
```

### 08:C8F3

Rollback exit.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F3  16  16   SEP #$30          ; Return in byte modes.
08:C8F5   8   8   RTS
```

### 08:C8F6

Propagate part displacement to its fixed number of secondary slots.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F6   8   8   PHP
08:C8F7   8   8   REP #$30
08:C8F9  16  16   AND #$00FF
08:C8FC  16  16   STA $0000         ; A supplies the link count.
08:C8FF  16  16   LDA $10
08:C901  16  16   AND #$00FF
08:C904  16  16   TAX
08:C905  16  16   LDA $7FBE00,X     ; Use a word from the vector without checking ownership here.
08:C909  16  16   TAY
08:C90A  16  16   LDA $05
08:C90C  16  16   SEC
08:C90D  16  16   SBC $22           ; Subtract the first-level role X snapshot.
08:C90F  16  16   CLC
08:C910  16  16   ADC $0005,Y
08:C913  16  16   STA $0005,Y       ; Apply the resulting displacement to the secondary.
08:C916  16  16   LDA $08
08:C918  16  16   SEC
08:C919  16  16   SBC $24
08:C91B  16  16   CLC
08:C91C  16  16   ADC $0008,Y
08:C91F  16  16   STA $0008,Y       ; Apply Y displacement.
08:C922  16  16   INX
08:C923  16  16   INX
08:C924  16  16   DEC $0000
08:C927  16  16   BNE $08:C905      ; Advance X by two and repeat until count expires.
08:C929  16  16   PLP
```

### 08:C92A

Group propagation return.

```asm
; Source    M   X   Instruction       Interpretation
08:C92A   8   8   RTL               ; Caller modes restored.
```

### 00:DA70

Pool selection from record byte zero.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; The observed groups use offsets 2 and 6.
```

### 00:DA97

Forty small slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Direct entry uses byte registers. Pool table entry may already be A16 X16. REP normalizes both paths.
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Both occupation and mode must be clear.
00:DA9F  16  16   BEQ $00:DAFF
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride 32.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop at exclusive end $1D18.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return nonzero on failure.
00:DAB0   8  16   RTL
```

### 00:DAE5

Fifteen enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Outer loop enters A8 X16. The group table also reaches this REP in A16 X16.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Read occupation and mode together.
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Stride 64.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Stop before $10D8.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return nonzero on failure.
00:DAFE   8  16   RTL
```

### 00:DAFF

Successful slot search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Z set, accumulator narrow and X still a full slot address.
00:DB01   8  16   RTL
```

### 80:D008

Small-slot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Use current slot as direct page.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double small ID.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Select a local bridge from $F653.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F6E0

Small secondary bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F6E0   8   8   JSL $01E560       ; Enter small secondary controller.
80:F6E4   8   8   RTS
```

### 80:F768

Opening handshake bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F768   8   8   JSL $02E309       ; Enter opening handshake controller.
80:F76C   8   8   RTS
```

### 80:FCA9

Contact secondary bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA9   8   8   JSL $01B8EF       ; Enter contact secondary controller.
80:FCAD   8   8   RTS
```

### 01:E560

Small $01 lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:E560   8   8   LDX $01
01:E562   8   8   JMP ($E565,X)     ; Three mode words.
```

### 01:E56B

Initialize small secondary.

```asm
; Source    M   X   Instruction       Interpretation
01:E56B   8   8   LDA #$02
01:E56D   8   8   STA $01
01:E56F   8   8   REP #$20
01:E571  16   8   STZ $1A
01:E573  16   8   STZ $1C           ; Clear both velocity words.
01:E575  16   8   SEP #$20
01:E577   8   8   LDA #$09
01:E579   8   8   STA $16
01:E57B   8   8   LDX $0B
01:E57D   8   8   LDA $E732,X       ; Select using parameter 0, 1 or 2.
01:E580   8   8   JML $08C690       ; Initialize sequence.
```

### 01:E584

Observe defeat.

```asm
; Source    M   X   Instruction       Interpretation
01:E584   8   8   LDA $1F5A
01:E587   8   8   BEQ $01:E594      ; Zero allows normal movement.
01:E589   8   8   LDA #$04
01:E58B   8   8   STA $01           ; Nonzero enters mode 4.
01:E58D   8   8   STZ $02
01:E58F   8   8   LDA $11
01:E591   8   8   STA $1E
01:E593   8   8   RTL
```

### 01:E594

Bounded movement.

```asm
; Source    M   X   Instruction       Interpretation
01:E594   8   8   LDA $10
01:E596   8   8   BEQ $01:E59E
01:E598   8   8   DEC $10           ; Consume a remaining update.
01:E59A   8   8   JSL $00D9AF       ; Integrate.
01:E59E   8   8   JML $00D859       ; Common visibility path.
```

### 01:E5A2

Small secondary defeat.

```asm
; Source    M   X   Instruction       Interpretation
01:E5A2   8   8   LDX $02
01:E5A4   8   8   JMP ($E5A7,X)     ; Dispatch by action.
```

### 01:E5AD

Reuse the completion byte after defeat.

```asm
; Source    M   X   Instruction       Interpretation
01:E5AD   8   8   BIT $1F5A
01:E5B0   8   8   BVC $01:E622      ; Bit 6 must be set.
01:E5B2   8   8   REP #$20
01:E5B4  16   8   JSL $08CB42       ; Draw a position relative to camera X.
01:E5B8  16   8   AND #$00FF
01:E5BB  16   8   CLC
01:E5BC  16   8   ADC $1E5D
01:E5BF  16   8   STA $05
01:E5C1  16   8   LDA $1E60
01:E5C4  16   8   SEC
01:E5C5  16   8   SBC #$0020
01:E5C8  16   8   STA $08
01:E5CA  16   8   SEP #$20
01:E5CC   8   8   LDA $0040
01:E5CF   8   8   BNE $01:E622      ; A busy transition defers it.
01:E5D1   8   8   LDA #$02
01:E5D3   8   8   STA $02
01:E5D5   8   8   LDA $7F8205
01:E5D9   8   8   STA $18
01:E5DB   8   8   LDA $7F8305
01:E5DF   8   8   STA $11
01:E5E1   8   8   LDA #$2A
01:E5E3   8   8   STA $16
01:E5E5   8   8   LDX $1F53         ; Use $1F53 as an index after the owner cleared it.
01:E5E8   8   8   LDA $E735,X       ; Read selector 3..7 for the sixteen measured admissions. Reuse it at $01:E5FE.
01:E5EB   8   8   TAX
01:E5EC   8   8   LDA $E74D,X       ; Merge the corresponding low attribute bits before the orientation draw.
01:E5EF   8   8   ORA $11
01:E5F1   8   8   STA $11
01:E5F3   8   8   JSL $08CB42       ; Consume another random value.
01:E5F7   8   8   AND #$C0
01:E5F9   8   8   TSB $11
01:E5FB   8   8   LDX $1F53
01:E5FE   8   8   LDA $E735,X
01:E601   8   8   JSL $08C690       ; Start secondary sequence.
01:E605   8   8   INC $1F53         ; Increment the shared defeat index, formerly the fight mask.
01:E608   8   8   REP #$20
01:E60A  16   8   STZ $1A
01:E60C  16   8   JSL $08CB42       ; Consume a velocity draw.
01:E610  16   8   AND #$000F
01:E613  16   8   XBA
01:E614  16   8   CLC
01:E615  16   8   ADC #$0800
01:E618  16   8   STA $1C
01:E61A  16   8   LDA #$0040
01:E61D  16   8   STA $1E
01:E61F  16   8   SEP #$20
01:E621   8   8   RTL
```

### 01:B8EF

Enemy $0F endpoint dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:B8EF   8   8   LDA $0B
01:B8F1   8   8   AND #$7F          ; Ignore the sign bit when selecting a handler.
01:B8F3   8   8   TAX
01:B8F4   8   8   JMP ($B8F7,X)     ; Offsets zero and two.
```

### 01:B8FB

Contact secondary mode.

```asm
; Source    M   X   Instruction       Interpretation
01:B8FB   8   8   LDX $01
01:B8FD   8   8   JMP ($B900,X)     ; Use mode as byte offset.
```

### 01:B906

C and D secondary setup.

```asm
; Source    M   X   Instruction       Interpretation
01:B906   8   8   LDA #$02
01:B908   8   8   STA $01
01:B90A   8   8   REP #$20
01:B90C  16   8   LDA #$C2C6
01:B90F  16   8   STA $20           ; Contact geometry $C2C6.
01:B911  16   8   SEP #$20
01:B913   8   8   LDA #$02
01:B915   8   8   STA $26
01:B917   8   8   STA $27           ; Two HP and two contact damage.
01:B919   8   8   STZ $28
01:B91B   8   8   LDA #$09
01:B91D   8   8   STA $16
01:B91F   8   8   LDA #$02
01:B921   8   8   JML $08C690       ; Start sequence.
```

### 01:B925

C and D defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
01:B925   8   8   LDA $1F5A
01:B928   8   8   BEQ $01:B936      ; Zero enables contact.
01:B92A   8   8   LDA #$04
01:B92C   8   8   STA $01           ; Nonzero sets mode 4.
01:B92E   8   8   STZ $02
01:B930   8   8   LDA $11
01:B932   8   8   STA $34
01:B934   8   8   BRA $01:B956
```

### 01:B936

C and D secondary contact.

```asm
; Source    M   X   Instruction       Interpretation
01:B936   8   8   LDA $10
01:B938   8   8   BEQ $01:B940
01:B93A   8   8   DEC $10
01:B93C   8   8   JSL $00D9AF       ; Integrate if remaining motion is nonzero.
01:B940   8   8   LDA $19
01:B942   8   8   BMI $01:B956      ; Negative status skips both hit checks.
01:B944   8   8   JSL $08D79A       ; Weapon service.
01:B948   8   8   JSL $08D752       ; Player contact.
01:B94C   8   8   BEQ $01:B956
01:B94E   8   8   BIT $19
01:B950   8   8   BVC $01:B956      ; Also require status bit 6 for action 2.
01:B952   8   8   LDA #$02
01:B954   8   8   STA $02
01:B956   8   8   LDX $02
01:B958   8   8   JSR ($B95F,X)     ; Select idle or contact response.
01:B95B   8   8   JML $00D859       ; Visibility service.
```

### 01:BA68

A and B gate modes.

```asm
; Source    M   X   Instruction       Interpretation
01:BA68   8   8   LDX $01
01:BA6A   8   8   JMP ($BA6D,X)     ; Dispatch by mode.
```

### 01:BA73

A and B gate setup.

```asm
; Source    M   X   Instruction       Interpretation
01:BA73   8   8   LDA #$02
01:BA75   8   8   STA $01
01:BA77   8   8   REP #$20
01:BA79  16   8   LDA #$C2CA
01:BA7C  16   8   STA $20           ; Geometry $C2CA.
01:BA7E  16   8   SEP #$20
01:BA80   8   8   LDA #$02
01:BA82   8   8   STA $26
01:BA84   8   8   STA $27           ; Two HP and two contact damage.
01:BA86   8   8   STZ $28
01:BA88   8   8   LDA #$09
01:BA8A   8   8   STA $16
01:BA8C   8   8   LDA #$05
01:BA8E   8   8   JML $08C690       ; Select sequence 5.
```

### 01:BA92

A and B defeat gate.

```asm
; Source    M   X   Instruction       Interpretation
01:BA92   8   8   LDA $1F5A
01:BA95   8   8   BEQ $01:BAA3      ; Zero enables the low gate bits.
01:BA97   8   8   LDA #$04
01:BA99   8   8   STA $01           ; Otherwise set mode 4.
01:BA9B   8   8   STZ $02
01:BA9D   8   8   LDA $11
01:BA9F   8   8   STA $34
01:BAA1   8   8   BRA $01:BACF
```

### 01:BAA3

Endpoint motion.

```asm
; Source    M   X   Instruction       Interpretation
01:BAA3   8   8   LDA $10
01:BAA5   8   8   BEQ $01:BAAF
01:BAA7   8   8   DEC $10
01:BAA9   8   8   JSL $00D9AF       ; Move before testing the shared byte.
01:BAAD   8   8   BRA $01:BAB1
```

### 01:BAAF

Interpret the two low gate bits separately.

```asm
; Source    M   X   Instruction       Interpretation
01:BAAF   8   8   STZ $04
01:BAB1   8   8   LDA #$01
01:BAB3   8   8   LDX $0B
01:BAB5   8   8   BPL $01:BAB9      ; Parameter $02 selects bit 0 and $82 selects bit 1.
01:BAB7   8   8   LDA #$02
01:BAB9   8   8   BIT $1F5B         ; Test $1F5B with the selected mask.
01:BABC   8   8   BEQ $01:BAC2
01:BABE   8   8   LDA #$02
01:BAC0   8   8   STA $02
01:BAC2   8   8   LDX $02
01:BAC4   8   8   JSR ($BAD3,X)     ; Run endpoint action.
01:BAC7   8   8   JSL $08D79A       ; Weapon service.
01:BACB   8   8   JSL $08D752       ; Player contact.
01:BACF   8   8   JML $00D834       ; Draw service.
```

### 01:BAD7

Each endpoint independently releases a gate bit.

```asm
; Source    M   X   Instruction       Interpretation
01:BAD7   8   8   JSL $08C673       ; Advance sequence.
01:BADB   8   8   LDA $0F
01:BADD   8   8   BPL $01:BAF2      ; Bit 7 marks completion.
01:BADF   8   8   LDA #$01
01:BAE1   8   8   LDX $0B
01:BAE3   8   8   BPL $01:BAE7
01:BAE5   8   8   LDA #$02
01:BAE7   8   8   TRB $1F5B         ; Clear only bit 0 or bit 1 of $1F5B using the parameter sign.
01:BAEA   8   8   STZ $02
01:BAEC   8   8   LDA #$05
01:BAEE   8   8   JSL $08C690       ; Restart idle sequence.
01:BAF2   8   8   RTS
```

### 07:9F47

Damageable $0A role lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:9F47   8   8   LDX $01
07:9F49   8   8   JMP ($9F4C,X)     ; Separate target with its own health.
```

### 07:9F52

Target setup and opening child.

```asm
; Source    M   X   Instruction       Interpretation
07:9F52   8   8   JSL $00DA22       ; Initialize common enemy state.
07:9F56   8   8   REP #$21
07:9F58  16   8   LDA $08
07:9F5A  16   8   ADC #$FF99
07:9F5D  16   8   STA $08           ; Subtract 103 pixels from the starting Y.
07:9F5F  16   8   LDA #$A3B0
07:9F62  16   8   STA $31
07:9F64  16   8   LDA #$C2BA
07:9F67  16   8   STA $20           ; Select $06:C2BA for geometry.
07:9F69  16   8   SEP #$20
07:9F6B   8   8   LDA #$03
07:9F6D   8   8   STA $28           ; Initial response class 3.
07:9F6F   8   8   STZ $36
07:9F71   8   8   STZ $35
07:9F73   8   8   LDA #$20
07:9F75   8   8   STA $27           ; 32 actual HP independent of the opening meter.
07:9F77   8   8   LDA #$02
07:9F79   8   8   STA $26           ; Contact damage 2.
07:9F7B   8   8   LDA #$06
07:9F7D   8   8   STA $10
07:9F7F   8   8   LDA #$06
07:9F81   8   8   STA $12
07:9F83   8   8   LDA #$01
07:9F85   8   8   TRB $11
07:9F87   8   8   LDA $11
07:9F89   8   8   STA $34           ; Save attributes.
07:9F8B   8   8   STZ $18
07:9F8D   8   8   STZ $33
07:9F8F   8   8   STZ $35
07:9F91   8   8   STZ $37
07:9F93   8   8   JSR $A1EE         ; Request a small $1D record.
07:9F96   8   8   LDA #$0A
07:9F98   8   8   STA $16
07:9F9A   8   8   LDA #$00
07:9F9C   8   8   JML $08C690       ; Select idle sequence.
```

### 07:9FA0

Command, owner displacement, then weapon test.

```asm
; Source    M   X   Instruction       Interpretation
07:9FA0   8   8   LDA $1F58
07:9FA3   8   8   BPL $07:9FAF      ; Bit 7 of $1F58 indicates a new command.
07:9FA5   8   8   AND #$7F
07:9FA7   8   8   JSR $A2D3         ; Set action and reset step.
07:9FAA   8   8   LDA #$80
07:9FAC   8   8   TRB $1F58         ; Consume just bit 7.
07:9FAF   8   8   LDX $02
07:9FB1   8   8   JSR ($A020,X)     ; Use eleven-word target table.
07:9FB4   8   8   JSR $A2D8         ; Apply integer owner displacement.
07:9FB7   8   8   JSL $08D79A       ; Weapon service tested before player contact.
07:9FBB   8   8   BEQ $07:9FEC      ; Zero skips hit handling.
07:9FBD   8   8   BPL $07:9FD2      ; Positive means nonlethal.
07:9FBF   8   8   LDA #$02
07:9FC1   8   8   STA $1F5A         ; The tested one-HP result publishes two after the owner and role $0C have already run. Later roles can react on this same pass.
07:9FC4   8   8   LDA #$04
07:9FC6   8   8   STA $01           ; Enter local defeat and clear action.
07:9FC8   8   8   STZ $02
07:9FCA   8   8   LDA #$21
07:9FCC   8   8   JSL $00851E       ; Submit command before common tail.
07:9FD0   8   8   BRA $07:A010
```

### 07:9FD2

Surviving target hit.

```asm
; Source    M   X   Instruction       Interpretation
07:9FD2   8   8   LDA #$3C
07:9FD4   8   8   STA $33           ; Arm 60-count recovery.
07:9FD6   8   8   LDA #$05
07:9FD8   8   8   STA $28           ; Change response class to 5.
07:9FDA   8   8   LDA #$21
07:9FDC   8   8   JSL $00851E       ; Request hit feedback.
07:9FE0   8   8   LDA $02
07:9FE2   8   8   CMP #$14
07:9FE4   8   8   BNE $07:9FEC      ; Ordinary actions reach the first decrement immediately.
07:9FE6   8   8   LDA #$02
07:9FE8   8   8   STA $35           ; Action $14 changes its private phase to 2 and skips this decrement and contact.
07:9FEA   8   8   BRA $07:A010
```

### 07:9FEC

Recovery and parity.

```asm
; Source    M   X   Instruction       Interpretation
07:9FEC   8   8   LDA $33
07:9FEE   8   8   BEQ $07:A00C      ; No recovery goes directly to contact.
07:9FF0   8   8   LDA $09CC
07:9FF3   8   8   LSR A
07:9FF4   8   8   BCC $07:9FFC      ; Even logic count clears selected attributes.
07:9FF6   8   8   LDA $34
07:9FF8   8   8   STA $11           ; Odd restores the saved byte.
07:9FFA   8   8   BRA $07:A000
```

### 07:9FFC

End hit recovery and present target.

```asm
; Source    M   X   Instruction       Interpretation
07:9FFC   8   8   LDA #$0E
07:9FFE   8   8   TRB $11           ; Clear bits 1 through 3.
07:A000   8   8   DEC $33           ; Spend one recovery tick.
07:A002   8   8   BNE $07:A00C
07:A004   8   8   LDA $34
07:A006   8   8   STA $11
07:A008   8   8   LDA #$03
07:A00A   8   8   STA $28           ; Restore response 3 at zero.
07:A00C   8   8   JSL $08D752       ; Player contact test.
07:A010   8   8   JSL $08C9B8       ; Update shared state.
07:A014   8   8   LDA $11
07:A016   8   8   AND #$3F
07:A018   8   8   ORA $36
07:A01A   8   8   STA $11           ; Replace upper two attribute bits with the local direction mask.
07:A01C   8   8   JML $00D834       ; Use large draw window.
```

### 07:A036

Target idle.

```asm
; Source    M   X   Instruction       Interpretation
07:A036   8   8   RTS               ; No completion bit produced.
```

### 07:A037

Action $14 private phase.

```asm
; Source    M   X   Instruction       Interpretation
07:A037   8   8   LDX $35
07:A039   8   8   JMP ($A03C,X)     ; This action uses +$35 separately from the action step.
```

### 07:A044

Enter vulnerability window.

```asm
; Source    M   X   Instruction       Interpretation
07:A044   8   8   LDA #$06
07:A046   8   8   STA $35           ; Select phase 6.
07:A048   8   8   LDA #$3C
07:A04A   8   8   STA $37           ; Initialize 60. No decrement on entry.
07:A04C   8   8   RTS
```

### 07:A04D

Normal timeout.

```asm
; Source    M   X   Instruction       Interpretation
07:A04D   8   8   DEC $37
07:A04F   8   8   BNE $07:A05F      ; Spend 60 further visits if no qualifying hit.
07:A051   8   8   STZ $02
07:A053   8   8   STZ $03
07:A055   8   8   STZ $1F58         ; Clear request.
07:A058   8   8   LDA #$10
07:A05A   8   8   TSB $1F53         ; Acknowledge with $10.
07:A05D   8   8   STZ $35           ; Reset private phase.
07:A05F   8   8   RTS
```

### 07:A060

Hit inside the window triggers a directional response.

```asm
; Source    M   X   Instruction       Interpretation
07:A060   8   8   LDA #$04
07:A062   8   8   STA $35
07:A064   8   8   REP #$10
07:A066   8  16   LDA #$94
07:A068   8  16   STA $1F54
07:A06B   8  16   STA $1F55
07:A06E   8  16   STA $1F59         ; Post $94 to C, D and F by default.
07:A071   8  16   LDA #$40
07:A073   8  16   LDX #$FF00
07:A076   8  16   LDY $09DD
07:A079   8  16   CPY $05
07:A07B   8  16   BCS $07:A08D      ; Player at or right retains $94 and velocity -1.
07:A07D   8  16   LDA #$96
07:A07F   8  16   STA $1F54
07:A082   8  16   STA $1F55
07:A085   8  16   STA $1F59         ; Left replaces all three requests with $96.
07:A088   8  16   LDA #$00
07:A08A   8  16   LDX #$0100
07:A08D   8  16   STA $36
07:A08F   8  16   STX $1A           ; Store the signed horizontal word.
07:A091   8  16   SEP #$10
07:A093   8   8   LDA #$10
07:A095   8   8   STA $37           ; Set reversal timer to 16.
07:A097   8   8   LDA #$05
07:A099   8   8   JSL $08C690       ; Select response sequence.
07:A09D   8   8   RTS
```

### 07:A09E

Completion check precedes advance and movement.

```asm
; Source    M   X   Instruction       Interpretation
07:A09E   8   8   LDA $0F
07:A0A0   8   8   BPL $07:A0C3      ; Nonnegative status skips completion.
07:A0A2   8   8   STZ $02
07:A0A4   8   8   STZ $03
07:A0A6   8   8   STZ $1F58
07:A0A9   8   8   LDA #$10
07:A0AB   8   8   TSB $1F53         ; Signal target completion.
07:A0AE   8   8   STZ $35
07:A0B0   8   8   STZ $36
07:A0B2   8   8   REP #$30
07:A0B4  16  16   LDX $0C
07:A0B6  16  16   LDA $0005,X
07:A0B9  16  16   STA $05           ; Copy owner X before the common tail.
07:A0BB  16  16   SEP #$30
07:A0BD   8   8   LDA #$00
07:A0BF   8   8   JSL $08C690       ; Reset target sequence.
07:A0C3   8   8   JSL $08C673       ; Advance even on the completion path.
07:A0C7   8   8   DEC $37           ; Decrement reversal timer.
07:A0C9   8   8   BNE $07:A0D7
07:A0CB   8   8   REP #$20
07:A0CD  16   8   LDA $1A
07:A0CF  16   8   EOR #$FFFF
07:A0D2  16   8   INC A
07:A0D3  16   8   STA $1A           ; Negate speed on zero.
07:A0D5  16   8   SEP #$20
07:A0D7   8   8   JSL $00D9E3       ; Move X before the caller adds any owner delta.
07:A0DB   8   8   RTS
```

### 07:A0DC

Target action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:A0DC   8   8   LDX $03
07:A0DE   8   8   JMP ($A0E1,X)     ; Two steps.
```

### 07:A0E5

Sequence entry.

```asm
; Source    M   X   Instruction       Interpretation
07:A0E5   8   8   LDA #$02
07:A0E7   8   8   STA $03
07:A0E9   8   8   LDA #$06
07:A0EB   8   8   JSL $08C690       ; Choose sequence 6.
07:A0EF   8   8   RTS
```

### 07:A0F0

Report sequence end.

```asm
; Source    M   X   Instruction       Interpretation
07:A0F0   8   8   LDA $0F
07:A0F2   8   8   BPL $07:A100      ; Test the prior status before advancing.
07:A0F4   8   8   STZ $02
07:A0F6   8   8   STZ $03
07:A0F8   8   8   STZ $1F58
07:A0FB   8   8   LDA #$10
07:A0FD   8   8   TSB $1F53         ; Acknowledge on negative status.
07:A100   8   8   JSL $08C673       ; Advance after the check.
07:A104   8   8   RTS
```

### 07:A105

Target action 4.

```asm
; Source    M   X   Instruction       Interpretation
07:A105   8   8   LDX $03
07:A107   8   8   JMP ($A10A,X)     ; Two steps with the same completion path.
```

### 07:A10E

Change the tracked actor.

```asm
; Source    M   X   Instruction       Interpretation
07:A10E   8   8   LDA #$02
07:A110   8   8   STA $03
07:A112   8   8   LDA #$02
07:A114   8   8   JSL $08C690       ; Select sequence 2.
07:A118   8   8   REP #$20
07:A11A  16   8   TDC
07:A11B  16   8   STA $1F1F         ; Replace owner address in $1F1F with the damageable slot.
07:A11E  16   8   SEP #$20
07:A120   8   8   RTS
```

### 07:A121

Target defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:A121   8   8   LDX $02
07:A123   8   8   JMP ($A126,X)     ; Three actions.
```

### 07:A12C

Wait for global bit 6.

```asm
; Source    M   X   Instruction       Interpretation
07:A12C   8   8   BIT $1F5A
07:A12F   8   8   BVC $07:A17E      ; Without bit 6 stay attached.
07:A131   8   8   REP #$20
07:A133  16   8   JSL $08CB42       ; Draw a random X within the camera band.
07:A137  16   8   AND #$00FF
07:A13A  16   8   CLC
07:A13B  16   8   ADC $1E5D
07:A13E  16   8   STA $05
07:A140  16   8   LDA $1E60
07:A143  16   8   SEC
07:A144  16   8   SBC #$0020
07:A147  16   8   STA $08           ; Start 32 pixels above camera Y.
07:A149  16   8   SEP #$20
07:A14B   8   8   LDA $0040
07:A14E   8   8   BNE $07:A17E      ; Busy transition defers release after this draw.
07:A150   8   8   LDA #$02
07:A152   8   8   STA $02
07:A154   8   8   LDA $7F8305
07:A158   8   8   AND #$FE
07:A15A   8   8   ORA #$80
07:A15C   8   8   STA $11
07:A15E   8   8   LDA #$07
07:A160   8   8   JSL $08C690       ; Select detached sequence.
07:A164   8   8   JSL $08C9B8       ; Update shared state.
07:A168   8   8   REP #$20
07:A16A  16   8   STZ $1A
07:A16C  16   8   JSL $08CB42       ; Second draw.
07:A170  16   8   AND #$0007
07:A173  16   8   CLC
07:A174  16   8   STA $1C           ; Upward speed is the low three bits without XBA.
07:A176  16   8   LDA #$0040
07:A179  16   8   STA $1E           ; Gravity is 64.
07:A17B  16   8   SEP #$20
07:A17D   8   8   RTL
```

### 07:A17E

Target still linked.

```asm
; Source    M   X   Instruction       Interpretation
07:A17E   8   8   LDA $34
07:A180   8   8   STA $11
07:A182   8   8   LDA $1F5A
07:A185   8   8   BPL $07:A18B      ; Bit 7 selects an attribute pulse.
07:A187   8   8   LDA #$0E
07:A189   8   8   TRB $11
07:A18B   8   8   JSR $A2D8         ; Follow the moving owner.
07:A18E   8   8   JML $00D834       ; Visibility test.
```

### 07:A192

Detached motion.

```asm
; Source    M   X   Instruction       Interpretation
07:A192   8   8   LDA $00CB
07:A195   8   8   BNE $07:A1D3      ; Wait until the owner finishes reducing $00CB.
07:A197   8   8   JSL $00D919       ; Move and accelerate.
07:A19B   8   8   LDA #$FB
07:A19D   8   8   CMP $1D
07:A19F   8   8   BMI $07:A1A3
07:A1A1   8   8   STA $1D
07:A1A3   8   8   REP #$20
07:A1A5  16   8   LDA #$05B0
07:A1A8  16   8   CMP $08
07:A1AA  16   8   BCS $07:A1D3      ; Require Y strictly above $05B0 numerically.
07:A1AC  16   8   STA $08
07:A1AE  16   8   JSL $08CB42       ; Choose a lateral velocity.
07:A1B2  16   8   AND #$0007
07:A1B5  16   8   XBA
07:A1B6  16   8   CLC
07:A1B7  16   8   ADC #$FC00
07:A1BA  16   8   STA $1A           ; Signed speeds range from -4 to +3 pixels per update.
07:A1BC  16   8   LDA #$0500
07:A1BF  16   8   STA $1C           ; Upward bounce of five pixels per update.
07:A1C1  16   8   SEP #$20
07:A1C3   8   8   LDA #$04
07:A1C5   8   8   STA $02
07:A1C7   8   8   LDA #$34
07:A1C9   8   8   JSL $00851E       ; Impact command.
07:A1CD   8   8   LDA #$10
07:A1CF   8   8   JSL $08DFA9       ; Feedback request.
07:A1D3   8   8   SEP #$20
07:A1D5   8   8   LDA $09CC
07:A1D8   8   8   LSR A
07:A1D9   8   8   BCC $07:A1DF      ; Skip presentation on even counts.
07:A1DB   8   8   JML $00D834       ; Visibility test.
```

### 07:A1DF

Visibility skip.

```asm
; Source    M   X   Instruction       Interpretation
07:A1DF   8   8   RTL               ; Keep slot active.
```

### 07:A1E0

Retirement gate.

```asm
; Source    M   X   Instruction       Interpretation
07:A1E0   8   8   LDA $0E
07:A1E2   8   8   BNE $07:A1E8      ; Keep moving if +$0E is nonzero.
07:A1E4   8   8   JML $00DB5C       ; Otherwise free the record.
```

### 07:A1E8

Subsequent detached motion.

```asm
; Source    M   X   Instruction       Interpretation
07:A1E8   8   8   JSL $00D919       ; Integrate before the parity check.
07:A1EC   8   8   BRA $07:A1D3
```

### 07:A1EE

Opening request.

```asm
; Source    M   X   Instruction       Interpretation
07:A1EE   8   8   JSL $00DA97       ; Search the small pool. Return A8 X16.
```

### 07:A1F2

Create the opening handshake record.

```asm
; Source    M   X   Instruction       Interpretation
07:A1F2   8  16   BNE $07:A20B      ; Failure skips creation. No retry in this path.
07:A1F4   8  16   INC $0000,X
07:A1F7   8  16   LDA #$1D
07:A1F9   8  16   STA $000A,X       ; Use small ID $1D.
07:A1FC   8  16   LDA $18
07:A1FE   8  16   STA $0018,X
07:A201   8  16   REP #$20
07:A203  16  16   TDC
07:A204  16  16   STA $000C,X       ; Link the opening child to the damageable target.
07:A207  16  16   JSL $08E2D4       ; Copy integer coordinates.
07:A20B  16  16   SEP #$30          ; Normalize both widths on either path.
07:A20D   8   8   RTS
```

### 02:E309

Small $1D lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:E309   8   8   LDX $01
02:E30B   8   8   JMP ($E30E,X)     ; Dispatch using mode in bank $02.
```

### 02:E314

Opening child setup.

```asm
; Source    M   X   Instruction       Interpretation
02:E314   8   8   LDA #$02
02:E316   8   8   STA $01           ; Select active mode.
02:E318   8   8   LDA #$04
02:E31A   8   8   STA $12
02:E31C   8   8   LDA #$0A
02:E31E   8   8   STA $16
02:E320   8   8   LDA #$01
02:E322   8   8   JML $08C690       ; Set initial sequence.
```

### 02:E326

Child active.

```asm
; Source    M   X   Instruction       Interpretation
02:E326   8   8   REP #$10
02:E328   8  16   LDX $0C
02:E32A   8  16   LDA $0011,X       ; Copy target attributes.
02:E32D   8  16   STA $11
02:E32F   8  16   SEP #$10
02:E331   8   8   LDX $02
02:E333   8   8   JSR ($E33A,X)     ; Dispatch using the child action.
02:E336   8   8   JML $00D834       ; Use the large draw window.
```

### 02:E33E

Acquire the opening request.

```asm
; Source    M   X   Instruction       Interpretation
02:E33E   8   8   REP #$30
02:E340  16  16   LDX $0C
02:E342  16  16   LDA $0005,X
02:E345  16  16   STA $05           ; Copy target integer X.
02:E347  16  16   LDA $0008,X
02:E34A  16  16   STA $08           ; Copy target Y.
02:E34C  16  16   SEP #$30
02:E34E   8   8   LDA $1F5C
02:E351   8   8   BEQ $02:E357      ; Any nonzero $1F5C moves to action 2.
02:E353   8   8   LDA #$02
02:E355   8   8   STA $02
02:E357   8   8   RTS
```

### 02:E358

Acknowledge the opening.

```asm
; Source    M   X   Instruction       Interpretation
02:E358   8   8   BIT $0F
02:E35A   8   8   BVC $02:E368      ; Sequence bit 6 gates an optional request.
02:E35C   8   8   LDA $001F39
02:E360   8   8   BEQ $02:E368
02:E362   8   8   LDA #$74
02:E364   8   8   JSL $00851E       ; Issue only when the extra condition also passes.
02:E368   8   8   LDA $0F
02:E36A   8   8   BPL $02:E380      ; Wait for bit 7.
02:E36C   8   8   LDA #$04
02:E36E   8   8   STA $01           ; Queue self removal.
02:E370   8   8   LDA #$02
02:E372   8   8   STA $1F5C         ; Set the value 2 required by owner action $16.
02:E375   8   8   REP #$10
02:E377   8  16   LDX $0C
02:E379   8  16   LDA #$04
02:E37B   8  16   STA $0012,X       ; Change target +$12 to 4.
02:E37E   8  16   SEP #$10
02:E380   8   8   JSL $08C673       ; Advance sequence after testing.
02:E384   8   8   RTS
```

### 02:E385

Opening child removal.

```asm
; Source    M   X   Instruction       Interpretation
02:E385   8   8   JML $00DB5C       ; Free without resetting the stage marker.
```

### 80:D1C1

Order of visits in the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; Start at slot $0D18 and set D for each visit.
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Dispatch only occupied records with A8 and X8.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; The pass can change while processing a slot.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by $40 in ascending address order. A child in a lower slot waits for another sweep.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 00:D6E5

Reader for the tracked HP actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D6E5   8  16   LDX $1F1F         ; Use the published 16-bit direct page as slot identity.
00:D6E8   8  16   BEQ $00:D6E4      ; Zero address suppresses tracking.
00:D6EA   8  16   LDA #$18
00:D6EC   8  16   STA $E4
00:D6EE   8  16   STZ $E5
00:D6F0   8  16   LDA #$06
00:D6F2   8  16   STA $E6
00:D6F4   8  16   LDA #$00
00:D6F6   8  16   XBA
00:D6F7   8  16   LDA $1F21         ; Read the even mode byte.
00:D6FA   8  16   TAX
00:D6FB   8  16   JMP ($D6FE,X)     ; Select the local reader via the word table.
```

### 00:D73D

Use the selected actor health byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D73D   8  16   LDY $1F1F         ; Y16 indexes the current HP source.
00:D740   8  16   LDA $0027,Y
00:D743   8  16   ORA #$80
00:D745   8  16   STA $0027,Y       ; Set bit 7 on the selected +$27.
00:D748   8  16   LDY $1F1F         ; Separate entry for tracking mode 2.
00:D74B   8  16   LDA $0027,Y
00:D74E   8  16   BMI $00:D753      ; An update with bit 7 set consumes the low seven bits.
00:D750   8  16   JMP $D7E6         ; Otherwise return.
```

### 00:D753

Read the low seven bits.

```asm
; Source    M   X   Instruction       Interpretation
00:D753   8  16   AND #$7F          ; Use a 7-bit value from the owner or target.
00:D755   8  16   STA $00
```

### 00:8036

Default absolute data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Return to byte widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install bank $06 for subsequent absolute data references.
```

## Sources

- `docs/bosses/X2.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-07a3c4.md`
- `docs/parity/native-code/x2/x2-actor-0f.md`
- `docs/parity/native-code/x2/x2-pool-f653-01.md`
- `docs/parity/native-code/x2/x2-pool-f653-1d.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `tools/parity/test_x2_boss_exceptions.py`

## Open questions

- Clock origin. The fixture creates the six links, four enemy endpoints, sixteen small parts and the opening companion. It supplies a completed introduction, retires the companion through $02:E385 and starts a waiting owner action. The active target $0D98 uses shape $C2BA at (7296,1097). The owner $0D18 has Y=1200 and the camera is (7168,1020). A real buster centered on this target at t0 gives HP $80 from one. Offset +78 misses and HP 24 instead gives $95 with timer 59. $1F5A becomes two after the owner and role $0C have run. The other four roles already reach mode four on t0. $07:944D runs on t1 and hold begins on t2.
- With $09CC=t, release is t62 and the first row override at $07:A3C4 is t82. Twenty accelerating pulses finish at t291 and thirty odd-count pulses follow. The last row load at $00:B1A8 and override both occur at t351. This changes $03A0 in WRAM. The expanding window then acts on fixed-color mirrors. At t365 $1F5A=$C2 and $CB..CD each equal 28. After the 120-visit hold ending at t485 all three return to zero on t513. Starting at Y=1199 adds three motion visits, and Y=688 adds 115 before the first palette interval. The window duration also depends on horizontal center.
- The t0 target still uses source $0D:CD78. It remains linked through the pulse, and selects its detached pose on t365. The packet scans at t365 and t366 are empty. At t367 the ordered writes are $0E:B2BC, $0D:D08E and $0E:B2BC. The zero-busy detach uses 58 random draws covering target, four enemy endpoints and sixteen small parts. Busy $0040=1 instead takes 21 position draws and defers the switches without holding the owner. The subsequent eligible pass takes 58. No ordinary $2A:C0E3, $15:F9E3 or $93A8 registration occurs in this controlled interval.
- At t768 $1F36 and $1FD2 both become one. The owner remains allocated. The isolated stage step chooses phase eight with 480 remaining. Grounded player visits t769 and t770 select $1A/$00 then run $08:B0C2 to $1A/$04. cf0_samples(image, full=True) expands the default sampled group passes to every linked visit. Both runs agree on all reported times, packets, colors and counts. The fixture consumes pending player commands and leaves camera, health and admission controlled. There is no input replay or device simulation. The module lacks this encounter.
- If the small $1D allocation fails there is no replacement acknowledgement in the traced opening path. The two enemy $0F endpoints with signed parameters $02 and $82 separately clear gate bits zero and one. The low-bit branch could stay pending if an endpoint is absent. Actual resource pressure, other writers and the prerequisites for these cases have not been measured.
