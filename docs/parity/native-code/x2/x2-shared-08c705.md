# X2 — CF-0 linked-part commands and completion timing

Static X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. All 32 direct long calls to $08C705 belong to five roles of type 3 ID $0E, Gigantic Mechaniloid CF-0. Three call sites choose between two selectors, making 35 distinct selections. The routine immediately distributes a variable-length control record to existing children. A separate advance call decrements the role timer before the role tests completion. The $90 command pairs selectors $19 and $1A. Both acknowledge after 111 advances because the second role compares only the low nibble. The same masked comparison matters for $12 and $15. In contrast, $1C and $1E loop every 33 and 32 advances with no match at the full-byte test. A new command can interrupt them.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Role direct page | +$02 | 1 | Command byte offset from mailbox low seven bits. Receipt also resets phase. | `07:A2D3`, `07:9A9B`, `07:9AE7`, `07:9D69` |
| Role direct page | +$03 | 1 | Per-command phase. Most handlers use zero and two. Two branch-based handlers increment it and test for nonzero instead. | `07:A2D5`, `07:9AC3`, `07:9ACE`, `07:9EC8`, `07:A26E` |
| Role direct page | +$0B | 1 | Role selector. Five consumers have raw values $02, $04, $06, $08 and $0C. | `07:9329` |
| Role direct page | +$10 | 1 | Byte offset of this role in the $7FBE00 child vector. The allocator stores the starting offset. Advance reuses it unchanged. | `08:C7E1`, `08:C70F`, `08:C6E9`, `08:C88C`, `08:C8FF` |
| Role direct page | +$12 | 1 | Unsigned bias for child +$12. Zero in roles $02 and $06, four in the other three. | `07:9A77`, `07:9B9E`, `07:9CC4`, `07:9E12`, `07:A21F`, `08:C77C` |
| Role direct page | +$13 | 1 | Remaining dwell in advance visits. Compared after the decrement or after the next dwell has already been installed. | `08:C73E`, `08:C6E1`, `07:9AE1`, `07:9EDF` |
| Role direct page | +$14 | 2 | Cursor in bank $08. Base plus a relative selector word gives the header. After distribution it points 3 + 8 times count bytes beyond that header. Zero next dwell selects an extension with the displacement at offset two. | `08:C722`, `08:C734`, `08:C738`, `08:C79E`, `08:C6F1`, `08:C6FB`, `08:C701` |
| Role direct page | +$16 | 1 | Control family zero. Twice this byte selects a bank-local word at $0885DD. Group setup uses a separate table in bank $06. | `07:9A79`, `07:9BA0`, `07:9CC6`, `07:9E14`, `07:A221`, `08:C717`, `08:C7BF` |
| Role direct page | +$19 | 1 | Shared tag copied to every addressed child. Most waits compare all bits. The continuation at $079ED7 explicitly masks to four bits. | `08:C74E`, `08:C762`, `07:9AE3`, `07:9D27`, `07:9EDB` |
| Linked child via X | +$10 | 1 | First control-entry byte, stored unconditionally. | `08:C769` |
| Linked child via X | +$11 | 1 | Fourth entry byte. Replaces the initial combination of source attributes. | `08:C816`, `08:C8A7`, `08:C784` |
| Linked child via X | +$12 | 1 | Third entry byte plus role bias modulo 256. | `08:C77E` |
| Linked child via X | +$17 | 1 | Second entry byte unless equal to $FF, which retains the former value. | `08:C775` |
| Linked child via X | +$19 | 1 | Copy of the current role tag. | `08:C764` |
| Linked child via X | +$1A | 2 | First little-endian word at entry offset four. | `08:C797` |
| Linked child via X | +$1C | 2 | Second little-endian word at entry offset six. | `08:C7A0` |
| Low WRAM scratch | $0000 | 2 | Child count zero-extended from the header, decremented once per entry. Reused by other services. | `08:C746`, `08:C749`, `08:C7A9` |
| Low WRAM scratch | $000C | 2 | Current byte index in the WRAM vector, advancing by two. | `08:C714`, `08:C758`, `08:C7A3`, `08:C7A6` |
| Low WRAM scratch | $000E | 2 | Caller A after widening. Only the low byte is a selector. | `08:C70C`, `08:C72C` |
| WRAM | $1F53 | 1 | Acknowledgement bitset. Roles $06, $08, $02, $04 and $0C contribute bits 0, 1, 2, 3 and 5 respectively. | `07:9711`, `07:971D`, `07:9AF0`, `07:9C17`, `07:9D36`, `07:9E84`, `07:9EEC`, `07:A298` |
| WRAM | $1F65 | 1 | Next byte offset in the linked address vector. The allocation check rejects offsets at or above $40. | `08:C7DE`, `08:C7F3`, `08:C841`, `08:C844`, `08:C85C` |
| WRAM | $7FBE00 | 64 | Thirty-two two-byte low-WRAM slot addresses. The role holds the starting byte index and the active control record supplies the count. | `08:C84B`, `08:C75B`, `08:C897`, `08:C8E3`, `08:C905` |
| ROM bank $08 | $85DF | 76 | Family zero directory of 38 base-relative words. Thirty-five selectors are reached by the reviewed branches. The others are $08, $10 and $11. | `08:C71E`, `08:C734`, `08:C736` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:85DD` | `DF 85` | `08` | `08:85DF` | `08:C71E` | Bank $08 family zero points at 38 relative words. The first control header starts at $08862B immediately after the directory. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Group specification pool offset $02. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Group specification pool offset $06. |
| `08:C7EE` | `70 DA 00` | encoded | `00:DA70` | `08:C7ED` | Long allocator operand. |
| `08:C858` | `D1 C8` | `08` | `08:C8D1` | `08:C857` | Cleanup in program bank $08. |
| `07:9330` | `68 9A` | `07` | `07:9A68` | `07:932B` | Role $02 uses a group of 4 children. |
| `07:9A6D` | `73 9A` | `07` | `07:9A73` | `07:9A6A` | Allocate this group. |
| `07:9A6F` | `81 9A` | `07` | `07:9A81` | `07:9A6A` | Service role commands. |
| `07:9A7E` | `B1 C7 08` | encoded | `08:C7B1` | `07:9A7D` | Allocate group 0. |
| `07:9A94` | `D3 A2` | `07` | `07:A2D3` | `07:9A93` | Latch role command. |
| `07:9AA6` | `D8 A2` | `07` | `07:A2D8` | `07:9AA5` | Apply owner delta if this path reaches the call. |
| `07:9AAB` | `F6 C8 08` | encoded | `08:C8F6` | `07:9AAA` | Apply role delta to the group. |
| `07:9AAE` | `0D 9B` | `07` | `07:9B0D` | `07:9A9D` | Command $00 returns without a shared setter or advance. |
| `07:9ABE` | `C2 9A` | `07` | `07:9AC2` | `07:9A9D` | Command $10 returns without a shared setter or advance. |
| `07:9AC0` | `C2 9A` | `07` | `07:9AC2` | `07:9A9D` | Command $12 returns without a shared setter or advance. |
| `07:9332` | `8D 9B` | `07` | `07:9B8D` | `07:932B` | Role $04 uses a group of 4 children. |
| `07:9B92` | `98 9B` | `07` | `07:9B98` | `07:9B8F` | Allocate this group. |
| `07:9B94` | `A8 9B` | `07` | `07:9BA8` | `07:9B8F` | Service role commands. |
| `07:9BA5` | `B1 C7 08` | encoded | `08:C7B1` | `07:9BA4` | Allocate group 1. |
| `07:9BBB` | `D3 A2` | `07` | `07:A2D3` | `07:9BBA` | Latch role command. |
| `07:9BCD` | `D8 A2` | `07` | `07:A2D8` | `07:9BCC` | Apply owner delta if this path reaches the call. |
| `07:9BD2` | `F6 C8 08` | encoded | `08:C8F6` | `07:9BD1` | Apply role delta to the group. |
| `07:9BD5` | `34 9C` | `07` | `07:9C34` | `07:9BC4` | Command $00 returns without a shared setter or advance. |
| `07:9BE5` | `E9 9B` | `07` | `07:9BE9` | `07:9BC4` | Command $10 returns without a shared setter or advance. |
| `07:9BE7` | `E9 9B` | `07` | `07:9BE9` | `07:9BC4` | Command $12 returns without a shared setter or advance. |
| `07:9334` | `B5 9C` | `07` | `07:9CB5` | `07:932B` | Role $06 uses a group of 5 children. |
| `07:9CBA` | `C0 9C` | `07` | `07:9CC0` | `07:9CB7` | Allocate this group. |
| `07:9CBC` | `CE 9C` | `07` | `07:9CCE` | `07:9CB7` | Service role commands. |
| `07:9CCB` | `B1 C7 08` | encoded | `08:C7B1` | `07:9CCA` | Allocate group 2. |
| `07:9CE1` | `D3 A2` | `07` | `07:A2D3` | `07:9CE0` | Latch role command. |
| `07:9CEE` | `D8 A2` | `07` | `07:A2D8` | `07:9CED` | Apply owner delta if this path reaches the call. |
| `07:9CF3` | `F6 C8 08` | encoded | `08:C8F6` | `07:9CF2` | Apply role delta to the group. |
| `07:9CF6` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Command $00 returns without a shared setter or advance. |
| `07:9CF8` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Command $02 returns without a shared setter or advance. |
| `07:9CFC` | `0E 9D` | `07` | `07:9D0E` | `07:9CEA` | Command $06 returns without a shared setter or advance. |
| `07:9336` | `01 9E` | `07` | `07:9E01` | `07:932B` | Role $08 uses a group of 5 children. |
| `07:9E06` | `0C 9E` | `07` | `07:9E0C` | `07:9E03` | Allocate this group. |
| `07:9E08` | `1C 9E` | `07` | `07:9E1C` | `07:9E03` | Service role commands. |
| `07:9E19` | `B1 C7 08` | encoded | `08:C7B1` | `07:9E18` | Allocate group 3. |
| `07:9E2F` | `D3 A2` | `07` | `07:A2D3` | `07:9E2E` | Latch role command. |
| `07:9E3C` | `D8 A2` | `07` | `07:A2D8` | `07:9E3B` | Apply owner delta if this path reaches the call. |
| `07:9E41` | `F6 C8 08` | encoded | `08:C8F6` | `07:9E40` | Apply role delta to the group. |
| `07:9E44` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Command $00 returns without a shared setter or advance. |
| `07:9E46` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Command $02 returns without a shared setter or advance. |
| `07:9E4A` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Command $06 returns without a shared setter or advance. |
| `07:9E56` | `5C 9E` | `07` | `07:9E5C` | `07:9E38` | Command $12 returns without a shared setter or advance. |
| `07:933A` | `0E A2` | `07` | `07:A20E` | `07:932B` | Role $0C uses a group of 2 children. |
| `07:A213` | `19 A2` | `07` | `07:A219` | `07:A210` | Allocate this group. |
| `07:A215` | `29 A2` | `07` | `07:A229` | `07:A210` | Service role commands. |
| `07:A226` | `B1 C7 08` | encoded | `08:C7B1` | `07:A225` | Allocate group 4. |
| `07:A23C` | `D3 A2` | `07` | `07:A2D3` | `07:A23B` | Latch role command. |
| `07:A249` | `D8 A2` | `07` | `07:A2D8` | `07:A248` | Apply owner delta if this path reaches the call. |
| `07:A24E` | `F6 C8 08` | encoded | `08:C8F6` | `07:A24D` | Apply role delta to the group. |
| `07:A251` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $00 returns without a shared setter or advance. |
| `07:A253` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $02 returns without a shared setter or advance. |
| `07:A257` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $06 returns without a shared setter or advance. |
| `07:A259` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $08 returns without a shared setter or advance. |
| `07:A25B` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $0A returns without a shared setter or advance. |
| `07:A25F` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $0E returns without a shared setter or advance. |
| `07:A261` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $10 returns without a shared setter or advance. |
| `07:A263` | `69 A2` | `07` | `07:A269` | `07:A245` | Command $12 returns without a shared setter or advance. |
| `07:9AB0` | `F4 9A` | `07` | `07:9AF4` | `07:9A9D` | Role $02 command $02 selects $00 at $08862B, 55 advances to the first comparison match. |
| `07:9AF9` | `FD 9A` | `07` | `07:9AFD` | `07:9AF6` | Start the selected command. |
| `07:9AFB` | `DD 9A` | `07` | `07:9ADD` | `07:9AF6` | Advance and compare using the full tag. |
| `07:9B04` | `61 C8 08` | encoded | `08:C861` | `07:9B03` | Reset the current group before the control write. |
| `07:9B0A` | `05 C7 08` | encoded | `08:C705` | `07:9B09` | Direct JSL with full bank $08 operand. Role $02 command $02 selects $00 at $08862B, 55 advances to the first comparison match. |
| `07:9AB2` | `22 9B` | `07` | `07:9B22` | `07:9A9D` | Role $02 command $04 selects $02 at $08874B, 63 advances to the first comparison match. |
| `07:9B27` | `2B 9B` | `07` | `07:9B2B` | `07:9B24` | Start the selected command. |
| `07:9B29` | `DD 9A` | `07` | `07:9ADD` | `07:9B24` | Advance and compare using the full tag. |
| `07:9B32` | `61 C8 08` | encoded | `08:C861` | `07:9B31` | Reset the current group before the control write. |
| `07:9B38` | `05 C7 08` | encoded | `08:C705` | `07:9B37` | Direct JSL with full bank $08 operand. Role $02 command $04 selects $02 at $08874B, 63 advances to the first comparison match. |
| `07:9AB4` | `56 9B` | `07` | `07:9B56` | `07:9A9D` | Role $02 command $06 selects $04 at $08886F, 63 advances to the first comparison match. |
| `07:9B5B` | `5F 9B` | `07` | `07:9B5F` | `07:9B58` | Start the selected command. |
| `07:9B5D` | `DD 9A` | `07` | `07:9ADD` | `07:9B58` | Advance and compare using the full tag. |
| `07:9B66` | `05 C7 08` | encoded | `08:C705` | `07:9B65` | Direct JSL with full bank $08 operand. Role $02 command $06 selects $04 at $08886F, 63 advances to the first comparison match. |
| `07:9AB6` | `6A 9B` | `07` | `07:9B6A` | `07:9A9D` | Role $02 command $08 selects $0A at $088A23, 23 advances to the first comparison match. |
| `07:9B6F` | `73 9B` | `07` | `07:9B73` | `07:9B6C` | Start the selected command. |
| `07:9B71` | `DD 9A` | `07` | `07:9ADD` | `07:9B6C` | Advance and compare using the full tag. |
| `07:9B7A` | `61 C8 08` | encoded | `08:C861` | `07:9B79` | Reset the current group before the control write. |
| `07:9B80` | `05 C7 08` | encoded | `08:C705` | `07:9B7F` | Direct JSL with full bank $08 operand. Role $02 command $08 selects $0A at $088A23, 23 advances to the first comparison match. |
| `07:9AB8` | `3C 9B` | `07` | `07:9B3C` | `07:9A9D` | Role $02 command $0A selects $06 at $088825, 63 advances to the first comparison match. |
| `07:9B41` | `45 9B` | `07` | `07:9B45` | `07:9B3E` | Start the selected command. |
| `07:9B43` | `DD 9A` | `07` | `07:9ADD` | `07:9B3E` | Advance and compare using the full tag. |
| `07:9B4C` | `61 C8 08` | encoded | `08:C861` | `07:9B4B` | Reset the current group before the control write. |
| `07:9B52` | `05 C7 08` | encoded | `08:C705` | `07:9B51` | Direct JSL with full bank $08 operand. Role $02 command $0A selects $06 at $088825, 63 advances to the first comparison match. |
| `07:9ABA` | `C3 9A` | `07` | `07:9AC3` | `07:9A9D` | Role $02 command $0C selects $18 at $088D8C, 63 advances to the first comparison match. |
| `07:9AC8` | `CC 9A` | `07` | `07:9ACC` | `07:9AC5` | Start the selected command. |
| `07:9ACA` | `DD 9A` | `07` | `07:9ADD` | `07:9AC5` | Advance and compare using the full tag. |
| `07:9AD3` | `61 C8 08` | encoded | `08:C861` | `07:9AD2` | Reset the current group before the control write. |
| `07:9AD9` | `05 C7 08` | encoded | `08:C705` | `07:9AD8` | Direct JSL with full bank $08 operand. Role $02 command $0C selects $18 at $088D8C, 63 advances to the first comparison match. |
| `07:9ABC` | `0E 9B` | `07` | `07:9B0E` | `07:9A9D` | Role $02 command $0E selects $0C at $088AB7, 7 advances to the first comparison match. |
| `07:9B13` | `17 9B` | `07` | `07:9B17` | `07:9B10` | Start the selected command. |
| `07:9B15` | `DD 9A` | `07` | `07:9ADD` | `07:9B10` | Advance and compare using the full tag. |
| `07:9B1E` | `05 C7 08` | encoded | `08:C705` | `07:9B1D` | Direct JSL with full bank $08 operand. Role $02 command $0E selects $0C at $088AB7, 7 advances to the first comparison match. |
| `07:9BD7` | `1B 9C` | `07` | `07:9C1B` | `07:9BC4` | Role $04 command $02 selects $01 at $0886BB, 55 advances to the first comparison match. |
| `07:9C20` | `24 9C` | `07` | `07:9C24` | `07:9C1D` | Start the selected command. |
| `07:9C22` | `04 9C` | `07` | `07:9C04` | `07:9C1D` | Advance and compare using the full tag. |
| `07:9C2B` | `61 C8 08` | encoded | `08:C861` | `07:9C2A` | Reset the current group before the control write. |
| `07:9C31` | `05 C7 08` | encoded | `08:C705` | `07:9C30` | Direct JSL with full bank $08 operand. Role $04 command $02 selects $01 at $0886BB, 55 advances to the first comparison match. |
| `07:9BD9` | `49 9C` | `07` | `07:9C49` | `07:9BC4` | Role $04 command $04 selects $03 at $0887DB, 63 advances to the first comparison match. |
| `07:9C4E` | `52 9C` | `07` | `07:9C52` | `07:9C4B` | Start the selected command. |
| `07:9C50` | `04 9C` | `07` | `07:9C04` | `07:9C4B` | Advance and compare using the full tag. |
| `07:9C59` | `61 C8 08` | encoded | `08:C861` | `07:9C58` | Reset the current group before the control write. |
| `07:9C5F` | `05 C7 08` | encoded | `08:C705` | `07:9C5E` | Direct JSL with full bank $08 operand. Role $04 command $04 selects $03 at $0887DB, 63 advances to the first comparison match. |
| `07:9BDB` | `7D 9C` | `07` | `07:9C7D` | `07:9BC4` | Role $04 command $06 selects $05 at $0888B9, 63 advances to the first comparison match. |
| `07:9C82` | `86 9C` | `07` | `07:9C86` | `07:9C7F` | Start the selected command. |
| `07:9C84` | `04 9C` | `07` | `07:9C04` | `07:9C7F` | Advance and compare using the full tag. |
| `07:9C8D` | `05 C7 08` | encoded | `08:C705` | `07:9C8C` | Direct JSL with full bank $08 operand. Role $04 command $06 selects $05 at $0888B9, 63 advances to the first comparison match. |
| `07:9BDD` | `91 9C` | `07` | `07:9C91` | `07:9BC4` | Role $04 command $08 selects $09 at $088A6D, 23 advances to the first comparison match. |
| `07:9C96` | `9A 9C` | `07` | `07:9C9A` | `07:9C93` | Start the selected command. |
| `07:9C98` | `04 9C` | `07` | `07:9C04` | `07:9C93` | Advance and compare using the full tag. |
| `07:9CA1` | `61 C8 08` | encoded | `08:C861` | `07:9CA0` | Reset the current group before the control write. |
| `07:9CA7` | `05 C7 08` | encoded | `08:C705` | `07:9CA6` | Direct JSL with full bank $08 operand. Role $04 command $08 selects $09 at $088A6D, 23 advances to the first comparison match. |
| `07:9BDF` | `63 9C` | `07` | `07:9C63` | `07:9BC4` | Role $04 command $0A selects $07 at $088903, 63 advances to the first comparison match. |
| `07:9C68` | `6C 9C` | `07` | `07:9C6C` | `07:9C65` | Start the selected command. |
| `07:9C6A` | `04 9C` | `07` | `07:9C04` | `07:9C65` | Advance and compare using the full tag. |
| `07:9C73` | `61 C8 08` | encoded | `08:C861` | `07:9C72` | Reset the current group before the control write. |
| `07:9C79` | `05 C7 08` | encoded | `08:C705` | `07:9C78` | Direct JSL with full bank $08 operand. Role $04 command $0A selects $07 at $088903, 63 advances to the first comparison match. |
| `07:9BE1` | `EA 9B` | `07` | `07:9BEA` | `07:9BC4` | Role $04 command $0C selects $17 at $088D42, 63 advances to the first comparison match. |
| `07:9BEF` | `F3 9B` | `07` | `07:9BF3` | `07:9BEC` | Start the selected command. |
| `07:9BF1` | `04 9C` | `07` | `07:9C04` | `07:9BEC` | Advance and compare using the full tag. |
| `07:9BFA` | `61 C8 08` | encoded | `08:C861` | `07:9BF9` | Reset the current group before the control write. |
| `07:9C00` | `05 C7 08` | encoded | `08:C705` | `07:9BFF` | Direct JSL with full bank $08 operand. Role $04 command $0C selects $17 at $088D42, 63 advances to the first comparison match. |
| `07:9BE3` | `35 9C` | `07` | `07:9C35` | `07:9BC4` | Role $04 command $0E selects $0B at $088B01, 7 advances to the first comparison match. |
| `07:9C3A` | `3E 9C` | `07` | `07:9C3E` | `07:9C37` | Start the selected command. |
| `07:9C3C` | `04 9C` | `07` | `07:9C04` | `07:9C37` | Advance and compare using the full tag. |
| `07:9C45` | `05 C7 08` | encoded | `08:C705` | `07:9C44` | Direct JSL with full bank $08 operand. Role $04 command $0E selects $0B at $088B01, 7 advances to the first comparison match. |
| `07:9CFA` | `C4 9D` | `07` | `07:9DC4` | `07:9CEA` | Role $06 command $04 selects $0D at $088B4B, 63 advances to the first comparison match. |
| `07:9DC9` | `CD 9D` | `07` | `07:9DCD` | `07:9DC6` | Start the selected command. |
| `07:9DCB` | `23 9D` | `07` | `07:9D23` | `07:9DC6` | Advance and compare using the full tag. |
| `07:9DD4` | `61 C8 08` | encoded | `08:C861` | `07:9DD3` | Reset the current group before the control write. |
| `07:9DDA` | `05 C7 08` | encoded | `08:C705` | `07:9DD9` | Direct JSL with full bank $08 operand. Role $06 command $04 selects $0D at $088B4B, 63 advances to the first comparison match. |
| `07:9CFE` | `3A 9D` | `07` | `07:9D3A` | `07:9CEA` | Role $06 command $08 selects $24 at $08939F, 23 advances to the first comparison match. |
| `07:9D3F` | `43 9D` | `07` | `07:9D43` | `07:9D3C` | Start the selected command. |
| `07:9D41` | `23 9D` | `07` | `07:9D23` | `07:9D3C` | Advance and compare using the full tag. |
| `07:9D4A` | `61 C8 08` | encoded | `08:C861` | `07:9D49` | Reset the current group before the control write. |
| `07:9D50` | `05 C7 08` | encoded | `08:C705` | `07:9D4F` | Direct JSL with full bank $08 operand. Role $06 command $08 selects $24 at $08939F, 23 advances to the first comparison match. |
| `07:9D00` | `DE 9D` | `07` | `07:9DDE` | `07:9CEA` | Role $06 command $0A selects $0F at $088BD4, 63 advances to the first comparison match. |
| `07:9DE3` | `E7 9D` | `07` | `07:9DE7` | `07:9DE0` | Start the selected command. |
| `07:9DE5` | `23 9D` | `07` | `07:9D23` | `07:9DE0` | Advance and compare using the full tag. |
| `07:9DEE` | `61 C8 08` | encoded | `08:C861` | `07:9DED` | Reset the current group before the control write. |
| `07:9DF4` | `05 C7 08` | encoded | `08:C705` | `07:9DF3` | Direct JSL with full bank $08 operand. Role $06 command $0A selects $0F at $088BD4, 63 advances to the first comparison match. |
| `07:9D02` | `AA 9D` | `07` | `07:9DAA` | `07:9CEA` | Role $06 command $0C selects $14 at $088CBA, 63 advances to the first comparison match. |
| `07:9DAF` | `B3 9D` | `07` | `07:9DB3` | `07:9DAC` | Start the selected command. |
| `07:9DB1` | `23 9D` | `07` | `07:9D23` | `07:9DAC` | Advance and compare using the full tag. |
| `07:9DBA` | `61 C8 08` | encoded | `08:C861` | `07:9DB9` | Reset the current group before the control write. |
| `07:9DC0` | `05 C7 08` | encoded | `08:C705` | `07:9DBF` | Direct JSL with full bank $08 operand. Role $06 command $0C selects $14 at $088CBA, 63 advances to the first comparison match. |
| `07:9D04` | `0F 9D` | `07` | `07:9D0F` | `07:9CEA` | Role $06 command $0E selects $25 at $0893F9, 7 advances to the first comparison match. |
| `07:9D14` | `18 9D` | `07` | `07:9D18` | `07:9D11` | Start the selected command. |
| `07:9D16` | `23 9D` | `07` | `07:9D23` | `07:9D11` | Advance and compare using the full tag. |
| `07:9D1F` | `05 C7 08` | encoded | `08:C705` | `07:9D1E` | Direct JSL with full bank $08 operand. Role $06 command $0E selects $25 at $0893F9, 7 advances to the first comparison match. |
| `07:9D06` | `90 9D` | `07` | `07:9D90` | `07:9CEA` | Role $06 command $10 selects $19 at $088DD6, 111 advances to the first comparison match. |
| `07:9D95` | `99 9D` | `07` | `07:9D99` | `07:9D92` | Start the selected command. |
| `07:9D97` | `23 9D` | `07` | `07:9D23` | `07:9D92` | Advance and compare using the full tag. |
| `07:9DA0` | `61 C8 08` | encoded | `08:C861` | `07:9D9F` | Reset the current group before the control write. |
| `07:9DA6` | `05 C7 08` | encoded | `08:C705` | `07:9DA5` | Direct JSL with full bank $08 operand. Role $06 command $10 selects $19 at $088DD6, 111 advances to the first comparison match. |
| `07:9D08` | `76 9D` | `07` | `07:9D76` | `07:9CEA` | Role $06 command $12 selects $1B at $088F61, 95 advances to the first comparison match. |
| `07:9D7B` | `7F 9D` | `07` | `07:9D7F` | `07:9D78` | Start the selected command. |
| `07:9D7D` | `23 9D` | `07` | `07:9D23` | `07:9D78` | Advance and compare using the full tag. |
| `07:9D86` | `61 C8 08` | encoded | `08:C861` | `07:9D85` | Reset the current group before the control write. |
| `07:9D8C` | `05 C7 08` | encoded | `08:C705` | `07:9D8B` | Direct JSL with full bank $08 operand. Role $06 command $12 selects $1B at $088F61, 95 advances to the first comparison match. |
| `07:9D0A` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Role $06 command $14 selects $1C at $089092, 33-advance loop with no full-byte match. |
| `07:9D59` | `5D 9D` | `07` | `07:9D5D` | `07:9D56` | Start the selected command. |
| `07:9D5B` | `23 9D` | `07` | `07:9D23` | `07:9D56` | Advance and compare using the full tag. |
| `07:9D64` | `61 C8 08` | encoded | `08:C861` | `07:9D63` | Reset the current group before the control write. |
| `07:9D72` | `05 C7 08` | encoded | `08:C705` | `07:9D71` | Direct JSL with full bank $08 operand. Role $06 command $14 selects $1C at $089092, 33-advance loop with no full-byte match. |
| `07:9D0C` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Role $06 command $16 selects $1E at $089171, 32-advance loop with no full-byte match. |
| `07:9E48` | `0A 9F` | `07` | `07:9F0A` | `07:9E38` | Role $08 command $04 selects $0E at $088BA5, 63 advances to the first comparison match. |
| `07:9F0F` | `13 9F` | `07` | `07:9F13` | `07:9F0C` | Start the selected command. |
| `07:9F11` | `71 9E` | `07` | `07:9E71` | `07:9F0C` | Advance and compare using the full tag. |
| `07:9F1A` | `61 C8 08` | encoded | `08:C861` | `07:9F19` | Reset the current group before the control write. |
| `07:9F20` | `05 C7 08` | encoded | `08:C705` | `07:9F1F` | Direct JSL with full bank $08 operand. Role $08 command $04 selects $0E at $088BA5, 63 advances to the first comparison match. |
| `07:9E4C` | `88 9E` | `07` | `07:9E88` | `07:9E38` | Role $08 command $08 selects $22 at $089316, 23 advances to the first comparison match. |
| `07:9E8D` | `91 9E` | `07` | `07:9E91` | `07:9E8A` | Start the selected command. |
| `07:9E8F` | `71 9E` | `07` | `07:9E71` | `07:9E8A` | Advance and compare using the full tag. |
| `07:9E98` | `61 C8 08` | encoded | `08:C861` | `07:9E97` | Reset the current group before the control write. |
| `07:9E9E` | `05 C7 08` | encoded | `08:C705` | `07:9E9D` | Direct JSL with full bank $08 operand. Role $08 command $08 selects $22 at $089316, 23 advances to the first comparison match. |
| `07:9E4E` | `24 9F` | `07` | `07:9F24` | `07:9E38` | Role $08 command $0A selects $12 at $088C61, 63 advances to the first comparison match. |
| `07:9F29` | `2D 9F` | `07` | `07:9F2D` | `07:9F26` | Start the selected command. |
| `07:9F2B` | `D7 9E` | `07` | `07:9ED7` | `07:9F26` | Advance and compare using the low nibble. |
| `07:9F34` | `61 C8 08` | encoded | `08:C861` | `07:9F33` | Reset the current group before the control write. |
| `07:9F3A` | `05 C7 08` | encoded | `08:C705` | `07:9F39` | Direct JSL with full bank $08 operand. Role $08 command $0A selects $12 at $088C61, 63 advances to the first comparison match. |
| `07:9E50` | `F0 9E` | `07` | `07:9EF0` | `07:9E38` | Role $08 command $0C selects $15 at $088CE9, 63 advances to the first comparison match. |
| `07:9EF5` | `F9 9E` | `07` | `07:9EF9` | `07:9EF2` | Start the selected command. |
| `07:9EF7` | `D7 9E` | `07` | `07:9ED7` | `07:9EF2` | Advance and compare using the low nibble. |
| `07:9F00` | `61 C8 08` | encoded | `08:C861` | `07:9EFF` | Reset the current group before the control write. |
| `07:9F06` | `05 C7 08` | encoded | `08:C705` | `07:9F05` | Direct JSL with full bank $08 operand. Role $08 command $0C selects $15 at $088CE9, 63 advances to the first comparison match. |
| `07:9E52` | `5D 9E` | `07` | `07:9E5D` | `07:9E38` | Role $08 command $0E selects $23 at $089370, 7 advances to the first comparison match. |
| `07:9E62` | `66 9E` | `07` | `07:9E66` | `07:9E5F` | Start the selected command. |
| `07:9E64` | `71 9E` | `07` | `07:9E71` | `07:9E5F` | Advance and compare using the full tag. |
| `07:9E6D` | `05 C7 08` | encoded | `08:C705` | `07:9E6C` | Direct JSL with full bank $08 operand. Role $08 command $0E selects $23 at $089370, 7 advances to the first comparison match. |
| `07:9E54` | `C4 9E` | `07` | `07:9EC4` | `07:9E38` | Role $08 command $10 selects $1A at $088F07, 111 advances to the first comparison match. |
| `07:9ECD` | `61 C8 08` | encoded | `08:C861` | `07:9ECC` | Reset the current group before the control write. |
| `07:9ED3` | `05 C7 08` | encoded | `08:C705` | `07:9ED2` | Direct JSL with full bank $08 operand. Role $08 command $10 selects $1A at $088F07, 111 advances to the first comparison match. |
| `07:9E58` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Role $08 command $14 selects $1D at $089117, 31 advances to the first comparison match. |
| `07:9EA7` | `AB 9E` | `07` | `07:9EAB` | `07:9EA4` | Start the selected command. |
| `07:9EA9` | `71 9E` | `07` | `07:9E71` | `07:9EA4` | Advance and compare using the full tag. |
| `07:9EB2` | `61 C8 08` | encoded | `08:C861` | `07:9EB1` | Reset the current group before the control write. |
| `07:9EC0` | `05 C7 08` | encoded | `08:C705` | `07:9EBF` | Direct JSL with full bank $08 operand. Role $08 command $14 selects $1D at $089117, 31 advances to the first comparison match. |
| `07:9E5A` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Role $08 command $16 selects $1F at $0891CB, 32 advances to the first comparison match. |
| `07:A255` | `B0 A2` | `07` | `07:A2B0` | `07:A245` | Role $0C command $04 selects $13 at $088C90, 63 advances to the first comparison match. |
| `07:A2B5` | `B9 A2` | `07` | `07:A2B9` | `07:A2B2` | Start the selected command. |
| `07:A2B7` | `85 A2` | `07` | `07:A285` | `07:A2B2` | Advance and compare using the full tag. |
| `07:A2C0` | `61 C8 08` | encoded | `08:C861` | `07:A2BF` | Reset the current group before the control write. |
| `07:A2C6` | `05 C7 08` | encoded | `08:C705` | `07:A2C5` | Direct JSL with full bank $08 operand. Role $0C command $04 selects $13 at $088C90, 63 advances to the first comparison match. |
| `07:A25D` | `9C A2` | `07` | `07:A29C` | `07:A245` | Role $0C command $0C selects $16 at $088D18, 63 advances to the first comparison match. |
| `07:A2A1` | `A5 A2` | `07` | `07:A2A5` | `07:A29E` | Start the selected command. |
| `07:A2A3` | `85 A2` | `07` | `07:A285` | `07:A29E` | Advance and compare using the full tag. |
| `07:A2AC` | `05 C7 08` | encoded | `08:C705` | `07:A2AB` | Direct JSL with full bank $08 operand. Role $0C command $0C selects $16 at $088D18, 63 advances to the first comparison match. |
| `07:A265` | `6A A2` | `07` | `07:A26A` | `07:A245` | Role $0C command $14 selects $20 at $089250, 32 advances to the first comparison match. |
| `07:A273` | `61 C8 08` | encoded | `08:C861` | `07:A272` | Reset the current group before the control write. |
| `07:A281` | `05 C7 08` | encoded | `08:C705` | `07:A280` | Direct JSL with full bank $08 operand. Role $0C command $14 selects $20 at $089250, 32 advances to the first comparison match. |
| `07:A267` | `6A A2` | `07` | `07:A26A` | `07:A245` | Role $0C command $16 selects $21 at $0892B3, 32 advances to the first comparison match. |
| `07:9ADE` | `DB C6 08` | encoded | `08:C6DB` | `07:9ADD` | Advance the linked group on a wait visit. |
| `07:9C05` | `DB C6 08` | encoded | `08:C6DB` | `07:9C04` | Advance the linked group on a wait visit. |
| `07:9D24` | `DB C6 08` | encoded | `08:C6DB` | `07:9D23` | Advance the linked group on a wait visit. |
| `07:9E72` | `DB C6 08` | encoded | `08:C6DB` | `07:9E71` | Advance the linked group on a wait visit. |
| `07:9ED8` | `DB C6 08` | encoded | `08:C6DB` | `07:9ED7` | Advance the linked group on a wait visit. |
| `07:A286` | `DB C6 08` | encoded | `08:C6DB` | `07:A285` | Advance the linked group on a wait visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C705

Install a selector and distribute its first record. Widths below follow the setter route.

```asm
; Source    M   X   Instruction       Interpretation
08:C705   8   8   PHP               ; Reviewed callers enter with A8 and 8-bit indexes. Save P before switching both widths to word. The separate bank save protects DBR.
08:C706   8   8   PHB
08:C707   8   8   REP #$30
08:C709  16  16   STZ $000E         ; This scratch clear is immediately overwritten by a word store. Only the low selector byte is consumed at $08C72F.
08:C70C  16  16   STA $000E
08:C70F  16  16   LDA $10
08:C711  16  16   AND #$00FF
08:C714  16  16   STA $000C         ; Zero-extended role +$10 is a byte offset into the linked-slot vector, already scaled.
08:C717  16  16   LDA $16
08:C719  16  16   AND #$00FF
08:C71C  16  16   ASL A             ; Double the masked family number for a two-byte directory entry.
08:C71D  16  16   TAX
08:C71E  16  16   LDA $0885DD,X     ; Explicit long read from $0885DD,X. Family zero resolves to $85DF.
08:C722  16  16   STA $14
08:C724  16  16   SEP #$20
08:C726   8  16   LDA #$08
08:C728   8  16   PHA
08:C729   8  16   PLB               ; Set DBR to $08. The following two-byte DP indirect addresses use this bank.
08:C72A   8  16   REP #$20
08:C72C  16  16   LDA $000E
08:C72F  16  16   AND #$00FF
08:C732  16  16   ASL A             ; With A16 and a masked selector, ASL necessarily leaves C clear. TAY and LDA preserve it.
08:C733  16  16   TAY
08:C734  16  16   LDA ($14),Y       ; Read the relative word at base plus twice the selector.
08:C736  16  16   ADC $14           ; Add the base with the known clear carry. Use the low word within bank $08.
08:C738  16  16   STA $14
08:C73A  16  16   SEP #$20          ; The advance helper also enters here, either in A8 or A16, always with X16. SEP makes both routes A8.
08:C73C   8  16   LDA ($14)
08:C73E   8  16   STA $13           ; Install dwell in role +$13.
08:C740   8  16   LDY #$0001
08:C743   8  16   LDA ($14),Y
08:C745   8  16   INY
08:C746   8  16   STA $0000         ; Header byte one is child count. The following clear zero-extends this scratch word.
08:C749   8  16   STZ $0001
08:C74C   8  16   LDA ($14),Y
08:C74E   8  16   STA $19           ; Header byte two is the shared tag tested by callers.
08:C750   8  16   REP #$20
08:C752  16  16   INC $14           ; Advance the cursor by three bytes to the first child entry.
08:C754  16  16   INC $14
08:C756  16  16   INC $14
08:C758  16  16   LDX $000C         ; Enter the loop without a zero-count test. Each pass consumes one slot pointer.
08:C75B  16  16   LDA $7FBE00,X     ; Read a word from long WRAM address $7FBE00 plus the running byte offset. X then becomes a low-WRAM child address.
08:C75F  16  16   TAX
08:C760  16  16   SEP #$20
08:C762   8  16   LDA $19
08:C764   8  16   STA $0019,X       ; Copy the common tag to this child before the individual fields.
08:C767   8  16   LDA ($14)
08:C769   8  16   STA $0010,X       ; Payload byte zero goes to child +$10.
08:C76C   8  16   LDY #$0001
08:C76F   8  16   LDA ($14),Y
08:C771   8  16   CMP #$FF
08:C773   8  16   BEQ $08:C778      ; Payload byte one equal to $FF preserves child +$17. Other values replace it.
08:C775   8  16   STA $0017,X
08:C778   8  16   INY
08:C779   8  16   LDA ($14),Y
08:C77B   8  16   CLC
08:C77C   8  16   ADC $12           ; Add the role bias to payload byte two with a fresh clear carry. Only the low byte survives.
08:C77E   8  16   STA $0012,X
08:C781   8  16   INY
08:C782   8  16   LDA ($14),Y
08:C784   8  16   STA $0011,X       ; Payload byte three overwrites child +$11 even after an optional group reset.
08:C787   8  16   REP #$20
08:C789  16  16   INC $14           ; Advance four bytes before the pair of little-endian words.
08:C78B  16  16   INC $14
08:C78D  16  16   INC $14
08:C78F  16  16   INC $14
08:C791  16  16   LDA ($14)
08:C793  16  16   INC $14
08:C795  16  16   INC $14
08:C797  16  16   STA $001A,X       ; Install payload bytes four and five at child +$1A.
08:C79A  16  16   LDA ($14)
08:C79C  16  16   INC $14
08:C79E  16  16   INC $14
08:C7A0  16  16   STA $001C,X       ; Install bytes six and seven at +$1C. The cursor already points past this entry.
08:C7A3  16  16   INC $000C         ; Increase the vector byte index by two while the control cursor advances by eight per child.
08:C7A6  16  16   INC $000C
08:C7A9  16  16   DEC $0000         ; Word decrement. Final count is zero for the reviewed positive counts.
08:C7AC  16  16   BNE $08:C758      ; Continue writing slots until the count reaches zero. A zero header count would wrap on the first decrement.
08:C7AE  16  16   PLB               ; Restore the original DBR after all entries.
08:C7AF  16  16   PLP               ; PLP restores M, X width and the incoming flags including C and Z. Internal arithmetic supplies no success flag.
```

### 08:C7B0

Long return after distribution.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B0   8   8   RTL               ; Reviewed callers regain A8 X8. Registers are scratch. A contains the low byte of the last second word, X the low child address byte and Y three.
```

