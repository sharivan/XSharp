# X3 — Dash buster in player weapon slot $06, including reflection and impact

X3 USA uses $06 in the $F7A8 weapon directory for the dash buster. The player shot builder can replace candidate zero with $06 when +$55 is nonzero and +$63 is zero. Ordinary buster selection retains that ID. Two launch paths can activate the selected $40-byte slot. The controller increments $0A3B when it actually initializes, inherits facing and starts at six pixels per tick with no acceleration. Reflection reverses X without moving, then the next flight tick applies downward acceleration before integration. The two hit modes share a saved-contact effect request. A shot leaving the active window bypasses that request, but all three exits balance the global shot and dash counters. This is a runtime pool, with no stage-event family for this directory.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot | +$00 | 1 | Activation byte. Allocation requires a zero word with +$01. A positive header skips controller dispatch in the alternate pass. | `80:DBA7`, `80:DBCD`, `02:D8C9`, `04:A39D`, `04:A476`, `02:D935` |
| Weapon slot | +$01 | 1 | Even lifecycle offset. Zero initializes, 2 moves, 4 reflects and 6 or 8 consumes the shot. | `01:8AE9`, `01:8B6D`, `04:CFF1`, `01:8B57`, `04:CF60`, `04:CF4E` |
| Weapon slot | +$04 | 3 | X in units of 1/256 pixel. The launcher stores the integer word at +$05 and retains the previous low fraction. | `01:8C1C`, `02:D793`, `02:D7A0`, `80:DBF1` |
| Weapon slot | +$07 | 3 | Y in units of 1/256 pixel. Integer gun positioning starts at +$08. Positive native vertical speed moves the shot upward. | `01:8BFE`, `02:D7A9`, `02:D7BB`, `80:DBF5` |
| Weapon slot | +$0A | 1 | Runtime player weapon ID. The dash promotion writes 6 before any applicable special-weapon replacement. | `04:A50A`, `04:A519`, `04:A547`, `04:A54F`, `80:DBFF` |
| Weapon slot | +$0B | 1 | Slot argument copied from the player grouping byte on the ordinary launch path. ID selection uses +$0A. | `04:A3B3`, `04:A3B6` |
| Weapon slot | +$0E | 1 | Bit 7 is cleared before dispatch. The flight path treats a zero result after submission as an offscreen exit. | `80:DBFD`, `01:8B2D`, `01:8B31`, `01:8B33` |
| Weapon slot | +$11 | 1 | Bits 4 through 6 copied from player +$11, combined with $04. Bit 6 chooses right-facing speed and mirrors the horizontal gun offset. | `01:8B82`, `01:8B87`, `01:8C0F`, `01:8B04` |
| Weapon slot | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Initialized to plus or minus 1536 and negated on reflection. | `01:8B0B`, `01:8B3C`, `01:8B42`, `02:D715` |
| Weapon slot | +$1C | 2 | Signed native vertical velocity in the same units. Starts at zero and is reset to 768 on reflection. | `01:8B0D`, `01:8B47`, `02:D707`, `02:D7A9` |
| Weapon slot | +$1E | 1 | Vertical acceleration subtracted before integration. Initially zero, then $40 after reflection. | `01:8B18`, `01:8B4D`, `02:D6FC`, `02:D707` |
| Weapon slot | +$1F | 1 | Unsigned amount subtracted from VX. Zero during normal and reflected dash-shot flight. | `01:8B16`, `02:D70A`, `02:D715` |
| Weapon slot | +$20 | 2 | Collision descriptor offset in data bank $06. $B7FB has signed offsets zero and half-extents 4 by 4. | `01:8B0F`, `01:8B12` |
| Weapon slot | +$22 | 2 | Integer X snapshot taken on the ordinary scan. | `80:DBF3` |
| Weapon slot | +$24 | 2 | Integer Y snapshot taken on the ordinary scan. | `80:DBF7` |
| Weapon slot | +$30 | 1 | Receiver scan inhibitor. The generic reflection response increments it before the controller increments it again. The byte is tested for nonzero. | `01:8B89`, `04:CB90`, `04:CFFE`, `01:8B53`, `01:8B5A` |
| Weapon slot | +$33 | 4 | Saved integer contact X then Y, consumed by the $04:D757 effect request before the weapon slot is released. | `01:8B5C` |
| Player D = $09D8 | +$33 | 1 | Current selection. Zero preserves the primary candidate. Selection $12 bypasses the final replacement lookup. | `04:A4D2`, `04:A521`, `04:A534`, `04:A538` |
| Player D = $09D8 | +$35 | 1 | Active shot count at $0A0D. Incremented when the launch activates the slot, decremented at release. | `04:A39B`, `04:A474`, `01:8B60` |
| Player D = $09D8 | +$55 | 1 | Dash state byte checked for nonzero when the original candidate is zero. Air and vertical dash paths both seed $40. | `04:8AD5`, `04:8C1E`, `04:A6EC`, `04:A50F` |
| Player D = $09D8 | +$59 | 1 | Shot request. Its upper seven bits after a right shift contribute to the primary candidate index. | `04:A4CA`, `04:A4FF`, `04:A501`, `04:A404`, `04:A4C7` |
| Player D = $09D8 | +$63 | 1 | Initialized dash shot count at $0A3B. A nonzero value blocks another promotion. | `04:A513`, `04:A515`, `01:8AFC`, `01:8B63` |
| Player D = $09D8 | +$B6 | 1 | Candidate table group. Multiply by four, then add the request shifted right one. | `04:A4F8`, `04:A4FA`, `04:A4FC`, `04:A503` |
| Zero direct page | $10 | 3 | Long pointer for the player index. $39:9000 or $39:9161 according to the low byte of $0A8E. The seven-bit state selects one byte. | `01:8BAF`, `01:8BB4`, `01:8BBB`, `01:8BC7`, `01:8BCE`, `01:8BDC` |
| Zero direct page | $14 | 3 | Long pointer to the displacement pairs. $39:9064 or $39:91D9. A zero first-stage index suppresses both reads. | `01:8BB6`, `01:8BC0`, `01:8BC9`, `01:8BD3`, `01:8BE7`, `01:8C02` |
| Low WRAM | $1F25 | 1 | The two scan tails test this byte after each weapon and can switch passes before the next slot. | `80:DBAE`, `80:DBB1`, `80:DBDC`, `80:DBDF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Ordinary weapon slot dispatch with coordinate snapshot. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Alternate dispatch without a new snapshot. |
| `80:F7B4` | `12 F8` | `80` | `80:F812` | `80:DC03` | Word in bank $80 at $F7A8 + 2 * $06. |
| `80:F813` | `E9 8A 01` | encoded | `01:8AE9` | `80:F812` | Three-byte operand of the assigned weapon bridge. |
| `01:8AEF` | `F9 8A` | `01` | `01:8AF9` | `01:8AEB` | Mode 0 selects initialization. |
| `01:8AF1` | `29 8B` | `01` | `01:8B29` | `01:8AEB` | Mode 2 selects flight. |
| `01:8AF3` | `3A 8B` | `01` | `01:8B3A` | `01:8AEB` | Mode 4 selects reflection. |
| `01:8AF5` | `5A 8B` | `01` | `01:8B5A` | `01:8AEB` | Mode 6 selects lethal hit cleanup. |
| `01:8AF7` | `5A 8B` | `01` | `01:8B5A` | `01:8AEB` | Mode 8 selects nonlethal hit cleanup. |
| `01:8AFA` | `6B 8B` | `01` | `01:8B6B` | `01:8AF9` | Common positioning and facing setup. |
| `01:8B1B` | `36 D6 02` | encoded | `02:D636` | `01:8B1A` | Initial submission with no local visibility branch. |
| `01:8B25` | `67 B9 04` | encoded | `04:B967` | `01:8B24` | Initialize the dash shot sequence. |
| `01:8B2A` | `F8 D6 02` | encoded | `02:D6F8` | `01:8B29` | Subtract acceleration before movement. |
| `01:8B2E` | `36 D6 02` | encoded | `02:D636` | `01:8B2D` | Visibility check after movement. |
| `01:8B36` | `4A B9 04` | encoded | `04:B94A` | `01:8B35` | Advance the visible sequence. |
| `01:8B50` | `36 D6 02` | encoded | `02:D636` | `01:8B4F` | Submit reflection state without another integration. |
| `01:8B5D` | `57 D7 04` | encoded | `04:D757` | `01:8B5C` | Attempt one stationary impact from the saved coordinates. |
| `01:8B67` | `33 D9 02` | encoded | `02:D933` | `01:8B66` | Release the weapon after both decrements. |
| `04:A372` | `C4 D8 02` | encoded | `02:D8C4` | `04:A371` | First launcher requests a weapon slot. |
| `04:A37B` | `CA A4` | `04` | `04:A4CA` | `04:A37A` | First launcher tries the common builder. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Second launcher requests a weapon slot. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Second launcher uses the same builder. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Selection-dependent resource check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Visit nine player weapon slots in the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; First slot $10D8, distinct from the hostile projectile array at $1318.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30          ; Force M8/X8 before each header test.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Ignore an inactive slot.
80:DBAB   8   8   JSR $DBEF         ; Call the snapshot and dispatch routine.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A change in $1F25 can switch to the alternate scan tail.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance by $40 bytes.
80:DBB9  16   8   CMP #$1318        ; Stop at $1318 exclusive.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Alternate pass for the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00           ; Check the activation byte.
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; Positive headers skip controller execution.
80:DBCF   8   8   JSR $DBF9         ; Negative headers enter dispatch without making a new position snapshot.
80:DBD2   8   8   BRA $80:DBDC      ; Join the shared alternate tail.
```

