# X1 — Thunder Slimer landing, alternating BG2 scroll buffers and the staged HDMA list

X1 USA v1.0, $84:B479 at headerless file offset $023479. The two open targets belong to a single auxiliary update. The first builds a constant word and a 96-word vertical scroll profile, returning with both widths still wide. The tail at $84:B514 (file $025514) writes count and indirect-address triples in low WRAM, then restores byte widths. The same amplitude is used twice, once in each buffer. This fills the gap between the landing trigger in x1-actor-03 and the live list copy in x1-shared-80c18d.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$08 | 2 | World Y. Both edges use the integer component. | `84:B524`, `84:B549` |
| Actor direct page | +$10 | 1 | Auxiliary state offset 0, 2 or 4. | `84:B004`, `84:B273`, `84:B43C`, `84:B449`, `84:B46D` |
| Actor direct page | +$16 | 1 | Countdown 1 on entry, then 2 after selecting a byte. | `84:B454`, `84:B45C`, `84:B462` |
| Actor direct page | +$17 | 1 | Byte index. Negative amplitude at index 63 ends the run. | `84:B464`, `84:B466`, `84:B47B` |
| Actor direct page | +$18 | 2 | Signed predecrement loop count. | `84:B4AA`, `84:B4B4`, `84:B4CF`, `84:B4D4`, `84:B4EF` |
| Actor direct page | +$33 | 1 | Bit six selects displacement $00 or $C2. Word BIT reads this as bit 14. | `84:AF22`, `84:B48D`, `84:B517` |
| Low WRAM | $0000 | 2 | Temporary amplitude, then buffer displacement. | `84:B487`, `84:B4CB`, `84:B51E`, `84:B540`, `84:B595` |
| Low WRAM | $0002 | 2 | World Y of the lower edge. | `84:B54F`, `84:B55A` |
| Low WRAM | $0AA1 | 7 | Enable and HDMA descriptor. | `84:AF04`, `84:B44F`, `84:B46F` |
| Low WRAM | $0B22 | 14 | At most one constant area can split. Up to four triples and a zero word. The interrupt-side service publishes the staged list separately. | `84:B539`, `84:B543`, `84:B562`, `84:B587`, `84:B58E`, `84:B598` |
| Low WRAM | $1E50 | 2 | Camera Y. | `84:B52B`, `84:B552` |
| Low WRAM | $1E90 | 2 | BG2 baseline word. | `84:B495`, `84:B4B1`, `84:B4D1`, `84:B4EB`, `84:B502` |
| WRAM bank $7F | $D000 or $D0C2 | 194 | 96 advancing words and one constant word. The 16n outer entries plus 16(6-n) middle entries exactly fill the advancing area. | `84:B498`, `84:B49F`, `84:B4BB`, `84:B4DB`, `84:B4F6`, `84:B50B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:B441` | `3B B4` | `84` | `84:B43B` | `84:B43E` | Offset $00. Idle. |
| `84:B443` | `47 B4` | `84` | `84:B447` | `84:B43E` | Offset $02. Arm and fall through. |
| `84:B445` | `5C B4` | `84` | `84:B45C` | `84:B43E` | Offset $04. Tick. |
| `84:AF1E` | `3C B4` | `84` | `84:B43C` | `84:AF1D` | Dispatch with actor D and DBR $86. |
| `84:B459` | `A2 88 80` | encoded | `80:88A2` | `84:B458` | Request $45 with relative X. |
| `84:B474` | `79 B4` | `84` | `84:B479` | `84:B473` | Build the selected data buffer. RTS retains REP #$30. |
| `84:B477` | `14 B5` | `84` | `84:B514` | `84:B476` | Continue at the three-byte immediate load, with the dispatcher's original return address. |
| `84:B534` | `68 B5` | `84` | `84:B568` | `84:B533` | One or two constant counts above. |
| `84:B560` | `68 B5` | `84` | `84:B568` | `84:B55F` | One or two constant counts below. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C4D5` | `0344D5` | `84:AF04` | 7 | 1 | 1 | 7 | Descriptor source. DMAP $42, BBAD $10, table $00:0AD2, indirect bank $7F. |
| `86:C4F7` | `0344F7` | `84:B468` | 64 | 1 | 1 | 64 | 63 amplitudes and one stop byte. Peaks decrease from six to one. |
| `86:C4F7` | `0344F7` | `84:B481` | 63 | 1 | 2 | 64 | Overlapping word reads include the terminator as the unused high byte on the last valid index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:AEFA

Auxiliary descriptor initialization. Thunder Slimer direct page and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
84:AEFA  16  16   PHB               ; Save the bank across the block move.
84:AEFB  16  16   LDX #$C4D5
84:AEFE  16  16   LDY #$0AA1
84:AF01  16  16   LDA #$0006
84:AF04  16  16   MVN $86,$00       ; Seven bytes to $00:0AA1. Start disabled. Indirect HDMA mode two targets BG2VOFS through $2110. The list address is $00:0AD2, data bank $7F.
84:AF07  16  16   PLB
84:AF08  16  16   SEP #$30
```

