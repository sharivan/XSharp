# X1 — Storm Eagle egg flight, slot pressure and ordered hatching

X1 USA 1.0. The type 2 room records $20 in stages 05 and 0A provide a route to regular actor $52. Its attack six produces $55 dynamically. None of the 581 type 3 rows directly places this egg. Setup preserves the producer facing and defers movement. Before terrain correction, after n active visits the horizontal displacement is plus or minus 2n pixels and the downward displacement is n(n+1)/8 pixels from the initial fixed-point position. A floor split creates up to four $56 children in variant order 3, 2, 1, 0. Their initial direction indices are 28, 20, 12, 4. The egg slot becomes free only after the last attempt. Checking all 245760 combinations of egg index and free-slot mask gives min(4, free slots) children. If there are k free slots below the egg, at most max(0, children minus k) new slots can still be visited on the same ordinary ascending scan.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Storm Eagle egg, direct page | +$00 | 1 | Active status. Set by the producer and cleared on release. | `87:DDA3`, `80:D508`, `82:839A` |
| Storm Eagle egg, direct page | +$01 | 1 | Zero selects setup and any nonzero value selects flight. | `87:E23A` |
| Storm Eagle egg, direct page | +$04 | 1 | Horizontal fractional position in 1/256 pixel units. The producer writes only the integer part. | `82:820D`, `82:8211`, `87:DDC1` |
| Storm Eagle egg, direct page | +$05 | 2 | Integer X starts 18 pixels in the selected direction from the boss. | `87:DDC1`, `87:E298` |
| Storm Eagle egg, direct page | +$07 | 1 | Vertical fraction participates in every active integration. | `82:8223`, `82:8227` |
| Storm Eagle egg, direct page | +$08 | 2 | Integer Y starts six pixels above the boss. | `87:DDCA`, `87:E29D` |
| Storm Eagle egg, direct page | +$0A | 1 | Regular actor selector $55, distinct from selectors in the projectile and small effect directories. | `87:DDA8`, `80:D556` |
| Storm Eagle egg, direct page | +$0E | 1 | Visibility. Accepted submission sets $81 before any queue capacity check. | `82:80DD`, `82:80D6`, `87:E2B0` |
| Storm Eagle egg, direct page | +$11 | 1 | Saved producer facing at bit 6. The setup path also forces bits 4 and 5. | `87:DDAF`, `87:E23E`, `87:E248` |
| Storm Eagle egg, direct page | +$12 | 1 | Queue selector zero. | `87:E265`, `82:80E1` |
| Storm Eagle egg, direct page | +$1A | 2 | Signed horizontal velocity, plus or minus 512 subpixels per visit. | `87:E256`, `82:820F` |
| Storm Eagle egg, direct page | +$1C | 2 | Signed upward velocity, integrated by subtraction. | `87:E258`, `82:81F7`, `82:8225` |
| Storm Eagle egg, direct page | +$1E | 1 | Gravity of 64 subpixels per update squared. | `87:E263`, `82:81EC` |
| Storm Eagle egg, direct page | +$20 | 2 | Collision and terrain descriptor word. The normal data bank is $86. | `87:E25D` |
| Storm Eagle egg, direct page | +$2B | 1 | Terrain contact byte. Only bit 2 is tested by the egg. | `87:E279`, `87:E27B` |
| Storm Eagle egg, direct page | +$33 | 1 | Descending argument for child creation. A failure leaves the current value unused. | `87:E281`, `87:E291`, `87:E2A4` |
| Storm Eagle body, direct page | +$01 | 1 | Primary selector four for combat. | `87:D85C` |
| Storm Eagle body, direct page | +$02 | 1 | Attack displacement six selects egg release. | `87:D9A5` |
| Storm Eagle body, direct page | +$03 | 1 | Even subphase offset from zero to six. | `87:DD31`, `87:DD61`, `87:DD6E`, `87:DD8E` |
| Storm Eagle body, direct page | +$0F | 1 | Release flags sampled after advancement. | `87:DD86` |
| Storm Eagle body, direct page | +$11 | 1 | Facing bit copied to the egg. | `87:DDAB` |
| Storm Eagle body, direct page | +$2F | 1 | Nonzero skips the 90-visit climb. | `87:DD42`, `87:DD5D` |
| Storm Eagle body, direct page | +$34 | 1 | Climb or recovery countdown. | `87:DD59`, `87:DD7D`, `87:DD9A`, `87:DDD8` |
| Storm Eagle body, direct page | +$38 | 1 | Current sequence selector. | `87:DD51`, `87:DD66`, `87:DD92` |
| Hatchling slot at X, then child direct page | +$00 | 1 | Claimed status. | `87:E289` |
| Hatchling slot at X, then child direct page | +$05 | 2 | Integer X copied from the corrected egg position. | `87:E29A` |
| Hatchling slot at X, then child direct page | +$08 | 2 | Integer Y copied from the corrected egg position. | `87:E29F` |
| Hatchling slot at X, then child direct page | +$0A | 1 | Regular actor ID $56. | `87:E28E` |
| Hatchling slot at X, then child direct page | +$0B | 1 | Variant consumed at child setup. | `87:E293`, `87:E2CE` |
| WRAM mirror | $00E8 | 1 | Queue zero count. | `82:810B`, `82:811C` |
| WRAM mirror | $0960 | 64 | Up to 32 direct-page words. | `82:8117` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F99D` | `70 FB` | `80` | `80:FB70` | `80:D55A` | ID $55 selects this word at twice the ID relative to $F8F3, in program bank $80. |
| `80:FB71` | `3A E2 87` | encoded | `87:E23A` | `80:FB70` | The three-byte operand reaches the assigned controller and retains the normal data bank. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Queue offset zero uses a byte length at $00E8 and a 32-word list at $0960. |
| `80:F997` | `61 FB` | `80` | `80:FB61` | `80:D55A` | The same table selects actor $52 through its own word. |
| `80:FB62` | `5C D8 87` | encoded | `87:D85C` | `80:FB61` | Dispatch to the boss that releases the egg. |
| `87:D865` | `A1 D9` | `87` | `87:D9A1` | `87:D85E` | Combat entry in the four-word primary table. |
| `87:DA28` | `31 DD` | `87` | `87:DD31` | `87:D9A7` | The fourth combat action is the launch sequence. |
| `87:DD36` | `3E DD` | `87` | `87:DD3E` | `87:DD33` | Setup at offset $00. |
| `87:DD38` | `71 DD` | `87` | `87:DD71` | `87:DD33` | Climb at offset $02. |
| `87:DD3A` | `82 DD` | `87` | `87:DD82` | `87:DD33` | Release at offset $04. |
| `87:DD3C` | `D0 DD` | `87` | `87:DDD0` | `87:DD33` | Recovery at offset $06. |
| `80:F99F` | `75 FB` | `80` | `80:FB75` | `80:D55A` | The hatchling uses the word immediately after the egg word. |
| `80:FB76` | `B9 E2 87` | encoded | `87:E2B9` | `80:FB75` | Enter the hatchling dispatcher. |
| `87:E2BE` | `C4 E2` | `87` | `87:E2C4` | `87:E2BB` | The first child state consumes the supplied subtype. |
| `87:E2DC` | `37 EE` | `86` | `86:EE37` | `87:E2DB` | Horizontal word in each velocity pair. |
| `87:E2E1` | `39 EE` | `86` | `86:EE39` | `87:E2E0` | Signed upward word in the same pair. |
| `87:E25B` | `57 D4` | `86` | `86:D457` | `87:E25A` | Descriptor installed on the egg. The terrain parameters begin five bytes after the base. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Per-slot dispatcher. |
| `87:FDB2` | `21 83 82` | encoded | `82:8321` | `87:FDB1` | Claim the body slot. |
| `87:DD3F` | `9B AC 84` | encoded | `84:AC9B` | `87:DD3E` | Choose initial facing. |
| `87:DD54` | `07 8F 84` | encoded | `84:8F07` | `87:DD53` | Climbing sequence. |
| `87:DD69` | `07 8F 84` | encoded | `84:8F07` | `87:DD68` | Release sequence. |
| `87:DD72` | `EA 8E 84` | encoded | `84:8EEA` | `87:DD71` | Climbing sequence advance. |
| `87:DD76` | `5D 82 82` | encoded | `82:825D` | `87:DD75` | Vertical movement. |
| `87:DD7A` | `9B AC 84` | encoded | `84:AC9B` | `87:DD79` | Facing while climbing. |
| `87:DD83` | `EA 8E 84` | encoded | `84:8EEA` | `87:DD82` | Advance release before the flag test. |
| `87:DD95` | `07 8F 84` | encoded | `84:8F07` | `87:DD94` | Recovery sequence. |
| `87:DD9E` | `21 83 82` | encoded | `82:8321` | `87:DD9D` | Claim an egg slot. |
| `87:DDD1` | `EA 8E 84` | encoded | `84:8EEA` | `87:DDD0` | Advance during recovery. |
| `87:DDDD` | `1F DE` | `87` | `87:DE1F` | `87:DDDC` | Choose another attack. |
| `87:E244` | `7D 82 82` | encoded | `82:827D` | `87:E243` | Common initialization. |
| `87:E26A` | `07 8F 84` | encoded | `84:8F07` | `87:E269` | Select sequence seven. |
| `87:E26E` | `B4 80 82` | encoded | `82:80B4` | `87:E26D` | Submit without moving. |
| `87:E272` | `E8 81 82` | encoded | `82:81E8` | `87:E271` | Integrate motion under gravity. |
| `87:E276` | `BE 91 84` | encoded | `84:91BE` | `87:E275` | Resolve terrain. |
| `87:E284` | `21 83 82` | encoded | `82:8321` | `87:E283` | Claim a hatchling slot. |
| `87:E2AD` | `B4 80 82` | encoded | `82:80B4` | `87:E2AC` | Update airborne visibility. |
| `87:E2B5` | `98 83 82` | encoded | `82:8398` | `87:E2B4` | Clear the egg slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Normal regular-actor scan

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; The first slot begins at $0E68.
80:D505  16   8   TCD               ; Install the current slot as direct page.
80:D506  16   8   SEP #$30          ; Start each dispatch with byte accumulator and indices.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a zero status byte.
80:D50C   8   8   JSR $D546         ; Dispatch the current ID. The scan reads each slot when it reaches it.
```

