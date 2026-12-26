# X2 — Overdrive Ostrich alternating hop and landing-before-brake order

Entry `$08:ECD7` at file offset `$046CD7` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Hop uses the same timed acceleration as Run through step 12 and enters this selector directly at step 14. The independent byte at +$36 selects launch, anticipation, ascent or descent. Each phase jumps to $08:ECDC for horizontal and vertical motion, terrain resolution, crossing and one animation advance. A pass of 32 pixels restores the standing descriptor even while the flight byte +$2F blocks braking. Landing uses the preceding terrain result, clears +$2F and permits a brake after one more move in the same visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$03 | 1 | Main action step. | `08:ED1B` |
| Type 3 ID $35 at D | +$05 | 2 | Integer X after movement. | `08:ECF4`, `08:ED07` |
| Type 3 ID $35 at D | +$0F | 1 | Terminal animation flag. | `08:ED69` |
| Type 3 ID $35 at D | +$11 | 1 | Horizontal facing bit 6. | `08:ECDC`, `08:ECEE` |
| Type 3 ID $35 at D | +$1C | 2 | Signed upward speed. | `08:ED21`, `08:ED23`, `08:ED44`, `08:ED9A`, `08:EDBA` |
| Type 3 ID $35 at D | +$1F | 1 | Brake acceleration magnitude. | `08:ED1F` |
| Type 3 ID $35 at D | +$20 | 2 | Current shape pointer in bank $06. | `08:ED11`, `08:ED8E`, `08:EDB8` |
| Type 3 ID $35 at D | +$2B | 1 | Previous support flag in bit 2. | `08:EDAB` |
| Type 3 ID $35 at D | +$2F | 1 | Flight state 1 then $FF. Zero permits braking. | `08:ED15`, `08:ED64`, `08:ED83`, `08:EDA2`, `08:EDB1` |
| Type 3 ID $35 at D | +$36 | 1 | Hop phase displacement 0, 2, 4 and 6. | `08:ECD7`, `08:ED60`, `08:ED87`, `08:EDA6`, `08:EDC0` |
| Type 3 ID $35 at D | +$37 | 1 | Hop count. Odd and even launches alternate. | `08:ED48`, `08:ED4A`, `08:ED6D` |
| Low WRAM | $09DD | 2 | Player X used at crossing. | `08:ECF7`, `08:ED03` |
| Low WRAM | $09D3 | 1 | CPU command cursor. | `08:ED2D`, `08:EDC4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:ED37` | `3F ED` | `08` | `08:ED3F` | `08:ECD9` | Launch within Hop. |
| `08:ED39` | `66 ED` | `08` | `08:ED66` | `08:ECD9` | Anticipation within Hop. |
| `08:ED3B` | `98 ED` | `08` | `08:ED98` | `08:ECD9` | Ascent within Hop. |
| `08:ED3D` | `AB ED` | `08` | `08:EDAB` | `08:ECD9` | Descent within Hop. |
| `08:ED0F` | `06 CF` | `06` | `06:CF06` | `08:ED0E` | Standing descriptor at the crossing. |
| `08:ED8C` | `1A CF` | `06` | `06:CF1A` | `08:ED8B` | Airborne descriptor. |
| `08:EDB6` | `06 CF` | `06` | `06:CF06` | `08:EDB5` | Standing descriptor upon landing. |
| `08:ECE1` | `3A D9 00` | encoded | `00:D93A` | `08:ECE0` | Subtract gravity and add the horizontal acceleration. |
| `08:ECE7` | `19 D9 00` | encoded | `00:D919` | `08:ECE6` | Subtract gravity and horizontal acceleration. |
| `08:ECEB` | `5E CD 08` | encoded | `08:CD5E` | `08:ECEA` | Resolve terrain for this visit before considering a brake. |
| `08:ED28` | `90 C6 08` | encoded | `08:C690` | `08:ED27` | Select script 19. |
| `08:ED2E` | `1E 85 00` | encoded | `00:851E` | `08:ED2D` | Queue $72 after the landing request when both occur. |
| `08:ED34` | `C9 F6` | `08` | `08:F6C9` | `08:ED33` | Advance the current script once. |
| `08:ED53` | `90 C6 08` | encoded | `08:C690` | `08:ED52` | Even hops use script 1. |
| `08:ED5B` | `90 C6 08` | encoded | `08:C690` | `08:ED5A` | Select the odd launch script. |
| `08:ED67` | `A1 F4` | `08` | `08:F4A1` | `08:ED66` | Test footfall and global dust phase before moving. |
| `08:ED76` | `90 C6 08` | encoded | `08:C690` | `08:ED75` | Select script 2 for an even hop. |
| `08:ED7E` | `90 C6 08` | encoded | `08:C690` | `08:ED7D` | Select script 4 on an odd hop. |
| `08:ED93` | `DC EC` | `08` | `08:ECDC` | `08:ED92` | Move in the new shape on this same visit. |
| `08:ED96` | `DC EC` | `08` | `08:ECDC` | `08:ED95` | Continue moving while the launch pose is active. |
| `08:EDA9` | `DC EC` | `08` | `08:ECDC` | `08:EDA8` | Integrate immediately on either path. |
| `08:EDC5` | `1E 85 00` | encoded | `00:851E` | `08:EDC4` | Queue $70 at the pre-motion X. |
| `08:EDC9` | `DC EC` | `08` | `08:ECDC` | `08:EDC8` | Move once more, subtracting gravity before the possible brake. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:ECD7