### 84:AFFE

One arming path in x1-actor-03.

```asm
; Source    M   X   Instruction       Interpretation
84:AFFE   8   8   LDA #$02
84:B000   8   8   STA $03
84:B002   8   8   LDA #$02
84:B004   8   8   STA $10           ; Auxiliary offset two.
84:B006   8   8   LDA #$80
84:B008   8   8   TSB $33           ; Set bit seven without selecting a buffer.
```

### 84:B26B

Alternate arming path.

```asm
; Source    M   X   Instruction       Interpretation
84:B26B   8   8   LDA $2B
84:B26D   8   8   BIT #$04          ; Floor bit.
84:B26F   8   8   BEQ $84:B284
84:B271   8   8   LDA #$02
84:B273   8   8   STA $10           ; Arm offset two.
```

### 84:AF1D

Ordinary call after the main behavior and companion updates.

```asm
; Source    M   X   Instruction       Interpretation
84:AF1D   8   8   JSR $B43C         ; Dispatch with actor D and DBR $86.
84:AF20   8   8   LDA $33
84:AF22   8   8   EOR #$40          ; Toggle buffer selection after the call, including idle visits.
84:AF24   8   8   STA $33
```

### 84:B43B

Offset zero.

```asm
; Source    M   X   Instruction       Interpretation
84:B43B   8   8   RTS               ; Idle.
```

### 84:B43C

Dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
84:B43C   8   8   LDX $10
84:B43E   8   8   JMP ($B441,X)     ; Byte offset in program bank $84.
```

### 84:B447

Offset two falls into offset four.

```asm
; Source    M   X   Instruction       Interpretation
84:B447   8   8   LDA #$04
84:B449   8   8   STA $10           ; Select continued update.
84:B44B   8   8   STZ $17
84:B44D   8   8   DEC $17           ; Initialize to minus one.
84:B44F   8   8   INC $0AA1         ; Increment descriptor enable.
84:B452   8   8   LDA #$01
84:B454   8   8   STA $16           ; First decrement expires immediately.
84:B456   8   8   LDA #$45
84:B458   8   8   JSL $8088A2       ; Request $45 with relative X.
84:B45C   8   8   DEC $16           ; Predecrement. The second visit for each index reuses the previous amplitude.
84:B45E   8   8   BNE $84:B473
84:B460   8   8   LDA #$02
84:B462   8   8   STA $16
84:B464   8   8   INC $17           ; Next byte, starting at zero.
84:B466   8   8   LDX $17
84:B468   8   8   LDA $C4F7,X       ; Test sign at the new index.
84:B46B   8   8   BPL $84:B473
84:B46D   8   8   STZ $10
84:B46F   8   8   STZ $0AA1         ; Entry 63 is $FF. Disable and skip both builders on uninterrupted visit 127.
84:B472   8   8   RTS
```

### 84:B473

Nonnegative amplitude or pending delay.

```asm
; Source    M   X   Instruction       Interpretation
84:B473   8   8   JSR $B479         ; Build the selected data buffer. RTS retains REP #$30.
```

### 84:B476

The JMP encoding is width independent. Its caller listing in x1-actor-03 shows byte widths, but the callee at $B479 has just set both widths to 16.

```asm
; Source    M   X   Instruction       Interpretation
84:B476  16  16   JMP $B514         ; Continue at the three-byte immediate load, with the dispatcher's original return address.
```

### 84:B479

Word profile builder. Binary arithmetic wraps at 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
84:B479   8   8   REP #$30
84:B47B  16  16   LDA $17
84:B47D  16  16   AND #$00FF        ; Discard adjacent scratch byte.
84:B480  16  16   TAX
84:B481  16  16   LDA $C4F7,X       ; Overlapping word at index 0..62.
84:B484  16  16   AND #$00FF        ; Amplitude n = low byte, range 0..6.
84:B487  16  16   STA $0000
84:B48A  16  16   LDX #$0000
84:B48D  16  16   BIT $32           ; Word BIT places bit six of +$33 into V.
84:B48F  16  16   BVC $84:B494
84:B491  16  16   LDX #$00C2        ; Alternate base displacement, 97 words.
84:B494  16  16   TAY
84:B495  16  16   LDA $1E90         ; Baseline q.
84:B498  16  16   STA $7FD0C0,X     ; Constant source at offset $C0.
84:B49C  16  16   DEY
84:B49D  16  16   BMI $84:B4A7
84:B49F  16  16   STA $7FD000,X     ; Leading n copies of q.
84:B4A3  16  16   INX
84:B4A4  16  16   INX
84:B4A5  16  16   BRA $84:B49C
```

