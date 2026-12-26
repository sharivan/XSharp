# X1 — Fortress actor $69, its falling $2E shots and the two-way split

X1 USA 1.0 dispatches $2E in the $F793 projectile directory to $88:83BE. A distinct type 3 actor $69 calls the creator in a descending jump. The first request is straight down and the second has a facing-dependent X component. After a nonzero material probe, each successful primary may issue two independent horizontal children. The rightward one gets first claim on the pool. A split commits even if allocation fails. The script and camera paths also allow a just-cleared record to be submitted to a queue in the same call. The ROM paths are static, including the conditional link from stage 09 actor $67. No live encounter was measured.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at $1428 + $40*n, n from zero through seven | +$00 | 1 | Activity. Allocation tests this and phase as one word. | `82:835D`, `88:E2FE`, `88:8442`, `82:83A5` |
| Projectile at $1428 + $40*n, n from zero through seven | +$01 | 1 | Phase offset zero, two, four or six. | `88:83BE`, `88:83E2`, `88:83F5`, `88:8425` |
| Projectile at $1428 + $40*n, n from zero through seven | +$04 | 3 | X fraction followed by integer word. Constructors write only the word. | `88:E305`, `88:8461`, `82:8211`, `82:821E`, `82:8245` |
| Projectile at $1428 + $40*n, n from zero through seven | +$07 | 3 | Y fraction then integer word. Primary starts 13 pixels below the shooter. | `88:E30E`, `88:8466`, `82:8227`, `82:823A` |
| Projectile at $1428 + $40*n, n from zero through seven | +$0A | 1 | Local projectile selector $2E. | `80:D4F9`, `88:E2FB`, `88:843F` |
| Projectile at $1428 + $40*n, n from zero through seven | +$0B | 1 | Primary zero, horizontal child one. Any nonzero takes the latter route. | `88:E330`, `88:83DC`, `88:845A` |
| Projectile at $1428 + $40*n, n from zero through seven | +$0E | 1 | Previous visibility used before camera refresh. Gate can write $81 after local release. | `80:D4F7`, `84:9B09`, `82:80DD`, `88:83CB`, `82:83A9` |
| Projectile at $1428 + $40*n, n from zero through seven | +$0F | 1 | Live script flags. Impact tests bit seven before advancing. | `84:8F44`, `88:84A0` |
| Projectile at $1428 + $40*n, n from zero through seven | +$11 | 1 | Primary uses actor flags OR saved bits. Children replace mask $0E with $04. | `88:E323`, `88:8447`, `88:844B` |
| Projectile at $1428 + $40*n, n from zero through seven | +$12 | 1 | Queue byte offset four or six. | `88:83EE`, `88:8401`, `82:80E1` |
| Projectile at $1428 + $40*n, n from zero through seven | +$13 | 1 | Duration in advance calls. | `84:8F3E`, `84:8EEE` |
| Projectile at $1428 + $40*n, n from zero through seven | +$14 | 2 | Script address, bank $AF on this route. | `84:8F20`, `84:8F38` |
| Projectile at $1428 + $40*n, n from zero through seven | +$16 | 1 | Inherited sheet $A8. | `88:E328`, `88:8450`, `84:8F0E` |
| Projectile at $1428 + $40*n, n from zero through seven | +$18 | 1 | Companion lookup inherited at both creations. | `88:E32D`, `88:8455` |
| Projectile at $1428 + $40*n, n from zero through seven | +$1A | 2 | Signed 8.8 X step. Children receive $0400 then $FC00. | `88:E314`, `88:8479`, `88:8484`, `82:8243` |
| Projectile at $1428 + $40*n, n from zero through seven | +$1C | 2 | Signed 8.8 upward velocity, zero in both children. | `88:E31A`, `88:8469`, `82:8225` |
| Projectile at $1428 + $40*n, n from zero through seven | +$20 | 2 | Rectangle pointer $C3FF under DB=$86. | `88:840C` |
| Projectile at $1428 + $40*n, n from zero through seven | +$22 | 4 | Previous integer X and Y from a normal dispatch. | `80:D4ED`, `80:D4F1` |
| Projectile at $1428 + $40*n, n from zero through seven | +$26 | 1 | Base damage four on both forms. The actual target response is separate. | `88:8405`, `88:83C3` |
| Projectile at $1428 + $40*n, n from zero through seven | +$27 | 1 | HP byte used as contact eligibility, two on primary and four on child. | `88:83E4`, `88:83F7`, `84:9B05` |
| Projectile at $1428 + $40*n, n from zero through seven | +$28 | 1 | Response row cleared on setup. | `88:8410` |
| Projectile at $1428 + $40*n, n from zero through seven | +$29 | 2 | Signed X and Y material offsets cleared before the primary probe. | `88:8417`, `88:8419`, `88:841B` |
| Projectile at $1428 + $40*n, n from zero through seven | +$37 | 1 | Remaining split requests, decremented only for successful slots. | `88:842F`, `88:8431`, `88:846E`, `88:8489` |
| Actor $69 at $0E68 + $40*n | +$01 | 1 | Outer phase, including combat four. | `88:DAD3`, `88:DB15`, `88:DC70` |
| Actor $69 at $0E68 + $40*n | +$02 | 1 | Intro step or combat action. Jump zero, chooser four. | `88:DB30`, `88:DC8E`, `88:DE9F`, `88:E0EA` |
| Actor $69 at $0E68 + $40*n | +$03 | 1 | Jump substate, including suspended firing four. | `88:DD0F`, `88:DD61`, `88:DDA1`, `88:DE11` |
| Actor $69 at $0E68 + $40*n | +$0C | 2 | Starts as a word countdown. Firing overwrites the low byte with 16 before each allocation. | `88:DB0A`, `88:E2C6` |
| Actor $69 at $0E68 + $40*n | +$1C | 2 | Vertical speed. The shot test uses the sign after the gravity step. | `88:DD2E`, `82:81F7`, `88:DD95` |
| Actor $69 at $0E68 + $40*n | +$34 | 1 | Original bits one through three used at launch. | `88:DAE8`, `88:E321` |
| Actor $69 at $0E68 + $40*n | +$35 | 1 | Descent latch for the unarmed branch. | `88:DD63`, `88:DD8F`, `88:DDB5` |
| Actor $69 at $0E68 + $40*n | +$37 | 1 | Shot row count one then zero, $FF when exhausted. | `88:DDAB`, `88:DDB0`, `88:DE0A`, `88:E2C8` |
| Actor $69 at $0E68 + $40*n | +$38 | 1 | Armed-jump gate. Zero at combat transition. | `88:DC78`, `88:DD9B`, `88:E0E1`, `88:E0E6` |
| Low RAM | $1F14 | 1 | Nonzero selects the restricted projectile pass. | `80:D24D` |
| Low RAM | $1F7D | 1 | Encounter state. Two enables an actor $67 request and shortcuts actor $69 setup. | `83:E7EC`, `88:DB19`, `88:DBE4` |
| ROM bank $86 | $D834 | 8 | Two horizontal magnitudes $0156 and zero followed by vertical magnitudes $02AE and $0300. Both arrays have word stride. | `88:E2CE`, `88:E2E5` |
| Sheet $A8 under bank $AF | $E749 | 2 | Base for selector-relative words at twice the selector. $09 resolves to $E7B9, $0A to $E7CA, $0B to $E7CF and $0F to $E7F2. | `84:8F1C`, `84:8F34`, `84:8F36` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7EF` | `DA F8` | `80` | `80:F8DA` | `80:D4FD` | Double the local selector to pick its two-byte word in bank $80. |
| `88:83D4` | `DC 83` | `88` | `88:83DC` | `88:83C0` | Initialize. Byte offset $00 into bank $88 words. |
| `88:83D6` | `13 84` | `88` | `88:8413` | `88:83C0` | Primary. Byte offset $02 into bank $88 words. |
| `88:83D8` | `97 84` | `88` | `88:8497` | `88:83C0` | Horizontal child. Byte offset $04 into bank $88 words. |
| `88:83DA` | `A0 84` | `88` | `88:84A0` | `88:83C0` | Impact. Byte offset $06 into bank $88 words. |
| `88:840A` | `FF C3` | `86` | `86:C3FF` | `88:8409` | Immediate rectangle address under DB=$86. Center (0,0), half extents (8,8). |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Primary queue. Byte offset $04 into bank $82 words. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Child queue. Byte offset $06 into bank $82 words. |
| `88:DAD8` | `E0 DA` | `88` | `88:DAE0` | `88:DAD5` | Initialize actor. Byte offset $00 into bank $88 words. |
| `88:DADA` | `30 DB` | `88` | `88:DB30` | `88:DAD5` | Intro. Byte offset $02 into bank $88 words. |
| `88:DADC` | `8E DC` | `88` | `88:DC8E` | `88:DAD5` | Combat. Byte offset $04 into bank $88 words. |
| `88:DADE` | `F3 E0` | `88` | `88:E0F3` | `88:DAD5` | Separate defeat path. Byte offset $06 into bank $88 words. |
| `88:DB3C` | `D9 DB` | `88` | `88:DBD9` | `88:DB32` | Publish encounter. Byte offset $06 into bank $88 words. |
| `88:DB3E` | `EE DB` | `88` | `88:DBEE` | `88:DB32` | Camera. Byte offset $08 into bank $88 words. |
| `88:DB40` | `26 DC` | `88` | `88:DC26` | `88:DB32` | Fill. Byte offset $0A into bank $88 words. |
| `88:DB42` | `6A DC` | `88` | `88:DC6A` | `88:DB32` | Arm combat. Byte offset $0C into bank $88 words. |
| `88:DD07` | `0F DD` | `88` | `88:DD0F` | `88:DC90` | Jump. Byte offset $00 into bank $88 words. |
| `88:DD09` | `AD DE` | `88` | `88:DEAD` | `88:DC90` | Separate firing action. Byte offset $02 into bank $88 words. |
| `88:DD0B` | `58 E0` | `88` | `88:E058` | `88:DC90` | Action decision. Byte offset $04 into bank $88 words. |
| `88:DD0D` | `83 DF` | `88` | `88:DF83` | `88:DC90` | Other movement action. Byte offset $06 into bank $88 words. |
| `88:DD15` | `23 DD` | `88` | `88:DD23` | `88:DD11` | Jump start. Byte offset $00 into bank $88 words. |
| `88:DD17` | `66 DD` | `88` | `88:DD66` | `88:DD11` | Airborne. Byte offset $02 into bank $88 words. |
| `88:DD19` | `F9 DD` | `88` | `88:DDF9` | `88:DD11` | Suspended fire. Byte offset $04 into bank $88 words. |
| `88:DD1B` | `21 DE` | `88` | `88:DE21` | `88:DD11` | Resume. Byte offset $06 into bank $88 words. |
| `88:DD1D` | `5C DE` | `88` | `88:DE5C` | `88:DD11` | Land. Byte offset $08 into bank $88 words. |
| `88:DD1F` | `79 DE` | `88` | `88:DE79` | `88:DD11` | Wait after firing. Byte offset $0A into bank $88 words. |
| `88:DD21` | `8F DE` | `88` | `88:DE8F` | `88:DD11` | Delay. Byte offset $0C into bank $88 words. |
| `80:F9BF` | `C5 FB` | `80` | `80:FBC5` | `80:D55A` | Actor $66. Byte offset $CC into bank $80 words. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Actor $67. Byte offset $CE into bank $80 words. |
| `80:F9C5` | `D4 FB` | `80` | `80:FBD4` | `80:D55A` | Actor $69. Byte offset $D2 into bank $80 words. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Encounter gate. Byte offset $00 into bank $83 words. |
| `88:D1C3` | `C9 D1` | `88` | `88:D1C9` | `88:D1B3` | Setup. Byte offset $00 into bank $88 words. |
| `88:D1C5` | `14 D2` | `88` | `88:D214` | `88:D1B3` | Active. Byte offset $02 into bank $88 words. |
| `88:D433` | `00 D5` | `88` | `88:D500` | `88:D426` | Test shared flag. Byte offset $0A into bank $88 words. |
| `88:D435` | `22 D5` | `88` | `88:D522` | `88:D426` | Count down. Byte offset $0C into bank $88 words. |
| `88:D232` | `24 D4` | `88` | `88:D424` | `88:D216` | Prelude. Byte offset $0A into bank $88 words. |
| `88:D234` | `31 D5` | `88` | `88:D531` | `88:D216` | Request sequence. Byte offset $0C into bank $88 words. |
| `88:D53A` | `94 D5` | `88` | `88:D594` | `88:D533` | Seed timer. Byte offset $04 into bank $88 words. |
| `88:D53C` | `CD D5` | `88` | `88:D5CD` | `88:D533` | Countdown. Byte offset $06 into bank $88 words. |
| `88:D542` | `61 D6` | `88` | `88:D661` | `88:D533` | Request after task. Byte offset $0C into bank $88 words. |
| `AF:A1F8` | `49 E7 AF` | encoded | `AF:E749` | `84:8F1C` | Sheet $A8, three bytes per pointer. $84:8F1C reads the low pair and $84:8F24 reads the bank. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Otherwise use the overlapping restricted range. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Eight slots before type 3 actors run. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted actor pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Thus shots requested by a type 3 actor normally wait until the next projectile pass. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Snapshot coordinates then dispatch. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Negative status bypasses the snapshot. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Try the camera gate without updating. |
| `80:F8DB` | `BE 83 88` | encoded | `88:83BE` | `80:F8DA` | Long call to the assigned handler with the allocated record as direct page. |
| `88:83C4` | `03 9B 84` | encoded | `84:9B03` | `88:83C3` | Check body contact before recomputing visibility, ignoring the return. |
| `88:83C8` | `B4 80 82` | encoded | `82:80B4` | `88:83C7` | Check camera and request a queue even after local release. |
| `88:83D0` | `A3 83 82` | encoded | `82:83A3` | `88:83CF` | Clear the slot on zero. |
| `88:83E9` | `07 8F 84` | encoded | `84:8F07` | `88:83E8` | Select script $0F. |
| `88:83F1` | `03 84` | `88` | `88:8403` | `88:83F0` | Join common setup. |
| `88:83FC` | `07 8F 84` | encoded | `84:8F07` | `88:83FB` | Resolve $0A now. |
| `88:8414` | `0A 82 82` | encoded | `82:820A` | `88:8413` | Add VX and subtract VY in fixed point. |
| `88:841C` | `A0 90 84` | encoded | `84:90A0` | `88:841B` | Sample at the new integer origin. |
| `88:842A` | `07 8F 84` | encoded | `84:8F07` | `88:8429` | Resolve impact script $0B. |
| `88:8438` | `58 83 82` | encoded | `82:8358` | `88:8437` | Try the same eight-slot pool. |
| `88:847D` | `87 84` | `88` | `88:8487` | `88:847C` | Join decrement with M16. |
| `88:848C` | `31 84` | `88` | `88:8431` | `88:848B` | Repeat with X still wide. |
| `88:8491` | `EA 8E 84` | encoded | `84:8EEA` | `88:8490` | Tick the flight script. |
| `88:8498` | `3E 82 82` | encoded | `82:823E` | `88:8497` | Integrate X only, with no terrain sample. |
| `88:849C` | `EA 8E 84` | encoded | `84:8EEA` | `88:849B` | Tick the script. No local expiry test. |
| `88:84A5` | `A3 83 82` | encoded | `82:83A3` | `88:84A4` | Release immediately on the negative flag. |
| `88:84A9` | `AF 84` | `88` | `88:84AF` | `88:84A8` | Still return to the common contact and camera calls. |
| `88:84AC` | `EA 8E 84` | encoded | `84:8EEA` | `88:84AB` | Advance and defer any new flag test until next call. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Test player rectangle. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Resolve player response. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Test vehicle rectangle. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Resolve vehicle response. |
| `88:DAE1` | `7D 82 82` | encoded | `82:827D` | `88:DAE0` | Common initializer supplies sheet $A8. |
| `88:DAF9` | `07 8F 84` | encoded | `84:8F07` | `88:DAF8` | Initialize script zero. |
| `88:DB29` | `2F DB` | `88` | `88:DB2F` | `88:DB28` | Finish setup. |
| `88:DBEA` | `B4 80 82` | encoded | `82:80B4` | `88:DBE9` | Request camera submission. |
| `88:DC00` | `E6 9F 84` | encoded | `84:9FE6` | `88:DBFF` | Run setup service. |
| `88:DC0F` | `21 DC` | `88` | `88:DC21` | `88:DC0E` | Submit while waiting. |
| `88:DC22` | `B4 80 82` | encoded | `82:80B4` | `88:DC21` | Submit. |
| `88:DC3F` | `CD 88 80` | encoded | `80:88CD` | `88:DC3E` | Issue a control cue. |
| `88:DC43` | `65 DC` | `88` | `88:DC65` | `88:DC42` | Submit. |
| `88:DC4F` | `07 8F 84` | encoded | `84:8F07` | `88:DC4E` | Select script zero. |
| `88:DC62` | `A2 87 80` | encoded | `80:87A2` | `88:DC61` | Issue the optional control request. |
| `88:DC66` | `B4 80 82` | encoded | `82:80B4` | `88:DC65` | Submit. |
| `88:DC7D` | `FE 9F 84` | encoded | `84:9FFE` | `88:DC7C` | Run shared transition service. |
| `88:DC81` | `85 DC` | `88` | `88:DC85` | `88:DC80` | Tick script. |
| `88:DC86` | `EA 8E 84` | encoded | `84:8EEA` | `88:DC85` | Advance. |
| `88:DC8A` | `B4 80 82` | encoded | `82:80B4` | `88:DC89` | Submit. |
| `88:DD04` | `B4 80 82` | encoded | `82:80B4` | `88:DD03` | Submit via the actor origin. |
| `88:DD26` | `07 8F 84` | encoded | `84:8F07` | `88:DD25` | Select script two. |
| `88:DD3F` | `47 DD` | `88` | `88:DD47` | `88:DD3E` | Join the velocity calculation. |
| `88:DD5C` | `E8 81 82` | encoded | `82:81E8` | `88:DD5B` | Subtract gravity before integrating. |
| `88:DD7F` | `07 8F 84` | encoded | `84:8F07` | `88:DD7E` | Select seven. |
| `88:DD83` | `8B DD` | `88` | `88:DD8B` | `88:DD82` | Join motion. |
| `88:DD88` | `07 8F 84` | encoded | `84:8F07` | `88:DD87` | Unarmed script. |
| `88:DD8C` | `E8 81 82` | encoded | `82:81E8` | `88:DD8B` | Subtract gravity and move. |
| `88:DDA6` | `07 8F 84` | encoded | `84:8F07` | `88:DDA5` | Select nine. |
| `88:DDAE` | `C4 E2` | `88` | `88:E2C4` | `88:DDAD` | Attempt the vertical shot. |
| `88:DDB3` | `F5 DD` | `88` | `88:DDF5` | `88:DDB2` | Skip the ordinary movement tail. |
| `88:DDBA` | `BE 91 84` | encoded | `84:91BE` | `88:DDB9` | Read contact flags. |
| `88:DDD0` | `F1 DD` | `88` | `88:DDF1` | `88:DDCF` | Otherwise advance. |
| `88:DDD5` | `07 8F 84` | encoded | `84:8F07` | `88:DDD4` | Select script four. |
| `88:DDE1` | `F5 DD` | `88` | `88:DDF5` | `88:DDE0` | Return. |
| `88:DDF2` | `EA 8E 84` | encoded | `84:8EEA` | `88:DDF1` | Advance. |
| `88:DE04` | `07 8F 84` | encoded | `84:8F07` | `88:DE03` | Rewind script nine. |
| `88:DE08` | `C4 E2` | `88` | `88:E2C4` | `88:DE07` | Attempt row zero. |
| `88:DE0D` | `1C DE` | `88` | `88:DE1C` | `88:DE0C` | Tick the restarted script immediately. |
| `88:DE16` | `07 8F 84` | encoded | `84:8F07` | `88:DE15` | Switch to script eight. |
| `88:DE1A` | `20 DE` | `88` | `88:DE20` | `88:DE19` | Return without a tick. |
| `88:DE1D` | `EA 8E 84` | encoded | `84:8EEA` | `88:DE1C` | Advance one animation unit. |
| `88:DE84` | `07 8F 84` | encoded | `84:8F07` | `88:DE83` | Select five. |
| `88:DE88` | `8E DE` | `88` | `88:DE8E` | `88:DE87` | Return. |
| `88:DE8B` | `EA 8E 84` | encoded | `84:8EEA` | `88:DE8A` | Tick. |
| `88:DE22` | `E8 81 82` | encoded | `82:81E8` | `88:DE21` | Resume gravity. |
| `88:DE26` | `BE 91 84` | encoded | `84:91BE` | `88:DE25` | Read terrain response. |
| `88:DE3C` | `57 DE` | `88` | `88:DE57` | `88:DE3B` | Tick. |
| `88:DE45` | `07 8F 84` | encoded | `84:8F07` | `88:DE44` | Select script four. |
| `88:DE4D` | `5B DE` | `88` | `88:DE5B` | `88:DE4C` | Return. |
| `88:DE58` | `EA 8E 84` | encoded | `84:8EEA` | `88:DE57` | Advance. |
| `88:DE63` | `07 8F 84` | encoded | `84:8F07` | `88:DE62` | Select one. |
| `88:DE67` | `70 DE` | `88` | `88:DE70` | `88:DE66` | Install next delay. |
| `88:DE6A` | `EA 8E 84` | encoded | `84:8EEA` | `88:DE69` | Tick. |
| `88:DE6E` | `78 DE` | `88` | `88:DE78` | `88:DE6D` | Return. |
| `88:DE96` | `07 8F 84` | encoded | `84:8F07` | `88:DE95` | Select zero. |
| `88:DEA4` | `AC DE` | `88` | `88:DEAC` | `88:DEA3` | Return. |
| `88:DEA9` | `EA 8E 84` | encoded | `84:8EEA` | `88:DEA8` | Advance script. |
| `88:E062` | `D4 9E 87` | encoded | `87:9ED4` | `88:E061` | Orient to player. |
| `88:E06C` | `EE E0` | `88` | `88:E0EE` | `88:E06B` | Tick. |
| `88:E074` | `DF E0` | `88` | `88:E0DF` | `88:E073` | Nonzero forces an armed jump. |
| `88:E08C` | `86 90 84` | encoded | `84:9086` | `88:E08B` | Sample the generator. |
| `88:E09C` | `CD E0` | `88` | `88:E0CD` | `88:E09B` | Five through seven select action two. |
| `88:E0A8` | `86 90 84` | encoded | `84:9086` | `88:E0A7` | Sample. |
| `88:E0B8` | `DF E0` | `88` | `88:E0DF` | `88:E0B7` | Otherwise armed. |
| `88:E0BD` | `86 90 84` | encoded | `84:9086` | `88:E0BC` | Sample. |
| `88:E0CB` | `DF E0` | `88` | `88:E0DF` | `88:E0CA` | Otherwise armed. |
| `88:E0D4` | `EE E0` | `88` | `88:E0EE` | `88:E0D3` | Tick. |
| `88:E0DD` | `EE E0` | `88` | `88:E0EE` | `88:E0DC` | Tick. |
| `88:E0E4` | `E8 E0` | `88` | `88:E0E8` | `88:E0E3` | Join jump selection. |
| `88:E0EF` | `EA 8E 84` | encoded | `84:8EEA` | `88:E0EE` | Tick. |
| `88:E2F4` | `58 83 82` | encoded | `82:8358` | `88:E2F3` | Request one projectile with X wide. |
| `88:E334` | `36 E3` | `88` | `88:E336` | `88:E333` | Both paths return with X16. |
| `80:FBC6` | `B1 D1 88` | encoded | `88:D1B1` | `80:FBC5` | Stage 09 record 45 uses parameter six. A dynamic variant uses eight. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Stage 09 record 48, parameter zero. |
| `80:FBD5` | `D3 DA 88` | encoded | `88:DAD3` | `80:FBD4` | Enter the dynamically allocated shooter. |
| `83:E805` | `1F EF` | `83` | `83:EF1F` | `83:E804` | Try a separate actor $66. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Independently try $69. |
| `83:E80C` | `98 83 82` | encoded | `82:8398` | `83:E80B` | Retire even if both attempts failed. |
| `83:EF20` | `21 83 82` | encoded | `82:8321` | `83:EF1F` | Try type 3. |
| `88:D50E` | `7F 88 80` | encoded | `80:887F` | `88:D50D` | Issue control request. |
| `88:D518` | `A2 88 80` | encoded | `80:88A2` | `88:D517` | Issue separate cue. |
| `88:D51E` | `07 8F 84` | encoded | `84:8F07` | `88:D51D` | Resolve selector nine. |
| `88:D52D` | `EA 8E 84` | encoded | `84:8EEA` | `88:D52C` | Tick script. |
| `88:D603` | `A2 87 80` | encoded | `80:87A2` | `88:D602` | Issue control request. |
| `88:D60B` | `7F 88 80` | encoded | `80:887F` | `88:D60A` | Issue control request. |
| `88:D614` | `87 B0 80` | encoded | `80:B087` | `88:D613` | Schedule before testing $0040 in the new substate. |
| `88:D66E` | `08 D8 88` | encoded | `88:D808` | `88:D66D` | Request actor $69 without retry here. |
| `88:D809` | `21 83 82` | encoded | `82:8321` | `88:D808` | Search type 3 pool. |
| `88:E427` | `7D 82 82` | encoded | `82:827D` | `88:E426` | Resolve its initialization data. |
| `87:F375` | `D3 82 82` | encoded | `82:82D3` | `87:F374` | This request uses the $1928 pool with a $20 stride. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Select $86 for actor data. Indirect code tables stay in the program bank.
```

