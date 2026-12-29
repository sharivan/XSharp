# X1 — Crag Man first floor, quarter rebound and landing children

X1 USA v1.0, $83:D936 at headerless file offset $01D936. The first floor branch selects sequence six and reverses one quarter of the signed downward speed. The three preset children precede five successful random allocations. The latter consume fifteen RNG calls in addition to the ordinary stage draw.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$1C | 2 | Upward velocity, signed 8.8. | `83:D92E`, `83:D936` |
| Actor direct page | +$2B | 1 | Terrain flags. | `83:D916` |
| Actor direct page | +$34 | 1 | Remaining child count. | `83:D93E`, `83:D945`, `83:DAB4`, `83:DAFA`, `83:DB60` |
| Actor direct page | +$3A | 1 | Preset base zero. | `83:D93A`, `83:DAB1` |
| Child indexed by X | +$1A | 2 | Horizontal rate. | `83:DAEC`, `83:DB38` |
| Child indexed by X | +$1C | 2 | Vertical rate. | `83:DAF2`, `83:DB46` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D90F` | `E8 81 82` | encoded | `82:81E8` | `83:D90E` | Vertical integration. |
| `83:D913` | `BE 91 84` | encoded | `84:91BE` | `83:D912` | Terrain. |
| `83:D91F` | `07 8F 84` | encoded | `84:8F07` | `83:D91E` | Start sequence. |
| `83:D941` | `93 DA` | `83` | `83:DA93` | `83:D940` | Fixed effects. |
| `83:D948` | `01 DB` | `83` | `83:DB01` | `83:D947` | Random effects. |
| `83:DA94` | `D3 82 82` | encoded | `82:82D3` | `83:DA93` | Small effect allocator. |
| `83:DB15` | `86 90 84` | encoded | `84:9086` | `83:DB14` | Parameter draw. |
| `83:DB27` | `86 90 84` | encoded | `84:9086` | `83:DB26` | Horizontal draw. |
| `83:DB3C` | `86 90 84` | encoded | `84:9086` | `83:DB3B` | Vertical draw. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D038` | `035038` | `83:DAC7` | 3 | 2 | 2 | 6 | First landing in descending row order. Signed X displacement. |
| `86:D044` | `035044` | `83:DAD6` | 3 | 2 | 2 | 6 | First landing in descending row order. Signed Y displacement. |
| `86:D050` | `035050` | `83:DAE3` | 3 | 2 | 2 | 6 | First landing in descending row order. Horizontal rate. |
| `86:D05C` | `03505C` | `83:DAEF` | 3 | 2 | 2 | 6 | First landing in descending row order. Upward rate. |
| `86:D068` | `035068` | `83:DAB8` | 3 | 1 | 1 | 3 | First landing in descending row order. Parameter byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:D90E

Falling phase. Perform the movement before testing the floor.

```asm
; Source    M   X   Instruction       Interpretation
83:D90E   8   8   JSL $8281E8       ; Subtract $0040 from upward speed and integrate.
83:D912   8   8   JSL $8491BE       ; Sample the original foreground with the active record.
83:D916   8   8   LDA $2B
83:D918   8   8   AND #$04
83:D91A   8   8   BEQ $83:D94A      ; Without bit two, retain phase four.
83:D91C   8   8   LDA #$06
83:D91E   8   8   JSL $848F07       ; Start sequence six on the first floor.
83:D922   8   8   LDA #$06
83:D924   8   8   STA $01           ; Enter the rebound phase.
83:D926   8   8   LDA #$20
83:D928   8   8   JSL $8088A2       ; Submit a single request on the impact branch.
83:D92C   8   8   REP #$20
83:D92E  16   8   LDA $1C
83:D930  16   8   EOR #$FFFF        ; Negate the negative upward word.
83:D933  16   8   INC A
83:D934  16   8   LSR A
83:D935  16   8   LSR A
83:D936  16   8   STA $1C           ; Two logical shifts give 448, 496, 512, 496 and 480 subpixels upward.
83:D938  16   8   SEP #$20
83:D93A   8   8   STZ $3A
83:D93C   8   8   LDA #$03
83:D93E   8   8   STA $34
83:D940   8   8   JSR $DA93         ; Three fixed rows in descending order.
83:D943   8   8   LDA #$05
83:D945   8   8   STA $34
83:D947   8   8   JSR $DB01         ; Five independently randomized children.
83:D94A   8   8   LDA #$7F
83:D94C   8   8   STA $27
83:D94E   8   8   RTS
```

