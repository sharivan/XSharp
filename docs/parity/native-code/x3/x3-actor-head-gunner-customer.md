# X3 — Head Gunner Custom mortar timing, aim and slot reuse

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. XSharp maps event $18 with subtype bit 7 to HeadGunnerCustomer. Checking all fifteen native event streams against the local packages located nine such placements, all subtype $80 in stage $0A. The body sets its reinforced latch independently of Blast Hornet. An ordinary gun can share the same firing path. The mortar state still services the second horizontal release marker while its timer runs. A negative marker cannot accidentally reissue that shot after the idle selector call because the selector helper returns byte A=$80. Each mortar attempt consumes a round and independently requests a stationary effect even if no projectile is available. Native ballistic slots clear +$38 and set +$0B to one. Under uninterrupted flight the first movement rises 1190 subpixels, the peak after fourteen moves is 8470 subpixels above launch, and the trajectory crosses back below its original height on move 28. These are arithmetic predictions from the integrator, not observed gameplay. Body and shot dispatches use byte A and indexes as shown by their immediate operands and byte slot fields. REP widens the allocator index and launch arithmetic locally. The table accesses use the normal X3 data bank $06 and the dispatch veneers use the bank-$80 alias.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage $0A stream in bank $3C | +$F212 | 7 | First customer record at index four, column 23. Type three, ID $18, subtype $80 at (744,2224). The remaining eight are at $F247, $F24E, $F256, $F26D, $F284, $F29C, $F2B4 and $F2E3. Column headers separate groups of seven-byte records. | `00:DD8B`, `80:DD20`, `07:C475` |
| Head Gunner direct page | +$0B | 1 | Subtype. Bit 7 forces reinforcement. Low seven bits zero select initial player facing, one forces right and other nonzero values force left. | `07:C45B`, `07:C45D`, `07:C475`, `07:C477`, `07:C4A5` |
| Head Gunner direct page | +$11 | 1 | Bit 6 indicates right. The timer tests the sign of body X minus player X against this bit. | `02:E14E`, `02:E154`, `07:C723`, `07:C725` |
| Head Gunner direct page | +$02 | 1 | Action table byte offset. Zero selects the horizontal pair and two the mortar cycle. | `07:C508`, `07:C5D8`, `07:C624` |
| Head Gunner direct page | +$35 | 1 | Countdown of eligible updates. From the initialized state the expirations at 48 and 112 select horizontal attacks. Mortar attempts occur at 256, 304 and 352. Recovery at 400 reloads 64. | `07:C4CF`, `07:C5BC`, `07:C5D4`, `07:C60B`, `07:C61B`, `07:C62E` |
| Head Gunner direct page | +$37 | 1 | Predecremented round count. Three successful countdowns lead to allocation attempts even if no slot is available. The fourth decrement wraps and takes recovery. | `07:C4D3`, `07:C60F`, `07:C611`, `07:C62A` |
| Head Gunner direct page | +$38 | 1 | Reinforcement latch. Custom always sets it. An ordinary placement can also acquire it before Blast Hornet. | `07:C473`, `07:C47E`, `07:C4A3`, `07:C5CE` |
| Head Gunner direct page | +$39 | 1 | One-shot horizontal release latch shared across the transition to the mortar action. | `07:C5A7`, `07:C626`, `07:C63F`, `07:C645` |
| Data bank $06 | +$C0C3 | 8 | Two signed little-endian (X,Y) pixel pairs at stride four. Index zero is (-4,-20), index four is (+4,-20). | `07:C6D7`, `07:C6DD`, `07:C6ED` |
| Mortar projectile direct page | +$04 | 3 | X fraction and integer word. Only the integer pair is assigned at launch. Release leaves the fractional byte available to the next allocation. | `07:C6F0`, `02:D791`, `02:D795`, `02:D7A2` |
| Mortar projectile direct page | +$07 | 3 | Y fraction followed by the integer word. Fractional slot residue is integrated but excluded from the height calculation. | `07:C6E0`, `07:C6E4`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Mortar projectile direct page | +$0B | 1 | Ballistic parameter one bypasses horizontal speed assignment and the steering and trail segment. | `07:C6C9`, `04:F66B`, `04:F6ED` |
| Mortar projectile direct page | +$38 | 1 | Always cleared on mortar launch regardless of the owner latch. No owner pointer is stored by this launch routine. | `07:C6C4` |
| Mortar projectile direct page | +$1A | 2 | Signed horizontal velocity. Temporarily holds H = muzzle Y minus player Y. Let V be signed16 of eight times (player X minus muzzle X minus one). Store signed16 of V minus H for V negative or V plus H otherwise. V repeats every 8192 pixels. | `07:C6E7`, `07:C6F7`, `07:C6FC`, `07:C6FD`, `07:C700`, `07:C706`, `07:C709` |
| Mortar projectile direct page | +$1C | 2 | Positive-up velocity in 1/256 pixel units. After n uninterrupted moves it is 1280 minus 90n. Screen Y displacement is n times (45n minus 1235) subpixels. | `04:F6A9`, `02:D707`, `02:D7A9` |
| Mortar projectile direct page | +$1E | 2 | Two unsigned acceleration bytes in order Y and X. Values are 90 and zero for the mortar. | `04:F6A2`, `04:F665`, `02:D6FC`, `02:D70A` |
| Mortar projectile direct page | +$3A | 1 | Lifetime counter in surviving movement updates, initially 48. Retirement is separate. | `04:F669`, `04:F749`, `04:F74B` |
| Body effect slot indexed by X | +$05 | 2 | Body integer X copied without the four-pixel mortar displacement. | `07:C758`, `07:C75A` |
| Body effect slot indexed by X | +$08 | 2 | Body integer Y minus seventeen. The immediate $0050 after this write is overwritten before any velocity store. | `07:C760`, `07:C763`, `07:C766`, `07:C76A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:CE5F` | `F3 F1` | `3C` | `3C:F1F3` | `00:DD8B` | Stage $0A at byte displacement $14 from $3C:CE4B. The 129 records include nine custom placements. |
| `80:FA5F` | `7F FB` | `80` | `80:FB7F` | `80:DD24` | Event $18 selects the common gunner veneer. |
| `80:FB80` | `3F C4 07` | encoded | `07:C43F` | `80:FB7F` | Body controller shared by customer and ordinary placements. |
| `07:C445` | `51 C4` | `07` | `07:C451` | `07:C441` | Routine zero initializes the gunner. |
| `07:C447` | `FA C4` | `07` | `07:C4FA` | `07:C441` | Routine two checks activity before the firing decision. |
| `07:C4AC` | `3F E1 02` | encoded | `02:E13F` | `07:C4AB` | Initial facing on the observed customer subtype. |
| `07:C552` | `9E C5` | `07` | `07:C59E` | `07:C50A` | Offset zero drives the horizontal pair preceding the mortar cycle. |
| `07:C554` | `06 C6` | `07` | `07:C606` | `07:C50A` | Offset two processes the mortar cycle and residual release marker. |
| `07:C607` | `17 C7` | `07` | `07:C717` | `07:C606` | The timer advances only on a zero result. |
| `07:C61E` | `A5 C6` | `07` | `07:C6A5` | `07:C61D` | Allocate one ballistic projectile. |
| `07:C621` | `28 C7` | `07` | `07:C728` | `07:C620` | Attempt the separate body effect even when projectile allocation failed. |
| `07:C638` | `67 B9 04` | encoded | `04:B967` | `07:C637` | Selector installation leaves $80 in the byte accumulator. |
| `07:C6A8` | `DE D8 02` | encoded | `02:D8DE` | `07:C6A7` | Projectile pool scan returning X and a zero flag. |
| `07:C72C` | `59 D8 02` | encoded | `02:D859` | `07:C72B` | Separate forty-slot effect pool. |
| `80:F8EE` | `70 F9` | `80` | `80:F970` | `80:DCBD` | Projectile $0B uses the same stub for horizontal and ballistic flight. |
| `80:F971` | `2B F6 04` | encoded | `04:F62B` | `80:F970` | Shared projectile controller. |
| `04:F631` | `3D F6` | `04` | `04:F63D` | `04:F62D` | Initialization entry for the projectile. |
| `04:F633` | `D5 F6` | `04` | `04:F6D5` | `04:F62D` | Motion entry for the projectile. |
| `04:F635` | `5B F7` | `04` | `04:F75B` | `04:F62D` | Retirement entry for the projectile. |
| `04:F6D6` | `F8 D6 02` | encoded | `02:D6F8` | `04:F6D5` | Two-axis accelerated integration. |
| `04:F764` | `33 D9 02` | encoded | `02:D933` | `04:F763` | Clear status without overwriting fractional position bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD80

