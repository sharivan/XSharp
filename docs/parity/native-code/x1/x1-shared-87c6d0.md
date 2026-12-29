# X1 — Sky Claw places the player opposite the live shot direction

X1 USA v1.0, $87:C6D0 at headerless file offset $03C6D0. After the first claim the same player can jump, turn and fire before the body places it. At body X 404 the rightward shot travels with +1024 and the held player ends at X 398. The leftward shot travels with −1024 and the player ends at 410.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$33 | 1 | Lift and carry timer. | `87:C4EC`, `87:C501`, `87:C51C` |
| Actor direct page | +$36 | 1 | Unconsumed input events. | `87:C520` |
| Player | +$69 | 1 | Facing. | `81:957C`, `81:9585`, `81:8193` |
| Shot | +$11 | 1 | Direction bit six. | `81:A56A`, `81:A236`, `81:A58C` |
| Shot | +$1A | 2 | Signed horizontal rate. | `81:A23D` |
| Low WRAM | $0BB9 | 1 | Player flags including direction. | `81:8195`, `87:C6C5`, `81:A562` |
| Low WRAM | $0BAD | 2 | Integer player X. | `87:C6D0`, `81:A595` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `87:C6BF`, `81:A5A0` |
| Low WRAM | $0BC1 | 1 | Player placement bit. | `81:818D`, `87:C6D9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C4D6` | `E0 C4` | `87` | `87:C4E0` | `87:C4D3` | Placement. |
| `87:C4D8` | `01 C5` | `87` | `87:C501` | `87:C4D3` | Lift. |
| `87:C4DA` | `33 C5` | `87` | `87:C533` | `87:C4D3` | Carry. |
| `87:C4DC` | `88 C5` | `87` | `87:C588` | `87:C4D3` | Blast wait. |
| `87:C4DE` | `9C C5` | `87` | `87:C59C` | `87:C4D3` | Recovery. |
| `81:A224` | `2E A2` | `81` | `81:A22E` | `81:A220` | Normal shot. |
| `87:C4FB` | `07 8F 84` | encoded | `84:8F07` | `87:C4FA` | Select carry sequence. |
| `87:C4FF` | `B1 C6` | `87` | `87:C6B1` | `87:C4FE` | Place. |
| `87:C529` | `5D 82 82` | encoded | `82:825D` | `87:C528` | Lift. |
| `87:C52D` | `EA 8E 84` | encoded | `84:8EEA` | `87:C52C` | Advance sequence. |
| `87:C531` | `B1 C6` | `87` | `87:C6B1` | `87:C530` | Place after lift. |
| `81:A22F` | `4C A5` | `81` | `81:A54C` | `81:A22E` | Muzzle. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C4D1

Carry subphase table.

```asm
; Source    M   X   Instruction       Interpretation
87:C4D1   8   8   LDX $03
87:C4D3   8   8   JMP ($C4D6,X)     ; The two continuations together reach all five entries.
```

### 87:C4E0

Visit 529 first placement.

```asm
; Source    M   X   Instruction       Interpretation
87:C4E0   8   8   LDA #$02
87:C4E2   8   8   STA $03
87:C4E4   8   8   LDA #$01
87:C4E6   8   8   LDX $0B
87:C4E8   8   8   BPL $87:C4EC      ; Regular parameter selects one lift visit.
```

### 87:C4EC

Set upward speed and suspend ordinary damage.

```asm
; Source    M   X   Instruction       Interpretation
87:C4EC   8   8   STA $33
87:C4EE   8   8   LDA #$00
87:C4F0   8   8   STA $1C
87:C4F2   8   8   LDA #$02
87:C4F4   8   8   STA $1D
87:C4F6   8   8   STZ $26           ; Damage becomes zero.
87:C4F8   8   8   LDA #$02
87:C4FA   8   8   JSL $848F07
87:C4FE   8   8   JMP $C6B1         ; Place before the first lift.
```

### 87:C501

Visit 530 starts the carry counters.

