# X2 — Raider Killer projectiles, their four variants and the scanner counter

US X2 has eight $1318 projectile records. The local $FA37 selector $15 resolves to $03:DF41. Its four branches cover a delayed horizontal shot, a stationary emitter, three possible moving children and a separate accelerating projectile linked to the shooter. The shooter is the stage 05 record 97 identified as Raider Killer by XSharp. The Targeting Scanner at record 78 can both reset and advance $1F59. Raider Killer uses that exact byte for attack selection, including the special linked shot at value three. No projectile is itself a type 3 placement. The checkpoint-one CPU test follows a count of two through the introduction into the first shots. A second checkpoint-one run follows a count of three through a charge-dependent override, linked special, emitter and three split shots.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at $1318 + $40*n | +$00 | 1 | Activity. Allocation tests this and the outer state as a word. | `80:D162`, `00:DB21`, `03:A525`, `03:A420` |
| Projectile at $1318 + $40*n | +$01 | 1 | Outer offset zero, two or four. | `03:DF4E`, `03:DFCE`, `03:E019`, `03:E0A8`, `03:E198` |
| Projectile at $1318 + $40*n | +$02 | 1 | Horizontal flight gate or linked startup offset. | `03:DF95`, `03:DFA9`, `03:E0B3`, `03:E12F` |
| Projectile at $1318 + $40*n | +$04 | 3 | X fraction then integer word. | `03:A42D`, `03:A55A`, `03:E20C`, `03:E213` |
| Projectile at $1318 + $40*n | +$07 | 3 | Y fraction then integer word. | `03:A430`, `03:A563`, `00:D9CC`, `00:D9DF` |
| Projectile at $1318 + $40*n | +$0A | 1 | Projectile directory selector $15. | `80:D1BA`, `03:A52A`, `03:A425` |
| Projectile at $1318 + $40*n | +$0B | 1 | Byte offset into $03:DF46. | `03:DF41`, `03:A53D`, `03:A42A` |
| Projectile at $1318 + $40*n | +$0E | 1 | Queue marker in bit seven. Linked contact forces value one. | `80:D1B8`, `03:E13F`, `03:E162`, `08:D7A8` |
| Projectile at $1318 + $40*n | +$0F | 1 | Script flags tested after animation advance. | `03:DF9D`, `03:DFFE` |
| Projectile at $1318 + $40*n | +$11 | 1 | Direction in bit six. Linked setup also tests the entire byte. | `03:A548`, `03:A437`, `03:DF73`, `03:E0F8`, `03:E17F` |
| Projectile at $1318 + $40*n | +$16 | 1 | Sheet inherited in the common creator. | `03:A532`, `03:A534` |
| Projectile at $1318 + $40*n | +$18 | 1 | Another inherited presentation value. | `03:A52D`, `03:A52F` |
| Projectile at $1318 + $40*n | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. | `03:DF7F`, `03:E070`, `03:E101`, `03:E1FA`, `03:E1FF` |
| Projectile at $1318 + $40*n | +$1C | 2 | Signed vertical speed subtracted from Y. | `03:E04F`, `03:E076`, `00:D9CA` |
| Projectile at $1318 + $40*n | +$1F | 1 | Signed acceleration of linked shot. | `03:E105`, `03:E1F2` |
| Projectile at $1318 + $40*n | +$20 | 2 | Rectangle address in bank $06. | `03:DF86`, `03:E054`, `03:E07B`, `03:E0F1` |
| Projectile at $1318 + $40*n | +$22 | 4 | Previous integer X and Y in standard scan. | `80:D1AE`, `80:D1B2` |
| Projectile at $1318 + $40*n | +$26 | 1 | Variant-dependent contact byte. | `03:DF65`, `03:DFE5`, `03:E02A`, `03:E0DF` |
| Projectile at $1318 + $40*n | +$27 | 1 | Contact eligibility and remaining value. The opposing shot scan masks bit seven. | `03:E0E3`, `08:D79C`, `08:D7A0` |
| Projectile at $1318 + $40*n | +$28 | 1 | Temporary row three for linked contact, otherwise cleared. | `03:E147`, `03:E19C` |
| Projectile at $1318 + $40*n | +$30 | 1 | Nonzero bypasses opposing shot scan. | `03:E0E5`, `08:D7A4` |
| Projectile at $1318 + $40*n | +$37 | 1 | Ordinal from the emitter row, doubled by the child. | `03:A543`, `03:E032`, `03:E03D` |
| Projectile at $1318 + $40*n | +$38 | 2 | Parent slot address on variant six. | `03:A455`, `03:E1AF` |
| Projectile at $1318 + $40*n | +$3A | 1 | Second wait, 30 updates. | `03:E12B`, `03:E133` |
| Projectile at $1318 + $40*n | +$3B | 1 | Four-update hold after a positive result. | `03:E0DB`, `03:E14D`, `03:E17D` |
| Raider Killer slot | +$38 | 1 | Busy byte for the linked projectile. Its width differs from the child link. | `03:A3D1`, `03:A41E`, `03:E1B1` |
| Raider Killer slot | +$02 | 1 | Action offset from the policy or a mid-action switch. | `03:A0F6`, `03:A15A`, `03:A241` |
| Raider Killer slot | +$36 | 1 | Height selector for horizontal rows. | `03:A1C5`, `03:A1D2`, `03:A20B` |
| Low RAM | $1F59 | 1 | Shared scanner counter and Raider Killer policy input. | `03:C223`, `03:C523`, `03:C52B`, `03:A152`, `03:A1C9`, `03:A22F` |
| Low RAM | $1F26 | 1 | Projectile scheduling mode. | `80:CECA`, `80:D169`, `80:D197` |
| Low RAM | $00BD | 4 | Two transformed coordinate words. Linked retirement tests the first. | `03:E1D9`, `03:E1EA`, `03:E183` |
| Low RAM | $00C1 | 2 | Shared control bit and companion byte for variant six. | `03:E0C0`, `03:E0C5`, `03:E1A7`, `03:E1AA` |
| Low RAM | $00CB | 3 | Shared triplet. The linked wait uses the first value and mirrors it. | `03:E0D2`, `03:E110`, `03:E11A`, `03:E178` |
| ROM under DB=$06 | $CE78 | 36 | Six rows of variant byte, ordinal byte, signed dx and signed dy. In order (0,0,47,-10), (0,1,47,14), (2,0,21,15), (4,0,0,21), (4,1,12,20), (4,2,-12,20). | `03:A53A`, `03:A540`, `03:A54F`, `03:A55D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA61` | `01 FB` | `80` | `80:FB01` | `80:D1BE` | Double the local selector to pick its two-byte word in bank $80. |
| `03:DF46` | `4E DF` | `03` | `03:DF4E` | `03:DF43` | Horizontal. Offset 0 is a byte index into the program-bank word table. |
| `03:DF48` | `CE DF` | `03` | `03:DFCE` | `03:DF43` | Emitter. Offset 2 is a byte index into the program-bank word table. |
| `03:DF4A` | `19 E0` | `03` | `03:E019` | `03:DF43` | Child. Offset 4 is a byte index into the program-bank word table. |
| `03:DF4C` | `A8 E0` | `03` | `03:E0A8` | `03:DF43` | Linked. Offset 6 is a byte index into the program-bank word table. |
| `03:DF53` | `59 DF` | `03` | `03:DF59` | `03:DF50` | Initialize horizontal. Offset 0 is a byte index into the program-bank word table. |
| `03:DF55` | `95 DF` | `03` | `03:DF95` | `03:DF50` | Update horizontal. Offset 2 is a byte index into the program-bank word table. |
| `03:DF57` | `CA DF` | `03` | `03:DFCA` | `03:DF50` | Release horizontal. Offset 4 is a byte index into the program-bank word table. |
| `03:DFD3` | `D9 DF` | `03` | `03:DFD9` | `03:DFD0` | Initialize emitter. Offset 0 is a byte index into the program-bank word table. |
| `03:DFD5` | `FA DF` | `03` | `03:DFFA` | `03:DFD0` | Update emitter. Offset 2 is a byte index into the program-bank word table. |
| `03:DFD7` | `CA DF` | `03` | `03:DFCA` | `03:DFD0` | Release emitter. Offset 4 is a byte index into the program-bank word table. |
| `03:E01E` | `24 E0` | `03` | `03:E024` | `03:E01B` | Initialize child. Offset 0 is a byte index into the program-bank word table. |
| `03:E020` | `8D E0` | `03` | `03:E08D` | `03:E01B` | Update child. Offset 2 is a byte index into the program-bank word table. |
| `03:E022` | `CA DF` | `03` | `03:DFCA` | `03:E01B` | Release child. Offset 4 is a byte index into the program-bank word table. |
| `03:E0AD` | `B3 E0` | `03` | `03:E0B3` | `03:E0AA` | Initialize linked. Offset 0 is a byte index into the program-bank word table. |
| `03:E0AF` | `45 E1` | `03` | `03:E145` | `03:E0AA` | Update linked. Offset 2 is a byte index into the program-bank word table. |
| `03:E0B1` | `A5 E1` | `03` | `03:E1A5` | `03:E0AA` | Release linked. Offset 4 is a byte index into the program-bank word table. |
| `03:E042` | `48 E0` | `03` | `03:E048` | `03:E03F` | Straight down. Offset 0 is a byte index into the program-bank word table. |
| `03:E044` | `58 E0` | `03` | `03:E058` | `03:E03F` | First diagonal. Offset 2 is a byte index into the program-bank word table. |
| `03:E046` | `62 E0` | `03` | `03:E062` | `03:E03F` | Opposite diagonal. Offset 4 is a byte index into the program-bank word table. |
| `03:DF84` | `6E E0` | `06` | `06:E06E` | `03:DF83` | Horizontal, signed center (-9,0) and extents (10,10) before mirroring. |
| `03:E052` | `73 E0` | `06` | `06:E073` | `03:E051` | Vertical, center (0,0) and extents (3,6). |
| `03:E079` | `78 E0` | `06` | `06:E078` | `03:E078` | Diagonal, center (-1,0) and extents (4,4). |
| `03:E0EF` | `7D E0` | `06` | `06:E07D` | `03:E0EE` | Linked, center (0,0) and extents (16,22). |
| `03:E0B8` | `BE E0` | `03` | `03:E0BE` | `03:E0B5` | Set up. Offset 0 is a byte index into the program-bank word table. |
| `03:E0BA` | `10 E1` | `03` | `03:E110` | `03:E0B5` | Decrement shared value. Offset 2 is a byte index into the program-bank word table. |
| `03:E0BC` | `33 E1` | `03` | `03:E133` | `03:E0B5` | Decrement private timer. Offset 4 is a byte index into the program-bank word table. |
| `80:FBF4` | `59 FD` | `80` | `80:FD59` | `80:D225` | Raider Killer type 3 directory word. |
| `80:FC08` | `8B FD` | `80` | `80:FD8B` | `80:D225` | Targeting Scanner type 3 directory word. |
| `03:9E8B` | `F2 A0` | `03` | `03:A0F2` | `03:9E86` | Active offset two. |
| `03:A13F` | `49 A1` | `03` | `03:A149` | `03:A0F8` | Choose next action. Offset 0 is a byte index into the program-bank word table. |
| `03:A141` | `A6 A1` | `03` | `03:A1A6` | `03:A0F8` | Horizontal fire. Offset 2 is a byte index into the program-bank word table. |
| `03:A143` | `46 A2` | `03` | `03:A246` | `03:A0F8` | Other action. Offset 4 is a byte index into the program-bank word table. |
| `03:A145` | `2D A3` | `03` | `03:A32D` | `03:A0F8` | Emitter fire. Offset 6 is a byte index into the program-bank word table. |
| `03:A147` | `C8 A3` | `03` | `03:A3C8` | `03:A0F8` | Linked attack. Offset 8 is a byte index into the program-bank word table. |
| `03:A15F` | `67 A1` | `03` | `03:A167` | `03:A157` | Counter zero. Offset 0 is a byte index into the program-bank word table. |
| `03:A161` | `67 A1` | `03` | `03:A167` | `03:A157` | Counter one. Offset 2 is a byte index into the program-bank word table. |
| `03:A163` | `76 A1` | `03` | `03:A176` | `03:A157` | Counter two. Offset 4 is a byte index into the program-bank word table. |
| `03:A165` | `8B A1` | `03` | `03:A18B` | `03:A157` | Counter three. Offset 6 is a byte index into the program-bank word table. |
| `03:A1AD` | `BF A1` | `03` | `03:A1BF` | `03:A1A8` | Select shot height. Offset 2 is a byte index into the program-bank word table. |
| `03:A1AF` | `EE A1` | `03` | `03:A1EE` | `03:A1A8` | Check fire event. Offset 4 is a byte index into the program-bank word table. |
| `03:A1B1` | `19 A2` | `03` | `03:A219` | `03:A1A8` | Inter-shot check. Offset 6 is a byte index into the program-bank word table. |
| `03:A338` | `62 A3` | `03` | `03:A362` | `03:A32F` | Offset six checks for emitter fire. |
| `03:A3CD` | `D1 A3` | `03` | `03:A3D1` | `03:A3CA` | Check busy byte and X. Offset 0 is a byte index into the program-bank word table. |
| `03:A3CF` | `01 A4` | `03` | `03:A401` | `03:A3CA` | Check linked fire event. Offset 2 is a byte index into the program-bank word table. |
| `03:C1DD` | `E3 C1` | `03` | `03:C1E3` | `03:C1DA` | Setup. Offset 0 is a byte index into the program-bank word table. |
| `03:C1DF` | `41 C2` | `03` | `03:C241` | `03:C1DA` | Active. Offset 2 is a byte index into the program-bank word table. |
| `03:C248` | `10 C3` | `03` | `03:C310` | `03:C243` | Player test. Offset 2 is a byte index into the program-bank word table. |
| `03:C24C` | `6C C4` | `03` | `03:C46C` | `03:C243` | Contact sequence. Offset 6 is a byte index into the program-bank word table. |
| `03:C479` | `F5 C4` | `03` | `03:C4F5` | `03:C46E` | Set private timer. Offset 4 is a byte index into the program-bank word table. |
| `03:C47B` | `18 C5` | `03` | `03:C518` | `03:C46E` | Increment the shared counter. Offset 6 is a byte index into the program-bank word table. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Nonzero selects the restricted pass. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Scan all active slots. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Snapshot coordinates before dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative status dispatches without refreshing old coordinates. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Camera and queue test alone. |
| `80:FB02` | `41 DF 03` | encoded | `03:DF41` | `80:FB01` | Long call to the assigned handler with the allocated record as direct page. |
| `03:DF70` | `90 C6 08` | encoded | `08:C690` | `03:DF6F` | Resolve selector $0B. |
| `03:DF9A` | `73 C6 08` | encoded | `08:C673` | `03:DF99` | Advance animation first. |
| `03:DFA4` | `90 C6 08` | encoded | `08:C690` | `03:DFA3` | Select $0C on the transition. |
| `03:DFAC` | `59 D8 00` | encoded | `00:D859` | `03:DFAB` | Run camera submission without moving. |
| `03:DFB0` | `13 D8 00` | encoded | `00:D813` | `03:DFAF` | Check bounds before movement. |
| `03:DFB6` | `73 C6 08` | encoded | `08:C673` | `03:DFB5` | Advance the script. |
| `03:DFBA` | `E3 D9 00` | encoded | `00:D9E3` | `03:DFB9` | Add signed X velocity. |
| `03:DFBE` | `52 D7 08` | encoded | `08:D752` | `03:DFBD` | Player or alternate target contact test. |
| `03:DFC2` | `59 D8 00` | encoded | `00:D859` | `03:DFC1` | Camera gate after movement. |
| `03:DFCB` | `67 DB 00` | encoded | `00:DB67` | `03:DFCA` | Clear the projectile slot. |
| `03:DFF0` | `90 C6 08` | encoded | `08:C690` | `03:DFEF` | Resolve selector $0D. |
| `03:DFFB` | `73 C6 08` | encoded | `08:C673` | `03:DFFA` | Advance animation. |
| `03:E005` | `19 A5` | `03` | `03:A519` | `03:E004` | Row $12 creates child zero. |
| `03:E00A` | `19 A5` | `03` | `03:A519` | `03:E009` | Row $18 creates child one. |
| `03:E00F` | `19 A5` | `03` | `03:A519` | `03:E00E` | Row $1E creates child two. No earlier result is tested. |
| `03:E016` | `59 D8 00` | encoded | `00:D859` | `03:E015` | Still attempt presentation. |
| `03:E038` | `90 C6 08` | encoded | `08:C690` | `03:E037` | Resolve the selector. |
| `03:E08A` | `59 D8 00` | encoded | `00:D859` | `03:E089` | Request camera submission immediately. |
| `03:E08E` | `13 D8 00` | encoded | `00:D813` | `03:E08D` | Check position before the step. |
| `03:E094` | `73 C6 08` | encoded | `08:C673` | `03:E093` | Advance script. |
| `03:E098` | `AF D9 00` | encoded | `00:D9AF` | `03:E097` | Add VX and subtract VY. |
| `03:E09C` | `52 D7 08` | encoded | `08:D752` | `03:E09B` | Perform target contact test. |
| `03:E0A0` | `59 D8 00` | encoded | `00:D859` | `03:E09F` | Request submission. |
| `03:E0EA` | `BA E1` | `03` | `03:E1BA` | `03:E0E9` | Compute shared position words. |
| `03:E142` | `9A D7 08` | encoded | `08:D79A` | `03:E141` | Tail into the player projectile scan even at transition. |
| `03:E15B` | `F0 E1` | `03` | `03:E1F0` | `03:E15A` | Change VX and integrate. |
| `03:E15E` | `BA E1` | `03` | `03:E1BA` | `03:E15D` | Refresh shared position. |
| `03:E165` | `52 D7 08` | encoded | `08:D752` | `03:E164` | Contact with player or alternate target. |
| `03:E169` | `9A D7 08` | encoded | `08:D79A` | `03:E168` | Scan the $10D8 pool. This return supplies the flags. |
| `03:E1A0` | `F0 E0 08` | encoded | `08:E0F0` | `03:E19F` | Request a separate effect. |
| `03:E1B7` | `67 DB 00` | encoded | `00:DB67` | `03:E1B6` | Then release the projectile. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Rectangle overlap. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Enter the contact resolver on first overlap. |
| `80:FD5A` | `84 9E 03` | encoded | `03:9E84` | `80:FD59` | Enter the Raider Killer outer handler. |
| `80:FD8C` | `D8 C1 03` | encoded | `03:C1D8` | `80:FD8B` | Enter the Targeting Scanner outer handler. |
| `03:A0DD` | `02 DD 08` | encoded | `08:DD02` | `03:A0DC` | Shared setup service. |
| `03:A0EF` | `59 D8 00` | encoded | `00:D859` | `03:A0EE` | Attempt camera submission. |
| `03:A0FC` | `52 D7 08` | encoded | `08:D752` | `03:A0FB` | Player contact. |
| `03:A100` | `9A D7 08` | encoded | `08:D79A` | `03:A0FF` | Incoming shot check. Result processing follows. |
| `03:A168` | `42 CB 08` | encoded | `08:CB42` | `03:A167` | Request random byte. |
| `03:A177` | `42 CB 08` | encoded | `08:CB42` | `03:A176` | Request random byte. |
| `03:A18C` | `42 CB 08` | encoded | `08:CB42` | `03:A18B` | Request random byte. |
| `03:A1C0` | `A8 81 04` | encoded | `04:81A8` | `03:A1BF` | Call actor orientation helper. |
| `03:A1CF` | `42 CB 08` | encoded | `08:CB42` | `03:A1CE` | Other counter values sample the low nibble. |
| `03:A1E2` | `90 C6 08` | encoded | `08:C690` | `03:A1E1` | Resolve animation. |
| `03:A1EF` | `73 C6 08` | encoded | `08:C673` | `03:A1EE` | Advance script. |
| `03:A1FB` | `1E 85 00` | encoded | `00:851E` | `03:A1FA` | Issue control cue. |
| `03:A207` | `EA A5` | `03` | `03:A5EA` | `03:A206` | Effect request. |
| `03:A212` | `19 A5` | `03` | `03:A519` | `03:A211` | Tail call with zero or six. |
| `03:A21A` | `A8 81 04` | encoded | `04:81A8` | `03:A219` | Run the orientation helper. |
| `03:A363` | `73 C6 08` | encoded | `08:C673` | `03:A362` | Advance script. |
| `03:A36F` | `1E 85 00` | encoded | `00:851E` | `03:A36E` | Issue control cue. |
| `03:A375` | `EA A5` | `03` | `03:A5EA` | `03:A374` | First separate effect. |
| `03:A37A` | `EA A5` | `03` | `03:A5EA` | `03:A379` | Second separate effect. |
| `03:A37F` | `19 A5` | `03` | `03:A519` | `03:A37E` | Tail call with row byte offset $0C. |
| `03:A520` | `1C DB 00` | encoded | `00:DB1C` | `03:A51F` | Allocate one projectile. Returns M8 and X16. |
| `03:A3F2` | `90 C6 08` | encoded | `08:C690` | `03:A3F1` | Select script nine. |
| `03:A402` | `73 C6 08` | encoded | `08:C673` | `03:A401` | Tick animation. |
| `03:A413` | `1E 85 00` | encoded | `00:851E` | `03:A412` | Issue control cue before trying the pool. |
| `03:A417` | `1C DB 00` | encoded | `00:DB1C` | `03:A416` | Request an eight-slot pool record. Returns X16. |
| `03:C1FB` | `22 DA 00` | encoded | `00:DA22` | `03:C1FA` | Initialize the actor. |
| `03:C22D` | `90 C6 08` | encoded | `08:C690` | `03:C22C` | Select animation ten. |
| `03:C327` | `65 D8 08` | encoded | `08:D865` | `03:C326` | Test against player slot $09D8. |
| `03:C335` | `59 D8 00` | encoded | `00:D859` | `03:C334` | Attempt submission. |
| `03:C472` | `59 D8 00` | encoded | `00:D859` | `03:C471` | Attempt submission after the substate returns. |
| `03:C510` | `90 C6 08` | encoded | `08:C690` | `03:C50F` | Select +$33 plus seven. |
| `03:C519` | `73 C6 08` | encoded | `08:C673` | `03:C518` | Advance script. |
| `03:C51D` | `FA C5` | `03` | `03:C5FA` | `03:C51C` | Process the event flags. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Reset selects the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Assume DB=$06 survives on the gameplay path. Indexed jumps use the program bank.
```

### 80:CECA

Projectile scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero selects the full pass.
80:CECF   8   8   JSR $D17C         ; Nonzero selects the restricted pass.
80:CED2   8   8   BRA $80:CED7      ; Rejoin the scheduler.
```