### 08:C6DB

Advance a previously installed record.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DB   8   8   PHP               ; Save P and DBR. Set A8 X16.
08:C6DC   8   8   PHB
08:C6DD   8   8   SEP #$20
08:C6DF   8   8   REP #$10
08:C6E1   8  16   DEC $13           ; Decrement exactly once before testing. A starting zero wraps to 255.
08:C6E3   8  16   BNE $08:C6D8      ; While positive or otherwise nonzero return through the shared restore without touching any child.
```

### 08:C6E5

Expired dwell and cursor control.

```asm
; Source    M   X   Instruction       Interpretation
08:C6E5   8  16   LDA #$08
08:C6E7   8  16   PHA
08:C6E8   8  16   PLB               ; Use bank $08, as on the setter path.
08:C6E9   8  16   LDA $10
08:C6EB   8  16   STA $000C         ; Restart at the role vector offset. No selector lookup is repeated.
08:C6EE   8  16   STZ $000D
08:C6F1   8  16   LDA ($14)
08:C6F3   8  16   BNE $08:C73A      ; Nonzero next dwell continues immediately at the three-byte header reader.
08:C6F5   8  16   REP #$21          ; Zero signals a control extension. Widen A and clear carry.
08:C6F7  16  16   INC $14           ; Skip two bytes. The displacement word is relative to its own address.
08:C6F9  16  16   INC $14
08:C6FB  16  16   LDA ($14)
08:C6FD  16  16   BEQ $08:C6D8      ; Zero displacement returns without distributing another record. The timer remains zero and the cursor rests on this word.
08:C6FF  16  16   ADC $14           ; Add modulo 65536. INC and LDA left C clear after REP #$21.
08:C701  16  16   STA $14
08:C703  16  16   BRA $08:C73A      ; Install the destination in the same advance, before the role checks equality.
```

### 08:C6D8

Advance early return, showing the continuing-dwell width.

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8  16   PLB               ; Restore DBR. The zero displacement branch reaches this same code with A16 instead.
08:C6D9   8  16   PLP               ; Restore the caller flags and widths.
```

