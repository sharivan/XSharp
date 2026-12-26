# X2 — Bubble Crab action draw and the right edge carry

Entry `$07:C38D` at file offset `$03C38D` in the unheadered image. X2 USA. D selects the type 3 ID $1E body, DBR=$06, M8 X8, decimal clear. Action 0 samples one draw for the next body visit. Relative to +$35, offsets 0..31 index 0..15, offsets 32..191 index 16..31 and the right edge indexes 1..16. A negative local offset of −1 also reaches 1..16. $08:CB42 restores the carry of the last 16-bit comparison, then ADC includes it.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1E at D | +$02 | 2 | Next action and cleared step. The caller can still substitute Guard after sampling proximity. | `07:C2A3`, `07:C3B7`, `07:C3B9` |
| Type 3 ID $1E at D | +$05 | 2 | Unsigned integer X, used in a wrapping word subtraction. | `07:C394` |
| Type 3 ID $1E at D | +$35 | 2 | Battle origin cached by the opening. Tests use camera X plus 16. | `07:C397` |
| Low WRAM | $0000 | 1 | Window offset 0 or 16. The adjacent byte remains unchanged. | `07:C391`, `07:C3A5`, `07:C3B0` |
| Low WRAM | $09D6 | 2 | Seed updated inside the single random call. Its status restore is essential. | `07:C3AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C373` | `8D C3` | `07` | `07:C38D` | `07:C2A5` | Action zero reaches this draw. |
| `07:C3AB` | `42 CB 08` | encoded | `08:CB42` | `07:C3AA` | Advance $09D6 once. PHP and PLP preserve the caller carry across this draw. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C658` | `034658` | `07:C3B4` | 32 | 1 | 1 | 32 | Action byte indexed by region, low nibble and carry. All indices 0..31 exercised. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C2A3

Existing action dispatcher for this word

```asm
; Source    M   X   Instruction       Interpretation
07:C2A3   8   8   LDX $02           ; Load the current even action selector.
07:C2A5   8   8   JSR ($C373,X)     ; Use the byte displacement in bank $07. On RTS the caller samples water and tests guard range.
```

### 07:C38D

Classify position and retain the last carry

```asm
; Source    M   X   Instruction       Interpretation
07:C38D   8   8   REP #$20          ; Widen A only.
07:C38F  16   8   LDX #$00          ; Default to edge window, one-byte index.
07:C391  16   8   STX $0000         ; Absolute DBR bank mirror of shared scratch at $0000, not D.
07:C394  16   8   LDA $05           ; Current whole-pixel X, ignoring +$04.
07:C396  16   8   SEC
07:C397  16   8   SBC $35           ; Subtract the stored horizontal origin in 16 bits.
07:C399  16   8   CMP #$0020        ; CMP supplies both N and C. A wrapped negative dx can have C set.
07:C39C  16   8   BMI $07:C3A8      ; N set skips the second comparison.
07:C39E  16   8   CMP #$00C0        ; Compare with 192. C remains set on the ordinary right edge.
07:C3A1  16   8   BPL $07:C3A8      ; Branch on N clear, including equality.
07:C3A3  16   8   LDX #$10
07:C3A5  16   8   STX $0000         ; Middle region adds 16 to the future index, leaving the last comparison carry clear.
07:C3A8  16   8   SEP #$20          ; Keep X at eight bits.
07:C3AA   8   8   JSL $08CB42       ; Advance $09D6 once. PHP and PLP preserve the caller carry across this draw.
07:C3AE   8   8   AND #$0F          ; Extract the low nibble without changing C.
07:C3B0   8   8   ADC $0000         ; Add the window and retained carry. Rightmost draw 15 reaches index 16.
07:C3B3   8   8   TAX
07:C3B4   8   8   LDA $C658,X       ; Read the even action selector from the 32-byte bank $06 vector.
07:C3B7   8   8   STA $02           ; Publish action at +$02.
07:C3B9   8   8   STZ $03           ; Clear +$03 only. No selected action is executed in this routine.
07:C3BB   8   8   RTS               ; Return M8 X8 with X=index, low A=selector and N/Z from the table byte.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07ca3d.md`
- `docs/parity/native-code/x2/x2-shared-07c0bf.md`
- `docs/bosses/review/X2-BubbleCrab.md`
- `docs/bosses/review/bubble-crab/Contact.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Tests/X2BubbleCrabContactTests.cs`
- `docs/parity/native-code/x2/x2-shared-07c34d.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank07_crab_dash.py`

## Open questions

- The CPU test exercises every index at the four class boundaries, plus offsets −1, 0 and 193. With local X=192 and low nibble 15 the result is WalkRight ($06), while local X=191 yields Special ($16). This matches the carry expression in BubbleCrabControl.ChooseAction by inspection. The sampled cases stay within normal room distances except for the forced negative control.
- With body X=3968, +$35=3856 and player X=4096 the first body visit with $09D6=15 selects $16. Seed the next draw with 3 or 8 for long or short dash. Each is drawn even if $7F:CD92 is zero, in which case Raise supplants the selection. With $7F:CD92=2 the first translation follows on the third visit. The tests set individual seeds, excluding player and child RNG history.
- The table belongs to this X2 revision. No equivalent actor table is assumed for X1 or X3. No observation here establishes a complete live battle.
