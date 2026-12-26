# X2 — Overdrive Ostrich running threshold and shared braking steps

Entry `$08:EBFD` at file offset `$046BFD` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Steps 6 through 12 enter this path from the timer handlers at $08:EB87, and Run step 14 points here directly. The body tests the prior footfall marker, accelerates, moves, resolves foreground contacts and then compares post-motion integer X against the player. At 32 pixels past the target it restores the standing box, picks step 16 and sets acceleration magnitude 36 against the motion. Both Run and Hop enter the same brake and final pose. The speed sign changes before the final screen and script updates. Step 18 holds the resulting residual speed and position until a terminal marker returns to Decide.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Action returns to zero. | `08:EC96` |
| Type 3 ID $35 at D | +$03 | 1 | Step 16 brakes, step 18 holds the final pose. | `08:EC45`, `08:EC78`, `08:EC98` |
| Type 3 ID $35 at D | +$05 | 2 | Post-terrain integer position. | `08:EC22`, `08:EC35` |
| Type 3 ID $35 at D | +$0F | 1 | Prior animation end flag. | `08:EC92` |
| Type 3 ID $35 at D | +$11 | 1 | Bit 6 indicates facing right. | `08:EC00`, `08:EC1C`, `08:EC60` |
| Type 3 ID $35 at D | +$1A | 2 | Signed horizontal rate, tested by its high byte. | `08:EC68`, `08:EC72` |
| Type 3 ID $35 at D | +$1C | 2 | Upward rate, cleared on support. | `08:EC18`, `08:EC1A`, `08:EC8A`, `08:EC8C` |
| Type 3 ID $35 at D | +$1F | 1 | Braking magnitude in 1/256 pixel units. | `08:EC49` |
| Type 3 ID $35 at D | +$20 | 2 | Collision descriptor in bank $06. | `08:EC3F` |
| Type 3 ID $35 at D | +$2B | 1 | Terrain flags, bit 2 for support. | `08:EC12`, `08:EC84` |
| Low WRAM | $09DD | 2 | Current player X. | `08:EC25`, `08:EC31` |
| Low WRAM | $09D3 | 1 | Ring cursor, advanced by two per accepted command. | `08:EBFD`, `08:EC53`, `08:EC5D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EC3D` | `06 CF` | `06` | `06:CF06` | `08:EC3C` | Restore the bank $06 standing descriptor. |
| `08:EBFE` | `A1 F4` | `08` | `08:F4A1` | `08:EBFD` | Check the prior script marker, possibly enqueuing $70, and request dust on the four-visit cadence. |
| `08:EC05` | `3A D9 00` | encoded | `00:D93A` | `08:EC04` | Subtract gravity and add horizontal acceleration before moving. |
| `08:EC0B` | `19 D9 00` | encoded | `00:D919` | `08:EC0A` | Subtract gravity and horizontal acceleration before moving. |
| `08:EC0F` | `5E CD 08` | encoded | `08:CD5E` | `08:EC0E` | Resolve the active descriptor against the foreground. |
| `08:EC4E` | `90 C6 08` | encoded | `08:C690` | `08:EC4D` | Select script 19. |
| `08:EC54` | `1E 85 00` | encoded | `00:851E` | `08:EC53` | Queue $72 after movement, including on a prior footfall request. |
| `08:EC5A` | `C9 F6` | `08` | `08:F6C9` | `08:EC59` | Advance the script after all transition checks. |
| `08:EC5E` | `A1 F4` | `08` | `08:F4A1` | `08:EC5D` | Apply the footfall helper even during braking. |
| `08:EC65` | `3A D9 00` | encoded | `00:D93A` | `08:EC64` | Add the braking magnitude to the signed horizontal rate. |
| `08:EC6F` | `19 D9 00` | encoded | `00:D919` | `08:EC6E` | Subtract the braking magnitude from the signed horizontal rate. |
| `08:EC7D` | `90 C6 08` | encoded | `08:C690` | `08:EC7C` | Select script 20 before the terrain test. |
| `08:EC81` | `5E CD 08` | encoded | `08:CD5E` | `08:EC80` | Resolve the moved body even on the transition. |
| `08:EC8F` | `C9 F6` | `08` | `08:F6C9` | `08:EC8E` | Advance the active script. |
| `08:EC9D` | `90 C6 08` | encoded | `08:C690` | `08:EC9C` | Select idle script $0C. |
| `08:ECA1` | `C9 F6` | `08` | `08:F6C9` | `08:ECA0` | Advance even on the return to Decide. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:EBFD

