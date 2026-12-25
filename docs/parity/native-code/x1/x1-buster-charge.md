# X1 — Buster countdown, release requests and weapon slot admission

In the local X1 image the player calls $81:97C8 at $81:8290 before action dispatch. With Shot continuously held and all gates open, update 1 seeds 180. Update 31 decrements twice to 149. Update 101 compares the old 80 and saves 79. Update 179 detects the new 1 only with the arm upgrade. Releasing after these milestones requests $02, $08 or $04 respectively, mapped by the base Buster to actor $01, $03 or $02. A request can still fail action, ownership, quota or physical slot checks. Model these stages separately in XSharp. The allocator returns Z set with a nonzero 16-bit slot address and the mapper returns Z clear on success even for projectile ID zero. The optional $1D secondary allocation comes after the main slot is active. Byte-sized player logic follows SEP #$30 and direct page $0BA8 at player entry. Data reads use the bank $86 layout, mirrored by $06, while indexed jump targets use the program bank.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Action byte. The exclusion routine compares seven values against this byte before creating a release request. | `81:829C`, `81:98D5` |
| Player direct page $0BA8 | +$0E | 1 | Visibility gate. Zero skips the palette tick but still reaches the input lock. | `81:97FD` |
| Player direct page $0BA8 | +$27 | 1 | Health byte. Zero freezes the entire charge routine. | `81:97CC` |
| Player direct page $0BA8 | +$33 | 1 | Weapon selector. Zero is the base Buster. The even value divided by two indexes the quota table. | `81:97D7`, `81:94CE`, `81:9A3F` |
| Player direct page $0BA8 | +$35 | 1 | Total player projectile ownership at $0BDD. Compared against +$67, separately from +$7D. | `81:93AB`, `81:93E6`, `81:A3FD`, `83:8D29` |
| Player direct page $0BA8 | +$37 | 1 | Current player input. Bit 6 is held Shot for all three phases. | `81:9840`, `81:984F`, `81:9880` |
| Player direct page $0BA8 | +$3B | 1 | New press flags in the example firing action. Bit 6 can fire when there is no pending request. | `81:8429` |
| Player direct page $0BA8 | +$3D | 1 | A nonzero byte suppresses activation after writing the marker but before incrementing player ownership. | `81:93E2` |
| Player direct page $0BA8 | +$57 | 1 | Unsigned countdown at $0BFF. Starts at 180. Phase 4 saturates at zero. | `81:984C`, `81:985F`, `81:98AE`, `81:98B2`, `81:98C7` |
| Player direct page $0BA8 | +$58 | 1 | Phase byte at $0C00. Offsets 0, 2 and 4 select the idle, warmup and active handlers. | `81:9835`, `81:9848`, `81:9869`, `81:98A4` |
| Player direct page $0BA8 | +$59 | 1 | Pending shot request. The firing path consumes it even on allocation failure. | `81:98A2`, `81:8425`, `81:94A5`, `81:9428` |
| Player direct page $0BA8 | +$5A | 1 | Palette countdown. Initialized from the tier and reloaded to two on expiry. | `81:9801`, `81:9807`, `81:9879`, `81:98D0` |
| Player direct page $0BA8 | +$5B | 1 | Release level and palette enable. Values 3, 2 and 1 select semi, ordinary full and upgraded charge. | `81:97F9`, `81:9877`, `81:989D`, `81:98CE` |
| Player direct page $0BA8 | +$67 | 1 | Active projectile quota. Initial value three. Can be refreshed from the weapon table. | `81:8237`, `81:9A46`, `81:93AD` |
| Player direct page $0BA8 | +$6E | 1 | Nonzero blocks the phase handler after the palette tick. | `81:9831` |
| Player direct page $0BA8 | +$7C | 1 | Nonzero cancels charge if the earlier ownership and health gates permit entry. | `81:97DB` |
| Player direct page $0BA8 | +$7D | 1 | Charged ownership at $0C25. Any nonzero value freezes charging and blocks requests above one in the mapper. | `81:97C8`, `81:94AD`, `81:A2DF`, `81:A400`, `83:8C54`, `83:8D2C` |
| Player direct page $0BA8 | +$82 | 1 | Palette pair offset in bytes. Toggle bit 1 to alternate 0 and 2 or 4 and 6. | `81:9809`, `81:982F`, `81:987B`, `81:98D2` |
| Player direct page $0BA8 | +$87 | 1 | Bit 6 marks an active charge cue. | `81:97EA`, `81:986D`, `81:9888` |
| Low WRAM | $1F0D | 1 | Firing marker. Cleared before the player call and set to actor ID plus one after mapping. | `80:D21C`, `81:93B1`, `81:93CC` |
| Low WRAM | $1F99 | 1 | Upgrade flags. Bit 1 allows non-Buster charging and the final held tier. | `81:97D0`, `81:98BC` |
| Weapon slot $1228 + $40 * i | +$00 | 2 | The allocator tests a zero word across offsets 0 and 1 for each of eight slots. Activation increments only the low byte. | `82:8343`, `81:93E8`, `81:9D4F` |
| Weapon slot $1228 + $40 * i | +$0A | 1 | Candidate projectile identity. Mapping writes this before the slot is active. The independent secondary uses $1D. | `81:94BC`, `81:94CB`, `81:952F`, `81:9D54` |
| ROM bank $86 | $BA71 | 5 | Level-to-request lookup, one byte per entry. Levels 0 through 4 map to $00, $04, $08, $02, $01. | `81:989F` |
| ROM bank $86 | $BA76 | 5 | First five actor IDs indexed by request shifted right once. Entries $00, $01, $02, $02, $03. No bounds guard here. | `81:94B9` |
| ROM bank $86 | $BAD2 | 8 | Four little-endian palette selector words $0136, $0000, $0138 and $0000. A zero word requests the weapon palette. | `81:980D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Long player update call after clearing the firing marker. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Second word in the two-entry player dispatch table at $819A. The live state uses byte offset 2. |
| `81:8291` | `C8 97` | `81` | `81:97C8` | `81:8290` | Near call before dispatching the current action. |
| `81:82A5` | `03 84` | `81` | `81:8403` | `81:829E` | Action $04 indexes the third little-endian word at $82A1. |
| `81:840A` | `25 84` | `81` | `81:8425` | `81:8405` | Substate 2 selects the second word at $8408. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Example firing path for action $04. |
| `81:983A` | `40 98` | `81` | `81:9840` | `81:9837` | Phase 0. First of three little-endian words spaced two bytes apart. |
| `81:983C` | `4F 98` | `81` | `81:984F` | `81:9837` | Phase 2. Warmup. |
| `81:983E` | `80 98` | `81` | `81:9880` | `81:9837` | Phase 4. Held or release processing. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Near call returning the release exclusion predicate in Z. |
| `81:98A7` | `85 9E` | `81` | `81:9E85` | `81:98A6` | Restore the ordinary palette after release. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Long call to the eight-slot weapon scan. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Near call to check charged ownership and map the request. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Conditional allocation helper after the primary actor is active. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Second call to the same weapon scan for the optional $1D actor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21C

Clear the per-pass firing marker.

```asm
; Source    M   X   Instruction       Interpretation
80:D21C   8   8   STZ $1F0D         ; Clear this before the player call later in the same update.
```

### 80:D22C

Enter the player routine.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Use the long call into bank $81.
```

