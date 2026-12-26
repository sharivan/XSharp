# X3 — Dr. Doppler staging, combat, linked actors and defeat

X3 USA revision 00, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The boss roster and the extractor catalog identify selector $48 as Dr. Doppler. The $80:FA2F directory slot $80:FABF reaches $80:FC6F and calls $13:D58A. The five-byte record at $06:E3F1 agrees with the listed assembly, resource, HP and receiver. Stage $0C contains exactly two located type 3 placements. Index 53 at $3C:FA0B has parameter 1, flags 4 and coordinates (2512,1088). It stages a 96-byte range and later retires by camera bounds. Index 56 at $3C:FA23 has parameter 0, flags 0 and coordinates (2688,1152). It runs the encounter and replaces its coordinates with camera position plus (208,168). Both entries match the native events in 12.xlevel. The camera marker does not instantiate the body. The introduction waits for two completion bits, dialogue, script markers and an HP fill. Combat checks outstanding weapons before the watch timer, pauses the recovery countdown while stepping HP and alternates three shot attempts with a rising traversal. The projectile and effect controllers use distinct link offsets and different update order. Defeat accounts for landing, two further range transitions, a resource change and dialogue before writing progression. The checked XSharp boss module and enemy roster have no dedicated selector $48 implementation. The level retains both original object records.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$00 | 1 | Active byte. Ordinary pool dispatch tests nonzero. Restricted scanning also tests bit seven. | `80:DCC8`, `80:DCEA`, `80:DCEE` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$01 | 1 | Body mode as an even byte offset. Zero introduces, two fights, four runs defeat. Six, eight and ten handle external reactions. The nonzero-parameter placement bypasses this dispatch. | `13:D58E`, `13:D624`, `13:D74A`, `13:D79B` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$02 | 1 | One-time latch on the staging placement. Body introduction offsets 0,2,4. Combat action 0 watches or heals, 2 fires the volley, 4 traverses. | `13:D59F`, `13:D5CD`, `13:D607`, `13:D76A`, `13:D803` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$03 | 1 | Even substate indexed within the current action. During traversal $08 rises, $0A prepares horizontal motion, $0C travels, $0E delays, $10 falls and $12 waits on landing. | `13:D694`, `13:D7D6`, `13:D889`, `13:D8DB`, `13:D7C3` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$05 | 2 | Integer X in pixels. Body setup replaces the event coordinate with camera X + 208. The fractional byte is separate at +$04. | `13:D64A`, `13:DC2C`, `13:DC8F` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$08 | 2 | Integer Y in pixels. Body setup replaces the event coordinate with camera Y + 168. The fractional byte is separate at +$07. | `13:D653`, `13:DC31`, `13:DC94` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$0A | 1 | Type 3 selector $48. Dispatch uses twice the ID, while initialization uses five times ID minus five. | `80:DD20`, `02:E160` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$0B | 1 | Full event parameter. Zero selects the body. Any nonzero byte selects the staging actor. Only zero and one occur at the two located placements. | `13:D58A` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$0F | 1 | Script status. Bit six triggers marker-based attempts. Bit seven is the end test. During introduction the end test can run on the same visit as the attempt, unlike the recovery and volley tail calls. | `13:D70C`, `13:D717`, `13:D81D`, `13:D8AD`, `13:D8B8` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$11 | 1 | Initial value $29. Facing bit six chooses direction. Mask $0E is cleared on a hit. Saved flags are merged into child fields. | `13:D63E`, `13:D795`, `13:D976`, `13:DC21`, `13:DC86` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$12 | 1 | Body submission selector six. | `13:D63A` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$16 | 1 | Assembly selected by the ID record, initially $94. Set to $BA after the defeat resource wait. | `02:E191`, `13:DADF`, `13:DC16`, `13:DC7C` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$18 | 1 | Cleared at body placement and copied to both types of child. | `13:D636`, `13:DC1C`, `13:DC81` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$1A | 2 | Signed X velocity in 1/256 pixel per admitted movement visit. The traversal starts at plus or minus 64, increases magnitude by 64 and skips acceleration when magnitude is exactly 768. | `13:D97E`, `13:D986`, `13:D9A7`, `13:D9BC`, `13:D9C4`, `13:D9E9` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$1C | 2 | Signed upward velocity in 1/256 pixel per visit, seeded at 256 during traversal. Integration precedes the speed increment. Falling starts at zero. | `13:D931`, `13:D933`, `13:D958`, `13:D962`, `13:D9EB` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$1E | 1 | Downward acceleration byte, 64 in both fall preparations. | `13:D7AD`, `13:D9F1`, `02:D6FC` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$1F | 1 | Horizontal acceleration byte subtracted from speed by the shared fall service. The common initializer clears it together with +$1E. | `02:E177`, `02:D70A` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$20 | 2 | Offset $EA6F in the normal data bank $06. The two five-byte descriptors are centered with half extents 18 and 24 and final bytes zero and four. | `13:D658` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$22 | 2 | Previous integer X, saved by ordinary pool dispatch. | `80:DD14` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$24 | 2 | Previous integer Y, saved by ordinary pool dispatch. | `80:DD18` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$26 | 1 | Contact damage six from the common record. | `02:E182` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$27 | 1 | HP byte. The fill uses low seven bits and writes bit seven, the no-contact defeat check tests the whole byte, and recovery increments the whole byte before comparing its low seven bits. | `02:E187`, `13:D634`, `13:D73D`, `13:D77B`, `13:D80C`, `13:D845`, `13:D866` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$28 | 1 | Receiver class. Staging writes two. The body uses $1E and switches temporarily to one on hit. | `13:D5A5`, `13:D616`, `13:D752`, `13:D791`, `02:DF87` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$2B | 1 | Terrain result bits after $04:C0F7. Mask three for either side, four for floor and eight for ceiling. | `13:D948`, `13:D99F`, `13:DA02`, `13:DA41` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$2F | 1 | Airborne flag. Set before ascent and cleared on landing. Defeat waits for terrain contact only if this flag was set. | `13:D937`, `13:DA0C`, `13:DA35`, `13:DA4A` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$30 | 1 | Parameter-one initialization writes two. Body mode six decrements this reaction timer unless +$33 is negative. | `13:D5A7`, `13:D5E9` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$31 | 2 | Relative table base $F3EB for frame changes. $04:BCA2 tests +$17 bit seven and temporarily selects DB $05 at $04:BCB6. $04:BCCF reads an indexed word through +$31 and adds the same base. | `13:D65D`, `04:BCCF`, `04:BCD1` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$33 | 1 | Reaction flags. A set high bit skips the local timer. | `13:D5E5` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$36 | 1 | Attempt latch for the introduction, recovery effect and volley. Reused while stepping HP to the target. | `13:D712`, `13:D823`, `13:D834`, `13:D85C`, `13:D870`, `13:D8B3` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$37 | 1 | Hit counter, loaded with 96. The flash service restores the receiver when the decrement reaches zero. | `13:D628`, `13:D78D`, `02:DF7C` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$38 | 1 | Saved display bits $29, merged on flash, defeat and child creation. | `13:D640`, `02:DF78`, `13:DA55`, `13:DC23`, `13:DC88` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$39 | 1 | General countdown. The code uses different zero conditions for delays, the two-step HP fill, the 120-visit watch, the 90-count recovery window and the wall delay. | `13:D6C7`, `13:D72A`, `13:D7EB`, `13:D832`, `13:D9CC`, `13:D9DF`, `13:DB86` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$3A | 1 | Full HP reference then byte recovery target, or a signed volley repeat count. Defeat resets and reuses it as its independent even dispatch cursor. | `13:D80E`, `13:D85A`, `13:D896`, `13:D8CB`, `13:D7A1`, `13:DA22` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$3B | 1 | First defeat delay. Set to 60 and tested before decrement. | `13:DA4E`, `13:DAAA`, `13:DAAE` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$3C | 1 | Queued combat action. Set to two initially and after landing, four after the volley. A recovery interval preserves the queue. | `13:D748`, `13:D801`, `13:D882`, `13:D8D4`, `13:DA1B` |
| Type 3 slot D = $0D18 + $40*n, 0 <= n < 15 | +$0C | 2 | Optional stage marker offset in bank $7E. Only a nonzero value leads to the marker clear when the nonzero-parameter slot leaves range. | `02:D91B`, `02:D924` |
| Shared low WRAM | $0040 | 1 | Task busy flag. Body placement setup and the later defeat resource switch both require zero. | `13:D62E`, `13:DAD8` |
| Shared low WRAM | $00A1 | 1 | Set after overwriting a working range. | `13:D5CA`, `13:D684`, `13:DB15` |
| Shared low WRAM | $03A0 | 96 | The staging placement saves this range to $7F:C9E0 and zeros the original. | `13:D5AC`, `13:D5B5`, `13:D5BF` |
| Shared low WRAM | $0480 | 64 | Startup saves and clears the first 32 bytes. Defeat saves and fills all 64. | `13:D666`, `13:D66F`, `13:D679`, `13:DAF6`, `13:DAFF`, `13:DB0A` |
| Shared low WRAM | $09CB | 1 | Transition cadence uses the low three bits. Linked projectile submission tests bit zero. | `13:DB96`, `05:B2EF` |
| Shared low WRAM | $09CC | 1 | Recovery increments HP on phase zero of four. The hit flash uses bit one and the moving effect checks bit zero. | `13:D85F`, `02:DF71`, `03:DC80` |
| Shared low WRAM | $0A0D | 1 | Outstanding weapon count. Any nonzero value wins over the watch countdown without an identity check. | `13:D7F8` |
| Shared low WRAM | $0A41 | 1 | Player facing bit six becomes the opposite of the body facing at defeat. | `13:DA61`, `13:DA6E`, `13:DA71` |
| Shared low WRAM | $1E5D | 2 | Camera integer X used by both placements. | `02:D58F`, `13:D647` |
| Shared low WRAM | $1E60 | 2 | Camera integer Y used by both placements. | `02:D59E`, `13:D650` |
| Shared low WRAM | $1F18 | 1 | Object resource set request $11 during defeat. | `13:DAC1` |
| Shared low WRAM | $1F1F | 2 | Body slot base. Defeat clears both bytes after any necessary landing. | `13:D660`, `13:DA59`, `13:DA5C` |
| Shared low WRAM | $1F26 | 1 | Nonzero selects the restricted projectile pass. | `80:D9B1` |
| Shared low WRAM | $1F27 | 1 | Selects ordinary or restricted actor scanning. Both scans check for changes after each slot. | `80:D9CB`, `80:DCCF`, `80:DCFD` |
| Shared low WRAM | $1F29 | 1 | Nonzero selects the restricted effect pass. | `80:DA16` |
| Shared low WRAM | $1F36 | 1 | Progress byte incremented on the last defeat decrement. | `13:DB8F` |
| Shared low WRAM | $1F3F | 1 | Bit seven is set during active dialogue. Both speaking loops leave when it clears. | `13:D6E2`, `13:DB53` |
| Shared low WRAM | $1F50 | 1 | Dialogue condition compared with scratch $0002. Here both paths require one. | `02:E252`, `13:DB73` |
| Shared low WRAM | $1F51 | 1 | Dialogue selector checked against $1F56. | `02:E25A` |
| Shared low WRAM | $1F54 | 1 | Mode mirror written after combat decisions. Four ends both projectile variants and the recovery effect. | `13:D7BB`, `05:B280`, `05:B2A0`, `03:DC93` |
| Shared low WRAM | $1F55 | 1 | Action mirror written after contact handling. | `13:D7C0` |
| Shared low WRAM | $1F56 | 1 | Combat substate mirror observed by the linked projectile and recovery effect. Also reused for dialogue selectors $1D and $1E and subsequent changes. | `13:D6D7`, `13:D7C5`, `13:DB4A`, `02:E268`, `05:B2E8`, `05:B306`, `03:DCC3` |
| Shared low WRAM | $1F57 | 1 | Low two bits indicate completion during introduction and defeat. In combat the byte stores receiver $1E for restoration after flashing. | `13:D618`, `13:D68B`, `13:DBC7`, `13:DBE0`, `13:D754`, `02:DF84`, `13:DAA1`, `13:DB18` |
| Shared low WRAM | $1F5F | 1 | Bit seven is set by both placements and defeat. The staging exit and introduction completion can clear it independently. | `13:D5D1`, `13:D5DD`, `13:D61D`, `13:D6C2`, `13:DA52` |
| Shared low WRAM | $1FAF | 1 | Written with three at the final defeat handoff. | `13:DB8C` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$00 | 1 | Activation byte. Parameter two also sets bit six. | `13:DC09`, `05:B259` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$01 | 1 | Even mode. Two updates, four schedules removal. | `05:B1DB`, `05:B238`, `05:B26F`, `05:B289`, `05:B2A9` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$02 | 1 | Linked action. Zero waits for the marker, two tracks both coordinates, four offsets low X. | `05:B2AC`, `05:B2CD`, `05:B2FB` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$05 | 2 | Integer X. Linked action two copies a word, action four replaces only the low byte. | `13:DC2E`, `05:B225`, `05:B2DF`, `05:B325` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$08 | 2 | Integer Y. Aimed shots subtract five from only low Y. Linked action two copies the word. | `13:DC33`, `05:B22E`, `05:B2E4` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$0A | 1 | Selector $1E in the projectile directory. | `13:DC0E`, `80:DCB9` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$0B | 1 | Zero selects an aimed shot. Two selects the linked variant. | `13:DBEF`, `13:DC01`, `05:B205`, `05:B277` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$11 | 1 | Union of live and saved body flags plus two. Bit six selects offset direction. | `13:DC27`, `05:B210`, `05:B311` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$1A | 2 | Aimed X speed, twice the signed vector X component. | `05:B247` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$1C | 2 | Aimed Y speed, twice the signed vector Y component. | `05:B24D` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$20 | 2 | Descriptor offsets $EE31 and $EE35 by parameter. | `05:B21D`, `05:B25D`, `05:B261` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$26 | 1 | Contact damage six for parameter zero, eight for two. | `05:B234`, `05:B26B` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$27 | 1 | HP six for parameter zero, eight for two. | `05:B232`, `05:B269` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$28 | 1 | Allocator default three, replaced by two. Linked initialization changes it to $0D. | `02:D8FC`, `13:DC13`, `05:B265` |
| Projectile $1E at $1318 + $40*n, 0 <= n < 8 | +$3C | 2 | Parent slot address. Both constructors write it and the linked variant dereferences it with word X. | `13:DC37`, `05:B2DA`, `05:B30F` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$01 | 1 | Even mode for initialization, update or removal. | `03:DBED`, `03:DC09`, `03:DC2D`, `03:DC4C`, `03:DD6F` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$02 | 1 | Recovery substate offsets zero, two and four. | `03:DC9D`, `03:DCB6`, `03:DCF2` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$03 | 1 | Moving effect delay of 16 or ascent effect one-shot script latch. | `03:DC0D`, `03:DC6F`, `03:DC54`, `03:DD60` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$0A | 1 | Selector six in the small effect directory. | `13:DC79`, `80:DB17` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$0B | 1 | Zero moves during introduction, two follows recovery, four tracks ascent. | `13:DC6C`, `13:DC5C`, `13:DC4A`, `03:DBF8`, `03:DC5C` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$1A | 2 | Signed X speed for the moving effect or a cycling offset for recovery. | `03:DC14`, `03:DC7A`, `03:DC3C`, `03:DC3E`, `03:DCCA`, `03:DCDF` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$1C | 2 | Initial upward speed of 512 for the moving effect. | `03:DC19` |
| Effect six at $1818 + $20*n, 0 <= n < 40 | +$1E | 2 | Parent slot address used by parameters two and four. Parameter zero writes 32 only to the low byte. Motion reads +$1F as horizontal acceleration. | `13:DC9A`, `03:DC1F`, `03:DCC1`, `03:DD08`, `02:D70A` |
| ROM, ordinary DB $06 | $E3F1 | 5 | Selector $48 row. Assembly $94, resource index $9A, contact six, HP 32 and receiver $1E. Computed as $E28E + $0163. | `02:E18E`, `02:E193`, `02:E17F`, `02:E184`, `02:E189` |
| ROM, ordinary DB $06 | $EE3D | 4 | Two little-endian signed X offsets of -19 and +19 pixels. | `05:B222` |
| ROM, ordinary DB $06 | $D8BF | 8 | Four signed Y offsets of -16, 0, +16 and 0 pixels used by the recovery effect. | `03:DCD1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FABF` | `6F FC` | `80` | `80:FC6F` | `80:DD24` | ID $48 directory word, shown on the bank $80 LoROM mirror. |
| `80:FC70` | `8A D5 13` | encoded | `13:D58A` | `80:FC6F` | Long operand of the enemy bridge. |
| `13:D593` | `07 D6` | `13` | `13:D607` | `13:D590` | Introduction. |
| `13:D595` | `62 D7` | `13` | `13:D762` | `13:D590` | Combat. |
| `13:D597` | `22 DA` | `13` | `13:DA22` | `13:D590` | Defeat. |
| `13:D599` | `E5 D5` | `13` | `13:D5E5` | `13:D590` | Reaction countdown. |
| `13:D59B` | `F1 D5` | `13` | `13:D5F1` | `13:D590` | Resume. |
| `13:D59D` | `F7 D5` | `13` | `13:D5F7` | `13:D590` | External reaction. |
| `13:D60C` | `12 D6` | `13` | `13:D612` | `13:D609` | Initialize. |
| `13:D60E` | `2E D6` | `13` | `13:D62E` | `13:D609` | Wait for readiness. |
| `13:D610` | `94 D6` | `13` | `13:D694` | `13:D609` | Presentation. |
| `13:D6A5` | `AF D6` | `13` | `13:D6AF` | `13:D696` | Wait for both ranges. |
| `13:D6A7` | `CA D6` | `13` | `13:D6CA` | `13:D696` | Delay. |
| `13:D6A9` | `E2 D6` | `13` | `13:D6E2` | `13:D696` | Wait for dialogue. |
| `13:D6AB` | `08 D7` | `13` | `13:D708` | `13:D696` | Marker and child. |
| `13:D6AD` | `2A D7` | `13` | `13:D72A` | `13:D696` | Fill HP. |
| `13:D7D0` | `D6 D7` | `13` | `13:D7D6` | `13:D76C` | Watch outstanding weapons and recover HP. |
| `13:D7D2` | `89 D8` | `13` | `13:D889` | `13:D76C` | Three aimed attempts. |
| `13:D7D4` | `DB D8` | `13` | `13:D8DB` | `13:D76C` | Rise and traverse. |
| `13:D7DB` | `E5 D7` | `13` | `13:D7E5` | `13:D7D8` | Face and wait. |
| `13:D7DD` | `F8 D7` | `13` | `13:D7F8` | `13:D7D8` | Watch the count. |
| `13:D7DF` | `19 D8` | `13` | `13:D819` | `13:D7D8` | Emit an effect. |
| `13:D7E1` | `3D D8` | `13` | `13:D83D` | `13:D7D8` | Calculate and recover HP. |
| `13:D7E3` | `7E D8` | `13` | `13:D87E` | `13:D7D8` | Resume the queued action. |
| `13:D88E` | `94 D8` | `13` | `13:D894` | `13:D88B` | Start three attempts. |
| `13:D890` | `A9 D8` | `13` | `13:D8A9` | `13:D88B` | Consume a firing marker. |
| `13:D892` | `C7 D8` | `13` | `13:D8C7` | `13:D88B` | Repeat or return to watch. |
| `13:D8E0` | `F4 D8` | `13` | `13:D8F4` | `13:D8DD` | Start. |
| `13:D8E2` | `FF D8` | `13` | `13:D8FF` | `13:D8DD` | Create a linked projectile. |
| `13:D8E4` | `15 D9` | `13` | `13:D915` | `13:D8DD` | Count 60. |
| `13:D8E6` | `24 D9` | `13` | `13:D924` | `13:D8DD` | Initiate ascent. |
| `13:D8E8` | `40 D9` | `13` | `13:D940` | `13:D8DD` | Rise. |
| `13:D8EA` | `72 D9` | `13` | `13:D972` | `13:D8DD` | Prepare horizontal motion. |
| `13:D8EC` | `97 D9` | `13` | `13:D997` | `13:D8DD` | Move horizontally. |
| `13:D8EE` | `DF D9` | `13` | `13:D9DF` | `13:D8DD` | Wait at the wall. |
| `13:D8F0` | `FA D9` | `13` | `13:D9FA` | `13:D8DD` | Fall. |
| `13:D8F2` | `15 DA` | `13` | `13:DA15` | `13:D8DD` | Queue another volley. |
| `13:DA27` | `35 DA` | `13` | `13:DA35` | `13:DA24` | Wait for the floor. |
| `13:DA29` | `A6 DA` | `13` | `13:DAA6` | `13:DA24` | Delay and first transition. |
| `13:DA2B` | `D8 DA` | `13` | `13:DAD8` | `13:DA24` | Wait for resource readiness. |
| `13:DA2D` | `20 DB` | `13` | `13:DB20` | `13:DA24` | Second transition. |
| `13:DA2F` | `3D DB` | `13` | `13:DB3D` | `13:DA24` | Dialogue delay. |
| `13:DA31` | `53 DB` | `13` | `13:DB53` | `13:DA24` | Dialogue. |
| `13:DA33` | `86 DB` | `13` | `13:DB86` | `13:DA24` | Progression. |
| `13:D9D9` | `77 D5 04` | encoded | `04:D577` | `13:D9D8` | Wall impact calls the fixed shake entry. |
| `13:D767` | `64 DF 02` | encoded | `02:DF64` | `13:D766` | Combat receiver and flash timing. |
| `13:DBE7` | `DE D8 02` | encoded | `02:D8DE` | `13:DBE6` | Projectile allocator, word X on return. |
| `13:DC40` | `59 D8 02` | encoded | `02:D859` | `13:DC3F` | Small effect allocator, word X on return. |
| `13:DBBE` | `16 E0 02` | encoded | `02:E016` | `13:DBBD` | Transition service, word X offset and $0008 word count. |
| `80:F914` | `CF F9` | `80` | `80:F9CF` | `80:DCBD` | Projectile $1E handler bridge. |
| `80:F9D0` | `DB B1 05` | encoded | `05:B1DB` | `80:F9CF` | Long target for the two projectile variants. |
| `05:B1E0` | `05 B2` | `05` | `05:B205` | `05:B1DD` | Initialize projectile. |
| `05:B1E2` | `77 B2` | `05` | `05:B277` | `05:B1DD` | Update projectile. |
| `05:B1E4` | `2F B3` | `05` | `05:B32F` | `05:B1DD` | Retire projectile. |
| `05:B1E6` | `EC B1` | `05` | `05:B1EC` | `05:B1DD` | Shared reaction countdown. |
| `05:B1E8` | `F8 B1` | `05` | `05:B1F8` | `05:B1DD` | Resume at action two. |
| `05:B1EA` | `FE B1` | `05` | `05:B1FE` | `05:B1DD` | Alternate reaction. |
| `05:B20A` | `0E B2` | `05` | `05:B20E` | `05:B207` | Aimed shot setup. |
| `05:B20C` | `57 B2` | `05` | `05:B257` | `05:B207` | Linked projectile setup. |
| `05:B27C` | `80 B2` | `05` | `05:B280` | `05:B279` | Aimed shot update. |
| `05:B27E` | `A0 B2` | `05` | `05:B2A0` | `05:B279` | Linked projectile update. |
| `05:B2C1` | `C7 B2` | `05` | `05:B2C7` | `05:B2AE` | Wait for marker. |
| `05:B2C3` | `D8 B2` | `05` | `05:B2D8` | `05:B2AE` | Track parent coordinates. |
| `05:B2C5` | `06 B3` | `05` | `05:B306` | `05:B2AE` | Offset horizontally. |
| `80:F533` | `CD F5` | `80` | `80:F5CD` | `80:DB1B` | Effect six bridge. |
| `80:F5CE` | `EB DB 03` | encoded | `03:DBEB` | `80:F5CD` | Long target of the effect bridge. |
| `03:DBF2` | `F8 DB` | `03` | `03:DBF8` | `03:DBEF` | Effect initialization. |
| `03:DBF4` | `5C DC` | `03` | `03:DC5C` | `03:DBEF` | Active behavior. |
| `03:DBF6` | `72 DD` | `03` | `03:DD72` | `03:DBEF` | Release effect. |
| `03:DBFD` | `03 DC` | `03` | `03:DC03` | `03:DBFA` | Introduction effect setup. |
| `03:DBFF` | `27 DC` | `03` | `03:DC27` | `03:DBFA` | Recovery effect setup. |
| `03:DC01` | `46 DC` | `03` | `03:DC46` | `03:DBFA` | Ascent effect setup. |
| `03:DC61` | `67 DC` | `03` | `03:DC67` | `03:DC5E` | Moving introduction effect. |
| `03:DC63` | `93 DC` | `03` | `03:DC93` | `03:DC5E` | Recovery follower. |
| `03:DC65` | `06 DD` | `03` | `03:DD06` | `03:DC5E` | Ascent follower. |
| `03:DCAA` | `B0 DC` | `03` | `03:DCB0` | `03:DC9F` | Wait for marker. |
| `03:DCAC` | `BF DC` | `03` | `03:DCBF` | `03:DC9F` | Follow parent height. |
| `03:DCAE` | `FD DC` | `03` | `03:DCFD` | `03:DC9F` | End effect. |
| `03:DC68` | `F8 D6 02` | encoded | `02:D6F8` | `03:DC67` | Moving effect acceleration service. |
| `13:D9FB` | `F8 D6 02` | encoded | `02:D6F8` | `13:D9FA` | The body uses the same movement service when falling. |
| `13:D613` | `5C E1 02` | encoded | `02:E15C` | `13:D612` | Common five-byte actor initialization. |
| `13:D5D6` | `8A D5 02` | encoded | `02:D58A` | `13:D5D5` | Camera-relative lifetime check for the staging actor. |
| `13:D5E1` | `17 D9 02` | encoded | `02:D917` | `13:D5E0` | Return the nonzero-parameter placement to the stage marker system. |
| `13:D715` | `61 DC` | `13` | `13:DC61` | `13:D714` | Introduction effect attempt. |
| `13:D826` | `4F DC` | `13` | `13:DC4F` | `13:D825` | Recovery effect attempt. |
| `13:D8B6` | `E4 DB` | `13` | `13:DBE4` | `13:D8B5` | Aimed shot attempt. |
| `13:D904` | `F4 DB` | `13` | `13:DBF4` | `13:D903` | Linked projectile attempt. |
| `13:D929` | `3D DC` | `13` | `13:DC3D` | `13:D928` | Ascent effect attempt. |
| `13:D951` | `B8 DA 02` | encoded | `02:DAB8` | `13:D950` | Player Y proximity test with Y equal to 16. |
| `13:D62B` | `CA D1 04` | encoded | `04:D1CA` | `13:D62A` | Request a conditional player hold. |
| `13:D758` | `EF D1 04` | encoded | `04:D1EF` | `13:D757` | Release helper tests player action $1E. |
| `13:D7CD` | `A2 BC 04` | encoded | `04:BCA2` | `13:D7CC` | Pending frame changes use the temporary bank $05. |
| `13:D774` | `74 CB 04` | encoded | `04:CB74` | `13:D773` | Weapon contact result branches on negative, positive or zero. |
| `13:D780` | `31 CB 04` | encoded | `04:CB31` | `13:D77F` | Player contact check on the surviving zero-result path. |
| `13:D704` | `4B E2 02` | encoded | `02:E24B` | `13:D703` | Conditional change of dialogue script. |
| `05:B330` | `33 D9 02` | encoded | `02:D933` | `05:B32F` | Projectile retirement. |
| `03:DD73` | `28 D9 02` | encoded | `02:D928` | `03:DD72` | Effect retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Dispatch the actor via the regular enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X and Y at +$22 and +$24.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20          ; Use byte A and inherited byte indexes.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the high submission bit.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the ID. $48 becomes byte offset $90.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Word at $80:FA2F + $90 leads to the local bridge.
```

### 80:FC6F

Bridge from the enemy table to bank $13.

```asm
; Source    M   X   Instruction       Interpretation
80:FC6F   8   8   JSL $13D58A       ; Call the shared entry for both placements.
80:FC73   8   8   RTS               ; Return to the pool scan.
```

### 13:D58A

Split the two placements before consulting the body mode.

```asm
; Source    M   X   Instruction       Interpretation
13:D58A   8   8   LDA $0B           ; Read the entire parameter byte.
13:D58C   8   8   BNE $13:D59F      ; Any nonzero value bypasses combat dispatch. Stage $0C index 53 supplies one.
13:D58E   8   8   LDX $01           ; The zero-parameter body is index 56.
13:D590   8   8   JMP ($D593,X)     ; Use +$01 directly as an even byte offset into six local words.
```

### 13:D59F

Initialize the nonzero-parameter staging actor once.

```asm
; Source    M   X   Instruction       Interpretation
13:D59F   8   8   LDA $02
13:D5A1   8   8   BNE $13:D5D5      ; Any nonzero +$02 skips the one-time transfer.
13:D5A3   8   8   LDA #$02
13:D5A5   8   8   STA $28           ; Store two in +$28 and +$30.
13:D5A7   8   8   STA $30
13:D5A9   8   8   REP #$30          ; Use word A and indexes for the copy and clear.
13:D5AB  16  16   PHB
13:D5AC  16  16   LDX #$03A0
13:D5AF  16  16   LDY #$C9E0
13:D5B2  16  16   LDA #$005F
13:D5B5  16  16   MVN $00,$7F       ; Move $60 bytes from $00:03A0 to $7F:C9E0. Encoded bank operands are destination $7F then source $00. A is count minus one.
13:D5B8  16  16   PLB               ; Restore the data bank changed by MVN.
13:D5B9  16  16   LDX #$005E
13:D5BC  16  16   LDA #$0000
13:D5BF  16  16   STA $03A0,X       ; Clear words at $03A0 through $03FE.
13:D5C2  16  16   DEX
13:D5C3  16  16   DEX
13:D5C4  16  16   BPL $13:D5BF      ; Decrement X by two until it wraps negative.
13:D5C6  16  16   SEP #$30
13:D5C8   8   8   LDA #$01
13:D5CA   8   8   STA $00A1         ; Request an update through $00A1.
13:D5CD   8   8   STA $02           ; Use +$02 as a one-time latch.
13:D5CF   8   8   LDA #$80
13:D5D1   8   8   TSB $1F5F         ; Set bit 7 without changing other flags.
13:D5D4   8   8   RTL
```

### 13:D5D5

Retire the staging actor when it leaves camera range.

```asm
; Source    M   X   Instruction       Interpretation
13:D5D5   8   8   JSL $02D58A       ; Use the camera-relative lifetime check.
13:D5D9   8   8   BCC $13:D5E4      ; Carry clear retains the slot for camera-relative X in [-64,320) and Y in [-64,288).
13:D5DB   8   8   LDA #$80
13:D5DD   8   8   TRB $1F5F         ; Clear bit 7 of the same global byte used by the body.
13:D5E0   8   8   JML $02D917       ; Retire via the marker-clear path.
```

### 13:D5E4

Retain the helper.

```asm
; Source    M   X   Instruction       Interpretation
13:D5E4   8   8   RTL               ; No body action dispatch on this path.
```

### 13:D5E5

Handle a timed reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:D5E5   8   8   LDA $33
13:D5E7   8   8   BMI $13:D5ED      ; Negative +$33 skips the countdown.
13:D5E9   8   8   DEC $30
13:D5EB   8   8   BNE $13:D604      ; A nonzero decremented timer resumes combat immediately.
13:D5ED   8   8   JML $02DB3F       ; Otherwise pass control to the common reaction service.
```

