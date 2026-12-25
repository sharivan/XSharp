# X1 — Storm Eagle flight, repeat targeting and return

Static X1 USA analysis. The combat caller indexes the dive handler with offset 2. Byte immediates at $87:D99A and $87:DB44 and the adjacent LDX/STX pairs at $87:DC61 establish M8/X8 at entry and X8 across REP #$20. The climb moves before testing its integer height. A repeat resets only integer Y to camera top minus 48, consumes one pending pass at the next entry and moves up 1.5 again on the following climb before sampling a fresh target. Thus the new aim uses top minus 50 for a retained fraction below one half or top minus 49 otherwise, assuming a fixed camera. For every possible retained fraction this repeat takes 81 diagonal updates to reach the lower threshold. A dive starting at exactly top minus 48 takes 80. The diagonal adds X and subtracts Y velocity, whereas the final return updates Y alone. The controller models these phases and keeps stored horizontal speed through the return.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Storm Eagle direct page | +$01 | 1 | Body dispatch byte offset. Value 4 selects combat. | `87:D85C`, `87:D99C` |
| Storm Eagle direct page | +$02 | 1 | Attack table byte offset. Values 0, 2, 4 and 6 select wind, dive, tornado and egg. | `87:D99E`, `87:D9A5`, `87:DE1F`, `87:DE3A` |
| Storm Eagle direct page | +$03 | 1 | Dive phase offset. The sequence is entry, climb, diagonal, wait, vertical return and hover at even offsets 0 through 10 decimal. | `87:DB33`, `87:DB46`, `87:DBC9`, `87:DC07`, `87:DC35`, `87:DC43`, `87:DC63`, `87:DE3C` |
| Storm Eagle direct page | +$04 | 3 | Horizontal position with fraction first, followed by a little-endian integer word at +$05. Targeting writes only that integer. | `87:DBAB`, `87:DBB9`, `82:820D`, `82:8211`, `82:821E`, `84:ACA8` |
| Storm Eagle direct page | +$07 | 3 | Vertical position with fraction first, followed by an integer word at +$08. Camera tests and integer resets ignore the fraction. | `87:DB8B`, `87:DB98`, `87:DBF6`, `87:DC1D`, `87:DC54`, `82:8265`, `82:8279`, `82:8227` |
| Storm Eagle direct page | +$11 | 1 | Bit 0 is cleared entering the dive and restored after the wait. Bit 6 is set when integer player X is at least actor X. | `87:DBD1`, `87:DC23`, `84:ACA0`, `84:ACB0` |
| Storm Eagle direct page | +$16 | 1 | Assembly identifier, $8A for the diagonal and $89 on repositioning. | `87:DBCD`, `87:DC27` |
| Storm Eagle direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update, added only in the diagonal phase here. | `87:DBBE`, `82:820F`, `82:8217` |
| Storm Eagle direct page | +$1C | 2 | Signed vertical velocity in 1/256 pixel per update, subtracted from position. XSharp stores the opposite Y sign. | `87:DB5D`, `87:DBC3`, `87:DC3D`, `82:8263`, `82:8225` |
| Storm Eagle direct page | +$2F | 1 | Airborne marker. Zero on entry selects the initial pose setup and is replaced with $FF. | `87:DB48`, `87:DB56` |
| Storm Eagle direct page | +$34 | 1 | Shared countdown in actor updates. Loaded with 40 below the screen or 24 at hover height. | `87:DC0B`, `87:DC10`, `87:DC67`, `87:DC74` |
| Storm Eagle direct page | +$36 | 1 | Passes still pending after the active pass is consumed. A single pass leaves zero. A new batch leaves 5 through 8. | `87:DB61`, `87:DB78`, `87:DB7A`, `87:DC31` |
| Storm Eagle direct page | +$38 | 1 | Pose selector mirror. Value 5 accompanies climb and return, value 2 accompanies the dive. | `87:DB4E`, `87:DBD5`, `87:DC2B` |
| Low WRAM | $0000 | 2 | Temporary signed height difference in integer pixels for aiming. Later the diagonal integrator reuses the low byte for sign extension. | `87:DB9A`, `87:DBA8`, `87:DBB6`, `82:822B`, `82:8232`, `82:8237` |
| Low WRAM | $0BAD | 2 | Integer player X at targeting and subsequent facing checks. | `87:DBA4`, `87:DBB2`, `84:ACA4` |
| Low WRAM | $0BB0 | 2 | Integer player Y sampled once when a climb qualifies for dive entry. | `87:DB94` |
| Low WRAM | $1E50 | 2 | Camera top in integer pixels, sampled separately for the climb, dive, wait exit and return. | `87:DB87`, `87:DBF9`, `87:DC16`, `87:DC57` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:D865` | `A1 D9` | `87` | `87:D9A1` | `87:D85E` | Body state 4 in the four-word table at $87:D861. |
| `87:DA24` | `33 DB` | `87` | `87:DB33` | `87:D9A7` | Attack offset 2 in the four-word program-bank call table at $87:DA22. |
| `87:DB38` | `44 DB` | `87` | `87:DB44` | `87:DB35` | Dive table at $87:DB38, byte offset 0 of six words, selects entry. |
| `87:DB3A` | `7D DB` | `87` | `87:DB7D` | `87:DB35` | Dive table at $87:DB38, byte offset 2 of six words, selects climb. |
| `87:DB3C` | `EC DB` | `87` | `87:DBEC` | `87:DB35` | Dive table at $87:DB38, byte offset 4 of six words, selects diagonal movement. |
| `87:DB3E` | `10 DC` | `87` | `87:DC10` | `87:DB35` | Dive table at $87:DB38, byte offset 6 of six words, selects offscreen wait. |
| `87:DB40` | `46 DC` | `87` | `87:DC46` | `87:DB35` | Dive table at $87:DB38, byte offset 8 of six words, selects vertical return. |
| `87:DB42` | `6C DC` | `87` | `87:DC6C` | `87:DB35` | Dive table at $87:DB38, byte offset 10 of six words, selects hover. |
| `87:DC79` | `1F DE` | `87` | `87:DE1F` | `87:DC78` | Direct near call when the hover countdown reaches zero. |
| `87:DB82` | `5D 82 82` | encoded | `82:825D` | `87:DB81` | Long call for vertical climb. |
| `87:DBF1` | `0A 82 82` | encoded | `82:820A` | `87:DBF0` | Long call for diagonal integration. |
| `87:DC47` | `5D 82 82` | encoded | `82:825D` | `87:DC46` | Long call for vertical descent. |
| `87:DBE8` | `9B AC 84` | encoded | `84:AC9B` | `87:DBE7` | Long call for climb and target facing. |
| `87:DC4F` | `9B AC 84` | encoded | `84:AC9B` | `87:DC4E` | Long call for return facing. |
| `87:DC71` | `9B AC 84` | encoded | `84:AC9B` | `87:DC70` | Long call for hover facing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:D85C

Select the high-level body update.

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01           ; Read a byte offset from the body slot.
87:D85E   8   8   JMP ($D861,X)     ; Use a word from the program bank. Offset 4 enters combat.
```

