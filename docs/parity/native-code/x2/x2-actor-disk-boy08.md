# X2 — Disk Boy 08, shield handoff and the remaining flight budget

X2 USA 637079014421563283cded6aeaa0604597b2e33c. All six bank $05 spans in the receipt match. In the thirteen streams addressed by $29:D3D1, type 3 ID $49 appears 18 times, all subtype zero. Stage $01 has six, $08 has seven and $0B has five. No direct type 3 $4A occurs. The first body at $29:D64E (720,896) agrees with the supplied capture. The linked child is created through $05:8E65. Body $49 publishes a one-byte disk flag shared by all its disks. The existing actors CSV records both $1318 and $1358 active on frame 17179. At 17182 owner $0DD8 has +$38 zero while $1358 is still active. At 17279 the same pattern leaves $1318 active. The chooser never consults the flag. DiskBoyProjectile.OnDeath also clears a single boolean, but uses an entity reference whereas $05:9088 accepts any current $49 at the saved address. The shield separately checks occupation, ID and mode. With no cull, let k be the movement update that first passes X. Both directions brake for 43 updates before clamping. Their displacement magnitude is (43*1024 - 24*946)/256 = 83.3125 pixels. The disk rises 7568 subpixels while braking and another 6600 during 30 vertical updates. Aiming occurs on k+73 if k<=27. At most max(0,27-k) moves use that vector, including the expiry move. The three captured transitions give k=20,13,13. Applying the direction lookup to the recorded positions at 17175, 17265 and 17362 reproduced both velocity words on all three updates. X2ActorDispatcher checks the native slot pools and also rejects a spawn when fewer than nine engine entity positions remain. DiskBoyControl releases the body on shield allocation failure while the original sets mode 4 and waits for another visit. Bank $06 data references use the ordinary startup DBR, and program-bank tables use low LoROM mirrors. This is a static review with retained fixture checks.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Common actor slot | +$00 | 1 | Occupied flag, initialized from a free zero word. | `05:8E68`, `05:8FDC` |
| Common actor slot | +$01 | 1 | Lifecycle in even offsets. Body supports 0/2/4/6, shield 0/2/4, disk 0/2. | `05:8C1F`, `05:8C74`, `05:8CBC`, `05:8E83`, `05:8ED5`, `05:8FE8`, `05:8FFB`, `05:9054` |
| Common actor slot | +$02 | 1 | Action byte. Body choose/wait/throw/hop, shield held/return, disk pass/brake/coast/flight. | `05:8C83`, `05:8D3D`, `05:8ECA`, `05:8EFA`, `05:9066`, `05:90C6`, `05:9115`, `05:913D` |
| Common actor slot | +$03 | 1 | Nested step. Zero on the body causes immediate redispatch. Shield steps execute on separate visible visits unless code falls through. | `05:8C88`, `05:8D40`, `05:8DAE`, `05:8DED`, `05:8EFF`, `05:8F85` |
| Common actor slot | +$04 | 3 | World X. Fraction then integer word. Only the disk explicitly clears the fraction on initialization. | `05:8F20`, `05:8FC1`, `05:902F`, `05:903C`, `05:90AA` |
| Common actor slot | +$07 | 3 | World Y. The shield keeps its own low byte on follow and attachment. | `05:8FB1`, `05:8FC6`, `05:9038`, `05:903E` |
| Common actor slot | +$0A | 1 | Enemy or projectile ID, interpreted within the pool. | `05:8E65`, `05:8FE1`, `05:9088` |
| Common actor slot | +$0F | 1 | Animation flags, bit 7 completes body poses. Shield uses the lower seven owner bits to select a word. | `05:8D81`, `05:8DC8`, `05:8E48`, `05:8F9D` |
| Common actor slot | +$11 | 1 | Attribute bit 6 selects right. Word BIT at +$10 tests this same bit through V. | `05:8E77`, `05:8F11`, `05:8FD3`, `05:901D`, `05:90FB` |
| Common actor slot | +$12 | 1 | Draw selector. Shield 0, body 2, disk 4. | `05:8C46`, `05:8E92`, `05:9050` |
| Common actor slot | +$1A | 2 | Signed horizontal speed in 1/256 pixel units per update. | `05:8DFC`, `05:8EA3`, `05:9027`, `05:90D9`, `05:90E9`, `05:912D` |
| Common actor slot | +$1C | 2 | Signed upward speed in 1/256 pixel units per update. Subtracted from screen-down Y. | `05:8E01`, `05:8F25`, `05:9029`, `05:90F3`, `05:9133` |
| Common actor slot | +$1E | 1 | Vertical increment magnitude. Body $40, shield $18, disk 8 with sign set by phase. | `05:8E09`, `05:8F30`, `05:90C2`, `05:90EB`, `05:9139` |
| Common actor slot | +$20 | 2 | Bank $06 geometry offset. Body $D5D7, shield $D5E1 or $D5E6, disk $D5EB. | `05:8C4F`, `05:8EA1`, `05:8F2A`, `05:8F63`, `05:9013` |
| Common actor slot | +$26 | 1 | Contact damage initialized to 2. | `05:8C3E`, `05:8E9A`, `05:9006` |
| Common actor slot | +$27 | 1 | Initial HP 16, 1 and 2 for body, shield and disk. | `05:8C3A`, `05:8E96`, `05:8F81`, `05:9008` |
| Common actor slot | +$28 | 1 | Response selector 1, $0C or 0. | `05:8C42`, `05:8E90`, `05:900C` |
| Disk Boy $49 | +$2B | 1 | Bit 2 indicates landing after collision. | `05:8E2D`, `05:8E2F` |
| Disk Boy $49 | +$33 | 1 | Saved attribute mask. | `05:8C32`, `05:8C7F`, `05:8E57` |
| Disk Boy $49 | +$34 | 1 | Decision band 0..3, doubled for lookup. | `05:8CC7`, `05:8CDE`, `05:8CE5`, `05:8CEC`, `05:8CF0` |
| Disk Boy $49 | +$35 | 1 | Wait budget initialized to 60, decremented on entry and paused by shield break. | `05:8D5F`, `05:8D69` |
| Disk Boy $49 | +$36 | 1 | Condition 1 when held, 0 when broken, $80 on overlap and 1 after acknowledgement. | `05:8C60`, `05:8EF3`, `05:8F69`, `05:8F8B`, `05:8DA7` |
| Disk Boy $49 | +$37 | 1 | Shield enable. Zero suppresses shield updates after owner validation. | `05:8C62`, `05:8D53`, `05:8DBD`, `05:8E0B`, `05:8EC3` |
| Disk Boy $49 | +$38 | 1 | Single release/cleanup flag. Multiple disks can overlap and an older one can clear it first. | `05:8C64`, `05:8DE8`, `05:908F` |
| Shield or disk | +$37 | 2 | Raw body direct-page address, occupying both bytes used as independent flags on the body. | `05:8E7D`, `05:8EC1`, `05:8F58`, `05:8FDA`, `05:9015`, `05:9086` |
| Disk $20 | +$1F | 1 | Horizontal brake magnitude 24, removed at the sign crossing. | `05:90BE`, `05:90D1`, `05:90DD`, `05:9111` |
| Disk $20 | +$39 | 1 | 30 vertical updates before aiming. | `05:910B`, `05:911C` |
| Disk $20 | +$3A | 1 | 100 movement updates unless culled. Draw request changes below 30. | `05:9046`, `05:906F`, `05:9073` |
| Low WRAM | $09CC | 1 | Logic parity for late blink. | `05:9079` |
| Low WRAM | $09DD | 2 | Player integer X. Body checks wrapped magnitude, disk crossing uses unsigned comparison. | `05:8CCB`, `05:90AC`, `05:90B5` |
| Low WRAM | $1F1E | 1 | First near-context pulse. | `05:8CE0` |
| Low WRAM | $0A07 | 1 | Second near-context byte, tested only when the first is zero. | `05:8CE7` |
| Disk Boy $49 | +$24 | 2 | Previous integer Y preserved before action dispatch. | `00:D219`, `08:CD8F` |
| Disk Boy $49 | +$29 | 2 | Signed probe X and Y offsets. Downward center and sides share an 18-pixel base depth. | `08:CE04`, `08:CE10`, `08:CE2D`, `08:CE44`, `08:D158`, `08:D16E` |
| Disk Boy $49 | +$2E | 1 | Terrain descriptor. Lower six bits select the floor-response word. | `08:D15D`, `08:D161` |
| Disk Boy $49 | +$2F | 1 | Depth override cleared at initialization. | `05:8C48`, `08:CDEF` |
| Low WRAM | $1F2E | 1 | When nonzero and actor override is zero, extend the downward probe by 6 instead of 4. | `08:CDE7`, `08:D22A` |
| Direct page zero | $08 | 1 | Extended depth in low seven bits, bit 7 marks center probe. | `08:CDF9`, `08:CE1B`, `08:D151`, `08:D26A` |
| Body geometry in bank $06 | $D5DC | 5 | Offsets +5 to +9 of the body record. Signed X=0 and Y=2, half extents 11 and 16, final byte 0. | `05:8C4C`, `08:CDFD`, `08:CE01`, `08:CE06`, `08:CE2A` |
| Direct page zero | $0C | 1 | One-based horizontal coordinate in the current tile. | `08:CBA7`, `08:D271` |
| Direct page zero | $0E | 1 | One-based vertical coordinate in the current tile. | `08:CBAE`, `08:D27B` |
| Geometry in bank $06 | $D5D7 | 5 | Body center (-1,2) before mirroring, half extents 9 and 16. | `05:8C4C`, `08:D8BD`, `08:D913` |
| Geometry in bank $06 | $D5E1 | 5 | Held shield center (-15,1) before mirroring, half extents 5 and 13. | `05:8E9E`, `05:8F60` |
| Geometry in bank $06 | $D5E6 | 5 | Return center (-2,0) before mirroring, half extents 7 and 8. | `05:8F27`, `08:D8D7`, `08:D925` |
| Geometry in bank $06 | $D5EB | 5 | Disk center (0,0), half extents 8 and 4. | `05:9010` |
| Reattachment in bank $06 | $D5F9 | 4 | Two verified 16-bit offsets, 16 then 8. No bounds check at the indexed load. | `05:8FA0`, `05:8FAE` |
| Motion in bank $06 | $F324 | 128 | 32 headings, each two signed words in X then upward order. Double both for aimed speed. | `05:9126`, `05:9129`, `05:912F` |
| Direct page zero | $14 | 2 | Coordinate-restore switch cleared on collision entry. If low byte stays zero, preserve terrain handler adjustments. | `08:CD6C`, `08:CEA8` |
| Low WRAM | $09C2 | 3 | Collision descriptor pointer. Two word loads populate scratch $10..$13. Only $10..$12 form the long address. | `08:CBBA`, `08:CBBF`, `08:CBC4` |
| Low WRAM | $09E0 | 2 | Player Y sampled at one-time aiming. | `08:DD7D` |
| Heading lookup in bank $06 | $B04F | 64 | Five used entries per eight-byte group. Sign and major axis select the group. Thresholds select a heading within it. | `08:DDA2`, `08:DDB7`, `08:DDCB`, `08:DDF1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CED0` | `7C D1` | `00` | `00:D17C` | `00:CECF` | Nonzero executes alternate projectile processing. |
| `00:CED5` | `5A D1` | `00` | `00:D15A` | `00:CED4` | Visit the projectile pool first. |
| `00:CEDD` | `C3 CF` | `00` | `00:CFC3` | `00:CEDC` | Alternate intermediate pass. |
| `00:CEE2` | `A1 CF` | `00` | `00:CFA1` | `00:CEE1` | Normal intermediate pass. |
| `00:CEEA` | `E3 D1` | `00` | `00:D1E3` | `00:CEE9` | Alternate enemy pass. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Later than projectiles, so a newly allocated disk normally initializes next update. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Dispatch occupied slot. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Dispatch occupied slot. |
| `00:FA77` | `38 FB` | `00` | `00:FB38` | `00:D1BE` | Projectile $20 via doubled ID. |
| `00:FB39` | `FB 8F 05` | encoded | `05:8FFB` | `00:FB38` | Enter bank $05 with A8 and X8. |
| `00:FC20` | `C7 FD` | `00` | `00:FDC7` | `00:D225` | Body $49 via doubled ID. |
| `00:FDC8` | `1F 8C 05` | encoded | `05:8C1F` | `00:FDC7` | Enter bank $05 with A8 and X8. |
| `00:FC22` | `CC FD` | `00` | `00:FDCC` | `00:D225` | Shield $4A via doubled ID. |
| `00:FDCD` | `83 8E 05` | encoded | `05:8E83` | `00:FDCC` | Enter bank $05 with A8 and X8. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Offset $00. Shield. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Offset $02. Body. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Offset $04. Disk. |
| `05:8C24` | `2C 8C` | `05` | `05:8C2C` | `05:8C21` | Offset $00. Create the linked shield. |
| `05:8C26` | `79 8C` | `05` | `05:8C79` | `05:8C21` | Offset $02. Run active body. |
| `05:8C28` | `53 8E` | `05` | `05:8E53` | `05:8C21` | Offset $04. Retire with placement rearm. |
| `05:8C2A` | `57 8E` | `05` | `05:8E57` | `05:8C21` | Offset $06. Alternate presentation path. |
| `05:8C2D` | `22 DA 00` | encoded | `00:DA22` | `05:8C2C` | Shared defaults clear motion. |
| `05:8C54` | `E5 DA 00` | encoded | `00:DAE5` | `05:8C53` | Search enemy slots. Return with X16 and Z set on success. |
| `05:8C5C` | `65 8E` | `05` | `05:8E65` | `05:8C5B` | Activate enemy $4A with the current direct page as its owner. |
| `05:8C6B` | `90 C6 08` | encoded | `08:C690` | `05:8C6A` | Choose initial pose. |
| `05:8C6F` | `A8 81 04` | encoded | `04:81A8` | `05:8C6E` | Update body direction after the shield acquired its attribute copy. |
| `05:8C7A` | `13 D8 00` | encoded | `00:D813` | `05:8C79` | Test the outer camera window. |
| `05:8C8D` | `52 D7 08` | encoded | `08:D752` | `05:8C8C` | Check player contact. |
| `05:8C91` | `9A D7 08` | encoded | `08:D79A` | `05:8C90` | Process weapon interaction. |
| `05:8C9D` | `59 D8 00` | encoded | `00:D859` | `05:8C9C` | Submit through the narrow draw window. |
| `05:8CBF` | `C7 8C` | `05` | `05:8CC7` | `05:8C85` | Offset $00. Choose. |
| `05:8CC1` | `40 8D` | `05` | `05:8D40` | `05:8C85` | Offset $02. Wait or receive shield. |
| `05:8CC3` | `AE 8D` | `05` | `05:8DAE` | `05:8C85` | Offset $04. Throw. |
| `05:8CC5` | `ED 8D` | `05` | `05:8DED` | `05:8C85` | Offset $06. Hop. |
| `05:8CA1` | `F0 E0 08` | encoded | `08:E0F0` | `05:8CA0` | Death service. |
| `05:8CAB` | `25 C1 02` | encoded | `02:C125` | `05:8CAA` | Try one fragment per iteration. |
| `05:8CB5` | `F5 DF 08` | encoded | `08:DFF5` | `05:8CB4` | Invoke secondary service with A=4. |
| `05:8CF7` | `FF 8C` | `05` | `05:8CFF` | `05:8CF4` | Offset $00. Far. |
| `05:8CF9` | `03 8D` | `05` | `05:8D03` | `05:8CF4` | Offset $02. Near with first context set. |
| `05:8CFB` | `19 8D` | `05` | `05:8D19` | `05:8CF4` | Offset $04. Only second context set. |
| `05:8CFD` | `2F 8D` | `05` | `05:8D2F` | `05:8CF4` | Offset $06. Neither context set. |
| `05:8D04` | `42 CB 08` | encoded | `08:CB42` | `05:8D03` | Draw one low nibble. |
| `05:8D1A` | `42 CB 08` | encoded | `08:CB42` | `05:8D19` | Draw one low nibble. |
| `05:8D30` | `42 CB 08` | encoded | `08:CB42` | `05:8D2F` | Draw one low nibble. |
| `05:8D45` | `4F 8D` | `05` | `05:8D4F` | `05:8D42` | Offset $00. Arm. |
| `05:8D47` | `65 8D` | `05` | `05:8D65` | `05:8D42` | Offset $02. Countdown. |
| `05:8D49` | `7D 8D` | `05` | `05:8D7D` | `05:8D42` | Offset $04. Break reaction. |
| `05:8D4B` | `8F 8D` | `05` | `05:8D8F` | `05:8D42` | Offset $06. Wait for owner write. |
| `05:8D4D` | `9D 8D` | `05` | `05:8D9D` | `05:8D42` | Offset $08. Acknowledge. |
| `05:8D5A` | `90 C6 08` | encoded | `08:C690` | `05:8D59` | Select pose 8. |
| `05:8D75` | `90 C6 08` | encoded | `08:C690` | `05:8D74` | Select pose 4. |
| `05:8D7E` | `73 C6 08` | encoded | `08:C673` | `05:8D7D` | Advance reaction pose. |
| `05:8D88` | `90 C6 08` | encoded | `08:C690` | `05:8D87` | Select pose 5 after reaction completion. |
| `05:8D96` | `90 C6 08` | encoded | `08:C690` | `05:8D95` | Any nonzero value starts pose 7. |
| `05:8D9E` | `73 C6 08` | encoded | `08:C673` | `05:8D9D` | Advance on the same invocation. |
| `05:8DB3` | `B7 8D` | `05` | `05:8DB7` | `05:8DB0` | Offset $00. Wind up. |
| `05:8DB5` | `C4 8D` | `05` | `05:8DC4` | `05:8DB0` | Offset $02. Poll release or finish. |
| `05:8DBA` | `90 C6 08` | encoded | `08:C690` | `05:8DB9` | Select pose 1. |
| `05:8DC5` | `73 C6 08` | encoded | `08:C673` | `05:8DC4` | Advance animation. |
| `05:8DD8` | `1E 85 00` | encoded | `00:851E` | `05:8DD7` | Submit command $3B before checking capacity. |
| `05:8DDC` | `1C DB 00` | encoded | `00:DB1C` | `05:8DDB` | Check the projectile pool, returning A8 X16. |
| `05:8DE4` | `65 8E` | `05` | `05:8E65` | `05:8DE3` | Install projectile $20 and the owner link. |
| `05:8DF2` | `FA 8D` | `05` | `05:8DFA` | `05:8DEF` | Offset $00. Launch. |
| `05:8DF4` | `18 8E` | `05` | `05:8E18` | `05:8DEF` | Offset $02. Rise. |
| `05:8DF6` | `25 8E` | `05` | `05:8E25` | `05:8DEF` | Offset $04. Descend. |
| `05:8DF8` | `44 8E` | `05` | `05:8E44` | `05:8DEF` | Offset $06. Recover. |
| `05:8E10` | `90 C6 08` | encoded | `08:C690` | `05:8E0F` | Select pose 3. |
| `05:8E19` | `8D D9 00` | encoded | `00:D98D` | `05:8E18` | Apply gravity and integrate. |
| `05:8E26` | `8D D9 00` | encoded | `00:D98D` | `05:8E25` | Continue gravity. |
| `05:8E2A` | `5E CD 08` | encoded | `08:CD5E` | `05:8E29` | Resolve movement using the geometry record. |
| `05:8E36` | `1E 85 00` | encoded | `00:851E` | `05:8E35` | Submit landing command. |
| `05:8E3C` | `90 C6 08` | encoded | `08:C690` | `05:8E3B` | Select recovery pose 2. |
| `05:8E45` | `73 C6 08` | encoded | `08:C673` | `05:8E44` | Advance recovery. |
| `05:8E54` | `4B DB 00` | encoded | `00:DB4B` | `05:8E53` | Use placement-aware cleanup. |
| `05:8E5E` | `90 C6 08` | encoded | `08:C690` | `05:8E5D` | Select pose 4 without running choices. |
| `05:8E62` | `59 D8 00` | encoded | `00:D859` | `05:8E61` | Send to draw service. |
| `05:8E88` | `8E 8E` | `05` | `05:8E8E` | `05:8E85` | Offset $00. Create. |
| `05:8E8A` | `BA 8E` | `05` | `05:8EBA` | `05:8E85` | Offset $02. Validate and step. |
| `05:8E8C` | `B6 8F` | `05` | `05:8FB6` | `05:8E85` | Offset $04. Free slot. |
| `05:8EB0` | `90 C6 08` | encoded | `08:C690` | `05:8EAF` | Select pose 9. |
| `05:8EBB` | `D8 8F` | `05` | `05:8FD8` | `05:8EBA` | Test owner existence, type and mode. |
| `05:8ED0` | `59 D8 00` | encoded | `00:D859` | `05:8ECF` | Tail-call draw. The missed overlap path can leave X16. |
| `05:8ED8` | `DC 8E` | `05` | `05:8EDC` | `05:8ECC` | Offset $00. Held. |
| `05:8EDA` | `FF 8E` | `05` | `05:8EFF` | `05:8ECC` | Offset $02. Return. |
| `05:8EDD` | `BA 8F` | `05` | `05:8FBA` | `05:8EDC` | Copy owner pose coordinates. |
| `05:8EE0` | `52 D7 08` | encoded | `08:D752` | `05:8EDF` | Contact service. |
| `05:8EE4` | `9A D7 08` | encoded | `08:D79A` | `05:8EE3` | Check weapon result. |
| `05:8EEC` | `1E 85 00` | encoded | `00:851E` | `05:8EEB` | Issue break command. |
| `05:8F04` | `0E 8F` | `05` | `05:8F0E` | `05:8F01` | Offset $00. Launch. |
| `05:8F06` | `3D 8F` | `05` | `05:8F3D` | `05:8F01` | Offset $02. Rise. |
| `05:8F08` | `4E 8F` | `05` | `05:8F4E` | `05:8F01` | Offset $04. Seek overlap. |
| `05:8F0A` | `79 8F` | `05` | `05:8F79` | `05:8F01` | Offset $06. Restore. |
| `05:8F0C` | `87 8F` | `05` | `05:8F87` | `05:8F01` | Offset $08. Attach. |
| `05:8F0F` | `BA 8F` | `05` | `05:8FBA` | `05:8F0E` | Refresh coordinates and direction. |
| `05:8F35` | `90 C6 08` | encoded | `08:C690` | `05:8F34` | Choose pose 6. |
| `05:8F3E` | `73 C6 08` | encoded | `08:C673` | `05:8F3D` | Advance pose. |
| `05:8F42` | `8D D9 00` | encoded | `00:D98D` | `05:8F41` | Apply gravity then move. |
| `05:8F4F` | `73 C6 08` | encoded | `08:C673` | `05:8F4E` | Advance pose. |
| `05:8F53` | `8D D9 00` | encoded | `00:D98D` | `05:8F52` | Integrate before testing. |
| `05:8F5B` | `65 D8 08` | encoded | `08:D865` | `05:8F5A` | Check return geometry against body using X16 owner address. |
| `05:8F7C` | `90 C6 08` | encoded | `08:C690` | `05:8F7B` | Set pose 9. |
| `05:8F97` | `BA 8F` | `05` | `05:8FBA` | `05:8F96` | Once clear, restore ordinary following immediately. |
| `05:8FB7` | `5C DB 00` | encoded | `00:DB5C` | `05:8FB6` | Direct cleanup without placement reset. |
| `05:9000` | `04 90` | `05` | `05:9004` | `05:8FFD` | Offset $00. Initialize and submit. |
| `05:9002` | `5C 90` | `05` | `05:905C` | `05:8FFD` | Offset $02. Update or remove. |
| `05:904B` | `90 C6 08` | encoded | `08:C690` | `05:904A` | Select pose 10. |
| `05:9059` | `59 D8 00` | encoded | `00:D859` | `05:9058` | Initial draw skips lifetime decrement. |
| `05:905D` | `13 D8 00` | encoded | `00:D813` | `05:905C` | Outer camera test before motion. |
| `05:9063` | `73 C6 08` | encoded | `08:C673` | `05:9062` | Advance pose. |
| `05:906C` | `52 D7 08` | encoded | `08:D752` | `05:906B` | Contact before expiry. |
| `05:9080` | `59 D8 00` | encoded | `00:D859` | `05:907F` | Still subject to narrow camera test. |
| `05:9098` | `A0 90` | `05` | `05:90A0` | `05:9068` | Offset $00. Outward. |
| `05:909A` | `CB 90` | `05` | `05:90CB` | `05:9068` | Offset $02. Brake. |
| `05:909C` | `18 91` | `05` | `05:9118` | `05:9068` | Offset $04. Coast upward and aim. |
| `05:909E` | `40 91` | `05` | `05:9140` | `05:9068` | Offset $06. Final vector. |
| `05:9095` | `67 DB 00` | encoded | `00:DB67` | `05:9094` | Free immediately. |
| `05:90A1` | `AF D9 00` | encoded | `00:D9AF` | `05:90A0` | Move at full velocity first. |
| `05:90F6` | `AF D9 00` | encoded | `00:D9AF` | `05:90F5` | Integrate before clamping. The last step overshoots by 8 subpixels. |
| `05:9119` | `8D D9 00` | encoded | `00:D98D` | `05:9118` | Subtract 8 then integrate. |
| `05:9121` | `6A DD 08` | encoded | `08:DD6A` | `05:9120` | Sample a 32-way direction once. |
| `05:9141` | `AF D9 00` | encoded | `00:D9AF` | `05:9140` | Integrate the stored vector without reacquiring the target. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Resolve horizontal displacement first. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Process vertical displacement. |
| `08:CE13` | `4E D1` | `08` | `08:D14E` | `08:CE12` | Test center X first. |
| `08:CE30` | `4E D1` | `08` | `08:D14E` | `08:CE2F` | Test left. |
| `08:CE47` | `4E D1` | `08` | `08:D14E` | `08:CE46` | Test right last. |
| `08:D15B` | `6F CB` | `08` | `08:CB6F` | `08:D15A` | Read one collision descriptor. |
| `08:D19C` | `A9 D5` | `08` | `08:D5A9` | `08:D19B` | Run post-contact service. |
| `08:D19F` | `A8 CE` | `08` | `08:CEA8` | `08:D19E` | Commit adjusted coordinates when enabled. |
| `08:D1A7` | `A8 CE` | `08` | `08:CEA8` | `08:D1A6` | Run the same conditional coordinate helper. |
| `08:D26F` | `51 D3` | `08` | `08:D351` | `08:D26E` | A side probe instead jumps to the alternate response. |
| `08:D280` | `51 D3` | `08` | `08:D351` | `08:D27F` | Otherwise join the alternate response. |
| `08:D1AA` | `2A D2` | `08` | `08:D22A` | `08:D18E` | Descriptor low six bits = 0. |
| `08:D1AC` | `6A D2` | `08` | `08:D26A` | `08:D18E` | Descriptor low six bits = 1. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Compute the map index. |
| `08:D2E3` | `4C CE` | `08` | `08:CE4C` | `08:D2E2` | Repeat horizontal check after adjustment. |
| `05:8C4D` | `D7 D5` | `06` | `06:D5D7` | `05:8C4C` | Body collision record. Data bank $06. |
| `05:8E9F` | `E1 D5` | `06` | `06:D5E1` | `05:8E9E` | Held shield geometry. Data bank $06. |
| `05:8F28` | `E6 D5` | `06` | `06:D5E6` | `05:8F27` | Returning shield geometry. Data bank $06. |
| `05:8F61` | `E1 D5` | `06` | `06:D5E1` | `05:8F60` | Restore held geometry. Data bank $06. |
| `05:9011` | `EB D5` | `06` | `06:D5EB` | `05:9010` | Disk geometry. Data bank $06. |
| `05:8CA8` | `F0 D5` | `06` | `06:D5F0` | `05:8CA7` | Fragment subtype base. Data bank $06. |
| `05:8FAF` | `F9 D5` | `06` | `06:D5F9` | `05:8FAE` | Word offsets for reattachment. Data bank $06. |
| `05:912A` | `24 F3` | `06` | `06:F324` | `05:9129` | Horizontal heading component. Data bank $06. |
| `05:9130` | `26 F3` | `06` | `06:F326` | `05:912F` | Vertical heading component. Data bank $06. |
| `08:DDF2` | `4F B0` | `06` | `06:B04F` | `08:DDF1` | Heading lookup base in the default data bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CECA

