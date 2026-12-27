# X2 — Overdrive Ostrich single blade turn, release preparation and recovery

Entry `$08:EDDE` at file offset `$046DDE` in the unheadered image. X2 USA. Type 3 event $35. $08:E989 dispatches action $08 through $08:EDCB. Its seven even offsets at $08:EDD0 select $EDDE, EE0F, EE27, EE39, EE56, EE79, EE9B. D identifies the boss, DBR=$06 and M8/X8 with decimal clear. The words at +$1A..+$21 are prepared before any turn. Facing uses the carry output of $08:F625. The two wait phases sample the old negative marker and advance once even on the transition. The existing $08:EE39 and EE56 blocks integrate through the release while the volley would hold. After that, terrain is resolved on every movement until the floor bit starts the landing pose. Final recovery tests the marker after requesting dust. Each local RTS returns through the body contact tail. No condition code carries a success result.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ostrich body at D | +$02 | 1 | Even action. Zero selects decision. | `08:EEA2` |
| Ostrich body at D | +$03 | 1 | Even phase table byte offset. | `08:EDE0`, `08:EE06`, `08:EE15`, `08:EE2D`, `08:EE89`, `08:EEA4` |
| Ostrich body at D | +$0F | 1 | Animation marker. Negative admits a phase change. | `08:EE0F`, `08:EE27`, `08:EE9E` |
| Ostrich body at D | +$11 | 1 | Current facing in bit six. | `08:EE1D`, `08:EE21` |
| Ostrich body at D | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel. | `08:EDEA` |
| Ostrich body at D | +$1C | 2 | Positive upward velocity in units of 1/256 pixel. | `08:EDEF` |
| Ostrich body at D | +$1E | 2 | Quarter-pixel gravity assembled with separate byte stores. | `08:EDF8`, `08:EDFC` |
| Ostrich body at D | +$20 | 2 | Bank $06 upright descriptor. | `08:EDF4` |
| Ostrich body at D | +$2B | 1 | Resolved contact mask for terrain. | `08:EE81`, `08:EE83` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EDF2` | `06 CF` | `06` | `06:CF06` | `08:EDF1` | Immediate upright shape pointer. |
| `08:EDE5` | `90 C6 08` | encoded | `08:C690` | `08:EDE4` | Start its first duration before the facing decision. |
| `08:EDFF` | `25 F6 08` | encoded | `08:F625` | `08:EDFE` | Read integer X and current horizontal facing. |
| `08:EE0B` | `90 C6 08` | encoded | `08:C690` | `08:EE0A` | Replace the pose before its first advance. |
| `08:EE1A` | `90 C6 08` | encoded | `08:C690` | `08:EE19` | Reset the preparation script. |
| `08:EE24` | `C9 F6` | `08` | `08:F6C9` | `08:EE23` | Advance exactly once. |
| `08:EE32` | `90 C6 08` | encoded | `08:C690` | `08:EE31` | Initialize the takeoff pose. |
| `08:EE36` | `C9 F6` | `08` | `08:F6C9` | `08:EE35` | Advance the pose before movement starts on the next pass. |
| `08:EE7A` | `8D D9 00` | encoded | `00:D98D` | `08:EE79` | Integrate the boss velocities and gravity. |
| `08:EE7E` | `5E CD 08` | encoded | `08:CD5E` | `08:EE7D` | Resolve the stage collision mask. |
| `08:EE8E` | `90 C6 08` | encoded | `08:C690` | `08:EE8D` | Initialize the landing pose. |
| `08:EE94` | `1E 85 00` | encoded | `00:851E` | `08:EE93` | Submit the landing request. |
| `08:EE98` | `C9 F6` | `08` | `08:F6C9` | `08:EE97` | Advance the current pose, including after initialization. |
| `08:EE9C` | `03 F5` | `08` | `08:F503` | `08:EE9B` | Enter the eight-tick conditional dust request. |
| `08:EEA7` | `C9 F6` | `08` | `08:F6C9` | `08:EEA6` | Advance even on the final recovery visit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:EDDE

Initialize the motion and choose whether to turn.

```asm
; Source    M   X   Instruction       Interpretation
08:EDDE   8   8   LDA #$04          ; Propose phase four.
08:EDE0   8   8   STA $03           ; Set the preparation offset.
08:EDE2   8   8   LDA #$07          ; Choose selector seven.
08:EDE4   8   8   JSL $08C690       ; Start its first duration before the facing decision.
08:EDE8   8   8   REP #$20          ; Use A16 for velocity and descriptor stores.
08:EDEA  16   8   STZ $1A           ; Zero horizontal speed.
08:EDEC  16   8   LDA #$0500        ; Load 1280 units of upward speed.
08:EDEF  16   8   STA $1C           ; Store the signed motion word.
08:EDF1  16   8   LDA #$CF06        ; Use the upright shape pointer.
08:EDF4  16   8   STA $20           ; Install $06:CF06 before motion.
08:EDF6  16   8   SEP #$20          ; Restore A8.
08:EDF8   8   8   STZ $1F           ; Clear high gravity byte.
08:EDFA   8   8   LDA #$40          ; Apply a quarter pixel of gravity per movement.
08:EDFC   8   8   STA $1E           ; Complete the word low byte.
08:EDFE   8   8   JSL $08F625       ; Read integer X and current horizontal facing.
08:EE02   8   8   BCS $08:EE0E      ; Keep phase four when carry is set.
08:EE04   8   8   LDA #$02          ; Otherwise turn first.
08:EE06   8   8   STA $03           ; Override the default phase.
08:EE08   8   8   LDA #$0D          ; Select 13.
08:EE0A   8   8   JSL $08C690       ; Replace the pose before its first advance.
08:EE0E   8   8   RTS               ; Return immediately for either choice.
```

### 08:EE0F

Complete the turn and advance the new selector in the same visit.

```asm
; Source    M   X   Instruction       Interpretation
08:EE0F   8   8   BIT $0F           ; Test bit 7 through N.
08:EE11   8   8   BPL $08:EE23      ; Continue turning while clear.
08:EE13   8   8   LDA #$04          ; Resume phase four.
08:EE15   8   8   STA $03           ; Commit the change.
08:EE17   8   8   LDA #$07          ; Return to script seven.
08:EE19   8   8   JSL $08C690       ; Reset the preparation script.
08:EE1D   8   8   LDA $11           ; Read existing attributes after initialization.
08:EE1F   8   8   EOR #$40          ; Toggle horizontal flip.
08:EE21   8   8   STA $11           ; Write the new facing without sampling the player again.
08:EE23   8   8   JSR $F6C9         ; Advance exactly once.
08:EE26   8   8   RTS               ; End the turning visit.
```

### 08:EE27

Start phase six on the preparation marker.

```asm
; Source    M   X   Instruction       Interpretation
08:EE27   8   8   BIT $0F           ; Load N from the current script flag byte.
08:EE29   8   8   BPL $08:EE35      ; Stay on this phase until negative.
08:EE2B   8   8   LDA #$06          ; Choose the first airborne phase.
08:EE2D   8   8   STA $03           ; Publish the phase byte.
08:EE2F   8   8   LDA #$08          ; Select script eight.
08:EE31   8   8   JSL $08C690       ; Initialize the takeoff pose.
08:EE35   8   8   JSR $F6C9         ; Advance the pose before movement starts on the next pass.
08:EE38   8   8   RTS               ; Return to the caller.
```

### 08:EE79

Advance gravity and detect the first resolved floor.

```asm
; Source    M   X   Instruction       Interpretation
08:EE79   8   8   JSL $00D98D       ; Integrate the boss velocities and gravity.
08:EE7D   8   8   JSL $08CD5E       ; Resolve the stage collision mask.
08:EE81   8   8   LDA $2B           ; Read its result.
08:EE83   8   8   AND #$04          ; Require bit two even if other contacts are present.
08:EE85   8   8   BEQ $08:EE97      ; Without a floor keep advancing script ten.
08:EE87   8   8   LDA #$0C          ; Select phase twelve.
08:EE89   8   8   STA $03           ; Publish the recovery phase.
08:EE8B   8   8   LDA #$0B          ; Select script eleven.
08:EE8D   8   8   JSL $08C690       ; Initialize the landing pose.
08:EE91   8   8   LDA #$71          ; Load cue $71.
08:EE93   8   8   JSL $00851E       ; Submit the landing request.
08:EE97   8   8   JSR $F6C9         ; Advance the current pose, including after initialization.
08:EE9A   8   8   RTS               ; Return through the existing action call.
```

### 08:EE9B

Request a possible dust effect before testing the final marker.

```asm
; Source    M   X   Instruction       Interpretation
08:EE9B   8   8   JSR $F503         ; Enter the eight-tick conditional dust request.
08:EE9E   8   8   BIT $0F           ; Read the current marker after the request.
08:EEA0   8   8   BPL $08:EEA6      ; Keep recovering while bit seven is clear.
08:EEA2   8   8   STZ $02           ; Select the decision action.
08:EEA4   8   8   STZ $03           ; Reset the phase for the next pass.
08:EEA6   8   8   JSR $F6C9         ; Advance even on the final recovery visit.
08:EEA9   8   8   RTS               ; Return without drawing another decision in this step.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-08ea62.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `docs/bosses/review/X2-OverdriveBlade.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveBladeControl.cs`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/OverdriveBlade.cs`
- `XSharp.Tests/X2OverdriveBladeControlTests.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank07_snail_entry.py`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-actor-disk-boy08.md`
- `docs/parity/native-code/x2/x2-shared-08f66d.md`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `tools/parity/test_x2_bank08_ostrich_hop.py`
- `tools/parity/test_x2_ostrich_blades.py`

## Open questions

- The short control sets up a decision at stage seven event 99 (6184,908), HP 24, right facing and seed 8. Keep the target 80 pixels to the right, Y=978. Number the decision zero. Script seven starts on t1 with six ticks. Phases 6 and 8 begin on t25 and t34. At t45 the post-movement Y is 860 + 128/256, upward speed is zero, and the single uses (6210,855). The last moving phases begin t60 and t69. Twenty-four dust checks include the final visit t93. Only the three multiples of eight in that interval consume a draw.
- Placing the target left instead adds 18 ticks. Script 13 changes to seven at t20 with five visits left. The blade starts at (6158,855) on t63 and the decision resumes after t111. These controlled body passes omit child processing. The independent neutral stage run includes it.
- In the neutral route, prepare the stage-seven foreground, inherited RNG seed $63D4 and selector three before the loader. T0 is the first normal $D2=4 pass. With the previous five-shot volley finished, $08:EA6D chooses single at t911. It turns on t931, emits on t974 and reaches the floor on t993. The new decision on t1018 selects a second volley. This exercises OverdriveOstrichControl.Shoot's advancing turn and continuous single-shot movement. The managed host's first child update still needs a live scheduler check.