```asm
; Source    M   X   Instruction       Interpretation
87:C501   8   8   DEC $33
87:C503   8   8   BNE $87:C528
87:C505   8   8   LDA #$04
87:C507   8   8   STA $03
87:C509   8   8   REP #$31          ; Clear carry and widen both register classes.
87:C50B  16  16   LDX #$0180
87:C50E  16  16   LDA $0B
87:C510  16  16   LSR A
87:C511  16  16   BCC $87:C516      ; Parameter bit zero clear selects the positive rate.
```

### 87:C516

Lift on the transition visit.

```asm
; Source    M   X   Instruction       Interpretation
87:C516  16  16   STX $1A           ; Horizontal rate +384.
87:C518  16  16   SEP #$30
87:C51A   8   8   LDA #$3C
87:C51C   8   8   STA $33           ; Sixty visits maximum.
87:C51E   8   8   LDA #$0F
87:C520   8   8   STA $36           ; Fifteen new input events.
87:C522   8   8   LDA #$08
87:C524   8   8   STA $34
87:C526   8   8   STA $35
87:C528   8   8   JSL $82825D       ; Lift by two pixels.
87:C52C   8   8   JSL $848EEA
87:C530   8   8   JMP $C6B1         ; Place at the new height.
```

### 87:C6B1

Integer placement while the player is alive.

```asm
; Source    M   X   Instruction       Interpretation
87:C6B1   8   8   LDA $0BCF
87:C6B4   8   8   AND #$7F
87:C6B6   8   8   BEQ $87:C6DC      ; The low seven HP bits are nonzero here.
87:C6B8   8   8   REP #$21
87:C6BA  16   8   LDA $08
87:C6BC  16   8   ADC #$0010
87:C6BF  16   8   STA $0BB0         ; Assign body Y plus 16. Leave the player's Y fraction alone.
87:C6C2  16   8   LDA #$0006
87:C6C5  16   8   BIT $0BB8         ; Word BIT puts bit six of $0BB9 into V.
87:C6C8  16   8   BVC $87:C6CD      ; V clear retains +6.
87:C6CA  16   8   LDA #$FFFA        ; V set selects −6.
87:C6CD  16   8   CLC
87:C6CE  16   8   ADC $05
87:C6D0  16   8   STA $0BAD         ; Store body X plus the signed offset without touching the fraction.
87:C6D3  16   8   SEP #$20
87:C6D5   8   8   LDA $0F
87:C6D7   8   8   AND #$01
87:C6D9   8   8   STA $0BC1         ; Replace player +$19 with the low bit of the body flag byte.
87:C6DC   8   8   RTS
```

### 81:9576

Airborne directional input with D=$0BA8.

```asm
; Source    M   X   Instruction       Interpretation
81:9576   8   8   LDA $37
81:9578   8   8   BIT #$02
81:957A   8   8   BEQ $81:957F
81:957C   8   8   STZ $69           ; Left clears the facing field.
81:957E   8   8   RTS
```

### 81:957F

Test right if left was absent.

```asm
; Source    M   X   Instruction       Interpretation
81:957F   8   8   BIT #$01
81:9581   8   8   BEQ $81:9587
81:9583   8   8   LDA #$40
81:9585   8   8   STA $69           ; Right sets bit six.
81:9587   8   8   RTS
```

### 81:817F

Player suffix before the actor and projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
81:817F   8   8   JSR $99C9
81:8182   8   8   JSR $9B71
81:8185   8   8   JSL $848FCA
81:8189   8   8   LDA #$08
81:818B   8   8   TRB $7E
81:818D   8   8   STZ $19           ; Clear the prior placement bit.
81:818F   8   8   LDA $11
81:8191   8   8   AND #$3F
81:8193   8   8   ORA $69           ; Merge the direction.
81:8195   8   8   STA $11           ; This byte feeds placement and the weapon.
```

### 81:93E6

Player reserves a shot slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93E6   8  16   INC $35
81:93E8   8  16   INC $0000,X       ; Second shot activates $1268.
81:93EB   8  16   STZ $000B,X
```

### 81:A21E

