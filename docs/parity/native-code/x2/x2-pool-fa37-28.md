# X2 — Violen projectile volleys and the eight-slot allocation limit

X2 USA. The $FA37 table's local ID $28 comes from Violen, type 3 ID $5A. Both traced call sites consume attempts even on allocation failure. Action $06 emits subtypes 4 through 0. The jumping route to $08 emits 14 through 5. These counts describe attempts across successive markers. Only eight projectile records can coexist in this pool. The stage $09 action row omits $06 but still permits $02, which can branch to $08. In the ordinary pass a new shot waits for the next scan, spends its first call initializing, then moves on later calls. Thirty admitted updates change its selector. A separate visibility test governs removal. A host implementation should preserve the existing fraction bytes and apply the opposite reflection conditions for X displacement and X velocity.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $1318 + $40*i, i=0..7 | +$00 | 1 | Status byte. Allocator tests a word but initialization only increments its low byte. | `00:DB21`, `29:ACBC`, `80:D162`, `00:DB69` |
| Projectile $1318 + $40*i, i=0..7 | +$01 | 1 | Zero routes to initialization, then one to the active cycle. | `29:AAA6`, `29:AAAD`, `00:DB69` |
| Projectile $1318 + $40*i, i=0..7 | +$04 | 3 | 16.8 X with integer word at +$05. Construction copies and offsets only the word. For subtype 0 facing right, VX is +722 in 8.8 units. The first integer step is +2 for a retained fraction below 46 and +3 otherwise. | `08:E2D6`, `29:AB03`, `00:D9B6`, `00:D9C3` |
| Projectile $1318 + $40*i, i=0..7 | +$07 | 3 | 16.8 Y with integer word at +$08. Positive VY is subtracted. | `08:E2DB`, `29:AB16`, `00:D9CC`, `00:D9DF` |
| Projectile $1318 + $40*i, i=0..7 | +$0A | 1 | Local ID $28. | `29:ACC1`, `80:D1BA` |
| Projectile $1318 + $40*i, i=0..7 | +$0B | 1 | Subtype $00..$0E across the two traced producers. | `29:ACC7`, `29:AAC7`, `29:AAE3` |
| Projectile $1318 + $40*i, i=0..7 | +$0E | 1 | Initial $1E is nonzero. In bounds becomes $81, then $01 at dispatch. Out of bounds becomes zero. | `29:AB23`, `29:AB2F`, `80:D1B8`, `00:D87B`, `00:D882` |
| Projectile $1318 + $40*i, i=0..7 | +$11 | 1 | Flags read from $7F837C, distinct from the copied launch direction. | `29:AAB9` |
| Projectile $1318 + $40*i, i=0..7 | +$12 | 1 | Queue selector. This constructor does not assign it. | `00:D886` |
| Projectile $1318 + $40*i, i=0..7 | +$16 | 1 | Control family $7A. Selector zero at launch, one at countdown zero. | `29:AB27`, `29:AB2B`, `29:AB3D` |
| Projectile $1318 + $40*i, i=0..7 | +$18 | 1 | Byte from $7F827C. | `29:AAB3` |
| Projectile $1318 + $40*i, i=0..7 | +$1A | 2 | Signed horizontal 8.8 component. | `29:AADB`, `00:D9B4` |
| Projectile $1318 + $40*i, i=0..7 | +$1C | 2 | Signed vertical 8.8 component. | `29:AAE1`, `00:D9CA` |
| Projectile $1318 + $40*i, i=0..7 | +$20 | 2 | Short descriptor offset $DA39. | `29:AB1B` |
| Projectile $1318 + $40*i, i=0..7 | +$22 | 4 | Previous integer X then Y, word snapshots on ordinary dispatch. | `80:D1AE`, `80:D1B2` |
| Projectile $1318 + $40*i, i=0..7 | +$26 | 1 | Contact value initialized to two. Final player response depends on downstream conditions. | `29:AABF` |
| Projectile $1318 + $40*i, i=0..7 | +$27 | 1 | Contact gate initialized to two, zero skips both candidates. | `29:AAC3`, `08:D754` |
| Projectile $1318 + $40*i, i=0..7 | +$28 | 1 | Neighbor byte set to two, no downstream use assigned in this trace. | `29:AAC1` |
| Projectile $1318 + $40*i, i=0..7 | +$30 | 1 | Cleared during setup. | `29:AABB` |
| Projectile $1318 + $40*i, i=0..7 | +$33 | 1 | Selector delay in admitted calls, independent of lifetime. After zero this wraps to $FF if still admitted. | `29:AB21`, `29:AB37` |
| Projectile $1318 + $40*i, i=0..7 | +$34 | 1 | Captured parent direction. Bit 6 controls both unaligned word BIT operations. | `29:ACCC`, `29:AAD3`, `29:AAF8` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$01 | 1 | Outer body state, $02 selects combat. | `29:A29C` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$02 | 1 | Action offset. $06 enters the five-attempt routine, $08 enters the ten-attempt routine. | `29:A3B9`, `29:A43D`, `29:A4A7`, `29:A576` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$03 | 1 | Substate byte offset $00, $02 or $04. | `29:A4F1`, `29:A535`, `29:A513`, `29:A553` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$0B | 1 | Zero identifies the body in the $5A controller. | `29:A295` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$0C | 2 | Link to a separate $5A component used for parent sequence changes. The projectile emitter has no corresponding pointer store. | `29:AC42`, `29:AC44` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$0F | 1 | Marker bit 7 permits one attempt. | `29:A51A`, `29:A564` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$33 | 1 | Action delay, $1E or $0A. | `29:A502`, `29:A50D`, `29:A546`, `29:A54D` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$34 | 1 | Bit 6 set if player X is at or to the right of the body at the facing test. | `04:BCCE`, `29:ACCA` |
| Type 3 body $0D18 + $40*i, i=0..14 | +$37 | 1 | Attempts remaining, decremented unconditionally after a marker-triggered request. | `29:A517`, `29:A524`, `29:A557`, `29:A570` |
| Low WRAM mirror | $0000 | 1 | Absolute scratch carries subtype through allocation. Reused separately for vertical sign extension. | `29:ACAD`, `29:ACC4`, `00:D9D0` |
| Low WRAM mirror | $1F26 | 1 | Projectile pass gate sampled before and during the scan. | `80:CECA`, `80:D169`, `80:D197` |
| Low WRAM mirror | $1F27 | 1 | Separate type 3 pass gate. | `80:CEE4`, `80:D1D0` |
| Low WRAM mirror | $1FAD | 1 | Only stage $09 selects the second action row. | `29:A423` |
| Low WRAM mirror | $1E5D | 2 | Camera X. | `00:D85E` |
| Low WRAM mirror | $1E60 | 2 | Camera Y. | `00:D86D` |
| ROM bank $06 | $DA19 | 32 | Two sixteen-byte action rows. Action $02 appears in eight and three columns respectively. Column frequencies are not measured gameplay probabilities. | `29:A43A` |
| ROM bank $06 | $DA39 | 4 | Collision descriptor. Signed center offsets both zero and half extents two on both axes. | `29:AB18` |
| ROM bank $06 | $DA3D | 15 | Heading bytes for ascending subtypes in decimal, 4, 6, 7, 8, 9, 20, 18, 16, 14, 12, 12, 14, 16, 18, 20. | `29:AAC9` |
| ROM bank $06 | $DA4C | 30 | Fifteen signed X/Y pixel pairs. Subtypes 9 and 10 both use heading 12 but start at (-21,41) and (2,40) before reflection. | `29:AAEA`, `29:AB05` |
| ROM bank $06 | $F324 | 4 | One direction row. Two signed 8.8 words, each doubled. Subtype 3 gives horizontal speed of four pixels per call and zero vertical speed. With bit 6 set, subtype 3 starts at body delta (+36,-5) and moves (+4,0) each call. With the bit clear the start is (-36,-5) and the step is (-4,0). | `29:AACF`, `29:AADD` |
| ROM bank $29 | $F807 | 7 | Packed row 103. Type 3, Y $0010, ID $5A, parameter zero and X word $8AD0. The sign bit closes the group and X is $0AD0. | `00:DBA1` |
| ROM bank $06 | $CF95 | 4 | Stage $09 anchors (2560,0). Initial reset writes (2768,0) before intro movement. | `04:BE18`, `04:BE27` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA87` | `60 FB` | `80` | `80:FB60` | `80:D1BE` | Local ID $28 selects this bridge word through the $FA37 table. The $80 bank mirrors $00. |
| `80:FB61` | `A6 AA 29` | encoded | `29:AAA6` | `80:FB60` | Call the handler in bank $29 with the active slot as direct page. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Any nonzero status runs the ordinary path, including status $01. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Status bit 7 permits dispatch, omitting the ordinary coordinate snapshots. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Refresh a nonnegative record only if +$0E bit 7 was already set. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Run the restricted pass for a nonzero $1F26. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | A projectile made later in the type 3 pass misses this scan. |
| `80:CEDD` | `C3 CF` | `80` | `80:CFC3` | `80:CEDC` | Intervening restricted group. |
| `80:CEE2` | `A1 CF` | `80` | `80:CFA1` | `80:CEE1` | Intervening normal group. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Restricted type 3 pass. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Visit type 3 slots after the projectile pass. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Call via the local type 3 word table. |
| `80:FC42` | `1C FE` | `80` | `80:FE1C` | `80:D225` | Type 3 $5A maps to the Violen controller bridge. |
| `80:FE1D` | `95 A2 29` | encoded | `29:A295` | `80:FE1C` | Enter Violen with D set to the type 3 record. |
| `29:A29A` | `9C A8` | `29` | `29:A89C` | `29:A299` | Nonzero parameters enter a separate component path. |
| `29:A2A1` | `AD A2` | `29` | `29:A2AD` | `29:A29E` | Bank $29 word at byte offset $00. Initialization subdispatcher. |
| `29:A2A3` | `AF A3` | `29` | `29:A3AF` | `29:A29E` | Bank $29 word at byte offset $02. Combat. |
| `29:A2A5` | `3D A7` | `29` | `29:A73D` | `29:A29E` | Bank $29 word at byte offset $04. Other body state. |
| `29:A2A7` | `3A A8` | `29` | `29:A83A` | `29:A29E` | Bank $29 word at byte offset $06. Other body state. |
| `29:A2A9` | `3E A8` | `29` | `29:A83E` | `29:A29E` | Bank $29 word at byte offset $08. Other body state. |
| `29:A2AB` | `52 A8` | `29` | `29:A852` | `29:A29E` | Bank $29 word at byte offset $0A. Other body state. |
| `29:A3B0` | `E5 E2 08` | encoded | `08:E2E5` | `29:A3AF` | Common pre-action call. |
| `29:A401` | `13 A4` | `29` | `29:A413` | `29:A3BB` | Bank $29 word at byte offset $00. Pick an action. |
| `29:A403` | `42 A4` | `29` | `29:A442` | `29:A3BB` | Bank $29 word at byte offset $02. Jump leading to the ten-attempt action or state $04. |
| `29:A405` | `AC A4` | `29` | `29:A4AC` | `29:A3BB` | Bank $29 word at byte offset $04. Post-jump branch. |
| `29:A407` | `F1 A4` | `29` | `29:A4F1` | `29:A3BB` | Bank $29 word at byte offset $06. Five-attempt action. |
| `29:A409` | `35 A5` | `29` | `29:A535` | `29:A3BB` | Bank $29 word at byte offset $08. Ten-attempt action. |
| `29:A40B` | `87 A5` | `29` | `29:A587` | `29:A3BB` | Bank $29 word at byte offset $0A. Separate action. |
| `29:A40D` | `F7 A5` | `29` | `29:A5F7` | `29:A3BB` | Bank $29 word at byte offset $0C. Separate action. |
| `29:A40F` | `6B A6` | `29` | `29:A66B` | `29:A3BB` | Bank $29 word at byte offset $0E. Path selected for $09FF & $7F equal to zero. |
| `29:A411` | `79 A6` | `29` | `29:A679` | `29:A3BB` | Bank $29 word at byte offset $10. Stage $09 table alternative. |
| `29:A430` | `42 CB 08` | encoded | `08:CB42` | `29:A42F` | Sample the shared random byte without changing X. |
| `29:A43B` | `19 DA` | `06` | `06:DA19` | `29:A43A` | Two consecutive rows under DBR $06. The stage comparison determines the base. |
| `29:A447` | `4D A4` | `29` | `29:A44D` | `29:A444` | Bank $29 word at byte offset $00. Begin jump action. |
| `29:A449` | `56 A4` | `29` | `29:A456` | `29:A444` | Bank $29 word at byte offset $02. Wait for the sequence marker. |
| `29:A44B` | `8D A4` | `29` | `29:A48D` | `29:A444` | Bank $29 word at byte offset $04. Branch from jump to volley or descent. |
| `29:A454` | `40 AC` | `29` | `29:AC40` | `29:A453` | Select two on the linked body path. |
| `29:A45F` | `BA BC 04` | encoded | `04:BCBA` | `29:A45E` | Face the player and retain that direction for the aerial sequence. |
| `29:A488` | `40 AC` | `29` | `29:AC40` | `29:A487` | Select three and leave substate $04 pending. |
| `29:A48B` | `54 AC` | `29` | `29:AC54` | `29:A48A` | Tick until the marker is set. |
| `29:A494` | `19 D9 00` | encoded | `00:D919` | `29:A493` | Otherwise run the gravity step before checking vertical velocity. |
| `29:A49E` | `42 CB 08` | encoded | `08:CB42` | `29:A49D` | The sampler preserves X=$04. |
| `29:A4F6` | `FC A4` | `29` | `29:A4FC` | `29:A4F3` | Bank $29 word at byte offset $00. Face and begin delay. |
| `29:A4F8` | `0D A5` | `29` | `29:A50D` | `29:A4F3` | Bank $29 word at byte offset $02. Count thirty updates. |
| `29:A4FA` | `1A A5` | `29` | `29:A51A` | `29:A4F3` | Bank $29 word at byte offset $04. Wait for each of five markers. |
| `29:A505` | `BA BC 04` | encoded | `04:BCBA` | `29:A504` | Set or clear direction bit 6 against player X. |
| `29:A50B` | `40 AC` | `29` | `29:AC40` | `29:A50A` | Set selector six for this body and its link. |
| `29:A522` | `AD AC` | `29` | `29:ACAD` | `29:A521` | Try to allocate the projectile. |
| `29:A530` | `40 AC` | `29` | `29:AC40` | `29:A52F` | Restart sequence six. |
| `29:A533` | `54 AC` | `29` | `29:AC54` | `29:A532` | Advance the current sequence. |
| `29:A53A` | `40 A5` | `29` | `29:A540` | `29:A537` | Bank $29 word at byte offset $00. Start delay. |
| `29:A53C` | `4D A5` | `29` | `29:A54D` | `29:A537` | Bank $29 word at byte offset $02. Count ten updates. |
| `29:A53E` | `64 A5` | `29` | `29:A564` | `29:A537` | Bank $29 word at byte offset $04. Wait for each of ten markers. |
| `29:A54B` | `40 AC` | `29` | `29:AC40` | `29:A54A` | Set selector four. |
| `29:A55C` | `40 AC` | `29` | `29:AC40` | `29:A55B` | Switch to selector five. |
| `29:A55F` | `23 AE` | `29` | `29:AE23` | `29:A55E` | Separate conditional request through $00DA97, outside the $1318 pool. |
| `29:A562` | `54 AC` | `29` | `29:AC54` | `29:A561` | Tick the selector. |
| `29:A56E` | `AD AC` | `29` | `29:ACAD` | `29:A56D` | Use the same allocator as action $06. |
| `29:A57D` | `40 AC` | `29` | `29:AC40` | `29:A57C` | Select three. |
| `29:A582` | `40 AC` | `29` | `29:AC40` | `29:A581` | Restart sequence five. |
| `29:A585` | `54 AC` | `29` | `29:AC54` | `29:A584` | Advance the current sequence. |
| `29:AAAB` | `2F AB` | `29` | `29:AB2F` | `29:AAAA` | Jump to the prior visibility test on a later call. |
| `29:AB2C` | `4F AC` | `29` | `29:AC4F` | `29:AB2B` | Initialize selector zero through the local wrapper. |
| `29:AB34` | `67 DB 00` | encoded | `00:DB67` | `29:AB33` | Tail-call the four-word header cleanup. |
| `29:AB3E` | `4F AC` | `29` | `29:AC4F` | `29:AB3D` | Select one only on zero. This does not change the velocity. |
| `29:AB41` | `54 AC` | `29` | `29:AC54` | `29:AB40` | Tick even on the selector-change call. |
| `29:AB44` | `AF D9 00` | encoded | `00:D9AF` | `29:AB43` | Add signed VX to the 16.8 X position and subtract VY from Y. |
| `29:AB48` | `52 D7 08` | encoded | `08:D752` | `29:AB47` | Apply the contact gate after moving and before testing the new camera bounds. |
| `29:AB4C` | `59 D8 00` | encoded | `00:D859` | `29:AB4B` | Tail-call the camera service. A zero result is consumed on a later dispatch. |
| `29:AC50` | `90 C6 08` | encoded | `08:C690` | `29:AC4F` | Pass A and +$16 to the long selector service. |
| `29:AC55` | `73 C6 08` | encoded | `08:C673` | `29:AC54` | Run the shared sequence tick on D. |
| `29:AACA` | `3D DA` | `06` | `06:DA3D` | `29:AAC9` | Heading bytes under normal DBR $06. |
| `29:AAD0` | `24 F3` | `06` | `06:F324` | `29:AACF` | Direction rows in bank $06, four bytes per row. |
| `29:AADE` | `26 F3` | `06` | `06:F326` | `29:AADD` | Second word of each direction row. |
| `29:AAEB` | `4C DA` | `06` | `06:DA4C` | `29:AAEA` | Interleaved signed displacement bytes. |
| `29:AB06` | `4D DA` | `06` | `06:DA4D` | `29:AB05` | Y displacement byte within the pair. |
| `29:AB19` | `39 DA` | `06` | `06:DA39` | `29:AB18` | Immediate short pointer copied to +$20, consumed under DBR $06. |
| `29:ACB1` | `1C DB 00` | encoded | `00:DB1C` | `29:ACB0` | Search $40-byte headers in ascending order. The allocator returns with M8 and X16. |
| `29:ACB9` | `1E 85 00` | encoded | `00:851E` | `29:ACB8` | Issue request $71 while D still names the parent and X holds the child address. |
| `29:ACD2` | `D4 E2 08` | encoded | `08:E2D4` | `29:ACD1` | Copy just the two integer position words under M16 and X16. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Bank $00 word at byte offset $00. Queue selector $00. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Bank $00 word at byte offset $02. Queue selector $02. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Bank $00 word at byte offset $04. Queue selector $04. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Bank $00 word at byte offset $06. Queue selector $06. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Bank $00 word at byte offset $08. Queue selector $08. |
| `00:D899` | `9B D8` | `00` | `00:D89B` | `00:D88C` | Bank $00 word at byte offset $0A. Negative-selector fallback or explicit $0A. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Test the player at $09D8 with word indexes. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Forward overlap to the player response path. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Call the same overlap service with a different X. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Nonzero alternative response. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Use the $0CD2 zero response. |
| `29:D3E3` | `0C F5` | `29` | `29:F50C` | `00:DBA1` | Stage $09 source stream. Record 103 at $29:F807 identifies the parent. |
| `29:A2B2` | `BE A2` | `29` | `29:A2BE` | `29:A2AF` | Bank $29 word at byte offset $00. Setup. |
| `29:A2B4` | `16 A3` | `29` | `29:A316` | `29:A2AF` | Bank $29 word at byte offset $02. Intro movement. |
| `29:A2B6` | `3F A3` | `29` | `29:A33F` | `29:A2AF` | Bank $29 word at byte offset $04. Intro marker. |
| `29:A2B8` | `70 A3` | `29` | `29:A370` | `29:A2AF` | Bank $29 word at byte offset $06. Intro wait. |
| `29:A2BA` | `82 A3` | `29` | `29:A382` | `29:A2AF` | Bank $29 word at byte offset $08. Intro progression. |
| `29:A2BC` | `95 A3` | `29` | `29:A395` | `29:A2AF` | Bank $29 word at byte offset $0A. Final intro branch. |
| `29:A2F1` | `0B BE 04` | encoded | `04:BE0B` | `29:A2F0` | Use the stage-indexed coordinate reset. The placement coordinates alone do not give the launch origin. |
| `29:A2F7` | `59 AC` | `29` | `29:AC59` | `29:A2F6` | Try to allocate the linked $5A record. |
| `29:A2FA` | `7B AC` | `29` | `29:AC7B` | `29:A2F9` | Request a separate component group via the $00DA97 pool. |
| `29:A2FF` | `40 AC` | `29` | `29:AC40` | `29:A2FE` | Selector three enters the parent-only prefix. |
| `29:AC5A` | `E5 DA 00` | encoded | `00:DAE5` | `29:AC59` | Request a distinct type 3 slot. |
| `29:AC6F` | `D4 E2 08` | encoded | `08:E2D4` | `29:AC6E` | Copy integer origin. |
| `04:BE19` | `71 CF` | `06` | `06:CF71` | `04:BE18` | Stage X anchor under DBR $06. |
| `04:BE28` | `73 CF` | `06` | `06:CF73` | `04:BE27` | Stage Y anchor under DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:FB60

Bank-local bridge to the common controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FB60   8   8   JSL $29AAA6       ; Call the handler in bank $29 with the active slot as direct page.
80:FB64   8   8   RTS               ; Return from the local bridge after the long call.
```

