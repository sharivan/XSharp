# X3 — Pause equipment opening, cursor and page dispatch

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The bank $00 pause dispatcher installs direct page $1ED8. Lifecycle, page and reserve actions use separate byte offsets into little-endian word tables in the program bank. The cursor also uses even offsets. The controller reads the mapped pressed bytes at $0A12 and $0A13. A native page request can preempt the Start test. On the equipment page, Start otherwise precedes movement. Reset clears $1FCE, which supplies bit 6 for the normally unavailable tenth weapon. XSharp excludes that cursor explicitly and intentionally keeps character switching disabled. The retained base and full traces show opening step 2 at relative sample 36 and active weapon navigation at 45. Recomputing the decoded decisions matched 270 recorded cursor rows and 330 stage-exit cases. The transfer rules also matched health, four reserves, cursor, nested phase, counters, full flag and lock on 3456 recorded rows across 54 sequences. These are offline comparisons with existing input and inventory fixtures.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu direct page, D = $1ED8 | +$01 | 1 | Lifecycle byte at $1ED9. Byte offsets 0, 2 and 4 dispatch opening, active and closing. | `00:C5BE`, `00:C5D6`, `00:C6B7`, `00:C70D`, `00:CA7C`, `00:CB3C` |
| Menu direct page, D = $1ED8 | +$02 | 1 | State byte at $1EDA. During opening 0 prepares and 2 activates. During active use, 0 selects weapons, 2 reserves, 4 exit. The remaining even entries through $14 route page and secondary transitions. | `00:C5C1`, `00:C5E6`, `00:C6A3`, `00:C6C0`, `00:C6C7`, `00:C710`, `00:C744`, `00:C759`, `00:C7D8`, `00:C878`, `00:C968`, `00:C9DB` |
| Menu direct page, D = $1ED8 | +$03 | 1 | Nested phase at $1EDB. Reserve offset 0 handles cursor input, 2 transfers energy. The slide handlers instead use zero or nonzero as an initialization flag. | `00:C6B9`, `00:C830`, `00:C8CE`, `00:C934`, `00:C99A`, `00:C9CA` |
| Menu direct page, D = $1ED8 | +$0A | 1 | Even cursor at $1EE2. Divide by two to obtain XSharp cursor IDs. Offsets 0 through $14 are weapon candidates, $16 through $1C are four tanks, $1E is exit. | `00:C651`, `00:C75E`, `00:C79D`, `00:C7C0`, `00:C7D1`, `00:C890`, `00:C948`, `00:D65B` |
| Menu direct page, D = $1ED8 | +$27 | 1 | Exit request at $1EFF. Initially cleared together with +$28. Incremented only on accepted stage exit. Close combines the byte with $80 at $1F37. | `00:C5FF`, `00:C6F8`, `00:CAD9`, `00:CB35`, `00:CB39` |
| Menu direct page, D = $1ED8 | +$28 | 1 | Remembered even weapon offset at $1F00. Written when entering the reserve or exit panel directly from weapons. | `00:C7B7`, `00:C7CD`, `00:C85B`, `00:C946` |
| Menu direct page, D = $1ED8 | +$2A | 1 | Reserve cadence in active transfer calls. Starts at two, reloads two every step. | `00:C8C8`, `00:C901`, `00:C907` |
| Menu direct page, D = $1ED8 | +$2B | 1 | Remaining health-step budget. Initially the low five charge bits, doubled only for exactly 14 units. Continues to drain after reaching the health cap. | `00:C8C4`, `00:C91B`, `00:C921`, `00:C92B` |
| Menu direct page, D = $1ED8 | +$2C | 1 | Selected reserve index from zero through three. The transfer uses this index even when other reserve bytes change. | `00:C8BB`, `00:C926` |
| Menu direct page, D = $1ED8 | +$2D | 1 | Full-tank flag. A nonzero value skips a tank decrement when the remaining budget is even. | `00:C8B2`, `00:C8C1`, `00:C91D`, `00:C924` |
| Menu direct page, D = $1ED8 | +$34 | 1 | Start bypass flag. Nonzero during transitions or a reserve transfer. Page keys are processed before this test. | `00:C655`, `00:C6DC`, `00:C740`, `00:C755`, `00:C8CA`, `00:C932`, `00:C9B9`, `00:C9E2` |
| Menu direct page, D = $1ED8 | +$35 | 1 | Opening copy of the selected weapon. Distinct from the return cursor at +$28. | `00:C653` |
| Menu direct page, D = $1ED8 | +$36 | 1 | Previous cursor used when redrawing the old weapon or tank. | `00:C760`, `00:C83E` |
| Menu direct page, D = $1ED8 | +$37 | 2 | Saved page and nested state as adjacent bytes. Return clears the high byte before restoring the pair with a single word store to +$02. | `00:C73A`, `00:C73E`, `00:C9CC`, `00:C9D9`, `00:C9DB` |
| Menu direct page, D = $1ED8 | +$39 | 1 | Value 4 blocks the secondary page Start action. The producer of this byte was not traced here. | `00:C9F6`, `00:C9FA` |
| Menu direct page, D = $1ED8 | +$3D | 1 | Secondary transition countdown. Initial $3C means 60 calls to the decrement path. | `00:C6D1`, `00:CA2E`, `00:CA4C`, `00:CA61` |
| Low RAM via DBR | $00B5 | 2 | Signed page displacement. Forward motion subtracts three until clamped at -115. Return adds three until clamped at zero. | `00:C61B`, `00:C9A1`, `00:C9C0`, `00:C9D0`, `00:C9E9` |
| Low RAM via DBR | $09FF | 1 | Current health. Admission uses bits 0 through 6, while transfer compares and increments the entire byte. | `00:C8A8`, `00:C8AB`, `00:C90F`, `00:C918` |
| Low RAM via DBR | $0A0B | 1 | Equipped weapon offset. Opening copies it to the menu. The closing routine writes a changed weapon only after filtering the cursor. | `00:C64E`, `00:D63E`, `00:D65D` |
| Low RAM via DBR | $0A12 | 2 | Little-endian mapped pressed word. Low byte bits $10 and $20 request page changes. High byte masks $01, $02, $04, $08, $10 and $40 mean Right, Left, Down, Up, Start and reserve use. | `00:C731`, `00:C74E`, `00:C6E0`, `00:C762`, `00:C845`, `00:C89F`, `00:C93F` |
| Low RAM via DBR | $0A8E | 1 | Player selector. A nonzero byte blocks reserve activation and can force the base weapon at close. | `00:C67F`, `00:C8A3`, `00:D637` |
| Low RAM via DBR | $1F5D | 1 | Bit 6 selects the alternative opening route. Close clears this bit. | `00:C6BB`, `00:C6BE`, `00:CB6E` |
| Low RAM via DBR | $1FAE | 2 | Stage at $1FAE and variant at $1FAF. Eligibility admits stages 1 through 8 except stage 5 variant 4, then checks progress. | `00:CEF4`, `00:CEFB`, `00:CF01`, `00:CF06` |
| Low RAM via DBR | $1FB7 + slot | 1 | Four consecutive tank bytes. Bit 7 marks ownership even with zero charge. Bits 0 through 4 hold the transfer amount. Normal full value is $8E. | `00:C7B2`, `00:C886`, `00:C8B4`, `00:C928`, `00:C955`, `00:CEB1`, `00:CECB`, `00:CEED` |
| Low RAM via DBR | $1FBC + 2 * slot | 1 | Weapon inventory flags. For nonzero cursor X, the same address is $1FBA + X. BIT reads bit 6 as V. The tenth candidate at $1FCE is cleared by the menu reset before the ordinary scan. | `00:C5CA`, `00:C77C`, `00:C798`, `00:CF0C`, `00:CF0F` |
| Low RAM via DBR | $1FD2 | 1 | Health capacity for admission and transfer. Equality suppresses healing but does not cancel an already active transfer. | `00:C8AD`, `00:C912` |
| Exit index table, DBR $06 | $BCBA + stage | 1 | For stages 1 through 8 the encoded offsets into $1FBC are $02, $0C, $0A, $00, $04, $06, $0E and $08. Each is already scaled to an even byte offset. | `00:CF08`, `00:CF0B`, `00:CF0C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Byte offset $00 in the bank $00 word table. Opening dispatcher. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Byte offset $02 in the bank $00 word table. Active menu. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Byte offset $04 in the bank $00 word table. Close and restore. |
| `00:C5EB` | `EF C5` | `00` | `00:C5EF` | `00:C5E8` | Byte offset $00 in the bank $00 word table. Prepare the menu and cursor. |
| `00:C5ED` | `A8 C6` | `00` | `00:C6A8` | `00:C5E8` | Byte offset $02 in the bank $00 word table. Activate the chosen page. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | Byte offset $00 in the bank $00 word table. Weapon navigation. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | Byte offset $02 in the bank $00 word table. Reserve actions. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | Byte offset $04 in the bank $00 word table. Exit navigation. |
| `00:C71B` | `96 C9` | `00` | `00:C996` | `00:C712` | Byte offset $06 in the bank $00 word table. Slide forward. |
| `00:C71D` | `EF C9` | `00` | `00:C9EF` | `00:C712` | Byte offset $08 in the bank $00 word table. Secondary-page input. |
| `00:C71F` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Byte offset $0A in the bank $00 word table. Wait for secondary action. |
| `00:C721` | `61 CA` | `00` | `00:CA61` | `00:C712` | Byte offset $0C in the bank $00 word table. Complete secondary action. |
| `00:C723` | `C6 C9` | `00` | `00:C9C6` | `00:C712` | Byte offset $0E in the bank $00 word table. Slide back. |
| `00:C725` | `2E CA` | `00` | `00:CA2E` | `00:C712` | Byte offset $10 in the bank $00 word table. Alternate opening countdown. |
| `00:C727` | `3F CA` | `00` | `00:CA3F` | `00:C712` | Byte offset $12 in the bank $00 word table. Reuse the waiting routine. |
| `00:C729` | `61 CA` | `00` | `00:CA61` | `00:C712` | Byte offset $14 in the bank $00 word table. Reuse the completion routine. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | Byte offset $00 in the bank $00 word table. Tank navigation and admission. |
| `00:C83A` | `01 C9` | `00` | `00:C901` | `00:C832` | Byte offset $02 in the bank $00 word table. Active transfer. |
| `00:A36D` | `BC C5` | `00` | `00:C5BC` | `00:A36C` | Reset state before further menu dispatch. |
| `00:8DDF` | `CE C5` | `00` | `00:C5CE` | `00:8DDE` | Call the common pause dispatcher through a tail jump. |
| `00:9CDC` | `CE C5` | `00` | `00:C5CE` | `00:9CDB` | Second branch into the same pause dispatcher. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Evaluate page transitions before Start. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Determine stage-exit eligibility. |
| `00:C7A1` | `C3 B6 04` | encoded | `04:B6C3` | `00:C7A0` | Preview the selected weapon using the even cursor offset. |
| `00:C930` | `AC CE` | `00` | `00:CEAC` | `00:C92F` | Repack reserves after the final health step. |
| `00:CB65` | `32 D6` | `00` | `00:D632` | `00:CB64` | Apply the filtered cursor on close. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8DDE

Enter the common pause dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:8DDE   8   8   JMP $C5CE         ; Jump to the pause loop. The target saves status and forces byte widths.
```

