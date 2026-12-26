# X1 — D-Rex, the stage 0B controller and its linked enemy

X1 USA 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage $0B is package 11. Row 88 matches the D-Rex inventory at (4576,640) with type 3, ID $62, subtype zero and flags four. The controller replaces those coordinates, runs two setup waits and tries to allocate a separate enemy $61. The current record and the new record point to one another. Main phase two dispatches seven actions until the linked record reports substate $10. The original $85A2BB stream contains 89 events. Record 88 is the last, at $85A565 in group $8F. The packed X word $91E0 contains X $11E0 and flags four. Its Y word is $0280. ID $61 has no direct type 3 placement in the supplied X1 inventory. The partner uses six rows of sixteen action choices and three rows of repeat choices. In uninterrupted selection the sixth choice must be action $0C. Its repeat table allows one to three initial projectile requests, with a separate follow-up per successful continuing projectile. The $88:BF48 controller at file $043F48 runs on t0. In the controlled room both background requests finish in 34 scans. The linked target can take a fatal hit while the HUD pointer still refers to this owner.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $62 | +$01 | 1 | Main phase offsets zero, two and four. | `88:BF48`, `88:BFD3`, `88:BFEE` |
| Enemy $62 | +$02 | 1 | Substate offset reset at each main phase change. | `88:BF53`, `88:BF60`, `88:BFBB`, `88:BFD5`, `88:BFF0`, `88:C28F` |
| Enemy $62 | +$05 | 2 | Integer X. The setup value lies 32 pixels left of the stage marker. | `80:D548`, `88:BF6F` |
| Enemy $62 | +$08 | 2 | Integer Y. The setup value lies 152 pixels above the stage marker. | `80:D54C`, `88:BF74` |
| Low RAM | $00C0 | 1 | Clear bit one on initialization, set it as the active phase begins. | `88:BFA9`, `88:BFD9` |
| Low RAM | $1E8D | 2 | Request word initially $02D2, then $03D2. | `88:BF88`, `88:BFBF`, `88:BFC4` |
| Low RAM | $1F27 | 1 | Both setup waits require zero. | `88:BFB4`, `88:BFCC`, `80:E047`, `80:E01A` |
| Enemy $62 | +$35 | 2 | Low RAM address of the linked enemy $61. Written only on successful allocation. | `88:C31E`, `88:C3A8` |
| Enemy $61 | +$37 | 2 | The backlink indexes the owner position for both the proximity check and the moving alignment. | `88:C322`, `88:C323`, `88:BCDC`, `88:BD14`, `88:B9E4` |
| Enemy $61 | +$02 | 1 | The $62 active controller checks this field for equality to sixteen at entry. | `88:C3AA`, `88:C3AD`, `88:B6D9`, `88:B6F7`, `88:B751` |
| Enemy $62 | +$2C | 1 | Per-action carry request cleared before the action. Nonzero transfers integer movement to the player. | `88:BFF3`, `88:C00F`, `82:D82E` |
| Enemy $62 | +$33 | 1 | Countdown reused across actions. The final sequence waits 48 and then 255 active visits, excluding initialization. | `88:C2A2`, `88:C2A5`, `88:C2AF`, `88:C2BF`, `88:C049`, `88:C079`, `88:C0E3`, `88:C123`, `88:C1A1`, `88:C277` |
| Enemy $62 | +$34 | 1 | Bit seven gates the first post-action service and bit six suppresses the last one. | `88:BFA5`, `88:BFFA`, `88:C017` |
| Low RAM | $1E88 | 1 | Cleared by the shared initializer then incremented locally. | `80:E029`, `88:BFE3` |
| Low RAM | $1F3F | 1 | Release signal shared by the moving coordination and the final sequence. The linked defeat delay clears it first. | `88:C2EC`, `88:C20C`, `88:B747`, `88:B9DF`, `88:BA93`, `88:BC9F` |
| Enemy $62 | +$03 | 1 | Action-local step. Some actions use a single initialized flag. Others dispatch through even offsets. | `88:C02D`, `88:C03D`, `88:C057`, `88:C131`, `88:C1CE`, `88:C218` |
| Enemy $62 | +$1A | 2 | Signed horizontal speed in units of 1/256 pixel per update. | `88:C068`, `88:C172`, `88:C1EE`, `88:C23A` |
| Enemy $62 | +$1C | 2 | Signed upward speed, negated and halved on contact bit two. | `88:C06A`, `88:C09C`, `88:C0A3`, `88:C0C1` |
| Enemy $62 | +$1E | 1 | Vertical acceleration magnitude $40, one quarter of a pixel per update squared. | `88:C06F`, `82:8178` |
| Enemy $62 | +$20 | 2 | Offset $D643 with half-extents 38 and 16. The second contact pass uses $D64D with 46 and 16, then restores the old word. Values use DB $86. | `88:BF83`, `88:C335`, `88:C33B`, `88:C35B`, `84:9C4E`, `84:9C59` |
| Enemy $62 | +$27 | 1 | Gauge starts at zero. The fill increments the low seven bits every second visit and sets bit seven. | `88:C0D7`, `88:C0F8`, `88:C118` |
| Enemy $62 | +$2B | 1 | Low bits one and zero select lateral contact, bit two selects a bounce. | `88:C088`, `88:C18F` |
| Enemy $61 | +$27 | 1 | Masked partner health controls the extra $0200 of traversal speed below sixteen. | `88:C156`, `88:C159`, `88:C15C`, `88:B6AC` |
| Low RAM | $1F40 | 1 | Synchronization byte. The $62 side supplies bit six and waits for the exact byte $C0. | `88:C25F`, `88:C26A`, `88:BACC`, `88:BB12`, `88:BB21` |
| Low RAM | $1F41 | 1 | Nonzero lets action $0C return to traversal after the 120-step hold. | `88:C283`, `88:BB95`, `88:BBAC` |
| Enemy $62 | +$1F | 1 | The high byte of the acceleration store clears the horizontal adjustment. | `88:C06F`, `82:8186` |
| Enemy $62 | +$22 | 4 | Previous integer X and Y words, used for carrying the player. | `80:D54A`, `80:D54E`, `82:C713`, `82:C71F` |
| Low RAM | $1F0E | 2 | Current-slot address published at the beginning of the health fill. | `88:C0DC` |
| Low RAM | $1F2E | 2 | Active record D published during the common tail. | `88:C30A`, `80:D55F`, `80:D57F` |
| Low RAM | $0BD4 | 1 | Alternate contact test sets bit seven and selects bit six according to the sign of the scratch word. | `88:C348`, `88:C34D`, `88:C357` |
| Enemy $61 | +$01 | 1 | Independent phase offsets zero, two and four. | `88:B689`, `82:827F`, `88:B74F` |
| Enemy $61 | +$35 | 1 | Hit-response counter. The same offset has a two-byte link in $62. | `88:B6A0`, `88:B780`, `88:B790` |
| Enemy $61 | +$3C | 1 | Response dispatch byte independent of the active action. | `88:B6A2`, `88:B705`, `88:B761` |
| Low RAM | $1F42 | 1 | Signal incremented after the linked forty-step delay. | `88:B74A`, `88:BDE5`, `88:BDEC` |
| Enemy $62 | +$12 | 4 | Initial words $02D2 and $0098, also copied to separate shared addresses. | `88:BF79`, `88:BF7E`, `88:BF88`, `88:BF8E` |
| Enemy $62 | +$28 | 1 | Response selector initialized to zero. | `88:BF62` |
| Enemy $61 | +$28 | 1 | Selector six normally, five while responding. | `88:B69E`, `88:B772`, `88:B796` |
| Enemy $61 | +$03 | 1 | Local entry marker or even byte offset for the current action. | `88:B7BA`, `88:B7E2`, `88:B86C`, `88:B957`, `88:B9CC`, `88:BA9E`, `88:BB73` |
| Enemy $61 | +$26 | 1 | Contact amount normally four. The descent after aligning to the owner raises it to ten until the final bounce. | `88:B6B2`, `88:BA03`, `88:BA4A` |
| Enemy $61 | +$33 | 1 | Countdown reused for the initial 60, 94 after the drop, action waits and final delays. | `88:B7CE`, `88:B844`, `88:B8C3`, `88:BB2E`, `88:BB50`, `88:BBDF`, `88:BC66` |
| Enemy $61 | +$39 | 1 | Row offset for the first action choice. Advance $10 per non-$0C result up to $50. | `88:B6A6`, `88:B8D1`, `88:B8EA`, `88:B8EE` |
| Enemy $61 | +$3A | 1 | Row offset for repeat selection. Starts at zero and saturates at $20. | `88:BACA`, `88:BB6B`, `88:BB82`, `88:BB86` |
| Enemy $61 | +$3B | 1 | Joint proximity counter incremented on qualifying sweep visits and reset at the horizontal endpoint. | `88:B6A8`, `88:BD02`, `88:B948` |
| First selector rows | $86D5B3 | 96 | Counts of actions $08, $0A and $0C per sixteen entries are (8,8,0), (6,6,4), (6,4,6), (4,4,8), (3,3,10) and (0,0,16). Thus the sixth consecutive choice must select $0C if no intervening reset occurs. | `88:B8CE`, `88:B8D1`, `88:B8D4`, `88:B8E4` |
| Secondary selector rows | $86D613 | 48 | Counts of steps $06 and $0C are (10,6), (4,12) and (0,16). An uninterrupted attack makes one to three initial projectile requests. Allocation success is separate. | `88:BB68`, `88:BB6B`, `88:BB6E`, `88:BB7C` |
| Projectile $2A | +$0B | 1 | Zero starts at action zero with Y offset 26. One starts the independent follow-up at action four with no offset. | `88:BD2E`, `88:BD3C`, `88:BD52`, `88:BDD3` |
| Projectile $2A | +$1F | 1 | Thirty and sixty counts in the initial projectile. Four thirty-count holds in the follow-up. Reused by the high byte of the later adjustment word. | `88:BE0E`, `88:BE39`, `88:BE57`, `88:BE79`, `88:BE99`, `88:BEC3`, `88:BEFE` |
| Projectile $2A | +$1E | 2 | During motion, either zero or the unsigned quarter of projectile Y minus player Y when nonnegative. Integration interprets the bytes as separate accelerations. | `88:BEF2`, `88:BEF7`, `88:BEFE`, `82:81B6`, `82:81C0` |
| Projectile $2A | +$01 | 1 | Even dispatch offset. Action runs before the shared termination check. | `88:BDB4`, `88:BDC1`, `88:BDEC`, `88:BE48`, `88:BF3D` |
| Weapon-response data | $86EF37 | 2 | Selector zero reads offset $0082. In the 30-byte row at $86EFB9, IDs $1B and $1C yield $7F and $10, with $80 elsewhere. The owner ignores the returned damage classification here. | `84:9E25`, `84:9E29`, `84:9E40`, `88:BFFE` |
| Weapon-response data | $86EF41 | 2 | Selector five points by $0064 to $86EF9B. Of the thirty entries only ID $1B is nonzero ($7F). This temporary response state does not guarantee immunity to every ID. | `84:9E25`, `84:9E40`, `88:B772` |
| Weapon-response data | $86EF43 | 2 | Selector six points by $00DC to $86F013. ID four has damage 32, sufficient for the partner's initial 32 health on an admitted direct hit. ID $11 has damage zero. | `84:9E25`, `84:9E6E`, `88:B69E`, `88:B6AC` |
| Enemy $61 | +$20 | 2 | Descriptor $D59D. Its first two offset bytes are $FF and $FC. Byte extents are 33 and 18. | `88:B6B6`, `88:B6BA`, `84:9C4E`, `84:9C59` |
| Background direct page $1E88 | +$01 | 1 | Current mode. Six selects the two-phase rise request. | `80:E041`, `80:DF05`, `80:E016` |
| Background direct page $1E88 | +$08 | 2 | Background Y. Both the stored setup value and the active owner anchor reach this address. | `88:BF8E`, `80:D57C`, `80:DFF9`, `80:E00E` |
| Background direct page $1E88 | +$1C | 2 | Saved rise destination. Equality ends the wait. | `80:DFFB`, `80:E010` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9B7` | `B1 FB` | `80` | `80:FBB1` | `80:D55A` | Enemy directory $80F8F3 plus $C4. |
| `80:FBB2` | `48 BF 88` | encoded | `88:BF48` | `80:FBB1` | Long call to the actor. |
| `88:BF4D` | `53 BF` | `88` | `88:BF53` | `88:BF4A` | Setup. |
| `88:BF4F` | `E7 BF` | `88` | `88:BFE7` | `88:BF4A` | Active update. |
| `88:BF51` | `8F C2` | `88` | `88:C28F` | `88:BF4A` | Final sequence. |
| `88:BF58` | `5E BF` | `88` | `88:BF5E` | `88:BF55` | Initialize shared state. |
| `88:BF5A` | `B4 BF` | `88` | `88:BFB4` | `88:BF55` | Wait for the first request. |
| `88:BF5C` | `CC BF` | `88` | `88:BFCC` | `88:BF55` | Wait for the second request. |
| `88:C294` | `9C C2` | `88` | `88:C29C` | `88:C291` | Seed the short wait. |
| `88:C296` | `B2 C2` | `88` | `88:C2B2` | `88:C291` | Count 255 visits. |
| `88:C298` | `EC C2` | `88` | `88:C2EC` | `88:C291` | Test final release. |
| `88:C29A` | `A5 C2` | `88` | `88:C2A5` | `88:C291` | Count 48 visits. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch one occupied enemy. |
| `88:BFDD` | `10 C3` | `88` | `88:C310` | `88:BFDC` | Try to construct the other record. |
| `88:BFE8` | `A6 C3` | `88` | `88:C3A6` | `88:BFE7` | Check for linked state $10. |
| `88:BFAD` | `E6 9F 84` | encoded | `84:9FE6` | `88:BFAC` | Prime three setup bytes. |
| `88:BFB1` | `2E E0 80` | encoded | `80:E02E` | `88:BFB0` | First setup request. |
| `88:BFC8` | `2E E0 80` | encoded | `80:E02E` | `88:BFC7` | Second setup request. |
| `88:BFE0` | `1E E0 80` | encoded | `80:E01E` | `88:BFDF` | Reset shared setup state. |
| `88:C311` | `21 83 82` | encoded | `82:8321` | `88:C310` | Reserve the linked enemy. |
| `88:C2F7` | `98 83 82` | encoded | `82:8398` | `88:C2F6` | Release after the final gate. |
| `88:C01F` | `2D C0` | `88` | `88:C02D` | `88:BFF7` | Align the camera and delay. |
| `88:C021` | `57 C0` | `88` | `88:C057` | `88:BFF7` | Drop and settle. |
| `88:C023` | `D1 C0` | `88` | `88:C0D1` | `88:BFF7` | Fill the health gauge. |
| `88:C025` | `1B C1` | `88` | `88:C11B` | `88:BFF7` | Pause before traversal. |
| `88:C027` | `31 C1` | `88` | `88:C131` | `88:BFF7` | Traverse the room. |
| `88:C029` | `CE C1` | `88` | `88:C1CE` | `88:BFF7` | Align to the linked enemy. |
| `88:C02B` | `18 C2` | `88` | `88:C218` | `88:BFF7` | Return to the fixed meeting point. |
| `88:C05C` | `62 C0` | `88` | `88:C062` | `88:C059` | Start the fall. |
| `88:C05E` | `7C C0` | `88` | `88:C07C` | `88:C059` | Bounce and cap speed. |
| `88:C060` | `C6 C0` | `88` | `88:C0C6` | `88:C059` | Wait on landing. |
| `88:C136` | `3C C1` | `88` | `88:C13C` | `88:C133` | Select horizontal velocity. |
| `88:C138` | `77 C1` | `88` | `88:C177` | `88:C133` | Check partner and wall states. |
| `88:C13A` | `AC C1` | `88` | `88:C1AC` | `88:C133` | Pause after hitting a wall. |
| `88:C1D3` | `D9 C1` | `88` | `88:C1D9` | `88:C1D0` | Select direction. |
| `88:C1D5` | `F3 C1` | `88` | `88:C1F3` | `88:C1D0` | Move toward partner. |
| `88:C1D7` | `01 C2` | `88` | `88:C201` | `88:C1D0` | Copy low X while waiting. |
| `88:C21D` | `27 C2` | `88` | `88:C227` | `88:C21A` | Select direction. |
| `88:C21F` | `3F C2` | `88` | `88:C23F` | `88:C21A` | Move toward $11C0. |
| `88:C221` | `6A C2` | `88` | `88:C26A` | `88:C21A` | Wait for both bits. |
| `88:C223` | `7A C2` | `88` | `88:C27A` | `88:C21A` | Hold for 120. |
| `88:C225` | `83 C2` | `88` | `88:C283` | `88:C21A` | Wait for release. |
| `88:C007` | `8E C3` | `88` | `88:C38E` | `88:C006` | Test player state. |
| `88:C00A` | `33 C3` | `88` | `88:C333` | `88:C009` | Alternate contact descriptor. |
| `88:C00D` | `FB C2` | `88` | `88:C2FB` | `88:C00C` | Publish record. |
| `88:C178` | `60 C3` | `88` | `88:C360` | `88:C177` | Check partner $0E. |
| `88:C184` | `6C C3` | `88` | `88:C36C` | `88:C183` | Check partner $0C. |
| `88:C1F4` | `78 C3` | `88` | `88:C378` | `88:C1F3` | Integer distance. |
| `80:F9B5` | `AC FB` | `80` | `80:FBAC` | `80:D55A` | Enemy $61 directory word. |
| `80:FBAD` | `89 B6 88` | encoded | `88:B689` | `80:FBAC` | Enemy $61 controller. |
| `88:B68E` | `94 B6` | `88` | `88:B694` | `88:B68B` | Set up the linked enemy. |
| `88:B690` | `C7 B6` | `88` | `88:B6C7` | `88:B68B` | Run the linked enemy. |
| `88:B692` | `BB BB` | `88` | `88:BBBB` | `88:B68B` | Final sequence of the linked enemy. |
| `80:E02F` | `32 E0` | `80` | `80:E032` | `80:E02E` | Set the shared wait. |
| `88:C0B5` | `74 81 82` | encoded | `82:8174` | `88:C0B4` | Update fall speed before displacement. |
| `88:C111` | `FE 9F 84` | encoded | `84:9FFE` | `88:C110` | Clear setup state. |
| `88:C146` | `86 90 84` | encoded | `84:9086` | `88:C145` | Select a traversal speed. |
| `88:C1A8` | `3E 82 82` | encoded | `82:823E` | `88:C1A7` | Advance across the room. |
| `88:C1CA` | `08 A0 84` | encoded | `84:A008` | `88:C1C9` | Enter the gated player state. |
| `88:C1FD` | `3E 82 82` | encoded | `82:823E` | `88:C1FC` | Approach the partner. |
| `88:C266` | `3E 82 82` | encoded | `82:823E` | `88:C265` | Approach the fixed target. |
| `88:C014` | `0E C7 82` | encoded | `82:C70E` | `88:C013` | Carry the player. |
| `88:C2E9` | `C6 A4 84` | encoded | `84:A4C6` | `88:C2E8` | Gate the final effect request. |
| `88:B71A` | `BA B7` | `88` | `88:B7BA` | `88:B6DB` | Wait for camera alignment. |
| `88:B71C` | `E2 B7` | `88` | `88:B7E2` | `88:B6DB` | Drop. |
| `88:B71E` | `6C B8` | `88` | `88:B86C` | `88:B6DB` | Rise. |
| `88:B720` | `BB B8` | `88` | `88:B8BB` | `88:B6DB` | Select action. |
| `88:B722` | `F5 B8` | `88` | `88:B8F5` | `88:B6DB` | Sweep and test proximity. |
| `88:B724` | `57 B9` | `88` | `88:B957` | `88:B6DB` | Diagonal movement. |
| `88:B726` | `9E BA` | `88` | `88:BA9E` | `88:B6DB` | Fixed-point coordination. |
| `88:B728` | `CC B9` | `88` | `88:B9CC` | `88:B6DB` | Moving coordination. |
| `88:B72A` | `2C B7` | `88` | `88:B72C` | `88:B6DB` | Defeat handoff. |
| `88:B766` | `88 B7` | `88` | `88:B788` | `88:B763` | Idle. |
| `88:B768` | `6C B7` | `88` | `88:B76C` | `88:B763` | Start a response. |
| `88:B76A` | `89 B7` | `88` | `88:B789` | `88:B763` | Count down the response. |
| `88:B695` | `7D 82 82` | encoded | `82:827D` | `88:B694` | Set the common enemy state. |
| `88:B6EE` | `43 9B 84` | encoded | `84:9B43` | `88:B6ED` | Weapon check for $61. |
| `88:BFFF` | `43 9B 84` | encoded | `84:9B43` | `88:BFFE` | Weapon check for $62. |
| `88:B6E3` | `D0 D7 82` | encoded | `82:D7D0` | `88:B6E2` | Linked player contact. |
| `88:C003` | `D0 D7 82` | encoded | `82:D7D0` | `88:C002` | Owner player contact. |
| `88:B70C` | `61 B7` | `88` | `88:B761` | `88:B70B` | Independent hit response. |
| `85:82D8` | `BB A2` | `85` | `85:A2BB` | `80:DB9D` | Stage $0B stream word, using the selected data bank. |
| `88:C341` | `0E 9C 84` | encoded | `84:9C0E` | `88:C340` | Alternate player contact. |
| `88:B7E7` | `ED B7` | `88` | `88:B7ED` | `88:B7E4` | Drop setup. |
| `88:B7E9` | `07 B8` | `88` | `88:B807` | `88:B7E4` | Height and bounce test. |
| `88:B7EB` | `59 B8` | `88` | `88:B859` | `88:B7E4` | Settle. |
| `88:B871` | `77 B8` | `88` | `88:B877` | `88:B86E` | Begin lift. |
| `88:B873` | `8A B8` | `88` | `88:B88A` | `88:B86E` | Wait on the event flag. |
| `88:B875` | `9D B8` | `88` | `88:B89D` | `88:B86E` | Move upward. |
| `88:B95C` | `62 B9` | `88` | `88:B962` | `88:B959` | Set attack speeds. |
| `88:B95E` | `8F B9` | `88` | `88:B98F` | `88:B959` | Descend. |
| `88:B960` | `AE B9` | `88` | `88:B9AE` | `88:B959` | Rise. |
| `88:B9D1` | `DB B9` | `88` | `88:B9DB` | `88:B9CE` | Approach the owner. |
| `88:B9D3` | `F8 B9` | `88` | `88:B9F8` | `88:B9CE` | Test separation. |
| `88:B9D5` | `19 BA` | `88` | `88:BA19` | `88:B9CE` | Fall and rebound. |
| `88:B9D7` | `65 BA` | `88` | `88:BA65` | `88:B9CE` | Wait on the event flag. |
| `88:B9D9` | `80 BA` | `88` | `88:BA80` | `88:B9CE` | Rise and release. |
| `88:BAA3` | `B3 BA` | `88` | `88:BAB3` | `88:BAA0` | Aim at $11C0. |
| `88:BAA5` | `D0 BA` | `88` | `88:BAD0` | `88:BAA0` | Horizontal approach. |
| `88:BAA7` | `FF BA` | `88` | `88:BAFF` | `88:BAA0` | Vertical approach. |
| `88:BAA9` | `21 BB` | `88` | `88:BB21` | `88:BAA0` | Synchronize. |
| `88:BAAB` | `38 BB` | `88` | `88:BB38` | `88:BAA0` | Wait before the next choice. |
| `88:BAAD` | `5C BB` | `88` | `88:BB5C` | `88:BAA0` | Choose another cycle or finish. |
| `88:BAAF` | `89 BB` | `88` | `88:BB89` | `88:BAA0` | Start rising. |
| `88:BAB1` | `99 BB` | `88` | `88:BB99` | `88:BAA0` | Complete the release. |
| `88:BBC0` | `CC BB` | `88` | `88:BBCC` | `88:BBBD` | Prepare the first countdown. |
| `88:BBC2` | `F2 BB` | `88` | `88:BBF2` | `88:BBBD` | First delay. |
| `88:BBC4` | `30 BC` | `88` | `88:BC30` | `88:BBBD` | Second delay setup. |
| `88:BBC6` | `6C BC` | `88` | `88:BC6C` | `88:BBBD` | Signal the owner. |
| `88:BBC8` | `B5 BC` | `88` | `88:BCB5` | `88:BBBD` | Commit the transition. |
| `88:BBCA` | `D6 BC` | `88` | `88:BCD6` | `88:BBBD` | Clear this record. |
| `88:B91E` | `DA BC` | `88` | `88:BCDA` | `88:B91D` | Gate moving alignment. |
| `88:B9F9` | `12 BD` | `88` | `88:BD12` | `88:B9F8` | Test partner separation. |
| `88:BB31` | `32 BD` | `88` | `88:BD32` | `88:BB30` | Start one projectile cycle. |
| `88:BD42` | `58 83 82` | encoded | `82:8358` | `88:BD41` | Find a projectile slot. |
| `88:BCD7` | `98 83 82` | encoded | `82:8398` | `88:BCD6` | Clear the linked enemy. |
| `80:F7E7` | `C6 F8` | `80` | `80:F8C6` | `80:D4FD` | Projectile $2A word entry. |
| `80:F8C7` | `B4 BD 88` | encoded | `88:BDB4` | `80:F8C6` | Controller for both projectile subtypes. |
| `88:BDB9` | `BF BD` | `88` | `88:BDBF` | `88:BDB6` | Initialize projectile. |
| `88:BDBB` | `E0 BD` | `88` | `88:BDE0` | `88:BDB6` | Run projectile. |
| `88:BDBD` | `44 BF` | `88` | `88:BF44` | `88:BDB6` | Clear projectile. |
| `88:BDF6` | `06 BE` | `88` | `88:BE06` | `88:BDE2` | Initial hold. |
| `88:BDF8` | `31 BE` | `88` | `88:BE31` | `88:BDE2` | Terminal hold. |
| `88:BDFA` | `4F BE` | `88` | `88:BE4F` | `88:BDE2` | Follow-up phase one. |
| `88:BDFC` | `71 BE` | `88` | `88:BE71` | `88:BDE2` | Follow-up phase two. |
| `88:BDFE` | `91 BE` | `88` | `88:BE91` | `88:BDE2` | Follow-up phase three. |
| `88:BE00` | `BB BE` | `88` | `88:BEBB` | `88:BDE2` | Follow-up phase four. |
| `88:BE02` | `E3 BE` | `88` | `88:BEE3` | `88:BDE2` | Leftward movement. |
| `88:BE04` | `28 BF` | `88` | `88:BF28` | `88:BDE2` | Terminal marker. |
| `88:BE2A` | `28 BD` | `88` | `88:BD28` | `88:BE29` | Request the second subtype. |
| `88:BF20` | `B2 81 82` | encoded | `82:81B2` | `88:BF1F` | Use projectile acceleration. |
| `88:BF45` | `A3 83 82` | encoded | `82:83A3` | `88:BF44` | Release the projectile. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve a colliding weapon. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response $80. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Run one active projectile. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal enemy pass. |
| `88:B717` | `B4 80 82` | encoded | `82:80B4` | `88:B716` | Evaluate the linked record relative to the camera. |
| `88:BDF3` | `B4 80 82` | encoded | `82:80B4` | `88:BDF2` | Evaluate the projectile relative to the camera. |
| `88:BB19` | `5D 82 82` | encoded | `82:825D` | `88:BB18` | Advance toward the vertical stop. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile pass. |
| `80:D28E` | `5D D5` | `80` | `80:D55D` | `80:D28D` | Consume the anchor. |
| `80:D291` | `F1 DE` | `80` | `80:DEF1` | `80:D290` | Update background mode. |
| `80:DF24` | `F0 DF` | `80` | `80:DFF0` | `80:DF07` | Background mode six. |
| `80:DFF5` | `F9 DF` | `80` | `80:DFF9` | `80:DFF2` | Seed the offset. |
| `80:DFF7` | `08 E0` | `80` | `80:E008` | `80:DFF2` | Return to the saved height. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

Preserve the old integer position before type 3 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of the slot flag byte.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX               ; Double ID $62 to byte offset $C4. Program bank $80 supplies the table bank.
80:D55A   8   8   JMP ($F8F3,X)
```

