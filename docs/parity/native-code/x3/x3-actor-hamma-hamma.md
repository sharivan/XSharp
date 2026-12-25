# X3 — Hamma Hamma defeat and entrance effects

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All 30 type 3 ID $2D placements across 15 streams match package event metadata. Twenty-eight use subtype zero. The two exceptions are stage six event 28 (subtype one) and event 80 (subtype two). Subtype two selects a distinct receiver and skips both local range tests. On its special defeat path it stays in primary two for a 64-count delay with four bursts of five effect attempts. The next zero-entry call requests a four-cell patch at the placed coordinates, replacing map $0268 (collision $3B) with alternating $0266 and $0267 (collision zero), then selects lethal removal without rearming the source marker. Subtype one writes camera targets and conditionally requests the player approach action $66, targeting X 1312. The two break-effect loops use matching coordinate lists in different encodings. When the first mace misses its hold check the counter remains at zero, requiring 256 eligible decrements before the next test. The managed branch retries after one. Static dispatch evidence only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hamma Hamma actor at D | +$01 | 1 | Primary offset. Active two remains selected during the subtype-two delay. Four enters cleanup. | `07:F1AF`, `07:F2C7`, `07:F4ED` |
| Hamma Hamma actor at D | +$02 | 1 | Active action byte offset. It doubles as a lethal versus nonlethal discriminator at primary four. | `07:F26D`, `07:F2B1`, `07:F2BE`, `07:F2CB`, `07:F2DC` |
| Hamma Hamma actor at D | +$0B | 1 | Raw subtype. Initialization masks to one bit, but retirement and defeat compare the full value. | `07:F1D7`, `07:F1D9`, `07:F1FC`, `07:F257`, `07:F2B4`, `07:F31F` |
| Hamma Hamma actor at D | +$35 | 1 | Shared countdown. The entrance uses 144. A special defeat resets to 64 and samples the low nibble before decrement. | `07:F215`, `07:F444`, `07:F2C3`, `07:F4C4`, `07:F4C8`, `07:F4E5` |
| Player record D = $09D8 | +$02 | 1 | Active action. $66 indexes the entrance approach, with substate at +$03. | `04:823F`, `04:B900`, `04:A1BA` |
| Player record D = $09D8 | +$03 | 1 | Even offset into the five-word player approach table. Contact loss during approach resets it to zero. | `04:B902`, `04:A1D8`, `04:A1E6`, `04:A1EB`, `04:A227`, `04:A239` |
| Player record D = $09D8 | +$05 | 2 | Integer X. The actor tests the player position from low RAM before consuming an entrance tick. | `07:F43A`, `04:A1F9`, `04:A213` |
| Player record D = $09D8 | +$1A | 2 | Signed 8.8 horizontal speed. The approach selects plus or minus 376 subpixels per integration. | `04:A1F6`, `04:A1FF`, `04:A202` |
| Player record D = $09D8 | +$5E | 1 | Contact bit two gates both approach setup and continued movement. | `04:A1D2`, `04:A153`, `04:A235` |
| Player record D = $09D8 | +$69 | 1 | Bit six mirrors approach direction. Reaching the target window sets $40. | `04:A20E`, `04:A230` |
| Player record D = $09D8 | +$A3 | 1 | Pending action at $0A7B. $E6 requests the approach and $80 requests action zero on release. | `04:D261`, `04:D175`, `04:8213`, `04:8229`, `04:823A` |
| Player record D = $09D8 | +$A5 | 1 | Bit four blocks initial setup. Clearing bit seven suppresses saved-substate restoration on consumption. | `04:D256`, `04:D266`, `04:D17A`, `04:8230` |
| Player record D = $09D8 | +$B0 | 2 | Horizontal target $0520 written low byte first to $0A88. The arrival window is X 1311 through 1313. The actor countdown instead accepts all reviewed X values at least 1311. | `04:D27B`, `04:D281`, `04:A1FB`, `04:A216`, `04:A21E`, `07:F43D` |
| Low WRAM | $0CD3 | 1 | Bit six redirects setup or release to the other player slot. Each helper tests it independently. | `04:D25A`, `04:D16C` |
| Low WRAM | $0CCA | 1 | Alternate player action. Setup writes $26 and release writes two. Each clears the following substate byte. | `04:D28E`, `04:D291`, `04:D18A`, `04:D18D` |
| Low WRAM | $0D04 | 2 | Alternate slot target copied from the same input word as the ordinary target. | `04:D297`, `04:D29D` |
| Low WRAM | $1F1D | 1 | Contact gate. Ordinary setup increments it. Both release branches clear it. | `04:D26F`, `04:D183`, `04:D199` |
| Low WRAM | $1F4F | 1 | Both setup branches increment this byte after the skip gate. Both release branches decrement it with no local matching check. | `04:D284`, `04:D2A0`, `04:D180`, `04:D193` |
| Low WRAM | $1E6E | 2 | Requested horizontal minimum, $0500 initially and on descent. | `07:F697`, `07:F6BF` |
| Low WRAM | $1E70 | 2 | Requested horizontal maximum, set equal to the minimum. | `07:F69A`, `07:F6C2` |
| Low WRAM | $1E78 | 2 | Requested vertical minimum of $0300, kept on release. | `07:F6A0`, `07:F6AE` |
| Low WRAM | $1E7E | 2 | Requested vertical maximum changes from $0300 to $0660. Target writes precede any separate camera adjustment. | `07:F6A3`, `07:F6B4` |
| Low WRAM | $1E88 | 1 | Shake mask. Landing sets bit one before the $3C comparison. | `07:F490`, `04:D5B6`, `07:F49E` |
| Low WRAM | $1E8A | 1 | Argument $10 for the landing request. Its companion bytes at $1E93, $1E8F, $1E91 and $1E95 become 3, 1, 1 and 0. | `04:D5A5`, `04:D5A8`, `04:D5AB`, `04:D5AE`, `04:D5B1` |
| Hamma Hamma actor at D | +$05 | 2 | Integer X. The entrance writes 1440. Both map requests subtract offsets from this coordinate. | `07:F46C`, `07:F5F3`, `07:F611` |
| Hamma Hamma actor at D | +$08 | 2 | Integer Y. The entrance writes 800. Each map request uses Y plus 24. | `07:F471`, `07:F5FC`, `07:F61A` |
| Hamma Hamma actor at D | +$0A | 1 | Actor ID $2D selects program-bank index $5A and a separate five-byte default row at ($2D minus one) times five. | `80:DD20`, `80:DD22`, `02:E160`, `02:E165`, `02:E16C` |
| Hamma Hamma actor at D | +$0C | 2 | Optional source-marker address in bank $7E. Direct cleanup preserves the marker, while the linked release clears it if present. | `07:F32B`, `07:F330`, `02:D91B`, `02:D924` |
| Hamma Hamma actor at D | +$0E | 1 | Visibility flags. The actor and projectile passes both clear bit seven before dispatch. | `80:DD1E`, `80:DCB7`, `07:F253` |
| Hamma Hamma actor at D | +$0F | 1 | Animation flags. Bit seven enables action advancement in wake and throw phases. | `07:F335`, `07:F337`, `07:F3A0`, `07:F3A2` |
| Hamma Hamma actor at D | +$10 | 1 | Attribute mask cached on setup and again on entrance release. The active path sets these bits at the start of the pass. | `07:F1D5`, `07:F24F`, `07:F251`, `07:F44E` |
| Hamma Hamma actor at D | +$11 | 1 | Attributes. Bit six selects facing and the second pair of arm offsets. A positive first scan clears bits one through three. | `02:E14E`, `02:E154`, `07:F27C`, `07:F51C` |
| Hamma Hamma actor at D | +$12 | 1 | Priority. Entrance uses $0C and returns to eight on release. | `07:F1C7`, `07:F209`, `07:F463` |
| Hamma Hamma actor at D | +$1C | 2 | Signed 8.8 vertical speed. $FA80 points downward by 5.5 pixels per complete integration here. | `02:E175`, `07:F476`, `07:F47E` |
| Hamma Hamma actor at D | +$20 | 2 | Descriptor pointer. The default $C3B9 is temporarily replaced by $C3C3 for the second weapon pass. | `07:F1F2`, `07:F21C`, `07:F289`, `07:F29D` |
| Hamma Hamma actor at D | +$26 | 1 | Contact damage byte, three in the default row. | `02:E17F`, `02:E182` |
| Hamma Hamma actor at D | +$27 | 1 | Health. The default row supplies 31. A zero or negative value after the special service branches into defeat selection. | `02:E187`, `07:F248`, `07:F24A`, `07:F24C` |
| Hamma Hamma actor at D | +$28 | 1 | Response row. The common value is two, subtype two uses $0F, and descent or the secondary region uses $0D. | `02:E18C`, `07:F204`, `07:F45F`, `07:F4A8`, `07:F292`, `07:F2A2` |
| Hamma Hamma actor at D | +$30 | 1 | Weapon gate. Set to one during the entrance delay and cleared on release. | `07:F1E9`, `07:F211`, `07:F465` |
| Hamma Hamma actor at D | +$36 | 1 | Wake and throw phase index, reset on attack entry. | `07:F339`, `07:F375`, `07:F393`, `07:F3A4`, `07:F42F` |
| Hamma Hamma actor at D | +$37 | 1 | Arm number. Zero for the first launch and one for the second. | `07:F3C7`, `07:F5B2`, `07:F50F`, `07:F511` |
| Hamma Hamma actor at D | +$3C | 2 | First projectile record address. Phase one reads action six directly and a later phase checks active and primary before requesting the other recall. | `07:F544`, `07:F5A1`, `07:F3F0`, `07:F5E4` |
| Hamma Hamma actor at D | +$3E | 2 | Second projectile record address. It also receives the second recall signal through offset $36. | `07:F54B`, `07:F5DB`, `07:F3FE`, `07:F402`, `07:F417` |
| Hostile projectile at $1318 plus 64 times slot | +$01 | 1 | Primary state. Four already satisfies the owner's return check. | `07:F3FA`, `07:F421`, `08:C810` |
| Hostile projectile at $1318 plus 64 times slot | +$02 | 1 | Action six is required at the timer checks. Action eight is detached and bypasses further owner validation. | `07:F5A3`, `07:F5DD`, `08:C7D1`, `08:C7F0` |
| Hostile projectile at $1318 plus 64 times slot | +$36 | 1 | Recall request. The first write targets the first link and the second targets the second link. | `07:F5E8`, `07:F402` |
| Hostile projectile at $1318 plus 64 times slot | +$3E | 2 | Owner address copied from D on launch. The subsequent test examines active, primary and action. HP alone is insufficient to cause detachment. | `07:F53A`, `08:C7D7`, `08:C7D9`, `08:C7DE`, `08:C7E5` |
| Bank $3C stage six | $E594 | 7 | Zero-based index 28, type 3, ID $2D, subtype one, position (1440, 928). The entity list also preserves subid one. | `00:DD8B`, `00:DD8E`, `07:F1D9`, `07:F25B` |
| Bank $3C stage six | $E71A | 7 | Zero-based index 80, type 3, ID $2D, subtype two, position (4480, 2208). The entity list also preserves subid two. | `00:DD8B`, `00:DD8E`, `07:F1FE`, `07:F25F`, `07:F2B6` |
| Bank $06 tables | $E36A | 5 | Actor defaults at $E28E plus $DC. Assembly $66, resource selector $5D, contact damage three, 31 health and response row two. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Bank $06 tables | $C3CD | 16 | Four signed word pairs. For facing bit clear the two X offsets are 1 and -19. For bit set they are -1 and 19. Every Y offset is -26. | `07:F515`, `07:F522`, `07:F52A`, `07:F533` |
| Bank $05 patch data | $E745 | 2 | Stage-six directory displacement $004E relative to $E739. The command pointers start at $E787. Displacements are distinct from absolute bank-relative pointers. | `02:C42F`, `02:C433` |
| Bank $05 patch data | $EC1A | 9 | Selector six. Layer byte one, then an $88 control, zero X and Y offsets, a data displacement of $80 and a zero stop byte. The control requests four horizontal writes. | `02:C447`, `02:C473`, `02:C47A`, `02:C493`, `02:C49C`, `02:C4A5` |
| Bank $05 patch data | $EC9A | 8 | Four replacement words $0266, $0267, $0266, $0267. At the placed position the anchor is (4456, 2232). Alignment yields columns 4448 to 4496 on row 2224. | `07:F617`, `07:F620`, `04:BF3B`, `04:BF49`, `02:C4C2`, `02:C4C4` |
| Bank $06 tables | $C3DD | 32 | Sixteen packed signed X,Y byte pairs, with a separate zero-word sentinel at $C3FD. Both entrance loops use the same ordered positions. | `07:F631`, `07:F634`, `02:DEE7`, `02:DEFD` |
| Bank $06 tables | $C3FF | 16 | One byte per second-loop effect. Adding three produces subtypes four through seven. | `07:F66E`, `07:F672` |
| Bank $06 tables | $C40F | 64 | Sixteen signed word pairs. Sign-extending each packed pair from $C3DD agrees exactly with the corresponding pair here. X ranges from -112 to 16, Y from 24 to 40. | `07:F679`, `07:F680`, `07:F689` |
| Bank $06 tables | $C44F | 10 | Five signed word X displacements for the delayed defeat bursts. Each group attempts offsets -32, -16, 0, 16, 32 in that order. | `07:F4CE`, `07:F4E2`, `07:F701`, `07:F709` |
| Bank $06 tables | $DAE6 | 16 | Eight signed horizontal launch speeds selected by mask $000E, from -640 to 512 subpixels. | `01:F7C9`, `01:F7CD`, `01:F7D0` |
| Bank $06 tables | $DAF6 | 16 | Eight signed vertical launch speeds selected by a separate generator advance, from 512 to 1408 subpixels upward. | `01:F7D2`, `01:F7D6`, `01:F7DA`, `01:F7DD` |
| Bank $06 tables | $A753 | 4 | Four effect-$2B subtype bytes $0F through $12 for actor $2D. Indexed by ID times four plus ordinal. | `02:D984`, `02:D986`, `02:D99A`, `02:D9F1` |
| Small effect at $1818 plus 32 times slot | +$00 | 2 | A zero leading word is available. Both entrance loops and the delayed defeat bursts compete for the same forty records. | `02:D85E`, `02:D865`, `02:D869`, `04:D6B3`, `07:F651`, `07:F6CA` |
| Small effect at $1818 plus 32 times slot | +$01 | 1 | The burst sets this byte to one, whereas a new fragment starts at zero and increments through two and four. | `07:F6E7`, `02:F263`, `01:F7B9`, `01:F802` |
| Small effect at $1818 plus 32 times slot | +$05 | 2 | Integer X. The burst and break loops use separate signed tables. | `07:F70C`, `07:F683`, `04:D6D5` |
| Small effect at $1818 plus 32 times slot | +$08 | 2 | Integer Y. A successful burst request adds 32 through 39 to actor Y. | `07:F6F3`, `07:F6F7`, `07:F6FD`, `07:F68C` |
| Small effect at $1818 plus 32 times slot | +$0A | 1 | Effect ID two for impact, $10 for burst, $14 for fragment and $2B for death part. | `04:D6BE`, `07:F6D5`, `07:F65C`, `02:D9EB` |
| Small effect at $1818 plus 32 times slot | +$0B | 1 | Subtype also selects the fragment script. | `07:F674`, `01:F7E5`, `01:F7E7` |
| Small effect at $1818 plus 32 times slot | +$19 | 1 | Fragment count 48. The decrement that reaches zero schedules cleanup without integrating. | `01:F7C1`, `01:F7EC`, `01:F7EE`, `01:F802` |
| Small effect at $1818 plus 32 times slot | +$1A | 2 | Fragment horizontal speed in signed 8.8 units. | `01:F7D0`, `02:D7EF`, `02:D793` |
| Small effect at $1818 plus 32 times slot | +$1C | 2 | Vertical speed, reduced by acceleration before position integration. | `01:F7DD`, `02:D7D9`, `02:D7A9` |
| Small effect at $1818 plus 32 times slot | +$1E | 1 | Vertical acceleration $30 for break fragments. The shared helper treats this byte as signed. | `01:F7E3`, `02:D7C6`, `02:D7CB` |
| Bank $06 response data | $C3B9 | 4 | Main body. Signed offsets 0,0 and half-extents 17,16. The descriptor is restored before player contact. | `07:F1F2`, `07:F29D`, `07:F2A4`, `04:CC95`, `04:CC9C`, `04:CCA7` |
| Bank $06 response data | $C3C3 | 4 | Extra weapon region. Signed offsets -8,-24 and half-extents 14,7. Facing bit six mirrors X. Vertical flip bit seven mirrors Y. | `07:F289`, `07:F294`, `04:CCCE`, `04:CCDE`, `04:CD24`, `04:CD34` |
| Bank $06 response data | $E4A9 | 2 | Row two displacement $00B8 from $E4A5 gives $E55D. Weapon column two subtracts 30 from the ordinary body. | `02:E18C`, `07:F4A8`, `04:CEF3`, `04:CF0E`, `04:CF3D` |
| Bank $06 response data | $E4BF | 2 | Row $0D displacement $01C2 gives $E667. Column two supplies $80 for reflection. Column eight is zero and still enters the direct response code. | `07:F292`, `07:F45F`, `04:CEF3`, `04:CF0E`, `04:CF11` |
| Bank $06 response data | $E4C3 | 2 | Row $0F displacement $006C gives $E511. Column two subtracts ten from the subtype-two body. Column four subtracts 48, enough to deplete the initial 31. | `07:F204`, `04:CEF3`, `04:CF0E`, `04:CF3D`, `04:CF40` |
| Bank $06 reward data | $B483 | 8 | Argument two. Weights 190, 42 and 24 for results zero, one and two. Remaining weights are zero. | `07:F319`, `07:F31B`, `04:D5E7`, `04:D5F0` |
| Bank $06 reward data | $B4AB | 8 | Argument seven. Results one and two each cover 128 input bytes. | `07:F315`, `07:F31B`, `04:D5F0` |
| Bank $06 reward data | $B4B3 | 8 | Argument eight. Results three and four each cover 128 input bytes. | `07:F311`, `07:F31B`, `04:D5F0` |
| Low WRAM | $1F2F | 1 | Weapon column saved on the response path. The actor rereads the shared byte at removal. There is no private copy here guaranteeing that it still identifies the lethal weapon after the delay. | `04:CF03`, `07:F306`, `07:F309` |
| Low WRAM | $09D6 | 2 | Generator state. Successful burst allocations advance it before computing Y. Fragment initialization and the reward selection also consume it. | `04:BE38`, `04:BE3D`, `04:BE43`, `04:BE4A`, `07:F6EC`, `01:F7C5`, `01:F7D2`, `04:D5EA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA89` | `E8 FB` | `80` | `80:FBE8` | `80:DD24` | Actor $2D uses table base $FA2F plus $5A. |
| `07:F1B5` | `C1 F1` | `07` | `07:F1C1` | `07:F1B1` | Primary zero initializes. |
| `07:F1B7` | `4F F2` | `07` | `07:F24F` | `07:F1B1` | Primary two runs the active logic. |
| `07:F1B9` | `DC F2` | `07` | `07:F2DC` | `07:F1B1` | Primary four distinguishes lethal and nonlethal removal. |
| `07:F1BB` | `2B F2` | `07` | `07:F22B` | `07:F1B1` | Primary six checks the status bytes. |
| `07:F1BD` | `38 F2` | `07` | `07:F238` | `07:F1B1` | Primary eight resumes the active logic. |
| `07:F1BF` | `3E F2` | `07` | `07:F23E` | `07:F1B1` | Primary ten checks for defeat after a service. |
| `07:F1E1` | `E5 F1` | `07` | `07:F1E5` | `07:F1DD` | Even subtype setup. |
| `07:F1E3` | `07 F2` | `07` | `07:F207` | `07:F1DD` | Odd subtype setup. |
| `07:F2CE` | `35 F3` | `07` | `07:F335` | `07:F26F` | Action zero waits for activation. |
| `07:F2D0` | `78 F3` | `07` | `07:F378` | `07:F26F` | Action two handles a readiness delay. |
| `07:F2D2` | `A0 F3` | `07` | `07:F3A0` | `07:F26F` | Action four handles the throw sequence. |
| `07:F2D4` | `34 F4` | `07` | `07:F434` | `07:F26F` | Action six gates the entrance timer. |
| `07:F2D6` | `7B F4` | `07` | `07:F47B` | `07:F26F` | Action eight handles the descent. |
| `07:F2D8` | `B6 F4` | `07` | `07:F4B6` | `07:F26F` | Action $0A performs the delayed floor break. |
| `07:F2DA` | `C4 F4` | `07` | `07:F4C4` | `07:F26F` | Action $0C advances the alternate defeat countdown. |
| `05:E787` | `90 EB` | `05` | `05:EB90` | `02:C433` | Stage six selector zero. Command for the two-row break. |
| `05:E793` | `1A EC` | `05` | `05:EC1A` | `02:C433` | Stage six selector six. Command for the subtype-two defeat strip. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Send this actor to the dispatcher. |
| `80:FBE9` | `AD F1 07` | encoded | `07:F1AD` | `80:FBE8` | Invoke the Hamma Hamma candidate with D on its record. |
| `07:F1C2` | `5C E1 02` | encoded | `02:E15C` | `07:F1C1` | Invoke common actor initialization. |
| `07:F1D0` | `3F E1 02` | encoded | `02:E13F` | `07:F1CF` | Compare player X with actor X for the initial facing. |
| `07:F1F9` | `67 B9 04` | encoded | `04:B967` | `07:F1F8` | Initialize script zero. |
| `07:F222` | `4B D2 04` | encoded | `04:D24B` | `07:F221` | Request player setup before writing the camera targets. |
| `07:F228` | `92 F6` | `07` | `07:F692` | `07:F227` | Write both axes of requested bounds. |
| `07:F234` | `3F DB 02` | encoded | `02:DB3F` | `07:F233` | Call the common status dispatcher. |
| `07:F23F` | `F6 DD 02` | encoded | `02:DDF6` | `07:F23E` | Run the external status update. |
| `07:F254` | `36 D6 02` | encoded | `02:D636` | `07:F253` | Update ordinary visibility. |
| `07:F262` | `53 F5` | `07` | `07:F553` | `07:F261` | Otherwise compare both axes to the player. |
| `07:F269` | `81 F5` | `07` | `07:F581` | `07:F268` | Compare the integer camera top to actor Y. |
| `07:F273` | `74 CB 04` | encoded | `04:CB74` | `07:F272` | Process the ordinary weapon response first. |
| `07:F295` | `74 CB 04` | encoded | `04:CB74` | `07:F294` | Rescan the weapon pool with the secondary descriptor and receiver. |
| `07:F2A5` | `31 CB 04` | encoded | `04:CB31` | `07:F2A4` | Process player contact after restoring the body region. |
| `07:F2A9` | `4A B9 04` | encoded | `04:B94A` | `07:F2A8` | Advance the script after contact. |
| `07:F4CF` | `C8 F6` | `07` | `07:F6C8` | `07:F4CE` | Try index zero. |
| `07:F4D4` | `C8 F6` | `07` | `07:F6C8` | `07:F4D3` | Try index one regardless of the previous result. |
| `07:F4D9` | `C8 F6` | `07` | `07:F6C8` | `07:F4D8` | Try index two. |
| `07:F4DE` | `C8 F6` | `07` | `07:F6C8` | `07:F4DD` | Try index three. |
| `07:F4E3` | `C8 F6` | `07` | `07:F6C8` | `07:F4E2` | Try index four. |
| `07:F4E9` | `0F F6` | `07` | `07:F60F` | `07:F4E8` | Submit patch six before changing primary state. |
| `07:F6CB` | `59 D8 02` | encoded | `02:D859` | `07:F6CA` | Search the small-effect pool. |
| `07:F6ED` | `35 BE 04` | encoded | `04:BE35` | `07:F6EC` | Update the shared generator only after allocation. |
| `07:F717` | `67 B9 04` | encoded | `04:B967` | `07:F716` | Request script five on the effect itself. |
| `07:F629` | `11 C4 02` | encoded | `02:C411` | `07:F628` | Submit the stage-specific command. |
| `07:F2ED` | `6D D9 02` | encoded | `02:D96D` | `07:F2EC` | Request part zero. |
| `07:F2F3` | `6D D9 02` | encoded | `02:D96D` | `07:F2F2` | Request part one. |
| `07:F2F9` | `6D D9 02` | encoded | `02:D96D` | `07:F2F8` | Request part two. |
| `07:F2FF` | `6D D9 02` | encoded | `02:D96D` | `07:F2FE` | Request part three. |
| `07:F303` | `E0 D6 04` | encoded | `04:D6E0` | `07:F302` | Submit the centered effect. |
| `07:F31C` | `E5 D5 04` | encoded | `04:D5E5` | `07:F31B` | Select a weighted outcome on the lethal path. |
| `07:F32C` | `17 D9 02` | encoded | `02:D917` | `07:F32B` | Clear an optional marker before releasing the local slot. |
| `07:F331` | `28 D9 02` | encoded | `02:D928` | `07:F330` | Enter directly after the optional marker code. |
| `07:F449` | `5C E1 02` | encoded | `02:E15C` | `07:F448` | Initialize shared actor fields again. |
| `07:F457` | `67 B9 04` | encoded | `04:B967` | `07:F456` | Select the initial animation script. |
| `07:F45B` | `A9 F6` | `07` | `07:F6A9` | `07:F45A` | Expand the requested vertical interval. |
| `07:F47C` | `BA F6` | `07` | `07:F6BA` | `07:F47B` | Reassert the two horizontal camera requests. |
| `07:F47F` | `8E D7 02` | encoded | `02:D78E` | `07:F47E` | Integrate the movement. |
| `07:F483` | `F7 C0 04` | encoded | `04:C0F7` | `07:F482` | Run the terrain service. |
| `07:F491` | `99 D5 04` | encoded | `04:D599` | `07:F490` | Submit a shake request with argument $10. |
| `07:F49B` | `4F BE 04` | encoded | `04:BE4F` | `07:F49A` | Read the cell type. |
| `07:F4A3` | `69 D1 04` | encoded | `04:D169` | `07:F4A2` | Otherwise submit the player release. |
| `07:F4B7` | `2D F6` | `07` | `07:F62D` | `07:F4B6` | Emit effects for the signed byte-pair table. |
| `07:F4BA` | `F1 F5` | `07` | `07:F5F1` | `07:F4B9` | Submit patch zero at X minus 120 and Y plus 24. |
| `07:F4BD` | `41 F6` | `07` | `07:F641` | `07:F4BC` | Make the second loop of sixteen effect requests. |
| `07:F60B` | `11 C4 02` | encoded | `02:C411` | `07:F60A` | Invoke the same patch interpreter as the delayed defeat. |
| `02:C44C` | `EB C4` | `02` | `02:C4EB` | `02:C44B` | Otherwise restore the caller immediately. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Compute the foreground map address. |
| `02:C4BA` | `1F BF 04` | encoded | `04:BF1F` | `02:C4B9` | Use the alternate service. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Account for the update. |
| `02:C4E6` | `5A C5` | `02` | `02:C55A` | `02:C4E5` | Otherwise service the queued updates. |
| `02:C4E9` | `67 C4` | `02` | `02:C467` | `02:C4E8` | Read the next command header. |
| `07:F638` | `D5 DE 02` | encoded | `02:DED5` | `07:F637` | Request one effect at this relative position. |
| `02:DF09` | `AE D6 04` | encoded | `04:D6AE` | `02:DF08` | Request an effect record. |
| `02:DF11` | `00 80 01` | encoded | `01:8000` | `02:DF10` | Invoke the notification service even when no record was free. |
| `04:D6E4` | `00 80 01` | encoded | `01:8000` | `04:D6E3` | Call the notification service. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Search the forty-slot pool. |
| `07:F645` | `4F F6` | `07` | `07:F64F` | `07:F644` | Attempt a request. |
| `07:F652` | `59 D8 02` | encoded | `02:D859` | `07:F651` | Find a free effect record. |
| `04:82B1` | `BA A1` | `04` | `04:A1BA` | `04:8241` | Pending $E6 becomes action $66 after masking. Add $66 to $824B in the program bank. |
| `04:A1BF` | `C9 A1` | `04` | `04:A1C9` | `04:A1BC` | Substate zero selects preparation. |
| `04:A1C1` | `51 A1` | `04` | `04:A151` | `04:A1BC` | Substate two checks contact again. |
| `04:A1C3` | `E9 A1` | `04` | `04:A1E9` | `04:A1BC` | Substate four chooses the speed. |
| `04:A1C5` | `11 A2` | `04` | `04:A211` | `04:A1BC` | Substate six compares X to the target. |
| `04:A1C7` | `43 A2` | `04` | `04:A243` | `04:A1BC` | Substate eight continues after arrival. |
| `3C:CE57` | `BF E4` | `3C` | `3C:E4BF` | `00:DD8B` | Stage six source stream, containing both exceptional placements. |
| `3C:CE67` | `D2 FB` | `3C` | `3C:FBD2` | `00:DD8B` | Alternate stream for package eleven. Thirteen ordinary subtype-zero placements use this stream. |
| `80:F902` | `A2 F9` | `80` | `80:F9A2` | `80:DCBD` | Hostile projectile $15 has a separate word from actor $2D. |
| `08:C76B` | `CF C7` | `08` | `08:C7CF` | `08:C765` | Active projectile primary two examines the actor through its owner link. |
| `04:8218` | `D4 A6` | `04` | `04:A6D4` | `04:8217` | Check the active action against the pending request. |
| `04:822C` | `00 B9` | `04` | `04:B900` | `04:822B` | Set the active action and clear the substate. |
| `04:823D` | `E0 A9` | `04` | `04:A9E0` | `04:823C` | Run the player's pre-dispatch helper. |
| `04:8249` | `00 A6` | `04` | `04:A600` | `04:8248` | Continue to the shared player tail. |
| `04:A1CE` | `3C A6` | `04` | `04:A63C` | `04:A1CD` | Invoke common player setup. |
| `04:A1DD` | `F4 B8` | `04` | `04:B8F4` | `04:A1DC` | Request script $57. |
| `04:A1E2` | `72 AF` | `04` | `04:AF72` | `04:A1E1` | Tail-call the common speed loader. |
| `04:A15D` | `6C B8` | `04` | `04:B86C` | `04:A15C` | Tail-call the movement helper. |
| `04:A1F2` | `F4 B8` | `04` | `04:B8F4` | `04:A1F1` | Request script $5C. |
| `04:A22C` | `F4 B8` | `04` | `04:B8F4` | `04:A22B` | Request script $50. |
| `04:A23E` | `62 B8` | `04` | `04:B862` | `04:A23D` | Apply the approach motion. |
| `04:A241` | `FB B8` | `04` | `04:B8FB` | `04:A240` | Advance the shared player script. |
| `04:A244` | `0F B9` | `04` | `04:B90F` | `04:A243` | Enter the common service for this pose. |
| `07:F344` | `67 B9 04` | encoded | `04:B967` | `07:F343` | Select the idle script. |
| `07:F36C` | `2B 80 01` | encoded | `01:802B` | `07:F36B` | Send the wake notification. |
| `07:F372` | `67 B9 04` | encoded | `04:B967` | `07:F371` | Select the next script. |
| `07:F398` | `67 B9 04` | encoded | `04:B967` | `07:F397` | Select the windup. |
| `07:F3BB` | `67 B9 04` | encoded | `04:B967` | `07:F3BA` | Otherwise restore the idle script. |
| `07:F3CA` | `F2 F4` | `07` | `07:F4F2` | `07:F3C9` | Allocate and link a projectile. |
| `07:F3D1` | `2B 80 01` | encoded | `01:802B` | `07:F3D0` | Request the launch notification on success. |
| `07:F3DB` | `67 B9 04` | encoded | `04:B967` | `07:F3DA` | Select the next script. |
| `07:F3E1` | `95 F5` | `07` | `07:F595` | `07:F3E0` | Check the timer and first projectile action. |
| `07:F3E8` | `CF F5` | `07` | `07:F5CF` | `07:F3E7` | Read the second projectile action when the timer expires. |
| `07:F40A` | `67 B9 04` | encoded | `04:B967` | `07:F409` | Change the script. |
| `07:F412` | `67 B9 04` | encoded | `04:B967` | `07:F411` | Select the second return script. |
| `07:F42A` | `67 B9 04` | encoded | `04:B967` | `07:F429` | Select recovery. |
| `07:F598` | `67 B9 04` | encoded | `04:B967` | `07:F597` | Refresh the waiting script. |
| `07:F5B5` | `F2 F4` | `07` | `07:F4F2` | `07:F5B4` | Try the same allocation service. |
| `07:F5BC` | `2B 80 01` | encoded | `01:802B` | `07:F5BB` | Successful launch requests the notification. |
| `07:F5C2` | `67 B9 04` | encoded | `04:B967` | `07:F5C1` | Select the post-launch script. |
| `07:F5D2` | `67 B9 04` | encoded | `04:B967` | `07:F5D1` | Select the wait script. |
| `07:F4F5` | `DE D8 02` | encoded | `02:D8DE` | `07:F4F4` | Search for a hostile projectile record. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Call the projectile dispatcher. |
| `80:F9A3` | `61 C7 08` | encoded | `08:C761` | `80:F9A2` | Invoke the hostile projectile handler. |
| `08:C7F5` | `36 D6 02` | encoded | `02:D636` | `08:C7F4` | Update visibility. |
| `08:C804` | `74 CB 04` | encoded | `04:CB74` | `08:C803` | Process weapon contact otherwise. |
| `08:C808` | `31 CB 04` | encoded | `04:CB31` | `08:C807` | Then process player contact. |
| `04:B863` | `F3 D7 02` | encoded | `02:D7F3` | `04:B862` | Call the signed 8.8 integration helper. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Use both speed components in this path. |
| `04:B8FC` | `4A B9 04` | encoded | `04:B94A` | `04:B8FB` | Call script advancement. |
| `04:B930` | `F4 B8` | `04` | `04:B8F4` | `04:B92F` | Select script $50 otherwise. |
| `04:B944` | `F4 B8` | `04` | `04:B8F4` | `04:B943` | Select the alternate script. |
| `04:B947` | `FB B8` | `04` | `04:B8FB` | `04:B946` | Both paths continue script advancement. |
| `00:F52B` | `B9 F5` | `00` | `00:F5B9` | `00:DB1B` | Effect two, used by the packed offset loop and the centered defeat effect. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Effect $10, used for the subtype-two bursts. |
| `00:F54F` | `13 F6` | `00` | `00:F613` | `00:DB1B` | Effect $14, used by the four-byte offset loop. |
| `00:F57D` | `7C F6` | `00` | `00:F67C` | `00:DB1B` | Effect $2B, used for the four death parts. |
| `02:F2AC` | `CE F2` | `02` | `02:F2CE` | `02:F2A9` | Effect $10 action zero when the acquired record has a cleared action byte. |
| `01:F7B1` | `B7 F7` | `01` | `01:F7B7` | `01:F7AD` | Fragment primary zero initializes. |
| `01:F7B3` | `EC F7` | `01` | `01:F7EC` | `01:F7AD` | Fragment primary two updates. |
| `01:F7B5` | `05 F8` | `01` | `01:F805` | `01:F7AD` | Fragment primary four releases. |
| `08:C76D` | `1F C8` | `08` | `08:C81F` | `08:C765` | Primary four releases a mace that has already signaled retirement. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | Calculate a word displacement for the current coordinate pair. |
| `00:F5BA` | `1C F3 01` | encoded | `01:F31C` | `00:F5B9` | Enter the effect-two handler. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Enter effect $10. The burst writer already set its second header byte. |
| `00:F614` | `AB F7 01` | encoded | `01:F7AB` | `00:F613` | Enter the effect $14 handler. |
| `00:F67D` | `2B FD 02` | encoded | `02:FD2B` | `00:F67C` | Enter the effect $2B handler. |
| `02:F2D3` | `28 D9 02` | encoded | `02:D928` | `02:F2D2` | Otherwise clear the record. |
| `02:F2D7` | `4A B9 04` | encoded | `04:B94A` | `02:F2D6` | Update the script. |
| `02:F2DB` | `36 D6 02` | encoded | `02:D636` | `02:F2DA` | Continue to visibility evaluation. |
| `01:F7C6` | `35 BE 04` | encoded | `04:BE35` | `01:F7C5` | Advance the shared generator. |
| `01:F7D3` | `35 BE 04` | encoded | `04:BE35` | `01:F7D2` | Advance the generator again for the vertical component. |
| `01:F7E8` | `67 B9 04` | encoded | `04:B967` | `01:F7E7` | Select that script. |
| `01:F7F8` | `36 D6 02` | encoded | `02:D636` | `01:F7F7` | Evaluate visibility on even values. |
| `01:F7FC` | `C2 D7 02` | encoded | `02:D7C2` | `01:F7FB` | Apply acceleration and motion on either parity. |
| `01:F806` | `28 D9 02` | encoded | `02:D928` | `01:F805` | Enter the direct release tail on the next admitted call. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Advance the generator. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Find the first free effect slot. |
| `80:D9B7` | `7B DC` | `80` | `80:DC7B` | `80:D9B6` | Otherwise use the restricted path. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Call the $1318 pool first. |
| `80:D9C4` | `C2 DA` | `80` | `80:DAC2` | `80:D9C3` | Call the other stage-object loop. |
| `80:D9C9` | `A0 DA` | `80` | `80:DAA0` | `80:D9C8` | Process stage objects. |
| `80:D9D1` | `E2 DC` | `80` | `80:DCE2` | `80:D9D0` | Otherwise use the restricted actor pass. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | On this path a mace sees owner changes from the previous body pass. |
| `08:C820` | `33 D9 02` | encoded | `02:D933` | `08:C81F` | Use the projectile cleanup service. |
| `04:CFE4` | `EC CF` | `04` | `04:CFEC` | `04:CF19` | The $80 entry in row $0D maps to offset zero after masking and calls the reflection routine. |
| `04:D5FD` | `25 D6` | `04` | `04:D625` | `04:D5FA` | Result zero. No drop. |
| `04:D5FF` | `1A D6` | `04` | `04:D61A` | `04:D5FA` | Result one. Item two with subtype two. |
| `04:D601` | `16 D6` | `04` | `04:D616` | `04:D5FA` | Result two. Item two with subtype zero. |
| `04:D603` | `11 D6` | `04` | `04:D611` | `04:D5FA` | Result three. Item one with subtype one. |
| `04:D605` | `0D D6` | `04` | `04:D60D` | `04:D5FA` | Result four. Item one with subtype zero. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Compare the two current descriptors. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | A hit immediately transfers to response selection. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Join the impact calculation after special handling. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Calculate the impact coordinates. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Otherwise use the zero-result return. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Compare against the restored actor descriptor. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Otherwise enter the player-contact path. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Compare with the restored actor descriptor. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Otherwise enter alternate contact processing. |
| `04:D5EB` | `35 BE 04` | encoded | `04:BE35` | `04:D5EA` | Advance the shared generator for the initial byte. |
| `04:D61D` | `26 D6` | `04` | `04:D626` | `04:D61C` | Enter the allocator with subtype in A. |
| `04:D614` | `BB D5` | `04` | `04:D5BB` | `04:D613` | Enter the same allocator. |
| `04:D62C` | `3F D8 02` | encoded | `02:D83F` | `04:D62B` | Search the intermediate pool. |
| `04:D5C1` | `3F D8 02` | encoded | `02:D83F` | `04:D5C0` | Search the same intermediate pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Walk the ordinary actor array.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Load its first address.
80:DCC5  16   8   TCD               ; Put the record base in D.
80:DCC6  16   8   SEP #$30          ; Reset A and index widths on every iteration.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Ignore a zero active byte.
80:DCCC   8   8   JSR $DD10         ; Send this actor to the dispatcher.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A changed gate joins the alternate loop.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add the 64-byte stride.
80:DCDA  16   8   CMP #$10D8        ; Stop before $10D8. Fifteen slots are scanned.
80:DCDD  16   8   BCC $80:DCC5
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Select a regular actor by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X before the update.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save Y likewise.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the visibility high bit.
80:DD20   8   8   LDA $0A           ; Read the unscaled ID.
80:DD22   8   8   ASL A             ; Double $2D to form byte index $5A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Jump through the program-bank word. Bank $80 is the upper LoROM mirror of bank zero here.
```

### 80:FBE8

Cross to the actor bank.

```asm
; Source    M   X   Instruction       Interpretation
80:FBE8   8   8   JSL $07F1AD       ; Invoke the Hamma Hamma candidate with D on its record.
80:FBEC   8   8   RTS               ; Resume the actor pass.
```

### 07:F1AD

Dispatch the primary state.

```asm
; Source    M   X   Instruction       Interpretation
07:F1AD   8   8   SEP #$30          ; Force byte A and indexes.
07:F1AF   8   8   LDX $01           ; Read the even byte offset directly.
07:F1B1   8   8   JSR ($F1B5,X)     ; Call through the six observed primary words using even offsets zero through ten. No range check occurs here.
07:F1B4   8   8   RTL
```

### 07:F1C1

Initialize and split by subtype parity.

```asm
; Source    M   X   Instruction       Interpretation
07:F1C1   8   8   JSL $02E15C       ; Invoke common actor initialization.
07:F1C5   8   8   LDA #$08
07:F1C7   8   8   STA $12           ; Start at priority eight.
07:F1C9   8   8   LDA #$02
07:F1CB   8   8   STA $01           ; Set primary two.
07:F1CD   8   8   STZ $02           ; Clear action.
07:F1CF   8   8   JSL $02E13F       ; Compare player X with actor X for the initial facing.
07:F1D3   8   8   LDA $11
07:F1D5   8   8   STA $10           ; Keep the initial attribute mask.
07:F1D7   8   8   LDA $0B
07:F1D9   8   8   AND #$01          ; Isolate only bit zero here. Later branches use the full subtype.
07:F1DB   8   8   ASL A             ; Multiply the bit by two.
07:F1DC   8   8   TAX
07:F1DD   8   8   JSR ($F1E1,X)     ; Dispatch ordinary or entrance setup.
07:F1E0   8   8   RTS
```

### 07:F1E5

Set up an even subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:F1E5   8   8   STZ $36           ; Reset the first phase byte.
07:F1E7   8   8   STZ $37           ; Clear its neighbor.
07:F1E9   8   8   STZ $30           ; Clear the response gate.
07:F1EB   8   8   STZ $2F           ; Clear the adjacent byte.
07:F1ED   8   8   REP #$20
07:F1EF  16   8   LDA #$C3B9
07:F1F2  16   8   STA $20           ; Store the normal descriptor word.
07:F1F4  16   8   SEP #$20
07:F1F6   8   8   LDA #$00
07:F1F8   8   8   JSL $04B967       ; Initialize script zero.
07:F1FC   8   8   LDA $0B
07:F1FE   8   8   CMP #$02          ; Compare the full subtype with two.
07:F200   8   8   BNE $07:F206      ; Skip the override for every other even subtype.
07:F202   8   8   LDA #$0F
07:F204   8   8   STA $28           ; Assign response selector $0F.
07:F206   8   8   RTS
```

