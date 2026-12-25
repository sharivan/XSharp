# X3 — Volt Catfish charge, pulse groups and wall recovery

The X3 USA combat dispatcher reaches action $08 after the decision timer underflows with player state other than $74 and HP below 16 in the normal 0..32 range. Charge uses nine even substate offsets. The windup end marker immediately enters the first terrain-tested jump step. After landing, two separate 20-update delays surround the wind marker and attached-pair request. Eight groups of 40 countdown updates plus one boundary update give 24 pulse attempts over 328 uninterrupted dispatches. Failures consume attempts. The last boundary leaves the timer at 40, and the subsequent dash setup changes damage before the first displacement. XSharp can represent the two parts of substate $0A with ChargeWind and ChargePause. Entry uses byte loads of adjacent state fields and byte literals for A, X and Y. REP and SEP bracket wider arithmetic and slot indexing. All references are static.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Volt Catfish direct page | +$02 | 1 | Combat action byte offset. Value $08 selects the charge tree. Side contact resets it to zero. | `13:EBF4`, `13:ECC8`, `13:F04B` |
| Volt Catfish direct page | +$03 | 1 | Charge substate in two-byte steps from $00 to $10. The marker latch separates both halves of $0A. | `13:ECBC`, `13:EEBF`, `13:EF07`, `13:EF19`, `13:EF4F`, `13:EF60`, `13:EF82`, `13:EFB5`, `13:EFFE`, `13:F01A`, `13:F04D` |
| Volt Catfish direct page | +$05 | 2 | World X in integer pixels. Entry orientation uses only bit 7 of the low byte. The speed calculation and dash comparison use the full word. | `13:EED6`, `13:EEED`, `02:E146`, `13:F1E8` |
| Volt Catfish direct page | +$08 | 2 | World Y in integer pixels, copied to children separately from the fraction. | `13:F1ED`, `13:F22D` |
| Volt Catfish direct page | +$0F | 1 | Script flags. Bit 7 gates takeoff, the landing effect and the once-only pair. | `13:EF10`, `13:EF5A`, `13:EF9B` |
| Volt Catfish direct page | +$11 | 1 | Packed attributes. Bit 6 selects rightward motion when set. The repeated helper rebuilds other bits during charge. | `13:EEDC`, `13:EEE2`, `13:F008`, `13:F03E`, `13:F114`, `02:E14E`, `02:E154` |
| Volt Catfish direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. The dash writes the integer and fraction separately. | `13:EEF8`, `13:F014`, `13:F016` |
| Volt Catfish direct page | +$1C | 2 | Stored vertical speed in 1/256 pixel units, positive upward. The high byte is sampled before acceleration. | `13:EEFD`, `13:EF29` |
| Volt Catfish direct page | +$1E | 1 | Vertical speed decrement of $40 subpixels per update during the jump. | `13:EF03` |
| Volt Catfish direct page | +$26 | 1 | Body contact damage changes from two to six at dash setup and back to two at side contact. | `13:F01E`, `13:F042` |
| Volt Catfish direct page | +$27 | 1 | HP byte compared with $10 at decision expiry. | `13:ECC0` |
| Volt Catfish direct page | +$28 | 1 | Receiver row $0D after the first delay and $16 after wall contact. | `13:EF86`, `13:F046` |
| Volt Catfish direct page | +$2B | 1 | Terrain result. Mask $04 admits landing and mask $03 admits dash exit. | `13:EF3D`, `13:F032` |
| Volt Catfish direct page | +$2F | 1 | Airborne marker written before each charge jump probe. | `13:EF23` |
| Volt Catfish direct page | +$38 | 1 | Attribute mask merged on wall recovery and when constructing child attributes. | `13:F03C`, `13:F1DE`, `13:F218` |
| Volt Catfish direct page | +$39 | 1 | Reusable timer. The decision uses signed underflow. Each delay tests zero after decrement. Pulses test zero before decrement for the separate boundary. | `13:ECAC`, `13:EF67`, `13:EF76`, `13:EFA1`, `13:EFA9`, `13:EFBD`, `13:EFD3`, `13:EFDF`, `13:EFF0` |
| Volt Catfish direct page | +$3A | 1 | Groups remaining, initialized to eight and decremented only on boundary dispatches. | `13:EFB9`, `13:EFE1` |
| Volt Catfish direct page | +$3C | 1 | Prior child signals cleared before selecting a new action. | `13:ECBE` |
| Volt Catfish direct page | +$3D | 1 | One-time latch reused for selecting the falling pose and later for consuming the charge pair request. | `13:EF15`, `13:EF25`, `13:EF2D`, `13:EF51`, `13:EF8B`, `13:EF97`, `13:EFA3` |
| Absolute RAM | $1F57 | 1 | Absolute mirror of the active receiver row. | `13:EF88`, `13:F048` |
| Absolute RAM | $09CC | 1 | Bit 1 supplies the alternating portion of the packed charge attributes. | `13:F0FE` |
| Absolute RAM | $1E5D | 2 | Camera left in integer pixels, used to aim the jump at camera left plus 128. | `13:EEE6` |
| Projectile slot at X | +$00 | 2 | A zero header word marks an available slot. The initializer increments the low byte and clears the high byte. | `02:D8E3`, `13:F1C1`, `13:F1C9` |
| Projectile slot at X | +$0A | 1 | Child kind $27 for both forms. | `13:F1C6` |
| Projectile slot at X | +$0B | 1 | Form $0A for each attached column and $08 for a pulse. | `13:F124`, `13:F135`, `13:F14C` |
| Projectile slot at X | +$28 | 1 | Receiver initialized to $03 on allocation and then overwritten with $16. | `02:D8FC`, `13:F1CE` |
| Projectile slot at X | +$3A | 1 | Attached column index in creation order, zero then one. | `13:F127`, `13:F13A` |
| Projectile slot at X | +$3E | 2 | Runtime owner pointer copied from register D by TDC. This is a direct-page base with no stored bank. | `13:F1F2`, `13:F1F3` |
| Charge effect slot at X | +$1E | 2 | Runtime owner pointer copied from D for the separate effect record. | `13:F232`, `13:F233` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:EC96` | `BF EE` | `13` | `13:EEBF` | `13:EBF6` | Action $08 calls the charge dispatcher via the word at $EC8E + $08 in the program bank. |
| `13:EEC4` | `D6 EE` | `13` | `13:EED6` | `13:EEC1` | Charge offset $00 selects the handler to compute center jump. |
| `13:EEC6` | `10 EF` | `13` | `13:EF10` | `13:EEC1` | Charge offset $02 selects the handler to wait for windup. |
| `13:EEC8` | `21 EF` | `13` | `13:EF21` | `13:EEC1` | Charge offset $04 selects the handler to integrate jump and probe terrain. |
| `13:EECA` | `5A EF` | `13` | `13:EF5A` | `13:EEC1` | Charge offset $06 selects the handler to wait for landing marker. |
| `13:EECC` | `76 EF` | `13` | `13:EF76` | `13:EEC1` | Charge offset $08 selects the handler to delay the receiver switch. |
| `13:EECE` | `94 EF` | `13` | `13:EF94` | `13:EEC1` | Charge offset $0A selects the handler to request the pair and pause. |
| `13:EED0` | `D0 EF` | `13` | `13:EFD0` | `13:EEC1` | Charge offset $0C selects the handler to count pulses and groups. |
| `13:EED2` | `01 F0` | `13` | `13:F001` | `13:EEC1` | Charge offset $0E selects the handler to set dash direction and damage. |
| `13:EED4` | `27 F0` | `13` | `13:F027` | `13:EEC1` | Charge offset $10 selects the handler to move to a wall. |
| `13:EF36` | `F8 D6 02` | encoded | `02:D6F8` | `13:EF35` | Accelerate and integrate the charge jump. |
| `13:EF3A` | `F7 C0 04` | encoded | `04:C0F7` | `13:EF39` | Resolve jump terrain. |
| `13:EF63` | `F9 F1` | `13` | `13:F1F9` | `13:EF62` | Try one charge effect. |
| `13:EF95` | `FE F0` | `13` | `13:F0FE` | `13:EF94` | Update attributes before the pair or pause. |
| `13:EFA6` | `17 F1` | `13` | `13:F117` | `13:EFA5` | Request attached columns. |
| `13:EFD1` | `FE F0` | `13` | `13:F0FE` | `13:EFD0` | Update attributes during all group dispatches. |
| `13:EFF9` | `3F F1` | `13` | `13:F13F` | `13:EFF8` | Attempt a single pulse. |
| `13:F002` | `FE F0` | `13` | `13:F0FE` | `13:F001` | Refresh attributes immediately before choosing direction. |
| `13:F005` | `3F E1 02` | encoded | `02:E13F` | `13:F004` | Set facing from the player position. |
| `13:F028` | `FE F0` | `13` | `13:F0FE` | `13:F027` | Refresh attributes during the moving dash. |
| `13:F02B` | `F3 D7 02` | encoded | `02:D7F3` | `13:F02A` | Integrate X alone. |
| `13:F02F` | `F7 C0 04` | encoded | `04:C0F7` | `13:F02E` | Resolve dash terrain. |
| `13:F11A` | `DE D8 02` | encoded | `02:D8DE` | `13:F119` | Find the first column slot. |
| `13:F120` | `BF F1` | `13` | `13:F1BF` | `13:F11F` | Initialize column zero. |
| `13:F12B` | `DE D8 02` | encoded | `02:D8DE` | `13:F12A` | Find a second independent column slot. |
| `13:F131` | `BF F1` | `13` | `13:F1BF` | `13:F130` | Initialize column one. |
| `13:F142` | `DE D8 02` | encoded | `02:D8DE` | `13:F141` | Find a pulse slot. |
| `13:F148` | `BF F1` | `13` | `13:F1BF` | `13:F147` | Initialize the pulse. |
| `13:F1FC` | `59 D8 02` | encoded | `02:D859` | `13:F1FB` | Search the effect pool separately. |
| `13:F202` | `0A F2` | `13` | `13:F20A` | `13:F201` | Initialize the charge effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:EBF4

Select a combat action before the weapon result check.

```asm
; Source    M   X   Instruction       Interpretation
13:EBF4   8   8   LDX $02           ; Read the byte offset independently of the following substate.
13:EBF6   8   8   JSR ($EC8E,X)     ; Call the selected bank $13 action using a word entry at $EC8E + X. Control returns to $EBF9.
```

### 13:ECAC

Handle decision wait expiry and the player-state exception.

```asm
; Source    M   X   Instruction       Interpretation
13:ECAC   8   8   DEC $39           ; Decrement the decision timer as a byte.
13:ECAE   8   8   BPL $13:ECCA      ; Nonnegative values, including zero, go directly to the return at $ECCA.
13:ECB0   8   8   LDA $09DA
13:ECB3   8   8   CMP #$74
13:ECB5   8   8   BNE $13:ECBC      ; Only player states other than $74 reach the HP gate.
13:ECB7   8   8   STZ $02           ; Restart action zero.
13:ECB9   8   8   STZ $03           ; Reset the substate as well.
13:ECBB   8   8   RTS
```

### 13:ECBC

Choose the low-health path.

```asm
; Source    M   X   Instruction       Interpretation
13:ECBC   8   8   STZ $03           ; Start the next action at offset zero.
13:ECBE   8   8   STZ $3C           ; Clear the previous child signals.
13:ECC0   8   8   LDA $27           ; Read current HP.
13:ECC2   8   8   CMP #$10
13:ECC4   8   8   BPL $13:ECCB      ; BPL uses the sign of HP minus $10. Within 0..32 HP this takes the ordinary jump for 16 or above.
13:ECC6   8   8   LDA #$08
13:ECC8   8   8   STA $02           ; Store action $08 and return. Charge setup needs the next action dispatch.
13:ECCA   8   8   RTS
```

### 13:ECCB

Keep the ordinary jump as the comparison case.

```asm
; Source    M   X   Instruction       Interpretation
13:ECCB   8   8   LDA #$02
13:ECCD   8   8   STA $02           ; Choose action $02 on the upper side of the threshold.
13:ECCF   8   8   RTS
```

### 13:EEBF

Dispatch the nine charge substates.

```asm
; Source    M   X   Instruction       Interpretation
13:EEBF   8   8   LDX $03           ; Read an even offset from $00 to $10 for the reviewed states.
13:EEC1   8   8   JMP ($EEC4,X)     ; Jump through bank $13 words at $EEC4 + X. There is no range check here.
```

### 13:EED6

Orient from the low byte of world X.

```asm
; Source    M   X   Instruction       Interpretation
13:EED6   8   8   LDA $05
13:EED8   8   8   BMI $13:EEE0      ; If bit 7 is set, take the left-facing path. The camera-relative distance has yet to be computed.
13:EEDA   8   8   LDA #$40
13:EEDC   8   8   TSB $11           ; Set bit 6 without overwriting other attributes.
13:EEDE   8   8   BRA $13:EEE4      ; Join the speed calculation.
```

### 13:EEE0

Compute the center jump and select windup.

```asm
; Source    M   X   Instruction       Interpretation
13:EEE0   8   8   LDA #$40
13:EEE2   8   8   TRB $11           ; Clear facing bit 6 for the upper half of the low X byte.
13:EEE4   8   8   REP #$21          ; Select 16-bit A and clear carry for the addition. X and Y stay 8-bit.
13:EEE6  16   8   LDA $1E5D         ; Read the integer camera left edge.
13:EEE9  16   8   ADC #$0080
13:EEEC  16   8   SEC
13:EEED  16   8   SBC $05           ; Subtract integer actor X from camera left plus 128.
13:EEEF  16   8   STA $0000         ; Save the signed word difference in absolute scratch RAM.
13:EEF2  16   8   ASL A
13:EEF3  16   8   ASL A
13:EEF4  16   8   CLC
13:EEF5  16   8   ADC $0000         ; Add the saved difference to four times itself, modulo 65536.
13:EEF8  16   8   STA $1A           ; Store horizontal speed in units of 1/256 pixel per update.
13:EEFA  16   8   LDA #$0700
13:EEFD  16   8   STA $1C           ; Initialize upward speed to seven pixels per update.
13:EEFF  16   8   SEP #$20          ; Restore byte A for gravity, substate and selector.
13:EF01   8   8   LDA #$40
13:EF03   8   8   STA $1E           ; Set the vertical decrement to $40, one quarter pixel per update squared.
13:EF05   8   8   LDA #$02
13:EF07   8   8   STA $03           ; Wait in substate $02.
13:EF09   8   8   LDA #$03
13:EF0B   8   8   JSL $04B967       ; Select script 3 without stepping the jump here.
13:EF0F   8   8   RTS
```

### 13:EF10

Wait for the windup marker.

```asm
; Source    M   X   Instruction       Interpretation
13:EF10   8   8   LDA $0F
13:EF12   8   8   BMI $13:EF15      ; Bit 7 of the current script flags admits the first jump update. Otherwise return.
13:EF14   8   8   RTS
```

### 13:EF15

Fall through from the marker into motion.

```asm
; Source    M   X   Instruction       Interpretation
13:EF15   8   8   STZ $3D           ; Clear the falling-pose latch.
13:EF17   8   8   LDA #$04
13:EF19   8   8   STA $03           ; Subsequent updates enter $EF21 directly.
13:EF1B   8   8   LDA #$04
13:EF1D   8   8   JSL $04B967       ; Select script 4 and continue in the same dispatch.
```

### 13:EF21

Advance the airborne phase and accept only a floor flag.

```asm
; Source    M   X   Instruction       Interpretation
13:EF21   8   8   LDA #$01
13:EF23   8   8   STA $2F           ; Mark airborne before terrain resolution.
13:EF25   8   8   LDA $3D
13:EF27   8   8   BNE $13:EF35      ; Skip the pose test after the first downward transition.
13:EF29   8   8   LDA $1D
13:EF2B   8   8   BPL $13:EF35      ; Inspect the sign of stored vertical speed before acceleration. Zero still skips the falling pose.
13:EF2D   8   8   INC $3D           ; Latch the first negative speed.
13:EF2F   8   8   LDA #$05
13:EF31   8   8   JSL $04B967       ; Select script 5.
13:EF35   8   8   JSL $02D6F8       ; Apply acceleration and integrate both axes, including on the marker update.
13:EF39   8   8   JSL $04C0F7       ; Resolve terrain before sampling collision bits.
13:EF3D   8   8   LDA $2B
13:EF3F   8   8   BIT #$04
13:EF41   8   8   BEQ $13:EF59      ; Without bit 2, return even if a side bit was set.
13:EF43   8   8   LDA #$0A
13:EF45   8   8   LDX #$01
13:EF47   8   8   LDY #$01
13:EF49   8   8   JSL $04D5A2       ; Request the landing shake with A=$0A, X=$01 and Y=$01. The immediate index operands establish 8-bit X and Y.
13:EF4D   8   8   LDA #$06
13:EF4F   8   8   STA $03           ; Enter landing substate $06.
13:EF51   8   8   STZ $3D           ; Release the falling-pose latch.
13:EF53   8   8   LDA #$07
13:EF55   8   8   JSL $04B967       ; Select landing script 7.
13:EF59   8   8   RTS
```

### 13:EF5A

Begin the first delay at the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
13:EF5A   8   8   LDA $0F
13:EF5C   8   8   BPL $13:EF75      ; Wait while the terminal bit is clear.
13:EF5E   8   8   LDA #$08
13:EF60   8   8   STA $03           ; Enter $08 before effect allocation.
13:EF62   8   8   JSR $F1F9         ; Try to spawn the charge effect. The following timer write is unconditional.
13:EF65   8   8   LDA #$14
13:EF67   8   8   STA $39           ; Seed 20 ticks. The first decrement is on the next dispatch.
13:EF69   8   8   LDA #$74
13:EF6B   8   8   JSL $01802B       ; Request cue $74.
13:EF6F   8   8   LDA #$0C
13:EF71   8   8   JSL $04B967       ; Select script $0C.
13:EF75   8   8   RTS
```

