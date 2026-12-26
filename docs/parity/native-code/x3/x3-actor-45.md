# X3 — Godkarmachine arrival and handoff

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage $0A has one type 3 ID $45 placement at event 127. The parent creates up to two more $45 records whose subtypes are offsets two and four. Progression bits determine which allocations are attempted. Successful allocations determine the message. With neither participant the parent advances progression and releases its slot. With at least one it opens a hardware window and retries allocation of the distinct combat actor $5D. XSharp uses one door owner throughout.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $3C stage-$0A stream | $F5AE | 7 | Index 127. Type three ID $45, subtype zero, X 5808, Y 1920, match zero, flags four. The package retains an original_object with subid zero. | `00:DD8B`, `00:DD8E`, `80:DD20`, `07:8AAE` |
| Bank $3C stage-$0A stream | $F5B6 | 7 | The next event is a distinct ID $5A at (5856, 1600), index 128. The admission decision is upstream of the $45 role dispatcher. | `00:DD8B`, `00:DD8E`, `80:DD20` |
| Actor $45 record at D | +$00 | 1 | A nonzero leading byte admits an actor to the normal pass. Allocation requires the first two bytes clear together. | `80:DCC8`, `80:DCCA`, `02:D8AC`, `07:8DF1` |
| Actor $45 record at D | +$01 | 1 | Primary offset zero selects initialization, two selects the active role and four selects local release. | `07:8AA3`, `07:8B19`, `07:8B60`, `07:8B8E`, `07:8DB0` |
| Actor $45 record at D | +$02 | 1 | Role-dependent action. During parent initialization one requests program $0D and two waits for its task. Active parent actions use offsets zero through eight. Children use zero through four. | `07:8AB9`, `07:8AE1`, `07:8BA3`, `07:8CB4`, `07:8D2D`, `07:8C90` |
| Actor $45 record at D | +$05 | 2 | Parent integer X supplies the window center through its low byte. Children start at camera X plus 160 and 208. Their convergence writes only the low byte. | `07:8C0F`, `07:8B45`, `07:8B73`, `07:8D24`, `07:8D9D` |
| Actor $45 record at D | +$08 | 2 | Child integer Y. Alternates around the stored target and finally snaps to it. | `07:8B50`, `07:8B7E`, `05:98E3`, `05:98EC`, `05:98FA` |
| Actor $45 record at D | +$0A | 1 | The newly allocated participants retain ID $45. The separate combat actor takes ID $5D. | `07:8DF6`, `07:8CA8` |
| Actor $45 record at D | +$0B | 1 | Raw subtype used as a byte offset. Only zero is placed. Successful child writes produce two for the left slot and four for the right. | `07:8AAE`, `07:8B98`, `07:8DC3`, `07:8DDE` |
| Actor $45 record at D | +$11 | 1 | Participant attributes $2D or $2F, set after allocation. | `07:8DC8`, `07:8DE3` |
| Actor $45 record at D | +$12 | 1 | Both participants begin at priority four. A left participant taking a convergence step writes two. | `07:8E03`, `07:8D28` |
| Actor $45 record at D | +$16 | 1 | Dynamic assembly selector $AC for both participants. The catalog default for ID $45 is a different byte. | `07:8DFB` |
| Actor $45 record at D | +$1A | 2 | Remaining vertical displacement in pixels, initialized to 240. Only odd calls subtract the decrement. | `07:8B5A`, `07:8B88`, `05:98DC`, `05:98DE` |
| Actor $45 record at D | +$1C | 2 | Initial decrement 32. The helper shifts the low byte on counts 8, 16, 24 and 32. The high byte starts zero. | `07:8B55`, `07:8B83`, `05:98D2`, `05:98DC` |
| Actor $45 record at D | +$1E | 2 | Target Y, sampled as camera Y plus 160 at child setup. | `07:8B4E`, `07:8B7C`, `05:98E1`, `05:98E7`, `05:98F8` |
| Actor $45 record at D | +$34 | 1 | Parent absence mask. Start at three and remove bit zero after left allocation, bit one after right allocation. Three bypasses the combat route entirely. | `07:8AF9`, `07:8DCD`, `07:8DE8`, `07:8B15`, `07:8BBF` |
| Actor $45 record at D | +$35 | 1 | Left window edge. Enter at 176 for the placed X. Subtraction clamps a wrapped byte to zero. | `07:8C17`, `07:8C5E`, `07:8C63`, `07:8C6B` |
| Actor $45 record at D | +$36 | 1 | Right window edge. Stops at $FF on update 39 from center 176. | `07:8C19`, `07:8C4A`, `07:8C4E`, `07:8C59` |
| Actor $45 record at D | +$38 | 1 | Expansion step one, two or four. Only the old left edge being zero selects the final signal. | `07:8C48`, `07:8C51`, `07:8C60`, `07:8C63` |
| Actor $45 record at D | +$39 | 1 | Child arrival count, then remaining 24 convergence steps. In the parent this is an independent expansion counter. | `05:98CA`, `07:8CCB`, `07:8D44`, `07:8D22`, `07:8D9B`, `07:8C32` |
| Actor $45 record at D | +$3A | 1 | Child caches the speaker-state byte. The previous value, compared with zero, determines which script to select on a change. | `07:8CCD`, `07:8D46`, `07:8CEA`, `07:8CEF`, `07:8D63`, `07:8D68` |
| Shared control data | $1FD8 | 1 | Bit one set suppresses subtype two. Bits two and three must both be set to suppress subtype four. Bit zero does not participate in these two tests. | `07:8AFB`, `07:8AFE`, `07:8B05`, `07:8B08`, `07:8B0A` |
| Shared control data | $1FAF | 1 | The no-child branch writes one before incrementing the independent transition byte. | `07:8B32`, `07:8B35` |
| Shared control data | $1F36 | 1 | Incremented when no participant was created, including the case where both requests failed for lack of space. | `07:8B35` |
| Shared control data | $1F18 | 1 | First object program $0D, later changed to $0C by the new actor. | `07:8AE5` |
| Shared control data | $0040 | 1 | The parent waits until the object task byte is zero. | `07:8AEC`, `07:8AEF` |
| Shared control data | $1F3F | 1 | Bit seven is set on a successful dialogue effect request. Parent and participants wait on its sign. The parent later sets it again before opening the window. | `02:FCE7`, `07:8BCB`, `07:8D0C`, `07:8D85`, `07:8C0C` |
| Shared control data | $1F50 | 1 | The two speaker checks compare this byte to two and one, respectively, only when $0060 equals two. | `07:8CD9`, `07:8CE0`, `07:8D52`, `07:8D59` |
| Shared control data | $1F51 | 1 | Speaker state sampled by each eligible participant and compared with its own +$3A. | `07:8CE7`, `07:8CEA`, `07:8D60`, `07:8D63` |
| Shared control data | $1F5F | 1 | Bit seven is set at message completion before the work-buffer transition. | `07:8BD5` |
| Shared control data | $2126 | 2 | Two adjacent byte registers. Each edge is initialized from the low byte of the placed X and updated independently. | `07:8C11`, `07:8C14`, `07:8C5B`, `07:8C6D` |
| Shared bank $7F | $CD90 | 1 | Single phase signal with no participant count or owner check. Zero at initialization, one written by either arrival, two permits convergence, three permits retirement and combat allocation. | `07:8AF3`, `07:8CD1`, `07:8D4A`, `07:8BCF`, `07:8C73`, `07:8C93`, `07:8DAA` |
| Shared bank $7F | $C940 | 256 | Saved low-RAM block copied from $0300 through $03FF with incrementing source and destination. The move temporarily changes DBR. | `07:8B20`, `07:8B23`, `07:8B26`, `07:8B29` |
| Shared bank $7F | $CB00 | 64 | The parent writes 32 words of $7FFF before polling the transition with byte offset $01C0 and word count 32. | `07:8BDE`, `07:8BE3`, `07:8BFC`, `07:8BFF`, `07:8C02` |
| Bank $08 object program directory | $8637 | 2 | Stage ten supplies displacement $01AA relative to $8623 before the selector is added. These directory entries store displacements. | `00:B21B`, `00:B21D`, `00:B221` |
| Bank $08 object program directory | $87E7 | 2 | Selector $0D adds $1A. Displacement $0968 leads to $08:8F8B with first resource ID $D5. | `07:8AE5`, `00:B212`, `00:B224`, `00:B22A` |
| Bank $08 object program directory | $87E5 | 2 | Selector $0C adds $18. Displacement $0B37 leads to $08:915A with first resource ID $D0. | `05:8E58`, `00:B212`, `00:B224`, `00:B22A` |
| Shared control data | $09CB | 1 | Only clock values divisible by eight allow the two-range reveal poll. The earlier parent poll has no such local gate. | `02:E1FD`, `02:E200`, `02:E202`, `07:8C02` |
| Shared control data | $1F1F | 2 | Combat actor page address published as the first 30-count wait expires. | `05:8F37`, `05:8F38` |
| Shared control data | $1F57 | 1 | Reveal mask starts at zero and bits zero and one latch independently. The test compares the entire byte with three. At battle start the field becomes the response selector. | `05:8EFF`, `05:8F12`, `02:E22E`, `02:E247`, `05:8F79` |
| Shared control data | $1F54 | 3 | Combat state mirror. Primary, action and substep are copied individually. An active $43 support reads the primary byte. | `05:8FDF`, `05:8FE4`, `05:8FE9`, `32:F3DC` |
| Shared control data | $0480 | 64 | Combat setup copies this range to $7F:CAC0, then fills it with 32 words of $7FFF. It is restored by the second gated poll. | `05:8E68`, `05:8E6B`, `05:8E71`, `05:8E7B`, `02:E23A` |
| Shared control data | $0322 | 222 | Arrival fills 111 words from $03FE down through $0322. The later 112-word restoration also includes $0320. | `07:8C7C`, `07:8C7E`, `07:8C83`, `02:E221` |
| Combat owner $5D at D | +$01 | 1 | Zero during setup. The fill completes by writing two. Lethal active response writes four. | `05:8E14`, `05:8E96`, `05:8F71`, `05:8FC7` |
| Combat owner $5D at D | +$02 | 1 | Offsets zero, two and four govern setup. Active offsets zero, two, four and six select the initial wait or one of three attacks. | `05:8E47`, `05:8E54`, `05:8ED7`, `05:8F73`, `05:8F96`, `05:900B` |
| Combat owner $5D at D | +$03 | 1 | Reveal substep. The sequence resets the mask, waits for three, runs two unequal timer checks, primes the fill and adds HP at offset ten. | `05:8EDE`, `05:8EFD`, `05:8F26`, `05:8F2F`, `05:8F47`, `05:8F4C` |
| Combat owner $5D at D | +$05 | 2 | Integer X begins at camera X plus 156. It is independent of the $45 event anchor and participant convergence point. | `05:8EB5`, `05:8EB8`, `05:9353`, `05:9355` |
| Combat owner $5D at D | +$08 | 2 | Integer Y begins at camera Y plus 138. A second sample in +$1E is 256 below this value. | `05:8EBE`, `05:8EC1`, `05:8EC4`, `05:8EC7` |
| Combat owner $5D at D | +$26 | 1 | Contact damage set to eight immediately after initialization. | `05:8E8E`, `05:8E9E` |
| Combat owner $5D at D | +$27 | 1 | Cleared during setup. Every second fill call raises low seven bits through 32 and sets bit seven. The next eligible comparison begins combat. | `05:8EA0`, `05:8F5B`, `05:8F5D`, `05:8F5F`, `05:8F66` |
| Combat owner $5D at D | +$28 | 1 | Ordinary receiver $14 from the shared defaults, copied into the support actor. A nonlethal response can temporarily switch it to one. | `05:8E8E`, `05:8F77`, `05:8FBD`, `05:930A`, `05:930C` |
| Combat owner $5D at D | +$39 | 1 | Reloaded with 30 for each reveal delay, two for health and ten for the first active wait. The second reveal delay tests before decrementing. | `05:8F22`, `05:8F33`, `05:8F3E`, `05:8F50`, `05:8F7E`, `05:8FFC` |
| Linked actor $43 at D | +$0B | 1 | The fill-time allocation writes subtype zero. Other roles use their own table entries. | `05:9307`, `32:F302`, `32:F304` |
| Linked actor $43 at D | +$3E | 2 | Direct-page address of the combat owner recorded in the new actor. Neither $45 participant has this backlink initializer. | `05:935D`, `05:935E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAB9` | `60 FC` | `80` | `80:FC60` | `80:DD24` | Actor $45 uses a two-byte word at $FA2F plus $8A. Program-bank $80 mirrors bank zero. |
| `07:8AA8` | `AE 8A` | `07` | `07:8AAE` | `07:8AA5` | Primary zero branches by subtype. |
| `07:8AAA` | `98 8B` | `07` | `07:8B98` | `07:8AA5` | Primary two enters the active path. |
| `07:8AAC` | `A2 8D` | `07` | `07:8DA2` | `07:8AA5` | Primary four handles the final path. |
| `07:8AB3` | `B9 8A` | `07` | `07:8AB9` | `07:8AB0` | Offset zero selects the only placed subtype. |
| `07:8AB5` | `3C 8B` | `07` | `07:8B3C` | `07:8AB0` | Offset two selects the first alternative. |
| `07:8AB7` | `6A 8B` | `07` | `07:8B6A` | `07:8AB0` | Offset four selects the second alternative. |
| `3C:CE5F` | `F3 F1` | `3C` | `3C:F1F3` | `00:DD8B` | Stage $0A source stream. |
| `07:8B9D` | `A3 8B` | `07` | `07:8BA3` | `07:8B9A` | Subtype zero governs arrival and handoff. |
| `07:8B9F` | `B4 8C` | `07` | `07:8CB4` | `07:8B9A` | Subtype two runs the left participant. |
| `07:8BA1` | `2D 8D` | `07` | `07:8D2D` | `07:8B9A` | Subtype four runs the right participant. |
| `07:8BA8` | `B2 8B` | `07` | `07:8BB2` | `07:8BA5` | Action zero waits for a nonzero phase. |
| `07:8BAA` | `C8 8B` | `07` | `07:8BC8` | `07:8BA5` | Action two tests the dialogue gate. |
| `07:8BAC` | `F1 8B` | `07` | `07:8BF1` | `07:8BA5` | Action four polls the common transition. |
| `07:8BAE` | `32 8C` | `07` | `07:8C32` | `07:8BA5` | Action six opens the window. |
| `07:8BB0` | `93 8C` | `07` | `07:8C93` | `07:8BA5` | Action eight requests the combat owner. |
| `07:8CB9` | `BF 8C` | `07` | `07:8CBF` | `07:8CB6` | Left action zero alternates Y toward the target. |
| `07:8CBB` | `D9 8C` | `07` | `07:8CD9` | `07:8CB6` | Left action two watches the speaker and message gate. |
| `07:8CBD` | `16 8D` | `07` | `07:8D16` | `07:8CB6` | Left action four increments X. |
| `07:8D32` | `38 8D` | `07` | `07:8D38` | `07:8D2F` | Right action zero shares the arrival helper. |
| `07:8D34` | `52 8D` | `07` | `07:8D52` | `07:8D2F` | Right action two checks the second speaker gate. |
| `07:8D36` | `8F 8D` | `07` | `07:8D8F` | `07:8D2F` | Right action four decrements X. |
| `80:FC61` | `A3 8A 07` | encoded | `07:8AA3` | `80:FC60` | Keep the current actor direct page while crossing banks. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Call the actor dispatcher. |
| `07:8AC2` | `6D 85 00` | encoded | `00:856D` | `07:8AC1` | Issue the initial request with Y one and A $F6. |
| `07:8AD9` | `CA D1 04` | encoded | `04:D1CA` | `07:8AD8` | Tail-call player control. A no-op there does not undo the action update. |
| `07:8AE9` | `DC B1 00` | encoded | `00:B1DC` | `07:8AE8` | Request the common object service. |
| `07:8B03` | `B6 8D` | `07` | `07:8DB6` | `07:8B02` | Try subtype two. |
| `07:8B0F` | `D1 8D` | `07` | `07:8DD1` | `07:8B0E` | Try subtype four. |
| `07:8B39` | `28 D9 02` | encoded | `02:D928` | `07:8B38` | Release locally without entering the participant wait. |
| `07:8B67` | `67 B9 04` | encoded | `04:B967` | `07:8B66` | Start script three. |
| `07:8B95` | `67 B9 04` | encoded | `04:B967` | `07:8B94` | Start script five. |
| `07:8BC5` | `B1 FC 02` | encoded | `02:FCB1` | `07:8BC4` | Enter the shared message service. |
| `07:8C03` | `16 E0 02` | encoded | `02:E016` | `07:8C02` | Call the transition service. |
| `07:8C9E` | `A7 D8 02` | encoded | `02:D8A7` | `07:8C9D` | Search the ordinary actor pool with wide X. |
| `07:8CAE` | `28 D9 02` | encoded | `02:D928` | `07:8CAD` | Release the placed actor only after the successful write. |
| `07:8DA3` | `28 D9 02` | encoded | `02:D928` | `07:8DA2` | Use the local release tail without a source-marker store. |
| `07:8DB9` | `A7 D8 02` | encoded | `02:D8A7` | `07:8DB8` | Search for one empty actor slot. |
| `07:8DBF` | `ED 8D` | `07` | `07:8DED` | `07:8DBE` | Initialize the acquired record. |
| `07:8DD4` | `A7 D8 02` | encoded | `02:D8A7` | `07:8DD3` | Search the same pool again. |
| `07:8DDA` | `ED 8D` | `07` | `07:8DED` | `07:8DD9` | Initialize a distinct record. |
| `07:8CC0` | `CA 98 05` | encoded | `05:98CA` | `07:8CBF` | Update the alternating displacement. |
| `07:8CD6` | `36 D6 02` | encoded | `02:D636` | `07:8CD5` | Continue to visibility processing. |
| `07:8CF8` | `67 B9 04` | encoded | `04:B967` | `07:8CF7` | Select script three when the old state was zero. |
| `07:8D02` | `67 B9 04` | encoded | `04:B967` | `07:8D01` | Select script four when the old state was nonzero. |
| `07:8D06` | `4A B9 04` | encoded | `04:B94A` | `07:8D05` | Advance only under the speaker gate. |
| `07:8D13` | `36 D6 02` | encoded | `02:D636` | `07:8D12` | Submit the participant. |
| `07:8D2B` | `A6 8D` | `07` | `07:8DA6` | `07:8D2A` | Check retirement after the step. |
| `07:8D39` | `CA 98 05` | encoded | `05:98CA` | `07:8D38` | Use the same alternating displacement routine. |
| `07:8D4F` | `36 D6 02` | encoded | `02:D636` | `07:8D4E` | Continue to visibility processing. |
| `07:8D71` | `67 B9 04` | encoded | `04:B967` | `07:8D70` | Select script five when the old value was zero. |
| `07:8D7B` | `67 B9 04` | encoded | `04:B967` | `07:8D7A` | Select script six when the old state was nonzero. |
| `07:8D7F` | `4A B9 04` | encoded | `04:B94A` | `07:8D7E` | Advance only under the speaker gate. |
| `07:8D8C` | `36 D6 02` | encoded | `02:D636` | `07:8D8B` | Submit the participant. |
| `07:8DA0` | `A6 8D` | `07` | `07:8DA6` | `07:8D9F` | Continue to the common retirement check. |
| `07:8DB3` | `36 D6 02` | encoded | `02:D636` | `07:8DB2` | Submit once more. The next primary dispatch reaches the release tail. |
| `02:FCC9` | `59 D8 02` | encoded | `02:D859` | `02:FCC8` | Request an effect slot through the shared allocator. |
| `80:FAE9` | `D8 FC` | `80` | `80:FCD8` | `80:DD24` | New actor ID $5D. Index $BA into $FA2F. |
| `05:8E19` | `47 8E` | `05` | `05:8E47` | `05:8E16` | Combat primary zero dispatches setup. |
| `05:8E1B` | `8E 8F` | `05` | `05:8F8E` | `05:8E16` | Combat primary two starts active logic. |
| `05:8E1D` | `09 92` | `05` | `05:9209` | `05:8E16` | Combat primary four enters defeat handling. |
| `05:8E4C` | `52 8E` | `05` | `05:8E52` | `05:8E49` | Request the combat object program. |
| `05:8E4E` | `5F 8E` | `05` | `05:8E5F` | `05:8E49` | Poll the task before initializing the owner. |
| `05:8E50` | `DE 8E` | `05` | `05:8EDE` | `05:8E49` | Reveal and health-fill dispatcher. |
| `05:8EEF` | `FB 8E` | `05` | `05:8EFB` | `05:8EE0` | Offset zero clears the window. |
| `05:8EF1` | `0F 8F` | `05` | `05:8F0F` | `05:8EE0` | Offset two polls the completion byte. |
| `05:8EF3` | `29 8F` | `05` | `05:8F29` | `05:8EE0` | Offset four decrements before testing. |
| `05:8EF5` | `3E 8F` | `05` | `05:8F3E` | `05:8EE0` | Offset six tests before decrement. |
| `05:8EF7` | `4A 8F` | `05` | `05:8F4A` | `05:8EE0` | Offset eight primes the fill. |
| `05:8EF9` | `53 8F` | `05` | `05:8F53` | `05:8EE0` | Offset ten performs the fill. |
| `05:8FF4` | `FC 8F` | `05` | `05:8FFC` | `05:8F98` | First active action waits ten calls. |
| `05:8FF6` | `20 90` | `05` | `05:9020` | `05:8F98` | Action two after the low random bit is clear. |
| `05:8FF8` | `55 91` | `05` | `05:9155` | `05:8F98` | Action four after the low random bit is set. |
| `05:8FFA` | `C8 91` | `05` | `05:91C8` | `05:8F98` | Action six for a high enough player X byte. |
| `80:FAB5` | `56 FC` | `80` | `80:FC56` | `80:DD24` | New support actor $43. Byte offset $86 from the actor table base. |
| `32:F2EE` | `FA F2` | `32` | `32:F2FA` | `32:F2EB` | Initial support dispatch. |
| `32:F2F0` | `DC F3` | `32` | `32:F3DC` | `32:F2EB` | Active support dispatch reads the mirrored primary. |
| `32:F307` | `0F F3` | `32` | `32:F30F` | `32:F304` | Subtype zero of the newly allocated support record. |
| `00:B1ED` | `FC B1` | `00` | `00:B1FC` | `00:8148` | The complete 16-bit immediate is copied via $00:81A6 to $0042. The bank-zero indexed jump at task slot $10 consumes this entry. |
| `80:FCD9` | `14 8E 05` | encoded | `05:8E14` | `80:FCD8` | Actor $5D has its own controller. |
| `05:8E5C` | `DC B1 00` | encoded | `00:B1DC` | `05:8E5B` | Use the same object task service as the parent. |
| `05:8E8F` | `5C E1 02` | encoded | `02:E15C` | `05:8E8E` | Apply common ID defaults. The following stores deliberately override several of them. |
| `05:8EE4` | `36 D6 02` | encoded | `02:D636` | `05:8EE3` | Update visibility after the substep. |
| `05:8EE8` | `4A B9 04` | encoded | `04:B94A` | `05:8EE7` | Advance the script. |
| `05:8EEC` | `A2 BC 04` | encoded | `04:BCA2` | `05:8EEB` | Enter the transfer service. |
| `05:8F0B` | `67 B9 04` | encoded | `04:B967` | `05:8F0A` | Initialize script zero. |
| `05:8F17` | `FD E1 02` | encoded | `02:E1FD` | `05:8F16` | Otherwise poll the two ranges. |
| `05:8F6B` | `2B 80 01` | encoded | `01:802B` | `05:8F6A` | Issue one cue for the increment. The 32nd addition at call 64 still returns here. |
| `05:8F81` | `FC 92` | `05` | `05:92FC` | `05:8F80` | Attempt a supporting actor. Failure does not hold this transition. |
| `05:8F84` | `EF D1 04` | encoded | `04:D1EF` | `05:8F83` | Request player release conditionally. |
| `05:8F8A` | `BC 84 00` | encoded | `00:84BC` | `05:8F89` | Invoke the battle-start service. |
| `05:8F8F` | `D5 D8 04` | encoded | `04:D8D5` | `05:8F8E` | Invoke the common boss service. |
| `05:8F93` | `64 DF 02` | encoded | `02:DF64` | `05:8F92` | Run the shared update before selecting an action. |
| `05:8F9C` | `36 D6 02` | encoded | `02:D636` | `05:8F9B` | Submit the combat actor. |
| `05:8FA0` | `74 CB 04` | encoded | `04:CB74` | `05:8F9F` | Run the weapon response scan. |
| `05:8FAC` | `31 CB 04` | encoded | `04:CB31` | `05:8FAB` | Otherwise check player contact. |
| `05:8FD6` | `6D 85 00` | encoded | `00:856D` | `05:8FD5` | Send a transition request. |
| `05:8FDA` | `CA D1 04` | encoded | `04:D1CA` | `05:8FD9` | Apply the player gate. |
| `05:8FED` | `4A B9 04` | encoded | `04:B94A` | `05:8FEC` | Advance the script. |
| `05:8FF1` | `A2 BC 04` | encoded | `04:BCA2` | `05:8FF0` | Enter the transfer service. |
| `05:900F` | `35 BE 04` | encoded | `04:BE35` | `05:900E` | Advance the shared generator. |
| `05:92FF` | `A7 D8 02` | encoded | `02:D8A7` | `05:92FE` | Allocate a separate 64-byte actor. |
| `05:9305` | `36 93` | `05` | `05:9336` | `05:9304` | Initialize the linked record. |
| `80:FC57` | `E9 F2 32` | encoded | `32:F2E9` | `80:FC56` | Enter bank $32 with the child's D. |
| `00:B1DD` | `E0 B1` | `00` | `00:B1E0` | `00:B1DC` | Register the deferred service before returning. |
| `00:B1F5` | `A3 81` | `00` | `00:81A3` | `00:B1F4` | Write the scheduler record. |
| `00:B28B` | `5A 81` | `00` | `00:815A` | `00:B28A` | Retire the task. |
| `02:E02F` | `9D E0` | `02` | `02:E09D` | `02:E02E` | Advance to the next word. |
| `02:E0A3` | `1F E0` | `02` | `02:E01F` | `02:E0A2` | Otherwise compare again. |
| `02:E20C` | `19 E2` | `02` | `02:E219` | `02:E20B` | Poll the first range. |
| `02:E216` | `32 E2` | `02` | `02:E232` | `02:E215` | Poll the other range on the same eligible call. |
| `02:E225` | `16 E0 02` | encoded | `02:E016` | `02:E224` | Advance the channel components or detect equality. |
| `02:E23E` | `16 E0 02` | encoded | `02:E016` | `02:E23D` | Poll the same transition helper. |
| `3A:FA5F` | `02 D9 02` | encoded | `02:D902` | `3A:FA5E` | Other inputs take the event removal route. |
| `3A:FA63` | `E8 D3 04` | encoded | `04:D3E8` | `3A:FA62` | Count duplicates before modifying the route. |
| `3A:FA6C` | `94 FA` | `3A` | `3A:FA94` | `3A:FA6B` | Request the first patch. |
| `3A:FA71` | `94 FA` | `3A` | `3A:FA94` | `3A:FA70` | Request the second patch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Route an ordinary actor slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Cache current integer X before dispatch.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Cache integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the high visibility bit.
80:DD20   8   8   LDA $0A           ; Read the actor ID from the direct page.
80:DD22   8   8   ASL A             ; Double $45 in byte A for displacement $8A.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use $FA2F plus the byte displacement in the program bank.
```

### 80:FC60

Call the arrival controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FC60   8   8   JSL $078AA3       ; Keep the current actor direct page while crossing banks.
80:FC64   8   8   RTS               ; Return to the actor loop.
```