### 07:F207

Configure the entrance.

```asm
; Source    M   X   Instruction       Interpretation
07:F207   8   8   LDA #$0C
07:F209   8   8   STA $12           ; Change priority to $0C.
07:F20B   8   8   LDA #$06
07:F20D   8   8   STA $02           ; Select action six.
07:F20F   8   8   LDA #$01
07:F211   8   8   STA $30           ; Set the response gate to one.
07:F213   8   8   LDA #$90
07:F215   8   8   STA $35           ; Start a 144-count delay.
07:F217   8   8   REP #$20
07:F219  16   8   LDA #$C3B9
07:F21C  16   8   STA $20           ; Install the normal descriptor.
07:F21E  16   8   LDA #$0520        ; Pass the word $0520 to the player helper.
07:F221  16   8   JSL $04D24B       ; Request player setup before writing the camera targets.
07:F225  16   8   SEP #$20
07:F227   8   8   JSR $F692         ; Write both axes of requested bounds.
07:F22A   8   8   RTS
```

### 07:F22B

Resume a status phase.

```asm
; Source    M   X   Instruction       Interpretation
07:F22B   8   8   LDA $33
07:F22D   8   8   BMI $07:F233      ; A negative control byte goes directly to the common handler.
07:F22F   8   8   DEC $30           ; Otherwise decrement the gate.
07:F231   8   8   BNE $07:F24F      ; A nonzero result runs the active path.
07:F233   8   8   JSL $02DB3F       ; Call the common status dispatcher.
07:F237   8   8   RTS
```

