# X1 — Unplaced proximity spawner for Launch Octopus

In X1 USA 1.0, type 2 selector $06 has no placement in the 13 inventoried X1 streams, but the handler is executable. It attempts to allocate an enemy on the first dispatch with both player distances below 128 pixels, then after each 120 further eligible dispatches. Pool exhaustion reloads the timer without advancing the generator. Success publishes enemy $07 at the event Y and a randomized 16-pixel column center near player X. The enemy directory resolves $07 to Launch Octopus, independently of type 2 selector $07. A new child still faces its own stage-clear gate. The parent checks camera lifetime after every outcome. It reads no event parameter at +$0B.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page | +$00 | 1 | Ordinary scan requires a nonzero byte. The alternate scan requires bit 7. Camera retirement clears the status. | `80:D3B9`, `80:D3BB`, `80:D3DA`, `80:D3DC`, `82:839A` |
| Type 2 event direct page | +$01 | 1 | Initialization flag. Only zero primes the countdown. | `81:FCDD`, `81:FCE6`, `82:839A` |
| Type 2 event direct page | +$02 | 1 | Countdown in eligible dispatches. Starts at one and reloads $78 after every attempt. Rejected proximity leaves it unchanged unless the slot retires. | `81:FCEA`, `81:FCF1`, `81:FCF3`, `81:FD2E`, `82:839C` |
| Type 2 event direct page | +$05 | 2 | Integer event X in pixels, used for proximity and camera lifetime. The child horizontal base is the player coordinate. | `81:FD35`, `82:8071` |
| Type 2 event direct page | +$08 | 2 | Integer event Y in pixels. Both predicates test it and the parent copies it directly to the child. | `81:FD1B`, `81:FD46`, `82:8080` |
| Type 2 event direct page | +$0A | 1 | Type 2 selector doubled to index a bank-local word. Selector $06 leads to this spawner. | `80:D3BD`, `80:D3C1`, `80:D3DE`, `80:D3E2` |
| Type 2 event direct page | +$0C | 2 | Optional offset to a linked byte in bank $7E. A nonzero offset enables a byte clear during parent retirement. | `82:838B`, `82:838D`, `82:8394` |
| Low WRAM | $0BAD | 2 | Integer player X. Supplies both the center of the proximity square and the base for randomized placement. | `81:FD0E`, `81:FD38` |
| Low WRAM | $0BB0 | 2 | Integer player Y used by the vertical proximity gate. | `81:FD49` |
| Low WRAM | $0BA6 | 2 | Generator state. For old word s, h is the high byte of (3*s) modulo 65536. The new high byte is h and the new low byte is (s+h) modulo 256. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B`, `81:FD01` |
| Low WRAM | $1E4D | 2 | Camera left in whole pixels. | `82:8073` |
| Low WRAM | $1E50 | 2 | Camera top in whole pixels. | `82:8082` |
| Regular enemy slot | +$00 | 2 | A free slot requires both bytes zero. The parent increments only the low status byte, leaving the high phase byte zero at publication. | `82:8326`, `82:8329`, `81:FD27`, `81:C429` |
| Regular enemy slot | +$05 | 2 | Child integer X. Add n for odd n and subtract n for even n from player X. Wrap at 16 bits, mask with $FFF0 and add eight. | `81:FD01`, `81:FD04`, `81:FD0E`, `81:FD11`, `81:FD15`, `81:FD18` |
| Regular enemy slot | +$08 | 2 | Child integer Y copied from the event. The parent does not write the neighboring fractional byte. | `81:FD1B`, `81:FD1D` |
| Regular enemy slot | +$0A | 1 | Enemy selector $07, resolved through the enemy dispatcher. The parent does not set the adjacent subtype byte. | `81:FD22`, `81:FD24`, `80:D556`, `80:D55A` |
| Launch Octopus direct page | +$01 | 1 | Enemy phase. Zero selects admission. After the delay the common initializer writes $02. | `81:C429`, `81:C42B`, `82:827F` |
| Launch Octopus direct page | +$02 | 1 | Initialization byte of the child. It is outside the leading word tested by the allocator. The child sets it on admission and clears it on the next phase. | `81:C436`, `81:C438`, `81:C448`, `81:C46C` |
| Launch Octopus direct page | +$34 | 1 | Independent timer initialized to 60 on admission. The same dispatch consumes the first count. | `81:C446`, `81:C459`, `81:C45B` |
| Low WRAM | $1F7A | 1 | Stage index. Values below nine select a record for the child admission check. | `84:AAD3`, `84:AAD6`, `84:AAD8` |
| Low WRAM | $1F86 + 2 * stage | 1 | Bit 6 suppresses fresh child admission for indices zero through eight. Only the low byte of each pair is read. | `84:AADA`, `84:AADC`, `84:AADF`, `84:AAE1` |
| Low WRAM | $1F23 | 1 | Incremented on the rejected child path before cleanup. | `84:AAE3` |
| Low WRAM | $0BAA | 2 | The admitted child requests player state $1E and clears the adjacent substate. | `84:9FE8`, `84:9FEB` |
| Low WRAM | $0C16 | 1 | Companion byte set to $1E by the player hold request. | `84:9FEE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Call the ordinary enemy dispatcher. |
| `80:F5BC` | `14 F6` | `80` | `80:F614` | `80:D3C1` | Event $06 selects $80:F5B0 + 2 * 6. The alternate scan at $80:D3E2 uses the same word. |
| `80:F615` | `DD FC 81` | encoded | `81:FCDD` | `80:F614` | Long call through the type 2 event $06 veneer. |
| `80:F901` | `EA F9` | `80` | `80:F9EA` | `80:D55A` | Enemy $07 selects $80:F8F3 + $0E. This is the regular actor directory. |
| `80:F9EB` | `29 C4 81` | encoded | `81:C429` | `80:F9EA` | The regular enemy $07 veneer calls the Launch Octopus controller. |
| `81:C42E` | `36 C4` | `81` | `81:C436` | `81:C42B` | First phase in the Launch Octopus word directory in bank $81. |
| `81:C43B` | `D3 AA 84` | encoded | `84:AAD3` | `81:C43A` | Child admission predicate for phase zero with +$02 clear. |
| `81:C441` | `98 83 82` | encoded | `82:8398` | `81:C440` | Direct entry to the slot word clears on failed child admission. |
| `81:C44B` | `E6 9F 84` | encoded | `84:9FE6` | `81:C44A` | Player state request made by the admitted child. |
| `81:C45F` | `7D 82 82` | encoded | `82:827D` | `81:C45E` | Common actor setup on the first child phase change. |
| `81:FCE4` | `61 FD` | `81` | `81:FD61` | `81:FCE3` | Shared jump to the parent camera test. |
| `81:FCED` | `33 FD` | `81` | `81:FD33` | `81:FCEC` | Local predicate returns zero when both distances are below the limit. |
| `81:FCF6` | `21 83 82` | encoded | `82:8321` | `81:FCF5` | Scan regular enemy slots for a zero leading word. Z set returns the address in X. |
| `81:FCFE` | `86 90 84` | encoded | `84:9086` | `81:FCFD` | Generator called with both widths at 16. The caller consumes only the low seven bits. |
| `81:FD31` | `E3 FC` | `81` | `81:FCE3` | `81:FD30` | Jump to the common exit with byte widths restored. |
| `81:FD62` | `6E 80 82` | encoded | `82:806E` | `81:FD61` | Post-update camera predicate. Carry set means outside the active region. |
| `81:FD68` | `87 83 82` | encoded | `82:8387` | `81:FD67` | Clean up the parent, returning directly to the veneer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Ordinary type 2 scan. Incoming widths before REP are illustrative. SEP establishes the handler widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Begin at event slot $1D08.
80:D3B6  16   8   TCD               ; Set D to the event base.
80:D3B7  16   8   SEP #$30          ; Force byte A and indices.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip only inactive status zero.
80:D3BD   8   8   LDA $0A           ; Load the selector.
80:D3BF   8   8   ASL A             ; Double the ID for a two-byte word directory.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; For ID $06 read the word at $80:F5BC.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry. A cleanup may return X16. The stride calculation does not use X.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by the event stride of $10 bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue below $1E08 for sixteen slots through $1DF8.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