### 13:EF76

Activate the alternate receiver when the first delay expires.

```asm
; Source    M   X   Instruction       Interpretation
13:EF76   8   8   DEC $39           ; Decrement before comparing with zero.
13:EF78   8   8   BNE $13:EF93      ; Keep waiting while nonzero.
13:EF7A   8   8   LDA #$70
13:EF7C   8   8   JSL $01802B       ; Request cue $70.
13:EF80   8   8   LDA #$0A
13:EF82   8   8   STA $03           ; Enter substate $0A.
13:EF84   8   8   LDA #$0D
13:EF86   8   8   STA $28           ; Set receiver $0D on the body.
13:EF88   8   8   STA $1F57         ; Mirror the same receiver into absolute $1F57.
13:EF8B   8   8   STZ $3D           ; Arm the once-only pair request.
13:EF8D   8   8   LDA #$0E
13:EF8F   8   8   JSL $04B967       ; Select wind script $0E.
13:EF93   8   8   RTS
```

### 13:EF94

Wait for the wind marker and issue a single pair request.

```asm
; Source    M   X   Instruction       Interpretation
13:EF94   8   8   JSR $F0FE         ; Refresh packed attributes before checking the latch.
13:EF97   8   8   LDA $3D
13:EF99   8   8   BNE $13:EFA9      ; Once latched, enter the second countdown at $EFA9.
13:EF9B   8   8   LDA $0F
13:EF9D   8   8   BPL $13:EFA8      ; Stay in the wind phase until flag bit 7 is set.
13:EF9F   8   8   LDA #$14
13:EFA1   8   8   STA $39           ; Reload 20 ticks for the independent pause.
13:EFA3   8   8   INC $3D           ; Commit the latch before attempting either allocation.
13:EFA5   8   8   JSR $F117         ; Request up to two attached children. Even zero allocations consume the marker.
13:EFA8   8   8   RTS
```

