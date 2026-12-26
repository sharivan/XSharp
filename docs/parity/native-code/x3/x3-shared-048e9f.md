# X3 — Helmet map action $78, nineteen phase offsets and palette timing

$04:8E9F (headerless file offset $020E9F). After $04:A81C installs action $78, player dispatch uses the word at $04:82C3. The 19 even substate offsets cover a timed opening, a stage-dependent color ramp, marker placement, an input wait and restoration. On a synthetic uninterrupted run let R be the byte read at $06:B0B3 indexed by the stage and W the visits in substate $1A including its exit edge. The controller finishes after 267 + 2R + W action dispatches. This counts the first step at $8ECA. D=$09D8, DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $09D8 | +$03 | 1 | Phase as a byte offset. | `04:8E9F`, `04:8F05`, `04:8F0E`, `04:8FB8` |
| Player $09D8 | +$4E | 1 | Countdown. The final branch has opposite polarity from the shared delay. | `04:8EE3`, `04:8F0A`, `04:901F`, `04:9026` |
| Player $09D8 | +$BB | 2 | Separate effect controls at $0A93 and $0A94. | `04:8EF6`, `04:8F84`, `04:8FE9` |
| Player $09D8 | +$9A | 2 | Original saved palette word. | `04:8EFB`, `04:8FC1`, `04:8FDB` |
| Player $09D8 | +$8B | 2 | Whole saved word shifted right once. | `04:8EFE`, `04:8FCD` |
| Player $09D8 | +$3B | 1 | Input-edge high byte, mask $40. | `04:8FB0`, `04:8FB2` |
| Low WRAM | $00CB | 3 | Component mirrors stepped together. | `04:8ED8`, `04:8F69`, `04:9000` |
| Low WRAM | $0302 | 2 | Palette word rebuilt by both ramps and toggled by clock parity. | `04:8F00`, `04:918F`, `04:8FC3`, `04:8FD4`, `04:91D6` |
| Low WRAM | $00F2 | 1 | Shared selector for deferred work. | `04:8F22`, `04:8F3A`, `04:DCB6` |
| Low WRAM | $00A1 | 1 | Byte upload request incremented even for no-change fade visits. | `04:8FD7`, `04:9194`, `04:91DB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82C3` | `9F 8E` | `04` | `04:8E9F` | `04:8241` | Player action $78. |
| `04:8EA4` | `CA 8E` | `04` | `04:8ECA` | `04:8EA1` | Phase $00. Initialize. |
| `04:8EA6` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $02. Delay 20. |
| `04:8EA8` | `13 8F` | `04` | `04:8F13` | `04:8EA1` | Phase $04. Selector $98. |
| `04:8EAA` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $06. Delay 20. |
| `04:8EAC` | `2B 8F` | `04` | `04:8F2B` | `04:8EA1` | Phase $08. Selector $CE. |
| `04:8EAE` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $0A. Delay 20. |
| `04:8EB0` | `43 8F` | `04` | `04:8F43` | `04:8EA1` | Phase $0C. Request two effects. |
| `04:8EB2` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $0E. Delay 48. |
| `04:8EB4` | `60 8F` | `04` | `04:8F60` | `04:8EA1` | Phase $10. Ramp up. |
| `04:8EB6` | `84 8F` | `04` | `04:8F84` | `04:8EA1` | Phase $12. Clear second control. |
| `04:8EB8` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $14. Delay 60. |
| `04:8EBA` | `8F 8F` | `04` | `04:8F8F` | `04:8EA1` | Phase $16. Request one effect. |
| `04:8EBC` | `A3 8F` | `04` | `04:8FA3` | `04:8EA1` | Phase $18. Brighten and place markers. |
| `04:8EBE` | `B0 8F` | `04` | `04:8FB0` | `04:8EA1` | Phase $1A. Wait for input. |
| `04:8EC0` | `DB 8F` | `04` | `04:8FDB` | `04:8EA1` | Phase $1C. Clear first control and start fade. |
| `04:8EC2` | `EB 8F` | `04` | `04:8FEB` | `04:8EA1` | Phase $1E. Continue fade. |
| `04:8EC4` | `0A 8F` | `04` | `04:8F0A` | `04:8EA1` | Phase $20. Delay 30. |
| `04:8EC6` | `00 90` | `04` | `04:9000` | `04:8EA1` | Phase $22. Ramp down. |
| `04:8EC8` | `26 90` | `04` | `04:9026` | `04:8EA1` | Phase $24. Exit. |
| `04:8ED1` | `F4 B8` | `04` | `04:B8F4` | `04:8ED0` | Animation. |
| `04:8EEB` | `5B 80 01` | encoded | `01:805B` | `04:8EEA` | Palette. |
| `04:8F26` | `FF B4 00` | encoded | `00:B4FF` | `04:8F25` | List $98. |
| `04:8F3E` | `FF B4 00` | encoded | `00:B4FF` | `04:8F3D` | List $CE. |
| `04:8F4B` | `9A 90` | `04` | `04:909A` | `04:8F4A` | Effect eight. |
| `04:8F55` | `9A 90` | `04` | `04:909A` | `04:8F54` | Effect seven. |
| `04:8F97` | `9A 90` | `04` | `04:909A` | `04:8F96` | Effect nine. |
| `04:8FA4` | `33 91` | `04` | `04:9133` | `04:8FA3` | Fade up. |
| `04:8FAD` | `36 90` | `04` | `04:9036` | `04:8FAC` | Markers. |
| `04:8FEC` | `9B 91` | `04` | `04:919B` | `04:8FEB` | Fade down. |
| `04:901A` | `5B 80 01` | encoded | `01:805B` | `04:9019` | Restore palette. |
| `04:9022` | `AB DC 04` | encoded | `04:DCAB` | `04:9021` | Cleanup. |
| `04:9034` | `EA A6` | `04` | `04:A6EA` | `04:9033` | Idle. |
| `04:DCBF` | `FF B4 00` | encoded | `00:B4FF` | `04:DCBE` | Schedule transfer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B0B4` | `0330B4` | `04:8F63` | 8 | 1 | 1 | 8 | Operand `06:B0B3`, first byte index 1. Stage-specific ramp thresholds. |
| `06:8944` | `030944` | `04:DCB1` | 8 | 1 | 1 | 8 | Operand `06:8943`, first byte index 1. Cleanup selectors for stages one through eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Ordinary action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02
04:8241   8   8   JSR ($824B,X)     ; With +$02=$78 the indexed word is $8E9F.
```

