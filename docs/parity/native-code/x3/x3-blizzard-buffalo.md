# X3 — Blizzard Buffalo grab, wall priority and contact damage after a slam

Static US X3 event $52 review. Action $0A dispatches six grab substates. A nonzero player HP byte and overlap at the moved origin bypass wall correction. During a hold, anchoring and escape precede terrain, so a simultaneous wall overrides escape. The four-count slam timer controls the substate. At expiry it branches past the damage reset used by the released run. Byte-wide action and marker operations use M8/X8 as supported by one-byte immediates, two-byte table offsets and paired REP/SEP. Positions and speed use M16 or X16 where marked. Absolute arena tables use the bank $06 data mapping from the existing X3 review.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Buffalo direct page | +$02 | 1 | Even action offset. $0A is the grab sequence and $02 is waiting. | `03:CA08`, `03:CEDB`, `03:CCE9` |
| Buffalo direct page | +$03 | 1 | Even grab substate offset from $00 through $0A. The wait action reuses it as a step counter. | `03:CC1E`, `03:CC35`, `03:CF91`, `03:CFD0`, `03:CFD2`, `03:CCA9`, `03:CCC7`, `03:CCEB` |
| Buffalo direct page | +$05 | 2 | Integer world X used for midpoint comparison and player anchoring. | `03:CF60`, `03:CF69`, `03:CFA0` |
| Buffalo direct page | +$08 | 2 | Integer world Y before terrain correction. | `03:CFA8` |
| Buffalo direct page | +$0F | 1 | Animation marker. Bit 7 permits transition out of startup or recovery. | `03:CC2F`, `03:CCD9` |
| Buffalo direct page | +$11 | 1 | Bit 6 selects rightward speed and the positive anchor. Reversal toggles the bit. | `03:CEC6`, `03:CF58`, `03:CF7E`, `03:CF96` |
| Buffalo direct page | +$1A | 2 | Signed 8.8 horizontal speed, negated as a full word on reversal. | `03:CECF`, `03:CF70`, `03:CF76` |
| Buffalo direct page | +$26 | 1 | Nominal contact damage. A slam writes 5, an escaped-run wall writes 3, and slam expiry jumps past that store. | `03:CCA1`, `03:CCC3`, `03:CB13`, `03:CB23`, `04:CD6E` |
| Buffalo direct page | +$2B | 1 | Either low side-contact bit is sufficient for a wall transition. | `03:CC6B`, `03:CC91`, `03:CCB7` |
| Buffalo direct page | +$39 | 1 | Shared byte timer. Counts up during carry, down from 4 during slam and down from 30 while waiting. | `03:CF88`, `03:CFBD`, `03:CFCB`, `03:CCA5`, `03:CCD4`, `03:CCE5`, `03:CB1D` |
| Buffalo direct page | +$3A | 1 | Reused escape credit, incremented on an edge. Failed windows clear it. Capture itself does not initialize it. | `03:CFBB`, `03:CFC5`, `03:CFCD` |
| Buffalo direct page | +$3B | 1 | Bit 7 suppresses passive contact during carry and the released run until a side hit. | `03:CC5D`, `03:CA1E`, `03:CC9D`, `03:CCBF` |
| Buffalo direct page | +$3D | 1 | Bit 1 set on run startup. Bits 0 and 1 cleared on recovery. | `03:CC39`, `03:CC77`, `03:CCCB` |
| Player slot $09D8 | +$05 | 2 | Integer world X written at $09DD. | `03:CFA5` |
| Player slot $09D8 | +$08 | 2 | Integer world Y written at $09E0. | `03:CFAE` |
| Player slot $09D8 | +$11 | 1 | Horizontal facing at $09E9, toggled along with the body on reversal. | `03:CF80`, `03:CF85` |
| Player slot $09D8 | +$27 | 1 | Raw HP byte at $09FF. Zero bypasses the capture attempt. | `03:CC49` |
| Player slot $09D8 | +$30 | 1 | Control byte at $0A08 written by capture, conditional release and the common hit path. | `04:D03C`, `04:D0CA`, `04:CD74` |
| Player slot $09D8 | +$3B | 1 | Mapped input edges at $0A13. Bit 7 counts toward escape once per held update. | `03:CFB4` |
| Player slot $09D8 | +$88 | 1 | Immunity byte at $0A60 cleared by capture and tested for passive damage. | `04:D03F`, `04:CB48` |
| Player slot $09D8 | +$A3 | 1 | Player request at $0A7B. Capture writes $96, permitted release writes $88. | `04:D044`, `04:D0CF` |
| Player slot $09D8 | +$A5 | 1 | Request flags at $0A7D. Bit 4 blocks release writes. Both request paths clear bit 7 when writing. | `04:D049`, `04:D0C3`, `04:D0D4` |
| ROM $06:EA9D | +$00 | 2 | Signed leftward anchor of -24 pixels. Facing supplies byte index 0. | `03:CFA2` |
| ROM $06:EA9D | +$02 | 2 | Signed rightward anchor of +24 pixels. Facing supplies byte index 2. | `03:CFA2` |
| ROM $06:EAA1 | +$00 | 2 | World X midpoint $1800 for the regular arena. | `03:CF62`, `03:CF6B` |
| ROM $06:EAA1 | +$02 | 2 | World X midpoint $0E00 for stage $0C. | `03:CF62`, `03:CF6B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:CAF1` | `C1 CE` | `03` | `03:CEC1` | `03:CAEA` | Choice $04 among six program-bank words, byte offsets $00..$0A. |
| `03:CA99` | `F9 CA` | `03` | `03:CAF9` | `03:CA0A` | Action $02 among eight program-bank words at $03:CA97. |
| `03:CAA1` | `1E CC` | `03` | `03:CC1E` | `03:CA0A` | Action $0A among eight program-bank words at $03:CA97. |
| `03:CC23` | `2F CC` | `03` | `03:CC2F` | `03:CC20` | Substate $00 selects startup. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC25` | `42 CC` | `03` | `03:CC42` | `03:CC20` | Substate $02 selects grab run. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC27` | `80 CC` | `03` | `03:CC80` | `03:CC20` | Substate $04 selects carrying. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC29` | `AC CC` | `03` | `03:CCAC` | `03:CC20` | Substate $06 selects released run. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC2B` | `D4 CC` | `03` | `03:CCD4` | `03:CC20` | Substate $08 selects slam. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC2D` | `D9 CC` | `03` | `03:CCD9` | `03:CC20` | Substate $0A selects recovery. Program-bank word at stride two, offsets $00..$0A. |
| `03:CC54` | `5C CC 04` | encoded | `04:CC5C` | `03:CC53` | Direct overlap before terrain correction. |
| `03:CC60` | `34 D0 04` | encoded | `04:D034` | `03:CC5F` | Player capture request. |
| `03:CC64` | `4D CF` | `03` | `03:CF4D` | `03:CC63` | Program-bank tail jump on capture. |
| `03:CC88` | `94 CF` | `03` | `03:CF94` | `03:CC87` | Position the held player. |
| `03:CC8B` | `B4 CF` | `03` | `03:CFB4` | `03:CC8A` | Check escape before testing the wall. |
| `03:CC8E` | `F7 C0 04` | encoded | `04:C0F7` | `03:CC8D` | Terrain correction and collision flags for the held run. |
| `03:CC98` | `C0 D0 04` | encoded | `04:D0C0` | `03:CC97` | Release request on slam. |
| `03:CFD5` | `C0 D0 04` | encoded | `04:D0C0` | `03:CFD4` | Release request on escape. |
| `03:CA2F` | `31 CB 04` | encoded | `04:CB31` | `03:CA2E` | Normal passive contact eligibility. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | The normal pass reuses the direct overlap helper. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Program-bank jump into the player damage path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:CA08

Run the selected action before weapon and player contact.

```asm
; Source    M   X   Instruction       Interpretation
03:CA08   8   8   LDX $02           ; Use the action byte as an offset in the eight-word program-bank table.
03:CA0A   8   8   JSR ($CA97,X)     ; Offset $0A selects $03:CC1E. Its tail jumps eventually return here.
03:CA0D   8   8   JSL $04CB74       ; Submit the post-action body to the weapon scan.
03:CA11   8   8   BMI $03:CA34      ; Negative result enters defeat handling at $03:CA34.
03:CA13   8   8   BEQ $03:CA1A      ; Zero continues into the ordinary contact gates.
03:CA15   8   8   JSR $CA5F         ; A surviving accepted hit takes the reaction path.
03:CA18   8   8   BRA $03:CA44      ; Skip ordinary contact and publish updated states.
```

### 03:CA1A

Gate passive damage using the updated carry bit.

```asm
; Source    M   X   Instruction       Interpretation
03:CA1A   8   8   LDA $27
03:CA1C   8   8   BEQ $03:CA34      ; Zero body HP enters defeat handling.
03:CA1E   8   8   LDA $3B
03:CA20   8   8   BMI $03:CA44      ; Suppress passive contact while $3B bit 7 remains set, including the released run.
03:CA22   8   8   LDA $09DA
03:CA25   8   8   CMP #$74
03:CA27   8   8   BEQ $03:CA44      ; Player state $74 suppresses this pass.
03:CA29   8   8   LDA $0A43
03:CA2C   8   8   BNE $03:CA44      ; A nonzero $0A43 also suppresses it.
03:CA2E   8   8   JSL $04CB31       ; Only now can the common player collision routine run.
03:CA32   8   8   BRA $03:CA44      ; Continue at state publication.
```

### 03:CAEA

Dispatch the chosen attack by even offset.

```asm
; Source    M   X   Instruction       Interpretation
03:CAEA   8   8   JMP ($CAED,X)     ; Offset $04 in the six-word table selects grab setup. The resulting action is $0A.
```

### 03:CEC1

Initialize the grab run without resetting either escape counter.

```asm
; Source    M   X   Instruction       Interpretation
03:CEC1   8   8   REP #$10          ; Switch Y to 16 bits to load the entire signed horizontal speed.
03:CEC3   8  16   LDY #$FD00
03:CEC6   8  16   LDA $11
03:CEC8   8  16   BIT #$40
03:CECA   8  16   BEQ $03:CECF      ; Keep $FD00 for left. Bit 6 set selects $0300 for right.
03:CECC   8  16   LDY #$0300
03:CECF   8  16   STY $1A           ; Store -3 or +3 pixels per update in signed 8.8 format.
03:CED1   8  16   SEP #$10          ; Restore byte indexes before selector setup.
03:CED3   8   8   LDA #$07
03:CED5   8   8   JSL $04B967       ; Start selector $07.
03:CED9   8   8   LDA #$0A
03:CEDB   8   8   STA $02           ; Choose grab action $0A.
03:CEDD   8   8   STZ $03           ; Start at substate zero. Neither $39 nor $3A is written here.
03:CEDF   8   8   RTS
```

### 03:CC1E

Dispatch six grab substates.

```asm
; Source    M   X   Instruction       Interpretation
03:CC1E   8   8   LDX $03           ; Read a byte offset without multiplying by two.
03:CC20   8   8   JMP ($CC23,X)     ; Jump through program-bank words at $03:CC23. No local range guard.
```

### 03:CC2F

Wait for the startup marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CC2F   8   8   LDA $0F
03:CC31   8   8   BPL $03:CC41      ; Return while marker bit 7 is clear.
03:CC33   8   8   LDA #$02
03:CC35   8   8   STA $03           ; Select the running substate $02.
03:CC37   8   8   LDA #$02
03:CC39   8   8   TSB $3D           ; Set helper flag bit 1 without clearing other bits.
03:CC3B   8   8   LDA #$08
03:CC3D   8   8   JSL $04B967       ; Select animation $08.
03:CC41   8   8   RTS
```

