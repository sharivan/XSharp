# X3 — Intro actor $62 and its $1C projectiles in the $F8D8 pool

On X3 USA the projectile directory resolves $1C through $80:F910 and $80:F9C5 to $08:D4A2. This pool has no placement family. The two verified creators belong to type 3 actor $62. Intro event 37 places subtype 0 at (4400,1696). It emits argument $80 and places the projectile address in the fixed scene slot, which independently tests overlap and requests removal. Intro item event 77, type 0 ID $16 at (6128,679), can create subtype 1 of actor $62. Its attacks launch arguments 0 and 1 toward the player. The three arguments select different movement and contact paths. A different hit check and an eight-tick firing cadence distinguish the repeated shots from the initial single shot.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$00 | 1 | Activation byte. A free record requires a zero word at +$00. The parent writes 1, so the alternate pass skips full execution. | `80:DC61`, `80:DC87`, `02:D8E3`, `08:B8BB`, `08:BBCA` |
| Projectile D | +$01 | 1 | Lifecycle byte. Mode 0 initializes, 2 dispatches, 4 releases. Entries 6, 8 and $0A repeat the mode 2 target. | `08:D4A2`, `08:D4B5`, `08:D50C`, `08:D530`, `03:AA81`, `02:D935` |
| Projectile D | +$02 | 1 | Even action offset 0 for direct player overlap, 2 for generic contact and 4 for the horizontal scene projectile. | `08:D4D2`, `08:D4D8`, `08:D4F0` |
| Projectile D | +$04 | 3 | X in 1/256 pixel units. Both creators set the integer word at +$05 and leave the low fractional byte. | `08:B8F9`, `08:BBF7`, `08:D4FD`, `08:D526` |
| Projectile D | +$07 | 3 | Y in 1/256 pixel units. Starts four integer pixels below the parent. The scene variant never integrates Y locally. | `08:B902`, `08:BC00`, `08:D51C`, `08:D526` |
| Projectile D | +$0A | 1 | Local hostile projectile ID $1C. The same value in a player weapon or small effect slot does not select this directory. | `08:B8C5`, `08:BBD5`, `80:DCB9` |
| Projectile D | +$0B | 1 | Argument. Low nibble selects sequence 9 plus nibble. Bit 7 forces the scene movement path. For a clear bit 7 the full byte is doubled into +$02. | `08:B8C0`, `08:BBD0`, `08:D4BB`, `08:D4CD`, `08:D4E1` |
| Projectile D | +$0E | 1 | Prior submission status. The slot loop removes only bit 7. Zero after movement schedules cleanup. Fresh visibility is computed at the end of a continuing path. | `80:DCB7`, `08:D52A`, `08:D52C`, `08:D537` |
| Projectile D | +$11 | 1 | Inherited current or cached parent attribute byte, incremented by two on initialization. | `08:B8CA`, `08:BBDA`, `08:D4CB` |
| Projectile D | +$1A | 2 | Signed VX added to X. The aimed variants store a quadrupled direction component. The scene override is -$0800. | `08:BC10`, `08:BC16`, `08:D4E8`, `08:D526` |
| Projectile D | +$1C | 2 | Signed VY subtracted from Y during two-axis movement. No vertical component is required on the scene path. | `08:BC19`, `08:BC1F`, `08:D4FD`, `08:D51C` |
| Projectile D | +$20 | 2 | Collision descriptor pointer $D4C7 in DB $06. Signed offsets zero, half-extents 8 and 8. | `08:D4DC`, `08:D4DF`, `08:D504`, `03:AA73` |
| Projectile D | +$26 | 1 | Raw contact amount 2 read by the common damage service before its player-dependent adjustments. | `08:D4B9`, `04:CD6E`, `04:CD7C` |
| Projectile D | +$27 | 1 | Generic contact eligibility byte. A zero value immediately bypasses the argument 1 check. No demonstrated assignment in this projectile lifecycle. | `04:CB33`, `04:CB35`, `04:CB37` |
| Projectile D | +$28 | 1 | Allocator default 3. Distinct from the preceding eligibility byte. | `02:D8FC` |
| Actor $62 | +$0B | 1 | Subtype zero for Intro event 37. The owner from Intro event 77 requests a second instance with subtype 1. | `03:BD33`, `08:B7CC`, `08:B7FF` |
| Actor $62 | +$02 | 1 | Even offset into the table for the selected parent subtype. Placed action $0A emits the scene projectile. Linked action 6 runs the attack table. | `08:B803`, `08:B814`, `08:B894`, `08:B9D1`, `08:BBAB` |
| Actor $62 | +$03 | 1 | Linked attack step. The random start byte is used directly as an even displacement. | `08:B9CD`, `08:B9E4`, `08:BA91`, `08:BADB`, `08:BBAD` |
| Actor $62 | +$0F | 1 | Sequence flags on the placed path. Bit 6 gates allocation, bit 7 gates progression separately. | `08:B8B1`, `08:B8B3`, `08:B907`, `08:B909` |
| Actor $62 | +$34 | 1 | Parent countdown reused across delays and the eight-update shot cadence. | `08:B854`, `08:B888`, `08:BA4B`, `08:BA71`, `08:BA95`, `08:BAA9`, `08:BAB3`, `08:BAC6` |
| Actor $62 | +$35 | 1 | Burst counter starts at eight. Only seven nonzero post-decrement values generate attempts. | `08:BA99`, `08:BAB7`, `08:BAB9`, `08:BAE3` |
| Actor $62 | +$38 | 1 | Cached parent attributes for aimed shots. The facing offset instead tests the live +$11 bit 6. | `08:B7EB`, `08:BBD8`, `08:BBEC` |
| Scene D = $0CC8 | +$0A | 1 | Fixed-slot type 1 selects the controller at $03:A822. | `08:B8DC`, `00:DA44`, `00:DA48` |
| Scene D = $0CC8 | +$0C | 2 | Projectile slot address at $0CD4. The scene reads it as a 16-bit X index before testing overlap and requesting mode 4. | `08:B8EA`, `03:AA71`, `03:AA73`, `03:AA81` |
| Scene D = $0CC8 | +$1E | 2 | Emitting actor address at $0CE6. Used while preparing the later small effect. | `08:B8F0`, `03:AAC6`, `03:AAC8` |
| Scene D = $0CC8 | +$3C | 1 | Post-overlap delay set to 120 before the optional small effect request. | `03:AA9A`, `03:AAA9` |
| Intro item owner | +$27 | 2 | Address of the linked subtype 1 parent, written only on success. | `03:BD27`, `03:BD4C` |
| Bank $06 | $E18E | 128 | Thirty-two direction records. Each contains a horizontal then a vertical signed word, both shifted left twice when constructing a shot. | `08:BC0A`, `08:BC10`, `08:BC19` |
| Bank $08 | $BA01 | 16 | Attack-start byte table indexed by a four-bit draw. Each of 0, 8, $0E and $12 occurs four times. | `08:B9C6`, `08:B9C9`, `08:B9CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal dispatch with coordinate backup. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Alternate dispatch for negative headers. |
| `80:F910` | `C5 F9` | `80` | `80:F9C5` | `80:DCBD` | Projectile ID $1C selects $F8D8 plus twice $1C. |
| `80:F9C6` | `A2 D4 08` | encoded | `08:D4A2` | `80:F9C5` | Three-byte long operand in the assigned veneer. |
| `80:FAF3` | `F1 FC` | `80` | `80:FCF1` | `80:DD24` | Actor $62 selects $FA2F plus twice $62 in a distinct table. |
| `80:FCF2` | `B1 B7 08` | encoded | `08:B7B1` | `80:FCF1` | Caller actor bridge. |
| `08:B7B6` | `C2 B7` | `08` | `08:B7C2` | `08:B7B3` | Parent initialization. |
| `08:B7B8` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Active parent subtype selection. |
| `08:BA7A` | `BD BB` | `08` | `08:BBBD` | `08:BA79` | Attempt a repeated shot during descent. |
| `08:BA87` | `B7 BB` | `08` | `08:BBB7` | `08:BA86` | Attempt a direct-contact shot. |
| `08:BAC9` | `BD BB` | `08` | `08:BBBD` | `08:BAC8` | Attempt a repeated shot from the timed burst. |
| `08:B9D8` | `68 BB` | `08` | `08:BB68` | `08:B9D7` | Check whether to skip the current firing step. |
| `08:BA60` | `99 BB` | `08` | `08:BB99` | `08:BA5F` | Clamp the parent vertical speed. |
| `03:BCC3` | `21 BD` | `03` | `03:BD21` | `03:BCC2` | Intro item creates actor subtype 1. |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA48` | Fixed type 1 routes through a separate near bridge. |
| `03:A829` | `02 AA` | `03` | `03:AA02` | `03:A824` | Fixed mode 2 selected by the placed actor. |
| `03:AA07` | `29 AA` | `03` | `03:AA29` | `03:AA04` | Initialize the overlap proxy. |
| `03:AA09` | `6F AA` | `03` | `03:AA6F` | `03:AA04` | Poll against the projectile by its saved address. |
| `04:D063` | `6A CD` | `04` | `04:CD6A` | `04:D062` | Direct player response bypasses the initial +$27 test. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Return zero on missing eligibility. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Generic player response on contact. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Alternate fixed-slot response. |
| `08:D4A7` | `B3 D4` | `08` | `08:D4B3` | `08:D4A4` | Initialize the projectile at byte offset $00. |
| `08:D4A9` | `F0 D4` | `08` | `08:D4F0` | `08:D4A4` | Select motion at byte offset $02. |
| `08:D4AB` | `3B D5` | `08` | `08:D53B` | `08:D4A4` | Free the slot at byte offset $04. |
| `08:D4AD` | `F0 D4` | `08` | `08:D4F0` | `08:D4A4` | Alias motion at byte offset $06. |
| `08:D4AF` | `F0 D4` | `08` | `08:D4F0` | `08:D4A4` | Alias motion at byte offset $08. |
| `08:D4B1` | `F0 D4` | `08` | `08:D4F0` | `08:D4A4` | Alias motion at byte offset $0A. |
| `08:D4F5` | `FB D4` | `08` | `08:D4FB` | `08:D4F2` | Integrate and check player directly at byte offset $00. |
| `08:D4F7` | `1C D5` | `08` | `08:D51C` | `08:D4F2` | Integrate and request generic contact at byte offset $02. |
| `08:D4F9` | `26 D5` | `08` | `08:D526` | `08:D4F2` | Move only on X at byte offset $04. |
| `08:B819` | `2D B8` | `08` | `08:B82D` | `08:B805` | Set scene coordinates at byte offset $00. |
| `08:B81B` | `5E B8` | `08` | `08:B85E` | `08:B805` | Wait 120 updates at byte offset $02. |
| `08:B81D` | `6A B8` | `08` | `08:B86A` | `08:B805` | Request a scene step at byte offset $04. |
| `08:B81F` | `7B B8` | `08` | `08:B87B` | `08:B805` | Wait for the shared flag at byte offset $06. |
| `08:B821` | `8E B8` | `08` | `08:B88E` | `08:B805` | Wait 60 updates at byte offset $08. |
| `08:B823` | `AD B8` | `08` | `08:B8AD` | `08:B805` | Attempt the linked scene projectile at byte offset $0A. |
| `08:B977` | `7F B9` | `08` | `08:B97F` | `08:B816` | Prepare entry at byte offset $00. |
| `08:B979` | `97 B9` | `08` | `08:B997` | `08:B816` | Advance until grounded at byte offset $02. |
| `08:B97B` | `B7 B9` | `08` | `08:B9B7` | `08:B816` | Select attack at byte offset $04. |
| `08:B97D` | `D7 B9` | `08` | `08:B9D7` | `08:B816` | Execute chosen step at byte offset $06. |
| `08:B9E9` | `11 BA` | `08` | `08:BA11` | `08:B9E6` | Initialize jump at byte offset $00. |
| `08:B9EB` | `2D BA` | `08` | `08:BA2D` | `08:B9E6` | Wait for marker at byte offset $02. |
| `08:B9ED` | `3D BA` | `08` | `08:BA3D` | `08:B9E6` | Detect descent at byte offset $04. |
| `08:B9EF` | `57 BA` | `08` | `08:BA57` | `08:B9E6` | Fire until landing at byte offset $06. |
| `08:B9F1` | `86 BA` | `08` | `08:BA86` | `08:B9E6` | Attempt the single shot at byte offset $08. |
| `08:B9F3` | `9F BA` | `08` | `08:BA9F` | `08:B9E6` | Wait for burst at byte offset $0A. |
| `08:B9F5` | `B3 BA` | `08` | `08:BAB3` | `08:B9E6` | Process delayed burst at byte offset $0C. |
| `08:B9F7` | `D3 BA` | `08` | `08:BAD3` | `08:B9E6` | Arm immediate burst at byte offset $0E. |
| `08:B9F9` | `B3 BA` | `08` | `08:BAB3` | `08:B9E6` | Process immediate burst at byte offset $10. |
| `08:B9FB` | `E9 BA` | `08` | `08:BAE9` | `08:B9E6` | Choose jump by distance at byte offset $12. |
| `08:B9FD` | `2D BA` | `08` | `08:BA2D` | `08:B9E6` | Wait for jump marker at byte offset $14. |
| `08:B9FF` | `46 BB` | `08` | `08:BB46` | `08:B9E6` | Finish nonfiring jump at byte offset $16. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Check visibility and submit. |
| `08:D4C3` | `67 B9 04` | encoded | `04:B967` | `08:D4C2` | Set the sequence selected in A. |
| `08:D4ED` | `36 D6 02` | encoded | `02:D636` | `08:D4EC` | Check visibility and submit. |
| `08:D4FE` | `8E D7 02` | encoded | `02:D78E` | `08:D4FD` | Apply both velocity components. |
| `08:D505` | `5C CC 04` | encoded | `04:CC5C` | `08:D504` | Test collision and return carry. |
| `08:D50F` | `62 D0 04` | encoded | `04:D062` | `08:D50E` | Enter the direct player hit response. |
| `08:D515` | `67 B9 04` | encoded | `04:B967` | `08:D514` | Set the sequence selected in A. |
| `08:D519` | `36 D6 02` | encoded | `02:D636` | `08:D518` | Check visibility and submit. |
| `08:D51D` | `8E D7 02` | encoded | `02:D78E` | `08:D51C` | Apply both velocity components. |
| `08:D521` | `31 CB 04` | encoded | `04:CB31` | `08:D520` | Apply the generic contact gates. |
| `08:D527` | `F3 D7 02` | encoded | `02:D7F3` | `08:D526` | Advance horizontal position only. |
| `08:D534` | `4A B9 04` | encoded | `04:B94A` | `08:D533` | Advance the current sequence. |
| `08:D538` | `36 D6 02` | encoded | `02:D636` | `08:D537` | Check visibility and submit. |
| `08:D53C` | `33 D9 02` | encoded | `02:D933` | `08:D53B` | Free the projectile record. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Test collision and return carry. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test collision and return carry. |
| `08:B7C3` | `5C E1 02` | encoded | `02:E15C` | `08:B7C2` | Read actor profile defaults. |
| `08:B7D8` | `4B D2 04` | encoded | `04:D24B` | `08:B7D7` | Run the placed setup with A = $1140. |
| `08:B7FC` | `67 B9 04` | encoded | `04:B967` | `08:B7FB` | Set the sequence selected in A. |
| `08:B809` | `64 DF 02` | encoded | `02:DF64` | `08:B808` | Process the shared damage timer. |
| `08:B85B` | `36 D6 02` | encoded | `02:D636` | `08:B85A` | Check visibility and submit. |
| `08:B867` | `36 D6 02` | encoded | `02:D636` | `08:B866` | Check visibility and submit. |
| `08:B874` | `B1 FC 02` | encoded | `02:FCB1` | `08:B873` | Request a scene step. |
| `08:B878` | `36 D6 02` | encoded | `02:D636` | `08:B877` | Check visibility and submit. |
| `08:B88B` | `36 D6 02` | encoded | `02:D636` | `08:B88A` | Check visibility and submit. |
| `08:B8A6` | `67 B9 04` | encoded | `04:B967` | `08:B8A5` | Set the sequence selected in A. |
| `08:B8AA` | `36 D6 02` | encoded | `02:D636` | `08:B8A9` | Check visibility and submit. |
| `08:B8AE` | `4A B9 04` | encoded | `04:B94A` | `08:B8AD` | Advance the current sequence. |
| `08:B8B6` | `DE D8 02` | encoded | `02:D8DE` | `08:B8B5` | Allocate in the eight-slot hostile projectile pool. |
| `08:B912` | `67 B9 04` | encoded | `04:B967` | `08:B911` | Set the sequence selected in A. |
| `08:B916` | `36 D6 02` | encoded | `02:D636` | `08:B915` | Check visibility and submit. |
| `03:BCB7` | `4A B9 04` | encoded | `04:B94A` | `03:BCB6` | Advance the current sequence. |
| `03:BCBB` | `36 D6 02` | encoded | `02:D636` | `03:BCBA` | Check visibility and submit. |
| `03:BD24` | `A7 D8 02` | encoded | `02:D8A7` | `03:BD23` | Allocate in the type 3 actor pool. |
| `08:B980` | `4A B9 04` | encoded | `04:B94A` | `08:B97F` | Advance the current sequence. |
| `08:B994` | `36 D6 02` | encoded | `02:D636` | `08:B993` | Check visibility and submit. |
| `08:B998` | `F8 D6 02` | encoded | `02:D6F8` | `08:B997` | Apply acceleration before integration. |
| `08:B99C` | `F7 C0 04` | encoded | `04:C0F7` | `08:B99B` | Resolve terrain contact. |
| `08:B9AC` | `67 B9 04` | encoded | `04:B967` | `08:B9AB` | Set the sequence selected in A. |
| `08:B9B0` | `30 D1 04` | encoded | `04:D130` | `08:B9AF` | Called on the linked actor ground-contact path. |
| `08:B9B4` | `36 D6 02` | encoded | `02:D636` | `08:B9B3` | Check visibility and submit. |
| `08:B9BB` | `3F E1 02` | encoded | `02:E13F` | `08:B9BA` | Update facing relative to player X. |
| `08:B9C3` | `35 BE 04` | encoded | `04:BE35` | `08:B9C2` | Draw a byte for the attack choice. |
| `08:B9D4` | `36 D6 02` | encoded | `02:D636` | `08:B9D3` | Check visibility and submit. |
| `08:B9DD` | `36 D6 02` | encoded | `02:D636` | `08:B9DC` | Check visibility and submit. |
| `08:B9E1` | `3F E1 02` | encoded | `02:E13F` | `08:B9E0` | Update facing relative to player X. |
| `08:BA14` | `67 B9 04` | encoded | `04:B967` | `08:BA13` | Set the sequence selected in A. |
| `08:BA2A` | `36 D6 02` | encoded | `02:D636` | `08:BA29` | Check visibility and submit. |
| `08:BA2E` | `4A B9 04` | encoded | `04:B94A` | `08:BA2D` | Advance the current sequence. |
| `08:BA3A` | `36 D6 02` | encoded | `02:D636` | `08:BA39` | Check visibility and submit. |
| `08:BA3E` | `F8 D6 02` | encoded | `02:D6F8` | `08:BA3D` | Apply acceleration before integration. |
| `08:BA42` | `F7 C0 04` | encoded | `04:C0F7` | `08:BA41` | Resolve terrain contact. |
| `08:BA54` | `36 D6 02` | encoded | `02:D636` | `08:BA53` | Check visibility and submit. |
| `08:BA58` | `F8 D6 02` | encoded | `02:D6F8` | `08:BA57` | Apply acceleration before integration. |
| `08:BA5C` | `F7 C0 04` | encoded | `04:C0F7` | `08:BA5B` | Resolve terrain contact. |
| `08:BA6B` | `67 B9 04` | encoded | `04:B967` | `08:BA6A` | Set the sequence selected in A. |
| `08:BA7F` | `67 B9 04` | encoded | `04:B967` | `08:BA7E` | Set the sequence selected in A. |
| `08:BA83` | `36 D6 02` | encoded | `02:D636` | `08:BA82` | Check visibility and submit. |
| `08:BA8C` | `67 B9 04` | encoded | `04:B967` | `08:BA8B` | Set the sequence selected in A. |
| `08:BA9C` | `36 D6 02` | encoded | `02:D636` | `08:BA9B` | Check visibility and submit. |
| `08:BAAC` | `4A B9 04` | encoded | `04:B94A` | `08:BAAB` | Advance the current sequence. |
| `08:BAB0` | `36 D6 02` | encoded | `02:D636` | `08:BAAF` | Check visibility and submit. |
| `08:BABE` | `67 B9 04` | encoded | `04:B967` | `08:BABD` | Set the sequence selected in A. |
| `08:BACC` | `4A B9 04` | encoded | `04:B94A` | `08:BACB` | Advance the current sequence. |
| `08:BAD0` | `36 D6 02` | encoded | `02:D636` | `08:BACF` | Check visibility and submit. |
| `08:BAD6` | `67 B9 04` | encoded | `04:B967` | `08:BAD5` | Set the sequence selected in A. |
| `08:BAE6` | `36 D6 02` | encoded | `02:D636` | `08:BAE5` | Check visibility and submit. |
| `08:BBB4` | `36 D6 02` | encoded | `02:D636` | `08:BBB3` | Check visibility and submit. |
| `08:BBC5` | `DE D8 02` | encoded | `02:D8DE` | `08:BBC4` | Allocate in the eight-slot hostile projectile pool. |
| `08:BC06` | `08 D3 04` | encoded | `04:D308` | `08:BC05` | Compute direction from this actor to the player. |
| `08:BB20` | `F8 D6 02` | encoded | `02:D6F8` | `08:BB1F` | Apply acceleration before integration. |
| `08:BB24` | `F7 C0 04` | encoded | `04:C0F7` | `08:BB23` | Resolve terrain contact. |
| `08:BB33` | `67 B9 04` | encoded | `04:B967` | `08:BB32` | Set the sequence selected in A. |
| `08:BB37` | `36 D6 02` | encoded | `02:D636` | `08:BB36` | Check visibility and submit. |
| `08:BB47` | `F8 D6 02` | encoded | `02:D6F8` | `08:BB46` | Apply acceleration before integration. |
| `08:BB4B` | `F7 C0 04` | encoded | `04:C0F7` | `08:BB4A` | Resolve terrain contact. |
| `08:BB5E` | `67 B9 04` | encoded | `04:B967` | `08:BB5D` | Set the sequence selected in A. |
| `08:BB65` | `36 D6 02` | encoded | `02:D636` | `08:BB64` | Check visibility and submit. |
| `08:BB6C` | `74 CB 04` | encoded | `04:CB74` | `08:BB6B` | Check weapon contact against the actor. |
| `08:BB74` | `31 CB 04` | encoded | `04:CB31` | `08:BB73` | Apply the generic contact gates. |
| `08:BB7C` | `00 80 01` | encoded | `01:8000` | `08:BB7B` | Issue a control request. |
| `00:DA7B` | `22 A8 03` | encoded | `03:A822` | `00:DA7A` | Enter the fixed scene controller. |
| `03:AA6C` | `67 B9 04` | encoded | `04:B967` | `03:AA6B` | Set the sequence selected in A. |
| `03:AA74` | `5C CC 04` | encoded | `04:CC5C` | `03:AA73` | Test collision and return carry. |
| `03:AA7C` | `2B 80 01` | encoded | `01:802B` | `03:AA7B` | Issue a control request. |
| `03:AA85` | `81 8E 04` | encoded | `04:8E81` | `03:AA84` | Clear the player transition fields, leaving byte indexes. |
| `03:AA89` | `D0 B6 04` | encoded | `04:B6D0` | `03:AA88` | Run the player state service while restoring status. |
| `03:AAA2` | `67 B9 04` | encoded | `04:B967` | `03:AAA1` | Set the sequence selected in A. |
| `03:AAAA` | `59 D8 02` | encoded | `02:D859` | `03:AAA9` | Request an independent small effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Walk the eight hostile projectile slots in the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Select M8/X8 before each header test.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Ignore empty slots.
80:DC65   8   8   JSR $DCA9         ; Save integer coordinates and dispatch an active record.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A change in $1F26 can switch scan tails.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance by $40.
80:DC73  16   8   CMP #$1518        ; Stop before $1518.
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Gate the alternate scan by the sign of the activation byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Zero skips the slot.
80:DC87   8   8   BPL $80:DC8E      ; Positive headers skip the controller. Both creators examined here increment an initially zero byte.
80:DC89   8   8   JSR $DCB3         ; A negative header bypasses the position snapshot.
80:DC8C   8   8   BRA $80:DC96      ; Join the alternate advance.
```

### 80:DC8E

Resubmit an eligible positive header without integrating.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip when bit 7 is clear.
80:DC92   8   8   JSL $02D636       ; Only refresh visibility and submission.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Rejoin the ordinary scan if the gate clears.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Same eight-slot limit.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Resolve the projectile ID in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save integer X at +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save integer Y at +$24.
80:DCB3  16   8   SEP #$20          ; Both passes now use M8/X8.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the prior bit 7 and preserve the low visibility bits.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; ID $1C becomes byte offset $38.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read the word at $F8D8 + $38.
```

