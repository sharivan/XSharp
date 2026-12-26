# X1 — Charged Electric Spark, opposite-direction split and saved weapon actions

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1, also matching HunterBaseStudio Mmx1Profile.cs by SHA-256. The sixth X1 menu weapon is Electric Spark. Player selector $0C with request four produces weapon ID $15 (decimal 21), matching the charged column in Armadillo.cs. This pool has no stage-event family. The ordinary slot allocator, the temporary firing marker and both energy debits precede local activation. At least one whole point is required. Each debit saturates, so $0100 can still fund a charged request. The primary waits for program flag bit seven, switches to flight and attempts exactly one opposite-facing child. Lack of a second slot leaves the primary committed to flight. The child bypasses the muzzle and waiting action. Flight starts at signed eight pixels per update after one setup call. Phases four, six and eight all restore the previous action and latch, clear the gate and continue immediately. The protected Armadillo row requests phase four and the exposed row deals six. Neither the phase-four response nor this weapon restore handler negates an established X rate.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at $1228 + $40 * slot | +$00 | 1 | Occupied byte. Allocation requires the first word to be zero. Both primary and child publish byte one. | `80:D3FB`, `82:8343`, `81:9478`, `83:A1B5`, `82:83A5` |
| Weapon at $1228 + $40 * slot | +$01 | 1 | Main phase. 0 initializes, 2 runs, 4/6/8 restore, $0A retires. Receiver responses can rewrite this field. | `83:A0DA`, `83:A0EE`, `83:A11D`, `83:A140`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Weapon at $1228 + $40 * slot | +$02 | 1 | Action zero waits for a split cue, action two travels. Nonzero parameter starts at action two. | `83:A114`, `83:A121`, `83:A129`, `83:A15D`, `84:9EF1` |
| Weapon at $1228 + $40 * slot | +$03 | 1 | Action entry latch. Only an unlatched flight call seeds velocity. The release helper clears it. | `83:A125`, `83:A14D`, `83:A15F`, `83:A16B`, `83:A16D`, `82:83A7` |
| Weapon at $1228 + $40 * slot | +$04 | 3 | 16.8 X. Primary and child publication replace the integer word at +$05 only. Slot fractions survive. | `83:9542`, `83:A188`, `83:A1D0` |
| Weapon at $1228 + $40 * slot | +$07 | 3 | 16.8 Y. Integer word starts at +$08. Travel has no vertical update. | `83:954B`, `83:A1D5` |
| Weapon at $1228 + $40 * slot | +$0A | 1 | Player weapon table selector. Full-charge Electric Spark maps to hexadecimal $15, decimal 21. | `81:952C`, `80:D449`, `83:A1BD`, `84:9E15` |
| Weapon at $1228 + $40 * slot | +$0B | 1 | Zero for the player-relative primary, one for the mirrored child. Any nonzero value skips the startup action. | `81:93EB`, `81:947B`, `83:A0FD`, `83:A10E`, `83:A1C9` |
| Weapon at $1228 + $40 * slot | +$0E | 1 | Visibility byte. Submission writes $81 for relative X in [-32,288) and Y in [-16,240), with 16-bit wrap. A full queue can still leave $81. Zero requests retirement. | `80:D447`, `83:A12E`, `83:A13A`, `83:A140` |
| Weapon at $1228 + $40 * slot | +$0F | 1 | Program flags. Bit seven gates splitting before the next program step. The low nibble selects the current descriptor afterward. | `83:A157`, `83:A159`, `83:A1A0`, `83:A1A2` |
| Weapon at $1228 + $40 * slot | +$11 | 1 | Attributes. Direction bit six is observed as V by BIT on the word at +$10. A set bit gives rightward travel. The split toggles it for the child. | `83:A108`, `83:9536`, `83:A176`, `83:A1C2`, `83:A1C4` |
| Weapon at $1228 + $40 * slot | +$12 | 1 | Queue offset zero. | `83:A0F7`, `83:A12E` |
| Weapon at $1228 + $40 * slot | +$13 | 1 | Byte countdown used by the shared program step. The step decrements first and advances on zero. | `83:A164`, `83:A18C` |
| Weapon at $1228 + $40 * slot | +$16 | 1 | Program group $47. The controller selects program two for startup and three for flight. | `83:A118`, `83:A153`, `83:A183` |
| Weapon at $1228 + $40 * slot | +$18 | 1 | Reset to zero at initialization. No further local read. | `83:A0F5` |
| Weapon at $1228 + $40 * slot | +$1A | 2 | Signed 8.8 X rate $0800 or $F800. The restore path preserves an already latched rate. | `83:A17D`, `83:A188`, `83:A125` |
| Weapon at $1228 + $40 * slot | +$20 | 2 | Data-bank-relative descriptor word. The four-byte stride is computed from the flag nibble. The receiver overlap routine consumes both actor and weapon descriptor pointers. | `83:A1A7`, `83:A1AA`, `84:9B64` |
| Weapon at $1228 + $40 * slot | +$22 | 4 | Previous integer X and Y recorded by the ordinary dispatcher only. | `80:D43D`, `80:D441` |
| Weapon at $1228 + $40 * slot | +$30 | 1 | Weapon gate. Two at startup, zero on entering either action or restoring it. A nonzero byte skips the receiver scan. | `83:A0F0`, `83:A127`, `83:A14F`, `83:A16F`, `84:9B5F`, `84:9E8F`, `84:9EFB` |
| Weapon at $1228 + $40 * slot | +$38 | 1 | Saved action from the end of the preceding active update. | `83:A134`, `83:A11F` |
| Weapon at $1228 + $40 * slot | +$39 | 1 | Saved entry latch restored before running the action. | `83:A138`, `83:A123` |
| Weapon at $1228 + $40 * slot | +$3C | 1 | Pre-scaled player pose byte offset for the muzzle displacement pair. The child never needs it. | `81:941E`, `81:9496`, `83:9518` |
| Player direct page $0BA8 | +$05 | 2 | Integer player X at $0BAD. | `83:953F` |
| Player direct page $0BA8 | +$08 | 2 | Integer player Y at $0BB0. | `83:9544` |
| Player direct page $0BA8 | +$11 | 1 | Player attributes at $0BB9. Mask $70, then OR $06 to seed the primary. | `83:A101`, `83:A104`, `83:A108` |
| Player direct page $0BA8 | +$33 | 2 | Weapon selector byte $0C. The energy code reads this and adjacent +$34 as a word, assuming +$34 zero. | `81:94CE`, `81:94D4`, `81:951A`, `81:9A3F` |
| Player direct page $0BA8 | +$35 | 1 | Active projectile count at $0BDD. Both publications increment it, both retirements decrement it. Splitting does not recheck the primary quota. | `81:93E6`, `81:9476`, `83:A1B8`, `83:A193` |
| Player direct page $0BA8 | +$3D | 1 | Nonzero suppresses activation after the energy debit and marker publication. | `81:93E2`, `81:9472` |
| Player direct page $0BA8 | +$59 | 1 | Pending request. Value four enables the surcharge and charged weapon ID offset. | `81:94A5`, `81:94F3`, `81:9428`, `81:94A2` |
| Player direct page $0BA8 | +$67 | 1 | Active count quota. Selector $0C loads three. | `81:9A46`, `81:93AD`, `81:943F` |
| Player direct page $0BA8 | +$7D | 1 | Shared ownership count at $0C25. A new charge checks zero. Each $15 record increments on initialization and decrements on retirement. | `81:94AD`, `83:A0F2`, `83:A196` |
| Low RAM | $1F0D | 1 | Firing marker. Weapon ID plus one gives $16 on this route. | `81:9443`, `81:945E`, `81:9481`, `81:93CC` |
| Low RAM | $1F91 | 2 | Energy for selector $0C. The high flags are excluded from the low 14-bit budget. Entry needs at least $0100. Base and charge each subtract $0100 with saturation. | `81:94D6`, `81:94E2`, `81:94ED`, `81:9504`, `81:950F` |
| Data bank $86 | $BE39 | 2 | Each selected pair is unsigned horizontal distance and signed vertical offset. Dash recovery offset $2C selects $86:BE65, giving 30 and -3. | `81:89CB`, `81:9496`, `83:951A`, `83:9526` |
| Data bank $86 | $C000 | 4 | Computed descriptor rows have a stride of four. Early rows have zero center offsets and extents (12,12), (16,16), (20,20), (12,23), (12,31), (12,41), (12,53). No program sequence is inferred from adjacent data. | `83:A1A2`, `83:A1A7`, `83:A1AA` |
| Receiver direct page | +$28 | 1 | Response row. The word at $86:EF37 + 2 * row is a relative offset, with a separate byte index for the weapon column. | `84:9E1E`, `84:9E25`, `84:9E29`, `84:9E40` |
| Weapon at $1228 + $40 * slot | +$33 | 4 | Two words written by the impact response before the next weapon dispatch. Separate from the saved action at +$38. | `84:9ED3`, `84:9ED9` |
| DBR $86 response table | $EF37 | 2 | A word gives an offset relative to $EF37. Entries zero and eleven are $0082 and $0172. Column $15 then reads $80 at $EFCE or $06 at $F0BE. | `83:B30B`, `84:9E25`, `84:9E29`, `84:9E40` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6CF` | `4A F7` | `80` | `80:F74A` | `80:D44D` | Weapon ID $15 selects the word at $80:F6A5 + $2A. |
| `80:F74B` | `DA A0 83` | encoded | `83:A0DA` | `80:F74A` | The three-byte long operand names bank $83. |
| `83:A0E0` | `EC A0` | `83` | `83:A0EC` | `83:A0DC` | Phase 0. Initialize either the primary or its mirrored child. |
| `83:A0E2` | `29 A1` | `83` | `83:A129` | `83:A0DC` | Phase 2. Active action. |
| `83:A0E4` | `1B A1` | `83` | `83:A11B` | `83:A0DC` | Phase 4. Restore the prior action. |
| `83:A0E6` | `1B A1` | `83` | `83:A11B` | `83:A0DC` | Phase 6. Same restore handler as four. |
| `83:A0E8` | `1B A1` | `83` | `83:A11B` | `83:A0DC` | Phase 8. Same restore handler as four and six. |
| `83:A0EA` | `91 A1` | `83` | `83:A191` | `83:A0DC` | Phase 10. Retire and decrement counters. |
| `83:A10B` | `18 95 83` | encoded | `83:9518` | `83:A10A` | Shared player-relative position initializer. |
| `83:A145` | `49 A1` | `83` | `83:A149` | `83:A12B` | Action zero starts program two and waits for a flag. |
| `83:A147` | `69 A1` | `83` | `83:A169` | `83:A12B` | Action two initializes or advances horizontal travel. |
| `83:A12F` | `B4 80 82` | encoded | `82:80B4` | `83:A12E` | Visibility and queue service. |
| `83:A143` | `9E A1` | `83` | `83:A19E` | `83:A142` | Local tail jump builds the contact descriptor. |
| `83:A154` | `07 8F 84` | encoded | `84:8F07` | `83:A153` | Start program two. |
| `83:A162` | `AF A1` | `83` | `83:A1AF` | `83:A161` | Create the secondary weapon without another return frame. |
| `83:A165` | `EA 8E 84` | encoded | `84:8EEA` | `83:A164` | Advance while waiting. |
| `83:A184` | `07 8F 84` | encoded | `84:8F07` | `83:A183` | Start the travel program. |
| `83:A189` | `3E 82 82` | encoded | `82:823E` | `83:A188` | Horizontal integration. |
| `83:A18D` | `EA 8E 84` | encoded | `84:8EEA` | `83:A18C` | Travel program step. |
| `83:A19A` | `A3 83 82` | encoded | `82:83A3` | `83:A199` | Release the current weapon record. |
| `83:A1B0` | `3E 83 82` | encoded | `82:833E` | `83:A1AF` | Allocate from the same player weapon pool. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal dispatch entry. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted dispatch entry. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Visibility refresh. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Allocate the primary. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Allocate the primary. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Map the sequence-relative request. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Map the direct request. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Firing control helper. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Firing control helper. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Buster-only secondary check. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Buster-only secondary check. |
| `81:9411` | `07 8F 84` | encoded | `84:8F07` | `81:9410` | Start the sequence-relative pose. |
| `81:949D` | `07 8F 84` | encoded | `84:8F07` | `81:949C` | Start the direct pose. |
| `81:89CE` | `2B 94` | `81` | `81:942B` | `81:89CD` | Dash recovery pose argument. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted weapon traversal. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary weapon traversal. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Descriptor-based contact. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Shared response entry with X holding the weapon address. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response $80, byte offset zero. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response $82, byte offset two. |
| `84:9ECA` | `44 A5 84` | encoded | `84:A544` | `84:9EC9` | Impact service called before status restoration. |
| `83:B32B` | `43 9B 84` | encoded | `84:9B43` | `83:B32A` | Use the selected receiver row for the weapon scan. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D439

Player weapon dispatcher. The normal entry saves both previous integer coordinates. The restricted path can enter at $80:D443.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Save prior integer X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Save prior integer Y.
80:D443  16   8   SEP #$20          ; Select M8 with X8 already set by the loop.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear the high visibility bit only.
80:D449   8   8   LDA $0A           ; Read the local weapon ID.
80:D44B   8   8   ASL A             ; Double it in byte mode.
80:D44C   8   8   TAX               ; Use $2A for ID $15.
80:D44D   8   8   JMP ($F6A5,X)     ; Read the target word from program bank $80 at $F6A5 + X.
```

