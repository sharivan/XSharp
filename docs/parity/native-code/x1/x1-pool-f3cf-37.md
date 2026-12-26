# X1 — Armor capsule particle bursts, growth and deferred cleanup

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No static type 1 ID $37 placements were found. The capsule calls the emitter before decrementing each charge and recede timer. Starting with the verified initial counters, 255 charge and 128 recede calls give 78 and 20 burst opportunities. Charge expiry itself emits at stage 7. The final opportunity is on combined call 382. Each burst admits up to four slots and stops on failure. Horizontal placement and vertical motion consume separate draws in distinct actor contexts. With zero starting fraction and no coordinate wrap, the eight velocity rows and 2048 perturbations give 5 through 15 movement calls before a separate cleanup call.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current object direct page | +$00 | 1 | Activation byte. New allocations set it to 1. Only the ordinary pass necessarily dispatches that value. | `80:D363`, `80:D388`, `87:CE7D`, `82:839A` |
| Current object direct page | +$01 | 1 | Primary byte offset 0, 2 or 4. Reaching the target schedules removal rather than skipping the current movement. | `82:FA6A`, `82:FA77`, `82:FADF`, `82:839A` |
| Current object direct page | +$02 | 1 | Nested byte offset. Zero consumes the initial motion draw. Offset 2 continues movement. | `82:FA91`, `82:FAA0`, `82:839C` |
| Current object direct page | +$04 | 3 | Fractional X and integer word. Only the latter is written by the parent. The child has zero X velocity and acceleration. | `87:CEA8`, `82:820D`, `82:8211`, `82:821E` |
| Current object direct page | +$07 | 3 | Fractional Y followed by the little-endian integer word. The parent writes integer Y minus 24. The full 24-bit position is advanced in units of 1/256 pixel. | `87:CE91`, `82:FABE`, `82:FAD5`, `82:8223`, `82:8227`, `82:823A` |
| Current object direct page | +$0A | 1 | Small-pool selector $37, independent of IDs in the enemy pool. | `80:D36B`, `80:D392`, `87:CE82` |
| Current object direct page | +$0B | 1 | Growth stage inherited after adjustment by the emitter. Ordinary emission reaches 1 through 7. The table and managed constructor also support 0. | `87:CE87`, `82:FAAE`, `82:FAB0` |
| Current object direct page | +$0C | 2 | Unsigned integer stopping threshold equal to initial Y plus 40 modulo 65536. If it wraps below the initial Y, the first update schedules cleanup. | `82:FAC4`, `82:FAD7` |
| Current object direct page | +$0E | 1 | Bit 7 is cleared before ordinary actor dispatch and tested for a presentation-only call in the alternate pass. | `80:D369`, `80:D390`, `80:D39B` |
| Current object direct page | +$11 | 1 | Initial flags read from a fixed WRAM source. | `82:FA83` |
| Current object direct page | +$1A | 2 | Signed horizontal speed initialized to zero and unchanged by the zero horizontal acceleration. | `82:FA87`, `82:818B`, `82:8191`, `82:820F` |
| Current object direct page | +$1C | 2 | Signed upward speed. Base minus the low eleven random bits, reduced by 64 each update including the first. Negative values increase Y. | `82:FABC`, `82:817D`, `82:8183`, `82:8225` |
| Current object direct page | +$1E | 2 | Vertical and horizontal acceleration bytes respectively. The word $0040 sets 64 and 0. | `82:FA89`, `82:FAC9`, `82:8178`, `82:8186` |
| Data bank $86 | $E3EA | 16 | Eight signed little-endian words indexed by twice the stage. The values are -256, -256, -384, -512, -640, -768, -896 and -1024 in units of 1/256 pixel per update. | `82:FAB3`, `82:FAB5` |
| Capsule direct page | +$33 | 1 | Charge and recede durations, 255 and 128 calls respectively. Expiry still runs the emitter. | `87:CD2E`, `87:CD4E`, `87:CD58`, `87:CD70` |
| Capsule direct page | +$34 | 1 | Growth stage. Starts at 1. Charge saturates at 7 and recede at 1. No adjustment occurs until the burst-change counter expires. | `87:CD46`, `87:CE5D`, `87:CE85`, `87:CEB9`, `87:CEC6` |
| Capsule direct page | +$35 | 1 | Emitter call countdown. Reload 9 minus the stage before its adjustment. A failed reservation does not undo this reload. | `87:CD42`, `87:CE56`, `87:CE5F` |
| Capsule direct page | +$36 | 1 | Bursts remaining until stage adjustment. Initial 8, then 3 on growth or 1 on recession. The counter is carried across the phase switch. | `87:CD3E`, `87:CE61`, `87:CEBD`, `87:CECA` |
| Low WRAM | $0000 | 2 | Overlapping scratch. Initially the byte direction argument, later the X adjustment word and, on the child update, the vertical perturbation. | `87:CE53`, `87:CE65`, `87:CE9B`, `82:FAAB`, `82:FAB9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F43D` | `5E F5` | `80` | `80:F55E` | `80:D36F` | Ordinary pass, program-bank word at $80:F3CF plus 2 times $37. |
| `80:F43D` | `5E F5` | `80` | `80:F55E` | `80:D396` | Alternate high-bit pass reads the same word in program bank $80. |
| `82:FA6F` | `75 FA` | `82` | `82:FA75` | `82:FA6C` | Primary table offset zero initializes the particle. |
| `82:FA71` | `91 FA` | `82` | `82:FA91` | `82:FA6C` | Primary offset 2 continues the movement dispatcher. |
| `82:FA73` | `E6 FA` | `82` | `82:FAE6` | `82:FA6C` | Primary offset 4 enters deferred cleanup. |
| `82:FA9A` | `9E FA` | `82` | `82:FA9E` | `82:FA93` | Substate table offset zero seeds motion using one draw. |
| `82:FA9C` | `D3 FA` | `82` | `82:FAD3` | `82:FA93` | Substate offset 2 bypasses initialization and tests the old Y. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Call the presentation service without dispatching the controller. |
| `80:F55F` | `6A FA 82` | encoded | `82:FA6A` | `80:F55E` | Call the actor in bank $82 with D addressing a 32-byte slot. |
| `82:FA97` | `B4 80 82` | encoded | `82:80B4` | `82:FA96` | The motion path still requests presentation on the update that sets mode 4. |
| `82:FAA5` | `86 90 84` | encoded | `84:9086` | `82:FAA4` | Use the random helper with a wide accumulator. Its saved status restores M16/X8. |
| `82:FAD0` | `07 8F 84` | encoded | `84:8F07` | `82:FACF` | Select animation 3 once and fall through into the first movement test. |
| `82:FAE2` | `74 81 82` | encoded | `82:8174` | `82:FAE1` | Apply acceleration and motion even when cleanup has just been scheduled. |
| `82:FAE7` | `98 83 82` | encoded | `82:8398` | `82:FAE6` | Clear the slot through the common reset. This path makes no additional motion or presentation request. |
| `87:CD4C` | `53 CE` | `87` | `87:CE53` | `87:CD4B` | Supply zero to select the growth path. |
| `87:CD6E` | `53 CE` | `87` | `87:CE53` | `87:CD6D` | Pass nonzero to the same emitter. |
| `87:CE6B` | `B3 CE` | `87` | `87:CEB3` | `87:CE6A` | Increase the stage if it is below 7. |
| `87:CE70` | `C0 CE` | `87` | `87:CEC0` | `87:CE6F` | Call the decreasing-stage routine only when its counter expires. |
| `87:CE78` | `D3 82 82` | encoded | `82:82D3` | `87:CE77` | Search the $1928 pool. Return M8/X16 and set Z on a free slot, preserving the loop count in Y. |
| `87:CE95` | `86 90 84` | encoded | `84:9086` | `87:CE94` | Draw for horizontal placement only after the allocation succeeded. |
| `87:CD64` | `CD CE` | `87` | `87:CECD` | `87:CD63` | Request the incoming overlay. |
| `87:CD69` | `F3 CE` | `87` | `87:CEF3` | `87:CD68` | Tail-call the separate pulse service with X zero. |
| `87:CD99` | `F3 CE` | `87` | `87:CEF3` | `87:CD98` | Tail-call the pulse service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First record starts at $1928.
80:D360  16   8   TCD               ; Point D at this record.
80:D361  16   8   SEP #$30          ; Set A and both indices to byte widths.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip an empty activation byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the transient flags.
80:D36B   8   8   LDA $0A           ; Read the slot ID.
80:D36D   8   8   ASL A             ; Double to a directory byte offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; For ID $37, call the word at $80:F43D in the program bank.
80:D372   8   8   REP #$21          ; Reestablish word arithmetic and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08        ; Stop before $1D08, after 31 slots.
80:D37B  16   8   BCC $80:D360      ; Loop while below the exclusive bound.
80:D37D  16   8   SEP #$30          ; Restore byte widths on return.
80:D37F   8   8   RTS
```

### 80:D380

Alternative small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same pool start.
80:D385  16   8   TCD               ; Set D to the slot address.
80:D386  16   8   SEP #$30          ; Enter byte mode for each slot.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip empty records.
80:D38C   8   8   BPL $80:D39B      ; A nonnegative active byte follows a visibility-only branch here. A new capsule particle starts at 1.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 of the transient field.
80:D392   8   8   LDA $0A           ; Read the same local ID.
80:D394   8   8   ASL A             ; Double for a word offset.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative active bytes select the same directory.
80:D399   8   8   BRA $80:D3A3      ; Go to the increment path.
```

