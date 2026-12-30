# X1 — Live cave fragment row and the first independent movement

X1 USA v1.0, $83:BEFE at headerless file offset $01BEFE. The scanner selects the third row of four fragment records from a running RNG. The burst loads columns three through zero into consecutive small slots and initializes them in the same scheduler pass. On the next pass their positions diverge using the per-column velocity words.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scanner direct page | +$33 | 1 | Selected row base. | `83:BED0`, `83:BEE3` |
| Fragment direct page | +$0B | 1 | Initial subtype becomes slot parity. | `83:F94D`, `83:F9AC` |
| Fragment indexed by X | +$1A | 2 | Horizontal subpixels. | `83:BF01` |
| Fragment indexed by X | +$1C | 2 | Vertical subpixels. | `83:BF07` |
| Fragment indexed by X | +$1E | 2 | Per-visit vertical decrement. | `83:BEF3`, `83:BEF6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:BEC9` | `86 90 84` | encoded | `84:9086` | `83:BEC8` | Select one row. |
| `83:BED3` | `D3 82 82` | encoded | `82:82D3` | `83:BED2` | Find a fragment slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CABA` | `034ABA` | `83:BEFE` | 4 | 2 | 2 | 8 | Operand `86:CAAA`, first byte index 16. Horizontal words, indices eleven through eight. |
| `86:CADA` | `034ADA` | `83:BF04` | 4 | 2 | 2 | 8 | Operand `86:CACA`, first byte index 16. Vertical words at the same doubled indices. |
| `86:CAF2` | `034AF2` | `83:BEE6` | 4 | 1 | 1 | 4 | Operand `86:CAEA`, first byte index 8. Initial subtypes at the undoubled indices. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:BEC3

Burst entry after the accepted cell.

```asm
; Source    M   X   Instruction       Interpretation
83:BEC3  16  16   PHP
83:BEC4  16  16   SEP #$30
83:BEC6   8   8   LDY #$03          ; Count down from three.
83:BEC8   8   8   JSL $849086       ; One RNG call for the entire group.
83:BECC   8   8   AND #$03
83:BECE   8   8   ASL A
83:BECF   8   8   ASL A
83:BED0   8   8   STA $33           ; Row base eight on this visit.
```

### 83:BED2

Request the next free small slot.

```asm
; Source    M   X   Instruction       Interpretation
83:BED2   8  16   JSL $8282D3       ; First call has byte indices, later ones word indices.
```

### 83:BED6

Every request succeeds on 1726.

```asm
; Source    M   X   Instruction       Interpretation
83:BED6   8  16   BNE $83:BF1F
83:BED8   8  16   INC $0000,X
83:BEDB   8  16   LDA #$2B
83:BEDD   8  16   STA $000A,X       ; Small selector $2B.
83:BEE0   8  16   PHY
83:BEE1   8  16   TYA
83:BEE2   8  16   CLC
83:BEE3   8  16   ADC $33           ; Use column plus row base.
83:BEE5   8  16   TAY
83:BEE6   8  16   LDA $CAEA,Y       ; Original subtype, indexed by a byte displacement.
83:BEE9   8  16   STA $000B,X
83:BEEC   8  16   LDA $11
83:BEEE   8  16   STA $0011,X
83:BEF1   8  16   LDA #$40
83:BEF3   8  16   STA $001E,X       ; Vertical decrement 64.
83:BEF6   8  16   STZ $001F,X
83:BEF9   8  16   TYA
83:BEFA   8  16   ASL A             ; Double the combined index.
83:BEFB   8  16   TAY
83:BEFC   8  16   REP #$20
83:BEFE  16  16   LDA $CAAA,Y       ; Horizontal velocity in subpixels.
83:BF01  16  16   STA $001A,X
83:BF04  16  16   LDA $CACA,Y       ; Up-positive vertical velocity.
83:BF07  16  16   STA $001C,X
83:BF0A  16  16   LDA $0000
83:BF0D  16  16   STA $0005,X       ; Impact X.
83:BF10  16  16   LDA $0002
83:BF13  16  16   STA $0008,X       ; Impact Y.
83:BF16  16  16   STZ $000C,X
83:BF19  16  16   SEP #$20
83:BF1B   8  16   PLY
83:BF1C   8  16   DEY
83:BF1D   8  16   BPL $83:BED2      ; Stop after column zero.
83:BF1F   8  16   PLP
```

### 83:BF20

Return to the remaining probes.

```asm
; Source    M   X   Instruction       Interpretation
83:BF20  16  16   RTS               ; Caller is still in word mode.
```

### 83:F945

Small object initialization on the later pass.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5      ; From 1727 skip initialization.
83:F949   8   8   INC $01
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F        ; Keep the low seven subtype bits for the initial lookup.
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Four-byte record index.
83:F955  16  16   SEP #$20
```

### 83:F97E

Parameter flag test.

```asm
; Source    M   X   Instruction       Interpretation
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A
83:F982  16  16   BPL $83:F9A3      ; The four original subtype bytes have clear sign bits.
```

### 83:F9A3

Reuse the subtype byte for slot parity.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928        ; Subtract the first small slot.
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Offsets alternate between zero and 32.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/native_x1_cave.py`
- `tools/parity/test_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_path.py`

## Open questions

- Stage 02 checkpoint zero, no armor. Use the foreground and READY setup from test_x1_chameleon_axemax. Execute the reset seed store. From visit 175 use only raw controls and queue consumption. No alignment, manual slot placement, terrain edits, inventory change or selected RNG draw. Visit numbers count scheduler calls. The probe excludes cartridge operations, interrupt delivery, concurrent transfers and presentation.
- Hold right through 1711. Use the fifteen jump intervals listed in JUMPS and press shot every twelfth visit with remainder one from 1001 through 1299. At 1000 the player is at (870,655) with six HP. At 1325 the player has three HP at (1176,687). The wall kick on 1360, arrival on the ledge by 1440 and last jump from 1475 through 1518 carry the camera past the pair of markers. Press shot alone on 1720. Otherwise idle after 1711.
- Use the reviewed action and facing windows. Stop at $81:8526 on the sixteen specified falls and use $81:8542 independently. The six contacts on 362, 454, 546, 751, 842 and 1128 stop at $84:9D07 and continue at $84:9D23. Five effect allocations stop at $84:A46D and continue at $84:A484. Retain WRAM and the return stack without supplying readbacks or counter updates. Only the scheduler sign test can read the omitted contact counter. Six increments from zero would still leave that bit clear. The probe rejects effect-counter reads.
- On 1726 the four slots from $1968 to $19C8 in steps of 32 start at (1729,716). Horizontal components are −400, 384, −480 and 560. Vertical components are 424, 547, 869 and 1383. The next visit places the fragments at (1727,715), (1730,715), (1727,713) and (1731,711). The values zero and 32 at +$0B are already the overwritten parity.
- Only the selected four records and first movement are exercised in this route. The other three rows, exhaustion and multiple simultaneous bursts are outside this observation.