### 80:CED4

Full pass call.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Scan all active slots.
```

### 80:D15A

Eight projectile slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; First at $1318.
80:D15F  16   8   TCD               ; D now addresses the slot.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip zero status.
80:D166   8   8   JSR $D1AA         ; Snapshot coordinates before dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A mode change switches the next iteration.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; 64-byte stride.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Stop before $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty.
80:D188   8   8   BPL $80:D18F      ; Positive records take only the queue test.
80:D18A   8   8   JSR $D1B4         ; Negative status dispatches without refreshing old coordinates.
80:D18D   8   8   BRA $80:D197      ; Check scan mode.
```

### 80:D18F

Restricted queue test and loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip if bit seven is clear.
80:D193   8   8   JSL $00D859       ; Camera and queue test alone.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Resume normal iteration if mode cleared.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Continue restricted scan.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save old integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save old integer Y.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Remove the queue marker.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A             ; Double the local byte ID.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through a bank $80 word. The bridge returns to the scan.
```

### 80:FB01

Directory bridge for selector $15.

```asm
; Source    M   X   Instruction       Interpretation
80:FB01   8   8   JSL $03DF41       ; Long call to the assigned handler with the allocated record as direct page.
80:FB05   8   8   RTS               ; Return to the scanning loop.
```

### 00:DB1C

Request one projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; First of eight.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Status and outer offset must both be zero.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Compare to the exclusive end.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns nonzero with X still wide.
00:DB35   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M. The caller receives the address in 16-bit X.
00:DB01   8  16   RTL
```

