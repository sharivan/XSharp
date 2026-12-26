# X2 — Serges floor hazard and five-position reservation mask

X2 USA. Type 3 $36 can allocate Serges $56. His combat offset $04 selects a floor hazard in the separate $1318 pool. The owner reserves one of five screen-relative positions, then attempts ID $25. The child checks terrain before gravity, runs two landed sequences, and queues even on its last active dispatch. Owner state four or a nonzero collision result schedules retirement. The next dispatch requests an effect, clears one owner bit and releases the record.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hazard $25, D at $1318 + $40 times slot | +$00 | 1 | Active byte set through the allocated X pointer. | `29:9EBF`, `80:D162`, `00:DB69` |
| Hazard $25, D at $1318 + $40 times slot | +$01 | 1 | Even offset zero initializes, two updates and four retires. | `29:9FF4`, `29:A001`, `29:A06B`, `00:DB69` |
| Hazard $25, D at $1318 + $40 times slot | +$02 | 1 | Phase zero falls, two waits for a marker and four advances continuously. Cleared on release. | `29:A058`, `29:A083`, `29:A091`, `00:DB6B` |
| Hazard $25, D at $1318 + $40 times slot | +$05 | 2 | Integer X initialized from the current camera and saved position index, replacing the copied owner X. | `08:E2D6`, `29:A02C`, `29:A02F` |
| Hazard $25, D at $1318 + $40 times slot | +$08 | 2 | Integer Y copied from owner, then shifted down sixteen. Fractions are retained. | `08:E2DB`, `29:A01F` |
| Hazard $25, D at $1318 + $40 times slot | +$0A | 1 | Pool ID $25 staged in scratch and copied on allocation. | `29:9EB4`, `29:9EC5`, `80:D1BA` |
| Hazard $25, D at $1318 + $40 times slot | +$0C | 2 | Low RAM owner address copied from TDC, used directly for state and mask. | `29:9ED4`, `29:A04D`, `29:A0A1` |
| Hazard $25, D at $1318 + $40 times slot | +$0E | 1 | Visibility flags used by the weapon scan and updated by the queue. | `08:D7A8`, `00:D87B`, `00:D882` |
| Hazard $25, D at $1318 + $40 times slot | +$0F | 1 | Old sequence flag bit seven is tested in phase two. | `08:C6CD`, `29:A08B`, `29:A08D` |
| Hazard $25, D at $1318 + $40 times slot | +$11 | 1 | Flags copied then changed to (flags AND $F1) OR $0A. | `08:E2CB`, `29:9EE4` |
| Hazard $25, D at $1318 + $40 times slot | +$12 | 1 | Queue offset four. | `29:A008`, `00:D886` |
| Hazard $25, D at $1318 + $40 times slot | +$13 | 1 | Duration decremented on landed updates. No sequence advance during falling. | `08:C6C7`, `08:C677`, `29:A098` |
| Hazard $25, D at $1318 + $40 times slot | +$14 | 2 | Sequence cursor for group $7C. Ten starts at $2F:BFA5 and eleven at $2F:BFB3. | `29:A047`, `29:A095`, `08:C6C1` |
| Hazard $25, D at $1318 + $40 times slot | +$16 | 1 | Group $7C shared with the owner placement action. | `29:A043`, `08:C697` |
| Hazard $25, D at $1318 + $40 times slot | +$1A | 2 | VX starts at zero. | `29:A031`, `00:D936` |
| Hazard $25, D at $1318 + $40 times slot | +$1C | 2 | VY starts at zero. Gravity subtracts 64 subpixels per motion update. | `29:A033`, `00:D928`, `00:D9CA` |
| Hazard $25, D at $1318 + $40 times slot | +$1E | 2 | Vertical and horizontal magnitudes $40 and zero. | `29:A038`, `00:D91D`, `00:D92B` |
| Hazard $25, D at $1318 + $40 times slot | +$20 | 2 | Near descriptor $06:D8DF. Contact center offsets zero, radii six and four. | `29:A03D`, `08:CD62`, `08:D7BB` |
| Hazard $25, D at $1318 + $40 times slot | +$26 | 1 | Player contact damage four before modifiers. | `29:A010`, `29:A063` |
| Hazard $25, D at $1318 + $40 times slot | +$27 | 1 | Starts at 127. Even a nonlethal weapon response of one schedules release. | `29:A014`, `08:DB09`, `29:A061` |
| Hazard $25, D at $1318 + $40 times slot | +$28 | 1 | Row three at $06:F4C8. Of 38 columns, 37 are positive numeric values and one is control $80. | `29:A00C`, `08:DAB2`, `08:DAB9`, `08:DAD4` |
| Hazard $25, D at $1318 + $40 times slot | +$2B | 1 | Floor mask $04 ends falling before the next integration. | `08:D199`, `29:A07B`, `29:A07D` |
| Hazard $25, D at $1318 + $40 times slot | +$30 | 1 | Zero enables interaction. | `29:A016`, `08:D7A4` |
| Hazard $25, D at $1318 + $40 times slot | +$38 | 1 | Position 0..4 indexes a word offset table and a byte mask table. | `29:9ECA`, `29:A021`, `29:A0AC` |
| Serges $56 role zero, D | +$01 | 1 | State four is the exact child exit gate. | `29:9C08`, `29:A04F`, `29:A052` |
| Serges $56 role zero, D | +$02 | 1 | Combat action two travels. Four attempts a reservation. | `29:9BEB`, `29:9EA7`, `29:A290` |
| Serges $56 role zero, D | +$33 | 1 | Travel countdown 16..79. | `29:9CA1`, `29:9CAC` |
| Serges $56 role zero, D | +$38 | 1 | Selected position. Copied to the child. | `29:9E9D`, `29:9CD2`, `29:9EC8` |
| Serges $56 role zero, D | +$39 | 1 | Five occupied bits. Reset on setup, reserved before allocation and cleared by the matching child. | `29:9B1C`, `29:9EA3`, `29:9CD7`, `29:A0A3`, `29:A0B8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue offset four. Up to 32 record addresses. |
| `04:B798` | `E8 BB` | `04` | `04:BBE8` | `04:B797` | Nonzero takes a different path. |
| `04:B79F` | `A9 B7` | `04` | `04:B7A9` | `04:B79C` | Main state zero of stage selector. |
| `04:B7AE` | `C0 B7` | `04` | `04:B7C0` | `04:B7AB` | Initial match. |
| `04:B7B0` | `EB B7` | `04` | `04:B7EB` | `04:B7AB` | Recheck when ready. |
| `04:B7C5` | `DD DC 08` | encoded | `08:DCDD` | `04:B7C4` | Start initial selection. |
| `04:B7CE` | `69 BE 04` | encoded | `04:BE69` | `04:B7CD` | Find the first matching stage nibble. |
| `04:B7D7` | `5C DB 00` | encoded | `00:DB5C` | `04:B7D6` | No match releases the stage actor. |
| `04:B7E8` | `18 AD 00` | encoded | `00:AD18` | `04:B7E7` | Transfer to shared loader. |
| `04:B7F1` | `69 BE 04` | encoded | `04:BE69` | `04:B7F0` | Recheck stage assignment. |
| `04:B7FB` | `04 B8` | `04` | `04:B804` | `04:B7F6` | Doubled index two for the second matching slot. |
| `04:B811` | `E5 DA 00` | encoded | `00:DAE5` | `04:B810` | $0D18 pool. Returns A8 X16. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Run horizontal pass. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Run vertical pass. |
| `08:D19C` | `A9 D5` | `08` | `08:D5A9` | `08:D19B` | Floor result from the vertical probe. |
| `08:D19F` | `A8 CE` | `08` | `08:CEA8` | `08:D19E` | Floor result from the vertical probe. |
| `08:D1A7` | `A8 CE` | `08` | `08:CEA8` | `08:D1A6` | Finish the probe. |
| `08:D1AA` | `2A D2` | `08` | `08:D22A` | `08:D18E` | Example vertical dispatch word for tile class zero. Other terrain classes vary. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Test overlap. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Use only the first overlap. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Numeric damage path. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Numeric damage path. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Return the status byte. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Control $80 has masked index zero. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Column seven special response. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Probe forty slots in the $1818 pool. |
| `08:E0F4` | `1E 85 00` | encoded | `00:851E` | `08:E0F3` | Issue a shared command independent of allocation. |
| `29:9AE0` | `E6 9A` | `29` | `29:9AE6` | `29:9ADD` | Serges role zero. |
| `29:9AEB` | `F3 9A` | `29` | `29:9AF3` | `29:9AE8` | Owner initialization. |
| `29:9AED` | `E5 9B` | `29` | `29:9BE5` | `29:9AE8` | Owner combat. |
| `29:9AEF` | `7F 9D` | `29` | `29:9D7F` | `29:9AE8` | Owner ending. This index gates the hazard. |
| `29:9AF8` | `04 9B` | `29` | `29:9B04` | `29:9AF5` | Initial owner setup. |
| `29:9B05` | `22 DA 00` | encoded | `00:DA22` | `29:9B04` | Shared type 3 defaults select group $7C. |
| `29:9B33` | `0B BE 04` | encoded | `04:BE0B` | `29:9B32` | Set stage coordinates with word A and byte indexes. |
| `29:9B3E` | `54 9E` | `29` | `29:9E54` | `29:9B3D` | Request a separate type 3 role. |
| `29:9B43` | `86 A2` | `29` | `29:A286` | `29:9B42` | Initialize sequence zero. |
| `29:9B48` | `9D 84 00` | encoded | `00:849D` | `29:9B47` | Initialize the owner. |
| `29:9B4E` | `57 84 00` | encoded | `00:8457` | `29:9B4D` | Tail transfer to the shared command service. |
| `29:9BF1` | `E5 E2 08` | encoded | `08:E2E5` | `29:9BF0` | Owner action and receiver order. |
| `29:9BF5` | `5E CD 08` | encoded | `08:CD5E` | `29:9BF4` | Solve terrain after the action. |
| `29:9BFB` | `D1 BC 04` | encoded | `04:BCD1` | `29:9BFA` | Owner action and receiver order. |
| `29:9BFF` | `9A D7 08` | encoded | `08:D79A` | `29:9BFE` | Weapon response follows the action. |
| `29:9C12` | `1E 85 00` | encoded | `00:851E` | `29:9C11` | Leave through the command service. |
| `29:9C18` | `1E 85 00` | encoded | `00:851E` | `29:9C17` | Possible interruption of the owner action. |
| `29:9C24` | `90 A2` | `29` | `29:A290` | `29:9C23` | Otherwise select six. |
| `29:9C42` | `90 A2` | `29` | `29:A290` | `29:9C41` | Set action eight if the player flag was present. |
| `29:9C45` | `52 D7 08` | encoded | `08:D752` | `29:9C44` | Shared contact check. |
| `29:9C51` | `59 D8 00` | encoded | `00:D859` | `29:9C50` | Queue owner. |
| `29:9C54` | `69 9C` | `29` | `29:9C69` | `29:9BED` | Owner combat action +$00, program-bank word. |
| `29:9C56` | `7E 9C` | `29` | `29:9C7E` | `29:9BED` | Owner combat action +$02, program-bank word. |
| `29:9C58` | `BB 9C` | `29` | `29:9CBB` | `29:9BED` | Owner combat action +$04, program-bank word. |
| `29:9C5A` | `EC 9C` | `29` | `29:9CEC` | `29:9BED` | Owner combat action +$06, program-bank word. |
| `29:9C5C` | `07 9D` | `29` | `29:9D07` | `29:9BED` | Owner combat action +$08, program-bank word. |
| `29:9C5E` | `25 9D` | `29` | `29:9D25` | `29:9BED` | Owner combat action +$0A, program-bank word. |
| `29:9C60` | `62 9C` | `29` | `29:9C62` | `29:9BED` | Owner combat action +$0C, program-bank word. |
| `29:9C6C` | `42 CB 08` | encoded | `08:CB42` | `29:9C6B` | Sample a draw. |
| `29:9C85` | `BA BC 04` | encoded | `04:BCBA` | `29:9C84` | Set orientation from player position. |
| `29:9C99` | `42 CB 08` | encoded | `08:CB42` | `29:9C98` | Draw the travel count. |
| `29:9CAA` | `86 A2` | `29` | `29:A286` | `29:9CA9` | Initialize sequence three. |
| `29:9CB5` | `E3 D9 00` | encoded | `00:D9E3` | `29:9CB4` | Still integrate X on expiry. |
| `29:9CB9` | `7B 9E` | `29` | `29:9E7B` | `29:9CB8` | Test the five positions after motion. |
| `29:9CC8` | `86 A2` | `29` | `29:A286` | `29:9CC7` | Initialize group $7C sequence four. |
| `29:9CDA` | `B4 9E` | `29` | `29:9EB4` | `29:9CD9` | Request the $25 hazard. |
| `29:9CE3` | `90 A2` | `29` | `29:A290` | `29:9CE2` | On the end flag select travel again. |
| `29:9CEA` | `8B A2` | `29` | `29:A28B` | `29:9CE9` | Advance the owner sequence after testing both flag bits. |
| `29:9EAA` | `90 A2` | `29` | `29:A290` | `29:9EA9` | Request action four and clear the nested step. |
| `29:9EBA` | `1C DB 00` | encoded | `00:DB1C` | `29:9EB9` | Try the $1318 pool. Returns A8 X16. |
| `29:9ECE` | `C9 E2 08` | encoded | `08:E2C9` | `29:9ECD` | Copy +$11 and +$18. |
| `29:9ED8` | `D4 E2 08` | encoded | `08:E2D4` | `29:9ED7` | Copy integer X and Y only. |
| `29:9FF9` | `FF 9F` | `29` | `29:9FFF` | `29:9FF6` | Hazard state +$00, program-bank word. |
| `29:9FFB` | `4B A0` | `29` | `29:A04B` | `29:9FF6` | Hazard state +$02, program-bank word. |
| `29:9FFD` | `9B A0` | `29` | `29:A09B` | `29:9FF6` | Hazard state +$04, program-bank word. |
| `29:A004` | `DE 9E` | `29` | `29:9EDE` | `29:A003` | Adjust inherited flags. |
| `29:A03B` | `DF D8` | `06` | `06:D8DF` | `29:A03A` | Near descriptor word stored at +$20. DB $06 supplies contact and floor-test fields. |
| `29:A048` | `86 A2` | `29` | `29:A286` | `29:A047` | Initialize sequence ten. |
| `29:A05E` | `9A D7 08` | encoded | `08:D79A` | `29:A05D` | Run shared weapon scan after the phase. |
| `29:A064` | `52 D7 08` | encoded | `08:D752` | `29:A063` | Otherwise check player or ride contact. |
| `29:A06E` | `59 D8 00` | encoded | `00:D859` | `29:A06D` | Queue even when release was just scheduled. |
| `29:A071` | `77 A0` | `29` | `29:A077` | `29:A05A` | Active phase +$00, program-bank word. |
| `29:A073` | `8B A0` | `29` | `29:A08B` | `29:A05A` | Active phase +$02, program-bank word. |
| `29:A075` | `98 A0` | `29` | `29:A098` | `29:A05A` | Active phase +$04, program-bank word. |
| `29:A078` | `5E CD 08` | encoded | `08:CD5E` | `29:A077` | Refresh terrain flags. |
| `29:A087` | `19 D9 00` | encoded | `00:D919` | `29:A086` | VY decreases by $40 and Y subtracts VY. Sequence ten remains at its initial record during flight. |
| `29:A096` | `86 A2` | `29` | `29:A286` | `29:A095` | Initialize sequence eleven. |
| `29:A099` | `8B A2` | `29` | `29:A28B` | `29:A098` | All landed routes advance once. Phase four enters here directly. |
| `29:A09C` | `F0 E0 08` | encoded | `08:E0F0` | `29:A09B` | Try an effect before touching the owner. This helper restores byte widths. |
| `29:A0BC` | `67 DB 00` | encoded | `00:DB67` | `29:A0BB` | Tail-call extended release with A8 X16. |
| `29:A287` | `90 C6 08` | encoded | `08:C690` | `29:A286` | Call the group resolver and preserve caller widths. |
| `29:A28C` | `73 C6 08` | encoded | `08:C673` | `29:A28B` | Shared duration and flag update. |
| `2F:A174` | `CD BE 2F` | encoded | `2F:BECD` | `08:C6A5` | Group $7C. A three-byte directory entry read as word then bank byte. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Call with byte registers. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative active bytes go directly to $D1B4 with A8 X8. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Refresh without running the controller. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Dispatch with D at this slot. |
| `80:FA81` | `51 FB` | `80` | `80:FB51` | `80:D1BE` | ID $25 doubled gives offset $4A at bank $80 table $FA37. |
| `80:FB52` | `F4 9F 29` | encoded | `29:9FF4` | `80:FB51` | Full long operand $29:9FF4. |
| `80:FBFA` | `68 FD` | `80` | `80:FD68` | `80:D225` | Stage type 3 ID $36 uses the roaming selector. |
| `80:FC3A` | `08 FE` | `80` | `80:FE08` | `80:D225` | Type 3 ID $56 uses the owner bridge. |
| `80:FD69` | `93 B7 04` | encoded | `04:B793` | `80:FD68` | Call the roaming selector for type 3 ID $36. |
| `80:FE09` | `DB 9A 29` | encoded | `29:9ADB` | `80:FE08` | Type 3 ID $56 reaches the owner. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D859

Check the tighter draw window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Outside -32 through 287 horizontally skips the queue.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Within -16 through 239 vertically continues.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility only. The controller remains allocated.
00:D87D   8   8   RTL
```

