# X3 — Vile projectile $2B, four role tables and the five-way snare

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The hostile projectile directory has no stage placement family. The stage 9 vehicle (event $49, index 31 at 2208,640) requests subtype zero. It can separately spawn pilot $61 with parameter zero. Stage $0E event $63 (index 90 at 5024,640) instead changes into $61 with parameter two in the same slot. The pilot requests fire, bullet and snare subtypes 2, 4 and 6. Each subtype selects its own mode table. Mode four is a shared reaction for the punch but the cleanup entry for the other three. The scan and allocator use eight $40-byte slots. The punch first probes material at a signed displacement of 60. The direct contact routine instead reads the first half of the $06:F2EA profile, with a signed horizontal center of -40 before reflection and half-width 20. The XSharp box is centered 60 pixels from the origin. Native tests player or vehicle contact before the weapon scan. The managed punch checks the weapon first. A material match with nonzero player contact bits also diverts the next native visit into a player-height wait. Ten countdown visits need not be ten successive updates. The flame changes to a horizontal speed of two pixels in stage 9 or four elsewhere. Equal X chooses right on the native path. A wall converts the magnitude of that speed to upward velocity. VileMkIIShot uses left on equality and a fixed four upward in either room. Native advances the trail anchor only after a successful small-effect reservation. The host advances its anchor after calling Leave even if creation failed. The snare has five consecutive child attempts at two-heading intervals. Failure consumes an attempt. Each successful child retains both the immediate source and the pilot address. Capture claims a shared latch only after contact. The escape test counts at most one input-bearing visit per tick and tests eight only at the end of a 30-count window. These are control-flow comparisons against the local host, without runtime parity claims. All 32 base vector pairs agree with the PressDisposerControl quarter wave before the managed doubling and screen-Y inversion. The seed takes the base scale while bullets and snare children double it.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile, direct page $1318 + index * $40 | +$00 | 2 | Activity and mode must both be clear for allocation. | `02:D8E3`, `02:D935` |
| Projectile, direct page $1318 + index * $40 | +$01 | 1 | Mode indexed by two-byte offsets. | `39:AE43`, `39:AF00`, `39:B092`, `39:B11F` |
| Projectile, direct page $1318 + index * $40 | +$02 | 1 | Phase offset private to the selected role. | `39:AE97`, `39:AF66`, `39:B190` |
| Projectile, direct page $1318 + index * $40 | +$05 | 2 | Integer X from a source, an offset or the captured player. | `07:9794`, `39:AF29`, `39:B272` |
| Projectile, direct page $1318 + index * $40 | +$08 | 2 | Integer Y. | `07:9799`, `39:AF32`, `39:B277` |
| Projectile, direct page $1318 + index * $40 | +$0A | 1 | Selector $2B. | `80:DCB9`, `07:9785`, `05:AAB5`, `39:B2F2` |
| Projectile, direct page $1318 + index * $40 | +$0B | 1 | Role 0, 2, 4 or 6. | `39:AE36`, `07:9788`, `05:AA84`, `05:AA96`, `05:AAA8`, `39:B30B` |
| Projectile, direct page $1318 + index * $40 | +$0E | 1 | Submission result or forced contact eligibility. | `39:AED9`, `39:AEE3`, `39:B113`, `39:B20C` |
| Projectile, direct page $1318 + index * $40 | +$0F | 1 | Script marker before launch or splitting. | `39:AFA9`, `39:B1AD` |
| Projectile, direct page $1318 + index * $40 | +$11 | 1 | Facing bit six. | `39:AEA4`, `39:AFCA`, `39:B134` |
| Projectile, direct page $1318 + index * $40 | +$12 | 1 | Submission list offset. | `39:AF44`, `39:B0CF`, `39:B153`, `02:D663` |
| Projectile, direct page $1318 + index * $40 | +$16 | 1 | Script group inherited by the child. | `05:AABB`, `39:B2F7` |
| Projectile, direct page $1318 + index * $40 | +$1A | 2 | Signed horizontal velocity. | `39:AFBE`, `39:B0EE`, `39:B2C5`, `39:B2DA` |
| Projectile, direct page $1318 + index * $40 | +$1C | 2 | Signed upward velocity. | `39:AF3C`, `39:B016`, `39:B0F4`, `39:B2CA`, `39:B2E0` |
| Projectile, direct page $1318 + index * $40 | +$20 | 2 | Contact profile in data bank six. | `39:AE80`, `39:AE84`, `39:AF37`, `39:B00C`, `39:B0C9`, `39:B1EF`, `04:CC95` |
| Projectile, direct page $1318 + index * $40 | +$20 | 1 | Seed sets only the low byte. | `39:B144` |
| Projectile, direct page $1318 + index * $40 | +$22 | 2 | Cached X before ordinary execution. | `80:DCAD` |
| Projectile, direct page $1318 + index * $40 | +$24 | 2 | Cached Y before ordinary execution. | `80:DCB1` |
| Projectile, direct page $1318 + index * $40 | +$26 | 1 | Contact value, zero on the snare. | `39:AE88`, `39:AF4C`, `39:B0D7`, `39:B159` |
| Projectile, direct page $1318 + index * $40 | +$27 | 1 | Health checked before contact. | `39:AE8A`, `39:AF4E`, `39:B0D9`, `39:B15D`, `04:CB33` |
| Projectile, direct page $1318 + index * $40 | +$28 | 1 | Class starts at three and is changed to two. | `02:D8FC`, `39:AE8E`, `39:AF48`, `39:B0D3`, `39:B157` |
| Projectile, direct page $1318 + index * $40 | +$29 | 1 | Signed X material probe offset. | `39:AEAC`, `04:BE6B` |
| Projectile, direct page $1318 + index * $40 | +$2A | 1 | Signed Y material probe offset. | `39:AEAE`, `04:BE7E` |
| Projectile, direct page $1318 + index * $40 | +$2B | 1 | Floor, wall and ceiling flags. | `39:AF87`, `39:AFF7`, `39:B083` |
| Projectile, direct page $1318 + index * $40 | +$30 | 1 | Reaction countdown. | `39:AE56` |
| Projectile, direct page $1318 + index * $40 | +$33 | 1 | Status sign gates the shared handler. | `39:AE52` |
| Projectile, direct page $1318 + index * $40 | +$34 | 2 | Last successful flame anchor X. | `39:AFC2`, `39:B022`, `39:B06B` |
| Projectile, direct page $1318 + index * $40 | +$36 | 1 | Number of child attempts consumed. | `39:B1B5`, `39:B1C6`, `39:B1E7` |
| Projectile, direct page $1318 + index * $40 | +$37 | 1 | Heading modulo 32. | `39:B14C`, `39:B1C3`, `39:B1DF`, `39:B310` |
| Projectile, direct page $1318 + index * $40 | +$38 | 1 | Input-bearing visits in the current window. | `39:B24D`, `39:B33D`, `39:B343` |
| Projectile, direct page $1318 + index * $40 | +$39 | 1 | Remaining counted punch visits. | `39:AE92`, `39:AEE5` |
| Projectile, direct page $1318 + index * $40 | +$3A | 1 | Remaining snare window. | `39:B24B`, `39:B33F`, `39:B34B` |
| Projectile, direct page $1318 + index * $40 | +$3C | 2 | Immediate source, pilot for a seed and seed for a child. | `05:AACB`, `39:AF13`, `39:B132`, `39:B31B` |
| Projectile, direct page $1318 + index * $40 | +$3E | 2 | Original pilot on child records. | `39:B177`, `39:B182`, `39:B317` |
| Projectile, direct page $1318 + index * $40 | +$3E | 1 | Seed clears only the low byte. | `39:B167` |
| Low RAM | $00AC | 2 | Input bytes read separately. | `39:B335`, `39:B338` |
| Low RAM | $09DD | 2 | Player X. | `39:B26F`, `02:E142` |
| Low RAM | $09E0 | 2 | Player Y. | `39:B274`, `04:D31B` |
| Low RAM | $09FF | 1 | Player status must be positive. | `39:B227`, `39:B261` |
| Low RAM | $0A08 | 1 | Additional gate for capture. | `39:B22E`, `39:B268` |
| Low RAM | $1F54 | 1 | Published boss mode, four denotes defeat. | `39:AF5C`, `39:B0FE`, `39:B21D`, `39:B25A` |
| Low RAM | $1FAE | 1 | Stage identifier. | `39:AFAD`, `05:A705` |
| Extended RAM bank $7F | $CD91 | 1 | Shared capture claim read by the pilot. | `39:B16B`, `39:B239`, `39:B241`, `05:A70C` |
| Data bank $06 | $F2EA | 10 | Punch descriptor. First profile signed center (-40,4), half-extents (20,12). | `39:AE80`, `39:AE84`, `04:CCCE` |
| Data bank $06 | $E18E | 128 | 32 pairs of signed X and upward Y speed words. | `39:B0EA`, `39:B0F0`, `39:B2C2`, `39:B2C7`, `39:B2D6`, `39:B2DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92E` | `10 FA` | `80` | `80:FA10` | `80:DCBD` | Hostile projectile $2B through the bank-$80 word directory. |
| `80:FAC1` | `74 FC` | `80` | `80:FC74` | `80:DD24` | Type 3 actor ID $49. |
| `80:FAF1` | `EC FC` | `80` | `80:FCEC` | `80:DD24` | Type 3 actor ID $61. |
| `80:FAF5` | `F6 FC` | `80` | `80:FCF6` | `80:DD24` | Type 3 actor ID $63. |
| `39:AE3B` | `43 AE` | `39` | `39:AE43` | `39:AE38` | Offset $00. Punch. |
| `39:AE3D` | `00 AF` | `39` | `39:AF00` | `39:AE38` | Offset $02. Flame. |
| `39:AE3F` | `92 B0` | `39` | `39:B092` | `39:AE38` | Offset $04. Bullet. |
| `39:AE41` | `1F B1` | `39` | `39:B11F` | `39:AE38` | Offset $06. Snare. |
| `39:AE48` | `7A AE` | `39` | `39:AE7A` | `39:AE45` | Offset $00. Initialize. |
| `39:AE4A` | `97 AE` | `39` | `39:AE97` | `39:AE45` | Offset $02. Active. |
| `39:AE4C` | `52 AE` | `39` | `39:AE52` | `39:AE45` | Offset $04. Timed reaction. |
| `39:AE4E` | `63 AE` | `39` | `39:AE63` | `39:AE45` | Offset $06. Resume. |
| `39:AE50` | `6C AE` | `39` | `39:AE6C` | `39:AE45` | Offset $08. Status check. |
| `39:AF05` | `11 AF` | `39` | `39:AF11` | `39:AF02` | Offset $00. Initialize. |
| `39:AF07` | `5C AF` | `39` | `39:AF5C` | `39:AF02` | Offset $02. Active. |
| `39:AF09` | `8E B0` | `39` | `39:B08E` | `39:AF02` | Offset $04. Release. |
| `39:AF0B` | `52 AE` | `39` | `39:AE52` | `39:AF02` | Offset $06. Timed reaction. |
| `39:AF0D` | `63 AE` | `39` | `39:AE63` | `39:AF02` | Offset $08. Resume. |
| `39:AF0F` | `6C AE` | `39` | `39:AE6C` | `39:AF02` | Offset $0A. Status check. |
| `39:B097` | `A3 B0` | `39` | `39:B0A3` | `39:B094` | Offset $00. Initialize. |
| `39:B099` | `FE B0` | `39` | `39:B0FE` | `39:B094` | Offset $02. Active. |
| `39:B09B` | `8E B0` | `39` | `39:B08E` | `39:B094` | Offset $04. Release. |
| `39:B09D` | `52 AE` | `39` | `39:AE52` | `39:B094` | Offset $06. Timed reaction. |
| `39:B09F` | `63 AE` | `39` | `39:AE63` | `39:B094` | Offset $08. Resume. |
| `39:B0A1` | `6C AE` | `39` | `39:AE6C` | `39:B094` | Offset $0A. Status check. |
| `39:B124` | `30 B1` | `39` | `39:B130` | `39:B121` | Offset $00. Initialize. |
| `39:B126` | `75 B1` | `39` | `39:B175` | `39:B121` | Offset $02. Active. |
| `39:B128` | `8E B0` | `39` | `39:B08E` | `39:B121` | Offset $04. Release. |
| `39:B12A` | `52 AE` | `39` | `39:AE52` | `39:B121` | Offset $06. Timed reaction. |
| `39:B12C` | `63 AE` | `39` | `39:AE63` | `39:B121` | Offset $08. Resume. |
| `39:B12E` | `6C AE` | `39` | `39:AE6C` | `39:B121` | Offset $0A. Status check. |
| `39:AE72` | `97 AE` | `39` | `39:AE97` | `39:AE5C` | Offset $00. Punch active. |
| `39:AE74` | `5C AF` | `39` | `39:AF5C` | `39:AE5C` | Offset $02. Flame active. |
| `39:AE76` | `FE B0` | `39` | `39:B0FE` | `39:AE5C` | Offset $04. Bullet active. |
| `39:AE78` | `75 B1` | `39` | `39:B175` | `39:AE5C` | Offset $06. Snare active. |
| `39:AE72` | `97 AE` | `39` | `39:AE97` | `39:AE69` | Offset $00. Punch active. |
| `39:AE74` | `5C AF` | `39` | `39:AF5C` | `39:AE69` | Offset $02. Flame active. |
| `39:AE76` | `FE B0` | `39` | `39:B0FE` | `39:AE69` | Offset $04. Bullet active. |
| `39:AE78` | `75 B1` | `39` | `39:B175` | `39:AE69` | Offset $06. Snare active. |
| `39:AE9C` | `A2 AE` | `39` | `39:AEA2` | `39:AE99` | Offset $00. Material probe. |
| `39:AE9E` | `EE AE` | `39` | `39:AEEE` | `39:AE99` | Offset $02. Wait on Y. |
| `39:AEA0` | `D7 AE` | `39` | `39:AED7` | `39:AE99` | Offset $04. Direct contact. |
| `39:AF77` | `7F AF` | `39` | `39:AF7F` | `39:AF68` | Offset $00. Descend. |
| `39:AF79` | `A9 AF` | `39` | `39:AFA9` | `39:AF68` | Offset $02. Wait for marker. |
| `39:AF7B` | `EF AF` | `39` | `39:AFEF` | `39:AF68` | Offset $04. Move horizontally. |
| `39:AF7D` | `7B B0` | `39` | `39:B07B` | `39:AF68` | Offset $06. Rise. |
| `39:B199` | `A3 B1` | `39` | `39:B1A3` | `39:B192` | Offset $00. Advance seed. |
| `39:B19B` | `C6 B1` | `39` | `39:B1C6` | `39:B192` | Offset $02. Split. |
| `39:B19D` | `EA B1` | `39` | `39:B1EA` | `39:B192` | Offset $04. Initialize child. |
| `39:B19F` | `0C B2` | `39` | `39:B20C` | `39:B192` | Offset $06. Search for contact. |
| `39:B1A1` | `5A B2` | `39` | `39:B25A` | `39:B192` | Offset $08. Attached. |
| `05:A2D7` | `DB A2` | `05` | `05:A2DB` | `05:A2D4` | Offset $00. Vehicle-linked pilot. |
| `05:A2D9` | `4C A4` | `05` | `05:A44C` | `05:A2D4` | Offset $02. Independent pilot. |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Enter the direct-page probe. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Leave through the shared exit. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Test the player profile. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test the vehicle profile. |
| `05:A623` | `77 AA` | `05` | `05:AA77` | `05:A622` | Request fire after writing phase six. |
| `05:A6B4` | `89 AA` | `05` | `05:AA89` | `05:A6B3` | Try an aimed bullet. |
| `05:A790` | `9B AA` | `05` | `05:AA9B` | `05:A78F` | Try a snare seed. |
| `05:AA7A` | `DE D8 02` | encoded | `02:D8DE` | `05:AA79` | Search once for fire. |
| `05:AA80` | `AE AA` | `05` | `05:AAAE` | `05:AA7F` | Apply the common setup before writing subtype two. |
| `05:AA8C` | `DE D8 02` | encoded | `02:D8DE` | `05:AA8B` | Search once for a bullet. |
| `05:AA92` | `AE AA` | `05` | `05:AAAE` | `05:AA91` | Apply the common setup before writing subtype four. |
| `05:AA9E` | `DE D8 02` | encoded | `02:D8DE` | `05:AA9D` | Search once for a snare. |
| `05:AAA4` | `AE AA` | `05` | `05:AAAE` | `05:AAA3` | Apply the common setup before writing subtype six. |
| `07:969A` | `78 97` | `07` | `07:9778` | `07:9699` | Request the punch. |
| `07:975F` | `A7 D8 02` | encoded | `02:D8A7` | `07:975E` | Attempt a distinct enemy slot. |
| `07:977B` | `DE D8 02` | encoded | `02:D8DE` | `07:977A` | Search for a projectile instead. |
| `39:AE60` | `3F DB 02` | encoded | `02:DB3F` | `39:AE5F` | Otherwise enter the reaction service. |
| `39:AE6D` | `FE DD 02` | encoded | `02:DDFE` | `39:AE6C` | Run status handling before resuming by subtype. |
| `39:AEB1` | `4F BE 04` | encoded | `04:BE4F` | `39:AEB0` | Read material at the displaced point. |
| `39:AEC4` | `CA D1 04` | encoded | `04:D1CA` | `39:AEC3` | Request player capture. |
| `39:AED4` | `77 D5 04` | encoded | `04:D577` | `39:AED3` | Issue the common shake request on either material-hit route. |
| `39:AEDC` | `31 CB 04` | encoded | `04:CB31` | `39:AEDB` | Check player or vehicle first. |
| `39:AEE0` | `74 CB 04` | encoded | `04:CB74` | `39:AEDF` | Then process a weapon. |
| `39:AEEB` | `33 D9 02` | encoded | `02:D933` | `39:AEEA` | Release when this counter expires. |
| `39:AEFA` | `EF D1 04` | encoded | `04:D1EF` | `39:AEF9` | Request release before retiring. |
| `39:AF59` | `67 B9 04` | encoded | `04:B967` | `39:AF58` | Install script zero. |
| `39:AF6C` | `31 CB 04` | encoded | `04:CB31` | `39:AF6B` | Resolve contact after the selected phase. |
| `39:AF70` | `36 D6 02` | encoded | `02:D636` | `39:AF6F` | Submit before advancing the script. |
| `39:AF80` | `12 D8 02` | encoded | `02:D812` | `39:AF7F` | Move vertically. |
| `39:AF84` | `F7 C0 04` | encoded | `04:C0F7` | `39:AF83` | Check actual terrain. |
| `39:AF8E` | `3F E1 02` | encoded | `02:E13F` | `39:AF8D` | Turn toward the player. |
| `39:AFA5` | `67 B9 04` | encoded | `04:B967` | `39:AFA4` | Start the ground transition script. |
| `39:AFC7` | `3F E1 02` | encoded | `02:E13F` | `39:AFC6` | Choose direction again at launch. |
| `39:AFEB` | `67 B9 04` | encoded | `04:B967` | `39:AFEA` | Start horizontal script two without moving here. |
| `39:AFF0` | `F3 D7 02` | encoded | `02:D7F3` | `39:AFEF` | Move horizontally before wall and distance checks. |
| `39:B000` | `67 B9 04` | encoded | `04:B967` | `39:AFFF` | Select upward script three. |
| `39:B032` | `35 B0` | `39` | `39:B035` | `39:B031` | Attempt a trail at or beyond the threshold. |
| `39:B039` | `59 D8 02` | encoded | `02:D859` | `39:B038` | Request a small effect outside the eight-shot pool. |
| `39:B075` | `67 B9 04` | encoded | `04:B967` | `39:B074` | Select script four on that child. |
| `39:B07C` | `12 D8 02` | encoded | `02:D812` | `39:B07B` | Apply the saved upward speed. |
| `39:B08F` | `33 D9 02` | encoded | `02:D933` | `39:B08E` | Release the shot. |
| `39:B0E2` | `08 D3 04` | encoded | `04:D308` | `39:B0E1` | Determine the player heading. |
| `39:B0FB` | `67 B9 04` | encoded | `04:B967` | `39:B0FA` | Select script nine. |
| `39:B108` | `8E D7 02` | encoded | `02:D78E` | `39:B107` | Move both coordinates. |
| `39:B10C` | `31 CB 04` | encoded | `04:CB31` | `39:B10B` | Resolve contact before submission. |
| `39:B110` | `36 D6 02` | encoded | `02:D636` | `39:B10F` | Test the new position for submission. |
| `39:B11C` | `4A B9 04` | encoded | `04:B94A` | `39:B11B` | Advance the script in either case. |
| `39:B13B` | `8D B2` | `39` | `39:B28D` | `39:B13A` | Add 14 horizontally and two vertically. |
| `39:B140` | `A4 B2` | `39` | `39:B2A4` | `39:B13F` | Subtract 14 horizontally and add two vertically. |
| `39:B149` | `08 D3 04` | encoded | `04:D308` | `39:B148` | Compute the initial heading. |
| `39:B14F` | `BB B2` | `39` | `39:B2BB` | `39:B14E` | Use undoubled components for the seed. |
| `39:B172` | `67 B9 04` | encoded | `04:B967` | `39:B171` | Start seed script five. |
| `39:B196` | `36 D6 02` | encoded | `02:D636` | `39:B195` | Submit following the phase routine. |
| `39:B1A4` | `4A B9 04` | encoded | `04:B94A` | `39:B1A3` | Advance script before moving the seed. |
| `39:B1A8` | `8E D7 02` | encoded | `02:D78E` | `39:B1A7` | Apply both velocity words. |
| `39:B1B8` | `08 D3 04` | encoded | `04:D308` | `39:B1B7` | Aim again from the current location. |
| `39:B1E2` | `CF B2` | `39` | `39:B2CF` | `39:B1E1` | Compute doubled velocity before searching. |
| `39:B1E5` | `E5 B2` | `39` | `39:B2E5` | `39:B1E4` | Try one child. |
| `39:B1F6` | `67 B9 04` | encoded | `04:B967` | `39:B1F5` | Select script six. |
| `39:B216` | `4A B9 04` | encoded | `04:B94A` | `39:B215` | Advance the child script. |
| `39:B21A` | `8E D7 02` | encoded | `02:D78E` | `39:B219` | Move before testing player contact. |
| `39:B234` | `31 CB 04` | encoded | `04:CB31` | `39:B233` | Test player or vehicle contact. |
| `39:B246` | `CA D1 04` | encoded | `04:D1CA` | `39:B245` | Request capture. |
| `39:B256` | `67 B9 04` | encoded | `04:B967` | `39:B255` | Begin the attached script. |
| `39:B280` | `35 B3` | `39` | `39:B335` | `39:B27F` | Check escape after the script step. |
| `39:B285` | `EF D1 04` | encoded | `04:D1EF` | `39:B284` | Ask for player release. |
| `39:B2E8` | `DE D8 02` | encoded | `02:D8DE` | `39:B2E7` | Search the same pool containing the seed. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Active records enter through the coordinate cache. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Negative activity enters after the coordinate cache. |
| `80:FA11` | `36 AE 39` | encoded | `39:AE36` | `80:FA10` | Invoke the role selector. |
| `80:FC75` | `74 94 07` | encoded | `07:9474` | `80:FC74` | Enter the stage 9 vehicle. |
| `80:FCED` | `D2 A2 05` | encoded | `05:A2D2` | `80:FCEC` | Enter the pilot. |
| `80:FCF7` | `30 AB 05` | encoded | `05:AB30` | `80:FCF6` | Enter the later armor. |
| `39:B0EB` | `8E E1` | `06` | `06:E18E` | `39:B0EA` | Read base X, double it and store. |
| `39:B0F1` | `90 E1` | `06` | `06:E190` | `39:B0F0` | Read base Y, double it and store. |
| `39:B2C3` | `8E E1` | `06` | `06:E18E` | `39:B2C2` | Load unscaled seed X. |
| `39:B2C8` | `90 E1` | `06` | `06:E190` | `39:B2C7` | Load unscaled seed Y. |
| `39:B2D7` | `8E E1` | `06` | `06:E18E` | `39:B2D6` | Double child X. |
| `39:B2DD` | `90 E1` | `06` | `06:E190` | `39:B2DC` | Double child Y. |
| `04:D390` | `2C B4` | `06` | `06:B42C` | `04:D38F` | Return the heading byte from the octant table. |
| `39:AF35` | `F4 F2` | `06` | `06:F2F4` | `39:AF34` | Initial flame collision profile in the default data bank. |
| `39:B00A` | `08 F3` | `06` | `06:F308` | `39:B009` | Rising flame collision profile in the default data bank. |
| `39:B0C7` | `F4 F2` | `06` | `06:F2F4` | `39:B0C6` | Bullet collision profile in the default data bank. |
| `39:B1ED` | `1C F3` | `06` | `06:F31C` | `39:B1EC` | Snare child collision profile in the default data bank. |
| `39:B16C` | `91 CD 7F` | encoded | `7F:CD91` | `39:B16B` | Clear the global capture latch. |
| `39:B23A` | `91 CD 7F` | encoded | `7F:CD91` | `39:B239` | Consult the global claim after contact. |
| `39:B242` | `91 CD 7F` | encoded | `7F:CD91` | `39:B241` | Only the first eligible child sets the claim. |
| `05:A70D` | `91 CD 7F` | encoded | `7F:CD91` | `05:A70C` | Read the snare capture latch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Default data bank

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install $06 for short data addresses.
```

### 80:DC59

Projectile scans and dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; First projectile direct page.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Active records enter through the coordinate cache.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A scan gate can change the remaining traversal.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance $40 bytes.
80:DC73  16   8   CMP #$1518        ; Stop before $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate scan of the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20          ; Alternate scan of the same pool.
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Nonnegative activity skips controller execution on this pass.
80:DC89   8   8   JSR $DCB3         ; Negative activity enters after the coordinate cache.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Only resubmit a positive slot with prior bit seven set.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E           ; Only resubmit a positive slot with prior bit seven set.
80:DC90   8   8   BPL $80:DC96
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26         ; Test whether to continue in this pass.
80:DC99   8   8   BEQ $80:DC68
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Save integer positions for ordinary terrain tests.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Save integer positions for ordinary terrain tests.
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit seven before the controller.
80:DCB9   8   8   LDA $0A           ; Read the local selector.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Double $2B into offset $56 and jump through the bank-$80 word.
```

