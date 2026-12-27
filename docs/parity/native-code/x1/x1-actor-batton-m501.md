# X1 — Batton M-501 return gates and extra-life selection

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Of 87 type 3 ID $2D placements in the 13 primary ROM streams, only stage 03 index 17 has subtype zero. Its record at $85:8A90 places the M-501 at (1232,569). The lethal branch releases the placement before reading that surviving subtype and requesting row six. For the 256 possible selector input bytes, $00..$7F give no item and $80..$FF request an extra life. Even a winning draw needs a free pickup slot. The return path also distinguishes HP loss, timeout and leaving the home envelope. Only an ordinary return that qualifies four terrain probes and then sees exactly $08 can fold. Resistance changes at that contact, while the closed collision pointer is restored only at script completion. In test_x1_batton_opening the right-edge scanner admits mine marker 17 at $85:8A90. The marker claims $0E68 without an existing +$20 descriptor. The test follows the original writes through both player comparisons. The sibling in the same stage is covered in x1-actor-batton-bone.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Batton direct page | +$00 | 1 | Active byte in the fifteen-slot enemy pool, from $0E68 through $11E8 in $40-byte steps. | `80:DDA0`, `80:D508`, `82:839A` |
| Batton direct page | +$01 | 1 | Main even offset. Zero initializes, two waits, four opens and pursues, six returns. | `87:A07F`, `87:A195`, `87:A2A6`, `87:A395`, `87:A43C` |
| Batton direct page | +$02 | 1 | Even phase within pursuit or return. Both start at zero. Return also uses two for folding and four for cooldown. | `87:A1AD`, `87:A1D2`, `87:A2BE`, `87:A334`, `87:A35F` |
| Batton direct page | +$03 | 1 | Terrain-clear latch. Four zero samples set it, and accepting exactly $08 resets it. | `87:A2EC`, `87:A326`, `87:A336` |
| Batton direct page | +$05 | 2 | Integer X. The initial snapshot becomes home X. The drop uses the final X even after release. | `80:DD96`, `80:DD9D`, `87:A164`, `84:A407` |
| Batton direct page | +$08 | 2 | Integer Y, independent of fractional +$07. | `80:DD7E`, `80:DD84`, `87:A168`, `84:A40C` |
| Batton direct page | +$0A | 1 | ID $2D for both Batton variants. | `80:DD8A`, `80:D556`, `82:8285` |
| Batton direct page | +$0B | 1 | Source subtype. Initialization checks bit zero, collision pointers use the low nibble, the vertical bound checks bit 7 and the death test uses the entire byte. | `80:DD90`, `87:A10D`, `87:A16C`, `87:A40B`, `87:A09E` |
| Batton direct page | +$0C | 2 | Placement link in bank $7E, set during admission and dereferenced during ordinary or lethal retirement. | `80:DDA7`, `82:838B` |
| Batton direct page | +$0E | 1 | Visibility gate. The dispatcher clears bit 7 before the weapon pass. The actor calls the visibility refresh later. | `80:D554`, `84:9B51`, `87:A0F6` |
| Batton direct page | +$0F | 1 | Script status. Bit 7 permits opening and closing transitions. Contact recovery separately checks bit 1. | `87:A0D7`, `87:A1B7`, `87:A359` |
| Batton direct page | +$11 | 1 | Attribute byte. Facing uses bit 6. Hit feedback temporarily removes bits 1 through 3. | `87:A0B3`, `87:A0BB`, `87:A261`, `87:A26A` |
| Batton direct page | +$1A | 2 | Signed 8.8 VX. Contact preserves it while vertical-only motion ignores it. Flight entry, timeout and the home-bound exit clear it. | `87:A1F3`, `87:A27B`, `87:A29B`, `87:A446` |
| Batton direct page | +$1C | 2 | Signed 8.8 VY, positive upward. Each return trigger stores $0280, equivalent to 2.5 pixels upward on the next vertical move. | `87:A0F2`, `87:A28A`, `87:A2A0`, `87:A44B` |
| Batton direct page | +$20 | 2 | Bank $86 collision pointer. The M-501 switches between $CEFB and $CF05, a ten-byte stride. | `87:A176`, `87:A1E9`, `87:A372` |
| Batton direct page | +$27 | 1 | Starts at two HP. The lethal test masks off bit 7. | `87:A13E`, `87:A084`, `87:A08E` |
| Batton direct page | +$28 | 1 | Resistance selector. Zero at rest and on folding, one during pursuit. | `87:A117`, `87:A1D6`, `87:A344` |
| Batton direct page | +$29 | 2 | Signed horizontal then vertical sample offsets in pixels. Order is above, below, right, left at distance 16. | `87:A2F2`, `87:A2F4`, `87:A300`, `87:A30C`, `87:A30E`, `87:A31A` |
| Batton direct page | +$2B | 1 | Collision byte compared with $08 by equality, not a mask. | `87:A32C`, `87:A32E`, `87:A330` |
| Batton direct page | +$33 | 2 | Little-endian update count. Starts at 600 on flight entry and 60 once folding completes. | `87:A1DD`, `87:A23A`, `87:A366`, `87:A38D` |
| Batton direct page | +$35 | 1 | Initially $FF. Holds the low seven player HP bits before contact and gates the next check. | `87:A142`, `87:A0BD`, `87:A0C6`, `87:A0D3` |
| Batton direct page | +$36 | 1 | Saved actor attribute bits masked with $0E. | `87:A13A`, `87:A0B7` |
| Batton direct page | +$37 | 1 | Countdown to next vector selection. One forces selection on the next eligible pursuit update. | `87:A158`, `87:A240`, `87:A246`, `87:A3A1` |
| Batton direct page | +$38 | 1 | Period in updates, 20 + (((D >> 5) + stage clock) & 3). | `87:A244`, `87:A3C3` |
| Batton direct page | +$39 | 1 | Last aim sector before scaling to the table byte offset. | `87:A254`, `87:A3C5` |
| Batton direct page | +$3B | 1 | Zero on M-501 initialization. The home-limit return sets $80 to bypass collision and folding. | `87:A14C`, `87:A2E8`, `87:A442` |
| Batton direct page | +$3C | 2 | Home integer X recorded on spawn. Re-entering the waiting state does not recapture it. | `87:A166`, `87:A218` |
| Batton direct page | +$3E | 2 | Home integer Y staged for the optional vertical test. The placed M-501 does not enable that test. | `87:A16A`, `87:A223`, `87:A40F` |
| Vector table, four-byte stride | $86:EE37 | 4 | Signed X and Y words per aim sector. The 32 reviewed records range from -512 to 512 before signed halving. | `87:A258`, `87:A26E`, `87:A27D` |
| Bank $86 drop table at $BB9F + 8*argument | $86:BBCF | 8 | Drop weights for argument six. Only column zero and column five are nonzero, each $80. Column five is the life attempt. | `87:A0A7`, `84:A383`, `84:A38A`, `84:A394` |
| Low WRAM | $0BA6 | 2 | Shared random state. The selector consumes one new low byte, even on the no-item and allocation-failure paths. | `84:9089`, `84:9094`, `84:909B` |
| Item slot selected by X | +$0A | 1 | Pickup kind four is written only after an item slot is found. No parent link is established by this sequence. | `84:A402`, `84:A409`, `84:A40E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82C8` | `0B 8A` | `85` | `85:8A0B` | `80:DB9D` | Stage 03 stream in DB=$85. Zero-based record 17 begins at $85:8A90. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary active-slot dispatch. |
| `80:F94D` | `A8 FA` | `80` | `80:FAA8` | `80:D55A` | Program-bank word selected by twice $2D at $F8F3+$5A. |
| `80:FAA9` | `7F A0 87` | encoded | `87:A07F` | `80:FAA8` | Shared controller entry for ID $2D. |
| `87:A105` | `0D A1` | `87` | `87:A10D` | `87:A081` | State zero initializes the slot. |
| `87:A107` | `89 A1` | `87` | `87:A189` | `87:A081` | State two polls for the player. |
| `87:A109` | `AD A1` | `87` | `87:A1AD` | `87:A081` | State four dispatches the opening or pursuit. |
| `87:A10B` | `BE A2` | `87` | `87:A2BE` | `87:A081` | State six dispatches vertical return. |
| `87:A114` | `7D 82 82` | encoded | `82:827D` | `87:A113` | M-501 setup. |
| `87:A18E` | `41 FC 82` | encoded | `82:FC41` | `87:A18D` | Range helper with byte indices two and zero. |
| `87:A1B3` | `B7 A1` | `87` | `87:A1B7` | `87:A1AF` | Opening phase. |
| `87:A1B5` | `07 A2` | `87` | `87:A207` | `87:A1AF` | Active pursuit phase. |
| `87:A22B` | `EC A3 87` | encoded | `87:A3EC` | `87:A22A` | Compare against home before reducing the timeout. |
| `87:A22F` | `38 A4` | `87` | `87:A438` | `87:A22E` | Branch directly on the previously returned zero flag. |
| `87:A2C4` | `CA A2` | `87` | `87:A2CA` | `87:A2C0` | Vertical return phase. |
| `87:A2C6` | `59 A3` | `87` | `87:A359` | `87:A2C0` | Folding phase. |
| `87:A2C8` | `8B A3` | `87` | `87:A38B` | `87:A2C0` | Cooldown phase. |
| `87:A2D4` | `5D 82 82` | encoded | `82:825D` | `87:A2D3` | Vertical-only integration even with nonzero VX. |
| `87:A329` | `BE 91 84` | encoded | `84:91BE` | `87:A328` | Full collision sweep after successful probes. |
| `87:A089` | `43 9B 84` | encoded | `84:9B43` | `87:A088` | Actor-owned weapon pass. |
| `87:A099` | `87 83 82` | encoded | `82:8387` | `87:A098` | Clear the linked placement before reading the subtype for item selection. |
| `87:A0AA` | `7F A3 84` | encoded | `84:A37F` | `87:A0A9` | Drop selector for the lethal branch. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Single random-state advance before testing the row. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | Column zero ends without an item. |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Column five selects a life request. |
| `84:A3BA` | `F7 A3` | `84` | `84:A3F7` | `84:A3B9` | Life request target in bank $84. |
| `84:A3F8` | `B9 82 82` | encoded | `82:82B9` | `84:A3F7` | Item slot search. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E47B` | `03647B` | `82:FC4F` | 2 | 2 | 2 | 4 | Strict horizontal thresholds in pixels. Sea Attacker passes X=0. Both Batton variants pass X=2. The nonzero-Y control at $82:FC64 reads the same selected word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB92

Locate the stage 03 stream.

```asm
; Source    M   X   Instruction       Interpretation
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Load DB=$85 for the stage directory after SEP #$30.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage for a word offset.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage 03 reads $8A0B at $85:82C8.
80:DBA0  16   8   STA $10           ; Store the stream cursor.
```

### 80:DD78

Populate the allocated slot after camera admission.

```asm
; Source    M   X   Instruction       Interpretation
80:DD78   8  16   LDY #$0001        ; Use a 16-bit source index and byte stores.
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy Y low from source +1.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Complete Y=$0239.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy ID $2D.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy subtype zero.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy X low.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F
80:DD9D   8  16   STA $0006,X       ; Keep the low 13 bits of the packed X word, giving $04D0.
80:DDA0   8  16   INC $0000,X       ; Activate the slot.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Keep the placement link, $FA57 for index 17.
```

### 80:D500

Visit ordinary enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First slot base.
80:D505  16   8   TCD               ; Install D.
80:D506  16   8   SEP #$30          ; Force eight-bit registers for dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive entries.
80:D50C   8   8   JSR $D546         ; Call the enemy dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Use a $40-byte stride.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228, after fifteen slots.
80:D51A  16   8   SEP #$30          ; Restore byte widths.
80:D51C   8   8   RTS
```