### 00:D87E

Select a queue from the record.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set visibility flags $81 before the capacity check.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as a byte offset.
00:D888   8   8   BPL $00:D88C      ; Negative selectors fall back to $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Indirect jump using the program bank.
```

### 00:D8DA

Queue offset $04.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Ignore requests when the count reaches $20.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Append the direct page address at $07C0 plus twice the old count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Advance the queue count.
00:D8EE   8   8   RTL
```

### 00:D919

Negative horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP               ; Save widths.
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Use unsigned vertical magnitude.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; VY becomes old VY minus +$1E.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; VX becomes old VX minus +$1F.
00:D938  16   8   BRA $00:D9B0      ; Continue into the common integration tail.
```

### 00:D9B0

Apply signed speeds to 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add VX to X fraction and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Include carry and sign extension.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract VY from Y fraction and low integer byte.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Include borrow and sign extension.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the entry status saved by the acceleration helper.
```

### 00:D9E2

Return from the motion helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Byte-width return on the hazard path.
```

### 00:DA22

Resolve owner defaults.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A           ; Use owner ID $56.
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Double after subtracting one.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; $06:A3F7 supplies group $7C.
00:DA32   8   8   STA $16           ; Store group.
00:DA34   8   8   LDA $A34E,X       ; $06:A3F8 supplies index $7E.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Set flags.
00:DA44   8   8   STZ $30           ; Clear suppression.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Restore byte A.
00:DA50   8   8   RTL
```

