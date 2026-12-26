# X3 — Opening actor $07, long render entry, queue order and optional transfer

$00:DD55 (headerless file offset $005D55). $00:DD55 is the long tail entry to $03:8DA0. The neighboring $00:DD59 is a separate short wrapper. The actor $07 task establishes D zero, uses DBR=$06 and calls with byte registers. With the third gate clear, the first call reserves sixteen entries. The waiting loop submits after the normal actor scan and before polling completion. The prior Hanging Rock analysis follows one queue into the live-slot reader. This review connects all six queues, the fixed slots, the command calls and the final retirement of the counts. CPU writes alone do not establish the rendered image.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F22 | 2 | Two byte displacements. The task supplies 4,4 and then 8,4. | `07:8138`, `07:813D`, `07:814C`, `03:8FF0`, `03:91A2` |
| Low WRAM | $1F1F | 2 | Optional third setup gate, tested as a word. | `03:92BF` |
| D zero | $E2 | 2 | Previous reservation, copied before clearing the live word. | `03:8E40` |
| D zero | $E4 | 2 | Reservation passed to the CX4 window as a low byte and a scaled word. | `03:9196`, `03:8DBC`, `03:8DCA`, `03:8E42` |
| D zero | $E6 | 1 | Separate byte. The opening task clears it explicitly after the first call. | `03:919C`, `03:8DD1`, `07:8147` |
| D zero | $E8 | 6 | Six byte counts, cleared after consumption. | `03:8EBA`, `03:8ED1`, `03:8EE8`, `03:8F00`, `03:8F17`, `03:8F2E`, `03:8E4A` |
| Low WRAM | $0700 | 384 | Six contiguous arrays of 32 slot pointers. Fixed slots intervene between the third and fourth arrays. | `03:8EC0`, `03:8ED7`, `03:8EEE`, `03:8F06`, `03:8F1D`, `03:8F34` |
| CX4 window | $6220 + 16i | 16 | Integer X and Y, low attributes, auxiliary byte, high attributes and three pointer bytes. Bytes 10 through 15 are not written by this reader. | `03:8F9C`, `03:8FA1`, `03:8F90`, `03:8F95`, `03:8F89`, `03:8FD7`, `03:8FDC` |
| CX4 window | $6620 | 1 | Count incremented for each converted record. No local check against output overlap. | `03:8DD4`, `03:8F73`, `03:8F76` |
| CX4 window | $6621 | 9 | Camera X and Y, $E7, low $E4, scaled $E4 word and $E6. | `03:8DB1`, `03:8DB7`, `03:8DC1`, `03:8DBC`, `03:8DCA`, `03:8DD1` |
| Low WRAM | $1F6A | 1 | Nonzero enables the 544-byte copy. This routine does not clear it. | `01:E3E2`, `03:8DF5` |
| Low WRAM | $1F6C | 3 | One-shot command flag and two argument bytes. | `01:E404`, `03:8E11`, `03:8E14`, `03:8E20` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:8141` | `55 DD 00` | encoded | `00:DD55` | `07:8140` | Initial long call. |
| `07:8154` | `4F DD 00` | encoded | `00:DD4F` | `07:8153` | Normal actor scan. |
| `07:8158` | `55 DD 00` | encoded | `00:DD55` | `07:8157` | Polling-loop call. |
| `00:DD56` | `A0 8D 03` | encoded | `03:8DA0` | `00:DD55` | Long rendering tail. |
| `00:DD5A` | `A0 8D 03` | encoded | `03:8DA0` | `00:DD59` | Separate short wrapper. |
| `03:8DA6` | `ED 8F` | `03` | `03:8FED` | `03:8DA5` | First selector. |
| `03:8DA9` | `9F 91` | `03` | `03:919F` | `03:8DA8` | Second selector. |
| `03:8DAC` | `BF 92` | `03` | `03:92BF` | `03:8DAB` | Third gate. |
| `03:8DD8` | `B3 8E` | `03` | `03:8EB3` | `03:8DD7` | First queues. |
| `03:8DDB` | `3F 8F` | `03` | `03:8F3F` | `03:8DDA` | Three fixed slots. |
| `03:8DDE` | `E2 8F` | `03` | `03:8FE2` | `03:8DDD` | Fourth fixed slot. |
| `03:8DE1` | `F9 8E` | `03` | `03:8EF9` | `03:8DE0` | Final queues. |
| `03:8F21` | `70 8F` | `03` | `03:8F70` | `03:8F20` | Actor priority six. |
| `03:8DED` | `A0 26 7E` | encoded | `7E:26A0` | `03:8DEC` | Command zero. |
| `03:8DF1` | `7E DA 04` | encoded | `04:DA7E` | `03:8DF0` | Paired-record consumer. |
| `03:8E33` | `A0 26 7E` | encoded | `7E:26A0` | `03:8E32` | Optional command. |
| `03:8E39` | `2F 87 00` | encoded | `00:872F` | `03:8E38` | Follow-up request. |
| `03:8FFB` | `81 91` | `03` | `03:9181` | `03:8FF4` | First selector four. |
| `03:8FFD` | `94 91` | `03` | `03:9194` | `03:8FF4` | First selector six. |
| `03:8FFF` | `9E 91` | `03` | `03:919E` | `03:8FF4` | First selector eight. |
| `03:91AD` | `AB 92` | `03` | `03:92AB` | `03:91A6` | Second selector four. |
| `0D:8009` | `DB 83 0D` | encoded | `0D:83DB` | `03:8FB1` | Group three frame directory. |
| `0D:83DB` | `D8 CA 0D` | encoded | `0D:CAD8` | `03:8FCB` | Group three with low selector zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD55

Long entry.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8   8   JML $038DA0       ; JML leaves the caller’s long return address for $03:8E4F.
```