Select the stage event stream.

```asm
; Source    M   X   Instruction       Interpretation
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Load DB=$3C.
00:DD84   8   8   LDA $1FAE
00:DD87   8   8   ASL A             ; Double the stage byte to get the directory displacement.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20          ; Widen A for the word read.
00:DD8B  16   8   LDA $CE4B,X       ; Row $0A starts at $3C:F1F3.
```

### 80:DD20

Select the body by event ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read $18 from the slot.
80:DD22   8   8   ASL A             ; Double to byte index $30.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the program-bank word at $80:FA5F.
```

### 80:FB7F

Enter the common gunner.

```asm
; Source    M   X   Instruction       Interpretation
80:FB7F   8   8   JSL $07C43F       ; Both placements share this long call.
80:FB83   8   8   RTS
```

### 07:C43F

Dispatch the body lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:C43F   8   8   LDX $01           ; Use the even routine byte directly.
07:C441   8   8   JSR ($C445,X)     ; Bank-$07 word entries include setup and active processing.
07:C444   8   8   RTL
```

### 07:C451

Separate facing control from the customer bit.

```asm
; Source    M   X   Instruction       Interpretation
07:C451   8   8   JSL $02E15C       ; Load the common definition.
07:C455   8   8   LDA #$06
07:C457   8   8   STA $12
07:C459   8   8   STZ $2F
07:C45B   8   8   LDA $0B
07:C45D   8   8   AND #$7F          ; Only the low seven bits participate in facing selection.
07:C45F   8   8   BEQ $07:C46F      ; All nine observed customer parameters take the zero path.
07:C461   8   8   CMP #$01
07:C463   8   8   BEQ $07:C46B      ; One forces bit 6 set.
07:C465   8   8   LDA #$40
07:C467   8   8   TRB $11           ; Other nonzero values clear bit 6.
07:C469   8   8   BRA $07:C46F      ; Continue with the resolved flags.
```

