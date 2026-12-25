# X1 — Rolling Shield terrain transitions and opposing projectile contacts

Static X1 USA v1.0 analysis. The weapon pass establishes byte registers and the ordinary handler tests prior contact flags before refreshing terrain. Landing and leaving a ledge both consume the movement substate update ahead of a simultaneous wall. The first accepted wall reverses motion, the second requests retirement. The charged path uses the negative flag from the first overlapping opposing record to decide retraction. The current XSharp Step method tests walls before support and its world box uses half sizes 4 by 13, while the original assigns those sizes to the opposing-slot scan. Terrain uses the larger descriptor under the usual $86 data bank. These distinctions warrant separate regression cases.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rolling Shield slot at direct page | +$01 | 1 | Even byte offset into the outer table. Routine 2 updates the shield and routine 8 requests ordinary retirement or charged retraction. | `83:92EC`, `83:93D4`, `83:940D`, `83:9CD7` |
| Rolling Shield slot at direct page | +$02 | 1 | Inner table offset. For an ordinary shield, 0 starts, 2 moves and 4 enters the shorter retirement path. | `83:9347`, `83:9372`, `83:9CD9` |
| Rolling Shield slot at direct page | +$03 | 1 | Ordinary movement offset when state is 2. Zero activates, 2 handles flight and 4 handles ground motion. | `83:93A3`, `83:93B0`, `83:93C3`, `83:93F8` |
| Rolling Shield slot at direct page | +$0A | 1 | Weapon ID doubled into the bank $80 stub table. Ordinary is 9 and charged is 18. | `80:D449` |
| Rolling Shield slot at direct page | +$0E | 1 | View status. The dispatcher clears bit 7 and the scan requires a nonzero remaining byte. The later view test can request retirement. | `80:D447`, `84:9BCE`, `83:936C` |
| Rolling Shield slot at direct page | +$11 | 1 | Bit 6 chooses the horizontal velocity sign at launch and flips on first wall contact. | `83:931C`, `83:9327`, `83:9436`, `83:943A` |
| Rolling Shield slot at direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update, initially plus or minus $0400. | `83:932E`, `83:942C`, `83:9432` |
| Rolling Shield slot at direct page | +$1C | 2 | Vertical velocity in 1/256 pixel per update, positive upward. The cap follows movement. The ground-to-air transition clears both bytes. | `83:9330`, `83:93E3`, `83:93E7`, `83:93FA`, `83:93FC` |
| Rolling Shield slot at direct page | +$1E | 2 | Adjacent unsigned acceleration bytes. The little-endian word $0040 supplies vertical $40 and horizontal zero in 1/256 pixel per update squared. | `83:9335`, `83:93DA` |
| Rolling Shield slot at direct page | +$20 | 2 | Little-endian descriptor address built by separate byte stores. With DBR $86 the ordinary scan reads $BF0C (half sizes 4 and 13), then terrain gets $BF02 (offsets 5 and 6 zero, half sizes at 7 and 8 both 17, inset 12). Charged uses $BFB2 (20 and 20) during the scan and restores $BFAE (24 and 24). | `83:934E`, `83:9352`, `83:935A`, `83:935E`, `83:9CAF`, `83:9CB3`, `83:9CDD`, `83:9CE1`, `84:91C2` |
| Rolling Shield slot at direct page | +$2B | 1 | Contact flags consumed before the terrain refresh. Bits 0 and 1 represent lateral contact. Bit 2 indicates floor support and decides whether to change motion modes first. | `83:93BB`, `83:93F0`, `84:91CE`, `84:91D3` |
| Rolling Shield slot at direct page | +$30 | 1 | Nonzero disables the opposing-slot scan. Ordinary startup sets 2 until activation, while charged startup clears it before the first sequence. | `83:930B`, `83:93B2`, `83:9D08`, `84:9BCA` |
| Rolling Shield slot at direct page | +$3A | 1 | Ordinary-only count of updates with an accepted lateral contact, shared between flight and ground motion. No edge latch or reset at landing. | `83:930F`, `83:93CA`, `83:9403` |
| Opposing record at $1428 + $40 * index, index 0 through 7 | +$28 | 1 | Zero preserves the first overlapping record and signals N set. Any nonzero value clears four words of that record and returns one with N clear. | `84:9BE0`, `84:9BE3`, `84:9BF8`, `84:9BF5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Normal weapon-slot update entry. |
| `80:F6B7` | `0E F7` | `80` | `80:F70E` | `80:D44D` | Table base $F6A5 plus twice ID 9, bank $80. |
| `80:F6C9` | `3B F7` | `80` | `80:F73B` | `80:D44D` | Table base $F6A5 plus twice ID 18, bank $80. |
| `80:F70F` | `EC 92 83` | encoded | `83:92EC` | `80:F70E` | Ordinary Rolling Shield handler. |
| `80:F73C` | `53 9C 83` | encoded | `83:9C53` | `80:F73B` | Charged Rolling Shield handler. |
| `83:92F5` | `FF 92` | `83` | `83:92FF` | `83:92EE` | Ordinary outer routine at byte offset 0 in the bank $83 word table. |
| `83:92F7` | `47 93` | `83` | `83:9347` | `83:92EE` | Ordinary outer routine at byte offset 2 in the bank $83 word table. |
| `83:92F9` | `1C 94` | `83` | `83:941C` | `83:92EE` | Ordinary outer routine at byte offset 4 in the bank $83 word table. |
| `83:92FB` | `1C 94` | `83` | `83:941C` | `83:92EE` | Ordinary outer routine at byte offset 6 in the bank $83 word table. |
| `83:92FD` | `1C 94` | `83` | `83:941C` | `83:92EE` | Ordinary outer routine at byte offset 8 in the bank $83 word table. |
| `83:9381` | `87 93` | `83` | `83:9387` | `83:9349` | Ordinary state at byte offset 0 in the bank $83 word table. |
| `83:9383` | `A3 93` | `83` | `83:93A3` | `83:9349` | Ordinary state at byte offset 2 in the bank $83 word table. |
| `83:9385` | `20 94` | `83` | `83:9420` | `83:9349` | Ordinary state at byte offset 4 in the bank $83 word table. |
| `83:93A8` | `AE 93` | `83` | `83:93AE` | `83:93A5` | Ordinary movement substate at byte offset 0 in the bank $83 word table. |
| `83:93AA` | `BB 93` | `83` | `83:93BB` | `83:93A5` | Ordinary movement substate at byte offset 2 in the bank $83 word table. |
| `83:93AC` | `F0 93` | `83` | `83:93F0` | `83:93A5` | Ordinary movement substate at byte offset 4 in the bank $83 word table. |
| `83:9C5C` | `66 9C` | `83` | `83:9C66` | `83:9C55` | Charged outer routine at byte offset 0 in the bank $83 word table. |
| `83:9C5E` | `A8 9C` | `83` | `83:9CA8` | `83:9C55` | Charged outer routine at byte offset 2 in the bank $83 word table. |
| `83:9C60` | `4A 9D` | `83` | `83:9D4A` | `83:9C55` | Charged outer routine at byte offset 4 in the bank $83 word table. |
| `83:9C62` | `9A 9C` | `83` | `83:9C9A` | `83:9C55` | Charged outer routine at byte offset 6 in the bank $83 word table. |
| `83:9C64` | `4A 9D` | `83` | `83:9D4A` | `83:9C55` | Charged outer routine at byte offset 8 in the bank $83 word table. |
| `83:9CFC` | `00 9D` | `83` | `83:9D00` | `83:9CAA` | Charged state at byte offset 0 in the bank $83 word table. |
| `83:9CFE` | `20 9D` | `83` | `83:9D20` | `83:9CAA` | Charged state at byte offset 2 in the bank $83 word table. |
| `83:9355` | `C8 9B 84` | encoded | `84:9BC8` | `83:9354` | Ordinary opposing-slot scan. |
| `83:9361` | `BE 91 84` | encoded | `84:91BE` | `83:9360` | Post-movement terrain refresh. |
| `83:93D8` | `2A 94` | `83` | `83:942A` | `83:93D7` | Airborne first reversal. |
| `83:9411` | `2A 94` | `83` | `83:942A` | `83:9410` | Ground first reversal. |
| `83:93DB` | `74 81 82` | encoded | `82:8174` | `83:93DA` | Acceleration and movement before speed limiting. |
| `83:9414` | `3E 82 82` | encoded | `82:823E` | `83:9413` | Horizontal movement only. |
| `83:9CD0` | `C8 9B 84` | encoded | `84:9BC8` | `83:9CCF` | Charged scan returning the N flag to BPL. |
| `84:9BDB` | `0E 9C 84` | encoded | `84:9C0E` | `84:9BDA` | Descriptor overlap test returning carry. |
| `84:91D6` | `AC 92` | `84` | `84:92AC` | `84:91D5` | Horizontal terrain probes. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Vertical terrain probes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Normal weapon pass over eight slots. The loop establishes M8 and X8 before the call.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at the weapon pool base.
80:D3F8  16   8   TCD               ; Use this slot as direct page.
80:D3F9  16   8   SEP #$30          ; Set byte widths for the active test and weapon dispatch.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip a free slot.
80:D3FF   8   8   JSR $D439         ; Save pre-update coordinates before dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance one $40-byte record.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Continue below the exclusive end $1428.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D439

Snapshot integer position and dispatch by twice the weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Previous integer X feeds the terrain pass.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Previous integer Y feeds the terrain pass.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 while preserving the other visibility bits.
80:D449   8   8   LDA $0A           ; The two shield IDs are $09 and $12.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Use the doubled ID as a byte offset into the bank $80 word table.
```