Check the foot marker before horizontal integration

```asm
; Source    M   X   Instruction       Interpretation
08:EBFD   8   8   JSR $F4A1         ; Check the prior script marker, possibly enqueuing $70, and request dust on the four-visit cadence.
08:EC00   8   8   BIT $11           ; Byte BIT selects facing through V.
08:EC02   8   8   BVC $08:EC0A      ; V clear subtracts acceleration instead.
08:EC04   8   8   JSL $00D93A       ; Subtract gravity and add horizontal acceleration before moving.
08:EC08   8   8   BRA $08:EC0E      ; Join the terrain pass.
```

### 08:EC0A

Move left or join after right motion, then test the ground

```asm
; Source    M   X   Instruction       Interpretation
08:EC0A   8   8   JSL $00D919       ; Subtract gravity and horizontal acceleration before moving.
08:EC0E   8   8   JSL $08CD5E       ; Resolve the active descriptor against the foreground.
08:EC12   8   8   LDA $2B
08:EC14   8   8   AND #$04          ; Mask ground bit 2.
08:EC16   8   8   BEQ $08:EC1C      ; Off the floor, keep the integrated vertical rate.
08:EC18   8   8   STZ $1C           ; On support, clear both bytes of the rate.
08:EC1A   8   8   STZ $1D
08:EC1C   8   8   BIT $11
08:EC1E   8   8   BVC $08:EC2F      ; Use the opposite subtraction when facing left.
08:EC20   8   8   REP #$20
08:EC22  16   8   LDA $05
08:EC24  16   8   SEC
08:EC25  16   8   SBC $09DD         ; Compute body X minus player X in integer pixels.
08:EC28  16   8   CMP #$0020        ; Test whether the pass has reached 32.
08:EC2B  16   8   BMI $08:EC57      ; A negative difference skips braking with M16.
08:EC2D  16   8   BRA $08:EC3C      ; Equality starts braking.
```

### 08:EC2F

Leftward crossing and shared entry to braking

```asm
; Source    M   X   Instruction       Interpretation
08:EC2F   8   8   REP #$20
08:EC31  16   8   LDA $09DD
08:EC34  16   8   SEC
08:EC35  16   8   SBC $05           ; Compute player X minus body X.
08:EC37  16   8   CMP #$0020
08:EC3A  16   8   BMI $08:EC57      ; A pass smaller than 32 skips the transition.
08:EC3C  16   8   LDA #$CF06        ; Restore the standing shape in bank $06.
08:EC3F  16   8   STA $20
08:EC41  16   8   SEP #$20
08:EC43   8   8   LDA #$10
08:EC45   8   8   STA $03           ; Select the first brake step.
08:EC47   8   8   LDA #$24
08:EC49   8   8   STA $1F           ; Install the unsigned braking magnitude 36.
08:EC4B   8   8   LDA #$13
08:EC4D   8   8   JSL $08C690       ; Select script 19.
08:EC51   8   8   LDA #$72
08:EC53   8   8   JSL $00851E       ; Queue $72 after movement, including on a prior footfall request.
```

### 08:EC57

Finish the running visit

```asm
; Source    M   X   Instruction       Interpretation
08:EC57  16   8   SEP #$20          ; Normalize both A-width paths.
08:EC59   8   8   JSR $F6C9         ; Advance the script after all transition checks.
08:EC5C   8   8   RTS               ; Return to the live body.
```

### 08:EC5D

Step 16, leftward braking