### 07:C46B

Select the reinforced branch without consulting progress for a customer.

```asm
; Source    M   X   Instruction       Interpretation
07:C46B   8   8   LDA #$40
07:C46D   8   8   TSB $11           ; Force right for the low value one.
07:C46F   8   8   LDA $11
07:C471   8   8   STA $10           ; Save the initial flags.
07:C473   8   8   STZ $38           ; Reset the reinforced latch.
07:C475   8   8   LDA $0B
07:C477   8   8   BMI $07:C480      ; A negative subtype bypasses the progress test.
07:C479   8   8   LDA $1FBE
07:C47C   8   8   BIT #$40
07:C47E   8   8   BNE $07:C4A5      ; Only an ordinary placement with progress bit 6 set skips reinforcement.
07:C480   8   8   LDA $27
07:C482   8   8   CLC
07:C483   8   8   ADC #$06
07:C485   8   8   STA $27           ; Increase the base twelve HP by six.
07:C487   8   8   LDA $26
07:C489   8   8   CLC
07:C48A   8   8   ADC #$02
07:C48C   8   8   STA $26           ; Increase base contact four by two.
07:C48E   8   8   REP #$10          ; Use a word index for the setup call.
07:C490   8  16   LDA $11
07:C492   8  16   AND #$0E
07:C494   8  16   ASL A
07:C495   8  16   ASL A
07:C496   8  16   ASL A
07:C497   8  16   TAX
07:C498   8  16   LDY #$01D2
07:C49B   8  16   JSL $01804A       ; Request the reinforced setup.
07:C49F   8  16   SEP #$10          ; Restore byte indexes.
07:C4A1   8   8   LDA #$01
07:C4A3   8   8   STA $38           ; Store the latch used by the subsequent volley choice.
```

### 07:C4A5

Finish facing and prepare the attack counters.

```asm
; Source    M   X   Instruction       Interpretation
07:C4A5   8   8   LDA $0B
07:C4A7   8   8   AND #$7F
07:C4A9   8   8   BNE $07:C4AF      ; A forced direction skips the player comparison.
07:C4AB   8   8   JSL $02E13F       ; The observed $80 placements take the initial facing helper.
07:C4AF   8   8   LDA #$02
07:C4B1   8   8   STA $01           ; Select the active routine.
07:C4B3   8   8   STZ $02           ; Start with the horizontal action.
07:C4B5   8   8   REP #$20
07:C4B7  16   8   LDA $08
07:C4B9  16   8   SEC
07:C4BA  16   8   SBC #$0008        ; Subtract eight pixels from integer Y.
07:C4BD  16   8   STA $08
07:C4BF  16   8   STZ $1A
07:C4C1  16   8   STZ $1C           ; Clear the second velocity word.
07:C4C3  16   8   SEP #$20          ; Restore byte A.
07:C4C5   8   8   STZ $1F
07:C4C7   8   8   STZ $1E
07:C4C9   8   8   LDA #$01
07:C4CB   8   8   STA $36           ; Initialize the alternating muzzle selector to one.
```