### 80:D50F

Advance in address order

```asm
; Source    M   X   Instruction       Interpretation
80:D50F   8   8   REP #$21          ; The egg returns with byte A. REP normalizes A and clears carry.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The next slot is 64 bytes higher.
80:D515  16   8   CMP #$1228        ; Stop before $1228. A new child in a higher slot is eligible later in this same normal scan.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save integer coordinates and index the common actor directory

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Remember the old integer X and Y at +$22 and +$24 before dispatch.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20          ; Use byte A again for ID arithmetic.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the previous visibility byte.
80:D556   8   8   LDA $0A           ; The egg ID doubles from $55 to $AA.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $80:F99D transfers control within bank $80.
```

### 80:FB70

Egg bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB70   8   8   JSL $87E23A       ; JSL enters bank $87 with byte A and indices.
80:FB74   8   8   RTS               ; After the controller or its terminal service returns, RTS unwinds the dispatch call.
```

### 87:E23A

Initialize from inherited facing on the first dispatch

```asm
; Source    M   X   Instruction       Interpretation
87:E23A   8   8   LDA $01
87:E23C   8   8   BNE $87:E271      ; Any nonzero phase enters flight. This controller does not need a state table.
87:E23E   8   8   LDA $11
87:E240   8   8   ORA #$30          ; Force bits 4 and 5 of the flags inherited from the producer.
87:E242   8   8   PHA               ; Save the combined byte across the common initializer.
87:E243   8   8   JSL $82827D       ; Initialize phase two, install resource defaults and reset motion.
87:E247   8   8   PLA
87:E248   8   8   TSB $11           ; Merge the saved flags into the defaults. TSB preserves A.
87:E24A   8   8   ASL A
87:E24B   8   8   ASL A             ; Two shifts move saved bit 6 into carry. Velocity therefore uses the saved facing even if the defaults add bits.
87:E24C   8   8   REP #$20
87:E24E  16   8   LDA #$0200
87:E251  16   8   BCS $87:E256      ; Carry set keeps +$0200. The other path uses $FE00 for minus two pixels per update.
87:E253  16   8   LDA #$FE00
87:E256  16   8   STA $1A           ; Store the full signed horizontal velocity.
87:E258  16   8   STZ $1C           ; Start with zero upward velocity.
87:E25A  16   8   LDA #$D457
87:E25D  16   8   STA $20           ; Use the bank $86 descriptor at $D457. Its terrain half contains (0, 0, 5, 8, 5).
87:E25F  16   8   SEP #$20
87:E261   8   8   LDA #$40
87:E263   8   8   STA $1E           ; Gravity subtracts $40 subpixels from upward speed per active visit.
87:E265   8   8   STZ $12           ; Submit to queue zero.
87:E267   8   8   LDA #$07
87:E269   8   8   JSL $848F07       ; Select sequence seven.
87:E26D   8   8   JML $8280B4       ; Return through the viewport service. Setup performs no movement, floor check or local retirement test.
```

### 87:E271

Resolve movement and test floor contact before viewport rejection

```asm
; Source    M   X   Instruction       Interpretation
87:E271   8   8   JSL $8281E8       ; Apply gravity and integrate both axes.
87:E275   8   8   JSL $8491BE       ; Resolve the new position using the saved previous integer coordinates.
87:E279   8   8   LDA $2B
87:E27B   8   8   AND #$04          ; Test only bit 2. Side contact alone cannot split an egg.
87:E27D   8   8   BEQ $87:E2AC      ; Without support, submit and inspect the new visibility byte.
87:E27F   8   8   LDA #$03
87:E281   8   8   STA $33           ; Start subtype at three for up to four hatchlings.
87:E283   8   8   JSL $828321       ; Request the lowest free regular slot. The first call has X8 and retries have X16. The callee forces both widths to sixteen.
```

### 87:E287

Claim a prefix of hatchling variants in reverse order

```asm
; Source    M   X   Instruction       Interpretation
87:E287   8  16   BNE $87:E2A8      ; A failed allocation ends the entire loop and leaves earlier children active.
87:E289   8  16   INC $0000,X       ; Claim the zero status byte of the returned slot.
87:E28C   8  16   LDA #$56
87:E28E   8  16   STA $000A,X       ; Write ordinary ID $56, in the same pool as the egg.
87:E291   8  16   LDA $33
87:E293   8  16   STA $000B,X       ; Store subtype 3, 2, 1 or 0 according to prior successes.
87:E296   8  16   REP #$20
87:E298  16  16   LDA $05
87:E29A  16  16   STA $0005,X       ; Copy resolved integer X. The fractional byte at +$04 remains outside the store.
87:E29D  16  16   LDA $08
87:E29F  16  16   STA $0008,X       ; Copy resolved integer Y. No parent pointer is written.
87:E2A2  16  16   SEP #$20
87:E2A4   8  16   DEC $33           ; Consume one subtype only after a successful claim.
87:E2A6   8  16   BPL $87:E283      ; Underflow after the fourth success ends the loop. Before then, restart the search at the first slot.
87:E2A8   8  16   SEP #$30          ; Restore byte indices on failure or exhaustion of the subtype counter.
87:E2AA   8   8   BRA $87:E2B4      ; Release the egg directly. During every request the egg itself still occupied its own slot.
```

### 87:E2AC

Airborne survival depends on current visibility

```asm
; Source    M   X   Instruction       Interpretation
87:E2AC   8   8   JSL $8280B4       ; Test the new position after terrain correction.
87:E2B0   8   8   LDA $0E           ; Read the actual visibility byte, independent of queue capacity.
87:E2B2   8   8   BNE $87:E2B8      ; Retain the airborne egg only when this result is nonzero.
```

### 87:E2B4

Release on split or failed visibility

```asm
; Source    M   X   Instruction       Interpretation
87:E2B4   8   8   JML $828398       ; Tail-call direct slot clearing. No placement rearm or delayed retry follows.
```

### 87:E2B8

Return while still visible

```asm
; Source    M   X   Instruction       Interpretation
87:E2B8   8   8   RTL               ; Leave the slot active for the next visit.
```

### 82:8321

Regular free-slot search shared by producer and egg

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Force word accumulator and indices before scanning.
82:8323  16  16   LDX #$0E68        ; Start at the lowest regular address on every request.
82:8326  16  16   LDA $0000,X       ; Read status and primary state as a word.
82:8329  16  16   BEQ $82:833B      ; Only a zero word is available.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; The end bound excludes $1228. Fifteen records are possible.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; On failure, byte A is one and Z is clear. X remains wide.
82:833A   8  16   RTL
```