### 00:DD59

Adjacent short entry.

```asm
; Source    M   X   Instruction       Interpretation
00:DD59   8   8   JSL $038DA0       ; This separate JSL returns here to RTS.
00:DD5D   8   8   RTS
```

### 07:8000

Opening task context.

```asm
; Source    M   X   Instruction       Interpretation
07:8000   8   8   LDA #$00
07:8002   8   8   XBA
07:8003   8   8   LDA #$00
07:8005   8   8   TCD               ; Clear both halves of B:A and set D zero.
```

### 07:8136

First submission and polling loop.

```asm
; Source    M   X   Instruction       Interpretation
07:8136   8   8   LDA #$04
07:8138   8   8   STA $1F22         ; First selector four.
07:813B   8   8   LDA #$04
07:813D   8   8   STA $1F23         ; Second selector four.
07:8140   8   8   JSL $00DD55       ; Render before the first loop scan.
07:8144   8   8   STZ $00E4
07:8147   8   8   STZ $00E6         ; Clear $00E6 separately. The shared cleanup does not clear this byte.
07:814A   8   8   LDA #$08
07:814C   8   8   STA $1F22         ; Change the first selector to eight. Leave the second at four.
07:814F   8   8   JSL $008879       ; An interrupted yield need not return to the scan.
07:8153   8   8   JSL $00DD4F       ; The normal scan saves and restores D.
07:8157   8   8   JSL $00DD55       ; Submit the just-scanned slots.
07:815B   8   8   LDA $0D55         ; Poll actor completion after submission.
07:815E   8   8   BEQ $07:814F      ; Repeat on zero.
```

### 00:DD4F