### 80:F74A

Weapon $15 bridge in the dispatcher bank.

```asm
; Source    M   X   Instruction       Interpretation
80:F74A   8   8   JSL $83A0DA       ; Call the weapon controller in bank $83.
80:F74E   8   8   RTS               ; Return to the weapon slot loop.
```

### 83:A0DA

Main controller dispatch. Even phase values are byte offsets, without an extra shift or range guard.

```asm
; Source    M   X   Instruction       Interpretation
83:A0DA   8   8   LDX $01           ; Read +$01 in X8.
83:A0DC   8   8   JSR ($A0E0,X)     ; Call through a six-word table in bank $83.
83:A0DF   8   8   RTL               ; Return to the bank $80 bridge.
```

### 83:A0EC

Phase zero. The parameter distinguishes primary and child, with no fallthrough into active movement.

```asm
; Source    M   X   Instruction       Interpretation
83:A0EC   8   8   LDA #$02
83:A0EE   8   8   STA $01           ; Set phase two.
83:A0F0   8   8   STA $30           ; Set the weapon interaction gate to two.
83:A0F2   8   8   INC $0C25         ; Increment player +$7D once per initialization.
83:A0F5   8   8   STZ $18           ; Reset +$18.
83:A0F7   8   8   STZ $12           ; Select queue offset zero.
83:A0F9   8   8   STZ $38           ; Reset saved action.
83:A0FB   8   8   STZ $39           ; Reset saved entry latch.
83:A0FD   8   8   LDA $0B
83:A0FF   8   8   BNE $83:A10E      ; A nonzero parameter skips player attributes and muzzle placement.
83:A101   8   8   LDA $0BB9         ; Read player +$11.
83:A104   8   8   AND #$70          ; Keep bits four through six.
83:A106   8   8   ORA #$06
83:A108   8   8   STA $11           ; Install the masked attributes with bits one and two set.
83:A10A   8   8   JSL $839518       ; Place the primary relative to the player using the offset at +$3C.
83:A10E   8   8   LDA $0B
83:A110   8   8   BEQ $83:A116      ; For a zero parameter retain the current action, normally zero.
83:A112   8   8   LDA #$02
83:A114   8   8   STA $02           ; A nonzero parameter enters flight directly.
83:A116   8   8   LDA #$47
83:A118   8   8   STA $16           ; Use program group $47 for either variant.
83:A11A   8   8   RTS
```

