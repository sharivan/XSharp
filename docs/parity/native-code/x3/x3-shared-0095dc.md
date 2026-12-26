# X3 — Window edge normalization, HDMA run lengths and four-boundary completion

$00:95DC (headerless file offset $0015DC). The bank-zero wrapper points D to $00DA, calls $03:B97C (file $01B97C) and restores D and P. The long form accepts a caller-selected block. Both reach $03:B984 (file $01B984), which modifies four bounds in place and emits a staged mode-one HDMA table. X and the low byte of A count the boundaries still open. A negative left or top is clamped to zero. Right and bottom use the sign of a wrapped word subtraction from $00FF. This distinction matters for out-of-range inputs. Only the final low bytes contribute to the table. The observed callers use DBR=$06 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Edges at D | +$00 | 2 | Left, clamped to zero at zero or with bit 15 set. | `03:B98A`, `03:B991`, `03:B9E9` |
| Edges at D | +$02 | 2 | Right, clamped to 255 when the sign of the word difference is clear. | `03:B993`, `03:B99D`, `03:B9EE` |
| Edges at D | +$04 | 2 | Top. Only the low byte contributes to the prefix and span. | `03:B9A0`, `03:B9A6`, `03:B9B8`, `03:B9E4` |
| Edges at D | +$06 | 2 | Bottom. The low byte governs the optional final row. | `03:B9A9`, `03:B9B3`, `03:B9E1`, `03:BA11` |
| Low WRAM | $0000 | 1 | Remaining active count, left at the last chunk size. | `03:B9E6`, `03:BA03`, `03:BA0B` |
| Low WRAM | $0952 | 19 | Upper bound of two leading, three active and one trailing triplet plus a one-byte terminator. Ordinarily fewer records are written. | `03:B9C7`, `03:B9D6`, `03:B9EB`, `03:B9F0`, `03:BA0E`, `03:BA26`, `03:BA2E` |
| Low WRAM | $00DA | 8 | Short-wrapper block. The script at $947B emits its old bounds before expanding. | `00:95E2`, `00:9342`, `00:9347`, `00:934C`, `00:9351`, `00:9487`, `00:948B` |
| Low WRAM | $00D6 | 8 | Alternative block for the direct bank-zero calls. | `00:AC04`, `00:ACE2`, `00:AD21`, `00:AF1E` |
| Low WRAM | $0002 | 8 | Carry Arm block, full horizontal extent and a variable vertical range. | `07:B332`, `07:B338`, `07:B34A`, `07:B350` |
| Dedicated slot $0CC8 | +$3D | 8 | Four mutable words at $0D05. Later stages use X to test completion. | `03:B8C9`, `03:B8CC`, `03:B8D4`, `03:B8D7`, `03:B90D`, `03:B929`, `03:B94F` |
| Dedicated slot $0CC8 | +$03 | 1 | Substeps zero, two, four and six. | `03:B86A`, `03:B88F`, `03:B939`, `03:B95E` |
| Dedicated slot $0CC8 | +$3C | 1 | Countdown seeded on the last vertical expansion visit. | `03:B962` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9354` | `DC 95` | `00` | `00:95DC` | `00:9353` | Short window wrapper. |
| `00:93E6` | `DC 95` | `00` | `00:95DC` | `00:93E5` | Short window wrapper. |
| `00:944B` | `DC 95` | `00` | `00:95DC` | `00:944A` | Short window wrapper. |
| `00:9473` | `DC 95` | `00` | `00:95DC` | `00:9472` | Short window wrapper. |
| `00:947E` | `DC 95` | `00` | `00:95DC` | `00:947D` | Short window wrapper. |
| `00:9505` | `DC 95` | `00` | `00:95DC` | `00:9504` | Short window wrapper. |
| `00:95E7` | `7C B9 03` | encoded | `03:B97C` | `00:95E6` | Preserve status and use the caller’s D. |
| `00:AC1D` | `7C B9 03` | encoded | `03:B97C` | `00:AC1C` | Preserve status and use the caller’s D. |
| `00:ACFD` | `7C B9 03` | encoded | `03:B97C` | `00:ACFC` | Preserve status and use the caller’s D. |
| `00:AD3D` | `7C B9 03` | encoded | `03:B97C` | `00:AD3C` | Preserve status and use the caller’s D. |
| `00:AD52` | `7C B9 03` | encoded | `03:B97C` | `00:AD51` | Preserve status and use the caller’s D. |
| `00:AF23` | `7C B9 03` | encoded | `03:B97C` | `00:AF22` | Preserve status and use the caller’s D. |
| `07:B359` | `7C B9 03` | encoded | `03:B97C` | `07:B358` | Preserve status and use the caller’s D. |
| `03:B980` | `84 B9` | `03` | `03:B984` | `03:B97F` | Count outstanding bounds and stage the HDMA records. |
| `03:B912` | `84 B9` | `03` | `03:B984` | `03:B911` | Count outstanding bounds and stage the HDMA records. |
| `03:B92E` | `84 B9` | `03` | `03:B984` | `03:B92D` | Count outstanding bounds and stage the HDMA records. |
| `03:B954` | `84 B9` | `03` | `03:B984` | `03:B953` | Count outstanding bounds and stage the HDMA records. |
| `00:9409` | `7B 94` | `00` | `00:947B` | `00:9402` | Open before moving the next pair. |
| `00:940F` | `EE 94` | `00` | `00:94EE` | `00:9402` | Later vertical contraction. |
| `03:B86F` | `77 B8` | `03` | `03:B877` | `03:B86C` | Seed. |
| `03:B871` | `16 B9` | `03` | `03:B916` | `03:B86C` | Expand X. |
| `03:B873` | `3C B9` | `03` | `03:B93C` | `03:B86C` | Expand Y. |
| `03:B875` | `65 B9` | `03` | `03:B965` | `03:B86C` | Countdown. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B557` | `033557` | `03:B883` | 7 | 1 | 1 | 7 | Direct channel-seven configuration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:95DC

