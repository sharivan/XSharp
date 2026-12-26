# X1 — Hoganmer shield loss and five-link spike ball

X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The X1 catalog, legacy loader and two linked child dispatches support the Hoganmer identification for enemy $01 at $83AE81. All 18 type 3 placements match the local event stream and packages. Stage in hex, then decimal index and (X,Y) are 02 41 (4252,523), 04 74 (6186,706), 75 (6411,594), 79 (6697,546), 85 (7179,546), 05 19 (737,1136), 20 (737,1392), 21 (763,1648), 07 2 (72,5433), 3 (72,5659), 09 58 (3436,1436), 67 (3744,1436), 75 (3952,636), 78 (3952,1372), 86 (4016,828), 88 (4016,1132), 0A 63 (4727,244), 64 (4737,372). Only the four stage 04 rows have subtype $80. All others have zero. Guard initially tests overlap after three eligible decrements and refreshes facing every 60. Shield failure or loss enables an eight-count jump-or-attack decision. The ball launches 20 pixels to the side, requires five separate links and returns a completion signal after fixed movement counts. A partial chain allocation is rolled back. The matching event records in tuple order are $8588FC, $859103, $85910B, $85912B, $85915B, $859238, $85923F, $859246, $8597C6, $8597CD, $859EA8, $859EED, $859F29, $859F3E, $859F78, $859F86, $85A250 and $85A258. The five detached type 1 links use only six adjacent 8.8 words, $86:DBC8..DBD3 (file $035BC8..035BD3). The pointer displacements 8, 6, 4, 2, 0 copied to +$0B are also byte indices. Each vertical launch word except the last by address doubles as another link’s horizontal magnitude. Word BIT uses +$11.6 and negates X when clear, the reverse of the shield pieces in x1-pool-f3cf-04. test_x1_effect_tables enters $81:A96F with D=$1428. On 0..4 available small slots it verifies Z set and cleared activity with stale IDs and backlinks. Five slots give Z clear. After one attached pass and $81:A8F6, all five start at substate zero in phase four, then take the launch path in the next pass. A failed odd-counter visibility check now frees immediately before movement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $01 slot, $0E68 plus 64 times index | +$01 | 1 | Even body phase offsets. Zero initializes, two dispatches actions and four destroys. | `83:AE81`, `83:AE83`, `83:AEED` |
| Enemy $01 slot, $0E68 plus 64 times index | +$02 | 1 | Action offset. Zero guards, two falls, four attacks, six jumps and eight handles shield loss. | `83:AEA7`, `83:AED0`, `83:B0B8`, `83:B0BF`, `83:B0C6`, `83:B0CD`, `83:B0D4` |
| Enemy $01 slot, $0E68 plus 64 times index | +$03 | 1 | Per-action substate. Guard and the unshielded delay use a Boolean latch. Other actions use even table offsets. | `83:AF08`, `83:AF70`, `83:AF9B`, `83:B01E`, `83:B079`, `83:B0C8` |
| Enemy $01 slot, $0E68 plus 64 times index | +$0B | 1 | Original subtype byte, overwritten by four on the lethal transition. | `83:AEEF` |
| Enemy $01 slot, $0E68 plus 64 times index | +$0F | 1 | Sequence flags. Bit zero gates release and the temporary recovery contact. Bit seven ends recovery. | `83:AFB9`, `83:AFBB`, `83:AFF4`, `83:AFFF` |
| Enemy $01 slot, $0E68 plus 64 times index | +$1A | 4 | Signed 8.8 velocity words. Jump horizontal magnitude $0150, upward speed $0507. Descent initialization clears the vertical word. | `83:AF82`, `83:AF84`, `83:B049`, `83:B04E` |
| Enemy $01 slot, $0E68 plus 64 times index | +$20 | 2 | Collision record in DBR $86. Normally $C423. Substitute $C41B for attack checks, $C41F during release and $C417 during recovery. | `83:AEB2`, `83:AF43`, `83:AF52`, `83:AFD1`, `83:AFDC`, `83:B008`, `83:B015`, `83:B095` |
| Enemy $01 slot, $0E68 plus 64 times index | +$26 | 1 | Body contact damage three. | `83:AE9F` |
| Enemy $01 slot, $0E68 plus 64 times index | +$27 | 1 | Health eight, tested with mask $7F after an incoming hit. | `83:AE9B`, `83:AEE5`, `83:AEE7` |
| Enemy $01 slot, $0E68 plus 64 times index | +$2B | 1 | Contact bits. Mask $04 checks floor and $08 checks ceiling. | `83:AF8D`, `83:AF8F`, `83:B059`, `83:B05B` |
| Enemy $01 slot, $0E68 plus 64 times index | +$33 | 1 | Saved facing. $40 selects right, zero left. The outer controller merges the value into +$11. | `83:AE8A`, `83:AE8C`, `83:AEBF`, `83:AF6B`, `83:B03D`, `83:B129` |
| Enemy $01 slot, $0E68 plus 64 times index | +$34 | 2 | Address of the auxiliary shield record. Zero before allocation and after shield loss. | `83:B0D9`, `83:B0DB`, `83:B100`, `83:AF1D` |
| Enemy $01 slot, $0E68 plus 64 times index | +$36 | 1 | Reused for 60-update guard turning, the eight-count unshielded delay and the completion signal while a ball is in flight. | `83:AF0C`, `83:AF56`, `83:AFC3`, `83:AFCA`, `83:AFE5`, `83:B07D`, `83:B086` |
| Enemy $01 slot, $0E68 plus 64 times index | +$37 | 1 | Nonzero after missing or losing the shield. It redirects guard to the eight-count decision. | `83:AEA9`, `83:AF2E`, `83:B104` |
| Enemy $01 slot, $0E68 plus 64 times index | +$38 | 1 | Attack admission countdown. Initially three. Repeats at one on a miss. Set to 60 after attack recovery. | `83:AEA1`, `83:AF35`, `83:AF39`, `83:AFFA` |
| Enemy $01 slot, $0E68 plus 64 times index | +$39 | 1 | Aim captured at attack start, then copied at the sequence event. | `83:AFB0`, `83:B11C`, `83:B11E` |
| Data bank $86 | $C41B | 4 | Forward probe bytes $D8, $00, $28, $30. The overlap helper combines signed displacement and extents with the player record. | `83:AF40`, `83:AF43`, `83:AF48`, `83:B095` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$01 | 1 | Phase offset. Surviving shield follows the owner phase. A fatal hit selects four independently. | `81:E15B`, `81:E176`, `81:E1C1`, `81:E1F5`, `81:E25B` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$02 | 1 | Local action dispatched before synchronization with the owner. | `81:E1A2`, `81:E1B2` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$03 | 1 | Action-local substate. Reset on a change in owner action. | `81:E1B4`, `81:E1D4`, `81:E23A`, `81:E29A`, `81:E2D2` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$27 | 1 | Eight initial HP. Bits zero through six select survival or destruction. | `81:E186`, `81:E1B8`, `81:E1ED`, `81:E253` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$29 | 2 | Body pointer. The loss path signals +$37 and clears the owner link. | `83:B0FD`, `81:E162`, `81:E1A9`, `81:E2C7`, `81:E2E2`, `81:E2E4`, `81:E2E7`, `81:E2EA` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$2B | 1 | Previous observed owner action. | `81:E178`, `81:E1AE`, `81:E1B6` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$2C | 1 | One-update flash mask ORed into owner flags after dispatch. | `81:E167`, `81:E1A0`, `81:E1EB`, `81:E251` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$2D | 1 | Damage variant latch set to remaining HP below seven. | `81:E17E`, `81:E202`, `81:E22E`, `81:E262`, `81:E2AD` |
| Auxiliary $03 shield, $1628 plus $30 times index | +$2E | 1 | Backup for the byte at +$30 while using the shared hit helper. | `81:E1DB`, `81:E1E5`, `81:E20B`, `81:E241`, `81:E24B`, `81:E26B` |
| Projectile $01, $1428 plus $40 times index | +$01 | 1 | Phase offset, two during flight and four after the owner health check fails. | `81:A799`, `81:A7A7`, `81:A7ED` |
| Projectile $01, $1428 plus $40 times index | +$02 | 1 | Flight or detachment substate. | `81:A7D2`, `81:A7EF`, `81:A80E`, `81:A8A8`, `81:A8BB`, `81:A8EB`, `81:A8F8` |
| Projectile $01, $1428 plus $40 times index | +$03 | 1 | Countdown reloaded with 37, 16, 37. Both movement legs test after decrement. | `81:A882`, `81:A8A2`, `81:A8AC`, `81:A8B5`, `81:A8BF`, `81:A8D6` |
| Projectile $01, $1428 plus $40 times index | +$0B | 1 | Even acceleration selector, plus two for negative launch VX and four for negative launch VY. The increments use word A, with no carry out of the low byte for these values. | `81:A841`, `81:A84D`, `81:A86A`, `81:AB03` |
| Projectile $01, $1428 plus $40 times index | +$1A | 4 | Signed 8.8 velocity pair. Reversal negates current components. Detachment replaces them. | `81:A849`, `81:A866`, `81:A8C9`, `81:A8D1`, `81:A910`, `81:A915` |
| Projectile $01, $1428 plus $40 times index | +$1E | 2 | Unsigned Y and X step bytes respectively. Each magnitude is the doubled launch component divided by 64 and truncated. | `81:A85D`, `81:A87E`, `81:A919`, `81:A91D` |
| Projectile $01, $1428 plus $40 times index | +$29 | 10 | Five 16-bit link addresses. Allocation walks downward. Failed allocation unwinds upward. | `81:A924`, `81:A95A`, `81:A9A8`, `81:A9BA`, `81:AA5A`, `81:AA79`, `81:AA7B`, `81:AA80`, `81:AA82` |
| Projectile $01, $1428 plus $40 times index | +$33 | 2 | Pointer to Hoganmer. Owner health selects detachment. Normal return and failed chain creation both signal owner +$36. | `83:B13C`, `81:A7B5`, `81:A7DD`, `81:A7E4`, `81:A88D`, `81:A8DE` |
| Projectile $01, $1428 plus $40 times index | +$35 | 1 | Captured direction code from body +$39. The release clamp uses the inherited facing flag. | `83:B11E`, `81:A810`, `81:A812` |
| Data bank $86 | $EEB7 | 128 | Pairs of signed velocity components at four-byte strides. The launch clamp selects codes four to twelve or twenty to twenty-eight. | `81:A83E`, `81:A845`, `81:A862` |
| Effect $05 link, $1928 plus $20 times index | +$01 | 1 | Link phase set to four on both normal completion and owner loss. | `81:A928`, `81:A95E`, `81:EF6B`, `81:EF79` |
| Effect $05 link, $1928 plus $20 times index | +$02 | 1 | Loss selects zero to detach. Normal completion selects four for direct retirement. | `81:A92B`, `81:A961`, `81:EF9C`, `81:EFA9` |
| Effect $05 link, $1928 plus $20 times index | +$0B | 1 | Even detached launch index from zero through eight. | `81:A92F`, `81:EFB5` |
| Effect $05 link, $1928 plus $20 times index | +$0C | 2 | Pointer to the active ball used to follow attribute changes. | `81:A9A3`, `81:EF92` |
| Data bank $86 | $DBC8 | 12 | Six speed words supply five adjacent X,Y pairs. Indexed at byte offsets zero, two, four, six and eight. | `81:A92F`, `81:EFBA`, `81:EFC7` |
| Data bank $86 | $D8AF | 4 | Shield contact record with signed displacement (-15,0) and extents (6,16) before the facing transform. | `81:E18C`, `81:E18F` |
| Data bank $86 | $C06A | 4 | Ball contact record with zero displacement and extents (8,8). | `81:A7BC`, `81:A7BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8F5` | `CC F9` | `80` | `80:F9CC` | `80:D55A` | Type 3 directory $80F8F3 plus twice selector $01. |
| `80:F9CD` | `81 AE 83` | encoded | `83:AE81` | `80:F9CC` | Three-byte operand of the Hoganmer bridge. |
| `83:AE8F` | `95 AE` | `83` | `83:AE95` | `83:AE83` | Offset 0 selects initialization. |
| `83:AE91` | `D0 AE` | `83` | `83:AED0` | `83:AE83` | Offset 2 selects active processing. |
| `83:AE93` | `A9 B0` | `83` | `83:B0A9` | `83:AE83` | Offset 4 selects destruction. |
| `83:AEFA` | `04 AF` | `83` | `83:AF04` | `83:AED2` | Offset 0 selects guard. |
| `83:AEFC` | `70 AF` | `83` | `83:AF70` | `83:AED2` | Offset 2 selects descent. |
| `83:AEFE` | `9B AF` | `83` | `83:AF9B` | `83:AED2` | Offset 4 selects attack. |
| `83:AF00` | `1E B0` | `83` | `83:B01E` | `83:AED2` | Offset 6 selects jump. |
| `83:AF02` | `75 B0` | `83` | `83:B075` | `83:AED2` | Offset 8 selects the unshielded delay. |
| `83:AF7A` | `7E AF` | `83` | `83:AF7E` | `83:AF72` | Offset 0 selects initial descent. |
| `83:AF7C` | `8D AF` | `83` | `83:AF8D` | `83:AF72` | Offset 2 selects floor testing. |
| `83:AFA0` | `A8 AF` | `83` | `83:AFA8` | `83:AF9D` | Offset 0 selects aim capture. |
| `83:AFA2` | `B9 AF` | `83` | `83:AFB9` | `83:AF9D` | Offset 2 selects release polling. |
| `83:AFA4` | `E5 AF` | `83` | `83:AFE5` | `83:AF9D` | Offset 4 selects the completion wait. |
| `83:AFA6` | `F4 AF` | `83` | `83:AFF4` | `83:AF9D` | Offset 6 selects recovery. |
| `83:B028` | `2C B0` | `83` | `83:B02C` | `83:B020` | Offset 0 selects jump setup. |
| `83:B02A` | `59 B0` | `83` | `83:B059` | `83:B020` | Offset 2 selects airborne motion. |
| `83:AECE` | `D9 B0` | `83` | `83:B0D9` | `83:AECD` | Request a shield. |
| `83:AFC6` | `09 B1` | `83` | `83:B109` | `83:AFC5` | Try to launch a spike ball. |
| `83:B0DE` | `B9 82 82` | encoded | `82:82B9` | `83:B0DD` | Auxiliary allocator. |
| `83:B10A` | `58 83 82` | encoded | `82:8358` | `83:B109` | Projectile allocator. |
| `83:AF49` | `0E 9C 84` | encoded | `84:9C0E` | `83:AF48` | Overlap with the player record. |
| `83:AFAD` | `7C A0 84` | encoded | `84:A07C` | `83:AFAC` | Compute an indexed aim direction. |
| `80:F33C` | `6F F3` | `80` | `80:F36F` | `80:D358` | Shield slot indexed by twice ID three. |
| `80:F370` | `5B E1 81` | encoded | `81:E15B` | `80:F36F` | Long address of the shield handler. |
| `81:E16E` | `74 E1` | `81` | `81:E174` | `81:E15D` | Offset 0 selects shield setup. |
| `81:E170` | `9E E1` | `81` | `81:E19E` | `81:E15D` | Offset 2 selects owner tracking. |
| `81:E172` | `E0 E2` | `81` | `81:E2E0` | `81:E15D` | Offset 4 selects shield loss. |
| `81:E1CA` | `D4 E1` | `81` | `81:E1D4` | `81:E1A4` | Offset 0 selects stationary guard. |
| `81:E1CC` | `3A E2` | `81` | `81:E23A` | `81:E1A4` | Offset 2 selects following a fall. |
| `81:E1CE` | `9A E2` | `81` | `81:E29A` | `81:E1A4` | Offset 4 selects throw synchronization. |
| `81:E1D0` | `3A E2` | `81` | `81:E23A` | `81:E1A4` | Offset 6 selects following a jump. |
| `81:E1D2` | `D4 E1` | `81` | `81:E1D4` | `81:E1A4` | Offset 8 selects the guard handler again. |
| `81:E214` | `18 E2` | `81` | `81:E218` | `81:E1D6` | Offset 0 selects guard entry. |
| `81:E216` | `39 E2` | `81` | `81:E239` | `81:E1D6` | Offset 2 selects holding position. |
| `81:E274` | `78 E2` | `81` | `81:E278` | `81:E23C` | Offset 0 selects movement entry. |
| `81:E276` | `89 E2` | `81` | `81:E289` | `81:E23C` | Offset 2 selects movement tracking. |
| `81:E29F` | `A7 E2` | `81` | `81:E2A7` | `81:E29C` | Offset 0 selects throw setup. |
| `81:E2A1` | `B8 E2` | `81` | `81:E2B8` | `81:E29C` | Offset 2 selects waiting for a sequence flag. |
| `81:E2A3` | `C5 E2` | `81` | `81:E2C5` | `81:E29C` | Offset 4 selects waiting for completion. |
| `81:E2A5` | `DB E2` | `81` | `81:E2DB` | `81:E29C` | Offset 6 selects recovery. |
| `81:E1E0` | `43 9B 84` | encoded | `84:9B43` | `81:E1DF` | Shield incoming damage test. |
| `81:E1FA` | `7F A3 84` | encoded | `84:A37F` | `81:E1F9` | Guard death call with A equal to three. |
| `81:E2F1` | `D3 82 82` | encoded | `82:82D3` | `81:E2F0` | Debris slot request. |
| `80:F795` | `F9 F7` | `80` | `80:F7F9` | `80:D4FD` | Spike ball veneer for projectile one. |
| `80:F7FA` | `99 A7 81` | encoded | `81:A799` | `80:F7F9` | Spike ball long entry. |
| `81:A79F` | `A5 A7` | `81` | `81:A7A5` | `81:A79B` | Offset 0 selects ball setup. |
| `81:A7A1` | `D2 A7` | `81` | `81:A7D2` | `81:A79B` | Offset 2 selects flight. |
| `81:A7A3` | `EB A8` | `81` | `81:A8EB` | `81:A79B` | Offset 4 selects detachment or release. |
| `81:A804` | `0C A8` | `81` | `81:A80C` | `81:A7D4` | Offset 0 selects aim and link setup. |
| `81:A806` | `A2 A8` | `81` | `81:A8A2` | `81:A7D4` | Offset 2 selects extension. |
| `81:A808` | `B5 A8` | `81` | `81:A8B5` | `81:A7D4` | Offset 4 selects pause and reversal. |
| `81:A80A` | `D6 A8` | `81` | `81:A8D6` | `81:A7D4` | Offset 6 selects retraction. |
| `81:A885` | `6F A9` | `81` | `81:A96F` | `81:A884` | Request the chain and check its Z return. |
| `81:A8B0` | `03 AB` | `81` | `81:AB03` | `81:A8AF` | Velocity-sign dispatcher. |
| `81:A8B3` | `C4 A9` | `81` | `81:A9C4` | `81:A8B2` | Reposition the five links. |
| `81:A8E6` | `03 AB` | `81` | `81:AB03` | `81:A8E5` | Velocity-sign dispatcher. |
| `81:A8E9` | `C4 A9` | `81` | `81:A9C4` | `81:A8E8` | Reposition the five links. |
| `81:A8F0` | `F6 A8` | `81` | `81:A8F6` | `81:A8ED` | Offset 0 selects detachment setup. |
| `81:A8F2` | `3D A9` | `81` | `81:A93D` | `81:A8ED` | Offset 2 selects detached motion. |
| `81:A8F4` | `55 A9` | `81` | `81:A955` | `81:A8ED` | Offset 4 selects direct cleanup. |
| `81:A975` | `D3 82 82` | encoded | `82:82D3` | `81:A974` | Effect allocator used for each requested link. |
| `81:AA8A` | `92 AA` | `81` | `81:AA92` | `81:AA76` | Offset 0 selects same coordinate order. |
| `81:AA8C` | `BF AA` | `81` | `81:AABF` | `81:AA76` | Offset 2 selects opposite coordinate order with lower ball X. |
| `81:AA8E` | `BF AA` | `81` | `81:AABF` | `81:AA76` | Offset 4 selects opposite coordinate order with lower ball Y. |
| `81:AA90` | `92 AA` | `81` | `81:AA92` | `81:AA76` | Offset 6 selects same order with lower ball X and Y. |
| `81:AA7E` | `EC AA` | `81` | `81:AAEC` | `81:AA7D` | First midpoint interpolation. |
| `81:AA85` | `EC AA` | `81` | `81:AAEC` | `81:AA84` | Second midpoint interpolation. |
| `81:AB08` | `10 AB` | `81` | `81:AB10` | `81:AB05` | Offset 0 selects subtract both steps. |
| `81:AB0A` | `15 AB` | `81` | `81:AB15` | `81:AB05` | Offset 2 selects add X and subtract Y. |
| `81:AB0C` | `1A AB` | `81` | `81:AB1A` | `81:AB05` | Offset 4 selects subtract X and add Y. |
| `81:AB0E` | `1F AB` | `81` | `81:AB1F` | `81:AB05` | Offset 6 selects add both steps. |
| `81:AB11` | `74 81 82` | encoded | `82:8174` | `81:AB10` | Subtract both steps. |
| `81:AB16` | `95 81 82` | encoded | `82:8195` | `81:AB15` | Add X step and subtract Y step. |
| `81:AB1B` | `B2 81 82` | encoded | `82:81B2` | `81:AB1A` | Subtract X step and add Y step. |
| `81:AB20` | `CF 81 82` | encoded | `82:81CF` | `81:AB1F` | Add both steps. |
| `80:F3D9` | `70 F4` | `80` | `80:F470` | `80:D36F` | Chain link callback veneer. |
| `80:F471` | `6B EF 81` | encoded | `81:EF6B` | `80:F470` | Long address of a chain link. |
| `81:EF71` | `77 EF` | `81` | `81:EF77` | `81:EF6D` | Offset 0 selects link setup. |
| `81:EF73` | `8C EF` | `81` | `81:EF8C` | `81:EF6D` | Offset 2 selects ball tracking. |
| `81:EF75` | `9C EF` | `81` | `81:EF9C` | `81:EF6D` | Offset 4 selects detachment or release. |
| `81:EFA1` | `A7 EF` | `81` | `81:EFA7` | `81:EF9E` | Offset 0 selects independent launch. |
| `81:EFA3` | `D9 EF` | `81` | `81:EFD9` | `81:EF9E` | Offset 2 selects independent motion. |
| `81:EFA5` | `EC EF` | `81` | `81:EFEC` | `81:EF9E` | Offset 4 selects immediate retirement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DBC8` | `035BC8` | `81:EFBA` | 5 | 2 | 2 | 10 | Horizontal magnitudes for all even offsets 0 through 8 at M16, X8 and DBR $86. |
| `86:DBCA` | `035BCA` | `81:EFC7` | 5 | 2 | 2 | 10 | Upward values at the same offsets. The first four words are shared with the upper four horizontal values. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Locate the type 3 enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; Use the slot base as direct page.
80:D506  16   8   SEP #$30          ; Select short A and indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip activity zero.
80:D50C   8   8   JSR $D546         ; Enter the enemy wrapper.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step by 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at $1228 exclusive, after fifteen slots.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Dispatch by doubled enemy ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high visibility bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double $01 to byte offset two.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the program-bank word at $80F8F5.
```

