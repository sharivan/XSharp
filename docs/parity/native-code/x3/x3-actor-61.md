# X3 — Vile rider creation and pilot handoff

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. None of 559 type 3 placements in the 1,637-record inventory directly specifies $61. Two independently verified producers reach its bank-$05 controller. Stage $09 row 31 places $49 at (2208,640). Its vehicle requests a separate rider with +$0B zero, following a parent pointer until ejection. Stage $0E row 90 places $63 at (5024,640). Its armor rewrites itself as $61 with +$0B two. Both routes reach the same 32 HP pilot, but stage $09 indexes a shorter action table and never takes the random snare choice. Projectile ID $2B belongs to the separate $F8D8 pool.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D = $0D18 + $40*n, n = 0..14 | +$01 | 1 | Mode byte is an even offset. Both subtypes use zero for setup, two for live behavior and four for transition. | `05:A2DB`, `05:A44C`, `05:A4FC`, `05:A572` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$02 | 1 | Rider ejection phase, then pilot setup phase or live action. Equals four while resting. | `05:A387`, `05:A474`, `05:A4A7`, `05:A674`, `05:A733` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$03 | 1 | Live action phase in byte offsets. | `05:A5BB`, `05:A685`, `05:A765`, `05:A7AF` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$05 | 2 | Integer X. The attached rider leaves the preceding fractional byte unchanged. | `05:A33D`, `05:A884` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$08 | 2 | Integer Y. Climbing changes the low byte only before testing the whole word. | `05:A342`, `05:A74E`, `05:A75A` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$0A | 1 | Actor ID. A newly allocated child or an existing armor record becomes $61. | `07:9769`, `05:B010`, `80:DD20` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$0B | 1 | Zero selects the rider, two the pilot. | `07:976C`, `05:A2D2`, `05:A448`, `05:B019` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$11 | 1 | Orientation and display flags. While attached, the parent supplies the masked value. | `05:A351`, `05:A405`, `05:A54F` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$12 | 1 | Draw offset set to six. | `05:A4AB` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$20 | 2 | Descriptor word $EDBB. | `05:A334`, `05:A4C0` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$27 | 1 | Pilot HP and high flag. The fill compares only the low seven bits. | `05:A4CD`, `05:A4F0` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$28 | 1 | Receiver selector. The hit path temporarily selects one. | `05:A31E`, `05:A54B` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$2F | 1 | Airborne marker for jump and climb. | `05:A5FB`, `05:A64C`, `05:A742`, `05:A6F4` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$31 | 2 | Transfer pointer, $F228 during ejection and $F1D7 in pilot setup. | `05:A3F7`, `05:A4C5` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$34 | 1 | Cached parent script selector. Initialized to $FF to force first synchronization. | `05:A32C`, `05:A379` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$36 | 1 | Selector on the vehicle. On the pilot it queues the next action. | `07:9519`, `05:A370`, `05:A66A`, `05:A670` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$37 | 1 | Hit flash countdown set to 60. | `05:A4D3`, `05:A547` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$38 | 1 | Cached base flags. | `05:A324`, `05:A4B5` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$39 | 1 | Reused timer for armor handoff, HP divider, rest or player hold. | `05:AFE4`, `05:A4D1`, `05:A678`, `05:A83F` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$3A | 1 | Signed burst counter during action two and exit phase in mode four. | `05:A69C`, `05:A6CB`, `05:A8A5` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$3B | 1 | Armor phase, later a one-shot latch reset for each attack cycle. | `05:AEF0`, `05:A5EC`, `05:A6B1`, `05:A78D` |
| Actor D = $0D18 + $40*n, n = 0..14 | +$3C | 2 | Parent address stored by the vehicle. Pilot defeat repurposes only the low byte. | `07:9772`, `05:A338`, `05:A56A`, `05:A56E` |
| Projectile child X = $1318 + $40*n, n = 0..7 | +$0A | 1 | Local ID $2B for the projectile pass. | `05:AAB5` |
| Projectile child X = $1318 + $40*n, n = 0..7 | +$0B | 1 | Launch subtype, two, four or six. | `05:AA84`, `05:AA96`, `05:AAA8` |
| Projectile child X = $1318 + $40*n, n = 0..7 | +$3C | 2 | Pilot direct page saved in the child. | `05:AACB` |
| Low WRAM | +$09DD | 2 | Integer player X during capture. | `05:A886` |
| Low WRAM | +$09E0 | 2 | Integer player Y during capture. | `05:A88F` |
| Low WRAM | +$1F1F | 2 | Published pilot record address. | `05:A4C8` |
| Low WRAM | +$1F54 | 3 | Adjacent mode, action and phase mirrors. | `05:A592`, `05:A597`, `05:A59C` |
| Low WRAM | +$1F57 | 1 | Shared armor progress, later the saved pilot receiver. | `05:AFCC`, `05:A49A` |
| Long WRAM bank $7F | +$CD91 | 1 | Pursuit trigger reset on pilot entry. | `05:A49F`, `05:A70C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAF1` | `EC FC` | `80` | `80:FCEC` | `80:DD24` | Byte offset $C2. Shared rider and pilot bridge. |
| `80:FAC1` | `74 FC` | `80` | `80:FC74` | `80:DD24` | Byte offset $92. Fortress vehicle bridge. |
| `80:FAF5` | `F6 FC` | `80` | `80:FCF6` | `80:DD24` | Byte offset $C6. Doppler armor bridge. |
| `07:9479` | `A7 94` | `07` | `07:94A7` | `07:9476` | Byte offset $00. Vehicle setup dispatch. |
| `07:94AC` | `B2 94` | `07` | `07:94B2` | `07:94A9` | Byte offset $00. Enter vehicle setup. |
| `07:94AE` | `CC 94` | `07` | `07:94CC` | `07:94A9` | Byte offset $02. Vehicle load guard. |
| `07:94B0` | `1F 95` | `07` | `07:951F` | `07:94A9` | Byte offset $04. External continuation in program bank $07. |
| `05:AB39` | `F0 AE` | `05` | `05:AEF0` | `05:AB32` | Byte offset $04. Armor dismantling dispatch. |
| `05:AEF5` | `FF AE` | `05` | `05:AEFF` | `05:AEF2` | Byte offset $00. External continuation in program bank $05. |
| `05:AEF7` | `56 AF` | `05` | `05:AF56` | `05:AEF2` | Byte offset $02. External continuation in program bank $05. |
| `05:AEF9` | `87 AF` | `05` | `05:AF87` | `05:AEF2` | Byte offset $04. External continuation in program bank $05. |
| `05:AEFB` | `D9 AF` | `05` | `05:AFD9` | `05:AEF2` | Byte offset $06. Check for both completion flags. |
| `05:AEFD` | `F6 AF` | `05` | `05:AFF6` | `05:AEF2` | Byte offset $08. Convert armor to pilot in the same record. |
| `05:A2D7` | `DB A2` | `05` | `05:A2DB` | `05:A2D4` | Byte offset $00. Dispatch the rider by mode. |
| `05:A2D9` | `4C A4` | `05` | `05:A44C` | `05:A2D4` | Byte offset $02. Pilot mode dispatch. |
| `05:A2E0` | `08 A3` | `05` | `05:A308` | `05:A2DD` | Byte offset $00. Initialize the attached rider. |
| `05:A2E2` | `36 A3` | `05` | `05:A336` | `05:A2DD` | Byte offset $02. Follow integer coordinates and detect parent defeat. |
| `05:A2E4` | `87 A3` | `05` | `05:A387` | `05:A2DD` | Byte offset $04. Dispatch six ejection phases. |
| `05:A2E6` | `EC A2` | `05` | `05:A2EC` | `05:A2DD` | Byte offset $06. Process a field response then follow the vehicle. |
| `05:A2E8` | `FA A2` | `05` | `05:A2FA` | `05:A2DD` | Byte offset $08. Resume attached mode. |
| `05:A2EA` | `00 A3` | `05` | `05:A300` | `05:A2DD` | Byte offset $0A. Alternate response entry. |
| `05:A38C` | `98 A3` | `05` | `05:A398` | `05:A389` | Byte offset $00. Choose motion away from the player. |
| `05:A38E` | `C3 A3` | `05` | `05:A3C3` | `05:A389` | Byte offset $02. Resolve the airborne rider. |
| `05:A390` | `DE A3` | `05` | `05:A3DE` | `05:A389` | Byte offset $04. Wait for landing completion. |
| `05:A392` | `F2 A3` | `05` | `05:A3F2` | `05:A389` | Byte offset $06. Switch the rider resource state. |
| `05:A394` | `26 A4` | `05` | `05:A426` | `05:A389` | Byte offset $08. Schedule the pilot transfer. |
| `05:A396` | `3B A4` | `05` | `05:A43B` | `05:A389` | Byte offset $0A. Change subtype after transfer. |
| `05:A451` | `74 A4` | `05` | `05:A474` | `05:A44E` | Byte offset $00. Pilot setup. |
| `05:A453` | `12 A5` | `05` | `05:A512` | `05:A44E` | Byte offset $02. Run the stage nine actions. |
| `05:A455` | `95 A8` | `05` | `05:A895` | `05:A44E` | Byte offset $04. Special stage nine defeat. |
| `05:A457` | `5D A4` | `05` | `05:A45D` | `05:A44E` | Byte offset $06. Delay the common field response. |
| `05:A459` | `67 A4` | `05` | `05:A467` | `05:A44E` | Byte offset $08. Restore battle mode. |
| `05:A45B` | `6D A4` | `05` | `05:A46D` | `05:A44E` | Byte offset $0A. Apply another response. |
| `05:A479` | `7D A4` | `05` | `05:A47D` | `05:A476` | Byte offset $00. Guard stage nine setup. |
| `05:A47B` | `DD A4` | `05` | `05:A4DD` | `05:A476` | Byte offset $02. Advance HP on alternate visits. |
| `05:A5AB` | `BB A5` | `05` | `05:A5BB` | `05:A523` | Byte offset $00. Jump attack dispatch. |
| `05:A5AD` | `85 A6` | `05` | `05:A685` | `05:A523` | Byte offset $02. Burst dispatch. |
| `05:A5AF` | `2D A7` | `05` | `05:A72D` | `05:A523` | Byte offset $04. Consume the delay. |
| `05:A5B1` | `BB A5` | `05` | `05:A5BB` | `05:A52A` | Byte offset $00. Jump attack dispatch. |
| `05:A5B3` | `85 A6` | `05` | `05:A685` | `05:A52A` | Byte offset $02. Burst dispatch. |
| `05:A5B5` | `2D A7` | `05` | `05:A72D` | `05:A52A` | Byte offset $04. Consume the delay. |
| `05:A5B7` | `65 A7` | `05` | `05:A765` | `05:A52A` | Byte offset $06. Snare dispatch. |
| `05:A5B9` | `AF A7` | `05` | `05:A7AF` | `05:A52A` | Byte offset $08. Pursuit dispatch. |
| `05:A5C0` | `CA A5` | `05` | `05:A5CA` | `05:A5BD` | Byte offset $00. Prepare the jump. |
| `05:A5C2` | `F5 A5` | `05` | `05:A5F5` | `05:A5BD` | Byte offset $02. Hold until launch. |
| `05:A5C4` | `08 A6` | `05` | `05:A608` | `05:A5BD` | Byte offset $04. Fire during the jump. |
| `05:A5C6` | `32 A6` | `05` | `05:A632` | `05:A5BD` | Byte offset $06. Descend after firing. |
| `05:A5C8` | `55 A6` | `05` | `05:A655` | `05:A5BD` | Byte offset $08. Choose after landing. |
| `05:A68A` | `38 A7` | `05` | `05:A738` | `05:A687` | Byte offset $00. Start climbing. |
| `05:A68C` | `4A A7` | `05` | `05:A74A` | `05:A687` | Byte offset $02. Rise two low-byte steps. |
| `05:A68E` | `96 A6` | `05` | `05:A696` | `05:A687` | Byte offset $04. Arm the burst. |
| `05:A690` | `A7 A6` | `05` | `05:A6A7` | `05:A687` | Byte offset $06. Emit up to six burst projectiles. |
| `05:A692` | `E2 A6` | `05` | `05:A6E2` | `05:A687` | Byte offset $08. Common fall. |
| `05:A694` | `FD A6` | `05` | `05:A6FD` | `05:A687` | Byte offset $0A. Decide whether to pursue. |
| `05:A76A` | `38 A7` | `05` | `05:A738` | `05:A767` | Byte offset $00. Start climbing. |
| `05:A76C` | `4A A7` | `05` | `05:A74A` | `05:A767` | Byte offset $02. Rise two low-byte steps. |
| `05:A76E` | `76 A7` | `05` | `05:A776` | `05:A767` | Byte offset $04. Begin the snare. |
| `05:A770` | `83 A7` | `05` | `05:A783` | `05:A767` | Byte offset $06. Attempt one snare. |
| `05:A772` | `E2 A6` | `05` | `05:A6E2` | `05:A767` | Byte offset $08. Common fall. |
| `05:A774` | `FD A6` | `05` | `05:A6FD` | `05:A767` | Byte offset $0A. Decide whether to pursue. |
| `05:A7B4` | `BC A7` | `05` | `05:A7BC` | `05:A7B1` | Byte offset $00. Choose pursuit direction. |
| `05:A7B6` | `DB A7` | `05` | `05:A7DB` | `05:A7B1` | Byte offset $02. Rush and test capture. |
| `05:A7B8` | `1F A8` | `05` | `05:A81F` | `05:A7B1` | Byte offset $04. Begin the hold. |
| `05:A7BA` | `42 A8` | `05` | `05:A842` | `05:A7B1` | Byte offset $06. Maintain the hold. |
| `05:A8AA` | `C6 A8` | `05` | `05:A8C6` | `05:A8A2` | Byte offset $00. External continuation in program bank $05. |
| `05:A8AC` | `0C A9` | `05` | `05:A90C` | `05:A8A2` | Byte offset $02. External continuation in program bank $05. |
| `05:A8AE` | `18 A9` | `05` | `05:A918` | `05:A8A2` | Byte offset $04. External continuation in program bank $05. |
| `05:A8B0` | `B2 A9` | `05` | `05:A9B2` | `05:A8A2` | Byte offset $06. External continuation in program bank $05. |
| `05:A8B2` | `CB A9` | `05` | `05:A9CB` | `05:A8A2` | Byte offset $08. External continuation in program bank $05. |
| `05:A8B4` | `06 AA` | `05` | `05:AA06` | `05:A8A2` | Byte offset $0A. External continuation in program bank $05. |
| `05:A8B6` | `23 AA` | `05` | `05:AA23` | `05:A8A2` | Byte offset $0C. External continuation in program bank $05. |
| `05:A8B8` | `C6 A8` | `05` | `05:A8C6` | `05:A8A7` | Byte offset $00. External continuation in program bank $05. |
| `05:A8BA` | `22 A9` | `05` | `05:A922` | `05:A8A7` | Byte offset $02. External continuation in program bank $05. |
| `05:A8BC` | `38 A9` | `05` | `05:A938` | `05:A8A7` | Byte offset $04. External continuation in program bank $05. |
| `05:A8BE` | `53 A9` | `05` | `05:A953` | `05:A8A7` | Byte offset $06. External continuation in program bank $05. |
| `05:A8C0` | `70 A9` | `05` | `05:A970` | `05:A8A7` | Byte offset $08. External continuation in program bank $05. |
| `05:A8C2` | `8A A9` | `05` | `05:A98A` | `05:A8A7` | Byte offset $0A. External continuation in program bank $05. |
| `05:A8C4` | `23 AA` | `05` | `05:AA23` | `05:A8A7` | Byte offset $0C. External continuation in program bank $05. |
| `80:F92E` | `10 FA` | `80` | `80:FA10` | `80:DCBD` | Byte offset $56. Projectile bridge. |
| `39:AE3B` | `43 AE` | `39` | `39:AE43` | `39:AE38` | Byte offset $00. External continuation in program bank $39. |
| `39:AE3D` | `00 AF` | `39` | `39:AF00` | `39:AE38` | Byte offset $02. External continuation in program bank $39. |
| `39:AE3F` | `92 B0` | `39` | `39:B092` | `39:AE38` | Byte offset $04. External continuation in program bank $39. |
| `39:AE41` | `1F B1` | `39` | `39:B11F` | `39:AE38` | Byte offset $06. External continuation in program bank $39. |
| `80:FCED` | `D2 A2 05` | encoded | `05:A2D2` | `80:FCEC` | Call the $61 entry in bank $05. |
| `80:FC75` | `74 94 07` | encoded | `07:9474` | `80:FC74` | Enter event $49 from the same actor table. |
| `07:94B3` | `5C E1 02` | encoded | `02:E15C` | `07:94B2` | Initialize the actor record. |
| `07:94C9` | `CA D1 04` | encoded | `04:D1CA` | `07:94C8` | Enter the player lock service. |
| `07:9515` | `5C 97` | `07` | `07:975C` | `07:9514` | Attempt rider creation without a retry branch. |
| `07:951C` | `67 B9 04` | encoded | `04:B967` | `07:951B` | Initialize the vehicle script. |
| `07:975F` | `A7 D8 02` | encoded | `02:D8A7` | `07:975E` | $02:D8A7 tests zero first words at $0D18 through $1098 in steps of $40. It returns M8 X16 with Z set for a free slot. |
| `80:FCF7` | `30 AB 05` | encoded | `05:AB30` | `80:FCF6` | Enter the type 3 $63 controller. |
| `05:AFD5` | `67 B9 04` | encoded | `04:B967` | `05:AFD4` | Initialize selector zero. |
| `05:AFEB` | `36 D6 02` | encoded | `02:D636` | `05:AFEA` | Submit and return before the countdown begins. |
| `05:AFEF` | `FD E1 02` | encoded | `02:E1FD` | `05:AFEE` | Run the progress helper. |
| `05:AFF3` | `36 D6 02` | encoded | `02:D636` | `05:AFF2` | Submit the armor. |
| `05:B003` | `4A 80 01` | encoded | `01:804A` | `05:B002` | Call the shared service with 16-bit indices. |
| `05:B00B` | `BC 84 00` | encoded | `00:84BC` | `05:B00A` | Issue the transition command. |
| `05:B028` | `36 D6 02` | encoded | `02:D636` | `05:B027` | Submit and return. The next dispatch uses the $61 bridge. |
| `05:A2F5` | `3F DB 02` | encoded | `02:DB3F` | `05:A2F4` | Run the shared field service. |
| `05:A301` | `FE DD 02` | encoded | `02:DDFE` | `05:A300` | Run the boss response variant. |
| `05:A305` | `36 A3 05` | encoded | `05:A336` | `05:A304` | Jump to the ordinary synchronization pass. |
| `05:A327` | `3F E1 02` | encoded | `02:E13F` | `05:A326` | Face the player. |
| `05:A365` | `BF D4 04` | encoded | `04:D4BF` | `05:A364` | Clear active weapon records and reset player attack state. This entry preserves $1F45 and returns M8 X8. |
| `05:A36B` | `67 B9 04` | encoded | `04:B967` | `05:A36A` | Select $11 before this pass advances the script. |
| `05:A37C` | `67 B9 04` | encoded | `04:B967` | `05:A37B` | Initialize only on change. |
| `05:A380` | `36 D6 02` | encoded | `02:D636` | `05:A37F` | Submit the synchronized position. |
| `05:A384` | `4A B9 04` | encoded | `04:B94A` | `05:A383` | Advance its current animation. |
| `05:A399` | `3F E1 02` | encoded | `02:E13F` | `05:A398` | Resolve current facing from integer X. |
| `05:A3BD` | `67 B9 04` | encoded | `04:B967` | `05:A3BC` | Restart selector $11. |
| `05:A3C1` | `EA A3` | `05` | `05:A3EA` | `05:A3C0` | Submit and advance without integrating on launch. |
| `05:A3C4` | `F8 D6 02` | encoded | `02:D6F8` | `05:A3C3` | Apply acceleration and integrate 16.8 position. |
| `05:A3C8` | `F7 C0 04` | encoded | `04:C0F7` | `05:A3C7` | Resolve terrain. |
| `05:A3D8` | `67 B9 04` | encoded | `04:B967` | `05:A3D7` | Initialize selector $12. |
| `05:A3DC` | `EA A3` | `05` | `05:A3EA` | `05:A3DB` | Submit and advance. |
| `05:A3E7` | `36 D6 02` | encoded | `02:D636` | `05:A3E6` | Submit without advancing again. |
| `05:A3EB` | `36 D6 02` | encoded | `02:D636` | `05:A3EA` | Submit the current record. |
| `05:A3EF` | `4A B9 04` | encoded | `04:B94A` | `05:A3EE` | Advance its animation. |
| `05:A40E` | `67 B9 04` | encoded | `04:B967` | `05:A40D` | Initialize selector zero. |
| `05:A412` | `36 D6 02` | encoded | `02:D636` | `05:A411` | Submit once. |
| `05:A416` | `4A B9 04` | encoded | `04:B94A` | `05:A415` | Advance before updating the transfer state. |
| `05:A41A` | `A2 BC 04` | encoded | `04:BCA2` | `05:A419` | Process the new frame. |
| `05:A434` | `DC B1 00` | encoded | `00:B1DC` | `05:A433` | Schedule the transfer task. |
| `05:A438` | `36 D6 02` | encoded | `02:D636` | `05:A437` | Submit while waiting. |
| `05:A464` | `3F DB 02` | encoded | `02:DB3F` | `05:A463` | Continue in the field service. |
| `05:A46E` | `FE DD 02` | encoded | `02:DDFE` | `05:A46D` | Enter the boss response helper. |
| `05:A472` | `12 A5` | `05` | `05:A512` | `05:A471` | Proceed with battle. |
| `05:A48B` | `84 BB 03` | encoded | `03:BB84` | `05:A48A` | Invoke the stage-specific service. |
| `05:A495` | `5C E1 02` | encoded | `02:E15C` | `05:A494` | Read ID record at $06:E28E plus 5 * (ID - 1). $06:E46E supplies assembly $77, byte $74, contact four, HP 32 and receiver $1C. |
| `05:A4B8` | `3F E1 02` | encoded | `02:E13F` | `05:A4B7` | Face the player. |
| `05:A4D8` | `67 B9 04` | encoded | `04:B967` | `05:A4D7` | Initialize selector zero. |
| `05:A4F5` | `2B 80 01` | encoded | `01:802B` | `05:A4F4` | Send the control command. |
| `05:A503` | `EF D1 04` | encoded | `04:D1EF` | `05:A502` | Release player lock. |
| `05:A507` | `36 D6 02` | encoded | `02:D636` | `05:A506` | Submit the pilot. |
| `05:A50B` | `4A B9 04` | encoded | `04:B94A` | `05:A50A` | Advance its script. |
| `05:A50F` | `A2 BC 04` | encoded | `04:BCA2` | `05:A50E` | Continue to the transfer service. |
| `05:A513` | `D5 D8 04` | encoded | `04:D8D5` | `05:A512` | Check player HP. |
| `05:A517` | `64 DF 02` | encoded | `02:DF64` | `05:A516` | Tick the flash and restore receiver from $1F57 on expiration. |
| `05:A52E` | `74 CB 04` | encoded | `04:CB74` | `05:A52D` | Scan weapons after the action handler. |
| `05:A53A` | `31 CB 04` | encoded | `04:CB31` | `05:A539` | Resolve contact on the ordinary path. |
| `05:A542` | `00 80 01` | encoded | `01:8000` | `05:A541` | Send the hit command. |
| `05:A589` | `6D 85 00` | encoded | `00:856D` | `05:A588` | Issue the transition command. |
| `05:A58D` | `CA D1 04` | encoded | `04:D1CA` | `05:A58C` | Lock the player. |
| `05:A5A0` | `36 D6 02` | encoded | `02:D636` | `05:A59F` | Submit. |
| `05:A5A4` | `4A B9 04` | encoded | `04:B94A` | `05:A5A3` | Advance. |
| `05:A5A8` | `A2 BC 04` | encoded | `04:BCA2` | `05:A5A7` | Update the transfer. |
| `05:A5CB` | `3F E1 02` | encoded | `02:E13F` | `05:A5CA` | Turn to face the player. |
| `05:A5F1` | `67 B9 04` | encoded | `04:B967` | `05:A5F0` | Start selector two. |
| `05:A604` | `67 B9 04` | encoded | `04:B967` | `05:A603` | Begin selector three. |
| `05:A609` | `F8 D6 02` | encoded | `02:D6F8` | `05:A608` | Integrate. |
| `05:A60D` | `F7 C0 04` | encoded | `04:C0F7` | `05:A60C` | Resolve terrain. |
| `05:A623` | `77 AA` | `05` | `05:AA77` | `05:A622` | Attempt one subtype two projectile. |
| `05:A628` | `67 B9 04` | encoded | `04:B967` | `05:A627` | Start selector four. |
| `05:A62E` | `2B 80 01` | encoded | `01:802B` | `05:A62D` | Issue the attack command. |
| `05:A633` | `F8 D6 02` | encoded | `02:D6F8` | `05:A632` | Integrate. |
| `05:A637` | `F7 C0 04` | encoded | `04:C0F7` | `05:A636` | Resolve terrain. |
| `05:A651` | `67 B9 04` | encoded | `04:B967` | `05:A650` | Start landing selector eight. |
| `05:A661` | `35 BE 04` | encoded | `04:BE35` | `05:A660` | Sample the generator. |
| `05:A67B` | `3F E1 02` | encoded | `02:E13F` | `05:A67A` | Turn to the player. |
| `05:A681` | `67 B9 04` | encoded | `04:B967` | `05:A680` | Resume selector zero. |
| `05:A6A3` | `67 B9 04` | encoded | `04:B967` | `05:A6A2` | Initialize selector seven. |
| `05:A6B4` | `89 AA` | `05` | `05:AA89` | `05:A6B3` | Attempt a subtype four projectile. |
| `05:A6B7` | `37 AA` | `05` | `05:AA37` | `05:A6B6` | Request the companion effect. |
| `05:A6BC` | `2B 80 01` | encoded | `01:802B` | `05:A6BB` | Send a control command. |
| `05:A6C6` | `67 B9 04` | encoded | `04:B967` | `05:A6C5` | Restart selector seven and clear the latch. |
| `05:A6DE` | `67 B9 04` | encoded | `04:B967` | `05:A6DD` | Start the fall script. |
| `05:A6E3` | `F8 D6 02` | encoded | `02:D6F8` | `05:A6E2` | Integrate. |
| `05:A6E7` | `F7 C0 04` | encoded | `04:C0F7` | `05:A6E6` | Resolve terrain. |
| `05:A6F9` | `67 B9 04` | encoded | `04:B967` | `05:A6F8` | Begin landing. |
| `05:A702` | `3F E1 02` | encoded | `02:E13F` | `05:A701` | Face the player. |
| `05:A729` | `67 B9 04` | encoded | `04:B967` | `05:A728` | Start selector zero. |
| `05:A739` | `3F E1 02` | encoded | `02:E13F` | `05:A738` | Resolve facing. |
| `05:A747` | `67 B9 04` | encoded | `04:B967` | `05:A746` | Start selector five and immediately test it. |
| `05:A77F` | `67 B9 04` | encoded | `04:B967` | `05:A77E` | Initialize selector six. |
| `05:A790` | `9B AA` | `05` | `05:AA9B` | `05:A78F` | Launch subtype six. |
| `05:A795` | `2B 80 01` | encoded | `01:802B` | `05:A794` | Send the control command. |
| `05:A7AB` | `67 B9 04` | encoded | `04:B967` | `05:A7AA` | Initialize selector two. |
| `05:A7BD` | `3F E1 02` | encoded | `02:E13F` | `05:A7BC` | Face the player. |
| `05:A7D7` | `67 B9 04` | encoded | `04:B967` | `05:A7D6` | Initialize selector nine. |
| `05:A7DC` | `52 AA` | `05` | `05:AA52` | `05:A7DB` | Request a trail every fourth clock tick. |
| `05:A7DF` | `F3 D7 02` | encoded | `02:D7F3` | `05:A7DE` | Move only X. |
| `05:A7E3` | `F7 C0 04` | encoded | `04:C0F7` | `05:A7E2` | Resolve terrain. |
| `05:A7EF` | `99 DA 02` | encoded | `02:DA99` | `05:A7EE` | Test integer player X minus pilot X in [-32,32). |
| `05:A7F7` | `B8 DA 02` | encoded | `02:DAB8` | `05:A7F6` | Test integer Y delta in [-24,24). |
| `05:A808` | `67 B9 04` | encoded | `04:B967` | `05:A807` | Start selector ten. |
| `05:A81B` | `67 B9 04` | encoded | `04:B967` | `05:A81A` | Start selector zero. |
| `05:A82B` | `EF D1 04` | encoded | `04:D1EF` | `05:A82A` | Release the player. |
| `05:A82F` | `73 A8` | `05` | `05:A873` | `05:A82E` | Set player position. |
| `05:A832` | `34 D0 04` | encoded | `04:D034` | `05:A831` | Capture the player. |
| `05:A836` | `6A CD 04` | encoded | `04:CD6A` | `05:A835` | Apply the first hit. |
| `05:A847` | `73 A8` | `05` | `05:A873` | `05:A846` | Reposition the player before decrement. |
| `05:A84E` | `6A CD 04` | encoded | `04:CD6A` | `05:A84D` | Apply a second hit. |
| `05:A852` | `C0 D0 04` | encoded | `04:D0C0` | `05:A851` | Release the player. |
| `05:A858` | `67 B9 04` | encoded | `04:B967` | `05:A857` | Start selector eleven. |
| `05:A86F` | `67 B9 04` | encoded | `04:B967` | `05:A86E` | Resume selector zero. |
| `05:AA7A` | `DE D8 02` | encoded | `02:D8DE` | `05:AA79` | Search eight $40-byte slots from $1318 to $14D8. |
| `05:AA80` | `AE AA` | `05` | `05:AAAE` | `05:AA7F` | Fill the common child fields. |
| `05:AA8C` | `DE D8 02` | encoded | `02:D8DE` | `05:AA8B` | Try the same allocator. |
| `05:AA92` | `AE AA` | `05` | `05:AAAE` | `05:AA91` | Fill common fields. |
| `05:AA9E` | `DE D8 02` | encoded | `02:D8DE` | `05:AA9D` | Try the same allocator. |
| `05:AAA4` | `AE AA` | `05` | `05:AAAE` | `05:AAA3` | Fill common fields. |
| `80:FA11` | `36 AE 39` | encoded | `39:AE36` | `80:FA10` | Enter the projectile controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Dispatch the enemy ID

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; The regular pass sets D to $0D18 plus $40 per slot and narrows both registers.
80:DD22   8   8   ASL A             ; Double the ID byte.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Index the program-bank directory at $FA2F. The inventory uses bank $80, the LoROM alias of bank zero.
```

### 80:FCEC

Shared rider and pilot bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCEC   8   8   JSL $05A2D2       ; Call the $61 entry in bank $05.
80:FCF0   8   8   RTS               ; Return to the actor loop.
```

