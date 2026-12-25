# X1 — Body contact, Ride Armor routing and capture damage

On X1 SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1, the body test selects one target before testing overlap. Zero player gates select the player. Either nonzero gate redirects the attempt to the Ride Armor record, with no retry on the other target. The body test reads the entire actor HP byte and ignores actor +$30. That differs from the separate player-weapon scan. A contact result and an HP debit are distinct. On foot, zero or high-bit +$26 returns one without subtracting HP. Against the vehicle, zero starts the reaction, while a high-bit value returns unchanged with N set. Type $07 uses a nonzero result and a negative +$26 to start capture. Its normal producer picks $02 or $FF after slot allocation. Both facing branches compare the same horizontal offset, but neither consumes the comparison carry. The actual test uses parent subtype or bits 0 and 3 of one RNG draw. Body armor rounds odd damage up in both the immediate and pending player paths. The X1 ArmorProfile in XSharp uses the same formula with source damage rules enabled.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Contact actor direct page | +$05 | 2 | Unsigned integer X for selecting the side of impact. Equality sets bit 6. | `84:9D6D`, `84:9D8C` |
| Contact actor direct page | +$0E | 1 | Required nonzero status for both target routes. | `84:9B09` |
| Contact actor direct page | +$20 | 2 | Short collision descriptor pointer. Zero immediately rejects the probe. The selected target needs a nonzero word at the same offset. | `84:9C0F`, `84:9C16` |
| Contact actor direct page | +$26 | 1 | Values 1..127 debit HP. Zero and negative values signal special cases. Vehicle contact with zero still starts the response. | `84:9D23`, `84:9D37`, `84:9D7E`, `84:9D98`, `84:9DB1` |
| Contact actor direct page | +$27 | 1 | HP byte tested for exact zero. Bit 7 is not masked here. | `84:9B05` |
| Low WRAM mirror | $1F0C | 1 | Global body-contact gate. Any nonzero value blocks both routes. | `84:9B0D` |
| Low WRAM mirror | $0C32 | 1 | Player +$8A. Nonzero selects a vehicle attempt. Direct positive damage increments this byte. | `84:9B12`, `84:9D2C` |
| Low WRAM mirror | $0C30 | 1 | Player +$88. Secondary gate with the same routing effect as +$8A. | `84:9B17` |
| Low WRAM mirror | $0BAA | 1 | Player action. $0E hurt, $0C lethal, $16 capture and $08 release. | `84:9D31`, `84:9D60`, `84:9F1E`, `84:9F37`, `84:9F69`, `84:9F7E` |
| Low WRAM mirror | $0BAB | 1 | Player substate cleared at each forced action transition. | `84:9D34`, `84:9D63`, `84:9F21`, `84:9F3A`, `84:9F6F`, `84:9F81` |
| Low WRAM mirror | $0BAD | 2 | Player integer X for direct hit direction. | `84:9D6F` |
| Low WRAM mirror | $0BB0 | 2 | Player integer Y. The ceiling test can move this word up by eight. | `87:919A`, `87:91A1` |
| Low WRAM mirror | $0BCE | 1 | Pending amount. The short and full helpers consume the same byte and leave it in memory. | `82:A60E`, `87:917F`, `84:9F3D` |
| Low WRAM mirror | $0BCF | 1 | Player HP in bits 0..6. Both damage paths set bit 7, including the zero-HP result. | `84:9D4B`, `84:9D54`, `84:9D5B`, `84:9D68`, `84:9F54`, `84:9F5D`, `84:9F64`, `84:9F74` |
| Low WRAM mirror | $0BD7 | 1 | Player +$2F. Capture and the full pending path write eight. | `84:9F16`, `84:9F32` |
| Low WRAM mirror | $0BD8 | 1 | Player +$30. Direct hurt increments this byte, capture sets eight, release clears it. | `84:9D29`, `84:9F19`, `84:9F2D`, `84:9F79` |
| Low WRAM mirror | $0C11 | 1 | Direction byte after direct player damage, either zero or $40. | `84:9D76` |
| Low WRAM mirror | $0C12 | 1 | Additional byte set to $0C on a lethal pending debit. | `84:9F6C` |
| Low WRAM mirror | $1F99 | 1 | Body mitigation mask $04 in the native equipment byte. The managed ArmorParts enum represents this part independently. | `84:9D3C`, `84:9D3F`, `84:9F45`, `84:9F48` |
| Low WRAM mirror | $0000 | 1 | Damage scratch reused after the descriptor probe. Both player paths shift this amount and add back an odd remainder. | `84:9D39`, `84:9D43`, `84:9D48`, `84:9D51`, `84:9F42`, `84:9F4C`, `84:9F51`, `84:9F5A` |
| Low WRAM mirror | $1F9F | 1 | Readback-dependent counter incremented with an upper limit of $FF. On the decrement branch, bit 7 of the result triggers a clear. | `84:9D11`, `84:9D16`, `84:9D1B`, `84:9D20` |
| Ride Armor $0E18 | +$00 | 1 | Nonzero required for the alternate attempt. | `84:9B28` |
| Ride Armor $0E18 | +$05 | 2 | Vehicle X sets the sign of the stored reaction. | `84:9D8E` |
| Ride Armor $0E18 | +$26 | 1 | Receives $79 on every nonnegative contact amount. | `84:9D87` |
| Ride Armor $0E18 | +$27 | 1 | Vehicle HP. The full amount is subtracted from bits 0..6 and bit 7 is set. | `84:9DAB`, `84:9DB3`, `84:9DB8`, `84:9DBD` |
| Ride Armor $0E18 | +$30 | 1 | Nonzero rejects contact. Increments on an accepted zero or positive amount. | `84:9B2D`, `84:9D82` |
| Ride Armor $0E18 | +$33 | 1 | Vehicle direction. Bit 6 enters V through BIT. | `84:9D95`, `84:9DA0` |
| Ride Armor $0E18 | +$3F | 1 | Signed response magnitude capped at seven, independent of the HP debit. | `84:9DA8` |
| Object $07 in $1428 pool | +$01 | 1 | Even displacement into the state table. Contact selects $0A and a parent abort can replace this with $10. | `81:AE24`, `81:AE39`, `81:AE5B` |
| Object $07 in $1428 pool | +$0B | 1 | The ordinary producer clears this child subtype before calling the contact selector. | `81:CDF2` |
| Object $07 in $1428 pool | +$0C | 2 | Owner direct-page base copied by TDC into the child. Indirect reads use parent +$11 for flags and +$37 for the abort test. | `81:CE0C`, `81:AE20`, `81:AE55` |
| Object $07 in $1428 pool | +$26 | 1 | Ordinary creation selects two or $FF. Stopping or hitting a wall can overwrite $FF before the contact gate. | `81:CF6A`, `81:CF70`, `81:AF43`, `81:AF58`, `81:AE33` |
| Object $07 in $1428 pool | +$3A | 1 | Held-player latch. Parent abort releases the player only if this byte is nonzero. | `81:AE41`, `81:AE63`, `81:AE67` |
| Type $07 producer direct page | +$0B | 1 | A nonzero parent subtype forces ordinary damage without consuming a draw. | `81:CF58` |
| Type $07 producer direct page | +$36 | 1 | Reset before allocation. A failed allocation increments it. | `81:CDE0`, `81:CE16` |
| Kuwanger direct page | +$3C | 1 | Latch with bit 7 set during lift. A ceiling contact clears it before staging four damage points. | `87:9170`, `87:917B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B6D7` | `03 9B 84` | encoded | `84:9B03` | `81:B6D6` | Penguin body test. |
| `87:8CD2` | `03 9B 84` | encoded | `84:9B03` | `87:8CD1` | Kuwanger body test. |
| `87:8CE1` | `70 91` | `87` | `87:9170` | `87:8CE0` | Check the separate lift after the optional body call. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Test against the player at $0BA8. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Player route after overlap. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Test against the vehicle at $0E18. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Vehicle route after overlap. |
| `80:F7A1` | `17 F8` | `80` | `80:F817` | `80:D4FD` | Object ID $07 selects this program-bank word at $F793 plus $0E. |
| `80:F818` | `1E AE 81` | encoded | `81:AE1E` | `80:F817` | Type $07 actor. |
| `81:AE2A` | `43 9B 84` | encoded | `84:9B43` | `81:AE29` | Separate weapon scan before the body test. |
| `81:AE2E` | `03 9B 84` | encoded | `84:9B03` | `81:AE2D` | The child branches on the body return code. |
| `81:AE3C` | `14 9F 84` | encoded | `84:9F14` | `81:AE3B` | Hold the player after a high-bit contact. |
| `81:AE6A` | `79 9F 84` | encoded | `84:9F79` | `81:AE69` | Release on parent abort. |
| `87:9183` | `2A 9F 84` | encoded | `84:9F2A` | `87:9182` | Kuwanger ceiling impact stages four. |
| `82:A612` | `25 9F 84` | encoded | `84:9F25` | `82:A611` | Consume two pending points without the hurt setup. |
| `81:CDBB` | `D4 CD` | `81` | `81:CDD4` | `81:CDB6` | Producer offset $02 creates the ordinary child. |
| `81:CDE5` | `58 83 82` | encoded | `82:8358` | `81:CDE4` | Allocate an ordinary object. |
| `81:CDF9` | `38 CF` | `81` | `81:CF38` | `81:CDF8` | Classify ordinary object contact after allocation. |
| `81:CF5D` | `86 90 84` | encoded | `84:9086` | `81:CF5C` | Conditional random draw for a zero parent subtype. |
| `81:AE7A` | `0F AF` | `81` | `81:AF0F` | `81:AE26` | State $02 movement before testing contact. |
| `81:AE82` | `C4 AF` | `81` | `81:AFC4` | `81:AE26` | State $0A after capture. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4E9

