# X2 — Crystal Snail last dive movement, retry masks and opening alignment

Entry `$07:B990` at file offset `$03B990` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. Any nonzero previous terrain byte ends the flight attempt without touching its movement budget. Otherwise the budget decrements first. The first stop consults a health-indexed mask. A second stop always selects opening. Every branch still integrates and submits the transfer selector and trail check on this visit. The opening action aligns the angle before restoring the exposed descriptor.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$02 | 1 | Even action. Ten begins opening. | `07:B9C6` |
| Type 3 ID $1D at D | +$03 | 1 | Even phase for retry or opening. | `07:B9A2`, `07:B9C8`, `07:B9D7`, `07:B9E4` |
| Type 3 ID $1D at D | +$0B | 1 | Attempt counter, incremented when a dive stops. | `07:B998`, `07:B99A` |
| Type 3 ID $1D at D | +$0F | 1 | Bit seven ends the opening wait. | `07:BA1E` |
| Type 3 ID $1D at D | +$1C | 2 | Signed upward velocity, cleared during setup. | `07:B9ED` |
| Type 3 ID $1D at D | +$27 | 1 | Health used for the retry mask. | `07:B9AD` |
| Type 3 ID $1D at D | +$2B | 1 | Entire previous collision byte. | `07:B990` |
| Type 3 ID $1D at D | +$33 | 1 | Movement budget. Zero before the decrement gives 255. | `07:B994` |
| Type 3 ID $1D at D | +$3B | 2 | Nine-bit shell angle. | `07:B9F4` |
| Type 3 ID $1D at D | +$3E | 2 | Rotation rate including the overlaid shot counter. | `07:B9A9`, `07:B9EB` |
| Low WRAM | $0000 | 1 | Mask preserved over the draw. | `07:B9B8`, `07:B9BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6B0` | `D7 B9` | `07` | `07:B9D7` | `07:B5E5` | Combat offset ten opens the shell. |
| `07:B9DC` | `E2 B9` | `07` | `07:B9E2` | `07:B9D9` | Opening offset $00. |
| `07:B9DE` | `F2 B9` | `07` | `07:B9F2` | `07:B9D9` | Opening offset $02. |
| `07:B9E0` | `1E BA` | `07` | `07:BA1E` | `07:B9D9` | Opening offset $04. |
| `07:B9BC` | `42 CB 08` | encoded | `08:CB42` | `07:B9BB` | Advance the native generator even when the mask is zero. |
| `07:B9CB` | `AF D9 00` | encoded | `00:D9AF` | `07:B9CA` | Integrate both incident velocities even on a stop. |
| `07:B9D1` | `03 E3 08` | encoded | `08:E303` | `07:B9D0` | Submit the records before the existing trail tail jump. |
| `07:BA1C` | `C6 BD` | `07` | `07:BDC6` | `07:BA1B` | Tail call one rotation part. |
| `07:BA29` | `73 C6 08` | encoded | `08:C673` | `07:BA28` | Advance once before returning. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C62F` | `03462F` | `07:B9B5` | 5 | 1 | 1 | 5 | One mask per eight HP through the live maximum of 32. No assertion about neighboring bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Link the established dispatcher to the open action.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; Select the indexed combat word. Opening uses offset ten.
```

### 07:B990

Stop or repeat, then move and submit the shell transfer.

```asm
; Source    M   X   Instruction       Interpretation
07:B990   8   8   LDA $2B           ; Read the entire previous collision byte.
07:B992   8   8   BNE $07:B998      ; Any bit skips the countdown.
07:B994   8   8   DEC $33           ; Subtract one with byte wrap.
07:B996   8   8   BNE $07:B9CA      ; A nonzero remainder continues the dive.
07:B998   8   8   INC $0B           ; Count this completed attempt.
07:B99A   8   8   LDA $0B
07:B99C   8   8   CMP #$02          ; Compare against two.
07:B99E   8   8   BCS $07:B9C4      ; A second stop goes directly to opening.
07:B9A0   8   8   LDA #$02
07:B9A2   8   8   STA $03           ; Prepare another ramp.
07:B9A4   8   8   REP #$20          ; Widen A.
07:B9A6  16   8   LDA #$0018
07:B9A9  16   8   STA $3E           ; Set the full rate word to $0018, clearing its high counter.
07:B9AB  16   8   SEP #$20          ; Restore byte A.
07:B9AD   8   8   LDA $27           ; Read current HP.
07:B9AF   8   8   AND #$3F          ; Remove bits six and seven.
07:B9B1   8   8   LSR A             ; Divide by eight in three shifts.
07:B9B2   8   8   LSR A
07:B9B3   8   8   LSR A
07:B9B4   8   8   TAX               ; Use the resulting byte index.
07:B9B5   8   8   LDA $C62F,X       ; Load the reviewed HP mask.
07:B9B8   8   8   STA $0000         ; Preserve it across the draw.
07:B9BB   8   8   JSL $08CB42       ; Advance the native generator even when the mask is zero.
07:B9BF   8   8   AND $0000         ; Mask the random byte.
07:B9C2   8   8   BNE $07:B9CA      ; Nonzero keeps phase two.
07:B9C4   8   8   LDA #$0A
07:B9C6   8   8   STA $02           ; Otherwise select opening.
07:B9C8   8   8   STZ $03           ; Clear the local phase.
07:B9CA   8   8   JSL $00D9AF       ; Integrate both incident velocities even on a stop.
07:B9CE   8   8   LDX #$08          ; Select transfer eight.
07:B9D0   8   8   JSL $08E303       ; Submit the records before the existing trail tail jump.
```