### 80:D24D

First choose the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary pool.
80:D252   8   8   JSR $D4C0         ; Otherwise use the overlapping restricted range.
80:D255   8   8   BRA $80:D25A      ; Continue to the next pool.
```

### 80:D257

Normal projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Eight slots before type 3 actors run.
```

### 80:D267

Later choose the type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects normal actor dispatch.
80:D26C   8   8   JSR $D51D         ; Restricted actor pass.
80:D26F   8   8   BRA $80:D274      ; Rejoin the scheduler.
```

### 80:D271

Normal type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Thus shots requested by a type 3 actor normally wait until the next projectile pass.
```

### 80:D4A3

Full scan starts at $1428.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; D is this record.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip empty slots.
80:D4AF   8   8   JSR $D4E9         ; Snapshot coordinates then dispatch.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted scan also includes the preceding eight records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip zero status.
80:D4CC   8   8   BPL $80:D4D3      ; Positive status cannot move here.
80:D4CE   8   8   JSR $D4F3         ; Negative status bypasses the snapshot.
80:D4D1   8   8   BRA $80:D4DB      ; Rejoin the loop.
```

### 80:D4D3

Presentation-only path.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Skip if bit seven is clear.
80:D4D7   8   8   JSL $8280B4       ; Try the camera gate without updating.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Iterate to the same exclusive end.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Local projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save old integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save old integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Remove the high visibility bit.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double selector $2E to index $5C.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Jump via the program-bank word.
```

