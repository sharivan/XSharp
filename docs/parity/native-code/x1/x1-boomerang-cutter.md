# X1 — Boomerang Cutter flight phases and vector commits

X1 US 1.0, weapon $0E. Count active motion calls after setup. Ordinary actor $0D enters phase 2 after movement 17. Its first turn changes the heading and scratch words only. Movement 18 remains horizontal, and movement 19 uses the first committed correction. Charged actor $16 moves ten times on its launch vector, then changes heading before each of 28 movements. Its phase 4 reuses the last vector from movement 38. The two controllers share the integrator but use different phase tables and velocity scales. Entry M8/X8 follows the recovered weapon dispatch convention, byte immediates and byte-sized fields. REP, SEP and saved status govern local width changes. The indexed vector reads assume DBR $86 as identified by the local source receipt. The first ordinary catch test occurs on movement 18, one call after the phase byte changes. XSharp checks Returning after Step and may therefore test overlap on movement 17.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blade direct page | +$01 | 1 | Lifecycle byte. Offsets 0 and 2 select initialization and active update. Offset 6 resumes activity and leaves +$02 intact. Offsets 4 and 8 share a cleanup target for each actor. | `82:83B0`, `82:83C1`, `82:8425`, `83:A1DB`, `83:A2BF` |
| Blade direct page | +$02 | 1 | Independent even offset into the flight table. Both actors use 0 for launch. Value 2 means ordinary steering or charged rotation. Only the charged table has a final straight phase 4. | `82:8429`, `82:8460`, `83:A2C1`, `83:A353`, `83:A380` |
| Blade direct page | +$04 | 3 | X in 16.8 pixels, fraction at +$04 and integer at +$05. A movement adds the signed velocity at +$1A. | `82:83FE`, `82:8211`, `82:821E` |
| Blade direct page | +$07 | 3 | Y in 16.8 pixels, fraction at +$07 and integer at +$08. A movement subtracts the signed value at +$1C. On successful return the separate displacement affects only the integer. | `82:8403`, `82:8227`, `82:823A`, `82:84CF` |
| Blade direct page | +$11 | 1 | Bit 6 selects the initial heading and ordinary speed sign. The ordinary setup copies bits 4 to 6 of player flags and forces the low mask $06. | `82:83CD`, `82:83E3`, `82:8405`, `83:A20E` |
| Blade direct page | +$1A | 2 | Signed horizontal 8.8 speed in pixels per active call. The ordinary first-turn helper never writes this field. | `82:8411`, `82:84A3`, `83:A229`, `83:A36F`, `82:820F` |
| Blade direct page | +$1C | 2 | Signed upward-positive vertical speed in 8.8 pixels per call, initially zero for ordinary launch. | `82:8413`, `82:84A8`, `83:A230`, `83:A376`, `82:8225` |
| Blade direct page | +$37 | 1 | Unsigned countdown in active calls. Ordinary starts at 17 then resets to 2. Charged starts at 10 then resets to 28 and stops at zero in phase 4. | `82:83E1`, `82:845A`, `82:8464`, `82:8479`, `82:847F`, `83:A20C`, `83:A34D`, `83:A357`, `83:A37A` |
| Blade direct page | +$38 | 1 | Heading index modulo 32. Cardinal headings 0, 8, 16 and 24 mean up, right, down and left. A heading change may precede an ordinary velocity change. | `82:83ED`, `82:8472`, `82:8486`, `82:8498`, `83:A21D`, `83:A363` |
| Ordinary blade direct page | +$39 | 1 | Refund suppression counter. Starts clear. Lifecycle 6 increments it. Only zero permits a refund after catch. | `82:83D1`, `82:8427`, `82:84D3` |
| Ordinary blade direct page | +$3A | 1 | Nonzero means an attached item and prevents checking player overlap for the ordinary return. | `82:83D3`, `82:84B7` |
| Charged blade direct page | +$0B | 1 | Per-blade heading offset. The leader uses zero and requests siblings in order 24, 16, 8. Each nonzero offset bypasses sibling allocation. | `83:A219`, `83:A25A`, `83:A292` |
| Charged blade direct page | +$39 | 1 | Sibling allocation countdown in heading steps. The same offset has a different meaning on ordinary blades. | `83:A27D`, `83:A290`, `83:A298` |
| Zero-page scratch, D = $0000 in $82:84F2 | +$00 | 4 | Two temporary signed words at $00 and $02. Each holds a sign mask before becoming a scaled component. The movement helper later reuses the low byte. | `82:8502`, `82:850A`, `82:851E`, `82:8532`, `82:84A0`, `82:84A5`, `82:822B` |
| X1 vector table, assumed DBR $86 | $EE37 + 4 * heading | 4 | 32 pairs of signed 16-bit words. Horizontal comes first, positive-up vertical second. Ordinary scaling is 2v + floor(v/4), charged scaling is 4v. | `82:84FC`, `82:8504`, `83:A224`, `83:A22B`, `83:A36A`, `83:A371` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:83B5` | `BF 83` | `82` | `82:83BF` | `82:83B2` | Offset 0 in the 5-word program-bank table. Initialize the actor. |
| `82:83B7` | `29 84` | `82` | `82:8429` | `82:83B2` | Offset 2 in the 5-word program-bank table. Update the current flight phase. |
| `82:83B9` | `E0 84` | `82` | `82:84E0` | `82:83B2` | Offset 4 in the 5-word program-bank table. Cleanup. |
| `82:83BB` | `21 84` | `82` | `82:8421` | `82:83B2` | Offset 6 in the 5-word program-bank table. Resume active flight after clearing +$30. |
| `82:83BD` | `E0 84` | `82` | `82:84E0` | `82:83B2` | Offset 8 in the 5-word program-bank table. Alias of the cleanup entry. |
| `82:8452` | `56 84` | `82` | `82:8456` | `82:842B` | Offset 0 in the 2-word program-bank table. Move first and prepare the outbound turn. |
| `82:8454` | `79 84` | `82` | `82:8479` | `82:842B` | Offset 2 in the 2-word program-bank table. Steer on alternate calls and then test return eligibility. |
| `83:A1E0` | `EA A1` | `83` | `83:A1EA` | `83:A1DD` | Offset 0 in the 5-word program-bank table. Initialize the actor. |
| `83:A1E2` | `C1 A2` | `83` | `83:A2C1` | `83:A1DD` | Offset 2 in the 5-word program-bank table. Update the current flight phase. |
| `83:A1E4` | `87 A3` | `83` | `83:A387` | `83:A1DD` | Offset 4 in the 5-word program-bank table. Cleanup. |
| `83:A1E6` | `BB A2` | `83` | `83:A2BB` | `83:A1DD` | Offset 6 in the 5-word program-bank table. Resume active flight after clearing +$30. |
| `83:A1E8` | `87 A3` | `83` | `83:A387` | `83:A1DD` | Offset 8 in the 5-word program-bank table. Alias of the cleanup entry. |
| `83:A347` | `4D A3` | `83` | `83:A34D` | `83:A2C3` | Offset 0 in the 3-word program-bank table. Launch timer and straight movement. |
| `83:A349` | `5E A3` | `83` | `83:A35E` | `83:A2C3` | Offset 2 in the 3-word program-bank table. Advance one heading before movement. |
| `83:A34B` | `59 A3` | `83` | `83:A359` | `83:A2C3` | Offset 4 in the 3-word program-bank table. Enter the launch handler at its movement call, skipping the countdown. |
| `82:8475` | `F2 84 82` | encoded | `82:84F2` | `82:8474` | Compute the initial biased vector in scratch only. |
| `82:8482` | `7C A0 84` | encoded | `84:A07C` | `82:8481` | Read integer blade and player coordinates and quantize the player direction. |
| `82:849B` | `F2 84 82` | encoded | `82:84F2` | `82:849A` | Compute a vector for the two following word stores. |
| `82:8457` | `0A 82 82` | encoded | `82:820A` | `82:8456` | Outbound movement before timer expiry. |
| `82:84AD` | `0A 82 82` | encoded | `82:820A` | `82:84AC` | Ordinary movement after the optional correction. |
| `83:A35A` | `0A 82 82` | encoded | `82:820A` | `83:A359` | Shared charged straight movement for phases 0 and 4. |
| `83:A383` | `0A 82 82` | encoded | `82:820A` | `83:A382` | Charged movement after one turn. |
| `83:A280` | `3E 83 82` | encoded | `82:833E` | `83:A27F` | Search the weapon slot pool for one sibling at a time. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:820A

Apply one movement to a 16.8 position using signed 8.8 components.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save caller status before changing widths.
82:820B   8   8   REP #$21          ; Select the 16-bit accumulator and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to the fraction and low integer byte.
82:8211  16   8   STA $04           ; Write the low word of X.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; If the horizontal speed is negative use $FF for the high-byte extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate the addition carry with sign extension.
82:821E   8   8   STA $06           ; Write the high integer byte of X.
82:8220   8   8   REP #$20
82:8222  16   8   SEC               ; Start the vertical subtraction with no borrow.
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the vertical component so positive values move upward.
82:8227  16   8   STA $07           ; Write the low word of Y.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Reuse scratch byte zero for the sign extension. A previous scratch result is not persistent.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Skip the decrement for a nonnegative vertical component.
82:8232   8   8   DEC $0000         ; Use $FF for negative velocity.
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow through the high integer byte.
82:823A   8   8   STA $09           ; Finish Y.
82:823C   8   8   PLP               ; Restore the saved status, including the caller widths.
```

