# X3 — Toxic Seahorse acid orbs, droplet splits and paired rebounds

Toxic Seahorse creates ID $23 dynamically in the eight-slot $F8D8 projectile pool. Type 3 ID $57 placements are stage 4 index 131 and stage $0C index 67. The parent assigns subtype 0 for a delayed single and 4 for a pair. A launched single creates subtype 2 droplets in the same pool. Subtype 6 aliases the single handlers, but no corresponding producer was established. Only the second paired orb consumes a six-cycle limit. The first can keep bouncing until a side contact or another retirement condition. The 1,323-byte controller, descriptor and speed data, direction table and parent allocation span match the code and data hashes pinned by X3ToxicSeahorseProjectileControlTests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile slot, D | +$00 | 1 | Activity byte. Normal pass updates any nonzero value, restricted pass only negative. | `80:DC61`, `80:DC83`, `13:EA23`, `39:AA00` |
| Projectile slot, D | +$01 | 1 | Even phase byte, cleared on release together with activity. | `39:A559`, `39:A5A8`, `39:A623`, `39:A64E`, `39:A6D1`, `39:A735`, `39:A95C`, `02:D935` |
| Projectile slot, D | +$02 | 1 | Single or paired step, directly indexing bank $39 words. | `39:A633`, `39:A69F`, `39:A738`, `39:A7A9`, `39:A84F` |
| Projectile slot, D | +$03 | 1 | Single charge latch or even bounce substep. Nonzero requests cleanup on owner defeat. | `39:A661`, `39:A669`, `39:A7AB`, `39:A876`, `39:A8A7`, `39:A949`, `39:A94C`, `39:A95F` |
| Projectile slot, D | +$04 | 1 | X fraction. Integration adds the horizontal velocity to +$04..06. Integer-only creation preserves this byte. | `02:D791`, `02:D795` |
| Projectile slot, D | +$05 | 2 | Integer X. Paired muzzle uses owner X plus or minus 32. Single factory overwrites that offset. | `13:EA54`, `13:EA16`, `39:AA25`, `39:AA27`, `39:A88A` |
| Projectile slot, D | +$07 | 1 | Y fraction. Integration subtracts vertical velocity from the three-byte coordinate. | `02:D7A7`, `02:D7AB` |
| Projectile slot, D | +$08 | 2 | Integer Y. Pair starts 38 above the owner. Landing calls temporarily shift it down 9. | `13:EA5D`, `13:EA1B`, `39:A836`, `39:A849`, `39:AA2A` |
| Projectile slot, D | +$0A | 1 | ID $23 dispatched within the projectile pool only. | `80:DCB9`, `13:EA28`, `39:AA05` |
| Projectile slot, D | +$0B | 1 | Subtype byte offsets 0 single, 2 droplet, 4 pair, 6 single alias. | `13:EA0F`, `13:E9E9`, `13:E9FA`, `39:AA19`, `39:A583`, `39:A626` |
| Projectile slot, D | +$0E | 1 | Display bit 7 gates restricted resubmission. | `80:DC8E`, `80:DCB7` |
| Projectile slot, D | +$0F | 1 | Charge marker sign drives the transition to waiting. | `39:A665` |
| Projectile slot, D | +$10 | 1 | Cache of the starting flags for single and paired orbs. | `39:A5A4`, `39:A604` |
| Projectile slot, D | +$11 | 1 | Bit 6 sets initial direction. First paired wall forces it on while subsequent reflections toggle it. | `13:EA32`, `39:A5C7`, `39:A680`, `39:A6DA`, `39:A7EF`, `39:A90D` |
| Projectile slot, D | +$12 | 1 | Main orbs use display selector 4. | `39:A5A0`, `39:A600` |
| Projectile slot, D | +$16 | 1 | Owner sequence group plus one. Copied directly for droplets. | `13:EA3D`, `39:AA0F` |
| Projectile slot, D | +$1A | 2 | Signed X velocity in subpixels. Droplet and initial pair deceleration use steps of $10. | `39:A694`, `39:A6EA`, `39:A726`, `39:A72E`, `39:A7F9`, `39:A85F`, `39:A891`, `39:A8ED` |
| Projectile slot, D | +$1C | 2 | Signed vertical velocity, positive upward. | `39:A699`, `39:A6F0`, `39:A85A`, `39:A89D`, `02:D707` |
| Projectile slot, D | +$1E | 1 | Vertical decrement $40 applied before movement on accelerated paths. | `39:A5E4`, `39:A7A5`, `39:A8A3`, `02:D6FC` |
| Projectile slot, D | +$1F | 1 | Horizontal decrement consumed by the shared accelerated integrator. | `02:D70A` |
| Projectile slot, D | +$20 | 2 | Hitbox offsets $EF50, $EF5A or $EF64. Supplied to terrain with a word load. | `39:A5AC`, `39:A5B0`, `39:A5DC`, `39:A5E0`, `39:A60C`, `39:A610`, `04:C0FB` |
| Projectile slot, D | +$22 | 2 | Previous integer X in the ordinary pass. | `80:DCAD` |
| Projectile slot, D | +$24 | 2 | Previous integer Y in the ordinary pass. | `80:DCB1` |
| Projectile slot, D | +$26 | 1 | Player contact damage 4 for main orbs and 2 for droplets. | `39:A592`, `39:A5C1`, `39:A5F2` |
| Projectile slot, D | +$27 | 1 | Initial HP 16 for main orbs and 2 for droplets. | `39:A596`, `39:A5C3`, `39:A5F6` |
| Projectile slot, D | +$28 | 1 | Receiver defaults to 3. Main orbs replace it with 2. | `02:D8FC`, `39:A59A`, `39:A5FA` |
| Projectile slot, D | +$2B | 1 | Terrain bits 1 and 2 sides, 4 floor, 8 ceiling. Priority varies by state. | `04:C10C`, `39:A6B0`, `39:A714`, `39:A7C8`, `39:A8B2` |
| Projectile slot, D | +$30 | 1 | Cleared on initialization. Phase 6 predecrements unless +$33 is negative. | `39:A59C`, `39:A5C5`, `39:A5FC`, `39:A56E` |
| Projectile slot, D | +$33 | 1 | Negative status bypasses phase 6 countdown. | `39:A56A` |
| Projectile slot, D | +$35 | 1 | Six-reset budget for pair index 1. Reused as signed 3 through -1 fragment counter on forced break. | `39:A608`, `39:A956`, `39:A98E`, `39:A99A`, `39:A9A7` |
| Projectile slot, D | +$36 | 1 | Pair index, split cursor or droplet velocity index depending on subtype. | `13:E9EC`, `13:E9FF`, `39:A5B8`, `39:A6BA`, `39:A6F4`, `39:A851`, `39:A881`, `39:A952`, `39:AA1E`, `39:AA21` |
| Projectile slot, D | +$38 | 2 | Owner D word, supplied to the original projectiles. No equivalent store in the droplet factory. | `13:EA61` |
| Projectile slot, D | +$39 | 1 | Splash flag parameter $3B at the ceiling and $BB on the floor. | `39:A6CA`, `39:A83C`, `39:A936`, `39:A9CB` |
| WRAM | +$0000 | 2 | Signed integer X spray offset 0, 4 or -4. | `39:A75E`, `39:A767`, `39:A770`, `39:AA5F` |
| WRAM | +$0002 | 2 | Signed Y added during spray setup. Its source depends on prior helpers. | `39:AA68` |
| WRAM | +$1F26 | 1 | Nonzero selects restricted processing for the remainder of the loop. | `80:DC68`, `80:DC96` |
| WRAM | +$1F2F | 1 | Accepted weapon column read after a nonzero nonnegative weapon result. | `39:A96D` |
| WRAM | +$1F54 | 1 | Mirrored owner phase. Exact 4 requests removal. | `13:E6AF`, `39:A61C` |
| WRAM | +$1F55 | 1 | Mirrored action. $0A permits single launch. | `13:E6B4`, `39:A679` |
| WRAM | +$1F56 | 1 | Mirrored substep. 6 independently permits launch. | `13:E6B9`, `39:A672` |
| ROM, assumed DBR $06 | +$EF6E | 6 | Six signed integer speeds -2, -3, -2, -3, 2, 3 before facing adjustment. | `39:A5BA` |
| ROM, assumed DBR $06 | +$E18E | 128 | Pairs of signed X and Y velocity words, stride 4. The reflected path uses explicit bank $06. | `39:A691`, `39:A696`, `39:A6E6`, `39:A6EC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Horizontal probe. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Vertical probe. |
| `13:E642` | `D5 D8 04` | encoded | `04:D8D5` | `13:E641` | Shared combat service. |
| `13:E646` | `64 DF 02` | encoded | `02:DF64` | `13:E645` | Common timer and state handling. |
| `13:E6BD` | `36 D6 02` | encoded | `02:D636` | `13:E6BC` | Submit parent. |
| `13:E6C1` | `4A B9 04` | encoded | `04:B94A` | `13:E6C0` | Advance owner sequence. |
| `13:E6C5` | `A2 BC 04` | encoded | `04:BCA2` | `13:E6C4` | Refresh sequence-linked state. |
| `13:E8BA` | `04 EA` | `13` | `13:EA04` | `13:E8B9` | Attempt one projectile. |
| `13:E8BF` | `67 B9 04` | encoded | `04:B967` | `13:E8BE` | Continue to sequence 6 even on failure. |
| `13:E949` | `DC E9` | `13` | `13:E9DC` | `13:E948` | Attempt two ordered allocations. |
| `13:E94E` | `2B 80 01` | encoded | `01:802B` | `13:E94D` | Issue control request $74. |
| `13:E9DF` | `DE D8 02` | encoded | `02:D8DE` | `13:E9DE` | Search the projectile pool. |
| `13:E9E5` | `21 EA` | `13` | `13:EA21` | `13:E9E4` | Seed the first pair member. |
| `13:E9F0` | `DE D8 02` | encoded | `02:D8DE` | `13:E9EF` | Search again after publishing the first. |
| `13:E9F6` | `21 EA` | `13` | `13:EA21` | `13:E9F5` | Seed second member. |
| `13:EA07` | `DE D8 02` | encoded | `02:D8DE` | `13:EA06` | Search the same pool. |
| `13:EA0D` | `21 EA` | `13` | `13:EA21` | `13:EA0C` | Common projectile setup. |
| `39:A573` | `3F DB 02` | encoded | `02:DB3F` | `39:A572` | External status transition. |
| `39:A57D` | `FE DD 02` | encoded | `02:DDFE` | `39:A57C` | Run the external status helper. |
| `39:A581` | `1C A6` | `39` | `39:A61C` | `39:A580` | Jump into the owner gate. |
| `39:A5B5` | `67 B9 04` | encoded | `04:B967` | `39:A5B4` | Select sequence 1. |
| `39:A5ED` | `67 B9 04` | encoded | `04:B967` | `39:A5EC` | Select sequence 0. |
| `39:A619` | `67 B9 04` | encoded | `04:B967` | `39:A618` | Select sequence 3. |
| `39:A639` | `74 CB 04` | encoded | `04:CB74` | `39:A638` | Weapon pass before player contact and display refresh. |
| `39:A641` | `6D A9` | `39` | `39:A96D` | `39:A640` | Check the accepted weapon column. |
| `39:A648` | `86 A9` | `39` | `39:A986` | `39:A647` | Force the ordinary fragment path. |
| `39:A652` | `31 CB 04` | encoded | `04:CB31` | `39:A651` | Player contact pass. |
| `39:A656` | `36 D6 02` | encoded | `02:D636` | `39:A655` | Update display. |
| `39:A65A` | `4A B9 04` | encoded | `04:B94A` | `39:A659` | Advance sequence after the marker test. |
| `39:A66E` | `67 B9 04` | encoded | `04:B967` | `39:A66D` | Select sequence 2. |
| `39:A6A4` | `67 B9 04` | encoded | `04:B967` | `39:A6A3` | Select sequence 3. Movement begins next dispatch. |
| `39:A6A9` | `8E D7 02` | encoded | `02:D78E` | `39:A6A8` | Integrate constant velocity. |
| `39:A6AD` | `F7 C0 04` | encoded | `04:C0F7` | `39:A6AC` | Resolve terrain. |
| `39:A6BD` | `F8 A9` | `39` | `39:A9F8` | `39:A6BC` | First droplet request. |
| `39:A6C0` | `F8 A9` | `39` | `39:A9F8` | `39:A6BF` | Second request. |
| `39:A6C3` | `F8 A9` | `39` | `39:A9F8` | `39:A6C2` | Third request. |
| `39:A6C6` | `F8 A9` | `39` | `39:A9F8` | `39:A6C5` | Fourth request. |
| `39:A6CD` | `AD A9` | `39` | `39:A9AD` | `39:A6CC` | Request a splash after all attempts. |
| `39:A6F7` | `F8 A9` | `39` | `39:A9F8` | `39:A6F6` | First droplet attempt. |
| `39:A6FA` | `F8 A9` | `39` | `39:A9F8` | `39:A6F9` | Tail-call the second and keep the parent alive. |
| `39:A6FE` | `0C A7` | `39` | `39:A70C` | `39:A6FD` | Integrate and test floor. |
| `39:A701` | `36 D6 02` | encoded | `02:D636` | `39:A700` | Refresh display even on the retirement tick. |
| `39:A705` | `31 CB 04` | encoded | `04:CB31` | `39:A704` | Check player contact without a weapon pass. |
| `39:A709` | `4A B9 04` | encoded | `04:B94A` | `39:A708` | Advance sequence. |
| `39:A70D` | `F8 D6 02` | encoded | `02:D6F8` | `39:A70C` | Apply acceleration then move. |
| `39:A711` | `F7 C0 04` | encoded | `04:C0F7` | `39:A710` | Check terrain. |
| `39:A73E` | `74 CB 04` | encoded | `04:CB74` | `39:A73D` | Weapon pass after the selected step. |
| `39:A746` | `6D A9` | `39` | `39:A96D` | `39:A745` | Apply the same column rules as the single. |
| `39:A74D` | `86 A9` | `39` | `39:A986` | `39:A74C` | Force ordinary fragments. |
| `39:A757` | `31 CB 04` | encoded | `04:CB31` | `39:A756` | Test player contact. |
| `39:A762` | `37 AA` | `39` | `39:AA37` | `39:A761` | Center spray. |
| `39:A76B` | `37 AA` | `39` | `39:AA37` | `39:A76A` | Spray at X +4. |
| `39:A774` | `37 AA` | `39` | `39:AA37` | `39:A773` | Spray at X -4. |
| `39:A77F` | `36 D6 02` | encoded | `02:D636` | `39:A77E` | Submit on both paths. |
| `39:A783` | `4A B9 04` | encoded | `04:B94A` | `39:A782` | Advance again after the fall routine or once on other paths. |
| `39:A7B0` | `67 B9 04` | encoded | `04:B967` | `39:A7AF` | Select sequence 2. |
| `39:A7B5` | `C0 A7` | `39` | `39:A7C0` | `39:A7B4` | Motion and terrain. |
| `39:A7B8` | `36 D6 02` | encoded | `02:D636` | `39:A7B7` | Refresh visibility before outer combat. |
| `39:A7BC` | `4A B9 04` | encoded | `04:B94A` | `39:A7BB` | Advance here before the second potential advance at $A782. |
| `39:A7C1` | `F8 D6 02` | encoded | `02:D6F8` | `39:A7C0` | Accelerate and move. |
| `39:A7C5` | `F7 C0 04` | encoded | `04:C0F7` | `39:A7C4` | Check terrain. |
| `39:A7FF` | `37 AA` | `39` | `39:AA37` | `39:A7FE` | Center spray. |
| `39:A808` | `37 AA` | `39` | `39:AA37` | `39:A807` | Right spray. |
| `39:A811` | `37 AA` | `39` | `39:AA37` | `39:A810` | Left spray. |
| `39:A81C` | `37 AA` | `39` | `39:AA37` | `39:A81B` | Center spray. |
| `39:A825` | `37 AA` | `39` | `39:AA37` | `39:A824` | Right spray. |
| `39:A82E` | `37 AA` | `39` | `39:AA37` | `39:A82D` | Left spray. |
| `39:A83F` | `AD A9` | `39` | `39:A9AD` | `39:A83E` | Splash helper subtracts 4, giving net Y +5. |
| `39:A8AB` | `F8 D6 02` | encoded | `02:D6F8` | `39:A8AA` | Integrate acceleration and position. |
| `39:A8AF` | `F7 C0 04` | encoded | `04:C0F7` | `39:A8AE` | Resolve terrain. |
| `39:A8C8` | `37 AA` | `39` | `39:AA37` | `39:A8C7` | Center spray. |
| `39:A8D1` | `37 AA` | `39` | `39:AA37` | `39:A8D0` | Right spray. |
| `39:A8DA` | `37 AA` | `39` | `39:AA37` | `39:A8D9` | Left spray. |
| `39:A8F3` | `37 AA` | `39` | `39:AA37` | `39:A8F2` | Center spray. |
| `39:A8FC` | `37 AA` | `39` | `39:AA37` | `39:A8FB` | Right spray. |
| `39:A905` | `37 AA` | `39` | `39:AA37` | `39:A904` | Left spray. |
| `39:A916` | `37 AA` | `39` | `39:AA37` | `39:A915` | Center spray. |
| `39:A91F` | `37 AA` | `39` | `39:AA37` | `39:A91E` | Right spray. |
| `39:A928` | `37 AA` | `39` | `39:AA37` | `39:A927` | Left spray. |
| `39:A939` | `AD A9` | `39` | `39:A9AD` | `39:A938` | Request splash at net Y +5. |
| `39:A94F` | `3F E1 02` | encoded | `02:E13F` | `39:A94E` | Face player using integer X. |
| `39:A964` | `E0 D6 04` | encoded | `04:D6E0` | `39:A963` | Request cleanup for a retained substep. |
| `39:A96A` | `33 D9 02` | encoded | `02:D933` | `39:A969` | Release through shared projectile cleanup. |
| `39:A9A4` | `C0 D9 02` | encoded | `02:D9C0` | `39:A9A3` | Try one small effect. |
| `39:A9B1` | `59 D8 02` | encoded | `02:D859` | `39:A9B0` | Search the separate small pool with X16. |
| `39:A9F2` | `67 B9 04` | encoded | `04:B967` | `39:A9F1` | Start sequence 4. |
| `39:A9FB` | `DE D8 02` | encoded | `02:D8DE` | `39:A9FA` | Query the same eight-slot pool with X16. |
| `39:AA3B` | `59 D8 02` | encoded | `02:D859` | `39:AA3A` | Search small slots, returning M8 X16. |
| `39:AA75` | `35 BE 04` | encoded | `04:BE35` | `39:AA74` | Successful records draw RNG. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Dispatch nonzero records. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative activity calls the second entry without saving X and Y. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Resubmit a positive record only when display bit 7 is set. |
| `80:F9E9` | `59 A5 39` | encoded | `39:A559` | `80:F9E8` | Long call to the bank $39 phase controller. |
| `80:FCBB` | `93 E4 13` | encoded | `13:E493` | `80:FCBA` | Parent ID $57 in bank $13. |
| `80:F91E` | `E8 F9` | `80` | `80:F9E8` | `80:DCBD` | Projectile $23, byte offset $46 into $F8D8. |
| `39:A55E` | `83 A5` | `39` | `39:A583` | `39:A55B` | Phase $00, Subtype initialization |
| `39:A560` | `1C A6` | `39` | `39:A61C` | `39:A55B` | Phase $02, Owner gate |
| `39:A562` | `5F A9` | `39` | `39:A95F` | `39:A55B` | Phase $04, Removal |
| `39:A564` | `6A A5` | `39` | `39:A56A` | `39:A55B` | Phase $06, Phase 6 countdown |
| `39:A566` | `76 A5` | `39` | `39:A576` | `39:A55B` | Phase $08, Phase 8 resume |
| `39:A568` | `7C A5` | `39` | `39:A57C` | `39:A55B` | Phase $0A, Phase $0A and common resume |
| `39:A588` | `90 A5` | `39` | `39:A590` | `39:A585` | Subtype init $00, Single setup |
| `39:A58A` | `B8 A5` | `39` | `39:A5B8` | `39:A585` | Subtype init $02, Droplet setup |
| `39:A58C` | `F0 A5` | `39` | `39:A5F0` | `39:A585` | Subtype init $04, Pair setup |
| `39:A58E` | `90 A5` | `39` | `39:A590` | `39:A585` | Subtype init $06, Single setup |
| `39:A62B` | `33 A6` | `39` | `39:A633` | `39:A628` | Subtype update $00, Single update and combat |
| `39:A62D` | `FD A6` | `39` | `39:A6FD` | `39:A628` | Subtype update $02, Droplet update |
| `39:A62F` | `38 A7` | `39` | `39:A738` | `39:A628` | Subtype update $04, Pair update and combat |
| `39:A631` | `33 A6` | `39` | `39:A633` | `39:A628` | Subtype update $06, Single update and combat |
| `39:A65D` | `61 A6` | `39` | `39:A661` | `39:A635` | Single step $00, Charge |
| `39:A65F` | `A8 A6` | `39` | `39:A6A8` | `39:A635` | Single step $02, Flight and ceiling split |
| `39:A786` | `8C A7` | `39` | `39:A78C` | `39:A73A` | Pair step $00, Begin paired fall |
| `39:A788` | `B4 A7` | `39` | `39:A7B4` | `39:A73A` | Pair step $02, Fall pass |
| `39:A78A` | `76 A8` | `39` | `39:A876` | `39:A73A` | Pair step $04, Rebound dispatch |
| `39:A87B` | `81 A8` | `39` | `39:A881` | `39:A878` | Bounce step $00, Prepare rebound |
| `39:A87D` | `AA A8` | `39` | `39:A8AA` | `39:A878` | Bounce step $02, Airborne tests |
| `39:A87F` | `4C A9` | `39` | `39:A94C` | `39:A878` | Bounce step $04, Reset rebound |
| `80:FADD` | `BA FC` | `80` | `80:FCBA` | `80:DD24` | Actor $57, byte offset $AE into $FA2F. |
| `13:E49A` | `41 E6` | `13` | `13:E641` | `13:E495` | Toxic Seahorse combat, phase 2. |
| `13:E8A5` | `AD E8` | `13` | `13:E8AD` | `13:E8A2` | Single attack opening countdown. |
| `13:E6CC` | `A0 E8` | `13` | `13:E8A0` | `13:E64B` | Single action 4. |
| `13:E6D0` | `28 E9` | `13` | `13:E928` | `13:E64B` | Paired action 8. |
| `13:E92F` | `42 E9` | `13` | `13:E942` | `13:E92A` | Paired substep 2, emission test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:D6F8

Accelerated motion

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C           ; Subtract unsigned +$1E from signed vertical velocity using reverse subtraction then negation.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A           ; Do the same for X using +$1F.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A
02:D717  16   8   BRA $02:D78F      ; Join constant motion after status save.
```