### 00:DA97

Probe the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Forty $20-byte records start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Zero header returns success.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Repeat to exclusive end $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A8 one on failure, X16.
00:DAB0   8  16   RTL
```

### 00:DAE5

Probe the type 3 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Zero header selects the shared success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by $40.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Exclusive end $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; A8 one on failure, X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Common allocation success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, retaining a word index X.
00:DB01   8  16   RTL
```

### 00:DB1C

Find a hazard slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Read two-byte header.
00:DB24  16  16   BEQ $00:DAFF      ; A zero word goes to the common success return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Next $40-byte slot.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; End before $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Nonzero A8 on failure, X16.
00:DB35   8  16   RTL
```

### 00:DB67

Extended release from the hazard.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8  16   REP #$20
00:DB69  16  16   STZ $00           ; Clear active and main state.
00:DB6B  16  16   STZ $02           ; Clear +$02 and +$03 for reuse.
00:DB6D  16  16   STZ $0E           ; Clear both flag bytes.
00:DB6F  16  16   STZ $2C           ; Clear +$2C and +$2D.
00:DB71  16  16   SEP #$20          ; A16 to A8, leaving indexes wide.
00:DB73   8  16   RTL
```

### 04:B793

Check selector parameter.

```asm
; Source    M   X   Instruction       Interpretation
04:B793   8   8   LDA $0B
04:B795   8   8   BEQ $04:B79A      ; The seven placements have zero here.
04:B797   8   8   JMP $BBE8         ; Nonzero takes a different path.
```

