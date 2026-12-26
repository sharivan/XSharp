# X3 — Trapper scanner script cache, turns and alarm heading

$01:FCB5 (headerless file offset $00FCB5). Effect $2D role zero compares a raw parent action with its cached byte before any script or direction change. The angle is sampled only on entry into alarm action $10. Supported rows 0, 1 and 2 select the same center scripts as initialization. Actions $08 and $0E each reverse orientation once. Action $12 sets category $0C and clears orientation without installing a new script. This expands the X3 Trapper linkage review. D points to the effect, DBR=$06, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect D | +$1E | 2 | Parent near pointer. This path checks liveness and main phase, without checking type or generation. | `01:FC5A`, `01:FCB7`, `01:FCE3` |
| Parent | +$02 | 1 | Raw action before refresh and before the script tick. | `01:FCB9`, `01:FC7C` |
| Parent | +$35 | 1 | Alarm heading read only after a qualifying change. | `01:FCE5` |
| Effect D | +$1D | 1 | Cached action. Independent of the current angle. | `01:FB9F`, `01:FCBE`, `01:FCC2` |
| Effect D | +$0B | 1 | Row with ignored inversion flag for these lookups. | `01:FB87`, `01:FCD7`, `01:FD0D` |
| Effect D | +$10 | 2 | Saved and live orientation. A turn synchronizes both. Closing clears bit 6 separately. | `01:FCD2`, `01:FCD4`, `01:FD06`, `01:FD08` |
| Effect D | +$12 | 1 | Category four on script installation or $0C on closing. | `01:FB85`, `01:FCCE`, `01:FD2C` |
| Low WRAM | $0000 | 1 | Row displacement for the alarm lookup. | `01:FCDE`, `01:FCEE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:FB9C` | `67 B9 04` | encoded | `04:B967` | `01:FB9B` | Initial selector. |
| `01:FC6B` | `B5 FC` | `01` | `01:FCB5` | `01:FC6A` | Refresh on change. |
| `01:FC75` | `36 D6 02` | encoded | `02:D636` | `01:FC74` | Conditional camera submission. |
| `01:FC86` | `4A B9 04` | encoded | `04:B94A` | `01:FC85` | Ordinary script tick. |
| `01:FD27` | `67 B9 04` | encoded | `04:B967` | `01:FD26` | Changed selector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB13` | `035B13` | `01:FD23` | 24 | 1 | 1 | 24 | Three rows of eight ordinary action selectors. |
| `06:DBA7` | `035BA7` | `01:FCF2` | 5 | 1 | 1 | 5 | Row 0, only angles 14 through 18. |
| `06:DBAF` | `035BAF` | `01:FCF2` | 5 | 1 | 1 | 5 | Operand `06:DBA7`, first byte index 8. Row 1, only angles 14 through 18. |
| `06:DBB7` | `035BB7` | `01:FCF2` | 5 | 1 | 1 | 5 | Operand `06:DBA7`, first byte index 16. Row 2, only angles 14 through 18. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:FB83

Persistent scanner initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:FB83   8   8   LDA #$04
01:FB85   8   8   STA $12           ; Initial category four.
01:FB87   8   8   LDA $0B
01:FB89   8   8   AND #$7F          ; Ignore vertical inversion in the row selector.
01:FB8B   8   8   BEQ $01:FB99
01:FB8D   8   8   CMP #$01
01:FB8F   8   8   BEQ $01:FB95
01:FB91   8   8   LDA #$0F          ; All other rows choose script 15.
01:FB93   8   8   BRA $01:FB9B
```

### 01:FB95

Row one.

```asm
; Source    M   X   Instruction       Interpretation
01:FB95   8   8   LDA #$0E          ; Center script 14.
01:FB97   8   8   BRA $01:FB9B
```

### 01:FB99

Row zero and common tail.

```asm
; Source    M   X   Instruction       Interpretation
01:FB99   8   8   LDA #$0D          ; Center script 13.
01:FB9B   8   8   JSL $04B967
01:FB9F   8   8   STZ $1D           ; Cache action zero. A parent still at zero does not restart the center script.
01:FBA1   8   8   STZ $02           ; Select scanner updates.
01:FBA3   8   8   RTS
```

### 01:FC58

Existing linkage and refresh order.

```asm
; Source    M   X   Instruction       Interpretation
01:FC58   8   8   REP #$10
01:FC5A   8  16   LDX $1E           ; Near address copied by $05:BFEA when allocating this effect.
01:FC5C   8  16   LDA $0000,X
01:FC5F   8  16   BEQ $01:FC8A      ; A dead parent or a parent in main phase four bypasses the script helper.
01:FC61   8  16   LDA $0001,X
01:FC64   8  16   SEP #$10
01:FC66   8   8   CMP #$04
01:FC68   8   8   BEQ $01:FC8A
01:FC6A   8   8   JSR $FCB5         ; Run the helper before the frame parity test.
01:FC6D   8   8   LDA $09CC
01:FC70   8   8   AND #$01
01:FC72   8   8   BEQ $01:FC78      ; Only odd clock values request camera submission, even for action $12.
01:FC74   8   8   JSL $02D636
01:FC78   8   8   REP #$10
01:FC7A   8  16   LDX $1E
01:FC7C   8  16   LDA $0002,X       ; Read the parent action again.
01:FC7F   8  16   SEP #$10
01:FC81   8   8   CMP #$0E
01:FC83   8   8   BEQ $01:FC89      ; Only action $0E skips the tick here, including on its first visit.
01:FC85   8   8   JSL $04B94A
01:FC89   8   8   RTS
```

### 01:FCB5

Cache then classify changes.