### 00:DB67

Release clears four words only.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and state.
00:DB6B  16   8   STZ $02           ; Clear the substate pair.
00:DB6D  16   8   STZ $0E           ; Reset flags.
00:DB6F  16   8   STZ $2C           ; Clear +$2C..2D. Residual coordinates and links are untouched.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Pre-move camera bounds use wrapped word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set if unsigned (X - cameraX + 64) is at least 384.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Otherwise return carry for unsigned (Y - cameraY + 64) at least 352.
00:D831  16   8   SEP #$20          ; Set M without altering carry.
00:D833   8   8   RTL
```

### 03:DF41

Four projectile variants use even parameter offsets.

```asm
; Source    M   X   Instruction       Interpretation
03:DF41   8   8   LDX $0B           ; Read +$0B without scaling or validation.
03:DF43   8   8   JMP ($DF46,X)     ; Select variant by bank $03 word.
```

### 03:DF4E

Outer dispatch for the horizontal variant.

```asm
; Source    M   X   Instruction       Interpretation
03:DF4E   8   8   LDX $01
03:DF50   8   8   JMP ($DF53,X)     ; Use the unscaled +$01 offset.
```

### 03:DFCE

Outer dispatch for the emitter variant.

```asm
; Source    M   X   Instruction       Interpretation
03:DFCE   8   8   LDX $01
03:DFD0   8   8   JMP ($DFD3,X)     ; Use the unscaled +$01 offset.
```

### 03:E019

Outer dispatch for the child variant.

```asm
; Source    M   X   Instruction       Interpretation
03:E019   8   8   LDX $01
03:E01B   8   8   JMP ($E01E,X)     ; Use the unscaled +$01 offset.
```

### 03:E0A8

Outer dispatch for the linked variant.

```asm
; Source    M   X   Instruction       Interpretation
03:E0A8   8   8   LDX $01
03:E0AA   8   8   JMP ($E0AD,X)     ; Use the unscaled +$01 offset.
```

### 03:DF59

Horizontal shot starts stationary in selector $0B.

```asm
; Source    M   X   Instruction       Interpretation
03:DF59   8   8   LDA $11
03:DF5B   8   8   INC A
03:DF5C   8   8   INC A
03:DF5D   8   8   STA $11           ; Add two to the entire flags byte.
03:DF5F   8   8   LDA #$02
03:DF61   8   8   STA $12           ; Set +$12 to two.
03:DF63   8   8   LDA #$02
03:DF65   8   8   STA $26
03:DF67   8   8   STA $27           ; Both collision bytes start at two.
03:DF69   8   8   STZ $30
03:DF6B   8   8   STZ $28           ; Clear row and preceding +$30 gate.
03:DF6D   8   8   LDA #$0B
03:DF6F   8   8   JSL $08C690       ; Resolve selector $0B.
03:DF73   8   8   BIT $11           ; V takes facing bit six.
03:DF75   8   8   REP #$20
03:DF77  16   8   LDA #$03C0
03:DF7A  16   8   BVS $03:DF7F      ; Set retains +$03C0, clear loads -$03C0.
03:DF7C  16   8   LDA #$FC40
03:DF7F  16   8   STA $1A           ; Velocity is 3.75 pixels per moving update in magnitude.
03:DF81  16   8   STZ $1C           ; No vertical speed.
03:DF83  16   8   LDA #$E06E
03:DF86  16   8   STA $20           ; Install rectangle pointer.
03:DF88  16   8   SEP #$20
03:DF8A   8   8   STZ $1F
03:DF8C   8   8   STZ $1E           ; Clear both adjustment bytes.
03:DF8E   8   8   LDA #$02
03:DF90   8   8   STA $01           ; Enter update.
03:DF92   8   8   STZ $02           ; Wait before flight.
03:DF94   8   8   RTL
```

### 03:DF95

Wait for the advanced record's sign bit.

```asm
; Source    M   X   Instruction       Interpretation
03:DF95   8   8   LDA $02
03:DF97   8   8   BNE $03:DFAF      ; Any nonzero substate takes the flight branch.
03:DF99   8   8   JSL $08C673       ; Advance animation first.
03:DF9D   8   8   LDA $0F
03:DF9F   8   8   BPL $03:DFAB      ; Bit seven clear keeps waiting.
03:DFA1   8   8   LDA #$0C
03:DFA3   8   8   JSL $08C690       ; Select $0C on the transition.
03:DFA7   8   8   LDA #$02
03:DFA9   8   8   STA $02           ; Arm flight for the next update.
03:DFAB   8   8   JML $00D859       ; Run camera submission without moving.
```

### 03:DFAF

Horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
03:DFAF   8   8   JSL $00D813       ; Check bounds before movement.
03:DFB3   8   8   BCS $03:DFC5      ; Outside schedules retirement.
03:DFB5   8   8   JSL $08C673       ; Advance the script.
03:DFB9   8   8   JSL $00D9E3       ; Add signed X velocity.
03:DFBD   8   8   JSL $08D752       ; Player or alternate target contact test.
03:DFC1   8   8   JML $00D859       ; Camera gate after movement.
```

