# X2 — Flame Stag wall jumps, corrected heights and the first ordinary decision

Entry `$04:C357` at file offset `$024357` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Action four starts at $04:C2FB in x2-flame-stag. Its setup falls through into the marker check and selector tick here. The first movement needs a later air dispatch. A wall test after movement uses corrected integer Y and requested camera minimum. The downward leg shares its phases with action eight. Floor wins on descent. Landing marker schedules the decision one visit later, advancing the selector even on the exit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Action cleared for the first ordinary choice after landing. | `04:C44B` |
| Type 3 ID $38 role 0 | +$03 | 1 | Even byte substep. Offsets eight, ten and twelve also belong to action eight. | `04:C35D`, `04:C383`, `04:C3A7`, `04:C3BC`, `04:C3FF`, `04:C411`, `04:C424`, `04:C44D` |
| Type 3 ID $38 role 0 | +$08 | 2 | Corrected integer Y after resolving the wall. | `04:C38D`, `04:C39C` |
| Type 3 ID $38 role 0 | +$0F | 1 | Previous selector flags. Bit seven is the transition marker. | `04:C357`, `04:C3B6`, `04:C41E`, `04:C447` |
| Type 3 ID $38 role 0 | +$11 | 1 | Flip bit toggled on a completed turn. | `04:C3C4`, `04:C3C8`, `04:C42C`, `04:C430` |
| Type 3 ID $38 role 0 | +$1A | 2 | Active signed horizontal speed. | `04:C3D4`, `04:C43C` |
| Type 3 ID $38 role 0 | +$1C | 2 | Signed upward speed, including the post-probe limit of -1536. | `04:C3D9`, `04:C3EF`, `04:C3F3`, `04:C43E` |
| Type 3 ID $38 role 0 | +$20 | 2 | Air collision descriptor word in DBR $06. | `04:C36A` |
| Type 3 ID $38 role 0 | +$2B | 1 | Contact flags, low two for side hits and four for a floor hit. | `04:C37B`, `04:C3F7`, `04:C409` |
| Type 3 ID $38 role 0 | +$37 | 2 | Persistent jump velocity, negated at each completed turn. | `04:C3CC`, `04:C3D2`, `04:C434`, `04:C43A` |
| Low WRAM | $1E78 | 2 | Requested minimum camera Y. | `04:C393` |
| Low WRAM | $09E0 | 2 | Integer player Y. | `04:C398` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C302` | `57 C3` | `04` | `04:C357` | `04:C2FD` | Wall-jump substep $02. |
| `04:C304` | `73 C3` | `04` | `04:C373` | `04:C2FD` | Wall-jump substep $04. |
| `04:C306` | `B6 C3` | `04` | `04:C3B6` | `04:C2FD` | Wall-jump substep $06. |
| `04:C308` | `E2 C3` | `04` | `04:C3E2` | `04:C2FD` | Wall-jump substep $08. |
| `04:C30A` | `1E C4` | `04` | `04:C41E` | `04:C2FD` | Wall-jump substep $0A. |
| `04:C30C` | `47 C4` | `04` | `04:C447` | `04:C2FD` | Wall-jump substep $0C. |
| `04:C368` | `4E D0` | `06` | `06:D04E` | `04:C367` | Air contact and terrain descriptor relative to DBR $06. |
| `04:C362` | `90 C6 08` | encoded | `08:C690` | `04:C361` | Select script twelve for flight. |
| `04:C36F` | `73 C6 08` | encoded | `08:C673` | `04:C36E` | Advance once. The transition call also ticks the air script. |
| `04:C374` | `8D D9 00` | encoded | `00:D98D` | `04:C373` | Subtract gravity before updating the fractional position. |
| `04:C378` | `5E CD 08` | encoded | `08:CD5E` | `04:C377` | Correct the position and return flags at +$2B. |
| `04:C388` | `90 C6 08` | encoded | `08:C690` | `04:C387` | Set the wall script before testing height. |
| `04:C3AC` | `90 C6 08` | encoded | `08:C690` | `04:C3AB` | Reselect the same wall script. Both calls precede a single tick. |
| `04:C3B2` | `73 C6 08` | encoded | `08:C673` | `04:C3B1` | Advance wall or air once. |
| `04:C3C1` | `90 C6 08` | encoded | `08:C690` | `04:C3C0` | Resume the air script. |
| `04:C3DE` | `73 C6 08` | encoded | `08:C673` | `04:C3DD` | Advance once even after switching back to air. |
| `04:C3E3` | `8D D9 00` | encoded | `00:D98D` | `04:C3E2` | Apply gravity and integrate before the speed limit. |
| `04:C3E7` | `5E CD 08` | encoded | `08:CD5E` | `04:C3E6` | Return the contact flags for the completed movement. |
| `04:C404` | `90 C6 08` | encoded | `08:C690` | `04:C403` | Select script sixteen. |
| `04:C416` | `90 C6 08` | encoded | `08:C690` | `04:C415` | Select the wall animation. |
| `04:C41A` | `73 C6 08` | encoded | `08:C673` | `04:C419` | Advance exactly once on all three routes. |
| `04:C429` | `90 C6 08` | encoded | `08:C690` | `04:C428` | Select air even though descent starts with zero vertical speed. |
| `04:C443` | `73 C6 08` | encoded | `08:C673` | `04:C442` | Tick wall or air once. |
| `04:C450` | `73 C6 08` | encoded | `08:C673` | `04:C44F` | The landing script still ticks on exit. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D07C` | `03507C` | `04:C187` | 80 | 1 | 1 | 80 | Five rows of sixteen even byte offsets. Ordinary, height advantage, powered, offscreen and forced jump in that order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C187

