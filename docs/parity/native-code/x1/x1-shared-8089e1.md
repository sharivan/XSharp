# X1 — Inline VRAM queue, selector flags and packet lengths

X1 USA v1.0, $80:89E1 at headerless file offset $0009E1. The producer expands a compact stream into the $0600 queue using byte indexes. The low seven selector bits choose a pointer. Bit seven keeps the packet headers but substitutes zero words for the source cells. The caller at $80:925E appends 16 bytes followed immediately by 74, before the distinct $0500 transfer work. The stage selector at $80:C26D uses the same service for ten rows occupying 240 bytes. X2 and X3 move the directory and the queue cursor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Number of remaining cells in the current packet. | `80:89FB`, `80:8A2D`, `80:8A3C` |
| Low WRAM | $0001 | 1 | Common high byte, ignored by the zero-fill path. | `80:8A04`, `80:8A27` |
| Low WRAM | $0002 | 1 | Raw selector including bit seven. | `80:89E3`, `80:8A1C` |
| Low WRAM | $0010 | 2 | DBR-relative list pointer, read with byte Y. | `80:89EC`, `80:89F1`, `80:89F7` |
| Low WRAM | $00A4 | 1 | End of the published inline queue, modulo 256. Zero means empty even after producer wrap. | `80:89F3`, `80:8A42`, `80:83BF`, `80:83C3` |
| Low WRAM | $0600 | 256 | Per packet, mode byte, VRAM word, payload byte count, then that many inline bytes. No banked source pointer in this format. | `80:89FE`, `80:8A09`, `80:8A0F`, `80:8A16`, `80:8A22`, `80:8A29`, `80:8A33`, `80:8A38` |
| Low WRAM | $003C | 1 | Three-choice cursor for the caller at $80:929B. | `80:9277`, `80:9284`, `80:928D`, `80:9296` |
| Source packet at ($10),Y | +$00 | 1 | Zero terminates. Otherwise count n, followed by the common attribute, a word address and n low bytes. Next count is n + 4 bytes later. | `80:89F7`, `80:8A02`, `80:8A0D`, `80:8A14`, `80:8A20` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:925F` | `E1 89` | `80` | `80:89E1` | `80:925E` | First append. |
| `80:9264` | `E1 89` | `80` | `80:89E1` | `80:9263` | Second append. |
| `80:929C` | `E1 89` | `80` | `80:89E1` | `80:929B` | Refresh by choice. |
| `80:C26E` | `E1 89` | `80` | `80:89E1` | `80:C26D` | Clear the stage information panel. |
| `86:910B` | `F5 91` | `86` | `86:91F5` | `80:89E9` | Selector $00. 4 packets, zero at +$24, appends 56 bytes. |
| `86:910D` | `F5 91` | `86` | `86:91F5` | `80:89E9` | Selector $01. 4 packets, zero at +$24, appends 56 bytes. |
| `86:910F` | `1A 92` | `86` | `86:921A` | `80:89E9` | Selector $02. 1 packets, zero at +$0E, appends 24 bytes. |
| `86:9111` | `29 92` | `86` | `86:9229` | `80:89E9` | Selector $03. 1 packets, zero at +$0F, appends 26 bytes. |
| `86:9113` | `39 92` | `86` | `86:9239` | `80:89E9` | Selector $04. 2 packets, zero at +$0C, appends 16 bytes. |
| `86:9115` | `46 92` | `86` | `86:9246` | `80:89E9` | Selector $05. 3 packets, zero at +$30, appends 84 bytes. |
| `86:9117` | `77 92` | `86` | `86:9277` | `80:89E9` | Selector $06. 5 packets, zero at +$55, appends 150 bytes. |
| `86:9119` | `CD 92` | `86` | `86:92CD` | `80:89E9` | Selector $07. 0 packets, zero at +$00, appends 0 bytes. |
| `86:911B` | `CE 92` | `86` | `86:92CE` | `80:89E9` | Selector $08. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:911D` | `DB 92` | `86` | `86:92DB` | `80:89E9` | Selector $09. 1 packets, zero at +$14, appends 36 bytes. |
| `86:911F` | `F0 92` | `86` | `86:92F0` | `80:89E9` | Selector $0A. 4 packets, zero at +$37, appends 94 bytes. |
| `86:9121` | `1D 93` | `86` | `86:931D` | `80:89E9` | Selector $0B. 1 packets, zero at +$0A, appends 16 bytes. |
| `86:9123` | `28 93` | `86` | `86:9328` | `80:89E9` | Selector $0C. 1 packets, zero at +$0A, appends 16 bytes. |
| `86:9125` | `33 93` | `86` | `86:9333` | `80:89E9` | Selector $0D. 1 packets, zero at +$0A, appends 16 bytes. |
| `86:9127` | `3E 93` | `86` | `86:933E` | `80:89E9` | Selector $0E. 1 packets, zero at +$0A, appends 16 bytes. |
| `86:912B` | `49 93` | `86` | `86:9349` | `80:89E9` | Selector $10. 3 packets, zero at +$2B, appends 74 bytes. |
| `86:912D` | `75 93` | `86` | `86:9375` | `80:89E9` | Selector $11. 3 packets, zero at +$2B, appends 74 bytes. |
| `86:912F` | `A1 93` | `86` | `86:93A1` | `80:89E9` | Selector $12. 3 packets, zero at +$2B, appends 74 bytes. |
| `86:9131` | `CD 93` | `86` | `86:93CD` | `80:89E9` | Selector $13. 4 packets, zero at +$48, appends 128 bytes. |
| `86:9133` | `16 94` | `86` | `86:9416` | `80:89E9` | Selector $14. 4 packets, zero at +$4A, appends 132 bytes. |
| `86:9135` | `61 94` | `86` | `86:9461` | `80:89E9` | Selector $15. 5 packets, zero at +$7F, appends 234 bytes. |
| `86:9137` | `E1 94` | `86` | `86:94E1` | `80:89E9` | Selector $16. 5 packets, zero at +$85, appends 246 bytes. |
| `86:9139` | `67 95` | `86` | `86:9567` | `80:89E9` | Selector $17. 0 packets, zero at +$00, appends 0 bytes. |
| `86:913B` | `67 95` | `86` | `86:9567` | `80:89E9` | Selector $18. 0 packets, zero at +$00, appends 0 bytes. |
| `86:913D` | `67 95` | `86` | `86:9567` | `80:89E9` | Selector $19. 0 packets, zero at +$00, appends 0 bytes. |
| `86:913F` | `67 95` | `86` | `86:9567` | `80:89E9` | Selector $1A. 0 packets, zero at +$00, appends 0 bytes. |
| `86:9141` | `67 95` | `86` | `86:9567` | `80:89E9` | Selector $1B. 0 packets, zero at +$00, appends 0 bytes. |
| `86:9143` | `68 95` | `86` | `86:9568` | `80:89E9` | Selector $1C. 2 packets, zero at +$1D, appends 50 bytes. |
| `86:9145` | `86 95` | `86` | `86:9586` | `80:89E9` | Selector $1D. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9147` | `8F 95` | `86` | `86:958F` | `80:89E9` | Selector $1E. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9149` | `98 95` | `86` | `86:9598` | `80:89E9` | Selector $1F. 1 packets, zero at +$08, appends 12 bytes. |
| `86:914B` | `A1 95` | `86` | `86:95A1` | `80:89E9` | Selector $20. 1 packets, zero at +$08, appends 12 bytes. |
| `86:914D` | `AA 95` | `86` | `86:95AA` | `80:89E9` | Selector $21. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:914F` | `B7 95` | `86` | `86:95B7` | `80:89E9` | Selector $22. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:9151` | `C4 95` | `86` | `86:95C4` | `80:89E9` | Selector $23. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:9153` | `D1 95` | `86` | `86:95D1` | `80:89E9` | Selector $24. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:9155` | `DE 95` | `86` | `86:95DE` | `80:89E9` | Selector $25. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9157` | `E7 95` | `86` | `86:95E7` | `80:89E9` | Selector $26. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9159` | `F0 95` | `86` | `86:95F0` | `80:89E9` | Selector $27. 1 packets, zero at +$08, appends 12 bytes. |
| `86:915B` | `F9 95` | `86` | `86:95F9` | `80:89E9` | Selector $28. 1 packets, zero at +$08, appends 12 bytes. |
| `86:915D` | `02 96` | `86` | `86:9602` | `80:89E9` | Selector $29. 1 packets, zero at +$07, appends 10 bytes. |
| `86:915F` | `0A 96` | `86` | `86:960A` | `80:89E9` | Selector $2A. 1 packets, zero at +$07, appends 10 bytes. |
| `86:9161` | `12 96` | `86` | `86:9612` | `80:89E9` | Selector $2B. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9163` | `1B 96` | `86` | `86:961B` | `80:89E9` | Selector $2C. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9165` | `24 96` | `86` | `86:9624` | `80:89E9` | Selector $2D. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9167` | `2D 96` | `86` | `86:962D` | `80:89E9` | Selector $2E. 1 packets, zero at +$08, appends 12 bytes. |
| `86:9169` | `36 96` | `86` | `86:9636` | `80:89E9` | Selector $2F. 2 packets, zero at +$2C, appends 80 bytes. |
| `86:916B` | `36 96` | `86` | `86:9636` | `80:89E9` | Selector $30. 2 packets, zero at +$2C, appends 80 bytes. |
| `86:916D` | `63 96` | `86` | `86:9663` | `80:89E9` | Selector $31. 4 packets, zero at +$28, appends 64 bytes. |
| `86:916F` | `8C 96` | `86` | `86:968C` | `80:89E9` | Selector $32. 5 packets, zero at +$19, appends 30 bytes. |
| `86:9171` | `A6 96` | `86` | `86:96A6` | `80:89E9` | Selector $33. 5 packets, zero at +$19, appends 30 bytes. |
| `86:9173` | `C0 96` | `86` | `86:96C0` | `80:89E9` | Selector $34. 2 packets, zero at +$13, appends 30 bytes. |
| `86:9175` | `D4 96` | `86` | `86:96D4` | `80:89E9` | Selector $35. 1 packets, zero at +$07, appends 10 bytes. |
| `86:9177` | `DC 96` | `86` | `86:96DC` | `80:89E9` | Selector $36. 10 packets, zero at +$8C, appends 240 bytes. |
| `86:9179` | `69 97` | `86` | `86:9769` | `80:89E9` | Selector $37. 2 packets, zero at +$24, appends 64 bytes. |
| `86:917B` | `69 97` | `86` | `86:9769` | `80:89E9` | Selector $38. 2 packets, zero at +$24, appends 64 bytes. |
| `86:917D` | `8E 97` | `86` | `86:978E` | `80:89E9` | Selector $39. 2 packets, zero at +$26, appends 68 bytes. |
| `86:917F` | `B5 97` | `86` | `86:97B5` | `80:89E9` | Selector $3A. 2 packets, zero at +$2A, appends 76 bytes. |
| `86:9181` | `E0 97` | `86` | `86:97E0` | `80:89E9` | Selector $3B. 2 packets, zero at +$22, appends 60 bytes. |
| `86:9183` | `03 98` | `86` | `86:9803` | `80:89E9` | Selector $3C. 2 packets, zero at +$1E, appends 52 bytes. |
| `86:9185` | `22 98` | `86` | `86:9822` | `80:89E9` | Selector $3D. 2 packets, zero at +$24, appends 64 bytes. |
| `86:9187` | `47 98` | `86` | `86:9847` | `80:89E9` | Selector $3E. 2 packets, zero at +$26, appends 68 bytes. |
| `86:9189` | `6E 98` | `86` | `86:986E` | `80:89E9` | Selector $3F. 2 packets, zero at +$22, appends 60 bytes. |
| `86:918B` | `91 98` | `86` | `86:9891` | `80:89E9` | Selector $40. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:918D` | `9E 98` | `86` | `86:989E` | `80:89E9` | Selector $41. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:918F` | `AB 98` | `86` | `86:98AB` | `80:89E9` | Selector $42. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:9191` | `B8 98` | `86` | `86:98B8` | `80:89E9` | Selector $43. 1 packets, zero at +$0C, appends 20 bytes. |
| `86:9129` | `C5 98` | `86` | `86:98C5` | `80:89E9` | Selector $0F points into the next directory. Excluded from the bounded stream set. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:8875` | `030875` | `80:9290` | 3 | 1 | 1 | 3 | One low Y byte per choice. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:925C

The second caller of x1-shared-80935d. D zero, DBR $86 and byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:925C   8   8   LDA #$04
80:925E   8   8   JSR $89E1         ; Selector four creates two eight-byte packets.
80:9261   8   8   LDA #$10
80:9263   8   8   JSR $89E1         ; Selector $10 immediately adds three packets of 26, 22 and 26 bytes.
80:9266   8   8   JSR $935D         ; The later resource sequence has its own cursor and scheduler waits.
```

