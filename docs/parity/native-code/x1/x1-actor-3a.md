# X1 — Tombot takeoff, first aim and turning velocity

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage $08 has four direct type 3 Tombot records. Decimal tuples (stage, index, ID, subtype, X, Y) are (8,63,58,0,4974,853), (8,64,58,0,5235,946), (8,67,58,0,5400,941), (8,68,58,0,5558,909). All have match zero and flags four. The Igloo also creates $3A with subtype $12. A first aim that requests a turn leaves X = $2C from the selector service. The unconditional lookup at $83:E5F6 therefore loads direction pair 11, giving horizontal +204 and upward -154 in 8.8 raw units. Later retargets skip the lookup on a turn. The Rev 1 Ride Armor capture below confirms the velocity change.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $3A record, $0E68 + $40 * slot | +$01 | 1 | Even primary byte offset from zero to ten. | `83:E404`, `82:827F`, `83:E4DC`, `83:E5E0`, `83:E607`, `83:E658`, `83:E7C6` |
| Regular $3A record, $0E68 + $40 * slot | +$02 | 1 | Takeoff byte offset, zero, two or four. | `83:E501`, `83:E514`, `83:E526`, `83:E543` |
| Regular $3A record, $0E68 + $40 * slot | +$05 | 2 | Integer X in pixels. Used for unsigned initial facing and the home check. | `83:E483`, `83:E4CA`, `87:A3EE` |
| Regular $3A record, $0E68 + $40 * slot | +$08 | 2 | Integer Y in pixels. Exact subtype $80 clears the high byte. | `83:E45A`, `83:E73B`, `83:E791` |
| Regular $3A record, $0E68 + $40 * slot | +$0B | 1 | Bit 0 directs takeoff, bit 1 skips forcing attribute bit 4, bit 4 chooses immediate takeoff and bit 7 enables a second distance test. | `83:E454`, `83:E45C`, `83:E477`, `83:E48D`, `83:E580`, `87:A40B` |
| Regular $3A record, $0E68 + $40 * slot | +$0F | 1 | Turn marker. Only exact $81 flips facing after an animation advance. | `83:E635`, `83:E637` |
| Regular $3A record, $0E68 + $40 * slot | +$11 | 1 | Live facing is bit 6. It changes on turn completion independently of the initial subtype. | `83:E4A4`, `83:E645`, `83:E64E`, `83:E6A0` |
| Regular $3A record, $0E68 + $40 * slot | +$16 | 1 | Descriptor selector $64. The selection helper multiplies this index by three into X. | `82:828D`, `84:8F0E`, `84:8F1B` |
| Regular $3A record, $0E68 + $40 * slot | +$1A | 2 | Signed 8.8 horizontal speed, added to X. | `83:E4DE`, `83:E505`, `83:E59B`, `83:E67B`, `83:E7BB` |
| Regular $3A record, $0E68 + $40 * slot | +$1C | 2 | Signed 8.8 upward speed, subtracted from Y. | `83:E4C8`, `83:E4E0`, `83:E507`, `83:E68A`, `83:E7C0` |
| Regular $3A record, $0E68 + $40 * slot | +$1E | 2 | Unsigned vertical then horizontal acceleration magnitude bytes in subpixels per visit squared. | `83:E52E`, `83:E54F`, `83:E560`, `83:E5A4` |
| Regular $3A record, $0E68 + $40 * slot | +$20 | 2 | Collision record word in the normal $86 data bank. | `83:E4C3` |
| Regular $3A record, $0E68 + $40 * slot | +$27 | 1 | One initial HP. Survival uses the low seven bits. | `83:E4A8`, `83:E413`, `83:E415` |
| Regular $3A record, $0E68 + $40 * slot | +$33 | 1 | Cached attribute bits 1 through 3 restored after the weapon scan and copied to children. | `83:E46C`, `83:E475`, `83:E42D`, `83:E6D7`, `83:E785` |
| Regular $3A record, $0E68 + $40 * slot | +$34 | 1 | Visit countdown reused for lift, takeoff, braking and pursuit. | `83:E4E7`, `83:E520`, `83:E556`, `83:E5C0`, `83:E614`, `83:E7DE` |
| Regular $3A record, $0E68 + $40 * slot | +$35 | 1 | Independent 44-visit acceleration interval. | `83:E532`, `83:E53B` |
| Regular $3A record, $0E68 + $40 * slot | +$36 | 1 | Original direction code 0 through 31. The unconditional first velocity read does not reload it. | `83:E693`, `83:E695` |
| Regular $3A record, $0E68 + $40 * slot | +$37 | 1 | Pending turn. Later retargets suppress velocity replacement when set. | `83:E4B8`, `83:E601`, `83:E60F`, `83:E61B`, `83:E6AE`, `83:E6C1` |
| Regular $3A record, $0E68 + $40 * slot | +$38 | 1 | Second copy of the unscaled direction code. | `83:E697` |
| Regular $3A record, $0E68 + $40 * slot | +$39 | 1 | Fragment loop index. One selects near, zero far. Exhaustion clears it immediately. | `83:E5EE`, `83:E71E`, `83:E769`, `83:E770` |
| Regular $3A record, $0E68 + $40 * slot | +$3C | 2 | Immutable integer X reference captured before motion. | `83:E4CC`, `83:E7AC` |
| ROM under DBR $86 | $EE37 | 128 | 32 signed horizontal and upward word pairs in four-byte records. At byte offset $2C the pair is 409 and -307 before halving. | `83:E66E`, `83:E67D` |
| Small child, $1928 + $20 * slot | +$0A | 1 | ID $30 for a detached fragment or $31 for dust. | `83:E6D4`, `83:E782` |
| Small child, $1928 + $20 * slot | +$0B | 1 | Near and far selectors six and five respectively, zero for the dust subtype. | `83:E754`, `83:E761`, `83:E78C` |
| Small child, $1928 + $20 * slot | +$1A | 2 | Fragment horizontal speed +128 or -128 subpixels per visit. | `83:E702`, `83:E719` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F967` | `E9 FA` | `80` | `80:FAE9` | `80:D55A` | Regular table word for ID $3A in bank $80. |
| `83:E444` | `50 E4` | `83` | `83:E450` | `83:E406` | Primary offset zero initializes the body. |
| `83:E446` | `F0 E4` | `83` | `83:E4F0` | `83:E406` | Offset two performs ordinary lift. |
| `83:E448` | `14 E5` | `83` | `83:E514` | `83:E406` | Offset four dispatches takeoff. |
| `83:E44A` | `01 E6` | `83` | `83:E601` | `83:E406` | Offset six handles pursuit. |
| `83:E44C` | `31 E6` | `83` | `83:E631` | `83:E406` | Offset eight handles the marker-driven turn. |
| `83:E44E` | `63 E6` | `83` | `83:E663` | `83:E406` | Offset ten moves straight upward. |
| `83:E51A` | `20 E5` | `83` | `83:E520` | `83:E516` | Takeoff offset zero pauses. |
| `83:E51C` | `3B E5` | `83` | `83:E53B` | `83:E516` | Takeoff offset two accelerates. |
| `83:E51E` | `C0 E5` | `83` | `83:E5C0` | `83:E516` | Takeoff offset four brakes and releases fragments. |
| `80:FAEA` | `04 E4 83` | encoded | `83:E404` | `80:FAE9` | Actor $3A entry. |
| `83:E451` | `7D 82 82` | encoded | `82:827D` | `83:E450` | Resolve the regular selector. |
| `83:E57C` | `75 E7` | `83` | `83:E775` | `83:E57B` | Dust request. |
| `83:E5F1` | `C4 E6` | `83` | `83:E6C4` | `83:E5F0` | Fragment attempt loop. |
| `83:E5F4` | `8F E6` | `83` | `83:E68F` | `83:E5F3` | First aim. |
| `83:E5F7` | `6C E6` | `83` | `83:E66C` | `83:E5F6` | First velocity lookup uses the returned X unconditionally. |
| `83:E619` | `8F E6` | `83` | `83:E68F` | `83:E618` | Later retarget. |
| `83:E620` | `6C E6` | `83` | `83:E66C` | `83:E61F` | Later velocity lookup requires no pending turn. |
| `83:E623` | `C9 E7` | `83` | `83:E7C9` | `83:E622` | Recompute the next interval. |
| `83:E62A` | `A4 E7` | `83` | `83:E7A4` | `83:E629` | Check the home limit after motion. |
| `83:E690` | `7C A0 84` | encoded | `84:A07C` | `83:E68F` | Shared 32-direction aim service. |
| `83:E6A9` | `07 8F 84` | encoded | `84:8F07` | `83:E6A8` | Opposing target on the left, changing X. |
| `83:E6BC` | `07 8F 84` | encoded | `84:8F07` | `83:E6BB` | Opposing target on the right, changing X. |
| `83:E6C7` | `D3 82 82` | encoded | `82:82D3` | `83:E6C6` | Allocate small ID $30. |
| `83:E778` | `D3 82 82` | encoded | `82:82D3` | `83:E777` | Allocate small ID $31. |
| `83:E7B4` | `EC A3 87` | encoded | `87:A3EC` | `83:E7B3` | Shared distance comparison. |
| `87:E41D` | `21 83 82` | encoded | `82:8321` | `87:E41C` | Regular-pool allocation by the Igloo. |
| `83:E4C1` | `6A D1` | `86` | `86:D16A` | `83:E4C0` | Immediate pointer stored at actor +$20 for collision testing with DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Normal actor pass. Fifteen $40-byte records start at $0E68.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Select the current record as direct page.
80:D506  16   8   SEP #$30          ; Select byte A and indexes for the actor.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip empty slots.
80:D50C   8   8   JSR $D546         ; Dispatch an occupied record.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at exclusive end $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Regular dispatch restores byte A after the snapshots.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the prior display marker.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $3A to byte offset $74.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use bank-$80 word $F8F3 + $74 = $F967.
```