### 82:823D

Return from movement with the caller status restored.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Both reviewed blade paths enter the movement helper with M8/X8.
```

### 82:83B0

Ordinary actor state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:83B0   8   8   LDX $01           ; Read the lifecycle byte. The flight phase uses a separate byte at +$02.
82:83B2   8   8   JMP ($83B5,X)     ; Five program-bank words start at $82:83B5. The state is already a byte offset.
```

### 82:83BF

Initialize the ordinary blade without advancing motion.

```asm
; Source    M   X   Instruction       Interpretation
82:83BF   8   8   LDA #$02
82:83C1   8   8   STA $01           ; Select the active lifecycle handler for the next dispatch.
82:83C3   8   8   LDX $1F7A
82:83C6   8   8   LDA $0BB9
82:83C9   8   8   AND #$70
82:83CB   8   8   ORA #$06
82:83CD   8   8   STA $11           ; Keep player bits 4 through 6 and set bits 1 and 2.
82:83CF   8   8   STZ $30           ; Initialize +$30 to zero.
82:83D1   8   8   STZ $39           ; Allow a later refund.
82:83D3   8   8   STZ $3A           ; Start without an attached item.
82:83D5   8   8   STZ $18
82:83D7   8   8   LDA #$FF
82:83D9   8   8   STA $10
82:83DB   8   8   LDA #$05
82:83DD   8   8   STA $16
82:83DF   8   8   LDA #$11
82:83E1   8   8   STA $37           ; Seed the outbound countdown with $11, or 17 active calls.
82:83E3   8   8   LDA $11
82:83E5   8   8   ASL A
82:83E6   8   8   ASL A
82:83E7   8   8   LDA #$08
82:83E9   8   8   BCS $82:83ED      ; Carry holds bit 6 of +$11 after two shifts. Set selects heading 8, clear selects 24.
82:83EB   8   8   LDA #$18
82:83ED   8   8   STA $38           ; Save the horizontal heading in units of one thirty-second turn.
82:83EF   8   8   REP #$20          ; Use 16-bit words for the data offsets, integer coordinates and velocities.
82:83F1  16   8   LDA #$BF68
82:83F4  16   8   STA $20           ; Select the ordinary collision data at $86:BF68.
82:83F6  16   8   LDA #$AD8A
82:83F9  16   8   STA $31           ; Store the ordinary transfer offset.
82:83FB  16   8   LDA $0BAD
82:83FE  16   8   STA $05           ; Copy integer player X. The fractional byte at +$04 is outside this store.
82:8400  16   8   LDA $0BB0
82:8403  16   8   STA $08           ; Copy integer player Y, leaving +$07 alone.
82:8405  16   8   LDA $10
82:8407  16   8   ASL A
82:8408  16   8   ASL A
82:8409  16   8   LDA #$0480
82:840C  16   8   BCS $82:8411      ; The two word shifts read the same bit 6 of +$11 in the upper byte.
82:840E  16   8   LDA #$FB80
82:8411  16   8   STA $1A           ; Store signed horizontal speed +$0480 or -$0480 in units of 1/256 pixel.
82:8413  16   8   STZ $1C           ; Launch with no vertical motion.
82:8415  16   8   SEP #$20
82:8417   8   8   LDA #$01
82:8419   8   8   JSL $848F07       ; Initialize animation 1.
82:841D   8   8   JML $8280B4       ; Enter common display handling without calling the motion integrator.
```