### 80:F8DA

Directory bridge for selector $2E.

```asm
; Source    M   X   Instruction       Interpretation
80:F8DA   8   8   JSL $8883BE       ; Long call to the assigned handler with the allocated record as direct page.
80:F8DE   8   8   RTS               ; Return to the scanning loop.
```

### 88:83BE

All four projectile handlers return to this common tail.

```asm
; Source    M   X   Instruction       Interpretation
88:83BE   8   8   LDX $01           ; Unscaled even offset in the slot.
88:83C0   8   8   JSR ($83D4,X)     ; Call the near handler.
88:83C3   8   8   JSL $849B03       ; Check body contact before recomputing visibility, ignoring the return.
88:83C7   8   8   JSL $8280B4       ; Check camera and request a queue even after local release.
88:83CB   8   8   LDA $0E
88:83CD   8   8   BNE $88:83D3      ; Retain any nonzero marker.
88:83CF   8   8   JSL $8283A3       ; Clear the slot on zero.
88:83D3   8   8   RTL
```

### 88:83DC

Parameter selects primary or child.

```asm
; Source    M   X   Instruction       Interpretation
88:83DC   8   8   LDA $0B
88:83DE   8   8   BEQ $88:83F3      ; Zero enters primary setup.
88:83E0   8   8   LDA #$04
88:83E2   8   8   STA $01           ; Nonzero selects horizontal movement.
88:83E4   8   8   STA $27           ; Child contact eligibility starts at four.
88:83E6   8   8   LDA #$0F
88:83E8   8   8   JSL $848F07       ; Select script $0F.
88:83EC   8   8   LDA #$06
88:83EE   8   8   STA $12           ; Queue offset six.
88:83F0   8   8   JMP $8403         ; Join common setup.
```