### 13:EFA9

Enter the first pulse group.

```asm
; Source    M   X   Instruction       Interpretation
13:EFA9   8   8   DEC $39           ; Count down only on later visits to $0A.
13:EFAB   8   8   BNE $13:EFA8      ; Reuse the return at $EFA8 until zero.
13:EFAD   8   8   LDA #$71
13:EFAF   8   8   JSL $01802B       ; Request cue $71.
13:EFB3   8   8   LDA #$0C
13:EFB5   8   8   STA $03           ; Select group processing at substate $0C.
13:EFB7   8   8   LDA #$08
13:EFB9   8   8   STA $3A           ; Start eight groups.
13:EFBB   8   8   LDA #$28
13:EFBD   8   8   STA $39           ; Load 40 countdown ticks for the first group.
13:EFBF   8   8   LDA #$28
13:EFC1   8   8   LDX #$03
13:EFC3   8   8   LDY #$01
13:EFC5   8   8   JSL $04D5A2       ; Request shake with A=$28, X=$03 and Y=$01.
13:EFC9   8   8   LDA #$0F
13:EFCB   8   8   JSL $04B967       ; Select script $0F.
13:EFCF   8   8   RTS
```

### 13:EFD0

Recognize a separate boundary update after the zero pulse.

```asm
; Source    M   X   Instruction       Interpretation
13:EFD0   8   8   JSR $F0FE         ; Rebuild the attributes even on a boundary.
13:EFD3   8   8   LDA $39
13:EFD5   8   8   BNE $13:EFF0      ; A nonzero timer enters the decrement path. Entry at zero proceeds to the boundary.
13:EFD7   8   8   LDA #$48
13:EFD9   8   8   JSL $01802B       ; Request cue $48 on all eight boundaries.
13:EFDD   8   8   LDA #$28
13:EFDF   8   8   STA $39           ; Reload 40 even on boundary eight.
13:EFE1   8   8   DEC $3A           ; Consume exactly one group.
13:EFE3   8   8   BEQ $13:EFFC      ; The last boundary skips the next shake and schedules dash setup.
13:EFE5   8   8   LDA #$28
13:EFE7   8   8   LDX #$03
13:EFE9   8   8   LDY #$01
13:EFEB   8   8   JSL $04D5A2       ; Repeat the group shake for each of the seven remaining groups.
13:EFEF   8   8   RTS
```