Select projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26         ; Check the alternate-pass switch.
00:CECD   8   8   BEQ $00:CED4
00:CECF   8   8   JSR $D17C         ; Nonzero executes alternate projectile processing.
00:CED2   8   8   BRA $00:CED7
```

### 00:CED4

Normal projectile pass precedes enemies.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; Visit the projectile pool first.
00:CED7   8   8   LDX $1F28
00:CEDA   8   8   BEQ $00:CEE1
00:CEDC   8   8   JSR $CFC3         ; Alternate intermediate pass.
00:CEDF   8   8   BRA $00:CEE4
```

### 00:CEE1

Select enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE1   8   8   JSR $CFA1         ; Normal intermediate pass.
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE
00:CEE9   8   8   JSR $D1E3         ; Alternate enemy pass.
00:CEEC   8   8   BRA $00:CEF1
```

### 00:CEEE

Normal enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; Later than projectiles, so a newly allocated disk normally initializes next update.
```

### 00:D15A

Eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318
00:D15F  16   8   TCD               ; D is the current slot address.
00:D160  16   8   SEP #$30
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169
00:D166   8   8   JSR $D1AA         ; Dispatch occupied slot.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Stride $40 from $1318 to $14D8 inclusive.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Save pre-update position and select a projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear draw bit 7.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A             ; Multiply ID $20 by two.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Index the program-bank word table. Bank $00 denotes the low mirror of $80.
```

### 00:D1C1

Fifteen enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Begin at $0D18.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0
00:D1CD   8   8   JSR $D211         ; Dispatch occupied slot.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Same $40 stride, stop before $10D8.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Save previous position and dispatch body or shield.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Keep previous integer Y for movement checks.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; IDs $49 and $4A become $92 and $94.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Word table pointed at local long-call stubs.
```

