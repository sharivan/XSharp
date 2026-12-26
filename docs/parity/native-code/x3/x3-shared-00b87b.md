# X3 — Eight-pixel scroll gates, one strip per changed axis and fixed secondary rows

$00:B87B (headerless file offset $00387B). Primary and $00:B889 secondary helpers (file $003889) compare masked camera samples by axis. One crossing and a larger displacement cost the same number of requests. A column precedes a row when both axes change. For increasing ordinary coordinates the strip anchors include $0100 in X or $00E8 in Y. The separate $00:B855 wrapper (file $003855) bypasses both tests. Secondary mode $08 can submit sixteen rows through this wrapper while delegating camera motion to an independent saved mode. Binary arithmetic, DBR=$06 and M16/X8 are the reviewed calling convention.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank-$03 record at D=$1E18 | +$04 | 2 | Mutable X copied to $1E5D before the primary strip request. | `03:876D`, `03:8B0C`, `03:8B16`, `03:8886`, `03:8889` |
| Bank-$03 record at D=$1E18 | +$07 | 2 | Mutable Y copied to $1E60. | `03:8774`, `03:8AE6`, `03:8AF0`, `03:888B`, `03:888E` |
| Low WRAM | $00A9 | 1 | Bits seven and three through zero select step and movement in this context. | `03:8AAB`, `03:8ABE`, `03:8AC5`, `03:8AC8` |
| Camera at D | +$00 | 1 | Nonzero permits strip processing after the handler. Forced rows and the $D76C bridge have separate gates. | `00:DFEA`, `00:DFEE`, `00:E0DF`, `00:E0E3`, `00:E26F`, `00:D76C` |
| Camera at D | +$05 | 2 | Current X, published after strip decisions. | `00:DFF1`, `00:DFF3`, `00:E0E6`, `00:E0E8`, `00:E255` |
| Camera at D | +$08 | 2 | Current Y, independent of the forced row anchor. | `00:DFF6`, `00:DFF8`, `00:E0EB`, `00:E0ED`, `00:E259` |
| Secondary at $1E98 | +$01 | 1 | Outer mode byte. $08 can later restore the saved value. | `00:E0DA`, `00:E286` |
| Secondary at $1E98 | +$02 | 2 | Submode byte then saved mode byte. The final reset is a word operation. | `00:E24A`, `00:E25F`, `00:E272`, `00:E284`, `00:E288` |
| Secondary at $1E98 | +$0E | 4 | Forced-row X and Y captured once. | `00:E257`, `00:E25B`, `00:E262`, `00:E268` |
| Secondary at $1E98 | +$1C | 2 | Pixel offset for the forced row, normally $0000 through $00F0 before increment. | `00:E253`, `00:E26A`, `00:E27D`, `00:E27F` |
| Camera at D | +$22 | 4 | Previous X and Y. The bank-$03 route takes its own primary snapshot. | `00:E0D4`, `00:E0D8`, `03:8880`, `03:8884` |
| Low WRAM | $1FE4 | 4 | Current X then Y in the layer descriptor. Anchors use the full words. | `00:B8A9`, `00:B8BA`, `00:B8DA`, `00:B8FA` |
| Low WRAM | $1FE8 | 4 | Saved X then Y. These comparisons only read them. | `00:B8B1`, `00:B8C2` |
| Absolute low WRAM | $0000 | 4 | First used for masked comparisons, then as the unmasked world X and Y pair for each selected writer. | `00:B8AF`, `00:B8C0`, `00:B8E1`, `00:B8E6`, `00:B901`, `00:B906`, `00:E264`, `00:E26C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:8875` | `A8 8A` | `03` | `03:8AA8` | `03:8874` | Move the secondary record at $1E18 before both bridge calls. |
| `03:8AC3` | `D2 8A` | `03` | `03:8AD2` | `03:8AC2` | Vertical step. |
| `03:8ACD` | `F8 8A` | `03` | `03:8AF8` | `03:8ACC` | Horizontal step. |
| `00:DFEF` | `7B B8` | `00` | `00:B87B` | `00:DFEE` | Enabled primary. |
| `00:E0E4` | `89 B8` | `00` | `00:B889` | `00:E0E3` | Enabled secondary. |
| `03:8891` | `68 D7 00` | encoded | `00:D768` | `03:8890` | Secondary first. |
| `03:8895` | `6C D7 00` | encoded | `00:D76C` | `03:8894` | Primary second. |
| `00:D769` | `C6 E0` | `00` | `00:E0C6` | `00:D768` | Secondary dispatcher. |
| `00:D76D` | `7B B8` | `00` | `00:B87B` | `00:D76C` | Primary strips. |
| `00:B885` | `9E BC` | `00` | `00:BC9E` | `00:B884` | Foreground setup. |
| `00:B893` | `D5 BC` | `00` | `00:BCD5` | `00:B892` | Background setup. |
| `00:B896` | `A9 B8` | `00` | `00:B8A9` | `00:B895` | Horizontal comparison. |
| `00:B89B` | `CB B8` | `00` | `00:B8CB` | `00:B89A` | Column choice. |
| `00:B89E` | `BA B8` | `00` | `00:B8BA` | `00:B89D` | Vertical comparison. |
| `00:B8A3` | `EB B8` | `00` | `00:B8EB` | `00:B8A2` | Row choice. |
| `00:B8D8` | `0B B9` | `00` | `00:B90B` | `00:B8D7` | Near-side column. |
| `00:B8E9` | `0B B9` | `00` | `00:B90B` | `00:B8E8` | Far-side column. |
| `00:B8F8` | `13 B9` | `00` | `00:B913` | `00:B8F7` | Near-side row. |
| `00:B909` | `13 B9` | `00` | `00:B913` | `00:B908` | Far-side row. |
| `00:E270` | `55 B8` | `00` | `00:B855` | `00:E26F` | Forced row. |
| `00:B85F` | `D5 BC` | `00` | `00:BCD5` | `00:B85E` | Background descriptor. |
| `00:B862` | `13 B9` | `00` | `00:B913` | `00:B861` | Shared row producer. |
| `03:87DD` | `74 88` | `03` | `03:8874` | `03:87B3` | Offset two reaches the bank-$03 routine containing the $D768 and $D76C bridge calls. |
| `00:E0FB` | `4A E2` | `00` | `00:E24A` | `00:E0DC` | Secondary mode $08. |
| `00:E0FF` | `11 E1` | `00` | `00:E111` | `00:E274` | Saved mode $0C, passive return. |
| `00:E24F` | `53 E2` | `00` | `00:E253` | `00:E24C` | Capture the fixed origin. |
| `00:E251` | `62 E2` | `00` | `00:E262` | `00:E24C` | Submit the next anchored row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DFEA