Verify the original choice load for all five rows.

```asm
; Source    M   X   Instruction       Interpretation
04:C187   8   8   LDA $D07C,X       ; X8 already includes the row and the low four bits of the random draw. This single instruction anchors the complete data read in the existing decision span.
```

### 04:C2FD

Anchor the six following phase pointers at the original jump.

```asm
; Source    M   X   Instruction       Interpretation
04:C2FD   8   8   JMP ($C300,X)     ; X8 holds +$03 without rescaling. Offset zero is recorded in x2-flame-stag. The additional words below route the remaining six phases.
```

### 04:C357

Wait for the pre-motion marker and switch to the air descriptor.

```asm
; Source    M   X   Instruction       Interpretation
04:C357   8   8   BIT $0F           ; BIT takes N from the previous selector flags. The freshly prepared jump falls through here.
04:C359   8   8   BPL $04:C36E      ; Without the terminal flag only the selector ticks.
04:C35B   8   8   LDA #$04
04:C35D   8   8   STA $03           ; Offset four begins moving on the next visit.
04:C35F   8   8   LDA #$0C
04:C361   8   8   JSL $08C690       ; Select script twelve for flight.
04:C365   8   8   REP #$20          ; Widen A for the DBR-relative descriptor.
04:C367  16   8   LDA #$D04E
04:C36A  16   8   STA $20           ; Air contact uses the new word even before the first displacement.
04:C36C  16   8   SEP #$20
04:C36E   8   8   JSL $08C673       ; Advance once. The transition call also ticks the air script.
04:C372   8   8   RTS               ; Return to the combat caller in M8/X8.
```

### 04:C373

Integrate ascent and choose the type of wall turn.