### 81:812E

Establish the player entry mode.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP               ; Preserve caller flags and direct page.
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Set 8-bit accumulator and indexes.
81:8132   8   8   PEA $0BA8         ; Push the player base address as a word.
81:8135   8   8   PLD               ; Use $0BA8 for subsequent player-relative fields.
```

### 81:8160

Dispatch the player initialization or live update.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Use the player state directly as a byte offset.
81:8162   8   8   JSR ($819A,X)     ; The word at $81:819C selects the ordinary update for state $02.
```

### 81:8235

Set the initial active shot limit.

```asm
; Source    M   X   Instruction       Interpretation
81:8235   8   8   LDA #$03
81:8237   8   8   STA $67           ; Initialize the quota to three. Weapon selection can rewrite this field.
```

### 81:9A3F

Refresh the weapon quota.

```asm
; Source    M   X   Instruction       Interpretation
81:9A3F   8   8   LDA $33
81:9A41   8   8   LSR A             ; Convert the selected even weapon value to a byte index.
81:9A42   8   8   TAX
81:9A43   8   8   LDA $BAB8,X       ; The first byte at $86:BAB8 is $03 for the Buster.
81:9A46   8   8   STA $67           ; Replace the current quota.
```

### 81:8290

Advance charging before selecting the movement action.