### 80:FBB1

Enemy $62 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBB1   8   8   JSL $88BF48       ; The actor returns with RTL to this bridge. Its RTS completes the scheduler call.
80:FBB5   8   8   RTS
```

### 88:BF48

Dispatch the main phase.

```asm
; Source    M   X   Instruction       Interpretation
88:BF48   8   8   LDX $01           ; The byte phase directly indexes same-bank words.
88:BF4A   8   8   JMP ($BF4D,X)
```

### 88:BF53

Dispatch the three setup steps.

```asm
; Source    M   X   Instruction       Interpretation
88:BF53   8   8   LDX $02
88:BF55   8   8   JMP ($BF58,X)     ; Reuse the substate as an even offset.
```

### 88:BF5E

Replace event coordinates and establish room state.

```asm
; Source    M   X   Instruction       Interpretation
88:BF5E   8   8   LDA #$02
88:BF60   8   8   STA $02           ; Select the first wait before starting the request.
88:BF62   8   8   STZ $28
88:BF64   8   8   LDA #$01
88:BF66   8   8   STA $0E
88:BF68   8   8   STA $2F
88:BF6A   8   8   REP #$20
88:BF6C  16   8   LDA #$11C0
88:BF6F  16   8   STA $05           ; Replace the package X of 4576 with 4544.
88:BF71  16   8   LDA #$01E8
88:BF74  16   8   STA $08           ; Replace Y of 640 with 488. Neither coordinate store touches the preceding fraction.
88:BF76  16   8   LDA #$02D2
88:BF79  16   8   STA $12
88:BF7B  16   8   LDA #$0098
88:BF7E  16   8   STA $14
88:BF80  16   8   LDA #$D643
88:BF83  16   8   STA $20           ; Install a sixteen-bit descriptor word.
88:BF85  16   8   LDA #$02D2
88:BF88  16   8   STA $1E8D         ; Copy the first pair of command words to the global request area.
88:BF8B  16   8   LDA #$0098
88:BF8E  16   8   STA $1E90
88:BF91  16   8   LDA #$1100
88:BF94  16   8   STA $1E5E
88:BF97  16   8   STA $1E60
88:BF9A  16   8   LDA #$0200
88:BF9D  16   8   STA $1E68         ; The second boundary pair receives 512.
88:BFA0  16   8   STA $1E6E
88:BFA3  16   8   SEP #$20
88:BFA5   8   8   STZ $34
88:BFA7   8   8   LDA #$02
88:BFA9   8   8   TRB $00C0         ; Clear bit one before the first request.
88:BFAC   8   8   JSL $849FE6
88:BFB0   8   8   JML $80E02E
```

### 88:BFB4

Advance only after the first request is idle.

```asm
; Source    M   X   Instruction       Interpretation
88:BFB4   8   8   LDA $1F27         ; The first rise starts at Y=408 on t0 and returns to 152 on t16. The owner tests this result on t17.
88:BFB7   8   8   BNE $88:BFCB      ; A nonzero global byte defers work.
88:BFB9   8   8   LDA #$04
88:BFBB   8   8   STA $02
88:BFBD   8   8   LDA #$D2
88:BFBF   8   8   STA $1E8D         ; Replace the low and high bytes of the previous $02D2 with $03D2.
88:BFC2   8   8   LDA #$03
88:BFC4   8   8   STA $1E8E
88:BFC7   8   8   JSL $80E02E       ; Issue the next request and return.
88:BFCB   8   8   RTL
```

### 88:BFCC

Finish setup once the same gate clears again.

```asm
; Source    M   X   Instruction       Interpretation
88:BFCC   8   8   LDA $1F27         ; The second rise ends at Y=152 on t33, allowing the single allocation on t34.
88:BFCF   8   8   BNE $88:BFCB      ; The busy path shares the preceding RTL.
88:BFD1   8   8   LDA #$02
88:BFD3   8   8   STA $01           ; Select main phase two, reset its substate and set bit one.
88:BFD5   8   8   STZ $02
88:BFD7   8   8   LDA #$02
88:BFD9   8   8   TSB $00C0
88:BFDC   8   8   JSR $C310
88:BFDF   8   8   JSL $80E01E
88:BFE3   8   8   INC $1E88         ; Increment the global byte after the two local services.
88:BFE6   8   8   RTL
```

### 88:BFE7

Active phase precondition.

```asm
; Source    M   X   Instruction       Interpretation
88:BFE7   8   8   JSR $C3A6
88:BFEA   8   8   BNE $88:BFF3      ; Nonzero continues the action dispatch. Zero sets phase four and clears the substate.
88:BFEC   8   8   LDA #$04          ; The scan probes show the switch on t247 with the child later, t246 with the child earlier.
88:BFEE   8   8   STA $01
88:BFF0   8   8   STZ $02
88:BFF2   8   8   RTL
```

### 88:C28F

Dispatch the final sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:C28F   8   8   LDX $02
88:C291   8   8   JMP ($C294,X)     ; Use the four local words at $88C294.
```