### 00:9CDB

Enter the same dispatcher from a second caller.

```asm
; Source    M   X   Instruction       Interpretation
00:9CDB   8   8   JMP $C5CE         ; Both caller paths converge on the menu direct-page wrapper.
```

### 00:A36C

Reach the pause reset from its outer caller.

```asm
; Source    M   X   Instruction       Interpretation
00:A36C   8   8   JMP $C5BC         ; The caller tail-jumps to the reset routine. Its first SEP normalizes widths.
```

### 00:C5BC

Reset the menu state and two other bytes before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C5BC   8   8   SEP #$30          ; Normalize A, X and Y to eight bits.
00:C5BE   8   8   STZ $1ED9         ; Clear lifecycle offset at $1ED9.
00:C5C1   8   8   STZ $1EDA         ; Clear page offset at $1EDA.
00:C5C4   8   8   STZ $1EDB         ; Clear nested phase at $1EDB.
00:C5C7   8   8   STZ $1FCD         ; Clear $1FCD.
00:C5CA   8   8   STZ $1FCE         ; Clear $1FCE. This is the exact byte tested for the normally unavailable cursor 10 at offset $14.
00:C5CD   8   8   RTS
```

### 00:C5CE

Install the menu direct page for the current dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP               ; Save the incoming status.
00:C5CF   8   8   PHD               ; Preserve the caller direct page.
00:C5D0   8   8   SEP #$30          ; Force 8-bit A and indexes for state tables.
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; Install direct page $1ED8. The next three bytes hold lifecycle, page and nested phase.
00:C5D6   8   8   LDX $01           ; Read the lifecycle byte without scaling.
00:C5D8   8   8   JSR ($C5E0,X)     ; Call one of the three bank-local handlers at offsets 0, 2 or 4.
00:C5DB   8   8   PLD               ; Restore the previous direct page.
00:C5DC   8   8   PLP               ; Restore the caller status before the common tail jump.
```

### 00:C5DD