```asm
; Source    M   X   Instruction       Interpretation
81:8290   8   8   JSR $97C8         ; Call the charge routine at $81:97C8 on this revision.
81:8293   8   8   JSR $9712
81:8296   8   8   JSR $9789
81:8299   8   8   JSR $9A66
81:829C   8   8   LDX $02           ; Read action after the intervening helpers.
81:829E   8   8   JMP ($82A1,X)     ; Action $04 selects $81:8403. Stop decoding at the inline table.
```

### 81:97C8

Separate the early freeze from cancellation.

```asm
; Source    M   X   Instruction       Interpretation
81:97C8   8   8   LDA $7D
81:97CA   8   8   BNE $81:97F8      ; Any outstanding charged ownership returns with all clocks untouched.
81:97CC   8   8   LDA $27
81:97CE   8   8   BEQ $81:97F8      ; Zero health returns before cancellation or palette processing.
81:97D0   8   8   LDA $1F99
81:97D3   8   8   BIT #$02
81:97D5   8   8   BNE $81:97DB      ; Arm upgrade bit set bypasses the non-Buster weapon check.
81:97D7   8   8   LDA $33
81:97D9   8   8   BNE $81:97E4      ; Without arms, a nonzero weapon selector cancels charging.
81:97DB   8   8   LDA $7C
81:97DD   8   8   BNE $81:97E4      ; A nonzero +$7C also cancels.
81:97DF   8   8   LDA $1F23
81:97E2   8   8   BEQ $81:97F9      ; With $1F23 clear, continue to the palette clock. Otherwise cancel.
81:97E4   8   8   BIT $87
81:97E6   8   8   BVC $81:97F2      ; Skip the stop request if bit 6 of +$87 is clear.
81:97E8   8   8   LDA #$40
81:97EA   8   8   TRB $87           ; Clear the charge cue flag.
81:97EC   8   8   LDA #$17
81:97EE   8   8   JSL $8088CD       ; Send command $17 to the shared cue handler.
81:97F2   8   8   STZ $58           ; Reset the dispatch phase but leave +$57 untouched.
81:97F4   8   8   STZ $5B           ; Discard the level.
81:97F6   8   8   STZ $5A           ; Clear the palette timer.
81:97F8   8   8   RTS
```

### 81:97F9

Advance the palette countdown before the input lock.

```asm
; Source    M   X   Instruction       Interpretation
81:97F9   8   8   LDA $5B
81:97FB   8   8   BEQ $81:9831      ; No palette tick at level zero.
81:97FD   8   8   LDA $0E
81:97FF   8   8   BEQ $81:9831      ; A hidden player skips this tick.
81:9801   8   8   DEC $5A           ; Decrement the byte timer when eligible.
81:9803   8   8   BNE $81:9831      ; Only expiry refreshes the palette.
81:9805   8   8   LDA #$02
81:9807   8   8   STA $5A           ; Reload two for subsequent alternations.
81:9809   8   8   LDX $82           ; Fetch the byte offset before widening both registers.
81:980B   8   8   REP #$30
81:980D  16  16   LDY $BAD2,X       ; Read a word from $86:BAD2 plus offset 0, 2, 4 or 6.
81:9810  16  16   BEQ $81:981B      ; Zero entries request the selected weapon palette instead.
81:9812  16  16   LDX #$0010
81:9815  16  16   JSL $828000       ; Apply the nonzero entry using X=$0010.
81:9819  16  16   BRA $81:9829      ; Both paths join at the mode reset.
```

