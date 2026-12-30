# X1 — Chill Penguin five action rows, body contact map and four rectangles

X1 USA v1.0, $81:B646 at headerless file offset $00B646. All 80 choices at $86:C45B were read through the original generator and action lookup. The next table is a different index. Body scripts in group $67 produce pose numbers zero through 20. Each masked pose selects one of four short contact pointers. The test follows every one of those pose numbers through the pointer store and supplies equal centers to the rectangle comparator. This separates the ordinary, sliding, recoil and airborne boxes from the larger terrain descriptor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Penguin direct page | +$02 | 1 | Even previous action and next choice. | `81:B62C`, `81:C00F`, `81:C025` |
| Penguin direct page | +$03 | 1 | Reset to zero at each draw. | `81:C027` |
| Penguin direct page | +$17 | 1 | Low seven bits are the pose number. | `81:B641`, `81:B643` |
| Penguin direct page | +$20 | 2 | Terrain pointer during motion and body contact pointer afterward. | `81:B628`, `81:B654` |
| Low WRAM | $0000 | 1 | Saved generator row offset, independent of the direct page. | `81:C014`, `81:C01E` |
| Bank $86 | $C437 | 16 | Four signed X/Y displacement and unsigned half-extent records. Raw offsets are (0,2), (−8,8), (10,−7), (−2,−12) before facing adjustment. | `81:B651`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| Bank $86 | $C45B | 80 | Five groups of sixteen next-action offsets. | `81:C022` |
| Bank $86 | $C4AB | 21 | Body selectors tested here. Poses 9 and 10 select slide, 11 and 12 recoil, 14 and 15 airborne. Other tested poses select the ordinary rectangle. | `81:B646` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B6E9` | `F5 B6` | `81` | `81:B6F5` | `81:B62E` | Offset $00. Ice opening. |
| `81:B6EB` | `8C B7` | `81` | `81:B78C` | `81:B62E` | Offset $02. Lever. |
| `81:B6ED` | `84 B8` | `81` | `81:B884` | `81:B62E` | Offset $04. Slide. |
| `81:B6EF` | `31 B9` | `81` | `81:B931` | `81:B62E` | Offset $06. Jump. |
| `81:B6F1` | `F2 B9` | `81` | `81:B9F2` | `81:B62E` | Offset $08. Breath. |
| `81:B6F3` | `B5 BA` | `81` | `81:BAB5` | `81:B62E` | Offset $0A. Recoil, excluded from the five selector rows. |
| `81:B626` | `2D C4` | `86` | `86:C42D` | `81:B625` | Base terrain descriptor during motion. |
| `81:B647` | `AB C4` | `86` | `86:C4AB` | `81:B646` | Map masked pose to rectangle number. |
| `81:B652` | `37 C4` | `86` | `86:C437` | `81:B651` | Base of four body rectangles. |
| `81:C018` | `86 90 84` | encoded | `84:9086` | `81:C017` | Generator update. |
| `81:C023` | `5B C4` | `86` | `86:C45B` | `81:C022` | Next action lookup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C437` | `034437` | `84:9C80`, `84:9C4E`, `84:9C59` | 4 | 4 | 2 + 1 + 1 | 16 | Operand `86:0000`, first byte index 50231. Direct selector controls pass each stored pointer to $84:9C0E. The recorded reads include the repeated load at $84:9CCE after horizontal acceptance. |
| `86:C45B` | `03445B` | `81:C022` | 80 | 1 | 1 | 80 | All 16 columns of each of five action rows. Seeds $0100 through $010F advance the high byte to three and rotate the selected low nibble by three. |
| `86:C4AB` | `0344AB` | `81:B646` | 21 | 1 | 1 | 21 | Every pose selected by the controlled body script set 0, 1, 2, 4, 5, 7, 8 and 9. This bounds the measured subset only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B61F

Combat uses M8/X8, D on Penguin and DBR $86. The tests observe this bank during each indexed data read. The action table instead lives in program bank $81.

```asm
; Source    M   X   Instruction       Interpretation
81:B61F   8   8   LDA $33
81:B621   8   8   TSB $11
81:B623   8   8   REP #$20
81:B625  16   8   LDA #$C42D        ; Install the terrain descriptor before calling the action.
81:B628  16   8   STA $20
81:B62A  16   8   SEP #$20
81:B62C   8   8   LDX $02           ; The even action is already a byte displacement.
81:B62E   8   8   JSR ($B6E9,X)     ; Call the action. Any script selection there can change the body contact record on return.
```