### 02:E13F

Set initial facing from player minus body X.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20          ; Compare full integer coordinates.
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Subtract body X from player X.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; A nonnegative result, including equality, selects right.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; A negative result clears the facing bit.
02:E150   8   8   BRA $02:E156      ; Join the status restore.
```

### 02:E152

Store right facing and restore status.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit 6.
02:E156   8   8   PLP               ; Restore entry widths.
```

### 02:E157

Return from facing selection.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; This caller entered with byte registers.
```

### 07:C4CD

Seed the attack delay and remaining rounds.

```asm
; Source    M   X   Instruction       Interpretation
07:C4CD   8   8   LDA #$30
07:C4CF   8   8   STA $35           ; First interval is 48 eligible decrements.
07:C4D1   8   8   LDA #$03
07:C4D3   8   8   STA $37           ; Allow three attempts.
07:C4D5   8   8   LDA #$01
07:C4D7   8   8   BRA $07:C4DB      ; Select one on the initial path.
```

### 07:C4DB

Finish initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:C4DB   8   8   JSL $04B967       ; Apply the selected body animation.
07:C4DF   8   8   LDA $27           ; Return the current HP byte.
07:C4E1   8   8   RTS
```

### 07:C4FA

Gate action dispatch by camera retention.

```asm
; Source    M   X   Instruction       Interpretation
07:C4FA   8   8   LDA $10
07:C4FC   8   8   TSB $11           ; Merge the saved flags.
07:C4FE   8   8   JSL $02D636
07:C502   8   8   JSL $02D58A       ; Check the extended camera rectangle.
07:C506   8   8   BCS $07:C549      ; Skip attack processing when outside.
07:C508   8   8   LDX $02
07:C50A   8   8   JSR ($C552,X)     ; The action byte indexes two same-bank words.
```

### 07:C59E

Schedule the first reinforced attack.

```asm
; Source    M   X   Instruction       Interpretation
07:C59E   8   8   JSR $C717         ; Check which side holds the player.
07:C5A1   8   8   BNE $07:C5E3      ; An ineligible side skips the decrement.
07:C5A3   8   8   DEC $35
07:C5A5   8   8   BNE $07:C5E3      ; A nonzero remainder stays on the marker path.
07:C5A7   8   8   STZ $39           ; Clear the one-shot latch.
07:C5A9   8   8   LDA $36
07:C5AB   8   8   BEQ $07:C5C3      ; Zero selects the second attack.
07:C5AD   8   8   STZ $36           ; Arm the second choice for the next expiration.
07:C5AF   8   8   LDA #$30
07:C5B1   8   8   STA $35
07:C5B3   8   8   LDA #$02
07:C5B5   8   8   XBA
07:C5B6   8   8   LDA $38
07:C5B8   8   8   BEQ $07:C5DD      ; An ordinary unreinforced shot retains the earlier delay.
07:C5BA   8   8   LDA #$40
07:C5BC   8   8   STA $35           ; A customer reloads 64.
07:C5BE   8   8   LDA #$03
07:C5C0   8   8   XBA
07:C5C1   8   8   BRA $07:C5DD      ; Transfer the pending selector through the accumulator high byte.
```

### 07:C5C3

Enter mortar action before the second horizontal release.

```asm
; Source    M   X   Instruction       Interpretation
07:C5C3   8   8   LDA #$01
07:C5C5   8   8   STA $36           ; Restart the alternating selector.
07:C5C7   8   8   LDA #$60
07:C5C9   8   8   STA $35
07:C5CB   8   8   LDA #$04
07:C5CD   8   8   XBA
07:C5CE   8   8   LDA $38
07:C5D0   8   8   BEQ $07:C5DD      ; Only the reinforced path changes action.
07:C5D2   8   8   LDA #$90
07:C5D4   8   8   STA $35           ; Reload 144 eligible updates.
07:C5D6   8   8   LDA #$02
07:C5D8   8   8   STA $02           ; Write action two immediately.
07:C5DA   8   8   LDA #$05
07:C5DC   8   8   XBA
07:C5DD   8   8   XBA               ; Recover selector five for this reinforced transition.
07:C5DE   8   8   JSL $04B967       ; Begin the second horizontal animation.
07:C5E2   8   8   RTS
```

### 07:C606

Count the independent mortar attempts.