### 81:981B

Build the ordinary palette selector.

```asm
; Source    M   X   Instruction       Interpretation
81:981B  16  16   LDA $33
81:981D  16  16   AND #$00FF        ; Keep only the weapon byte from the wide read.
81:9820  16  16   CLC
81:9821  16  16   ADC #$0100        ; Add $0100 to the zero-extended selector.
81:9824  16  16   TAY
81:9825  16  16   JSL $828011       ; Apply via the ordinary palette routine.
```

### 81:9829

Toggle the palette selector and dispatch the phase.

```asm
; Source    M   X   Instruction       Interpretation
81:9829  16  16   SEP #$30          ; Restore byte-sized A, X and Y after either palette path.
81:982B   8   8   LDA $82
81:982D   8   8   EOR #$02          ; Toggle bit 1 to alternate within the selected pair.
81:982F   8   8   STA $82           ; Store the next byte offset.
81:9831   8   8   LDA $6E
81:9833   8   8   BNE $81:97F8      ; A nonzero lock returns after the palette work and before the phase tick.
81:9835   8   8   LDX $58           ; Read phase 0, 2 or 4.
81:9837   8   8   JMP ($983A,X)     ; Jump through three 16-bit entries. X is already a byte offset.
```

### 81:9840

Start from held Shot without requiring a press edge.

```asm
; Source    M   X   Instruction       Interpretation
81:9840   8   8   LDA $37
81:9842   8   8   BIT #$40          ; Test bit 6 of held input.
81:9844   8   8   BEQ $81:984E      ; Leave idle unchanged when clear.
81:9846   8   8   LDA #$02
81:9848   8   8   STA $58           ; Select phase 2.
81:984A   8   8   LDA #$B4
81:984C   8   8   STA $57           ; Seed 180 without decrement on the first eligible held update.
81:984E   8   8   RTS
```

### 81:984F

Handle a release before the first charge tier.

```asm
; Source    M   X   Instruction       Interpretation
81:984F   8   8   LDA $37
81:9851   8   8   BIT #$40
81:9853   8   8   BNE $81:985F      ; Held input branches to the warmup countdown.
81:9855   8   8   STZ $58           ; Clear the phase without producing a release request.
81:9857   8   8   JSR $9E85         ; Restore the ordinary palette.
81:985A   8   8   STZ $5B           ; Clear level and timer.
81:985C   8   8   STZ $5A
81:985E   8   8   RTS
```

### 81:985F

Enter the first charge tier.

```asm
; Source    M   X   Instruction       Interpretation
81:985F   8   8   DEC $57           ; Decrement before comparing.
81:9861   8   8   LDA $57
81:9863   8   8   CMP #$96
81:9865   8   8   BNE $81:984E      ; Return unless the new value equals 150 on eligible held update 31.
81:9867   8   8   LDA #$04
81:9869   8   8   STA $58           ; Enter phase 4.
81:986B   8   8   LDA #$40
81:986D   8   8   TSB $87           ; Set the active cue flag.
81:986F   8   8   LDA #$03
81:9871   8   8   JSL $8088CD       ; Issue command $03.
81:9875   8   8   LDA #$03
81:9877   8   8   STA $5B           ; Level 3 identifies the semi-charged request.
81:9879   8   8   STA $5A           ; Set the first palette interval to three.
81:987B   8   8   STZ $82           ; Begin with palette offset zero.
81:987D   8   8   JSR $9E34         ; Try to start the charge effect. Return falls directly into the phase 4 handler for another decrement.
```

### 81:9880