### 00:FB38

Projectile $20 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FB38   8   8   JSL $058FFB       ; Enter bank $05 with A8 and X8.
00:FB3C   8   8   RTS
```

### 00:FDC7

Body $49 stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FDC7   8   8   JSL $058C1F       ; Enter bank $05 with A8 and X8.
00:FDCB   8   8   RTS
```

### 00:FDCC

Shield $4A stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FDCC   8   8   JSL $058E83       ; Enter bank $05 with A8 and X8.
00:FDD0   8   8   RTS
```

### 00:DAE5

Locate a free enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Test the entire occupancy and mode word.
00:DAED  16  16   BEQ $00:DAFF
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Fifteen positions.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; A=1 with Z clear on failure, X still wide.
00:DAFE   8  16   RTL
```

### 00:DAFF

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and narrows A while retaining X16.
00:DB01   8  16   RTL
```

### 00:DB1C

Locate a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Same shared success path.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Eight positions.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure preserves X16.
00:DB35   8  16   RTL
```

### 00:DB4B

Body placement release and shared slot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read placement link.
00:DB51   8  16   BEQ $00:DB5C      ; Zero skips marker reset. Shield enters directly at $DB5C with X8.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear marker byte in WRAM bank $7E.
00:DB5B   8  16   PLB
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Reset occupancy and lifecycle.
00:DB60  16  16   STZ $02           ; Reset action and step.
00:DB62  16  16   STZ $0E           ; Reset draw and pose flags. Higher private bytes remain.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

### 00:DB67

Projectile slot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear occupancy and mode.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C. Do not clear the old parent pointer.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Outer camera test for body and disk.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Require unsigned (x-cameraX+64) below 384.
00:D822  16   8   BCS $00:D831
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; And unsigned (y-cameraY+64) below 352. Carry set means outside.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL
```

### 00:D859

Narrow draw check.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20          ; Normally X8. Shield overlap failure can enter with X16. Until the common SEP, the window test uses no indexes.
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Horizontal range -32..287.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Vertical range -16..239.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside clears draw byte without destroying actor.
00:D87D   8   8   RTL
```

### 00:D87E

Draw list selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set $81 before checking list capacity.
00:D884   8   8   SEP #$30          ; Normalize widths even after a missed shield overlap.
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Select using even offset.
```

### 00:D8B0

Actor draw list at $0740.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Skip if 32 entries already exist.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Queue the direct-page word at twice the prior count.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9
00:D8C4   8   8   RTL
```

### 00:D8C5

Actor draw list at $0780.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; Skip if 32 entries already exist.
00:D8CC   8   8   ASL A
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Queue the direct-page word at twice the prior count.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA
00:D8D9   8   8   RTL
```

### 00:D8DA

Actor draw list at $07C0.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Skip if 32 entries already exist.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Queue the direct-page word at twice the prior count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB
00:D8EE   8   8   RTL
```

### 00:D98D

Apply gravity before movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C           ; Compute gravity minus upward velocity.
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Negate to recover velocity minus gravity.
00:D99E  16   8   BRA $00:D9B0      ; Continue at common motion with saved status.
```

### 00:D9AF

Integrate signed 8.8 motion into two 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save status for direct entry. Disk braking enters with A16.
00:D9B0   8   8   REP #$21          ; Gravity joins here with A16. Direct entry may start with A8 or A16. Clear carry and use A16 in either case.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal speed to low word.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Add sign extension with carry.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the borrow through the high byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Movement exit.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; RTL with caller widths, including A16 at $05:90F9.
```

### 05:8C1F