### 13:D5F1

Resume combat.

```asm
; Source    M   X   Instruction       Interpretation
13:D5F1   8   8   LDA #$02
13:D5F3   8   8   STA $01           ; Restore mode two.
13:D5F5   8   8   BRA $13:D604      ; Join the combat path.
```

### 13:D5F7

Handle the alternate shared reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:D5F7   8   8   JSL $02DDFE       ; Call the shared alternate reaction service.
13:D5FB   8   8   LDA $01
13:D5FD   8   8   CMP #$04
13:D5FF   8   8   BNE $13:D604      ; Unless it selected mode four, continue combat.
13:D601   8   8   JMP $D799         ; Mode four enters the common defeat preparation.
```

### 13:D604

Join combat after a reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:D604   8   8   JMP $D762         ; Enter the normal combat pass.
```

### 13:D607

Dispatch the introduction by +$02.

```asm
; Source    M   X   Instruction       Interpretation
13:D607   8   8   LDX $02
13:D609   8   8   JMP ($D60C,X)     ; The three offsets 0, 2 and 4 initialize, wait for readiness and run presentation.
```

### 13:D612

Initialize the zero-parameter body and request a player hold.

```asm
; Source    M   X   Instruction       Interpretation
13:D612   8   8   JSL $02E15C       ; Use the ID-based record at $06:E3F1, computed as $E28E + 5 * ($48 - 1).
13:D616   8   8   LDA $28
13:D618   8   8   STA $1F57         ; Mirror the receiver byte.
13:D61B   8   8   LDA #$80
13:D61D   8   8   TSB $1F5F         ; Set global bit 7.
13:D620   8   8   LDA #$02
13:D622   8   8   STA $02           ; Advance introduction to offset two.
13:D624   8   8   STZ $01           ; Undo the common mode-two assignment, keeping the body in mode zero.
13:D626   8   8   STZ $03
13:D628   8   8   STZ $37           ; Clear the hit timer.
13:D62A   8   8   JML $04D1CA       ; If player HP is nonzero in the low seven bits, $04:D1CA normally writes request $9E to $0A7B. With $0A7D bit four set, it sets bit five there instead.
```

