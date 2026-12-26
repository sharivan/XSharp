# X2 — Stage 07 segmented surface and contact checks

Static X2 USA analysis, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The single packaged type 3 id $48 is stage $07 event 55, subtype 0 at (2360,5096), match 0, flags 4. The stage directory word at $29:D3DF points to $29:ECD6. Its seven-byte row at $29:EE7C matches the package. This controller requests up to thirteen scene id $38 records, remembers their addresses, checks weapon responses at segment positions and rebuilds their geometry through the CX4. State two advances the angle by two for each active timer tick, up to $01E4. State four stops that advance. It tests the player and a second record at $0CC8 against the computed surface, then releases the group outside player X in [2128,2816). This describes observed code roles without assigning an enemy name. Ordinary actor and scene dispatch force byte A and indices. ROM bank $80 mirrors $00. Absolute data references assume DBR $06 from the boot setup at $00:8038..803B and the bank restoration after $08:CA5C. The program-bank jump tables are independent of DBR.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main actor direct page | +$01 | 1 | Even state offset 0, 2 or 4. The dispatch does not rescale this byte. | `05:87F8`, `05:88CE`, `05:88D0`, `05:88F5`, `05:88F7` |
| Main actor direct page | +$05 | 2 | Integer anchor X. Temporarily replaced during weapon tests, restored for geometry and surface checks. | `05:8881`, `05:89B3`, `05:89D1`, `05:8A18`, `05:8B81` |
| Main actor direct page | +$08 | 2 | Integer anchor Y, also borrowed for per-segment weapon checks. | `05:88B0`, `05:89B8`, `05:89D9`, `05:8A83`, `05:8B86` |
| Main actor direct page | +$0B | 1 | Placed subtype zero. Doubled only for the initial signed step lookup. | `05:8852`, `05:8854` |
| Main actor direct page | +$20 | 2 | Receiver descriptor $D5D2 in bank $06, with center offsets zero and half-extents 10 and 8. | `05:8868`, `05:886C` |
| Main actor direct page | +$27 | 1 | Receiver health initialized to ten before the repeated $08:D79A calls. | `05:8864`, `05:89BC` |
| Main actor direct page | +$31 | 2 | Pointer word $A4C1 consumed by the service at $08:CA5C. That service switches banks for the lookup. | `05:8849`, `05:884D`, `05:88FE` |
| Main actor direct page | +$33 | 2 | Nine-bit angle starts at $01A0, increments by two, and stops at $01E4. Secondary response threshold is $01C0. | `05:8876`, `05:887A`, `05:88E4`, `05:88EC`, `05:89FF`, `05:8ADF`, `05:8AE4` |
| Main actor direct page | +$35 | 1 | Two-bit request phase. Wrap to zero requests an additional transfer. | `05:8870`, `05:8954`, `05:8977`, `05:897D` |
| Main actor direct page | +$36 | 6 | Backup of the position bytes +$04..09 while the receiver borrows successive segment centers. | `05:899A`, `05:899E`, `05:89A2`, `05:89CF`, `05:89D3`, `05:89D7` |
| Main actor direct page | +$3C | 1 | Number of scene records actually claimed, at most thirteen. Drives probe, geometry and cleanup loops. | `05:8891`, `05:88C5`, `05:898C`, `05:8AD6`, `05:8BEC` |
| Main actor direct page | +$3D | 1 | Reset at dispatch. Incremented only on the path that tests the player. | `05:87F6`, `05:8815`, `05:8AC3` |
| Main actor direct page | +$3E | 1 | Angle timer. A V-set scan refreshes three ticks including the current one. | `05:8872`, `05:88DA`, `05:88DC`, `05:88E0` |
| ROM data bank $06 | $D5CA | 4 | Two step words before the separate phase table. Byte offset zero gives +15 and offset two gives -15. Only subtype zero was placed. | `05:8856`, `05:885C` |
| ROM data bank $06 | $D5CE | 4 | Four one-byte phase values 0, 8, 16 and 24. | `05:8956` |
| WRAM bank $7F | $D400 | 26 | Up to thirteen scene slot base words at two-byte stride. No bank byte or per-entry owner is stored. | `05:88B9`, `05:89AB`, `05:8B97`, `05:8BF5`, `05:8BFA` |
| Scene id $38 | +$05 | 2 | Integer X initially stepped by the subtype value and then overwritten from the common geometry accumulator. | `05:88AD`, `05:89B0`, `05:8BB2` |
| Scene id $38 | +$08 | 2 | Integer Y first copied from the parent and then overwritten by the second geometry accumulator. | `05:88B2`, `05:89B5`, `05:8BCB` |
| Low WRAM mirror | $0028 | 3 | Saved first CX4 component. The contact check reuses the low two bytes. | `05:8B02`, `05:8B0B`, `05:8B14`, `05:8A1F`, `05:8A54` |
| Low WRAM mirror | $002C | 3 | Saved second component. Earlier in the same update $2C and $2D served as count and pointer cursor. | `05:898E`, `05:8993`, `05:8B42`, `05:8B4B`, `05:8B54`, `05:8A4A` |
| Low WRAM mirror | $0CD8 | 1 | Bit 6 of the occupied secondary record selects the secondary-only path. | `05:8808`, `05:880B` |
| Player $09D8 or secondary $0CC8 | +$05 | 2 | Integer target X at $09DD or $0CCD. The lifetime test always reads the player. | `05:8A15`, `05:8BDD` |
| Player $09D8 or secondary $0CC8 | +$08 | 2 | Integer Y at $09E0 or $0CD0. A successful contact writes surface minus 26. | `05:8AA3`, `05:8AB6` |
| Player $09D8 or secondary $0CC8 | +$2F | 1 | At $0A07 or $0CF7 select the contact bias of 31 for zero or 26 otherwise. | `05:8A92`, `05:8A98` |
| Player $09D8 or secondary $0CC8 | +$2C | 1 | Response at $0A04 or $0CF4. Initially four on contact, overridden with one for the lower-angle secondary case. | `05:8ABD`, `05:8A0A` |
| Low WRAM mirror | $0A3C | 1 | Player correction gate cleared on the player path and set on its successful contact. The secondary-only route bypasses both writes. | `05:8812`, `05:8AC7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC1E` | `C2 FD` | `80` | `80:FDC2` | `80:D225` | Type 3 id $48 uses offset $90 from $80:FB8E. |
| `80:FDC3` | `F6 87 05` | encoded | `05:87F6` | `80:FDC2` | Long target of the assigned main actor veneer. |
| `05:8825` | `44 88` | `05` | `05:8844` | `05:87FA` | Even state $00 initializes the group. |
| `05:8827` | `D3 88` | `05` | `05:88D3` | `05:87FA` | State $02 scans contacts and updates the angle. |
| `05:8829` | `FA 88` | `05` | `05:88FA` | `05:87FA` | State $04 only scans contacts before the common tail. |
| `05:87FE` | `FE 88` | `05` | `05:88FE` | `05:87FD` | Angle-related four-phase request. |
| `05:8801` | `D4 8A` | `05` | `05:8AD4` | `05:8800` | Recompute the segment positions. |
| `05:880E` | `EC 89` | `05` | `05:89EC` | `05:880D` | Secondary-only path. |
| `05:8818` | `DE 89` | `05` | `05:89DE` | `05:8817` | Primary surface check. |
| `05:881B` | `E7 89` | `05` | `05:89E7` | `05:881A` | Conditional secondary surface check. |
| `05:8822` | `DB 8B` | `05` | `05:8BDB` | `05:8821` | Group lifetime check. |
| `05:8894` | `97 DA 00` | encoded | `00:DA97` | `05:8893` | Long call to scene allocation. The exclusive bound is $1D18. |
| `05:88D4` | `88 89` | `05` | `05:8988` | `05:88D3` | State two consumes the scan's V flag. |
| `05:88FB` | `88 89` | `05` | `05:8988` | `05:88FA` | State four discards the scan's V result. |
| `05:896B` | `80 26 7E` | encoded | `7E:2680` | `05:896A` | Busy-wait and command bridge copied from $00:CCF2. The distinct $2683 entry skips the X register write. |
| `05:89BD` | `9A D7 08` | encoded | `08:D79A` | `05:89BC` | Weapon receiver. This caller branches on V rather than carry or the sign of A. |
| `05:89E4` | `12 8A` | `05` | `05:8A12` | `05:89E3` | First contact pass uses X=0. |
| `05:89F9` | `12 8A` | `05` | `05:8A12` | `05:89F8` | Second contact pass uses X=$02F0. |
| `05:8A39` | `83 26 7E` | encoded | `7E:2683` | `05:8A38` | Compute the horizontal limit using the constant 195. Runtime bridge copied from $00:CCF5. |
| `05:8A68` | `83 26 7E` | encoded | `7E:2683` | `05:8A67` | Compute the slope input with command $05. Runtime bridge copied from $00:CCF5. |
| `05:8A7C` | `83 26 7E` | encoded | `7E:2683` | `05:8A7B` | Apply the horizontal difference with command $25. Runtime bridge copied from $00:CCF5. |
| `05:8AFC` | `83 26 7E` | encoded | `7E:2683` | `05:8AFB` | Request the two components from the current angle. Runtime bridge copied from $00:CCF5. |
| `05:8B2A` | `83 26 7E` | encoded | `7E:2683` | `05:8B29` | Process the first component with constant 15. Runtime bridge copied from $00:CCF5. |
| `05:8B6A` | `83 26 7E` | encoded | `7E:2683` | `05:8B69` | Process the second component with constant 15. Runtime bridge copied from $00:CCF5. |
| `05:8C1C` | `4B DB 00` | encoded | `00:DB4B` | `05:8C1B` | Rearm the proximity row when linked and free the parent. |
| `80:F6C3` | `EF F7` | `80` | `80:F7EF` | `80:D01C` | Scene id $38 uses offset $70 in the scene directory. |
| `80:F7F0` | `E6 87 05` | encoded | `05:87E6` | `80:F7EF` | Scene handler used by the thirteen requested records. |
| `05:87EB` | `2B 88` | `05` | `05:882B` | `05:87EA` | The same initialization helper serves scene and main slots. |
| `05:87F3` | `59 D8 00` | encoded | `00:D859` | `05:87F2` | Child display admission, with no parent link read here. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary main-actor dispatch establishes D and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18. The enclosing iterator advances by $40 to the exclusive bound $10D8.
80:D1C6  16   8   TCD               ; Install the actor slot as direct page.
80:D1C7  16   8   SEP #$30          ; A and indices are byte-sized before dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip a zero status.
80:D1CD   8   8   JSR $D211         ; Call the position snapshot and selector routine.
```

### 80:D211

Dispatch the type 3 id in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save old X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save old Y.
80:D21B  16   8   SEP #$20          ; Return to byte A.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear only display bit 7.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double the id to a byte offset.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Read a 16-bit pointer at $FB8E + 2*id in the current code bank.
```