### 08:C6DA

Early return to the role.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The role reads memory after this RTL. Z is restored from the call site.
```

### 08:C7B1

Build the child-address vector once per role.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B1   8   8   PHP
08:C7B2   8   8   PEA $0606         ; The two stacked bank bytes are both $06. This routine returns with DBR $06.
08:C7B5   8   8   PLB
08:C7B6   8   8   REP #$30
08:C7B8  16  16   AND #$00FF
08:C7BB  16  16   ASL A
08:C7BC  16  16   STA $000E
08:C7BF  16  16   LDA $16
08:C7C1  16  16   AND #$00FF
08:C7C4  16  16   ASL A
08:C7C5  16  16   TAY
08:C7C6  16  16   LDA $A15D,Y       ; Read the group-family displacement at $06A15D plus twice role +$16.
08:C7C9  16  16   CLC
08:C7CA  16  16   ADC $000E
08:C7CD  16  16   TAY
08:C7CE  16  16   LDA $A15D,Y       ; Add twice the requested group, then obtain a second displacement relative to $06A15D.
08:C7D1  16  16   TAY
08:C7D2  16  16   LDA $A15D,Y       ; First byte counts nine-byte allocation entries.
08:C7D5  16  16   INY
08:C7D6  16  16   AND #$00FF
08:C7D9  16  16   STA $0000
08:C7DC  16  16   SEP #$20
08:C7DE   8  16   LDA $1F65
08:C7E1   8  16   STA $10           ; Role +$10 remembers the current free vector index before allocating.
08:C7E3   8  16   REP #$20
08:C7E5  16  16   LDA $A15D,Y       ; Leading byte is the allocator table offset. The reviewed groups use two or six.
08:C7E8  16  16   INY
08:C7E9  16  16   AND #$00FF
08:C7EC  16  16   TAX
08:C7ED  16  16   JSL $00DA70       ; Allocator enters with A16 X16, returns A8 X16 and preserves the descriptor cursor in Y.
```