### 87:D992

Transfer from the introductory delay into combat.

```asm
; Source    M   X   Instruction       Interpretation
87:D992   8   8   DEC $34           ; Count down the release delay.
87:D994   8   8   BNE $87:D9A0      ; Keep the current body state until expiration.
87:D996   8   8   JSL $849FFE       ; Call the release helper before changing state.
87:D99A   8   8   LDA #$04
87:D99C   8   8   STA $01           ; Select combat for the next body dispatch.
87:D99E   8   8   STZ $02           ; Select action zero, initially wind.
87:D9A0   8   8   RTS
```

### 87:D9A1

Call one attack handler before checking animation cues.

```asm
; Source    M   X   Instruction       Interpretation
87:D9A1   8   8   LDA $33
87:D9A3   8   8   TSB $11           ; Merge the saved mask into the slot flags before the action.
87:D9A5   8   8   LDX $02           ; Read an even action offset, with 2 identifying the dive.
87:D9A7   8   8   JSR ($DA22,X)     ; Call the word selected from four entries at $87:DA22.
87:D9AA   8   8   JSR $DE3F         ; The selected handler returns here for cue processing.
87:D9AD   8   8   LDA #$07          ; Start the subsequent damage pass with row 7. The cooldown check lies outside this slice.
```

### 87:DB33