### 82:8421

Resume flight after lifecycle state 6 or enter directly at $82:8429 for state 2.

```asm
; Source    M   X   Instruction       Interpretation
82:8421   8   8   STZ $30           ; Clear +$30 on the lifecycle 6 path. The exact producer of this byte was not reviewed.
82:8423   8   8   LDA #$02
82:8425   8   8   STA $01           ; Resume lifecycle state 2 with the current flight phase intact.
82:8427   8   8   INC $39           ; Increment the byte that blocks the refund when nonzero.
82:8429   8   8   LDX $02           ; Read the even flight offset for the active call.
82:842B   8   8   JSR ($8452,X)     ; Dispatch either outbound or returning motion.
82:842E   8   8   JSR $8538         ; The item handler runs after the motion subroutine returns.
```

### 82:8456

Move before decrementing the outbound timer.

```asm
; Source    M   X   Instruction       Interpretation
82:8456   8   8   JSL $82820A       ; Take the current step on the launch vector.
82:845A   8   8   DEC $37           ; Count this movement.
82:845C   8   8   BNE $82:8478      ; Return immediately unless the outbound timer expires. Expiry still returns through $82:8478, so even movement 17 cannot test capture.
82:845E   8   8   LDA #$02
82:8460   8   8   STA $02           ; Advance to phase 2 after taking the step.
82:8462   8   8   LDA #$02
82:8464   8   8   STA $37           ; The first target-directed update is two active calls away.
82:8466   8   8   LDA $38
82:8468   8   8   CMP #$10
82:846A   8   8   BCS $82:846F      ; Headings $10 through $1F take the increment path.
82:846C   8   8   DEC A             ; Bias rightward launch heading 8 to 7.
82:846D   8   8   BRA $82:8470      ; Skip the increment.
```

