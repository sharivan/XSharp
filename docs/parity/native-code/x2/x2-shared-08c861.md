# X2 — Gigantic Mechaniloid CF-0 refreshes existing child records

For X2 USA, all 25 direct $08:C861 call sites are in linked roles of Gigantic Mechaniloid CF-0. The only placed type 3 ID $0E is stage 00 event #72 at (7296,864), argument zero, confirmed at $29:D616. Roles $02, $04, $06, $08 and $0C use existing vectors of 4, 4, 5, 5 and 2 slots. Every selected layout has exactly that role's original count, including the alternatives 5, 6 and 7. The service rewrites each child's integer position and attribute. The next call to $08:C705 writes its own attributes for the slots it visits, so the earlier OR result can be transient. The X2 boss module has no explicit registration for $0E.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Linked role at D | +$05 | 2 | Parent integer X, added to every row's X displacement. | `08:C8B3` |
| Linked role at D | +$08 | 2 | Parent integer Y, added to each Y displacement. | `08:C8BE` |
| Linked role at D | +$10 | 1 | Byte offset of the first child pointer in the shared vector. No multiplication by two here. | `08:C88C`, `08:C88E`, `08:C891`, `08:C7E1`, `08:C70F`, `08:C8FF` |
| Linked role at D | +$11 | 1 | Inherited attribute ORed with each mask. | `08:C8A5` |
| Linked role at D | +$16 | 1 | First-level group directory selector. The relevant role initializers store zero. | `08:C86F`, `08:C871`, `08:C876`, `07:9A79`, `07:9BA0`, `07:9CC6`, `07:9E14`, `07:A221` |
| Absolute scratch | $0000 | 2 | Number of children still to process. Zero on normal return. | `08:C889`, `08:C8C9`, `08:C8CC` |
| Absolute scratch | $0002 | 2 | Vector byte cursor, initialized from +$10 and incremented by two per link. | `08:C891`, `08:C894`, `08:C8C3`, `08:C8C6` |
| Absolute scratch | $000E | 2 | Temporary doubled A selector. Distinct from direct page +$0E. | `08:C86C`, `08:C87A` |
| WRAM $7F | $BE00 | 64 | List of 16-bit WRAM slot bases with 32 word positions in the constructor's normal $40-byte budget. | `08:C897`, `08:C84B`, `08:C75B`, `08:C8E3`, `08:C905` |
| Row at B + F + 1 + 9*i | +$03 | 1 | Attribute mask. Rows are nine bytes, with a single count byte before row zero. | `08:C8A1`, `08:C8A5` |
| Row at B + F + 1 + 9*i | +$05 | 2 | Relative integer X. Addition wraps at 16 bits. | `08:C8AD`, `08:C8B3` |
| Row at B + F + 1 + 9*i | +$07 | 2 | Relative integer Y, independent of the X carry. | `08:C8B8`, `08:C8BE` |
| Child slot at X | +$05 | 2 | Replacement integer X. No accumulation of previous child movement. | `08:C8B5` |
| Child slot at X | +$08 | 2 | Replacement integer Y. Fraction remains unchanged. | `08:C8C0` |
| Child slot at X | +$11 | 1 | Replace the previous attribute with the parent byte OR mask. The follow-up service can overwrite it again. | `08:C8A5`, `08:C8A7`, `08:C816`, `08:C784` |
| Linked role at D | +$02 | 1 | Action offset chosen from the command latch. Independent of the layout and follow-up selectors. | `07:A2D3`, `07:9A9B`, `07:9BC2`, `07:9CE8`, `07:9E36`, `07:A243` |
| Linked role at D | +$03 | 1 | Nested step reset at command start. Most refresh paths set 2, while two test a zero latch and increment it to 1. | `07:A2D5`, `07:9ACE`, `07:9EC8`, `07:A26E` |
| Linked role at D | +$0B | 1 | Role byte selected through $07:932E. Only five of the seven roles call the refresh directly. | `07:9329`, `07:932B` |
| Linked role at D | +$0C | 2 | Owner slot address used during the position update after action dispatch. | `07:A2DB`, `07:A2DD`, `07:A2E1` |
| Linked role at D | +$12 | 1 | Role-specific adjustment to a later per-child control byte. | `07:9A77`, `07:9B9E`, `07:9CC4`, `07:9E12`, `07:A21F`, `08:C77C` |
| Linked role at D | +$13 | 1 | Countdown maintained by the follow-up service. Read after advancement by the command completion test. | `08:C73E`, `08:C6E1`, `07:9AE1`, `07:9E77`, `07:9EDF` |
| Linked role at D | +$14 | 2 | Bank $08 control cursor advanced by the follow-up service. | `08:C722`, `08:C738`, `08:C752`, `08:C6FB` |
| Linked role at D | +$19 | 1 | Step comparison byte also copied to linked slots. Some role $08 actions compare only the low nibble. | `08:C74E`, `08:C764`, `07:9AE3`, `07:9E75`, `07:9EDB` |
| Linked role at D | +$22 | 4 | Previous X and Y words used to propagate role displacement. | `08:C90D`, `08:C919` |
| WRAM | $1F65 | 2 | Shared vector end in bytes. Constructor saves the low byte into +$10, checks it against $40, then increments the word twice. Cleanup rewinds its low byte. | `08:C7DE`, `08:C7E1`, `08:C7F6`, `08:C841`, `08:C844`, `08:C85C`, `08:C8DE` |
| Layout directory $06:A15D | +$00 | 2 | First relative displacement is $0002 for group directory zero. The selector word list therefore begins at $06:A15F. | `08:C876`, `08:C7C6` |
| Layout directory $06:A15D | +$02 | 16 | Eight 16-bit displacements relative to $06:A15D. They point to count bytes at $06:A16F, A194, A1B9, A1E7, A215, A228, A24D and A27B. The counts in selector order are 4, 4, 5, 5, 2, 4, 5 and 5. | `08:C87E`, `08:C882`, `08:C7CE`, `08:C7D2` |
| Row at B + F + 1 + 9*i | +$00 | 3 | Constructor-only allocator offset, ID and parameter. All groups except selector 4 begin with allocator offset 6 and ID $0F. The other children use offset 2 and ID 1. | `08:C7E5`, `08:C7ED`, `08:C806`, `08:C80D`, `08:C89C` |
| Row at B + F + 1 + 9*i | +$04 | 1 | Initialization value for child +$12, skipped by the refresh. | `08:C819`, `08:C81D`, `08:C8AC` |
| WRAM | $1F53 | 1 | The five groups observed here acknowledge completion with masks $04, $08, $01, $02 and $20 in role order. The refresh service itself never signals completion. | `07:9AF0`, `07:9C17`, `07:9D36`, `07:9E84`, `07:9EEC`, `07:A298` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C7EE` | `70 DA 00` | encoded | `00:DA70` | `08:C7ED` | Shared constructor allocator. |
| `08:C858` | `D1 C8` | `08` | `08:C8D1` | `08:C857` | Partial group cleanup. |
| `00:DA77` | `97 DA` | `00` | `00:DA97` | `00:DA72` | Offset 2 selects the $1818 pool, stride $20. |
| `00:DA7B` | `E5 DA` | `00` | `00:DAE5` | `00:DA72` | Offset 6 selects the $0D18 pool, stride $40. |
| `07:932E` | `3C 93` | `07` | `07:933C` | `07:932B` | Owner. |
| `07:9330` | `68 9A` | `07` | `07:9A68` | `07:932B` | Linked role $02. |
| `07:9332` | `8D 9B` | `07` | `07:9B8D` | `07:932B` | Linked role $04. |
| `07:9334` | `B5 9C` | `07` | `07:9CB5` | `07:932B` | Linked role $06. |
| `07:9336` | `01 9E` | `07` | `07:9E01` | `07:932B` | Linked role $08. |
| `07:9338` | `47 9F` | `07` | `07:9F47` | `07:932B` | Separate role without a direct layout refresh. |
| `07:933A` | `0E A2` | `07` | `07:A20E` | `07:932B` | Linked role $0C. |
| `80:FBAA` | `A4 FC` | `80` | `80:FCA4` | `80:D225` | Type 3 ID $0E word. |
| `80:FCA5` | `29 93 07` | encoded | `07:9329` | `80:FCA4` | Enter the role dispatcher. |
| `07:9A7E` | `B1 C7 08` | encoded | `08:C7B1` | `07:9A7D` | Group creation. |
| `07:9AAB` | `F6 C8 08` | encoded | `08:C8F6` | `07:9AAA` | Displacement propagation. |
| `07:9BA5` | `B1 C7 08` | encoded | `08:C7B1` | `07:9BA4` | Group creation. |
| `07:9BD2` | `F6 C8 08` | encoded | `08:C8F6` | `07:9BD1` | Displacement propagation. |
| `07:9CCB` | `B1 C7 08` | encoded | `08:C7B1` | `07:9CCA` | Group creation. |
| `07:9CF3` | `F6 C8 08` | encoded | `08:C8F6` | `07:9CF2` | Displacement propagation. |
| `07:9E19` | `B1 C7 08` | encoded | `08:C7B1` | `07:9E18` | Group creation. |
| `07:9E41` | `F6 C8 08` | encoded | `08:C8F6` | `07:9E40` | Displacement propagation. |
| `07:A226` | `B1 C7 08` | encoded | `08:C7B1` | `07:A225` | Group creation. |
| `07:A24E` | `F6 C8 08` | encoded | `08:C8F6` | `07:A24D` | Displacement propagation. |
| `07:9ADE` | `DB C6 08` | encoded | `08:C6DB` | `07:9ADD` | Advance the current control step. |
| `07:9ED8` | `DB C6 08` | encoded | `08:C6DB` | `07:9ED7` | Advance the current control step. |
| `07:9E72` | `DB C6 08` | encoded | `08:C6DB` | `07:9E71` | Advance the current control step. |
| `07:9C05` | `DB C6 08` | encoded | `08:C6DB` | `07:9C04` | Advance the control step. |
| `07:9D24` | `DB C6 08` | encoded | `08:C6DB` | `07:9D23` | Advance the control step. |
| `07:A286` | `DB C6 08` | encoded | `08:C6DB` | `07:A285` | Advance the control step. |
| `07:9A94` | `D3 A2` | `07` | `07:A2D3` | `07:9A93` | Set the next action and clear its nested step. |
| `07:9BBB` | `D3 A2` | `07` | `07:A2D3` | `07:9BBA` | Set the next action and clear its nested step. |
| `07:9CE1` | `D3 A2` | `07` | `07:A2D3` | `07:9CE0` | Set the next action and clear its nested step. |
| `07:9E2F` | `D3 A2` | `07` | `07:A2D3` | `07:9E2E` | Set the next action and clear its nested step. |
| `07:A23C` | `D3 A2` | `07` | `07:A2D3` | `07:A23B` | Set the next action and clear its nested step. |
| `07:9AB0` | `F4 9A` | `07` | `07:9AF4` | `07:9A9D` | Role $02 action $02 leads to a layout refresh. |
| `07:9AF9` | `FD 9A` | `07` | `07:9AFD` | `07:9AF6` | Start the action. |
| `07:9AFB` | `DD 9A` | `07` | `07:9ADD` | `07:9AF6` | Advance the control step. |
| `07:9AB2` | `22 9B` | `07` | `07:9B22` | `07:9A9D` | Role $02 action $04 leads to a layout refresh. |
| `07:9B27` | `2B 9B` | `07` | `07:9B2B` | `07:9B24` | Start the action. |
| `07:9B29` | `DD 9A` | `07` | `07:9ADD` | `07:9B24` | Advance the control step. |
| `07:9AB6` | `6A 9B` | `07` | `07:9B6A` | `07:9A9D` | Role $02 action $08 leads to a layout refresh. |
| `07:9B6F` | `73 9B` | `07` | `07:9B73` | `07:9B6C` | Start the action. |
| `07:9B71` | `DD 9A` | `07` | `07:9ADD` | `07:9B6C` | Advance the control step. |
| `07:9AB8` | `3C 9B` | `07` | `07:9B3C` | `07:9A9D` | Role $02 action $0A leads to a layout refresh. |
| `07:9B41` | `45 9B` | `07` | `07:9B45` | `07:9B3E` | Start the action. |
| `07:9B43` | `DD 9A` | `07` | `07:9ADD` | `07:9B3E` | Advance the control step. |
| `07:9ABA` | `C3 9A` | `07` | `07:9AC3` | `07:9A9D` | Role $02 action $0C leads to a layout refresh. |
| `07:9AC8` | `CC 9A` | `07` | `07:9ACC` | `07:9AC5` | Start the action. |
| `07:9ACA` | `DD 9A` | `07` | `07:9ADD` | `07:9AC5` | Advance the control step. |
| `07:9BD7` | `1B 9C` | `07` | `07:9C1B` | `07:9BC4` | Role $04 action $02 leads to a layout refresh. |
| `07:9C20` | `24 9C` | `07` | `07:9C24` | `07:9C1D` | Start the action. |
| `07:9C22` | `04 9C` | `07` | `07:9C04` | `07:9C1D` | Advance the control step. |
| `07:9BD9` | `49 9C` | `07` | `07:9C49` | `07:9BC4` | Role $04 action $04 leads to a layout refresh. |
| `07:9C4E` | `52 9C` | `07` | `07:9C52` | `07:9C4B` | Start the action. |
| `07:9C50` | `04 9C` | `07` | `07:9C04` | `07:9C4B` | Advance the control step. |
| `07:9BDD` | `91 9C` | `07` | `07:9C91` | `07:9BC4` | Role $04 action $08 leads to a layout refresh. |
| `07:9C96` | `9A 9C` | `07` | `07:9C9A` | `07:9C93` | Start the action. |
| `07:9C98` | `04 9C` | `07` | `07:9C04` | `07:9C93` | Advance the control step. |
| `07:9BDF` | `63 9C` | `07` | `07:9C63` | `07:9BC4` | Role $04 action $0A leads to a layout refresh. |
| `07:9C68` | `6C 9C` | `07` | `07:9C6C` | `07:9C65` | Start the action. |
| `07:9C6A` | `04 9C` | `07` | `07:9C04` | `07:9C65` | Advance the control step. |
| `07:9BE1` | `EA 9B` | `07` | `07:9BEA` | `07:9BC4` | Role $04 action $0C leads to a layout refresh. |
| `07:9BEF` | `F3 9B` | `07` | `07:9BF3` | `07:9BEC` | Start the action. |
| `07:9BF1` | `04 9C` | `07` | `07:9C04` | `07:9BEC` | Advance the control step. |
| `07:9CFA` | `C4 9D` | `07` | `07:9DC4` | `07:9CEA` | Role $06 action $04 leads to a layout refresh. |
| `07:9DC9` | `CD 9D` | `07` | `07:9DCD` | `07:9DC6` | Start the action. |
| `07:9DCB` | `23 9D` | `07` | `07:9D23` | `07:9DC6` | Advance the control step. |
| `07:9CFE` | `3A 9D` | `07` | `07:9D3A` | `07:9CEA` | Role $06 action $08 leads to a layout refresh. |
| `07:9D3F` | `43 9D` | `07` | `07:9D43` | `07:9D3C` | Start the action. |
| `07:9D41` | `23 9D` | `07` | `07:9D23` | `07:9D3C` | Advance the control step. |
| `07:9D00` | `DE 9D` | `07` | `07:9DDE` | `07:9CEA` | Role $06 action $0A leads to a layout refresh. |
| `07:9DE3` | `E7 9D` | `07` | `07:9DE7` | `07:9DE0` | Start the action. |
| `07:9DE5` | `23 9D` | `07` | `07:9D23` | `07:9DE0` | Advance the control step. |
| `07:9D02` | `AA 9D` | `07` | `07:9DAA` | `07:9CEA` | Role $06 action $0C leads to a layout refresh. |
| `07:9DAF` | `B3 9D` | `07` | `07:9DB3` | `07:9DAC` | Start the action. |
| `07:9DB1` | `23 9D` | `07` | `07:9D23` | `07:9DAC` | Advance the control step. |
| `07:9D06` | `90 9D` | `07` | `07:9D90` | `07:9CEA` | Role $06 action $10 leads to a layout refresh. |
| `07:9D95` | `99 9D` | `07` | `07:9D99` | `07:9D92` | Start the action. |
| `07:9D97` | `23 9D` | `07` | `07:9D23` | `07:9D92` | Advance the control step. |
| `07:9D08` | `76 9D` | `07` | `07:9D76` | `07:9CEA` | Role $06 action $12 leads to a layout refresh. |
| `07:9D7B` | `7F 9D` | `07` | `07:9D7F` | `07:9D78` | Start the action. |
| `07:9D7D` | `23 9D` | `07` | `07:9D23` | `07:9D78` | Advance the control step. |
| `07:9D0A` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Role $06 action $14 leads to a layout refresh. |
| `07:9D59` | `5D 9D` | `07` | `07:9D5D` | `07:9D56` | Start the action. |
| `07:9D5B` | `23 9D` | `07` | `07:9D23` | `07:9D56` | Advance the control step. |
| `07:9D0C` | `54 9D` | `07` | `07:9D54` | `07:9CEA` | Role $06 action $16 leads to a layout refresh. |
| `07:9E48` | `0A 9F` | `07` | `07:9F0A` | `07:9E38` | Role $08 action $04 leads to a layout refresh. |
| `07:9F0F` | `13 9F` | `07` | `07:9F13` | `07:9F0C` | Start the action. |
| `07:9F11` | `71 9E` | `07` | `07:9E71` | `07:9F0C` | Advance the control step. |
| `07:9E4C` | `88 9E` | `07` | `07:9E88` | `07:9E38` | Role $08 action $08 leads to a layout refresh. |
| `07:9E8D` | `91 9E` | `07` | `07:9E91` | `07:9E8A` | Start the action. |
| `07:9E8F` | `71 9E` | `07` | `07:9E71` | `07:9E8A` | Advance the control step. |
| `07:9E4E` | `24 9F` | `07` | `07:9F24` | `07:9E38` | Role $08 action $0A leads to a layout refresh. |
| `07:9F29` | `2D 9F` | `07` | `07:9F2D` | `07:9F26` | Start the action. |
| `07:9F2B` | `D7 9E` | `07` | `07:9ED7` | `07:9F26` | Advance the control step. |
| `07:9E50` | `F0 9E` | `07` | `07:9EF0` | `07:9E38` | Role $08 action $0C leads to a layout refresh. |
| `07:9EF5` | `F9 9E` | `07` | `07:9EF9` | `07:9EF2` | Start the action. |
| `07:9EF7` | `D7 9E` | `07` | `07:9ED7` | `07:9EF2` | Advance the control step. |
| `07:9E54` | `C4 9E` | `07` | `07:9EC4` | `07:9E38` | Role $08 action $10 leads to a layout refresh. |
| `07:9E58` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Role $08 action $14 leads to a layout refresh. |
| `07:9EA7` | `AB 9E` | `07` | `07:9EAB` | `07:9EA4` | Start the action. |
| `07:9EA9` | `71 9E` | `07` | `07:9E71` | `07:9EA4` | Advance the control step. |
| `07:9E5A` | `A2 9E` | `07` | `07:9EA2` | `07:9E38` | Role $08 action $16 leads to a layout refresh. |
| `07:A255` | `B0 A2` | `07` | `07:A2B0` | `07:A245` | Role $0C action $04 leads to a layout refresh. |
| `07:A2B5` | `B9 A2` | `07` | `07:A2B9` | `07:A2B2` | Start the action. |
| `07:A2B7` | `85 A2` | `07` | `07:A285` | `07:A2B2` | Advance the control step. |
| `07:A265` | `6A A2` | `07` | `07:A26A` | `07:A245` | Role $0C action $14 leads to a layout refresh. |
| `07:A267` | `6A A2` | `07` | `07:A26A` | `07:A245` | Role $0C action $16 leads to a layout refresh. |
| `07:9AD3` | `61 C8 08` | encoded | `08:C861` | `07:9AD2` | Layout 5 for role $02. |
| `07:9AD9` | `05 C7 08` | encoded | `08:C705` | `07:9AD8` | Apply the next control step to the linked slots. |
| `07:9B04` | `61 C8 08` | encoded | `08:C861` | `07:9B03` | Layout 0 for role $02. |
| `07:9B0A` | `05 C7 08` | encoded | `08:C705` | `07:9B09` | Apply the next control step to the linked slots. |
| `07:9B32` | `61 C8 08` | encoded | `08:C861` | `07:9B31` | Layout 0 for role $02. |
| `07:9B38` | `05 C7 08` | encoded | `08:C705` | `07:9B37` | Apply the next control step to the linked slots. |
| `07:9B4C` | `61 C8 08` | encoded | `08:C861` | `07:9B4B` | Layout 1 for role $02. |
| `07:9B52` | `05 C7 08` | encoded | `08:C705` | `07:9B51` | Apply the next control step to the linked slots. |
| `07:9B7A` | `61 C8 08` | encoded | `08:C861` | `07:9B79` | Layout 0 for role $02. |
| `07:9B80` | `05 C7 08` | encoded | `08:C705` | `07:9B7F` | Apply the next control step to the linked slots. |
| `07:9BFA` | `61 C8 08` | encoded | `08:C861` | `07:9BF9` | Layout 1 for role $04. |
| `07:9C00` | `05 C7 08` | encoded | `08:C705` | `07:9BFF` | Apply the next control step to the linked slots. |
| `07:9C2B` | `61 C8 08` | encoded | `08:C861` | `07:9C2A` | Layout 1 for role $04. |
| `07:9C31` | `05 C7 08` | encoded | `08:C705` | `07:9C30` | Apply the next control step to the linked slots. |
| `07:9C59` | `61 C8 08` | encoded | `08:C861` | `07:9C58` | Layout 1 for role $04. |
| `07:9C5F` | `05 C7 08` | encoded | `08:C705` | `07:9C5E` | Apply the next control step to the linked slots. |
| `07:9C73` | `61 C8 08` | encoded | `08:C861` | `07:9C72` | Layout 0 for role $04. |
| `07:9C79` | `05 C7 08` | encoded | `08:C705` | `07:9C78` | Apply the next control step to the linked slots. |
| `07:9CA1` | `61 C8 08` | encoded | `08:C861` | `07:9CA0` | Layout 1 for role $04. |
| `07:9CA7` | `05 C7 08` | encoded | `08:C705` | `07:9CA6` | Apply the next control step to the linked slots. |
| `07:9D4A` | `61 C8 08` | encoded | `08:C861` | `07:9D49` | Layout 2 for role $06. |
| `07:9D50` | `05 C7 08` | encoded | `08:C705` | `07:9D4F` | Apply the next control step to the linked slots. |
| `07:9D64` | `61 C8 08` | encoded | `08:C861` | `07:9D63` | Layout 2 for role $06. |
| `07:9D72` | `05 C7 08` | encoded | `08:C705` | `07:9D71` | Apply the next control step to the linked slots. |
| `07:9D86` | `61 C8 08` | encoded | `08:C861` | `07:9D85` | Layout 2 for role $06. |
| `07:9D8C` | `05 C7 08` | encoded | `08:C705` | `07:9D8B` | Apply the next control step to the linked slots. |
| `07:9DA0` | `61 C8 08` | encoded | `08:C861` | `07:9D9F` | Layout 7 for role $06. |
| `07:9DA6` | `05 C7 08` | encoded | `08:C705` | `07:9DA5` | Apply the next control step to the linked slots. |
| `07:9DBA` | `61 C8 08` | encoded | `08:C861` | `07:9DB9` | Layout 7 for role $06. |
| `07:9DC0` | `05 C7 08` | encoded | `08:C705` | `07:9DBF` | Apply the next control step to the linked slots. |
| `07:9DD4` | `61 C8 08` | encoded | `08:C861` | `07:9DD3` | Layout 2 for role $06. |
| `07:9DDA` | `05 C7 08` | encoded | `08:C705` | `07:9DD9` | Apply the next control step to the linked slots. |
| `07:9DEE` | `61 C8 08` | encoded | `08:C861` | `07:9DED` | Layout 6 for role $06. |
| `07:9DF4` | `05 C7 08` | encoded | `08:C705` | `07:9DF3` | Apply the next control step to the linked slots. |
| `07:9E98` | `61 C8 08` | encoded | `08:C861` | `07:9E97` | Layout 3 for role $08. |
| `07:9E9E` | `05 C7 08` | encoded | `08:C705` | `07:9E9D` | Apply the next control step to the linked slots. |
| `07:9EB2` | `61 C8 08` | encoded | `08:C861` | `07:9EB1` | Layout 3 for role $08. |
| `07:9EC0` | `05 C7 08` | encoded | `08:C705` | `07:9EBF` | Apply the next control step to the linked slots. |
| `07:9ECD` | `61 C8 08` | encoded | `08:C861` | `07:9ECC` | Layout 6 for role $08. |
| `07:9ED3` | `05 C7 08` | encoded | `08:C705` | `07:9ED2` | Apply the next control step to the linked slots. |
| `07:9F00` | `61 C8 08` | encoded | `08:C861` | `07:9EFF` | Layout 6 for role $08. |
| `07:9F06` | `05 C7 08` | encoded | `08:C705` | `07:9F05` | Apply the next control step to the linked slots. |
| `07:9F1A` | `61 C8 08` | encoded | `08:C861` | `07:9F19` | Layout 3 for role $08. |
| `07:9F20` | `05 C7 08` | encoded | `08:C705` | `07:9F1F` | Apply the next control step to the linked slots. |
| `07:9F34` | `61 C8 08` | encoded | `08:C861` | `07:9F33` | Layout 7 for role $08. |
| `07:9F3A` | `05 C7 08` | encoded | `08:C705` | `07:9F39` | Apply the next control step to the linked slots. |
| `07:A273` | `61 C8 08` | encoded | `08:C861` | `07:A272` | Layout 4 for role $0C. |
| `07:A281` | `05 C7 08` | encoded | `08:C705` | `07:A280` | Apply the next control step to the linked slots. |
| `07:A2C0` | `61 C8 08` | encoded | `08:C861` | `07:A2BF` | Layout 4 for role $0C. |
| `07:A2C6` | `05 C7 08` | encoded | `08:C705` | `07:A2C5` | Apply the next control step to the linked slots. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C861

Reapply a selected group layout to existing child slots.

```asm
; Source    M   X   Instruction       Interpretation
08:C861   8   8   PHP               ; All 25 verified direct callers enter with M8/X8 and D at a linked role of type 3 actor $0E. Save P including incoming carry.
08:C862   8   8   PEA $0606         ; Push two literal $06 bytes. The two PLB instructions consume one each. The previous DBR was never pushed.
08:C865   8   8   PLB               ; Install DBR $06 for the group directory and low WRAM mirrors.
08:C866   8   8   REP #$30          ; Use 16-bit A, X and Y for offsets and addresses.
08:C868  16  16   AND #$00FF        ; Discard the hidden high accumulator byte. Double the low selector for a word lookup.
08:C86B  16  16   ASL A
08:C86C  16  16   STA $000E         ; Store the selector displacement in absolute scratch $000E.
08:C86F  16  16   LDA $16
08:C871  16  16   AND #$00FF        ; Read only the low byte of parent +$16, even though the word load also fetched +$17.
08:C874  16  16   ASL A
08:C875  16  16   TAY
08:C876  16  16   LDA $A15D,Y       ; With B = $06:A15D and g = parent +$16, read the relative list base L = word[B + 2*g].
08:C879  16  16   CLC
08:C87A  16  16   ADC $000E         ; Add twice the selector after CLC to locate the second directory word.
08:C87D  16  16   TAY
08:C87E  16  16   LDA $A15D,Y       ; Read the relative group offset F = word[B + L + 2*selector].
08:C881  16  16   TAY
08:C882  16  16   LDA $A15D,Y       ; The low byte at B + F is the count. The following byte is discarded by AND.
08:C885  16  16   INY               ; Advance by one byte to row 0, leaving Y relative to B.
08:C886  16  16   AND #$00FF
08:C889  16  16   STA $0000         ; Store a zero-extended 16-bit countdown. There is no pre-loop zero test.
08:C88C  16  16   LDA $10
08:C88E  16  16   AND #$00FF        ; Zero-extend the parent's byte at +$10 to get a byte offset into the link vector.
08:C891  16  16   STA $0002
08:C894  16  16   LDX $0002         ; Reload the vector cursor for each row.
08:C897  16  16   LDA $7FBE00,X     ; Long indexed read from $7F:BE00 + cursor yields an existing 16-bit slot address.
08:C89B  16  16   TAX               ; Use X for that child's base in mirrored WRAM.
08:C89C  16  16   INY               ; Skip row bytes 0, 1 and 2. This path does not allocate, activate or change the child ID.
08:C89D  16  16   INY
08:C89E  16  16   INY
08:C89F  16  16   SEP #$20
08:C8A1   8  16   LDA $A15D,Y       ; Read the byte mask at row +3 with M8/X16.
08:C8A4   8  16   INY
08:C8A5   8  16   ORA $11           ; Combine the mask with the parent's +$11, ignoring the old child attribute.
08:C8A7   8  16   STA $0011,X       ; Replace the child's +$11.
08:C8AA   8  16   REP #$20
08:C8AC  16  16   INY               ; Skip row +4. Restore M16 before reading the two coordinate displacements.
08:C8AD  16  16   LDA $A15D,Y       ; Read a little-endian X displacement at row +5.
08:C8B0  16  16   INY
08:C8B1  16  16   INY
08:C8B2  16  16   CLC
08:C8B3  16  16   ADC $05           ; Add the parent integer X with a fresh carry clear.
08:C8B5  16  16   STA $0005,X       ; Overwrite child X as a word. Its fractional byte is untouched.
08:C8B8  16  16   LDA $A15D,Y       ; Read Y displacement at row +7. Two increments reach the next nine-byte row.
08:C8BB  16  16   INY
08:C8BC  16  16   INY
08:C8BD  16  16   CLC
08:C8BE  16  16   ADC $08           ; A separate CLC prevents carry from X reaching Y.
08:C8C0  16  16   STA $0008,X       ; Overwrite the child integer Y word. Both sums wrap modulo 65536 in normal binary mode.
08:C8C3  16  16   INC $0002         ; Two increments advance exactly one link word.
08:C8C6  16  16   INC $0002
08:C8C9  16  16   DEC $0000         ; Decrement the word counter after writing this child.
08:C8CC  16  16   BNE $08:C894      ; Repeat until zero. No validity, count or allocation-limit check occurs here.
08:C8CE  16  16   PLB               ; Pop the second literal $06 into DBR, even for a caller originally in another data bank.
08:C8CF  16  16   PLP               ; Restore P including M, X, C, N, Z and V. Returning to X8 discards the upper index bytes.
```

### 08:C8D0

Return to the action initializer.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D0   8   8   RTL               ; RTL returns with byte widths in these callers. A contains the low byte of the last Y sum, X the last slot low byte and Y the low byte of F + 1 + 9*count. The callers reload A.
```

