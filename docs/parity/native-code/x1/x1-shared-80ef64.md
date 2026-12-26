# X1 — Password screen cursor, competing input edges and shared transfer order

X1 USA v1.0, $80:EF64 at headerless file offset $006F64. The editor moves first and edits one of twelve cells at the resulting cursor. Opposite edges choose up and left. On rows zero to two bit seven wins over bit six, while row three has no editable cells. Both modal initializers, including the output continuation at $80:F025 (file $007025), submit four staged transfers with one explicit wait after each. This report stops at the UI boundaries of the validation and output preparation helpers.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E48 | +$00 | 2 | Active byte and modal phase offset. | `80:EEA3`, `80:EEDF`, `80:EF47`, `80:EFA0`, `80:EFDC`, `80:F011`, `80:F01B` |
| D = $1E48 | +$04 | 1 | Zero-based cursor column. | `80:EF2C`, `80:EF52`, `80:EF75`, `80:EFA8`, `80:F017` |
| D = $1E48 | +$07 | 1 | Cursor row. Three is the non-editable row. | `80:EF2E`, `80:EF54`, `80:EF62`, `80:EF6B`, `80:EF88`, `80:F015` |
| D = $1E48 | +$18 | 12 | Editable cell choices. | `80:EF36`, `80:EF78`, `80:EF7D`, `80:EF95`, `80:EFAB`, `80:EFB0` |
| Low WRAM | $00AC | 1 | Edge sample. | `80:EF64`, `80:EF81`, `80:EFB2` |
| WRAM bank $7E | $FFCB | 12 | Retained choices. | `80:EF32`, `80:EF97` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:EED4` | `DC EE` | `80` | `80:EEDC` | `80:EEA5` | Offset $00. Setup. |
| `80:EED6` | `3C EF` | `80` | `80:EF3C` | `80:EEA5` | Offset $02. Raise brightness. |
| `80:EED8` | `4A EF` | `80` | `80:EF4A` | `80:EEA5` | Offset $04. Edit. |
| `80:EEDA` | `BA EF` | `80` | `80:EFBA` | `80:EEA5` | Offset $06. Exit. |
| `80:F006` | `0E F0` | `80` | `80:F00E` | `80:EFDE` | Offset $00. Setup. |
| `80:F008` | `63 F0` | `80` | `80:F063` | `80:EFDE` | Offset $02. Raise brightness. |
| `80:F00A` | `74 F0` | `80` | `80:F074` | `80:EFDE` | Offset $04. Read held input. |
| `80:F00C` | `87 F0` | `80` | `80:F087` | `80:EFDE` | Offset $06. Exit. |
| `80:EEDD` | `55 DB` | `80` | `80:DB55` | `80:EEDC` | Reset the ordinary slots. |
| `80:EEF0` | `A2 87 80` | encoded | `80:87A2` | `80:EEEF` | Issue the CPU-side request with A=$28. |
| `80:EEFB` | `01 B3` | `80` | `80:B301` | `80:EEFA` | Stage selector $48. |
| `80:EEFE` | `00 81` | `80` | `80:8100` | `80:EEFD` | Explicit wait. |
| `80:EF03` | `01 B3` | `80` | `80:B301` | `80:EF02` | Stage selector $4A. |
| `80:EF06` | `00 81` | `80` | `80:8100` | `80:EF05` | Explicit wait. |
| `80:EF0B` | `01 B3` | `80` | `80:B301` | `80:EF0A` | Stage selector $4C. |
| `80:EF0E` | `00 81` | `80` | `80:8100` | `80:EF0D` | Explicit wait. |
| `80:EF13` | `01 B3` | `80` | `80:B301` | `80:EF12` | Stage selector $56. |
| `80:EF16` | `00 81` | `80` | `80:8100` | `80:EF15` | Explicit wait. |
| `80:EF1B` | `11 80 82` | encoded | `82:8011` | `80:EF1A` | Palette selector $F8. |
| `80:EF23` | `00 80 82` | encoded | `82:8000` | `80:EF22` | X=$40 and Y=$EC. |
| `80:EF29` | `E1 89` | `80` | `80:89E1` | `80:EF28` | Only this editor appends inline selector $35. |
| `80:EF42` | `73 89` | `80` | `80:8973` | `80:EF41` | Raise brightness with global D. |
| `80:EF4B` | `18 81 87` | encoded | `87:8118` | `80:EF4A` | Two independent axes. Up precedes down and left precedes right. |
| `80:EF8F` | `A2 F1` | `80` | `80:F1A2` | `80:EF8E` | Validation service boundary. Its internals are outside this UI review. |
| `80:EFBD` | `73 88` | `80` | `80:8873` | `80:EFBC` | Queue $F6 with Y four. |
| `80:EFC5` | `95 89` | `80` | `80:8995` | `80:EFC4` | Fade in global D. |
| `80:EFCD` | `00 81` | `80` | `80:8100` | `80:EFCC` | Wait. |
| `80:EFD1` | `55 DB` | `80` | `80:DB55` | `80:EFD0` | Reset ordinary slots after restoring the modal D. |
| `80:F00F` | `55 DB` | `80` | `80:DB55` | `80:F00E` | Reset ordinary slots. |
| `80:F026` | `A6 F0` | `80` | `80:F0A6` | `80:F025` | Output preparation service boundary. |
| `80:F02B` | `A2 87 80` | encoded | `80:87A2` | `80:F02A` | CPU request with A=$28. |
| `80:F036` | `01 B3` | `80` | `80:B301` | `80:F035` | Stage selector $48. |
| `80:F039` | `00 81` | `80` | `80:8100` | `80:F038` | Explicit wait. |
| `80:F03E` | `01 B3` | `80` | `80:B301` | `80:F03D` | Stage selector $4A. |
| `80:F041` | `00 81` | `80` | `80:8100` | `80:F040` | Explicit wait. |
| `80:F046` | `01 B3` | `80` | `80:B301` | `80:F045` | Stage selector $4C. |
| `80:F049` | `00 81` | `80` | `80:8100` | `80:F048` | Explicit wait. |
| `80:F04E` | `01 B3` | `80` | `80:B301` | `80:F04D` | Stage selector $56. |
| `80:F051` | `00 81` | `80` | `80:8100` | `80:F050` | Explicit wait. |
| `80:F056` | `11 80 82` | encoded | `82:8011` | `80:F055` | Palette selector $F8. |
| `80:F05E` | `00 80 82` | encoded | `82:8000` | `80:F05D` | X=$40 and Y=$EC. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:EE9B

Editor loop dispatch. Entry D saved. M8/X8, DBR $86, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:EE9B   8   8   PHP
80:EE9C   8   8   PHD
80:EE9D   8   8   SEP #$30
80:EE9F   8   8   PEA $1E48
80:EEA2   8   8   PLD               ; D = $1E48.
80:EEA3   8   8   LDX $01
80:EEA5   8   8   JSR ($EED4,X)     ; Select a modal phase by even offset.
```

