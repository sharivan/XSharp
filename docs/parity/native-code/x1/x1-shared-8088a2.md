# X1 — X1 positional requests, signed offsets and the interrupt queue

USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. All 109 indexed calls use JSL $80:88A2. Of those callers, 100 use byte A and byte indices, five use byte A with word indices, and four use word A and word indices. The CPU stores the command low byte and a signed positional parameter derived from the current direct-page owner at +$05 minus player X at $0BAD. Interpret the difference as a wrapped signed word, halve toward negative infinity, then clamp to -127 through 127. The return restores X, Y, accumulator and index widths, and carry. D is unchanged. The low byte of A holds the next write cursor. PLX supplies N and Z. The producer has no rejection test. A gated NMI consumes at most one pair per invocation. The zero-parameter entry at $80:88CD and explicit-Y entry at $80:887F share the ring but skip the position calculation.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current owner D | +$05 | 2 | Live integer X. The byte at +$04, the camera origin, facing and Y are absent from the positional computation. The owner is selected by D at call time. | `80:88AA`, `80:D548`, `87:B77B`, `87:B7A2` |
| Absolute WRAM mirror | $0BAD | 2 | Player integer X. The signed interpretation applies after the word subtraction wraps. | `80:88AD` |
| Absolute WRAM mirror | $0B72 + 2*n | 1 | Command low byte. Valid pair starts are $0B72 through $0B90 in steps of two. The consumer reads the command after the parameter. | `80:88D9`, `80:8892`, `80:8840`, `80:86F1` |
| Absolute WRAM mirror | $0B73 + 2*n | 1 | Adjacent parameter byte through $0B91. The positional entry yields -127 through 127. Other entries may force zero or preserve caller Y low. | `80:88DD`, `80:8896`, `80:883A` |
| Absolute WRAM mirror | $0BA3 | 1 | Even producer cursor shared by both writers. Advance by two modulo 32 after both stores. The producer does not read $0BA4. | `80:88D6`, `80:88E5`, `80:888F`, `80:889E`, `80:8827`, `80:86F7` |
| Absolute WRAM mirror | $0BA4 | 1 | Even consumer cursor. It advances only after publication to the ports. Equality with $0BA3 ends the attempt immediately. | `80:8824`, `80:8863`, `80:86FA` |
| Long WRAM | $7EFFFE | 1 | Expected peer counter. Incremented modulo 256 after the consumer sees a match. Transfer setup also waits on it. | `80:882F`, `80:8836`, `80:86FD` |
| CPU port | $2140 | 1 | Command write. For a dequeued pair this follows the argument and optional control stores. | `80:885B`, `80:8708` |
| CPU port | $2141 | 1 | Receives the odd byte of a pair before command publication. | `80:883D` |
| CPU port | $2142 | 1 | Read for the counter check. Commands at least $F0 also write zero to this address. | `80:882C`, `80:884B`, `80:8855`, `80:8701` |
| CPU port | $2143 | 1 | Commands $F0 through $FD write Y here as well. Commands $FE and $FF supply two. | `80:8850`, `80:8858` |
| Absolute WRAM mirror | $0B9D | 1 | Task-side pending byte. A nonzero value suppresses the consumer call. The scheduler clears it and NMI rearms it. | `80:8188`, `80:8195`, `80:80A1`, `80:80C6`, `80:80CC` |
| Absolute WRAM mirror | $0BA0 | 1 | IRQ-side pending byte. NMI sets it and selected interrupt states clear it. Both pending bytes must be zero for a dequeue attempt. | `80:818B`, `80:8198`, `80:84C6`, `80:84F5`, `80:851F` |
| Absolute WRAM mirror | $0BA2 | 1 | IRQ byte selector. Negative values bypass the table. Offsets zero and two acknowledge, while four and six bypass that store. | `80:84B3`, `80:84C3`, `80:84FA`, `80:8510` |
| Absolute WRAM mirror | $0B9E | 1 | Interrupt count advanced before either gate is tested. | `80:817A` |
| Absolute WRAM mirror | $0B9B | 1 | Task count advanced once per scheduler wait exit. | `80:80A6` |
| Absolute WRAM mirror | $0B9C | 1 | Stage counter. A mask can suppress a request before the positional routine is called. | `84:A4C9`, `82:B0BA` |
| Absolute WRAM mirror | $1F1D | 1 | Incoming weapon ID recorded by the receiver. IDs $19 and $1A select the early punch request. Other actors have their own tests. | `84:9E35`, `84:9E58`, `83:C699`, `81:B679` |
| Receiving actor D | +$27 | 1 | Low-seven HP. A positive subtraction result causes the $11 request even when the selected damage byte is zero. | `84:9E69`, `84:9E75`, `84:9E94`, `84:9EA2` |
| Receiving actor D | +$28 | 1 | Resistance selector masked down from a word before indexing the relative damage table in bank $86. | `84:9E1E`, `84:9E25` |
| Incoming weapon X | +$01 | 1 | Phase stored through the preserved slot pointer. Ordinary survival selects eight, lethal contact six and reflection four. | `84:9E7F`, `84:9E9D`, `84:9EEE` |
| Current owner D | +$0F | 1 | Marker byte on two walking paths. The low two bits select commands $39 through $3B, with zero suppressing a request. | `83:C885`, `83:D4BB` |
| Actor $41 D | +$37 | 1 | Step masked to a byte before doubling for one of the two word rows. | `87:B75E`, `87:B76A` |
| Actor $41 D | +$38 | 2 | Compared to word Y when selecting a side for command $1B. Only the low byte is toggled at loop end. | `87:B737`, `87:B753`, `87:B757`, `87:B5A8`, `87:B5AA` |
| Absolute WRAM mirror | $0000 | 2 | Scratch first stores the endpoint selector. The snapshot replaces it with saved owner X before the second selector load. The producer leaves this word unchanged. | `87:B7C6`, `87:B742`, `87:B7B9`, `87:B69F`, `87:B6BA`, `87:B6CC` |
| Absolute WRAM mirror | $0002 | 2 | Saved owner Y restored with the X word after emission. | `87:B7CB`, `87:B747`, `87:B7BE` |
| Actor $66 D | +$34 | 1 | Remaining delay. A decrement to zero allows the next command or sentinel test. | `88:D3A7`, `88:D3C0` |
| Actor $66 D | +$35 | 1 | Byte offset into the command and delay pairs. The command service preserves X for the adjacent read. The sentinel does not consume a delay. | `88:D3AB`, `88:D3C2`, `88:D3C4` |
| Actor $66 data bank $86 | $D7C7 | 2 | Ten command and delay pairs followed by $FF at $D7DB. The sentinel changes phase without a delay read. Only control flow was reviewed. | `88:D3AD`, `88:D3BD` |
| Player D = $0BA8 | +$87 | 1 | Bit six enables a zero-parameter command during admission. Clearing it precedes the long call. | `81:93D2`, `81:93D8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8885` | `8F 88` | `80` | `80:888F` | `80:8884` | The explicit-Y wrapper skips LDY #$00. |
| `80:C508` | `7F 88 80` | encoded | `80:887F` | `80:C507` | Preserve the supplied parameter at the long entry. |
| `80:9B4D` | `73 88` | `80` | `80:8873` | `80:9B4C` | Near call retaining the low byte of Y. |
| `80:9B52` | `8B 88` | `80` | `80:888B` | `80:9B51` | Near call replacing Y with zero. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Native interrupt trampoline to the CPU-side dispatcher. |
| `80:8191` | `22 88` | `80` | `80:8822` | `80:8190` | The interrupt attempts a single dequeue through a bank-$80 JSR. |
| `80:84BB` | `C3 84` | `80` | `80:84C3` | `80:84B8` | Offset zero acknowledges immediately. |
| `80:84BD` | `CB 84` | `80` | `80:84CB` | `80:84B8` | Offset 2 acknowledges and selects state 4. |
| `80:84BF` | `FF 84` | `80` | `80:84FF` | `80:84B8` | Offset 4 selects state 2 without acknowledgement here. |
| `80:84C1` | `15 85` | `80` | `80:8515` | `80:84B8` | Offset 6 returns directly. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Near dispatch after setting D to the actor record. |
| `80:F975` | `0C FB` | `80` | `80:FB0C` | `80:D55A` | Program-bank actor slot $41 at $F8F3 plus twice the ID. |
| `80:FB0D` | `42 B5 87` | encoded | `87:B542` | `80:FB0C` | Bridge to actor $41 preserving the direct-page owner. |
| `80:F9BF` | `C5 FB` | `80` | `80:FBC5` | `80:D55A` | Program-bank actor slot $66 at $F8F3 plus twice the ID. |
| `80:FBC6` | `B1 D1 88` | encoded | `88:D1B1` | `80:FBC5` | Bridge to actor $66 preserving the direct-page owner. |
| `81:93DD` | `CD 88 80` | encoded | `80:88CD` | `81:93DC` | Zero-parameter JSL preserving the candidate slot address. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Word-index player slot allocator. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Use the overlapping slot with X and Y still wide. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Response $80 requests reflection and emits command $10. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Response $82 changes the shot phase without emitting from this handler. |
| `87:C926` | `D3 82 82` | encoded | `82:82D3` | `87:C925` | First-free short-slot service used before a conditional command. |
| `87:B72A` | `C4 B7` | `87` | `87:B7C4` | `87:B729` | Save the temporary origin for either side. |
| `87:B72D` | `5A B7` | `87` | `87:B75A` | `87:B72C` | Select an owner and child coordinate from the side and step. |
| `87:B79A` | `C4 B7` | `87` | `87:B7C4` | `87:B799` | Save the original position before a fixed-origin request. |
| `87:B7AD` | `B2 B7` | `87` | `87:B7B2` | `87:B7AC` | Send the positional command, then restore the saved origin. |
| `87:BB72` | `58 83 82` | encoded | `82:8358` | `87:BB71` | Allocate the outgoing projectile before selecting command $55. |
| `87:B780` | `D3 82 82` | encoded | `82:82D3` | `87:B77F` | Both outcomes at $87:B783 have byte A and word X. |
| `87:B710` | `D3 82 82` | encoded | `82:82D3` | `87:B70F` | Return with the word side index in Y untouched. |
| `82:8AB1` | `D3 82 82` | encoded | `82:82D3` | `82:8AB0` | Allocate after submitting the single request. |
| `88:D1C5` | `14 D2` | `88` | `88:D214` | `88:D1B3` | Phase two selects the substate dispatcher. |
| `88:D22E` | `52 D3` | `88` | `88:D352` | `88:D216` | Substate six selects the encounter branch. |
| `88:D357` | `5D D3` | `88` | `88:D35D` | `88:D354` | Test encounter state. |
| `88:D359` | `8A D3` | `88` | `88:D38A` | `88:D354` | Wait for the player threshold. |
| `88:D35B` | `9B D3` | `88` | `88:D39B` | `88:D354` | Run the request countdowns. |
| `88:D37A` | `7F 88 80` | encoded | `80:887F` | `88:D379` | Explicit Y entry on the same path as later positional calls. |
| `87:B5D0` | `FE B5` | `87` | `87:B5FE` | `87:B5C8` | Offset zero returns. |
| `87:B5D2` | `DC B5` | `87` | `87:B5DC` | `87:B5C8` | Offset two attempts the initial central request. |
| `87:B5D4` | `E9 B5` | `87` | `87:B5E9` | `87:B5C8` | Offset four runs the timed steps. |
| `87:B5E7` | `7F B7` | `87` | `87:B77F` | `87:B5E6` | Transfer to the center effect path. |
| `87:B5F2` | `EA B6` | `87` | `87:B6EA` | `87:B5F1` | Split the last step from steps zero through six. |
| `87:B6FB` | `9F B6` | `87` | `87:B69F` | `87:B6FA` | First endpoint. |
| `87:B708` | `9F B6` | `87` | `87:B69F` | `87:B707` | Second endpoint. |
| `87:B6C7` | `C4 B7` | `87` | `87:B7C4` | `87:B6C6` | Overwrite the original endpoint scratch with owner coordinates. |
| `87:B6E5` | `B2 B7` | `87` | `87:B7B2` | `87:B6E4` | Reuse the center request path at a different X. |
| `81:B202` | `A2 88 80` | encoded | `80:88A2` | `81:B201` | Actor $0B sends $7D from the current owner position. |
| `81:B68F` | `A2 88 80` | encoded | `80:88A2` | `81:B68E` | Positional request with M8 and X8 preserved. |
| `81:B697` | `A2 88 80` | encoded | `80:88A2` | `81:B696` | Positional request with M8 and X8 preserved. |
| `81:BA5D` | `A2 88 80` | encoded | `80:88A2` | `81:BA5C` | Pool $F3CF ID $08 sends $72 from the current owner position. |
| `81:BB91` | `A2 88 80` | encoded | `80:88A2` | `81:BB90` | Pool $F3CF ID $08 sends $78 from the current owner position. |
| `81:BEBB` | `A2 88 80` | encoded | `80:88A2` | `81:BEBA` | Pool $F3CF ID $08 sends $4C from the current owner position. |
| `81:BEED` | `A2 88 80` | encoded | `80:88A2` | `81:BEEC` | Pool $F3CF ID $08 sends $4C from the current owner position. |
| `81:C31A` | `A2 88 80` | encoded | `80:88A2` | `81:C319` | Actor Planty sends $2F from the current owner position. |
| `81:C8E3` | `A2 88 80` | encoded | `80:88A2` | `81:C8E2` | Actor $08 sends $1E from the current owner position. |
| `81:CAA3` | `A2 88 80` | encoded | `80:88A2` | `81:CAA2` | Launch Octopus sends $1E from the current owner position. |
| `81:DA5C` | `A2 88 80` | encoded | `80:88A2` | `81:DA5B` | Actor $11 sends $23 from the current owner position. |
| `81:DB43` | `A2 88 80` | encoded | `80:88A2` | `81:DB42` | Actor $11 sends $23 from the current owner position. |
| `82:8AAA` | `A2 88 80` | encoded | `80:88A2` | `82:8AA9` | Positional request with M8 and X16 preserved. |
| `82:8D6E` | `A2 88 80` | encoded | `80:88A2` | `82:8D6D` | Actor $19 sends $23 from the current owner position. |
| `82:A377` | `A2 88 80` | encoded | `80:88A2` | `82:A376` | Positional request with M8 and X8 preserved. |
| `82:A702` | `A2 88 80` | encoded | `80:88A2` | `82:A701` | Actor Gulpfer sends $23 from the current owner position. |
| `82:AF38` | `A2 88 80` | encoded | `80:88A2` | `82:AF37` | Actor $21 sends $30 from the current owner position. |
| `82:B0CC` | `A2 88 80` | encoded | `80:88A2` | `82:B0CB` | Positional request with M8 and X8 preserved. |
| `82:B34F` | `A2 88 80` | encoded | `80:88A2` | `82:B34E` | Actor $21 sends $21 from the current owner position. |
| `82:C8B0` | `A2 88 80` | encoded | `80:88A2` | `82:C8AF` | Actor $26 sends $7E from the current owner position. |
| `82:D656` | `A2 88 80` | encoded | `80:88A2` | `82:D655` | Actor $28 sends $21 from the current owner position. |
| `82:D6E2` | `A2 88 80` | encoded | `80:88A2` | `82:D6E1` | Actor $28 sends $25 from the current owner position. |
| `82:D6EF` | `A2 88 80` | encoded | `80:88A2` | `82:D6EE` | Actor $28 sends $25 from the current owner position. |
| `82:D712` | `A2 88 80` | encoded | `80:88A2` | `82:D711` | Actor $28 sends $25 from the current owner position. |
| `82:D73B` | `A2 88 80` | encoded | `80:88A2` | `82:D73A` | Actor $28 sends $25 from the current owner position. |
| `82:DC8E` | `A2 88 80` | encoded | `80:88A2` | `82:DC8D` | Bosspider sends $13 from the current owner position. |
| `82:EA21` | `A2 88 80` | encoded | `80:88A2` | `82:EA20` | Pool $F336 ID $09 sends $22 from the current owner position. |
| `82:F471` | `A2 88 80` | encoded | `80:88A2` | `82:F470` | Pool $F3CF ID $1F sends $1C from the current owner position. |
| `83:A4F8` | `A2 88 80` | encoded | `80:88A2` | `83:A4F7` | Shotgun Ice sends $4C from the current owner position. |
| `83:B7A1` | `A2 88 80` | encoded | `80:88A2` | `83:B7A0` | Armored Armadillo sends $4E from the current owner position. |
| `83:B812` | `A2 88 80` | encoded | `80:88A2` | `83:B811` | Armored Armadillo sends $02 from the current owner position. |
| `83:C6AB` | `A2 88 80` | encoded | `80:88A2` | `83:C6AA` | Positional request with M8 and X8 preserved. |
| `83:C88E` | `A2 88 80` | encoded | `80:88A2` | `83:C88D` | Positional request with M8 and X8 preserved. |
| `83:C8BF` | `A2 88 80` | encoded | `80:88A2` | `83:C8BE` | Positional request with M8 and X8 preserved. |
| `83:C94B` | `A2 88 80` | encoded | `80:88A2` | `83:C94A` | Positional request with M8 and X8 preserved. |
| `83:CA8C` | `A2 88 80` | encoded | `80:88A2` | `83:CA8B` | Positional request with M8 and X8 preserved. |
| `83:CB95` | `A2 88 80` | encoded | `80:88A2` | `83:CB94` | Positional request with M8 and X8 preserved. |
| `83:D016` | `A2 88 80` | encoded | `80:88A2` | `83:D015` | Actor Scrap sends $13 from the current owner position. |
| `83:D4C4` | `A2 88 80` | encoded | `80:88A2` | `83:D4C3` | Positional request with M8 and X8 preserved. |
| `83:D929` | `A2 88 80` | encoded | `80:88A2` | `83:D928` | Positional request with M8 and X8 preserved. |
| `83:E36A` | `A2 88 80` | encoded | `80:88A2` | `83:E369` | Positional request with M8 and X8 preserved. |
| `84:9E66` | `A2 88 80` | encoded | `80:88A2` | `84:9E65` | Positional request with M8 and X16 preserved. |
| `84:9E7A` | `A2 88 80` | encoded | `80:88A2` | `84:9E79` | Positional request with M8 and X16 preserved. |
| `84:9F07` | `A2 88 80` | encoded | `80:88A2` | `84:9F06` | Positional request with M8 and X16 preserved. |
| `84:A4AF` | `A2 88 80` | encoded | `80:88A2` | `84:A4AE` | Actor $57 sends $23 from the current owner position. |
| `84:A4DB` | `A2 88 80` | encoded | `80:88A2` | `84:A4DA` | Positional request with M8 and X8 preserved. |
| `84:AFA5` | `A2 88 80` | encoded | `80:88A2` | `84:AFA4` | Actor $03 sends $46 from the current owner position. |
| `84:B31F` | `A2 88 80` | encoded | `80:88A2` | `84:B31E` | Actor $03 sends $21 from the current owner position. |
| `84:B459` | `A2 88 80` | encoded | `80:88A2` | `84:B458` | Actor $03 sends $45 from the current owner position. |
| `87:8624` | `A2 88 80` | encoded | `80:88A2` | `87:8623` | Actor $4C sends $56 from the current owner position. |
| `87:876C` | `A2 88 80` | encoded | `80:88A2` | `87:876B` | Service 879663 sends $56 from the current owner position. |
| `87:87B9` | `A2 88 80` | encoded | `80:88A2` | `87:87B8` | Service 879663 sends $5C from the current owner position. |
| `87:8929` | `A2 88 80` | encoded | `80:88A2` | `87:8928` | Actor $51 sends $33 from the current owner position. |
| `87:899E` | `A2 88 80` | encoded | `80:88A2` | `87:899D` | Actor $53 sends $34 from the current owner position. |
| `87:8C98` | `A2 88 80` | encoded | `80:88A2` | `87:8C97` | Pool $F3CF ID $34 sends $13 from the current owner position. |
| `87:8D14` | `A2 88 80` | encoded | `80:88A2` | `87:8D13` | Pool $F3CF ID $34 sends $53 from the current owner position. |
| `87:8E8B` | `A2 88 80` | encoded | `80:88A2` | `87:8E8A` | Boomer Kuwanger sends $50 from the current owner position. |
| `87:8EE2` | `A2 88 80` | encoded | `80:88A2` | `87:8EE1` | Boomer Kuwanger sends $50 from the current owner position. |
| `87:934C` | `A2 88 80` | encoded | `80:88A2` | `87:934B` | Actor $0E sends $13 from the current owner position. |
| `87:935B` | `A2 88 80` | encoded | `80:88A2` | `87:935A` | Actor $0E sends $13 from the current owner position. |
| `87:9434` | `A2 88 80` | encoded | `80:88A2` | `87:9433` | Flame Mammoth sends $4D from the current owner position. |
| `87:A012` | `A2 88 80` | encoded | `80:88A2` | `87:A011` | Pool $F3CF ID $28 sends $3E from the current owner position. |
| `87:A6A4` | `A2 88 80` | encoded | `80:88A2` | `87:A6A3` | Actor Hotarion sends $33 from the current owner position. |
| `87:AE32` | `A2 88 80` | encoded | `80:88A2` | `87:AE31` | Actor $3D sends $5E from the current owner position. |
| `87:AE8B` | `A2 88 80` | encoded | `80:88A2` | `87:AE8A` | Actor $3D sends $5F from the current owner position. |
| `87:AEB5` | `A2 88 80` | encoded | `80:88A2` | `87:AEB4` | Actor $3D sends $5D from the current owner position. |
| `87:B43D` | `A2 88 80` | encoded | `80:88A2` | `87:B43C` | Positional request with M16 and X16 preserved. |
| `87:B73F` | `A2 88 80` | encoded | `80:88A2` | `87:B73E` | Positional request with M16 and X16 preserved. |
| `87:B7B6` | `A2 88 80` | encoded | `80:88A2` | `87:B7B5` | Positional request with M16 and X16 preserved. |
| `87:BBB4` | `A2 88 80` | encoded | `80:88A2` | `87:BBB3` | Positional request with M16 and X16 preserved. |
| `87:BDFB` | `A2 88 80` | encoded | `80:88A2` | `87:BDFA` | Positional request with M8 and X8 preserved. |
| `87:C73C` | `A2 88 80` | encoded | `80:88A2` | `87:C73B` | Actor Sky Claw sends $23 from the current owner position. |
| `87:C939` | `A2 88 80` | encoded | `80:88A2` | `87:C938` | Positional request with M8 and X16 preserved. |
| `87:CC69` | `A2 88 80` | encoded | `80:88A2` | `87:CC68` | Actor $5C sends $2A from the current owner position. |
| `87:D08F` | `A2 88 80` | encoded | `80:88A2` | `87:D08E` | Actor $4E sends $44 from the current owner position. |
| `87:DBE2` | `A2 88 80` | encoded | `80:88A2` | `87:DBE1` | Storm Eagle sends $0E from the current owner position. |
| `87:E161` | `A2 88 80` | encoded | `80:88A2` | `87:E160` | Actor $54 sends $57 from the current owner position. |
| `87:E233` | `A2 88 80` | encoded | `80:88A2` | `87:E232` | Actor $54 sends $57 from the current owner position. |
| `87:ED6B` | `A2 88 80` | encoded | `80:88A2` | `87:ED6A` | Actor $5B sends $1E from the current owner position. |
| `87:EE04` | `A2 88 80` | encoded | `80:88A2` | `87:EE03` | Actor $64 sends $1B from the current owner position. |
| `88:8770` | `A2 88 80` | encoded | `80:88A2` | `88:876F` | Sting Chameleon sends $13 from the current owner position. |
| `88:8921` | `A2 88 80` | encoded | `80:88A2` | `88:8920` | Sting Chameleon sends $76 from the current owner position. |
| `88:93C7` | `A2 88 80` | encoded | `80:88A2` | `88:93C6` | Actor $11 sends $18 from the current owner position. |
| `88:944F` | `A2 88 80` | encoded | `80:88A2` | `88:944E` | Actor $11 sends $19 from the current owner position. |
| `88:969F` | `A2 88 80` | encoded | `80:88A2` | `88:969E` | Actor $1A sends $18 from the current owner position. |
| `88:9DBE` | `A2 88 80` | encoded | `80:88A2` | `88:9DBD` | Spark Mandrill sends $13 from the current owner position. |
| `88:9DD4` | `A2 88 80` | encoded | `80:88A2` | `88:9DD3` | Spark Mandrill sends $13 from the current owner position. |
| `88:A31E` | `A2 88 80` | encoded | `80:88A2` | `88:A31D` | Pool $F3CF ID $06 sends $4C from the current owner position. |
| `88:A57B` | `A2 88 80` | encoded | `80:88A2` | `88:A57A` | Positional request with M8 and X8 preserved. |
| `88:A5A1` | `A2 88 80` | encoded | `80:88A2` | `88:A5A0` | Actor Scrap Robo sends $02 from the current owner position. |
| `88:AE6A` | `A2 88 80` | encoded | `80:88A2` | `88:AE69` | Actor $5E sends $13 from the current owner position. |
| `88:B271` | `A2 88 80` | encoded | `80:88A2` | `88:B270` | Actor $5F sends $13 from the current owner position. |
| `88:B6FE` | `A2 88 80` | encoded | `80:88A2` | `88:B6FD` | Actor $61 sends $13 from the current owner position. |
| `88:B77B` | `A2 88 80` | encoded | `80:88A2` | `88:B77A` | Actor $61 sends $13 from the current owner position. |
| `88:B829` | `A2 88 80` | encoded | `80:88A2` | `88:B828` | Actor $61 sends $20 from the current owner position. |
| `88:BA2F` | `A2 88 80` | encoded | `80:88A2` | `88:BA2E` | Actor $61 sends $20 from the current owner position. |
| `88:BC84` | `A2 88 80` | encoded | `80:88A2` | `88:BC83` | Actor $61 sends $21 from the current owner position. |
| `88:BF05` | `A2 88 80` | encoded | `80:88A2` | `88:BF04` | Actor $62 sends $44 from the current owner position. |
| `88:C097` | `A2 88 80` | encoded | `80:88A2` | `88:C096` | Actor $62 sends $20 from the current owner position. |
| `88:C19C` | `A2 88 80` | encoded | `80:88A2` | `88:C19B` | Actor $62 sends $48 from the current owner position. |
| `88:C71F` | `A2 88 80` | encoded | `80:88A2` | `88:C71E` | Actor $65 sends $13 from the current owner position. |
| `88:C8E6` | `A2 88 80` | encoded | `80:88A2` | `88:C8E5` | Actor $65 sends $50 from the current owner position. |
| `88:C91B` | `A2 88 80` | encoded | `80:88A2` | `88:C91A` | Actor $65 sends $47 from the current owner position. |
| `88:CC16` | `A2 88 80` | encoded | `80:88A2` | `88:CC15` | Actor $65 sends $13 from the current owner position. |
| `88:D252` | `A2 88 80` | encoded | `80:88A2` | `88:D251` | Actor $66 sends $0E from the current owner position. |
| `88:D3BA` | `A2 88 80` | encoded | `80:88A2` | `88:D3B9` | Positional request with M8 and X8 preserved. |
| `88:D518` | `A2 88 80` | encoded | `80:88A2` | `88:D517` | Actor $66 sends $03 from the current owner position. |
| `88:D5E5` | `A2 88 80` | encoded | `80:88A2` | `88:D5E4` | Actor $66 sends $21 from the current owner position. |
| `88:E8C8` | `A2 88 80` | encoded | `80:88A2` | `88:E8C7` | Actor $6B sends $44 from the current owner position. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:88A2

