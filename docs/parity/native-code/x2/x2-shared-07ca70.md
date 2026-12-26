# X2 — Bubble Crab hit flash and last-frame restoration

Entry `$07:CA70` at file offset `$03CA70` in the unheadered image. X2 USA. D at type 3 ID $1E, DBR=$06, M8 X8. A surviving contact reaches $07:C338 before presentation at $00:D859. The timer selects between the saved palette bits and their cleared value with $09CC bit one. The last count restores the saved bits immediately. The short caller bridge identifies the incoming JSR in the already reviewed damage path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1E at D | +$11 | 1 | Object attribute. Only bits $0E change with a valid saved mask. | `07:CA74`, `07:CA7A`, `07:CA85`, `07:CA8B`, `07:CA91` |
| Type 3 ID $1E at D | +$39 | 1 | Post-hit countdown. The receiver supplies 60 before this same visit. | `07:CA70`, `07:CA87` |
| Type 3 ID $1E at D | +$3A | 1 | Palette mask saved on body initialization at $07:C115. | `07:CA78`, `07:CA8F` |
| Low WRAM | $09CC | 1 | Frame clock, flash phase from bit one. | `07:CA7C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C339` | `70 CA` | `07` | `07:CA70` | `07:C338` | Apply the post-contact timer before the body submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C338

Surviving receiver call site.

```asm
; Source    M   X   Instruction       Interpretation
07:C338   8   8   JSR $CA70         ; Apply the post-contact timer before the body submission.
```

### 07:CA70

Global clock bit, masked attribute and expiry.

```asm
; Source    M   X   Instruction       Interpretation
07:CA70   8   8   LDA $39           ; Load the remaining count after the receiver.
07:CA72   8   8   BEQ $07:CA93      ; Zero skips every write, including restoration.
07:CA74   8   8   LDA $11
07:CA76   8   8   AND #$F1          ; Retain bit zero and bits four through seven.
07:CA78   8   8   ORA $3A           ; Merge the saved palette bits.
07:CA7A   8   8   STA $11
07:CA7C   8   8   LDA $09CC         ; Sample the global low clock.
07:CA7F   8   8   LSR A
07:CA80   8   8   LSR A             ; The second shift sends original bit one to carry.
07:CA81   8   8   BCC $07:CA87      ; Clear carry keeps the restored selector.
07:CA83   8   8   LDA #$0E
07:CA85   8   8   TRB $11           ; Set carry clears bits one through three in the object attribute.
07:CA87   8   8   DEC $39           ; Consume one visit on either clock phase.
07:CA89   8   8   BNE $07:CA93      ; Nonzero returns with the chosen selector.
07:CA8B   8   8   LDA $11
07:CA8D   8   8   AND #$F1
07:CA8F   8   8   ORA $3A           ; Merge the saved bits a second time on expiry.
07:CA91   8   8   STA $11
07:CA93   8   8   RTS               ; Return to $07:C33B with M and X unchanged.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-shared-07ca3d.md`
- `docs/parity/native-code/x2/x2-shared-07c0bf.md`
- `docs/bosses/review/X2-BubbleCrab.md`
- `docs/bosses/review/bubble-crab/Contact.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Tests/X2BubbleCrabContactTests.cs`
- `tools/parity/test_x2_bank07_08_crab_ostrich.py`

## Open questions

- Replay palette_samples on stage 3 event 155 at (3968,663). Real group $33 launch data and a centered uncharged buster, HP 24, action four, attribute $A7 and saved selector six yield raw HP $97, action $14 and 59 counts left. Clocks 0,1,2,3 end with $A7,$A7,$A1,$A1. With a single count all four clocks restore bits $06. Starting at zero preserves even a deliberately mismatched $ED.
- The initializer at $07:C115 masks the type-three palette attribute with $0E. Seeding $7F:8331=$E7 and entering at $07:C101 yields six in +$3A and clears +$39. The clock is global, so a delayed hit can have a different first submitted palette.
- BubbleCrab uses positive HitTimer and Engine.FrameCounter bit one to select flashingPalette before the shield-dependent fallback. Check the clock origin and actual selector through OAM and CGRAM before claiming that visible colors match. Unlike Overdrive Ostrich at $08:F477, this helper has no action-two suppression.