### 13:EFF0

Issue three pulse attempts per group.

```asm
; Source    M   X   Instruction       Interpretation
13:EFF0   8   8   DEC $39           ; Decrement a nonzero timer before the mask test.
13:EFF2   8   8   LDA $39
13:EFF4   8   8   AND #$0F          ; Select multiples of 16 in 39..0.
13:EFF6   8   8   BNE $13:EFFB      ; Return for all other values.
13:EFF8   8   8   JSR $F13F         ; Request one pulse at remaining counts 32, 16 and 0, on local updates 8, 24 and 40.
13:EFFB   8   8   RTS
```

### 13:EFFC

Defer dash setup.

```asm
; Source    M   X   Instruction       Interpretation
13:EFFC   8   8   LDA #$0E
13:EFFE   8   8   STA $03           ; Select $0E and return without moving.
13:F000   8   8   RTS
```

### 13:F001

Choose the dash direction.

```asm
; Source    M   X   Instruction       Interpretation
13:F001   8   8   JSR $F0FE         ; Retain the charge attribute cycle.
13:F004   8   8   JSL $02E13F       ; Compare player and body integer X. The helper sets bit 6 on equality in the room coordinate range.
13:F008   8   8   LDA $11
13:F00A   8   8   BIT #$40
13:F00C   8   8   BEQ $13:F012      ; A clear bit takes the negative three path.
13:F00E   8   8   LDA #$03
13:F010   8   8   BRA $13:F014      ; Positive three joins the common speed write.
```