### 80:D15A

Normal eight-slot pass, ascending direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; First projectile header at $1318.
80:D15F  16   8   TCD               ; Use the header address as D for this slot.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169
80:D166   8   8   JSR $D1AA         ; Any nonzero status runs the ordinary path, including status $01.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; If $1F26 changed during the call, finish through the restricted pass.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Advance one $40-byte record.
80:D174  16   8   CMP #$1518        ; $1518 is exclusive.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted pass with the same base and limit.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; Nonnegative occupied slots skip their controller.
80:D18A   8   8   JSR $D1B4         ; Status bit 7 permits dispatch, omitting the ordinary coordinate snapshots.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Update visibility selectively and test the pass mode again.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197
80:D193   8   8   JSL $00D859       ; Refresh a nonnegative record only if +$0E bit 7 was already set.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If the gate cleared, join normal iteration before advancing.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot integer coordinates and dispatch the slot-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Pre-update X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Pre-update Y.
80:D1B4  16   8   SEP #$20          ; Also entered from the restricted pass.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit 7, so the controller still sees the low seven bits.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; An eight-bit X holds twice +$0A. The bridge table uses words in the program bank.
```

### 80:CECA

Choose the projectile pass before type 3.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero selects the ordinary pass.
80:CECF   8   8   JSR $D17C         ; Run the restricted pass for a nonzero $1F26.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Advance projectiles and test the intervening group.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; A projectile made later in the type 3 pass misses this scan.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1
80:CEDC   8   8   JSR $CFC3         ; Intervening restricted group.
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Choose type 3 independently.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1         ; Intervening normal group.
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE
80:CEE9   8   8   JSR $D1E3         ; Restricted type 3 pass.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Normal parent scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Visit type 3 slots after the projectile pass.
```