Leave the pause direct-page wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:C5DD   8   8   JMP $DD59         ; Tail-jump after restoring caller status. The absolute jump has the same length for all M and X widths.
```

### 00:C5E6

Dispatch the two opening substeps.

```asm
; Source    M   X   Instruction       Interpretation
00:C5E6   8   8   LDX $02           ; During lifecycle 0, +$02 is an opening step.
00:C5E8   8   8   JMP ($C5EB,X)     ; Offsets zero and two select preparation and activation respectively.
```

### 00:C5EF

Prepare the equipment menu and capture the selected weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:C5EF   8   8   REP #$30          ; Widen A and both indexes for block copies and paired fields.
00:C5F1  16  16   PHB               ; Preserve DBR across the block move.
00:C5F2  16  16   LDX #$0300
00:C5F5  16  16   LDY #$BC00
00:C5F8  16  16   LDA #$01FF
00:C5FB  16  16   MVN $00,$7F       ; MVN copies $0200 bytes from $00:0300 to $7F:BC00. The length register counts bytes minus one.
00:C5FE  16  16   PLB               ; Restore the original data bank.
00:C5FF  16  16   STZ $27           ; Clear both the stage exit byte and the remembered weapon byte in one word store.
00:C601  16  16   LDA $1E5D
00:C604  16  16   STA $05           ; Save the word from $1E5D.
00:C606  16  16   LDA $1E60
00:C609  16  16   STA $08           ; Save the word from $1E60.
00:C60B  16  16   STZ $1E5D         ; Clear the original first word.
00:C60E  16  16   STZ $1E60         ; Clear the original second word.
00:C611  16  16   LDA $00BF
00:C614  16  16   STA $30           ; Save $00BF at +$30.
00:C616  16  16   LDA $00BD
00:C619  16  16   STA $32           ; Save $00BD at +$32.
00:C61B  16  16   STZ $00B5         ; Clear the scroll word later used for the page slide.
00:C61E  16  16   STZ $00B9         ; Clear the next display word at $00B9.
00:C621  16  16   STZ $00B7         ; Clear $00B7.
00:C624  16  16   STZ $00BB         ; Clear $00BB.
00:C627  16  16   SEP #$30          ; Resume byte fields.
00:C629   8   8   LDA $00C1
00:C62C   8   8   STA $3C           ; Preserve $00C1.
00:C62E   8   8   LDA $00CE
00:C631   8   8   STA $3E           ; Preserve $00CE.
00:C633   8   8   JSR $CF92         ; First menu setup helper.
00:C636   8   8   JSR $CFEA         ; Second menu setup helper.
00:C639   8   8   LDA $1F22
00:C63C   8   8   STA $3A           ; Remember the original byte at $1F22.
00:C63E   8   8   LDA #$04
00:C640   8   8   STA $1F22         ; Set $1F22 to four.
00:C643   8   8   STA $1F23         ; Set $1F23 to four.
00:C646   8   8   LDA #$06
00:C648   8   8   STA $1F21         ; Set $1F21 to six.
00:C64B   8   8   JSR $CB7B         ; Invoke the next setup routine before reading the equipped weapon.
00:C64E   8   8   LDA $0A0B         ; Read the selected weapon byte at $0A0B.
00:C651   8   8   STA $0A           ; Use it directly as the even cursor offset.
00:C653   8   8   STA $35           ; Keep a second copy of the opening selection.
00:C655   8   8   STZ $34           ; Clear the flag that normally inhibits Start.
00:C657   8   8   STZ $38           ; Clear the second byte of the saved page pair.
00:C659   8   8   STZ $2E           ; Reset +$2E.
00:C65B   8   8   JSR $CF1D         ; Run the opening update helper.
00:C65E   8   8   JSR $CF2E         ; Run the common cursor update before entering the next opening step.
00:C661   8   8   REP #$30          ; Re-enable word widths for two further block moves.
00:C663  16  16   PHB
00:C664  16  16   LDX #$9F74
00:C667  16  16   LDY #$08D1
00:C66A  16  16   LDA #$0006
00:C66D  16  16   MVN $06,$00       ; Copy seven bytes from $06:9F74 to $00:08D1.
00:C670  16  16   LDX #$1818
00:C673  16  16   LDY #$C840
00:C676  16  16   LDA #$00DF
00:C679  16  16   MVN $00,$7F       ; Copy $E0 bytes from $00:1818 to $7F:C840.
00:C67C  16  16   PLB               ; Restore DBR before the indexed read.
00:C67D  16  16   SEP #$30          ; Set byte widths.
00:C67F   8   8   LDA $0A8E
00:C682   8   8   LSR A             ; Divide the value at $0A8E by two to index the next byte lookup.
00:C683   8   8   TAY
00:C684   8   8   LDA $9F8F,Y       ; Index DB:$9F8F and pass the result in Y.
00:C687   8   8   TAY
00:C688   8   8   JSL $00872F       ; Submit the selected setup value.
00:C68C   8   8   STZ $1819         ; Clear the first of seven bytes separated by $20.
00:C68F   8   8   STZ $1839         ; Clear $1839.
00:C692   8   8   STZ $1859         ; Clear $1859.
00:C695   8   8   STZ $1879         ; Clear $1879.
00:C698   8   8   STZ $1899         ; Clear $1899.
00:C69B   8   8   STZ $18B9         ; Clear $18B9.
00:C69E   8   8   STZ $18D9         ; Clear the last byte, $18D9.
00:C6A1   8   8   LDA #$02
00:C6A3   8   8   STA $02           ; Opening step 2 comes next. The outer lifecycle is still zero.
00:C6A5   8   8   JMP $CD6E         ; Tail-call the common update.
```

### 00:C6A8

Activate the ordinary equipment page.

```asm
; Source    M   X   Instruction       Interpretation
00:C6A8   8   8   PHD               ; Preserve D = $1ED8.
00:C6A9   8   8   PEA $0000
00:C6AC   8   8   PLD               ; Set D to zero for the setup helper.
00:C6AD   8   8   LDX #$01
00:C6AF   8   8   LDY #$02
00:C6B1   8   8   JSR $8625         ; Call with X = 1 and Y = 2.
00:C6B4   8   8   PLD               ; Restore the menu direct page.
00:C6B5   8   8   LDA #$02
00:C6B7   8   8   STA $01           ; Change lifecycle to 2, the active loop.
00:C6B9   8   8   STZ $03           ; Reset nested phase.
00:C6BB   8   8   BIT $1F5D         ; Read bit 6 of $1F5D through the overflow flag.
00:C6BE   8   8   BVS $00:C6C5      ; A set bit selects an alternate opening state.
00:C6C0   8   8   STZ $02           ; Default to weapon navigation at page offset zero.
00:C6C2   8   8   JMP $CD6E         ; Finish through the common update.
```

### 00:C6C5

Initialize the alternate opening state.

```asm
; Source    M   X   Instruction       Interpretation
00:C6C5   8   8   LDA #$10
00:C6C7   8   8   STA $02           ; Select page offset $10 for the next active dispatch.
00:C6C9   8   8   INC $34           ; Raise the flag that bypasses the normal Start check.
00:C6CB   8   8   LDA #$02
00:C6CD   8   8   STA $38           ; Initialize +$38 to two.
00:C6CF   8   8   LDA #$3C
00:C6D1   8   8   STA $3D           ; Initialize +$3D to $3C.
00:C6D3   8   8   JMP $CD6E         ; Join the common update.
```

### 00:C6D6

Check page-selection input before Start and the active cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E         ; Run the common menu update. Its prologue saves status and D.
00:C6D9   8   8   JSR $C72B         ; Process native page keys first. This helper can change +$02 and set +$34 on this call.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; Any nonzero page flag bypasses the Start test.
00:C6E0   8   8   LDA $0A13         ; Use the high byte of the mapped pressed word.
00:C6E3   8   8   BIT #$10
00:C6E5   8   8   BEQ $00:C710      ; Without Start ($1000), dispatch the active menu state.
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; The BPL excludes valid offsets 6 and above from equipment-page Start handling.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B      ; Start on weapons or tanks takes the close path directly. Only page offset 4 checks stage exit.
00:C6F3   8   8   JSR $CEF4         ; Read the stage-specific exit permission.
00:C6F6   8   8   BEQ $00:C70F      ; A denied request returns here without running the cursor handler.
00:C6F8   8   8   INC $27           ; Increment the exit request byte for an allowed exit.
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B       ; Issue the CPU-side command for the accepted request.
00:C700   8   8   PHD               ; Keep the menu direct page on the stack.
00:C701   8   8   PEA $0000
00:C704   8   8   PLD               ; Temporarily switch D to zero.
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E         ; Invoke the common routine with A = $3C.
00:C70A   8   8   PLD               ; Restore the menu direct page.
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Set lifecycle offset 4 for the closing routine.
00:C70F   8   8   RTS               ; Return to the lifecycle dispatcher.
```

### 00:C710

Dispatch the current page using an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; Use +$02 as an unscaled offset from 0 through $14 for the eleven listed entries.
00:C712   8   8   JMP ($C715,X)     ; Indirect jump through the bank $00 table at $C715. No bounds guard is present here.
```