### 80:D546

Dispatch the enemy ID after preserving position.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear just bit 7 of the current visibility byte.
80:D556   8   8   LDA $0A           ; Load ID $2D.
80:D558   8   8   ASL A             ; Convert to byte offset $5A.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Resolve $80:F94D in the program bank.
```

### 80:FAA8

Call the shared Batton controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FAA8   8   8   JSL $87A07F       ; Both variants use this long target, with slot D preserved.
80:FAAC   8   8   RTS               ; Return to the slot scanner.
```

### 87:A07F

Advance the state before weapon collision and test for lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
87:A07F   8   8   LDX $01           ; Read an even state offset.
87:A081   8   8   JSR ($A105,X)     ; Call the selected state through four program-bank words.
87:A084   8   8   LDA $27
87:A086   8   8   BEQ $87:A0F6      ; Raw health zero skips both contact passes.
87:A088   8   8   JSL $849B43       ; Run the weapon pass before refreshing visibility.
87:A08C   8   8   BEQ $87:A0B7      ; A zero return selects the no-hit path.
87:A08E   8   8   LDA $27
87:A090   8   8   AND #$7F
87:A092   8   8   BNE $87:A0AF      ; Nonzero remaining health selects hit feedback.
87:A094   8   8   JSL $84A4AB       ; Request the destruction effect before releasing the slot.
87:A098   8   8   JSL $828387       ; Release the placement and clear selected slot words. X returns wide.
```

### 87:A09C

Select the other drop row for any nonzero subtype.

```asm
; Source    M   X   Instruction       Interpretation
87:A09C   8  16   SEP #$10          ; Return the index registers to bytes.
87:A09E   8   8   LDA $0B           ; Read the surviving full subtype without AND #$01.
87:A0A0   8   8   BEQ $87:A0A7      ; Only exactly zero takes row 6.
87:A0A2   8   8   LDA #$01
87:A0A4   8   8   JMP $A0A9         ; Pass row 1 for any other byte.
```

### 87:A0A7

Request the M-501 drop once and exit.

```asm
; Source    M   X   Instruction       Interpretation
87:A0A7   8   8   LDA #$06          ; Load argument six, distinct from the resulting item number.
87:A0A9   8   8   JSL $84A37F       ; The selection service advances the random state before checking item capacity.
87:A0AD   8   8   BRA $87:A104      ; Skip contact and ordinary retirement.
```

### 87:A0AF

Mask feedback bits on a surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
87:A0AF   8   8   LDA #$F1
87:A0B1   8   8   AND $11
87:A0B3   8   8   STA $11           ; Clear bits 1 through 3 of the actor attributes.
87:A0B5   8   8   BRA $87:A0BD      ; Continue to the contact gate.
```

