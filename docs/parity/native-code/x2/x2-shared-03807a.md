# X2 — Rabbit Ride Armor active loop, hit response and delayed bounds

Entry `$03:807A` at file offset `$01807A` in the unheadered image. Phase two at $03:8070 admits the singleton through the outer camera test. D=$0CC8, DBR=$06, decimal clear and eight-bit A and indices. The sign of +$27 signals a fresh hit. Exactly $80 starts destruction while the other negative values leave a surviving HP magnitude. Input recognizers run before the fourteen-entry action table at $03:810C already catalogued with weapon $19. The return at $03:80E3 applies knockback, resolves terrain, mirrors the rider and decides whether to submit. The late path at $03:8106 runs even when +$3E has disabled the action. The phase wrapper clears the sign of +$27 only after the bounds pass.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rabbit at $0CC8 | $01 | 2 | Outer phase and action reset as a single word at the lower edge. | `03:8981` |
| Rabbit at $0CC8 | $05 | 2 | Vehicle integer X, mirrored before camera limits. | `03:8890`, `03:8941`, `03:8953`, `03:8967` |
| Rabbit at $0CC8 | $08 | 2 | Integer Y, also used when empty. | `03:8895`, `03:8973` |
| Rabbit at $0CC8 | $10 | 1 | Bits 0, 1, 2, 6 and 7 select pending exit, hurt, suppression, mounting and imminent destruction. | `03:808C`, `03:80A3`, `03:80C0`, `03:80EA`, `03:80F7`, `03:8A7E` |
| Rabbit at $0CC8 | $11 | 1 | Current display attribute based on $7F:8325 and facing. | `03:8080`, `03:80AB` |
| Rabbit at $0CC8 | $1A | 6 | Signed X and Y velocity words, then gravity and horizontal acceleration bytes. | `03:8A3E`, `03:8A42`, `03:8A46`, `03:8A4F`, `03:8A51`, `03:8A56`, `03:8A86`, `03:8A8A` |
| Rabbit at $0CC8 | $26 | 1 | Display and contact timer. Zero does not underflow. | `03:8094`, `03:80AD`, `03:80B1`, `03:80FD`, `03:898A` |
| Rabbit at $0CC8 | $27 | 1 | Low seven HP bits and a fresh-hit sign latch. | `03:8082`, `03:8086` |
| Rabbit at $0CC8 | $2B | 1 | Bit two is the most recently available support flag. | `03:8A8E` |
| Rabbit at $0CC8 | $30 | 1 | Vehicle collision inhibit. The mounted expiry path clears it. | `03:80BE` |
| Rabbit at $0CC8 | $32 | 1 | Current lethal countdown interval. | `03:8092` |
| Rabbit at $0CC8 | $33 | 1 | Facing, including the attacker side installed by the damage writer. | `03:807E`, `03:889C`, `03:8A5D` |
| Rabbit at $0CC8 | $3F | 1 | Signed kick high byte loaded by a word at +$3E. | `03:8A4A`, `03:8A4C` |
| Rabbit at $0CC8 | $40 | 1 | Independent knockback callback offset. | `03:80A7`, `03:8A2D`, `03:8A3A`, `03:8A80` |
| Rabbit at $0CC8 | $41 | 6 | Saved horizontal, vertical and acceleration words. | `03:8A40`, `03:8A44`, `03:8A48`, `03:8A84`, `03:8A88` |
| Rabbit at $0CC8 | $47 | 1 | Lethal reload seed. | `03:8090` |
| Low WRAM | $09DD | 2 | Rider integer X. | `03:8892` |
| Low WRAM | $09E0 | 2 | Rider integer Y. | `03:8897` |
| Low WRAM | $09E6 | 1 | Rider display enabled for even countdown values. | `03:80BB`, `03:8990`, `03:8996` |
| Low WRAM | $0A41 | 1 | Rider direction. | `03:889E` |
| Low WRAM | $1E66 | 4 | Left and right camera references. | `03:8937`, `03:894C`, `03:895B`, `03:8960` |
| Low WRAM | $1E6C | 2 | Lower camera reference. | `03:8969` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:8A32` | `5C 8A` | `03` | `03:8A5C` | `03:8A2F` | Idle return. |
| `03:8A34` | `38 8A` | `03` | `03:8A38` | `03:8A2F` | Capture the old motion and apply the pending impulse. |
| `03:8A36` | `5D 8A` | `03` | `03:8A5D` | `03:8A2F` | Integrate toward recovery. |
| `03:8099` | `D1 8B` | `03` | `03:8BD1` | `03:8098` | Request the shared small effect with argument $13. |
| `03:809E` | `49 85 00` | encoded | `00:8549` | `03:809D` | Send command $0D through the ordinary queue. |
| `03:80CF` | `38 88` | `03` | `03:8838` | `03:80CE` | Select action $16 and clear the substate. |
| `03:80D2` | `A2 88` | `03` | `03:88A2` | `03:80D1` | Sample the two horizontal edge bits and their double-tap history. |
| `03:80D5` | `02 89` | `03` | `03:8902` | `03:80D4` | Sample the separate low-byte dash edge. |
| `03:80D8` | `98 8C` | `03` | `03:8C98` | `03:80D7` | Update the held attack counter before the existing $03:80DA gate. |
| `03:80E4` | `2D 8A` | `03` | `03:8A2D` | `03:80E3` | Run the knockback submachine even on its first setup visit. |
| `03:80E7` | `5E CD 08` | encoded | `08:CD5E` | `03:80E6` | Refresh contact against actual foreground geometry. |
| `03:80EF` | `8E 88` | `03` | `03:888E` | `03:80EE` | Project integer position and facing to the player. |
| `03:80F2` | `86 89` | `03` | `03:8986` | `03:80F1` | Apply this visit’s countdown parity to the player. |
| `03:80F5` | `9A 89` | `03` | `03:899A` | `03:80F4` | Advance the independent terminal flash timer. |
| `03:8103` | `34 D8 00` | encoded | `00:D834` | `03:8102` | Try the shared display submission on even values including zero. |
| `03:8107` | `B3 89` | `03` | `03:89B3` | `03:8106` | An expiring flash can start the ejection on this same visit. |
| `03:810A` | `31 89` | `03` | `03:8931` | `03:8109` | Tail into bounds, returning through $03:801B before the outer RTL. |
| `03:8A62` | `3A D9 00` | encoded | `00:D93A` | `03:8A61` | Add horizontal acceleration, subtract gravity and integrate. |
| `03:8A68` | `19 D9 00` | encoded | `00:D919` | `03:8A67` | Subtract horizontal acceleration, subtract gravity and integrate. |
| `03:8A99` | `66 8C` | `03` | `03:8C66` | `03:8A98` | Request ground dust with the existing quota and frame checks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:807A

Active entry and sign-latched hit.

```asm
; Source    M   X   Instruction       Interpretation
03:807A   8   8   LDA $7F8325       ; Rebuild the current draw attribute from the long WRAM base and facing.
03:807E   8   8   ORA $33
03:8080   8   8   STA $11
03:8082   8   8   LDA $27
03:8084   8   8   BPL $03:80AD      ; No sign bit skips both effects and the knockback request.
03:8086   8   8   CMP #$80
03:8088   8   8   BNE $03:8096      ; A nonzero surviving HP magnitude skips only this terminal setup.
03:808A   8   8   LDA #$80
03:808C   8   8   TSB $10           ; Set bit seven on lethal contact, keeping the rider bit.
03:808E   8   8   LDA #$1E
03:8090   8   8   STA $47           ; Initialize the shrinking reload and current interval to thirty.
03:8092   8   8   STA $32
03:8094   8   8   STZ $26           ; Lethal contact cancels the ordinary blink immediately.
03:8096   8   8   LDA #$13
03:8098   8   8   JSR $8BD1         ; Request the shared small effect with argument $13.
03:809B   8   8   LDA #$0D
03:809D   8   8   JSL $008549       ; Send command $0D through the ordinary queue.
03:80A1   8   8   LDA #$02
03:80A3   8   8   TSB $10           ; Bit one inhibits selected input and movement paths.
03:80A5   8   8   LDA #$02
03:80A7   8   8   STA $40           ; Knockback will enter its setup callback after this action.
03:80A9   8   8   LDA #$0E
03:80AB   8   8   TRB $11           ; Clear the three palette bits for this visit.
```

### 03:80AD

Countdown before input and action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:80AD   8   8   LDA $26
03:80AF   8   8   BEQ $03:80C0      ; A zero timer stays idle.
03:80B1   8   8   DEC $26
03:80B3   8   8   BNE $03:80C0      ; Only the 1 to 0 transition can reset the latch.
03:80B5   8   8   BIT $10
03:80B7   8   8   BVC $03:80C0      ; V clear means the player is no longer mounted.
03:80B9   8   8   LDA #$01
03:80BB   8   8   STA $09E6         ; Restore the player display byte.
03:80BE   8   8   STZ $30           ; Reopen the source to later contacts.
03:80C0   8   8   LDA $10
03:80C2   8   8   AND #$41
03:80C4   8   8   CMP #$41          ; A pending bit-zero request together with mount bit six forces exit.
03:80C6   8   8   BNE $03:80D1
03:80C8   8   8   LDA #$01
03:80CA   8   8   TRB $10           ; Consume just bit zero.
03:80CC   8   8   LDA #$16
03:80CE   8   8   JSR $8838         ; Select action $16 and clear the substate.
03:80D1   8   8   JSR $88A2         ; Sample the two horizontal edge bits and their double-tap history.
03:80D4   8   8   JSR $8902         ; Sample the separate low-byte dash edge.
03:80D7   8   8   JSR $8C98         ; Update the held attack counter before the existing $03:80DA gate.
```