### 80:D500

Normal enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; D identifies one of fifteen slots. SEP gives byte A and indexes before the header test.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Only nonzero status dispatches.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; The upper bound $1228 is exclusive at stride $40.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 88:BFF3

Dispatch an action and conditionally run the active tail.

```asm
; Source    M   X   Instruction       Interpretation
88:BFF3   8   8   STZ $2C           ; Clear the local request byte before calling the action.
88:BFF5   8   8   LDX $02
88:BFF7   8   8   JSR ($C01F,X)     ; The state is a byte offset in the seven-word table.
88:BFFA   8   8   LDA $34
88:BFFC   8   8   BMI $88:C002      ; Bit seven skips the first service.
88:BFFE   8   8   JSL $849B43
88:C002   8   8   JSL $82D7D0
88:C006   8   8   JSR $C38E
88:C009   8   8   JSR $C333
88:C00C   8   8   JSR $C2FB
88:C00F   8   8   LDA $2C
88:C011   8   8   BEQ $88:C017      ; A zero request bypasses the conditional long call.
88:C013   8   8   JSL $82C70E
88:C017   8   8   BIT $34
88:C019   8   8   BVS $88:BFE6      ; Bit six returns directly via the preceding RTL.
88:C01B   8   8   JML $8491BE
```

### 88:C29C

Begin the final phase.

```asm
; Source    M   X   Instruction       Interpretation
88:C29C   8   8   LDA #$06
88:C29E   8   8   STA $02           ; Enter substate six first.
88:C2A0   8   8   LDA #$30
88:C2A2   8   8   STA $33           ; Load the 48-update countdown.
88:C2A4   8   8   RTL
```

### 88:C2A5

Delay before the long countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:C2A5   8   8   DEC $33
88:C2A7   8   8   BNE $88:C2B1      ; On the 48th decrement, switch to substate two and reload with 255.
88:C2A9   8   8   LDA #$02
88:C2AB   8   8   STA $02
88:C2AD   8   8   LDA #$FF
88:C2AF   8   8   STA $33
88:C2B1   8   8   RTL
```

### 88:C2B2

Run one long countdown step.

```asm
; Source    M   X   Instruction       Interpretation
88:C2B2   8   8   LDA $0B9C
88:C2B5   8   8   AND #$1F          ; Test the global low five bits each visit.
88:C2B7   8   8   BNE $88:C2BF
88:C2B9   8   8   LDA #$20
88:C2BB   8   8   JSL $84A333
88:C2BF   8   8   DEC $33
88:C2C1   8   8   BNE $88:C2C7      ; The 255th decrement selects substate four. The final call still builds the same request.
88:C2C3   8   8   LDA #$04
88:C2C5   8   8   STA $02
88:C2C7   8   8   REP #$20
88:C2C9  16   8   LDA #$FFE0
88:C2CC  16   8   STA $0000         ; Write the four scratch words -32, -16, 63 and 31, followed by byte seven.
88:C2CF  16   8   LDA #$FFF0
88:C2D2  16   8   STA $0002
88:C2D5  16   8   LDA #$003F
88:C2D8  16   8   STA $0004
88:C2DB  16   8   LDA #$001F
88:C2DE  16   8   STA $0006
88:C2E1  16   8   SEP #$20
88:C2E3   8   8   LDA #$07
88:C2E5   8   8   STA $0008
88:C2E8   8   8   JML $84A4C6       ; The two 255-visit burst streams overlap on t297..543. Each admitted attempt consumes three random draws before capacity is checked.
```

### 88:C2EC

Gate final release.

```asm
; Source    M   X   Instruction       Interpretation
88:C2EC   8   8   LDA $1F3F
88:C2EF   8   8   BEQ $88:C2FA      ; Remain in substate four while the stage byte is zero.
88:C2F1   8   8   LDA #$15
88:C2F3   8   8   STA $00C0         ; Replace the entire register with $15 before the release jump.
88:C2F6   8   8   JML $828398       ; At t737 the parent exits. The child supplies the stage and player handoff on t798 and retires on the next regular scan.
```

### 88:C2FA

No release this update.

```asm
; Source    M   X   Instruction       Interpretation
88:C2FA   8   8   RTL               ; Retry the final gate on a later dispatch.
```

### 88:C310

Request a linked enemy.

```asm
; Source    M   X   Instruction       Interpretation
88:C310   8   8   JSL $828321       ; The allocator returns a word slot address in X and Z set on success.
```

### 88:C314

Link $61 and $62 on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C314   8  16   BNE $88:C330      ; Failure skips both pointer stores. The caller continues setup.
88:C316   8  16   INC $0000,X
88:C319   8  16   LDA #$61
88:C31B   8  16   STA $000A,X       ; Publish ID $61 with a nonzero status.
88:C31E   8  16   STX $35           ; Store the child address as a word in this record. A later child initializes on t34. With $62 in the second slot and $61 first, initialization waits until t35.
88:C320   8  16   REP #$20
88:C322  16  16   TDC
88:C323  16  16   STA $0037,X       ; TDC supplied the reciprocal pointer. Only integer X and Y follow.
88:C326  16  16   LDA $05
88:C328  16  16   STA $0005,X
88:C32B  16  16   LDA $08
88:C32D  16  16   STA $0008,X
88:C330  16  16   SEP #$30
88:C332   8   8   RTS
```

### 88:C3A6

Inspect the linked substate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3A6   8   8   REP #$10
88:C3A8   8  16   LDX $35           ; Load the raw sixteen-bit link.
88:C3AA   8  16   LDA $0002,X       ; A failed allocation with a zero link makes this read $0002. Writing $10 there in isolation selects defeat even though no $61 exists.
88:C3AD   8  16   CMP #$10          ; Compare the linked +$02 byte to $10. SEP narrows the index without changing Z.
88:C3AF   8  16   SEP #$10
88:C3B1   8   8   RTS
```

### 80:E01E

Reset and prime shared setup state.

```asm
; Source    M   X   Instruction       Interpretation
80:E01E   8   8   PHP
80:E01F   8   8   SEP #$20
80:E021   8   8   LDA #$0C
80:E023   8   8   STA $1E89         ; Initialize both counters to twelve and clear the status before restoring flags.
80:E026   8   8   STA $1E9A
80:E029   8   8   STZ $1E88
80:E02C   8   8   PLP
```

### 80:E02D

Setup return.

```asm
; Source    M   X   Instruction       Interpretation
80:E02D   8   8   RTL               ; Return to the increment of $1E88.
```

### 80:E02E

Setup service wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Both requests use the same near helper.
80:E031   8   8   RTL
```

### 84:9FE6

Write three global setup bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Set $0BAA and $0C16 to thirty and clear $0BAB.
84:9FEB   8   8   STZ $0BAB
84:9FEE   8   8   STA $0C16
84:9FF1   8   8   RTL
```

### 88:C057

Drop dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:C057   8   8   LDX $03
88:C059   8   8   JMP ($C05C,X)     ; Use +$03 as an even byte offset.
```

### 88:C131

Traversal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:C131   8   8   LDX $03
88:C133   8   8   JMP ($C136,X)     ; Use +$03 as an even byte offset.
```

### 88:C1CE

Moving target dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:C1CE   8   8   LDX $03
88:C1D0   8   8   JMP ($C1D3,X)     ; Use +$03 as an even byte offset.
```

### 88:C218