### 00:C72B

Request the forward page transition.

```asm
; Source    M   X   Instruction       Interpretation
00:C72B   8   8   LDA $02
00:C72D   8   8   CMP #$06
00:C72F   8   8   BPL $00:C74A      ; For states 6 and above, test the reverse transition instead.
00:C731   8   8   LDA $0A12         ; Read the low byte of the pressed word.
00:C734   8   8   BIT #$10
00:C736   8   8   BEQ $00:C74A      ; On a clear $10 bit, the test at $C74A receives this input byte in A.
00:C738   8   8   LDA $02
00:C73A   8   8   STA $37           ; Save the current equipment state.
00:C73C   8   8   LDA $03
00:C73E   8   8   STA $38           ; Save its nested state.
00:C740   8   8   INC $34           ; Make the page flag nonzero before the Start branch runs.
00:C742   8   8   LDA #$06
00:C744   8   8   STA $02           ; Select forward transition state 6.
00:C746   8   8   STZ $03           ; Reset its nested state.
00:C748   8   8   BRA $00:C75D      ; Return to the active loop.
```

### 00:C74A

Check the return page request.

```asm
; Source    M   X   Instruction       Interpretation
00:C74A   8   8   CMP #$08          ; For secondary states, compare the state with 8. The other incoming edge carries the low input byte, so an equality there cannot also have bit $20 set.
00:C74C   8   8   BNE $00:C75D      ; Only equality permits the reverse key check.
00:C74E   8   8   LDA $0A12
00:C751   8   8   BIT #$20
00:C753   8   8   BEQ $00:C75D      ; Without pressed bit $20, leave the page untouched.
00:C755   8   8   INC $34           ; Increment the page flag.
00:C757   8   8   LDA #$0E
00:C759   8   8   STA $02           ; Select reverse transition state $0E.
00:C75B   8   8   STZ $03           ; Clear the nested state.
00:C75D   8   8   RTS               ; The active loop re-reads the resulting state on this same update.
```

### 00:C75E

Begin the weapon column search, checking Down first.

```asm
; Source    M   X   Instruction       Interpretation
00:C75E   8   8   LDX $0A           ; X is an even cursor offset.
00:C760   8   8   STX $36           ; Remember the former cursor for the highlight update.
00:C762   8   8   LDA $0A13         ; Read the high input byte.
00:C765   8   8   BIT #$04
00:C767   8   8   BEQ $00:C783      ; If Down is clear, test Up.
00:C769   8   8   INX               ; Advance twice to the next even candidate.
00:C76A   8   8   INX
00:C76B   8   8   CPX #$16
00:C76D   8   8   BNE $00:C771      ; An offset equal to $16 is outside the weapon column.
00:C76F   8   8   LDX #$00          ; Wrap to the starting weapon at offset zero.
00:C771   8   8   CPX $0A
00:C773   8   8   BNE $00:C778      ; Continue testing until the scan comes back to the original cursor.
00:C775   8   8   JMP $C7E5         ; No alternative was found. Skip all change writes and feedback.
```

### 00:C778

Accept the base weapon or an available candidate.

```asm
; Source    M   X   Instruction       Interpretation
00:C778   8   8   CPX #$00
00:C77A   8   8   BEQ $00:C79D      ; Zero bypasses the ownership test. At X = 0 the same base address $1FBA belongs to tank 3.
00:C77C   8   8   BIT $1FBA,X       ; BIT reads V from bit 6 of the candidate byte at $1FBA + X.
00:C77F   8   8   BVS $00:C79D      ; A set bit accepts the candidate even if its energy is zero.
00:C781   8   8   BRA $00:C769      ; A locked entry restarts the forward scan.
```

### 00:C783

Search upward, wrapping zero to $14.

```asm
; Source    M   X   Instruction       Interpretation
00:C783   8   8   BIT #$08
00:C785   8   8   BEQ $00:C7AE      ; Without Up, continue to the horizontal checks.
00:C787   8   8   DEX               ; Subtract two for the preceding weapon slot.
00:C788   8   8   DEX
00:C789   8   8   BPL $00:C78D      ; A nonnegative result needs no wrap.
00:C78B   8   8   LDX #$14          ; Wrap to candidate $14. Its bit 6 at $1FCE was cleared by the reset at $00:C5CA.
00:C78D   8   8   CPX $0A
00:C78F   8   8   BNE $00:C794      ; If the scan is back at the old cursor, do not redraw.
00:C791   8   8   JMP $C7E5         ; Use the unchanged-cursor exit.
```

### 00:C794

Commit an accepted weapon and update both highlights.

```asm
; Source    M   X   Instruction       Interpretation
00:C794   8   8   CPX #$00
00:C796   8   8   BEQ $00:C79D      ; The base weapon bypasses ownership in this direction too.
00:C798   8   8   BIT $1FBA,X       ; Test availability in bit 6 of the candidate byte.
00:C79B   8   8   BVC $00:C787      ; Reject missing candidates.
00:C79D   8   8   STX $0A           ; Store the accepted even offset.
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3       ; Pass the new offset in A for the weapon preview.
00:C7A4   8   8   SEP #$30          ; Reassert M8/X8 before the highlight routines.
00:C7A6   8   8   JSR $C7E8         ; Use +$36 for the former selection.
00:C7A9   8   8   JSR $C80C         ; Use +$0A for the new selection.
00:C7AC   8   8   BRA $00:C7DF      ; Join the change feedback path.
```

### 00:C7AE

Move from a weapon to the reserve group or exit.

```asm
; Source    M   X   Instruction       Interpretation
00:C7AE   8   8   BIT #$01
00:C7B0   8   8   BEQ $00:C7C9      ; Check Right before Left.
00:C7B2   8   8   LDA $1FB7         ; Read the first reserve slot.
00:C7B5   8   8   BPL $00:C7CD      ; Bit 7 clear routes to exit instead, even when a later tank might exist.
00:C7B7   8   8   STX $28           ; Keep the selected weapon offset for a later return.
00:C7B9   8   8   LDA #$30
00:C7BB   8   8   JSR $D415         ; Update the reserve panel.
00:C7BE   8   8   LDX #$16
00:C7C0   8   8   STX $0A           ; Place the cursor at $16, the first tank.
00:C7C2   8   8   JSR $C8E9         ; Refresh the selected reserve entry.
00:C7C5   8   8   LDA #$02
00:C7C7   8   8   BRA $00:C7D8      ; Commit page state 2 through the shared exit.
```

### 00:C7C9

Move to exit, commit a new panel, or finish an unchanged weapon call.

```asm
; Source    M   X   Instruction       Interpretation
00:C7C9   8   8   BIT #$02
00:C7CB   8   8   BEQ $00:C7E5      ; When Left is clear, skip change feedback.
00:C7CD   8   8   STX $28           ; Remember the weapon before leaving the weapon column.
00:C7CF   8   8   LDX #$1E
00:C7D1   8   8   STX $0A           ; Exit has cursor $1E.
00:C7D3   8   8   JSR $C987         ; Update its highlight.
00:C7D6   8   8   LDA #$04          ; Exit uses state offset 4.
00:C7D8   8   8   STA $02           ; Commit the chosen panel.
00:C7DA   8   8   STZ $03           ; Clear its nested state.
00:C7DC   8   8   JSR $C7E8         ; Redraw the former weapon selection.
00:C7DF   8   8   LDA #$1C
00:C7E1   8   8   JSL $01802B       ; Notify the CPU command handler of a selection change.
00:C7E5   8   8   JMP $CF2E         ; Finish with the shared update, including the no-change path.
```