### 80:9271

Repeat visit. Previous choice.

```asm
; Source    M   X   Instruction       Interpretation
80:9271   8   8   LDA $AC
80:9273   8   8   BIT #$08          ; Mask eight has priority over $24.
80:9275   8   8   BEQ $80:9280
80:9277   8   8   LDA $3C
80:9279   8   8   DEC A
80:927A   8   8   BPL $80:928D      ; Wrap below zero to choice two.
80:927C   8   8   LDA #$02
80:927E   8   8   BRA $80:928D
```

### 80:9280

Next choice and the common low Y byte update.

```asm
; Source    M   X   Instruction       Interpretation
80:9280   8   8   BIT #$24
80:9282   8   8   BEQ $80:92A2      ; Skip if neither direction applies.
80:9284   8   8   LDA $3C
80:9286   8   8   INC A
80:9287   8   8   CMP #$03
80:9289   8   8   BNE $80:928D      ; Wrap at three.
80:928B   8   8   LDA #$00
80:928D   8   8   STA $3C           ; Save the new choice.
80:928F   8   8   TAX
80:9290   8   8   LDA $8875,X
80:9293   8   8   STA $0BB0         ; Update the low player Y byte.
80:9296   8   8   LDA $3C
80:9298   8   8   CLC
80:9299   8   8   ADC #$10
80:929B   8   8   JSR $89E1         ; Selectors $10, $11 and $12 have equal packet lengths.
80:929E   8   8   LDA #$F0
80:92A0   8   8   STA $3B           ; Repeat state $F0.
```