Primary call in the existing camera dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:DFEA  16   8   LDX $00           ; D=$1E58 after primary mode, offsets and bounds.
00:DFEC  16   8   BEQ $00:DFF1
00:DFEE  16   8   JSR $B87B         ; Gate both directions with +$00.
00:DFF1  16   8   LDA $05
00:DFF3  16   8   STA $00B5         ; Publish scroll after the optional queue writes.
00:DFF6  16   8   LDA $08
00:DFF8  16   8   STA $00B7
```

### 00:E0C6

Secondary dispatch in the existing camera review.

```asm
; Source    M   X   Instruction       Interpretation
00:E0C6   8   8   PHP
00:E0C7   8   8   PHD
00:E0C8   8   8   REP #$20
00:E0CA  16   8   LDA #$1E98
00:E0CD  16   8   TCD               ; D=$1E98. The index width remains eight.
00:E0CE  16   8   LDX $12
00:E0D0  16   8   BNE $00:E0DA      ; Nonzero +$12 retains the previously saved sample.
00:E0D2  16   8   LDA $05
00:E0D4  16   8   STA $22
00:E0D6  16   8   LDA $08
00:E0D8  16   8   STA $24
00:E0DA  16   8   LDX $01           ; Raw mode byte. Offset eight selects the two-state row procedure.
00:E0DC  16   8   JSR ($E0F3,X)
00:E0DF  16   8   LDX $00           ; Read the control byte only after the selected handler.
00:E0E1  16   8   BEQ $00:E0E6
00:E0E3  16   8   JSR $B889         ; Can append motion-driven strips in addition to work done by the mode itself.
00:E0E6  16   8   LDA $05
00:E0E8  16   8   STA $00B9
00:E0EB  16   8   LDA $08
00:E0ED  16   8   STA $00BB         ; Publish the final scroll even when the control byte was zero.
```

### 03:8759

Separate bank-$03 context, no gameplay reachability claim.

```asm
; Source    M   X   Instruction       Interpretation
03:8759   8   8   REP #$20
03:875B  16   8   PHD
03:875C  16   8   LDA #$1E18
03:875F  16   8   TCD               ; Set D to $1E18 and initialize the record.
03:8760  16   8   STZ $00
03:8762  16   8   STZ $02
03:8764  16   8   STZ $14
03:8766  16   8   STZ $21
03:8768  16   8   INC $00
03:876A  16   8   LDA $1E5D
03:876D  16   8   STA $04           ; Snapshot primary X at $1E1C.
03:876F  16   8   STA $10
03:8771  16   8   LDA $1E60
03:8774  16   8   STA $07           ; Snapshot primary Y at $1E1F.
03:8776  16   8   STA $12
```

### 03:87B1

Dispatch via the local record.

```asm
; Source    M   X   Instruction       Interpretation
03:87B1   8   8   LDX $01
03:87B3   8   8   JSR ($87DB,X)     ; The word at offset two names $8874.
```

### 03:8AA8

Read movement bits for the bank-$03 camera.

```asm
; Source    M   X   Instruction       Interpretation
03:8AA8   8   8   STZ $0001         ; Clear the step high byte.
03:8AAB   8   8   LDA $00A9
03:8AAE   8   8   BIT #$80          ; Bit seven selects the larger step.
03:8AB0   8   8   BNE $03:8AB9
03:8AB2   8   8   LDX #$02
03:8AB4   8   8   STX $0000         ; Ordinary step two.
03:8AB7   8   8   BRA $03:8ABE
```

### 03:8AB9

Fast step.

```asm
; Source    M   X   Instruction       Interpretation
03:8AB9   8   8   LDX #$08          ; Step eight.
03:8ABB   8   8   STX $0000
```

### 03:8ABE

Apply vertical before horizontal input.

```asm
; Source    M   X   Instruction       Interpretation
03:8ABE   8   8   BIT #$0C          ; At least one of bits two and three requests Y movement.
03:8AC0   8   8   BEQ $03:8AC5
03:8AC2   8   8   JSR $8AD2
03:8AC5   8   8   LDA $00A9
03:8AC8   8   8   BIT #$03          ; Either low bit requests X movement.
03:8ACA   8   8   BEQ $03:8ACF
03:8ACC   8   8   JSR $8AF8
03:8ACF   8   8   REP #$20          ; Return word A to the caller.
```

### 03:8AD1

Movement calculation return.

```asm
; Source    M   X   Instruction       Interpretation
03:8AD1  16   8   RTS               ; X remains eight bits wide.
```

### 03:8AD2

Subtract Y.

```asm
; Source    M   X   Instruction       Interpretation
03:8AD2   8   8   BIT #$08          ; Bit three takes priority if both bits are set.
03:8AD4   8   8   REP #$20
03:8AD6  16   8   BEQ $03:8AEA
03:8AD8  16   8   LDA $07
03:8ADA  16   8   SEC
03:8ADB  16   8   SBC $0000
03:8ADE  16   8   CMP #$0000
03:8AE1  16   8   BPL $03:8AE6      ; Clamp a negative low-word result to zero.
03:8AE3  16   8   LDA #$0000
03:8AE6  16   8   STA $07
03:8AE8  16   8   BRA $03:8AF2
```

### 03:8AEA

Add Y.

```asm
; Source    M   X   Instruction       Interpretation
03:8AEA  16   8   LDA $07
03:8AEC  16   8   CLC
03:8AED  16   8   ADC $0000         ; No corresponding upper clamp.
03:8AF0  16   8   STA $07
```

### 03:8AF2

Recover the input byte.

```asm
; Source    M   X   Instruction       Interpretation
03:8AF2  16   8   SEP #$20
03:8AF4   8   8   LDA $00A9         ; Return with byte A.
03:8AF7   8   8   RTS
```

### 03:8AF8

Subtract X.

```asm
; Source    M   X   Instruction       Interpretation
03:8AF8   8   8   BIT #$02          ; Bit one takes priority and repeats the negative-result clamp.
03:8AFA   8   8   REP #$20
03:8AFC  16   8   BEQ $03:8B10
03:8AFE  16   8   LDA $04
03:8B00  16   8   SEC
03:8B01  16   8   SBC $0000
03:8B04  16   8   CMP #$0000
03:8B07  16   8   BPL $03:8B0C
03:8B09  16   8   LDA #$0000
03:8B0C  16   8   STA $04
03:8B0E  16   8   BRA $03:8B18
```

### 03:8B10

Add X.

```asm
; Source    M   X   Instruction       Interpretation
03:8B10  16   8   LDA $04
03:8B12  16   8   CLC
03:8B13  16   8   ADC $0000         ; Word addition wraps freely.
03:8B16  16   8   STA $04
```

### 03:8B18

Return from X calculation.

```asm
; Source    M   X   Instruction       Interpretation
03:8B18  16   8   SEP #$20          ; Restore byte A.
03:8B1A   8   8   RTS
```

### 03:8874

Local offset-two movement service.

```asm
; Source    M   X   Instruction       Interpretation
03:8874   8   8   JSR $8AA8         ; The callee returns with M16.
```

### 03:8877

Bank-$03 path through the bridge pair.

```asm
; Source    M   X   Instruction       Interpretation
03:8877  16   8   REP #$20
03:8879  16   8   PHD
03:887A  16   8   LDA #$1E58
03:887D  16   8   TCD               ; Switch D from $1E18 to $1E58.
03:887E  16   8   LDA $05
03:8880  16   8   STA $22           ; Save old integer X and Y before assigning the new pair.
03:8882  16   8   LDA $08
03:8884  16   8   STA $24
03:8886  16   8   LDA $1E1C         ; Read X from the other record.
03:8889  16   8   STA $05
03:888B  16   8   LDA $1E1F         ; Then Y.
03:888E  16   8   STA $08
03:8890  16   8   JSL $00D768       ; Run secondary processing.
03:8894  16   8   JSL $00D76C       ; Request primary strips unconditionally, without the $DFEA enable test.
03:8898  16   8   PLD               ; Return to the other record.
03:8899  16   8   SEP #$30
```

### 00:D768

Long entry for secondary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D768  16   8   JSR $E0C6         ; Run the full selector and publication path.
00:D76B  16   8   RTL
```

