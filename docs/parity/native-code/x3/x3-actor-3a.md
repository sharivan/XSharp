# X3 — Ride Armor contact clears four foreground columns

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Across 15 physical streams the only type-three ID $3A row is stage 05 index 143 at $3C:E484, subtype zero at (3280,1488). It also appears as original_object in the Catfish package. Standing contact from the vehicle starts the sequence. On active visits one and seventeen after contact, columns X=3272 and 3288 then 3256 and 3304 receive patch zero at Y=1480 and 1496. The package's default foreground scene 82 maps all eight cells to collision $3B. The two-word vertical replacement writes map zero, whose package collision is zero. Effects use a different vertical origin. The next outer dispatch releases the slot without rearming its source marker.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page, 64-byte slot | +$01 | 1 | Outer state as an even byte displacement from zero to ten. Normal order is zero, two, four. | `01:CCC4`, `01:CCE4`, `01:CD59`, `02:D92A` |
| Enemy direct page, 64-byte slot | +$02 | 1 | Nested state. Zero tests the vehicle once per visit. Two runs without another contact check. | `01:CCE6`, `01:CD0E`, `01:CD33` |
| Enemy direct page, 64-byte slot | +$05 | 2 | Integer actor X. The map origin changes only the low byte, whereas effects add a sign-extended word. | `01:CD61`, `01:CD66`, `02:DEE7` |
| Enemy direct page, 64-byte slot | +$08 | 2 | Integer actor Y. The two patch samples use Y minus eight and Y plus eight. Effects use Y and Y plus sixteen. | `01:CD6E`, `01:CD71`, `02:DEFD` |
| Enemy direct page, 64-byte slot | +$0A | 1 | Enemy ID $3A. The regular dispatch ignores subtype. Neither local state checks +$0B. | `80:DD20` |
| Enemy direct page, 64-byte slot | +$12 | 1 | Submission offset $0C. The shared in-window dispatch uses $02:D66C + $0C, which points to the immediate return at $02:D68E. | `01:CCDC`, `01:CD0A` |
| Enemy direct page, 64-byte slot | +$20 | 2 | Pointer $C616 to the centered contact descriptor. The first five bytes are signed X and Y offsets zero, radii 32 and 18, and trailing zero. | `01:CCED`, `01:CD21` |
| Enemy direct page, 64-byte slot | +$2C | 1 | Set to $80 before each contact attempt. Bit zero signals the standing response. The word TSB sets only that bit. | `01:CD1F`, `01:CD25`, `04:C021` |
| Enemy direct page, 64-byte slot | +$30 | 1 | One at initialization. Decremented only on the alternate state-six route here. | `01:CCE0`, `01:CCF6` |
| Enemy direct page, 64-byte slot | +$33 | 1 | High bit bypasses the state-six countdown. | `01:CCF2`, `01:CCF4` |
| Enemy direct page, 64-byte slot | +$34 | 1 | Countdown starts at 32. Emission tests precede decrement. The second pair at 16 exits without decrementing. | `01:CD2F`, `01:CD36`, `01:CD3A`, `01:CD54` |
| Enemy direct page, 64-byte slot | +$35 | 1 | Unscaled X-offset cursor. Pairs consume indices 0 and 1, then 2 and 3. Reaching four prevents a fifth read on the normal path. | `01:CD2B`, `01:CD44`, `01:CD4C`, `01:CD50`, `01:CD5C`, `01:CD83` |
| Data bank $06 | $C620 | 4 | Four displacement bytes in use order, -8, +8, -24, +24 when interpreted as signed. The map routine adds the raw byte to X low only. | `01:CD66`, `01:CD89`, `01:CD93` |
| Low WRAM | $0CC8 | 1 | Vehicle record active byte. A zero value rejects contact. | `04:BF77`, `04:BF85` |
| Low WRAM | $0CEF | 1 | Vehicle +$27. Require at least one of the low seven bits. | `04:BF7E`, `04:BF81` |
| Low WRAM | $0CE8 | 2 | Vehicle +$20. Its contact pointer temporarily advances by five and is restored before return. | `04:BF8A`, `04:BF91`, `04:BFA9` |
| Low WRAM | $0006 | 2 | Unsigned vertical penetration count including touching as one. An accepted contact must give less than eight to enter vertical response. | `04:CD53`, `04:BFE0` |
| Low WRAM | $0002 | 2 | Signed contact response word in the overlap pass. The packed effect helper later reuses this address for effect Y. | `04:CD5D`, `04:C019`, `02:DEFF` |
| Low WRAM | $002C | 4 | Two integer origin words for the foreground command, independent of the actor's +$2C status byte. | `01:CD6B`, `01:CD74` |
| Bank $05 stage directory | $E743 | 2 | Stage five contributes $004C relative to $E739. Selector zero therefore reads the pointer at $E785. | `02:C42F`, `02:C433` |
| Bank $05 map command | $EB83 | 13 | Foreground flag one, run $85, two zero origin displacements, relative data offset nine, next-run terminator zero and two zero map words. Low seven bits of $85 give five, which shifts to length two with the vertical bit set. | `02:C433`, `02:C447`, `02:C473`, `02:C47A`, `02:C4C2` |
| Bank $7E foreground | $2800 + X | 2 | One replacement word per addressed 16-pixel map cell. Each invocation visits two successive Y cells. Each store precedes its own display check. | `02:C4C4`, `02:C4C8`, `02:C4D6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAA3` | `29 FC` | `80` | `80:FC29` | `80:DD24` | ID $3A uses the word at index $74 of the $80:FA2F dispatch table. |
| `80:FC2A` | `C4 CC 01` | encoded | `01:CCC4` | `80:FC29` | Long call operand for the sole assigned bridge. |
| `01:CCCA` | `D6 CC` | `01` | `01:CCD6` | `01:CCC6` | Outer offset $00. Initialize. |
| `01:CCCC` | `0A CD` | `01` | `01:CD0A` | `01:CCC6` | Outer offset $02. Test contact or run the current pair. |
| `01:CCCE` | `18 CD` | `01` | `01:CD18` | `01:CCC6` | Outer offset $04. Release without rearming. |
| `01:CCD0` | `F2 CC` | `01` | `01:CCF2` | `01:CCC6` | Outer offset $06. Timed alternate response. |
| `01:CCD2` | `FF CC` | `01` | `01:CCFF` | `01:CCC6` | Outer offset $08. Resume active processing. |
| `01:CCD4` | `05 CD` | `01` | `01:CD05` | `01:CCC6` | Outer offset $0A. Delegate to the shared interaction helper. |
| `01:CD14` | `1D CD` | `01` | `01:CD1D` | `01:CD10` | Inner zero waits for vehicle contact. |
| `01:CD16` | `36 CD` | `01` | `01:CD36` | `01:CD10` | Inner two consumes the countdown and applies both pairs. |
| `01:CCEB` | `16 C6` | `06` | `06:C616` | `01:CCEA` | Immediate low word of the actor descriptor, used with DB=$06. |
| `05:E785` | `83 EB` | `05` | `05:EB83` | `02:C433` | Stage five, selector zero. The root holds a relative first level and an absolute bank-$05 second level. |
| `01:CCD7` | `5C E1 02` | encoded | `02:E15C` | `01:CCD6` | Common five-byte row initialization. |
| `01:CCFB` | `3F DB 02` | encoded | `02:DB3F` | `01:CCFA` | Outer state six response. |
| `01:CD06` | `F6 DD 02` | encoded | `02:DDF6` | `01:CD05` | Alternate interaction. |
| `01:CD0B` | `36 D6 02` | encoded | `02:D636` | `01:CD0A` | Visibility and submission. |
| `01:CD19` | `28 D9 02` | encoded | `02:D928` | `01:CD18` | Direct release. |
| `01:CD22` | `72 BF 04` | encoded | `04:BF72` | `01:CD21` | Vehicle overlap pass. |
| `01:CD3F` | `83 CD` | `01` | `01:CD83` | `01:CD3E` | First effect pair. |
| `01:CD42` | `5C CD` | `01` | `01:CD5C` | `01:CD41` | First column. |
| `01:CD47` | `83 CD` | `01` | `01:CD83` | `01:CD46` | Second effect pair. |
| `01:CD4A` | `5C CD` | `01` | `01:CD5C` | `01:CD49` | Second column. |
| `01:CD7F` | `11 C4 02` | encoded | `02:C411` | `01:CD7E` | Stage-specific map command. |
| `01:CD8D` | `D5 DE 02` | encoded | `02:DED5` | `01:CD8C` | Effect with zero Y displacement. |
| `01:CD97` | `D5 DE 02` | encoded | `02:DED5` | `01:CD96` | Effect with +16 Y displacement. |
| `04:BF97` | `5C CC 04` | encoded | `04:CC5C` | `04:BF96` | Overlap using the alternate vehicle descriptor. |
| `04:BF9D` | `CF BF 04` | encoded | `04:BFCF` | `04:BF9C` | Separation and standing-bit output. |
| `02:DF09` | `AE D6 04` | encoded | `04:D6AE` | `02:DF08` | Attempt effect allocation. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Find a free 32-byte effect slot. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Post-write display check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Regular enemy directory lookup in the inventory's bank-$80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; The regular pass already selected byte indexes. Narrow A after the coordinate snapshot.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the submission flag.
80:DD20   8   8   LDA $0A           ; Read the actor ID, excluding subtype.
80:DD22   8   8   ASL A             ; Double $3A to a byte displacement of $74.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Jump through the program-bank word at $FA2F + $74.
```

### 80:FC29

Enemy ID $3A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC29   8   8   JSL $01CCC4       ; Long call to the bank-$01 controller.
80:FC2D   8   8   RTS               ; Return to the enemy loop after the long return.
```