### 80:F9CC

Enemy $01 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CC   8   8   JSL $83AE81       ; Call the bank $83 controller.
80:F9D0   8   8   RTS               ; Return to the enemy scan.
```

### 83:AE81

Run the body phase then merge facing.

```asm
; Source    M   X   Instruction       Interpretation
83:AE81   8   8   LDX $01           ; Read the even phase byte.
83:AE83   8   8   JSR ($AE8F,X)     ; Offsets 0, 2 and 4 index the three program-bank words.
83:AE86   8   8   LDA $11
83:AE88   8   8   AND #$3F          ; Keep the low six bits after the callback.
83:AE8A   8   8   ORA $33
83:AE8C   8   8   STA $11           ; Merge the facing byte from +$33, even on the release path.
83:AE8E   8   8   RTL
```

### 83:AE95

Initialize the body, then request a shield.

```asm
; Source    M   X   Instruction       Interpretation
83:AE95   8   8   JSL $82827D       ; The standard initializer selects phase two and clears velocity and acceleration.
83:AE99   8   8   LDA #$08
83:AE9B   8   8   STA $27           ; Set body HP to eight.
83:AE9D   8   8   LDA #$03
83:AE9F   8   8   STA $26           ; Set contact damage to three.
83:AEA1   8   8   STA $38           ; Reuse three as the initial attack countdown.
83:AEA3   8   8   LDA #$02
83:AEA5   8   8   STA $12           ; Set the body presentation field.
83:AEA7   8   8   STA $02           ; Begin with falling action two.
83:AEA9   8   8   STZ $37           ; Clear the shield-loss flag.
83:AEAB   8   8   STZ $2F           ; Clear +$2F.
83:AEAD   8   8   REP #$20
83:AEAF  16   8   LDA #$C423
83:AEB2  16   8   STA $20           ; Install body record $86C423.
83:AEB4  16   8   LDX #$00
83:AEB6  16   8   LDA $0BAD
83:AEB9  16   8   CMP $05
83:AEBB  16   8   BCC $83:AEBF      ; Unsigned player X below actor X keeps left facing. Equality selects right.
83:AEBD  16   8   LDX #$40
83:AEBF  16   8   STX $33           ; Save zero or $40.
83:AEC1  16   8   SEP #$20
83:AEC3   8   8   LDA #$40
83:AEC5   8   8   STA $1E           ; Set downward acceleration to 64 subpixels.
83:AEC7   8   8   LDA #$00
83:AEC9   8   8   JSL $848F07       ; Select sequence zero.
83:AECD   8   8   JMP $B0D9         ; Tail-call shield creation on the initialization dispatch.
```

### 83:AED0

Run one action before checking incoming hits.

```asm
; Source    M   X   Instruction       Interpretation
83:AED0   8   8   LDX $02
83:AED2   8   8   JSR ($AEFA,X)     ; Five word entries dispatch guard, descent, attack, jump and the unshielded decision.
83:AED5   8   8   LDA $7F8300
83:AED9   8   8   STA $11           ; Restore runtime flags before hit testing.
83:AEDB   8   8   JSL $849B43       ; Check incoming attacks.
83:AEDF   8   8   BEQ $83:AEF1      ; No hit bypasses damage handling.
83:AEE1   8   8   LDA #$0E
83:AEE3   8   8   TRB $11           ; Clear flag mask $0E on hit.
83:AEE5   8   8   LDA $27
83:AEE7   8   8   AND #$7F
83:AEE9   8   8   BNE $83:AEF1      ; Any low-seven-bit HP remaining keeps the body active.
83:AEEB   8   8   LDA #$04
83:AEED   8   8   STA $01           ; Choose destruction phase four for the next dispatch.
83:AEEF   8   8   STA $0B           ; Also write four over the original parameter.
83:AEF1   8   8   JSL $8280B4       ; Update visibility.
83:AEF5   8   8   JSL $849B03       ; Check outgoing contact after the action.
83:AEF9   8   8   RTS
```

### 83:AF04

Enter guard without spending an attack count.

```asm
; Source    M   X   Instruction       Interpretation
83:AF04   8   8   LDX $03
83:AF06   8   8   BNE $83:AF15      ; After the first visit use the steady guard path.
83:AF08   8   8   INC $03           ; Latch initialization.
83:AF0A   8   8   LDA #$3C
83:AF0C   8   8   STA $36           ; Load 60 for facing updates in +$36. The attack counter is +$38.
83:AF0E   8   8   LDA #$00
83:AF10   8   8   JSL $848F07       ; Select idle sequence zero.
83:AF14   8   8   RTS
```

### 83:AF15

Release a distant guard and its linked shield.

```asm
; Source    M   X   Instruction       Interpretation
83:AF15   8   8   JSL $82806E       ; Check the camera margin.
83:AF19   8   8   BCC $83:AF2E      ; An in-range guard continues.
83:AF1B   8   8   REP #$30
83:AF1D  16  16   LDX $34           ; Read the shield pointer with word indexes.
83:AF1F  16  16   BEQ $83:AF27      ; Skip shield clearing for a null pointer.
83:AF21  16  16   STZ $0000,X       ; Clear the first shield word.
83:AF24  16  16   STZ $0002,X       ; Clear its next word as well.
83:AF27  16  16   SEP #$30
83:AF29   8   8   JSL $828387       ; Release the parent through the linked cleanup service.
83:AF2D   8   8   RTS
```

### 83:AF2E

Switch away from normal guard after shield loss.

```asm
; Source    M   X   Instruction       Interpretation
83:AF2E   8   8   LDA $37
83:AF30   8   8   BEQ $83:AF35      ; Zero allows the ordinary attack timer.
83:AF32   8   8   JMP $B0D2         ; A missing shield selects action eight immediately.
```

### 83:AF35

Gate a forward overlap test independently of periodic turning.

```asm
; Source    M   X   Instruction       Interpretation
83:AF35   8   8   DEC $38           ; Age +$38 on shielded guard updates.
83:AF37   8   8   BNE $83:AF56      ; While nonzero skip the overlap test but still age facing.
83:AF39   8   8   INC $38           ; Restore the expired count to one so a miss can retry each update.
83:AF3B   8   8   REP #$10
83:AF3D   8  16   LDX $20
83:AF3F   8  16   PHX
83:AF40   8  16   LDX #$C41B
83:AF43   8  16   STX $20           ; Temporarily replace the body record with $C41B.
83:AF45   8  16   LDX #$0BA8        ; Use the player slot at $0BA8.
83:AF48   8  16   JSL $849C0E       ; The collision helper reads the two records. The forward record starts with signed X offset -40 and extents 40 and 48.
83:AF4C   8  16   BCC $83:AF51      ; Carry clear skips the attack.
83:AF4E   8  16   JSR $B0C4         ; Schedule action four with long indexes still active.
83:AF51   8  16   PLX
83:AF52   8  16   STX $20           ; Restore the previously saved collision pointer.
83:AF54   8  16   SEP #$10
83:AF56   8   8   DEC $36           ; Decrement the facing timer after the overlap decision.
83:AF58   8   8   BNE $83:AF6F      ; Return unless 60 eligible decrements have elapsed.
83:AF5A   8   8   LDA #$3C
83:AF5C   8   8   STA $36           ; Reload the turn interval.
83:AF5E   8   8   REP #$20
83:AF60  16   8   LDX #$00
83:AF62  16   8   LDA $0BAD
83:AF65  16   8   CMP $05
83:AF67  16   8   BCC $83:AF6B      ; Player X below body X selects left.
83:AF69  16   8   LDX #$40
83:AF6B  16   8   STX $33           ; Update the saved facing for the outer merge.
83:AF6D  16   8   SEP #$20
83:AF6F   8   8   RTS
```

### 83:AF70

Run a descent substate and then resolve terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:AF70   8   8   LDX $03
83:AF72   8   8   JSR ($AF7A,X)     ; Index the two descent words by +$03.
83:AF75   8   8   JSL $8491BE       ; Terrain resolution also follows the action transition.
83:AF79   8   8   RTS
```

