# X1 — Mine cart $34 side collision and eight independent dust searches

X1 USA v1.0, $88:9B70 at headerless file offset $041B70. This short call occurs before the cart commits its crash state. Unlike the later fragment loop, all eight dust attempts run even if the first search fails. Each accepted child consumes two draws for unsigned X and Y jitter. The group $17 smoke derives its attributes from player bits when the child runs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 2 | Crash primary and substate. | `88:9A7F`, `88:9A81` |
| Actor direct page | +$05 | 2 | Integer cart X. | `88:9B9D` |
| Actor direct page | +$08 | 2 | Integer cart Y. | `88:9BB0` |
| Actor direct page | +$1A | 2 | Horizontal speed sign. | `88:9B95` |
| Actor direct page | +$2B | 1 | Lateral bits. | `88:9A67` |
| Actor direct page | +$2D | 1 | Material. | `88:9A6D` |
| Smoke X or D | +$05 | 2 | Integer X. | `88:9BA3` |
| Smoke X or D | +$08 | 2 | Integer Y. | `88:9BBA` |
| Smoke X or D | +$0A | 2 | ID and parameter. | `88:9B80`, `88:9B83`, `81:F00E` |
| Smoke X or D | +$11 | 1 | Player-derived attributes. | `81:F000` |
| Smoke X or D | +$13 | 1 | Duration. | `81:F047` |
| Smoke X or D | +$1E | 1 | Alternate lifetime. | `81:F00C` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `81:EFF9` |
| Low WRAM | $0000 | 2 | Jitter scratch. | `88:9B8F`, `88:9BA0`, `88:9BAD`, `88:9BB7` |
| Group $17 at $AF:AE30 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:AE40. Initial duration 6, marker $00 and image $03. | `81:F012` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:9A74` | `AD 9A` | `88` | `88:9AAD` | `88:9A73` | Break response in x1-shared-889aad. |
| `88:9A7B` | `70 9B` | `88` | `88:9B70` | `88:9A7A` | Issue all dust requests first. |
| `88:9B76` | `D3 82 82` | encoded | `82:82D3` | `88:9B75` | Search for the first zero header. |
| `88:9B89` | `86 90 84` | encoded | `84:9086` | `88:9B88` | First draw. |
| `88:9BA7` | `86 90 84` | encoded | `84:9086` | `88:9BA6` | Second draw. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Smoke relay from x1-actor-17. |
| `81:F013` | `07 8F 84` | encoded | `84:8F07` | `81:F012` | Start selector zero. |
| `81:F03C` | `EA 8E 84` | encoded | `84:8EEA` | `81:F03B` | Tick even on initialization. |
| `81:F054` | `98 83 82` | encoded | `82:8398` | `81:F053` | Clear slot. |
| `81:F058` | `B4 80 82` | encoded | `82:80B4` | `81:F057` | Check presentation bounds. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `81:F012` | Group $17. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:9A67

Cart $2B direct page. DBR $86, M8/X8 and binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:9A67   8   8   LDA $2B
88:9A69   8   8   BIT #$03          ; Require a lateral bit.
88:9A6B   8   8   BEQ $88:9A96
88:9A6D   8   8   LDA $2D
88:9A6F   8   8   CMP #$3C
88:9A71   8   8   BNE $88:9A76
88:9A73   8   8   JMP $9AAD         ; Break response in x1-shared-889aad.
```

### 88:9A76

Crash.

```asm
; Source    M   X   Instruction       Interpretation
88:9A76   8   8   CMP #$34          ; Exact material $34.
88:9A78   8   8   BNE $88:9A84
88:9A7A   8   8   JSR $9B70         ; Issue all dust requests first.
88:9A7D   8   8   LDA #$04
88:9A7F   8   8   STA $01           ; Switch to primary four.
88:9A81   8   8   STZ $02           ; Substate zero. Caller resumes its own state afterward.
88:9A83   8   8   RTS
```

### 88:9B70

Dust loop.