### 80:FAE9

Regular actor $3A veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE9   8   8   JSL $83E404       ; Call the Tombot controller with D still addressing the actor.
80:FAED   8   8   RTS               ; Return to the regular scheduler.
```

### 83:E404

Dispatch the primary state before testing damage and visibility.

```asm
; Source    M   X   Instruction       Interpretation
83:E404   8   8   LDX $01
83:E406   8   8   JSR ($E444,X)     ; Use the even state as a byte offset in the six-word program-bank table at $83:E444.
83:E409   8   8   LDA $27
83:E40B   8   8   BEQ $83:E433      ; Zero status skips the incoming weapon scan.
83:E40D   8   8   JSL $849B43       ; Check incoming weapons.
83:E411   8   8   BEQ $83:E42D      ; A zero result restores cached attributes.
83:E413   8   8   LDA $27
83:E415   8   8   AND #$7F
83:E417   8   8   BNE $83:E425      ; Nonzero low seven HP bits select the surviving hit response.
83:E419   8   8   JSL $84A4AB       ; Request destruction.
83:E41D   8   8   LDA #$01
83:E41F   8   8   JSL $84A37F       ; Pass one to the additional death service.
83:E423   8   8   BRA $83:E43F      ; Release the body directly.
```

### 83:E425

Surviving hit.

```asm
; Source    M   X   Instruction       Interpretation
83:E425   8   8   LDA #$F1
83:E427   8   8   AND $11
83:E429   8   8   STA $11           ; Clear attribute bits 1 through 3.
83:E42B   8   8   BRA $83:E433      ; Continue to player contact.
```

### 83:E42D

Finish combat and retire a body rejected by the display service.

```asm
; Source    M   X   Instruction       Interpretation
83:E42D   8   8   LDA $33
83:E42F   8   8   ORA $11
83:E431   8   8   STA $11           ; Restore cached attribute bits.
83:E433   8   8   JSL $849B03       ; Test player contact.
83:E437   8   8   JSL $8280B4       ; Camera-relative display service with horizontal and vertical margins 32 and 16.
83:E43B   8   8   LDA $0E
83:E43D   8   8   BNE $83:E443      ; A nonzero display byte retains the record.
83:E43F   8   8   JSL $828398       ; Release the current actor on death or zero display result.
83:E443   8   8   RTL
```

### 83:E450

State $00. Initialize the regular actor and interpret the subtype.

```asm
; Source    M   X   Instruction       Interpretation
83:E450   8   8   JSL $82827D       ; The common initializer selects state $02, clears motion and sets the descriptor byte from the regular actor table.
83:E454   8   8   LDA $0B
83:E456   8   8   CMP #$80
83:E458   8   8   BNE $83:E45C      ; The Y page override tests the whole subtype for equality with $80.
83:E45A   8   8   STZ $09           ; Clear only the high byte of integer Y.
83:E45C   8   8   LDA $0B
83:E45E   8   8   AND #$02
83:E460   8   8   CMP #$02
83:E462   8   8   BEQ $83:E471      ; Bit 1 bypasses the attribute bit-4 set. Generated subtype $12 takes that path.
83:E464   8   8   LDA $11
83:E466   8   8   ORA #$10
83:E468   8   8   STA $11           ; Ordinary subtype zero sets bit 4.
83:E46A   8   8   AND #$0E
83:E46C   8   8   STA $33           ; Preserve bits 1 through 3 for post-hit restoration.
83:E46E   8   8   JMP $E477         ; Join the takeoff-mode test.
```

### 83:E471

Immediate mode can set a rightward preference based on unsigned player X.

```asm
; Source    M   X   Instruction       Interpretation
83:E471   8   8   LDA $11
83:E473   8   8   AND #$0E
83:E475   8   8   STA $33           ; Preserve the same masked attributes without forcing bit 4.
83:E477   8   8   LDA $0B
83:E479   8   8   AND #$10
83:E47B   8   8   BEQ $83:E49A      ; Subtype bit 4 clear bypasses the player comparison.
83:E47D   8   8   REP #$20
83:E47F  16   8   LDA $0BAD
83:E482  16   8   SEC
83:E483  16   8   SBC $05
83:E485  16   8   BCC $83:E492      ; Unsigned player X below actor X preserves the existing direction bit.
83:E487  16   8   SEP #$20
83:E489   8   8   LDA $0B
83:E48B   8   8   ORA #$01
83:E48D   8   8   STA $0B           ; Equality or greater sets subtype bit 0.
83:E48F   8   8   JMP $E49A         ; Join the common facing test.
```

### 83:E492

Commit combat fields, home X and initial lift speed.

```asm
; Source    M   X   Instruction       Interpretation
83:E492  16   8   SEP #$20
83:E494   8   8   LDA $0B
83:E496   8   8   ORA #$00
83:E498   8   8   STA $0B           ; OR with zero leaves a preset rightward bit intact.
83:E49A   8   8   LDA $0B
83:E49C   8   8   AND #$01
83:E49E   8   8   BEQ $83:E4A6      ; Only subtype bit 0 requests that the facing bit be set.
83:E4A0   8   8   LDA #$40
83:E4A2   8   8   ORA $11
83:E4A4   8   8   STA $11           ; Set bit 6 of the live attributes.
83:E4A6   8   8   LDA #$01
83:E4A8   8   8   STA $27           ; Set one HP.
83:E4AA   8   8   LDA #$01
83:E4AC   8   8   STA $28           ; Select resistance row one.
83:E4AE   8   8   LDA #$02
83:E4B0   8   8   STA $26           ; Store two points of contact damage.
83:E4B2   8   8   LDA #$06
83:E4B4   8   8   STA $12           ; Select the initial display path.
83:E4B6   8   8   STZ $35           ; Reset the interval.
83:E4B8   8   8   STZ $37           ; Clear the pending turn.
83:E4BA   8   8   STZ $3B           ; Clear the additional local byte.
83:E4BC   8   8   STZ $39           ; Clear the fragment counter.
83:E4BE   8   8   REP #$20
83:E4C0  16   8   LDA #$D16A
83:E4C3  16   8   STA $20           ; Store the collision pointer. With DBR $86 its centered half extents are 12 by 7.
83:E4C5  16   8   LDA #$0180
83:E4C8  16   8   STA $1C           ; Set upward speed $0180, or 1.5 pixels per moving visit.
83:E4CA  16   8   LDA $05
83:E4CC  16   8   STA $3C           ; Capture the integer home X before motion.
83:E4CE  16   8   SEP #$20
83:E4D0   8   8   LDA $0B
83:E4D2   8   8   AND #$10
83:E4D4   8   8   BEQ $83:E4E5      ; Ordinary placements start with a separate lift.
83:E4D6   8   8   LDA #$02
83:E4D8   8   8   STA $34           ; Immediate takeoff starts with two visits.
83:E4DA   8   8   LDA #$04
83:E4DC   8   8   STA $01           ; Enter state $04 without the lift.
83:E4DE   8   8   STZ $1A           ; Only the horizontal low byte is cleared.
83:E4E0   8   8   STZ $1C           ; Byte STZ turns $0180 into $0100, retaining one pixel per visit of upward speed.
83:E4E2   8   8   JMP $E4E9         ; Skip the ordinary lift counter.
```

### 83:E4E5

Begin the initial selector for either launch path.

```asm
; Source    M   X   Instruction       Interpretation
83:E4E5   8   8   LDA #$10
83:E4E7   8   8   STA $34           ; Ordinary lift gets 16 scheduled visits.
83:E4E9   8   8   LDA #$00
83:E4EB   8   8   JSL $848F07       ; Select animation zero and return without moving.
83:E4EF   8   8   RTS
```

### 83:E4F0

State $02. The ordinary path performs 15 vertical steps.

```asm
; Source    M   X   Instruction       Interpretation
83:E4F0   8   8   DEC $34
83:E4F2   8   8   BEQ $83:E4FB      ; The sixteenth visit reaches zero before moving.
83:E4F4   8   8   JSL $82825D       ; Subtract the upward speed from the 24-bit Y position.
83:E4F8   8   8   JMP $E50F         ; Advance the animation.
```

### 83:E4FB

Finish the ordinary lift.

```asm
; Source    M   X   Instruction       Interpretation
83:E4FB   8   8   LDA #$04
83:E4FD   8   8   STA $01           ; Enter takeoff.
83:E4FF   8   8   LDA #$00
83:E501   8   8   STA $02           ; Reset its substate to zero.
83:E503   8   8   REP #$20
83:E505  16   8   STZ $1A           ; Clear the entire horizontal speed word.
83:E507  16   8   STZ $1C           ; Clear the entire upward speed word here.
83:E509  16   8   SEP #$20
83:E50B   8   8   LDA #$02
83:E50D   8   8   STA $34           ; Start the two-visit pause.
83:E50F   8   8   JSL $848EEA       ; Advance the animation even on the stationary transition visit.
83:E513   8   8   RTS
```

### 83:E514

State $04. Dispatch one of three takeoff substates.

```asm
; Source    M   X   Instruction       Interpretation
83:E514   8   8   LDX $02
83:E516   8   8   JSR ($E51A,X)     ; Use byte offsets zero, two and four in bank $83. The table ends at $E520.
83:E519   8   8   RTS
```

### 83:E520

Takeoff offset zero. Wait two visits without motion.

```asm
; Source    M   X   Instruction       Interpretation
83:E520   8   8   DEC $34
83:E522   8   8   BNE $83:E53A      ; A nonterminal visit also skips animation advancement.
83:E524   8   8   LDA #$02
83:E526   8   8   STA $02           ; Select acceleration.
83:E528   8   8   LDA #$10
83:E52A   8   8   STA $34           ; Start the secondary count at 16.
83:E52C   8   8   LDA #$10
83:E52E   8   8   STA $1F           ; Set horizontal acceleration to 16 subpixels per visit squared.
83:E530   8   8   LDA #$2C
83:E532   8   8   STA $35           ; Set the phase length to 44.
83:E534   8   8   LDA #$01
83:E536   8   8   JSL $848F07       ; Select the takeoff sequence.
83:E53A   8   8   RTS
```

### 83:E53B

Takeoff offset two. End the 44-visit interval before the final motion step.

```asm
; Source    M   X   Instruction       Interpretation
83:E53B   8   8   DEC $35
83:E53D   8   8   BNE $83:E554      ; The first 43 visits continue to the secondary timer.
83:E53F   8   8   SEP #$20
83:E541   8   8   LDA #$04
83:E543   8   8   STA $02           ; Select braking.
83:E545   8   8   LDA #$10
83:E547   8   8   STA $34           ; Set its count to 16.
83:E549   8   8   LDA #$18
83:E54B   8   8   STA $1F           ; Set horizontal braking magnitude to 24.
83:E54D   8   8   LDA #$10
83:E54F   8   8   STA $1E           ; Set vertical braking magnitude to 16.
83:E551   8   8   JMP $E5BB         ; Advance animation without moving.
```

### 83:E554

Latch the secondary counter at one after it first expires.

```asm
; Source    M   X   Instruction       Interpretation
83:E554   8   8   SEP #$20
83:E556   8   8   DEC $34
83:E558   8   8   BNE $83:E56F      ; While nonzero continue directly to the emission test.
83:E55A   8   8   LDA #$01
83:E55C   8   8   STA $34           ; One causes this expiry path to repeat on each later acceleration visit.
83:E55E   8   8   LDA #$08
83:E560   8   8   STA $1E           ; Set upward acceleration to eight.
83:E562   8   8   REP #$20
83:E564  16   8   LDA $1C
83:E566  16   8   CMP #$FF00
83:E569  16   8   BNE $83:E56F      ; Only exact signed speed $FF00 disables that acceleration.
83:E56B  16   8   SEP #$20
83:E56D   8   8   STZ $1E           ; Zero the upward acceleration byte.
```

### 83:E56F

Gate dust allocation and select a speed threshold.

```asm
; Source    M   X   Instruction       Interpretation
83:E56F   8   8   SEP #$20          ; Normalize A after either byte or word comparisons.
83:E571   8   8   LDA $34
83:E573   8   8   CMP #$01
83:E575   8   8   BEQ $83:E57E      ; Remaining count one suppresses dust.
83:E577   8   8   AND #$05
83:E579   8   8   BNE $83:E57E      ; Only 10, 8 and 2 of the descending counts pass the mask $05.
83:E57B   8   8   JSR $E775         ; Attempt one small-pool dust child before integrating motion.
83:E57E   8   8   SEP #$20
83:E580   8   8   LDA $0B
83:E582   8   8   AND #$01
83:E584   8   8   BEQ $83:E591      ; Subtype bit zero chooses between the signed speed thresholds.
83:E586   8   8   REP #$20
83:E588  16   8   LDA #$0200
83:E58B  16   8   STA $0000         ; Rightward limit is positive two pixels per visit.
83:E58E  16   8   JMP $E599         ; Join the exact comparison.
```

### 83:E591

Apply the exact horizontal speed cutoff.

```asm
; Source    M   X   Instruction       Interpretation
83:E591   8   8   REP #$20
83:E593  16   8   LDA #$FE00
83:E596  16   8   STA $0000         ; Leftward limit is negative two pixels per visit.
83:E599  16   8   REP #$20
83:E59B  16   8   LDA $1A
83:E59D  16   8   CMP $0000
83:E5A0  16   8   BNE $83:E5A6      ; An unequal word leaves acceleration unchanged.
83:E5A2  16   8   SEP #$20
83:E5A4   8   8   STZ $1F           ; Zero horizontal acceleration only on equality.
```

### 83:E5A6

Apply signed acceleration before motion.

```asm
; Source    M   X   Instruction       Interpretation
83:E5A6   8   8   SEP #$20          ; Normalize A on both branches of the word comparison.
83:E5A8   8   8   LDA $0B
83:E5AA   8   8   AND #$01
83:E5AC   8   8   BNE $83:E5B5      ; Rightward subtype selects addition on both speed axes.
83:E5AE   8   8   JSL $8281B2       ; Leftward motion subtracts horizontal acceleration and adds upward acceleration.
83:E5B2   8   8   JMP $E5B9         ; Join animation advancement.
```

### 83:E5B5

Rightward acceleration and shared animation advance.

```asm
; Source    M   X   Instruction       Interpretation
83:E5B5   8   8   JSL $8281CF       ; Add both magnitudes before the shared position integrator.
83:E5B9   8   8   SEP #$20
83:E5BB   8   8   JSL $848EEA       ; The interval-expiry path also advances here.
83:E5BF   8   8   RTS
```

### 83:E5C0

Takeoff offset four. Brake for 15 moving visits.

```asm
; Source    M   X   Instruction       Interpretation
83:E5C0   8   8   DEC $34
83:E5C2   8   8   BEQ $83:E5D8      ; The sixteenth visit detaches the fragments instead of moving.
83:E5C4   8   8   LDA $0B
83:E5C6   8   8   AND #$01
83:E5C8   8   8   BNE $83:E5D1      ; Rightward takeoff uses the opposite horizontal correction.
83:E5CA   8   8   JSL $828195       ; Add horizontal magnitude and subtract upward magnitude before integrating.
83:E5CE   8   8   JMP $E600         ; Return without advancing animation.
```

### 83:E5D1

Rightward braking.

```asm
; Source    M   X   Instruction       Interpretation
83:E5D1   8   8   JSL $828174       ; Subtract both magnitudes before integration.
83:E5D5   8   8   JMP $E600         ; Return without an animation step.
```

### 83:E5D8

Release the pieces and apply the first aim. This call sequence differs from later retargets.

```asm
; Source    M   X   Instruction       Interpretation
83:E5D8   8   8   LDA #$03
83:E5DA   8   8   JSL $848F07       ; Select pursuit animation three.
83:E5DE   8   8   LDA #$06
83:E5E0   8   8   STA $01           ; Enter primary state $06.
83:E5E2   8   8   LDA #$00
83:E5E4   8   8   STA $12           ; Reset the display selector.
83:E5E6   8   8   LDA #$10
83:E5E8   8   8   ORA $11
83:E5EA   8   8   STA $11           ; Set attribute bit 4.
83:E5EC   8   8   LDA #$01
83:E5EE   8   8   STA $39           ; Begin with fragment index one.
83:E5F0   8   8   JSR $E6C4         ; Attempt the near fragment first.
83:E5F3   8   8   JSR $E68F         ; Aim and optionally select the turn animation, which can overwrite X.
83:E5F6   8   8   JSR $E66C         ; Apply the velocity pair unconditionally using the returned X register. There is no pending-turn check or reload from +$36.
83:E5F9   8   8   JSR $E7C9         ; Set the next acquisition interval.
83:E5FC   8   8   LDA #$07
83:E5FE   8   8   STA $2C           ; Write seven to the local contact byte and return without motion.
83:E600   8   8   RTS
```

### 83:E601

State $06. A pending turn takes an entire visit.

```asm
; Source    M   X   Instruction       Interpretation
83:E601   8   8   LDA $37
83:E603   8   8   BEQ $83:E614      ; No pending turn permits the retarget countdown.
83:E605   8   8   LDA #$08
83:E607   8   8   STA $01           ; Select the turning state.
83:E609   8   8   LDA #$02
83:E60B   8   8   JSL $848F07       ; Restart selector two.
83:E60F   8   8   STZ $37           ; Consume the pending request.
83:E611   8   8   JMP $E630         ; Return without motion, home check or countdown.
```

### 83:E614

Normal pursuit checks pending status after each new aim.

```asm
; Source    M   X   Instruction       Interpretation
83:E614   8   8   DEC $34
83:E616   8   8   BNE $83:E625      ; A surviving timer integrates the previous velocity.
83:E618   8   8   JSR $E68F         ; Recompute aim.
83:E61B   8   8   LDA $37
83:E61D   8   8   BNE $83:E622      ; When a turn was requested, skip the velocity lookup and keep the old speeds.
83:E61F   8   8   JSR $E66C         ; Only a same-facing retarget applies the selected pair.
83:E622   8   8   JSR $E7C9         ; Reseed the interval even if the pair was skipped.
83:E625   8   8   JSL $82820A       ; Move using signed 8.8 velocities.
83:E629   8   8   JSR $E7A4         ; Check departure after moving.
83:E62C   8   8   JSL $848EEA       ; Advance animation after the check.
83:E630   8   8   RTS
```

### 83:E631

State $08. Advance before testing for exact marker $81.

```asm
; Source    M   X   Instruction       Interpretation
83:E631   8   8   JSL $848EEA       ; Advance the turning selector.
83:E635   8   8   LDA $0F
83:E637   8   8   CMP #$81
83:E639   8   8   BNE $83:E65E      ; Other flag values leave the facing unchanged.
83:E63B   8   8   LDA $11
83:E63D   8   8   AND #$40
83:E63F   8   8   BEQ $83:E64A      ; A clear bit selects the set branch.
83:E641   8   8   LDA $11
83:E643   8   8   AND #$BF
83:E645   8   8   STA $11           ; Clear facing bit 6.
83:E647   8   8   JMP $E650         ; Join the pursuit reset.
```

### 83:E64A

Finish a marked turn and move on every turn visit.

```asm
; Source    M   X   Instruction       Interpretation
83:E64A   8   8   LDA $11
83:E64C   8   8   ORA #$40
83:E64E   8   8   STA $11           ; Set facing bit 6.
83:E650   8   8   LDA #$03
83:E652   8   8   JSL $848F07       ; Resume selector three.
83:E656   8   8   LDA #$06
83:E658   8   8   STA $01           ; Restore state $06.
83:E65A   8   8   LDA #$01
83:E65C   8   8   STA $34           ; Reacquire on the next pursuit visit.
83:E65E   8   8   JSL $82820A       ; Keep moving on the marker visit using the speed retained through the turn.
83:E662   8   8   RTS
```

### 83:E663

State $0A. Straight vertical exit.

```asm
; Source    M   X   Instruction       Interpretation
83:E663   8   8   JSL $82825D       ; Advance only Y.
83:E667   8   8   JSL $848EEA       ; Animate until the outer display gate retires the actor.
83:E66B   8   8   RTS
```

### 83:E66C

Apply a signed velocity pair indexed by the live byte X register.

```asm
; Source    M   X   Instruction       Interpretation
83:E66C   8   8   REP #$20
83:E66E  16   8   LDA $EE37,X       ; Read the horizontal word at $86:EE37 + X. A pending first turn can supply X = $2C from the selector service.
83:E671  16   8   BPL $83:E67A      ; Nonnegative words take the plain right shift.
83:E673  16   8   LSR A
83:E674  16   8   ORA #$F000        ; After LSR, OR $F000 restores the sign for the actual negative table range.
83:E677  16   8   JMP $E67B         ; Join the horizontal store.
```

### 83:E67A

Horizontal store and upward lookup.

```asm
; Source    M   X   Instruction       Interpretation
83:E67A  16   8   LSR A
83:E67B  16   8   STA $1A           ; Commit horizontal speed. At X = $2C this is $00CC.
83:E67D  16   8   LDA $EE39,X       ; Read the second word at $86:EE39 + X.
83:E680  16   8   BPL $83:E689      ; Nonnegative upward speeds use the simple shift.
83:E682  16   8   LSR A
83:E683  16   8   ORA #$F000        ; Restore the high sign bits for negative values.
83:E686  16   8   JMP $E68A         ; Join the upward store.
```

### 83:E689

Commit upward speed and return to byte A.

```asm
; Source    M   X   Instruction       Interpretation
83:E689  16   8   LSR A
83:E68A  16   8   STA $1C           ; At X = $2C the resulting signed word is $FF66, or -154 subpixels per visit.
83:E68C  16   8   SEP #$20
83:E68E   8   8   RTS
```

### 83:E68F

Acquire a 32-way direction and detect an opposing facing.

```asm
; Source    M   X   Instruction       Interpretation
83:E68F   8   8   JSL $84A07C       ; Aim from the actor to the player using integer words and the shared octant lookup.
83:E693   8   8   STA $36           ; Cache the direction index.
83:E695   8   8   LDA $36
83:E697   8   8   STA $38           ; Store a second copy before scaling.
83:E699   8   8   ASL A
83:E69A   8   8   ASL A
83:E69B   8   8   TAX               ; X receives four times the direction, a byte offset from $00 through $7C.
83:E69C   8   8   CMP #$40
83:E69E   8   8   BMI $83:E6B3      ; For the 32 valid directions, offsets below $40 take the right-half branch.
83:E6A0   8   8   LDA $11
83:E6A2   8   8   AND #$40
83:E6A4   8   8   BEQ $83:E6C3      ; Already left-facing preserves X and returns.
83:E6A6   8   8   LDA #$02
83:E6A8   8   8   JSL $848F07       ; Right-facing mismatch selects animation two. The selector service changes X.
83:E6AC   8   8   LDA #$01
83:E6AE   8   8   STA $37           ; Mark the pending turn without restoring X.
83:E6B0   8   8   JMP $E6C3         ; Return to the caller.
```

### 83:E6B3

Right-half target.

```asm
; Source    M   X   Instruction       Interpretation
83:E6B3   8   8   LDA $11
83:E6B5   8   8   AND #$40
83:E6B7   8   8   BNE $83:E6C3      ; Already right-facing preserves the direction offset.
83:E6B9   8   8   LDA #$02
83:E6BB   8   8   JSL $848F07       ; Left-facing mismatch invokes the same X-changing selector.
83:E6BF   8   8   LDA #$01
83:E6C1   8   8   STA $37           ; Request the turn and return with the selector service index.
83:E6C3   8   8   RTS
```

### 83:E6C4

Allocate small ID $30 fragments. An exhausted first attempt ends the entire loop.

```asm
; Source    M   X   Instruction       Interpretation
83:E6C4   8   8   REP #$10          ; Widen indexes for WRAM record addresses.
83:E6C6   8  16   JSL $8282D3       ; Search the 31 records of stride $20 starting at $1928. The allocator returns M8/X16.
83:E6CA   8  16   BEQ $83:E6CF      ; Z set identifies a free header.
83:E6CC   8  16   JMP $E770         ; Allocation failure skips any remaining attempts.
```

### 83:E6CF

Publish a fragment and choose its speed from live facing.

```asm
; Source    M   X   Instruction       Interpretation
83:E6CF   8  16   INC $0000,X       ; Mark the free slot occupied.
83:E6D2   8  16   LDA #$30
83:E6D4   8  16   STA $000A,X       ; Assign small ID $30.
83:E6D7   8  16   LDA $33
83:E6D9   8  16   ORA $11
83:E6DB   8  16   STA $0011,X       ; Merge cached attribute bits into the child.
83:E6DE   8  16   LDA $18
83:E6E0   8  16   STA $0018,X       ; Copy the parent presentation byte.
83:E6E3   8  16   LDA $16
83:E6E5   8  16   STA $0016,X       ; Copy the descriptor selector.
83:E6E8   8  16   STZ $0002,X       ; Clear the child lifetime byte. Its first decrement wraps to 255.
83:E6EB   8  16   LDA $11
83:E6ED   8  16   AND #$40
83:E6EF   8  16   BEQ $83:E708      ; Facing bit 6 clear selects negative travel.
83:E6F1   8  16   REP #$20
83:E6F3  16  16   LDA #$FFF7
83:E6F6  16  16   STA $0000         ; Store -9 for the far subtraction.
83:E6F9  16  16   LDA #$FFFF
83:E6FC  16  16   STA $0002         ; Store -1 for the near subtraction.
83:E6FF  16  16   LDA #$0080
83:E702  16  16   STA $001A,X       ; Write horizontal speed +128 subpixels.
83:E705  16  16   JMP $E71C         ; Join the fragment switch.
```

### 83:E708

Left-facing offsets and far-fragment placement.

```asm
; Source    M   X   Instruction       Interpretation
83:E708   8  16   REP #$20
83:E70A  16  16   LDA #$0009
83:E70D  16  16   STA $0000         ; Store positive nine for subtraction.
83:E710  16  16   LDA #$0001
83:E713  16  16   STA $0002         ; Store positive one.
83:E716  16  16   LDA #$FF80
83:E719  16  16   STA $001A,X       ; Write speed -128 subpixels.
83:E71C  16  16   SEP #$20
83:E71E   8  16   LDA $39
83:E720   8  16   BNE $83:E730      ; Nonzero index selects the near placement.
83:E722   8  16   REP #$20
83:E724  16  16   LDA $05
83:E726  16  16   SEC
83:E727  16  16   SBC $0000
83:E72A  16  16   STA $0005,X       ; Write parent X plus or minus nine.
83:E72D  16  16   JMP $E73B         ; Join vertical placement.
```

### 83:E730

Near placement and shared physics.

```asm
; Source    M   X   Instruction       Interpretation
83:E730   8  16   REP #$20
83:E732  16  16   LDA $05
83:E734  16  16   SEC
83:E735  16  16   SBC $0002
83:E738  16  16   STA $0005,X       ; Write parent X plus or minus one.
83:E73B  16  16   LDA $08
83:E73D  16  16   CLC
83:E73E  16  16   ADC #$0009
83:E741  16  16   STA $0008,X       ; Both children begin nine pixels below integer parent Y.
83:E744  16  16   STZ $001C,X       ; Clear the full initial upward speed.
83:E747  16  16   SEP #$20
83:E749   8  16   LDA #$30
83:E74B   8  16   STA $001E,X       ; Set acceleration magnitude $30.
83:E74E   8  16   LDA $39
83:E750   8  16   BEQ $83:E75F      ; Index zero selects the far child attributes.
83:E752   8  16   LDA #$06
83:E754   8  16   STA $000B,X       ; Near selector six.
83:E757   8  16   LDA #$06
83:E759   8  16   STA $0012,X       ; Near display selector six.
83:E75C   8  16   JMP $E769         ; Advance the shared loop.
```

### 83:E75F

Far fragment and iteration control.

```asm
; Source    M   X   Instruction       Interpretation
83:E75F   8  16   LDA #$05
83:E761   8  16   STA $000B,X       ; Far selector five.
83:E764   8  16   LDA #$04
83:E766   8  16   STA $0012,X       ; Far display selector four.
83:E769   8  16   DEC $39           ; Decrement the parent index only after success.
83:E76B   8  16   BMI $83:E770      ; A transition from zero to $FF ends the loop.
83:E76D   8  16   JMP $E6C6         ; Only a successful near allocation reaches the second request.
```

### 83:E770

Common fragment exit.

```asm
; Source    M   X   Instruction       Interpretation
83:E770   8  16   STZ $39           ; Reset the parent index on success or failure.
83:E772   8  16   SEP #$10          ; Restore byte indexes.
83:E774   8   8   RTS
```

### 83:E775

One dust request per qualifying acceleration visit.

```asm
; Source    M   X   Instruction       Interpretation
83:E775   8   8   REP #$10          ; Use word indexes for the small record address.
83:E777   8  16   JSL $8282D3       ; Use the same allocator as the fragments.
83:E77B   8  16   BNE $83:E7A1      ; Exhaustion skips this single dust request.
83:E77D   8  16   INC $0000,X       ; Activate the record.
83:E780   8  16   LDA #$31
83:E782   8  16   STA $000A,X       ; Select small ID $31.
83:E785   8  16   LDA $33
83:E787   8  16   ORA $11
83:E789   8  16   STA $0011,X       ; Merge parent attribute bits.
83:E78C   8  16   STZ $000B,X       ; Choose subtype zero.
83:E78F   8  16   REP #$20
83:E791  16  16   LDA $08
83:E793  16  16   CLC
83:E794  16  16   ADC #$000B
83:E797  16  16   STA $0008,X       ; Place at integer Y plus eleven.
83:E79A  16  16   LDA $05
83:E79C  16  16   STA $0005,X       ; Copy the parent integer X.
83:E79F  16  16   SEP #$20
83:E7A1   8  16   SEP #$10          ; Return with byte indexes.
83:E7A3   8   8   RTS
```

### 83:E7A4

Set up the post-motion home check.

```asm
; Source    M   X   Instruction       Interpretation
83:E7A4   8   8   REP #$20
83:E7A6  16   8   LDA #$0128
83:E7A9  16   8   STA $0000         ; Write the horizontal threshold 296 pixels.
83:E7AC  16   8   LDA $3C
83:E7AE  16   8   STA $0002         ; Copy home X. This caller does not supply the optional Y arguments.
83:E7B1  16   8   SEP #$20
83:E7B3   8   8   JSL $87A3EC       ; Compare distances and return a byte result.
83:E7B7   8   8   BEQ $83:E7C8      ; Zero continues pursuit.
83:E7B9   8   8   REP #$20
83:E7BB  16   8   STZ $1A           ; Clear horizontal speed.
83:E7BD  16   8   LDA #$0100
83:E7C0  16   8   STA $1C           ; Select upward speed one pixel per visit.
83:E7C2  16   8   SEP #$20
83:E7C4   8   8   LDA #$0A
83:E7C6   8   8   STA $01           ; Commit the vertical departure state.
83:E7C8   8   8   RTS
```

### 83:E7C9

Derive retarget spacing from the actual slot and global counter.

```asm
; Source    M   X   Instruction       Interpretation
83:E7C9   8   8   REP #$20
83:E7CB  16   8   TDC               ; Read D, the regular slot address.
83:E7CC  16   8   LSR A             ; Five shifts divide it by 32, so adjacent regular slots differ by two.
83:E7CD  16   8   LSR A
83:E7CE  16   8   LSR A
83:E7CF  16   8   LSR A
83:E7D0  16   8   LSR A
83:E7D1  16   8   CLC
83:E7D2  16   8   ADC $0B9C         ; Add the global frame counter word.
83:E7D5  16   8   AND #$0007        ; Keep only the low three bits.
83:E7D8  16   8   CLC
83:E7D9  16   8   ADC #$0020        ; Add 32 for a range from 32 through 39 visits.
83:E7DC  16   8   SEP #$20
83:E7DE   8   8   STA $34           ; Write the byte countdown without requesting random data.
83:E7E0   8   8   RTS
```

### 82:827D

Establish the selector used by Tombot before following X through the animation service.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Enter state two by default.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Write the base control value.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX               ; Compute ($3A - 1) * 2 = $72.
82:828A   8   8   LDA $A5E4,X       ; The record at $86:A656 starts with $64 under DBR $86.
82:828D   8   8   STA $16           ; Store this selector in +$16.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Cache the first presentation byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Cache the initial attributes.
82:829F   8   8   STZ $30           ; Clear the incoming shot exclusion.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Zero both speed words and both acceleration bytes.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:8F07

Track the register side effect of selecting a turn. The routine saves status and bank, with no push or pull of X.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30          ; Use wide A and indexes.
84:8F0B  16  16   STA $000E         ; Save the requested sequence in scratch.
84:8F0E  16  16   LDA $16           ; Read the descriptor and mask to +$16.
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Remember the zero-extended selector.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Add the selector to twice itself.
84:8F1B  16  16   TAX               ; X becomes three times $64 = $012C.
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14           ; Cache the directory word.
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Switch to the selected data bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY               ; Y, rather than X, selects the requested sequence word.
84:8F34  16  16   LDA ($14),Y
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Store the sequence pointer.
84:8F3A  16  16   SEP #$30          ; Narrow indexes. The upper byte of X is cleared, leaving $2C.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Write the initial sequence countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the current marker.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Write the sequence entry selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Mark the new entry.
84:8F4F   8   8   PLB               ; Restore the data bank.
84:8F50   8   8   PLP               ; Restore status without reloading X.
```