### 03:DFC5

Horizontal retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:DFC5   8   8   LDA #$04
03:DFC7   8   8   STA $01           ; Select release on the next dispatch.
03:DFC9   8   8   RTL
```

### 03:DFCA

Common release for variants zero, two and four.

```asm
; Source    M   X   Instruction       Interpretation
03:DFCA   8   8   JML $00DB67       ; Clear the projectile slot.
```

### 03:DFD9

Stationary emitter.

```asm
; Source    M   X   Instruction       Interpretation
03:DFD9   8   8   LDA $11
03:DFDB   8   8   INC A
03:DFDC   8   8   INC A
03:DFDD   8   8   STA $11           ; Add two to flags.
03:DFDF   8   8   LDA #$02
03:DFE1   8   8   STA $12
03:DFE3   8   8   LDA #$FF
03:DFE5   8   8   STA $26
03:DFE7   8   8   STA $27           ; Set +$26 and +$27 to $FF.
03:DFE9   8   8   STZ $30
03:DFEB   8   8   STZ $28           ; Clear row and +$30.
03:DFED   8   8   LDA #$0D
03:DFEF   8   8   JSL $08C690       ; Resolve selector $0D.
03:DFF3   8   8   LDA #$02
03:DFF5   8   8   STA $01           ; Enter update.
03:DFF7   8   8   STZ $02           ; Reset substate.
03:DFF9   8   8   RTL
```

### 03:DFFA

Emitter requests three slots before retiring.

```asm
; Source    M   X   Instruction       Interpretation
03:DFFA   8   8   JSL $08C673       ; Advance animation.
03:DFFE   8   8   LDA $0F
03:E000   8   8   BPL $03:E015      ; Only a negative flags byte triggers requests.
03:E002   8   8   LDA #$12
03:E004   8   8   JSR $A519         ; Row $12 creates child zero.
03:E007   8   8   LDA #$18
03:E009   8   8   JSR $A519         ; Row $18 creates child one.
03:E00C   8   8   LDA #$1E
03:E00E   8   8   JSR $A519         ; Row $1E creates child two. No earlier result is tested.
03:E011   8   8   LDA #$04
03:E013   8   8   STA $01           ; Defer release regardless of allocation success.
03:E015   8   8   JML $00D859       ; Still attempt presentation.
```

### 03:E024

Choose one of three child paths.

```asm
; Source    M   X   Instruction       Interpretation
03:E024   8   8   LDA #$02
03:E026   8   8   STA $12
03:E028   8   8   LDA #$03
03:E02A   8   8   STA $26
03:E02C   8   8   STA $27           ; Initialize both collision bytes to three.
03:E02E   8   8   STZ $30
03:E030   8   8   STZ $28           ; Clear the row after +$30.
03:E032   8   8   LDA $37
03:E034   8   8   CLC
03:E035   8   8   ADC #$0E          ; Animation selector is $0E plus the ordinal.
03:E037   8   8   JSL $08C690       ; Resolve the selector.
03:E03B   8   8   LDA $37
03:E03D   8   8   ASL A             ; Only the ordinal gets doubled.
03:E03E   8   8   TAX
03:E03F   8   8   JMP ($E042,X)     ; Jump to one of three initial velocity paths.
```

### 03:E048

Vertical child.

```asm
; Source    M   X   Instruction       Interpretation
03:E048   8   8   REP #$20
03:E04A  16   8   STZ $1A           ; No X step.
03:E04C  16   8   LDA #$FC00
03:E04F  16   8   STA $1C           ; Y motion subtracts $FC00, adding four pixels.
03:E051  16   8   LDA #$E073
03:E054  16   8   STA $20           ; Assign the narrow rectangle.
03:E056  16   8   BRA $03:E07D      ; Rejoin in word mode.
```

### 03:E058

First diagonal.

```asm
; Source    M   X   Instruction       Interpretation
03:E058   8   8   LDX #$50
03:E05A   8   8   BIT $11
03:E05C   8   8   BVC $03:E06A      ; Clear bit six selects $50.
03:E05E   8   8   LDX #$30
03:E060   8   8   BRA $03:E06A      ; Set bit six selects $30.
```

### 03:E062

Second diagonal and shared startup.

```asm
; Source    M   X   Instruction       Interpretation
03:E062   8   8   LDX #$30
03:E064   8   8   BIT $11
03:E066   8   8   BVC $03:E06A      ; Clear bit six selects $30. Set selects $50.
03:E068   8   8   LDX #$50
03:E06A   8   8   REP #$20
03:E06C  16   8   LDA $F324,X       ; Read +361 at $06:F354 or -361 at $06:F374.
03:E06F  16   8   ASL A
03:E070  16   8   STA $1A           ; Doubled signed X step is +722 or -722 subpixels.
03:E072  16   8   LDA $F326,X       ; Both second words are -361.
03:E075  16   8   ASL A
03:E076  16   8   STA $1C           ; Y decreases by -722 subpixels.
03:E078  16   8   LDA #$E078
03:E07B  16   8   STA $20           ; Assign the diagonal rectangle.
03:E07D  16   8   SEP #$20          ; Vertical branch rejoins here.
03:E07F   8   8   STZ $1F
03:E081   8   8   STZ $1E           ; Clear adjustment pair.
03:E083   8   8   LDA #$02
03:E085   8   8   STA $01           ; Enter update.
03:E087   8   8   STZ $02
03:E089   8   8   JML $00D859       ; Request camera submission immediately.
```

### 03:E08D

Child movement.

```asm
; Source    M   X   Instruction       Interpretation
03:E08D   8   8   JSL $00D813       ; Check position before the step.
03:E091   8   8   BCS $03:E0A3      ; Carry schedules release.
03:E093   8   8   JSL $08C673       ; Advance script.
03:E097   8   8   JSL $00D9AF       ; Add VX and subtract VY.
03:E09B   8   8   JSL $08D752       ; Perform target contact test.
03:E09F   8   8   JML $00D859       ; Request submission.
```

### 03:E0A3

Child retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:E0A3   8   8   LDA #$04
03:E0A5   8   8   STA $01           ; Next call uses outer offset four.
03:E0A7   8   8   RTL
```

### 00:D9AF

Child integrator, with 24-bit positions and signed word velocities.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add VX to fraction and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Negative VX extends with $FF.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Store the high X byte after carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract VY.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Negative VY subtracts a high byte of $FF.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Store the high Y byte after borrow.
00:D9E1   8   8   PLP               ; Restore status.
```

### 00:D9E2

Return to the child.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Long return.
```

### 03:E0B3

Linked projectile has three startup substates.

```asm
; Source    M   X   Instruction       Interpretation
03:E0B3   8   8   LDX $02
03:E0B5   8   8   JMP ($E0B8,X)     ; Use +$02 as another byte offset.
```

### 03:E0BE

Prime the link variant.