### 01:CCC4

Six outer handlers share the long return.

```asm
; Source    M   X   Instruction       Interpretation
01:CCC4   8   8   LDX $01           ; Read the outer state as an even offset.
01:CCC6   8   8   JSR ($CCCA,X)     ; Select a bank-$01 word from $CCCA. No local bounds check.
01:CCC9   8   8   RTL               ; Return to the bridge.
```

### 01:CCD6

Initialize a stationary, non-drawing contact controller.

```asm
; Source    M   X   Instruction       Interpretation
01:CCD6   8   8   JSL $02E15C       ; The common initializer clears motion and reads ID-minus-one row $06:E3AB. It returns with byte A and indexes.
01:CCDA   8   8   LDA #$0C
01:CCDC   8   8   STA $12           ; Set the submission selector to $0C. The corresponding $02:D678 word leads directly to RTL.
01:CCDE   8   8   LDA #$01
01:CCE0   8   8   STA $30           ; Set +$30 to one.
01:CCE2   8   8   LDA #$02
01:CCE4   8   8   STA $01           ; Select the normal pass for the next dispatch.
01:CCE6   8   8   STZ $02           ; Start in the contact test.
01:CCE8   8   8   REP #$20          ; Use a word accumulator for the descriptor offset.
01:CCEA  16   8   LDA #$C616
01:CCED  16   8   STA $20           ; Store $C616 under the normal DB=$06 convention.
01:CCEF  16   8   SEP #$20          ; Return to byte A. Initialization performs no contact test.
01:CCF1   8   8   RTS
```