### 80:D39B

Visibility and slot advance in the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the visibility call unless +$0E has its high bit set.
80:D39F   8   8   JSL $8280B4       ; Call the presentation service without dispatching the controller.
80:D3A3   8   8   REP #$21          ; Reestablish word arithmetic and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Continue below $1D08.
80:D3AE  16   8   SEP #$30          ; Restore byte widths on exit.
80:D3B0   8   8   RTS
```

### 80:F55E

Bridge from ID $37 to the capsule particle.

```asm
; Source    M   X   Instruction       Interpretation
80:F55E   8   8   JSL $82FA6A       ; Call the actor in bank $82 with D addressing a 32-byte slot.
80:F562   8   8   RTS               ; Return to either small-pool scan.
```

### 82:FA6A

Select one of three lifecycle modes.

```asm
; Source    M   X   Instruction       Interpretation
82:FA6A   8   8   LDX $01           ; Read the byte offset from +$01.
82:FA6C   8   8   JMP ($FA6F,X)     ; Jump through three words beginning at $82:FA6F. Offsets 0, 2 and 4 mean initialization, motion and cleanup.
```

### 82:FA75

Initialize and fall through to motion.

```asm
; Source    M   X   Instruction       Interpretation
82:FA75   8   8   LDA #$02
82:FA77   8   8   STA $01           ; Set the next main mode to 2.
82:FA79   8   8   LDA #$02
82:FA7B   8   8   STA $12           ; Set the auxiliary byte to 2.
82:FA7D   8   8   STZ $18           ; Clear +$18.
82:FA7F   8   8   LDA $7F8325
82:FA83   8   8   STA $11           ; Copy flags from $7F:8325.
82:FA85   8   8   REP #$20
82:FA87  16   8   STZ $1A           ; Clear the entire horizontal speed word.
82:FA89  16   8   STZ $1E           ; Clear the two acceleration bytes together.
82:FA8B  16   8   SEP #$20
82:FA8D   8   8   LDA #$26
82:FA8F   8   8   STA $16           ; Store the selector context and continue without returning.
```

### 82:FA91

Select the movement substate and then present.

```asm
; Source    M   X   Instruction       Interpretation
82:FA91   8   8   LDX $02           ; Read offset 0 or 2 from +$02.
82:FA93   8   8   JSR ($FA9A,X)     ; Call the word at $82:FA9A plus this byte offset.
82:FA96   8   8   JML $8280B4       ; The motion path still requests presentation on the update that sets mode 4.
```

### 82:FA9E

Initialize vertical motion from the stage and a separate random word.

```asm
; Source    M   X   Instruction       Interpretation
82:FA9E   8   8   LDA #$02
82:FAA0   8   8   STA $02           ; Select substate 2 before the first integration.
82:FAA2   8   8   REP #$20
82:FAA4  16   8   JSL $849086       ; Use the random helper with a wide accumulator. Its saved status restores M16/X8.
82:FAA8  16   8   AND #$07FF        ; Retain eleven low bits, giving a subtraction from 0 through 2047.
82:FAAB  16   8   STA $0000         ; Save the perturbation in absolute scratch.
82:FAAE  16   8   LDA $0B
82:FAB0  16   8   AND #$00FF        ; Mask off adjacent +$0C from the word load to isolate the stage byte.
82:FAB3  16   8   ASL A             ; Double the stage for a word offset.
82:FAB4  16   8   TAX
82:FAB5  16   8   LDA $E3EA,X       ; With DBR $86 read the signed base velocity from $86:E3EA. The emitter bounds the stage, the child does not validate it.
82:FAB8  16   8   SEC
82:FAB9  16   8   SBC $0000         ; Subtract the perturbation in 16-bit arithmetic.
82:FABC  16   8   STA $1C           ; Store the signed upward velocity. Negative values move down.
82:FABE  16   8   LDA $08
82:FAC0  16   8   CLC
82:FAC1  16   8   ADC #$0028        ; Compute spawn integer Y plus 40 modulo 65536.
82:FAC4  16   8   STA $0C           ; Save the unsigned stopping threshold.
82:FAC6  16   8   LDA #$0040
82:FAC9  16   8   STA $1E           ; Set vertical acceleration $40 and horizontal acceleration zero in one word store.
82:FACB  16   8   SEP #$20
82:FACD   8   8   LDA #$03
82:FACF   8   8   JSL $848F07       ; Select animation 3 once and fall through into the first movement test.
```

### 82:FAD3

Compare the old integer Y, then move regardless of the comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:FAD3   8   8   REP #$20
82:FAD5  16   8   LDA $08
82:FAD7  16   8   CMP $0C           ; Compare current unsigned integer Y with the stored target before applying gravity.
82:FAD9  16   8   SEP #$20
82:FADB   8   8   BCC $82:FAE1      ; While below target skip changing the main mode.
82:FADD   8   8   LDA #$04
82:FADF   8   8   STA $01           ; Schedule mode 4 when already at or beyond target. Equality qualifies.
82:FAE1   8   8   JSL $828174       ; Apply acceleration and motion even when cleanup has just been scheduled.
82:FAE5   8   8   RTS               ; Return for the final presentation call.
```