```asm
; Source    M   X   Instruction       Interpretation
03:E0BE   8   8   LDA #$04
03:E0C0   8   8   TSB $00C1         ; Set global mask four, paired with cleanup.
03:E0C3   8   8   LDA #$13
03:E0C5   8   8   STA $00C2         ; Install control byte $13.
03:E0C8   8   8   STZ $00C9
03:E0CB   8   8   LDA #$84
03:E0CD   8   8   STA $00CA         ; Use $84 with zero at $00C9.
03:E0D0   8   8   LDA #$1F
03:E0D2   8   8   STA $00CB
03:E0D5   8   8   STA $00CC
03:E0D8   8   8   STA $00CD         ; Initialize all three shared values to 31.
03:E0DB   8   8   STZ $3B           ; No hit countdown yet.
03:E0DD   8   8   LDA #$02
03:E0DF   8   8   STA $26           ; Assign two.
03:E0E1   8   8   LDA #$0A
03:E0E3   8   8   STA $27           ; Start with ten for the second contact test.
03:E0E5   8   8   STZ $30
03:E0E7   8   8   STZ $28           ; Clear the row after +$30.
03:E0E9   8   8   JSR $E1BA         ; Compute shared position words.
03:E0EC   8   8   REP #$20
03:E0EE  16   8   LDA #$E07D
03:E0F1  16   8   STA $20           ; Select the linked rectangle.
03:E0F3  16   8   LDA #$0100
03:E0F6  16   8   LDY #$10
03:E0F8  16   8   LDX $11
03:E0FA  16   8   BNE $03:E101      ; Any nonzero +$11 retains +1 pixel and +16 subpixels. The creator masks to $40.
03:E0FC  16   8   LDA #$FF00
03:E0FF  16   8   LDY #$F0
03:E101  16   8   STA $1A           ; Zero flags instead seed -1 pixel.
03:E103  16   8   STZ $1C
03:E105  16   8   STY $1F           ; Signed step change is $10 or $F0.
03:E107  16   8   SEP #$20
03:E109   8   8   STZ $1E
03:E10B   8   8   LDA #$02
03:E10D   8   8   STA $02           ; Next update enters the shared countdown.
03:E10F   8   8   RTL
```

### 03:E110

First countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:E110   8   8   LDA $00CB
03:E113   8   8   DEC A
03:E114   8   8   STA $00CB         ; Write decremented value to $00CB.
03:E117   8   8   STA $00CC
03:E11A   8   8   STA $00CD         ; Mirror to $00CC and $00CD.
03:E11D   8   8   BNE $03:E13D      ; While nonzero, skip transition.
03:E11F   8   8   LDA #$02
03:E121   8   8   STA $00C9         ; At zero switch control pair to two and four.
03:E124   8   8   LDA #$04
03:E126   8   8   STA $00CA
03:E129   8   8   LDA #$1E
03:E12B   8   8   STA $3A           ; Load 30 for the private wait.
03:E12D   8   8   LDA #$04
03:E12F   8   8   STA $02           ; Switch substate.
03:E131   8   8   BRA $03:E13D      ; Still run the common contact test.
```

### 03:E133

Second countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:E133   8   8   DEC $3A
03:E135   8   8   BNE $03:E13D      ; The 30th decrement reaches zero.
03:E137   8   8   LDA #$02
03:E139   8   8   STA $01           ; Switch outer state, first motion is next dispatch.
03:E13B   8   8   STZ $02           ; Clear substate.
03:E13D   8   8   LDA #$01
03:E13F   8   8   STA $0E           ; Both waits force eligibility byte one.
03:E141   8   8   JML $08D79A       ; Tail into the player projectile scan even at transition.
```

### 03:E145

Temporary contact row and counter.

```asm
; Source    M   X   Instruction       Interpretation
03:E145   8   8   LDA #$03
03:E147   8   8   STA $28           ; Use row three for this test.
03:E149   8   8   LDA $3B
03:E14B   8   8   BEQ $03:E151      ; Zero clears all shared values.
03:E14D   8   8   DEC $3B           ; Decrement, retaining values even on one to zero.
03:E14F   8   8   BRA $03:E15A      ; Proceed to movement.
```

### 03:E151

Move before testing contact and directional thresholds.

```asm
; Source    M   X   Instruction       Interpretation
03:E151   8   8   STZ $00CB
03:E154   8   8   STZ $00CC
03:E157   8   8   STZ $00CD         ; Clear the triplet when the hold was already zero.
03:E15A   8   8   JSR $E1F0         ; Change VX and integrate.
03:E15D   8   8   JSR $E1BA         ; Refresh shared position.
03:E160   8   8   LDA #$01
03:E162   8   8   STA $0E           ; Force contact eligibility.
03:E164   8   8   JSL $08D752       ; Contact with player or alternate target.
03:E168   8   8   JSL $08D79A       ; Scan the $10D8 pool. This return supplies the flags.
03:E16C   8   8   BMI $03:E19F      ; Negative requests an effect and retirement.
03:E16E   8   8   BEQ $03:E17F      ; Zero bypasses hit feedback.
03:E170   8   8   LDA #$1F
03:E172   8   8   STA $00CB
03:E175   8   8   STA $00CC
03:E178   8   8   STA $00CD         ; Positive reloads all three bytes to 31.
03:E17B   8   8   LDA #$04
03:E17D   8   8   STA $3B           ; Start four retained updates.
03:E17F   8   8   BIT $11
03:E181   8   8   REP #$20          ; BIT before REP captured +$11 bit six.
03:E183  16   8   LDA $00BD
03:E186  16   8   BVS $03:E18F      ; Set bit takes the low threshold.
03:E188  16   8   CMP #$00F8
03:E18B  16   8   BCC $03:E19A      ; Clear bit retains unsigned $00BD below $00F8.
03:E18D  16   8   BRA $03:E194      ; At or above $00F8 retire.
```

### 03:E18F

Opposite bound and common exit.

```asm
; Source    M   X   Instruction       Interpretation
03:E18F  16   8   CMP #$0030
03:E192  16   8   BCS $03:E19A      ; Set bit retains $00BD at or above $0030.
03:E194  16   8   SEP #$20
03:E196   8   8   LDA #$04          ; Negative return also enters here with M8.
03:E198   8   8   STA $01           ; Outer offset four schedules cleanup.
03:E19A   8   8   SEP #$20
03:E19C   8   8   STZ $28           ; Clear the temporary row in either case.
03:E19E   8   8   RTL
```

### 03:E19F

Negative contact result.

```asm
; Source    M   X   Instruction       Interpretation
03:E19F   8   8   JSL $08E0F0       ; Request a separate effect.
03:E1A3   8   8   BRA $03:E196      ; Join the retirement store.
```

### 03:E1A5

Clear the creator's busy byte.

```asm
; Source    M   X   Instruction       Interpretation
03:E1A5   8   8   LDA #$04
03:E1A7   8   8   TRB $00C1         ; Remove the global mask.
03:E1AA   8   8   STZ $00C2         ; Clear its companion byte.
03:E1AD   8   8   REP #$10
03:E1AF   8  16   LDX $38           ; Read the raw parent address.
03:E1B1   8  16   STZ $0038,X       ; Clear one byte at parent +$38 with no owner check.
03:E1B4   8  16   SEP #$10
03:E1B6   8   8   JML $00DB67       ; Then release the projectile.
```

### 03:E1BA

Shared position derived from the linked slot.

```asm
; Source    M   X   Instruction       Interpretation
03:E1BA   8   8   REP #$20
03:E1BC  16   8   LDA $05
03:E1BE  16   8   SEC
03:E1BF  16   8   SBC $1E6E         ; Subtract the X reference.
03:E1C2  16   8   EOR #$00FF        ; Invert only the low byte, preserving the high byte.
03:E1C5  16   8   INC A
03:E1C6  16   8   STA $0000         ; Save after increment.
03:E1C9  16   8   LDA $08
03:E1CB  16   8   SEC
03:E1CC  16   8   SBC $1E78         ; Subtract the Y reference.
03:E1CF  16   8   STA $0002
03:E1D2  16   8   LDA $0000
03:E1D5  16   8   CLC
03:E1D6  16   8   ADC #$0014
03:E1D9  16   8   STA $00BD         ; Store ((X - $1E6E) XOR $00FF) + $0015 modulo 65536.
03:E1DC  16   8   LDA #$0020
03:E1DF  16   8   LDX $11
03:E1E1  16   8   BEQ $03:E1E6      ; Zero flags choose $0020, otherwise $0120.
03:E1E3  16   8   LDA #$0120
03:E1E6  16   8   SEC
03:E1E7  16   8   SBC $0002
03:E1EA  16   8   STA $00BF         ; Subtract (Y - $1E78) from that constant.
03:E1ED  16   8   SEP #$20
03:E1EF   8   8   RTS
```

### 03:E1F0

Linked shot accelerates before moving.

