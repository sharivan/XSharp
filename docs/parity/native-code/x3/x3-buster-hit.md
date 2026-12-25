# X3 — Normal buster slot dispatch, launch and receiver contact

On the pinned X3 USA revision, weapon ID $00 and the weapon routine select two different word tables. The normal shot inherits player facing, stores horizontal velocity of +/-$0400 and enables a centered four-pixel half-extent box. Each ordinary flight update moves with the accelerated velocity before limiting the stored speed. An independent receiver scan tests the first eligible overlapping slot in ascending address order. For receiver row zero, column zero costs three HP and routes surviving and lethal contacts through distinct routines that converge on the same normal-shot cleanup. A zero gun lookup signals carry, but the normal initializer does not branch on that result. The existing BSNES capture verifies idle launch and flight only. In particular, frames 3639 and 3640 both store $0600 while the latter advances by $0640.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot D during dispatch or X during the receiver scan | +$00 | 1 | Occupied when nonzero. The normal walker and contact scan each apply this test. | `00:DBA7`, `04:CB8B` |
| Weapon slot D during dispatch or X during the receiver scan | +$01 | 1 | Already doubled routine offset. Values 0, 2, 4, 6 and 8 select initialization, flight, reflection and the two contact exits. | `01:88D2`, `01:8B6D`, `01:8963`, `04:CF4E`, `04:CF60` |
| Weapon slot D during dispatch or X during the receiver scan | +$04 | 3 | Horizontal 16.8 position, fraction first. Gun placement updates only the integer word at +$05. | `01:8C1C`, `00:DBF1`, `04:CC6F` |
| Weapon slot D during dispatch or X during the receiver scan | +$07 | 3 | Vertical 16.8 position. The normal launch retains the low fractional byte. | `01:8BFE`, `00:DBF5`, `04:CC75` |
| Weapon slot D during dispatch or X during the receiver scan | +$0A | 1 | Weapon ID, doubled for code dispatch but used unscaled as a damage column. ID zero selects the normal buster. | `00:DBFF`, `01:8B71`, `04:CB95`, `04:CEE3` |
| Weapon slot D during dispatch or X during the receiver scan | +$0E | 1 | Visibility or bounds state. The outer dispatcher clears bit 7 and the normal flight checks the refreshed value for zero. | `00:DBFD`, `01:893F` |
| Weapon slot D during dispatch or X during the receiver scan | +$11 | 1 | Inherited bits 4-6 plus $04 on normal launch. Bit 6 controls gun mirroring, speed sign and acceleration direction. | `01:8B87`, `01:88EA`, `01:8913`, `01:8C0F` |
| Weapon slot D during dispatch or X during the receiver scan | +$1A | 2 | Signed horizontal speed in 8.8 units. Initial magnitude $0400, stored limit $0600. | `01:88F1`, `01:8924`, `01:8937`, `01:8950`, `04:CFA8` |
| Weapon slot D during dispatch or X during the receiver scan | +$1C | 2 | Vertical velocity in 8.8 units, zero on launch and $0300 on reflection. | `01:88F3`, `01:8955` |
| Weapon slot D during dispatch or X during the receiver scan | +$1E | 2 | Vertical and horizontal acceleration magnitudes in that order. Reflection clears both bytes in a single store. | `01:8902`, `01:8900`, `01:8957` |
| Weapon slot D during dispatch or X during the receiver scan | +$20 | 2 | Hitbox offset in data bank $06. Normal value $B7FB identifies signed offsets 0,0 and half-extents 4,4. | `01:88F8`, `04:CC64`, `04:CC92` |
| Weapon slot D during dispatch or X during the receiver scan | +$22 | 4 | Previous integer X and Y as two consecutive words captured before the normal update. | `00:DBF3`, `00:DBF7` |
| Weapon slot D during dispatch or X during the receiver scan | +$30 | 1 | Nonzero excludes the weapon from the receiver scan. Clear at launch, incremented on reflection, nonlethal hit and shared impact cleanup. | `01:8B89`, `01:895F`, `04:CB90`, `04:CF57`, `01:8966` |
| Weapon slot D during dispatch or X during the receiver scan | +$33 | 4 | Integer impact X then Y. Both normal contact exits invoke the effect helper that uses this pair. | `04:CFD2`, `04:CFD8`, `01:8968` |
| Receiver direct page | +$0E | 1 | Zero prevents scanning weapon records. | `04:CB82` |
| Receiver direct page | +$20 | 2 | Nonzero data-bank pointer to signed box offsets followed by unsigned half-extents. | `04:CC5D`, `04:CC95` |
| Receiver direct page | +$27 | 1 | Low seven bits are HP. The scan clears bit 7 first, and ordinary contact sets it after the HP calculation. | `04:CB76`, `04:CB7A`, `04:CF38`, `04:CF44`, `04:CF5C`, `04:CFA1` |
| Receiver direct page | +$28 | 1 | Index into the table of relative damage-row offsets at $06:E4A5. | `04:CEEC`, `04:CEF1`, `04:CEF3` |
| Receiver direct page | +$30 | 1 | Receiver-side contact inhibitor tested before the first weapon slot. | `04:CB7E` |
| Zero-page overlap scratch | +$04 | 2 | Inclusive horizontal overlap in integer pixels, valid after an accepted horizontal comparison. | `04:CCF9`, `04:CCFC` |
| Zero-page overlap scratch | +$06 | 2 | Inclusive vertical overlap in integer pixels after the second comparison. | `04:CD50`, `04:CD53` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F7A8` | `F4 F7` | `00` | `00:F7F4` | `00:DC03` | Weapon ID $00 selects the first word in the program-bank table indexed by twice the ID. No bounds check occurs here. |
| `00:F7F5` | `D2 88 01` | encoded | `01:88D2` | `00:F7F4` | The first wrapper calls the normal projectile controller. |
| `01:88D8` | `E2 88` | `01` | `01:88E2` | `01:88D4` | Routine $00 initializes the shot. |
| `01:88DA` | `13 89` | `01` | `01:8913` | `01:88D4` | Routine $02 steers flight. |
| `01:88DC` | `48 89` | `01` | `01:8948` | `01:88D4` | Routine $04 converts a reflection to inert flight. |
| `01:88DE` | `66 89` | `01` | `01:8966` | `01:88D4` | Routine $06 handles a lethal contact. |
| `01:88E0` | `66 89` | `01` | `01:8966` | `01:88D4` | Routine $08 uses the same target for a surviving contact. |
| `01:88E3` | `6B 8B` | `01` | `01:8B6B` | `01:88E2` | Common position and launch flags initializer. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Carry-returning two-box overlap routine. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | First accepted overlap transfers to damage processing. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Contact-point helper returns integer coordinates through scratch memory. |
| `01:8969` | `57 D7 04` | encoded | `04:D757` | `01:8968` | Impact-object helper for both normal shot contact exits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB9F

Walk the ordinary weapon pool with D identifying the current slot. REP defines the first word load and SEP fixes byte registers before the occupied test.

```asm
; Source    M   X   Instruction       Interpretation
00:DB9F   8   8   REP #$20          ; Force the accumulator to 16 bits for the slot base.
00:DBA1  16   8   LDA #$10D8        ; Begin the nine-slot walk at $10D8.
00:DBA4  16   8   TCD               ; Use the computed slot address as D.
00:DBA5  16   8   SEP #$30          ; Set both register widths to eight bits before interpreting the active byte.
00:DBA7   8   8   LDA $00
00:DBA9   8   8   BEQ $00:DBAE      ; Skip empty slots.
00:DBAB   8   8   JSR $DBEF         ; Snapshot the previous position and dispatch the active weapon.
00:DBAE   8   8   LDA $1F25
00:DBB1   8   8   BNE $00:DBDC      ; A nonzero $1F25 transfers to the other loop's stride at $DBDC.
00:DBB3   8   8   REP #$21          ; Widen A and clear carry together before adding the stride.
00:DBB5  16   8   TDC
00:DBB6  16   8   ADC #$0040        ; Move to the next $40-byte record.
00:DBB9  16   8   CMP #$1318        ; $1318 is the first address beyond the weapon pool.
00:DBBC  16   8   BCC $00:DBA4      ; Use the computed next base while it remains below the limit.
00:DBBE  16   8   SEP #$30
00:DBC0   8   8   RTS
```

### 00:DBEF

Record the pre-update integer position and tail-dispatch by weapon ID. The entry at $DBF9 skips the snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:DBEF   8   8   REP #$20
00:DBF1  16   8   LDA $05
00:DBF3  16   8   STA $22           ; Save the integer X coordinate at slot +$22.
00:DBF5  16   8   LDA $08
00:DBF7  16   8   STA $24           ; Save the integer Y coordinate at slot +$24.
00:DBF9  16   8   SEP #$20          ; Both A and index registers are bytes for the following dispatch.
00:DBFB   8   8   LDA #$80
00:DBFD   8   8   TRB $0E           ; Clear only bit 7 of the slot's visibility byte.
00:DBFF   8   8   LDA $0A           ; Read the weapon ID independently of its routine.
00:DC01   8   8   ASL A             ; Double the ID to obtain a byte offset into a table of words.
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; Jump through the program-bank table at $00:F7A8. Its first word selects $00:F7F4.
```