### 80:D1C1

Type 3 uses a distinct fifteen-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First parent slot is $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Call via the local type 3 word table.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Exclusive upper bound $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Parent type 3 dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Twice ID $5A addresses $FC42 in this table.
```

### 80:FE1C

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE1C   8   8   JSL $29A295       ; Enter Violen with D set to the type 3 record.
80:FE20   8   8   RTS
```

### 29:A295

Separate parent and attached records.

```asm
; Source    M   X   Instruction       Interpretation
29:A295   8   8   LDA $0B
29:A297   8   8   BEQ $29:A29C      ; Parameter zero selects the body.
29:A299   8   8   JMP $A89C         ; Nonzero parameters enter a separate component path.
```

### 29:A29C

Body state lookup.

```asm
; Source    M   X   Instruction       Interpretation
29:A29C   8   8   LDX $01
29:A29E   8   8   JMP ($A2A1,X)     ; Use +$01 directly as a byte offset. Combat uses $02.
```

### 29:A3AF

Combat action lookup.

```asm
; Source    M   X   Instruction       Interpretation
29:A3AF   8   8   JSL $08E2E5       ; Common pre-action call.
29:A3B3   8   8   LDA $7F834E
29:A3B7   8   8   STA $11
29:A3B9   8   8   LDX $02
29:A3BB   8   8   JSR ($A401,X)     ; Dispatch by the even byte offset in +$02. State $06 and state $08 can both enter $ACAD.
```