### 80:DBD4

Resubmit eligible positive slots without running movement.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip if +$0E bit 7 is clear.
80:DBD8   8   8   JSL $02D636       ; Only refresh submission.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Return to the ordinary tail if $1F25 clears.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Use the same $40 stride.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Save the integer coordinates and jump through the weapon word table.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Snapshot integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Snapshot integer Y.
80:DBF9  16   8   SEP #$20          ; Select M8. The alternate path joins here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 before the controller runs.
80:DBFF   8   8   LDA $0A           ; Read the weapon ID.
80:DC01   8   8   ASL A             ; Double $06 to get byte displacement $0C.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Word $80:F7B4 selects the near bridge.
```

### 80:F812

Cross into the dash buster controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F812   8   8   JSL $018AE9       ; The operand explicitly names bank $01.
80:F816   8   8   RTS               ; Return to the slot scan after the far return.
```

### 01:8AE9

Dispatch by weapon lifecycle using byte registers.

```asm
; Source    M   X   Instruction       Interpretation
01:8AE9   8   8   LDX $01           ; D selects the current weapon record. The lifecycle is already a word-table offset.
01:8AEB   8   8   JSR ($8AEF,X)     ; Five entries at $01:8AEF. The last two alias a shared cleanup path.
01:8AEE   8   8   RTL               ; Return to the bank $80 bridge.
```