### 04:B79A

Select roaming actor main state.

```asm
; Source    M   X   Instruction       Interpretation
04:B79A   8   8   LDX $01
04:B79C   8   8   JMP ($B79F,X)     ; State zero selects stage setup.
```

### 04:B7A9

Roaming setup phase.

```asm
; Source    M   X   Instruction       Interpretation
04:B7A9   8   8   LDX $02
04:B7AB   8   8   JMP ($B7AE,X)     ; Offsets zero and two enter the two selection passes.
```

### 04:B7C0

Start initial selection.

```asm
; Source    M   X   Instruction       Interpretation
04:B7C0   8   8   LDA #$02
04:B7C2   8   8   STA $02           ; Advance to phase two.
04:B7C4   8   8   JSL $08DCDD
04:B7C8   8   8   LDA $1F18
04:B7CB   8   8   STA $37
04:B7CD   8   8   JSL $04BE69       ; Find the first matching stage nibble.
04:B7D1   8   8   STA $0000
04:B7D4   8   8   BPL $04:B7DA      ; Nonnegative result continues setup.
04:B7D6   8   8   JML $00DB5C       ; No match releases the stage actor.
```

### 04:B7DA

Request shared setup.

```asm
; Source    M   X   Instruction       Interpretation
04:B7DA   8   8   LDX $1FAD
04:B7DD   8   8   LDA $D010,X
04:B7E0   8   8   CLC
04:B7E1   8   8   ADC $0000         ; Add the match index to the stage base.
04:B7E4   8   8   STA $1F18
04:B7E7   8   8   JML $00AD18       ; Transfer to shared loader.
```

### 04:B7EB

Wait and resolve selector again.

```asm
; Source    M   X   Instruction       Interpretation
04:B7EB   8   8   LDA $0040
04:B7EE   8   8   BNE $04:B82A      ; Return while busy.
04:B7F0   8   8   JSL $04BE69       ; Recheck stage assignment.
04:B7F4   8   8   ASL A             ; Double the selector.
04:B7F5   8   8   TAX
04:B7F6   8   8   JMP ($B7F9,X)     ; The second match reaches the $56 request.
```

### 04:B804

Request Serges.

```asm
; Source    M   X   Instruction       Interpretation
04:B804   8   8   LDA #$56          ; Stage selector one supplies ID $56.
04:B806   8   8   STA $0000
04:B809   8   8   BRA $04:B810      ; Use the shared type 3 allocation branch.
```

### 04:B810

Find space for the owner.

```asm
; Source    M   X   Instruction       Interpretation
04:B810   8   8   JSL $00DAE5       ; $0D18 pool. Returns A8 X16.
```

### 04:B814

Commit a type 3 owner.

```asm
; Source    M   X   Instruction       Interpretation
04:B814   8  16   BNE $04:B828      ; Failure preserves the selector phase for another attempt.
04:B816   8  16   INC $0000,X       ; Activate a slot.
04:B819   8  16   LDA $0000
04:B81C   8  16   STA $000A,X       ; Write type 3 ID.
04:B81F   8  16   STZ $000B,X       ; Set role zero.
04:B822   8  16   STX $38           ; Save the child address in selector +$38.
04:B824   8  16   LDA #$08
04:B826   8  16   STA $01           ; Enter polling state eight.
04:B828   8  16   SEP #$10          ; Restore byte indexes.
04:B82A   8   8   RTL
```

### 04:BE69

First matching low nibble wins.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F
04:BE70   8   8   CMP $1FAD
04:BE73   8   8   BEQ $04:BE8D      ; A match at $1FD6 takes priority.
04:BE75   8   8   INY
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Serges requires $1FD7 low nibble equal to $1FAD after the first miss.
04:BE80   8   8   INY
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D      ; Check $1FD8 last.
04:BE8B   8   8   LDY #$FF          ; Return $FF when all miss.
04:BE8D   8   8   TYA               ; Return selected byte in A.
04:BE8E   8   8   RTL
```

### 08:C673

Decrement and advance sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Preserve caller widths.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the duration once.
08:C679   8   8   BNE $08:C6D8      ; Return early if it remains nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Select DB $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance by a three-byte record.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A clear sign bit advances linearly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; A set sign bit adds a relative word after the record.
08:C68E  16   8   BRA $08:C6C1      ; Continue in the common record loader.
```

### 08:C690

Resolve a group and sequence and load one record.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save caller widths.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save requested selector. Only its low byte is used.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save group as a zero-extended byte.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Group times three.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Load low word of a long group pointer.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank from the same three-byte entry.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Install the bank temporarily.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Use twice the sequence selector.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; DB $2F. Group $7C relative words at $BED5, $BEE1 and $BEE3 give offsets $0060, $00D8 and $00E6 for sequences four, ten and eleven.
08:C6BF  16  16   ADC $14           ; Add the group base.
08:C6C1  16  16   STA $14           ; Set the script cursor.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Install duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Install flags.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Install the third byte.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set its high bit.
08:C6D8   8   8   PLB               ; Restore caller data bank.
08:C6D9   8   8   PLP               ; Restore original widths.
```

### 08:C6DA

Return to byte-width callers.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Long return.
```

### 08:CD5E

Terrain prepass.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; Skip a missing descriptor.
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear the low contact byte.
08:CD75  16  16   JSR $CE4C         ; Run horizontal pass.
08:CD78  16  16   JSR $CD8D         ; Run vertical pass.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore caller widths.
```

### 08:CD7D

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; Return with A8 X8 for this actor.
```

### 08:D170

Floor result from the vertical probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D170   8  16   LDX $2C
08:D172   8  16   LDA #$FB
08:D174   8  16   AND $2B,X
08:D176   8  16   STA $2B,X         ; Clear floor bit.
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
08:D18E   8  16   JSR ($D1AA,X)     ; Call the selected tile routine with actor index saved in scratch. The word shown is the class zero example.
08:D191   8  16   BEQ $08:D1A4      ; Zero skips contact.
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; Set bit $04 in actor +$2B on success.
08:D19B   8  16   JSR $D5A9
08:D19E   8  16   JSR $CEA8
08:D1A1   8  16   LDA #$01
08:D1A3   8  16   RTS
```

### 08:D1A4

Miss tail.

```asm
; Source    M   X   Instruction       Interpretation
08:D1A4   8  16   LDX $2C           ; Recover actor index.
08:D1A6   8  16   JSR $CEA8         ; Finish the probe.
08:D1A9   8  16   RTS
```

### 08:D79A

Test weapons first.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; No masked HP skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Check collision suppression.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require visibility.
08:D7AC   8  16   LDX #$10D8        ; Scan nine weapon slots.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a suppressed weapon.
08:D7BB   8  16   JSL $08D865       ; Test overlap.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Use only the first overlap.
```

### 08:D7C4