Short wrapper shown for the word-A call at $9353.

```asm
; Source    M   X   Instruction       Interpretation
00:95DC  16   8   PHP               ; Preserve caller status including the M and X widths.
00:95DD  16   8   REP #$20
00:95DF  16   8   SEP #$10          ; Narrow indexes even when the caller had word indexes.
00:95E1  16   8   PHD
00:95E2  16   8   PEA $00DA         ; Absolute block address, independent of incoming D.
00:95E5  16   8   PLD
00:95E6  16   8   JSL $03B97C       ; The result registers survive both status restorations.
00:95EA  16   8   PLD               ; Restore original D. PLP then replaces its N/Z result.
00:95EB  16   8   PLP
```

### 00:95EC

Short return.

```asm
; Source    M   X   Instruction       Interpretation
00:95EC  16   8   RTS               ; RTS with original P, D and DBR. X/Y are results, zero-extended if restored to word width.
```

### 03:B97C

Caller-selected block. Shown for $95E6.

```asm
; Source    M   X   Instruction       Interpretation
03:B97C  16   8   PHP
03:B97D  16   8   SEP #$10          ; Guarantee byte indexes. $B984 establishes its own M width.
03:B97F  16   8   JSR $B984         ; Other long callers supply $0002 or $00D6. Direct short calls to $B984 also use $0D05.
03:B982  16   8   PLP               ; Discard the final TXA flags. Callers testing the count must compare again.
```

### 03:B983

Long return.

```asm
; Source    M   X   Instruction       Interpretation
03:B983  16   8   RTL               ; Return with the original status, D and bank.
```

### 03:B984

Raw service. Require byte indexes. Compare words and overwrite only completed bounds.