### 01:8AF9

Initialize a dash buster without moving it.

```asm
; Source    M   X   Instruction       Interpretation
01:8AF9   8   8   JSR $8B6B         ; The helper sets mode 2, supplies facing and attempts the gun lookup. Carry is ignored on return.
01:8AFC   8   8   INC $0A3B         ; Increment the dash count only when the shot first runs.
01:8AFF   8   8   REP #$20
01:8B01  16   8   LDA #$0600
01:8B04  16   8   BIT $10           ; M16 BIT at +$10 reads bit 6 of +$11 into V.
01:8B06  16   8   BVS $01:8B0B      ; Keep +$0600 for a right-facing shot.
01:8B08  16   8   LDA #$FA00        ; Otherwise use -$0600.
01:8B0B  16   8   STA $1A           ; Start immediately at six pixels per tick.
01:8B0D  16   8   STZ $1C           ; Initial vertical speed is zero.
01:8B0F  16   8   LDA #$B7FB
01:8B12  16   8   STA $20           ; DB $06 offset $B7FB describes centered half-extents 4 by 4.
01:8B14  16   8   SEP #$20
01:8B16   8   8   STZ $1F           ; Horizontal acceleration stays zero.
01:8B18   8   8   STZ $1E           ; Vertical acceleration is zero until reflection.
01:8B1A   8   8   JSL $02D636       ; Submit before setting the initial sequence. This call has no local removal check.
01:8B1E   8   8   LDA #$08
01:8B20   8   8   STA $16           ; Use group 8.
01:8B22   8   8   LDA #$04
01:8B24   8   8   JSL $04B967       ; Apply selector 4 and leave the first integration for mode 2.
01:8B28   8   8   RTS
```