### 82:FAE6

Retire on the next dispatched update.

```asm
; Source    M   X   Instruction       Interpretation
82:FAE6   8   8   JML $828398       ; Clear the slot through the common reset. This path makes no additional motion or presentation request.
```

### 87:CD28

Initialize the emitter stage and counters.

```asm
; Source    M   X   Instruction       Interpretation
87:CD28   8   8   LDA #$04
87:CD2A   8   8   STA $03           ; Start the charge phase.
87:CD2C   8   8   LDA #$FF
87:CD2E   8   8   STA $33           ; Set 255 updates before the receding phase.
87:CD30   8   8   LDA #$08
87:CD32   8   8   STA $38           ; Seed the separate pulse countdown.
87:CD34   8   8   STA $37           ; Set its companion byte to eight.
87:CD36   8   8   LDA #$03
87:CD38   8   8   STA $3A           ; Write 3 to the auxiliary field.
87:CD3A   8   8   STZ $39           ; Reset the adjacent field.
87:CD3C   8   8   LDA #$08
87:CD3E   8   8   STA $36           ; Initially allow eight burst intervals before changing growth stage.
87:CD40   8   8   LDA #$08
87:CD42   8   8   STA $35           ; Start with eight updates until the first allocation attempt.
87:CD44   8   8   LDA #$01
87:CD46   8   8   STA $34           ; Start at growth stage 1.
87:CD48   8   8   RTS
```