### 00:F7F4

Enter the normal buster from ID zero and return to the slot walker.

```asm
; Source    M   X   Instruction       Interpretation
00:F7F4   8   8   JSL $0188D2       ; Call the bank $01 routine for the current direct-page weapon.
00:F7F8   8   8   RTS               ; The outer indirect jump did not push a new return address.
```

### 01:88D2

Dispatch the normal buster by an already scaled routine byte. The ID wrapper inherited byte registers from $00:DBF9.

```asm
; Source    M   X   Instruction       Interpretation
01:88D2   8   8   LDX $01           ; Use +$01 as a byte offset without another shift.
01:88D4   8   8   JSR ($88D8,X)     ; Call the selected word in $01:88D8, with offsets $00, $02, $04, $06 and $08.
01:88D7   8   8   RTL               ; Return to the ID-zero wrapper.
```

### 01:88E2

Initialize normal buster velocity, hitbox, acceleration and animation.

```asm
; Source    M   X   Instruction       Interpretation
01:88E2   8   8   JSR $8B6B         ; Set routine 2, copy player orientation and attempt the gun-position lookup. There is no carry test after this call.
01:88E5   8   8   REP #$20          ; The next BIT reads a word starting at +$10.
01:88E7  16   8   LDA #$0400
01:88EA  16   8   BIT $10
01:88EC  16   8   BVS $01:88F1      ; Word bit 14 is byte +$11 bit 6. Keep +$0400 when set.
01:88EE  16   8   LDA #$FC00
01:88F1  16   8   STA $1A           ; Store signed horizontal speed in 8.8 units. $FC00 is -4 pixels per update.
01:88F3  16   8   STZ $1C           ; Start with zero vertical speed.
01:88F5  16   8   LDA #$B7FB
01:88F8  16   8   STA $20           ; Point at the four-byte box in data bank $06, offset $B7FB.
01:88FA  16   8   SEP #$20
01:88FC   8   8   STZ $2F           ; Clear the shot's +$2F byte.
01:88FE   8   8   LDA #$40
01:8900   8   8   STA $1F           ; Set horizontal acceleration magnitude to $40, one quarter pixel per update squared.
01:8902   8   8   STZ $1E           ; Clear vertical acceleration.
01:8904   8   8   JSL $02D636       ; Evaluate the initial position against camera bounds.
01:8908   8   8   LDA #$08
01:890A   8   8   STA $16           ; Select sheet $08.
01:890C   8   8   LDA #$04
01:890E   8   8   JSL $04B967       ; Start selector $04. No initial movement call precedes this return.
01:8912   8   8   RTS
```