Save the caller and form a signed horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:88A2   8   8   PHX               ; PHX and PHY run before any width change. The initial pushes use the caller index width. The common byte entry is shown.
80:88A3   8   8   PHY
80:88A4   8   8   PHP               ; Save P before all arithmetic. Native gameplay uses binary subtraction.
80:88A5   8   8   REP #$20
80:88A7  16   8   SEP #$10          ; Force byte indices after widening A. Word callers already saved the high halves of X and Y.
80:88A9  16   8   PHA               ; Push the entire accumulator, including the hidden high byte on byte-A entry.
80:88AA  16   8   LDA $05           ; Read the integer X from D plus five. D may point to an enemy, projectile or effect. No slot search occurs.
80:88AC  16   8   SEC
80:88AD  16   8   SBC $0BAD         ; Subtract the live player integer X at $0BAD with carry set. The following sign test uses the wrapped difference.
80:88B0  16   8   BPL $80:88C0      ; BPL selects the nonnegative half. There is no overflow correction.
80:88B2  16   8   LSR A             ; On the negative half LSR drops the low bit. Reinsert the sign bit to implement floor division by two.
80:88B3  16   8   ORA #$8000
80:88B6  16   8   CMP #$FF81        ; Keep a signed half-distance of -127 or greater. The word compare cannot overflow in this reduced range.
80:88B9  16   8   BPL $80:88C9
80:88BB  16   8   LDA #$FF81        ; Replace more negative values by $FF81. A result byte $80 cannot be emitted by this path.
80:88BE  16   8   BRA $80:88C9
```

### 80:88C0

Bound the positive half and recover the command.

```asm
; Source    M   X   Instruction       Interpretation
80:88C0  16   8   LSR A             ; Divide the nonnegative word by two.
80:88C1  16   8   CMP #$007F
80:88C4  16   8   BMI $80:88C9      ; A value below 127 skips the replacement. Equality writes the same value.
80:88C6  16   8   LDA #$007F
80:88C9  16   8   TAY               ; Transfer the low eight bits of the clamped word to Y. Negative results occupy $81 through $FF.
80:88CA  16   8   PLA               ; Restore both bytes of A. Only the low byte will be published.
80:88CB  16   8   BRA $80:88D4      ; Use the shared long-call tail, bypassing the zero-parameter setup.
```

### 80:88CD

Compare the zero-parameter long entry.

```asm
; Source    M   X   Instruction       Interpretation
80:88CD   8   8   PHX               ; This entry also saves X, Y and P at their original widths. It never reads the owner or player coordinates.
80:88CE   8   8   PHY
80:88CF   8   8   PHP
80:88D0   8   8   SEP #$10
80:88D2   8   8   LDY #$00          ; Force a neutral parameter and fall through. The join can have either A width.
```

### 80:88D4

Publish two bytes before the write cursor.

```asm
; Source    M   X   Instruction       Interpretation
80:88D4  16   8   SEP #$31          ; Force byte A and indices regardless of incoming A width. This sets carry temporarily. PLP restores the original carry.
80:88D6   8   8   LDX $0BA3         ; Load an even byte offset. There is no comparison to the read cursor.
80:88D9   8   8   STA $0B72,X       ; Store the command byte first.
80:88DC   8   8   TYA
80:88DD   8   8   STA $0B73,X       ; Store the parameter next. The consumer still sees the old write cursor.
80:88E0   8   8   INX               ; Advance one pair using two increments.
80:88E1   8   8   INX
80:88E2   8   8   TXA
80:88E3   8   8   AND #$1E          ; Mask to an even offset modulo 32. Cursor $1E advances to zero.
80:88E5   8   8   STA $0BA3         ; Publish the next write address. A low still contains this offset.
80:88E8   8   8   PLP               ; Restore saved status and both widths before pulling Y and X.
```

### 80:88E9

Return through the long-call stack frame.

```asm
; Source    M   X   Instruction       Interpretation
80:88E9   8   8   PLY               ; Shown for byte indices. A word-index caller pulls two bytes for each register.
80:88EA   8   8   PLX               ; PLX refreshes N and Z from the restored X, overwriting those bits of P. Carry remains the incoming carry.
80:88EB   8   8   RTL               ; RTL returns to the byte after the three-byte operand. There is no success flag.
```

### 80:887F

Compare a caller-supplied parameter.

```asm
; Source    M   X   Instruction       Interpretation
80:887F   8   8   PHX               ; Preserve the caller indices just as at the positional entry.
80:8880   8   8   PHY
80:8881   8   8   PHP
80:8882   8   8   SEP #$30          ; Take only the low bytes of A and Y. This path does not clamp Y.
80:8884   8   8   JSR $888F         ; A short call enters the other ring writer after its zero-parameter setup.
80:8887   8   8   PLP               ; Restore the original widths and carry.
```

### 80:8888

Restore the explicit-parameter caller.

```asm
; Source    M   X   Instruction       Interpretation
80:8888   8   8   PLY
80:8889   8   8   PLX               ; N and Z again reflect the restored X.
80:888A   8   8   RTL
```

### 80:888B

Use the local short-call ring writer.

```asm
; Source    M   X   Instruction       Interpretation
80:888B   8   8   SEP #$30          ; Force byte registers for local callers.
80:888D   8   8   LDY #$00          ; Clear the parameter when entering here. Calls to $888F preserve the supplied low byte instead.
80:888F   8   8   LDX $0BA3         ; Read the same write cursor as $88D6.
80:8892   8   8   STA $0B72,X       ; Write command at the even byte.
80:8895   8   8   TYA
80:8896   8   8   STA $0B73,X       ; Write Y at the adjacent odd byte.
80:8899   8   8   INX
80:889A   8   8   INX
80:889B   8   8   TXA
80:889C   8   8   AND #$1E          ; Keep an even offset in the same 32-byte ring.
80:889E   8   8   STA $0BA3         ; Write the cursor last. A near caller receives the cursor in A, X advanced twice and the current Y. This return uses RTS.
80:88A1   8   8   RTS
```

### 80:8867

Enter the local writer with fixed command $FF.

```asm
; Source    M   X   Instruction       Interpretation
80:8867   8   8   SEP #$30          ; Use the low Y parameter supplied by the caller and branch directly to $888F.
80:8869   8   8   LDA #$FF
80:886B   8   8   BRA $80:888F
```

### 80:886D

Enter the local writer with fixed command $FE.

```asm
; Source    M   X   Instruction       Interpretation
80:886D   8   8   SEP #$30          ; Use the low Y parameter supplied by the caller and branch directly to $888F.
80:886F   8   8   LDA #$FE
80:8871   8   8   BRA $80:888F
```

### 80:8873

Enter the local writer with fixed command $F6.

```asm
; Source    M   X   Instruction       Interpretation
80:8873   8   8   SEP #$30          ; Use the low Y parameter supplied by the caller and branch directly to $888F.
80:8875   8   8   LDA #$F6
80:8877   8   8   BRA $80:888F
```

### 80:8879

Enter the local writer with fixed command $F0.

```asm
; Source    M   X   Instruction       Interpretation
80:8879   8   8   SEP #$30          ; Use the low Y parameter supplied by the caller and branch directly to $888F.
80:887B   8   8   LDA #$F0
80:887D   8   8   BRA $80:888F
```

### 80:C503

Pass an explicit pair from the pause path.

```asm
; Source    M   X   Instruction       Interpretation
80:C503   8   8   LDY #$FF          ; Supply Y = $FF. The positional calculation is skipped.
80:C505   8   8   LDA #$FE
80:C507   8   8   JSL $80887F       ; Emit $FE with that argument.
80:C50B   8   8   LDA $21           ; Reload the local byte before testing it. No acknowledgement is checked.
80:C50D   8   8   BEQ $80:C51A
```

### 80:9B45

Append two records in order through short bank-$80 calls.

```asm
; Source    M   X   Instruction       Interpretation
80:9B45   8   8   LDA $1F0B
80:9B48   8   8   BEQ $80:9B85      ; Zero skips the two requests here.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873         ; Fixed $F6 with argument four.
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B         ; Submit $F1 through the zero-parameter entry. The writer does not wait for the first entry to drain.
```

### 80:801B

Identify the usual data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; The main bank setup supplies $86. The low WRAM mirror serves the absolute queue and player references.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 00:FFA4

Follow the native NMI vector through bank zero.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The word at $00:FFEA selects this mirror. The long jump establishes program bank $80.
```