Dispatch one of six dive phases.

```asm
; Source    M   X   Instruction       Interpretation
87:DB33   8   8   LDX $03           ; Use the substate as a byte offset without scaling.
87:DB35   8   8   JMP ($DB38,X)     ; Jump through a program-bank word. Each phase returns to the outer combat caller.
```

### 87:DB44

Enter flight and decide how many passes remain.

```asm
; Source    M   X   Instruction       Interpretation
87:DB44   8   8   LDA #$02
87:DB46   8   8   STA $03           ; Set phase 2 now. Its first movement occurs on the next dispatch.
87:DB48   8   8   LDA $2F
87:DB4A   8   8   BNE $87:DB58      ; An already airborne actor skips the selector reset and still sets the climb speed.
87:DB4C   8   8   LDA #$05
87:DB4E   8   8   STA $38           ; Mirror selector 5 in the slot.
87:DB50   8   8   JSL $848F07       ; Initialize the flight pose.
87:DB54   8   8   LDA #$FF
87:DB56   8   8   STA $2F           ; Mark the actor airborne with $FF.
87:DB58   8   8   REP #$20
87:DB5A  16   8   LDA #$0180
87:DB5D  16   8   STA $1C           ; Store +$0180. The vertical integrator subtracts this value to climb 1.5 pixels.
87:DB5F  16   8   SEP #$20
87:DB61   8   8   LDA $36
87:DB63   8   8   BNE $87:DB7A      ; A nonzero remainder bypasses both length draws and consumes one pending pass.
87:DB65   8   8   JSL $849086       ; Draw once for a single pass versus a batch.
87:DB69   8   8   AND #$0F
87:DB6B   8   8   CMP #$04
87:DB6D   8   8   BCC $87:DB7C      ; Values 0 through 3 of the low nibble leave the zero remainder untouched.
87:DB6F   8   8   JSL $849086       ; Only values 4 through 15 trigger a second draw.
87:DB73   8   8   AND #$03
87:DB75   8   8   CLC
87:DB76   8   8   ADC #$06
87:DB78   8   8   STA $36           ; Store 6 through 9 total passes before accounting for the current one.
87:DB7A   8   8   DEC $36           ; Subtract the pass being started, leaving 5 through 8 on a newly drawn batch.
87:DB7C   8   8   RTS
```

### 87:DB7D

Climb first, test integer height and set up the positive-X path.

```asm
; Source    M   X   Instruction       Interpretation
87:DB7D   8   8   JSL $848EEA       ; Advance the current animation before climbing.
87:DB81   8   8   JSL $82825D       ; Subtract vertical speed from the fixed-point Y coordinate even on repeated passes.
87:DB85   8   8   REP #$20
87:DB87  16   8   LDA $1E50
87:DB8A  16   8   SEC
87:DB8B  16   8   SBC $08
87:DB8D  16   8   BMI $87:DBE5      ; A negative camera-top minus actor-Y difference skips targeting.
87:DB8F  16   8   CMP #$0030
87:DB92  16   8   BCC $87:DBE5      ; Also skip targeting if the nonnegative difference is below 48. There is no snap here.
87:DB94  16   8   LDA $0BB0
87:DB97  16   8   SEC
87:DB98  16   8   SBC $08
87:DB9A  16   8   STA $0000         ; Save integer player Y minus post-step actor Y in the shared scratch word.
87:DB9D  16   8   JSL $849086       ; Draw a direction with the accumulator wide. The random helper preserves the caller flags.
87:DBA1  16   8   LSR A
87:DBA2  16   8   BCC $87:DBB2      ; A zero low bit takes the negative-X branch.
87:DBA4  16   8   LDA $0BAD
87:DBA7  16   8   SEC
87:DBA8  16   8   SBC $0000
87:DBAB  16   8   STA $05           ; Odd draw places the integer X at player X minus the saved height. Fraction +$04 survives.
87:DBAD  16   8   LDA #$0400
87:DBB0  16   8   BRA $87:DBBE      ; Join the velocity write with +4 pixels per update.
```