### 87:CD49

Run the emitter before testing charge expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:CD49   8   8   LDA #$00
87:CD4B   8   8   JSR $CE53         ; Supply zero to select the growth path.
87:CD4E   8   8   DEC $33           ; Decrement the phase counter after the emitter returns.
87:CD50   8   8   BNE $87:CD5B      ; A live counter skips the transition.
87:CD52   8   8   LDA #$06
87:CD54   8   8   STA $03           ; On expiry select the receding phase.
87:CD56   8   8   LDA #$80
87:CD58   8   8   STA $33           ; Load the next phase duration.
87:CD5A   8   8   RTS
```

### 87:CD6B

Supply the receding direction on the following phase.

```asm
; Source    M   X   Instruction       Interpretation
87:CD6B   8   8   LDA #$01
87:CD6D   8   8   JSR $CE53         ; Pass nonzero to the same emitter.
87:CD70   8   8   DEC $33           ; The phase timer is again decremented after the emission opportunity.
87:CD72   8   8   BNE $87:CD96      ; A nonzero result bypasses the final restoration sequence.
```

### 87:CE53

Test the burst interval before changing growth stage.

```asm
; Source    M   X   Instruction       Interpretation
87:CE53   8   8   STA $0000         ; Save the direction argument in absolute scratch.
87:CE56   8   8   DEC $35           ; Decrement the interval once per emitter call.
87:CE58   8   8   BNE $87:CEB2      ; A nonzero result returns before allocation or random draws.
87:CE5A   8   8   LDA #$09
87:CE5C   8   8   SEC
87:CE5D   8   8   SBC $34           ; Subtract the old stage from 9.
87:CE5F   8   8   STA $35           ; Store the next interval before any stage change.
87:CE61   8   8   DEC $36           ; Count down bursts until adjustment.
87:CE63   8   8   BNE $87:CE72      ; If adjustment is not due, emit with the existing stage.
87:CE65   8   8   LDA $0000
87:CE68   8   8   BNE $87:CE6F      ; Nonzero direction takes the decreasing path.
87:CE6A   8   8   JSR $CEB3         ; Increase the stage if it is below 7.
87:CE6D   8   8   BRA $87:CE72      ; Emit using the updated stage.
```

### 87:CE6F

Decrease if needed and allocate up to four particles.

```asm
; Source    M   X   Instruction       Interpretation
87:CE6F   8   8   JSR $CEC0         ; Call the decreasing-stage routine only when its counter expires.
87:CE72   8   8   REP #$10          ; Widen indices before the loop.
87:CE74   8  16   LDY #$0003        ; Use 3, 2, 1 and 0 as four attempts. These values are not copied to the stage byte.
87:CE77   8  16   JSL $8282D3       ; Search the $1928 pool. Return M8/X16 and set Z on a free slot, preserving the loop count in Y.
```

### 87:CE7B

Consume one horizontal draw per successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:CE7B   8  16   BNE $87:CEB0      ; A full pool ends the entire burst before an X draw.
87:CE7D   8  16   INC $0000,X       ; Reserve the selected slot by changing its activation byte from 0 to 1.
87:CE80   8  16   LDA #$37
87:CE82   8  16   STA $000A,X       ; Set ID $37.
87:CE85   8  16   LDA $34
87:CE87   8  16   STA $000B,X       ; Copy the current growth stage into child +$0B.
87:CE8A   8  16   REP #$21          ; Set word A and clear carry.
87:CE8C  16  16   LDA $08
87:CE8E  16  16   ADC #$FFE8
87:CE91  16  16   STA $0008,X       ; Write parent integer Y minus 24. There is no child fraction write here.
87:CE94  16  16   JSL $849086       ; Draw for horizontal placement only after the allocation succeeded.
87:CE98  16  16   AND #$001F        ; Keep five bits.
87:CE9B  16  16   STA $0000         ; Save the horizontal adjustment.
87:CE9E  16  16   LDA $05
87:CEA0  16  16   CLC
87:CEA1  16  16   ADC #$FFF0        ; Start at parent X minus 16.
87:CEA4  16  16   CLC
87:CEA5  16  16   ADC $0000         ; Add the saved value after a fresh carry clear.
87:CEA8  16  16   STA $0005,X       ; Write integer X in the inclusive range parent X minus 16 through plus 15.
87:CEAB  16  16   SEP #$20
87:CEAD   8  16   DEY               ; Decrement the wide loop index.
87:CEAE   8  16   BPL $87:CE77      ; Return for another search while nonnegative.
87:CEB0   8  16   SEP #$10          ; Restore byte indices.
87:CEB2   8   8   RTS               ; Return, including from the early interval test.
```