### 03:80E3

Order after a normal action callback.

```asm
; Source    M   X   Instruction       Interpretation
03:80E3   8   8   JSR $8A2D         ; Run the knockback submachine even on its first setup visit.
03:80E6   8   8   JSL $08CD5E       ; Refresh contact against actual foreground geometry.
03:80EA   8   8   BIT $10
03:80EC   8   8   BVC $03:80F1      ; Memory BIT exposes the current mount state through V.
03:80EE   8   8   JSR $888E         ; Project integer position and facing to the player.
03:80F1   8   8   JSR $8986         ; Apply this visit’s countdown parity to the player.
03:80F4   8   8   JSR $899A         ; Advance the independent terminal flash timer.
03:80F7   8   8   LDA $10
03:80F9   8   8   BIT #$04
03:80FB   8   8   BNE $03:8106      ; An existing bit-two suppression skips submission.
03:80FD   8   8   LDA $26
03:80FF   8   8   LSR A             ; C receives bit zero of the remaining ordinary timer.
03:8100   8   8   BCS $03:8106
03:8102   8   8   JSL $00D834       ; Try the shared display submission on even values including zero.
```

### 03:8106

Shared late tail, including terminal states.

```asm
; Source    M   X   Instruction       Interpretation
03:8106   8   8   JSR $89B3         ; An expiring flash can start the ejection on this same visit.
03:8109   8   8   JMP $8931         ; Tail into bounds, returning through $03:801B before the outer RTL.
```