### 80:FC74

Fortress vehicle bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FC74   8   8   JSL $079474       ; Enter event $49 from the same actor table.
80:FC78   8   8   RTS
```

### 07:9474

Vehicle mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:9474   8   8   LDX $01
07:9476   8   8   JMP ($9479,X)     ; Mode zero enters placement initialization.
```

### 07:94A7

Vehicle setup dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:94A7   8   8   LDX $02
07:94A9   8   8   JMP ($94AC,X)     ; The second word waits for the transfer before creating the rider.
```

### 07:94B2

Enter vehicle setup

```asm
; Source    M   X   Instruction       Interpretation
07:94B2   8   8   JSL $02E15C       ; Initialize the actor record.
07:94B6   8   8   LDA $28
07:94B8   8   8   STA $1F57         ; Save its receiver.
07:94BB   8   8   LDA #$02
07:94BD   8   8   STA $02           ; Advance the setup phase.
07:94BF   8   8   STZ $01           ; Retain mode zero.
07:94C1   8   8   STZ $03
07:94C3   8   8   LDA #$01
07:94C5   8   8   TSB $1F5F         ; Mark the encounter active.
07:94C8   8   8   JML $04D1CA       ; Enter the player lock service.
```

### 07:94CC

Vehicle load guard

```asm
; Source    M   X   Instruction       Interpretation
07:94CC   8   8   LDA $0040
07:94CF   8   8   BEQ $07:94D2      ; Wait until the task byte clears.
07:94D1   8   8   RTL
```

### 07:94D2

Prepare the vehicle and request the rider once

```asm
; Source    M   X   Instruction       Interpretation
07:94D2   8   8   STZ $27
07:94D4   8   8   STZ $18
07:94D6   8   8   STZ $37
07:94D8   8   8   LDA #$06
07:94DA   8   8   STA $12           ; Set draw offset six.
07:94DC   8   8   LDA #$2D
07:94DE   8   8   STA $38
07:94E0   8   8   STA $11
07:94E2   8   8   REP #$21
07:94E4  16   8   LDA #$00C0
07:94E7  16   8   ADC $1E5D
07:94EA  16   8   STA $05           ; Write camera left plus 192.
07:94EC  16   8   LDA #$00A0
07:94EF  16   8   CLC
07:94F0  16   8   ADC $1E60
07:94F3  16   8   STA $1E           ; Store camera top plus 160 as the arrival target.
07:94F5  16   8   STZ $08
07:94F7  16   8   LDA #$0020
07:94FA  16   8   STA $1C
07:94FC  16   8   LDA #$00F0
07:94FF  16   8   STA $1A
07:9501  16   8   LDA #$EA79
07:9504  16   8   STA $20           ; Select the vehicle descriptor.
07:9506  16   8   TDC
07:9507  16   8   STA $1F1F         ; Publish the vehicle address.
07:950A  16   8   SEP #$20
07:950C   8   8   LDA #$04
07:950E   8   8   STA $02           ; Advance beyond this setup before allocation.
07:9510   8   8   LDA #$1E
07:9512   8   8   STA $39           ; Start a 30-visit counter.
07:9514   8   8   JSR $975C         ; Attempt rider creation without a retry branch.
07:9517   8   8   LDA #$00
07:9519   8   8   STA $36           ; Publish parent selector zero on either outcome.
07:951B   8   8   JML $04B967       ; Initialize the vehicle script.
```

### 07:975C

Allocate a separate rider

```asm
; Source    M   X   Instruction       Interpretation
07:975C   8   8   REP #$10
07:975E   8  16   JSL $02D8A7       ; $02:D8A7 tests zero first words at $0D18 through $1098 in steps of $40. It returns M8 X16 with Z set for a free slot.
07:9762   8  16   BNE $07:9775      ; Exhaustion skips every child write.
07:9764   8  16   INC $0000,X       ; Activate the new record.
07:9767   8  16   LDA #$61
07:9769   8  16   STA $000A,X       ; Set child ID $61.
07:976C   8  16   STZ $000B,X       ; Set rider selector zero.
07:976F   8  16   REP #$20
07:9771  16  16   TDC
07:9772  16  16   STA $003C,X       ; Save the parent direct page in child +$3C.
07:9775  16  16   SEP #$30          ; SEP #$30 joins M16 X16 success and M8 X16 failure.
07:9777   8   8   RTS
```

### 80:FCF6

Doppler armor bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCF6   8   8   JSL $05AB30       ; Enter the type 3 $63 controller.
80:FCFA   8   8   RTS
```