### 80:C266

Stage-selection caller with D initially $1E48. Full dispatch in x1-shared-80c262.

```asm
; Source    M   X   Instruction       Interpretation
80:C266   8   8   PHD
80:C267   8   8   PEA $0000
80:C26A   8   8   PLD               ; Switch to page zero before using scratch.
80:C26B   8   8   LDA #$36
80:C26D   8   8   JSR $89E1         ; Selector $36 writes ten 24-byte packets.
80:C270   8   8   PLD
80:C271   8   8   STZ $18           ; Clear the local request after restoring D.
80:C273   8   8   RTS
```

### 80:89E1

A low is the selector. D zero and DBR $86 are required for the observed streams. SEP truncates X and Y. No incoming arithmetic flag selects a path.

```asm
; Source    M   X   Instruction       Interpretation
80:89E1   8   8   SEP #$30          ; Use byte operations even if called wide.
80:89E3   8   8   STA $02           ; Keep the unmasked selector for each packet.
80:89E5   8   8   AND #$7F
80:89E7   8   8   ASL A             ; Double only bits zero through six.
80:89E8   8   8   TAY
80:89E9   8   8   LDA $910B,Y       ; Read the pointer low byte.
80:89EC   8   8   STA $10
80:89EE   8   8   LDA $910C,Y       ; Read its high byte. The list remains in DBR.
80:89F1   8   8   STA $11
80:89F3   8   8   LDX $A4           ; Resume at the global end offset.
80:89F5   8   8   LDY #$00          ; Y indexes bytes relative to this list.
```