### 07:8AA3

Select the primary by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:8AA3   8   8   LDX $01           ; X is byte-sized in the actor pass. The routine field already holds a byte offset.
07:8AA5   8   8   JMP ($8AA8,X)     ; Read a word in program bank $07.
```

### 07:8AAE

Select an initialization path.

```asm
; Source    M   X   Instruction       Interpretation
07:8AAE   8   8   LDX $0B           ; Use the raw subtype as an offset.
07:8AB0   8   8   JMP ($8AB3,X)     ; Dispatch through a second three-word table.
```

### 00:DD75

Resolve the source stream for Doppler I.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB
00:DD76   8   8   PHD
00:DD77   8   8   PHP
00:DD78   8   8   REP #$20
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD               ; Use D zero.
00:DD7E  16   8   SEP #$30
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Use data bank $3C for the input directory.
00:DD84   8   8   LDA $1FAE         ; Read the stage index.
00:DD87   8   8   ASL A             ; Stage $0A selects byte offset $14.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; Read the bank-relative word at $3C:CE5F.
00:DD8E  16   8   STA $10           ; Start the stream at $3C:F1F3.
```

### 80:DCC0

Walk ordinary actor slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; First base is $0D18.
80:DCC5  16   8   TCD               ; Install D for each record.
80:DCC6  16   8   SEP #$30          ; Reset A and index widths before each call.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Ignore an inactive record.
80:DCCC   8   8   JSR $DD10         ; Call the actor dispatcher.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; The global gate can divert the remaining sweep.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add 64 bytes.
80:DCDA  16   8   CMP #$10D8        ; Stop before $10D8, for fifteen slots.
80:DCDD  16   8   BCC $80:DCC5
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 07:8AB9

