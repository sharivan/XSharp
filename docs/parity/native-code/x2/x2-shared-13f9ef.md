# X2 — Shared Cx4 checks six and seven, full-span comparison and signature

Entry `$13:F9EF` at file offset `$09F9EF` in the unheadered image. Both diagnostic sequences execute checks six and seven before repeating the register comparison. In the detailed path they occupy secondary offsets twelve and fourteen. In the short path the offsets are six and eight. The first compares each of 48 bytes in descending order after command $5C. The second requires a three-byte signature in ascending order after command $89 and stops on the first differing byte. D=0, DBR=$06, M8/X8. Calls through $7E:2680 supply A=$0E, X=0. Each wrapper leaves $D1 two positions farther along, with X and the final flags determined by the reporting tail.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $D1 | 1 | Secondary displacement. Both routes advance to another pass of check zero after check seven. | `13:FA16`, `13:FA18`, `13:FA4E`, `13:FA50` |
| Low WRAM | $1F59 | 2 | Independent sticky result bytes for checks six and seven. | `13:FA0D`, `13:FA48` |
| Cx4 RAM | $6000 | 48 | Comparison window after command $5C, read from the end. | `13:FA03`, `13:FA06` |
| Cx4 I/O | $7F80 | 3 | Low, middle and high signature bytes, each read only if all earlier comparisons matched. | `13:FA31`, `13:FA38`, `13:FA3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F9F2` | `57 FA` | `13` | `13:FA57` | `13:F9F1` | Select label six. |
| `13:F9F5` | `D7 FA` | `13` | `13:FAD7` | `13:F9F4` | Mask NMI. |
| `13:F9FE` | `80 26 7E` | encoded | `7E:2680` | `13:F9FD` | Issue Y=$5C via WRAM. |
| `13:FA14` | `CE FA` | `13` | `13:FACE` | `13:FA13` | Enable NMI. |
| `13:FA1D` | `6F FA` | `13` | `13:FA6F` | `13:FA1C` | Report slot six. |
| `13:FA22` | `57 FA` | `13` | `13:FA57` | `13:FA21` | Select label seven. |
| `13:FA25` | `D7 FA` | `13` | `13:FAD7` | `13:FA24` | Mask NMI. |
| `13:FA2E` | `80 26 7E` | encoded | `7E:2680` | `13:FA2D` | Issue Y=$89 via WRAM. |
| `13:FA4C` | `CE FA` | `13` | `13:FACE` | `13:FA4B` | Enable NMI. |
| `13:FA55` | `6F FA` | `13` | `13:FA6F` | `13:FA54` | Report slot seven. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A316` | `032316` | `13:FA06` | 48 | 1 | 1 | 48 | Expected Cx4 window after command $5C. The code checks every position even if an earlier position differs. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F9EF

Check six. Read back 48 bytes.

```asm
; Source    M   X   Instruction       Interpretation
13:F9EF   8   8   LDA #$06
13:F9F1   8   8   JSR $FA57         ; Select label six.
13:F9F4   8   8   JSR $FAD7         ; Mask NMI.
13:F9F7   8   8   LDA #$0E
13:F9F9   8   8   LDY #$5C
13:F9FB   8   8   LDX #$00
13:F9FD   8   8   JSL $7E2680       ; Issue Y=$5C via WRAM.
13:FA01   8   8   LDX #$2F          ; Start at the last compared byte.
13:FA03   8   8   LDA $6000,X       ; Read Cx4 RAM through DBR $06.
13:FA06   8   8   CMP $A316,X       ; Compare to the corresponding expectation at $06:A316+X.
13:FA09   8   8   BEQ $13:FA10
13:FA0B   8   8   LDA #$01
13:FA0D   8   8   STA $1F59         ; Latch failure, retaining the remaining comparisons.
13:FA10   8   8   DEX
13:FA11   8   8   BPL $13:FA03      ; After byte zero the index underflows and N is set.
13:FA13   8   8   JSR $FACE         ; Enable NMI.
13:FA16   8   8   INC $D1           ; Advance the secondary displacement by two.
13:FA18   8   8   INC $D1
13:FA1A   8   8   LDA #$06
13:FA1C   8   8   JMP $FA6F         ; Report slot six.
```

### 13:FA1F

Check seven. Require a three-byte signature.

```asm
; Source    M   X   Instruction       Interpretation
13:FA1F   8   8   LDA #$07
13:FA21   8   8   JSR $FA57         ; Select label seven.
13:FA24   8   8   JSR $FAD7         ; Mask NMI.
13:FA27   8   8   LDA #$0E
13:FA29   8   8   LDY #$89
13:FA2B   8   8   LDX #$00
13:FA2D   8   8   JSL $7E2680       ; Issue Y=$89 via WRAM.
13:FA31   8   8   LDA $7F80         ; Compare the low byte first.
13:FA34   8   8   CMP #$36
13:FA36   8   8   BNE $13:FA46      ; Any mismatch jumps to the shared failure store.
13:FA38   8   8   LDA $7F81
13:FA3B   8   8   CMP #$43
13:FA3D   8   8   BNE $13:FA46      ; Skip the third read on middle-byte mismatch.
13:FA3F   8   8   LDA $7F82
13:FA42   8   8   CMP #$05
13:FA44   8   8   BEQ $13:FA4B      ; Only a complete $054336 little-endian signature bypasses the failure store.
13:FA46   8   8   LDA #$01
13:FA48   8   8   STA $1F5A         ; Set result seven to one.
13:FA4B   8   8   JSR $FACE         ; Enable NMI.
13:FA4E   8   8   INC $D1           ; Advance the secondary displacement by two.
13:FA50   8   8   INC $D1
13:FA52   8   8   LDA #$07
13:FA54   8   8   JMP $FA6F         ; Report slot seven.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression verifies both device command writes after relocation. Two single-byte errors at opposite ends leave the same 48 comparisons for test six. Each of three changed signature bytes in test seven changes which CPU reads are reached. Successful calls leave the pre-cleared result bytes zero.
- X2Cx4Geometry is a numerical helper. Its public API cannot represent the register sequence, signature check or staged result row. Keep this startup test separate from geometry comparisons when assessing engine coverage.
- The fixture supplies the expected span for the success case and single changes for failures. Actual response generation, contents after an interrupt and handling of a persistently busy device remain outside the probe.
