# X3 — Crush Crawfish room selection, capture and claw return

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $54 resolves to the Crush Crawfish body in bank $03. Stage $06 event 127 is at (6176,1664). Stage $0C event 63 is at (2944,1152) alongside $56, $59 and $57. Both $54 placements use subtype zero. The rematch route starts with a different actor, stage $0C event 27, type 0 ID $0D subtype 8 at (1112,1298). It tests mask $80, selects checkpoint 6 and writes encounter 9. The body tests for that encounter and the final rematch state sets the same mask. Program-bank words use the recorded high-bank mirrors for the three global directories. Absolute data uses the normal DBR $06, established at $00:8038..803B. This is static source and package evidence.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Even mode offset. Entry zero, combat two, defeat four, auxiliary offsets six, eight and ten. | `03:D03D`, `03:D13A`, `03:D1C7`, `03:D246` |
| Boss direct page | +$02 | 1 | Even entry phase or combat action offset. Actions $00 dash, $02 reverse, $04 claw, $06 volley, $08 decide, $0A and $0C stagger. | `03:D077`, `03:D133`, `03:D1EA`, `03:D28E`, `03:D294`, `03:D51F`, `03:D526` |
| Boss direct page | +$03 | 1 | Per-action step expressed as an even byte offset. Published at $1F56 after combat. | `03:D13C`, `03:D2B1`, `03:D3B0`, `03:D439`, `03:D49A`, `03:D266` |
| Boss direct page | +$05 | 2 | Integer X in world pixels. Entry uses camera +192 and leaves the preexisting fraction intact. Dash checks only the low byte. | `03:D10F`, `03:D2C6`, `03:D2CE`, `03:D369` |
| Boss direct page | +$08 | 2 | Integer Y initialized to camera minus 32. The first floor probe requires a row strictly beyond camera +152 for ordinary room coordinates. | `03:D118`, `03:D16E`, `03:D372` |
| Boss direct page | +$0F | 1 | Animation marker. Bits 0..1 select held offsets, bit 6 requests release of a child and bit 7 gates motion or transitions. | `03:D2F9`, `03:D352`, `03:D45E`, `03:D4BA`, `03:D4CE` |
| Boss direct page | +$11 | 1 | Flag byte. Bit 6 selects right-facing movement and held X offsets. The damage tail clears bits $0E. | `03:D0FF`, `03:D240`, `03:D2D8`, `03:D358`, `03:D54B` |
| Boss direct page | +$1A | 2 | Signed 8.8 horizontal speed. Forward uses plus or minus three pixels. Reverse uses five opposite the facing. | `03:D11F`, `03:D2DA`, `03:D2E8`, `03:D3C2`, `03:D3D0` |
| Boss direct page | +$1C | 2 | Signed native Y speed $FD00. Subtracting it moves down three pixels. Both dash routines use the X-only integrator. | `03:D11D`, `03:D162`, `03:D301`, `03:D3E2` |
| Boss direct page | +$26 | 1 | Contact damage. Entry sets four, capture sets one and normal capture release restores four. | `03:D0F7`, `03:D320`, `03:D39F` |
| Boss direct page | +$27 | 1 | HP byte. Filling tests low seven bits and sets bit 7 on each increment. Decision code compares the raw byte. | `03:D0E9`, `03:D1AD`, `03:D1B8`, `03:D1F7`, `03:D52B` |
| Boss direct page | +$28 | 1 | Damage receiver. Original $17 is saved globally, then $01 is selected for hit recovery. | `03:D0E4`, `03:D23C` |
| Boss direct page | +$35 | 1 | Claw aim snapshot, zero horizontal and two diagonal. Read through the owner pointer by the claw. | `03:D44C`, `03:D455`, `08:A822` |
| Boss direct page | +$36 | 1 | Number of updates with at least one pressed edge in the current 30-call escape window. | `03:D32A`, `03:D69D`, `03:D6A3`, `03:D6AD` |
| Boss direct page | +$37 | 1 | Cooldown. Set to 60 on a processed hit or 90 at stagger recovery. The combat preamble decrements it before scanning for the next hit. | `03:D0ED`, `03:D1E6`, `03:D211`, `03:D238`, `03:D570` |
| Boss direct page | +$38 | 1 | Saved flag mask ORed with current flags for a new child. | `03:D101`, `03:D67D` |
| Boss direct page | +$39 | 1 | Shared action timer. Some states test before decrement and others test after it. Capture starts at 191 and its timeout takes precedence over escape. | `03:D1A5`, `03:D2FD`, `03:D324`, `03:D379`, `03:D3BB`, `03:D505`, `03:D553`, `03:D55C` |
| Boss direct page | +$3A | 1 | Escape window length, remaining volley cycles or even defeat phase, according to mode and action. | `03:D24C`, `03:D328`, `03:D4AD`, `03:D4E5`, `03:D596`, `03:D69F` |
| Boss direct page | +$3B | 1 | Bit 1 toggles on low-byte Y below $90. Starting at zero picks the claw first. | `03:D0EB`, `03:D513`, `03:D517` |
| Boss direct page | +$3C | 1 | Bit 7 signals attachment. The volley factory increments the whole byte. The release helper decrements only for nonzero low seven bits. Claw return sets bit 7 without clearing the rest. Bit 6 also gates a stagger update. | `03:D0F3`, `03:D469`, `03:D485`, `03:D58D`, `03:D625`, `08:A8D2`, `08:AA83` |
| Boss direct page | +$3D | 1 | Bit 0 is set during the return wait. A separate sign-bit test gates ordinary damage to the player. | `03:D1FB`, `03:D483`, `03:D489`, `03:D574` |
| Low WRAM | $1F54 | 3 | Published mode, action and step. Child active and cleanup paths check the mode byte for four. | `03:D0A4`, `03:D0A7`, `03:D0AA`, `03:D25E`, `03:D263`, `03:D268`, `08:A7E4`, `08:AA52` |
| Low WRAM | $1F57 | 1 | Saved body receiver $17 restored by the shared cooldown service. | `03:D0E6`, `03:D1E6` |
| Low WRAM | $1F1F | 2 | Current boss slot address copied from D. Defeat clears both bytes in $02:E0BA. | `03:D12C`, `03:D5A3` |
| Low WRAM | $1FC2 | 1 | Ordinary encounter bit 6. Completion stores the full byte $FF. | `03:D088`, `03:D5B3` |
| Low WRAM | $1FDA | 1 | Rematch completion mask. Portal subtype eight tests bit 7. Body completion sets it. | `01:EBF8`, `01:EC10`, `03:D5C1` |
| Low WRAM | $1FE0 | 1 | Rematch encounter selector nine for this actor, distinct from checkpoint six. | `01:ECC3`, `03:D090` |
| Low WRAM | $1FB5 | 1 | Checkpoint index six on portal transfer. The resolver doubles it for a word displacement. | `01:ECBD`, `00:E603` |
| Low WRAM | $1F36 | 1 | Portal transfer sets $80. Ordinary body completion increments the byte. | `01:ECC8`, `03:D5B6` |
| Low WRAM | $00AC | 2 | Newly pressed input bits. Either nonzero byte contributes one update to the escape count. | `03:D695`, `03:D698` |
| Low WRAM | $09DD | 2 | Integer player X. Portal center and oscillation, capture and reverse contact overwrite this word. | `01:EC3D`, `01:ECAD`, `03:D36B`, `08:AA27` |
| Low WRAM | $09E0 | 2 | Integer player Y. Action selection and claw aiming use different tests on the low byte at different times. | `01:EC42`, `03:D374`, `03:D44E`, `03:D50C` |
| Portal direct page | +$0B | 1 | Portal subtype. Eight indexes mask base $D849 directly but selects entry seven of both transfer byte tables. | `01:EBF3`, `01:EC0B`, `01:ECB7` |
| Portal direct page | +$26 | 1 | Portal displacement magnitude. It rises to 24 and stays there throughout the second countdown. | `01:EC62`, `01:EC72`, `01:EC8F` |
| Portal direct page | +$10 | 1 | Second portal countdown, initialized to 24 and decremented before the transfer test. | `01:EC80`, `01:ECB3` |
| Projectile direct page | +$37 | 1 | Role offset, zero claw, two volley, four immediate removal, six reverse contact. Defeat cleanup substitutes eight. | `03:D614`, `03:D629`, `03:D63D`, `03:D64F`, `08:A7F6`, `08:AA5B` |
| Projectile direct page | +$38 | 2 | Owner address written from D in the common factory and loaded into word X by the child. | `03:D68F`, `08:A820`, `08:A8CB`, `08:AA7A` |
| Projectile direct page | +$3A | 1 | Outward move count. The impact movement counts. On the return leg decrement occurs before movement. | `08:A865`, `08:A883`, `08:A8B7` |
| DBR $06 | $EC6F | 24 | Three contiguous four-word signed pixel tables. Facing-right X is at $EC6F, left X at $EC77 and shared Y at $EC7F. Indexed by twice the low two marker bits. | `03:D360`, `03:D365`, `03:D36E` |
| DBR $06 | $D851 | 1 | Byte $80 read by portal subtype eight and reused as the rematch completion mask. | `01:EBF5`, `01:EC0D` |
| DBR $06 | $D871 | 1 | Entry seven of the checkpoint byte table, value six. | `01:ECBA` |
| DBR $06 | $D87D | 1 | Entry seven of the encounter byte table, value nine. | `01:ECC0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAD7` | `AB FC` | `80` | `80:FCAB` | `80:DD24` | Byte offset $A8. ID $54 bridge. |
| `80:F4B5` | `04 F5` | `80` | `80:F504` | `80:DB04` | Byte offset $1A. Portal bridge. |
| `80:F920` | `ED F9` | `80` | `80:F9ED` | `80:DCBD` | Byte offset $48. Projectile bridge. |
| `03:D042` | `77 D0` | `03` | `03:D077` | `03:D03F` | Byte offset $00. Admission and introduction selector. |
| `03:D044` | `E2 D1` | `03` | `03:D1E2` | `03:D03F` | Byte offset $02. Combat order and ordinary contact gates. |
| `03:D046` | `96 D5` | `03` | `03:D596` | `03:D03F` | Byte offset $04. Defeat phases. |
| `03:D048` | `4E D0` | `03` | `03:D04E` | `03:D03F` | Byte offset $06. Auxiliary mode six. |
| `03:D04A` | `60 D0` | `03` | `03:D060` | `03:D03F` | Byte offset $08. Auxiliary mode eight. |
| `03:D04C` | `66 D0` | `03` | `03:D066` | `03:D03F` | Byte offset $0A. Auxiliary mode ten and shared check. |
| `03:D07C` | `82 D0` | `03` | `03:D082` | `03:D079` | Byte offset $00. Distinguish ordinary stage and rematch. |
| `03:D07E` | `D4 D0` | `03` | `03:D0D4` | `03:D079` | Byte offset $02. Construct the body after the room and ground gates. |
| `03:D080` | `3C D1` | `03` | `03:D13C` | `03:D079` | Byte offset $04. Intro step before common display and animation. |
| `03:D14D` | `57 D1` | `03` | `03:D157` | `03:D13E` | Byte offset $00. Start descent. |
| `03:D14F` | `62 D1` | `03` | `03:D162` | `03:D13E` | Byte offset $02. Descend before testing terrain. |
| `03:D151` | `89 D1` | `03` | `03:D189` | `03:D13E` | Byte offset $04. Landing marker. |
| `03:D153` | `98 D1` | `03` | `03:D198` | `03:D13E` | Byte offset $06. Entrance marker. |
| `03:D155` | `A5 D1` | `03` | `03:D1A5` | `03:D13E` | Byte offset $08. Two-update health clock. |
| `03:D2A3` | `B1 D2` | `03` | `03:D2B1` | `03:D1EC` | Byte offset $00. Forward dash phases. |
| `03:D2A5` | `B0 D3` | `03` | `03:D3B0` | `03:D1EC` | Byte offset $02. Reverse dash phases. |
| `03:D2A7` | `39 D4` | `03` | `03:D439` | `03:D1EC` | Byte offset $04. Claw phases. |
| `03:D2A9` | `9A D4` | `03` | `03:D49A` | `03:D1EC` | Byte offset $06. Two-shot sequence. |
| `03:D2AB` | `FF D4` | `03` | `03:D4FF` | `03:D1EC` | Byte offset $08. Decision delay. |
| `03:D2AD` | `53 D5` | `03` | `03:D553` | `03:D1EC` | Byte offset $0A. Weakness state $0A. |
| `03:D2AF` | `5C D5` | `03` | `03:D55C` | `03:D1EC` | Byte offset $0C. Weakness state $0C and shared recovery. |
| `03:D2B6` | `BC D2` | `03` | `03:D2BC` | `03:D2B3` | Byte offset $00. Face the player, then avoid the right edge. |
| `03:D2B8` | `F9 D2` | `03` | `03:D2F9` | `03:D2B3` | Byte offset $02. Move first, then test for capture. |
| `03:D2BA` | `52 D3` | `03` | `03:D352` | `03:D2B3` | Byte offset $04. Use the previous marker to index the held-player offsets. |
| `03:D3B5` | `BB D3` | `03` | `03:D3BB` | `03:D3B2` | Byte offset $00. Wait before the reverse dash. |
| `03:D3B7` | `DD D3` | `03` | `03:D3DD` | `03:D3B2` | Byte offset $02. Reverse windup. |
| `03:D3B9` | `26 D4` | `03` | `03:D426` | `03:D3B2` | Byte offset $04. Finish reverse recovery. |
| `03:D43E` | `44 D4` | `03` | `03:D444` | `03:D43B` | Byte offset $00. Latch vertical aim independently of attack choice. |
| `03:D440` | `5E D4` | `03` | `03:D45E` | `03:D43B` | Byte offset $02. Detach on marker bit 6. |
| `03:D442` | `7C D4` | `03` | `03:D47C` | `03:D43B` | Byte offset $04. Poll attachment instead of a timeout. |
| `03:D49F` | `A7 D4` | `03` | `03:D4A7` | `03:D49C` | Byte offset $00. Start a volley. |
| `03:D4A1` | `BA D4` | `03` | `03:D4BA` | `03:D49C` | Byte offset $02. Attempt one shot. |
| `03:D4A3` | `CE D4` | `03` | `03:D4CE` | `03:D49C` | Byte offset $04. Post-shot animation. |
| `03:D4A5` | `E1 D4` | `03` | `03:D4E1` | `03:D49C` | Byte offset $06. Repeat only after the full delay. |
| `03:D59B` | `A1 D5` | `03` | `03:D5A1` | `03:D598` | Byte offset $00. Start defeat. |
| `03:D59D` | `A7 D5` | `03` | `03:D5A7` | `03:D598` | Byte offset $02. Wait for completion. |
| `03:D59F` | `AB D5` | `03` | `03:D5AB` | `03:D598` | Byte offset $04. Ordinary stage completion. |
| `01:EC03` | `0B EC` | `01` | `01:EC0B` | `01:EC00` | Byte offset $00. Require an available room and player overlap. |
| `01:EC05` | `4C EC` | `01` | `01:EC4C` | `01:EC00` | Byte offset $02. Anchor both camera limits. |
| `01:EC07` | `72 EC` | `01` | `01:EC72` | `01:EC00` | Byte offset $04. First 24-update interval. |
| `01:EC09` | `B3 EC` | `01` | `01:ECB3` | `01:EC00` | Byte offset $06. Commit room selector and checkpoint. |
| `08:A7CF` | `DB A7` | `08` | `08:A7DB` | `08:A7CC` | Byte offset $00. First child dispatch. |
| `08:A7D1` | `E4 A7` | `08` | `08:A7E4` | `08:A7CC` | Byte offset $02. Observe the published boss mode. |
| `08:A7D3` | `52 AA` | `08` | `08:AA52` | `08:A7CC` | Byte offset $04. Route end-of-life cleanup. |
| `08:A7D5` | `E4 A7` | `08` | `08:A7E4` | `08:A7CC` | Byte offset $06. Observe the published boss mode. |
| `08:A7D7` | `E4 A7` | `08` | `08:A7E4` | `08:A7CC` | Byte offset $08. Observe the published boss mode. |
| `08:A7D9` | `E4 A7` | `08` | `08:A7E4` | `08:A7CC` | Byte offset $0A. Observe the published boss mode. |
| `08:A7FB` | `03 A8` | `08` | `08:A803` | `08:A7F8` | Byte offset $00. Claw update order. |
| `08:A7FD` | `DD A8` | `08` | `08:A8DD` | `08:A7F8` | Byte offset $02. Volley update. |
| `08:A7FF` | `E1 A9` | `08` | `08:A9E1` | `08:A7F8` | Byte offset $04. Unused role-four handler. |
| `08:A801` | `E5 A9` | `08` | `08:A9E5` | `08:A7F8` | Byte offset $06. Reverse dash contact child. |
| `08:A818` | `1E A8` | `08` | `08:A81E` | `08:A805` | Byte offset $00. Resolve initial claw aim from the owner. |
| `08:A81A` | `83 A8` | `08` | `08:A883` | `08:A805` | Byte offset $02. Count each outbound move including the first impact. |
| `08:A81C` | `B7 A8` | `08` | `08:A8B7` | `08:A805` | Byte offset $04. Return flight. |
| `08:A8EA` | `F4 A8` | `08` | `08:A8F4` | `08:A8DF` | Byte offset $00. Initialize a volley child. |
| `08:A8EC` | `2A A9` | `08` | `08:A92A` | `08:A8DF` | Byte offset $02. Probe player before horizontal movement. |
| `08:A8EE` | `70 A9` | `08` | `08:A970` | `08:A8DF` | Byte offset $04. Aimed hit test. |
| `08:A8F0` | `94 A9` | `08` | `08:A994` | `08:A8DF` | Byte offset $06. Attach the volley below the player. |
| `08:A8F2` | `C4 A9` | `08` | `08:A9C4` | `08:A8DF` | Byte offset $08. Vertical carry and release threshold. |
| `08:A9EA` | `EE A9` | `08` | `08:A9EE` | `08:A9E7` | Byte offset $00. Contact initialization. |
| `08:A9EC` | `1F AA` | `08` | `08:AA1F` | `08:A9E7` | Byte offset $02. Carry the player until side contact. |
| `08:AA62` | `6C AA` | `08` | `08:AA6C` | `08:AA5F` | Byte offset $00. Simple release. |
| `08:AA64` | `6C AA` | `08` | `08:AA6C` | `08:AA5F` | Byte offset $02. Simple release. |
| `08:AA66` | `70 AA` | `08` | `08:AA70` | `08:AA5F` | Byte offset $04. Effect before release. |
| `08:AA68` | `6C AA` | `08` | `08:AA6C` | `08:AA5F` | Byte offset $06. Simple release. |
| `08:AA6A` | `70 AA` | `08` | `08:AA70` | `08:AA5F` | Byte offset $08. Effect before release. |
| `08:AA94` | `98 AA` | `08` | `08:AA98` | `08:AA90` | Byte offset $00. First horizontal obstruction. |
| `08:AA96` | `A7 AA` | `08` | `08:AAA7` | `08:AA90` | Byte offset $02. Vertical obstructions. |
| `80:FCAC` | `3D D0 03` | encoded | `03:D03D` | `80:FCAB` | Call the controller in bank $03. |
| `80:F505` | `B8 EB 01` | encoded | `01:EBB8` | `80:F504` | Call the bank-$01 item controller. |
| `80:F9EE` | `CA A7 08` | encoded | `08:A7CA` | `80:F9ED` | Enter the child in bank $08. |
| `03:D083` | `CF D8 04` | encoded | `04:D8CF` | `03:D082` | $04:D8CF returns the comparison of $1FAE with $0C. |
| `03:D098` | `28 D9 02` | encoded | `02:D928` | `03:D097` | Mismatch retires the slot directly. |
| `03:D0D0` | `DC B1 00` | encoded | `00:B1DC` | `03:D0CF` | Tail call the load service. |
| `03:D104` | `3F E1 02` | encoded | `02:E13F` | `03:D103` | Face the player before replacing the event coordinates. |
| `03:D163` | `8E D7 02` | encoded | `02:D78E` | `03:D162` | Integrate X and Y. |
| `03:D1E7` | `64 DF 02` | encoded | `02:DF64` | `03:D1E6` | $02:DF64 decrements +$37 and restores $1F57 into +$28 on transition to zero. |
| `03:D1F0` | `74 CB 04` | encoded | `04:CB74` | `03:D1EF` | Resolve weapons against the post-action position. |
| `03:D216` | `77 D2` | `03` | `03:D277` | `03:D215` | Classify the weapon by carry. |
| `03:D29E` | `C0 D0 04` | encoded | `04:D0C0` | `03:D29D` | Release a captured player. |
| `03:D302` | `F3 D7 02` | encoded | `02:D7F3` | `03:D301` | Apply only X velocity. |
| `03:D306` | `C8 D5` | `03` | `03:D5C8` | `03:D305` | Request a periodic dash effect. |
| `03:D30E` | `5C CC 04` | encoded | `04:CC5C` | `03:D30D` | Compare against the player slot $09D8 with 16-bit indexes. |
| `03:D31B` | `34 D0 04` | encoded | `04:D034` | `03:D31A` | Request player capture. |
| `03:D37E` | `95 D6` | `03` | `03:D695` | `03:D37D` | Check newly pressed input. |
| `03:D395` | `6A CD 04` | encoded | `04:CD6A` | `03:D394` | Run contact damage using the current +$26. |
| `03:D39A` | `C0 D0 04` | encoded | `04:D0C0` | `03:D399` | Call the release service. |
| `03:D3E7` | `CF D5` | `03` | `03:D5CF` | `03:D3E6` | Use the second effect offset. |
| `03:D3F7` | `42 D6` | `03` | `03:D642` | `03:D3F6` | Request role six without the forward dash HP-byte test. |
| `03:D465` | `F4 D5` | `03` | `03:D5F4` | `03:D464` | Attempt role zero. |
| `03:D4C1` | `1A D6` | `03` | `03:D61A` | `03:D4C0` | Request role two. |
| `03:D532` | `35 BE 04` | encoded | `04:BE35` | `03:D531` | Consume one RNG result for lower HP. |
| `03:D5A4` | `BA E0 02` | encoded | `02:E0BA` | `03:D5A3` | $02:E0BA clears the boss pointer, advances +$3A by two and starts a 60-update wait. |
| `03:D5A8` | `E6 E0 02` | encoded | `02:E0E6` | `03:D5A7` | $02:E0E6 decrements while nonzero. Later calls run $3F:E1C9 and advance +$3A only when +$34 is negative. |
| `03:D5BC` | `E1 D8 04` | encoded | `04:D8E1` | `03:D5BB` | The helper sets checkpoint one and transition $80 at $04:D8E8..D8F2. |
| `03:D5F7` | `DE D8 02` | encoded | `02:D8DE` | `03:D5F6` | $02:D8DE checks eight $40-byte records from $1318 through $14D8. All four factories receive M8/X16 with Z set on success. |
| `03:D5FD` | `64 D6` | `03` | `03:D664` | `03:D5FC` | Initialize the common projectile. |
| `03:D61D` | `DE D8 02` | encoded | `02:D8DE` | `03:D61C` | Search the same pool and return M8/X16. |
| `03:D623` | `64 D6` | `03` | `03:D664` | `03:D622` | Initialize common fields. |
| `03:D631` | `DE D8 02` | encoded | `02:D8DE` | `03:D630` | Return M8/X16. No direct bank-$03 JSR to this entry was located. |
| `03:D637` | `64 D6` | `03` | `03:D664` | `03:D636` | Initialize the common record. |
| `03:D645` | `DE D8 02` | encoded | `02:D8DE` | `03:D644` | Search the projectile pool and return M8/X16. |
| `03:D64B` | `64 D6` | `03` | `03:D664` | `03:D64A` | Copy common fields. |
| `01:EC20` | `5C CC 04` | encoded | `04:CC5C` | `01:EC1F` | Test the player at $09D8 with word indexes. |
| `01:EC48` | `CA D1 04` | encoded | `04:D1CA` | `01:EC47` | Request the player lock. |
| `00:E5D2` | `01 E6` | `00` | `00:E601` | `00:E5D1` | Obtain the record displacement. |
| `08:A886` | `8E D7 02` | encoded | `02:D78E` | `08:A885` | Move both axes. |
| `08:A88A` | `F7 C0 04` | encoded | `04:C0F7` | `08:A889` | Resolve terrain. |
| `08:A8BC` | `8E D7 02` | encoded | `02:D78E` | `08:A8BB` | Move only with a remainder. |
| `08:A951` | `89 AA` | `08` | `08:AA89` | `08:A950` | Select the direction response. |
| `08:A991` | `78 AA` | `08` | `08:AA78` | `08:A990` | Release one owner count. |
| `08:A9C1` | `78 AA` | `08` | `08:AA78` | `08:A9C0` | Decrement the shared owner count. |
| `08:AA4C` | `6A CD 04` | encoded | `04:CD6A` | `08:AA4B` | Apply contact damage. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Type 3 dispatcher with the enemy slot as D.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; Regular entry at $80:DD10 sets M16/X8 through REP #$20 with byte indexes already selected. The direct call at $80:DCF0 instead reaches this instruction in M8/X8 after $80:DCE8. Both paths continue with M8/X8 after this SEP.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the old display high bit.
80:DD20   8   8   LDA $0A           ; Read ID $54.
80:DD22   8   8   ASL A             ; Double the ID to byte offset $A8.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Fetch the word at $80:FA2F + $A8. The regular enemy pool uses $40-byte records at $0D18..$10D7.
```

### 80:FCAB

ID $54 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCAB   8   8   JSL $03D03D       ; Call the controller in bank $03.
80:FCAF   8   8   RTS               ; Return to the enemy scan.
```