Handle phase 4 input and translate release into a request.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held input skips the release logic.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87           ; Clear the active cue flag.
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD       ; Issue the stop command.
81:9890   8   8   JSR $98D5         ; Compare the action against the release exclusion list.
81:9893   8   8   BEQ $81:98A4      ; A match skips request creation but still resets charge.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; Normally +$7D was zero at entry. If still zero, retain the current level.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; The alternate nonzero ownership branch substitutes level 4.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; Use the level directly as a byte index into $86:BA71.
81:98A2   8   8   STA $59           ; Write a player request, not a weapon slot ID.
81:98A4   8   8   STZ $58           ; Reset phase on both accepted and rejected releases.
81:98A6   8   8   JSR $9E85         ; Restore the selected weapon palette.
81:98A9   8   8   STZ $5B           ; Discard the charge level.
81:98AB   8   8   STZ $5A           ; Discard the timer.
81:98AD   8   8   RTS
```

### 81:98AE

Distinguish pre-decrement and post-decrement thresholds.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; Stop at zero to avoid wrapping back to $FF.
81:98B2   8   8   DEC $57           ; Decrement memory while A still holds the previous count.
81:98B4   8   8   LDY #$00
81:98B6   8   8   LDX #$02
81:98B8   8   8   CMP #$50          ; Compare the old value to 80. On update 101 the stored value is already 79.
81:98BA   8   8   BEQ $81:98CE      ; Use level 2 and palette offset zero when equal.
81:98BC   8   8   LDA $1F99
81:98BF   8   8   BIT #$02
81:98C1   8   8   BEQ $81:98D4      ; Without arms no additional tier is available.
81:98C3   8   8   LDY #$04
81:98C5   8   8   LDX #$01
81:98C7   8   8   LDA $57           ; Reload the decremented value for the arm tier.
81:98C9   8   8   CMP #$01
81:98CB   8   8   BEQ $81:98CE      ; Update 179 reaches 1 and selects level 1 with palette offset 4.
81:98CD   8   8   RTS
```

### 81:98CE

Commit the new tier.

```asm
; Source    M   X   Instruction       Interpretation
81:98CE   8   8   STX $5B           ; Store the selected level.
81:98D0   8   8   STX $5A           ; Start this tier with a timer equal to its level.
81:98D2   8   8   STY $82           ; Select the first entry in the palette pair.
81:98D4   8   8   RTS
```

### 81:98D5

Return the action comparison in the zero flag.

```asm
; Source    M   X   Instruction       Interpretation
81:98D5   8   8   LDA $02           ; Read the current player action.
81:98D7   8   8   CMP #$0E
81:98D9   8   8   BEQ $81:98F1      ; The early returns preserve Z on a match with $0E, $16, $18, $22, $2E or $36.
81:98DB   8   8   CMP #$16
81:98DD   8   8   BEQ $81:98F1
81:98DF   8   8   CMP #$18
81:98E1   8   8   BEQ $81:98F1
81:98E3   8   8   CMP #$22
81:98E5   8   8   BEQ $81:98F1      ; This also excludes action $22 from release request generation.
81:98E7   8   8   CMP #$2E
81:98E9   8   8   BEQ $81:98F1
81:98EB   8   8   CMP #$36
81:98ED   8   8   BEQ $81:98F1
81:98EF   8   8   CMP #$42          ; Compare $42 last. RTS preserves the result even without another branch.
81:98F1   8   8   RTS
```

### 81:9E85

Restore the ordinary palette after release.

```asm
; Source    M   X   Instruction       Interpretation
81:9E85   8   8   REP #$31          ; Widen A and indexes and clear carry.
81:9E87  16  16   LDA $33
81:9E89  16  16   AND #$00FF
81:9E8C  16  16   ADC #$0100        ; Construct $0100 plus the selected weapon byte.
81:9E8F  16  16   TAY
81:9E90  16  16   JSL $828011       ; Request the normal palette.
81:9E94  16  16   SEP #$30          ; Return in byte mode.
81:9E96   8   8   RTS
```