Begin the placed subtype across successive calls.

```asm
; Source    M   X   Instruction       Interpretation
07:8AB9   8   8   LDA $02
07:8ABB   8   8   BNE $07:8ADC      ; Any nonzero action bypasses this one-time preparation.
07:8ABD   8   8   LDY #$01
07:8ABF   8   8   LDA #$F6
07:8AC1   8   8   JSL $00856D       ; Issue the initial request with Y one and A $F6.
07:8AC5   8   8   LDA #$01
07:8AC7   8   8   STA $02           ; Mark the next setup step.
07:8AC9   8   8   STZ $00CB         ; Clear the first of four local control mirrors.
07:8ACC   8   8   STZ $00CC
07:8ACF   8   8   STZ $00CD
07:8AD2   8   8   STZ $00CA         ; Clear the remaining mirror.
07:8AD5   8   8   STZ $2131         ; Clear the color math register.
07:8AD8   8   8   JML $04D1CA       ; Tail-call player control. A no-op there does not undo the action update.
```

### 07:8ADC

Select object program thirteen.

```asm
; Source    M   X   Instruction       Interpretation
07:8ADC   8   8   LDA $02
07:8ADE   8   8   DEC A             ; Decrement in A only.
07:8ADF   8   8   BNE $07:8AEC      ; The old value one alone enters the program request.
07:8AE1   8   8   INC $02           ; Increment the stored action to two before issuing it.
07:8AE3   8   8   LDA #$0D
07:8AE5   8   8   STA $1F18         ; Write $0D to the object-program byte.
07:8AE8   8   8   JML $00B1DC       ; Request the common object service.
```

### 07:8AEC

Check readiness and create the arrival participants.

```asm
; Source    M   X   Instruction       Interpretation
07:8AEC   8   8   LDA $0040
07:8AEF   8   8   BNE $07:8B2F      ; A busy task at $0040 keeps this setup step.
07:8AF1   8   8   LDA #$00
07:8AF3   8   8   STA $7FCD90       ; Clear the shared phase byte.
07:8AF7   8   8   LDA #$03
07:8AF9   8   8   STA $34           ; Start with both absence bits set.
07:8AFB   8   8   LDA $1FD8
07:8AFE   8   8   BIT #$02          ; Test bit one of the progression byte.
07:8B00   8   8   BNE $07:8B05      ; A set bit suppresses the first request.
07:8B02   8   8   JSR $8DB6         ; Try subtype two.
07:8B05   8   8   LDA $1FD8
07:8B08   8   8   AND #$0C          ; Isolate bits two and three independently of the prior gate.
07:8B0A   8   8   CMP #$0C
07:8B0C   8   8   BEQ $07:8B11      ; Only the full pair suppresses the second request.
07:8B0E   8   8   JSR $8DD1         ; Try subtype four.
07:8B11   8   8   LDA $34
07:8B13   8   8   CMP #$03
07:8B15   8   8   BEQ $07:8B30      ; If both absence bits remain set, take the alternate exit.
07:8B17   8   8   LDA #$02
07:8B19   8   8   STA $01           ; Enter active primary two.
07:8B1B   8   8   STZ $02           ; Start action zero.
07:8B1D   8   8   REP #$30
07:8B1F  16  16   PHB               ; Preserve the data bank around the block move.
07:8B20  16  16   LDX #$0300        ; Source low address $0300.
07:8B23  16  16   LDY #$C940        ; Destination low address $C940.
07:8B26  16  16   LDA #$00FF        ; A is the transfer length minus one.
07:8B29  16  16   MVN $00,$7F       ; Copy 256 bytes from $00:0300 to $7F:C940.
07:8B2C  16  16   PLB               ; Restore the data bank.
07:8B2D  16  16   SEP #$30          ; Narrow both register classes.
07:8B2F   8   8   RTL
```

### 07:8B30

Exit with no participants.

```asm
; Source    M   X   Instruction       Interpretation
07:8B30   8   8   LDA #$01
07:8B32   8   8   STA $1FAF         ; Store one to the progression byte.
07:8B35   8   8   INC $1F36         ; Increment the separate stage control.
07:8B38   8   8   JML $02D928       ; Release locally without entering the participant wait.
```

### 07:8B3C