Body lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:8C1F   8   8   LDX $01           ; Even byte offset, no scaling. The dispatch veneer supplies A8 and X8.
05:8C21   8   8   JMP ($8C24,X)     ; Use a bank $05 word at $8C24+offset.
```

### 05:8C2C

Configure body and request a second enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
05:8C2C   8   8   JSL $00DA22       ; Shared defaults clear motion.
05:8C30   8   8   LDA $11
05:8C32   8   8   STA $33           ; Keep an attribute mask for later TSB.
05:8C34   8   8   LDA #$01
05:8C36   8   8   STA $28
05:8C38   8   8   LDA #$10
05:8C3A   8   8   STA $27           ; 16 HP.
05:8C3C   8   8   LDA #$02
05:8C3E   8   8   STA $26           ; Contact damage 2.
05:8C40   8   8   LDA #$01
05:8C42   8   8   STA $28           ; Response row 1.
05:8C44   8   8   LDA #$02
05:8C46   8   8   STA $12           ; Draw list selector 2.
05:8C48   8   8   STZ $2F
05:8C4A   8   8   REP #$20
05:8C4C  16   8   LDA #$D5D7
05:8C4F  16   8   STA $20           ; Word offset of body geometry in bank $06.
05:8C51  16   8   SEP #$20
05:8C53   8   8   JSL $00DAE5       ; Search enemy slots. Return with X16 and Z set on success.
```

### 05:8C57

Only a free slot can become the shield.

```asm
; Source    M   X   Instruction       Interpretation
05:8C57   8  16   BNE $05:8CB8      ; Failure goes to mode 4 without calling the child writer.
05:8C59   8  16   LDA #$4A
05:8C5B   8  16   JSR $8E65         ; Activate enemy $4A with the current direct page as its owner.
```

### 05:8C5E

Seed the two shield bytes and face the player once.

```asm
; Source    M   X   Instruction       Interpretation
05:8C5E   8   8   LDA #$01
05:8C60   8   8   STA $36           ; Condition starts at 1.
05:8C62   8   8   STA $37           ; Shield update is enabled.
05:8C64   8   8   STZ $38           ; No outstanding disk at initialization.
05:8C66   8   8   SEP #$10
05:8C68   8   8   LDA #$00
05:8C6A   8   8   JSL $08C690       ; Choose initial pose.
05:8C6E   8   8   JSL $0481A8       ; Update body direction after the shield acquired its attribute copy.
05:8C72   8   8   LDA #$02
05:8C74   8   8   STA $01
05:8C76   8   8   STZ $02           ; Enter the chooser on the next active visit.
05:8C78   8   8   RTL
```

### 05:8C79

Active body, including same-update redispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:8C79   8   8   JSL $00D813       ; Test the outer camera window.
05:8C7D   8   8   BCS $05:8CB8      ; Skip choices, contacts and drawing when outside.
05:8C7F   8   8   LDA $33
05:8C81   8   8   TSB $11           ; Restore saved mask bits before selecting an action.
05:8C83   8   8   LDX $02
05:8C85   8   8   JSR ($8CBF,X)     ; Indirect action call by even offset.
05:8C88   8   8   LDA $03
05:8C8A   8   8   BEQ $05:8C83      ; Repeat immediately while step is zero. This includes the end of wait and recovery.
05:8C8C   8   8   JSL $08D752       ; Check player contact.
05:8C90   8   8   JSL $08D79A       ; Process weapon interaction.
05:8C94   8   8   BEQ $05:8C9C
05:8C96   8   8   BMI $05:8CA0      ; Negative result enters destruction.
05:8C98   8   8   LDA #$0E
05:8C9A   8   8   TRB $11           ; Clear bits 1 through 3 on the positive path.
05:8C9C   8   8   JML $00D859       ; Submit through the narrow draw window.
```

### 05:8CA0

Destruction, then shared pending retirement.

```asm
; Source    M   X   Instruction       Interpretation
05:8CA0   8   8   JSL $08E0F0       ; Death service.
05:8CA4   8   8   LDX #$08          ; Start at index 8.
05:8CA6   8   8   PHX
05:8CA7   8   8   LDA $D5F0,X       ; Read nine one-byte subtypes backwards from $06:D5F8 to $06:D5F0.
05:8CAA   8   8   JSL $02C125       ; Try one fragment per iteration.
05:8CAE   8   8   PLX
05:8CAF   8   8   DEX
05:8CB0   8   8   BPL $05:8CA6
05:8CB2   8   8   LDA #$04
05:8CB4   8   8   JSL $08DFF5       ; Invoke secondary service with A=4.
05:8CB8   8   8   SEP #$30          ; Also reached on allocation failure with X16 or on culling with X8. Normalize both widths.
05:8CBA   8   8   LDA #$04
05:8CBC   8   8   STA $01           ; Queue mode 4 for the next dispatch.
05:8CBE   8   8   RTL
```

### 05:8CC7

Compute a band from a wrapped word delta and two context bytes.

```asm
; Source    M   X   Instruction       Interpretation
05:8CC7   8   8   STZ $34
05:8CC9   8   8   REP #$20
05:8CCB  16   8   LDA $09DD
05:8CCE  16   8   SEC
05:8CCF  16   8   SBC $05           ; Subtract body integer X from player integer X modulo 65536.
05:8CD1  16   8   BPL $05:8CD7
05:8CD3  16   8   EOR #$FFFF        ; Negate a negative result in 16 bits.
05:8CD6  16   8   INC A
05:8CD7  16   8   CMP #$0080
05:8CDA  16   8   SEP #$20
05:8CDC   8   8   BCS $05:8CEE      ; Magnitude at least 128 leaves band zero.
05:8CDE   8   8   INC $34
05:8CE0   8   8   LDA $1F1E
05:8CE3   8   8   BNE $05:8CEE      ; Nonzero $1F1E selects band 1 even if $0A07 is nonzero.
05:8CE5   8   8   INC $34
05:8CE7   8   8   LDA $0A07
05:8CEA   8   8   BNE $05:8CEE      ; Otherwise nonzero $0A07 selects 2.
05:8CEC   8   8   INC $34           ; Both zero gives band 3.
05:8CEE   8   8   STZ $03           ; Force next action to execute in this invocation.
05:8CF0   8   8   LDA $34
05:8CF2   8   8   ASL A             ; Double band for the word table.
05:8CF3   8   8   TAX
05:8CF4   8   8   JMP ($8CF7,X)
```

### 05:8CFF

Far choice.

```asm
; Source    M   X   Instruction       Interpretation
05:8CFF   8   8   LDX #$02          ; Always wait. No RNG call.
05:8D01   8   8   BRA $05:8D3D
```

### 05:8D03

Band 1.

```asm
; Source    M   X   Instruction       Interpretation
05:8D03   8   8   JSL $08CB42       ; Draw one low nibble.
05:8D07   8   8   AND #$0F
05:8D09   8   8   LDX #$02
05:8D0B   8   8   CMP #$0A
05:8D0D   8   8   BCC $05:8D3D      ; 0..9 wait.
05:8D0F   8   8   LDX #$04
05:8D11   8   8   CMP #$0C
05:8D13   8   8   BCC $05:8D3D      ; 10..11 throw, 12..15 hop.
05:8D15   8   8   LDX #$06
05:8D17   8   8   BRA $05:8D3D
```

### 05:8D19

Band 2.

```asm
; Source    M   X   Instruction       Interpretation
05:8D19   8   8   JSL $08CB42       ; Draw one low nibble.
05:8D1D   8   8   AND #$0F
05:8D1F   8   8   LDX #$02
05:8D21   8   8   CMP #$02
05:8D23   8   8   BCC $05:8D3D      ; 0..1 wait.
05:8D25   8   8   LDX #$04
05:8D27   8   8   CMP #$06
05:8D29   8   8   BCC $05:8D3D      ; 2..5 throw, 6..15 hop.
05:8D2B   8   8   LDX #$06
05:8D2D   8   8   BRA $05:8D3D
```

### 05:8D2F

Band 3 and shared choice commit.

```asm
; Source    M   X   Instruction       Interpretation
05:8D2F   8   8   JSL $08CB42       ; Draw one low nibble.
05:8D33   8   8   AND #$0F
05:8D35   8   8   LDX #$04
05:8D37   8   8   CMP #$0C
05:8D39   8   8   BCC $05:8D3D      ; 0..11 throw, 12..15 hop.
05:8D3B   8   8   LDX #$06
05:8D3D   8   8   STX $02           ; Commit 2, 4 or 6. No test of the disk flag.
05:8D3F   8   8   RTS
```

### 05:8D40

Wait substates.

```asm
; Source    M   X   Instruction       Interpretation
05:8D40   8   8   LDX $03
05:8D42   8   8   JMP ($8D45,X)     ; Dispatch directly by step byte.
```

### 05:8D4F

Start and consume one tick of waiting.

```asm
; Source    M   X   Instruction       Interpretation
05:8D4F   8   8   LDA #$01
05:8D51   8   8   STA $36           ; Restore normal condition.
05:8D53   8   8   STA $37           ; Expose shield.
05:8D55   8   8   SEP #$10
05:8D57   8   8   LDA #$08
05:8D59   8   8   JSL $08C690       ; Select pose 8.
05:8D5D   8   8   LDA #$3C
05:8D5F   8   8   STA $35           ; Seed 60.
05:8D61   8   8   LDA #$02
05:8D63   8   8   STA $03
05:8D65   8   8   LDA $36           ; Check condition even on entry.
05:8D67   8   8   BEQ $05:8D72      ; A broken shield skips the decrement.
05:8D69   8   8   DEC $35           ; Fallthrough on entry gives 59.
05:8D6B   8   8   BNE $05:8D7C
05:8D6D   8   8   STZ $02
05:8D6F   8   8   STZ $03           ; Zero timer restarts the chooser now.
05:8D71   8   8   RTS
```

### 05:8D72

Broken shield.

```asm
; Source    M   X   Instruction       Interpretation
05:8D72   8   8   LDA #$04
05:8D74   8   8   JSL $08C690       ; Select pose 4.
05:8D78   8   8   LDA #$04
05:8D7A   8   8   STA $03           ; Start step 4.
05:8D7C   8   8   RTS
```

### 05:8D7D

Acknowledge a returning shield.

```asm
; Source    M   X   Instruction       Interpretation
05:8D7D   8   8   JSL $08C673       ; Advance reaction pose.
05:8D81   8   8   LDA $0F
05:8D83   8   8   BPL $05:8D8F      ; Even an unfinished pose reaches the condition check.
05:8D85   8   8   LDA #$05
05:8D87   8   8   JSL $08C690       ; Select pose 5 after reaction completion.
05:8D8B   8   8   LDA #$06
05:8D8D   8   8   STA $03
05:8D8F   8   8   LDA $36
05:8D91   8   8   BEQ $05:8DAD      ; Stay while condition zero.
05:8D93   8   8   LDA #$07
05:8D95   8   8   JSL $08C690       ; Any nonzero value starts pose 7.
05:8D99   8   8   LDA #$08
05:8D9B   8   8   STA $03
05:8D9D   8   8   JSL $08C673       ; Advance on the same invocation.
05:8DA1   8   8   LDA $0F
05:8DA3   8   8   BPL $05:8DAD      ; Completion requires bit 7.
05:8DA5   8   8   LDA #$01
05:8DA7   8   8   STA $36           ; Clear the handshake high bit by writing 1.
05:8DA9   8   8   STZ $02
05:8DAB   8   8   STZ $03           ; Return to choice.
05:8DAD   8   8   RTS
```

### 05:8DAE

Throw substates.

```asm
; Source    M   X   Instruction       Interpretation
05:8DAE   8   8   LDX $03
05:8DB0   8   8   JMP ($8DB3,X)     ; Two word targets.
```

### 05:8DB7

Throw entry.

```asm
; Source    M   X   Instruction       Interpretation
05:8DB7   8   8   LDA #$01
05:8DB9   8   8   JSL $08C690       ; Select pose 1.
05:8DBD   8   8   STZ $37           ; Hide shield. Do not clear its condition.
05:8DBF   8   8   LDA #$02
05:8DC1   8   8   STA $03
05:8DC3   8   8   RTS
```

### 05:8DC4

Poll release flags.

```asm
; Source    M   X   Instruction       Interpretation
05:8DC4   8   8   JSL $08C673       ; Advance animation.
05:8DC8   8   8   LDA $0F
05:8DCA   8   8   BEQ $05:8DD4      ; Zero means no event.
05:8DCC   8   8   BPL $05:8DD5      ; Positive flag attempts a release. Bit 7 instead restarts wait.
05:8DCE   8   8   LDA #$02
05:8DD0   8   8   STA $02
05:8DD2   8   8   STZ $03           ; Wait runs before returning to caller.
05:8DD4   8   8   RTS
```

### 05:8DD5

Release attempt.

```asm
; Source    M   X   Instruction       Interpretation
05:8DD5   8   8   LDA #$3B
05:8DD7   8   8   JSL $00851E       ; Submit command $3B before checking capacity.
05:8DDB   8   8   JSL $00DB1C       ; Check the projectile pool, returning A8 X16.
```

### 05:8DDF

Allocate without checking prior outstanding status.

```asm
; Source    M   X   Instruction       Interpretation
05:8DDF   8  16   BNE $05:8DEA      ; Failure goes straight to width restoration and preserves +$38.
05:8DE1   8  16   LDA #$20
05:8DE3   8  16   JSR $8E65         ; Install projectile $20 and the owner link.
```

### 05:8DE6

Successful release and shared exit.

```asm
; Source    M   X   Instruction       Interpretation
05:8DE6   8   8   LDA #$01
05:8DE8   8   8   STA $38           ; Write 1 even if a prior disk is active.
05:8DEA   8   8   SEP #$10          ; Failure arrives with X16. Both paths leave X8.
05:8DEC   8   8   RTS
```

### 05:8DED

Hop substates.

```asm
; Source    M   X   Instruction       Interpretation
05:8DED   8   8   LDX $03
05:8DEF   8   8   JMP ($8DF2,X)     ; Jump by step without doubling.
```

### 05:8DFA

Launch vertically.

```asm
; Source    M   X   Instruction       Interpretation
05:8DFA   8   8   REP #$20
05:8DFC  16   8   STZ $1A           ; Horizontal word zero.
05:8DFE  16   8   LDA #$0507
05:8E01  16   8   STA $1C           ; Initial upward speed $0507 in 1/256 pixel units.
05:8E03  16   8   SEP #$20
05:8E05   8   8   STZ $1F
05:8E07   8   8   LDA #$40
05:8E09   8   8   STA $1E           ; Reduce upward speed by $40 each movement.
05:8E0B   8   8   STZ $37           ; Disable shield.
05:8E0D   8   8   LDA #$03
05:8E0F   8   8   JSL $08C690       ; Select pose 3.
05:8E13   8   8   LDA #$02
05:8E15   8   8   STA $03
05:8E17   8   8   RTS
```

### 05:8E18

Rise.

```asm
; Source    M   X   Instruction       Interpretation
05:8E18   8   8   JSL $00D98D       ; Apply gravity and integrate.
05:8E1C   8   8   LDA $1D
05:8E1E   8   8   BPL $05:8E24      ; First negative velocity switches step without testing the floor yet.
05:8E20   8   8   LDA #$04
05:8E22   8   8   STA $03
05:8E24   8   8   RTS
```

### 05:8E25

Descent.

```asm
; Source    M   X   Instruction       Interpretation
05:8E25   8   8   JSL $00D98D       ; Continue gravity.
05:8E29   8   8   JSL $08CD5E       ; Resolve movement using the geometry record.
05:8E2D   8   8   LDA $2B
05:8E2F   8   8   BIT #$04
05:8E31   8   8   BEQ $05:8E43      ; Require contact bit 2 to land.
05:8E33   8   8   LDA #$09
05:8E35   8   8   JSL $00851E       ; Submit landing command.
05:8E39   8   8   LDA #$02
05:8E3B   8   8   JSL $08C690       ; Select recovery pose 2.
05:8E3F   8   8   LDA #$06
05:8E41   8   8   STA $03
05:8E43   8   8   RTS
```

### 05:8E44

Recovery.

```asm
; Source    M   X   Instruction       Interpretation
05:8E44   8   8   JSL $08C673       ; Advance recovery.
05:8E48   8   8   LDA $0F
05:8E4A   8   8   BPL $05:8E52      ; Negative flag returns directly to wait.
05:8E4C   8   8   LDA #$02
05:8E4E   8   8   STA $02
05:8E50   8   8   STZ $03
05:8E52   8   8   RTS
```

### 05:8E53

Body removal.

```asm
; Source    M   X   Instruction       Interpretation
05:8E53   8   8   JML $00DB4B       ; Use placement-aware cleanup.
```

### 05:8E57

Alternate mode 6.

```asm
; Source    M   X   Instruction       Interpretation
05:8E57   8   8   LDA $33
05:8E59   8   8   TSB $11
05:8E5B   8   8   LDA #$04
05:8E5D   8   8   JSL $08C690       ; Select pose 4 without running choices.
05:8E61   8   8   JML $00D859       ; Send to draw service.
```

### 05:8E65

Shared child writer with X16 slot address.

```asm
; Source    M   X   Instruction       Interpretation
05:8E65   8  16   STA $000A,X       ; Set child ID.
05:8E68   8  16   INC $0000,X       ; Increment free occupancy byte to one.
05:8E6B   8  16   LDA $18
05:8E6D   8  16   STA $0018,X
05:8E70   8  16   LDA $16
05:8E72   8  16   STA $0016,X
05:8E75   8  16   LDA $11
05:8E77   8  16   STA $0011,X       ; Copy attributes including direction.
05:8E7A   8  16   REP #$20
05:8E7C  16  16   TDC               ; Read direct page, the body slot address.
05:8E7D  16  16   STA $0037,X       ; Store the whole owner word at child offsets $37 and $38. Position is deferred.
05:8E80  16  16   SEP #$30          ; Return A8 X8.
05:8E82   8   8   RTS
```

### 05:8E83

Shield lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
05:8E83   8   8   LDX $01
05:8E85   8   8   JMP ($8E88,X)     ; Bank $05 word dispatch.
```