### 87:DBB2

Set up the negative-X path.

```asm
; Source    M   X   Instruction       Interpretation
87:DBB2  16   8   LDA $0BAD
87:DBB5  16   8   CLC
87:DBB6  16   8   ADC $0000         ; Add the sampled height to player X.
87:DBB9  16   8   STA $05           ; Replace just the integer X word.
87:DBBB  16   8   LDA #$FC00        ; Select -4 pixels per update.
```

### 87:DBBE

Arm the diagonal motion and switch assembly and selector.

```asm
; Source    M   X   Instruction       Interpretation
87:DBBE  16   8   STA $1A           ; Store the signed horizontal speed from the chosen branch.
87:DBC0  16   8   LDA #$FC00
87:DBC3  16   8   STA $1C           ; Store -$0400 for Y. Subtraction moves the actor down four pixels.
87:DBC5  16   8   SEP #$20
87:DBC7   8   8   LDA #$04
87:DBC9   8   8   STA $03           ; The next dispatch enters diagonal movement, phase 4.
87:DBCB   8   8   LDA #$8A
87:DBCD   8   8   STA $16           ; Switch to assembly $8A.
87:DBCF   8   8   LDA #$01
87:DBD1   8   8   TRB $11           ; Clear flag bit 0 while leaving other bits intact.
87:DBD3   8   8   LDA #$02
87:DBD5   8   8   STA $38           ; Set selector 2.
87:DBD7   8   8   JSL $848F07       ; Start the dive animation.
87:DBDB   8   8   JSL $848FCA       ; Call the frame transfer service for the changed assembly.
87:DBDF   8   8   LDA #$0E
87:DBE1   8   8   JSL $8088A2       ; Request cue $0E on entry.
```

### 87:DBE5

Common climb exit after either threshold result.

```asm
; Source    M   X   Instruction       Interpretation
87:DBE5  16   8   SEP #$20          ; Both the wide comparison exits and the narrow setup path converge on SEP. Decode from the wide incoming edge.
87:DBE7   8   8   JSL $84AC9B       ; Refresh facing from integer positions after any X displacement.
87:DBEB   8   8   RTS
```

### 87:DBEC

Integrate a diagonal step and test for the bottom limit.

```asm
; Source    M   X   Instruction       Interpretation
87:DBEC   8   8   JSL $848EEA       ; Advance the dive pose.
87:DBF0   8   8   JSL $82820A       ; Apply both speed words. No floor probe occurs in this handler.
87:DBF4   8   8   REP #$20
87:DBF6  16   8   LDA $08
87:DBF8  16   8   SEC
87:DBF9  16   8   SBC $1E50
87:DBFC  16   8   BMI $87:DC0D      ; A negative integer actor-Y minus camera-top difference continues the dive.
87:DBFE  16   8   CMP #$0110
87:DC01  16   8   BCC $87:DC0D      ; Continue for heights below 272. Equality enters the wait without snapping Y.
```

### 87:DC03

Begin a forty-update wait below the camera.

```asm
; Source    M   X   Instruction       Interpretation
87:DC03  16   8   SEP #$20
87:DC05   8   8   LDA #$06
87:DC07   8   8   STA $03           ; Select phase 6.
87:DC09   8   8   LDA #$28
87:DC0B   8   8   STA $34           ; Set the shared timer to 40. Decrement starts at the next dispatch.
```

### 87:DC0D

Finish the diagonal update.

```asm
; Source    M   X   Instruction       Interpretation
87:DC0D  16   8   SEP #$20          ; Normalize both the 16-bit comparison exit and the 8-bit transition exit to M8.
87:DC0F   8   8   RTS
```

### 87:DC10

Wait below the camera, then reposition or start another pass.