```asm
; Source    M   X   Instruction       Interpretation
08:EC5D   8   8   JSR $F4A1         ; Apply the footfall helper even during braking.
08:EC60   8   8   BIT $11
08:EC62   8   8   BVS $08:EC6E      ; A right-facing actor uses the subtracting path.
08:EC64   8   8   JSL $00D93A       ; Add the braking magnitude to the signed horizontal rate.
08:EC68   8   8   LDA $1B
08:EC6A   8   8   BPL $08:EC76      ; Test the high byte after motion. Zero already qualifies.
08:EC6C   8   8   BRA $08:EC80      ; A negative rate keeps the brake pose.
```

### 08:EC6E

Step 16, rightward braking and terrain resolution

```asm
; Source    M   X   Instruction       Interpretation
08:EC6E   8   8   JSL $00D919       ; Subtract the braking magnitude from the signed horizontal rate.
08:EC72   8   8   LDA $1B
08:EC74   8   8   BPL $08:EC80      ; Zero still holds step 16 on the right.
08:EC76   8   8   LDA #$12
08:EC78   8   8   STA $03           ; Enter step 18 at the first qualifying sign.
08:EC7A   8   8   LDA #$14
08:EC7C   8   8   JSL $08C690       ; Select script 20 before the terrain test.
08:EC80   8   8   JSL $08CD5E       ; Resolve the moved body even on the transition.
08:EC84   8   8   LDA $2B
08:EC86   8   8   AND #$04
08:EC88   8   8   BEQ $08:EC8E      ; Without support retain the current upward rate.
08:EC8A   8   8   STZ $1C           ; Otherwise clear the two vertical bytes.
08:EC8C   8   8   STZ $1D
08:EC8E   8   8   JSR $F6C9         ; Advance the active script.
08:EC91   8   8   RTS               ; Return to the live receiver.
```

### 08:EC92

Step 18, hold until the prior animation ended

```asm
; Source    M   X   Instruction       Interpretation
08:EC92   8   8   LDA $0F           ; Test the previous flags before advancing.
08:EC94   8   8   BPL $08:ECA0      ; Nonnegative leaves action and step unchanged.
08:EC96   8   8   STZ $02           ; Clear action to Decide.
08:EC98   8   8   STZ $03           ; Clear step to zero.
08:EC9A   8   8   LDA #$0C
08:EC9C   8   8   JSL $08C690       ; Select idle script $0C.
08:ECA0   8   8   JSR $F6C9         ; Advance even on the return to Decide.
08:ECA3   8   8   RTS               ; The next visit makes a new choice.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_movement.py`

## Open questions

- Use stage 7 event 99 at (6184,908), camera (6056,812), HP 24 and a fixed player at Y=768 to avoid contact. Visit t0 enters step zero already facing the target. Each update starts at $00:D211. Child updates, player motion and changing foreground cells are outside this isolated control.
- At 96 pixels ahead, Run brakes on t84 right and t83 left, changes step on t107 and t106 and returns to Decide on t149 and t148 with residual rates −12 and +12. A directed braking probe at speed +36 reaches zero and stays in 16. At −36 it reaches zero and enters 18. Moving the same brake above the ground retains upward rate −64 on the next call instead of clearing it.
- With player X=6209 or 6158, the t61 post-motion integer X is 6241 or 6126. Exactly 32 pixels past the player, $08:F4A7 and $08:EC53 both write through $00:851E. Starting with cursor zero, the four bytes at $09A2 are $70,$0E,$72,$10 moving right and $70,$F1,$72,$F0 moving left. X=6210 or 6157 instead gives a 31-pixel crossing on t61 and separates the two commands onto t61 and t62. This comparison stops at CPU queue writes.
- The .NET 9 controller and OverdriveTerrain.Resolve reproduce the movement and braking visits. OverdriveOstrichControl.Charge changes the running posture on t43. The CPU has used $CF10 since t1. On the coincident marker and brake visits, Charge returns only $72 in Output.Sound and OverdriveOstrich.OnThink consumes that field once. Both one-pixel controls agree. Full host playback, player movement and contact response remain separate checks.