Resolve the object handler in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y.
80:D4F3  16   8   SEP #$20          ; The ordinary object sweep has byte indices. Restore byte A before indexing the stub table.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the object ID for a word table.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $07 uses the pointer at $80:F7A1.
```

### 80:F817

Bridge the object sweep to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F817   8   8   JSL $81AE1E       ; Call the type $07 actor with both widths at eight.
80:F81B   8   8   RTS               ; Return to the ordinary sweep.
```

### 81:AE1E

Use a nonzero contact result and a negative code to enter capture.

```asm
; Source    M   X   Instruction       Interpretation
81:AE1E   8   8   LDY #$11
81:AE20   8   8   LDA ($0C),Y       ; Read parent +$11 through the stored short pointer.
81:AE22   8   8   STA $11           ; Copy the flags to this actor.
81:AE24   8   8   LDX $01
81:AE26   8   8   JSR ($AE78,X)     ; Dispatch the state first. It may replace +$26 before the contact check.
81:AE29   8   8   JSL $849B43       ; Run the separate weapon scan.
81:AE2D   8   8   JSL $849B03       ; Test body contact regardless of the weapon return code.
81:AE31   8   8   BEQ $81:AE4D      ; Zero means no capture.
81:AE33   8   8   LDA $26           ; Reload the actual contact code from the actor.
81:AE35   8   8   BPL $81:AE4D      ; Only a code with bit 7 set enters capture.
81:AE37   8   8   LDA #$0A
81:AE39   8   8   STA $01           ; Select the carry state at table offset $0A.
81:AE3B   8   8   JSL $849F14       ; Lock the player with action $16.
81:AE3F   8   8   LDA #$01
81:AE41   8   8   STA $3A           ; Remember that this child holds the player.
81:AE43   8   8   LDA #$0C
81:AE45   8   8   JSL $848F07       ; Select script $0C.
81:AE49   8   8   STZ $1A           ; Clear the low byte of horizontal speed.
81:AE4B   8   8   STZ $1B           ; Clear the high byte too.
81:AE4D   8   8   LDA $01
81:AE4F   8   8   CMP #$10
81:AE51   8   8   BEQ $81:AE6D      ; Already in state $10, skip the parent abort test.
81:AE53   8   8   LDY #$37
81:AE55   8   8   LDA ($0C),Y       ; Read parent +$37.
81:AE57   8   8   BEQ $81:AE6D      ; Continue normally while the parent byte is zero.
81:AE59   8   8   LDA #$10
81:AE5B   8   8   STA $01           ; Select the terminal state.
81:AE5D   8   8   STZ $02           ; Reset the first substate byte.
81:AE5F   8   8   STZ $03           ; Reset the second substate byte.
81:AE61   8   8   STZ $27           ; Zero the HP byte.
81:AE63   8   8   LDA $3A
81:AE65   8   8   BEQ $81:AE6D      ; Skip release if this actor holds no capture.
81:AE67   8   8   STZ $3A           ; Clear the latch before the release call.
81:AE69   8   8   JSL $849F79       ; Release the player even if the same update just selected capture.
81:AE6D   8   8   LDA $00
81:AE6F   8   8   BNE $81:AE74      ; Active records take the shared update.
81:AE71   8   8   STZ $01           ; Reset the main state on an inactive record.
81:AE73   8   8   RTL
```