Advance or return zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Stride $40.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Continue below $1318.
08:D7D0  16  16   SEP #$30          ; Full scan reaches SEP with A16 X16. Early misses enter A8 X16.
08:D7D2   8   8   LDA #$00          ; Zero permits player contact.
08:D7D4   8   8   RTL
```

### 08:DA9B

Read receiver row and weapon column.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Store the weapon ID.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28           ; Read row three.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Relative word $0124 at $06:F3AA.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default response one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; $06:F4C8 plus the ID selects a byte.
08:DAD7   8  16   BPL $08:DAE7      ; Only column seven in row three is negative.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Control $80 uses offset zero.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Skip numeric HP subtraction.
```

### 08:DAE7

Numeric damage path.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; A zero numeric response would clear the result. Row three contains none.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract from masked HP.
08:DB05   8  16   BMI $08:DB28
08:DB07   8  16   BEQ $08:DB28      ; Nonpositive enters lethal handling.
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; On survival set the weapon state to eight.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34      ; Response remains one.
```

### 08:DB28

Lethal and common response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Use $FF on depletion.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set receiver HP marker.
08:DB38   8  16   LDA #$00          ; Common continuation includes the special control case.
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54      ; Join result handling.
```

### 08:DB4B

Choose reaction direction.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54      ; Use relative integer X when velocity is zero.
08:DB52   8  16   BRA $08:DB44
```

### 08:DB54

Return the status byte.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA               ; Save response through the secondary effect.
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Restore byte registers.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Last pull sets N and Z for the caller.
08:DB78   8   8   RTL
```

### 08:DB7D

Column seven special response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Weapon enters state four.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; Suppress this weapon.
08:DB96   8  16   STZ $0004         ; Clear the result, allowing the hazard to check player contact.
08:DB99   8  16   INC $0005         ; Set secondary response.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:E0BF

Request an effect slot.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20          ; Return to byte A.
08:E0C3   8  16   JSL $00DA97       ; Probe forty slots in the $1818 pool.
```

### 08:E0C7

Effect setup or failure.

```asm
; Source    M   X   Instruction       Interpretation
08:E0C7   8  16   BNE $08:E0EE      ; Failure skips all writes, then restores caller status.
08:E0C9   8  16   INC $0000,X       ; Activate a free record.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; ID two in this distinct pool.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Copy context eight.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Copy subtype five.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy integer Y.
08:E0EE  16  16   PLP               ; PLP restores A8 and X8 for the hazard.
```

### 08:E0EF

Effect tail.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; Both paths return and allow owner cleanup.
```

### 08:E0F0

Retirement effect arguments.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP               ; Save caller widths.
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue a shared command independent of allocation.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Stage integer X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Stage integer Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Pass context eight and subtype five.
08:E109  16   8   BRA $08:E0BF      ; Reach allocator setup with word A and byte indexes.
```

### 08:E2C9

Copy two context bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:E2C9   8  16   LDA $11
08:E2CB   8  16   STA $0011,X       ; Copy owner flags before local adjustment.
08:E2CE   8  16   LDA $18
08:E2D0   8  16   STA $0018,X       ; Copy +$18.
08:E2D3   8  16   RTL
```

### 08:E2D4

Copy two position words.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Integer X.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Integer Y. Both fraction bytes survive slot reuse.
08:E2DE  16  16   RTL
```

### 29:9ADB

Serges role.

```asm
; Source    M   X   Instruction       Interpretation
29:9ADB   8   8   LDX $0B
29:9ADD   8   8   JMP ($9AE0,X)     ; The selector created role zero.
```

### 29:9AE6

Main owner state.

```asm
; Source    M   X   Instruction       Interpretation
29:9AE6   8   8   LDX $01
29:9AE8   8   8   JMP ($9AEB,X)     ; State zero is setup. Two is combat. Four enters the ending observed by the hazard.
```

### 29:9AF3

Owner setup dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:9AF3   8   8   LDX $02
29:9AF5   8   8   JMP ($9AF8,X)     ; Initial phase zero clears reservations.
```

### 29:9B04

Initialize the owner.

```asm
; Source    M   X   Instruction       Interpretation
29:9B04   8   8   JSL $00DA22       ; Shared type 3 defaults select group $7C.
29:9B08   8   8   STZ $01           ; Restore setup state zero.
29:9B0A   8   8   LDA #$02
29:9B0C   8   8   STA $02
29:9B0E   8   8   LDA #$02
29:9B10   8   8   STA $12
29:9B12   8   8   STZ $27
29:9B14   8   8   STZ $34
29:9B16   8   8   LDA #$09
29:9B18   8   8   STA $28
29:9B1A   8   8   STZ $35
29:9B1C   8   8   STZ $39           ; Clear the five reservation bits.
29:9B1E   8   8   LDA #$40
29:9B20   8   8   STA $37           ; Initialize control flags.
29:9B22   8   8   LDA #$03
29:9B24   8   8   STA $26
29:9B26   8   8   REP #$20          ; Widen A.
29:9B28  16   8   LDA #$D8C5
29:9B2B  16   8   STA $20
29:9B2D  16   8   LDA #$A4C9
29:9B30  16   8   STA $31
29:9B32  16   8   JSL $04BE0B       ; Set stage coordinates with word A and byte indexes.
29:9B36  16   8   LDA #$F800
29:9B39  16   8   STA $1C           ; Set initial vertical speed.
29:9B3B  16   8   SEP #$20          ; Return to byte A.
29:9B3D   8   8   JSR $9E54         ; Request a separate type 3 role.
29:9B40   8   8   LDA #$00
29:9B42   8   8   JSR $A286         ; Initialize sequence zero.
29:9B45   8   8   LDA #$61
29:9B47   8   8   JSL $00849D
29:9B4B   8   8   LDA #$1B
29:9B4D   8   8   JML $008457       ; Tail transfer to the shared command service.
```

### 29:9BE5

Owner action and receiver order.

```asm
; Source    M   X   Instruction       Interpretation
29:9BE5   8   8   LDA $7F837E
29:9BE9   8   8   STA $11
29:9BEB   8   8   LDX $02
29:9BED   8   8   JSR ($9C54,X)     ; Select motion or placement by +$02.
29:9BF0   8   8   JSL $08E2E5
29:9BF4   8   8   JSL $08CD5E       ; Solve terrain after the action.
29:9BF8   8   8   LDY #$01
29:9BFA   8   8   JSL $04BCD1
29:9BFE   8   8   JSL $08D79A       ; Weapon response follows the action.
29:9C02   8   8   BEQ $29:9C32      ; No response continues through the player gate.
29:9C04   8   8   BPL $29:9C15      ; Positive response skips the state-four write.
29:9C06   8   8   LDA #$04
29:9C08   8   8   STA $01           ; Negative response sets the state watched by the hazard.
29:9C0A   8   8   STZ $02
29:9C0C   8   8   STA $1F1D
29:9C0F   8   8   LDA #$21
29:9C11   8   8   JML $00851E       ; Leave through the command service.
```

