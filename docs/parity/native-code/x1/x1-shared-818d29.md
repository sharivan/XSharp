# X1 — Ladder mount, exit, descent and continuous movement

X1 USA v1.0, $81:8D29 at headerless file offset $008D29. With the stage $06 foreground loaded, B and Up together at (376, 911) request the mount on visit 16. Action $2A is selected on 24 and moves on 25. At the ladder top visit 57 selects $26 without moving. Four decrements permit five two-pixel steps because motion precedes the timer check. The top animation releases the player at (376, 783) on visit 71, retaining fraction 182. The same schedule holds at (568, 783) and (776, 783). Down from (664, 655) takes another route. It combines a 24-pixel shift and a 376-subpixel descent on visit 11.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Even action offset into the $81:82A1 table. | `81:829C`, `81:8D5F`, `81:96F2`, `81:9704` |
| Player direct page $0BA8 | +$03 | 1 | Zero initializes. A committed action request clears this byte. | `81:8D29`, `81:8D61`, `81:8D69`, `81:8DAB`, `81:8DE1`, `81:96F4`, `81:9706` |
| Player direct page $0BA8 | +$05 | 2 | Integer X word. The preceding fractional byte is preserved by alignment. | `81:8D3E`, `81:8D4B`, `81:8DBB` |
| Player direct page $0BA8 | +$08 | 2 | Integer Y word. The preceding fractional byte survives both integer adjustments. | `81:8D79`, `81:8DD2` |
| Player direct page $0BA8 | +$0F | 1 | Animation marker. Bit seven completes the transition on the following check. | `81:8D59`, `81:8D9A`, `81:8DC7` |
| Player direct page $0BA8 | +$1C | 2 | Vertical speed, positive upward in units of 1/256 pixel. | `81:8D7E`, `81:8D96`, `81:8D98`, `81:8E2C`, `81:8E67` |
| Player direct page $0BA8 | +$29 | 2 | X and Y offsets for the center and lower queries. | `81:8E30`, `81:8E32`, `81:8E55` |
| Player direct page $0BA8 | +$2B | 2 | Current contact bytes cleared on $2A entry. | `81:8DEB`, `81:8DED` |
| Player direct page $0BA8 | +$37 | 1 | Held vertical bits. Down $04 and Up $08. | `81:8E1F`, `81:8E3F` |
| Player direct page $0BA8 | +$3B | 1 | Fresh fire $40 and jump $80. | `81:8E08`, `81:8E48` |
| Player direct page $0BA8 | +$4E | 1 | Saved next action for a mount. Reused as the climb-out timer. | `81:8D5D`, `81:8D86`, `81:8D92`, `81:8DA8` |
| Player direct page $0BA8 | +$50 | 1 | Signed animation countdown. A nonnegative value blocks continuous movement. | `81:8D51`, `81:8D82`, `81:8DBF`, `81:8E63` |
| Player direct page $0BA8 | +$59 | 1 | Nonzero also visits the firing path. | `81:8E04` |
| Player direct page $0BA8 | +$5C | 2 | Movement magnitude $0178. | `81:8DF7` |
| Player direct page $0BA8 | +$5E | 1 | Previous contact summary. | `81:8DE9` |
| Player direct page $0BA8 | +$64 | 1 | Terrain pass gate active through the final climb-out marker. | `81:8D9E`, `81:8DE7`, `81:8E4E`, `81:8E5E` |
| Player direct page $0BA8 | +$6F | 1 | Selector offset applied to the continuous ladder pose. | `81:8DFE` |
| Player direct page $0BA8 | +$79 | 2 | Pair cleared together on mount. | `81:8D4D` |
| Player direct page $0BA8 | +$86 | 1 | Successful horizontal sample offset 0, +8 or -8. | `81:8D31`, `81:8D33`, `81:8D36` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82C5` | `29 8D` | `81` | `81:8D29` | `81:829E` | Mount after the successful horizontal sample. |
| `81:82C7` | `69 8D` | `81` | `81:8D69` | `81:829E` | Leave through a top cell. |
| `81:82C9` | `AB 8D` | `81` | `81:8DAB` | `81:829E` | Enter downward from the top. |
| `81:82CB` | `E1 8D` | `81` | `81:8DE1` | `81:829E` | Run continuous input and collision checks. |
| `81:8D56` | `07 8F 84` | encoded | `84:8F07` | `81:8D55` | Initialize selector $40. |
| `81:8D67` | `60 95` | `81` | `81:9560` | `81:8D66` | Advance the mount. |
| `81:8D8B` | `07 8F 84` | encoded | `84:8F07` | `81:8D8A` | Initialize selector $41. |
| `81:8D8F` | `5D 82 82` | encoded | `82:825D` | `81:8D8E` | Integrate vertical position before testing the countdown. |
| `81:8DA1` | `CC 95` | `81` | `81:95CC` | `81:8DA0` | Exit to idle. |
| `81:8DA6` | `60 95` | `81` | `81:9560` | `81:8DA5` | Advance the climb-out animation. |
| `81:8DC4` | `07 8F 84` | encoded | `84:8F07` | `81:8DC3` | Initialize selector $42. |
| `81:8DD7` | `00 97` | `81` | `81:9700` | `81:8DD6` | Request $2A. |
| `81:8DDA` | `E1 8D` | `81` | `81:8DE1` | `81:8DD9` | Continue immediately at the requested action. |
| `81:8DDF` | `60 95` | `81` | `81:9560` | `81:8DDE` | Advance the descent. |
| `81:8DF0` | `2A 99` | `81` | `81:992A` | `81:8DEF` | Read the motion record. |
| `81:8E01` | `07 8F 84` | encoded | `84:8F07` | `81:8E00` | Load selector $21 plus the current offset. |
| `81:8E0F` | `76 95` | `81` | `81:9576` | `81:8E0E` | Handle facing input. |
| `81:8E14` | `2B 94` | `81` | `81:942B` | `81:8E13` | Check the firing request. |
| `81:8E35` | `70 9D` | `81` | `81:9D70` | `81:8E34` | Read the center material. |
| `81:8E46` | `EE 96` | `81` | `81:96EE` | `81:8E45` | Request $26. |
| `81:8E51` | `58 96` | `81` | `81:9658` | `81:8E50` | Release to falling. |
| `81:8E58` | `70 9D` | `81` | `81:9D70` | `81:8E57` | Read the material below. |
| `81:8E61` | `CC 95` | `81` | `81:95CC` | `81:8E60` | Release to idle. |
| `81:8E6C` | `5D 82 82` | encoded | `82:825D` | `81:8E6B` | Apply active ladder motion. |
| `81:8E72` | `60 95` | `81` | `81:9560` | `81:8E71` | Resume animation processing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:829C

Shared dispatcher after active player preparation. D=$0BA8, DBR=$86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Read the even byte offset. X remains narrow for the indexed jump.
81:829E   8   8   JMP ($82A1,X)     ; Resolve in program bank $81. Only the four ladder table words are used here.
```