### 00:C830

Dispatch reserve navigation or its transfer phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03           ; Use +$03 as an already scaled offset.
00:C832   8   8   JSR ($C838,X)     ; Call the local word at $C838 or $C83A.
00:C835   8   8   JMP $CF2E         ; Both reserve routines rejoin the common update.
```

### 00:C83C

Convert the reserve cursor to a slot and handle vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
00:C83C   8   8   LDA $0A
00:C83E   8   8   STA $36           ; Preserve the old even cursor offset.
00:C840   8   8   SEC
00:C841   8   8   SBC #$16          ; Subtract $16 then halve, mapping offsets $16, $18, $1A, $1C to slots 0 through 3.
00:C843   8   8   LSR A
00:C844   8   8   TAX
00:C845   8   8   LDA $0A13
00:C848   8   8   BIT #$0C
00:C84A   8   8   BEQ $00:C852      ; Any vertical direction takes priority over both horizontal edges.
00:C84C   8   8   TXA
00:C84D   8   8   EOR #$02          ; Toggle the row bit of the slot index without changing its column.
00:C84F   8   8   TAX
00:C850   8   8   BRA $00:C886      ; Verify ownership before accepting the target.
```

### 00:C852

Check Left before Right in the reserve group.

```asm
; Source    M   X   Instruction       Interpretation
00:C852   8   8   BIT #$02
00:C854   8   8   BEQ $00:C866      ; Without Left, test Right.
00:C856   8   8   DEX               ; Compute the preceding slot in byte arithmetic.
00:C857   8   8   TXA
00:C858   8   8   LSR A
00:C859   8   8   BCC $00:C886      ; If the result is even, test the other slot on this row.
00:C85B   8   8   LDA $28
00:C85D   8   8   STA $0A           ; Leaving the left column restores the remembered weapon.
00:C85F   8   8   JSR $C80C         ; Refresh its selection.
00:C862   8   8   LDA #$00
00:C864   8   8   BRA $00:C878      ; Commit state zero.
```

### 00:C866

Handle Right and departures from the reserve group.

```asm
; Source    M   X   Instruction       Interpretation
00:C866   8   8   BIT #$01
00:C868   8   8   BEQ $00:C89F      ; Only a call without direction input reaches the use-reserve test.
00:C86A   8   8   INX               ; Try the next slot.
00:C86B   8   8   TXA
00:C86C   8   8   LSR A
00:C86D   8   8   BCS $00:C886      ; An odd result is a same-row candidate. An even result leaves the right column.
00:C86F   8   8   LDA #$1E
00:C871   8   8   STA $0A           ; Select exit, also used when a candidate is missing.
00:C873   8   8   JSR $C987         ; Refresh the exit highlight.
00:C876   8   8   LDA #$04
00:C878   8   8   STA $02           ; Commit weapon state zero or exit state four.
00:C87A   8   8   STZ $03           ; Reset the nested state.
00:C87C   8   8   JSR $C8D1         ; Refresh the former tank.
00:C87F   8   8   LDA #$3C
00:C881   8   8   JSR $D415         ; Redraw the inactive reserve panel.
00:C884   8   8   BRA $00:C898      ; Join the change feedback path.
```

### 00:C886