Actor scan wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:DD4F   8   8   PHD
00:DD50   8   8   JSR $DCC0
00:DD53   8   8   PLD               ; Restore task D before the render call.
00:DD54   8   8   RTL
```

### 07:9D83

Actor $07 fields used below.

```asm
; Source    M   X   Instruction       Interpretation
07:9D83   8   8   LDA #$03
07:9D85   8   8   STA $16           ; Group three.
07:9D87   8   8   LDA #$40
07:9D89   8   8   STA $18           ; Auxiliary attribute $40.
07:9D8B   8   8   LDA #$3F
07:9D8D   8   8   STA $11
07:9D8F   8   8   LDA #$06
07:9D91   8   8   STA $12           ; Priority six feeds the $0800 queue.
```

### 03:8DA0

Common render pass, extended through both service calls.

```asm
; Source    M   X   Instruction       Interpretation
03:8DA0   8   8   PHP               ; Save caller status. No D reset here.
03:8DA1   8   8   SEP #$20
03:8DA3   8   8   REP #$10          ; Use word indexes for table displacements and slot addresses.
03:8DA5   8  16   JSR $8FED         ; First selector uses $1F22.
03:8DA8   8  16   JSR $919F         ; Second selector uses $1F23.
03:8DAB   8  16   JSR $92BF         ; A nonzero word at $1F1F can override the reservation.
03:8DAE   8  16   LDX $1E5D
03:8DB1   8  16   STX $6621         ; Camera X followed by Y in the CX4 window.
03:8DB4   8  16   LDX $1E60
03:8DB7   8  16   STX $6623
03:8DBA   8  16   LDA $E4
03:8DBC   8  16   STA $6626
03:8DBF   8  16   LDA $E7
03:8DC1   8  16   STA $6625         ; Byte $E7 goes to $6625. Byte $E4 previously went to $6626.
03:8DC4   8  16   REP #$20
03:8DC6  16  16   LDA $E4
03:8DC8  16  16   ASL A
03:8DC9  16  16   ASL A
03:8DCA  16  16   STA $6627         ; Four times word $E4 modulo 65536.
03:8DCD  16  16   SEP #$20
03:8DCF   8  16   LDA $E6
03:8DD1   8  16   STA $6629         ; Copy the separate $E6 byte.
03:8DD4   8  16   STZ $6620         ; Clear the live record count before traversal.
03:8DD7   8  16   JSR $8EB3         ; Consume $0700, $0740, $0780.
03:8DDA   8  16   JSR $8F3F         ; Consider fixed slots $0B08, $0B28, $0AE8 in that order.
03:8DDD   8  16   JSR $8FE2         ; Consider $09D8 separately.
03:8DE0   8  16   JSR $8EF9         ; Consume $07C0, $0800, $0840.
03:8DE3   8  16   PHP               ; Preserve M8/X16 across the two byte-mode calls.
03:8DE4   8  16   SEP #$30
03:8DE6   8   8   LDA #$00
03:8DE8   8   8   LDX #$01
03:8DEA   8   8   LDY #$00
03:8DEC   8   8   JSL $7E26A0       ; Request command zero with X=1 and Y=0.
03:8DF0   8   8   JSL $04DA7E       ; Process any published records at $1E28.
03:8DF4   8   8   PLP               ; Restore M8/X16 for the optional copy test.
```

### 03:8FED

Selector dispatch using $1F22.

```asm
; Source    M   X   Instruction       Interpretation
03:8FED   8  16   LDA #$00
03:8FEF   8  16   XBA               ; Clear B.
03:8FF0   8  16   LDA $1F22         ; Use this byte as a word-table displacement.
03:8FF3   8  16   TAX
03:8FF4   8  16   JMP ($8FF7,X)     ; No scaling or bounds check here.
```

### 03:919F

Selector dispatch using $1F23.

```asm
; Source    M   X   Instruction       Interpretation
03:919F   8  16   LDA #$00
03:91A1   8  16   XBA               ; Clear B.
03:91A2   8  16   LDA $1F23         ; Use this byte as a word-table displacement.
03:91A5   8  16   TAX
03:91A6   8  16   JMP ($91A9,X)     ; No scaling or bounds check here.
```

### 03:9181

First selector four, six or eight.

```asm
; Source    M   X   Instruction       Interpretation
03:9181   8  16   LDX #$001C        ; Four begins with displacement 28.
03:9184   8  16   LDA #$E0
03:9186   8  16   STA $6001,X       ; Write $E0 to $6001 + 4i in descending order for i=7..0.
03:9189   8  16   DEX
03:918A   8  16   DEX
03:918B   8  16   DEX
03:918C   8  16   DEX
03:918D   8  16   BPL $03:9184
03:918F   8  16   LDA #$04
03:9191   8  16   STA $1F22         ; Keep selector four.
03:9194   8  16   LDA #$10          ; Six enters here and skips the eight stores.
03:9196   8  16   STA $E4           ; Word $E4 becomes sixteen.
03:9198   8  16   STZ $E5
03:919A   8  16   LDA #$04
03:919C   8  16   STA $E6           ; Store four at $E6.
03:919E   8  16   RTS               ; Eight enters directly at RTS.
```

### 03:92AB

Second selector four.

```asm
; Source    M   X   Instruction       Interpretation
03:92AB   8  16   LDX #$001C
03:92AE   8  16   LDA #$E0
03:92B0   8  16   STA $6021,X       ; Write $E0 to $6021 + 4i in descending order for i=7..0.
03:92B3   8  16   DEX
03:92B4   8  16   DEX
03:92B5   8  16   DEX
03:92B6   8  16   DEX
03:92B7   8  16   BPL $03:92AE
03:92B9   8  16   LDA #$04
03:92BB   8  16   STA $1F23         ; Keep selector four.
03:92BE   8  16   RTS               ; Return without changing the reservation.
```

### 03:92BF

Independent third gate.

```asm
; Source    M   X   Instruction       Interpretation
03:92BF   8  16   LDX $1F1F
03:92C2   8  16   BEQ $03:92BE      ; Zero word at $1F1F returns via $03:92BE.
03:92C4   8  16   LDA #$18
03:92C6   8  16   STA $E4           ; Otherwise force word $E4 to 24.
03:92C8   8  16   STZ $E5
03:92CA   8  16   LDA #$06
03:92CC   8  16   STA $E6           ; Force $E6 to six.
03:92CE   8  16   LDA #$00
03:92D0   8  16   XBA
03:92D1   8  16   LDA $1F21
03:92D4   8  16   TAX
03:92D5   8  16   JMP ($92D8,X)     ; The optional selector at $1F21 needs a separate review.
```

### 03:8EB3

Queue at $0700, count $E8.

```asm
; Source    M   X   Instruction       Interpretation
03:8EB3   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8EB5   8  16   LDA #$00
03:8EB7   8  16   XBA
03:8EB8   8  16   LDA $0E
03:8EBA   8  16   CMP $E8
03:8EBC   8  16   BCS $03:8ECA      ; Stop at index >= count. The producer is responsible for capacity.
03:8EBE   8  16   ASL A
03:8EBF   8  16   TAY
03:8EC0   8  16   LDX $0700,Y       ; Word slot pointer at double the byte index.
03:8EC3   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8EC6   8  16   INC $0E
03:8EC8   8  16   BRA $03:8EB5      ; Repeat from the B clear.
```

### 03:8ECA

Queue at $0740, count $E9.

```asm
; Source    M   X   Instruction       Interpretation
03:8ECA   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8ECC   8  16   LDA #$00
03:8ECE   8  16   XBA
03:8ECF   8  16   LDA $0E
03:8ED1   8  16   CMP $E9
03:8ED3   8  16   BCS $03:8EE1      ; Stop at index >= count. The producer is responsible for capacity.
03:8ED5   8  16   ASL A
03:8ED6   8  16   TAY
03:8ED7   8  16   LDX $0740,Y       ; Word slot pointer at double the byte index.
03:8EDA   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8EDD   8  16   INC $0E
03:8EDF   8  16   BRA $03:8ECC      ; Repeat from the B clear.
```

### 03:8EE1

Queue at $0780, count $EA.

```asm
; Source    M   X   Instruction       Interpretation
03:8EE1   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8EE3   8  16   LDA #$00
03:8EE5   8  16   XBA
03:8EE6   8  16   LDA $0E
03:8EE8   8  16   CMP $EA
03:8EEA   8  16   BCS $03:8EF8      ; Stop at index >= count. The producer is responsible for capacity.
03:8EEC   8  16   ASL A
03:8EED   8  16   TAY
03:8EEE   8  16   LDX $0780,Y       ; Word slot pointer at double the byte index.
03:8EF1   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8EF4   8  16   INC $0E
03:8EF6   8  16   BRA $03:8EE3      ; Repeat from the B clear.
```

### 03:8EF9

Queue at $07C0, count $EB.

```asm
; Source    M   X   Instruction       Interpretation
03:8EF9   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8EFB   8  16   LDA #$00
03:8EFD   8  16   XBA
03:8EFE   8  16   LDA $0E
03:8F00   8  16   CMP $EB
03:8F02   8  16   BCS $03:8F10      ; Stop at index >= count. The producer is responsible for capacity.
03:8F04   8  16   ASL A
03:8F05   8  16   TAY
03:8F06   8  16   LDX $07C0,Y       ; Word slot pointer at double the byte index.
03:8F09   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8F0C   8  16   INC $0E
03:8F0E   8  16   BRA $03:8EFB      ; Repeat from the B clear.
```

### 03:8F10

Queue at $0800, count $EC.

```asm
; Source    M   X   Instruction       Interpretation
03:8F10   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8F12   8  16   LDA #$00
03:8F14   8  16   XBA
03:8F15   8  16   LDA $0E
03:8F17   8  16   CMP $EC
03:8F19   8  16   BCS $03:8F27      ; Stop at index >= count. The producer is responsible for capacity.
03:8F1B   8  16   ASL A
03:8F1C   8  16   TAY
03:8F1D   8  16   LDX $0800,Y       ; Word slot pointer at double the byte index.
03:8F20   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8F23   8  16   INC $0E
03:8F25   8  16   BRA $03:8F12      ; Repeat from the B clear.
```

### 03:8F27

Queue at $0840, count $ED.

```asm
; Source    M   X   Instruction       Interpretation
03:8F27   8  16   STZ $0E           ; Reset the direct-page byte index.
03:8F29   8  16   LDA #$00
03:8F2B   8  16   XBA
03:8F2C   8  16   LDA $0E
03:8F2E   8  16   CMP $ED
03:8F30   8  16   BCS $03:8F3E      ; Stop at index >= count. The producer is responsible for capacity.
03:8F32   8  16   ASL A
03:8F33   8  16   TAY
03:8F34   8  16   LDX $0840,Y       ; Word slot pointer at double the byte index.
03:8F37   8  16   JSR $8F70         ; Read the current slot with no new active or visibility check.
03:8F3A   8  16   INC $0E
03:8F3C   8  16   BRA $03:8F29      ; Repeat from the B clear.
```

### 03:8EF8

End of three queues.

```asm
; Source    M   X   Instruction       Interpretation
03:8EF8   8  16   RTS               ; Return to the common pass.
```

### 03:8F3E

End of three queues.

```asm
; Source    M   X   Instruction       Interpretation
03:8F3E   8  16   RTS               ; Return to the common pass.
```

### 03:8F3F

Three intervening fixed slots.

```asm
; Source    M   X   Instruction       Interpretation
03:8F3F   8  16   LDA $0B08
03:8F42   8  16   BEQ $03:8F4F      ; Each slot requires both active and nonzero +$0E.
03:8F44   8  16   LDA $0B16
03:8F47   8  16   BEQ $03:8F4F
03:8F49   8  16   LDX #$0B08
03:8F4C   8  16   JSR $8F70         ; First $0B08.
03:8F4F   8  16   LDA $0B28
03:8F52   8  16   BEQ $03:8F5F
03:8F54   8  16   LDA $0B36
03:8F57   8  16   BEQ $03:8F5F
03:8F59   8  16   LDX #$0B28
03:8F5C   8  16   JSR $8F70         ; Then $0B28.
03:8F5F   8  16   LDA $0AE8
03:8F62   8  16   BEQ $03:8F6F
03:8F64   8  16   LDA $0AF6
03:8F67   8  16   BEQ $03:8F6F
03:8F69   8  16   LDX #$0AE8
03:8F6C   8  16   JSR $8F70         ; Finally $0AE8.
03:8F6F   8  16   RTS
```

### 03:8FE2

Fourth fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:8FE2   8  16   LDX #$09D8
03:8FE5   8  16   LDA $0E,X         ; Only +$0E is tested here.
03:8FE7   8  16   BEQ $03:8FEC
03:8FE9   8  16   JSR $8F70
03:8FEC   8  16   RTS
```