### 01:CCF2

Alternate outer state six.

```asm
; Source    M   X   Instruction       Interpretation
01:CCF2   8   8   LDA $33
01:CCF4   8   8   BMI $01:CCFA      ; The high bit of +$33 forces the shared service immediately.
01:CCF6   8   8   DEC $30           ; Otherwise predecrement +$30.
01:CCF8   8   8   BNE $01:CD0A      ; A nonzero remainder executes the normal pass on this visit.
01:CCFA   8   8   JSL $02DB3F       ; The high-bit or expiry path invokes the common response service.
01:CCFE   8   8   RTS
```

### 01:CCFF

Outer state eight resumes normal processing.

```asm
; Source    M   X   Instruction       Interpretation
01:CCFF   8   8   LDA #$02
01:CD01   8   8   STA $01           ; Restore state two.
01:CD03   8   8   BRA $01:CD0A      ; Run it immediately without reinitializing the timer.
```

### 01:CD05

Outer displacement $0A.

```asm
; Source    M   X   Instruction       Interpretation
01:CD05   8   8   JSL $02DDF6       ; Delegate to the common interaction service. No local transition follows.
01:CD09   8   8   RTS
```

### 01:CD0A

Active pass runs its inner handler even when the submission check returns offscreen.

```asm
; Source    M   X   Instruction       Interpretation
01:CD0A   8   8   JSL $02D636       ; The submission service updates +$0E. This controller never branches on it here.
01:CD0E   8   8   LDX $02           ; Read inner displacement zero or two.
01:CD10   8   8   JSR ($CD14,X)     ; Call the vehicle test or the two-wave sequence.
01:CD13   8   8   RTS
```