Initialize the left participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8B3C   8   8   REP #$21
07:8B3E  16   8   LDA #$00A0
07:8B41  16   8   CLC
07:8B42  16   8   ADC $1E5D         ; Add 160 to current camera X.
07:8B45  16   8   STA $05           ; Save integer X.
07:8B47  16   8   LDA #$00A0
07:8B4A  16   8   CLC
07:8B4B  16   8   ADC $1E60         ; Add 160 to camera Y.
07:8B4E  16   8   STA $1E           ; Keep the target Y in a word.
07:8B50  16   8   STZ $08           ; Clear integer Y before the first alternating step.
07:8B52  16   8   LDA #$0020
07:8B55  16   8   STA $1C           ; Initial decrement is 32.
07:8B57  16   8   LDA #$00F0
07:8B5A  16   8   STA $1A           ; Initial displacement is 240.
07:8B5C  16   8   SEP #$20
07:8B5E   8   8   LDA #$02
07:8B60   8   8   STA $01           ; Enter primary two.
07:8B62   8   8   STZ $39           ; Clear the per-child counter.
07:8B64   8   8   LDA #$03
07:8B66   8   8   JML $04B967       ; Start script three.
```

### 07:8B6A

Initialize the right participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8B6A   8   8   REP #$21
07:8B6C  16   8   LDA #$00D0
07:8B6F  16   8   CLC
07:8B70  16   8   ADC $1E5D         ; Add 208 to current camera X.
07:8B73  16   8   STA $05           ; Set integer X.
07:8B75  16   8   LDA #$00A0
07:8B78  16   8   CLC
07:8B79  16   8   ADC $1E60
07:8B7C  16   8   STA $1E           ; Save camera Y plus 160.
07:8B7E  16   8   STZ $08           ; Clear integer Y.
07:8B80  16   8   LDA #$0020
07:8B83  16   8   STA $1C           ; Initial decrement is 32.
07:8B85  16   8   LDA #$00F0
07:8B88  16   8   STA $1A           ; Initial displacement is 240.
07:8B8A  16   8   SEP #$20
07:8B8C   8   8   LDA #$02
07:8B8E   8   8   STA $01           ; Enter primary two.
07:8B90   8   8   STZ $39           ; Clear the counter.
07:8B92   8   8   LDA #$05
07:8B94   8   8   JML $04B967       ; Start script five.
```

### 07:8B98

Choose the active role.

```asm
; Source    M   X   Instruction       Interpretation
07:8B98   8   8   LDX $0B           ; Use the subtype directly.
07:8B9A   8   8   JMP ($8B9D,X)     ; Jump through the bank-$07 role table.
```

### 07:8BA3

Dispatch the placed actor's action.

```asm
; Source    M   X   Instruction       Interpretation
07:8BA3   8   8   LDX $02           ; Read an unscaled even offset.
07:8BA5   8   8   JMP ($8BA8,X)     ; The five observed words cover offsets zero through eight.
```

### 07:8BB2

Wait for a participant and submit the dialogue selector.

```asm
; Source    M   X   Instruction       Interpretation
07:8BB2   8   8   LDA $7FCD90
07:8BB6   8   8   BEQ $07:8BF0      ; A zero shared byte leaves the actor waiting.
07:8BB8   8   8   LDA #$02
07:8BBA   8   8   STA $02           ; Select action two before starting dialogue.
07:8BBC   8   8   LDA #$4C
07:8BBE   8   8   SEC
07:8BBF   8   8   SBC $34           ; Subtract the remaining absence bits from $4C.
07:8BC1   8   8   STA $0008         ; Write the resulting selector to low scratch.
07:8BC4   8   8   JML $02FCB1       ; Enter the shared message service.
```

### 07:8BC8

Wait for the message gate to clear.

```asm
; Source    M   X   Instruction       Interpretation
07:8BC8   8   8   LDA $1F3F
07:8BCB   8   8   BMI $07:8BF0      ; A negative $1F3F retains this action.
07:8BCD   8   8   LDA #$02
07:8BCF   8   8   STA $7FCD90       ; Write two to allow child convergence.
07:8BD3   8   8   LDA #$80
07:8BD5   8   8   TSB $1F5F         ; Set bit seven of the control byte.
07:8BD8   8   8   LDA #$04
07:8BDA   8   8   STA $02           ; Enter action four.
07:8BDC   8   8   REP #$20
07:8BDE  16   8   LDX #$3E          ; Start at byte displacement $3E.
07:8BE0  16   8   LDA #$7FFF
07:8BE3  16   8   STA $7FCB00,X     ; Fill one word of the 32-word work area.
07:8BE7  16   8   DEX
07:8BE8  16   8   DEX
07:8BE9  16   8   BPL $07:8BE3      ; Decrement twice and continue through offset zero.
07:8BEB  16   8   STA $0300         ; Also set the word at $0300.
07:8BEE  16   8   SEP #$20          ; Restore byte A.
07:8BF0   8   8   RTL
```

### 07:8BF1

Run the shared transition before the window opens.

```asm
; Source    M   X   Instruction       Interpretation
07:8BF1   8   8   REP #$30
07:8BF3  16  16   LDA #$7FFF
07:8BF6  16  16   STA $0300         ; Refresh the first word.
07:8BF9  16  16   LDA #$0020
07:8BFC  16  16   STA $0008         ; Supply $0020 through low scratch.
07:8BFF  16  16   LDX #$01C0        ; Use word X $01C0.
07:8C02  16  16   JSL $02E016       ; Call the transition service.
07:8C06  16  16   SEP #$30          ; Restore byte widths without changing carry.
07:8C08   8   8   BCS $07:8C31      ; Carry set waits in this action.
07:8C0A   8   8   LDA #$80
07:8C0C   8   8   TSB $1F3F         ; Set bit seven of $1F3F.
07:8C0F   8   8   LDA $05           ; Use the low byte of the placed actor X, $B0 at X 5808.
07:8C11   8   8   STA $2126         ; Initialize the left hardware bound.
07:8C14   8   8   STA $2127         ; Initialize the right hardware bound.
07:8C17   8   8   STA $35           ; Save the local left edge.
07:8C19   8   8   STA $36           ; Save the local right edge.
07:8C1B   8   8   STZ $39           ; Reset the window counter.
07:8C1D   8   8   LDA #$03
07:8C1F   8   8   STA $212E         ; Select mask three.
07:8C22   8   8   STA $1FA9         ; Store the associated control byte.
07:8C25   8   8   LDA #$22
07:8C27   8   8   STA $00C5         ; Store $22 in the mirror.
07:8C2A   8   8   STA $2123         ; Write the window selector register.
07:8C2D   8   8   LDA #$06
07:8C2F   8   8   STA $02           ; Enter action six.
07:8C31   8   8   RTL
```

### 07:8C32

Choose the expansion step after incrementing the counter.

```asm
; Source    M   X   Instruction       Interpretation
07:8C32   8   8   INC $39           ; The first call observes one.
07:8C34   8   8   LDA $39
07:8C36   8   8   CMP #$10
07:8C38   8   8   BMI $07:8C46      ; Values one through fifteen take the one-unit path.
07:8C3A   8   8   CMP #$20
07:8C3C   8   8   BMI $07:8C42      ; Values sixteen through 31 take the two-unit path.
07:8C3E   8   8   LDA #$04          ; Starting at 32 use four.
07:8C40   8   8   BRA $07:8C48      ; Apply the chosen step.
```

### 07:8C42

Choose a two-unit step.

```asm
; Source    M   X   Instruction       Interpretation
07:8C42   8   8   LDA #$02
07:8C44   8   8   BRA $07:8C48      ; Join the common update.
```

### 07:8C46

Widen both edges using byte arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
07:8C46   8   8   LDA #$01          ; Use one before the first threshold.
07:8C48   8   8   STA $38           ; Save the current step.
07:8C4A   8   8   LDA $36
07:8C4C   8   8   CMP #$FF
07:8C4E   8   8   BEQ $07:8C5E      ; A right edge of $FF skips the addition.
07:8C50   8   8   CLC
07:8C51   8   8   ADC $38           ; Otherwise add the step.
07:8C53   8   8   CMP #$80
07:8C55   8   8   BCS $07:8C59      ; When the new byte is still at least $80 keep it.
07:8C57   8   8   LDA #$FF          ; Clamp a wrapped small value to $FF.
07:8C59   8   8   STA $36
07:8C5B   8   8   STA $2127         ; Publish the new right edge.
07:8C5E   8   8   LDA $35
07:8C60   8   8   BEQ $07:8C71      ; Test the old left edge before subtracting. A zero here alone advances the action.
07:8C62   8   8   SEC
07:8C63   8   8   SBC $38           ; Subtract the same step.
07:8C65   8   8   CMP #$F0
07:8C67   8   8   BCC $07:8C6B      ; Keep results below $F0.
07:8C69   8   8   LDA #$00          ; Clamp the wrapped value to zero.
07:8C6B   8   8   STA $35
07:8C6D   8   8   STA $2126         ; Publish the new left edge.
07:8C70   8   8   RTL               ; Return even when this write first reached zero.
```

### 07:8C71

Signal completion on the later zero-entry call.

```asm
; Source    M   X   Instruction       Interpretation
07:8C71   8   8   LDA #$03
07:8C73   8   8   STA $7FCD90       ; Set the shared phase to three.
07:8C77   8   8   REP #$20
07:8C79  16   8   LDA #$7FFF
07:8C7C  16   8   LDX #$DE          ; Start at displacement $DE.
07:8C7E  16   8   STA $0320,X       ; Write a word at $0320 plus X.
07:8C81  16   8   DEX
07:8C82  16   8   DEX
07:8C83  16   8   BNE $07:8C7E      ; Subtract two through offset two. The base word at $0320 is skipped.
07:8C85  16   8   REP #$20
07:8C87  16   8   LDA #$0001
07:8C8A  16   8   STA $00A1         ; Store the word one.
07:8C8D  16   8   LDA #$0008
07:8C90  16   8   STA $02           ; A word write puts eight in action and zero in its neighbor.
07:8C92  16   8   RTL               ; Return with word A. The actor loop will normalize widths.
```

### 07:8C93

Allocate the combat actor separately.

```asm
; Source    M   X   Instruction       Interpretation
07:8C93   8   8   LDA $7FCD90
07:8C97   8   8   CMP #$03
07:8C99   8   8   BNE $07:8CB1      ; Require shared phase three.
07:8C9B   8   8   REP #$10
07:8C9D   8  16   JSL $02D8A7       ; Search the ordinary actor pool with wide X.
07:8CA1   8  16   BNE $07:8CB1      ; Failure leaves action eight unchanged for another attempt.
07:8CA3   8  16   INC $0000,X       ; Increment the new record's leading byte.
07:8CA6   8  16   LDA #$5D
07:8CA8   8  16   STA $000A,X       ; Set its ID to $5D. This path does not copy the parent's position or write a backlink.
07:8CAB   8  16   SEP #$10          ; Restore byte indexes.
07:8CAD   8   8   JML $02D928       ; Release the placed actor only after the successful write.
```

### 07:8CB1

Keep the placed actor for a retry.

```asm
; Source    M   X   Instruction       Interpretation
07:8CB1   8   8   SEP #$10          ; Normalize indexes for either a failed allocation or mismatched phase.
07:8CB3   8   8   RTL
```

### 07:8DA2

Release a retired arrival participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8DA2   8   8   JML $02D928       ; Use the local release tail without a source-marker store.
```

### 07:8DB6

Try the left participant first.

```asm
; Source    M   X   Instruction       Interpretation
07:8DB6   8   8   REP #$10
07:8DB8   8  16   JSL $02D8A7       ; Search for one empty actor slot.
07:8DBC   8  16   BNE $07:8DEA      ; On failure leave bit zero set and return to the next gate.
07:8DBE   8  16   JSR $8DED         ; Initialize the acquired record.
07:8DC1   8  16   LDA #$02
07:8DC3   8  16   STA $000B,X       ; Store subtype two.
07:8DC6   8  16   LDA #$2D
07:8DC8   8  16   STA $0011,X       ; Set attributes $2D.
07:8DCB   8  16   LDA #$01
07:8DCD   8  16   TRB $34           ; Clear parent mask bit zero only on success.
07:8DCF   8  16   BRA $07:8DEA      ; Normalize both widths.
```

### 07:8DD1

Try the right participant independently.