### 83:A11B

Main offsets four, six and eight converge here.

```asm
; Source    M   X   Instruction       Interpretation
83:A11B   8   8   LDA #$02
83:A11D   8   8   STA $01           ; Resume phase two.
83:A11F   8   8   LDA $38
83:A121   8   8   STA $02           ; Recover +$02 from the last saved action.
83:A123   8   8   LDA $39
83:A125   8   8   STA $03           ; Recover +$03 from the last saved latch.
83:A127   8   8   STZ $30           ; Clear the weapon gate and run the recovered action immediately.
```

### 83:A129

Phase two and restored states. The selected action precedes submission, state capture, visibility test and descriptor update.

```asm
; Source    M   X   Instruction       Interpretation
83:A129   8   8   LDX $02           ; Load the even action offset.
83:A12B   8   8   JSR ($A145,X)     ; Use a two-word bank $83 table.
83:A12E   8   8   JSL $8280B4       ; Refresh visibility and attempt queue submission at the current origin.
83:A132   8   8   LDA $02
83:A134   8   8   STA $38           ; Save the action after this call, even if it just changed.
83:A136   8   8   LDA $03
83:A138   8   8   STA $39           ; Save its entry latch.
83:A13A   8   8   LDA $0E
83:A13C   8   8   BNE $83:A142      ; A nonzero visibility byte keeps the weapon active.
83:A13E   8   8   LDA #$0A
83:A140   8   8   STA $01           ; Zero visibility requests phase $0A for a later dispatch.
83:A142   8   8   JMP $A19E         ; Tail-jump to the descriptor calculation, even on retirement request.
```