### 00:D76C

Long entry for the primary helper only.

```asm
; Source    M   X   Instruction       Interpretation
00:D76C  16   8   JSR $B87B         ; Reuse the primary sample comparison directly.
00:D76F  16   8   RTL
```

### 00:B87B

Primary strip descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B87B  16   8   PHP               ; Save P first so the final PLP also restores N/Z.
00:B87C  16   8   PHD
00:B87D  16   8   PHB
00:B87E  16   8   REP #$30
00:B880  16  16   LDA #$0000
00:B883  16  16   TCD               ; Direct page zero for all scratch.
00:B884  16  16   JSR $BC9E         ; Sample $1E5D/$1E60 and saved $1E7A/$1E7C.
00:B887  16  16   BRA $00:B895
```

### 00:B889

Secondary strip descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B889  16   8   PHP               ; Same stack layout.
00:B88A  16   8   PHD
00:B88B  16   8   PHB
00:B88C  16   8   REP #$30
00:B88E  16  16   LDA #$0000
00:B891  16  16   TCD
00:B892  16  16   JSR $BCD5         ; Sample $1E9D/$1EA0 and saved $1EBA/$1EBC.
```

### 00:B895

Compare independently, column then row.

```asm
; Source    M   X   Instruction       Interpretation
00:B895  16  16   JSR $B8A9
00:B898  16  16   BEQ $00:B89D      ; Suppress the column when masked X is unchanged.
00:B89A  16  16   JSR $B8CB         ; Consume N from the comparison. JSR does not disturb it.
00:B89D  16  16   JSR $B8BA         ; Re-read the sampled words, even if the column overwrote $00 and $02.
00:B8A0  16  16   BEQ $00:B8A5
00:B8A2  16  16   JSR $B8EB         ; At most one full 18-cell strip for this axis.
00:B8A5  16  16   PLB
00:B8A6  16  16   PLD
00:B8A7  16  16   PLP               ; Original status, D and DBR restored. No result flag reports whether anything changed.
```