### 03:D03D

Main body mode.

```asm
; Source    M   X   Instruction       Interpretation
03:D03D   8   8   LDX $01           ; Load the already scaled byte offset.
03:D03F   8   8   JMP ($D042,X)     ; Dispatch six bank-$03 words for offsets $00..$0A. The routine does not validate the offset.
```

### 03:D04E

Auxiliary mode six.

```asm
; Source    M   X   Instruction       Interpretation
03:D04E   8   8   LDA $33
03:D050   8   8   BMI $03:D056      ; A negative +$33 bypasses the countdown.
03:D052   8   8   DEC $30
03:D054   8   8   BNE $03:D06A      ; A nonzero decremented value skips the service.
03:D056   8   8   JSL $02DB3F       ; Call the common status handler.
03:D05A   8   8   LDA #$08
03:D05C   8   8   STA $02           ; Force action eight.
03:D05E   8   8   BRA $03:D06A      ; Check for defeat.
```

### 03:D060

Auxiliary mode eight.

```asm
; Source    M   X   Instruction       Interpretation
03:D060   8   8   LDA #$02
03:D062   8   8   STA $01           ; Restore active mode.
03:D064   8   8   BRA $03:D073      ; Rejoin combat immediately.
```

### 03:D066

Auxiliary mode ten and shared check.