### 80:F9C5

Cross into the projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9C5   8   8   JSL $08D4A2       ; The JSL operand supplies all three bytes of $08:D4A2.
80:F9C9   8   8   RTS               ; Return to the scan after the controller RTL or a terminal long jump.
```

### 08:D4A2

Dispatch on the primary mode, already an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
08:D4A2   8   8   LDX $01           ; D selects the projectile. Both registers are eight bits wide.
08:D4A4   8   8   JMP ($D4A7,X)     ; Six words follow. Modes 6, 8 and $0A reuse the same action dispatcher as mode 2.
```

### 08:D4B3

Initialize the contact value, sequence and movement selector.

```asm
; Source    M   X   Instruction       Interpretation
08:D4B3   8   8   LDA #$02
08:D4B5   8   8   STA $01           ; Select primary mode 2.
08:D4B7   8   8   LDA #$02
08:D4B9   8   8   STA $26           ; Assign a raw contact value of 2. No corresponding write to +$27 occurs.
08:D4BB   8   8   LDA $0B
08:D4BD   8   8   AND #$0F          ; Only the low nibble contributes to the sequence selector.
08:D4BF   8   8   CLC
08:D4C0   8   8   ADC #$09
08:D4C2   8   8   JSL $04B967       ; The verified arguments $00 and $80 use 9, while $01 uses 10.
08:D4C6   8   8   LDA $11
08:D4C8   8   8   CLC
08:D4C9   8   8   ADC #$02
08:D4CB   8   8   STA $11           ; Add two to the inherited attribute byte.
08:D4CD   8   8   LDA $0B
08:D4CF   8   8   BMI $08:D4D6      ; Bit 7 selects the scene path.
08:D4D1   8   8   ASL A             ; For nonnegative values double the full argument, not its masked nibble.
08:D4D2   8   8   STA $02
08:D4D4   8   8   BRA $08:D4DA      ; Join common collision setup.
```