### 87:A0B7

Restore attributes and detect actual player HP loss.

```asm
; Source    M   X   Instruction       Interpretation
87:A0B7   8   8   LDA $36
87:A0B9   8   8   ORA $11
87:A0BB   8   8   STA $11           ; Merge saved attribute bits.
87:A0BD   8   8   LDA $35
87:A0BF   8   8   BEQ $87:A0F6      ; Zero in the scratch byte bypasses the contact path.
87:A0C1   8   8   LDA $0BCF
87:A0C4   8   8   AND #$7F
87:A0C6   8   8   STA $35           ; Save player HP masked to seven bits.
87:A0C8   8   8   BEQ $87:A0D7      ; Zero player HP takes the return branch without a contact call and leaves the next gate zero.
87:A0CA   8   8   JSL $849B03       ; Attempt contact.
87:A0CE   8   8   LDA $0BCF
87:A0D1   8   8   AND #$7F
87:A0D3   8   8   CMP $35           ; Compare the new seven-bit HP with the saved value.
87:A0D5   8   8   BPL $87:A0F6      ; BPL skips return if HP did not decrease. The difference of two seven-bit values fits a signed byte.
87:A0D7   8   8   LDA $0F
87:A0D9   8   8   AND #$02
87:A0DB   8   8   BEQ $87:A0E3      ; Skip script selection unless bit 1 is set.
87:A0DD   8   8   LDA #$02
87:A0DF   8   8   JSL $848F07       ; Select script 2.
87:A0E3   8   8   LDA #$06
87:A0E5   8   8   STA $01           ; Enter return state.
87:A0E7   8   8   LDA #$01
87:A0E9   8   8   STA $37           ; Seed the next retarget counter at one.
87:A0EB   8   8   STZ $02           ; Reset only the return substate here.
87:A0ED   8   8   REP #$20
87:A0EF  16   8   LDA #$0280
87:A0F2  16   8   STA $1C           ; Store upward velocity $0280. The existing VX survives and this branch performs no movement.
87:A0F4  16   8   SEP #$20
```

### 87:A0F6

Refresh visibility, then test the larger active rectangle.

```asm
; Source    M   X   Instruction       Interpretation
87:A0F6   8   8   JSL $8280B4       ; Refresh +$0E after both contact checks.
87:A0FA   8   8   JSL $82806E       ; Test the outer rectangle separately.
87:A0FE   8   8   BCC $87:A104      ; Carry clear retains the actor.
87:A100   8   8   JSL $828387       ; Release the linked placement on retirement.
```

### 87:A104

Leave the shared controller.

```asm
; Source    M   X   Instruction       Interpretation
87:A104   8   8   RTL               ; RTL accepts either index width. Release may have left X wide, while the drop path restores byte indices.
```

### 87:A10D

Initialize the bit-zero-clear variant.

```asm
; Source    M   X   Instruction       Interpretation
87:A10D   8   8   LDA $0B
87:A10F   8   8   AND #$01
87:A111   8   8   BNE $87:A11C      ; Bit zero set takes the separate Bone initializer.
87:A113   8   8   JSL $82827D       ; Run the default enemy setup for ID $2D.
87:A117   8   8   STZ $28           ; Override its resistance byte with zero.
87:A119   8   8   JMP $A136         ; Join the common initializer.
```

### 87:A136