### 83:AF7E

Start descent.

```asm
; Source    M   X   Instruction       Interpretation
83:AF7E   8   8   LDA #$02
83:AF80   8   8   STA $03           ; Select the next descent substate.
83:AF82   8   8   STZ $1C           ; Clear vertical velocity low.
83:AF84   8   8   STZ $1D           ; Clear vertical velocity high.
83:AF86   8   8   LDA #$06
83:AF88   8   8   JSL $848F07       ; Select sequence six.
83:AF8C   8   8   RTS
```

### 83:AF8D

Test saved floor contact.

```asm
; Source    M   X   Instruction       Interpretation
83:AF8D   8   8   LDA $2B
83:AF8F   8   8   BIT #$04
83:AF91   8   8   BEQ $83:AF96      ; Without mask $04 continue falling.
83:AF93   8   8   JMP $B0B8         ; Floor contact schedules guard.
```

### 83:AF96

Integrate the fall.

```asm
; Source    M   X   Instruction       Interpretation
83:AF96   8   8   JSL $828174       ; Apply acceleration and move before the caller resolves terrain.
83:AF9A   8   8   RTS
```

### 83:AF9B

Select one of four attack substates.

```asm
; Source    M   X   Instruction       Interpretation
83:AF9B   8   8   LDX $03
83:AF9D   8   8   JMP ($AFA0,X)     ; Offsets 0, 2, 4 and 6 use the word table at $83AFA0.
```

### 83:AFA8

Capture aim at wind-up.

```asm
; Source    M   X   Instruction       Interpretation
83:AFA8   8   8   LDA #$02
83:AFAA   8   8   STA $03           ; Advance to release-event polling.
83:AFAC   8   8   JSL $84A07C       ; Compute the angle from current body and player coordinates.
83:AFB0   8   8   STA $39           ; Store it now, before the projectile exists.
83:AFB2   8   8   LDA #$02
83:AFB4   8   8   JSL $848F07       ; Start sequence two.
83:AFB8   8   8   RTS
```

### 83:AFB9

Release when the current sequence exposes bit zero.

```asm
; Source    M   X   Instruction       Interpretation
83:AFB9   8   8   LDA $0F
83:AFBB   8   8   BIT #$01
83:AFBD   8   8   BEQ $83:AFCC      ; Without the event still run the temporary contact check.
83:AFBF   8   8   LDA #$04
83:AFC1   8   8   STA $03           ; Select the wait-for-ball substate.
83:AFC3   8   8   STZ $36           ; Reuse +$36 as a completion flag.
83:AFC5   8   8   JSR $B109         ; Request projectile $01. Success sets Z explicitly.
83:AFC8   8   8   BEQ $83:AFCC      ; On success wait for the ball to signal.
83:AFCA   8   8   INC $36           ; Pool failure marks immediate completion.
83:AFCC   8   8   REP #$10
83:AFCE   8  16   LDX #$C41F
83:AFD1   8  16   STX $20           ; Use temporary contact record $C41F.
83:AFD3   8  16   JSL $849B03       ; Check contact. The common service returns with short indexes.
```

### 83:AFD7

Restore normal contact after the release check.

```asm
; Source    M   X   Instruction       Interpretation
83:AFD7   8   8   REP #$10          ; Select long indexes again.
83:AFD9   8  16   LDX #$C423
83:AFDC   8  16   STX $20           ; Restore $C423.
83:AFDE   8  16   SEP #$10
83:AFE0   8   8   JSL $848EEA       ; Advance the sequence. Waiting can enter here directly.
83:AFE4   8   8   RTS
```

### 83:AFE5