### 08:D4D6

Force action 4 for the scene projectile and install the common contact box.

```asm
; Source    M   X   Instruction       Interpretation
08:D4D6   8   8   LDA #$04
08:D4D8   8   8   STA $02           ; A negative argument always selects X-only motion.
08:D4DA   8   8   REP #$20
08:D4DC  16   8   LDA #$D4C7
08:D4DF  16   8   STA $20           ; Store the word $D4C7. DB $06 resolves centered half-extents of 8 pixels in both axes.
08:D4E1  16   8   LDA $0A           ; This is a word spanning ID and argument. Its sign comes from +$0B bit 7.
08:D4E3  16   8   BPL $08:D4EA      ; Ordinary shots retain the velocity pair written by the creator.
08:D4E5  16   8   LDA #$F800
08:D4E8  16   8   STA $1A           ; A negative argument sets VX to -$0800, or eight pixels left per tick. VY is unused by action 4.
08:D4EA  16   8   SEP #$20
08:D4EC   8   8   JML $02D636       ; Submit once without integrating.
```

### 08:D4F0

Use the secondary byte to choose one of three update paths.

```asm
; Source    M   X   Instruction       Interpretation
08:D4F0   8   8   LDX $02           ; Use the action directly, without a second multiplication.
08:D4F2   8   8   JMP ($D4F5,X)     ; Table at $08:D4F5. Offsets 0, 2 and 4 are supported by the verified creators.
```

