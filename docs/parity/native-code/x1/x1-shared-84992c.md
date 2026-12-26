# X1 — X1 class $11 floor sinking and fractional carry

X1 USA SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1, $84:992C at headerless file offset $02192C. The lower terrain lookup multiplies the six-bit class by two and keeps the actor base in $002C. Table offset $22 selects a fixed sink with a successful support return. The standard stage 02 foreground has 158 occurrences on three map IDs. The exposed center at X=5448 has two mud cells at Y=432 and 448 over solid material $3B at 464. Use this map to test the handler. Synthetic receiver traces with uninitialized terrain cannot establish a stage-specific material.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch at D=0 | $2C | 2 | Actor base saved by the sample. Regression uses the player record at $0BA8. | `84:992E` |
| Actor indexed by X | +$07 | 3 | Little-endian Y in 1/256 pixel units. The addition uses a 16-bit low result and an 8-bit high update. | `84:9930`, `84:9935`, `84:9939`, `84:993D` |
| Actor indexed by X | +$2F | 1 | Set to eight without subtraction here. Distinct from the support bit in +$2B. | `84:9943` |
| Scratch at D=0 | $1E | 1 | Set to $63 even if the addition wraps. This handler does not test the previous value. | `84:9947` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:963E` | `2C 99` | `84` | `84:992C` | `84:9600` | Word at byte offset $22 for class $11. Fractional sinking. |
| `84:9654` | `7A 97` | `84` | `84:977A` | `84:9600` | Word at byte offset $38 for class $1C. Empty response returning A=0. The controlled negative case retains all three bytes of Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:9600

Shared floor dispatcher. The terrain-slopes review covers the surrounding sample and common success path.

```asm
; Source    M   X   Instruction       Interpretation
84:9600   8  16   JSR ($961C,X)     ; JSR through the program-bank table at $84:961C. Class $11 arrives with X=$0022. On return, Z clear sets actor +$2B bit 2 in the common caller.
```

### 84:992C

Class $11 with direct page zero, DBR=$86, byte accumulator and word indices. Enter with binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
84:992C   8  16   REP #$21          ; Select a word accumulator and clear carry regardless of the incoming condition.
84:992E  16  16   LDX $2C           ; Recover the full actor pointer in X.
84:9930  16  16   LDA $07,X         ; Read fractional Y and the low integer byte together.
84:9932  16  16   ADC #$0020        ; Add 32 subpixels, one eighth of a pixel. A crossing of the low 16 bits sets carry.
84:9935  16  16   STA $07,X         ; Write the low word without changing carry.
84:9937  16  16   SEP #$20          ; Return to byte A and keep C.
84:9939   8  16   LDA $09,X         ; Load the high integer byte.
84:993B   8  16   ADC #$00          ; Propagate carry to the high byte. Final C indicates wrap of all 24 bits.
84:993D   8  16   STA $09,X         ; Preserve the wrapped high byte.
84:993F   8  16   SEP #$20          ; The repeated width selection leaves A at eight bits.
84:9941   8  16   LDA #$08          ; Use a nonzero value independent of the original displacement.
84:9943   8  16   STA $2F,X         ; Write actor +$2F. The next reach calculation can observe this gate.
84:9945   8  16   LDA #$63          ; Load the scratch marker, not the material class.
84:9947   8  16   STA $1E           ; Set scratch $001E. The raw material byte stored on the actor remains unchanged.
84:9949   8  16   LDA #$01          ; Report success. N and Z are clear, C and V still reflect the high-byte addition.
84:994B   8  16   RTS               ; Return to the table caller in the same bank. X holds the slot, Y is unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/native-code/x1/x1-terrain-motion.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-layouts/README.md`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `tools/parity/test_x1_mud.py`
- `tools/parity/test_x2_mud.py`

## Open questions

- Regression case. Use the stage 02 layout with player descriptor $A552, X=5448 and Y=416. Apply only the terrain pass, feeding zero vertical velocity and previous Y equal to current Y. Support remains set through 256 mud visits to Y=448. Visit 257 samples $3B and snaps to Y=447, clearing +$2F. At initial Y=410, the extra six-pixel reach can find mud once. With +$2F=8 the next visit samples air, drops support and retains the fractional increment.
- A three-pixel horizontal displacement survives intact at Y=416 and becomes one pixel at Y=436, with either sign and the original fraction. The latter reaches the separate side correction at $84:93FF before sinking. ApplyMudResistance and ApplyFloorMotion use the same integer-halving and 32-subpixel constants. Gravity, actor scheduling and edge occupancy were not inferred from these isolated visits.
- All 32 handler bytes match X1 $84:992C, X2 $08:D589 and X3 $04:C95C. Their program-bank table words are at $84:963E, $08:D1CC and $04:C575. The tests check arithmetic overflow and the alternate $1C selection on each image. The base census separates 104 unsupported map occurrences in X1 and two in X2. It excludes later mutations, unused rows and secondary layouts.
- CollisionData.IsMud also accepts TOP_MUD ($1C) and the managed terrain code can apply the same sinking increment to either type. The ROM table gives $1C the zero return. No matching $1C placement was identified among the decoded base cells, so this is a conditional difference in classification. The use of the $63 scratch value beyond this dispatch remains open.