```asm
; Source    M   X   Instruction       Interpretation
03:D066   8   8   JSL $02DDFE       ; Call the alternate status service.
03:D06A   8   8   LDA $01
03:D06C   8   8   CMP #$04
03:D06E   8   8   BNE $03:D073      ; Unless the mode changed to four continue into combat.
03:D070   8   8   JMP $D244         ; Otherwise jump to defeat initialization.
```

### 03:D073

Combat join.

```asm
; Source    M   X   Instruction       Interpretation
03:D073   8   8   JML $03D1E2       ; Tail transfer to the active handler.
```

### 03:D077

Admission and introduction selector.

```asm
; Source    M   X   Instruction       Interpretation
03:D077   8   8   LDX $02           ; Use +$02 as a byte offset.
03:D079   8   8   JMP ($D07C,X)     ; Select admission, ground check or introduction.
```

### 03:D082

Distinguish ordinary stage and rematch.

```asm
; Source    M   X   Instruction       Interpretation
03:D082   8   8   JSL $04D8CF       ; $04:D8CF returns the comparison of $1FAE with $0C.
03:D086   8   8   BEQ $03:D090      ; Equality selects the rematch gate.
03:D088   8   8   BIT $1FC2
03:D08B   8   8   BVC $03:D0A0      ; BIT loads V from $1FC2 bit 6. Clear admits the ordinary encounter.
03:D08D   8   8   JMP $D5AB         ; A cleared encounter uses the ordinary completion path.
```

### 03:D090

Reject the other rematch occupants.

```asm
; Source    M   X   Instruction       Interpretation
03:D090   8   8   LDA $1FE0         ; Read the room selector set by the portal.
03:D093   8   8   CMP #$09
03:D095   8   8   BEQ $03:D09B      ; Require nine.
03:D097   8   8   JML $02D928       ; Mismatch retires the slot directly.
```

### 03:D09B

Wait for an idle rematch player and request entry.

```asm
; Source    M   X   Instruction       Interpretation
03:D09B   8   8   LDA $09DA
03:D09E   8   8   BNE $03:D0D3      ; Nonzero player state defers this rematch without removing the actor.
03:D0A0   8   8   JSL $04D1CA       ; Request player control lock. Ordinary admission starts here.
03:D0A4   8   8   STZ $1F54         ; Clear the three shared boss-state bytes.
03:D0A7   8   8   STZ $1F55
03:D0AA   8   8   STZ $1F56
03:D0AD   8   8   LDA #$02
03:D0AF   8   8   STA $02           ; Move to the grounding check. The command requests before $03:D0C3 are outside this listing.
```

### 03:D0C3

Additional rematch setup.

```asm
; Source    M   X   Instruction       Interpretation
03:D0C3   8   8   LDA $1FAE
03:D0C6   8   8   CMP #$0C
03:D0C8   8   8   BNE $03:D0D3      ; Ordinary entry returns.
03:D0CA   8   8   LDA #$09
03:D0CC   8   8   STA $1F18         ; Set the shared room-load selection to nine.
03:D0CF   8   8   JML $00B1DC       ; Tail call the load service.
```

### 03:D0D3

Wait return.

```asm
; Source    M   X   Instruction       Interpretation
03:D0D3   8   8   RTL               ; Preserve current admission state.
```

### 03:D0D4

Construct the body after the room and ground gates.

```asm
; Source    M   X   Instruction       Interpretation
03:D0D4   8   8   LDA $0040
03:D0D7   8   8   BNE $03:D0D3      ; A busy room defers initialization.
03:D0D9   8   8   LDA $0A03
03:D0DC   8   8   BIT #$04
03:D0DE   8   8   BEQ $03:D0D3      ; Wait for bit 2 of $0A03.
03:D0E0   8   8   JSL $02E15C       ; The common initializer reads five-byte record $06:E42D at $E28E + 5 * ($54 - 1), returning M8/X8.
03:D0E4   8   8   LDA $28
03:D0E6   8   8   STA $1F57         ; Save receiver $17 for recovery.
03:D0E9   8   8   STZ $27           ; Reset HP for filling.
03:D0EB   8   8   STZ $3B           ; Reset alternation.
03:D0ED   8   8   STZ $37           ; Reset hit cooldown.
03:D0EF   8   8   STZ $3D           ; Clear the return latch.
03:D0F1   8   8   LDA #$80
03:D0F3   8   8   STA $3C           ; Set the attached bit.
03:D0F5   8   8   LDA #$04
03:D0F7   8   8   STA $26           ; Override default contact damage one with four.
03:D0F9   8   8   LDA #$06
03:D0FB   8   8   STA $12           ; Write +$12.
03:D0FD   8   8   LDA #$29
03:D0FF   8   8   STA $11           ; Seed flags $29 and save them at +$38.
03:D101   8   8   STA $38
03:D103   8   8   JSL $02E13F       ; Face the player before replacing the event coordinates.
03:D107   8   8   REP #$21
03:D109  16   8   LDA #$00C0
03:D10C  16   8   ADC $1E5D
03:D10F  16   8   STA $05           ; Set integer X to camera X + 192.
03:D111  16   8   LDA #$FFE0
03:D114  16   8   CLC
03:D115  16   8   ADC $1E60
03:D118  16   8   STA $08           ; Set integer Y to camera Y - 32.
03:D11A  16   8   LDA #$FD00
03:D11D  16   8   STA $1C           ; Set native Y speed -768/256, downward.
03:D11F  16   8   STZ $1A           ; Clear X velocity.
03:D121  16   8   LDA #$F128
03:D124  16   8   STA $31           ; Set the auxiliary descriptor word.
03:D126  16   8   LDA #$EC65
03:D129  16   8   STA $20           ; Install descriptor $EC65.
03:D12B  16   8   TDC
03:D12C  16   8   STA $1F1F         ; Save the current direct-page address as the boss pointer.
03:D12F  16   8   SEP #$20
03:D131   8   8   LDA #$04
03:D133   8   8   STA $02           ; Set entry state four and publish it.
03:D135   8   8   STA $1F55
03:D138   8   8   STZ $03           ; Reset the step.
03:D13A   8   8   STZ $01           ; Undo the generic active mode and fall into the intro.
```

### 03:D13C

Intro step before common display and animation.

```asm
; Source    M   X   Instruction       Interpretation
03:D13C   8   8   LDX $03
03:D13E   8   8   JSR ($D14D,X)     ; Select one of five intro steps.
03:D141   8   8   JSL $02D636       ; Submit after the step.
03:D145   8   8   JSL $04B94A       ; Advance the selected animation even on its first update.
03:D149   8   8   JML $04BCA2       ; Finish via the shared boss service.
```

### 03:D157

Start descent.

```asm
; Source    M   X   Instruction       Interpretation
03:D157   8   8   LDA #$00
03:D159   8   8   JSL $04B967       ; Set selector zero.
03:D15D   8   8   LDA #$02
03:D15F   8   8   STA $03           ; Select step two without movement.
03:D161   8   8   RTS
```

### 03:D162

Descend before testing terrain.

```asm
; Source    M   X   Instruction       Interpretation
03:D162   8   8   JSL $02D78E       ; Integrate X and Y.
03:D166   8   8   REP #$21
03:D168  16   8   LDA $1E60
03:D16B  16   8   ADC #$0098
03:D16E  16   8   CMP $08
03:D170  16   8   SEP #$20
03:D172   8   8   BPL $03:D188      ; Skip if camera Y + 152 minus body Y is nonnegative.
03:D174   8   8   JSL $04C0F7       ; Probe after crossing the threshold.
03:D178   8   8   LDA $2B
03:D17A   8   8   BIT #$04
03:D17C   8   8   BEQ $03:D188      ; Require the floor bit.
03:D17E   8   8   LDA #$04
03:D180   8   8   STA $03           ; Select the landing step.
03:D182   8   8   LDA #$00
03:D184   8   8   JSL $04B967       ; Restart selector zero without changing stored vertical speed.
03:D188   8   8   RTS
```

### 03:D189

Landing marker.

```asm
; Source    M   X   Instruction       Interpretation
03:D189   8   8   LDA $0F
03:D18B   8   8   BPL $03:D197      ; Wait for bit 7.
03:D18D   8   8   LDA #$04
03:D18F   8   8   JSL $04B967       ; Select entrance sequence four.
03:D193   8   8   LDA #$06
03:D195   8   8   STA $03           ; Advance to six.
03:D197   8   8   RTS
```

### 03:D198

Entrance marker.

```asm
; Source    M   X   Instruction       Interpretation
03:D198   8   8   LDA $0F
03:D19A   8   8   BPL $03:D1A4      ; Wait for bit 7 again.
03:D19C   8   8   LDA #$08
03:D19E   8   8   STA $03           ; Select the fill step.
03:D1A0   8   8   LDA #$02
03:D1A2   8   8   STA $39           ; Delay the first HP write by two calls.
03:D1A4   8   8   RTS
```

### 03:D1A5

Two-update health clock.

```asm
; Source    M   X   Instruction       Interpretation
03:D1A5   8   8   DEC $39
03:D1A7   8   8   BNE $03:D1E1      ; Return while the timer remains nonzero.
03:D1A9   8   8   LDA #$02
03:D1AB   8   8   STA $39           ; Reload two.
03:D1AD   8   8   LDA $27
03:D1AF   8   8   AND #$7F
03:D1B1   8   8   CMP #$20
03:D1B3   8   8   BEQ $03:D1C1      ; Compare the low seven bits before increment. Combat starts two calls after reaching 32.
03:D1B5   8   8   INC A
03:D1B6   8   8   ORA #$80
03:D1B8   8   8   STA $27           ; Write the incremented value with its high bit set.
03:D1BA   8   8   LDA #$15
03:D1BC   8   8   JSL $01802B       ; Submit feedback.
03:D1C0   8   8   RTS
```

### 03:D1C1

Activate combat.

```asm
; Source    M   X   Instruction       Interpretation
03:D1C1   8   8   JSL $02E13F       ; Face the player again.
03:D1C5   8   8   LDA #$02
03:D1C7   8   8   STA $01           ; Set mode two.
03:D1C9   8   8   STZ $02           ; Clear action and step.
03:D1CB   8   8   STZ $03
03:D1CD   8   8   LDA #$1E
03:D1CF   8   8   STA $39           ; Write 30. The initial dash does not first enter the wait handler.
03:D1D1   8   8   JSL $04D1EF       ; Request player control restoration. Optional command handling follows before the return.
```

### 03:D1E1

Intro return.

```asm
; Source    M   X   Instruction       Interpretation
03:D1E1   8   8   RTS               ; Rejoin the common intro tail.
```

### 03:D1E2

Combat order and ordinary contact gates.

```asm
; Source    M   X   Instruction       Interpretation
03:D1E2   8   8   JSL $04D8D5       ; $04:D8D5 writes one to +$30 if player HP masked to seven bits is zero.
03:D1E6   8   8   JSL $02DF64       ; $02:DF64 decrements +$37 and restores $1F57 into +$28 on transition to zero.
03:D1EA   8   8   LDX $02
03:D1EC   8   8   JSR ($D2A3,X)     ; Run one of seven actions before the weapon check.
03:D1EF   8   8   JSL $04CB74       ; Resolve weapons against the post-action position.
03:D1F3   8   8   BMI $03:D244      ; A negative result enters defeat.
03:D1F5   8   8   BNE $03:D211      ; Other nonzero results use the hit path.
03:D1F7   8   8   LDA $27
03:D1F9   8   8   BEQ $03:D244      ; Zero HP also enters defeat.
03:D1FB   8   8   LDA $3D
03:D1FD   8   8   BMI $03:D25C      ; Suppress contact for negative +$3D.
03:D1FF   8   8   LDA $09DA
03:D202   8   8   CMP #$74
03:D204   8   8   BEQ $03:D25C      ; Also suppress for player state $74.
03:D206   8   8   LDA $0A43
03:D209   8   8   BNE $03:D25C      ; Nonzero $0A43 bypasses ordinary contact.
03:D20B   8   8   JSL $04CB31       ; Run player contact.
03:D20F   8   8   BRA $03:D25C      ; Publish the resulting state.
```

### 03:D211

Accepted hit and attached weakness response.

```asm
; Source    M   X   Instruction       Interpretation
03:D211   8   8   LDA $37
03:D213   8   8   BNE $03:D25C      ; Existing cooldown bypasses a new response.
03:D215   8   8   JSR $D277         ; Classify the weapon by carry.
03:D218   8   8   BCC $03:D230      ; Carry clear skips stagger selection.
03:D21A   8   8   LDA $3C
03:D21C   8   8   BPL $03:D226      ; A clear sign bit means detached.
03:D21E   8   8   LDA #$0C
03:D220   8   8   JSL $04B967       ; Select the attached stagger.
03:D224   8   8   BRA $03:D22C      ; Set the stagger timer.
```

### 03:D226

Detached stagger and common hit processing.

```asm
; Source    M   X   Instruction       Interpretation
03:D226   8   8   LDA #$0D
03:D228   8   8   JSL $04B967       ; Select detached stagger.
03:D22C   8   8   LDA #$3C
03:D22E   8   8   STA $39           ; Only weakness responses write the action timer here.
03:D230   8   8   LDA #$21
03:D232   8   8   JSL $018000       ; Submit hit feedback.
03:D236   8   8   LDA #$3C
03:D238   8   8   STA $37           ; Set the 60-update cooldown.
03:D23A   8   8   LDA #$01
03:D23C   8   8   STA $28           ; Replace receiver $17 with $01.
03:D23E   8   8   LDA #$0E
03:D240   8   8   TRB $11           ; Clear bits $0E of +$11.
03:D242   8   8   BRA $03:D25C      ; Publish state.
```

