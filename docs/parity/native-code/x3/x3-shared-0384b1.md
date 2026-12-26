# X3 — Stage Select helmet panel, cursor lag and three ownership tests

$03:84B1 (headerless file offset $0184B1). X3 Stage Select processes its helmet panel before applying input and publishing the new cursor. It temporarily changes D from $1E58 to $0DD8. On a stable ordinary stage it requests four transfers, then three ownership-dependent messages 17 admitted calls apart. The first test uses the Heart Tank mask. The next two use per-stage combinations of Sub Tank, ride, armor and chip flags. The selector bytes alone do not establish visible wording or duration. DBR=$06, M8/X8, decimal clear.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Panel $0DD8 | +$01 | 1 | Even phase. Changing ownership alone does not force a completed sequence to repeat. | `03:84BD`, `03:84D8`, `03:8506`, `03:8515`, `03:8537`, `03:85C0` |
| Panel $0DD8 | +$27 | 1 | Transfer index three down through zero. | `03:8511`, `03:8522`, `03:8531`, `03:8555` |
| Panel $0DD8 | +$36 | 2 | Current and cached cursor offsets. The current byte has absolute address $0E0E. | `00:C48A`, `03:84CC`, `03:84D4`, `03:84F6`, `03:84F8`, `03:8547`, `03:854D` |
| Panel $0DD8 | +$38 | 2 | Pending row and delay. Row zero doubles as idle while in phase two. | `03:84FC`, `03:8500`, `03:8579`, `03:8592`, `03:8596`, `03:85A6`, `03:85AA`, `03:85BA`, `03:85BC` |
| Low WRAM | $1F5E | 1 | Bit six set through transfer and message work. An ordinary final message leaves it set. | `03:851A`, `03:856A`, `03:85C9` |
| Low WRAM | $1EC1 | 1 | Nonzero gate checked only at phase six in this controller. | `03:853A`, `03:853D` |
| Low WRAM | $0302 | 6 | Three shadow palette words initialized once per phase-zero entry. | `03:84DF`, `03:84E5`, `03:84EB`, `03:84F2` |
| Low WRAM | $1FD4 | 1 | Heart Tank mask in stage order. | `03:85F2`, `03:85F9`, `03:8600`, `03:8607`, `03:860E`, `03:8615`, `03:861C`, `03:8623` |
| Low WRAM | $1FD1 | 1 | Armor in the low nibble and Sub Tank event flags in the high nibble. Bit zero also gates the entire controller. | `03:84B1`, `03:8656`, `03:866B`, `03:8679`, `03:8680`, `03:86B3`, `03:86C8`, `03:86D6`, `03:86DD` |
| Low WRAM | $1FD7 | 1 | Ride in the low nibble and chip in the high nibble. | `03:864F`, `03:865D`, `03:8664`, `03:8672`, `03:86AC`, `03:86BA`, `03:86C1`, `03:86CF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:84C4` | `CC 84` | `03` | `03:84CC` | `03:84BF` | Initialize. |
| `03:84C6` | `F6 84` | `03` | `03:84F6` | `03:84BF` | Observe cursor or wait. |
| `03:84C8` | `18 85` | `03` | `03:8518` | `03:84BF` | Four paired-byte transfers. |
| `03:84CA` | `3A 85` | `03` | `03:853A` | `03:84BF` | Dispatch the next information row. |
| `00:C447` | `B1 84 03` | encoded | `03:84B1` | `00:C446` | Panel. |
| `00:C44B` | `00 80 03` | encoded | `03:8000` | `00:C44A` | Input. |
| `03:852D` | `8D 86 00` | encoded | `00:868D` | `03:852C` | Paired-byte transfer. |
| `03:8540` | `C7 85` | `03` | `03:85C7` | `03:853F` | Gate clear. |
| `03:8587` | `D2 85` | `03` | `03:85D2` | `03:8586` | Heart Tank. |
| `03:858C` | `7B E9 00` | encoded | `00:E97B` | `03:858B` | Message one. |
| `03:8590` | `D0 85` | `03` | `03:85D0` | `03:858F` | Empty completion. |
| `03:859E` | `2F 86` | `03` | `03:862F` | `03:859D` | Ride or Sub Tank. |
| `03:85A3` | `7B E9 00` | encoded | `00:E97B` | `03:85A2` | Message two. |
| `03:85B2` | `8C 86` | `03` | `03:868C` | `03:85B1` | Chip or armor. |
| `03:85B7` | `7B E9 00` | encoded | `00:E97B` | `03:85B6` | Message three. |
| `03:85CD` | `D1 85` | `03` | `03:85D1` | `03:85CC` | Empty gate callback. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9C7E` | `031C7E` | `03:8583`, `03:859A`, `03:85AE` | 8 | 3 | 1 + 1 + 1 | 24 | Eight triplets, ordered by stage ID. The selected byte is incremented on absence, then ORed with $80. |
| `06:9C0C` | `031C0C` | `03:855D` | 1 | 1 | 1 | 1 | Cursor $00 selects $01. |
| `06:9C15` | `031C15` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 9. Cursor $09 selects $02. |
| `06:9C1E` | `031C1E` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 18. Cursor $12 selects $80. |
| `06:9C27` | `031C27` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 27. Cursor $1B selects $03. |
| `06:9C30` | `031C30` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 36. Cursor $24 selects $04. |
| `06:9C39` | `031C39` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 45. Cursor $2D selects $05. |
| `06:9C42` | `031C42` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 54. Cursor $36 selects $06. |
| `06:9C4B` | `031C4B` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 63. Cursor $3F selects $FF. |
| `06:9C54` | `031C54` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 72. Cursor $48 selects $07. |
| `06:9C5D` | `031C5D` | `03:855D` | 1 | 1 | 1 | 1 | Operand `06:9C0C`, first byte index 81. Cursor $51 selects $08. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C446

Panel work precedes cursor input.

```asm
; Source    M   X   Instruction       Interpretation
00:C446   8   8   JSL $0384B1       ; Process the previously published cursor.
00:C44A   8   8   JSL $038000       ; The input helper returns Z clear for confirmation.
00:C44E   8   8   BNE $00:C48E
00:C450   8   8   LDA $29
00:C452   8   8   CMP $2A
00:C454   8   8   BEQ $00:C487      ; An unchanged cursor still reaches publication at $C487.
```

### 00:C481

Caller publishes one cursor byte to two menu records.

```asm
; Source    M   X   Instruction       Interpretation
00:C481   8   8   STZ $26
00:C483   8   8   LDA $29
00:C485   8   8   STA $2A           ; Cache the cursor after any redirection.
00:C487   8   8   STA $0DCC
00:C48A   8   8   STA $0E0E         ; $0E0E is $0DD8+$36. The panel observes this on a later call.
00:C48D   8   8   RTS
```

### 03:84B1

Helmet-gated page switch.

```asm
; Source    M   X   Instruction       Interpretation
03:84B1   8   8   LDA $1FD1
03:84B4   8   8   BIT #$01          ; Immediate BIT examines only the helmet bit. Absent leaves A=$1FD1, Z set, N from A, C/V and indexes untouched.
03:84B6   8   8   BEQ $03:84C3
03:84B8   8   8   PHD
03:84B9   8   8   PEA $0DD8
03:84BC   8   8   PLD               ; Use the dedicated panel record.
03:84BD   8   8   LDX $01
03:84BF   8   8   JSR ($84C4,X)     ; Program-bank table, four even phase offsets. No range check.
03:84C2   8   8   PLD               ; Restore caller D. N/Z reflect this PLD on the enabled path, normally both clear. A, X, Y, C and V are path dependent. DBR and widths survive.
03:84C3   8   8   RTL
```

### 03:84CC

Phase zero.

```asm
; Source    M   X   Instruction       Interpretation
03:84CC   8   8   STZ $36           ; Initialize the current offset to zero.
03:84CE   8   8   STZ $38
03:84D0   8   8   STZ $39
03:84D2   8   8   LDA #$FF
03:84D4   8   8   STA $37           ; Cache $FF to force the first comparison to fail.
03:84D6   8   8   LDA #$02
03:84D8   8   8   STA $01           ; Advance to phase two.
03:84DA   8   8   REP #$20
03:84DC  16   8   LDA #$7FFF
03:84DF  16   8   STA $0302         ; Write three consecutive palette shadow words.
03:84E2  16   8   LDA #$6318
03:84E5  16   8   STA $0304
03:84E8  16   8   LDA #$4210
03:84EB  16   8   STA $0306
03:84EE  16   8   SEP #$20
03:84F0   8   8   LDA #$01
03:84F2   8   8   STA $00A1         ; Set the palette update request.
03:84F5   8   8   RTS
```

### 03:84F6

Phase two observes the cache and any pending delay.

```asm
; Source    M   X   Instruction       Interpretation
03:84F6   8   8   LDA $36
03:84F8   8   8   CMP $37
03:84FA   8   8   BNE $03:8509      ; A changed cursor starts a fresh four-transfer sequence immediately.
03:84FC   8   8   LDA $38
03:84FE   8   8   BEQ $03:8508      ; Row zero with a stable cursor is idle.
03:8500   8   8   DEC $39           ; Decrement only while another row is pending.
03:8502   8   8   BNE $03:8508
03:8504   8   8   LDA #$06
03:8506   8   8   STA $01           ; Schedule phase six for the next call. A delay of 16 therefore spaces message requests 17 visits apart.
03:8508   8   8   RTS
```

### 03:8509

Restart from row zero.

```asm
; Source    M   X   Instruction       Interpretation
03:8509   8   8   STA $37           ; Cache the new offset.
03:850B   8   8   STZ $38
03:850D   8   8   STZ $39
03:850F   8   8   LDA #$03
03:8511   8   8   STA $27           ; Counter three produces four calls because zero is also processed.
03:8513   8   8   LDA #$04
03:8515   8   8   STA $01           ; Phase four.
03:8517   8   8   RTS
```

### 03:8518

Phase four executes one transfer per visit.

```asm
; Source    M   X   Instruction       Interpretation
03:8518   8   8   LDA #$40
03:851A   8   8   TSB $1F5E         ; Set the panel gate without affecting other bits.
03:851D   8   8   LDX #$30
03:851F   8   8   STZ $0030,X       ; Absolute $0030+X clears $0060. X=$30.
03:8522   8   8   LDA $27
03:8524   8   8   PHD
03:8525   8   8   PEA $0000
03:8528   8   8   PLD               ; Temporarily install D=0.
03:8529   8   8   CLC
03:852A   8   8   ADC #$44
03:852C   8   8   JSL $00868D       ; Request $47, $46, $45, $44 in descending order. Each appends 64 bytes from an empty queue in the probe.
03:8530   8   8   PLD
03:8531   8   8   DEC $27
03:8533   8   8   BPL $03:8539      ; Continue while the decremented byte is nonnegative. No cursor check during the series.
03:8535   8   8   LDA #$06
03:8537   8   8   STA $01           ; After zero wraps to $FF schedule phase six.
03:8539   8   8   RTS
```

### 03:853A

Phase six gate.

```asm
; Source    M   X   Instruction       Interpretation
03:853A   8   8   LDA $1EC1
03:853D   8   8   BEQ $03:8542      ; A nonzero $1EC1 bypasses dispatch and clears the panel gate, keeping phase six.
03:853F   8   8   JMP $85C7
```

### 03:8542

Recheck cursor after the four transfers.

```asm
; Source    M   X   Instruction       Interpretation
03:8542   8   8   LDA $1E83
03:8545   8   8   BEQ $03:8547      ; Taken and fallthrough both reach $8547. This test has no control-flow effect.
03:8547   8   8   LDX $36
03:8549   8   8   CPX $37
03:854B   8   8   BEQ $03:855D      ; Only an unchanged cursor can dispatch a row.
03:854D   8   8   STX $37
03:854F   8   8   STZ $38
03:8551   8   8   STZ $39
03:8553   8   8   LDA #$03
03:8555   8   8   STA $27           ; A changed offset restarts the four calls.
03:8557   8   8   LDA #$04
03:8559   8   8   STA $01
03:855B   8   8   BRA $03:85C7      ; Clear gate on the restart visit.
```

### 03:855D

Distinguish ordinary, special and fortress cursor entries.

```asm
; Source    M   X   Instruction       Interpretation
03:855D   8   8   LDA $9C0C,X       ; Ten supported offsets, spaced nine bytes apart. Index by the raw cursor.
03:8560   8   8   BPL $03:8568
03:8562   8   8   CMP #$FF
03:8564   8   8   BNE $03:85C7      ; $80 at offset $12 clears the gate and remains in phase six.
03:8566   8   8   BRA $03:85C3      ; $FF at $3F returns to phase two before clearing the gate.
```

### 03:8568

Compute the ordinary stage triplet, then choose row zero unless a later row is pending.

```asm
; Source    M   X   Instruction       Interpretation
03:8568   8   8   LDA #$40
03:856A   8   8   TSB $1F5E         ; Ensure the gate is set.
03:856D   8   8   LDA $9C0C,X
03:8570   8   8   ASL A
03:8571   8   8   CLC
03:8572   8   8   ADC $9C0C,X
03:8575   8   8   SEC
03:8576   8   8   SBC #$03          ; Y = 3×(stage − 1). Production stage IDs are one through eight.
03:8578   8   8   TAY
03:8579   8   8   LDA $38
03:857B   8   8   CMP #$02
03:857D   8   8   BEQ $03:85AE      ; Two selects the final row.
03:857F   8   8   CMP #$01
03:8581   8   8   BEQ $03:859A      ; One selects the middle row.
03:8583   8   8   LDA $9C7E,Y
03:8586   8   8   JSR $85D2         ; Test the matching bit of $1FD4.
03:8589   8   8   ORA #$80
03:858B   8   8   JSL $00E97B       ; Set bit seven on the adjusted selector and start the normal message service.
03:858F   8   8   JSR $85D0         ; This particular post-call helper is only RTS.
03:8592   8   8   INC $38           ; Advance the row and reload 16.
03:8594   8   8   LDA #$10
03:8596   8   8   STA $39
03:8598   8   8   BRA $03:85BE
```

### 03:859A

Second row.

```asm
; Source    M   X   Instruction       Interpretation
03:859A   8   8   LDA $9C7F,Y
03:859D   8   8   JSR $862F         ; Test the ride or Sub Tank flag assigned to this stage.
03:85A0   8   8   ORA #$80
03:85A2   8   8   JSL $00E97B
03:85A6   8   8   INC $38           ; Advance to two. Reload 16 again.
03:85A8   8   8   LDA #$10
03:85AA   8   8   STA $39
03:85AC   8   8   BRA $03:85BE
```

### 03:85AE

Third row and common wait transition.

```asm
; Source    M   X   Instruction       Interpretation
03:85AE   8   8   LDA $9C80,Y
03:85B1   8   8   JSR $868C         ; Test the assigned armor or chip flag.
03:85B4   8   8   ORA #$80
03:85B6   8   8   JSL $00E97B
03:85BA   8   8   STZ $38           ; Clear the pending row and delay. A stable cursor now idles.
03:85BC   8   8   STZ $39
03:85BE   8   8   LDA #$02
03:85C0   8   8   STA $01           ; All successful message paths return to phase two.
03:85C2   8   8   RTS
```

### 03:85C3

Fortress and other gate clears.

```asm
; Source    M   X   Instruction       Interpretation
03:85C3   8   8   LDA #$02
03:85C5   8   8   STA $01           ; Only the fortress branch falls through this phase assignment.
03:85C7   8   8   LDA #$40
03:85C9   8   8   TRB $1F5E         ; Clear bit six only.
03:85CC   8   8   JSR $85D1         ; The local callback is an empty RTS.
03:85CF   8   8   RTS
```

### 03:85D0

First empty callback.

```asm
; Source    M   X   Instruction       Interpretation
03:85D0   8   8   RTS               ; No extra work.
```

### 03:85D1

Second empty callback.

```asm
; Source    M   X   Instruction       Interpretation
03:85D1   8   8   RTS               ; No extra work.
```

### 03:85D2

First row, Heart Tank.

```asm
; Source    M   X   Instruction       Interpretation
03:85D2   8   8   PHA               ; Save the base message selector.
03:85D3   8   8   LDA $9C0C,X       ; Reload stage ID using the cursor offset still in X.
03:85D6   8   8   CMP #$08
03:85D8   8   8   BEQ $03:8623
03:85DA   8   8   CMP #$07
03:85DC   8   8   BEQ $03:861C
03:85DE   8   8   CMP #$06
03:85E0   8   8   BEQ $03:8615
03:85E2   8   8   CMP #$05
03:85E4   8   8   BEQ $03:860E
03:85E6   8   8   CMP #$04
03:85E8   8   8   BEQ $03:8607
03:85EA   8   8   CMP #$03
03:85EC   8   8   BEQ $03:8600
03:85EE   8   8   CMP #$02
03:85F0   8   8   BEQ $03:85F9
03:85F2   8   8   LDA $1FD4         ; Stage 1 falls through to $1FD4 & $01. Any unsupported ID outside 2..8 would also fall through.
03:85F5   8   8   BIT #$01
03:85F7   8   8   BRA $03:8628
```

### 03:85F9

Stage 2.

```asm
; Source    M   X   Instruction       Interpretation
03:85F9   8   8   LDA $1FD4         ; Test $1FD4 & $02.
03:85FC   8   8   BIT #$02
03:85FE   8   8   BRA $03:8628
```

### 03:8600

Stage 3.

```asm
; Source    M   X   Instruction       Interpretation
03:8600   8   8   LDA $1FD4         ; Test $1FD4 & $04.
03:8603   8   8   BIT #$04
03:8605   8   8   BRA $03:8628
```

### 03:8607

Stage 4.

```asm
; Source    M   X   Instruction       Interpretation
03:8607   8   8   LDA $1FD4         ; Test $1FD4 & $08.
03:860A   8   8   BIT #$08
03:860C   8   8   BRA $03:8628
```

### 03:860E

Stage 5.

```asm
; Source    M   X   Instruction       Interpretation
03:860E   8   8   LDA $1FD4         ; Test $1FD4 & $10.
03:8611   8   8   BIT #$10
03:8613   8   8   BRA $03:8628
```

### 03:8615

Stage 6.

```asm
; Source    M   X   Instruction       Interpretation
03:8615   8   8   LDA $1FD4         ; Test $1FD4 & $20.
03:8618   8   8   BIT #$20
03:861A   8   8   BRA $03:8628
```

### 03:861C

Stage 7.

```asm
; Source    M   X   Instruction       Interpretation
03:861C   8   8   LDA $1FD4         ; Test $1FD4 & $40.
03:861F   8   8   BIT #$40
03:8621   8   8   BRA $03:8628
```

### 03:8623

Stage eight and common missing-item path.

```asm
; Source    M   X   Instruction       Interpretation
03:8623   8   8   LDA $1FD4         ; Stage 8 checks $1FD4 & $80.
03:8626   8   8   BIT #$80
03:8628   8   8   BNE $03:862D      ; BIT supplies Z for this branch.
03:862A   8   8   PLA
03:862B   8   8   INC A             ; Increment the saved selector only for a missing item. N/Z then reflect the adjusted byte.
03:862C   8   8   RTS
```

### 03:862D

Already owned.

```asm
; Source    M   X   Instruction       Interpretation
03:862D   8   8   PLA               ; Return the base selector unchanged. N/Z reflect PLA.
03:862E   8   8   RTS
```

### 03:862F

Second row, ride or Sub Tank.

```asm
; Source    M   X   Instruction       Interpretation
03:862F   8   8   PHA               ; Save the base message selector.
03:8630   8   8   LDA $9C0C,X       ; Reload stage ID using the cursor offset still in X.
03:8633   8   8   CMP #$08
03:8635   8   8   BEQ $03:8680
03:8637   8   8   CMP #$07
03:8639   8   8   BEQ $03:8679
03:863B   8   8   CMP #$06
03:863D   8   8   BEQ $03:8672
03:863F   8   8   CMP #$05
03:8641   8   8   BEQ $03:866B
03:8643   8   8   CMP #$04
03:8645   8   8   BEQ $03:8664
03:8647   8   8   CMP #$03
03:8649   8   8   BEQ $03:865D
03:864B   8   8   CMP #$02
03:864D   8   8   BEQ $03:8656
03:864F   8   8   LDA $1FD7         ; Stage 1 falls through to $1FD7 & $01. Any unsupported ID outside 2..8 would also fall through.
03:8652   8   8   BIT #$01
03:8654   8   8   BRA $03:8685
```

### 03:8656

Stage 2.

```asm
; Source    M   X   Instruction       Interpretation
03:8656   8   8   LDA $1FD1         ; Test $1FD1 & $10.
03:8659   8   8   BIT #$10
03:865B   8   8   BRA $03:8685
```

### 03:865D

Stage 3.

```asm
; Source    M   X   Instruction       Interpretation
03:865D   8   8   LDA $1FD7         ; Test $1FD7 & $08.
03:8660   8   8   BIT #$08
03:8662   8   8   BRA $03:8685
```

### 03:8664

Stage 4.

```asm
; Source    M   X   Instruction       Interpretation
03:8664   8   8   LDA $1FD7         ; Test $1FD7 & $02.
03:8667   8   8   BIT #$02
03:8669   8   8   BRA $03:8685
```

### 03:866B

Stage 5.

```asm
; Source    M   X   Instruction       Interpretation
03:866B   8   8   LDA $1FD1         ; Test $1FD1 & $20.
03:866E   8   8   BIT #$20
03:8670   8   8   BRA $03:8685
```

### 03:8672

Stage 6.

```asm
; Source    M   X   Instruction       Interpretation
03:8672   8   8   LDA $1FD7         ; Test $1FD7 & $04.
03:8675   8   8   BIT #$04
03:8677   8   8   BRA $03:8685
```

### 03:8679

Stage 7.

```asm
; Source    M   X   Instruction       Interpretation
03:8679   8   8   LDA $1FD1         ; Test $1FD1 & $40.
03:867C   8   8   BIT #$40
03:867E   8   8   BRA $03:8685
```

### 03:8680

Stage eight and common missing-item path.

```asm
; Source    M   X   Instruction       Interpretation
03:8680   8   8   LDA $1FD1         ; Stage 8 checks $1FD1 & $80.
03:8683   8   8   BIT #$80
03:8685   8   8   BNE $03:868A      ; BIT supplies Z for this branch.
03:8687   8   8   PLA
03:8688   8   8   INC A             ; Increment the saved selector only for a missing item. N/Z then reflect the adjusted byte.
03:8689   8   8   RTS
```

### 03:868A

Already owned.

```asm
; Source    M   X   Instruction       Interpretation
03:868A   8   8   PLA               ; Return the base selector unchanged. N/Z reflect PLA.
03:868B   8   8   RTS
```

### 03:868C

Third row, chip or armor.

```asm
; Source    M   X   Instruction       Interpretation
03:868C   8   8   PHA               ; Save the base message selector.
03:868D   8   8   LDA $9C0C,X       ; Reload stage ID using the cursor offset still in X.
03:8690   8   8   CMP #$08
03:8692   8   8   BEQ $03:86DD
03:8694   8   8   CMP #$07
03:8696   8   8   BEQ $03:86D6
03:8698   8   8   CMP #$06
03:869A   8   8   BEQ $03:86CF
03:869C   8   8   CMP #$05
03:869E   8   8   BEQ $03:86C8
03:86A0   8   8   CMP #$04
03:86A2   8   8   BEQ $03:86C1
03:86A4   8   8   CMP #$03
03:86A6   8   8   BEQ $03:86BA
03:86A8   8   8   CMP #$02
03:86AA   8   8   BEQ $03:86B3
03:86AC   8   8   LDA $1FD7         ; Stage 1 falls through to $1FD7 & $10. Any unsupported ID outside 2..8 would also fall through.
03:86AF   8   8   BIT #$10
03:86B1   8   8   BRA $03:86E2
```

### 03:86B3

Stage 2.

```asm
; Source    M   X   Instruction       Interpretation
03:86B3   8   8   LDA $1FD1         ; Test $1FD1 & $08.
03:86B6   8   8   BIT #$08
03:86B8   8   8   BRA $03:86E2
```

### 03:86BA

Stage 3.

```asm
; Source    M   X   Instruction       Interpretation
03:86BA   8   8   LDA $1FD7         ; Test $1FD7 & $20.
03:86BD   8   8   BIT #$20
03:86BF   8   8   BRA $03:86E2
```

### 03:86C1

Stage 4.

```asm
; Source    M   X   Instruction       Interpretation
03:86C1   8   8   LDA $1FD7         ; Test $1FD7 & $80.
03:86C4   8   8   BIT #$80
03:86C6   8   8   BRA $03:86E2
```

### 03:86C8

Stage 5.

```asm
; Source    M   X   Instruction       Interpretation
03:86C8   8   8   LDA $1FD1         ; Test $1FD1 & $04.
03:86CB   8   8   BIT #$04
03:86CD   8   8   BRA $03:86E2
```

### 03:86CF

Stage 6.

```asm
; Source    M   X   Instruction       Interpretation
03:86CF   8   8   LDA $1FD7         ; Test $1FD7 & $40.
03:86D2   8   8   BIT #$40
03:86D4   8   8   BRA $03:86E2
```

### 03:86D6

Stage 7.

```asm
; Source    M   X   Instruction       Interpretation
03:86D6   8   8   LDA $1FD1         ; Test $1FD1 & $01.
03:86D9   8   8   BIT #$01
03:86DB   8   8   BRA $03:86E2
```

### 03:86DD

Stage eight and common missing-item path.

```asm
; Source    M   X   Instruction       Interpretation
03:86DD   8   8   LDA $1FD1         ; Stage 8 checks $1FD1 & $02.
03:86E0   8   8   BIT #$02
03:86E2   8   8   BNE $03:86E7      ; BIT supplies Z for this branch.
03:86E4   8   8   PLA
03:86E5   8   8   INC A             ; Increment the saved selector only for a missing item. N/Z then reflect the adjusted byte.
03:86E6   8   8   RTS
```

### 03:86E7

Already owned.

```asm
; Source    M   X   Instruction       Interpretation
03:86E7   8   8   PLA               ; Return the base selector unchanged. N/Z reflect PLA.
03:86E8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-actor-4e.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`

## Open questions

- Regression. Without changing the cursor, calls 3 through 6 request transfers, then 7, 24 and 41 start messages. Check both outcomes of each of the 24 ownership tests and the two special choices. Stage 7 row three tests the same helmet bit as the wrapper, so its missing case requires a direct synthetic helper call.
- GameManager can load StageSelectionLevelId. NativePauseMenu.GetNativePauseView encodes helmet as bit 3 and derives a compact capacity. This panel tests native helmet bit 0 and the individual stage bits of $1FD4. Preserve the ownership identity and translate masks explicitly before comparing the three rows.
- The timing assumes admitted controller calls with no scene gate and a drained transfer queue between ticks. Compare the message lifecycle and visible overlap with a Stage Select capture. This note includes selector IDs and CPU work only.