```asm
; Source    M   X   Instruction       Interpretation
87:DC10   8   8   DEC $34           ; The wait performs no position integration.
87:DC12   8   8   BNE $87:DC45      ; While nonzero, return via the common RTS.
87:DC14   8   8   REP #$20
87:DC16  16   8   LDA $1E50
87:DC19  16   8   SEC
87:DC1A  16   8   SBC #$0030
87:DC1D  16   8   STA $08           ; Replace integer Y with camera top minus 48. Preserve +$07 and all of X.
87:DC1F  16   8   SEP #$20
87:DC21   8   8   LDA #$01
87:DC23   8   8   TSB $11           ; Restore flag bit 0.
87:DC25   8   8   LDA #$89
87:DC27   8   8   STA $16           ; Restore assembly $89.
87:DC29   8   8   LDA #$05
87:DC2B   8   8   STA $38           ; Restore selector 5 even when another pass is pending.
87:DC2D   8   8   JSL $848F07       ; Initialize the restored flight pose.
87:DC31   8   8   LDA $36
87:DC33   8   8   BEQ $87:DC38      ; A zero remainder enters the vertical return setup.
87:DC35   8   8   STZ $03           ; A remaining pass restarts at phase zero. That entry, then a separate climb update, precedes the next aim.
87:DC37   8   8   RTS
```

### 87:DC38

Set up a vertical return with the last horizontal speed retained.

```asm
; Source    M   X   Instruction       Interpretation
87:DC38   8   8   REP #$20
87:DC3A  16   8   LDA #$FF00
87:DC3D  16   8   STA $1C           ; Store -$0100. The Y-only integrator descends one pixel per update.
87:DC3F  16   8   SEP #$20
87:DC41   8   8   LDA #$08
87:DC43   8   8   STA $03           ; Select phase 8 without touching horizontal speed.
87:DC45   8   8   RTS               ; Also serves as the early return for a nonzero wait timer.
```

### 87:DC46

Descend until reaching the hover height.

```asm
; Source    M   X   Instruction       Interpretation
87:DC46   8   8   JSL $82825D       ; Update Y only. The stored X velocity remains unused.
87:DC4A   8   8   JSL $848EEA       ; Advance animation after movement on this phase.
87:DC4E   8   8   JSL $84AC9B       ; Face the player before the height test.
87:DC52   8   8   REP #$20
87:DC54  16   8   LDA $08
87:DC56  16   8   SEC
87:DC57  16   8   SBC $1E50
87:DC5A  16   8   BMI $87:DC69      ; Keep descending while the signed difference is negative.
87:DC5C  16   8   CMP #$0040
87:DC5F  16   8   BCC $87:DC69      ; A nonnegative difference below 64 also continues the return.
87:DC61  16   8   LDX #$0A
87:DC63  16   8   STX $03           ; Store phase $0A using the byte index register even though A is wide.
87:DC65  16   8   LDX #$18
87:DC67  16   8   STX $34           ; Set 24 hover updates without resetting either velocity word.
```

### 87:DC69

Exit the vertical return phase.

```asm
; Source    M   X   Instruction       Interpretation
87:DC69  16   8   SEP #$20          ; Restore the byte accumulator for the combat caller.
87:DC6B   8   8   RTS
```

### 87:DC6C

Hold position, update facing and choose the next action.

```asm
; Source    M   X   Instruction       Interpretation
87:DC6C   8   8   JSL $848EEA       ; Advance animation with no motion integration.
87:DC70   8   8   JSL $84AC9B       ; Refresh facing on each hover update.
87:DC74   8   8   DEC $34           ; Decrement the 24-update timer.
87:DC76   8   8   BNE $87:DC7B      ; Keep hovering when time remains.
87:DC78   8   8   JSR $DE1F         ; On expiration choose the next attack, leaving execution of its first handler for a later dispatch.
87:DC7B   8   8   RTS
```

### 87:DE1F

Choose a successor action using a descending row scan.

