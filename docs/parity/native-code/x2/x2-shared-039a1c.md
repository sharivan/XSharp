# X2 — Rideroid G walk priorities and simultaneous shot and wall

Entry `$03:9A1C` at file offset `$019A1C` in the unheadered image. X2 USA type 3 ID $2F with D at the pilot, DBR=$06, M8, X8 and binary arithmetic. Action $0A moves first on solid ground. Post-step distance at least 112 selects Dash. Next, a player at least 24 pixels higher forces Jump. An opposing weapon pulse can then select Jump before the wall test, preserving eligibility for a random reversal. The wall forces Jump only after the pulse test fails. Distance below 53 selects Punch last. This order determines both movement and consumption of the shared random sequence.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $2F | $05 | 2 | Integer X, sampled after the step for range. | `03:9D24` |
| Type 3 ID $2F | $08 | 2 | Integer Y, positive downward. | `03:9D34` |
| Type 3 ID $2F | $10 | 1 | Bit 7 prevents a random reversal on Jump entry. | `03:9A5A`, `03:9D59` |
| Type 3 ID $2F | $1A | 2 | Signed horizontal Q8 velocity. | `03:9D16` |
| Type 3 ID $2F | $1C | 2 | Upward velocity cleared on losing ground. | `03:9A2E`, `03:9A30` |
| Type 3 ID $2F | $2B | 1 | Ground and side contacts. | `03:9A28`, `03:9A52` |
| Type 3 ID $2F | $33 | 1 | Pilot facing read through the high byte of a word BIT and compared as a byte. | `03:9D0F`, `03:9D4D` |
| Low WRAM | $0000 | 2 | Temporary unsigned range threshold. | `03:9D1D`, `03:9D2C` |
| Low WRAM | $09DD | 2 | Player X. | `03:9D20` |
| Low WRAM | $09E0 | 2 | Player Y. | `03:9D37` |
| Low WRAM | $09E9 | 1 | Player facing bit 6. | `03:9D48` |
| Low WRAM | $1F1E | 1 | Player weapon allocation pulse. | `03:9D43` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:98C9` | `1C 9A` | `03` | `03:9A1C` | `03:984D` | Action $0A at $03:9A1C. |
| `03:9A25` | `90 C6 08` | encoded | `08:C690` | `03:9A24` | Install pose one. |
| `03:9A35` | `2E 9E` | `03` | `03:9E2E` | `03:9A34` | Select Fall. |
| `03:9A38` | `07 9D` | `03` | `03:9D07` | `03:9A37` | Set facing and signed velocity. |
| `03:9A3B` | `E3 D9 00` | encoded | `00:D9E3` | `03:9A3A` | Integrate horizontal motion now. |
| `03:9A44` | `1B 9D` | `03` | `03:9D1B` | `03:9A43` | Test absolute integer distance after movement against 112. |
| `03:9A4B` | `2E 9E` | `03` | `03:9E2E` | `03:9A4A` | Select Dash on equality or greater. |
| `03:9A4E` | `32 9D` | `03` | `03:9D32` | `03:9A4D` | Carry set requests Jump. Height sets the forced bit, a shot alone does not. |
| `03:9A5F` | `2E 9E` | `03` | `03:9E2E` | `03:9A5E` | Select Jump and reset its entry latch. |
| `03:9A67` | `1B 9D` | `03` | `03:9D1B` | `03:9A66` | Test against 53. |
| `03:9A6E` | `2E 9E` | `03` | `03:9E2E` | `03:9A6D` | Select Punch strictly below 53. |
| `03:9A71` | `73 C6 08` | encoded | `08:C673` | `03:9A70` | Tick the walk pose. |
| `03:9A7E` | `1E 85 00` | encoded | `00:851E` | `03:9A7D` | Queue command $31 plus nonzero marker. |
| `03:9D08` | `F5 9C` | `03` | `03:9CF5` | `03:9D07` | The existing facing helper sets +$33=$40 when player X is at least actor X, otherwise zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:984B

Existing active pilot dispatch anchoring the action words.

```asm
; Source    M   X   Instruction       Interpretation
03:984B   8   8   LDX $02           ; Read the even action offset.
03:984D   8   8   JSR ($98BF,X)     ; Call its bank $03 handler. Body submission follows at $03:9850 even if the handler just selected another action.
```

### 03:9A1C

Walk starts its pose, then handles missing ground.

```asm
; Source    M   X   Instruction       Interpretation
03:9A1C   8   8   LDX $03
03:9A1E   8   8   BNE $03:9A28
03:9A20   8   8   INC $03           ; Latch first entry.
03:9A22   8   8   LDA #$01
03:9A24   8   8   JSL $08C690       ; Install pose one.
03:9A28   8   8   LDA $2B
03:9A2A   8   8   BIT #$04          ; Ground bit from the prior terrain pass.
03:9A2C   8   8   BNE $03:9A37
03:9A2E   8   8   STZ $1C           ; Clear both upward speed bytes on a drop.
03:9A30   8   8   STZ $1D
03:9A32   8   8   LDA #$16
03:9A34   8   8   JMP $9E2E         ; Select Fall.
```

### 03:9A37

Grounded step and far threshold.

```asm
; Source    M   X   Instruction       Interpretation
03:9A37   8   8   JSR $9D07         ; Set facing and signed velocity.
03:9A3A   8   8   JSL $00D9E3       ; Integrate horizontal motion now.
03:9A3E   8   8   LDA #$00
03:9A40   8   8   XBA               ; Clear B for a word argument passed through A8.
03:9A41   8   8   LDA #$70
03:9A43   8   8   JSR $9D1B         ; Test absolute integer distance after movement against 112.
03:9A46   8   8   BCC $03:9A4D
03:9A48   8   8   LDA #$10
03:9A4A   8   8   JMP $9E2E         ; Select Dash on equality or greater.
```

### 03:9A4D

Height and shot win before checking side contact.

```asm
; Source    M   X   Instruction       Interpretation
03:9A4D   8   8   JSR $9D32         ; Carry set requests Jump. Height sets the forced bit, a shot alone does not.
03:9A50   8   8   BCS $03:9A5C      ; Skip wall handling for either successful gate.
03:9A52   8   8   LDA $2B
03:9A54   8   8   BIT #$03          ; Test both side bits.
03:9A56   8   8   BEQ $03:9A61
03:9A58   8   8   LDA #$80
03:9A5A   8   8   TSB $10           ; A wall sets the forced bit only on this late path.
03:9A5C   8   8   LDA #$0C
03:9A5E   8   8   JMP $9E2E         ; Select Jump and reset its entry latch.
```

### 03:9A61

Close range is the last transition.

```asm
; Source    M   X   Instruction       Interpretation
03:9A61   8   8   LDA #$00
03:9A63   8   8   XBA               ; Clear B again.
03:9A64   8   8   LDA #$35
03:9A66   8   8   JSR $9D1B         ; Test against 53.
03:9A69   8   8   BCS $03:9A70
03:9A6B   8   8   LDA #$08
03:9A6D   8   8   JMP $9E2E         ; Select Punch strictly below 53.
```

### 03:9A70

Only sustained walking updates this script.

```asm
; Source    M   X   Instruction       Interpretation
03:9A70   8   8   JSL $08C673       ; Tick the walk pose.
03:9A74   8   8   LDA $0F
03:9A76   8   8   AND #$03          ; Examine the new low marker pair.
03:9A78   8   8   BEQ $03:9A81
03:9A7A   8   8   CLC
03:9A7B   8   8   ADC #$31
03:9A7D   8   8   JSL $00851E       ; Queue command $31 plus nonzero marker.
03:9A81   8   8   RTS
```

### 03:9D07

Select a horizontal speed from the pre-step facing.

```asm
; Source    M   X   Instruction       Interpretation
03:9D07   8   8   JSR $9CF5         ; The existing facing helper sets +$33=$40 when player X is at least actor X, otherwise zero.
03:9D0A   8   8   REP #$20
03:9D0C  16   8   LDA #$0178
03:9D0F  16   8   BIT $32           ; BIT in word mode copies bit 6 of +$33 to V.
03:9D11  16   8   BVS $03:9D16
03:9D13  16   8   LDA #$FE88        ; Left speed is −376 in Q8.
03:9D16  16   8   STA $1A           ; Store either sign for the step and later Jump.
03:9D18  16   8   SEP #$20
03:9D1A   8   8   RTS
```

### 03:9D1B

Compare absolute integer distance with B:A.

```asm
; Source    M   X   Instruction       Interpretation
03:9D1B   8   8   REP #$20
03:9D1D  16   8   STA $0000         ; Save threshold in low WRAM, independent of D.
03:9D20  16   8   LDA $09DD
03:9D23  16   8   SEC
03:9D24  16   8   SBC $05           ; Subtract actor X, modulo 65536.
03:9D26  16   8   BPL $03:9D2C
03:9D28  16   8   EOR #$FFFF        ; Negate a negative difference in two steps.
03:9D2B  16   8   INC A
03:9D2C  16   8   CMP $0000         ; Carry set for equality or greater. SEP keeps carry.
03:9D2F  16   8   SEP #$20
03:9D31   8   8   RTS
```

### 03:9D32

Height, pulse and opposite facing in priority order.

```asm
; Source    M   X   Instruction       Interpretation
03:9D32   8   8   REP #$20
03:9D34  16   8   LDA $08
03:9D36  16   8   SEC
03:9D37  16   8   SBC $09E0         ; Compute actor Y minus player Y.
03:9D3A  16   8   BCC $03:9D41      ; Unsigned borrow bypasses the height threshold.
03:9D3C  16   8   CMP #$0018
03:9D3F  16   8   BCS $03:9D55      ; At least 24 higher takes the forced route with carry set.
03:9D41  16   8   SEP #$20
03:9D43   8   8   LDA $1F1E         ; A nonzero weapon pulse qualifies for the facing test.
03:9D46   8   8   BEQ $03:9D53
03:9D48   8   8   LDA $09E9
03:9D4B   8   8   AND #$40
03:9D4D   8   8   CMP $33           ; Compare player facing with the pilot direction selected before movement.
03:9D4F   8   8   BEQ $03:9D53
03:9D51   8   8   SEC               ; Opposite facing sets carry and leaves +$10 untouched.
03:9D52   8   8   RTS
```

### 03:9D53

No qualifying shot.

```asm
; Source    M   X   Instruction       Interpretation
03:9D53   8   8   CLC               ; Clear carry to permit the wall test.
03:9D54   8   8   RTS
```

### 03:9D55

Height forces a jump without an explicit SEC.

```asm
; Source    M   X   Instruction       Interpretation
03:9D55  16   8   SEP #$20          ; Restore A8 with comparison carry intact.
03:9D57   8   8   LDA #$80
03:9D59   8   8   TSB $10           ; Set bit 7, changing Z and preserving carry.
03:9D5B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-fa37-21.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-038634.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGAnimation.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `tools/parity/test_x2_bank03_rideroid.py`