### 08:C7F1

Record the allocated low-WRAM addresses.

```asm
; Source    M   X   Instruction       Interpretation
08:C7F1   8  16   BNE $08:C857      ; Nonzero allocator result rolls back the current group.
08:C7F3   8  16   LDA $1F65
08:C7F6   8  16   CMP #$40
08:C7F8   8  16   BCS $08:C857      ; A vector offset of $40 or more fails before claiming the candidate.
08:C7FA   8  16   INC $0000,X       ; Occupy this slot before assigning ID and parameter.
08:C7FD   8  16   LDA $18
08:C7FF   8  16   STA $0018,X
08:C802   8  16   LDA $A15D,Y
08:C805   8  16   INY
08:C806   8  16   STA $000A,X
08:C809   8  16   LDA $A15D,Y
08:C80C   8  16   INY
08:C80D   8  16   STA $000B,X
08:C810   8  16   LDA $A15D,Y
08:C813   8  16   INY
08:C814   8  16   ORA $11
08:C816   8  16   STA $0011,X       ; At setup, combine the child attribute with the role byte.
08:C819   8  16   LDA $A15D,Y
08:C81C   8  16   INY
08:C81D   8  16   STA $0012,X
08:C820   8  16   REP #$20
08:C822  16  16   LDA $A15D,Y
08:C825  16  16   INY
08:C826  16  16   INY
08:C827  16  16   CLC
08:C828  16  16   ADC $05
08:C82A  16  16   STA $0005,X       ; Signed X offset is added to the role integer coordinate.
08:C82D  16  16   LDA $A15D,Y
08:C830  16  16   INY
08:C831  16  16   INY
08:C832  16  16   CLC
08:C833  16  16   ADC $08
08:C835  16  16   STA $0008,X       ; Apply the Y offset independently.
08:C838  16  16   LDA $1F65
08:C83B  16  16   AND #$00FF
08:C83E  16  16   STA $0002
08:C841  16  16   INC $1F65         ; Increment the allocation cursor twice as a word. The tested starting range prevents a carry into the next byte.
08:C844  16  16   INC $1F65
08:C847  16  16   TXA
08:C848  16  16   LDX $0002
08:C84B  16  16   STA $7FBE00,X     ; Each $7FBE00 vector element is an absolute two-byte child address.
08:C84F  16  16   DEC $0000
08:C852  16  16   BNE $08:C7E5      ; More allocation entries restart at the first byte of the next specification.
08:C854  16  16   PLB               ; Pop the other $06 bank byte. Failure also reaches this instruction with both widths eight.
08:C855  16  16   PLP               ; Restore incoming P on either path.
```