### 02:D78E

Fixed-point integration

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save flags on direct entry.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add X velocity to fractional and low integer bytes.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Sign extend into high X using carry.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract Y velocity, so positive words move upward.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate borrow into high Y.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore original widths.
```

### 02:D8DE

Projectile allocation

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Search for zero header words.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Stride $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Exclusive limit $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns A=1 and Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Free record

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set receiver 3 before returning.
02:D8FF   8  16   SEP #$22          ; Success sets Z with M8 X16.
02:D901   8  16   RTL
```

### 02:D933

Release projectile

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the header word and words at +$02, +$0E and +$2C. Fractional positions persist.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:E13F

Reorient toward player

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Subtract integer X from the player coordinate.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; BPL includes equality.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Negative clears facing bit 6.
02:E150   8   8   BRA $02:E156
```

### 02:E152

Nonnegative facing difference

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit 6.
02:E156   8   8   PLP
```

### 04:C0F7

Terrain resolution

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20
04:C0FD  16  16   BEQ $04:C114      ; Zero descriptor skips both probes.
04:C0FF  16  16   TDC
04:C100  16  16   TAX
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Temporarily direct page zero with object address in X.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00
04:C10C  16  16   STA $2B,X         ; Clear the contact byte preserving +$2C.
04:C10E  16  16   JSR $C1E5         ; Horizontal probe.
04:C111  16  16   JSR $C126         ; Vertical probe.
04:C114  16  16   PLD               ; Restore D and status.
04:C115  16  16   PLP
```

### 13:E493

Parent phase

```asm
; Source    M   X   Instruction       Interpretation
13:E493   8   8   LDX $01
13:E495   8   8   JMP ($E498,X)     ; Read a word at phase offset in $E498.
```

### 13:E641

Parent combat

```asm
; Source    M   X   Instruction       Interpretation
13:E641   8   8   JSL $04D8D5       ; Shared combat service.
13:E645   8   8   JSL $02DF64       ; Common timer and state handling.
13:E649   8   8   LDX $02
13:E64B   8   8   JSR ($E6C8,X)     ; Select action using the byte at +$02.
```

### 13:E6AD

Mirror owner state

```asm
; Source    M   X   Instruction       Interpretation
13:E6AD   8   8   LDA $01
13:E6AF   8   8   STA $1F54         ; Expose phase to children.
13:E6B2   8   8   LDA $02
13:E6B4   8   8   STA $1F55         ; Expose action.
13:E6B7   8   8   LDA $03
13:E6B9   8   8   STA $1F56         ; Expose substep before submission.
13:E6BC   8   8   JSL $02D636       ; Submit parent.
13:E6C0   8   8   JSL $04B94A       ; Advance owner sequence.
13:E6C4   8   8   JML $04BCA2       ; Refresh sequence-linked state.
```

### 13:E8A0

Single substep

```asm
; Source    M   X   Instruction       Interpretation
13:E8A0   8   8   LDX $03
13:E8A2   8   8   JMP ($E8A5,X)     ; Substep zero selects the countdown.
```

### 13:E8AD

Request a single

```asm
; Source    M   X   Instruction       Interpretation
13:E8AD   8   8   DEC $39           ; Predecrement the parent timer.
13:E8AF   8   8   BNE $13:E8C2
13:E8B1   8   8   LDA #$02
13:E8B3   8   8   STA $03
13:E8B5   8   8   LDA #$1E
13:E8B7   8   8   STA $39           ; Reload 30 before the request.
13:E8B9   8   8   JSR $EA04         ; Attempt one projectile.
13:E8BC   8   8   LDA #$06
13:E8BE   8   8   JSL $04B967       ; Continue to sequence 6 even on failure.
13:E8C2   8   8   RTS
```

### 13:E928

Pair substep

```asm
; Source    M   X   Instruction       Interpretation
13:E928   8   8   LDX $03
13:E92A   8   8   JMP ($E92D,X)     ; Substep 2 selects the marker test.
```

### 13:E942

Request a pair

```asm
; Source    M   X   Instruction       Interpretation
13:E942   8   8   LDA $0F
13:E944   8   8   BIT #$40
13:E946   8   8   BEQ $13:E959      ; Require marker bit 6.
13:E948   8   8   JSR $E9DC         ; Attempt two ordered allocations.
13:E94B   8   8   LDA #$74
13:E94D   8   8   JSL $01802B       ; Issue control request $74.
13:E951   8   8   LDA #$08
13:E953   8   8   STA $39           ; Set eight ticks and advance the parent even if no slot was available.
13:E955   8   8   LDA #$04
13:E957   8   8   STA $03
13:E959   8   8   RTS
```

### 13:E9DC

Paired factory

```asm
; Source    M   X   Instruction       Interpretation
13:E9DC   8   8   REP #$10
13:E9DE   8  16   JSL $02D8DE       ; Search the projectile pool.
13:E9E2   8  16   BNE $13:EA1E      ; If full do not attempt the second record.
13:E9E4   8  16   JSR $EA21         ; Seed the first pair member.
13:E9E7   8  16   LDA #$04
13:E9E9   8  16   STA $000B,X
13:E9EC   8  16   STZ $0036,X       ; Index zero.
13:E9EF   8  16   JSL $02D8DE       ; Search again after publishing the first.
13:E9F3   8  16   BNE $13:EA1E      ; Failure leaves the first alive.
13:E9F5   8  16   JSR $EA21         ; Seed second member.
13:E9F8   8  16   LDA #$04
13:E9FA   8  16   STA $000B,X
13:E9FD   8  16   LDA #$01
13:E9FF   8  16   STA $0036,X       ; Index one.
13:EA02   8  16   BRA $13:EA1E
```

### 13:EA04

Single factory

```asm
; Source    M   X   Instruction       Interpretation
13:EA04   8   8   REP #$10
13:EA06   8  16   JSL $02D8DE       ; Search the same pool.
13:EA0A   8  16   BNE $13:EA1E      ; Failure skips every write.
13:EA0C   8  16   JSR $EA21         ; Common projectile setup.
13:EA0F   8  16   STZ $000B,X       ; Subtype zero.
13:EA12   8  16   REP #$20
13:EA14  16  16   LDA $05
13:EA16  16  16   STA $0005,X       ; Replace the common muzzle offset with the parent integer X and Y.
13:EA19  16  16   LDA $08
13:EA1B  16  16   STA $0008,X
13:EA1E  16  16   SEP #$30          ; All paths restore byte widths.
13:EA20   8   8   RTS
```

### 13:EA21

Common parent setup

```asm
; Source    M   X   Instruction       Interpretation
13:EA21   8  16   REP #$10
13:EA23   8  16   INC $0000,X       ; Activate the free record.
13:EA26   8  16   LDA #$23
13:EA28   8  16   STA $000A,X       ; Set projectile ID $23.
13:EA2B   8  16   LDA $11
13:EA2D   8  16   ORA $38
13:EA2F   8  16   CLC
13:EA30   8  16   ADC #$02
13:EA32   8  16   STA $0011,X       ; Combine parent flags and saved bits before adding 2.
13:EA35   8  16   LDA $18
13:EA37   8  16   STA $0018,X
13:EA3A   8  16   LDA $16
13:EA3C   8  16   INC A
13:EA3D   8  16   STA $0016,X       ; Use parent group plus one.
13:EA40   8  16   REP #$20
13:EA42  16  16   LDA $11
13:EA44  16  16   BIT #$0040
13:EA47  16  16   BEQ $13:EA4E      ; Facing selects horizontal offset.
13:EA49  16  16   LDA #$0020
13:EA4C  16  16   BRA $13:EA51
```

### 13:EA4E

Position and backlink

```asm
; Source    M   X   Instruction       Interpretation
13:EA4E  16  16   LDA #$FFE0        ; Facing clear gives -32, otherwise +32.
13:EA51  16  16   CLC
13:EA52  16  16   ADC $05
13:EA54  16  16   STA $0005,X
13:EA57  16  16   LDA $08
13:EA59  16  16   SEC
13:EA5A  16  16   SBC #$0026        ; Set Y to parent Y minus 38.
13:EA5D  16  16   STA $0008,X
13:EA60  16  16   TDC
13:EA61  16  16   STA $0038,X       ; Store owner direct page. Integer stores preserve fractional bytes.
13:EA64  16  16   SEP #$20
13:EA66   8  16   RTS
```

### 39:A559

Primary phase dispatch

```asm
; Source    M   X   Instruction       Interpretation
39:A559   8   8   LDX $01           ; Phase is already a byte offset.
39:A55B   8   8   JMP ($A55E,X)     ; Six program-bank words, no local bounds check.
```

### 39:A56A

Phase 6 countdown

```asm
; Source    M   X   Instruction       Interpretation
39:A56A   8   8   LDA $33
39:A56C   8   8   BMI $39:A572      ; Negative special status bypasses the decrement.
39:A56E   8   8   DEC $30
39:A570   8   8   BNE $39:A580      ; Nonzero result resumes active processing.
39:A572   8   8   JML $02DB3F       ; External status transition.
```

### 39:A576

Phase 8 resume

```asm
; Source    M   X   Instruction       Interpretation
39:A576   8   8   LDA #$02
39:A578   8   8   STA $01           ; Restore phase 2 before entering active handling.
39:A57A   8   8   BRA $39:A580
```

### 39:A57C

Phase $0A and common resume

```asm
; Source    M   X   Instruction       Interpretation
39:A57C   8   8   JSL $02DDFE       ; Run the external status helper.
39:A580   8   8   JMP $A61C         ; Jump into the owner gate.
```

### 39:A583

Subtype initialization

```asm
; Source    M   X   Instruction       Interpretation
39:A583   8   8   LDX $0B
39:A585   8   8   JMP ($A588,X)     ; Four words for byte offsets 0, 2, 4 and 6.
```

### 39:A590

Single setup

```asm
; Source    M   X   Instruction       Interpretation
39:A590   8   8   LDA #$04
39:A592   8   8   STA $26           ; Contact 4, HP 16, receiver 2.
39:A594   8   8   LDA #$10
39:A596   8   8   STA $27
39:A598   8   8   LDA #$02
39:A59A   8   8   STA $28
39:A59C   8   8   STZ $30           ; Clear timer.
39:A59E   8   8   LDA #$04
39:A5A0   8   8   STA $12
39:A5A2   8   8   LDA $11
39:A5A4   8   8   STA $10           ; Cache initial flags.
39:A5A6   8   8   LDA #$02
39:A5A8   8   8   STA $01
39:A5AA   8   8   LDA #$50
39:A5AC   8   8   STA $20           ; Install $EF50 as two bytes.
39:A5AE   8   8   LDA #$EF
39:A5B0   8   8   STA $21
39:A5B2   8   8   LDA #$01
39:A5B4   8   8   JML $04B967       ; Select sequence 1.
```

### 39:A5B8

Droplet setup

```asm
; Source    M   X   Instruction       Interpretation
39:A5B8   8   8   LDX $36
39:A5BA   8   8   LDA $EF6E,X       ; Index a signed byte table at $06EF6E.
39:A5BD   8   8   STA $1B
39:A5BF   8   8   LDA #$02
39:A5C1   8   8   STA $26           ; Both contact and HP are 2. Keep allocator receiver 3.
39:A5C3   8   8   STA $27
39:A5C5   8   8   STZ $30
39:A5C7   8   8   LDA $11
39:A5C9   8   8   BIT #$40
39:A5CB   8   8   BEQ $39:A5D4      ; Negate speed only if facing bit $40 is set.
39:A5CD   8   8   LDA $1B
39:A5CF   8   8   EOR #$FF
39:A5D1   8   8   INC A
39:A5D2   8   8   STA $1B
39:A5D4   8   8   STZ $1A           ; Zero fraction and vertical speed, replacing inherited X speed.
39:A5D6   8   8   STZ $1C
39:A5D8   8   8   STZ $1D
39:A5DA   8   8   LDA #$5A
39:A5DC   8   8   STA $20           ; Install $EF5A.
39:A5DE   8   8   LDA #$EF
39:A5E0   8   8   STA $21
39:A5E2   8   8   LDA #$40
39:A5E4   8   8   STA $1E           ; Vertical deceleration $40.
39:A5E6   8   8   LDA #$02
39:A5E8   8   8   STA $01
39:A5EA   8   8   LDA #$00
39:A5EC   8   8   JML $04B967       ; Select sequence 0.
```

### 39:A5F0

Pair setup

```asm
; Source    M   X   Instruction       Interpretation
39:A5F0   8   8   LDA #$04
39:A5F2   8   8   STA $26           ; Contact 4, HP 16, receiver 2.
39:A5F4   8   8   LDA #$10
39:A5F6   8   8   STA $27
39:A5F8   8   8   LDA #$02
39:A5FA   8   8   STA $28
39:A5FC   8   8   STZ $30
39:A5FE   8   8   LDA #$04
39:A600   8   8   STA $12
39:A602   8   8   LDA $11
39:A604   8   8   STA $10           ; Save parent-derived flags.
39:A606   8   8   LDA #$06
39:A608   8   8   STA $35           ; Initialize six cycles for both members.
39:A60A   8   8   LDA #$64
39:A60C   8   8   STA $20           ; Install $EF64.
39:A60E   8   8   LDA #$EF
39:A610   8   8   STA $21
39:A612   8   8   LDA #$02
39:A614   8   8   STA $01
39:A616   8   8   LDA #$03
39:A618   8   8   JML $04B967       ; Select sequence 3.
```

### 39:A61C

Owner gate

```asm
; Source    M   X   Instruction       Interpretation
39:A61C   8   8   LDA $1F54
39:A61F   8   8   CMP #$04
39:A621   8   8   BNE $39:A626      ; Only owner phase 4 queues removal here.
39:A623   8   8   STA $01           ; Copy 4 to phase without clearing +$03. That affects cleanup.
39:A625   8   8   RTL
```

### 39:A626

Live dispatch

```asm
; Source    M   X   Instruction       Interpretation
39:A626   8   8   LDX $0B
39:A628   8   8   JMP ($A62B,X)     ; Same four subtype offsets as initialization.
```

### 39:A633

Single update and combat

```asm
; Source    M   X   Instruction       Interpretation
39:A633   8   8   LDX $02
39:A635   8   8   JSR ($A65D,X)     ; Update even if it queues retirement.
39:A638   8   8   JSL $04CB74       ; Weapon pass before player contact and display refresh.
39:A63C   8   8   BMI $39:A647      ; Negative result forces fragmentation.
39:A63E   8   8   BEQ $39:A651      ; Zero bypasses the column filter.
39:A640   8   8   JSR $A96D         ; Check the accepted weapon column.
39:A643   8   8   BCC $39:A651      ; Carry clear keeps normal processing.
39:A645   8   8   BRA $39:A64A
```

### 39:A647

Single hit retirement

```asm
; Source    M   X   Instruction       Interpretation
39:A647   8   8   JSR $A986         ; Force the ordinary fragment path.
39:A64A   8   8   STZ $03           ; Clear +$03 to suppress a second cleanup effect.
39:A64C   8   8   LDA #$04
39:A64E   8   8   STA $01
39:A650   8   8   RTL
```

### 39:A651

Single submission

```asm
; Source    M   X   Instruction       Interpretation
39:A651   8   8   JSL $04CB31       ; Player contact pass.
39:A655   8   8   JSL $02D636       ; Update display.
39:A659   8   8   JML $04B94A       ; Advance sequence after the marker test.
```

### 39:A661

Charge

```asm
; Source    M   X   Instruction       Interpretation
39:A661   8   8   LDA $03
39:A663   8   8   BNE $39:A672      ; A latched marker enters waiting.
39:A665   8   8   LDA $0F
39:A667   8   8   BPL $39:A6A7      ; A nonnegative marker keeps charging.
39:A669   8   8   INC $03           ; Latch once, without testing the owner on this tick.
39:A66B   8   8   LDA #$02
39:A66D   8   8   JSL $04B967       ; Select sequence 2.
39:A671   8   8   RTS
```

### 39:A672

Wait for launch

```asm
; Source    M   X   Instruction       Interpretation
39:A672   8   8   LDA $1F56
39:A675   8   8   CMP #$06
39:A677   8   8   BEQ $39:A680      ; Owner substep 6 suffices.
39:A679   8   8   LDA $1F55
39:A67C   8   8   CMP #$0A
39:A67E   8   8   BNE $39:A6A7      ; Otherwise require owner action $0A.
39:A680   8   8   LDA $11
39:A682   8   8   BIT #$40
39:A684   8   8   BNE $39:A68A
39:A686   8   8   LDA #$18          ; Facing clear selects direction $18.
39:A688   8   8   BRA $39:A68C
```

### 39:A68A

Launch

```asm
; Source    M   X   Instruction       Interpretation
39:A68A   8   8   LDA #$08          ; Facing set selects direction 8.
39:A68C   8   8   ASL A             ; Four-byte stride indexes a velocity pair.
39:A68D   8   8   ASL A
39:A68E   8   8   TAX
39:A68F   8   8   REP #$20
39:A691  16   8   LDA $E18E,X       ; At $06E18E the two offsets give signed X speeds +$0200 or -$0200 and zero Y.
39:A694  16   8   STA $1A
39:A696  16   8   LDA $E190,X
39:A699  16   8   STA $1C
39:A69B  16   8   SEP #$20
39:A69D   8   8   LDA #$02
39:A69F   8   8   STA $02           ; Select motion step 2.
39:A6A1   8   8   LDA #$03
39:A6A3   8   8   JSL $04B967       ; Select sequence 3. Movement begins next dispatch.
39:A6A7   8   8   RTS
```

### 39:A6A8

Flight and ceiling split

```asm
; Source    M   X   Instruction       Interpretation
39:A6A8   8   8   JSL $02D78E       ; Integrate constant velocity.
39:A6AC   8   8   JSL $04C0F7       ; Resolve terrain.
39:A6B0   8   8   LDA $2B
39:A6B2   8   8   BEQ $39:A6D5      ; No contact returns.
39:A6B4   8   8   BIT #$08
39:A6B6   8   8   BEQ $39:A6D6      ; Ceiling bit 8 wins over all other flags.
39:A6B8   8   8   LDA #$02
39:A6BA   8   8   STA $36           ; Begin at index 2.
39:A6BC   8   8   JSR $A9F8         ; First droplet request.
39:A6BF   8   8   JSR $A9F8         ; Second request.
39:A6C2   8   8   JSR $A9F8         ; Third request.
39:A6C5   8   8   JSR $A9F8         ; Fourth request.
39:A6C8   8   8   LDA #$3B
39:A6CA   8   8   STA $39
39:A6CC   8   8   JSR $A9AD         ; Request a splash after all attempts.
39:A6CF   8   8   LDA #$04
39:A6D1   8   8   STA $01           ; Mark phase 4 but still return through combat.
39:A6D3   8   8   STZ $03
39:A6D5   8   8   RTS
```

### 39:A6D6

Other nonzero contact

```asm
; Source    M   X   Instruction       Interpretation
39:A6D6   8   8   LDA $11
39:A6D8   8   8   EOR #$40          ; Toggle facing.
39:A6DA   8   8   STA $11
39:A6DC   8   8   LDX #$1C
39:A6DE   8   8   LDA $1B
39:A6E0   8   8   BMI $39:A6E4      ; Negative prior X speed uses index $1C, otherwise $64.
39:A6E2   8   8   LDX #$64
39:A6E4   8   8   REP #$20
39:A6E6  16   8   LDA $06E18E,X     ; Signed X becomes +496 or -496 subpixels. Vertical word is +124, subtracted by movement.
39:A6EA  16   8   STA $1A
39:A6EC  16   8   LDA $06E190,X
39:A6F0  16   8   STA $1C
39:A6F2  16   8   SEP #$20
39:A6F4   8   8   STZ $36           ; Start index zero.
39:A6F6   8   8   JSR $A9F8         ; First droplet attempt.
39:A6F9   8   8   JMP $A9F8         ; Tail-call the second and keep the parent alive.
```

### 39:A6FC

Isolated RTS

```asm
; Source    M   X   Instruction       Interpretation
39:A6FC   8   8   RTS               ; Return byte between the droplet tail jump and the next table target. No entry path established.
```

### 39:A6FD

Droplet update

```asm
; Source    M   X   Instruction       Interpretation
39:A6FD   8   8   JSR $A70C         ; Integrate and test floor.
39:A700   8   8   JSL $02D636       ; Refresh display even on the retirement tick.
39:A704   8   8   JSL $04CB31       ; Check player contact without a weapon pass.
39:A708   8   8   JML $04B94A       ; Advance sequence.
```

### 39:A70C

Droplet flight

```asm
; Source    M   X   Instruction       Interpretation
39:A70C   8   8   JSL $02D6F8       ; Apply acceleration then move.
39:A710   8   8   JSL $04C0F7       ; Check terrain.
39:A714   8   8   LDA $2B
39:A716   8   8   BIT #$04
39:A718   8   8   BNE $39:A733      ; Floor bit 4 queues retirement.
39:A71A   8   8   REP #$20
39:A71C  16   8   LDA $1A
39:A71E  16   8   BEQ $39:A730      ; Zero horizontal speed remains zero.
39:A720  16   8   BPL $39:A72A
39:A722  16   8   CLC
39:A723  16   8   ADC #$0010        ; Add 16 subpixels to a negative X speed.
39:A726  16   8   STA $1A
39:A728  16   8   BRA $39:A730
```

### 39:A72A

Positive speed

```asm
; Source    M   X   Instruction       Interpretation
39:A72A  16   8   SEC
39:A72B  16   8   SBC #$0010        ; Subtract 16 from a positive X speed. Both signs return with M8.
39:A72E  16   8   STA $1A
39:A730  16   8   SEP #$20
39:A732   8   8   RTS
```

### 39:A733

Droplet floor

```asm
; Source    M   X   Instruction       Interpretation
39:A733   8   8   LDA #$04
39:A735   8   8   STA $01           ; Queue phase 4 before returning to display and contact.
39:A737   8   8   RTS
```

### 39:A738

Pair update and combat

```asm
; Source    M   X   Instruction       Interpretation
39:A738   8   8   LDX $02
39:A73A   8   8   JSR ($A786,X)     ; Three words for start, fall and rebounds.
39:A73D   8   8   JSL $04CB74       ; Weapon pass after the selected step.
39:A741   8   8   BMI $39:A74C      ; Negative result takes the ordinary fragment path.
39:A743   8   8   BEQ $39:A756      ; Zero allows the touch test.
39:A745   8   8   JSR $A96D         ; Apply the same column rules as the single.
39:A748   8   8   BCC $39:A756      ; Clear carry preserves touch handling.
39:A74A   8   8   BRA $39:A74F
```

### 39:A74C

Pair hit retirement

```asm
; Source    M   X   Instruction       Interpretation
39:A74C   8   8   JSR $A986         ; Force ordinary fragments.
39:A74F   8   8   STZ $03           ; Clear +$03 and queue removal.
39:A751   8   8   LDA #$04
39:A753   8   8   STA $01
39:A755   8   8   RTL
```

### 39:A756

Pair contact

```asm
; Source    M   X   Instruction       Interpretation
39:A756   8   8   JSL $04CB31       ; Test player contact.
39:A75A   8   8   BEQ $39:A77E      ; Zero skips the spray.
39:A75C   8   8   REP #$20
39:A75E  16   8   STZ $0000
39:A761  16   8   JSR $AA37         ; Center spray.
39:A764  16   8   LDA #$0004
39:A767  16   8   STA $0000
39:A76A  16   8   JSR $AA37         ; Spray at X +4.
39:A76D  16   8   LDA #$FFFC
39:A770  16   8   STA $0000
39:A773  16   8   JSR $AA37         ; Spray at X -4.
39:A776  16   8   SEP #$20
39:A778   8   8   LDA #$04
39:A77A   8   8   STA $01           ; Queue removal.
39:A77C   8   8   STZ $03
39:A77E   8   8   JSL $02D636       ; Submit on both paths.
39:A782   8   8   JML $04B94A       ; Advance again after the fall routine or once on other paths.
```

### 39:A78C

Begin paired fall

```asm
; Source    M   X   Instruction       Interpretation
39:A78C   8   8   LDA #$FC
39:A78E   8   8   STA $1B           ; Signed integer speed -4.
39:A790   8   8   LDA $11
39:A792   8   8   BIT #$40
39:A794   8   8   BEQ $39:A79D      ; Set bit 6 negates that to +4.
39:A796   8   8   LDA $1B
39:A798   8   8   EOR #$FF
39:A79A   8   8   INC A
39:A79B   8   8   STA $1B
39:A79D   8   8   STZ $1A           ; Clear fractional X velocity and vertical velocity.
39:A79F   8   8   STZ $1C
39:A7A1   8   8   STZ $1D
39:A7A3   8   8   LDA #$40
39:A7A5   8   8   STA $1E           ; Set vertical deceleration 64.
39:A7A7   8   8   LDA #$02
39:A7A9   8   8   STA $02           ; Enter step 2.
39:A7AB   8   8   STZ $03
39:A7AD   8   8   LDA #$02
39:A7AF   8   8   JSL $04B967       ; Select sequence 2.
39:A7B3   8   8   RTS
```

### 39:A7B4

Fall pass

```asm
; Source    M   X   Instruction       Interpretation
39:A7B4   8   8   JSR $A7C0         ; Motion and terrain.
39:A7B7   8   8   JSL $02D636       ; Refresh visibility before outer combat.
39:A7BB   8   8   JSL $04B94A       ; Advance here before the second potential advance at $A782.
39:A7BF   8   8   RTS
```

### 39:A7C0

Falling contact priority

```asm
; Source    M   X   Instruction       Interpretation
39:A7C0   8   8   JSL $02D6F8       ; Accelerate and move.
39:A7C4   8   8   JSL $04C0F7       ; Check terrain.
39:A7C8   8   8   LDA $2B
39:A7CA   8   8   BIT #$04
39:A7CC   8   8   BNE $39:A816      ; Floor overrides simultaneous side bits.
39:A7CE   8   8   BIT #$03
39:A7D0   8   8   BNE $39:A7EB      ; Either side takes the first reflection path.
39:A7D2   8   8   REP #$20
39:A7D4  16   8   LDA $1A
39:A7D6  16   8   BEQ $39:A7E8
39:A7D8  16   8   BPL $39:A7E2
39:A7DA  16   8   CLC
39:A7DB  16   8   ADC #$0010        ; Negative speed increases by 16 subpixels when clear.
39:A7DE  16   8   STA $1A
39:A7E0  16   8   BRA $39:A7E8
```

### 39:A7E2

Positive fall speed

```asm
; Source    M   X   Instruction       Interpretation
39:A7E2  16   8   SEC
39:A7E3  16   8   SBC #$0010        ; Decrease positive speed by 16. Zero bypasses both adjustments.
39:A7E6  16   8   STA $1A
39:A7E8  16   8   SEP #$20
39:A7EA   8   8   RTS
```

### 39:A7EB

First side reflection

```asm
; Source    M   X   Instruction       Interpretation
39:A7EB   8   8   LDA $11
39:A7ED   8   8   ORA #$40          ; Force bit 6 on regardless of its previous value.
39:A7EF   8   8   STA $11
39:A7F1   8   8   REP #$20
39:A7F3  16   8   LDA $1A
39:A7F5  16   8   EOR #$FFFF        ; Negate actual X velocity independently.
39:A7F8  16   8   INC A
39:A7F9  16   8   STA $1A
39:A7FB  16   8   STZ $0000
39:A7FE  16   8   JSR $AA37         ; Center spray.
39:A801  16   8   LDA #$0004
39:A804  16   8   STA $0000
39:A807  16   8   JSR $AA37         ; Right spray.
39:A80A  16   8   LDA #$FFFC
39:A80D  16   8   STA $0000
39:A810  16   8   JSR $AA37         ; Left spray.
39:A813  16   8   SEP #$20
39:A815   8   8   RTS
```

### 39:A816

Initial landing

```asm
; Source    M   X   Instruction       Interpretation
39:A816   8   8   REP #$20
39:A818  16   8   STZ $0000
39:A81B  16   8   JSR $AA37         ; Center spray.
39:A81E  16   8   LDA #$0004
39:A821  16   8   STA $0000
39:A824  16   8   JSR $AA37         ; Right spray.
39:A827  16   8   LDA #$FFFC
39:A82A  16   8   STA $0000
39:A82D  16   8   JSR $AA37         ; Left spray.
39:A830  16   8   LDA $08
39:A832  16   8   CLC
39:A833  16   8   ADC #$0009        ; Temporarily move Y down 9.
39:A836  16   8   STA $08
39:A838  16   8   SEP #$20
39:A83A   8   8   LDA #$BB
39:A83C   8   8   STA $39
39:A83E   8   8   JSR $A9AD         ; Splash helper subtracts 4, giving net Y +5.
39:A841   8   8   REP #$20
39:A843  16   8   LDA $08
39:A845  16   8   SEC
39:A846  16   8   SBC #$0009
39:A849  16   8   STA $08           ; Restore Y.
39:A84B  16   8   SEP #$20
39:A84D   8   8   LDA #$04
39:A84F   8   8   STA $02           ; Begin rebounds.
39:A851   8   8   LDA $36
39:A853   8   8   BNE $39:A875      ; Index 1 skips the fixed X launch.
```

### 39:A855

First member launch

```asm
; Source    M   X   Instruction       Interpretation
39:A855   8   8   REP #$20
39:A857  16   8   LDA #$0480
39:A85A  16   8   STA $1C           ; Upward word $0480.
39:A85C  16   8   LDA #$0150
39:A85F  16   8   STA $1A           ; Horizontal magnitude $0150.
39:A861  16   8   SEP #$20
39:A863   8   8   LDA $11
39:A865   8   8   BIT #$40
39:A867   8   8   BNE $39:A875      ; Facing set keeps the positive value.
39:A869   8   8   REP #$20
39:A86B  16   8   LDA $1A
39:A86D  16   8   EOR #$FFFF
39:A870  16   8   INC A
39:A871  16   8   STA $1A
39:A873  16   8   SEP #$20
39:A875   8   8   RTS
```

### 39:A876

Rebound dispatch

```asm
; Source    M   X   Instruction       Interpretation
39:A876   8   8   LDX $03
39:A878   8   8   JMP ($A87B,X)     ; Three substep words selected by +$03.
```

### 39:A881

Prepare rebound

```asm
; Source    M   X   Instruction       Interpretation
39:A881   8   8   LDA $36
39:A883   8   8   REP #$20
39:A885  16   8   BEQ $39:A89A      ; Zero index reuses existing X velocity. REP does not change Z.
39:A887  16   8   LDA $09DD
39:A88A  16   8   CMP $05           ; Compare player integer X against projectile X.
39:A88C  16   8   BMI $39:A895      ; Negative difference chooses -384. Equality chooses +384 subpixels.
39:A88E  16   8   LDA #$0180
39:A891  16   8   STA $1A
39:A893  16   8   BRA $39:A89A
```

### 39:A895

Arm rebound

```asm
; Source    M   X   Instruction       Interpretation
39:A895  16   8   LDA #$FE80        ; Negative direction for member 1.
39:A898  16   8   STA $1A
39:A89A  16   8   LDA #$0480
39:A89D  16   8   STA $1C           ; Both indices receive upward speed $0480.
39:A89F  16   8   SEP #$20
39:A8A1   8   8   LDA #$40
39:A8A3   8   8   STA $1E           ; Reapply vertical deceleration $40.
39:A8A5   8   8   LDA #$02
39:A8A7   8   8   STA $03           ; Enter airborne substep 2.
39:A8A9   8   8   RTS
```

### 39:A8AA

Airborne tests

```asm
; Source    M   X   Instruction       Interpretation
39:A8AA   8   8   JSL $02D6F8       ; Integrate acceleration and position.
39:A8AE   8   8   JSL $04C0F7       ; Resolve terrain.
39:A8B2   8   8   LDA $2B
39:A8B4   8   8   BIT #$04
39:A8B6   8   8   BNE $39:A910      ; Floor first.
39:A8B8   8   8   LDA $2B
39:A8BA   8   8   BIT #$03
39:A8BC   8   8   BEQ $39:A8E4      ; Neither side means return.
39:A8BE   8   8   LDA $36
39:A8C0   8   8   BNE $39:A8E5      ; Member 1 redirects instead of retiring.
39:A8C2   8   8   REP #$20
39:A8C4  16   8   STZ $0000
39:A8C7  16   8   JSR $AA37         ; Center spray.
39:A8CA  16   8   LDA #$0004
39:A8CD  16   8   STA $0000
39:A8D0  16   8   JSR $AA37         ; Right spray.
39:A8D3  16   8   LDA #$FFFC
39:A8D6  16   8   STA $0000
39:A8D9  16   8   JSR $AA37         ; Left spray.
39:A8DC  16   8   SEP #$20
39:A8DE   8   8   LDA #$04
39:A8E0   8   8   STA $01           ; Member 0 queues retirement on a wall.
39:A8E2   8   8   STZ $03
39:A8E4   8   8   RTS
```

### 39:A8E5

Second member wall

```asm
; Source    M   X   Instruction       Interpretation
39:A8E5   8   8   REP #$20
39:A8E7  16   8   LDA $1A
39:A8E9  16   8   EOR #$FFFF
39:A8EC  16   8   INC A
39:A8ED  16   8   STA $1A           ; Negate X speed.
39:A8EF  16   8   STZ $0000
39:A8F2  16   8   JSR $AA37         ; Center spray.
39:A8F5  16   8   LDA #$0004
39:A8F8  16   8   STA $0000
39:A8FB  16   8   JSR $AA37         ; Right spray.
39:A8FE  16   8   LDA #$FFFC
39:A901  16   8   STA $0000
39:A904  16   8   JSR $AA37         ; Left spray.
39:A907  16   8   SEP #$20
39:A909   8   8   LDA $11
39:A90B   8   8   EOR #$40          ; Toggle facing only after spray creation.
39:A90D   8   8   STA $11
39:A90F   8   8   RTS
```

### 39:A910

Rebound landing

```asm
; Source    M   X   Instruction       Interpretation
39:A910   8   8   REP #$20
39:A912  16   8   STZ $0000
39:A915  16   8   JSR $AA37         ; Center spray.
39:A918  16   8   LDA #$0004
39:A91B  16   8   STA $0000
39:A91E  16   8   JSR $AA37         ; Right spray.
39:A921  16   8   LDA #$FFFC
39:A924  16   8   STA $0000
39:A927  16   8   JSR $AA37         ; Left spray.
39:A92A  16   8   LDA $08
39:A92C  16   8   CLC
39:A92D  16   8   ADC #$0009
39:A930  16   8   STA $08           ; Apply temporary Y +9.
39:A932  16   8   SEP #$20
39:A934   8   8   LDA #$BB
39:A936   8   8   STA $39
39:A938   8   8   JSR $A9AD         ; Request splash at net Y +5.
39:A93B   8   8   REP #$20
39:A93D  16   8   LDA $08
39:A93F  16   8   SEC
39:A940  16   8   SBC #$0009
39:A943  16   8   STA $08           ; Restore Y.
39:A945  16   8   SEP #$20
39:A947   8   8   LDA #$04
39:A949   8   8   STA $03           ; Select substep 4 for next update.
39:A94B   8   8   RTS
```

### 39:A94C

Reset rebound

```asm
; Source    M   X   Instruction       Interpretation
39:A94C   8   8   STZ $03           ; Clear the substep.
39:A94E   8   8   JSL $02E13F       ; Face player using integer X.
39:A952   8   8   LDA $36
39:A954   8   8   BEQ $39:A95E      ; Member 0 skips the budget.
39:A956   8   8   DEC $35           ; Member 1 decrements on reset after a rebound landing, excluding initial fall.
39:A958   8   8   BNE $39:A95E
39:A95A   8   8   LDA #$04
39:A95C   8   8   STA $01           ; The sixth reset queues phase 4.
39:A95E   8   8   RTS
```

### 39:A95F

Removal

```asm
; Source    M   X   Instruction       Interpretation
39:A95F   8   8   LDA $03
39:A961   8   8   BEQ $39:A967      ; Zero +$03 skips the cleanup effect.
39:A963   8   8   JSL $04D6E0       ; Request cleanup for a retained substep.
39:A967   8   8   STZ $03
39:A969   8   8   JML $02D933       ; Release through shared projectile cleanup.
```

### 39:A96D

Accepted weapon column

```asm
; Source    M   X   Instruction       Interpretation
39:A96D   8   8   LDA $1F2F         ; Load global column.
39:A970   8   8   CMP #$0D
39:A972   8   8   BEQ $39:A992      ; Values $0D, $16 and $21 branch to masked flags.
39:A974   8   8   CMP #$16
39:A976   8   8   BEQ $39:A992
39:A978   8   8   CMP #$21
39:A97A   8   8   BEQ $39:A992
39:A97C   8   8   CMP #$04
39:A97E   8   8   BEQ $39:A986      ; Values 4 and 5 take the ordinary forced path.
39:A980   8   8   CMP #$05
39:A982   8   8   BEQ $39:A986
39:A984   8   8   CLC               ; Other columns return carry clear.
39:A985   8   8   RTS
```

### 39:A986

Ordinary fragmentation

```asm
; Source    M   X   Instruction       Interpretation
39:A986   8   8   LDA $11
39:A988   8   8   ORA #$2B          ; Force $2B bits, including hits already returning negative.
39:A98A   8   8   STA $11
39:A98C   8   8   LDA #$03
39:A98E   8   8   STA $35           ; Seed counter 3.
39:A990   8   8   BRA $39:A99C
```

### 39:A992

Frozen fragmentation

```asm
; Source    M   X   Instruction       Interpretation
39:A992   8   8   LDA $11
39:A994   8   8   AND #$F1          ; Clear $0E bits before the shared loop.
39:A996   8   8   STA $11
39:A998   8   8   LDA #$03
39:A99A   8   8   STA $35           ; Use the same seed 3.
```

### 39:A99C

Four fragment attempts

```asm
; Source    M   X   Instruction       Interpretation
39:A99C   8   8   LDA #$02
39:A99E   8   8   STA $0000         ; Set request scratch byte 2.
39:A9A1   8   8   LDA #$00
39:A9A3   8   8   JSL $02D9C0       ; Try one small effect.
39:A9A7   8   8   DEC $35
39:A9A9   8   8   BPL $39:A99C      ; Repeat through 3, 2, 1 and 0 regardless of allocation success.
39:A9AB   8   8   SEC               ; Return carry set to retire.
39:A9AC   8   8   RTS
```

### 39:A9AD

Splash

```asm
; Source    M   X   Instruction       Interpretation
39:A9AD   8   8   PHP
39:A9AE   8   8   REP #$10
39:A9B0   8  16   JSL $02D859       ; Search the separate small pool with X16.
39:A9B4   8  16   BNE $39:A9F6      ; A miss restores status without writing a slot.
39:A9B6   8  16   LDA #$01
39:A9B8   8  16   STA $0000,X
39:A9BB   8  16   LDA #$10
39:A9BD   8  16   STA $000A,X       ; Set small ID $10.
39:A9C0   8  16   LDA #$01
39:A9C2   8  16   STA $0001,X
39:A9C5   8  16   STZ $0002,X
39:A9C8   8  16   STZ $0018,X
39:A9CB   8  16   LDA $39
39:A9CD   8  16   STA $0011,X       ; Inherit request flags $3B or $BB.
39:A9D0   8  16   LDA $16
39:A9D2   8  16   STA $0016,X
39:A9D5   8  16   LDA #$02
39:A9D7   8  16   STA $0012,X
39:A9DA   8  16   REP #$20
39:A9DC  16  16   LDA $05
39:A9DE  16  16   STA $0005,X
39:A9E1  16  16   LDA $08
39:A9E3  16  16   SEC
39:A9E4  16  16   SBC #$0004        ; Subtract four from the caller Y.
39:A9E7  16  16   STA $0008,X
39:A9EA  16  16   PHD
39:A9EB  16  16   TXA
39:A9EC  16  16   TCD               ; Temporarily switch D to the small record.
39:A9ED  16  16   SEP #$30
39:A9EF   8   8   LDA #$04
39:A9F1   8   8   JSL $04B967       ; Start sequence 4.
39:A9F5   8   8   PLD               ; Restore caller D before restoring status.
39:A9F6   8   8   PLP
```

### 39:A9F7

Splash return

```asm
; Source    M   X   Instruction       Interpretation
39:A9F7   8   8   RTS               ; Byte widths restored.
```

### 39:A9F8

Spawn a droplet

```asm
; Source    M   X   Instruction       Interpretation
39:A9F8   8   8   REP #$10
39:A9FA   8  16   JSL $02D8DE       ; Query the same eight-slot pool with X16.
39:A9FE   8  16   BNE $39:AA34      ; Failure consumes no index.
39:AA00   8  16   INC $0000,X
39:AA03   8  16   LDA #$23
39:AA05   8  16   STA $000A,X       ; Reuse projectile ID $23.
39:AA08   8  16   LDA $18
39:AA0A   8  16   STA $0018,X
39:AA0D   8  16   LDA $16
39:AA0F   8  16   STA $0016,X
39:AA12   8  16   LDA $11
39:AA14   8  16   STA $0011,X       ; Copy facing before assigning subtype 2.
39:AA17   8  16   LDA #$02
39:AA19   8  16   STA $000B,X
39:AA1C   8  16   LDA $36
39:AA1E   8  16   STA $0036,X       ; Store current speed index.
39:AA21   8  16   INC $36           ; Increment only after successful allocation.
39:AA23   8  16   REP #$20
39:AA25  16  16   LDA $05
39:AA27  16  16   STA $0005,X       ; Copy integer position without fractions.
39:AA2A  16  16   LDA $08
39:AA2C  16  16   STA $0008,X
39:AA2F  16  16   LDA $1A
39:AA31  16  16   STA $001A,X       ; The initial copied X speed is replaced during child setup.
39:AA34  16  16   SEP #$30          ; Restore M8 X8 even on failure.
39:AA36   8   8   RTS
```

### 39:AA37

Spray

```asm
; Source    M   X   Instruction       Interpretation
39:AA37  16   8   PHP               ; Save M16 X8 caller state.
39:AA38  16   8   SEP #$20
39:AA3A   8   8   JSL $02D859       ; Search small slots, returning M8 X16.
```

### 39:AA3E

Spray slot writes

```asm
; Source    M   X   Instruction       Interpretation
39:AA3E   8  16   BNE $39:AA82      ; Failure bypasses the random draw.
39:AA40   8  16   REP #$10
39:AA42   8  16   LDA #$01
39:AA44   8  16   STA $0000,X
39:AA47   8  16   LDA #$10
39:AA49   8  16   STA $000A,X       ; Assign small ID $10.
39:AA4C   8  16   LDA #$0D
39:AA4E   8  16   STA $000B,X       ; Set parameter $0D.
39:AA51   8  16   LDA #$10
39:AA53   8  16   STA $0002,X
39:AA56   8  16   LDA $11
39:AA58   8  16   AND #$70
39:AA5A   8  16   STA $0011,X       ; Keep caller bits $70.
39:AA5D   8  16   REP #$20
39:AA5F  16  16   LDA $0000
39:AA62  16  16   CLC
39:AA63  16  16   ADC $05           ; Apply the signed scratch X offset.
39:AA65  16  16   STA $0005,X
39:AA68  16  16   LDA $0002
39:AA6B  16  16   CLC
39:AA6C  16  16   ADC $08           ; Add a separate scratch Y word.
39:AA6E  16  16   STA $0008,X
39:AA71  16  16   STZ $001A,X
39:AA74  16  16   JSL $04BE35       ; Successful records draw RNG.
39:AA78  16  16   AND #$00FF
39:AA7B  16  16   CLC
39:AA7C  16  16   ADC #$0100        ; Low byte plus $0100 gives upward velocity.
39:AA7F  16  16   STA $001C,X
39:AA82  16  16   PLP               ; Restore caller status.
```

### 39:AA83

Spray return

```asm
; Source    M   X   Instruction       Interpretation
39:AA83  16   8   RTS               ; Return to the wide accumulator sequence.
```

### 80:DC59

Ordinary projectile pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Dispatch nonzero records.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero selector switches to the restricted pass.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Add $40 and stop before $1518.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive activity skips the controller.
80:DC89   8   8   JSR $DCB3         ; Negative activity calls the second entry without saving X and Y.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Restricted advance

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96
80:DC92   8   8   JSL $02D636       ; Resubmit a positive record only when display bit 7 is set.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Resume the ordinary pass if $1F26 clears.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Projectile selection

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save both integer positions on the ordinary path.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear display bit 7.
80:DCB9   8   8   LDA $0A           ; Double the byte ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Bank $80 table of two-byte bridge addresses.
```