```asm
; Source    M   X   Instruction       Interpretation
03:B984  16   8   REP #$20
03:B986  16   8   LDX #$04          ; Start with all four bounds outstanding.
03:B988  16   8   LDY #$03          ; Reserve one prefix row unless top is zero or needs a split.
03:B98A  16   8   LDA $00
03:B98C  16   8   BEQ $03:B990      ; Zero is already complete and still counts as a clamp.
03:B98E  16   8   BPL $03:B993      ; Positive left remains unresolved.
03:B990  16   8   DEX
03:B991  16   8   STZ $00
03:B993  16   8   LDA $02
03:B995  16   8   CMP #$00FF
03:B998  16   8   BMI $03:B9A0      ; Only N from right minus $00FF is tested. Clamp $00FF through $80FE inclusive.
03:B99A  16   8   LDA #$00FF
03:B99D  16   8   STA $02
03:B99F  16   8   DEX
03:B9A0  16   8   LDA $04
03:B9A2  16   8   BEQ $03:B9A6
03:B9A4  16   8   BPL $03:B9A9      ; As for left, keep $0001 through $7FFF unchanged.
03:B9A6  16   8   STZ $04
03:B9A8  16   8   DEX
03:B9A9  16   8   LDA $06
03:B9AB  16   8   CMP #$00FF
03:B9AE  16   8   BMI $03:B9B6      ; Same wrapped comparison as right. An unclamped bottom at $80FF or above can leave nonzero B.
03:B9B0  16   8   LDA #$00FF
03:B9B3  16   8   STA $06
03:B9B5  16   8   DEX
03:B9B6  16   8   SEP #$20          ; Use the low bytes from this point on.
```

### 03:B9B8

No leading run.

```asm
; Source    M   X   Instruction       Interpretation
03:B9B8   8   8   LDA $04
03:B9BA   8   8   BNE $03:B9C0
03:B9BC   8   8   LDY #$00          ; A zero low byte skips both prefix writes, even if the word is nonzero.
03:B9BE   8   8   BRA $03:B9E1
```

### 03:B9C0

Leading outside runs.

```asm
; Source    M   X   Instruction       Interpretation
03:B9C0   8   8   CMP #$7F
03:B9C2   8   8   BCC $03:B9D6      ; Tops 1 through 126 use a single record.
03:B9C4   8   8   SEC
03:B9C5   8   8   SBC #$7F          ; Split at 127 inclusive. Exactly 127 leaves a zero count in the second record, a potential early terminator.
03:B9C7   8   8   STA $0955         ; Write the second count before the first.
03:B9CA   8   8   LDA #$FF
03:B9CC   8   8   STA $0956
03:B9CF   8   8   STZ $0957         ; The outside pair is $FF then $00.
03:B9D2   8   8   LDY #$06          ; Start the active run six bytes into the table.
03:B9D4   8   8   LDA #$7F
03:B9D6   8   8   STA $0952         ; First count is min(top low,127).
03:B9D9   8   8   LDA #$FF
03:B9DB   8   8   STA $0953
03:B9DE   8   8   STZ $0954
```

### 03:B9E1

Active runs.

```asm
; Source    M   X   Instruction       Interpretation
03:B9E1   8   8   LDA $06
03:B9E3   8   8   SEC
03:B9E4   8   8   SBC $04           ; Length is bottom minus top modulo 256. There is no extra row and no reversal guard.
03:B9E6   8   8   STA $0000         ; Absolute scratch byte, distinct from D+$00 in the reviewed callers.
03:B9E9   8   8   LDA $00
03:B9EB   8   8   STA $0953,Y       ; Store left and right before the count on every pass.
03:B9EE   8   8   LDA $02
03:B9F0   8   8   STA $0954,Y
03:B9F3   8   8   LDA #$7F
03:B9F5   8   8   CMP $0000
03:B9F8   8   8   BCS $03:BA0B      ; A remainder of 127 fits here, unlike the leading split.
03:B9FA   8   8   STA $0952,Y
03:B9FD   8   8   LDA $0000
03:BA00   8   8   SEC
03:BA01   8   8   SBC #$7F
03:BA03   8   8   STA $0000         ; Subtract 127 and repeat. Even 255 needs only three active records.
03:BA06   8   8   INY
03:BA07   8   8   INY
03:BA08   8   8   INY
03:BA09   8   8   BRA $03:B9E9
```

### 03:BA0B

Trailing run and terminator.