### 03:8F70

One 16-byte CX4 record from live fields, as used by the opening actor.

```asm
; Source    M   X   Instruction       Interpretation
03:8F70   8  16   LDA #$00
03:8F72   8  16   XBA
03:8F73   8  16   LDA $6620         ; Read the current count.
03:8F76   8  16   INC $6620         ; Increment the hardware-window byte before writing the record.
03:8F79   8  16   REP #$20
03:8F7B  16  16   AND #$00FF
03:8F7E  16  16   ASL A
03:8F7F  16  16   ASL A
03:8F80  16  16   ASL A
03:8F81  16  16   ASL A
03:8F82  16  16   TAY               ; Use 16 times the old count as the output displacement.
03:8F83  16  16   SEP #$20
03:8F85   8  16   LDA $11,X
03:8F87   8  16   AND #$C0
03:8F89   8  16   STA $6226,Y       ; Attribute bits seven and six.
03:8F8C   8  16   LDA $11,X
03:8F8E   8  16   AND #$3F
03:8F90   8  16   STA $6224,Y       ; The remaining six bits go to a different field.
03:8F93   8  16   LDA $18,X
03:8F95   8  16   STA $6225,Y       ; Copy +$18.
03:8F98   8  16   REP #$20
03:8F9A  16  16   LDA $05,X
03:8F9C  16  16   STA $6220,Y       ; Copy integer X and then integer Y.
03:8F9F  16  16   LDA $08,X
03:8FA1  16  16   STA $6222,Y
03:8FA4  16  16   PHX
03:8FA5  16  16   LDA $16,X
03:8FA7  16  16   AND #$00FF        ; Group byte only.
03:8FAA  16  16   STA $14
03:8FAC  16  16   ASL A
03:8FAD  16  16   CLC
03:8FAE  16  16   ADC $14
03:8FB0  16  16   TAX
03:8FB1  16  16   LDA $0D8000,X     ; Three times the group indexes a long pointer directory. Group three gives $0D:83DB.
03:8FB5  16  16   STA $1C
03:8FB7  16  16   LDA $0D8002,X
03:8FBB  16  16   STA $1E           ; Read the bank and one following byte. Only three bytes select the indirect address.
03:8FBD  16  16   PLX
03:8FBE  16  16   PHY
03:8FBF  16  16   LDA $17,X
03:8FC1  16  16   AND #$007F        ; Mask marker bit seven from the live selector.
03:8FC4  16  16   STA $14
03:8FC6  16  16   ASL A
03:8FC7  16  16   CLC
03:8FC8  16  16   ADC $14
03:8FCA  16  16   TAY
03:8FCB  16  16   LDA [$1C],Y       ; Three times that selector indexes a second long pointer. For group three and selector zero it is $0D:CAD8.
03:8FCD  16  16   STA $18
03:8FCF  16  16   INY
03:8FD0  16  16   LDA [$1C],Y
03:8FD2  16  16   STA $19
03:8FD4  16  16   PLY
03:8FD5  16  16   LDA $18
03:8FD7  16  16   STA $6227,Y       ; Overlapping word writes emit the three pointer bytes.
03:8FDA  16  16   LDA $19
03:8FDC  16  16   STA $6228,Y
03:8FDF  16  16   SEP #$20          ; Return M8/X16.
03:8FE1   8  16   RTS
```