Check the candidate tank and store the new cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C886   8   8   LDA $1FB7,X       ; Read one of four consecutive reserve bytes.
00:C889   8   8   BPL $00:C86F      ; A clear ownership bit falls back to exit, even for a vertical move.
00:C88B   8   8   TXA
00:C88C   8   8   ASL A
00:C88D   8   8   CLC
00:C88E   8   8   ADC #$16          ; Convert the slot back to an even cursor with 2 * slot + $16.
00:C890   8   8   STA $0A           ; Commit the new cursor.
00:C892   8   8   JSR $C8D1         ; Refresh the former slot.
00:C895   8   8   JSR $C8E9         ; Refresh the new slot.
00:C898   8   8   LDA #$1C
00:C89A   8   8   JSL $01802B       ; Issue change feedback.
00:C89E   8   8   RTS               ; Return to the reserve dispatcher.
```

### 00:C89F

Start a reserve transfer only on a use edge with an eligible player and charge.

```asm
; Source    M   X   Instruction       Interpretation
00:C89F   8   8   BIT #$40
00:C8A1   8   8   BEQ $00:C8D0      ; Require the high input byte mask $40, corresponding to word $4000.
00:C8A3   8   8   LDA $0A8E
00:C8A6   8   8   BNE $00:C8D0      ; A nonzero player selector blocks transfer.
00:C8A8   8   8   LDA $09FF
00:C8AB   8   8   AND #$7F          ; Mask the high bit only for the admission comparison.
00:C8AD   8   8   CMP $1FD2
00:C8B0   8   8   BEQ $00:C8D0      ; Reject equality with the health cap. The branch is an equality test.
00:C8B2   8   8   STZ $2D           ; Assume a partial tank initially.
00:C8B4   8   8   LDA $1FB7,X
00:C8B7   8   8   AND #$1F          ; Use the low five energy bits of the selected byte.
00:C8B9   8   8   BEQ $00:C8D0      ; Zero energy ends the request before setting a lock.
00:C8BB   8   8   STX $2C           ; Remember the zero-based slot.
00:C8BD   8   8   CMP #$0E
00:C8BF   8   8   BNE $00:C8C4      ; Only an initial value of 14 doubles the transfer budget.
00:C8C1   8   8   INC $2D           ; Set the full-tank flag.
00:C8C3   8   8   ASL A
00:C8C4   8   8   STA $2B           ; Store 28 for a full tank or the original count for a partial tank.
00:C8C6   8   8   LDA #$02
00:C8C8   8   8   STA $2A           ; Initialize the two-call cadence.
00:C8CA   8   8   STA $34           ; Set the Start lock to two.
00:C8CC   8   8   LDA #$02
00:C8CE   8   8   STA $03           ; Select the transfer routine on the next reserve dispatch.
00:C8D0   8   8   RTS
```

### 00:C901

Consume the selected reserve with a two-call cadence.

```asm
; Source    M   X   Instruction       Interpretation
00:C901   8   8   DEC $2A           ; Count down once per transfer call.
00:C903   8   8   BNE $00:C936      ; A nonzero count skips the health and energy changes.
00:C905   8   8   LDA #$02
00:C907   8   8   STA $2A           ; Restore two calls until the next change.
00:C909   8   8   LDA #$15
00:C90B   8   8   JSL $01802B       ; Issue the CPU-side step command.
00:C90F   8   8   LDA $09FF
00:C912   8   8   CMP $1FD2         ; This time compare the unmasked health byte against the cap.
00:C915   8   8   BEQ $00:C91B      ; At the cap skip only the health increment. The budget continues to drain.
00:C917   8   8   INC A
00:C918   8   8   STA $09FF         ; Write one additional health point.
00:C91B   8   8   DEC $2B           ; Decrement the remaining step budget.
00:C91D   8   8   LDA $2D
00:C91F   8   8   BEQ $00:C926      ; A partial tank spends one energy unit per step.
00:C921   8   8   LDA $2B
00:C923   8   8   LSR A
00:C924   8   8   BCC $00:C92B      ; For a full tank, skip expenditure on even remaining counts.
00:C926   8   8   LDX $2C
00:C928   8   8   DEC $1FB7,X       ; Decrement the selected reserve byte.
00:C92B   8   8   LDA $2B
00:C92D   8   8   BNE $00:C936      ; Only the last step triggers repacking.
00:C92F   8   8   JSR $CEAC         ; Repack charge across the owned prefix.
00:C932   8   8   STZ $34           ; Release the Start lock.
00:C934   8   8   STZ $03           ; Return to reserve navigation with the current cursor.
00:C936   8   8   LDA #$30
00:C938   8   8   JSR $D521         ; Refresh the health display.
00:C93B   8   8   JSR $D485         ; Refresh the reserves before returning.
00:C93E   8   8   RTS
```

### 00:C93F

From exit, Right returns to the remembered weapon first.

```asm
; Source    M   X   Instruction       Interpretation
00:C93F   8   8   LDA $0A13
00:C942   8   8   BIT #$01          ; Test Right before Left on this panel.
00:C944   8   8   BEQ $00:C951      ; Only an absent Right edge permits the Left test.
00:C946   8   8   LDA $28
00:C948   8   8   STA $0A           ; Restore the remembered weapon offset.
00:C94A   8   8   JSR $C80C         ; Highlight the restored weapon.
00:C94D   8   8   LDA #$00
00:C94F   8   8   BRA $00:C968      ; Commit state zero.
```

### 00:C951

From exit, Left enters the first tank if present.

```asm
; Source    M   X   Instruction       Interpretation
00:C951   8   8   BIT #$02
00:C953   8   8   BEQ $00:C975      ; Without Left, leave the panel unchanged.
00:C955   8   8   LDA $1FB7
00:C958   8   8   BPL $00:C946      ; A missing first tank restores the remembered weapon.
00:C95A   8   8   LDA #$16
00:C95C   8   8   STA $0A           ; Choose cursor $16, the first tank.
00:C95E   8   8   JSR $C8E9         ; Update its selection.
00:C961   8   8   LDA #$30
00:C963   8   8   JSR $D415         ; Refresh the reserve panel.
00:C966   8   8   LDA #$02
00:C968   8   8   STA $02           ; Publish state zero or two.
00:C96A   8   8   STZ $03           ; Reset the nested phase.
00:C96C   8   8   JSR $C978         ; Restore the inactive exit highlight.
00:C96F   8   8   LDA #$1C
00:C971   8   8   JSL $01802B       ; Send change feedback.
00:C975   8   8   JMP $CF2E         ; Tail-call the common update.
```

### 00:C996

Advance the forward page slide three units per update.

```asm
; Source    M   X   Instruction       Interpretation
00:C996   8   8   LDA $03
00:C998   8   8   BNE $00:C99F      ; Run setup only when the nested state is zero.
00:C99A   8   8   INC $03           ; Mark setup complete.
00:C99C   8   8   JSR $CAA9         ; Initialize the slide.
00:C99F   8   8   REP #$20          ; Use a word for the horizontal offset.
00:C9A1  16   8   LDA $00B5
00:C9A4  16   8   SEC
00:C9A5  16   8   SBC #$0003        ; Subtract three each visit.
00:C9A8  16   8   CMP #$FF8D
00:C9AB  16   8   BPL $00:C9C0      ; While the result is at least -115 in this range, store it without changing page.
00:C9AD  16   8   SEP #$20          ; The first overshoot commits the new state using byte stores.
00:C9AF   8   8   LDA #$02
00:C9B1   8   8   STA $38           ; Set the remembered nested byte to 2.
00:C9B3   8   8   LDA #$08
00:C9B5   8   8   STA $02           ; Enter page state 8.
00:C9B7   8   8   STZ $03           ; Reset the current nested phase.
00:C9B9   8   8   STZ $34           ; Clear the transition flag.
00:C9BB   8   8   REP #$20
00:C9BD  16   8   LDA #$FF8D        ; Clamp to -115. Starting at zero, completion takes 39 calls.
00:C9C0  16   8   STA $00B5         ; Store the new horizontal word.
00:C9C3  16   8   JMP $CF2E         ; Continue in the common update.
```

### 00:C9C6

Return to the saved equipment state.

```asm
; Source    M   X   Instruction       Interpretation
00:C9C6   8   8   LDA $03
00:C9C8   8   8   BNE $00:C9CE      ; Skip setup after the first update.
00:C9CA   8   8   INC $03           ; Advance the nested state once.
00:C9CC   8   8   STZ $38           ; Clear the upper byte of the pair that will restore the page and nested state.
00:C9CE   8   8   REP #$20          ; Operate on the signed scroll word.
00:C9D0  16   8   LDA $00B5
00:C9D3  16   8   CLC
00:C9D4  16   8   ADC #$0003        ; Move three units toward zero.
00:C9D7  16   8   BMI $00:C9E9      ; Continue while the new offset remains negative.
00:C9D9  16   8   LDA $37           ; Read the saved page and the cleared nested byte together.
00:C9DB  16   8   STA $02           ; Restore both +$02 and +$03 in one word store.
00:C9DD  16   8   SEP #$20
00:C9DF   8   8   JSR $CA81         ; Refresh the equipment page.
00:C9E2   8   8   STZ $34           ; Re-enable normal Start handling.
00:C9E4   8   8   REP #$20
00:C9E6  16   8   LDA #$0000        ; Clamp to zero after 39 calls from -115.
00:C9E9  16   8   STA $00B5         ; Publish the horizontal offset.
00:C9EC  16   8   JMP $CF2E         ; Rejoin the shared update.
```

### 00:C9EF

Identify the action gate on the secondary page.

```asm
; Source    M   X   Instruction       Interpretation
00:C9EF   8   8   LDA $0A13
00:C9F2   8   8   BIT #$10
00:C9F4   8   8   BEQ $00:CA2B      ; No Start edge goes straight to the final update.
00:C9F6   8   8   LDA $39
00:C9F8   8   8   CMP #$04
00:C9FA   8   8   BEQ $00:CA2B      ; The value 4 at +$39 also bypasses the action.
00:C9FC   8   8   LDA #$1D
00:C9FE   8   8   JSL $01802B       ; Issue the CPU-side feedback command.
00:CA02   8   8   LDA #$40
00:CA04   8   8   TSB $1F5E         ; Set bit 6 at $1F5E.
00:CA07   8   8   LDA $0A8E
00:CA0A   8   8   LSR A
00:CA0B   8   8   CLC
00:CA0C   8   8   ADC #$2D
00:CA0E   8   8   JSL $00E97B       ; Pass the halved selector plus $2D to the next service.
00:CA12   8   8   INC $02           ; Increment twice for the next even state. The alternate path at $CA3D also enters here.
00:CA14   8   8   INC $02
00:CA16   8   8   STZ $0A0E         ; Clear the two current input bytes.
00:CA19   8   8   STZ $0A0F         ; Clear the high byte.
00:CA1C   8   8   PHD
00:CA1D   8   8   PEA $1898
00:CA20   8   8   PLD               ; Use D = $1898 for the following request.
00:CA21   8   8   LDA $0B
00:CA23   8   8   CLC
00:CA24   8   8   ADC #$02
00:CA26   8   8   JSL $04B967       ; Pass that slot byte +$0B plus two to the helper.
00:CA2A   8   8   PLD               ; Restore the menu direct page.
00:CA2B   8   8   JMP $CF2E         ; Join the common tail.
```

### 00:CA2E

Count down the alternate opening.

```asm
; Source    M   X   Instruction       Interpretation
00:CA2E   8   8   DEC $3D           ; The branch from $C6C5 seeds this counter with $3C.
00:CA30   8   8   BNE $00:CA2B      ; While nonzero, finish the menu update without advancing.
00:CA32   8   8   LDA #$40
00:CA34   8   8   TSB $1F5E         ; Set bit 6 of $1F5E.
00:CA37   8   8   LDA #$2F
00:CA39   8   8   JSL $00E97B       ; Submit the alternate selector.
00:CA3D   8   8   BRA $00:CA12      ; Advance by two through the shared state transition.
```

### 00:CA3F

Wait for the shared secondary transition.

```asm
; Source    M   X   Instruction       Interpretation
00:CA3F   8   8   STZ $0A0E         ; Clear the current input word one byte at a time.
00:CA42   8   8   STZ $0A0F         ; Clear its high byte.
00:CA45   8   8   LDA $0060
00:CA48   8   8   BNE $00:CA5E      ; A nonzero $0060 stalls advancement.
00:CA4A   8   8   LDA #$3C
00:CA4C   8   8   STA $3D           ; Set the final wait to $3C calls.
00:CA4E   8   8   PHD
00:CA4F   8   8   PEA $1898
00:CA52   8   8   PLD               ; Use D = $1898 while reading that slot.
00:CA53   8   8   LDA $0B
00:CA55   8   8   JSL $04B967       ; Submit its +$0B selector.
00:CA59   8   8   PLD               ; Restore menu D.
00:CA5A   8   8   INC $02           ; Add two to the page state using successive byte increments.
00:CA5C   8   8   INC $02
00:CA5E   8   8   JMP $CF2E         ; Finish the update.
```

### 00:CA61

Finish secondary selection by requesting close.

```asm
; Source    M   X   Instruction       Interpretation
00:CA61   8   8   DEC $3D
00:CA63   8   8   BNE $00:CA7E      ; Defer until +$3D expires.
00:CA65   8   8   LDA $1FFF
00:CA68   8   8   EOR #$02          ; Toggle bit 1 of $1FFF.
00:CA6A   8   8   STA $1FFF         ; Save the changed byte.
00:CA6D   8   8   STZ $0A           ; Select base weapon offset zero.
00:CA6F   8   8   LDA #$76
00:CA71   8   8   STA $09DA         ; Set the byte at $09DA to $76.
00:CA74   8   8   STZ $09DB         ; Clear its following byte.
00:CA77   8   8   STZ $0A7B         ; Clear $0A7B.
00:CA7A   8   8   LDA #$04
00:CA7C   8   8   STA $01           ; Request lifecycle 4 for close.
00:CA7E   8   8   JMP $CF2E         ; Finish the current call.
```

### 00:CAD1

Choose the exit or regular closing branch.

```asm
; Source    M   X   Instruction       Interpretation
00:CAD1   8   8   LDY #$FF
00:CAD3   8   8   LDA #$FE
00:CAD5   8   8   JSL $00856D       ; Enter the common close helper.
00:CAD9   8   8   LDA $27
00:CADB   8   8   BEQ $00:CAE8      ; A clear exit request takes the normal close path.
00:CADD   8   8   PHD
00:CADE   8   8   PEA $0000
00:CAE1   8   8   PLD               ; Temporarily switch D to zero.
00:CAE2   8   8   JSR $8641         ; Invoke the exit-specific routine.
00:CAE5   8   8   PLD               ; Restore the menu direct page.
00:CAE6   8   8   BRA $00:CAF5      ; Join the shared restoration path.
```

### 00:CAE8

Prepare a regular close.

```asm
; Source    M   X   Instruction       Interpretation
00:CAE8   8   8   PHD
00:CAE9   8   8   PEA $0000
00:CAEC   8   8   PLD               ; Use zero direct page temporarily.
00:CAED   8   8   LDX #$01
00:CAEF   8   8   LDY #$02
00:CAF1   8   8   JSR $8647         ; Call the normal close routine with X = 1 and Y = 2.
00:CAF4   8   8   PLD               ; Restore menu D before reading saved fields.
```

### 00:CB35

Reset the menu state and apply the chosen equipment on close.

```asm
; Source    M   X   Instruction       Interpretation
00:CB35   8   8   LDA $27
00:CB37   8   8   ORA #$80
00:CB39   8   8   STA $1F37         ; Publish $80 OR the stage exit byte to $1F37.
00:CB3C   8   8   STZ $01           ; Reset lifecycle.
00:CB3E   8   8   STZ $02           ; Clear the active page.
00:CB40   8   8   STZ $03           ; Clear the nested phase.
00:CB42   8   8   JSR $CFCB         ; First restoration helper.
00:CB45   8   8   JSR $D0A5         ; Second restoration helper.
00:CB48   8   8   PHB
00:CB49   8   8   REP #$30          ; Widen A and both indexes.
00:CB4B  16  16   LDX #$C840
00:CB4E  16  16   LDY #$1818
00:CB51  16  16   LDA #$00DF
00:CB54  16  16   MVN $7F,$00       ; Reverse the opening copy from $7F:C840 to $00:1818 for $E0 bytes.
00:CB57  16  16   PLB               ; Restore DBR.
00:CB58  16  16   LDA $30
00:CB5A  16  16   STA $00BF         ; Restore $00BF.
00:CB5D  16  16   LDA $32
00:CB5F  16  16   STA $00BD         ; Restore $00BD.
00:CB62  16  16   SEP #$30          ; Restore byte A and indexes for equipment selection.
00:CB64   8   8   JSR $D632         ; Commit an eligible weapon cursor after the close updates.
00:CB67   8   8   LDA #$01
00:CB69   8   8   TSB $00A1         ; Set bit 0 of $00A1.
00:CB6C   8   8   LDA #$40
00:CB6E   8   8   TRB $1F5D         ; Clear the alternate opening bit at $1F5D.
00:CB71   8   8   PHD
00:CB72   8   8   PEA $0000
00:CB75   8   8   PLD               ; Switch D to zero for the final helper.
00:CB76   8   8   JSR $DD59         ; Run the final common routine.
00:CB79   8   8   PLD               ; Restore menu D.
00:CB7A   8   8   RTS
```

### 00:CEAC

Sum the owned reserve prefix and rebuild energy values from slot zero.

```asm
; Source    M   X   Instruction       Interpretation
00:CEAC   8   8   STZ $0000         ; Initialize a byte total.
00:CEAF   8   8   LDX #$00
00:CEB1   8   8   LDA $1FB7,X
00:CEB4   8   8   BPL $00:CEC4      ; The first missing slot ends accumulation, even if later slots are owned.
00:CEB6   8   8   AND #$1F          ; Add only the low five energy bits.
00:CEB8   8   8   CLC
00:CEB9   8   8   ADC $0000
00:CEBC   8   8   STA $0000         ; Keep the new total in scratch.
00:CEBF   8   8   INX
00:CEC0   8   8   CPX #$04
00:CEC2   8   8   BNE $00:CEB1      ; Stop after four consecutive owned slots at most.
00:CEC4   8   8   LDX #$00          ; Restart at the first slot for a separate four-slot pass.
00:CEC6   8   8   LDA #$80
00:CEC8   8   8   AND $1FB7,X       ; Keep only ownership bit 7.
00:CECB   8   8   STA $1FB7,X       ; Clear charge for this slot, including any slot past a gap.
00:CECE   8   8   INX
00:CECF   8   8   CPX #$04
00:CED1   8   8   BNE $00:CEC6      ; Always clear all four slots.
00:CED3   8   8   LDX #$00          ; Start filling at slot zero.
00:CED5   8   8   LDA $0000
00:CED8   8   8   BEQ $00:CEF3      ; Stop when there is no charge left.
00:CEDA   8   8   CMP #$0E
00:CEDC   8   8   BCS $00:CEE5      ; At least 14 points fills a complete slot.
00:CEDE   8   8   ORA #$80
00:CEE0   8   8   STA $1FB7,X       ; Store the last partial value with ownership set.
00:CEE3   8   8   BRA $00:CEF3      ; Return after the partial fill.
```

### 00:CEE5

Emit a full reserve and continue filling.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE5   8   8   SEC
00:CEE6   8   8   SBC #$0E          ; Subtract the 14 points consumed by this slot.
00:CEE8   8   8   STA $0000         ; Save the remaining total.
00:CEEB   8   8   LDA #$8E
00:CEED   8   8   STA $1FB7,X       ; Write $8E for a full owned reserve.
00:CEF0   8   8   INX               ; Advance the slot index. Normal totals are bounded by four slots times 14.
00:CEF1   8   8   BRA $00:CED5      ; Recheck the remaining total.
```