### 83:A149

Action zero tests program flags before stepping the current record.

```asm
; Source    M   X   Instruction       Interpretation
83:A149   8   8   LDX $03
83:A14B   8   8   BNE $83:A157      ; Skip program initialization once latched.
83:A14D   8   8   INC $03           ; Raise the entry latch.
83:A14F   8   8   STZ $30           ; Allow interaction.
83:A151   8   8   LDA #$02
83:A153   8   8   JSL $848F07       ; Start program two. Its initial flags are available to the following test.
83:A157   8   8   LDA $0F
83:A159   8   8   BPL $83:A164      ; A clear bit 7 takes the advance path. A flag set by that step is tested on a later dispatch.
83:A15B   8   8   LDA #$02
83:A15D   8   8   STA $02           ; Switch the primary to action two before attempting allocation.
83:A15F   8   8   STZ $03           ; Clear the latch to seed its horizontal velocity on the next action call.
83:A161   8   8   JMP $A1AF         ; Tail-jump to a single split attempt. Its RTS resumes at $83:A12E.
```

### 83:A164

Waiting path.

```asm
; Source    M   X   Instruction       Interpretation
83:A164   8   8   JSL $848EEA       ; Step the current program once.
83:A168   8   8   RTS
```

### 83:A169

Action two, first call. BIT reads the word at +$10, placing +$11 bit 6 in V.

```asm
; Source    M   X   Instruction       Interpretation
83:A169   8   8   LDX $03
83:A16B   8   8   BNE $83:A188      ; If already latched, advance position.
83:A16D   8   8   INC $03           ; Set the latch once.
83:A16F   8   8   STZ $30           ; Clear interaction inhibit.
83:A171   8   8   REP #$21
83:A173  16   8   LDA #$0800        ; Prepare +8 pixels per call in signed 8.8.
83:A176  16   8   BIT $10
83:A178  16   8   BVS $83:A17D      ; A set direction bit retains positive velocity.
83:A17A  16   8   LDA #$F800        ; Otherwise choose -8 pixels per call.
83:A17D  16   8   STA $1A           ; Commit the horizontal rate.
83:A17F  16   8   SEP #$20
83:A181   8   8   LDA #$03
83:A183   8   8   JSL $848F07       ; Start program three. This call returns without moving.
83:A187   8   8   RTS
```

### 83:A188

Action two, subsequent calls.

```asm
; Source    M   X   Instruction       Interpretation
83:A188   8   8   JSL $82823E       ; Add signed 8.8 velocity to the 16.8 X position. Y is unchanged.
83:A18C   8   8   JSL $848EEA       ; Advance the travel program after movement.
83:A190   8   8   RTS
```

### 83:A191

Phase $0A retires either record independently.

```asm
; Source    M   X   Instruction       Interpretation
83:A191   8   8   INC $30           ; Increment the interaction gate.
83:A193   8   8   DEC $0BDD         ; Decrement the player +$35 count.
83:A196   8   8   DEC $0C25         ; Decrement the player +$7D count.
83:A199   8   8   JSL $8283A3       ; Zero the words at +$00, +$02, +$0E and +$2C.
83:A19D   8   8   RTS
```

### 83:A19E

Build a four-byte descriptor address from program flags.

```asm
; Source    M   X   Instruction       Interpretation
83:A19E   8   8   REP #$21          ; Widen A and clear carry.
83:A1A0  16   8   LDA $0F
83:A1A2  16   8   AND #$000F        ; Use only the low nibble at +$0F.
83:A1A5  16   8   ASL A
83:A1A6  16   8   ASL A             ; The two shifts multiply by four and leave carry clear.
83:A1A7  16   8   ADC #$C000        ; Add $C000 for a possible address from $C000 to $C03C.
83:A1AA  16   8   STA $20           ; Store that word as the contact descriptor position.
83:A1AC  16   8   SEP #$20          ; Restore M8.
83:A1AE   8   8   RTS
```

### 83:A1AF

Split producer. Allocation returns M8 and X16.

```asm
; Source    M   X   Instruction       Interpretation
83:A1AF   8   8   JSL $82833E       ; Find the first all-zero activity and phase word among the eight weapon slots.
```

### 83:A1B3