### 82:833B

Pass the candidate address to the caller

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X remains a word and identifies the slot to claim.
82:833D   8  16   RTL
```

### 82:8398

Release without erasing the entire record

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear bytes zero through three with two word writes.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E           ; Clear the visibility and sequence flag pair. The two position fractions remain outside these stores.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:81E8

Per-visit vertical acceleration

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Mask the adjacent byte out of the gravity word.
82:81EE  16   8   AND #$00FF
82:81F1  16   8   SBC $1C           ; Compute gravity minus upward speed.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; After negation the result is old upward speed minus 64.
82:81F9  16   8   BRA $82:820B      ; Continue directly into the shared integration code.
```

### 82:820B

Integrate fixed-point position before terrain correction

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04           ; The low X word begins at the fractional byte.
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add horizontal velocity and propagate its signed carry to +$06.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07           ; The low Y word begins at +$07.
82:8225  16   8   SBC $1C           ; Subtract upward speed. A negative speed increases Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Store the high Y byte.
82:823C   8   8   PLP               ; Restore caller widths.
```

### 82:80B4

Viewport bounds used on both egg paths

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Bias camera-relative X by 32.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Accept horizontal offsets from -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Bias camera-relative Y by 16.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept vertical offsets from -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Write zero outside the rectangle. Setup just returns, while flight releases immediately.
82:80D8   8   8   RTL
```