### 08:C856

Allocation return.

```asm
; Source    M   X   Instruction       Interpretation
08:C856   8   8   RTL               ; No distinct carry status is returned to the role.
```

### 08:C857

Allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
08:C857   8  16   JSR $C8D1         ; Rewind helper returns with A8 X8.
```

### 08:C85A

Undo this group reservation.

```asm
; Source    M   X   Instruction       Interpretation
08:C85A   8   8   LDA $10
08:C85C   8   8   STA $1F65         ; Reset the global allocation cursor to the starting role offset. The caller already changed its main state.
08:C85F   8   8   BRA $08:C854
```

### 08:C8D1

Release the partially built group.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D1   8  16   REP #$30
08:C8D3  16  16   LDA $10
08:C8D5  16  16   AND #$00FF
08:C8D8  16  16   STA $0002
08:C8DB  16  16   LDX $0002
08:C8DE  16  16   CPX $1F65         ; Compare the next vector offset to the allocation end.
08:C8E1  16  16   BEQ $08:C8F3      ; No more entries if equal, including first-allocation failure.
08:C8E3  16  16   LDA $7FBE00,X
08:C8E7  16  16   TAX
08:C8E8  16  16   STZ $0000,X       ; Clear child status and mode in one word operation. The vector cell itself is not erased.
08:C8EB  16  16   INC $0002
08:C8EE  16  16   INC $0002
08:C8F1  16  16   BRA $08:C8DB      ; Loop by word positions.
```

### 08:C8F3

Group rewind return.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F3  16  16   SEP #$30          ; Return to the bank-local failure handler with both widths eight.
08:C8F5   8   8   RTS
```

### 00:DA70

Choose the allocation pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; The allocator code is already a byte offset into this program-bank word table.
```

### 00:DA97

Pool $02 first-free search.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97  16  16   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Status and mode must both be zero.
00:DA9F  16  16   BEQ $00:DAFF      ; Success goes to the common Z-set return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion leaves A8 equal to one, Z clear and X16.
00:DAB0   8  16   RTL
```

### 00:DAE5

Pool $06 first-free search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5  16  16   REP #$30
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Status and mode must both be zero.
00:DAED  16  16   BEQ $00:DAFF      ; Success goes to the common Z-set return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Exhaustion leaves A8 equal to one, Z clear and X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z while narrowing A and preserving a word-sized X and Y.
00:DB01   8  16   RTL
```

### 08:C861

Optional reset of an existing group before selecting a command.

```asm
; Source    M   X   Instruction       Interpretation
08:C861   8   8   PHP
08:C862   8   8   PEA $0606         ; Set data bank $06 and arrange the same bank for return.
08:C865   8   8   PLB
08:C866   8   8   REP #$30
08:C868  16  16   AND #$00FF
08:C86B  16  16   ASL A
08:C86C  16  16   STA $000E
08:C86F  16  16   LDA $16
08:C871  16  16   AND #$00FF
08:C874  16  16   ASL A
08:C875  16  16   TAY
08:C876  16  16   LDA $A15D,Y
08:C879  16  16   CLC
08:C87A  16  16   ADC $000E
08:C87D  16  16   TAY
08:C87E  16  16   LDA $A15D,Y       ; Resolve the same group specification table as during allocation.
08:C881  16  16   TAY
08:C882  16  16   LDA $A15D,Y
08:C885  16  16   INY
08:C886  16  16   AND #$00FF
08:C889  16  16   STA $0000
08:C88C  16  16   LDA $10
08:C88E  16  16   AND #$00FF
08:C891  16  16   STA $0002
08:C894  16  16   LDX $0002
08:C897  16  16   LDA $7FBE00,X     ; Consume existing pointers in $7FBE00, without allocating new slots.
08:C89B  16  16   TAX
08:C89C  16  16   INY
08:C89D  16  16   INY
08:C89E  16  16   INY
08:C89F  16  16   SEP #$20
08:C8A1   8  16   LDA $A15D,Y
08:C8A4   8  16   INY
08:C8A5   8  16   ORA $11
08:C8A7   8  16   STA $0011,X       ; The attribute combination here is overwritten by the following $08C784 store on a full group install.
08:C8AA   8  16   REP #$20
08:C8AC  16  16   INY
08:C8AD  16  16   LDA $A15D,Y
08:C8B0  16  16   INY
08:C8B1  16  16   INY
08:C8B2  16  16   CLC
08:C8B3  16  16   ADC $05
08:C8B5  16  16   STA $0005,X       ; Reset integer X from role plus offset.
08:C8B8  16  16   LDA $A15D,Y
08:C8BB  16  16   INY
08:C8BC  16  16   INY
08:C8BD  16  16   CLC
08:C8BE  16  16   ADC $08
08:C8C0  16  16   STA $0008,X       ; Reset integer Y from role plus offset.
08:C8C3  16  16   INC $0002
08:C8C6  16  16   INC $0002
08:C8C9  16  16   DEC $0000
08:C8CC  16  16   BNE $08:C894      ; Repeat for all children. The next specification is nine bytes later.
08:C8CE  16  16   PLB
08:C8CF  16  16   PLP               ; Restore incoming status after returning DBR to $06.
```

### 08:C8D0

Reset return.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D0   8   8   RTL               ; The next selector immediate is byte-sized.
```

### 08:C8F6

Translate child coordinates after command dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F6   8   8   PHP
08:C8F7   8   8   REP #$30
08:C8F9  16  16   AND #$00FF
08:C8FC  16  16   STA $0000         ; Low A gives the fixed group size.
08:C8FF  16  16   LDA $10
08:C901  16  16   AND #$00FF
08:C904  16  16   TAX
08:C905  16  16   LDA $7FBE00,X     ; Fetch each low-WRAM address from the role vector.
08:C909  16  16   TAY
08:C90A  16  16   LDA $05
08:C90C  16  16   SEC
08:C90D  16  16   SBC $22
08:C90F  16  16   CLC
08:C910  16  16   ADC $0005,Y
08:C913  16  16   STA $0005,Y       ; Apply role X minus its preceding snapshot.
08:C916  16  16   LDA $08
08:C918  16  16   SEC
08:C919  16  16   SBC $24
08:C91B  16  16   CLC
08:C91C  16  16   ADC $0008,Y
08:C91F  16  16   STA $0008,Y       ; Apply the matching Y difference.
08:C922  16  16   INX
08:C923  16  16   INX
08:C924  16  16   DEC $0000
08:C927  16  16   BNE $08:C905
08:C929  16  16   PLP               ; Restore caller flags and widths.
```

### 08:C92A

Translation return.

```asm
; Source    M   X   Instruction       Interpretation
08:C92A   8   8   RTL               ; The role tail jump returns directly to its long caller.
```

### 07:9329

Actor $0E role entry.

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B
07:932B   8   8   JMP ($932E,X)     ; The role byte is an even offset into local words. Only the five branches that issue $08C705 are followed.
```

### 07:A2D3

Accept a new role command.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02           ; Replace the even command offset.
07:A2D5   8   8   STZ $03           ; Reset its local start or wait phase, interrupting the prior command if necessary.
07:A2D7   8   8   RTS
```

### 07:A2D8

Apply owner motion to the role first.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D8   8   8   PHP
07:A2D9   8   8   REP #$30
07:A2DB  16  16   LDX $0C           ; Word address of the owner.
07:A2DD  16  16   LDA $0005,X
07:A2E0  16  16   SEC
07:A2E1  16  16   SBC $0022,X
07:A2E4  16  16   CLC
07:A2E5  16  16   ADC $05
07:A2E7  16  16   STA $05           ; Move role by owner delta X.
07:A2E9  16  16   LDA $0008,X
07:A2EC  16  16   SEC
07:A2ED  16  16   SBC $0024,X
07:A2F0  16  16   CLC
07:A2F1  16  16   ADC $08
07:A2F3  16  16   STA $08           ; Apply owner delta Y.
07:A2F5  16  16   PLP               ; Restore saved P.
```

### 07:A2F6

Owner translation return.

```asm
; Source    M   X   Instruction       Interpretation
07:A2F6   8   8   RTS               ; The immediate group count following this JSR uses A8.
```

### 07:9A68

Role $02 mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9A68   8   8   LDX $01
07:9A6A   8   8   JMP ($9A6D,X)     ; A8 X8. The current role mode is already a byte offset.
```

### 07:9A73

Role $02 initial group.

```asm
; Source    M   X   Instruction       Interpretation
07:9A73   8   8   LDA #$02
07:9A75   8   8   STA $01           ; Set mode two before requesting slots.
07:9A77   8   8   STZ $12
07:9A79   8   8   STZ $16           ; Clear family to zero for group lookup and command lookup.
07:9A7B   8   8   LDA #$00
07:9A7D   8   8   JML $08C7B1       ; Tail call the vector builder. Subsequent operation assumes 4 valid entries.
```