```asm
; Source    M   X   Instruction       Interpretation
03:BA0B   8   8   LDA $0000
03:BA0E   8   8   STA $0952,Y       ; Write the final active count even when zero.
03:BA11   8   8   LDA $06
03:BA13   8   8   CMP #$FF
03:BA15   8   8   BEQ $03:BA29      ; Bottom low $FF omits the closing outside run.
03:BA17   8   8   INY
03:BA18   8   8   INY
03:BA19   8   8   INY
03:BA1A   8   8   LDA #$FF
03:BA1C   8   8   STA $0953,Y
03:BA1F   8   8   LDA #$00
03:BA21   8   8   STA $0954,Y
03:BA24   8   8   LDA #$01
03:BA26   8   8   STA $0952,Y       ; Otherwise append one row with the outside pair.
03:BA29   8   8   INY
03:BA2A   8   8   INY
03:BA2B   8   8   INY
03:BA2C   8   8   LDA #$00
03:BA2E   8   8   STA $0952,Y       ; A single zero byte terminates the list. Nothing clears the old suffix.
03:BA31   8   8   TXA               ; A low and N/Z from X, C from comparing bottom low with $FF, V from the last subtraction.
03:BA32   8   8   RTS               ; Raw return in byte widths with Y the terminator offset and B the high byte of normalized bottom. D and DBR survive.
```

### 00:9340

First custom block, after installing channel seven.

```asm
; Source    M   X   Instruction       Interpretation
00:9340   8   8   REP #$20
00:9342  16   8   STZ $DA           ; Left zero.
00:9344  16   8   LDA #$00FF
00:9347  16   8   STA $DC           ; Right 255.
00:9349  16   8   LDA #$0040
00:934C  16   8   STA $DE           ; Top 64.
00:934E  16   8   LDA #$009F
00:9351  16   8   STA $E0           ; Bottom 159. Active length 95.
00:9353  16   8   JSR $95DC         ; X returns two.
00:9356  16   8   SEP #$20
00:9358   8   8   JMP $8669         ; Proceed to the existing transition installer.
```

### 00:93E0

Byte-A use of the same wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:93E0   8   8   LDA #$04
00:93E2   8   8   STA $00C1
00:93E5   8   8   JSR $95DC         ; No new bounds written at this site.
00:93E8   8   8   SEP #$20
```

### 00:944A

Two rebuilds during one dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:944A   8   8   JSR $95DC         ; Use the existing block before resetting the edges.
00:944D   8   8   LDA #$17
00:944F   8   8   STA $00C1
00:9452   8   8   STZ $1F2B
00:9455   8   8   REP #$20
00:9457  16   8   LDA #$0100
00:945A  16   8   STA $1E78
00:945D  16   8   LDA #$0480
00:9460  16   8   STA $09E0
00:9463  16   8   STZ $DA
00:9465  16   8   LDA #$00FF
00:9468  16   8   STA $DC
00:946A  16   8   LDA #$0070
00:946D  16   8   STA $DE           ; Top 112.
00:946F  16   8   INC A
00:9470  16   8   STA $E0           ; Bottom 113.
00:9472  16   8   JSR $95DC         ; Second rebuild writes a one-row active span.
00:9475  16   8   SEP #$20
```

### 00:9400

Phase table.

```asm
; Source    M   X   Instruction       Interpretation
00:9400   8   8   LDX $3B
00:9402   8   8   JMP ($9405,X)     ; Offset four selects expansion. Offset ten selects the later bottom-edge change.
```

### 00:947B

Expand from the center.

```asm
; Source    M   X   Instruction       Interpretation
00:947B   8   8   REP #$20
00:947D  16   8   JSR $95DC         ; Build before changing the edges. The first visit repeats the seeded one-row span.
00:9480  16   8   LDA $DE
00:9482  16   8   CMP #$0018
00:9485  16   8   BEQ $00:9491      ; Top progresses 112, 110, ... , 24. On visit 45 the length is 177.
00:9487  16   8   DEC $DE           ; Move the top up by two.
00:9489  16   8   DEC $DE
00:948B  16   8   INC $E0           ; Move the bottom down by two.
00:948D  16   8   INC $E0
00:948F  16   8   BRA $00:94A3
```

### 00:9491

Final expansion visit.

```asm
; Source    M   X   Instruction       Interpretation
00:9491   8   8   SEP #$20
00:9493   8   8   INC $3B
00:9495   8   8   INC $3B           ; Advance $3B by two.
00:9497   8   8   LDA #$03
00:9499   8   8   STA $00CA
00:949C   8   8   STZ $D9
00:949E   8   8   STZ $D8           ; Reset the two adjacent timer bytes.
00:94A0   8   8   INC $1F55         ; Start the next interval.
00:94A3   8   8   SEP #$20
00:94A5   8   8   RTS
```