### 82:80D9

Visibility is set before checking queue capacity

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish $81 before looking at the selected queue.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The egg initialized +$12 to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Read the first program-bank word at $82:80EA.
```

### 82:810B

Queue zero can reject a pointer while retaining the actor

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20          ; Capacity is 32 addresses.
82:8110   8   8   BCS $82:811F      ; At capacity return with visibility still set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append the direct-page address at $0960 plus twice the queue count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment only after a successful append.
82:811F   8   8   RTL
```

### 87:FDA7

Room control requests the boss from the same regular pool

```asm
; Source    M   X   Instruction       Interpretation
87:FDA7   8   8   REP #$20
87:FDA9  16   8   LDA $1E4D         ; Read horizontal camera coordinate.
87:FDAC  16   8   CMP $1E60
87:FDAF  16   8   BNE $87:FDC6      ; Only equality with the target permits an allocation attempt here.
87:FDB1  16   8   JSL $828321       ; The regular search normalizes both widths before looking for a slot.
```

### 87:FDB5

Dynamic creation of the producer

```asm
; Source    M   X   Instruction       Interpretation
87:FDB5   8  16   BNE $87:FDC6      ; Failure bypasses the body write.
87:FDB7   8  16   INC $0000,X       ; Claim the status byte of the free slot.
87:FDBA   8  16   LDA #$52
87:FDBC   8  16   STA $000A,X       ; Install ID $52. This explains why the stage data need no direct $52 or $55 record.
87:FDBF   8  16   STZ $1F49
87:FDC2   8  16   JML $828398       ; Release the room event through the slot clear.
```