### 29:A413

Bypass the action sample on the zero test.

```asm
; Source    M   X   Instruction       Interpretation
29:A413   8   8   LDA $09FF
29:A416   8   8   AND #$7F
29:A418   8   8   BNE $29:A421      ; Only a nonzero masked value reaches the table.
29:A41A   8   8   LDA #$0E
29:A41C   8   8   STA $02           ; Otherwise enter action $0E with a cleared substate.
29:A41E   8   8   STZ $03
29:A420   8   8   RTS
```

### 29:A421

Choose one of two sixteen-byte action rows.

```asm
; Source    M   X   Instruction       Interpretation
29:A421   8   8   LDA #$00
29:A423   8   8   LDX $1FAD
29:A426   8   8   CPX #$09
29:A428   8   8   BNE $29:A42C      ; Use the second row only on stage $09.
29:A42A   8   8   LDA #$10
29:A42C   8   8   STA $0000
29:A42F   8   8   JSL $08CB42       ; Sample the shared random byte without changing X.
29:A433   8   8   AND #$0F          ; Use its low nibble as the column.
29:A435   8   8   CLC
29:A436   8   8   ADC $0000
29:A439   8   8   TAX
29:A43A   8   8   LDA $DA19,X       ; DBR $06. Row zero has action $06 at columns 4 and 9. Row one has none. Neither row contains $08.
29:A43D   8   8   STA $02
29:A43F   8   8   STZ $03           ; Enter the selected action at substate zero.
29:A441   8   8   RTS
```