```asm
; Source    M   X   Instruction       Interpretation
07:C606   8   8   JSR $C717         ; Check the current player side again.
07:C609   8   8   BNE $07:C631      ; Ineligible updates still service the marker.
07:C60B   8   8   DEC $35
07:C60D   8   8   BNE $07:C631      ; Nonzero countdown also runs marker handling.
07:C60F   8   8   DEC $37           ; Predecrement three to two, one and zero for the three launches.
07:C611   8   8   BMI $07:C624      ; The fourth expiration wraps zero to $FF and enters recovery.
07:C613   8   8   LDA #$06
07:C615   8   8   JSL $04B967       ; Select six before asking for either slot.
07:C619   8   8   LDA #$30
07:C61B   8   8   STA $35           ; Reload 48 regardless of later allocation results.
07:C61D   8   8   JSR $C6A5         ; Attempt the projectile first.
07:C620   8   8   JSR $C728         ; Always attempt the independent effect after returning.
07:C623   8   8   RTS
```

### 07:C624

Recover on the fourth expiration.

```asm
; Source    M   X   Instruction       Interpretation
07:C624   8   8   STZ $02           ; Restore the horizontal action.
07:C626   8   8   STZ $39           ; Reset the release latch.
07:C628   8   8   LDA #$03
07:C62A   8   8   STA $37           ; Restore three rounds.
07:C62C   8   8   LDA #$40
07:C62E   8   8   STA $35           ; Wait 64 eligible ticks without requesting either slot.
07:C630   8   8   RTS
```

### 07:C631

Allow the second horizontal release during mortar countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:C631   8   8   LDA $0F
07:C633   8   8   BPL $07:C63B      ; Nonnegative markers go straight to the equality test.
07:C635   8   8   LDA #$01
07:C637   8   8   JSL $04B967       ; Negative markers reset to selector one. The helper returns low A=$80, so the following comparison fails.
07:C63B   8   8   CMP #$01
07:C63D   8   8   BNE $07:C64A      ; Only exact marker one can fire horizontally.
07:C63F   8   8   LDA $39
07:C641   8   8   BNE $07:C64A      ; An already latched marker cannot fire again.
07:C643   8   8   LDA #$01
07:C645   8   8   STA $39           ; Set the latch before allocation.
07:C647   8   8   JSR $C64B         ; Use the horizontal routine, not the mortar allocator.
07:C64A   8   8   RTS
```

### 04:B99C

Verify the selector return value used by the marker test.

```asm
; Source    M   X   Instruction       Interpretation
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Initialize the sequence duration.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Install the first marker byte.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80          ; Load the change bit $80 into A.
04:B9AD   8   8   TSB $17           ; TSB changes the target but leaves A alone.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore flags, not the accumulator value.
```

### 04:B9B1

Return the selector helper result.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The caller from $07:C637 resumes with byte A=$80.
```

### 07:C717

Compute eligibility from the sign of body minus player X.

```asm
; Source    M   X   Instruction       Interpretation
07:C717   8   8   REP #$20
07:C719  16   8   LDA $05
07:C71B  16   8   SEC
07:C71C  16   8   SBC $09DD         ; Use a 16-bit subtraction.
07:C71F  16   8   LSR A             ; Shift sign bit 15 to bit 14.
07:C720  16   8   SEP #$20
07:C722   8   8   XBA               ; Exchange accumulator bytes to move the old sign to bit 6.
07:C723   8   8   EOR $11           ; XOR with facing.
07:C725   8   8   AND #$40          ; A zero result accepts right-facing with a negative difference or left-facing with a nonnegative one. The initial equality-facing case therefore pauses.
07:C727   8   8   RTS
```

### 07:C6A5