### 82:846F

Prepare the opposite launch bias.

```asm
; Source    M   X   Instruction       Interpretation
82:846F   8   8   INC A             ; Bias leftward launch heading 24 to 25.
```

### 82:8470

Record the first turn without replacing velocity.

```asm
; Source    M   X   Instruction       Interpretation
82:8470   8   8   AND #$1F          ; Wrap the heading to five bits.
82:8472   8   8   STA $38           ; Only the actor heading changes here.
82:8474   8   8   JSL $8284F2       ; Compute both scaled components in scratch. This path returns without copying them to +$1A or +$1C.
82:8478   8   8   RTS               ; Return to the caller for item processing.
```

### 82:8479

Choose a steering direction on alternate return calls.

```asm
; Source    M   X   Instruction       Interpretation
82:8479   8   8   DEC $37           ; The first returning call changes 2 to 1.
82:847B   8   8   BNE $82:84AC      ; While the timer is nonzero, go straight to movement using the existing vector.
82:847D   8   8   LDA #$02
82:847F   8   8   STA $37           ; Reload 2 before computing a new vector.
82:8481   8   8   JSL $84A07C       ; Quantize the direction to the player from the current integer coordinates before movement.
82:8485   8   8   SEC
82:8486   8   8   SBC $38           ; Subtract the stored heading from the target with carry set.
82:8488   8   8   AND #$1F          ; Reduce the difference modulo 32.
82:848A   8   8   CMP #$10
82:848C   8   8   BCC $82:8492      ; Differences 0 through 15 increment, including exact alignment.
82:848E   8   8   DEC $38           ; Differences 16 through 31 decrement, including an exact half-turn.
82:8490   8   8   BRA $82:8494      ; Rejoin the heading wrap and vector commit.
```

### 82:8492

Commit both velocity words before moving and entering the return checks.