### 80:DD20

Parent pool

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Type 3 actor IDs use the separate $FA2F word table.
```

### 80:F9E8

Projectile $23 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9E8   8   8   JSL $39A559       ; Long call to the bank $39 phase controller.
80:F9EC   8   8   RTS               ; Return to the walker.
```

### 80:FCBA

Toxic Seahorse bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCBA   8   8   JSL $13E493       ; Parent ID $57 in bank $13.
80:FCBE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorseProjectileControl.cs`
- `XSharp.Tests/X3ToxicSeahorseProjectileControlTests.cs`
- `docs/parity/native-code/x3/x3-terrain-motion.md`

## Open questions

- This is static ordering. No runtime frame or room trace confirms contact flag combinations, exact effect positions, accepted receiver columns, dynamic slot order or end-to-end parity. Absolute ROM data references assume DBR $06.
- The primary body writes the parent address at +$38, but the live routines here test mirror bytes $1F54 through $1F56 rather than following that pointer. Timing if other objects overwrite those bytes remains open.
- Initial droplet speed uses the supplied +$36 without a local range check. The six documented indices come from the two verified split paths. Uninitialized slot bytes, including horizontal acceleration +$1F, can matter to the shared integrator.
- The spray helper adds scratch $0002 to Y. Its callers here set only scratch X. The managed Spray uses zero vertical displacement. Confirm the scratch value after terrain and player checks before claiming equivalence or a discrepancy.