### 80:EEDC

Editor setup.

```asm
; Source    M   X   Instruction       Interpretation
80:EEDC   8   8   JSR $DB55         ; Reset the ordinary slots.
80:EEDF   8   8   INC $00           ; Activate the modal record.
80:EEE1   8   8   LDA #$02
80:EEE3   8   8   STA $01           ; Next phase two.
80:EEE5   8   8   LDA #$04
80:EEE7   8   8   STA $1F12
80:EEEA   8   8   STA $1F11
80:EEED   8   8   LDA #$28
80:EEEF   8   8   JSL $8087A2       ; Issue the CPU-side request with A=$28.
```

### 80:EEF3

Use D zero for the common display work.

```asm
; Source    M   X   Instruction       Interpretation
80:EEF3   8   8   PHD
80:EEF4   8   8   PEA $0000
80:EEF7   8   8   PLD               ; D zero.
80:EEF8   8   8   LDY #$48
80:EEFA   8   8   JSR $B301         ; Stage selector $48.
80:EEFD   8   8   JSR $8100         ; Explicit wait.
80:EF00   8   8   LDY #$4A
80:EF02   8   8   JSR $B301         ; Stage selector $4A.
80:EF05   8   8   JSR $8100         ; Explicit wait.
80:EF08   8   8   LDY #$4C
80:EF0A   8   8   JSR $B301         ; Stage selector $4C.
80:EF0D   8   8   JSR $8100         ; Explicit wait.
80:EF10   8   8   LDY #$56
80:EF12   8   8   JSR $B301         ; Stage selector $56.
80:EF15   8   8   JSR $8100         ; Explicit wait.
80:EF18   8   8   LDY #$F8
80:EF1A   8   8   JSL $828011       ; Palette selector $F8.
80:EF1E   8   8   LDY #$EC
80:EF20   8   8   LDX #$40
80:EF22   8   8   JSL $828000       ; X=$40 and Y=$EC.
80:EF26   8   8   LDA #$35
80:EF28   8   8   JSR $89E1         ; Only this editor appends inline selector $35.
80:EF2B   8   8   PLD               ; Restore the modal D.
80:EF2C   8   8   STZ $04           ; Zero column and row.
80:EF2E   8   8   STZ $07
80:EF30   8   8   LDX #$0B
80:EF32   8   8   LDA $7EFFCB,X     ; Read twelve retained choices from high to low index.
80:EF36   8   8   STA $18,X         ; Write them into the modal record.
80:EF38   8   8   DEX
80:EF39   8   8   BPL $80:EF32
80:EF3B   8   8   RTS
```