### 84:8F51

Return to the reviewed byte-width caller.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; X still holds $2C at the turn-request continuation.
```

### 87:A3EC

Unsigned horizontal distance helper.

```asm
; Source    M   X   Instruction       Interpretation
87:A3EC   8   8   REP #$20
87:A3EE  16   8   LDA $05
87:A3F0  16   8   SEC
87:A3F1  16   8   SBC $0002         ; Subtract the supplied home word from integer X.
87:A3F4  16   8   BCC $87:A3FE      ; Borrow, rather than the sign bit, selects negation.
87:A3F6  16   8   CMP $0000
87:A3F9  16   8   BCS $87:A433      ; Distance greater than or equal to the supplied threshold returns one.
87:A3FB  16   8   JMP $A409         ; Continue to the optional second axis.
```

### 87:A3FE

Negative difference and optional subtype bit-7 test.

```asm
; Source    M   X   Instruction       Interpretation
87:A3FE  16   8   REP #$20
87:A400  16   8   EOR #$FFFF
87:A403  16   8   INC A             ; Take the magnitude after a borrow.
87:A404  16   8   CMP $0000
87:A407  16   8   BCS $87:A433      ; The negative side also includes the threshold itself.
87:A409  16   8   SEP #$20
87:A40B   8   8   LDA $0B
87:A40D   8   8   AND #$80
87:A40F   8   8   BEQ $87:A42E      ; All four direct placements have bit 7 clear. Return zero when inside the horizontal limit.
87:A411   8   8   REP #$20
87:A413  16   8   LDA $08
87:A415  16   8   SEC
87:A416  16   8   SBC $0008         ; Bit 7 set uses absolute scratch $0008 as the vertical reference.
87:A419  16   8   BCC $87:A423      ; A borrow selects the opposite vertical difference.
87:A41B  16   8   CMP $0004
87:A41E  16   8   BCS $87:A433      ; Compare against $0004 for the optional vertical threshold.
87:A420  16   8   JMP $A42E         ; Inside the limit returns zero.
```

### 87:A423

Vertical difference after a borrow.

```asm
; Source    M   X   Instruction       Interpretation
87:A423  16   8   REP #$20
87:A425  16   8   EOR #$FFFF
87:A428  16   8   INC A
87:A429  16   8   CMP $0004
87:A42C  16   8   BCS $87:A433      ; An absolute vertical difference at least the threshold returns one.
```

### 87:A42E

Return inside the limit.

```asm
; Source    M   X   Instruction       Interpretation
87:A42E   8   8   SEP #$20          ; Force byte A on both the horizontal-only and two-axis paths.
87:A430   8   8   LDA #$00
87:A432   8   8   RTL
```

### 87:A433

Return outside the limit.

```asm
; Source    M   X   Instruction       Interpretation
87:A433  16   8   SEP #$20
87:A435   8   8   LDA #$01          ; One causes the transition to state $0A.
87:A437   8   8   RTL
```

### 87:E41C

Dynamic Igloo route into $3A. The preceding count helper at $84:A1D0 exits with both widths at eight bits.

```asm
; Source    M   X   Instruction       Interpretation
87:E41C   8   8   JSL $828321       ; Request a common actor. Both exits of $82:8321 return M8/X16.
```

### 87:E420

Publish the Igloo child on successful regular allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:E420   8  16   BNE $87:E443      ; Failure skips publication.
87:E422   8  16   REP #$20
87:E424  16  16   LDA $05
87:E426  16  16   STA $0005,X       ; Copy the generator integer X.
87:E429  16  16   LDA $08
87:E42B  16  16   CLC
87:E42C  16  16   ADC #$0026
87:E42F  16  16   STA $0008,X       ; Set the generated Y to the generator integer Y plus 38.
87:E432  16  16   SEP #$20
87:E434   8  16   LDA #$3A
87:E436   8  16   STA $000A,X       ; Assign regular ID $3A.
87:E439   8  16   INC $0000,X       ; Activate the new slot.
87:E43C   8  16   LDA $0B
87:E43E   8  16   LDA #$12          ; The immediate $12 replaces the previous parameter load.
87:E440   8  16   STA $000B,X       ; Generated actors enter the immediate takeoff path.
87:E443   8  16   SEP #$30          ; Restore byte widths.
87:E445   8   8   RTS
```