### 80:FB61

Separate bridge for the producer

```asm
; Source    M   X   Instruction       Interpretation
80:FB61   8   8   JSL $87D85C       ; Actor $52 enters the Storm Eagle state dispatcher.
80:FB65   8   8   RTS
```

### 87:D85C

Storm Eagle primary state table

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01
87:D85E   8   8   JMP ($D861,X)     ; Primary byte offset four reaches the combat routine.
```

### 87:D9A1

Pick the combat action before handling hits

```asm
; Source    M   X   Instruction       Interpretation
87:D9A1   8   8   LDA $33
87:D9A3   8   8   TSB $11
87:D9A5   8   8   LDX $02           ; The attack selector at +$02 is already a byte offset.
87:D9A7   8   8   JSR ($DA22,X)     ; Offset six selects the egg action in the fourth word.
```

### 87:DD31

Select the egg action subphase

```asm
; Source    M   X   Instruction       Interpretation
87:DD31   8   8   LDX $03           ; Load the even subphase from +$03.
87:DD33   8   8   JMP ($DD36,X)     ; Four bank-local words cover setup, climbing, release and recovery.
```

### 87:DD3E

Grounded launch prepares a climb

```asm
; Source    M   X   Instruction       Interpretation
87:DD3E   8   8   JSL $84AC9B       ; Choose facing before testing airborne state.
87:DD42   8   8   LDA $2F
87:DD44   8   8   BNE $87:DD64      ; A nonzero airborne marker skips the climb.
87:DD46   8   8   REP #$20
87:DD48  16   8   LDA #$0100
87:DD4B  16   8   STA $1C           ; Upward speed is one pixel per climb visit.
87:DD4D  16   8   SEP #$20
87:DD4F   8   8   LDA #$05
87:DD51   8   8   STA $38
87:DD53   8   8   JSL $848F07
87:DD57   8   8   LDA #$5A
87:DD59   8   8   STA $34           ; Initialize 90 updates. Setup does not consume an update.
87:DD5B   8   8   LDA #$FF
87:DD5D   8   8   STA $2F           ; Set airborne state to $FF.
87:DD5F   8   8   LDA #$02
87:DD61   8   8   STA $03           ; Select subphase two.
87:DD63   8   8   RTS
```

### 87:DD64

Enter the release sequence

```asm
; Source    M   X   Instruction       Interpretation
87:DD64   8   8   LDA #$06
87:DD66   8   8   STA $38           ; Set pose six.
87:DD68   8   8   JSL $848F07       ; Initialize the sequence timer before the first release visit.
87:DD6C   8   8   LDA #$04
87:DD6E   8   8   STA $03           ; The next combat dispatch selects subphase four.
87:DD70   8   8   RTS
```

### 87:DD71

Climb and face the player before decrementing

```asm
; Source    M   X   Instruction       Interpretation
87:DD71   8   8   JSL $848EEA
87:DD75   8   8   JSL $82825D       ; Move vertically.
87:DD79   8   8   JSL $84AC9B       ; Update facing during the climb.
87:DD7D   8   8   DEC $34
87:DD7F   8   8   BEQ $87:DD64      ; The ninetieth climb update enters release setup directly.
87:DD81   8   8   RTS
```

### 87:DD82

Sequence flags control the single launch opportunity

```asm
; Source    M   X   Instruction       Interpretation
87:DD82   8   8   JSL $848EEA       ; Advance the timer before checking the flags.
87:DD86   8   8   LDA $0F
87:DD88   8   8   BEQ $87:DDCF      ; Zero returns without a request.
87:DD8A   8   8   BPL $87:DD9D      ; The positive nonzero marker at advance 78 lasts one tick. It permits one allocation attempt.
87:DD8C   8   8   LDA #$06
87:DD8E   8   8   STA $03           ; The negative marker at advance 89 selects recovery.
87:DD90   8   8   LDA #$05
87:DD92   8   8   STA $38
87:DD94   8   8   JSL $848F07       ; Switch to sequence five.
87:DD98   8   8   LDA #$14
87:DD9A   8   8   STA $34           ; Load 20 recovery visits.
87:DD9C   8   8   RTS
```

### 87:DD9D

Allocate an egg from the common pool

```asm
; Source    M   X   Instruction       Interpretation
87:DD9D   8   8   JSL $828321       ; Return with byte A, word X and Z set on success.
```

### 87:DDA1

Seed facing and integer position for a new egg

```asm
; Source    M   X   Instruction       Interpretation
87:DDA1   8  16   BNE $87:DDCD      ; On exhaustion skip all writes. The release sequence keeps advancing.
87:DDA3   8  16   INC $0000,X       ; Claim the zero status byte.
87:DDA6   8  16   LDA #$55
87:DDA8   8  16   STA $000A,X       ; Write ID $55 into the free regular slot.
87:DDAB   8  16   LDA $11
87:DDAD   8  16   AND #$40          ; Keep only the horizontal facing bit for the new actor.
87:DDAF   8  16   STA $0011,X       ; Write the inherited flag before its common setup.
87:DDB2   8  16   ASL A
87:DDB3   8  16   ASL A             ; Shift bit 6 into carry.
87:DDB4   8  16   REP #$20
87:DDB6  16  16   LDA #$0012
87:DDB9  16  16   BCS $87:DDBE      ; Select horizontal offset +18 for right or -18 for left.
87:DDBB  16  16   LDA #$FFEE
87:DDBE  16  16   CLC
87:DDBF  16  16   ADC $05
87:DDC1  16  16   STA $0005,X       ; Write integer X and preserve the destination fraction.
87:DDC4  16  16   LDA $08
87:DDC6  16  16   SEC
87:DDC7  16  16   SBC #$0006        ; Subtract six from the boss integer Y.
87:DDCA  16  16   STA $0008,X       ; Copy integer Y without installing a slot link.
87:DDCD  16  16   SEP #$30          ; Reset both widths on either allocation outcome.
87:DDCF   8   8   RTS
```

### 87:DDD0

Recovery before choosing another action

```asm
; Source    M   X   Instruction       Interpretation
87:DDD0   8   8   JSL $848EEA
87:DDD4   8   8   JSL $84AC9B       ; Resume facing updates.
87:DDD8   8   8   DEC $34
87:DDDA   8   8   BNE $87:DDDF      ; Defer the decision while the timer is nonzero.
87:DDDC   8   8   JSR $DE1F         ; Choose again after 20 visits.
87:DDDF   8   8   RTS
```

### 80:FB75

Hatchling bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FB75   8   8   JSL $87E2B9       ; ID $56 has its own controller. Its first visit can occur later in the same regular scan.
80:FB79   8   8   RTS
```