### 13:D62E

Wait for the global task gate.

```asm
; Source    M   X   Instruction       Interpretation
13:D62E   8   8   LDA $0040
13:D631   8   8   BEQ $13:D634      ; Zero $0040 allows setup. Return otherwise.
13:D633   8   8   RTL
```

### 13:D634

Position relative to the camera and prepare the second saved range.

```asm
; Source    M   X   Instruction       Interpretation
13:D634   8   8   STZ $27           ; Clear HP before the presentation fill.
13:D636   8   8   STZ $18
13:D638   8   8   LDA #$06
13:D63A   8   8   STA $12           ; Set submission selector six.
13:D63C   8   8   LDA #$29
13:D63E   8   8   STA $11
13:D640   8   8   STA $38           ; Keep a copy of display flags $29.
13:D642   8   8   REP #$21          ; Select word A and clear carry.
13:D644  16   8   LDA #$00D0
13:D647  16   8   ADC $1E5D
13:D64A  16   8   STA $05           ; Replace marker X with camera X plus 208 pixels.
13:D64C  16   8   LDA #$00A8
13:D64F  16   8   CLC
13:D650  16   8   ADC $1E60
13:D653  16   8   STA $08           ; Replace marker Y with camera Y plus 168 pixels.
13:D655  16   8   LDA #$EA6F
13:D658  16   8   STA $20           ; Install the bank $06 box offset $EA6F.
13:D65A  16   8   LDA #$F3EB
13:D65D  16   8   STA $31           ; Store the offset $F3EB used by $04:BCA2.
13:D65F  16   8   TDC
13:D660  16   8   STA $1F1F         ; Publish the body direct-page base as a word.
13:D663  16   8   REP #$10
13:D665  16  16   PHB
13:D666  16  16   LDX #$0480
13:D669  16  16   LDY #$CAC0
13:D66C  16  16   LDA #$001F
13:D66F  16  16   MVN $00,$7F       ; Copy $20 bytes from $00:0480 to $7F:CAC0.
13:D672  16  16   PLB               ; Restore DB.
13:D673  16  16   LDX #$001E
13:D676  16  16   LDA #$0000
13:D679  16  16   STA $0480,X       ; Clear the saved source in word units.
13:D67C  16  16   DEX
13:D67D  16  16   DEX
13:D67E  16  16   BPL $13:D679      ; Continue through X zero.
13:D680  16  16   SEP #$30
13:D682   8   8   LDA #$01
13:D684   8   8   STA $00A1         ; Signal an update.
13:D687   8   8   LDA #$04
13:D689   8   8   STA $02           ; Enter presentation offset four.
13:D68B   8   8   STZ $1F57         ; Reuse $1F57 as a completion mask.
13:D68E   8   8   LDA #$00
13:D690   8   8   JML $04B967       ; Select script zero.
```

### 13:D694

Dispatch a presentation substate, then run its common tail.

```asm
; Source    M   X   Instruction       Interpretation
13:D694   8   8   LDX $03
13:D696   8   8   JSR ($D6A5,X)     ; Use +$03 as an even byte offset.
13:D699   8   8   JSL $02D636       ; Submit the actor.
13:D69D   8   8   JSL $04B94A       ; Advance the script.
13:D6A1   8   8   JML $04BCA2       ; Process its frame-change request.
```

### 13:D6AF

Test the two preparation bits.

```asm
; Source    M   X   Instruction       Interpretation
13:D6AF   8   8   LDA $1F57
13:D6B2   8   8   AND #$03
13:D6B4   8   8   CMP #$03
13:D6B6   8   8   BEQ $13:D6BC      ; Only low bits equal to three advance.
13:D6B8   8   8   JSR $DB96         ; Otherwise service unfinished ranges and return, deferring the next completion test.
13:D6BB   8   8   RTS
```

### 13:D6BC

Begin the introduction delay.

```asm
; Source    M   X   Instruction       Interpretation
13:D6BC   8   8   LDA #$02
13:D6BE   8   8   STA $03           ; Select substate two.
13:D6C0   8   8   LDA #$80
13:D6C2   8   8   TRB $1F5F         ; Clear shared bit 7.
13:D6C5   8   8   LDA #$1E
13:D6C7   8   8   STA $39           ; Set the counter to 30.
13:D6C9   8   8   RTS
```

### 13:D6CA

Test before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
13:D6CA   8   8   LDA $39
13:D6CC   8   8   BEQ $13:D6D1      ; Enter the dialogue path on a visit that starts at zero.
13:D6CE   8   8   DEC $39           ; All 30 nonzero visits stop after decrement.
13:D6D0   8   8   RTS
```

### 13:D6D1

Request the introduction dialogue.

```asm
; Source    M   X   Instruction       Interpretation
13:D6D1   8   8   LDA #$04
13:D6D3   8   8   STA $03           ; Select substate four first.
13:D6D5   8   8   LDA #$1D
13:D6D7   8   8   STA $1F56         ; Store selector $1D in $1F56 and absolute scratch $0008.
13:D6DA   8   8   STA $0008
13:D6DD   8   8   JSL $02FCB1       ; Start the text task.
13:D6E1   8   8   RTS
```

### 13:D6E2

Wait for dialogue completion.

```asm
; Source    M   X   Instruction       Interpretation
13:D6E2   8   8   LDA $1F3F
13:D6E5   8   8   BMI $13:D6F4      ; A set high bit keeps the dialogue control active.
13:D6E7   8   8   LDA #$06
13:D6E9   8   8   STA $03           ; Otherwise enter substate six.
13:D6EB   8   8   STZ $36           ; Clear the one-shot marker latch.
13:D6ED   8   8   LDA #$02
13:D6EF   8   8   JSL $04B967       ; Select script two.
13:D6F3   8   8   RTS
```

### 13:D6F4

Service the speaking state.

```asm
; Source    M   X   Instruction       Interpretation
13:D6F4   8   8   LDA #$00
13:D6F6   8   8   STA $0000         ; Prepare scripts zero and one. Require $1F50 to equal one.
13:D6F9   8   8   LDA #$01
13:D6FB   8   8   STA $0001
13:D6FE   8   8   LDA #$01
13:D700   8   8   STA $0002
13:D703   8   8   JSL $02E24B       ; Apply the conditional dialogue script change.
13:D707   8   8   RTS
```

### 13:D708

Attempt one effect before accepting the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D708   8   8   LDA $36
13:D70A   8   8   BNE $13:D717      ; After the attempt, test only the terminal marker.
13:D70C   8   8   LDA $0F
13:D70E   8   8   BIT #$40
13:D710   8   8   BEQ $13:D729      ; Without bit 6 the initial attempt is still pending.
13:D712   8   8   INC $36           ; Latch before allocation, so failure also consumes the attempt.
13:D714   8   8   JSR $DC61         ; Request effect six with parameter zero.
13:D717   8   8   LDA $0F
13:D719   8   8   BPL $13:D729      ; Bit 7 must be set to advance.
13:D71B   8   8   LDA #$08
13:D71D   8   8   STA $03           ; Select the HP fill.
13:D71F   8   8   LDA #$02
13:D721   8   8   STA $39           ; Initialize the two-update divider.
13:D723   8   8   LDA #$04
13:D725   8   8   JSL $04B967       ; Select script four.
13:D729   8   8   RTS
```

### 13:D72A

Increment the low seven HP bits every second visit.

```asm
; Source    M   X   Instruction       Interpretation
13:D72A   8   8   DEC $39
13:D72C   8   8   BNE $13:D761      ; Only a zero divider advances the fill.
13:D72E   8   8   LDA #$02
13:D730   8   8   STA $39           ; Reload two before reading HP.
13:D732   8   8   LDA $27
13:D734   8   8   AND #$7F
13:D736   8   8   CMP #$20
13:D738   8   8   BEQ $13:D746      ; Test equality to 32 before incrementing. From zero, the 32nd increment is visit 64 and transition is visit 66.
13:D73A   8   8   INC A
13:D73B   8   8   ORA #$80
13:D73D   8   8   STA $27           ; Store the incremented value with bit 7 set.
13:D73F   8   8   LDA #$15
13:D741   8   8   JSL $01802B       ; Issue the fill notification.
13:D745   8   8   RTS
```

### 13:D746

Enter ordinary combat.

```asm
; Source    M   X   Instruction       Interpretation
13:D746   8   8   LDA #$02
13:D748   8   8   STA $3C           ; Initialize the queued attack to two.
13:D74A   8   8   STA $01           ; Set mode two and clear action and substate.
13:D74C   8   8   STZ $02
13:D74E   8   8   STZ $03
13:D750   8   8   LDA #$1E
13:D752   8   8   STA $28           ; Restore receiver $1E locally and in $1F57.
13:D754   8   8   STA $1F57
13:D757   8   8   JSL $04D1EF       ; Request release of an active player wait.
13:D75B   8   8   LDA #$22
13:D75D   8   8   JSL $0084BC       ; Issue the transition command, then return to the presentation tail.
13:D761   8   8   RTS
```

### 13:D762

Run the chosen action before submission and contact checks.

```asm
; Source    M   X   Instruction       Interpretation
13:D762   8   8   JSL $04D8D5       ; If player HP low seven bits are zero, set local +$30 to one.
13:D766   8   8   JSL $02DF64       ; Advance hit flashing and restore the receiver on expiry.
13:D76A   8   8   LDX $02
13:D76C   8   8   JSR ($D7D0,X)     ; Raw even action indexes three words.
13:D76F   8   8   JSL $02D636       ; Submit after the action.
13:D773   8   8   JSL $04CB74       ; Test weapon contact.
13:D777   8   8   BMI $13:D799      ; Negative result enters defeat.
13:D779   8   8   BNE $13:D785      ; Any other nonzero result enters the hit response.
13:D77B   8   8   LDA $27
13:D77D   8   8   BEQ $13:D799      ; When the result is zero, a zero HP byte also enters defeat.
13:D77F   8   8   JSL $04CB31       ; Only the surviving zero-result path attempts player or vehicle contact.
13:D783   8   8   BRA $13:D7B9      ; Join the global state mirror writes.
```

### 13:D785

Apply the temporary hit response.

```asm
; Source    M   X   Instruction       Interpretation
13:D785   8   8   LDA #$21
13:D787   8   8   JSL $018000       ; Issue the response command.
13:D78B   8   8   LDA #$60
13:D78D   8   8   STA $37           ; Arm 96 visits to the flashing service.
13:D78F   8   8   LDA #$01
13:D791   8   8   STA $28           ; Temporarily switch receiver to one.
13:D793   8   8   LDA #$0E
13:D795   8   8   TRB $11           ; Clear bits $0E of the display flags.
13:D797   8   8   BRA $13:D7B9      ; Skip the player pass.
```

### 13:D799

Initialize defeat, then join the common combat tail.