### 03:D244

Begin defeat.

```asm
; Source    M   X   Instruction       Interpretation
03:D244   8   8   LDA #$04
03:D246   8   8   STA $01           ; Set mode four.
03:D248   8   8   STZ $02           ; Reset action, step and defeat phase.
03:D24A   8   8   STZ $03
03:D24C   8   8   STZ $3A
03:D24E   8   8   LDA $3C
03:D250   8   8   BPL $03:D256      ; Detached uses selector $0D.
03:D252   8   8   LDA #$0C
03:D254   8   8   BRA $03:D258      ; Attached uses selector $0C.
```

### 03:D256

Publish state after choosing a defeat pose or completing combat.

```asm
; Source    M   X   Instruction       Interpretation
03:D256   8   8   LDA #$0D
03:D258   8   8   JSL $04B967       ; Start the selected defeat pose.
03:D25C   8   8   LDA $01
03:D25E   8   8   STA $1F54         ; Publish mode. Children read this to detect defeat.
03:D261   8   8   LDA $02
03:D263   8   8   STA $1F55         ; Publish action.
03:D266   8   8   LDA $03
03:D268   8   8   STA $1F56         ; Publish step.
03:D26B   8   8   JSL $02D636       ; Submit for display.
03:D26F   8   8   JSL $04B94A       ; Advance animation.
03:D273   8   8   JML $04BCA2       ; Tail call the common boss service.
```

### 03:D277

Weapon classification.

```asm
; Source    M   X   Instruction       Interpretation
03:D277   8   8   LDA $1F2F         ; Read the resolved weapon column.
03:D27A   8   8   CMP #$12
03:D27C   8   8   BEQ $03:D292      ; Column $12 selects state $0C.
03:D27E   8   8   CMP #$09
03:D280   8   8   BEQ $03:D28C      ; Columns $09, $0F and $1B select $0A.
03:D282   8   8   CMP #$0F
03:D284   8   8   BEQ $03:D28C
03:D286   8   8   CMP #$1B
03:D288   8   8   BEQ $03:D28C
03:D28A   8   8   CLC               ; Other columns clear carry.
03:D28B   8   8   RTS
```

### 03:D28C

First weakness class.

```asm
; Source    M   X   Instruction       Interpretation
03:D28C   8   8   LDA #$0A
03:D28E   8   8   STA $02           ; Select $0A.
03:D290   8   8   BRA $03:D296      ; Join the release check.
```

### 03:D292

Second weakness class and conditional release.

```asm
; Source    M   X   Instruction       Interpretation
03:D292   8   8   LDA #$0C
03:D294   8   8   STA $02           ; Select $0C.
03:D296   8   8   LDA $09DA
03:D299   8   8   CMP #$16
03:D29B   8   8   BNE $03:D2A1      ; Skip the release helper unless player state is $16.
03:D29D   8   8   JSL $04D0C0       ; Release a captured player.
03:D2A1   8   8   SEC               ; Return carry set to request stagger.
03:D2A2   8   8   RTS
```

### 03:D2B1

Forward dash phases.

```asm
; Source    M   X   Instruction       Interpretation
03:D2B1   8   8   LDX $03
03:D2B3   8   8   JMP ($D2B6,X)     ; Dispatch preparation, movement or capture by +$03.
```

### 03:D2BC

Face the player, then avoid the right edge.

```asm
; Source    M   X   Instruction       Interpretation
03:D2BC   8   8   JSL $02E13F       ; Compare integer positions.
03:D2C0   8   8   LDA $11
03:D2C2   8   8   BIT #$40
03:D2C4   8   8   BEQ $03:D2CE      ; Facing left selects the opposite check.
03:D2C6   8   8   LDA $05
03:D2C8   8   8   CMP #$C0
03:D2CA   8   8   BCC $03:D2DA      ; Keep right facing for X low byte below $C0.
03:D2CC   8   8   BRA $03:D2D4      ; Otherwise flip.
```

### 03:D2CE

Left edge and positive dash speed.

```asm
; Source    M   X   Instruction       Interpretation
03:D2CE   8   8   LDA $05
03:D2D0   8   8   CMP #$40
03:D2D2   8   8   BCS $03:D2DA      ; Keep left facing at or above $40.
03:D2D4   8   8   LDA $11
03:D2D6   8   8   EOR #$40
03:D2D8   8   8   STA $11           ; Toggle facing near the edge.
03:D2DA   8   8   STZ $1A           ; Clear fractional X speed.
03:D2DC   8   8   LDA $11
03:D2DE   8   8   BIT #$40
03:D2E0   8   8   BEQ $03:D2E6      ; Left chooses -3.
03:D2E2   8   8   LDA #$03
03:D2E4   8   8   BRA $03:D2E8      ; Right chooses +3.
```

### 03:D2E6

Commit dash.

```asm
; Source    M   X   Instruction       Interpretation
03:D2E6   8   8   LDA #$FD
03:D2E8   8   8   STA $1B           ; Write the signed integer velocity byte.
03:D2EA   8   8   LDA #$1E
03:D2EC   8   8   STA $39           ; Start 30 ticks.
03:D2EE   8   8   LDA #$02
03:D2F0   8   8   STA $03           ; Select movement.
03:D2F2   8   8   LDA #$01
03:D2F4   8   8   JSL $04B967       ; Start selector one.
03:D2F8   8   8   RTS
```

### 03:D2F9

Move first, then test for capture.

```asm
; Source    M   X   Instruction       Interpretation
03:D2F9   8   8   LDA $0F
03:D2FB   8   8   BPL $03:D2F8      ; Wait for marker bit 7.
03:D2FD   8   8   DEC $39
03:D2FF   8   8   BEQ $03:D341      ; Decrement before movement. Timeout therefore allows at most 29 moves.
03:D301   8   8   JSL $02D7F3       ; Apply only X velocity.
03:D305   8   8   JSR $D5C8         ; Request a periodic dash effect.
03:D308   8   8   REP #$10
03:D30A   8  16   LDX #$09D8
03:D30D   8  16   JSL $04CC5C       ; Compare against the player slot $09D8 with 16-bit indexes.
03:D311   8  16   SEP #$10
03:D313   8   8   BCC $03:D337      ; No overlap goes to terrain.
03:D315   8   8   LDA $09FF
03:D318   8   8   BEQ $03:D337      ; The entire HP byte is tested here, without a $7F mask.
03:D31A   8   8   JSL $04D034       ; Request player capture.
03:D31E   8   8   LDA #$01
03:D320   8   8   STA $26           ; Set contact damage to one.
03:D322   8   8   LDA #$BF
03:D324   8   8   STA $39           ; Set hold timer 191.
03:D326   8   8   LDA #$1E
03:D328   8   8   STA $3A           ; Start a 30-update escape window.
03:D32A   8   8   STZ $36           ; Clear input count.
03:D32C   8   8   LDA #$04
03:D32E   8   8   STA $03           ; Enter capture step four.
03:D330   8   8   LDA #$05
03:D332   8   8   JSL $04B967       ; Start selector five.
03:D336   8   8   RTS
```

### 03:D337

End dash on wall or timeout.

```asm
; Source    M   X   Instruction       Interpretation
03:D337   8   8   JSL $04C0F7       ; Resolve terrain if capture did not start.
03:D33B   8   8   LDA $2B
03:D33D   8   8   BIT #$03
03:D33F   8   8   BEQ $03:D351      ; Continue while side bits are clear.
03:D341   8   8   LDA #$28
03:D343   8   8   STA $39           ; Wait 40 updates.
03:D345   8   8   LDA #$08
03:D347   8   8   STA $02           ; Select the common decision state.
03:D349   8   8   STZ $03           ; Reset step.
03:D34B   8   8   LDA #$00
03:D34D   8   8   JSL $04B967       ; Select idle.
03:D351   8   8   RTS
```

### 03:D352

Use the previous marker to index the held-player offsets.

```asm
; Source    M   X   Instruction       Interpretation
03:D352   8   8   LDA $0F
03:D354   8   8   AND #$03          ; Keep bits 0 and 1.
03:D356   8   8   ASL A             ; Double to byte offsets 0, 2, 4 or 6.
03:D357   8   8   TAY
03:D358   8   8   LDA $11
03:D35A   8   8   BIT #$40
03:D35C   8   8   REP #$20
03:D35E  16   8   BEQ $03:D365      ; Clear facing bit selects the left-facing table.
03:D360  16   8   LDA $EC6F,Y       ; DBR $06 supplies signed X offsets 46, 8, -8, -8.
03:D363  16   8   BRA $03:D368      ; Join the coordinate writes.
```

### 03:D365

Place the held player before timeout, escape and damage.

```asm
; Source    M   X   Instruction       Interpretation
03:D365  16   8   LDA $EC77,Y       ; Left offsets are -46, -8, 8, 8.
03:D368  16   8   CLC
03:D369  16   8   ADC $05
03:D36B  16   8   STA $09DD         ; Replace integer X only.
03:D36E  16   8   LDA $EC7F,Y       ; Shared Y offsets are -8, -34, -34, -48.
03:D371  16   8   CLC
03:D372  16   8   ADC $08
03:D374  16   8   STA $09E0         ; Replace integer Y only.
03:D377  16   8   SEP #$20
03:D379   8   8   DEC $39
03:D37B   8   8   BEQ $03:D399      ; Timeout skips the escape counter and periodic damage.
03:D37D   8   8   JSR $D695         ; Check newly pressed input.
03:D380   8   8   BCS $03:D399      ; Successful escape also precedes damage.
03:D382   8   8   LDA $39
03:D384   8   8   CMP #$10
03:D386   8   8   BNE $03:D38E      ; The remaining count of 16 selects feedback.
03:D388   8   8   LDA #$71
03:D38A   8   8   JSL $01802B       ; Request feedback.
03:D38E   8   8   LDA $39
03:D390   8   8   AND #$1F
03:D392   8   8   BNE $03:D398      ; Damage requires a positive remaining count divisible by 32.
03:D394   8   8   JSL $04CD6A       ; Run contact damage using the current +$26.
03:D398   8   8   RTS
```

### 03:D399

Release by timeout or escape.

```asm
; Source    M   X   Instruction       Interpretation
03:D399   8   8   JSL $04D0C0       ; Call the release service.
03:D39D   8   8   LDA #$04
03:D39F   8   8   STA $26           ; Restore contact damage four.
03:D3A1   8   8   LDA #$08
03:D3A3   8   8   STA $02           ; Select wait.
03:D3A5   8   8   LDA #$5A
03:D3A7   8   8   STA $39           ; Delay 90 calls.
03:D3A9   8   8   LDA #$00
03:D3AB   8   8   JSL $04B967       ; Select idle.
03:D3AF   8   8   RTS
```

### 03:D695

Test performance only at the end of a 30-update window.

```asm
; Source    M   X   Instruction       Interpretation
03:D695   8   8   LDA $00AC
03:D698   8   8   ORA $00AD         ; OR the two pressed-button bytes.
03:D69B   8   8   BEQ $03:D69F      ; No edge means no increment.
03:D69D   8   8   INC $36           ; Count at most one per update.
03:D69F   8   8   DEC $3A
03:D6A1   8   8   BNE $03:D6AF      ; Keep accumulating until the boundary.
03:D6A3   8   8   LDA $36
03:D6A5   8   8   CMP #$08
03:D6A7   8   8   BPL $03:D6B1      ; A count of at least eight in the reachable range returns success.
03:D6A9   8   8   LDA #$1E
03:D6AB   8   8   STA $3A           ; Reset to 30 on failure.
03:D6AD   8   8   STZ $36           ; Discard the old count.
03:D6AF   8   8   CLC               ; Carry clear continues the grab.
03:D6B0   8   8   RTS
```

### 03:D6B1

Escape result.

```asm
; Source    M   X   Instruction       Interpretation
03:D6B1   8   8   SEC               ; Carry set requests release.
03:D6B2   8   8   RTS
```

### 03:D3B0

Reverse dash phases.

```asm
; Source    M   X   Instruction       Interpretation
03:D3B0   8   8   LDX $03
03:D3B2   8   8   JMP ($D3B5,X)     ; Select delay, movement or recovery.
```

### 03:D3BB

Wait before the reverse dash.

```asm
; Source    M   X   Instruction       Interpretation
03:D3BB   8   8   LDA $39
03:D3BD   8   8   BEQ $03:D3C2      ; Begin only when zero on entry.
03:D3BF   8   8   DEC $39           ; A decrement to zero still returns.
03:D3C1   8   8   RTS
```

### 03:D3C2

Reverse speed sign.

```asm
; Source    M   X   Instruction       Interpretation
03:D3C2   8   8   STZ $1A           ; Clear fractional speed.
03:D3C4   8   8   LDA $11
03:D3C6   8   8   BIT #$40
03:D3C8   8   8   BEQ $03:D3CE      ; Left facing moves right.
03:D3CA   8   8   LDA #$FB
03:D3CC   8   8   BRA $03:D3D0      ; Right facing moves left at five.
```

### 03:D3CE

Set up reverse motion.

```asm
; Source    M   X   Instruction       Interpretation
03:D3CE   8   8   LDA #$05
03:D3D0   8   8   STA $1B           ; Store signed integer X speed.
03:D3D2   8   8   LDA #$02
03:D3D4   8   8   STA $03           ; Select movement.
03:D3D6   8   8   LDA #$02
03:D3D8   8   8   JSL $04B967       ; Start selector two.
03:D3DC   8   8   RTS
```

