# X2 — Hurt recovery tests the old completion flag but current directional contact

Entry `$08:9A1A` at file offset `$041A1A` in the unheadered image. X2 USA. Player action $0E reaches the $08:99CD table via $08:9631. Setup chooses step two, applies the $06:AE5D motion record and selects script $6C, or $75 with Body bit $04 in $1FD0 after halving the upward word. The next action dispatch reaches this entry, D=$09D8, DBR=$06, A8/X8 and binary arithmetic. $08:943A has combined the previous terrain and object contacts into +$5E. This step first tests the low speed limit, then the script's existing sign bit. Negative exits hurt without moving. Otherwise the script advances, left or right held against matching contact can select wall action $12, and motion still runs. Both exits set +$6B to 60. The existing effect tail at $08:9A7A and the common selector at $08:C232 remain in x2-pool-f653-0b. These near paths leave A and indexes narrow. Flags are local branch inputs, with no common carry result.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$1C | 2 | Signed upward speed. Clamp before gravity, or zero before gravity on floor. | `08:9A1F`, `08:9A23`, `08:9A69`, `08:9A6B`, `08:9A6D` |
| Player at D | +$0F | 1 | Script marker. Sign controls completion, bit six feeds V and bit zero feeds the following effect test. | `08:9A27`, `08:9A4A`, `08:9A5F`, `08:9A72` |
| Player at D | +$6B | 1 | Post-hurt countdown written on completion or wall request. | `08:9A2D`, `08:9A5D` |
| Player at D | +$5E | 1 | Snapshot of combined +$2B and +$2C. Low direction bits and floor bit two. | `08:9A2F`, `08:9A51`, `08:9A61` |
| Player at D | +$03 | 1 | Action substep. Two resumes falling and zero starts the wall controller next visit. | `08:9A43`, `08:9A58` |
| Player at D | +$37 | 1 | Held directions. Low two bits need only overlap the current contacts. | `08:9A4D`, `08:9A4F` |
| Player at D | +$2F | 1 | Movement gate cleared before the two speed bytes on floor contact. | `08:9A67` |
| Player at D | +$11 | 1 | Attribute overwritten with two for both values of V. | `08:9A78` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9A38` | `49 85 00` | encoded | `00:8549` | `08:9A37` | Submit the command once. |
| `08:9A3C` | `B4 B9` | `08` | `08:B9B4` | `08:9A3B` | Tail to the idle reset. No fresh position integration. |
| `08:9A3F` | `25 BA` | `08` | `08:BA25` | `08:9A3E` | Select falling action eight, reset phase, and write eight to +$2F. |
| `08:9A48` | `5A C6` | `08` | `08:C65A` | `08:9A47` | Initialize the script and return through the caller's near return. |
| `08:9A4B` | `5F C6` | `08` | `08:C65F` | `08:9A4A` | Advance the current script once, even on the wall path. |
| `08:9A56` | `6A B9` | `08` | `08:B96A` | `08:9A55` | Set +$69 from direction, with bit one preferred when both are held. |
| `08:9A59` | `57 BA` | `08` | `08:BA57` | `08:9A58` | Reset +$55, +$2F and +$6C and select $12 phase zero. |
| `08:9A6E` | `1A C6` | `08` | `08:C61A` | `08:9A6D` | $00:D919 subtracts accelerations and integrates. Gravity applies even after clearing Y speed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9A1A

Player $0E/02. Apply the speed bound and branch on the previous marker before stepping the script.

```asm
; Source    M   X   Instruction       Interpretation
08:9A1A   8   8   REP #$20          ; Widen A only.
08:9A1C  16   8   LDA #$FA80        ; Load the upward encoding of −1408 subpixels per update.
08:9A1F  16   8   CMP $1C           ; Compare the limit to current upward velocity.
08:9A21  16   8   BMI $08:9A25      ; Keep velocity when bit 15 of the word difference is one. No overflow correction.
08:9A23  16   8   STA $1C           ; At equality or a larger downward speed in the ordinary range, store the bound before gravity.
08:9A25  16   8   SEP #$20          ; Resume byte operations with X and Y still narrow.
08:9A27   8   8   LDA $0F           ; Read the existing script flags.
08:9A29   8   8   BPL $08:9A4A      ; Nonnegative proceeds to script advance.
08:9A2B   8   8   LDA #$3C          ; Prepare the post-hurt countdown.
08:9A2D   8   8   STA $6B           ; Save 60 before deciding grounded versus airborne.
08:9A2F   8   8   LDA $5E           ; Read the combined contact byte.
08:9A31   8   8   BIT #$04          ; Isolate floor contact.
08:9A33   8   8   BEQ $08:9A3E      ; Without floor choose the falling handoff.
08:9A35   8   8   LDA #$09          ; Prepare CPU command $09 on the grounded exit.
08:9A37   8   8   JSL $008549       ; Submit the command once.
08:9A3B   8   8   JMP $B9B4         ; Tail to the idle reset. No fresh position integration.
```

### 08:9A3E

Airborne completion bypasses the normal fall initializer.

```asm
; Source    M   X   Instruction       Interpretation
08:9A3E   8   8   JSR $BA25         ; Select falling action eight, reset phase, and write eight to +$2F.
08:9A41   8   8   LDA #$02          ; Select the already initialized falling step.
08:9A43   8   8   STA $03           ; Override the zero phase left by $BA25.
08:9A45   8   8   LDA #$4D          ; Select the fall pose.
08:9A47   8   8   JMP $C65A         ; Initialize the script and return through the caller's near return.
```

### 08:9A4A

The wall test sees held direction, not an edge or a minimum hurt age.

```asm
; Source    M   X   Instruction       Interpretation
08:9A4A   8   8   JSR $C65F         ; Advance the current script once, even on the wall path.
08:9A4D   8   8   LDA $37           ; Read the high byte of mapped held input.
08:9A4F   8   8   AND #$03          ; Keep only right and left.
08:9A51   8   8   BIT $5E           ; Z clear means at least one selected side has contact.
08:9A53   8   8   BEQ $08:9A61      ; No match skips the wall request.
08:9A55   8   8   JSR $B96A         ; Set +$69 from direction, with bit one preferred when both are held.
08:9A58   8   8   JSR $BA57         ; Reset +$55, +$2F and +$6C and select $12 phase zero.
08:9A5B   8   8   LDA #$3C          ; Prepare the same 60 updates as for the completion exit.
08:9A5D   8   8   STA $6B           ; Write the timer before integrating.
08:9A5F   8   8   STZ $0F           ; Clear the script flags so this path cannot request the trailing effect.
```

### 08:9A61

Shared final motion after script processing. The next instruction belongs to the existing effect note.

```asm
; Source    M   X   Instruction       Interpretation
08:9A61   8   8   LDA $5E           ; Re-read the contact snapshot.
08:9A63   8   8   BIT #$04          ; Inspect floor bit two independently of the horizontal match.
08:9A65   8   8   BEQ $08:9A6D      ; No floor leaves the incoming speed intact.
08:9A67   8   8   STZ $2F           ; Clear the movement gate.
08:9A69   8   8   STZ $1C           ; Clear the low byte of upward speed.
08:9A6B   8   8   STZ $1D           ; Clear its high byte too.
08:9A6D   8   8   JSR $C61A         ; $00:D919 subtracts accelerations and integrates. Gravity applies even after clearing Y speed.
08:9A70   8   8   LDA #$02          ; Load the outgoing attribute value.
08:9A72   8   8   BIT $0F           ; Copy bit six from the advanced marker into V.
08:9A74   8   8   BVC $08:9A78      ; Both outcomes give the same byte.
08:9A76   8   8   LDA #$02          ; Reload two, leaving V unchanged.
08:9A78   8   8   STA $11           ; Store two in +$11 and fall through to $9A7A.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-pool-f653-0b.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-shared-08a726.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank04_stag_carry.py`
- `tools/parity/test_x3_player_actions.py`
- `docs/parity/native-x1-effects/README.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_late_actor_steps.py`

## Open questions

- Visit one is the first $00:CE73 after $08:DBE4 accepts two damage at 16 HP. Right-facing, (136,175), stationary camera and synthetic $3B floor Y=192. Without and with Body, HP becomes 14 and 15, speeds (X, up) are (−138,512) and (−138,256) in units of 1/256 pixel. Movement starts on visit two. Only the unarmored run reaches the moving small-effect request at visit five. The first floor reset is at 18 and 10. The script first reports its sign at 30 and 21. Neutral recovery reaches idle at 31 and 22. The pending velocity word is still −64 on those two exits, then cleared during idle setup.
- Moving the origin to Y=96 keeps the floor out of the recovery step. Both cases select action $08 step two with script $4D at the same exit visits. The +$6B decrement at $08:95EF happens before action dispatch, so 60 survives the selecting visit. After 60 additional updates +$30 clears at $08:95F7. The previously combined inhibit +$8A still equals eight then and reaches zero on the next player pass. The test fixes other inhibits to zero. This separates the timer transition from when another damage consumer may see its result.
- Add the left wall at X=112..127 and hold left from visit two. From X=136 or 137, $08:9A55 selects $12/00 and a full 60 on visit six or eight. A first press on six from X=137 still exits on eight. The request clears +$0F, moves once and leaves the new action for the next dispatch. With Body at X=136 the later floor pass adds two integer pixels on visit six. Distinguish the Y at $00:CF12 from the final Y. With no direction held the same wall does not exit hurt. Supplying a matching wall and a negative marker simultaneously takes the script exit first.
- The historical DoHurtAnimationCore uses profile speeds for both armor cases. OnBlockedLeft requires at least four active updates, and Sprite only posts the entry event when contact switches on. The comparison in native-hurt-window measures this event alongside the full hurt duration. The fixture uses an isolated animation clock, floor and wall. It does not replay the Flame Stag slam through the whole level.
- Cross-check at $04:823F in X3 with $1FD1 bit two and $1FFF=$80 or $A0 for the two body modes. Fixed floor, or isolated left contacts on visits 2,6,8,22,31, give matching action, substep, speeds, script marker and duration, effect request and timer through the first exit. This is a dispatch test with supplied contacts. X1's separate free-fall study instead found exits on visits 31 and 30. The three clocks should be tested independently.