### 87:CEB3

Saturate the growing stage at 7.

```asm
; Source    M   X   Instruction       Interpretation
87:CEB3   8   8   LDA $34
87:CEB5   8   8   CMP #$07
87:CEB7   8   8   BEQ $87:CEBB      ; Equality to 7 suppresses the increment.
87:CEB9   8   8   INC $34           ; Increase by one otherwise.
87:CEBB   8   8   LDA #$03
87:CEBD   8   8   STA $36           ; Wait three burst intervals for the next adjustment.
87:CEBF   8   8   RTS
```

### 87:CEC0

Saturate the receding stage at 1.

```asm
; Source    M   X   Instruction       Interpretation
87:CEC0   8   8   LDA $34
87:CEC2   8   8   CMP #$01
87:CEC4   8   8   BEQ $87:CEC8      ; Equality to 1 suppresses the decrement.
87:CEC6   8   8   DEC $34           ; Decrease by one otherwise.
87:CEC8   8   8   LDA #$01
87:CECA   8   8   STA $36           ; Reload 1 so subsequent bursts can decrease once each.
87:CECC   8   8   RTS
```

### 82:82D3

Check the fixed small-slot pool for room.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Widen both A and indices.
82:82D5  16  16   LDX #$1928        ; Begin at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero initial word means activation and primary mode are both zero.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Add the $20-byte stride with carry clear.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Repeat before the exclusive end at $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; A nonzero byte signals exhaustion with Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Signal allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing X, which holds the child address.
82:833D   8  16   RTL
```

### 82:8174

Apply gravity before integrating the Y position.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Save status for the shared motion tail.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Keep only the low acceleration byte.
82:817D  16   8   SBC $1C           ; Subtract stored upward speed from acceleration.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; After complement and increment the stored speed is old speed minus 64.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Read the high acceleration byte, zero here.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; The same construction leaves horizontal speed unchanged at zero.
82:8193  16   8   BRA $82:820B      ; Enter the integration routine after its own PHP. Only one saved status is popped.
```

