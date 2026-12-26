# X2 — Alternating eight-effect tail and preserved slot links

Entry `$03:8B7C` at file offset `$018B7C` in the unheadered image. The final effect group enters by JSR from $03:9CB3 or by JMP from the singleton path at $03:89E8. D names the source, DBR=$06, binary arithmetic and byte A are expected. The loop widens indexes, starts Y at seven and requests eight more type-one ID $2B records. Odd Y selects $40 and even Y selects $3F. It uses two different velocity tables and the live attribute at +$11. No link clear precedes the coordinate copy.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent at D | +$11 | 1 | Live attribute copied directly. | `03:8B98` |
| Child at X | +$0A | 2 | ID $2B and alternating parameters $40 or $3F. | `03:8B8C`, `03:8B95` |
| Child at X | +$11 | 1 | Copy of source +$11. | `03:8B9A` |
| Child at X | +$1A | 4 | Signed horizontal and upward velocity words. | `03:8BB7`, `03:8BC5` |
| Child at X | +$1E | 2 | Vertical acceleration 48 and horizontal acceleration zero. | `03:8B9D`, `03:8BA2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:89E6` | `11 8B` | `03` | `03:8B11` | `03:89E5` | Run the first group of nine. |
| `03:89E9` | `7C 8B` | `03` | `03:8B7C` | `03:89E8` | Tail-call this group directly, skipping the pair of ID $37 effects. |
| `03:8B82` | `97 DA 00` | encoded | `00:DA97` | `03:8B81` | Try a fresh allocation even after the previous caller failed. |
| `03:8BA8` | `D4 E2 08` | encoded | `08:E2D4` | `03:8BA7` | Copy integer position without clearing the link. |
| `03:8BAD` | `42 CB 08` | encoded | `08:CB42` | `03:8BAC` | Draw an even offset for the horizontal word. |
| `03:8BBB` | `42 CB 08` | encoded | `08:CB42` | `03:8BBA` | Draw a second even offset for vertical speed. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B2D8` | `0332D8` | `03:8BB4` | 4 | 2 | 2 | 8 | Signed horizontal velocity choices of the final group. |
| `06:B2E0` | `0332E0` | `03:8BC2` | 4 | 2 | 2 | 8 | Upward velocity choices of the final group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:89E1

Alternate sequence in the vehicle controller.

```asm
; Source    M   X   Instruction       Interpretation
03:89E1   8   8   LDA #$1E
03:89E3   8   8   STA $2C           ; Set the local delay to thirty.
03:89E5   8   8   JSR $8B11         ; Run the first group of nine.
03:89E8   8   8   JMP $8B7C         ; Tail-call this group directly, skipping the pair of ID $37 effects.
```

### 03:8B7C

Alternating ID $2B parameter loop.

```asm
; Source    M   X   Instruction       Interpretation
03:8B7C   8   8   REP #$10          ; Widen X and Y.
03:8B7E   8  16   LDY #$0007        ; Count seven down to zero, inclusive.
03:8B81   8  16   JSL $00DA97       ; Try a fresh allocation even after the previous caller failed.
03:8B85   8  16   BNE $03:8BCE      ; Any failure ends this group.
03:8B87   8  16   INC $0000,X
03:8B8A   8  16   LDA #$2B
03:8B8C   8  16   STA $000A,X       ; Every record uses ID $2B.
03:8B8F   8  16   TYA
03:8B90   8  16   AND #$01          ; Odd or even remaining count controls the parameter.
03:8B92   8  16   CLC
03:8B93   8  16   ADC #$3F
03:8B95   8  16   STA $000B,X       ; Store $40 first, then $3F.
03:8B98   8  16   LDA $11
03:8B9A   8  16   STA $0011,X       ; Copy parent +$11 exactly.
03:8B9D   8  16   STZ $001F,X
03:8BA0   8  16   LDA #$30
03:8BA2   8  16   STA $001E,X       ; Vertical acceleration 48 and horizontal zero.
03:8BA5   8  16   REP #$20
03:8BA7  16  16   JSL $08E2D4       ; Copy integer position without clearing the link.
03:8BAB  16  16   PHY               ; Preserve the word loop counter.
03:8BAC  16  16   JSL $08CB42       ; Draw an even offset for the horizontal word.
03:8BB0  16  16   AND #$0006
03:8BB3  16  16   TAY
03:8BB4  16  16   LDA $B2D8,Y
03:8BB7  16  16   STA $001A,X       ; Store the first speed.
03:8BBA  16  16   JSL $08CB42       ; Draw a second even offset for vertical speed.
03:8BBE  16  16   AND #$0006
03:8BC1  16  16   TAY
03:8BC2  16  16   LDA $B2E0,Y
03:8BC5  16  16   STA $001C,X       ; Store upward speed before restoring Y.
03:8BC8  16  16   PLY
03:8BC9  16  16   SEP #$20
03:8BCB   8  16   DEY
03:8BCC   8  16   BPL $03:8B81      ; Stop on word underflow.
03:8BCE   8  16   SEP #$10          ; Both exits restore byte widths. The successful loop leaves Y=$FF and N set.
03:8BD0   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RideroidG.OnBreak represents a countdown. A single combined batch would change failure behavior, family selection and the order in which the two kinds of attributes reach children. The alternate source issues seventeen requests at full capacity, compared with nineteen for the mounted actor.
- Check all sixteen pairs of velocity indices using intercepted draws. Repeat with the real random routine and a prefilled +$0C word. The final eight children keep $ABBA where the first eleven cleared it. No downstream dependence on the retained link has been established.
- An allocation failure exits early without a velocity draw. This probe does not assume other slots remain stable between later game updates.