### 07:F238

Resume the active primary.

```asm
; Source    M   X   Instruction       Interpretation
07:F238   8   8   LDA #$02
07:F23A   8   8   STA $01           ; Store primary two.
07:F23C   8   8   BRA $07:F24F      ; Continue with a live update now.
```

### 07:F23E

Check the result of the special status service.

```asm
; Source    M   X   Instruction       Interpretation
07:F23E   8   8   JSL $02DDF6       ; Run the external status update.
07:F242   8   8   LDA $01
07:F244   8   8   CMP #$04
07:F246   8   8   BEQ $07:F2B4      ; Primary four routes to the defeat decision.
07:F248   8   8   LDA $27
07:F24A   8   8   BEQ $07:F2B4      ; A zero health byte also selects that decision.
07:F24C   8   8   BMI $07:F2B4      ; A negative health byte takes the same branch.
07:F24E   8   8   RTS
```

### 07:F24F

Choose the retirement test before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:F24F   8   8   LDA $10
07:F251   8   8   TSB $11           ; Set the cached attribute bits in the current mask.
07:F253   8   8   JSL $02D636       ; Update ordinary visibility.
07:F257   8   8   LDA $0B
07:F259   8   8   CMP #$01
07:F25B   8   8   BEQ $07:F268      ; Exact subtype one uses the camera-top test.
07:F25D   8   8   CMP #$02
07:F25F   8   8   BEQ $07:F26D      ; Exact subtype two skips both local range checks.
07:F261   8   8   JSR $F553         ; Otherwise compare both axes to the player.
07:F264   8   8   BNE $07:F2AD      ; A failed range test selects nonlethal retirement.
07:F266   8   8   BRA $07:F26D      ; Continue to the action.
```

### 07:F268

Test the entrance against the camera.

```asm
; Source    M   X   Instruction       Interpretation
07:F268   8   8   JSR $F581         ; Compare the integer camera top to actor Y.
07:F26B   8   8   BNE $07:F2AD      ; Select nonlethal retirement when the comparison rejects it.
```

### 07:F26D

Apply the action before the two response regions.

```asm
; Source    M   X   Instruction       Interpretation
07:F26D   8   8   LDX $02           ; Load the action offset.
07:F26F   8   8   JSR ($F2CE,X)     ; Invoke one of seven words in bank $07.
07:F272   8   8   JSL $04CB74       ; Process the ordinary weapon response first.
07:F276   8   8   BEQ $07:F27E      ; A zero result skips the attribute change.
07:F278   8   8   BMI $07:F2B4      ; A negative response takes the defeat decision immediately.
07:F27A   8   8   LDA #$0E
07:F27C   8   8   TRB $11           ; Otherwise remove mask $0E from the attribute byte.
07:F27E   8   8   LDA $02           ; Resample the action after the state call.
07:F280   8   8   CMP #$04
07:F282   8   8   BEQ $07:F2A4      ; Action four alone bypasses the second region at this gate.
07:F284   8   8   REP #$20
07:F286  16   8   LDA #$C3C3
07:F289  16   8   STA $20           ; Swap in the descriptor ten bytes after the body descriptor.
07:F28B  16   8   SEP #$20
07:F28D   8   8   LDA $28
07:F28F   8   8   PHA               ; Save the prior response selector.
07:F290   8   8   LDA #$0D
07:F292   8   8   STA $28           ; Substitute selector $0D.
07:F294   8   8   JSL $04CB74       ; The secondary weapon response can alter the weapon and actor fields. This caller ignores the returned A.
07:F298   8   8   REP #$20
07:F29A  16   8   LDA #$C3B9
07:F29D  16   8   STA $20           ; Restore the body descriptor unconditionally on return.
07:F29F  16   8   SEP #$20
07:F2A1   8   8   PLA
07:F2A2   8   8   STA $28           ; Restore the original selector from the stack.
07:F2A4   8   8   JSL $04CB31       ; Process player contact after restoring the body region.
07:F2A8   8   8   JSL $04B94A       ; Advance the script after contact.
07:F2AC   8   8   RTS
```

### 07:F2AD

Schedule nonlethal removal.

```asm
; Source    M   X   Instruction       Interpretation
07:F2AD   8   8   LDA #$04
07:F2AF   8   8   STA $01           ; Set primary four.
07:F2B1   8   8   STA $02           ; Leave action four to bypass the defeat effects.
07:F2B3   8   8   RTS
```

### 07:F2B4

Route defeat by exact subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:F2B4   8   8   LDA $0B
07:F2B6   8   8   CMP #$02
07:F2B8   8   8   BEQ $07:F2C1      ; Only subtype two branches into the delay. Active-weapon depletion and the separate special-status result can both reach this test.
07:F2BA   8   8   LDA #$04
07:F2BC   8   8   STA $01           ; Set primary four for the other cases.
07:F2BE   8   8   STZ $02           ; Clear action to enable the normal defeat effects.
07:F2C0   8   8   RTS
```

### 07:F2C1

Start the alternate defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:F2C1   8   8   LDA #$40
07:F2C3   8   8   STA $35           ; Reset the shared counter to 64.
07:F2C5   8   8   LDA #$02
07:F2C7   8   8   STA $01           ; Retain or restore primary two.
07:F2C9   8   8   LDA #$0C
07:F2CB   8   8   STA $02           ; Set action $0C. The next ordinary dispatch uses $07:F4C4.
07:F2CD   8   8   RTS
```

### 07:F4C4

Spend a nonzero defeat count.

```asm
; Source    M   X   Instruction       Interpretation
07:F4C4   8   8   LDA $35           ; Read the counter before any decrement.
07:F4C6   8   8   BEQ $07:F4E8      ; Zero goes straight to map modification.
07:F4C8   8   8   AND #$0F          ; Test the low nibble of the old count.
07:F4CA   8   8   BNE $07:F4E5      ; Nonmultiples of sixteen skip all five attempts.
07:F4CC   8   8   LDY #$00
07:F4CE   8   8   JSR $F6C8         ; Try index zero.
07:F4D1   8   8   LDY #$01
07:F4D3   8   8   JSR $F6C8         ; Try index one regardless of the previous result.
07:F4D6   8   8   LDY #$02
07:F4D8   8   8   JSR $F6C8         ; Try index two.
07:F4DB   8   8   LDY #$03
07:F4DD   8   8   JSR $F6C8         ; Try index three.
07:F4E0   8   8   LDY #$04
07:F4E2   8   8   JSR $F6C8         ; Try index four.
07:F4E5   8   8   DEC $35           ; Decrement once even after missed allocations. From 64 the five attempts occur on eligible calls 1, 17, 33 and 49. Call 65 takes the zero-entry path.
07:F4E7   8   8   RTS
```

### 07:F4E8

Finish the countdown on the next zero-entry call.

```asm
; Source    M   X   Instruction       Interpretation
07:F4E8   8   8   JSR $F60F         ; Submit patch six before changing primary state.
07:F4EB   8   8   LDA #$04
07:F4ED   8   8   STA $01           ; Set primary four.
07:F4EF   8   8   STZ $02           ; Select the lethal path for the next primary dispatch.
07:F4F1   8   8   RTS
```

### 07:F6C8

Attempt a single burst effect.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C8   8   8   REP #$10          ; Select word indexes for the slot and offset.
07:F6CA   8  16   JSL $02D859       ; Search the small-effect pool.
07:F6CE   8  16   BNE $07:F71B      ; On exhaustion branch to the final width reset with X still wide.
07:F6D0   8  16   INC $0000,X       ; Increment the new active byte.
07:F6D3   8  16   LDA #$10
07:F6D5   8  16   STA $000A,X       ; Assign effect ID $10.
07:F6D8   8  16   STZ $0018,X       ; Clear the resource byte.
07:F6DB   8  16   LDA #$08
07:F6DD   8  16   STA $0016,X       ; Assign the assembly byte.
07:F6E0   8  16   LDA #$34
07:F6E2   8  16   STA $0011,X       ; Set the attribute mask.
07:F6E5   8  16   LDA #$01
07:F6E7   8  16   STA $0001,X       ; Set the second header byte to one.
07:F6EA   8  16   REP #$20          ; Use word arithmetic for the position.
07:F6EC  16  16   JSL $04BE35       ; Update the shared generator only after allocation.
07:F6F0  16  16   LDA $09D7
07:F6F3  16  16   AND #$0007        ; Keep three bits from the new high byte.
07:F6F6  16  16   CLC
07:F6F7  16  16   ADC #$0020        ; Add 32 for a positive Y offset of 32 through 39.
07:F6FA  16  16   CLC
07:F6FB  16  16   ADC $08
07:F6FD  16  16   STA $0008,X       ; Store integer Y.
07:F700  16  16   TYA
07:F701  16  16   ASL A             ; Double the index supplied by the caller.
07:F702  16  16   AND #$000F        ; Restrict it to four bits. Actual calls use offsets zero through eight.
07:F705  16  16   TAY
07:F706  16  16   LDA $05
07:F708  16  16   CLC
07:F709  16  16   ADC $C44F,Y       ; With DBR $06 the five signed offsets are -32, -16, 0, 16 and 32.
07:F70C  16  16   STA $0005,X       ; Store integer X. At the stage-six origin the five X values run from 4448 through 4512 at 16-pixel intervals.
07:F70F  16  16   PHD               ; Save the owner page.
07:F710  16  16   TXA
07:F711  16  16   TCD               ; Set D to the effect record.
07:F712  16  16   SEP #$30          ; Restore byte registers.
07:F714   8   8   LDA #$05
07:F716   8   8   JSL $04B967       ; Request script five on the effect itself.
07:F71A   8   8   PLD               ; Restore the owner page.
```

### 07:F71B

Return from an allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:F71B   8   8   SEP #$10          ; Narrow indexes after success or rejection. No retry state is saved.
07:F71D   8   8   RTS
```

### 02:D859

Find the first free small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Force word registers.
02:D85B  16  16   LDX #$1818        ; First slot is $1818.
02:D85E  16  16   LDA $0000,X       ; Test the two header bytes jointly.
02:D861  16  16   BEQ $02:D8C1      ; A zero word jumps to the success return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18. Forty slots are eligible.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20          ; Return byte A and word indexes.
02:D870   8  16   LDA #$01          ; A value of one clears Z on failure.
02:D872   8  16   RTL
```

### 02:D8C1

Signal that X points to a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z while narrowing A and retaining word indexes.
02:D8C3   8  16   RTL
```

### 04:BE35

Advance the generator for a successful burst.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35  16  16   PHP               ; Save the incoming status. Widths shown are the burst caller. The fragments retain byte indexes and other callers can enter with byte A. REP normalizes A, and this helper never indexes.
04:BE36  16  16   REP #$20
04:BE38  16  16   LDA $09D6         ; Read the current word.
04:BE3B  16  16   ASL A
04:BE3C  16  16   CLC
04:BE3D  16  16   ADC $09D6         ; Add the original word to its doubled value.
04:BE40  16  16   XBA               ; Select the high byte of the product modulo 65536.
04:BE41  16  16   SEP #$20
04:BE43   8  16   STA $09D7         ; Replace the old high byte.
04:BE46   8  16   CLC
04:BE47   8  16   ADC $09D6         ; Add the new high byte to the old low byte.
04:BE4A   8  16   STA $09D6         ; Store the low byte of the sum.
04:BE4D   8  16   PLP               ; Restore the caller widths.
```