### 80:8168

Gate the near consumer from the native interrupt.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; REP forces word registers and binary mode regardless of the interrupted caller.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; D becomes zero in the interrupt context.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; DBR becomes $80 from the program bank. Its low WRAM addresses reach the same ring.
80:8175  16  16   SEP #$30          ; Use byte registers for the dispatch and pending flags.
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E         ; Advance the interrupt counter even on a skipped consumer call.
80:817D   8   8   LDA $4210
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100
80:8185   8   8   JSR $83D9
80:8188   8   8   LDA $0B9D
80:818B   8   8   ORA $0BA0         ; Both pending bytes must be zero.
80:818E   8   8   BNE $80:8193      ; A nonzero result skips this drain opportunity.
80:8190   8   8   JSR $8822         ; Program bank $80 supplies the high address byte for JSR $8822.
80:8193   8   8   LDA #$FF
80:8195   8   8   STA $0B9D         ; Set both pending bytes to $FF even if no request was consumed.
80:8198   8   8   STA $0BA0
```

### 80:8822

Test both cursors, then the peer counter.

```asm
; Source    M   X   Instruction       Interpretation
80:8822   8   8   SEP #$30          ; The consumer always selects byte registers.
80:8824   8   8   LDX $0BA4         ; Use the read cursor as an even byte index.
80:8827   8   8   CPX $0BA3
80:882A   8   8   BEQ $80:8866      ; Equal cursors are treated as empty. No separate full indicator is checked.
80:882C   8   8   LDA $2142
80:882F   8   8   CMP $7EFFFE       ; Compare the port with the expected counter in long WRAM.
80:8833   8   8   BNE $80:8866      ; On a mismatch return without touching the read cursor.
80:8835   8   8   INC A             ; Advance the expected byte modulo 256 on success.
80:8836   8   8   STA $7EFFFE
80:883A   8   8   LDY $0B73,X       ; Read the odd parameter at the old cursor and write it to $2141 first.
80:883D   8   8   STY $2141
80:8840   8   8   LDA $0B72,X       ; Read the command byte second.
80:8843   8   8   CMP #$F0
80:8845   8   8   BCC $80:885B      ; Below $F0 proceed directly to command publication.
80:8847   8   8   CMP #$FE
80:8849   8   8   BCC $80:8855      ; For $F0 through $FD also initialize the two control ports with the parameter.
80:884B   8   8   STZ $2142         ; For $FE and $FF clear $2142 and put two into $2143. The original parameter has already reached $2141.
80:884E   8   8   LDY #$02
80:8850   8   8   STY $2143
80:8853   8   8   BRA $80:885B
```

### 80:8855

Publish the command and advance one pair.

```asm
; Source    M   X   Instruction       Interpretation
80:8855   8   8   STZ $2142         ; For $F0 through $FD the additional port receives the original Y argument.
80:8858   8   8   STY $2143
80:885B   8   8   STA $2140         ; All successful paths write the command here.
80:885E   8   8   INX
80:885F   8   8   INX
80:8860   8   8   TXA
80:8861   8   8   AND #$1E          ; Advance by two and keep only bits one through four.
80:8863   8   8   STA $0BA4         ; Publish the new read cursor after the port stores.
80:8866   8   8   RTS               ; The return has no loop to fetch a second pair.
```

### 80:86EB

Recognize the queue reset in transfer setup.

```asm
; Source    M   X   Instruction       Interpretation
80:86EB   8  16   TXA               ; The preceding setup has byte A and word X. TXA tests only the low index byte.
80:86EC   8  16   BEQ $80:870B      ; Zero bypasses this clear and handshake.
80:86EE   8  16   LDX #$001F        ; Start at byte 31. Decrement through zero to clear all 16 command and parameter pairs.
80:86F1   8  16   STZ $0B72,X
80:86F4   8  16   DEX
80:86F5   8  16   BPL $80:86F1
80:86F7   8  16   STZ $0BA3         ; Reset both cursors after clearing the ring.
80:86FA   8  16   STZ $0BA4
80:86FD   8  16   LDA $7EFFFE
80:8701   8  16   CMP $2142         ; Wait for equality here. The interrupt consumer instead returns on mismatch.
80:8704   8  16   BNE $80:8701
80:8706   8  16   LDA $02
80:8708   8  16   STA $2140         ; Publish the separately saved control byte directly.
```

### 80:80B9

Identify a task-side acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60          ; The $60 final-task case uses the second clear site.
80:80C0   8   8   BEQ $80:80CC
80:80C2   8   8   CPX #$70          ; Other tasks continue scanning until the $70 limit.
80:80C4   8   8   BNE $80:80AB
80:80C6   8   8   STZ $0B9D         ; Clear the task-side pending byte and rejoin the wait.
80:80C9   8   8   JMP $8099
```

### 80:80CC

Acknowledge before dispatch of the final task.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D         ; Clear $0B9D before examining the final task record.
```

### 80:84C3

Identify the IRQ-side acknowledgement path.

```asm
; Source    M   X   Instruction       Interpretation
80:84C3   8   8   STZ $0BA2
80:84C6   8   8   STZ $0BA0         ; This IRQ state clears $0BA0. The task-side byte is separate.
80:84C9   8   8   BRA $80:8524
```

### 80:8517

Acknowledge on the alternate IRQ path.

```asm
; Source    M   X   Instruction       Interpretation
80:8517   8   8   LDA $0BA5
80:851A   8   8   AND #$17
80:851C   8   8   STA $212C
80:851F   8   8   STZ $0BA0         ; This path also clears $0BA0.
80:8522   8   8   BRA $80:8524
```

### 80:8524

Return to the interrupted code.

```asm
; Source    M   X   Instruction       Interpretation
80:8524   8   8   REP #$30          ; Use word pulls for the saved interrupt context. RTI restores its own P.
80:8526  16  16   PLB
80:8527  16  16   PLD
80:8528  16  16   PLY
80:8529  16  16   PLX
80:852A  16  16   PLA
80:852B  16  16   RTI
```

### 80:8099

Distinguish task scheduling from the raw interrupt count.

```asm
; Source    M   X   Instruction       Interpretation
80:8099   8   8   REP #$10
80:809B   8  16   LDX #$02FF
80:809E   8  16   TXS
80:809F   8  16   SEP #$30          ; Use byte registers for the wait and task index.
80:80A1   8   8   LDA $0B9D         ; Poll the task-side pending flag.
80:80A4   8   8   BEQ $80:80A1
80:80A6   8   8   INC $0B9B         ; Advance the accepted task counter after leaving the wait.
80:80A9   8   8   LDX #$00
```

### 80:84A1

Route IRQ acknowledgement by a byte selector.

```asm
; Source    M   X   Instruction       Interpretation
80:84A1   8   8   REP #$38          ; Save the interrupted context with word registers.
80:84A3  16  16   PHA
80:84A4  16  16   PHX
80:84A5  16  16   PHY
80:84A6  16  16   PHD
80:84A7  16  16   PHB
80:84A8  16  16   LDA #$0000
80:84AB  16  16   TCD
80:84AC  16  16   PHK
80:84AD  16  16   PLB
80:84AE  16  16   SEP #$30          ; Select byte registers for the current IRQ state.
80:84B0   8   8   LDA $4211
80:84B3   8   8   LDX $0BA2
80:84B6   8   8   BMI $80:8517      ; A negative state bypasses the table and still acknowledges.
80:84B8   8   8   JMP ($84BB,X)     ; Nonnegative even offsets select bank-$80 words. Cases 4 and 6 do not clear $0BA0.
```

### 80:84CB

Acknowledge IRQ selector two.

```asm
; Source    M   X   Instruction       Interpretation
80:84CB   8   8   LDA $4211
80:84CE   8   8   LDA #$A0
80:84D0   8   8   STA $4207
80:84D3   8   8   LDA $00C4
80:84D6   8   8   STA $210E
80:84D9   8   8   LDA $00C5
80:84DC   8   8   STA $210E
80:84DF   8   8   REP #$20          ; Widen A for the compare adjustment.
80:84E1  16   8   LDA $1F2A
80:84E4  16   8   SEC
80:84E5  16   8   SBC $1E50
80:84E8  16   8   CMP #$00E0
80:84EB  16   8   BCC $80:84F0
80:84ED  16   8   LDA #$00E8
80:84F0  16   8   STA $4209
80:84F3  16   8   SEP #$20          ; Restore byte A before the gate store.
80:84F5   8   8   STZ $0BA0         ; Clear the IRQ-side pending byte.
80:84F8   8   8   LDA #$04
80:84FA   8   8   STA $0BA2         ; Advance the IRQ selector to four.
80:84FD   8   8   BRA $80:8524
```

### 80:84FF

Skip acknowledgement on selector four.

```asm
; Source    M   X   Instruction       Interpretation
80:84FF   8   8   LDA $4211
80:8502   8   8   LDA $1E50
80:8505   8   8   STA $210E
80:8508   8   8   LDA $1E51
80:850B   8   8   STA $210E
80:850E   8   8   LDA #$02
80:8510   8   8   STA $0BA2         ; Rearm selector two and leave the pending byte as it was.
80:8513   8   8   BRA $80:8524
```

### 80:8515

Skip acknowledgement on selector six.

```asm
; Source    M   X   Instruction       Interpretation
80:8515   8   8   BRA $80:8524      ; Branch directly to register restoration.
```

### 80:D500

Anchor D in the normal enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Select the first 64-byte enemy record.
80:D505  16   8   TCD               ; TCD establishes the owner for local fields.
80:D506  16   8   SEP #$30          ; Use byte A and indices before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Only occupied slots reach the actor.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step $40 through the pool ending before $1228.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Preserve owner D through the enemy bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the prior integer X. The positional command later reads the current +$05 instead.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Double the local ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use program bank $80 for the selected word.
```