### 01:8913

Update the negative-facing branch, then apply its lower bound to stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:8913   8   8   BIT $11
01:8915   8   8   BVS $01:892A      ; Branch on bit 6 of +$11 to the positive-facing helper.
01:8917   8   8   JSL $02D6F8       ; Subtract acceleration and integrate the full new velocity in $02:D6F8.
01:891B   8   8   REP #$20
01:891D  16   8   LDA #$FA00
01:8920  16   8   CMP $1A
01:8922  16   8   BMI $01:8926      ; When $FA00 minus the updated velocity is negative, leave the velocity untouched.
01:8924  16   8   STA $1A           ; Otherwise store the negative limit after movement.
01:8926  16   8   SEP #$20
01:8928   8   8   BRA $01:893B      ; Join the common post-motion visibility test.
```

### 01:892A

Update the positive-facing branch and share the post-motion test.

```asm
; Source    M   X   Instruction       Interpretation
01:892A   8   8   JSL $02D719       ; The positive helper adds +$1F and integrates before returning.
01:892E   8   8   REP #$20
01:8930  16   8   LDA #$0600
01:8933  16   8   CMP $1A
01:8935  16   8   BPL $01:8939      ; Leave velocity unchanged when $0600 minus velocity is nonnegative.
01:8937  16   8   STA $1A           ; Cap stored positive velocity at six pixels per update.
01:8939  16   8   SEP #$20
01:893B   8   8   JSL $02D636       ; Recompute the bounds byte after motion on either branch.
01:893F   8   8   LDA $0E
01:8941   8   8   BEQ $01:896C      ; Out-of-bounds shots bypass the contact-effect request and go directly to retirement.
01:8943   8   8   JSL $04B94A       ; Advance the animation while in bounds.
01:8947   8   8   RTS
```

### 01:8948

Convert a reflection to non-damaging flight on its next update.

```asm
; Source    M   X   Instruction       Interpretation
01:8948   8   8   REP #$20
01:894A  16   8   LDA $1A
01:894C  16   8   EOR #$FFFF
01:894F  16   8   INC A
01:8950  16   8   STA $1A           ; Negate horizontal velocity with two's-complement arithmetic.
01:8952  16   8   LDA #$0300
01:8955  16   8   STA $1C           ; Set vertical velocity to +$0300, which the integration helper subtracts from Y.
01:8957  16   8   STZ $1E           ; Clear both acceleration bytes with a word store.
01:8959  16   8   SEP #$20
01:895B   8   8   JSL $02D636       ; Update visibility without integrating position on this branch.
01:895F   8   8   INC $30           ; Increment the byte that excludes this projectile from subsequent receiver scans.
01:8961   8   8   LDA #$02
01:8963   8   8   STA $01           ; Resume flight routine 2.
01:8965   8   8   RTS
```

### 01:8966

Retire a normal shot after either kind of ordinary hit or via the shorter bounds exit.

```asm
; Source    M   X   Instruction       Interpretation
01:8966   8   8   INC $30           ; Routine offsets 6 and 8 share this entry. Increment the contact inhibitor.
01:8968   8   8   JSL $04D757       ; Request the impact object using slot +$33 and +$35.
01:896C   8   8   DEC $0A0D         ; Both retirement paths decrement the shared counter at $0A0D.
01:896F   8   8   JSL $02D933       ; Invoke the shared slot cleanup.
01:8973   8   8   RTS
```

### 01:8B6B

Prepare the common gun-position lookup for the normal and semi-charged initializers.

```asm
; Source    M   X   Instruction       Interpretation
01:8B6B   8   8   LDA #$02
01:8B6D   8   8   STA $01           ; Advance the weapon to routine 2 before looking up its position.
01:8B6F   8   8   LDY #$04
01:8B71   8   8   LDA $0A
01:8B73   8   8   CMP #$01
01:8B75   8   8   BNE $01:8B79      ; Keep $04 for ID zero. ID one changes the mask contribution to $06.
01:8B77   8   8   LDY #$06
01:8B79   8   8   STY $0000         ; Save those low flag bits in scratch memory.
01:8B7C   8   8   LDX $1FAE
01:8B7F   8   8   LDA $09E9
01:8B82   8   8   AND #$70          ; Retain player orientation and attribute bits 4 through 6.
01:8B84   8   8   ORA $0000
01:8B87   8   8   STA $11           ; Copy the merged flags into the weapon.
01:8B89   8   8   STZ $30           ; Permit receiver contact by clearing +$30.
01:8B8B   8   8   STZ $0004         ; Start with the signed Y-write suppression flag clear.
01:8B8E   8   8   LDX $0A
01:8B90   8   8   CPX #$01
01:8B92   8   8   BNE $01:8B97      ; Normal ID zero skips the decrement, so a valid lookup writes both axes.
01:8B94   8   8   DEC $0004
01:8B97   8   8   BRA $01:8BA0      ; Tail-branch into the shared lookup. Its RTS returns to the weapon initializer.
```

### 01:8BA0

Switch to zero direct page while retaining the slot address in X.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA0   8   8   PHD               ; Save D before repurposing it for scratch words.
01:8BA1   8   8   REP #$30          ; Use word registers for slot addresses and coordinate arithmetic.
01:8BA3  16  16   TDC
01:8BA4  16  16   TAX               ; Copy the incoming weapon base from D through A to X.
01:8BA5  16  16   LDA #$0000
01:8BA8  16  16   TCD               ; Direct-page long pointers below are now based at zero.
01:8BA9  16  16   LDA $0A8E
01:8BAC  16  16   AND #$00FF
01:8BAF  16  16   BEQ $01:8BC4      ; A zero selector at $0A8E selects the X pointer pair below.
01:8BB1  16  16   LDA #$0039
01:8BB4  16  16   STA $12
01:8BB6  16  16   STA $16
01:8BB8  16  16   LDA #$9161
01:8BBB  16  16   STA $10
01:8BBD  16  16   LDA #$91D9
01:8BC0  16  16   STA $14
01:8BC2  16  16   BRA $01:8BD5      ; The alternate character's setup joins the image lookup.
```