### 05:8E8E

Configure shield before it can follow the owner.

```asm
; Source    M   X   Instruction       Interpretation
05:8E8E   8   8   LDA #$0C
05:8E90   8   8   STA $28           ; Response row $0C.
05:8E92   8   8   STZ $12
05:8E94   8   8   LDA #$01
05:8E96   8   8   STA $27           ; One HP.
05:8E98   8   8   LDA #$02
05:8E9A   8   8   STA $26           ; Contact damage two.
05:8E9C   8   8   REP #$20
05:8E9E  16   8   LDA #$D5E1
05:8EA1  16   8   STA $20           ; Held geometry.
05:8EA3  16   8   STZ $1A
05:8EA5  16   8   STZ $1C           ; Clear both velocity words but leave position fractions alone.
05:8EA7  16   8   SEP #$20
05:8EA9   8   8   STZ $1F
05:8EAB   8   8   STZ $1E
05:8EAD   8   8   LDA #$09
05:8EAF   8   8   JSL $08C690       ; Select pose 9.
05:8EB3   8   8   LDA #$02
05:8EB5   8   8   STA $01
05:8EB7   8   8   STZ $02           ; Start attached.
05:8EB9   8   8   RTL
```

### 05:8EBA

Validate link before reading visibility.

```asm
; Source    M   X   Instruction       Interpretation
05:8EBA   8   8   JSR $8FD8         ; Test owner existence, type and mode.
05:8EBD   8   8   BCS $05:8ED3      ; Invalid link queues removal.
05:8EBF   8   8   REP #$10
05:8EC1   8  16   LDX $37
05:8EC3   8  16   LDA $0037,X       ; Load owner enable through X16.
05:8EC6   8  16   SEP #$10
05:8EC8   8   8   BEQ $05:8ED7      ; Zero suppresses both logic and draw.
05:8ECA   8   8   LDX $02
05:8ECC   8   8   JSR ($8ED8,X)     ; Attached or returning.
05:8ECF   8   8   JML $00D859       ; Tail-call draw. The missed overlap path can leave X16.
```

### 05:8ED3

Invalid owner or hidden exit.

```asm
; Source    M   X   Instruction       Interpretation
05:8ED3   8   8   LDA #$04
05:8ED5   8   8   STA $01           ; Only the invalid-owner path changes mode.
05:8ED7   8   8   RTL
```

### 05:8EDC

Only held shields check hits.

```asm
; Source    M   X   Instruction       Interpretation
05:8EDC   8   8   JSR $8FBA         ; Copy owner pose coordinates.
05:8EDF   8   8   JSL $08D752       ; Contact service.
05:8EE3   8   8   JSL $08D79A       ; Check weapon result.
05:8EE7   8   8   BPL $05:8EFE      ; Only negative breaks the shield.
05:8EE9   8   8   LDA #$3E
05:8EEB   8   8   JSL $00851E       ; Issue break command.
05:8EEF   8   8   REP #$10
05:8EF1   8  16   LDX $37
05:8EF3   8  16   STZ $0036,X       ; Write zero to body condition.
05:8EF6   8  16   SEP #$10
05:8EF8   8   8   LDA #$02
05:8EFA   8   8   STA $02
05:8EFC   8   8   STZ $03           ; Return action starts next visible update.
05:8EFE   8   8   RTS
```

### 05:8EFF

Return steps.

```asm
; Source    M   X   Instruction       Interpretation
05:8EFF   8   8   LDX $03
05:8F01   8   8   JMP ($8F04,X)     ; Five word entries.
```

### 05:8F0E

Launch shield beside body.

```asm
; Source    M   X   Instruction       Interpretation
05:8F0E   8   8   JSR $8FBA         ; Refresh coordinates and direction.
05:8F11   8   8   BIT $11
05:8F13   8   8   REP #$20
05:8F15  16   8   LDA #$000C
05:8F18  16   8   BVS $05:8F1D      ; Direction bit selects +12 or -12.
05:8F1A  16   8   LDA #$FFF4
05:8F1D  16   8   CLC
05:8F1E  16   8   ADC $05
05:8F20  16   8   STA $05
05:8F22  16   8   LDA #$0480
05:8F25  16   8   STA $1C           ; Initial upward speed $480.
05:8F27  16   8   LDA #$D5E6
05:8F2A  16   8   STA $20           ; Switch to return geometry.
05:8F2C  16   8   SEP #$20
05:8F2E   8   8   LDA #$18
05:8F30   8   8   STA $1E           ; Gravity $18.
05:8F32   8   8   LDA #$06
05:8F34   8   8   JSL $08C690       ; Choose pose 6.
05:8F38   8   8   LDA #$02
05:8F3A   8   8   STA $03
05:8F3C   8   8   RTS
```

### 05:8F3D

Shield rise.

```asm
; Source    M   X   Instruction       Interpretation
05:8F3D   8   8   JSL $08C673       ; Advance pose.
05:8F41   8   8   JSL $00D98D       ; Apply gravity then move.
05:8F45   8   8   LDA $1D
05:8F47   8   8   BPL $05:8F4D      ; Start testing overlap after speed becomes negative.
05:8F49   8   8   LDA #$04
05:8F4B   8   8   STA $03
05:8F4D   8   8   RTS
```