### 03:D3DD

Reverse windup.

```asm
; Source    M   X   Instruction       Interpretation
03:D3DD   8   8   LDA $0F
03:D3DF   8   8   BMI $03:D3E2      ; Move when bit 7 is set.
03:D3E1   8   8   RTS
```

### 03:D3E2

Reverse overlap requests a separate contact actor.

```asm
; Source    M   X   Instruction       Interpretation
03:D3E2   8   8   JSL $02D7F3       ; Integrate X only.
03:D3E6   8   8   JSR $D5CF         ; Use the second effect offset.
03:D3E9   8   8   REP #$10
03:D3EB   8  16   LDX #$09D8
03:D3EE   8  16   JSL $04CC5C       ; Compare with the player using word X.
03:D3F2   8  16   SEP #$10
03:D3F4   8   8   BCC $03:D409      ; No overlap probes terrain.
03:D3F6   8   8   JSR $D642         ; Request role six without the forward dash HP-byte test.
03:D3F9   8   8   LDA #$78
03:D3FB   8   8   STA $39           ; Wait 120 even on allocation failure.
03:D3FD   8   8   LDA #$04
03:D3FF   8   8   STA $03           ; Select recovery.
03:D401   8   8   LDA #$05
03:D403   8   8   JSL $04B967       ; Set selector five.
03:D407   8   8   BRA $03:D425      ; Return without a wall probe.
```

### 03:D409

Reverse wall response.

```asm
; Source    M   X   Instruction       Interpretation
03:D409   8   8   JSL $04C0F7       ; Probe after movement.
03:D40D   8   8   LDA $2B
03:D40F   8   8   BIT #$03
03:D411   8   8   BEQ $03:D425      ; Return while no side is blocked.
03:D413   8   8   JSL $02E13F       ; Reface the player.
03:D417   8   8   LDA #$3C
03:D419   8   8   STA $39           ; Set 60 ticks.
03:D41B   8   8   LDA #$04
03:D41D   8   8   STA $03           ; Select recovery.
03:D41F   8   8   LDA #$00
03:D421   8   8   JSL $04B967       ; Reset the pose.
03:D425   8   8   RTS
```

### 03:D426

Finish reverse recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:D426   8   8   DEC $39
03:D428   8   8   BNE $03:D425      ; Continue while ticks remain.
03:D42A   8   8   LDA #$14
03:D42C   8   8   STA $39           ; Set a further 20 ticks.
03:D42E   8   8   LDA #$08
03:D430   8   8   STA $02           ; Enter decision state.
03:D432   8   8   LDA #$00
03:D434   8   8   JSL $04B967       ; Select idle.
03:D438   8   8   RTS
```

### 03:D439

Claw phases.

```asm
; Source    M   X   Instruction       Interpretation
03:D439   8   8   LDX $03
03:D43B   8   8   JMP ($D43E,X)     ; Index windup, throw and return wait.
```

### 03:D444

Latch vertical aim independently of attack choice.

```asm
; Source    M   X   Instruction       Interpretation
03:D444   8   8   LDA #$02
03:D446   8   8   STA $03           ; Advance to throw.
03:D448   8   8   JSL $02E13F       ; Face the player.
03:D44C   8   8   STZ $35           ; Default to horizontal.
03:D44E   8   8   LDA $09E0
03:D451   8   8   BMI $03:D457      ; Use bit 7 of the player Y low byte. This is a separate threshold from $90 in the decision state.
03:D453   8   8   LDA #$02
03:D455   8   8   STA $35           ; Record two for diagonal aim.
03:D457   8   8   LDA #$02
03:D459   8   8   JSL $04B967       ; Select windup.
03:D45D   8   8   RTS
```

### 03:D45E

Detach on marker bit 6.

```asm
; Source    M   X   Instruction       Interpretation
03:D45E   8   8   LDA $0F
03:D460   8   8   BIT #$40
03:D462   8   8   BEQ $03:D47B      ; Continue waiting if clear.
03:D464   8   8   JSR $D5F4         ; Attempt role zero.
03:D467   8   8   LDA #$80
03:D469   8   8   TRB $3C           ; Clear attachment bit $80 even if no projectile record was available.
03:D46B   8   8   LDA #$70
03:D46D   8   8   JSL $01802B       ; Submit feedback.
03:D471   8   8   LDA #$04
03:D473   8   8   STA $03           ; Advance to return wait.
03:D475   8   8   LDA #$06
03:D477   8   8   JSL $04B967       ; Set selector six.
03:D47B   8   8   RTS
```

### 03:D47C

Poll attachment instead of a timeout.

```asm
; Source    M   X   Instruction       Interpretation
03:D47C   8   8   LDA $3D
03:D47E   8   8   LSR A
03:D47F   8   8   BCS $03:D485      ; Bit zero of +$3D already set skips its initialization.
03:D481   8   8   LDA #$01
03:D483   8   8   TSB $3D           ; Set the return-wait latch.
03:D485   8   8   LDA $3C
03:D487   8   8   BPL $03:D499      ; Until bit 7 of +$3C is set the routine returns without decrementing a timer.
03:D489   8   8   STZ $3D           ; Clear the latch after reattachment.
03:D48B   8   8   LDA #$1E
03:D48D   8   8   STA $39           ; Wait 30.
03:D48F   8   8   LDA #$08
03:D491   8   8   STA $02           ; Enter decision.
03:D493   8   8   LDA #$00
03:D495   8   8   JSL $04B967       ; Select idle.
03:D499   8   8   RTS
```

### 03:D49A

Two-shot sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:D49A   8   8   LDX $03
03:D49C   8   8   JMP ($D49F,X)     ; Four steps indexed by +$03.
```

### 03:D4A7

Start a volley.

```asm
; Source    M   X   Instruction       Interpretation
03:D4A7   8   8   JSL $02E13F       ; Face the player.
03:D4AB   8   8   LDA #$02
03:D4AD   8   8   STA $3A           ; Set two remaining cycles.
03:D4AF   8   8   LDA #$02
03:D4B1   8   8   STA $03           ; Select the fire step.
03:D4B3   8   8   LDA #$0B
03:D4B5   8   8   JSL $04B967       ; Start selector $0B.
03:D4B9   8   8   RTS
```

### 03:D4BA

Attempt one shot.

```asm
; Source    M   X   Instruction       Interpretation
03:D4BA   8   8   LDA $0F
03:D4BC   8   8   BIT #$40
03:D4BE   8   8   BEQ $03:D4CD      ; Wait for marker bit 6.
03:D4C0   8   8   JSR $D61A         ; Request role two.
03:D4C3   8   8   LDA #$72
03:D4C5   8   8   JSL $01802B       ; Request feedback.
03:D4C9   8   8   LDA #$04
03:D4CB   8   8   STA $03           ; Advance even when the allocation failed.
03:D4CD   8   8   RTS
```

### 03:D4CE

Post-shot animation.

```asm
; Source    M   X   Instruction       Interpretation
03:D4CE   8   8   LDA $0F
03:D4D0   8   8   BPL $03:D4E0      ; Wait for bit 7.
03:D4D2   8   8   LDA #$06
03:D4D4   8   8   STA $03           ; Select delay.
03:D4D6   8   8   LDA #$1E
03:D4D8   8   8   STA $39           ; Set 30.
03:D4DA   8   8   LDA #$00
03:D4DC   8   8   JSL $04B967       ; Reset pose.
03:D4E0   8   8   RTS
```

### 03:D4E1

Repeat only after the full delay.

```asm
; Source    M   X   Instruction       Interpretation
03:D4E1   8   8   DEC $39
03:D4E3   8   8   BNE $03:D4F7      ; Continue countdown.
03:D4E5   8   8   DEC $3A
03:D4E7   8   8   BEQ $03:D4F8      ; The second expiration ends the volley.
03:D4E9   8   8   JSL $02E13F       ; Face the player again.
03:D4ED   8   8   LDA #$02
03:D4EF   8   8   STA $03           ; Return to the fire step.
03:D4F1   8   8   LDA #$0B
03:D4F3   8   8   JSL $04B967       ; Restart selector $0B.
03:D4F7   8   8   RTS
```

### 03:D4F8

End volley.

```asm
; Source    M   X   Instruction       Interpretation
03:D4F8   8   8   STZ $39           ; Clear timer.
03:D4FA   8   8   LDA #$08
03:D4FC   8   8   STA $02           ; Enter decision without an additional wait.
03:D4FE   8   8   RTS
```

### 03:D4FF

Decision delay.

```asm
; Source    M   X   Instruction       Interpretation
03:D4FF   8   8   LDA $01
03:D501   8   8   CMP #$02
03:D503   8   8   BNE $03:D50B      ; Require mode two.
03:D505   8   8   LDA $39
03:D507   8   8   BEQ $03:D50C      ; Decide only on a zero-at-entry countdown.
03:D509   8   8   DEC $39           ; Otherwise decrement and return.
03:D50B   8   8   RTS
```

### 03:D50C

Alternate claw and volley.

```asm
; Source    M   X   Instruction       Interpretation
03:D50C   8   8   LDA $09E0
03:D50F   8   8   CMP #$90
03:D511   8   8   BCS $03:D52B      ; Low Y byte $90 or greater selects the HP test.
03:D513   8   8   LDA $3B
03:D515   8   8   EOR #$02
03:D517   8   8   STA $3B           ; Toggle bit 1 of the alternator.
03:D519   8   8   BIT #$02
03:D51B   8   8   BEQ $03:D524      ; A clear result selects volley.
03:D51D   8   8   LDA #$04
03:D51F   8   8   STA $02           ; Set action four for the claw.
03:D521   8   8   STZ $03           ; Reset step.
03:D523   8   8   RTS
```

### 03:D524

Choose the volley.

```asm
; Source    M   X   Instruction       Interpretation
03:D524   8   8   LDA #$06
03:D526   8   8   STA $02           ; Select action six.
03:D528   8   8   STZ $03           ; Reset step.
03:D52A   8   8   RTS
```

### 03:D52B

Lower-screen choice.

```asm
; Source    M   X   Instruction       Interpretation
03:D52B   8   8   LDA $27
03:D52D   8   8   CMP #$10
03:D52F   8   8   BPL $03:D54E      ; For ordinary HP 16..32 skip randomness. The machine tests N after an eight-bit compare.
03:D531   8   8   JSL $04BE35       ; Consume one RNG result for lower HP.
03:D535   8   8   AND #$01
03:D537   8   8   BEQ $03:D54E      ; Even result selects the forward dash.
03:D539   8   8   LDA #$0A
03:D53B   8   8   STA $39           ; Wait ten.
03:D53D   8   8   LDA #$02
03:D53F   8   8   STA $02           ; Select reverse dash.
03:D541   8   8   STZ $03           ; Clear step.
03:D543   8   8   JSL $02E13F       ; Face the player.
03:D547   8   8   LDA $11
03:D549   8   8   EOR #$40
03:D54B   8   8   STA $11           ; Flip that facing before the reverse movement.
03:D54D   8   8   RTS
```

### 03:D54E

Choose forward dash.

```asm
; Source    M   X   Instruction       Interpretation
03:D54E   8   8   STZ $02           ; Reset action and step to zero.
03:D550   8   8   STZ $03
03:D552   8   8   RTS
```

### 03:D553

Weakness state $0A.

```asm
; Source    M   X   Instruction       Interpretation
03:D553   8   8   LDA $39
03:D555   8   8   BEQ $03:D566      ; Test zero before decrement.
03:D557   8   8   DEC $39
03:D559   8   8   JMP $D583         ; Even the tick reaching zero takes the marker-handling tail.
```

### 03:D55C