Allocate and aim from integer muzzle coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:C6A5   8   8   REP #$10          ; Widen the slot index registers.
07:C6A7   8  16   JSL $02D8DE       ; Request the first available projectile.
07:C6AB   8  16   BNE $07:C714      ; Failure bypasses all slot writes and the success request.
07:C6AD   8  16   INC $0000,X       ; Activate the zero-status slot.
07:C6B0   8  16   LDA #$0B
07:C6B2   8  16   STA $000A,X       ; Set ID $0B.
07:C6B5   8  16   LDA $18
07:C6B7   8  16   STA $0018,X       ; Copy the owner resource byte.
07:C6BA   8  16   LDA $16
07:C6BC   8  16   STA $0016,X       ; Copy the owner assembly selector.
07:C6BF   8  16   LDA $11
07:C6C1   8  16   STA $0011,X       ; Copy the facing flags.
07:C6C4   8  16   STZ $0038,X       ; Clear the projectile reinforcement byte even on a reinforced body.
07:C6C7   8  16   LDA #$01
07:C6C9   8  16   STA $000B,X       ; Set ballistic parameter one.
07:C6CC   8  16   LDY #$0000
07:C6CF   8  16   LDA $11
07:C6D1   8  16   BIT #$40          ; Test facing before widening A.
07:C6D3   8  16   REP #$20
07:C6D5  16  16   BEQ $07:C6DA      ; Clear selects row zero.
07:C6D7  16  16   LDY #$0004        ; Right selects the second four-byte row.
07:C6DA  16  16   LDA $08
07:C6DC  16  16   CLC
07:C6DD  16  16   ADC $C0C5,Y       ; Both rows displace Y by -20.
07:C6E0  16  16   STA $0008,X       ; Copy integer muzzle Y without touching its fraction.
07:C6E3  16  16   SEC
07:C6E4  16  16   SBC $09E0         ; Subtract the current player integer Y.
07:C6E7  16  16   STA $001A,X       ; Use the future X velocity word as a temporary signed height difference.
07:C6EA  16  16   LDA $05
07:C6EC  16  16   CLC
07:C6ED  16  16   ADC $C0C3,Y       ; Add -4 or +4 from the selected row.
07:C6F0  16  16   STA $0005,X       ; Copy integer X without touching the fraction.
07:C6F3  16  16   SEC
07:C6F4  16  16   SBC $09DD         ; Subtract the current player X.
07:C6F7  16  16   EOR #$FFFF        ; Complement the difference. This is player X minus muzzle X minus one.
07:C6FA  16  16   ASL A
07:C6FB  16  16   ASL A
07:C6FC  16  16   ASL A             ; The third shift completes multiplication by eight modulo 65536.
07:C6FD  16  16   BMI $07:C705      ; Choose the correction by the shifted sign before adding height.
07:C6FF  16  16   CLC
07:C700  16  16   ADC $001A,X       ; Nonnegative values add the temporary height.
07:C703  16  16   BRA $07:C709      ; Join the signed store.
```

### 07:C705

Finish the negative branch and report a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:C705  16  16   SEC
07:C706  16  16   SBC $001A,X       ; Negative shifted values subtract height, including a target exactly at muzzle X.
07:C709  16  16   STA $001A,X       ; Store the corrected signed word in subpixels per update.
07:C70C  16  16   SEP #$30          ; Restore byte widths.
07:C70E   8   8   LDA #$42
07:C710   8   8   JSL $01802B       ; This CPU request is skipped on failure.
```

### 07:C714

Converge on the byte-width return.

```asm
; Source    M   X   Instruction       Interpretation
07:C714   8  16   SEP #$30          ; Failure arrives with a word index. The successful path has already restored byte widths.
07:C716   8   8   RTS
```

### 07:C728

Initialize a separate effect independent of the projectile.

```asm
; Source    M   X   Instruction       Interpretation
07:C728   8   8   PHP               ; Save caller flags.
07:C729   8   8   REP #$10
07:C72B   8  16   JSL $02D859       ; Search the effect pool separately.
07:C72F   8  16   BNE $07:C775      ; Failure skips to the status restore.
07:C731   8  16   INC $0000,X       ; Activate the effect.
07:C734   8  16   LDA #$10
07:C736   8  16   STA $000A,X       ; Set effect ID $10.
07:C739   8  16   LDA #$01
07:C73B   8  16   STA $0001,X       ; Select routine one.
07:C73E   8  16   STZ $0002,X
07:C741   8  16   STZ $0003,X       ; Clear both local state bytes.
07:C744   8  16   STZ $0018,X
07:C747   8  16   LDA #$34
07:C749   8  16   STA $0011,X       ; Use fixed flags rather than the owner facing.
07:C74C   8  16   LDA #$17
07:C74E   8  16   STA $0016,X       ; Select the effect assembly.
07:C751   8  16   LDA #$02
07:C753   8  16   STA $0012,X
07:C756   8  16   REP #$20          ; Copy integer coordinates with word A.
07:C758  16  16   LDA $05
07:C75A  16  16   STA $0005,X       ; Use body X, not the offset mortar X.
07:C75D  16  16   LDA $08
07:C75F  16  16   CLC
07:C760  16  16   ADC #$FFEF        ; Use body Y minus seventeen, three pixels below the muzzle.
07:C763  16  16   STA $0008,X
07:C766  16  16   LDA #$0050        ; The immediate $0050 never reaches a velocity store.
07:C769  16  16   PHD
07:C76A  16  16   TXA               ; TXA overwrites that immediate with the effect address.
07:C76B  16  16   TCD               ; Switch D to the new slot.
07:C76C  16  16   SEP #$30
07:C76E   8   8   LDA #$00
07:C770   8   8   JSL $04B967       ; Select its initial sequence.
07:C774   8   8   PLD               ; Restore the owner direct page.
07:C775   8   8   PLP               ; Restore saved flags on success or failure.
```

