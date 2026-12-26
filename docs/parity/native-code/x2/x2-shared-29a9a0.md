# X2 — Violen, one velocity solve and a distance check before each return step

Entry `$29:A9A0` at file offset `$14A9A0` in the unheadered image. The step-six and step-$0E words at $29:A8E4 and $29:A8EC both select this recall. D points to the weapon and DBR=$06 maps its +$0C link to the current body. Byte registers enter. A zero latch calls page 02 command $0D once with integer body minus weapon deltas and magnitude $0400. The horizontal result is copied and the screen-Y result negated for the upward motion convention. Page 02 command $15 then recomputes the distance before every movement, including the first. Fewer than eight pixels acknowledges completion without snapping. Eight still moves.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$03 | 1 | Velocity solve latch. | `29:A9A0`, `29:A9A4` |
| Actor at D | +$05 | 2 | Weapon integer X. | `29:ADB0` |
| Actor at D | +$08 | 2 | Weapon integer Y. | `29:ADB9` |
| Actor at D | +$0C | 2 | Current body address. | `29:ADAA` |
| Actor at D | +$1A | 2 | Retained horizontal speed. | `29:AD84` |
| Actor at D | +$1C | 2 | Retained upward speed. | `29:AD8D` |
| Linked body | +$05 | 2 | Body X. | `29:ADAC` |
| Linked body | +$08 | 2 | Body Y. | `29:ADB5` |
| CX4 ports | $7F80 | 2 | Delta X low word replaced by the command $15 distance. | `29:ADB2`, `29:AD9F` |
| CX4 ports | $7F83 | 2 | Delta Y low word. | `29:ADBB` |
| CX4 ports | $7F86 | 3 | Fixed magnitude with explicit zero extension. | `29:ADC1`, `29:ADC6` |
| CX4 ports | $7F89 | 2 | Normalized horizontal low word. | `29:AD81` |
| CX4 ports | $7F8C | 2 | Normalized vertical low word. | `29:AD86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A9A7` | `74 AD` | `29` | `29:AD74` | `29:A9A6` | Compute the initial velocity. |
| `29:A9AA` | `92 AD` | `29` | `29:AD92` | `29:A9A9` | Measure from the current integer coordinates. |
| `29:A9AF` | `F4 AC` | `29` | `29:ACF4` | `29:A9AE` | Acknowledge without snapping either coordinate. |
| `29:A9B2` | `AF D9 00` | encoded | `00:D9AF` | `29:A9B1` | Apply the retained velocity. |
| `29:A9B6` | `9A D7 08` | encoded | `08:D79A` | `29:A9B5` | Run the weapon receiver scan. |
| `29:A9BA` | `52 D7 08` | encoded | `08:D752` | `29:A9B9` | Check player contact. |
| `29:AD75` | `A8 AD` | `29` | `29:ADA8` | `29:AD74` | Upload integer deltas and magnitude. |
| `29:AD7C` | `83 26 7E` | encoded | `7E:2683` | `29:AD7B` | Issue the command through the loaded WRAM launcher. |
| `29:AD93` | `A8 AD` | `29` | `29:ADA8` | `29:AD92` | Rebuild arguments before this command too. |
| `29:AD9A` | `83 26 7E` | encoded | `7E:2683` | `29:AD99` | Issue through the same WRAM launcher. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A9A0

Solve velocity once and test distance before moving

```asm
; Source    M   X   Instruction       Interpretation
29:A9A0   8   8   LDX $03           ; Read the return latch.
29:A9A2   8   8   BNE $29:A9A9      ; A nonzero latch preserves both speeds.
29:A9A4   8   8   INC $03           ; Arm the latch.
29:A9A6   8   8   JSR $AD74         ; Compute the initial velocity.
29:A9A9   8   8   JSR $AD92         ; Measure from the current integer coordinates.
29:A9AC   8   8   BCS $29:A9B1      ; Carry set includes exactly eight pixels and continues motion.
29:A9AE   8   8   JMP $ACF4         ; Acknowledge without snapping either coordinate.
```

### 29:A9B1

Move without the outbound terrain response

```asm
; Source    M   X   Instruction       Interpretation
29:A9B1   8   8   JSL $00D9AF       ; Apply the retained velocity.
29:A9B5   8   8   JSL $08D79A       ; Run the weapon receiver scan.
29:A9B9   8   8   JSL $08D752       ; Check player contact.
29:A9BD   8   8   RTS               ; Return with the recall pending.
```

### 29:AD74

