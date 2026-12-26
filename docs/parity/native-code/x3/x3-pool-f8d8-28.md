# X3 — Pool $F8D8 ID $28 return, timed hazards and restraint

Eight records at $1318 use the $F8D8 directory. ID $28 is created dynamically. An even mode byte at +$37 chooses the behavior independently of +$01. The parent produces a returning object or one of three timed controllers. The $06 controller itself allocates up to four mode $08 children on each of two countdown boundaries. These children start active, bypassing a setup table that has no $08 entry. A grounded child can retain two player coordinates and release them when the input or timeout condition succeeds. The only type 3 ID $5B placement is stage $0B, index 40 decimal, parameter zero, X $0AC0 and Y $0780. Its controller at $08:91F2 has the creation paths and publishes the abort state. The $28 pool has no direct placement family.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ID $28 direct page, stride $40 | +$00 | 1 | Claimed by incrementing a free header. Setup modes through six also set bit 6. Mode eight starts active, skipping that bit set. | `08:9987`, `08:9A00`, `08:B1F0`, `08:B251`, `08:B5A8`, `80:DC61` |
| ID $28 direct page, stride $40 | +$01 | 1 | Primary state. Zero initializes, two runs, four releases. Offsets six, eight and ten also route to active processing. | `08:B199`, `08:B1FE`, `08:B261`, `08:B5B2`, `08:B513` |
| ID $28 direct page, stride $40 | +$02 | 1 | Timed mode substate, distinct from the mode itself. Mode two uses a nonzero test. Modes four, six and eight use byte displacements. | `08:B2F1`, `08:B2F9`, `08:B33A`, `08:B3CD`, `08:B43A` |
| ID $28 direct page, stride $40 | +$03 | 1 | Flight substate. Zero is outward and two is the return phase. | `08:B280`, `08:B2B4` |
| ID $28 direct page, stride $40 | +$04 | 3 | Horizontal position, fraction first. Producers set only the integer at +$05. | `08:99B4`, `08:B241`, `08:B5D7`, `02:D791`, `02:D795`, `02:D7A2` |
| ID $28 direct page, stride $40 | +$07 | 3 | Vertical position, fraction first. Setup six and ground contact override the low integer byte alone. | `08:99BD`, `08:B246`, `08:B221`, `08:B4A3`, `02:D7AB`, `02:D7BE` |
| ID $28 direct page, stride $40 | +$0A | 1 | Pool ID $28 at all three claim sites. | `08:998C`, `08:9A05`, `08:B5AD`, `80:DCB9` |
| ID $28 direct page, stride $40 | +$0B | 1 | Column index in modes two through six. Mode eight receives one of the four descending velocity indices. | `08:9A17`, `08:B230`, `08:B238`, `08:B5D0`, `08:B451` |
| ID $28 direct page, stride $40 | +$0E | 1 | Submission flags masked before dispatch, refreshed at different points relative to contact by each mode. | `80:DCB7`, `80:DC8E`, `02:D939`, `04:CB3A` |
| ID $28 direct page, stride $40 | +$0F | 1 | Sign marks an interval boundary. Mode four also uses the low nibble directly for a descriptor lookup. | `08:B302`, `08:B33F`, `08:B373`, `08:B39A`, `08:B41F`, `08:B50D` |
| ID $28 direct page, stride $40 | +$11 | 1 | Child orientation and attributes. Flight heading uses bit 6. | `08:99A3`, `08:9A1C`, `08:B1C8`, `08:B5CB` |
| ID $28 direct page, stride $40 | +$12 | 1 | Submission selector six for flight, two for the timed modes, four for a mode-eight child. | `08:B1F4`, `08:B255`, `08:B5B7` |
| ID $28 direct page, stride $40 | +$16 | 1 | Directory copied from the owner in flight. Timed modes add one, and spawned children copy that result. | `08:9996`, `08:9A10`, `08:B5C6` |
| ID $28 direct page, stride $40 | +$18 | 1 | Copied from the parent or set to $70 by the shared timed initializer. | `08:9991`, `08:9A0A`, `08:B5C1` |
| ID $28 direct page, stride $40 | +$1A | 2 | Signed horizontal step. Mode eight sets the high byte by index and the low byte from the shared random draw. | `08:B1E4`, `08:B456`, `08:B463`, `08:B48A`, `08:B578`, `02:D793` |
| ID $28 direct page, stride $40 | +$1C | 2 | Signed upward step subtracted from Y during integration. | `08:B1EA`, `08:B45B`, `08:B465`, `02:D707`, `02:D7A9` |
| ID $28 direct page, stride $40 | +$1E | 2 | Unsigned vertical and horizontal deceleration bytes, in that order. Mode eight writes only the first. | `08:B469`, `02:D6FC`, `02:D70A` |
| ID $28 direct page, stride $40 | +$20 | 2 | Hitbox word. A timed mode may replace it by a table value. Child contact changes it from $F05A to $F064. | `08:B1DE`, `08:B24B`, `08:B34B`, `08:B3EE`, `08:B5E6`, `08:B498`, `08:B49C` |
| ID $28 direct page, stride $40 | +$22 | 4 | Prior integer coordinates copied on the ordinary pass. | `80:DCAD`, `80:DCB1` |
| ID $28 direct page, stride $40 | +$26 | 1 | Contact amount cleared when the child lands. Its overlap can still return a nonzero result. | `08:B1F8`, `08:B20D`, `08:B471`, `08:B4AF`, `04:CD6E` |
| ID $28 direct page, stride $40 | +$27 | 1 | Receiver or contact gate initialized to eight, four or two according to mode. | `08:B1FA`, `08:B20F`, `08:B219`, `08:B227`, `08:B473`, `04:CB33` |
| ID $28 direct page, stride $40 | +$28 | 1 | Allocator initializes this byte to three before returning success. | `02:D8FC` |
| ID $28 direct page, stride $40 | +$2B | 1 | Terrain contact. Any nonzero value redirects outward flight. In mode eight mask $03 stops horizontal motion and $04 starts the grounded interval. | `08:B2A1`, `08:B484`, `08:B486`, `08:B48E` |
| ID $28 direct page, stride $40 | +$36 | 1 | Zero-based wrapping outbound timer, saved column value in modes two and six, or a latch in mode four. | `08:B200`, `08:B295`, `08:B22E`, `08:B366`, `08:B377`, `08:B3AB`, `08:B425` |
| ID $28 direct page, stride $40 | +$37 | 1 | Even behavior selector. Only the active table has an entry for eight. | `08:9999`, `08:99D4`, `08:99E7`, `08:99F9`, `08:B5BC`, `08:B1AA`, `08:B264` |
| ID $28 direct page, stride $40 | +$38 | 2 | Direct-page address of the producing actor for modes zero through six. The return path reads the linked coordinates and sets bit 7 in its +$36. | `08:99C1`, `08:9A22`, `08:B551`, `08:B2D0`, `08:B2DD` |
| ID $28 direct page, stride $40 | +$3A | 1 | Flight countdown, timed-mode delay, or the 180-call grounded lifetime. The lifetime continues through restraint. | `08:B1C4`, `08:B259`, `08:B2B7`, `08:B35A`, `08:B4A7`, `08:B4BE`, `08:B4F1` |
| ID $28 direct page, stride $40 | +$3B | 1 | Flight reload or repeat count in modes two and four. Counts qualifying input samples in mode eight. | `08:B1C6`, `08:B25D`, `08:B306`, `08:B385`, `08:B4AD`, `08:B58A`, `08:B59A` |
| ID $28 direct page, stride $40 | +$3A | 2 | Mode six alone treats the byte pair as one 400-call countdown. Low-byte zero and full-word zero have separate effects. | `08:B3E9`, `08:B3FF`, `08:B403`, `08:B410` |
| ID $28 direct page, stride $40 | +$3C | 1 | Direction, descending spawn index or 30-call input-window counter, according to mode. | `08:B1D4`, `08:B539`, `08:B409`, `08:B5CE`, `08:B5EB`, `08:B4AB`, `08:B58C` |
| WRAM bank $7F | $CD90 | 4 | Saved integer X and Y from $09DD and $09E0. All restrained children share this single pair. | `08:B4D8`, `08:B4DF`, `08:B4FC`, `08:B503` |
| WRAM bank $7F | $CD94 | 1 | Shared initial steering interval. Decremented at mode-zero creation unless already two. | `08:B1B7`, `08:B1C0` |
| WRAM bank $7F | $CD95 | 1 | Current column value sampled by the parent and copied by the common setup. | `08:98E9`, `08:B22A` |
| WRAM bank $7F | $CD96 | 1 | Index derived from the parent horizontal position and supplied as the timed child parameter. | `08:98E0`, `08:9A13` |
| WRAM bank $7F | $CDA0 | 15 | Fifteen shared column bytes. A timed child clears its indexed value at creation and may write it back at completion. | `08:923F`, `08:98E5`, `08:B234`, `08:B320`, `08:B3AD`, `08:B427` |
| Low WRAM | $1F54 | 1 | Parent primary state copied into a global byte. Four aborts all child modes, with different continuation behavior. | `08:9339`, `08:B273`, `08:B2E7`, `08:B329`, `08:B3BE`, `08:B430` |
| Low WRAM | $00AD | 1 | Any low nibble bit contributes one sample. The same bit can qualify on consecutive reads if the source retains it. | `08:B583`, `08:B586` |
| Low WRAM | $0A03 | 1 | Bit 2 required to enter the restraint phase after contact. | `08:B4C8`, `08:B4CB` |
| Low WRAM | $09DD | 2 | Player integer X used for the snapshot and later restoration. | `08:B4D5`, `08:B500` |
| Low WRAM | $09E0 | 2 | Player integer Y, restored together with X only while restraint continues. | `08:B4DC`, `08:B507` |
| Parent direct page | +$36 | 1 | Launch latch incremented without checking allocation success. A returning child sets its high bit. | `08:94B9`, `08:94CF`, `08:94E2`, `08:94EA`, `08:B2DD` |
| Parent direct page | +$3D | 1 | First nonzero sample. The second is read from the shared column byte. | `08:93D8`, `08:93E4`, `08:95AF`, `08:95B4`, `08:95D1` |
| Parent direct page | +$39 | 1 | Four-call polling delay for the transition. | `08:9573`, `08:9590`, `08:9596` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal call with snapshot. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted call without snapshot. |
| `80:F928` | `01 FA` | `80` | `80:FA01` | `80:DCBD` | ID $28 uses the word at $F8D8 + $50. |
| `80:FA02` | `99 B1 08` | encoded | `08:B199` | `80:FA01` | Three-byte controller operand. |
| `08:B19E` | `AA B1` | `08` | `08:B1AA` | `08:B19B` | Primary + $00 selects setup. |
| `08:B1A0` | `64 B2` | `08` | `08:B264` | `08:B19B` | Primary + $02 selects active modes. |
| `08:B1A2` | `16 B5` | `08` | `08:B516` | `08:B19B` | Primary + $04 selects release. |
| `08:B1A4` | `64 B2` | `08` | `08:B264` | `08:B19B` | Primary + $06 selects active modes. |
| `08:B1A6` | `64 B2` | `08` | `08:B264` | `08:B19B` | Primary + $08 selects active modes. |
| `08:B1A8` | `64 B2` | `08` | `08:B264` | `08:B19B` | Primary + $0A selects active modes. |
| `08:B1AF` | `B7 B1` | `08` | `08:B1B7` | `08:B1AC` | Setup mode + $00 selects flight. |
| `08:B1B1` | `08 B2` | `08` | `08:B208` | `08:B1AC` | Setup mode + $02 selects timed mode two. |
| `08:B1B3` | `12 B2` | `08` | `08:B212` | `08:B1AC` | Setup mode + $04 selects timed mode four. |
| `08:B1B5` | `1C B2` | `08` | `08:B21C` | `08:B1AC` | Setup mode + $06 selects timed mode six. |
| `08:B269` | `73 B2` | `08` | `08:B273` | `08:B266` | Active mode + $00 selects flight and return. |
| `08:B26B` | `E7 B2` | `08` | `08:B2E7` | `08:B266` | Active mode + $02 selects repeated delay. |
| `08:B26D` | `29 B3` | `08` | `08:B329` | `08:B266` | Active mode + $04 selects latched interval. |
| `08:B26F` | `BE B3` | `08` | `08:B3BE` | `08:B266` | Active mode + $06 selects child producer. |
| `08:B271` | `30 B4` | `08` | `08:B430` | `08:B266` | Active mode + $08 selects restraint child. |
| `08:B291` | `95 B2` | `08` | `08:B295` | `08:B282` | Flight phase + $00 selects outward. |
| `08:B293` | `BF B2` | `08` | `08:B2BF` | `08:B282` | Flight phase + $02 selects return. |
| `08:B354` | `5A B3` | `08` | `08:B35A` | `08:B33C` | Mode four phase + $00 selects delay. |
| `08:B356` | `6F B3` | `08` | `08:B36F` | `08:B33C` | Mode four phase + $02 selects sustain. |
| `08:B358` | `9A B3` | `08` | `08:B39A` | `08:B33C` | Mode four phase + $04 selects end marker. |
| `08:B3DE` | `E4 B3` | `08` | `08:B3E4` | `08:B3CF` | Mode six phase + $00 selects initial timer. |
| `08:B3E0` | `FD B3` | `08` | `08:B3FD` | `08:B3CF` | Mode six phase + $02 selects countdown. |
| `08:B3E2` | `1F B4` | `08` | `08:B41F` | `08:B3CF` | Mode six phase + $04 selects end marker. |
| `08:B447` | `51 B4` | `08` | `08:B451` | `08:B43C` | Mode eight phase + $00 selects setup. |
| `08:B449` | `7C B4` | `08` | `08:B47C` | `08:B43C` | Mode eight phase + $02 selects move. |
| `08:B44B` | `BE B4` | `08` | `08:B4BE` | `08:B43C` | Mode eight phase + $04 selects contact. |
| `08:B44D` | `F1 B4` | `08` | `08:B4F1` | `08:B43C` | Mode eight phase + $06 selects restraint. |
| `08:B44F` | `0D B5` | `08` | `08:B50D` | `08:B43C` | Mode eight phase + $08 selects finish. |
| `80:FAE5` | `CE FC` | `80` | `80:FCCE` | `80:DD24` | Type 3 ID $5B parent slot, separate from the child pool. |
| `08:91F7` | `26 92` | `08` | `08:9226` | `08:91F4` | Parent setup offset zero. |
| `08:91F9` | `F6 92` | `08` | `08:92F6` | `08:91F4` | Active parent state two, child selector at $089300. |
| `08:922B` | `31 92` | `08` | `08:9231` | `08:9228` | Setup offset zero. |
| `08:9350` | `93 93` | `08` | `08:9393` | `08:9300` | Parent action two includes column sampling. |
| `08:9358` | `83 94` | `08` | `08:9483` | `08:9300` | Parent action $0A attempts the returning mode. |
| `08:935C` | `65 95` | `08` | `08:9565` | `08:9300` | Parent action $0E compares samples. |
| `08:935E` | `DA 95` | `08` | `08:95DA` | `08:9300` | Action $10 reuses the selection path. |
| `08:9488` | `90 94` | `08` | `08:9490` | `08:9485` | Parent launch preparation reaches $94B5. |
| `08:948A` | `C2 94` | `08` | `08:94C2` | `08:9485` | Parent offset two waits for the launch marker. |
| `08:948C` | `E2 94` | `08` | `08:94E2` | `08:9485` | Parent offset four waits for return. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Refresh position submission. |
| `08:9982` | `DE D8 02` | encoded | `02:D8DE` | `08:9981` | Request an empty projectile record. |
| `08:99CA` | `DE D8 02` | encoded | `02:D8DE` | `08:99C9` | Request an empty projectile record. |
| `08:99D0` | `FE 99` | `08` | `08:99FE` | `08:99CF` | Initialize the timed child. |
| `08:99DD` | `DE D8 02` | encoded | `02:D8DE` | `08:99DC` | Request an empty projectile record. |
| `08:99E3` | `FE 99` | `08` | `08:99FE` | `08:99E2` | Initialize the timed child. |
| `08:99EF` | `DE D8 02` | encoded | `02:D8DE` | `08:99EE` | Request an empty projectile record. |
| `08:99F5` | `FE 99` | `08` | `08:99FE` | `08:99F4` | Initialize the timed child. |
| `08:B205` | `67 B9 04` | encoded | `04:B967` | `08:B204` | Select control eight and return via the shared service. |
| `08:B209` | `2A B2` | `08` | `08:B22A` | `08:B208` | Initialize a shared column and set both contact bytes to four. |
| `08:B213` | `2A B2` | `08` | `08:B22A` | `08:B212` | The repeated setup is a separate table target. |
| `08:B21D` | `2A B2` | `08` | `08:B22A` | `08:B21C` | JSR to 08B22A from 08B21C. |
| `08:B27D` | `E0 D6 04` | encoded | `04:D6E0` | `08:B27C` | On abort schedule release and tail-call the centered effect request. |
| `08:B286` | `31 CB 04` | encoded | `04:CB31` | `08:B285` | Run contact, refresh and control advancement in that order, including after a return overlap. |
| `08:B28A` | `36 D6 02` | encoded | `02:D636` | `08:B289` | Refresh position submission. |
| `08:B28E` | `4A B9 04` | encoded | `04:B94A` | `08:B28D` | Advance the current control. |
| `08:B29A` | `8E D7 02` | encoded | `02:D78E` | `08:B299` | Integrate the two velocity words. |
| `08:B29E` | `F7 C0 04` | encoded | `04:C0F7` | `08:B29D` | Resolve terrain flags. |
| `08:B2A6` | `5C CC 04` | encoded | `04:CC5C` | `08:B2A5` | The preceding terrain helper restores byte indexes but does not establish a full linked address here. Treat carry as a trigger only. |
| `08:B2AC` | `4F B5` | `08` | `08:B54F` | `08:B2AB` | JSR to 08B54F from 08B2AB. |
| `08:B2BC` | `1A B5` | `08` | `08:B51A` | `08:B2BB` | JSR to 08B51A from 08B2BB. |
| `08:B2C8` | `4F B5` | `08` | `08:B54F` | `08:B2C7` | JSR to 08B54F from 08B2C7. |
| `08:B2CB` | `8E D7 02` | encoded | `02:D78E` | `08:B2CA` | Integrate the two velocity words. |
| `08:B2D3` | `5C CC 04` | encoded | `04:CC5C` | `08:B2D2` | Compare rectangle descriptors. |
| `08:B2FE` | `67 B9 04` | encoded | `04:B967` | `08:B2FD` | Select a control by the byte in A. |
| `08:B311` | `36 D6 02` | encoded | `02:D636` | `08:B310` | Refresh position submission. |
| `08:B315` | `31 CB 04` | encoded | `04:CB31` | `08:B314` | Test current contact eligibility. |
| `08:B319` | `4A B9 04` | encoded | `04:B94A` | `08:B318` | Advance the current control. |
| `08:B337` | `67 B9 04` | encoded | `04:B967` | `08:B336` | Select a control by the byte in A. |
| `08:B350` | `31 CB 04` | encoded | `04:CB31` | `08:B34F` | Only a nonzero nibble reaches this call. |
| `08:B36B` | `67 B9 04` | encoded | `04:B967` | `08:B36A` | Select a control by the byte in A. |
| `08:B37C` | `67 B9 04` | encoded | `04:B967` | `08:B37B` | Select a control by the byte in A. |
| `08:B38E` | `67 B9 04` | encoded | `04:B967` | `08:B38D` | Select a control by the byte in A. |
| `08:B392` | `36 D6 02` | encoded | `02:D636` | `08:B391` | Refresh and advance every call. |
| `08:B396` | `4A B9 04` | encoded | `04:B94A` | `08:B395` | Advance the current control. |
| `08:B3B6` | `36 D6 02` | encoded | `02:D636` | `08:B3B5` | Refresh and advance even when completion just selected state four. |
| `08:B3BA` | `4A B9 04` | encoded | `04:B94A` | `08:B3B9` | Advance the current control. |
| `08:B3CA` | `67 B9 04` | encoded | `04:B967` | `08:B3C9` | Select a control by the byte in A. |
| `08:B3D3` | `31 CB 04` | encoded | `04:CB31` | `08:B3D2` | Test current contact eligibility. |
| `08:B3D7` | `36 D6 02` | encoded | `02:D636` | `08:B3D6` | Refresh position submission. |
| `08:B3DB` | `4A B9 04` | encoded | `04:B94A` | `08:B3DA` | Advance the current control. |
| `08:B3F9` | `67 B9 04` | encoded | `04:B967` | `08:B3F8` | Select a control by the byte in A. |
| `08:B40C` | `A0 B5` | `08` | `08:B5A0` | `08:B40B` | Attempt indices 3, 2, 1 and 0 before testing the full word. |
| `08:B41B` | `67 B9 04` | encoded | `04:B967` | `08:B41A` | Select a control by the byte in A. |
| `08:B440` | `36 D6 02` | encoded | `02:D636` | `08:B43F` | Refresh position submission. |
| `08:B444` | `4A B9 04` | encoded | `04:B94A` | `08:B443` | Advance the current control. |
| `08:B45E` | `35 BE 04` | encoded | `04:BE35` | `08:B45D` | JSL to 04BE35 from 08B45D. |
| `08:B478` | `67 B9 04` | encoded | `04:B967` | `08:B477` | Select a control by the byte in A. |
| `08:B47D` | `F8 D6 02` | encoded | `02:D6F8` | `08:B47C` | JSL to 02D6F8 from 08B47C. |
| `08:B481` | `F7 C0 04` | encoded | `04:C0F7` | `08:B480` | Resolve terrain flags. |
| `08:B4B6` | `67 B9 04` | encoded | `04:B967` | `08:B4B5` | Select a control by the byte in A. |
| `08:B4BA` | `31 CB 04` | encoded | `04:CB31` | `08:B4B9` | This call is also reached from the next phase after a failed condition. |
| `08:B4C3` | `31 CB 04` | encoded | `04:CB31` | `08:B4C2` | Test current contact eligibility. |
| `08:B4ED` | `67 B9 04` | encoded | `04:B967` | `08:B4EC` | Select a control by the byte in A. |
| `08:B4F6` | `83 B5` | `08` | `08:B583` | `08:B4F5` | JSR to 08B583 from 08B4F5. |
| `08:B517` | `33 D9 02` | encoded | `02:D933` | `08:B516` | Tail-call the four-word clear service. |
| `08:B51F` | `08 D3 04` | encoded | `04:D308` | `08:B51E` | Use current projectile coordinates and the player words. |
| `08:B536` | `1F E1 02` | encoded | `02:E11F` | `08:B535` | Use the target in absolute $0000 and the old heading in $0002. The helper returns a five-bit result. |
| `08:B56A` | `23 D3 04` | encoded | `04:D323` | `08:B569` | The direction helper restores the input widths. Keep the low byte after SEP. |
| `08:B5A3` | `DE D8 02` | encoded | `02:D8DE` | `08:B5A2` | Request an empty projectile record. |
| `80:FCCF` | `F2 91 08` | encoded | `08:91F2` | `80:FCCE` | The parent has its own controller in bank $08. |
| `08:9256` | `CA D1 04` | encoded | `04:D1CA` | `08:9255` | JSL to 04D1CA from 089255. |
| `08:9304` | `74 CB 04` | encoded | `04:CB74` | `08:9303` | JSL to 04CB74 from 089303. |
| `08:9310` | `31 CB 04` | encoded | `04:CB31` | `08:930F` | Test current contact eligibility. |
| `08:9318` | `00 80 01` | encoded | `01:8000` | `08:9317` | Issue control $21 before updating the actor fields. |
| `08:9334` | `CA D1 04` | encoded | `04:D1CA` | `08:9333` | JSL to 04D1CA from 089333. |
| `08:9347` | `36 D6 02` | encoded | `02:D636` | `08:9346` | Submit and advance after publishing the three state bytes. |
| `08:934B` | `4A B9 04` | encoded | `04:B94A` | `08:934A` | Advance the current control. |
| `08:93B1` | `F7 C0 04` | encoded | `04:C0F7` | `08:93B0` | Resolve terrain flags. |
| `08:93CE` | `30 99` | `08` | `08:9930` | `08:93CD` | JMP to 089930 from 0893CD. |
| `08:93D4` | `C1 98` | `08` | `08:98C1` | `08:93D3` | JSR to 0898C1 from 0893D3. |
| `08:93EB` | `EE 98` | `08` | `08:98EE` | `08:93EA` | JSR to 0898EE from 0893EA. |
| `08:93F0` | `67 B9 04` | encoded | `04:B967` | `08:93EF` | Select a control by the byte in A. |
| `08:94BE` | `67 B9 04` | encoded | `04:B967` | `08:94BD` | Select control four. |
| `08:94CD` | `7F 99` | `08` | `08:997F` | `08:94CC` | JSR to 08997F from 0894CC. |
| `08:94DE` | `67 B9 04` | encoded | `04:B967` | `08:94DD` | Select a control by the byte in A. |
| `08:94EF` | `67 B9 04` | encoded | `04:B967` | `08:94EE` | Select a control by the byte in A. |
| `08:958C` | `67 B9 04` | encoded | `04:B967` | `08:958B` | The poll begins on a later call. |
| `08:95A4` | `16 E0 02` | encoded | `02:E016` | `08:95A3` | Carry survives SEP #$30. Set means the transition has not finished. |
| `08:95BF` | `EC 99` | `08` | `08:99EC` | `08:95BE` | JSR to 0899EC from 0895BE. |
| `08:95C4` | `C7 99` | `08` | `08:99C7` | `08:95C3` | Call its own wrapper. |
| `08:95C9` | `DA 99` | `08` | `08:99DA` | `08:95C8` | Mode four falls through. |
| `08:95D6` | `67 B9 04` | encoded | `04:B967` | `08:95D5` | Select a control by the byte in A. |
| `08:95DB` | `65 95` | `08` | `08:9565` | `08:95DA` | Action $10 reuses the action $0E routine. |
| `08:95E2` | `C0 D0 04` | encoded | `04:D0C0` | `08:95E1` | JSL to 04D0C0 from 0895E1. |
| `08:92F7` | `D5 D8 04` | encoded | `04:D8D5` | `08:92F6` | Call two preparation services before using the action selector. |
| `08:92FB` | `64 DF 02` | encoded | `02:DF64` | `08:92FA` | Second parent preparation service. |
| `08:9394` | `8E D7 02` | encoded | `02:D78E` | `08:9393` | Integrate the two velocity words. |
| `08:93A9` | `5C CC 04` | encoded | `04:CC5C` | `08:93A8` | The parent supplies $09D8 in word X here. |
| `08:93D1` | `7F 98` | `08` | `08:987F` | `08:93D0` | Leave the sampling path. |
| `08:9491` | `3F E1 02` | encoded | `02:E13F` | `08:9490` | JSL to 02E13F from 089490. |
| `08:9497` | `99 DA 02` | encoded | `02:DA99` | `08:9496` | JSL to 02DA99 from 089496. |
| `08:949D` | `B8 DA 02` | encoded | `02:DAB8` | `08:949C` | JSL to 02DAB8 from 08949C. |
| `08:94A3` | `8E D7 02` | encoded | `02:D78E` | `08:94A2` | Integrate the two velocity words. |
| `08:94A7` | `F7 C0 04` | encoded | `04:C0F7` | `08:94A6` | Resolve terrain flags. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | JMP to 04CBBF from 04CB37. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Compare rectangle descriptors. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | JMP to 04CD6A from 04CB56. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Compare rectangle descriptors. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | JMP to 04CE8F from 04CB6C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Ordinary traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20          ; Widen A for a direct-page address.
```

### 80:DC5B

Enter each pool record.

```asm
; Source    M   X   Instruction       Interpretation
80:DC5B  16   8   LDA #$1318        ; Begin at $1318 and loop back to TCD.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
```

### 80:DC61

Process every nonzero header.

```asm
; Source    M   X   Instruction       Interpretation
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Snapshot coordinates before selecting the handler.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero pass flag switches to the restricted traversal.
80:DC6D   8   8   REP #$21
```

### 80:DC6F

Next ordinary record.

```asm
; Source    M   X   Instruction       Interpretation
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Advance by $40 and stop before $1518.
80:DC78  16   8   SEP #$30
```

### 80:DC7A

Return from the normal traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7A   8   8   RTS               ; Eight slots in total.
```