### 29:9C15

Possible interruption of the owner action.

```asm
; Source    M   X   Instruction       Interpretation
29:9C15   8   8   LDA #$21
29:9C17   8   8   JSL $00851E
29:9C1B   8   8   LDA $02
29:9C1D   8   8   CMP #$0A
29:9C1F   8   8   BEQ $29:9C26      ; Preserve action ten on positive response.
29:9C21   8   8   LDA #$06
29:9C23   8   8   JSR $A290         ; Otherwise select six.
29:9C26   8   8   LDA #$0E
29:9C28   8   8   TRB $11
29:9C2A   8   8   LDA #$3C
29:9C2C   8   8   STA $35
29:9C2E   8   8   LDA #$05
29:9C30   8   8   STA $28
29:9C32   8   8   LDA $02
29:9C34   8   8   CMP #$04
29:9C36   8   8   BCS $29:9C44      ; Action four and above bypass the low-action diversion.
29:9C38   8   8   LDA $0A13
29:9C3B   8   8   BIT #$40
29:9C3D   8   8   BEQ $29:9C44
29:9C3F   8   8   LDA #$08
29:9C41   8   8   JSR $A290         ; Set action eight if the player flag was present.
29:9C44   8   8   JSL $08D752       ; Shared contact check.
29:9C48   8   8   LDA $11
29:9C4A   8   8   AND #$3F
29:9C4C   8   8   ORA $34
29:9C4E   8   8   STA $11
29:9C50   8   8   JML $00D859       ; Queue owner.
```

### 29:9C69

Select owner action.

```asm
; Source    M   X   Instruction       Interpretation
29:9C69   8   8   LDX #$02
29:9C6B   8   8   JSL $08CB42       ; Sample a draw.
29:9C6F   8   8   AND #$03
29:9C71   8   8   BNE $29:9C75      ; Nonzero low two bits retain action two.
29:9C73   8   8   LDX #$0A          ; Zero selects ten.
29:9C75   8   8   STX $02           ; Write action.
29:9C77   8   8   STZ $03           ; Restart nested phase.
29:9C79   8   8   LDA #$01
29:9C7B   8   8   TRB $37
29:9C7D   8   8   RTS
```

### 29:9C7E

Start horizontal travel.

```asm
; Source    M   X   Instruction       Interpretation
29:9C7E   8   8   LDX $03
29:9C80   8   8   BNE $29:9CAC      ; An initialized travel phase goes directly to motion.
29:9C82   8   8   INC $03
29:9C84   8   8   JSL $04BCBA       ; Set orientation from player position.
29:9C88   8   8   REP #$20
29:9C8A  16   8   LDA #$0100
29:9C8D  16   8   BIT $33           ; Word BIT reads bit six of +$34.
29:9C8F  16   8   BVS $29:9C94
29:9C91  16   8   LDA #$FF00
29:9C94  16   8   STA $1A           ; Store VX of plus or minus one pixel per update.
29:9C96  16   8   SEP #$20
29:9C98   8   8   JSL $08CB42       ; Draw the travel count.
29:9C9C   8   8   AND #$3F
29:9C9E   8   8   CLC
29:9C9F   8   8   ADC #$10
29:9CA1   8   8   STA $33           ; Set 16 through 79.
29:9CA3   8   8   LDA #$01
29:9CA5   8   8   TSB $37
29:9CA7   8   8   LDA #$03
29:9CA9   8   8   JMP $A286         ; Initialize sequence three.
```

### 29:9CAC

Travel and test positions.

```asm
; Source    M   X   Instruction       Interpretation
29:9CAC   8   8   DEC $33           ; Decrement first.
29:9CAE   8   8   BNE $29:9CB4
29:9CB0   8   8   STZ $02           ; On expiry clear action.
29:9CB2   8   8   STZ $03
29:9CB4   8   8   JSL $00D9E3       ; Still integrate X on expiry.
29:9CB8   8   8   JMP $9E7B         ; Test the five positions after motion.
```

### 29:9CBB