```asm
; Source    M   X   Instruction       Interpretation
13:D799   8   8   LDA #$04
13:D79B   8   8   STA $01           ; Select outer mode four.
13:D79D   8   8   STZ $02           ; Reset action, substate and the independent defeat cursor.
13:D79F   8   8   STZ $03
13:D7A1   8   8   STZ $3A
13:D7A3   8   8   STZ $1A           ; Clear all four velocity bytes.
13:D7A5   8   8   STZ $1B
13:D7A7   8   8   STZ $1C
13:D7A9   8   8   STZ $1D
13:D7AB   8   8   LDA #$40
13:D7AD   8   8   STA $1E           ; Set downward acceleration to 64 subpixels per update squared.
13:D7AF   8   8   JSL $04D1CA       ; Request player wait.
13:D7B3   8   8   LDA #$1B
13:D7B5   8   8   JSL $04B967       ; Select script $1B.
13:D7B9   8   8   LDA $01
13:D7BB   8   8   STA $1F54         ; Publish mode at $1F54.
13:D7BE   8   8   LDA $02
13:D7C0   8   8   STA $1F55         ; Publish action at $1F55.
13:D7C3   8   8   LDA $03
13:D7C5   8   8   STA $1F56         ; Publish substate at $1F56 for dependent actors.
13:D7C8   8   8   JSL $04B94A       ; Advance the body script.
13:D7CC   8   8   JML $04BCA2       ; Process frame changes.
```

### 13:D7D6

Dispatch the watch and recovery action.

```asm
; Source    M   X   Instruction       Interpretation
13:D7D6   8   8   LDX $03
13:D7D8   8   8   JMP ($D7DB,X)     ; Five program-bank words selected by +$03.
```

### 13:D7E5

Start the 120-visit watch.

```asm
; Source    M   X   Instruction       Interpretation
13:D7E5   8   8   JSL $02E13F       ; Test the sign bit of the word difference player X minus body X. Negative clears facing bit six and zero or positive sets it.
13:D7E9   8   8   LDA #$78
13:D7EB   8   8   STA $39           ; Set 120 admitted visits.
13:D7ED   8   8   LDA #$02
13:D7EF   8   8   STA $03           ; Enter watch substate two.
13:D7F1   8   8   LDA #$04
13:D7F3   8   8   JSL $04B967       ; Choose script four.
13:D7F7   8   8   RTS
```

### 13:D7F8

Test the shared outstanding-weapon count before decrement.

```asm
; Source    M   X   Instruction       Interpretation
13:D7F8   8   8   LDA $0A0D
13:D7FB   8   8   BNE $13:D808      ; Any nonzero $0A0D takes the recovery path before the timer advances.
13:D7FD   8   8   DEC $39
13:D7FF   8   8   BNE $13:D807      ; Otherwise continue watching until 120 decrements.
13:D801   8   8   LDA $3C
13:D803   8   8   STA $02           ; Copy queued attack +$3C into +$02.
13:D805   8   8   STZ $03           ; Start its substate zero.
13:D807   8   8   RTS
```

### 13:D808

Capture the initial HP byte.

```asm
; Source    M   X   Instruction       Interpretation
13:D808   8   8   LDA #$04
13:D80A   8   8   STA $03           ; Enter substate four.
13:D80C   8   8   LDA $27
13:D80E   8   8   STA $3A           ; Store the full current byte as the recovery reference.
13:D810   8   8   STZ $36           ; Reset the event latch.
13:D812   8   8   LDA #$11
13:D814   8   8   JSL $04B967       ; Choose script $11.
13:D818   8   8   RTS
```

### 13:D819

Emit a single recovery effect.

```asm
; Source    M   X   Instruction       Interpretation
13:D819   8   8   LDA $36
13:D81B   8   8   BNE $13:D828      ; A previous attempt enables the terminal marker test.
13:D81D   8   8   LDA $0F
13:D81F   8   8   BIT #$40
13:D821   8   8   BEQ $13:D83C      ; Require bit 6 for the first attempt.
13:D823   8   8   INC $36           ; Consume the attempt before allocation.
13:D825   8   8   JMP $DC4F         ; Tail-call the parameter-two effect path, deferring any terminal test.
```

### 13:D828

Arm recovery on a later terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D828   8   8   LDA $0F
13:D82A   8   8   BPL $13:D83C      ; Bit 7 clear keeps waiting.
13:D82C   8   8   LDA #$06
13:D82E   8   8   STA $03           ; Select substate six.
13:D830   8   8   LDA #$5A
13:D832   8   8   STA $39           ; Start 90 unlatched countdown visits.
13:D834   8   8   STZ $36           ; Clear the latch, now reused for HP stepping.
13:D836   8   8   LDA #$13
13:D838   8   8   JSL $04B967       ; Choose script $13.
13:D83C   8   8   RTS
```

### 13:D83D

Convert a change in masked HP into a recovery target.

```asm
; Source    M   X   Instruction       Interpretation
13:D83D   8   8   LDA $36
13:D83F   8   8   BNE $13:D85F      ; An active recovery bypasses the countdown.
13:D841   8   8   DEC $39
13:D843   8   8   BEQ $13:D873      ; Expiration takes precedence over sampling another change.
13:D845   8   8   LDA $27
13:D847   8   8   AND #$7F          ; Mask only current HP to seven bits.
13:D849   8   8   SEC
13:D84A   8   8   SBC $3A           ; Subtract the unmasked stored reference.
13:D84C   8   8   BEQ $13:D87D      ; Equality leaves the timer running. A reference with bit seven set cannot equal a masked current value.
13:D84E   8   8   EOR #$FF
13:D850   8   8   INC A
13:D851   8   8   CLC
13:D852   8   8   ADC $3A           ; After byte negation, add the reference to obtain (2 * reference - current) modulo 256.
13:D854   8   8   CMP #$20
13:D856   8   8   BMI $13:D85A      ; BMI tests bit 7 of the wrapped comparison with 32. In the ordinary damage range this retains values below 32.
13:D858   8   8   LDA #$20          ; Otherwise use 32.
13:D85A   8   8   STA $3A           ; Replace the reference with the computed target.
13:D85C   8   8   INC $36           ; Enter recovery stepping without incrementing HP yet.
13:D85E   8   8   RTS
```

### 13:D85F

Advance HP on the global four-update phase.

```asm
; Source    M   X   Instruction       Interpretation
13:D85F   8   8   LDA $09CC
13:D862   8   8   AND #$03
13:D864   8   8   BNE $13:D87D      ; Only $09CC low two bits zero admit an increment.
13:D866   8   8   INC $27           ; Increment the full stored HP byte. The 90-count timer is paused.
13:D868   8   8   LDA $27
13:D86A   8   8   AND #$7F
13:D86C   8   8   CMP $3A
13:D86E   8   8   BNE $13:D87D      ; Continue until masked HP equals the target.
13:D870   8   8   STZ $36           ; Clear the latch and resume the timer on a later visit.
13:D872   8   8   RTS
```

### 13:D873

End the watch window.

```asm
; Source    M   X   Instruction       Interpretation
13:D873   8   8   LDA #$08
13:D875   8   8   STA $03           ; Select substate eight.
13:D877   8   8   LDA #$14
13:D879   8   8   JSL $04B967       ; Choose script $14.
13:D87D   8   8   RTS
```

### 13:D87E

Run the queued attack after the marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D87E   8   8   LDA $0F
13:D880   8   8   BPL $13:D87D      ; Return through the preceding RTS until bit 7.
13:D882   8   8   LDA $3C
13:D884   8   8   STA $02           ; Load the previously queued action.
13:D886   8   8   STZ $03           ; Reset the attack cursor.
13:D888   8   8   RTS
```

### 13:D889

Dispatch the aimed volley.

```asm
; Source    M   X   Instruction       Interpretation
13:D889   8   8   LDX $03
13:D88B   8   8   JMP ($D88E,X)     ; Three substates use even byte offsets.
```

### 13:D894

Set the repeat counter once and aim on each attempt.

```asm
; Source    M   X   Instruction       Interpretation
13:D894   8   8   LDA #$02
13:D896   8   8   STA $3A           ; Store two additional repeats.
13:D898   8   8   JSL $02E13F       ; All iterations face the player afresh.
13:D89C   8   8   LDA #$02
13:D89E   8   8   STA $03           ; Select substate two.
13:D8A0   8   8   STZ $36           ; Clear the attempt latch.
13:D8A2   8   8   LDA #$0F
13:D8A4   8   8   JSL $04B967       ; Choose script $0F.
13:D8A8   8   8   RTS
```

### 13:D8A9

Trigger one projectile attempt.

```asm
; Source    M   X   Instruction       Interpretation
13:D8A9   8   8   LDA $36
13:D8AB   8   8   BNE $13:D8B8      ; Once attempted, switch to the terminal check.
13:D8AD   8   8   LDA $0F
13:D8AF   8   8   BIT #$40
13:D8B1   8   8   BEQ $13:D8C6      ; Hold until bit 6.
13:D8B3   8   8   INC $36           ; Latch before allocation, including failure.
13:D8B5   8   8   JMP $DBE4         ; Tail-call projectile $1E with parameter zero.
```

### 13:D8B8

Wait for the shooting marker to finish.

```asm
; Source    M   X   Instruction       Interpretation
13:D8B8   8   8   LDA $0F
13:D8BA   8   8   BPL $13:D8C6      ; Wait while bit 7 is clear.
13:D8BC   8   8   LDA #$04
13:D8BE   8   8   STA $03           ; Select recovery substate four.
13:D8C0   8   8   LDA #$14
13:D8C2   8   8   JSL $04B967       ; Choose script $14.
13:D8C6   8   8   RTS
```

### 13:D8C7

Repeat until the decrement becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
13:D8C7   8   8   LDA $0F
13:D8C9   8   8   BPL $13:D8C6      ; A clear terminal bit returns.
13:D8CB   8   8   DEC $3A
13:D8CD   8   8   BMI $13:D8D2      ; Two becomes one, zero, then $FF. This schedules exactly three attempts.
13:D8CF   8   8   JMP $D898         ; Repeat from the facing call without reloading the count.
```

### 13:D8D2

Return to watch with the traversal queued.

```asm
; Source    M   X   Instruction       Interpretation
13:D8D2   8   8   LDA #$04
13:D8D4   8   8   STA $3C           ; Store next action four.
13:D8D6   8   8   STZ $02           ; Reset current action and substate to zero.
13:D8D8   8   8   STZ $03
13:D8DA   8   8   RTS
```

### 13:D8DB

Dispatch the ascending and horizontal attack.

```asm
; Source    M   X   Instruction       Interpretation
13:D8DB   8   8   LDX $03
13:D8DD   8   8   JMP ($D8E0,X)     ; Ten even offsets from $00 through $12 index this word table.
```

### 13:D8F4

Begin the queued traversal.

```asm
; Source    M   X   Instruction       Interpretation
13:D8F4   8   8   LDA #$02
13:D8F6   8   8   STA $03           ; Advance the cursor to two.
13:D8F8   8   8   LDA #$11
13:D8FA   8   8   JSL $04B967       ; Select script $11.
13:D8FE   8   8   RTS
```

### 13:D8FF

Spawn a linked projectile on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D8FF   8   8   LDA $0F
13:D901   8   8   BPL $13:D914      ; Wait for bit 7.
13:D903   8   8   JSR $DBF4         ; Request projectile $1E with parameter two.
13:D906   8   8   LDA #$3C
13:D908   8   8   STA $39           ; Set a 60-update delay even if no projectile was allocated.
13:D90A   8   8   LDA #$04
13:D90C   8   8   STA $03           ; Advance to substate four.
13:D90E   8   8   LDA #$12
13:D910   8   8   JSL $04B967       ; Select script $12.
13:D914   8   8   RTS
```

### 13:D915

Delay before ascent preparation.

```asm
; Source    M   X   Instruction       Interpretation
13:D915   8   8   DEC $39
13:D917   8   8   BNE $13:D914      ; Return through the previous RTS while nonzero.
13:D919   8   8   LDA #$06
13:D91B   8   8   STA $03           ; Enter substate six on the 60th decrement.
13:D91D   8   8   LDA #$19
13:D91F   8   8   JSL $04B967       ; Select script $19.
13:D923   8   8   RTS
```

### 13:D924

Prepare ascent once the script finishes.

```asm
; Source    M   X   Instruction       Interpretation
13:D924   8   8   LDA $0F
13:D926   8   8   BPL $13:D93F      ; Wait for the terminal bit.
13:D928   8   8   JSR $DC3D         ; Try to create effect six with parameter four.
13:D92B   8   8   LDA #$08
13:D92D   8   8   STA $03           ; Advance regardless of allocation.
13:D92F   8   8   LDA #$01
13:D931   8   8   STA $1D           ; Set upward speed $0100 using separate high and low byte stores.
13:D933   8   8   STZ $1C
13:D935   8   8   LDA #$01
13:D937   8   8   STA $2F           ; Mark the airborne section.
13:D939   8   8   LDA #$06
13:D93B   8   8   JSL $04B967       ; Select script six.
13:D93F   8   8   RTS
```

### 13:D940

Rise first and then decide whether to continue accelerating.

```asm
; Source    M   X   Instruction       Interpretation
13:D940   8   8   JSL $02D812       ; Subtract positive-up speed from fixed-point Y only.
13:D944   8   8   JSL $04C0F7       ; Resolve terrain.
13:D948   8   8   LDA $2B
13:D94A   8   8   BIT #$08
13:D94C   8   8   BNE $13:D967      ; Ceiling contact stops ascent.
13:D94E   8   8   LDY #$10
13:D950   8   8   JSL $02DAB8       ; Test integer player Y minus body Y with radius 16.
13:D954   8   8   BCC $13:D967      ; Carry clear, the wrapped interval [-16,16), also stops ascent.
13:D956   8   8   REP #$21
13:D958  16   8   LDA $1C
13:D95A  16   8   CMP #$0300
13:D95D  16   8   BEQ $13:D964      ; Only equality with $0300 bypasses acceleration.
13:D95F  16   8   ADC #$0040        ; CMP supplies carry. On normal values below $0300 it is clear, so add 64. Above $0300 the same instruction adds 65.
13:D962  16   8   STA $1C           ; Store speed for the next update.
13:D964  16   8   SEP #$20
13:D966   8   8   RTS
```

### 13:D967

Prepare the horizontal section.

```asm
; Source    M   X   Instruction       Interpretation
13:D967   8   8   LDA #$0A
13:D969   8   8   STA $03           ; Advance to substate $0A.
13:D96B   8   8   LDA #$17
13:D96D   8   8   JSL $04B967       ; Choose script $17.
13:D971   8   8   RTS
```

### 13:D972

Wait for the horizontal start marker.

```asm
; Source    M   X   Instruction       Interpretation
13:D972   8   8   LDA $0F
13:D974   8   8   BPL $13:D996      ; Return until bit 7 is set.
13:D976   8   8   LDA $11
13:D978   8   8   BIT #$40
13:D97A   8   8   BEQ $13:D984      ; Clear facing bit 6 chooses negative speed.
13:D97C   8   8   LDA #$40
13:D97E   8   8   STA $1A           ; Set X speed to $0040.
13:D980   8   8   STZ $1B
13:D982   8   8   BRA $13:D98C      ; Join the common phase write.
```

