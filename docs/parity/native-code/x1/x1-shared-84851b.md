# X1 — Map inspection mode, fifteen sampled words, fourteen formatted cells

X1 USA v1.0, $84:851B at headerless file offset $02051B. Phases six and twelve return from the row reader to $84:851B and $84:85C7. Each consumes fourteen of the fifteen fetched map words. A zero material blanks both output rows. Otherwise phase six splits the map ID across both rows, while phase twelve shows the material byte on the first row and clears the second. The two paths converge at the same queue helper with M8/X8.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08, inspection state | +$01 | 1 | Even dispatch offset. | `84:839B` |
| D = $1E08, inspection state | +$01 | 1 | Even phase. | `84:85BD`, `84:85BF`, `84:8656`, `84:8658` |
| D = $1E08, inspection state | +$16 | 3 | Material pointer indexed by full map ID. | `84:8529`, `84:85D5` |
| D = $1E08, inspection state | +$23 | 2 | Source byte offset. Initially cleared as a word. | `84:851B`, `84:8522`, `84:8598`, `84:85C7`, `84:85CE`, `84:8634` |
| D = $1E08, inspection state | +$29 | 1 | Row counter. | `84:85B5`, `84:85B7`, `84:864E`, `84:8650` |
| D = $1E08, inspection state | +$2B | 1 | Alternating cell attribute. | `84:8568`, `84:8588`, `84:8596`, `84:85B3`, `84:8611`, `84:8632`, `84:864C` |
| Low WRAM | $0010 | 2 | Output offset. Byte updates after word clear. | `84:851D`, `84:8532`, `84:85A2`, `84:85C9`, `84:85DF`, `84:863E` |
| Low WRAM | $0000 | 1 | Second digit. | `84:880B`, `84:8561`, `84:8581`, `84:860A` |
| Low WRAM | $0001 | 1 | First digit. | `84:87FF`, `84:855A`, `84:857A`, `84:8603` |
| Low WRAM | $0002 | 1 | Saved input byte. | `84:87F4`, `84:8802` |
| WRAM | $7E:F0C8 | 30 | Fifteen input words. The loop indexes the first fourteen. | `84:8518`, `84:8524`, `84:85C4`, `84:85D0` |
| WRAM | $7E:F000 | 56 | First pair of characters per column, interleaved with attributes. | `84:8538`, `84:855D`, `84:85E5`, `84:8606` |
| WRAM | $7E:F100 | 56 | Lower map digits or zeros. | `84:8540`, `84:857D`, `84:85ED`, `84:861D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:83CB` | `16 85` | `84` | `84:8516` | `84:839D` | Offset $06. Publish map IDs. |
| `84:83D1` | `C2 85` | `84` | `84:85C2` | `84:839D` | Offset $0C. Publish material IDs. |
| `84:8519` | `F9 88` | `84` | `84:88F9` | `84:8518` | Read fifteen live words into $7E:F0C8 through $7E:F0E5. |
| `84:8555` | `F4 87` | `84` | `84:87F4` | `84:8554` | Format upper two digits. Y and B survive. |
| `84:8575` | `F4 87` | `84` | `84:87F4` | `84:8574` | Format lower pair. |
| `84:85AA` | `20 85` | `84` | `84:8520` | `84:85A9` | Repeat from REP for the next map. |
| `84:85AD` | `3D 89` | `84` | `84:893D` | `84:85AC` | Submit both 56-byte runs for this row. |
| `84:85C5` | `F9 88` | `84` | `84:88F9` | `84:85C4` | Read fifteen live words again. |
| `84:85FE` | `F4 87` | `84` | `84:87F4` | `84:85FD` | Format this material as two digits. |
| `84:8646` | `3D 89` | `84` | `84:893D` | `84:8645` | Submit both runs, including the blank lower run. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A58F` | `03258F` | `84:87FC` | 16 | 1 | 1 | 16 | Uppercase digits for the high nibble. Both indexed loads share this base. |
| `86:A58F` | `03258F` | `84:8808` | 16 | 1 | 1 | 16 | The same sixteen digits for the low nibble. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:839B

One signaled update, with M8/X8, D at $1E08, DBR $86 and binary mode. $84:8393 and the exit loop are documented separately.

```asm
; Source    M   X   Instruction       Interpretation
84:839B   8   8   LDX $01           ; Even byte offset.
84:839D   8   8   JSR ($83C5,X)     ; Short call through program bank $84.
```

### 84:8516

Map view. D = $1E08. The row reader returns with M16/X16 and restores D. Keep these widths through the material lookup.

```asm
; Source    M   X   Instruction       Interpretation
84:8516   8   8   REP #$30
84:8518  16  16   JSR $88F9         ; Read fifteen live words into $7E:F0C8 through $7E:F0E5.
84:851B  16  16   STZ $23           ; Reset the two-byte source cursor.
84:851D  16  16   STZ $0010         ; Clear a word at absolute $0010.
84:8520  16  16   REP #$30
84:8522  16  16   LDX $23           ; Byte offset 0,2,...,26.
84:8524  16  16   LDA $7EF0C8,X     ; Read one whole map ID.
84:8528  16  16   TAY               ; Use all sixteen bits as the index.
84:8529  16  16   LDA [$16],Y       ; Fetch two bytes through the long material pointer.
84:852B  16  16   AND #$00FF        ; Discard the neighbor. Only the addressed byte matters.
84:852E  16  16   BNE $84:854C      ; Nonzero material enables formatting.
84:8530  16  16   SEP #$10          ; Narrow X and Y, keeping A wide.
84:8532  16   8   LDX $0010
84:8535  16   8   LDA #$0000
84:8538  16   8   STA $7EF000,X     ; Blank the two upper words.
84:853C  16   8   STA $7EF002,X
84:8540  16   8   STA $7EF100,X     ; Blank the lower pair as well.
84:8544  16   8   STA $7EF102,X
84:8548  16   8   SEP #$20
84:854A   8   8   BRA $84:8592      ; Advance even for blank output.
```

### 84:854C

Map ID as high and low pairs. XBA preserves the low map byte in B across the first formatter call.

```asm
; Source    M   X   Instruction       Interpretation
84:854C  16  16   LDA $7EF0C8,X     ; Reload the full source word.
84:8550  16  16   SEP #$30          ; Narrow A and the indexes.
84:8552   8   8   XBA               ; High byte into A.
84:8553   8   8   TXY
84:8554   8   8   JSR $87F4         ; Format upper two digits. Y and B survive.
84:8557   8   8   LDX $0010
84:855A   8   8   LDA $0001
84:855D   8   8   STA $7EF000,X     ; First digit at the upper cursor.
84:8561   8   8   LDA $0000
84:8564   8   8   STA $7EF002,X     ; Second digit.
84:8568   8   8   LDA $2B
84:856A   8   8   STA $7EF001,X     ; Attribute goes beside both digits.
84:856E   8   8   STA $7EF003,X
84:8572   8   8   XBA               ; Restore the low map byte from B.
84:8573   8   8   TYX
84:8574   8   8   JSR $87F4         ; Format lower pair.
84:8577   8   8   LDX $0010
84:857A   8   8   LDA $0001
84:857D   8   8   STA $7EF100,X     ; First lower digit.
84:8581   8   8   LDA $0000
84:8584   8   8   STA $7EF102,X     ; Second lower digit.
84:8588   8   8   LDA $2B
84:858A   8   8   STA $7EF101,X     ; Use the same attribute below.
84:858E   8   8   STA $7EF103,X
84:8592   8   8   LDA $2B
84:8594   8   8   EOR #$0C          ; Alternate $30 and $3C after every cell.
84:8596   8   8   STA $2B
84:8598   8   8   INC $23           ; Increment the source cursor twice, now byte-sized.
84:859A   8   8   INC $23
84:859C   8   8   LDA $0010
84:859F   8   8   CLC
84:85A0   8   8   ADC #$04          ; Advance the output by four bytes.
84:85A2   8   8   STA $0010
84:85A5   8   8   CMP #$38          ; Stop at 56 bytes. No iteration for the final sample.
84:85A7   8   8   BCS $84:85AC
84:85A9   8   8   JMP $8520         ; Repeat from REP for the next map.
```

### 84:85AC

Publish the map pair.

```asm
; Source    M   X   Instruction       Interpretation
84:85AC   8   8   JSR $893D         ; Submit both 56-byte runs for this row.
84:85AF   8   8   LDA $2B
84:85B1   8   8   EOR #$0C          ; One extra attribute toggle reverses the pattern on the next row.
84:85B3   8   8   STA $2B
84:85B5   8   8   INC $29           ; Increment row.
84:85B7   8   8   LDA $29
84:85B9   8   8   CMP #$0C
84:85BB   8   8   BCC $84:85C1      ; Below twelve keeps this phase.
84:85BD   8   8   INC $01           ; Select pause phase eight.
84:85BF   8   8   INC $01
84:85C1   8   8   RTS
```

### 84:85C2

Material view. The same geometry and material mask, with a byte X saved across the blank stores.

```asm
; Source    M   X   Instruction       Interpretation
84:85C2   8   8   REP #$30
84:85C4  16  16   JSR $88F9         ; Read fifteen live words again.
84:85C7  16  16   STZ $23           ; Reset the source offset.
84:85C9  16  16   STZ $0010         ; Reset the absolute destination offset.
84:85CC  16  16   REP #$30
84:85CE  16  16   LDX $23
84:85D0  16  16   LDA $7EF0C8,X     ; Read a map word.
84:85D4  16  16   TAY               ; Full word indexes the long pointer.
84:85D5  16  16   LDA [$16],Y
84:85D7  16  16   AND #$00FF        ; Keep only the low material byte.
84:85DA  16  16   BNE $84:85FA      ; Nonzero enters the single-byte formatter.
84:85DC  16  16   SEP #$10
84:85DE  16   8   PHX               ; Save narrow X.
84:85DF  16   8   LDX $0010
84:85E2  16   8   LDA #$0000
84:85E5  16   8   STA $7EF000,X     ; Clear upper words.
84:85E9  16   8   STA $7EF002,X
84:85ED  16   8   STA $7EF100,X     ; Clear lower words.
84:85F1  16   8   STA $7EF102,X
84:85F5  16   8   PLX               ; Restore X before continuing.
84:85F6  16   8   SEP #$20
84:85F8   8   8   BRA $84:862E
```

### 84:85FA

Nonzero material and common advancement.

```asm
; Source    M   X   Instruction       Interpretation
84:85FA  16  16   SEP #$30
84:85FC   8   8   PHX               ; Push byte X.
84:85FD   8   8   JSR $87F4         ; Format this material as two digits.
84:8600   8   8   LDX $0010
84:8603   8   8   LDA $0001
84:8606   8   8   STA $7EF000,X     ; First upper digit.
84:860A   8   8   LDA $0000
84:860D   8   8   STA $7EF002,X     ; Second upper digit.
84:8611   8   8   LDA $2B
84:8613   8   8   STA $7EF001,X     ; Same attribute as the map view.
84:8617   8   8   STA $7EF003,X
84:861B   8   8   LDA #$00
84:861D   8   8   STA $7EF100,X     ; Blank both lower digits.
84:8621   8   8   STA $7EF102,X
84:8625   8   8   STA $7EF101,X     ; Blank both lower attributes too.
84:8629   8   8   STA $7EF103,X
84:862D   8   8   PLX               ; Restore X.
84:862E   8   8   LDA $2B
84:8630   8   8   EOR #$0C          ; Toggle the attribute even after blank output.
84:8632   8   8   STA $2B
84:8634   8   8   INC $23           ; Advance map offset by two.
84:8636   8   8   INC $23
84:8638   8   8   LDA $0010
84:863B   8   8   CLC
84:863C   8   8   ADC #$04          ; Advance output by four.
84:863E   8   8   STA $0010
84:8641   8   8   CMP #$38
84:8643   8   8   BCC $84:85CC      ; Loop while below 56.
84:8645   8   8   JSR $893D         ; Submit both runs, including the blank lower run.
84:8648   8   8   LDA $2B
84:864A   8   8   EOR #$0C          ; Reverse the pattern for the next row.
84:864C   8   8   STA $2B
84:864E   8   8   INC $29           ; Increment row.
84:8650   8   8   LDA $29
84:8652   8   8   CMP #$0C
84:8654   8   8   BCC $84:865A      ; Below twelve stays in this phase.
84:8656   8   8   INC $01           ; Select pause phase fourteen.
84:8658   8   8   INC $01
84:865A   8   8   RTS
```

### 84:87F4

Byte formatter. M8/X8 and DBR $86. B and Y remain untouched.

```asm
; Source    M   X   Instruction       Interpretation
84:87F4   8   8   STA $0002         ; Save the input byte.
84:87F7   8   8   LSR A
84:87F8   8   8   LSR A
84:87F9   8   8   LSR A
84:87FA   8   8   LSR A
84:87FB   8   8   TAX               ; X selects the high nibble.
84:87FC   8   8   LDA $A58F,X       ; ASCII digit in DBR $86.
84:87FF   8   8   STA $0001         ; Store the first digit at $0001.
84:8802   8   8   LDA $0002
84:8805   8   8   AND #$0F          ; Keep the low nibble.
84:8807   8   8   TAX
84:8808   8   8   LDA $A58F,X       ; Read the second ASCII digit.
84:880B   8   8   STA $0000         ; Store at $0000 and leave it in A.
84:880E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-shared-848705.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/Map.cs`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_map_inspector.py`

## Open questions

- Regression case. Stage 01 camera (248,248) selects scene three at grid (1,1). For each view compare all 180 fetched IDs, fourteen displayed cells per row and the paired destinations on the twelve visits. Thirteen material values occur including zero. A synthetic row verifies a full $CD7A index against $037A and a nonzero high neighbor beside a zero material. Sentinels at offset 56 stay untouched.
- The byte formatter passes all 256 inputs. The matching X3 row handlers at $03:892C and $03:89D8 use D = $1E18, DBR $06, foreground $7E:2800 and request cursor $00A4. With corresponding WRAM seeds both agree with X1 on the fifteen words, two 56-byte buffers and the sixteen request bytes. No equivalent X2 execution is inferred from the shared label text.
- Map.ID and CollisionData are separate managed fields. BaseEngine's level-bound toggle does not establish equivalent material-zero suppression or per-row timing. Test map IDs and collision data independently if adding a host inspection view. The probe consumes private WRAM only, without rendering the queued rows or exercising concurrent input.