### 84:B4A7

Negative steps.

```asm
; Source    M   X   Instruction       Interpretation
84:B4A7  16  16   LDA $0000
84:B4AA  16  16   STA $18
84:B4AC  16  16   EOR #$FFFF
84:B4AF  16  16   INC A
84:B4B0  16  16   CLC
84:B4B1  16  16   ADC $1E90         ; Start at q minus n.
84:B4B4  16  16   DEC $18           ; Each of n steps repeats seven times.
84:B4B6  16  16   BMI $84:B4C7
84:B4B8  16  16   LDY #$0007
84:B4BB  16  16   STA $7FD000,X
84:B4BF  16  16   INX
84:B4C0  16  16   INX
84:B4C1  16  16   DEY
84:B4C2  16  16   BNE $84:B4BB
84:B4C4  16  16   INC A             ; One higher. Last emitted step is q minus one.
84:B4C5  16  16   BRA $84:B4B4
```

### 84:B4C7

Middle area.

```asm
; Source    M   X   Instruction       Interpretation
84:B4C7  16  16   LDA #$0006
84:B4CA  16  16   SEC
84:B4CB  16  16   SBC $0000
84:B4CE  16  16   ASL A             ; Two blocks of eight per unused amplitude step.
84:B4CF  16  16   STA $18
84:B4D1  16  16   LDA $1E90
84:B4D4  16  16   DEC $18
84:B4D6  16  16   BMI $84:B4E6
84:B4D8  16  16   LDY #$0008
84:B4DB  16  16   STA $7FD000,X     ; Middle plateau of 16 times (6 minus n) baseline words.
84:B4DF  16  16   INX
84:B4E0  16  16   INX
84:B4E1  16  16   DEY
84:B4E2  16  16   BNE $84:B4DB
84:B4E4  16  16   BRA $84:B4D4
```

### 84:B4E6

Positive steps.

```asm
; Source    M   X   Instruction       Interpretation
84:B4E6  16  16   LDA $0000
84:B4E9  16  16   STA $18
84:B4EB  16  16   LDA $1E90
84:B4EE  16  16   INC A             ; First positive step is q plus one.
84:B4EF  16  16   DEC $18
84:B4F1  16  16   BMI $84:B502
84:B4F3  16  16   LDY #$0007
84:B4F6  16  16   STA $7FD000,X     ; Seven copies per step through q plus n.
84:B4FA  16  16   INX
84:B4FB  16  16   INX
84:B4FC  16  16   DEY
84:B4FD  16  16   BNE $84:B4F6
84:B4FF  16  16   INC A
84:B500  16  16   BRA $84:B4EF
```

### 84:B502

Trailing edge.

```asm
; Source    M   X   Instruction       Interpretation
84:B502  16  16   LDA $1E90
84:B505  16  16   LDY $0000
84:B508  16  16   DEY
84:B509  16  16   BMI $84:B513
84:B50B  16  16   STA $7FD000,X     ; Final n baseline words.
84:B50F  16  16   INX
84:B510  16  16   INX
84:B511  16  16   BRA $84:B508
```

### 84:B513

Profile return.

```asm
; Source    M   X   Instruction       Interpretation
84:B513  16  16   RTS               ; RTS with A=q, X=base+$C0, Y=$FFFF and N set. V is no longer a buffer selector.
```

### 84:B514

Indirect list builder. Both widths are still 16.