The normal shot runs in its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:A21E   8   8   LDX $01
81:A220   8   8   JSR ($A224,X)     ; Offset zero selects initialization.
81:A223   8   8   RTL
```

### 81:A22E

Shot direction in 8.8 units.

```asm
; Source    M   X   Instruction       Interpretation
81:A22E   8   8   JSR $A54C         ; Copy player facing and calculate the muzzle.
81:A231   8   8   REP #$20
81:A233  16   8   LDA #$0400
81:A236  16   8   BIT $10           ; Read bit six of shot +$11 into V.
81:A238  16   8   BVS $81:A23D      ; Retain positive speed when set.
81:A23A  16   8   LDA #$FC00        ; Otherwise use negative speed.
81:A23D  16   8   STA $1A           ; Write the signed horizontal rate.
81:A23F  16   8   STZ $1C
81:A241  16   8   LDA #$BE1D
81:A244  16   8   STA $20
81:A246  16   8   SEP #$20
81:A248   8   8   STZ $2F
```

### 81:A55C

Transfer player flags.

```asm
; Source    M   X   Instruction       Interpretation
81:A55C   8   8   STY $0000
81:A55F   8   8   LDX $1F7A
81:A562   8   8   LDA $0BB9         ; Read $0BB9.
81:A565   8   8   AND #$70          ; Preserve bit six.
81:A567   8   8   ORA $0000
81:A56A   8   8   STA $11           ; Save in the same position for the shot.
81:A56C   8   8   STZ $30
```

### 81:A587

Apply the signed muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
81:A587   8   8   REP #$20
81:A589  16   8   LDA $0000
81:A58C  16   8   BIT $10
81:A58E  16   8   BVS $81:A594      ; Take the positive displacement when V is set.
81:A590  16   8   EOR #$FFFF
81:A593  16   8   INC A
81:A594  16   8   CLC
81:A595  16   8   ADC $0BAD
81:A598  16   8   STA $05           ; Origin reflects the player action before placement.
81:A59A  16   8   LDX $0A
81:A59C  16   8   CPX #$01
81:A59E  16   8   BEQ $81:A5A9
81:A5A0  16   8   LDA $0BB0
81:A5A3  16   8   CLC
81:A5A4  16   8   ADC $0002
81:A5A7  16   8   STA $08           ; Store the shot's own integer Y.
81:A5A9  16   8   SEP #$20
81:A5AB   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-shared-87c6b1.md`
- `docs/parity/native-code/x1/x1-shared-87c646.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_sky_claw_capture.py`

## Open questions

- Stage 05, checkpoint zero. Use the original foreground, scanner, READY sequence and separate player windows from test_x1_chameleon_axemax. Supply right on visits 175 through 383, then release. No position, enemy, facing or capture setup. The action and suffix share WRAM. The intervening cartridge check, external feedback, interrupts, device services and presentation are outside the probes. Visit numbers count scheduler calls.
- After each actual overlap at $84:9B25 stop before $84:9D07. Independently enter $84:9D23 with the same WRAM and live CPU return stack. No device readback or counter update is supplied. From an initial zero, even two increments in either route leave the sign clear. In the later calls the probe checks that only $80:9A75 reads $1F9F and the nonnegative branch is taken. Subsequent results are conditional on these suffixes.
- On visit 529 press jump, left and shot together. The player starts action six with upward rate 1363, still faces right and fires from (405,1676). Alternate the horizontal inputs while holding jump. Upward rate decreases by 64 on each visit through 545. Every placement preserves both fractional bytes measured at the end of the player action.
- Fork the state at the end of visit 537. On visit 538 use jump and right or jump and left, each with and without a second shot. With right, player +$69 and +$11 are $40 and $62. X goes from 409 to 398. The shot starts at (434,1655). With left the bytes are $00 and $22. X goes from 406 to 410. The shot starts at (381,1655). Both bodies are at (404,1650) and both players end at Y 1666. The second shot independently identifies which facing means right.
- A05 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. X1SkyClawControl.Place uses +6 for PlayerFacesRight and −6 for false. SkyClaw maps the property to Direction.RIGHT and CapturedIntegerAssignmentsKeepPlayerFractionsAndFacingOffset expects X 94 for body X 100 and false. At body X 404 those offsets predict 410 for right and 398 for left, reversed relative to the two live shot directions. Managed runtime, sprite output and the visible effect of +$19 are untested.
