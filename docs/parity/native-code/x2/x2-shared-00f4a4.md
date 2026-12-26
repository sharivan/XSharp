# X2 — Fixed stage-end palette controls outside the placement set

Entry `$00:F4A4` at file offset `$0074A4` in the unheadered image. The setup call at $00:EFCC and its paired update at $00:F4DA (file offset $0074DA) use fixed direct pages $1A38 and $1A58, in that order. Both have ID $33. Parameters $49 and $4A exceed the $00 through $47 span in the existing placement survey. This is a separate source of controls. The caller uses DBR=$06, byte A and indexes and binary arithmetic. Setup saves the scene D=$1E58 and sets player health to one. Update saves D=0, directly invokes $01:F1BB twice and restores D. No allocation, active-byte check or general pool scan by the caller separates these calls. The reused handler scans for duplicates in state zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09FF | 1 | Raw health, set to one before the screen begins. Only seven bits enter the predicate. | `00:F4A9`, `01:F226`, `01:F229` |
| Fixed control at D | +$00 | 1 | Live byte incremented once during setup. | `00:F4B4`, `00:F4CA` |
| Fixed control at D | +$01 | 2 | State byte and neighbor both reset before the first dispatch. | `00:F4BE`, `00:F4C0`, `00:F4D4`, `00:F4D6` |
| Fixed control at D | +$0A | 2 | ID $33 followed by parameter $49 or $4A. Parameters select different programs. | `00:F4B8`, `00:F4BC`, `00:F4CE`, `00:F4D2`, `01:F22F` |
| Fixed control at D | +$14 | 2 | Bank-five cursor. Program headers resolve to first durations at $8561 and $8572 respectively. | `08:C962`, `08:C965` |
| Low WRAM | $09DD | 2 | Player X. The checked interval is [0,8191). | `01:F238`, `01:F23B`, `01:F240` |
| Low WRAM | $09E0 | 2 | Player Y with the same interval. | `01:F245`, `01:F248`, `01:F24D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:8092` | `5F 85` | `05` | `05:855F` | `08:C962` | Header for the first screen control. |
| `05:8094` | `70 85` | `05` | `05:8570` | `08:C962` | Header for the second screen control. |
| `00:F4E4` | `BB F1 01` | encoded | `01:F1BB` | `00:F4E3` | Dispatch $49 through the existing three-state palette handler. |
| `00:F4F0` | `BB F1 01` | encoded | `01:F1BB` | `00:F4EF` | Dispatch $4A even if the first call retired its record. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F0A3` | `0370A3` | `01:F23B`, `01:F240`, `01:F248`, `01:F24D` | 2 | 8 | 2 + 2 + 2 + 2 | 16 | Operand `06:EE5B`, first byte index 584. The two screen rectangles each contain inclusive X minimum, exclusive X maximum, inclusive Y minimum and exclusive Y maximum. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:F4A4

Install the two fixed controls during phase zero.

```asm
; Source    M   X   Instruction       Interpretation
00:F4A4   8   8   PHD               ; Save D. P is not stacked.
00:F4A5   8   8   SEP #$20
00:F4A7   8   8   LDA #$01
00:F4A9   8   8   STA $09FF         ; Write exactly one to player health, meeting the later nonzero test.
00:F4AC   8   8   REP #$20
00:F4AE  16   8   LDA #$1A38
00:F4B1  16   8   TCD               ; Set the first fixed record as D.
00:F4B2  16   8   SEP #$20
00:F4B4   8   8   INC $00           ; Increment the existing byte. A stale $FF wraps to zero.
00:F4B6   8   8   LDA #$33
00:F4B8   8   8   STA $0A           ; Write the type-local ID.
00:F4BA   8   8   LDA #$49
00:F4BC   8   8   STA $0B           ; Use parameter $49.
00:F4BE   8   8   STZ $01           ; Reset the state and adjacent byte only.
00:F4C0   8   8   STZ $02
00:F4C2   8   8   REP #$20
00:F4C4  16   8   LDA #$1A58
00:F4C7  16   8   TCD               ; Select the adjacent record, 32 bytes later.
00:F4C8  16   8   SEP #$20
00:F4CA   8   8   INC $00           ; Again increment without searching for a free slot.
00:F4CC   8   8   LDA #$33
00:F4CE   8   8   STA $0A
00:F4D0   8   8   LDA #$4A
00:F4D2   8   8   STA $0B           ; Use parameter $4A with the same ID.
00:F4D4   8   8   STZ $01
00:F4D6   8   8   STZ $02
00:F4D8   8   8   PLD               ; PLD sets N and Z from the saved D. C and V survive setup.
00:F4D9   8   8   RTS               ; Return with byte A=$4A, hidden B=$1A and unchanged X and Y widths.
```

### 00:F4DA

Active-pass update from $00:EF5A.

```asm
; Source    M   X   Instruction       Interpretation
00:F4DA   8   8   PHD               ; Called after the sixteen cells and before $00:D25A.
00:F4DB   8   8   REP #$20
00:F4DD  16   8   LDA #$1A38
00:F4E0  16   8   TCD               ; Select the first control independently of its active byte.
00:F4E1  16   8   SEP #$20
00:F4E3   8   8   JSL $01F1BB       ; Dispatch $49 through the existing three-state palette handler.
00:F4E7   8   8   REP #$20          ; Widen only A. Index width depends on the first return path.
00:F4E9  16   8   LDA #$1A58
00:F4EC  16   8   TCD               ; Select the second control.
00:F4ED  16   8   SEP #$20
00:F4EF   8   8   JSL $01F1BB       ; Dispatch $4A even if the first call retired its record.
00:F4F3   8   8   PLD               ; PLD restores D and sets Z for the ordinary D=0 caller.
00:F4F4   8   8   RTS               ; Return with byte A. The final handler determines the index width.
```

### 01:F224

Reused window test, restricted here to selectors $49 and $4A.

```asm
; Source    M   X   Instruction       Interpretation
01:F224   8   8   SEP #$20
01:F226   8   8   LDA $09FF
01:F229   8   8   AND #$7F          ; Strip the health update marker.
01:F22B   8   8   BEQ $01:F255      ; Zero rejects both controls.
01:F22D   8   8   REP #$30
01:F22F  16  16   LDA $0B
01:F231  16  16   AND #$00FF        ; Zero-extend the parameter.
01:F234  16  16   ASL A
01:F235  16  16   ASL A
01:F236  16  16   ASL A
01:F237  16  16   TAX               ; Eight bytes per rectangle. The two displacements are $248 and $250.
01:F238  16  16   LDA $09DD         ; Compare the unsigned player X word.
01:F23B  16  16   CMP $EE5B,X
01:F23E  16  16   BCC $01:F255
01:F240  16  16   CMP $EE5D,X
01:F243  16  16   BCS $01:F255      ; The upper X limit is exclusive.
01:F245  16  16   LDA $09E0         ; Repeat for Y.
01:F248  16  16   CMP $EE5F,X
01:F24B  16  16   BCC $01:F255
01:F24D  16  16   CMP $EE61,X
01:F250  16  16   BCS $01:F255      ; Each upper bound is $1FFF. The admitted path sets carry at $01:F252.
```

### 08:C956

Reused state-two directory lookup for the two additional controls.

```asm
; Source    M   X   Instruction       Interpretation
08:C956   8   8   PHP
08:C957   8   8   PEA $0605         ; Stack $06 for the later restore and $05 for the first directory read.
08:C95A   8   8   PLB
08:C95B   8   8   REP #$30
08:C95D  16  16   AND #$00FF        ; Ignore the high byte of the input selector.
08:C960  16  16   ASL A
08:C961  16  16   TAX               ; X is $92 or $94.
08:C962  16  16   LDA $8000,X       ; Read a bank-five word pointer. The existing ID $33 review follows the header.
08:C965  16  16   STA $14           ; The first duration follows the two-byte header.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-pool-f653-33.md`
- `ROMExporter/NativePalettePrograms.cs`
- `ROMExporter/LevelWriter.Animations.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- LevelWriter.LoadPaletteAnimations handles ordinary type-one ID $33 placements. These two slots are initialized directly by the stage-end screen. The directory reader in NativePalettePrograms.Read accepts both selectors but the placement list alone cannot schedule this pair.
- Test zero health after masking, both upper coordinate edges, shared pause, separate countdowns and a duplicate in either slot. In the normal probe states advance from zero to two to four. The second call loads both six-call durations and increments $00A1 twice. Forcing just the first timer to one advances only its cursor on the next unpaused call.
- A duplicate of the last slot leaves word indexes through the cleanup tail at $00:DB4B. The next $00:D25A establishes its own widths. The first slot can also leave word indexes for the second dispatch, where setup cleared both +$01 and +$02. These duplicate probes use synthetic collisions. The frequency of live duplicates and device-side transfer timing are open.