### 01:8B29

Apply acceleration, integrate, then decide whether to keep the shot.

```asm
; Source    M   X   Instruction       Interpretation
01:8B29   8   8   JSL $02D6F8       ; $02:D6F8 subtracts the two acceleration bytes from the corresponding signed speeds before movement.
01:8B2D   8   8   JSL $02D636       ; The shared visibility service clears +$0E outside camera-relative X [-32,288) or Y [-32,256).
01:8B31   8   8   LDA $0E
01:8B33   8   8   BEQ $01:8B60      ; Zero jumps directly to the counter decrements, skipping the impact request.
01:8B35   8   8   JSL $04B94A       ; Only continuing flight advances the sequence.
01:8B39   8   8   RTS
```

### 01:8B3A

Handle reflection on a separate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8B3A   8   8   REP #$20
01:8B3C  16   8   LDA $1A
01:8B3E  16   8   EOR #$FFFF        ; Ones complement followed by increment negates the horizontal word.
01:8B41  16   8   INC A
01:8B42  16   8   STA $1A           ; Keep the magnitude, reverse the direction.
01:8B44  16   8   LDA #$0300
01:8B47  16   8   STA $1C           ; Native positive vertical speed $0300 goes upward.
01:8B49  16   8   SEP #$20
01:8B4B   8   8   LDA #$40
01:8B4D   8   8   STA $1E           ; Set downward acceleration to $40, or one quarter pixel per tick squared.
01:8B4F   8   8   JSL $02D636       ; Resubmit without integrating or checking for retirement here.
01:8B53   8   8   INC $30           ; Increment the contact inhibitor again after the receiver handler.
01:8B55   8   8   LDA #$02
01:8B57   8   8   STA $01           ; Return to flight. The first new vertical step uses $0300 - $0040 = $02C0.
01:8B59   8   8   RTS
```

### 01:8B5A

Merge lethal and surviving hit cleanup with the offscreen exit.

```asm
; Source    M   X   Instruction       Interpretation
01:8B5A   8   8   INC $30           ; Both contact modes increment the inhibitor before requesting a separate impact slot.
01:8B5C   8   8   JSL $04D757       ; $04:D757 requests effect $09 with argument 1, copies +$33 and +$35 and records the weapon address. Exhaustion skips the writes and returns.
01:8B60   8   8   DEC $0A0D         ; Every local exit decrements player +$35, even if the effect failed.
01:8B63   8   8   DEC $0A3B         ; Balance the dash count increment from initialization.
01:8B66   8   8   JSL $02D933       ; Release the weapon record in place.
01:8B6A   8   8   RTS
```

### 01:8B6B

Set the shared buster launch state for ID $06.

```asm
; Source    M   X   Instruction       Interpretation
01:8B6B   8   8   LDA #$02
01:8B6D   8   8   STA $01           ; Select flight for the following weapon dispatch.
01:8B6F   8   8   LDY #$04
01:8B71   8   8   LDA $0A
01:8B73   8   8   CMP #$01
01:8B75   8   8   BNE $01:8B79      ; ID $06 takes the default low bits $04 rather than the ID 1 override.
01:8B77   8   8   LDY #$06
01:8B79   8   8   STY $0000
01:8B7C   8   8   LDX $1FAE
01:8B7F   8   8   LDA $09E9
01:8B82   8   8   AND #$70          ; Inherit bits 4 through 6 from the player.
01:8B84   8   8   ORA $0000
01:8B87   8   8   STA $11           ; Store the combined attributes used by the speed and offset sign tests.
01:8B89   8   8   STZ $30           ; Permit receiver contact again on reuse.
01:8B8B   8   8   STZ $0004         ; Clear the suppress-Y byte in absolute scratch.
01:8B8E   8   8   LDX $0A
01:8B90   8   8   CPX #$01
01:8B92   8   8   BNE $01:8B97      ; ID $06 skips the special decrement for ID 1.
01:8B94   8   8   DEC $0004
01:8B97   8   8   BRA $01:8BA0      ; Tail-branch into the common origin lookup. Its RTS returns to $01:8AFC.
```

### 01:8BA0

Keep the slot base in X while using a zero direct page for lookup pointers.

```asm
; Source    M   X   Instruction       Interpretation
01:8BA0   8   8   PHD               ; Save the weapon D.
01:8BA1   8   8   REP #$30
01:8BA3  16  16   TDC
01:8BA4  16  16   TAX               ; Retain the full slot address in X.
01:8BA5  16  16   LDA #$0000
01:8BA8  16  16   TCD               ; Switch D to zero for scratch.
01:8BA9  16  16   LDA $0A8E
01:8BAC  16  16   AND #$00FF
01:8BAF  16  16   BEQ $01:8BC4      ; A clear low byte at $0A8E selects the default pair.
01:8BB1  16  16   LDA #$0039
01:8BB4  16  16   STA $12           ; Both scratch long pointers use bank $39.
01:8BB6  16  16   STA $16
01:8BB8  16  16   LDA #$9161
01:8BBB  16  16   STA $10           ; Alternate index table $39:9161.
01:8BBD  16  16   LDA #$91D9
01:8BC0  16  16   STA $14           ; Alternate signed displacement table $39:91D9.
01:8BC2  16  16   BRA $01:8BD5
```

### 01:8BC4

Build the default long pointers and look up the player state index.

```asm
; Source    M   X   Instruction       Interpretation
01:8BC4  16  16   LDA #$0039
01:8BC7  16  16   STA $12           ; Supply bank $39 for the first pointer.
01:8BC9  16  16   STA $16
01:8BCB  16  16   LDA #$9000
01:8BCE  16  16   STA $10           ; Use $39:9000 for the default index.
01:8BD0  16  16   LDA #$9064
01:8BD3  16  16   STA $14           ; Use $39:9064 for the signed pair.
01:8BD5  16  16   LDA $09EF
01:8BD8  16  16   AND #$007F        ; Use only seven bits of $09EF.
01:8BDB  16  16   TAY
01:8BDC  16  16   LDA [$10],Y       ; Read through the 24-bit scratch pointer and keep only the low byte.
01:8BDE  16  16   AND #$00FF
01:8BE1  16  16   TAY
01:8BE2  16  16   BNE $01:8BE7      ; A nonzero offset locates the Y byte of a consecutive Y,X pair.
01:8BE4  16  16   SEC               ; Zero returns carry set, leaving the slot coordinates untouched.
01:8BE5  16  16   BRA $01:8C20      ; Skip all writes on lookup failure.
```

### 01:8BE7

Apply signed Y and mirrored X while leaving both fractional bytes intact.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE7  16  16   LDA [$14],Y
01:8BE9  16  16   AND #$00FF
01:8BEC  16  16   BIT #$0080
01:8BEF  16  16   BEQ $01:8BF4
01:8BF1  16  16   ORA #$FF00        ; Sign-extend the first displacement.
01:8BF4  16  16   STA $02
01:8BF6  16  16   BIT $03           ; The high byte in this word test is scratch $04.
01:8BF8  16  16   BMI $01:8C01      ; ID $06 cleared that byte, so a valid pair writes both axes.
01:8BFA  16  16   CLC
01:8BFB  16  16   ADC $09E0
01:8BFE  16  16   STA $0008,X       ; Write integer Y at slot +$08.
01:8C01  16  16   INY
01:8C02  16  16   LDA [$14],Y       ; Read the next byte for X.
01:8C04  16  16   AND #$00FF
01:8C07  16  16   BIT #$0080
01:8C0A  16  16   BEQ $01:8C0F
01:8C0C  16  16   ORA #$FF00
01:8C0F  16  16   BIT $0010,X       ; Test the facing bit in the slot via indexed word BIT.
01:8C12  16  16   BVC $01:8C18      ; Only a set facing bit negates the displacement.
01:8C14  16  16   EOR #$FFFF
01:8C17  16  16   INC A
01:8C18  16  16   CLC
01:8C19  16  16   ADC $09DD
01:8C1C  16  16   STA $0005,X       ; Write integer X at slot +$05.
01:8C1F  16  16   CLC               ; Signal successful lookup by clearing carry.
01:8C20  16  16   SEP #$30          ; The failure path also rejoins here. Restore M8/X8 without changing carry.
01:8C22   8   8   PLD               ; Restore D to the weapon.
01:8C23   8   8   RTS
```