### 00:B8A8

Return to the camera caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B8A8  16   8   RTS               ; A is the ending queue cursor after a row, or masked saved Y when no row was needed. X/Y are scratch when a writer ran.
```

### 00:B8A9

Horizontal gate.

```asm
; Source    M   X   Instruction       Interpretation
00:B8A9  16  16   LDA $1FE4
00:B8AC  16  16   AND #$FFF8        ; Clear only the three low bits. A change can occur within one 16-pixel cell.
00:B8AF  16  16   STA $00
00:B8B1  16  16   LDA $1FE8
00:B8B4  16  16   AND #$FFF8
00:B8B7  16  16   CMP $00           ; N and Z from (saved & $FFF8) minus (current & $FFF8) modulo $10000. No signed-overflow correction.
00:B8B9  16  16   RTS
```

### 00:B8BA

Vertical gate.

```asm
; Source    M   X   Instruction       Interpretation
00:B8BA  16  16   LDA $1FE6
00:B8BD  16  16   AND #$FFF8
00:B8C0  16  16   STA $00           ; Reuse $00 for the masked current Y.
00:B8C2  16  16   LDA $1FEA
00:B8C5  16  16   AND #$FFF8
00:B8C8  16  16   CMP $00           ; The same N/Z test decides the row anchor.
00:B8CA  16  16   RTS
```

### 00:B8CB

Nonnegative X difference.

```asm
; Source    M   X   Instruction       Interpretation
00:B8CB  16  16   BMI $00:B8DA      ; Negative goes to the far side.
00:B8CD  16  16   LDA $1FE4
00:B8D0  16  16   STA $00
00:B8D2  16  16   LDA $1FE6
00:B8D5  16  16   STA $02
00:B8D7  16  16   JMP $B90B         ; Tail call the existing column wrapper. Use both unmasked current coordinates.
```

### 00:B8DA

Negative X difference.

```asm
; Source    M   X   Instruction       Interpretation
00:B8DA  16  16   LDA $1FE4
00:B8DD  16  16   CLC
00:B8DE  16  16   ADC #$0100        ; Current X plus 256 modulo $10000.
00:B8E1  16  16   STA $00
00:B8E3  16  16   LDA $1FE6
00:B8E6  16  16   STA $02
00:B8E8  16  16   JMP $B90B         ; Same $88-byte pair of columns with VMAIN=$81.
```

### 00:B8EB

Nonnegative Y difference.

```asm
; Source    M   X   Instruction       Interpretation
00:B8EB  16  16   BMI $00:B8FA
00:B8ED  16  16   LDA $1FE6         ; Use current Y and current X.
00:B8F0  16  16   STA $02
00:B8F2  16  16   LDA $1FE4
00:B8F5  16  16   STA $00
00:B8F7  16  16   JMP $B913         ; Tail call the shared row wrapper with VMAIN=$80.
```

### 00:B8FA

Negative Y difference.

```asm
; Source    M   X   Instruction       Interpretation
00:B8FA  16  16   LDA $1FE6
00:B8FD  16  16   CLC
00:B8FE  16  16   ADC #$00E8        ; Current Y plus 232, including its original low bits.
00:B901  16  16   STA $02
00:B903  16  16   LDA $1FE4
00:B906  16  16   STA $00
00:B908  16  16   JMP $B913         ; Current X chooses two or three page segments. This path increments the queue by $A0 or $A8 for normal cursors.
```

### 00:E24A

Secondary mode eight, nested mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:E24A  16   8   LDX $02
00:E24C  16   8   JMP ($E24F,X)     ; Byte offset +$02 selects one of the two words below.
```

