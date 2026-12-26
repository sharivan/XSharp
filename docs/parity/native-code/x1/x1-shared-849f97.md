# X1 — Player hold guard, retained action and release draw

X1 USA v1.0, $84:9F97 at headerless file offset $021F97. This pair continues the opening-door and item paths from x1-boss-door and x1-life-cycle. The first hold copies the action twice and enters $18. Repeating it preserves both saves. Release consumes only the first save, clears the other and advances the gameplay seed before a bus comparison. All three sampled callers reach the same observation boundary.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0BAA | 1 | Player action. | `84:9F85`, `84:9F94`, `84:9FB0` |
| Low WRAM | $0C12 | 1 | Saved action used for restoration. | `84:9F8C`, `84:9FAD` |
| Low WRAM | $0C16 | 1 | Transient duplicate. Cleared before the RNG call. | `84:9F8F`, `84:9FB3` |
| Low WRAM | $0BA6 | 2 | Gameplay seed. X8 at release receives its new low byte. | `84:9FB6`, `84:9FBA` |
| Low WRAM | $1F9F | 1 | Static alternate branch only. | `84:9FA9` |
| Low WRAM | $1F81 | 1 | Conditional clear beyond the measured bus boundary. | `84:9FC5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:E082` | `85 9F 84` | encoded | `84:9F85` | `81:E081` | Save current action once. |
| `81:E0F0` | `AD 9F 84` | encoded | `84:9FAD` | `81:E0EF` | Restore and consume one RNG draw. |
| `81:E716` | `85 9F 84` | encoded | `84:9F85` | `81:E715` | Save current action once. |
| `81:E789` | `AD 9F 84` | encoded | `84:9FAD` | `81:E788` | Restore and consume one RNG draw. |
| `81:EB0F` | `85 9F 84` | encoded | `84:9F85` | `81:EB0E` | Save current action once. |
| `81:EB7D` | `AD 9F 84` | encoded | `84:9FAD` | `81:EB7C` | Restore and consume one RNG draw. |
| `84:9FB7` | `86 90 84` | encoded | `84:9086` | `84:9FB6` | Update $0BA6 once. The low A result is the new seed low byte. |
| `84:9F98` | `0A 9D 84` | encoded | `84:9D0A` | `84:9F97` | Absolute long ROM read independent of the current data bank. |
| `84:9F9C` | `F5 9A 84` | encoded | `84:9AF5` | `84:9F9B` | Absolute long ROM read independent of the current data bank. |
| `84:9FA2` | `0E 9D 84` | encoded | `84:9D0E` | `84:9FA1` | Absolute long ROM read independent of the current data bank. |
| `84:9FBC` | `00 80 00` | encoded | `00:8000` | `84:9FBB` | Base of the byte-indexed read. X8 in all six sampled caller sites. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:E081

Weapon refill admission. D addresses the item, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:E081   8   8   JSL $849F85       ; Save current action once.
```

### 81:E0EF

Weapon refill release.

```asm
; Source    M   X   Instruction       Interpretation
81:E0EF   8   8   JSL $849FAD       ; Restore and consume one RNG draw.
```

### 81:E715

Door admission. D addresses the item, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:E715   8   8   JSL $849F85       ; Save current action once.
```

### 81:E788

Door release.

```asm
; Source    M   X   Instruction       Interpretation
81:E788   8   8   JSL $849FAD       ; Restore and consume one RNG draw.
```

### 81:EB0E

Heart capacity admission. D addresses the item, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:EB0E   8   8   JSL $849F85       ; Save current action once.
```

### 81:EB7C

Heart capacity release.

```asm
; Source    M   X   Instruction       Interpretation
81:EB7C   8   8   JSL $849FAD       ; Restore and consume one RNG draw.
```

### 84:9F85

The two saved bytes are shared globally, independent of the item slot. There is no stack of previous actions.

```asm
; Source    M   X   Instruction       Interpretation
84:9F85   8   8   LDA $0BAA
84:9F88   8   8   CMP #$18
84:9F8A   8   8   BEQ $84:9FAC      ; Already $18 returns with C and Z set from CMP.
84:9F8C   8   8   STA $0C12         ; Save for restoration.
84:9F8F   8   8   STA $0C16         ; Publish a second copy.
84:9F92   8   8   LDA #$18
84:9F94   8   8   STA $0BAA         ; Enter hold before inspecting ROM.
```

### 84:9F97

The ordinary pinned-image path ends at the first equality. Read the three literal targets as ROM bytes, independent of DBR.

```asm
; Source    M   X   Instruction       Interpretation
84:9F97   8   8   LDA $849D0A       ; Read one byte.
84:9F9B   8   8   CMP $849AF5       ; The first two bytes agree on this revision.
84:9F9F   8   8   BEQ $84:9FAC      ; Taken in all measured new holds, C = Z = 1.
84:9FA1   8   8   CMP $849D0E       ; Second comparison is a static alternative.
84:9FA5   8   8   BEQ $84:9FAC
84:9FA7   8   8   LDA #$80
84:9FA9   8   8   TSB $1F9F         ; Possible bit set on the double mismatch. No write in either observed hold case.
84:9FAC   8   8   RTL               ; RTL with D and widths unchanged.
```

### 84:9FAD

Release as documented in x1-life-cycle. The argument is global. No test for action $18 occurs on this path.

```asm
; Source    M   X   Instruction       Interpretation
84:9FAD   8   8   LDA $0C12
84:9FB0   8   8   STA $0BAA         ; Restore from $0C12, which persists.
84:9FB3   8   8   STZ $0C16         ; Clear only the second copy.
84:9FB6   8   8   JSL $849086       ; Update $0BA6 once. The low A result is the new seed low byte.
```

### 84:9FBA

TAX is a byte transfer in the reviewed item contexts. The probe stops at $9FBF before accessing bank $40. The rest is disassembly only.

```asm
; Source    M   X   Instruction       Interpretation
84:9FBA   8   8   TAX               ; Select one of 256 positions with the draw's low byte.
84:9FBB   8   8   LDA $008000,X     ; Read the supported ROM address without changing B.
84:9FBF   8   8   CMP $408000,X     ; External bus behavior is unresolved.
84:9FC3   8   8   BEQ $84:9FC8
84:9FC5   8   8   STZ $1F81         ; This write requires a condition outside the measured prefix.
84:9FC8   8   8   RTL               ; Static long return.
```

## Sources

- `docs/parity/native-code/x1/x1-boss-door.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-pool-f336-01.md`
- `docs/parity/native-code/x1/x1-shared-84a041.md`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp/Engine/NativeX1HeartTank.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x1_bank84_suffixes.py`

## Open questions

- Regression case. Start the refill, door or heart admission at action six. A second admission while $18 must leave both saves equal to six. Release restores six, keeps $0C12 = 6 and clears $0C16. Seed $1234 becomes $366A, X becomes $6A and B stays $9C, the low byte of the tripled previous seed.
- BossDoor.OnPlayerCrossing and CompleteNativeX1HeartTankAcquiring each schedule a draw at the transition. RNG.NextValue returns the committed word. Its low byte is sufficient here. BossDoor's source comment uses different addresses for the crossing and release. In this pinned image the JSL is at $81:E788 and enters $84:9FAD.
- The samples begin at admitted caller sites. Eligibility and the number of frozen updates belong to the original item notes. The tests do not model the bank $40 device read or assert its memory effects. A complete return trace on hardware is still needed.