## Open questions

- wall_jump_samples starts a mounted pilot at (100,100) in Pause facing right with a left-facing player at (178,Y). Only the second visit has the optional wall bit or $1F1E pulse. The Pause draw from $013E or $023B produces $0341 or $0641. A low byte of $41 masked by $3F and immediately decremented selects Walk. Visit two advances +376 Q8 before polling the conditions. Y=77, wall and pulse together select Jump without the forced flag. Visit three draws $094A or $1253 and moves by (−376,−1299) or (+376,−1299) Q8. Y=76 with both, or Y=77 with wall alone, suppresses that draw and preserves positive X.
- The controls sweep all 16 input combinations. Starting from X=500 at an integral boundary the first +376 Q8 step changes integer X by +1 while −376 changes it by −2. Initial player offsets +53 or −54 enter Punch and +113 or −114 enter Dash. One pixel closer to the middle band in each direction stays in Walk. A floor loss takes precedence over movement, and a pulse with matching facing fails the Jump gate.
- RideroidGMotion.Advance combines the three Jump conditions and sets forcedJump on any wall. It suppresses the draw on the simultaneous shot and wall case even at a height difference of 23. RideroidG.UpdateController derives incomingShot from the weapon list. The direct test fixes the native pulse and facing and leaves the frequency of simultaneous contacts in regular play open.
