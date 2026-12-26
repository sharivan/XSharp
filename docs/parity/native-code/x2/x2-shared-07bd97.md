# X2 — Crystal Snail five-step armor push before the flash update

Entry `$07:BD97` at file offset `$03BD97` in the unheadered image. The armor test leaves V for $07:B606. Set V primes +$2C to five. The sheltered branch still reaches the push, before the flash and time helpers. D is the boss, DBR=$06, A and indexes are bytes on entry and arithmetic is binary. Zero count returns through the initial BEQ with Z set. A nonzero count decrements first and moves one integer pixel away from the unsigned player X. Equality goes left. Word addition wraps at both ends, keeping the original fraction at +$04. Active calls leave the word result in B:A, N, Z, C and V from ADC and the low player X in X.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Snail body at D | +$2C | 1 | Remaining one-pixel pushes. | `07:B60A`, `07:BD97`, `07:BD9B` |
| Snail body at D | +$05 | 2 | Integer X, preserving +$04. | `07:BDA5`, `07:BDAD`, `07:BDAF` |
| Snail body at D | +$3A | 1 | Bit six admits the sheltered route directly to the tail. | `07:B60C` |
| Low WRAM | $09DD | 2 | Player X compared as an unsigned word. | `07:BDA2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B68E` | `97 BD` | `07` | `07:BD97` | `07:B68D` | Resolve push before flashing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B606

Armor result and shelter gate.

```asm
; Source    M   X   Instruction       Interpretation
07:B606   8   8   BVC $07:B60C      ; V clear preserves any prior count.
07:B608   8   8   LDA #$05
07:B60A   8   8   STA $2C           ; A reflected shot sets five before the first decrement.
07:B60C   8   8   BIT $3A
07:B60E   8   8   BVS $07:B68D      ; Sheltered still runs the shared combat tail.
```

### 07:B68D

Regular combat tail.

```asm
; Source    M   X   Instruction       Interpretation
07:B68D   8   8   JSR $BD97         ; Resolve push before flashing.
```

### 07:BD97

Single signed step selected by an unsigned comparison.

```asm
; Source    M   X   Instruction       Interpretation
07:BD97   8   8   LDA $2C
07:BD99   8   8   BEQ $07:BDB3      ; Zero skips motion and width changes.
07:BD9B   8   8   DEC $2C           ; Consume one active call.
07:BD9D   8   8   REP #$30          ; Widen A and indexes for both coordinates.
07:BD9F  16  16   LDA #$0001
07:BDA2  16  16   LDX $09DD         ; Load the player integer X.
07:BDA5  16  16   CPX $05
07:BDA7  16  16   BCC $07:BDAC      ; Player to the left retains +1.
07:BDA9  16  16   LDA #$FFFF        ; Equality or player to the right selects -1.
07:BDAC  16  16   CLC
07:BDAD  16  16   ADC $05           ; Add with clear carry and wrap.
07:BDAF  16  16   STA $05
07:BDB1  16  16   SEP #$30          ; Narrow registers after the word store.
07:BDB3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`

## Open questions

- CrystalSnailControl applies pushTicks after resolving contacts, moves by 256 subpixels with a 24-bit wrap and chooses left at equality. This matches the arithmetic. A live comparison should check whether the reflection result reaches the controller on the same tick as the native V flag.
- Seed V clear and set just after the weapon test with shelter enabled. Run six calls and count the five position writes. Cover zero, equality, a player crossing $8000 and wrap at both ends. With simultaneous flash expiry verify the order before the slow-time call. The synthetic V flag isolates the response from weapon geometry.
