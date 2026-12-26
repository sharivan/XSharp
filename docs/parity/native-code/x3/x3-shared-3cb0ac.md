# X3 — Ganseki Carrier turn, patrol bounds and preserved empty countdown

$3C:B0AC (headerless file offset $1E30AC). The loaded and empty patrols call this short routine in bank $3C with byte registers, D on the carrier and DBR=$06. Terrain has priority over the separate 128-pixel limit. Both decisions occur after integrating motion. Turn toggles bit six of the live flags, overwrites the cached byte with the entire new value and negates the existing speed modulo 65536. There is no correction of the position or restart of the firing or unloading timers.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier at D | +$05 | 2 | Post-integration integer X. The range helper ignores +$04. | `3C:B0C3` |
| Carrier at D | +$10 | 1 | Cached copy fully replaced from the live byte. | `3C:B0B2` |
| Carrier at D | +$11 | 1 | Live flags. Only bit six changes here. | `3C:B0AC`, `3C:B0AE`, `3C:B0B0` |
| Carrier at D | +$1A | 2 | Current signed speed, negated as a word. | `3C:B0B6`, `3C:B0BB`, `3C:B0BC` |
| Carrier at D | +$34 | 1 | Empty-patrol countdown. Turn bypasses the decrement. | `3C:AD7A`, `3C:AD81` |
| Carrier at D | +$35 | 2 | Anchor X, unchanged when turning. | `3C:AB88`, `3C:B0C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:AD27` | `69 B0` | `3C` | `3C:B069` | `3C:AD26` | Loaded terrain. |
| `3C:AD2C` | `C1 B0` | `3C` | `3C:B0C1` | `3C:AD2B` | Loaded range. |
| `3C:AD40` | `AC B0` | `3C` | `3C:B0AC` | `3C:AD3F` | Loaded turn. |
| `3C:AD6F` | `8E D7 02` | encoded | `02:D78E` | `3C:AD6E` | Empty integration. |
| `3C:AD73` | `69 B0` | `3C` | `3C:B069` | `3C:AD72` | Empty terrain. |
| `3C:AD78` | `C1 B0` | `3C` | `3C:B0C1` | `3C:AD77` | Empty range. |
| `3C:AD8B` | `AC B0` | `3C` | `3C:B0AC` | `3C:AD8A` | Empty turn. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:B0AC

Short turn service.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0AC   8   8   LDA $11           ; Read the current attribute byte, ignoring the previous cache.
3C:B0AE   8   8   EOR #$40          ; Toggle only bit six.
3C:B0B0   8   8   STA $11
3C:B0B2   8   8   STA $10           ; Replace every cached bit with the new attributes.
3C:B0B4   8   8   REP #$20
3C:B0B6  16   8   LDA $1A           ; Read the complete horizontal speed.
3C:B0B8  16   8   EOR #$FFFF
3C:B0BB  16   8   INC A             ; Complement plus one. Zero and $8000 are their own negations.
3C:B0BC  16   8   STA $1A           ; Keep the original magnitude when representable.
3C:B0BE  16   8   SEP #$20          ; N and Z still describe the negated word.
3C:B0C0   8   8   RTS               ; Return with B:A equal to the negated word. C, V, X, Y, D and DBR survive.
```

### 3C:AB80

Non-dive anchor initialization.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB80   8   8   STZ $1F
3C:AB82   8   8   STZ $1E
3C:AB84   8   8   REP #$20
3C:AB86  16   8   LDA $05
3C:AB88  16   8   STA $35           ; Save the original integer X, excluding the fractional byte.
```

### 3C:B0C1

Distance check after clear terrain.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0C1   8   8   REP #$20
3C:B0C3  16   8   LDA $05
3C:B0C5  16   8   SEC
3C:B0C6  16   8   SBC $35           ; Subtract the saved anchor modulo 65536.
3C:B0C8  16   8   BPL $3C:B0CE
3C:B0CA  16   8   EOR #$FFFF
3C:B0CD  16   8   INC A             ; Negate when the wrapped difference is negative.
3C:B0CE  16   8   CMP #$0080        ; Magnitude is now in 0..32768. Subtract 128 for the comparison.
3C:B0D1  16   8   SEP #$20
3C:B0D3   8   8   BPL $3C:B0D8      ; Use word N through SEP. Equality at 128 takes the turn path.
3C:B0D5   8   8   LDA #$00          ; Smaller magnitudes return low A zero and Z set.
3C:B0D7   8   8   RTS
```

### 3C:B0D8

Limit reached.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0D8   8   8   LDA #$01          ; Low A one and Z clear cause BNE at the caller.
3C:B0DA   8   8   RTS
```

### 3C:AD26

Loaded patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD26   8   8   JSR $B069
3C:AD29   8   8   BNE $3C:AD3F      ; A blocked cell bypasses the anchor compare.
3C:AD2B   8   8   JSR $B0C1
3C:AD2E   8   8   BNE $3C:AD3F      ; Reach the same turn at either signed boundary.
3C:AD30   8   8   LDA $0B
3C:AD32   8   8   BEQ $3C:AD39
3C:AD34   8   8   JSR $B0DB         ; Only the clear, in-range path can test rock proximity.
3C:AD37   8   8   BNE $3C:AD43
3C:AD39   8   8   JSR $B10D         ; The vertical firing test follows those decisions.
3C:AD3C   8   8   BNE $3C:AD5F
3C:AD3E   8   8   RTS
```

### 3C:AD3F

Loaded turn.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD3F   8   8   JSR $B0AC         ; Return immediately after turning. Neither shot nor range-based release is attempted.
3C:AD42   8   8   RTS
```

### 3C:AD6E

Empty patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD6E   8   8   JSL $02D78E       ; Keep the already integrated position on reversal.
3C:AD72   8   8   JSR $B069
3C:AD75   8   8   BNE $3C:AD8A      ; Terrain takes precedence.
3C:AD77   8   8   JSR $B0C1
3C:AD7A   8   8   BNE $3C:AD8A      ; Then test patrol distance.
3C:AD7C   8   8   JSR $B10D
3C:AD7F   8   8   BNE $3C:AD8E
3C:AD81   8   8   DEC $34           ; Decrement only when neither turning nor firing.
3C:AD83   8   8   BNE $3C:AD89
3C:AD85   8   8   LDA #$06
3C:AD87   8   8   STA $02           ; Select unloading after expiration.
3C:AD89   8   8   RTS
```

### 3C:AD8A

Empty turn.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD8A   8   8   JSR $B0AC         ; The turn service itself never writes the timer.
3C:AD8D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f8d8-18.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`

## Open questions

- Regression. Exercise integer displacements ±127 and ±128 with an independent fractional byte and a wrapped anchor. Compare two successive turns with deliberately stale cached flags, zero speed and $8000. With empty timer one, a turn must leave it at one.
- GansekiCarrier.Patrol returns before firing and decrementing on the same ordinary boundaries. It reconstructs HalfSpeed from Direction and sets vertical velocity to zero. Native turns preserve vertical speed and negate even a nonstandard horizontal magnitude. Determine which interrupted paths, if any, can reach the turn with such speeds.