### 80:FDC2

Bridge for main actor $48.

```asm
; Source    M   X   Instruction       Interpretation
80:FDC2   8   8   JSL $0587F6       ; Enter bank $05 preserving the actor's direct page.
80:FDC6   8   8   RTS               ; Return to the main pool iterator after the long return.
```

### 05:87F6

Execute state logic before geometry and target selection.

```asm
; Source    M   X   Instruction       Interpretation
05:87F6   8   8   STZ $3D           ; Start with the player side-effect gate clear.
05:87F8   8   8   LDX $01
05:87FA   8   8   JSR ($8825,X)     ; Dispatch state through one of three words indexed by +$01.
05:87FD   8   8   JSR $88FE         ; Prepare the angle-dependent presentation request.
05:8800   8   8   JSR $8AD4         ; Compute geometry and update linked positions before either surface check.
05:8803   8   8   LDA $0CC8
05:8806   8   8   BEQ $05:8812      ; An empty secondary record takes the player path.
05:8808   8   8   BIT $0CD8         ; BIT copies bit 6 of $0CD8 into V.
05:880B   8   8   BVC $05:8812      ; An occupied record with that bit clear still takes the player path.
05:880D   8   8   JSR $89EC         ; With bit 6 set, check only the secondary record and bypass the player reset.
05:8810   8   8   BRA $05:881D      ; Rejoin at parent display admission.
```