### 88:83F3

Primary preparation.

```asm
; Source    M   X   Instruction       Interpretation
88:83F3   8   8   LDA #$02
88:83F5   8   8   STA $01           ; Next update selects offset two.
88:83F7   8   8   STA $27           ; Seed two in the eligibility byte.
88:83F9   8   8   LDA #$0A
88:83FB   8   8   JSL $848F07       ; Resolve $0A now.
88:83FF   8   8   LDA #$04
88:8401   8   8   STA $12           ; Queue offset four.
```

### 88:8403

Common setup leaves velocity and fractions as allocated.

```asm
; Source    M   X   Instruction       Interpretation
88:8403   8   8   LDA #$04
88:8405   8   8   STA $26           ; Set contact amount four.
88:8407   8   8   REP #$20
88:8409  16   8   LDA #$C3FF
88:840C  16   8   STA $20           ; Install the same rectangle on both forms.
88:840E  16   8   SEP #$20
88:8410   8   8   STZ $28           ; Clear response row.
88:8412   8   8   RTS
```

### 88:8413

Integrate the primary before sampling material.

```asm
; Source    M   X   Instruction       Interpretation
88:8413   8   8   JSL $82820A       ; Add VX and subtract VY in fixed point.
88:8417   8   8   STZ $29           ; Clear X offset.
88:8419   8   8   STZ $2A           ; Clear Y offset.
88:841B   8   8   JSL $8490A0       ; Sample at the new integer origin.
88:841F   8   8   CMP #$00          ; Compare A explicitly since the sampler restores D last.
88:8421   8   8   BEQ $88:848E      ; Only material zero continues flight.
88:8423   8   8   LDA #$06
88:8425   8   8   STA $01           ; Commit phase six before any child request.
88:8427   8   8   LDA #$0B
88:8429   8   8   JSL $848F07       ; Resolve impact script $0B.
88:842D   8   8   LDA #$02
88:842F   8   8   STA $37           ; Allow two requests.
88:8431   8   8   LDA $37           ; First pass has X8, the loop back has X16. Neither instruction before REP depends on index width.
88:8433   8   8   BEQ $88:8494      ; Successful pair exits on zero.
88:8435   8   8   REP #$10          ; Require 16-bit X.
```

### 88:8437

First free slot receives the right-moving child.

```asm
; Source    M   X   Instruction       Interpretation
88:8437   8  16   JSL $828358       ; Try the same eight-slot pool.
88:843B   8  16   BNE $88:8494      ; Stop the loop immediately on failure.
88:843D   8  16   LDA #$2E
88:843F   8  16   STA $000A,X       ; Write the same local ID.
88:8442   8  16   INC $0000,X       ; Activate.
88:8445   8  16   LDA $11
88:8447   8  16   AND #$F1
88:8449   8  16   ORA #$04
88:844B   8  16   STA $0011,X       ; Replace bits one to three of flags with $04.
88:844E   8  16   LDA $16
88:8450   8  16   STA $0016,X       ; Inherit sheet.
88:8453   8  16   LDA $18
88:8455   8  16   STA $0018,X       ; Inherit the companion lookup.
88:8458   8  16   LDA #$01
88:845A   8  16   STA $000B,X       ; Set parameter one.
88:845D   8  16   REP #$20
88:845F  16  16   LDA $05
88:8461  16  16   STA $0005,X       ; Copy integer X only.
88:8464  16  16   LDA $08
88:8466  16  16   STA $0008,X       ; Copy integer Y only.
88:8469  16  16   STZ $001C,X       ; No vertical speed.
88:846C  16  16   SEP #$20
88:846E   8  16   LDA $37
88:8470   8  16   CMP #$01
88:8472   8  16   BEQ $88:847F      ; Counter one selects the leftward child.
88:8474   8  16   REP #$20
88:8476  16  16   LDA #$0400
88:8479  16  16   STA $001A,X       ; Counter two writes plus four pixels per moving update.
88:847C  16  16   JMP $8487         ; Join decrement with M16.
```

### 88:847F

Second successful request and loop back.

```asm
; Source    M   X   Instruction       Interpretation
88:847F   8  16   REP #$20
88:8481  16  16   LDA #$FC00
88:8484  16  16   STA $001A,X       ; Minus four pixels per update.
88:8487  16  16   SEP #$20
88:8489   8  16   DEC $37           ; Count only successful allocations.
88:848B   8  16   JMP $8431         ; Repeat with X still wide.
```

### 88:848E

No terrain response.

```asm
; Source    M   X   Instruction       Interpretation
88:848E   8   8   SEP #$10
88:8490   8   8   JSL $848EEA       ; Tick the flight script.
```

### 88:8494

Common exit after requests or continued flight.

```asm
; Source    M   X   Instruction       Interpretation
88:8494   8  16   SEP #$10          ; Normalize X, already narrow on the material-zero path.
88:8496   8   8   RTS
```

### 88:8497

Horizontal child.

```asm
; Source    M   X   Instruction       Interpretation
88:8497   8   8   JSL $82823E       ; Integrate X only, with no terrain sample.
88:849B   8   8   JSL $848EEA       ; Tick the script. No local expiry test.
88:849F   8   8   RTS
```

### 88:84A0

Impact phase tests script flags before ticking.

```asm
; Source    M   X   Instruction       Interpretation
88:84A0   8   8   LDA $0F
88:84A2   8   8   BPL $88:84AB      ; Bit seven clear selects a tick.
88:84A4   8   8   JSL $8283A3       ; Release immediately on the negative flag.
88:84A8   8   8   JMP $84AF         ; Still return to the common contact and camera calls.
```

### 88:84AB

Nonterminal impact path.

```asm
; Source    M   X   Instruction       Interpretation
88:84AB   8   8   JSL $848EEA       ; Advance and defer any new flag test until next call.
88:84AF   8   8   RTS
```

### 82:8358

Projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30
82:835A  16  16   LDX #$1428        ; First slot.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Require a zero word at +$00, including +$01.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Stride 64.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Eight slots in all.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Exhaustion returns A=1, Z clear and X wide.
82:8371   8  16   RTL
```

### 82:833B

Shared success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, preserving the vacant address in X.
82:833D   8  16   RTL
```

### 82:83A3

Release clears four words.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase.
82:83A7  16   8   STZ $02           ; Clear both substates.
82:83A9  16   8   STZ $0E           ; Clear visibility and script flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C..2D. Coordinates, damage, eligibility and queue selection survive.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 82:820A

Signed fixed-point integration.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add X speed to the low word.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Sign-extend negative speed with $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Complete X after carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC               ; Set carry before Y subtraction.
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; A negative Y speed moves down.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative VY extends through scratch.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Complete Y after borrow.
82:823C   8   8   PLP               ; Restore caller status.
```

### 82:823D

Integrator return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return to byte-width caller.
```

### 82:823E

Horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add VX to the fraction and low integer byte.
82:8245  16   8   STA $04
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Negative uses $FF extension.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; Propagate carry into the high X byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore status.
```

### 82:8254

Rightward return.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; Long return.
```

### 82:8255

Leftward extension.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add minus one plus carry.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore status.
```

### 82:825C

Leftward return.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Long return.
```

### 82:80B4

Camera gate after the local phase.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject when unsigned X minus camera X plus 32 is at least 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept when unsigned Y minus camera Y plus 16 is below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear marker on rejection.
82:80D8   8   8   RTL
```

### 82:80D9

Accepted origin.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish $81 before capacity checks.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Nonnegative queue selection uses the stored byte offset.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; No activity recheck on this path.
```

### 82:8135

Primary queue.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Full at 32, leaving marker unchanged.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the direct page pointer.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment count.
82:8149   8   8   RTL
```

### 82:814A

Child queue.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; Same capacity.
82:8151   8   8   ASL A
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Store the direct page pointer.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increment count.
82:815E   8   8   RTL
```

### 84:9B03

Contact gating.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero eligibility exits.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Zero previous visibility skips interaction.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Global block also skips.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Redirect to vehicle.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; Second redirect condition.
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; Test player rectangle.
84:9B23   8  16   BCC $84:9B3E      ; No overlap.
84:9B25   8  16   JMP $9D07         ; Resolve player response.
```

### 84:9B28

Vehicle target instead of player.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require activity.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Require clear reaction.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test vehicle rectangle.
84:9B39   8  16   BCC $84:9B3E      ; No overlap.
84:9B3B   8  16   JMP $9D7E         ; Resolve vehicle response.
```

### 84:9B3E

Miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Zero result.
84:9B42   8   8   RTL
```

### 84:9B79

Eligibility zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Zero result.
84:9B7D   8   8   RTL
```

### 88:DAD3