Fixed target dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:C218   8   8   LDX $03
88:C21A   8   8   JMP ($C21D,X)     ; Use +$03 as an even byte offset.
```

### 88:C02D

Wait for the horizontal camera condition.

```asm
; Source    M   X   Instruction       Interpretation
88:C02D   8   8   LDX $03
88:C02F   8   8   BNE $88:C04C
88:C031   8   8   REP #$20
88:C033  16   8   LDA $1E5E
88:C036  16   8   CMP $1E56         ; Require the two words to match before arming the timer.
88:C039  16   8   BNE $88:C045
88:C03B  16   8   SEP #$20
88:C03D   8   8   INC $03
88:C03F   8   8   LDA #$23
88:C041   8   8   JSL $8087A2
88:C045   8   8   SEP #$20
88:C047   8   8   LDA #$28
88:C049   8   8   STA $33           ; Reload forty on all unarmed visits, including the matching one.
88:C04B   8   8   RTS
```

### 88:C04C

Delay after the alignment event.

```asm
; Source    M   X   Instruction       Interpretation
88:C04C   8   8   DEC $33           ; Count down forty visits before entering the drop.
88:C04E   8   8   BNE $88:C056
88:C050   8   8   LDA #$02
88:C052   8   8   STA $02
88:C054   8   8   STZ $03
88:C056   8   8   RTS
```

### 88:C062

Start falling.

```asm
; Source    M   X   Instruction       Interpretation
88:C062   8   8   LDA #$02
88:C064   8   8   STA $03
88:C066   8   8   REP #$20
88:C068  16   8   STZ $1A
88:C06A  16   8   STZ $1C
88:C06C  16   8   LDA #$0040
88:C06F  16   8   STA $1E           ; Initialize both speeds to zero and the acceleration word to $0040.
88:C071  16   8   SEP #$20
88:C073   8   8   LDA #$40
88:C075   8   8   TSB $34           ; Set control bit six and load thirty.
88:C077   8   8   LDA #$1E
88:C079   8   8   STA $33
88:C07B   8   8   RTS
```

### 88:C07C

Fall, bounce and settle.

```asm
; Source    M   X   Instruction       Interpretation
88:C07C   8   8   LDA $33
88:C07E   8   8   BEQ $88:C088
88:C080   8   8   DEC $33
88:C082   8   8   BNE $88:C088
88:C084   8   8   LDA #$40
88:C086   8   8   TRB $34           ; Clear bit six when the initial thirty counts expire.
88:C088   8   8   LDA $2B
88:C08A   8   8   BIT #$04
88:C08C   8   8   BEQ $88:C0B4      ; Contact bit two selects the bounce.
88:C08E   8   8   LDA #$1E
88:C090   8   8   JSL $84A333
88:C094   8   8   LDA #$20
88:C096   8   8   JSL $8088A2
88:C09A   8   8   REP #$20
88:C09C  16   8   LDA $1C
88:C09E  16   8   EOR #$FFFF
88:C0A1  16   8   INC A
88:C0A2  16   8   LSR A             ; Negate the signed upward-speed word then halve it with a logical shift.
88:C0A3  16   8   STA $1C
88:C0A5  16   8   CMP #$0100
88:C0A8  16   8   BCS $88:C0B2      ; Below $0100, select step four and set a new thirty-count delay. The integration call still runs.
88:C0AA  16   8   LDX #$04
88:C0AC  16   8   STX $03
88:C0AE  16   8   LDX #$1E
88:C0B0  16   8   STX $33
88:C0B2  16   8   SEP #$20
88:C0B4   8   8   JSL $828174
88:C0B8   8   8   REP #$20
88:C0BA  16   8   LDA #$FA00
88:C0BD  16   8   CMP $1C
88:C0BF  16   8   BMI $88:C0C3      ; The sign of $FA00 minus the new speed controls clamping. In the normal range the downward limit is six pixels per update.
88:C0C1  16   8   STA $1C
88:C0C3  16   8   SEP #$20
88:C0C5   8   8   RTS
```

### 88:C0C6

Wait after the final bounce.

```asm
; Source    M   X   Instruction       Interpretation
88:C0C6   8   8   DEC $33
88:C0C8   8   8   BNE $88:C0D0
88:C0CA   8   8   LDA #$04
88:C0CC   8   8   STA $02           ; Switch to the health fill after thirty decrements.
88:C0CE   8   8   STZ $03
88:C0D0   8   8   RTS
```

### 88:C0D1

Begin the health fill.

```asm
; Source    M   X   Instruction       Interpretation
88:C0D1   8   8   LDX $03
88:C0D3   8   8   BNE $88:C0EA
88:C0D5   8   8   INC $03
88:C0D7   8   8   STZ $27           ; Zero the health byte.
88:C0D9   8   8   REP #$20
88:C0DB  16   8   TDC
88:C0DC  16   8   STA $1F0E         ; Publish this slot address at $1F0E. The owner remains the gauge source on t245, before the late child substitution at $88:B866.
88:C0DF  16   8   SEP #$20
88:C0E1   8   8   LDA #$02
88:C0E3   8   8   STA $33
88:C0E5   8   8   LDA #$80
88:C0E7   8   8   TSB $34           ; Bit seven suppresses the early service throughout filling.
88:C0E9   8   8   RTS
```

### 88:C0EA

Check the gauge every other visit.

```asm
; Source    M   X   Instruction       Interpretation
88:C0EA   8   8   DEC $33
88:C0EC   8   8   BNE $88:C11A
88:C0EE   8   8   LDA #$02
88:C0F0   8   8   STA $33           ; Reload two before checking the current level.
88:C0F2   8   8   LDA #$0C
88:C0F4   8   8   JSL $8088CD
88:C0F8   8   8   LDA $27
88:C0FA   8   8   AND #$7F
88:C0FC   8   8   CMP #$20          ; Compare before increment. With uninterrupted execution, tick 64 reaches 32 and tick 66 exits. Here tick one is the first decrement after setup.
88:C0FE   8   8   BCC $88:C115
88:C100   8   8   LDA #$06
88:C102   8   8   STA $02
88:C104   8   8   STZ $03
88:C106   8   8   LDA #$80
88:C108   8   8   TRB $34           ; Clear bit seven on the 33rd check.
88:C10A   8   8   LDA #$24
88:C10C   8   8   JSL $8087A2
88:C110   8   8   JSL $849FFE
88:C114   8   8   RTS
```

### 88:C115

Publish a gauge increment.

```asm
; Source    M   X   Instruction       Interpretation
88:C115   8   8   INC A
88:C116   8   8   ORA #$80          ; Set bit seven on the incremented value. The low seven bits carry the amount.
88:C118   8   8   STA $27
88:C11A   8   8   RTS
```

### 88:C11B

Arm the opening hold.

```asm
; Source    M   X   Instruction       Interpretation
88:C11B   8   8   LDX $03
88:C11D   8   8   BNE $88:C126
88:C11F   8   8   INC $03
88:C121   8   8   LDA #$78
88:C123   8   8   STA $33           ; Store 120 once.
88:C125   8   8   RTS
```

### 88:C126

Count the opening hold.

```asm
; Source    M   X   Instruction       Interpretation
88:C126   8   8   DEC $33
88:C128   8   8   BNE $88:C130
88:C12A   8   8   LDA #$08
88:C12C   8   8   STA $02           ; Begin traversal at zero.
88:C12E   8   8   STZ $03
88:C130   8   8   RTS
```

### 88:C13C

Choose traversal speed and sign.

```asm
; Source    M   X   Instruction       Interpretation
88:C13C   8   8   LDA #$02
88:C13E   8   8   STA $03
88:C140   8   8   REP #$10
88:C142   8  16   LDX #$0140
88:C145   8  16   JSL $849086
88:C149   8  16   AND #$0F
88:C14B   8  16   CMP #$04
88:C14D   8  16   BCS $88:C152      ; A low nibble below four replaces $0140 with $0200.
88:C14F   8  16   LDX #$0200
88:C152   8  16   REP #$20
88:C154  16  16   LDY $35
88:C156  16  16   LDA $0027,Y
88:C159  16  16   AND #$007F
88:C15C  16  16   CMP #$0010
88:C15F  16  16   BCS $88:C166      ; When the linked health is below sixteen, carry is clear and ADC adds $0200 exactly.
88:C161  16  16   TXA
88:C162  16  16   ADC #$0200
88:C165  16  16   TAX
88:C166  16  16   TXA
88:C167  16  16   LDX $05
88:C169  16  16   CPX #$1180
88:C16C  16  16   BCC $88:C172      ; At integer X $1180 or greater, negate the selected word.
88:C16E  16  16   EOR #$FFFF
88:C171  16  16   INC A
88:C172  16  16   STA $1A
88:C174  16  16   SEP #$30
88:C176   8   8   RTS
```

### 88:C177

First movement override.

```asm
; Source    M   X   Instruction       Interpretation
88:C177   8   8   JSR $C360
88:C17A   8   8   BNE $88:C183      ; If the linked substate equals $0E, switch to action $0A before motion.
88:C17C   8   8   LDA #$0A
88:C17E   8   8   STA $02
88:C180   8   8   STZ $03
88:C182   8   8   RTS
```

### 88:C183

Second movement override.

```asm
; Source    M   X   Instruction       Interpretation
88:C183   8   8   JSR $C36C
88:C186   8   8   BNE $88:C18F      ; Linked substate $0C selects action $0C before motion.
88:C188   8   8   LDA #$0C
88:C18A   8   8   STA $02
88:C18C   8   8   STZ $03
88:C18E   8   8   RTS
```

### 88:C18F

Traverse and check horizontal contact.

```asm
; Source    M   X   Instruction       Interpretation
88:C18F   8   8   LDA $2B
88:C191   8   8   BIT #$03
88:C193   8   8   BEQ $88:C1A7      ; Either low contact bit starts a forty-update hold.
88:C195   8   8   LDA #$04
88:C197   8   8   STA $03
88:C199   8   8   LDA #$48
88:C19B   8   8   JSL $8088A2
88:C19F   8   8   LDA #$28
88:C1A1   8   8   STA $33
88:C1A3   8   8   JSL $84A311
88:C1A7   8   8   JSL $82823E       ; Advance horizontally even on the visit that sets the hold.
88:C1AB   8   8   RTS
```

### 88:C1AC

Hold and test player state.

```asm
; Source    M   X   Instruction       Interpretation
88:C1AC   8   8   DEC $33
88:C1AE   8   8   BNE $88:C1B2
88:C1B0   8   8   STZ $03           ; Clear the step at timeout. The following player tests still run.
88:C1B2   8   8   LDA $0C32
88:C1B5   8   8   BNE $88:C1CD
88:C1B7   8   8   LDA $0C2F
88:C1BA   8   8   BMI $88:C1CD
88:C1BC   8   8   LDA $0BD3
88:C1BF   8   8   BIT #$03
88:C1C1   8   8   BEQ $88:C1CD
88:C1C3   8   8   BIT #$04
88:C1C5   8   8   BNE $88:C1CD      ; The final call requires at least one low contact bit, bit two clear, $0C32 zero and nonnegative $0C2F.
88:C1C7   8   8   LDA #$1E
88:C1C9   8   8   JSL $84A008
88:C1CD   8   8   RTS
```

### 88:C1D9

Aim toward the linked enemy.

```asm
; Source    M   X   Instruction       Interpretation
88:C1D9   8   8   LDA #$02
88:C1DB   8   8   STA $03
88:C1DD   8   8   REP #$30
88:C1DF  16  16   LDX $35
88:C1E1  16  16   LDY #$0100
88:C1E4  16  16   LDA $0005,X
88:C1E7  16  16   CMP $05
88:C1E9  16  16   BCS $88:C1EE      ; Choose $0100 if its integer X is equal or greater, otherwise $FF00.
88:C1EB  16  16   LDY #$FF00
88:C1EE  16  16   STY $1A
88:C1F0  16  16   SEP #$30
88:C1F2   8   8   RTS
```

### 88:C1F3

Check for horizontal alignment.

```asm
; Source    M   X   Instruction       Interpretation
88:C1F3   8   8   JSR $C378
88:C1F6   8   8   BCS $88:C1FC      ; Distances of zero or one select step four before one last movement.
88:C1F8   8   8   LDA #$04
88:C1FA   8   8   STA $03
88:C1FC   8   8   JSL $82823E
88:C200   8   8   RTS
```

### 88:C201

Follow only the low X byte.

```asm
; Source    M   X   Instruction       Interpretation
88:C201   8   8   REP #$10
88:C203   8  16   LDX $35
88:C205   8  16   LDA $0005,X       ; A remains eight bits despite the word index. +$06 and the fraction stay unchanged.
88:C208   8  16   STA $05
88:C20A   8  16   SEP #$10
88:C20C   8   8   LDA $1F3F
88:C20F   8   8   BEQ $88:C217      ; A nonzero $1F3F returns to traversal.
88:C211   8   8   LDA #$08
88:C213   8   8   STA $02
88:C215   8   8   STZ $03
88:C217   8   8   RTS
```

### 88:C227

Aim for the fixed point.

```asm
; Source    M   X   Instruction       Interpretation
88:C227   8   8   LDA #$02
88:C229   8   8   STA $03
88:C22B   8   8   REP #$30
88:C22D  16  16   LDX #$0180
88:C230  16  16   LDA #$11C0
88:C233  16  16   CMP $05
88:C235  16  16   BCS $88:C23A      ; Select signed horizontal speeds of +384 or -384 in 1/256 pixel units.
88:C237  16  16   LDX #$FE80
88:C23A  16  16   STX $1A
88:C23C  16  16   SEP #$30
88:C23E   8   8   RTS
```

### 88:C23F

Snap to the meeting point.

```asm
; Source    M   X   Instruction       Interpretation
88:C23F   8   8   REP #$20
88:C241  16   8   LDA $05
88:C243  16   8   SEC
88:C244  16   8   SBC #$11C0
88:C247  16   8   BPL $88:C24D
88:C249  16   8   EOR #$FFFF
88:C24C  16   8   INC A
88:C24D  16   8   CMP #$0002
88:C250  16   8   BCS $88:C263      ; Absolute integer distance must be less than two before snapping.
88:C252  16   8   LDA #$11C0
88:C255  16   8   STA $05           ; Write integer X only.
88:C257  16   8   SEP #$20
88:C259   8   8   LDA #$04
88:C25B   8   8   STA $03
88:C25D   8   8   LDA #$40
88:C25F   8   8   TSB $1F40         ; Set bit six of the handshake.
88:C262   8   8   RTS
```

### 88:C263

Move toward the meeting point.

```asm
; Source    M   X   Instruction       Interpretation
88:C263  16   8   SEP #$20
88:C265   8   8   JSL $82823E       ; Only the unsnapped path integrates.
88:C269   8   8   RTS
```

### 88:C26A

Wait on the handshake.

```asm
; Source    M   X   Instruction       Interpretation
88:C26A   8   8   LDA $1F40
88:C26D   8   8   CMP #$C0          ; Require exactly $C0. Extra set bits also prevent the transition.
88:C26F   8   8   BNE $88:C279
88:C271   8   8   LDA #$06
88:C273   8   8   STA $03
88:C275   8   8   LDA #$78
88:C277   8   8   STA $33
88:C279   8   8   RTS
```

### 88:C27A

Hold after both participants arrive.

```asm
; Source    M   X   Instruction       Interpretation
88:C27A   8   8   DEC $33           ; Count 120 visits before the release step.
88:C27C   8   8   BNE $88:C282
88:C27E   8   8   LDA #$08
88:C280   8   8   STA $03
88:C282   8   8   RTS
```

### 88:C283

Check the release signal.

```asm
; Source    M   X   Instruction       Interpretation
88:C283   8   8   LDA $1F41
88:C286   8   8   BEQ $88:C28E      ; When nonzero, reset traversal at action eight.
88:C288   8   8   LDA #$08
88:C28A   8   8   STA $02
88:C28C   8   8   STZ $03
88:C28E   8   8   RTS
```

### 88:C2FB

Publish two words and the current record.

```asm
; Source    M   X   Instruction       Interpretation
88:C2FB   8   8   REP #$20
88:C2FD  16   8   LDA $1E8D
88:C300  16   8   STA $1EAA         ; Copy the shared pair to $1EAA and $1EAC.
88:C303  16   8   LDA $1E90
88:C306  16   8   STA $1EAC
88:C309  16   8   TDC
88:C30A  16   8   STA $1F2E         ; Publish D as a word.
88:C30D  16   8   SEP #$20
88:C30F   8   8   RTS
```

### 88:C333

Test a temporary descriptor against the player.

```asm
; Source    M   X   Instruction       Interpretation
88:C333   8   8   REP #$10
88:C335   8  16   LDX $20
88:C337   8  16   PHX               ; Save the current descriptor word.
88:C338   8  16   LDX #$D64D
88:C33B   8  16   STX $20           ; Substitute $D64D for this test with X pointing to $0BA8.
88:C33D   8  16   LDX #$0BA8
88:C340   8  16   JSL $849C0E
88:C344   8  16   BCC $88:C35A      ; Carry clear bypasses the changes to $0BD4.
88:C346   8  16   LDA #$80
88:C348   8  16   TSB $0BD4
88:C34B   8  16   LDA #$40
88:C34D   8  16   TSB $0BD4
88:C350   8  16   LDY $0000
88:C353   8  16   BPL $88:C35A      ; When the scratch word is negative, clear bit six again. Bit seven stays set.
88:C355   8  16   LDA #$40
88:C357   8  16   TRB $0BD4
88:C35A   8  16   PLX
88:C35B   8  16   STX $20           ; Restore the original descriptor on every path.
88:C35D   8  16   SEP #$10
88:C35F   8   8   RTS
```

### 88:C360

Check the partner for action $0E.

```asm
; Source    M   X   Instruction       Interpretation
88:C360   8   8   REP #$10
88:C362   8  16   LDX $35
88:C364   8  16   LDA $0002,X
88:C367   8  16   CMP #$0E          ; Return the comparison flags after narrowing the index.
88:C369   8  16   SEP #$10
88:C36B   8   8   RTS
```

### 88:C36C

Check the partner for action $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:C36C   8   8   REP #$10
88:C36E   8  16   LDX $35
88:C370   8  16   LDA $0002,X
88:C373   8  16   CMP #$0C          ; Return Z for exact equality.
88:C375   8  16   SEP #$10
88:C377   8   8   RTS
```

### 88:C378

Measure the horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
88:C378   8   8   REP #$30
88:C37A  16  16   LDX $35
88:C37C  16  16   LDA $0005,X
88:C37F  16  16   SEC
88:C380  16  16   SBC $05
88:C382  16  16   BPL $88:C388
88:C384  16  16   EOR #$FFFF
88:C387  16  16   INC A
88:C388  16  16   CMP #$0002        ; Carry set means at least two integer pixels.
88:C38B  16  16   SEP #$30
88:C38D   8   8   RTS
```

### 88:C38E

Test the player before the temporary contact check.

```asm
; Source    M   X   Instruction       Interpretation
88:C38E   8   8   LDA $0C32
88:C391   8   8   BNE $88:C3A5
88:C393   8   8   LDA $0C06
88:C396   8   8   AND #$03
88:C398   8   8   CMP #$03          ; Both low bits must be set and $0C32 must be zero.
88:C39A   8   8   BNE $88:C3A5
88:C39C   8   8   LDA #$06
88:C39E   8   8   STA $0BCE         ; Write six before the player service.
88:C3A1   8   8   JSL $849F2A
88:C3A5   8   8   RTS
```

### 80:E032

Set up the shared wait.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F
80:E03C   8   8   STA $1E8B         ; Preserve the previous mode if it differed from six.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89
80:E044   8   8   STZ $1E8A
80:E047   8   8   STA $1F27         ; Publish six to the mode and wait byte. Mode six later clears the wait.
80:E04A   8   8   PLP
```

### 80:E04B

Return to the wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:E04B   8   8   RTS               ; RTS follows PLP.
```

### 82:8321

Find an empty enemy slot by its two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Begin at $0E68 and skip every nonzero word.
82:8329  16  16   BEQ $82:833B
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Use the same upper bound as the normal sweep. Exhaustion returns one in A.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01
82:833A   8  16   RTL
```

### 82:833B

Allocation succeeded.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A while leaving X wide.
82:833D   8  16   RTL
```

### 82:8398

Clear this slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear three words, covering the header, the two substate bytes and the flag pair.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:8174

Apply byte accelerations before displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Subtract the byte at +$1E from upward speed by negating the reverse difference.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Similarly subtract +$1F from horizontal speed. The controller initializes it to zero.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A
82:8193  16   8   BRA $82:820B
```

### 82:823E

Add horizontal velocity to the 24-bit position.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A
82:8245  16   8   STA $04           ; Write the fractional and low integer bytes.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; For nonnegative speed, propagate carry into the upper byte. The negative path also sign extends the addend.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00
82:8251   8   8   STA $06
82:8253   8   8   PLP
```

### 84:9086

Check the variable-speed helper.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6
84:9091  16   8   XBA
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; The low byte of the swapped intermediate updates the state high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6
84:909B   8   8   STA $0BA6         ; Return a new low byte without writing either index.
84:909E   8   8   PLP
```

### 84:9FFE

Clear the three global setup bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9FFE   8   8   STZ $0BAA         ; The end of filling clears each byte initialized by the entry service.
84:A001   8   8   STZ $0BAB
84:A004   8   8   STZ $0C16
84:A007   8   8   RTL
```

### 84:A008

Write the conditional player state.

```asm
; Source    M   X   Instruction       Interpretation
84:A008   8   8   STA $0C2D         ; Store the supplied thirty, then set $0BAA to $36 and $0BAB to zero.
84:A00B   8   8   LDA #$36
84:A00D   8   8   STA $0BAA
84:A010   8   8   STZ $0BAB
84:A013   8   8   RTL
```

### 82:C70E

Transfer the enemy's integer displacement to the player.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD         ; Add current minus saved X to player X.
82:C71A  16   8   STA $0BAD
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Do the same for Y, leaving fractions alone.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP
```

### 84:A4C6

Check the final request cadence.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C6   8   8   PHP
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C
84:A4CC   8   8   AND $0008         ; The caller supplies seven. The following work is skipped unless the low three bits of the clock are zero.
84:A4CF   8   8   BNE $84:A518
```

### 80:FBAC

Linked enemy $61 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBAC   8   8   JSL $88B689       ; A distinct long call reaches a controller in the same bank as $62.
80:FBB0   8   8   RTS
```

### 88:B689

Linked enemy $61 main phase.

```asm
; Source    M   X   Instruction       Interpretation
88:B689   8   8   LDX $01
88:B68B   8   8   JMP ($B68E,X)     ; The linked record has its own three main states.
```

### 82:827D

Common setup for enemy $61.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select main phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Use ID minus one for the two-byte lookup, unlike the unadjusted dispatch index.
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear the motion words without overwriting the backlink.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 88:B694

Initialize the linked controller.

```asm
; Source    M   X   Instruction       Interpretation
88:B694   8   8   JSL $82827D
88:B698   8   8   LDA #$02
88:B69A   8   8   STA $12
88:B69C   8   8   LDA #$06
88:B69E   8   8   STA $28
88:B6A0   8   8   STZ $35           ; Clear its response timer, response state, flags and choice counters.
88:B6A2   8   8   STZ $3C
88:B6A4   8   8   STZ $34
88:B6A6   8   8   STZ $39
88:B6A8   8   8   STZ $3B
88:B6AA   8   8   LDA #$20
88:B6AC   8   8   STA $27           ; Start with 32 health. The contact field begins at four.
88:B6AE   8   8   STA $2F
88:B6B0   8   8   LDA #$04
88:B6B2   8   8   STA $26
88:B6B4   8   8   LDA #$9D
88:B6B6   8   8   STA $20
88:B6B8   8   8   LDA #$D5
88:B6BA   8   8   STA $21           ; The separate descriptor word is $D59D.
88:B6BC   8   8   LDA $7F8398
88:B6C0   8   8   ORA #$30
88:B6C2   8   8   STA $11
88:B6C4   8   8   STA $36
88:B6C6   8   8   RTL
```

### 88:B6C7

Dispatch the linked action before testing incoming damage.