### 13:F012

Install integer dash velocity and contact damage.

```asm
; Source    M   X   Instruction       Interpretation
13:F012   8   8   LDA #$FD          ; Use signed high byte $FD for leftward motion.
13:F014   8   8   STA $1B           ; Write the high byte selected by the facing test.
13:F016   8   8   STZ $1A           ; Clear only the fractional velocity byte. Stored Y speed is untouched.
13:F018   8   8   LDA #$10
13:F01A   8   8   STA $03           ; Select moving substate $10.
13:F01C   8   8   LDA #$06
13:F01E   8   8   STA $26           ; Raise body contact damage to six.
13:F020   8   8   LDA #$11
13:F022   8   8   JSL $04B967       ; Select script $11. The first X step occurs on the next dispatch.
13:F026   8   8   RTS
```

### 13:F027

Move only X and restore normal combat on a side hit.

```asm
; Source    M   X   Instruction       Interpretation
13:F027   8   8   JSR $F0FE         ; Refresh charge attributes before motion.
13:F02A   8   8   JSL $02D7F3       ; Apply horizontal speed alone.
13:F02E   8   8   JSL $04C0F7       ; Resolve terrain before inspecting either side bit.
13:F032   8   8   LDA $2B
13:F034   8   8   BIT #$03
13:F036   8   8   BEQ $13:F055      ; No side contact keeps the dash active. Floor alone cannot end it.
13:F038   8   8   LDA $11
13:F03A   8   8   AND #$40
13:F03C   8   8   ORA $38
13:F03E   8   8   STA $11           ; Replace the charge attributes with ($11 & $40) OR $38.
13:F040   8   8   LDA #$02
13:F042   8   8   STA $26           ; Restore contact damage two.
13:F044   8   8   LDA #$16
13:F046   8   8   STA $28           ; Restore the ordinary receiver $16.
13:F048   8   8   STA $1F57         ; Update its mirror before returning to the combat handler.
13:F04B   8   8   STZ $02           ; Return to decision action zero.
13:F04D   8   8   STZ $03           ; Reset the substate to zero.
13:F04F   8   8   LDA #$00
13:F051   8   8   JSL $04B967       ; Select script zero.
13:F055   8   8   RTS
```