### 81:8D29

Action $24. Align the sampled X once, then wait for the end marker.

```asm
; Source    M   X   Instruction       Interpretation
81:8D29   8   8   LDX $03
81:8D2B   8   8   BNE $81:8D59      ; Later visits skip alignment and preserve the running animation.
81:8D2D   8   8   INC $03           ; Commit a nonzero initialization phase.
81:8D2F   8   8   REP #$21          ; Clear M and C together. The mask and BIT below preserve carry.
81:8D31  16   8   LDA $86
81:8D33  16   8   AND #$00FF        ; Discard the neighboring byte. The successful probe offset is signed.
81:8D36  16   8   BIT #$0080        ; Immediate BIT sets Z from bit seven of A.
81:8D39  16   8   BEQ $81:8D3E
81:8D3B  16   8   ORA #$FF00        ; Sign-extend $F8 to minus eight.
81:8D3E  16   8   ADC $05           ; Add the signed horizontal probe offset to the integer X word.
81:8D40  16   8   STA $05
81:8D42  16   8   LDA $05
81:8D44  16   8   AND #$FFF0        ; Select the containing 16-pixel column.
81:8D47  16   8   CLC
81:8D48  16   8   ADC #$0008
81:8D4B  16   8   STA $05           ; Center that column. Fraction +$04 survives.
81:8D4D  16   8   STZ $79           ; Word clear affects both +$79 and +$7A.
81:8D4F  16   8   SEP #$20
81:8D51   8   8   STZ $50           ; Force a fresh animation path on the next timer check.
81:8D53   8   8   LDA #$40
81:8D55   8   8   JSL $848F07       ; Load selector $40. Its first update can already inspect the marker.
81:8D59   8   8   LDA $0F
81:8D5B   8   8   BPL $81:8D64      ; Bit seven clear takes the animation service.
81:8D5D   8   8   LDA $4E           ; The saved next action is $2A on the tested jump route.
81:8D5F   8   8   STA $02
81:8D61   8   8   STZ $03           ; Return with subphase zero. Continuous climbing starts on the next action call.
81:8D63   8   8   RTS
```