```asm
; Source    M   X   Instruction       Interpretation
01:FCB5   8   8   REP #$10
01:FCB7   8  16   LDX $1E           ; Reload the parent link at word width.
01:FCB9   8  16   LDA $0002,X
01:FCBC   8  16   SEP #$10
01:FCBE   8   8   CMP $1D
01:FCC0   8   8   BEQ $01:FD2E      ; Identical actions return with A=action, C and Z set, N clear. No heading read.
01:FCC2   8   8   STA $1D           ; Update the cache before any category or script decision.
01:FCC4   8   8   CMP #$0F
01:FCC6   8   8   BMI $01:FCF7      ; Test N from byte subtraction, independent of V. This accepts $00..0E and also $8F..FF.
01:FCC8   8   8   CMP #$11
01:FCCA   8   8   BMI $01:FCD7      ; Among remaining bytes only $0F and $10 select the alarm table. The regular dispatcher uses even offsets.
01:FCCC   8   8   LDA #$0C
01:FCCE   8   8   STA $12           ; Closed action $12 lands here. No new script.
01:FCD0   8   8   LDA #$40
01:FCD2   8   8   TRB $11           ; Clear bit 6 of each flag byte independently.
01:FCD4   8   8   TRB $10
01:FCD6   8   8   RTS               ; A=$40, C set, N clear. Z reflects the original +$10 bit test. Y unchanged. X is the low link byte.
```

### 01:FCD7

Use the angle at the moment of transition.

```asm
; Source    M   X   Instruction       Interpretation
01:FCD7   8   8   LDA $0B
01:FCD9   8   8   AND #$7F
01:FCDB   8   8   ASL A
01:FCDC   8   8   ASL A
01:FCDD   8   8   ASL A
01:FCDE   8   8   STA $0000         ; Store eight times the row in absolute scratch, computed modulo 256.
01:FCE1   8   8   REP #$10
01:FCE3   8  16   LDX $1E
01:FCE5   8  16   LDA $0035,X       ; Parent angle. Normal range 14 through 18.
01:FCE8   8  16   SEP #$10
01:FCEA   8   8   SEC
01:FCEB   8   8   SBC #$0E          ; Subtract 14 before adding the row displacement.
01:FCED   8   8   CLC
01:FCEE   8   8   ADC $0000
01:FCF1   8   8   TAY
01:FCF2   8   8   LDA $DBA7,Y       ; DBR=$06. Distance from center 0, 1 or 2 selects scripts 13+row, 16+row or 5+3×row.
01:FCF5   8   8   BRA $01:FD26
```

### 01:FCF7

Detect the two turn boundaries.

```asm
; Source    M   X   Instruction       Interpretation
01:FCF7   8   8   CMP #$08
01:FCF9   8   8   BEQ $01:FD01      ; Action eight enters the opposite sweep.
01:FCFB   8   8   CMP #$0E
01:FCFD   8   8   BEQ $01:FD01      ; Action fourteen returns to center and freezes the tick.
01:FCFF   8   8   BRA $01:FD0B
```

### 01:FD01

Mirror once and compute ordinary row offset.

```asm
; Source    M   X   Instruction       Interpretation
01:FD01   8   8   PHA               ; Keep the action byte during the turn.
01:FD02   8   8   LDA $11
01:FD04   8   8   EOR #$40
01:FD06   8   8   STA $11           ; Toggle the live flags.
01:FD08   8   8   STA $10           ; Replace the entire saved flags byte with the modified live one.
01:FD0A   8   8   PLA
01:FD0B   8   8   LSR A             ; Divide even action by two. Other actions enter here without toggling.
01:FD0C   8   8   TAY
01:FD0D   8   8   LDA $0B
01:FD0F   8   8   AND #$7F
01:FD11   8   8   BEQ $01:FD23      ; Row zero uses no base displacement.
01:FD13   8   8   CMP #$01
01:FD15   8   8   BEQ $01:FD1E
01:FD17   8   8   TYA
01:FD18   8   8   CLC
01:FD19   8   8   ADC #$10          ; All rows above one use the third ordinary group.
01:FD1B   8   8   TAY
01:FD1C   8   8   BRA $01:FD23
```

### 01:FD1E

Row one and common return.

```asm
; Source    M   X   Instruction       Interpretation
01:FD1E   8   8   TYA
01:FD1F   8   8   CLC
01:FD20   8   8   ADC #$08          ; Add eight for row one.
01:FD22   8   8   TAY
01:FD23   8   8   LDA $DB13,Y       ; Rows contain center, three forward scripts, the same three again and center.
01:FD26   8   8   JSL $04B967       ; Install via the shared selector, also reached directly from the alarm table.
01:FD2A   8   8   LDA #$04
01:FD2C   8   8   STA $12           ; Active category four after every restart. A low=4, N/Z clear. C/V are path dependent, X/Y scratch. D, DBR and M8/X8 survive.
01:FD2E   8   8   RTS               ; A cache hit enters directly at RTS.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-02e572.md`
- `XSharp.Enemies.X3/Enemies/Functional/Trapper.cs`
- `XSharp.Enemies.X3/Enemies/Functional/TrapperLight.cs`
- `XSharp.Tests/X3TrapperReviewTests.cs`

## Open questions

- Regression. Execute the real parent initialization, child allocation, script installer and all ten supported actions for each row. Vary the heading on five separate alarm entries, then on cache hits. Check the freeze at $0E, turns, closed category, odd clock submission and both parent rejection paths.
- TrapperLight.UpdateScanner matches the selector formulas and change-only turns for supported rows. Its typed owner reference also checks removal. Compare immediate slot reuse against the native raw link. TrapperLight hides action $12 explicitly, while the CPU still calls the submission helper on odd ticks. Determine whether later category handling suppresses the draw.
- The probes compare script choices and scheduling. Inversion and unsupported action inputs used to test masking are synthetic. No visual result is inferred.