### 80:89F7

One packet header. The count is a cell count in the source and twice that in the queue.

```asm
; Source    M   X   Instruction       Interpretation
80:89F7   8   8   LDA ($10),Y
80:89F9   8   8   BEQ $80:8A42      ; A zero count ends the whole stream.
80:89FB   8   8   STA $00           ; Save the unscaled repetition count.
80:89FD   8   8   ASL A
80:89FE   8   8   STA $0603,X       ; Write the doubled byte length at offset three before advancing X.
80:8A01   8   8   INY
80:8A02   8   8   LDA ($10),Y
80:8A04   8   8   STA $01           ; Common high byte for every output word.
80:8A06   8   8   INY
80:8A07   8   8   LDA #$80
80:8A09   8   8   STA $0600,X       ; VMAIN = $80.
80:8A0C   8   8   INX
80:8A0D   8   8   LDA ($10),Y
80:8A0F   8   8   STA $0600,X       ; VRAM word address, low byte.
80:8A12   8   8   INY
80:8A13   8   8   INX
80:8A14   8   8   LDA ($10),Y
80:8A16   8   8   STA $0600,X       ; VRAM word address, high byte.
80:8A19   8   8   INY
80:8A1A   8   8   INX
80:8A1B   8   8   INX               ; Step over the length already written.
80:8A1C   8   8   LDA $02
80:8A1E   8   8   BMI $80:8A33      ; Use the sign of the original selector.
```

