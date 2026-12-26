# X2 — X2 class $11 floor sinking and fractional carry

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c, $08:D589 at headerless file offset $045589. The lower terrain lookup multiplies the six-bit class by two and keeps the actor base in $002C. Table offset $22 selects a fixed sink with a successful support return. The 13 base foreground layouts have no decoded material $11 placements. The handler is exercised through the genuine dispatch table with controlled inputs. No gameplay placement is inferred from code identity or from inactive directory rows.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch at D=0 | $2C | 2 | Actor base saved by the sample. Regression uses the player record at $09D8. | `08:D58B` |
| Actor indexed by X | +$07 | 3 | Little-endian Y in 1/256 pixel units. The addition uses a 16-bit low result and an 8-bit high update. | `08:D58D`, `08:D592`, `08:D596`, `08:D59A` |
| Actor indexed by X | +$2F | 1 | Set to eight without subtraction here. Distinct from the support bit in +$2B. | `08:D5A0` |
| Scratch at D=0 | $1E | 1 | Set to $63 even if the addition wraps. This handler does not test the previous value. | `08:D5A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D1CC` | `89 D5` | `08` | `08:D589` | `08:D18E` | Word at byte offset $22 for class $11. Fractional sinking. |
| `08:D1E2` | `51 D3` | `08` | `08:D351` | `08:D18E` | Word at byte offset $38 for class $1C. Empty response returning A=0. The controlled negative case retains all three bytes of Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D18E

Shared floor dispatcher. The terrain-slopes review covers the surrounding sample and common success path.

```asm
; Source    M   X   Instruction       Interpretation
08:D18E   8  16   JSR ($D1AA,X)     ; JSR through the program-bank table at $08:D1AA. Class $11 arrives with X=$0022. On return, Z clear sets actor +$2B bit 2 in the common caller.
```

### 08:D589

Class $11 with direct page zero, DBR=$06, byte accumulator and word indices. Enter with binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
08:D589   8  16   REP #$21          ; Select a word accumulator and clear carry regardless of the incoming condition.
08:D58B  16  16   LDX $2C           ; Recover the full actor pointer in X.
08:D58D  16  16   LDA $07,X         ; Read fractional Y and the low integer byte together.
08:D58F  16  16   ADC #$0020        ; Add 32 subpixels, one eighth of a pixel. A crossing of the low 16 bits sets carry.
08:D592  16  16   STA $07,X         ; Write the low word without changing carry.
08:D594  16  16   SEP #$20          ; Return to byte A and keep C.
08:D596   8  16   LDA $09,X         ; Load the high integer byte.
08:D598   8  16   ADC #$00          ; Propagate carry to the high byte. Final C indicates wrap of all 24 bits.
08:D59A   8  16   STA $09,X         ; Preserve the wrapped high byte.
08:D59C   8  16   SEP #$20          ; The repeated width selection leaves A at eight bits.
08:D59E   8  16   LDA #$08          ; Use a nonzero value independent of the original displacement.
08:D5A0   8  16   STA $2F,X         ; Write actor +$2F. The next reach calculation can observe this gate.
08:D5A2   8  16   LDA #$63          ; Load the scratch marker, not the material class.
08:D5A4   8  16   STA $1E           ; Set scratch $001E. The raw material byte stored on the actor remains unchanged.
08:D5A6   8  16   LDA #$01          ; Report success. N and Z are clear, C and V still reflect the high-byte addition.
08:D5A8   8  16   RTS               ; Return to the table caller in the same bank. X holds the slot, Y is unchanged.
```

## Sources

- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-service-08cb60.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-layouts/README.md`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `tools/parity/test_x1_mud.py`
- `tools/parity/test_x2_mud.py`

## Open questions

- Regression case. At $08:D18E use class $11 and Y=$66FFF0. The 24-bit result is $670010. Class $1C through $08:D351 leaves Y unchanged. The support bit and scratch $1E distinguish these cases even when the low bytes happen to agree. A live map mutation introducing class $11 remains unverified.
- All 32 handler bytes match X1 $84:992C, X2 $08:D589 and X3 $04:C95C. Their program-bank table words are at $84:963E, $08:D1CC and $04:C575. The tests check arithmetic overflow and the alternate $1C selection on each image. The base census separates 104 unsupported map occurrences in X1 and two in X2. It excludes later mutations, unused rows and secondary layouts.
- CollisionData.IsMud also accepts TOP_MUD ($1C) and the managed terrain code can apply the same sinking increment to either type. The ROM table gives $1C the zero return. No matching $1C placement was identified among the decoded base cells, so this is a conditional difference in classification. The use of the $63 scratch value beyond this dispatch remains open.
