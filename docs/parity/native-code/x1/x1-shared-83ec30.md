# X1 — Stage 09 Ride Armor retreat, firing pose and stun shot allocation

X1 USA v1.0, $83:EC30 at headerless file offset $01EC30. Actor $67 at placement index 48 uses action $14 for the low-HP retreat. The airborne substep updates position once even on the visit that detects the floor. The firing exit tries one $16 slot and returns to decision $00 regardless of allocation or player readiness. This is the fortress counterpart to Intro $32 action $18 at $83:D3C5 in x1-actor-scrap-robo. M8/X8, DBR $86, D at the actor and decimal clear at dispatch and return.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Action offset $14 during retreat and $00 after firing. | `83:E866` |
| Actor direct page | +$03 | 1 | Retreat substeps 0, 2 and 4. | `83:EC30`, `83:EC3D`, `83:EC71` |
| Actor direct page | +$05 | 2 | Integer actor X. | `83:EEB2` |
| Actor direct page | +$08 | 2 | Integer actor Y. | `83:EEB7` |
| Actor direct page | +$0F | 1 | Negative marker on entry permits firing. | `83:EC80` |
| Actor direct page | +$1A | 2 | Horizontal speed 0, +376 or −376. | `83:EC59` |
| Actor direct page | +$1C | 2 | Upward speed, initially 1363. | `83:EC5E` |
| Actor direct page | +$2B | 1 | Latched floor flag in bit 2. | `83:EC69` |
| Actor direct page | +$2F | 1 | Airborne counter starts at two and is cleared before the last integration. | `83:EC3F`, `83:EC73` |
| Actor direct page | +$33 | 1 | Facing from bit 6 controls the retreat and the opposite shot offset. | `83:EC52`, `83:EEA1`, `83:EEAB` |
| Projectile slot in X16 | +$00 | 1 | Status low byte, initialized by INC. | `83:EE99` |
| Projectile slot in X16 | +$05 | 2 | Integer X, actor X plus or minus 22. | `83:EEB4` |
| Projectile slot in X16 | +$08 | 2 | Integer Y, actor Y minus 30. | `83:EEBD` |
| Projectile slot in X16 | +$0A | 1 | Stun shot ID $16. | `83:EE9E` |
| Projectile slot in X16 | +$11 | 1 | Copy of armor +$33. | `83:EEA3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:E8DA` | `30 EC` | `83` | `83:EC30` | `83:E868` | Action $14, retreat and shot. |
| `83:EC35` | `3B EC` | `83` | `83:EC3B` | `83:EC32` | Retreat substep 0. |
| `83:EC37` | `69 EC` | `83` | `83:EC69` | `83:EC32` | Retreat substep 2. |
| `83:EC39` | `80 EC` | `83` | `83:EC80` | `83:EC32` | Retreat substep 4. |
| `83:EC47` | `86 90 84` | encoded | `84:9086` | `83:EC46` | Random draw. |
| `83:EC65` | `07 8F 84` | encoded | `84:8F07` | `83:EC64` | Jump sequence. |
| `83:EC78` | `07 8F 84` | encoded | `84:8F07` | `83:EC77` | Firing sequence. |
| `83:EC7C` | `74 81 82` | encoded | `82:8174` | `83:EC7B` | Gravity and integration. |
| `83:EC85` | `93 EE` | `83` | `83:EE93` | `83:EC84` | Allocate the shot. |
| `83:EC8A` | `F1 86` | `83` | `83:86F1` | `83:EC89` | Set action and clear substep. |
| `83:EC8D` | `EA 8E 84` | encoded | `84:8EEA` | `83:EC8C` | Advance animation. |
| `83:EE94` | `58 83 82` | encoded | `82:8358` | `83:EE93` | Shared eight-slot projectile allocator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:E866