### 80:FA10

Projectile bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA10   8   8   JSL $39AE36       ; Invoke the role selector.
80:FA14   8   8   RTS               ; Return to the scan.
```

### 02:D8DE

Eight-slot search

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Test activity and mode as one word.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40 on occupancy.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Nonzero result on failure.
02:D8F7   8  16   RTL
```

### 02:D8F8

Eight-slot search

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8   8  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Preload class three on success.
02:D8FF   8  16   SEP #$22          ; Force Z, returning byte A and word X.
02:D901   8  16   RTL
```

### 02:D933

Release

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear four word pairs, leaving the link and profile words untouched.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 80:DD20

Actor directory

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Vehicle, pilot and armor have their own type 3 words.
```

### 80:FC74

Vehicle bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FC74   8   8   JSL $079474       ; Enter the stage 9 vehicle.
80:FC78   8   8   RTS
```

### 80:FCEC

Pilot bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCEC   8   8   JSL $05A2D2       ; Enter the pilot.
80:FCF0   8   8   RTS
```

### 80:FCF6

Armor bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCF6   8   8   JSL $05AB30       ; Enter the later armor.
80:FCFA   8   8   RTS
```

### 07:9474

Vehicle entry

```asm
; Source    M   X   Instruction       Interpretation
07:9474   8   8   LDX $01
07:9476   8   8   JMP ($9479,X)     ; Dispatch on mode.
```

### 05:A2D2

Pilot entry

```asm
; Source    M   X   Instruction       Interpretation
05:A2D2   8   8   LDX $0B
05:A2D4   8   8   JMP ($A2D7,X)     ; Parameter zero selects the vehicle-linked pilot, two the main fight.
```

### 05:AB30

Armor entry

```asm
; Source    M   X   Instruction       Interpretation
05:AB30   8   8   LDX $01
05:AB32   8   8   JMP ($AB35,X)     ; Select by armor mode.
```

### 05:B00E

Armor becomes pilot

```asm
; Source    M   X   Instruction       Interpretation
05:B00E   8   8   LDA #$61
05:B010   8   8   STA $0A           ; Replace the actor ID in place.
05:B012   8   8   LDA #$80
05:B014   8   8   TRB $1F5F
05:B017   8   8   LDA #$02
05:B019   8   8   STA $0B           ; Request pilot parameter two and reset both actions.
05:B01B   8   8   STZ $01
05:B01D   8   8   STZ $02
05:B01F   8   8   STZ $03
05:B021   8   8   STZ $1F54
```

### 07:975C

Vehicle constructors

```asm
; Source    M   X   Instruction       Interpretation
07:975C   8   8   REP #$10
07:975E   8  16   JSL $02D8A7       ; Attempt a distinct enemy slot.
07:9762   8  16   BNE $07:9775
07:9764   8  16   INC $0000,X
07:9767   8  16   LDA #$61
07:9769   8  16   STA $000A,X       ; Store pilot ID $61.
07:976C   8  16   STZ $000B,X
07:976F   8  16   REP #$20
07:9771  16  16   TDC
07:9772  16  16   STA $003C,X       ; Link pilot to the current vehicle.
07:9775  16  16   SEP #$30
07:9777   8   8   RTS
```

### 07:9778

Vehicle constructors

```asm
; Source    M   X   Instruction       Interpretation
07:9778   8   8   REP #$10
07:977A   8  16   JSL $02D8DE       ; Search for a projectile instead.
07:977E   8  16   BNE $07:979C      ; Stop on failure.
07:9780   8  16   INC $0000,X
07:9783   8  16   LDA #$2B
07:9785   8  16   STA $000A,X       ; Activate selector $2B.
07:9788   8  16   STZ $000B,X       ; Select the punch.
07:978B   8  16   LDA $11
07:978D   8  16   STA $0011,X
07:9790   8  16   REP #$20
07:9792  16  16   LDA $05
07:9794  16  16   STA $0005,X       ; Copy current integer X and Y without an owner link.
07:9797  16  16   LDA $08
07:9799  16  16   STA $0008,X
07:979C  16  16   SEP #$30
07:979E   8   8   RTS
```

### 07:9693

Vehicle punch request

```asm
; Source    M   X   Instruction       Interpretation
07:9693   8   8   LDA $35
07:9695   8   8   BNE $07:969C
07:9697   8   8   INC $35           ; Consume the attempt before the search.
07:9699   8   8   JSR $9778         ; Request the punch.
```

### 05:A61A

Pilot jumping shot

```asm
; Source    M   X   Instruction       Interpretation
05:A61A   8   8   LDA $0F
05:A61C   8   8   BPL $05:A631      ; Wait for a negative marker.
05:A61E   8   8   LDA #$06
05:A620   8   8   STA $03
05:A622   8   8   JSR $AA77         ; Request fire after writing phase six.
05:A625   8   8   LDA #$04
05:A627   8   8   JSL $04B967
05:A62B   8   8   LDA #$58
05:A62D   8   8   JSL $01802B
05:A631   8   8   RTS
```

### 05:A6A7

Pilot burst

```asm
; Source    M   X   Instruction       Interpretation
05:A6A7   8   8   LDA $3B
05:A6A9   8   8   BNE $05:A6BF
05:A6AB   8   8   LDA $0F
05:A6AD   8   8   BIT #$40          ; Require bit six.
05:A6AF   8   8   BEQ $05:A6BF
05:A6B1   8   8   INC $3B           ; Latch before the bullet request.
05:A6B3   8   8   JSR $AA89         ; Try an aimed bullet.
05:A6B6   8   8   JSR $AA37
05:A6B9   8   8   LDA #$70
05:A6BB   8   8   JSL $01802B
```

### 05:A783

Pilot snare

```asm
; Source    M   X   Instruction       Interpretation
05:A783   8   8   LDA $3B
05:A785   8   8   BNE $05:A798
05:A787   8   8   LDA $0F
05:A789   8   8   BIT #$40          ; Require bit six.
05:A78B   8   8   BEQ $05:A798
05:A78D   8   8   INC $3B           ; Latch before the request.
05:A78F   8   8   JSR $AA9B         ; Try a snare seed.
05:A792   8   8   LDA #$5A
05:A794   8   8   JSL $01802B
```

### 05:AA77

Pilot constructors

```asm
; Source    M   X   Instruction       Interpretation
05:AA77   8   8   REP #$10
05:AA79   8  16   JSL $02D8DE       ; Search once for fire.
05:AA7D   8  16   BNE $05:AAAB
05:AA7F   8  16   JSR $AAAE         ; Apply the common setup before writing subtype two.
05:AA82   8  16   LDA #$02
05:AA84   8  16   STA $000B,X
05:AA87   8  16   BRA $05:AAAB
```

### 05:AA89

Pilot constructors

```asm
; Source    M   X   Instruction       Interpretation
05:AA89   8  16   REP #$10
05:AA8B   8  16   JSL $02D8DE       ; Search once for a bullet.
05:AA8F   8  16   BNE $05:AAAB
05:AA91   8  16   JSR $AAAE         ; Apply the common setup before writing subtype four.
05:AA94   8  16   LDA #$04
05:AA96   8  16   STA $000B,X
05:AA99   8  16   BRA $05:AAAB
```

### 05:AA9B

Pilot constructors

```asm
; Source    M   X   Instruction       Interpretation
05:AA9B   8  16   REP #$10
05:AA9D   8  16   JSL $02D8DE       ; Search once for a snare.
05:AAA1   8  16   BNE $05:AAAB
05:AAA3   8  16   JSR $AAAE         ; Apply the common setup before writing subtype six.
05:AAA6   8  16   LDA #$06
05:AAA8   8  16   STA $000B,X
```

### 05:AAAB

Constructor exit and setup

```asm
; Source    M   X   Instruction       Interpretation
05:AAAB   8  16   SEP #$30          ; Normalize widths even when the search failed.
05:AAAD   8   8   RTS
```

### 05:AAAE

Common pilot setup

```asm
; Source    M   X   Instruction       Interpretation
05:AAAE   8  16   REP #$10          ; Set up the reserved slot.
05:AAB0   8  16   INC $0000,X
05:AAB3   8  16   LDA #$2B
05:AAB5   8  16   STA $000A,X       ; Store ID $2B.
05:AAB8   8  16   LDA $16
05:AABA   8  16   INC A
05:AABB   8  16   STA $0016,X       ; Copy the next script group.
05:AABE   8  16   LDA $11
05:AAC0   8  16   ORA $38
05:AAC2   8  16   CLC
05:AAC3   8  16   ADC #$02
05:AAC5   8  16   STA $0011,X       ; Combine the flags and add two.
05:AAC8   8  16   REP #$20
05:AACA  16  16   TDC
05:AACB  16  16   STA $003C,X       ; Store the pilot direct page as the owner.
05:AACE  16  16   SEP #$20
05:AAD0   8  16   RTS
```

### 05:A705

Pilot response

```asm
; Source    M   X   Instruction       Interpretation
05:A705   8   8   LDA $1FAE
05:A708   8   8   CMP #$09
05:A70A   8   8   BEQ $05:A71A      ; Stage nine bypasses the latch.
05:A70C   8   8   LDA $7FCD91       ; Read the snare capture latch.
05:A710   8   8   BEQ $05:A71A
05:A712   8   8   LDA #$08
05:A714   8   8   STA $02           ; A nonzero result starts action eight.
05:A716   8   8   STZ $03
05:A718   8   8   BRA $05:A726
```

### 05:A71A

Pilot response

```asm
; Source    M   X   Instruction       Interpretation
05:A71A   8   8   STZ $36
05:A71C   8   8   STZ $03
05:A71E   8   8   LDA #$04
05:A720   8   8   STA $02
05:A722   8   8   LDA #$1E
05:A724   8   8   STA $39           ; The other branch sets a 30-count delay.
05:A726   8   8   LDA #$00
05:A728   8   8   JSL $04B967
05:A72C   8   8   RTS
```

### 39:AE36

Subtype selection

```asm
; Source    M   X   Instruction       Interpretation
39:AE36   8   8   LDX $0B           ; Raw byte offsets 0, 2, 4 and 6.
39:AE38   8   8   JMP ($AE3B,X)     ; Select a mode dispatcher.
```

### 39:AE43

Punch modes

```asm
; Source    M   X   Instruction       Interpretation
39:AE43   8   8   LDX $01
39:AE45   8   8   JMP ($AE48,X)     ; Five entries. Only the other roles insert a cleanup word.
```

### 39:AE52

Shared reactions

```asm
; Source    M   X   Instruction       Interpretation
39:AE52   8   8   LDA $33
39:AE54   8   8   BMI $39:AE5F      ; Negative status skips the timer.
39:AE56   8   8   DEC $30           ; Decrement before testing. Zero at entry wraps.
39:AE58   8   8   BEQ $39:AE5F
39:AE5A   8   8   LDX $0B
39:AE5C   8   8   JMP ($AE72,X)     ; A nonzero result resumes the role.
```

### 39:AE5F

Otherwise enter the reaction service.

```asm
; Source    M   X   Instruction       Interpretation
39:AE5F   8   8   JML $02DB3F       ; Otherwise enter the reaction service.
```

### 39:AE63

Shared reactions

```asm
; Source    M   X   Instruction       Interpretation
39:AE63   8   8   LDA #$02
39:AE65   8   8   STA $01           ; Restore mode two.
39:AE67   8   8   LDX $0B
39:AE69   8   8   JMP ($AE72,X)     ; Resume the active role.
```

### 39:AE6C

Run status handling before resuming by subtype.

```asm
; Source    M   X   Instruction       Interpretation
39:AE6C   8   8   JSL $02DDFE       ; Run status handling before resuming by subtype.
39:AE70   8   8   BRA $39:AE67
```

### 39:AE7A

Punch initialization

```asm
; Source    M   X   Instruction       Interpretation
39:AE7A   8   8   LDA #$02
39:AE7C   8   8   STA $01
39:AE7E   8   8   LDA #$EA
39:AE80   8   8   STA $20           ; Install the low byte of $F2EA.
39:AE82   8   8   LDA #$F2
39:AE84   8   8   STA $21           ; Complete the contact profile.
39:AE86   8   8   LDA #$04
39:AE88   8   8   STA $26           ; Set both contact value and health to four.
39:AE8A   8   8   STA $27
39:AE8C   8   8   LDA #$02
39:AE8E   8   8   STA $28
39:AE90   8   8   LDA #$0A
39:AE92   8   8   STA $39           ; Allow ten counted contacts.
39:AE94   8   8   STZ $3A
39:AE96   8   8   RTL
```

### 39:AE97

Punch initialization

```asm
; Source    M   X   Instruction       Interpretation
39:AE97   8   8   LDX $02
39:AE99   8   8   JMP ($AE9C,X)     ; Three phase words select probe, wait or immediate contact.
```

### 39:AEA2

Punch phases

```asm
; Source    M   X   Instruction       Interpretation
39:AEA2   8   8   LDY #$C4          ; Default offset -60.
39:AEA4   8   8   LDA $11
39:AEA6   8   8   BIT #$40
39:AEA8   8   8   BEQ $39:AEAC
39:AEAA   8   8   LDY #$3C          ; Facing bit six selects +60.
39:AEAC   8   8   STY $29           ; Write the material probe offset.
39:AEAE   8   8   STZ $2A
39:AEB0   8   8   JSL $04BE4F       ; Read material at the displaced point.
39:AEB4   8   8   BIT #$03
39:AEB6   8   8   BEQ $39:AED7      ; Zero low bits go straight to contact.
39:AEB8   8   8   LDA $0A03
39:AEBB   8   8   BIT #$03
39:AEBD   8   8   BEQ $39:AEC9      ; The player contact bits distinguish a wait from continuing contact.
39:AEBF   8   8   LDA #$02
39:AEC1   8   8   STA $02           ; Phase two waits next visit.
39:AEC3   8   8   JSL $04D1CA       ; Request player capture.
39:AEC7   8   8   BRA $39:AECD
```

### 39:AEC9

Punch phases

```asm
; Source    M   X   Instruction       Interpretation
39:AEC9   8   8   LDA #$04
39:AECB   8   8   STA $02           ; Phase four skips future material tests.
39:AECD   8   8   LDA #$08
39:AECF   8   8   LDX #$02
39:AED1   8   8   LDY #$01
39:AED3   8   8   JSL $04D577       ; Issue the common shake request on either material-hit route.
39:AED7   8   8   LDA #$81
39:AED9   8   8   STA $0E           ; Force eligibility for both contact services.
39:AEDB   8   8   JSL $04CB31       ; Check player or vehicle first.
39:AEDF   8   8   JSL $04CB74       ; Then process a weapon.
39:AEE3   8   8   STZ $0E           ; Clear the temporary submission byte.
39:AEE5   8   8   DEC $39           ; Decrement on the deciding visit as well.
39:AEE7   8   8   BEQ $39:AEEA
39:AEE9   8   8   RTL
```

### 39:AEEA

Release when this counter expires.

```asm
; Source    M   X   Instruction       Interpretation
39:AEEA   8   8   JML $02D933       ; Release when this counter expires.
```

### 39:AEEE

Wait on player Y low byte without decrementing.

```asm
; Source    M   X   Instruction       Interpretation
39:AEEE   8   8   LDA $09E0         ; Wait on player Y low byte without decrementing.
39:AEF1   8   8   CMP #$90
39:AEF3   8   8   BCC $39:AEFF      ; Values below $90 keep waiting.
39:AEF5   8   8   LDA #$04
39:AEF7   8   8   STA $02
39:AEF9   8   8   JSL $04D1EF       ; Request release before retiring.
39:AEFD   8   8   BRA $39:AEEA
```

### 39:AEFF

Return in the waiting phase.

```asm
; Source    M   X   Instruction       Interpretation
39:AEFF   8   8   RTL               ; Return in the waiting phase.
```

### 39:AF00

Flame modes

```asm
; Source    M   X   Instruction       Interpretation
39:AF00   8   8   LDX $01
39:AF02   8   8   JMP ($AF05,X)     ; Six words include cleanup at offset four.
```

### 39:AF11

Flame initialization and active wrapper

```asm
; Source    M   X   Instruction       Interpretation
39:AF11   8   8   REP #$10
39:AF13   8  16   LDX $3C           ; Read the pilot pointer.
39:AF15   8  16   LDA $11
39:AF17   8  16   BIT #$40
39:AF19   8  16   REP #$20
39:AF1B  16  16   BEQ $39:AF22
39:AF1D  16  16   LDA #$FFFC        ; Facing set places the shot four pixels left of its owner.
39:AF20  16  16   BRA $39:AF25
```

### 39:AF22

Otherwise add four.

```asm
; Source    M   X   Instruction       Interpretation
39:AF22  16  16   LDA #$0004        ; Otherwise add four.
39:AF25  16  16   CLC
39:AF26  16  16   ADC $0005,X       ; Add the signed offset to owner X.
39:AF29  16  16   STA $05
39:AF2B  16  16   LDA $0008,X
39:AF2E  16  16   CLC
39:AF2F  16  16   ADC #$0010        ; Add sixteen to owner Y.
39:AF32  16  16   STA $08
39:AF34  16  16   LDA #$F2F4
39:AF37  16  16   STA $20           ; Set profile $F2F4.
39:AF39  16  16   LDA #$FD00
39:AF3C  16  16   STA $1C           ; Start three pixels downward per visit.
39:AF3E  16  16   STZ $1A
39:AF40  16  16   SEP #$30
39:AF42   8   8   LDA #$06
39:AF44   8   8   STA $12
39:AF46   8   8   LDA #$02
39:AF48   8   8   STA $28
39:AF4A   8   8   LDA #$04
39:AF4C   8   8   STA $26
39:AF4E   8   8   STA $27
39:AF50   8   8   STZ $18
39:AF52   8   8   LDA #$02
39:AF54   8   8   STA $01           ; Select active mode.
39:AF56   8   8   LDA #$00
39:AF58   8   8   JML $04B967       ; Install script zero.
```

### 39:AF5C

Read published boss mode.

```asm
; Source    M   X   Instruction       Interpretation
39:AF5C   8   8   LDA $1F54         ; Read published boss mode.
39:AF5F   8   8   CMP #$04
39:AF61   8   8   BNE $39:AF66
39:AF63   8   8   STA $01           ; Defeat requests cleanup immediately, before movement.
39:AF65   8   8   RTL
```

### 39:AF66

Flame initialization and active wrapper

```asm
; Source    M   X   Instruction       Interpretation
39:AF66   8   8   LDX $02
39:AF68   8   8   JSR ($AF77,X)     ; Invoke one of four phase bodies.
39:AF6B   8   8   JSL $04CB31       ; Resolve contact after the selected phase.
39:AF6F   8   8   JSL $02D636       ; Submit before advancing the script.
39:AF73   8   8   JML $04B94A
```

### 39:AF7F

Flame descent, launch and wall turn

```asm
; Source    M   X   Instruction       Interpretation
39:AF7F   8   8   JSL $02D812       ; Move vertically.
39:AF83   8   8   JSL $04C0F7       ; Check actual terrain.
39:AF87   8   8   LDA $2B
39:AF89   8   8   BIT #$04          ; Bit two marks floor contact.
39:AF8B   8   8   BEQ $39:AFA8
39:AF8D   8   8   JSL $02E13F       ; Turn toward the player.
39:AF91   8   8   STZ $1D           ; Clear vertical speed high.
39:AF93   8   8   LDA #$02
39:AF95   8   8   STA $02
39:AF97   8   8   REP #$21
39:AF99  16   8   LDA $08
39:AF9B  16   8   ADC #$FFEE        ; Subtract 18 from the resolved Y.
39:AF9E  16   8   STA $08
39:AFA0  16   8   SEP #$20
39:AFA2   8   8   LDA #$01
39:AFA4   8   8   JSL $04B967       ; Start the ground transition script.
39:AFA8   8   8   RTS
```

### 39:AFA9

Flame descent, launch and wall turn

```asm
; Source    M   X   Instruction       Interpretation
39:AFA9   8   8   LDA $0F
39:AFAB   8   8   BPL $39:AFEE      ; Wait for a negative marker.
39:AFAD   8   8   LDA $1FAE         ; Select speed from the stage byte.
39:AFB0   8   8   CMP #$09
39:AFB2   8   8   REP #$20
39:AFB4  16   8   BNE $39:AFBB
39:AFB6  16   8   LDA #$0200        ; Stage nine uses 512 subpixels.
39:AFB9  16   8   BRA $39:AFBE
```

### 39:AFBB

Other stages use 1024.

```asm
; Source    M   X   Instruction       Interpretation
39:AFBB  16   8   LDA #$0400        ; Other stages use 1024.
39:AFBE  16   8   STA $1A
39:AFC0  16   8   LDA $05
39:AFC2  16   8   STA $34           ; Save initial trail X.
39:AFC4  16   8   SEP #$20
39:AFC6   8   8   JSL $02E13F       ; Choose direction again at launch.
39:AFCA   8   8   LDA $11
39:AFCC   8   8   BIT #$40
39:AFCE   8   8   BNE $39:AFDC
39:AFD0   8   8   REP #$20
39:AFD2  16   8   LDA $1A
39:AFD4  16   8   EOR #$FFFF
39:AFD7  16   8   INC A
39:AFD8  16   8   STA $1A           ; Negate speed only for a clear facing bit.
39:AFDA  16   8   SEP #$20
39:AFDC   8   8   LDA #$04
39:AFDE   8   8   STA $02
39:AFE0   8   8   LDA #$FE
39:AFE2   8   8   STA $20           ; Change the profile to $F2FE.
39:AFE4   8   8   LDA #$F2
39:AFE6   8   8   STA $21
39:AFE8   8   8   LDA #$02
39:AFEA   8   8   JSL $04B967       ; Start horizontal script two without moving here.
39:AFEE   8   8   RTS
```

### 39:AFEF

Move horizontally before wall and distance checks.

```asm
; Source    M   X   Instruction       Interpretation
39:AFEF   8   8   JSL $02D7F3       ; Move horizontally before wall and distance checks.
39:AFF3   8   8   JSL $04C0F7
39:AFF7   8   8   LDA $2B
39:AFF9   8   8   BIT #$03          ; Either low contact bit suppresses trail creation this visit.
39:AFFB   8   8   BEQ $39:B01D
39:AFFD   8   8   LDA #$03
39:AFFF   8   8   JSL $04B967       ; Select upward script three.
39:B003   8   8   LDA #$06
39:B005   8   8   STA $02           ; Phase six starts on the next dispatch.
39:B007   8   8   REP #$20
39:B009  16   8   LDA #$F308
39:B00C  16   8   STA $20           ; Set vertical profile $F308.
39:B00E  16   8   LDA $1A
39:B010  16   8   BPL $39:B016
39:B012  16   8   EOR #$FFFF
39:B015  16   8   INC A
39:B016  16   8   STA $1C           ; Use the magnitude of X speed as upward speed.
39:B018  16   8   STZ $1A           ; Stop horizontal motion.
39:B01A  16   8   SEP #$20
39:B01C   8   8   RTS
```

### 39:B01D

Flame descent, launch and wall turn

```asm
; Source    M   X   Instruction       Interpretation
39:B01D   8   8   REP #$20
39:B01F  16   8   LDA $05
39:B021  16   8   SEC
39:B022  16   8   SBC $34           ; Subtract the last successful anchor X.
39:B024  16   8   BPL $39:B02A
39:B026  16   8   EOR #$FFFF
39:B029  16   8   INC A
39:B02A  16   8   CMP #$0020        ; Compare absolute distance with 32 pixels.
39:B02D  16   8   SEP #$20
39:B02F   8   8   BMI $39:B034
39:B031   8   8   JSR $B035         ; Attempt a trail at or beyond the threshold.
39:B034   8   8   RTS
```

### 39:B035

Trail allocation

```asm
; Source    M   X   Instruction       Interpretation
39:B035   8   8   PHP
39:B036   8   8   REP #$10
39:B038   8  16   JSL $02D859       ; Request a small effect outside the eight-shot pool.
39:B03C   8  16   BNE $39:B079      ; Failure skips anchor replacement.
39:B03E   8  16   INC $0000,X
39:B041   8  16   LDA #$10
39:B043   8  16   STA $000A,X       ; Store small-effect ID $10.
39:B046   8  16   LDA $16
39:B048   8  16   STA $0016,X
39:B04B   8  16   LDA $11
39:B04D   8  16   STA $0011,X
39:B050   8  16   LDA $18
39:B052   8  16   STA $0018,X
39:B055   8  16   LDA #$02
39:B057   8  16   STA $0001,X       ; Bypass its initialization phase.
39:B05A   8  16   STZ $0002,X
39:B05D   8  16   REP #$20
39:B05F  16  16   LDA $34
39:B061  16  16   STA $0005,X       ; Use the previous anchor X.
39:B064  16  16   LDA $08
39:B066  16  16   STA $0008,X       ; Pair it with current Y.
39:B069  16  16   LDA $05
39:B06B  16  16   STA $34           ; Update the anchor only after reservation.
39:B06D  16  16   PHD
39:B06E  16  16   TXA
39:B06F  16  16   TCD               ; Temporarily select the child as direct page.
39:B070  16  16   SEP #$30
39:B072   8   8   LDA #$04
39:B074   8   8   JSL $04B967       ; Select script four on that child.
39:B078   8   8   PLD
39:B079   8   8   PLP               ; Restore flags on either path.
```

### 39:B07A

Trail return and upward flight

```asm
; Source    M   X   Instruction       Interpretation
39:B07A   8   8   RTS               ; Return from the trail helper.
```

### 39:B07B

Apply the saved upward speed.

```asm
; Source    M   X   Instruction       Interpretation
39:B07B   8   8   JSL $02D812       ; Apply the saved upward speed.
39:B07F   8   8   JSL $04C0F7
39:B083   8   8   LDA $2B
39:B085   8   8   BIT #$08          ; Test the ceiling flag.
39:B087   8   8   BEQ $39:B08D
39:B089   8   8   LDA #$04
39:B08B   8   8   STA $01           ; Mark cleanup for a later dispatch.
39:B08D   8   8   RTS
```

### 39:B08E

Release the shot.

```asm
; Source    M   X   Instruction       Interpretation
39:B08E   8   8   JML $02D933       ; Release the shot.
```

### 39:B092

Bullet modes

```asm
; Source    M   X   Instruction       Interpretation
39:B092   8   8   LDX $01
39:B094   8   8   JMP ($B097,X)     ; Dispatch by mode.
```

### 39:B0A3

Bullet origin, launch vector and flight

```asm
; Source    M   X   Instruction       Interpretation
39:B0A3   8   8   REP #$10
39:B0A5   8  16   LDX $3C           ; Read the owner pointer.
39:B0A7   8  16   LDA $11
39:B0A9   8  16   BIT #$40
39:B0AB   8  16   REP #$20
39:B0AD  16  16   BEQ $39:B0B4
39:B0AF  16  16   LDA #$FFF8        ; Choose -8 when facing right.
39:B0B2  16  16   BRA $39:B0B7
```

### 39:B0B4

Otherwise use +8.

```asm
; Source    M   X   Instruction       Interpretation
39:B0B4  16  16   LDA #$0008        ; Otherwise use +8.
39:B0B7  16  16   CLC
39:B0B8  16  16   ADC $0005,X
39:B0BB  16  16   STA $05           ; Set X from the displaced owner.
39:B0BD  16  16   LDA $0008,X
39:B0C0  16  16   SEC
39:B0C1  16  16   SBC #$0008        ; Place Y eight pixels above owner.
39:B0C4  16  16   STA $08
39:B0C6  16  16   LDA #$F2F4
39:B0C9  16  16   STA $20           ; Use the same initial profile as fire.
39:B0CB  16  16   SEP #$30
39:B0CD   8   8   LDA #$06
39:B0CF   8   8   STA $12
39:B0D1   8   8   LDA #$02
39:B0D3   8   8   STA $28
39:B0D5   8   8   LDA #$02
39:B0D7   8   8   STA $26
39:B0D9   8   8   STA $27
39:B0DB   8   8   STZ $18
39:B0DD   8   8   LDA #$02
39:B0DF   8   8   STA $01
39:B0E1   8   8   JSL $04D308       ; Determine the player heading.
39:B0E5   8   8   ASL A
39:B0E6   8   8   ASL A
39:B0E7   8   8   TAY               ; Convert heading to a four-byte offset.
39:B0E8   8   8   REP #$20
39:B0EA  16   8   LDA $E18E,Y       ; Read base X, double it and store.
39:B0ED  16   8   ASL A
39:B0EE  16   8   STA $1A
39:B0F0  16   8   LDA $E190,Y       ; Read base Y, double it and store.
39:B0F3  16   8   ASL A
39:B0F4  16   8   STA $1C
39:B0F6  16   8   SEP #$20
39:B0F8   8   8   LDA #$09
39:B0FA   8   8   JML $04B967       ; Select script nine.
```

### 39:B0FE

Bullet origin, launch vector and flight

```asm
; Source    M   X   Instruction       Interpretation
39:B0FE   8   8   LDA $1F54
39:B101   8   8   CMP #$04
39:B103   8   8   BNE $39:B107
39:B105   8   8   STA $01           ; Boss defeat schedules cleanup but still falls through.
39:B107   8   8   JSL $02D78E       ; Move both coordinates.
39:B10B   8   8   JSL $04CB31       ; Resolve contact before submission.
39:B10F   8   8   JSL $02D636       ; Test the new position for submission.
39:B113   8   8   LDA $0E
39:B115   8   8   BNE $39:B11B
39:B117   8   8   LDA #$04
39:B119   8   8   STA $01           ; A zero submission also schedules cleanup.
39:B11B   8   8   JML $04B94A       ; Advance the script in either case.
```

### 39:B11F

Snare modes

```asm
; Source    M   X   Instruction       Interpretation
39:B11F   8   8   LDX $01
39:B121   8   8   JMP ($B124,X)     ; Select by mode first.
```

### 39:B130

Snare seed and common owner check

```asm
; Source    M   X   Instruction       Interpretation
39:B130   8   8   REP #$10
39:B132   8  16   LDX $3C           ; Use the pilot address.
39:B134   8  16   LDA $11
39:B136   8  16   BIT #$40
39:B138   8  16   BEQ $39:B13F
39:B13A   8  16   JSR $B28D         ; Add 14 horizontally and two vertically.
39:B13D   8  16   BRA $39:B142
```

### 39:B13F

Subtract 14 horizontally and add two vertically.

```asm
; Source    M   X   Instruction       Interpretation
39:B13F   8  16   JSR $B2A4         ; Subtract 14 horizontally and add two vertically.
39:B142   8  16   LDA #$12
39:B144   8  16   STA $20           ; Write only the low byte of the profile word.
39:B146   8  16   SEP #$30
39:B148   8   8   JSL $04D308       ; Compute the initial heading.
39:B14C   8   8   STA $37
39:B14E   8   8   JSR $B2BB         ; Use undoubled components for the seed.
39:B151   8   8   LDA #$06
39:B153   8   8   STA $12
39:B155   8   8   LDA #$02
39:B157   8   8   STA $28
39:B159   8   8   STZ $26           ; Contact value zero.
39:B15B   8   8   LDA #$04
39:B15D   8   8   STA $27           ; Health four.
39:B15F   8   8   STZ $18
39:B161   8   8   LDA #$02
39:B163   8   8   STA $01
39:B165   8   8   STZ $02           ; Seed phase zero.
39:B167   8   8   STZ $3E           ; Clear the low byte of the alternate link only.
39:B169   8   8   LDA #$00
39:B16B   8   8   STA $7FCD91       ; Clear the global capture latch.
39:B16F   8   8   LDA #$05
39:B171   8   8   JML $04B967       ; Start seed script five.
```

### 39:B175

Snare seed and common owner check

```asm
; Source    M   X   Instruction       Interpretation
39:B175   8   8   REP #$30
39:B177  16  16   LDA $3E           ; Read the alternate link as a word.
39:B179  16  16   BNE $39:B182
39:B17B  16  16   LDX $3C           ; A zero word selects the immediate owner.
39:B17D  16  16   LDA $0001,X
39:B180  16  16   BRA $39:B187
```

### 39:B182

A nonzero word selects the original pilot.

```asm
; Source    M   X   Instruction       Interpretation
39:B182  16  16   LDX $3E           ; A nonzero word selects the original pilot.
39:B184  16  16   LDA $0001,X
39:B187  16  16   SEP #$30          ; Narrow A after the mode word read.
39:B189   8   8   CMP #$04
39:B18B   8   8   BNE $39:B190
39:B18D   8   8   STA $01           ; Owner mode four schedules cleanup without submission.
39:B18F   8   8   RTL
```

### 39:B190

Snare seed and common owner check

```asm
; Source    M   X   Instruction       Interpretation
39:B190   8   8   LDX $02
39:B192   8   8   JSR ($B199,X)     ; Dispatch five phases by raw byte offset.
39:B195   8   8   JML $02D636       ; Submit following the phase routine.
```

### 39:B1A3

Snare flight, split, acquisition and attachment

```asm
; Source    M   X   Instruction       Interpretation
39:B1A3   8   8   JSL $04B94A       ; Advance script before moving the seed.
39:B1A7   8   8   JSL $02D78E       ; Apply both velocity words.
39:B1AB   8   8   SEP #$20
39:B1AD   8   8   LDA $0F
39:B1AF   8   8   BPL $39:B1C5      ; Wait for the terminal marker.
39:B1B1   8   8   LDA #$02
39:B1B3   8   8   STA $02
39:B1B5   8   8   STZ $36           ; Start the attempt counter at zero.
39:B1B7   8   8   JSL $04D308       ; Aim again from the current location.
39:B1BB   8   8   SEC
39:B1BC   8   8   SBC #$04          ; Subtract four and wrap negative results by 32.
39:B1BE   8   8   BPL $39:B1C3
39:B1C0   8   8   CLC
39:B1C1   8   8   ADC #$20
39:B1C3   8   8   STA $37
39:B1C5   8   8   RTS
```

### 39:B1C6

Snare flight, split, acquisition and attachment

```asm
; Source    M   X   Instruction       Interpretation
39:B1C6   8   8   LDA $36
39:B1C8   8   8   BEQ $39:B1E1      ; Attempt zero uses that initial heading unchanged.
39:B1CA   8   8   CMP #$05          ; After five attempts, the next visit marks cleanup.
39:B1CC   8   8   BMI $39:B1D3
39:B1CE   8   8   LDA #$04
39:B1D0   8   8   STA $01
39:B1D2   8   8   RTS
```

### 39:B1D3

Read the previous heading.

```asm
; Source    M   X   Instruction       Interpretation
39:B1D3   8   8   LDA $37           ; Read the previous heading.
39:B1D5   8   8   CLC
39:B1D6   8   8   ADC #$02          ; Add two modulo 32 for later attempts.
39:B1D8   8   8   CMP #$20
39:B1DA   8   8   BMI $39:B1DF
39:B1DC   8   8   SEC
39:B1DD   8   8   SBC #$20
39:B1DF   8   8   STA $37
39:B1E1   8   8   JSR $B2CF         ; Compute doubled velocity before searching.
39:B1E4   8   8   JSR $B2E5         ; Try one child.
39:B1E7   8   8   INC $36           ; Consume this attempt even on exhaustion.
39:B1E9   8   8   RTS
```

### 39:B1EA

Snare flight, split, acquisition and attachment

```asm
; Source    M   X   Instruction       Interpretation
39:B1EA   8   8   REP #$20
39:B1EC  16   8   LDA #$F31C
39:B1EF  16   8   STA $20           ; Child phase four installs the full profile $F31C.
39:B1F1  16   8   SEP #$20
39:B1F3   8   8   LDA #$06
39:B1F5   8   8   JSL $04B967       ; Select script six.
39:B1F9   8   8   LDA #$02
39:B1FB   8   8   STA $28
39:B1FD   8   8   STZ $26
39:B1FF   8   8   LDA #$04
39:B201   8   8   STA $27
39:B203   8   8   STZ $18
39:B205   8   8   LDA #$06
39:B207   8   8   STA $12
39:B209   8   8   STA $02           ; Set phase six and return without flight.
39:B20B   8   8   RTS
```

### 39:B20C

Check the previous submission result.

```asm
; Source    M   X   Instruction       Interpretation
39:B20C   8   8   LDA $0E           ; Check the previous submission result.
39:B20E   8   8   BNE $39:B215
39:B210   8   8   LDA #$04
39:B212   8   8   STA $01           ; Schedule removal if already outside.
39:B214   8   8   RTS
```

### 39:B215

Advance the child script.

```asm
; Source    M   X   Instruction       Interpretation
39:B215   8   8   JSL $04B94A       ; Advance the child script.
39:B219   8   8   JSL $02D78E       ; Move before testing player contact.
39:B21D   8   8   LDA $1F54
39:B220   8   8   CMP #$04
39:B222   8   8   BNE $39:B227
39:B224   8   8   STA $01           ; Boss mode four stops this check.
39:B226   8   8   RTS
```

### 39:B227

Snare flight, split, acquisition and attachment

```asm
; Source    M   X   Instruction       Interpretation
39:B227   8   8   LDA $09FF
39:B22A   8   8   BEQ $39:B259      ; Reject zero or negative player status.
39:B22C   8   8   BMI $39:B259
39:B22E   8   8   LDA $0A08
39:B231   8   8   BNE $39:B259      ; Require a clear additional player gate.
39:B233   8   8   JSL $04CB31       ; Test player or vehicle contact.
39:B237   8   8   BEQ $39:B259
39:B239   8   8   LDA $7FCD91       ; Consult the global claim after contact.
39:B23D   8   8   BNE $39:B259
39:B23F   8   8   LDA #$01
39:B241   8   8   STA $7FCD91       ; Only the first eligible child sets the claim.
39:B245   8   8   JSL $04D1CA       ; Request capture.
39:B249   8   8   LDA #$1E
39:B24B   8   8   STA $3A           ; Start a thirty-count window.
39:B24D   8   8   STZ $38           ; No input counted on acquisition.
39:B24F   8   8   LDA #$08
39:B251   8   8   STA $02           ; Phase eight follows the player.
39:B253   8   8   LDA #$07
39:B255   8   8   JSL $04B967       ; Begin the attached script.
39:B259   8   8   RTS
```

### 39:B25A

Snare flight, split, acquisition and attachment

```asm
; Source    M   X   Instruction       Interpretation
39:B25A   8   8   LDA $1F54
39:B25D   8   8   CMP #$04
39:B25F   8   8   BEQ $39:B284      ; Global defeat requests release.
39:B261   8   8   LDA $09FF
39:B264   8   8   BEQ $39:B288      ; A failed player check skips the explicit release call.
39:B266   8   8   BMI $39:B288
39:B268   8   8   LDA $0A08
39:B26B   8   8   BNE $39:B288
39:B26D   8   8   REP #$20
39:B26F  16   8   LDA $09DD
39:B272  16   8   STA $05           ; Copy player X.
39:B274  16   8   LDA $09E0
39:B277  16   8   STA $08           ; Copy player Y.
39:B279  16   8   SEP #$20
39:B27B   8   8   JSL $04B94A
39:B27F   8   8   JSR $B335         ; Check escape after the script step.
39:B282   8   8   BCC $39:B28C      ; Carry clear stays attached.
39:B284   8   8   JSL $04D1EF       ; Ask for player release.
39:B288   8   8   LDA #$04
39:B28A   8   8   STA $01           ; Mark the child for later cleanup.
39:B28C   8   8   RTS
```

### 39:B28D

Seed origin helpers

```asm
; Source    M   X   Instruction       Interpretation
39:B28D   8  16   REP #$20
39:B28F  16  16   LDA #$000E
39:B292  16  16   CLC
39:B293  16  16   ADC $0005,X       ; Add 14 to pilot X.
39:B296  16  16   STA $05
39:B298  16  16   LDA #$0002
39:B29B  16  16   CLC
39:B29C  16  16   ADC $0008,X       ; Add two to pilot Y.
39:B29F  16  16   STA $08
39:B2A1  16  16   SEP #$20
39:B2A3   8  16   RTS
```

### 39:B2A4

Seed origin helpers

```asm
; Source    M   X   Instruction       Interpretation
39:B2A4   8  16   REP #$20
39:B2A6  16  16   LDA #$FFF2
39:B2A9  16  16   CLC
39:B2AA  16  16   ADC $0005,X       ; Add -14 to pilot X.
39:B2AD  16  16   STA $05
39:B2AF  16  16   LDA #$0002
39:B2B2  16  16   CLC
39:B2B3  16  16   ADC $0008,X       ; Add two to pilot Y.
39:B2B6  16  16   STA $08
39:B2B8  16  16   SEP #$20
39:B2BA   8  16   RTS
```

### 39:B2BB

Velocity and splitting

```asm
; Source    M   X   Instruction       Interpretation
39:B2BB   8   8   LDA $37
39:B2BD   8   8   ASL A
39:B2BE   8   8   ASL A
39:B2BF   8   8   TAX               ; Multiply heading by four.
39:B2C0   8   8   REP #$20
39:B2C2  16   8   LDA $E18E,X       ; Load unscaled seed X.
39:B2C5  16   8   STA $1A
39:B2C7  16   8   LDA $E190,X       ; Load unscaled seed Y.
39:B2CA  16   8   STA $1C
39:B2CC  16   8   SEP #$20
39:B2CE   8   8   RTS
```

### 39:B2CF

Same heading layout for children.

```asm
; Source    M   X   Instruction       Interpretation
39:B2CF   8   8   LDA $37           ; Same heading layout for children.
39:B2D1   8   8   ASL A
39:B2D2   8   8   ASL A
39:B2D3   8   8   TAX
39:B2D4   8   8   REP #$20
39:B2D6  16   8   LDA $E18E,X       ; Double child X.
39:B2D9  16   8   ASL A
39:B2DA  16   8   STA $1A
39:B2DC  16   8   LDA $E190,X       ; Double child Y.
39:B2DF  16   8   ASL A
39:B2E0  16   8   STA $1C
39:B2E2  16   8   SEP #$20
39:B2E4   8   8   RTS
```

### 39:B2E5

Velocity and splitting

```asm
; Source    M   X   Instruction       Interpretation
39:B2E5   8   8   REP #$10
39:B2E7   8  16   JSL $02D8DE       ; Search the same pool containing the seed.
39:B2EB   8  16   BNE $39:B334      ; Exhaustion skips normalization at $B332. INC direct page in the caller still uses byte A.
39:B2ED   8  16   INC $0000,X       ; Activate a free slot.
39:B2F0   8  16   LDA #$2B
39:B2F2   8  16   STA $000A,X       ; Select $2B again.
39:B2F5   8  16   LDA $16
39:B2F7   8  16   STA $0016,X
39:B2FA   8  16   LDA $11
39:B2FC   8  16   STA $0011,X
39:B2FF   8  16   LDA #$02
39:B301   8  16   STA $0001,X       ; Enter mode two directly.
39:B304   8  16   LDA #$04
39:B306   8  16   STA $0002,X       ; Set phase four for the next child visit.
39:B309   8  16   LDA #$06
39:B30B   8  16   STA $000B,X       ; Preserve subtype six.
39:B30E   8  16   LDA $37
39:B310   8  16   STA $0037,X       ; Copy launch heading.
39:B313   8  16   REP #$20
39:B315  16  16   LDA $3C
39:B317  16  16   STA $003E,X       ; Link to the original pilot.
39:B31A  16  16   TDC
39:B31B  16  16   STA $003C,X       ; Link to the immediate seed.
39:B31E  16  16   LDA $1A
39:B320  16  16   STA $001A,X       ; Copy signed X velocity.
39:B323  16  16   LDA $1C
39:B325  16  16   STA $001C,X       ; Copy signed Y velocity.
39:B328  16  16   LDA $05
39:B32A  16  16   STA $0005,X       ; Copy integer X.
39:B32D  16  16   LDA $08
39:B32F  16  16   STA $0008,X       ; Copy integer Y.
39:B332  16  16   SEP #$30
39:B334   8   8   RTS               ; Return with word X on failure, byte X on success.
```

### 39:B335

Escape window

```asm
; Source    M   X   Instruction       Interpretation
39:B335   8   8   LDA $00AC         ; Read the first input byte.
39:B338   8   8   ORA $00AD         ; OR the second byte, counting simultaneous bits only once.
39:B33B   8   8   BEQ $39:B33F
39:B33D   8   8   INC $38           ; Increment once for a nonzero sample.
39:B33F   8   8   DEC $3A           ; Consume a tick even if input is zero.
39:B341   8   8   BNE $39:B34F
39:B343   8   8   LDA $38
39:B345   8   8   CMP #$08          ; Compare the accumulated count with eight only at expiry.
39:B347   8   8   BPL $39:B351
39:B349   8   8   LDA #$1E
39:B34B   8   8   STA $3A           ; Insufficient input restarts the window.
39:B34D   8   8   STZ $38
39:B34F   8   8   CLC               ; Carry clear retains capture.
39:B350   8   8   RTS
```

### 39:B351

Carry set requests release.

```asm
; Source    M   X   Instruction       Interpretation
39:B351   8   8   SEC               ; Carry set requests release.
39:B352   8   8   RTS
```

### 02:E13F

Launch facing

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Subtract current X from the player integer X.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; A zero difference follows the positive path.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Clear bit six on negative difference.
02:E150   8   8   BRA $02:E156
```