### 29:A442

Action $02 subdispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:A442   8   8   LDX $03
29:A444   8   8   JMP ($A447,X)     ; Direct substate offsets $00, $02 and $04.
```

### 29:A44D

Set up action $02.

```asm
; Source    M   X   Instruction       Interpretation
29:A44D   8   8   LDA #$02
29:A44F   8   8   STA $03
29:A451   8   8   LDA #$02
29:A453   8   8   JMP $AC40         ; Select two on the linked body path.
```

### 29:A456

Orient and launch on a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
29:A456   8   8   LDA $0F
29:A458   8   8   BPL $29:A48A      ; If the marker is clear, continue the existing sequence.
29:A45A   8   8   LDA #$04
29:A45C   8   8   STA $03
29:A45E   8   8   JSL $04BCBA       ; Face the player and retain that direction for the aerial sequence.
29:A462   8   8   REP #$20
29:A464  16   8   LDA $09DD
29:A467  16   8   SEC
29:A468  16   8   SBC $05
29:A46A  16   8   BPL $29:A470
29:A46C  16   8   EOR #$FFFF
29:A46F  16   8   INC A
29:A470  16   8   AND #$00FF        ; Keep the low byte of the absolute X difference before doubling.
29:A473  16   8   ASL A
29:A474  16   8   BIT $33
29:A476  16   8   BVS $29:A47C      ; Use the same +$34 bit 6 convention as the projectile.
29:A478  16   8   EOR #$FFFF
29:A47B  16   8   INC A
29:A47C  16   8   STA $1A
29:A47E  16   8   LDA #$0860
29:A481  16   8   STA $1C           ; Start upward at $0860.
29:A483  16   8   SEP #$20
29:A485   8   8   LDA #$03
29:A487   8   8   JMP $AC40         ; Select three and leave substate $04 pending.
```

### 29:A48A

Continue waiting.

```asm
; Source    M   X   Instruction       Interpretation
29:A48A   8   8   JMP $AC54         ; Tick until the marker is set.
```

### 29:A48D

The jump can lead to the ten-attempt action in either stage row.

```asm
; Source    M   X   Instruction       Interpretation
29:A48D   8   8   LDA $2B
29:A48F   8   8   BIT #$08
29:A491   8   8   BNE $29:A49B      ; Bit 3 goes directly to the branch sample.
29:A493   8   8   JSL $00D919       ; Otherwise run the gravity step before checking vertical velocity.
29:A497   8   8   LDA $1D
29:A499   8   8   BPL $29:A4AB      ; Wait while the high byte is nonnegative.
29:A49B   8   8   LDX #$04
29:A49D   8   8   JSL $08CB42       ; The sampler preserves X=$04.
29:A4A1   8   8   AND #$01
29:A4A3   8   8   BNE $29:A4A7      ; Odd retains $04. Even chooses $08.
29:A4A5   8   8   LDX #$08
29:A4A7   8   8   STX $02           ; Install the next action at substate zero.
29:A4A9   8   8   STZ $03
29:A4AB   8   8   RTS
```

### 29:A4F1

Action $06 subdispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:A4F1   8   8   LDX $03
29:A4F3   8   8   JMP ($A4F6,X)     ; Select a bank-local word by +$03.
```

### 29:A4FC

Start the five-attempt sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:A4FC   8   8   LDA #$02
29:A4FE   8   8   STA $03
29:A500   8   8   LDA #$1E
29:A502   8   8   STA $33           ; Load the thirty-call delay.
29:A504   8   8   JSL $04BCBA       ; Set or clear direction bit 6 against player X.
29:A508   8   8   LDA #$06
29:A50A   8   8   JMP $AC40         ; Set selector six for this body and its link.
```

### 29:A50D

Countdown without a sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
29:A50D   8   8   DEC $33
29:A50F   8   8   BNE $29:A519      ; No action on nonzero.
29:A511   8   8   LDA #$04
29:A513   8   8   STA $03
29:A515   8   8   LDA #$05
29:A517   8   8   STA $37           ; Arm five attempts starting on a future dispatch.
29:A519   8   8   RTS
```

### 29:A51A

Action $06 emits subtypes $04 down to $00.

```asm
; Source    M   X   Instruction       Interpretation
29:A51A   8   8   LDA $0F
29:A51C   8   8   BPL $29:A532      ; Nonnegative markers only tick the sequence.
29:A51E   8   8   LDA $37
29:A520   8   8   DEC A             ; Pass remaining attempts minus one in A.
29:A521   8   8   JSR $ACAD         ; Try to allocate the projectile.
29:A524   8   8   DEC $37           ; Consume the attempt even if the pool was full.
29:A526   8   8   BNE $29:A52D
29:A528   8   8   STZ $02           ; Return to the action picker after the fifth attempt.
29:A52A   8   8   STZ $03
29:A52C   8   8   RTS
```

### 29:A52D

More attempts remain.

```asm
; Source    M   X   Instruction       Interpretation
29:A52D   8   8   LDA #$06
29:A52F   8   8   JMP $AC40         ; Restart sequence six.
```

### 29:A532

No marker yet.

```asm
; Source    M   X   Instruction       Interpretation
29:A532   8   8   JMP $AC54         ; Advance the current sequence.
```

### 29:A535

Action $08 subdispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:A535   8   8   LDX $03
29:A537   8   8   JMP ($A53A,X)     ; Select a bank-local word by +$03.
```

### 29:A540