Seed the Batton counters, HP, home and closed collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
87:A136   8   8   LDA $11
87:A138   8   8   AND #$0E
87:A13A   8   8   STA $36           ; Cache the attribute bits masked by $0E.
87:A13C   8   8   LDA #$02
87:A13E   8   8   STA $27           ; Start with two HP.
87:A140   8   8   LDA #$FF
87:A142   8   8   STA $35           ; Enable the first player HP comparison with $FF.
87:A144   8   8   LDA #$01
87:A146   8   8   STA $26           ; Set the actor byte at +$26 to one.
87:A148   8   8   LDA #$04
87:A14A   8   8   STA $12           ; Set +$12 to four.
87:A14C   8   8   STZ $3B           ; Clear the outside-home latch.
87:A14E   8   8   LDA #$08
87:A150   8   8   STA $3A           ; Seed the variant counter at eight.
87:A152   8   8   LDA #$01
87:A154   8   8   STA $2F           ; Set +$2F to one.
87:A156   8   8   LDA #$01
87:A158   8   8   STA $37           ; The first pursuit step will retarget.
87:A15A   8   8   JSR $A3AE         ; Compute the retarget period.
87:A15D   8   8   REP #$20
87:A15F  16   8   LDA #$0001
87:A162  16   8   STA $33           ; Initialize the timer word.
87:A164  16   8   LDA $05
87:A166  16   8   STA $3C           ; Save home X.
87:A168  16   8   LDA $08
87:A16A  16   8   STA $3E           ; Save home Y.
87:A16C  16   8   LDA $0B
87:A16E  16   8   AND #$000F        ; Mask the low nibble of the subtype. The overlapping high byte belongs to the placement link.
87:A171  16   8   BNE $87:A17B      ; A nonzero low nibble chooses the alternate collision record.
87:A173  16   8   LDA #$CEFB
87:A176  16   8   STA $20           ; Store $CEFB in +$20 on initialization. Previous visibility excludes the first contact. The second call reads $86:CEFB..CEFE.
87:A178  16   8   JMP $A180         ; Join the first script request.
```

### 87:A180

Begin the closed script.

```asm
; Source    M   X   Instruction       Interpretation
87:A180  16   8   SEP #$20
87:A182   8   8   LDA #$00
87:A184   8   8   JSL $848F07       ; Select script zero. The generic initializer already set state two.
87:A188   8   8   RTS
```

### 87:A189

Wake on integer horizontal distance below 128.

```asm
; Source    M   X   Instruction       Interpretation
87:A189   8   8   LDX #$02          ; X=2 selects $86:E47D.
87:A18B   8   8   LDY #$00          ; Y=0 disables the vertical test.
87:A18D   8   8   JSL $82FC41       ; Run the integer-word range check.
87:A191   8   8   BNE $87:A1A8      ; A miss advances the current script.
87:A193   8   8   LDA #$04
87:A195   8   8   STA $01           ; Enter opening and flight state.
87:A197   8   8   STZ $02           ; Use opening phase zero.
87:A199   8   8   LDA $0B
87:A19B   8   8   AND #$01
87:A19D   8   8   BNE $87:A1A8      ; The Bone branch does not select the opening script here.
87:A19F   8   8   LDA #$01
87:A1A1   8   8   JSL $848F07       ; The M-501 starts script one immediately.
87:A1A5   8   8   JMP $A1AC         ; Return without another script step.
```

### 87:A1A8

Advance the waiting script.

```asm
; Source    M   X   Instruction       Interpretation
87:A1A8   8   8   JSL $848EEA       ; Advance the existing script on a miss or the alternate wake branch.
87:A1AC   8   8   RTS
```

### 87:A1AD

Select opening or pursuit.

```asm
; Source    M   X   Instruction       Interpretation
87:A1AD   8   8   LDX $02
87:A1AF   8   8   JSR ($A1B3,X)     ; The two words at $A1B3 use phase offsets zero and two.
87:A1B2   8   8   RTS
```

### 87:A1B7

Wait for the opening completion flag.

```asm
; Source    M   X   Instruction       Interpretation
87:A1B7   8   8   LDA $0F
87:A1B9   8   8   BPL $87:A202      ; If bit 7 is clear, continue the script.
87:A1BB   8   8   LDA $3B
87:A1BD   8   8   BNE $87:A1D0      ; The shared alternate opening latch can skip a second script.
87:A1BF   8   8   LDA $0B
87:A1C1   8   8   AND #$01
87:A1C3   8   8   BEQ $87:A1D0      ; The M-501 takes the direct flight setup path.
```

### 87:A1D0

Arm flight without moving.

```asm
; Source    M   X   Instruction       Interpretation
87:A1D0   8   8   LDA #$02
87:A1D2   8   8   STA $02           ; Select pursuit phase two.
87:A1D4   8   8   LDA #$01
87:A1D6   8   8   STA $28           ; Enable resistance row one.
87:A1D8   8   8   REP #$20
87:A1DA  16   8   LDA #$0258
87:A1DD  16   8   STA $33           ; Store 600 as a 16-bit timeout.
87:A1DF  16   8   LDA $0B
87:A1E1  16   8   AND #$000F
87:A1E4  16   8   BNE $87:A1EE      ; The collision pointer again depends on the low nibble.
87:A1E6  16   8   LDA #$CF05
87:A1E9  16   8   STA $20           ; Store $CF05 in +$20. On controlled visit 44 the new box is read in the same call.
87:A1EB  16   8   JMP $A1F3         ; Join the velocity reset.
```

### 87:A1F3

Reset both motion words on flight entry.

```asm
; Source    M   X   Instruction       Interpretation
87:A1F3  16   8   STZ $1A           ; Clear VX in word mode.
87:A1F5  16   8   STZ $1C           ; Clear VY.
87:A1F7  16   8   SEP #$20
87:A1F9   8   8   LDA #$02
87:A1FB   8   8   JSL $848F07       ; Start script two.
87:A1FF   8   8   JMP $A206         ; Skip the ordinary advance and return.
```

### 87:A202

Advance an incomplete opening.

```asm
; Source    M   X   Instruction       Interpretation
87:A202   8   8   JSL $848EEA       ; Advance the script before returning.
87:A206   8   8   RTS               ; The flight entry jumps directly to this RTS.
```

### 87:A207

Check the home envelope before the timer or movement.

```asm
; Source    M   X   Instruction       Interpretation
87:A207   8   8   LDA $0B
87:A209   8   8   AND #$01
87:A20B   8   8   BNE $87:A210      ; Only the M-501 calls the flag helper here.
87:A20D   8   8   JSR $A452         ; Invoke its script-flag helper.
87:A210   8   8   REP #$20
87:A212  16   8   LDA #$0128
87:A215  16   8   STA $0000         ; Stage horizontal distance 296.
87:A218  16   8   LDA $3C
87:A21A  16   8   STA $0002         ; Stage home X.
87:A21D  16   8   LDA #$00C0
87:A220  16   8   STA $0004         ; Store vertical threshold 192.
87:A223  16   8   LDA $3E
87:A225  16   8   STA $0008         ; Stage home Y.
87:A228  16   8   SEP #$20
87:A22A   8   8   JSL $87A3EC       ; Test integer displacements.
87:A22E   8   8   JSR $A438         ; Act on the returned Z flag.
87:A231   8   8   BEQ $87:A238      ; Stay in pursuit on zero.
87:A233   8   8   REP #$20
87:A235  16   8   JMP $A2BB         ; A forced return skips both timer decrement and movement.
```

### 87:A238

Count pursuit updates and periodically select a sector.

```asm
; Source    M   X   Instruction       Interpretation
87:A238   8   8   REP #$20
87:A23A  16   8   DEC $33           ; Decrement the full timeout word.
87:A23C  16   8   SEP #$20
87:A23E   8   8   BEQ $87:A299      ; Expiration wins over a simultaneous retarget and movement.
87:A240   8   8   DEC $37           ; Decrement the byte retarget counter.
87:A242   8   8   BNE $87:A28E      ; Nonzero reuses both speeds.
87:A244   8   8   LDA $38
87:A246   8   8   STA $37           ; Reload the slot-derived period.
87:A248   8   8   REP #$20
87:A24A  16   8   STZ $1A           ; Clear VX.
87:A24C  16   8   STZ $1C           ; Clear VY.
87:A24E  16   8   SEP #$20
87:A250   8   8   JSL $84A07C       ; Calculate the aim sector.
87:A254   8   8   STA $39           ; Save the sector.
87:A256   8   8   ASL A
87:A257   8   8   ASL A
87:A258   8   8   TAX               ; Four bytes per sector, signed X then signed Y.
87:A259   8   8   CMP #$40
87:A25B   8   8   BMI $87:A266      ; Offsets below $40 set the facing bit.
87:A25D   8   8   LDA $11
87:A25F   8   8   AND #$BF
87:A261   8   8   STA $11           ; Otherwise clear bit 6.
87:A263   8   8   JMP $A26C         ; Join the vector lookup.
```

### 87:A266

Set facing for low sectors and halve signed VX.

```asm
; Source    M   X   Instruction       Interpretation
87:A266   8   8   LDA $11
87:A268   8   8   ORA #$40
87:A26A   8   8   STA $11           ; Set bit 6.
87:A26C   8   8   REP #$20
87:A26E  16   8   LDA $EE37,X       ; Load signed X from the bank $86 vector record.
87:A271  16   8   BPL $87:A27A      ; Skip sign extension for nonnegative values.
87:A273  16   8   LSR A
87:A274  16   8   ORA #$F000        ; Reinstate the high bits after logical shift for the bounded negative vector.
87:A277  16   8   JMP $A27B         ; Join the VX write.
```

### 87:A27A

Store VX and halve signed VY.

```asm
; Source    M   X   Instruction       Interpretation
87:A27A  16   8   LSR A             ; Only nonnegative X needs this shift.
87:A27B  16   8   STA $1A           ; Commit VX.
87:A27D  16   8   LDA $EE39,X       ; Fetch the Y word from the same record.
87:A280  16   8   BPL $87:A289      ; Use a plain shift for nonnegative Y.
87:A282  16   8   LSR A
87:A283  16   8   ORA #$F000        ; Restore the high bits for negative Y.
87:A286  16   8   JMP $A28A         ; Join the Y write.
```

### 87:A289

Move with the newly chosen or retained velocities.

```asm
; Source    M   X   Instruction       Interpretation
87:A289  16   8   LSR A             ; Shift nonnegative Y.
87:A28A  16   8   STA $1C           ; Commit VY.
87:A28C  16   8   SEP #$20
87:A28E   8   8   JSL $82820A       ; Integrate both axes with the current signed words.
87:A292   8   8   JSL $848EEA       ; Advance the active script.
87:A296   8   8   JMP $A2AA         ; Join the subtype-specific tail.
```

### 87:A299

Timeout enters ordinary vertical return.

```asm
; Source    M   X   Instruction       Interpretation
87:A299   8   8   REP #$20
87:A29B  16   8   STZ $1A           ; Clear the whole VX word.
87:A29D  16   8   LDA #$0280
87:A2A0  16   8   STA $1C           ; Store $0280 upward without integrating yet.
87:A2A2  16   8   SEP #$20
87:A2A4   8   8   LDA #$06
87:A2A6   8   8   STA $01           ; Select return.
87:A2A8   8   8   STZ $02           ; Reset its phase.
87:A2AA   8   8   LDA $0B
87:A2AC   8   8   AND #$01
87:A2AE   8   8   BEQ $87:A2BB      ; The M-501 skips the alternate effect allocation.
```

### 87:A2BB

Return from pursuit.

```asm
; Source    M   X   Instruction       Interpretation
87:A2BB   8   8   SEP #$20          ; Select byte A for the state caller. The forced path jumps here in word mode.
87:A2BD   8   8   RTS
```

### 87:A2BE

Dispatch the three return phases.

```asm
; Source    M   X   Instruction       Interpretation
87:A2BE   8   8   LDX $02
87:A2C0   8   8   JSR ($A2C4,X)     ; Phase offsets zero, two and four select ascent, folding and cooldown.
87:A2C3   8   8   RTS
```

### 87:A2CA

Move vertically, qualify the first terrain test and recognize a pure ceiling contact.

```asm
; Source    M   X   Instruction       Interpretation
87:A2CA   8   8   LDA $0B
87:A2CC   8   8   AND #$01
87:A2CE   8   8   BNE $87:A2D3      ; Skip the M-501 flag helper for the alternate variant.
87:A2D0   8   8   JSR $A452         ; Check the script flag.
87:A2D3   8   8   JSL $82825D       ; Subtract VY from position regardless of stored VX.
87:A2D7   8   8   LDA $0B
87:A2D9   8   8   AND #$01
87:A2DB   8   8   BEQ $87:A2E8      ; M-501 skips the alternate effect countdown.
87:A2DD   8   8   DEC $3A
87:A2DF   8   8   BNE $87:A2E8      ; A pending alternate counter needs no effect.
87:A2E1   8   8   LDA #$08
87:A2E3   8   8   STA $3A           ; Reset that alternate counter.
87:A2E5   8   8   JSR $A3C8         ; Only the alternate variant calls the effect helper.
87:A2E8   8   8   LDA $3B
87:A2EA   8   8   BMI $87:A354      ; Bit 7 in +$3B skips all terrain tests on forced return.
87:A2EC   8   8   LDA $03
87:A2EE   8   8   BNE $87:A328      ; Once clear, skip the four point probes on later updates.
87:A2F0   8   8   LDA #$F0
87:A2F2   8   8   STA $2A           ; Set vertical offset to -16.
87:A2F4   8   8   STZ $29           ; Set horizontal offset zero.
87:A2F6   8   8   JSL $8490A0       ; Test above the moved origin.
87:A2FA   8   8   CMP #$00
87:A2FC   8   8   BNE $87:A354      ; Any nonzero sample postpones full collision.
87:A2FE   8   8   LDA #$10
87:A300   8   8   STA $2A           ; Set vertical offset +16.
87:A302   8   8   JSL $8490A0       ; Test below.
87:A306   8   8   CMP #$00
87:A308   8   8   BNE $87:A354      ; A nonzero result exits the probe sequence.
87:A30A   8   8   LDA #$10
87:A30C   8   8   STA $29           ; Select horizontal +16.
87:A30E   8   8   STZ $2A           ; Restore vertical zero.
87:A310   8   8   JSL $8490A0       ; Test right.
87:A314   8   8   CMP #$00
87:A316   8   8   BNE $87:A354      ; Stop on a nonzero result.
87:A318   8   8   LDA #$F0
87:A31A   8   8   STA $29           ; Set horizontal -16.
87:A31C   8   8   JSL $8490A0       ; Test left.
87:A320   8   8   CMP #$00
87:A322   8   8   BNE $87:A354      ; Stop on a nonzero result.
87:A324   8   8   LDA #$01
87:A326   8   8   STA $03           ; Latch all four clear samples.
87:A328   8   8   JSL $8491BE       ; Run the full collision pass immediately, including the first clear update.
87:A32C   8   8   LDA $2B
87:A32E   8   8   CMP #$08
87:A330   8   8   BNE $87:A354      ; Require exactly $08, so additional bits do not satisfy this comparison.
87:A332   8   8   LDA #$02
87:A334   8   8   STA $02           ; Select folding.
87:A336   8   8   STZ $03           ; Clear the probe latch.
87:A338   8   8   LDA $0B
87:A33A   8   8   AND #$01
87:A33C   8   8   BNE $87:A349      ; The alternate variant takes another branch.
87:A33E   8   8   LDA #$03
87:A340   8   8   JSL $848F07       ; Start M-501 script three.
87:A344   8   8   STZ $28           ; Clear resistance now, before the hitbox pointer changes.
87:A346   8   8   JMP $A358         ; Skip a second advance.
```

### 87:A354

Finish a continuing return step.

```asm
; Source    M   X   Instruction       Interpretation
87:A354   8   8   JSL $848EEA       ; Advance the return script.
87:A358   8   8   RTS               ; Return after either an advance or the successful fold request.
```

### 87:A359

Wait to restore the closed hitbox until folding finishes.

```asm
; Source    M   X   Instruction       Interpretation
87:A359   8   8   LDA $0F
87:A35B   8   8   BPL $87:A386      ; Continue while bit 7 is clear.
87:A35D   8   8   LDA #$04
87:A35F   8   8   STA $02           ; Enter cooldown.
87:A361   8   8   REP #$20
87:A363  16   8   LDA #$003C
87:A366  16   8   STA $33           ; Store 60 updates.
87:A368  16   8   LDA $0B
87:A36A  16   8   AND #$000F
87:A36D  16   8   BNE $87:A377      ; A nonzero low nibble selects the alternate record.
87:A36F  16   8   LDA #$CEFB
87:A372  16   8   STA $20           ; Restore the closed M-501 pointer now.
87:A374  16   8   JMP $A384         ; Join the script advance.
```

### 87:A384

Advance the folding script.

```asm
; Source    M   X   Instruction       Interpretation
87:A384  16   8   SEP #$20          ; Restore byte A. An unfinished script can enter directly at $A386.
87:A386   8   8   JSL $848EEA       ; Run the script step.
87:A38A   8   8   RTS
```

### 87:A38B

Expire the 60-update cooldown and restart waiting.

```asm
; Source    M   X   Instruction       Interpretation
87:A38B   8   8   REP #$20
87:A38D  16   8   DEC $33           ; Count down in word arithmetic.
87:A38F  16   8   SEP #$20
87:A391   8   8   BNE $87:A3A9      ; Nonzero only advances the script.
87:A393   8   8   LDA #$02
87:A395   8   8   STA $01           ; Select waiting state.
87:A397   8   8   STZ $02           ; Reset phase.
87:A399   8   8   LDA #$00
87:A39B   8   8   JSL $848F07       ; Restart script zero.
87:A39F   8   8   LDA #$01
87:A3A1   8   8   STA $37           ; Force the next pursuit to retarget immediately.
87:A3A3   8   8   JSR $A3AE         ; Recalculate the period. The saved home words are not rewritten.
87:A3A6   8   8   JMP $A3AD         ; Skip another script step.
```

### 87:A3A9

Complete cooldown processing.

```asm
; Source    M   X   Instruction       Interpretation
87:A3A9   8   8   JSL $848EEA       ; Advance the waiting script while time remains.
87:A3AD   8   8   RTS
```

### 87:A3AE

Compute the retarget period from slot address and stage time.

```asm
; Source    M   X   Instruction       Interpretation
87:A3AE   8   8   REP #$20
87:A3B0  16   8   TDC               ; Read D and shift right five times.
87:A3B1  16   8   LSR A
87:A3B2  16   8   LSR A
87:A3B3  16   8   LSR A
87:A3B4  16   8   LSR A
87:A3B5  16   8   LSR A
87:A3B6  16   8   CLC
87:A3B7  16   8   ADC $0B9C         ; Add the stage clock. Masking to two bits discards the adjacent high byte.
87:A3BA  16   8   AND #$0003        ; For D=$0E68+$40*n the slot contribution modulo four alternates between three and one.
87:A3BD  16   8   CLC
87:A3BE  16   8   ADC #$0014        ; Add twenty to obtain 20 through 23 updates.
87:A3C1  16   8   SEP #$20
87:A3C3   8   8   STA $38           ; Store the period.
87:A3C5   8   8   STZ $39           ; Clear the previous aim sector.
87:A3C7   8   8   RTS
```

### 87:A3EC

Compare nonnegative horizontal displacement against the home bound.

```asm
; Source    M   X   Instruction       Interpretation
87:A3EC   8   8   REP #$20
87:A3EE  16   8   LDA $05
87:A3F0  16   8   SEC
87:A3F1  16   8   SBC $0002         ; Subtract home X from current integer X.
87:A3F4  16   8   BCC $87:A3FE      ; Borrow selects the magnitude calculation.
87:A3F6  16   8   CMP $0000
87:A3F9  16   8   BCS $87:A433      ; Reject a distance of 296 or greater.
87:A3FB  16   8   JMP $A409         ; Otherwise examine the vertical gate.
```

### 87:A3FE

Handle left movement and bypass the Y check for the placed M-501.

```asm
; Source    M   X   Instruction       Interpretation
87:A3FE  16   8   REP #$20
87:A400  16   8   EOR #$FFFF        ; Complement and increment to obtain magnitude.
87:A403  16   8   INC A
87:A404  16   8   CMP $0000
87:A407  16   8   BCS $87:A433      ; Reject magnitude 296 and above.
87:A409  16   8   SEP #$20
87:A40B   8   8   LDA $0B
87:A40D   8   8   AND #$80          ; Only bit 7 enables the Y limit.
87:A40F   8   8   BEQ $87:A42E      ; The actual M-501 subtype is zero, so Y cannot force this return.
```

### 87:A42E

Report an in-range position.

```asm
; Source    M   X   Instruction       Interpretation
87:A42E   8   8   SEP #$20
87:A430   8   8   LDA #$00          ; Return zero with Z set for the subsequent BEQ.
87:A432   8   8   RTL
```

### 87:A433

Report an out-of-range position.

```asm
; Source    M   X   Instruction       Interpretation
87:A433  16   8   SEP #$20
87:A435   8   8   LDA #$01          ; Return one with Z clear.
87:A437   8   8   RTL
```

### 87:A438

Handle a pursuit-limit return.

```asm
; Source    M   X   Instruction       Interpretation
87:A438   8   8   BEQ $87:A451      ; Consume Z directly from the long distance check.
87:A43A   8   8   LDA #$06
87:A43C   8   8   STA $01           ; Select return state.
87:A43E   8   8   STZ $02           ; Clear the phase.
87:A440   8   8   LDA #$80
87:A442   8   8   STA $3B           ; Set the negative latch that bypasses terrain.
87:A444   8   8   REP #$20
87:A446  16   8   STZ $1A           ; Clear VX.
87:A448  16   8   LDA #$0280
87:A44B  16   8   STA $1C           ; Set upward speed $0280 without a movement call.
87:A44D  16   8   SEP #$20
87:A44F   8   8   LDA #$01          ; Return a nonzero result for the early exit.
87:A451   8   8   RTS
```

### 82:827D

Apply the default setup for ID $2D.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Start waiting state two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; The caller immediately replaces the default resistance row three with zero.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX               ; The table index is twice ID minus two, here $58.
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16           ; Select assembly $4C from $86:A63C.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX               ; Select resource $4B from the adjacent byte.
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Cache the resource binding.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Set object attributes.
82:829F   8   8   STZ $30           ; Clear the collision gate.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear VX.
82:82A5  16   8   STZ $1C           ; Clear VY.
82:82A7  16   8   STZ $1E           ; Clear both acceleration bytes.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:FC41

Test the M-501 wake range.

```asm
; Source    M   X   Instruction       Interpretation
82:FC41   8   8   REP #$20
82:FC43  16   8   LDA $05
82:FC45  16   8   SEC
82:FC46  16   8   SBC $0BAD         ; Subtract player integer X.
82:FC49  16   8   BCS $82:FC4F      ; Borrow requires two's complement before comparing.
82:FC4B  16   8   EOR #$FFFF
82:FC4E  16   8   INC A
82:FC4F  16   8   CMP $E47B,X       ; DBR $86, A16, X8. The two words at $86:E47B (file $03647B) are 128. The X index is a byte displacement, two for this actor.
82:FC52  16   8   BCS $82:FC6E      ; Reject equality or greater.
82:FC54  16   8   CPY #$00
82:FC56  16   8   BEQ $82:FC69      ; Index Y zero bypasses the vertical comparison.
```

### 82:FC69

Accept the horizontal wake.

```asm
; Source    M   X   Instruction       Interpretation
82:FC69  16   8   SEP #$20
82:FC6B   8   8   LDA #$00          ; Return zero with Z set.
82:FC6D   8   8   RTL
```

### 82:FC6E

Reject the wake.

```asm
; Source    M   X   Instruction       Interpretation
82:FC6E  16   8   SEP #$20
82:FC70   8   8   LDA #$01          ; Return one.
82:FC72   8   8   RTL
```

### 84:9B43

Identify the gates before the controller-owned weapon test.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Use word X for the attack pool.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Keep the low seven HP bits.
84:9B4B   8  16   BEQ $84:9B79      ; No remaining HP exits.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A blocked actor skips testing.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Zero visibility also skips the test. The dispatcher cleared bit 7 before this call.
84:9B55   8  16   LDX #$1228        ; Start at $1228.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip an unused attack slot.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip a blocked attack.
84:9B64   8  16   JSL $849C0E       ; Test overlap.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances the scan.
84:9B6A   8  16   JMP $9E10         ; Enter damage handling on an accepted overlap.
```