### 81:8D64

Continue mount animation.

```asm
; Source    M   X   Instruction       Interpretation
81:8D64   8   8   LDA #$40
81:8D66   8   8   JMP $9560         ; The shared timer reloads on the zero-to-$FF transition, otherwise it advances the animation.
```

### 81:8D69

Action $26. Leave upward. One movement occurs even on the first zero-count visit.

```asm
; Source    M   X   Instruction       Interpretation
81:8D69   8   8   LDX $03
81:8D6B   8   8   BNE $81:8D8E      ; A nonzero phase resumes directly at movement.
81:8D6D   8   8   INC $03
81:8D6F   8   8   REP #$21          ; Use a word accumulator and clear C.
81:8D71  16   8   LDA $08
81:8D73  16   8   AND #$FFF0        ; Discard the integer low nibble only.
81:8D76  16   8   ADC #$FFF9        ; Subtract seven from the aligned origin without changing the fractional byte.
81:8D79  16   8   STA $08
81:8D7B  16   8   LDA #$0200
81:8D7E  16   8   STA $1C           ; Upward speed is two pixels per visit.
81:8D80  16   8   SEP #$20
81:8D82   8   8   STZ $50
81:8D84   8   8   LDA #$04
81:8D86   8   8   STA $4E           ; Repurpose +$4E as a four-step countdown.
81:8D88   8   8   LDA #$41
81:8D8A   8   8   JSL $848F07       ; Load selector $41 before the first movement.
81:8D8E   8   8   JSL $82825D       ; Subtract VY from the fixed-point screen coordinate before checking the counter.
81:8D92   8   8   LDA $4E
81:8D94   8   8   BNE $81:8DA8      ; The four nonzero tests skip both the marker check and animation tail.
81:8D96   8   8   STZ $1C           ; On the fifth visit the last displacement is already complete.
81:8D98   8   8   STZ $1D           ; The zero speed also applies to subsequent calls of the same movement helper.
81:8D9A   8   8   LDA $0F
81:8D9C   8   8   BPL $81:8DA3      ; An unset marker keeps the terrain gate active.
81:8D9E   8   8   STZ $64           ; Release the gate before requesting idle.
81:8DA0   8   8   JMP $95CC         ; Idle is selected here. The regular dispatcher runs it later.
```

### 81:8DA3

Wait for selector $41 after the countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:8DA3   8   8   LDA #$41
81:8DA5   8   8   JMP $9560         ; Tail-call the shared animation service.
```

### 81:8DA8

Four early returns.

```asm
; Source    M   X   Instruction       Interpretation
81:8DA8   8   8   DEC $4E           ; The countdown reads 3, 2, 1 and 0 on visits 58 through 61 from each tested start.
81:8DAA   8   8   RTS
```

### 81:8DAB

Action $28. Descend through the top and start continuous movement immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:8DAB   8   8   LDX $03
81:8DAD   8   8   BNE $81:8DC7      ; After the initial visit, inspect the marker without realigning.
81:8DAF   8   8   INC $03
81:8DB1   8   8   REP #$21          ; Widen A and clear carry for the center addition.
81:8DB3  16   8   LDA $05
81:8DB5  16   8   AND #$FFF0
81:8DB8  16   8   ADC #$0008        ; Use the current column directly. No +$86 correction applies here.
81:8DBB  16   8   STA $05
81:8DBD  16   8   SEP #$20
81:8DBF   8   8   STZ $50           ; Reset the animation timer.
81:8DC1   8   8   LDA #$42
81:8DC3   8   8   JSL $848F07       ; Load selector $42.
81:8DC7   8   8   LDA $0F
81:8DC9   8   8   BPL $81:8DDC      ; Bit seven first appears at the end of visit ten from the tested downward request.
81:8DCB   8   8   REP #$21          ; Widen A and clear C for the 16-bit position change.
81:8DCD  16   8   LDA $08
81:8DCF  16   8   ADC #$0018
81:8DD2  16   8   STA $08           ; Add 24 pixels and retain the Y fraction.
81:8DD4  16   8   SEP #$20
81:8DD6   8   8   JSR $9700         ; Select $2A with phase zero.
81:8DD9   8   8   JMP $8DE1         ; Unlike the $24 exit, this tail jump runs $2A now.
```