### 13:D984

Select leftward speed or join horizontal motion setup.

```asm
; Source    M   X   Instruction       Interpretation
13:D984   8   8   LDA #$C0
13:D986   8   8   STA $1A
13:D988   8   8   LDA #$FF
13:D98A   8   8   STA $1B           ; The two byte stores make $FFC0, or -64 subpixels per visit.
13:D98C   8   8   LDA #$0C
13:D98E   8   8   STA $03           ; Set phase $0C, also observed by the linked projectile.
13:D990   8   8   LDA #$18
13:D992   8   8   JSL $04B967       ; Select script $18.
13:D996   8   8   RTS
```

### 13:D997

Move horizontally before applying acceleration.

```asm
; Source    M   X   Instruction       Interpretation
13:D997   8   8   JSL $02D7F3       ; Integrate X only.
13:D99B   8   8   JSL $04C0F7       ; Check terrain.
13:D99F   8   8   LDA $2B
13:D9A1   8   8   BIT #$03
13:D9A3   8   8   BNE $13:D9C8      ; Either side bit starts the wall delay.
13:D9A5   8   8   REP #$20
13:D9A7  16   8   LDA $1A
13:D9A9  16   8   BPL $13:D9AF      ; Take the two-byte magnitude using the sign bit.
13:D9AB  16   8   EOR #$FFFF
13:D9AE  16   8   INC A
13:D9AF  16   8   CMP #$0300
13:D9B2  16   8   BEQ $13:D9DC      ; An exact magnitude of 768 subpixels suppresses acceleration.
13:D9B4  16   8   LDA $1A
13:D9B6  16   8   BMI $13:D9C0      ; Use the original signed speed to choose the increment.
13:D9B8  16   8   CLC
13:D9B9  16   8   ADC #$0040
13:D9BC  16   8   STA $1A           ; Store positive acceleration of 64 for the next visit.
13:D9BE  16   8   BRA $13:D9DC      ; Branch to the shared byte-mode exit with A still wide.
```

### 13:D9C0

Accelerate toward negative X.

```asm
; Source    M   X   Instruction       Interpretation
13:D9C0  16   8   CLC
13:D9C1  16   8   ADC #$FFC0
13:D9C4  16   8   STA $1A           ; Store the result of adding $FFC0 modulo 65536.
13:D9C6  16   8   BRA $13:D9DC      ; Return through the common byte-mode exit.
```

### 13:D9C8

Request a horizontal shake on side contact.

```asm
; Source    M   X   Instruction       Interpretation
13:D9C8   8   8   SEP #$20
13:D9CA   8   8   LDA #$3C
13:D9CC   8   8   STA $39           ; Seed wall timer with 60.
13:D9CE   8   8   LDA #$0E
13:D9D0   8   8   STA $03           ; Advance to $0E.
13:D9D2   8   8   LDA #$3C
13:D9D4   8   8   LDX #$02          ; The apparent amplitude two is overwritten by the entry at $04:D577.
13:D9D6   8   8   LDY #$01
13:D9D8   8   8   JSL $04D577       ; Fixed helper requests 60 camera visits, amplitude three and period one.
13:D9DC   8   8   SEP #$20          ; Also entered with word A after acceleration. SEP restores byte A on either path.
13:D9DE   8   8   RTS
```

### 13:D9DF

Wait through zero and start the fall.

```asm
; Source    M   X   Instruction       Interpretation
13:D9DF   8   8   DEC $39
13:D9E1   8   8   BPL $13:D9F9      ; BPL includes zero. Starting at 60 requires 61 decrements to reach $FF.
13:D9E3   8   8   LDA #$10
13:D9E5   8   8   STA $03           ; Phase $10 signals the linked projectile to retire.
13:D9E7   8   8   REP #$20
13:D9E9  16   8   STZ $1A           ; Clear both velocity words.
13:D9EB  16   8   STZ $1C
13:D9ED  16   8   SEP #$20
13:D9EF   8   8   LDA #$40
13:D9F1   8   8   STA $1E           ; Set downward acceleration to 64.
13:D9F3   8   8   LDA #$06
13:D9F5   8   8   JSL $04B967       ; Choose script six.
13:D9F9   8   8   RTS
```

### 13:D9FA

Fall until the floor is reached.

```asm
; Source    M   X   Instruction       Interpretation
13:D9FA   8   8   JSL $02D6F8       ; Apply acceleration and integrate.
13:D9FE   8   8   JSL $04C0F7       ; Probe terrain.
13:DA02   8   8   LDA $2B
13:DA04   8   8   BIT #$04
13:DA06   8   8   BEQ $13:DA14      ; Remain airborne if bit 2 is clear.
13:DA08   8   8   LDA #$12
13:DA0A   8   8   STA $03           ; Select landing phase $12.
13:DA0C   8   8   STZ $2F           ; Clear the airborne byte.
13:DA0E   8   8   LDA #$07
13:DA10   8   8   JSL $04B967       ; Select script seven.
13:DA14   8   8   RTS
```

### 13:DA15

Queue the next aimed volley.

```asm
; Source    M   X   Instruction       Interpretation
13:DA15   8   8   LDA $0F
13:DA17   8   8   BPL $13:DA21      ; Wait for the landing marker.
13:DA19   8   8   LDA #$02
13:DA1B   8   8   STA $3C           ; Queue action two.
13:DA1D   8   8   STZ $02           ; Reset action and substate to watch.
13:DA1F   8   8   STZ $03
13:DA21   8   8   RTS
```

### 13:DA22

Dispatch the seven defeat stages by +$3A.

```asm
; Source    M   X   Instruction       Interpretation
13:DA22   8   8   LDX $3A
13:DA24   8   8   JMP ($DA27,X)     ; Select a word by an even offset from zero through twelve.
```

### 13:DA35

Handle a defeat during airborne motion.

```asm
; Source    M   X   Instruction       Interpretation
13:DA35   8   8   LDA $2F
13:DA37   8   8   BEQ $13:DA4C      ; Skip falling when +$2F is already zero.
13:DA39   8   8   JSL $02D6F8       ; Otherwise integrate the initialized fall.
13:DA3D   8   8   JSL $04C0F7       ; Resolve terrain.
13:DA41   8   8   LDA $2B
13:DA43   8   8   BIT #$04
13:DA45   8   8   BNE $13:DA4A      ; Only floor bit 2 allows defeat setup.
13:DA47   8   8   JMP $DB92         ; Submit and wait for another visit.
```

### 13:DA4A

Clear the live body reference and prepare the defeat transition.

```asm
; Source    M   X   Instruction       Interpretation
13:DA4A   8   8   STZ $2F           ; Clear +$2F after landing.
13:DA4C   8   8   LDA #$3C
13:DA4E   8   8   STA $3B           ; Load 60 into the defeat delay.
13:DA50   8   8   LDA #$80
13:DA52   8   8   TSB $1F5F         ; Set global bit 7.
13:DA55   8   8   LDA $38
13:DA57   8   8   TSB $11           ; Restore the display flags.
13:DA59   8   8   STZ $1F1F         ; Clear both bytes of $1F1F.
13:DA5C   8   8   STZ $1F20
13:DA5F   8   8   LDA #$40
13:DA61   8   8   TRB $0A41         ; Clear player facing bit 6.
13:DA64   8   8   JSL $02E13F       ; Face the player.
13:DA68   8   8   LDA $11
13:DA6A   8   8   AND #$40
13:DA6C   8   8   EOR #$40
13:DA6E   8   8   ORA $0A41
13:DA71   8   8   STA $0A41         ; Give the player the opposite facing bit.
13:DA74   8   8   LDA #$02
13:DA76   8   8   STA $3A           ; Advance defeat to offset two.
13:DA78   8   8   LDY #$01
13:DA7A   8   8   LDA #$F6
13:DA7C   8   8   JSL $00856D       ; Issue the transition command.
13:DA80   8   8   JSL $02DFF7       ; Call the shared preparation helper.
13:DA84   8   8   REP #$30
13:DA86  16  16   LDX #$00DE
13:DA89  16  16   LDA #$7FFF
13:DA8C  16  16   STA $7FC960,X     ; Fill 112 words at $7F:C960..CA3F with $7FFF.
13:DA90  16  16   DEX
13:DA91  16  16   DEX
13:DA92  16  16   BPL $13:DA8C      ; Step the word index downward through zero.
13:DA94  16  16   LDX #$003E
13:DA97  16  16   STA $7FCAC0,X     ; Fill 32 further words at $7F:CAC0..CAFF.
13:DA9B  16  16   DEX
13:DA9C  16  16   DEX
13:DA9D  16  16   BPL $13:DA97      ; Loop through zero.
13:DA9F  16  16   SEP #$30
13:DAA1   8   8   STZ $1F57         ; Reset the completion mask.
13:DAA4   8   8   BRA $13:DACC      ; Run the common submission tail.
```

### 13:DAA6

Run the repeated defeat service before testing the delay.

```asm
; Source    M   X   Instruction       Interpretation
13:DAA6   8   8   JSL $08972A       ; Call the shared effect routine each visit.
13:DAAA   8   8   LDA $3B
13:DAAC   8   8   BEQ $13:DAB2      ; A visit starting at zero can test completion.
13:DAAE   8   8   DEC $3B           ; Decrement on the first 60 visits.
13:DAB0   8   8   BRA $13:DACC      ; Submit and advance the script.
```

### 13:DAB2

Request a new object resource set once both bits are complete.

```asm
; Source    M   X   Instruction       Interpretation
13:DAB2   8   8   LDA $1F57
13:DAB5   8   8   AND #$03
13:DAB7   8   8   CMP #$03
13:DAB9   8   8   BNE $13:DAC8      ; Any missing low bit calls the transition helper.
13:DABB   8   8   LDA #$04
13:DABD   8   8   STA $3A           ; Advance to defeat offset four.
13:DABF   8   8   LDA #$11
13:DAC1   8   8   STA $1F18         ; Select object resource set $11.
13:DAC4   8   8   JML $00B1DC       ; Tail-call the resource loader.
```

### 13:DAC8

Service the first transition and submit.

```asm
; Source    M   X   Instruction       Interpretation
13:DAC8   8   8   JSL $02E1FD       ; On phase zero of eight, $02:E1FD uses $02:E016 for 112 words from offset $20 and 32 from $180, setting the low completion bits separately.
13:DACC   8   8   JSL $02D636       ; Submit the body.
13:DAD0   8   8   JSL $04B94A       ; Advance the current script.
13:DAD4   8   8   JML $04BCA2       ; Process frame changes.
```

### 13:DAD8

Change the body after resource loading.

```asm
; Source    M   X   Instruction       Interpretation
13:DAD8   8   8   LDA $0040
13:DADB   8   8   BNE $13:DB1F      ; Wait while $0040 is nonzero.
13:DADD   8   8   LDA #$BA
13:DADF   8   8   STA $16           ; Replace assembly with $BA.
13:DAE1   8   8   LDA #$02
13:DAE3   8   8   JSL $04B967       ; Choose script two.
13:DAE7   8   8   REP #$30
13:DAE9  16  16   PHB
13:DAEA  16  16   LDX #$CB60
13:DAED  16  16   LDY #$C960
13:DAF0  16  16   LDA #$00DF
13:DAF3  16  16   MVN $7F,$7F       ; Copy $E0 bytes within bank $7F from $CB60 to $C960.
13:DAF6  16  16   LDX #$0480
13:DAF9  16  16   LDY #$CAC0
13:DAFC  16  16   LDA #$003F
13:DAFF  16  16   MVN $00,$7F       ; Copy $40 bytes from $00:0480 to $7F:CAC0.
13:DB02  16  16   PLB               ; Restore the original bank.
13:DB03  16  16   SEP #$10          ; Retain word A but switch to byte indexes.
13:DB05  16   8   LDX #$3E
13:DB07  16   8   LDA #$7FFF
13:DB0A  16   8   STA $0480,X       ; Write 32 words at $0480..04BF.
13:DB0D  16   8   DEX
13:DB0E  16   8   DEX
13:DB0F  16   8   BPL $13:DB0A      ; Stop when byte X underflows.
13:DB11  16   8   SEP #$20
13:DB13   8   8   LDA #$01
13:DB15   8   8   STA $00A1         ; Signal an update.
13:DB18   8   8   STZ $1F57         ; Reset completion bits.
13:DB1B   8   8   LDA #$06
13:DB1D   8   8   STA $3A           ; Select defeat offset six.
13:DB1F   8   8   RTL
```

### 13:DB20

Wait for the second transition.

```asm
; Source    M   X   Instruction       Interpretation
13:DB20   8   8   LDA $1F57
13:DB23   8   8   AND #$03
13:DB25   8   8   CMP #$03
13:DB27   8   8   BNE $13:DB35      ; Pending bits select $13:DB35.
13:DB29   8   8   LDA #$1E
13:DB2B   8   8   STA $39           ; Set a 30-visit delay.
13:DB2D   8   8   LDA #$08
13:DB2F   8   8   STA $3A           ; Advance to offset eight.
13:DB31   8   8   JML $02D636       ; Submit only.
```

### 13:DB35

Service an incomplete second transition.

```asm
; Source    M   X   Instruction       Interpretation
13:DB35   8   8   JSL $02E1FD       ; Advance the same two defeat ranges through $02:E1FD.
13:DB39   8   8   JML $02D636       ; Submit without advancing the script here.
```

### 13:DB3D

Start the final dialogue after 30 decrements.

```asm
; Source    M   X   Instruction       Interpretation
13:DB3D   8   8   DEC $39
13:DB3F   8   8   BNE $13:DB92      ; Keep submitting until the counter expires.
13:DB41   8   8   LDA #$0A
13:DB43   8   8   STA $3A           ; Select defeat offset ten.
13:DB45   8   8   LDA #$1E
13:DB47   8   8   STA $0008         ; Set the selector to $1E in scratch and $1F56.
13:DB4A   8   8   STA $1F56
13:DB4D   8   8   JSL $02FCB1       ; Request the text task.
13:DB51   8   8   BRA $13:DB92      ; Submit.
```

### 13:DB53

Leave the dialogue when bit 7 clears.

```asm
; Source    M   X   Instruction       Interpretation
13:DB53   8   8   LDA $1F3F
13:DB56   8   8   BMI $13:DB62      ; Active dialogue follows the speaking path.
13:DB58   8   8   LDA #$1E
13:DB5A   8   8   STA $39           ; Set a new 30-visit timer.
13:DB5C   8   8   LDA #$0C
13:DB5E   8   8   STA $3A           ; Enter the last substate.
13:DB60   8   8   BRA $13:DB86      ; Consume its first decrement on this very visit.
```

### 13:DB62

Service the active dialogue.