Actor $69 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DAD3   8   8   LDX $01
88:DAD5   8   8   JMP ($DAD8,X)     ; Use the outer offset.
```

### 88:DAE0

Body setup before the projectile attack.

```asm
; Source    M   X   Instruction       Interpretation
88:DAE0   8   8   JSL $82827D       ; Common initializer supplies sheet $A8.
88:DAE4   8   8   LDA $11
88:DAE6   8   8   AND #$0E
88:DAE8   8   8   STA $34           ; Save presentation bits for the primary shot.
88:DAEA   8   8   LDA #$04
88:DAEC   8   8   STA $12
88:DAEE   8   8   LDA #$08
88:DAF0   8   8   STA $26
88:DAF2   8   8   LDA #$20
88:DAF4   8   8   STA $27           ; Set initial HP byte to 32.
88:DAF6   8   8   LDA #$00
88:DAF8   8   8   JSL $848F07       ; Initialize script zero.
88:DAFC   8   8   LDA #$01
88:DAFE   8   8   STA $30           ; Disable incoming hits during setup.
88:DB00   8   8   REP #$20
88:DB02  16   8   LDA #$D820
88:DB05  16   8   STA $20           ; Set body rectangle.
88:DB07  16   8   LDA #$0064
88:DB0A  16   8   STA $0C           ; Start a word countdown at 100.
88:DB0C  16   8   SEP #$20
88:DB0E   8   8   LDA #$01
88:DB10   8   8   STA $1F81
88:DB13   8   8   LDA #$02
88:DB15   8   8   STA $01           ; Enter introductory phase.
88:DB17   8   8   STZ $38           ; Default to a jump without projectiles.
88:DB19   8   8   LDA $1F7D
88:DB1C   8   8   CMP #$02
88:DB1E   8   8   BNE $88:DB2B      ; Only encounter state two shortcuts the intro.
88:DB20   8   8   LDA #$08
88:DB22   8   8   STA $02           ; Select substate eight.
88:DB24   8   8   LDA #$2E
88:DB26   8   8   STA $0C           ; Low byte now 46.
88:DB28   8   8   JMP $DB2F         ; Finish setup.
```

### 88:DB2B

Long intro route.

```asm
; Source    M   X   Instruction       Interpretation
88:DB2B   8   8   LDA #$00
88:DB2D   8   8   STA $02           ; Select offset zero.
88:DB2F   8   8   RTL
```

### 88:DB30

Introductory dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DB30   8   8   LDX $02
88:DB32   8   8   JSR ($DB36,X)     ; Program-bank substate word.
88:DB35   8   8   RTL
```

### 88:DBD9

Join from the long route.

```asm
; Source    M   X   Instruction       Interpretation
88:DBD9   8   8   LDA $1F2C
88:DBDC   8   8   BMI $88:DBE9      ; Wait on global bit seven.
88:DBDE   8   8   LDA #$08
88:DBE0   8   8   STA $02           ; Advance to eight.
88:DBE2   8   8   LDA #$02
88:DBE4   8   8   STA $1F7D         ; Publish encounter state two.
88:DBE7   8   8   STZ $0C           ; Reset low countdown.
88:DBE9   8   8   JSL $8280B4       ; Request camera submission.
88:DBED   8   8   RTS
```

### 88:DBEE

Camera and delay gate.

```asm
; Source    M   X   Instruction       Interpretation
88:DBEE   8   8   REP #$20
88:DBF0  16   8   LDA $1E60
88:DBF3  16   8   CMP $1E5E
88:DBF6  16   8   BNE $88:DC1F      ; Require horizontal bounds to agree.
88:DBF8  16   8   SEP #$20
88:DBFA   8   8   LDA $0C16
88:DBFD   8   8   BNE $88:DC08      ; Bypass one setup call if the player flag is set.
88:DBFF   8   8   JSL $849FE6       ; Run setup service.
88:DC03   8   8   LDA #$01
88:DC05   8   8   STA $1F49         ; Set global flag.
88:DC08   8   8   LDA $0C
88:DC0A   8   8   BEQ $88:DC11      ; A zero byte at entry permits progress.
88:DC0C   8   8   DEC $0C           ; Otherwise consume one update.
88:DC0E   8   8   JMP $DC21         ; Submit while waiting.
```

### 88:DC11

Start health sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:DC11   8   8   REP #$20
88:DC13  16   8   TDC
88:DC14  16   8   STA $1F0E         ; Store this actor address.
88:DC17  16   8   SEP #$20
88:DC19   8   8   STZ $27           ; Clear HP.
88:DC1B   8   8   LDA #$0A
88:DC1D   8   8   STA $02           ; Select substate ten.
88:DC1F   8   8   SEP #$20
88:DC21   8   8   JSL $8280B4       ; Submit.
88:DC25   8   8   RTS
```

### 88:DC26

Fill on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
88:DC26   8   8   STZ $1F49
88:DC29   8   8   LDA $0B9C
88:DC2C   8   8   LSR A
88:DC2D   8   8   BCC $88:DC65      ; Even parity skips the increment and completion test.
88:DC2F   8   8   LDA $27
88:DC31   8   8   AND #$7F
88:DC33   8   8   CMP #$20
88:DC35   8   8   BEQ $88:DC45      ; A value already at 32 selects the player gate.
88:DC37   8   8   INC A
88:DC38   8   8   ORA #$80
88:DC3A   8   8   STA $27           ; Increment and tag the HP byte.
88:DC3C   8   8   LDA #$0C
88:DC3E   8   8   JSL $8088CD       ; Issue a control cue.
88:DC42   8   8   JMP $DC65         ; Submit.
```

### 88:DC45

Transition to intro exit.

```asm
; Source    M   X   Instruction       Interpretation
88:DC45   8   8   LDA $0BD3
88:DC48   8   8   AND #$04
88:DC4A   8   8   BEQ $88:DC65      ; Require bit two of player +$2B.
88:DC4C   8   8   LDA #$00
88:DC4E   8   8   JSL $848F07       ; Select script zero.
88:DC52   8   8   LDA #$0C
88:DC54   8   8   STA $02           ; Install offset twelve.
88:DC56   8   8   LDA #$10
88:DC58   8   8   STA $0C           ; Wait sixteen decrements.
88:DC5A   8   8   LDA $1F26
88:DC5D   8   8   BEQ $88:DC65      ; Skip optional cue.
88:DC5F   8   8   LDA #$24
88:DC61   8   8   JSL $8087A2       ; Issue the optional control request.
88:DC65   8   8   JSL $8280B4       ; Submit.
88:DC69   8   8   RTS
```

### 88:DC6A

Combat begins only on the update after countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
88:DC6A   8   8   LDA $0C
88:DC6C   8   8   BNE $88:DC83      ; Nonzero decrements.
88:DC6E   8   8   LDA #$04
88:DC70   8   8   STA $01           ; Enter outer state four.
88:DC72   8   8   LDA #$00
88:DC74   8   8   STA $02           ; Select jump first.
88:DC76   8   8   STZ $03           ; Reset substate.
88:DC78   8   8   STZ $38           ; First jump is unarmed.
88:DC7A   8   8   STZ $30           ; Clear incoming-hit gate.
88:DC7C   8   8   JSL $849FFE       ; Run shared transition service.
88:DC80   8   8   JMP $DC85         ; Tick script.
```

### 88:DC83

Final intro delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DC83   8   8   DEC $0C           ; Consume one.
88:DC85   8   8   JSL $848EEA       ; Advance.
88:DC89   8   8   JSL $8280B4       ; Submit.
88:DC8D   8   8   RTS
```

### 88:DC8E