Wait for completion or allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
83:AFE5   8   8   LDA $36
83:AFE7   8   8   BEQ $83:AFE0      ; Zero advances the existing sequence only.
83:AFE9   8   8   LDA #$06
83:AFEB   8   8   STA $03           ; A nonzero signal selects recovery.
83:AFED   8   8   LDA #$04
83:AFEF   8   8   JSL $848F07       ; Start sequence four.
83:AFF3   8   8   RTS
```

### 83:AFF4

Finish attack recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:AFF4   8   8   LDA $0F
83:AFF6   8   8   BPL $83:AFFF      ; Without the sign bit continue polling events.
83:AFF8   8   8   LDA #$3C
83:AFFA   8   8   STA $38           ; After completion, require 60 shielded guard decrements before testing overlap.
83:AFFC   8   8   JMP $B0B8         ; Schedule guard.
```

### 83:AFFF

Apply a separate contact record during recovery.

```asm
; Source    M   X   Instruction       Interpretation
83:AFFF   8   8   BIT #$01
83:B001   8   8   BEQ $83:B019      ; No bit zero skips the extra test.
83:B003   8   8   REP #$20
83:B005  16   8   LDA #$C417
83:B008  16   8   STA $20           ; Use the $C417 record.
83:B00A  16   8   SEP #$20
83:B00C   8   8   JSL $849B03       ; Run outgoing contact with the temporary offset.
83:B010   8   8   REP #$20
83:B012  16   8   LDA #$C423
83:B015  16   8   STA $20           ; Restore $C423.
83:B017  16   8   SEP #$20
83:B019   8   8   JSL $848EEA       ; Advance the recovery sequence.
83:B01D   8   8   RTS
```

### 83:B01E

Run jump logic then resolve terrain.

```asm
; Source    M   X   Instruction       Interpretation
83:B01E   8   8   LDX $03
83:B020   8   8   JSR ($B028,X)     ; Dispatch setup or motion using +$03.
83:B023   8   8   JSL $8491BE       ; Resolve terrain after either branch.
83:B027   8   8   RTS
```

### 83:B02C

Initialize the unshielded jump toward the player.

```asm
; Source    M   X   Instruction       Interpretation
83:B02C   8   8   LDA #$02
83:B02E   8   8   STA $03           ; Select jump motion.
83:B030   8   8   REP #$20
83:B032  16   8   LDX #$00
83:B034  16   8   LDA $0BAD
83:B037  16   8   CMP $05
83:B039  16   8   BCC $83:B03D      ; A lower player X keeps left.
83:B03B  16   8   LDX #$40
83:B03D  16   8   STX $33           ; Save jump facing.
83:B03F  16   8   LDA #$0150
83:B042  16   8   BIT $32
83:B044  16   8   BVS $83:B049      ; Word BIT at +$32 reads +$33 bit $40. Set keeps positive speed.
83:B046  16   8   LDA #$FEB0
83:B049  16   8   STA $1A           ; Set horizontal velocity to plus or minus $0150.
83:B04B  16   8   LDA #$0507
83:B04E  16   8   STA $1C           ; Launch upward at $0507 in 8.8 units.
83:B050  16   8   SEP #$20
83:B052   8   8   LDA #$06
83:B054   8   8   JSL $848F07       ; Use sequence six.
83:B058   8   8   RTS
```

### 83:B059

Check for a ceiling before integrating.

```asm
; Source    M   X   Instruction       Interpretation
83:B059   8   8   LDA $2B
83:B05B   8   8   BIT #$08
83:B05D   8   8   BEQ $83:B062      ; No contact bit $08 allows motion.
83:B05F   8   8   JMP $B0BD         ; Ceiling contact selects descent.
```

### 83:B062

Switch to descent near the apex.

```asm
; Source    M   X   Instruction       Interpretation
83:B062   8   8   JSL $828174       ; Apply acceleration and move.
83:B066   8   8   REP #$20
83:B068  16   8   LDA $1C
83:B06A  16   8   CMP #$0080
83:B06D  16   8   SEP #$20
83:B06F   8   8   BPL $83:B074      ; BPL uses the sign of the word subtraction VY minus $0080.
83:B071   8   8   JMP $B0BD         ; A negative result selects descent.
```

### 83:B074

Keep jumping.

```asm
; Source    M   X   Instruction       Interpretation
83:B074   8   8   RTS               ; Return to the terrain wrapper.
```

### 83:B075

Initialize the unshielded decision.

```asm
; Source    M   X   Instruction       Interpretation
83:B075   8   8   LDX $03
83:B077   8   8   BNE $83:B086      ; Subsequent visits age the timer.
83:B079   8   8   INC $03           ; Latch initialization.
83:B07B   8   8   LDA #$08
83:B07D   8   8   STA $36           ; Set the delay to eight.
83:B07F   8   8   LDA #$00
83:B081   8   8   JSL $848F07       ; Start the idle sequence.
83:B085   8   8   RTS
```

### 83:B086

Default to a jump and override with attack on overlap.

```asm
; Source    M   X   Instruction       Interpretation
83:B086   8   8   DEC $36           ; Decrement the eight-update delay.
83:B088   8   8   BNE $83:B0A8      ; Wait until expiry.
83:B08A   8   8   JSR $B0CB         ; Schedule jump first.
83:B08D   8   8   REP #$10
83:B08F   8  16   LDX $20
83:B091   8  16   PHX
83:B092   8  16   LDX #$C41B
83:B095   8  16   STX $20           ; Install the same $C41B forward probe as guard.
83:B097   8  16   LDX #$0BA8
83:B09A   8  16   JSL $849C0E       ; Test the player with long X.
83:B09E   8  16   BCC $83:B0A3      ; No overlap leaves the jump in place.
83:B0A0   8  16   JSR $B0C4         ; Overlap replaces the pending jump with attack even without waiting for +$38.
83:B0A3   8  16   PLX
83:B0A4   8  16   STX $20           ; Restore the body pointer.
83:B0A6   8  16   SEP #$10
83:B0A8   8   8   RTS
```

### 83:B0A9

Release a defeated body.

```asm
; Source    M   X   Instruction       Interpretation
83:B0A9   8   8   LDA #$00
83:B0AB   8   8   JSL $84A37F       ; Request the common drop service with argument zero.
83:B0AF   8   8   JSL $84A4AB       ; Call destruction handling.
83:B0B3   8   8   JSL $828398       ; Clear the actor via the direct slot-release service.
83:B0B7   8   8   RTS
```

### 83:B0B8

Schedule guard.

```asm
; Source    M   X   Instruction       Interpretation
83:B0B8   8   8   STZ $02           ; Write the new action.
83:B0BA   8   8   STZ $03           ; Reset the substate for the next dispatch.
83:B0BC   8   8   RTS
```

### 83:B0BD

Schedule descent.

```asm
; Source    M   X   Instruction       Interpretation
83:B0BD   8   8   LDA #$02
83:B0BF   8   8   STA $02           ; Write the new action.
83:B0C1   8   8   STZ $03           ; Reset the substate for the next dispatch.
83:B0C3   8   8   RTS
```

### 83:B0C4

Schedule attack.

```asm
; Source    M   X   Instruction       Interpretation
83:B0C4   8  16   LDA #$04
83:B0C6   8  16   STA $02           ; Write the new action.
83:B0C8   8  16   STZ $03           ; Reset the substate for the next dispatch.
83:B0CA   8  16   RTS
```

### 83:B0CB

Schedule jump.

```asm
; Source    M   X   Instruction       Interpretation
83:B0CB   8   8   LDA #$06
83:B0CD   8   8   STA $02           ; Write the new action.
83:B0CF   8   8   STZ $03           ; Reset the substate for the next dispatch.
83:B0D1   8   8   RTS
```

### 83:B0D2

Schedule the unshielded decision.

```asm
; Source    M   X   Instruction       Interpretation
83:B0D2   8   8   LDA #$08
83:B0D4   8   8   STA $02           ; Write the new action.
83:B0D6   8   8   STZ $03           ; Reset the substate for the next dispatch.
83:B0D8   8   8   RTS
```

### 83:B0D9

Allocate the shield.

```asm
; Source    M   X   Instruction       Interpretation
83:B0D9   8   8   STZ $34           ; Clear the low byte of the old pointer.
83:B0DB   8   8   STZ $35           ; Clear the high half.
83:B0DD   8   8   JSL $8282B9       ; Search sixteen 48-byte records at $1628 through $18F8. Returns M8 X16.
```

### 83:B0E1

Link the auxiliary $03 slot in both directions.

```asm
; Source    M   X   Instruction       Interpretation
83:B0E1   8  16   BNE $83:B104      ; Nonzero means no free slot.
83:B0E3   8  16   INC $0000,X       ; Activate the allocated shield.
83:B0E6   8  16   LDA #$03
83:B0E8   8  16   STA $000A,X       ; Choose auxiliary selector $03.
83:B0EB   8  16   LDA $18
83:B0ED   8  16   STA $0018,X       ; Copy the presentation byte.
83:B0F0   8  16   REP #$20
83:B0F2  16  16   LDA $05
83:B0F4  16  16   STA $0005,X       ; Copy integer X.
83:B0F7  16  16   LDA $08
83:B0F9  16  16   STA $0008,X       ; Copy integer Y.
83:B0FC  16  16   TDC
83:B0FD  16  16   STA $0029,X       ; Store TDC as the parent address at shield +$29.
83:B100  16  16   STX $34           ; Store the 16-bit child address at body +$34.
83:B102  16  16   BRA $83:B106      ; Skip the missing-shield flag.
```

### 83:B104

Treat a full auxiliary pool as a lost shield.

```asm
; Source    M   X   Instruction       Interpretation
83:B104   8  16   STA $37           ; Store the allocator failure byte at +$37.
```

### 83:B106

Restore short widths.

```asm
; Source    M   X   Instruction       Interpretation
83:B106  16  16   SEP #$30          ; Success enters with word A. Failure has byte A. Both have long indexes.
83:B108   8   8   RTS
```

### 83:B109

Allocate a spike ball.

```asm
; Source    M   X   Instruction       Interpretation
83:B109   8   8   JSL $828358       ; The projectile allocator searches eight 64-byte records from $1428 to $15E8 and returns M8 X16.
```

### 83:B10D

Publish the captured angle and body link.

```asm
; Source    M   X   Instruction       Interpretation
83:B10D   8  16   BNE $83:B141      ; Failure reaches the width restore with Z clear.
83:B10F   8  16   INC $0000,X       ; Activate the ball.
83:B112   8  16   LDA #$01
83:B114   8  16   STA $000A,X       ; Select projectile ID one.
83:B117   8  16   LDA $18
83:B119   8  16   STA $0018,X       ; Copy the presentation byte.
83:B11C   8  16   LDA $39
83:B11E   8  16   STA $0035,X       ; Copy saved angle into ball +$35.
83:B121   8  16   STZ $0028,X       ; Clear +$28.
83:B124   8  16   REP #$20
83:B126  16  16   LDA #$0014
83:B129  16  16   BIT $32
83:B12B  16  16   BVS $83:B130      ; Use positive 20 when the saved facing bit is set.
83:B12D  16  16   LDA #$FFEC
83:B130  16  16   CLC
83:B131  16  16   ADC $05
83:B133  16  16   STA $0005,X       ; Write integer X plus or minus 20.
83:B136  16  16   LDA $08
83:B138  16  16   STA $0008,X       ; Copy integer Y with no offset.
83:B13B  16  16   TDC
83:B13C  16  16   STA $0033,X       ; Store the owner address at +$33.
83:B13F  16  16   SEP #$22          ; Force byte A and set Z to report success.
83:B141   8  16   SEP #$10          ; Return short indexes without altering Z.
83:B143   8   8   RTS
```

### 80:D354

Map the auxiliary selector to a short veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Auxiliary ID $03 selects the word at $80F33C.
```

### 80:F36F

Bridge the shield callback to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F36F   8   8   JSL $81E15B       ; Enter with D on the shield slot and short A and indexes.
80:F373   8   8   RTS
```