### 80:DC7B

Restricted traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20          ; Start from the same direct page.
```

### 80:DC7D

Install a record in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD               ; The stride loop returns here.
80:DC81  16   8   SEP #$30
```

### 80:DC83

Dispatch only negative headers.

```asm
; Source    M   X   Instruction       Interpretation
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip zero.
80:DC87   8   8   BPL $80:DC8E      ; Positive headers can refresh but do not update their state.
80:DC89   8   8   JSR $DCB3         ; Negative headers enter after the snapshot.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Positive header and pass control.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip refresh unless bit 7 is set.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Switch back when $1F26 is zero.
80:DC9B   8   8   REP #$21
```

### 80:DC9D

Next restricted record.

```asm
; Source    M   X   Instruction       Interpretation
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Same stride and bound.
80:DCA6  16   8   SEP #$30
```

### 80:DCA8

Return from restricted traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA8   8   8   RTS               ; Both widths restored to bytes.
```

### 80:DCA9

Ordinary snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20          ; Widen only A.
```

### 80:DCAB

Copy previous integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X then Y at +$22 and +$24.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20          ; Also entered with byte A from the restricted pass.
```

### 80:DCB5

Common ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear only bit 7 of +$0E.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Double +$0A to select a bank $80 word.
```