```asm
; Source    M   X   Instruction       Interpretation
87:DE1F   8   8   LDA $02
87:DE21   8   8   ASL A
87:DE22   8   8   CLC
87:DE23   8   8   ADC #$03          ; Compute the last index of a four-byte row as twice the action offset plus 3. Dive starts at index 7.
87:DE25   8   8   TAX
87:DE26   8   8   LDY #$03
87:DE28   8   8   JSL $849086       ; Draw once and use the low five bits.
87:DE2C   8   8   AND #$1F
87:DE2E   8   8   SEC
87:DE2F   8   8   SBC $D41B,X       ; With DBR $86 as in the encounter catalog, the dive row at $86:D41F is 4, 2, 10, 16 in forward order.
87:DE32   8   8   BCC $87:DE38      ; Unsigned borrow selects this action. From dive the first interval is egg, draws 0 through 15.
87:DE34   8   8   DEX
87:DE35   8   8   DEY
87:DE36   8   8   BNE $87:DE2E      ; Try tornado for 16 through 25 and dive for 26 through 27. Reaching Y zero selects wind for 28 through 31 without reading the weight at row index 0.
87:DE38   8   8   TYA
87:DE39   8   8   ASL A
87:DE3A   8   8   STA $02           ; Store twice the selected ordinal, the byte offset for the outer table.
87:DE3C   8   8   STZ $03           ; Reset the substate for the next action.
87:DE3E   8   8   RTS
```

### 82:825D

Apply signed Y velocity to the three-byte coordinate.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP               ; Preserve the incoming processor status.
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the speed from fraction and low integer byte together.
82:8265  16   8   STA $07           ; Save the low two bytes without losing the subtraction carry.
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; A negative speed needs an extension byte of $FF.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Propagate the borrow with a zero extension for nonnegative speed.
82:8271   8   8   STA $09           ; Finish the high integer byte.
82:8273   8   8   PLP               ; Restore M and X from the caller.
```

### 82:8274

Return from a nonnegative Y step.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; The climb invokes this helper in byte mode.
```

### 82:8275

Propagate the borrow for negative Y speed.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Subtract the negative sign extension with the carry from the low subtraction.
82:8279   8   8   STA $09           ; Commit the high integer byte.
82:827B   8   8   PLP               ; Restore caller status.
```

### 82:827C

Return from a negative Y step.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; The return phase calls with byte registers.
```

### 82:820A

Integrate the diagonal step with independent carry chains.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP
82:820B   8   8   REP #$21          ; Widen A and clear carry for X addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal speed to fraction and low X byte.
82:8211  16   8   STA $04           ; Commit the low X word.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use zero extension for nonnegative X speed, otherwise decrement zero to $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Commit the high X byte after adding sign extension and carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract Y speed with a fresh carry.
82:8227  16   8   STA $07           ; Save the low Y word.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Reuse the low scratch byte for the sign extension.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative Y speeds set scratch to $FF by decrementing zero.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Save the high Y byte after subtracting the extension and borrow.
82:823C   8   8   PLP               ; Restore the caller status.
```

### 82:823D

Return from a diagonal step.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Dive calls this service in byte mode.
```

### 84:AC9B

Set facing from unsigned integer X comparison.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear bit 6 without changing the other slot flags.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; Player X minus actor X leaves carry set at equality or when the player is farther right.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Rotate the comparison carry into bit 7 of a zero byte.
84:ACAF   8   8   LSR A
84:ACB0   8   8   TSB $11           ; After the shift, set bit 6 for right-facing, including equality.
84:ACB2   8   8   PLP               ; Restore caller status.
```

### 84:ACB3

Return after setting facing.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB3   8   8   RTL               ; All three reviewed flight callers enter in byte mode.
```

## Sources

- `docs/bosses/review/X1-StormEagle.md`
- `docs/bosses/encounters/X1-StormEagle.md`
- `MegaEDXCore/Research/mmx1-storm-eagle.json`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `XSharp.Tests/X1StormEagleControlTests.cs`

## Open questions

- This is a static review. Camera changes, slot scheduling, concurrent random draws and whole-scene timing have not been tested in an emulator.
- The encounter catalog supplies the data-bank assumption for the weights. The handler itself uses absolute indexed reads and does not establish DBR. Animation, transfer, audio and collision services are outside this review.
- The repeat test stops after re-entry. A useful further check would exercise the following aim at fractions below and at one half and compare the start X, direction draw and subsequent bottom threshold.