### 81:AE74

Return from an active object.

```asm
; Source    M   X   Instruction       Interpretation
81:AE74   8   8   JML $8280B4       ; Tail-call the shared update.
```

### 81:AF0F

Move the ordinary child before contact processing.

```asm
; Source    M   X   Instruction       Interpretation
81:AF0F   8   8   LDA $11
81:AF11   8   8   ASL A
81:AF12   8   8   ASL A
81:AF13   8   8   BCC $81:AF1B      ; Test the copied facing bit.
81:AF15   8   8   JSL $828174       ; Apply the first directed movement.
81:AF19   8   8   BRA $81:AF1F      ; Continue with the side-contact check.
```

### 81:AF1B

Apply the opposite ordinary movement.

```asm
; Source    M   X   Instruction       Interpretation
81:AF1B   8   8   JSL $828195       ; Rejoin at the same terrain call.
```

### 81:AF1F

Replace the special code on a side contact in state $02.

```asm
; Source    M   X   Instruction       Interpretation
81:AF1F   8   8   JSL $8491BE       ; Refresh contact bits after directional movement.
81:AF23   8   8   LDA $2B
81:AF25   8   8   AND #$03
81:AF27   8   8   BEQ $81:AF46      ; Check for a stop separately if neither side was touched.
81:AF29   8   8   LDA #$06
81:AF2B   8   8   JSL $848F07       ; Select script $06.
81:AF2F   8   8   LDA #$10
81:AF31   8   8   JSL $84A311       ; Request the contact effect.
81:AF35   8   8   LDA #$3C
81:AF37   8   8   STA $38           ; Arm a 60-count delay.
81:AF39   8   8   LDA #$06
81:AF3B   8   8   STA $01           ; Select state $06.
81:AF3D   8   8   LDA #$01
81:AF3F   8   8   STA $37           ; Set the local flag.
81:AF41   8   8   LDA #$02
81:AF43   8   8   STA $26           ; Write two before returning to the contact wrapper.
81:AF45   8   8   RTS
```