### 04:BE4E

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E  16  16   RTL               ; The burst caller resumes word arithmetic. Other callers recover their respective saved widths.
```

### 07:F60F

Request the four-cell patch.

```asm
; Source    M   X   Instruction       Interpretation
07:F60F   8   8   REP #$21
07:F611  16   8   LDA $05
07:F613  16   8   SEC
07:F614  16   8   SBC #$0018        ; Subtract 24 pixels from actor X.
07:F617  16   8   STA $002C         ; Set the horizontal anchor.
07:F61A  16   8   LDA $08
07:F61C  16   8   CLC
07:F61D  16   8   ADC #$0018        ; Add 24 pixels to actor Y.
07:F620  16   8   STA $002E         ; Set the vertical anchor.
07:F623  16   8   LDA #$0006        ; Use selector six.
07:F626  16   8   SEP #$20
07:F628   8   8   JSL $02C411       ; Submit the stage-specific command.
07:F62C   8   8   RTS
```

### 07:F2DC

Process a lethal retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:F2DC   8   8   LDA $02
07:F2DE   8   8   BNE $07:F325      ; A nonzero action skips the effect and reward section.
07:F2E0   8   8   LDA #$02
07:F2E2   8   8   STA $0000         ; Seed low scratch with two.
07:F2E5   8   8   LDA #$2B
07:F2E7   8   8   STA $0001         ; Set the next byte to $2B.
07:F2EA   8   8   LDA #$00
07:F2EC   8   8   JSL $02D96D       ; Request part zero.
07:F2F0   8   8   LDA #$01
07:F2F2   8   8   JSL $02D96D       ; Request part one.
07:F2F6   8   8   LDA #$02
07:F2F8   8   8   JSL $02D96D       ; Request part two.
07:F2FC   8   8   LDA #$03
07:F2FE   8   8   JSL $02D96D       ; Request part three.
07:F302   8   8   JSL $04D6E0       ; Submit the centered effect.
07:F306   8   8   LDX $1F2F         ; Read the shared index on removal. This is later than the original contact in subtype two.
07:F309   8   8   LDA $BC26,X       ; Read the row selector from DBR $06 at $BC26 plus the current weapon column. This is a shared byte read after any delayed defeat.
07:F30C   8   8   BEQ $07:F319      ; Zero chooses argument two. Column two is an example.
07:F30E   8   8   DEC A
07:F30F   8   8   BEQ $07:F315      ; One chooses argument seven. Column $0D is an example.
07:F311   8   8   LDA #$08          ; Other values choose eight. For example, column seven reads two.
07:F313   8   8   BRA $07:F31B      ; Join the common selector.
```

### 07:F315

Select argument seven.

```asm
; Source    M   X   Instruction       Interpretation
07:F315   8   8   LDA #$07
07:F317   8   8   BRA $07:F31B      ; Join the same service.
```

### 07:F319

Select the default argument.

```asm
; Source    M   X   Instruction       Interpretation
07:F319   8   8   LDA #$02          ; Use two for a zero table entry.
```

### 07:F31B

Choose the reward service and marker policy.

```asm
; Source    M   X   Instruction       Interpretation
07:F31B   8   8   JSL $04D5E5       ; Invoke the weighted result selector on the lethal path.
07:F31F   8   8   LDA $0B
07:F321   8   8   CMP #$02          ; Recheck the exact subtype on the lethal path.
07:F323   8   8   BEQ $07:F330      ; Subtype two jumps past the marker clear.
```

### 07:F325

Distinguish reusable and retained placement markers.

```asm
; Source    M   X   Instruction       Interpretation
07:F325   8   8   LDA $0B           ; Nonlethal retirement joins here and bypasses the subtype-two check.
07:F327   8   8   CMP #$01
07:F329   8   8   BEQ $07:F330      ; Exact subtype one skips the marker clear on either path.
07:F32B   8   8   JSL $02D917       ; Clear an optional marker before releasing the local slot.
```

### 07:F32F

Return after marker-aware cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:F32F   8  16   RTS               ; X remains wide. The actor loop reestablishes byte widths.
```

### 07:F330

Release without clearing the placement marker.

```asm
; Source    M   X   Instruction       Interpretation
07:F330   8   8   JSL $02D928       ; Enter directly after the optional marker code.
07:F334   8   8   RTS
```

### 02:D917

Clear an optional placement byte and local state.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Force word X.
02:D91B   8  16   LDX $0C           ; Read the link at offset $0C.
02:D91D   8  16   BEQ $02:D928      ; No link skips the external clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select data bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear one marker byte.
02:D927   8  16   PLB               ; Restore the incoming data bank.
02:D928   8  16   REP #$20          ; Widen A for the shared local tail. Direct actor and effect entries can retain byte indexes here. The remaining operations do not use indexes.
02:D92A  16  16   STZ $00           ; Clear active and primary.
02:D92C  16  16   STZ $02           ; Clear action and substep.
02:D92E  16  16   STZ $0E           ; Clear offsets $0E and $0F, leaving the link itself untouched.
02:D930  16  16   SEP #$20          ; Return with byte A and the incoming tail index width.
02:D932   8  16   RTL
```

### 07:F434

Release the entrance after eligible updates.

```asm
; Source    M   X   Instruction       Interpretation
07:F434   8   8   REP #$20
07:F436  16   8   LDA #$0520        ; Start with $0520.
07:F439  16   8   SEC
07:F43A  16   8   SBC $09DD         ; Subtract integer player X.
07:F43D  16   8   CMP #$0002        ; Test the difference against two.
07:F440  16   8   BPL $07:F478      ; BPL checks the sign of the 16-bit comparison. X below 1311 pauses the timer in this stage. The approach can begin counting before exact alignment.
07:F442  16   8   SEP #$20
07:F444   8   8   DEC $35           ; Decrement on an eligible call.
07:F446   8   8   BNE $07:F478      ; If the count is nonzero, skip release.
07:F448   8   8   JSL $02E15C       ; Initialize shared actor fields again.
07:F44C   8   8   LDA $11
07:F44E   8   8   STA $10           ; Keep the new attribute mask.
07:F450   8   8   LDA #$08
07:F452   8   8   STA $02           ; Enter action eight.
07:F454   8   8   LDA #$00
07:F456   8   8   JSL $04B967       ; Select the initial animation script.
07:F45A   8   8   JSR $F6A9         ; Expand the requested vertical interval.
07:F45D   8   8   LDA #$0D
07:F45F   8   8   STA $28           ; Use receiver $0D during descent.
07:F461   8   8   LDA #$08
07:F463   8   8   STA $12           ; Restore priority eight.
07:F465   8   8   STZ $30           ; Clear the response gate.
07:F467   8   8   REP #$20
07:F469  16   8   LDA #$05A0
07:F46C  16   8   STA $05           ; Set integer X to 1440.
07:F46E  16   8   LDA #$0320
07:F471  16   8   STA $08           ; Set integer Y to 800.
07:F473  16   8   LDA #$FA80
07:F476  16   8   STA $1C           ; Store signed 8.8 speed -5.5. The current branch returns without a movement call.
07:F478  16   8   SEP #$20          ; Normalize A on both wait and release paths.
07:F47A   8   8   RTS
```

### 07:F47B

Advance the descent and test the landing.

```asm
; Source    M   X   Instruction       Interpretation
07:F47B   8   8   JSR $F6BA         ; Reassert the two horizontal camera requests.
07:F47E   8   8   JSL $02D78E       ; Integrate the movement.
07:F482   8   8   JSL $04C0F7       ; Run the terrain service.
07:F486   8   8   LDA $2B
07:F488   8   8   AND #$7F
07:F48A   8   8   BIT #$04          ; Check contact bit two.
07:F48C   8   8   BEQ $07:F4B5      ; No contact returns without a shake request.
07:F48E   8   8   LDA #$10
07:F490   8   8   JSL $04D599       ; Submit a shake request with argument $10.
07:F494   8   8   LDA #$1A
07:F496   8   8   STA $2A           ; Probe 26 pixels below the center.
07:F498   8   8   STZ $29           ; Clear the horizontal probe offset.
07:F49A   8   8   JSL $04BE4F       ; Read the cell type.
07:F49E   8   8   CMP #$3C          ; Compare with $3C.
07:F4A0   8   8   BEQ $07:F4AD      ; A match goes to the deferred floor-break path.
07:F4A2   8   8   JSL $04D169       ; Otherwise submit the player release.
07:F4A6   8   8   LDA #$02
07:F4A8   8   8   STA $28           ; Restore normal response selector two.
07:F4AA   8   8   STZ $02           ; Select the initial guard action.
07:F4AC   8   8   RTS
```

### 07:F4AD

Select a break on the next update.

```asm
; Source    M   X   Instruction       Interpretation
07:F4AD   8   8   LDA #$01
07:F4AF   8   8   STA $35           ; Write one to the timer. The break action does not decrement it.
07:F4B1   8   8   LDA #$0A
07:F4B3   8   8   STA $02           ; Select action ten.
07:F4B5   8   8   RTS
```

### 07:F4B6

Run the first break operation.

```asm
; Source    M   X   Instruction       Interpretation
07:F4B6   8   8   JSR $F62D         ; Emit effects for the signed byte-pair table.
```

### 07:F4B9

Call the patch helper with word A.

```asm
; Source    M   X   Instruction       Interpretation
07:F4B9  16   8   JSR $F5F1         ; Submit patch zero at X minus 120 and Y plus 24.
```

### 07:F4BC

Return with byte A for the second effects loop.

```asm
; Source    M   X   Instruction       Interpretation
07:F4BC   8   8   JSR $F641         ; The map request returned with byte A. Request sixteen effects with individual selectors.
07:F4BF   8   8   LDA #$08
07:F4C1   8   8   STA $02           ; Resume descent on the next dispatch.
07:F4C3   8   8   RTS
```

### 07:F692

Fix all four requested camera bounds on entry.

```asm
; Source    M   X   Instruction       Interpretation
07:F692   8   8   REP #$20
07:F694  16   8   LDA #$0500
07:F697  16   8   STA $1E6E         ; Set requested left to 1280.
07:F69A  16   8   STA $1E70         ; Set requested right to the same value.
07:F69D  16   8   LDA #$0300
07:F6A0  16   8   STA $1E78         ; Set requested top to 768.
07:F6A3  16   8   STA $1E7E         ; Set requested bottom to 768.
07:F6A6  16   8   SEP #$20
07:F6A8   8   8   RTS
```

### 07:F6A9

Widen only the vertical interval at release.

```asm
; Source    M   X   Instruction       Interpretation
07:F6A9   8   8   REP #$20
07:F6AB  16   8   LDA #$0300
07:F6AE  16   8   STA $1E78         ; Keep the requested top at 768.
07:F6B1  16   8   LDA #$0660
07:F6B4  16   8   STA $1E7E         ; Move the requested bottom to 1632.
07:F6B7  16   8   SEP #$20
07:F6B9   8   8   RTS
```

### 07:F6BA

Refresh the horizontal requests during descent.

```asm
; Source    M   X   Instruction       Interpretation
07:F6BA   8   8   REP #$20
07:F6BC  16   8   LDA #$0500
07:F6BF  16   8   STA $1E6E         ; Request left 1280.
07:F6C2  16   8   STA $1E70         ; Request right 1280.
07:F6C5  16   8   SEP #$20
07:F6C7   8   8   RTS
```

### 07:F553

Reject a distant ordinary guard.

```asm
; Source    M   X   Instruction       Interpretation
07:F553   8   8   REP #$20
07:F555  16   8   LDA $05
07:F557  16   8   SEC
07:F558  16   8   SBC $09DD         ; Subtract the player X coordinate.
07:F55B  16   8   BPL $07:F561      ; Nonnegative values skip two's complement negation.
07:F55D  16   8   EOR #$FFFF
07:F560  16   8   INC A
07:F561  16   8   CMP #$0100        ; Compare absolute X distance with 256.
07:F564  16   8   BPL $07:F57C      ; BPL rejects equality and larger distances in the reviewed coordinate range.
07:F566  16   8   LDA $08
07:F568  16   8   SEC
07:F569  16   8   SBC $09E0         ; Repeat for Y.
07:F56C  16   8   BPL $07:F572      ; Skip negation when nonnegative.
07:F56E  16   8   EOR #$FFFF
07:F571  16   8   INC A
07:F572  16   8   CMP #$0100
07:F575  16   8   BPL $07:F57C      ; Test the comparison sign again.
07:F577  16   8   SEP #$20
07:F579   8   8   LDA #$00          ; Return zero on acceptance.
07:F57B   8   8   RTS
```

### 07:F57C

Reject a distant guard.

```asm
; Source    M   X   Instruction       Interpretation
07:F57C  16   8   SEP #$20
07:F57E   8   8   LDA #$01          ; Return one.
07:F580   8   8   RTS
```

### 07:F581

Compare the entrance with actual camera Y.

```asm
; Source    M   X   Instruction       Interpretation
07:F581   8   8   REP #$20
07:F583  16   8   LDA $1E60
07:F586  16   8   SEC
07:F587  16   8   SBC $08           ; Subtract actor Y from current camera Y.
07:F589  16   8   BPL $07:F590      ; A nonnegative result also rejects equality.
07:F58B  16   8   SEP #$20
07:F58D   8   8   LDA #$00          ; Return zero if the actor is still below the top.
07:F58F   8   8   RTS
```

### 07:F590

Reject the entrance.

```asm
; Source    M   X   Instruction       Interpretation
07:F590  16   8   SEP #$20
07:F592   8   8   LDA #$01          ; Return one.
07:F594   8   8   RTS
```

### 04:D24B

Issue a player request conditional on state.

```asm
; Source    M   X   Instruction       Interpretation
04:D24B  16   8   PHP
04:D24C  16   8   REP #$20
04:D24E  16   8   STA $0000         ; Preserve the incoming word at low scratch.
04:D251  16   8   SEP #$30          ; Use byte A and indexes.
04:D253   8   8   LDA $0A7D
04:D256   8   8   BIT #$10          ; Test bit four of the player flags.
04:D258   8   8   BNE $04:D287      ; Skip the request if this bit is set.
04:D25A   8   8   BIT $0CD3
04:D25D   8   8   BVS $04:D289      ; Bit six of $0CD3 selects the alternate slot.
04:D25F   8   8   LDA #$E6
04:D261   8   8   STA $0A7B         ; Request $E6 on the ordinary player.
04:D264   8   8   LDA #$80
04:D266   8   8   TRB $0A7D         ; Clear bit seven.
04:D269   8   8   STA $0A46         ; Set $0A46 to $80.
04:D26C   8   8   STZ $0A60         ; Clear the alternate-contact selector.
04:D26F   8   8   INC $1F1D         ; Increment the contact gate.
04:D272   8   8   STZ $0A08         ; Clear the player byte at offset $30.
04:D275   8   8   STZ $0A62         ; Clear another contact selector.
04:D278   8   8   LDA $0000
04:D27B   8   8   STA $0A88         ; Store the low byte of $0520.
04:D27E   8   8   LDA $0001
04:D281   8   8   STA $0A89         ; Store its high byte.
04:D284   8   8   INC $1F4F         ; Increment the shared counter.
04:D287   8   8   PLP               ; Restore flags including word A.
```

### 04:D288

Resume the caller.

```asm
; Source    M   X   Instruction       Interpretation
04:D288  16   8   RTL               ; The next SEP selects byte A.
```

### 04:D289

Select the alternate player slot.

```asm
; Source    M   X   Instruction       Interpretation
04:D289   8   8   INC $0CF8         ; Increment the alternate gate.
04:D28C   8   8   LDA #$26
04:D28E   8   8   STA $0CCA         ; Request action $26.
04:D291   8   8   STZ $0CCB         ; Clear the next state byte.
04:D294   8   8   LDA $0000
04:D297   8   8   STA $0D04         ; Copy the low byte of $0520.
04:D29A   8   8   LDA $0001
04:D29D   8   8   STA $0D05         ; Copy the high byte.
04:D2A0   8   8   INC $1F4F         ; Increment the shared counter.
04:D2A3   8   8   PLP               ; Restore status.
```

### 04:D2A4

Return after the alternate request.

```asm
; Source    M   X   Instruction       Interpretation
04:D2A4  16   8   RTL               ; Resume with word A on this call path.
```

### 04:D169

Release the ordinary player on solid landing.

```asm
; Source    M   X   Instruction       Interpretation
04:D169   8   8   PHP
04:D16A   8   8   SEP #$30
04:D16C   8   8   BIT $0CD3         ; Test the current alternate-slot flag anew.
04:D16F   8   8   BVS $04:D188      ; A set bit six enters the alternate path.
04:D171   8   8   LDA #$00
04:D173   8   8   ORA #$80
04:D175   8   8   STA $0A7B         ; Store request $80.
04:D178   8   8   LDA #$80
04:D17A   8   8   TRB $0A7D         ; Clear bit seven of the companion flag.
04:D17D   8   8   STZ $0A46         ; Clear the player gate.
04:D180   8   8   DEC $1F4F         ; Decrement the shared counter.
04:D183   8   8   STZ $1F1D         ; Zero the contact gate.
04:D186   8   8   PLP               ; Restore status.
```

### 04:D187

Return after the normal release.

```asm
; Source    M   X   Instruction       Interpretation
04:D187   8   8   RTL               ; Continue to the response change.
```

### 04:D188

Release the alternate player.

```asm
; Source    M   X   Instruction       Interpretation
04:D188   8   8   LDA #$02
04:D18A   8   8   STA $0CCA         ; Set the alternate action to two.
04:D18D   8   8   STZ $0CCB         ; Clear the adjacent state byte.
04:D190   8   8   STZ $0A46         ; Clear the ordinary gate.
04:D193   8   8   DEC $1F4F         ; Decrement the shared counter.
04:D196   8   8   STZ $0CF8         ; Clear the alternate gate.
04:D199   8   8   STZ $1F1D         ; Clear the shared contact gate.
04:D19C   8   8   PLP               ; Restore flags.
```

### 04:D19D

Return after the alternate release.

```asm
; Source    M   X   Instruction       Interpretation
04:D19D   8   8   RTL               ; Resume the landing path.
```

### 04:D599

Choose fixed shake parameters.

```asm
; Source    M   X   Instruction       Interpretation
04:D599   8   8   PHP
04:D59A   8   8   SEP #$30          ; Force byte widths.
04:D59C   8   8   LDX #$03          ; X is three.
04:D59E   8   8   LDY #$01          ; Y is one.
04:D5A0   8   8   BRA $04:D5A5      ; Use the common writer.
```

### 04:D5A5

Publish the shake request.

```asm
; Source    M   X   Instruction       Interpretation
04:D5A5   8   8   STA $1E8A         ; Store the contact argument $10.
04:D5A8   8   8   STX $1E93         ; Store three.
04:D5AB   8   8   STY $1E8F         ; Store one in the first field.
04:D5AE   8   8   STY $1E91         ; Store one in the other field.
04:D5B1   8   8   STZ $1E95         ; Clear the shared byte.
04:D5B4   8   8   LDA #$02
04:D5B6   8   8   TSB $1E88         ; Set bit one without clearing other shake flags.
04:D5B9   8   8   PLP               ; Restore the caller flags.
```