### 04:A371

Ask for a player weapon record in the first launch path.

```asm
; Source    M   X   Instruction       Interpretation
04:A371   8   8   JSL $02D8C4       ; Both returns leave byte A and 16-bit indexes.
```

### 04:A375

Exit if no record is available.

```asm
; Source    M   X   Instruction       Interpretation
04:A375   8  16   BEQ $04:A37A      ; Z set indicates an available slot in X.
04:A377   8  16   JMP $A402         ; No build or count increment on failure.
```

### 04:A37A

Check the common candidate builder.

```asm
; Source    M   X   Instruction       Interpretation
04:A37A   8  16   JSR $A4CA         ; Y retains the slot address while constructing the candidate.
04:A37D   8  16   BNE $04:A382      ; The ordinary accepted return gets Z from TYX. This is a flag check, not a comparison of A to zero.
04:A37F   8  16   JMP $A402         ; Abort through request cleanup when Z is set.
```

### 04:A382

Activate only after the additional player-side gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A382   8  16   INC A
04:A383   8  16   STA $1F1E         ; Store the accepted ID plus one. ID $06 becomes 7.
04:A386   8  16   JSR $B829         ; The helper saves and recovers X across selection.
04:A389   8  16   BIT $87
04:A38B   8  16   BVC $04:A397      ; Bit 6 controls a separate command request.
04:A38D   8  16   LDA #$40
04:A38F   8  16   TRB $87
04:A391   8  16   LDA #$03
04:A393   8  16   JSL $01802B
04:A397   8  16   LDA $3D
04:A399   8  16   BNE $04:A402      ; A nonzero +$3D bypasses activation.
04:A39B   8  16   INC $35           ; Increment the overall shot count at player +$35.
04:A39D   8  16   INC $0000,X       ; Activate the selected record. The dash count is incremented later by the controller.
04:A3A0   8  16   STZ $0018,X
04:A3A3   8  16   LDA $59
04:A3A5   8  16   BEQ $04:A3AC      ; A zero request retains the cleared +$18.
04:A3A7   8  16   LDA $A9
04:A3A9   8  16   STA $0018,X
04:A3AC   8  16   LDY #$0000
04:A3AF   8  16   LDA $33
04:A3B1   8  16   BNE $04:A3B5      ; Only the ordinary selection copies the low byte from +$B6.
04:A3B3   8  16   LDY $B6
04:A3B5   8  16   TYA
04:A3B6   8  16   STA $000B,X       ; Write the slot parameter.
```

### 04:A402

End the first request.

```asm
; Source    M   X   Instruction       Interpretation
04:A402   8  16   SEP #$10          ; Restore X8.
04:A404   8   8   STZ $59           ; Consume the request even on the early exit.
04:A406   8   8   RTS
```

### 04:A44A

Find a free weapon slot in the second launcher.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Same word-header scan, returning M8/X16.
```