## Sources

- `docs/enemies/native/tombot-controller.md`
- `docs/enemies/native/tombot-source.json`
- `docs/enemies/native/igloo-spawner-controller.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Tombot/Tombot.cs`
- `XSharpShared/Engine/Enemies/X1/X1TombotControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1TombotData.g.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X1TombotControlTests.cs`

## Rev 1 ride capture

The [ride trace](../../penguin-stage-ride-armor/README.md) also covers
the first direct placement. Its $0F68 record is initialized on input 98.
At 180 the saved angle at +$36 is 4, +$37 requests a turn, and the
horizontal and upward words are 204 and −154. This is pair 11.
$83:E68F calls $84:8F07 with selector 2 when the target changes side.
That service uses the three-byte assembly index at $84:8F1B. For
assembly $64 the index is $012C. $84:8F3A selects eight-bit indices,
so X is $2C when $83:E5F6 calls $E66C. The subsequent turn retains
that velocity while the target angle remains intact.

The turn finishes at 197. On 198 a new aim chooses direction 4 and
uses the two +180 words. The +$34 timer is 32 on 180 and 33 on 198,
matching $83:E7C9 with direct page $0F68 and logic counters 61 and 78.
The controller regression supplies the captured target and update
cadence for isolated testing. The engine uses its own X1 logic clock
and the assigned native slot. Manually created enemies without a native
slot retain an index-based fallback.

## Open questions

- The native fragment loop exits on first allocation failure. The managed controller emits both callbacks independently. When no slot frees between attempts the resulting child count can still agree.
- Home distance uses unsigned subtraction and borrow. The managed signed-short difference can differ across the 16-bit wrap. For X = 0 and home = 65535 the native magnitude is 65535 while signed-short wrapping gives one. No reviewed placement establishes that boundary in play. The optional bit-7 Y test depends on scratch words not set by this caller.
- The Rev 1 capture covers the first direct placement. Other subtype, pool pressure and scheduling combinations remain unverified.