### 05:8F4E

Shield descent and owner handshake.

```asm
; Source    M   X   Instruction       Interpretation
05:8F4E   8   8   JSL $08C673       ; Advance pose.
05:8F52   8   8   JSL $00D98D       ; Integrate before testing.
05:8F56   8   8   REP #$10
05:8F58   8  16   LDX $37
05:8F5A   8  16   JSL $08D865       ; Check return geometry against body using X16. For these records allow inclusive center differences up to 16 horizontally and 24 vertically.
05:8F5E   8  16   BCC $05:8F78      ; Miss returns with X16. Success reaches SEP after publishing.
05:8F60   8  16   LDX #$D5E1
05:8F63   8  16   STX $20           ; Restore held geometry.
05:8F65   8  16   LDX $37
05:8F67   8  16   LDA #$80
05:8F69   8  16   STA $0036,X       ; Write $80 to the owner, then stop vertical motion.
05:8F6C   8  16   SEP #$10
05:8F6E   8   8   STZ $1C
05:8F70   8   8   STZ $1D
05:8F72   8   8   STZ $1E
05:8F74   8   8   LDA #$06
05:8F76   8   8   STA $03
05:8F78   8   8   RTS               ; Shared RTS also reached from the miss path with 16-bit indexes.
```

### 05:8F79

Restore health and wait for the body to acknowledge.

```asm
; Source    M   X   Instruction       Interpretation
05:8F79   8   8   LDA #$09
05:8F7B   8   8   JSL $08C690       ; Set pose 9.
05:8F7F   8   8   LDA #$01
05:8F81   8   8   STA $27           ; Restore 1 HP.
05:8F83   8   8   LDA #$08
05:8F85   8   8   STA $03
05:8F87   8   8   REP #$10
05:8F89   8  16   LDX $37
05:8F8B   8  16   LDA $0036,X
05:8F8E   8  16   BMI $05:8F99      ; Negative owner condition selects pose-relative attachment.
05:8F90   8  16   SEP #$10
05:8F92   8   8   STZ $02
05:8F94   8   8   STZ $03
05:8F96   8   8   JMP $8FBA         ; Once clear, restore ordinary following immediately.
```

### 05:8F99

Pose-relative attachment while $80 is set.

```asm
; Source    M   X   Instruction       Interpretation
05:8F99   8  16   REP #$30
05:8F9B  16  16   LDX $37
05:8F9D  16  16   LDA $000F,X
05:8FA0  16  16   AND #$007F        ; Mask to seven bits and double for a word index.
05:8FA3  16  16   ASL A
05:8FA4  16  16   TAY
05:8FA5  16  16   LDA $0005,X
05:8FA8  16  16   STA $05
05:8FAA  16  16   LDA $0008,X
05:8FAD  16  16   SEC
05:8FAE  16  16   SBC $D5F9,Y       ; Subtract the word at $06:D5F9+2*i. Values 16 and 8 for i=0,1. No explicit cap here.
05:8FB1  16  16   STA $08
05:8FB3  16  16   SEP #$30
05:8FB5   8   8   RTS
```

### 05:8FB6

Remove shield.

```asm
; Source    M   X   Instruction       Interpretation
05:8FB6   8   8   JML $00DB5C       ; Direct cleanup without placement reset.
```

### 05:8FBA

Follow owner.

```asm
; Source    M   X   Instruction       Interpretation
05:8FBA   8   8   REP #$30
05:8FBC  16  16   LDX $37
05:8FBE  16  16   LDA $0005,X
05:8FC1  16  16   STA $05           ; Copy integer X only.
05:8FC3  16  16   LDA $0008,X
05:8FC6  16  16   STA $08           ; Copy integer Y only.
05:8FC8  16  16   SEP #$20
05:8FCA   8  16   LDA #$40
05:8FCC   8  16   TRB $11
05:8FCE   8  16   LDA $0011,X
05:8FD1   8  16   AND #$40
05:8FD3   8  16   TSB $11           ; Replace just bit 6 of attributes.
05:8FD5   8  16   SEP #$10
05:8FD7   8   8   RTS
```

### 05:8FD8

Reject missing, wrong-type, retiring or alternate-mode owners.

```asm
; Source    M   X   Instruction       Interpretation
05:8FD8   8   8   REP #$10
05:8FDA   8  16   LDX $37
05:8FDC   8  16   LDA $0000,X
05:8FDF   8  16   BEQ $05:8FF3      ; Require nonzero occupied byte.
05:8FE1   8  16   LDA $000A,X
05:8FE4   8  16   CMP #$49
05:8FE6   8  16   BNE $05:8FF3      ; Require ID $49.
05:8FE8   8  16   LDA $0001,X
05:8FEB   8  16   CMP #$04
05:8FED   8  16   BEQ $05:8FF3      ; Reject mode 4.
05:8FEF   8  16   CMP #$06
05:8FF1   8  16   BNE $05:8FF7      ; Reject 6 as well. Other modes reach carry clear.
05:8FF3   8  16   SEP #$10
05:8FF5   8   8   SEC               ; Carry set means invalid.
05:8FF6   8   8   RTS
```

### 05:8FF7

Accepted link.

```asm
; Source    M   X   Instruction       Interpretation
05:8FF7   8  16   SEP #$10
05:8FF9   8   8   CLC               ; Carry clear.
05:8FFA   8   8   RTS
```

### 05:8FFB

Disk lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
05:8FFB   8   8   LDX $01
05:8FFD   8   8   JMP ($9000,X)     ; Only create and active handlers.
```

### 05:9004

Initial disk placement reads the owner position at initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:9004   8   8   LDA #$02
05:9006   8   8   STA $26
05:9008   8   8   STA $27           ; Two HP and two contact damage.
05:900A   8   8   STZ $30
05:900C   8   8   STZ $28
05:900E   8   8   REP #$30
05:9010  16  16   LDA #$D5EB
05:9013  16  16   STA $20           ; Disk geometry.
05:9015  16  16   LDX $37           ; Read raw owner link with no validation here.
05:9017  16  16   LDY #$0400
05:901A  16  16   LDA #$0024
05:901D  16  16   BIT $10
05:901F  16  16   BVS $05:9027      ; Word BIT reads bit 6 of +$11. Right uses +36 and +1024, left -36 and -1024.
05:9021  16  16   LDY #$FC00
05:9024  16  16   LDA #$FFDC
05:9027  16  16   STY $1A
05:9029  16  16   STZ $1C
05:902B  16  16   CLC
05:902C  16  16   ADC $0005,X
05:902F  16  16   STA $05           ; Owner integer X plus launch offset.
05:9031  16  16   LDA $0008,X
05:9034  16  16   SEC
05:9035  16  16   SBC #$000A
05:9038  16  16   STA $08           ; Owner Y minus ten.
05:903A  16  16   SEP #$30
05:903C   8   8   STZ $04
05:903E   8   8   STZ $07           ; Zero both fractions.
05:9040   8   8   STZ $1F
05:9042   8   8   STZ $1E
05:9044   8   8   LDA #$64
05:9046   8   8   STA $3A           ; 100 active updates.
05:9048   8   8   LDA #$0A
05:904A   8   8   JSL $08C690       ; Select pose 10.
05:904E   8   8   LDA #$04
05:9050   8   8   STA $12           ; Draw list selector 4.
05:9052   8   8   LDA #$02
05:9054   8   8   STA $01
05:9056   8   8   STZ $02
05:9058   8   8   JML $00D859       ; Initial draw skips lifetime decrement.
```

### 05:905C

Active disk order.

```asm
; Source    M   X   Instruction       Interpretation
05:905C   8   8   JSL $00D813       ; Outer camera test before motion.
05:9060   8   8   BCS $05:9084      ; Cull directly to cleanup.
05:9062   8   8   JSL $08C673       ; Advance pose.
05:9066   8   8   LDX $02
05:9068   8   8   JSR ($9098,X)     ; Run one movement handler.
05:906B   8   8   JSL $08D752       ; Contact before expiry.
05:906F   8   8   DEC $3A           ; All four phases spend the same lifetime.
05:9071   8   8   BEQ $05:9084      ; Zero cleans up without drawing.
05:9073   8   8   LDA $3A
05:9075   8   8   CMP #$1E
05:9077   8   8   BCS $05:907F      ; 30 or more always request drawing.
05:9079   8   8   LDA $09CC
05:907C   8   8   LSR A
05:907D   8   8   BCC $05:9083      ; Below 30, even logic counters suppress draw.
05:907F   8   8   JML $00D859       ; Still subject to narrow camera test.
```

### 05:9083

Blink skip.

```asm
; Source    M   X   Instruction       Interpretation
05:9083   8   8   RTL               ; Remain active.
```

### 05:9084

Cleanup on culling or timeout.

```asm
; Source    M   X   Instruction       Interpretation
05:9084   8   8   REP #$10
05:9086   8  16   LDX $37
05:9088   8  16   LDA $000A,X       ; Only the parent type is read.
05:908B   8  16   CMP #$49
05:908D   8  16   BNE $05:9092      ; No occupancy, mode, generation or sibling test.
05:908F   8  16   STZ $0038,X       ; Clear owner flag even if a newer projectile exists.
05:9092   8  16   SEP #$10
05:9094   8   8   JML $00DB67       ; Free immediately.
```

### 05:90A0

Outward crossing.

```asm
; Source    M   X   Instruction       Interpretation
05:90A0   8   8   JSL $00D9AF       ; Move at full velocity first.
05:90A4   8   8   REP #$20
05:90A6  16   8   BIT $10
05:90A8  16   8   BVS $05:90B3      ; Branch right on attribute bit 6.
05:90AA  16   8   LDA $05
05:90AC  16   8   CMP $09DD
05:90AF  16   8   BCC $05:90BA      ; Unsigned left pass requires X strictly below player X.
05:90B1  16   8   BRA $05:90C8
```

### 05:90B3

Right pass and brake setup.

```asm
; Source    M   X   Instruction       Interpretation
05:90B3  16   8   LDA $05
05:90B5  16   8   CMP $09DD
05:90B8  16   8   BCC $05:90C8      ; Right pass includes equality.
05:90BA  16   8   SEP #$20
05:90BC   8   8   LDA #$18
05:90BE   8   8   STA $1F           ; Brake by 24 per update.
05:90C0   8   8   LDA #$08
05:90C2   8   8   STA $1E           ; Gain 8 upward per update.
05:90C4   8   8   LDA #$02
05:90C6   8   8   STA $02
05:90C8   8   8   SEP #$20          ; Restore A8 for either branch.
05:90CA   8   8   RTS
```

### 05:90CB

Left brake.

```asm
; Source    M   X   Instruction       Interpretation
05:90CB   8   8   REP #$20
05:90CD  16   8   BIT $10
05:90CF  16   8   BVS $05:90DD      ; Right goes to subtraction.
05:90D1  16   8   LDA $1F
05:90D3  16   8   AND #$00FF
05:90D6  16   8   CLC
05:90D7  16   8   ADC $1A           ; Left adds 24 to signed velocity.
05:90D9  16   8   STA $1A
05:90DB  16   8   BRA $05:90EB
```

### 05:90DD

Right brake and shared rise.