### 80:F70E

Ordinary shield stub.

```asm
; Source    M   X   Instruction       Interpretation
80:F70E   8   8   JSL $8392EC       ; Call the ordinary handler with byte registers.
80:F712   8   8   RTS
```

### 80:F73B

Charged shield stub.

```asm
; Source    M   X   Instruction       Interpretation
80:F73B   8   8   JSL $839C53       ; Call the attached shield handler with byte registers.
80:F73F   8   8   RTS
```

### 83:92EC

Ordinary outer routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:92EC   8   8   LDX $01           ; Load an even byte offset from the slot.
83:92EE   8   8   JSR ($92F5,X)     ; Offsets 0, 2, 4, 6 and 8 index five words. The last three share an exit.
83:92F1   8   8   JML $848FCA       ; Continue into the common post-update handler.
```

### 83:92FF

Initialize the ordinary contact gate, bounce count and motion.

```asm
; Source    M   X   Instruction       Interpretation
83:92FF   8   8   LDA #$02
83:9301   8   8   STA $01           ; Schedule the ordinary update routine.
83:9303   8   8   LDA #$FF
83:9305   8   8   STA $10
83:9307   8   8   LDA #$02
83:9309   8   8   STA $18
83:930B   8   8   STA $30           ; Block the opposing-slot scan during startup.
83:930D   8   8   STZ $12
83:930F   8   8   STZ $3A           ; Reset the single counter used by both movement modes.
83:9311   8   8   STZ $38           ; Clear the saved state.
83:9313   8   8   STZ $39           ; Clear the saved substate.
83:9315   8   8   LDA $0BB9
83:9318   8   8   AND #$70
83:931A   8   8   ORA #$06
83:931C   8   8   STA $11           ; Copy player orientation bits and set low bits $06.
83:931E   8   8   JSL $839518       ; Set integer gun coordinates using the retained pose byte.
83:9322   8   8   REP #$20
83:9324  16   8   LDA #$0400
83:9327  16   8   BIT $10           ; With M16, V reads bit 6 of the high byte at +$11.
83:9329  16   8   BVS $83:932E      ; Keep +$0400 for a set facing bit. Otherwise take -$0400.
83:932B  16   8   LDA #$FC00
83:932E  16   8   STA $1A           ; Write horizontal speed in units of 1/256 pixel per update.
83:9330  16   8   STZ $1C           ; Start with zero vertical speed.
83:9332  16   8   LDA #$0040
83:9335  16   8   STA $1E           ; Store $40 for vertical acceleration and zero for horizontal acceleration.
83:9337  16   8   LDA #$AF87
83:933A  16   8   STA $31
83:933C  16   8   SEP #$20          ; Restore byte accumulator before setting the presentation fields.
83:933E   8   8   LDA #$48
83:9340   8   8   STA $16
83:9342   8   8   LDA #$80
83:9344   8   8   STA $17
83:9346   8   8   RTS
```

### 83:9347

Run the current state before opposing-slot and world contact checks.

```asm
; Source    M   X   Instruction       Interpretation
83:9347   8   8   LDX $02
83:9349   8   8   JSR ($9381,X)     ; Dispatch before refreshing +$2B. Movement therefore consumes the flags already in the slot.
83:934C   8   8   LDA #$0C
83:934E   8   8   STA $20
83:9350   8   8   LDA #$BF
83:9352   8   8   STA $21           ; Finish constructing $BF0C in +$20..21 for the opposing-slot test.
83:9354   8   8   JSL $849BC8       ; The ordinary path discards the return flags and retains any changes to the other slot.
83:9358   8   8   LDA #$02
83:935A   8   8   STA $20
83:935C   8   8   LDA #$BF
83:935E   8   8   STA $21           ; Replace the descriptor with $BF02 for terrain.
83:9360   8   8   JSL $8491BE       ; Refresh contact flags after the movement decision, even when the second wall set routine 8.
83:9364   8   8   LDA $00
83:9366   8   8   BEQ $83:9346      ; Return via the existing RTS if the slot was cleared.
83:9368   8   8   JSL $8280B4       ; Recompute view status and submit an in-range slot.
83:936C   8   8   LDA $0E
83:936E   8   8   BNE $83:9378      ; Preserve the current state if the visibility byte remains nonzero.
83:9370   8   8   LDA #$04
83:9372   8   8   STA $02           ; An out-of-range slot selects state 4, which enters the exit after the effect call.
83:9374   8   8   STA $03           ; Copy 4 to the substate.
83:9376   8   8   STA $30           ; Disable opposing-slot checks.
83:9378   8   8   LDA $02
83:937A   8   8   STA $38           ; Snapshot the state after all checks.
83:937C   8   8   LDA $03
83:937E   8   8   STA $39           ; Snapshot its substate.
83:9380   8   8   RTS
```

### 83:93A3

Ordinary movement substate selector.

```asm
; Source    M   X   Instruction       Interpretation
83:93A3   8   8   LDX $03
83:93A5   8   8   JMP ($93A8,X)     ; The three even offsets choose activation, airborne motion or ground motion.
```

### 83:93AE

Activate contact and defer translation.

```asm
; Source    M   X   Instruction       Interpretation
83:93AE   8   8   LDA #$02
83:93B0   8   8   STA $03           ; Select airborne movement for the next update.
83:93B2   8   8   STZ $30           ; Allow the subsequent opposing-slot scan if +$0E is also nonzero.
83:93B4   8   8   LDA #$01
83:93B6   8   8   JSL $848F07       ; Select sequence 1 and return without taking a movement step.
83:93BA   8   8   RTS
```

### 83:93BB

Airborne landing has priority over a wall.

```asm
; Source    M   X   Instruction       Interpretation
83:93BB   8   8   LDA $2B
83:93BD   8   8   BIT #$04
83:93BF   8   8   BEQ $83:93C6      ; Only a missing floor bit reaches the side test.
83:93C1   8   8   LDA #$04
83:93C3   8   8   STA $03           ; Select ground substate 4 without clearing vertical speed or incrementing the bounce count.
83:93C5   8   8   RTS               ; Skip movement and sequence advancement on this transition. The outer checks still run.
```

### 83:93C6

Airborne side contact.

```asm
; Source    M   X   Instruction       Interpretation
83:93C6   8   8   BIT #$03
83:93C8   8   8   BEQ $83:93DA      ; Neither side bit set means uninterrupted flight.
83:93CA   8   8   INC $3A           ; Count either wall once, including when both bits are set.
83:93CC   8   8   LDA $3A
83:93CE   8   8   CMP #$02
83:93D0   8   8   BCC $83:93D7      ; The first contact reaches reversal.
83:93D2   8   8   LDA #$08
83:93D4   8   8   STA $01           ; The second schedules the outer exit and skips movement.
83:93D6   8   8   RTS
```

### 83:93D7

Airborne reversal, motion and post-motion speed cap.

```asm
; Source    M   X   Instruction       Interpretation
83:93D7   8   8   JSR $942A         ; Reverse before moving on the first wall.
83:93DA   8   8   JSL $828174       ; Subtract the two acceleration bytes from the signed velocities and apply X plus velocity and Y minus velocity.
83:93DE   8   8   REP #$20
83:93E0  16   8   LDA #$FC00
83:93E3  16   8   CMP $1C           ; Compare the negative 8.8 limit against the stored vertical speed after displacement.
83:93E5  16   8   BMI $83:93E9      ; Within ordinary speeds, skip the write when the vertical speed is greater than -$0400.
83:93E7  16   8   STA $1C           ; Store -4 pixels per update for the next tick. An incoming -$0400 can already have moved the shot down 4.25 pixels.
83:93E9  16   8   SEP #$20
83:93EB   8   8   JSL $848EEA       ; Advance the sequence only on a movement path.
83:93EF   8   8   RTS
```

### 83:93F0

Leaving ground takes precedence over a wall.

```asm
; Source    M   X   Instruction       Interpretation
83:93F0   8   8   LDA $2B
83:93F2   8   8   BIT #$04
83:93F4   8   8   BNE $83:93FF      ; Only continued support reaches the ground wall test.
83:93F6   8   8   LDA #$02
83:93F8   8   8   STA $03           ; Switch to airborne substate 2.
83:93FA   8   8   STZ $1C           ; Clear the fractional velocity byte.
83:93FC   8   8   STZ $1D           ; Clear the signed high byte too. No translation or reversal occurs in this substate on this tick.
83:93FE   8   8   RTS
```

### 83:93FF

Ground side contact reuses the airborne counter.

```asm
; Source    M   X   Instruction       Interpretation
83:93FF   8   8   BIT #$03
83:9401   8   8   BEQ $83:9413      ; No side flag goes directly to X-only motion.
83:9403   8   8   INC $3A           ; Increment the same +$3A used during flight.
83:9405   8   8   LDA $3A
83:9407   8   8   CMP #$02
83:9409   8   8   BCC $83:9410      ; Below two, reverse the horizontal direction.
83:940B   8   8   LDA #$08
83:940D   8   8   STA $01           ; Schedule the same exit on a second impact, including a first impact in the other mode.
83:940F   8   8   RTS
```

### 83:9410

Ground reversal and X-only movement.

```asm
; Source    M   X   Instruction       Interpretation
83:9410   8   8   JSR $942A         ; Reverse once when entering from the side test.
83:9413   8   8   JSL $82823E       ; Advance only X using signed +$1A. Retained vertical speed is unused by this mover.
83:9417   8   8   JSL $848EEA       ; Advance the sequence after movement.
83:941B   8   8   RTS
```

### 83:941C

Two entry points into ordinary retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:941C   8   8   JSL $84A4AB       ; Outer exit routines run the effect helper first.
83:9420   8   8   INC $30           ; State 4 enters here directly and increments the scan gate.
83:9422   8   8   DEC $0BDD         ; Decrement the shared byte at $0BDD.
83:9425   8   8   JSL $8283A3       ; Clear slot words +$00, +$02, +$0E and +$2C.
83:9429   8   8   RTS
```