### 07:C776

Return to the mortar caller.

```asm
; Source    M   X   Instruction       Interpretation
07:C776   8   8   RTS               ; Both paths return to the body with restored byte widths.
```

### 02:D859

Find a free effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Begin at $1818.
02:D85E  16  16   LDA $0000,X       ; Test the first word of each slot.
02:D861  16  16   BEQ $02:D8C1      ; A zero word jumps to the success return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop before $1D18. Forty entries fit.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Exhaustion returns A=1 with Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Return a free effect address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and Z while keeping the address in word X.
02:D8C3   8  16   RTL
```

### 02:D8DE

Find a free enemy projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318.
02:D8E3  16  16   LDA $0000,X       ; Inspect both status and routine bytes.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word is available.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step by 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518, giving eight entries.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns one with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a free projectile address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Install provisional receiver three.
02:D8FF   8  16   SEP #$22          ; Force Z set even though A still contains three. The caller branches on Z, not A.
02:D901   8  16   RTL
```

### 80:DCB9

Dispatch projectile ID $0B.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the ID into byte displacement $16.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read the program-bank word at $80:F8EE.
```

### 80:F970

Enter the common projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F970   8   8   JSL $04F62B       ; Long call to bank four.
80:F974   8   8   RTS
```

### 04:F62B

Select the projectile lifecycle routine.

```asm
; Source    M   X   Instruction       Interpretation
04:F62B   8   8   LDX $01
04:F62D   8   8   JSR ($F631,X)     ; Use the even routine byte as the word-table offset.
04:F630   8   8   RTL
```

### 04:F63D

Initialize the projectile before the mode split.

```asm
; Source    M   X   Instruction       Interpretation
04:F63D   8   8   SEP #$20
04:F63F   8   8   LDA #$04
04:F641   8   8   STA $12
04:F643   8   8   LDA #$01
04:F645   8   8   STA $26           ; Set contact damage one.
04:F647   8   8   LDA #$01
04:F649   8   8   STA $27           ; Set HP one.
04:F64B   8   8   STZ $30
04:F64D   8   8   LDA #$02
04:F64F   8   8   STA $28           ; Replace provisional receiver three with two.
04:F651   8   8   STZ $37
04:F653   8   8   LDA #$01
04:F655   8   8   STA $2F
04:F657   8   8   LDA #$02
04:F659   8   8   STA $01           ; Select motion on the next dispatch.
04:F65B   8   8   STZ $02
04:F65D   8   8   LDA #$0A
04:F65F   8   8   STA $34           ; Initialize the horizontal steering counter.
04:F661   8   8   LDA #$05
04:F663   8   8   STA $39           ; Initialize the horizontal trail counter.
04:F665   8   8   STZ $1F           ; Clear the X acceleration byte.
04:F667   8   8   LDA #$30
04:F669   8   8   STA $3A           ; Set lifetime to 48.
04:F66B   8   8   LDA $0B
04:F66D   8   8   BNE $04:F6A0      ; A nonzero parameter enters the ballistic branch without changing launch X velocity.
```

### 04:F6A0

Preserve launch X speed while assigning ballistic Y.

```asm
; Source    M   X   Instruction       Interpretation
04:F6A0   8   8   LDA #$5A
04:F6A2   8   8   STA $1E           ; Set gravity to 90 subpixels per update squared.
04:F6A4   8   8   REP #$20
04:F6A6  16   8   LDA #$0500
04:F6A9  16   8   STA $1C           ; Positive-up vertical velocity starts at 1280 subpixels per update.
04:F6AB  16   8   LDA #$D23B
04:F6AE  16   8   STA $20           ; Install the mortar collision descriptor.
04:F6B0  16   8   SEP #$20
04:F6B2   8   8   LDA #$02
04:F6B4   8   8   STA $02           ; Record local state two.
04:F6B6   8   8   LDA #$08
04:F6B8   8   8   JSL $04B967       ; Select eight and return without integration.
04:F6BC   8   8   RTS
```

### 04:F6D5

Move and reject unsubmitted or obstructed shots.