### 08:C7B1

Establish the child-vector start and allocate each initial row.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B1   8   8   PHP
08:C7B2   8   8   PEA $0606         ; The same two literal bank bytes install $06 and leave $06 on exit.
08:C7B5   8   8   PLB
08:C7B6   8   8   REP #$30
08:C7B8  16  16   AND #$00FF
08:C7BB  16  16   ASL A
08:C7BC  16  16   STA $000E
08:C7BF  16  16   LDA $16
08:C7C1  16  16   AND #$00FF
08:C7C4  16  16   ASL A
08:C7C5  16  16   TAY
08:C7C6  16  16   LDA $A15D,Y       ; Use the same relative layout directory as $08:C861.
08:C7C9  16  16   CLC
08:C7CA  16  16   ADC $000E
08:C7CD  16  16   TAY
08:C7CE  16  16   LDA $A15D,Y       ; Read the selected group's relative offset.
08:C7D1  16  16   TAY
08:C7D2  16  16   LDA $A15D,Y
08:C7D5  16  16   INY
08:C7D6  16  16   AND #$00FF
08:C7D9  16  16   STA $0000         ; Save the low count byte as a word.
08:C7DC  16  16   SEP #$20
08:C7DE   8  16   LDA $1F65
08:C7E1   8  16   STA $10           ; Capture the initial link-vector byte offset from $1F65 before appending the group.
08:C7E3   8  16   REP #$20
08:C7E5  16  16   LDA $A15D,Y       ; Row byte 0 is an allocator table offset, already scaled.
08:C7E8  16  16   INY
08:C7E9  16  16   AND #$00FF
08:C7EC  16  16   TAX
08:C7ED  16  16   JSL $00DA70       ; Call $00:DA70 with M16/X16. The observed $02 and $06 paths return M8/X16.
```

### 08:C7F1

Populate a new record and append its address.

```asm
; Source    M   X   Instruction       Interpretation
08:C7F1   8  16   BNE $08:C857      ; An unavailable slot enters group cleanup.
08:C7F3   8  16   LDA $1F65
08:C7F6   8  16   CMP #$40
08:C7F8   8  16   BCS $08:C857      ; The cursor must also be below $40 before activating the slot.
08:C7FA   8  16   INC $0000,X       ; Increment the activity byte.
08:C7FD   8  16   LDA $18
08:C7FF   8  16   STA $0018,X
08:C802   8  16   LDA $A15D,Y
08:C805   8  16   INY
08:C806   8  16   STA $000A,X       ; Row bytes 1 and 2 supply child ID and argument.
08:C809   8  16   LDA $A15D,Y
08:C80C   8  16   INY
08:C80D   8  16   STA $000B,X
08:C810   8  16   LDA $A15D,Y
08:C813   8  16   INY
08:C814   8  16   ORA $11
08:C816   8  16   STA $0011,X       ; Use the same parent attribute OR mask as the later refresh.
08:C819   8  16   LDA $A15D,Y
08:C81C   8  16   INY
08:C81D   8  16   STA $0012,X       ; Row byte 4 initializes child +$12. The refresh skips it.
08:C820   8  16   REP #$20
08:C822  16  16   LDA $A15D,Y
08:C825  16  16   INY
08:C826  16  16   INY
08:C827  16  16   CLC
08:C828  16  16   ADC $05
08:C82A  16  16   STA $0005,X       ; X and Y are relative to the linked role, the same calculation used by $08:C861.
08:C82D  16  16   LDA $A15D,Y
08:C830  16  16   INY
08:C831  16  16   INY
08:C832  16  16   CLC
08:C833  16  16   ADC $08
08:C835  16  16   STA $0008,X
08:C838  16  16   LDA $1F65
08:C83B  16  16   AND #$00FF
08:C83E  16  16   STA $0002
08:C841  16  16   INC $1F65         ; Advance the shared word cursor by two bytes.
08:C844  16  16   INC $1F65
08:C847  16  16   TXA
08:C848  16  16   LDX $0002
08:C84B  16  16   STA $7FBE00,X     ; Append the allocated slot base via long address $7F:BE00 plus the old cursor.
08:C84F  16  16   DEC $0000
08:C852  16  16   BNE $08:C7E5      ; The next iteration starts at row +9. Success and cleanup converge at PLB.
08:C854  16  16   PLB
08:C855  16  16   PLP               ; Restore caller P before the long return.
```

### 08:C856

Return after creation or cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:C856   8   8   RTL               ; Both outcomes return the saved P. Incoming carry is preserved.
```