### 83:DA93

Allocate a small effect.

```asm
; Source    M   X   Instruction       Interpretation
83:DA93   8   8   JSL $8282D3       ; The first call has short indexes. Later iterations return here with long indexes.
```

### 83:DA97

Preset rows from bank $86.

```asm
; Source    M   X   Instruction       Interpretation
83:DA97   8  16   BNE $83:DAFE      ; Each of these calls finds room.
83:DA99   8  16   INC $0000,X
83:DA9C   8  16   LDA #$2B
83:DA9E   8  16   STA $000A,X       ; Effect $2B.
83:DAA1   8  16   LDA $11
83:DAA3   8  16   STA $0011,X
83:DAA6   8  16   STZ $001F,X
83:DAA9   8  16   LDA #$40
83:DAAB   8  16   STA $001E,X
83:DAAE   8  16   LDA #$00
83:DAB0   8  16   XBA
83:DAB1   8  16   LDA $3A
83:DAB3   8  16   CLC
83:DAB4   8  16   ADC $34
83:DAB6   8  16   DEC A
83:DAB7   8  16   TAY               ; Base zero and descending count give rows 2, 1, 0.
83:DAB8   8  16   LDA $D068,Y       ; Read the parameter before doubling the index.
83:DABB   8  16   STA $000B,X
83:DABE   8  16   TYA
83:DABF   8  16   ASL A
83:DAC0   8  16   TAY
83:DAC1   8  16   LDA $11
83:DAC3   8  16   ASL A
83:DAC4   8  16   ASL A
83:DAC5   8  16   REP #$20
83:DAC7  16  16   LDA $D038,Y       ; Read the signed X displacement.
83:DACA  16  16   BCC $83:DAD0      ; The pre-aim body uses the same orientation on both approaches.
```

### 83:DAD0

Unmirrored placement and first rate lookup.

```asm
; Source    M   X   Instruction       Interpretation
83:DAD0  16  16   CLC
83:DAD1  16  16   ADC $05
83:DAD3  16  16   STA $0005,X       ; Store body X plus 11, −10 or 0.
83:DAD6  16  16   LDA $D044,Y       ; Y displacements +4, +9 and −13.
83:DAD9  16  16   CLC
83:DADA  16  16   ADC $08
83:DADC  16  16   STA $0008,X
83:DADF  16  16   LDA $10
83:DAE1  16  16   ASL A
83:DAE2  16  16   ASL A
83:DAE3  16  16   LDA $D050,Y       ; The word index is still 4, 2 or 0.
83:DAE6  16  16   BCC $83:DAEC      ; No negation on the tested impacts.
```

### 83:DAEC

Write speeds and spend a slot.

```asm
; Source    M   X   Instruction       Interpretation
83:DAEC  16  16   STA $001A,X       ; Horizontal rates 805, −560 and 0.
83:DAEF  16  16   LDA $D05C,Y       ; Upward rates 895, 1059 and 1383.
83:DAF2  16  16   STA $001C,X
83:DAF5  16  16   STZ $000C,X
83:DAF8  16  16   SEP #$20
83:DAFA   8  16   DEC $34
83:DAFC   8  16   BNE $83:DA93      ; Continue until all three slots are filled.
83:DAFE   8  16   SEP #$30
83:DB00   8   8   RTS
```