### 08:D4FB

Argument 0 integrates both axes and checks the player directly.

```asm
; Source    M   X   Instruction       Interpretation
08:D4FB   8   8   REP #$10          ; Widen indexes for the fixed player address.
08:D4FD   8  16   JSL $02D78E       ; Integrate VX and VY in 1/256 pixel units. The shared helper restores P.
08:D501   8  16   LDX #$09D8        ; Target the player at $09D8 without first entering the generic +$27 gate.
08:D504   8  16   JSL $04CC5C       ; $04:CC5C returns carry for box overlap, preserving X16 and returning M8.
08:D508   8  16   BCC $08:D52A      ; A miss reaches the common visibility test with X16.
08:D50A   8  16   LDA #$04
08:D50C   8  16   STA $01           ; A hit schedules removal before the player response.
08:D50E   8  16   JSL $04D062       ; $04:D062 jumps to $04:CD6A. The response uses +$26 and returns M8/X8.
```

### 08:D512

Submit one final state on direct contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D512   8   8   LDA #$08
08:D514   8   8   JSL $04B967       ; Select 8 on contact, independently of the initial selector.
08:D518   8   8   JML $02D636       ; Submit immediately. Primary mode 4 frees the slot on its next controller dispatch.
```

### 08:D51C

Argument 1 integrates both axes and requests the generic contact check.

```asm
; Source    M   X   Instruction       Interpretation
08:D51C   8   8   JSL $02D78E       ; The same velocity integrator runs first.
08:D520   8   8   JSL $04CB31       ; The shared service can reject the call before overlap. Its result is not used to set mode 4 here.
08:D524   8   8   BRA $08:D52A      ; Continue to the common visibility test regardless of contact result.
```

### 08:D526

Argument $80 moves left without a local player check.

```asm
; Source    M   X   Instruction       Interpretation
08:D526   8   8   JSL $02D7F3       ; The X-only integrator adds +$1A to +$04 through +$06 and leaves Y unchanged. The fixed scene controller handles its own overlap.
```

### 08:D52A

Use the previous visibility state before refreshing submission.

```asm
; Source    M   X   Instruction       Interpretation
08:D52A   8   8   LDA $0E           ; A miss from action 0 arrives X16. The other two actions arrive X8. The byte load is the same on all paths.
08:D52C   8   8   BNE $08:D533      ; A nonzero byte permits sequence advance and a new visibility check.
08:D52E   8   8   LDA #$04
08:D530   8   8   STA $01           ; Zero schedules release without resubmitting.
08:D532   8   8   RTL               ; A visibility loss produced by the later submission is tested on a subsequent dispatch.
```

### 08:D533

Advance and then submit a continuing shot.

```asm
; Source    M   X   Instruction       Interpretation
08:D533   8   8   JSL $04B94A       ; The sequence service saves and restores status.
08:D537   8   8   JML $02D636       ; The visibility helper writes $81 in bounds and zero outside. No further local test follows.
```

### 08:D53B

Release in primary mode 4.

```asm
; Source    M   X   Instruction       Interpretation
08:D53B   8   8   JML $02D933       ; Clear the header, actions and selected flags. This path does not unlink the fixed scene record.
```

### 02:D8DE

Verify the allocator shared by both projectile creators.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30
02:D8E0  16  16   LDX #$1318        ; X16 is a full low-RAM slot address.
02:D8E3  16  16   LDA $0000,X       ; Require both activity and mode bytes to be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; A free header takes the success exit.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Limit the eight-slot pool to below $1518.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns A = 1 with Z clear and X16.
02:D8F7   8  16   RTL
```

### 02:D8F8

Initialize only the allocator default and success status.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Write 3 to +$28. This store is one byte wide.
02:D8FF   8  16   SEP #$22          ; Return M8/X16 with Z set.
02:D901   8  16   RTL
```

### 02:D933

Verify which words of the projectile are cleared.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activation and primary mode.
02:D937  16   8   STZ $02           ; Clear the action pair.
02:D939  16   8   STZ $0E           ; Clear the submission word.
02:D93B  16   8   STZ $2C           ; Also clear +$2C. The fractional bytes, +$27 and external links survive this routine.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 04:D062

Resolve the direct response entry.

```asm
; Source    M   X   Instruction       Interpretation
04:D062   8  16   JMP $CD6A         ; Near jump to the player damage service in the same bank.
```

### 04:CD6A

Check the raw contact value on the direct response path.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read +$26 from projectile D.
04:CD70   8  16   BEQ $04:CD65      ; A zero value takes the short return.
04:CD72   8  16   BMI $04:CD65      ; So does a negative byte. The verified initializer wrote 2.
04:CD74   8  16   INC $0A08         ; Update the player hit state.
04:CD77   8  16   INC $0A62
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Pass the raw amount in scratch for the subsequent damage rules.
```

### 04:CE24

Confirm the index width returned by the normal player response.

```asm
; Source    M   X   Instruction       Interpretation
04:CE24   8  16   LDA #$80
04:CE26   8  16   TSB $09FF         ; Set the high bit in the player HP byte.
04:CE29   8  16   LDA #$00
04:CE2B   8  16   LDY $05
04:CE2D   8  16   CPY $09DD         ; Compare the contacting integer X with the player X.
04:CE30   8  16   BCC $04:CE34
04:CE32   8  16   LDA #$40
04:CE34   8  16   STA $0A41         ; Write the player response direction.
04:CE37   8  16   SEP #$10          ; Return with X8.
04:CE39   8   8   LDA #$01          ; A = 1 on the normal return.
04:CE3B   8   8   RTL
```

### 04:CB31

Check the additional gate for argument 1.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Select X16 before reading the live projectile record.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; A nonzero +$27 is required to continue.
04:CB37   8  16   JMP $CBBF         ; Zero returns through $04:CBBF without testing player overlap.
```

### 04:CB3A

Identify the other contact gates and the player path.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require nonzero visibility.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero shared gate skips interaction.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; A nonzero player flag redirects the check to the fixed slot.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; Either flag selects that path.
04:CB4D   8  16   LDX #$09D8
04:CB50   8  16   JSL $04CC5C       ; Otherwise use the player box at $09D8.
04:CB54   8  16   BCC $04:CB6F      ; Clear carry means no overlap.
04:CB56   8  16   JMP $CD6A         ; A hit takes the same damage service used by argument 0.
```

### 04:CB59

Check the alternate fixed-slot target.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require active $0CC8.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; A nonzero fixed-slot inhibitor blocks contact.
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Check overlap with the fixed slot.
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Use the distinct response at $04:CE8F.
```

### 04:CB6F

Return on a failed generic contact test.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Normalize X8 and return zero.
04:CB71   8   8   LDA #$00
04:CB73   8   8   RTL
```

### 04:CBBF

Return on the initial zero gate.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Normalize both widths before returning zero.
04:CBC1   8   8   LDA #$00
04:CBC3   8   8   RTL
```

### 80:DD20

Resolve the parent in the separate type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Actor ID $62 doubles to $C4.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The word at $80:FAF3 resolves to $80:FCF1.
```

### 80:FCF1

Enter the actor which can produce all three arguments.

```asm
; Source    M   X   Instruction       Interpretation
80:FCF1   8   8   JSL $08B7B1       ; D now selects an actor slot rather than the projectile pool.
80:FCF5   8   8   RTS
```

### 08:B7B1

Follow actor $62 to the active subtype check.

```asm
; Source    M   X   Instruction       Interpretation
08:B7B1   8   8   LDX $01
08:B7B3   8   8   JMP ($B7B6,X)     ; Mode 0 sets up the actor, while mode 2 selects a subtype by +$0B.
```

### 08:B7C2