### 07:9A81

Role $02 admission.

```asm
; Source    M   X   Instruction       Interpretation
07:9A81   8   8   LDA $1F5A
07:9A84   8   8   BEQ $07:9A8C      ; A clear defeat byte permits command handling.
07:9A86   8   8   LDA #$04
07:9A88   8   8   STA $01
07:9A8A   8   8   BRA $07:9AA0      ; Bypass command processing on transition to defeat.
```

### 07:9A8C

Role $02 command selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9A8C   8   8   LDA $1F56         ; Role mailbox. Bit seven indicates a new request.
07:9A8F   8   8   BPL $07:9A9B      ; Otherwise continue the previously selected command.
07:9A91   8   8   AND #$7F
07:9A93   8   8   JSR $A2D3         ; Latch the low seven bits and reset phase.
07:9A96   8   8   LDA #$80
07:9A98   8   8   TRB $1F56         ; Consume the high request bit only.
07:9A9B   8   8   LDX $02
07:9A9D   8   8   JSR ($9AAE,X)     ; Index program-bank words by +$02. The command routine returns by RTS.
07:9AA0   8   8   LDA $1F5B
07:9AA3   8   8   BMI $07:9AA8
07:9AA5   8   8   JSR $A2D8
07:9AA8   8   8   LDA #$04
07:9AAA   8   8   JML $08C8F6       ; Tail call child translation with fixed count 4.
```

### 07:9AC2

Inactive command return.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC2   8   8   RTS               ; This entry immediately returns. It can share the final RTS of a setup path.
```

### 07:9B8D

Role $04 mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9B8D   8   8   LDX $01
07:9B8F   8   8   JMP ($9B92,X)     ; A8 X8. The current role mode is already a byte offset.
```

### 07:9B98

Role $04 initial group.

```asm
; Source    M   X   Instruction       Interpretation
07:9B98   8   8   LDA #$02
07:9B9A   8   8   STA $01           ; Set mode two before requesting slots.
07:9B9C   8   8   LDA #$04
07:9B9E   8   8   STA $12
07:9BA0   8   8   STZ $16           ; Clear family to zero for group lookup and command lookup.
07:9BA2   8   8   LDA #$01
07:9BA4   8   8   JML $08C7B1       ; Tail call the vector builder. Subsequent operation assumes 4 valid entries.
```

### 07:9BA8

Role $04 admission.

```asm
; Source    M   X   Instruction       Interpretation
07:9BA8   8   8   LDA $1F5A
07:9BAB   8   8   BEQ $07:9BB3      ; A clear defeat byte permits command handling.
07:9BAD   8   8   LDA #$04
07:9BAF   8   8   STA $01
07:9BB1   8   8   BRA $07:9BC7      ; Bypass command processing on transition to defeat.
```

### 07:9BB3

Role $04 command selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9BB3   8   8   LDA $1F57         ; Role mailbox. Bit seven indicates a new request.
07:9BB6   8   8   BPL $07:9BC2      ; Otherwise continue the previously selected command.
07:9BB8   8   8   AND #$7F
07:9BBA   8   8   JSR $A2D3         ; Latch the low seven bits and reset phase.
07:9BBD   8   8   LDA #$80
07:9BBF   8   8   TRB $1F57         ; Consume the high request bit only.
07:9BC2   8   8   LDX $02
07:9BC4   8   8   JSR ($9BD5,X)     ; Index program-bank words by +$02. The command routine returns by RTS.
07:9BC7   8   8   LDA $1F5B
07:9BCA   8   8   BMI $07:9BCF
07:9BCC   8   8   JSR $A2D8
07:9BCF   8   8   LDA #$04
07:9BD1   8   8   JML $08C8F6       ; Tail call child translation with fixed count 4.
```

### 07:9BE9

Inactive command return.

```asm
; Source    M   X   Instruction       Interpretation
07:9BE9   8   8   RTS               ; This entry immediately returns. It can share the final RTS of a setup path.
```

### 07:9CB5

Role $06 mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9CB5   8   8   LDX $01
07:9CB7   8   8   JMP ($9CBA,X)     ; A8 X8. The current role mode is already a byte offset.
```

### 07:9CC0

Role $06 initial group.

```asm
; Source    M   X   Instruction       Interpretation
07:9CC0   8   8   LDA #$02
07:9CC2   8   8   STA $01           ; Set mode two before requesting slots.
07:9CC4   8   8   STZ $12
07:9CC6   8   8   STZ $16           ; Clear family to zero for group lookup and command lookup.
07:9CC8   8   8   LDA #$02
07:9CCA   8   8   JML $08C7B1       ; Tail call the vector builder. Subsequent operation assumes 5 valid entries.
```

### 07:9CCE

Role $06 admission.

```asm
; Source    M   X   Instruction       Interpretation
07:9CCE   8   8   LDA $1F5A
07:9CD1   8   8   BEQ $07:9CD9      ; A clear defeat byte permits command handling.
07:9CD3   8   8   LDA #$04
07:9CD5   8   8   STA $01
07:9CD7   8   8   BRA $07:9CED      ; Bypass command processing on transition to defeat.
```

### 07:9CD9

Role $06 command selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9CD9   8   8   LDA $1F54         ; Role mailbox. Bit seven indicates a new request.
07:9CDC   8   8   BPL $07:9CE8      ; Otherwise continue the previously selected command.
07:9CDE   8   8   AND #$7F
07:9CE0   8   8   JSR $A2D3         ; Latch the low seven bits and reset phase.
07:9CE3   8   8   LDA #$80
07:9CE5   8   8   TRB $1F54         ; Consume the high request bit only.
07:9CE8   8   8   LDX $02
07:9CEA   8   8   JSR ($9CF6,X)     ; Index program-bank words by +$02. The command routine returns by RTS.
07:9CED   8   8   JSR $A2D8
07:9CF0   8   8   LDA #$05
07:9CF2   8   8   JML $08C8F6       ; Tail call child translation with fixed count 5.
```

### 07:9D0E

Inactive command return.

```asm
; Source    M   X   Instruction       Interpretation
07:9D0E   8   8   RTS               ; This entry immediately returns. It can share the final RTS of a setup path.
```

### 07:9E01

Role $08 mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9E01   8   8   LDX $01
07:9E03   8   8   JMP ($9E06,X)     ; A8 X8. The current role mode is already a byte offset.
```

### 07:9E0C

Role $08 initial group.

```asm
; Source    M   X   Instruction       Interpretation
07:9E0C   8   8   LDA #$02
07:9E0E   8   8   STA $01           ; Set mode two before requesting slots.
07:9E10   8   8   LDA #$04
07:9E12   8   8   STA $12
07:9E14   8   8   STZ $16           ; Clear family to zero for group lookup and command lookup.
07:9E16   8   8   LDA #$03
07:9E18   8   8   JML $08C7B1       ; Tail call the vector builder. Subsequent operation assumes 5 valid entries.
```

### 07:9E1C

Role $08 admission.

```asm
; Source    M   X   Instruction       Interpretation
07:9E1C   8   8   LDA $1F5A
07:9E1F   8   8   BEQ $07:9E27      ; A clear defeat byte permits command handling.
07:9E21   8   8   LDA #$04
07:9E23   8   8   STA $01
07:9E25   8   8   BRA $07:9E3B      ; Bypass command processing on transition to defeat.
```

### 07:9E27

Role $08 command selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9E27   8   8   LDA $1F55         ; Role mailbox. Bit seven indicates a new request.
07:9E2A   8   8   BPL $07:9E36      ; Otherwise continue the previously selected command.
07:9E2C   8   8   AND #$7F
07:9E2E   8   8   JSR $A2D3         ; Latch the low seven bits and reset phase.
07:9E31   8   8   LDA #$80
07:9E33   8   8   TRB $1F55         ; Consume the high request bit only.
07:9E36   8   8   LDX $02
07:9E38   8   8   JSR ($9E44,X)     ; Index program-bank words by +$02. The command routine returns by RTS.
07:9E3B   8   8   JSR $A2D8
07:9E3E   8   8   LDA #$05
07:9E40   8   8   JML $08C8F6       ; Tail call child translation with fixed count 5.
```

### 07:9E5C

Inactive command return.

```asm
; Source    M   X   Instruction       Interpretation
07:9E5C   8   8   RTS               ; This entry immediately returns. It can share the final RTS of a setup path.
```

### 07:A20E