### 03:888E

Mounted rider projection.

```asm
; Source    M   X   Instruction       Interpretation
03:888E   8   8   REP #$20          ; Widen A for the two integer coordinates only.
03:8890  16   8   LDA $05
03:8892  16   8   STA $09DD         ; Leave the player X fraction at $09DC intact.
03:8895  16   8   LDA $08
03:8897  16   8   STA $09E0         ; Leave the player Y fraction at $09DF intact.
03:889A  16   8   SEP #$20
03:889C   8   8   LDA $33
03:889E   8   8   STA $0A41         ; Copy the source facing byte without applying an animation flip.
03:88A1   8   8   RTS
```

### 03:8931

Horizontal limits when mounted, then the unconditional vertical check.

```asm
; Source    M   X   Instruction       Interpretation
03:8931   8   8   REP #$20
03:8933  16   8   BIT $0F           ; Word BIT at +$0F puts +$10 bit six into V.
03:8935  16   8   BVC $03:8969      ; Even an empty armor is tested against the lower boundary.
03:8937  16   8   LDA $1E68
03:893A  16   8   CLC
03:893B  16   8   ADC #$0100        ; Build the right edge from the camera reference plus 256.
03:893E  16   8   STA $0000
03:8941  16   8   LDA $05
03:8943  16   8   CLC
03:8944  16   8   ADC #$0010
03:8947  16   8   CMP $0000
03:894A  16   8   BMI $03:8955      ; Test N after comparing X+16 to the right edge.
03:894C  16   8   LDA $1E68
03:894F  16   8   CLC
03:8950  16   8   ADC #$00F0
03:8953  16   8   STA $05           ; Store right reference plus 240 even for equality.
03:8955  16   8   LDA $05
03:8957  16   8   SEC
03:8958  16   8   SBC #$0010
03:895B  16   8   CMP $1E66
03:895E  16   8   BPL $03:8969      ; Test N again on X−16 compared to the left reference.
03:8960  16   8   LDA $1E66
03:8963  16   8   CLC
03:8964  16   8   ADC #$0010
03:8967  16   8   STA $05           ; The left floor is reference plus sixteen. X fraction stays unchanged.
03:8969  16   8   LDA $1E6C
03:896C  16   8   CLC
03:896D  16   8   ADC #$00E0        ; Lower reference plus 224.
03:8970  16   8   STA $0000
03:8973  16   8   LDA $08
03:8975  16   8   CLC
03:8976  16   8   ADC #$FFE0        ; The tested coordinate is Y−32.
03:8979  16   8   CMP $0000
03:897C  16   8   BMI $03:8983      ; Negative word difference survives, including one below equality.
03:897E  16   8   LDA #$0004
03:8981  16   8   STA $01           ; Word write changes phase to four and clears the action byte.
03:8983  16   8   SEP #$20          ; Restore byte A without widening either index.
03:8985   8   8   RTS
```