Initialize the partner and preserve the original attributes for later launches.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C2   8   8   JSL $02E15C       ; The normal actor setup selects mode 2 and returns M8/X8.
08:B7C6   8   8   STZ $37
08:B7C8   8   8   LDA $28
08:B7CA   8   8   STA $39           ; Cache the normal receiver at +$39.
08:B7CC   8   8   LDA $0B
08:B7CE   8   8   BNE $08:B7DD      ; The dynamically linked form skips the placed setup.
08:B7D0   8   8   REP #$20
08:B7D2  16   8   STZ $08
08:B7D4  16   8   LDA #$1140
08:B7D7  16   8   JSL $04D24B
08:B7DB  16   8   SEP #$20
08:B7DD   8   8   LDA #$06
08:B7DF   8   8   STA $12
08:B7E1   8   8   LDA #$03
08:B7E3   8   8   STA $20
08:B7E5   8   8   LDA #$CF
08:B7E7   8   8   STA $21           ; The two stores install the actor box at $06:CF03.
08:B7E9   8   8   LDA $11
08:B7EB   8   8   STA $38           ; Keep the launch attribute source in parent +$38.
08:B7ED   8   8   LDA $0B
08:B7EF   8   8   BNE $08:B7F5      ; The linked form uses another selector and timer.
08:B7F1   8   8   LDA #$00
08:B7F3   8   8   BRA $08:B7FB      ; The placed form enters with selector zero.
```

### 08:B7F5

Prepare the nonzero parent subtype.

```asm
; Source    M   X   Instruction       Interpretation
08:B7F5   8   8   LDA #$3C
08:B7F7   8   8   STA $34           ; Set an initial countdown to 60.
08:B7F9   8   8   LDA #$0C
08:B7FB   8   8   JML $04B967       ; Apply the chosen selector.
```

### 08:B7FF

Distinguish the placed and linked routes.

```asm
; Source    M   X   Instruction       Interpretation
08:B7FF   8   8   LDA $0B
08:B801   8   8   BNE $08:B808      ; Subtype zero takes the placed Intro route. Nonzero selects the combat table.
08:B803   8   8   LDX $02
08:B805   8   8   JMP ($B819,X)     ; The placed route uses near words at $08:B819.
```

### 08:B808

Choose the linked actor action.

```asm
; Source    M   X   Instruction       Interpretation
08:B808   8   8   JSL $02DF64       ; Refresh the shared damage timer.
08:B80C   8   8   LDA $37
08:B80E   8   8   BNE $08:B814      ; Leave the temporary receiver in place while the countdown remains nonzero.
08:B810   8   8   LDA $39
08:B812   8   8   STA $28           ; Restore the cached receiver after it elapses.
08:B814   8   8   LDX $02
08:B816   8   8   JMP ($B977,X)     ; Four linked-action offsets from zero through six.
```

### 08:B82D

Reposition the placed partner and start the scene delay.

```asm
; Source    M   X   Instruction       Interpretation
08:B82D   8   8   REP #$20
08:B82F  16   8   LDA $1E6E
08:B832  16   8   STA $7FCD98       ; Preserve the first bound.
08:B836  16   8   LDA $1E70
08:B839  16   8   STA $7FCD9A       ; Preserve the other bound.
08:B83D  16   8   LDA #$1120
08:B840  16   8   STA $1E6E
08:B843  16   8   STA $1E70
08:B846  16   8   LDA #$11F0
08:B849  16   8   STA $05           ; Set parent X to $11F0 independently of its placement.
08:B84B  16   8   LDA #$06A0
08:B84E  16   8   STA $08           ; Set Y to $06A0.
08:B850  16   8   SEP #$20
08:B852   8   8   LDA #$78
08:B854   8   8   STA $34           ; Seed 120 parent updates.
08:B856   8   8   INC $02
08:B858   8   8   INC $02           ; Advance the action by two.
08:B85A   8   8   JML $02D636
```

### 08:B85E

Consume the first scene countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:B85E   8   8   DEC $34
08:B860   8   8   BNE $08:B866      ; Stay in this action until the decrement reaches zero.
08:B862   8   8   INC $02
08:B864   8   8   INC $02           ; Then advance by two.
08:B866   8   8   JML $02D636
```

### 08:B86A

Request the intervening scene step.

```asm
; Source    M   X   Instruction       Interpretation
08:B86A   8   8   INC $02
08:B86C   8   8   INC $02           ; Advance before the request.
08:B86E   8   8   LDA #$34
08:B870   8   8   STA $0008
08:B873   8   8   JSL $02FCB1       ; Send the request with $34 in scratch.
08:B877   8   8   JML $02D636
```

### 08:B87B

Gate the second delay.

```asm
; Source    M   X   Instruction       Interpretation
08:B87B   8   8   SEP #$20
08:B87D   8   8   LDA $1F3F
08:B880   8   8   BMI $08:B88A      ; A negative $1F3F holds this state.
08:B882   8   8   INC $02
08:B884   8   8   INC $02
08:B886   8   8   LDA #$3C
08:B888   8   8   STA $34           ; Seed 60 updates once clear.
08:B88A   8   8   JML $02D636
```

### 08:B88E

Enter the firing sequence at the end of the second delay.

```asm
; Source    M   X   Instruction       Interpretation
08:B88E   8   8   DEC $34
08:B890   8   8   BNE $08:B8A9      ; Skip preparation until the last countdown tick.
08:B892   8   8   INC $02
08:B894   8   8   INC $02           ; Select action $0A.
08:B896   8   8   REP #$20
08:B898  16   8   LDA #$1120
08:B89B  16   8   STA $1E6E
08:B89E  16   8   STA $1E70
08:B8A1  16   8   SEP #$20
08:B8A3   8   8   LDA #$0B
08:B8A5   8   8   JSL $04B967       ; Initialize the sequence whose marker drives allocation.
08:B8A9   8   8   JML $02D636
```

### 08:B8AD

Test the sequence flag before trying the scene projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:B8AD   8   8   JSL $04B94A       ; Advance before checking +$0F.
08:B8B1   8   8   BIT $0F
08:B8B3   8   8   BVC $08:B905      ; Without bit 6, skip both allocation and scene installation.
08:B8B5   8   8   JSL $02D8DE       ; The projectile allocator returns M8/X16 on either outcome.
```

### 08:B8B9

Initialize the $80 variant and couple the scene slot to both actors.

```asm
; Source    M   X   Instruction       Interpretation
08:B8B9   8  16   BNE $08:B905      ; Failure skips all projectile writes and every fixed-slot setup write.
08:B8BB   8  16   INC $0000,X       ; Activate the selected slot.
08:B8BE   8  16   LDA #$80
08:B8C0   8  16   STA $000B,X       ; Write the high-bit argument $80.
08:B8C3   8  16   LDA #$1C
08:B8C5   8  16   STA $000A,X       ; Set hostile projectile ID $1C.
08:B8C8   8  16   LDA $11
08:B8CA   8  16   STA $0011,X       ; Use the current actor attributes.
08:B8CD   8  16   LDA $16
08:B8CF   8  16   STA $0016,X
08:B8D2   8  16   LDA $18
08:B8D4   8  16   STA $0018,X
08:B8D7   8  16   INC $0CC8         ; Increment the activity byte of the fixed slot at $0CC8.
08:B8DA   8  16   LDA #$01
08:B8DC   8  16   STA $0CD2         ; Select fixed-slot type 1.
08:B8DF   8  16   LDA #$02
08:B8E1   8  16   STA $0CC9         ; Its primary mode is 2.
08:B8E4   8  16   STZ $0CCA         ; Clear both action bytes.
08:B8E7   8  16   STZ $0CCB
08:B8EA   8  16   STX $0CD4         ; Save the full projectile address at fixed +$0C.
08:B8ED   8  16   REP #$20
08:B8EF  16  16   TDC
08:B8F0  16  16   STA $0CE6         ; Store the emitting actor D at fixed +$1E.
08:B8F3  16  16   LDA $05
08:B8F5  16  16   CLC
08:B8F6  16  16   ADC #$FFE8
08:B8F9  16  16   STA $0005,X       ; Store integer X minus 24. The scene position yields $11D8.
08:B8FC  16  16   LDA $08
08:B8FE  16  16   CLC
08:B8FF  16  16   ADC #$0004
08:B902  16  16   STA $0008,X       ; Store integer Y plus 4, or $06A4.
```

### 08:B905

Check sequence completion independently of the allocation result.

```asm
; Source    M   X   Instruction       Interpretation
08:B905  16  16   SEP #$30          ; Normalize M/X. Success arrives M16/X16, failure M8/X16 and a skipped attempt M8/X8.
08:B907   8   8   BIT $0F
08:B909   8   8   BPL $08:B915      ; Stay while bit 7 is clear.
08:B90B   8   8   INC $02
08:B90D   8   8   INC $02           ; Advance the scene even when the allocation was skipped.
08:B90F   8   8   LDA #$01
08:B911   8   8   JSL $04B967       ; Select the next parent sequence.
08:B915   8   8   JML $02D636
```

### 03:BCB2

Trace the independently placed Intro item to the linked actor.

```asm
; Source    M   X   Instruction       Interpretation
03:BCB2   8   8   DEC $2B
03:BCB4   8   8   BEQ $03:BCBE      ; The item countdown expiring triggers the two claims.
03:BCB6   8   8   JSL $04B94A
03:BCBA   8   8   JML $02D636       ; Otherwise continue submitting the owner.
```

### 03:BCBE

Attempt actor $62 before its hanger.

```asm
; Source    M   X   Instruction       Interpretation
03:BCBE   8   8   INC $02
03:BCC0   8   8   INC $02
03:BCC2   8   8   JSR $BD21         ; Create the linked subtype.
03:BCC5   8   8   JSR $BD51         ; The hanger request follows regardless of the first result.
03:BCC8   8   8   RTL
```

### 03:BD21

Allocate the combat parent in the actor pool.

```asm
; Source    M   X   Instruction       Interpretation
03:BD21   8   8   SEP #$30
03:BD23   8   8   JSL $02D8A7       ; This is a $0D18 actor allocation. The subsequent projectile uses a different allocator.
```

### 03:BD27

Confirm the dynamically created subtype and its owner reference.

```asm
; Source    M   X   Instruction       Interpretation
03:BD27   8  16   BNE $03:BD4E      ; If exhausted, skip setup and leave the owner link unchanged.
03:BD29   8  16   INC $0000,X
03:BD2C   8  16   LDA #$62
03:BD2E   8  16   STA $000A,X       ; Actor ID $62.
03:BD31   8  16   LDA #$01
03:BD33   8  16   STA $000B,X       ; Subtype 1 selects the combat route.
03:BD36   8  16   REP #$20
03:BD38  16  16   LDA $1E5D
03:BD3B  16  16   CLC
03:BD3C  16  16   ADC #$00B0
03:BD3F  16  16   STA $0005,X       ; Place at camera X plus 176.
03:BD42  16  16   LDA $1E60
03:BD45  16  16   CLC
03:BD46  16  16   ADC #$0050
03:BD49  16  16   STA $0008,X       ; Place at camera Y plus 80.
03:BD4C  16  16   STX $27           ; Remember the address in item +$27.
03:BD4E  16  16   SEP #$30
03:BD50   8   8   RTS
```

### 08:B97F

Start the linked actor movement after its sequence ends.

```asm
; Source    M   X   Instruction       Interpretation
08:B97F   8   8   JSL $04B94A
08:B983   8   8   BIT $0F
08:B985   8   8   BPL $08:B993      ; Wait for marker bit 7.
08:B987   8   8   INC $02
08:B989   8   8   INC $02
08:B98B   8   8   LDA #$78
08:B98D   8   8   STA $34           ; Seed the 120-update counter.
08:B98F   8   8   LDA #$40
08:B991   8   8   STA $1E           ; Set the vertical acceleration byte to $40.
08:B993   8   8   JML $02D636
```

### 08:B997

Reach the combat selection wait on terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
08:B997   8   8   JSL $02D6F8
08:B99B   8   8   JSL $04C0F7
08:B99F   8   8   LDA $2B
08:B9A1   8   8   BIT #$04
08:B9A3   8   8   BEQ $08:B9B3      ; Require contact bit 2.
08:B9A5   8   8   INC $02
08:B9A7   8   8   INC $02           ; Advance to action 4.
08:B9A9   8   8   LDA #$04
08:B9AB   8   8   JSL $04B967
08:B9AF   8   8   JSL $04D130       ; Call the shared service on the ground-contact path.
08:B9B3   8   8   JML $02D636
```