### 81:8403

Dispatch action $04 by its substate.

```asm
; Source    M   X   Instruction       Interpretation
81:8403   8   8   LDX $03
81:8405   8   8   JMP ($8408,X)     ; Substate 2 selects $81:8425 through the second inline word.
```

### 81:8425

Example action accepting either a request or a fresh press.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; Any pending charge request skips the new-press check.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40          ; Otherwise inspect bit 6 of the press byte.
81:842D   8   8   BEQ $81:8434      ; Skip firing if the bit is clear.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Pass pose base $09 to this firing path.
```

### 81:93A8

Check player quota and search for a candidate projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the pose base for later use.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when the unsigned active count reaches or exceeds the selected limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject a second attempt while $1F0D is nonzero.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; The base Buster skips the selector-$08 exception.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426      ; Selector $08 has an extra charged-ownership guard.
81:93C0   8   8   JSL $82833E       ; Search the shared weapon slots. Both exits leave A 8-bit and indexes 16-bit.
```

### 82:833E

Find the first unused weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; Shown for the primary caller in byte mode. The secondary caller enters with X already wide. REP makes both paths M16/X16.
82:8340  16  16   LDX #$1228        ; Begin at $1228.
82:8343  16  16   LDA $0000,X       ; Read the first two bytes together. Either nonzero byte disqualifies this record.
82:8346  16  16   BEQ $82:833B      ; A zero word branches to the shared successful exit with X pointing at the candidate.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40 bytes.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The exclusive bound $1428 yields eight candidates ending at $13E8.
82:8351  16  16   BCC $82:8343      ; Try the next record only below the bound.
82:8353  16  16   SEP #$20          ; Narrow A only on exhaustion.
82:8355   8  16   LDA #$01          ; Return 1 with Z clear and X still 16-bit.
82:8357   8  16   RTL
```

### 82:833B

Return success from the shared slot scan.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 selects byte A and sets Z. X remains wide. The successful zero word read also left the hidden accumulator high byte zero.
82:833D   8  16   RTL
```

### 81:93C4

Map the candidate, then commit slot ownership.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A failed search has Z clear. Exit through the common request cleanup.
81:93C6   8  16   JSR $94A5         ; Map the request with X holding a free slot address.
81:93C9   8  16   BEQ $81:9426      ; A rejected request returns Z set. Successful mapping restores the slot to X with Z clear.
81:93CB   8  16   INC A             ; Increment the returned projectile ID to form a nonzero marker.
81:93CC   8  16   STA $1F0D         ; Write the marker before testing +$3D.
81:93CF   8  16   JSR $9FFA         ; The cue selector preserves the 16-bit candidate X.
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; Skip the stop command when bit 6 is clear.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87           ; Clear the charge cue latch.
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD       ; Issue command $17.
81:93E0   8  16   STZ $59           ; Consume the request.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero +$3D exits before either count is incremented.
81:93E6   8  16   INC $35           ; Increase total player ownership once.
81:93E8   8  16   INC $0000,X       ; Activate the candidate by incrementing its low header byte.
81:93EB   8  16   STZ $000B,X       ; Clear the slot variant.
81:93EE   8  16   JSR $9D3D         ; Attempt the extra actor only after this slot has been activated.
```

### 81:9426

Finish a firing attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Shown with X wide after allocation. Earlier byte-index exits join this same width reset.
81:9428   8   8   STZ $59           ; Clear the request even when allocation or mapping failed.
81:942A   8   8   RTS
```

### 81:94A5