```asm
; Source    M   X   Instruction       Interpretation
13:DB62   8   8   LDA #$02
13:DB64   8   8   STA $0000         ; Use script two in both cases and require $1F50 to equal one.
13:DB67   8   8   STA $0001
13:DB6A   8   8   LDA #$01
13:DB6C   8   8   STA $0002
13:DB6F   8   8   JSL $02E24B       ; Process the dialogue control.
13:DB73   8   8   LDA $1F50
13:DB76   8   8   CMP $0002
13:DB79   8   8   BNE $13:DB92      ; Only a matching $1F50 reaches the next test.
13:DB7B   8   8   LDA $1F56
13:DB7E   8   8   BNE $13:DB92      ; A nonzero $1F56 skips direct advancement.
13:DB80   8   8   JSL $04B94A       ; Advance the body script.
13:DB84   8   8   BRA $13:DB92      ; Submit.
```

### 13:DB86

Publish progression when the delay ends.

```asm
; Source    M   X   Instruction       Interpretation
13:DB86   8   8   DEC $39
13:DB88   8   8   BNE $13:DB92      ; Wait until the decrement reaches zero.
13:DB8A   8   8   LDA #$03
13:DB8C   8   8   STA $1FAF         ; Store three in $1FAF.
13:DB8F   8   8   INC $1F36         ; Increment $1F36. The handler itself does not immediately clear its slot.
13:DB92   8   8   JML $02D636       ; Finish through ordinary submission.
```

### 13:DB96

Service unfinished introduction ranges on phase zero of eight.

```asm
; Source    M   X   Instruction       Interpretation
13:DB96   8   8   LDA $09CB
13:DB99   8   8   AND #$07
13:DB9B   8   8   BNE $13:DBB1      ; Return unless $09CB low three bits are zero.
13:DB9D   8   8   LDA $1F57
13:DBA0   8   8   BIT #$01
13:DBA2   8   8   BNE $13:DBA7      ; Skip the completed first range.
13:DBA4   8   8   JSR $DBB2         ; Process 48 words.
13:DBA7   8   8   LDA $1F57
13:DBAA   8   8   BIT #$02
13:DBAC   8   8   BNE $13:DBB1      ; Skip the completed second range.
13:DBAE   8   8   JSR $DBCB         ; Process 16 words.
13:DBB1   8   8   RTS
```

### 13:DBB2

Complete the first introduction range.

```asm
; Source    M   X   Instruction       Interpretation
13:DBB2   8   8   REP #$30
13:DBB4  16  16   LDA #$0030
13:DBB7  16  16   STA $0008
13:DBBA  16  16   LDX #$00A0
13:DBBD  16  16   JSL $02E016       ; Use $02:E016 with X=$00A0 and a count of $30 words. Compare $0300+X against $7F:C940+X.
13:DBC1  16  16   SEP #$30
13:DBC3   8   8   BCS $13:DBCA      ; Carry set means some words were still unequal at the start of the pass.
13:DBC5   8   8   LDA #$01
13:DBC7   8   8   TSB $1F57         ; Set bit zero only after carry clears.
13:DBCA   8   8   RTS
```

### 13:DBCB

Complete the second introduction range.

```asm
; Source    M   X   Instruction       Interpretation
13:DBCB   8   8   REP #$30
13:DBCD  16  16   LDA #$0010
13:DBD0  16  16   STA $0008
13:DBD3  16  16   LDX #$0180
13:DBD6  16  16   JSL $02E016       ; Use the same service with X=$0180 and $10 words.
13:DBDA  16  16   SEP #$30
13:DBDC   8   8   BCS $13:DBE3      ; Carry set leaves the bit clear.
13:DBDE   8   8   LDA #$02
13:DBE0   8   8   TSB $1F57         ; Set bit one when all words already agree.
13:DBE3   8   8   RTS
```

### 13:DBE4

Request an ordinary shot.

```asm
; Source    M   X   Instruction       Interpretation
13:DBE4   8   8   REP #$10
13:DBE6   8  16   JSL $02D8DE       ; Scan the projectile pool with word indexes.
13:DBEA   8  16   BNE $13:DC04      ; A failed allocation returns without retry.
13:DBEC   8  16   JSR $DC07         ; Initialize the common fields.
13:DBEF   8  16   STZ $000B,X       ; Set projectile parameter zero.
13:DBF2   8  16   BRA $13:DC04      ; Join the width restore.
```

### 13:DBF4

Request a linked projectile.

```asm
; Source    M   X   Instruction       Interpretation
13:DBF4   8   8   REP #$10
13:DBF6   8  16   JSL $02D8DE       ; Try the same projectile allocator.
13:DBFA   8  16   BNE $13:DC04      ; Failure skips initialization and parameter stores.
13:DBFC   8  16   JSR $DC07         ; Share initialization with the volley.
13:DBFF   8  16   LDA #$02
13:DC01   8  16   STA $000B,X       ; Set projectile parameter two.
13:DC04   8  16   SEP #$30          ; Both projectile requests return with byte A and indexes.
13:DC06   8   8   RTS
```

### 13:DC07

Initialize a 64-byte projectile record.

```asm
; Source    M   X   Instruction       Interpretation
13:DC07   8  16   REP #$10
13:DC09   8  16   INC $0000,X       ; Activate the free record.
13:DC0C   8  16   LDA #$1E
13:DC0E   8  16   STA $000A,X       ; Set ID $1E.
13:DC11   8  16   LDA #$02
13:DC13   8  16   STA $0028,X       ; Set receiver two.
13:DC16   8  16   LDA $16
13:DC18   8  16   INC A
13:DC19   8  16   STA $0016,X       ; Add one to the parent assembly.
13:DC1C   8  16   LDA $18
13:DC1E   8  16   STA $0018,X       ; Copy the parent attribute.
13:DC21   8  16   LDA $11
13:DC23   8  16   ORA $38
13:DC25   8  16   INC A
13:DC26   8  16   INC A
13:DC27   8  16   STA $0011,X       ; Store the union of live and saved flags plus two.
13:DC2A   8  16   REP #$20
13:DC2C  16  16   LDA $05
13:DC2E  16  16   STA $0005,X       ; Copy parent integer X.
13:DC31  16  16   LDA $08
13:DC33  16  16   STA $0008,X       ; Copy parent integer Y.
13:DC36  16  16   TDC
13:DC37  16  16   STA $003C,X       ; Store the parent direct-page base as a word at child +$3C.
13:DC3A  16  16   SEP #$20          ; Return with word indexes retained.
13:DC3C   8  16   RTS
```

### 13:DC3D

Request the ascent effect.

```asm
; Source    M   X   Instruction       Interpretation
13:DC3D   8   8   REP #$10
13:DC3F   8  16   JSL $02D859       ; Try the small effect allocator.
13:DC43   8  16   BNE $13:DC6F      ; Failure exits.
13:DC45   8  16   JSR $DC72         ; Initialize with parent link.
13:DC48   8  16   LDA #$04
13:DC4A   8  16   STA $000B,X       ; Set parameter four.
13:DC4D   8  16   BRA $13:DC6F      ; Join the width restore.
```

### 13:DC4F

Request the recovery effect.

```asm
; Source    M   X   Instruction       Interpretation
13:DC4F   8   8   REP #$10
13:DC51   8  16   JSL $02D859       ; Try the small effect allocator.
13:DC55   8  16   BNE $13:DC6F      ; Failure exits.
13:DC57   8  16   JSR $DC72         ; Initialize with parent link.
13:DC5A   8  16   LDA #$02
13:DC5C   8  16   STA $000B,X       ; Set parameter two.
13:DC5F   8  16   BRA $13:DC6F      ; Join the width restore.
```

### 13:DC61

Request the introduction effect.

```asm
; Source    M   X   Instruction       Interpretation
13:DC61   8   8   REP #$10
13:DC63   8  16   JSL $02D859       ; Try the small effect allocator.
13:DC67   8  16   BNE $13:DC6F      ; Failure exits.
13:DC69   8  16   JSR $DC72         ; Initialize with parent link.
13:DC6C   8  16   STZ $000B,X       ; Set parameter zero.
13:DC6F   8  16   SEP #$30          ; Return from all three effect requests in byte mode.
13:DC71   8   8   RTS
```

### 13:DC72

Initialize a 32-byte effect record.

```asm
; Source    M   X   Instruction       Interpretation
13:DC72   8  16   REP #$10
13:DC74   8  16   INC $0000,X       ; Activate the free record.
13:DC77   8  16   LDA #$06
13:DC79   8  16   STA $000A,X       ; Assign ID six.
13:DC7C   8  16   LDA $16
13:DC7E   8  16   STA $0016,X       ; Copy the assembly.
13:DC81   8  16   LDA $18
13:DC83   8  16   STA $0018,X       ; Copy the attribute.
13:DC86   8  16   LDA $11
13:DC88   8  16   ORA $38
13:DC8A   8  16   STA $0011,X       ; Combine live and saved display flags.
13:DC8D   8  16   REP #$20
13:DC8F  16  16   LDA $05
13:DC91  16  16   STA $0005,X       ; Copy integer X.
13:DC94  16  16   LDA $08
13:DC96  16  16   STA $0008,X       ; Copy integer Y.
13:DC99  16  16   TDC
13:DC9A  16  16   STA $001E,X       ; Store the parent direct-page base as a word at child +$1E.
13:DC9D  16  16   SEP #$20          ; Restore byte A while retaining word indexes.
13:DC9F   8  16   RTS
```

### 04:D577

Select fixed camera shake settings for the impact.

```asm
; Source    M   X   Instruction       Interpretation
04:D577   8   8   PHP
04:D578   8   8   SEP #$30
04:D57A   8   8   LDX #$03          ; Overwrite caller X with three.
04:D57C   8   8   LDY #$01          ; Overwrite caller Y with one.
04:D57E   8   8   BRA $04:D583      ; Skip the alternate entry.
```

### 04:D583

Install the camera shake request.

```asm
; Source    M   X   Instruction       Interpretation
04:D583   8   8   STA $1E89         ; Store A, here 60.
04:D586   8   8   STX $1E92         ; Record amplitude three.
04:D589   8   8   STY $1E8E         ; Set both interval bytes to one.
04:D58C   8   8   STY $1E90
04:D58F   8   8   STZ $1E94         ; Reset the phase.
04:D592   8   8   LDA #$01
04:D594   8   8   TSB $1E88         ; Set request bit zero.
04:D597   8   8   PLP               ; Restore caller widths.
```

### 04:D598

Return from the shake service.

```asm
; Source    M   X   Instruction       Interpretation
04:D598   8   8   RTL               ; Byte A and indexes on this entry.
```

### 02:DF64

Refresh the saved display flags when the hit timer is zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DF64   8   8   LDA $37
02:DF66   8   8   BNE $02:DF6D      ; Nonzero enters flashing.
02:DF68   8   8   LDA $38
02:DF6A   8   8   TSB $11           ; Merge the saved bits.
02:DF6C   8   8   RTL
```

### 02:DF6D

Flash and restore the receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:DF6D   8   8   LDA #$0E
02:DF6F   8   8   TRB $11           ; Clear mask $0E.
02:DF71   8   8   LDA $09CC
02:DF74   8   8   LSR A
02:DF75   8   8   LSR A
02:DF76   8   8   BCC $02:DF7C      ; Skip the flag merge when $09CC bit one is clear.
02:DF78   8   8   LDA $38
02:DF7A   8   8   TSB $11
02:DF7C   8   8   DEC $37           ; Decrement every active visit.
02:DF7E   8   8   BNE $02:DF89      ; Keep receiver one until expiry.
02:DF80   8   8   LDA $38
02:DF82   8   8   TSB $11
02:DF84   8   8   LDA $1F57         ; Use the combat value of the global mirror.
02:DF87   8   8   STA $28           ; Restore the receiver.
02:DF89   8   8   RTL
```

### 80:DCB9

Resolve the projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double ID $1E.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Word at $F8D8 + $3C in bank $80.
```

### 80:F9CF

Bridge for projectile $1E.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CF   8   8   JSL $05B1DB       ; Call the child controller.
80:F9D3   8   8   RTS               ; Return to the projectile scan.
```

### 05:B1DB

Dispatch the projectile by mode.

```asm
; Source    M   X   Instruction       Interpretation
05:B1DB   8   8   LDX $01
05:B1DD   8   8   JMP ($B1E0,X)     ; Use +$01 as a byte offset.
```

### 05:B1EC

Process projectile reaction timing.

```asm
; Source    M   X   Instruction       Interpretation
05:B1EC   8   8   LDA $33
05:B1EE   8   8   BMI $05:B1F4      ; Negative flags enter the common service.
05:B1F0   8   8   DEC $30
05:B1F2   8   8   BNE $05:B202      ; While the decremented timer is nonzero, run the active handler.
05:B1F4   8   8   JML $02DB3F       ; Pass control to the shared reaction service.
```

### 05:B1F8

Select action two and run the active handler.

```asm
; Source    M   X   Instruction       Interpretation
05:B1F8   8   8   LDA #$02
05:B1FA   8   8   STA $02           ; This is an action write at +$02.
05:B1FC   8   8   BRA $05:B202
```

### 05:B1FE

Handle an alternate projectile reaction.

```asm
; Source    M   X   Instruction       Interpretation
05:B1FE   8   8   JSL $02DDF6
05:B202   8   8   JMP $B277         ; Join the active handler.
```

### 05:B205

Use the projectile parameter directly.

```asm
; Source    M   X   Instruction       Interpretation
05:B205   8   8   LDX $0B
05:B207   8   8   JMP ($B20A,X)     ; Two valid byte offsets are zero and two.
```

### 05:B20E

Place and direct an aimed shot.

```asm
; Source    M   X   Instruction       Interpretation
05:B20E   8   8   LDY #$00
05:B210   8   8   LDA $11
05:B212   8   8   BIT #$40
05:B214   8   8   BEQ $05:B218      ; Facing bit six selects the right offset when set.
05:B216   8   8   LDY #$02
05:B218   8   8   REP #$20
05:B21A  16   8   LDA #$EE31
05:B21D  16   8   STA $20           ; Set box offset $EE31.
05:B21F  16   8   LDA $05
05:B221  16   8   CLC
05:B222  16   8   ADC $EE3D,Y       ; Word addition uses offsets -19 and +19 at $06:EE3D.
05:B225  16   8   STA $05
05:B227  16   8   SEP #$20
05:B229   8   8   LDA $08
05:B22B   8   8   SEC
05:B22C   8   8   SBC #$05          ; Subtract five only from the low integer Y byte.
05:B22E   8   8   STA $08
05:B230   8   8   LDA #$06
05:B232   8   8   STA $27           ; Set HP to six.
05:B234   8   8   STA $26           ; Set contact damage to six.
05:B236   8   8   LDA #$02
05:B238   8   8   STA $01           ; Select mode two.
05:B23A   8   8   JSL $04D308       ; Use the directional result times four as an index.
05:B23E   8   8   ASL A
05:B23F   8   8   ASL A
05:B240   8   8   TAX
05:B241   8   8   REP #$20
05:B243  16   8   LDA $E18E,X       ; Double the X component from the vector table.
05:B246  16   8   ASL A
05:B247  16   8   STA $1A
05:B249  16   8   LDA $E190,X       ; Double the Y component from the same entry.
05:B24C  16   8   ASL A
05:B24D  16   8   STA $1C
05:B24F  16   8   SEP #$20
05:B251   8   8   LDA #$02
05:B253   8   8   JML $04B967       ; Select script two.
```