### 81:E15B

Run a shield phase and then refresh its flags.

```asm
; Source    M   X   Instruction       Interpretation
81:E15B   8   8   LDX $01
81:E15D   8   8   JSR ($E16E,X)     ; Use +$01 as a byte offset in the word table.
81:E160   8   8   REP #$10
81:E162   8  16   LDX $29           ; Read the 16-bit owner pointer. Even the release helper clears only +$00, +$02 and +$0E words, leaving +$29 intact.
81:E164   8  16   LDA $0011,X
81:E167   8  16   ORA $2C
81:E169   8  16   STA $11           ; Use owner +$11 OR the shield flash mask, even after the release phase.
81:E16B   8  16   SEP #$10
81:E16D   8   8   RTL
```

### 81:E174

Initialize a separate damageable shield.

```asm
; Source    M   X   Instruction       Interpretation
81:E174   8   8   LDA #$02
81:E176   8   8   STA $01           ; Select owner tracking.
81:E178   8   8   STZ $2B           ; Initialize last owner action to zero.
81:E17A   8   8   LDA #$00
81:E17C   8   8   STA $2C           ; No flash yet.
81:E17E   8   8   STZ $2D           ; No damage variant yet.
81:E180   8   8   STZ $28           ; Clear the auxiliary response byte.
81:E182   8   8   STA $26           ; Zero direct contact damage.
81:E184   8   8   LDA #$08
81:E186   8   8   STA $27           ; Shield health starts at eight.
81:E188   8   8   STZ $12           ; Clear the second attribute byte.
81:E18A   8   8   REP #$20
81:E18C  16   8   LDA #$D8AF
81:E18F  16   8   STA $20           ; Use record $86D8AF.
81:E191  16   8   SEP #$20
81:E193   8   8   LDA #$02
81:E195   8   8   STA $16           ; Set the sequence control byte to two.
81:E197   8   8   LDA #$01
81:E199   8   8   JSL $848F07       ; Start sequence one.
81:E19D   8   8   RTS
```

### 81:E19E

Dispatch the previous action before observing an owner transition.

```asm
; Source    M   X   Instruction       Interpretation
81:E19E   8   8   LDA #$00
81:E1A0   8   8   STA $2C           ; Clear the one-update flash mask.
81:E1A2   8   8   LDX $02
81:E1A4   8   8   JSR ($E1CA,X)     ; Dispatch the local action at +$02.
81:E1A7   8   8   REP #$10
81:E1A9   8  16   LDX $29
81:E1AB   8  16   LDA $0002,X
81:E1AE   8  16   CMP $2B
81:E1B0   8  16   BEQ $81:E1B6      ; Retain the local substate when the owner action matches +$2B.
81:E1B2   8  16   STA $02           ; Adopt the new owner action for the next update.
81:E1B4   8  16   STZ $03           ; Restart the selected local action.
81:E1B6   8  16   STA $2B           ; Cache the observed action.
81:E1B8   8  16   LDA $27
81:E1BA   8  16   AND #$7F
81:E1BC   8  16   BEQ $81:E1C3      ; Zero low-seven health preserves the shield loss phase.
81:E1BE   8  16   LDA $0001,X
81:E1C1   8  16   STA $01           ; Otherwise copy the owner phase, including destruction.
81:E1C3   8  16   SEP #$10
81:E1C5   8   8   JSL $8280B4       ; Update visibility with short registers.
81:E1C9   8   8   RTS
```

### 81:E1D4

Check shield damage while guarding.

```asm
; Source    M   X   Instruction       Interpretation
81:E1D4   8   8   LDX $03
81:E1D6   8   8   JSR ($E214,X)     ; Run the guard entry once.
81:E1D9   8   8   LDA $30
81:E1DB   8   8   STA $2E           ; Save the byte one stride beyond this $30-byte slot.
81:E1DD   8   8   STZ $30           ; Temporarily zero +$30 for the shared hit check.
81:E1DF   8   8   JSL $849B43       ; Check incoming damage. The shared scanner gates on +$30, which here aliases the next slot activity byte.
81:E1E3   8   8   BEQ $81:E20B      ; No hit skips flash and health transitions.
81:E1E5   8   8   LDA $2E
81:E1E7   8   8   STA $30           ; Restore the displaced byte.
81:E1E9   8   8   LDA #$0E
81:E1EB   8   8   STA $2C           ; Flash with mask $0E.
81:E1ED   8   8   LDA $27
81:E1EF   8   8   AND #$7F
81:E1F1   8   8   BNE $81:E1FE      ; A surviving shield tests the damage threshold.
81:E1F3   8   8   LDA #$04
81:E1F5   8   8   STA $01           ; Zero low-seven health schedules shield loss.
81:E1F7   8   8   LDA #$03
81:E1F9   8   8   JSL $84A37F       ; Guard alone calls the drop helper with argument three on a fatal hit.
81:E1FD   8   8   RTS
```

### 81:E1FE

Switch to the damaged shield sequence below seven HP.

```asm
; Source    M   X   Instruction       Interpretation
81:E1FE   8   8   CMP #$07
81:E200   8   8   BPL $81:E20B      ; Seven or more HP continues to the contact helper.
81:E202   8   8   STA $2D           ; Remember nonzero health below seven.
81:E204   8   8   LDA #$07
81:E206   8   8   JSL $848F07       ; Load sequence seven and return early.
81:E20A   8   8   RTS
```

### 81:E20B

Finish the standard shield collision checks.

```asm
; Source    M   X   Instruction       Interpretation
81:E20B   8   8   LDA $2E
81:E20D   8   8   STA $30           ; Restore +$30.
81:E20F   8   8   JSL $849B03       ; Run the outgoing contact helper.
81:E213   8   8   RTS
```

### 81:E218

Align the guard once with the owner.

```asm
; Source    M   X   Instruction       Interpretation
81:E218   8   8   REP #$10
81:E21A   8  16   LDA #$02
81:E21C   8  16   STA $03           ; Move to the hold substate.
81:E21E   8  16   LDX $29
81:E220   8  16   LDY $0005,X
81:E223   8  16   STY $05           ; Copy integer owner X.
81:E225   8  16   LDY $0008,X
81:E228   8  16   STY $08           ; Copy integer owner Y.
81:E22A   8  16   SEP #$10
81:E22C   8   8   LDA #$01
81:E22E   8   8   LDX $2D
81:E230   8   8   BEQ $81:E234      ; Keep sequence one while +$2D is zero.
81:E232   8   8   LDA #$07
81:E234   8   8   JSL $848F07       ; Select one or damaged seven.
81:E238   8   8   RTS
```

### 81:E239

Keep the initial guard coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:E239   8   8   RTS               ; Return directly to the guard hit check.
```

### 81:E23A

Check shield damage during a fall or jump.

```asm
; Source    M   X   Instruction       Interpretation
81:E23A   8   8   LDX $03
81:E23C   8   8   JSR ($E274,X)     ; Set up then track the moving owner.
81:E23F   8   8   LDA $30
81:E241   8   8   STA $2E           ; Back up +$30.
81:E243   8   8   STZ $30           ; Temporarily clear that byte for the hit check.
81:E245   8   8   JSL $849B43       ; Test incoming damage.
81:E249   8   8   BEQ $81:E26B      ; No hit proceeds to contact.
81:E24B   8   8   LDA $2E
81:E24D   8   8   STA $30           ; Restore +$30.
81:E24F   8   8   LDA #$0E
81:E251   8   8   STA $2C           ; Flash with mask $0E.
81:E253   8   8   LDA $27
81:E255   8   8   AND #$7F
81:E257   8   8   BNE $81:E25E      ; Surviving health proceeds to the damage threshold.
81:E259   8   8   LDA #$04
81:E25B   8   8   STA $01           ; Schedule loss directly on zero health.
81:E25D   8   8   RTS
```

### 81:E25E

Remember damage during movement.

```asm
; Source    M   X   Instruction       Interpretation
81:E25E   8   8   CMP #$07
81:E260   8   8   BPL $81:E26B      ; Seven or more HP continues to contact.
81:E262   8   8   STA $2D           ; Latch remaining HP below seven.
81:E264   8   8   LDA #$07
81:E266   8   8   JSL $848F07       ; Set damaged sequence seven.
81:E26A   8   8   RTS
```

### 81:E26B

Conclude the moving shield collision pass.

```asm
; Source    M   X   Instruction       Interpretation
81:E26B   8   8   LDA $2E
81:E26D   8   8   STA $30           ; Restore +$30.
81:E26F   8   8   JSL $849B03       ; Run outgoing contact.
81:E273   8   8   RTS
```

### 81:E278

Start the moving action.

```asm
; Source    M   X   Instruction       Interpretation
81:E278   8   8   LDA #$02
81:E27A   8   8   STA $03           ; Enable tracking on subsequent calls.
81:E27C   8   8   LDA #$01
81:E27E   8   8   LDX $2D
81:E280   8   8   BEQ $81:E284      ; When +$2D is zero keep sequence one.
81:E282   8   8   LDA #$07
81:E284   8   8   JSL $848F07       ; Select one or damaged seven.
81:E288   8   8   RTS
```

### 81:E289

Track owner position on each movement update after entry.

```asm
; Source    M   X   Instruction       Interpretation
81:E289   8   8   REP #$30
81:E28B  16  16   LDX $29
81:E28D  16  16   LDA $0005,X
81:E290  16  16   STA $05           ; Copy integer owner X.
81:E292  16  16   LDA $0008,X
81:E295  16  16   STA $08           ; Copy integer owner Y.
81:E297  16  16   SEP #$30
81:E299   8   8   RTS
```

### 81:E29A

Synchronize the shield with a throw.

```asm
; Source    M   X   Instruction       Interpretation
81:E29A   8   8   LDX $03
81:E29C   8   8   JMP ($E29F,X)     ; The four throw substates bypass the local hit paths used in guard and movement.
```

### 81:E2A7

Set up the shield throw sequence.

```asm
; Source    M   X   Instruction       Interpretation
81:E2A7   8   8   LDA #$02
81:E2A9   8   8   STA $03           ; Next wait for the high flag.
81:E2AB   8   8   LDA #$03
81:E2AD   8   8   LDX $2D
81:E2AF   8   8   BEQ $81:E2B3      ; Zero damage latch keeps sequence three.
81:E2B1   8   8   LDA #$08
81:E2B3   8   8   JSL $848F07       ; Select sequence three or damaged eight.
81:E2B7   8   8   RTS
```

### 81:E2B8

Wait for a signed sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
81:E2B8   8   8   LDA $0F
81:E2BA   8   8   BPL $81:E2C0      ; A clear bit seven only advances the sequence.
81:E2BC   8   8   LDA #$04
81:E2BE   8   8   STA $03           ; Proceed to the owner wait.
81:E2C0   8   8   JSL $848EEA       ; Advance the sequence for either wait.
81:E2C4   8   8   RTS
```

### 81:E2C5

Read owner +$36 while the projectile is out.

```asm
; Source    M   X   Instruction       Interpretation
81:E2C5   8   8   REP #$10
81:E2C7   8  16   LDX $29
81:E2C9   8  16   LDA $0036,X
81:E2CC   8  16   SEP #$10
81:E2CE   8   8   BEQ $81:E2C0      ; While zero, continue the current sequence.
81:E2D0   8   8   LDA #$06
81:E2D2   8   8   STA $03           ; Switch to recovery.
81:E2D4   8   8   LDA #$05
81:E2D6   8   8   JSL $848F07       ; Select sequence five.
81:E2DA   8   8   RTS
```

### 81:E2DB

Continue shield recovery until the owner changes action.

```asm
; Source    M   X   Instruction       Interpretation
81:E2DB   8   8   JSL $848EEA       ; Advance the current sequence.
81:E2DF   8   8   RTS
```