Weakness state $0C and shared recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:D55C   8   8   LDA $39
03:D55E   8   8   BEQ $03:D566      ; Zero on entry joins recovery.
03:D560   8   8   DEC $39
03:D562   8   8   BNE $03:D583      ; A nonzero remainder goes to marker handling.
03:D564   8   8   STZ $30           ; This state clears +$30 on the decrement to zero.
03:D566   8   8   LDA $3C
03:D568   8   8   BPL $03:D583      ; A detached claw defers recovery.
03:D56A   8   8   LDA #$0A
03:D56C   8   8   STA $39           ; Set ten updates.
03:D56E   8   8   LDA #$5A
03:D570   8   8   STA $37           ; Set cooldown 90.
03:D572   8   8   STZ $3E           ; Clear +$3E and the return latch.
03:D574   8   8   STZ $3D
03:D576   8   8   LDA #$08
03:D578   8   8   STA $02           ; Enter decision.
03:D57A   8   8   STZ $03           ; Reset step.
03:D57C   8   8   LDA #$00
03:D57E   8   8   JSL $04B967       ; Select idle.
03:D582   8   8   RTS
```

### 03:D583

One-shot pose update within stagger.

```asm
; Source    M   X   Instruction       Interpretation
03:D583   8   8   LDA $3C
03:D585   8   8   BPL $03:D595      ; Require the attached bit.
03:D587   8   8   BIT #$40
03:D589   8   8   BEQ $03:D595      ; Also require bit 6.
03:D58B   8   8   LDA #$40
03:D58D   8   8   TRB $3C           ; Consume bit 6.
03:D58F   8   8   LDA #$0C
03:D591   8   8   JSL $04B967       ; Select the attached stagger pose.
03:D595   8   8   RTS
```

### 03:D596

Defeat phases.

```asm
; Source    M   X   Instruction       Interpretation
03:D596   8   8   LDX $3A           ; Reuse +$3A as an even offset.
03:D598   8   8   JMP ($D59B,X)     ; Select one of three entries.
```

### 03:D5A1

Start defeat.

```asm
; Source    M   X   Instruction       Interpretation
03:D5A1   8   8   STZ $0B           ; Clear subtype.
03:D5A3   8   8   JML $02E0BA       ; $02:E0BA clears the boss pointer, advances +$3A by two and starts a 60-update wait.
```

### 03:D5A7

Wait for completion.

```asm
; Source    M   X   Instruction       Interpretation
03:D5A7   8   8   JML $02E0E6       ; $02:E0E6 decrements while nonzero. Later calls run $3F:E1C9 and advance +$3A only when +$34 is negative.
```

### 03:D5AB

Ordinary stage completion.

```asm
; Source    M   X   Instruction       Interpretation
03:D5AB   8   8   JSL $04D8CF       ; Check stage $0C again.
03:D5AF   8   8   BEQ $03:D5BB      ; Rematch goes to its own exit.
03:D5B1   8   8   LDA #$FF
03:D5B3   8   8   STA $1FC2         ; Mark $1FC2 as $FF.
03:D5B6   8   8   INC $1F36         ; Increment the transition byte.
03:D5B9   8   8   BRA $03:D5C4      ; Join direct cleanup.
```

### 03:D5BB

Close the rematch portal.

```asm
; Source    M   X   Instruction       Interpretation
03:D5BB   8   8   JSL $04D8E1       ; The helper sets checkpoint one and transition $80 at $04:D8E8..D8F2.
03:D5BF   8   8   LDA #$80
03:D5C1   8   8   TSB $1FDA         ; Set the same $80 mask consulted by portal subtype eight.
03:D5C4   8   8   JML $02D928       ; Release the actor.
```

### 03:D5C8

Forward dash effect parameters.

```asm
; Source    M   X   Instruction       Interpretation
03:D5C8   8   8   REP #$20
03:D5CA  16   8   LDA #$0018
03:D5CD  16   8   BRA $03:D5D4      ; Pass horizontal argument +24 to the shared helper.
```

### 03:D5CF

Reverse dash effect and common cadence.

```asm
; Source    M   X   Instruction       Interpretation
03:D5CF   8   8   REP #$20
03:D5D1  16   8   LDA #$FFF0        ; Use -16 for the reverse dash.
03:D5D4  16   8   STA $0000         ; Store the signed horizontal argument.
03:D5D7  16   8   LDA #$0018
03:D5DA  16   8   STA $0002         ; Set vertical argument +24.
03:D5DD  16   8   STZ $0004         ; Clear the third word.
03:D5E0  16   8   LDA #$00C0
03:D5E3  16   8   STA $0006         ; Set the fourth word to $C0.
03:D5E6  16   8   SEP #$20
03:D5E8   8   8   LDA $09CC
03:D5EB   8   8   AND #$03
03:D5ED   8   8   BNE $03:D5F3      ; Skip unless the frame counter is divisible by four.
03:D5EF   8   8   JSL $02DF8A       ; Request the effect.
03:D5F3   8   8   RTS
```

### 03:D5F4

Claw allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:D5F4   8   8   REP #$10
03:D5F6   8  16   JSL $02D8DE       ; $02:D8DE checks eight $40-byte records from $1318 through $14D8. All four factories receive M8/X16 with Z set on success.
```

### 03:D5FA

Claw-specific fields and common width reset.

```asm
; Source    M   X   Instruction       Interpretation
03:D5FA   8  16   BNE $03:D617      ; Failure exits without signaling the caller to wait for capacity.
03:D5FC   8  16   JSR $D664         ; Initialize the common projectile.
03:D5FF   8  16   LDA $16
03:D601   8  16   STA $0016,X       ; Repeat the owner field copy.
03:D604   8  16   LDA $11
03:D606   8  16   ORA $38
03:D608   8  16   STA $0011,X       ; Merge owner flags.
03:D60B   8  16   REP #$20
03:D60D  16  16   LDA $31
03:D60F  16  16   STA $0031,X       ; Copy the two-byte auxiliary descriptor.
03:D612  16  16   SEP #$20
03:D614   8  16   STZ $0037,X       ; Select role zero.
03:D617   8  16   SEP #$30          ; Return to byte widths for all role paths.
03:D619   8   8   RTS
```

### 03:D61A

Volley allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:D61A   8   8   REP #$10
03:D61C   8  16   JSL $02D8DE       ; Search the same pool and return M8/X16.
```

### 03:D620

Successful volley request.

```asm
; Source    M   X   Instruction       Interpretation
03:D620   8  16   BNE $03:D617      ; Failure bypasses the owner increment.
03:D622   8  16   JSR $D664         ; Initialize common fields.
03:D625   8  16   INC $3C           ; Increment the full owner byte, which also contains the attachment flag.
03:D627   8  16   LDA #$02
03:D629   8  16   STA $0037,X       ; Select role two.
03:D62C   8  16   BRA $03:D617      ; Reset widths.
```

### 03:D62E

Adjacent role-four factory.

```asm
; Source    M   X   Instruction       Interpretation
03:D62E   8   8   REP #$10
03:D630   8  16   JSL $02D8DE       ; Return M8/X16. No direct bank-$03 JSR to this entry was located.
```

### 03:D634

Role four, activation unresolved.

```asm
; Source    M   X   Instruction       Interpretation
03:D634   8  16   BNE $03:D617      ; Failure exits.
03:D636   8  16   JSR $D664         ; Initialize the common record.
03:D639   8  16   INC $3C           ; Increment the owner byte.
03:D63B   8  16   LDA #$04
03:D63D   8  16   STA $0037,X       ; Choose role four. The corresponding child handler immediately retires.
03:D640   8  16   BRA $03:D617      ; Reset widths.
```

### 03:D642

Reverse contact allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:D642   8   8   REP #$10
03:D644   8  16   JSL $02D8DE       ; Search the projectile pool and return M8/X16.
```

### 03:D648

Contact role starts at the player.

```asm
; Source    M   X   Instruction       Interpretation
03:D648   8  16   BNE $03:D617      ; Failure skips all initialization.
03:D64A   8  16   JSR $D664         ; Copy common fields.
03:D64D   8  16   LDA #$06
03:D64F   8  16   STA $0037,X       ; Choose role six.
03:D652   8  16   REP #$20
03:D654  16  16   LDA $09DD
03:D657  16  16   STA $0005,X       ; Replace the inherited integer X with player X.
03:D65A  16  16   LDA $09E0
03:D65D  16  16   STA $0008,X       ; Replace integer Y with player Y.
03:D660  16  16   SEP #$20
03:D662   8  16   BRA $03:D617      ; Restore widths.
```

### 03:D664

Shared type $24 initializer with X pointing at a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
03:D664   8  16   REP #$10
03:D666   8  16   INC $0000,X       ; Claim the status byte.
03:D669   8  16   LDA #$24
03:D66B   8  16   STA $000A,X       ; Set projectile ID $24.
03:D66E   8  16   STZ $0001,X       ; Clear mode.
03:D671   8  16   LDA $18
03:D673   8  16   STA $0018,X       ; Copy owner +$18.
03:D676   8  16   LDA $16
03:D678   8  16   STA $0016,X       ; Copy owner +$16.
03:D67B   8  16   LDA $11
03:D67D   8  16   ORA $38
03:D67F   8  16   STA $0011,X       ; Merge +$11 with the owner mask +$38.
03:D682   8  16   REP #$20
03:D684  16  16   LDA $05
03:D686  16  16   STA $0005,X       ; Copy integer X only.
03:D689  16  16   LDA $08
03:D68B  16  16   STA $0008,X       ; Copy integer Y only.
03:D68E  16  16   TDC
03:D68F  16  16   STA $0038,X       ; Save the owner direct page as a two-byte address at child +$38.
03:D692  16  16   SEP #$20          ; Return M8/X16.
03:D694   8  16   RTS
```

### 80:DCB9

Projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Byte registers follow $80:DC5F and $80:DCB3.
80:DCBB   8   8   ASL A             ; Double $24 to $48.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read the word at $80:F920.
```

### 80:F9ED

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9ED   8   8   JSL $08A7CA       ; Enter the child in bank $08.
80:F9F1   8   8   RTS
```

### 08:A7CA

Projectile mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A7CA   8   8   LDX $01
08:A7CC   8   8   JMP ($A7CF,X)     ; Index the child mode table with +$01.
```

### 08:A7DB

First child dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A7DB   8   8   LDA #$02
08:A7DD   8   8   STA $01           ; Set mode two.
08:A7DF   8   8   STZ $02           ; Zero local state and step before returning.
08:A7E1   8   8   STZ $03
08:A7E3   8   8   RTL
```

### 08:A7E4

Observe the published boss mode.

```asm
; Source    M   X   Instruction       Interpretation
08:A7E4   8   8   LDA $1F54
08:A7E7   8   8   CMP #$04
08:A7E9   8   8   BNE $08:A7F6      ; Mode other than four permits normal dispatch.
08:A7EB   8   8   LDA #$04
08:A7ED   8   8   STA $01           ; Mark child for removal.
08:A7EF   8   8   LDA #$06
08:A7F1   8   8   STA $37           ; Set role six before the shared cleanup checks boss mode again.
08:A7F3   8   8   JMP $AA52         ; Jump to removal.
```

### 08:A7F6

Role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A7F6   8   8   LDX $37
08:A7F8   8   8   JMP ($A7FB,X)     ; Use child +$37 as an even byte offset for claw, volley, unused and reverse-contact handlers.
```

### 08:A803

Claw update order.

```asm
; Source    M   X   Instruction       Interpretation
08:A803   8   8   LDX $03
08:A805   8   8   JSR ($A818,X)     ; Run the motion step.
08:A808   8   8   JSL $04CB74       ; Check weapons.
08:A80C   8   8   JSL $04CB31       ; Check player contact.
08:A810   8   8   JSL $04B94A       ; Advance the animation.
08:A814   8   8   JML $04BCA2       ; Finish through the shared effect service.
```

### 08:A81E

Resolve initial claw aim from the owner.

```asm
; Source    M   X   Instruction       Interpretation
08:A81E   8   8   REP #$10
08:A820   8  16   LDX $38           ; Read the owner address as a word.
08:A822   8  16   LDA $0035,X
08:A825   8  16   STA $35           ; Copy the latched height byte.
08:A827   8  16   SEP #$10
08:A829   8   8   BEQ $08:A839      ; Zero selects horizontal motion. SEP changed index width without overwriting Z.
08:A82B   8   8   LDA $11
08:A82D   8   8   BIT #$40
08:A82F   8   8   BEQ $08:A835      ; Clear facing selects the left diagonal.
08:A831   8   8   LDX #$10
08:A833   8   8   BRA $08:A845      ; Right diagonal selects offset $10.
```

### 08:A835

Left diagonal.

```asm
; Source    M   X   Instruction       Interpretation
08:A835   8   8   LDX #$70          ; Select vector offset $70.
08:A837   8   8   BRA $08:A845
```

### 08:A839

Horizontal pair.

```asm
; Source    M   X   Instruction       Interpretation
08:A839   8   8   LDA $11
08:A83B   8   8   BIT #$40
08:A83D   8   8   BEQ $08:A843      ; Left uses $60.
08:A83F   8   8   LDX #$20
08:A841   8   8   BRA $08:A845      ; Right uses $20.
```

### 08:A843

Set up the detached claw.

```asm
; Source    M   X   Instruction       Interpretation
08:A843   8   8   LDX #$60
08:A845   8   8   REP #$20
08:A847  16   8   LDA $06E18E,X     ; Read the vector from explicit bank $06 and double each signed component.
08:A84B  16   8   ASL A
08:A84C  16   8   STA $1A           ; Store X, either plus or minus 722 diagonal or 1024 horizontal subpixels.
08:A84E  16   8   LDA $06E190,X
08:A852  16   8   ASL A
08:A853  16   8   STA $1C           ; Store native Y, +722 for diagonal or zero for horizontal.
08:A855  16   8   LDA #$EF74
08:A858  16   8   STA $20           ; Set the claw descriptor.
08:A85A  16   8   LDA #$F128
08:A85D  16   8   STA $31           ; Set its auxiliary descriptor.
08:A85F  16   8   SEP #$20
08:A861   8   8   LDA #$40
08:A863   8   8   TSB $00           ; Set status bit 6.
08:A865   8   8   STZ $3A           ; Reset outward count.
08:A867   8   8   LDA #$02
08:A869   8   8   STA $03           ; Advance to outbound flight.
08:A86B   8   8   LDA #$04
08:A86D   8   8   STA $26           ; Set contact damage four.
08:A86F   8   8   STA $27           ; Set HP four.
08:A871   8   8   LDA #$0D
08:A873   8   8   STA $28           ; Set receiver $0D.
08:A875   8   8   LDA $35
08:A877   8   8   CLC
08:A878   8   8   ADC #$08
08:A87A   8   8   JSL $04B967       ; Select from the saved aim.
08:A87E   8   8   JSL $02D636       ; Submit the initial position.
08:A882   8   8   RTS
```

### 08:A883

Count each outbound move including the first impact.