```asm
; Source    M   X   Instruction       Interpretation
05:90DD  16   8   LDA $1F
05:90DF  16   8   AND #$00FF
05:90E2  16   8   SEC
05:90E3  16   8   SBC $1A
05:90E5  16   8   EOR #$FFFF        ; Negate brake minus velocity to subtract 24.
05:90E8  16   8   INC A
05:90E9  16   8   STA $1A
05:90EB  16   8   LDA $1E
05:90ED  16   8   AND #$00FF
05:90F0  16   8   CLC
05:90F1  16   8   ADC $1C           ; Add 8 to upward velocity.
05:90F3  16   8   STA $1C
05:90F5  16   8   JSL $00D9AF       ; Integrate before clamping. The last step overshoots by 8 subpixels.
```

### 05:90F9

Left stop condition.

```asm
; Source    M   X   Instruction       Interpretation
05:90F9  16   8   SEP #$20
05:90FB   8   8   BIT $11
05:90FD   8   8   BVS $05:9105      ; Right uses the other sign test.
05:90FF   8   8   LDA $1B
05:9101   8   8   BMI $05:9117      ; Continue while negative.
05:9103   8   8   BRA $05:9109
```

### 05:9105

Right stop and common clamp.

```asm
; Source    M   X   Instruction       Interpretation
05:9105   8   8   LDA $1B
05:9107   8   8   BPL $05:9117      ; Continue while nonnegative.
05:9109   8   8   LDA #$1E
05:910B   8   8   STA $39           ; Set 30 updates of vertical motion.
05:910D   8   8   STZ $1A
05:910F   8   8   STZ $1B           ; Erase horizontal speed only.
05:9111   8   8   STZ $1F
05:9113   8   8   LDA #$04
05:9115   8   8   STA $02           ; Enter action 4.
05:9117   8   8   RTS
```

### 05:9118

Vertical motion continues during the nominal pause.

```asm
; Source    M   X   Instruction       Interpretation
05:9118   8   8   JSL $00D98D       ; Subtract 8 then integrate.
05:911C   8   8   DEC $39
05:911E   8   8   BNE $05:913F      ; Do not aim until 30 movements have elapsed.
05:9120   8   8   JSL $08DD6A       ; Sample a 32-way direction once.
05:9124   8   8   ASL A
05:9125   8   8   ASL A
05:9126   8   8   TAX               ; Four bytes per heading, offset 0..124.
05:9127   8   8   REP #$20
05:9129  16   8   LDA $F324,X       ; Read horizontal word at $06:F324+4*i.
05:912C  16   8   ASL A
05:912D  16   8   STA $1A
05:912F  16   8   LDA $F326,X       ; Vertical word follows. Both components are doubled.
05:9132  16   8   ASL A
05:9133  16   8   STA $1C
05:9135  16   8   SEP #$20
05:9137   8   8   STZ $1F
05:9139   8   8   STZ $1E
05:913B   8   8   LDA #$06
05:913D   8   8   STA $02           ; Flight movement starts on a later invocation if any lifetime remains.
05:913F   8   8   RTS
```

### 05:9140

Final flight.

```asm
; Source    M   X   Instruction       Interpretation
05:9140   8   8   JSL $00D9AF       ; Integrate the stored vector without reacquiring the target.
05:9144   8   8   RTS
```

### 08:CD5E

Body descent collision entry.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20           ; Require geometry at +$20.
08:CD64  16  16   BEQ $08:CD7B
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD               ; Use page zero for scratch with the actor base in X.
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear contact bits.
08:CD75  16  16   JSR $CE4C         ; Resolve horizontal displacement first.
08:CD78  16  16   JSR $CD8D         ; Process vertical displacement.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore entry widths.
```

### 08:CD7D

Return to hop.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; A8 and X8 restored on this path.
```

### 08:CD85

No change in integer Y.

```asm
; Source    M   X   Instruction       Interpretation
08:CD85  16  16   LDA $1C,X         ; Check upward speed instead.
08:CD87  16  16   BEQ $08:CD7E
08:CD89  16  16   BPL $08:CD95
08:CD8B  16  16   BRA $08:CDE2      ; Negative speed still reaches downward probes.
```

### 08:CD8D

Vertical movement direction.

```asm
; Source    M   X   Instruction       Interpretation
08:CD8D  16  16   LDA $08,X
08:CD8F  16  16   CMP $24,X         ; Compare with the saved pre-update Y.
08:CD91  16  16   BEQ $08:CD85
08:CD93  16  16   BPL $08:CDE2      ; A positive displacement enters downward probes.
```

### 08:CDE2

Downward probes run center first, then left and right.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE2  16  16   SEP #$20
08:CDE4   8  16   LDY #$0004        ; Default additional depth four.
08:CDE7   8  16   LDA $1F2E
08:CDEA   8  16   BEQ $08:CDEF
08:CDEC   8  16   LDY #$0006        ; Nonzero $1F2E selects six.
08:CDEF   8  16   LDA $2F,X
08:CDF1   8  16   BEQ $08:CDF6
08:CDF3   8  16   LDY #$0000        ; Nonzero actor +$2F overrides either with zero.
08:CDF6   8  16   TYA
08:CDF7   8  16   ORA #$80
08:CDF9   8  16   STA $08           ; Mark the center with bit 7.
08:CDFB   8  16   LDY $20,X
08:CDFD   8  16   LDA $0006,Y
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y
08:CE04   8  16   STA $2A,X         ; Body geometry uses 2+16=18 below origin before extra depth.
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X
08:CE12   8  16   JSR $D14E         ; Test center X first.
08:CE15   8  16   BNE $08:CE49      ; Stop on acceptance.
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F
08:CE1B   8  16   STA $08           ; Clear center flag before side probes.
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y       ; Subtract 11 from center X.
08:CE2D   8  16   STA $29,X
08:CE2F   8  16   JSR $D14E         ; Test left.
08:CE32   8  16   BNE $08:CE49
08:CE34   8  16   LDY $20,X
08:CE36   8  16   LDA $0005,Y
08:CE39   8  16   BIT $11,X
08:CE3B   8  16   BVC $08:CE40
08:CE3D   8  16   EOR #$FF
08:CE3F   8  16   INC A
08:CE40   8  16   CLC
08:CE41   8  16   ADC $0007,Y       ; Add 11 to center X.
08:CE44   8  16   STA $29,X
08:CE46   8  16   JSR $D14E         ; Test right last.
08:CE49   8  16   REP #$30
```

### 08:D14E

Temporary probe depth and tile-response dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D14E   8  16   LDA $2A,X
08:D150   8  16   PHA
08:D151   8  16   LDA $08
08:D153   8  16   AND #$7F          ; Keep depth without center bit.
08:D155   8  16   CLC
08:D156   8  16   ADC $2A,X
08:D158   8  16   STA $2A,X         ; Temporarily add 4, 6 or 0 before reading terrain.
08:D15A   8  16   JSR $CB6F         ; Read one collision descriptor.
08:D15D   8  16   STA $2E,X
08:D15F   8  16   STA $18
08:D161   8  16   AND #$3F          ; Lower six bits choose a word index after doubling.
08:D163   8  16   ASL A
08:D164   8  16   XBA
08:D165   8  16   LDA #$00
08:D167   8  16   XBA
08:D168   8  16   TAY
08:D169   8  16   STY $28
08:D16B   8  16   STX $2C
08:D16D   8  16   PLA
08:D16E   8  16   STA $2A,X         ; Restore unextended foot offset.
08:D170   8  16   LDX $2C
08:D172   8  16   LDA #$FB
08:D174   8  16   AND $2B,X
08:D176   8  16   STA $2B,X         ; Clear contact bit 2.
08:D178   8  16   STZ $01
08:D17A   8  16   STZ $03
08:D17C   8  16   LDA $2A,X
08:D17E   8  16   STA $02
08:D180   8  16   BPL $08:D184
08:D182   8  16   DEC $03
08:D184   8  16   LDY $05,X
08:D186   8  16   STY $10
08:D188   8  16   LDY $08,X
08:D18A   8  16   STY $12
08:D18C   8  16   LDX $28
08:D18E   8  16   JSR ($D1AA,X)     ; Use $08:D1AA + 2*(descriptor & $3F).
08:D191   8  16   BEQ $08:D1A4      ; Zero means no hit.
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; Set contact bit 2 for an accepted surface.
08:D19B   8  16   JSR $D5A9         ; Run post-contact service.
08:D19E   8  16   JSR $CEA8         ; Commit adjusted coordinates when enabled.
08:D1A1   8  16   LDA #$01
08:D1A3   8  16   RTS
```

### 08:D1A4

Unaccepted probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D1A4   8  16   LDX $2C
08:D1A6   8  16   JSR $CEA8         ; Run the same conditional coordinate helper.
08:D1A9   8  16   RTS
```

### 08:D22A

Descriptor low bits zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D22A   8  16   LDA $1F2E
08:D22D   8  16   BEQ $08:D23F      ; Skip player writes when the global flag is clear.
08:D22F   8  16   LDA #$01
08:D231   8  16   TRB $0A48
08:D234   8  16   LDA #$40
08:D236   8  16   STA $09F6
08:D239   8  16   LDY #$FA80
08:D23C   8  16   STY $0A37
08:D23F   8  16   LDA #$00          ; Return zero regardless.
08:D241   8  16   RTS
```

### 08:D26A

Descriptor low bits one.

```asm
; Source    M   X   Instruction       Interpretation
08:D26A   8  16   LDA $08
08:D26C   8  16   BMI $08:D271      ; A center probe uses a separate height comparison.
08:D26E   8  16   JMP $D351         ; A side probe instead jumps to the alternate response.
```

### 08:D271

Center probe for response 1.

```asm
; Source    M   X   Instruction       Interpretation
08:D271   8  16   LDA $0C
08:D273   8  16   LSR A             ; Halve the local X coordinate.
08:D274   8  16   STA $00
08:D276   8  16   LDA #$10
08:D278   8  16   SEC
08:D279   8  16   SBC $00           ; Subtract from 16.
08:D27B   8  16   CMP $0E
08:D27D   8  16   BCC $08:D29D      ; Take the branch if the resulting height is below local Y.
08:D27F   8  16   JMP $D351         ; Otherwise join the alternate response.
```

### 08:CB6F

Compute local collision coordinates from the probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CB6F   8  16   PHD
08:CB70   8  16   PHX
08:CB71   8  16   PHP
08:CB72   8  16   SEP #$20
08:CB74   8  16   REP #$10
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; Sign-extend the horizontal probe offset.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Sign-extend vertical offset after adding depth.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C           ; Local X is (probeX & 15)+1.
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E           ; Local Y is (probeY & 15)+1.
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Compute the map index.
08:CBB5  16  16   LDA $7E2800,X     ; Read the terrain entry.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Resolve through the collision pointer.
08:CBC6  16  16   AND #$00FF
08:CBC9  16  16   PLP               ; Restore caller widths.
```

### 08:CBCA

Return terrain byte.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8  16   PLX
08:CBCB   8  16   PLD
08:CBCC   8  16   RTS               ; Return to the per-probe routine.
```

### 08:D29D

Accepted response 1 adjusts the integer coordinate.