### 05:AB30

Armor mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:AB30   8   8   LDX $01
05:AB32   8   8   JMP ($AB35,X)     ; Mode four enters the dismantling phases.
```

### 05:AEF0

Armor dismantling dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:AEF0   8   8   LDX $3B
05:AEF2   8   8   JMP ($AEF5,X)     ; Index the five words at $AEF5 with +$3B. Offsets six and eight lead to the final guard and conversion.
```

### 05:AFC4

Prepare conversion

```asm
; Source    M   X   Instruction       Interpretation
05:AFC4   8   8   LDA #$77
05:AFC6   8   8   STA $16           ; Switch to assembly $77.
05:AFC8   8   8   LDA #$06
05:AFCA   8   8   STA $3B           ; Select dismantling offset six.
05:AFCC   8   8   STZ $1F57         ; Reset the shared progress byte.
05:AFCF   8   8   LDA #$00
05:AFD1   8   8   STA $1F58
05:AFD4   8   8   JSL $04B967       ; Initialize selector zero.
05:AFD8   8   8   RTL
```

### 05:AFD9

Check for both completion flags

```asm
; Source    M   X   Instruction       Interpretation
05:AFD9   8   8   LDA $1F57
05:AFDC   8   8   AND #$03
05:AFDE   8   8   CMP #$03
05:AFE0   8   8   BNE $05:AFEE      ; Until both low bits are set run the waiting helper.
05:AFE2   8   8   LDA #$1E
05:AFE4   8   8   STA $39           ; Seed 30.
05:AFE6   8   8   LDA #$08
05:AFE8   8   8   STA $3B           ; Select offset eight.
05:AFEA   8   8   JML $02D636       ; Submit and return before the countdown begins.
```