### 80:FA01

Bridge for projectile ID $28.

```asm
; Source    M   X   Instruction       Interpretation
80:FA01   8   8   JSL $08B199       ; Long call and near return. The bank is part of the operand.
80:FA05   8   8   RTS
```

### 02:D8DE

Shared pool allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Each reviewed producer has already widened X.
```

### 02:D8E0

Scan in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Test both +$00 and +$01 for zero.
02:D8E6  16  16   BEQ $02:D8F8      ; First zero word succeeds.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; The exclusive bound is the same as in the dispatcher.
02:D8F3  16  16   SEP #$20
```

### 02:D8F5

No available record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F5   8  16   LDA #$01          ; Set A = 1, clearing Z. No child writes follow on failure.
02:D8F7   8  16   RTL
```

### 02:D8F8

Prepare a free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Restore byte A while retaining the word slot address in X.
```

### 02:D8FA

Seed the receiver field.

```asm
; Source    M   X   Instruction       Interpretation
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Write +$28 = 3. The producer must still claim the header.
02:D8FF   8  16   SEP #$22          ; Explicitly set Z for success.
02:D901   8  16   RTL
```

### 08:997F

Parent requests mode zero.

```asm
; Source    M   X   Instruction       Interpretation
08:997F   8   8   REP #$10          ; Widen X before the long allocation call.
```

### 08:9981

Claim a returning child.

```asm
; Source    M   X   Instruction       Interpretation
08:9981   8  16   JSL $02D8DE
08:9985   8  16   BNE $08:99C4      ; On failure restore widths and return.
08:9987   8  16   INC $0000,X
08:998A   8  16   LDA #$28
08:998C   8  16   STA $000A,X       ; Set ID $28.
08:998F   8  16   LDA $18
08:9991   8  16   STA $0018,X
08:9994   8  16   LDA $16
08:9996   8  16   STA $0016,X
08:9999   8  16   STZ $0037,X       ; Clear +$37 for the returning mode.
08:999C   8  16   LDY #$0000
08:999F   8  16   LDA $11
08:99A1   8  16   ORA $38
08:99A3   8  16   STA $0011,X       ; Child attributes combine parent +$11 and +$38. Bit 6 selects one of two word offsets.
08:99A6   8  16   BIT #$40
08:99A8   8  16   BEQ $08:99AD
08:99AA   8  16   LDY #$0002
08:99AD   8  16   REP #$21
```

### 08:99AF

Initialize position and reverse link.

```asm
; Source    M   X   Instruction       Interpretation
08:99AF  16  16   LDA $05
08:99B1  16  16   ADC $ED69,Y       ; Use DB:$ED69 or DB:$ED6B for X, and DB:$ED6D for Y.
08:99B4  16  16   STA $0005,X
08:99B7  16  16   LDA $08
08:99B9  16  16   CLC
08:99BA  16  16   ADC $ED6D
08:99BD  16  16   STA $0008,X
08:99C0  16  16   TDC
08:99C1  16  16   STA $0038,X       ; Save the parent direct page as a word in child +$38.
08:99C4  16  16   SEP #$30          ; Allocation failure also arrives here with byte A.
```

### 08:99C6

Return from mode-zero creation.

```asm
; Source    M   X   Instruction       Interpretation
08:99C6   8   8   RTS               ; Byte widths on both outcomes.
```

### 08:99C7

Request mode 2.

```asm
; Source    M   X   Instruction       Interpretation
08:99C7   8   8   REP #$10          ; Use a word slot index.
```

### 08:99DA

Request mode 4.

```asm
; Source    M   X   Instruction       Interpretation
08:99DA   8   8   REP #$10          ; Use a word slot index.
```

### 08:99EC

Request mode 6.

```asm
; Source    M   X   Instruction       Interpretation
08:99EC   8   8   REP #$10          ; Use a word slot index.
```

### 08:99C9

Claim mode two.

```asm
; Source    M   X   Instruction       Interpretation
08:99C9   8  16   JSL $02D8DE
08:99CD   8  16   BNE $08:99D7      ; Failure skips initialization. The other two modes share this exit.
08:99CF   8  16   JSR $99FE
08:99D2   8  16   LDA #$02
08:99D4   8  16   STA $0037,X       ; Write +$37 only after the common child setup.
08:99D7   8  16   SEP #$30
```

### 08:99D9

Shared return.

```asm
; Source    M   X   Instruction       Interpretation
08:99D9   8   8   RTS               ; Restore byte widths on success and failure.
```

### 08:99DC

Claim mode four.

```asm
; Source    M   X   Instruction       Interpretation
08:99DC   8  16   JSL $02D8DE
08:99E0   8  16   BNE $08:99D7      ; Restore widths on failure.
08:99E2   8  16   JSR $99FE
08:99E5   8  16   LDA #$04
08:99E7   8  16   STA $0037,X       ; Choose the three-stage controller.
08:99EA   8  16   BRA $08:99D7
```