### 08:B9B7

Pick the next attack start as an even offset.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B7   8   8   JSR $BB68         ; This caller continues after the response helper without testing its carry. Action 6 explicitly tests it.
08:B9BA   8   8   JSL $02E13F       ; Update orientation relative to the player.
08:B9BE   8   8   DEC $34
08:B9C0   8   8   BNE $08:B9D3      ; Wait for the counter to expire.
08:B9C2   8   8   JSL $04BE35
08:B9C6   8   8   AND #$0F          ; Use a four-bit draw to index sixteen bytes.
08:B9C8   8   8   TAX
08:B9C9   8   8   LDA $08BA01,X     ; The verified entries select starts $00, $08, $0E or $12 four times each.
08:B9CD   8   8   STA $03           ; Store the offset directly at +$03.
08:B9CF   8   8   INC $02
08:B9D1   8   8   INC $02           ; Select action 6, which dispatches the chosen attack.
08:B9D3   8   8   JML $02D636
```

### 08:B9D7

Check the actor response before advancing an attack.

```asm
; Source    M   X   Instruction       Interpretation
08:B9D7   8   8   JSR $BB68         ; The local response helper returns carry set on its negative-result branch.
08:B9DA   8   8   BCC $08:B9E0      ; Only a clear result reaches the attack step.
08:B9DC   8   8   JML $02D636       ; Otherwise skip firing on this dispatch.
```

### 08:B9E0

Dispatch by linked actor step after updating facing.

```asm
; Source    M   X   Instruction       Interpretation
08:B9E0   8   8   JSL $02E13F       ; Refresh bit 6 of the parent attribute byte from relative X.
08:B9E4   8   8   LDX $03           ; Use the selected attack offset without multiplying again.
08:B9E6   8   8   JMP ($B9E9,X)     ; Twelve near words precede the random start table at $08:BA01.
```

### 08:BA11

Seed the jumping branch.

```asm
; Source    M   X   Instruction       Interpretation
08:BA11   8   8   LDA #$03
08:BA13   8   8   JSL $04B967
08:BA17   8   8   REP #$20
08:BA19  16   8   LDA #$0700
08:BA1C  16   8   STA $1C           ; Initial native VY is +$0700.
08:BA1E  16   8   STZ $1A           ; No horizontal velocity.
08:BA20  16   8   LDA #$0040
08:BA23  16   8   STA $1E           ; Set vertical acceleration $40 with the adjacent horizontal byte zero.
08:BA25  16   8   INC $03           ; M16 makes the two increments word operations. The low step advances from 0 to 2 without a carry into the fraction.
08:BA27  16   8   INC $03
08:BA29  16   8   JML $02D636
```

### 08:BA2D

Wait for the sequence before entering the movement step.

```asm
; Source    M   X   Instruction       Interpretation
08:BA2D   8   8   JSL $04B94A
08:BA31   8   8   LDA $0F
08:BA33   8   8   BPL $08:BA39      ; Remain on this step while the marker is nonnegative.
08:BA35   8   8   INC $03
08:BA37   8   8   INC $03           ; Advance from 2 to 4 or from $14 to $16.
08:BA39   8   8   JML $02D636
```

### 08:BA3D

Arm repeated shots as the jump begins to descend.

```asm
; Source    M   X   Instruction       Interpretation
08:BA3D   8   8   JSL $02D6F8
08:BA41   8   8   JSL $04C0F7
08:BA45   8   8   LDA $1D
08:BA47   8   8   BPL $08:BA53      ; Wait until the native vertical speed becomes negative.
08:BA49   8   8   LDA #$08
08:BA4B   8   8   STA $34           ; Set the first delay to 8.
08:BA4D   8   8   STA $2F
08:BA4F   8   8   INC $03
08:BA51   8   8   INC $03           ; Select step 6.
08:BA53   8   8   JML $02D636
```

### 08:BA57

Check for landing before consuming the airborne shot timer.

```asm
; Source    M   X   Instruction       Interpretation
08:BA57   8   8   JSL $02D6F8
08:BA5B   8   8   JSL $04C0F7
08:BA5F   8   8   JSR $BB99         ; Clamp the vertical speed through the local helper.
08:BA62   8   8   LDA $2B
08:BA64   8   8   BIT #$04
08:BA66   8   8   BEQ $08:BA71      ; No ground bit means the countdown can run.
08:BA68   8   8   LDA #$04
08:BA6A   8   8   JSL $04B967
08:BA6E   8   8   JMP $BBA7         ; Landing skips another shot and returns to the owner wait.
```

### 08:BA71

Attempt an argument 1 shot every eight airborne dispatches.

```asm
; Source    M   X   Instruction       Interpretation
08:BA71   8   8   DEC $34
08:BA73   8   8   BNE $08:BA82      ; No shot on nonzero delay.
08:BA75   8   8   LDA #$08
08:BA77   8   8   STA $34           ; Reload before trying the allocation.
08:BA79   8   8   JSR $BBBD         ; Request the repeated-shot variant.
08:BA7C   8   8   LDA #$05
08:BA7E   8   8   JSL $04B967       ; The parent changes sequence even on exhaustion.
08:BA82   8   8   JML $02D636
```

### 08:BA86

Attempt an argument 0 launch, then wait before a burst.

```asm
; Source    M   X   Instruction       Interpretation
08:BA86   8   8   JSR $BBB7         ; Request a single shot with the direct player overlap path.
08:BA89   8   8   LDA #$06
08:BA8B   8   8   JSL $04B967
08:BA8F   8   8   INC $03
08:BA91   8   8   INC $03           ; Advance to step $0A regardless of whether a slot was free.
08:BA93   8   8   LDA #$78
08:BA95   8   8   STA $34           ; Seed 120 waiting updates.
08:BA97   8   8   LDA #$08
08:BA99   8   8   STA $35           ; Set the burst counter to eight.
08:BA9B   8   8   JML $02D636
```

### 08:BA9F

Wait between the single shot and the burst.

```asm
; Source    M   X   Instruction       Interpretation
08:BA9F   8   8   DEC $34
08:BAA1   8   8   BNE $08:BAAB      ; A nonzero counter bypasses the transition.
08:BAA3   8   8   INC $03
08:BAA5   8   8   INC $03           ; Advance to step $0C.
08:BAA7   8   8   LDA #$08
08:BAA9   8   8   STA $34           ; Set an eight-update spacing delay.
08:BAAB   8   8   JSL $04B94A
08:BAAF   8   8   JML $02D636
```

### 08:BAB3

Count down before either repeating or ending the burst.

```asm
; Source    M   X   Instruction       Interpretation
08:BAB3   8   8   DEC $34
08:BAB5   8   8   BNE $08:BACB      ; Skip the attempt until the spacing timer expires.
08:BAB7   8   8   DEC $35           ; Decrement the remaining count before testing for another shot.
08:BAB9   8   8   BNE $08:BAC4      ; Starting at 8, counts 7 through 1 yield seven requests. Count zero ends without firing.
08:BABB   8   8   LDA #$04
08:BABD   8   8   JSL $04B967
08:BAC1   8   8   JMP $BBA7         ; Return to the waiting action.
```

### 08:BAC4

Try one repeated shot after reloading the delay.

```asm
; Source    M   X   Instruction       Interpretation
08:BAC4   8   8   LDA #$08
08:BAC6   8   8   STA $34           ; Reset the delay to 8.
08:BAC8   8   8   JSR $BBBD         ; Attempt argument 1. A failed request does not undo the timer changes.
08:BACB   8   8   JSL $04B94A       ; Advance the sequence even on a skipped shot.
08:BACF   8   8   JML $02D636
```

### 08:BAD3

Enter the same burst without the preceding single shot.

```asm
; Source    M   X   Instruction       Interpretation
08:BAD3   8   8   LDA #$06
08:BAD5   8   8   JSL $04B967
08:BAD9   8   8   INC $03
08:BADB   8   8   INC $03           ; Advance from step $0E to $10.
08:BADD   8   8   LDA #$08
08:BADF   8   8   STA $34           ; Eight-tick spacing.
08:BAE1   8   8   LDA #$08
08:BAE3   8   8   STA $35           ; Eight predecrements still produce seven attempts.
08:BAE5   8   8   JML $02D636
```

### 08:BBA7

Reset the linked attack after the burst or a landing.

```asm
; Source    M   X   Instruction       Interpretation
08:BBA7   8   8   SEP #$30
08:BBA9   8   8   LDA #$04
08:BBAB   8   8   STA $02           ; Return to action 4.
08:BBAD   8   8   STZ $03           ; Clear the attack step.
08:BBAF   8   8   LDA #$3C
08:BBB1   8   8   STA $34           ; Wait 60 updates before selecting another attack.
08:BBB3   8   8   JML $02D636
```

### 08:BBB7

Select argument zero.

```asm
; Source    M   X   Instruction       Interpretation
08:BBB7   8   8   SEP #$30
08:BBB9   8   8   LDA #$00          ; Use direct player contact.
08:BBBB   8   8   BRA $08:BBC1      ; Join the common shot builder.
```

### 08:BBBD

Select argument one or continue the shared setup.

```asm
; Source    M   X   Instruction       Interpretation
08:BBBD   8   8   SEP #$30
08:BBBF   8   8   LDA #$01          ; Use the generic contact route.
08:BBC1   8   8   STA $0000         ; Preserve the argument in absolute scratch before calling the allocator.
08:BBC4   8   8   JSL $02D8DE       ; Request one of eight projectile records. Return M8/X16.
```

### 08:BBC8

Launch an aimed shot from the parent with a signed facing offset.

```asm
; Source    M   X   Instruction       Interpretation
08:BBC8   8  16   BNE $08:BC22      ; Z clear skips every write. No retry occurs in the builder.
08:BBCA   8  16   INC $0000,X       ; Activate the selected slot.
08:BBCD   8  16   LDA $0000
08:BBD0   8  16   STA $000B,X       ; Recover the argument before the aiming service reuses scratch.
08:BBD3   8  16   LDA #$1C
08:BBD5   8  16   STA $000A,X       ; Set ID $1C.
08:BBD8   8  16   LDA $38
08:BBDA   8  16   STA $0011,X       ; Use cached parent +$38, unlike the placed scene.
08:BBDD   8  16   LDA $16
08:BBDF   8  16   STA $0016,X
08:BBE2   8  16   LDA $18
08:BBE4   8  16   STA $0018,X
08:BBE7   8  16   REP #$20
08:BBE9  16  16   LDA #$FFE8
08:BBEC  16  16   BIT $10           ; M16 tests parent +$11 bit 6 via word BIT at +$10.
08:BBEE  16  16   BVC $08:BBF4      ; Keep -24 for a clear bit or negate to +24 for a set bit.
08:BBF0  16  16   EOR #$FFFF
08:BBF3  16  16   INC A
08:BBF4  16  16   CLC
08:BBF5  16  16   ADC $05
08:BBF7  16  16   STA $0005,X       ; Write integer X and preserve the slot fraction.
08:BBFA  16  16   LDA $08
08:BBFC  16  16   CLC
08:BBFD  16  16   ADC #$0004
08:BC00  16  16   STA $0008,X       ; Y is the parent integer Y plus 4.
08:BC03  16  16   TXY
08:BC04  16  16   PHY               ; Save the child address on the stack.
08:BC05  16  16   JSL $04D308       ; Aim from the parent origin to the player, independently of the displaced spawn position. P is restored as M16/X16.
08:BC09  16  16   PLY               ; Recover the child pointer in Y.
08:BC0A  16  16   AND #$001F        ; Select one of 32 directions and scale by four bytes per pair.
08:BC0D  16  16   ASL A
08:BC0E  16  16   ASL A
08:BC0F  16  16   TAX
08:BC10  16  16   LDA $06E18E,X     ; Read the signed horizontal component using an explicit bank byte.
08:BC14  16  16   ASL A
08:BC15  16  16   ASL A
08:BC16  16  16   STA $001A,Y       ; Store four times the table value with word wrap.
08:BC19  16  16   LDA $06E190,X
08:BC1D  16  16   ASL A
08:BC1E  16  16   ASL A
08:BC1F  16  16   STA $001C,Y       ; The vertical component is scaled the same way.
08:BC22  16  16   SEP #$30          ; Restore M8/X8 on both success and failure.
08:BC24   8   8   RTS
```

### 08:BAE9

Distinguish the distance-based jump from the firing choices.

```asm
; Source    M   X   Instruction       Interpretation
08:BAE9   8   8   REP #$20
08:BAEB  16   8   LDA $09DD
08:BAEE  16   8   SEC
08:BAEF  16   8   SBC $05
08:BAF1  16   8   BPL $08:BAF7      ; Form the absolute horizontal separation in the normal coordinate range.
08:BAF3  16   8   EOR #$FFFF
08:BAF6  16   8   INC A
08:BAF7  16   8   CMP #$0080
08:BAFA  16   8   BMI $08:BB00      ; Use the nearer thresholds below 128 pixels.
08:BAFC  16   8   LDX #$00
08:BAFE  16   8   BRA $08:BB0B      ; Use the first velocity pair for the far branch.
```

### 08:BB00

Finish the remaining distance test.

```asm
; Source    M   X   Instruction       Interpretation
08:BB00  16   8   CMP #$0040
08:BB03  16   8   BMI $08:BB09      ; Below 64 use the last pair.
08:BB05  16   8   LDX #$04
08:BB07  16   8   BRA $08:BB0B      ; Otherwise use byte offset 4.
```

### 08:BB09

Take the nonfiring jump into the shared sequence wait.

```asm
; Source    M   X   Instruction       Interpretation
08:BB09  16   8   LDX #$08          ; Select the third pair.
08:BB0B  16   8   LDA $08BB3A,X     ; Load a word from the bank $08 pair table.
08:BB0F  16   8   BIT $10
08:BB11  16   8   BVC $08:BB17      ; Mirror horizontal velocity with the current facing.
08:BB13  16   8   EOR #$FFFF
08:BB16  16   8   INC A
08:BB17  16   8   STA $1A
08:BB19  16   8   LDA $08BB3C,X
08:BB1D  16   8   STA $1C           ; Apply the matching vertical speed.
08:BB1F  16   8   JSL $02D6F8
08:BB23  16   8   JSL $04C0F7
08:BB27  16   8   JSR $BB99
08:BB2A  16   8   SEP #$20
08:BB2C   8   8   INC $03
08:BB2E   8   8   INC $03           ; Advance from $12 to $14. No projectile request occurs in this branch.
08:BB30   8   8   LDA #$03
08:BB32   8   8   JSL $04B967
08:BB36   8   8   JML $02D636       ; The three data pairs immediately following the jump are not instructions.
```

### 08:BB46

Check the nonfiring jump for landing.

```asm
; Source    M   X   Instruction       Interpretation
08:BB46   8   8   JSL $02D6F8
08:BB4A   8   8   JSL $04C0F7
08:BB4E   8   8   JSR $BB99
08:BB51   8   8   LDA $2B
08:BB53   8   8   BIT #$04
08:BB55   8   8   BEQ $08:BB64      ; Continue moving without firing until the contact bit is set.
08:BB57   8   8   LDA #$08
08:BB59   8   8   STA $34
08:BB5B   8   8   LDA #$04
08:BB5D   8   8   JSL $04B967
08:BB61   8   8   JMP $BBA7         ; Rejoin the ordinary post-attack delay.
```

### 08:BB64

Continue the nonfiring jump.

```asm
; Source    M   X   Instruction       Interpretation
08:BB64   8   8   JML $02D636       ; End this update through the submission service.
```

### 08:BB68

Resolve actor contact before evaluating the current firing step.

```asm
; Source    M   X   Instruction       Interpretation
08:BB68   8   8   PHP
08:BB69   8   8   SEP #$30
08:BB6B   8   8   JSL $04CB74       ; Check the receiver response.
08:BB6F   8   8   BMI $08:BB8E      ; A negative result schedules actor removal.
08:BB71   8   8   BNE $08:BB79      ; A nonzero result enters the temporary response.
08:BB73   8   8   JSL $04CB31       ; A zero result permits the normal player check.
08:BB77   8   8   BRA $08:BB8B      ; Join the carry-clear return.
```

### 08:BB79

Restore status after the nonlethal branch.

```asm
; Source    M   X   Instruction       Interpretation
08:BB79   8   8   LDA #$21
08:BB7B   8   8   JSL $018000
08:BB7F   8   8   LDA #$3C
08:BB81   8   8   STA $37           ; Seed the temporary countdown to 60.
08:BB83   8   8   LDA #$0E
08:BB85   8   8   TRB $11
08:BB87   8   8   LDA #$01
08:BB89   8   8   STA $28           ; Temporarily set receiver 1.
08:BB8B   8   8   PLP               ; Restore incoming M8/X8.
```

### 08:BB8C

Permit further attack processing.

```asm
; Source    M   X   Instruction       Interpretation
08:BB8C   8   8   CLC               ; Carry clear admits the attack on this dispatch.
08:BB8D   8   8   RTS
```

### 08:BB8E

Handle the negative response.

```asm
; Source    M   X   Instruction       Interpretation
08:BB8E   8   8   LDA #$04
08:BB90   8   8   STA $01           ; Schedule primary mode 4.
08:BB92   8   8   STZ $02
08:BB94   8   8   STZ $03           ; Clear the current step.
08:BB96   8   8   PLP               ; Restore caller status before setting carry.
```

### 08:BB97

Signal that the attack should be skipped.

```asm
; Source    M   X   Instruction       Interpretation
08:BB97   8   8   SEC               ; Return carry set to $08:B9DA.
08:BB98   8   8   RTS
```

### 08:BB99

Clamp downward speed on both jump paths.

```asm
; Source    M   X   Instruction       Interpretation
08:BB99   8   8   PHP
08:BB9A   8   8   REP #$20
08:BB9C  16   8   LDA #$FA00        ; Use -$0600 in native vertical units.
08:BB9F  16   8   CMP $1C
08:BBA1  16   8   BMI $08:BBA5      ; Leave the existing speed when the signed subtraction is negative.
08:BBA3  16   8   STA $1C           ; Otherwise store the limit.
08:BBA5  16   8   PLP               ; Restore the incoming status. The distance jump also calls with M16.
```

### 08:BBA6

Return to the caller after the clamp.

```asm
; Source    M   X   Instruction       Interpretation
08:BBA6   8   8   RTS               ; No further width-sensitive operation.
```

### 04:D308

Verify the source and target passed to the direction calculation.

```asm
; Source    M   X   Instruction       Interpretation
04:D308  16  16   PHP               ; Save M16/X16 from the projectile builder.
04:D309  16  16   REP #$20
04:D30B  16  16   LDA $05
04:D30D  16  16   STA $0000         ; The source is integer X from the current parent D.
04:D310  16  16   LDA $08
04:D312  16  16   STA $0002         ; Source Y also comes from the parent.
04:D315  16  16   LDA $09DD
04:D318  16  16   STA $0004         ; Target X comes from the player.
04:D31B  16  16   LDA $09E0
04:D31E  16  16   STA $0006         ; Target Y comes from the player.
04:D321  16  16   BRA $04:D326      ; Join the shared direction quantizer, which saves and temporarily clears D.
```

### 04:D38C

Check the direction result register and status.

```asm
; Source    M   X   Instruction       Interpretation
04:D38C  16   8   PLD               ; Restore the parent direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Read the direction code into the low byte of A.
04:D392   8   8   PLP               ; Restore the width bits set by the builder. Its $001F mask discards the hidden high byte.
```

### 04:D393

Resume the builder with wide indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:D393  16  16   RTL               ; The caller can now pull the full child address into Y.
```