Start placement sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:9CBB   8   8   LDX $03
29:9CBD   8   8   BNE $29:9CCA      ; An initialized action checks its existing flags.
29:9CBF   8   8   INC $03           ; Set nested phase one.
29:9CC1   8   8   LDA #$80
29:9CC3   8   8   TSB $37           ; Set owner bit seven.
29:9CC5   8   8   LDA #$04
29:9CC7   8   8   JMP $A286         ; Initialize group $7C sequence four.
```

### 29:9CCA

Reserve before attempting to spawn.

```asm
; Source    M   X   Instruction       Interpretation
29:9CCA   8   8   LDA #$80
29:9CCC   8   8   TRB $37           ; Clear transient bit seven.
29:9CCE   8   8   BIT $0F           ; Test old sequence flags.
29:9CD0   8   8   BVC $29:9CDC      ; Bit six clear skips reservation.
29:9CD2   8   8   LDX $38
29:9CD4   8   8   LDA $D8FB,X       ; Select mask $01, $02, $04, $08 or $10.
29:9CD7   8   8   TSB $39           ; Reserve this position before allocation.
29:9CD9   8   8   JSR $9EB4         ; Request the $25 hazard.
29:9CDC   8   8   LDA $0F
29:9CDE   8   8   BPL $29:9CE9      ; Old bit seven clear keeps placement active.
29:9CE0   8   8   LDA #$02
29:9CE2   8   8   JSR $A290         ; On the end flag select travel again.
29:9CE5   8   8   LDA #$01
29:9CE7   8   8   TSB $37
29:9CE9   8   8   JMP $A28B         ; Advance the owner sequence after testing both flag bits.
```

### 29:9E7B

Scan offsets from last to first.

```asm
; Source    M   X   Instruction       Interpretation
29:9E7B   8   8   REP #$20
29:9E7D  16   8   LDX #$08          ; Start with byte offset eight.
29:9E7F  16   8   LDA $D8F1,X       ; Five words $0020, $0050, $0080, $00B0 and $00E0 in DB $06.
29:9E82  16   8   CLC
29:9E83  16   8   ADC $1E5D         ; Add current camera X.
29:9E86  16   8   SEC
29:9E87  16   8   SBC $05           ; Subtract owner integer X.
29:9E89  16   8   CLC
29:9E8A  16   8   ADC #$0004
29:9E8D  16   8   CMP #$0008
29:9E90  16   8   BCC $29:9E99      ; Unsigned test (target minus owner X plus four) below eight. Owner X lies in target -3 through +4.
29:9E92  16   8   DEX
29:9E93  16   8   DEX
29:9E94  16   8   BPL $29:9E7F      ; Decrement by a word and retry while nonnegative.
29:9E96  16   8   SEP #$20          ; Restore byte A on miss.
29:9E98   8   8   RTS
```

### 29:9E99

Select a free position.

```asm
; Source    M   X   Instruction       Interpretation
29:9E99  16   8   SEP #$20          ; Widened A returns to byte mode.
29:9E9B   8   8   TXA
29:9E9C   8   8   LSR A             ; Divide byte offset by two.
29:9E9D   8   8   STA $38           ; Save index zero through four.
29:9E9F   8   8   TAX
29:9EA0   8   8   LDA $D8FB,X       ; Load the corresponding single-bit mask.
29:9EA3   8   8   BIT $39
29:9EA5   8   8   BNE $29:9EAC      ; Occupied position returns without selecting placement.
29:9EA7   8   8   LDA #$04
29:9EA9   8   8   JMP $A290         ; Request action four and clear the nested step.
```

### 29:9EAC

Occupied position.

```asm
; Source    M   X   Instruction       Interpretation
29:9EAC   8   8   RTS               ; Return to the main combat tail.
```

### 29:9EAD

Alternate shared helper input.

```asm
; Source    M   X   Instruction       Interpretation
29:9EAD   8   8   LDA #$27          ; The separate $27 path uses the same copier.
29:9EAF   8   8   STA $0000
29:9EB2   8   8   BRA $29:9EB9      ; Skip the $25 constant.
```

### 29:9EB4

Supply hazard ID and allocate.

```asm
; Source    M   X   Instruction       Interpretation
29:9EB4   8   8   LDA #$25          ; Load $25.
29:9EB6   8   8   STA $0000         ; Keep requested ID in scratch.
29:9EB9   8   8   JSL $00DB1C       ; Try the $1318 pool. Returns A8 X16.
```

### 29:9EBD

Commit position and owner address.

```asm
; Source    M   X   Instruction       Interpretation
29:9EBD   8  16   BNE $29:9EDB      ; Failure restores widths without undoing owner +$39.
29:9EBF   8  16   INC $0000,X       ; Mark active.
29:9EC2   8  16   LDA $0000
29:9EC5   8  16   STA $000A,X       ; Store ID in +$0A.
29:9EC8   8  16   LDA $38
29:9ECA   8  16   STA $0038,X       ; Copy the position index.
29:9ECD   8  16   JSL $08E2C9       ; Copy +$11 and +$18.
29:9ED1   8  16   REP #$20
29:9ED3  16  16   TDC               ; Read the owner direct page as a word.
29:9ED4  16  16   STA $000C,X       ; Write the owner pointer at child +$0C.
29:9ED7  16  16   JSL $08E2D4       ; Copy integer X and Y only.
29:9EDB  16  16   SEP #$30          ; Success A16 X16 and failure A8 X16 both normalize to bytes.
29:9EDD   8   8   RTS
```

### 29:9EDE

Adjust the copied flag byte.

```asm
; Source    M   X   Instruction       Interpretation
29:9EDE   8   8   LDA $11
29:9EE0   8   8   AND #$F1          ; Preserve bits seven through four and bit zero.
29:9EE2   8   8   ORA #$0A          ; Set $0A within the cleared mask.
29:9EE4   8   8   STA $11           ; Commit +$11.
29:9EE6   8   8   RTS
```

### 29:9FF4

Main selector.

```asm
; Source    M   X   Instruction       Interpretation
29:9FF4   8   8   LDX $01           ; Read the even byte offset at +$01.
29:9FF6   8   8   JMP ($9FF9,X)     ; Three program-bank words.
```

### 29:9FFF

Initialize the dropped hazard.

```asm
; Source    M   X   Instruction       Interpretation
29:9FFF   8   8   LDA #$02
29:A001   8   8   STA $01           ; Choose active state two.
29:A003   8   8   JSR $9EDE         ; Adjust inherited flags.
29:A006   8   8   LDA #$04
29:A008   8   8   STA $12           ; Queue offset four.
29:A00A   8   8   LDA #$03
29:A00C   8   8   STA $28           ; Response row three.
29:A00E   8   8   LDA #$04
29:A010   8   8   STA $26           ; Contact damage four.
29:A012   8   8   LDA #$7F
29:A014   8   8   STA $27           ; Initial HP $7F.
29:A016   8   8   STZ $30           ; Enable collision.
29:A018   8   8   REP #$21          ; Widen A and clear carry. Index width stays eight.
29:A01A  16   8   LDA $08
29:A01C  16   8   ADC #$0010
29:A01F  16   8   STA $08           ; Move the inherited integer Y down sixteen.
29:A021  16   8   LDA $38
29:A023  16   8   AND #$00FF        ; Discard the neighboring byte.
29:A026  16   8   ASL A             ; Double the position index.
29:A027  16   8   TAX
29:A028  16   8   LDA $D8F1,X       ; Read a word at $06:D8F1 plus twice the index.
29:A02B  16   8   CLC
29:A02C  16   8   ADC $1E5D
29:A02F  16   8   STA $05           ; Store camera X plus the selected offset.
29:A031  16   8   STZ $1A           ; Clear VX.
29:A033  16   8   STZ $1C           ; Clear VY.
29:A035  16   8   LDA #$0040
29:A038  16   8   STA $1E           ; Vertical acceleration $40, horizontal zero.
29:A03A  16   8   LDA #$D8DF
29:A03D  16   8   STA $20           ; Set near contact and terrain descriptor $D8DF.
29:A03F  16   8   SEP #$20          ; Return to byte A.
29:A041   8   8   LDA #$7C
29:A043   8   8   STA $16           ; Group $7C.
29:A045   8   8   LDA #$0A
29:A047   8   8   JSR $A286         ; Initialize sequence ten.
29:A04A   8   8   RTL               ; No draw or motion on this dispatch.
```

### 29:A04B

Owner gate, phase, contact and queue.

```asm
; Source    M   X   Instruction       Interpretation
29:A04B   8   8   REP #$10
29:A04D   8  16   LDX $0C           ; Read the full owner address with X16.
29:A04F   8  16   LDA $0001,X
29:A052   8  16   CMP #$04          ; Compare owner +$01 against exactly four.
29:A054   8  16   SEP #$10          ; Narrow indexes while preserving comparison Z.
29:A056   8   8   BEQ $29:A069      ; If equal bypass the phase and both collision checks.
29:A058   8   8   LDX $02
29:A05A   8   8   JSR ($A071,X)     ; Select by local +$02.
29:A05D   8   8   JSL $08D79A       ; Run shared weapon scan after the phase.
29:A061   8   8   BNE $29:A069      ; Any nonzero result skips player contact and schedules release.
29:A063   8   8   JSL $08D752       ; Otherwise check player or ride contact.
29:A067   8   8   BEQ $29:A06D      ; Zero keeps the current state.
29:A069   8   8   LDA #$04
29:A06B   8   8   STA $01           ; Set main state four for next dispatch.
29:A06D   8   8   JML $00D859       ; Queue even when release was just scheduled.
```

### 29:A077

Falling collision test precedes acceleration.

```asm
; Source    M   X   Instruction       Interpretation
29:A077   8   8   JSL $08CD5E       ; Refresh terrain flags.
29:A07B   8   8   LDA $2B
29:A07D   8   8   BIT #$04          ; Test floor bit two.
29:A07F   8   8   BEQ $29:A086      ; Clear advances motion.
29:A081   8   8   LDA #$02
29:A083   8   8   STA $02           ; Set advances to the landed phase without integrating this tick.
29:A085   8   8   RTS
```

### 29:A086

Apply gravity until grounded.

```asm
; Source    M   X   Instruction       Interpretation
29:A086   8   8   JSL $00D919       ; VY decreases by $40 and Y subtracts VY. Sequence ten remains at its initial record during flight.
29:A08A   8   8   RTS
```

### 29:A08B

Landed transition and sustained phase.

```asm
; Source    M   X   Instruction       Interpretation
29:A08B   8   8   LDA $0F
29:A08D   8   8   BPL $29:A098      ; Check old sequence bit seven before advancing.
29:A08F   8   8   LDA #$04
29:A091   8   8   STA $02           ; Advance to phase four on the first already-negative flag.
29:A093   8   8   LDA #$0B
29:A095   8   8   JSR $A286         ; Initialize sequence eleven.
29:A098   8   8   JMP $A28B         ; All landed routes advance once. Phase four enters here directly.
```

### 29:A09B

Emit final effect, return the position and release.

```asm
; Source    M   X   Instruction       Interpretation
29:A09B   8   8   JSL $08E0F0       ; Try an effect before touching the owner. This helper restores byte widths.
29:A09F   8   8   REP #$10          ; Use word indexes for owner and mask access.
29:A0A1   8  16   LDX $0C
29:A0A3   8  16   LDA $0039,X       ; Load owner +$39 through +$0C.
29:A0A6   8  16   STA $0000         ; Save the mask in scratch after the effect helper.
29:A0A9   8  16   LDA #$00
29:A0AB   8  16   XBA               ; Put zero into the hidden high byte of A.
29:A0AC   8  16   LDA $38
29:A0AE   8  16   TAY               ; Transfer the zero-extended local position into Y16.
29:A0AF   8  16   LDA $D8FB,Y       ; Read one bit at $06:D8FB plus the position.
29:A0B2   8  16   TRB $0000         ; Clear that bit only.
29:A0B5   8  16   LDA $0000
29:A0B8   8  16   STA $0039,X       ; Write the updated owner mask.
29:A0BB   8  16   JML $00DB67       ; Tail-call extended release with A8 X16.
```

### 29:A286

Initialize a selected sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:A286   8   8   JSL $08C690       ; Call the group resolver and preserve caller widths.
29:A28A   8   8   RTS
```