### 13:F0FE

Rebuild the packed body attributes on every dispatch from $0A through $10.

```asm
; Source    M   X   Instruction       Interpretation
13:F0FE   8   8   LDA $09CC
13:F101   8   8   AND #$02          ; Isolate bit 1 of absolute $09CC.
13:F103   8   8   CLC
13:F104   8   8   ADC #$04
13:F106   8   8   CLC
13:F107   8   8   ADC #$29
13:F109   8   8   STA $0000         ; Store $2D or $2F in the low scratch byte.
13:F10C   8   8   LDA $11
13:F10E   8   8   AND #$40          ; Keep only facing bit 6.
13:F110   8   8   CLC
13:F111   8   8   ADC $0000
13:F114   8   8   STA $11           ; Store one of $2D, $2F, $6D or $6F. Dash setup can then change facing.
13:F116   8   8   RTS
```

### 13:F117

Allocate the two attached children in order.

```asm
; Source    M   X   Instruction       Interpretation
13:F117   8   8   REP #$10          ; Use 16-bit slot indexes and retain byte A.
13:F119   8  16   JSL $02D8DE       ; Scan the projectile pool for a free slot.
13:F11D   8  16   BNE $13:F17E      ; A full pool ends the pair before either child is made.
13:F11F   8  16   JSR $F1BF         ; Initialize a projectile in the returned slot.
13:F122   8  16   LDA #$0A
13:F124   8  16   STA $000B,X       ; Select form $0A.
13:F127   8  16   STZ $003A,X       ; The first child has index zero.
13:F12A   8  16   JSL $02D8DE       ; Scan again after the first slot is active.
13:F12E   8  16   BNE $13:F17E      ; Failure leaves child zero active without a retry.
13:F130   8  16   JSR $F1BF         ; Initialize the second projectile.
13:F133   8  16   LDA #$0A
13:F135   8  16   STA $000B,X       ; Use form $0A again.
13:F138   8  16   LDA #$01
13:F13A   8  16   STA $003A,X       ; The second child carries index one.
13:F13D   8  16   BRA $13:F17E      ; Join the common width restoration.
```