### 01:CD18

Outer state four releases without rearming the marker.

```asm
; Source    M   X   Instruction       Interpretation
01:CD18   8   8   JSL $02D928       ; Enter $02:D928 directly, skipping the marker clear at $02:D917.
01:CD1C   8   8   RTS
```

### 01:CD1D

Start only on the standing-contact bit returned by the vehicle pass.

```asm
; Source    M   X   Instruction       Interpretation
01:CD1D   8   8   LDA #$80
01:CD1F   8   8   STA $2C           ; Replace +$2C with $80 each attempt, clearing last visit's low bits.
01:CD21   8   8   JSL $04BF72       ; Test the occupied vehicle record, temporarily using its second descriptor.
01:CD25   8   8   LDA $2C
01:CD27   8   8   AND #$01          ; Keep the bit set at $04:C021 by the upper contact response.
01:CD29   8   8   BEQ $01:CD35      ; Neither side separation nor an underside hit starts the countdown.
01:CD2B   8   8   STZ $35           ; Reset the four-entry offset cursor.
01:CD2D   8   8   LDA #$20
01:CD2F   8   8   STA $34           ; Prime 32. Do not decrement on this contact visit.
01:CD31   8   8   LDA #$02
01:CD33   8   8   STA $02           ; Use the wave handler next. It does not retest the vehicle.
01:CD35   8   8   RTS
```

### 01:CD36

Four columns in two pairs, sixteen active visits apart.

```asm
; Source    M   X   Instruction       Interpretation
01:CD36   8   8   LDA $34
01:CD38   8   8   BEQ $01:CD57      ; Zero selects the release request immediately.
01:CD3A   8   8   AND #$0F          ; On the initialized path counts 32 and 16 have their low nibble clear.
01:CD3C   8   8   BNE $01:CD54      ; Otherwise just decrement.
01:CD3E   8   8   JSR $CD83         ; Request two effects for the current column.
01:CD41   8   8   JSR $CD5C         ; Apply its two-cell foreground change, regardless of effect allocation.
01:CD44   8   8   INC $35           ; Advance to the second column.
01:CD46   8   8   JSR $CD83         ; Request the second pair of effects.
01:CD49   8   8   JSR $CD5C         ; Apply the second column change.
01:CD4C   8   8   INC $35           ; Advance again. The two waves leave indices two and four.
01:CD4E   8   8   LDA $35
01:CD50   8   8   CMP #$04
01:CD52   8   8   BEQ $01:CD57      ; After the second wave schedule release before decrementing. The counter still reads 16.
01:CD54   8   8   DEC $34           ; First wave leaves 31. Visits two through sixteen bring it to 16.
01:CD56   8   8   RTS
```

### 01:CD57

Queue termination rather than clearing the slot inside the inner handler.

```asm
; Source    M   X   Instruction       Interpretation
01:CD57   8   8   LDA #$04
01:CD59   8   8   STA $01           ; Set outer state four. Release runs at the next outer dispatch.
01:CD5B   8   8   RTS
```

### 01:CD5C

Compute the patch origin with an eight-bit horizontal addition and a word vertical subtraction.