### 87:E2B9

Hatchling state selection

```asm
; Source    M   X   Instruction       Interpretation
87:E2B9   8   8   LDX $01
87:E2BB   8   8   JMP ($E2BE,X)     ; The newly claimed word has phase zero, selecting initialization.
```

### 87:E2C4

Verify how child order determines initial direction

```asm
; Source    M   X   Instruction       Interpretation
87:E2C4   8   8   JSL $82827D
87:E2C8   8   8   LDA #$30
87:E2CA   8   8   TSB $11
87:E2CC   8   8   STZ $12
87:E2CE   8   8   LDA $0B           ; Read the descending subtype supplied by the egg.
87:E2D0   8   8   ASL A
87:E2D1   8   8   ASL A
87:E2D2   8   8   ASL A
87:E2D3   8   8   CLC
87:E2D4   8   8   ADC #$04          ; Multiply it by eight and add four, giving indices 28, 20, 12 and 4 in request order.
87:E2D6   8   8   ASL A
87:E2D7   8   8   ASL A
87:E2D8   8   8   TAX               ; Each velocity pair uses four bytes.
87:E2D9   8   8   REP #$20
87:E2DB  16   8   LDA $EE37,X       ; Read the horizontal word using DBR $86.
87:E2DE  16   8   STA $1A
87:E2E0  16   8   LDA $EE39,X       ; Read the upward word two bytes after it.
87:E2E3  16   8   STA $1C           ; The first failure can truncate this ordered set of directions.
```

## Sources

- `docs/bosses/review/X1-StormEagle.md`
- `docs/bosses/encounters/X1-StormEagle.md`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `XSharp.Bosses.X1/EagleShot.cs`
- `XSharp.Bosses.X1/Eagle.cs`
- `XSharp.Tests/X1StormEagleControlTests.cs`

## Open questions

- EagleShot uses the same 15-slot range, retained fractions, gravity and descending variant order. Its airborne retirement check compares the hitbox with the camera box. The native controller tests padded origin bounds. For example a centered egg 20 pixels left of the camera passes the native horizontal check even though its five-pixel half-width cannot overlap a camera box beginning at that edge.
- EagleShot.OnThink also requires a live player and a nonexploding Eagle. The local egg controller tests neither parent state nor player life. A separate cleanup path could still intervene.
- The mask check models the allocator with uninterrupted requests. Other actor visits, recycled fractions, actual ground correction and host scheduling were not compared in play. Controller timings count eligible updates, independent of pause or skipped scans.
