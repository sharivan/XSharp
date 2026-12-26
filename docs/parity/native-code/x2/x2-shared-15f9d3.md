# X2 — Request and position draws for the auxiliary boss effect

Entry `$15:F9D3` at file offset `$0AF9D3` in the unheadered image. The boss tail at $2A:C12A decrements +$35. On zero it consumes one draw at $15:F9D3 for a spatial request, reloads the period and stages the position masks before $15:F9E3 (file $0AF9E3). The latter consumes two more draws before attempting a type-two effect. D points at the source actor, DBR=$06, binary arithmetic, M8/X8 on both entries. The first routine transfers directly to $00:851E. The second widens A only, adds X and Y as independent wrapping words with two explicit carry clears per axis, then narrows A and transfers to $08:E0BE. Both return long through their consumers. Neither checks pool capacity before its draws. Role $6B/02 in bank $2F uses the reverse order, three position pairs before one request.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Source D | +$05 | 2 | Integer X for the effect and spatial displacement. | `15:F9EF`, `15:F9DF` |
| Source D | +$08 | 2 | Integer Y for the effect. | `15:FA06` |
| Source D | +$35 | 1 | Boss attempt interval. Role $6B/02 gives this field a different purpose. | `2A:C12A`, `2A:C138` |
| Low WRAM | $0058 | 1 | Status resampled as a byte after the spatial request. | `2A:C132` |
| Low WRAM | $0000 | 2 | X bias becomes final X word. | `2A:C143`, `15:F9F2`, `15:F9F9` |
| Low WRAM | $0002 | 2 | Y bias becomes final Y word. | `2A:C146`, `15:FA09`, `15:FA10` |
| Low WRAM | $0004 | 2 | X mask, masked result and finally $0508. | `2A:C14C`, `15:F9E9`, `15:F9EC`, `15:F9F6`, `15:FA16` |
| Low WRAM | $0006 | 2 | Y mask then masked result. | `2A:C14F`, `15:FA00`, `15:FA03`, `15:FA0D` |
| Low WRAM | $09D6 | 2 | One new seed per call to $08:CB42 before any small-slot check here. | `15:F9D3`, `15:F9E5`, `15:F9FC` |
| Small effect | +$04 | 6 | X and Y use two words at +$05 and +$08. Fractional bytes at +$04 and +$07 survive. | `15:F9F9`, `15:FA10`, `15:FA1B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:C12F` | `D3 F9 15` | encoded | `15:F9D3` | `2A:C12E` | Consume one draw and queue a spatial request. |
| `2A:C155` | `E3 F9 15` | encoded | `15:F9E3` | `2A:C154` | Consume two draws and attempt an effect. |
| `15:F9D4` | `42 CB 08` | encoded | `08:CB42` | `15:F9D3` | Advance the shared seed once. |
| `15:F9E0` | `1E 85 00` | encoded | `00:851E` | `15:F9DF` | Tail to the horizontal displacement and ring writer. X returns with the selection and Y is restored. |
| `15:F9E6` | `42 CB 08` | encoded | `08:CB42` | `15:F9E5` | Read the full returned accumulator for X. |
| `15:F9FD` | `42 CB 08` | encoded | `08:CB42` | `15:F9FC` | Independent draw for Y. |
| `15:FA1C` | `BE E0 08` | encoded | `08:E0BE` | `15:FA1B` | The small-slot helper copies integer coordinates, sets type $02, argument five and +$16=8, and clears +$18 on success. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B581` | `033581` | `2A:C135` | 5 | 1 | 1 | 5 | Attempt periods for the five reviewed statuses. |
| `06:B56D` | `03356D` | `2A:C140`, `2A:C149` | 5 | 4 | 2 + 2 | 20 | Signed bias followed by a bit mask for each reviewed status. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:C12A

Caller slice in x2-boss-damage. Continue at the separately reviewed $2A:C158.

```asm
; Source    M   X   Instruction       Interpretation
2A:C12A   8   8   DEC $35           ; Decrement the actor interval.
2A:C12C   8   8   BNE $2A:C158      ; Skip both helpers while nonzero.
2A:C12E   8   8   JSL $15F9D3       ; Consume one draw and queue a spatial request.
2A:C132   8   8   LDX $0058         ; Sample the global byte again after the request.
2A:C135   8   8   LDA $B581,X       ; Use the undoubled index for the byte period.
2A:C138   8   8   STA $35           ; Reload for the next attempt.
2A:C13A   8   8   TXA
2A:C13B   8   8   ASL A
2A:C13C   8   8   ASL A
2A:C13D   8   8   TAX               ; Use four times that index for two adjacent words.
2A:C13E   8   8   REP #$20
2A:C140  16   8   LDA $B56D,X       ; Signed position bias.
2A:C143  16   8   STA $0000
2A:C146  16   8   STA $0002         ; Both axes start with the same bias.
2A:C149  16   8   LDA $B56F,X       ; Read a mask, not a count.
2A:C14C  16   8   STA $0004
2A:C14F  16   8   STA $0006         ; Supply independent copies for X and Y.
2A:C152  16   8   SEP #$20
2A:C154   8   8   JSL $15F9E3       ; Consume two draws and attempt an effect.
```

### 15:F9D3

Request choice before the boss position draws.

```asm
; Source    M   X   Instruction       Interpretation
15:F9D3   8   8   JSL $08CB42       ; Advance the shared seed once.
15:F9D7   8   8   LSR A             ; Bit zero of returned A.low becomes carry.
15:F9D8   8   8   LDX #$23          ; Tentative odd choice.
15:F9DA   8   8   BCS $15:F9DE      ; Odd preserves $23.
15:F9DC   8   8   LDX #$26          ; Even replaces it with $26.
15:F9DE   8   8   TXA               ; Copy to A while retaining X.
15:F9DF   8   8   JML $00851E       ; Tail to the horizontal displacement and ring writer. X returns with the selection and Y is restored.
```

### 15:F9E3

Position and effect request.

```asm
; Source    M   X   Instruction       Interpretation
15:F9E3   8   8   REP #$20          ; Compute in words. Indexes stay byte-wide.
15:F9E5  16   8   JSL $08CB42       ; Read the full returned accumulator for X.
15:F9E9  16   8   AND $0004         ; Apply the X mask.
15:F9EC  16   8   STA $0004         ; Overwrite the mask with the masked word.
15:F9EF  16   8   LDA $05
15:F9F1  16   8   CLC
15:F9F2  16   8   ADC $0000         ; Source integer X plus bias.
15:F9F5  16   8   CLC               ; Discard any carry from the first addition.
15:F9F6  16   8   ADC $0004
15:F9F9  16   8   STA $0000         ; Stage final X.
15:F9FC  16   8   JSL $08CB42       ; Independent draw for Y.
15:FA00  16   8   AND $0006         ; Apply the Y mask.
15:FA03  16   8   STA $0006         ; This masked word remains in scratch at exit.
15:FA06  16   8   LDA $08
15:FA08  16   8   CLC
15:FA09  16   8   ADC $0002         ; Source integer Y plus bias.
15:FA0C  16   8   CLC               ; Discard carry again before the final sum.
15:FA0D  16   8   ADC $0006
15:FA10  16   8   STA $0002         ; Stage final Y.
15:FA13  16   8   LDA #$0508
15:FA16  16   8   STA $0004         ; Replace the X draw with bytes $08 and $05.
15:FA19  16   8   SEP #$20
15:FA1B   8   8   JML $08E0BE       ; The small-slot helper copies integer coordinates, sets type $02, argument five and +$16=8, and clears +$18 on success.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-actor-4b.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `XSharp/Engine/RNG.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression starts at $2A:C02C with $09CC=1, $1F72=1 and seed $A527. For $0058 values zero through four the decremented interval reloads to 10, 9, 8, 7 or 7. The coordinate biases and masks are (-7,15), (-15,31), (-23,47), (-31,63), (-31,63). Mask $2F excludes bit four. This is a split range, so uniform sampling of every integer from zero through 47 would differ. Five bypasses this path. No local bounds guard covers all other byte values.
- A zero +$35 wraps to 255. Forty occupied status words leave the entire small pool unchanged while this path consumes all three draws. The separate type-nine path before the countdown can add draws on ticks divisible by four if the status is below three and its allocation succeeds. Count those separately. Check $09D6 and the next successful effect position after a full pool.
- RNG.NextAccumulatorValue preserves the native upper byte from XBA. The natural masks here keep only low bits. A synthetic $FFFF mask distinguishes the returned word from the committed seed. Boss.OnThink uses fixed origins every fifth step on its generic non-X1 explosion path. Identify which X2 actors still use that path before attributing a discrepancy to a particular encounter. Neither rendering nor sound output is exercised.