Publish a second weapon only on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
83:A1B3   8  16   BNE $83:A1D8      ; Failure bypasses publication, without rolling back the primary action or retrying the split.
83:A1B5   8  16   INC $0000,X       ; Increment the child activity byte to one.
83:A1B8   8  16   INC $0BDD         ; Increment player +$35 immediately. Child initialization increments +$7D later.
83:A1BB   8  16   LDA #$15
83:A1BD   8  16   STA $000A,X       ; Set weapon ID $15 again.
83:A1C0   8  16   LDA $11
83:A1C2   8  16   EOR #$40          ; Toggle direction bit 6.
83:A1C4   8  16   STA $0011,X       ; Pass the mirrored attributes to the child.
83:A1C7   8  16   LDA #$01
83:A1C9   8  16   STA $000B,X       ; Parameter one bypasses the player origin and the startup action.
83:A1CC   8  16   REP #$21
83:A1CE  16  16   LDA $05
83:A1D0  16  16   STA $0005,X       ; Copy integer X only.
83:A1D3  16  16   LDA $08
83:A1D5  16  16   STA $0008,X       ; Copy integer Y only. Neither fraction nor an owner link is copied.
```

### 83:A1D8

Both outcomes return through SEP. Successful publication uses M16, exhaustion M8.

```asm
; Source    M   X   Instruction       Interpretation
83:A1D8  16  16   SEP #$30          ; Normalize A and indexes before returning to the visibility call.
83:A1DA   8   8   RTS
```

### 80:D3F3

Normal player weapon pass over eight $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228.
80:D3F8  16   8   TCD               ; Point D at this slot.
80:D3F9  16   8   SEP #$30          ; Narrow A and indexes before reading activity.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip a zero activity byte.
80:D3FF   8   8   JSR $D439         ; Dispatch with previous-position capture.
80:D402   8   8   REP #$21          ; Widen A and clear carry.
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40 from the current direct page.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Continue below $1428. A new child at a higher address can initialize in this pass. A lower address has already been visited.
80:D40D  16   8   SEP #$30          ; Leave both register sizes narrow.
80:D40F   8   8   RTS
```

### 80:D410

Restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228        ; Start at the same pool head.
80:D415  16   8   TCD               ; Change D to the selected record.
80:D416  16   8   SEP #$30          ; Use byte widths.
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Skip an inactive byte.
80:D41C   8   8   BPL $80:D423      ; A positive activity byte bypasses the controller.
80:D41E   8   8   JSR $D443         ; A negative activity byte bypasses the position snapshot but dispatches normally.
80:D421   8   8   BRA $80:D42B      ; Join the increment.
```

### 80:D423

Only previously visible positive slots can refresh during a restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Skip a record whose visibility bit 7 is clear.
80:D427   8   8   JSL $8280B4       ; Refresh the queue without updating the controller or program.
80:D42B   8   8   REP #$21          ; Widen A and clear carry.
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040        ; Next $40-byte record.
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Repeat through $13E8.
80:D436  16   8   SEP #$30          ; Restore byte widths.
80:D438   8   8   RTS
```

### 82:833B

Shared successful allocator exit.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M8 and Z. Keep the 16-bit destination in X.
82:833D   8  16   RTL
```

### 82:833E

Common first-free weapon scan. Both outcomes leave X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Begin at the lowest slot.
82:8343  16  16   LDA $0000,X       ; Read activity and phase as a word.
82:8346  16  16   BEQ $82:833B      ; Return Z set if both bytes are zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by the same stride as the dispatcher.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Continue while X is below $1428.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Exhaustion returns A=1 and Z clear.
82:8357   8  16   RTL
```

### 83:9518

Player-relative primary origin. Data-bank loads use an already scaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
83:9518   8   8   LDX $3C           ; Load the byte offset from +$3C.
83:951A   8   8   LDA $BE39,X       ; Fetch the horizontal distance at DBR:$BE39 + offset.
83:951D   8   8   STA $0000         ; Stage the low X displacement.
83:9520   8   8   STZ $0001         ; Zero extend X.
83:9523   8   8   STZ $0003         ; Prepare the Y extension byte.
83:9526   8   8   LDA $BE3A,X       ; Fetch the signed Y offset at DBR:$BE3A + offset.
83:9529   8   8   STA $0002         ; Stage the low Y displacement.
83:952C   8   8   BPL $83:9531      ; Nonnegative Y retains a zero extension.
83:952E   8   8   DEC $0003         ; Negative Y gets high byte $FF.
83:9531   8   8   REP #$20
83:9533  16   8   LDA $0000
83:9536  16   8   BIT $10           ; In word mode V receives +$11 bit 6.
83:9538  16   8   BVS $83:953E      ; Set means use positive X.
83:953A  16   8   EOR #$FFFF
83:953D  16   8   INC A             ; Otherwise finish negating the X offset.
83:953E  16   8   CLC
83:953F  16   8   ADC $0BAD         ; Add player integer X.
83:9542  16   8   STA $05           ; Set weapon X without changing its fraction.
83:9544  16   8   LDA $0BB0
83:9547  16   8   CLC
83:9548  16   8   ADC $0002         ; Add the staged signed Y displacement to player Y.
83:954B  16   8   STA $08           ; Store weapon integer Y.
83:954D  16   8   SEP #$20          ; Return with A8.
83:954F   8   8   RTL
```

### 82:83A3

Slot clearing leaves old position fractions intact.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and main phase.
82:83A7  16   8   STZ $02           ; Clear action and latch.
82:83A9  16   8   STZ $0E           ; Clear visibility and program flags.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C.
82:83AD  16   8   SEP #$20          ; Restore A8.
82:83AF   8   8   RTL
```

### 81:94A5

