# X1 — Player death effect with two launch groups and progressively slower turns

In X1 USA 1.0 (SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1) the type 1 selector $0E has no static placement. The player death controller creates it through $81:8AD8. Subtypes 7 down to 0 select the first group and 15 down to 8 select subsequent groups. Both use the same 64-update lifetime because the unconditional branch at $81:F2EC skips the apparent 32-update alternative. The first displacement doubles only horizontal speed. Subsequent velocity changes double both components and advance by two direction units on active updates 1, 3, 6, 10, 15, 21, 28, 36, 45 and 55. Movement runs once and the script service runs twice per active update. Visibility can end the effect before timer expiry. test_x1_effect_tables confirms both launch groups, reading $86:DC66..DC75 (file $035C66..035C75) at DBR $86 with short A and X. The first movement consumes the original velocity before the first turn. The slot at $1928 turns on active visits 1, 3, 6, 10, 15, 21, 28, 36, 45 and 55. A fixed-camera run at (128,100) calls the first emitter at age zero, then the counter logic before one ordinary effect pass at each age 1..160. It requests groups at 0, 1, 33, 65, 97 and 129. Peak occupancy reaches 24. At age 64 the queue contains 19 addresses but only 13 slots remain active. Six expired records passed the visibility test after release, including $1928. The next group reuses those same slots at age 65. Thirteen remain active when the player advances to phase six at age 160.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 effect slot at D | +$00 | 1 | Status. Incremented from zero by the player. The ordinary pass executes positive slots and the restricted pass bypasses them. | `81:8ADE`, `80:D363`, `80:D365`, `80:D38C` |
| Type 1 effect slot at D | +$01 | 1 | Byte offset into the two word pointers. Zero enters setup, 2 enters the movement routine. | `81:F2C6`, `81:F2DE` |
| Type 1 effect slot at D | +$03 | 1 | Elapsed active visits since the last turn, compared as an unsigned byte after increment. | `81:F2E2`, `81:F329`, `81:F32C`, `81:F32E`, `81:F334` |
| Type 1 effect slot at D | +$04 | 3 | X represented by a fractional byte and an integer word. The player writes only +$05 and +$06. Motion uses the full fixed-point value. | `81:8AF2`, `81:F321` |
| Type 1 effect slot at D | +$07 | 3 | Y represented by a fractional byte and an integer word. The movement helper subtracts positive upward speed. | `81:8AF7`, `81:F321` |
| Type 1 effect slot at D | +$0A | 1 | Type 1 selector $0E. Both walker calls use the same word at $80:F3EB. | `81:8AE3`, `80:D36B`, `80:D392` |
| Type 1 effect slot at D | +$0B | 1 | Subtype at allocation, then the direction accumulator. Two increments occur per turn. Only the lookup copy is masked to five bits. | `81:8AEB`, `81:F2F6`, `81:F2FB`, `81:F336`, `81:F338`, `81:F33C` |
| Type 1 effect slot at D | +$0C | 1 | Turn interval starts at one and grows by one after each turn. The eleventh threshold would fall at update 66, after the normal expiration. | `81:F2E6`, `81:F32E`, `81:F332` |
| Type 1 effect slot at D | +$0D | 1 | Lifetime starts at 64. The first decrement occurs on the movement phase, after the second script call. | `81:F2EC`, `81:F2F4`, `81:F355`, `81:F359` |
| Type 1 effect slot at D | +$0E | 1 | Visibility byte refreshed by the outer wrapper. A zero after that call forces early cleanup. The ordinary walker clears bit 7 before invoking the actor. | `80:D369`, `81:F2CB`, `81:F2CF`, `81:F2D3` |
| Type 1 effect slot at D | +$11 | 1 | Attribute byte initialized to $32. | `81:F314` |
| Type 1 effect slot at D | +$16 | 1 | Control selector $1D installed before invoking script zero. | `81:F318`, `81:F31C` |
| Type 1 effect slot at D | +$1A | 2 | Signed horizontal 8.8 velocity. Double the chosen horizontal component at launch and on every turn. | `81:F306`, `81:F347` |
| Type 1 effect slot at D | +$1C | 2 | Signed upward 8.8 velocity. A single table component is used initially. After update 1 each new value is doubled. | `81:F30C`, `81:F34D` |
| Low WRAM | $0000 | 1 | Group subtype base, zero then eight. The entry at $81:8AD3 bypasses the initial clear. | `81:8AD0`, `81:8AE8`, `81:8B19` |
| Player slot at $0BA8 | +$8B | 1 | Countdown for the long death interval. The repeated-group condition is checked before decrement. | `81:8B0D`, `81:8B1F` |
| ROM data bank $86 | $DC66 | 16 | One byte per player-supplied subtype. Parameters 0..7 map to 4i, and 8..15 map to 4(i-8)+2. Both groups therefore use even direction numbers. | `81:F2F6`, `81:F2F8` |
| ROM data bank $86 | $EE37 | 128 | 32 signed velocity pairs of four bytes each, horizontal then upward. This producer uses the even rows. For subtype 0 the first integration uses (0,512), followed by (456,914) after the initial turn. | `81:F302`, `81:F309`, `81:F343`, `81:F349` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3EB` | `9D F4` | `80` | `80:F49D` | `80:D36F` | Directory $F3CF + $1C contains the type 1 $0E bridge word. Both walker instructions read this table. |
| `80:F49E` | `C6 F2 81` | encoded | `81:F2C6` | `80:F49D` | Long-call operand for the death effect. |
| `81:F2D8` | `DC F2` | `81` | `81:F2DC` | `81:F2C8` | Phase 0 initializes the record. |
| `81:F2DA` | `21 F3` | `81` | `81:F321` | `81:F2C8` | Phase 2 executes motion and timer logic. |
| `81:F2CC` | `B4 80 82` | encoded | `82:80B4` | `81:F2CB` | Shared visibility refresh after phase return. |
| `81:F2D4` | `98 83 82` | encoded | `82:8398` | `81:F2D3` | Direct offscreen release. |
| `81:F31D` | `07 8F 84` | encoded | `84:8F07` | `81:F31C` | Initialize the script. |
| `81:F322` | `0A 82 82` | encoded | `82:820A` | `81:F321` | Signed two-axis motion service. |
| `81:F326` | `EA 8E 84` | encoded | `84:8EEA` | `81:F325` | First script advancement. |
| `81:F352` | `EA 8E 84` | encoded | `84:8EEA` | `81:F351` | Second script advancement, also reached without a turn. |
| `81:F35A` | `98 83 82` | encoded | `82:8398` | `81:F359` | Expiration call returns locally before the visibility check. |
| `81:8AD9` | `D3 82 82` | encoded | `82:82D3` | `81:8AD8` | Search the small-effect pool. |
| `81:8B1D` | `D3 8A` | `81` | `81:8AD3` | `81:8B1C` | Repeated death emission starts after the base clear. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DC66` | `035C66` | `81:F2F8` | 16 | 1 | 1 | 16 | Initial angles for two groups of eight children. The second starts two angular units past the first. Subsequent turns mask the direction at lookup time. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary type 1 pass iterates 31 slots of 32 bytes at $1928 through $1CE8.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First slot base.
80:D360  16   8   TCD               ; Make D the current record address.
80:D361  16   8   SEP #$30          ; Use byte widths before each status and ID load.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip an unoccupied record.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the visibility byte before executing this controller.
80:D36B   8   8   LDA $0A           ; Read the type 1 selector.
80:D36D   8   8   ASL A             ; Multiply by two for the program-bank word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call the bridge indexed through $80:F3CF.
80:D372   8   8   REP #$21          ; Restore word accumulator and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Next record is 32 bytes later.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below the exclusive $1D08 limit.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass dispatches only records with negative status bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Install this slot as D.
80:D386  16   8   SEP #$30          ; Select byte register widths.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; An empty slot does no work.
80:D38C   8   8   BPL $80:D39B      ; Positive status bypasses controller execution.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear visibility bit 7 for a negative status.
80:D392   8   8   LDA $0A           ; Read the same selector as the ordinary pass.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Call through the same table after doubling the ID.
80:D399   8   8   BRA $80:D3A3      ; Advance without also taking the positive-status branch.
```

### 80:D39B

Restricted positive-status path and loop tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A clear sign bit in +$0E suppresses even the visibility refresh.
80:D39F   8   8   JSL $8280B4       ; Refresh the common actor queue without advancing the local phase.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by one 32-byte slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Use the same exclusive bound as the ordinary pass.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F49D

The $0E bridge follows word $80:F3EB.

```asm
; Source    M   X   Instruction       Interpretation
80:F49D   8   8   JSL $81F2C6       ; Call the effect with D pointing to its record and both register groups in byte mode.
80:F4A1   8   8   RTS               ; Return to the caller in either slot pass.
```

### 81:F2C6

Dispatch phase first, then apply the common visibility check even if the phase just cleared the slot.

```asm
; Source    M   X   Instruction       Interpretation
81:F2C6   8   8   LDX $01           ; Read the unscaled phase byte.
81:F2C8   8   8   JSR ($F2D8,X)     ; Program-bank word at $F2D8 or $F2DA selects setup or movement.
81:F2CB   8   8   JSL $8280B4       ; Run the visibility and queue service after either phase returns.
81:F2CF   8   8   LDA $0E           ; Read the refreshed visibility byte.
81:F2D1   8   8   BNE $81:F2D7      ; A nonzero byte returns to the veneer.
81:F2D3   8   8   JML $828398       ; A zero result tail-jumps to the common local clear without marker release.
```

### 81:F2D7

Return before the two phase words.

```asm
; Source    M   X   Instruction       Interpretation
81:F2D7   8   8   RTL               ; Long return to the bridge.
```

### 81:F2DC

Prepare the increasing turn interval and select the lifetime.

```asm
; Source    M   X   Instruction       Interpretation
81:F2DC   8   8   LDA #$02
81:F2DE   8   8   STA $01           ; Schedule phase 2 on subsequent calls.
81:F2E0   8   8   STZ $18           ; Clear local byte +$18.
81:F2E2   8   8   STZ $03           ; Start elapsed time at zero.
81:F2E4   8   8   LDA #$01
81:F2E6   8   8   STA $0C           ; One active call until the first turn.
81:F2E8   8   8   LDA $0B
81:F2EA   8   8   CMP #$08          ; Compare the parameter with eight.
81:F2EC   8   8   BRA $81:F2F2      ; This is BRA. Both comparison outcomes skip $F2EE..F2F1 and load $40.
```

### 81:F2F2

Read a direction byte and turn it into a four-byte table index.

```asm
; Source    M   X   Instruction       Interpretation
81:F2F2   8   8   LDA #$40
81:F2F4   8   8   STA $0D           ; Set 64 active updates for both groups.
81:F2F6   8   8   LDX $0B           ; Read the original unmodified parameter.
81:F2F8   8   8   LDA $DC66,X       ; Read one byte from $86:DC66 plus the parameter.
81:F2FB   8   8   STA $0B           ; Overwrite the incoming parameter with the direction.
81:F2FD   8   8   ASL A
81:F2FE   8   8   ASL A
81:F2FF   8   8   TAX               ; The two shifts select a pair of signed words.
```

### 81:F300

Launch uses asymmetric component scaling.

```asm
; Source    M   X   Instruction       Interpretation
81:F300   8   8   REP #$20
81:F302  16   8   LDA $EE37,X       ; Read horizontal speed.
81:F305  16   8   ASL A             ; Double the signed word before storing it.
81:F306  16   8   STA $1A           ; First X velocity is twice the table value.
81:F308  16   8   ASL A             ; This second shift changes A, but the following load replaces it before any other velocity write.
81:F309  16   8   LDA $EE39,X       ; Load the upward word without shifting it.
81:F30C  16   8   STA $1C           ; Store the undoubled initial upward speed.
81:F30E  16   8   STZ $1E           ; Clear the adjacent motion word.
```

### 81:F310

Initialize control attributes and return without movement.

```asm
; Source    M   X   Instruction       Interpretation
81:F310  16   8   SEP #$20
81:F312   8   8   LDA #$32
81:F314   8   8   STA $11           ; Write $32 into the attribute byte.
81:F316   8   8   LDA #$1D
81:F318   8   8   STA $16           ; Write selector $1D.
81:F31A   8   8   LDA #$00
81:F31C   8   8   JSL $848F07       ; Select script zero. The service restores status.
81:F320   8   8   RTS
```

### 81:F321

Move using the old velocity before considering a new direction.

```asm
; Source    M   X   Instruction       Interpretation
81:F321   8   8   JSL $82820A       ; Integrate both components once, adding signed X and subtracting upward Y in 1/256 pixel units.
81:F325   8   8   JSL $848EEA       ; First script update, before the turn timer.
81:F329   8   8   LDA $03
81:F32B   8   8   INC A
81:F32C   8   8   STA $03           ; Store elapsed plus one.
81:F32E   8   8   CMP $0C
81:F330   8   8   BCC $81:F351      ; When elapsed remains below the threshold, skip the turn but still make the second script call.
81:F332   8   8   INC $0C           ; Increase the next interval by one.
81:F334   8   8   STZ $03           ; Measure the next interval from zero.
81:F336   8   8   INC $0B           ; The two increments add two to direction in the record.
81:F338   8   8   INC $0B
81:F33A   8   8   LDA $0B
81:F33C   8   8   AND #$1F          ; Mask only the temporary copy modulo 32. The stored byte is not reduced here.
81:F33E   8   8   ASL A
81:F33F   8   8   ASL A
81:F340   8   8   TAX               ; Index the speed table with four times the masked direction.
```

### 81:F341

Refresh velocity after a turn. Unlike the launch path, both words are doubled.

```asm
; Source    M   X   Instruction       Interpretation
81:F341   8   8   REP #$20
81:F343  16   8   LDA $EE37,X
81:F346  16   8   ASL A
81:F347  16   8   STA $1A           ; Use twice the new horizontal component.
81:F349  16   8   LDA $EE39,X
81:F34C  16   8   ASL A             ; Double the upward value before storing it this time.
81:F34D  16   8   STA $1C           ; New upward speed affects the following movement.
```

### 81:F34F

Second script advance and expiration.

```asm
; Source    M   X   Instruction       Interpretation
81:F34F  16   8   SEP #$20          ; Restore M8 on the turn path. The no-turn branch joins immediately after this instruction.
81:F351   8   8   JSL $848EEA       ; Advance the script again on every active update, including the final one.
81:F355   8   8   DEC $0D           ; Consume one lifetime unit.
81:F357   8   8   BNE $81:F35D      ; Return with remaining time.
81:F359   8   8   JSL $828398       ; Clear slot words +$00, +$02 and +$0E at zero. This is a call, so execution still returns through the outer visibility check.
81:F35D   8   8   RTS
```

### 81:8AD0

Player death producer. The first group falls through with zero base. Later groups enter at $8AD3.

```asm
; Source    M   X   Instruction       Interpretation
81:8AD0   8   8   STZ $0000         ; Initialize the first group's subtype base to zero.
81:8AD3   8   8   REP #$10          ; Use word indexes at the shared entry.
81:8AD5   8  16   LDY #$0007        ; Attempt up to eight slots, in descending subtype order.
81:8AD8   8  16   JSL $8282D3       ; $82:82D3 scans the same 31 effect records in $20-byte steps. Success requires a zero first word, returns X16 and sets Z.
81:8ADC   8  16   BNE $81:8AFF      ; Allocation failure stops the current pass with earlier successes intact.
81:8ADE   8  16   INC $0000,X       ; The selected status byte becomes positive one. It will not execute in the restricted pass.
81:8AE1   8  16   LDA #$0E
81:8AE3   8  16   STA $000A,X       ; Write type 1 ID $0E.
81:8AE6   8  16   TYA
81:8AE7   8  16   CLC
81:8AE8   8  16   ADC $0000         ; Add the base to Y in byte arithmetic.
81:8AEB   8  16   STA $000B,X       ; Initialize the parameter before the effect overwrites it with its direction.
81:8AEE   8  16   REP #$20
81:8AF0  16  16   LDA $05
81:8AF2  16  16   STA $0005,X       ; Copy only integer player X to the child.
81:8AF5  16  16   LDA $08
81:8AF7  16  16   STA $0008,X       ; Copy only integer player Y to the child.
81:8AFA  16  16   SEP #$20
81:8AFC   8  16   DEY
81:8AFD   8  16   BPL $81:8AD8      ; Stop after Y = 0, otherwise try another record.
81:8AFF   8  16   SEP #$10          ; Restore byte indexes on both exits.
81:8B01   8   8   RTS
```

### 81:8B0D

Additional groups are requested at positive multiples of 32 before the player countdown is decremented.

```asm
; Source    M   X   Instruction       Interpretation
81:8B0D   8   8   LDA $8B           ; The long death phase starts with $A0 at player +$8B.
81:8B0F   8   8   CMP #$01
81:8B11   8   8   BCC $81:8B1F      ; A zero counter does not request a group.
81:8B13   8   8   AND #$1F
81:8B15   8   8   BNE $81:8B1F      ; Only multiples of 32 reach the emitter.
81:8B17   8   8   LDA #$08
81:8B19   8   8   STA $0000         ; Write the later group's base of eight, replacing the earlier zero.
81:8B1C   8   8   JSR $8AD3         ; Try subtypes 15 down to 8 at counter values 160, 128, 96, 64 and 32.
81:8B1F   8   8   DEC $8B           ; Count down after the possible emission.
81:8B21   8   8   BNE $81:8B30      ; Return until the final player visit.
81:8B23   8   8   LDA #$06
81:8B25   8   8   STA $03           ; Advance the player death state.
81:8B27   8   8   INC $1F0B         ; Signal death completion.
81:8B2A   8   8   STZ $1F0E         ; Clear the first completion work byte.
81:8B2D   8   8   STZ $1F0F         ; Clear the adjacent byte.
81:8B30   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-actor-flame-pillar.md`
- `XSharpShared/Engine/Enemies/X1/X1JammingerData.g.cs`
- `XSharp/Engine/Entities/HUD/XDieExplosion.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x1_effect_tables.py`

## Open questions

- The counter fixture enters at $81:8B0D, skips the independent timer before it and supplies a fixed camera, no other live entries and no restricted passes. Natural scheduling, drawing after retirement and pressure from other effects can change the totals.
- The known player producer supplies only subtypes 0 through 15. No bounds check precedes the direction lookup and no other caller range is assumed. Table interpretations use the ordinary X1 DBR $86 convention. DBR and state at entry are test inputs.
- BaseEngine invokes CreateXDieExplosionEffect. In XDieExplosion.cs the HUD computes geometric offsets from a shared frame counter, radius and phase, with default MaxFrames 68. The observed ROM advances independent type 1 records with explicit fixed-point velocities and visibility culling. The defaults do not establish effective runtime settings or a measured display difference.