### 00:CEF3

Finish repacking.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF3   8   8   RTS               ; Return to the caller that unlocks the reserve cursor.
```

### 00:CEF4

Test whether the current stage permits exit.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF4   8   8   LDX $1FAE         ; Read the stage ID as a byte.
00:CEF7   8   8   BEQ $00:CF14      ; Reject stage zero.
00:CEF9   8   8   CPX #$09
00:CEFB   8   8   BCS $00:CF14      ; Reject all IDs 9 and above.
00:CEFD   8   8   CPX #$05
00:CEFF   8   8   BNE $00:CF08      ; Only ID 5 needs the variant test.
00:CF01   8   8   LDA $1FAF
00:CF04   8   8   CMP #$04
00:CF06   8   8   BEQ $00:CF14      ; Deny stage 5 variant 4.
00:CF08   8   8   LDA $BCBA,X       ; Map IDs 1 through 8 to an even progress offset using DB:$BCBA.
00:CF0B   8   8   TAX
00:CF0C   8   8   LDA $1FBC,X       ; Read the corresponding byte at $1FBC + X.
00:CF0F   8   8   AND #$40          ; Mask bit 6.
00:CF11   8   8   BEQ $00:CF14      ; A clear bit denies exit.
00:CF13   8   8   RTS               ; Return the nonzero permission mask with Z clear.
```