### 13:F13F

Try one independent pulse allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:F13F   8   8   REP #$10          ; Widen the slot indexes.
13:F141   8  16   JSL $02D8DE       ; Query the same pool as the attached pair.
13:F145   8  16   BNE $13:F17E      ; Skip only this pulse if no slot is free.
13:F147   8  16   JSR $F1BF         ; Initialize the allocated child.
13:F14A   8  16   LDA #$08
13:F14C   8  16   STA $000B,X       ; Set form $08. There is no pair-index store on this path.
13:F14F   8  16   BRA $13:F17E      ; Leave through the common exit.
```

### 13:F17E

Return to the byte-width body code.

```asm
; Source    M   X   Instruction       Interpretation
13:F17E   8  16   SEP #$30          ; Restore both byte A and byte indexes after either success or failure.
13:F180   8   8   RTS
```

### 13:F1BF

Initialize a projectile using the owner direct page and 16-bit X slot address.

```asm
; Source    M   X   Instruction       Interpretation
13:F1BF   8  16   REP #$10
13:F1C1   8  16   INC $0000,X       ; Make the zero slot header active.
13:F1C4   8  16   LDA #$27
13:F1C6   8  16   STA $000A,X       ; Assign projectile ID $27.
13:F1C9   8  16   STZ $0001,X       ; Clear the child state byte.
13:F1CC   8  16   LDA #$16
13:F1CE   8  16   STA $0028,X       ; Replace the allocator default with receiver $16 even while the owner uses $0D.
13:F1D1   8  16   LDA $18
13:F1D3   8  16   STA $0018,X       ; Copy owner byte $18.
13:F1D6   8  16   LDA $16
13:F1D8   8  16   INC A
13:F1D9   8  16   STA $0016,X       ; Copy owner $16 plus one.
13:F1DC   8  16   LDA $11
13:F1DE   8  16   ORA $38
13:F1E0   8  16   CLC
13:F1E1   8  16   ADC #$02
13:F1E3   8  16   STA $0011,X       ; Set child attributes to (owner $11 OR owner $38) plus two.
13:F1E6   8  16   REP #$20          ; Widen A for coordinate and address words.
13:F1E8  16  16   LDA $05
13:F1EA  16  16   STA $0005,X       ; Copy integer X, leaving the fractional byte outside this write.
13:F1ED  16  16   LDA $08
13:F1EF  16  16   STA $0008,X       ; Copy integer Y in the same way.
13:F1F2  16  16   TDC               ; Transfer the owner direct-page register to A.
13:F1F3  16  16   STA $003E,X       ; Write the owner address at child +$3E.
13:F1F6  16  16   SEP #$20          ; Restore byte A while retaining the slot index width.
13:F1F8   8  16   RTS
```

### 13:F1F9

Attempt the landing effect independently of the projectile pair.

```asm
; Source    M   X   Instruction       Interpretation
13:F1F9   8   8   REP #$10          ; Use word slot indexes.
13:F1FB   8  16   JSL $02D859       ; Search the effect pool.
13:F1FF   8  16   BNE $13:F207      ; On failure skip both initialization and the form store.
13:F201   8  16   JSR $F20A         ; Initialize the selected effect slot.
13:F204   8  16   STZ $000B,X       ; Choose effect form zero.
13:F207   8  16   SEP #$10          ; Restore 8-bit indexes on either result.
13:F209   8   8   RTS
```

### 13:F20A

Initialize the effect with a different owner-pointer layout.

```asm
; Source    M   X   Instruction       Interpretation
13:F20A   8  16   REP #$10
13:F20C   8  16   LDA #$01
13:F20E   8  16   STA $0000,X       ; Activate the effect slot.
13:F211   8  16   LDA #$0D
13:F213   8  16   STA $000A,X       ; Assign effect ID $0D.
13:F216   8  16   LDA $11
13:F218   8  16   ORA $38
13:F21A   8  16   CLC
13:F21B   8  16   ADC #$02
13:F21D   8  16   STA $0011,X       ; Use the same attribute arithmetic as the projectile constructor.
13:F220   8  16   LDA $16
13:F222   8  16   INC A
13:F223   8  16   STA $0016,X       ; Store owner byte $16 plus one.
13:F226   8  16   REP #$20          ; Use word A for integer X, Y and the owner reference.
13:F228  16  16   LDA $05
13:F22A  16  16   STA $0005,X       ; Copy integer X.
13:F22D  16  16   LDA $08
13:F22F  16  16   STA $0008,X       ; Copy integer Y.
13:F232  16  16   TDC               ; Read the direct-page base of the actor.
13:F233  16  16   STA $001E,X       ; The effect keeps its owner address at +$1E, unlike the projectile at +$3E.
13:F236  16  16   SEP #$20          ; Return byte A and word indexes to the effect wrapper.
13:F238   8  16   RTS
```

### 02:D8DE

Resolve projectile slot pressure for charge children.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Use word A and word indexes for the header scan.
02:D8E0  16  16   LDX #$1318        ; Start at absolute $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; The complete word at slot +$00 must be zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40 bytes per occupied slot.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop at exclusive $1518. Exactly eight candidate bases are visited on failure.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return byte one with Z clear and X still wide.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return the first available projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; The taken branch arrives with word A and X. Restore byte A.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed receiver $03, replaced by $16 at $13:F1CE.
02:D8FF   8  16   SEP #$22          ; Force Z set with SEP. The caller tests Z even though A contains $03.
02:D901   8  16   RTL
```