Combat begins with action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:DC8E   8   8   LDX $02
88:DC90   8   8   JSR ($DD07,X)     ; Call a branch of $DD07 before incoming-hit resolution.
88:DC93   8   8   LDA $27
88:DC95   8   8   BEQ $88:DD03      ; Zero HP goes to camera path.
```

### 88:DD03

Camera after combat.

```asm
; Source    M   X   Instruction       Interpretation
88:DD03   8   8   JML $8280B4       ; Submit via the actor origin.
```

### 88:DD0F

Jump internals.

```asm
; Source    M   X   Instruction       Interpretation
88:DD0F   8   8   LDX $03
88:DD11   8   8   JSR ($DD15,X)     ; Select substate by byte offset.
88:DD14   8   8   RTS
```

### 88:DD23

Launch.

```asm
; Source    M   X   Instruction       Interpretation
88:DD23   8   8   LDA #$02
88:DD25   8   8   JSL $848F07       ; Select script two.
88:DD29   8   8   REP #$20
88:DD2B  16   8   LDA #$0600
88:DD2E  16   8   STA $1C           ; Begin at six pixels per update upward.
88:DD30  16   8   LDA $0BAD
88:DD33  16   8   SEC
88:DD34  16   8   SBC $05
88:DD36  16   8   BCS $88:DD41      ; Choose plus 64 when player X is at or beyond body X.
88:DD38  16   8   LDA #$FFC0
88:DD3B  16   8   STA $0000         ; Otherwise select minus 64.
88:DD3E  16   8   JMP $DD47         ; Join the velocity calculation.
```

### 88:DD41

Derive X speed and take the first step.

```asm
; Source    M   X   Instruction       Interpretation
88:DD41  16   8   LDA #$0040
88:DD44  16   8   STA $0000         ; Store +64.
88:DD47  16   8   LDA $0BAD
88:DD4A  16   8   CLC
88:DD4B  16   8   ADC $0000
88:DD4E  16   8   SEC
88:DD4F  16   8   SBC $05
88:DD51  16   8   ASL A
88:DD52  16   8   ASL A
88:DD53  16   8   STA $1A           ; VX is four times the signed integer delta to the offset target.
88:DD55  16   8   SEP #$20
88:DD57   8   8   LDA #$30
88:DD59   8   8   STA $1E           ; Gravity is 48 subpixels per update.
88:DD5B   8   8   JSL $8281E8       ; Subtract gravity before integrating.
88:DD5F   8   8   LDA #$02
88:DD61   8   8   STA $03           ; Enter substate two.
88:DD63   8   8   STZ $35           ; Clear the descent latch.
88:DD65   8   8   RTS
```

### 88:DD66

Airborne script checks.

```asm
; Source    M   X   Instruction       Interpretation
88:DD66   8   8   LDA $0F
88:DD68   8   8   BPL $88:DD8B      ; Nonnegative flags go directly to physics.
88:DD6A   8   8   LDA $0F
88:DD6C   8   8   AND #$01
88:DD6E   8   8   BNE $88:DD8B      ; Bit zero also bypasses selection.
88:DD70   8   8   LDA $38
88:DD72   8   8   BEQ $88:DD85      ; Unarmed jump uses script three.
88:DD74   8   8   LDA $0F
88:DD76   8   8   AND #$02
88:DD78   8   8   CMP #$02
88:DD7A   8   8   BEQ $88:DD8B      ; Bit one bypasses script seven.
88:DD7C   8   8   LDA #$07
88:DD7E   8   8   JSL $848F07       ; Select seven.
88:DD82   8   8   JMP $DD8B         ; Join motion.
```

### 88:DD85

Jump step.

```asm
; Source    M   X   Instruction       Interpretation
88:DD85   8   8   LDA #$03
88:DD87   8   8   JSL $848F07       ; Unarmed script.
88:DD8B   8   8   JSL $8281E8       ; Subtract gravity and move.
```

### 88:DD8F

First negative VY can trigger the first request.

```asm
; Source    M   X   Instruction       Interpretation
88:DD8F   8   8   LDA $35
88:DD91   8   8   BNE $88:DDB7      ; Skip repeated descent test.
88:DD93   8   8   REP #$20
88:DD95  16   8   LDA $1C
88:DD97  16   8   BPL $88:DDB7      ; Zero still follows the nonnegative path.
88:DD99  16   8   SEP #$20
88:DD9B   8   8   LDA $38
88:DD9D   8   8   BEQ $88:DDB5      ; A clear attack flag only sets the latch.
88:DD9F   8   8   LDA #$04
88:DDA1   8   8   STA $03           ; Enter the suspended firing substate.
88:DDA3   8   8   LDA #$09
88:DDA5   8   8   JSL $848F07       ; Select nine.
88:DDA9   8   8   LDA #$01
88:DDAB   8   8   STA $37           ; Start at row one.
88:DDAD   8   8   JSR $E2C4         ; Attempt the vertical shot.
88:DDB0   8   8   DEC $37           ; Consume the row even if the pool is full.
88:DDB2   8   8   JMP $DDF5         ; Skip the ordinary movement tail.
```

### 88:DDB5

Nonfiring landing and side tests.

```asm
; Source    M   X   Instruction       Interpretation
88:DDB5   8   8   INC $35           ; Mark descent.
88:DDB7   8   8   SEP #$20          ; Normalize both M paths.
88:DDB9   8   8   JSL $8491BE       ; Read contact flags.
88:DDBD   8   8   LDA $2B
88:DDBF   8   8   AND #$04
88:DDC1   8   8   BNE $88:DDD2      ; Ground selects landing.
88:DDC3   8   8   LDA $2B
88:DDC5   8   8   AND #$01
88:DDC7   8   8   BNE $88:DDE3      ; Side contact changes velocity.
88:DDC9   8   8   LDA $2B
88:DDCB   8   8   AND #$02
88:DDCD   8   8   BNE $88:DDE3      ; Same for the other side.
88:DDCF   8   8   JMP $DDF1         ; Otherwise advance.
```

### 88:DDD2

Landing.

```asm
; Source    M   X   Instruction       Interpretation
88:DDD2   8   8   LDA #$04
88:DDD4   8   8   JSL $848F07       ; Select script four.
88:DDD8   8   8   LDA #$08
88:DDDA   8   8   STA $03           ; Use substate eight.
88:DDDC   8   8   LDA #$1E
88:DDDE   8   8   STA $0C           ; Store 30.
88:DDE0   8   8   JMP $DDF5         ; Return.
```

### 88:DDE3

Side contact or ordinary end.

```asm
; Source    M   X   Instruction       Interpretation
88:DDE3   8   8   LDA $35
88:DDE5   8   8   BNE $88:DDEB      ; After descent skip the Y reset.
88:DDE7   8   8   REP #$20
88:DDE9  16   8   STZ $1C           ; Clear vertical speed.
88:DDEB  16   8   REP #$20
88:DDED  16   8   STZ $1A           ; Always clear X on this branch.
88:DDEF  16   8   SEP #$20
88:DDF1   8   8   JSL $848EEA       ; Advance.
88:DDF5   8   8   RTS               ; Firing may return with X16, which the subsequent contact code also requests.
```

### 88:DDF9

Firing pause waits on existing script flags.

```asm
; Source    M   X   Instruction       Interpretation
88:DDF9   8   8   LDA $0F
88:DDFB   8   8   BPL $88:DE1C      ; While bit seven is clear, tick without moving.
88:DDFD   8   8   LDA $37
88:DDFF   8   8   BMI $88:DE0F      ; A negative row means both requests have been consumed.
88:DE01   8   8   LDA #$09
88:DE03   8   8   JSL $848F07       ; Rewind script nine.
88:DE07   8   8   JSR $E2C4         ; Attempt row zero.
88:DE0A   8   8   DEC $37           ; Wrap the count to $FF regardless of success.
88:DE0C   8   8   JMP $DE1C         ; Tick the restarted script immediately.
```

### 88:DE0F

Second completion.

```asm
; Source    M   X   Instruction       Interpretation
88:DE0F   8   8   LDA #$0A
88:DE11   8   8   STA $03           ; Select offset ten.
88:DE13   8   8   LDA #$08
88:DE15   8   8   JSL $848F07       ; Switch to script eight.
88:DE19   8   8   JMP $DE20         ; Return without a tick.
```

### 88:DE1C

Firing pause tick.

```asm
; Source    M   X   Instruction       Interpretation
88:DE1C   8   8   JSL $848EEA       ; Advance one animation unit.
88:DE20   8   8   RTS
```

### 88:DE79

After the pause.

```asm
; Source    M   X   Instruction       Interpretation
88:DE79   8   8   LDA $0F
88:DE7B   8   8   BPL $88:DE8A      ; Nonnegative flags wait.
88:DE7D   8   8   LDA #$06
88:DE7F   8   8   STA $03           ; Resume motion through substate six.
88:DE81   8   8   LDA #$05
88:DE83   8   8   JSL $848F07       ; Select five.
88:DE87   8   8   JMP $DE8E         ; Return.
```

### 88:DE8A

Pause wait.

```asm
; Source    M   X   Instruction       Interpretation
88:DE8A   8   8   JSL $848EEA       ; Tick.
88:DE8E   8   8   RTS
```

### 88:DE21

Resumed motion.

```asm
; Source    M   X   Instruction       Interpretation
88:DE21   8   8   JSL $8281E8       ; Resume gravity.
88:DE25   8   8   JSL $8491BE       ; Read terrain response.
88:DE29   8   8   LDA $2B
88:DE2B   8   8   AND #$04
88:DE2D   8   8   BNE $88:DE3E      ; Landing.
88:DE2F   8   8   LDA $2B
88:DE31   8   8   AND #$01
88:DE33   8   8   BNE $88:DE4F      ; Side contact.
88:DE35   8   8   LDA $2B
88:DE37   8   8   AND #$02
88:DE39   8   8   BNE $88:DE4F      ; Other side.
88:DE3B   8   8   JMP $DE57         ; Tick.
```

### 88:DE3E

Landing from resumed motion.

```asm
; Source    M   X   Instruction       Interpretation
88:DE3E   8   8   LDA #$08
88:DE40   8   8   STA $03           ; Offset eight.
88:DE42   8   8   LDA #$04
88:DE44   8   8   JSL $848F07       ; Select script four.
88:DE48   8   8   LDA #$0A
88:DE4A   8   8   STA $0C           ; Seed ten.
88:DE4C   8   8   JMP $DE5B         ; Return.
```

### 88:DE4F

Wall stop.

```asm
; Source    M   X   Instruction       Interpretation
88:DE4F   8   8   REP #$20
88:DE51  16   8   STZ $1A           ; Clear horizontal speed.
88:DE53  16   8   STZ $1C           ; Clear vertical speed.
88:DE55  16   8   SEP #$20
88:DE57   8   8   JSL $848EEA       ; Advance.
88:DE5B   8   8   RTS
```

### 88:DE5C

Landing animation.

```asm
; Source    M   X   Instruction       Interpretation
88:DE5C   8   8   LDA $0F
88:DE5E   8   8   BPL $88:DE69      ; Wait for a negative flag.
88:DE60   8   8   LDA #$01
88:DE62   8   8   JSL $848F07       ; Select one.
88:DE66   8   8   JMP $DE70         ; Install next delay.
```

### 88:DE69

Wait branch.

```asm
; Source    M   X   Instruction       Interpretation
88:DE69   8   8   JSL $848EEA       ; Tick.
88:DE6D   8   8   JMP $DE78         ; Return.
```

### 88:DE70

Landing delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DE70   8   8   LDA #$04
88:DE72   8   8   STA $0C           ; Replace prior timer with four.
88:DE74   8   8   LDA #$0C
88:DE76   8   8   STA $03           ; Enter offset twelve.
88:DE78   8   8   RTS
```

### 88:DE8F

Return to selection.

```asm
; Source    M   X   Instruction       Interpretation
88:DE8F   8   8   LDA $0C
88:DE91   8   8   BNE $88:DEA6      ; Wait while nonzero.
88:DE93   8   8   LDA #$00
88:DE95   8   8   JSL $848F07       ; Select zero.
88:DE99   8   8   LDA #$1E
88:DE9B   8   8   STA $0C           ; Hold for 30 decrements.
88:DE9D   8   8   LDA #$04
88:DE9F   8   8   STA $02           ; Enter action four.
88:DEA1   8   8   STZ $03           ; Reset substate.
88:DEA3   8   8   JMP $DEAC         ; Return.
```

### 88:DEA6

Delay.

```asm
; Source    M   X   Instruction       Interpretation
88:DEA6   8   8   DEC $0C           ; Count down.
88:DEA8   8   8   JSL $848EEA       ; Advance script.
88:DEAC   8   8   RTS
```

### 88:E058

Action four can arm the next jump.