### 80:FB0C

Enter actor $41 with D still on its record.

```asm
; Source    M   X   Instruction       Interpretation
80:FB0C   8   8   JSL $87B542       ; A long call invokes the actor and RTS returns to the sweep.
80:FB10   8   8   RTS
```

### 80:FBC5

Enter actor $66 with D still on its record.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $88D1B1       ; A long call invokes the actor and RTS returns to the sweep.
80:FBC9   8   8   RTS
```

### 81:93A8

Retain an allocation address for a neutral request.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35           ; Apply count and admission guards before allocation.
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; The allocation service returns byte A and word X.
```

### 81:93C4

Observe the zero-parameter entry with live word X.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Failure skips commitment.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87           ; Only bit six of the control byte requests the extra command.
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD       ; The player sends $17 through $88CD while X is a word. This entry does not need D for positioning.
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A later veto can still skip activation.
81:93E6   8  16   INC $35
81:93E8   8  16   INC $0000,X       ; The slot address in X must be preserved for this indexed store.
81:93EB   8  16   STZ $000B,X
```

### 84:9B43

Keep D on the receiver while scanning incoming player slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Set word indices for the weapon slot search.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30           ; A nonzero receiver cooldown prevents the test.
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228        ; X is the incoming weapon address. D continues to identify the receiver.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X       ; Reject a weapon with its own exclusion byte set.
84:9B62   8  16   BNE $84:9B6D
84:9B64   8  16   JSL $849C0E       ; Carry set admits the overlap.
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; Continue directly into the response lookup with this weapon.
```

### 84:9E10

Resolve the damage row and the special response table.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Read the weapon ID separately from D.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Select a relative row in bank $86 by twice the low resistance selector.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID. Y holds the response index during the regular requests.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the incoming ID for the punch test.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; A nonnegative response is an ordinary damage byte.
84:9E43   8  16   BPL $84:9E53
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; A high-bit response uses an even byte offset into the bank-$84 handler words.
84:9E4E   8  16   LDX $0000         ; Recover X from scratch after a special response.
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Relate the incoming weapon ID to both ordinary requests.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero ordinary damage clears the result but still reaches the HP subtraction.
84:9E58   8  16   LDA $1F1D         ; Classify incoming IDs $19 and $1A.
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2       ; Both punch IDs issue $3C before HP subtraction. D supplies the receiver X position. The parameter is unrelated to the weapon position in X.
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; The row offset in Y survived the long call. Reloaded HP and SEC make the returned cursor and carry irrelevant.
84:9E71   8  16   BMI $84:9E94      ; Negative and zero results skip the second request.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2       ; Positive remaining HP emits $11 even if $3C was already issued or ordinary damage was zero.
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Use the preserved full X slot address to set phase eight.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Raise the shot exclusion gate unless ID $1D.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Skip the ordinary survival request on lethal contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Zero HP and set the main result to $FF.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set phase six on the incoming weapon.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark receiver status at the common join.
```

### 84:9EE9

Compare the reflection response.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Schedule weapon phase four.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Exclude ordinary reflected shots.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Mark the secondary result before the call.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Send $10 and return immediately. The response is carried separately in scratch.
84:9F0A   8  16   RTS
```

### 84:9F0B

Select phase eight without this positional request.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; The alternate special handler writes the phase and returns.
84:9F13   8  16   RTS
```

### 80:80AB

Advance past tasks that are not ready.

```asm
; Source    M   X   Instruction       Interpretation
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; An immediately runnable record bypasses the scan advance here.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9
80:80B5   8   8   DEC $31,X
80:80B7   8   8   BEQ $80:80E9      ; A delay reaching zero also bypasses it.
```

### 83:C699

Choose the armored hit command by incoming ID.

```asm
; Source    M   X   Instruction       Interpretation
83:C699   8   8   LDA $1F1D         ; This value is the source ID from the collision response.
83:C69C   8   8   CMP #$19
83:C69E   8   8   BEQ $83:C6A4      ; ID $19 and $1A converge on command $3C.
83:C6A0   8   8   CMP #$1A
83:C6A2   8   8   BNE $83:C6A8
83:C6A4   8   8   LDA #$3C
83:C6A6   8   8   BRA $83:C6AA      ; Skip the alternate load while retaining A.
```

### 83:C6A8

Issue armored hit feedback, then initialize recoil.

```asm
; Source    M   X   Instruction       Interpretation
83:C6A8   8   8   LDA #$09          ; Other incoming IDs select $09.
83:C6AA   8   8   JSL $8088A2       ; Both arms use the same JSL with D on the receiver.
83:C6AE   8   8   LDA #$06
83:C6B0   8   8   STA $35           ; Start the six-count timer independently of the returned cursor.
83:C6B2   8   8   LDA #$05
83:C6B4   8   8   STA $28
83:C6B6   8   8   LDA #$02
83:C6B8   8   8   STA $32
```

### 83:C881

Derive the armored walk request after sequence advance.

```asm
; Source    M   X   Instruction       Interpretation
83:C881   8   8   JSL $848EEA       ; Advance before reading the marker.
83:C885   8   8   LDA $0F
83:C887   8   8   AND #$03
83:C889   8   8   BEQ $83:C891      ; The low two bits must be nonzero.
83:C88B   8   8   ORA #$38          ; Merge $38, giving $39, $3A or $3B.
83:C88D   8   8   JSL $8088A2       ; Return directly after issuing the selected request.
83:C891   8   8   RTS
```

### 83:C892

Gate the jump request on first entry.

```asm
; Source    M   X   Instruction       Interpretation
83:C892   8   8   LDX $03
83:C894   8   8   BNE $83:C8D1      ; A continuing action skips the call.
83:C896   8   8   INC $03
83:C898   8   8   LDA $10
83:C89A   8   8   BMI $83:C8B0      ; A forced branch skips the random direction test.
83:C89C   8   8   JSL $849086
83:C8A0   8   8   AND #$01
83:C8A2   8   8   BNE $83:C8B0
83:C8A4   8   8   REP #$20          ; Widen A only for the horizontal negation.
83:C8A6  16   8   LDA $1A
83:C8A8  16   8   EOR #$FFFF
83:C8AB  16   8   INC A
83:C8AC  16   8   STA $1A
83:C8AE  16   8   SEP #$20          ; Return to byte A before setting the jump velocity.
83:C8B0   8   8   LDA #$80
83:C8B2   8   8   TRB $10
83:C8B4   8   8   LDA #$53
83:C8B6   8   8   STA $1C
83:C8B8   8   8   LDA #$05
83:C8BA   8   8   STA $1D           ; The upward speed is $0553.
83:C8BC   8   8   LDA #$38
83:C8BE   8   8   JSL $8088A2       ; Send $38 before setting the timer and selecting the new sequence.
83:C8C2   8   8   LDA #$08
83:C8C4   8   8   STA $2F
83:C8C6   8   8   LDA #$0C
83:C8C8   8   8   JSR $CD18
83:C8CB   8   8   LDA #$03
83:C8CD   8   8   JSL $848F07
```

### 83:C930

Start the dash once.

```asm
; Source    M   X   Instruction       Interpretation
83:C930   8   8   LDX $03
83:C932   8   8   BNE $83:C958      ; A nonzero substate skips the request.
83:C934   8   8   INC $03
83:C936   8   8   REP #$20
83:C938  16   8   LDA #$0400
83:C93B  16   8   BIT $32
83:C93D  16   8   BVS $83:C942
83:C93F  16   8   LDA #$FC00
83:C942  16   8   STA $1A           ; Write a signed $0400 speed magnitude.
83:C944  16   8   SEP #$20          ; Return to byte A.
83:C946   8   8   STZ $31
83:C948   8   8   LDA #$3B
83:C94A   8   8   JSL $8088A2       ; Send $3B before the $40 countdown.
83:C94E   8   8   LDA #$40
83:C950   8   8   STA $34
83:C952   8   8   LDA #$06
83:C954   8   8   JSL $848F07
83:C958   8   8   JSR $CDB3         ; Rejoin the continuing action here.
```

### 83:CA79

Issue the landing request after the auxiliary call.

```asm
; Source    M   X   Instruction       Interpretation
83:CA79   8   8   LDX $03
83:CA7B   8   8   BNE $83:CA9D      ; Skip setup on later visits.
83:CA7D   8   8   INC $03
83:CA7F   8   8   LDX #$02
83:CA81   8   8   LDY #$01
83:CA83   8   8   LDA #$0A
83:CA85   8   8   JSL $84A33C       ; Use the supplied byte arguments for the auxiliary call.
83:CA89   8   8   LDA #$39
83:CA8B   8   8   JSL $8088A2       ; The request is unconditional after the call.
83:CA8F   8   8   STZ $2F           ; Clear the timer without testing the write cursor.
83:CA91   8   8   JSR $CD41
83:CA94   8   8   JSR $CD6C
83:CA97   8   8   LDA #$04
83:CA99   8   8   JSL $848F07
```

### 83:CB7E

Qualify a separate outgoing punch request.

```asm
; Source    M   X   Instruction       Interpretation
83:CB7E  16   8   SEP #$20
83:CB80   8   8   LDA #$03
83:CB82   8   8   LDX $0A
83:CB84   8   8   CPX #$67          ; The actor ID selects the contact value.
83:CB86   8   8   BNE $83:CB8A
83:CB88   8   8   LDA #$06
83:CB8A   8   8   STA $26
83:CB8C   8   8   JSL $849B03
83:CB90   8   8   BEQ $83:CB98      ; A zero result skips the punch request.
83:CB92   8   8   LDA #$3C
83:CB94   8   8   JSL $8088A2       ; Send $3C only after a nonzero contact result.
83:CB98   8   8   LDA #$3B          ; Restore the local descriptor on both paths.
83:CB9A   8   8   STA $20
83:CB9C   8   8   LDA #$CF
83:CB9E   8   8   STA $21
83:CBA0   8   8   LDA #$01
83:CBA2   8   8   STA $26
83:CBA4   8   8   RTS
```

### 83:E33F

Connect a Compressor impact to the hold transition.

```asm
; Source    M   X   Instruction       Interpretation
83:E33F   8   8   SEP #$20
83:E341   8   8   DEC $35
83:E343   8   8   BNE $83:E39B      ; The countdown must expire before movement.
83:E345   8   8   LDA #$01
83:E347   8   8   STA $35
83:E349   8   8   JSL $8281E8
83:E34D   8   8   LDA $2C
83:E34F   8   8   AND #$7F
83:E351   8   8   BEQ $83:E357      ; The local mask selects the carry service.
83:E353   8   8   JSL $82C70E
83:E357   8   8   JSL $8491BE
83:E35B   8   8   LDA $2E
83:E35D   8   8   CMP #$00
83:E35F   8   8   BEQ $83:E39B      ; No support skips the impact request.
83:E361   8   8   LDA #$10
83:E363   8   8   JSL $84A333
83:E367   8   8   LDA #$3D
83:E369   8   8   JSL $8088A2       ; Issue $3D after the auxiliary call and before entering phase eight.
83:E36D   8   8   LDA #$08
83:E36F   8   8   STA $01
83:E371   8   8   LDA #$2C
83:E373   8   8   STA $35           ; The hold count starts at $2C.
83:E375   8   8   LDA #$01
```

### 83:D90E

Trace the Crag Man first landing.

```asm
; Source    M   X   Instruction       Interpretation
83:D90E   8   8   JSL $8281E8
83:D912   8   8   JSL $8491BE
83:D916   8   8   LDA $2B
83:D918   8   8   AND #$04
83:D91A   8   8   BEQ $83:D94A      ; Require contact bit two.
83:D91C   8   8   LDA #$06
83:D91E   8   8   JSL $848F07
83:D922   8   8   LDA #$06
83:D924   8   8   STA $01           ; Commit to phase six.
83:D926   8   8   LDA #$20
83:D928   8   8   JSL $8088A2       ; Send $20 before modifying the vertical velocity.
83:D92C   8   8   REP #$20          ; Widen A after return. The next load discards the cursor.
83:D92E  16   8   LDA $1C
83:D930  16   8   EOR #$FFFF
83:D933  16   8   INC A
83:D934  16   8   LSR A
83:D935  16   8   LSR A
83:D936  16   8   STA $1C           ; Store the negated word shifted right twice.
83:D938  16   8   SEP #$20
83:D93A   8   8   STZ $3A
```

### 87:BDF0

Trace Flame Pillar emergence.

```asm
; Source    M   X   Instruction       Interpretation
87:BDF0   8   8   DEC $33
87:BDF2   8   8   BNE $87:BE14      ; Only the expiry visit sends a request.
87:BDF4   8   8   LDA #$04
87:BDF6   8   8   STA $01
87:BDF8   8   8   LDA #$3F
87:BDFA   8   8   JSL $8088A2       ; Submit $3F after the phase change.
87:BDFE   8   8   REP #$20
87:BE00  16   8   LDA #$0100
87:BE03  16   8   STA $1C           ; Install $0100 upward speed without moving in this block.
87:BE05  16   8   SEP #$20
87:BE07   8   8   LDA #$80
87:BE09   8   8   STA $1E
87:BE0B   8   8   LDA #$00
87:BE0D   8   8   JSL $848F07
87:BE11   8   8   JMP $BE36
```

### 82:A35C

Trace the Gulpfer lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
82:A35C   8   8   JSL $849B43
82:A360   8   8   BEQ $82:A39D      ; Skip on a miss.
82:A362   8   8   LDA $27
82:A364   8   8   AND #$7F
82:A366   8   8   BNE $82:A399      ; A positive low-seven HP result skips this setup.
82:A368   8   8   LDA #$0A
82:A36A   8   8   STA $01
82:A36C   8   8   STZ $03
82:A36E   8   8   LDA #$07
82:A370   8   8   JSL $848F07
82:A374   8   8   LDA #$23
82:A376   8   8   JSL $8088A2       ; After sequence seven send $23.
82:A37A   8   8   LDA $3E           ; The next test reads the local ownership byte, so the ring cursor is discarded.
82:A37C   8   8   BEQ $82:A384
82:A37E   8   8   JSL $849FAD
82:A382   8   8   STZ $3E
```