### 05:AFEE

Continue waiting

```asm
; Source    M   X   Instruction       Interpretation
05:AFEE   8   8   JSL $02E1FD       ; Run the progress helper.
05:AFF2   8   8   JML $02D636       ; Submit the armor.
```

### 05:AFF6

Convert armor to pilot in the same record

```asm
; Source    M   X   Instruction       Interpretation
05:AFF6   8   8   DEC $39
05:AFF8   8   8   BNE $05:B027      ; Keep submitting until the count reaches zero.
05:AFFA   8   8   REP #$10
05:AFFC   8  16   LDX #$00A0
05:AFFF   8  16   LDY #$001C
05:B002   8  16   JSL $01804A       ; Call the shared service with 16-bit indices.
05:B006   8  16   SEP #$10
05:B008   8   8   LDA #$22
05:B00A   8   8   JSL $0084BC       ; Issue the transition command.
05:B00E   8   8   LDA #$61
05:B010   8   8   STA $0A           ; Rewrite +$0A with $61, with no new allocation.
05:B012   8   8   LDA #$80
05:B014   8   8   TRB $1F5F         ; Clear bit 7 of the encounter flags.
05:B017   8   8   LDA #$02
05:B019   8   8   STA $0B           ; Enter directly as subtype two.
05:B01B   8   8   STZ $01           ; Clear all three mode and action bytes.
05:B01D   8   8   STZ $02
05:B01F   8   8   STZ $03
05:B021   8   8   STZ $1F54         ; Clear both shared action mirrors.
05:B024   8   8   STZ $1F55
05:B027   8   8   JML $02D636       ; Submit and return. The next dispatch uses the $61 bridge.
```

### 05:A2D2

Choose rider or pilot by subtype

```asm
; Source    M   X   Instruction       Interpretation
05:A2D2   8   8   LDX $0B           ; Load the unscaled byte selector.
05:A2D4   8   8   JMP ($A2D7,X)     ; Only offsets zero and two are established. The indexed jump performs no bounds check.
```

### 05:A2DB

Dispatch the rider by mode

```asm
; Source    M   X   Instruction       Interpretation
05:A2DB   8   8   LDX $01
05:A2DD   8   8   JMP ($A2E0,X)     ; Six program-bank words select the attached and ejected states.
```

### 05:A2EC

Process a field response then follow the vehicle

```asm
; Source    M   X   Instruction       Interpretation
05:A2EC   8   8   LDA $33
05:A2EE   8   8   BMI $05:A2F4      ; Negative skips the delay.
05:A2F0   8   8   DEC $30
05:A2F2   8   8   BNE $05:A304      ; Nonzero delay goes directly to synchronization.
05:A2F4   8   8   JSL $02DB3F       ; Run the shared field service.
05:A2F8   8   8   BRA $05:A304      ; Rejoin the attached pass.
```

### 05:A2FA

Resume attached mode

```asm
; Source    M   X   Instruction       Interpretation
05:A2FA   8   8   LDA #$02
05:A2FC   8   8   STA $01           ; Select mode two.
05:A2FE   8   8   BRA $05:A304      ; Synchronize immediately.
```

### 05:A300

Alternate response entry

```asm
; Source    M   X   Instruction       Interpretation
05:A300   8   8   JSL $02DDFE       ; Run the boss response variant.
05:A304   8   8   JML $05A336       ; Jump to the ordinary synchronization pass.
```

### 05:A308

Initialize the attached rider

```asm
; Source    M   X   Instruction       Interpretation
05:A308   8   8   LDA #$06
05:A30A   8   8   STA $12
05:A30C   8   8   LDA #$04
05:A30E   8   8   STA $26           ; Contact four.
05:A310   8   8   LDA #$75
05:A312   8   8   STA $16           ; Set rider assembly $75.
05:A314   8   8   LDA #$80
05:A316   8   8   STA $18
05:A318   8   8   LDA #$02
05:A31A   8   8   STA $01           ; Select attached mode two.
05:A31C   8   8   LDA #$01
05:A31E   8   8   STA $28           ; Initialize receiver one.
05:A320   8   8   LDA #$29
05:A322   8   8   STA $11
05:A324   8   8   STA $38           ; Cache the base flags.
05:A326   8   8   JSL $02E13F       ; Face the player.
05:A32A   8   8   LDA #$FF
05:A32C   8   8   STA $34           ; Invalidate the cached parent selector with $FF.
05:A32E   8   8   LDA #$BB
05:A330   8   8   STA $20
05:A332   8   8   LDA #$ED
05:A334   8   8   STA $21           ; Complete descriptor $EDBB in the normal data bank $06. Fall through to synchronization.
```

### 05:A336

Follow integer coordinates and detect parent defeat