### 81:8DDC

Continue the descent animation.

```asm
; Source    M   X   Instruction       Interpretation
81:8DDC   8   8   LDA #$42
81:8DDE   8   8   JMP $9560         ; Keep the player stationary while waiting for selector $42.
```

### 81:8DE1

Action $2A. Initialize once, choose signed velocity and sample the center before movement.

```asm
; Source    M   X   Instruction       Interpretation
81:8DE1   8   8   LDX $03
81:8DE3   8   8   BNE $81:8E04      ; Enter ongoing input directly on a nonzero phase.
81:8DE5   8   8   INC $03
81:8DE7   8   8   INC $64           ; Increment the terrain gate. Ordinary entry changes zero to one.
81:8DE9   8   8   STZ $5E           ; Clear the previous contact snapshot.
81:8DEB   8   8   STZ $2B
81:8DED   8   8   STZ $2C           ; Clear the second current contact byte after +$2B.
81:8DEF   8   8   JSR $992A         ; The shared loader at $81:992A selects $86:BA2F for action $2A. VX=0, VY=$0178 and gravity=0.
81:8DF2   8   8   REP #$20
81:8DF4  16   8   LDA #$0178
81:8DF7  16   8   STA $5C           ; Store the base movement magnitude in a separate word.
81:8DF9  16   8   SEP #$20
81:8DFB   8   8   LDA #$21
81:8DFD   8   8   CLC
81:8DFE   8   8   ADC $6F           ; Add the current animation bank offset to $21.
81:8E00   8   8   JSL $848F07
81:8E04   8   8   LDA $59
81:8E06   8   8   BNE $81:8E0E      ; A queued request also reaches the facing and firing helpers.
81:8E08   8   8   LDA $3B
81:8E0A   8   8   BIT #$40
81:8E0C   8   8   BEQ $81:8E16      ; Otherwise require a fresh fire bit.
81:8E0E   8   8   JSR $9576         ; Allow horizontal input to select facing.
81:8E11   8   8   LDA #$21
81:8E13   8   8   JSR $942B         ; Supply the base selector to the firing path. Both requests turn before +$35 equal to +$67 rejects the shot.
81:8E16   8   8   REP #$10          ; Keep A narrow while selecting a word speed in X.
81:8E18   8  16   STZ $1C
81:8E1A   8  16   STZ $1D           ; No vertical input leaves the two velocity bytes zero.
81:8E1C   8  16   LDX #$FE88        ; Default direction for either held bit is downward, negative 376.
81:8E1F   8  16   LDA $37
81:8E21   8  16   BIT #$0C
81:8E23   8  16   BEQ $81:8E2E
81:8E25   8  16   BIT #$04          ; Down wins the velocity selection when both bits are held.
81:8E27   8  16   BNE $81:8E2C
81:8E29   8  16   LDX #$0178        ; Up alone gives positive 376. The movement helper subtracts this from screen Y.
81:8E2C   8  16   STX $1C
81:8E2E   8  16   SEP #$10          ; Narrow the indexes before the point queries.
81:8E30   8   8   STZ $29
81:8E32   8   8   STZ $2A
81:8E34   8   8   JSR $9D70         ; Sample at integer player position with zero offsets. The disabled lookup path returns zero.
81:8E37   8   8   CMP #$00
81:8E39   8   8   BEQ $81:8E4E      ; An empty center leaves the ladder without using the new speed.
81:8E3B   8   8   CMP #$13          ; Only material $13 can request the top exit.
81:8E3D   8   8   BNE $81:8E48
81:8E3F   8   8   LDA $37
81:8E41   8   8   BIT #$08          ; Test Up independently of the selected velocity.
81:8E43   8   8   BEQ $81:8E48
81:8E45   8   8   JMP $96EE         ; At a top cell this precedes the fresh jump test and all movement.
```

### 81:8E48

Release to falling on fresh jump or empty center.

```asm
; Source    M   X   Instruction       Interpretation
81:8E48   8   8   LDA $3B
81:8E4A   8   8   BIT #$80          ; The mapped jump edge is bit seven.
81:8E4C   8   8   BEQ $81:8E53
81:8E4E   8   8   STZ $64           ; Clear the terrain gate before leaving this action.
81:8E50   8   8   JMP $9658         ; Request action $08. The velocity selected above survives this visit.
```