Player weapon mapper used by both firing helpers. A is narrow and X holds an allocated slot address.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero bypasses the ownership test.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request one also bypasses it.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Request four can proceed only with +$7D equal to zero.
81:94B1   8  16   LDA #$00          ; Refuse with Z set before committing activation.
81:94B3   8  16   RTS
```

### 81:94B4

Preserve the destination in Y while looking up a provisional weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Keep the free slot address in Y16.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Shift the request by one.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; Read the provisional ID from DBR:$BA76 + X.
81:94BC   8  16   STA $000A,Y       ; Stage the provisional byte in the free slot.
81:94BF   8  16   BNE $81:94CE      ; Nonzero skips the zero-ID substitutions.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; No substitution if +$55 is zero.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; A nonzero +$63 also skips substitution.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Substitute ID six.
81:94CE   8  16   LDA $33           ; Read the selected weapon offset.
81:94D0   8  16   BEQ $81:952F      ; Selector zero returns the base Buster result.
```

### 81:94D2

Special weapon energy check and first debit. Selector $0C assumes player +$34 zero.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; X16 reads both +$33 and +$34.
81:94D6  16  16   LDA $1F85,X       ; Load the energy word at $1F85 + X.
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; No whole point in bits 8 through 13 takes the rejection branch.
81:94DE  16  16   AND #$3FFF        ; Isolate the energy payload.
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract $0100 at $86:BA9E for selector $0C.
81:94E5  16  16   BPL $81:94EA      ; A nonnegative difference skips the clamp.
81:94E7  16  16   LDA #$0000        ; Clamp insufficient energy to zero.
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Write the remainder with flags $C000 set.
81:94F0  16  16   STZ $0004         ; Default additional ID offset to zero.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF        ; Isolate the low request byte.
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request four applies the second debit and ID offset.
```

### 81:94FD

Full-charge surcharge and actor offset.

```asm
; Source    M   X   Instruction       Interpretation
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF        ; Remove the marker bits again.
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Subtract the additional $0100 at $86:BAB0 for selector $0C.
81:9507  16  16   BPL $81:950C      ; Keep a nonnegative remainder.
81:9509  16  16   LDA #$0000        ; Otherwise clamp to zero. No second admission test.
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X       ; Update the flagged energy word.
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Set the additional actor offset to nine.
```

### 81:9518

Convert the selector byte to the player weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Only selector two takes the extra parameter clear.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X       ; Clear that parameter in its slot.
81:9524   8  16   LSR A             ; Divide the selector by two.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Add six to obtain the ordinary ID.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add nine when charged. Selector $0C gives $0C ordinarily or $15 charged.
81:952C   8  16   STA $000A,Y       ; Write the local weapon ID to the selected record.
```

### 81:952F

Successful mapper return.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Return the staged actor ID in A.
81:9532   8  16   TYX               ; Restore X from the nonzero slot address. Z clear indicates success even if the ID is zero.
```

### 81:9533

Common energy return preserves Z. Failure can enter in M16, success enters in M8.

```asm
; Source    M   X   Instruction       Interpretation
81:9533   8  16   SEP #$20          ; Force A8 without altering the result flag.
81:9535   8  16   RTS
```

### 81:943D

Direct-offset firing helper after the initial pose save at $81:942B.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; A count already at the active quota rejects the attempt.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; A pending one-based firing marker also blocks it.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Electric Spark selector $0C bypasses the early selector-$08 check.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0      ; Only the $08 exception tests ownership here.
81:9452   8   8   JSL $82833E       ; Search the eight-slot weapon pool. Returns M8/X16.
```

### 81:9456

Direct-offset producer. Marker and energy changes can precede rejection at +$3D.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; No slot returns through common cleanup.
81:9458   8  16   JSR $94A5         ; Map the requested weapon and debit eligible energy.
81:945B   8  16   BEQ $81:94A0      ; Z set rejects the request.
81:945D   8  16   INC A             ; Convert ID $15 to the one-based marker $16.
81:945E   8  16   STA $1F0D         ; Publish the marker.
81:9461   8  16   JSR $9FFA         ; Process firing control while preserving the slot address.
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472      ; If bit six is clear, skip the optional request.
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87           ; Consume bit six.
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD       ; Submit the additional control request.
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero player +$3D suppresses activation after mapping.
81:9476   8  16   INC $35           ; Increment the active weapon count.
81:9478   8  16   INC $0000,X       ; Set the free slot active.
81:947B   8  16   STZ $000B,X       ; Parameter zero selects the primary.
81:947E   8  16   JSR $9D3D         ; The secondary Buster helper returns early for a nonzero selector.
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY               ; Y receives the one-based marker with the accumulator high byte. The charged mapping previously loaded word nine.
81:9487   8  16   LDA $BB1F,Y       ; Normal $16 indexes $86:BB35, whose byte is one.
81:948A   8  16   BEQ $81:94A0      ; A zero gate skips pose setup even after activation.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50           ; Set the firing timer to 16.
81:9490   8  16   STZ $6F           ; Clear the pose latch.
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A             ; Double the saved pose byte.
81:9496   8  16   STA $003C,X       ; Store the offset in weapon +$3C.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07       ; Apply the player program.
```

### 81:94A0

Direct firing cleanup accepts exits both before and after widening X.

```asm
; Source    M   X   Instruction       Interpretation
81:94A0   8  16   SEP #$10          ; Normalize X8.
81:94A2   8   8   STZ $59           ; Consume the request even on failure.
81:94A4   8   8   RTS
```

### 81:93A8

Sequence-relative firing helper. This path saves a pose bias and also feeds the mapper.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the pose bias.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject at the active quota.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject an existing marker.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Selector $0C bypasses the special selector-$08 gate.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Reject when the selector-specific owner count is nonzero.
81:93C0   8   8   JSL $82833E       ; Allocate a player weapon, returning X16.
```

### 81:93C4