```asm
; Source    M   X   Instruction       Interpretation
88:B6C7   8   8   LDA $0BCF
88:B6CA   8   8   CMP #$80
88:B6CC   8   8   BNE $88:B6D9
88:B6CE   8   8   REP #$10
88:B6D0   8  16   LDY #$019C
88:B6D3   8  16   JSL $828011
88:B6D7   8  16   SEP #$10
88:B6D9   8   8   LDX $02
88:B6DB   8   8   JSR ($B71A,X)     ; Use +$02 as an offset into nine words. Offset $10 is a separate defeat action.
88:B6DE   8   8   LDA #$80
88:B6E0   8   8   STA $2C           ; Write $80 before the shared player-contact routine.
88:B6E2   8   8   JSL $82D7D0
88:B6E6   8   8   LDA $0BCF
88:B6E9   8   8   AND #$7F
88:B6EB   8   8   BEQ $88:B70B      ; Skip both following services when the low player health is zero.
88:B6ED   8   8   JSL $849B43
88:B6F1   8   8   BEQ $88:B707      ; Zero takes the common contact path. A positive response selects a separate hit state.
88:B6F3   8   8   BPL $88:B703
88:B6F5   8   8   LDA #$10
88:B6F7   8   8   STA $02           ; The negative path exposes substate $10 to the owner on its next check.
88:B6F9   8   8   STZ $03
88:B6FB   8   8   LDA #$13
88:B6FD   8   8   JSL $8088A2
88:B701   8   8   BRA $88:B716
```

### 88:B703

Process the linked hit response.

```asm
; Source    M   X   Instruction       Interpretation
88:B703   8   8   LDA #$02
88:B705   8   8   STA $3C           ; Queue response two on a positive result.
88:B707   8   8   JSL $849B03
88:B70B   8   8   JSR $B761
88:B70E   8   8   BIT $34           ; Bit six suppresses the last conditional call, leaving the common position service.
88:B710   8   8   BVS $88:B716
88:B712   8   8   JSL $8491BE
88:B716   8   8   JML $8280B4
```

### 88:B72C

Arm the linked defeat delay.

```asm
; Source    M   X   Instruction       Interpretation
88:B72C   8   8   LDX $03
88:B72E   8   8   BNE $88:B743
88:B730   8   8   INC $03
88:B732   8   8   LDA #$28
88:B734   8   8   STA $33           ; Set forty once and assert both global bytes.
88:B736   8   8   LDA #$01
88:B738   8   8   STA $1F13
88:B73B   8   8   STA $1F14
88:B73E   8   8   JSL $849F85
88:B742   8   8   RTS
```

### 88:B743

Advance the linked main phase.

```asm
; Source    M   X   Instruction       Interpretation
88:B743   8   8   DEC $33
88:B745   8   8   BNE $88:B760
88:B747   8   8   STZ $1F3F         ; Clear $1F3F and increment $1F42 after forty decrements.
88:B74A   8   8   INC $1F42
88:B74D   8   8   LDA #$04
88:B74F   8   8   STA $01           ; Enter main phase four, reset the action and clear both earlier signals.
88:B751   8   8   STZ $02
88:B753   8   8   STA $0BD8
88:B756   8   8   STZ $1F13
88:B759   8   8   STZ $1F14
88:B75C   8   8   JSL $849FE6
88:B760   8   8   RTS
```

### 88:B761

Dispatch the independent hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
88:B761   8   8   LDX $3C
88:B763   8   8   JMP ($B766,X)     ; Three word entries use offsets zero, two and four.
```

### 88:B76C

Initialize the response hold.

```asm
; Source    M   X   Instruction       Interpretation
88:B76C   8   8   LDA #$04
88:B76E   8   8   STA $3C
88:B770   8   8   LDA #$05
88:B772   8   8   STA $28           ; Temporarily reduce the property at +$28 from six to five.
88:B774   8   8   LDA #$0E
88:B776   8   8   TRB $11
88:B778   8   8   LDA #$13
88:B77A   8   8   JSL $8088A2
88:B77E   8   8   LDA #$3C
88:B780   8   8   STA $35           ; Start a 60-visit response.
88:B782   8   8   LDA #$09
88:B784   8   8   JSL $848F07
```

### 88:B788

Idle response.

```asm
; Source    M   X   Instruction       Interpretation
88:B788   8   8   RTS               ; The default table entry and setup both end here.
```

### 88:B789

Count the response hold.

```asm
; Source    M   X   Instruction       Interpretation
88:B789   8   8   LDA $0BCF
88:B78C   8   8   AND #$7F
88:B78E   8   8   BEQ $88:B794      ; Loss of player health ends the hold immediately.
88:B790   8   8   DEC $35
88:B792   8   8   BNE $88:B7A7
88:B794   8   8   STZ $3C
88:B796   8   8   LDA #$06          ; Reinstate six and restore the saved flags.
88:B798   8   8   STA $28
88:B79A   8   8   LDA #$00
88:B79C   8   8   JSL $848F07
88:B7A0   8   8   LDA $36
88:B7A2   8   8   STA $11
88:B7A4   8   8   JMP $BD71
```

### 88:B7A7

Odd count path.

```asm
; Source    M   X   Instruction       Interpretation
88:B7A7   8   8   LDA $35
88:B7A9   8   8   LSR A
88:B7AA   8   8   BCC $88:B7B3      ; The shift exposes the timer parity in carry.
88:B7AC   8   8   LDA #$0E
88:B7AE   8   8   TRB $11
88:B7B0   8   8   JMP $BD90
```

### 88:B7B3

Even count path.

```asm
; Source    M   X   Instruction       Interpretation
88:B7B3   8   8   LDA $36
88:B7B5   8   8   STA $11           ; Restore the saved byte.
88:B7B7   8   8   JMP $BD71
```

### 88:B7BA

The linked controller also waits for alignment.

```asm
; Source    M   X   Instruction       Interpretation
88:B7BA   8   8   LDX $03
88:B7BC   8   8   BNE $88:B7D7
88:B7BE   8   8   REP #$20
88:B7C0  16   8   LDA $1E5E
88:B7C3  16   8   CMP $1E56
88:B7C6  16   8   BNE $88:B7CA
88:B7C8  16   8   INC $03           ; INC with a word accumulator touches both +$03 and +$04. The armed test reads only +$03.
88:B7CA  16   8   SEP #$20
88:B7CC   8   8   LDA #$3C
88:B7CE   8   8   STA $33           ; Load sixty. The paired $62 alignment delay is forty.
88:B7D0   8   8   LDA #$00
88:B7D2   8   8   JSL $848F07
88:B7D6   8   8   RTS
```

### 88:B7D7

Transition to the linked drop.

```asm
; Source    M   X   Instruction       Interpretation
88:B7D7   8   8   DEC $33
88:B7D9   8   8   BNE $88:B7E1
88:B7DB   8   8   LDA #$02
88:B7DD   8   8   STA $02           ; Advance after sixty decrements.
88:B7DF   8   8   STZ $03
88:B7E1   8   8   RTS
```

### 84:9B43

Check weapon candidates against the current record.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F          ; Mask and republish current health. Zero bypasses the weapon scan.
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; Scan from $1228 only when +$30 is zero and +$0E nonzero.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; An overlapping candidate passes to the common response path.
```

### 84:9B79

No weapon result.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero in byte mode.
84:9B7D   8   8   RTL
```

### 82:D7D0

Check player health and contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; Zero masked health skips the collision test.
82:D7DC   8  16   LDX #$0BA8
82:D7DF   8  16   JSL $849C0E
82:D7E3   8  16   BCS $82:D7E7      ; Carry set reaches the contact-resolution path.
82:D7E5   8  16   PLP
```

### 82:D7E7

Resolve the deeper vertical overlap horizontally.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA
82:D7F0  16  16   STA $0008
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; Only vertical overlap below eight takes the other branch.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816
82:D80F  16  16   LDX #$0001
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Adjust integer player X using the signed correction.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4
82:D821  16  16   BRA $82:D873
```

### 82:D823

Handle shallow vertical overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; Only the negative side enables the carry flag in the object record.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit zero of +$2C while leaving the adjacent byte intact.
82:D830  16  16   LDX #$0004
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868
```

### 82:820B

Apply signed displacement after acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add horizontal speed to the fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward speed from the Y position.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow with sign extension.
82:823A   8   8   STA $09
82:823C   8   8   PLP
```

### 82:8255

Negative horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF plus carry to the high position byte.
82:8259   8   8   STA $06
82:825B   8   8   PLP
```

### 80:DB87

Select the original event stream.

```asm
; Source    M   X   Instruction       Interpretation
80:DB87   8   8   PHB
80:DB88   8   8   PHD
80:DB89   8   8   PHP
80:DB8A   8   8   REP #$20
80:DB8C  16   8   LDA #$0000
80:DB8F  16   8   TCD
80:DB90  16   8   SEP #$30
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Set DB to $85.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage number as an eight-bit index.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; For $0B the word is at $8582D8. The next stream starts at $85A56D.
80:DBA0  16   8   STA $10
```

### 84:9B6D

Skip an ineligible weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Eight $40-byte entries end below $1428.
84:9B77  16  16   BCC $84:9B58
```

### 82:D845

Adjust the vertical position and contacts.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C
82:D849   8  16   BMI $82:D85B      ; A negative +$2C suppresses the extra player-state check.
82:D84B   8  16   LDA $0BD3
82:D84E   8  16   BIT #$04
82:D850   8  16   BEQ $82:D85B
82:D852   8  16   LDA #$7F
82:D854   8  16   STA $0BCE
82:D857   8  16   JSL $849F2A
82:D85B   8  16   REP #$20
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868
82:D865  16  16   LDA #$0003
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Apply the signed correction to player Y.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Set the contact bits before restoring processor flags.
82:D873  16  16   PLP
```

### 82:D874

Contact service return.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Return after restoring status.
```

### 82:D7E6

No overlap return.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; Return without modifying the current position.
```

### 84:9C0E

Require a local descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Missing descriptors force carry clear.
84:9C13   8  16   PLY
84:9C14   8  16   CLC
84:9C15   8  16   RTL
```

### 84:9C16

Require the other descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E      ; An absent second descriptor also returns carry clear.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC
84:9C1D   8  16   RTL
```

### 84:9C1E

Build collision limits.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X
84:9C47   8  16   LDX $20           ; Use paired data-bank descriptor offsets.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD
84:9C4E   8  16   LDA $0002,X       ; Sum byte two from both records for horizontal extent.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X       ; Byte three is the vertical extent.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 88:B7E2

Drop dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B7E2   8   8   LDX $03
88:B7E4   8   8   JMP ($B7E7,X)     ; Byte offset into the local word table.
```

### 88:B86C

Rise dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B86C   8   8   LDX $03
88:B86E   8   8   JMP ($B871,X)     ; Byte offset into the local word table.
```

### 88:B957

Diagonal attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B957   8   8   LDX $03
88:B959   8   8   JMP ($B95C,X)     ; Byte offset into the local word table.
```

### 88:B9CC

Partner approach dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:B9CC   8   8   LDX $03
88:B9CE   8   8   JMP ($B9D1,X)     ; Byte offset into the local word table.
```

### 88:BA9E

Fixed attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:BA9E   8   8   LDX $03
88:BAA0   8   8   JMP ($BAA3,X)     ; Byte offset into the local word table.
```

### 88:BBBB

Linked conclusion dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:BBBB   8   8   LDX $02
88:BBBD   8   8   JMP ($BBC0,X)     ; Byte offset into the local word table.
```

### 88:B7ED

Start the linked fall.

```asm
; Source    M   X   Instruction       Interpretation
88:B7ED   8   8   LDA #$02
88:B7EF   8   8   STA $03
88:B7F1   8   8   REP #$20
88:B7F3  16   8   STZ $1A
88:B7F5  16   8   STZ $1C
88:B7F7  16   8   LDA #$0040
88:B7FA  16   8   STA $1E           ; Acceleration is sixty-four with no horizontal component.
88:B7FC  16   8   SEP #$20
88:B7FE   8   8   LDA #$40
88:B800   8   8   TSB $34           ; Suppress the last service for the first thirty steps.
88:B802   8   8   LDA #$1E
88:B804   8   8   STA $33
88:B806   8   8   RTS
```

### 88:B807

The partner has its own floor check.

```asm
; Source    M   X   Instruction       Interpretation
88:B807   8   8   LDA $33
88:B809   8   8   BEQ $88:B813
88:B80B   8   8   DEC $33
88:B80D   8   8   BNE $88:B813
88:B80F   8   8   LDA #$40
88:B811   8   8   TRB $34
88:B813   8   8   REP #$20
88:B815  16   8   LDA #$027F
88:B818  16   8   CMP $08
88:B81A  16   8   SEP #$20
88:B81C   8   8   BCS $88:B847      ; While Y is at most $027F, continue integrating.
88:B81E   8   8   STA $08           ; The comparison was sixteen bits. This store updates only the low byte after SEP.
88:B820   8   8   LDA #$1E
88:B822   8   8   JSL $84A333
88:B826   8   8   LDA #$20
88:B828   8   8   JSL $8088A2
88:B82C   8   8   REP #$20
88:B82E  16   8   LDA $1C
88:B830  16   8   EOR #$FFFF
88:B833  16   8   INC A
88:B834  16   8   LSR A
88:B835  16   8   STA $1C
88:B837  16   8   CMP #$0100
88:B83A  16   8   SEP #$20
88:B83C   8   8   BCS $88:B847      ; When the halved rebound is below $0100, hold for ninety-four and skip movement.
88:B83E   8   8   LDA #$04
88:B840   8   8   STA $03
88:B842   8   8   LDA #$5E
88:B844   8   8   STA $33
88:B846   8   8   RTS
```

### 88:B847

Advance the partner fall.

```asm
; Source    M   X   Instruction       Interpretation
88:B847   8   8   JSL $828174
88:B84B   8   8   REP #$20
88:B84D  16   8   LDA #$FA00
88:B850  16   8   CMP $1C
88:B852  16   8   BMI $88:B856      ; Use the same downward clamp as the controller.
88:B854  16   8   STA $1C
88:B856  16   8   SEP #$20
88:B858   8   8   RTS
```

### 88:B859

Complete the 94-step hold.

```asm
; Source    M   X   Instruction       Interpretation
88:B859   8   8   DEC $33
88:B85B   8   8   BNE $88:B86B
88:B85D   8   8   LDA #$04
88:B85F   8   8   STA $02
88:B861   8   8   STZ $03
88:B863   8   8   REP #$20
88:B865  16   8   TDC
88:B866  16   8   STA $1F0E         ; Publish this record in the same gauge slot previously used by $62.
88:B869  16   8   SEP #$20
88:B86B   8   8   RTS
```

### 88:B877

Prepare the rise.

```asm
; Source    M   X   Instruction       Interpretation
88:B877   8   8   LDA #$02
88:B879   8   8   STA $03
88:B87B   8   8   LDA #$00
88:B87D   8   8   STA $1C
88:B87F   8   8   LDA #$01
88:B881   8   8   STA $1D           ; Set upward velocity to $0100.
88:B883   8   8   LDA #$01
88:B885   8   8   JSL $848F07
88:B889   8   8   RTS
```

### 88:B88A

Wait on the sign bit.

```asm
; Source    M   X   Instruction       Interpretation
88:B88A   8   8   LDA $0F
88:B88C   8   8   BPL $88:B898      ; Advance to step four when +$0F is negative.
88:B88E   8   8   LDA #$04
88:B890   8   8   STA $03
88:B892   8   8   LDA #$00
88:B894   8   8   JSL $848F07
88:B898   8   8   JSL $848EEA
88:B89C   8   8   RTS
```

### 88:B89D

Rise into the choice state.

```asm
; Source    M   X   Instruction       Interpretation
88:B89D   8   8   REP #$20
88:B89F  16   8   LDA #$0230
88:B8A2  16   8   CMP $08
88:B8A4  16   8   BCC $88:B8B0      ; Y at or below $0230 selects action six.
88:B8A6  16   8   STA $08
88:B8A8  16   8   SEP #$20
88:B8AA   8   8   LDA #$06
88:B8AC   8   8   STA $02
88:B8AE   8   8   STZ $03
88:B8B0   8   8   SEP #$20
88:B8B2   8   8   JSL $82825D       ; The caller moves once even when the action changes.
88:B8B6   8   8   JSL $848EEA
88:B8BA   8   8   RTS
```

### 88:B8BB

Arm a choice.