### 04:8E9F

Phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:8E9F   8   8   LDX $03
04:8EA1   8   8   JMP ($8EA4,X)     ; Use +$03 directly as a byte offset. All 19 ordinary offsets appear below.
```

### 04:8ECA

Phase $00 enters the map and seeds the first delay.

```asm
; Source    M   X   Instruction       Interpretation
04:8ECA   8   8   LDA #$40
04:8ECC   8   8   TSB $69           ; Set bit six in the held facing byte.
04:8ECE   8   8   LDA #$50
04:8ED0   8   8   JSR $B8F4         ; Select animation $50.
04:8ED3   8   8   LDA #$93
04:8ED5   8   8   STA $00CA         ; Set the color-math mask and clear the three component mirrors.
04:8ED8   8   8   STZ $00CB
04:8EDB   8   8   STZ $00CC
04:8EDE   8   8   STZ $00CD
04:8EE1   8   8   LDA #$14
04:8EE3   8   8   STA $4E           ; Twenty visits of the delay handler.
04:8EE5   8   8   REP #$10
04:8EE7   8  16   LDY #$0130
04:8EEA   8  16   JSL $01805B       ; Unbiased list $0130.
04:8EEE   8  16   REP #$20
04:8EF0  16  16   STZ $00BF
04:8EF3  16  16   LDA #$0101
04:8EF6  16  16   STA $BB           ; Enable the two effect controls at $0A93 and $0A94.
04:8EF8  16  16   LDA $0302
04:8EFB  16  16   STA $9A           ; Save the color word just installed at $0302, $03C0 on the pinned image.
04:8EFD  16  16   LSR A
04:8EFE  16  16   STA $8B           ; Save the whole word shifted right once, $01E0.
04:8F00  16  16   STZ $0302         ; Blank the color before the opening ramp.
04:8F03  16  16   SEP #$30
04:8F05   8   8   INC $03
04:8F07   8   8   INC $03           ; Advance by two.
04:8F09   8   8   RTS
```

### 04:8F0A

Phases $02, $06, $0A, $0E, $14 and $20.

```asm
; Source    M   X   Instruction       Interpretation
04:8F0A   8   8   DEC $4E           ; Consume exactly the current byte countdown under ordinary nonzero starts. The expiry visit advances without executing the next handler.
04:8F0C   8   8   BNE $04:8F12
04:8F0E   8   8   INC $03
04:8F10   8   8   INC $03
04:8F12   8   8   RTS
```

### 04:8F13

Phase $04 schedules a list.

```asm
; Source    M   X   Instruction       Interpretation
04:8F13   8   8   LDA #$14          ; Another twenty-visit delay.
04:8F15   8   8   STA $4E
04:8F17   8   8   INC $03
04:8F19   8   8   INC $03
04:8F1B   8   8   PHD
04:8F1C   8   8   PEA $0000
04:8F1F   8   8   PLD
04:8F20   8   8   LDA #$98          ; Install the next selector with D=0.
04:8F22   8   8   STA $00F2
04:8F25   8   8   JSL $00B4FF       ; Schedule selector $98 using the same task entry as initial admission.
04:8F29   8   8   PLD               ; Restore player D.
04:8F2A   8   8   RTS
```

### 04:8F2B

Phase $08 schedules a list.

```asm
; Source    M   X   Instruction       Interpretation
04:8F2B   8   8   LDA #$14          ; Another twenty-visit delay.
04:8F2D   8   8   STA $4E
04:8F2F   8   8   INC $03
04:8F31   8   8   INC $03
04:8F33   8   8   PHD
04:8F34   8   8   PEA $0000
04:8F37   8   8   PLD
04:8F38   8   8   LDA #$CE          ; Install the next selector with D=0.
04:8F3A   8   8   STA $00F2
04:8F3D   8   8   JSL $00B4FF       ; Schedule selector $CE using the same task entry as initial admission.
04:8F41   8   8   PLD               ; Restore player D.
04:8F42   8   8   RTS
```

### 04:8F43

Phase $0C requests two small slots.

```asm
; Source    M   X   Instruction       Interpretation
04:8F43   8   8   REP #$10
04:8F45   8  16   LDA #$08
04:8F47   8  16   LDY #$0A93
04:8F4A   8  16   JSR $909A         ; Argument eight, control address $0A93.
```

### 04:8F4D

Second companion.

```asm
; Source    M   X   Instruction       Interpretation
04:8F4D   8   8   REP #$10
04:8F4F   8  16   LDA #$07
04:8F51   8  16   LDY #$0A94
04:8F54   8  16   JSR $909A         ; Argument seven, control address $0A94. This attempt is independent of the first.
```

### 04:8F57

Following delay.

```asm
; Source    M   X   Instruction       Interpretation
04:8F57   8   8   LDA #$30
04:8F59   8   8   STA $4E           ; Start 48 visits even after either failure.
04:8F5B   8   8   INC $03
04:8F5D   8   8   INC $03
04:8F5F   8   8   RTS
```

### 04:8F60

Phase $10 raises all component mirrors.

```asm
; Source    M   X   Instruction       Interpretation
04:8F60   8   8   LDY $1FAE
04:8F63   8   8   LDA $B0B3,Y       ; For stages one through eight the thresholds are 18, 22, 24, 15, 21, 18, 26 and 20.
04:8F66   8   8   STA $0000
04:8F69   8   8   INC $00CB
04:8F6C   8   8   INC $00CC
04:8F6F   8   8   INC $00CD
04:8F72   8   8   LDA $00CB         ; Compare the incremented red byte using N from the subtraction.
04:8F75   8   8   CMP $0000
04:8F78   8   8   BMI $04:8F83
04:8F7A   8   8   LDA #$04
04:8F7C   8   8   STA $1F22         ; Publish four on threshold.
04:8F7F   8   8   INC $03
04:8F81   8   8   INC $03
04:8F83   8   8   RTS
```

### 04:8F84

Phase $12 clears the second control.

```asm
; Source    M   X   Instruction       Interpretation
04:8F84   8   8   STZ $BC
04:8F86   8   8   LDA #$3C
04:8F88   8   8   STA $4E           ; Seed sixty delay visits.
04:8F8A   8   8   INC $03
04:8F8C   8   8   INC $03
04:8F8E   8   8   RTS
```

### 04:8F8F

Phase $16 requests another effect and enables BG3.

```asm
; Source    M   X   Instruction       Interpretation
04:8F8F   8   8   REP #$10
04:8F91   8  16   LDA #$09
04:8F93   8  16   LDY #$0A93
04:8F96   8  16   JSR $909A         ; Argument nine linked to $0A93.
```

### 04:8F99

Enable BG3.

```asm
; Source    M   X   Instruction       Interpretation
04:8F99   8   8   LDA #$04
04:8F9B   8   8   TSB $00C1         ; Set BG3 on the main screen even if allocation failed.
04:8F9E   8   8   INC $03
04:8FA0   8   8   INC $03
04:8FA2   8   8   RTS
```

### 04:8FA3

Phase $18 brightens palette entry one.

```asm
; Source    M   X   Instruction       Interpretation
04:8FA3   8   8   JSR $9133
04:8FA6   8   8   BNE $04:8FAF      ; Advance only when no component changed. For target $03C0 this takes 30 changes and a final no-change visit.
04:8FA8   8   8   INC $03
04:8FAA   8   8   INC $03
04:8FAC   8   8   JSR $9036         ; Place ownership-dependent markers after color completion.
04:8FAF   8   8   RTS
```

### 04:8FB0

Phase $1A waits for the input edge.

```asm
; Source    M   X   Instruction       Interpretation
04:8FB0   8   8   LDA $3B
04:8FB2   8   8   BIT #$40          ; Test bit six of the high input-edge byte.
04:8FB4   8   8   BEQ $04:8FBA
04:8FB6   8   8   INC $03
04:8FB8   8   8   INC $03           ; Advance for next visit. Continue this visit into the palette alternation.
04:8FBA   8   8   LDA $09CC
04:8FBD   8   8   BIT #$01
04:8FBF   8   8   BNE $04:8FCD      ; Odd logic counts use the shifted color. Even counts use the original word.
04:8FC1   8   8   LDA $9A
04:8FC3   8   8   STA $0302
04:8FC6   8   8   LDA $9B
04:8FC8   8   8   STA $0303
04:8FCB   8   8   BRA $04:8FD7
```

### 04:8FCD

Odd color and shared publication.

```asm
; Source    M   X   Instruction       Interpretation
04:8FCD   8   8   LDA $8B
04:8FCF   8   8   STA $0302
04:8FD2   8   8   LDA $8C
04:8FD4   8   8   STA $0303
04:8FD7   8   8   INC $00A1         ; Increment the palette request every waiting visit including the edge.
04:8FDA   8   8   RTS
```

### 04:8FDB

Phases $1C and $1E share the descending ramp.

```asm
; Source    M   X   Instruction       Interpretation
04:8FDB   8   8   LDA $9A           ; First restore the saved color irrespective of the preceding parity.
04:8FDD   8   8   STA $0302
04:8FE0   8   8   LDA $9B
04:8FE2   8   8   STA $0303
04:8FE5   8   8   INC $03
04:8FE7   8   8   INC $03
04:8FE9   8   8   STZ $BB           ; Clear the first control and immediately run the first fade step.
04:8FEB   8   8   JSR $919B         ; Phase $1E starts directly at this call. The two phases together consume 31 visits.
04:8FEE   8   8   BNE $04:8FFF
04:8FF0   8   8   LDA #$04
04:8FF2   8   8   TRB $00C1         ; Disable BG3 after the last no-change test.
04:8FF5   8   8   STZ $BC
04:8FF7   8   8   LDA #$1E
04:8FF9   8   8   STA $4E           ; Seed 30 visits of the ordinary delay at offset $20.
04:8FFB   8   8   INC $03
04:8FFD   8   8   INC $03
04:8FFF   8   8   RTS
```

### 04:9000

Phase $22 lowers all component mirrors.

```asm
; Source    M   X   Instruction       Interpretation
04:9000   8   8   DEC $00CB
04:9003   8   8   DEC $00CC
04:9006   8   8   DEC $00CD
04:9009   8   8   LDA $00CB
04:900C   8   8   BNE $04:9025      ; Only reaching zero advances.
04:900E   8   8   LDA #$00
04:9010   8   8   STA $1F22         ; Clear the global byte previously set to four.
04:9013   8   8   INC $03
04:9015   8   8   INC $03
04:9017   8   8   LDY #$A0
04:9019   8   8   JSL $01805B       ; Restore list $A0.
04:901D   8   8   LDA #$1E
04:901F   8   8   STA $4E           ; Set a 30-count delay but the next branch treats nonzero as the exit.
04:9021   8   8   JSL $04DCAB       ; Optional stage-specific transfer.
04:9025   8   8   RTS
```

### 04:9026

Phase $24 tests the decremented byte.

```asm
; Source    M   X   Instruction       Interpretation
04:9026   8   8   DEC $4E
04:9028   8   8   BNE $04:902B      ; BNE takes the normal 30 to 29 transition straight to release. Starting at one returns once with zero.
04:902A   8   8   RTS
```

### 04:902B

Restore idle.

```asm
; Source    M   X   Instruction       Interpretation
04:902B   8   8   STZ $1F45
04:902E   8   8   STZ $1F4F
04:9031   8   8   STZ $7D           ; Clear all three gates.
04:9033   8   8   JMP $A6EA         ; Tail call the idle request. The helmet admission latch at $1FE1 survives.
```

### 04:9133

Color up, file $021133.

```asm
; Source    M   X   Instruction       Interpretation
04:9133   8   8   REP #$30
04:9135  16  16   LDX #$0000
04:9138  16  16   LDA $9A
04:913A  16  16   AND #$001F        ; Mask each saved component separately.
04:913D  16  16   STA $0004
04:9140  16  16   LDA $9A
04:9142  16  16   AND #$03E0
04:9145  16  16   STA $0006
04:9148  16  16   LDA $9A
04:914A  16  16   AND #$7C00
04:914D  16  16   STA $0008
04:9150  16  16   LDA $0302         ; Compare the current shadow color with that target.
04:9153  16  16   STA $0000
04:9156  16  16   STZ $0002
04:9159  16  16   AND #$001F
04:915C  16  16   CMP $0004
04:915F  16  16   BEQ $04:9163
04:9161  16  16   INX               ; Count how many components still require an increment. This assumes the ordinary start at zero.
04:9162  16  16   INC A
04:9163  16  16   STA $0002
04:9166  16  16   LDA $0000
04:9169  16  16   AND #$03E0
04:916C  16  16   CMP $0006
04:916F  16  16   BEQ $04:9176
04:9171  16  16   INX
04:9172  16  16   CLC
04:9173  16  16   ADC #$0020        ; Green changes by one five-bit level.
04:9176  16  16   TSB $0002
04:9179  16  16   LDA $0000
04:917C  16  16   AND #$7C00
04:917F  16  16   CMP $0008
04:9182  16  16   BEQ $04:9189
04:9184  16  16   INX
04:9185  16  16   CLC
04:9186  16  16   ADC #$0400
04:9189  16  16   TSB $0002
04:918C  16  16   LDA $0002
04:918F  16  16   STA $0302         ; Store the recombined color.
04:9192  16  16   SEP #$30
04:9194   8   8   INC $00A1
04:9197   8   8   TXA               ; A low and Z come from the change count, independent of the upload request.
04:9198   8   8   ORA #$00
04:919A   8   8   RTS
```

### 04:919B

Color down, file $02119B.

```asm
; Source    M   X   Instruction       Interpretation
04:919B   8   8   REP #$30
04:919D  16  16   LDX #$0000
04:91A0  16  16   LDA $0302
04:91A3  16  16   STA $0000
04:91A6  16  16   STZ $0002
04:91A9  16  16   AND #$001F
04:91AC  16  16   BEQ $04:91B0      ; Skip zero channels, count every other channel and decrement once.
04:91AE  16  16   INX
04:91AF  16  16   DEC A
04:91B0  16  16   STA $0002
04:91B3  16  16   LDA $0000
04:91B6  16  16   AND #$03E0
04:91B9  16  16   BEQ $04:91C0
04:91BB  16  16   INX
04:91BC  16  16   SEC
04:91BD  16  16   SBC #$0020
04:91C0  16  16   TSB $0002
04:91C3  16  16   LDA $0000
04:91C6  16  16   AND #$7C00
04:91C9  16  16   BEQ $04:91D0
04:91CB  16  16   INX
04:91CC  16  16   SEC
04:91CD  16  16   SBC #$0400
04:91D0  16  16   TSB $0002
04:91D3  16  16   LDA $0002
04:91D6  16  16   STA $0302         ; Store the rebuilt BGR555 result.
04:91D9  16  16   SEP #$30
04:91DB   8   8   INC $00A1         ; Publish even on the final zero-to-zero visit.
04:91DE   8   8   TXA
04:91DF   8   8   ORA #$00          ; Return Z set only when no component changed.
04:91E1   8   8   RTS
```

### 04:DCAB

Stage cleanup transfer, file $025CAB.

```asm
; Source    M   X   Instruction       Interpretation
04:DCAB   8   8   PHP
04:DCAC   8   8   SEP #$30
04:DCAE   8   8   LDY $1FAE
04:DCB1   8   8   LDA $8943,Y       ; Stages two, three and four select $32, $66 and $74. Other ordinary stages read zero.
04:DCB4   8   8   BEQ $04:DCC3      ; Zero returns without replacing $F2.
04:DCB6   8   8   STA $00F2
04:DCB9   8   8   PHD
04:DCBA   8   8   PEA $0000
04:DCBD   8   8   PLD
04:DCBE   8   8   JSL $00B4FF       ; Queue the same task with page zero.
04:DCC2   8   8   PLD
04:DCC3   8   8   PLP               ; Restore status including carry and widths.
```

### 04:DCC4

Cleanup return.

```asm
; Source    M   X   Instruction       Interpretation
04:DCC4   8   8   RTL               ; Return with player D and M8/X8. Y contains the stage.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0384b1.md`
- `docs/parity/native-code/x3/x3-event-11.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `XSharp/Engine/Players/X3HelmetRecoveryControl.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerArmor.cs`

## Open questions

- Regression. Use the current action word loop for all eight ordinary stages with exactly three wait visits, terminating on an odd clock. Expect 306, 314, 318, 300, 312, 306, 322 and 310 visits. Confirm the restored even color starts the first fade-down step immediately. Verify release with countdown 29, and separately seed one to test the opposite branch.
- X3HelmetRecoveryControl covers the recovery clock and PlayerArmor handles the enhanced equipment palette. These do not establish this ordinary helmet action’s stage-dependent delay, ownership markers or BG3 sequencing. Keep the Stage Select helmet panel separate as it consumes the same flags for a different task.
- The fixture dispatches only the action and its direct callees. It leaves scheduled transfer tasks pending, holds child slots and supplies the input edge explicitly. No rendered map, task completion or actual user dwell time was measured.