### 81:AF46

Replace the special code when horizontal speed reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
81:AF46   8   8   REP #$20
81:AF48  16   8   LDA $1A           ; Load the full velocity word.
81:AF4A  16   8   SEP #$20
81:AF4C   8   8   BNE $81:AF5A      ; A nonzero word keeps the current code.
81:AF4E   8   8   LDA #$1E
81:AF50   8   8   STA $38           ; Store a 30-count delay.
81:AF52   8   8   LDA #$04
81:AF54   8   8   STA $01           ; Select state $04.
81:AF56   8   8   LDA #$02
81:AF58   8   8   STA $26           ; Write two on this stop path as well.
81:AF5A   8   8   JSL $848EEA       ; Advance the animation before returning.
81:AF5E   8   8   RTS
```

### 81:B6D6

Call from the Penguin combat tail after its local hit processing.

```asm
; Source    M   X   Instruction       Interpretation
81:B6D6   8   8   JSL $849B03       ; Enter with byte A and indices. The return code is not used here.
81:B6DA   8   8   LDA $0BCF         ; Read the player HP byte after the contact attempt.
81:B6DD   8   8   AND #$7F
81:B6DF   8   8   BNE $81:B6E5      ; A positive low-seven-bit value skips the suppression write.
81:B6E1   8   8   LDA #$01
81:B6E3   8   8   STA $30           ; Set the local suppression byte when no player HP remains.
81:B6E5   8   8   JML $8280B4       ; Tail-call the actor update.
```

### 81:CDB4

Select one of six parent steps by even offset.

```asm
; Source    M   X   Instruction       Interpretation
81:CDB4   8   8   LDX $02
81:CDB6   8   8   JMP ($CDB9,X)     ; Offset $02 selects the ordinary type $07 producer.
```

### 81:CDD4

Allocate the ordinary child before choosing its damage code.

```asm
; Source    M   X   Instruction       Interpretation
81:CDD4   8   8   JSL $848EEA       ; Advance the animation before reading its marker.
81:CDD8   8   8   LDA $0F
81:CDDA   8   8   BNE $81:CE18      ; A nonzero marker returns without a request.
81:CDDC   8   8   LDA #$04
81:CDDE   8   8   STA $02           ; Enter the response step.
81:CDE0   8   8   STZ $36           ; Clear the parent result byte.
81:CDE2   8   8   REP #$10
81:CDE4   8  16   JSL $828358       ; Search the eight-slot $1428 pool. Return with byte A and word X.
81:CDE8   8  16   BNE $81:CE14      ; Failure bypasses the damage roll.
81:CDEA   8  16   INC $0000,X       ; Claim the slot.
81:CDED   8  16   LDA #$07
81:CDEF   8  16   STA $000A,X       ; Set object ID $07.
81:CDF2   8  16   STZ $000B,X       ; Choose ordinary subtype zero.
81:CDF5   8  16   STZ $0028,X       ; Clear the initial response row.
81:CDF8   8  16   JSR $CF38         ; Choose direct damage or capture while X still indexes the child.
81:CDFB   8  16   REP #$20
81:CDFD  16  16   LDA $08
81:CDFF  16  16   CLC
81:CE00  16  16   ADC #$000B
81:CE03  16  16   STA $0008,X       ; Spawn at parent integer Y plus eleven.
81:CE06  16  16   LDA $05
81:CE08  16  16   STA $0005,X       ; Copy parent integer X.
81:CE0B  16  16   TDC
81:CE0C  16  16   STA $000C,X       ; Store the parent direct page as a short pointer.
81:CE0F  16  16   SEP #$30          ; Restore both byte widths.
81:CE11   8   8   INC $39           ; Increment the parent notification byte.
81:CE13   8   8   RTS
```

### 81:CE14

Report allocation failure without spending a roll.

```asm
; Source    M   X   Instruction       Interpretation
81:CE14   8  16   SEP #$30          ; Restore byte indices on failure.
81:CE16   8   8   INC $36           ; Increment the result byte instead of claiming an object.
81:CE18   8   8   RTS               ; The marker wait also returns here.
```

### 81:CF38

Check the parent facing bit and form a horizontal comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:CF38   8  16   LDA $11
81:CF3A   8  16   AND #$40
81:CF3C   8  16   REP #$20
81:CF3E  16  16   BEQ $81:CF4D      ; A clear bit 6 takes a second copy of the same calculation.
81:CF40  16  16   LDA $05
81:CF42  16  16   SEC
81:CF43  16  16   SBC $1E4D         ; Subtract camera X from parent X in words.
81:CF46  16  16   CMP #$0080        ; Compare against 128 pixels.
81:CF49  16  16   SEP #$20
81:CF4B   8  16   BRA $81:CF58      ; Skip the duplicate calculation. The following subtype load replaces Z.
```

### 81:CF4D

Select the code from the parent subtype and two bits of one draw.