```asm
; Source    M   X   Instruction       Interpretation
88:B8BB   8   8   LDX $03
88:B8BD   8   8   BNE $88:B8C6
88:B8BF   8   8   INC $03
88:B8C1   8   8   LDA #$1E
88:B8C3   8   8   STA $33           ; Wait thirty calls before indexing the action table.
88:B8C5   8   8   RTS
```

### 88:B8C6

Escalate the action-table row.

```asm
; Source    M   X   Instruction       Interpretation
88:B8C6   8   8   DEC $33
88:B8C8   8   8   BNE $88:B8F0
88:B8CA   8   8   JSL $849086
88:B8CE   8   8   AND #$0F          ; Add a low nibble to the saved multiple of sixteen.
88:B8D0   8   8   CLC
88:B8D1   8   8   ADC $39
88:B8D3   8   8   TAX
88:B8D4   8   8   LDA $D5B3,X       ; Six rows of sixteen bytes begin at $86D5B3.
88:B8D7   8   8   CMP #$0C
88:B8D9   8   8   STA $02
88:B8DB   8   8   STZ $03
88:B8DD   8   8   BEQ $88:B8EE      ; CMP flags survive both stores. Action $0C resets the row. Other values add sixteen up to $50.
88:B8DF   8   8   LDA $39
88:B8E1   8   8   CLC
88:B8E2   8   8   ADC #$10
88:B8E4   8   8   CMP #$60
88:B8E6   8   8   BCC $88:B8EA
88:B8E8   8   8   LDA #$50
88:B8EA   8   8   STA $39
88:B8EC   8   8   BRA $88:B8F0
```

### 88:B8EE

Reset after selecting $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:B8EE   8   8   STZ $39           ; The following choice starts at row zero.
88:B8F0   8   8   JSL $848EEA
88:B8F4   8   8   RTS
```

### 88:B8F5

Select sweep speed.

```asm
; Source    M   X   Instruction       Interpretation
88:B8F5   8   8   LDX $03
88:B8F7   8   8   BNE $88:B91D
88:B8F9   8   8   INC $03
88:B8FB   8   8   REP #$30
88:B8FD  16  16   LDX #$0180
88:B900  16  16   LDA $05
88:B902  16  16   CMP #$1180
88:B905  16  16   BCC $88:B90A      ; Use +384 left of $1180 and -384 otherwise.
88:B907  16  16   LDX #$FE80
88:B90A  16  16   STX $1A
88:B90C  16  16   SEP #$30
88:B90E   8   8   LDA $27
88:B910   8   8   AND #$7F
88:B912   8   8   CMP #$10
88:B914   8   8   BCS $88:B91C
88:B916   8   8   REP #$20
88:B918  16   8   ASL $1A           ; Double the signed word when masked health falls below sixteen.
88:B91A  16   8   SEP #$20
88:B91C   8   8   RTS
```

### 88:B91D

Test proximity before moving.

```asm
; Source    M   X   Instruction       Interpretation
88:B91D   8   8   JSR $BCDA
88:B920   8   8   BNE $88:B929
88:B922   8   8   LDA #$0E
88:B924   8   8   STA $02           ; The zero result overrides the sweep with action $0E.
88:B926   8   8   STZ $03
88:B928   8   8   RTS
```

### 88:B929

Move before testing an endpoint.

```asm
; Source    M   X   Instruction       Interpretation
88:B929   8   8   JSL $848EEA
88:B92D   8   8   JSL $82823E
88:B931   8   8   LDA $1B
88:B933   8   8   BMI $88:B94B
88:B935   8   8   REP #$20
88:B937  16   8   LDA #$11C0
88:B93A  16   8   CMP $05
88:B93C  16   8   BCS $88:B954      ; Moving right continues while X is at most $11C0.
88:B93E  16   8   STA $05
88:B940  16   8   SEP #$20
88:B942   8   8   LDA #$06
88:B944   8   8   STA $02
88:B946   8   8   STZ $03
88:B948   8   8   STZ $3B           ; Reaching the endpoint clears the proximity counter.
88:B94A   8   8   RTS
```

### 88:B94B

Negative sweep speed.

```asm
; Source    M   X   Instruction       Interpretation
88:B94B   8   8   REP #$20
88:B94D  16   8   LDA #$1140
88:B950  16   8   CMP $05
88:B952  16   8   BCS $88:B93E      ; Moving left stops at or below $1140 and reuses the snap code.
88:B954  16   8   SEP #$20
88:B956   8   8   RTS
```

### 88:B962

Launch the diagonal attack.

```asm
; Source    M   X   Instruction       Interpretation
88:B962   8   8   LDA #$02
88:B964   8   8   STA $03
88:B966   8   8   REP #$30
88:B968  16  16   LDX #$0199
88:B96B  16  16   LDA $05
88:B96D  16  16   CMP #$1180
88:B970  16  16   BCC $88:B975
88:B972  16  16   LDX #$FE67
88:B975  16  16   STX $1A           ; Signed X has magnitude 409. Initial upward velocity is -307.
88:B977  16  16   LDA #$FECD
88:B97A  16  16   STA $1C
88:B97C  16  16   SEP #$30
88:B97E   8   8   LDA $27
88:B980   8   8   AND #$7F
88:B982   8   8   CMP #$10
88:B984   8   8   BCS $88:B98E
88:B986   8   8   REP #$20
88:B988  16   8   ASL $1A           ; Below sixteen health, double both velocities.
88:B98A  16   8   ASL $1C
88:B98C  16   8   SEP #$20
88:B98E   8   8   RTS
```

### 88:B98F

Change direction at the floor.

```asm
; Source    M   X   Instruction       Interpretation
88:B98F   8   8   REP #$20
88:B991  16   8   LDA #$027F
88:B994  16   8   CMP $08
88:B996  16   8   BCS $88:B9A3      ; After crossing $027F set upward speed to one pixel. A final two-axis integration follows.
88:B998  16   8   STA $08
88:B99A  16   8   LDX #$04
88:B99C  16   8   STX $03
88:B99E  16   8   LDA #$0100
88:B9A1  16   8   STA $1C
88:B9A3  16   8   SEP #$20
88:B9A5   8   8   JSL $82820A
88:B9A9   8   8   JSL $848EEA
88:B9AD   8   8   RTS
```

### 88:B9AE

Finish the diagonal path.

```asm
; Source    M   X   Instruction       Interpretation
88:B9AE   8   8   REP #$20
88:B9B0  16   8   LDA #$0230
88:B9B3  16   8   CMP $08
88:B9B5  16   8   BCC $88:B9C1
88:B9B7  16   8   STA $08
88:B9B9  16   8   SEP #$20
88:B9BB   8   8   LDA #$06
88:B9BD   8   8   STA $02           ; After snapping near $0230, return to choice state six and still advance vertically.
88:B9BF   8   8   STZ $03
88:B9C1   8   8   SEP #$20
88:B9C3   8   8   JSL $82825D
88:B9C7   8   8   JSL $848EEA
88:B9CB   8   8   RTS
```

### 88:B9DB

Partner side of the moving alignment.

```asm
; Source    M   X   Instruction       Interpretation
88:B9DB   8   8   LDA #$02
88:B9DD   8   8   STA $03
88:B9DF   8   8   STZ $1F3F         ; Clear the signal awaited at $88C20F.
88:B9E2   8   8   REP #$30
88:B9E4  16  16   LDX $37           ; Use the $62 backlink to choose the direction of a one-pixel step.
88:B9E6  16  16   LDY #$0100
88:B9E9  16  16   LDA $0005,X
88:B9EC  16  16   CMP $05
88:B9EE  16  16   BCS $88:B9F3
88:B9F0  16  16   LDY #$FF00
88:B9F3  16  16   STY $1A
88:B9F5  16  16   SEP #$30
88:B9F7   8   8   RTS
```

### 88:B9F8

Arrive within two integer pixels.

```asm
; Source    M   X   Instruction       Interpretation
88:B9F8   8   8   JSR $BD12
88:B9FB   8   8   BCS $88:BA10      ; Carry clear sets the contact amount to ten and zeroes both speeds before the ensuing call.
88:B9FD   8   8   LDA #$04
88:B9FF   8   8   STA $03
88:BA01   8   8   LDA #$0A
88:BA03   8   8   STA $26
88:BA05   8   8   REP #$20
88:BA07  16   8   LDA #$0000
88:BA0A  16   8   STA $1C
88:BA0C  16   8   STZ $1A
88:BA0E  16   8   SEP #$20
88:BA10   8   8   JSL $82823E
88:BA14   8   8   JSL $848EEA
88:BA18   8   8   RTS
```

### 88:BA19

Strike and bounce.

```asm
; Source    M   X   Instruction       Interpretation
88:BA19   8   8   REP #$20
88:BA1B  16   8   LDA #$027F
88:BA1E  16   8   CMP $08
88:BA20  16   8   SEP #$20
88:BA22   8   8   BCS $88:BA53
88:BA24   8   8   STA $08           ; After the word comparison, only the low Y byte is written.
88:BA26   8   8   LDA #$1E
88:BA28   8   8   JSL $84A333
88:BA2C   8   8   LDA #$20
88:BA2E   8   8   JSL $8088A2
88:BA32   8   8   REP #$20
88:BA34  16   8   LDA $1C
88:BA36  16   8   EOR #$FFFF
88:BA39  16   8   INC A
88:BA3A  16   8   LSR A
88:BA3B  16   8   STA $1C
88:BA3D  16   8   CMP #$0100
88:BA40  16   8   SEP #$20
88:BA42   8   8   BCS $88:BA53
88:BA44   8   8   LDA #$06
88:BA46   8   8   STA $03
88:BA48   8   8   LDA #$04
88:BA4A   8   8   STA $26           ; A weak rebound restores the contact amount to four.
88:BA4C   8   8   LDA #$01
88:BA4E   8   8   JSL $848F07
88:BA52   8   8   RTS
```

### 88:BA53

Continue the strike.

```asm
; Source    M   X   Instruction       Interpretation
88:BA53   8   8   JSL $828174
88:BA57   8   8   REP #$20
88:BA59  16   8   LDA #$FA00
88:BA5C  16   8   CMP $1C
88:BA5E  16   8   BMI $88:BA62      ; Apply the downward cap.
88:BA60  16   8   STA $1C
88:BA62  16   8   SEP #$20
88:BA64   8   8   RTS
```

### 88:BA65

Wait for the next sign marker.

```asm
; Source    M   X   Instruction       Interpretation
88:BA65   8   8   LDA $0F
88:BA67   8   8   BPL $88:BA7B      ; When negative, select the lifting step and set upward speed to one pixel.
88:BA69   8   8   LDA #$08
88:BA6B   8   8   STA $03
88:BA6D   8   8   LDA #$00
88:BA6F   8   8   STA $1C
88:BA71   8   8   LDA #$01
88:BA73   8   8   STA $1D
88:BA75   8   8   LDA #$00
88:BA77   8   8   JSL $848F07
88:BA7B   8   8   JSL $848EEA
88:BA7F   8   8   RTS
```

### 88:BA80

Release the mobile alignment.

```asm
; Source    M   X   Instruction       Interpretation
88:BA80   8   8   REP #$20
88:BA82  16   8   LDA #$0230
88:BA85  16   8   CMP $08
88:BA87  16   8   BCC $88:BA97
88:BA89  16   8   STA $08
88:BA8B  16   8   SEP #$20
88:BA8D   8   8   LDA #$08
88:BA8F   8   8   STA $02
88:BA91   8   8   STZ $03
88:BA93   8   8   STA $1F3F         ; Write eight to $1F3F after snapping to Y $0230. The owner can now leave action $0A.
88:BA96   8   8   RTS
```

### 88:BA97

Rise toward release.

```asm
; Source    M   X   Instruction       Interpretation
88:BA97  16   8   SEP #$20
88:BA99   8   8   JSL $82825D       ; Only the approach path advances here.
88:BA9D   8   8   RTS
```

### 88:BCDA

Require two simultaneous horizontal ranges.

```asm
; Source    M   X   Instruction       Interpretation
88:BCDA   8   8   REP #$30
88:BCDC  16  16   LDX $37
88:BCDE  16  16   LDA $0005,X
88:BCE1  16  16   SEC
88:BCE2  16  16   SBC $05
88:BCE4  16  16   BPL $88:BCEA
88:BCE6  16  16   EOR #$FFFF
88:BCE9  16  16   INC A
88:BCEA  16  16   CMP #$0020
88:BCED  16  16   BCS $88:BD0D      ; The $62 owner must be fewer than 32 pixels away.
88:BCEF  16  16   LDA $0BAD
88:BCF2  16  16   SEC
88:BCF3  16  16   SBC $05
88:BCF5  16  16   BPL $88:BCFB
88:BCF7  16  16   EOR #$FFFF
88:BCFA  16  16   INC A
88:BCFB  16  16   CMP #$0020
88:BCFE  16  16   BCS $88:BD0D      ; The player must also be fewer than 32 pixels away.
88:BD00  16  16   SEP #$30
88:BD02   8   8   INC $3B
88:BD04   8   8   LDA $3B
88:BD06   8   8   CMP #$03
88:BD08   8   8   BCS $88:BD0D      ; Increment before checking three. Under normal counts only values one and two return zero.
88:BD0A   8   8   LDA #$00
88:BD0C   8   8   RTS
```

### 88:BD0D

Suppress the proximity override.

```asm
; Source    M   X   Instruction       Interpretation
88:BD0D  16  16   SEP #$30
88:BD0F   8   8   LDA #$01          ; Return one after either rejection.
88:BD11   8   8   RTS
```

### 88:BD12

Test X against the backlink.

```asm
; Source    M   X   Instruction       Interpretation
88:BD12   8   8   REP #$30
88:BD14  16  16   LDX $37
88:BD16  16  16   LDA $0005,X
88:BD19  16  16   SEC
88:BD1A  16  16   SBC $05
88:BD1C  16  16   BPL $88:BD22
88:BD1E  16  16   EOR #$FFFF
88:BD21  16  16   INC A
88:BD22  16  16   CMP #$0002        ; Carry clear identifies a gap of zero or one pixel.
88:BD25  16  16   SEP #$30
88:BD27   8   8   RTS
```

### 88:BAB3

Start the coordinated fixed-point attack.

```asm
; Source    M   X   Instruction       Interpretation
88:BAB3   8   8   LDA #$02
88:BAB5   8   8   STA $03
88:BAB7   8   8   REP #$30
88:BAB9  16  16   LDX #$0180
88:BABC  16  16   LDA #$11C0
88:BABF  16  16   CMP $05
88:BAC1  16  16   BCS $88:BAC6      ; Move at 384 units toward $11C0.
88:BAC3  16  16   LDX #$FE80
88:BAC6  16  16   STX $1A
88:BAC8  16  16   SEP #$30
88:BACA   8   8   STZ $3A           ; Reset the secondary row and both handshake bits.
88:BACC   8   8   STZ $1F40
88:BACF   8   8   RTS
```

### 88:BAD0

Align horizontally.

```asm
; Source    M   X   Instruction       Interpretation
88:BAD0   8   8   REP #$20
88:BAD2  16   8   LDA $05
88:BAD4  16   8   SEC
88:BAD5  16   8   SBC #$11C0
88:BAD8  16   8   BPL $88:BADE
88:BADA  16   8   EOR #$FFFF
88:BADD  16   8   INC A
88:BADE  16   8   CMP #$0002
88:BAE1  16   8   BCS $88:BAF4      ; Within two pixels, snap to $11C0 and set upward speed to -320.
88:BAE3  16   8   LDA #$11C0
88:BAE6  16   8   STA $05
88:BAE8  16   8   LDA #$FEC0
88:BAEB  16   8   STA $1C
88:BAED  16   8   SEP #$20
88:BAEF   8   8   LDA #$04
88:BAF1   8   8   STA $03
88:BAF3   8   8   RTS
```

### 88:BAF4

Move toward the meeting point.

```asm
; Source    M   X   Instruction       Interpretation
88:BAF4  16   8   SEP #$20
88:BAF6   8   8   JSL $82823E       ; The unsnapped branch continues horizontal movement.
88:BAFA   8   8   JSL $848EEA
88:BAFE   8   8   RTS
```

### 88:BAFF

Align vertically.

```asm
; Source    M   X   Instruction       Interpretation
88:BAFF   8   8   REP #$20
88:BB01  16   8   LDA #$025F
88:BB04  16   8   CMP $08
88:BB06  16   8   BCS $88:BB16      ; Wait until integer Y exceeds $025F and clamp back to it.
88:BB08  16   8   STA $08
88:BB0A  16   8   SEP #$20
88:BB0C   8   8   LDA #$06
88:BB0E   8   8   STA $03
88:BB10   8   8   LDA #$80
88:BB12   8   8   TSB $1F40         ; Set bit seven of the handshake. The owner contributes bit six.
88:BB15   8   8   RTS
```

### 88:BB16

Continue vertical approach.

```asm
; Source    M   X   Instruction       Interpretation
88:BB16  16   8   SEP #$20
88:BB18   8   8   JSL $82825D       ; Move only while Y is still at most $025F.
88:BB1C   8   8   JSL $848EEA
88:BB20   8   8   RTS
```

### 88:BB21

Begin a projectile cycle.

```asm
; Source    M   X   Instruction       Interpretation
88:BB21   8   8   LDA $1F40
88:BB24   8   8   CMP #$C0          ; Require the exact pair of handshake bits.
88:BB26   8   8   BNE $88:BB33
88:BB28   8   8   LDA #$08
88:BB2A   8   8   STA $03
88:BB2C   8   8   LDA #$78
88:BB2E   8   8   STA $33           ; Start a 120-visit hold.
88:BB30   8   8   JMP $BD32         ; Tail-call the projectile constructor once per successful entry to this step.
```

### 88:BB33

Wait until the two bits are ready.

```asm
; Source    M   X   Instruction       Interpretation
88:BB33   8   8   JSL $848EEA       ; No allocation or countdown yet.
88:BB37   8   8   RTS
```

### 88:BB38

Hold before choosing a repeat.

```asm
; Source    M   X   Instruction       Interpretation
88:BB38   8   8   JSL $848EEA
88:BB3C   8   8   DEC $33
88:BB3E   8   8   BNE $88:BB59      ; Remain here until the 120th decrement.
88:BB40   8   8   LDA #$0A
88:BB42   8   8   STA $03
88:BB44   8   8   LDX #$5E
88:BB46   8   8   LDA $27
88:BB48   8   8   AND #$7F
88:BB4A   8   8   CMP #$10
88:BB4C   8   8   BCS $88:BB50      ; After expiry use 94 steps at health 16 or above and 20 below it.
88:BB4E   8   8   LDX #$14
88:BB50   8   8   STX $33
88:BB52   8   8   LDA $36
88:BB54   8   8   STA $11
88:BB56   8   8   JMP $BD71
```

### 88:BB59

Nonterminal hold update.

```asm
; Source    M   X   Instruction       Interpretation
88:BB59   8   8   JMP $BD97         ; No action-table read on this path.
```

### 88:BB5C

Choose another cycle or finish.

```asm
; Source    M   X   Instruction       Interpretation
88:BB5C   8   8   JSL $848EEA
88:BB60   8   8   DEC $33
88:BB62   8   8   BNE $88:BB88
88:BB64   8   8   JSL $849086
88:BB68   8   8   AND #$0F
88:BB6A   8   8   CLC
88:BB6B   8   8   ADC $3A
88:BB6D   8   8   TAX
88:BB6E   8   8   LDA $D613,X       ; Use a fresh low nibble and the secondary row offset.
88:BB71   8   8   CMP #$06
88:BB73   8   8   STA $03
88:BB75   8   8   BNE $88:BB86      ; Only result six repeats via $88BB21.
88:BB77   8   8   LDA $3A
88:BB79   8   8   CLC
88:BB7A   8   8   ADC #$10
88:BB7C   8   8   CMP #$30
88:BB7E   8   8   BCC $88:BB82      ; Advance the row by sixteen up to offset $20.
88:BB80   8   8   LDA #$20
88:BB82   8   8   STA $3A
88:BB84   8   8   BRA $88:BB88
```

### 88:BB86

Reset the secondary row.

```asm
; Source    M   X   Instruction       Interpretation
88:BB86   8   8   STZ $3A           ; The finish path clears the row offset.
88:BB88   8   8   RTS
```

### 88:BB89

Prepare the final rise.

```asm
; Source    M   X   Instruction       Interpretation
88:BB89   8   8   LDA #$0E
88:BB8B   8   8   STA $03
88:BB8D   8   8   LDA #$00
88:BB8F   8   8   STA $1C
88:BB91   8   8   LDA #$02
88:BB93   8   8   STA $1D           ; Set upward speed to two pixels.
88:BB95   8   8   STZ $1F41         ; Clear the release signal here, after all projectile cycles.
88:BB98   8   8   RTS
```

### 88:BB99

Release after the final rise.

```asm
; Source    M   X   Instruction       Interpretation
88:BB99   8   8   REP #$20
88:BB9B  16   8   LDA #$0230
88:BB9E  16   8   CMP $08
88:BBA0  16   8   BCC $88:BBB0
88:BBA2  16   8   STA $08
88:BBA4  16   8   SEP #$20
88:BBA6   8   8   LDA #$08
88:BBA8   8   8   STA $02
88:BBAA   8   8   STZ $03
88:BBAC   8   8   STA $1F41         ; Write eight to $1F41, allowing the owner to exit its final waiting step.
88:BBAF   8   8   RTS
```

### 88:BBB0

Move toward the final rise target.

```asm
; Source    M   X   Instruction       Interpretation
88:BBB0  16   8   SEP #$20
88:BBB2   8   8   JSL $82825D       ; Advance only while above the numeric target.
88:BBB6   8   8   JSL $848EEA
88:BBBA   8   8   RTS
```

### 88:BBCC

Start the linked final sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:BBCC   8   8   LDA #$02
88:BBCE   8   8   STA $02
88:BBD0   8   8   LDY #$02
88:BBD2   8   8   LDA #$F6
88:BBD4   8   8   JSL $80887F
88:BBD8   8   8   LDA #$30
88:BBDA   8   8   TSB $0BB9
88:BBDD   8   8   LDA #$FF
88:BBDF   8   8   STA $33           ; Load 255, restore saved attributes and enter substate two.
88:BBE1   8   8   JSR $BD71
88:BBE4   8   8   LDA $36
88:BBE6   8   8   STA $11
88:BBE8   8   8   LDA #$0A
88:BBEA   8   8   JSL $848F07
88:BBEE   8   8   JML $8280B4
```