```asm
; Source    M   X   Instruction       Interpretation
01:CD5C   8   8   LDA $35
01:CD5E   8   8   TAY               ; Y indexes one byte per column.
01:CD5F   8   8   REP #$21
01:CD61  16   8   LDA $05           ; Load full integer X, including the high byte retained while A narrows.
01:CD63  16   8   SEP #$20
01:CD65   8   8   CLC
01:CD66   8   8   ADC $C620,Y       ; Add only to the low byte. No carry or borrow propagates to the high byte.
01:CD69   8   8   REP #$20
01:CD6B  16   8   STA $002C         ; Store the recombined X word. At X=3280 none of the four additions crosses a 256-pixel page.
01:CD6E  16   8   LDA $08
01:CD70  16   8   SEC
01:CD71  16   8   SBC #$0008        ; Subtract eight from the integer Y word.
01:CD74  16   8   STA $002E         ; The placed patch origin has Y=1480.
01:CD77  16   8   AND #$00FF        ; Clear the accumulator high byte before selecting the patch.
01:CD7A  16   8   SEP #$20
01:CD7C   8   8   LDA #$00          ; Use selector zero on every call.
01:CD7E   8   8   JSL $02C411       ; Stage five resolves selector zero to $05:EB83. The reader saves and restores DB, D and status.
01:CD82   8   8   RTS
```

### 01:CD83

Two packed signed effect coordinates for each column.

```asm
; Source    M   X   Instruction       Interpretation
01:CD83   8   8   LDA $35
01:CD85   8   8   TAY               ; Read the same one-byte cursor as the map change.
01:CD86   8   8   LDA #$00
01:CD88   8   8   XBA               ; Place zero in the hidden high byte for the first Y offset.
01:CD89   8   8   LDA $C620,Y       ; Load the horizontal offset without changing the high byte.
01:CD8C   8   8   JSL $02DED5       ; Request an effect at actor Y. The helper preserves this byte-sized Y index.
01:CD90   8   8   LDA #$10
01:CD92   8   8   XBA               ; Park 16 in the hidden high byte.
01:CD93   8   8   LDA $C620,Y       ; Read the same X displacement again.
01:CD96   8   8   JSL $02DED5       ; Request another effect 16 pixels lower. Allocation failure does not divert subsequent map processing.
01:CD9A   8   8   RTS
```

### 04:BF72

Vehicle-specific contact gate and temporary descriptor switch.

```asm
; Source    M   X   Instruction       Interpretation
04:BF72   8   8   PHP               ; Preserve the caller's status.
04:BF73   8   8   SEP #$20
04:BF75   8   8   REP #$10          ; Index the vehicle with a word register.
04:BF77   8  16   LDA $0CC8
04:BF7A   8  16   AND #$FF
04:BF7C   8  16   BEQ $04:BFAC      ; A zero active byte skips collision.
04:BF7E   8  16   LDA $0CEF
04:BF81   8  16   AND #$7F
04:BF83   8  16   BEQ $04:BFAC      ; Require a nonzero low seven bits at vehicle +$27.
04:BF85   8  16   LDX #$0CC8        ; Select the vehicle at $0CC8.
04:BF88   8  16   REP #$20
04:BF8A  16  16   LDA $0CE8
04:BF8D  16  16   CLC
04:BF8E  16  16   ADC #$0005        ; Advance its descriptor pointer by one five-byte record.
04:BF91  16  16   STA $0CE8         ; Use the alternate record only for this pass.
04:BF94  16  16   SEP #$20
04:BF96   8  16   JSL $04CC5C       ; The overlap routine returns carry set on contact and restores X.
04:BF9A   8  16   BCC $04:BFA0      ; No overlap skips the response but still restores the pointer.
04:BF9C   8  16   JSL $04BFCF       ; Run the common separation logic with X naming the vehicle.
04:BFA0   8  16   REP #$20
04:BFA2  16  16   LDA $0CE8
04:BFA5  16  16   SEC
04:BFA6  16  16   SBC #$0005        ; Undo the five-byte displacement.
04:BFA9  16  16   STA $0CE8         ; Restore the descriptor pointer.
```

### 04:BFAC

Restore the saved status on all vehicle paths.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAC  16  16   PLP               ; The normal path arrives with word A. An inactive vehicle can arrive with byte A. PLP restores the original byte widths in either case.
```

### 04:BFAD

Return to the trigger with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAD   8   8   RTL               ; The trigger reads +$2C, independent of the recovered condition flags.
```