### 02:E152

Launch facing

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set it otherwise.
02:E156   8   8   PLP               ; Restore flags.
```

### 02:E157

Return

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; Caller may now reflect speed.
```

### 02:D812

Vertical movement

```asm
; Source    M   X   Instruction       Interpretation
02:D812   8   8   PHP
02:D813   8   8   REP #$20
02:D815  16   8   LDA $07
02:D817  16   8   SEC
02:D818  16   8   SBC $1C           ; Subtract signed speed across fraction and low integer Y.
02:D81A  16   8   STA $07
02:D81C  16   8   SEP #$20
02:D81E   8   8   BIT $1D
02:D820   8   8   BMI $02:D82A      ; Negative speeds use sign extension.
02:D822   8   8   LDA $09
02:D824   8   8   SBC #$00          ; Propagate borrow into high Y.
02:D826   8   8   STA $09
02:D828   8   8   PLP
```

### 02:D829

Return

```asm
; Source    M   X   Instruction       Interpretation
02:D829   8   8   RTL               ; Return after nonnegative speed.
```

### 02:D82A

Negative velocity

```asm
; Source    M   X   Instruction       Interpretation
02:D82A   8   8   LDA $09
02:D82C   8   8   SBC #$FF          ; Subtract the sign byte and borrow.
02:D82E   8   8   STA $09
02:D830   8   8   PLP
```