Start the ten-attempt sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:A540   8   8   LDA #$02
29:A542   8   8   STA $03
29:A544   8   8   LDA #$0A
29:A546   8   8   STA $33           ; Load ten ticks.
29:A548   8   8   LDA #$04
29:A54A   8   8   JMP $AC40         ; Set selector four.
```

### 29:A54D

Arm the longer volley.

```asm
; Source    M   X   Instruction       Interpretation
29:A54D   8   8   DEC $33
29:A54F   8   8   BNE $29:A55E      ; Branch away until the delay reaches zero.
29:A551   8   8   LDA #$04
29:A553   8   8   STA $03
29:A555   8   8   LDA #$0A
29:A557   8   8   STA $37           ; Set ten attempts.
29:A559   8   8   LDA #$05
29:A55B   8   8   JMP $AC40         ; Switch to selector five.
```

### 29:A55E

Delay still running.

```asm
; Source    M   X   Instruction       Interpretation
29:A55E   8   8   JSR $AE23         ; Separate conditional request through $00DA97, outside the $1318 pool.
29:A561   8   8   JMP $AC54         ; Tick the selector.
```

### 29:A564

Action $08 emits subtypes $0E down to $05.

```asm
; Source    M   X   Instruction       Interpretation
29:A564   8   8   LDA $0F
29:A566   8   8   BPL $29:A584      ; Wait for bit 7 of the current marker.
29:A568   8   8   LDA $37
29:A56A   8   8   CLC
29:A56B   8   8   ADC #$04          ; Add four to the remaining count before the attempt.
29:A56D   8   8   JSR $ACAD         ; Use the same allocator as action $06.
29:A570   8   8   DEC $37           ; Pool exhaustion also consumes an attempt here.
29:A572   8   8   BNE $29:A57F
29:A574   8   8   LDA #$04
29:A576   8   8   STA $02           ; After attempt ten enter action $04.
29:A578   8   8   STZ $03
29:A57A   8   8   LDA #$03
29:A57C   8   8   JMP $AC40         ; Select three.
```

### 29:A57F

More attempts remain.

```asm
; Source    M   X   Instruction       Interpretation
29:A57F   8   8   LDA #$05
29:A581   8   8   JMP $AC40         ; Restart sequence five.
```

### 29:A584

No marker yet.

```asm
; Source    M   X   Instruction       Interpretation
29:A584   8   8   JMP $AC54         ; Advance the current sequence.
```

### 29:AC40

Parent-only prefix to the selector service.

```asm
; Source    M   X   Instruction       Interpretation
29:AC40   8   8   REP #$10
29:AC42   8  16   LDX $0C           ; Read a word link from the parent.
29:AC44   8  16   STA $0034,X       ; Pass the selector to linked +$34 and clear its two state bytes.
29:AC47   8  16   STZ $0002,X
29:AC4A   8  16   STZ $0003,X
29:AC4D   8  16   SEP #$10          ; Fall into $AC4F. Projectile selector calls enter there directly, bypassing link access.
```

### 04:BCBA

Resolve the direction used by the launch snapshots.

```asm
; Source    M   X   Instruction       Interpretation
04:BCBA   8   8   LDA #$40
04:BCBC   8   8   TRB $34           ; Clear only bit 6.
04:BCBE   8   8   REP #$20
04:BCC0  16   8   LDX #$00
04:BCC2  16   8   LDA $09DD
04:BCC5  16   8   CMP $05
04:BCC7  16   8   BCC $04:BCCB      ; Unsigned player X below the body leaves the bit clear.
04:BCC9  16   8   LDX #$40
04:BCCB  16   8   SEP #$20
04:BCCD   8   8   TXA
04:BCCE   8   8   TSB $34           ; Set bit 6 for player X greater than or equal to body X.
04:BCD0   8   8   RTL
```

### 08:CB42

Sample the shared random word without altering X.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A             ; Form three times the old word modulo 65536.
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Replace the high byte with the high byte of the product.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Return the low byte of that new high byte plus the old low byte.
08:CB5A   8   8   PLP               ; Restore flags. The callers each mask A explicitly.
```

### 08:CB5B