```asm
; Source    M   X   Instruction       Interpretation
04:C373   8   8   JSL $00D98D       ; Subtract gravity before updating the fractional position.
04:C377   8   8   JSL $08CD5E       ; Correct the position and return flags at +$2B.
04:C37B   8   8   LDA $2B
04:C37D   8   8   AND #$03          ; Test either side. A floor flag alone does not enter landing from this phase.
04:C37F   8   8   BEQ $04:C3B1
04:C381   8   8   LDA #$06
04:C383   8   8   STA $03           ; Tentatively select the upward turn.
04:C385   8   8   LDA #$0D
04:C387   8   8   JSL $08C690       ; Set the wall script before testing height.
04:C38B   8   8   REP #$20          ; Word comparisons use integer coordinates after terrain resolution.
04:C38D  16   8   LDA $08
04:C38F  16   8   SEC
04:C390  16   8   SBC #$0040
04:C393  16   8   CMP $1E78         ; Compare Y minus 64 with the requested minimum, independent of current scroll.
04:C396  16   8   BMI $04:C3A3      ; BMI sees N, so equality continues to the second test in these rooms.
04:C398  16   8   LDA $09E0
04:C39B  16   8   SEC
04:C39C  16   8   SBC $08           ; Compute player Y minus corrected body Y.
04:C39E  16   8   CMP #$0080
04:C3A1  16   8   BMI $04:C3AF      ; A gap below 128 retains ascent. This path reaches $C3AF with M16.
04:C3A3  16   8   SEP #$20
04:C3A5   8   8   LDA #$0A
04:C3A7   8   8   STA $03           ; Otherwise choose the turn that begins a drop.
04:C3A9   8   8   LDA #$0D
04:C3AB   8   8   JSL $08C690       ; Reselect the same wall script. Both calls precede a single tick.
04:C3AF   8   8   SEP #$20          ; The drop path already returned to M8. SEP normalizes the M16 path too.
04:C3B1   8   8   JSL $08C673       ; Advance wall or air once.
04:C3B5   8   8   RTS               ; Return with no change to velocity during the wait.
```

### 04:C3B6

Reverse the saved horizontal velocity and resume ascent.

```asm
; Source    M   X   Instruction       Interpretation
04:C3B6   8   8   BIT $0F           ; Poll the wall marker before ticking.
04:C3B8   8   8   BPL $04:C3DD
04:C3BA   8   8   LDA #$04
04:C3BC   8   8   STA $03           ; Select moving substep four for next time.
04:C3BE   8   8   LDA #$0C
04:C3C0   8   8   JSL $08C690       ; Resume the air script.
04:C3C4   8   8   LDA $11
04:C3C6   8   8   EOR #$40          ; Toggle horizontal flip, leaving the other seven bits intact.
04:C3C8   8   8   STA $11
04:C3CA   8   8   REP #$20
04:C3CC  16   8   LDA $37           ; Read the signed saved velocity. The complement and increment negate a word.
04:C3CE  16   8   EOR #$FFFF
04:C3D1  16   8   INC A
04:C3D2  16   8   STA $37           ; Store the result both as the next saved speed and as active horizontal speed.
04:C3D4  16   8   STA $1A
04:C3D6  16   8   LDA #$0600
04:C3D9  16   8   STA $1C           ; Rebound upward at six pixels before the next gravity step.
04:C3DB  16   8   SEP #$20
04:C3DD   8   8   JSL $08C673       ; Advance once even after switching back to air.
04:C3E1   8   8   RTS               ; Return with byte widths restored.
```

### 04:C3E2

Integrate the drop, limit future velocity, then accept a landing.

```asm
; Source    M   X   Instruction       Interpretation
04:C3E2   8   8   JSL $00D98D       ; Apply gravity and integrate before the speed limit.
04:C3E6   8   8   JSL $08CD5E       ; Return the contact flags for the completed movement.
04:C3EA   8   8   REP #$20
04:C3EC  16   8   LDA #$FA00
04:C3EF  16   8   CMP $1C           ; N of $FA00 minus the signed upward speed skips the clamp if falling more slowly.
04:C3F1  16   8   BMI $04:C3F5
04:C3F3  16   8   STA $1C           ; Store -1536/256 for this and faster downward velocities. The displacement is already committed.
04:C3F5  16   8   SEP #$20
04:C3F7   8   8   LDA $2B
04:C3F9   8   8   AND #$04          ; Test floor first. A simultaneous wall cannot override it.
04:C3FB   8   8   BEQ $04:C409
04:C3FD   8   8   LDA #$0C
04:C3FF   8   8   STA $03           ; Enter the landing marker wait.
04:C401   8   8   LDA #$10
04:C403   8   8   JSL $08C690       ; Select script sixteen.
04:C407   8   8   BRA $04:C419      ; Skip the wall test and join the common tick.
```

### 04:C409

Choose a descending turn when a side blocks the drop.

```asm
; Source    M   X   Instruction       Interpretation
04:C409   8   8   LDA $2B           ; Reload terrain only on a floor miss.
04:C40B   8   8   AND #$03
04:C40D   8   8   BEQ $04:C419      ; Both side bits clear leaves the current phase unchanged.
04:C40F   8   8   LDA #$0A
04:C411   8   8   STA $03           ; Set substep ten to bounce into another drop.
04:C413   8   8   LDA #$0D
04:C415   8   8   JSL $08C690       ; Select the wall animation.
04:C419   8   8   JSL $08C673       ; Advance exactly once on all three routes.
04:C41D   8   8   RTS               ; Return without integrating again.
```