The alternate scan calls the same directory with a different status filter.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Start at the same event pool.
80:D3D7  16   8   TCD               ; Install the current slot as direct page.
80:D3D8  16   8   SEP #$30          ; Use byte widths for the status and selector.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip status values with bit 7 clear.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; Double the ID to a byte offset.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Read the same directory as the ordinary scan.
80:D3E5   8   8   REP #$21          ; Widen A and clear carry independently of the handler. X width is immaterial in the stride path.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance one $10-byte slot.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue below $1E08.
80:D3F0  16   8   SEP #$30          ; Restore byte widths.
80:D3F2   8   8   RTS
```

### 80:D500

An ordinary enemy pass accepts the published status one.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at the same regular enemy pool as the allocator.
80:D505  16   8   TCD               ; Make the enemy the direct page.
80:D506  16   8   SEP #$30          ; Normalize both widths to eight bits.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive status zero.
80:D50C   8   8   JSR $D546         ; Dispatch an active enemy.
80:D50F   8   8   REP #$21          ; Widen A and clear carry for the stride.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Iterate below the allocator limit $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

The enemy ID indexes a separate directory from the parent selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot enemy X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot enemy Y.
80:D550  16   8   SEP #$20          ; Use byte A for flags and selector.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 at +$0E.
80:D556   8   8   LDA $0A           ; Read the selector written by the parent.
80:D558   8   8   ASL A             ; Double $07 to the byte offset $0E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the code word at $80:F901 for the spawned child.
```