### 05:8812

Common player path and ordered tail.

```asm
; Source    M   X   Instruction       Interpretation
05:8812   8   8   STZ $0A3C         ; Clear the player's $0A3C flag only on this path.
05:8815   8   8   INC $3D           ; Allow player-specific writes on successful contact.
05:8817   8   8   JSR $89DE         ; Test the player record.
05:881A   8   8   JSR $89E7         ; Also consider the secondary record if occupied.
05:881D   8   8   JSL $00D859       ; Submit the parent to narrow camera admission. This returns with byte A and indices on these paths.
05:8821   8   8   JSR $8BDB         ; Check player X after display submission. Cleanup bypasses the following RTL.
05:8824   8   8   RTL               ; Normal return to the veneer.
```

### 05:882B

Shared parent and scene initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:882B   8   8   LDA #$29
05:882D   8   8   STA $11           ; Set attributes to $29.
05:882F   8   8   LDA #$04
05:8831   8   8   STA $12           ; Queue selector four.
05:8833   8   8   STZ $18           ; Clear local tile base.
05:8835   8   8   LDA #$0A
05:8837   8   8   STA $10           ; Set request id $0A.
05:8839   8   8   LDA #$84
05:883B   8   8   STA $16           ; Set assembly id $84.
05:883D   8   8   LDA #$00
05:883F   8   8   JSL $08C690       ; Select animation zero via the P-preserving service. Its PLP/RTL are at $08:C6D9..C6DA.
05:8843   8   8   RTS
```

### 05:8844

Set parent fields and prepare thirteen requests.

```asm
; Source    M   X   Instruction       Interpretation
05:8844   8   8   JSR $882B         ; Initialize the same presentation fields as each child.
05:8847   8   8   LDA #$C1
05:8849   8   8   STA $31           ; The following byte pair forms $A4C1 at +$31.
05:884B   8   8   LDA #$A4
05:884D   8   8   STA $32           ; Finish the low/high pointer for $08:CA5C.
05:884F   8   8   STZ $0008
05:8852   8   8   LDA $0B           ; Read subtype zero from the placed row.
05:8854   8   8   ASL A             ; Double it to a word offset, without a local bounds check.
05:8855   8   8   TAX
05:8856   8   8   LDA $D5CA,X
05:8859   8   8   STA $0000         ; Store low step byte.
05:885C   8   8   LDA $D5CB,X
05:885F   8   8   STA $0001         ; Store high step byte. The placed subtype uses $000F.
05:8862   8   8   LDA #$0A
05:8864   8   8   STA $27           ; Set receiver health to ten.
05:8866   8   8   LDA #$D2
05:8868   8   8   STA $20
05:886A   8   8   LDA #$D5
05:886C   8   8   STA $21           ; Complete the $D5D2 contact descriptor word.
05:886E   8   8   STZ $28           ; Use receiver row zero.
05:8870   8   8   STZ $35           ; Reset the four-phase index.
05:8872   8   8   STZ $3E           ; Reset the angle hold timer.
05:8874   8   8   LDA #$A0
05:8876   8   8   STA $33
05:8878   8   8   LDA #$01
05:887A   8   8   STA $34           ; Initialize the angle word to $01A0.
05:887C   8   8   LDA #$0D
05:887E   8   8   STA $0002         ; Request thirteen linked slots.
05:8881   8   8   LDA $05
05:8883   8   8   STA $0004
05:8886   8   8   LDA $06
05:8888   8   8   STA $0005         ; Finish copying integer parent X to $0004..0005.
05:888B   8   8   STZ $0006         ; Clear both bytes of the pointer-list cursor.
05:888E   8   8   STZ $0007
05:8891   8   8   STZ $3C           ; Clear the actual count.
```

### 05:8893

Ask for a free record in the small scene pool.

```asm
; Source    M   X   Instruction       Interpretation
05:8893   8   8   JSL $00DA97       ; The $00:DA97 scan tests 40 header words at $1818 + $20*i. Both outcomes return byte A and 16-bit indices. Z set denotes a free slot in X.
```

### 05:8897

Store each successful slot address and stop at the first failure.

```asm
; Source    M   X   Instruction       Interpretation
05:8897   8  16   BNE $05:88CC      ; Z clear skips the remaining requests and still enters state two.
05:8899   8  16   INC $0000,X       ; Claim the low byte of the zero header.
05:889C   8  16   LDA #$38
05:889E   8  16   STA $000A,X       ; Assign scene id $38.
05:88A1   8  16   REP #$20
05:88A3  16  16   CLC
05:88A4  16  16   LDA $0004
05:88A7  16  16   ADC $0000         ; Advance X before storing the first coordinate. The placed step is 15 pixels.
05:88AA  16  16   STA $0004         ; Keep the running X for the next iteration.
05:88AD  16  16   STA $0005,X       ; Write the child's integer X.
05:88B0  16  16   LDA $08
05:88B2  16  16   STA $0008,X       ; Start each child at parent Y.
05:88B5  16  16   TXA               ; Transfer the full 16-bit slot base to A.
05:88B6  16  16   LDX $0006         ; Repurpose X for the pointer-list byte offset.
05:88B9  16  16   STA $7FD400,X     ; Store the scene base word at $7F:D400 + 2*i.
05:88BD  16  16   INC $0006         ; Two word increments advance the cursor by two bytes.
05:88C0  16  16   INC $0006
05:88C3  16  16   SEP #$30          ; Restore byte A and indices.
05:88C5   8   8   INC $3C           ; Count only successful claims.
05:88C7   8   8   DEC $0002
05:88CA   8   8   BNE $05:8893      ; Loop until thirteen slots have been claimed.
05:88CC   8   8   SEP #$10          ; Normalize index width on failure and completion.
05:88CE   8   8   INC $01           ; Two byte increments select state two even after a partial pass.
05:88D0   8   8   INC $01
05:88D2   8   8   RTS
```

### 05:88D3

Use returned overflow to refresh a three-tick angle timer.

```asm
; Source    M   X   Instruction       Interpretation
05:88D3   8   8   JSR $8988         ; Probe the existing segment positions before their common update.
05:88D6   8   8   BVC $05:88DC      ; V clear leaves any earlier countdown intact.
05:88D8   8   8   LDA #$03
05:88DA   8   8   STA $3E           ; V set loads three.
05:88DC   8   8   LDA $3E
05:88DE   8   8   BEQ $05:88F9      ; Zero skips the angle change.
05:88E0   8   8   DEC $3E           ; Consume one tick immediately, including on the refresh update.
05:88E2   8   8   REP #$21          ; Word A, clear carry.
05:88E4  16   8   LDA $33
05:88E6  16   8   ADC #$0002
05:88E9  16   8   AND #$01FF        ; Wrap the two-unit advance to nine bits.
05:88EC  16   8   STA $33           ; Store the updated angle.
05:88EE  16   8   CMP #$01E4        ; Compare as an unsigned word against $01E4.
05:88F1  16   8   SEP #$20
05:88F3   8   8   BCC $05:88F9      ; Below threshold remain in state two.
05:88F5   8   8   INC $01           ; Advance to state four after 34 increments from $01A0.
05:88F7   8   8   INC $01
05:88F9   8   8   RTS
```

### 05:88FA

Keep scanning once angle motion has stopped.

```asm
; Source    M   X   Instruction       Interpretation
05:88FA   8   8   JSR $8988         ; Run the same scan, with no timer or angle update in this state.
05:88FD   8   8   RTS
```

### 05:88FE

Cycle a four-step request independently of the current actor state.

```asm
; Source    M   X   Instruction       Interpretation
05:88FE   8   8   JSL $08CA5C       ; The service reads +$31, restores DBR to $06 and restores P at $08:CAC3..CAC5.
05:8902   8   8   REP #$20
05:8904  16   8   LDA $33
05:8906  16   8   EOR #$FFFF        ; Use the low nine bits of the complemented angle.
05:8909  16   8   AND #$01FF
05:890C  16   8   STA $7F80         ; Write that word to the CX4 request.
05:890F  16   8   SEP #$20
05:8911   8   8   STZ $7F82
05:8914   8   8   LDA #$10
05:8916   8   8   STA $7F83         ; Set up fixed request parameters.
05:8919   8   8   STZ $7F84
05:891C   8   8   STZ $7F85
05:891F   8   8   LDA #$10
05:8921   8   8   STA $7F86
05:8924   8   8   STZ $7F87
05:8927   8   8   STZ $7F88
05:892A   8   8   LDA #$20
05:892C   8   8   STA $7F89
05:892F   8   8   STZ $7F8A
05:8932   8   8   STZ $7F8B
05:8935   8   8   LDA #$20
05:8937   8   8   STA $7F8C
05:893A   8   8   STZ $7F8D
05:893D   8   8   STZ $7F8E
05:8940   8   8   LDA #$10
05:8942   8   8   STZ $7F8F
05:8945   8   8   STA $7F90
05:8948   8   8   STZ $7F91
05:894B   8   8   STZ $7F92
05:894E   8   8   STA $7F93
05:8951   8   8   STZ $7F94
05:8954   8   8   LDX $35           ; Read phase zero through three.
05:8956   8   8   LDA $D5CE,X       ; The four bytes at $06:D5CE select offsets $00, $08, $10 and $18.
05:8959   8   8   STA $7F95         ; Write the phase-specific value.
05:895C   8   8   LDA #$08
05:895E   8   8   STA $7F96
05:8961   8   8   STZ $7F97
05:8964   8   8   LDA #$03
05:8966   8   8   LDX #$01
05:8968   8   8   LDY #$00
05:896A   8   8   JSL $7E2680       ; Call the RAM bridge with A=3, X=1 and Y=0. Its ROM source begins at $00:CCF2.
05:896E   8   8   CLC
05:896F   8   8   LDA $35
05:8971   8   8   ADC #$15          ; Add $15 to the current phase.
05:8973   8   8   JSL $08E39B       ; The copy service at $08:E39B restores DBR and exits with byte A and indices.
05:8977   8   8   INC $35           ; Increment the phase.
05:8979   8   8   LDA $35
05:897B   8   8   AND #$03
05:897D   8   8   STA $35           ; Keep two bits.
05:897F   8   8   BNE $05:8987      ; Only the wrap from three to zero issues the additional request.
05:8981   8   8   LDX #$38
05:8983   8   8   JSL $08E303       ; Dispatch request index $38. The helper returns with byte widths.
05:8987   8   8   RTS
```

### 05:8988

Probe each linked center by borrowing the parent's receiver.

```asm
; Source    M   X   Instruction       Interpretation
05:8988   8   8   LDA #$01
05:898A   8   8   STA $0E           ; Force the parent receiver's +$0E test to pass.
05:898C   8   8   LDA $3C
05:898E   8   8   STA $002C         ; Use the allocated count, not the requested count.
05:8991   8   8   LDX #$00
05:8993   8   8   STX $002D         ; Start the pointer byte offset at zero.
05:8996   8   8   REP #$20
05:8998  16   8   LDA $04
05:899A  16   8   STA $36           ; Save the complete six-byte position in three words through +$3B.
05:899C  16   8   LDA $06
05:899E  16   8   STA $38
05:89A0  16   8   LDA $08
05:89A2  16   8   STA $3A
05:89A4  16   8   SEP #$20
05:89A6   8   8   LDX $002D         ; Use the current byte offset, then widen both registers.
05:89A9   8   8   REP #$30
05:89AB  16  16   LDA $7FD400,X     ; Read the next low-memory scene base word.
05:89AF  16  16   TAY
05:89B0  16  16   LDA $0005,Y
05:89B3  16  16   STA $05           ; Temporarily replace integer parent X with child X.
05:89B5  16  16   LDA $0008,Y
05:89B8  16  16   STA $08           ; Do the same for Y.
05:89BA  16  16   SEP #$30          ; Restore byte widths before weapon processing.
05:89BC   8   8   JSL $08D79A       ; The shared weapon receiver clears V on entry, returns byte widths and may signal V at $08:DB75. It operates on the parent's own fields.
05:89C0   8   8   BVS $05:89CD      ; Stop at the first V-set response. Other responses continue even when A is nonzero.
05:89C2   8   8   INC $002D         ; Advance the list cursor by two.
05:89C5   8   8   INC $002D
05:89C8   8   8   DEC $002C
05:89CB   8   8   BNE $05:89A6      ; Continue until all allocated centers were checked.
05:89CD   8   8   REP #$20          ; Restore the original position with loads and stores that preserve V.
05:89CF  16   8   LDA $36
05:89D1  16   8   STA $04
05:89D3  16   8   LDA $38
05:89D5  16   8   STA $06
05:89D7  16   8   LDA $3A
05:89D9  16   8   STA $08
05:89DB  16   8   SEP #$20          ; Only the A-width flag changes here. The caller can still test V.
05:89DD   8   8   RTS
```

### 05:89DE

Select the player fields.

```asm
; Source    M   X   Instruction       Interpretation
05:89DE   8   8   REP #$10
05:89E0   8  16   LDX #$0000        ; Word X=0 selects the player at $09D8.
05:89E3   8  16   JSR $8A12         ; All exits from the common test return byte widths.
05:89E6   8  16   RTS
```

### 05:89E7

Select the secondary $0CC8 record and optionally replace its response code.

```asm
; Source    M   X   Instruction       Interpretation
05:89E7   8   8   LDA $0CC8
05:89EA   8   8   BEQ $05:8A0D      ; Skip an empty secondary slot on the two-target path.
05:89EC   8   8   LDA $0CC9         ; The secondary-only caller enters here after confirming occupancy.
05:89EF   8   8   CMP #$04
05:89F1   8   8   BEQ $05:8A0D      ; Skip state four.
05:89F3   8   8   REP #$10
05:89F5   8  16   LDX #$02F0        ; Add $02F0 to the player field offsets to select the secondary record.
05:89F8   8  16   JSR $8A12         ; The common routine returns success in carry and restores byte widths.
05:89FB   8  16   BCC $05:8A0D      ; On failure leave its response alone.
05:89FD   8  16   REP #$20
05:89FF  16  16   LDA $33
05:8A01  16  16   CMP #$01C0        ; Compare the angle word against $01C0.
05:8A04  16  16   SEP #$20
05:8A06   8  16   BCS $05:8A0D      ; Angles at or above $01C0 keep the common response $04.
05:8A08   8  16   LDA #$01
05:8A0A   8  16   STA $0CF4         ; For a lower angle, replace $04 at $0CF4 with $01.
05:8A0D   8  16   RTS
```

### 05:8A0E

Early horizontal rejection.

```asm
; Source    M   X   Instruction       Interpretation
05:8A0E  16  16   SEP #$30          ; Restore byte A and indices.
05:8A10   8   8   CLC               ; Return carry clear.
05:8A11   8   8   RTS
```

### 05:8A12

Bound target X against the computed horizontal reach.

```asm
; Source    M   X   Instruction       Interpretation
05:8A12   8  16   REP #$20          ; Entry has a 16-bit selector X. Widen A for integer subtraction.
05:8A14  16  16   SEC
05:8A15  16  16   LDA $09DD,X
05:8A18  16  16   SBC $05           ; Compute target X minus parent X.
05:8A1A  16  16   BCC $05:8A0E      ; Reject an unsigned borrow, so target X must not be left of the anchor.
05:8A1C  16  16   STA $0000         ; Save the nonnegative difference.
05:8A1F  16  16   LDA $0028
05:8A22  16  16   STA $7F80         ; Pass the first geometry component's low word.
05:8A25  16  16   LDA #$00C3
05:8A28  16  16   STA $7F83         ; The reach factor is fixed at 195 (13 times 15), independent of actual count.
05:8A2B  16  16   PHX               ; Save both index bytes before narrowing.
05:8A2C  16  16   SEP #$30
05:8A2E   8   8   STZ $7F82
05:8A31   8   8   STZ $7F85
05:8A34   8   8   LDA #$02
05:8A36   8   8   LDY #$25
05:8A38   8   8   JSL $7E2683       ; Request CX4 program 2, command $25 via the second WRAM entry.
05:8A3C   8   8   REP #$30
05:8A3E  16  16   PLX               ; Restore full target offset.
05:8A3F  16  16   LDA $7F81
05:8A42  16  16   AND #$00FF        ; Keep only the byte at $7F81 as horizontal limit.
05:8A45  16  16   CMP $0000
05:8A48  16  16   BCC $05:8A0E      ; Reject limit below the saved difference. Equality passes.
```

### 05:8A4A

Derive a target-specific vertical surface and the lower test bound.

```asm
; Source    M   X   Instruction       Interpretation
05:8A4A  16  16   LDA $002C
05:8A4D  16  16   EOR #$FFFF
05:8A50  16  16   INC A
05:8A51  16  16   STA $7F81         ; Place the negated second component shifted by one byte in the first input.
05:8A54  16  16   LDA $0028
05:8A57  16  16   STA $7F83         ; Write the low word of the first component as the other input.
05:8A5A  16  16   PHX               ; Preserve full target offset around both CX4 calls.
05:8A5B  16  16   SEP #$30
05:8A5D   8   8   STZ $7F80
05:8A60   8   8   STZ $7F85
05:8A63   8   8   LDA #$02
05:8A65   8   8   LDY #$05
05:8A67   8   8   JSL $7E2683       ; Program 2, command $05. The bridge preserves byte widths.
05:8A6B   8   8   LDA $0000         ; Read only the low X difference byte after the unsigned limit test.
05:8A6E   8   8   STA $7F83
05:8A71   8   8   STZ $7F84
05:8A74   8   8   STZ $7F85
05:8A77   8   8   LDA #$02
05:8A79   8   8   LDY #$25
05:8A7B   8   8   JSL $7E2683       ; Program 2, command $25 uses that difference with the prior result.
05:8A7F   8   8   REP #$30
05:8A81  16  16   PLX               ; Restore the word selector.
05:8A82  16  16   SEC
05:8A83  16  16   LDA $08
05:8A85  16  16   SBC $7F81         ; Surface Y is parent Y minus the returned word at $7F81.
05:8A88  16  16   STA $0002         ; Keep the surface Y word.
05:8A8B  16  16   CLC
05:8A8C  16  16   ADC #$0018
05:8A8F  16  16   STA $0004         ; Upper exclusive bound is surface Y plus 24.
05:8A92  16  16   LDA $0A07,X
05:8A95  16  16   AND #$00FF        ; Isolate byte at $0A07 or $0CF7.
05:8A98  16  16   BNE $05:8A9F      ; Nonzero selects 26. Zero uses 31.
05:8A9A  16  16   LDA #$001F
05:8A9D  16  16   BRA $05:8AA2      ; Join the shared Y comparison.
```

### 05:8A9F

Accept a 24-pixel band and snap both target types to the same Y.

```asm
; Source    M   X   Instruction       Interpretation
05:8A9F  16  16   LDA #$001A        ; Select 26 for a nonzero target field.
05:8AA2  16  16   CLC
05:8AA3  16  16   ADC $09E0,X       ; Add 31 or 26 to the target's integer Y.
05:8AA6  16  16   CMP $0002
05:8AA9  16  16   BCC $05:8AD0      ; Reject if the biased Y is below the surface.
05:8AAB  16  16   CMP $0004
05:8AAE  16  16   BCS $05:8AD0      ; Reject if it reaches or exceeds surface plus 24. Successful comparison leaves C clear.
05:8AB0  16  16   LDA $0002         ; LDA preserves that clear carry.
05:8AB3  16  16   SBC #$0019        ; SBC #$0019 with C=0 subtracts 26, even when the preceding test used 31.
05:8AB6  16  16   STA $09E0,X       ; Write the snapped Y word at $09E0 or $0CD0.
05:8AB9  16  16   SEP #$20
05:8ABB   8  16   LDA #$04
05:8ABD   8  16   STA $0A04,X       ; Set the response byte at $0A04 or $0CF4 to four.
05:8AC0   8  16   TXA               ; TXA with byte A sees $00 for player and $F0 for the secondary target.
05:8AC1   8  16   BNE $05:8ACD      ; The secondary record skips the player-only side effects.
05:8AC3   8  16   LDA $3D
05:8AC5   8  16   BEQ $05:8ACD      ; Require the player path's +$3D marker.
05:8AC7   8  16   INC $0A3C         ; Set the previously cleared $0A3C to one.
05:8ACA   8  16   STZ $0A03         ; Clear player byte $0A03.
05:8ACD   8  16   SEP #$31          ; SEP #$31 sets C for success and returns A and indices to byte mode.
05:8ACF   8   8   RTS
```

### 05:8AD0

Late vertical rejection.

```asm
; Source    M   X   Instruction       Interpretation
05:8AD0  16  16   SEP #$30          ; Restore byte widths.
05:8AD2   8   8   CLC               ; Report failure with carry clear.
05:8AD3   8   8   RTS
```

### 05:8AD4

Prepare the same orientation for segment placement and both surface checks.

```asm
; Source    M   X   Instruction       Interpretation
05:8AD4   8   8   SEP #$20
05:8AD6   8   8   LDA $3C
05:8AD8   8   8   ASL A
05:8AD9   8   8   STA $000E         ; List extent is twice the successful allocation count in bytes.
05:8ADC   8   8   STZ $000F         ; Zero-extend it to a word.
05:8ADF   8   8   LDA $33
05:8AE1   8   8   STA $7F80
05:8AE4   8   8   LDA $34
05:8AE6   8   8   STA $7F81         ; Finish copying the angle into $7F80..81.
05:8AE9   8   8   STZ $7F82
05:8AEC   8   8   LDA #$01
05:8AEE   8   8   STA $7F83         ; Supply one as the second 24-bit operand.
05:8AF1   8   8   STZ $7F84
05:8AF4   8   8   STZ $7F85
05:8AF7   8   8   LDA #$02
05:8AF9   8   8   LDY #$13
05:8AFB   8   8   JSL $7E2683       ; Call program 2, command $13, through $7E:2683. The RAM code does not change M/X.
05:8AFF   8   8   LDA $7F86
05:8B02   8   8   STA $0028         ; Save the first three-byte result in scratch $28..2A and copy it back into $7F80..82.
05:8B05   8   8   STA $7F80
05:8B08   8   8   LDA $7F87
05:8B0B   8   8   STA $0029
05:8B0E   8   8   STA $7F81
05:8B11   8   8   LDA $7F88
05:8B14   8   8   STA $002A
05:8B17   8   8   STA $7F82
05:8B1A   8   8   LDA #$0F
05:8B1C   8   8   STA $7F83         ; Pass 15 as the second operand.
05:8B1F   8   8   STZ $7F84
05:8B22   8   8   STZ $7F85
05:8B25   8   8   LDA #$02
05:8B27   8   8   LDY #$25
05:8B29   8   8   JSL $7E2683       ; Command $25 returns the X step at $7F80..82.
05:8B2D   8   8   LDA $7F80
05:8B30   8   8   STA $7F86
05:8B33   8   8   LDA $7F81
05:8B36   8   8   STA $7F87
05:8B39   8   8   LDA $7F82
05:8B3C   8   8   STA $7F88         ; Complete the X step copy into $7F86..88.
05:8B3F   8   8   LDA $7F89
05:8B42   8   8   STA $002C         ; Save the second result at $2C..2E and also feed it into $7F80..82.
05:8B45   8   8   STA $7F80
05:8B48   8   8   LDA $7F8A
05:8B4B   8   8   STA $002D
05:8B4E   8   8   STA $7F81
05:8B51   8   8   LDA $7F8B
05:8B54   8   8   STA $002E
05:8B57   8   8   STA $7F82
05:8B5A   8   8   LDA #$0F
05:8B5C   8   8   STA $7F83         ; Use the same factor 15 for this component.
05:8B5F   8   8   STZ $7F84
05:8B62   8   8   STZ $7F85
05:8B65   8   8   LDA #$02
05:8B67   8   8   LDY #$25
05:8B69   8   8   JSL $7E2683       ; Command $25 processes the Y component.
05:8B6D   8   8   LDA $7F80
05:8B70   8   8   STA $7F89
05:8B73   8   8   LDA $7F81
05:8B76   8   8   STA $7F8A
05:8B79   8   8   LDA $7F82
05:8B7C   8   8   STA $7F8B         ; Complete the Y step copy into $7F89..8B.
```

### 05:8B7F

Accumulate subpixel steps and write segment coordinates in list order.

```asm
; Source    M   X   Instruction       Interpretation
05:8B7F   8   8   REP #$20
05:8B81  16   8   LDA $05
05:8B83  16   8   STA $0011         ; Seed the integer X at scratch $11..12.
05:8B86  16   8   LDA $08
05:8B88  16   8   STA $0015         ; Seed the integer Y at $15..16.
05:8B8B  16   8   SEP #$20
05:8B8D   8   8   STZ $0010         ; Clear fractional X.
05:8B90   8   8   STZ $0014         ; Clear fractional Y.
05:8B93   8   8   LDX #$00
05:8B95   8   8   REP #$30          ; Widen A and indices for the pointer walk.
05:8B97  16  16   LDA $7FD400,X     ; Fetch a word from the shared bank-$7F list into Y.
05:8B9B  16  16   TAY
05:8B9C  16  16   CLC
05:8B9D  16  16   LDA $0010
05:8BA0  16  16   ADC $7F86
05:8BA3  16  16   STA $0010         ; Store the low accumulator word after adding X step.
05:8BA6  16  16   LDA $0012
05:8BA9  16  16   ADC $7F88
05:8BAC  16  16   STA $0012         ; Include carry in the high word. Only the low three accumulator bytes affect the coordinate extraction.
05:8BAF  16  16   LDA $0011
05:8BB2  16  16   STA $0005,Y       ; Write integer X after adding the step, including on the first segment.
05:8BB5  16  16   CLC
05:8BB6  16  16   LDA $0014
05:8BB9  16  16   ADC $7F89
05:8BBC  16  16   STA $0014
05:8BBF  16  16   LDA $0016         ; Accumulate the Y step similarly.
05:8BC2  16  16   ADC $7F8B
05:8BC5  16  16   STA $0016
05:8BC8  16  16   LDA $0015         ; Read the middle two bytes as the updated integer Y.
05:8BCB  16  16   STA $0008,Y       ; Write that Y through the scene slot pointer.
05:8BCE  16  16   INX
05:8BCF  16  16   INX
05:8BD0  16  16   CPX $000E         ; Compare the two-byte cursor with twice the actual count.
05:8BD3  16  16   BNE $05:8B97      ; Repeat until equal. There is no initial zero-count guard here.
05:8BD5  16  16   SEP #$30          ; Return to byte widths.
05:8BD7   8   8   RTS
```

### 05:8BD8

Return when the player is still in the active horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
05:8BD8  16   8   SEP #$20          ; The range comparisons used word A. Restore byte A before RTS.
05:8BDA   8   8   RTS
```