### 05:B257

Set up the linked variant.

```asm
; Source    M   X   Instruction       Interpretation
05:B257   8   8   LDA #$40
05:B259   8   8   TSB $00           ; Set activity bit six.
05:B25B   8   8   LDA #$35
05:B25D   8   8   STA $20
05:B25F   8   8   LDA #$EE
05:B261   8   8   STA $21           ; The two stores install box offset $EE35.
05:B263   8   8   LDA #$0D
05:B265   8   8   STA $28           ; Change receiver from two to $0D.
05:B267   8   8   LDA #$08
05:B269   8   8   STA $27           ; Set HP to eight.
05:B26B   8   8   STA $26           ; Set contact damage to eight.
05:B26D   8   8   LDA #$02
05:B26F   8   8   STA $01           ; Enter mode two.
05:B271   8   8   LDA #$03
05:B273   8   8   JML $04B967       ; Choose script three.
```

### 05:B277

Route active projectiles by parameter.

```asm
; Source    M   X   Instruction       Interpretation
05:B277   8   8   LDX $0B
05:B279   8   8   JMP ($B27C,X)     ; The same two parameter offsets apply.
```

### 05:B280

Check the body mode before moving.

```asm
; Source    M   X   Instruction       Interpretation
05:B280   8   8   LDA $1F54
05:B283   8   8   CMP #$04
05:B285   8   8   BNE $05:B28C      ; Continue while the global mode differs from four.
05:B287   8   8   LDA #$04
05:B289   8   8   STA $01           ; Otherwise schedule removal.
05:B28B   8   8   RTL
```

### 05:B28C

Move the aimed projectile.

```asm
; Source    M   X   Instruction       Interpretation
05:B28C   8   8   JSL $02D78E       ; Integrate both velocities.
05:B290   8   8   JSL $02D636       ; Submit.
05:B294   8   8   JSL $04CB31       ; Test player contact.
05:B298   8   8   LDA $0E
05:B29A   8   8   BEQ $05:B287      ; A zero +$0E schedules removal.
05:B29C   8   8   JML $04B94A       ; Otherwise advance the script.
```

### 05:B2A0

Observe defeat for the linked variant.

```asm
; Source    M   X   Instruction       Interpretation
05:B2A0   8   8   LDA $1F54
05:B2A3   8   8   CMP #$04
05:B2A5   8   8   BNE $05:B2AC      ; Only mode four prevents action dispatch.
05:B2A7   8   8   LDA #$04
05:B2A9   8   8   STA $01           ; Schedule removal.
05:B2AB   8   8   RTL
```

### 05:B2AC

Dispatch the linked projectile.

```asm
; Source    M   X   Instruction       Interpretation
05:B2AC   8   8   LDX $02
05:B2AE   8   8   JMP ($B2C1,X)     ; Use +$02 as the byte offset.
```

### 05:B2B1

Process linked projectile interactions.

```asm
; Source    M   X   Instruction       Interpretation
05:B2B1   8   8   JSL $02D636       ; Submit unless the caller skipped to $B2B5.
05:B2B5   8   8   JSL $04CB74       ; Test weapon contact.
05:B2B9   8   8   JSL $04CB31       ; Then test player contact.
05:B2BD   8   8   JML $04B94A       ; Advance the script.
```

### 05:B2C7

Wait for the linked projectile marker.

```asm
; Source    M   X   Instruction       Interpretation
05:B2C7   8   8   LDA $0F
05:B2C9   8   8   BPL $05:B2D5      ; Bit seven clear leaves action zero.
05:B2CB   8   8   LDA #$02
05:B2CD   8   8   STA $02           ; Enter action two.
05:B2CF   8   8   LDA #$04
05:B2D1   8   8   JSL $04B967       ; Choose script four.
05:B2D5   8   8   JMP $B2B1         ; Join the shared interaction tail.
```

### 05:B2D8

Copy the full integer coordinates until horizontal movement begins.

```asm
; Source    M   X   Instruction       Interpretation
05:B2D8   8   8   REP #$30
05:B2DA  16  16   LDX $3C           ; Read the parent word from +$3C.
05:B2DC  16  16   LDA $0005,X       ; Read parent X.
05:B2DF  16  16   STA $05
05:B2E1  16  16   LDA $0008,X       ; Read parent Y.
05:B2E4  16  16   STA $08
05:B2E6  16  16   SEP #$30
05:B2E8   8   8   LDA $1F56
05:B2EB   8   8   CMP #$0C
05:B2ED   8   8   BEQ $05:B2F9      ; Published phase $0C starts the horizontal variant.
05:B2EF   8   8   LDA $09CB
05:B2F2   8   8   AND #$01
05:B2F4   8   8   BEQ $05:B2B5      ; On even $09CB phases skip submission but still run both contacts.
05:B2F6   8   8   JMP $B2B1         ; Odd phases also submit.
```

### 05:B2F9

Switch to offset tracking.

```asm
; Source    M   X   Instruction       Interpretation
05:B2F9   8   8   LDA #$04
05:B2FB   8   8   STA $02           ; Set action four.
05:B2FD   8   8   LDA #$06
05:B2FF   8   8   JSL $04B967       ; Choose script six.
05:B303   8   8   JMP $B2B1
```

### 05:B306

Follow the horizontal attack until the parent fall.

```asm
; Source    M   X   Instruction       Interpretation
05:B306   8   8   LDA $1F56
05:B309   8   8   CMP #$10
05:B30B   8   8   BEQ $05:B32C      ; Published phase $10 schedules retirement.
05:B30D   8   8   REP #$10
05:B30F   8  16   LDX $3C           ; Use word X to read the parent through +$3C.
05:B311   8  16   LDA $11
05:B313   8  16   BIT #$40
05:B315   8  16   BEQ $05:B31F      ; The projectile facing selects the sign.
05:B317   8  16   LDA $0005,X
05:B31A   8  16   CLC
05:B31B   8  16   ADC #$12          ; Add 18 to the low integer X byte.
05:B31D   8  16   BRA $05:B325      ; Join the byte write.
```

### 05:B31F

Apply a left offset and join the interaction tail.

```asm
; Source    M   X   Instruction       Interpretation
05:B31F   8  16   LDA $0005,X
05:B322   8  16   SEC
05:B323   8  16   SBC #$12          ; Subtract 18 from the parent low X byte.
05:B325   8  16   STA $05           ; Only low X changes here. Y is retained.
05:B327   8  16   SEP #$10
05:B329   8   8   JMP $B2B1         ; Continue with submission and contacts.
```

### 05:B32C

Schedule removal.

```asm
; Source    M   X   Instruction       Interpretation
05:B32C   8   8   JMP $B2A7         ; Reuse the mode-four write.
```

### 05:B32F

Release the projectile.

```asm
; Source    M   X   Instruction       Interpretation
05:B32F   8   8   JML $02D933       ; Tail-call the projectile slot release.
```

### 80:DB17

Dispatch the small effect slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double ID six.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Call through the word at $F527 + $0C.
```

### 80:F5CD

Bridge for effect six.

```asm
; Source    M   X   Instruction       Interpretation
80:F5CD   8   8   JSL $03DBEB       ; Call all three parameter variants.
80:F5D1   8   8   RTS               ; Return to the effect scan.
```

### 03:DBEB

Dispatch the small effect by mode.

```asm
; Source    M   X   Instruction       Interpretation
03:DBEB   8   8   SEP #$30          ; Force byte A and indexes.
03:DBED   8   8   LDX $01
03:DBEF   8   8   JMP ($DBF2,X)     ; Use +$01 directly.
```

### 03:DBF8

Choose the initial behavior.

```asm
; Source    M   X   Instruction       Interpretation
03:DBF8   8   8   LDX $0B
03:DBFA   8   8   JMP ($DBFD,X)     ; Use +$0B offsets zero, two and four.
```

### 03:DC03

Launch the introduction effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DC03   8   8   LDA #$04
03:DC05   8   8   STA $12
03:DC07   8   8   LDA #$02
03:DC09   8   8   STA $01
03:DC0B   8   8   LDA #$10
03:DC0D   8   8   STA $03           ; Set the first delay to 16.
03:DC0F   8   8   REP #$20
03:DC11  16   8   LDA #$FF00
03:DC14  16   8   STA $1A           ; Set X speed to -256.
03:DC16  16   8   LDA #$0200
03:DC19  16   8   STA $1C           ; Set upward speed to 512.
03:DC1B  16   8   SEP #$20
03:DC1D   8   8   LDA #$20
03:DC1F   8   8   STA $1E           ; Replace only the low byte of the inherited parent link with vertical acceleration 32.
03:DC21   8   8   LDA #$03
03:DC23   8   8   JML $04B967       ; Select script three.
```

### 03:DC27

Set up the recovery effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DC27   8   8   LDA #$04
03:DC29   8   8   STA $12
03:DC2B   8   8   LDA #$02
03:DC2D   8   8   STA $01
03:DC2F   8   8   INC $16           ; Increment the inherited assembly.
03:DC31   8   8   INC $11
03:DC33   8   8   INC $11           ; Finish adding two to the flags.
03:DC35   8   8   LDA $08
03:DC37   8   8   SEC
03:DC38   8   8   SBC #$20          ; Subtract 32 from low Y only.
03:DC3A   8   8   STA $08
03:DC3C   8   8   STZ $1A           ; Clear both bytes of the offset index.
03:DC3E   8   8   STZ $1B
03:DC40   8   8   LDA #$0F
03:DC42   8   8   JML $04B967       ; Select script $0F.
```

### 03:DC46

Set up the ascent effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DC46   8   8   LDA #$06
03:DC48   8   8   STA $12
03:DC4A   8   8   LDA #$02
03:DC4C   8   8   STA $01
03:DC4E   8   8   INC $16           ; Increment the inherited assembly.
03:DC50   8   8   INC $11
03:DC52   8   8   INC $11           ; Finish adding two to the flags.
03:DC54   8   8   STZ $03           ; Clear the once-only switch.
03:DC56   8   8   LDA #$07
03:DC58   8   8   JML $04B967       ; Select script seven.
```

### 03:DC5C

Choose active behavior by parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:DC5C   8   8   LDX $0B
03:DC5E   8   8   JMP ($DC61,X)     ; Use +$0B again.
```

### 03:DC67

Move before testing the introduction effect delay.

```asm
; Source    M   X   Instruction       Interpretation
03:DC67   8   8   JSL $02D6F8       ; Movement consumes both +$1E and +$1F as acceleration bytes.
03:DC6B   8   8   LDA $03
03:DC6D   8   8   BEQ $03:DC73      ; Only a visit starting at zero changes the post-move behavior.
03:DC6F   8   8   DEC $03           ; Decrement for 16 visits.
03:DC71   8   8   BRA $03:DC88      ; Submit during the delay.
```

### 03:DC73

Apply the additional post-move horizontal adjustment.

```asm
; Source    M   X   Instruction       Interpretation
03:DC73   8   8   REP #$21
03:DC75  16   8   LDA $1A
03:DC77  16   8   ADC #$0020        ; Add 32 to the word X speed after the integration step.
03:DC7A  16   8   STA $1A
03:DC7C  16   8   SEP #$20
03:DC7E   8   8   BEQ $03:DC8E      ; The adjusted word must equal zero for this retirement path.
03:DC80   8   8   LDA $09CC
03:DC83   8   8   AND #$01
03:DC85   8   8   BEQ $03:DC88      ; Submit only on even $09CC phases.
03:DC87   8   8   RTL
```

### 03:DC88

Submit the moving effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DC88   8   8   SEP #$20
03:DC8A   8   8   JML $02D636       ; Tail-call submission.
```

### 03:DC8E

Schedule removal of the moving effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DC8E   8   8   LDA #$04
03:DC90   8   8   STA $01           ; Set mode four.
03:DC92   8   8   RTL
```

### 03:DC93

Stop recovery effects on defeat.

```asm
; Source    M   X   Instruction       Interpretation
03:DC93   8   8   LDA $1F54
03:DC96   8   8   CMP #$04
03:DC98   8   8   BNE $03:DC9D      ; Only global mode four stops dispatch.
03:DC9A   8   8   STA $01           ; Copy that mode into the effect.
03:DC9C   8   8   RTL
```

### 03:DC9D

Run a recovery effect substate.

```asm
; Source    M   X   Instruction       Interpretation
03:DC9D   8   8   LDX $02
03:DC9F   8   8   JSR ($DCAA,X)     ; Use +$02 directly.
03:DCA2   8   8   JSL $02D636       ; Submit after the substate.
03:DCA6   8   8   JML $04B94A       ; Advance the script.
```

### 03:DCB0

Wait for the recovery effect marker.

```asm
; Source    M   X   Instruction       Interpretation
03:DCB0   8   8   LDA $0F
03:DCB2   8   8   BPL $03:DCBE      ; Bit seven clear returns.
03:DCB4   8   8   LDA #$02
03:DCB6   8   8   STA $02           ; Advance to action two.
03:DCB8   8   8   LDA #$10
03:DCBA   8   8   JSL $04B967       ; Select script $10.
03:DCBE   8   8   RTS
```

### 03:DCBF

Adjust height relative to the parent.

```asm
; Source    M   X   Instruction       Interpretation
03:DCBF   8   8   REP #$10
03:DCC1   8  16   LDX $1E           ; Read the parent link as a word.
03:DCC3   8  16   LDA $1F56
03:DCC6   8  16   CMP #$08
03:DCC8   8  16   BEQ $03:DCE3      ; Published phase eight starts the exit.
03:DCCA   8  16   LDY $1A
03:DCCC   8  16   REP #$21
03:DCCE  16  16   LDA $0008,X
03:DCD1  16  16   ADC $D8BF,Y       ; Add a signed word from $06:D8BF indexed by 0, 2, 4 or 6. Offsets are -16, 0, +16 and 0.
03:DCD4  16  16   STA $08
03:DCD6  16  16   SEP #$20
03:DCD8   8  16   LDA $1A
03:DCDA   8  16   CLC
03:DCDB   8  16   ADC #$02
03:DCDD   8  16   AND #$06          ; Wrap the offset cursor after four entries.
03:DCDF   8  16   STA $1A
03:DCE1   8  16   BRA $03:DCFA      ; Restore byte indexes on return.
```

### 03:DCE3

Move to the final height.

```asm
; Source    M   X   Instruction       Interpretation
03:DCE3   8  16   REP #$20
03:DCE5  16  16   LDA $0008,X
03:DCE8  16  16   SEC
03:DCE9  16  16   SBC #$0020        ; Subtract 32 from the full parent Y word.
03:DCEC  16  16   STA $08
03:DCEE  16  16   SEP #$20
03:DCF0   8  16   LDA #$04
03:DCF2   8  16   STA $02           ; Enter action four.
03:DCF4   8  16   LDA #$11
03:DCF6   8  16   JSL $04B967       ; Choose script $11.
03:DCFA   8  16   SEP #$10          ; Restore byte indexes.
03:DCFC   8   8   RTS
```

### 03:DCFD

Wait for the final marker.

```asm
; Source    M   X   Instruction       Interpretation
03:DCFD   8   8   LDA $0F
03:DCFF   8   8   BPL $03:DD05      ; Wait while bit seven is clear.
03:DD01   8   8   LDA #$04
03:DD03   8   8   STA $01           ; Schedule effect retirement.
03:DD05   8   8   RTS
```

### 03:DD06

Follow the linked body directly during ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:DD06   8   8   REP #$10
03:DD08   8  16   LDX $1E           ; Read parent address from the effect word +$1E.
03:DD0A   8  16   LDA $0001,X
03:DD0D   8  16   CMP #$04
03:DD0F   8  16   BEQ $03:DD6B      ; Parent mode four schedules removal.
03:DD11   8  16   LDA $0003,X       ; Read parent +$03 directly instead of using the global phase.
03:DD14   8  16   CMP #$08
03:DD16   8  16   BEQ $03:DD26      ; Phase eight adjusts Y.
03:DD18   8  16   CMP #$0A
03:DD1A   8  16   BEQ $03:DD5A      ; Phase ten changes the script once.
03:DD1C   8  16   CMP #$0C
03:DD1E   8  16   BEQ $03:DD30      ; Phase twelve adjusts both coordinates.
03:DD20   8  16   CMP #$0E
03:DD22   8  16   BEQ $03:DD6B      ; Phase fourteen schedules removal.
03:DD24   8  16   BRA $03:DD68      ; Other phases return.
```