```asm
; Source    M   X   Instruction       Interpretation
82:8492   8   8   INC $38           ; Increment for the low half of the modular difference.
82:8494   8   8   LDA $38
82:8496   8   8   AND #$1F          ; Wrap both steering paths modulo 32.
82:8498   8   8   STA $38           ; Publish the corrected heading.
82:849A   8   8   JSL $8284F2       ; Recompute scratch from this heading.
82:849E   8   8   REP #$20          ; Transfer both signed components as 16-bit words.
82:84A0  16   8   LDA $0000
82:84A3  16   8   STA $1A           ; Commit horizontal speed from absolute $0000.
82:84A5  16   8   LDA $0002
82:84A8  16   8   STA $1C           ; Commit the upward-positive vertical component from absolute $0002.
82:84AA  16   8   SEP #$20
82:84AC   8   8   JSL $82820A       ; Take exactly one step whether steering ran or the countdown skipped it. Movement 19 is the first with corrected velocity.
82:84B0   8   8   LDA $0BCF         ; The first player gate is reached on movement 18. The load starts at $82:84B0. $82:84B1 is its low operand byte.
82:84B3   8   8   AND #$7F
82:84B5   8   8   BEQ $82:84DF      ; Skip the catch if the low seven bits at $0BCF are zero.
82:84B7   8   8   LDA $3A
82:84B9   8   8   BNE $82:84DF      ; An attached item also bypasses the player overlap check.
```

### 82:84BB

End the ordinary return by displacing the blade on overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:84BB   8   8   REP #$10
82:84BD   8  16   LDX #$0BA8        ; Select the player slot at $0BA8 using a 16-bit index.
82:84C0   8  16   JSL $849C0E       ; Test the blade against the player.
82:84C4   8  16   SEP #$10
82:84C6   8   8   BCC $82:84DF      ; Carry clear means no overlap. The successful path retains carry set.
82:84C8   8   8   REP #$20
82:84CA  16   8   LDA $08
82:84CC  16   8   ADC #$2000        ; REP #$20 and LDA do not clear carry. In binary mode this adds $2001 to integer Y, modulo 65536.
82:84CF  16   8   STA $08           ; Displace the blade before checking the refund condition.
82:84D1  16   8   SEP #$20
82:84D3   8   8   LDA $39
82:84D5   8   8   BNE $82:84DF      ; A nonzero contact counter suppresses the refund but leaves the displacement in place.
82:84D7   8   8   INC $1F94         ; Increment the low-level ammunition byte.
82:84DA   8   8   LDA #$80
82:84DC   8   8   TSB $1F94         ; Set bit 7 in the same byte.
82:84DF   8   8   RTS               ; Return through the ordinary post-motion path, including the item handler.
```

### 82:84F2

Convert a heading into two signed ordinary velocity components.

```asm
; Source    M   X   Instruction       Interpretation
82:84F2   8   8   ASL A
82:84F3   8   8   ASL A
82:84F4   8   8   TAX               ; X indexes one of 32 four-byte pairs. Maximum offset is $7C.
82:84F5   8   8   PHD               ; Preserve the current actor direct page.
82:84F6   8   8   PEA $0000
82:84F9   8   8   PLD               ; Set D to zero so +$00 and +$02 now address scratch words.
82:84FA   8   8   REP #$20
82:84FC  16   8   LDA $EE37,X       ; Read the first component at $86:EE37 + 4 times heading, assuming DBR $86.
82:84FF  16   8   AND #$8000
82:8502  16   8   STA $00           ; Save its sign bit.
82:8504  16   8   LDA $EE39,X       ; Read the adjacent vertical component.
82:8507  16   8   AND #$8000
82:850A  16   8   STA $02           ; Save its sign bit independently.
82:850C  16   8   LDA $EE37,X
82:850F  16   8   ASL A
82:8510  16   8   STA $04           ; Keep twice the horizontal component in scratch +$04.
82:8512  16   8   LDA $EE37,X
82:8515  16   8   LSR A
82:8516  16   8   ORA $00           ; Reinsert the sign after the first logical shift.
82:8518  16   8   LSR A
82:8519  16   8   ORA $00           ; Reinsert it again to implement an arithmetic right shift by two.
82:851B  16   8   CLC
82:851C  16   8   ADC $04
82:851E  16   8   STA $00           ; Store 2v + floor(v/4). For table words 457 and -457 the results are 1028 and -1029.
82:8520  16   8   LDA $EE39,X
82:8523  16   8   ASL A
82:8524  16   8   STA $06           ; Keep twice the vertical component in scratch +$06.
82:8526  16   8   LDA $EE39,X
82:8529  16   8   LSR A
82:852A  16   8   ORA $02
82:852C  16   8   LSR A
82:852D  16   8   ORA $02           ; Apply the same sign extension to the second component.
82:852F  16   8   CLC
82:8530  16   8   ADC $06
82:8532  16   8   STA $02           ; Publish the vertical result in scratch.
82:8534  16   8   PLD               ; Restore the actor direct page before returning.
82:8535  16   8   SEP #$20          ; Return to an 8-bit accumulator.
82:8537   8   8   RTL
```

### 83:A1DB

Charged actor state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:A1DB   8   8   LDX $01           ; Read the lifecycle offset of actor $16.
83:A1DD   8   8   JMP ($A1E0,X)     ; Five program-bank words select setup, active, resume and the two cleanup paths.
```