### 84:9B6D

Advance through the eight weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance $40 bytes.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue below $1428.
```

### 84:9B79

Return from the no-hit path.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Return both widths to bytes.
84:9B7B   8   8   LDA #$00          ; Zero selects the no-hit branch.
84:9B7D   8   8   RTL
```

### 82:8387

Release the event link before the drop selector.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the placement pointer using 16-bit X.
82:838D   8  16   BEQ $82:8398      ; Skip a null link.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Install WRAM bank $7E.
82:8394   8  16   STZ $0000,X       ; Release the claim byte, here $FA57.
82:8397   8  16   PLB               ; Restore DB before returning to the bank-relative weight table.
```

### 82:8398

Preserve the subtype and death coordinates across the clear.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activation and major state.
82:839C  16  16   STZ $02           ; Clear phase and terrain latch.
82:839E  16  16   STZ $0E           ; Clear presentation status. The placement parameter at +$0B and integer X/Y survive.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL               ; Return with X still wide.
```

### 84:A37F

Select one of eight outcomes by subtraction.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A             ; Three byte shifts multiply six by eight.
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A
84:A383   8   8   TAX               ; Index starts at $2F after DEC.
84:A384   8   8   JSL $849086       ; Draw one byte even if no item can be allocated.
84:A388   8   8   INX               ; Increment before the first read.
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; With DB=$86 the first subtraction reads $BB9F+$30=$BBCF.
84:A38D   8   8   BCS $84:A388      ; Continue without borrow, including equality. Row six stops at index $30 or $35.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Reduce the winning index to the column number.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Jump through an eight-word bank-$84 table after doubling the column.
```

### 84:9086

Advance the shared game random state once.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read the 16-bit state.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Add the original to its doubled word.
84:9091  16   8   XBA               ; Exchange bytes so the upper byte of the product is available in byte mode.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Commit that upper byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the previous low byte with carry clear.
84:909B   8   8   STA $0BA6         ; Commit and return the new low byte.
84:909E   8   8   PLP               ; Restore caller status, leaving X unchanged.
```