```asm
; Source    M   X   Instruction       Interpretation
88:E058   8   8   REP #$20
88:E05A  16   8   LDA #$D820
88:E05D  16   8   STA $20           ; Restore rectangle.
88:E05F  16   8   SEP #$20
88:E061   8   8   JSL $879ED4       ; Orient to player.
88:E065   8   8   LDA $0C
88:E067   8   8   BEQ $88:E06E      ; Decide only on entry with zero timer.
88:E069   8   8   DEC $0C           ; Otherwise decrement.
88:E06B   8   8   JMP $E0EE         ; Tick.
```

### 88:E06E

Override.

```asm
; Source    M   X   Instruction       Interpretation
88:E06E   8   8   LDA $0C16
88:E071   8   8   BEQ $88:E076      ; Zero reads player delta.
88:E073   8   8   JMP $E0DF         ; Nonzero forces an armed jump.
```

### 88:E076

Ordinary coordinate range uses the first random branch.

```asm
; Source    M   X   Instruction       Interpretation
88:E076   8   8   REP #$20
88:E078  16   8   LDA $0BAD
88:E07B  16   8   SEC               ; Player X minus body X.
88:E07C  16   8   SBC $05
88:E07E  16   8   BCC $88:E084      ; Borrow leaves a negative difference unchanged.
88:E080  16   8   EOR #$FFFF
88:E083  16   8   INC A             ; Otherwise negate it. For ordinary coordinates the result is minus the absolute separation.
88:E084  16   8   CMP #$0050
88:E087  16   8   BPL $88:E09E      ; BPL tests bit 15 of the wrapped result after subtracting 80. It stays negative for separations through 32688.
88:E089  16   8   SEP #$20
88:E08B   8   8   JSL $849086       ; Sample the generator.
88:E08F   8   8   AND #$07
88:E091   8   8   BEQ $88:E0DF      ; Zero arms the jump.
88:E093   8   8   CMP #$01
88:E095   8   8   BEQ $88:E0E6      ; One selects unarmed.
88:E097   8   8   CMP #$05
88:E099   8   8   BMI $88:E0D6      ; Two through four select action six.
88:E09B   8   8   JMP $E0CD         ; Five through seven select action two.
```

### 88:E09E

Large word differences only.

```asm
; Source    M   X   Instruction       Interpretation
88:E09E  16   8   REP #$20
88:E0A0  16   8   CMP #$00A0
88:E0A3  16   8   BPL $88:E0BA      ; Apply the same N test after subtracting 160.
88:E0A5  16   8   SEP #$20
88:E0A7   8   8   JSL $849086       ; Sample.
88:E0AB   8   8   AND #$07
88:E0AD   8   8   BEQ $88:E0E6      ; Zero unarmed.
88:E0AF   8   8   CMP #$04
88:E0B1   8   8   BMI $88:E0CD      ; One to three select two.
88:E0B3   8   8   CMP #$06
88:E0B5   8   8   BMI $88:E0D6      ; Four or five select six.
88:E0B7   8   8   JMP $E0DF         ; Otherwise armed.
```

### 88:E0BA

Third policy.

```asm
; Source    M   X   Instruction       Interpretation
88:E0BA  16   8   SEP #$20
88:E0BC   8   8   JSL $849086       ; Sample.
88:E0C0   8   8   AND #$07
88:E0C2   8   8   CMP #$02
88:E0C4   8   8   BMI $88:E0CD      ; Zero or one selects two.
88:E0C6   8   8   CMP #$04
88:E0C8   8   8   BMI $88:E0D6      ; Two or three selects six.
88:E0CA   8   8   JMP $E0DF         ; Otherwise armed.
```

### 88:E0CD

Other action.

```asm
; Source    M   X   Instruction       Interpretation
88:E0CD   8   8   LDA #$02
88:E0CF   8   8   STA $02           ; Select two.
88:E0D1   8   8   STZ $03
88:E0D3   8   8   JMP $E0EE         ; Tick.
```

### 88:E0D6

Other action.

```asm
; Source    M   X   Instruction       Interpretation
88:E0D6   8   8   LDA #$06
88:E0D8   8   8   STA $02           ; Select six.
88:E0DA   8   8   STZ $03
88:E0DC   8   8   JMP $E0EE         ; Tick.
```

### 88:E0DF

Armed jump.

```asm
; Source    M   X   Instruction       Interpretation
88:E0DF   8   8   LDA #$01
88:E0E1   8   8   STA $38           ; Latch one in +$38.
88:E0E3   8   8   JMP $E0E8         ; Join jump selection.
```

### 88:E0E6

Unarmed and shared exit.

```asm
; Source    M   X   Instruction       Interpretation
88:E0E6   8   8   STZ $38           ; Clear latch.
88:E0E8   8   8   LDA #$00
88:E0EA   8   8   STA $02           ; Jump action zero.
88:E0EC   8   8   STZ $03           ; Reset substate.
88:E0EE   8   8   JSL $848EEA       ; Tick.
88:E0F2   8   8   RTS
```

### 88:E2C4

Actor $69 shared primary creator.

```asm
; Source    M   X   Instruction       Interpretation
88:E2C4   8   8   LDA #$10
88:E2C6   8   8   STA $0C           ; Write 16 into the body timer before allocation.
88:E2C8   8   8   LDA $37
88:E2CA   8   8   ASL A             ; Row one then zero, two bytes per row.
88:E2CB   8   8   TAX
88:E2CC   8   8   REP #$20
88:E2CE  16   8   LDA $D834,X       ; Read horizontal magnitude under DB=$86.
88:E2D1  16   8   STA $0000
88:E2D4  16   8   LDA $11
88:E2D6  16   8   AND #$0040
88:E2D9  16   8   BNE $88:E2E5      ; Bit six preserves it.
88:E2DB  16   8   LDA $0000
88:E2DE  16   8   EOR #$FFFF
88:E2E1  16   8   INC A
88:E2E2  16   8   STA $0000         ; Otherwise negate.
88:E2E5  16   8   LDA $D838,X       ; Read vertical magnitude.
88:E2E8  16   8   EOR #$FFFF
88:E2EB  16   8   INC A
88:E2EC  16   8   STA $0002         ; Negate to move down under the subtractive Y convention.
88:E2EF  16   8   SEP #$20
88:E2F1   8   8   REP #$10
88:E2F3   8  16   JSL $828358       ; Request one projectile with X wide.
```

### 88:E2F7

Write a primary on success.

```asm
; Source    M   X   Instruction       Interpretation
88:E2F7   8  16   BNE $88:E336      ; Nonzero exits without writes.
88:E2F9   8  16   LDA #$2E
88:E2FB   8  16   STA $000A,X       ; Selector $2E.
88:E2FE   8  16   INC $0000,X       ; Activate by increment.
88:E301   8  16   REP #$20
88:E303  16  16   LDA $05
88:E305  16  16   STA $0005,X       ; Integer X from actor.
88:E308  16  16   LDA $08
88:E30A  16  16   CLC
88:E30B  16  16   ADC #$000D
88:E30E  16  16   STA $0008,X       ; Integer Y plus 13.
88:E311  16  16   LDA $0000
88:E314  16  16   STA $001A,X       ; Row one gives zero, row zero plus or minus 342 subpixels.
88:E317  16  16   LDA $0002
88:E31A  16  16   STA $001C,X       ; Row one gives -768, row zero -686.
88:E31D  16  16   SEP #$20
88:E31F   8  16   LDA $11
88:E321   8  16   ORA $34
88:E323   8  16   STA $0011,X       ; Merge flags with setup bits.
88:E326   8  16   LDA $16
88:E328   8  16   STA $0016,X       ; Inherit $A8.
88:E32B   8  16   LDA $18
88:E32D   8  16   STA $0018,X       ; Inherit +$18.
88:E330   8  16   STZ $000B,X       ; Zero selects the falling primary.
88:E333   8  16   JMP $E336         ; Both paths return with X16.
```

### 88:E336

Creator returns.

```asm
; Source    M   X   Instruction       Interpretation
88:E336   8  16   RTS               ; Caller consumes the row on either result.
```

### 82:81E8

Jump gravity.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Only the low adjustment byte matters.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; After negation VY becomes VY minus unsigned gravity.
82:81F9  16   8   BRA $82:820B      ; Enter the integrator after its PHP.
```

### 80:D550

Separate type 3 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear queue marker.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double object ID.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Indexed jump into the bank $80 actor directory.
```

### 80:FBC5

Actor $66.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $88D1B1       ; Stage 09 record 45 uses parameter six. A dynamic variant uses eight.
80:FBC9   8   8   RTS
```

### 80:FBCA

Actor $67.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; Stage 09 record 48, parameter zero.
80:FBCE   8   8   RTS
```

### 80:FBD4

Actor $69.

```asm
; Source    M   X   Instruction       Interpretation
80:FBD4   8   8   JSL $88DAD3       ; Enter the dynamically allocated shooter.
80:FBD8   8   8   RTS
```

### 83:E7E1

Actor $67.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01
83:E7E3   8   8   JMP ($E7E6,X)     ; Initial offset zero.
```

### 83:E7EC

One conditional route to the shooter.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D
83:E7EF   8   8   CMP #$03
83:E7F1   8   8   BEQ $83:E80B      ; State three retires immediately.
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; Other states except two enter another path.
83:E7F7   8   8   REP #$20
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E
83:E7FF  16   8   STA $1E60         ; Set both horizontal bounds to $0A80.
83:E802  16   8   SEP #$20
83:E804   8   8   JSR $EF1F         ; Try a separate actor $66.
83:E807   8   8   JSL $88D808       ; Independently try $69.
83:E80B   8   8   JML $828398       ; Retire even if both attempts failed.
```

### 83:EF1F

First allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:EF1F   8   8   JSL $828321       ; Try type 3.
```

### 83:EF23

Dynamic $66.

```asm
; Source    M   X   Instruction       Interpretation
83:EF23   8  16   BNE $83:EF32      ; Failure skips setup.
83:EF25   8  16   INC $0000,X
83:EF28   8  16   LDA #$66
83:EF2A   8  16   STA $000A,X       ; Write $66.
83:EF2D   8  16   LDA #$08
83:EF2F   8  16   STA $000B,X       ; Parameter eight.
83:EF32   8  16   SEP #$10          ; Narrow X.
83:EF34   8   8   RTS
```

### 88:D1B1

Actor $66.

```asm
; Source    M   X   Instruction       Interpretation
88:D1B1   8   8   LDX $01
88:D1B3   8   8   JSR ($D1C3,X)     ; Select outer routine.
```

### 88:D204

Tail of $66 setup.

```asm
; Source    M   X   Instruction       Interpretation
88:D204   8   8   LDA $0B
88:D206   8   8   STA $02           ; Copy parameter to action.
88:D208   8   8   LDA $1F7D
88:D20B   8   8   CMP #$02
88:D20D   8   8   BNE $88:D213      ; Keep the parameter unless state two overrides it.
88:D20F   8   8   LDA #$0E
88:D211   8   8   STA $02           ; Override with $0E, including the $83:EF1F request if encounter state two persists.
88:D213   8   8   RTS
```

### 88:D214

Actor $66 active.

```asm
; Source    M   X   Instruction       Interpretation
88:D214   8   8   LDX $02
88:D216   8   8   JSR ($D228,X)     ; Local action offset.
```

### 88:D424

Actor $66 action ten.

```asm
; Source    M   X   Instruction       Interpretation
88:D424   8   8   LDX $03
88:D426   8   8   JMP ($D429,X)     ; Substate words.
```

### 88:D500

Action ten, substate ten.

```asm
; Source    M   X   Instruction       Interpretation
88:D500   8   8   LDA $1F2C
88:D503   8   8   BMI $88:D521      ; Wait while global bit seven is set.
88:D505   8   8   LDA #$0C
88:D507   8   8   STA $03           ; Select twelve.
88:D509   8   8   LDY #$03
88:D50B   8   8   LDA #$F6
88:D50D   8   8   JSL $80887F       ; Issue control request.
88:D511   8   8   LDA #$78
88:D513   8   8   STA $34           ; Seed 120.
88:D515   8   8   LDA #$03
88:D517   8   8   JSL $8088A2       ; Issue separate cue.
88:D51B   8   8   LDA #$09
88:D51D   8   8   JSL $848F07       ; Resolve selector nine.
88:D521   8   8   RTS
```

### 88:D522

Transition to request sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D522   8   8   DEC $34
88:D524   8   8   BNE $88:D52C      ; Wait for decrement to zero.
88:D526   8   8   LDA #$0C
88:D528   8   8   STA $02           ; Install action twelve.
88:D52A   8   8   STZ $03           ; Reset substate.
88:D52C   8   8   JSL $848EEA       ; Tick script.
88:D530   8   8   RTS
```

### 88:D531

Action $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:D531   8   8   LDX $03
88:D533   8   8   JMP ($D536,X)     ; Substate dispatch.
```

### 88:D5C8

End of offset four.

```asm
; Source    M   X   Instruction       Interpretation
88:D5C8   8   8   LDA #$C0
88:D5CA   8   8   STA $34           ; Seed 192.
88:D5CC   8   8   RTS
```

### 88:D5E8

Countdown in substate six.

```asm
; Source    M   X   Instruction       Interpretation
88:D5E8   8   8   DEC $34
88:D5EA   8   8   LDA $34
88:D5EC   8   8   BNE $88:D618      ; Remain outside the request while nonzero.
88:D5EE   8   8   LDA #$0C
88:D5F0   8   8   STA $03           ; Advance to offset twelve.
88:D5F2   8   8   LDA #$1F
88:D5F4   8   8   STA $00CB
88:D5F7   8   8   STA $00CC
88:D5FA   8   8   STA $00CD         ; Initialize shared values.
88:D5FD   8   8   STZ $0AA1
88:D600   8   8   LDA #$23
88:D602   8   8   JSL $8087A2       ; Issue control request.
88:D606   8   8   LDY #$03
88:D608   8   8   LDA #$F5
88:D60A   8   8   JSL $80887F       ; Issue control request.
88:D60E   8   8   LDA #$0A
88:D610   8   8   STA $1F08         ; Select task ten.
88:D613   8   8   JSL $80B087       ; Schedule before testing $0040 in the new substate.
88:D617   8   8   RTS
```

### 88:D661

Second conditional route to actor $69.

```asm
; Source    M   X   Instruction       Interpretation
88:D661   8   8   LDA $0040
88:D664   8   8   BNE $88:D671      ; Wait for task marker zero.
88:D666   8   8   LDA #$08
88:D668   8   8   STA $03           ; Change substate before the attempt.
88:D66A   8   8   INC $1F42         ; Increment global progress.
88:D66D   8   8   JSL $88D808       ; Request actor $69 without retry here.
88:D671   8   8   RTS
```

### 88:D808

Shared actor creator.

```asm
; Source    M   X   Instruction       Interpretation
88:D808   8   8   JSL $828321       ; Search type 3 pool.
```

### 88:D80C

Write the shooter.

```asm
; Source    M   X   Instruction       Interpretation
88:D80C   8  16   BNE $88:D824      ; Skip writes on failure.
88:D80E   8  16   INC $0000,X       ; Activate.
88:D811   8  16   LDA #$69
88:D813   8  16   STA $000A,X       ; Install actor $69.
88:D816   8  16   REP #$20
88:D818  16  16   LDA #$0B30
88:D81B  16  16   STA $0005,X       ; X=2864.
88:D81E  16  16   LDA #$059B
88:D821  16  16   STA $0008,X       ; Y=1435.
88:D824  16  16   SEP #$30          ; Normalize both register widths.
88:D826   8   8   RTL
```

### 88:E422

Exclude a temporary ID assignment.

```asm
; Source    M   X   Instruction       Interpretation
88:E422   8   8   LDA #$69
88:E424   8   8   STA $0A           ; Borrow ID $69.
88:E426   8   8   JSL $82827D       ; Resolve its initialization data.
88:E42A   8   8   LDA #$41
88:E42C   8   8   STA $0A           ; Restore ID $41 before returning to dispatch.
```

### 82:8321

Actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68        ; Start $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Share the zero-word success path.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Fifteen 64-byte slots before $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Nonzero failure.
82:833A   8  16   RTL
```

### 82:827D

Body setup data.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Install state two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Twice ID minus two.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; For $69 read $A8 from $86:A6B4.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; Next byte $9B indexes two WRAM lookups.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Cache companion value.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Cache flags.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E           ; Clear motion words.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 87:F374

Exclude another $2E writer.

```asm
; Source    M   X   Instruction       Interpretation
87:F374   8   8   JSL $8282D3       ; This request uses the $1928 pool with a $20 stride.
```

### 87:F378

Unrelated ID.

```asm
; Source    M   X   Instruction       Interpretation
87:F378   8  16   BNE $87:F38A      ; Failure skips writes.
87:F37A   8  16   INC $0000,X
87:F37D   8  16   LDA #$2E
87:F37F   8  16   STA $000A,X       ; The same number belongs to another pool.
87:F382   8  16   LDA $0000
87:F385   8  16   STA $000B,X
87:F388   8  16   STX $0C
87:F38A   8  16   SEP #$10
87:F38C   8   8   RTS
```

### 82:82D3

Separate pool allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; First slot $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Zero word succeeds.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Exclusive end $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 84:8EEA

Script tick.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement live duration.
84:8EF0   8   8   BNE $84:8F4F      ; Nonzero leaves the record unchanged.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Select bank $AF for advancement.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Three bytes per record.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative takes the next record.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Otherwise add the relative word at that next address.
84:8F05  16   8   BRA $84:8F38      ; Install target.
```

### 84:8F07

Resolve script.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Triple the sheet byte.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Load base word.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Load bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double selector.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read relative word.
84:8F36  16  16   ADC $14           ; Add base.
```

### 84:8F38

Apply record immediately.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store address. Selector enters with X16, tick with X8. SEP normalizes before index use.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Live flags.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore DB.
84:8F50   8   8   PLP               ; Restore caller status.
```

### 84:8F51

Return to selector or tick caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Widths follow the caller, shown for byte entry.
```

## Sources

- `docs/parity/native-code/x1/x1-event-0c.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/bosses/X1.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`

## Open questions

- Stage 09 includes type 3 $66/06 at index 45 and $67/00 at 48, with no direct $69. The $66/06 placement initially selects action six, separate from the documented action $0C request path. These sites do not establish the first live spawn, the task history, or a one-to-one actor name. The XSharp Vile and RideArmorVile classes have empty constructors. Their names alone do not map the dynamic shooter.
- Starting from $0600, subtracting $30 each step gives zero at step 32 and a negative word at 33 including launch. This idealized boundary assumes no intervening collision or velocity change. Script nine has four three-tick records before its first negative flag. The first attempt returns without ticking. The second attempt follows twelve ticks and the next flag check. Interruptions and skipped updates remain unmeasured.
- With sheet $A8, $0A and $0B both start with duration eight and flags $80. Impact therefore attempts release on its first subsequent phase-six call, without waiting eight calls. Script $0F cycles between two records of two ticks. Child retirement in this listing depends on the camera gate, with no local timer or parent address.
- A child allocated later in the current scan may initialize immediately, an earlier slot must wait. A full queue still sets $81. After phase-six release, zeroed visibility prevents contact but the camera may mark and enqueue that inactive address again. Slot reuse, queue consumption and residual fractional coordinates require dynamic checks.