### 08:99EE

Claim mode six.

```asm
; Source    M   X   Instruction       Interpretation
08:99EE   8  16   JSL $02D8DE
08:99F2   8  16   BNE $08:99D7      ; Failure takes the same short exit.
08:99F4   8  16   JSR $99FE
08:99F7   8  16   LDA #$06
08:99F9   8  16   STA $0037,X       ; Choose the controller that spawns additional children.
08:99FC   8  16   BRA $08:99D7
```

### 08:99FE

Initialize the common properties of modes two through six.

```asm
; Source    M   X   Instruction       Interpretation
08:99FE   8  16   REP #$10
08:9A00   8  16   INC $0000,X       ; Claim a free header.
08:9A03   8  16   LDA #$28
08:9A05   8  16   STA $000A,X       ; Assign ID $28.
08:9A08   8  16   LDA #$70
08:9A0A   8  16   STA $0018,X
08:9A0D   8  16   LDA $16
08:9A0F   8  16   INC A
08:9A10   8  16   STA $0016,X       ; Use parent +$16 plus one.
08:9A13   8  16   LDA $7FCD96
08:9A17   8  16   STA $000B,X       ; Copy the shared position index into child +$0B.
08:9A1A   8  16   LDA #$2B
08:9A1C   8  16   STA $0011,X
08:9A1F   8  16   REP #$20
```

### 08:9A21

Retain a parent address.

```asm
; Source    M   X   Instruction       Interpretation
08:9A21  16  16   TDC
08:9A22  16  16   STA $0038,X       ; Copy D to +$38 even for the timed modes.
08:9A25  16  16   SEP #$20
```

### 08:9A27

Return to the mode writer.

```asm
; Source    M   X   Instruction       Interpretation
08:9A27   8  16   RTS               ; X still holds the allocated address.
```

### 08:B199

Controller primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:B199   8   8   LDX $01
08:B19B   8   8   JMP ($B19E,X)     ; Use +$01 as an unscaled even offset into six words in bank $08.
```

### 08:B1AA

Select one of four initialization paths.

```asm
; Source    M   X   Instruction       Interpretation
08:B1AA   8   8   LDX $37
08:B1AC   8   8   JMP ($B1AF,X)     ; Setup accepts modes zero, two, four and six. Mode eight must start elsewhere.
```

### 08:B1B7

Mode zero takes a shared interval and selects facing.

```asm
; Source    M   X   Instruction       Interpretation
08:B1B7   8   8   LDA $7FCD94
08:B1BB   8   8   CMP #$02
08:B1BD   8   8   BEQ $08:B1C4      ; Only exactly two bypasses decrement. The parent seeds eight, so successive initializations use seven down to two and hold there.
08:B1BF   8   8   DEC A
08:B1C0   8   8   STA $7FCD94
08:B1C4   8   8   STA $3A           ; Copy the result to both the initial delay and its reload byte.
08:B1C6   8   8   STA $3B
08:B1C8   8   8   LDA $11
08:B1CA   8   8   BIT #$40
08:B1CC   8   8   BEQ $08:B1D2      ; Bit 6 set selects direction $0C, clear selects $14.
08:B1CE   8   8   LDA #$0C
08:B1D0   8   8   BRA $08:B1D4
```

### 08:B1D2

Multiply the selected direction by four.

```asm
; Source    M   X   Instruction       Interpretation
08:B1D2   8   8   LDA #$14
08:B1D4   8   8   STA $3C           ; Store the heading and prepare a four-byte vector offset.
08:B1D6   8   8   ASL A
08:B1D7   8   8   ASL A
08:B1D8   8   8   TAX
08:B1D9   8   8   REP #$20
```

### 08:B1DB

Initialize the two velocity words.

```asm
; Source    M   X   Instruction       Interpretation
08:B1DB  16   8   LDA #$F037
08:B1DE  16   8   STA $20           ; Set the hitbox word to $F037.
08:B1E0  16   8   LDA $E18E,X       ; Double both signed components read at DB:$E18E + 4 times the direction.
08:B1E3  16   8   ASL A
08:B1E4  16   8   STA $1A
08:B1E6  16   8   LDA $E190,X
08:B1E9  16   8   ASL A
08:B1EA  16   8   STA $1C
08:B1EC  16   8   SEP #$20
```

### 08:B1EE

Enter mode-zero flight.

```asm
; Source    M   X   Instruction       Interpretation
08:B1EE   8   8   LDA #$40
08:B1F0   8   8   TSB $00           ; Set header bit 6 without discarding existing bits.
08:B1F2   8   8   LDA #$06
08:B1F4   8   8   STA $12
08:B1F6   8   8   LDA #$08
08:B1F8   8   8   STA $26           ; Set both contact bytes to eight.
08:B1FA   8   8   STA $27
08:B1FC   8   8   LDA #$02
08:B1FE   8   8   STA $01
08:B200   8   8   STZ $36           ; The first predecrement will wrap zero to $FF.
08:B202   8   8   LDA #$08
08:B204   8   8   JML $04B967       ; Select control eight and return via the shared service.
```

### 08:B208

Mode two setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B208   8   8   JSR $B22A         ; Initialize a shared column and set both contact bytes to four.
08:B20B   8   8   LDA #$04
08:B20D   8   8   STA $26
08:B20F   8   8   STA $27
08:B211   8   8   RTL
```

### 08:B212

Mode four setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B212   8   8   JSR $B22A         ; The repeated setup is a separate table target.
08:B215   8   8   LDA #$04
08:B217   8   8   STA $26
08:B219   8   8   STA $27
08:B21B   8   8   RTL
```

### 08:B21C

Mode six setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B21C   8   8   JSR $B22A
08:B21F   8   8   LDA #$B2
08:B221   8   8   STA $08           ; Replace just the low Y byte. The resulting word is $07B2.
08:B223   8   8   LDA #$04
08:B225   8   8   STA $26
08:B227   8   8   STA $27
08:B229   8   8   RTL
```

### 08:B22A

Reserve a column for the timed modes.

```asm
; Source    M   X   Instruction       Interpretation
08:B22A   8   8   LDA $7FCD95
08:B22E   8   8   STA $36           ; Save the parent selection. Mode four later reuses this byte as a latch.
08:B230   8   8   LDX $0B
08:B232   8   8   LDA #$00
08:B234   8   8   STA $7FCDA0,X     ; Clear the selected shared column before any timed processing.
08:B238   8   8   LDA $0B
08:B23A   8   8   ASL A             ; Double the raw child parameter for the position word.
08:B23B   8   8   TAX
08:B23C   8   8   REP #$20
```

### 08:B23E

Install position and default hitbox.

```asm
; Source    M   X   Instruction       Interpretation
08:B23E  16   8   LDA $F079,X       ; Read a 16-bit X from DB:$F079 + 2 times the index.
08:B241  16   8   STA $05
08:B243  16   8   LDA #$07B0
08:B246  16   8   STA $08           ; Default integer Y = $07B0.
08:B248  16   8   LDA #$F041
08:B24B  16   8   STA $20
08:B24D  16   8   SEP #$20
```

### 08:B24F

Common active entry for modes two through six.

```asm
; Source    M   X   Instruction       Interpretation
08:B24F   8   8   LDA #$40
08:B251   8   8   TSB $00           ; Set bit 6 of the existing header.
08:B253   8   8   LDA #$02
08:B255   8   8   STA $12
08:B257   8   8   LDA #$1E
08:B259   8   8   STA $3A           ; Initial byte delay 30.
08:B25B   8   8   LDA #$0A
08:B25D   8   8   STA $3B           ; Initialize the repeat count to ten. Mode six overwrites the pair as one word.
08:B25F   8   8   LDA #$02
08:B261   8   8   STA $01
08:B263   8   8   RTS
```

### 08:B264

Five active modes.

```asm
; Source    M   X   Instruction       Interpretation
08:B264   8   8   LDX $37
08:B266   8   8   JMP ($B269,X)     ; The active table adds a mode-eight entry not present at initialization.
```

### 08:B273

Mode zero global abort.

```asm
; Source    M   X   Instruction       Interpretation
08:B273   8   8   LDA $1F54
08:B276   8   8   CMP #$04
08:B278   8   8   BNE $08:B280      ; Unless $1F54 equals four, continue to the flight phase.
08:B27A   8   8   STA $01
08:B27C   8   8   JML $04D6E0       ; On abort schedule release and tail-call the centered effect request.
```

### 08:B280

Mode zero phase dispatch and shared work.

```asm
; Source    M   X   Instruction       Interpretation
08:B280   8   8   LDX $03
08:B282   8   8   JSR ($B291,X)     ; Select outward or return from +$03.
08:B285   8   8   JSL $04CB31       ; Run contact, refresh and control advancement in that order, including after a return overlap.
08:B289   8   8   JSL $02D636
08:B28D   8   8   JML $04B94A
```

### 08:B295

Outward motion and return triggers.

```asm
; Source    M   X   Instruction       Interpretation
08:B295   8   8   DEC $36
08:B297   8   8   BEQ $08:B2AB      ; After setup zero wraps to $FF. The 256th predecrement selects return before moving if no earlier trigger intervenes.
08:B299   8   8   JSL $02D78E
08:B29D   8   8   JSL $04C0F7
08:B2A1   8   8   LDA $2B
08:B2A3   8   8   BNE $08:B2AB      ; Any nonzero contact byte selects return.
08:B2A5   8   8   JSL $04CC5C       ; The preceding terrain helper restores byte indexes but does not establish a full linked address here. Treat carry as a trigger only.
08:B2A9   8   8   BCC $08:B2B7      ; Carry clear reaches steering.
08:B2AB   8   8   JSR $B54F
08:B2AE   8   8   LDA #$08
08:B2B0   8   8   STA $3A
08:B2B2   8   8   LDA #$02
08:B2B4   8   8   STA $03           ; Reselect the vector now and enter return phase with a delay of eight.
08:B2B6   8   8   RTS
```

### 08:B2B7

Steering countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:B2B7   8   8   DEC $3A
08:B2B9   8   8   BNE $08:B2BE      ; Only the call reaching zero adjusts heading.
08:B2BB   8   8   JSR $B51A
08:B2BE   8   8   RTS
```

### 08:B2BF

Return phase, refresh the vector every eight calls.

```asm
; Source    M   X   Instruction       Interpretation
08:B2BF   8   8   DEC $3A
08:B2C1   8   8   BNE $08:B2CA      ; Movement runs even when no new heading is needed.
08:B2C3   8   8   LDA #$08
08:B2C5   8   8   STA $3A
08:B2C7   8   8   JSR $B54F
08:B2CA   8   8   JSL $02D78E
08:B2CE   8   8   REP #$10          ; Explicitly widen X for the parent overlap.
```

### 08:B2D0

Signal the parent after a successful return overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:B2D0   8  16   LDX $38           ; Use the stored owner word. No occupancy check precedes this read.
08:B2D2   8  16   JSL $04CC5C
08:B2D6   8  16   BCC $08:B2E4      ; Carry clear leaves both records unchanged after movement.
08:B2D8   8  16   LDA $0036,X
08:B2DB   8  16   ORA #$80
08:B2DD   8  16   STA $0036,X       ; Set bit 7 of owner +$36 before scheduling child release.
08:B2E0   8  16   LDA #$04
08:B2E2   8  16   STA $01
08:B2E4   8  16   SEP #$10
```

### 08:B2E6

Return to contact processing.

```asm
; Source    M   X   Instruction       Interpretation
08:B2E6   8   8   RTS               ; X is a byte again.
```

### 08:B2E7

Mode two global abort.