```asm
; Source    M   X   Instruction       Interpretation
84:B514  16  16   LDA #$0000
84:B517  16  16   BIT $32           ; Repeat the V test.
84:B519  16  16   BVC $84:B51E
84:B51B  16  16   LDA #$00C2
84:B51E  16  16   STA $0000         ; Reuse amplitude scratch for buffer displacement.
84:B521  16  16   LDX #$0000
84:B524  16  16   LDA $08
84:B526  16  16   SEC
84:B527  16  16   SBC #$0030
84:B52A  16  16   SEC
84:B52B  16  16   SBC $1E50         ; Actor Y minus 48 minus camera Y.
84:B52E  16  16   BPL $84:B533
84:B530  16  16   LDA #$0000        ; Negative result becomes zero. Still call the writer.
84:B533  16  16   JSR $B568         ; One or two constant counts above.
84:B536  16  16   LDA #$00E0        ; Repeat flag plus 96, advancing the data source each line.
84:B539  16  16   STA $0B22,X
84:B53C  16  16   LDA #$D000
84:B53F  16  16   CLC
84:B540  16  16   ADC $0000
84:B543  16  16   STA $0B23,X       ; Overwrite the high byte of the count store with the first byte of the indirect address.
84:B546  16  16   INX
84:B547  16  16   INX
84:B548  16  16   INX
84:B549  16  16   LDA $08
84:B54B  16  16   CLC
84:B54C  16  16   ADC #$0030
84:B54F  16  16   STA $0002         ; Actor Y plus 48.
84:B552  16  16   LDA $1E50
84:B555  16  16   CLC
84:B556  16  16   ADC #$00E0
84:B559  16  16   SEC
84:B55A  16  16   SBC $0002         ; Camera Y plus 224 minus that edge.
84:B55D  16  16   BMI $84:B562      ; Only a negative result skips the lower constant area.
84:B55F  16  16   JSR $B568         ; One or two constant counts below.
84:B562  16  16   STZ $0B22,X       ; Zero word at the next free byte. Old bytes beyond it are not cleared.
84:B565  16  16   SEP #$30          ; RTS with byte widths. X is the zero-word displacement. A, Y and arithmetic flags are scratch. D and DBR are unchanged.
84:B567   8   8   RTS
```

### 84:B568

Constant count writer, including a literal zero count.

```asm
; Source    M   X   Instruction       Interpretation
84:B568  16  16   CMP #$007F        ; Unsigned comparison. Exactly 127 takes the split.
84:B56B  16  16   BCC $84:B58E
84:B56D  16  16   CMP #$00E0
84:B570  16  16   BCC $84:B575
84:B572  16  16   LDA #$00E0        ; Cap at 224.
84:B575  16  16   SEC
84:B576  16  16   SBC #$007F
84:B579  16  16   TAY               ; Save 0..97.
84:B57A  16  16   LDA #$007F
84:B57D  16  16   STA $0B22,X       ; Prefix of 127.
84:B580  16  16   LDA #$D0C0
84:B583  16  16   CLC
84:B584  16  16   ADC $0000
84:B587  16  16   STA $0B23,X       ; Constant word of this buffer.
84:B58A  16  16   INX
84:B58B  16  16   INX
84:B58C  16  16   INX
84:B58D  16  16   TYA
84:B58E  16  16   STA $0B22,X       ; Always emit the residual count. A zero count can end HDMA before later records in memory.
84:B591  16  16   LDA #$D0C0
84:B594  16  16   CLC
84:B595  16  16   ADC $0000
84:B598  16  16   STA $0B23,X       ; Same word as the prefix.
84:B59B  16  16   INX
84:B59C  16  16   INX
84:B59D  16  16   INX               ; Advance X to the following count. Preserve word widths.
84:B59E  16  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-03.md`
- `docs/parity/native-code/x1/x1-shared-80c18d.md`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Update 127 times without interruption. The first two visits share amplitude zero on opposite buffers. The first peak appears on visits 13 and 14. At actor screen Y 175 the upper counts are 127 and zero, so the center triple is stored behind a zero. Screen Y 174 and 176 avoid that early terminator.
- ThunderSlimerControl.StartFlatten uses 23 visits and Stretch starts at 114. Those main-action durations do not describe this independent 126-update buffer sequence. ThunderSlimer.cs animates and patches the room without a corresponding pair of BG2 scanline buffers at this boundary.
- The probes check WRAM, descriptor installation and both return widths. Capture the real interrupt latch, the camera-relative Y range and any rearming or death interruption before drawing conclusions about visible deformation. X2 and X3 reuse is unverified.