```asm
; Source    M   X   Instruction       Interpretation
08:A883   8   8   INC $3A           ; Increment before movement.
08:A885   8   8   JSL $02D78E       ; Move both axes.
08:A889   8   8   JSL $04C0F7       ; Resolve terrain.
08:A88D   8   8   LDA $2B
08:A88F   8   8   BEQ $08:A8B2      ; With zero contact flags just submit.
08:A891   8   8   REP #$20
08:A893  16   8   LDA $1A
08:A895  16   8   EOR #$FFFF
08:A898  16   8   INC A
08:A899  16   8   STA $1A           ; Store the arithmetic negation of X.
08:A89B  16   8   LDA $1C
08:A89D  16   8   EOR #$FFFF
08:A8A0  16   8   INC A
08:A8A1  16   8   STA $1C           ; Negate Y similarly.
08:A8A3  16   8   SEP #$20
08:A8A5   8   8   LDA $35
08:A8A7   8   8   CLC
08:A8A8   8   8   ADC #$07
08:A8AA   8   8   JSL $04B967       ; Change to the return sequence.
08:A8AE   8   8   LDA #$04
08:A8B0   8   8   STA $03           ; Select return phase four.
08:A8B2   8   8   JSL $02D636       ; Submit the corrected position.
08:A8B6   8   8   RTS
```

### 08:A8B7

Return flight.

```asm
; Source    M   X   Instruction       Interpretation
08:A8B7   8   8   DEC $3A
08:A8B9   8   8   BEQ $08:A8C1      ; Decrement before moving. Count one attaches without an extra move.
08:A8BB   8   8   JSL $02D78E       ; Move only with a remainder.
08:A8BF   8   8   BRA $08:A8D8      ; Continue to display submission.
```

### 08:A8C1

Signal the owner on return.

```asm
; Source    M   X   Instruction       Interpretation
08:A8C1   8   8   LDA #$04
08:A8C3   8   8   STA $01           ; Mark the projectile for removal.
08:A8C5   8   8   STZ $02           ; Clear child state and step.
08:A8C7   8   8   STZ $03
08:A8C9   8   8   REP #$10
08:A8CB   8  16   LDX $38           ; Recover the stored owner address.
08:A8CD   8  16   LDA $003C,X
08:A8D0   8  16   ORA #$80          ; Preserve lower bits while setting bit 7.
08:A8D2   8  16   STA $003C,X       ; Write the owner byte consumed by $03:D487. No owner-ID comparison occurs here.
08:A8D5   8  16   SEP #$10          ; Restore byte indexes.
08:A8D7   8   8   RTS
```

### 08:A8D8

Returning display.

```asm
; Source    M   X   Instruction       Interpretation
08:A8D8   8   8   JSL $02D636       ; Submit the moved claw.
08:A8DC   8   8   RTS
```

### 08:A8DD

Volley update.

```asm
; Source    M   X   Instruction       Interpretation
08:A8DD   8   8   LDX $03
08:A8DF   8   8   JSR ($A8EA,X)     ; Dispatch five step words through $A8EA.
08:A8E2   8   8   JSL $02D636       ; Submit after the handler.
08:A8E6   8   8   JML $04B94A       ; Tail call the animation clock.
```

### 08:A984

Aimed volley exits.

```asm
; Source    M   X   Instruction       Interpretation
08:A984   8   8   JSL $02D78E       ; Move first.
08:A988   8   8   LDA $0E
08:A98A   8   8   BNE $08:A993      ; A nonzero previous display byte keeps it alive.
08:A98C   8   8   LDA #$04
08:A98E   8   8   STA $01           ; Mark for removal.
08:A990   8   8   JMP $AA78         ; Release one owner count.
```

### 08:A993

Retained aimed shot.

```asm
; Source    M   X   Instruction       Interpretation
08:A993   8   8   RTS               ; Return for display.
```

### 08:A9BC

Vertical carrying termination.

```asm
; Source    M   X   Instruction       Interpretation
08:A9BC   8   8   LDA #$04
08:A9BE   8   8   STA $01           ; Mark for removal.
08:A9C0   8   8   JMP $AA78         ; Decrement the shared owner count.
```

### 08:A9E1

Unused role-four handler.

```asm
; Source    M   X   Instruction       Interpretation
08:A9E1   8   8   JML $02D933       ; Tail jump directly to slot clearing.
```

### 08:A9E5

Reverse dash contact child.

```asm
; Source    M   X   Instruction       Interpretation
08:A9E5   8   8   LDX $03
08:A9E7   8   8   JMP ($A9EA,X)     ; Dispatch initialization and horizontal carry by child step.
```

### 08:A9EE

Contact initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:A9EE   8   8   REP #$20
08:A9F0  16   8   LDA #$EF7E
08:A9F3  16   8   STA $20           ; Install the contact descriptor.
08:A9F5  16   8   SEP #$20
08:A9F7   8   8   LDA $11
08:A9F9   8   8   BIT #$40
08:A9FB   8   8   BEQ $08:AA01      ; Facing clear selects positive speed.
08:A9FD   8   8   LDA #$FC
08:A9FF   8   8   BRA $08:AA03      ; Otherwise move left four.
```

### 08:AA01

Start the carrier interaction.

```asm
; Source    M   X   Instruction       Interpretation
08:AA01   8   8   LDA #$04
08:AA03   8   8   STA $1B           ; Set signed integer X speed.
08:AA05   8   8   STZ $1A           ; Clear its fraction.
08:AA07   8   8   LDA #$06
08:AA09   8   8   STA $26           ; Set damage six.
08:AA0B   8   8   LDA #$02
08:AA0D   8   8   STA $03           ; Select carry step two.
08:AA0F   8   8   DEC $22           ; Decrement the low previous-X byte.
08:AA11   8   8   JSL $04C0F7       ; Probe terrain before capture.
08:AA15   8   8   LDA $2B
08:AA17   8   8   BIT #$03
08:AA19   8   8   BNE $08:AA3F      ; Side contact skips capture entirely.
08:AA1B   8   8   JML $04D034       ; Tail call player capture.
```

### 08:AA1F

Carry the player until side contact.

```asm
; Source    M   X   Instruction       Interpretation
08:AA1F   8   8   JSL $02D7F3       ; Move horizontally.
08:AA23   8   8   REP #$20
08:AA25  16   8   LDA $05
08:AA27  16   8   STA $09DD         ; Copy child X into the player.
08:AA2A  16   8   LDA $08
08:AA2C  16   8   STA $09E0         ; Copy Y before terrain response.
08:AA2F  16   8   SEP #$20
08:AA31   8   8   JSL $04C0F7       ; Probe the new position.
08:AA35   8   8   LDA $2B
08:AA37   8   8   BIT #$03
08:AA39   8   8   BEQ $08:AA51      ; Continue while both side bits are clear.
08:AA3B   8   8   JSL $04D0C0       ; Release the player.
08:AA3F   8   8   LDA #$04
08:AA41   8   8   STA $01           ; Schedule removal.
08:AA43   8   8   LDA #$01
08:AA45   8   8   STA $27           ; Set child HP one.
08:AA47   8   8   LDA #$81
08:AA49   8   8   STA $0E           ; Set display byte $81 for the damage call.
08:AA4B   8   8   JSL $04CD6A       ; Apply contact damage.
08:AA4F   8   8   STZ $0E           ; Clear display.
08:AA51   8   8   RTL
```

### 08:AA52

Route end-of-life cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:AA52   8   8   LDA $1F54
08:AA55   8   8   CMP #$04
08:AA57   8   8   BNE $08:AA5D      ; Boss mode four overrides normal cleanup.
08:AA59   8   8   LDA #$08
08:AA5B   8   8   STA $37           ; Select offset eight for boss defeat.
08:AA5D   8   8   LDX $37
08:AA5F   8   8   JMP ($AA62,X)     ; Dispatch the cleanup role table.
```

### 08:AA6C

Simple release.

```asm
; Source    M   X   Instruction       Interpretation
08:AA6C   8   8   JML $02D933       ; Clear the child directly.
```

### 08:AA70

Effect before release.

```asm
; Source    M   X   Instruction       Interpretation
08:AA70   8   8   JSL $04D6E0       ; Request a final effect.
08:AA74   8   8   JML $02D933       ; Clear the slot.
```

### 08:AA78

Release a volley reference.

```asm
; Source    M   X   Instruction       Interpretation
08:AA78   8   8   REP #$10
08:AA7A   8  16   LDX $38           ; Read the saved owner address.
08:AA7C   8  16   LDA $003C,X
08:AA7F   8  16   AND #$7F          ; Check the low seven bits independent of attachment.
08:AA81   8  16   BEQ $08:AA86      ; Skip decrement at zero, protecting the high bit.
08:AA83   8  16   DEC $003C,X       ; Decrement the packed owner byte.
08:AA86   8  16   SEP #$10          ; Restore byte indexes.
08:AA88   8   8   RTS
```

### 80:DB00

Portal dispatch uses the separate type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB00   8   8   LDA $0A           ; Read item ID $0D in byte mode. The item scan at $80:DAC2 starts at $1518 with $30-byte records and selects byte registers before dispatch.
80:DB02   8   8   ASL A             ; Double the ID to $1A.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Index the bank-$80 item table.
```

### 80:F504

Portal bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F504   8   8   JSL $01EBB8       ; Call the bank-$01 item controller.
80:F508   8   8   RTS
```

### 01:EBB8

Initialize the portal.

```asm
; Source    M   X   Instruction       Interpretation
01:EBB8   8   8   LDX $01
01:EBBA   8   8   BNE $01:EBFE      ; A previously initialized item dispatches its step.
01:EBBC   8   8   INC $01           ; Set the initialization latch.
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; Install collision descriptor $D846.
01:EBC5  16   8   SEP #$20
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A
01:EBCB   8   8   BNE $01:EBF3      ; ID $0D skips the separate $1A route.
```

### 01:EBE6

Previously cleared portal.

```asm
; Source    M   X   Instruction       Interpretation
01:EBE6   8   8   JML $02D928       ; Retire directly.
```

### 01:EBF3

Initial clear-mask check.

```asm
; Source    M   X   Instruction       Interpretation
01:EBF3   8   8   LDX $0B           ; Use subtype as a byte index without subtracting one here.
01:EBF5   8   8   LDA $D849,X       ; Subtype eight reads $06:D851 = $80.
01:EBF8   8   8   BIT $1FDA
01:EBFB   8   8   BNE $01:EBE6      ; The corresponding bit in $1FDA retires the item.
01:EBFD   8   8   RTL
```

### 01:EBFE

Four portal steps.

```asm
; Source    M   X   Instruction       Interpretation
01:EBFE   8   8   LDX $02
01:EC00   8   8   JMP ($EC03,X)     ; Even byte offsets select contact, grounding, buildup and transfer.
```

### 01:EC0B

Require an available room and player overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:EC0B   8   8   LDX $0B
01:EC0D   8   8   LDA $D849,X
01:EC10   8   8   BIT $1FDA
01:EC13   8   8   BNE $01:EC4B      ; Recheck the completion mask every waiting update.
01:EC15   8   8   LDA $0A60
01:EC18   8   8   BNE $01:EC4B      ; Nonzero $0A60 blocks interaction.
01:EC1A   8   8   REP #$10
01:EC1C   8  16   LDX #$09D8
01:EC1F   8  16   JSL $04CC5C       ; Test the player at $09D8 with word indexes.
01:EC23   8  16   SEP #$10
01:EC25   8   8   BCC $01:EC4B      ; Return on no overlap.
01:EC27   8   8   LDA $0A
01:EC29   8   8   CMP #$1A
01:EC2B   8   8   BNE $01:EC35      ; ID $0D skips the $1A-specific character gate.
01:EC2D   8   8   LDA $0A8E
01:EC30   8   8   BNE $01:EC4B
01:EC32   8   8   INC $1F4F
01:EC35   8   8   LDA #$02
01:EC37   8   8   STA $02           ; Select grounding step.
01:EC39   8   8   REP #$20
01:EC3B  16   8   LDA $05
01:EC3D  16   8   STA $09DD         ; Center the player integer X on the portal.
01:EC40  16   8   LDA $08
01:EC42  16   8   STA $09E0         ; Replace integer Y as well.
01:EC45  16   8   SEP #$20
01:EC47   8   8   JSL $04D1CA       ; Request the player lock.
01:EC4B   8   8   RTL
```

### 01:EC4C

Anchor both camera limits.

```asm
; Source    M   X   Instruction       Interpretation
01:EC4C   8   8   LDA $0A03
01:EC4F   8   8   BIT #$04
01:EC51   8   8   BEQ $01:EC71      ; Wait for player ground bit 2.
01:EC53   8   8   LDA $0A
01:EC55   8   8   CMP #$1A
01:EC57   8   8   BNE $01:EC5E      ; This ID skips the $1A-only write.
01:EC59   8   8   LDA #$02
01:EC5B   8   8   TSB $1F5D
01:EC5E   8   8   LDA #$04
01:EC60   8   8   STA $02           ; Select buildup.
01:EC62   8   8   STZ $26           ; Reset displacement counter.
01:EC64   8   8   REP #$20
01:EC66  16   8   LDA $1E5D
01:EC69  16   8   STA $1E6E         ; Copy camera X into the first limit.
01:EC6C  16   8   STA $1E70         ; Set the second limit equal to it.
01:EC6F  16   8   SEP #$20
01:EC71   8   8   RTL
```

### 01:EC72

First 24-update interval.

```asm
; Source    M   X   Instruction       Interpretation
01:EC72   8   8   INC $26           ; Increment amplitude before testing.
01:EC74   8   8   LDA $26
01:EC76   8   8   CMP #$18
01:EC78   8   8   BCC $01:EC8D      ; Before 24 apply alternating displacement.
01:EC7A   8   8   LDA #$06
01:EC7C   8   8   STA $02           ; Select transfer step.
01:EC7E   8   8   LDA #$18
01:EC80   8   8   STA $10           ; Initialize a second counter to 24.
01:EC82   8   8   JSL $04D19E       ; Request the player transition.
01:EC86   8   8   INC $0A07         ; Increment $0A07.
01:EC89   8   8   STZ $09E6         ; Clear $09E6.
01:EC8C   8   8   RTL
```

### 01:EC8D

Oscillate about the portal center.

```asm
; Source    M   X   Instruction       Interpretation
01:EC8D   8   8   REP #$20
01:EC8F  16   8   LDA $26
01:EC91  16   8   AND #$00FF        ; Keep only the amplitude byte.
01:EC94  16   8   STA $0000         ; Store positive displacement.
01:EC97  16   8   LDA $09CC
01:EC9A  16   8   LSR A
01:EC9B  16   8   BCC $01:ECA7      ; An even global tick keeps the positive sign.
01:EC9D  16   8   LDA $0000
01:ECA0  16   8   EOR #$FFFF
01:ECA3  16   8   INC A
01:ECA4  16   8   STA $0000         ; Negate the displacement on odd ticks.
01:ECA7  16   8   LDA $0000
01:ECAA  16   8   CLC
01:ECAB  16   8   ADC $05
01:ECAD  16   8   STA $09DD         ; Write portal X plus displacement. During the second interval +$26 remains 24.
01:ECB0  16   8   SEP #$20
01:ECB2   8   8   RTL
```

### 01:ECB3

Commit room selector and checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:ECB3   8   8   DEC $10
01:ECB5   8   8   BNE $01:EC8D      ; A nonzero remaining count takes the same displacement path.
01:ECB7   8   8   LDX $0B
01:ECB9   8   8   DEX               ; Convert subtype eight to zero-based index seven.
01:ECBA   8   8   LDA $D86A,X       ; Read checkpoint six from $06:D871.
01:ECBD   8   8   STA $1FB5         ; Write it to the current checkpoint byte.
01:ECC0   8   8   LDA $D876,X       ; Read selector nine from $06:D87D.
01:ECC3   8   8   STA $1FE0         ; Write the exact byte required at $03:D090.
01:ECC6   8   8   LDA #$80
01:ECC8   8   8   STA $1F36         ; Request transition $80.
01:ECCB   8   8   RTL
```