### 03:8DF5

Optional copy after submission.

```asm
; Source    M   X   Instruction       Interpretation
03:8DF5   8  16   LDA $1F6A
03:8DF8   8  16   BEQ $03:8E0C      ; A zero flag skips the copy with X still 16 bits.
03:8DFA   8  16   PHB
03:8DFB   8  16   REP #$30
03:8DFD  16  16   LDX #$6000
03:8E00  16  16   LDY #$C040
03:8E03  16  16   LDA #$021F        ; MVN copies A + 1 bytes.
03:8E06  16  16   MVN $00,$7F       ; Copy 544 bytes from $00:6000..621F to $7F:C040..C25F.
03:8E09  16  16   SEP #$30          ; Only this path explicitly narrows both indexes before the optional command.
03:8E0B   8   8   PLB               ; Restore DBR after MVN.
```

### 03:8E0C

Command path following the copy.

```asm
; Source    M   X   Instruction       Interpretation
03:8E0C   8   8   LDA $1F6C
03:8E0F   8   8   BEQ $03:8E3C      ; If the command flag is zero, both incoming index widths reach the same cleanup.
03:8E11   8   8   STZ $1F6C         ; Clear the request before issuing it.
03:8E14   8   8   LDA $1F6D
03:8E17   8   8   STA $7F80         ; Each of the two argument bytes starts a zero-extended three-byte field.
03:8E1A   8   8   STZ $7F81
03:8E1D   8   8   STZ $7F82
03:8E20   8   8   LDA $1F6E
03:8E23   8   8   STA $7F83
03:8E26   8   8   STZ $7F84
03:8E29   8   8   STZ $7F85
03:8E2C   8   8   LDA #$0C
03:8E2E   8   8   LDX #$01          ; The immediate is a byte on this path because $03:8E09 ran.
03:8E30   8   8   LDY #$00
03:8E32   8   8   JSL $7E26A0       ; Command $0C, X=1, Y=0.
03:8E36   8   8   LDY #$A0
03:8E38   8   8   JSL $00872F       ; Request the follow-up using displacement $A0.
```