```asm
; Source    M   X   Instruction       Interpretation
07:8DD1   8   8   REP #$10
07:8DD3   8  16   JSL $02D8A7       ; Search the same pool again.
07:8DD7   8  16   BNE $07:8DEA      ; On failure leave bit one set.
07:8DD9   8  16   JSR $8DED         ; Initialize a distinct record.
07:8DDC   8  16   LDA #$04
07:8DDE   8  16   STA $000B,X       ; Store subtype four.
07:8DE1   8  16   LDA #$2F
07:8DE3   8  16   STA $0011,X       ; Set attributes $2F.
07:8DE6   8  16   LDA #$02
07:8DE8   8  16   TRB $34           ; Clear parent mask bit one only after the writes.
```

### 07:8DEA

Resume parent setup.

```asm
; Source    M   X   Instruction       Interpretation
07:8DEA   8  16   SEP #$30          ; Return with byte A and indexes regardless of outcome.
07:8DEC   8   8   RTS
```

### 02:D8A7

Search for the first free actor record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Force word registers.
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X       ; Test the leading word including the primary byte.
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word returns a free slot in X.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Add 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; Stop before $10D8.
02:D8BA  16  16   BCC $02:D8AC
02:D8BC  16  16   SEP #$20          ; Return byte A and word indexes.
02:D8BE   8  16   LDA #$01          ; One clears Z on failure.
02:D8C0   8  16   RTL
```

### 02:D8C1

Signal success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z explicitly and narrow A without changing X.
02:D8C3   8  16   RTL
```

### 02:D928

Clear the local slot after handoff or retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Use word A and retain the entry index width.
02:D92A  16   8   STZ $00           ; Clear active and primary.
02:D92C  16   8   STZ $02           ; Also clear action and substep.
02:D92E  16   8   STZ $0E           ; Clear the visibility pair. The marker link at +$0C is untouched.
02:D930  16   8   SEP #$20          ; Return with byte A.
02:D932   8   8   RTL
```

### 07:8CB4

Dispatch the left participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8CB4   8   8   LDX $02           ; Read the action.
07:8CB6   8   8   JMP ($8CB9,X)     ; Use the three bank-$07 words.
```

### 07:8CBF

Advance the left arrival.

```asm
; Source    M   X   Instruction       Interpretation
07:8CBF   8   8   JSL $0598CA       ; Update the alternating displacement.
07:8CC3   8   8   BNE $07:8CD5      ; Z clear continues to submission alone.
07:8CC5   8   8   LDA #$02
07:8CC7   8   8   STA $02           ; Select action two after reaching the target.
07:8CC9   8   8   LDA #$18
07:8CCB   8   8   STA $39           ; Set the convergence counter to 24.
07:8CCD   8   8   STA $3A           ; Seed the cached dialogue state with the same value.
07:8CCF   8   8   LDA #$01
07:8CD1   8   8   STA $7FCD90       ; Set the shared byte to one without testing a sibling.
07:8CD5   8   8   JML $02D636       ; Continue to visibility processing.
```

### 07:8CD9

Sample the first speaker gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8CD9   8   8   LDA $0060
07:8CDC   8   8   CMP #$02
07:8CDE   8   8   BNE $07:8D09      ; Only global mode two enables this script update.
07:8CE0   8   8   LDA $1F50
07:8CE3   8   8   CMP #$02
07:8CE5   8   8   BNE $07:8D09      ; The left participant requires speaker two.
07:8CE7   8   8   LDA $1F51
07:8CEA   8   8   CMP $3A
07:8CEC   8   8   BEQ $07:8D05      ; If unchanged, just advance the current script.
07:8CEE   8   8   TAX
07:8CEF   8   8   LDA $3A           ; Test the previous cached speaker state.
07:8CF1   8   8   BNE $07:8CFD      ; Nonzero selects the other script.
07:8CF3   8   8   STX $3A           ; Save the new state.
07:8CF5   8   8   LDA #$03
07:8CF7   8   8   JSL $04B967       ; Select script three when the old state was zero.
07:8CFB   8   8   BRA $07:8D05      ; Rejoin advancement.
```

### 07:8CFD

Continue dialogue or advance the left participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8CFD   8   8   STX $3A           ; Cache the new state.
07:8CFF   8   8   LDA #$04
07:8D01   8   8   JSL $04B967       ; Select script four when the old state was nonzero.
07:8D05   8   8   JSL $04B94A       ; Advance only under the speaker gate.
07:8D09   8   8   LDA $1F3F
07:8D0C   8   8   BMI $07:8D12      ; Independently wait while $1F3F is negative.
07:8D0E   8   8   LDA #$04
07:8D10   8   8   STA $02           ; Otherwise select action four.
07:8D12   8   8   JML $02D636       ; Submit the participant.
```

### 07:8D16

Move the left participant toward the right.

```asm
; Source    M   X   Instruction       Interpretation
07:8D16   8   8   LDA $7FCD90
07:8D1A   8   8   CMP #$02          ; Compare the shared byte with two.
07:8D1C   8   8   BMI $07:8D12      ; A negative comparison result skips movement. For the observed values zero through three this waits below two.
07:8D1E   8   8   LDA $39
07:8D20   8   8   BEQ $07:8D2A      ; A zero local count skips further movement.
07:8D22   8   8   DEC $39           ; Spend one count.
07:8D24   8   8   INC $05           ; Increment only the low integer X byte.
07:8D26   8   8   LDA #$02
07:8D28   8   8   STA $12           ; Set priority two on moving steps.
07:8D2A   8   8   JMP $8DA6         ; Check retirement after the step.
```

### 07:8D2D

Dispatch the right participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8D2D   8   8   LDX $02           ; Read the active action.
07:8D2F   8   8   JMP ($8D32,X)     ; The table is distinct from the left participant.
```

### 07:8D38

Advance the right arrival.

```asm
; Source    M   X   Instruction       Interpretation
07:8D38   8   8   JSL $0598CA       ; Use the same alternating displacement routine.
07:8D3C   8   8   BNE $07:8D4E      ; Z clear only submits the current position.
07:8D3E   8   8   LDA #$02
07:8D40   8   8   STA $02           ; Select action two on arrival.
07:8D42   8   8   LDA #$18
07:8D44   8   8   STA $39           ; Set 24 convergence steps.
07:8D46   8   8   STA $3A           ; Seed the cached dialogue state.
07:8D48   8   8   LDA #$01
07:8D4A   8   8   STA $7FCD90       ; Set the same shared byte to one. There is no ready count.
07:8D4E   8   8   JML $02D636       ; Continue to visibility processing.
```

### 07:8D52

Sample the second speaker gate.

```asm
; Source    M   X   Instruction       Interpretation
07:8D52   8   8   LDA $0060
07:8D55   8   8   CMP #$02
07:8D57   8   8   BNE $07:8D82      ; Require mode two.
07:8D59   8   8   LDA $1F50
07:8D5C   8   8   CMP #$01
07:8D5E   8   8   BNE $07:8D82      ; The right participant requires speaker one.
07:8D60   8   8   LDA $1F51
07:8D63   8   8   CMP $3A
07:8D65   8   8   BEQ $07:8D7E      ; Unchanged state goes directly to script advancement.
07:8D67   8   8   TAX
07:8D68   8   8   LDA $3A           ; Use the previous cached state for script choice.
07:8D6A   8   8   BNE $07:8D76      ; Nonzero selects the other script.
07:8D6C   8   8   STX $3A           ; Save the new state.
07:8D6E   8   8   LDA #$05
07:8D70   8   8   JSL $04B967       ; Select script five when the old value was zero.
07:8D74   8   8   BRA $07:8D7E      ; Rejoin advancement.
```

### 07:8D76

Continue dialogue or advance the right participant.

```asm
; Source    M   X   Instruction       Interpretation
07:8D76   8   8   STX $3A           ; Cache the new state.
07:8D78   8   8   LDA #$06
07:8D7A   8   8   JSL $04B967       ; Select script six when the old state was nonzero.
07:8D7E   8   8   JSL $04B94A       ; Advance only under the speaker gate.
07:8D82   8   8   LDA $1F3F
07:8D85   8   8   BMI $07:8D8B      ; A negative $1F3F leaves the action unchanged.
07:8D87   8   8   LDA #$04
07:8D89   8   8   STA $02           ; Otherwise select action four.
07:8D8B   8   8   JML $02D636       ; Submit the participant.
```

### 07:8D8F

Move the right participant toward the left.

```asm
; Source    M   X   Instruction       Interpretation
07:8D8F   8   8   LDA $7FCD90
07:8D93   8   8   CMP #$02          ; Compare the shared byte with two.
07:8D95   8   8   BMI $07:8D4E      ; Wait for at least two along the observed path.
07:8D97   8   8   LDA $39
07:8D99   8   8   BEQ $07:8D9F      ; Zero skips further movement.
07:8D9B   8   8   DEC $39           ; Decrement the remaining count.
07:8D9D   8   8   DEC $05           ; Decrement only the low integer X byte. Unlike the left participant, there is no priority write here.
07:8D9F   8   8   JMP $8DA6         ; Continue to the common retirement check.
```

### 07:8DA6

Schedule both participants for release.

```asm
; Source    M   X   Instruction       Interpretation
07:8DA6   8   8   LDA $7FCD90
07:8DAA   8   8   CMP #$03          ; Require shared value three.
07:8DAC   8   8   BNE $07:8DB2      ; Other values leave primary two unchanged.
07:8DAE   8   8   LDA #$04
07:8DB0   8   8   STA $01           ; Select primary four without waiting for a zero local count.
07:8DB2   8   8   JML $02D636       ; Submit once more. The next primary dispatch reaches the release tail.
```

### 05:98CA

Alternate below and above the target.

```asm
; Source    M   X   Instruction       Interpretation
05:98CA   8   8   INC $39           ; Increment the child-local byte before testing it.
05:98CC   8   8   LDA $39
05:98CE   8   8   BIT #$07          ; Check the low three bits.
05:98D0   8   8   BNE $05:98D4      ; Skip halving except on multiples of eight.
05:98D2   8   8   LSR $1C           ; Shift only the low byte of the decrement word initialized to 32.
05:98D4   8   8   LSR A             ; Shift the saved count in A to put parity into carry.
05:98D5   8   8   REP #$20
05:98D7  16   8   BCC $05:98E7      ; Even counts take the upper-position branch.
05:98D9  16   8   LDA $1A
05:98DB  16   8   SEC
05:98DC  16   8   SBC $1C           ; Odd counts subtract the current decrement from the remaining displacement.
05:98DE  16   8   STA $1A           ; Save the reduced word.
05:98E0  16   8   CLC
05:98E1  16   8   ADC $1E           ; Add the target Y.
05:98E3  16   8   STA $08           ; Store the lower integer Y.
05:98E5  16   8   BRA $05:98FF      ; Return Z clear.
```

### 05:98E7

Snap only on the even step.

```asm
; Source    M   X   Instruction       Interpretation
05:98E7  16   8   LDA $1E
05:98E9  16   8   SEC
05:98EA  16   8   SBC $1A           ; Subtract the current displacement from the target.
05:98EC  16   8   STA $08           ; Store the upper integer Y.
05:98EE  16   8   LDA $1E
05:98F0  16   8   SEC
05:98F1  16   8   SBC $08           ; Recompute target minus Y.
05:98F3  16   8   CMP #$0004        ; Compare with four.
05:98F6  16   8   BPL $05:98FF      ; Nonnegative comparison result keeps the cycle running.
05:98F8  16   8   LDA $1E
05:98FA  16   8   STA $08           ; Otherwise snap Y to target.
05:98FC  16   8   SEP #$22          ; Force byte A and Z set to signal arrival.
05:98FE   8   8   RTL
```

### 05:98FF

Return while in flight.

```asm
; Source    M   X   Instruction       Interpretation
05:98FF  16   8   SEP #$20          ; Narrow A.
05:9901   8   8   REP #$02          ; Clear Z even if the new position or displacement was zero.
05:9903   8   8   RTL
```

### 02:FCB1

Submit the dialogue effect.

```asm
; Source    M   X   Instruction       Interpretation
02:FCB1   8   8   STA $0008         ; Save the message selector from A.
02:FCB4   8   8   LDA #$80
02:FCB6   8   8   STA $0000
02:FCB9   8   8   LDA #$50
02:FCBB   8   8   STA $0002
02:FCBE   8   8   LDA #$58
02:FCC0   8   8   STA $0004
02:FCC3   8   8   LDA #$30
02:FCC5   8   8   STA $0006
02:FCC8   8   8   JSL $02D859       ; Request an effect slot through the shared allocator.
02:FCCC   8   8   BNE $02:FD08      ; A miss skips every effect write and does not set the busy bit here.
02:FCCE   8   8   INC $0000,X       ; Activate the acquired record.
02:FCD1   8   8   LDA #$2A
02:FCD3   8   8   STA $000A,X       ; Store effect ID $2A.
02:FCD6   8   8   INC $1F4F         ; Increment the shared control.
02:FCD9   8   8   LDA $00C1
02:FCDC   8   8   STA $7FCD4B       ; Save the current layer mask.
02:FCE0   8   8   LDA #$04
02:FCE2   8   8   TRB $00C1         ; Clear bit two of the mask.
02:FCE5   8   8   LDA #$80
02:FCE7   8   8   TSB $1F3F         ; Set bit seven of $1F3F.
02:FCEA   8   8   LDA $0000
02:FCED   8   8   STA $0004,X
02:FCF0   8   8   LDA $0002
02:FCF3   8   8   STA $0005,X
02:FCF6   8   8   LDA $0004
02:FCF9   8   8   STA $0007,X
02:FCFC   8   8   LDA $0006
02:FCFF   8   8   STA $0008,X
02:FD02   8   8   LDA $0008
02:FD05   8   8   STA $0006,X       ; Store the selected message at effect offset six.
02:FD08   8   8   SEP #$10          ; Restore byte indexes on both paths.
02:FD0A   8   8   LDA #$01
02:FD0C   8   8   TRB $1F3F         ; Clear bit zero of $1F3F even on allocation failure.
02:FD0F   8   8   RTL
```

### 04:D1CA

Gate the player request.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F          ; Only low seven health bits participate.
04:D1CF   8   8   BEQ $04:D1EE      ; Skip a zero-health player.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10          ; Test flag bit four.
04:D1D6   8   8   BNE $04:D1E9      ; A set bit selects the alternate flag-only branch.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Submit action request $9E.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Clear saved-state bit seven.
04:D1E2   8   8   STA $0A46         ; Store $80 in the player gate.
04:D1E5   8   8   STZ $0A08         ; Clear the player byte at +$30.
04:D1E8   8   8   RTL
```