### 80:F614

Type 2 event $06 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F614   8   8   JSL $81FCDD       ; Enter the spawner with D selecting the parent and both widths at eight bits.
80:F618   8   8   RTS               ; Return through the outer short call frame.
```

### 80:F9EA

Launch Octopus veneer on the regular enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:F9EA   8   8   JSL $81C429       ; Enter the actor phase dispatcher in bank $81.
80:F9EE   8   8   RTS               ; Return to the actor loop.
```

### 81:C429

Read the phase of the child.

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01           ; The allocator matched a zero leading word. Publication changed only its low byte, leaving phase zero.
81:C42B   8   8   JMP ($C42E,X)     ; Phase zero selects $81:C436 if unchanged before dispatch.
```

### 81:C436

Launch Octopus phase zero tests its own initialization byte.

```asm
; Source    M   X   Instruction       Interpretation
81:C436   8   8   LDA $02           ; Read child +$02, outside the word tested by the allocator.
81:C438   8   8   BNE $81:C459      ; A nonzero byte bypasses initial admission and resumes the child timer.
81:C43A   8   8   JSL $84AAD3       ; Test the current stage and clear bit.
81:C43E   8   8   BEQ $81:C444      ; Z set allows initialization.
81:C440   8   8   JML $828398       ; Z clear discards this child through the three-word cleanup, bypassing the linked-byte clear.
```

### 81:C444

Successful admission starts a separate sixty-dispatch delay, including this first update.

```asm
; Source    M   X   Instruction       Interpretation
81:C444   8   8   LDA #$3C
81:C446   8   8   STA $34           ; Write $3C to the child timer.
81:C448   8   8   INC $02           ; Mark the child phase initialized.
81:C44A   8   8   JSL $849FE6       ; Request player state $1E from the child.
81:C44E   8   8   LDA $1F26
81:C451   8   8   BEQ $81:C459      ; A zero control byte bypasses the optional command.
81:C453   8   8   LDA #$2E
81:C455   8   8   JSL $8087A2       ; Call the command service only on the nonzero path. Its internals are outside this trace.
81:C459   8   8   DEC $34           ; Decrement the timer immediately on admission.
81:C45B   8   8   BEQ $81:C45E      ; At zero proceed to the child phase change.
81:C45D   8   8   RTL               ; Otherwise remain in phase zero.
```

### 81:C45E

Finish the child admission delay and prepare the entrance.

```asm
; Source    M   X   Instruction       Interpretation
81:C45E   8   8   JSL $82827D       ; Invoke common actor setup, which writes phase $02.
81:C462   8   8   LDA $11
81:C464   8   8   AND #$0E
81:C466   8   8   STA $33           ; Save bits 1 through 3 of the actor attribute at +$11.
81:C468   8   8   LDA #$04
81:C46A   8   8   STA $12           ; Set +$12 to four.
81:C46C   8   8   STZ $02           ; Clear the child initialization byte for the new phase.
81:C46E   8   8   STZ $36           ; Clear +$36.
81:C470   8   8   LDA #$FF
81:C472   8   8   STA $2F           ; Set +$2F to $FF.
81:C474   8   8   STZ $39           ; Begin clearing the child fields at +$39, +$3A and +$3C.
81:C476   8   8   STZ $3A
81:C478   8   8   STZ $3C
81:C47A   8   8   LDA #$03
81:C47C   8   8   STA $0C           ; Set +$0C to three.
81:C47E   8   8   STZ $3B           ; Clear +$3B.
81:C480   8   8   LDA #$04
81:C482   8   8   STA $26           ; Write four to +$26.
81:C484   8   8   REP #$20          ; Widen A for the parameter word.
81:C486  16   8   LDA #$C607
81:C489  16   8   STA $20           ; Set +$20 to $C607.
81:C48B  16   8   SEP #$20          ; Restore byte A before returning.
81:C48D   8   8   RTL
```

### 81:FCDD

Test the initialization byte.

```asm
; Source    M   X   Instruction       Interpretation
81:FCDD   8   8   LDA $01           ; Read the parent phase.
81:FCDF   8   8   BEQ $81:FCE6      ; Zero enters initialization.
81:FCE1   8   8   BRA $81:FCEC      ; Every nonzero phase bypasses initialization and tests proximity.
```

### 81:FCE3

Exit stub reached from $81:FD30.

```asm
; Source    M   X   Instruction       Interpretation
81:FCE3   8   8   JMP $FD61         ; Forward the current parent slot to its camera lifetime test.
```

### 81:FCE6

Prime the first eligible dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:FCE6   8   8   INC $01           ; Advance phase zero to one.
81:FCE8   8   8   LDA #$01
81:FCEA   8   8   STA $02           ; Set the timer to one and fall through immediately.
```

