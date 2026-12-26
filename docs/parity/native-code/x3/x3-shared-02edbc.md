# X3 — Maoh impact reads ten map cells and commits eleven

$02:EDBC (headerless file offset $016DBC). On a qualifying first hold visit the X3 leader samples ten words in two rows, copies each to two WRAM buffers, then edits only the first buffer. Its commit loop runs eleven times. Offset $28 into the coordinate stream aliases the first two delay and script pairs at $06:CE45. Treated as signed words these add $0A78 and $0C0A. The eleventh ID comes from $7F:CDC4, outside the words populated here. A CPU probe with a sentinel and real map services confirms that final write even when every display request is clipped. This establishes an access pattern. Its purpose and visible consequences remain open.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Leader D | +$3A | 1 | Hold timer. The first decrement follows any map work. | `02:ECD4`, `02:ECD8`, `02:ECE9` |
| Leader D | +$2B | 1 | Contact flags, bit two required. | `02:ECE0`, `02:ECE2` |
| Leader D | +$35 | 1 | Byte offset into word buffers. Ends at $14 after sampling and $16 after commit. | `02:EDC2`, `02:EE1A`, `02:EF1A`, `02:EF55` |
| Leader D | +$36 | 1 | Byte offset into four-byte records. Ends at $28 then $2C. | `02:EDC4`, `02:EDDD`, `02:EF1C`, `02:EF4F` |
| Long WRAM | $7F:CDA2 | 4 | Two camera correction words used in both passes. | `02:EDF1`, `02:EDF6`, `02:EF25`, `02:EF2A` |
| Long WRAM | $7F:CDB0 | 20 | Lower row ordered right to left then upper row left to right. Only the inner three lower cells can change. | `02:EE10`, `02:EE34`, `02:EE7C`, `02:EEA5`, `02:EEB5`, `02:EF3A` |
| Long WRAM | $7F:CDC4 | 2 | Eleventh commit source. No write to this word by the ten-cell sampling pass. | `02:EF3A`, `02:EF57` |
| Long WRAM | $7F:CDD0 | 20 | Parallel copy of the original ten words. | `02:EE14` |
| Low WRAM | $0000 | 4 | World X and Y words supplied to all three downstream services. | `02:EDFE`, `02:EE07`, `02:EF2E`, `02:EF37` |
| Low WRAM | $0008 | 2 | Map ID supplied to the writer. | `02:EF3E`, `02:EF41` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:ECE7` | `BC ED` | `02` | `02:EDBC` | `02:ECE6` | First hold operation. |
| `02:EDD5` | `EC ED` | `02` | `02:EDEC` | `02:EDD4` | Sample one position. |
| `02:EDE4` | `1D EE` | `02` | `02:EE1D` | `02:EDE3` | Rewrite the two rows. |
| `02:EDE7` | `14 EF` | `02` | `02:EF14` | `02:EDE6` | Commit loop. |
| `02:EE0B` | `F3 BE 04` | encoded | `04:BEF3` | `02:EE0A` | Read map. |
| `02:EF42` | `C0 BE 04` | encoded | `04:BEC0` | `02:EF41` | Write map. |
| `02:EF46` | `6C BB 00` | encoded | `00:BB6C` | `02:EF45` | Clipped refresh. |
| `02:EB82` | `67 B9 04` | encoded | `04:B967` | `02:EB81` | Separate script selection. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CE1D` | `034E1D` | `02:EDC8`, `02:EDCE` | 10 | 4 | 2 + 2 | 40 | The ten X/Y pairs consumed during sampling. |
| `06:CE1D` | `034E1D` | `02:EF1E`, `02:EF31` | 11 | 4 | 2 + 2 | 44 | The longer write pass includes the next four bytes. |
| `06:CE45` | `034E45` | `02:EB79`, `02:EB7E` | 8 | 2 | 1 + 1 | 16 | Eight exit pairs for the established part subtypes. The first two overlap the last commit offsets. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:ECD4