### 02:D831

Return

```asm
; Source    M   X   Instruction       Interpretation
02:D831   8   8   RTL               ; Return after upward movement.
```

### 04:CB31

Player or vehicle check

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27           ; Require nonzero health.
04:CB35   8  16   BNE $04:CB3A
04:CB37   8  16   JMP $CBBF         ; Leave through the shared exit.
```

### 04:CB3A

Player or vehicle check

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require submission.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; A vehicle flag can divert the target.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8
04:CB50   8  16   JSL $04CC5C       ; Test the player profile.
04:CB54   8  16   BCC $04:CB6F
04:CB56   8  16   JMP $CD6A
```

### 04:CB59

Vehicle path first checks its activity.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8         ; Vehicle path first checks its activity.
04:CB5C   8  16   BEQ $04:CB6F
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Test the vehicle profile.
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F
```

### 04:CB6F

Return zero for these misses.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Return zero for these misses.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CC5C

Center and extent tests

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Require current profile.
04:CC5F   8  16   BNE $04:CC64
04:CC61   8  16   PLY
04:CC62   8  16   CLC
04:CC63   8  16   RTL
```

### 04:CC64

Also require target profile.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Also require target profile.
04:CC67   8  16   BNE $04:CC6C
04:CC69   8  16   PLY
04:CC6A   8  16   CLC
04:CC6B   8  16   RTL
```

### 04:CC6C

Center and extent tests

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X       ; Save target position in scratch.
04:CC72  16  16   STA $0004
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006
04:CC7B  16  16   LDA $05           ; Save the projectile position separately.
04:CC7D  16  16   STA $000C
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X
04:CC8A   8  16   STA $0008
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009         ; Save current flags into the high byte tested later.
04:CC92   8  16   LDY $0020,X
04:CC95   8  16   LDX $20           ; X points at the current profile.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD
04:CC9C   8  16   LDA $0002,X       ; Add half-widths at offset two.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Add half-heights at offset three.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21          ; Clear carry before the center calculation.
04:CCB4  16  16   LDA $0000,Y       ; Use the target X displacement, sign extended.
04:CCB7  16  16   AND #$00FF
04:CCBA  16  16   BIT #$0080
04:CCBD  16  16   BEQ $04:CCC2
04:CCBF  16  16   ORA #$FF00
04:CCC2  16  16   BIT $07
04:CCC4  16  16   BVC $04:CCCA
04:CCC6  16  16   EOR #$FFFF
04:CCC9  16  16   INC A
04:CCCA  16  16   STA $0A
04:CCCC  16  16   STZ $10
04:CCCE  16  16   LDA $0000,X       ; Read the projectile profile word, then isolate its first byte.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00        ; Sign extend negative X offsets.
04:CCDC  16  16   BIT $08           ; Reflect using bit six of the saved high byte.
04:CCDE  16  16   BVC $04:CCE4
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add to projectile integer X.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A
04:CCEC  16  16   BPL $04:CCF4
04:CCEE  16  16   DEC $10           ; Mark relative direction before taking magnitude.
04:CCF0  16  16   EOR #$FFFF
04:CCF3  16  16   INC A
04:CCF4  16  16   STA $04
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Compare absolute separation with combined widths.
04:CCFB  16  16   INC A
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00
04:CD08  16  16   BCC $04:CD5F      ; Stop on horizontal miss.
04:CD0A  16  16   LDA $0001,Y
04:CD0D  16  16   AND #$00FF
04:CD10  16  16   BIT #$0080
04:CD13  16  16   BEQ $04:CD18
04:CD15  16  16   ORA #$FF00
04:CD18  16  16   BIT $07
04:CD1A  16  16   BPL $04:CD20
04:CD1C  16  16   EOR #$FFFF
04:CD1F  16  16   INC A
04:CD20  16  16   STA $0A
04:CD22  16  16   STZ $10
04:CD24  16  16   LDA $0001,X       ; Use profile byte one for vertical center.
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08
04:CD34  16  16   BPL $04:CD3A
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E           ; Add to projectile Y.
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A
04:CD43  16  16   BPL $04:CD4B
04:CD45  16  16   DEC $10
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Test against combined heights.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02
04:CD5F  16  16   SEP #$20
04:CD61   8  16   PLD
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; Return the intersection in carry.
```