### 83:A20A

Seed the individual charged blade.

```asm
; Source    M   X   Instruction       Interpretation
83:A20A   8   8   LDA #$0A
83:A20C   8   8   STA $37           ; Initialize the outbound timer to ten active calls.
83:A20E   8   8   LDA $11
83:A210   8   8   ASL A
83:A211   8   8   ASL A
83:A212   8   8   LDA #$08
83:A214   8   8   BCS $83:A218      ; Facing bit 6 selects the base heading 8 or 24.
83:A216   8   8   LDA #$18
83:A218   8   8   CLC
83:A219   8   8   ADC $0B           ; Add this blade slot offset to its base heading with carry clear.
83:A21B   8   8   AND #$1F
83:A21D   8   8   STA $38           ; Store the result modulo 32.
83:A21F   8   8   ASL A
83:A220   8   8   ASL A
83:A221   8   8   TAX               ; Index the 32-entry vector table at four bytes per pair.
83:A222   8   8   REP #$20          ; Read 16-bit signed components.
83:A224  16   8   LDA $EE37,X       ; Load horizontal speed from the common vector table.
83:A227  16   8   ASL A
83:A228  16   8   ASL A
83:A229  16   8   STA $1A           ; Store four times the horizontal component. A cardinal component of $0200 becomes $0800, or 8 pixels per movement.
83:A22B  16   8   LDA $EE39,X       ; Load the upward-positive component of the same pair.
83:A22E  16   8   ASL A
83:A22F  16   8   ASL A
83:A230  16   8   STA $1C           ; Store four times the vertical component.
```

### 83:A25A

Only the zero-offset blade requests additional blades.

```asm
; Source    M   X   Instruction       Interpretation
83:A25A   8   8   LDA $0B           ; Test the per-blade offset following animation setup.
83:A25C   8   8   BNE $83:A29C      ; A nonzero offset skips the sibling allocation loop and goes to the trail request.
```

### 83:A27B