### 04:D5BA

Return to the landing code.

```asm
; Source    M   X   Instruction       Interpretation
04:D5BA   8   8   RTL               ; The terrain type has not yet been checked.
```

### 07:F5F1

Set the break anchor for patch zero.

```asm
; Source    M   X   Instruction       Interpretation
07:F5F1  16   8   REP #$21          ; Return from the packed pair loop with word A. Start the anchor arithmetic with carry clear.
07:F5F3  16   8   LDA $05
07:F5F5  16   8   SEC
07:F5F6  16   8   SBC #$0078        ; Subtract 120 pixels from X.
07:F5F9  16   8   STA $002C         ; Save the X anchor in low RAM.
07:F5FC  16   8   LDA $08
07:F5FE  16   8   CLC
07:F5FF  16   8   ADC #$0018        ; Add 24 pixels to Y.
07:F602  16   8   STA $002E         ; Save the Y anchor.
07:F605  16   8   LDA #$0000        ; Select patch zero.
07:F608  16   8   SEP #$20
07:F60A   8   8   JSL $02C411       ; Invoke the same patch interpreter as the delayed defeat.
07:F60E   8   8   RTS
```

### 02:C411

Resolve both stage-six map commands.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector in byte A.
02:C419   8   8   TAY               ; Preserve the displacement in Y.
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Set DBR to $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use a zero direct page.
02:C424   8   8   REP #$31          ; Force both widths to words and clear carry.
02:C426  16  16   LDA $1FAE         ; Read the stage selector.
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Stage six gives word displacement twelve.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the directory offset at $05:E745 to doubled selector Y. The stored $004E is a displacement relative to $E739.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read the resulting bank-$05 command word. The two cases use $E787 and $E793.
02:C436  16  16   STA $20           ; Keep the command base.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize the first layer base.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)         ; Read the first word of the command.
02:C449  16  16   BNE $02:C44E      ; Continue on nonzero.
02:C44B  16  16   JMP $C4EB         ; Otherwise restore the caller immediately.
```

### 02:C44E

Decode map record count and displacements.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Shift the header byte into carry.
02:C44F  16  16   BCS $02:C460      ; Both selected patches have bit zero set and keep the first layer.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00        ; The other layer uses an extra offset.
02:C460  16  16   STX $28           ; Save the layer offset.
02:C462  16  16   LDY #$0001        ; Start at command byte one.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset transfer accounting.
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Default to a horizontal run.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Isolate count and orientation.
02:C478  16  16   BEQ $02:C4EB      ; Zero ends the command.
02:C47A  16  16   LSR A             ; Divide the value by two for the cell count and transfer bit zero to carry.
02:C47B  16  16   BCC $02:C486      ; A clear bit keeps the horizontal direction.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA         ; Select vertical coordinate offset two otherwise.
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Save the number of writes.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain control bits seven and zero separately.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add signed X displacement to the anchor.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Add signed Y displacement to the anchor.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the command base to the data offset. For patch six, $EC1A plus $80 gives $EC9A.
02:C4AA  16  16   STA $24
02:C4AC  16  16   INY               ; Advance to the next seven-byte command header.
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Select the other layer when necessary.
02:C4B3  16  16   JSL $04BF1B       ; Compute the foreground map address.
02:C4B7  16  16   BRA $02:C4BD      ; Join the common cell writer.
```

### 02:C4B9

Resolve the alternate layer.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; Use the alternate service.
```

### 02:C4BD

Replace each map word in order.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Apply the selected layer offset.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read the replacement word from bank $05.
02:C4C4  16  16   STA $7E2800,X     ; Store into the bank-$7E map.
02:C4C8  16  16   JSR $C4EF         ; Account for the update.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the replacement cursor by two in total.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select horizontal or vertical coordinate.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Move one cell, or 16 pixels.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Decrement the remaining count.
02:C4DE  16  16   BNE $02:C4AE      ; Resolve another cell if needed.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the flush on a zero count.
02:C4E5  16  16   JSR $C55A         ; Otherwise service the queued updates.
02:C4E8  16  16   JMP $C467         ; Read the next command header.
```

### 02:C4EB

Restore patch caller state.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore data bank.
02:C4EC  16  16   PLD               ; Restore D.
02:C4ED  16  16   PLP               ; Restore flags.
```

### 02:C4EE

Return to the actor after a map request.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Both calls here used byte registers.
```

### 07:F62D

Walk the first break-effect list.

```asm
; Source    M   X   Instruction       Interpretation
07:F62D   8   8   REP #$20          ; Select word A and retain byte indexes.
07:F62F  16   8   LDX #$00
07:F631  16   8   LDA $C3DD,X       ; Read a signed byte pair in DBR $06.
07:F634  16   8   BEQ $07:F640      ; Stop on the zero word at $06:C3FD after sixteen pairs.
07:F636  16   8   PHX               ; Preserve the table index.
07:F637  16   8   JSL $02DED5       ; Request one effect at this relative position.
07:F63B  16   8   PLX               ; Restore X even when the request failed.
07:F63C  16   8   INX
07:F63D  16   8   INX               ; Each record advances the index twice.
07:F63E  16   8   BRA $07:F631      ; Loop until the sentinel.
```

### 07:F640

Return to the break sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:F640  16   8   RTS               ; A is still wide on return.
```

### 02:DED5

Submit one signed coordinate pair.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5  16   8   PHP
02:DED6  16   8   REP #$20
02:DED8  16   8   STA $0004         ; Save the packed argument.
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6      ; Skip sign extension for a nonnegative low byte.
02:DEE3  16   8   ORA #$FF00
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05           ; Add the signed displacement to actor X.
02:DEE9  16   8   STA $0000         ; Save the effect X position.
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA               ; Select the original high byte.
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB      ; Skip sign extension for a nonnegative Y offset.
02:DEF8  16   8   ORA #$FF00
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08           ; Add the displacement to actor Y.
02:DEFF  16   8   STA $0002         ; Save the effect Y position.
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004         ; Set parameter $0508.
02:DF08  16   8   JSL $04D6AE       ; Request an effect record.
02:DF0C  16   8   SEP #$20
02:DF0E   8   8   LDA #$23
02:DF10   8   8   JSL $018000       ; Invoke the notification service even when no record was free.
02:DF14   8   8   PLP               ; Restore the entry flags.
```

### 02:DF15

Resume the first table loop.

```asm
; Source    M   X   Instruction       Interpretation
02:DF15  16   8   RTL               ; Restore the byte table index in the caller.
```

### 04:D6E0

Submit the separate centered defeat effect.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Call the notification service.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Supply the actor X coordinate directly.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Supply Y without an offset.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004         ; Use the same packed parameter $0508.
04:D6F9  16   8   BRA $04:D6AF      ; Join the allocator with a status byte already stacked.
```

### 04:D6AE

Allocate the shared impact effect.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE  16   8   PHP               ; Save status on the coordinate-pair entry.
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Search the forty-slot pool.
04:D6B7   8  16   BNE $04:D6DE      ; On failure skip the writes.
04:D6B9   8  16   INC $0000,X       ; Mark the slot active.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Assign effect ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Store the low parameter byte.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Store the high byte as subtype.
04:D6CD   8  16   STZ $0018,X       ; Clear resource index.
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Set integer X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Set integer Y.
04:D6DE  16  16   PLP               ; Restore caller flags.
```

### 04:D6DF

Return to an effect caller.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF  16   8   RTL               ; The paired-offset route restores word A. The centered route restores byte A.
```

### 07:F641

Request the second set of effects.

```asm
; Source    M   X   Instruction       Interpretation
07:F641   8   8   LDY #$00          ; Begin with index zero.
07:F643   8   8   PHY               ; Preserve the index through the helper.
07:F644   8   8   JSR $F64F         ; Attempt a request.
07:F647   8   8   PLY               ; Restore the index even after pool exhaustion.
07:F648   8   8   INY
07:F649   8   8   TYA
07:F64A   8   8   CMP #$10          ; Stop after index 15.
07:F64C   8   8   BNE $07:F643      ; Iterate once for each position.
07:F64E   8   8   RTS
```

### 07:F64F

Populate an individual fragment record.

```asm
; Source    M   X   Instruction       Interpretation
07:F64F   8   8   REP #$10          ; Widen indexes.
07:F651   8  16   JSL $02D859       ; Find a free effect record.
07:F655   8  16   BNE $07:F68F      ; On failure skip all writes.
07:F657   8  16   INC $0000,X       ; Activate the record.
07:F65A   8  16   LDA #$14
07:F65C   8  16   STA $000A,X       ; Store effect ID $14.
07:F65F   8  16   LDA #$D0
07:F661   8  16   STA $0018,X       ; Set resource index $D0.
07:F664   8  16   LDA #$7F
07:F666   8  16   STA $0016,X       ; Set assembly $7F.
07:F669   8  16   LDA #$2D
07:F66B   8  16   STA $0011,X       ; Set attributes $2D.
07:F66E   8  16   LDA $C3FF,Y       ; Use the original byte index for a sixteen-entry parameter list.
07:F671   8  16   CLC
07:F672   8  16   ADC #$03          ; Add three. The verified subtypes are four through seven.
07:F674   8  16   STA $000B,X       ; Store that subtype.
07:F677   8  16   TYA
07:F678   8  16   ASL A
07:F679   8  16   ASL A             ; Multiply the index by four in byte A.
07:F67A   8  16   TAY
07:F67B   8  16   REP #$20
07:F67D  16  16   LDA $05
07:F67F  16  16   CLC
07:F680  16  16   ADC $C40F,Y       ; Add signed X displacement from the four-byte position record.
07:F683  16  16   STA $0005,X       ; Store integer X.
07:F686  16  16   LDA $08
07:F688  16  16   CLC
07:F689  16  16   ADC $C411,Y       ; Add signed Y displacement from the same record.
07:F68C  16  16   STA $0008,X       ; Store integer Y.
```

### 07:F68F

Normalize the fragment helper return.

```asm
; Source    M   X   Instruction       Interpretation
07:F68F  16  16   SEP #$30          ; SEP restores both byte widths. A failed request reaches this instruction with byte A.
07:F691   8   8   RTS
```

### 04:8213

Accept an ordinary player action request.

```asm
; Source    M   X   Instruction       Interpretation
04:8213   8   8   LDA $A3           ; With player D at $09D8 this reads $0A7B.
04:8215   8   8   BPL $04:823C      ; The sign bit marks a pending action.
04:8217   8   8   JSR $A6D4         ; Check the active action against the pending request.
04:821A   8   8   BEQ $04:823C      ; A zero result leaves the request pending.
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227      ; Both $E6 and $80 bypass the special $EC case.
04:8222   8   8   JSR $A7D0
04:8225   8   8   BRA $04:823A      ; Unrelated requests can also rejoin the consumer.
```

### 04:A6D4

Gate requests while another action owns the player.

```asm
; Source    M   X   Instruction       Interpretation
04:A6D4   8   8   LDA $02
04:A6D6   8   8   CMP #$0C
04:A6D8   8   8   BEQ $04:A6E6      ; Current action $0C returns Z set.
04:A6DA   8   8   CMP #$58
04:A6DC   8   8   BNE $04:A6E6      ; Other than $0C and $58, return Z clear.
04:A6DE   8   8   LDA $A3
04:A6E0   8   8   CMP #$8C          ; In $58 only pending $8C is accepted.
04:A6E2   8   8   BEQ $04:A6E7
04:A6E4   8   8   LDA #$00          ; Return zero for $E6 and $80 here.
04:A6E6   8   8   RTS
```

### 04:A6E7

Permit the $8C exception.

```asm
; Source    M   X   Instruction       Interpretation
04:A6E7   8   8   LDA #$01          ; Return one.
04:A6E9   8   8   RTS
```

### 04:8227

Consume the request and dispatch the player action.

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F          ; Strip the sign bit. $E6 becomes $66, while $80 becomes zero.
04:822B   8   8   JSR $B900         ; Set the active action and clear the substate.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A      ; Bit seven was cleared by the ordinary setup and release helpers. If still clear, do not restore a saved substate.
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Otherwise write the saved substate.
04:823A   8   8   STZ $A3           ; Consume the request.
04:823C   8   8   JSR $A9E0         ; Run the player's pre-dispatch helper.
04:823F   8   8   LDX $02           ; Use the resulting active action as a byte index.
04:8241   8   8   JSR ($824B,X)     ; Offset $66 selects the word at $04:82B1.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC
04:8248   8   8   JMP $A600         ; Continue to the shared player tail.
```

### 04:B900

Select a player action.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Store the masked action.
04:B902   8   8   STZ $03           ; Initialize substate zero.
04:B904   8   8   RTS
```

### 04:A1BA

Dispatch action $66.

```asm
; Source    M   X   Instruction       Interpretation
04:A1BA   8   8   LDX $03           ; Read the player's substate as an even offset.
04:A1BC   8   8   JMP ($A1BF,X)     ; Five words cover the observed phases zero through eight.
```

### 04:A1C9

Prepare the movement sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:A1C9   8   8   LDA #$50
04:A1CB   8   8   STA $6F           ; Store $50.
04:A1CD   8   8   JSR $A63C         ; Invoke common player setup.
04:A1D0   8   8   LDA $5E
04:A1D2   8   8   BIT #$04          ; Test contact bit two.
04:A1D4   8   8   BNE $04:A1E4      ; A set bit advances directly to substate four.
04:A1D6   8   8   LDA #$02
04:A1D8   8   8   STA $03           ; Otherwise enter substate two.
04:A1DA   8   8   LDA #$57
04:A1DC   8   8   JSR $B8F4         ; Request script $57.
04:A1DF   8   8   LDX #$AE          ; Use motion record offset $AE.
04:A1E1   8   8   JMP $AF72         ; Tail-call the common speed loader.
```

### 04:A1E4

Select the approach phase.

```asm
; Source    M   X   Instruction       Interpretation
04:A1E4   8   8   LDA #$04
04:A1E6   8   8   STA $03           ; Set substate four for the next dispatch.
04:A1E8   8   8   RTS
```

### 04:A151

Wait for contact bit two.

```asm
; Source    M   X   Instruction       Interpretation
04:A151   8   8   LDA $5E
04:A153   8   8   BIT #$04
04:A155   8   8   BEQ $04:A15C      ; Clear continues to the other motion routine.
04:A157   8   8   LDA #$04
04:A159   8   8   STA $03           ; Otherwise set substate four.
04:A15B   8   8   RTS
```

### 04:A15C

Use the ungrounded motion service.

```asm
; Source    M   X   Instruction       Interpretation
04:A15C   8   8   JMP $B86C         ; Tail-call the movement helper.
```

### 04:A1E9

Choose velocity toward the supplied target.

```asm
; Source    M   X   Instruction       Interpretation
04:A1E9   8   8   LDA #$06
04:A1EB   8   8   STA $03           ; Select substate six.
04:A1ED   8   8   STZ $2F           ; Clear the shared byte.
04:A1EF   8   8   LDA #$5C
04:A1F1   8   8   JSR $B8F4         ; Request script $5C.
04:A1F4   8   8   REP #$30          ; Widen A and indexes.
04:A1F6  16  16   LDX #$0178        ; Default to positive $0178 in signed 8.8 units.
04:A1F9  16  16   LDA $05
04:A1FB  16  16   CMP $B0           ; Compare integer X against player +$B0, the same word as $0A88.
04:A1FD  16  16   BCC $04:A202      ; If X is below the target, keep the positive speed.
04:A1FF  16  16   LDX #$FE88        ; Otherwise choose -$0178, including equality.
04:A202  16  16   STX $1A           ; Store the speed, equivalent to 1.46875 pixels per full horizontal update in the selected direction.
04:A204  16  16   SEP #$30
04:A206   8   8   LDA #$00
04:A208   8   8   BIT $1B
04:A20A   8   8   BMI $04:A20E      ; A negative high byte leaves the facing value zero.
04:A20C   8   8   LDA #$40
04:A20E   8   8   STA $69           ; Write zero or $40.
04:A210   8   8   RTS
```

### 04:A211

Test proximity before the movement call.

```asm
; Source    M   X   Instruction       Interpretation
04:A211   8   8   REP #$20
04:A213  16   8   LDA $05
04:A215  16   8   SEC
04:A216  16   8   SBC $B0           ; Subtract the target from current integer X.
04:A218  16   8   BPL $04:A21E      ; A nonnegative value skips negation.
04:A21A  16   8   EOR #$FFFF
04:A21D  16   8   INC A
04:A21E  16   8   CMP #$0002        ; Compare the absolute word distance to two.
04:A221  16   8   SEP #$20
04:A223   8   8   BCS $04:A233      ; Distance at least two goes to the movement path.
04:A225   8   8   LDA #$08
04:A227   8   8   STA $03           ; Zero or one selects substate eight.
04:A229   8   8   LDA #$50
04:A22B   8   8   JSR $B8F4         ; Request script $50.
04:A22E   8   8   LDA #$40
04:A230   8   8   STA $69           ; Face right. There is no X snap in this substate.
04:A232   8   8   RTS
```

### 04:A233

Recheck contact before moving.

```asm
; Source    M   X   Instruction       Interpretation
04:A233   8   8   LDA $5E
04:A235   8   8   BIT #$04          ; Test bit two.
04:A237   8   8   BNE $04:A23D      ; Contact keeps the approach and invokes horizontal movement.
04:A239   8   8   STZ $03           ; Losing contact restarts substate zero.
04:A23B   8   8   BRA $04:A240      ; Continue to the shared script update.
```

### 04:A23D

Move on the continuing approach.

```asm
; Source    M   X   Instruction       Interpretation
04:A23D   8   8   JSR $B862         ; Apply the approach motion.
04:A240   8   8   JMP $B8FB         ; Advance the shared player script.
```

### 04:A243

Continue in the reached substate.

```asm
; Source    M   X   Instruction       Interpretation
04:A243   8   8   JMP $B90F         ; Enter the common service for this pose.
```

### 04:AF72

Load motion for the first ungrounded phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AF72   8   8   REP #$20
04:AF74  16   8   LDA $B272,X       ; Read horizontal speed from the indexed motion record.
04:AF77  16   8   BIT $68
04:AF79  16   8   BVS $04:AF7F      ; Bit six of the high byte in this word test keeps its sign.
04:AF7B  16   8   EOR #$FFFF        ; Negate otherwise.
04:AF7E  16   8   INC A
04:AF7F  16   8   STA $1A           ; Store horizontal speed.
04:AF81  16   8   LDA $B274,X
04:AF84  16   8   STA $1C           ; Store vertical speed.
04:AF86  16   8   SEP #$20
04:AF88   8   8   LDA $B276,X
04:AF8B   8   8   STA $1E           ; Store the final byte.
04:AF8D   8   8   RTS
```

### 00:DD75

Resolve stage six in the event directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB
00:DD76   8   8   PHD
00:DD77   8   8   PHP
00:DD78   8   8   REP #$20
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD               ; Set the direct page to zero.
00:DD7E  16   8   SEP #$30
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Set DBR to $3C.
00:DD84   8   8   LDA $1FAE         ; Use the stage byte.
00:DD87   8   8   ASL A             ; Double it. Stage six selects offset twelve.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; Load the stream word through $CE4B plus X.
00:DD8E  16   8   STA $10           ; Save the input cursor.
```