### 00:CF14

Deny exit without selecting the closing routine.

```asm
; Source    M   X   Instruction       Interpretation
00:CF14   8   8   LDA #$5A
00:CF16   8   8   JSL $01802B       ; Issue feedback for a denied exit.
00:CF1A   8   8   LDA #$00          ; Force zero so the caller returns before changing +$01.
00:CF1C   8   8   RTS               ; Return with Z set.
```

### 00:D632

Check whether the closing cursor should change the equipped weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:D632   8   8   LDA $1FFF
00:D635   8   8   AND #$02          ; Use bit 1 of $1FFF.
00:D637   8   8   ORA $0A8E         ; Combine it with the player selector.
00:D63A   8   8   BEQ $00:D63E      ; A clear result preserves the selected cursor.
00:D63C   8   8   STZ $0A           ; Otherwise force the base weapon offset zero.
00:D63E   8   8   LDA $0A0B
00:D641   8   8   CMP $0A
00:D643   8   8   BEQ $00:D64B      ; An unchanged equipped byte bypasses the selection write.
00:D645   8   8   LDA $0A
00:D647   8   8   CMP #$16
00:D649   8   8   BMI $00:D651      ; Valid offsets below $16 may change equipment. Tanks and exit keep the existing weapon.
00:D64B   8   8   JSL $04DCC5       ; Call the unchanged-selection routine.
00:D64F   8   8   BRA $00:D6CC      ; Skip the changed-weapon path.
```

### 00:D651

Commit a changed weapon cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:D651   8   8   LDA $0A
00:D653   8   8   CMP #$16
00:D655   8   8   BCS $00:D6CC      ; An unsigned guard again rejects values at or above $16.
00:D657   8   8   JSL $04B097       ; Call the weapon change helper before publishing the new offset.
00:D65B   8   8   LDA $0A
00:D65D   8   8   STA $0A0B         ; Commit the even cursor to $0A0B. Movement alone has only changed the preview.
00:D660   8   8   CMP #$00
00:D662   8   8   BNE $00:D66A      ; A nonzero weapon takes the special-weapon path.
00:D664   8   8   JSL $04DCE1       ; Update the base-weapon case.
00:D668   8   8   BRA $00:D66E      ; Join the shared initialization.
```

### 00:D66A

Begin initialization after equipping a weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:D66A   8   8   JSL $04DCD4       ; Update the nonzero weapon case.
00:D66E   8   8   LDX #$30
00:D670   8   8   LDA $0A0B
00:D673   8   8   CLC
00:D674   8   8   ADC #$40          ; Add $40 to the equipped offset.
00:D676   8   8   TAY
00:D677   8   8   JSL $01804A       ; Submit this selector with X = $30.
00:D67B   8   8   JSR $D6D6         ; Continue to weapon-specific setup. Its internal effects are outside this review.
```

## Sources

- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/source.json`
- `docs/parity/pause-menus/x3-navigation.csv`
- `docs/parity/pause-menus/x3-base-timing.csv`
- `docs/parity/pause-menus/x3-full-timing.csv`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`
- `docs/parity/pause-menus/x3-reserve-transfer.csv`
- `docs/parity/pause-menus/x3-exit-eligibility.csv`
- `tools/parity/capture_pause_menu.py`

## Open questions

- The navigation fixture initializes the return weapon to zero, skips cursor 10 and sets only the nine normal ownership records. The native scan still tests bit 6 for cursor 10, but the reset clears its byte and no subsequent enabling write was established. The controls reviewed here do not establish a playable extra weapon or character switch.
- The opposing-direction requests in the navigation fixture normalize to Up or Left. Down before Up, Right before Left on weapons and exit, and Left before Right on reserves are therefore static branch priorities only.
- Reserve comparisons use the recorded first-sample energy bytes and inputs with a capacity of 32. The traces do not establish arbitrary malformed charge values, other player selectors, or all simultaneous page inputs. Exit tests use controlled inventory and stage bytes. No fresh emulator session, compiled XSharp test or whole-scene comparison was run.
- The table at $06:BCBA assumes DBR $06, consistent with the local menu source and verified eligibility matrix. Setup, display helpers, post-selection weapon internals, character availability producers and later stage transition execution were not traced in full. The absolute jumps before PHP or after PLP are width independent. For entries before SEP and after PLP, the displayed byte widths are representative. The menu wrapper itself establishes M8/X8 at $00:C5D0.