### 83:D4B3

Compare a second marker-dependent walking request.

```asm
; Source    M   X   Instruction       Interpretation
83:D4B3   8   8   JSL $82823E
83:D4B7   8   8   JSL $848EEA
83:D4BB   8   8   LDA $0F
83:D4BD   8   8   AND #$03
83:D4BF   8   8   BEQ $83:D4C7      ; A zero marker pair suppresses the request.
83:D4C1   8   8   ORA #$38
83:D4C3   8   8   JSL $8088A2       ; The same $38 OR low bits pattern issues $39 through $3B.
83:D4C7   8   8   RTS
```

### 88:A573

Separate flags used by the caller from status on return.

```asm
; Source    M   X   Instruction       Interpretation
88:A573   8   8   LDA $0F
88:A575   8   8   LSR A
88:A576   8   8   BCC $88:A57E      ; Carry contains marker bit zero. Clear skips the request.
88:A578   8   8   LDA #$03
88:A57A   8   8   JSL $8088A2       ; A becomes the ring cursor on return.
88:A57E   8   8   BIT $0F           ; BIT may compute a different Z from that cursor. The next BPL tests N from the memory operand.
88:A580   8   8   BPL $88:A598      ; Only marker bit seven controls this branch.
```

### 84:A4C7

Generate a bounded variable command.

```asm
; Source    M   X   Instruction       Interpretation
84:A4C7   8   8   SEP #$30
84:A4C9   8   8   LDA $0B9C
84:A4CC   8   8   AND $0008
84:A4CF   8   8   BNE $84:A518      ; A nonzero masked stage counter skips the request.
84:A4D1   8   8   JSL $849086
84:A4D5   8   8   AND #$03          ; Keep the low two bits and clear carry before adding $93.
84:A4D7   8   8   CLC
84:A4D8   8   8   ADC #$93
84:A4DA   8   8   JSL $8088A2       ; The possible commands are $93 through $96.
```

### 88:D1B1

Use the actor phase index independently of the request index.

```asm
; Source    M   X   Instruction       Interpretation
88:D1B1   8   8   LDX $01           ; Actor $66 dispatches on the local phase.
88:D1B3   8   8   JSR ($D1C3,X)     ; These words belong to program bank $88.
88:D1B6   8   8   JSL $848FCA
88:D1BA   8   8   LDA $11
88:D1BC   8   8   AND #$3F
88:D1BE   8   8   ORA $33
88:D1C0   8   8   STA $11           ; Merge the actor-local attribute byte on return.
88:D1C2   8   8   RTL
```

### 88:D39B

Select a command and test its terminator.

```asm
; Source    M   X   Instruction       Interpretation
88:D39B   8   8   LDA $36
88:D39D   8   8   BEQ $88:D3A7
88:D39F   8   8   DEC $36
88:D3A1   8   8   BNE $88:D3A7
88:D3A3   8   8   JSL $849FFE
88:D3A7   8   8   DEC $34           ; Only timer expiry reaches the pair read.
88:D3A9   8   8   BNE $88:D3C6
88:D3AB   8   8   LDX $35           ; X is a byte offset.
88:D3AD   8   8   LDA $D7C7,X       ; Read the first byte of a command and delay pair.
88:D3B0   8   8   CMP #$FF
88:D3B2   8   8   BNE $88:D3B9      ; Branch directly to the JSL for any value other than $FF.
88:D3B4   8   8   LDA #$04
88:D3B6   8   8   STA $01           ; The sentinel changes phase to four without issuing a request.
88:D3B8   8   8   RTS
```

### 88:D3B9

Consume the restored byte X immediately.

```asm
; Source    M   X   Instruction       Interpretation
88:D3B9   8   8   JSL $8088A2       ; A carries the selected command across the branch.
88:D3BD   8   8   LDA $D7C8,X       ; The same X must survive for the second byte.
88:D3C0   8   8   STA $34           ; Replace the countdown with the adjacent delay.
88:D3C2   8   8   INC $35           ; Two increments advance exactly one pair.
88:D3C4   8   8   INC $35
88:D3C6   8   8   RTS
```

### 82:B0BA

Route two command values to one call.

```asm
; Source    M   X   Instruction       Interpretation
82:B0BA   8   8   LDA $0B9C
82:B0BD   8   8   AND #$1F
82:B0BF   8   8   BNE $82:B0CF      ; A nonzero stage counter modulo 32 bypasses the request.
82:B0C1   8   8   LDA #$31
82:B0C3   8   8   LDX $02
82:B0C5   8   8   CPX #$06
82:B0C7   8   8   BNE $82:B0CB      ; Keep $31 unless the local selector equals six.
82:B0C9   8   8   LDA #$32
82:B0CB   8   8   JSL $8088A2       ; Send $31 or $32 at the same site.
82:B0CF   8   8   DEC $16           ; The next conditional depends on DEC and ignores the cursor.
82:B0D1   8   8   BNE $82:B0E3
```

### 81:B679

Separate the two Penguin damage requests.

```asm
; Source    M   X   Instruction       Interpretation
81:B679   8   8   LDA $1F1D
81:B67C   8   8   CMP #$0A
81:B67E   8   8   BEQ $81:B684      ; IDs $0A and $13 take the special branch.
81:B680   8   8   CMP #$13
81:B682   8   8   BNE $81:B694
81:B684   8   8   LDA #$0A
81:B686   8   8   STA $02
81:B688   8   8   LDA #$02          ; Set the new substate before issuing the special request.
81:B68A   8   8   STA $03
81:B68C   8   8   LDA #$4A
81:B68E   8   8   JSL $8088A2       ; Submit $4A and skip the ordinary command.
81:B692   8   8   BRA $81:B69A
```

### 81:B694

Rejoin after the alternate command.

```asm
; Source    M   X   Instruction       Interpretation
81:B694   8   8   LDA #$13
81:B696   8   8   JSL $8088A2       ; Other incoming IDs use $13 here.
81:B69A   8   8   LDA $27           ; Test HP after either command.
81:B69C   8   8   AND #$7F
81:B69E   8   8   BNE $81:B6BA
81:B6A0   8   8   LDA #$06
81:B6A2   8   8   STA $01           ; Zero low-seven HP schedules defeat.
81:B6A4   8   8   STZ $02
81:B6A6   8   8   STZ $03
81:B6A8   8   8   LDA #$01
```

### 82:8AA5

Emit before attempting small-slot allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8AA5   8   8   REP #$10          ; Use word indices, byte A.
82:8AA7   8  16   LDA #$26
82:8AA9   8  16   JSL $8088A2       ; Send $26 even if the first allocation will fail.
82:8AAD   8  16   LDY #$0005        ; Word LDY immediately after the call also confirms the preserved index width.
82:8AB0   8  16   JSL $8282D3
82:8AB4   8  16   BNE $82:8AD6      ; Any allocation failure ends the loop.
82:8AB6   8  16   INC $0000,X
82:8AB9   8  16   LDA #$12
82:8ABB   8  16   STA $000A,X
82:8ABE   8  16   TYA
82:8ABF   8  16   STA $000B,X       ; Assign descending variant numbers.
82:8AC2   8  16   REP #$21
82:8AC4  16  16   LDA $05
82:8AC6  16  16   STA $0005,X
82:8AC9  16  16   LDA $08
82:8ACB  16  16   ADC #$0020
82:8ACE  16  16   STA $0008,X
82:8AD1  16  16   SEP #$20
82:8AD3   8  16   DEY
82:8AD4   8  16   BPL $82:8AB0      ; Try up to six records, with one request total.
82:8AD6   8  16   SEP #$10
82:8AD8   8   8   RTS
```

### 87:C925

Reserve a short record before requesting.

```asm
; Source    M   X   Instruction       Interpretation
87:C925   8   8   JSL $8282D3       ; Returns byte A and word X.
```

### 87:C929

Consume the restored word X as a destination pointer.

```asm
; Source    M   X   Instruction       Interpretation
87:C929   8  16   BNE $87:C949      ; A failed allocation skips the command entirely.
87:C92B   8  16   INC $0000,X
87:C92E   8  16   LDA #$0C
87:C930   8  16   STA $000A,X
87:C933   8  16   STZ $000B,X
87:C936   8  16   LDA #$2E
87:C938   8  16   JSL $8088A2       ; Send $2E with X pointing to the new record.
87:C93C   8  16   REP #$20          ; Switch only A to word width.
87:C93E  16  16   LDA $05
87:C940  16  16   STA $0005,X       ; Use the preserved X to write the owner coordinate into the child.
87:C943  16  16   LDA #$01A0
87:C946  16  16   STA $0008,X
87:C949  16  16   SEP #$30          ; Return to byte registers on both paths.
87:C94B   8   8   RTS
```

### 87:B400

Select a positive projectile offset.

```asm
; Source    M   X   Instruction       Interpretation
87:B400   8  16   LDA $11
87:B402   8  16   AND #$40
87:B404   8  16   BEQ $87:B417      ; The other branch also widens A.
87:B406   8  16   REP #$20
87:B408  16  16   LDA #$0200
87:B40B  16  16   STA $001A,X
87:B40E  16  16   LDA #$0017
87:B411  16  16   STA $0000         ; Save a positive 23-pixel offset.
87:B414  16  16   JMP $B425         ; Join the common word setup.
```

### 87:B417

Keep the source position distinct from a child position.

```asm
; Source    M   X   Instruction       Interpretation
87:B417   8  16   REP #$20
87:B419  16  16   LDA #$FE00
87:B41C  16  16   STA $001A,X
87:B41F  16  16   LDA #$FFE9
87:B422  16  16   STA $0000         ; Save -23 on the other direction.
87:B425  16  16   LDA $05
87:B427  16  16   CLC
87:B428  16  16   ADC $0000
87:B42B  16  16   STA $0005,X       ; Only the child receives the adjusted integer X.
87:B42E  16  16   LDA $08
87:B430  16  16   STA $0008,X
87:B433  16  16   LDA #$D1C6
87:B436  16  16   STA $0020,X
87:B439  16  16   LDA #$0033
87:B43C  16  16   JSL $8088A2       ; A is $0033. Position comes from D plus five, excluding the child offset.
87:B440  16  16   SEP #$30          ; Explicitly restore byte registers only after the long call.
87:B442   8   8   RTS
```

### 87:BB6F

Condition the Ray Trap request on a successful projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:BB6F   8   8   REP #$10          ; Use word indices for the allocation and writes.
87:BB71   8  16   JSL $828358
87:BB75   8  16   BNE $87:BBB7      ; Failure bypasses both the shot stores and the positional request.
87:BB77   8  16   STZ $36
87:BB79   8  16   INC $0000,X
87:BB7C   8  16   LDA #$1C
87:BB7E   8  16   STA $000A,X
87:BB81   8  16   LDA $18
87:BB83   8  16   STA $0018,X
87:BB86   8  16   LDA $35
87:BB88   8  16   STA $0011,X
87:BB8B   8  16   LDA $16
87:BB8D   8  16   STA $0016,X
87:BB90   8  16   LDA $0B
87:BB92   8  16   STA $000B,X
87:BB95   8  16   REP #$20          ; Widen A for the coordinate and velocity words.
87:BB97  16  16   LDA $05
87:BB99  16  16   STA $0005,X
87:BB9C  16  16   LDA $08
87:BB9E  16  16   STA $0008,X
87:BBA1  16  16   LDA $1A
87:BBA3  16  16   STA $001A,X
87:BBA6  16  16   LDA $1C
87:BBA8  16  16   STA $001C,X
87:BBAB  16  16   LDA #$FE00
87:BBAE  16  16   STA $1C           ; Write the new source velocity only after copying the old one.
87:BBB0  16  16   LDA #$0055
87:BBB3  16  16   JSL $8088A2       ; Send the low byte $55 from word A.
87:BBB7  16  16   SEP #$30          ; Both outcomes now force byte registers.
87:BBB9   8   8   LDA #$02
87:BBBB   8   8   STA $01           ; Return to phase two in either case.
87:BBBD   8   8   RTS
```

### 87:B70A

Temporarily move the positional origin for one member of a pair.