### 80:EF3C

Editor phase two.

```asm
; Source    M   X   Instruction       Interpretation
80:EF3C   8   8   PHD
80:EF3D   8   8   PEA $0000
80:EF40   8   8   PLD
80:EF41   8   8   JSR $8973         ; Raise brightness with global D.
80:EF44   8   8   PLD
80:EF45   8   8   LDA #$04
80:EF47   8   8   STA $01           ; Next phase four accepts edges.
80:EF49   8   8   RTS
```

### 80:EF4A

Reuse the editor cursor prefix in x1-shared-878000.

```asm
; Source    M   X   Instruction       Interpretation
80:EF4A   8   8   JSL $878118       ; Two independent axes. Up precedes down and left precedes right.
80:EF4E   8   8   LDA $04
80:EF50   8   8   AND #$03
80:EF52   8   8   STA $04           ; Column modulo four.
80:EF54   8   8   LDA $07
80:EF56   8   8   CMP #$04
80:EF58   8   8   BCC $80:EF64      ; Rows zero through three already fit.
80:EF5A   8   8   BMI $80:EF60      ; With legal initial coordinates the only negative subtraction case remaining is $FF minus four.
80:EF5C   8   8   STZ $07           ; Row four wraps to zero.
80:EF5E   8   8   BRA $80:EF64
```

### 80:EF60

Up from row zero.

```asm
; Source    M   X   Instruction       Interpretation
80:EF60   8   8   LDA #$03
80:EF62   8   8   STA $07           ; Set row three.
```

### 80:EF64

Decrement edge.

```asm
; Source    M   X   Instruction       Interpretation
80:EF64   8   8   LDA $00AC
80:EF67   8   8   AND #$80          ; Test bit seven first.
80:EF69   8   8   BEQ $80:EF81
80:EF6B   8   8   LDA $07
80:EF6D   8   8   CMP #$03
80:EF6F   8   8   BCS $80:EF81      ; Bottom row passes through to the alternate button check.
80:EF71   8   8   LDA $07
80:EF73   8   8   ASL A
80:EF74   8   8   ASL A             ; For a valid row below three, both shifts leave C clear.
80:EF75   8   8   ADC $04           ; Index = row times four plus column.
80:EF77   8   8   TAX
80:EF78   8   8   LDA $18,X
80:EF7A   8   8   DEC A
80:EF7B   8   8   AND #$07          ; Decrement modulo eight.
80:EF7D   8   8   STA $18,X
80:EF7F   8   8   BRA $80:EFB2      ; Skip increment, still check Start.
```

### 80:EF81

Alternate button and validation call site.

```asm
; Source    M   X   Instruction       Interpretation
80:EF81   8   8   LDA $00AC
80:EF84   8   8   AND #$40
80:EF86   8   8   BEQ $80:EFB2      ; Bit six clear goes to Start.
80:EF88   8   8   LDA $07
80:EF8A   8   8   CMP #$03
80:EF8C   8   8   BCC $80:EFA3      ; Only the three data rows increment.
80:EF8E   8   8   JSR $F1A2         ; Validation service boundary. Its internals are outside this UI review.
80:EF91   8   8   BNE $80:EFB9      ; Branch on returned Z clear straight to RTS.
80:EF93   8   8   LDX #$0B
80:EF95   8   8   LDA $18,X
80:EF97   8   8   STA $7EFFCB,X     ; On Z set, commit the twelve cells in descending order.
80:EF9B   8   8   DEX
80:EF9C   8   8   BPL $80:EF95
80:EF9E   8   8   LDA #$06
80:EFA0   8   8   STA $01           ; Select phase six.
80:EFA2   8   8   RTS
```

### 80:EFA3

Increment and final button.

```asm
; Source    M   X   Instruction       Interpretation
80:EFA3   8   8   LDA $07
80:EFA5   8   8   ASL A
80:EFA6   8   8   ASL A
80:EFA7   8   8   CLC
80:EFA8   8   8   ADC $04           ; Use the same cell index with explicit CLC.
80:EFAA   8   8   TAX
80:EFAB   8   8   LDA $18,X
80:EFAD   8   8   INC A
80:EFAE   8   8   AND #$07          ; Increment modulo eight.
80:EFB0   8   8   STA $18,X
80:EFB2   8   8   LDA $00AC
80:EFB5   8   8   AND #$10
80:EFB7   8   8   BNE $80:EF8E      ; Start requests validation after a simultaneous cell edit.
80:EFB9   8   8   RTS               ; Short return with modal D.
```