### 03:CC42

Try the player before the wall at the proposed position.

```asm
; Source    M   X   Instruction       Interpretation
03:CC42   8   8   JSL $02D78E       ; Apply stored velocity.
03:CC46   8   8   JSR $CDE0         ; Run the movement effect helper.
03:CC49   8   8   LDA $09FF         ; Test the raw HP byte without a low-seven-bit mask.
03:CC4C   8   8   BEQ $03:CC67      ; Zero goes directly to the wall probe.
03:CC4E   8   8   REP #$10          ; Use a 16-bit index for the player slot.
03:CC50   8  16   LDX #$09D8
03:CC53   8  16   JSL $04CC5C       ; Test body against $09D8 directly, bypassing the ordinary player damage gates.
03:CC57   8  16   SEP #$10          ; Restore byte indexes. SEP #$10 preserves the overlap carry.
03:CC59   8   8   BCC $03:CC67      ; Carry clear sends a miss to terrain correction.
03:CC5B   8   8   LDA #$80
03:CC5D   8   8   TSB $3B           ; Set the high bit to suppress ordinary damage.
03:CC5F   8   8   JSL $04D034       ; Request the captured player state.
03:CC63   8   8   JMP $CF4D         ; Tail jump to the facing decision. Success skips this update's wall probe.
```