```asm
; Source    M   X   Instruction       Interpretation
87:B70A   8   8   REP #$10
87:B70C   8  16   LDY #$0001        ; Y starts at one and counts down through zero.
87:B70F   8  16   JSL $8282D3
87:B713   8  16   BNE $87:B751      ; Failure leaves the loop before saving or replacing the origin.
87:B715   8  16   INC $0000,X
87:B718   8  16   LDA #$10
87:B71A   8  16   STA $000A,X
87:B71D   8  16   LDA #$12
87:B71F   8  16   STA $000B,X
87:B722   8  16   LDA #$30
87:B724   8  16   STA $0011,X
87:B727   8  16   REP #$20          ; Use word A and word indices for both positions.
87:B729  16  16   JSR $B7C4         ; Save the source coordinates in absolute scratch.
87:B72C  16  16   JSR $B75A         ; Replace owner X with the selected child coordinate.
87:B72F  16  16   LDA #$0260
87:B732  16  16   STA $0008,X
87:B735  16  16   STA $08
87:B737  16  16   CPY $38           ; CPY compares the entire word at +$38.
87:B739  16  16   BNE $87:B742
87:B73B  16  16   LDA #$001B
87:B73E  16  16   JSL $8088A2       ; Only the selected side submits command $1B. D points to the parent with its temporary X.
87:B742  16  16   LDA $0000
87:B745  16  16   STA $05           ; Restore the real owner coordinates whether or not a request was made.
87:B747  16  16   LDA $0002
87:B74A  16  16   STA $08
87:B74C  16  16   SEP #$20
87:B74E   8  16   DEY               ; The call must preserve Y for the loop.
87:B74F   8  16   BPL $87:B70F
87:B751   8  16   SEP #$10
87:B753   8   8   LDA $38
87:B755   8   8   EOR #$01          ; Toggle the low selector bit even on allocation failure.
87:B757   8   8   STA $38
87:B759   8   8   RTS
```

### 87:B75A

Select the first coordinate row.

```asm
; Source    M   X   Instruction       Interpretation
87:B75A  16  16   PHY               ; Preserve the side index.
87:B75B  16  16   TYA
87:B75C  16  16   BNE $87:B76A      ; A nonzero side chooses another row.
87:B75E  16  16   LDA $37
87:B760  16  16   AND #$00FF        ; Use only the low index byte before doubling.
87:B763  16  16   ASL A
87:B764  16  16   TAY
87:B765  16  16   LDA $D1E5,Y       ; Read a word indexed from $D1E5 in the data bank.
87:B768  16  16   BRA $87:B774
```

### 87:B76A

Update both records with the temporary X position.

```asm
; Source    M   X   Instruction       Interpretation
87:B76A  16  16   LDA $37
87:B76C  16  16   AND #$00FF
87:B76F  16  16   ASL A
87:B770  16  16   TAY
87:B771  16  16   LDA $D1F5,Y       ; The other side uses the row at $D1F5.
87:B774  16  16   CLC
87:B775  16  16   ADC #$0010        ; Add 16 pixels to the selected value.
87:B778  16  16   STA $0005,X       ; Write child and parent integer X.
87:B77B  16  16   STA $05
87:B77D  16  16   PLY               ; Restore the full side selector for the comparison.
87:B77E  16  16   RTS
```

### 87:B77F

Compare a single-child allocation path.

```asm
; Source    M   X   Instruction       Interpretation
87:B77F   8   8   JSL $8282D3       ; This allocator returns word indices and byte A.
```

### 87:B783

Choose a fixed origin before calling the same positional entry.

```asm
; Source    M   X   Instruction       Interpretation
87:B783   8  16   BNE $87:B7AF      ; Failure skips both relocation and request. $82:82D3 returns with 16-bit indices on either outcome.
87:B785   8  16   INC $0000,X
87:B788   8  16   LDA #$10
87:B78A   8  16   STA $000A,X
87:B78D   8  16   LDA #$12
87:B78F   8  16   STA $000B,X
87:B792   8  16   LDA #$30
87:B794   8  16   STA $0011,X
87:B797   8  16   REP #$20
87:B799  16  16   JSR $B7C4         ; Snapshot the unmodified owner.
87:B79C  16  16   LDA #$0680
87:B79F  16  16   STA $0005,X
87:B7A2  16  16   STA $05           ; Assign X = $0680 to both owner and child.
87:B7A4  16  16   LDA #$0260
87:B7A7  16  16   STA $0008,X
87:B7AA  16  16   STA $08           ; Assign Y = $0260 as well. The positional calculation itself only reads X.
87:B7AC  16  16   JSR $B7B2         ; Call the local request and restore routine.
```

### 87:B7AF

Normalize both allocation outcomes.

```asm
; Source    M   X   Instruction       Interpretation
87:B7AF  16  16   SEP #$30          ; A failed allocation arrives in byte A and success in word A.
87:B7B1   8   8   RTS
```

### 87:B7B2

Issue the relocated request and restore the owner.

```asm
; Source    M   X   Instruction       Interpretation
87:B7B2  16  16   LDA #$001B
87:B7B5  16  16   JSL $8088A2       ; Send $1B with word A and word indices.
87:B7B9  16  16   LDA $0000         ; The next load relies on word A and unchanged scratch.
87:B7BC  16  16   STA $05
87:B7BE  16  16   LDA $0002
87:B7C1  16  16   STA $08           ; Restore the second coordinate as a word.
87:B7C3  16  16   RTS
```

### 87:B7C4

Snapshot the source without moving D.

```asm
; Source    M   X   Instruction       Interpretation
87:B7C4  16  16   LDA $05
87:B7C6  16  16   STA $0000         ; Save owner X.
87:B7C9  16  16   LDA $08
87:B7CB  16  16   STA $0002         ; Save owner Y. Neither scratch word is modified by the ring producer.
87:B7CE  16  16   RTS
```

### 82:82D3

Verify the index width on either short-record allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force both registers to words, including when the calling code had byte indices.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; A free first word branches to $833B.
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; After the last candidate, fall through to a byte failure code.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20          ; Only A becomes a byte. X remains a word on this path.
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Return a word slot address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets Z and byte A without narrowing the index registers. The caller uses the entire X address.
82:833D   8  16   RTL
```

### 87:B542

Select a branch by actor $41 parameter sign.

```asm
; Source    M   X   Instruction       Interpretation
87:B542   8   8   LDA $0B
87:B544   8   8   BMI $87:B5A2      ; The negative parameter branch initializes the side selector.
87:B546   8   8   LDX $01
87:B548   8   8   BNE $87:B560
```

### 87:B5A2

Clear the complete side-selector word.

```asm
; Source    M   X   Instruction       Interpretation
87:B5A2   8   8   LDX $01
87:B5A4   8   8   BNE $87:B5B0      ; A continuing record bypasses the two clears.
87:B5A6   8   8   INC $01
87:B5A8   8   8   STZ $38           ; Clear both bytes to make the later CPY a comparison to zero or one.
87:B5AA   8   8   STZ $39
87:B5AC   8   8   JSR $B675
87:B5AF   8   8   RTL
```

### 88:D214

Read the substate before the actor request loop.

```asm
; Source    M   X   Instruction       Interpretation
88:D214   8   8   LDX $02
88:D216   8   8   JSR ($D228,X)     ; The local $02 byte selects another bank-$88 word.
88:D219   8   8   LDA $3B
88:D21B   8   8   BIT #$20
88:D21D   8   8   BNE $88:D223
88:D21F   8   8   JSL $8491BE
88:D223   8   8   JSL $8280B4       ; The outer action resumes after the selected routine.
88:D227   8   8   RTS
```

### 88:D352

Dispatch the encounter request sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D352   8   8   LDX $03
88:D354   8   8   JMP ($D357,X)     ; Index another three-word bank-$88 table by +$03.
```

### 88:D35D