### 82:820B

Integrate two three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add X speed to fraction and the low integer byte.
82:8211  16   8   STA $04           ; Store the low word.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use zero sign extension for the nonnegative speed seen here.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate carry into the upper integer byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the updated upward velocity from fraction and low Y byte.
82:8227  16   8   STA $07           ; Save the low word.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Initialize the sign extension byte.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; A negative velocity takes the decrement to $FF.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Propagate the sign extension and borrow into the high Y byte.
82:823C   8   8   PLP               ; Restore status saved at $82:8174.
```

### 82:823D

Return to the movement test caller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return at M8/X8 for this particle path.
```

### 82:8398

Selective small-slot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activation and main mode as a word.
82:839C  16   8   STZ $02           ; Clear the substate and its neighbor.
82:839E  16   8   STZ $0E           ; Clear transient offsets $0E and $0F. Neither coordinate fraction is part of these clears.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 87:CD5B

Continue a nonterminal charge update.

```asm
; Source    M   X   Instruction       Interpretation
87:CD5B   8   8   LDA $33
87:CD5D   8   8   CMP #$14
87:CD5F   8   8   BNE $87:CD66      ; Skip the overlay request unless exactly 20 updates remain.
87:CD61   8   8   LDA #$00
87:CD63   8   8   JSR $CECD         ; Request the incoming overlay.
87:CD66   8   8   LDX #$00
87:CD68   8   8   JMP $CEF3         ; Tail-call the separate pulse service with X zero.
```

### 87:CD96

Continue a nonterminal receding update.

```asm
; Source    M   X   Instruction       Interpretation
87:CD96   8   8   LDX #$01          ; Set X to one.
87:CD98   8   8   JMP $CEF3         ; Tail-call the pulse service.
```

## Sources

- `docs/parity/x1-capsule-acquisition.md`
- `XSharp/Engine/Players/X1ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X1ArmorCapsuleParticleControl.cs`
- `XSharp/Engine/Players/X1CapsuleParticleData.g.cs`
- `XSharp.Tests/X1CapsuleParticleTests.cs`
- `docs/parity/native-code/x1/x1-event-0f.md`

## Open questions

- The managed constructor starts with a zero Y fraction. Neither the reviewed slot reset nor the parent coordinate writes explicitly resets that byte. For stage 1 and a perturbation of 65, starting at fraction 255 gives 14 motion calls instead of 15 at fraction zero. Actual reuse depends on other slot writers and scheduling.
- The growth code reaches 1 through 7 on this route. No claim is made that other emitters cannot request stage 0. The velocity read relies on the standard X1 data bank $86. The arithmetic checks do not reproduce global RNG interleaving, slot pressure or the host presentation pass. No builds, games or test projects were run.