```asm
; Source    M   X   Instruction       Interpretation
81:CF4D  16  16   LDA $05
81:CF4F  16  16   SEC
81:CF50  16  16   SBC $1E4D         ; The second path also subtracts the camera origin from parent X.
81:CF53  16  16   CMP #$0080        ; No later choice consumes this carry before it is overwritten.
81:CF56  16  16   SEP #$20
81:CF58   8  16   LDA $0B           ; Read parent +$0B, independent of the cleared child subtype.
81:CF5A   8  16   BNE $81:CF68      ; A nonzero parent subtype selects two without any random draw.
81:CF5C   8  16   JSL $849086       ; Advance the shared seed once, preserving word X.
81:CF60   8  16   LSR A
81:CF61   8  16   BCC $81:CF6E      ; Bit 0 clear selects $FF.
81:CF63   8  16   LSR A
81:CF64   8  16   LSR A
81:CF65   8  16   LSR A
81:CF66   8  16   BCC $81:CF6E      ; After four shifts in total, bit 3 clear also selects $FF.
81:CF68   8  16   LDA #$02
81:CF6A   8  16   STA $0026,X       ; Store two if forced or if both bits are set. That is 64 of the 256 possible low bytes.
81:CF6D   8  16   RTS
```

### 81:CF6E

Write the special contact selector.

```asm
; Source    M   X   Instruction       Interpretation
81:CF6E   8  16   LDA #$FF
81:CF70   8  16   STA $0026,X       ; Store $FF in the child. The player route leaves HP unchanged for this code.
81:CF73   8  16   RTS
```

### 82:A606

Use the short pending-damage entry on a countdown.

```asm
; Source    M   X   Instruction       Interpretation
82:A606  16   8   SEP #$30          ; Force byte widths before processing the timer.
82:A608   8   8   DEC $33           ; Decrement the context-local timer.
82:A60A   8   8   BNE $82:A619      ; Only expiry charges the amount.
82:A60C   8   8   LDA #$02
82:A60E   8   8   STA $0BCE         ; Stage two points.
82:A611   8   8   JSL $849F25       ; Skip the usual setup of hurt and lock bytes.
82:A615   8   8   LDA #$B4
82:A617   8   8   STA $33           ; Reload 180 for the next cycle.
82:A619   8   8   LDX $02
82:A61B   8   8   JMP ($A61E,X)     ; Continue via the local bank-$82 substate table.
```

### 84:9B03

Choose the player or the separate vehicle slot.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10          ; Widen X and Y only. A remains eight bits as in the callers.
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Reject an exactly zero HP byte. A lone high bit passes this check.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require nonzero +$0E. No +$30 check occurs here.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero global gate blocks both target paths.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero player +$8A redirects to the vehicle path.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; Player +$88 has the same effect.
84:9B1C   8  16   LDX #$0BA8        ; Choose the player record as the target.
84:9B1F   8  16   JSL $849C0E       ; The descriptor helper returns overlap in carry.
84:9B23   8  16   BCC $84:9B3E      ; On a miss, return zero without trying the vehicle.
84:9B25   8  16   JMP $9D07         ; A bank-local jump shares the final RTL with the original long call.
```

### 84:9B28

Check the alternate target only after a player gate redirected the call.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; A vacant vehicle slot ends this attempt.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Vehicle +$30 blocks another hit.
84:9B32   8  16   LDX #$0E18        ; Select the fixed Ride Armor record.
84:9B35   8  16   JSL $849C0E       ; Use the same overlap helper against the vehicle.
84:9B39   8  16   BCC $84:9B3E      ; A miss returns zero with no fallback to the player.
84:9B3B   8  16   JMP $9D7E         ; Enter the vehicle response with word indices.
```

### 84:9B3E

Return no contact after a failed gate or overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indices.
84:9B40   8   8   LDA #$00          ; A = 0 and Z = 1 distinguish rejection.
84:9B42   8   8   RTL
```

### 84:9B79

Shared rejection exit for zero actor HP.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Select both byte widths. The weapon scan also uses this return.
84:9B7B   8   8   LDA #$00          ; Report a zero result.
84:9B7D   8   8   RTL
```

### 84:9C0E

Require a nonzero descriptor for the calling actor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read a word at actor +$20 through the direct page.
84:9C11   8  16   BNE $84:9C16      ; A valid pointer proceeds to the target.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Missing actor descriptor returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Require a nonzero descriptor for the selected target.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; X is $0BA8 or $0E18. Load the corresponding +$20 pointer.
84:9C19   8  16   BNE $84:9C1E      ; The full geometry path compares signed offsets and inclusive extents.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; No target descriptor means no overlap.
84:9C1D   8  16   RTL
```

### 84:9D01

Keep the final geometry comparison in carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01  16  16   SEP #$20          ; Narrow A after the word comparisons.
84:9D03   8  16   PLD               ; Restore the actor direct page, then X and Y. None of the pulls changes carry.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; A shared edge qualifies on both axes. The caller branches on carry.
```

### 84:9D07

Update a separate byte counter before checking contact damage.