### 03:8986

Blink uses the already decremented display counter.

```asm
; Source    M   X   Instruction       Interpretation
03:8986   8   8   BIT $10
03:8988   8   8   BVC $03:8999      ; Leave player state alone when empty.
03:898A   8   8   LDA $26
03:898C   8   8   BEQ $03:8999      ; At zero the earlier expiry path owns the final value.
03:898E   8   8   LDX #$01
03:8990   8   8   STX $09E6         ; Start visible.
03:8993   8   8   LSR A
03:8994   8   8   BCC $03:8999      ; Even counts preserve the first store.
03:8996   8   8   STZ $09E6         ; Odd counts clear it again.
03:8999   8   8   RTS
```

### 03:8A2D

Byte selector for the independent knockback callback.

```asm
; Source    M   X   Instruction       Interpretation
03:8A2D   8   8   LDX $40           ; Values 0, 2 and 4 are byte offsets, with no scaling.
03:8A2F   8   8   JMP ($8A32,X)     ; The table is in program bank $03.
```

### 03:8A38

Consume the request and prepare the impulse without movement.

```asm
; Source    M   X   Instruction       Interpretation
03:8A38   8   8   LDA #$04
03:8A3A   8   8   STA $40           ; Next dispatch enters integration.
03:8A3C   8   8   REP #$20
03:8A3E  16   8   LDA $1A
03:8A40  16   8   STA $41           ; Save horizontal velocity.
03:8A42  16   8   LDA $1C
03:8A44  16   8   STA $43           ; Also save the vertical word even though recovery below does not reload it.
03:8A46  16   8   LDA $1E
03:8A48  16   8   STA $45           ; Preserve both acceleration bytes.
03:8A4A  16   8   LDA $3E
03:8A4C  16   8   AND #$FF00        ; Discard +$3E and retain the signed byte +$3F as the high part of X velocity.
03:8A4F  16   8   STA $1A
03:8A51  16   8   STZ $1C           ; Zero vertical velocity for the new impulse.
03:8A53  16   8   LDA #$4040
03:8A56  16   8   STA $1E           ; Use magnitude $40 for both accelerations.
03:8A58  16   8   SEP #$20
03:8A5A   8   8   STZ $31           ; Reset the grounded dust quota.
```