### 00:94F9

Later contraction.

```asm
; Source    M   X   Instruction       Interpretation
00:94F9   8   8   REP #$20
00:94FB  16   8   LDA $E0
00:94FD  16   8   CMP #$009F
00:9500  16   8   BEQ $00:9509      ; Stop at bottom 159.
00:9502  16   8   DEC $E0           ; Decrement before the table rebuild this time.
00:9504  16   8   JSR $95DC         ; Starting at 201 gives 42 writes and a separate completion visit.
00:9507  16   8   BRA $00:94E6
```

### 00:9509

Stop rebuilding.

```asm
; Source    M   X   Instruction       Interpretation
00:9509   8   8   SEP #$20
00:950B   8   8   INC $3B
00:950D   8   8   INC $3B           ; Advance $3B after reaching the target.
00:950F   8   8   LDA #$51
00:9511   8   8   JSL $00E97B
00:9515   8   8   BRA $00:94E6
```

### 07:B325

Carry Arm supplies an independent block.

```asm
; Source    M   X   Instruction       Interpretation
07:B325   8   8   REP #$20
07:B327  16   8   LDA $34
07:B329  16   8   STA $0973         ; Record the complete screen Y word.
07:B32C  16   8   LDA $1E60
07:B32F  16   8   STA $0976         ; Record camera top separately.
07:B332  16   8   STZ $0002
07:B335  16   8   LDA #$00FF
07:B338  16   8   STA $0004
07:B33B  16   8   LDA $34
07:B33D  16   8   AND #$00FF        ; Only the low byte enters the top calculation.
07:B340  16   8   STA $0006
07:B343  16   8   LDA #$0060
07:B346  16   8   SEC
07:B347  16   8   SBC $0006         ; Top is 96 minus the screen Y byte. A negative result clamps to zero.
07:B34A  16   8   STA $0006
07:B34D  16   8   LDA #$006E
07:B350  16   8   STA $0008         ; Bottom always 110.
07:B353  16   8   PHD
07:B354  16   8   PEA $0002
07:B357  16   8   PLD               ; D becomes two.
07:B358  16   8   JSL $03B97C       ; A long call, skipping the bank-zero wrapper.
07:B35C  16   8   PLD               ; Restore the arena slot.
07:B35D  16   8   SEP #$20
07:B35F   8   8   RTS
```

### 03:B867

Stage-zero dedicated actor after submission.

```asm
; Source    M   X   Instruction       Interpretation
03:B867   8   8   STZ $1F36
03:B86A   8   8   LDX $03
03:B86C   8   8   JMP ($B86F,X)     ; D=$0CC8. The prior checkpoint review traces substep six to progression five.
```

### 03:B877

Substep zero.

```asm
; Source    M   X   Instruction       Interpretation
03:B877   8   8   REP #$30
03:B879  16  16   PHB
03:B87A  16  16   LDX #$B557
03:B87D  16  16   LDY #$08D1
03:B880  16  16   LDA #$0006
03:B883  16  16   MVN $06,$00       ; Same channel-seven descriptor as $00:9571, targeting $2126 and $2127.
03:B886  16  16   PLB
03:B887  16  16   SEP #$20
03:B889   8  16   JSL $048C86
03:B88D   8  16   INC $03
03:B88F   8  16   INC $03           ; Advance before setting up the coordinates.
```

### 03:B8BF

Create the initial narrow region.

```asm
; Source    M   X   Instruction       Interpretation
03:B8BF   8   8   REP #$30
03:B8C1  16  16   LDX $0C           ; Use the low-RAM source pointer.
03:B8C3  16  16   LDA $0005,X
03:B8C6  16  16   AND #$00FF
03:B8C9  16  16   STA $3D           ; Left from integer X low.
03:B8CB  16  16   INC A
03:B8CC  16  16   STA $3F           ; Right from that value plus one.
03:B8CE  16  16   LDA $0008,X
03:B8D1  16  16   AND #$00FF
03:B8D4  16  16   STA $43           ; Bottom from integer Y low.
03:B8D6  16  16   DEC A
03:B8D7  16  16   STA $41           ; Top from that value minus one.
03:B8D9  16  16   SEP #$20
03:B8DB   8  16   JSL $02D8A7
03:B8DF   8  16   BNE $03:B908      ; A failed allocation skips the companion writes but still calls the region helper.
```