```asm
; Source    M   X   Instruction       Interpretation
84:9D07   8  16   STA $700505       ; Store the incoming accumulator byte at the long address.
84:9D0B   8  16   CMP $700505       ; Compare the byte read back with A.
84:9D0F   8  16   BEQ $84:9D1B      ; An equal read takes the increment path.
84:9D11   8  16   DEC $1F9F         ; On mismatch decrement the byte modulo 256.
84:9D14   8  16   BPL $84:9D23      ; Retain the decremented result when bit 7 is clear.
84:9D16   8  16   STZ $1F9F         ; Clear any result with bit 7 set, including an underflow from zero.
84:9D19   8  16   BRA $84:9D23      ; Rejoin the player damage test.
```

### 84:9D1B

Limit the increment side to $FF.

```asm
; Source    M   X   Instruction       Interpretation
84:9D1B   8  16   INC $1F9F         ; Increment on equality.
84:9D1E   8  16   BNE $84:9D23      ; A nonzero result skips the correction.
84:9D20   8  16   DEC $1F9F         ; Undo a wrap to zero, leaving $FF.
```

### 84:9D23

Return contact separately from the player HP debit.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26           ; Read the current actor damage or special-contact byte.
84:9D25   8  16   BEQ $84:9D79      ; Zero returns one without entering hurt.
84:9D27   8  16   BMI $84:9D79      ; A high-bit value also returns one. The caller may interpret its original +$26.
84:9D29   8  16   INC $0BD8         ; Increment the player lock at +$30.
84:9D2C   8  16   INC $0C32         ; Increment player +$8A, redirecting a subsequent body test.
84:9D2F   8  16   LDA #$0E
84:9D31   8  16   STA $0BAA         ; Choose hurt action $0E.
84:9D34   8  16   STZ $0BAB         ; Reset the action substate.
84:9D37   8  16   LDA $26
84:9D39   8  16   STA $0000         ; Use one byte of scratch for the debit.
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04
84:9D41   8  16   BEQ $84:9D4B      ; Chest bit 2 clear leaves full damage.
84:9D43   8  16   LSR $0000         ; Shift the amount right. The old low bit enters carry.
84:9D46   8  16   BCC $84:9D4B      ; Even amounts need no correction.
84:9D48   8  16   INC $0000         ; Round odd halves up. One point remains one.
84:9D4B   8  16   LDA $0BCF
84:9D4E   8  16   AND #$7F          ; Remove the old HP flag.
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000         ; Subtract the adjusted damage in binary byte arithmetic.
84:9D54   8  16   STA $0BCF         ; Commit the provisional result.
84:9D57   8  16   BEQ $84:9D5B      ; An exact zero takes the lethal path.
84:9D59   8  16   BPL $84:9D66      ; Only a positive result skips that path.
84:9D5B   8  16   STZ $0BCF         ; Clamp a zero or negative result to zero.
84:9D5E   8  16   LDA #$0C
84:9D60   8  16   STA $0BAA         ; Replace hurt with action $0C.
84:9D63   8  16   STZ $0BAB         ; Clear the substate again.
84:9D66   8  16   LDA #$80
84:9D68   8  16   TSB $0BCF         ; Set the HP flag even after a lethal hit, yielding $80.
84:9D6B   8  16   LDA #$00
84:9D6D   8  16   LDY $05           ; Load the actor integer X as a word.
84:9D6F   8  16   CPY $0BAD
84:9D72   8  16   BCC $84:9D76      ; Unsigned actor X below player X selects zero. Equality follows the $40 path.
84:9D74   8  16   LDA #$40
84:9D76   8  16   STA $0C11         ; Store the full direction byte at player +$69.
84:9D79   8  16   SEP #$10          ; The two no-damage branches rejoin here.
84:9D7B   8   8   LDA #$01          ; A = 1 and Z = 0 report an overlap.
84:9D7D   8   8   RTL
```

### 84:9D7E

Separate vehicle recoil strength from the amount subtracted.

```asm
; Source    M   X   Instruction       Interpretation
84:9D7E   8  16   LDA $26
84:9D80   8  16   BMI $84:9DC5      ; A high-bit contact takes the special return. Zero enters the full reaction.
84:9D82   8  16   INC $0E48         ; Increment the same vehicle +$30 gate checked at entry.
84:9D85   8  16   LDA #$79
84:9D87   8  16   STA $0E3E         ; Store $79 at vehicle +$26.
84:9D8A   8  16   LDA #$00
84:9D8C   8  16   LDY $05
84:9D8E   8  16   CPY $0E1D
84:9D91   8  16   BCC $84:9D95      ; Unsigned actor X below vehicle X selects zero. Equality selects $40.
84:9D93   8  16   LDA #$40
84:9D95   8  16   STA $0E4B         ; Store the vehicle direction mask.
84:9D98   8  16   LDA $26
84:9D9A   8  16   CMP #$08
84:9D9C   8  16   BCC $84:9DA0      ; Amounts below eight pass through unchanged.
84:9D9E   8  16   LDA #$07          ; Cap only the magnitude written to vehicle +$3F.
84:9DA0   8  16   BIT $0E4B         ; BIT copies direction bit 6 into V.
84:9DA3   8  16   BVC $84:9DA8      ; Keep the positive value when V is clear.
84:9DA5   8  16   EOR #$FF
84:9DA7   8  16   INC A             ; Complete the two's complement for a negative response.
84:9DA8   8  16   STA $0E57         ; Write the signed byte in the range -7..7.
84:9DAB   8  16   LDA $0E3F
84:9DAE   8  16   AND #$7F
84:9DB0   8  16   SEC
84:9DB1   8  16   SBC $26           ; Subtract the original +$26, without the cap or player armor reduction.
84:9DB3   8  16   STA $0E3F         ; Store the provisional subtraction result before clamping.
84:9DB6   8  16   BPL $84:9DBB      ; Keep zero or positive HP.
84:9DB8   8  16   STZ $0E3F         ; Clamp a negative result to zero.
84:9DBB   8  16   LDA #$80
84:9DBD   8  16   TSB $0E3F         ; Set the high HP flag.
84:9DC0   8  16   SEP #$10          ; Restore byte indices.
84:9DC2   8   8   LDA #$01          ; Return one for any ordinary vehicle reaction.
84:9DC4   8   8   RTL
```

### 84:9DC5

Preserve the negative contact code on the vehicle route.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC5   8  16   SEP #$90          ; Set N and the index-width bit. A retains the original $80..$FF value and Z stays clear.
84:9DC7   8   8   RTL               ; Return directly, without changing vehicle state.
```

