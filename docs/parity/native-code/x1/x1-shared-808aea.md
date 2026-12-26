# X1 — Seven-byte transfer parser and the exact bank-end exception

X1 USA v1.0, $80:8AEA at headerless file offset $000AEA. An even byte count in A, a stream offset in Y and a cleared carry enter this helper. A transfer ending exactly at $10000 remains one command. Only a nonzero overrun returns carry set. The caller can then append a second descriptor starting at $8000 in the next bank, with its VRAM word destination advanced by the rounded-up first half in words. Both the queued path and a separate immediate path use this arithmetic.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | First byte count. Initially the complete count. | `80:8AEA`, `80:8B01`, `80:8B0E`, `80:8A9E`, `80:8B45` |
| Low WRAM | $0002 | 2 | Second byte count, valid only on a carry-set return. | `80:8B07`, `80:8AC2`, `80:8B64` |
| Low WRAM | $0010 | 2 | Base stream pointer in the current data bank. | `80:8A8C`, `80:8A94`, `80:8AEE`, `80:8B21` |
| Low WRAM | $0014 | 2 | First VRAM destination word. | `80:8AF0`, `80:8B11`, `80:8AA3`, `80:8B4A` |
| Low WRAM | $0018 | 3 | First source address. Low word then bank. | `80:8AF6`, `80:8AFC`, `80:8AAA`, `80:8AB1` |
| Low WRAM | $001B | 1 | Incidental high byte of the bank load. It is the next count low byte in normal records. | `80:8AFA`, `80:8AFC` |
| Low WRAM | $001C | 2 | Second destination if split. | `80:8B13`, `80:8AC7`, `80:8B69` |
| Low WRAM | $00A3 | 1 | Published end of the $0500 descriptor queue. A zero end suppresses the consumer. | `80:8A90`, `80:8AE7` |
| Low WRAM | $0500 | 256 | Mode at +0, word destination at +1, byte count at +3 and long source at +5. Each split consumes two slots. | `80:8AA0`, `80:8AA5`, `80:8AAA`, `80:8AB1`, `80:8AB6`, `80:8AC4`, `80:8AC9`, `80:8ACF`, `80:8AD7` |
| Low WRAM | $00C3 | 1 | Immediate path guard. Its meaning and live precondition remain open. | `80:8B19`, `80:8B1C` |
| Stream at ($10),Y | +$00 | 7 | Even count word, VRAM word then long source. An odd first byte instead terminates the list despite the word read. | `80:8A94`, `80:8A96`, `80:8AEE`, `80:8AF4`, `80:8AFA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8A83` | `87 8A` | `80` | `80:8A87` | `80:8A82` | Short producer. |
| `80:8A9C` | `EA 8A` | `80` | `80:8AEA` | `80:8A9B` | Queued parser call. |
| `80:8B43` | `EA 8A` | `80` | `80:8AEA` | `80:8B42` | Immediate parser call. |
| `86:98C5` | `65 99` | `86` | `86:9965` | `80:8A89` | Offset $00. 1 records, first odd count at +$07. |
| `86:98C7` | `6D 99` | `86` | `86:996D` | `80:8A89` | Offset $02. 0 records, first odd count at +$00. |
| `86:98C9` | `6E 99` | `86` | `86:996E` | `80:8A89` | Offset $04. 2 records, first odd count at +$0E. |
| `86:98CB` | `7E 99` | `86` | `86:997E` | `80:8A89` | Offset $06. 1 records, first odd count at +$07. |
| `86:98CD` | `86 99` | `86` | `86:9986` | `80:8A89` | Offset $08. 0 records, first odd count at +$00. |
| `86:98CF` | `87 99` | `86` | `86:9987` | `80:8A89` | Offset $0A. 1 records, first odd count at +$07. |
| `86:98D1` | `7D 99` | `86` | `86:997D` | `80:8A89` | Offset $0C. 0 records, first odd count at +$00. |
| `86:98D3` | `8F 99` | `86` | `86:998F` | `80:8A89` | Offset $0E. 1 records, first odd count at +$07. |
| `86:98D5` | `97 99` | `86` | `86:9997` | `80:8A89` | Offset $10. 1 records, first odd count at +$07. |
| `86:98D7` | `9F 99` | `86` | `86:999F` | `80:8A89` | Offset $12. 1 records, first odd count at +$07. |
| `86:98D9` | `A7 99` | `86` | `86:99A7` | `80:8A89` | Offset $14. 1 records, first odd count at +$07. |
| `86:98DB` | `AF 99` | `86` | `86:99AF` | `80:8A89` | Offset $16. 2 records, first odd count at +$0E. |
| `86:98DD` | `BE 99` | `86` | `86:99BE` | `80:8A89` | Offset $18. 1 records, first odd count at +$07. |
| `86:98DF` | `C6 99` | `86` | `86:99C6` | `80:8A89` | Offset $1A. 0 records, first odd count at +$00. |
| `86:98E1` | `C8 99` | `86` | `86:99C8` | `80:8A89` | Offset $1C. 0 records, first odd count at +$00. |
| `86:98E3` | `C7 99` | `86` | `86:99C7` | `80:8A89` | Offset $1E. 0 records, first odd count at +$00. |
| `86:98E5` | `C9 99` | `86` | `86:99C9` | `80:8A89` | Offset $20. 1 records, first odd count at +$07. |
| `86:98E7` | `D1 99` | `86` | `86:99D1` | `80:8A89` | Offset $22. 0 records, first odd count at +$00. |
| `86:98E9` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $24. 2 records, first odd count at +$0E. |
| `86:98EB` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $26. 2 records, first odd count at +$0E. |
| `86:98ED` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $28. 2 records, first odd count at +$0E. |
| `86:98EF` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $2A. 2 records, first odd count at +$0E. |
| `86:98F1` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $2C. 2 records, first odd count at +$0E. |
| `86:98F3` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $2E. 2 records, first odd count at +$0E. |
| `86:98F5` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $30. 2 records, first odd count at +$0E. |
| `86:98F7` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $32. 2 records, first odd count at +$0E. |
| `86:98F9` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $34. 2 records, first odd count at +$0E. |
| `86:98FB` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $36. 2 records, first odd count at +$0E. |
| `86:98FD` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $38. 2 records, first odd count at +$0E. |
| `86:98FF` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $3A. 2 records, first odd count at +$0E. |
| `86:9901` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $3C. 2 records, first odd count at +$0E. |
| `86:9903` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $3E. 2 records, first odd count at +$0E. |
| `86:9905` | `D2 99` | `86` | `86:99D2` | `80:8A89` | Offset $40. 2 records, first odd count at +$0E. |
| `86:9907` | `E1 99` | `86` | `86:99E1` | `80:8A89` | Offset $42. 2 records, first odd count at +$0E. |
| `86:9909` | `F0 99` | `86` | `86:99F0` | `80:8A89` | Offset $44. 2 records, first odd count at +$0E. |
| `86:990B` | `FF 99` | `86` | `86:99FF` | `80:8A89` | Offset $46. 6 records, first odd count at +$2A. |
| `86:990D` | `2A 9A` | `86` | `86:9A2A` | `80:8A89` | Offset $48. 2 records, first odd count at +$0E. |
| `86:990F` | `39 9A` | `86` | `86:9A39` | `80:8A89` | Offset $4A. 2 records, first odd count at +$0E. |
| `86:9911` | `48 9A` | `86` | `86:9A48` | `80:8A89` | Offset $4C. 4 records, first odd count at +$1C. |
| `86:9913` | `65 9A` | `86` | `86:9A65` | `80:8A89` | Offset $4E. 4 records, first odd count at +$1C. |
| `86:9915` | `82 9A` | `86` | `86:9A82` | `80:8A89` | Offset $50. 0 records, first odd count at +$00. |
| `86:9917` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $52. 1 records, first odd count at +$07. |
| `86:9919` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $54. 1 records, first odd count at +$07. |
| `86:991B` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $56. 1 records, first odd count at +$07. |
| `86:991D` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $58. 1 records, first odd count at +$07. |
| `86:991F` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $5A. 1 records, first odd count at +$07. |
| `86:9921` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $5C. 1 records, first odd count at +$07. |
| `86:9923` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $5E. 1 records, first odd count at +$07. |
| `86:9925` | `83 9A` | `86` | `86:9A83` | `80:8A89` | Offset $60. 1 records, first odd count at +$07. |
| `86:9927` | `8B 9A` | `86` | `86:9A8B` | `80:8A89` | Offset $62. 1 records, first odd count at +$07. |
| `86:9929` | `93 9A` | `86` | `86:9A93` | `80:8A89` | Offset $64. 1 records, first odd count at +$07. |
| `86:992B` | `9B 9A` | `86` | `86:9A9B` | `80:8A89` | Offset $66. 1 records, first odd count at +$07. |
| `86:992D` | `A3 9A` | `86` | `86:9AA3` | `80:8A89` | Offset $68. 1 records, first odd count at +$07. |
| `86:992F` | `AB 9A` | `86` | `86:9AAB` | `80:8A89` | Offset $6A. 1 records, first odd count at +$07. |
| `86:9931` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $6C. 0 records, first odd count at +$00. |
| `86:9933` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $6E. 0 records, first odd count at +$00. |
| `86:9935` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $70. 0 records, first odd count at +$00. |
| `86:9937` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $72. 0 records, first odd count at +$00. |
| `86:9939` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $74. 0 records, first odd count at +$00. |
| `86:993B` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $76. 0 records, first odd count at +$00. |
| `86:993D` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $78. 0 records, first odd count at +$00. |
| `86:993F` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $7A. 0 records, first odd count at +$00. |
| `86:9941` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $7C. 0 records, first odd count at +$00. |
| `86:9943` | `B3 9A` | `86` | `86:9AB3` | `80:8A89` | Offset $7E. 0 records, first odd count at +$00. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8A7B