### 08:C857

Clean up a partial group.

```asm
; Source    M   X   Instruction       Interpretation
08:C857   8  16   JSR $C8D1         ; Clear the slots appended since this linked role's start. The helper forces M8/X8.
```

### 08:C85A

Rewind the vector cursor.

```asm
; Source    M   X   Instruction       Interpretation
08:C85A   8   8   LDA $10
08:C85C   8   8   STA $1F65         ; Restore the low byte of $1F65 from +$10.
08:C85F   8   8   BRA $08:C854      ; Use the normal DBR and status epilogue.
```

### 08:C8D1

Release only the slot words for this partial group.

```asm
; Source    M   X   Instruction       Interpretation
08:C8D1   8  16   REP #$30
08:C8D3  16  16   LDA $10
08:C8D5  16  16   AND #$00FF
08:C8D8  16  16   STA $0002         ; Begin with the zero-extended +$10 offset.
08:C8DB  16  16   LDX $0002
08:C8DE  16  16   CPX $1F65
08:C8E1  16  16   BEQ $08:C8F3      ; Stop when the cursor equals the global end.
08:C8E3  16  16   LDA $7FBE00,X
08:C8E7  16  16   TAX
08:C8E8  16  16   STZ $0000,X       ; Clear each linked slot's activity and phase as one word. The vector entries themselves remain.
08:C8EB  16  16   INC $0002
08:C8EE  16  16   INC $0002
08:C8F1  16  16   BRA $08:C8DB      ; Loop in two-byte steps.
```