### 84:9F14

Install the capture lock.

```asm
; Source    M   X   Instruction       Interpretation
84:9F14   8   8   LDA #$08
84:9F16   8   8   STA $0BD7         ; Write eight to player +$2F.
84:9F19   8   8   STA $0BD8         ; Use the same value for player +$30.
84:9F1C   8   8   LDA #$16
84:9F1E   8   8   STA $0BAA         ; Select action $16.
84:9F21   8   8   STZ $0BAB         ; Reset the substate.
84:9F24   8   8   RTL
```

### 84:9F25

Consume pending damage without priming hurt.

```asm
; Source    M   X   Instruction       Interpretation
84:9F25   8   8   PHP               ; Save caller status.
84:9F26   8   8   SEP #$30          ; Force both widths to eight.
84:9F28   8   8   BRA $84:9F3D      ; Jump directly to the amount read at $84:9F3D.
```

### 84:9F2A

Apply the pending amount with or without the optional hurt setup.

```asm
; Source    M   X   Instruction       Interpretation
84:9F2A   8   8   PHP               ; Save the status register on full entry.
84:9F2B   8   8   SEP #$30
84:9F2D   8   8   INC $0BD8         ; Increment player +$30.
84:9F30   8   8   LDA #$08
84:9F32   8   8   STA $0BD7         ; Store eight in player +$2F.
84:9F35   8   8   LDA #$0E
84:9F37   8   8   STA $0BAA         ; Choose action $0E.
84:9F3A   8   8   STZ $0BAB         ; Clear the substate only on full entry.
84:9F3D   8   8   LDA $0BCE         ; Both routes read player +$26. Neither clears it here.
84:9F40   8   8   BEQ $84:9F72      ; A zero amount still sets the HP flag.
84:9F42   8   8   STA $0000         ; Copy the debit to scratch.
84:9F45   8   8   LDA $1F99
84:9F48   8   8   BIT #$04
84:9F4A   8   8   BEQ $84:9F54      ; Skip mitigation when body bit 2 is clear.
84:9F4C   8   8   LSR $0000         ; Halve in byte arithmetic.
84:9F4F   8   8   BCC $84:9F54      ; Even amounts already have the final value.
84:9F51   8   8   INC $0000         ; Add one for an odd input.
84:9F54   8   8   LDA $0BCF
84:9F57   8   8   AND #$7F
84:9F59   8   8   SEC
84:9F5A   8   8   SBC $0000         ; Subtract the adjusted amount from low-seven-bit HP.
84:9F5D   8   8   STA $0BCF         ; Write the tentative result.
84:9F60   8   8   BEQ $84:9F64      ; Zero selects the lethal response.
84:9F62   8   8   BPL $84:9F72      ; A positive result skips it.
84:9F64   8   8   STZ $0BCF         ; Clamp depleted HP.
84:9F67   8   8   LDA #$0C
84:9F69   8   8   STA $0BAA         ; Select action $0C.
84:9F6C   8   8   STA $0C12         ; Also write $0C to player +$6A, a difference from direct contact.
84:9F6F   8   8   STZ $0BAB         ; Clear the substate.
84:9F72   8   8   LDA #$80
84:9F74   8   8   TSB $0BCF         ; Flag the HP byte.
84:9F77   8   8   PLP               ; Restore the original flags, including widths and condition codes.
```

### 84:9F78

Return under the saved status.

```asm
; Source    M   X   Instruction       Interpretation
84:9F78   8   8   RTL               ; The shown callers enter with byte widths. Restored condition codes do not report HP.
```

### 84:9F79

Release the player.