```asm
; Source    M   X   Instruction       Interpretation
88:9B70   8   8   REP #$10
88:9B72   8  16   LDY #$0007        ; Descending word index seven through zero.
88:9B75   8  16   JSL $8282D3       ; Search for the first zero header.
88:9B79   8  16   BNE $88:9BBF      ; Failure goes to DEY, not the exit.
88:9B7B   8  16   INC $0000,X
88:9B7E   8  16   LDA #$09
88:9B80   8  16   STA $000A,X       ; Small $09.
88:9B83   8  16   STZ $000B,X       ; Subtype zero.
88:9B86   8  16   REP #$20
88:9B88  16  16   JSL $849086       ; First draw.
88:9B8C  16  16   AND #$0007
88:9B8F  16  16   STA $0000
88:9B92  16  16   LDA #$0016
88:9B95  16  16   BIT $1A
88:9B97  16  16   BPL $88:9B9C      ; Nonnegative stored speed selects plus 22.
88:9B99  16  16   LDA #$FFEA
88:9B9C  16  16   CLC
88:9B9D  16  16   ADC $05
88:9B9F  16  16   CLC
88:9BA0  16  16   ADC $0000
88:9BA3  16  16   STA $0005,X       ; Add zero through seven on both sides. Fraction untouched.
88:9BA6  16  16   JSL $849086       ; Second draw.
88:9BAA  16  16   AND #$001F
88:9BAD  16  16   STA $0000
88:9BB0  16  16   LDA $08
88:9BB2  16  16   CLC
88:9BB3  16  16   ADC #$FFF8
88:9BB6  16  16   CLC
88:9BB7  16  16   ADC $0000
88:9BBA  16  16   STA $0008,X       ; Integer Y minus eight plus zero through 31.
88:9BBD  16  16   SEP #$20
88:9BBF   8  16   DEY               ; Consume one attempt on either outcome.
88:9BC0   8  16   BPL $88:9B75
88:9BC2   8  16   SEP #$10
88:9BC4   8   8   RTS               ; M8/X8. Y = $FF, N set and Z clear, C and V from the last allocation or arithmetic. A and X scratch. D and DBR unchanged.
```

### 80:F484

Separate child D.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; Smoke relay from x1-actor-17.
80:F488   8   8   RTS
```

### 81:EFF1

Smoke setup.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B
81:EFF5   8   8   INC $01
81:EFF7   8   8   STZ $18
81:EFF9   8   8   LDA $0BB9         ; Read player attributes at child initialization time.
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04
81:F000   8   8   STA $11           ; Keep bits four and five, force bit two.
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16           ; Group $17.
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12           ; Queue selector $FF.
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Store 120, unused by subtype zero's termination check.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F
81:F012   8   8   JSL $848F07       ; Start selector zero.
81:F016   8   8   LDA $0B
81:F018   8   8   BPL $81:F03B      ; Stationary subtype ticks immediately.
```

### 81:F03B

Stationary smoke.

```asm
; Source    M   X   Instruction       Interpretation
81:F03B   8   8   JSL $848EEA       ; Tick even on initialization.
81:F03F   8   8   LDA $0B
81:F041   8   8   BMI $81:F05B
81:F043   8   8   LDA $0F
81:F045   8   8   BPL $81:F057      ; Nonnegative marker goes to the presentation check.
81:F047   8   8   LDA $13
81:F049   8   8   CMP #$01
81:F04B   8   8   BEQ $81:F053      ; With negative marker, retire at remaining duration one.
81:F04D   8   8   BRA $81:F057      ; Otherwise present.
```

### 81:F053

Retire.

```asm
; Source    M   X   Instruction       Interpretation
81:F053   8   8   JML $828398       ; Clear slot.
```

### 81:F057

Remain.

```asm
; Source    M   X   Instruction       Interpretation
81:F057   8   8   JML $8280B4       ; Check presentation bounds.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f6a5-1b.md`
- `docs/parity/native-code/x1/x1-actor-17.md`
- `docs/parity/native-code/x1/x1-actor-death-rogumer-cannon.md`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharp.Objects.X1/MineCartFragment.cs`
- `tools/parity/native_notes/x1-shared-889b12.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Fill all 31 small slots and count eight allocator calls with no draws. Free three and expect six draws but still eight searches. Zero horizontal speed chooses the positive side. For one accepted child and player attributes $7F, expect $34, duration five after the first visit and release on 25.
- MineCart.ScatterImpactDust matches the integer offsets and draw order but breaks on the first failure. Without a concurrent vacancy this changes search count only. The host sets the dust layer from the cart. The child in this ROM uses the player's two layer bits at initialization. Check the runtime layer mapping and subsequent smoke setup.
- The test injects the contact response. It follows stationary subtype zero and checks CPU state, not rendering. A later wreck packet has a different failure branch and independent occupancy. Do not use its early exit to infer the dust behavior or extrapolate to another title.