### 04:BE4F

Material wrapper

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Enter the direct-page probe.
04:BE52   8   8   RTL
```

### 04:BE53

Material wrapper

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8   8   PHD
04:BE54   8   8   PHX
04:BE55   8   8   PHP
04:BE56   8   8   REP #$30
04:BE58  16  16   TDC
04:BE59  16  16   TAX               ; Use the projectile base as a word index.
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD
04:BE5E  16  16   SEP #$20
04:BE60   8  16   BRA $04:BE69      ; Jump into coordinate calculation.
```

### 04:BE69

Probe coordinates

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01
04:BE6B   8  16   LDA $29,X         ; Sign extend the probe displacement at +$29.
04:BE6D   8  16   BPL $04:BE71
04:BE6F   8  16   DEC $01
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X         ; Add to the low X byte.
04:BE74   8  16   STA $00
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01           ; Include carry and sign in high X.
04:BE7A   8  16   STA $01
04:BE7C   8  16   STZ $03
04:BE7E   8  16   LDA $2A,X         ; Read the independent Y offset.
04:BE80   8  16   BPL $04:BE84
04:BE82   8  16   DEC $03
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X         ; Add to projectile Y.
04:BE87   8  16   STA $02
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03
04:BE91   8  16   STA $03
```

### 02:D636

Submission window

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X from current X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Biased X must be below 320.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Biased Y must be below 288.
02:D654  16   8   BCC $02:D65B
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Zero means outside the submission window.
02:D65A   8   8   RTL
```