### 04:A44E

Confirm the second path to the same builder and activation pair.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Skip the request on exhaustion.
04:A450   8  16   JSR $A4CA         ; Call the common builder.
04:A453   8  16   BEQ $04:A4C5      ; Test its Z result before proceeding.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Retain the biased ID.
04:A459   8  16   JSR $B829
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470      ; Skip an optional control request.
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470      ; Selection $12 also skips it.
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; Check +$3D before either activation write.
04:A474   8  16   INC $35           ; Increment the overall shot count.
04:A476   8  16   INC $0000,X       ; Activate the weapon header.
```

### 04:A4C5

Consume the second request.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Restore X8 on the common exit.
04:A4C7   8   8   STZ $59           ; Clear player +$59.
04:A4C9   8   8   RTS
```

### 04:A4CA

Distinguish ordinary buster requests from special-weapon gating.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Request 0 goes straight to the builder.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; Request 1 does too.
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7      ; Ordinary selection 0 bypasses the later special-weapon checks.
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0      ; Selection 4 rejects this remaining request class.
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0      ; Selection $10 also rejects it.
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3      ; Selection 6 checks +$3C.
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3      ; Selection $12 takes the same gate.
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; Reject other gated requests with shots already active.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Proceed only if both additional flags are clear.
04:A4F0   8  16   LDA #$00          ; Explicit failure sets Z.
04:A4F2   8  16   RTS
```

### 04:A4F3

Finish the gate for selections 6 and $12.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0      ; Reject nonzero player +$3C, otherwise fall through.
```