### 29:A28B

Advance one sequence step.

```asm
; Source    M   X   Instruction       Interpretation
29:A28B   8   8   JSL $08C673       ; Shared duration and flag update.
29:A28F   8   8   RTS
```

### 29:A290

Owner action setter.

```asm
; Source    M   X   Instruction       Interpretation
29:A290   8   8   STA $02           ; Write +$02.
29:A292   8   8   STZ $03           ; Restart nested phase.
29:A294   8   8   RTS
```

### 80:D15A

Ordinary $1318 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin with the first of eight records.
80:D15F  16   8   TCD               ; Install the direct page.
80:D160  16   8   SEP #$30          ; A16 enters SEP. Normalize both widths to eight, including after an X16 release.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Inactive skips dispatch.
80:D166   8   8   JSR $D1AA         ; Call with byte registers.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero pass gate switches modes.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Stride $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Exclusive end $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Normalize register widths after TCD.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip inactive.
80:D188   8   8   BPL $80:D18F      ; Positive records can only refresh visibility.
80:D18A   8   8   JSR $D1B4         ; Negative active bytes go directly to $D1B4 with A8 X8.
80:D18D   8   8   BRA $80:D197      ; Recheck pass gate.
```

### 80:D18F

Restricted visibility and next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Only previously visible records queue again.
80:D193   8   8   JSL $00D859       ; Refresh without running the controller.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Return to normal scan if the gate cleared.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Otherwise scan restricted records.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Dispatch a pool-local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Regular scan saves previous integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save previous Y before the terrain step.
80:D1B4  16   8   SEP #$20          ; Regular A16 and restricted A8 meet at SEP. Both continue with byte A and indexes.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear visibility bit seven.
80:D1BA   8   8   LDA $0A           ; Load +$0A.
80:D1BC   8   8   ASL A             ; Double the selector.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Index bank $80 words starting at $FA37.
```

### 80:D1C1

Regular type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Pool base $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30          ; Force byte A and indexes.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip inactive slots.
80:D1CD   8   8   JSR $D211         ; Dispatch with D at this slot.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; Shared pass gate can change scan handling.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Move to the next $40-byte record.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Exclusive end $10D8 gives fifteen records.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Resolve the stage selector and Serges through the type 3 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save previous integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save previous Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D221   8   8   LDA $0A           ; Read +$0A.
80:D223   8   8   ASL A             ; Double the selector.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Index the table at $FB8E. Bank $80 mirrors the $00 listing.
```

### 80:FB51

Bridge for $25.

```asm
; Source    M   X   Instruction       Interpretation
80:FB51   8   8   JSL $299FF4       ; Full long operand $29:9FF4.
80:FB55   8   8   RTS               ; RTS after RTL. The release route can retain word indexes until the scan normalizes them.
```

### 80:FD68

Stage actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD68   8   8   JSL $04B793       ; Call the roaming selector for type 3 ID $36.
80:FD6C   8   8   RTS
```

### 80:FE08

Serges bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE08   8   8   JSL $299ADB       ; Type 3 ID $56 reaches the owner.
80:FE0C   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `docs/parity/native-code/x2/x2-boss-damage.md`

## Open questions

- The $FA37 pool has no stage placement family. Stage type 3 $36 parameter zero appears at stage/index 01/116, 02/69, 04/54, 05/96, 06/44, 07/28 and 08/95 in decimal. The $1FD7 condition controls whether any actually produces Serges. Only the relevant owner actions are followed.
- Group $7C sequence four starts at $2F:BF2D. Its bit-six record lasts one advance after 51 advances. The owner sets +$39 before the allocation. On failure this attempt has no rollback or immediate retry. A reserved bit could persist until a later owner reset. This was not exercised under pool pressure.
- From first landed advance, sequence ten reaches bit seven on advance 20. Advance 21 sees that flag, selects eleven and immediately consumes its first count. Eleven loops every 24 advances. There is no local lifetime or offscreen expiry in this path. Contacts and scheduling may truncate it.
- The owner pointer is dereferenced directly. The child checks only state four, with no type or generation check on this path. Cleanup assumes the same slot remains valid. The floor result depends on a tile routine outside this review.
- The XSharp boss catalog distinguishes roaming Serges from the tank. The X2 module, enemy roster and HunterBaseStudio MMX2 profile and symbol catalogs inspected did not establish a matching hazard controller. Runtime timing and host parity remain unverified.