### 81:FCEC

Only an eligible update decrements the timer. The allocator returns with wider indices.

```asm
; Source    M   X   Instruction       Interpretation
81:FCEC   8   8   JSR $FD33         ; Call the two-axis predicate.
81:FCEF   8   8   BNE $81:FD30      ; Nonzero skips the decrement but still reaches the lifetime check.
81:FCF1   8   8   DEC $02           ; Count one eligible dispatch.
81:FCF3   8   8   BNE $81:FD30      ; Time remaining skips allocation.
81:FCF5   8   8   JSL $828321       ; Search the regular enemy pool. The helper returns A8 and X16.
```

### 81:FCF9

Both allocator exits leave the index registers at 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
81:FCF9   8  16   BNE $81:FD2A      ; Z clear indicates exhaustion. Skip randomness and reload the timer.
```

### 81:FCFB

On success compute the randomized column and initialize the enemy before publishing its status.

```asm
; Source    M   X   Instruction       Interpretation
81:FCFB   8  16   REP #$20          ; Widen A for pixel arithmetic. X holds the word-sized slot address.
81:FCFD  16  16   JSL $849086       ; Advance the generator once. It preserves the child index and restores both widths.
81:FD01  16  16   AND #$007F        ; Keep n in the range 0 through 127.
81:FD04  16  16   BIT #$0001
81:FD07  16  16   BNE $81:FD0D      ; An odd n stays positive. An even n takes the negation path.
81:FD09  16  16   EOR #$FFFF        ; Complement then increment, producing 0, -2 through -126 for even n.
81:FD0C  16  16   INC A
81:FD0D  16  16   CLC               ; Clear carry for the displacement.
81:FD0E  16  16   ADC $0BAD         ; Add player X modulo 65536.
81:FD11  16  16   AND #$FFF0        ; Round the sum down to a multiple of sixteen.
81:FD14  16  16   CLC
81:FD15  16  16   ADC #$0008        ; Add eight to select the column center.
81:FD18  16  16   STA $0005,X       ; Store the child integer X coordinate.
81:FD1B  16  16   LDA $08           ; Read the parent Y coordinate.
81:FD1D  16  16   STA $0008,X       ; Copy it to child Y.
81:FD20  16  16   SEP #$20          ; Return to byte A while retaining word X.
81:FD22   8  16   LDA #$07
81:FD24   8  16   STA $000A,X       ; Set the regular enemy ID to $07.
81:FD27   8  16   INC $0000,X       ; Increment the zero status byte to one after the position and selector writes.
```

### 81:FD2A

Pool exhaustion and successful allocation converge here.

```asm
; Source    M   X   Instruction       Interpretation
81:FD2A   8  16   SEP #$10          ; Restore byte indices on both paths.
81:FD2C   8   8   LDA #$78
81:FD2E   8   8   STA $02           ; Reload $78 for another attempt after 120 eligible dispatches if the event stays resident.
```

### 81:FD30

All update outcomes reach the same exit.

```asm
; Source    M   X   Instruction       Interpretation
81:FD30   8   8   JMP $FCE3         ; Jump back to the bounds-check stub after a spawn, a failed attempt or a skipped update.
```

### 81:FD33

Take absolute differences of unsigned integer pixel coordinates, testing X before Y.

```asm
; Source    M   X   Instruction       Interpretation
81:FD33   8   8   REP #$20          ; Widen A to a word.
81:FD35  16   8   LDA $05           ; Read parent X.
81:FD37  16   8   SEC
81:FD38  16   8   SBC $0BAD         ; Subtract player X with carry set.
81:FD3B  16   8   BCS $81:FD41      ; Skip negation when there was no borrow.
81:FD3D  16   8   EOR #$FFFF
81:FD40  16   8   INC A             ; Finish the magnitude when parent X was smaller.
81:FD41  16   8   CMP #$0080
81:FD44  16   8   BCS $81:FD5C      ; Reject horizontal distance of $0080 or more before testing Y.
81:FD46  16   8   LDA $08           ; Read parent Y.
81:FD48  16   8   SEC
81:FD49  16   8   SBC $0BB0         ; Subtract player Y.
81:FD4C  16   8   BCS $81:FD52      ; Skip negation if there was no borrow.
81:FD4E  16   8   EOR #$FFFF
81:FD51  16   8   INC A             ; Finish the magnitude when parent Y was smaller.
81:FD52  16   8   CMP #$0080
81:FD55  16   8   BCS $81:FD5C      ; Reject vertical distance of $0080 or more.
81:FD57  16   8   SEP #$20          ; Restore byte A.
81:FD59   8   8   LDA #$00          ; Zero means both absolute differences lie in 0 through 127 inclusive.
81:FD5B   8   8   RTS
```

### 81:FD5C

Either axis can reject this dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:FD5C  16   8   SEP #$20          ; Restore byte A.
81:FD5E   8   8   LDA #$01          ; Return one with Z clear, leaving the timer unchanged.
81:FD60   8   8   RTS
```