Active dispatch after the dialogue latch clears.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Load the action. The near HP gate can write $14 when masked player HP is below seven.
83:E868   8   8   JSR ($E8C6,X)     ; Use a word from the same program bank.
```

### 83:EC30

Three substep words.

```asm
; Source    M   X   Instruction       Interpretation
83:EC30   8   8   LDX $03           ; Read a byte offset, without doubling it.
83:EC32   8   8   JMP ($EC35,X)     ; Indirect jump leaves the return address of the active dispatcher in place.
```

### 83:EC3B

Enter the jump without moving.

```asm
; Source    M   X   Instruction       Interpretation
83:EC3B   8   8   LDA #$02          ; Set the airborne substep to two.
83:EC3D   8   8   STA $03
83:EC3F   8   8   STA $2F           ; Store the same byte as the terrain airborne state.
83:EC41   8   8   REP #$30          ; Widen both A and the indices.
83:EC43  16  16   LDX #$0000        ; Prepare zero horizontal movement.
83:EC46  16  16   JSL $849086       ; Obtain the full random accumulator.
83:EC4A  16  16   BIT #$0007        ; Test the low three bits without modifying A.
83:EC4D  16  16   BEQ $83:EC59      ; Z set keeps X=0 regardless of facing.
83:EC4F  16  16   LDX #$0178        ; A left-facing actor retreats right at 376 subpixels per update.
83:EC52  16  16   BIT $32           ; Word BIT +$32 gets V from +$33 bit 6.
83:EC54  16  16   BVC $83:EC59      ; Left-facing keeps the positive speed.
83:EC56  16  16   LDX #$FE88        ; A right-facing actor retreats left.
83:EC59  16  16   STX $1A           ; Save horizontal speed including the zero outcome.
83:EC5B  16  16   LDA #$0553        ; Set upward speed to 1363.
83:EC5E  16  16   STA $1C
83:EC60  16  16   SEP #$30          ; Restore byte widths before setting the sequence.
83:EC62   8   8   LDA #$03          ; Select sequence three in group $52.
83:EC64   8   8   JSL $848F07
83:EC68   8   8   RTS               ; The first movement is on the next visit.
```

### 83:EC69

Airborne update with a final step on landing.

```asm
; Source    M   X   Instruction       Interpretation
83:EC69   8   8   LDA $2B           ; Read the previous contact flags.
83:EC6B   8   8   BIT #$04          ; Mask the floor bit.
83:EC6D   8   8   BEQ $83:EC7B      ; No floor goes directly to movement.
83:EC6F   8   8   LDA #$04          ; Set the firing substep before the final step.
83:EC71   8   8   STA $03
83:EC73   8   8   STZ $2F           ; Clear the airborne byte.
83:EC75   8   8   LDA #$0F          ; Initialize selector $0F and continue into the common movement call.
83:EC77   8   8   JSL $848F07
83:EC7B   8   8   JSL $828174       ; Apply gravity and motion, even on the transition. The outer phase runs the terrain pass afterward.
83:EC7F   8   8   RTS               ; No test of player readiness.
```

### 83:EC80

Firing pose, terminal entry.

```asm
; Source    M   X   Instruction       Interpretation
83:EC80   8   8   LDA $0F           ; Sample the marker sign before advancing.
83:EC82   8   8   BPL $83:EC8C      ; Clear bit 7 permits another advance.
83:EC84   8   8   JSR $EE93         ; Attempt one stun projectile, with no capacity retry.
83:EC87   8   8   LDA #$00          ; Request decision $00 on either result.
83:EC89   8   8   JMP $86F1         ; Clear the substep and return. The ready check at $83:EEC3 is bypassed.
```

### 83:EC8C

Firing pose, nonterminal entry.

```asm
; Source    M   X   Instruction       Interpretation
83:EC8C   8   8   JSL $848EEA       ; Advance the animation without moving the actor.
83:EC90   8   8   RTS               ; The new marker is first tested on the following visit.
```

### 83:EE93

One allocation request.

```asm
; Source    M   X   Instruction       Interpretation
83:EE93   8   8   JSL $828358       ; Scan eight $40-byte slots at $1428 through $15E8. A nonzero status word is busy. Both exits have M8/X16.
```

### 83:EE97

Handle failure before initializing any projectile fields.

```asm
; Source    M   X   Instruction       Interpretation
83:EE97   8  16   BNE $83:EEC0      ; Z clear means full pool. Skip all stores.
83:EE99   8  16   INC $0000,X       ; Increment the status low byte to one at the free X16 slot.
83:EE9C   8  16   LDA #$16          ; Use projectile $16. Its next update initializes the native aim path.
83:EE9E   8  16   STA $000A,X
83:EEA1   8  16   LDA $33           ; Read the armor facing byte.
83:EEA3   8  16   STA $0011,X       ; Copy it to projectile +$11.
```

### 83:EEA6

Integer origin only.

```asm
; Source    M   X   Instruction       Interpretation
83:EEA6   8  16   REP #$21          ; Set M16 and clear carry, leaving X16.
83:EEA8  16  16   LDA #$0016        ; Prepare a 22-pixel rightward offset.
83:EEAB  16  16   BIT $32           ; Read facing through V. BIT preserves the carry cleared by REP.
83:EEAD  16  16   BVS $83:EEB2      ; Right retains +22.
83:EEAF  16  16   LDA #$FFEA        ; Left substitutes −22.
83:EEB2  16  16   ADC $05           ; Add integer actor X.
83:EEB4  16  16   STA $0005,X       ; Store projectile integer X. Fraction +$04 is untouched.
83:EEB7  16  16   LDA $08           ; Read actor integer Y.
83:EEB9  16  16   CLC               ; Discard the carry from the X calculation.
83:EEBA  16  16   ADC #$FFE2        ; Subtract 30 pixels.
83:EEBD  16  16   STA $0008,X       ; Store projectile integer Y without replacing fraction +$07.
```

### 83:EEC0

Merge M16/X16 on success and M8/X16 on failure.

```asm
; Source    M   X   Instruction       Interpretation
83:EEC0  16  16   SEP #$30          ; SEP is independent of incoming widths. Restore M8/X8.
83:EEC2   8   8   RTS               ; Return to the unconditional decision request.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-83e813.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-shared-81b3f9.md`
- `docs/parity/native-code/x1/x1-actor-2e.md`
- `tools/parity/test_x1_bank83_riders.py`
- `tools/parity/test_x1_armor_choice.py`
- `tools/parity/test_x1_armor_handoff.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `tools/parity/test_x1_armor_dash.py`

## Open questions

- Regression in test_x1_armor_dash.py. Start from the $67 placement at (2864,1422) on stage 09, supply the window completion and choose a target 24 pixels away with HP six and seed one. Number the first retreat visit one. The selector reaches substep four on 44, after 43 movement calls. The observed position is 733184 ± 16168 and 364175 subpixels. The terminal marker is exposed on 52. Visit 53 fires 30 pixels above the integer origin, preserving seeded fractions 87 and 179.
- With seven occupied status high bytes only the final slot is used. All eight busy leaves the pool untouched. Both branches write action zero on 53 even with player +$7E negative. Visit 54 then selects capture $16. Check the Intro counterpart with test_x1_armor_handoff.py, which uses separate state and release timing.
- BaseEngine routes X1 $67 to RideArmorVile, whose subclass has no local attack override in this checkout. IntroArmorCombat.Retreat handles the separate $32 encounter. Its timing does not establish parity for the fortress action. Test the equivalent stage 09 enemy under load before attributing any fallback behavior to the generic boss class.
- The map and actor placement are native. The test controls target, starting seed and dialogue completion and omits other pools and presentation. This is not a replay through the entire room. No equivalent action assignment is inferred for X2 or X3.