### 83:DB01

Try the next random slot.

```asm
; Source    M   X   Instruction       Interpretation
83:DB01   8   8   JSL $8282D3       ; Returns long indexes on each attempt.
```

### 83:DB05

Three draws per successful random allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:DB05   8  16   BNE $83:DB64      ; No random draws before allocation.
83:DB07   8  16   INC $0000,X
83:DB0A   8  16   LDA #$2B
83:DB0C   8  16   STA $000A,X
83:DB0F   8  16   LDA $11
83:DB11   8  16   STA $0011,X
83:DB14   8  16   JSL $849086       ; First draw in byte mode.
83:DB18   8  16   LDA #$00
83:DB1A   8  16   XBA               ; Expose the hidden byte with a zero high byte.
83:DB1B   8  16   AND #$0F
83:DB1D   8  16   TAY
83:DB1E   8  16   LDA $D0AE,Y       ; Parameter index in 0 through 15.
83:DB21   8  16   STA $000B,X
83:DB24   8  16   REP #$20
83:DB26  16  16   JSL $849086       ; Second draw in word mode.
83:DB2A  16  16   LSR A             ; Carry selects the sign of the horizontal rate.
83:DB2B  16  16   AND #$001E
83:DB2E  16  16   TAY
83:DB2F  16  16   LDA $D06E,Y       ; Read a magnitude using an even byte index.
83:DB32  16  16   BCC $83:DB38      ; Both signs occur.
83:DB34  16  16   EOR #$FFFF
83:DB37  16  16   INC A
83:DB38  16  16   STA $001A,X
83:DB3B  16  16   JSL $849086       ; Third draw supplies a separate vertical index.
83:DB3F  16  16   AND #$001E
83:DB42  16  16   TAY
83:DB43  16  16   LDA $D08E,Y       ; Positive upward rate.
83:DB46  16  16   STA $001C,X
83:DB49  16  16   LDA $05
83:DB4B  16  16   STA $0005,X       ; Use integer body X.
83:DB4E  16  16   LDA $08
83:DB50  16  16   STA $0008,X       ; Use the newly settled body Y.
83:DB53  16  16   STZ $000C,X
83:DB56  16  16   SEP #$20
83:DB58   8  16   STZ $001F,X
83:DB5B   8  16   LDA #$40
83:DB5D   8  16   STA $001E,X
83:DB60   8  16   DEC $34
83:DB62   8  16   BNE $83:DB01      ; Only the first call enters with short indexes.
83:DB64   8  16   SEP #$30
83:DB66   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-crag-man.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`
- `XSharp.Tests/CragManArrivalTests.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/test_x1_chameleon_cragman.py`

## Open questions

- Stage 02 marker indices 25, 26, 28, 29 and 30 in that order. Separate approaches use the original checkpoint-zero foreground, the READY sequence and 33 right inputs through visit 207. Each then runs the reset seed store and supplies one starting alignment. Controller data and queue consumption are the only further inputs. The scheduler uses the shared WRAM action and suffix probes from test_x1_chameleon_axemax. The intervening cartridge check, external feedback, device work, interrupts, rendering and the route between alignments remain outside these calls.
- Trigger age zero keeps the placement Y. For age t before impact, Y in subpixels is initial Y times 256 plus 32t(t+1). Floor ages 28, 31, 32, 31 and 30 settle at Y 687, 719, 687, 687 and 671 with fractions 128, 0, 0, 0 and 64. The test verifies the entire descent and rebound, including the fractional remainders on the second floor.
- The fixed children occupy $1968, $1988 and $19A8. The random group occupies $19C8 through $1A48. The post-impact stage seeds are $B3F8, $F458, $8245, $8640 and $558C. These depend on the supplied starting points. The larger fatal allocation path and the later rendering of debris are separate questions.
- A07 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. CragMan.DoPhysics has the first reversal and request. The tested code path there does not schedule these eight children or their fifteen draws.