### 81:FD61

Test the parent against the active camera region.

```asm
; Source    M   X   Instruction       Interpretation
81:FD61   8   8   JSL $82806E       ; The parent remains in D, independent of any enemy allocation.
81:FD65   8   8   BCC $81:FD6B      ; Carry clear retains the event.
81:FD67   8   8   JML $828387       ; Carry set transfers directly to common cleanup.
```

### 81:FD6B

Retained parent exit.

```asm
; Source    M   X   Instruction       Interpretation
81:FD6B   8   8   RTL               ; Return to the short return at $80:F618.
```

### 82:806E

Camera lifetime is independent of player proximity.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Select word A for modular pixel differences.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera left from event X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040        ; Bias the horizontal displacement by 64.
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject an unsigned biased result at least $0180. Relative X from -64 through 319 survives.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract camera top from event Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Bias by 64 again.
82:8089  16   8   CMP #$0160        ; The vertical interval is -64 through 287 inclusive.
82:808C  16   8   SEP #$20          ; Return to byte A without changing carry.
82:808E   8   8   RTL
```

### 82:827D

Initialize phase two and actor state. The indexed pair uses the current data bank.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write phase $02 to the actor.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set +$28 to three.
82:8285   8   8   LDA $0A           ; Start with enemy ID $07.
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Double the decremented ID for pair offset $0C.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read the first byte at DB:$A5F0 for this actor.
82:828D   8   8   STA $16           ; Store the first byte at +$16.
82:828F   8   8   LDA $A5E5,X       ; Read the paired index from DB:$A5F1.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X     ; Use it to select an entry in the first WRAM array.
82:8297   8   8   STA $18           ; Write the corresponding byte to +$18.
82:8299   8   8   LDA $7F8300,X     ; Use the same index in the second array.
82:829D   8   8   STA $11           ; Write the attribute byte to +$11.
82:829F   8   8   STZ $30           ; Clear +$30.
82:82A1   8   8   REP #$20          ; Widen A to clear the three words at +$1A, +$1C and +$1E.
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20          ; Restore byte width.
82:82AB   8   8   RTL
```

### 82:8321

Search fifteen $40-byte slots for a free enemy.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Force word A and indices.
82:8323  16  16   LDX #$0E68        ; First candidate is $0E68.
82:8326  16  16   LDA $0000,X       ; Test the leading two bytes together.
82:8329  16  16   BEQ $82:833B      ; A zero word selects the slot without initializing any remaining fields.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Exclusive bound $1228 gives a final candidate at $11E8.
82:8334  16  16   BCC $82:8326      ; Continue while the next candidate is below the bound.
82:8336  16  16   SEP #$20          ; Narrow A only.
82:8338   8  16   LDA #$01          ; Exhaustion returns one with Z clear.
82:833A   8  16   RTL
```

### 82:833B

Return a matched slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z in a single instruction, leaving X at 16 bits.
82:833D   8  16   RTL               ; Return without claiming the slot.
```