### 88:BBF2

Run the paired long countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BBF2   8   8   LDA $0B9C
88:BBF5   8   8   AND #$1F
88:BBF7   8   8   BNE $88:BBFF
88:BBF9   8   8   LDA #$20
88:BBFB   8   8   JSL $84A333
88:BBFF   8   8   DEC $33
88:BC01   8   8   BNE $88:BC07      ; On expiry set +$02 to four, then run the common effect call once more.
88:BC03   8   8   LDA #$04
88:BC05   8   8   STA $02
88:BC07   8   8   REP #$20
88:BC09  16   8   LDA #$FFE0
88:BC0C  16   8   STA $0000
88:BC0F  16   8   LDA #$FFF0
88:BC12  16   8   STA $0002
88:BC15  16   8   LDA #$003F
88:BC18  16   8   STA $0004
88:BC1B  16   8   LDA #$001F
88:BC1E  16   8   STA $0006
88:BC21  16   8   SEP #$20
88:BC23   8   8   LDA #$03
88:BC25   8   8   STA $0008         ; The request mask is three here. The owner uses seven.
88:BC28   8   8   JSL $8280B4
88:BC2C   8   8   JML $84A4C6
```

### 88:BC30

Start the next linked countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BC30   8   8   LDA #$06
88:BC32   8   8   STA $02           ; Select substate six before two fixed block transfers.
88:BC34   8   8   PHB
88:BC35   8   8   REP #$30
88:BC37  16  16   LDX #$D526
88:BC3A  16  16   LDY #$0AA1
88:BC3D  16  16   LDA #$0006
88:BC40  16  16   MVN $86,$00
88:BC43  16  16   LDX #$D52D
88:BC46  16  16   LDY #$0B22
88:BC49  16  16   LDA #$0009
88:BC4C  16  16   MVN $86,$00
88:BC4F  16  16   JSR $ADFC
88:BC52  16  16   SEP #$30
88:BC54   8   8   PLB
88:BC55   8   8   LDA #$3F
88:BC57   8   8   STA $00CA
88:BC5A   8   8   STZ $00CB
88:BC5D   8   8   LDA #$01
88:BC5F   8   8   STA $3D
88:BC61   8   8   JSR $AD92
88:BC64   8   8   LDA #$C0
88:BC66   8   8   STA $33           ; Use 192 visits before signalling the waiting owner.
88:BC68   8   8   JML $8280B4
```

### 88:BC6C

Signal the owner on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
88:BC6C   8   8   LDA $0B9C
88:BC6F   8   8   AND #$01
88:BC71   8   8   BNE $88:BC7B      ; Even clock values increment +$3D until it equals 31.
88:BC73   8   8   LDA $3D
88:BC75   8   8   CMP #$1F
88:BC77   8   8   BEQ $88:BC7B
88:BC79   8   8   INC $3D
88:BC7B   8   8   LDA $33
88:BC7D   8   8   CMP #$B0
88:BC7F   8   8   BNE $88:BC87
88:BC81   8   8   LDA #$21
88:BC83   8   8   JSL $8088A2
88:BC87   8   8   DEC $33           ; Decrement on every visit.
88:BC89   8   8   LDA $33
88:BC8B   8   8   BNE $88:BCA3
88:BC8D   8   8   LDA #$08
88:BC8F   8   8   STA $02
88:BC91   8   8   LDA #$1F
88:BC93   8   8   STA $00CB
88:BC96   8   8   STA $00CC
88:BC99   8   8   STA $00CD
88:BC9C   8   8   STZ $0AA1
88:BC9F   8   8   INC $1F3F         ; When the timer reaches zero, increment $1F3F. This is the owner release gate.
88:BCA2   8   8   RTL
```

### 88:BCA3

Early portion of the countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BCA3   8   8   CMP #$B0
88:BCA5   8   8   BCC $88:BCAE      ; Select the later service below 176 after decrement.
88:BCA7   8   8   JSR $AD92
88:BCAA   8   8   JML $8280B4
```

### 88:BCAE

Later portion of the countdown.

```asm
; Source    M   X   Instruction       Interpretation
88:BCAE   8   8   JSR $ADB9
88:BCB1   8   8   JML $8280B4       ; Tail-call the position service.
```

### 88:BCB5

Commit the stage transition.

```asm
; Source    M   X   Instruction       Interpretation
88:BCB5   8   8   LDA $0B9C
88:BCB8   8   8   AND #$01
88:BCBA   8   8   BNE $88:BCD5      ; Only even clock values advance the three counters initialized to 31.
88:BCBC   8   8   DEC $00CB
88:BCBF   8   8   DEC $00CC
88:BCC2   8   8   DEC $00CD
88:BCC5   8   8   BNE $88:BCD5
88:BCC7   8   8   LDA #$01
88:BCC9   8   8   STA $1F23         ; At expiry write one to $1F23 and three to $1F7B, then select the final action.
88:BCCC   8   8   LDA #$03
88:BCCE   8   8   STA $1F7B
88:BCD1   8   8   LDA #$0A
88:BCD3   8   8   STA $02
88:BCD5   8   8   RTL
```

### 88:BCD6

End the linked record.

```asm
; Source    M   X   Instruction       Interpretation
88:BCD6   8   8   JML $828398       ; Use the same header release as $62.
```

### 88:BD28

Follow-up projectile request.

```asm
; Source    M   X   Instruction       Interpretation
88:BD28   8   8   STZ $0002
88:BD2B   8   8   STZ $0003
88:BD2E   8   8   LDA #$01          ; Use subtype one and no vertical offset.
88:BD30   8   8   BRA $88:BD3E
```

### 88:BD32

Initial projectile request.

```asm
; Source    M   X   Instruction       Interpretation
88:BD32   8   8   LDA #$1A
88:BD34   8   8   STA $0002         ; Offset Y by 26 pixels. The initial subtype is zero.
88:BD37   8   8   LDA #$00
88:BD39   8   8   STA $0003
88:BD3C   8   8   LDA #$00
```

### 88:BD3E

Request a projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
88:BD3E   8   8   STA $0000
88:BD41   8   8   JSL $828358       ; The separate eight-slot projectile pool uses the same record width as the enemy pool.
```

### 88:BD45

Construct the projectile without a parent pointer.

```asm
; Source    M   X   Instruction       Interpretation
88:BD45   8  16   BNE $88:BD6E      ; Failure skips all writes and returns to the existing countdown.
88:BD47   8  16   INC $0000,X
88:BD4A   8  16   LDA #$2A
88:BD4C   8  16   STA $000A,X       ; Publish ID $2A with the selected subtype.
88:BD4F   8  16   LDA $0000
88:BD52   8  16   STA $000B,X
88:BD55   8  16   LDA $11
88:BD57   8  16   STA $0011,X
88:BD5A   8  16   LDA $18
88:BD5C   8  16   STA $0018,X
88:BD5F   8  16   REP #$21
88:BD61  16  16   LDA $08
88:BD63  16  16   ADC $0002
88:BD66  16  16   STA $0008,X       ; Store adjusted integer Y followed by the current integer X.
88:BD69  16  16   LDA $05
88:BD6B  16  16   STA $0005,X
88:BD6E  16  16   SEP #$30
88:BD70   8   8   RTS
```

### 82:8358

Search the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X       ; First zero header wins at stride $40.
82:8360  16  16   BEQ $82:833B
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; The exclusive limit $1628 admits eight records starting at $1428.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01
82:8371   8  16   RTL
```

### 80:D4F3

Projectile dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; Double the projectile ID to index the bank $80 word directory at $F793.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)
```

### 80:F8C6

Projectile $2A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C6   8   8   JSL $88BDB4       ; Use D as the projectile address for the long call.
80:F8CA   8   8   RTS
```

### 88:BDB4

Dispatch projectile $2A.

```asm
; Source    M   X   Instruction       Interpretation
88:BDB4   8   8   LDX $01
88:BDB6   8   8   JMP ($BDB9,X)     ; Three main phase entries.
```

### 88:BDBF

Separate the identical-ID projectiles by subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:BDBF   8   8   LDA #$02
88:BDC1   8   8   STA $01
88:BDC3   8   8   LDA #$04
88:BDC5   8   8   STA $12
88:BDC7   8   8   LDA #$08
88:BDC9   8   8   STA $26           ; Initialize contact amount and health to eight.
88:BDCB   8   8   STA $27
88:BDCD   8   8   STZ $30
88:BDCF   8   8   LDA #$EB
88:BDD1   8   8   STA $11
88:BDD3   8   8   LDA $0B
88:BDD5   8   8   BEQ $88:BDDB      ; The initial subtype follows action zero. The follow-up enters action four.
88:BDD7   8   8   LDA #$04
88:BDD9   8   8   STA $02
88:BDDB   8   8   LDA #$A0
88:BDDD   8   8   STA $16
88:BDDF   8   8   RTL
```

### 88:BDE0

Execute before checking global dismissal.

```asm
; Source    M   X   Instruction       Interpretation
88:BDE0   8   8   LDX $02
88:BDE2   8   8   JSR ($BDF6,X)     ; Index eight actions using the current action byte.
88:BDE5   8   8   LDA $1F42
88:BDE8   8   8   BEQ $88:BDEE      ; If $1F42 is nonzero, queue release for the next main dispatch. This visit still runs the remaining checks.
88:BDEA   8   8   LDA #$04
88:BDEC   8   8   STA $01
88:BDEE   8   8   JSL $849B03
88:BDF2   8   8   JML $8280B4
```

### 88:BE06

Arm the first projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:BE06   8   8   LDX $03
88:BE08   8   8   BNE $88:BE1F
88:BE0A   8   8   INC $03
88:BE0C   8   8   LDA #$1E
88:BE0E   8   8   STA $1F           ; Load thirty on the initial step and select descriptor $D5A7.
88:BE10   8   8   LDA #$A7
88:BE12   8   8   STA $20
88:BE14   8   8   LDA #$D5
88:BE16   8   8   STA $21
88:BE18   8   8   LDA #$02
88:BE1A   8   8   JSL $848F07
88:BE1E   8   8   RTS
```