### 04:A4F7

Identify the dash buster substitution before special-weapon overrides.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F7   8  16   TXY               ; Save the 16-bit free slot address in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006         ; Use four bytes per player +$B6 group.
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A             ; Divide the request by two for the within-group index.
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; Load the candidate from DB $06 at $B336 plus the index.
04:A50A   8  16   STA $000A,Y       ; Write the tentative weapon ID.
04:A50D   8  16   BNE $04:A51C      ; Only a zero candidate can be promoted here.
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C      ; A clear player +$55 skips the dash variant.
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C      ; A nonzero player +$63 means an initialized dash shot is already counted.
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y       ; Replace the candidate with ID $06 at the selected slot.
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y       ; Set the priority selector to zero.
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; Ordinary selection keeps the candidate and skips the debit and override path.
```

### 04:A525

Distinguish provisional ID $06 from a committed selection.

```asm
; Source    M   X   Instruction       Interpretation
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; The input bit bypasses the debit call.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; The debit helper can update the secondary index at $0004.
04:A532   8  16   BCS $04:A553      ; Carry exits ahead of the successful TYX path.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Selection $12 also keeps its candidate.
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; Other selections can load a replacement from $06:B38B.
04:A545   8  16   BMI $04:A553      ; A negative replacement bypasses the store.
04:A547   8  16   STA $000A,Y       ; This write supersedes the dash candidate if reached.
```

### 04:A54A

Return the selected ID and recover the slot address.

```asm
; Source    M   X   Instruction       Interpretation
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y       ; Load the accepted byte into A.
04:A552   8  16   TYX               ; Restore X to the nonzero slot address. TYX supplies Z on this path.
04:A553   8  16   SEP #$20          ; SEP touches only M.
04:A555   8  16   RTS
```

### 04:A6EA

Confirm that the movement flag can clear independently of the shot count.

```asm
; Source    M   X   Instruction       Interpretation
04:A6EA   8   8   SEP #$30
04:A6EC   8   8   STZ $55           ; Clear +$55 without decrementing +$63.
04:A6EE   8   8   STZ $2F
04:A6F0   8   8   STZ $02           ; Reset the action pair.
04:A6F2   8   8   STZ $03
04:A6F4   8   8   RTS
```

### 04:8AD3

Verify one source of the player dash flag.

```asm
; Source    M   X   Instruction       Interpretation
04:8AD3   8   8   LDA #$40
04:8AD5   8   8   STA $55           ; The air dash path sets +$55 to $40.
```

### 04:8C1C

Verify the vertical dash source.

```asm
; Source    M   X   Instruction       Interpretation
04:8C1C   8   8   LDA #$40
04:8C1E   8   8   STA $55           ; This path also sets +$55 to $40.
```

### 02:D8C4

Search the nine weapon headers by word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30
02:D8C6  16  16   LDX #$10D8        ; Start at $10D8.
02:D8C9  16  16   LDA $0000,X       ; Require both the activation and lifecycle bytes to be zero.
02:D8CC  16  16   BEQ $02:D8C1      ; Free slot returns through the shared Z-set exit.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Each candidate is $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; The next array begins at $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Report exhaustion with A = 1 and Z clear.
02:D8DD   8  16   RTL
```

### 02:D8C1