### 04:D1E9

Handle the alternate flag.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit five instead of issuing the ordinary request.
04:D1EE   8   8   RTL               ; Both the zero-health and flag-only paths return here.
```

### 07:8DED

Initialize a participant using the allocator's X.

```asm
; Source    M   X   Instruction       Interpretation
07:8DED   8  16   REP #$10          ; Force word indexes. Byte A is preserved.
07:8DEF   8  16   STZ $3A           ; This direct-page store clears parent +$3A. The indexed writes that follow target the new child.
07:8DF1   8  16   INC $0000,X       ; Mark the child active.
07:8DF4   8  16   LDA #$45
07:8DF6   8  16   STA $000A,X       ; Reuse actor ID $45 so the child shares the same root controller.
07:8DF9   8  16   LDA #$AC
07:8DFB   8  16   STA $0016,X       ; Set assembly $AC.
07:8DFE   8  16   STZ $0018,X       ; Clear the resource byte.
07:8E01   8  16   LDA #$04
07:8E03   8  16   STA $0012,X       ; Set initial priority four. The caller sets subtype and attributes.
07:8E06   8  16   RTS
```

### 80:FCD8

Enter the combat owner's bank.

```asm
; Source    M   X   Instruction       Interpretation
80:FCD8   8   8   JSL $058E14       ; Actor $5D has its own controller.
80:FCDC   8   8   RTS               ; Return to the same actor sweep.
```

### 05:8E14

Dispatch the new combat record.

```asm
; Source    M   X   Instruction       Interpretation
05:8E14   8   8   LDX $01           ; Load the primary byte from the new slot.
05:8E16   8   8   JMP ($8E19,X)     ; The word at $8E19 selects setup for a zero header.
```

### 05:8E47

Dispatch the combat setup action.

```asm
; Source    M   X   Instruction       Interpretation
05:8E47   8   8   LDX $02           ; Use the action byte directly. Clean action zero is assumed for the first entry.
05:8E49   8   8   JMP ($8E4C,X)     ; Three words cover request, wait and reveal.
```

### 05:8E52

Request object program twelve.

```asm
; Source    M   X   Instruction       Interpretation
05:8E52   8   8   LDA #$02
05:8E54   8   8   STA $02           ; Enter the wait state ahead of the request.
05:8E56   8   8   LDA #$0C
05:8E58   8   8   STA $1F18         ; Replace program $0D by $0C.
05:8E5B   8   8   JML $00B1DC       ; Use the same object task service as the parent.
```

### 05:8E5F

Wait for the second task.

```asm
; Source    M   X   Instruction       Interpretation
05:8E5F   8   8   LDA $0040
05:8E62   8   8   BEQ $05:8E65      ; Zero enters setup.
05:8E64   8   8   RTL               ; Otherwise remain in the same action.
```

### 05:8E65

Initialize the combat owner.

```asm
; Source    M   X   Instruction       Interpretation
05:8E65   8   8   REP #$30
05:8E67  16  16   PHB
05:8E68  16  16   LDX #$0480        ; Copy from $00:0480.
05:8E6B  16  16   LDY #$CAC0        ; Target $7F:CAC0.
05:8E6E  16  16   LDA #$003F
05:8E71  16  16   MVN $00,$7F       ; Save 64 bytes before the fill.
05:8E74  16  16   PLB               ; Restore DBR.
05:8E75  16  16   LDA #$7FFF
05:8E78  16  16   LDX #$003E
05:8E7B  16  16   STA $0480,X       ; Write $7FFF to each word of the prior source.
05:8E7E  16  16   DEX
05:8E7F  16  16   DEX
05:8E80  16  16   BPL $05:8E7B      ; Iterate down to index zero.
05:8E82  16  16   SEP #$30
05:8E84   8   8   LDA #$01
05:8E86   8   8   STA $00A1         ; Publish one to the control byte.
05:8E89   8   8   LDA #$02
05:8E8B   8   8   STA $1EA5         ; Set the secondary-camera byte to two.
05:8E8E   8   8   JSL $02E15C       ; Apply common ID defaults. The following stores deliberately override several of them.
05:8E92   8   8   LDA #$02
05:8E94   8   8   STA $02           ; Temporarily write action two.
05:8E96   8   8   STZ $01           ; Restore primary zero to continue setup.
05:8E98   8   8   STZ $03           ; Clear the substep.
05:8E9A   8   8   STZ $37           ; Clear the response timer.
05:8E9C   8   8   LDA #$08
05:8E9E   8   8   STA $26           ; Override contact damage to eight.
05:8EA0   8   8   STZ $27           ; Clear HP before the visible fill.
05:8EA2   8   8   STZ $18           ; Clear the resource byte.
05:8EA4   8   8   STZ $10
05:8EA6   8   8   LDA #$06
05:8EA8   8   8   STA $12           ; Use priority six.
05:8EAA   8   8   LDA #$39
05:8EAC   8   8   STA $11           ; Set attributes $39.
05:8EAE   8   8   STA $38           ; Cache the mask.
05:8EB0   8   8   REP #$21
05:8EB2  16   8   LDA #$009C
05:8EB5  16   8   ADC $1E5D         ; Add 156 to the current camera X.
05:8EB8  16   8   STA $05           ; Write the new actor's integer X.
05:8EBA  16   8   LDA #$008A
05:8EBD  16   8   CLC
05:8EBE  16   8   ADC $1E60         ; Add 138 to current camera Y.
05:8EC1  16   8   STA $08           ; Write integer Y.
05:8EC3  16   8   CLC
05:8EC4  16   8   ADC #$0100        ; Derive a second Y sample 256 below this one.
05:8EC7  16   8   STA $1E
05:8EC9  16   8   LDA #$ED91
05:8ECC  16   8   STA $20           ; Set descriptor $ED91.
05:8ECE  16   8   LDA #$F64F
05:8ED1  16   8   STA $31           ; Save the bank-relative transfer-list offset.
05:8ED3  16   8   SEP #$20
05:8ED5   8   8   LDA #$04
05:8ED7   8   8   STA $02           ; Select reveal action four.
05:8ED9   8   8   LDA #$1E
05:8EDB   8   8   STA $39           ; Seed count 30.
05:8EDD   8   8   RTL
```

### 05:8EDE

Dispatch a reveal substep and continue.

```asm
; Source    M   X   Instruction       Interpretation
05:8EDE   8   8   LDX $03           ; Read the even substep.
05:8EE0   8   8   JSR ($8EEF,X)     ; Call one of six bank-$05 words.
05:8EE3   8   8   JSL $02D636       ; Update visibility after the substep.
05:8EE7   8   8   JSL $04B94A       ; Advance the script.
05:8EEB   8   8   JML $04BCA2       ; Enter the transfer service.
```

### 05:8EFB

Remove the introduction window.

```asm
; Source    M   X   Instruction       Interpretation
05:8EFB   8   8   LDA #$02
05:8EFD   8   8   STA $03           ; Select substep two.
05:8EFF   8   8   STZ $1F57         ; Clear the two-range completion mask.
05:8F02   8   8   STZ $2123         ; Clear the hardware window selector.
05:8F05   8   8   STZ $00C5         ; Clear its mirror.
05:8F08   8   8   LDA #$00
05:8F0A   8   8   JSL $04B967       ; Initialize script zero.
05:8F0E   8   8   RTS
```

### 05:8F0F

Wait for both transition bits.

```asm
; Source    M   X   Instruction       Interpretation
05:8F0F   8   8   LDA $1F57
05:8F12   8   8   CMP #$03          ; Compare the complete byte with three.
05:8F14   8   8   BEQ $05:8F1B      ; Only an already-complete mask advances here.
05:8F16   8   8   JSL $02E1FD       ; Otherwise poll the two ranges.
05:8F1A   8   8   RTS               ; Newly completed ranges are observed on a later dispatch.
```

### 05:8F1B

Start the first thirty-count delay.

```asm
; Source    M   X   Instruction       Interpretation
05:8F1B   8   8   LDA #$80
05:8F1D   8   8   TRB $1F5F         ; Clear the bit set at $07:8BD5.
05:8F20   8   8   LDA #$1E
05:8F22   8   8   STA $39           ; Set count 30.
05:8F24   8   8   LDA #$04
05:8F26   8   8   STA $03           ; Enter substep four.
05:8F28   8   8   RTS
```

### 05:8F29

Publish the owner on the thirtieth decrement.

```asm
; Source    M   X   Instruction       Interpretation
05:8F29   8   8   DEC $39
05:8F2B   8   8   BNE $05:8F28      ; Nonzero returns to the prior RTS.
05:8F2D   8   8   LDA #$06
05:8F2F   8   8   STA $03           ; Set substep six.
05:8F31   8   8   LDA #$1E
05:8F33   8   8   STA $39           ; Reload 30.
05:8F35   8   8   REP #$20
05:8F37  16   8   TDC               ; Read the current direct page.
05:8F38  16   8   STA $1F1F         ; Publish the combat actor address in $1F1F.
05:8F3B  16   8   SEP #$20
05:8F3D   8   8   RTS
```

### 05:8F3E

Spend the second delay.

```asm
; Source    M   X   Instruction       Interpretation
05:8F3E   8   8   LDA $39
05:8F40   8   8   BEQ $05:8F45      ; Test the old count before decrementing.
05:8F42   8   8   DEC $39           ; The thirtieth decrement still returns in substep six.
05:8F44   8   8   RTS
```

### 05:8F45

Advance on the subsequent zero-entry call.

```asm
; Source    M   X   Instruction       Interpretation
05:8F45   8   8   LDA #$08
05:8F47   8   8   STA $03           ; Select substep eight after 31 visits to substep six.
05:8F49   8   8   RTS
```

### 05:8F4A

Prime the health counter.

```asm
; Source    M   X   Instruction       Interpretation
05:8F4A   8   8   LDA #$0A
05:8F4C   8   8   STA $03           ; Enter substep ten.
05:8F4E   8   8   LDA #$02
05:8F50   8   8   STA $39           ; Supply count two.
05:8F52   8   8   RTS
```

### 05:8F53

Add one HP every other call.

```asm
; Source    M   X   Instruction       Interpretation
05:8F53   8   8   DEC $39           ; Decrement before checking.
05:8F55   8   8   BNE $05:8F8D      ; A nonzero result waits.
05:8F57   8   8   LDA #$02
05:8F59   8   8   STA $39           ; Reload two on every eligible test.
05:8F5B   8   8   LDA $27
05:8F5D   8   8   AND #$7F          ; Ignore the high HP bit.
05:8F5F   8   8   CMP #$20
05:8F61   8   8   BEQ $05:8F6F      ; A value already equal to 32 ends setup.
05:8F63   8   8   INC A             ; Otherwise add one HP.
05:8F64   8   8   ORA #$80          ; Set bit seven with each increment.
05:8F66   8   8   STA $27           ; Store the tagged value.
05:8F68   8   8   LDA #$15
05:8F6A   8   8   JSL $01802B       ; Issue one cue for the increment. The 32nd addition at call 64 still returns here.
05:8F6E   8   8   RTS
```

### 05:8F6F

Begin combat on fill call 66.

```asm
; Source    M   X   Instruction       Interpretation
05:8F6F   8   8   LDA #$02
05:8F71   8   8   STA $01           ; Switch to primary two.
05:8F73   8   8   STZ $02           ; Clear action.
05:8F75   8   8   STZ $03           ; Clear substep.
05:8F77   8   8   LDA $28
05:8F79   8   8   STA $1F57         ; Replace the transition mask with the response selector.
05:8F7C   8   8   LDA #$0A
05:8F7E   8   8   STA $39           ; Set the initial ten-count delay.
05:8F80   8   8   JSR $92FC         ; Attempt a supporting actor. Failure does not hold this transition.
05:8F83   8   8   JSL $04D1EF       ; Request player release conditionally.
05:8F87   8   8   LDA #$22
05:8F89   8   8   JSL $0084BC       ; Invoke the battle-start service.
05:8F8D   8   8   RTS
```

### 05:8F8E

Reach the first active action.

```asm
; Source    M   X   Instruction       Interpretation
05:8F8E   8   8   JSL $04D8D5       ; Invoke the common boss service.
05:8F92   8   8   JSL $02DF64       ; Run the shared update before selecting an action.
05:8F96   8   8   LDX $02
05:8F98   8   8   JSR ($8FF4,X)     ; Read the active action word at $8FF4 plus X.
05:8F9B   8   8   JSL $02D636       ; Submit the combat actor.
05:8F9F   8   8   JSL $04CB74       ; Run the weapon response scan.
05:8FA3   8   8   BMI $05:8FC5      ; A negative result starts defeat.
05:8FA5   8   8   BNE $05:8FB1      ; A nonzero survivor result follows the response branch.
05:8FA7   8   8   LDA $27
05:8FA9   8   8   BEQ $05:8FC5      ; A zero health byte can also select defeat.
05:8FAB   8   8   JSL $04CB31       ; Otherwise check player contact.
05:8FAF   8   8   BRA $05:8FDD      ; Join the common state mirror.
```

### 05:8FB1

Respond to a nonlethal hit.

```asm
; Source    M   X   Instruction       Interpretation
05:8FB1   8   8   LDA #$21
05:8FB3   8   8   JSL $018000
05:8FB7   8   8   LDA #$3C
05:8FB9   8   8   STA $37           ; Set a 60-count timer.
05:8FBB   8   8   LDA #$01
05:8FBD   8   8   STA $28           ; Temporarily choose response selector one.
05:8FBF   8   8   LDA #$0E
05:8FC1   8   8   TRB $11           ; Clear attribute bits one through three.
05:8FC3   8   8   BRA $05:8FDD      ; Rejoin the state mirror.
```

### 05:8FC5

Change primary state and mirror it for dependents.

```asm
; Source    M   X   Instruction       Interpretation
05:8FC5   8   8   LDA #$04
05:8FC7   8   8   STA $01           ; Set primary four.
05:8FC9   8   8   STZ $02           ; Clear action.
05:8FCB   8   8   STZ $03           ; Clear substep.
05:8FCD   8   8   STZ $3A
05:8FCF   8   8   STZ $34           ; Reset local scratch.
05:8FD1   8   8   LDY #$01
05:8FD3   8   8   LDA #$F6
05:8FD5   8   8   JSL $00856D       ; Send a transition request.
05:8FD9   8   8   JSL $04D1CA       ; Apply the player gate.
05:8FDD   8   8   LDA $01
05:8FDF   8   8   STA $1F54         ; Publish primary state even on ordinary calls arriving at $8FDD.
05:8FE2   8   8   LDA $02
05:8FE4   8   8   STA $1F55         ; Publish action.
05:8FE7   8   8   LDA $03
05:8FE9   8   8   STA $1F56         ; Publish substep.
05:8FEC   8   8   JSL $04B94A       ; Advance the script.
05:8FF0   8   8   JML $04BCA2       ; Enter the transfer service.
```

### 05:8FFC

Test the player's low coordinate byte.

```asm
; Source    M   X   Instruction       Interpretation
05:8FFC   8   8   DEC $39           ; Decrement the initial delay.
05:8FFE   8   8   BNE $05:900D      ; Wait while nonzero.
05:9000   8   8   STZ $03           ; Reset substep.
05:9002   8   8   LDA $09DD         ; Read only the low byte of player integer X.
05:9005   8   8   CMP #$A0          ; Compare unsigned with 160.
05:9007   8   8   BCC $05:900E      ; Below 160 goes to a random choice.
05:9009   8   8   LDA #$06
05:900B   8   8   STA $02           ; Otherwise choose action six.
05:900D   8   8   RTS
```

### 05:900E

Use one generator bit.

```asm
; Source    M   X   Instruction       Interpretation
05:900E   8   8   JSL $04BE35       ; Advance the shared generator.
05:9012   8   8   AND #$01          ; Keep bit zero.
05:9014   8   8   BEQ $05:901B      ; Zero selects action two.
05:9016   8   8   LDA #$04
05:9018   8   8   STA $02           ; Otherwise choose action four.
05:901A   8   8   RTS
```

### 05:901B

Select the remaining action.

```asm
; Source    M   X   Instruction       Interpretation
05:901B   8   8   LDA #$02
05:901D   8   8   STA $02           ; Write action two.
05:901F   8   8   RTS
```

### 05:92FC

Attempt a supporting actor when the gauge is full.

```asm
; Source    M   X   Instruction       Interpretation
05:92FC   8   8   REP #$10
05:92FE   8  16   JSL $02D8A7       ; Allocate a separate 64-byte actor.
05:9302   8  16   BNE $05:9333      ; A miss goes to the normal return.
05:9304   8  16   JSR $9336         ; Initialize the linked record.
05:9307   8  16   STZ $000B,X       ; Use subtype zero.
05:930A   8  16   LDA $28
05:930C   8  16   STA $0028,X       ; Copy the combat response selector.
05:930F   8  16   BRA $05:9333      ; Restore register widths.
```

### 05:9333

Return from the support request.

```asm
; Source    M   X   Instruction       Interpretation
05:9333   8  16   SEP #$30          ; Narrow A and indexes before resuming the caller.
05:9335   8   8   RTS
```

### 05:9336

Link the new participant to the combat owner.

```asm
; Source    M   X   Instruction       Interpretation
05:9336   8  16   REP #$10
05:9338   8  16   INC $0000,X       ; Set the active byte.
05:933B   8  16   LDA #$43
05:933D   8  16   STA $000A,X       ; Select actor $43.
05:9340   8  16   LDA $16
05:9342   8  16   STA $0016,X       ; Copy assembly.
05:9345   8  16   STZ $0018,X       ; Clear the resource byte.
05:9348   8  16   LDA $11
05:934A   8  16   ORA $38
05:934C   8  16   ORA #$30          ; Combine current flags, cached mask and $30.
05:934E   8  16   STA $0011,X       ; Store attributes.
05:9351   8  16   REP #$20
05:9353  16  16   LDA $05
05:9355  16  16   STA $0005,X       ; Copy integer X.
05:9358  16  16   LDA $08
05:935A  16  16   STA $0008,X       ; Copy integer Y.
05:935D  16  16   TDC               ; Read the combat actor page.
05:935E  16  16   STA $003E,X       ; Save that address as the child owner word.
05:9361  16  16   SEP #$20          ; Narrow A.
05:9363   8  16   RTS
```

### 80:FC56

Call the supporting actor controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FC56   8   8   JSL $32F2E9       ; Enter bank $32 with the child's D.
80:FC5A   8   8   RTS
```