Seed the sibling offset and request a weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
83:A27B   8   8   LDA #$18
83:A27D   8   8   STA $39           ; Seed the allocation loop with heading offset 24.
83:A27F   8   8   JSL $82833E       ; The weapon slot search switches X to 16 bits and returns with M8/X16. The loop can revisit this JSL with X already 16-bit.
```

### 83:A283

Initialize successful sibling slots at quarter turns.

```asm
; Source    M   X   Instruction       Interpretation
83:A283   8  16   BNE $83:A29C      ; A nonzero result terminates sibling allocation early.
83:A285   8  16   INC $0BDD         ; Account for one more live shot.
83:A288   8  16   INC $0000,X       ; Activate the slot returned in X.
83:A28B   8  16   LDA #$16
83:A28D   8  16   STA $000A,X       ; Install charged actor $16.
83:A290   8  16   LDA $39
83:A292   8  16   STA $000B,X       ; Write the offset into the sibling slot, leaving the parent heading unchanged.
83:A295   8  16   SEC
83:A296   8  16   SBC #$08          ; Subtract eight headings per allocation.
83:A298   8  16   STA $39           ; The next requested offsets are 16 and 8.
83:A29A   8  16   BNE $83:A27F      ; Stop when the offset reaches zero. The parent already has offset zero.
```

### 83:A2BB

Resume or dispatch the charged flight phase.

```asm
; Source    M   X   Instruction       Interpretation
83:A2BB   8   8   STZ $30           ; The lifecycle 6 path clears +$30.
83:A2BD   8   8   LDA #$02
83:A2BF   8   8   STA $01           ; Resume lifecycle 2 without resetting heading, phase or timer.
83:A2C1   8   8   LDX $02           ; Lifecycle 2 enters here and reads the independent flight phase.
83:A2C3   8   8   JSR ($A347,X)     ; Use the phase byte directly as a byte displacement into the three-word table.
```

### 83:A34D

Finish straight launch and share its integrator with the final phase.

```asm
; Source    M   X   Instruction       Interpretation
83:A34D   8   8   DEC $37           ; Decrement before the outbound movement.
83:A34F   8   8   BNE $83:A359      ; If any launch steps remain, go straight to movement.
83:A351   8   8   LDA #$02
83:A353   8   8   STA $02           ; Select phase 2 on the tenth active call.
83:A355   8   8   LDA #$1C
83:A357   8   8   STA $37           ; Set the rotation budget to 28 steps without re-entering the phase dispatcher.
83:A359   8   8   JSL $82820A       ; Take a step with the stored velocity. Phase 4 enters directly here, bypassing all countdown and heading changes.
83:A35D   8   8   RTS               ; Return to the common charged history update.
```

### 83:A35E

Rotate first, then integrate the updated vector even on the final turn.

```asm
; Source    M   X   Instruction       Interpretation
83:A35E   8   8   LDA $38
83:A360   8   8   INC A             ; Advance one heading on every rotating movement, starting with movement 11.
83:A361   8   8   AND #$1F          ; Wrap 31 to zero.
83:A363   8   8   STA $38           ; Save the new heading.
83:A365   8   8   ASL A
83:A366   8   8   ASL A
83:A367   8   8   TAX               ; Convert the heading to a byte offset using stride four.
83:A368   8   8   REP #$20          ; Switch to 16-bit components.
83:A36A  16   8   LDA $EE37,X       ; Read the selected horizontal component.
83:A36D  16   8   ASL A
83:A36E  16   8   ASL A
83:A36F  16   8   STA $1A           ; Commit four times that component.
83:A371  16   8   LDA $EE39,X       ; Read the vertical component from the adjacent word.
83:A374  16   8   ASL A
83:A375  16   8   ASL A
83:A376  16   8   STA $1C           ; Commit the scaled vertical component.
83:A378  16   8   SEP #$20          ; Restore the 8-bit accumulator for a byte countdown.
83:A37A   8   8   DEC $37           ; Consume one rotation after computing the new velocity.
83:A37C   8   8   BNE $83:A382      ; All nonfinal turns continue directly to movement.
83:A37E   8   8   LDA #$04
83:A380   8   8   STA $02           ; Movement 38 switches to phase 4 with timer zero and heading (launch + 28) modulo 32.
83:A382   8   8   JSL $82820A       ; Apply this last rotated vector immediately. Movement 39 will reuse it through $83:A359.
83:A386   8   8   RTS               ; Return to the caller for history and lifetime processing.
```

## Sources

- `docs/parity/x1-boomerang-cutter/README.md`
- `docs/parity/x1-boomerang-cutter/native/source.json`
- `docs/parity/x1-boomerang-cutter/native/ordinary.asm`
- `docs/parity/x1-boomerang-cutter/native/charged.asm`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp.Tests/BoomerangCutterTests.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `EnemyExtractor/PlayerWeaponExtractor.BoomerangCutter.cs`

## Open questions

- Static review assumes a live actor beginning with zero phase and no interruptions. Slot exhaustion, player capture, item attachment, hit handling and offscreen disposal can truncate these sequences.
- The comparisons to XSharp source and test cases are static. No game execution, frame comparison or test run was performed. The data bank for absolute indexed vector reads was taken from the X1 receipt, not traced through the outer scheduler.
- Isolate the transition by forcing player overlap with an empty blade on movements 17 and 18. With a zero-fraction right launch at X = 0 the blade reaches X = 76.5 then 81. The ROM reaches the catch test only on the latter call. X1BoomerangCutterWeapon.OnThink evaluates the updated phase on both. The reachability of this overlap during normal play is unverified.
- Two additional steering cases can be checked on movement 19. With the blade at (81, 0) and heading 7, player positions (89, -2) and (73, 2) select headings 7 and 23 via the X1 octant table. The corrected headings are 8 and 6 respectively. These are derived boundary cases, not measured trajectories.