Gate the request sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D35D   8   8   LDA $1F7D
88:D360   8   8   BEQ $88:D367      ; Zero permits initialization. Other values select outer phase four.
88:D362   8   8   LDA #$04
88:D364   8   8   STA $01
88:D366   8   8   RTS
```

### 88:D367

Supply an explicit parameter before starting positional requests.

```asm
; Source    M   X   Instruction       Interpretation
88:D367   8   8   LDA #$02
88:D369   8   8   STA $03
88:D36B   8   8   LDA #$80
88:D36D   8   8   STA $05           ; Initialize owner integer X to $0A80.
88:D36F   8   8   LDA #$0A
88:D371   8   8   STA $06
88:D373   8   8   STZ $35           ; Begin at pair zero.
88:D375   8   8   LDY #$02
88:D377   8   8   LDA #$F6
88:D379   8   8   JSL $80887F       ; Use $887F with command $F6 and Y = 2. The position is irrelevant for this entry.
88:D37D   8   8   LDA #$01
88:D37F   8   8   STA $34           ; The first countdown is one. The other timer is $B4.
88:D381   8   8   LDA #$B4
88:D383   8   8   STA $36
88:D385   8   8   JSL $849FE6
88:D389   8   8   RTS
```

### 88:D38A

Delay the pair reader until the player reaches $0900.

```asm
; Source    M   X   Instruction       Interpretation
88:D38A   8   8   REP #$20
88:D38C  16   8   LDA $0BAD
88:D38F  16   8   CMP #$0900        ; Unsigned player X comparison.
88:D392  16   8   SEP #$20
88:D394   8   8   BCC $88:D39A      ; SEP #$20 preserves carry. An offset below the threshold leaves both timers untouched.
88:D396   8   8   LDA #$04
88:D398   8   8   STA $03           ; Select offset four for the following visit.
88:D39A   8   8   RTS
```

### 87:B5B0

Gate actor $41 processing.

```asm
; Source    M   X   Instruction       Interpretation
87:B5B0   8   8   LDA $33
87:B5B2   8   8   ORA $34
87:B5B4   8   8   BEQ $87:B5C3      ; A zero link skips the camera test.
87:B5B6   8   8   JSL $82806E
87:B5BA   8   8   BCC $87:B5C3      ; The allowed path continues to both tracks.
87:B5BC   8   8   JSR $B7F4
87:B5BF   8   8   JML $828387
```

### 87:B5C3

Separate request and map tracks.

```asm
; Source    M   X   Instruction       Interpretation
87:B5C3   8   8   JSR $B7CF
87:B5C6   8   8   LDX $02
87:B5C8   8   8   JSR ($B5D0,X)     ; Dispatch by the even +$02 byte.
87:B5CB   8   8   LDX $03
87:B5CD   8   8   JMP ($B5D6,X)     ; The independent +$03 track runs afterward.
```

### 87:B5DC

Arm the timed steps and attempt the center child.

```asm
; Source    M   X   Instruction       Interpretation
87:B5DC   8   8   LDA #$04
87:B5DE   8   8   STA $02
87:B5E0   8   8   STZ $37
87:B5E2   8   8   LDA #$06
87:B5E4   8   8   STA $36           ; Set the countdown to six.
87:B5E6   8   8   JMP $B77F         ; The first request requires a successful reservation.
```

### 87:B5E9

Advance eight steps at six-visit intervals.

```asm
; Source    M   X   Instruction       Interpretation
87:B5E9   8   8   DEC $36
87:B5EB   8   8   BNE $87:B5FE      ; Skip until expiry.
87:B5ED   8   8   LDA #$06
87:B5EF   8   8   STA $36
87:B5F1   8   8   JSR $B6EA
87:B5F4   8   8   INC $37           ; Advance even when allocation failed.
87:B5F6   8   8   LDA $37
87:B5F8   8   8   CMP #$08
87:B5FA   8   8   BNE $87:B5FE
87:B5FC   8   8   STZ $02           ; Stop after step seven.
87:B5FE   8   8   RTS
```

### 87:B6EA

Attempt independent endpoints on step seven.

```asm
; Source    M   X   Instruction       Interpretation
87:B6EA   8   8   LDA $37
87:B6EC   8   8   CMP #$07
87:B6EE   8   8   BNE $87:B70A      ; Earlier steps follow the paired path.
87:B6F0   8   8   LDA $1F3F
87:B6F3   8   8   BNE $87:B6FD
87:B6F5   8   8   INC $1F3F         ; Set the first latch before reserving a slot.
87:B6F8   8   8   LDA #$00
87:B6FA   8   8   JSR $B69F
87:B6FD   8   8   LDA $1F40
87:B700   8   8   BNE $87:B6E9      ; An already claimed second endpoint skips its call.
87:B702   8   8   INC $1F40
87:B705   8   8   LDA #$01
87:B707   8   8   JMP $B69F         ; The second latch is also committed before attempting allocation.
```

### 87:B69F

Save an endpoint selector and request a short slot.

```asm
; Source    M   X   Instruction       Interpretation
87:B69F   8   8   STA $0000         ; Zero-extend the endpoint selector in scratch.
87:B6A2   8   8   STZ $0001
87:B6A5   8   8   JSL $8282D3       ; The allocator returns word indices.
```

### 87:B6A9

Check a scratch alias affecting the submitted origin.

```asm
; Source    M   X   Instruction       Interpretation
87:B6A9   8  16   BNE $87:B6E7      ; On failure skip the entire request.
87:B6AB   8  16   INC $0000,X
87:B6AE   8  16   LDA #$10
87:B6B0   8  16   STA $000A,X
87:B6B3   8  16   LDA #$13
87:B6B5   8  16   STA $000B,X
87:B6B8   8  16   LDA #$30
87:B6BA   8  16   LDY $0000         ; Load the saved side for the attribute decision.
87:B6BD   8  16   BEQ $87:B6C1
87:B6BF   8  16   LDA #$70
87:B6C1   8  16   STA $0011,X
87:B6C4   8  16   REP #$21
87:B6C6  16  16   JSR $B7C4         ; The snapshot replaces $0000 with the current owner X.
87:B6C9  16  16   LDA $D1F3         ; The first endpoint word is $0580 in data bank $86.
87:B6CC  16  16   LDY $0000         ; This second LDY reads that X word. The prior selector has been overwritten.
87:B6CF  16  16   BEQ $87:B6D4
87:B6D1  16  16   LDA $D203         ; Nonzero owner X selects the alternate word $0770 at $86:D203.
87:B6D4  16  16   ADC #$0008
87:B6D7  16  16   STA $0005,X
87:B6DA  16  16   STA $05           ; Assign the selected value plus eight to both records.
87:B6DC  16  16   LDA #$025C
87:B6DF  16  16   STA $0008,X
87:B6E2  16  16   STA $08
87:B6E4  16  16   JSR $B7B2         ; Send $1B from the relocated origin and restore the owner.
```

### 87:B6E7

Return from endpoint setup.

```asm
; Source    M   X   Instruction       Interpretation
87:B6E7  16  16   SEP #$30          ; Normalize both allocation outcomes.
87:B6E9   8   8   RTS
```

### 81:B1FF

Actor $0B request $7D.

```asm
; Source    M   X   Instruction       Interpretation
81:B1FF   8   8   LDA #$7D
81:B201   8   8   JSL $8088A2       ; Actor $0B sends $7D from the current owner position.
81:B205   8   8   REP #$20          ; Clear status bits with #$20.
```

### 81:BA5A

Pool $F3CF ID $08 request $72.

```asm
; Source    M   X   Instruction       Interpretation
81:BA5A   8   8   LDA #$72
81:BA5C   8   8   JSL $8088A2       ; Pool $F3CF ID $08 sends $72 from the current owner position.
81:BA60   8   8   RTS               ; Return directly.
```

### 81:BB8E

Pool $F3CF ID $08 request $78.

```asm
; Source    M   X   Instruction       Interpretation
81:BB8E   8   8   LDA #$78
81:BB90   8   8   JSL $8088A2       ; Pool $F3CF ID $08 sends $78 from the current owner position.
81:BB94   8   8   JSR $BF8F         ; Continue with a local call to $BF8F.
```

### 81:BEB8

Pool $F3CF ID $08 request $4C.

```asm
; Source    M   X   Instruction       Interpretation
81:BEB8   8   8   LDA #$4C
81:BEBA   8   8   JSL $8088A2       ; Pool $F3CF ID $08 sends $4C from the current owner position.
81:BEBE   8   8   JSR $BF8F         ; Continue with a local call to $BF8F.
```

### 81:BEEA

Pool $F3CF ID $08 request $4C.

```asm
; Source    M   X   Instruction       Interpretation
81:BEEA   8   8   LDA #$4C
81:BEEC   8   8   JSL $8088A2       ; Pool $F3CF ID $08 sends $4C from the current owner position.
81:BEF0   8   8   JSR $BF8F         ; Continue with a local call to $BF8F.
```

### 81:C317

Actor Planty request $2F.

```asm
; Source    M   X   Instruction       Interpretation
81:C317   8   8   LDA #$2F
81:C319   8   8   JSL $8088A2       ; Actor Planty sends $2F from the current owner position.
81:C31D   8   8   LDA #$08          ; Reload A from #$08.
```

### 81:C8E0

Actor $08 request $1E.

```asm
; Source    M   X   Instruction       Interpretation
81:C8E0   8   8   LDA #$1E
81:C8E2   8   8   JSL $8088A2       ; Actor $08 sends $1E from the current owner position.
81:C8E6   8   8   JSL $828321       ; Continue with a long call to $828321.
```

### 81:CAA0

Launch Octopus request $1E.

```asm
; Source    M   X   Instruction       Interpretation
81:CAA0   8   8   LDA #$1E
81:CAA2   8   8   JSL $8088A2       ; Launch Octopus sends $1E from the current owner position.
81:CAA6   8   8   RTS               ; Return directly.
```

### 81:DA59

Actor $11 request $23.

```asm
; Source    M   X   Instruction       Interpretation
81:DA59   8   8   LDA #$23
81:DA5B   8   8   JSL $8088A2       ; Actor $11 sends $23 from the current owner position.
81:DA5F   8   8   LDA $36           ; Reload A from $36.
```

### 81:DB40

Actor $11 request $23.

```asm
; Source    M   X   Instruction       Interpretation
81:DB40   8   8   LDA #$23
81:DB42   8   8   JSL $8088A2       ; Actor $11 sends $23 from the current owner position.
81:DB46   8   8   JSR $DB56         ; Continue with a local call to $DB56.
```

### 82:8D6B

Actor $19 request $23.

```asm
; Source    M   X   Instruction       Interpretation
82:8D6B   8   8   LDA #$23
82:8D6D   8   8   JSL $8088A2       ; Actor $19 sends $23 from the current owner position.
82:8D71   8   8   LDA #$08          ; Reload A from #$08.
```

### 82:A6FF

Actor Gulpfer request $23.

```asm
; Source    M   X   Instruction       Interpretation
82:A6FF   8   8   LDA #$23
82:A701   8   8   JSL $8088A2       ; Actor Gulpfer sends $23 from the current owner position.
82:A705   8   8   LDA $3E           ; Reload A from $3E.
```

### 82:AF35

Actor $21 request $30.

```asm
; Source    M   X   Instruction       Interpretation
82:AF35   8   8   LDA #$30
82:AF37   8   8   JSL $8088A2       ; Actor $21 sends $30 from the current owner position.
82:AF3B   8   8   RTL               ; Return directly.
```

### 82:B34C

Actor $21 request $21.

```asm
; Source    M   X   Instruction       Interpretation
82:B34C   8   8   LDA #$21
82:B34E   8   8   JSL $8088A2       ; Actor $21 sends $21 from the current owner position.
82:B352   8   8   LDA $02           ; Reload A from $02.
```

### 82:C8AD

Actor $26 request $7E.

```asm
; Source    M   X   Instruction       Interpretation
82:C8AD   8   8   LDA #$7E
82:C8AF   8   8   JSL $8088A2       ; Actor $26 sends $7E from the current owner position.
82:C8B3   8   8   RTS               ; Return directly.
```

### 82:D653

Actor $28 request $21.

```asm
; Source    M   X   Instruction       Interpretation
82:D653   8   8   LDA #$21
82:D655   8   8   JSL $8088A2       ; Actor $28 sends $21 from the current owner position.
82:D659   8   8   LDA #$14          ; Reload A from #$14.
```

### 82:D6DF

Actor $28 request $25.

```asm
; Source    M   X   Instruction       Interpretation
82:D6DF   8   8   LDA #$25
82:D6E1   8   8   JSL $8088A2       ; Actor $28 sends $25 from the current owner position.
82:D6E5   8   8   RTS               ; Return directly.
```

### 82:D6EC

Actor $28 request $25.

```asm
; Source    M   X   Instruction       Interpretation
82:D6EC   8   8   LDA #$25
82:D6EE   8   8   JSL $8088A2       ; Actor $28 sends $25 from the current owner position.
82:D6F2   8   8   STZ $1C           ; Clear $1C.
```

### 82:D70F

Actor $28 request $25.

```asm
; Source    M   X   Instruction       Interpretation
82:D70F   8   8   LDA #$25
82:D711   8   8   JSL $8088A2       ; Actor $28 sends $25 from the current owner position.
82:D715   8   8   LDA #$00          ; Reload A from #$00.
```

### 82:D738

Actor $28 request $25.

```asm
; Source    M   X   Instruction       Interpretation
82:D738   8   8   LDA #$25
82:D73A   8   8   JSL $8088A2       ; Actor $28 sends $25 from the current owner position.
82:D73E   8   8   REP #$21          ; Clear status bits with #$21.
```

### 82:DC8B

Bosspider request $13.

```asm
; Source    M   X   Instruction       Interpretation
82:DC8B   8   8   LDA #$13
82:DC8D   8   8   JSL $8088A2       ; Bosspider sends $13 from the current owner position.
82:DC91   8   8   LDA #$06          ; Reload A from #$06.
```

### 82:EA1E

Pool $F336 ID $09 request $22.

```asm
; Source    M   X   Instruction       Interpretation
82:EA1E   8   8   LDA #$22
82:EA20   8   8   JSL $8088A2       ; Pool $F336 ID $09 sends $22 from the current owner position.
82:EA24   8   8   SEP #$30          ; Set status bits with #$30.
```

### 82:F46E

Pool $F3CF ID $1F request $1C.

```asm
; Source    M   X   Instruction       Interpretation
82:F46E   8   8   LDA #$1C
82:F470   8   8   JSL $8088A2       ; Pool $F3CF ID $1F sends $1C from the current owner position.
82:F474   8   8   LDX $01           ; Reload X from $01.
```

### 83:A4F5

Shotgun Ice request $4C.

```asm
; Source    M   X   Instruction       Interpretation
83:A4F5   8   8   LDA #$4C
83:A4F7   8   8   JSL $8088A2       ; Shotgun Ice sends $4C from the current owner position.
83:A4FB   8   8   JSR $A55B         ; Continue with a local call to $A55B.
```

### 83:B79E

Armored Armadillo request $4E.

```asm
; Source    M   X   Instruction       Interpretation
83:B79E   8   8   LDA #$4E
83:B7A0   8   8   JSL $8088A2       ; Armored Armadillo sends $4E from the current owner position.
83:B7A4   8   8   RTS               ; Return directly.
```

### 83:B80F

Armored Armadillo request $02.

```asm
; Source    M   X   Instruction       Interpretation
83:B80F   8   8   LDA #$02
83:B811   8   8   JSL $8088A2       ; Armored Armadillo sends $02 from the current owner position.
83:B815   8   8   RTS               ; Return directly.
```

### 83:D013

Actor Scrap request $13.

```asm
; Source    M   X   Instruction       Interpretation
83:D013   8   8   LDA #$13
83:D015   8   8   JSL $8088A2       ; Actor Scrap sends $13 from the current owner position.
83:D019   8   8   LDA #$02          ; Reload A from #$02.
```

### 84:A4AC

Actor $57 request $23.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2       ; Actor $57 sends $23 from the current owner position.
84:A4B2   8   8   REP #$20          ; Clear status bits with #$20.
```

### 84:AFA2

Actor $03 request $46.

```asm
; Source    M   X   Instruction       Interpretation
84:AFA2   8   8   LDA #$46
84:AFA4   8   8   JSL $8088A2       ; Actor $03 sends $46 from the current owner position.
84:AFA8   8   8   LDA $18           ; Reload A from $18.
```

### 84:B31C

Actor $03 request $21.

```asm
; Source    M   X   Instruction       Interpretation
84:B31C   8   8   LDA #$21
84:B31E   8   8   JSL $8088A2       ; Actor $03 sends $21 from the current owner position.
84:B322   8   8   LDA #$01          ; Reload A from #$01.
```

### 84:B456

Actor $03 request $45.

```asm
; Source    M   X   Instruction       Interpretation
84:B456   8   8   LDA #$45
84:B458   8   8   JSL $8088A2       ; Actor $03 sends $45 from the current owner position.
84:B45C   8   8   DEC $16           ; Test countdown by decrementing $16.
```

### 87:8621

Actor $4C request $56.

```asm
; Source    M   X   Instruction       Interpretation
87:8621   8   8   LDA #$56
87:8623   8   8   JSL $8088A2       ; Actor $4C sends $56 from the current owner position.
87:8627   8   8   LDA $0F           ; Reload A from $0F.
```

### 87:8769

Service 879663 request $56.

```asm
; Source    M   X   Instruction       Interpretation
87:8769   8   8   LDA #$56
87:876B   8   8   JSL $8088A2       ; Service 879663 sends $56 from the current owner position.
87:876F   8   8   LDA #$04          ; Reload A from #$04.
```

### 87:87B6

Service 879663 request $5C.

```asm
; Source    M   X   Instruction       Interpretation
87:87B6   8   8   LDA #$5C
87:87B8   8   8   JSL $8088A2       ; Service 879663 sends $5C from the current owner position.
87:87BC   8   8   JML $8280B4       ; Transfer directly to $8280B4.
```

### 87:8926

Actor $51 request $33.

```asm
; Source    M   X   Instruction       Interpretation
87:8926   8   8   LDA #$33
87:8928   8   8   JSL $8088A2       ; Actor $51 sends $33 from the current owner position.
87:892C   8   8   JSL $8280B4       ; Continue with a long call to $8280B4.
```

### 87:899B

Actor $53 request $34.

```asm
; Source    M   X   Instruction       Interpretation
87:899B   8   8   LDA #$34
87:899D   8   8   JSL $8088A2       ; Actor $53 sends $34 from the current owner position.
87:89A1   8   8   RTS               ; Return directly.
```

### 87:8C95

Pool $F3CF ID $34 request $13.

```asm
; Source    M   X   Instruction       Interpretation
87:8C95   8   8   LDA #$13
87:8C97   8   8   JSL $8088A2       ; Pool $F3CF ID $34 sends $13 from the current owner position.
87:8C9B   8   8   LDA $3D           ; Reload A from $3D.
```

### 87:8D11

Pool $F3CF ID $34 request $53.

```asm
; Source    M   X   Instruction       Interpretation
87:8D11   8   8   LDA #$53
87:8D13   8   8   JSL $8088A2       ; Pool $F3CF ID $34 sends $53 from the current owner position.
87:8D17   8   8   STZ $31           ; Clear $31.
```

### 87:8E88

Boomer Kuwanger request $50.

```asm
; Source    M   X   Instruction       Interpretation
87:8E88   8   8   LDA #$50
87:8E8A   8   8   JSL $8088A2       ; Boomer Kuwanger sends $50 from the current owner position.
87:8E8E   8   8   RTS               ; Return directly.
```

### 87:8EDF

Boomer Kuwanger request $50.

```asm
; Source    M   X   Instruction       Interpretation
87:8EDF   8   8   LDA #$50
87:8EE1   8   8   JSL $8088A2       ; Boomer Kuwanger sends $50 from the current owner position.
87:8EE5   8   8   LDA #$14          ; Reload A from #$14.
```

### 87:9349

Actor $0E request $13.

```asm
; Source    M   X   Instruction       Interpretation
87:9349   8   8   LDA #$13
87:934B   8   8   JSL $8088A2       ; Actor $0E sends $13 from the current owner position.
87:934F   8   8   RTL               ; Return directly.
```

### 87:9358

Actor $0E request $13.

```asm
; Source    M   X   Instruction       Interpretation
87:9358   8   8   LDA #$13
87:935A   8   8   JSL $8088A2       ; Actor $0E sends $13 from the current owner position.
87:935E   8   8   LDA $1F1D         ; Reload A from $1F1D.
```

### 87:9431

Flame Mammoth request $4D.

```asm
; Source    M   X   Instruction       Interpretation
87:9431   8   8   LDA #$4D
87:9433   8   8   JSL $8088A2       ; Flame Mammoth sends $4D from the current owner position.
87:9437   8   8   LDA #$1E          ; Reload A from #$1E.
```

### 87:A00F

Pool $F3CF ID $28 request $3E.

```asm
; Source    M   X   Instruction       Interpretation
87:A00F   8   8   LDA #$3E
87:A011   8   8   JSL $8088A2       ; Pool $F3CF ID $28 sends $3E from the current owner position.
87:A015   8   8   JSL $849086       ; Continue with a long call to $849086.
```

### 87:A6A1

Actor Hotarion request $33.