```asm
; Source    M   X   Instruction       Interpretation
05:A336   8   8   REP #$30
05:A338  16  16   LDX $3C           ; Read the 16-bit vehicle address without a fresh ID check.
05:A33A  16  16   LDA $0005,X
05:A33D  16  16   STA $05           ; Copy X without its fraction.
05:A33F  16  16   LDA $0008,X
05:A342  16  16   STA $08           ; Copy Y without its fraction.
05:A344  16  16   SEP #$20
05:A346   8  16   LDA $0011,X
05:A349   8  16   AND #$F9          ; Strip flag bits 1 and 2.
05:A34B   8  16   BIT #$0E
05:A34D   8  16   BEQ $05:A351      ; After masking, only bit 3 can request the cached OR.
05:A34F   8  16   ORA $38
05:A351   8  16   STA $11           ; Store rider flags.
05:A353   8  16   LDA $0001,X
05:A356   8  16   CMP #$04
05:A358   8  16   BNE $05:A370      ; Any mode other than exactly four uses script synchronization.
05:A35A   8  16   STA $01           ; Switch the rider to mode four.
05:A35C   8  16   STZ $02           ; Begin ejection at offset zero.
05:A35E   8  16   INC $1F45         ; Increment both global counters.
05:A361   8  16   INC $1F4F
05:A364   8  16   JSL $04D4BF       ; Clear active weapon records and reset player attack state. This entry preserves $1F45 and returns M8 X8.
```

### 05:A368

Enter the ejection script

```asm
; Source    M   X   Instruction       Interpretation
05:A368   8   8   LDA #$11
05:A36A   8   8   JSL $04B967       ; Select $11 before this pass advances the script.
05:A36E   8   8   BRA $05:A37F      ; Skip the old vehicle selector.
```

### 05:A370

Avoid restarting unchanged scripts

```asm
; Source    M   X   Instruction       Interpretation
05:A370   8  16   LDA $0036,X       ; Read the vehicle's +$36 byte.
05:A373   8  16   SEP #$10
05:A375   8   8   CMP $34
05:A377   8   8   BEQ $05:A37F      ; A matching cached selector skips initialization.
05:A379   8   8   STA $34           ; Save the new selector.
05:A37B   8   8   JSL $04B967       ; Initialize only on change.
```

### 05:A37F

Submit the rider

```asm
; Source    M   X   Instruction       Interpretation
05:A37F   8   8   JSL $02D636       ; Submit the synchronized position.
05:A383   8   8   JML $04B94A       ; Advance its current animation.
```

### 05:A387

Dispatch six ejection phases

```asm
; Source    M   X   Instruction       Interpretation
05:A387   8   8   LDX $02
05:A389   8   8   JMP ($A38C,X)     ; +$02 is an even offset into the table.
```

### 05:A398

Choose motion away from the player

```asm
; Source    M   X   Instruction       Interpretation
05:A398   8   8   JSL $02E13F       ; Resolve current facing from integer X.
05:A39C   8   8   LDA $11
05:A39E   8   8   BIT #$40
05:A3A0   8   8   BEQ $05:A3A6      ; A clear bit selects rightward travel.
05:A3A2   8   8   LDA #$FF
05:A3A4   8   8   BRA $05:A3A8      ; When facing right, use high velocity byte $FF.
```

### 05:A3A6

Launch the rider

```asm
; Source    M   X   Instruction       Interpretation
05:A3A6   8   8   LDA #$01
05:A3A8   8   8   STA $1B           ; Store horizontal speed high byte and clear its fraction.
05:A3AA   8   8   STZ $1A
05:A3AC   8   8   STZ $1C
05:A3AE   8   8   LDA #$06
05:A3B0   8   8   STA $1D           ; Set upward speed to six pixels per step.
05:A3B2   8   8   LDA #$40
05:A3B4   8   8   STA $1E           ; Subtract 64 subpixels from upward speed each motion pass.
05:A3B6   8   8   LDA #$02
05:A3B8   8   8   STA $02           ; Select the flight phase.
05:A3BA   8   8   LDA #$11
05:A3BC   8   8   JSL $04B967       ; Restart selector $11.
05:A3C0   8   8   JMP $A3EA         ; Submit and advance without integrating on launch.
```

### 05:A3C3

Resolve the airborne rider

```asm
; Source    M   X   Instruction       Interpretation
05:A3C3   8   8   JSL $02D6F8       ; Apply acceleration and integrate 16.8 position.
05:A3C7   8   8   JSL $04C0F7       ; Resolve terrain.
05:A3CB   8   8   LDA $2B
05:A3CD   8   8   BIT #$04
05:A3CF   8   8   BEQ $05:A3DB      ; Bit 2 clear keeps flying.
05:A3D1   8   8   LDA #$04
05:A3D3   8   8   STA $02           ; Select landing phase four.
05:A3D5   8   8   LDA #$12
05:A3D7   8   8   JSL $04B967       ; Initialize selector $12.
05:A3DB   8   8   JMP $A3EA         ; Submit and advance.
```

### 05:A3DE

Wait for landing completion

```asm
; Source    M   X   Instruction       Interpretation
05:A3DE   8   8   LDA $0F
05:A3E0   8   8   BPL $05:A3EA      ; Keep advancing until marker bit 7.
05:A3E2   8   8   LDA #$06
05:A3E4   8   8   STA $02           ; Select phase six.
05:A3E6   8   8   JML $02D636       ; Submit without advancing again.
```

### 05:A3EA

Common moving rider return

```asm
; Source    M   X   Instruction       Interpretation
05:A3EA   8   8   JSL $02D636       ; Submit the current record.
05:A3EE   8   8   JML $04B94A       ; Advance its animation.
```

### 05:A3F2

Switch the rider resource state

```asm
; Source    M   X   Instruction       Interpretation
05:A3F2   8   8   REP #$20
05:A3F4  16   8   LDA #$F228
05:A3F7  16   8   STA $31           ; Save $F228 in the local transfer field.
05:A3F9  16   8   SEP #$20
05:A3FB   8   8   STZ $18
05:A3FD   8   8   LDA #$76
05:A3FF   8   8   STA $16           ; Select interim assembly $76.
05:A401   8   8   LDA $11
05:A403   8   8   AND #$F8
05:A405   8   8   STA $11           ; Clear the low three flag bits.
05:A407   8   8   LDA #$08
05:A409   8   8   STA $02           ; Enter delay offset eight.
05:A40B   8   8   LDA #$00
05:A40D   8   8   JSL $04B967       ; Initialize selector zero.
05:A411   8   8   JSL $02D636       ; Submit once.
05:A415   8   8   JSL $04B94A       ; Advance before updating the transfer state.
05:A419   8   8   JSL $04BCA2       ; Process the new frame.
05:A41D   8   8   LDA #$30
05:A41F   8   8   STA $18           ; Write resource byte $30.
05:A421   8   8   LDA #$3C
05:A423   8   8   STA $39           ; Wait 60 visits.
05:A425   8   8   RTL
```

### 05:A426

Schedule the pilot transfer

```asm
; Source    M   X   Instruction       Interpretation
05:A426   8   8   DEC $39
05:A428   8   8   BNE $05:A437      ; Continue drawing during countdown.
05:A42A   8   8   LDA #$0A
05:A42C   8   8   STA $02           ; Enter phase ten.
05:A42E   8   8   LDA #$07
05:A430   8   8   STA $1F18         ; Request program seven.
05:A433   8   8   JSL $00B1DC       ; Schedule the transfer task.
05:A437   8   8   JML $02D636       ; Submit while waiting.
```

### 05:A43B

Change subtype after transfer

```asm
; Source    M   X   Instruction       Interpretation
05:A43B   8   8   LDA $0040
05:A43E   8   8   BNE $05:A437      ; Wait on the task byte.
05:A440   8   8   STZ $01           ; Reset mode and action bytes.
05:A442   8   8   STZ $02
05:A444   8   8   STZ $03
05:A446   8   8   LDA #$02
05:A448   8   8   STA $0B           ; Keep the same $61 ID but switch to subtype two.
05:A44A   8   8   BRA $05:A437      ; Return via submission, not direct pilot dispatch.
```

### 05:A44C