### 81:E2E0

Unlink the shield before trying up to three debris slots.

```asm
; Source    M   X   Instruction       Interpretation
81:E2E0   8   8   REP #$10
81:E2E2   8  16   LDX $29
81:E2E4   8  16   INC $0037,X       ; Increment owner +$37 to signal shield loss.
81:E2E7   8  16   STZ $0034,X       ; Clear the low shield pointer byte.
81:E2EA   8  16   STZ $0035,X       ; Clear the high byte.
81:E2ED   8  16   LDY #$0002
81:E2F0   8  16   JSL $8282D3       ; Request an effect slot with long indexes.
81:E2F4   8  16   BNE $81:E323      ; A full pool ends the loop and leaves any earlier effects alive.
81:E2F6   8  16   INC $0000,X       ; Activate this effect.
81:E2F9   8  16   LDA #$04
81:E2FB   8  16   STA $000A,X       ; Set effect ID four.
81:E2FE   8  16   TYA
81:E2FF   8  16   STA $000B,X       ; Pass the descending variant two, one or zero.
81:E302   8  16   LDA $11
81:E304   8  16   AND #$F0
81:E306   8  16   ORA $7F8300
81:E30A   8  16   STA $0011,X       ; Use the shield high nibble OR $7F8300.
81:E30D   8  16   LDA $18
81:E30F   8  16   STA $0018,X       ; Copy +$18.
81:E312   8  16   REP #$20
81:E314  16  16   LDA $05
81:E316  16  16   STA $0005,X       ; Copy shield X.
81:E319  16  16   LDA $08
81:E31B  16  16   STA $0008,X       ; Copy shield Y.
81:E31E  16  16   SEP #$20
81:E320   8  16   DEY
81:E321   8  16   BPL $81:E2F0      ; Retry while Y remains nonnegative.
81:E323   8  16   SEP #$10
81:E325   8   8   JSL $828398       ; Release the auxiliary slot.
81:E329   8   8   RTS
```

### 80:D4F9

Double the projectile selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Projectile $01 indexes the word at $80F795.
```

### 80:F7F9

Bridge the spike ball callback.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $81A799       ; Use bank $81 with short A and indexes and D on the projectile.
80:F7FD   8   8   RTS
```

### 81:A799

Dispatch the ball phase.

```asm
; Source    M   X   Instruction       Interpretation
81:A799   8   8   LDX $01
81:A79B   8   8   JSR ($A79F,X)     ; Use the even offset at +$01.
81:A79E   8   8   RTL
```

### 81:A7A5

Initialize the linked projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:A7A5   8   8   LDA #$02
81:A7A7   8   8   STA $01           ; Select flight.
81:A7A9   8   8   STA $27           ; Set health to two.
81:A7AB   8   8   STZ $28           ; Clear the response byte.
81:A7AD   8   8   LDA #$02
81:A7AF   8   8   STA $26           ; Set contact damage two.
81:A7B1   8   8   STZ $12           ; Clear the second attribute byte.
81:A7B3   8   8   REP #$10
81:A7B5   8  16   LDX $33
81:A7B7   8  16   LDA $0011,X
81:A7BA   8  16   STA $11           ; Copy flags from the linked body.
81:A7BC   8  16   LDX #$C06A
81:A7BF   8  16   STX $20           ; Use collision record $86C06A.
81:A7C1   8  16   SEP #$10
81:A7C3   8   8   JSL $8280B4       ; Update visibility.
81:A7C7   8   8   LDA #$02
81:A7C9   8   8   STA $16           ; Set sequence control two.
81:A7CB   8   8   LDA #$09
81:A7CD   8   8   JSL $848F07       ; Select sequence nine.
81:A7D1   8   8   RTS
```

### 81:A7D2

Advance flight before checking the owner and both collision directions.

```asm
; Source    M   X   Instruction       Interpretation
81:A7D2   8   8   LDX $02
81:A7D4   8   8   JSR ($A804,X)     ; Dispatch the current flight substate.
81:A7D7   8   8   JSL $8280B4       ; Refresh visibility even if a flight callback just cleared the activity word. $8283A3 preserves +$33.
81:A7DB   8   8   REP #$10
81:A7DD   8  16   LDX $33
81:A7DF   8  16   LDA $0011,X
81:A7E2   8  16   STA $11           ; Restore owner flags.
81:A7E4   8  16   LDA $0027,X
81:A7E7   8  16   AND #$7F
81:A7E9   8  16   BNE $81:A7F1      ; Nonzero low-seven owner health keeps the flight phase.
81:A7EB   8  16   LDA #$04
81:A7ED   8  16   STA $01           ; Owner death selects detachment.
81:A7EF   8  16   STZ $02           ; Enter at substate zero.
81:A7F1   8  16   SEP #$10
81:A7F3   8   8   LDA $30
81:A7F5   8   8   PHA
81:A7F6   8   8   STZ $30           ; Clear +$30 after pushing the previous byte.
81:A7F8   8   8   JSL $849B43       ; Check incoming damage.
81:A7FC   8   8   PLA
81:A7FD   8   8   STA $30           ; Restore +$30 from the stack.
81:A7FF   8   8   JSL $849B03       ; Check outgoing contact.
81:A803   8   8   RTS
```

### 81:A80C

Clamp the saved 32-way aim for a right-facing launch.

```asm
; Source    M   X   Instruction       Interpretation
81:A80C   8   8   LDA #$02
81:A80E   8   8   STA $02           ; Prepare extension.
81:A810   8   8   LDA $35
81:A812   8   8   BIT $11
81:A814   8   8   BVC $81:A82B      ; BIT tests bit six of +$11. Clear means use the left branch.
81:A816   8   8   CMP #$0C
81:A818   8   8   BMI $81:A823      ; Codes below 12 still need the lower bound.
81:A81A   8   8   LDX #$0C
81:A81C   8   8   CMP #$18
81:A81E   8   8   BMI $81:A822      ; Codes 12 through 23 become 12. Codes 24 through 31 become four.
81:A820   8   8   LDX #$04
81:A822   8   8   TXA
81:A823   8   8   CMP #$04
81:A825   8   8   BPL $81:A83E      ; A result at least four is ready for lookup.
81:A827   8   8   LDA #$04
81:A829   8   8   BRA $81:A83E      ; Use four for codes zero through three.
```

### 81:A82B

Clamp the opposite launch to codes 20 through 28.

```asm
; Source    M   X   Instruction       Interpretation
81:A82B   8   8   CMP #$1C
81:A82D   8   8   BMI $81:A831      ; Codes below 28 skip the upper cap.
81:A82F   8   8   LDA #$1C
81:A831   8   8   CMP #$14
81:A833   8   8   BPL $81:A83E      ; Keep values in range.
81:A835   8   8   LDX #$14
81:A837   8   8   CMP #$08
81:A839   8   8   BPL $81:A83D      ; Codes eight through 19 become 20. Codes zero through seven become 28.
81:A83B   8   8   LDX #$1C
81:A83D   8   8   TXA
```

### 81:A83E

Double two signed table components and derive nonnegative step bytes.

```asm
; Source    M   X   Instruction       Interpretation
81:A83E   8   8   ASL A
81:A83F   8   8   ASL A
81:A840   8   8   TAX
81:A841   8   8   STZ $0B           ; Clear the sign selector before the word increments.
81:A843   8   8   REP #$21
81:A845  16   8   LDA $EEB7,X       ; Use four bytes per code at $86EEB7.
81:A848  16   8   ASL A
81:A849  16   8   STA $1A           ; Store twice the X component.
81:A84B  16   8   BPL $81:A855      ; Nonnegative X skips sign handling.
81:A84D  16   8   INC $0B           ; Add two to the selector for negative X and negate A to get its magnitude.
81:A84F  16   8   INC $0B
81:A851  16   8   EOR #$FFFF
81:A854  16   8   INC A
81:A855  16   8   LSR A
81:A856  16   8   LSR A
81:A857  16   8   LSR A
81:A858  16   8   LSR A
81:A859  16   8   LSR A
81:A85A  16   8   LSR A
81:A85B  16   8   SEP #$20
81:A85D   8   8   STA $1F           ; X step is absolute VX shifted right six. Code eight gives VX $0400 and step $10.
81:A85F   8   8   REP #$20
81:A861  16   8   CLC
81:A862  16   8   LDA $EEB9,X       ; Read the Y word two bytes past X.
81:A865  16   8   ASL A
81:A866  16   8   STA $1C           ; Store twice the Y component.
81:A868  16   8   BPL $81:A876      ; Nonnegative Y skips sign handling.
81:A86A  16   8   INC $0B           ; Add four for negative Y and negate A for its magnitude.
81:A86C  16   8   INC $0B
81:A86E  16   8   INC $0B
81:A870  16   8   INC $0B
81:A872  16   8   EOR #$FFFF
81:A875  16   8   INC A
81:A876  16   8   LSR A
81:A877  16   8   LSR A
81:A878  16   8   LSR A
81:A879  16   8   LSR A
81:A87A  16   8   LSR A
81:A87B  16   8   LSR A
81:A87C  16   8   SEP #$20
81:A87E   8   8   STA $1E           ; Y step is absolute VY shifted right six.
81:A880   8   8   LDA #$25
81:A882   8   8   STA $03           ; Set the outward counter to 37.
81:A884   8   8   JSR $A96F         ; Attempt to allocate all five chain links.
81:A887   8   8   BNE $81:A897      ; Only Z clear reports a complete chain.
81:A889   8   8   REP #$10
81:A88B   8  16   LDX $33
81:A88D   8  16   INC $0036,X       ; On failure, increment owner +$36 to leave the throw wait.
81:A890   8  16   SEP #$10
81:A892   8   8   JSL $8283A3       ; Release this projectile.
81:A896   8   8   RTS
```

### 81:A897

Start the linked extension.

```asm
; Source    M   X   Instruction       Interpretation
81:A897   8   8   LDA #$02
81:A899   8   8   STA $16           ; Reset sequence control to two.
81:A89B   8   8   LDA #$09
81:A89D   8   8   JSL $848F07       ; Restart sequence nine.
81:A8A1   8   8   RTS
```

### 81:A8A2

Decrement before each extension step.

```asm
; Source    M   X   Instruction       Interpretation
81:A8A2   8   8   DEC $03
81:A8A4   8   8   BNE $81:A8AF      ; Values 36 through one move the ball. Zero starts the pause.
81:A8A6   8   8   LDA #$04
81:A8A8   8   8   STA $02           ; Select pause.
81:A8AA   8   8   LDA #$10
81:A8AC   8   8   STA $03           ; Load 16 updates.
81:A8AE   8   8   RTS
```

### 81:A8AF

Integrate outward and reposition all five links.

```asm
; Source    M   X   Instruction       Interpretation
81:A8AF   8   8   JSR $AB03         ; Call the velocity-sign dispatcher.
81:A8B2   8   8   JMP $A9C4         ; Tail-call the integer link placement routine.
```

### 81:A8B5

After 16 pause updates reverse the current velocity words.

```asm
; Source    M   X   Instruction       Interpretation
81:A8B5   8   8   DEC $03
81:A8B7   8   8   BNE $81:A8D5      ; No translation while the counter is nonzero.
81:A8B9   8   8   LDA #$06
81:A8BB   8   8   STA $02           ; Select retraction.
81:A8BD   8   8   LDA #$25
81:A8BF   8   8   STA $03           ; Reload 37.
81:A8C1   8   8   REP #$20
81:A8C3  16   8   LDA $1A
81:A8C5  16   8   EOR #$FFFF
81:A8C8  16   8   INC A
81:A8C9  16   8   STA $1A           ; Negate current VX.
81:A8CB  16   8   LDA $1C
81:A8CD  16   8   EOR #$FFFF
81:A8D0  16   8   INC A
81:A8D1  16   8   STA $1C           ; Negate current VY. The sign selector and step bytes retain their outward settings.
81:A8D3  16   8   SEP #$20
81:A8D5   8   8   RTS
```

### 81:A8D6

Decrement before each return step and signal completion at zero.

```asm
; Source    M   X   Instruction       Interpretation
81:A8D6   8   8   DEC $03
81:A8D8   8   8   BNE $81:A8E5      ; Again take 36 integration calls without a distance comparison.
81:A8DA   8   8   REP #$10
81:A8DC   8  16   LDX $33
81:A8DE   8  16   INC $0036,X       ; Increment owner +$36 when the counter expires.
81:A8E1   8  16   SEP #$10
81:A8E3   8   8   BRA $81:A955      ; Use direct link release.
```

### 81:A8E5

Retract using the original acceleration signs.

```asm
; Source    M   X   Instruction       Interpretation
81:A8E5   8   8   JSR $AB03         ; Integrate once.
81:A8E8   8   8   JMP $A9C4         ; Tail-call link placement.
```

### 81:A8EB

Dispatch a detached or retiring projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:A8EB   8   8   LDX $02
81:A8ED   8   8   JMP ($A8F0,X)     ; Use +$02 as an even offset.
```