### 00:E253

Submode zero, snapshot only.

```asm
; Source    M   X   Instruction       Interpretation
00:E253  16   8   STZ $1C           ; Start the 16-bit vertical offset at zero.
00:E255  16   8   LDA $05
00:E257  16   8   STA $0E           ; Retain X and Y independently of subsequent tracking.
00:E259  16   8   LDA $08
00:E25B  16   8   STA $10
00:E25D  16   8   LDX #$02
00:E25F  16   8   STX $02           ; Select submode two with a byte store. Keep +$03 unchanged.
00:E261  16   8   RTS
```

### 00:E262

Submode two, anchored rows then delegated motion.

```asm
; Source    M   X   Instruction       Interpretation
00:E262  16   8   LDA $0E
00:E264  16   8   STA $0000         ; Write the saved X to absolute low RAM.
00:E267  16   8   CLC
00:E268  16   8   LDA $10
00:E26A  16   8   ADC $1C           ; Add offset to the saved Y in binary.
00:E26C  16   8   STA $0002
00:E26F  16   8   JSR $B855         ; Submit even when the outer +$00 gate is zero.
00:E272  16   8   LDX $03
00:E274  16   8   JSR ($E0F3,X)     ; Dispatch via the saved mode byte. The test uses offset $0C, an RTS. Other modes can update the record.
00:E277  16   8   CLC
00:E278  16   8   LDA $1C
00:E27A  16   8   ADC #$0010        ; Advance 16 pixels after that call.
00:E27D  16   8   STA $1C
00:E27F  16   8   CMP #$0100
00:E282  16   8   BMI $00:E28A      ; BMI uses the sign of the offset minus $0100. With the initialized counter and a passive delegate this ends on the sixteenth row.
00:E284  16   8   LDX $03
00:E286  16   8   STX $01           ; Re-read +$03 after delegation and install it as the outer mode.
00:E288  16   8   STZ $02           ; M16 clears both +$02 and +$03.
00:E28A  16   8   RTS
```