### 02:E13F

Select the dash facing using integer positions.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP               ; Save caller widths and flags.
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD         ; Load the player X word.
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Compute player X minus owner X.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; Branch using the sign of the word subtraction after restoring byte A. A zero difference also goes right.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; Clear facing bit 6 when X is to the left.
02:E150   8   8   BRA $02:E156      ; Join the state restoration.
```

### 02:E152

Complete the facing test.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set facing bit 6 for a nonnegative difference.
02:E156   8   8   PLP               ; Restore the saved status before the long return.
```

### 02:E157

Return from the facing helper.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; Resume the charge caller with its original widths.
```

## Sources

- `docs/bosses/review/X3-VoltCatfish.md`
- `docs/bosses/review/volt-catfish/Timing.md`
- `docs/bosses/review/volt-catfish/Terrain.md`
- `docs/bosses/review/volt-catfish/Projectile.md`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`

## Open questions

- No original-game trace was run. Interruptions from damage, death or a room transition can shorten the uninterrupted schedule.
- Terrain, animation advancement and effect lifetimes are outside this path. Calls identify requests only. The meaning of each packed attribute bit and the origin of the horizontal acceleration byte remain open.
- The projectile scan proves candidate order and occupancy checks. Actual slot pressure, slot clearing, any stale fractional position bytes and child lifetimes require separate evidence.