Load the two velocity words returned by command $0D

```asm
; Source    M   X   Instruction       Interpretation
29:AD74   8   8   JSR $ADA8         ; Upload integer deltas and magnitude.
29:AD77   8   8   LDA #$02          ; Select command page two.
29:AD79   8   8   LDY #$0D          ; Select normalization.
29:AD7B   8   8   JSL $7E2683       ; Issue the command through the loaded WRAM launcher.
29:AD7F   8   8   REP #$20          ; Widen accumulator and memory operations.
29:AD81  16   8   LDA $7F89         ; Read the horizontal component.
29:AD84  16   8   STA $1A           ; Store it unchanged.
29:AD86  16   8   LDA $7F8C         ; Read the screen-Y component.
29:AD89  16   8   EOR #$FFFF        ; Complement its low word.
29:AD8C  16   8   INC A             ; Complete negation for upward velocity.
29:AD8D  16   8   STA $1C           ; Store upward speed.
29:AD8F  16   8   SEP #$20          ; Return to byte operations.
29:AD91   8   8   RTS               ; Return short.
```

### 29:AD92

Set carry at distance eight or greater

```asm
; Source    M   X   Instruction       Interpretation
29:AD92   8   8   JSR $ADA8         ; Rebuild arguments before this command too.
29:AD95   8   8   LDA #$02          ; Select command page two.
29:AD97   8   8   LDY #$15          ; Select distance.
29:AD99   8   8   JSL $7E2683       ; Issue through the same WRAM launcher.
29:AD9D   8   8   REP #$20          ; Use word memory operations.
29:AD9F  16   8   LDA $7F80         ; Read the unsigned distance low word.
29:ADA2  16   8   CMP #$0008        ; Compare against eight.
29:ADA5  16   8   SEP #$20          ; Return to byte width without changing carry.
29:ADA7   8   8   RTS               ; Pass carry to the caller.
```

### 29:ADA8

Prepare integer deltas and fixed magnitude

```asm
; Source    M   X   Instruction       Interpretation
29:ADA8   8   8   REP #$30          ; Widen accumulator and both indexes.
29:ADAA  16  16   LDX $0C           ; Read the body link.
29:ADAC  16  16   LDA $0005,X       ; Fetch body X.
29:ADAF  16  16   SEC               ; Begin subtraction without borrow.
29:ADB0  16  16   SBC $05           ; Subtract the weapon X.
29:ADB2  16  16   STA $7F80         ; Replace the first low word only.
29:ADB5  16  16   LDA $0008,X       ; Fetch body Y.
29:ADB8  16  16   SEC               ; Begin subtraction without borrow.
29:ADB9  16  16   SBC $08           ; Subtract the weapon Y.
29:ADBB  16  16   STA $7F83         ; Replace the second low word only.
29:ADBE  16  16   LDA #$0400        ; Magnitude 1024.
29:ADC1  16  16   STA $7F86         ; Replace its low word.
29:ADC4  16  16   SEP #$30          ; Narrow both register classes.
29:ADC6   8   8   STZ $7F88         ; Clear only the magnitude extension byte.
29:ADC9   8   8   RTS               ; Return short.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_cx4_bridge.py`
- `tools/parity/native_cx4_preview.py`
- `tools/parity/native_cx4_segments.py`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- At visit 553 in stage 09 the weapon starts at (2784,43) against body (2768,165). The signed deltas (-16,122) yield distance 123 and speed (-133,-1015) in horizontal and upward subpixels. First motion reaches (2783,46). The first distance below eight on 583 leaves it at (2768,161) with body bit six raised. The second and third recalls start on 850 and 975 and acknowledge on 853 and 999.
- $29:ADA8 overwrites the low words at $7F80 and $7F83 and the full magnitude at $7F86. It does not write $7F82 or $7F85. RecallMath keeps the previous command's register high bytes at each submission. The isolated test additionally seeds pairs ($00,$00), ($FF,$FF), ($12,$85) before normalization and swaps those controls before a separate distance call. All six vectors give identical movement and distance across those three initial conditions. Other command histories remain untested.
- The test executes the loaded WRAM launcher and both command programs via SynchronousMath with the mathematical SquareRoot input and optionally compares the private data ROM. Completion is synchronous. Hardware busy periods and cache latency are outside the trial. The zero vector produces stored velocity (-1,+1) but no motion. X2Cx4Geometry exposes heading and polar velocity. Applying a new polar heading every visit would lose this one-shot solve and the strict pre-motion gate.