### 04:BFE0

Only shallow vertical penetration can produce the tested bit.

```asm
; Source    M   X   Instruction       Interpretation
04:BFE0  16  16   LDA $0006         ; Read the vertical overlap count computed in $04:CD53.
04:BFE3  16  16   CMP #$0008        ; Use an unsigned word comparison.
04:BFE6  16  16   BCC $04:C016      ; Counts below eight choose the vertical response. The other branch moves the vehicle sideways.
```

### 04:C016

A negative signed vertical response distinguishes the vehicle standing above the trigger.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002         ; Use the sign of the corrected vertical overlap word.
04:C01C  16  16   BPL $04:C046      ; The nonnegative path bypasses the actor's bit-zero setter.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set bit zero of actor +$2C using a word TSB. The adjacent byte is preserved.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8
04:C029  16  16   BNE $04:C031      ; The vehicle base is $0CC8, so the player-only resets are skipped.
```

### 04:CD3A

Form the signed vertical overlap used by the response.

```asm
; Source    M   X   Instruction       Interpretation
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E           ; Add the actor integer Y to its descriptor offset.
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06           ; Subtract vehicle integer Y.
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; Subtract the adjusted vehicle descriptor offset.
04:CD43  16  16   BPL $04:CD4B      ; Nonnegative difference keeps a zero sign word.
04:CD45  16  16   DEC $10           ; Negative difference changes the sign scratch from zero to $FFFF.
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06           ; Store absolute center separation.
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Subtract that separation from the sum of radii. Carry remains the overlap result.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06           ; Save penetration plus one. Valid touching edges therefore give one.
04:CD55  16  16   BIT $0F           ; Word BIT at $0F sees the sign scratch in $10.
04:CD57  16  16   BMI $04:CD5D      ; A negative actor-minus-vehicle center difference leaves the overlap positive.
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02           ; For an upper vehicle contact the overlap word is negative, giving the standing branch.
```

### 02:DED5

The packed offsets for effects are sign-extended separately.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5   8   8   PHP               ; Preserve byte-mode status.
02:DED6   8   8   REP #$20
02:DED8  16   8   STA $0004         ; Save the packed word assembled through XBA.
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6      ; Skip sign extension for offsets $00 through $7F.
02:DEE3  16   8   ORA #$FF00        ; Supply the high byte for negative X.
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05           ; Unlike patch X, this addition uses a full word.
02:DEE9  16   8   STA $0000         ; Store the effect's world X.
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB      ; The two Y values here are zero and sixteen, both nonnegative.
02:DEF8  16   8   ORA #$FF00
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08           ; Add the Y offset as a word.
02:DEFF  16   8   STA $0002         ; Store world Y.
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004         ; Prepare a packed request for the effect allocator.
02:DF08  16   8   JSL $04D6AE       ; The allocator accepts the coordinates in scratch and returns even on a full pool.
```

### 04:D6AE

An available short-lived effect slot receives integer coordinates without an owner link.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE  16   8   PHP               ; Save word A and byte index status.
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Search $20-byte slots in [$1818,$1D18).
04:D6B7   8  16   BNE $04:D6DE      ; A failed search jumps directly to the saved-status restore.
04:D6B9   8  16   INC $0000,X       ; Activate the slot.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Use effect ID two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Copy request byte zero.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Copy request byte one as subtype.
04:D6CD   8  16   STZ $0018,X       ; Clear +$18.
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Write the integer X word.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Write the integer Y word.
```

### 04:D6DE

Restore the request caller.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DE  16  16   PLP               ; Success reaches PLP in word mode. Failure can arrive with byte A. The saved status is the same.
```

### 04:D6DF