```asm
; Source    M   X   Instruction       Interpretation
84:9F79   8   8   STZ $0BD8         ; Clear player +$30.
84:9F7C   8   8   LDA #$08
84:9F7E   8   8   STA $0BAA         ; Select action $08.
84:9F81   8   8   STZ $0BAB         ; Reset the substate.
84:9F84   8   8   RTL
```

### 87:8CC9

Kuwanger applies local exclusions before the same test.

```asm
; Source    M   X   Instruction       Interpretation
87:8CC9   8   8   LDA $38
87:8CCB   8   8   BNE $87:8CE0      ; A nonzero +$38 skips contact but still reaches the capture check.
87:8CCD   8   8   LDA $39
87:8CCF   8   8   BNE $87:8CE0      ; The local hit timer also suppresses this call.
87:8CD1   8   8   JSL $849B03       ; Run the common test before checking the ceiling.
87:8CD5   8   8   LDA $0BCF
87:8CD8   8   8   AND #$7F
87:8CDA   8   8   BNE $87:8CE0      ; Skip the suppression write if player HP remains.
87:8CDC   8   8   LDA #$01
87:8CDE   8   8   STA $30           ; Set +$30 after a lethal result.
87:8CE0   8   8   JSR $9170         ; Process a pending capture regardless of which contact gate was taken.
87:8CE3   8   8   LDA $39
87:8CE5   8   8   BEQ $87:8CEE      ; Zero timer skips the decrement.
87:8CE7   8   8   DEC A
87:8CE8   8   8   STA $39           ; Consume one local timer tick.
87:8CEA   8   8   LSR A
87:8CEB   8   8   BCC $87:8CEE      ; A clear low bit takes the adjacent return.
87:8CED   8   8   RTL
```

### 87:9170

Kuwanger checks a pending ceiling impact after the body stage.

```asm
; Source    M   X   Instruction       Interpretation
87:9170   8   8   LDA $3C
87:9172   8   8   BPL $87:91A6      ; Only bit 7 set on the latch permits the test.
87:9174   8   8   LDA $0BD3
87:9177   8   8   AND #$08
87:9179   8   8   BEQ $87:9198      ; A clear ceiling bit continues the lift.
87:917B   8   8   STZ $3C           ; Consume the latch before charging damage.
87:917D   8   8   LDA #$04
87:917F   8   8   STA $0BCE         ; Stage four points of damage.
87:9182   8   8   JSL $849F2A       ; Take the full pending-damage entry.
87:9186   8   8   LDA $0BCF
87:9189   8   8   AND #$7F
87:918B   8   8   BNE $87:9191      ; Check low HP after the helper returns.
87:918D   8   8   LDA #$01
87:918F   8   8   STA $30           ; Set local suppression after a lethal impact.
87:9191   8   8   LDA #$20
87:9193   8   8   JSL $84A333       ; Invoke the impact service.
87:9197   8   8   RTS
```

### 87:9198

Advance the lift before the next ceiling test.

```asm
; Source    M   X   Instruction       Interpretation
87:9198   8   8   REP #$20
87:919A  16   8   LDA $0BB0
87:919D  16   8   SEC
87:919E  16   8   SBC #$0008        ; Subtract eight from integer player Y.
87:91A1  16   8   STA $0BB0         ; Store the new Y without touching the fraction.
87:91A4  16   8   SEP #$20
87:91A6   8   8   RTS               ; A clear latch high bit returns here directly.
```

## Sources

- `MegaEDXCore/Research/mmx1-boomer-kuwanger.json`
- `MegaEDXCore/Research/mmx1-ride-armor.json`
- `docs/bosses/review/boomer-kuwanger/Capture.md`
- `docs/objects/x1-ride-armor-source.json`
- `XSharp/Engine/Players/ArmorProfile.cs`
- `XSharp/Engine/PlayerArmor.cs`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-rangda-bangda.md`
- `docs/parity/native-code/x1/x1-boomer-kuwanger.md`
- `docs/parity/native-code/x1/x1-bosspider.md`
- `XSharp/Engine/Games/GameManager.cs`

## Open questions

- Static decoding only. No live test of simultaneous player and vehicle overlap, flag lifetimes, capture during a mounting transition or whole-scene equivalence. The gates are byte tests. Their values alone do not prove occupancy. M8/X8 at ordinary entry follows the byte-width sweeps and immediate operands. REP #$10 in the body helper accepts either incoming index width.
- The overlap routine uses short descriptor pointers under the active data bank. This review assumes the established $86 data bank and the usual low WRAM mirrors. The complete geometry is documented separately in the Rangda wall review.
- The $700505 write and read precede the damage test. Only the local counter arithmetic is documented. No assumption about the returned byte, its physical backing or the later use of $1F9F is needed.
- The pending helper uses byte arithmetic and handles negative results via N. Only small positive pending damage values are shown. An unbounded mathematical clamp would not describe arbitrary input bytes.
- This review covers the ordinary type $07 producer, contact classification and abort. Full travel, the alternate subtype and the timing of any encounter that reaches these branches are outside this review.