### 07:B9D7

Dispatch the open action.

```asm
; Source    M   X   Instruction       Interpretation
07:B9D7   8   8   LDX $03           ; Use the even local phase.
07:B9D9   8   8   JMP ($B9DC,X)     ; Three bank-local words.
```

### 07:B9E2

Prepare angle alignment without moving.

```asm
; Source    M   X   Instruction       Interpretation
07:B9E2   8   8   LDA #$02
07:B9E4   8   8   STA $03           ; Select phase two.
07:B9E6   8   8   REP #$20          ; Widen A.
07:B9E8  16   8   LDA #$0020
07:B9EB  16   8   STA $3E           ; Set rate 32 and clear its high byte.
07:B9ED  16   8   STZ $1C           ; Stop only the vertical component.
07:B9EF  16   8   SEP #$20          ; Restore byte A.
07:B9F1   8   8   RTS
```

### 07:B9F2

Test the opening window around zero.

```asm
; Source    M   X   Instruction       Interpretation
07:B9F2   8   8   REP #$21          ; Widen A and clear carry.
07:B9F4  16   8   LDA $3B           ; Read the current angle.
07:B9F6  16   8   ADC #$0020        ; Bias by 32.
07:B9F9  16   8   AND #$01FF        ; Wrap to nine bits.
07:B9FC  16   8   CMP #$0040        ; Accept shifted values below 64.
07:B9FF  16   8   SEP #$20          ; Restore byte A without changing carry.
07:BA01   8   8   BCS $07:BA1B      ; Outside the window, keep rotating. Inside, the existing $07:BA03 path clears shelter.
```

### 07:BA1B

Unaligned rotation pass.

```asm
; Source    M   X   Instruction       Interpretation
07:BA1B   8   8   JMP $BDC6         ; Tail call one rotation part.
```

### 07:BA1E

Wait for the opening program.

```asm
; Source    M   X   Instruction       Interpretation
07:BA1E   8   8   LDA $0F           ; Check bit seven.
07:BA20   8   8   BPL $07:BA28      ; A nonterminal visit skips the prior facing and landing work at $07:BA22.
```

### 07:BA28

Advance the opening program.

```asm
; Source    M   X   Instruction       Interpretation
07:BA28   8   8   JSL $08C673       ; Advance once before returning.
07:BA2C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-shared-07be9b.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `tools/parity/test_x2_bank07_snail_dive.py`

## Open questions

- dive_samples with vertical=False starts the stage-six body facing left at (5584,681+76/256), HP 32 and $09D6=$001F. The controlled player stays at (5400,687), $1F55 eight through t1, then clear. The rise selects 47 visits at t31. The foreground corrects Y to 550 at t64. At t176 the current player vector (−184,+137 down) selects heading 21 and velocity (−850,−568 upward) with budget 57. At t229 the wall leaves X=5410,Y=667, terrain two and budget four. The t230 dispatch selects opening with budget still four and moves to Y=670 before the next turn clears vertical speed. The t231 setup loads rate 32. The actor opens at t246 with angle four, lands with command nine at t279 and resumes idle at t292.
- The vertical-target control instead times out without terrain at t370 after the last of 14 moves. A direct zero-budget test decrements to 255 and continues. At the first stop, HP 1..7, 8..15, 16..23, 24..31 and 32 select masks 15,7,3,1,0. Even HP 32 consumes one draw. A nonzero masked result returns to spin acceleration with word rate 24. Attempt two goes directly to opening without any draw or pending rate rewrite.
- The directed opening test observes the program requests at $08:C690 with that call intercepted. For angles 480..511 or 0..31 it receives eight first. With no floor, nine follows immediately. Angles 32 and 479 instead chain to another rotation. The integrated traces execute actual program code. CrystalSnailControl.Dive matches the tested masks, final movement and side-contact budget. Its Open branch selects the eventual program directly. The observable effect of the intermediate native program request remains open.