### 03:DD26

Offset during ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:DD26   8  16   LDA $0008,X
03:DD29   8  16   CLC
03:DD2A   8  16   ADC #$20          ; Add 32 to low parent Y.
03:DD2C   8  16   STA $08
03:DD2E   8  16   BRA $03:DD50      ; Submit and advance.
```

### 03:DD30

Offset during horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
03:DD30   8  16   LDA $0008,X
03:DD33   8  16   CLC
03:DD34   8  16   ADC #$12          ; Add 18 to low parent Y.
03:DD36   8  16   STA $08
03:DD38   8  16   LDA $11
03:DD3A   8  16   BIT #$40
03:DD3C   8  16   BEQ $03:DD48      ; Use the effect facing bit.
03:DD3E   8  16   LDA $0005,X
03:DD41   8  16   SEC
03:DD42   8  16   SBC #$10          ; When set, position 16 behind the parent using low X.
03:DD44   8  16   STA $05
03:DD46   8  16   BRA $03:DD50      ; Submit and advance.
```

### 03:DD48

Handle opposite facing and the common effect tail.

```asm
; Source    M   X   Instruction       Interpretation
03:DD48   8  16   LDA $0005,X
03:DD4B   8  16   CLC
03:DD4C   8  16   ADC #$10          ; Add 16 to low parent X.
03:DD4E   8  16   STA $05
03:DD50   8  16   SEP #$10          ; Restore byte indexes.
03:DD52   8   8   JSL $02D636       ; Submit the effect.
03:DD56   8   8   JML $04B94A       ; Advance the effect script.
```

### 03:DD5A

Change the ascent effect script once.

```asm
; Source    M   X   Instruction       Interpretation
03:DD5A   8  16   SEP #$10
03:DD5C   8   8   LDA $03
03:DD5E   8   8   BNE $03:DD68      ; A nonzero local latch skips the change.
03:DD60   8   8   INC $03           ; Set the latch.
03:DD62   8   8   LDA #$08
03:DD64   8   8   JML $04B967       ; Select script eight.
```

### 03:DD68

Return without submission.

```asm
; Source    M   X   Instruction       Interpretation
03:DD68   8  16   SEP #$10          ; Restore byte indexes, also reached with byte indexes already selected.
03:DD6A   8   8   RTL
```

### 03:DD6B

Schedule removal of the ascent effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DD6B   8  16   SEP #$10
03:DD6D   8   8   LDA #$04
03:DD6F   8   8   STA $01           ; Store mode four.
03:DD71   8   8   RTL
```

### 03:DD72

Release the small effect.

```asm
; Source    M   X   Instruction       Interpretation
03:DD72   8   8   JML $02D928       ; Tail-call the small slot release.
```

### 02:D6F8

Disambiguate the acceleration fields used by both falling body and moving effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E           ; Mask +$1E to its low byte.
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Write vertical speed minus that unsigned byte.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F           ; Read the next byte independently.
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Write horizontal speed minus +$1F. The small moving effect does not clear this inherited high byte in its initializer.
02:D717  16   8   BRA $02:D78F      ; Continue into position integration with processor state saved.
```

### 80:8036

Set the ordinary data bank after startup copying.

```asm
; Source    M   X   Instruction       Interpretation
80:8036  16  16   SEP #$30          ; The REP #$30 at $80:801E remains in effect through the word copy loop ending at $80:8034. Narrow both widths here.
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB               ; Install DB $06. Program-bank dispatch is independent.
```

### 80:D9B1

Choose the projectile scan before the actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; A zero restriction flag selects the ordinary scan.
80:D9B6   8   8   JSR $DC7B         ; Otherwise use the restricted scan.
80:D9B9   8   8   BRA $80:D9BE      ; Skip its ordinary counterpart.
```

### 80:D9BB

Update ordinary projectile slots first.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Projectiles can see the mode and substate mirrors from the previous body pass.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; Both paths through the intervening pool lead to $D9CB.
80:D9C3   8   8   JSR $DAC2
80:D9C6   8   8   BRA $80:D9CB      ; Skip the other pool entry.
```

### 80:D9C8

Select the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero $1F27 selects ordinary actor updates.
80:D9D0   8   8   JSR $DCE2         ; Otherwise restrict the pool.
80:D9D3   8   8   BRA $80:D9D8      ; Rejoin at $D9D8.
```

### 80:D9D5

Dispatch ordinary actors after projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; This pass can create a shot after the ordinary projectile loop has already run.
```

### 80:DA16

Select the subsequent small effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29
80:DA19   8   8   BEQ $80:DA20      ; Zero $1F29 selects ordinary effect updates.
80:DA1B   8   8   JSR $DB2C         ; Otherwise use the restricted entry.
80:DA1E   8   8   BRA $80:DA23      ; Skip the ordinary call.
```

### 80:DA20

Run small effects after the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; A newly created effect can be initialized later in the same ordinary schedule.
```

### 80:DCC0

Scan the ordinary type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; First slot is $0D18.
80:DCC5  16   8   TCD               ; D becomes the slot base.
80:DCC6  16   8   SEP #$30          ; Narrow A and indexes before dispatch.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip inactive slots.
80:DCCC   8   8   JSR $DD10         ; Save position and dispatch a nonzero slot.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A changed restriction flag switches to the other continuation.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance 64 bytes.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Stop before $10D8, for 15 slots.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DCE2

Enter the restricted actor scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DCE2   8   8   REP #$20
80:DCE4  16   8   LDA #$0D18
80:DCE7  16   8   TCD
80:DCE8  16   8   SEP #$30          ; Restore byte widths before reading the activity flags.
80:DCEA   8   8   LDA $00
80:DCEC   8   8   BEQ $80:DCFD      ; Skip zero.
80:DCEE   8   8   BPL $80:DCF5      ; Slots without the high bit do not execute their controller.
80:DCF0   8   8   JSR $DD1A         ; High-bit slots skip the previous-position writes.
80:DCF3   8   8   BRA $80:DCFD      ; Continue to the common restriction check.
```

### 80:DCF5

Handle passive submission during restrictions.

```asm
; Source    M   X   Instruction       Interpretation
80:DCF5   8   8   LDA $0E
80:DCF7   8   8   BPL $80:DCFD      ; Bit seven clear skips submission.
80:DCF9   8   8   JSL $02D611       ; Submit without executing the actor.
80:DCFD   8   8   LDA $1F27
80:DD00   8   8   BEQ $80:DCCF      ; Resume ordinary scanning if restrictions ended.
80:DD02   8   8   REP #$21
80:DD04  16   8   TDC
80:DD05  16   8   ADC #$0040
80:DD08  16   8   CMP #$10D8
80:DD0B  16   8   BCC $80:DCE7      ; Otherwise continue restricted scanning through the same range.
80:DD0D  16   8   SEP #$30
80:DD0F   8   8   RTS
```

### 02:E15C

Resolve the body record and initialize the ordinary slot.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear +$30 and +$31 together.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert the masked selector to a zero-based ID.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the saved index to four times itself. Here X becomes $0163.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E           ; Zero both acceleration bytes.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Initialize mode two before the body overrides it.
02:E17F   8  16   LDA $E290,X       ; Contact damage comes from record byte two.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; Initial HP comes from byte three.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; Initial receiver comes from byte four.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Read byte zero, assembly $94.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; Byte one, $9A, becomes a zero-extended table index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the runtime attribute.
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X     ; Read the runtime flags.
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return with byte A and indexes.
02:E1AB   8   8   RTL
```

### 04:BCB3

Resolve the body frame-change table on a pending request.

```asm
; Source    M   X   Instruction       Interpretation
04:BCB3   8   8   PEA $0605         ; Place return bank $06 and temporary bank $05 on the stack.
04:BCB6   8   8   PLB               ; Load $05 as the data bank.
04:BCB7   8   8   REP #$30
04:BCB9  16  16   LDA $10
04:BCBB  16  16   AND #$00FF
04:BCBE  16  16   ASL A
04:BCBF  16  16   TAX
04:BCC0  16  16   LDA $7F8000,X
04:BCC4  16  16   STA $0000
04:BCC7  16  16   LDA $17
04:BCC9  16  16   AND #$00FF
04:BCCC  16  16   ASL A             ; Double the masked frame selector.
04:BCCD  16  16   TAY
04:BCCE  16  16   CLC
04:BCCF  16  16   LDA ($31),Y       ; Fetch its word offset via +$31.
04:BCD1  16  16   ADC $31           ; Add the base to form the local address.
04:BCD3  16  16   TAX               ; Use the result as a word index.
```

### 02:D58A

Determine the staging placement lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera X from integer X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Reject when unsigned (difference + 64) modulo 65536 is at least 384.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract camera Y from integer Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Compare the corresponding Y result against 352.
02:D5A8  16   8   SEP #$20          ; Preserve carry while restoring byte A.
02:D5AA   8   8   RTL
```

### 02:D8DE

Find a free projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Require both leading bytes zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Scan eight slots below $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a free projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Preload receiver three. The local projectile constructor immediately replaces it with two.
02:D8FF   8  16   SEP #$22          ; Force Z set and byte A while keeping word X.
02:D901   8  16   RTL
```

### 02:D859

Find a free small effect record.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Require a zero leading word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Scan 40 slots below $1D18.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Return a free effect record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and byte A, leaving X wide.
02:D8C3   8  16   RTL
```

### 04:D8D5

Observe the player health byte.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF
04:D8D8   8   8   AND #$7F
04:D8DA   8   8   BNE $04:D8E0      ; Nonzero low seven bits leave the body timer alone.
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Otherwise write one to body +$30.
04:D8E0   8   8   RTL
```

### 02:E24B

Select the dialogue script only on a qualified change.

```asm
; Source    M   X   Instruction       Interpretation
02:E24B   8   8   LDA $0060
02:E24E   8   8   CMP #$02
02:E250   8   8   BNE $02:E27A      ; Require global task state two.
02:E252   8   8   LDA $1F50
02:E255   8   8   CMP $0002
02:E258   8   8   BNE $02:E27A      ; Require $1F50 to equal scratch $0002, here one.
02:E25A   8   8   LDA $1F51
02:E25D   8   8   CMP $1F56
02:E260   8   8   BEQ $02:E27A      ; Return if $1F51 equals the saved selector.
02:E262   8   8   TAX
02:E263   8   8   LDA $1F56
02:E266   8   8   BNE $02:E270      ; A nonzero previous selector uses scratch $0001.
02:E268   8   8   STX $1F56         ; Otherwise save the new selector.
02:E26B   8   8   LDA $0000         ; Use scratch $0000 when the old selector was zero.
02:E26E   8   8   BRA $02:E276      ; Join the script update.
```

### 02:E270

Use the second dialogue script option.

```asm
; Source    M   X   Instruction       Interpretation
02:E270   8   8   STX $1F56         ; Save the changed selector.
02:E273   8   8   LDA $0001         ; Use scratch $0001.
02:E276   8   8   JML $04B967       ; Select the resulting script.
```

### 02:E27A

Leave the script unchanged.

```asm
; Source    M   X   Instruction       Interpretation
02:E27A   8   8   RTL               ; Return when any earlier test failed.
```

### 02:D917

Release the stage marker if present.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Use the word at +$0C as a marker offset.
02:D91D   8  16   BEQ $02:D928      ; Skip the marker write for a null offset.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Use bank $7E for the byte clear.
02:D924   8  16   STZ $0000,X       ; Clear the marker byte, then restore DB.
02:D927   8  16   PLB               ; Fall through to the slot clear with X wide.
```

### 02:D928

Clear slot state.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Shown for the direct entry from the small effect with byte indexes. Fallthrough from marker release keeps word indexes and executes the same instructions.
02:D92A  16   8   STZ $00           ; Clear activity and mode.
02:D92C  16   8   STZ $02           ; Clear action and substate.
02:D92E  16   8   STZ $0E           ; Clear the submission and marker bytes.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 02:D933

Clear projectile state.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and mode.
02:D937  16   8   STZ $02           ; Clear action and substate.
02:D939  16   8   STZ $0E           ; Clear submission and marker bytes.
02:D93B  16   8   STZ $2C           ; Also clear the word at +$2C.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

## Sources

- `docs/bosses/X3.md`
- `EnemyExtractor/Data/catalog.json`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`

## Open questions

- Static control flow and event bytes establish two placements. They do not establish which spawn, camera or restriction conditions occur during play. The bank $80 program addresses denote the LoROM mirror of bank $00. Data-table readings use the startup DB $06 convention unless explicitly changed.
- Timing counts admitted controller visits. In the ordinary schedule at $80:D9B1 onward the projectile loop precedes the body and the small effect loop follows it. Restricted scans, pauses, asynchronous loading, dialogue and script markers can alter observed timing. No emulator or managed replay was run.
- The full-byte recovery reference and masked current HP can differ solely in bit seven. The comparison and wrap behavior are preserved here. Whether this occurs in live combat depends on external HP handling. The shared damage and terrain services are described only through the relevant interfaces.
- The moving introduction effect replaces only the low byte of its inherited parent address before calling a movement helper that consumes both acceleration bytes. This can make motion depend on the original high byte if it survives until update. A live trace would be needed to establish its actual trajectory and lifetime.
- The final writes to $1FAF and $1F36 lead back to submission. The later stage handoff, eventual body release and all external causes of reaction modes six through ten remain outside this review.