### 84:909F

Return the draw.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; The row selector resumes in byte mode.
```

### 84:A3BF

Column zero finishes without allocating an item.

```asm
; Source    M   X   Instruction       Interpretation
84:A3BF   8   8   LDA $84A475
84:A3C3   8   8   CMP $84A3C7
84:A3C7   8   8   BEQ $84:A3CC      ; Both referenced bytes read $F0 in this revision, so this path returns immediately.
84:A3C9   8   8   INC $1F9D         ; Only the unequal branch increments the separate byte.
84:A3CC   8   8   RTL               ; Return without entering an allocator.
```

### 84:A3B9

Column five requests an extra life.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; Tail jump to the life allocation path.
```

### 84:A3F7

Attempt one life allocation.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; Call the 16-slot item allocator. It returns byte A and word X.
```

### 84:A3FB

Initialize the selected pickup without copying fractional coordinates.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; With Z clear the pool was full. Return without retrying.
84:A3FD   8  16   INC $0000,X       ; Increment the slot's active byte.
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Install pickup kind four, distinct from drop column five.
84:A405   8  16   REP #$20
84:A407  16  16   LDA $05
84:A409  16  16   STA $0005,X       ; Copy the retired bat's integer X.
84:A40C  16  16   LDA $08
84:A40E  16  16   STA $0008,X       ; Copy integer Y. No persistent parent address is written here.
84:A411  16  16   SEP #$20          ; Return to byte A.
```