Sequence-relative producer adds the current flag nibble when deriving the muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Allocation failure exits.
81:93C6   8  16   JSR $94A5         ; Use the same mapper as the direct pose path.
81:93C9   8  16   BEQ $81:9426      ; Mapping failure exits.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Publish the one-based ID.
81:93CF   8  16   JSR $9FFA         ; Run firing control.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the optional request if bit six is clear.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87           ; Clear bit six.
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD       ; Submit the additional control request.
81:93E0   8  16   STZ $59           ; Consume the pending request.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Reject publication on a nonzero +$3D.
81:93E6   8  16   INC $35           ; Increment active count.
81:93E8   8  16   INC $0000,X       ; Activate the free record.
81:93EB   8  16   STZ $000B,X       ; Parameter zero selects the primary.
81:93EE   8  16   JSR $9D3D         ; Selector $0C bypasses the Buster-only secondary spawn.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y       ; Test the pose gate indexed by the firing marker.
81:93FA   8  16   BEQ $81:9426      ; Zero skips the pose path.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50           ; Set the firing timer.
81:9400   8  16   STZ $6F           ; Clear the pose latch.
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001         ; Keep the previous program countdown.
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Start the pose selected by bias and the old low flag nibble.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000         ; Combine bias with the new low flag nibble.
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Save the doubled byte at weapon +$3C.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the prior countdown.
```

### 81:9426

Sequence-relative cleanup. Early exits can have X8, later ones X16.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Reset narrow indexes.
81:9428   8   8   STZ $59           ; Clear the request and return.
81:942A   8   8   RTS
```

### 81:9A3F

Player selector to admission quota.

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Halve the even weapon selector.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; Selector $0C gives byte six, value three at $86:BABE.
81:9A46   8   8   STA $67           ; Set the active weapon limit.
```

### 81:89CB

Example direct caller from dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:89CB   8   8   LDA #$16          ; Pose $16 becomes offset $2C after doubling.
81:89CD   8   8   JSR $942B         ; Call the direct-offset firing helper.
```

### 81:942B

Store the direct pose argument. Resume the listing at the admission gate.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save the argument used to fill +$3C.
```

### 80:D233

Select the weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero calls the ordinary pass.
80:D238   8   8   JSR $D410         ; A nonzero selector invokes the restricted pass.
80:D23B   8   8   BRA $80:D240      ; Rejoin the scheduler.
```

### 80:D23D

Ordinary weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Dispatch active weapons in ascending slot order.
```

### 84:9B43

Shared receiver scan. D now belongs to the enemy. X will identify the weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Mask off the receiver HP marker.
84:9B4B   8  16   BEQ $84:9B79      ; Skip a zero HP receiver.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Skip a receiver with its gate set.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require prior visibility.
84:9B55   8  16   LDX #$1228        ; Begin at the same weapon pool head.
```

### 84:9B58

Scan only active weapon records with a clear +$30.

```asm
; Source    M   X   Instruction       Interpretation
84:9B58   8  16   SEP #$20          ; Each iteration returns to M8.
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip an empty slot.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Weapon initialization and some hit responses set this inhibit.
84:9B64   8  16   JSL $849C0E       ; Check overlap through both +$20 descriptors.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear tries the next slot.
84:9B6A   8  16   JMP $9E10         ; On contact use this weapon for the receiver response.
```

### 84:9B6D

Scan stride and miss return.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Repeat while below $1428.
84:9B79  16  16   SEP #$30          ; Restore M8/X8 on miss.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E10

Receiver +$28 and weapon +$0A select one response byte. Both special cases can change the weapon phase.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the weapon slot.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Use the weapon byte, here $15, as a column.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Scale the receiver row by two.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a relative row offset from DBR:$EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon column.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Clear the secondary result.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the column.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Initialize ordinary status to one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read the response byte at DBR:$EF37 + row offset + column.
84:9E43   8  16   BPL $84:9E53      ; Values below $80 follow the direct damage path.
84:9E45   8  16   STX $0000         ; Preserve the weapon slot before replacing X.
84:9E48   8  16   AND #$7F          ; Strip bit 7. The remaining value is already a byte offset.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Call a bank $84 word for the special response.
84:9E4E   8  16   LDX $0000         ; Restore weapon X.
84:9E51   8  16   BRA $84:9EA4      ; Skip the direct subtraction.
```

### 84:9E53

Normal hit handling. A surviving target changes the weapon to phase eight, including zero-damage rows.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58      ; Nonzero damage retains the default status.
84:9E55   8  16   STZ $0004         ; A zero entry clears the result but still reaches phase handling.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63      ; Column $19 uses a separate control request.
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; Column $15 skips that request.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2       ; Issue the optional control call.
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract this row and column from the low seven HP bits.
84:9E71   8  16   BMI $84:9E94      ; Negative reaches lethal handling.
84:9E73   8  16   BEQ $84:9E94      ; Zero also reaches lethal handling.
84:9E75   8  16   STA $27           ; Write the surviving HP.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2       ; Issue the shared hit control request.
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set weapon phase eight.
84:9E82   8  16   STZ $0002,X       ; Clear its action.
84:9E85   8  16   STZ $0003,X       ; Clear its entry latch.
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Column $1D alone bypasses the inhibit increment here.
84:9E8F   8  16   INC $0030,X       ; For $15 inhibit a second contact until the restore handler.
84:9E92   8  16   BRA $84:9EA0      ; Join the shared marker write.
```

### 84:9E94

Lethal direct hit and shared HP marker.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Set receiver HP to zero.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Set return status $FF.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set weapon phase six without clearing its action.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver HP byte before later response handling.
```

### 84:9EA4

Common continuation after special or direct response.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B         ; Reset the shared impact direction before later calculations.
```