Long-call entry in x1-pool-f336-12. The byte index width matters for the immediate operands in the reader.

```asm
; Source    M   X   Instruction       Interpretation
80:8A7B   8   8   REP #$20
80:8A7D  16   8   PHD               ; Save the caller's direct page.
80:8A7E  16   8   LDA #$0000
80:8A81  16   8   TCD               ; Install D zero.
80:8A82  16   8   JSR $8A87         ; Use Y as a byte offset, without doubling.
80:8A85  16   8   PLD               ; Restore D. The short entry has already forced M8/X8.
80:8A86  16   8   RTL
```

### 80:8A87

Queued reader. D zero, DBR $86, X8, binary arithmetic. The prior x1-shared-80935d review stops at the call.

```asm
; Source    M   X   Instruction       Interpretation
80:8A87   8   8   REP #$20
80:8A89  16   8   LDA $98C5,Y       ; Load the stream pointer from the directory with a word read.
80:8A8C  16   8   STA $10
80:8A8E  16   8   LDY #$00          ; Reset Y to byte zero of this stream.
80:8A90  16   8   LDX $A3           ; Start X at the published descriptor end.
80:8A92  16   8   REP #$21          ; Force word A and clear carry before every count.
80:8A94  16   8   LDA ($10),Y
80:8A96  16   8   BIT #$0001        ; Only bit zero of the low byte matters. BIT immediate preserves carry.
80:8A99  16   8   BNE $80:8AE5      ; An odd marker exits without an allocation.
80:8A9B  16   8   JSR $8AEA         ; Even count in A with Y still pointing at the count.
```