### 81:A8F6

Launch the ball and five links separately after losing the owner.

```asm
; Source    M   X   Instruction       Interpretation
81:A8F6   8   8   LDA #$02
81:A8F8   8   8   STA $02           ; Select detached motion.
81:A8FA   8   8   LDA $11
81:A8FC   8   8   AND #$F0
81:A8FE   8   8   ORA $7F8300
81:A902   8   8   STA $11           ; Merge high flags with $7F8300.
81:A904   8   8   REP #$20
81:A906  16   8   LDA #$0300
81:A909  16   8   BIT $10
81:A90B  16   8   BVS $81:A910      ; Word BIT at +$10 tests bit six of +$11. Keep positive X if set.
81:A90D  16   8   LDA #$FD00
81:A910  16   8   STA $1A           ; Set VX to plus or minus $0300.
81:A912  16   8   LDA #$0300
81:A915  16   8   STA $1C           ; Set VY to $0300.
81:A917  16   8   SEP #$20
81:A919   8   8   STZ $1F           ; No X acceleration.
81:A91B   8   8   LDA #$40
81:A91D   8   8   STA $1E           ; Subtract $40 vertically per step.
81:A91F   8   8   REP #$10
81:A921   8  16   LDY #$0008
81:A924   8  16   LDX $29,Y
81:A926   8  16   LDA #$04
81:A928   8  16   STA $0001,X       ; Set the addressed link phase to four.
81:A92B   8  16   STZ $0002,X       ; Start detached link motion at substate zero.
81:A92E   8  16   TYA
81:A92F   8  16   STA $000B,X       ; Pass the even pointer offset as the launch variant.
81:A932   8  16   DEY
81:A933   8  16   DEY
81:A934   8  16   BPL $81:A924      ; Loop through offsets eight, six, four, two and zero.
81:A936   8  16   SEP #$10
81:A938   8   8   JSL $8280B4       ; Refresh ball visibility.
81:A93C   8   8   RTS
```

### 81:A93D

Cull a detached ball on alternating updates.

```asm
; Source    M   X   Instruction       Interpretation
81:A93D   8   8   LDA $0B9C
81:A940   8   8   LSR A
81:A941   8   8   BCC $81:A950      ; Even $0B9C skips the visibility test.
81:A943   8   8   JSL $8280B4       ; Refresh visibility on odd values.
81:A947   8   8   LDA $0E
81:A949   8   8   BNE $81:A950      ; A visible ball keeps moving.
81:A94B   8   8   JSL $8283A3       ; Clear the words at offsets zero, two, $0E and $2C when +$0E is zero.
81:A94F   8   8   RTS
```

### 81:A950

Move the detached ball.

```asm
; Source    M   X   Instruction       Interpretation
81:A950   8   8   JSL $828174       ; Integrate and subtract step bytes.
81:A954   8   8   RTS
```

### 81:A955

Request direct release of all links and free the ball.

```asm
; Source    M   X   Instruction       Interpretation
81:A955   8   8   REP #$10
81:A957   8  16   LDY #$0008
81:A95A   8  16   LDX $29,Y
81:A95C   8  16   LDA #$04
81:A95E   8  16   STA $0001,X       ; Select terminal phase four on the link.
81:A961   8  16   STA $0002,X       ; Set substate four for immediate release, bypassing detached flight.
81:A964   8  16   DEY
81:A965   8  16   DEY
81:A966   8  16   BPL $81:A95A      ; Repeat for all five pointers.
81:A968   8  16   SEP #$10
81:A96A   8   8   JSL $8283A3       ; Retire the projectile.
81:A96E   8   8   RTS
```

### 81:A96F

Reserve five effect slots in descending pointer order.

```asm
; Source    M   X   Instruction       Interpretation
81:A96F   8   8   REP #$10
81:A971   8  16   LDY #$0008
81:A974   8  16   JSL $8282D3       ; Request one of 31 $20-byte effect slots from $1928 through $1CE8. The allocator preserves Y and returns X16.
81:A978   8  16   BNE $81:A9B3      ; Nonzero status triggers rollback of earlier links.
81:A97A   8  16   INC $0000,X       ; Activate this link.
81:A97D   8  16   LDA #$05
81:A97F   8  16   STA $000A,X       ; Use effect ID five.
81:A982   8  16   LDA $18
81:A984   8  16   STA $0018,X       ; Copy +$18.
81:A987   8  16   LDA $11
81:A989   8  16   STA $0011,X       ; Copy launch flags.
81:A98C   8  16   REP #$21
81:A98E  16  16   LDA #$0004
81:A991  16  16   BIT $10
81:A993  16  16   BVC $81:A998      ; Keep positive four for a left-facing launch.
81:A995  16  16   LDA #$FFFC
81:A998  16  16   ADC $05
81:A99A  16  16   STA $0005,X       ; Place link X four pixels toward the owner from the ball.
81:A99D  16  16   LDA $08
81:A99F  16  16   STA $0008,X       ; Copy ball Y.
81:A9A2  16  16   TDC
81:A9A3  16  16   STA $000C,X       ; Publish the ball address at link +$0C.
81:A9A6  16  16   SEP #$20
81:A9A8   8  16   STX $29,Y         ; Store the 16-bit link address at ball +$29 plus Y. The center pointer at +$29 is filled last.
81:A9AA   8  16   DEY
81:A9AB   8  16   DEY
81:A9AC   8  16   BPL $81:A974      ; Repeat through offset zero.
81:A9AE   8  16   LDA #$01          ; A equal to one returns Z clear after restoring short indexes.
81:A9B0   8  16   SEP #$10
81:A9B2   8   8   RTS
```

### 81:A9B3