### 01:8BC4

Build two 24-bit pointers from bank and offset words and obtain a byte index.

```asm
; Source    M   X   Instruction       Interpretation
01:8BC4  16  16   LDA #$0039
01:8BC7  16  16   STA $12           ; Use bank $39 for the image-to-offset lookup.
01:8BC9  16  16   STA $16           ; Use the same bank for signed displacement pairs.
01:8BCB  16  16   LDA #$9000
01:8BCE  16  16   STA $10           ; Install $39:9000 at scratch $10-$12.
01:8BD0  16  16   LDA #$9064
01:8BD3  16  16   STA $14           ; Install $39:9064 at scratch $14-$16.
01:8BD5  16  16   LDA $09EF
01:8BD8  16  16   AND #$007F        ; Strip bit 7 from the current image byte, leaving an index in $00-$7F.
01:8BDB  16  16   TAY
01:8BDC  16  16   LDA [$10],Y       ; Read the indexed word and retain only its low byte.
01:8BDE  16  16   AND #$00FF
01:8BE1  16  16   TAY
01:8BE2  16  16   BNE $01:8BE7      ; A nonzero byte is the displacement offset itself. Do not multiply it by two.
01:8BE4  16  16   SEC               ; A zero entry sets carry without writing new coordinates.
01:8BE5  16  16   BRA $01:8C20      ; Restore registers and D through the common epilogue.
```