### 03:B908

Rejoin after the companion attempt.

```asm
; Source    M   X   Instruction       Interpretation
03:B908  16  16   REP #$20
03:B90A  16  16   SEP #$10
03:B90C  16   8   PHD
03:B90D  16   8   PEA $0D05
03:B910  16   8   PLD               ; D now points to the four words at slot +$3D.
03:B911  16   8   JSR $B984         ; Build once without testing the result.
```

### 03:B914

Recover the actor.

```asm
; Source    M   X   Instruction       Interpretation
03:B914   8   8   PLD               ; Raw helper returned byte A.
03:B915   8   8   RTL
```

### 03:B916

Substep two.

```asm
; Source    M   X   Instruction       Interpretation
03:B916   8   8   REP #$20
03:B918  16   8   LDA $3D
03:B91A  16   8   SEC
03:B91B  16   8   SBC #$0004
03:B91E  16   8   STA $3D           ; Left decreases by four.
03:B920  16   8   LDA $3F
03:B922  16   8   CLC
03:B923  16   8   ADC #$0004
03:B926  16   8   STA $3F           ; Right increases by four.
03:B928  16   8   PHD
03:B929  16   8   PEA $0D05
03:B92C  16   8   PLD
03:B92D  16   8   JSR $B984         ; Rebuild after both writes.
```

### 03:B930

Test remaining count.

```asm
; Source    M   X   Instruction       Interpretation
03:B930   8   8   PLD
03:B931   8   8   SEP #$20
03:B933   8   8   CMP #$03
03:B935   8   8   BPL $03:B93B      ; Stay while X is three or four. Any two completed bounds suffice, including vertical bounds already clamped.
03:B937   8   8   INC $03
03:B939   8   8   INC $03           ; Advance to substep four.
03:B93B   8   8   RTL
```

### 03:B93C

Substep four.

```asm
; Source    M   X   Instruction       Interpretation
03:B93C   8   8   REP #$20
03:B93E  16   8   LDA $41
03:B940  16   8   SEC
03:B941  16   8   SBC #$0004
03:B944  16   8   STA $41           ; Decrease top by four.
03:B946  16   8   LDA $43
03:B948  16   8   CLC
03:B949  16   8   ADC #$0004
03:B94C  16   8   STA $43           ; Increase bottom by four.
03:B94E  16   8   PHD
03:B94F  16   8   PEA $0D05
03:B952  16   8   PLD
03:B953  16   8   JSR $B984         ; Rebuild after moving the vertical edges.
```

### 03:B956

All four bounds must now be complete.

```asm
; Source    M   X   Instruction       Interpretation
03:B956   8   8   PLD
03:B957   8   8   SEP #$30
03:B959   8   8   TXA               ; Refresh Z from the returned X after PLD.
03:B95A   8   8   BNE $03:B964      ; A nonzero count leaves this substep in place.
03:B95C   8   8   INC $03
03:B95E   8   8   INC $03
03:B960   8   8   LDA #$F0
03:B962   8   8   STA $3C           ; Start the 240-visit wait on the zero-result visit.
03:B964   8   8   RTL
```

### 00:AC03

Second bank-zero block.

```asm
; Source    M   X   Instruction       Interpretation
00:AC03  16  16   PHD
00:AC04  16  16   PEA $00D6
00:AC07  16  16   PLD               ; D=$00D6, four bytes earlier than the short-wrapper block.
00:AC08  16  16   LDA #$0038
00:AC0B  16  16   STA $00
00:AC0D  16  16   LDA #$00C8
00:AC10  16  16   STA $02
00:AC12  16  16   LDA #$0020
00:AC15  16  16   STA $04
00:AC17  16  16   LDA #$007F
00:AC1A  16  16   STA $06
00:AC1C  16  16   JSL $03B97C       ; Initial left, right, top and bottom are 56, 200, 32 and 127. The long wrapper restores word indexes.
```

### 00:ACE1

Translate horizontally.