### 00:B855

Forced secondary row with coordinates already staged.

```asm
; Source    M   X   Instruction       Interpretation
00:B855  16   8   PHB
00:B856  16   8   PHD
00:B857  16   8   PHP
00:B858  16   8   REP #$30
00:B85A  16  16   LDA #$0000
00:B85D  16  16   TCD               ; D zero protects the secondary actor record from scratch writes.
00:B85E  16  16   JSR $BCD5         ; Copy the background descriptor without changing the supplied $0000/$0002.
00:B861  16  16   JSR $B913         ; No comparison and no page-edge offset here.
00:B864  16  16   PLP               ; Restore P before the direct page and data bank.
```

### 00:B865

Return from the forced path.

```asm
; Source    M   X   Instruction       Interpretation
00:B865  16   8   PLD
00:B866  16   8   PLB               ; PLB determines N/Z here, unlike the normal strip helpers. C and V retain their entry values.
00:B867  16   8   RTS
```

### 00:E111

Mode offset $0C.

```asm
; Source    M   X   Instruction       Interpretation
00:E111  16   8   RTS               ; Immediate near return. Safe as a passive delegate for the row counter test.
```

## Sources

- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-01e317.md`
- `docs/parity/native-code/x3/x3-shared-009619.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`

## Open questions

- Regression. Test X and Y independently across 7/8, 15/16, $FFFF/0 and displacement $8000. Either sign of a half-range jump makes the wrapped N flag set. Compare both layers and simultaneous motion. Verify offset $08 with +$00 zero and saved mode $0C for one setup plus sixteen forced calls, changing the current coordinates after setup.
- NativeCameraBoundsControl models primary limits. BackgroundFollow.Advance uses prior position and a selected mode with a 16-pixel tracking cap. Its Hold result preserves position, but a passive delegate here still allows anchored row work. Compare queue traces independently from camera coordinates. The evidence does not establish which game sequences select this nested mode or an observable rendering mismatch.
- The column producer is already covered by x3-shared-009619. The horizontal row producer is in x3-shared-00b819. Capture other saved delegates, disabled-camera transitions, the bank-$03 entry condition and the consumer schedule before assigning frame or display timing.