### 04:C41E

Reverse on the marker and restart downward movement at zero vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
04:C41E   8   8   BIT $0F           ; Check terminal bit seven before advancing.
04:C420   8   8   BPL $04:C442
04:C422   8   8   LDA #$08
04:C424   8   8   STA $03           ; Substep eight is shared by wall jump and wall rise.
04:C426   8   8   LDA #$0C
04:C428   8   8   JSL $08C690       ; Select air even though descent starts with zero vertical speed.
04:C42C   8   8   LDA $11
04:C42E   8   8   EOR #$40          ; Toggle the horizontal flip.
04:C430   8   8   STA $11
04:C432   8   8   REP #$20
04:C434  16   8   LDA $37           ; Negate the copied jump speed as a word, including after a stationary rise.
04:C436  16   8   EOR #$FFFF
04:C439  16   8   INC A
04:C43A  16   8   STA $37
04:C43C  16   8   STA $1A           ; Set the active copy.
04:C43E  16   8   STZ $1C           ; Cancel vertical motion. Gravity starts the drop on the next visit.
04:C440  16   8   SEP #$20
04:C442   8   8   JSL $08C673       ; Tick wall or air once.
04:C446   8   8   RTS               ; Return to the post-action tail.
```

### 04:C447

Leave landing for a fresh decision.

```asm
; Source    M   X   Instruction       Interpretation
04:C447   8   8   BIT $0F           ; Poll the old land marker.
04:C449   8   8   BPL $04:C44F
04:C44B   8   8   STZ $02           ; Clear both action and phase only when terminal. Combat mode remains two.
04:C44D   8   8   STZ $03
04:C44F   8   8   JSL $08C673       ; The landing script still ticks on exit.
04:C453   8   8   RTS               ; The random decision waits until the next dispatch.
```

## Sources

- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/bosses/review/X2-FlameStag.md`
- `docs/bosses/review/flame-stag/Timing.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs`
- `XSharp.Tests/X2FlameStagTerrainTests.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `tools/parity/test_x2_bank04_stag_jump.py`

## Open questions

- Follow $00:D211 with D=$0D18 through each real placement, the normal foreground, a fixed player and camera, loader completion after admission, command stubs and queue drains. Count one from the first combat dispatch after the refill. No other actor updates are needed for these body traces. With player (3384,671), top 480 and scroll X 3328, stage 04 walls occur on 27,72,117,162. The first two continue ascending. Land on 199 at (3403.5,663.25), idle action on 230 and dash choice on 231 for draw eight. With player (1352,1455), top 1264 and scroll X 1280, stage 12 walls occur on 19,59,99,139,179. Land on 203 at (1385,1447.75), idle on 234 and powered grab on 235 for the same draw.
- At the wall both Y minus the requested minimum below 64, and player Y minus body Y at least 128, force descent. The first condition short-circuits. At equality 64 with a gap of 127 the boss turns upward. A floor corner while ascending still takes the wall. On descent a floor with either side bit enters landing instead of another turn. Tests retain fractional Y with input speeds -1537, -1536 and -1535 after gravity. The terrain routine sees the unconstrained step before the speed clamp.
- The opener at $04:C33A tests the reversal word but clears only the low byte. Synthetic +$3F=1 at combat entry reverses the opening direction and remains active for another setup. The same two room controls now land on 190 at (3494.5,663.5) and 210 at (1409,1447.5). FlameStagControl.Jump consumes a boolean once. The clean-slot control agrees with its direction rule. No ordinary placement route with +$3F nonzero at entry has been demonstrated.
- The final decision matrix checks six combinations across all 16 draws. After masking HP, 15 writes the powered latch and 16 preserves it. Height difference 56 overrides power, zero visibility overrides height and forced jump overrides visibility. Even the forced row consumes a draw. The tests pin the entire 80-byte DBR-relative table without duplicating the setup and choice logic of x2-flame-stag.