```asm
; Source    M   X   Instruction       Interpretation
03:E1F0   8   8   LDX #$00
03:E1F2   8   8   LDA $1F
03:E1F4   8   8   BPL $03:E1F7      ; X becomes the sign extension of the adjustment.
03:E1F6   8   8   DEX
03:E1F7   8   8   CLC
03:E1F8   8   8   ADC $1A
03:E1FA   8   8   STA $1A           ; Add to low VX byte.
03:E1FC   8   8   TXA
03:E1FD   8   8   ADC $1B
03:E1FF   8   8   STA $1B           ; Store high VX after extension and carry.
03:E201   8   8   LDX #$00
03:E203   8   8   REP #$21
03:E205  16   8   LDA $1A
03:E207  16   8   BPL $03:E20A      ; Sign-extend updated VX.
03:E209  16   8   DEX
03:E20A  16   8   ADC $04
03:E20C  16   8   STA $04           ; Add to fractional and low integer X.
03:E20E  16   8   SEP #$20
03:E210   8   8   TXA
03:E211   8   8   ADC $06
03:E213   8   8   STA $06           ; Store high X after carry.
03:E215   8   8   RTS
```

### 08:D79A

Second collision check scans the opposing pool.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Strip the high bit of +$27.
08:D7A2   8  16   BEQ $08:D7D0      ; Zero exits.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero +$30 also exits.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require +$0E.
08:D7AC   8  16   LDX #$10D8        ; First candidate.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip busy.
08:D7BB   8  16   JSL $08D865       ; Rectangle overlap.
08:D7BF   8  16   BCC $08:D7C4      ; Miss advances.
08:D7C1   8  16   JMP $DA9B         ; Enter the contact resolver on first overlap.
```

### 08:D7C4

Miss and return.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Next 64-byte slot.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Stop before $1318.
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Report zero.
08:D7D4   8   8   RTL
```

### 80:D21B

Type 3 shooters have a separate directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D21B   8   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the queue flag.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double ID.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Dispatch locally through bank $80.
```

### 80:FD59

Raider Killer bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD59   8   8   JSL $039E84       ; Enter the Raider Killer outer handler.
80:FD5D   8   8   RTS               ; Return to the type 3 loop.
```

### 80:FD8B

Targeting Scanner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD8B   8   8   JSL $03C1D8       ; Enter the Targeting Scanner outer handler.
80:FD8F   8   8   RTS               ; Return to the type 3 loop.
```

### 03:9E84

Raider Killer entry.

```asm
; Source    M   X   Instruction       Interpretation
03:9E84   8   8   LDX $01
03:9E86   8   8   JMP ($9E89,X)     ; Outer state indexes $9E89.
```

### 03:A0DC

End of initial sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:A0DC   8   8   JSL $08DD02       ; Shared setup service.
03:A0E0   8   8   STZ $1F45
03:A0E3   8   8   STZ $1F4F         ; Clear global controls.
03:A0E6   8   8   LDA #$02
03:A0E8   8   8   STA $01           ; Set outer offset two.
03:A0EA   8   8   STZ $02
03:A0EC   8   8   STZ $03           ; Clear both action offsets.
03:A0EE   8   8   JML $00D859       ; Attempt camera submission.
```

### 03:A0F2

Action dispatch before contact tests.

```asm
; Source    M   X   Instruction       Interpretation
03:A0F2   8   8   LDA $33
03:A0F4   8   8   TSB $11           ; Merge flags.
03:A0F6   8   8   LDX $02
03:A0F8   8   8   JSR ($A13F,X)     ; Index by even +$02.
03:A0FB   8   8   JSL $08D752       ; Player contact.
03:A0FF   8   8   JSL $08D79A       ; Incoming shot check. Result processing follows.
```

### 03:A149

The scanner counter selects one of four action policies.

```asm
; Source    M   X   Instruction       Interpretation
03:A149   8   8   REP #$20
03:A14B  16   8   LDA #$CE26
03:A14E  16   8   STA $20           ; Restore the body rectangle.
03:A150  16   8   SEP #$20
03:A152   8   8   LDA $1F59
03:A155   8   8   ASL A             ; Multiply $1F59 by two.
03:A156   8   8   TAX
03:A157   8   8   JSR ($A15F,X)     ; Use bank $03 policy words.
03:A15A   8   8   STX $02           ; Install returned action offset.
03:A15C   8   8   STZ $03           ; Reset substate.
03:A15E   8   8   RTS
```

### 03:A167

First pair of policies.

```asm
; Source    M   X   Instruction       Interpretation
03:A167   8   8   JSL $08CB42       ; Request random byte.
03:A16B   8   8   AND #$0F
03:A16D   8   8   LDX #$06
03:A16F   8   8   CMP #$0A
03:A171   8   8   BCC $03:A175      ; Low nibble 0 through 9 selects six, else two.
03:A173   8   8   LDX #$02
03:A175   8   8   RTS
```

### 03:A176

Counter two.

```asm
; Source    M   X   Instruction       Interpretation
03:A176   8   8   JSL $08CB42       ; Request random byte.
03:A17A   8   8   AND #$0F
03:A17C   8   8   LDX #$04
03:A17E   8   8   CMP #$06
03:A180   8   8   BCC $03:A18A      ; Low nibble 0 through 5 selects four.
03:A182   8   8   LDX #$06
03:A184   8   8   CMP #$0D
03:A186   8   8   BCC $03:A18A      ; 6 through 12 selects six, else two.
03:A188   8   8   LDX #$02
03:A18A   8   8   RTS
```

### 03:A18B

Counter three admits action eight.

```asm
; Source    M   X   Instruction       Interpretation
03:A18B   8   8   JSL $08CB42       ; Request random byte.
03:A18F   8   8   AND #$0F
03:A191   8   8   LDX #$08
03:A193   8   8   CMP #$04
03:A195   8   8   BCC $03:A15A      ; Low nibble 0 through 3 enters the shared store with X=8.
03:A197   8   8   LDX #$04
03:A199   8   8   CMP #$08
03:A19B   8   8   BCC $03:A15A      ; 4 through 7 selects four.
03:A19D   8   8   LDX #$06
03:A19F   8   8   CMP #$0D
03:A1A1   8   8   BCC $03:A15A      ; 8 through 12 selects six. The remaining values select two.
03:A1A3   8   8   LDX #$02
03:A1A5   8   8   RTS
```

### 03:A1A6

Action two.

```asm
; Source    M   X   Instruction       Interpretation
03:A1A6   8   8   LDX $03
03:A1A8   8   8   JMP ($A1AB,X)     ; Choose horizontal substate.
```

### 03:A1BF

Choose the horizontal shot row.

```asm
; Source    M   X   Instruction       Interpretation
03:A1BF   8   8   JSL $0481A8       ; Call actor orientation helper.
03:A1C3   8   8   LDA #$01
03:A1C5   8   8   STA $36           ; Default alternate height.
03:A1C7   8   8   LDX #$08
03:A1C9   8   8   LDA $1F59
03:A1CC   8   8   BEQ $03:A1E0      ; Zero counter retains selector eight and +$36=1.
03:A1CE   8   8   JSL $08CB42       ; Other counter values sample the low nibble.
03:A1D2   8   8   STZ $36
03:A1D4   8   8   LDX #$07
03:A1D6   8   8   AND #$0F
03:A1D8   8   8   CMP #$09
03:A1DA   8   8   BCS $03:A1E0      ; Nine or higher keeps selector seven and row zero.
03:A1DC   8   8   INC $36
03:A1DE   8   8   LDX #$08
03:A1E0   8   8   TXA
03:A1E1   8   8   JSL $08C690       ; Resolve animation.
03:A1E5   8   8   LDA #$14
03:A1E7   8   8   STA $35           ; Seed 20.
03:A1E9   8   8   LDA #$04
03:A1EB   8   8   STA $03           ; Enter firing substate.
03:A1ED   8   8   RTS
```

### 03:A1EE

Positive animation flags request one horizontal shot.

```asm
; Source    M   X   Instruction       Interpretation
03:A1EE   8   8   JSL $08C673       ; Advance script.
03:A1F2   8   8   LDA $0F
03:A1F4   8   8   BMI $03:A214      ; Negative changes substate.
03:A1F6   8   8   BEQ $03:A218      ; Zero waits.
03:A1F8   8   8   LDA #$77
03:A1FA   8   8   JSL $00851E       ; Issue control cue.
03:A1FE   8   8   LDX #$18
03:A200   8   8   LDA $36
03:A202   8   8   BEQ $03:A206      ; Choose $18 or $1C for the separate effect.
03:A204   8   8   LDX #$1C
03:A206   8   8   JSR $A5EA         ; Effect request.
03:A209   8   8   LDA #$00
03:A20B   8   8   LDX $36
03:A20D   8   8   BEQ $03:A211      ; Zero selects row byte offset zero.
03:A20F   8   8   LDA #$06
03:A211   8   8   JMP $A519         ; Tail call with zero or six.
```

### 03:A214

Leave the firing phase.

```asm
; Source    M   X   Instruction       Interpretation
03:A214   8   8   LDA #$06
03:A216   8   8   STA $03           ; Install offset six.
03:A218   8   8   RTS
```

### 03:A219

Check the delay.