### 05:8BDB

Outside the horizontal interval clear linked records and rearm the parent event.

```asm
; Source    M   X   Instruction       Interpretation
05:8BDB   8   8   REP #$20
05:8BDD  16   8   LDA $09DD         ; Use player X, independent of whether a vehicle was selected for contact.
05:8BE0  16   8   CMP #$0850
05:8BE3  16   8   BCC $05:8BEA      ; Below $0850 enter cleanup.
05:8BE5  16   8   CMP #$0B00
05:8BE8  16   8   BCC $05:8BD8      ; Return when X is still below $0B00. Equality initiates cleanup.
05:8BEA  16   8   SEP #$20
05:8BEC   8   8   LDA $3C
05:8BEE   8   8   STA $0000         ; Use the actual linked count.
05:8BF1   8   8   LDX #$00
05:8BF3   8   8   REP #$10          ; Widen indices for the bank-$7F list.
05:8BF5   8  16   LDA $7FD401,X     ; Read high byte first.
05:8BF9   8  16   XBA               ; Move that high byte into B.
05:8BFA   8  16   LDA $7FD400,X     ; Read the low byte before transferring the reconstructed word to Y.
05:8BFE   8  16   TAY
05:8BFF   8  16   LDA #$00
05:8C01   8  16   STA $0000,Y       ; Clear child +$00..03 and +$0E, without an id or ownership check here.
05:8C04   8  16   STA $0001,Y
05:8C07   8  16   STA $0002,Y
05:8C0A   8  16   STA $0003,Y
05:8C0D   8  16   STA $000E,Y
05:8C10   8  16   INX
05:8C11   8  16   INX
05:8C12   8  16   DEC $0000         ; Consume one linked slot.
05:8C15   8  16   BNE $05:8BF5      ; Walk until the byte counter reaches zero.
05:8C17   8  16   SEP #$10          ; Restore byte indices.
05:8C19   8   8   PLA               ; Two byte pulls discard the return address of the local JSR at $05:8821.
05:8C1A   8   8   PLA
05:8C1B   8   8   JML $00DB4B       ; Tail-call $00:DB4B. It clears a nonzero row link in $7E, then the actor header, and uses the original long return.
```