### 01:8BE7

Apply signed Y and facing-dependent X displacements while retaining slot fractions.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE7  16  16   LDA [$14],Y       ; The first displacement byte is signed Y.
01:8BE9  16  16   AND #$00FF
01:8BEC  16  16   BIT #$0080
01:8BEF  16  16   BEQ $01:8BF4      ; Skip sign extension for nonnegative values.
01:8BF1  16  16   ORA #$FF00
01:8BF4  16  16   STA $02           ; Save the sign-extended Y displacement.
01:8BF6  16  16   BIT $03           ; A word BIT at $03 tests bit 7 of the flag at $04 through N.
01:8BF8  16  16   BMI $01:8C01      ; Skip writing Y only if the suppression flag is negative.
01:8BFA  16  16   CLC
01:8BFB  16  16   ADC $09E0
01:8BFE  16  16   STA $0008,X       ; Write the player's integer Y plus offset. Slot +$07 remains intact.
01:8C01  16  16   INY
01:8C02  16  16   LDA [$14],Y       ; Read the next displacement byte for X.
01:8C04  16  16   AND #$00FF
01:8C07  16  16   BIT #$0080
01:8C0A  16  16   BEQ $01:8C0F      ; Skip sign extension for a nonnegative horizontal offset.
01:8C0C  16  16   ORA #$FF00
01:8C0F  16  16   BIT $0010,X
01:8C12  16  16   BVC $01:8C18      ; Keep the signed offset when slot +$11 bit 6 is clear, otherwise negate it.
01:8C14  16  16   EOR #$FFFF
01:8C17  16  16   INC A
01:8C18  16  16   CLC
01:8C19  16  16   ADC $09DD
01:8C1C  16  16   STA $0005,X       ; Write only integer X, leaving the prior fraction at +$04.
01:8C1F  16  16   CLC               ; Clear carry to indicate a completed lookup.
01:8C20  16  16   SEP #$30          ; Return with byte-sized A and index registers on both outcomes.
01:8C22   8   8   PLD               ; Restore D to the original slot.
01:8C23   8   8   RTS
```

### 04:CB74

Start an enemy receiver's scan of the same nine weapon slots. A is byte-sized on entry, as required by the immediate AND and the caller at $02:E32B. REP widens both indexes and clears V.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Set X and Y to 16 bits for absolute slot addresses.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Remove the old high-bit marker before testing remaining HP.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero low-seven-bit HP ends this scan.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero receiver +$30 suppresses the scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero receiver +$0E suppresses the scan.
04:CB86   8  16   LDX #$10D8        ; Start at the first weapon record.
04:CB89   8  16   SEP #$20          ; Restore a byte accumulator after each 16-bit stride calculation.
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; An empty slot advances to the next candidate.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Also skip an occupied weapon with a nonzero +$30 inhibitor.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Normal ID zero proceeds to the two exclusion comparisons.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; For ID $12 alone, a nonzero receiver +$2F skips this candidate.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise ID $12 proceeds to overlap testing.
```