### 32:F2E9

Dispatch the support primary.

```asm
; Source    M   X   Instruction       Interpretation
32:F2E9   8   8   LDX $01           ; Load the control byte.
32:F2EB   8   8   JMP ($F2EE,X)     ; Choose the first primary for a clean header.
```

### 32:F2FA

Select the supporting role.

```asm
; Source    M   X   Instruction       Interpretation
32:F2FA   8   8   LDA #$02
32:F2FC   8   8   STA $01           ; Set primary two.
32:F2FE   8   8   STZ $02           ; Clear action.
32:F300   8   8   STZ $03           ; Clear substep.
32:F302   8   8   LDX $0B           ; Read the raw subtype.
32:F304   8   8   JMP ($F307,X)     ; The fill-time allocation supplies offset zero.
```

### 32:F3DC

Watch the combat primary.

```asm
; Source    M   X   Instruction       Interpretation
32:F3DC   8   8   LDA $1F54         ; Read the mirror published by $05:8FDF.
32:F3DF   8   8   CMP #$04
32:F3E1   8   8   BNE $32:F3E6      ; Other primary values continue normally.
32:F3E3   8   8   STA $01           ; Copy four to the child primary on owner defeat.
32:F3E5   8   8   RTL
```

### 04:D1EF

Restrict the release request to action $1E.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E          ; Compare active player action with $1E.
04:D1F4   8   8   BEQ $04:D1F7      ; On equality check the player flags.
04:D1F6   8   8   RTL               ; Otherwise leave those controls unchanged.
```

### 04:D1F7

Submit the ordinary release.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; Bit four selects a separate flag-only route.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Submit request $80.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Clear the saved-state bit.
04:D208   8   8   STZ $0A46         ; Clear the player gate.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Clear bit five.
04:D210   8   8   RTL
```