```asm
; Source    M   X   Instruction       Interpretation
08:B2E7   8   8   LDA $1F54
08:B2EA   8   8   CMP #$04
08:B2EC   8   8   BNE $08:B2F1      ; Equality schedules state four and returns without restoring the shared column.
08:B2EE   8   8   STA $01
08:B2F0   8   8   RTL
```

### 08:B2F1

Mode two delay.

```asm
; Source    M   X   Instruction       Interpretation
08:B2F1   8   8   LDA $02
08:B2F3   8   8   BNE $08:B302      ; Any nonzero +$02 selects the active interval.
08:B2F5   8   8   DEC $3A
08:B2F7   8   8   BNE $08:B301      ; On the 30th decrement, increment +$02 to one and select control zero.
08:B2F9   8   8   INC $02
08:B2FB   8   8   LDA #$00
08:B2FD   8   8   JML $04B967
```

### 08:B301

Still waiting.

```asm
; Source    M   X   Instruction       Interpretation
08:B301   8   8   RTL               ; Skip contact and refresh during the delay.
```

### 08:B302

Mode two counts terminal flags.

```asm
; Source    M   X   Instruction       Interpretation
08:B302   8   8   LDA $0F
08:B304   8   8   BPL $08:B310      ; Test the current sign before advancing the control.
08:B306   8   8   DEC $3B
08:B308   8   8   BEQ $08:B31C      ; If this is the tenth terminal, restore the column directly.
08:B30A   8   8   LDA #$1E
08:B30C   8   8   STA $3A
08:B30E   8   8   STZ $02           ; Otherwise reload the delay but finish the present refresh, contact and advancement.
08:B310   8   8   JSL $02D636
08:B314   8   8   JSL $04CB31
08:B318   8   8   JML $04B94A
```

### 08:B31C

Mode two completion.

```asm
; Source    M   X   Instruction       Interpretation
08:B31C   8   8   LDX $0B
08:B31E   8   8   LDA $36
08:B320   8   8   STA $7FCDA0,X     ; Write the saved byte to this column before selecting primary state four.
08:B324   8   8   LDA #$04
08:B326   8   8   STA $01
08:B328   8   8   RTL
```

### 08:B329

Mode four abort, secondary dispatch and low-nibble gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B329   8   8   LDA $1F54
08:B32C   8   8   CMP #$04
08:B32E   8   8   BNE $08:B33A      ; The abort path installs state four and zero repeats but still dispatches the existing substate.
08:B330   8   8   STA $01
08:B332   8   8   STZ $3B
08:B334   8   8   LDA #$04
08:B336   8   8   JSL $04B967
08:B33A   8   8   LDX $02
08:B33C   8   8   JSR ($B354,X)     ; Offsets zero, two and four select three handlers.
08:B33F   8   8   LDA $0F
08:B341   8   8   AND #$0F
08:B343   8   8   BEQ $08:B353      ; Zero low nibble skips the hitbox read and contact.
08:B345   8   8   TAX
08:B346   8   8   REP #$20
```

### 08:B348

Update the mode-four hitbox.

```asm
; Source    M   X   Instruction       Interpretation
08:B348  16   8   LDA $F069,X       ; Use the low nibble directly as a byte displacement into DB:$F069. There is no ASL here.
08:B34B  16   8   STA $20
08:B34D  16   8   SEP #$20
```

### 08:B34F

Mode four contact tail.

```asm
; Source    M   X   Instruction       Interpretation
08:B34F   8   8   JSL $04CB31       ; Only a nonzero nibble reaches this call.
08:B353   8   8   RTL
```

### 08:B35A

Wait for mode four.

```asm
; Source    M   X   Instruction       Interpretation
08:B35A   8   8   DEC $3A
08:B35C   8   8   BNE $08:B36E      ; Return from this phase while the delay remains positive.
08:B35E   8   8   LDA #$02
08:B360   8   8   STA $02
08:B362   8   8   LDA #$78
08:B364   8   8   STA $3A           ; Set $78 for 120 later decrements.
08:B366   8   8   STZ $36           ; Clear the byte previously copied from $7F:CD95.
08:B368   8   8   LDA #$01
08:B36A   8   8   JSL $04B967
08:B36E   8   8   RTS
```

### 08:B36F

Mode four first terminal.

```asm
; Source    M   X   Instruction       Interpretation
08:B36F   8   8   LDA $36
08:B371   8   8   BNE $08:B381      ; A nonzero latch selects the sustained countdown.
08:B373   8   8   LDA $0F
08:B375   8   8   BPL $08:B391      ; Before a negative control byte, only refresh and advance.
08:B377   8   8   INC $36           ; The first terminal sets the latch to one and selects control seven without consuming a timer tick.
08:B379   8   8   LDA #$07
08:B37B   8   8   JSL $04B967
08:B37F   8   8   BRA $08:B391
```

### 08:B381

Sustained mode four countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:B381   8   8   DEC $3A
08:B383   8   8   BNE $08:B391      ; Expire after 120 decrements.
08:B385   8   8   DEC $3B           ; Consume one repeat and enter phase four with control eight.
08:B387   8   8   LDA #$04
08:B389   8   8   STA $02
08:B38B   8   8   LDA #$08
08:B38D   8   8   JSL $04B967
08:B391   8   8   JSL $02D636       ; Refresh and advance every call.
08:B395   8   8   JSL $04B94A
08:B399   8   8   RTS
```

### 08:B39A

Wait for the end marker.

```asm
; Source    M   X   Instruction       Interpretation
08:B39A   8   8   LDA $0F
08:B39C   8   8   BPL $08:B3B5      ; A nonnegative control still advances.
08:B39E   8   8   LDA $3B
08:B3A0   8   8   BEQ $08:B3A9      ; Zero repeats selects completion. Otherwise reset the phase and arm another 30 calls.
08:B3A2   8   8   LDA #$1E
08:B3A4   8   8   STA $3A
08:B3A6   8   8   STZ $02
08:B3A8   8   8   RTS
```

### 08:B3A9

Mode four final write and advancement.

```asm
; Source    M   X   Instruction       Interpretation
08:B3A9   8   8   LDX $0B
08:B3AB   8   8   LDA $36
08:B3AD   8   8   STA $7FCDA0,X     ; Write the current latch rather than an independently preserved column value.
08:B3B1   8   8   LDA #$04
08:B3B3   8   8   STA $01
08:B3B5   8   8   JSL $02D636       ; Refresh and advance even when completion just selected state four.
08:B3B9   8   8   JSL $04B94A
08:B3BD   8   8   RTS
```

### 08:B3BE

Mode six active update.

```asm
; Source    M   X   Instruction       Interpretation
08:B3BE   8   8   LDA $1F54
08:B3C1   8   8   CMP #$04
08:B3C3   8   8   BNE $08:B3CD      ; On equality set cleanup state and select control four, but still call the current secondary handler.
08:B3C5   8   8   STA $01
08:B3C7   8   8   LDA #$04
08:B3C9   8   8   JSL $04B967
08:B3CD   8   8   LDX $02
08:B3CF   8   8   JSR ($B3DE,X)     ; Dispatch through three words, then perform contact, refresh and advancement.
08:B3D2   8   8   JSL $04CB31
08:B3D6   8   8   JSL $02D636
08:B3DA   8   8   JML $04B94A
```

### 08:B3E4

Mode six starts with a word timer.

```asm
; Source    M   X   Instruction       Interpretation
08:B3E4   8   8   REP #$20          ; Use a 16-bit accumulator.
```

### 08:B3E6

Set the 400-call interval.

```asm
; Source    M   X   Instruction       Interpretation
08:B3E6  16   8   LDA #$0190
08:B3E9  16   8   STA $3A           ; Replace both +$3A and +$3B with $0190.
08:B3EB  16   8   LDA #$F055
08:B3EE  16   8   STA $20           ; Install hitbox $F055.
08:B3F0  16   8   SEP #$20
```

### 08:B3F2

Arm the decrement phase.

```asm
; Source    M   X   Instruction       Interpretation
08:B3F2   8   8   LDA #$02
08:B3F4   8   8   STA $02           ; The first decrement occurs on the next admitted call.
08:B3F6   8   8   LDA #$02
08:B3F8   8   8   JSL $04B967
08:B3FC   8   8   RTS
```

### 08:B3FD

Widen for the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:B3FD   8   8   REP #$20          ; Decrement the entire timer.
```

### 08:B3FF

Subtract one from the timer.

```asm
; Source    M   X   Instruction       Interpretation
08:B3FF  16   8   DEC $3A           ; Restore byte A before testing its low byte.
08:B401  16   8   SEP #$20
```

### 08:B403

Two groups of child attempts.

```asm
; Source    M   X   Instruction       Interpretation
08:B403   8   8   LDA $3A
08:B405   8   8   BNE $08:B40E      ; A zero low byte occurs at $0100 and $0000, decrements 144 and 400.
08:B407   8   8   LDA #$03
08:B409   8   8   STA $3C
08:B40B   8   8   JSR $B5A0         ; Attempt indices 3, 2, 1 and 0 before testing the full word.
08:B40E   8   8   LDA $3A
08:B410   8   8   ORA $3B
08:B412   8   8   BNE $08:B41E      ; Only full zero advances to phase four and selects control four.
08:B414   8   8   LDA #$04
08:B416   8   8   STA $02
08:B418   8   8   LDA #$04
08:B41A   8   8   JSL $04B967
08:B41E   8   8   RTS
```

### 08:B41F

Mode six end marker.

```asm
; Source    M   X   Instruction       Interpretation
08:B41F   8   8   LDA $0F
08:B421   8   8   BPL $08:B42F      ; A negative flag restores the saved column and schedules cleanup.
08:B423   8   8   LDX $0B
08:B425   8   8   LDA $36
08:B427   8   8   STA $7FCDA0,X
08:B42B   8   8   LDA #$04
08:B42D   8   8   STA $01
08:B42F   8   8   RTS
```

### 08:B430

Mode eight global abort.

```asm
; Source    M   X   Instruction       Interpretation
08:B430   8   8   LDA $1F54
08:B433   8   8   CMP #$04
08:B435   8   8   BNE $08:B43A      ; If equal, select primary state four and skip the remaining services.
08:B437   8   8   STA $01
08:B439   8   8   RTL
```

### 08:B43A

Mode eight secondary dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:B43A   8   8   LDX $02
08:B43C   8   8   JSR ($B447,X)     ; Five secondary offsets. All return to refresh and control advancement.
08:B43F   8   8   JSL $02D636
08:B443   8   8   JML $04B94A
```

### 08:B451

Initialize a mode-eight child.

```asm
; Source    M   X   Instruction       Interpretation
08:B451   8   8   LDX $0B
08:B453   8   8   LDA $F071,X       ; The parameter is a byte index into two separate four-byte tables supplying the high velocity bytes.
08:B456   8   8   STA $1B
08:B458   8   8   LDA $F075,X
08:B45B   8   8   STA $1D
08:B45D   8   8   JSL $04BE35
08:B461   8   8   AND #$FF
08:B463   8   8   STA $1A
08:B465   8   8   STA $1C           ; Copy the same random low byte into both velocities.
08:B467   8   8   LDA #$40
08:B469   8   8   STA $1E           ; Set the low acceleration byte to $40.
08:B46B   8   8   LDA #$02
08:B46D   8   8   STA $02
08:B46F   8   8   LDA #$02
08:B471   8   8   STA $26           ; Assign two to both contact bytes.
08:B473   8   8   STA $27
08:B475   8   8   LDA #$03
08:B477   8   8   JSL $04B967
08:B47B   8   8   RTS
```

### 08:B47C