### 08:C8F3

Return from partial-group cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F3  16  16   SEP #$30          ; Normalize both widths.
08:C8F5   8   8   RTS
```

### 00:DA70

Allocation table dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; X is a program-bank word offset. The reviewed layouts use $02 and $06.
```

### 08:C705

The immediate follow-up uses a separate control stream.

```asm
; Source    M   X   Instruction       Interpretation
08:C705   8   8   PHP
08:C706   8   8   PHB               ; This routine saves DBR explicitly.
08:C707   8   8   REP #$30
08:C709  16  16   STZ $000E
08:C70C  16  16   STA $000E         ; A16 saves the new low selector and the high byte left by the prior coordinate sum.
08:C70F  16  16   LDA $10
08:C711  16  16   AND #$00FF
08:C714  16  16   STA $000C         ; Reload the role's +$10 vector start independently of the refresh cursor.
08:C717  16  16   LDA $16
08:C719  16  16   AND #$00FF
08:C71C  16  16   ASL A
08:C71D  16  16   TAX
08:C71E  16  16   LDA $0885DD,X     ; Select the bank $08 control directory by the same zero-extended +$16.
08:C722  16  16   STA $14
08:C724  16  16   SEP #$20
08:C726   8  16   LDA #$08
08:C728   8  16   PHA
08:C729   8  16   PLB
08:C72A   8  16   REP #$20
08:C72C  16  16   LDA $000E
08:C72F  16  16   AND #$00FF        ; Mask off the stale high byte before doubling the new selector.
08:C732  16  16   ASL A
08:C733  16  16   TAY
08:C734  16  16   LDA ($14),Y
08:C736  16  16   ADC $14
08:C738  16  16   STA $14           ; Record the resulting relative stream address at +$14.
08:C73A  16  16   SEP #$20
08:C73C   8  16   LDA ($14)
08:C73E   8  16   STA $13           ; Set the role's +$13 countdown.
08:C740   8  16   LDY #$0001
08:C743   8  16   LDA ($14),Y
08:C745   8  16   INY
08:C746   8  16   STA $0000         ; Use this header's child count in scratch $0000.
08:C749   8  16   STZ $0001
08:C74C   8  16   LDA ($14),Y
08:C74E   8  16   STA $19           ; Save the comparison byte at +$19.
08:C750   8  16   REP #$20
08:C752  16  16   INC $14
08:C754  16  16   INC $14
08:C756  16  16   INC $14
08:C758  16  16   LDX $000C
08:C75B  16  16   LDA $7FBE00,X     ; Fetch an existing child pointer through the same vector.
08:C75F  16  16   TAX
08:C760  16  16   SEP #$20
08:C762   8  16   LDA $19
08:C764   8  16   STA $0019,X       ; Propagate +$19 to the child.
08:C767   8  16   LDA ($14)
08:C769   8  16   STA $0010,X
08:C76C   8  16   LDY #$0001
08:C76F   8  16   LDA ($14),Y
08:C771   8  16   CMP #$FF
08:C773   8  16   BEQ $08:C778      ; Skip the +$17 write when the value is $FF.
08:C775   8  16   STA $0017,X
08:C778   8  16   INY
08:C779   8  16   LDA ($14),Y
08:C77B   8  16   CLC
08:C77C   8  16   ADC $12
08:C77E   8  16   STA $0012,X       ; Apply the role's +$12 adjustment.
08:C781   8  16   INY
08:C782   8  16   LDA ($14),Y
08:C784   8  16   STA $0011,X       ; Directly replace child +$11 on each visited record. The earlier position writes are untouched here.
08:C787   8  16   REP #$20
08:C789  16  16   INC $14
08:C78B  16  16   INC $14
08:C78D  16  16   INC $14
08:C78F  16  16   INC $14
08:C791  16  16   LDA ($14)
08:C793  16  16   INC $14
08:C795  16  16   INC $14
08:C797  16  16   STA $001A,X       ; Set child +$1A and +$1C from two words. Child rows in this service consume eight bytes.
08:C79A  16  16   LDA ($14)
08:C79C  16  16   INC $14
08:C79E  16  16   INC $14
08:C7A0  16  16   STA $001C,X
08:C7A3  16  16   INC $000C
08:C7A6  16  16   INC $000C
08:C7A9  16  16   DEC $0000
08:C7AC  16  16   BNE $08:C758      ; Continue according to this control step's count.
08:C7AE  16  16   PLB
08:C7AF  16  16   PLP               ; Restore P after restoring DBR.
```