### 83:942A

Reverse horizontal motion and facing together.

```asm
; Source    M   X   Instruction       Interpretation
83:942A   8   8   REP #$20
83:942C  16   8   LDA $1A
83:942E  16   8   EOR #$FFFF
83:9431  16   8   INC A
83:9432  16   8   STA $1A           ; Store the 16-bit two-complement negation of horizontal speed.
83:9434  16   8   SEP #$20          ; Return to M8 before changing orientation.
83:9436   8   8   LDA $11
83:9438   8   8   EOR #$40
83:943A   8   8   STA $11           ; Toggle only facing bit 6.
83:943C   8   8   RTS
```

### 83:9C53

Charged outer routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:9C53   8   8   LDX $01
83:9C55   8   8   JSR ($9C5C,X)     ; Use the independent five-word charged table. Routine 8 enters retraction.
83:9C58   8   8   JML $848FCA       ; Continue into the common post-update handler.
```

### 83:9CA8

Charged contact test and retraction request.

```asm
; Source    M   X   Instruction       Interpretation
83:9CA8   8   8   LDX $02
83:9CAA   8   8   JSR ($9CFC,X)     ; Run the charged state before testing for overlaps.
83:9CAD   8   8   LDA #$B2
83:9CAF   8   8   STA $20
83:9CB1   8   8   LDA #$BF
83:9CB3   8   8   STA $21           ; Use $BFB2 for opposing slots.
83:9CB5   8   8   LDA $0BAA
83:9CB8   8   8   CMP #$2C
83:9CBA   8   8   BEQ $83:9CD5      ; Request retraction when $0BAA equals $2C.
83:9CBC   8   8   LDA $1F23
83:9CBF   8   8   BNE $83:9CD5      ; A nonzero $1F23 also requests retraction.
83:9CC1   8   8   LDA $1F7B
83:9CC4   8   8   CMP #$04
83:9CC6   8   8   BEQ $83:9CD5      ; So does $1F7B equal to 4.
83:9CC8   8   8   LDA $0BCF
83:9CCB   8   8   AND #$7F
83:9CCD   8   8   BEQ $83:9CD5      ; A zero low seven-bit value in $0BCF bypasses the scan and requests retraction.
83:9CCF   8   8   JSL $849BC8       ; Call the same eight-slot helper as the ordinary shot.
83:9CD3   8   8   BPL $83:9CDB      ; N clear continues for a miss or a removed slot. N set requests retraction even though the helper left A zero.
83:9CD5   8   8   LDA #$08
83:9CD7   8   8   STA $01           ; Schedule charged outer routine 8.
83:9CD9   8   8   STZ $02           ; Reset the inner state for retraction.
83:9CDB   8   8   LDA #$AE
83:9CDD   8   8   STA $20
83:9CDF   8   8   LDA #$BF
83:9CE1   8   8   STA $21           ; Restore $BFAE before saving state and checking display cadence.
83:9CE3   8   8   LDA $02
83:9CE5   8   8   STA $38           ; Save the possibly reset state.
83:9CE7   8   8   LDA $03
83:9CE9   8   8   STA $39           ; Save the current substate.
83:9CEB   8   8   LDA $37
83:9CED   8   8   BEQ $83:9CF5      ; A clear +$37 always runs the view helper.
83:9CEF   8   8   LDA $0B9C
83:9CF2   8   8   LSR A
83:9CF3   8   8   BCS $83:9CF9      ; Otherwise skip the view helper on odd counter values.
83:9CF5   8   8   JSL $8280B4       ; Run the common view helper.
83:9CF9   8   8   JMP $9DC5         ; Continue into charged position handling.
```

### 83:9D00

Charged startup enables the contact path.

```asm
; Source    M   X   Instruction       Interpretation
83:9D00   8   8   LDX $03
83:9D02   8   8   BNE $83:9D11      ; Already initialized goes to the sequence test.
83:9D04   8   8   INC $03
83:9D06   8   8   STZ $37           ; Disable the alternating display gate during startup.
83:9D08   8   8   STZ $30           ; Clear the scan gate before the first sequence starts. Visibility remains an independent condition.
83:9D0A   8   8   LDA #$00
83:9D0C   8   8   JSL $848F07       ; Select startup sequence zero.
83:9D10   8   8   RTS
```

### 84:9BC8

Search opposing records until the first overlap. A nonzero +$28 allows removal.

```asm
; Source    M   X   Instruction       Interpretation
84:9BC8   8   8   REP #$10          ; Widen X and Y to address complete slot records.
84:9BCA   8  16   LDA $30
84:9BCC   8  16   BNE $84:9C09      ; A nonzero gate skips the entire scan.
84:9BCE   8  16   LDA $0E
84:9BD0   8  16   BEQ $84:9C09      ; A zero visibility byte also skips it.
84:9BD2   8  16   LDX #$1428        ; Begin at $1428, immediately after the weapon pool.
84:9BD5   8  16   LDA $0000,X
84:9BD8   8  16   BEQ $84:9BFB      ; Advance past free records.
84:9BDA   8  16   JSL $849C0E       ; Compare the two descriptor boxes. Carry set indicates overlap.
84:9BDE   8  16   BCC $84:9BFB      ; Advance on carry clear.
84:9BE0   8  16   LDA $0028,X       ; Inspect the other record, not the shield.
84:9BE3   8  16   BEQ $84:9BF8      ; A zero byte there returns N set without clearing anything.
84:9BE5   8  16   REP #$20
84:9BE7  16  16   STZ $0000,X       ; Clear the opposing record active and routine bytes.
84:9BEA  16  16   STZ $0002,X       ; Clear its state pair.
84:9BED  16  16   STZ $000E,X       ; Clear its visibility and sequence flags.
84:9BF0  16  16   STZ $002C,X       ; Clear the fourth word at +$2C.
84:9BF3  16  16   SEP #$30          ; Restore byte registers.
84:9BF5   8   8   LDA #$01          ; A one clears N, so the charged caller continues. No later record is examined.
84:9BF7   8   8   RTL
```

### 84:9BF8

Overlap with opposing +$28 equal to zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9BF8   8  16   SEP #$B0          ; Explicitly set N, M and X together. This sets N independently of the zero accumulator.
84:9BFA   8   8   RTL               ; Return immediately with the opposing record intact.
```