Move until contact bit 2 is reported.

```asm
; Source    M   X   Instruction       Interpretation
08:B47C   8   8   JSL $02D6F8
08:B480   8   8   JSL $04C0F7
08:B484   8   8   LDA $2B
08:B486   8   8   BIT #$03
08:B488   8   8   BEQ $08:B48E      ; Either low side bit zeros the horizontal step.
08:B48A   8   8   STZ $1A
08:B48C   8   8   STZ $1B
08:B48E   8   8   BIT #$04
08:B490   8   8   BEQ $08:B4B9      ; Without bit 2 continue directly to contact.
08:B492   8   8   LDA #$04
08:B494   8   8   STA $02
08:B496   8   8   LDA #$64
08:B498   8   8   STA $20
08:B49A   8   8   LDA #$F0
08:B49C   8   8   STA $21
08:B49E   8   8   LDA $08
08:B4A0   8   8   CLC
08:B4A1   8   8   ADC #$08
08:B4A3   8   8   STA $08           ; Add eight to the low Y byte only.
08:B4A5   8   8   LDA #$B4
08:B4A7   8   8   STA $3A           ; Set lifetime to 180 and window to 30.
08:B4A9   8   8   LDA #$1E
08:B4AB   8   8   STA $3C
08:B4AD   8   8   STZ $3B
08:B4AF   8   8   STZ $26           ; Clear +$26 before the contact call.
08:B4B1   8   8   STZ $3D
08:B4B3   8   8   LDA #$05
08:B4B5   8   8   JSL $04B967
08:B4B9   8   8   JSL $04CB31       ; This call is also reached from the next phase after a failed condition.
08:B4BD   8   8   RTS
```

### 08:B4BE

Test for restraint before the lifetime ends.

```asm
; Source    M   X   Instruction       Interpretation
08:B4BE   8   8   DEC $3A
08:B4C0   8   8   BEQ $08:B4E6      ; Expiry selects exit before contact.
08:B4C2   8   8   JSL $04CB31
08:B4C6   8   8   BEQ $08:B4B9      ; A zero result makes a second contact call at $B4B9.
08:B4C8   8   8   LDA $0A03
08:B4CB   8   8   BIT #$04
08:B4CD   8   8   BEQ $08:B4B9      ; The same fallback applies unless $0A03 bit 2 is set.
08:B4CF   8   8   LDA #$06
08:B4D1   8   8   STA $02           ; Enter substate six without resetting the remaining lifetime.
08:B4D3   8   8   REP #$20
```

### 08:B4D5

Snapshot player coordinates once.

```asm
; Source    M   X   Instruction       Interpretation
08:B4D5  16   8   LDA $09DD
08:B4D8  16   8   STA $7FCD90       ; These backup words are global to the encounter, not private to this child.
08:B4DC  16   8   LDA $09E0
08:B4DF  16   8   STA $7FCD92
08:B4E3  16   8   SEP #$20
```

### 08:B4E5

Return after capture.

```asm
; Source    M   X   Instruction       Interpretation
08:B4E5   8   8   RTS               ; No coordinate restoration until the next retained call.
```

### 08:B4E6

Release into control six.

```asm
; Source    M   X   Instruction       Interpretation
08:B4E6   8   8   LDA #$08
08:B4E8   8   8   STA $02           ; Set secondary state eight before returning to the shared tail.
08:B4EA   8   8   LDA #$06
08:B4EC   8   8   JSL $04B967
08:B4F0   8   8   RTS
```

### 08:B4F1

Restraint checks.

```asm
; Source    M   X   Instruction       Interpretation
08:B4F1   8   8   DEC $3A
08:B4F3   8   8   BEQ $08:B4E6      ; Timeout takes priority over input.
08:B4F5   8   8   JSR $B583
08:B4F8   8   8   BCS $08:B4E6      ; Carry set ends restraint before any player-position write.
08:B4FA   8   8   REP #$20
```

### 08:B4FC

Hold the saved position.

```asm
; Source    M   X   Instruction       Interpretation
08:B4FC  16   8   LDA $7FCD90
08:B500  16   8   STA $09DD         ; Write the two integer words only. Fractions remain untouched.
08:B503  16   8   LDA $7FCD92
08:B507  16   8   STA $09E0
08:B50A  16   8   SEP #$20
```

### 08:B50C

Continue restraint.

```asm
; Source    M   X   Instruction       Interpretation
08:B50C   8   8   RTS               ; Return to shared refresh.
```

### 08:B50D

Mode eight terminal.

```asm
; Source    M   X   Instruction       Interpretation
08:B50D   8   8   LDA $0F
08:B50F   8   8   BPL $08:B515      ; Only a negative flag selects primary state four.
08:B511   8   8   LDA #$04
08:B513   8   8   STA $01
08:B515   8   8   RTS
```

### 08:B516

Release on the next primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:B516   8   8   JML $02D933       ; Tail-call the four-word clear service.
```

### 08:B51A

Turn toward the player at the end of a steering interval.

```asm
; Source    M   X   Instruction       Interpretation
08:B51A   8   8   LDA $3B
08:B51C   8   8   STA $3A
08:B51E   8   8   JSL $04D308       ; Use current projectile coordinates and the player words.
08:B522   8   8   CMP $3C
08:B524   8   8   BNE $08:B52D      ; If the heading already agrees, double the reload and leave velocity alone.
08:B526   8   8   LDA $3B
08:B528   8   8   ASL A
08:B529   8   8   STA $3A
08:B52B   8   8   BRA $08:B54E
```

### 08:B52D

Take a single direction step.

```asm
; Source    M   X   Instruction       Interpretation
08:B52D   8   8   STA $0000
08:B530   8   8   LDA $3C
08:B532   8   8   STA $0002
08:B535   8   8   JSL $02E11F       ; Use the target in absolute $0000 and the old heading in $0002. The helper returns a five-bit result.
08:B539   8   8   STA $3C           ; Save the updated heading, then multiply by four.
08:B53B   8   8   ASL A
08:B53C   8   8   ASL A
08:B53D   8   8   TAX
08:B53E   8   8   REP #$20
```

### 08:B540

Install a new signed velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
08:B540  16   8   LDA $E18E,X
08:B543  16   8   ASL A
08:B544  16   8   STA $1A           ; Double the first vector word for X.
08:B546  16   8   LDA $E190,X
08:B549  16   8   ASL A
08:B54A  16   8   STA $1C           ; Double the second for Y.
08:B54C  16   8   SEP #$20
```

### 08:B54E

Return to flight.

```asm
; Source    M   X   Instruction       Interpretation
08:B54E   8   8   RTS               ; Either the heading or the reload changed.
```

### 08:B54F

Aim at the stored owner.

```asm
; Source    M   X   Instruction       Interpretation
08:B54F   8   8   REP #$30          ; Widen both registers.
```

### 08:B551

Compute the owner direction from four words.

```asm
; Source    M   X   Instruction       Interpretation
08:B551  16  16   LDX $38
08:B553  16  16   LDA $05
08:B555  16  16   STA $0000         ; Place child X and Y in scratch $0000 and $0002.
08:B558  16  16   LDA $08
08:B55A  16  16   STA $0002
08:B55D  16  16   LDA $0005,X
08:B560  16  16   STA $0004         ; Use linked X and Y for $0004 and $0006.
08:B563  16  16   LDA $0008,X
08:B566  16  16   STA $0006
08:B569  16  16   JSL $04D323       ; The direction helper restores the input widths. Keep the low byte after SEP.
08:B56D  16  16   SEP #$30
```

### 08:B56F

Scale the owner direction.

```asm
; Source    M   X   Instruction       Interpretation
08:B56F   8   8   ASL A             ; Two shifts form the four-byte vector index.
08:B570   8   8   ASL A
08:B571   8   8   TAX
08:B572   8   8   REP #$20
```

### 08:B574

Apply the return vector.

```asm
; Source    M   X   Instruction       Interpretation
08:B574  16   8   LDA $E18E,X
08:B577  16   8   ASL A
08:B578  16   8   STA $1A           ; Write both doubled components. This path leaves +$3C untouched.
08:B57A  16   8   LDA $E190,X
08:B57D  16   8   ASL A
08:B57E  16   8   STA $1C
08:B580  16   8   SEP #$20
```

### 08:B582

Return after updating velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:B582   8   8   RTS               ; Both widths are bytes.
```

### 08:B583

Test input activity in discrete windows.

```asm
; Source    M   X   Instruction       Interpretation
08:B583   8   8   LDA $00AD
08:B586   8   8   AND #$0F
08:B588   8   8   BEQ $08:B58C      ; Any low nibble bit in $00AD contributes exactly one, independent of the number of set bits.
08:B58A   8   8   INC $3B
08:B58C   8   8   DEC $3C
08:B58E   8   8   BNE $08:B59C      ; Only test the sample count after the thirtieth decrement.
08:B590   8   8   LDA $3B
08:B592   8   8   CMP #$08
08:B594   8   8   BPL $08:B59E      ; BPL after CMP accepts counts eight through thirty on this bounded path. A shortfall clears the count and restarts the window.
08:B596   8   8   LDA #$1E
08:B598   8   8   STA $3C
08:B59A   8   8   STZ $3B
08:B59C   8   8   CLC               ; Carry clear keeps the position lock.
08:B59D   8   8   RTS
```

### 08:B59E

Input threshold met.

```asm
; Source    M   X   Instruction       Interpretation
08:B59E   8   8   SEC               ; Carry set releases immediately on the window boundary.
08:B59F   8   8   RTS
```

### 08:B5A0

Attempt one of four child allocations.

```asm
; Source    M   X   Instruction       Interpretation
08:B5A0   8   8   REP #$10          ; Also reached on repeats with X already wide.
```

### 08:B5A2

Create another ID $28 without re-entering setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B5A2   8  16   JSL $02D8DE
08:B5A6   8  16   BNE $08:B5EB      ; Failure skips writes but consumes this index.
08:B5A8   8  16   INC $0000,X
08:B5AB   8  16   LDA #$28
08:B5AD   8  16   STA $000A,X
08:B5B0   8  16   LDA #$02
08:B5B2   8  16   STA $0001,X       ; Write primary state two immediately.
08:B5B5   8  16   LDA #$04
08:B5B7   8  16   STA $0012,X
08:B5BA   8  16   LDA #$08
08:B5BC   8  16   STA $0037,X       ; Select mode eight, absent from the initialization table.
08:B5BF   8  16   LDA $18
08:B5C1   8  16   STA $0018,X
08:B5C4   8  16   LDA $16
08:B5C6   8  16   STA $0016,X
08:B5C9   8  16   LDA $11
08:B5CB   8  16   STA $0011,X
08:B5CE   8  16   LDA $3C
08:B5D0   8  16   STA $000B,X       ; Copy the current descending index to child +$0B.
08:B5D3   8  16   REP #$20
```

### 08:B5D5

Position the mode-eight child.

```asm
; Source    M   X   Instruction       Interpretation
08:B5D5  16  16   LDA $05
08:B5D7  16  16   STA $0005,X       ; Inherit integer X only.
08:B5DA  16  16   LDA $08
08:B5DC  16  16   SEC
08:B5DD  16  16   SBC #$000A
08:B5E0  16  16   STA $0008,X       ; Place it ten units above the producer.
08:B5E3  16  16   LDA #$F05A
08:B5E6  16  16   STA $0020,X       ; Install hitbox $F05A.
08:B5E9  16  16   SEP #$20
```

### 08:B5EB

Consume an attempt regardless of success.