### 88:BE1F

Attempt the follow-up after thirty decrements.

```asm
; Source    M   X   Instruction       Interpretation
88:BE1F   8   8   DEC $1F
88:BE21   8   8   BNE $88:BE2C
88:BE23   8   8   LDA #$02
88:BE25   8   8   STA $02           ; Advance action before making the separate slot request. A failure does not repeat the attempt.
88:BE27   8   8   STZ $03
88:BE29   8   8   JMP $BD28
```

### 88:BE2C

Continue the first hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE2C   8   8   JSL $848EEA       ; No second allocation until expiry.
88:BE30   8   8   RTS
```

### 88:BE31

Arm the remaining hold.

```asm
; Source    M   X   Instruction       Interpretation
88:BE31   8   8   LDX $03
88:BE33   8   8   BNE $88:BE42
88:BE35   8   8   INC $03
88:BE37   8   8   LDA #$3C
88:BE39   8   8   STA $1F           ; The initial projectile remains for a second countdown of sixty.
88:BE3B   8   8   LDA #$03
88:BE3D   8   8   JSL $848F07
88:BE41   8   8   RTS
```

### 88:BE42

Retire the initial projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:BE42   8   8   DEC $1F
88:BE44   8   8   BNE $88:BE4A
88:BE46   8   8   LDA #$04
88:BE48   8   8   STA $01           ; The next dispatch handles release.
88:BE4A   8   8   JSL $848EEA
88:BE4E   8   8   RTS
```

### 88:BE4F

First follow-up interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BE4F   8   8   LDX $03
88:BE51   8   8   BNE $88:BE62
88:BE53   8   8   INC $03
88:BE55   8   8   LDA #$1E
88:BE57   8   8   STA $1F
88:BE59   8   8   STA $30           ; Set both the timer and the local status to thirty.
88:BE5B   8   8   LDA #$04
88:BE5D   8   8   JSL $848F07
88:BE61   8   8   RTS
```

### 88:BE62

Count the first interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BE62   8   8   DEC $1F
88:BE64   8   8   BNE $88:BE6C
88:BE66   8   8   LDA #$06
88:BE68   8   8   STA $02           ; Advance to action six.
88:BE6A   8   8   STZ $03
88:BE6C   8   8   JSL $848EEA
88:BE70   8   8   RTS
```

### 88:BE71

Second follow-up interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BE71   8   8   LDX $03
88:BE73   8   8   BNE $88:BE82
88:BE75   8   8   INC $03
88:BE77   8   8   LDA #$1E
88:BE79   8   8   STA $1F           ; Load another thirty on entry.
88:BE7B   8   8   LDA #$05
88:BE7D   8   8   JSL $848F07
88:BE81   8   8   RTS
```

### 88:BE82

Count the second interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BE82   8   8   DEC $1F
88:BE84   8   8   BNE $88:BE8C
88:BE86   8   8   LDA #$08
88:BE88   8   8   STA $02           ; Advance to action eight.
88:BE8A   8   8   STZ $03
88:BE8C   8   8   JSL $848EEA
88:BE90   8   8   RTS
```

### 88:BE91

Third follow-up interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BE91   8   8   LDX $03
88:BE93   8   8   BNE $88:BEAC
88:BE95   8   8   INC $03
88:BE97   8   8   LDA #$1E
88:BE99   8   8   STA $1F
88:BE9B   8   8   STZ $30           ; Clear +$30 and install descriptor $D5AB.
88:BE9D   8   8   LDA #$AB
88:BE9F   8   8   STA $20
88:BEA1   8   8   LDA #$D5
88:BEA3   8   8   STA $21
88:BEA5   8   8   LDA #$06
88:BEA7   8   8   JSL $848F07
88:BEAB   8   8   RTS
```

### 88:BEAC

Count the third interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BEAC   8   8   DEC $1F
88:BEAE   8   8   BNE $88:BEB6
88:BEB0   8   8   LDA #$0A
88:BEB2   8   8   STA $02           ; Advance to action $0A.
88:BEB4   8   8   STZ $03
88:BEB6   8   8   JSL $848EEA
88:BEBA   8   8   RTS
```

### 88:BEBB

Fourth follow-up interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BEBB   8   8   LDX $03
88:BEBD   8   8   BNE $88:BED4
88:BEBF   8   8   INC $03
88:BEC1   8   8   LDA #$1E
88:BEC3   8   8   STA $1F           ; Load the final thirty and install $D5AF.
88:BEC5   8   8   LDA #$AF
88:BEC7   8   8   STA $20
88:BEC9   8   8   LDA #$D5
88:BECB   8   8   STA $21
88:BECD   8   8   LDA #$07
88:BECF   8   8   JSL $848F07
88:BED3   8   8   RTS
```

### 88:BED4

Count the fourth interval.

```asm
; Source    M   X   Instruction       Interpretation
88:BED4   8   8   DEC $1F
88:BED6   8   8   BNE $88:BEDE
88:BED8   8   8   LDA #$0C
88:BEDA   8   8   STA $02           ; Advance to motion action $0C.
88:BEDC   8   8   STZ $03
88:BEDE   8   8   JSL $848EEA
88:BEE2   8   8   RTS
```

### 88:BEE3

Prepare the leftward shot.

```asm
; Source    M   X   Instruction       Interpretation
88:BEE3   8   8   LDX $03
88:BEE5   8   8   BNE $88:BF09
88:BEE7   8   8   INC $03
88:BEE9   8   8   REP #$20
88:BEEB  16   8   LDA #$FA00
88:BEEE  16   8   STA $1A           ; Start X velocity at -1536 in signed 8.8 units. Vertical speed starts at zero.
88:BEF0  16   8   STZ $1C
88:BEF2  16   8   STZ $1E
88:BEF4  16   8   LDA $08
88:BEF6  16   8   SEC
88:BEF7  16   8   SBC $0BB0
88:BEFA  16   8   BMI $88:BF00      ; A negative Y difference skips adjustment. Otherwise store the unsigned quarter of the difference.
88:BEFC  16   8   LSR A
88:BEFD  16   8   LSR A
88:BEFE  16   8   STA $1E
88:BF00  16   8   SEP #$20
88:BF02   8   8   LDA #$44
88:BF04   8   8   JSL $8088A2
88:BF08   8   8   RTS
```

### 88:BF09

Check the left stop before each step.

```asm
; Source    M   X   Instruction       Interpretation
88:BF09   8   8   REP #$20
88:BF0B  16   8   LDA #$1100
88:BF0E  16   8   CMP $05
88:BF10  16   8   BCC $88:BF1D      ; At X of $1100 or less, snap and advance without another step.
88:BF12  16   8   STA $05
88:BF14  16   8   SEP #$20
88:BF16   8   8   LDA #$0E
88:BF18   8   8   STA $02
88:BF1A   8   8   STZ $03
88:BF1C   8   8   RTS
```

### 88:BF1D

Integrate before the next stop test.

```asm
; Source    M   X   Instruction       Interpretation
88:BF1D  16   8   SEP #$20
88:BF1F   8   8   JSL $8281B2       ; The service adds the low acceleration byte to upward speed.
88:BF23   8   8   JSL $848EEA
88:BF27   8   8   RTS
```

### 88:BF28

Terminal projectile state.

```asm
; Source    M   X   Instruction       Interpretation
88:BF28   8   8   LDX $03
88:BF2A   8   8   BNE $88:BF37
88:BF2C   8   8   INC $03
88:BF2E   8   8   STZ $30           ; Clear local status again.
88:BF30   8   8   LDA #$05
88:BF32   8   8   JSL $848F07
88:BF36   8   8   RTS
```

### 88:BF37

Retire after the sign marker.

```asm
; Source    M   X   Instruction       Interpretation
88:BF37   8   8   LDA $0F
88:BF39   8   8   BPL $88:BF3F
88:BF3B   8   8   LDA #$04
88:BF3D   8   8   STA $01           ; Negative +$0F selects release phase four.
88:BF3F   8   8   JSL $848EEA
88:BF43   8   8   RTS
```

### 88:BF44

Release projectile $2A.

```asm
; Source    M   X   Instruction       Interpretation
88:BF44   8   8   JML $8283A3       ; The common release clears an additional word at +$2C.
```

### 82:83A3

Projectile release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C           ; Clear +$2C along with the usual three status words.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:81B2

Apply the projectile adjustment.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C           ; Add the low byte at +$1E to upward speed.
82:81BD  16   8   STA $1C
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Subtract the high byte at +$1F from X speed, then integrate both axes.
82:81CD  16   8   BRA $82:820B
```

### 84:9E10

Resolve a weapon response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28           ; Double the actor's +$28 selector to fetch a relative word, then add the weapon ID.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Negative response bytes dispatch by their low seven bits. Other entries are direct damage.
84:9E43   8  16   BPL $84:9E53
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Response $80 dispatches the first special handler.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Direct response path.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero damage entry clears the primary return byte.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the damage from the target's low seven health bits.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94      ; Results at or below zero enter the lethal branch.
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Direct lethal result and response merge.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Publish return byte $FF after clearing health.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Nonlethal and lethal direct responses both set health bit seven.
84:9EA4   8  16   LDA #$00          ; Collect the contact side before returning.
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Resolve a stationary hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Use integer X to choose a side when the weapon speed is zero.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Return the primary response in A.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Preserve the result across the helper call.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; The final PLA supplies the zero and sign flags checked by $61.
84:9EE4   8   8   RTL
```

### 84:9EE9

Special response $80.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set the weapon phase to four.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X
84:9EFE   8  16   STZ $0004         ; Clear the primary result and increment the secondary result. There is no direct target-health subtraction here.
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 80:D4A3

Projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Use the current slot as D with byte registers.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; Scan eight records at stride $40.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Preserve the projectile position.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20          ; Copy integer coordinates before selecting a projectile handler.
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
```

### 80:D267

Enemy pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the ordinary scan.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The unrestricted path uses all nonzero statuses.
```

### 82:825D

Apply vertical speed only.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Positive speed moves upward. The sign bit selects the high-byte correction.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00
82:8271   8   8   STA $09
82:8273   8   8   PLP
```

### 82:8275

Negative vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Use $FF for the signed extension.
82:8279   8   8   STA $09
82:827B   8   8   PLP
```

### 82:80B4

Check the common position window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require unsigned X minus camera plus 32 below 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require unsigned Y minus camera plus 16 below 256. Outside the window clear +$0E.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E
82:80D8   8   8   RTL
```

### 82:80D9

Inside the position window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish $81 before the separate output dispatch.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)
```

### 80:D24D

Select the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary eight-slot scan.
80:D252   8   8   JSR $D4C0
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Projectiles precede the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; A projectile created later by $61 misses this pass.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Both alternatives rejoin before the enemy selector.
80:D25F   8   8   JSR $D316
80:D262   8   8   BRA $80:D267
```

### 80:D264

Complete the intervening pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; The next selector reads $1F15.
```

### 80:D274

After the enemy pass, update the camera and background.

```asm
; Source    M   X   Instruction       Interpretation
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282
80:D27E   8   8   JSL $819D5D
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; Nonzero $1F19 can skip these services.
80:D28A   8   8   JSR $DDF1
80:D28D   8   8   JSR $D55D         ; Consume a pending enemy anchor before dispatching background movement.
80:D290   8   8   JSR $DEF1
```

### 80:D55D

Consume the active D-Rex anchor.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31          ; Clear carry before the first addition and widen the registers.
80:D55F  16  16   LDX $1F2E
80:D562  16  16   BEQ $80:D582
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Write slot +$12 plus camera X minus actor X.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Write slot +$14 plus camera Y minus actor Y.
80:D57F  16  16   STZ $1F2E         ; Clear the consumed pointer.
80:D582  16  16   SEP #$30
80:D584   8   8   RTS
```

### 80:DEF1

Dispatch the background mode.

```asm
; Source    M   X   Instruction       Interpretation
80:DEF1   8   8   PHP
80:DEF2   8   8   PHD
80:DEF3   8   8   REP #$20
80:DEF5  16   8   LDA #$1E88
80:DEF8  16   8   TCD               ; D is $1E88 here. The caller supplies byte X.
80:DEF9  16   8   LDX $12
80:DEFB  16   8   BNE $80:DF05
80:DEFD  16   8   LDA $05
80:DEFF  16   8   STA $22
80:DF01  16   8   LDA $08
80:DF03  16   8   STA $24
80:DF05  16   8   LDX $01
80:DF07  16   8   JSR ($DF1E,X)     ; The setup services select mode six through $1E89.
80:DF0A  16   8   LDX $00
80:DF0C  16   8   BEQ $80:DF11
80:DF0E  16   8   JSR $B5F4
80:DF11  16   8   LDA $05
80:DF13  16   8   STA $00B8         ; Publish the resulting two integer words.
80:DF16  16   8   LDA $08
80:DF18  16   8   STA $00BA
80:DF1B  16   8   PLD
80:DF1C  16   8   PLP
```

### 80:DF1D

Background return.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1D   8   8   RTS               ; The previous PLD and PLP restore the original direct page and widths.
```

### 80:DFF0

Mode six local dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF0  16   8   LDX $02
80:DFF2  16   8   JMP ($DFF5,X)     ; Use the local substate after the setup service reset it.
```

### 80:DFF9

Initialize a background rise.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF9  16   8   LDA $08
80:DFFB  16   8   STA $1C           ; Save the requested Y and move 256 units below it.
80:DFFD  16   8   CLC
80:DFFE  16   8   ADC #$0100
80:E001  16   8   STA $08
80:E003  16   8   LDX #$02
80:E005  16   8   STX $02           ; Next time select the movement step.
80:E007  16   8   RTS
```

### 80:E008

Satisfy the controller wait.

```asm
; Source    M   X   Instruction       Interpretation
80:E008  16   8   LDA $08
80:E00A  16   8   SEC
80:E00B  16   8   SBC #$0010        ; Subtract sixteen on each movement step. With no other writer, sixteen decrements recover the saved Y.
80:E00E  16   8   STA $08
80:E010  16   8   CMP $1C
80:E012  16   8   BNE $80:E01D
80:E014  16   8   LDX $03
80:E016  16   8   STX $01           ; Restore the saved mode.
80:E018  16   8   STZ $02
80:E01A  16   8   STZ $1F27         ; Clear a word beginning at $1F27, including the wait byte read by both setup steps.
80:E01D  16   8   RTS
```

## Sources

- `docs/bosses/X1.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`
- `EnemyExtractor/Data/catalog.json`
- `XSharp/Engine/Entities/Enemies/Bosses/DRex/DRex.cs`
- `docs/levels/entity-proximity-activation.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x1_fortress_victory.py`
- `docs/parity/native-code/x1/x1-actor-61.md`
- `docs/parity/native-code/x1/x1-actor-5d.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`

## Open questions

- The controlled admission tests the full pool with inert occupied headers. There is no retry after the sole allocation. A zero pointer reads scratch byte $0002. A stale pointer also follows its raw +$02 value. Neither control establishes the contents during actual play or an observed erroneous defeat.
- The catalog supplies the D-Rex name for $62. BaseEngine.AddDRex creates a DRex, registers its defeat event and assigns Boss. The reviewed DRex.cs is an empty FortressBoss subclass. Those paths do not establish either native controller, the paired allocation or its synchronization in XSharp.
- The normal controller uses a byte accumulator and index at dispatch. Program-bank words and long operands are checked separately. The data tables at $86D5B3 and $86D613 assume the usual data bank $86. Counts of selector values describe table entries, without assuming a distribution of random states.
- The fixed-point attack begins by clearing $1F40. The reviewed code clears $1F41 later, at the start of the final rise. The owner checks for a nonzero level, with no edge test. Establish the prior byte and update order before assuming the same wait on repeated attacks.
- The launch controls demonstrate one damage from a centered pellet, a 48-pixel miss, and an early hit while the HUD still refers to the parent. The row bounds use the next distinct relative offset. Other weapons and visual timing remain unverified.
- Visits run from $80:D267, D=0 before the walkers, M8/X8 and DBR $86. The stage 11 fixture seeds the four matching camera limits, uses player +$64=4 to isolate terrain and starts at clock zero. It runs the background updates in order and observes only selector bytes at the CPU command worker. Interrupts, live camera entry, queued work and screen time remain outside the count.