### 81:B641

Body contact pointer selection after the action.

```asm
; Source    M   X   Instruction       Interpretation
81:B641   8   8   LDA $17
81:B643   8   8   AND #$7F          ; Discard the high update bit.
81:B645   8   8   TAX
81:B646   8   8   LDA $C4AB,X       ; Index the body map at $86:C4AB.
81:B649   8   8   ASL A             ; Two byte shifts scale the selected record by four.
81:B64A   8   8   ASL A
81:B64B   8   8   REP #$20
81:B64D  16   8   AND #$00FF        ; After widening the accumulator, discard its old high byte.
81:B650  16   8   CLC
81:B651  16   8   ADC #$C437        ; Add $C437. Tested contact pointers are $C437, $C43B, $C43F and $C443.
81:B654  16   8   STA $20           ; Replace the terrain pointer in this slot before the weapon scan.
81:B656  16   8   SEP #$20          ; Return to byte A.
```

### 81:C00F

The selector runs before that post-action map lookup on the final recovery visit. A separate direct control spans all 80 inputs.

```asm
; Source    M   X   Instruction       Interpretation
81:C00F   8   8   LDA $02           ; Read the previous even action. No local bound check.
81:C011   8   8   ASL A
81:C012   8   8   ASL A
81:C013   8   8   ASL A
81:C014   8   8   STA $0000         ; Three shifts produce row starts 0, 16, 32, 48 or 64. The caller clears recoil to use row zero.
81:C017   8   8   JSL $849086       ; Advance the shared generator once.
81:C01B   8   8   AND #$0F          ; Keep the low nibble of the new state.
81:C01D   8   8   CLC
81:C01E   8   8   ADC $0000         ; Add the saved row.
81:C021   8   8   TAX
81:C022   8   8   LDA $C45B,X       ; Fetch one byte. The last column of the last row ends at $C4AA.
81:C025   8   8   STA $02           ; Publish the chosen even displacement.
81:C027   8   8   STZ $03           ; Even a repeated action restarts at zero. STZ preserves Z from LDA.
81:C029   8   8   RTS
```

### 84:9C4E

Shared comparator. D is now zero, X holds the boss descriptor and Y the other descriptor. These tests supply $A552 for the latter.

```asm
; Source    M   X   Instruction       Interpretation
84:9C4E   8  16   LDA $0002,X       ; Half-width byte at offset two.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the other half-width.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X       ; Half-height byte at offset three.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the other half-height.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 84:9C80

Read both displacement bytes before isolating the horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
84:9C80  16  16   LDA $0000,X       ; The word covers offsets zero and one.
84:9C83  16  16   AND #$00FF        ; Keep only byte zero.
84:9C86  16  16   BIT #$0080        ; Check bit seven before sign extension.
```

### 84:9CCE

Vertical displacement read after horizontal acceptance.

```asm
; Source    M   X   Instruction       Interpretation
84:9CCE  16  16   LDA $0001,X       ; Reload byte one and the neighboring half-width.
84:9CD1  16  16   AND #$00FF        ; Keep the low byte.
84:9CD4  16  16   BIT #$0080        ; Check the displacement sign.
```

## Sources

- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-shared-81b536.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-pool-f793-06.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_bank81_actors.py`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp.Tests/ChillPenguinAttackTests.cs`
- `tools/parity/test_x1_penguin_actions.py`

## Open questions

- XSharp b92b4c05 SelectAttack has the same cumulative cut points for the five rows. Its comment names $81:C019, inside the long call at $81:C017 in this revision. The tested selector begins at $81:C00F. The table checks use thresholds from that source without running the managed selector.
- The test directly requests each named body script, advances its actual CPU clock to the first repeated pointer, then invokes the map and rectangle routines with controlled inputs. Poses of linked objects, other scripts and nearby bytes past $C4BF receive no table credit. No inference about displayed frames or eligibility of a player hit follows from these calls.
- The controlled boss scans use the original foreground for stages 08 and 0A, supplied camera limits, initial fractions, resource keys and player coordinates. Only the first boss slot advances. Four successful ice requests at visits 245, 300, 355 and 410 precede the draw at 535. The test supplies the generator state for that draw. Action visit one is the next boss dispatch. The other actors, device work, live inputs and console timing remain outside this comparison.