### 04:CBA2

Distinguish terminating IDs from a missed overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; An eligible ID $0C ends the entire scan, even with later slots remaining.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 takes the same early return.
04:CBAA   8  16   JSL $04CC5C       ; Compare receiver D against weapon X using their current hitbox pointers.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear continues the slot walk.
04:CBB0   8  16   JMP $CEDC         ; Carry set commits the first contact to the damage path, with X still pointing to the weapon.
```

### 04:CBB3

Advance one weapon record or return a zero result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Clear carry explicitly before adding the word stride.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Advance one $40-byte slot.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Stop before the exclusive boundary $1318.
04:CBBD  16  16   BCC $04:CB89      ; Loop through $12D8 inclusive.
04:CBBF  16  16   SEP #$30          ; Restore byte widths for the early exits and exhausted search.
04:CBC1   8   8   LDA #$00          ; Report no contact.
04:CBC3   8   8   RTL
```

### 04:CC5C

Check the receiver's hitbox pointer with the 16-bit Y register inherited from the slot scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Load the receiver's two-byte box address.
04:CC5F   8  16   BNE $04:CC64      ; Only a nonzero pointer permits reading the other object's box.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Return carry clear for an absent receiver box.
04:CC63   8  16   RTL
```

### 04:CC64

Check the weapon's hitbox pointer before reading its record.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Load the weapon's box address, normally $B7FB for ID zero.
04:CC67   8  16   BNE $04:CC6C      ; A nonzero address continues to the box calculation.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; An absent weapon box cannot register a hit.
04:CC6B   8  16   RTL
```

### 04:CC6C