### 84:9BFB

Advance through the pool or return no hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9BFB   8  16   REP #$21          ; Set M16 and clear carry for the stride.
84:9BFD  16  16   TXA
84:9BFE  16  16   ADC #$0040        ; Advance by one $40-byte slot.
84:9C01  16  16   TAX
84:9C02  16  16   CMP #$1628        ; The exclusive bound is $1628, giving eight candidates.
84:9C05  16  16   SEP #$20
84:9C07   8  16   BCC $84:9BD5      ; Repeat only while the next address is below the bound.
84:9C09   8  16   SEP #$30          ; Restore byte widths on all skipped and exhausted scans.
84:9C0B   8   8   LDA #$00          ; Zero clears N and continues the charged shield.
84:9C0D   8   8   RTL
```

### 84:91BE

Terrain helper resets and regenerates the current contact mask.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30          ; Use word registers to read the descriptor and preserve the slot pointer.
84:91C2  16  16   LDA $20
84:91C4  16  16   BEQ $84:91DB      ; A null descriptor bypasses the refresh.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; X receives the calling slot base.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Set direct page to zero. Indexed offsets now refer to the saved slot address.
84:91CC  16  16   STZ $14
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear the contact byte while preserving +$2C.
84:91D5  16  16   JSR $92AC         ; Resolve horizontal probes first.
84:91D8  16  16   JSR $91ED         ; Then resolve vertical probes.
84:91DB  16  16   PLD               ; Restore the shield direct page.
84:91DC  16  16   PLP               ; Restore caller register widths and flags.
```

### 84:91DD

Return to the ordinary update.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; This caller entered with both registers in byte mode.
```

## Sources

- `EnemyExtractor/PlayerWeaponExtractor.RollingShield.cs`
- `XSharp/Engine/Players/X1RollingShieldControl.cs`
- `XSharp/Engine/Entities/Weapons/X1RollingShieldWeapon.cs`
- `XSharp.Tests/RollingShieldTests.cs`
- `docs/parity/x1-basic-buster.md`

## Open questions

- Static analysis only. No replay or emulator measurement of simultaneous contacts, slot order or frame timing was performed.
- Descriptor values assume the normal $86 data bank. The notes do not cover every bank switch, shape-specific terrain handler or slope adjustment.
- The opposing-record test is separate from enemy-body damage, HP, immunity and reflection rules. The meanings of all four external charged cancellation conditions remain unverified.