### 08:C7B0

End of the follow-up service.

```asm
; Source    M   X   Instruction       Interpretation
08:C7B0   8   8   RTL               ; RTL returns to the action's RTS with M8/X8 and DBR $06.
```

### 08:C6DB

Subsequent calls advance the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DB   8   8   PHP
08:C6DC   8   8   PHB
08:C6DD   8   8   SEP #$20
08:C6DF   8   8   REP #$10
08:C6E1   8  16   DEC $13           ; Pre-decrement +$13 as a byte. Zero on entry wraps to $FF.
08:C6E3   8  16   BNE $08:C6D8      ; A nonzero result uses the common status restore at $08:C6D8.
08:C6E5   8  16   LDA #$08
08:C6E7   8  16   PHA
08:C6E8   8  16   PLB
08:C6E9   8  16   LDA $10
08:C6EB   8  16   STA $000C
08:C6EE   8  16   STZ $000D
08:C6F1   8  16   LDA ($14)
08:C6F3   8  16   BNE $08:C73A      ; A nonzero next control byte jumps to the shared $08:C73A loader.
08:C6F5   8  16   REP #$21
08:C6F7  16  16   INC $14
08:C6F9  16  16   INC $14
08:C6FB  16  16   LDA ($14)
08:C6FD  16  16   BEQ $08:C6D8      ; A zero relative link returns. Otherwise apply it and enter the loader.
08:C6FF  16  16   ADC $14
08:C701  16  16   STA $14
08:C703  16  16   BRA $08:C73A
```

### 08:C8F6

Apply the role's displacement to the same child list.

```asm
; Source    M   X   Instruction       Interpretation
08:C8F6   8   8   PHP
08:C8F7   8   8   REP #$30
08:C8F9  16  16   AND #$00FF        ; Here A supplies a count directly, unlike the layout selector at $08:C861.
08:C8FC  16  16   STA $0000
08:C8FF  16  16   LDA $10
08:C901  16  16   AND #$00FF
08:C904  16  16   TAX
08:C905  16  16   LDA $7FBE00,X     ; Read a slot address starting at the role's vector offset.
08:C909  16  16   TAY
08:C90A  16  16   LDA $05
08:C90C  16  16   SEC
08:C90D  16  16   SBC $22           ; Compute current role X minus its saved previous X.
08:C90F  16  16   CLC
08:C910  16  16   ADC $0005,Y
08:C913  16  16   STA $0005,Y       ; Add the delta to the child's current X.
08:C916  16  16   LDA $08
08:C918  16  16   SEC
08:C919  16  16   SBC $24
08:C91B  16  16   CLC
08:C91C  16  16   ADC $0008,Y
08:C91F  16  16   STA $0008,Y       ; Do the same for Y.
08:C922  16  16   INX
08:C923  16  16   INX
08:C924  16  16   DEC $0000
08:C927  16  16   BNE $08:C905      ; Advance two bytes per link and continue to zero.
08:C929  16  16   PLP               ; Restore the incoming P before RTL.
```

### 08:C92A

Return to the type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
08:C92A   8   8   RTL               ; The role's jump into $08:C8F6 is a tail transfer.
```

### 07:A2D3

Begin a command.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D3   8   8   STA $02           ; Install the low seven command bits as the action offset.
07:A2D5   8   8   STZ $03           ; Clear the nested step so that an initial layout can run.
07:A2D7   8   8   RTS
```

### 07:A2D8

Follow the owner's position change after action processing.

```asm
; Source    M   X   Instruction       Interpretation
07:A2D8   8   8   PHP
07:A2D9   8   8   REP #$30
07:A2DB  16  16   LDX $0C           ; Read the owner's WRAM base from role +$0C.
07:A2DD  16  16   LDA $0005,X
07:A2E0  16  16   SEC
07:A2E1  16  16   SBC $0022,X
07:A2E4  16  16   CLC
07:A2E5  16  16   ADC $05
07:A2E7  16  16   STA $05           ; Add owner X minus its previous X to role X.
07:A2E9  16  16   LDA $0008,X
07:A2EC  16  16   SEC
07:A2ED  16  16   SBC $0024,X
07:A2F0  16  16   CLC
07:A2F1  16  16   ADC $08
07:A2F3  16  16   STA $08           ; Update role Y by the same rule before child displacement.
07:A2F5  16  16   PLP               ; Restore byte widths.
```

### 07:A2F6

Return from parent follow.

```asm
; Source    M   X   Instruction       Interpretation
07:A2F6   8   8   RTS               ; The role can now propagate its position delta.
```

### 07:9329

Type 3 actor $0E role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9329   8   8   LDX $0B
07:932B   8   8   JMP ($932E,X)     ; The seven role words use the even byte in +$0B. The static marker starts the owner, which creates linked roles.
```