### 80:8A20

Nonnegative selector.

```asm
; Source    M   X   Instruction       Interpretation
80:8A20   8   8   LDA ($10),Y
80:8A22   8   8   STA $0600,X       ; One low byte from the source.
80:8A25   8   8   INY
80:8A26   8   8   INX
80:8A27   8   8   LDA $01
80:8A29   8   8   STA $0600,X       ; One high byte from the header.
80:8A2C   8   8   INX
80:8A2D   8   8   DEC $00
80:8A2F   8   8   BNE $80:8A20      ; Spend one cell.
80:8A31   8   8   BRA $80:89F7      ; Read another source count with no publication between packets.
```

### 80:8A33

Negative selector.

```asm
; Source    M   X   Instruction       Interpretation
80:8A33   8   8   STZ $0600,X       ; Clear the cell low byte.
80:8A36   8   8   INY               ; Advance past the unused source byte.
80:8A37   8   8   INX
80:8A38   8   8   STZ $0600,X       ; Clear the high byte too.
80:8A3B   8   8   INX
80:8A3C   8   8   DEC $00
80:8A3E   8   8   BNE $80:8A33
80:8A40   8   8   BRA $80:89F7      ; Continue at the same source boundary as the ordinary path.
```

### 80:8A42

Completion.

```asm
; Source    M   X   Instruction       Interpretation
80:8A42   8   8   STX $A4           ; Publish the byte end, including on an immediately empty stream.
80:8A44   8   8   RTS               ; M8/X8. A low = 0, X = new end and Y = offset of the terminator. Z set and N clear. C comes from the last length shift or the masked selector shift. V, D and DBR are unchanged.
```

### 80:83B3

Final consumer checks in x1-service-8082c8. D zero, DBR $80 and M8/X8 in the interrupt context.

```asm
; Source    M   X   Instruction       Interpretation
80:83B3   8   8   LDA #$01
80:83B5   8   8   STA $420B         ; Start channel zero with X already advanced past the four-byte header.
80:83B8   8   8   TXA
80:83B9   8   8   ADC $05FF,X       ; Add the inline data length to the payload offset.
80:83BC   8   8   BCS $80:83BC      ; Carry branches to the branch itself. The producer has no matching capacity check.
80:83BE   8   8   TAX
80:83BF   8   8   CPX $A4           ; An ordered end keeps carry clear for the next packet.
80:83C1   8   8   BNE $80:8389
80:83C3   8   8   STZ $A4           ; Only a completed drain clears the end.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80935d.md`
- `docs/parity/native-code/x1/x1-shared-808be4.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. Use the two adjacent appends starting at zero, then drain once. Five starts are expected and $A4 returns to zero. With bit seven inverted the source cursor and packet lengths must match while every data word becomes zero. A synthetic start of $F0 with selector four wraps to an apparently empty queue.
- Across indices $00..$43, 67 entries have bounded streams at $86:91F5..98C4, including six immediate terminators. The 60 distinct starts contain 121 distinct packet headers. Index $0F and all observed words $44..$74 point to $86:98C5, the following directory. No validated caller requires those as inline data. The code itself does not reject them.
- X2 $00:8669 and X3 $00:8691 differ from these 100 instruction bytes only at the directory operands and the cursor. They use $06:8C6F and $06:8D9A respectively and $A5 in both games. Equal code structure does not imply matching selector contents.
- X1PauseMenuRaster.Put updates a local VRAM array immediately. X1PasswordScreen.Advance models display timing with its own counters. Neither operation models a pending inline byte end and the later interrupt drain. Compare memory before and after that drain when testing a managed menu transition.
- Measure live queue occupancy and interrupt timing for each caller. A static directory word or a synthetic wrap does not establish a reachable menu choice or an observed overflow.