### 02:D65B

Submission window

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark eligible before list indexing.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Select by list offset.
```

### 04:D308

Prepare heading

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Copy the current object's integer position.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002
04:D315  16   8   LDA $09DD         ; Read player X.
04:D318  16   8   STA $0004
04:D31B  16   8   LDA $09E0         ; Read player Y.
04:D31E  16   8   STA $0006
04:D321  16   8   BRA $04:D326      ; Continue with word A.
```

### 04:D326

Quantize heading

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10
04:D328  16   8   PHD
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Use scratch direct page zero.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Compute horizontal difference.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Negative X adds 32 to a table index.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Invert screen Y for the vertical difference.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Negative signed Y adds 16.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A
04:D364  16   8   PLA
04:D365  16   8   STA $08
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; Swapping magnitudes adds eight.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A             ; Scale the smaller magnitude by eight.
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C
04:D379  16   8   LDY #$04          ; Allow up to four index increments.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A
04:D388  16   8   INX
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B
04:D38C  16   8   PLD
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Return the heading byte from the octant table.
04:D392   8   8   PLP               ; Restore caller widths.
```

### 04:D393

Heading return

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; Return a heading, not a velocity.
```

## Sources

- `docs/bosses/encounters/X3-VileMkII.md`
- `docs/bosses/encounters/X3-VileFortress.md`
- `docs/parity/native-dispatch/x3.md`
- `XSharp.Bosses.X3/VileMkIIShot.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Bosses.X3/X3BossProjectiles.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Tests/VileMkIITests.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`

## Open questions

- Static evidence from the supplied USA image. The reviewed span beginning $39:AE36 matches the local test fingerprint for $51E bytes. The last byte of that fingerprint belongs to the following routine. No replay confirmed contact, actual stage transitions, reused slots, camera timing or the order of competing captures.
- The original snare writes only the low bytes at +$20 and +$3E during initialization. A stale high byte can change the descriptor or the link used by the next visit. The allocator and cleanup shown here do not guarantee zero. A live stale pointer is unproven.
- The material probe, first profile and host box describe different tests. A forensically exact collision comparison would also need the target profile and current flags. Terrain calls, general status handlers and the input producer remain separate services. The input counter tests $00AC OR $00AD without identifying individual keys.