### 80:D221

Active type 3 ID lookup.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; In M8/X8, $0E doubles to $1C, selecting $FBAA in PB $00, mirrored here at $80.
```

### 80:FCA4

CF-0 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA4   8   8   JSL $079329       ; Call bank $07 with D at the selected record.
80:FCA8   8   8   RTS               ; The five refreshing roles return via RTL to this short return.
```

### 07:9A73

Initialize role $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9A73   8   8   LDA #$02
07:9A75   8   8   STA $01
07:9A77   8   8   STZ $12
07:9A79   8   8   STZ $16           ; Select first-level directory zero.
07:9A7B   8   8   LDA #$00
07:9A7D   8   8   JML $08C7B1       ; Construct layout 0 with 4 links and return via the group helper.
```

### 07:9A8C

Active role $02 command path.

```asm
; Source    M   X   Instruction       Interpretation
07:9A8C   8   8   LDA $1F56         ; Bit 7 requests a new action. Consume that bit after resetting the step.
07:9A8F   8   8   BPL $07:9A9B
07:9A91   8   8   AND #$7F
07:9A93   8   8   JSR $A2D3
07:9A96   8   8   LDA #$80
07:9A98   8   8   TRB $1F56
07:9A9B   8   8   LDX $02
07:9A9D   8   8   JSR ($9AAE,X)     ; Dispatch with +$02 as an even byte offset.
07:9AA0   8   8   LDA $1F5B
07:9AA3   8   8   BMI $07:9AA8
07:9AA5   8   8   JSR $A2D8         ; Follow the owner unless $1F5B bit 7 is set.
07:9AA8   8   8   LDA #$04
07:9AAA   8   8   JML $08C8F6       ; Propagate role motion to 4 children after the action.
```

### 07:9B98

Initialize role $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9B98   8   8   LDA #$02
07:9B9A   8   8   STA $01
07:9B9C   8   8   LDA #$04
07:9B9E   8   8   STA $12
07:9BA0   8   8   STZ $16           ; Select first-level directory zero.
07:9BA2   8   8   LDA #$01
07:9BA4   8   8   JML $08C7B1       ; Construct layout 1 with 4 links and return via the group helper.
```

### 07:9BB3

Active role $04 command path.

```asm
; Source    M   X   Instruction       Interpretation
07:9BB3   8   8   LDA $1F57         ; Bit 7 requests a new action. Consume that bit after resetting the step.
07:9BB6   8   8   BPL $07:9BC2
07:9BB8   8   8   AND #$7F
07:9BBA   8   8   JSR $A2D3
07:9BBD   8   8   LDA #$80
07:9BBF   8   8   TRB $1F57
07:9BC2   8   8   LDX $02
07:9BC4   8   8   JSR ($9BD5,X)     ; Dispatch with +$02 as an even byte offset.
07:9BC7   8   8   LDA $1F5B
07:9BCA   8   8   BMI $07:9BCF
07:9BCC   8   8   JSR $A2D8         ; Follow the owner unless $1F5B bit 7 is set.
07:9BCF   8   8   LDA #$04
07:9BD1   8   8   JML $08C8F6       ; Propagate role motion to 4 children after the action.
```

### 07:9CC0

Initialize role $06.

```asm
; Source    M   X   Instruction       Interpretation
07:9CC0   8   8   LDA #$02
07:9CC2   8   8   STA $01
07:9CC4   8   8   STZ $12
07:9CC6   8   8   STZ $16           ; Select first-level directory zero.
07:9CC8   8   8   LDA #$02
07:9CCA   8   8   JML $08C7B1       ; Construct layout 2 with 5 links and return via the group helper.
```

### 07:9CD9

Active role $06 command path.

```asm
; Source    M   X   Instruction       Interpretation
07:9CD9   8   8   LDA $1F54         ; Bit 7 requests a new action. Consume that bit after resetting the step.
07:9CDC   8   8   BPL $07:9CE8
07:9CDE   8   8   AND #$7F
07:9CE0   8   8   JSR $A2D3
07:9CE3   8   8   LDA #$80
07:9CE5   8   8   TRB $1F54
07:9CE8   8   8   LDX $02
07:9CEA   8   8   JSR ($9CF6,X)     ; Dispatch with +$02 as an even byte offset.
07:9CED   8   8   JSR $A2D8         ; Apply the owner's delta.
07:9CF0   8   8   LDA #$05
07:9CF2   8   8   JML $08C8F6       ; Propagate role motion to 5 children after the action.
```

### 07:9E0C

Initialize role $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9E0C   8   8   LDA #$02
07:9E0E   8   8   STA $01
07:9E10   8   8   LDA #$04
07:9E12   8   8   STA $12
07:9E14   8   8   STZ $16           ; Select first-level directory zero.
07:9E16   8   8   LDA #$03
07:9E18   8   8   JML $08C7B1       ; Construct layout 3 with 5 links and return via the group helper.
```

### 07:9E27

Active role $08 command path.

```asm
; Source    M   X   Instruction       Interpretation
07:9E27   8   8   LDA $1F55         ; Bit 7 requests a new action. Consume that bit after resetting the step.
07:9E2A   8   8   BPL $07:9E36
07:9E2C   8   8   AND #$7F
07:9E2E   8   8   JSR $A2D3
07:9E31   8   8   LDA #$80
07:9E33   8   8   TRB $1F55
07:9E36   8   8   LDX $02
07:9E38   8   8   JSR ($9E44,X)     ; Dispatch with +$02 as an even byte offset.
07:9E3B   8   8   JSR $A2D8         ; Apply the owner's delta.
07:9E3E   8   8   LDA #$05
07:9E40   8   8   JML $08C8F6       ; Propagate role motion to 5 children after the action.
```

### 07:A219

Initialize role $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:A219   8   8   LDA #$02
07:A21B   8   8   STA $01
07:A21D   8   8   LDA #$04
07:A21F   8   8   STA $12
07:A221   8   8   STZ $16           ; Select first-level directory zero.
07:A223   8   8   LDA #$04
07:A225   8   8   JML $08C7B1       ; Construct layout 4 with 2 links and return via the group helper.
```

### 07:A234

Active role $0C command path.

```asm
; Source    M   X   Instruction       Interpretation
07:A234   8   8   LDA $1F59         ; Bit 7 requests a new action. Consume that bit after resetting the step.
07:A237   8   8   BPL $07:A243
07:A239   8   8   AND #$7F
07:A23B   8   8   JSR $A2D3
07:A23E   8   8   LDA #$80
07:A240   8   8   TRB $1F59
07:A243   8   8   LDX $02
07:A245   8   8   JSR ($A251,X)     ; Dispatch with +$02 as an even byte offset.
07:A248   8   8   JSR $A2D8         ; Apply the owner's delta.
07:A24B   8   8   LDA #$02
07:A24D   8   8   JML $08C8F6       ; Propagate role motion to 2 children after the action.
```

### 07:9ADD

Example completion test for role $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9ADD   8   8   JSL $08C6DB       ; Advance the countdown.
07:9AE1   8   8   LDA $13
07:9AE3   8   8   CMP $19
07:9AE5   8   8   BNE $07:9AF3      ; Wait until +$13 equals +$19.
07:9AE7   8   8   STZ $02           ; Clear the action, step and command.
07:9AE9   8   8   STZ $03
07:9AEB   8   8   STZ $1F56
07:9AEE   8   8   LDA #$04
07:9AF0   8   8   TSB $1F53         ; Set bit 2 in $1F53.
07:9AF3   8   8   RTS
```

### 07:9ED7

Alternate role $08 completion test.

```asm
; Source    M   X   Instruction       Interpretation
07:9ED7   8   8   JSL $08C6DB       ; Advance the same countdown.
07:9EDB   8   8   LDA $19
07:9EDD   8   8   AND #$0F          ; Only use the low nibble of +$19 for this comparison.
07:9EDF   8   8   CMP $13
07:9EE1   8   8   BNE $07:9EEF      ; Wait for a match before clearing the action and setting mask $02 at $1F53.
07:9EE3   8   8   STZ $02
07:9EE5   8   8   STZ $03
07:9EE7   8   8   STZ $1F55
07:9EEA   8   8   LDA #$02
07:9EEC   8   8   TSB $1F53
07:9EEF   8   8   RTS
```

### 07:9E71

Full-byte role $08 completion test.

```asm
; Source    M   X   Instruction       Interpretation
07:9E71   8   8   JSL $08C6DB
07:9E75   8   8   LDA $19
07:9E77   8   8   CMP $13           ; Compare all eight bits of +$19 with the countdown.
07:9E79   8   8   BNE $07:9E87
07:9E7B   8   8   STZ $02
07:9E7D   8   8   STZ $03
07:9E7F   8   8   STZ $1F55
07:9E82   8   8   LDA #$02
07:9E84   8   8   TSB $1F53         ; Both comparisons acknowledge the same role bit.
07:9E87   8   8   RTS
```

### 07:9C04

Role $04 completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9C04   8   8   JSL $08C6DB
07:9C08   8   8   LDA $13
07:9C0A   8   8   CMP $19
07:9C0C   8   8   BNE $07:9C1A      ; Keep waiting until the countdown reaches +$19.
07:9C0E   8   8   STZ $02
07:9C10   8   8   STZ $03
07:9C12   8   8   STZ $1F57
07:9C15   8   8   LDA #$08
07:9C17   8   8   TSB $1F53         ; Set acknowledgment mask $08.
07:9C1A   8   8   RTS
```