Reject blocked charged requests.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Request zero bypasses the charged count check.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Request one also bypasses it.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Higher requests can proceed only with zero charged ownership.
81:94B1   8  16   LDA #$00          ; Return A zero and Z set on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Convert the request to the Buster projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the wide candidate address in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Halve the unsigned request with truncation.
81:94B8   8  16   TAX               ; The slot scan read a zero word on success, so B is zero when TAX transfers the full accumulator to X.
81:94B9   8  16   LDA $BA76,X       ; Read $86:BA76 at index 0 through 4 for the documented requests.
81:94BC   8  16   STA $000A,Y       ; Write the mapped actor into the inactive candidate.
81:94BF   8  16   BNE $81:94CE      ; Only actor zero can take the override.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE      ; The override requires +$55 nonzero.
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; It also requires +$63 zero.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Substitute actor $06 when both conditions hold.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; The Buster jumps straight to the success return. Nonzero selectors enter the separate ammunition path.
```

### 81:952F

Return the mapped actor and the restored slot index.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Return the slot actor byte in A.
81:9532   8  16   TYX               ; TYX updates Z from the nonzero slot address. Actor $00 therefore succeeds.
81:9533   8  16   SEP #$20          ; Ensure byte A without modifying the comparison result.
81:9535   8  16   RTS
```

### 81:9D3D

Attempt an independent secondary allocation for the upgraded wave.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Skip non-Buster selectors.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Only actor $02 qualifies.
81:9D48   8  16   PHX               ; Save the original 16-bit weapon index.
81:9D49   8  16   JSL $82833E       ; Rescan the same eight records with the primary slot already occupied.
81:9D4D   8  16   BNE $81:9D57      ; Failure bypasses secondary activation and does not undo the primary.
81:9D4F   8  16   INC $0000,X       ; Activate a second record without another increment of player +$35 here.
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; Assign actor $1D to the secondary slot.
81:9D57   8  16   PLX               ; Restore X to the primary slot on both paths.
81:9D58   8  16   RTS
```

### 81:A2DC

Account for a semi-charged projectile at initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:A2DC   8   8   JSR $A54C         ; Initialize the shot through the common gun helper.
81:A2DF   8   8   INC $0C25         ; Increment player +$7D only at projectile initialization.
```

### 81:A3FD

Retire a semi-charged projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:A3FD   8   8   DEC $0BDD         ; Decrease total ownership.
81:A400   8   8   DEC $0C25         ; Decrease charged ownership.
81:A403   8   8   JSL $8283A3       ; Release the actor record.
81:A407   8   8   RTS
```

### 83:8C4E

Account for an ordinary full charge.

```asm
; Source    M   X   Instruction       Interpretation
83:8C4E   8   8   LDA #$02
83:8C50   8   8   STA $01           ; Advance the projectile state to 2.
83:8C52   8   8   STA $30
83:8C54   8   8   INC $0C25         ; Increment the same charged ownership byte as the semi-charged shot.
```

### 83:8D29

Retire an ordinary full charge.

```asm
; Source    M   X   Instruction       Interpretation
83:8D29   8   8   DEC $0BDD         ; Decrease total ownership.
83:8D2C   8   8   DEC $0C25         ; Decrease charged ownership.
83:8D2F   8   8   JSL $8283A3       ; Release the actor record.
83:8D33   8   8   RTS
```

## Sources

- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-charge-admission-source.json`
- `docs/parity/x1-arm-buster-source.json`
- `XSharpShared/Engine/Players/X1/X1BusterChargeControl.cs`
- `XSharp.Tests/X1BusterChargeTests.cs`

## Open questions

- Static analysis of the SHA-1 pinned local ROM only. The later teleport section of docs/parity/x1-charge-admission.md uses different addresses. Its $81:8295 and $81:97D2 are not the call and entry on this image.
- Thresholds count eligible held updates from idle, excluding pauses and cancellations. No emulator observations, live timing, all-action admission checks or XSharp runtime validation were performed.
- The selected firing path is $81:93A8. Other poses, non-Buster ammunition, the meaning of +$3D, the source of +$55 and +$63, and the reachability of the level-4 fallback are outside this review.
- Data-bank $86 follows the existing player data layout and local table bytes. No complete trace of data-bank changes across interrupts or called helpers was performed. The additional $1D allocation does not establish its later lifetime or all ownership updates of wave children.