### 00:DA3B

Trace the independent fixed-slot dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3B   8   8   LDA $0CC8
00:DA3E   8   8   BEQ $00:DA4D      ; Ignore an inactive fixed record.
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; Use $0CC8 as direct page.
00:DA44   8   8   LDA $0A
00:DA46   8   8   ASL A
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; Type 1 selects the second near word.
00:DA4B   8   8   SEP #$30          ; Restore byte widths after the callback.
00:DA4D   8   8   RTS
```

### 00:DA7A

Enter the type 1 fixed controller.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7A   8   8   JSL $03A822       ; The mode written by actor $62 is 2.
00:DA7E   8   8   RTS
```

### 03:A822

Find the scene mode written during the high-bit launch.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01
03:A824   8   8   JMP ($A827,X)     ; Offset 2 leads to $03:AA02. Other modes are independent of this handoff.
```

### 03:AA02

Follow the fixed scene actions that consume the projectile address.

```asm
; Source    M   X   Instruction       Interpretation
03:AA02   8   8   LDX $02
03:AA04   8   8   JMP ($AA07,X)     ; The placed actor clears the action, selecting setup and then the overlap wait.
```

### 03:AA29

Prepare the fixed record to test the scene projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:AA29   8   8   INC $02
03:AA2B   8   8   INC $02           ; Select action 2. Execution falls through to the overlap test immediately.
03:AA2D   8   8   LDA #$30
03:AA2F   8   8   STA $18
03:AA31   8   8   LDA #$04
03:AA33   8   8   STA $12
03:AA35   8   8   JSR $BB66
03:AA38   8   8   INC $1F45
03:AA3B   8   8   INC $1F4F
03:AA3E   8   8   INC $1F1D         ; Increment the shared interaction gate.
03:AA41   8   8   STZ $09E6
03:AA44   8   8   STZ $0A43
03:AA47   8   8   INC $30           ; Increment the fixed-slot contact inhibitor.
03:AA49   8   8   LDA $09E9
03:AA4C   8   8   STA $11
03:AA4E   8   8   REP #$20
03:AA50  16   8   LDA $09DD
03:AA53  16   8   STA $05           ; Copy current player integer X into the fixed record.
03:AA55  16   8   LDA $09E0
03:AA58  16   8   STA $08           ; Copy current player integer Y.
03:AA5A  16   8   LDA $09F8
03:AA5D  16   8   STA $20           ; Copy the player collision pointer.
03:AA5F  16   8   SEP #$20
03:AA61   8   8   LDA #$03
03:AA63   8   8   STA $43
03:AA65   8   8   LDA #$50
03:AA67   8   8   CLC
03:AA68   8   8   ADC $0A4B
03:AA6B   8   8   JSL $04B967       ; Initialize the scene sequence before the first overlap check.
```