### 02:E15C

Apply common actor defaults.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the response gate and its neighbor.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Mask the ID to a byte.
02:E165  16  16   DEC A             ; Use zero-based ID $2C.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Multiply by five using four times the value plus the saved copy.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; X is $00DC for ID $2D.
02:E173  16  16   STZ $1A           ; Clear horizontal speed.
02:E175  16  16   STZ $1C           ; Clear vertical speed.
02:E177  16  16   STZ $1E           ; Clear the next word.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Enter primary two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Copy damage three.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Copy health 31.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Copy response two.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Copy assembly $66.
02:E193   8  16   LDA $E28F,X       ; Read resource selector $5D.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Use a zero-extended resource index.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Store the resolved resource.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Store the resolved attributes.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Restore both widths to byte.
02:E1AB   8   8   RTL
```

### 02:E13F

Choose initial facing from player X.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Form a signed word difference.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; BPL uses the prior subtraction sign, including equality on the right-facing branch.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Clear facing bit six.
02:E150   8   8   BRA $02:E156      ; Rejoin the common return.
```

### 02:E152

Face right or return after clearing the bit.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit six.
02:E156   8   8   PLP               ; Restore the previous status.
```

### 02:E157

Return after setting facing.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; The actor caches the attributes next.
```

### 07:F335

Select readiness when the wake sequence ends.

```asm
; Source    M   X   Instruction       Interpretation
07:F335   8   8   LDA $0F
07:F337   8   8   BPL $07:F377      ; Require the current script end flag.
07:F339   8   8   LDA $36
07:F33B   8   8   BEQ $07:F350      ; Phase zero tests the distance first.
07:F33D   8   8   CMP #$01
07:F33F   8   8   BEQ $07:F369      ; Phase one advances the wake.
07:F341   8   8   LDA #$03
07:F343   8   8   JSL $04B967       ; Select the idle script.
07:F347   8   8   LDA #$30
07:F349   8   8   STA $35           ; Set the initial 48-count wait.
07:F34B   8   8   LDA #$02
07:F34D   8   8   STA $02           ; Select action two.
07:F34F   8   8   RTS
```

### 07:F350

Require a nearby player for wake.

```asm
; Source    M   X   Instruction       Interpretation
07:F350   8   8   REP #$20
07:F352  16   8   LDA $05
07:F354  16   8   SEC
07:F355  16   8   SBC $09DD         ; Subtract player X.
07:F358  16   8   BPL $07:F35E      ; Skip negation for nonnegative differences.
07:F35A  16   8   EOR #$FFFF
07:F35D  16   8   INC A
07:F35E  16   8   CMP #$0070        ; Compare magnitude with 112.
07:F361  16   8   SEP #$20
07:F363   8   8   BPL $07:F377      ; At equality the comparison sign is clear and the guard waits.
07:F365   8   8   LDA #$01
07:F367   8   8   BRA $07:F371      ; Submit selector one.
```

### 07:F369

Advance the two wake phases.

```asm
; Source    M   X   Instruction       Interpretation
07:F369   8   8   LDA #$31
07:F36B   8   8   JSL $01802B       ; Send the wake notification.
07:F36F   8   8   LDA #$02
07:F371   8   8   JSL $04B967       ; Select the next script.
07:F375   8   8   INC $36           ; Advance the wake phase.
07:F377   8   8   RTS
```

### 07:F378

Wait and test the attack distance.

```asm
; Source    M   X   Instruction       Interpretation
07:F378   8   8   DEC $35           ; Decrement before testing.
07:F37A   8   8   BNE $07:F39F
07:F37C   8   8   INC $35           ; Restore a one-call retry before checking range.
07:F37E   8   8   REP #$20
07:F380  16   8   LDA $05
07:F382  16   8   SEC
07:F383  16   8   SBC $09DD         ; Subtract player X.
07:F386  16   8   BPL $07:F38C      ; Skip negation for a nonnegative value.
07:F388  16   8   EOR #$FFFF
07:F38B  16   8   INC A
07:F38C  16   8   CMP #$00B0        ; Compare magnitude with 176.
07:F38F  16   8   SEP #$20
07:F391   8   8   BPL $07:F39F      ; Within this stage the sign test rejects equality and larger distances.
07:F393   8   8   STZ $36           ; Reset the throw phase.
07:F395   8   8   LDA #$13
07:F397   8   8   JSL $04B967       ; Select the windup.
07:F39B   8   8   LDA #$04
07:F39D   8   8   STA $02           ; Set action four. The same dispatch now skips the second weapon region.
07:F39F   8   8   RTS
```

### 07:F3A0

Run action four only on script-end ticks.

```asm
; Source    M   X   Instruction       Interpretation
07:F3A0   8   8   LDA $0F
07:F3A2   8   8   BPL $07:F3C6      ; A clear sign bit leaves this action pending.
07:F3A4   8   8   LDA $36
07:F3A6   8   8   BEQ $07:F3C7      ; Phase zero launches the first mace.
07:F3A8   8   8   CMP #$01
07:F3AA   8   8   BEQ $07:F3E0      ; Phase one waits for the next launch.
07:F3AC   8   8   CMP #$02
07:F3AE   8   8   BEQ $07:F3E7      ; Phase two checks the second extension.
07:F3B0   8   8   CMP #$03
07:F3B2   8   8   BEQ $07:F3EE      ; Phase three waits for the first return.
07:F3B4   8   8   CMP #$04
07:F3B6   8   8   BEQ $07:F40F      ; Phase four waits for the second return.
07:F3B8   8   8   LDA #$03
07:F3BA   8   8   JSL $04B967       ; Otherwise restore the idle script.
07:F3BE   8   8   LDA #$70
07:F3C0   8   8   STA $35           ; Set the 112-count delay.
07:F3C2   8   8   LDA #$02
07:F3C4   8   8   STA $02           ; Switch to action two before the second-region test. This restores that region immediately.
07:F3C6   8   8   RTS
```

### 07:F3C7

Attempt the first arm.

```asm
; Source    M   X   Instruction       Interpretation
07:F3C7   8   8   STZ $37           ; Choose arm zero.
07:F3C9   8   8   JSR $F4F2         ; Allocate and link a projectile.
07:F3CC   8   8   BNE $07:F431      ; A miss leaves the phase unchanged.
07:F3CE   8   8   LDA #$30
07:F3D0   8   8   JSL $01802B       ; Request the launch notification on success.
07:F3D4   8   8   LDA #$30
07:F3D6   8   8   STA $35           ; Start a 48-count delay.
07:F3D8   8   8   LDA #$04
07:F3DA   8   8   JSL $04B967       ; Select the next script.
07:F3DE   8   8   BRA $07:F42F      ; Increment the phase.
```

### 07:F3E0

Wait for the second launch.

```asm
; Source    M   X   Instruction       Interpretation
07:F3E0   8   8   JSR $F595         ; Check the timer and first projectile action.
07:F3E3   8   8   BNE $07:F431      ; A nonzero result keeps this phase.
07:F3E5   8   8   BRA $07:F42F      ; Advance on success.
```

### 07:F3E7

Wait for recall eligibility.

```asm
; Source    M   X   Instruction       Interpretation
07:F3E7   8   8   JSR $F5CF         ; Read the second projectile action when the timer expires.
07:F3EA   8   8   BNE $07:F431      ; A nonzero result keeps the phase.
07:F3EC   8   8   BRA $07:F42F      ; Advance after signaling recall.
```

### 07:F3EE

Signal the second projectile after the first returns.

```asm
; Source    M   X   Instruction       Interpretation
07:F3EE   8   8   REP #$10
07:F3F0   8  16   LDX $3C           ; Use the first record link.
07:F3F2   8  16   LDA $0000,X
07:F3F5   8  16   BEQ $07:F3FE      ; A zero active byte is sufficient.
07:F3F7   8  16   LDA $0001,X
07:F3FA   8  16   CMP #$04          ; Otherwise compare primary with four.
07:F3FC   8  16   BNE $07:F431      ; Other primary values keep waiting with wide indexes until SEP at $07:F431.
07:F3FE   8  16   LDX $3E           ; Read the second record link.
07:F400   8  16   LDA #$01
07:F402   8  16   STA $0036,X       ; Write one to its recall byte.
07:F405   8  16   SEP #$10
07:F407   8   8   LDA #$08
07:F409   8   8   JSL $04B967       ; Change the script.
07:F40D   8   8   BRA $07:F42F      ; Advance the phase.
```

### 07:F40F

Observe the second return.

```asm
; Source    M   X   Instruction       Interpretation
07:F40F   8   8   LDA #$09
07:F411   8   8   JSL $04B967       ; Select the second return script.
07:F415   8   8   REP #$10
07:F417   8  16   LDX $3E           ; Read the second link.
07:F419   8  16   LDA $0000,X
07:F41C   8  16   BEQ $07:F425      ; Accept a zero header byte.
07:F41E   8  16   LDA $0001,X
07:F421   8  16   CMP #$04          ; Otherwise accept primary four.
07:F423   8  16   BNE $07:F431      ; Keep waiting while active in other primaries.
07:F425   8  16   SEP #$10
07:F427   8   8   LDA #$0A
07:F429   8   8   JSL $04B967       ; Select recovery.
07:F42D   8   8   BRA $07:F42F      ; Advance on success.
```

### 07:F42F

Advance or leave the phase.

```asm
; Source    M   X   Instruction       Interpretation
07:F42F   8   8   INC $36           ; Increment only after success.
07:F431   8   8   SEP #$10          ; Normalize index widths on both paths.
07:F433   8   8   RTS
```

### 07:F595

Retry the second launch after the first holds.

```asm
; Source    M   X   Instruction       Interpretation
07:F595   8   8   LDA #$05
07:F597   8   8   JSL $04B967       ; Refresh the waiting script.
07:F59B   8   8   DEC $35
07:F59D   8   8   BNE $07:F5CC      ; Return a nonzero result while the timer runs.
07:F59F   8   8   REP #$10
07:F5A1   8  16   LDX $3C           ; Load the first record link.
07:F5A3   8  16   LDA $0002,X       ; Read the linked action directly.
07:F5A6   8  16   SEP #$10
07:F5A8   8   8   CMP #$06          ; Compare to six for hold.
07:F5AA   8   8   BNE $07:F5CC      ; A missed hold jumps to the return-value load, leaving the counter at zero. The next eligible decrement wraps to $FF.
07:F5AC   8   8   LDA #$30
07:F5AE   8   8   STA $35           ; Reload 48 only after seeing hold.
07:F5B0   8   8   LDA #$01
07:F5B2   8   8   STA $37           ; Choose arm one.
07:F5B4   8   8   JSR $F4F2         ; Try the same allocation service.
07:F5B7   8   8   BNE $07:F5C8      ; A failed allocation resets to one.
07:F5B9   8   8   LDA #$30
07:F5BB   8   8   JSL $01802B       ; Successful launch requests the notification.
07:F5BF   8   8   LDA #$06
07:F5C1   8   8   JSL $04B967       ; Select the post-launch script.
07:F5C5   8   8   LDA #$00          ; Return zero.
07:F5C7   8   8   RTS
```

### 07:F5C8

Distinguish allocation failure from an unmet hold condition.

```asm
; Source    M   X   Instruction       Interpretation
07:F5C8   8   8   LDA #$01
07:F5CA   8   8   STA $35           ; Set one only after a refused allocation.
07:F5CC   8   8   LDA #$01          ; An unmet hold just returns one with the expired counter unchanged.
07:F5CE   8   8   RTS
```

### 07:F5CF

Check the second hold.

```asm
; Source    M   X   Instruction       Interpretation
07:F5CF   8   8   LDA #$07
07:F5D1   8   8   JSL $04B967       ; Select the wait script.
07:F5D5   8   8   DEC $35           ; Decrement the byte.
07:F5D7   8   8   BNE $07:F5EE      ; Wait on nonzero.
07:F5D9   8   8   REP #$10
07:F5DB   8  16   LDX $3E           ; Use the second record link.
07:F5DD   8  16   LDA $0002,X       ; Read the linked action.
07:F5E0   8  16   CMP #$06
07:F5E2   8  16   BNE $07:F5EE      ; An unmet hold test leaves zero. Unlike a refused allocation, the next eligible decrement wraps the byte.
07:F5E4   8  16   LDX $3C           ; Use the first record link.
07:F5E6   8  16   LDA #$01
07:F5E8   8  16   STA $0036,X       ; Set that record's recall flag.
07:F5EB   8  16   LDA #$00          ; Return zero with wide indexes.
07:F5ED   8  16   RTS
```

### 07:F5EE

Report an incomplete second hold.

```asm
; Source    M   X   Instruction       Interpretation
07:F5EE   8   8   LDA #$01          ; Return one. Timer and linked-action branches arrive with different X widths. The caller restores the index width at $07:F431.
07:F5F0   8   8   RTS
```

### 07:F4F2

Link the first or second mace to the actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F4F2   8   8   REP #$10
07:F4F4   8  16   JSL $02D8DE       ; Search for a hostile projectile record.
07:F4F8   8  16   BNE $07:F550      ; A miss skips the writes.
07:F4FA   8  16   INC $0000,X
07:F4FD   8  16   LDA #$15
07:F4FF   8  16   STA $000A,X       ; Assign projectile $15.
07:F502   8  16   LDA $18
07:F504   8  16   STA $0018,X
07:F507   8  16   LDA $16
07:F509   8  16   STA $0016,X       ; Copy the assembly.
07:F50C   8  16   LDA #$00
07:F50E   8  16   XBA
07:F50F   8  16   LDA $37
07:F511   8  16   STA $000B,X       ; Store arm number as projectile subtype.
07:F514   8  16   ASL A
07:F515   8  16   ASL A             ; Multiply by four.
07:F516   8  16   TAY
07:F517   8  16   LDA $11
07:F519   8  16   STA $0011,X
07:F51C   8  16   BIT #$40          ; Test facing bit six.
07:F51E   8  16   BEQ $07:F525      ; Skip the second bank of offsets when clear.
07:F520   8  16   TYA
07:F521   8  16   CLC
07:F522   8  16   ADC #$08          ; Otherwise add eight.
07:F524   8  16   TAY
07:F525   8  16   REP #$20
07:F527  16  16   LDA $05
07:F529  16  16   CLC
07:F52A  16  16   ADC $C3CD,Y       ; Add the signed X word.
07:F52D  16  16   STA $0005,X
07:F530  16  16   LDA $08
07:F532  16  16   CLC
07:F533  16  16   ADC $C3CF,Y       ; Add the signed Y word.
07:F536  16  16   STA $0008,X
07:F539  16  16   TDC               ; Get the actor page address.
07:F53A  16  16   STA $003E,X       ; Store the owner link in the projectile.
07:F53D  16  16   LDA $37
07:F53F  16  16   AND #$00FF        ; Use the low arm byte.
07:F542  16  16   BNE $07:F54B      ; Nonzero selects the second backlink.
07:F544  16  16   STX $3C           ; Save the first record address.
07:F546  16  16   LDA #$0000
07:F549  16  16   BRA $07:F550      ; Return with Z set.
```

### 07:F54B

Save the second link.

```asm
; Source    M   X   Instruction       Interpretation
07:F54B  16  16   STX $3E           ; Store the second record address.
07:F54D  16  16   LDA #$0000        ; Set Z for success.
```

### 07:F550

Return the allocation result.

```asm
; Source    M   X   Instruction       Interpretation
07:F550  16  16   SEP #$30          ; Restore both byte widths while preserving Z. A miss reaches this with byte A and Z clear.
07:F552   8   8   RTS
```

### 02:D8DE

Search eight hostile projectile records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Force word registers.
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header enters the success branch.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add the 64-byte stride.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return one with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Prepare the allocated projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set response selector three.
02:D8FF   8  16   SEP #$22          ; Force Z set and byte A.
02:D901   8  16   RTL
```

### 80:DC59

Process the regular hostile projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at the same $1318 address.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip an inactive slot.
80:DC65   8   8   JSR $DCA9         ; Call the projectile dispatcher.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A changed gate joins the alternate loop.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Add 64 bytes.
80:DC73  16   8   CMP #$1518        ; Stop before $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Dispatch a projectile by its own ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Cache integer X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Cache integer Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the visibility bit.
80:DCB9   8   8   LDA $0A           ; Read the projectile ID.
80:DCBB   8   8   ASL A             ; Double $15 for displacement $2A.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Index the program-bank words at $F8D8.
```

### 80:F9A2

Call the mace entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F9A2   8   8   JSL $08C761       ; Invoke the hostile projectile handler.
80:F9A6   8   8   RTS
```

### 08:C761

Dispatch the mace primary.

```asm
; Source    M   X   Instruction       Interpretation
08:C761   8   8   SEP #$30          ; Use byte registers.
08:C763   8   8   LDX $01
08:C765   8   8   JSR ($C769,X)     ; Primary two indexes $08:C76B.
08:C768   8   8   RTL
```

### 08:C7CF

Recheck the owner before the projectile action.

```asm
; Source    M   X   Instruction       Interpretation
08:C7CF   8   8   LDA $02
08:C7D1   8   8   CMP #$08
08:C7D3   8   8   BEQ $08:C7F2      ; Detached action eight skips the owner test.
08:C7D5   8   8   REP #$10
08:C7D7   8  16   LDX $3E           ; Read the owner link.
08:C7D9   8  16   LDA $0000,X
08:C7DC   8  16   BEQ $08:C80C      ; A zero active byte means removal.
08:C7DE   8  16   LDA $0001,X
08:C7E1   8  16   CMP #$04          ; Compare owner primary to four.
08:C7E3   8  16   BNE $08:C7F2      ; Primary two during the alternate countdown does not detach the mace here.
08:C7E5   8  16   LDA $0002,X
08:C7E8   8  16   BNE $08:C80C      ; Primary four with nonzero action also selects removal.
08:C7EA   8  16   LDA #$40
08:C7EC   8  16   STA $1E           ; Primary four with zero action sets acceleration $40.
08:C7EE   8  16   LDA #$08
08:C7F0   8  16   STA $02           ; Select detached action eight.
08:C7F2   8  16   SEP #$10
08:C7F4   8   8   JSL $02D636       ; Update visibility.
08:C7F8   8   8   LDX $02
08:C7FA   8   8   JSR ($C815,X)     ; Dispatch the projectile action.
08:C7FD   8   8   LDA $02
08:C7FF   8   8   CMP #$08
08:C801   8   8   BEQ $08:C80B      ; Detached action bypasses both contact calls.
08:C803   8   8   JSL $04CB74       ; Process weapon contact otherwise.
08:C807   8   8   JSL $04CB31       ; Then process player contact.
08:C80B   8   8   RTS
```