### 03:CC67

Resolve terrain on a failed grab.

```asm
; Source    M   X   Instruction       Interpretation
03:CC67   8   8   JSL $04C0F7       ; Probe the moved body.
03:CC6B   8   8   LDA $2B
03:CC6D   8   8   BIT #$03
03:CC6F   8   8   BEQ $03:CC7F      ; Neither low contact bit set means continue running.
03:CC71   8   8   LDA #$0A
03:CC73   8   8   STA $03           ; A side hit starts recovery without a slam.
03:CC75   8   8   LDA #$03
03:CC77   8   8   TRB $3D           ; Clear the two low helper flags.
03:CC79   8   8   LDA #$09
03:CC7B   8   8   JSL $04B967       ; Select animation $09.
03:CC7F   8   8   RTS
```

### 03:CC80

Resolve held movement with wall contact taking precedence over escape.

```asm
; Source    M   X   Instruction       Interpretation
03:CC80   8   8   JSL $02D78E       ; Advance the body before positioning the player.
03:CC84   8   8   JSR $CDE0         ; Update the movement effect.
03:CC87   8   8   JSR $CF94         ; Write the held anchor before wall correction.
03:CC8A   8   8   JSR $CFB4         ; Sample escape. This can set $03 to $06 and request release.
03:CC8D   8   8   JSL $04C0F7       ; Run terrain correction even if escape succeeded.
03:CC91   8   8   LDA $2B
03:CC93   8   8   BIT #$03
03:CC95   8   8   BEQ $03:CCAB      ; No side bit preserves whichever substate the escape helper left.
03:CC97   8   8   JSL $04D0C0       ; Wall impact calls release, potentially twice in this dispatch.
03:CC9B   8   8   LDA #$80
03:CC9D   8   8   TRB $3B           ; Clear bit 7 so a later passive contact check is possible.
03:CC9F   8   8   LDA #$05
03:CCA1   8   8   STA $26           ; Set nominal body damage to 5. This does not subtract player HP.
03:CCA3   8   8   LDA #$04
03:CCA5   8   8   STA $39           ; Load the four-count slam pause.
03:CCA7   8   8   LDA #$08
03:CCA9   8   8   STA $03           ; Set $08, overriding $06 on simultaneous escape.
03:CCAB   8   8   RTS
```