### 03:AA6F

Use the saved $1C slot address for the scene overlap test.

```asm
; Source    M   X   Instruction       Interpretation
03:AA6F   8   8   REP #$10
03:AA71   8  16   LDX $0C           ; With X16 this reads the full address from $0CD4.
03:AA73   8  16   JSL $04CC5C       ; D is the scene record and X is the projectile. No ID comparison intervenes.
03:AA77   8  16   BCC $03:AAE6      ; Clear carry leaves the scene in its wait action.
03:AA79   8  16   LDA #$0D
03:AA7B   8  16   JSL $01802B
03:AA7F   8  16   LDA #$04
03:AA81   8  16   STA $0001,X       ; Write primary mode 4 to the linked projectile while X still contains its full address.
03:AA84   8  16   JSL $048E81       ; $04:8E81 starts with SEP #$30 and returns M8/X8. It discards the high index bytes.
```

### 03:AA88

Advance the scene without assuming that a truncated index still points at the projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:AA88   8   8   JSL $04B6D0       ; $04:B6D0 restores status to M8/X8. It does not recover the original wide X.
03:AA8C   8   8   INC $0A54
03:AA8F   8   8   LDA #$04
03:AA91   8   8   STA $0001,X       ; X8 makes this an absolute low-memory store at $0001 + X. It cannot address the $1318 through $1517 projectile pool.
03:AA94   8   8   INC $02
03:AA96   8   8   INC $02           ; Advance the fixed action to 4.
03:AA98   8   8   LDA #$78
03:AA9A   8   8   STA $3C           ; Start a separate 120-update wait.
03:AA9C   8   8   JSR $BB75
03:AA9F   8   8   LDA #$1C
03:AAA1   8   8   JSL $04B967
03:AAA5   8   8   INC $3D
03:AAA7   8   8   INC $3E
03:AAA9   8   8   JSL $02D859       ; Request a small effect. The call leaves M8/X16.
```

### 03:AAAD

Finish the scene transition independently of the original projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:AAAD   8  16   BNE $03:AAE6      ; Failure still leaves the projectile removal request and the new scene action in place.
03:AAAF   8  16   INC $0000,X
03:AAB2   8  16   LDA #$10
03:AAB4   8  16   STA $000A,X       ; The small slot ID is $10.
03:AAB7   8  16   LDA #$1E
03:AAB9   8  16   STA $0002,X
03:AABC   8  16   LDA #$01
03:AABE   8  16   STA $0003,X
03:AAC1   8  16   LDA #$1C
03:AAC3   8  16   STA $000B,X       ; Here $1C is an argument of that effect, not a second projectile ID.
03:AAC6   8  16   LDY $1E           ; Read the retained emitting actor address from $0CE6.
03:AAC8   8  16   LDA $0011,Y
03:AACB   8  16   CLC
03:AACC   8  16   ADC #$02
03:AACE   8  16   STA $0011,X       ; Use the parent attribute plus two.
03:AAD1   8  16   REP #$20
03:AAD3  16  16   LDA $05
03:AAD5  16  16   STA $0005,X
03:AAD8  16  16   LDA $08
03:AADA  16  16   STA $0008,X
03:AADD  16  16   LDA #$0D05
03:AAE0  16  16   STA $000C,X
03:AAE3  16  16   TXA
03:AAE4  16  16   STA $3F           ; Save this distinct small effect address at fixed +$3F.
03:AAE6  16  16   JMP $BB11         ; The common exit also accepts the overlap-miss and allocation-failure paths with M8.
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-gravity-beetle.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`

## Open questions

- This is static evidence from the supplied image. The stated counts assume uninterrupted owner updates and no alternate scan. Slot order, actual overlap, prior contents, hit reactions and missed allocations were not observed live.
- The ordinary argument 1 path calls $04:CB31, which skips contact for a zero +$27. Neither verified projectile creator nor the local initializer assigns that byte. The allocator writes +$28, and release preserves +$27. Trace a cleared slot and a reused one before asserting that every such shot damages the player.
- The scene slot keeps an address without a generation check. The linked projectile can separately request removal after losing visibility. The effect of any intervening reuse on the fixed-slot test remains unresolved.
- No local case validates other nonnegative arguments or explains how every exceptional lifecycle value is entered. The parent attack and scene excerpts stop after establishing firing, feedback and cleanup. No identification beyond the actor and event associations is assumed.