### 84:9EE9

Special response $80 writes weapon phase four.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Reload the weapon address.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set phase four.
84:9EF1   8  16   STZ $0002,X       ; Clear its live action.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Skip inhibition for column $1D.
84:9EFB   8  16   INC $0030,X       ; Increment the weapon gate for $15.
84:9EFE   8  16   STZ $0004         ; Clear the primary status.
84:9F01   8  16   INC $0005         ; Increment the secondary status.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Issue the special response control request.
84:9F0A   8  16   RTS
```

### 84:9F0B

Special response $82 uses the same phase as a nonlethal direct hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000         ; Recover weapon X.
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Set phase eight without clearing action or entry latch here.
84:9F13   8  16   RTS
```

### 84:9EA9

Compute the impact direction from the weapon rate.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; A stationary weapon uses the position fallback.
84:9EAE   8  16   BPL $84:9EC0      ; A positive X rate keeps the default.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Set direction bit six for a negative X rate.
84:9EB5   8  16   BRA $84:9EC0      ; Proceed to impact bookkeeping.
```

### 84:9EB7

Fallback while the weapon has zero rate.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare weapon X with receiver X.
84:9EBC   8  16   BCC $84:9EC0      ; Keep the default if the weapon is to the left.
84:9EBE   8  16   BRA $84:9EB0      ; Otherwise set direction bit six.
```

### 84:9EC0

Preserve result and weapon X across the impact service, then return the response status.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Save primary status.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA               ; Save the secondary flag.
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Call the impact helper.
84:9ECD   8  16   PLX               ; Restore the weapon address.
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write the first impact word at weapon +$33.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Write the second at +$35.
84:9EDC  16  16   SEP #$30          ; Narrow A and indexes before popping byte statuses.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; Zero secondary flag skips setting V.
84:9EE1   8   8   SEP #$40          ; Set V for the flagged response.
84:9EE3   8   8   PLA               ; Return the original primary status in A.
84:9EE4   8   8   RTL
```

### 83:B2ED

Armored Armadillo example. Choose a response row from its current state.

```asm
; Source    M   X   Instruction       Interpretation
83:B2ED   8   8   LDA $27
83:B2EF   8   8   STA $39           ; Keep the initial HP.
83:B2F1   8   8   LDA $35
83:B2F3   8   8   TSB $11           ; Merge saved attributes.
83:B2F5   8   8   LDA $37
83:B2F7   8   8   BMI $83:B301      ; Negative state byte uses the alternate decision.
83:B2F9   8   8   AND #$01
83:B2FB   8   8   BEQ $83:B309      ; A clear low bit selects row eleven.
83:B2FD   8   8   LDA #$00
83:B2FF   8   8   BRA $83:B30B      ; Otherwise write row zero.
```

### 83:B301

Alternate Armadillo row choice.

```asm
; Source    M   X   Instruction       Interpretation
83:B301   8   8   LDA $33
83:B303   8   8   BNE $83:B309      ; A nonzero +$33 selects row eleven.
83:B305   8   8   LDA #$00
83:B307   8   8   BRA $83:B30B      ; Zero selects row zero.
```

### 83:B309

Select row zero or eleven, process the local immunity counter, then call the common scan.

```asm
; Source    M   X   Instruction       Interpretation
83:B309   8   8   LDA #$0B          ; Exposed row $0B.
83:B30B   8   8   STA $28           ; With weapon column $15 the protected row yields $80 and exposed row yields six.
83:B30D   8   8   LDA $38
83:B30F   8   8   BEQ $83:B32A      ; A zero timer goes straight to scanning.
83:B311   8   8   DEC $38           ; Decrement the active timer before contact.
83:B313   8   8   LDA $02
83:B315   8   8   CMP #$08
83:B317   8   8   BNE $83:B31F      ; Actions other than eight use the normal flicker test.
83:B319   8   8   LDA $03
83:B31B   8   8   CMP #$08
83:B31D   8   8   BCS $83:B32A      ; At substate eight or later skip the flicker test.
83:B31F   8   8   LDA $38
83:B321   8   8   LSR A
83:B322   8   8   LSR A
83:B323   8   8   LSR A
83:B324   8   8   BCC $83:B32A      ; Skip clearing bits when timer bit two was clear.
83:B326   8   8   LDA #$0E
83:B328   8   8   TRB $11           ; Clear the attribute mask.
83:B32A   8   8   JSL $849B43       ; Check player weapons with this receiver row.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/bosses/encounters/X1-ArmoredArmadillo.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp/Engine/PlayerWeaponPolicy.cs`
- `XSharp/Engine/Entities/Weapons/Weapon.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`

## Open questions

- The XSharp menu names electric_spark. PlayerWeaponPolicy.cs orders available definitions, Armadillo.cs recognizes column 21 and ArmoredArmadilloControl.cs assigns exposed damage six. The reviewed test injects that category into the boss. I found no dedicated Electric Spark emitter or charged split controller in the inspected managed code. Weapon.Reflect() is an empty virtual method. A boss deflection result alone does not verify weapon-side restoration, slot ordering or dual-counter timing.
- Only program control flow and flags are used here. The numeric duration of program two and the exact sequence of descriptor indices remain unresolved. The dash recovery offset is a verified example, not a universal muzzle displacement. Table reads assume normal DBR $86 and player +$34 zero.
- The first-word slot test does not itself reset +$02 or +$03. Ordinary release clears both, so a reused record from a different path could need separate analysis. No runtime or replay validation was performed. Other receivers can have different contact responses.