### 82:8387

Parent retirement clears a linked byte when present. A rejected child can enter at $82:8398 with byte X. The word clears are independent of index width.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use word X to read the parent link.
82:838B   8  16   LDX $0C           ; Load the offset into bank $7E.
82:838D   8  16   BEQ $82:8398      ; A null link bypasses the linked clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily select bank $7E.
82:8394   8  16   STZ $0000,X       ; Clear one byte at the linked address.
82:8397   8  16   PLB               ; Restore the prior bank.
82:8398   8  16   REP #$20          ; Widen A for the three direct-page word clears.
82:839A  16  16   STZ $00           ; Clear status and phase.
82:839C  16  16   STZ $02           ; Clear the next two bytes, including the parent timer when D selects the event.
82:839E  16  16   STZ $0E           ; Clear bytes $0E and $0F.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL               ; Parent cleanup returns with word X. Direct entry at $82:8398 keeps its incoming index width.
```

### 84:9086

Generator used after a slot is available.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP               ; Save the caller status.
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6         ; Read the current state word.
84:908C  16  16   ASL A
84:908D  16  16   CLC               ; Discard carry from doubling.
84:908E  16  16   ADC $0BA6         ; Compute three times the old state modulo 65536.
84:9091  16  16   XBA               ; Move the product high byte to the low half of A.
84:9092  16  16   SEP #$20          ; Use byte A for state writes.
84:9094   8  16   STA $0BA7         ; Replace the high state byte.
84:9097   8  16   CLC               ; Clear carry for the independent byte addition.
84:9098   8  16   ADC $0BA6         ; Add the old low byte modulo 256.
84:909B   8  16   STA $0BA6         ; Store the new low byte, also leaving it in A.
84:909E   8  16   PLP               ; Restore caller status without touching X.
```

### 84:909F

Return with the original word widths.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; Resume at $81:FD01 for the seven-bit mask.
```

### 84:9FE6

The child requests the player hold.

```asm
; Source    M   X   Instruction       Interpretation
84:9FE6   8   8   LDA #$1E
84:9FE8   8   8   STA $0BAA         ; Set player state $1E.
84:9FEB   8   8   STZ $0BAB         ; Clear player substate.
84:9FEE   8   8   STA $0C16         ; Mirror the main state in $0C16.
84:9FF1   8   8   RTL
```

### 84:AAD3

Test the current stage before consulting its clear bit.

```asm
; Source    M   X   Instruction       Interpretation
84:AAD3   8   8   LDA $1F7A         ; Read the current stage byte.
84:AAD6   8   8   CMP #$09
84:AAD8   8   8   BCS $84:AAE9      ; Stages at least nine bypass the table.
84:AADA   8   8   ASL A             ; Double the index for a two-byte stride.
84:AADB   8   8   TAX
84:AADC   8   8   LDA $1F86,X       ; Read the low byte at $1F86 + 2 * stage.
84:AADF   8   8   AND #$40          ; Isolate bit 6.
84:AAE1   8   8   BEQ $84:AAE9      ; A clear bit admits this child.
84:AAE3   8   8   INC $1F23         ; A set bit increments $1F23 before rejection.
84:AAE6   8   8   LDA #$01          ; Return one with Z clear.
84:AAE8   8   8   RTL
```

### 84:AAE9

Admitted child return.

```asm
; Source    M   X   Instruction       Interpretation
84:AAE9   8   8   LDA #$00          ; Return zero for a stage above eight or a clear flag.
84:AAEB   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-event-handlers.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-boss-door.md`
- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `MegaEDXCore/Research/mmx1-launch-octopus.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`

## Open questions

- The 417 type 2 records in the X1 inventory contain no $06 row. A dynamic creator, live stage reachability and intended use are unconfirmed. Neither the presence of a dispatcher nor the existence of Launch Octopus encounters proves this spawner runs.
- The XSharp type 2 export switch has no dedicated X1 $06 branch. Its $05 Sine Faller route is separate. LaunchOctopusControl models admission with AlreadyCleared and Rematch supplied by its host. That child implementation alone does not provide the recurring parent.
- This static trace follows the parent through retirement and the child through its first phase change. It does not establish the child scheduling delay, a zero +$02 for every possible reused slot, resource availability or original-game playback parity. Later boss behavior is outside this event review.