Return to the action sampler.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; Both shown calls arrive in byte mode.
```

### 29:AAA6

First call versus all later calls.

```asm
; Source    M   X   Instruction       Interpretation
29:AAA6   8   8   LDX $01           ; Only the zero/nonzero distinction matters for +$01.
29:AAA8   8   8   BEQ $29:AAAD
29:AAAA   8   8   JMP $AB2F         ; Jump to the prior visibility test on a later call.
```

### 29:AAAD

Resolve the two subtype tables and start selector zero. No integration yet.

```asm
; Source    M   X   Instruction       Interpretation
29:AAAD   8   8   INC $01           ; Reserve nonzero +$01 until common cleanup.
29:AAAF   8   8   LDA $7F827C       ; Copy the current runtime resource byte.
29:AAB3   8   8   STA $18
29:AAB5   8   8   LDA $7F837C       ; Copy the separate flag byte.
29:AAB9   8   8   STA $11
29:AABB   8   8   STZ $30           ; Clear +$30.
29:AABD   8   8   LDA #$02
29:AABF   8   8   STA $26           ; Write two into three independent bytes.
29:AAC1   8   8   STA $28
29:AAC3   8   8   STA $27
29:AAC5   8   8   REP #$20
29:AAC7  16   8   LDX $0B           ; The index is still eight bits after REP #$20.
29:AAC9  16   8   LDA $DA3D,X       ; Under DBR $06 the heading table has one byte per subtype. The word read also fetches its neighbor.
29:AACC  16   8   ASL A
29:AACD  16   8   ASL A
29:AACE  16   8   TAX               ; TAX keeps only the low eight bits of four times that word. Thus only six heading bits affect X.
29:AACF  16   8   LDA $F324,X       ; Read horizontal 8.8 speed from row X / 4 and double it.
29:AAD2  16   8   ASL A
29:AAD3  16   8   BIT $33           ; M16 BIT takes V from bit 6 of +$34, the high byte of this unaligned word.
29:AAD5  16   8   BVS $29:AADB      ; Keep doubled VX for a set bit. Otherwise take its two's complement.
29:AAD7  16   8   EOR #$FFFF
29:AADA  16   8   INC A
29:AADB  16   8   STA $1A
29:AADD  16   8   LDA $F326,X       ; Vertical motion uses the other component, doubled without reflection.
29:AAE0  16   8   ASL A
29:AAE1  16   8   STA $1C
29:AAE3  16   8   LDA $0B
29:AAE5  16   8   AND #$00FF        ; Remove the overread of +$0C before scaling the subtype by two.
29:AAE8  16   8   ASL A
29:AAE9  16   8   TAX
29:AAEA  16   8   LDA $DA4C,X       ; Read a signed X pixel delta and discard its neighbor.
29:AAED  16   8   AND #$00FF
29:AAF0  16   8   BIT #$0080
29:AAF3  16   8   BEQ $29:AAF8
29:AAF5  16   8   ORA #$FF00        ; Sign-extend the low byte.
29:AAF8  16   8   BIT $33
29:AAFA  16   8   BVC $29:AB00      ; Reflect X displacement on a set direction bit, opposite to the velocity negation condition.
29:AAFC  16   8   EOR #$FFFF
29:AAFF  16   8   INC A
29:AB00  16   8   CLC
29:AB01  16   8   ADC $05
29:AB03  16   8   STA $05           ; Move the integer origin without rewriting the fraction.
29:AB05  16   8   LDA $DA4D,X       ; Second byte of the displacement pair. Again only the low byte survives.
29:AB08  16   8   AND #$00FF
29:AB0B  16   8   BIT #$0080
29:AB0E  16   8   BEQ $29:AB13
29:AB10  16   8   ORA #$FF00        ; Sign-extend Y independently.
29:AB13  16   8   CLC
29:AB14  16   8   ADC $08
29:AB16  16   8   STA $08           ; Positive displacement is downward.
29:AB18  16   8   LDA #$DA39
29:AB1B  16   8   STA $20           ; Install the short contact descriptor in the normal data bank.
29:AB1D  16   8   SEP #$20
29:AB1F   8   8   LDA #$1E
29:AB21   8   8   STA $33           ; Thirty later admitted calls until selector one.
29:AB23   8   8   STA $0E           ; Also seed the visibility byte. Subsequent camera checks replace this value.
29:AB25   8   8   LDA #$7A
29:AB27   8   8   STA $16           ; Set control sequence family $7A.
29:AB29   8   8   LDA #$00
29:AB2B   8   8   JSR $AC4F         ; Initialize selector zero through the local wrapper.
29:AB2E   8   8   RTL               ; This exit bypasses integration, contact and the camera check.
```

### 29:AB2F

Retire before motion if the preceding visibility result has no low bits.

```asm
; Source    M   X   Instruction       Interpretation
29:AB2F   8   8   LDA $0E
29:AB31   8   8   BNE $29:AB37      ; The dispatcher has already cleared bit 7.
29:AB33   8   8   JML $00DB67       ; Tail-call the four-word header cleanup.
```

### 29:AB37

Advance active shot in countdown, control, motion, contact and camera order.

```asm
; Source    M   X   Instruction       Interpretation
29:AB37   8   8   DEC $33           ; Byte predecrement. There is no reload here.
29:AB39   8   8   BNE $29:AB40
29:AB3B   8   8   LDA #$01
29:AB3D   8   8   JSR $AC4F         ; Select one only on zero. This does not change the velocity.
29:AB40   8   8   JSR $AC54         ; Tick even on the selector-change call.
29:AB43   8   8   JSL $00D9AF       ; Add signed VX to the 16.8 X position and subtract VY from Y.
29:AB47   8   8   JSL $08D752       ; Apply the contact gate after moving and before testing the new camera bounds.
29:AB4B   8   8   JML $00D859       ; Tail-call the camera service. A zero result is consumed on a later dispatch.
```

### 29:AC4F

Local selector entry shared by parent and child.

```asm
; Source    M   X   Instruction       Interpretation
29:AC4F   8   8   JSL $08C690       ; Pass A and +$16 to the long selector service.
29:AC53   8   8   RTS
```

### 29:AC54

Local progress entry.

```asm
; Source    M   X   Instruction       Interpretation
29:AC54   8   8   JSL $08C673       ; Run the shared sequence tick on D.
29:AC58   8   8   RTS
```

### 29:ACAD

Violen body requests a free $1318-pool slot.

```asm
; Source    M   X   Instruction       Interpretation
29:ACAD   8   8   STA $0000         ; Save the caller's subtype as absolute scratch, distinct from D+$00 of the body.
29:ACB0   8   8   JSL $00DB1C       ; Search $40-byte headers in ascending order. The allocator returns with M8 and X16.
```

### 29:ACB4

Populate the allocated slot only on success.

```asm
; Source    M   X   Instruction       Interpretation
29:ACB4   8  16   BNE $29:ACD5      ; No free record returns A=1, Z clear. Skip all writes to the child and the request.
29:ACB6   8  16   LDA #$71
29:ACB8   8  16   JSL $00851E       ; Issue request $71 while D still names the parent and X holds the child address.
29:ACBC   8  16   INC $0000,X       ; Increment the low status byte of the free word, producing $01.
29:ACBF   8  16   LDA #$28
29:ACC1   8  16   STA $000A,X       ; ID $28 is local to table $FA37.
29:ACC4   8  16   LDA $0000
29:ACC7   8  16   STA $000B,X       ; Write the staged subtype before reusing absolute scratch.
29:ACCA   8  16   LDA $34
29:ACCC   8  16   STA $0034,X       ; Snapshot the parent's direction. No follow-up owner lookup is required here.
29:ACCF   8  16   REP #$20
29:ACD1  16  16   JSL $08E2D4       ; Copy just the two integer position words under M16 and X16.
```

### 29:ACD5

Restore both byte widths on either result.

```asm
; Source    M   X   Instruction       Interpretation
29:ACD5  16  16   SEP #$30          ; Successful entry has M16. Failure has M8 and executes the same SEP.
29:ACD7   8   8   RTS
```

### 00:DB1C

Allocate by testing a whole header word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Use the first of eight $40-byte projectile slots.
00:DB21  16  16   LDA $0000,X       ; Both status and state must be zero.
00:DB24  16  16   BEQ $00:DAFF      ; The match rejoins a shared successful return with X still pointing to the record.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Stop before $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Nonzero indicates exhaustion. Do not dereference X.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocator return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while preserving sixteen-bit indexes.
00:DB01   8  16   RTL
```

### 08:E2D4

Copy integer origin from D to the allocated address.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; X pixel word only. Fraction +$04 is untouched.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Y pixel word only. Fraction +$07 is untouched.
08:E2DE  16  16   RTL
```

### 00:DB67

Release the slot with four word clears.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Make status and state reusable.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Remove visibility and current sequence flags.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. No position reset occurs here.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D9AF

Signed velocity integration with independent carries.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Select a word accumulator and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add VX at the fraction byte, eight fraction bits per pixel.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate both the sign extension and carry to the high X byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract VY, making positive vertical values move up.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000         ; Negative VY extends to $FF in absolute scratch.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Apply sign and borrow to the high Y byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore incoming status.
```