### 80:D00D

Use the separate scene directory for the linked children.

```asm
; Source    M   X   Instruction       Interpretation
80:D00D  16   8   TCD               ; TCD installs a $20-byte scene slot at $1818 + $20*i.
80:D00E  16   8   SEP #$30          ; Use byte A and indices.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero status.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear display bit 7.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the scene id.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Program-bank word dispatch at $F653.
```

### 80:F7EF

Bridge for scene id $38.

```asm
; Source    M   X   Instruction       Interpretation
80:F7EF   8   8   JSL $0587E6       ; Call the lightweight child routine in bank $05.
80:F7F3   8   8   RTS
```

### 05:87E6

Initialize the child once.

```asm
; Source    M   X   Instruction       Interpretation
05:87E6   8   8   LDA $01
05:87E8   8   8   BNE $05:87F2      ; Any nonzero state uses the presentation-only path.
05:87EA   8   8   JSR $882B         ; Reuse the parent's setup.
05:87ED   8   8   INC $01           ; Two increments select state two. No geometry computation occurs here.
05:87EF   8   8   INC $01
05:87F1   8   8   RTL
```

### 05:87F2

Submit the linked segment.

```asm
; Source    M   X   Instruction       Interpretation
05:87F2   8   8   JML $00D859       ; Tail-call the narrow camera gate using coordinates maintained by the parent.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08cc7f.md`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`

## Open questions

- The package and raw row establish placement. No live trace established admission, player or vehicle state on arrival, or an enabled matching XSharp controller. The exporter preserves original events. No specific enemy identity is inferred from the numeric id.
- The normal span and list walks assume at least one successful scene allocation. The code advances the state on allocation failure and checks loop bounds after the first iteration. No zero-allocation run, concurrent producer, stale link or pool pressure scenario was tested.
- Overflow is the observed trigger. No particular weapon is asserted to set it. The CX4 command inputs, result-byte reads and CPU-side contact arithmetic are traced, without validating the internal coprocessor math, presentation or on-screen collision timing. DBR was not captured dynamically.