### 07:9D23

Role $06 completion.

```asm
; Source    M   X   Instruction       Interpretation
07:9D23   8   8   JSL $08C6DB
07:9D27   8   8   LDA $19
07:9D29   8   8   CMP $13
07:9D2B   8   8   BNE $07:9D39      ; Compare the full +$19 byte with the countdown.
07:9D2D   8   8   STZ $02
07:9D2F   8   8   STZ $03
07:9D31   8   8   STZ $1F54
07:9D34   8   8   LDA #$01
07:9D36   8   8   TSB $1F53         ; Set acknowledgment mask $01.
07:9D39   8   8   RTS
```

### 07:A285

Role $0C completion.

```asm
; Source    M   X   Instruction       Interpretation
07:A285   8   8   JSL $08C6DB
07:A289   8   8   LDA $13
07:A28B   8   8   CMP $19
07:A28D   8   8   BNE $07:A29B      ; Keep waiting while the countdown differs from +$19.
07:A28F   8   8   STZ $02
07:A291   8   8   STZ $03
07:A293   8   8   STZ $1F59
07:A296   8   8   LDA #$20
07:A298   8   8   TSB $1F53         ; Set acknowledgment mask $20.
07:A29B   8   8   RTS
```

### 08:C6D8

Early return from countdown processing.

```asm
; Source    M   X   Instruction       Interpretation
08:C6D8   8  16   PLB               ; The nonzero countdown arrives M8/X16 and a zero relative link arrives M16/X16. Restore the saved DBR and P.
08:C6D9   8  16   PLP
```

### 08:C6DA

Return from the countdown check.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The command handlers resume in M8/X8.
```

### 07:9AF4

Role $02 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9AF4   8   8   LDX $03
07:9AF6   8   8   JMP ($9AF9,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9B22

Role $02 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9B22   8   8   LDX $03
07:9B24   8   8   JMP ($9B27,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9B6A

Role $02 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9B6A   8   8   LDX $03
07:9B6C   8   8   JMP ($9B6F,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9B3C

Role $02 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9B3C   8   8   LDX $03
07:9B3E   8   8   JMP ($9B41,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9AC3

Role $02 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9AC3   8   8   LDX $03
07:9AC5   8   8   JMP ($9AC8,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9C1B

Role $04 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9C1B   8   8   LDX $03
07:9C1D   8   8   JMP ($9C20,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9C49

Role $04 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9C49   8   8   LDX $03
07:9C4B   8   8   JMP ($9C4E,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9C91

Role $04 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9C91   8   8   LDX $03
07:9C93   8   8   JMP ($9C96,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9C63

Role $04 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9C63   8   8   LDX $03
07:9C65   8   8   JMP ($9C68,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9BEA

Role $04 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9BEA   8   8   LDX $03
07:9BEC   8   8   JMP ($9BEF,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9DC4

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9DC4   8   8   LDX $03
07:9DC6   8   8   JMP ($9DC9,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9D3A

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9D3A   8   8   LDX $03
07:9D3C   8   8   JMP ($9D3F,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9DDE

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9DDE   8   8   LDX $03
07:9DE0   8   8   JMP ($9DE3,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9DAA

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9DAA   8   8   LDX $03
07:9DAC   8   8   JMP ($9DAF,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9D90

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9D90   8   8   LDX $03
07:9D92   8   8   JMP ($9D95,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9D76

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9D76   8   8   LDX $03
07:9D78   8   8   JMP ($9D7B,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9D54

Role $06 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9D54   8   8   LDX $03
07:9D56   8   8   JMP ($9D59,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9F0A

Role $08 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9F0A   8   8   LDX $03
07:9F0C   8   8   JMP ($9F0F,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9E88

Role $08 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9E88   8   8   LDX $03
07:9E8A   8   8   JMP ($9E8D,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9F24

Role $08 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9F24   8   8   LDX $03
07:9F26   8   8   JMP ($9F29,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9EF0

Role $08 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF0   8   8   LDX $03
07:9EF2   8   8   JMP ($9EF5,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9EA2

Role $08 step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9EA2   8   8   LDX $03
07:9EA4   8   8   JMP ($9EA7,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:A2B0

Role $0C step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B0   8   8   LDX $03
07:A2B2   8   8   JMP ($A2B5,X)     ; Index by +$03. Offset zero refreshes the layout, 2 advances the control step.
```

### 07:9ACC

Role $02, action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:9ACC   8   8   LDA #$02
07:9ACE   8   8   STA $03
07:9AD0   8   8   LDA #$05
07:9AD2   8   8   JSL $08C861       ; Selector 5 refreshes 4 existing slots.
07:9AD6   8   8   LDA #$18
07:9AD8   8   8   JSL $08C705       ; Load follow-up $18. Position writes remain in place.
07:9ADC   8   8   RTS
```

### 07:9AFD

Role $02, action $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9AFD   8   8   LDA #$02
07:9AFF   8   8   STA $03
07:9B01   8   8   LDA #$00
07:9B03   8   8   JSL $08C861       ; Selector 0 refreshes 4 existing slots.
07:9B07   8   8   LDA #$00
07:9B09   8   8   JSL $08C705       ; Load follow-up $00. Position writes remain in place.
07:9B0D   8   8   RTS
```

### 07:9B2B

Role $02, action $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9B2B   8   8   LDA #$02
07:9B2D   8   8   STA $03
07:9B2F   8   8   LDA #$00
07:9B31   8   8   JSL $08C861       ; Selector 0 refreshes 4 existing slots.
07:9B35   8   8   LDA #$02
07:9B37   8   8   JSL $08C705       ; Load follow-up $02. Position writes remain in place.
07:9B3B   8   8   RTS
```

### 07:9B45

Role $02, action $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:9B45   8   8   LDA #$02
07:9B47   8   8   STA $03
07:9B49   8   8   LDA #$01
07:9B4B   8   8   JSL $08C861       ; Selector 1 refreshes 4 existing slots.
07:9B4F   8   8   LDA #$06
07:9B51   8   8   JSL $08C705       ; Load follow-up $06. Position writes remain in place.
07:9B55   8   8   RTS
```

### 07:9B73

Role $02, action $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9B73   8   8   LDA #$02
07:9B75   8   8   STA $03
07:9B77   8   8   LDA #$00
07:9B79   8   8   JSL $08C861       ; Selector 0 refreshes 4 existing slots.
07:9B7D   8   8   LDA #$0A
07:9B7F   8   8   JSL $08C705       ; Load follow-up $0A. Position writes remain in place.
07:9B83   8   8   RTS
```

### 07:9BF3

Role $04, action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:9BF3   8   8   LDA #$02
07:9BF5   8   8   STA $03
07:9BF7   8   8   LDA #$01
07:9BF9   8   8   JSL $08C861       ; Selector 1 refreshes 4 existing slots.
07:9BFD   8   8   LDA #$17
07:9BFF   8   8   JSL $08C705       ; Load follow-up $17. Position writes remain in place.
07:9C03   8   8   RTS
```

### 07:9C24

Role $04, action $02.

```asm
; Source    M   X   Instruction       Interpretation
07:9C24   8   8   LDA #$02
07:9C26   8   8   STA $03
07:9C28   8   8   LDA #$01
07:9C2A   8   8   JSL $08C861       ; Selector 1 refreshes 4 existing slots.
07:9C2E   8   8   LDA #$01
07:9C30   8   8   JSL $08C705       ; Load follow-up $01. Position writes remain in place.
07:9C34   8   8   RTS
```

### 07:9C52

Role $04, action $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9C52   8   8   LDA #$02
07:9C54   8   8   STA $03
07:9C56   8   8   LDA #$01
07:9C58   8   8   JSL $08C861       ; Selector 1 refreshes 4 existing slots.
07:9C5C   8   8   LDA #$03
07:9C5E   8   8   JSL $08C705       ; Load follow-up $03. Position writes remain in place.
07:9C62   8   8   RTS
```

### 07:9C6C

Role $04, action $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:9C6C   8   8   LDA #$02
07:9C6E   8   8   STA $03
07:9C70   8   8   LDA #$00
07:9C72   8   8   JSL $08C861       ; Selector 0 refreshes 4 existing slots.
07:9C76   8   8   LDA #$07
07:9C78   8   8   JSL $08C705       ; Load follow-up $07. Position writes remain in place.
07:9C7C   8   8   RTS
```

### 07:9C9A