### 03:CCAC

After escape, keep running until a wall, then restore damage.

```asm
; Source    M   X   Instruction       Interpretation
03:CCAC   8   8   JSL $02D78E       ; Move without anchoring the player.
03:CCB0   8   8   JSR $CDE0         ; Update the movement effect.
03:CCB3   8   8   JSL $04C0F7       ; Resolve terrain.
03:CCB7   8   8   LDA $2B
03:CCB9   8   8   BIT #$03
03:CCBB   8   8   BEQ $03:CCAB      ; Return via $03:CCAB while neither side bit is set.
03:CCBD   8   8   LDA #$80
03:CCBF   8   8   TRB $3B           ; Only at the wall does this path clear the carry gate.
03:CCC1   8   8   LDA #$03
03:CCC3   8   8   STA $26           ; Write 3 to $26 on released-run impact. Slam expiry skips this store.
03:CCC5   8   8   LDA #$0A          ; Shared recovery starts here, after the damage write.
03:CCC7   8   8   STA $03           ; Select recovery substate $0A.
03:CCC9   8   8   LDA #$03
03:CCCB   8   8   TRB $3D           ; Clear helper flags 0 and 1.
03:CCCD   8   8   LDA #$09
03:CCCF   8   8   JSL $04B967       ; Install selector $09. The selector helper at $04:B967..B9B1 does not write $26.
03:CCD3   8   8   RTS
```

### 03:CCD4

End the slam without the released-run damage write.

```asm
; Source    M   X   Instruction       Interpretation
03:CCD4   8   8   DEC $39           ; Decrement the four-count pause on subsequent updates.
03:CCD6   8   8   BEQ $03:CCC5      ; At zero branch to $03:CCC5, skipping the load at $03:CCC1 and store at $03:CCC3.
03:CCD8   8   8   RTS               ; Remain in slam while nonzero.
```