### 00:E601

The shared checkpoint resolver uses two offsets relative to the same base.

```asm
; Source    M   X   Instruction       Interpretation
00:E601   8  16   REP #$20          ; The caller at $00:E5CF sets word indexes. Select word A.
00:E603  16  16   LDA $1FB5
00:E606  16  16   AND #$00FF
00:E609  16  16   ASL A             ; Double checkpoint six to $0C.
00:E60A  16  16   STA $0000         ; Save the byte displacement.
00:E60D  16  16   LDA $1FAE         ; Read the stage and mask off the adjacent byte.
00:E610  16  16   AND #$00FF
00:E613  16  16   ASL A
00:E614  16  16   TAX
00:E615  16  16   LDA $A8E4,X       ; $06:A8FC supplies $006E for stage $0C.
00:E618  16  16   CLC
00:E619  16  16   ADC $0000         ; Add $000C to obtain $007A.
00:E61C  16  16   TAX
00:E61D  16  16   LDA $A8E4,X       ; $06:A95E supplies $0648, the offset of the 32-byte record at $06:AF2C.
00:E620  16  16   TAX               ; Return that displacement in word X. The data is relative to $06:A8E4.
00:E621  16  16   SEP #$20
00:E623   8  16   RTS
```

### 00:E5CD

Player-side use of the checkpoint offset.

```asm
; Source    M   X   Instruction       Interpretation
00:E5CD   8   8   SEP #$20          ; Status was saved at $00:E5CC. The next two instructions establish M8/X16 irrespective of entry widths.
00:E5CF   8   8   REP #$10
00:E5D1   8  16   JSR $E601         ; Obtain the record displacement.
00:E5D4   8  16   LDA $A901,X
00:E5D7   8  16   STA $64           ; Copy record byte 29.
00:E5D9   8  16   LDA $A902,X
00:E5DC   8  16   STA $69           ; Copy record byte 30.
00:E5DE   8  16   REP #$20
00:E5E0  16  16   LDA $A8E8,X
00:E5E3  16  16   STA $05           ; Write player X from record offset four.
00:E5E5  16  16   LDA $A8EA,X
00:E5E8  16  16   STA $08           ; Write Y from offset six.
00:E5EA  16  16   PLP               ; Restore caller widths before RTL.
```

### 08:A8F4

Initialize a volley child.

```asm
; Source    M   X   Instruction       Interpretation
08:A8F4   8   8   REP #$20
08:A8F6  16   8   STZ $1C           ; Clear both speed words.
08:A8F8  16   8   STZ $1A
08:A8FA  16   8   LDA #$EF88
08:A8FD  16   8   STA $20           ; Set collision descriptor.
08:A8FF  16   8   SEP #$20
08:A901   8   8   LDA #$01
08:A903   8   8   STA $2F           ; Set +$2F to one.
08:A905   8   8   LDA $11
08:A907   8   8   BIT #$40
08:A909   8   8   BEQ $08:A90F      ; Choose sign by facing.
08:A90B   8   8   LDA #$04
08:A90D   8   8   BRA $08:A911      ; Right starts at four.
```

### 08:A90F

Start horizontal travel.

```asm
; Source    M   X   Instruction       Interpretation
08:A90F   8   8   LDA #$FC
08:A911   8   8   STA $1B           ; Write signed X integer speed.
08:A913   8   8   LDA #$08
08:A915   8   8   STA $3B           ; Set eight terrain contacts.
08:A917   8   8   STZ $3C
08:A919   8   8   STZ $3C           ; The second consecutive STZ also targets +$3C.
08:A91B   8   8   LDA #$02
08:A91D   8   8   STA $28           ; Set receiver two.
08:A91F   8   8   LDA #$02
08:A921   8   8   STA $03           ; Select step two.
08:A923   8   8   LDA #$10
08:A925   8   8   JSL $04B967       ; Start the shot selector.
08:A929   8   8   RTS
```

### 08:A92A

Probe player before horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
08:A92A   8   8   REP #$10
08:A92C   8  16   LDX #$09D8
08:A92F   8  16   JSL $04CC5C       ; Test overlap with word X.
08:A933   8  16   SEP #$10
08:A935   8   8   BCC $08:A93E      ; No contact enters bounce movement.
08:A937   8   8   LDA #$06
08:A939   8   8   STA $03           ; On overlap select step six.
08:A93B   8   8   STZ $3B           ; Clear remaining bounces.
08:A93D   8   8   RTS
```

### 08:A93E

Consume one bounce per terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
08:A93E   8   8   JSL $02D78E       ; Move first.
08:A942   8   8   LDA $3B
08:A944   8   8   BEQ $08:A954      ; A zero-at-entry counter now selects aiming.
08:A946   8   8   JSL $04C0F7       ; Probe terrain.
08:A94A   8   8   LDA $2B
08:A94C   8   8   BEQ $08:A953      ; Skip on zero flags.
08:A94E   8   8   DEC $3B           ; Decrement before changing direction.
08:A950   8   8   JSR $AA89         ; Select the direction response.
08:A953   8   8   RTS
```

### 08:A954

Switch to aimed motion.

```asm
; Source    M   X   Instruction       Interpretation
08:A954   8   8   JSL $04D308       ; Read the direction index.
08:A958   8   8   ASL A             ; Multiply by four to index two signed words.
08:A959   8   8   ASL A
08:A95A   8   8   TAX
08:A95B   8   8   REP #$20
08:A95D  16   8   LDA $E18E,X
08:A960  16   8   ASL A
08:A961  16   8   STA $1A           ; Write doubled X velocity.
08:A963  16   8   LDA $E190,X
08:A966  16   8   ASL A
08:A967  16   8   STA $1C           ; Write doubled native Y velocity.
08:A969  16   8   SEP #$20
08:A96B   8   8   LDA #$04
08:A96D   8   8   STA $03           ; Select aimed travel.
08:A96F   8   8   RTS
```

### 08:A970

Aimed hit test.

```asm
; Source    M   X   Instruction       Interpretation
08:A970   8   8   REP #$10
08:A972   8  16   LDX #$09D8
08:A975   8  16   JSL $04CC5C       ; Check overlap before integrating.
08:A979   8  16   SEP #$10
08:A97B   8   8   BCC $08:A984      ; No contact enters the prior-visibility test.
08:A97D   8   8   LDA #$06
08:A97F   8   8   STA $03           ; Select carrying setup.
08:A981   8   8   STZ $3B           ; Clear the counter.
08:A983   8   8   RTS
```

### 08:A994

Attach the volley below the player.

```asm
; Source    M   X   Instruction       Interpretation
08:A994   8   8   REP #$20
08:A996  16   8   LDA $09DD
08:A999  16   8   STA $05           ; Use integer player X.
08:A99B  16   8   LDA $09E0
08:A99E  16   8   CLC
08:A99F  16   8   ADC #$000E
08:A9A2  16   8   STA $08           ; Set Y 14 pixels below the player.
08:A9A4  16   8   STZ $1A           ; Zero X speed.
08:A9A6  16   8   LDA #$0100
08:A9A9  16   8   STA $1C           ; Set native Y speed to one.
08:A9AB  16   8   SEP #$20
08:A9AD   8   8   LDA $08
08:A9AF   8   8   CMP #$A8
08:A9B1   8   8   BCS $08:A9BC      ; Retire at local Y $A8 or greater.
08:A9B3   8   8   LDA #$40
08:A9B5   8   8   STA $1E           ; Set acceleration $40.
08:A9B7   8   8   LDA #$08
08:A9B9   8   8   STA $03           ; Select step eight.
08:A9BB   8   8   RTS
```

### 08:A9C4

Vertical carry and release threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:A9C4   8   8   JSL $02D6F8       ; Advance with acceleration.
08:A9C8   8   8   LDA $08
08:A9CA   8   8   CMP #$A8
08:A9CC   8   8   BCS $08:A9BC      ; Test local Y before writing the player.
08:A9CE   8   8   REP #$20
08:A9D0  16   8   LDA $05
08:A9D2  16   8   STA $09DD         ; Copy integer X.
08:A9D5  16   8   LDA $08
08:A9D7  16   8   SEC
08:A9D8  16   8   SBC #$000E
08:A9DB  16   8   STA $09E0         ; Set player Y to child Y minus 14.
08:A9DE  16   8   SEP #$20
08:A9E0   8   8   RTS
```

### 08:AA89

Bounce direction dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:AA89   8   8   LDA $3C
08:AA8B   8   8   AND #$06          ; Mask the direction offset with six. The reviewed paths write zero then two.
08:AA8D   8   8   TAX
08:AA8E   8   8   LDA $2B
08:AA90   8   8   JMP ($AA94,X)     ; Dispatch with terrain flags still in A.
```

### 08:AA93

No direction change.

```asm
; Source    M   X   Instruction       Interpretation
08:AA93   8   8   RTS               ; Return to the projectile step.
```

### 08:AA98

First horizontal obstruction.

```asm
; Source    M   X   Instruction       Interpretation
08:AA98   8   8   BIT #$03
08:AA9A   8   8   BEQ $08:AA93      ; Ignore non-side contact here.
08:AA9C   8   8   INC $3C           ; Two increments advance the response offset by two.
08:AA9E   8   8   INC $3C
08:AAA0   8   8   STZ $1B           ; Clear the integer X speed.
08:AAA2   8   8   LDA #$04
08:AAA4   8   8   STA $1D           ; Set upward speed four.
08:AAA6   8   8   RTS
```

### 08:AAA7

Vertical obstructions.

```asm
; Source    M   X   Instruction       Interpretation
08:AAA7   8   8   BIT #$04
08:AAA9   8   8   BNE $08:AAA0      ; Floor contact selects upward speed.
08:AAAB   8   8   BIT #$08
08:AAAD   8   8   BEQ $08:AA93      ; Return if no ceiling either.
08:AAAF   8   8   STZ $1B           ; Clear integer X speed.
08:AAB1   8   8   LDA #$FC
08:AAB3   8   8   STA $1D           ; Set downward speed four.
08:AAB5   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/bosses/X3.md`
- `docs/bosses/review/X3-CrushCrawfish.md`
- `docs/bosses/encounters/X3-CrushCrawfish.md`
- `docs/bosses/review/crush-crawfish/README.md`
- `docs/bosses/review/crush-crawfish/Contact.md`
- `docs/bosses/review/crush-crawfish/Projectile.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/CrushCrawfish.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishProjectileControl.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`
- `tools/parity/native_checkpoints.py`

## Open questions

- XSharp.Bosses.X3/Module.cs explicitly rejects stage 12 for ID $54. The controller accepts Gauntlet and SelectedForRematch inputs, but the ordinary host does not supply this transfer. In 12.xlevel the native portal is present without an entity at (1112,1298). The default checkpoint list has IDs 0, 1 and 2. The physical record $06:AF2C resolves to player (2864,1024), camera (2816,1024) and both horizontal limits 2816. A static route does not prove gameplay activation.
- The host exposes ClawReturned and a Boolean ClawAttached. The native byte at +$3C also receives volley increments and guarded decrements. No direct JSR to the role-four factory was found in bank $03. No alternate entry or runtime role-four spawn is asserted.
- The reviewed body omits optional command requests and does not establish the producers of auxiliary modes six through ten. External defeat task timing, projectile scheduling, input alignment and original full-scene parity remain unverified. No runtime test was run.