### 80:8A9E

First descriptor, irrespective of carry.

```asm
; Source    M   X   Instruction       Interpretation
80:8A9E  16   8   LDA $00
80:8AA0  16   8   STA $0503,X       ; Byte count of first span.
80:8AA3  16   8   LDA $14
80:8AA5  16   8   STA $0501,X       ; Destination is a VRAM word address.
80:8AA8  16   8   LDA $18
80:8AAA  16   8   STA $0505,X       ; Source low word.
80:8AAD  16   8   SEP #$20
80:8AAF   8   8   LDA $1A
80:8AB1   8   8   STA $0507,X       ; Read just the source bank byte.
80:8AB4   8   8   LDA #$80
80:8AB6   8   8   STA $0500,X       ; VMAIN $80. No instruction since the helper changed carry.
80:8AB9   8   8   BCC $80:8ADF      ; Carry clear skips the second descriptor.
```

### 80:8ABB

Split continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:8ABB   8   8   CLC
80:8ABC   8   8   TXA
80:8ABD   8   8   ADC #$08          ; Advance X by eight. There is no carry check at this increment.
80:8ABF   8   8   TAX
80:8AC0   8   8   REP #$21          ; Clear carry, including on cursor wrap.
80:8AC2  16   8   LDA $02
80:8AC4  16   8   STA $0503,X       ; Remaining count.
80:8AC7  16   8   LDA $1C
80:8AC9  16   8   STA $0501,X       ; Destination following the first span.
80:8ACC  16   8   LDA #$8000
80:8ACF  16   8   STA $0505,X       ; Always restart at $8000.
80:8AD2  16   8   SEP #$20
80:8AD4   8   8   LDA $1A
80:8AD6   8   8   INC A             ; Advance the bank modulo 256 without changing carry.
80:8AD7   8   8   STA $0507,X
80:8ADA   8   8   LDA #$80
80:8ADC   8   8   STA $0500,X       ; Same increment mode.
```

### 80:8ADF

Common end.

```asm
; Source    M   X   Instruction       Interpretation
80:8ADF   8   8   TXA
80:8AE0   8   8   ADC #$08          ; Add eight to the last descriptor start.
80:8AE2   8   8   TAX
80:8AE3   8   8   BCC $80:8A92      ; Continue unless this addition wrapped.
80:8AE5   8   8   SEP #$30
80:8AE7   8   8   STX $A3           ; Publish X on either an odd marker or wrap.
80:8AE9   8   8   RTS               ; M8/X8. C is clear for marker termination, set for final cursor wrap.
```

### 80:8AEA

Shared parser. File offset $000AEA. M16/X8, D zero, DBR $86 and decimal clear. It relies on C = 0 from the reader. No status save.

```asm
; Source    M   X   Instruction       Interpretation
80:8AEA  16   8   STA $00           ; Save the initial byte count.
80:8AEC  16   8   INY
80:8AED  16   8   INY
80:8AEE  16   8   LDA ($10),Y       ; Word at Y + 2, little endian.
80:8AF0  16   8   STA $14
80:8AF2  16   8   INY
80:8AF3  16   8   INY
80:8AF4  16   8   LDA ($10),Y       ; Source low word at Y + 4.
80:8AF6  16   8   STA $18
80:8AF8  16   8   INY
80:8AF9  16   8   INY
80:8AFA  16   8   LDA ($10),Y       ; The final word load at Y + 6 reads the bank and the following stream byte.
80:8AFC  16   8   STA $1A           ; Both bytes are stored. Only $1A is later used as a bank.
80:8AFE  16   8   INY               ; Y now points to the next count, seven bytes beyond the original one.
80:8AFF  16   8   LDA $18
80:8B01  16   8   ADC $00           ; Add the count to the source low word. There is no internal CLC.
80:8B03  16   8   BCC $80:8B17      ; No bank carry means no split.
80:8B05  16   8   BEQ $80:8B17      ; A zero low result also means no split, even on carry.
80:8B07  16   8   STA $02           ; Save the overrun as the second count.
80:8B09  16   8   EOR #$FFFF
80:8B0C  16   8   ADC $00           ; With carry still set, complement plus original count plus one yields $10000 minus the source low word.
80:8B0E  16   8   STA $00           ; Replace the first count.
80:8B10  16   8   LSR A             ; Divide by two. The low bit becomes carry.
80:8B11  16   8   ADC $14           ; Add to destination including that carry. Odd first lengths round up in words.
80:8B13  16   8   STA $1C           ; Store the low 16 bits, also returned in A.
80:8B15  16   8   SEC               ; Signal a second span regardless of the destination carry.
80:8B16  16   8   RTS               ; X unchanged. M16/X8. N/Z/V reflect the final destination addition.
```

### 80:8B17

Unsplit return.

```asm
; Source    M   X   Instruction       Interpretation
80:8B17  16   8   CLC               ; Force carry clear. Leave $02 and $1C untouched.
80:8B18  16   8   RTS               ; A and N/Z/V reflect the source addition. Y has advanced even for the exact bank-end case.
```

### 80:8B19

Alternative immediate DMA path. M8/X8, D zero and DBR $86 for this isolated entry. No direct caller was established.

```asm
; Source    M   X   Instruction       Interpretation
80:8B19   8   8   LDA $00C3         ; Sample the byte once.
80:8B1C   8   8   BNE $80:8B1C      ; A nonzero value branches to this BNE itself without rereading $00C3.
80:8B1E   8   8   LDA $98C5,Y       ; Same directory, here read in two byte operations.
80:8B21   8   8   STA $10
80:8B23   8   8   LDA $98C6,Y
80:8B26   8   8   STA $11
80:8B28   8   8   LDA #$80
80:8B2A   8   8   STA $2115         ; Set VMAIN $80 once.
80:8B2D   8   8   LDA #$01
80:8B2F   8   8   STA $4300
80:8B32   8   8   LDA #$18
80:8B34   8   8   STA $4301         ; Channel zero targets $2118 and $2119 in mode one.
80:8B37   8   8   LDY #$00
80:8B39   8   8   REP #$21          ; Clear carry before each word count.
80:8B3B  16   8   LDA ($10),Y
80:8B3D  16   8   BIT #$0001
80:8B40  16   8   BNE $80:8B83      ; Same odd-marker exit.
80:8B42  16   8   JSR $8AEA         ; Call the same helper.
```

### 80:8B45

Immediate first span.

```asm
; Source    M   X   Instruction       Interpretation
80:8B45  16   8   LDA $00
80:8B47  16   8   STA $4305         ; Length to DAS0.
80:8B4A  16   8   LDA $14
80:8B4C  16   8   STA $2116         ; Destination to VMADD.
80:8B4F  16   8   LDA $18
80:8B51  16   8   STA $4302         ; Source address to A1T0.
80:8B54  16   8   SEP #$20
80:8B56   8   8   LDA $1A
80:8B58   8   8   STA $4304         ; Source bank to A1B0.
80:8B5B   8   8   LDA #$01
80:8B5D   8   8   STA $420B         ; Start channel zero.
80:8B60   8   8   BCC $80:8B39      ; Read the next count if unsplit.
```

### 80:8B62

Immediate second span.

```asm
; Source    M   X   Instruction       Interpretation
80:8B62   8   8   REP #$21
80:8B64  16   8   LDA $02
80:8B66  16   8   STA $4305         ; Length and destination come from the same split scratch.
80:8B69  16   8   LDA $1C
80:8B6B  16   8   STA $2116
80:8B6E  16   8   LDA #$8000
80:8B71  16   8   STA $4302         ; Source $8000.
80:8B74  16   8   SEP #$20
80:8B76   8   8   LDA $1A
80:8B78   8   8   INC A
80:8B79   8   8   STA $4304         ; Next bank.
80:8B7C   8   8   LDA #$01
80:8B7E   8   8   STA $420B         ; Request the additional transfer.
80:8B81   8   8   BRA $80:8B39      ; Loop without publishing a queue end.
```

### 80:8B83

Immediate completion.

```asm
; Source    M   X   Instruction       Interpretation
80:8B83  16   8   SEP #$30          ; Return with byte registers and carry clear after the odd test.
80:8B85   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-12.md`
- `docs/parity/native-code/x1/x1-shared-80935d.md`
- `docs/parity/native-code/x1/x1-shared-809390.md`
- `docs/parity/native-code/x1/x1-shared-808be4.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `EnemyExtractor/PlayerWeaponExtractor.X1WeaponAtlas.cs`
- `EnemyExtractor/X1CapsuleArtExporter.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. With an even $0020 count, source $FFE0 returns Z set and C clear. Source $FFE1 splits 31 and one, advancing the destination by 16 words. Exercise a synthetic stream in mirrored scratch RAM to check both the queued descriptors and the immediate port order. The second path has no proven runtime caller.
- The 64 even directory offsets $00..$7E identify 34 distinct list starts and 43 unique records. All source offsets are even. Only $68 and $6A reach the bank end exactly, with $0720 bytes from $AB:F8E0. No nonzero overrun occurs in this set. Offset $80 points to the rectangle directory at $86:9AB4. No common end marker equality or implicit eight-byte stride should be assumed.
- The 47 parser bytes match X2 $00:8776 and X3 $00:879E. Their queued readers use DBR $06, the directories $06:9664 and $06:97AD and end byte $A4. X1 uses $86:98C5 and $A3.
- ExportX1WeaponAtlas and X1CapsuleArtExporter.PrepareCrystal agree on seven-byte records and odd termination. They read complete source spans directly. This works for their reviewed ordinary selectors. An emulator of the runtime needs the independent carry and cursor rules even when the current directory does not exercise the split.
- Confirm any other providers of transfer records and whether the immediate branch is reachable. No data transfer, hardware contention or timing has been measured here.