```asm
; Source    M   X   Instruction       Interpretation
04:F6D5   8   8   JSL $02D6F8       ; Apply acceleration before motion.
04:F6D9   8   8   JSL $02D636       ; Update submission after motion.
04:F6DD   8   8   LDA $0E
04:F6DF   8   8   BEQ $04:F74E      ; Zero submission requests silent removal.
04:F6E1   8   8   JSL $04C0F7       ; Evaluate terrain before the flight-mode branch.
04:F6E5   8   8   LDA $2B
04:F6E7   8   8   AND #$07          ; Only the three low contact bits matter.
04:F6E9   8   8   BNE $04:F754      ; Any selected contact requests normal retirement.
04:F6EB   8   8   LDA $0B
04:F6ED   8   8   BNE $04:F739      ; A mortar jumps over both steering and the flying trail.
```

### 04:F739

Check interactions before decrementing life.

```asm
; Source    M   X   Instruction       Interpretation
04:F739   8   8   JSL $04CB74
04:F73D   8   8   BMI $04:F754      ; A negative result retires immediately.
04:F73F   8   8   JSL $04CB31
04:F743   8   8   BNE $04:F754      ; A nonzero second result also retires.
04:F745   8   8   JSL $04B94A       ; Advance the selector on a surviving update.
04:F749   8   8   DEC $3A           ; Decrement the remaining life only after those checks.
04:F74B   8   8   BEQ $04:F754      ; Zero requests retirement.
04:F74D   8   8   RTS
```

### 04:F74E

Request silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:F74E   8   8   LDA #$01
04:F750   8   8   STA $02           ; Set the silent flag.
04:F752   8   8   BRA $04:F756      ; Skip clearing that flag.
```

### 04:F754

Schedule the next removal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:F754   8   8   STZ $02           ; Clear the silent flag on normal retirement.
04:F756   8   8   LDA #$04
04:F758   8   8   STA $01           ; Select routine four without immediately freeing the slot.
04:F75A   8   8   RTS
```

### 04:F75B

Free the projectile on the retirement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:F75B   8   8   LDA $02
04:F75D   8   8   BNE $04:F763      ; A nonzero flag skips the effect.
04:F75F   8   8   JSL $04D6E0       ; Request the normal impact effect.
04:F763   8   8   JSL $02D933       ; Free the slot in either case.
04:F767   8   8   RTS
```

### 02:D933

Reset a slot without clearing its coordinate fractions.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear active and routine bytes.
02:D937  16   8   STZ $02           ; Clear local state.
02:D939  16   8   STZ $0E           ; Clear the submission pair.
02:D93B  16   8   STZ $2C           ; Clear the additional status pair. Neither +$04 nor +$07 is written.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D6F8

Subtract each unsigned acceleration byte from its velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Save status once for the joint return.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Keep only the gravity byte.
02:D701  16   8   SBC $1C           ; Compute gravity minus the positive-up speed.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A             ; Complement and increment to reverse the subtraction.
02:D707  16   8   STA $1C           ; Store old speed minus 90.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Mask the X acceleration to one byte.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; X speed stays constant because the initializer cleared that byte.
02:D717  16   8   BRA $02:D78F      ; Enter the position update after its usual PHP.
```

### 02:D78F

Add X speed and subtract positive-up Y speed.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Clear carry and force word A.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add the signed speed to the X fraction and low integer byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign extend the high coordinate contribution.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Include the carry from the low pair.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the new vertical velocity from the Y fraction and low integer byte.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Select the sign extension for Y.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Include the borrow in the high byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore the flags pushed by the acceleration entry.
```

### 02:D7C1

Return from integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The projectile caller resumes with byte registers.
```

## Sources

- `docs/enemies/native/review/X3-HeadGunnerCustomer.md`
- `docs/enemies/native/review/X3-HeadGunner.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunnerCustomer.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunner.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunnerShot.cs`
- `XSharp.Tests/X3HeadGunnerCustomerReviewTests.cs`
- `XSharp.Tests/X3HeadGunnerReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`

## Open questions

- The ROM writes zero to ballistic +$38. HeadGunnerBase.SpawnRound passes the reinforced body flag to HeadGunnerShot.Configure even for a mortar. UpdateController guards steering and the flying trail with !IsBallistic, so this representation difference alone does not imply a trajectory difference.
- The native eligibility test uses the sign of a wrapping 16-bit subtraction. HeadGunnerBase compares integer coordinates directly. They agree for ordinary close positions. No reachable overflow case was established for these placements.
- With native slots disabled the C# shot does not enforce the same hidden initialization and deferred retirement gates. The C# engine also has a global entity-count admission guard. The static analysis does not establish live scheduling, contact ordering, actual slot capacity during encounters or whole-scene parity.
- No emulator, build or test run was performed. The launch and flight calculations assume ordinary binary arithmetic. The peak and crossing predictions exclude collision corrections, early retirement and outside writes.