### 01:E3E0

Related flag producer.

```asm
; Source    M   X   Instruction       Interpretation
01:E3E0   8   8   LDA #$01
01:E3E2   8   8   STA $1F6A         ; Set the copy flag to one.
```

### 01:E3FE

Later in that producer.

```asm
; Source    M   X   Instruction       Interpretation
01:E3FE   8   8   STZ $1F6D
01:E401   8   8   STZ $1F6E
01:E404   8   8   INC $1F6C         ; Request the command after setting the copy flag.
01:E407   8   8   RTL
```

### 03:8E3C

Common count retirement.

```asm
; Source    M   X   Instruction       Interpretation
03:8E3C   8   8   REP #$30          ; Normalize both widths from either incoming state.
03:8E3E  16  16   LDA $E4
03:8E40  16  16   STA $E2           ; Snapshot the word at $E4 before clearing.
03:8E42  16  16   STZ $E4
03:8E44  16  16   STZ $E7           ; Clear $E7..ED with overlapping word stores. Leave $E6 untouched.
03:8E46  16  16   STZ $E9
03:8E48  16  16   STZ $EB
03:8E4A  16  16   STZ $EC
03:8E4C  16  16   SEP #$30
03:8E4E   8   8   PLP               ; Restore entry P, including C, V, N, Z and widths.
```

### 03:8E4F

Long return.

```asm
; Source    M   X   Instruction       Interpretation
03:8E4F   8   8   RTL               ; The $00:DD55 path resumes at the original JSL caller. B:A holds the word copied to $E2. Index contents are not preserved.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-07.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hanging-rock.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`

## Open questions

- Regression. Capture the first and subsequent selector writes, then vary the fixed-slot active and range bytes between six occupied queues. Probe one live group-three pointer with bit seven set. Verify the two optional flags together, the 544-byte bounds and the retired counters. A fixed fixture for $6620 verifies request order only, without simulating the hardware increment.
- The immediate sizes at $03:8E2E require X8. The shown producer sets $1F6A before incrementing $1F6C. An isolated nonzero $1F6C with $1F6A zero would bypass SEP and misalign the later decode. Verify the flag invariant on live paths. No such failure has been observed.
- BaseEngine.UpdateSpriteLayer appends to a managed list and UpdateSpritePriority can reorder it. Those operations alone do not reproduce the specific fixed-slot insertions, the two different activity checks or the point when coordinates are sampled. Compare render ordering and live attributes before inferring a visual mismatch.