Pilot mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A44C   8   8   LDX $01
05:A44E   8   8   JMP ($A451,X)     ; Index six pointers with +$01.
```

### 05:A45D

Delay the common field response

```asm
; Source    M   X   Instruction       Interpretation
05:A45D   8   8   LDA $33
05:A45F   8   8   BMI $05:A463      ; A negative status bypasses the decrement.
05:A461   8   8   DEC $30
05:A463   8   8   JML $02DB3F       ; Continue in the field service.
```

### 05:A467

Restore battle mode

```asm
; Source    M   X   Instruction       Interpretation
05:A467   8   8   LDA #$02
05:A469   8   8   STA $01           ; Set mode two.
05:A46B   8   8   BRA $05:A471      ; Fall back into the battle handler.
```

### 05:A46D

Apply another response

```asm
; Source    M   X   Instruction       Interpretation
05:A46D   8   8   JSL $02DDFE       ; Enter the boss response helper.
05:A471   8   8   JMP $A512         ; Proceed with battle.
```

### 05:A474

Pilot setup

```asm
; Source    M   X   Instruction       Interpretation
05:A474   8   8   LDX $02
05:A476   8   8   JMP ($A479,X)     ; Offset zero sets up the record. Two fills HP.
```

### 05:A47D

Guard stage nine setup

```asm
; Source    M   X   Instruction       Interpretation
05:A47D   8   8   LDA $1FAE
05:A480   8   8   CMP #$09
05:A482   8   8   BNE $05:A494      ; Other stages skip this guard and cleanup.
05:A484   8   8   LDA $0040         ; Wait for the task byte to clear.
05:A487   8   8   BEQ $05:A48A
05:A489   8   8   RTL
```

### 05:A48A

Clean up vehicle state

```asm
; Source    M   X   Instruction       Interpretation
05:A48A   8   8   JSL $03BB84       ; Invoke the stage-specific service.
05:A48E   8   8   STZ $1F45         ; Clear the encounter counter.
05:A491   8   8   STZ $1F4F         ; Clear the second counter.
```

### 05:A494

Initialize the pilot

```asm
; Source    M   X   Instruction       Interpretation
05:A494   8   8   JSL $02E15C       ; Read ID record at $06:E28E plus 5 * (ID - 1). $06:E46E supplies assembly $77, byte $74, contact four, HP 32 and receiver $1C.
05:A498   8   8   LDA $28
05:A49A   8   8   STA $1F57         ; Save the normal receiver.
05:A49D   8   8   LDA #$00
05:A49F   8   8   STA $7FCD91       ; Reset the pursuit condition.
05:A4A3   8   8   STZ $01
05:A4A5   8   8   LDA #$02
05:A4A7   8   8   STA $02           ; Set setup phase two.
05:A4A9   8   8   LDA #$06
05:A4AB   8   8   STA $12
05:A4AD   8   8   STZ $18
05:A4AF   8   8   STZ $10
05:A4B1   8   8   LDA #$29
05:A4B3   8   8   STA $11
05:A4B5   8   8   STA $38
05:A4B7   8   8   JSL $02E13F       ; Face the player.
05:A4BB   8   8   REP #$20
05:A4BD  16   8   LDA #$EDBB
05:A4C0  16   8   STA $20           ; Install $EDBB in the normal data bank.
05:A4C2  16   8   LDA #$F1D7
05:A4C5  16   8   STA $31           ; Install the transfer word $F1D7.
05:A4C7  16   8   TDC
05:A4C8  16   8   STA $1F1F         ; Publish this record's address.
05:A4CB  16   8   SEP #$20
05:A4CD   8   8   STZ $27           ; Start at zero HP.
05:A4CF   8   8   LDA #$02
05:A4D1   8   8   STA $39           ; Set the divider to two.
05:A4D3   8   8   STZ $37
05:A4D5   8   8   LDA #$00
05:A4D7   8   8   JSL $04B967       ; Initialize selector zero.
05:A4DB   8   8   BRA $05:A506      ; Finish via the common draw path.
```

### 05:A4DD

Advance HP on alternate visits

```asm
; Source    M   X   Instruction       Interpretation
05:A4DD   8   8   DEC $39
05:A4DF   8   8   BNE $05:A506      ; Draw until the divider reaches zero.
05:A4E1   8   8   LDA #$02
05:A4E3   8   8   STA $39
05:A4E5   8   8   LDA $27
05:A4E7   8   8   AND #$7F
05:A4E9   8   8   CMP #$20
05:A4EB   8   8   BEQ $05:A4FA      ; Compare the low seven bits with 32 before incrementing. This recognizes full HP on visit 66.
05:A4ED   8   8   INC A
05:A4EE   8   8   ORA #$80
05:A4F0   8   8   STA $27           ; Store the increment with bit 7 set.
05:A4F2   8   8   LDA #$15
05:A4F4   8   8   JSL $01802B       ; Send the control command.
05:A4F8   8   8   BRA $05:A506      ; Draw the incremented value.
```

### 05:A4FA

Finish the fill and submit

```asm
; Source    M   X   Instruction       Interpretation
05:A4FA   8   8   LDA #$02
05:A4FC   8   8   STA $01           ; Enter mode two with zero action and phase.
05:A4FE   8   8   STZ $02
05:A500   8   8   STZ $03
05:A502   8   8   JSL $04D1EF       ; Release player lock.
05:A506   8   8   JSL $02D636       ; Submit the pilot.
05:A50A   8   8   JSL $04B94A       ; Advance its script.
05:A50E   8   8   JML $04BCA2       ; Continue to the transfer service.
```

### 05:A512

Run the stage nine actions

```asm
; Source    M   X   Instruction       Interpretation
05:A512   8   8   JSL $04D8D5       ; Check player HP.
05:A516   8   8   JSL $02DF64       ; Tick the flash and restore receiver from $1F57 on expiration.
05:A51A   8   8   LDA $1FAE
05:A51D   8   8   CMP #$09
05:A51F   8   8   BNE $05:A528      ; Other stages take the longer table.
05:A521   8   8   LDX $02
05:A523   8   8   JSR ($A5AB,X)     ; Three entries use even action offsets.
05:A526   8   8   BRA $05:A52D      ; Both tables converge before the weapon scan.
```

### 05:A528

Run the longer table and test damage

```asm
; Source    M   X   Instruction       Interpretation
05:A528   8   8   LDX $02
05:A52A   8   8   JSR ($A5B1,X)     ; Five actions are available.
05:A52D   8   8   JSL $04CB74       ; Scan weapons after the action handler.
05:A531   8   8   BMI $05:A553      ; Negative selects defeat.
05:A533   8   8   BNE $05:A53F      ; Positive selects flash.
05:A535   8   8   LDA $27
05:A537   8   8   BEQ $05:A553      ; Zero HP also enters defeat.
05:A539   8   8   JSL $04CB31       ; Resolve contact on the ordinary path.
05:A53D   8   8   BRA $05:A590      ; Continue to the state mirrors.
```

### 05:A53F

Start hit feedback

```asm
; Source    M   X   Instruction       Interpretation
05:A53F   8   8   LDA #$21
05:A541   8   8   JSL $018000       ; Send the hit command.
05:A545   8   8   LDA #$3C
05:A547   8   8   STA $37           ; Start a 60-visit interval.
05:A549   8   8   LDA #$01
05:A54B   8   8   STA $28           ; Use receiver one.
05:A54D   8   8   LDA #$0E
05:A54F   8   8   TRB $11           ; Clear flag bits 1 to 3.
05:A551   8   8   BRA $05:A590      ; Skip the contact call.
```

### 05:A553

Classify the finishing hit

```asm
; Source    M   X   Instruction       Interpretation
05:A553   8   8   LDA $1F2F         ; Compare $1F2F against $0A, $13, $0B, $14 and $1C.
05:A556   8   8   CMP #$0A
05:A558   8   8   BEQ $05:A56E
05:A55A   8   8   CMP #$13
05:A55C   8   8   BEQ $05:A56E
05:A55E   8   8   CMP #$0B
05:A560   8   8   BEQ $05:A56E
05:A562   8   8   CMP #$14
05:A564   8   8   BEQ $05:A56E
05:A566   8   8   CMP #$1C
05:A568   8   8   BEQ $05:A56E
05:A56A   8   8   STZ $3C           ; Other values clear the former parent low byte.
05:A56C   8   8   BRA $05:A570      ; Bypass the increment.
```

### 05:A56E

Enter defeat or submit the live pilot

```asm
; Source    M   X   Instruction       Interpretation
05:A56E   8   8   INC $3C           ; For a listed hit increment the existing byte, without assigning one.
05:A570   8   8   LDA #$04
05:A572   8   8   STA $01           ; Set mode four and reset actions, exit phase and motion.
05:A574   8   8   STZ $02
05:A576   8   8   STZ $03
05:A578   8   8   STZ $3A
05:A57A   8   8   STZ $34
05:A57C   8   8   REP #$20
05:A57E  16   8   STZ $1A
05:A580  16   8   STZ $1C
05:A582  16   8   SEP #$20
05:A584   8   8   LDY #$01
05:A586   8   8   LDA #$F6
05:A588   8   8   JSL $00856D       ; Issue the transition command.
05:A58C   8   8   JSL $04D1CA       ; Lock the player.
05:A590   8   8   LDA $01
05:A592   8   8   STA $1F54         ; Mirror mode, action and phase at $1F54..56.
05:A595   8   8   LDA $02
05:A597   8   8   STA $1F55
05:A59A   8   8   LDA $03
05:A59C   8   8   STA $1F56
05:A59F   8   8   JSL $02D636       ; Submit.
05:A5A3   8   8   JSL $04B94A       ; Advance.
05:A5A7   8   8   JML $04BCA2       ; Update the transfer.
```

### 05:A5BB

Jump attack dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A5BB   8   8   LDX $03
05:A5BD   8   8   JMP ($A5C0,X)     ; Five phases use even offsets.
```

### 05:A5CA

Prepare the jump

```asm
; Source    M   X   Instruction       Interpretation
05:A5CA   8   8   JSL $02E13F       ; Turn to face the player.
05:A5CE   8   8   LDA #$02
05:A5D0   8   8   STA $03           ; Select phase two.
05:A5D2   8   8   LDA $11
05:A5D4   8   8   BIT #$40
05:A5D6   8   8   BEQ $05:A5DC      ; A clear facing bit chooses left.
05:A5D8   8   8   LDA #$03
05:A5DA   8   8   BRA $05:A5DE      ; Preserve positive speed.
```

### 05:A5DC

Set jump velocity

```asm
; Source    M   X   Instruction       Interpretation
05:A5DC   8   8   LDA #$FD
05:A5DE   8   8   STA $1B           ; Horizontal high byte is plus or minus three.
05:A5E0   8   8   STZ $1A
05:A5E2   8   8   STZ $1C
05:A5E4   8   8   LDA #$07
05:A5E6   8   8   STA $1D           ; Upward speed seven.
05:A5E8   8   8   LDA #$40
05:A5EA   8   8   STA $1E           ; Use $40 subpixels of gravity.
05:A5EC   8   8   STZ $3B           ; Reset the shot latch.
05:A5EE   8   8   LDA #$02
05:A5F0   8   8   JSL $04B967       ; Start selector two.
05:A5F4   8   8   RTS
```

### 05:A5F5

Hold until launch

```asm
; Source    M   X   Instruction       Interpretation
05:A5F5   8   8   LDA $0F
05:A5F7   8   8   BPL $05:A607      ; Wait on marker bit 7.
05:A5F9   8   8   LDA #$01
05:A5FB   8   8   STA $2F           ; Mark airborne.
05:A5FD   8   8   LDA #$04
05:A5FF   8   8   STA $03           ; Select phase four.
05:A601   8   8   LDA #$03
05:A603   8   8   JSL $04B967       ; Begin selector three.
05:A607   8   8   RTS
```

### 05:A608

Fire during the jump

```asm
; Source    M   X   Instruction       Interpretation
05:A608   8   8   JSL $02D6F8       ; Integrate.
05:A60C   8   8   JSL $04C0F7       ; Resolve terrain.
05:A610   8   8   LDA $2B
05:A612   8   8   BIT #$03
05:A614   8   8   BEQ $05:A61A      ; Side contact clears horizontal velocity.
05:A616   8   8   STZ $1A
05:A618   8   8   STZ $1B
05:A61A   8   8   LDA $0F
05:A61C   8   8   BPL $05:A631      ; Wait for marker bit 7.
05:A61E   8   8   LDA #$06
05:A620   8   8   STA $03           ; Advance to phase six before allocation.
05:A622   8   8   JSR $AA77         ; Attempt one subtype two projectile.
05:A625   8   8   LDA #$04
05:A627   8   8   JSL $04B967       ; Start selector four.
05:A62B   8   8   LDA #$58
05:A62D   8   8   JSL $01802B       ; Issue the attack command.
05:A631   8   8   RTS
```

### 05:A632

Descend after firing