### 03:8A5C

Idle return also shared by setup.

```asm
; Source    M   X   Instruction       Interpretation
03:8A5C   8   8   RTS               ; No motion in this callback.
```

### 03:8A5D

Negative impulse recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:8A5D   8   8   BIT $33
03:8A5F   8   8   BVC $03:8A67      ; V is set for an attacker at the same X or to the right.
03:8A61   8   8   JSL $00D93A       ; Add horizontal acceleration, subtract gravity and integrate.
03:8A65   8   8   BRA $03:8A6B      ; Both signs test the remaining speed.
```

### 03:8A67

Positive impulse recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:8A67   8   8   JSL $00D919       ; Subtract horizontal acceleration, subtract gravity and integrate.
```

### 03:8A6B

Absolute threshold, restoration and optional ground effect.

```asm
; Source    M   X   Instruction       Interpretation
03:8A6B   8   8   REP #$20
03:8A6D  16   8   LDA $1A
03:8A6F  16   8   BPL $03:8A75      ; Use the absolute horizontal speed after acceleration.
03:8A71  16   8   EOR #$FFFF
03:8A74  16   8   INC A
03:8A75  16   8   CMP #$0040
03:8A78  16   8   SEP #$20
03:8A7A   8   8   BCS $03:8A8E      ; Magnitude $40 still counts as active.
03:8A7C   8   8   LDA #$02
03:8A7E   8   8   TRB $10           ; Clear hurt bit one and the local callback selector.
03:8A80   8   8   STZ $40
03:8A82   8   8   REP #$20
03:8A84  16   8   LDA $41
03:8A86  16   8   STA $1A           ; Recover saved X velocity.
03:8A88  16   8   LDA $45
03:8A8A  16   8   STA $1E           ; Recover both acceleration bytes while leaving vertical velocity live.
03:8A8C  16   8   SEP #$20
03:8A8E   8   8   LDA $2B
03:8A90   8   8   BIT #$04
03:8A92   8   8   BEQ $03:8A9B      ; This contact still precedes the new $08:CD5E sample.
03:8A94   8   8   STZ $1C           ; Zero both bytes of vertical velocity on support.
03:8A96   8   8   STZ $1D
03:8A98   8   8   JSR $8C66         ; Request ground dust with the existing quota and frame checks.
03:8A9B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-shared-038ab1.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-23.md`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `docs/parity/native-code/x2/x2-shared-02a0b1.md`
- `tools/parity/test_x2_bank03_rabbit.py`

## Open questions

- After boarding, run $08:9428 once for a phase-two player. It accepts $AC as action $2C and writes $0A62=$80. With an attack at armor X+1, Y−8, shape $B5DA and damage 2, $08:D752 selects $0CC8 and $08:DA28 writes $1E|$80 for 32 HP. Visit one takes the latch from 121 to 120 and saves the velocities. Visit nine completes the eight movement steps with a net X displacement of −7. An attack from X−1 displaces +7. At one surviving HP the next hit can enter only on visit 121 or later. These attack records are controlled inputs.
- RideroidG.ArmorOnly uses the generic controller. The mounted enemy path tests its own health and behavior, while these traces concern an independent player vehicle with 32 starting HP. Compare relative visits and contact acceptance separately from the engine visibility property. No raster or frame scheduler equivalence is asserted.
- Both the Ride Chaser at $02:A0B1 and Rabbit mirror integer coordinates before the X limits. Rabbit gates the limits on mounting and uses the already decremented countdown for both blink and submission. At synthetic bounds 96 and 320 the rider still receives X=111 or 561 while the source becomes 112 or 560. With bottom reference 512, Y=767 survives and 768 writes phase 4 and action 0 together.