Collect the two integer origins, flags and half-extent sums for an overlap test.

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X
04:CC72  16  16   STA $0004         ; Save the weapon's integer X.
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006         ; Save the weapon's integer Y.
04:CC7B  16  16   LDA $05
04:CC7D  16  16   STA $000C         ; Save the receiver's integer X.
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E         ; Save the receiver's integer Y.
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X
04:CC8A   8  16   STA $0008         ; Save the weapon flags for mirroring its box offsets.
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009         ; Save the receiver flags separately.
04:CC92   8  16   LDY $0020,X       ; Y now points to the weapon's box in the data bank.
04:CC95   8  16   LDX $20           ; X now points to the receiver's box in the same bank.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Temporarily use D = 0 for the overlap scratch area.
04:CC9C   8  16   LDA $0002,X
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Add the two horizontal half-extents as bytes.
04:CCA3   8  16   STA $00           ; Keep the low-byte sum in a zero-extended scratch word.
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y       ; Add the two vertical half-extents as bytes.
04:CCAE   8  16   STA $02           ; Store the second zero-extended sum at $02.
04:CCB0   8  16   STZ $03
```

### 04:CCB2

Compute signed horizontal center separation, overlap length and the inclusive edge condition.

```asm
; Source    M   X   Instruction       Interpretation
04:CCB2   8  16   REP #$21          ; Widen A and clear carry before center arithmetic.
04:CCB4  16  16   LDA $0000,Y
04:CCB7  16  16   AND #$00FF
04:CCBA  16  16   BIT #$0080
04:CCBD  16  16   BEQ $04:CCC2      ; Sign-extend the weapon's horizontal displacement only when negative.
04:CCBF  16  16   ORA #$FF00
04:CCC2  16  16   BIT $07
04:CCC4  16  16   BVC $04:CCCA      ; Use weapon flags bit 6 to decide whether to negate it.
04:CCC6  16  16   EOR #$FFFF
04:CCC9  16  16   INC A
04:CCCA  16  16   STA $0A           ; Retain this signed displacement separately.
04:CCCC  16  16   STZ $10
04:CCCE  16  16   LDA $0000,X
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC      ; Sign-extend the receiver displacement when its high bit is set.
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08
04:CCDE  16  16   BVC $04:CCE4      ; Apply the receiver's own horizontal flip independently.
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add the oriented receiver offset to the receiver's integer origin.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A           ; Subtract the weapon's oriented offset after subtracting its origin.
04:CCEC  16  16   BPL $04:CCF4      ; A negative difference records the left-hand receiver before taking the absolute value.
04:CCEE  16  16   DEC $10
04:CCF0  16  16   EOR #$FFFF
04:CCF3  16  16   INC A
04:CCF4  16  16   STA $04           ; Save the absolute horizontal separation.
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Carry set means separation is at most the sum of half-widths.
04:CCFB  16  16   INC A             ; Add one for inclusive overlap length. INC leaves the comparison carry intact.
04:CCFC  16  16   STA $04           ; Keep unsigned overlap for impact placement.
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00           ; Save a signed overlap in scratch $00.
04:CD08  16  16   BCC $04:CD5F      ; Reject a horizontal miss before computing the vertical axis.
```

### 04:CD0A

Repeat for vertical orientation and leave the result in carry while restoring the caller's registers.

```asm
; Source    M   X   Instruction       Interpretation
04:CD0A  16  16   LDA $0001,Y
04:CD0D  16  16   AND #$00FF
04:CD10  16  16   BIT #$0080
04:CD13  16  16   BEQ $04:CD18      ; Sign-extend the weapon Y offset if necessary.
04:CD15  16  16   ORA #$FF00
04:CD18  16  16   BIT $07
04:CD1A  16  16   BPL $04:CD20      ; Weapon flags bit 7 selects vertical mirroring.
04:CD1C  16  16   EOR #$FFFF
04:CD1F  16  16   INC A
04:CD20  16  16   STA $0A           ; Retain the oriented weapon displacement.
04:CD22  16  16   STZ $10
04:CD24  16  16   LDA $0001,X
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32      ; Sign-extend the receiver Y offset if necessary.
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08
04:CD34  16  16   BPL $04:CD3A      ; Use receiver flags bit 7 for the second vertical orientation.
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E           ; Compute the receiver's vertical center.
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; Subtract the remaining weapon offset to finish the center difference.
04:CD43  16  16   BPL $04:CD4B      ; Keep the sign separately before taking the magnitude.
04:CD45  16  16   DEC $10
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06           ; Save the absolute vertical separation.
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; An equal separation and half-height sum still produce carry set.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06           ; Store vertical overlap including the touching pixel.
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02           ; Save the directional overlap at $02.
04:CD5F  16  16   SEP #$20          ; SEP changes only accumulator width. The exit retains either the horizontal miss or the vertical comparison carry.
04:CD61   8  16   PLD               ; Restore the receiver direct page.
04:CD62   8  16   PLX               ; Restore the weapon base in X.
04:CD63   8  16   PLY
04:CD64   8  16   RTL
```

### 04:CEDC

Select a damage byte by receiver row and weapon column, with index registers still wide.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Reset receiver +$33 on the contact entry used by this scan.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Remember the selected weapon base.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF        ; Keep the low byte of weapon +$0A as the damage column.
04:CEE9  16  16   STA $0000
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF        ; Take the receiver row from +$28.
04:CEF1  16  16   ASL A             ; Scale the row index for a table of relative word offsets.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Assuming data bank $06, row zero reads $0092 from $06:E4A5.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the unscaled weapon column to that relative offset.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005         ; Initialize the secondary result byte.
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the selected weapon ID.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Set the initial result to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Read a single cell at $06:E4A5 plus the computed offset. Row zero and ID zero read $03 at $06:E537.
04:CF11   8  16   BPL $04:CF22      ; Clear high bit selects ordinary damage, including value zero.
04:CF13   8  16   STX $0000
04:CF16   8  16   AND #$7F          ; Strip bit 7 before using the remaining value as a byte offset.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Call a program-bank special handler instead of subtracting the raw byte.
04:CF1C   8  16   LDX $0000
04:CF1F   8  16   JMP $CFA3         ; Special handlers rejoin after the ordinary HP update.
```

### 04:CF22