### 04:D211

Submit alternate release bookkeeping.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit six in $0A84.
04:D216   8   8   RTL
```

### 00:B1DC

Request an object program from either actor.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DC   8   8   JSR $B1E0         ; Register the deferred service before returning.
00:B1DF   8   8   RTL
```

### 00:B1E0

Set up the shared task.

```asm
; Source    M   X   Instruction       Interpretation
00:B1E0   8   8   PHX
00:B1E1   8   8   PHY
00:B1E2   8   8   PHP
00:B1E3   8   8   PHD
00:B1E4   8   8   REP #$20          ; Select word A.
00:B1E6  16   8   SEP #$10          ; Select byte indexes.
00:B1E8  16   8   LDA #$0000
00:B1EB  16   8   TCD               ; Set D to zero for this request.
00:B1EC  16   8   LDA #$B1FC        ; Load the bank-zero task entry as a 16-bit immediate.
00:B1EF  16   8   LDX #$10          ; Use slot offset $10.
00:B1F1  16   8   STX $0040         ; Mark $0040 occupied.
00:B1F4  16   8   JSR $81A3         ; Write the scheduler record.
00:B1F7  16   8   PLD               ; Restore actor D.
00:B1F8  16   8   PLP               ; Restore the original status.
```

### 00:B1F9

Restore both byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B1F9   8   8   PLY               ; Resume the slot caller's width context.
00:B1FA   8   8   PLX
00:B1FB   8   8   RTS
```

### 00:81A3

Install the deferred entry.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Save $B1FC in $32 plus X, giving $0042 for slot $10.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Save $0101 in $30 plus X. The low byte at $0040 stays nonzero.
00:81AD  16   8   PLP               ; Restore status.
```

### 00:81AE

Return after installation.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; The actor does not run the deferred entry directly.
```

### 00:813C

Read the scheduler record.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Remember the active task slot.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark it running.
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Restore its stack.
00:8148   8   8   JMP ($0032,X)     ; Indirect dispatch through $0032 plus X uses the previously saved task word.
```

### 00:B1FC

Resolve the stage program at task execution.

```asm
; Source    M   X   Instruction       Interpretation
00:B1FC   8   8   REP #$30          ; Force both widths to words.
00:B1FE  16  16   LDA #$0000
00:B201  16  16   TCD               ; Use direct page zero.
00:B202  16  16   PEA $0608
00:B205  16  16   PLB               ; Set DBR $08 from the low byte of the pushed constant.
00:B206  16  16   STZ $F9
00:B208  16  16   STZ $48
00:B20A  16  16   STZ $49
00:B20C  16  16   LDA $1F18         ; Read the shared selector now.
00:B20F  16  16   AND #$00FF
00:B212  16  16   ASL A             ; Double it for word offsets.
00:B213  16  16   STA $00
00:B215  16  16   LDA $1FAE
00:B218  16  16   AND #$00FF
00:B21B  16  16   ASL A             ; Double the stage number.
00:B21C  16  16   TAX
00:B21D  16  16   LDA $8623,X       ; Read $01AA at $08:8637 for stage ten.
00:B220  16  16   CLC
00:B221  16  16   ADC $00           ; Add the doubled selector.
00:B223  16  16   TAX
00:B224  16  16   LDA $8623,X       ; Selector $0D reads the displacement at $08:87E7. Selector $0C reads $08:87E5.
00:B227  16  16   TAX
00:B228  16  16   SEP #$20
00:B22A   8  16   LDA $8623,X       ; Read the first byte at the resolved offset from $8623.
00:B22D   8  16   CMP #$FF
00:B22F   8  16   BEQ $00:B280      ; $FF ends the program.
```

### 00:B274

Advance the task record.

```asm
; Source    M   X   Instruction       Interpretation
00:B274   8  16   PLX               ; Recover its offset after processing.
00:B275   8  16   INX
00:B276   8  16   INX
00:B277   8  16   INX
00:B278   8  16   INX
00:B279   8  16   INX
00:B27A   8  16   INX               ; A total of six increments steps one record.
00:B27B   8  16   JSR $B28D
00:B27E   8  16   BRA $00:B22A      ; Recheck the first byte. Both reviewed programs have one record.
```

### 00:B280

Release the task.

```asm
; Source    M   X   Instruction       Interpretation
00:B280   8  16   LDA #$04
00:B282   8  16   STA $7F830A
00:B286   8  16   STZ $0040         ; Clear the byte tested by both actor setup loops.
00:B289   8  16   PLB               ; Restore data bank $06.
00:B28A   8  16   JMP $815A         ; Retire the task.
```

### 02:E016

Count transition words that already match.

```asm
; Source    M   X   Instruction       Interpretation
02:E016  16  16   PHP
02:E017  16  16   REP #$20
02:E019  16  16   STZ $000A         ; Reset the equality count.
02:E01C  16  16   LDY $0008         ; Read the requested word count with wide Y.
02:E01F  16  16   STZ $0000
02:E022  16  16   LDA $7FC940,X     ; Read the target at $7F:C940 plus X.
02:E026  16  16   CMP $0300,X       ; Compare to $0300 plus X.
02:E029  16  16   BNE $02:E031      ; A mismatch takes the component-adjustment path documented in the service review.
02:E02B  16  16   INC $000A         ; Only an incoming match increments the counter.
02:E02E  16  16   JMP $E09D         ; Advance to the next word.
```

### 02:E09D

Iterate in words.

```asm
; Source    M   X   Instruction       Interpretation
02:E09D  16  16   INX
02:E09E  16  16   INX               ; X advances twice per entry.
02:E09F  16  16   DEY
02:E0A0  16  16   BEQ $02:E0A5      ; The final word branches to the result test.
02:E0A2  16  16   JMP $E01F         ; Otherwise compare again.
```

### 02:E0A5

Compare the count bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:E0A5  16  16   SEP #$20
02:E0A7   8  16   LDA #$01
02:E0A9   8  16   STA $00A1         ; Publish the update byte.
02:E0AC   8  16   LDA $0008
02:E0AF   8  16   CMP $000A         ; Compare the low bytes of requested and equal counts.
02:E0B2   8  16   BEQ $02:E0B7      ; Equal counts select the completed return.
02:E0B4   8  16   PLP               ; Restore status before setting the outgoing carry.
```

### 02:E0B5

Report a pending transition.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B5  16  16   SEC               ; Set carry, even when the last mismatches just reached their targets.
02:E0B6  16  16   RTL
```

### 02:E0B7

Restore flags for success.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B7   8  16   PLP               ; Recover the requester's word widths.
```

### 02:E0B8

Report a completed transition.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B8  16  16   CLC               ; Clear carry.
02:E0B9  16  16   RTL
```

### 02:E1FD

Gate the reveal work on a shared clock.

```asm
; Source    M   X   Instruction       Interpretation
02:E1FD   8   8   LDA $09CB
02:E200   8   8   AND #$07          ; Keep only bits zero through two.
02:E202   8   8   BNE $02:E218      ; Return unless those bits are zero.
02:E204   8   8   LDA $1F57
02:E207   8   8   BIT #$01
02:E209   8   8   BNE $02:E20E      ; Skip a completed first range.
02:E20B   8   8   JSR $E219         ; Poll the first range.
02:E20E   8   8   LDA $1F57         ; Reload the mask after polling.
02:E211   8   8   BIT #$02
02:E213   8   8   BNE $02:E218      ; Skip a completed second range.
02:E215   8   8   JSR $E232         ; Poll the other range on the same eligible call.
02:E218   8   8   RTL
```

### 02:E219

Restore the range saved by the arrival actor.

```asm
; Source    M   X   Instruction       Interpretation
02:E219   8   8   REP #$30
02:E21B  16  16   LDA #$0070
02:E21E  16  16   STA $0008         ; Count 112 words.
02:E221  16  16   LDX #$0020        ; Start at offset $20. This compares $0320 through $03FE with the saved words beginning at $7F:C960.
02:E224  16  16   JSL $02E016       ; Advance the channel components or detect equality.
02:E228  16  16   SEP #$30
02:E22A   8   8   BCS $02:E231      ; Pending leaves bit zero clear.
02:E22C   8   8   LDA #$01
02:E22E   8   8   TSB $1F57         ; Set bit zero on success.
02:E231   8   8   RTS
```

### 02:E232

Restore the range saved by the combat actor.

```asm
; Source    M   X   Instruction       Interpretation
02:E232   8   8   REP #$30
02:E234  16  16   LDA #$0020
02:E237  16  16   STA $0008         ; Count 32 words.
02:E23A  16  16   LDX #$0180        ; Offset $0180 compares $0480 through $04BE with the block beginning at $7F:CAC0.
02:E23D  16  16   JSL $02E016       ; Poll the same transition helper.
02:E241  16  16   SEP #$30
02:E243   8   8   BCS $02:E24A      ; Pending leaves bit one clear.
02:E245   8   8   LDA #$02
02:E247   8   8   TSB $1F57         ; Set bit one on success.
02:E24A   8   8   RTS
```

### 3A:FA55

Distinguish the earlier corridor gate.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA55   8   8   LDA $1FD8
3A:FA58   8   8   AND #$0F          ; Use the entire low progression nibble.
3A:FA5A   8   8   EOR #$0F
3A:FA5C   8   8   BEQ $3A:FA62      ; Only $0F continues to the corridor check.
3A:FA5E   8   8   JML $02D902       ; Other inputs take the event removal route.
```

### 3A:FA62

Apply the corridor changes under the independent gate.

```asm
; Source    M   X   Instruction       Interpretation
3A:FA62   8   8   JSL $04D3E8       ; Count duplicates before modifying the route.
3A:FA66   8   8   TYA
3A:FA67   8   8   BNE $3A:FA78      ; A nonzero result skips the changes.
3A:FA69   8   8   LDX #$00
3A:FA6B   8   8   JSR $FA94         ; Request the first patch.
3A:FA6E   8   8   LDX #$01
3A:FA70   8   8   JSR $FA94         ; Request the second patch.
3A:FA73   8   8   LDA #$02
3A:FA75   8   8   STA $01           ; Continue in primary two of this separate type-two event.
3A:FA77   8   8   RTL
```

## Sources

- `docs/bosses/encounters/X3-Godkarmachine.md`
- `docs/bosses/X3.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/Controllers/GodkarmachineControl.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `XSharp.Bosses.X3/Godkarmachine.cs`
- `XSharp.Bosses.X3/GodkarmachinePart.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp.Tests/GodkarmachineTests.cs`
- `tests/XSharp.LevelSmoke/GodkarmachineSmoke.cs`
- `docs/parity/native-code/x3/x3-event-21.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`

## Open questions

- The stage package and ROM agree on index 127 at (5808, 1920) and the adjacent $5A event at (5856, 1600). Corridor accessibility depends on earlier stage logic. Neither placement alone demonstrates admission, simultaneous activity or the outcome of a controller-only playthrough.
- Automatic imported progress in StageProgress.cs tests the same individual flags. The corridor patch requires the full low nibble $0F. The $45 parent can suppress both requests with $0E as well. The code distinguishes these inputs. Whether $0E occurs during normal play is unresolved.
- Godkarmachine.OnSpawn selects the message from progression before its attachment attempts. GodkarmachinePart.Attach can return null. The native choice depends on completed allocations and the empty result bypasses dialogue. Under pressure the managed and native paths can therefore differ. The managed parent later drives both parts together, while the native parent watches one shared byte.
- The message gate, task queue and per-slot updates depend on external scheduling. All timings refer to calls under the stated conditions. The review used static analysis and independent arithmetic, without an emulator, test run or display comparison.