Return a free weapon address in X16.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together. The allocator does not clear payload or fractions.
02:D8C3   8  16   RTL
```

### 02:D6F8

Verify acceleration order for this controller.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Preserve the caller status for the shared integrator tail.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Use only the unsigned low byte of +$1E.
02:D701  16   8   SBC $1C           ; Subtract old VY from the acceleration byte, then negate.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; New native VY is old VY minus +$1E.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; The horizontal term is byte +$1F, zero in this controller.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store the new horizontal speed before movement.
02:D717  16   8   BRA $02:D78F      ; Join the integrator with 16-bit A and the original P saved.
```

### 02:D78F

Integrate the new velocities in three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add VX at the fractional byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate signed carry into the high byte of X.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the already adjusted native VY.
02:D7AB  16   8   STA $07           ; Store the low two bytes of Y.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Extend the signed subtraction through the high byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore P for the original caller.
```

### 02:D7C1

Return from the movement path.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The dash controller resumes with M8/X8.
```

### 02:D933

Release the weapon while leaving velocity and fractional payload intact.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the header and lifecycle.
02:D937  16   8   STZ $02           ; Clear action and substep.
02:D939  16   8   STZ $0E           ; Clear submission state.
02:D93B  16   8   STZ $2C           ; Also clear the contact word at +$2C.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 04:CB8B

Show why a reflected shot cannot immediately damage another receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip inactive slots.
04:CB90   8  16   LDA $0030,X       ; Read the weapon inhibitor through the 16-bit slot address.
04:CB93   8  16   BNE $04:CBB3      ; Nonzero skips the record ahead of the ID check.
04:CB95   8  16   LDA $000A,X
```

### 04:CF38

Observe the ordinary receiver damage branch for a surviving target.

```asm
; Source    M   X   Instruction       Interpretation
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F          ; Use the low seven HP bits.
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the damage selected by the receiver path.
04:CF40   8  16   BMI $04:CF5C      ; A negative result takes the lethal branch.
04:CF42   8  16   BEQ $04:CF5C      ; Exactly zero also takes it.
04:CF44   8  16   STA $27
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; A surviving receiver writes weapon mode 8.
04:CF51   8  16   STZ $0002,X
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Disable further contacts before next weapon dispatch.
04:CF5A   8  16   BRA $04:CF6A
```

### 04:CF5C

Observe the companion lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Clear the receiver HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Write weapon mode 6. It aliases mode 8 in the dash controller.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004
04:CF68   8  16   BRA $04:CF9F
```

### 04:CFEF

Record a reflection response on the selected weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Write mode 4. Reversal waits for the next weapon update.
04:CFF4   8  16   STZ $0002,X
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; The exception applies to ID $12, so $06 continues.
04:CFFE   8  16   INC $0030,X       ; Increment the inhibitor here, before the separate increment in the reflected controller.
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000       ; Issue a reflection control request.
04:D007   8  16   STZ $0004
04:D00A   8  16   INC $0005         ; Increment the secondary result byte.
04:D00D   8  16   RTS
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-service-04d757.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `tools/parity/extract_x3_buster.py`
- `XSharp/Engine/Players/X3BusterControl.cs`
- `XSharp/Engine/Entities/Weapons/NativeX3Buster.cs`
- `XSharp.Tests/X3BusterControlTests.cs`
- `XSharp.Tests/X3BusterSlotTests.cs`

## Open questions

- No live input, emulator, test run or rendering evidence was added. The first reflected movement from (200,100) to (194,97.25) is an arithmetic check matching the existing DashLemonReflectionAppliesNativeQuarterPixelGravityBeforeMovement test.
- A zero gun index returns carry set with both integer origins unchanged. Initialization continues anyway. NativeX3Buster can keep a supplied origin or use a motion-specific origin, so reused-slot behavior when neither lookup succeeds needs a direct comparison.
- The shot builder tests the initialized-shot counter, not every reserved header. A second request before the first initialization, outside resets and the alternate scan schedule could affect the admission window. Such interleaving has not been established.
- Contact routing depends on the receiver response and weapon column. The listed handlers establish the mode writes for applicable responses. The permitted responses of every enemy and all external shot cleanup paths have not been enumerated.