### 03:CCD9

Wait for the recovery marker before returning to the action delay.

```asm
; Source    M   X   Instruction       Interpretation
03:CCD9   8   8   LDA $0F
03:CCDB   8   8   BPL $03:CCED      ; Bit 7 clear keeps the recovery pose.
03:CCDD   8   8   LDA #$00
03:CCDF   8   8   JSL $04B967       ; Install selector zero.
03:CCE3   8   8   LDA #$1E
03:CCE5   8   8   STA $39           ; Start a 30-update wait.
03:CCE7   8   8   LDA #$02
03:CCE9   8   8   STA $02           ; Action $02 dispatches to $03:CAF9.
03:CCEB   8   8   STZ $03           ; Reset the substate. This path contains no store to $26.
03:CCED   8   8   RTS
```

### 03:CAF9

Check for a suspended wait.

```asm
; Source    M   X   Instruction       Interpretation
03:CAF9   8   8   LDA $09DA
03:CAFC   8   8   CMP #$74
03:CAFE   8   8   BNE $03:CB1D      ; Player state other than $74 goes to the delay countdown.
03:CB00   8   8   LDA $03
03:CB02   8   8   BEQ $03:CB11      ; The first suspended dispatch clears damage at $03:CB13.
03:CB04   8   8   DEC A
03:CB05   8   8   BNE $03:CB29      ; If the substate was not one, skip the selector change.
03:CB07   8   8   INC $03           ; Advance from one to two.
03:CB09   8   8   LDA #$00
03:CB0B   8   8   JSL $04B967       ; Return to selector zero.
03:CB0F   8   8   BRA $03:CB29      ; Skip the countdown.
```

### 03:CB11