### 00:D9E2

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; This call originated in byte mode.
```

### 00:D859

Check current integer coordinates against the camera.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject if unsigned (x - cameraX + 32) modulo 65536 is at least 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Keep if unsigned (y - cameraY + 16) modulo 65536 is below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility without releasing the slot here.
00:D87D   8   8   RTL
```

### 00:D87E

Admit the visible slot and choose its queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; The next dispatch leaves $01 after clearing bit 7.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; A negative queue selector becomes $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by even byte offset without another scale.
```

### 08:D752

Check contact eligibility and select the player when both alternative flags are clear.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 skips contact.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; This reads the prior visibility result, before the new position is tested.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A nonzero global gate bypasses the candidate lookup.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Use the alternate candidate when either $0A62 or $0A60 is nonzero.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Test the player at $09D8 with word indexes.
08:D772   8  16   BCC $08:D795      ; Carry clear means no overlap.
08:D774   8  16   JMP $D963         ; Forward overlap to the player response path.
```

### 08:D777

Check the alternative $0CC8 record.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; A missing alternative does not fall back to the player here.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Reject this candidate if $0CF8 is nonzero.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Call the same overlap service with a different X.
08:D788   8  16   BCC $08:D795      ; Skip response if clear.
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Route by $0CD2 only on overlap.
08:D78F   8  16   JMP $DA72         ; Nonzero alternative response.
```

### 08:D792

Alternative zero branch.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Use the $0CD2 zero response.
```

### 08:D795

No accepted candidate.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Narrow indexes and return zero in byte A.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D7D0

No contact field.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Force both widths to eight bits and return zero.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 00:8036

Baseline data bank for subsequent absolute reads.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Install byte widths before pushing a bank byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DBR becomes $06.
```

### 00:DB94

Select the parent placement stream in a different bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Temporarily use bank $29 for stage data.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A             ; Double the zero-based stage number, not the actor ID.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Read the little-endian stream address.
00:DBA4  16   8   STA $10           ; Save the address at direct page zero.
```

### 29:A2AD

Body initialization subdispatcher.

```asm
; Source    M   X   Instruction       Interpretation
29:A2AD   8   8   LDX $02
29:A2AF   8   8   JMP ($A2B2,X)     ; Offset zero enters setup.
```

### 29:A2E9

Body setup constructs its link before selecting the first sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:A2E9   8   8   REP #$20
29:A2EB  16   8   LDA #$DA05
29:A2EE  16   8   STA $20           ; Store the body descriptor separately from the projectile's.
29:A2F0  16   8   JSL $04BE0B       ; Use the stage-indexed coordinate reset. The placement coordinates alone do not give the launch origin.
29:A2F4  16   8   SEP #$20
29:A2F6   8   8   JSR $AC59         ; Try to allocate the linked $5A record.
29:A2F9   8   8   JSR $AC7B         ; Request a separate component group via the $00DA97 pool.
29:A2FC   8   8   LDA #$03
29:A2FE   8   8   JSR $AC40         ; Selector three enters the parent-only prefix.
```

### 29:AC59

Parent link constructor.

```asm
; Source    M   X   Instruction       Interpretation
29:AC59   8   8   JSL $00DAE5       ; Request a distinct type 3 slot.
```

### 29:AC5D

On success initialize the attached role.

```asm
; Source    M   X   Instruction       Interpretation
29:AC5D   8  16   BNE $29:AC78      ; Failure skips role and link stores.
29:AC5F   8  16   INC $0000,X
29:AC62   8  16   LDA #$5A
29:AC64   8  16   STA $000A,X       ; Use the same parent ID.
29:AC67   8  16   LDA #$02
29:AC69   8  16   STA $000B,X       ; Parameter two chooses the component branch at $29:A299.
29:AC6C   8  16   REP #$20
29:AC6E  16  16   JSL $08E2D4       ; Copy integer origin.
29:AC72  16  16   TDC
29:AC73  16  16   STA $000C,X       ; Store the body address in the component.
29:AC76  16  16   STX $0C           ; Store the component address in the body.
```

### 29:AC78

Restore byte widths on both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
29:AC78  16  16   SEP #$30          ; The failure edge already has byte A.
29:AC7A   8   8   RTS
```

### 04:BE0B

Reset the body coordinates using stage records.

```asm
; Source    M   X   Instruction       Interpretation
04:BE0B  16   8   TDC
04:BE0C  16   8   STA $1F1F         ; Record the current direct page.
04:BE0F  16   8   LDA $1FAD
04:BE12  16   8   AND #$00FF
04:BE15  16   8   ASL A
04:BE16  16   8   ASL A
04:BE17  16   8   TAX               ; Four-byte stride per stage.
04:BE18  16   8   LDA $CF71,X
04:BE1B  16   8   STA $1E6E
04:BE1E  16   8   STA $1E70
04:BE21  16   8   CLC
04:BE22  16   8   ADC #$00D0
04:BE25  16   8   STA $05           ; Place the body $D0 pixels beyond the stage anchor.
04:BE27  16   8   LDA $CF73,X
04:BE2A  16   8   STA $1E78
04:BE2D  16   8   STA $1E7E
04:BE30  16   8   STA $08           ; Use the stage Y word directly.
```

### 08:D963

Initial player response to accepted overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; Skip the positive-response path on zero.
08:D967   8  16   BMI $08:D95E      ; Also skip it on a negative contact byte.
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62         ; Increment one of the gate bytes used by the next contact test.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Stage the original contact byte in absolute scratch before conditional adjustments.
08:D97E   8  16   STZ $0001
```

### 08:D95E

Skipped positive response.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; Restore byte indexes and return one.
08:D960   8   8   LDA #$01
08:D962   8   8   RTL
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`

## Open questions

- Static analysis only. The jump branch and the two row counts constrain possible choices. Timing, random history, camera paths, simultaneous vacancies and actual successful shot counts still need observation.
- The shown stores leave position fractions and queue selector untouched. Prior contents and any external clearing remain open. The linked component failure branch skips pointer initialization and later link access needs runtime confirmation.
- No claim of complete boss coverage, final contact damage or exhaustive indirect producers. Dispatcher addresses in bank $80 mirror bank $00. Absolute table interpretations assume the ordinary $06 data bank. The apparent ID match at $08:AB11 follows $00:DA97 and belongs to a different pool.