```asm
; Source    M   X   Instruction       Interpretation
08:B5EB   8  16   DEC $3C
08:B5ED   8  16   BPL $08:B5A0      ; Loop for remaining indices down through zero. Stop at $FF.
08:B5EF   8  16   SEP #$10
```

### 08:B5F1

Finish the batch.

```asm
; Source    M   X   Instruction       Interpretation
08:B5F1   8   8   RTS               ; No deferred retry for exhausted slots.
```

### 02:E11F

Circular direction adjustment.

```asm
; Source    M   X   Instruction       Interpretation
02:E11F   8   8   PHP               ; Save input widths and flags.
02:E120   8   8   SEP #$20
```

### 02:E122

Choose a one-step decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:E122   8   8   LDA $0000
02:E125   8   8   SEC
02:E126   8   8   SBC $0002
02:E129   8   8   BIT #$0F
02:E12B   8   8   BEQ $02:E137      ; A zero low nibble, including an exact half turn, chooses increment.
02:E12D   8   8   BIT #$10
02:E12F   8   8   BEQ $02:E137      ; Otherwise decrement only if difference bit 4 is set.
02:E131   8   8   LDA $0002
02:E134   8   8   DEC A
02:E135   8   8   BRA $02:E13B
```

### 02:E137

Wrap the adjusted heading.

```asm
; Source    M   X   Instruction       Interpretation
02:E137   8   8   LDA $0002
02:E13A   8   8   INC A
02:E13B   8   8   AND #$1F          ; Keep five bits after increment or decrement.
02:E13D   8   8   PLP               ; Restore caller status.
```

### 02:E13E

Return the heading.

```asm
; Source    M   X   Instruction       Interpretation
02:E13E   8   8   RTL               ; The value is in byte A.
```

### 02:D6F8

Mode-eight acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20          ; Use word velocities and byte magnitudes.
```

### 02:D6FB

Subtract independent acceleration bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Vertical velocity loses unsigned +$1E before movement.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Horizontal velocity loses +$1F, which is not initialized by this child setup.
02:D717  16   8   BRA $02:D78F      ; Jump past the second PHP to use a single saved status.
```

### 02:D78E

Unaccelerated integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21          ; Clear carry and select word A. Accelerated entry reaches this instruction with word A already selected.
```

### 02:D791

Advance horizontal low word.

```asm
; Source    M   X   Instruction       Interpretation
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add velocity to the fraction and low integer byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
```

### 02:D799

Sign-extend the horizontal addition.

```asm
; Source    M   X   Instruction       Interpretation
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Use zero or $FF plus the carried bit from the low word.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Write the high integer byte.
02:D7A4   8   8   REP #$20
```

### 02:D7A6

Advance vertical low word.

```asm
; Source    M   X   Instruction       Interpretation
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the signed step, so a positive value moves upward.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
```

### 02:D7AF

Sign-extend the vertical subtraction.

```asm
; Source    M   X   Instruction       Interpretation
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Select a high byte of zero or $FF without changing carry.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate the low subtraction borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP
```

### 02:D7C1

Complete movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Status restored by PLP for both entries.
```

### 02:D933

Free an ID $28 record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Widen A for four word stores.
```

### 02:D935

Clear only the lifecycle fields.

```asm
; Source    M   X   Instruction       Interpretation
02:D935  16   8   STZ $00           ; Zero +$00 through +$03.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E           ; Also clear +$0E and +$0F.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. This does not initialize every field for the next owner.
02:D93D  16   8   SEP #$20
```

### 02:D93F

Return through the bridge.

```asm
; Source    M   X   Instruction       Interpretation
02:D93F   8   8   RTL               ; A is a byte again.
```

### 80:DD20

Separate type-three caller table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The placed actor has ID $5B in $FA2F. Only its children use $F8D8 here.
```

### 80:FCCE

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCCE   8   8   JSL $0891F2       ; The parent has its own controller in bank $08.
80:FCD2   8   8   RTS
```

### 08:91F2

Parent primary states.

```asm
; Source    M   X   Instruction       Interpretation
08:91F2   8   8   LDX $01
08:91F4   8   8   JMP ($91F7,X)     ; Only setup and the ordinary active state are needed for the child routes.
```

### 08:9226

Parent initialization selector.

```asm
; Source    M   X   Instruction       Interpretation
08:9226   8   8   LDX $02
08:9228   8   8   JMP ($922B,X)     ; The first word reaches shared-state initialization.
```

### 08:9231

Initialize the shared columns and steering reload.

```asm
; Source    M   X   Instruction       Interpretation
08:9231   8   8   LDA $0040
08:9234   8   8   BNE $08:9259      ; Wait for $0040 to clear.
08:9236   8   8   LDA #$02
08:9238   8   8   STA $02
08:923A   8   8   LDX #$0E
08:923C   8   8   LDA $ED5A,X
08:923F   8   8   STA $7FCDA0,X     ; Copy 15 consecutive bytes from DB:$ED5A into $7F:CDA0 through $7F:CDAE.
08:9243   8   8   DEX
08:9244   8   8   BPL $08:923C
08:9246   8   8   LDA #$01
08:9248   8   8   TSB $1F5F
08:924B   8   8   LDA #$08
08:924D   8   8   STA $7FCD94       ; Initial interval eight, decremented at flight creation.
08:9251   8   8   LDA #$1E
08:9253   8   8   STA $39
08:9255   8   8   JSL $04D1CA
08:9259   8   8   RTL
```

### 08:92FE

Parent active table and receiver check.

```asm
; Source    M   X   Instruction       Interpretation
08:92FE   8   8   LDX $02
08:9300   8   8   JSR ($934E,X)     ; Separate the parent +$02 action from the child +$37 mode.
08:9303   8   8   JSL $04CB74
08:9307   8   8   BMI $08:9329      ; Negative result or zero HP requests parent state four.
08:9309   8   8   BNE $08:9315      ; A nonzero nonnegative result takes the hurt continuation.
08:930B   8   8   LDA $27
08:930D   8   8   BEQ $08:9329
08:930F   8   8   JSL $04CB31
08:9313   8   8   BRA $08:9337
```

### 08:9315

Hurt continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:9315   8   8   LDA #$21
08:9317   8   8   JSL $018000       ; Issue control $21 before updating the actor fields.
08:931B   8   8   LDA #$3C
08:931D   8   8   STA $37
08:931F   8   8   LDA #$01
08:9321   8   8   STA $28
08:9323   8   8   LDA #$0E
08:9325   8   8   TRB $11
08:9327   8   8   BRA $08:9337      ; Rejoin the global status write.
```

### 08:9329

Publish the parent state after processing.

```asm
; Source    M   X   Instruction       Interpretation
08:9329   8   8   LDA #$04
08:932B   8   8   STA $01           ; Set state four and clear both selectors.
08:932D   8   8   STZ $02
08:932F   8   8   STZ $03
08:9331   8   8   STZ $3B
08:9333   8   8   JSL $04D1CA
08:9337   8   8   LDA $01
08:9339   8   8   STA $1F54         ; The child abort test reads this copy of +$01.
08:933C   8   8   LDA $02
08:933E   8   8   STA $1F55
08:9341   8   8   LDA $03
08:9343   8   8   STA $1F56
08:9346   8   8   JSL $02D636       ; Submit and advance after publishing the three state bytes.
08:934A   8   8   JML $04B94A
```

### 08:93B0

Column selection in parent action two.

```asm
; Source    M   X   Instruction       Interpretation
08:93B0   8   8   JSL $04C0F7
08:93B4   8   8   LDA $2B
08:93B6   8   8   BIT #$03
08:93B8   8   8   BEQ $08:93BE      ; Horizontal contact clears the lateral velocity.
08:93BA   8   8   STZ $1A
08:93BC   8   8   STZ $1B
08:93BE   8   8   BIT #$04
08:93C0   8   8   BNE $08:93D3      ; Contact mask four selects the column calculation.
08:93C2   8   8   REP #$20
```

### 08:93C4

No contact, check vertical threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:93C4  16   8   LDA $08
08:93C6  16   8   CMP #$07A0        ; Unsigned threshold $07A0.
08:93C9  16   8   SEP #$20
```

### 08:93CB

Defer or divert.

```asm
; Source    M   X   Instruction       Interpretation
08:93CB   8   8   BCC $08:93F3      ; Below threshold return. Otherwise use the alternate action.
08:93CD   8   8   JMP $9930
```

### 08:93D3

Use the sampled column.

```asm
; Source    M   X   Instruction       Interpretation
08:93D3   8   8   JSR $98C1
08:93D6   8   8   BEQ $08:93CD      ; The column read leaves Z set if the value was zero.
08:93D8   8   8   LDA $3D
08:93DA   8   8   BEQ $08:93E0      ; A nonzero parent +$3D selects action $0E with the older sample retained.
08:93DC   8   8   LDA #$0E
08:93DE   8   8   BRA $08:93E8
```

### 08:93E0

Store a first sample and advance.

```asm
; Source    M   X   Instruction       Interpretation
08:93E0   8   8   LDA $7FCD95
08:93E4   8   8   STA $3D           ; Save the first nonzero column in parent +$3D.
08:93E6   8   8   LDA #$0C
08:93E8   8   8   STA $02           ; The second sample path joins at this selector store.
08:93EA   8   8   JSR $98EE
08:93ED   8   8   LDA #$01
08:93EF   8   8   JSL $04B967
08:93F3   8   8   RTS
```

### 08:98C1

Calculate the column index.

```asm
; Source    M   X   Instruction       Interpretation
08:98C1   8   8   REP #$20          ; Use signed offsets with a 16-bit accumulator.
```

### 08:98C3

Choose the positive offset.

```asm
; Source    M   X   Instruction       Interpretation
08:98C3  16   8   LDA $11
08:98C5  16   8   BIT #$0040
08:98C8  16   8   BEQ $08:98CF      ; Bit 6 of parent +$11 selects +16 when set.
08:98CA  16   8   LDA #$0010
08:98CD  16   8   BRA $08:98D2
```

### 08:98CF

Divide the offset by 32.

```asm
; Source    M   X   Instruction       Interpretation
08:98CF  16   8   LDA #$FFF0
08:98D2  16   8   CLC               ; The positive offset joins here.
08:98D3  16   8   ADC $05
08:98D5  16   8   SEC
08:98D6  16   8   SBC #$0A10        ; Subtract $0A10 after adding the signed displacement to X. The five shifts are logical.
08:98D9  16   8   LSR A
08:98DA  16   8   LSR A
08:98DB  16   8   LSR A
08:98DC  16   8   LSR A
08:98DD  16   8   LSR A
08:98DE  16   8   SEP #$20
```

### 08:98E0

Publish the index and read its shared byte.

```asm
; Source    M   X   Instruction       Interpretation
08:98E0   8   8   STA $7FCD96
08:98E4   8   8   TAX               ; Only the low byte is used. There is no local range check.
08:98E5   8   8   LDA $7FCDA0,X
08:98E9   8   8   STA $7FCD95       ; STA preserves the zero flag set by the column read.
08:98ED   8   8   RTS
```

### 08:9483

Parent flight action.

```asm
; Source    M   X   Instruction       Interpretation
08:9483   8   8   LDX $03
08:9485   8   8   JMP ($9488,X)     ; Parent substate two attempts creation, four waits for the signal.
```

### 08:94B5

Prepare the launch marker.

```asm
; Source    M   X   Instruction       Interpretation
08:94B5   8   8   LDA #$02
08:94B7   8   8   STA $03
08:94B9   8   8   STZ $36           ; Clear parent +$36.
08:94BB   8   8   LDA #$04
08:94BD   8   8   JSL $04B967       ; Select control four.
08:94C1   8   8   RTS
```