Long return to the packed-offset helper.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF  16   8   RTL               ; The caller receives word A and byte indexes.
```

### 02:C411

Resolve foreground selector zero for the placed stage.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save caller status and normalize the selector to a zero-extended byte.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; The byte selector doubles to a word displacement.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Set DB to $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero, retaining the prepared origin at $2C and $2E.
02:C424   8   8   REP #$31          ; Select 16-bit A and indexes and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double the stage number. Stage five gives offset ten and a clear carry.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the relative table displacement $004C at $05:E743 to selector offset zero.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Fetch the absolute bank-$05 word from $05:E785.
02:C436  16  16   STA $20           ; The stream pointer is $EB83.
```

### 02:C447

Check that the selected command stream is present.

```asm
; Source    M   X   Instruction       Interpretation
02:C447  16  16   LDA ($20)         ; Read the first word through the bank-$05 pointer.
02:C449  16  16   BNE $02:C44E      ; The word $8501 is nonzero.
02:C44B  16  16   JMP $C4EB         ; A zero word would return without writing.
```

### 02:C44E

Select the foreground route.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; The low bit of the first byte becomes carry.
02:C44F  16  16   BCS $02:C460      ; Header $01 selects foreground and leaves the map base adjustment at zero.
```

### 02:C46D

Decode one vertical two-cell run for each column.

```asm
; Source    M   X   Instruction       Interpretation
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Reset the axis selector for the new run.
02:C473  16  16   LDA ($20),Y       ; Read the run byte and an adjacent byte.
02:C475  16  16   AND #$007F        ; $85 becomes five after masking.
02:C478  16  16   BEQ $02:C4EB      ; The next run byte at offset eight is zero and ends this stream.
02:C47A  16  16   LSR A             ; Shift five right once to get a count of two with carry set.
02:C47B  16  16   BCC $02:C486      ; Clear carry would leave the horizontal axis selected.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA         ; Increment the axis offset once.
02:C483  16  16   INC $1FEA         ; Increment again to select Y at offset two.
02:C486  16  16   STX $08           ; Save the vertical stride mode.
02:C488  16  16   STA $0A           ; Store two cells remaining.
```

### 02:C4C2

Foreground words are committed before the display eligibility check.

```asm
; Source    M   X   Instruction       Interpretation
02:C4C2  16  16   LDA ($24)         ; The relative data displacement nine selects two zero words beginning at $05:EB8C.
02:C4C4  16  16   STA $7E2800,X     ; Replace the map word at $7E:2800 plus the resolved index.
02:C4C8  16  16   JSR $C4EF         ; Check whether the change also needs a display request.
```

### 02:C4D0

Advance the map location on the selected axis.

```asm
; Source    M   X   Instruction       Interpretation
02:C4D0  16  16   LDX $1FEA         ; Read axis offset two for Y.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Move down one 16-pixel cell.
02:C4D9  16  16   STA $00,X         ; Commit the next Y.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Consume one word.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat while the two-cell run has an entry left.
```

### 02:C4EB

Restore the caller state at the stream terminator.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Return DB to the normal data bank.
02:C4EC  16  16   PLD               ; Restore the actor direct page.
02:C4ED  16  16   PLP               ; Recover byte A and indexes.
```

### 02:C4EE

Return from the patch call.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Resume the pair sequence with byte widths.
```

### 02:D928

Direct release leaves the marker pointed to by +$0C untouched.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear active and outer state.
02:D92C  16   8   STZ $02           ; Clear inner states.
02:D92E  16   8   STZ $0E           ; Clear two status bytes.
02:D930  16   8   SEP #$20          ; Restore byte A without changing the input index size.
02:D932   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `docs/enemies/native/review/X3-DrillWaying.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-event-1b.md`
- `docs/parity/native-code/x3/x3-actor-hanging-rock.md`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- The title describes observed code behavior only. A canonical actor name and a dedicated managed receiver were not established. An original_object entry confirms placement only.
- The normal sequence assumes standard DB=$06, the stage-five foreground, successful marker admission and uninterrupted dispatch. It does not establish that a Ride Armor reaches this position during live play. The alternate external states six, eight and ten have local handlers but no proven entry transition in this controller.
- The patch address uses byte-only X arithmetic. Other positions crossing a 256-pixel page could diverge from the effect coordinates. The eight inspected package cells describe the initial state. Earlier map edits, actual effect allocation, display timing and live traversal were not tested.