Role $0C mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A20E   8   8   LDX $01
07:A210   8   8   JMP ($A213,X)     ; A8 X8. The current role mode is already a byte offset.
```

### 07:A219

Role $0C initial group.

```asm
; Source    M   X   Instruction       Interpretation
07:A219   8   8   LDA #$02
07:A21B   8   8   STA $01           ; Set mode two before requesting slots.
07:A21D   8   8   LDA #$04
07:A21F   8   8   STA $12
07:A221   8   8   STZ $16           ; Clear family to zero for group lookup and command lookup.
07:A223   8   8   LDA #$04
07:A225   8   8   JML $08C7B1       ; Tail call the vector builder. Subsequent operation assumes 2 valid entries.
```

### 07:A229

Role $0C admission.

```asm
; Source    M   X   Instruction       Interpretation
07:A229   8   8   LDA $1F5A
07:A22C   8   8   BEQ $07:A234      ; A clear defeat byte permits command handling.
07:A22E   8   8   LDA #$04
07:A230   8   8   STA $01
07:A232   8   8   BRA $07:A248      ; Bypass command processing on transition to defeat.
```

### 07:A234

Role $0C command selection.

```asm
; Source    M   X   Instruction       Interpretation
07:A234   8   8   LDA $1F59         ; Role mailbox. Bit seven indicates a new request.
07:A237   8   8   BPL $07:A243      ; Otherwise continue the previously selected command.
07:A239   8   8   AND #$7F
07:A23B   8   8   JSR $A2D3         ; Latch the low seven bits and reset phase.
07:A23E   8   8   LDA #$80
07:A240   8   8   TRB $1F59         ; Consume the high request bit only.
07:A243   8   8   LDX $02
07:A245   8   8   JSR ($A251,X)     ; Index program-bank words by +$02. The command routine returns by RTS.
07:A248   8   8   JSR $A2D8
07:A24B   8   8   LDA #$02
07:A24D   8   8   JML $08C8F6       ; Tail call child translation with fixed count 2.
```

### 07:A269

Inactive command return.

```asm
; Source    M   X   Instruction       Interpretation
07:A269   8   8   RTS               ; This entry immediately returns. It can share the final RTS of a setup path.
```

### 07:9AF4

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9AF4   8   8   LDX $03
07:9AF6   8   8   JMP ($9AF9,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9AFD

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9AFD   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9AFF   8   8   STA $03
07:9B01   8   8   LDA #$00
07:9B03   8   8   JSL $08C861       ; Rebase existing slots with group 0. The helper returns A8 X8.
07:9B07   8   8   LDA #$00
07:9B09   8   8   JSL $08C705       ; Role $02 command $02 selects $00 at $08862B, 55 advances to the first comparison match.
07:9B0D   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9B22

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9B22   8   8   LDX $03
07:9B24   8   8   JMP ($9B27,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9B2B

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9B2B   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9B2D   8   8   STA $03
07:9B2F   8   8   LDA #$00
07:9B31   8   8   JSL $08C861       ; Rebase existing slots with group 0. The helper returns A8 X8.
07:9B35   8   8   LDA #$02
07:9B37   8   8   JSL $08C705       ; Role $02 command $04 selects $02 at $08874B, 63 advances to the first comparison match.
07:9B3B   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9B56

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9B56   8   8   LDX $03
07:9B58   8   8   JMP ($9B5B,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9B5F

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9B5F   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9B61   8   8   STA $03
07:9B63   8   8   LDA #$04
07:9B65   8   8   JSL $08C705       ; Role $02 command $06 selects $04 at $08886F, 63 advances to the first comparison match.
07:9B69   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9B6A

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9B6A   8   8   LDX $03
07:9B6C   8   8   JMP ($9B6F,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9B73

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9B73   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9B75   8   8   STA $03
07:9B77   8   8   LDA #$00
07:9B79   8   8   JSL $08C861       ; Rebase existing slots with group 0. The helper returns A8 X8.
07:9B7D   8   8   LDA #$0A
07:9B7F   8   8   JSL $08C705       ; Role $02 command $08 selects $0A at $088A23, 23 advances to the first comparison match.
07:9B83   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9B3C

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9B3C   8   8   LDX $03
07:9B3E   8   8   JMP ($9B41,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9B45

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9B45   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9B47   8   8   STA $03
07:9B49   8   8   LDA #$01
07:9B4B   8   8   JSL $08C861       ; Rebase existing slots with group 1. The helper returns A8 X8.
07:9B4F   8   8   LDA #$06
07:9B51   8   8   JSL $08C705       ; Role $02 command $0A selects $06 at $088825, 63 advances to the first comparison match.
07:9B55   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9AC3

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC3   8   8   LDX $03
07:9AC5   8   8   JMP ($9AC8,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9ACC

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9ACC   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9ACE   8   8   STA $03
07:9AD0   8   8   LDA #$05
07:9AD2   8   8   JSL $08C861       ; Rebase existing slots with group 5. The helper returns A8 X8.
07:9AD6   8   8   LDA #$18
07:9AD8   8   8   JSL $08C705       ; Role $02 command $0C selects $18 at $088D8C, 63 advances to the first comparison match.
07:9ADC   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9B0E

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9B0E   8   8   LDX $03
07:9B10   8   8   JMP ($9B13,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9B17

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9B17   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9B19   8   8   STA $03
07:9B1B   8   8   LDA #$0C
07:9B1D   8   8   JSL $08C705       ; Role $02 command $0E selects $0C at $088AB7, 7 advances to the first comparison match.
07:9B21   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C1B

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C1B   8   8   LDX $03
07:9C1D   8   8   JMP ($9C20,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C24

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C24   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C26   8   8   STA $03
07:9C28   8   8   LDA #$01
07:9C2A   8   8   JSL $08C861       ; Rebase existing slots with group 1. The helper returns A8 X8.
07:9C2E   8   8   LDA #$01
07:9C30   8   8   JSL $08C705       ; Role $04 command $02 selects $01 at $0886BB, 55 advances to the first comparison match.
07:9C34   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C49

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C49   8   8   LDX $03
07:9C4B   8   8   JMP ($9C4E,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C52

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C52   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C54   8   8   STA $03
07:9C56   8   8   LDA #$01
07:9C58   8   8   JSL $08C861       ; Rebase existing slots with group 1. The helper returns A8 X8.
07:9C5C   8   8   LDA #$03
07:9C5E   8   8   JSL $08C705       ; Role $04 command $04 selects $03 at $0887DB, 63 advances to the first comparison match.
07:9C62   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C7D

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C7D   8   8   LDX $03
07:9C7F   8   8   JMP ($9C82,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C86

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C86   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C88   8   8   STA $03
07:9C8A   8   8   LDA #$05
07:9C8C   8   8   JSL $08C705       ; Role $04 command $06 selects $05 at $0888B9, 63 advances to the first comparison match.
07:9C90   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C91

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C91   8   8   LDX $03
07:9C93   8   8   JMP ($9C96,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C9A

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9A   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C9C   8   8   STA $03
07:9C9E   8   8   LDA #$01
07:9CA0   8   8   JSL $08C861       ; Rebase existing slots with group 1. The helper returns A8 X8.
07:9CA4   8   8   LDA #$09
07:9CA6   8   8   JSL $08C705       ; Role $04 command $08 selects $09 at $088A6D, 23 advances to the first comparison match.
07:9CAA   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C63

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C63   8   8   LDX $03
07:9C65   8   8   JMP ($9C68,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C6C

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C6C   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C6E   8   8   STA $03
07:9C70   8   8   LDA #$00
07:9C72   8   8   JSL $08C861       ; Rebase existing slots with group 0. The helper returns A8 X8.
07:9C76   8   8   LDA #$07
07:9C78   8   8   JSL $08C705       ; Role $04 command $0A selects $07 at $088903, 63 advances to the first comparison match.
07:9C7C   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9BEA

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9BEA   8   8   LDX $03
07:9BEC   8   8   JMP ($9BEF,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9BF3

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9BF5   8   8   STA $03
07:9BF7   8   8   LDA #$01
07:9BF9   8   8   JSL $08C861       ; Rebase existing slots with group 1. The helper returns A8 X8.
07:9BFD   8   8   LDA #$17
07:9BFF   8   8   JSL $08C705       ; Role $04 command $0C selects $17 at $088D42, 63 advances to the first comparison match.
07:9C03   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9C35

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9C35   8   8   LDX $03
07:9C37   8   8   JMP ($9C3A,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9C3E

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9C3E   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9C40   8   8   STA $03
07:9C42   8   8   LDA #$0B
07:9C44   8   8   JSL $08C705       ; Role $04 command $0E selects $0B at $088B01, 7 advances to the first comparison match.
07:9C48   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9DC4

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9DC4   8   8   LDX $03
07:9DC6   8   8   JMP ($9DC9,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9DCD

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9DCD   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9DCF   8   8   STA $03
07:9DD1   8   8   LDA #$02
07:9DD3   8   8   JSL $08C861       ; Rebase existing slots with group 2. The helper returns A8 X8.
07:9DD7   8   8   LDA #$0D
07:9DD9   8   8   JSL $08C705       ; Role $06 command $04 selects $0D at $088B4B, 63 advances to the first comparison match.
07:9DDD   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9D3A

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9D3A   8   8   LDX $03
07:9D3C   8   8   JMP ($9D3F,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9D43

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D43   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9D45   8   8   STA $03
07:9D47   8   8   LDA #$02
07:9D49   8   8   JSL $08C861       ; Rebase existing slots with group 2. The helper returns A8 X8.
07:9D4D   8   8   LDA #$24
07:9D4F   8   8   JSL $08C705       ; Role $06 command $08 selects $24 at $08939F, 23 advances to the first comparison match.
07:9D53   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9DDE

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9DDE   8   8   LDX $03
07:9DE0   8   8   JMP ($9DE3,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9DE7

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9DE7   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9DE9   8   8   STA $03
07:9DEB   8   8   LDA #$06
07:9DED   8   8   JSL $08C861       ; Rebase existing slots with group 6. The helper returns A8 X8.
07:9DF1   8   8   LDA #$0F
07:9DF3   8   8   JSL $08C705       ; Role $06 command $0A selects $0F at $088BD4, 63 advances to the first comparison match.
07:9DF7   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9DAA

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9DAA   8   8   LDX $03
07:9DAC   8   8   JMP ($9DAF,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9DB3

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9DB3   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9DB5   8   8   STA $03
07:9DB7   8   8   LDA #$07
07:9DB9   8   8   JSL $08C861       ; Rebase existing slots with group 7. The helper returns A8 X8.
07:9DBD   8   8   LDA #$14
07:9DBF   8   8   JSL $08C705       ; Role $06 command $0C selects $14 at $088CBA, 63 advances to the first comparison match.
07:9DC3   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9D0F

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9D0F   8   8   LDX $03
07:9D11   8   8   JMP ($9D14,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9D18

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D18   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9D1A   8   8   STA $03
07:9D1C   8   8   LDA #$25
07:9D1E   8   8   JSL $08C705       ; Role $06 command $0E selects $25 at $0893F9, 7 advances to the first comparison match.
07:9D22   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9D90

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9D90   8   8   LDX $03
07:9D92   8   8   JMP ($9D95,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9D99

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D99   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9D9B   8   8   STA $03
07:9D9D   8   8   LDA #$07
07:9D9F   8   8   JSL $08C861       ; Rebase existing slots with group 7. The helper returns A8 X8.
07:9DA3   8   8   LDA #$19
07:9DA5   8   8   JSL $08C705       ; Role $06 command $10 selects $19 at $088DD6, 111 advances to the first comparison match.
07:9DA9   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9D76

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9D76   8   8   LDX $03
07:9D78   8   8   JMP ($9D7B,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9D7F

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D7F   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9D81   8   8   STA $03
07:9D83   8   8   LDA #$02
07:9D85   8   8   JSL $08C861       ; Rebase existing slots with group 2. The helper returns A8 X8.
07:9D89   8   8   LDA #$1B
07:9D8B   8   8   JSL $08C705       ; Role $06 command $12 selects $1B at $088F61, 95 advances to the first comparison match.
07:9D8F   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9D54

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9D54   8   8   LDX $03
07:9D56   8   8   JMP ($9D59,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9D5D

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9D5D   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9D5F   8   8   STA $03
07:9D61   8   8   LDA #$02
07:9D63   8   8   JSL $08C861       ; Rebase existing slots with group 2. The helper returns A8 X8.
07:9D67   8   8   LDA #$1C
07:9D69   8   8   LDX $02
07:9D6B   8   8   CPX #$14
07:9D6D   8   8   BEQ $07:9D71      ; Command $14 keeps the first immediate. Command $16 loads the next immediate.
07:9D6F   8   8   LDA #$1E
07:9D71   8   8   JSL $08C705       ; Role $06 command $14 selects $1C at $089092, 33-advance loop with no full-byte match. Role $06 command $16 selects $1E at $089171, 32-advance loop with no full-byte match.
07:9D75   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9F0A

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9F0A   8   8   LDX $03
07:9F0C   8   8   JMP ($9F0F,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9F13

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9F13   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9F15   8   8   STA $03
07:9F17   8   8   LDA #$03
07:9F19   8   8   JSL $08C861       ; Rebase existing slots with group 3. The helper returns A8 X8.
07:9F1D   8   8   LDA #$0E
07:9F1F   8   8   JSL $08C705       ; Role $08 command $04 selects $0E at $088BA5, 63 advances to the first comparison match.
07:9F23   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9E88

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9E88   8   8   LDX $03
07:9E8A   8   8   JMP ($9E8D,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9E91

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9E91   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9E93   8   8   STA $03
07:9E95   8   8   LDA #$03
07:9E97   8   8   JSL $08C861       ; Rebase existing slots with group 3. The helper returns A8 X8.
07:9E9B   8   8   LDA #$22
07:9E9D   8   8   JSL $08C705       ; Role $08 command $08 selects $22 at $089316, 23 advances to the first comparison match.
07:9EA1   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9F24

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9F24   8   8   LDX $03
07:9F26   8   8   JMP ($9F29,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9F2D

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9F2D   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9F2F   8   8   STA $03
07:9F31   8   8   LDA #$07
07:9F33   8   8   JSL $08C861       ; Rebase existing slots with group 7. The helper returns A8 X8.
07:9F37   8   8   LDA #$12
07:9F39   8   8   JSL $08C705       ; Role $08 command $0A selects $12 at $088C61, 63 advances to the first comparison match.
07:9F3D   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9EF0

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF0   8   8   LDX $03
07:9EF2   8   8   JMP ($9EF5,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9EF9

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF9   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9EFB   8   8   STA $03
07:9EFD   8   8   LDA #$06
07:9EFF   8   8   JSL $08C861       ; Rebase existing slots with group 6. The helper returns A8 X8.
07:9F03   8   8   LDA #$15
07:9F05   8   8   JSL $08C705       ; Role $08 command $0C selects $15 at $088CE9, 63 advances to the first comparison match.
07:9F09   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9E5D

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9E5D   8   8   LDX $03
07:9E5F   8   8   JMP ($9E62,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9E66

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9E66   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9E68   8   8   STA $03
07:9E6A   8   8   LDA #$23
07:9E6C   8   8   JSL $08C705       ; Role $08 command $0E selects $23 at $089370, 7 advances to the first comparison match.
07:9E70   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9EC4

Branch to the wait phase.

```asm
; Source    M   X   Instruction       Interpretation
07:9EC4   8   8   LDX $03
07:9EC6   8   8   BNE $07:9ED7      ; Any nonzero phase branches directly to $079ED7.
```

### 07:9EC8

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9EC8   8   8   INC $03           ; Commit the wait phase before installing the first record.
07:9ECA   8   8   LDA #$06
07:9ECC   8   8   JSL $08C861       ; Rebase existing slots with group 6. The helper returns A8 X8.
07:9ED0   8   8   LDA #$1A
07:9ED2   8   8   JSL $08C705       ; Role $08 command $10 selects $1A at $088F07, 111 advances to the first comparison match.
07:9ED6   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9EA2

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:9EA2   8   8   LDX $03
07:9EA4   8   8   JMP ($9EA7,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:9EAB

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:9EAB   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:9EAD   8   8   STA $03
07:9EAF   8   8   LDA #$03
07:9EB1   8   8   JSL $08C861       ; Rebase existing slots with group 3. The helper returns A8 X8.
07:9EB5   8   8   LDA #$1D
07:9EB7   8   8   LDX $02
07:9EB9   8   8   CPX #$14
07:9EBB   8   8   BEQ $07:9EBF      ; Command $14 keeps the first immediate. Command $16 loads the next immediate.
07:9EBD   8   8   LDA #$1F
07:9EBF   8   8   JSL $08C705       ; Role $08 command $14 selects $1D at $089117, 31 advances to the first comparison match. Role $08 command $16 selects $1F at $0891CB, 32 advances to the first comparison match.
07:9EC3   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:A2B0

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B0   8   8   LDX $03
07:A2B2   8   8   JMP ($A2B5,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:A2B9

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B9   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:A2BB   8   8   STA $03
07:A2BD   8   8   LDA #$04
07:A2BF   8   8   JSL $08C861       ; Rebase existing slots with group 4. The helper returns A8 X8.
07:A2C3   8   8   LDA #$13
07:A2C5   8   8   JSL $08C705       ; Role $0C command $04 selects $13 at $088C90, 63 advances to the first comparison match.
07:A2C9   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:A29C

Choose start or wait.

```asm
; Source    M   X   Instruction       Interpretation
07:A29C   8   8   LDX $03
07:A29E   8   8   JMP ($A2A1,X)     ; Use phase zero for the start and two for each subsequent advance.
```

### 07:A2A5

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:A2A5   8   8   LDA #$02          ; Commit the wait phase before installing the first record.
07:A2A7   8   8   STA $03
07:A2A9   8   8   LDA #$16
07:A2AB   8   8   JSL $08C705       ; Role $0C command $0C selects $16 at $088D18, 63 advances to the first comparison match.
07:A2AF   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:A26A

Branch to the wait phase.

```asm
; Source    M   X   Instruction       Interpretation
07:A26A   8   8   LDX $03
07:A26C   8   8   BNE $07:A285      ; Any nonzero phase branches directly to $07A285.
```

### 07:A26E

Install the role control record.

```asm
; Source    M   X   Instruction       Interpretation
07:A26E   8   8   INC $03           ; Commit the wait phase before installing the first record.
07:A270   8   8   LDA #$04
07:A272   8   8   JSL $08C861       ; Rebase existing slots with group 4. The helper returns A8 X8.
07:A276   8   8   LDA #$20
07:A278   8   8   LDX $02
07:A27A   8   8   CPX #$14
07:A27C   8   8   BEQ $07:A280      ; Command $14 keeps the first immediate. Command $16 loads the next immediate.
07:A27E   8   8   LDA #$21
07:A280   8   8   JSL $08C705       ; Role $0C command $14 selects $20 at $089250, 32 advances to the first comparison match. Role $0C command $16 selects $21 at $0892B3, 32 advances to the first comparison match.
07:A284   8   8   RTS               ; No advance or result-flag branch on this visit.
```

### 07:9ADD

Completion test for bit $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9ADD   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:9AE1   8   8   LDA $13
07:9AE3   8   8   CMP $19
07:9AE5   8   8   BNE $07:9AF3      ; Inequality keeps the current command and phase.
07:9AE7   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:9AE9   8   8   STZ $03
07:9AEB   8   8   STZ $1F56
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; Acknowledge by ORing bit $04 into $1F53.
07:9AF3   8   8   RTS
```