### 08:94C2

Attempt a launch once on bit 6.

```asm
; Source    M   X   Instruction       Interpretation
08:94C2   8   8   LDA $36
08:94C4   8   8   BNE $08:94D3      ; An existing latch skips the allocation attempt.
08:94C6   8   8   LDA $0F
08:94C8   8   8   BIT #$40
08:94CA   8   8   BEQ $08:94E1      ; Wait for control bit 6.
08:94CC   8   8   JSR $997F
08:94CF   8   8   INC $36           ; Increment the latch even if no free record was found.
08:94D1   8   8   BRA $08:94E1
```

### 08:94D3

Enter the wait phase on a negative control byte.

```asm
; Source    M   X   Instruction       Interpretation
08:94D3   8   8   LDA $0F
08:94D5   8   8   BPL $08:94E1
08:94D7   8   8   LDA #$04
08:94D9   8   8   STA $03           ; Select substate four.
08:94DB   8   8   LDA #$05
08:94DD   8   8   JSL $04B967
08:94E1   8   8   RTS
```

### 08:94E2

Receive the returning child signal.

```asm
; Source    M   X   Instruction       Interpretation
08:94E2   8   8   LDA $36
08:94E4   8   8   BPL $08:94F2      ; A nonnegative latch keeps waiting.
08:94E6   8   8   LDA #$06
08:94E8   8   8   STA $03
08:94EA   8   8   STZ $36           ; On sign set advance the parent phase to six and clear the latch.
08:94EC   8   8   LDA #$06
08:94EE   8   8   JSL $04B967
08:94F2   8   8   RTS
```

### 08:953C

Shared parent wait return.

```asm
; Source    M   X   Instruction       Interpretation
08:953C   8   8   RTS               ; No new child while the control sign is clear.
```

### 08:9565

Parent timed-mode selection.

```asm
; Source    M   X   Instruction       Interpretation
08:9565   8   8   LDA $03
08:9567   8   8   BNE $08:9590      ; A nonzero substate selects the four-call poll.
08:9569   8   8   LDA $0F
08:956B   8   8   BPL $08:953C      ; Wait for negative control flags.
08:956D   8   8   LDA #$02
08:956F   8   8   STA $03
08:9571   8   8   LDA #$04
08:9573   8   8   STA $39           ; Initialize the poll countdown to four.
08:9575   8   8   REP #$20
```

### 08:9577

Prepare the shared transition.

```asm
; Source    M   X   Instruction       Interpretation
08:9577  16   8   LDX #$00
08:9579  16   8   LDA $7FCDC0,X
08:957D  16   8   STA $7FCAC0,X     ; Copy sixteen words into the parent working area, stepping by two.
08:9581  16   8   INX
08:9582  16   8   INX
08:9583  16   8   CPX #$20
08:9585  16   8   BNE $08:9579
08:9587  16   8   SEP #$20
```

### 08:9589

Select parent control $0D.

```asm
; Source    M   X   Instruction       Interpretation
08:9589   8   8   LDA #$0D
08:958B   8   8   JSL $04B967       ; The poll begins on a later call.
08:958F   8   8   RTS
```

### 08:9590

Poll the transition every four calls.

```asm
; Source    M   X   Instruction       Interpretation
08:9590   8   8   DEC $39
08:9592   8   8   BNE $08:95D9      ; A positive remaining count skips the test.
08:9594   8   8   LDA #$04
08:9596   8   8   STA $39           ; Rearm before calling the transition service.
08:9598   8   8   REP #$30
```

### 08:959A

Request the transition step.

```asm
; Source    M   X   Instruction       Interpretation
08:959A  16  16   LDA #$0010
08:959D  16  16   STA $0008
08:95A0  16  16   LDX #$0180
08:95A3  16  16   JSL $02E016       ; Carry survives SEP #$30. Set means the transition has not finished.
08:95A7  16  16   SEP #$30
```

### 08:95A9

Compare the two sampled values.

```asm
; Source    M   X   Instruction       Interpretation
08:95A9   8   8   BCS $08:95D9      ; Only carry clear admits mode selection.
08:95AB   8   8   LDA $7FCD95
08:95AF   8   8   CMP $3D
08:95B1   8   8   BEQ $08:95CB      ; Equal values skip allocation.
08:95B3   8   8   CLC
08:95B4   8   8   ADC $3D
08:95B6   8   8   CMP #$03
08:95B8   8   8   BEQ $08:95C3      ; Unequal sum three selects mode two.
08:95BA   8   8   CMP #$04
08:95BC   8   8   BEQ $08:95C8      ; Sum four selects mode four. The remaining case selects mode six.
08:95BE   8   8   JSR $99EC
08:95C1   8   8   BRA $08:95CB
```

### 08:95C3

Select mode two.

```asm
; Source    M   X   Instruction       Interpretation
08:95C3   8   8   JSR $99C7         ; Call its own wrapper.
08:95C6   8   8   BRA $08:95CB
```

### 08:95C8

Mode four call and common continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:95C8   8   8   JSR $99DA         ; Mode four falls through.
08:95CB   8   8   LDA #$06          ; Regardless of allocation result, switch parent action to six and reset the sample.
08:95CD   8   8   STA $02
08:95CF   8   8   STZ $03
08:95D1   8   8   STZ $3D
08:95D3   8   8   LDA #$03
08:95D5   8   8   JSL $04B967
08:95D9   8   8   RTS
```

### 08:95DA

Alternate parent action shares the selector.

```asm
; Source    M   X   Instruction       Interpretation
08:95DA   8   8   JSR $9565         ; Action $10 reuses the action $0E routine.
08:95DD   8   8   LDA $3D
08:95DF   8   8   BNE $08:95E5      ; Call the extra service only once the sample is zero.
08:95E1   8   8   JSL $04D0C0
08:95E5   8   8   RTS
```

### 02:E0AC

Carry result used by the four-call poll.

```asm
; Source    M   X   Instruction       Interpretation
02:E0AC   8  16   LDA $0008
02:E0AF   8  16   CMP $000A
02:E0B2   8  16   BEQ $02:E0B7      ; If the compared low counts are equal, take the carry-clear exit.
02:E0B4   8  16   PLP               ; Restore the word-width caller before setting carry.
```

### 02:E0B5

Pending transition.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B5  16  16   SEC               ; Set carry after status restoration.
02:E0B6  16  16   RTL
```

### 02:E0B7

Transition complete.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B7   8  16   PLP               ; Restore caller status.
```

### 02:E0B8

Permit the comparison.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B8  16  16   CLC               ; Clear carry after restoring status.
02:E0B9  16  16   RTL
```

### 08:92F6

Parent active entry.

```asm
; Source    M   X   Instruction       Interpretation
08:92F6   8   8   JSL $04D8D5       ; Call two preparation services before using the action selector.
08:92FA   8   8   JSL $02DF64
```

### 08:9393

Parent approach before column sampling.

```asm
; Source    M   X   Instruction       Interpretation
08:9393   8   8   JSL $02D78E
08:9397   8   8   LDA $09DA
08:939A   8   8   CMP #$74
08:939C   8   8   BEQ $08:93B0      ; The action and flag tests may skip the player rectangle comparison.
08:939E   8   8   LDA $0A43
08:93A1   8   8   BNE $08:93B0
08:93A3   8   8   REP #$10
```

### 08:93A5

Explicit player rectangle check.

```asm
; Source    M   X   Instruction       Interpretation
08:93A5   8  16   LDX #$09D8
08:93A8   8  16   JSL $04CC5C       ; The parent supplies $09D8 in word X here.
08:93AC   8  16   SEP #$10
```

### 08:93AE

Contact diversion.

```asm
; Source    M   X   Instruction       Interpretation
08:93AE   8   8   BCS $08:93D0      ; Set carry bypasses the sample.
```

### 08:93D0

Alternate action.

```asm
; Source    M   X   Instruction       Interpretation
08:93D0   8   8   JMP $987F         ; Leave the sampling path.
```

### 08:9490

Parent approach to launch.

```asm
; Source    M   X   Instruction       Interpretation
08:9490   8   8   JSL $02E13F
08:9494   8   8   LDY #$A0
08:9496   8   8   JSL $02DA99
08:949A   8   8   BCS $08:94A2      ; Carry selects movement directly.
08:949C   8   8   JSL $02DAB8
08:94A0   8   8   BCC $08:94B5      ; Carry clear from the second test prepares control four.
08:94A2   8   8   JSL $02D78E
08:94A6   8   8   JSL $04C0F7
08:94AA   8   8   LDA $2B
08:94AC   8   8   BEQ $08:94B4      ; Without terrain contact return. Otherwise choose phase six.
08:94AE   8   8   LDA #$06
08:94B0   8   8   STA $03
08:94B2   8   8   STA $36
08:94B4   8   8   RTS
```

### 04:CB31

Common contact test.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Widen X before reading a possible player address.
```

### 04:CB33

Check contact enable.

```asm
; Source    M   X   Instruction       Interpretation
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; A nonzero +$27 permits further checks.
04:CB37   8  16   JMP $CBBF
```

### 04:CB3A

Primary contact gates.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Skip if submission is zero.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Skip when the global gate is nonzero.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59
04:CB4D   8  16   LDX #$09D8        ; The primary comparison explicitly loads the player address.
04:CB50   8  16   JSL $04CC5C
04:CB54   8  16   BCC $04:CB6F      ; Clear carry returns zero.
04:CB56   8  16   JMP $CD6A
```

### 04:CB59

Alternate record at $0CC8.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require an occupied record and a zero alternate gate.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C
04:CB6A   8  16   BCC $04:CB6F      ; A successful overlap uses a separate response.
04:CB6C   8  16   JMP $CE8F
```

### 04:CB6F

No overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indexes.
```

### 04:CB71

Return zero.

```asm
; Source    M   X   Instruction       Interpretation
04:CB71   8   8   LDA #$00          ; Z is set.
04:CB73   8   8   RTL
```

### 04:CBBF

Contact disabled.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Restore byte widths before returning zero.
```

### 04:CBC1

Zero gate result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBC1   8   8   LDA #$00          ; Set Z with A = 0.
04:CBC3   8   8   RTL
```

### 04:CD65

Non-damaging player overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CD65   8  16   SEP #$10          ; Restore byte indexes.
```

### 04:CD67

Return nonzero.

```asm
; Source    M   X   Instruction       Interpretation
04:CD67   8   8   LDA #$01          ; A = 1 clears Z, allowing the mode-eight restraint test.
04:CD69   8   8   RTL
```

### 04:CD6A

Primary response input.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26
04:CD70   8  16   BEQ $04:CD65      ; Zero +$26 still reports overlap. This is the grounded child path.
04:CD72   8  16   BMI $04:CD65      ; A negative amount uses the same return. Positive amounts continue into the shared damage service.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-dispatch/x3.md`
- `docs/bosses/X3.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3EnemyContact.cs`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`

## Open questions

- The XSharp boss index marks the $5B identity as a candidate. Keep the measured table mapping separate from that name. A failed mode-zero allocation still advances the parent latch, but the complete parent recovery path was not established.
- Bounds on table indices, competing slot use, changes to shared coordinates and external receiver overrides require runtime evidence. Durations below count admitted updates.
- DB-relative interpretations assume the X3 actor data bank $06. There the fifteen initial values cycle through 1, 2, 3. The X positions run from $0A20 through $0BE0 in steps of 32. Runtime DB is independent of the $08 program bank.
- At $08:B2A5 no wide linked address is explicitly loaded for the rectangle helper. The outbound carry trigger is established, its counterpart is unresolved. The later return comparison at $08:B2D2 explicitly loads the parent word.