```asm
; Source    M   X   Instruction       Interpretation
87:A6A1   8   8   LDA #$33
87:A6A3   8   8   JSL $8088A2       ; Actor Hotarion sends $33 from the current owner position.
87:A6A7   8   8   REP #$20          ; Clear status bits with #$20.
```

### 87:AE2F

Actor $3D request $5E.

```asm
; Source    M   X   Instruction       Interpretation
87:AE2F   8   8   LDA #$5E
87:AE31   8   8   JSL $8088A2       ; Actor $3D sends $5E from the current owner position.
87:AE35   8   8   LDA #$3C          ; Reload A from #$3C.
```

### 87:AE88

Actor $3D request $5F.

```asm
; Source    M   X   Instruction       Interpretation
87:AE88   8   8   LDA #$5F
87:AE8A   8   8   JSL $8088A2       ; Actor $3D sends $5F from the current owner position.
87:AE8E   8   8   JSR $AEDA         ; Continue with a local call to $AEDA.
```

### 87:AEB2

Actor $3D request $5D.

```asm
; Source    M   X   Instruction       Interpretation
87:AEB2   8   8   LDA #$5D
87:AEB4   8   8   JSL $8088A2       ; Actor $3D sends $5D from the current owner position.
87:AEB8   8   8   REP #$20          ; Clear status bits with #$20.
```

### 87:C739

Actor Sky Claw request $23.

```asm
; Source    M   X   Instruction       Interpretation
87:C739   8   8   LDA #$23
87:C73B   8   8   JSL $8088A2       ; Actor Sky Claw sends $23 from the current owner position.
87:C73F   8   8   REP #$20          ; Clear status bits with #$20.
```

### 87:CC66

Actor $5C request $2A.

```asm
; Source    M   X   Instruction       Interpretation
87:CC66   8   8   LDA #$2A
87:CC68   8   8   JSL $8088A2       ; Actor $5C sends $2A from the current owner position.
87:CC6C   8   8   LDA #$01          ; Reload A from #$01.
```

### 87:D08C

Actor $4E request $44.

```asm
; Source    M   X   Instruction       Interpretation
87:D08C   8   8   LDA #$44
87:D08E   8   8   JSL $8088A2       ; Actor $4E sends $44 from the current owner position.
87:D092   8   8   LDA $03           ; Reload A from $03.
```

### 87:DBDF

Storm Eagle request $0E.

```asm
; Source    M   X   Instruction       Interpretation
87:DBDF   8   8   LDA #$0E
87:DBE1   8   8   JSL $8088A2       ; Storm Eagle sends $0E from the current owner position.
87:DBE5   8   8   SEP #$20          ; Set status bits with #$20.
```

### 87:E15E

Actor $54 request $57.

```asm
; Source    M   X   Instruction       Interpretation
87:E15E   8   8   LDA #$57
87:E160   8   8   JSL $8088A2       ; Actor $54 sends $57 from the current owner position.
87:E164   8   8   SEP #$20          ; Set status bits with #$20.
```

### 87:E230

Actor $54 request $57.

```asm
; Source    M   X   Instruction       Interpretation
87:E230   8   8   LDA #$57
87:E232   8   8   JSL $8088A2       ; Actor $54 sends $57 from the current owner position.
87:E236   8   8   JML $828387       ; Transfer directly to $828387.
```

### 87:ED68

Actor $5B request $1E.

```asm
; Source    M   X   Instruction       Interpretation
87:ED68   8   8   LDA #$1E
87:ED6A   8   8   JSL $8088A2       ; Actor $5B sends $1E from the current owner position.
87:ED6E   8   8   SEP #$30          ; Set status bits with #$30.
```

### 87:EE01

Actor $64 request $1B.

```asm
; Source    M   X   Instruction       Interpretation
87:EE01   8   8   LDA #$1B
87:EE03   8   8   JSL $8088A2       ; Actor $64 sends $1B from the current owner position.
87:EE07   8   8   REP #$30          ; Clear status bits with #$30.
```

### 88:876D

Sting Chameleon request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:876D   8   8   LDA #$13
88:876F   8   8   JSL $8088A2       ; Sting Chameleon sends $13 from the current owner position.
88:8773   8   8   JSL $84AC9B       ; Continue with a long call to $84AC9B.
```

### 88:891E

Sting Chameleon request $76.

```asm
; Source    M   X   Instruction       Interpretation
88:891E   8   8   LDA #$76
88:8920   8   8   JSL $8088A2       ; Sting Chameleon sends $76 from the current owner position.
88:8924   8   8   RTS               ; Return directly.
```

### 88:93C4

Actor $11 request $18.

```asm
; Source    M   X   Instruction       Interpretation
88:93C4   8   8   LDA #$18
88:93C6   8   8   JSL $8088A2       ; Actor $11 sends $18 from the current owner position.
88:93CA   8   8   LDA #$11          ; Reload A from #$11.
```

### 88:944C

Actor $11 request $19.

```asm
; Source    M   X   Instruction       Interpretation
88:944C   8   8   LDA #$19
88:944E   8   8   JSL $8088A2       ; Actor $11 sends $19 from the current owner position.
88:9452   8   8   LDX $02           ; Reload X from $02.
```

### 88:969C

Actor $1A request $18.

```asm
; Source    M   X   Instruction       Interpretation
88:969C   8   8   LDA #$18
88:969E   8   8   JSL $8088A2       ; Actor $1A sends $18 from the current owner position.
88:96A2   8   8   LDA #$5A          ; Reload A from #$5A.
```

### 88:9DBB

Spark Mandrill request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:9DBB   8   8   LDA #$13
88:9DBD   8   8   JSL $8088A2       ; Spark Mandrill sends $13 from the current owner position.
88:9DC1   8   8   LDA #$29          ; Reload A from #$29.
```

### 88:9DD1

Spark Mandrill request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:9DD1   8   8   LDA #$13
88:9DD3   8   8   JSL $8088A2       ; Spark Mandrill sends $13 from the current owner position.
88:9DD7   8   8   LDA $02           ; Reload A from $02.
```

### 88:A31B

Pool $F3CF ID $06 request $4C.

```asm
; Source    M   X   Instruction       Interpretation
88:A31B   8   8   LDA #$4C
88:A31D   8   8   JSL $8088A2       ; Pool $F3CF ID $06 sends $4C from the current owner position.
88:A321   8   8   RTS               ; Return directly.
```

### 88:A59E

Actor Scrap Robo request $02.

```asm
; Source    M   X   Instruction       Interpretation
88:A59E   8   8   LDA #$02
88:A5A0   8   8   JSL $8088A2       ; Actor Scrap Robo sends $02 from the current owner position.
88:A5A4   8   8   JSR $A744         ; Continue with a local call to $A744.
```

### 88:AE67

Actor $5E request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:AE67   8   8   LDA #$13
88:AE69   8   8   JSL $8088A2       ; Actor $5E sends $13 from the current owner position.
88:AE6D   8   8   LDA #$05          ; Reload A from #$05.
```

### 88:B26E

Actor $5F request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:B26E   8   8   LDA #$13
88:B270   8   8   JSL $8088A2       ; Actor $5F sends $13 from the current owner position.
88:B274   8   8   LDA #$05          ; Reload A from #$05.
```

### 88:B6FB

Actor $61 request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:B6FB   8   8   LDA #$13
88:B6FD   8   8   JSL $8088A2       ; Actor $61 sends $13 from the current owner position.
88:B701   8   8   BRA $88:B716      ; Rejoin at $88B716.
```

### 88:B778

Actor $61 request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:B778   8   8   LDA #$13
88:B77A   8   8   JSL $8088A2       ; Actor $61 sends $13 from the current owner position.
88:B77E   8   8   LDA #$3C          ; Reload A from #$3C.
```

### 88:B826

Actor $61 request $20.

```asm
; Source    M   X   Instruction       Interpretation
88:B826   8   8   LDA #$20
88:B828   8   8   JSL $8088A2       ; Actor $61 sends $20 from the current owner position.
88:B82C   8   8   REP #$20          ; Clear status bits with #$20.
```

### 88:BA2C

Actor $61 request $20.

```asm
; Source    M   X   Instruction       Interpretation
88:BA2C   8   8   LDA #$20
88:BA2E   8   8   JSL $8088A2       ; Actor $61 sends $20 from the current owner position.
88:BA32   8   8   REP #$20          ; Clear status bits with #$20.
```

### 88:BC81

Actor $61 request $21.

```asm
; Source    M   X   Instruction       Interpretation
88:BC81   8   8   LDA #$21
88:BC83   8   8   JSL $8088A2       ; Actor $61 sends $21 from the current owner position.
88:BC87   8   8   DEC $33           ; Test countdown by decrementing $33.
```

### 88:BF02

Actor $62 request $44.

```asm
; Source    M   X   Instruction       Interpretation
88:BF02   8   8   LDA #$44
88:BF04   8   8   JSL $8088A2       ; Actor $62 sends $44 from the current owner position.
88:BF08   8   8   RTS               ; Return directly.
```

### 88:C094

Actor $62 request $20.

```asm
; Source    M   X   Instruction       Interpretation
88:C094   8   8   LDA #$20
88:C096   8   8   JSL $8088A2       ; Actor $62 sends $20 from the current owner position.
88:C09A   8   8   REP #$20          ; Clear status bits with #$20.
```

### 88:C199

Actor $62 request $48.

```asm
; Source    M   X   Instruction       Interpretation
88:C199   8   8   LDA #$48
88:C19B   8   8   JSL $8088A2       ; Actor $62 sends $48 from the current owner position.
88:C19F   8   8   LDA #$28          ; Reload A from #$28.
```

### 88:C71C

Actor $65 request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:C71C   8   8   LDA #$13
88:C71E   8   8   JSL $8088A2       ; Actor $65 sends $13 from the current owner position.
88:C722   8   8   LDA $35           ; Reload A from $35.
```

### 88:C8E3

Actor $65 request $50.

```asm
; Source    M   X   Instruction       Interpretation
88:C8E3   8   8   LDA #$50
88:C8E5   8   8   JSL $8088A2       ; Actor $65 sends $50 from the current owner position.
88:C8E9   8   8   RTS               ; Return directly.
```

### 88:C918

Actor $65 request $47.

```asm
; Source    M   X   Instruction       Interpretation
88:C918   8   8   LDA #$47
88:C91A   8   8   JSL $8088A2       ; Actor $65 sends $47 from the current owner position.
88:C91E   8   8   RTS               ; Return directly.
```

### 88:CC13

Actor $65 request $13.

```asm
; Source    M   X   Instruction       Interpretation
88:CC13   8   8   LDA #$13
88:CC15   8   8   JSL $8088A2       ; Actor $65 sends $13 from the current owner position.
88:CC19   8   8   LDA $35           ; Reload A from $35.
```

### 88:D24F

Actor $66 request $0E.

```asm
; Source    M   X   Instruction       Interpretation
88:D24F   8   8   LDA #$0E
88:D251   8   8   JSL $8088A2       ; Actor $66 sends $0E from the current owner position.
88:D255   8   8   LDA #$0E          ; Reload A from #$0E.
```

### 88:D515

Actor $66 request $03.

```asm
; Source    M   X   Instruction       Interpretation
88:D515   8   8   LDA #$03
88:D517   8   8   JSL $8088A2       ; Actor $66 sends $03 from the current owner position.
88:D51B   8   8   LDA #$09          ; Reload A from #$09.
```

### 88:D5E2

Actor $66 request $21.

```asm
; Source    M   X   Instruction       Interpretation
88:D5E2   8   8   LDA #$21
88:D5E4   8   8   JSL $8088A2       ; Actor $66 sends $21 from the current owner position.
88:D5E8   8   8   DEC $34           ; Test countdown by decrementing $34.
```

### 88:E8C5

Actor $6B request $44.

```asm
; Source    M   X   Instruction       Interpretation
88:E8C5   8   8   LDA #$44
88:E8C7   8   8   JSL $8088A2       ; Actor $6B sends $44 from the current owner position.
88:E8CB   8   8   LDA #$0C          ; Reload A from #$0C.
```

## Sources

- `XSharp/Engine/NativeSounds.cs`
- `XSharp/Engine/Sound/NativeSoundPlayback.cs`
- `XSharp/Engine/CommonAudio.cs`
- `XSharp/Engine/Players/CommonAudioProfile.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Compressor.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RayTrap.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Gulpfer.cs`
- `XSharpShared/Engine/Enemies/X1/X1GulpferControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/FlamePillar.cs`
- `XSharp.Enemies.Common/Native/FlamePillarControl.cs`

## Open questions

- Arithmetic checks covered all 65,536 possible wrapped word differences. Subtracting one pixel produces byte $FF, while adding one produces zero. Differences -253 and +253 give $81 and $7E. At +254 the result reaches $7F. The parameter is consistent with horizontal positioning. Peer-side interpretation and audible results were outside this review.
- The assigned index contains 109 distinct sites in six banks. The ten samples and all additional sites were verified against their full long operands and prior instruction boundaries. In 105 cases the preceding instruction is an immediate load. Alternate branches can also supply A. The other four use two marker combinations, a bounded addition and a table value. This count describes the index only. Additional executable routes and their invocation rates remain unknown. Uninterrupted production of 16 pairs from equal cursors makes them equal again, which the reader treats as empty. Actual queue depth and dropped events remain unmeasured.
- ArmorSoldier, Compressor, CragMan, RayTrap, Gulpfer and FlamePillar retain corresponding command numbers. The reviewed XSharp NativeSoundRequest carries game, command, context, action, source name and frame plus host options. It has no signed owner-relative X field. NativeSoundRequested fires before playback readiness checks. NativeSoundPlayback can deduplicate within one frame and chooses shared channels 4, 6 or 7 when no explicit channel is requested. This code provides no equivalent of the CPU interrupt queue or acknowledgement delay.
- The native ordinary receiver may issue $3C before subtracting punch damage and then $11 for positive remaining HP. Even zero ordinary damage reaches $11 if HP stays positive. Enemy.PlayNativeDamageSound selects one common action per invocation. It queries availability without issuing a request on nonpositive damage. For a positive punch it selects RideArmorPunch. The default X1 command mapping distinguishes $3C and $11. Other callbacks or profiles may change the full managed event sequence. No runtime counts or exact frame equivalence are asserted.
- The endpoint setup reloads the saved owner X from $0000 after using that scratch for the side. A zero X selects $0580 plus eight, while any nonzero X selects $0770 plus eight. Both endpoints can therefore submit from the same horizontal origin despite distinct attribute selectors. Actual actor coordinates, peer response and contention remain unobserved.