```asm
; Source    M   X   Instruction       Interpretation
00:ACE1  16   8   PHD
00:ACE2  16   8   PEA $00D6
00:ACE5  16   8   PLD
00:ACE6  16   8   DEC $00           ; Both X bounds decrease by one.
00:ACE8  16   8   DEC $02
00:ACEA  16   8   LDA $00
00:ACEC  16   8   BNE $00:ACFC      ; Word A on the taken branch. Reaching zero selects byte A before the long call.
00:ACEE  16   8   SEP #$20
00:ACF0   8   8   INC $09E6
00:ACF3   8   8   INC $0CCB
00:ACF6   8   8   INC $00D4
00:ACF9   8   8   INC $00D4
00:ACFC   8   8   JSL $03B97C       ; Both widths are valid because $B984 starts with REP #$20.
00:AD00   8   8   PLD
00:AD01   8   8   RTS
```

### 00:AD20

Rebuild twice around a count test.

```asm
; Source    M   X   Instruction       Interpretation
00:AD20  16   8   PHD
00:AD21  16   8   PEA $00D6
00:AD24  16   8   PLD
00:AD25  16   8   INC $02
00:AD27  16   8   INC $02           ; Right increases by two.
00:AD29  16   8   LDA $09CB
00:AD2C  16   8   AND #$0003
00:AD2F  16   8   BNE $00:AD3C      ; Only each fourth counter phase updates Y.
00:AD31  16   8   DEC $04
00:AD33  16   8   LDA $06
00:AD35  16   8   CMP #$009F
00:AD38  16   8   BPL $00:AD3C
00:AD3A  16   8   INC $06
00:AD3C  16   8   JSL $03B97C       ; The return count is a word for the documented in-range bottom.
00:AD40  16   8   CMP #$0001
00:AD43  16   8   BNE $00:AD51      ; Skip the progression writes unless only one edge remains outstanding.
00:AD45  16   8   SEP #$20
00:AD47   8   8   INC $00D4
00:AD4A   8   8   INC $00D4
00:AD4D   8   8   JSL $07FDD6
00:AD51   8   8   JSL $03B97C       ; Repeat the call also on the skipped path, which retains word A.
00:AD55   8   8   PLD
00:AD56   8   8   RTS
```

### 00:B050

Vertical closure.

```asm
; Source    M   X   Instruction       Interpretation
00:B050   8   8   REP #$20
00:B052  16   8   LDA $DA
00:B054  16   8   CLC
00:B055  16   8   ADC #$0004
00:B058  16   8   STA $DA           ; Increase top by four.
00:B05A  16   8   LDA $DC
00:B05C  16   8   SEC
00:B05D  16   8   SBC #$0004
00:B060  16   8   STA $DC           ; Decrease bottom by four.
00:B062  16   8   CMP $DA
00:B064  16   8   BMI $00:B069      ; A negative difference skips the update. Equality still reaches it.
00:B066  16   8   JMP $AF1D
```

### 00:AF1D

Closure tail shown with incoming word A.

```asm
; Source    M   X   Instruction       Interpretation
00:AF1D  16   8   PHD
00:AF1E  16   8   PEA $00D6
00:AF21  16   8   PLD
00:AF22  16   8   JSL $03B97C       ; Use $00D6 and restore D explicitly.
00:AF26  16   8   PLD
00:AF27  16   8   SEP #$20
00:AF29   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArm.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp.Tests/X3CarryArmReviewTests.cs`

## Open questions

- Regression. Test prefix heights 126, 127 and 128, zero and inverted spans, all sixteen clamp combinations, and right or bottom at $80FE and $80FF. Confirm the first zero count separately from the last terminator. Keep the unmodified suffix and compare raw flags against both wrappers.
- For a synthetic dedicated actor seeded from (128,112), substep two takes 32 visits and substep four takes 36. Verify the countdown is still 240 when all bounds first clamp. An already clamped vertical edge can satisfy the horizontal count test early. Measure which coordinates occur during actual progression.
- CarryArmEncounter tracks ScreenY through the low-byte thresholds. CarryArm.DispatchArena has no PrepareScreen branch that generates these row triplets. Test the aperture separately from camera bounds using $0973, $0976, $0952 and the active table after NMI. Actual HDMA truncation at an early zero count and compositing remain unmeasured.