Undo a partial chain allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:A9B3   8  16   CPY #$0008
81:A9B6   8  16   BEQ $81:A9C1      ; Y equal to eight means no earlier link remains to undo.
81:A9B8   8  16   INY
81:A9B9   8  16   INY
81:A9BA   8  16   LDX $29,Y
81:A9BC   8  16   STZ $0000,X       ; Clear the activity byte of the preceding successful slot.
81:A9BF   8  16   BRA $81:A9B3      ; Continue in reverse allocation order.
```

### 81:A9C1

Report an incomplete chain.

```asm
; Source    M   X   Instruction       Interpretation
81:A9C1   8  16   SEP #$12          ; Force short indexes and Z set.
81:A9C3   8   8   RTS
```

### 81:A9C4

Compute unsigned axis distances from a moving anchor and divide each by six.

```asm
; Source    M   X   Instruction       Interpretation
81:A9C4   8   8   REP #$31
81:A9C6  16  16   LDY $33
81:A9C8  16  16   LDA #$0008
81:A9CB  16  16   BIT $10
81:A9CD  16  16   BVS $81:A9D2      ; Use owner X plus eight for right-facing, minus eight otherwise.
81:A9CF  16  16   LDA #$FFF8
81:A9D2  16  16   ADC $0005,Y
81:A9D5  16  16   STA $0000         ; Store anchor X at absolute $0000.
81:A9D8  16  16   LDA $0008,Y
81:A9DB  16  16   STA $0002         ; Store owner Y at $0002.
81:A9DE  16  16   SEP #$10
81:A9E0  16   8   LDA $05
81:A9E2  16   8   SEC
81:A9E3  16   8   SBC $0000
81:A9E6  16   8   BPL $81:A9EC      ; Nonnegative X difference is already a magnitude.
81:A9E8  16   8   EOR #$FFFF
81:A9EB  16   8   INC A
81:A9EC  16   8   STA $4204         ; Load the 16-bit hardware dividend.
81:A9EF  16   8   LDX #$06
81:A9F1  16   8   STX $4206         ; Start division by six with an eight-bit write.
81:A9F4  16   8   LDA $08
81:A9F6  16   8   SEC
81:A9F7  16   8   SBC $0002
81:A9FA  16   8   BPL $81:AA00      ; Keep a nonnegative Y difference as is.
81:A9FC  16   8   EOR #$FFFF
81:A9FF  16   8   INC A
81:AA00  16   8   STA $0006         ; Save the absolute Y difference.
81:AA03  16   8   NOP
81:AA04  16   8   LDA $4214
81:AA07  16   8   STA $0004         ; Keep the integer X quotient at $0004.
81:AA0A  16   8   LDA $0006
81:AA0D  16   8   STA $4204         ; Set the new dividend to the absolute Y difference.
81:AA10  16   8   STX $4206         ; Again divide by six.
81:AA13  16   8   REP #$10
81:AA15  16  16   LDX #$0000
81:AA18  16  16   LDA $05
81:AA1A  16  16   CMP $0000
81:AA1D  16  16   BPL $81:AA2C      ; Ball X at or above the anchor value leaves the selector at zero.
81:AA1F  16  16   INX
81:AA20  16  16   INX
81:AA21  16  16   STA $0008         ; Otherwise add two to X and save ball X as the lower coordinate.
81:AA24  16  16   LDA $0000
81:AA27  16  16   STA $000A         ; Save the larger anchor X.
81:AA2A  16  16   BRA $81:AA35      ; Join the Y sort.
```

### 81:AA2C

Sort both endpoint pairs for sign-independent spacing.

```asm
; Source    M   X   Instruction       Interpretation
81:AA2C  16  16   STA $000A         ; Store ball X as the larger value.
81:AA2F  16  16   LDA $0000
81:AA32  16  16   STA $0008         ; Store anchor X as the lower value.
81:AA35  16  16   LDA $4214
81:AA38  16  16   STA $0006         ; Save the Y quotient at $0006.
81:AA3B  16  16   LDA $08
81:AA3D  16  16   CMP $0002
81:AA40  16  16   BPL $81:AA51      ; Ball Y at or above the anchor value leaves X unchanged.
81:AA42  16  16   INX
81:AA43  16  16   INX
81:AA44  16  16   INX
81:AA45  16  16   INX
81:AA46  16  16   STA $000C         ; Otherwise add four to X and save ball Y as the lower value.
81:AA49  16  16   LDA $0002
81:AA4C  16  16   STA $000E         ; Store the larger anchor Y.
81:AA4F  16  16   BRA $81:AA5A      ; Continue at the midpoint calculation.
```

### 81:AA51

Place the center link first and fill the two inner gaps last.

```asm
; Source    M   X   Instruction       Interpretation
81:AA51  16  16   STA $000E         ; Store ball Y as the upper numeric value.
81:AA54  16  16   LDA $0002
81:AA57  16  16   STA $000C         ; Store anchor Y as the lower numeric value.
81:AA5A  16  16   LDY $29
81:AA5C  16  16   LDA $05
81:AA5E  16  16   CLC
81:AA5F  16  16   ADC $0000
81:AA62  16  16   LSR A
81:AA63  16  16   STA $0005,Y       ; Set link +$29 X to the integer average of ball and anchor.
81:AA66  16  16   STA $0010         ; Cache midpoint X.
81:AA69  16  16   LDA $08
81:AA6B  16  16   CLC
81:AA6C  16  16   ADC $0002
81:AA6F  16  16   LSR A
81:AA70  16  16   STA $0008,Y       ; Set the same link Y to the integer average.
81:AA73  16  16   STA $0012         ; Cache midpoint Y.
81:AA76  16  16   JSR ($AA8A,X)     ; Place two outer links according to the ordering on each axis.
81:AA79  16  16   LDX $2B
81:AA7B  16  16   LDY $2F
81:AA7D  16  16   JSR $AAEC         ; Set link +$2F halfway between link +$2B and the midpoint.
81:AA80  16  16   LDX $2D
81:AA82  16  16   LDY $31
81:AA84  16  16   JSR $AAEC         ; Set link +$31 halfway between link +$2D and the midpoint.
81:AA87  16  16   SEP #$30
81:AA89   8   8   RTS
```

### 81:AA92

For equal axis ordering, pair the two minima and the two maxima.

```asm
; Source    M   X   Instruction       Interpretation
81:AA92  16  16   LDY $2B
81:AA94  16  16   LDA $0008
81:AA97  16  16   CLC
81:AA98  16  16   ADC $0004
81:AA9B  16  16   STA $0005,Y       ; Link +$2B X is minimum X plus X quotient.
81:AA9E  16  16   LDA $000C
81:AAA1  16  16   CLC
81:AAA2  16  16   ADC $0006
81:AAA5  16  16   STA $0008,Y       ; Its Y is minimum Y plus Y quotient.
81:AAA8  16  16   LDY $2D
81:AAAA  16  16   LDA $000A
81:AAAD  16  16   SEC
81:AAAE  16  16   SBC $0004
81:AAB1  16  16   STA $0005,Y       ; Link +$2D X is maximum X minus X quotient.
81:AAB4  16  16   LDA $000E
81:AAB7  16  16   SEC
81:AAB8  16  16   SBC $0006
81:AABB  16  16   STA $0008,Y       ; Its Y is maximum Y minus Y quotient.
81:AABE  16  16   RTS
```

### 81:AABF

For opposite ordering, pair minimum X with maximum Y.

```asm
; Source    M   X   Instruction       Interpretation
81:AABF  16  16   LDY $2B
81:AAC1  16  16   LDA $0008
81:AAC4  16  16   CLC
81:AAC5  16  16   ADC $0004
81:AAC8  16  16   STA $0005,Y       ; Link +$2B takes minimum X plus X quotient.
81:AACB  16  16   LDA $000E
81:AACE  16  16   SEC
81:AACF  16  16   SBC $0006
81:AAD2  16  16   STA $0008,Y       ; It takes maximum Y minus Y quotient.
81:AAD5  16  16   LDY $2D
81:AAD7  16  16   LDA $000A
81:AADA  16  16   SEC
81:AADB  16  16   SBC $0004
81:AADE  16  16   STA $0005,Y       ; Link +$2D takes maximum X minus X quotient.
81:AAE1  16  16   LDA $000C
81:AAE4  16  16   CLC
81:AAE5  16  16   ADC $0006
81:AAE8  16  16   STA $0008,Y       ; It takes minimum Y plus Y quotient.
81:AAEB  16  16   RTS
```

### 81:AAEC

Average an outer link and the center using word sums and logical shifts.

```asm
; Source    M   X   Instruction       Interpretation
81:AAEC  16  16   LDA $0005,X
81:AAEF  16  16   CLC
81:AAF0  16  16   ADC $0010
81:AAF3  16  16   LSR A
81:AAF4  16  16   STA $0005,Y       ; Write the truncated X average to the Y-indexed slot.
81:AAF7  16  16   LDA $0008,X
81:AAFA  16  16   CLC
81:AAFB  16  16   ADC $0012
81:AAFE  16  16   LSR A
81:AAFF  16  16   STA $0008,Y       ; Write the truncated Y average.
81:AB02  16  16   RTS
```

### 81:AB03

Choose how the launch magnitudes modify the current velocity.

```asm
; Source    M   X   Instruction       Interpretation
81:AB03   8   8   LDX $0B
81:AB05   8   8   JMP ($AB08,X)     ; Dispatch on the even sign selector at +$0B.
```

### 81:AB10

Subtract both steps before integrating.

```asm
; Source    M   X   Instruction       Interpretation
81:AB10   8   8   JSL $828174       ; The helper saves P, changes both velocity words, then joins the integration at $82820B.
81:AB14   8   8   RTS
```

### 81:AB15

Add X step and subtract Y step before integrating.

```asm
; Source    M   X   Instruction       Interpretation
81:AB15   8   8   JSL $828195       ; The helper saves P, changes both velocity words, then joins the integration at $82820B.
81:AB19   8   8   RTS
```

### 81:AB1A

Subtract X step and add Y step before integrating.

```asm
; Source    M   X   Instruction       Interpretation
81:AB1A   8   8   JSL $8281B2       ; The helper saves P, changes both velocity words, then joins the integration at $82820B.
81:AB1E   8   8   RTS
```

### 81:AB1F

Add both steps before integrating.

```asm
; Source    M   X   Instruction       Interpretation
81:AB1F   8   8   JSL $8281CF       ; The helper saves P, changes both velocity words, then joins the integration at $82820B.
81:AB23   8   8   RTS
```

### 80:D36B

Double the active effect selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Effect ID five selects the word at $80F3D9.
```

### 80:F470

Bridge the chain link to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F470   8   8   JSL $81EF6B       ; Enter with D on the effect and short registers.
80:F474   8   8   RTS
```

### 81:EF6B

Dispatch an individual link.

```asm
; Source    M   X   Instruction       Interpretation
81:EF6B   8   8   LDX $01
81:EF6D   8   8   JSR ($EF71,X)     ; Use +$01 as an even offset.
81:EF70   8   8   RTL
```

### 81:EF77

Initialize the link.

```asm
; Source    M   X   Instruction       Interpretation
81:EF77   8   8   LDA #$02
81:EF79   8   8   STA $01           ; Select tracking.
81:EF7B   8   8   STZ $12           ; Clear the second attribute byte.
81:EF7D   8   8   JSL $8280B4       ; Refresh visibility.
81:EF81   8   8   LDA #$02
81:EF83   8   8   STA $16           ; Select sequence group two.
81:EF85   8   8   LDA #$0A
81:EF87   8   8   JSL $848F07       ; Start sequence ten.
81:EF8B   8   8   RTS
```

### 81:EF8C

Inherit ball attributes while the ball supplies coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:EF8C   8   8   JSL $8280B4       ; Refresh visibility.
81:EF90   8   8   REP #$10
81:EF92   8  16   LDX $0C
81:EF94   8  16   LDA $0011,X
81:EF97   8  16   STA $11           ; Copy ball flags through the 16-bit pointer at +$0C.
81:EF99   8  16   SEP #$10
81:EF9B   8   8   RTS
```

### 81:EF9C

Distinguish direct cleanup from independent motion.

```asm
; Source    M   X   Instruction       Interpretation
81:EF9C   8   8   LDX $02
81:EF9E   8   8   JMP ($EFA1,X)     ; The projectile writes +$02 to zero on detachment and four on normal return.
```

### 81:EFA7

Launch a detached chain link with overlapping velocity pairs.

```asm
; Source    M   X   Instruction       Interpretation
81:EFA7   8   8   LDA #$02
81:EFA9   8   8   STA $02           ; Select independent motion.
81:EFAB   8   8   LDA $11
81:EFAD   8   8   AND #$F0
81:EFAF   8   8   ORA $7F8300
81:EFB3   8   8   STA $11           ; Merge the high nibble with $7F8300.
81:EFB5   8   8   LDA $0B
81:EFB7   8   8   TAX
81:EFB8   8   8   REP #$20
81:EFBA  16   8   LDA $DBC8,X       ; Use the even variant directly as a byte offset into $86DBC8.
81:EFBD  16   8   BIT $10
81:EFBF  16   8   BVS $81:EFC5      ; Keep positive X for right-facing links, otherwise negate the word.
81:EFC1  16   8   EOR #$FFFF
81:EFC4  16   8   INC A
81:EFC5  16   8   STA $1A           ; Store the horizontal component.
81:EFC7  16   8   LDA $DBCA,X
81:EFCA  16   8   STA $1C           ; Use the next word as the vertical component. Adjacent variants share one table word.
81:EFCC  16   8   SEP #$20
81:EFCE   8   8   STZ $1F           ; Clear the X step.
81:EFD0   8   8   LDA #$40
81:EFD2   8   8   STA $1E           ; Decrease VY by $40 per integration.
81:EFD4   8   8   JSL $8280B4       ; Update visibility.
81:EFD8   8   8   RTS
```

### 81:EFD9

Update independent link motion and check visibility on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
81:EFD9   8   8   LDA $0B9C
81:EFDC   8   8   LSR A
81:EFDD   8   8   BCC $81:EFE7      ; Even $0B9C skips visibility.
81:EFDF   8   8   JSL $8280B4       ; Refresh visibility.
81:EFE3   8   8   LDA $0E
81:EFE5   8   8   BEQ $81:EFEC      ; Zero +$0E releases the effect.
81:EFE7   8   8   JSL $828174       ; Apply the vertical step and integrate.
81:EFEB   8   8   RTS
```

### 81:EFEC

Retire a link.

```asm
; Source    M   X   Instruction       Interpretation
81:EFEC   8   8   JSL $828398       ; Clear the words at offsets zero, two and $0E.
81:EFF0   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/Hoganmer/Hoganmer.cs`
- `XSharp/Engine/Entities/Enemies/Hoganmer/HoganmerShieldHitbox.cs`
- `XSharp/Engine/Entities/Enemies/Hoganmer/HoganmerSpikeBall.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- The chain allocation and detach probes fix slot pressure and camera position. Natural activation, collision, damage and the preceding owner loss remain unmeasured. Stage $0A uses package 10.xlevel. The reviewed body does not branch on its original +$0B before the fatal write. BaseEngine.AddHoganmer also accepts subid but passes only Origin. Earlier streaming or shared handling of bit $80 was not established.
- Hoganmer.cs uses a 60-frame initial idle minimum and max-axis distance 85, faces each idle update and releases at frame 18. The ROM distinguishes the initial attack countdown from the facing timer, tests a temporary overlap record and releases on a sequence flag. HoganmerShieldHitbox sets Invincible and the body has no corresponding shield-loss jump state. Exact damage sources and script durations still require separate checks.
- The host throws from a 10-pixel offset with a normalized direction and turns around at a traveled distance of 122. Native launch uses 20 pixels, a saved angle, a word table and decrement-before-motion timers. At angle 8 with a stationary owner and no interruption, 36 horizontal integrations sum to 26208 subpixels (102.375 pixels) beyond launch. This is arithmetic, not a recorded trajectory. The five host chain animations do not model partial native slot failure.
- Program-bank pointers are decoded separately from data tables. Reset selects DBR $86 at $80801B through $80801E. Data offsets refer to that bank and its LoROM mirror $06. The shared allocator and physics contracts were checked statically. Their complete internals and alternate scheduling are outside this actor note.
- The auxiliary controller can take damage and detach. Guard and movement back up and restore a byte at +$30, the adjacent slot activity at this stride. The visibility refresh, subsequent owner read and contact pass after a projectile substate returns are present even after local release. No test exercised simultaneous owner death and failed chain allocation.