```asm
; Source    M   X   Instruction       Interpretation
08:D29D   8  16   REP #$21          ; Clear carry and select 16-bit accumulator.
08:D29F  16  16   LDX $2C
08:D2A1  16  16   LDA $0A
08:D2A3  16  16   ADC #$000F        ; Start at the bottom pixel of the current probe tile.
08:D2A6  16  16   SEC
08:D2A7  16  16   SBC $00           ; Subtract half the local X.
08:D2A9  16  16   SEC
08:D2AA  16  16   SBC $02           ; Subtract original foot offset, before additional depth.
08:D2AC  16  16   STA $08,X         ; Store the resulting integer Y.
08:D2AE  16  16   LDA $1F2E
08:D2B1  16  16   AND #$00FF
08:D2B4  16  16   BEQ $08:D2CE      ; Global zero skips the auxiliary movement path.
08:D2B6  16  16   BIT $17
08:D2B8  16  16   BPL $08:D2CC
08:D2BA  16  16   LDA $A7,X
08:D2BC  16  16   CLC
08:D2BD  16  16   ADC #$FC00
08:D2C0  16  16   CMP #$FC00
08:D2C3  16  16   BPL $08:D2C8
08:D2C5  16  16   LDA #$FC00
08:D2C8  16  16   STA $A7,X         ; Optional auxiliary write, not assumed active for Disk Boy.
08:D2CA  16  16   BRA $08:D2CE
```

### 08:D2CC

Potential secondary adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D2CC  16  16   STZ $A7,X
08:D2CE  16  16   BIT $17
08:D2D0  16  16   BVC $08:D2E5      ; Scratch flag bit 6 of +$18 selects an additional horizontal correction.
08:D2D2  16  16   LDA $04,X
08:D2D4  16  16   CLC
08:D2D5  16  16   ADC #$FEE0
08:D2D8  16  16   STA $04,X         ; Shift 288 subpixels left.
08:D2DA  16  16   SEP #$20
08:D2DC   8  16   LDA $06,X
08:D2DE   8  16   ADC #$FF
08:D2E0   8  16   STA $06,X
08:D2E2   8  16   JSR $CE4C         ; Repeat horizontal check after adjustment.
```

### 08:D2E5

Accepted response exit.

```asm
; Source    M   X   Instruction       Interpretation
08:D2E5  16  16   SEP #$20
08:D2E7   8  16   LDA #$01          ; Return 1 for the contact write.
08:D2E9   8  16   RTS
```

### 08:D351

Rejected response exit.

```asm
; Source    M   X   Instruction       Interpretation
08:D351   8  16   LDA #$00          ; Return zero.
08:D353   8  16   RTS
```

### 08:CEA8

Conditional coordinate restoration.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA8   8  16   LDA $14
08:CEAA   8  16   BEQ $08:CEB4      ; A zero restoration flag preserves the response coordinates.
08:CEAC   8  16   LDY $10
08:CEAE   8  16   STY $05,X
08:CEB0   8  16   LDY $12
08:CEB2   8  16   STY $08,X         ; Otherwise restore saved integer Y after X.
08:CEB4   8  16   RTS
```

### 08:D865

Validate shield geometry.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20
08:D868   8  16   BNE $08:D86D      ; Missing geometry yields carry clear.
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Validate owner geometry.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X
08:D870   8  16   BNE $08:D875      ; Require nonzero geometry on both sides.
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:D875

Return-shield overlap with owner.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Keep owner X in scratch.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C         ; Keep shield X separately.
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Y indexes owner geometry.
08:D89E   8  16   LDX $20           ; X indexes shield geometry.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Change direct page to zero.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add half widths 7 and 9.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add half heights 8 and 16.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07           ; Word BIT reads owner attribute bit 6 from scratch +8.
08:D8CD  16  16   BVC $08:D8D3
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; Use shield attribute bit 6 from scratch +9.
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Horizontal center difference includes both signed offsets.
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF        ; Take absolute magnitude.
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Carry set includes the boundary at 16.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; A miss skips vertical comparison.
08:D913  16  16   LDA $0001,Y
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Compare shield Y with body Y+2.
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Carry includes a vertical distance of 24.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL               ; Return carry with A8 and X16.
```

### 08:CE4C

Horizontal clearance before floor probes.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4C  16  16   REP #$30
08:CE4E  16  16   LDA $05,X
08:CE50  16  16   SEC
08:CE51  16  16   SBC $22,X         ; Compare current and saved X.
08:CE53  16  16   STA $00
08:CE55  16  16   SEP #$20
08:CE57   8  16   BEQ $08:CEA5      ; Equal integer X goes straight to the return at $08:CEA5.
```

### 08:CEA5

Horizontal exit.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA5   8  16   REP #$30          ; Leave both widths at 16.
08:CEA7  16  16   RTS
```

### 08:CC3C

Map selection for a downward probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Set scratch pointer to $7E:E800.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; Use tile row within the 256-pixel scene, times 32.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE        ; Even byte offset for the column within the row.
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Store the combined intra-scene offset.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F
08:CC64  16  16   STA $04           ; Five scene-column bits.
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04           ; Add scene row times 32.
08:CC71  16  16   TAY
08:CC72  16  16   LDA [$10],Y       ; Read scene number through scratch pointer.
08:CC74  16  16   AND #$00FF
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A             ; Scale the low byte by 512.
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06
08:CC7D  16  16   TAX               ; X indexes the scene tile word in $7E:2800.
08:CC7E  16  16   RTS
```

### 08:D5A9

Post-contact flag service.

```asm
; Source    M   X   Instruction       Interpretation
08:D5A9   8  16   LDA $1F2E
08:D5AC   8  16   BPL $08:D5B4      ; A nonnegative $1F2E skips both extra writes.
08:D5AE   8  16   STZ $0A51
08:D5B1   8  16   STZ $0A52
08:D5B4   8  16   RTS
```

### 00:8036

Default data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Normalize widths after the startup copy.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DBR $06 for ordinary absolute data references.
```

### 08:DD6A

Disk acquisition snapshot.

```asm
; Source    M   X   Instruction       Interpretation
08:DD6A   8   8   PHP
08:DD6B   8   8   REP #$20
08:DD6D  16   8   LDA $05
08:DD6F  16   8   STA $0000         ; Save disk integer X.
08:DD72  16   8   LDA $08
08:DD74  16   8   STA $0002         ; Save disk Y.
08:DD77  16   8   LDA $09DD
08:DD7A  16   8   STA $0004         ; Read current player X.
08:DD7D  16   8   LDA $09E0
08:DD80  16   8   STA $0006         ; Read player Y only when the 30-count delay has elapsed.
08:DD83  16   8   BRA $08:DD88
```

### 08:DD88

Select one of 32 directions.

```asm
; Source    M   X   Instruction       Interpretation
08:DD88  16   8   SEP #$10
08:DD8A  16   8   PHD
08:DD8B  16   8   LDA #$0000
08:DD8E  16   8   TCD               ; Use direct page zero for coordinate scratch.
08:DD8F  16   8   LDX #$00
08:DD91  16   8   LDA $04
08:DD93  16   8   SEC
08:DD94  16   8   SBC $00           ; Player X minus disk X.
08:DD96  16   8   STA $08
08:DD98  16   8   BPL $08:DDA6
08:DD9A  16   8   EOR #$FFFF
08:DD9D  16   8   INC A
08:DD9E  16   8   STA $08
08:DDA0  16   8   TXA
08:DDA1  16   8   CLC
08:DDA2  16   8   ADC #$0020        ; Add 32 to the table index for a negative horizontal delta.
08:DDA5  16   8   TAX
08:DDA6  16   8   LDA $02
08:DDA8  16   8   SEC
08:DDA9  16   8   SBC $06           ; Disk Y minus player Y.
08:DDAB  16   8   STA $0A
08:DDAD  16   8   BPL $08:DDBB
08:DDAF  16   8   EOR #$FFFF
08:DDB2  16   8   INC A
08:DDB3  16   8   STA $0A
08:DDB5  16   8   TXA
08:DDB6  16   8   CLC
08:DDB7  16   8   ADC #$0010        ; Add 16 for a negative vertical delta.
08:DDBA  16   8   TAX
08:DDBB  16   8   LDA $0A
08:DDBD  16   8   CMP $08
08:DDBF  16   8   BCS $08:DDCF      ; Keep vertical as the major axis on ties.
08:DDC1  16   8   PHA
08:DDC2  16   8   LDA $08
08:DDC4  16   8   STA $0A
08:DDC6  16   8   PLA
08:DDC7  16   8   STA $08
08:DDC9  16   8   TXA
08:DDCA  16   8   CLC
08:DDCB  16   8   ADC #$0008        ; Add 8 if horizontal is larger.
08:DDCE  16   8   TAX
08:DDCF  16   8   LDA $08
08:DDD1  16   8   ASL A
08:DDD2  16   8   ASL A
08:DDD3  16   8   ASL A
08:DDD4  16   8   STA $08           ; Small magnitude times eight in 16 bits.
08:DDD6  16   8   LDA $0A
08:DDD8  16   8   ASL A
08:DDD9  16   8   STA $0C           ; Twice the major magnitude for successive thresholds.
08:DDDB  16   8   LDY #$04          ; At most four index increments.
08:DDDD  16   8   LDA $0A
08:DDDF  16   8   CMP $08
08:DDE1  16   8   BCS $08:DDEE      ; Stop once the odd multiple of the major magnitude reaches the scaled minor one.
08:DDE3  16   8   LDA $0A
08:DDE5  16   8   CLC
08:DDE6  16   8   ADC $0C
08:DDE8  16   8   STA $0A
08:DDEA  16   8   INX
08:DDEB  16   8   DEY
08:DDEC  16   8   BNE $08:DDDD
08:DDEE  16   8   PLD
08:DDEF  16   8   SEP #$20
08:DDF1   8   8   LDA $B04F,X       ; Eight groups of eight, offsets 0..4 per group. The 40 addressed bytes collectively select every heading 0..31.
08:DDF4   8   8   PLP               ; Return to caller mode.
```

### 08:DDF5

Heading return.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF5   8   8   RTL               ; A8 and X8 for the disk caller.
```

## Sources

- `docs/enemies/native/review/X2-DiskBoy08.md`
- `docs/enemies/native/disk-boy-source.json`
- `docs/enemies/native/disk-boy-validation.md`
- `docs/enemies/native/captures/disk-boy-actors.csv`
- `XSharp.Tests/DiskBoyProjectileTests.cs`
- `XSharp.Tests/X2DiskBoy08ReviewTests.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoy08.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyShield.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyShieldMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/DiskBoyProjectileMotion.cs`
- `XSharp.Tests/XSharp.Tests.csproj`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`

## Open questions

- No new gameplay or C# test was run. The captures do not exercise same-ID slot reuse, global entity exhaustion or all camera edge cases.
- The two known reattachment offsets do not prove a hard bound on pose flags. The caller selecting body mode 6 and precise draw-list saturation effects remain open.
- The engine derives its context inputs from current weapons and player state. Equivalence with every original $1F1E and $0A07 writer remains unverified.
- DiskBoyMotion.ResolveFloor checks left, center and right at Y+22 and snaps to a solid block. The original tests center first, using 18+4 by default, 18+6 for nonzero $1F2E or 18 for nonzero +$2F. A static counterexample uses integer X=23, Y=150 after descending from 149, unchanged X and default depth. With terrain $01 at the center (23,172) and clear side tiles, local coordinates are (8,13). Since 16-4 is below 13, the response writes Y=160+15-4-18=153 and sets contact bit 2. The C# IsSolidBlock check excludes SLOPE_16_8 ($01), so that isolated setup gives no landing. This is a constructed test case. No placement was shown to encounter it.
- The flight formula assumes an uninterrupted update sequence. On a pass at k=27 the vector is selected before deletion but never integrated. Camera removal or unusual scheduling can shorten the observed sequence. DiskBoyProjectileTests compares retained active records. It does not compare owner +$38 across two simultaneous allocations.