```asm
; Source    M   X   Instruction       Interpretation
03:A219   8   8   JSL $0481A8       ; Run the orientation helper.
03:A21D   8   8   DEC $35
03:A21F   8   8   BNE $03:A22F      ; A nonzero remaining delay permits a separate action-eight check.
03:A221   8   8   DEC $34
03:A223   8   8   BNE $03:A22A      ; Repeat if another shot remains.
03:A225   8   8   STZ $02
03:A227   8   8   STZ $03           ; Otherwise clear both offsets.
03:A229   8   8   RTS
```

### 03:A22A

Rearm or switch to a linked shot.

```asm
; Source    M   X   Instruction       Interpretation
03:A22A   8   8   LDA #$02
03:A22C   8   8   STA $03           ; Rearm offset two.
03:A22E   8   8   RTS               ; Return before alternate check.
```

### 03:A22F

Another route to action eight.

```asm
; Source    M   X   Instruction       Interpretation
03:A22F   8   8   LDA $1F59
03:A232   8   8   CMP #$03
03:A234   8   8   BCC $03:A245      ; Require counter at least three.
03:A236   8   8   LDA $38
03:A238   8   8   BNE $03:A245      ; Require busy clear.
03:A23A   8   8   LDA $0A33
03:A23D   8   8   BEQ $03:A245      ; Require a nonzero Buster charge display level at $0A33.
03:A23F   8   8   LDA #$08
03:A241   8   8   STA $02           ; Select action eight.
03:A243   8   8   STZ $03           ; Reset its substate.
03:A245   8   8   RTS
```

### 03:A32D

Action six.

```asm
; Source    M   X   Instruction       Interpretation
03:A32D   8   8   LDX $03
03:A32F   8   8   JMP ($A332,X)     ; Index by +$03.
```

### 03:A361

Zero flags return.

```asm
; Source    M   X   Instruction       Interpretation
03:A361   8   8   RTS               ; No request.
```

### 03:A362

Emitter request on a positive animation byte.

```asm
; Source    M   X   Instruction       Interpretation
03:A362   8   8   JSL $08C673       ; Advance script.
03:A366   8   8   LDA $0F
03:A368   8   8   BMI $03:A381      ; Negative advances the action elsewhere.
03:A36A   8   8   BEQ $03:A361      ; Zero waits.
03:A36C   8   8   LDA #$76
03:A36E   8   8   JSL $00851E       ; Issue control cue.
03:A372   8   8   LDX #$20
03:A374   8   8   JSR $A5EA         ; First separate effect.
03:A377   8   8   LDX #$24
03:A379   8   8   JSR $A5EA         ; Second separate effect.
03:A37C   8   8   LDA #$0C
03:A37E   8   8   JMP $A519         ; Tail call with row byte offset $0C.
```

### 03:A519

Shared by the parent and the emitter.

```asm
; Source    M   X   Instruction       Interpretation
03:A519   8   8   STA $0000         ; Save a byte offset, not an ordinal.
03:A51C   8   8   STZ $0001         ; Zero extend.
03:A51F   8   8   JSL $00DB1C       ; Allocate one projectile. Returns M8 and X16.
```

### 03:A523

Read a six-byte record in DB=$06.

```asm
; Source    M   X   Instruction       Interpretation
03:A523   8  16   BNE $03:A566      ; Failure skips all stores.
03:A525   8  16   INC $0000,X       ; Activate the new slot.
03:A528   8  16   LDA #$15
03:A52A   8  16   STA $000A,X       ; Selector $15.
03:A52D   8  16   LDA $18
03:A52F   8  16   STA $0018,X       ; Copy +$18.
03:A532   8  16   LDA $16
03:A534   8  16   STA $0016,X       ; Copy sheet.
03:A537   8  16   LDY $0000         ; Load zero-extended offset.
03:A53A   8  16   LDA $CE78,Y
03:A53D   8  16   STA $000B,X       ; Row byte zero is variant.
03:A540   8  16   LDA $CE79,Y
03:A543   8  16   STA $0037,X       ; Byte one is ordinal.
03:A546   8  16   LDA $11
03:A548   8  16   STA $0011,X       ; Copy all facing flags.
03:A54B   8  16   BIT $11
03:A54D   8  16   REP #$21          ; Clear carry for X.
03:A54F  16  16   LDA $CE7A,Y
03:A552  16  16   BVS $03:A558      ; Bit six set preserves signed dx.
03:A554  16  16   EOR #$FFFF
03:A557  16  16   INC A             ; Otherwise negate dx.
03:A558  16  16   ADC $05
03:A55A  16  16   STA $0005,X       ; Sum with integer X.
03:A55D  16  16   LDA $CE7C,Y
03:A560  16  16   CLC
03:A561  16  16   ADC $08
03:A563  16  16   STA $0008,X       ; Sum signed dy with integer Y.
03:A566  16  16   SEP #$30          ; Restore byte registers on both paths.
03:A568   8   8   RTS
```

### 03:A3C8

Action eight.

```asm
; Source    M   X   Instruction       Interpretation
03:A3C8   8   8   LDX $03
03:A3CA   8   8   JMP ($A3CD,X)     ; Choose test or firing event.
```

### 03:A3D1

Check whether the linked attack may start.

```asm
; Source    M   X   Instruction       Interpretation
03:A3D1   8   8   LDA $38
03:A3D3   8   8   BNE $03:A3FA      ; Cancel when parent +$38 is busy.
03:A3D5   8   8   REP #$20
03:A3D7  16   8   LDA $05
03:A3D9  16   8   SEC
03:A3DA  16   8   SBC $1E5D         ; Unsigned X relative to camera.
03:A3DD  16   8   BIT $10
03:A3DF  16   8   BVS $03:A3E8      ; Word BIT at +$10 tests +$11 bit six.
03:A3E1  16   8   CMP #$0030
03:A3E4  16   8   BCC $03:A3FA      ; Clear bit requires X at least 48.
03:A3E6  16   8   BRA $03:A3ED      ; Start the action.
```

### 03:A3E8

Opposite direction and activation.

```asm
; Source    M   X   Instruction       Interpretation
03:A3E8  16   8   CMP #$00C8
03:A3EB  16   8   BCS $03:A3FA      ; Set bit requires relative X below 200.
03:A3ED  16   8   SEP #$20
03:A3EF   8   8   LDA #$09
03:A3F1   8   8   JSL $08C690       ; Select script nine.
03:A3F5   8   8   LDA #$02
03:A3F7   8   8   STA $03           ; Wait for an animation event.
03:A3F9   8   8   RTS
```

### 03:A3FA

Cancel attack.

```asm
; Source    M   X   Instruction       Interpretation
03:A3FA   8   8   SEP #$20          ; Normalize M.
03:A3FC   8   8   STZ $02
03:A3FE   8   8   STZ $03           ; Clear action and substate.
03:A400   8   8   RTS
```

### 03:A401

Test firing flags.

```asm
; Source    M   X   Instruction       Interpretation
03:A401   8   8   JSL $08C673       ; Tick animation.
03:A405   8   8   LDA $0F
03:A407   8   8   BEQ $03:A45A      ; Zero waits.
03:A409   8   8   BPL $03:A410      ; Positive requests a linked shot.
03:A40B   8   8   STZ $02
03:A40D   8   8   STZ $03           ; Negative ends the action.
03:A40F   8   8   RTS
```

### 03:A410

Separate creator for linked variant.

```asm
; Source    M   X   Instruction       Interpretation
03:A410   8   8   LDA #$78
03:A412   8   8   JSL $00851E       ; Issue control cue before trying the pool.
03:A416   8   8   JSL $00DB1C       ; Request an eight-slot pool record. Returns X16.
```

### 03:A41A

Only successful allocation sets the busy byte.

```asm
; Source    M   X   Instruction       Interpretation
03:A41A   8  16   BNE $03:A458      ; Failure skips all writes.
03:A41C   8  16   LDA #$01
03:A41E   8  16   STA $38           ; Parent busy byte equals one.
03:A420   8  16   INC $0000,X       ; Activate child.
03:A423   8  16   LDA #$15
03:A425   8  16   STA $000A,X       ; Selector $15.
03:A428   8  16   LDA #$06
03:A42A   8  16   STA $000B,X       ; Variant six.
03:A42D   8  16   STZ $0004,X
03:A430   8  16   STZ $0007,X       ; Zero both fractions.
03:A433   8  16   LDA $11
03:A435   8  16   AND #$40
03:A437   8  16   STA $0011,X       ; Retain only bit six.
03:A43A   8  16   BIT $11
03:A43C   8  16   REP #$21
03:A43E  16  16   LDA #$FFE4
03:A441  16  16   BVC $03:A446      ; Use minus 28 for clear, plus 28 for set.
03:A443  16  16   LDA #$001C
03:A446  16  16   ADC $05
03:A448  16  16   STA $0005,X       ; Integer X.
03:A44B  16  16   LDA $08
03:A44D  16  16   SEC
03:A44E  16  16   SBC #$0008
03:A451  16  16   STA $0008,X       ; Child Y is parent Y minus eight.
03:A454  16  16   TDC
03:A455  16  16   STA $0038,X       ; Child +$38 is a word holding parent D.
03:A458  16  16   SEP #$30          ; Both paths restore byte registers.
03:A45A   8   8   RTS
```