### 08:C80C

Retire the projectile after an invalid owner.

```asm
; Source    M   X   Instruction       Interpretation
08:C80C   8  16   SEP #$10          ; Restore byte indexes.
08:C80E   8   8   LDA #$04
08:C810   8   8   STA $01           ; Set primary four.
08:C812   8   8   STA $02           ; Leave the nonlethal action value four.
08:C814   8   8   RTS
```

### 04:B862

Advance the player's horizontal position.

```asm
; Source    M   X   Instruction       Interpretation
04:B862   8   8   JSL $02D7F3       ; Call the signed 8.8 integration helper.
04:B866   8   8   RTS
```

### 02:D7F3

Add the approach speed to position.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP
02:D7F4   8   8   REP #$21          ; Force word A and clear carry.
02:D7F6  16   8   LDA $04           ; Load fraction and the low byte of integer X.
02:D7F8  16   8   ADC $1A           ; Add signed speed.
02:D7FA  16   8   STA $04           ; Write the low two bytes.
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; A negative speed uses the sign-extension path.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Propagate carry into the high byte.
02:D806   8   8   STA $06           ; Store the high byte of X.
02:D808   8   8   PLP               ; Restore status.
```

### 02:D809

Return from a positive movement step.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; The caller continues to script advancement.
```

### 02:D80A

Propagate a negative speed into the high byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add the sign extension with carry.
02:D80E   8   8   STA $06           ; Store the upper position byte.
02:D810   8   8   PLP               ; Restore flags.
```

### 02:D811

Return from a negative step.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Continue to the same script update.
```

### 04:B86C

Advance airborne movement.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C   8   8   JSL $02D6F8       ; Use both speed components in this path.
04:B870   8   8   RTS
```

### 04:B8FB

Advance the player script.

```asm
; Source    M   X   Instruction       Interpretation
04:B8FB   8   8   JSL $04B94A       ; Call script advancement.
04:B8FF   8   8   RTS
```

### 04:B90F

Evaluate the waiting pose.

```asm
; Source    M   X   Instruction       Interpretation
04:B90F   8   8   LDA $0060
04:B912   8   8   BEQ $04:B920      ; A zero control byte uses the ordinary pose.
04:B914   8   8   LDA $1F51
04:B917   8   8   BNE $04:B920      ; So does a nonzero shared gate.
04:B919   8   8   LDA $1F50
04:B91C   8   8   CMP #$02
04:B91E   8   8   BEQ $04:B934      ; A second mode chooses the alternate pose.
04:B920   8   8   LDA $B3
04:B922   8   8   CMP #$45
04:B924   8   8   BEQ $04:B929      ; Value $45 suppresses setup.
04:B926   8   8   JSR $A63C
04:B929   8   8   LDA #$50
04:B92B   8   8   CMP $AD
04:B92D   8   8   BEQ $04:B946      ; Skip reselection of script $50 when active.
04:B92F   8   8   JSR $B8F4         ; Select script $50 otherwise.
04:B932   8   8   BRA $04:B946      ; Join common advancement.
```

### 04:B934

Complete the alternate pose and shared advancement.

```asm
; Source    M   X   Instruction       Interpretation
04:B934   8   8   LDA $B3
04:B936   8   8   CMP #$45
04:B938   8   8   BEQ $04:B93D      ; Value $45 suppresses setup here too.
04:B93A   8   8   JSR $A63C
04:B93D   8   8   LDA #$87
04:B93F   8   8   CMP $AD
04:B941   8   8   BEQ $04:B946      ; Leave the current script if it is already $87.
04:B943   8   8   JSR $B8F4         ; Select the alternate script.
04:B946   8   8   JSR $B8FB         ; Both paths continue script advancement.
04:B949   8   8   RTS
```

### 00:E379

Compare the requested and effective left bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:E379  16   8   LDA $16           ; Read the request with camera D set to $1E58.
00:E37B  16   8   CMP $0E
00:E37D  16   8   BEQ $00:E3B9      ; Equality skips this adjustment.
00:E37F  16   8   CMP $05
00:E381  16   8   BMI $00:E38E      ; Compare with actual camera X.
00:E383  16   8   LDA $05
00:E385  16   8   CLC
00:E386  16   8   ADC $0A           ; Add the change step to actual X on this path.
00:E388  16   8   CMP $16
00:E38A  16   8   BMI $00:E3B7      ; Compare against the target.
00:E38C  16   8   BRA $00:E3B5      ; Continue with the target when the step reaches it.
```

### 00:E3B9

Compare the right bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:E3B9  16   8   LDA $18           ; Read the requested right target.
00:E3BB  16   8   CMP $10
00:E3BD  16   8   BEQ $00:E3F9      ; Equality advances to the top pair.
00:E3BF  16   8   CMP $05
00:E3C1  16   8   BPL $00:E3CE      ; Branch on the comparison to actual X.
00:E3C3  16   8   LDA $05
00:E3C5  16   8   SEC
00:E3C6  16   8   SBC $0A           ; Subtract the adjustment step on this path.
00:E3C8  16   8   CMP $18
00:E3CA  16   8   BPL $00:E3F7      ; Check against the target.
00:E3CC  16   8   BRA $00:E3F5
```

### 00:E3F9

Compare the top bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:E3F9  16   8   LDA $20           ; Read the requested top.
00:E3FB  16   8   CMP $12
00:E3FD  16   8   BEQ $00:E43C      ; Equality skips the change.
00:E3FF  16   8   CMP $08
00:E401  16   8   BMI $00:E40E      ; Compare to actual camera Y.
00:E403  16   8   LDA $08
00:E405  16   8   CLC
00:E406  16   8   ADC $0A           ; Add the adjustment step on this path.
00:E408  16   8   CMP $20
00:E40A  16   8   BMI $00:E43A      ; Compare against the target.
00:E40C  16   8   BRA $00:E438
```

### 00:E43C

Compare the bottom bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:E43C  16   8   LDA $26           ; Read the requested bottom.
00:E43E  16   8   CMP $14
00:E440  16   8   BEQ $00:E47F      ; Equality skips the adjustment.
00:E442  16   8   CMP $08
00:E444  16   8   BPL $00:E451      ; Compare to actual camera Y.
00:E446  16   8   LDA $08
00:E448  16   8   SEC
00:E449  16   8   SBC $0A           ; Subtract the step on this path.
00:E44B  16   8   CMP $26
00:E44D  16   8   BPL $00:E47D      ; Compare against the target.
00:E44F  16   8   BRA $00:E47B
```

### 04:BF1B

Enter foreground address resolution.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Calculate a word displacement for the current coordinate pair.
04:BF1E  16  16   RTL
```

### 04:BF2F

Resolve the cell containing an unaligned anchor.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the low address of the scene directory.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Select bank $7E.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Keep bits four through seven of Y.
04:BF3E  16  16   ASL A             ; Multiply the aligned local Y by two to obtain the row displacement.
04:BF3F  16  16   STA $04
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF        ; Take the local X byte.
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; After three shifts clear bit zero. This gives twice the local cell column.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Save the within-scene displacement.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; Retain five bits of the scene column.
04:BF57  16  16   STA $04
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Extract the scene row.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A             ; After three shifts the row advances in strides of 32.
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add the scene column.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read the scene number through $7E:E800.
04:BF67  16  16   AND #$00FF        ; Keep the low byte.
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; Multiply the scene number by 512 after byte exchange.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the local cell displacement.
04:BF70  16  16   TAX               ; Return the result in X and A.
04:BF71  16  16   RTS
```

### 00:DB07

Dispatch the effect pool used by both sequences.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Start at $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30          ; Use byte registers at each record.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive entries.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the visibility high bit.
00:DB17   8   8   LDA $0A           ; Load an effect ID.
00:DB19   8   8   ASL A             ; Double it for a two-byte entry.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Call through the bank-zero effect table.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Step 32 bytes.
00:DB24  16   8   CMP #$1D18        ; Stop before $1D18.
00:DB27  16   8   BCC $00:DB0C
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F5B9

Dispatch the impact effect.

```asm
; Source    M   X   Instruction       Interpretation
00:F5B9   8   8   JSL $01F31C       ; Enter the effect-two handler.
00:F5BD   8   8   RTS
```

### 00:F5FF

Dispatch the burst effect.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; Enter effect $10. The burst writer already set its second header byte.
00:F603   8   8   RTS
```

### 00:F613

Dispatch one fragment.

```asm
; Source    M   X   Instruction       Interpretation
00:F613   8   8   JSL $01F7AB       ; Enter the effect $14 handler.
00:F617   8   8   RTS
```

### 00:F67C

Dispatch a separate death part.

```asm
; Source    M   X   Instruction       Interpretation
00:F67C   8   8   JSL $02FD2B       ; Enter the effect $2B handler.
00:F680   8   8   RTS
```

### 02:F263

Recognize explicitly initialized burst effects.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01           ; Read the second header byte.
02:F265   8   8   BNE $02:F2A7      ; The burst wrote one. Skip ordinary initialization and branch to the action table.
```

### 02:F2A7

Dispatch effect $10 by action.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Read the action at +$02. The burst writer does not initialize this byte.
02:F2A9   8   8   JMP ($F2AC,X)     ; With zero action, look up the first word.
```

### 02:F2CE

Retire on an end flag in action zero.

```asm
; Source    M   X   Instruction       Interpretation
02:F2CE   8   8   LDA $0F
02:F2D0   8   8   BPL $02:F2D6      ; A nonnegative script flag continues to advancement.
02:F2D2   8   8   JML $02D928       ; Otherwise clear the record.
```

### 02:F2D6

Advance the burst script once.

```asm
; Source    M   X   Instruction       Interpretation
02:F2D6   8   8   JSL $04B94A       ; Update the script.
02:F2DA   8   8   JML $02D636       ; Continue to visibility evaluation.
```

### 01:F7AB

Dispatch the break fragment.

```asm
; Source    M   X   Instruction       Interpretation
01:F7AB   8   8   LDX $01           ; Read the primary byte.
01:F7AD   8   8   JSR ($F7B1,X)     ; Three verified offsets select setup, movement or cleanup.
01:F7B0   8   8   RTL
```

### 01:F7B7

Initialize an allocated fragment.

```asm
; Source    M   X   Instruction       Interpretation
01:F7B7   8   8   LDA #$02
01:F7B9   8   8   STA $01           ; Set primary two.
01:F7BB   8   8   LDA #$04
01:F7BD   8   8   STA $12           ; Set priority four.
01:F7BF   8   8   LDA #$30
01:F7C1   8   8   STA $19           ; Set 48 at offset $19.
01:F7C3   8   8   REP #$20
01:F7C5  16   8   JSL $04BE35       ; Advance the shared generator.
01:F7C9  16   8   AND #$000E        ; Select an even offset from zero through fourteen.
01:F7CC  16   8   TAX
01:F7CD  16   8   LDA $DAE6,X       ; Read one signed word from the eight horizontal entries.
01:F7D0  16   8   STA $1A           ; Store horizontal speed.
01:F7D2  16   8   JSL $04BE35       ; Advance the generator again for the vertical component.
01:F7D6  16   8   AND #$000E        ; Apply the same mask.
01:F7D9  16   8   TAX
01:F7DA  16   8   LDA $DAF6,X       ; Read the vertical speed word.
01:F7DD  16   8   STA $1C           ; Store vertical speed.
01:F7DF  16   8   SEP #$20
01:F7E1   8   8   LDA #$30
01:F7E3   8   8   STA $1E           ; Set vertical acceleration to 48 subpixels.
01:F7E5   8   8   LDA $0B           ; Read the subtype assigned by the break loop.
01:F7E7   8   8   JSL $04B967       ; Select that script.
01:F7EB   8   8   RTS
```

### 01:F7EC

Run a nonterminal fragment update.

```asm
; Source    M   X   Instruction       Interpretation
01:F7EC   8   8   DEC $19           ; Decrement the counter before testing.
01:F7EE   8   8   BEQ $01:F800      ; Zero skips visibility and movement.
01:F7F0   8   8   LDA $09CC
01:F7F3   8   8   AND #$01          ; Inspect parity of $09CC.
01:F7F5   8   8   BNE $01:F7FB      ; Odd skips only visibility.
01:F7F7   8   8   JSL $02D636       ; Evaluate visibility on even values.
01:F7FB   8   8   JSL $02D7C2       ; Apply acceleration and motion on either parity.
01:F7FF   8   8   RTS
```

### 01:F800

Schedule fragment cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:F800   8   8   LDA #$04
01:F802   8   8   STA $01           ; Set primary four. From 48 there are 47 integrations before this write.
01:F804   8   8   RTS
```

### 01:F805

Clear the fragment record.

```asm
; Source    M   X   Instruction       Interpretation
01:F805   8   8   JSL $02D928       ; Enter the direct release tail on the next admitted call.
01:F809   8   8   RTS
```

### 02:D7C2

Apply the fragment's signed acceleration fields.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E           ; Read the vertical acceleration byte.
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Skip sign extension for $30.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Compute acceleration minus Y speed.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store the negation, or old speed minus acceleration.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F           ; Repeat for horizontal acceleration.
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Skip sign extension when nonnegative.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Update X speed. Fragment setup does not explicitly clear its horizontal acceleration byte.
02:D7F1  16   8   BRA $02:D78F      ; Reuse the position update after pushing status.
```

### 02:D78E

Integrate both the falling body and fragment positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; The body enters at PHP. Fragment acceleration enters at the following REP.
02:D78F   8   8   REP #$21          ; Set word A and clear carry.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal speed to the fraction and low X byte.
02:D795  16   8   STA $04           ; Write the lower position bytes.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Nonnegative high speed uses a zero extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Update high X with carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract vertical speed. A negative body speed increases Y.
02:D7AB  16   8   STA $07           ; Write the lower Y bytes.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Nonnegative high speed uses zero extension.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Update high Y with borrow.
02:D7C0   8   8   PLP               ; Restore entry flags.
```

### 02:D7C1

Return from position integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Resume the caller with its saved widths.
```

### 02:D96D

Resolve an individual death part.

```asm
; Source    M   X   Instruction       Interpretation
02:D96D   8   8   PHP
02:D96E   8   8   REP #$30          ; Use word A and indexes.
02:D970  16  16   TAX
02:D971  16  16   AND #$0080        ; Preserve bit seven of the input.
02:D974  16  16   STA $0004
02:D977  16  16   TXA
02:D978  16  16   AND #$0003        ; Select one of four entries using the low two bits.
02:D97B  16  16   STA $0002
02:D97E  16  16   LDA $0A
02:D980  16  16   AND #$00FF
02:D983  16  16   ASL A
02:D984  16  16   ASL A             ; Multiply the ID by four.
02:D985  16  16   CLC
02:D986  16  16   ADC $0002         ; Add the part number.
02:D989  16  16   TAX
02:D98A  16  16   SEP #$20
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000         ; Copy the owner priority over the scratch byte, replacing the earlier value two.
02:D991   8  16   JSL $04BE35       ; Advance the generator.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001         ; Retain the top two random bits.
02:D99A   8  16   LDA $06A69F,X     ; Read a long-indexed selector. Actor $2D uses $06:A753 through $06:A756.
02:D99E   8  16   BPL $02:D9A3      ; All four selectors are nonnegative here. Continue into the allocation path.
02:D9A0   8  16   PLP               ; A negative selector in another row would restore status here. The four selectors for $2D take the branch above.
```

### 02:D9A3

Prepare the effect subtype.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A3   8  16   ORA $0004         ; Combine the stored bit with the selector. The inputs zero through three keep this bit clear.
02:D9A6   8  16   BRA $02:D9C1      ; Enter the shared allocator.
```

### 02:D9C1

Populate a part in the same effect pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C1   8  16   SEP #$20
02:D9C3   8  16   REP #$10
02:D9C5   8  16   STA $0002         ; Save subtype.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Select effect $2B.
02:D9CD   8  16   JSL $02D859       ; Find the first free effect slot.
02:D9D1   8  16   BNE $02:DA18      ; Skip the write on failure.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Mark the slot active.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy the assembly.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy the resource byte.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Copy the priority.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Write the effect ID.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Store the selected subtype.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11           ; Combine random high bits with the actor attributes.
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Set X from the actor.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Set Y from the actor.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Publish the record pointer in scratch.
02:DA15   8  16   PLP               ; Restore status.
```

### 02:DA16

Signal a successful part request.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry.
02:DA17   8   8   RTL
```

### 02:DA18

Restore status after rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Return to byte widths for this actor.
```

### 02:DA19

Signal a failed part request.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry. The actor makes its remaining requests regardless.
02:DA1A   8   8   RTL
```

### 80:D9B1

Select the regular projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; A zero projectile gate chooses the normal loop.
80:D9B6   8   8   JSR $DC7B         ; Otherwise use the restricted path.
80:D9B9   8   8   BRA $80:D9BE      ; Resume before stage objects.
```

### 80:D9BB

Process projectiles before stage objects.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Call the $1318 pool first.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; A zero stage-object gate selects the normal path.
80:D9C3   8   8   JSR $DAC2         ; Call the other stage-object loop.
80:D9C6   8   8   BRA $80:D9CB      ; Rejoin the body selection.
```

### 80:D9C8

Select the body loop separately.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Process stage objects.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; A zero enemy gate selects the ordinary actor loop.
80:D9D0   8   8   JSR $DCE2         ; Otherwise use the restricted actor pass.
80:D9D3   8   8   BRA $80:D9D8      ; Rejoin after the actor call.
```

### 80:D9D5

Process bodies after their existing projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; On this path a mace sees owner changes from the previous body pass.
```

### 08:C81F

Release a retiring projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:C81F   8   8   JSL $02D933       ; Use the projectile cleanup service.
08:C823   8   8   RTS
```

### 02:D933

Clear a projectile's active and control words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active and primary.
02:D937  16   8   STZ $02           ; Clear action and next byte.
02:D939  16   8   STZ $0E           ; Clear the visibility pair.
02:D93B  16   8   STZ $2C           ; Clear another word at offset $2C.
02:D93D  16   8   SEP #$20          ; Return to byte A.
02:D93F   8   8   RTL
```

### 04:CB74

Check eligibility on each weapon-region scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and select word indexes. The actor supplies byte A.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Store only the low seven health bits.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero health bypasses this scan, including the normal delayed-defeat updates after a lethal subtraction.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Nonzero actor gate blocks the scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; The visibility byte must also be nonzero.
04:CB86   8  16   LDX #$10D8        ; Begin with the first weapon record.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Ignore inactive records.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Ignore a weapon with a nonzero gate.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Weapon $12 has its own actor-side test.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; A nonzero actor +$2F skips that weapon.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise join the overlap test.
```