Ordinary damage reduces the receiver's masked HP and puts a surviving hit's projectile into routine 8.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27      ; Skip the result clear if the damage byte is nonzero.
04:CF24   8  16   STZ $0004         ; Zero damage clears the result byte but continues into the common subtraction.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32      ; Weapon $19 takes the extra call before ordinary damage.
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38      ; ID zero skips that call, as do other IDs outside $19 and $1A.
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the selected byte from the receiver's low seven HP bits.
04:CF40   8  16   BMI $04:CF5C      ; Negative remainder takes the lethal path.
04:CF42   8  16   BEQ $04:CF5C      ; An exact HP match is also lethal.
04:CF44   8  16   STA $27           ; Save the positive remainder.
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000       ; Invoke the shared event routine with selector $20.
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Choose weapon routine 8 for a surviving receiver.
04:CF51   8  16   STZ $0002,X       ; Clear the weapon's secondary state.
04:CF54   8  16   STZ $0003,X       ; Clear its substate as well.
04:CF57   8  16   INC $0030,X       ; Immediately inhibit further contact from this shot.
04:CF5A   8  16   BRA $04:CF6A      ; Continue to the weapon-specific follow-up checks.
```

### 04:CF5C

Lethal contact selects normal-shot routine 6 without the preceding routine-8 state clears.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Set the remaining HP to zero before the common marker is applied.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Select routine 6, which aliases routine 8 for ID zero.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004         ; Return the lethal result marker $FF through scratch $04.
04:CF68   8  16   BRA $04:CF9F      ; Continue to the common receiver marker.
```

### 04:CF6A

Resolve the ordinary normal-shot continuation after a nonlethal contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; ID $04 takes another receiver-specific path.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; ID $17 takes the timed path.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; ID zero skips the special writes and joins $CF9F.
04:CF79   8  16   BRA $04:CF89      ; ID $0E joins the same timed path as $17.
```

### 04:CF9F

Mark the receiver and derive a direction flag from the chosen weapon's velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set receiver +$27 bit 7 while preserving its new low seven HP bits.
04:CFA3   8  16   LDA #$00
04:CFA5   8  16   STA $1F2D         ; Start with the global direction flag clear.
04:CFA8   8  16   LDY $001A,X
04:CFAB   8  16   BEQ $04:CFB6      ; Use relative positions if horizontal velocity is zero.
04:CFAD   8  16   BPL $04:CFBF      ; A positive velocity keeps the cleared flag.
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D         ; A negative velocity sets $1F2D to $40.
04:CFB4   8  16   BRA $04:CFBF      ; Proceed to contact-point calculation.
```

### 04:CFB6

Resolve the zero-velocity direction from integer X coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05           ; Compare weapon X to receiver X.
04:CFBB   8  16   BCC $04:CFBF      ; A smaller weapon X retains the cleared direction flag.
04:CFBD   8  16   BRA $04:CFAF      ; Otherwise set the same flag as negative horizontal velocity.
```

### 04:CFBF

Retain result bytes across the impact helper, then store the integer point in the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Preserve the main result while overlap scratch is reused.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA               ; Preserve the secondary result too.
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Recompute the overlap and derive a contact point in scratch $00 and $02.
04:CFCC   8  16   PLX               ; Recover the selected weapon's base.
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Save integer impact X in the weapon.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Save integer impact Y in the weapon.
04:CFDB  16  16   SEP #$30          ; Restore byte register widths before reading the stacked results.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A zero secondary result skips the explicit overflow set.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Return the primary result in A.
04:CFE3   8   8   RTL
```

## Sources

- `docs/parity/x3-basic-buster-source.json`
- `docs/parity/x3-buster-damage-source.json`
- `XSharp/Engine/Players/X3BusterControl.cs`
- `XSharp/Engine/Players/X3WeaponHitboxes.cs`
- `XSharp.Tests/Fixtures/Armor/x3-basic-buster-capture.json`
- `XSharp.Tests/Fixtures/Armor/x3-basic-buster.csv`
- `XSharp.Tests/X3BusterControlTests.cs`

## Open questions

- Static decoding plus an offline check of the existing idle-shot trace. No new emulation, enemy contact measurement or whole-scene parity test. The path starts with an occupied weapon slot and does not establish input admission, allocation timing or ordering between actors.
- The collision helper and damage reads assume DBR $06, consistent with the stored hitbox, receiver-row receipt and runtime setup. These routines do not set DBR themselves. Special handler results, reflected contact triggers and caller-specific reactions require separate review.
- A zero gun-table entry returns carry set without a new position here. Reachability with ordinary play and the prior coordinate contents of a reused slot remain open. The second character's pointer family and the alternate slot update path at $00:DBC1 are outside this note.