Clear contact damage on the first suspended dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:CB11   8   8   INC $03           ; Remember the first suspended step.
03:CB13   8   8   STZ $26           ; Write zero to contact damage.
03:CB15   8   8   LDA #$0E
03:CB17   8   8   JSL $04B967       ; Install selector $0E.
03:CB1B   8   8   BRA $03:CB29      ; Skip the countdown.
```

### 03:CB1D

Restore contact damage when a normal wait expires.

```asm
; Source    M   X   Instruction       Interpretation
03:CB1D   8   8   DEC $39           ; Decrement the delay.
03:CB1F   8   8   BNE $03:CB29      ; While nonzero, skip the damage write and action reset.
03:CB21   8   8   LDA #$03
03:CB23   8   8   STA $26           ; Explicitly restore 3 at normal wait expiry.
03:CB25   8   8   STZ $02           ; Return to action selection.
03:CB27   8   8   STZ $03           ; Reset substate.
03:CB29   8   8   JSL $02E13F       ; Run the shared facing helper.
03:CB2D   8   8   RTS
```

### 03:CF4D

Choose the room midpoint and evaluate rightward capture.

```asm
; Source    M   X   Instruction       Interpretation
03:CF4D   8   8   LDX #$00
03:CF4F   8   8   LDA $1FAE
03:CF52   8   8   CMP #$0C
03:CF54   8   8   BNE $03:CF58      ; Stage $0C selects byte offset 2. All other stages use offset 0.
03:CF56   8   8   LDX #$02
03:CF58   8   8   LDA $11
03:CF5A   8   8   BIT #$40
03:CF5C   8   8   REP #$20          ; Switch A to word width without disturbing the facing test.
03:CF5E  16   8   BEQ $03:CF69      ; Facing left uses the complementary test at $03:CF69.
03:CF60  16   8   LDA $05
03:CF62  16   8   CMP $EAA1,X       ; Compare integer X against $06:EAA1 or $06:EAA3, containing $1800 and $0E00.
03:CF65  16   8   BPL $03:CF70      ; For arena coordinates, at or right of the midpoint turns a right-facing grab.
03:CF67  16   8   BRA $03:CF8A      ; Otherwise preserve facing and timer.
```

### 03:CF69

Evaluate leftward capture and reverse both actors if needed.

```asm
; Source    M   X   Instruction       Interpretation
03:CF69  16   8   LDA $05
03:CF6B  16   8   CMP $EAA1,X       ; Use the same midpoint table for left-facing capture.
03:CF6E  16   8   BPL $03:CF8A      ; Equality keeps leftward motion. Only a negative difference enters reversal here.
03:CF70  16   8   LDA $1A
03:CF72  16   8   EOR #$FFFF
03:CF75  16   8   INC A
03:CF76  16   8   STA $1A           ; Store two's complement of the full velocity word.
03:CF78  16   8   SEP #$20
03:CF7A   8   8   LDA $11
03:CF7C   8   8   EOR #$40
03:CF7E   8   8   STA $11           ; Toggle the body's horizontal facing bit.
03:CF80   8   8   LDA $09E9
03:CF83   8   8   EOR #$40
03:CF85   8   8   STA $09E9         ; Toggle the player's matching bit.
03:CF88   8   8   STZ $39           ; Only reversal clears the timer. The struggle count is untouched.
```

### 03:CF8A

Install the initial player anchor and enter the carry.

```asm
; Source    M   X   Instruction       Interpretation
03:CF8A  16   8   SEP #$20          ; SEP normalizes M to 8. The no-turn branch arrives with M16 and the turn falls through with M8.
03:CF8C   8   8   JSR $CF94         ; Anchor immediately on capture.
03:CF8F   8   8   LDA #$04
03:CF91   8   8   STA $03           ; Enter held substate $04.
03:CF93   8   8   RTS
```

### 03:CF94

Write player integer coordinates from the pre-correction body.

```asm
; Source    M   X   Instruction       Interpretation
03:CF94   8   8   LDY #$00
03:CF96   8   8   LDA $11
03:CF98   8   8   BIT #$40
03:CF9A   8   8   BEQ $03:CF9E      ; Facing left uses offset zero. Right selects offset two.
03:CF9C   8   8   LDY #$02
03:CF9E   8   8   REP #$21          ; REP #$21 clears carry and widens A for position arithmetic.
03:CFA0  16   8   LDA $05
03:CFA2  16   8   ADC $EA9D,Y       ; Read signed words -24 and +24 at $06:EA9D and $06:EA9F.
03:CFA5  16   8   STA $09DD         ; Store player integer X without touching the fractional byte.
03:CFA8  16   8   LDA $08
03:CFAA  16   8   SEC
03:CFAB  16   8   SBC #$0006        ; Subtract 6 from integer body Y.
03:CFAE  16   8   STA $09E0         ; Store player integer Y.
03:CFB1  16   8   SEP #$20          ; Restore byte A.
03:CFB3   8   8   RTS
```

### 03:CFB4

Sample jump edges before testing the escape window.

```asm
; Source    M   X   Instruction       Interpretation
03:CFB4   8   8   LDA $0A13
03:CFB7   8   8   BIT #$80
03:CFB9   8   8   BEQ $03:CFBD      ; Skip the increment if the mapped jump edge is absent.
03:CFBB   8   8   INC $3A           ; Credit this update before evaluating the threshold.
03:CFBD   8   8   INC $39           ; Increment the byte timer on every carry update.
03:CFBF   8   8   LDA $39
03:CFC1   8   8   CMP #$1E
03:CFC3   8   8   BMI $03:CFD8      ; BMI uses the sign of the 8-bit difference. In the normal window, values below 30 return.
03:CFC5   8   8   LDA $3A
03:CFC7   8   8   CMP #$05
03:CFC9   8   8   BPL $03:CFD0      ; Within the normal range, five or more credits trigger escape.
03:CFCB   8   8   STZ $39           ; Reset the window only on failure here.
03:CFCD   8   8   STZ $3A           ; Clear previous credit after a failed window.
03:CFCF   8   8   RTS
```

### 03:CFD0

Request release while retaining the body contact gate.

```asm
; Source    M   X   Instruction       Interpretation
03:CFD0   8   8   INC $03           ; Two increments change $04 to $06.
03:CFD2   8   8   INC $03
03:CFD4   8   8   JSL $04D0C0       ; Call the player release helper. This branch does not clear $3B bit 7.
03:CFD8   8   8   RTS
```

### 04:D034

Initialize the player capture request.

```asm
; Source    M   X   Instruction       Interpretation
04:D034   8   8   PHP
04:D035   8   8   SEP #$30          ; Force byte A and indexes inside the saved status.
04:D037   8   8   LDA #$08
04:D039   8   8   STA $0A07         ; Write 8 to the first player control byte.
04:D03C   8   8   STA $0A08         ; Write the same value to the next byte.
04:D03F   8   8   STZ $0A60         ; Clear the immunity byte tested by passive contact.
04:D042   8   8   LDA #$96
04:D044   8   8   STA $0A7B         ; Write request $96.
04:D047   8   8   LDA #$80
04:D049   8   8   TRB $0A7D         ; Clear only bit 7 of the player request flags.
04:D04C   8   8   PLP               ; Restore caller status.
```

### 04:D04D

Return from capture setup.

```asm
; Source    M   X   Instruction       Interpretation
04:D04D   8   8   RTL               ; Return to $03:CC63 with the grab caller's M8/X8.
```

### 04:D0C0

Conditionally post release without subtracting HP.

```asm
; Source    M   X   Instruction       Interpretation
04:D0C0   8   8   PHP
04:D0C1   8   8   SEP #$30          ; Use byte registers under saved status.
04:D0C3   8   8   LDA $0A7D
04:D0C6   8   8   BIT #$10
04:D0C8   8   8   BNE $04:D0D7      ; Bit 4 set skips every write in this helper.
04:D0CA   8   8   STZ $0A08         ; Clear the second control byte.
04:D0CD   8   8   LDA #$88
04:D0CF   8   8   STA $0A7B         ; Write request $88.
04:D0D2   8   8   LDA #$80
04:D0D4   8   8   TRB $0A7D         ; Clear flag bit 7, retaining other bits.
04:D0D7   8   8   PLP               ; Restore caller status.
```

### 04:D0D8

Return from the release request.

```asm
; Source    M   X   Instruction       Interpretation
04:D0D8   8   8   RTL               ; Both reviewed grab callers enter with byte registers.
```

### 04:CB31

Enter the common contact path.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Use 16-bit indexes for target slots.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Only a nonzero body HP byte proceeds to visibility.
04:CB37   8  16   JMP $CBBF         ; Zero HP takes the common alternate path.
```