### 07:9C04

Completion test for bit $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9C04   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:9C08   8   8   LDA $13
07:9C0A   8   8   CMP $19
07:9C0C   8   8   BNE $07:9C1A      ; Inequality keeps the current command and phase.
07:9C0E   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:9C10   8   8   STZ $03
07:9C12   8   8   STZ $1F57
07:9C15   8   8   LDA #$08
07:9C17   8   8   TSB $1F53         ; Acknowledge by ORing bit $08 into $1F53.
07:9C1A   8   8   RTS
```

### 07:9D23

Completion test for bit $01.

```asm
; Source    M   X   Instruction       Interpretation
07:9D23   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:9D27   8   8   LDA $19
07:9D29   8   8   CMP $13
07:9D2B   8   8   BNE $07:9D39      ; Inequality keeps the current command and phase.
07:9D2D   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:9D2F   8   8   STZ $03
07:9D31   8   8   STZ $1F54
07:9D34   8   8   LDA #$01
07:9D36   8   8   TSB $1F53         ; Acknowledge by ORing bit $01 into $1F53.
07:9D39   8   8   RTS
```

### 07:9E71

Completion test for bit $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9E71   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:9E75   8   8   LDA $19
07:9E77   8   8   CMP $13
07:9E79   8   8   BNE $07:9E87      ; Inequality keeps the current command and phase.
07:9E7B   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:9E7D   8   8   STZ $03
07:9E7F   8   8   STZ $1F55
07:9E82   8   8   LDA #$02
07:9E84   8   8   TSB $1F53         ; Acknowledge by ORing bit $02 into $1F53.
07:9E87   8   8   RTS
```

### 07:9ED7

Completion test for bit $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9ED7   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:9EDB   8   8   LDA $19
07:9EDD   8   8   AND #$0F          ; For selectors $12, $15 and $1A compare only the low nibble. A tag of $81 thus matches one.
07:9EDF   8   8   CMP $13
07:9EE1   8   8   BNE $07:9EEF      ; Inequality keeps the current command and phase.
07:9EE3   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:9EE5   8   8   STZ $03
07:9EE7   8   8   STZ $1F55
07:9EEA   8   8   LDA #$02
07:9EEC   8   8   TSB $1F53         ; Acknowledge by ORing bit $02 into $1F53.
07:9EEF   8   8   RTS
```

### 07:A285

Completion test for bit $20.

```asm
; Source    M   X   Instruction       Interpretation
07:A285   8   8   JSL $08C6DB       ; Advance before comparing. A8 X8 and carry are restored before the next load.
07:A289   8   8   LDA $13
07:A28B   8   8   CMP $19
07:A28D   8   8   BNE $07:A29B      ; Inequality keeps the current command and phase.
07:A28F   8   8   STZ $02           ; On a match clear command, phase and the role mailbox.
07:A291   8   8   STZ $03
07:A293   8   8   STZ $1F59
07:A296   8   8   LDA #$20
07:A298   8   8   TSB $1F53         ; Acknowledge by ORing bit $20 into $1F53.
07:A29B   8   8   RTS
```

### 07:970B

Paired role command example.

```asm
; Source    M   X   Instruction       Interpretation
07:970B   8   8   LDX $03
07:970D   8   8   BNE $07:971D
07:970F   8   8   INC $03
07:9711   8   8   STZ $1F53         ; Reset acknowledgements before posting.
07:9714   8   8   LDA #$90
07:9716   8   8   STA $1F55         ; $90 selects command $10 in role $08, hence selector $1A.
07:9719   8   8   STA $1F54         ; The same mailbox value in role $06 selects $19.
07:971C   8   8   RTS
```

### 07:971D

Paired completion mask.

```asm
; Source    M   X   Instruction       Interpretation
07:971D   8   8   LDA $1F53
07:9720   8   8   AND #$03          ; Require both low bits. Each is locally available after 111 uninterrupted advance calls.
07:9722   8   8   CMP #$03
07:9724   8   8   BNE $07:972B      ; Keep waiting if either acknowledgement is missing.
07:9726   8   8   LDA #$0C
07:9728   8   8   JMP $A2D3
```

### 07:972B

Paired wait return.

```asm
; Source    M   X   Instruction       Interpretation
07:972B   8   8   RTS               ; Return to the owner without replacing its command.
```

### 07:A060

A different role can replace commands in flight.

```asm
; Source    M   X   Instruction       Interpretation
07:A060   8   8   LDA #$04
07:A062   8   8   STA $35
07:A064   8   8   REP #$10
07:A066   8  16   LDA #$94
07:A068   8  16   STA $1F54         ; Post command $14 to roles $06, $08 and $0C.
07:A06B   8  16   STA $1F55
07:A06E   8  16   STA $1F59
07:A071   8  16   LDA #$40
07:A073   8  16   LDX #$FF00
07:A076   8  16   LDY $09DD
07:A079   8  16   CPY $05
07:A07B   8  16   BCS $07:A08D      ; Player X at or beyond the role leaves those requests intact.
07:A07D   8  16   LDA #$96
07:A07F   8  16   STA $1F54         ; Otherwise overwrite all three mailboxes with command $16.
07:A082   8  16   STA $1F55
07:A085   8  16   STA $1F59
07:A088   8  16   LDA #$00
07:A08A   8  16   LDX #$0100
07:A08D   8  16   STA $36
07:A08F   8  16   STX $1A
07:A091   8  16   SEP #$10          ; Return to byte indexes.
07:A093   8   8   LDA #$10
07:A095   8   8   STA $37
07:A097   8   8   LDA #$05
07:A099   8   8   JSL $08C690       ; This role uses the separate $08C690 service.
07:A09D   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The counts are static first-match distances in consecutive calls to $08C6DB after an uninterrupted start. They exclude the initial setter and can change with command replacement, missing groups, skipped actor ticks or defeat. Actual encounter timing and hot-path coverage were not measured.
- The two complete loops have no local equality match. This observation alone does not establish a stalled encounter. Other actors can write fresh commands. No claim is made about every possible writer, live slot pressure or external cleanup.
- The review covers control headers, cursor arithmetic, allocation and field writes only. Downstream use of individual control bytes or rate words by each child is outside scope. The reader assumes valid positive child counts, populated slot addresses and binary arithmetic.