Role $04, action $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9C9A   8   8   LDA #$02
07:9C9C   8   8   STA $03
07:9C9E   8   8   LDA #$01
07:9CA0   8   8   JSL $08C861       ; Selector 1 refreshes 4 existing slots.
07:9CA4   8   8   LDA #$09
07:9CA6   8   8   JSL $08C705       ; Load follow-up $09. Position writes remain in place.
07:9CAA   8   8   RTS
```

### 07:9D43

Role $06, action $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9D43   8   8   LDA #$02
07:9D45   8   8   STA $03
07:9D47   8   8   LDA #$02
07:9D49   8   8   JSL $08C861       ; Selector 2 refreshes 5 existing slots.
07:9D4D   8   8   LDA #$24
07:9D4F   8   8   JSL $08C705       ; Load follow-up $24. Position writes remain in place.
07:9D53   8   8   RTS
```

### 07:9D5D

Role $06, action $14 or $16.

```asm
; Source    M   X   Instruction       Interpretation
07:9D5D   8   8   LDA #$02
07:9D5F   8   8   STA $03
07:9D61   8   8   LDA #$02
07:9D63   8   8   JSL $08C861       ; Selector 2 refreshes 5 existing slots.
07:9D67   8   8   LDA #$1C
07:9D69   8   8   LDX $02
07:9D6B   8   8   CPX #$14
07:9D6D   8   8   BEQ $07:9D71      ; Action $14 uses $1C. The other action uses $1E.
07:9D6F   8   8   LDA #$1E
07:9D71   8   8   JSL $08C705       ; Run the selected follow-up on the same vector.
07:9D75   8   8   RTS
```

### 07:9D7F

Role $06, action $12.

```asm
; Source    M   X   Instruction       Interpretation
07:9D7F   8   8   LDA #$02
07:9D81   8   8   STA $03
07:9D83   8   8   LDA #$02
07:9D85   8   8   JSL $08C861       ; Selector 2 refreshes 5 existing slots.
07:9D89   8   8   LDA #$1B
07:9D8B   8   8   JSL $08C705       ; Load follow-up $1B. Position writes remain in place.
07:9D8F   8   8   RTS
```

### 07:9D99

Role $06, action $10.

```asm
; Source    M   X   Instruction       Interpretation
07:9D99   8   8   LDA #$02
07:9D9B   8   8   STA $03
07:9D9D   8   8   LDA #$07
07:9D9F   8   8   JSL $08C861       ; Selector 7 refreshes 5 existing slots.
07:9DA3   8   8   LDA #$19
07:9DA5   8   8   JSL $08C705       ; Load follow-up $19. Position writes remain in place.
07:9DA9   8   8   RTS
```

### 07:9DB3

Role $06, action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:9DB3   8   8   LDA #$02
07:9DB5   8   8   STA $03
07:9DB7   8   8   LDA #$07
07:9DB9   8   8   JSL $08C861       ; Selector 7 refreshes 5 existing slots.
07:9DBD   8   8   LDA #$14
07:9DBF   8   8   JSL $08C705       ; Load follow-up $14. Position writes remain in place.
07:9DC3   8   8   RTS
```

### 07:9DCD

Role $06, action $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9DCD   8   8   LDA #$02
07:9DCF   8   8   STA $03
07:9DD1   8   8   LDA #$02
07:9DD3   8   8   JSL $08C861       ; Selector 2 refreshes 5 existing slots.
07:9DD7   8   8   LDA #$0D
07:9DD9   8   8   JSL $08C705       ; Load follow-up $0D. Position writes remain in place.
07:9DDD   8   8   RTS
```

### 07:9DE7

Role $06, action $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:9DE7   8   8   LDA #$02
07:9DE9   8   8   STA $03
07:9DEB   8   8   LDA #$06
07:9DED   8   8   JSL $08C861       ; Selector 6 refreshes 5 existing slots.
07:9DF1   8   8   LDA #$0F
07:9DF3   8   8   JSL $08C705       ; Load follow-up $0F. Position writes remain in place.
07:9DF7   8   8   RTS
```

### 07:9E91

Role $08, action $08.

```asm
; Source    M   X   Instruction       Interpretation
07:9E91   8   8   LDA #$02
07:9E93   8   8   STA $03
07:9E95   8   8   LDA #$03
07:9E97   8   8   JSL $08C861       ; Selector 3 refreshes 5 existing slots.
07:9E9B   8   8   LDA #$22
07:9E9D   8   8   JSL $08C705       ; Load follow-up $22. Position writes remain in place.
07:9EA1   8   8   RTS
```

### 07:9EAB

Role $08, action $14 or $16.

```asm
; Source    M   X   Instruction       Interpretation
07:9EAB   8   8   LDA #$02
07:9EAD   8   8   STA $03
07:9EAF   8   8   LDA #$03
07:9EB1   8   8   JSL $08C861       ; Selector 3 refreshes 5 existing slots.
07:9EB5   8   8   LDA #$1D
07:9EB7   8   8   LDX $02
07:9EB9   8   8   CPX #$14
07:9EBB   8   8   BEQ $07:9EBF      ; Action $14 uses $1D. The other action uses $1F.
07:9EBD   8   8   LDA #$1F
07:9EBF   8   8   JSL $08C705       ; Run the selected follow-up on the same vector.
07:9EC3   8   8   RTS
```

### 07:9EC4

Role $08, action $10.

```asm
; Source    M   X   Instruction       Interpretation
07:9EC4   8   8   LDX $03
07:9EC6   8   8   BNE $07:9ED7      ; Only the zero latch reaches this pair of calls.
07:9EC8   8   8   INC $03
07:9ECA   8   8   LDA #$06
07:9ECC   8   8   JSL $08C861       ; Selector 6 refreshes 5 existing slots.
07:9ED0   8   8   LDA #$1A
07:9ED2   8   8   JSL $08C705       ; Load follow-up $1A. Position writes remain in place.
07:9ED6   8   8   RTS
```

### 07:9EF9

Role $08, action $0C.

```asm
; Source    M   X   Instruction       Interpretation
07:9EF9   8   8   LDA #$02
07:9EFB   8   8   STA $03
07:9EFD   8   8   LDA #$06
07:9EFF   8   8   JSL $08C861       ; Selector 6 refreshes 5 existing slots.
07:9F03   8   8   LDA #$15
07:9F05   8   8   JSL $08C705       ; Load follow-up $15. Position writes remain in place.
07:9F09   8   8   RTS
```

### 07:9F13

Role $08, action $04.

```asm
; Source    M   X   Instruction       Interpretation
07:9F13   8   8   LDA #$02
07:9F15   8   8   STA $03
07:9F17   8   8   LDA #$03
07:9F19   8   8   JSL $08C861       ; Selector 3 refreshes 5 existing slots.
07:9F1D   8   8   LDA #$0E
07:9F1F   8   8   JSL $08C705       ; Load follow-up $0E. Position writes remain in place.
07:9F23   8   8   RTS
```

### 07:9F2D

Role $08, action $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:9F2D   8   8   LDA #$02
07:9F2F   8   8   STA $03
07:9F31   8   8   LDA #$07
07:9F33   8   8   JSL $08C861       ; Selector 7 refreshes 5 existing slots.
07:9F37   8   8   LDA #$12
07:9F39   8   8   JSL $08C705       ; Load follow-up $12. Position writes remain in place.
07:9F3D   8   8   RTS
```

### 07:A26A

Role $0C, action $14 or $16.

```asm
; Source    M   X   Instruction       Interpretation
07:A26A   8   8   LDX $03
07:A26C   8   8   BNE $07:A285      ; Only the zero latch reaches this pair of calls.
07:A26E   8   8   INC $03
07:A270   8   8   LDA #$04
07:A272   8   8   JSL $08C861       ; Selector 4 refreshes 2 existing slots.
07:A276   8   8   LDA #$20
07:A278   8   8   LDX $02
07:A27A   8   8   CPX #$14
07:A27C   8   8   BEQ $07:A280      ; Action $14 uses $20. The other action uses $21.
07:A27E   8   8   LDA #$21
07:A280   8   8   JSL $08C705       ; Run the selected follow-up on the same vector.
07:A284   8   8   RTS
```

### 07:A2B9

Role $0C, action $04.

```asm
; Source    M   X   Instruction       Interpretation
07:A2B9   8   8   LDA #$02
07:A2BB   8   8   STA $03
07:A2BD   8   8   LDA #$04
07:A2BF   8   8   JSL $08C861       ; Selector 4 refreshes 2 existing slots.
07:A2C3   8   8   LDA #$13
07:A2C5   8   8   JSL $08C705       ; Load follow-up $13. Position writes remain in place.
07:A2C9   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `EnemyExtractor/Data/catalog.json`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X2/Module.cs`

## Open questions

- All observations are static. Matching row counts do not establish successful allocation, valid live slot addresses, action reachability or exact update timing. No host gameplay or emulation was tested.
- Only control flow and record structure are covered. The follow-up service reads its own count. Its script contents, visible output and child-specific later movement were not analyzed.
- The fixed bank on exit assumes the normal $06 data bank convention. Scratch addresses and child slots must be distinct. The reviewed groups all have positive counts, and the service has no empty-group guard.