### 03:C1D8

Scanner entry.

```asm
; Source    M   X   Instruction       Interpretation
03:C1D8   8   8   LDX $01
03:C1DA   8   8   JMP ($C1DD,X)     ; Select outer state.
```

### 03:C1E3

Wait for the player threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:C1E3   8   8   LDA $02
03:C1E5   8   8   BNE $03:C1FA      ; Advance on the call after admission.
03:C1E7   8   8   LDA $0B
03:C1E9   8   8   ASL A             ; Two-byte threshold stride.
03:C1EA   8   8   TAX
03:C1EB   8   8   REP #$20
03:C1ED  16   8   LDA $09DD
03:C1F0  16   8   CMP $D485,X       ; Parameter zero uses $1058 under DB=$06.
03:C1F3  16   8   SEP #$20
03:C1F5   8   8   BCC $03:C1F9      ; Wait while player X is below it.
03:C1F7   8   8   INC $02           ; Mark admission.
03:C1F9   8   8   RTL
```

### 03:C1FA

Parameter zero clears shared progress.

```asm
; Source    M   X   Instruction       Interpretation
03:C1FA   8   8   JSL $00DA22       ; Initialize the actor.
03:C1FE   8   8   STZ $12
03:C200   8   8   LDA #$01
03:C202   8   8   STA $2F
03:C204   8   8   LDA $0B
03:C206   8   8   ASL A
03:C207   8   8   TAX
03:C208   8   8   ASL A
03:C209   8   8   TAY
03:C20A   8   8   REP #$20
03:C20C  16   8   LDA $D48B,X
03:C20F  16   8   STA $3C           ; Cache a second X threshold.
03:C211  16   8   LDA $D479,Y
03:C214  16   8   STA $05           ; Copy row X.
03:C216  16   8   LDA $D47B,Y
03:C219  16   8   STA $08           ; Copy row Y.
03:C21B  16   8   SEP #$20
03:C21D   8   8   LDA $0B
03:C21F   8   8   BNE $03:C226      ; Nonzero parameters preserve the counter.
03:C221   8   8   STZ $33
03:C223   8   8   STZ $1F59         ; Reset $1F59 for the original scanner.
03:C226   8   8   STZ $1F
03:C228   8   8   STZ $1E
03:C22A   8   8   LDA #$0A
03:C22C   8   8   JSL $08C690       ; Select animation ten.
03:C230   8   8   LDA #$18
03:C232   8   8   STA $36
03:C234   8   8   LDA #$07
03:C236   8   8   STA $37           ; Seed initial timers.
03:C238   8   8   LDA #$02
03:C23A   8   8   STA $01           ; Enter active phase.
03:C23C   8   8   STZ $02
03:C23E   8   8   STZ $03           ; Clear action and substate.
03:C240   8   8   RTL
```

### 03:C241

Scanner action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C241   8   8   LDX $02
03:C243   8   8   JMP ($C246,X)     ; Byte offset in +$02.
```

### 03:C310

A successful player overlap starts the counter sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:C310   8   8   LDX $03
03:C312   8   8   JSR ($C338,X)     ; Update scanner motion first.
03:C315   8   8   LDA $1F1D
03:C318   8   8   BNE $03:C334      ; Skip if $1F1D is nonzero.
03:C31A   8   8   LDA $09FF
03:C31D   8   8   AND #$7F
03:C31F   8   8   BEQ $03:C334      ; Require at least one low bit of player +$27.
03:C321   8   8   REP #$10
03:C323   8  16   LDX #$09D8
03:C326   8  16   JSL $08D865       ; Test against player slot $09D8.
03:C32A   8  16   SEP #$10
03:C32C   8   8   BCC $03:C334      ; No overlap skips the transition.
03:C32E   8   8   LDA #$06
03:C330   8   8   STA $02           ; Set action six.
03:C332   8   8   STZ $03           ; Enter its first substate.
03:C334   8   8   JML $00D859       ; Attempt submission.
```

### 03:C46C

Contact sequence dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C46C   8   8   LDX $03
03:C46E   8   8   JSR ($C475,X)     ; Index with +$03.
03:C471   8   8   JML $00D859       ; Attempt submission after the substate returns.
```

### 03:C4F5

Substate four.

```asm
; Source    M   X   Instruction       Interpretation
03:C4F5   8   8   LDA $00CB
03:C4F8   8   8   INC A
03:C4F9   8   8   STA $00CB
03:C4FC   8   8   STA $00CC
03:C4FF   8   8   STA $00CD         ; Replicate the incremented byte.
03:C502   8   8   CMP #$10
03:C504   8   8   BNE $03:C517      ; Wait for exactly 16.
03:C506   8   8   LDA #$3C
03:C508   8   8   STA $34           ; Seed 60.
03:C50A   8   8   LDA $33
03:C50C   8   8   CLC
03:C50D   8   8   ADC #$07
03:C50F   8   8   JSL $08C690       ; Select +$33 plus seven.
03:C513   8   8   LDA #$06
03:C515   8   8   STA $03           ; Enter offset six.
03:C517   8   8   RTS
```

### 03:C518

Scanner advances the Raider Killer policy input.

```asm
; Source    M   X   Instruction       Interpretation
03:C518   8   8   JSL $08C673       ; Advance script.
03:C51C   8   8   JSR $C5FA         ; Process the event flags.
03:C51F   8   8   DEC $34
03:C521   8   8   BNE $03:C532      ; Only the 60th admitted decrement reaches zero.
03:C523   8   8   LDA $1F59
03:C526   8   8   CMP #$03
03:C528   8   8   BEQ $03:C52E      ; Exactly three bypasses the increment. This is not a general clamp.
03:C52A   8   8   INC A
03:C52B   8   8   STA $1F59         ; Write the shared byte read at $03:A152.
03:C52E   8   8   LDA #$08
03:C530   8   8   STA $03           ; Advance to eight in either case.
03:C532   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `tools/parity/test_x2_scanner_route.py`
- `tools/parity/test_x2_raider_special.py`
- `tools/parity/native_notes/x2-shared-08be18.json`

## Open questions

- The placements are [5,97,3,51,0,5824,1460] and [5,78,3,61,0,4240,1608] in decimal. The projectile pool has no placement category. Parent names follow docs/bosses/X2.md. The CP1 route in test_x2_scanner_route.py reaches Raider Killer with $1F59=2 after capture, escape and capture. $03:A152 reads two at t2860. Action four precedes the ground volley. This experiment measures one pad sequence without assuming an exclusive writer or a universal count.
- In test_x2_raider_special.py the linked shot takes 31 shared decrements and 30 private decrements before the first moving update. In the immediate branch of x2-actor-33 it is created at t3398 with both fractions zero at (5678,1452) and initializes at 3399. The shared $CB..$CD values fall from 31 through zero at 3430. The private +$3A reaches zero on 3460. For moving visits n=1..13 from 3461 through 3473, X in subpixels equals 5678*256 - 256*n - 8*n*(n+1). At 3473 the low fraction is 80, integer X=5659 and $BD=249. Cleanup on 3474 clears the parent busy byte, $C1 bit two and $C2. $C9/$CA remain 2/4. Display register effects are measured as WRAM shadows.
- The same branch reuses $1318 for $15/02 at t3525 with X fraction 80, Y fraction zero and owner attributes 41. Initialization increments the attributes twice. On 3538 the emitter requests three $15/04 children from $03:A519 before retiring. $1358, $1398 and $13D8 initialize in that same pass at (5648,1403), (5636,1402) and (5660,1402). The first retains fractions 210 and 46. The other two retain zeroes. The emitter clears before all three children move on 3539. The first diagonal enters retirement at 3564 and clears on 3565.
- Bank $06 data was checked against the image. The CP1 route takes $1318 for ID $15/00 at t2989 after that pass's projectile scan. Initialization follows at t2990. Phase four at 3027 precedes release at 3028. The same slot is requested at 3063 and initialized at 3064. The experiment stops before its second retirement and excludes the complete fight, probabilities, rendering and room cleanup.
- Prepared capacity tests reserve slots with status zero and a nonzero routine word. A left-facing linked launch needs unsigned body X minus camera X at least 48, right-facing needs less than 200. The selector initialized on t0 reaches one request marker at 46 and the end marker at 108. A full pool still receives the event call but leaves the busy flag clear. A success records D at child +$38 and sets parent +$38 once. For relative body X=59 facing left and 199 facing right, the first moving update retains the shot at $BD=247 or 48. The second retires it at 248 or 47. A controlled replacement of the parent ID before cleanup still loses its +$38 low byte. Actual parent replacement remains unobserved.
- With a prepared stationary emitter at index three, the $00:D15A scan issues three requests on pass twelve after initialization on pass zero. They take ascending free slots until exhausted. Earlier slots initialize on pass thirteen while later slots move then. The three X rates in 1/256 pixel units are 0, -722 and +722 facing left. Facing right swaps the two diagonal signs and their starting offsets. Y rates -1024, -722, -722 are subtracted. Fractional positions survive allocation for all three. The eight capacity masks in the test are controls, separate from the complete CP1 pad path.