Entry from Maoh leader phase six. D points to the leader, DBR=$06, M8/X8, decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
02:ECD4   8   8   LDA $3A
02:ECD6   8   8   CMP #$3C
02:ECD8   8   8   BNE $02:ECE9      ; Only the visit that starts at 60 is eligible.
02:ECDA   8   8   LDA $08
02:ECDC   8   8   CMP #$82          ; Unsigned low byte of Y. The high byte is ignored by this gate.
02:ECDE   8   8   BCS $02:ECE9
02:ECE0   8   8   LDA $2B
02:ECE2   8   8   BIT #$04          ; Require contact bit two.
02:ECE4   8   8   BEQ $02:ECE9
02:ECE6   8   8   JSR $EDBC         ; Execute the full map operation before decrementing the timer.
02:ECE9   8   8   DEC $3A
02:ECEB   8   8   BNE $02:ED0E      ; The earlier actor review covers reversal at expiry.
```

### 02:EDBC

Capture ten old IDs before any commit.

```asm
; Source    M   X   Instruction       Interpretation
02:EDBC   8   8   REP #$20          ; Word A for signed offsets and map IDs. Keep index registers narrow.
02:EDBE  16   8   SEP #$10
02:EDC0  16   8   LDX #$00
02:EDC2  16   8   STX $35           ; Start the buffered word offset and coordinate record offset at zero.
02:EDC4  16   8   STX $36
02:EDC6  16   8   LDY #$00
02:EDC8  16   8   LDA $CE1D,Y       ; First five X offsets descend +32 to −32. Last five ascend −32 to +32.
02:EDCB  16   8   STA $0000
02:EDCE  16   8   LDA $CE1F,Y       ; Y offsets are +20 on the descending row and +4 on the ascending row.
02:EDD1  16   8   STA $0002
02:EDD4  16   8   JSR $EDEC
02:EDD7  16   8   LDY $36           ; Recover Y from the leader. The map service consumes registers.
02:EDD9  16   8   INY
02:EDDA  16   8   INY
02:EDDB  16   8   INY
02:EDDC  16   8   INY
02:EDDD  16   8   STY $36
02:EDDF  16   8   CPY #$28          ; Byte offsets zero through $24 in steps of four give ten reads.
02:EDE1  16   8   BMI $02:EDC8
02:EDE3  16   8   JSR $EE1D         ; Transform the working copy.
02:EDE6  16   8   JSR $EF14         ; Write the results and request refresh after each write.
02:EDE9  16   8   SEP #$20
02:EDEB   8   8   RTS               ; M8/X8 restored. X=$16, Y=$2C, C and Z set, N clear from the final CPX. A and V depend on the downstream work. D and DBR unchanged.
```

### 02:EDEC

Compute one sample and duplicate it.

```asm
; Source    M   X   Instruction       Interpretation
02:EDEC  16   8   REP #$20
02:EDEE  16   8   LDA $05
02:EDF0  16   8   CLC
02:EDF1  16   8   ADC $7FCDA2       ; Adjusted X = leader X + foreground low nine − background low eight + delta X, modulo 65536.
02:EDF5  16   8   SEC
02:EDF6  16   8   SBC $7FCDA4
02:EDFA  16   8   CLC
02:EDFB  16   8   ADC $0000
02:EDFE  16   8   STA $0000
02:EE01  16   8   LDA $08
02:EE03  16   8   CLC
02:EE04  16   8   ADC $0002         ; Add delta Y to the unmodified integer Y.
02:EE07  16   8   STA $0002
02:EE0A  16   8   JSL $04BEF3       ; Read the map ID through the scene index and bank $7E cell map.
02:EE0E  16   8   LDX $35
02:EE10  16   8   STA $7FCDB0,X     ; Working copy.
02:EE14  16   8   STA $7FCDD0,X     ; Original copy, unchanged during filtering and commit.
02:EE18  16   8   INX
02:EE19  16   8   INX
02:EE1A  16   8   STX $35           ; Advance by one word.
02:EE1C  16   8   RTS
```

### 02:EE1D

Filter the upper row and classify the lower center.

```asm
; Source    M   X   Instruction       Interpretation
02:EE1D  16   8   REP #$20
02:EE1F  16   8   LDX #$12          ; Walk offsets $12,$10,$0E,$0C,$0A, the five upper cells.
02:EE21  16   8   LDA $7FCDB0,X
02:EE25  16   8   BEQ $02:EE38
02:EE27  16   8   CMP #$0123        ; Only $0123 and $0124 become zero here.
02:EE2A  16   8   BEQ $02:EE31
02:EE2C  16   8   CMP #$0124
02:EE2F  16   8   BNE $02:EE38
02:EE31  16   8   LDA #$0000
02:EE34  16   8   STA $7FCDB0,X
02:EE38  16   8   DEX
02:EE39  16   8   DEX
02:EE3A  16   8   CPX #$0A
02:EE3C  16   8   BPL $02:EE21      ; Continue while the unsigned offsets in this small range are at least ten.
02:EE3E  16   8   LDA $7FCDB4       ; Lower center. Zero, $F0 or $F1 preserve the entire lower row.
02:EE42  16   8   BEQ $02:EE4E
02:EE44  16   8   CMP #$00F0
02:EE47  16   8   BEQ $02:EE4E
02:EE49  16   8   CMP #$00F1
02:EE4C  16   8   BNE $02:EE4F
02:EE4E  16   8   RTS               ; Upper edits still stand on this early return.
```

### 02:EE4F

Lower-center choice.

```asm
; Source    M   X   Instruction       Interpretation
02:EE4F  16   8   CMP #$0127        ; $0127, $0019 and $00B0 choose replacement $00F0.
02:EE52  16   8   BEQ $02:EE60
02:EE54  16   8   CMP #$0019
02:EE57  16   8   BEQ $02:EE60
02:EE59  16   8   CMP #$00B0
02:EE5C  16   8   BEQ $02:EE60
02:EE5E  16   8   BRA $02:EEBA      ; Other eligible IDs choose $00F1.
```

### 02:EE60

Center $00F0, right neighbor.

```asm
; Source    M   X   Instruction       Interpretation
02:EE60  16   8   LDA $7FCDB2       ; Skip zero and both center marker IDs.
02:EE64  16   8   BEQ $02:EE89
02:EE66  16   8   CMP #$00F0
02:EE69  16   8   BEQ $02:EE89
02:EE6B  16   8   CMP #$00F1
02:EE6E  16   8   BEQ $02:EE89
02:EE70  16   8   LDA $7FCDB0       ; Examine the outside cell on the same side. Only the exact chosen center ID selects the join value.
02:EE74  16   8   CMP #$00F0
02:EE77  16   8   BEQ $02:EE82
02:EE79  16   8   LDA #$0018        ; Ordinary replacement $0018.
02:EE7C  16   8   STA $7FCDB2       ; Word update of the inner neighbor.
02:EE80  16   8   BRA $02:EE89
```

### 02:EE82

Join to an existing outside marker.

```asm
; Source    M   X   Instruction       Interpretation
02:EE82  16   8   LDA #$004D        ; Use $004D on either side.
02:EE85  16   8   STA $7FCDB2
```

### 02:EE89

Center $00F0, left neighbor.

```asm
; Source    M   X   Instruction       Interpretation
02:EE89  16   8   LDA $7FCDB6       ; Skip zero and both center marker IDs.
02:EE8D  16   8   BEQ $02:EEB2
02:EE8F  16   8   CMP #$00F0
02:EE92  16   8   BEQ $02:EEB2
02:EE94  16   8   CMP #$00F1
02:EE97  16   8   BEQ $02:EEB2
02:EE99  16   8   LDA $7FCDB8       ; Examine the outside cell on the same side. Only the exact chosen center ID selects the join value.
02:EE9D  16   8   CMP #$00F0
02:EEA0  16   8   BEQ $02:EEAB
02:EEA2  16   8   LDA #$00AF        ; Ordinary replacement $00AF.
02:EEA5  16   8   STA $7FCDB6       ; Word update of the inner neighbor.
02:EEA9  16   8   BRA $02:EEB2
```

### 02:EEAB

Join to an existing outside marker.

```asm
; Source    M   X   Instruction       Interpretation
02:EEAB  16   8   LDA #$004D        ; Use $004D on either side.
02:EEAE  16   8   STA $7FCDB6
```

### 02:EEB2

Update the center last.

```asm
; Source    M   X   Instruction       Interpretation
02:EEB2  16   8   LDA #$00F0        ; Commit $00F0 to the working center.
02:EEB5  16   8   STA $7FCDB4
02:EEB9  16   8   RTS
```

### 02:EEBA

Center $00F1, right neighbor.

```asm
; Source    M   X   Instruction       Interpretation
02:EEBA  16   8   LDA $7FCDB2       ; Skip zero and both center marker IDs.
02:EEBE  16   8   BEQ $02:EEE3
02:EEC0  16   8   CMP #$00F0
02:EEC3  16   8   BEQ $02:EEE3
02:EEC5  16   8   CMP #$00F1
02:EEC8  16   8   BEQ $02:EEE3
02:EECA  16   8   LDA $7FCDB0       ; Examine the outside cell on the same side. Only the exact chosen center ID selects the join value.
02:EECE  16   8   CMP #$00F1
02:EED1  16   8   BEQ $02:EEDC
02:EED3  16   8   LDA #$00B0        ; Ordinary replacement $00B0.
02:EED6  16   8   STA $7FCDB2       ; Word update of the inner neighbor.
02:EEDA  16   8   BRA $02:EEE3
```

### 02:EEDC

Join to an existing outside marker.

```asm
; Source    M   X   Instruction       Interpretation
02:EEDC  16   8   LDA #$004D        ; Use $004D on either side.
02:EEDF  16   8   STA $7FCDB2
```

### 02:EEE3

Center $00F1, left neighbor.

```asm
; Source    M   X   Instruction       Interpretation
02:EEE3  16   8   LDA $7FCDB6       ; Skip zero and both center marker IDs.
02:EEE7  16   8   BEQ $02:EF0C
02:EEE9  16   8   CMP #$00F0
02:EEEC  16   8   BEQ $02:EF0C
02:EEEE  16   8   CMP #$00F1
02:EEF1  16   8   BEQ $02:EF0C
02:EEF3  16   8   LDA $7FCDB8       ; Examine the outside cell on the same side. Only the exact chosen center ID selects the join value.
02:EEF7  16   8   CMP #$00F1
02:EEFA  16   8   BEQ $02:EF05
02:EEFC  16   8   LDA #$0019        ; Ordinary replacement $0019.
02:EEFF  16   8   STA $7FCDB6       ; Word update of the inner neighbor.
02:EF03  16   8   BRA $02:EF0C
```

### 02:EF05

Join to an existing outside marker.

```asm
; Source    M   X   Instruction       Interpretation
02:EF05  16   8   LDA #$004D        ; Use $004D on either side.
02:EF08  16   8   STA $7FCDB6
```

### 02:EF0C

Update the center last.

```asm
; Source    M   X   Instruction       Interpretation
02:EF0C  16   8   LDA #$00F1        ; Commit $00F1 to the working center.
02:EF0F  16   8   STA $7FCDB4
02:EF13  16   8   RTS
```

### 02:EF14

Recompute positions and commit eleven entries.

```asm
; Source    M   X   Instruction       Interpretation
02:EF14  16   8   REP #$20
02:EF16  16   8   LDX #$00
02:EF18  16   8   LDY #$00
02:EF1A  16   8   STX $35           ; Reset both byte cursors.
02:EF1C  16   8   STX $36
02:EF1E  16   8   LDA $CE1D,Y       ; The final Y=$28 fetches $0A78 from $06:CE45.
02:EF21  16   8   CLC
02:EF22  16   8   ADC $05
02:EF24  16   8   CLC
02:EF25  16   8   ADC $7FCDA2
02:EF29  16   8   SEC               ; Same modular X correction as the read pass.
02:EF2A  16   8   SBC $7FCDA4
02:EF2E  16   8   STA $0000
02:EF31  16   8   LDA $CE1F,Y       ; The final Y=$28 fetches $0C0A from $06:CE47.
02:EF34  16   8   CLC
02:EF35  16   8   ADC $08
02:EF37  16   8   STA $0002
02:EF3A  16   8   LDA $7FCDB0,X     ; The last X=$14 fetches the preexisting word at $7F:CDC4.
02:EF3E  16   8   STA $0008
02:EF41  16   8   JSL $04BEC0       ; Write the new ID to the map unconditionally.
02:EF45  16   8   JSL $00BB6C       ; Clipping affects the display request only. The map has already changed.
02:EF49  16   8   LDY $36
02:EF4B  16   8   INY
02:EF4C  16   8   INY
02:EF4D  16   8   INY
02:EF4E  16   8   INY
02:EF4F  16   8   STY $36           ; Four more bytes in the coordinate stream.
02:EF51  16   8   LDX $35
02:EF53  16   8   INX
02:EF54  16   8   INX
02:EF55  16   8   STX $35           ; Two more bytes in the working buffer.
02:EF57  16   8   CPX #$16          ; The bound $16 admits the extra word at byte offset $14.
02:EF59  16   8   BMI $02:EF1E
02:EF5B  16   8   RTS               ; Final CPX compares equal. Both offsets have advanced beyond the last consumed fields.
```

### 02:EB73

Independent use of the overlapping bytes by the existing exit sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:EB73   8   8   LDA $0B
02:EB75   8   8   AND #$0F
02:EB77   8   8   ASL A             ; Double the low subtype nibble.
02:EB78   8   8   TAX
02:EB79   8   8   LDA $CE45,X       ; Delay bytes $78 and $0A at offsets zero and two.
02:EB7C   8   8   STA $3A
02:EB7E   8   8   LDA $CE46,X       ; Scripts $0A and $0C in the two adjacent bytes.
02:EB81   8   8   JML $04B967
```

## Sources

- `docs/parity/native-code/x3/x3-actor-50.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-service-01e317.md`
- `docs/parity/native-code/x3/x3-pool-f49b-06.md`
- `XSharp/Engine/Entities/Logical/MapPatch.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`

## Open questions

- Regression. With leader ($1AB0,$0130), camera correction +$30 and synthetic scene indices, the extra point is ($2558,$0D3A). Seed $7F:CDC4 with $D00D. Check the concrete map word, unchanged original copy, exact call counts, clipped queue and subsequent ineligible visit. Vary center, neighboring exceptions and the two upper clear IDs separately.
- MapPatch.Write validates every reference and discards out-of-layout coordinates. CameraEventSpawner reserves X3 enemy slots. Neither operation demonstrates the leader’s independent bank $7E scene lookup for the eleventh point. Before constraining it to ten cells, trace that word and the actual scene index in the introduction stage.
- The fixture uses synthetic map words and scene indices. A write to an unrelated live scene, a harmless write to unused storage and a deliberately reserved operation remain hypotheses. No origin for the extra buffer value or player-visible consequence is established.