### 84:A420

Rejoin the Batton death tail.

```asm
; Source    M   X   Instruction       Interpretation
84:A420   8  16   SEP #$10          ; Narrow X even when allocation failed.
84:A422   8   8   RTL
```

### 82:82B9

Find the first vacant 48-byte item slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30
82:82BB  16  16   LDX #$1628        ; Start at $1628.
82:82BE  16  16   LDA $0000,X       ; Check the activation word, not just its low byte.
82:82C1  16  16   BEQ $82:833B      ; A free word branches to the success return.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance $30 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Continue while below $1928.
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Failure returns one with Z clear.
82:82D2   8  16   RTL
```

### 82:833B

Report the item slot through X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while keeping 16-bit X.
82:833D   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X1-BattonM501.md`
- `docs/enemies/native/batton-damage-source.json`
- `MegaEDXCore/Research/mmx1-item-drops.json`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Enemies.X1/Enemies/Functional/BattonM501.cs`
- `XSharp.Enemies.X1/Enemies/Functional/BattonControl.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/RNG.cs`
- `XSharpShared/Engine/Enemies/X1/X1ItemDrops.cs`
- `XSharp/Engine/NativeX1ItemDrops.cs`
- `XSharp.Tests/X1BattonM501ReviewTests.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/test_x1_batton_opening.py`
- `tools/parity/native_batton_opening.py`

## Open questions

- The stage 03 stream contains one original_object ID 45 subid zero at (1232,569). Roster.cs maps it to BattonM501. Marker 17 is admitted in isolation. With the player 112 pixels below it, X distance 128 still fails on visit 2 and 127 wakes it on visit 3. $87:A1A1 loads script 1 with duration 20. Visit 44 sets phase 2, +$33 to 600 and the flight descriptor. Visit 45 changes the position by (−181,+181) subpixels in screen axes. This is a controlled approach with fixed camera and target, without live input or a full mine population.
- BattonM501.OnSpawn sets LifeUpDropOdd to 100, giving TotalDropOdd 100. CommonEnemyIntegrationTests asserts those weights. Enemy.DropItems reads the current ushort RNG.Value without advancing it and uses a strict less-than test, which excludes the exact $FFFF endpoint with those weights. Reachability of that endpoint is not established. X1ItemDrops.GetWeights lacks argument six, and NativeX1ItemDrops handles Life before its recovery-slot reservation. The ROM split is by input byte, not a measured drop frequency.
- BattonControl probes left, right, above, below and uses BlockedUp. The native path checks above, below, right, left and requires the collision byte to equal $08. Whether this changes an observed collision needs a controlled scene. The C# callback test invokes OnContactDamage directly and cannot establish that the native HP-loss gate fired.
- The two direct Sea Attacker calls at $82:FB76 and $82:FBA4 in x1-event-0f and the Batton call at $87:A18D select the horizontal check at $82:FC41 (file $017C41). This actor passes Y=0. Direct ABI tests add Y=1 for both X offsets. The second comparison is conditional on passing the first. Magnitude 127 passes and 128 fails with either sign. On RTL A.low=0 and Z=1 mean success. C=1 on every failure and on a horizontal-only success after CPY. C=0 on a vertical success. D, DBR, X and Y survive and both widths are 8 bits again. See x1-event-0f for the optional vertical block. Actual vertical callers and any word beyond $86:E47E remain unproven.
- In test_mine_sibling_stores_then_contacts, fork after visits 1 and 43. Set only the player center to the actor center for the first eligible comparison with each descriptor. $84:9C4E, $84:9C59 and $84:9C80 fetch offsets 2,3,0,1 in order. $84:9CCE then fetches 1 and 2 on the accepted overlap. $84:9B25 reaches the damage boundary at $84:9D07. The test never rewrites +$20 and stops before HP loss.
- The recorded .NET 9 results in native_batton_opening match the movement on all 71 visits with either first-call alignment. Calling PreThink, DoFrame and PostThink directly after spawn changes the script duration at visits 1 and 2. Waiting one visit for the first controller call matches all sampled fields in this M-501 trial. A global delay would also shift Bone pursuit. See x1-actor-batton-bone for the separate controls. No rendering order or second activation was measured.