### 80:EFBA

Editor phase six.

```asm
; Source    M   X   Instruction       Interpretation
80:EFBA   8   8   LDY #$04
80:EFBC   8   8   JSR $8873         ; Queue $F6 with Y four.
80:EFBF   8   8   PHD
80:EFC0   8   8   PEA $0000
80:EFC3   8   8   PLD
80:EFC4   8   8   JSR $8995         ; Fade in global D.
80:EFC7   8   8   LDA #$07
80:EFC9   8   8   TSB $00A2         ; Set three transfer bits.
80:EFCC   8   8   JSR $8100         ; Wait.
80:EFCF   8   8   PLD
80:EFD0   8   8   JSR $DB55         ; Reset ordinary slots after restoring the modal D.
80:EFD3   8   8   RTS
```

### 80:EFD4

Output loop in x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:EFD4   8   8   PHP
80:EFD5   8   8   PHD
80:EFD6   8   8   SEP #$30
80:EFD8   8   8   PEA $1E48
80:EFDB   8   8   PLD               ; D = $1E48.
80:EFDC   8   8   LDX $01
80:EFDE   8   8   JSR ($F006,X)     ; Dispatch by even offset.
80:EFE1   8   8   LDA $00
80:EFE3   8   8   BEQ $80:EFF9      ; Check the active byte after phase processing.
```

### 80:F00E

Output phase zero.

```asm
; Source    M   X   Instruction       Interpretation
80:F00E   8   8   JSR $DB55         ; Reset ordinary slots.
80:F011   8   8   INC $00           ; Activate the modal record.
80:F013   8   8   LDA #$03
80:F015   8   8   STA $07           ; Use row and column three.
80:F017   8   8   STA $04
80:F019   8   8   LDA #$02
80:F01B   8   8   STA $01           ; Select phase two.
80:F01D   8   8   LDA #$04
80:F01F   8   8   STA $1F12
80:F022   8   8   STA $1F11
80:F025   8   8   JSR $F0A6         ; Output preparation service boundary.
80:F028   8   8   LDA #$28
80:F02A   8   8   JSL $8087A2       ; CPU request with A=$28.
80:F02E   8   8   PHD
80:F02F   8   8   PEA $0000
80:F032   8   8   PLD               ; Temporarily switch to global D.
80:F033   8   8   LDY #$48
80:F035   8   8   JSR $B301         ; Stage selector $48.
80:F038   8   8   JSR $8100         ; Explicit wait.
80:F03B   8   8   LDY #$4A
80:F03D   8   8   JSR $B301         ; Stage selector $4A.
80:F040   8   8   JSR $8100         ; Explicit wait.
80:F043   8   8   LDY #$4C
80:F045   8   8   JSR $B301         ; Stage selector $4C.
80:F048   8   8   JSR $8100         ; Explicit wait.
80:F04B   8   8   LDY #$56
80:F04D   8   8   JSR $B301         ; Stage selector $56.
80:F050   8   8   JSR $8100         ; Explicit wait.
80:F053   8   8   LDY #$F8
80:F055   8   8   JSL $828011       ; Palette selector $F8.
80:F059   8   8   LDY #$EC
80:F05B   8   8   LDX #$40
80:F05D   8   8   JSL $828000       ; X=$40 and Y=$EC.
80:F061   8   8   PLD               ; Restore modal D and return. See x1-shared-87813b for the subsequent output phases.
80:F062   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-shared-878000.md`
- `docs/parity/native-code/x1/x1-shared-87813b.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharp.Tests/X1PasswordScreenTests.cs`
- `tools/parity/test_x1_bank80_successors.py`

## Open questions

- Regression case. Begin at row three, column three. Down, right and both edit edges together select cell zero and decrement it modulo eight. Up and left from the origin select the bottom row. There bit six requests validation even when bit seven is also pressed. Stop at the call target. Compare both setup traces for the same four explicit wait sites relative to their transfer calls.
- X1PasswordScreen.Advance accepts a level-based confirm in output phase four. BaseEngine.AdvanceIntroPassword uses that output screen after the intro. A single held confirm does not represent the editor edge sample and its ordering. Existing X1PasswordScreenTests refer to a different revision. Check the intended revision separately.
- The probes leave validation and output generation outside the test scope. They use hooks for output preparation, graphics, waits and the CPU command, so the explicit wait count excludes any internal staging waits. UI state and program order alone cannot establish presentation latency or the rules for other games.