### 04:CB3A

Check ordinary player eligibility and direct overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; A zero visibility byte skips the target.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero global gate also skips it.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; A nonzero $0A62 redirects to the alternate target path.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; A nonzero immunity byte redirects there too.
04:CB4D   8  16   LDX #$09D8
04:CB50   8  16   JSL $04CC5C       ; Use the same overlap helper as the grab, now after eligibility gates.
04:CB54   8  16   BCC $04:CB6F      ; No overlap returns without direct damage.
04:CB56   8  16   JMP $CD6A         ; Direct overlap dispatches the normal damage path.
```

### 04:CD6A

Read the current nominal damage for a direct hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read $26 after the body action.
04:CD70   8  16   BEQ $04:CD65      ; Reject zero.
04:CD72   8  16   BMI $04:CD65      ; Reject values with bit 7 set.
04:CD74   8  16   INC $0A08         ; Increment the player control byte.
04:CD77   8  16   INC $0A62         ; Increment the player contact gate.
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Copy positive damage to scratch for subsequent adjustments.
04:CD7F   8  16   STZ $0001         ; Clear the neighboring scratch byte. Final HP processing is outside this block.
```

## Sources

- `docs/bosses/review/X3-BlizzardBuffalo.md`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloContact.cs`
- `XSharp.Bosses.X3/BlizzardBuffalo.cs`
- `XSharp.Tests/X3BlizzardBuffaloControlTests.cs`

## Open questions

- BlizzardBuffaloControl.Advance calls RecoverGrab() for both ReleasedRun impact and Slam expiry. RecoverGrab sets ContactDamage = 3. X3BlizzardBuffaloControlTests.cs lines 253-258 also expect 3 after four updates. The ROM branches from $03:CCD6 to $03:CCC5 past the store at $03:CCC3. Recovery at $03:CCD9 enters the wait without writing $26, whereas managed Wait() also assigns 3. This qualifies the prior review's damage timing claim. Trace $26 on slam expiry, recovery completion, suspended wait and normal wait expiry.
- Retaining a nominal damage byte does not establish another hit or a 5 HP loss. Visibility, immunity, weapon results, alternate targets and subsequent damage processing can change the outcome. The alternate path at $04:CB59 is outside this review.
- Player release can skip its writes when $0A7D bit 4 is set. The source of that bit and player-side consumption timing are unresolved. No emulator, managed test or fight replay ran.