```asm
; Source    M   X   Instruction       Interpretation
05:A632   8   8   JSL $02D6F8       ; Integrate.
05:A636   8   8   JSL $04C0F7       ; Resolve terrain.
05:A63A   8   8   LDA $2B
05:A63C   8   8   BIT #$03
05:A63E   8   8   BEQ $05:A644      ; Skip the velocity clear if side bits are absent.
05:A640   8   8   STZ $1A
05:A642   8   8   STZ $1B
05:A644   8   8   BIT #$04
05:A646   8   8   BEQ $05:A654      ; Wait for floor bit 2.
05:A648   8   8   LDA #$08
05:A64A   8   8   STA $03           ; Select phase eight and clear airborne.
05:A64C   8   8   STZ $2F
05:A64E   8   8   LDA #$08
05:A650   8   8   JSL $04B967       ; Start landing selector eight.
05:A654   8   8   RTS
```

### 05:A655

Choose after landing

```asm
; Source    M   X   Instruction       Interpretation
05:A655   8   8   LDA $0F
05:A657   8   8   BPL $05:A684      ; Wait for the terminal marker.
05:A659   8   8   LDA $1FAE
05:A65C   8   8   CMP #$09
05:A65E   8   8   BEQ $05:A66E      ; Stage nine skips the random choice.
05:A660   8   8   JSL $04BE35       ; Sample the generator.
05:A664   8   8   AND #$01
05:A666   8   8   BEQ $05:A66E      ; A clear low bit chooses the burst.
05:A668   8   8   LDA #$06
05:A66A   8   8   STA $36           ; Stage the snare at offset six.
05:A66C   8   8   BRA $05:A672      ; Join the delay.
```

### 05:A66E

Rest after the jump

```asm
; Source    M   X   Instruction       Interpretation
05:A66E   8   8   LDA #$02
05:A670   8   8   STA $36           ; Stage the burst at offset two.
05:A672   8   8   LDA #$04
05:A674   8   8   STA $02           ; Set action four.
05:A676   8   8   LDA #$1E
05:A678   8   8   STA $39           ; Wait 30 visits.
05:A67A   8   8   JSL $02E13F       ; Turn to the player.
05:A67E   8   8   LDA #$00
05:A680   8   8   JSL $04B967       ; Resume selector zero.
05:A684   8   8   RTS
```

### 05:A685

Burst dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A685   8   8   LDX $03
05:A687   8   8   JMP ($A68A,X)     ; The snare shares the climb and fall phases.
```

### 05:A696

Arm the burst

```asm
; Source    M   X   Instruction       Interpretation
05:A696   8   8   LDA #$06
05:A698   8   8   STA $03           ; Select phase six.
05:A69A   8   8   LDA #$05
05:A69C   8   8   STA $3A           ; Start the signed counter at five.
05:A69E   8   8   STZ $3B
05:A6A0   8   8   LDA #$07
05:A6A2   8   8   JSL $04B967       ; Initialize selector seven.
05:A6A6   8   8   RTS
```

### 05:A6A7

Emit up to six burst projectiles

```asm
; Source    M   X   Instruction       Interpretation
05:A6A7   8   8   LDA $3B
05:A6A9   8   8   BNE $05:A6BF      ; A set latch blocks repeated launches.
05:A6AB   8   8   LDA $0F
05:A6AD   8   8   BIT #$40
05:A6AF   8   8   BEQ $05:A6BF      ; Require marker bit 6.
05:A6B1   8   8   INC $3B           ; Latch before allocating.
05:A6B3   8   8   JSR $AA89         ; Attempt a subtype four projectile.
05:A6B6   8   8   JSR $AA37         ; Request the companion effect.
05:A6B9   8   8   LDA #$70
05:A6BB   8   8   JSL $01802B       ; Send a control command.
05:A6BF   8   8   LDA $0F
05:A6C1   8   8   BPL $05:A6E1      ; Require marker bit 7 for a new cycle.
05:A6C3   8   8   LDA #$07
05:A6C5   8   8   JSL $04B967       ; Restart selector seven and clear the latch.
05:A6C9   8   8   STZ $3B
05:A6CB   8   8   DEC $3A
05:A6CD   8   8   BPL $05:A6E1      ; Continue for nonnegative results. Five reaches $FF on the sixth decrement.
05:A6CF   8   8   LDA #$08
05:A6D1   8   8   STA $03           ; Switch to phase eight.
05:A6D3   8   8   REP #$20
05:A6D5  16   8   STZ $1A
05:A6D7  16   8   STZ $1C
05:A6D9  16   8   SEP #$20
05:A6DB   8   8   LDA #$02
05:A6DD   8   8   JSL $04B967       ; Start the fall script.
05:A6E1   8   8   RTS
```

### 05:A6E2

Common fall

```asm
; Source    M   X   Instruction       Interpretation
05:A6E2   8   8   JSL $02D6F8       ; Integrate.
05:A6E6   8   8   JSL $04C0F7       ; Resolve terrain.
05:A6EA   8   8   LDA $2B
05:A6EC   8   8   BIT #$04
05:A6EE   8   8   BEQ $05:A6FC      ; Wait for floor contact.
05:A6F0   8   8   LDA #$0A
05:A6F2   8   8   STA $03           ; Advance to phase ten.
05:A6F4   8   8   STZ $2F           ; Clear airborne.
05:A6F6   8   8   LDA #$08
05:A6F8   8   8   JSL $04B967       ; Begin landing.
05:A6FC   8   8   RTS
```

### 05:A6FD

Decide whether to pursue

```asm
; Source    M   X   Instruction       Interpretation
05:A6FD   8   8   LDA $0F
05:A6FF   8   8   BPL $05:A72C      ; Hold until terminal marker.
05:A701   8   8   JSL $02E13F       ; Face the player.
05:A705   8   8   LDA $1FAE
05:A708   8   8   CMP #$09
05:A70A   8   8   BEQ $05:A71A      ; Stage nine bypasses pursuit.
05:A70C   8   8   LDA $7FCD91       ; Read the pursuit trigger.
05:A710   8   8   BEQ $05:A71A      ; Zero chooses another jump after resting.
05:A712   8   8   LDA #$08
05:A714   8   8   STA $02           ; Otherwise select action eight.
05:A716   8   8   STZ $03
05:A718   8   8   BRA $05:A726      ; Join script setup.
```

### 05:A71A

Rest before jumping

```asm
; Source    M   X   Instruction       Interpretation
05:A71A   8   8   STZ $36           ; Queue action zero.
05:A71C   8   8   STZ $03
05:A71E   8   8   LDA #$04
05:A720   8   8   STA $02           ; Select rest.
05:A722   8   8   LDA #$1E
05:A724   8   8   STA $39           ; Set a 30-visit delay.
05:A726   8   8   LDA #$00
05:A728   8   8   JSL $04B967       ; Start selector zero.
05:A72C   8   8   RTS
```

### 05:A72D

Consume the delay

```asm
; Source    M   X   Instruction       Interpretation
05:A72D   8   8   DEC $39
05:A72F   8   8   BNE $05:A737      ; Hold until zero.
05:A731   8   8   LDA $36
05:A733   8   8   STA $02           ; Copy the queued action and clear phase.
05:A735   8   8   STZ $03
05:A737   8   8   RTS
```

### 05:A738

Start climbing

```asm
; Source    M   X   Instruction       Interpretation
05:A738   8   8   JSL $02E13F       ; Resolve facing.
05:A73C   8   8   LDA #$02
05:A73E   8   8   STA $03           ; Enter phase two.
05:A740   8   8   LDA #$01
05:A742   8   8   STA $2F           ; Mark airborne.
05:A744   8   8   LDA #$05
05:A746   8   8   JSL $04B967       ; Start selector five and immediately test it.
```

### 05:A74A

Rise two low-byte steps

```asm
; Source    M   X   Instruction       Interpretation
05:A74A   8   8   LDA $0F
05:A74C   8   8   BPL $05:A764      ; Wait for marker bit 7.
05:A74E   8   8   DEC $08           ; Both decrements operate on the low Y byte, without borrowing from +$09.
05:A750   8   8   DEC $08
05:A752   8   8   REP #$21
05:A754  16   8   LDA $1E60
05:A757  16   8   ADC #$0040
05:A75A  16   8   CMP $08           ; Compare the camera threshold and actor Y as words.
05:A75C  16   8   SEP #$20
05:A75E   8   8   BCC $05:A764      ; Hold while camera top plus 64 is below Y.
05:A760   8   8   INC $03           ; Advance phase by two.
05:A762   8   8   INC $03
05:A764   8   8   RTS
```

### 05:A765

Snare dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A765   8   8   LDX $03
05:A767   8   8   JMP ($A76A,X)     ; Offsets four and six differ from the burst.
```

### 05:A776

Begin the snare

```asm
; Source    M   X   Instruction       Interpretation
05:A776   8   8   LDA #$06
05:A778   8   8   STA $03           ; Select phase six.
05:A77A   8   8   STZ $3B           ; Clear the latch.
05:A77C   8   8   LDA #$06
05:A77E   8   8   JSL $04B967       ; Initialize selector six.
05:A782   8   8   RTS
```

### 05:A783

Attempt one snare

```asm
; Source    M   X   Instruction       Interpretation
05:A783   8   8   LDA $3B
05:A785   8   8   BNE $05:A798      ; Skip if already attempted.
05:A787   8   8   LDA $0F
05:A789   8   8   BIT #$40
05:A78B   8   8   BEQ $05:A798      ; Require marker bit 6.
05:A78D   8   8   INC $3B           ; Latch before requesting a slot.
05:A78F   8   8   JSR $AA9B         ; Launch subtype six.
05:A792   8   8   LDA #$5A
05:A794   8   8   JSL $01802B       ; Send the control command.
05:A798   8   8   LDA $0F
05:A79A   8   8   BPL $05:A7AE      ; Wait on marker bit 7.
05:A79C   8   8   LDA #$08
05:A79E   8   8   STA $03           ; Switch to fall and clear velocities.
05:A7A0   8   8   REP #$20
05:A7A2  16   8   STZ $1A
05:A7A4  16   8   STZ $1C
05:A7A6  16   8   SEP #$20
05:A7A8   8   8   LDA #$02
05:A7AA   8   8   JSL $04B967       ; Initialize selector two.
05:A7AE   8   8   RTS
```

### 05:A7AF