### 81:8E53

Floor check 16 pixels below the center.

```asm
; Source    M   X   Instruction       Interpretation
81:8E53   8   8   LDA #$10
81:8E55   8   8   STA $2A           ; Only Y changes for the second lookup.
81:8E57   8   8   JSR $9D70
81:8E5A   8   8   CMP #$3B          ; The full block class $3B ends the action. Stage $05 has this case at (6264, 248) and (6088, 312).
81:8E5C   8   8   BNE $81:8E63
81:8E5E   8   8   STZ $64
81:8E60   8   8   JMP $95CC         ; Clear the gate and select idle without another displacement.
```

### 81:8E63

Allow movement only on the negative animation timer path.

```asm
; Source    M   X   Instruction       Interpretation
81:8E63   8   8   LDA $50
81:8E65   8   8   BPL $81:8E6F      ; Nonnegative +$50 goes directly to animation even with a nonzero velocity.
81:8E67   8   8   LDA $1D
81:8E69   8   8   BEQ $81:8E74      ; A zero high byte returns immediately with neither movement nor animation tail.
81:8E6B   8   8   JSL $82825D       ; Move once using the selected signed speed.
81:8E6F   8   8   LDA #$43
81:8E71   8   8   JMP $9560         ; Use selector $43 for a reload when the shared timer expires.
```

### 81:8E74

Stationary return.

```asm
; Source    M   X   Instruction       Interpretation
81:8E74   8   8   RTS               ; No selector reload for a negative timer and zero high velocity byte.
```

### 81:96EE

Request action $26 and reset the phase.

```asm
; Source    M   X   Instruction       Interpretation
81:96EE   8   8   SEP #$30          ; SEP accepts either width. Narrowing X and Y clears their high bytes.
81:96F0   8   8   LDA #$26          ; Only low A changes. The nonzero positive immediate clears N and Z.
81:96F2   8   8   STA $02
81:96F4   8   8   STZ $03           ; STZ does not change flags. C and V pass through the bridge.
81:96F6   8   8   RTS
```

### 81:9700

Request action $2A and reset the phase.

```asm
; Source    M   X   Instruction       Interpretation
81:9700   8   8   SEP #$30          ; SEP accepts either width. Narrowing X and Y clears their high bytes.
81:9702   8   8   LDA #$2A          ; Only low A changes. The nonzero positive immediate clears N and Z.
81:9704   8   8   STA $02
81:9706   8   8   STZ $03           ; STZ does not change flags. C and V pass through the bridge.
81:9708   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-service-8499af.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/MegaManXPhysicsProfile.cs`
- `docs/parity/iceless/ladder-source.json`
- `tools/parity/extract_x1_ladder_source.py`
- `docs/parity/native-code/x2/x2-shared-08bacb.md`
- `tools/parity/test_x2_bank08_player.py`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `tools/parity/test_x1_stage_admission.py`

## Open questions

- These visits drive $80:E559, $81:8258 and the player terrain pass separately. Start each ladder at rest, with the original stage foreground, normal controller masks and no enemies. The tests stop on the first downward fall request. They do not measure continuous travel between ladders or display timing.
- Player.UpdateOriginalLadderMount and the X1 profile use a seven-tick mount and a 24-pixel downward shift. Player.DoPhysics defers the final speed clear when TopLadderClimbMovesBeforeTimer is true. Compare full input-to-position traces before asserting alignment at all fractional origins.
- A synthetic Up plus Down reaches both +$37 bits through the native mapper. At Y=846 the isolated action moves down. At Y=815 it requests the top exit even with a jump edge. Player checks PressingUp before its else-if PressingDown. Test whether simultaneous directions reach this managed branch in the selected input provider before treating this as a gameplay discrepancy.
- The existing X1 second-revision study compares normalized local calls. X2 tests cover the $13 checks and the +24 handoff at $08:B2DC. The X3 contact reader at $04:C537 also routes $13 to its top handler. These observations do not establish the same timer order or selector durations across games.
- The CPU tests reach all 160 listed instruction starts. This includes forced opposing bits and a firing-capacity rejection. Further cases include successful weapon emission, exhaustion after an eligible request, and material changes during the final animation.