Local hop dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:ECD7   8   8   LDX $36           ; Use the independent even byte offset in +$36.
08:ECD9   8   8   JMP ($ED37,X)     ; Each target reaches the shared movement through a near jump.
```

### 08:ECDC

Hop integration when facing right

```asm
; Source    M   X   Instruction       Interpretation
08:ECDC   8   8   BIT $11           ; Byte BIT reads facing into V.
08:ECDE   8   8   BVC $08:ECE6      ; V clear goes left.
08:ECE0   8   8   JSL $00D93A       ; Subtract gravity and add the horizontal acceleration.
08:ECE4   8   8   BRA $08:ECEA      ; Join terrain resolution.
```

### 08:ECE6

Hop integration when facing left, terrain and rightward crossing

```asm
; Source    M   X   Instruction       Interpretation
08:ECE6   8   8   JSL $00D919       ; Subtract gravity and horizontal acceleration.
08:ECEA   8   8   JSL $08CD5E       ; Resolve terrain for this visit before considering a brake.
08:ECEE   8   8   BIT $11
08:ECF0   8   8   BVC $08:ED01      ; Use player X minus body X when facing left.
08:ECF2   8   8   REP #$20
08:ECF4  16   8   LDA $05
08:ECF6  16   8   SEC
08:ECF7  16   8   SBC $09DD         ; Compute the rightward distance past the player.
08:ECFA  16   8   CMP #$0020
08:ECFD  16   8   BMI $08:ED31      ; A pass smaller than 32 retains the current shape.
08:ECFF  16   8   BRA $08:ED0E      ; Otherwise restore the standing shape.
```

### 08:ED01

Check the leftward pass and delay braking while in flight

```asm
; Source    M   X   Instruction       Interpretation
08:ED01   8   8   REP #$20
08:ED03  16   8   LDA $09DD
08:ED06  16   8   SEC
08:ED07  16   8   SBC $05           ; Compute the leftward distance past the player.
08:ED09  16   8   CMP #$0020
08:ED0C  16   8   BMI $08:ED31      ; N set skips the transition.
08:ED0E  16   8   LDA #$CF06        ; Load the standing descriptor even during ascent or descent.
08:ED11  16   8   STA $20           ; Store it before checking the flight byte.
08:ED13  16   8   SEP #$20
08:ED15   8   8   LDA $2F
08:ED17   8   8   BNE $08:ED31      ; Both 1 and $FF defer braking.
08:ED19   8   8   LDA #$10
08:ED1B   8   8   STA $03           ; The grounded phase can enter the common brake step.
08:ED1D   8   8   LDA #$24
08:ED1F   8   8   STA $1F           ; Use unsigned magnitude 36.
08:ED21   8   8   STZ $1C           ; Clear both vertical bytes on the brake path only.
08:ED23   8   8   STZ $1D
08:ED25   8   8   LDA #$13
08:ED27   8   8   JSL $08C690       ; Select script 19.
08:ED2B   8   8   LDA #$72
08:ED2D   8   8   JSL $00851E       ; Queue $72 after the landing request when both occur.
```

### 08:ED31

Finish each hop turn

```asm
; Source    M   X   Instruction       Interpretation
08:ED31  16   8   SEP #$20          ; Restore M8 on the early word-width exit and both byte-width exits.
08:ED33   8   8   JSR $F6C9         ; Advance the current script once.
08:ED36   8   8   RTS               ; Return to the live receiver.
```

### 08:ED3F

Begin the next hop

```asm
; Source    M   X   Instruction       Interpretation
08:ED3F   8   8   REP #$20
08:ED41  16   8   LDA #$0500
08:ED44  16   8   STA $1C           ; Start upward rate $0500 before subtracting gravity.
08:ED46  16   8   SEP #$20
08:ED48   8   8   INC $37           ; Count launches before choosing the script.
08:ED4A   8   8   LDA $37
08:ED4C   8   8   AND #$01
08:ED4E   8   8   BNE $08:ED58      ; Odd hops use script 3.
08:ED50   8   8   LDA #$01
08:ED52   8   8   JSL $08C690       ; Even hops use script 1.
08:ED56   8   8   BRA $08:ED5E      ; Join the flight setup.
```

### 08:ED58

Odd start and anticipation

```asm
; Source    M   X   Instruction       Interpretation
08:ED58   8   8   LDA #$03
08:ED5A   8   8   JSL $08C690       ; Select the odd launch script.
08:ED5E   8   8   LDA #$02
08:ED60   8   8   STA $36           ; Enter local phase 2.
08:ED62   8   8   LDA #$01
08:ED64   8   8   STA $2F           ; Mark flight immediately.
08:ED66   8   8   JSR $F4A1         ; Test footfall and global dust phase before moving.
08:ED69   8   8   LDA $0F
08:ED6B   8   8   BPL $08:ED95      ; A nonterminal prior marker keeps phase 2.
08:ED6D   8   8   LDA $37
08:ED6F   8   8   AND #$01
08:ED71   8   8   BNE $08:ED7B      ; Odd hops choose the second airborne animation.
08:ED73   8   8   LDA #$02
08:ED75   8   8   JSL $08C690       ; Select script 2 for an even hop.
08:ED79   8   8   BRA $08:ED81      ; Join airborne setup.
```

### 08:ED7B

Install the airborne descriptor

```asm
; Source    M   X   Instruction       Interpretation
08:ED7B   8   8   LDA #$04
08:ED7D   8   8   JSL $08C690       ; Select script 4 on an odd hop.
08:ED81   8   8   LDA #$01
08:ED83   8   8   STA $2F           ; Mark ascent.
08:ED85   8   8   LDA #$04
08:ED87   8   8   STA $36           ; Enter local phase 4.
08:ED89   8   8   REP #$20
08:ED8B  16   8   LDA #$CF1A        ; Bank $06 airborne collision descriptor.
08:ED8E  16   8   STA $20
08:ED90  16   8   SEP #$20
08:ED92   8   8   JMP $ECDC         ; Move in the new shape on this same visit.
```

### 08:ED95

Remain in anticipation

```asm
; Source    M   X   Instruction       Interpretation
08:ED95   8   8   JMP $ECDC         ; Continue moving while the launch pose is active.
```

### 08:ED98

Read the previous vertical rate

```asm
; Source    M   X   Instruction       Interpretation
08:ED98   8   8   REP #$20
08:ED9A  16   8   LDA $1C           ; Load the whole signed upward rate.
08:ED9C  16   8   SEP #$20
08:ED9E   8   8   BPL $08:EDA8      ; SEP leaves N from the word. A zero rate still uses the ascending phase.
08:EDA0   8   8   LDA #$FF
08:EDA2   8   8   STA $2F           ; On a negative rate set flight byte $FF.
08:EDA4   8   8   LDA #$06
08:EDA6   8   8   STA $36           ; Enter local phase 6.
08:EDA8   8   8   JMP $ECDC         ; Integrate immediately on either path.
```

### 08:EDAB

Consume the preceding ground bit

```asm
; Source    M   X   Instruction       Interpretation
08:EDAB   8   8   LDA $2B           ; Read the last terrain flags before the new movement.
08:EDAD   8   8   AND #$04
08:EDAF   8   8   BEQ $08:EDC8      ; With no support skip landing.
08:EDB1   8   8   STZ $2F           ; Clear the flight byte.
08:EDB3   8   8   REP #$20
08:EDB5  16   8   LDA #$CF06        ; Restore the standing descriptor.
08:EDB8  16   8   STA $20
08:EDBA  16   8   STZ $1C           ; Start the next move with zero vertical rate.
08:EDBC  16   8   SEP #$20
08:EDBE   8   8   LDA #$00
08:EDC0   8   8   STA $36           ; Reset the local phase. A subsequent pass may still put the main action into step 16.
08:EDC2   8   8   LDA #$70
08:EDC4   8   8   JSL $00851E       ; Queue $70 at the pre-motion X.
08:EDC8   8   8   JMP $ECDC         ; Move once more, subtracting gravity before the possible brake.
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
- With the player 96 pixels ahead, t44 initializes the first hop and immediately moves with upward rate 1216. At t50 the airborne descriptor is active. The negative rate detected at t65 starts descent. Rightward, the crossing restores $CF06 at t84, t85 gives support and t86 consumes it. Leftward the same milestones occur on t83, t89 and t90. Both bodies land and brake on the same turn. The right side returns to Decide on t151, the left on t156.
- On t86 right and t90 left the landing command at $08:EDC4 precedes the brake command at $08:ED2D. With cursor zero the four bytes at $09A2 are $70,$12,$72,$14 on the right and $70,$E6,$72,$E5 on the left. A directed final-turn player X of 6289 or 6066 gives exactly 32 pixels past the player. Values 6290 or 6065 give 31, so landing alone writes $70 and the integrated upward rate stays −64 even with support.
- OverdriveOstrichControl.Hop checks the old grounded field and Charge restores the standing shape at the correct crossing in both measured trajectories. The isolated .NET 9 controller returns one numeric command $72 when landing and braking coincide. Positions, rates and step timing match. The native probe checks CPU queue order and excludes subsequent consumption, controller playback and visual effects.