Pursuit dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A7AF   8   8   LDX $03
05:A7B1   8   8   JMP ($A7B4,X)     ; Four phases cover rush and capture.
```

### 05:A7BC

Choose pursuit direction

```asm
; Source    M   X   Instruction       Interpretation
05:A7BC   8   8   JSL $02E13F       ; Face the player.
05:A7C0   8   8   LDA $11
05:A7C2   8   8   BIT #$40
05:A7C4   8   8   BEQ $05:A7CA
05:A7C6   8   8   LDA #$04
05:A7C8   8   8   BRA $05:A7CC      ; Keep positive speed for rightward travel.
```

### 05:A7CA

Begin pursuit

```asm
; Source    M   X   Instruction       Interpretation
05:A7CA   8   8   LDA #$FC
05:A7CC   8   8   STA $1B           ; Horizontal speed is plus or minus four.
05:A7CE   8   8   STZ $1A
05:A7D0   8   8   LDA #$02
05:A7D2   8   8   STA $03           ; Enter phase two.
05:A7D4   8   8   LDA #$09
05:A7D6   8   8   JSL $04B967       ; Initialize selector nine.
05:A7DA   8   8   RTS
```

### 05:A7DB

Rush and test capture

```asm
; Source    M   X   Instruction       Interpretation
05:A7DB   8   8   JSR $AA52         ; Request a trail every fourth clock tick.
05:A7DE   8   8   JSL $02D7F3       ; Move only X.
05:A7E2   8   8   JSL $04C0F7       ; Resolve terrain.
05:A7E6   8   8   LDA $2B
05:A7E8   8   8   BIT #$03
05:A7EA   8   8   BNE $05:A80C      ; A wall selects rest.
05:A7EC   8   8   LDY #$20
05:A7EE   8   8   JSL $02DA99       ; Test integer player X minus pilot X in [-32,32).
05:A7F2   8   8   BCS $05:A80B      ; Carry rejects.
05:A7F4   8   8   LDY #$18
05:A7F6   8   8   JSL $02DAB8       ; Test integer Y delta in [-24,24).
05:A7FA   8   8   BCS $05:A80B      ; Carry rejects.
05:A7FC   8   8   LDA $0A62
05:A7FF   8   8   BNE $05:A80B      ; Also require $0A62 zero.
05:A801   8   8   LDA #$04
05:A803   8   8   STA $03           ; Enter phase four.
05:A805   8   8   LDA #$0A
05:A807   8   8   JSL $04B967       ; Start selector ten.
05:A80B   8   8   RTS
```

### 05:A80C

Stop at an obstacle

```asm
; Source    M   X   Instruction       Interpretation
05:A80C   8   8   STZ $36           ; Queue jump.
05:A80E   8   8   STZ $03
05:A810   8   8   LDA #$04
05:A812   8   8   STA $02           ; Enter rest.
05:A814   8   8   LDA #$1E
05:A816   8   8   STA $39           ; Wait 30 visits.
05:A818   8   8   LDA #$00
05:A81A   8   8   JSL $04B967       ; Start selector zero.
05:A81E   8   8   RTS
```

### 05:A81F

Begin the hold

```asm
; Source    M   X   Instruction       Interpretation
05:A81F   8   8   LDA $0F
05:A821   8   8   BPL $05:A841      ; Wait for the terminal marker.
05:A823   8   8   LDA $09DA
05:A826   8   8   CMP #$1E
05:A828   8   8   BNE $05:A82E      ; Skip the preliminary unlock unless player state is $1E.
05:A82A   8   8   JSL $04D1EF       ; Release the player.
05:A82E   8   8   JSR $A873         ; Set player position.
05:A831   8   8   JSL $04D034       ; Capture the player.
05:A835   8   8   JSL $04CD6A       ; Apply the first hit.
05:A839   8   8   LDA #$06
05:A83B   8   8   STA $03           ; Enter phase six.
05:A83D   8   8   LDA #$3C
05:A83F   8   8   STA $39           ; Hold for 60 visits.
05:A841   8   8   RTS
```

### 05:A842

Maintain the hold

```asm
; Source    M   X   Instruction       Interpretation
05:A842   8   8   LDA $39
05:A844   8   8   BEQ $05:A85C      ; Zero skips to script completion.
05:A846   8   8   JSR $A873         ; Reposition the player before decrement.
05:A849   8   8   DEC $39
05:A84B   8   8   BNE $05:A872      ; Return until the count reaches zero.
05:A84D   8   8   JSL $04CD6A       ; Apply a second hit.
05:A851   8   8   JSL $04D0C0       ; Release the player.
05:A855   8   8   LDA #$0B
05:A857   8   8   JSL $04B967       ; Start selector eleven.
05:A85B   8   8   RTS
```

### 05:A85C

Recover from capture

```asm
; Source    M   X   Instruction       Interpretation
05:A85C   8   8   LDA $0F           ; Wait for marker bit 7 and rest for 30 visits.
05:A85E   8   8   BPL $05:A872
05:A860   8   8   STZ $36
05:A862   8   8   STZ $03
05:A864   8   8   LDA #$04
05:A866   8   8   STA $02
05:A868   8   8   LDA #$1E
05:A86A   8   8   STA $39
05:A86C   8   8   LDA #$00
05:A86E   8   8   JSL $04B967       ; Resume selector zero.
05:A872   8   8   RTS
```

### 05:A873

Choose capture offset

```asm
; Source    M   X   Instruction       Interpretation
05:A873   8   8   LDA $11
05:A875   8   8   BIT #$40
05:A877   8   8   REP #$20
05:A879  16   8   BEQ $05:A880      ; Choose left if facing bit is clear.
05:A87B  16   8   LDA #$0012
05:A87E  16   8   BRA $05:A883      ; Keep positive 18.
```

### 05:A880

Anchor the player

```asm
; Source    M   X   Instruction       Interpretation
05:A880  16   8   LDA #$FFEE
05:A883  16   8   CLC
05:A884  16   8   ADC $05
05:A886  16   8   STA $09DD         ; Write player X at pilot X plus or minus 18.
05:A889  16   8   LDA $08
05:A88B  16   8   SEC
05:A88C  16   8   SBC #$0018
05:A88F  16   8   STA $09E0         ; Write player Y at pilot Y minus 24.
05:A892  16   8   SEP #$20
05:A894   8   8   RTS
```

### 05:A895

Special stage nine defeat

```asm
; Source    M   X   Instruction       Interpretation
05:A895   8   8   LDA $3C
05:A897   8   8   BNE $05:A8A5      ; Nonzero discriminator selects the alternate exit.
05:A899   8   8   LDA $1FAE
05:A89C   8   8   CMP #$09
05:A89E   8   8   BNE $05:A8A5      ; Other stages also use the alternate exit.
05:A8A0   8   8   LDX $3A
05:A8A2   8   8   JMP ($A8AA,X)     ; Index the first exit table by +$3A.
```

### 05:A8A5

Alternate defeat

```asm
; Source    M   X   Instruction       Interpretation
05:A8A5   8   8   LDX $3A
05:A8A7   8   8   JMP ($A8B8,X)     ; The second exit table also has seven words.
```

### 05:AA77

Jump projectile

```asm
; Source    M   X   Instruction       Interpretation
05:AA77   8   8   REP #$10
05:AA79   8  16   JSL $02D8DE       ; Search eight $40-byte slots from $1318 to $14D8.
05:AA7D   8  16   BNE $05:AAAB      ; Failure branches to width restoration.
05:AA7F   8  16   JSR $AAAE         ; Fill the common child fields.
05:AA82   8  16   LDA #$02
05:AA84   8  16   STA $000B,X       ; Choose subtype two.
05:AA87   8  16   BRA $05:AAAB      ; Join the common return.
```

### 05:AA89

Burst projectile

```asm
; Source    M   X   Instruction       Interpretation
05:AA89   8   8   REP #$10
05:AA8B   8  16   JSL $02D8DE       ; Try the same allocator.
05:AA8F   8  16   BNE $05:AAAB      ; Exhaustion skips all writes.
05:AA91   8  16   JSR $AAAE         ; Fill common fields.
05:AA94   8  16   LDA #$04
05:AA96   8  16   STA $000B,X       ; Choose subtype four.
05:AA99   8  16   BRA $05:AAAB      ; Join the common return.
```

### 05:AA9B

Snare projectile

```asm
; Source    M   X   Instruction       Interpretation
05:AA9B   8   8   REP #$10
05:AA9D   8  16   JSL $02D8DE       ; Try the same allocator.
05:AAA1   8  16   BNE $05:AAAB      ; Skip on failure.
05:AAA3   8  16   JSR $AAAE         ; Fill common fields.
05:AAA6   8  16   LDA #$06
05:AAA8   8  16   STA $000B,X       ; Choose subtype six.
05:AAAB   8  16   SEP #$30          ; Restore byte widths for all three paths.
05:AAAD   8   8   RTS
```

### 05:AAAE

Create the projectile link

```asm
; Source    M   X   Instruction       Interpretation
05:AAAE   8  16   REP #$10
05:AAB0   8  16   INC $0000,X       ; Activate the free slot.
05:AAB3   8  16   LDA #$2B
05:AAB5   8  16   STA $000A,X       ; Set ID $2B in the projectile pool.
05:AAB8   8  16   LDA $16
05:AABA   8  16   INC A
05:AABB   8  16   STA $0016,X       ; Derive assembly from the pilot.
05:AABE   8  16   LDA $11
05:AAC0   8  16   ORA $38
05:AAC2   8  16   CLC
05:AAC3   8  16   ADC #$02
05:AAC5   8  16   STA $0011,X       ; Combine flags.
05:AAC8   8  16   REP #$20
05:AACA  16  16   TDC
05:AACB  16  16   STA $003C,X       ; Store the pilot's direct page as the back link.
05:AACE  16  16   SEP #$20
05:AAD0   8  16   RTS
```

### 80:DCB9

Projectile dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; The doubled ID selects a word in $80:F8D8.
```

### 80:FA10

Projectile bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA10   8   8   JSL $39AE36       ; Enter the projectile controller.
80:FA14   8   8   RTS
```

### 39:AE36

Projectile subtype dispatch

```asm
; Source    M   X   Instruction       Interpretation
39:AE36   8   8   LDX $0B
39:AE38   8   8   JMP ($AE3B,X)     ; Offsets two, four and six address distinct handlers.
```

## Sources

- `docs/bosses/encounters/X3-VileFortress.md`
- `docs/bosses/encounters/X3-VileMkII.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/Controllers/VileFortressControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Tests/VileMkIITests.cs`

## Open questions

- XSharp represents the rider and vehicle through one VileMkII controller. The ROM's independent $49 child allocation can fail, leaving the vehicle on its ordinary path. The effect of saturation and same-update ordering in a live room has not been measured.
- The ROM climb decrements only the low Y byte twice before a word comparison. VileMkIIControl.Climb subtracts two from a room-relative coordinate. The ROM pursuit accepts integer player-minus-pilot deltas [-32,32) and [-24,24). VileMkIIControl.Pursue uses strict absolute limits on floored differences, excluding the negative integer endpoints. No live boundary test was run.
- Controller and state pointers are static evidence. The complete armor phases, projectile behavior after dispatch, transfer completion timing, landing surfaces and destruction effects are outside this trace. The existing route review describes the individual exit phases. No full-scene parity claim is made.