### 04:CBA2

Test the first eligible overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; ID $0C ends this scan with zero.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 also ends it.
04:CBAA   8  16   JSL $04CC5C       ; Compare the two current descriptors.
04:CBAE   8  16   BCC $04:CBB3      ; A miss advances to the next record.
04:CBB0   8  16   JMP $CEDC         ; A hit immediately transfers to response selection.
```

### 04:CBB3

Advance through the nine weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add 64 bytes.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Use $1318 as the exclusive end.
04:CBBD  16  16   BCC $04:CB89      ; Loop with word indexes and normalize A at the target.
```

### 04:CBBF

Report no weapon result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF  16  16   SEP #$30          ; Restore byte registers on every path. Early exits can arrive with byte A.
04:CBC1   8   8   LDA #$00          ; Return zero.
04:CBC3   8   8   RTL
```

### 04:CC5C

Read the actor descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Use the current actor word at offset $20.
04:CC5F   8  16   BNE $04:CC64      ; A nonzero word continues to the weapon descriptor.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Clear carry on a missing descriptor.
04:CC63   8  16   RTL
```

### 04:CC64

Read the weapon descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Use offset $20 of the weapon in X.
04:CC67   8  16   BNE $04:CC6C      ; Continue only if both descriptors exist.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; A missing weapon descriptor also fails.
04:CC6B   8  16   RTL
```

### 04:CC6C

Prepare the two-region geometry.

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X
04:CC72  16  16   STA $0004         ; Cache weapon X.
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006         ; Cache weapon Y.
04:CC7B  16  16   LDA $05
04:CC7D  16  16   STA $000C         ; Cache actor X.
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E         ; Cache actor Y.
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X
04:CC8A   8  16   STA $0008         ; Cache weapon attributes.
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009         ; Cache actor attributes.
04:CC92   8  16   LDY $0020,X       ; Index the weapon descriptor in Y.
04:CC95   8  16   LDX $20           ; Index the actor descriptor in X.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Switch to scratch page zero.
04:CC9C   8  16   LDA $0002,X       ; Read the current actor half-width.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Add weapon half-width.
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Read actor half-height.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y       ; Add weapon half-height.
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21          ; Widen A and clear carry before applying signed offsets.
```

### 04:CCCE

Compare the actor's horizontal center to the weapon center.

```asm
; Source    M   X   Instruction       Interpretation
04:CCCE  16  16   LDA $0000,X       ; Read actor descriptor byte zero.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC      ; Skip sign extension if bit seven is clear.
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08           ; The word test reads the actor flags as its high byte.
04:CCDE  16  16   BVC $04:CCE4      ; Clear bit six keeps the signed offset. Otherwise negate it.
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add the adjusted offset to actor X.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04           ; Subtract weapon X.
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A           ; Subtract the previously oriented weapon offset.
04:CCEC  16  16   BPL $04:CCF4      ; A negative distance is negated.
04:CCEE  16  16   DEC $10
04:CCF0  16  16   EOR #$FFFF
04:CCF3  16  16   INC A
04:CCF4  16  16   STA $04
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Subtract magnitude from summed half-widths. Equality still carries.
04:CCFB  16  16   INC A
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00
04:CD08  16  16   BCC $04:CD5F      ; A horizontal miss skips the vertical test.
```

### 04:CD24

Compare vertical centers and return overlap in carry.

```asm
; Source    M   X   Instruction       Interpretation
04:CD24  16  16   LDA $0001,X       ; Read actor descriptor byte one.
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32      ; Extend a negative displacement.
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08
04:CD34  16  16   BPL $04:CD3A      ; Clear attribute bit seven keeps the original vertical displacement.
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E           ; Add the offset to actor Y.
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06           ; Subtract weapon Y.
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; Subtract oriented weapon offset.
04:CD43  16  16   BPL $04:CD4B      ; Skip negation for a nonnegative distance.
04:CD45  16  16   DEC $10
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Subtract magnitude from summed half-heights. Equality qualifies.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02
04:CD5F  16  16   SEP #$20          ; Narrow A without changing carry.
04:CD61   8  16   PLD               ; Restore actor D.
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; Return the comparison carry.
```

### 04:CEDC

Resolve the current response byte.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Record the weapon address.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Cache its ID as a word.
04:CEEC  16  16   LDA $28           ; Read the actor response selector.
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double it for a table of word displacements.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Read a row displacement relative to $06:E4A5.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon ID in bytes.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Save the weapon column for later reward selection.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Default to primary result one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read the row byte from the same base.
04:CF11   8  16   BPL $04:CF22      ; A nonnegative entry takes the direct damage path, including zero.
04:CF13   8  16   STX $0000
04:CF16   8  16   AND #$7F          ; A high-bit entry instead supplies an unscaled special-handler offset.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; For entry $80 use word zero, the reflection handler.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Join the impact calculation after special handling.
```

### 04:CFEC

Reflect when the current row supplies $80.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000
04:CFEF   8  16   LDA #$04          ; Load primary four.
04:CFF1   8  16   STA $0001,X       ; Write the weapon primary.
04:CFF4   8  16   STZ $0002,X       ; Clear the weapon action.
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; ID $12 skips the gate increment and notification.
04:CFFE   8  16   INC $0030,X       ; Otherwise increment the weapon's own gate.
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000
04:D007   8  16   STZ $0004         ; Return primary result zero.
04:D00A   8  16   INC $0005         ; Increment the secondary result.
04:D00D   8  16   RTS
```

### 04:CF22

Subtract normal damage.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27      ; A nonzero byte keeps primary result one.
04:CF24   8  16   STZ $0004         ; Zero only clears the primary result here. Further weapon side effects are possible.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32      ; Column $19 takes the notification path.
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38      ; Other than $19 and $1A skip it.
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the row byte from masked health.
04:CF40   8  16   BMI $04:CF5C      ; Negative remainder selects the lethal result.
04:CF42   8  16   BEQ $04:CF5C      ; So does zero.
04:CF44   8  16   STA $27           ; Save surviving health.
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Select weapon primary eight.
04:CF51   8  16   STZ $0002,X
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Increment the weapon gate.
04:CF5A   8  16   BRA $04:CF6A      ; Continue to column-specific processing.
```

### 04:CF5C

Produce the lethal result.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Clear health.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon primary six.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004         ; Set the primary return value to $FF.
04:CF68   8  16   BRA $04:CF9F      ; Join the health marker and impact tail.
```

### 04:CF89

Select a special actor state on nonlethal contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; Skip the default gate value if one is already present.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30           ; Otherwise use $10.
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Select primary ten. The actor next reaches $07:F23E through its primary table.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC               ; Store the actor page in the weapon.
04:CF9A  16  16   STA $0038,X
04:CF9D  16  16   SEP #$20          ; Return A to byte width.
```

### 04:CF7B

Read the continuation value for column four.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; Advance to the next byte.
04:CF7E   8  16   LDA $E4A5,Y
04:CF81   8  16   STA $33           ; Cache the byte as status.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Set the response gate to $44.
04:CF87   8  16   BRA $04:CF93      ; Select primary ten.
```

### 04:CF6A

Check nonlethal special columns.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; Column four reads an extra byte from the response row.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; Column $17 goes to the short-status path.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; Columns other than $0E join the normal high-bit marker.
04:CF79   8  16   BRA $04:CF89      ; Column $0E also uses the short status path.
```

### 04:CF9F

Mark ordinary hits and choose impact direction.

```asm
; Source    M   X   Instruction       Interpretation
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set the health high bit. Ordinary lethal contact leaves $80 until the next scan masks it.
04:CFA3   8  16   LDA #$00          ; Special handlers enter here after the health mark.
04:CFA5   8  16   STA $1F2D
04:CFA8   8  16   LDY $001A,X
04:CFAB   8  16   BEQ $04:CFB6      ; A stationary weapon uses a separate direction check.
04:CFAD   8  16   BPL $04:CFBF      ; Positive motion goes to result preservation.
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D
04:CFB4   8  16   BRA $04:CFBF      ; Negative motion joins it after setting bit six.
```

### 04:CFB6

Resolve a stationary hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05           ; Compare weapon X with actor X.
04:CFBB   8  16   BCC $04:CFBF      ; A weapon to the left keeps zero.
04:CFBD   8  16   BRA $04:CFAF      ; Otherwise select bit six.
```

### 04:CFBF

Preserve the result through impact positioning.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Save the primary result.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA               ; Save the secondary flag.
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Calculate the impact coordinates.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Write weapon impact X.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Write impact Y.
04:CFDB  16  16   SEP #$30          ; Restore byte registers.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A zero secondary flag skips setting V.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Return the primary result in A. $FF gives BMI at the actor's first scan.
04:CFE3   8   8   RTL
```

### 04:CB31

Gate body contact on health.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10
04:CB33   8  16   LDA $27           ; Read the current health byte.
04:CB35   8  16   BNE $04:CB3A      ; Continue if nonzero.
04:CB37   8  16   JMP $CBBF         ; Otherwise use the zero-result return.
```

### 04:CB3A

Check ordinary player eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; A zero visibility byte suppresses contact.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero $1F1D also suppresses it.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; One of two selectors can switch the contact slot.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; Use the ordinary player address.
04:CB50   8  16   JSL $04CC5C       ; Compare against the restored actor descriptor.
04:CB54   8  16   BCC $04:CB6F      ; No overlap returns zero.
04:CB56   8  16   JMP $CD6A         ; Otherwise enter the player-contact path.
```

### 04:CB59

Check alternate player eligibility.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; A zero active byte skips contact.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; A nonzero $0CF8 blocks the alternate player.
04:CB63   8  16   LDX #$0CC8        ; Use the alternate address.
04:CB66   8  16   JSL $04CC5C       ; Compare with the restored actor descriptor.
04:CB6A   8  16   BCC $04:CB6F      ; No overlap returns zero.
04:CB6C   8  16   JMP $CE8F         ; Otherwise enter alternate contact processing.
```

### 04:CB6F

Return without player contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indexes.
04:CB71   8   8   LDA #$00          ; Return zero.
04:CB73   8   8   RTL
```

### 04:D5E5

Choose a drop from the argument selected at removal.

```asm
; Source    M   X   Instruction       Interpretation
04:D5E5   8   8   ASL A
04:D5E6   8   8   ASL A
04:D5E7   8   8   ASL A             ; Multiply the byte argument by eight.
04:D5E8   8   8   DEC A             ; Back up once before the loop.
04:D5E9   8   8   TAX
04:D5EA   8   8   JSL $04BE35       ; Advance the shared generator for the initial byte.
04:D5EE   8   8   INX               ; Advance to the next weight.
04:D5EF   8   8   SEC
04:D5F0   8   8   SBC $B473,X       ; Subtract that weight.
04:D5F3   8   8   BCS $04:D5EE      ; Continue with the residue while no borrow occurs. The three observed rows each total 256.
04:D5F5   8   8   TXA
04:D5F6   8   8   AND #$07          ; Keep the low three bits of the selected index.
04:D5F8   8   8   ASL A             ; Double it.
04:D5F9   8   8   TAX
04:D5FA   8   8   JMP ($D5FD,X)     ; Dispatch the selected result through a program-bank word.
```

### 04:D625

Return without a drop.

```asm
; Source    M   X   Instruction       Interpretation
04:D625   8   8   RTL               ; Result zero needs no slot.
```

### 04:D616

Select item two with subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D616   8   8   LDA #$00
04:D618   8   8   BRA $04:D61C      ; Join the item-two allocator.
```

### 04:D61A

Select item two with subtype two.

```asm
; Source    M   X   Instruction       Interpretation
04:D61A   8   8   LDA #$02
04:D61C   8   8   JMP $D626         ; Enter the allocator with subtype in A.
```

### 04:D60D

Select item one with subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D60D   8   8   LDA #$00
04:D60F   8   8   BRA $04:D613      ; Join the item-one allocator.
```

### 04:D611

Select item one with subtype one.

```asm
; Source    M   X   Instruction       Interpretation
04:D611   8   8   LDA #$01
04:D613   8   8   JMP $D5BB         ; Enter the same allocator.
```

### 04:D626

Attempt an item-two drop.

```asm
; Source    M   X   Instruction       Interpretation
04:D626   8   8   REP #$10
04:D628   8  16   STA $0000         ; Save the subtype.
04:D62B   8  16   JSL $02D83F       ; Search the intermediate pool.
04:D62F   8  16   BNE $04:D64D      ; Failure returns without spawning.
04:D631   8  16   INC $0000,X       ; Activate the record.
04:D634   8  16   LDA #$02
04:D636   8  16   STA $000A,X       ; Store ID two.
04:D639   8  16   LDA $0000
04:D63C   8  16   STA $000B,X       ; Store the chosen subtype.
04:D63F   8  16   REP #$20
04:D641  16  16   LDA $05
04:D643  16  16   STA $0005,X       ; Copy X.
04:D646  16  16   LDA $08
04:D648  16  16   STA $0008,X       ; Copy Y.
04:D64B  16  16   SEP #$20
04:D64D   8  16   SEP #$10          ; Normalize indexes.
04:D64F   8   8   RTL
```

### 04:D5BB

Attempt an item-one drop.

```asm
; Source    M   X   Instruction       Interpretation
04:D5BB   8   8   REP #$10
04:D5BD   8  16   STA $0000         ; Keep the selected subtype.
04:D5C0   8  16   JSL $02D83F       ; Search the same intermediate pool.
04:D5C4   8  16   BNE $04:D5E2      ; Failure returns directly.
04:D5C6   8  16   INC $0000,X       ; Activate the record.
04:D5C9   8  16   LDA #$01
04:D5CB   8  16   STA $000A,X       ; Store ID one.
04:D5CE   8  16   LDA $0000
04:D5D1   8  16   STA $000B,X       ; Store the subtype.
04:D5D4   8  16   REP #$20
04:D5D6  16  16   LDA $05
04:D5D8  16  16   STA $0005,X       ; Copy X.
04:D5DB  16  16   LDA $08
04:D5DD  16  16   STA $0008,X       ; Copy Y.
04:D5E0  16  16   SEP #$20
04:D5E2   8  16   SEP #$10          ; Normalize indexes.
04:D5E4   8   8   RTL
```

### 02:D83F

Find an available intermediate record.

```asm
; Source    M   X   Instruction       Interpretation
02:D83F   8  16   REP #$30
02:D841  16  16   LDX #$1518        ; Start at $1518.
02:D844  16  16   LDA $0000,X
02:D847  16  16   BEQ $02:D8C1      ; Jump to the common Z-set return when the leading word is clear.
02:D849  16  16   TXA
02:D84A  16  16   CLC
02:D84B  16  16   ADC #$0030        ; Advance by 48 bytes.
02:D84E  16  16   TAX
02:D84F  16  16   CPX #$1818        ; Stop before $1818. This is a sixteen-slot pool.
02:D852  16  16   BCC $02:D844
02:D854  16  16   SEP #$20
02:D856   8  16   LDA #$01          ; Return one if full.
02:D858   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X3-HammaHamma.md`
- `XSharp.Enemies.X3/Enemies/Functional/HammaHamma.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HammaHammaMace.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HammaHammaLink.cs`
- `XSharp.Tests/X3HammaHammaReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Module.cs`
- `XSharp.Enemies.X3/Assets/Enemies/HammaHamma.json`
- `XSharp.Enemies.Common/ContentEnemyRegistration.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`

## Open questions

- HammaHamma.Data supplies the placement origin and derives ScriptedEntrance from subtype bit zero. ContentEnemyRegistration.Create uses that object in place of the default object carrying Subtype. The reviewed controller has no distinct subtype-two countdown, patch-six call or local range exemption. Its OnBroke flags maces and delegates to the base handler.
- The scripted controller uses a local timer, floor probes and actor flags. Its entrance code does not issue the native player requests, camera target writes or shake request. The in-memory entrance fixture sets Camera.NoConstraints. This comparison applies to the reviewed actor and fixture. Separate world controllers may also act on the camera or player.
- All counts refer to admitted dispatches. Continuous operation assumes no additional state writers. The special defeat duration can change if the defeat branch is reentered. Live collision, stage entry, effect availability, competing requests, final camera position and presentation remain unmeasured.
- The first hold test at $07:F5AA branches to $F5CC on a miss, leaving zero in the counter. The next eligible decrement wraps to $FF. Only an actual allocation refusal uses the one-count retry at $F5C8. In HammaHamma.UpdateController the LaunchFirst branch sets wait to one for either case. The normal extension can finish earlier than this timer, so a naturally delayed first hold remains unproven.
- During subtype-two defeat the native owner keeps primary two until patch six. A still-attached mace checks the owner state bytes. The managed OnBroke sets OwnerDefeated without a subtype-specific delay. The overlap of a live throw with this alternate defeat requires a runtime trace.
- The ordinary $E6 request can drive the player toward X 1312 if the pending-action gate accepts it. The alternate slot receives a separate action and target. Its later consumption, the effects of interruptions and the full camera adjustment are outside the verified sequence.
- In X3HammaHammaReviewTests.cs, HammaHammaDiagonalVelocityIsLatchedAndSecondLaunchWaitsForExtension expects the second mace after one extra body update when the first finishes late. HammaHammaWaitsForTheNextCounterWrapIfTheSecondMaceIsStillExtending exercises the wrap for the other timer. These are fixture expectations read from source, without executing the tests.
- The four affected cells were independently resolved through package 06 foreground layout, scenes, blocks and collision metadata. At the placed origin they are on row 2224 from X 4448 through 4496 in 16-pixel steps. The calculation assumes the actor still has that origin and the cells have not already changed. It does not infer the final rendered scene.
- The table interpretations at $06:C3B9 through $06:C458 and the common actor defaults use DBR $06 as in the reviewed X3 actor path. The event stream and patch routines explicitly switch DBR to $3C and $05 respectively. Bank $80 is the high mirror of bank zero for the cited program addresses.
- The two local weapon regions depend on post-action state and weapon order. For an unflipped Y axis and a centered projectile with half-extents 4,4, a center 24 pixels above the actor is outside the main vertical reach of 20. At the extra region's X center it is inside the second region. This is a geometry check only. ContentEnemy.OnTakeDamage implements FrontalShield by comparing attacker and actor X, with no equivalent second descriptor test in HammaHamma.
- Weapon response examples assume DBR $06 and an eligible first overlap. The special $80 handler is confirmed. A zero byte still runs downstream logic. No claim is made that every column reaches this actor, especially IDs that terminate the scan early.
- The drop weights count byte inputs to the selector, without an assumption that the generator samples them uniformly. Reward creation can fail independently of effect availability.
