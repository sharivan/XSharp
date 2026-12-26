# X1 — Mega Tortoise side checks, launch markers and bomb lifecycle

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Directory $80:F8F3 maps $5B to $80:FB8E and $87:EBFE. The catalog, BaseEngine route and signed hitboxes support Mega Tortoise. All 15 type 3 placements have matching original_object rows. Eleven use subtype $01, three use $40 and one uses $00. Bit 0 can reject activation when the player is already to the right. A 40-visit delay leads to a facing test, with failed attempts retried every visit. The separate 48-visit phase requires sustained facing. A positive sequence flag in state six requests projectile $25, then a separate effect. The bomb samples the player's integer X on its own initialization, changes trajectory when vertical speed turns negative and ultimately requests actor $4A. No persistent owner pointer is installed by the launch routine.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $5B | +$01 | 1 | Even state offset 0, 2, 4 or 6 in the $EC32 directory. | `87:EC02`, `87:EC7C`, `87:ECA3`, `87:ECC3`, `87:ECD4`, `87:ECEC` |
| Actor $5B | +$02 | 1 | First-visit latch for the 40- and 48-count timers. | `87:EC89`, `87:ECA5`, `87:ECB0`, `87:ECEE` |
| Actor $5B | +$0B | 1 | Placement subtype. Bit 0 restricts admission. The whole byte is ORed into +$11. | `87:EC3A`, `87:EC55`, `87:EC57` |
| Actor $5B | +$0F | 1 | Current sequence flag. Negative ends state six, zero waits and positive attempts a launch. | `87:ECDD`, `87:ED16`, `87:ED1A`, `84:8F44` |
| Actor $5B | +$11 | 1 | Bit 6 selects the right side when set and mirrors the marker mapping. | `87:EC57`, `87:ED0B`, `87:ED7B` |
| Actor $5B | +$20 | 2 | Data-bank hitbox offset $D4DD. | `87:EC70` |
| Actor $5B | +$26 | 1 | Body contact damage four. | `87:EC61` |
| Actor $5B | +$27 | 1 | Body health sixteen. | `87:EC65` |
| Actor $5B | +$34 | 1 | Unsigned countdown. A failed side check after the initial 40 visits resets it to one. | `87:EC8D`, `87:EC8F`, `87:EC98`, `87:ECB4`, `87:ECC8` |
| Actor $5B | +$35 | 1 | Flag bits 1 through 3 cached on initialization and reapplied to the actor and both children. | `87:EC5D`, `87:EBFE`, `87:ED0D`, `87:ED55` |
| Actor $5B | +$36 | 2 | Saved integer bomb X, used when the companion effect is allocated. | `87:ED2E`, `87:ED5C` |
| Actor $5B | +$38 | 2 | Saved integer bomb Y at body Y minus 28 pixels. | `87:ED39`, `87:ED61` |
| Low WRAM | $0BAD | 2 | Player integer X sampled separately for admission, facing and initial bomb velocity. | `87:EC45`, `87:ED73`, `83:AD8F` |
| Projectile $25 | +$01 | 1 | Offset 0 initializes, 2 flies and 4 releases before the explosion attempt. | `83:AD4B`, `83:AD69`, `83:ADBF`, `83:AE31` |
| Projectile $25 | +$02 | 1 | Flight offset 0 for ascent, 2 for intermediate motion, 4 for descent. | `83:ADCC`, `83:ADEB`, `83:AE0F` |
| Projectile $25 | +$05 | 2 | Integer X at body X plus or minus seven. Earlier fractional byte is not overwritten. | `87:ED30`, `83:AD93` |
| Projectile $25 | +$08 | 2 | Integer launch Y with a three-pixel upward correction at the final transition. | `87:ED3B`, `83:AE09` |
| Projectile $25 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Zeroed at the start of constant descent. | `83:AD98`, `83:ADFC` |
| Projectile $25 | +$1C | 2 | Signed upward velocity in 1/256 pixel units, initially +1542 and later -384. | `83:AD9D`, `83:ADDD`, `83:AE01` |
| Projectile $25 | +$1E | 1 | Downward acceleration of 68 per integrated flight visit. | `83:ADAB`, `83:ADD7` |
| Projectile $25 | +$20 | 2 | Data-bank hitbox offset $C3BB. | `83:AD8D` |
| Projectile $25 | +$26 | 1 | Contact damage is already three during flight. | `83:ADAF` |
| Actor $4A | +$0F | 1 | Prior sequence flags. Bit 7 releases before bit 0 enables contact. | `87:C747`, `87:C749`, `87:C74F` |
| Actor $4A | +$20 | 2 | Separate explosion bounds offset $D2F5. | `87:C744` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Regular hostile projectile traversal. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Main actor walk. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Snapshot integer coordinates and dispatch the current actor. |
| `80:F9A9` | `8E FB` | `80` | `80:FB8E` | `80:D55A` | Word at $F8F3 + 2*$5B in bank $80. |
| `80:F987` | `39 FB` | `80` | `80:FB39` | `80:D55A` | The later explosion is actor $4A in this same table. |
| `80:FB8F` | `FE EB 87` | encoded | `87:EBFE` | `80:FB8E` | Long operand of the verified selector $5B bridge. |
| `87:EC32` | `3A EC` | `87` | `87:EC3A` | `87:EC04` | State zero performs the admission test and initialization. |
| `87:EC34` | `81 EC` | `87` | `87:EC81` | `87:EC04` | State two waits 40 visits. |
| `87:EC36` | `A8 EC` | `87` | `87:ECA8` | `87:EC04` | State four checks facing for 48 visits. |
| `87:EC38` | `D9 EC` | `87` | `87:ECD9` | `87:EC04` | State six consumes sequence flags. |
| `87:EC08` | `43 9B 84` | encoded | `84:9B43` | `87:EC07` | Common player-weapon collision service. |
| `87:EC1A` | `98 83 82` | encoded | `82:8398` | `87:EC19` | Clear the activity, state and eligibility words. |
| `87:EC26` | `8F 80 82` | encoded | `82:808F` | `87:EC25` | Accept unsigned X minus camera X plus 96 below 448 and Y minus camera Y plus 80 below 384. |
| `87:EC2F` | `87 83 82` | encoded | `82:8387` | `87:EC2E` | Clear placement marker and free this slot. |
| `87:EC4C` | `87 83 82` | encoded | `82:8387` | `87:EC4B` | Release a rejected spawn with placement-marker handling. |
| `87:EC52` | `7D 82 82` | encoded | `82:827D` | `87:EC51` | Family setup reads the pair at $86:A5E4 + 2*($5B-1) = $86:A698, then loads initial flags through its second byte. |
| `87:EC94` | `71 ED` | `87` | `87:ED71` | `87:EC93` | Facing test after the initial delay. |
| `87:ECB7` | `71 ED` | `87` | `87:ED71` | `87:ECB6` | Facing test during the sustained phase. |
| `87:ECDA` | `EA 8E 84` | encoded | `84:8EEA` | `87:ECD9` | Advance sequence duration before testing +$0F. |
| `87:ECF4` | `58 83 82` | encoded | `82:8358` | `87:ECF3` | First free 64-byte hostile record in [$1428,$1628), eight slots. |
| `87:ED41` | `D3 82 82` | encoded | `82:82D3` | `87:ED40` | First free 32-byte effect in [$1928,$1D08), 31 slots. |
| `80:F7DD` | `AD F8` | `80` | `80:F8AD` | `80:D4FD` | Projectile $25 selects offset $4A in the hostile family table. |
| `80:F8AE` | `4B AD 83` | encoded | `83:AD4B` | `80:F8AD` | Bomb controller. |
| `83:AD82` | `88 AD` | `83` | `83:AD88` | `83:AD4D` | Offset zero initializes the bomb. |
| `83:AD84` | `CC AD` | `83` | `83:ADCC` | `83:AD4D` | Offset two dispatches flight phases. |
| `83:AD86` | `36 AE` | `83` | `83:AE36` | `83:AD4D` | Offset four releases and attempts the explosion. |
| `83:AD7F` | `A3 83 82` | encoded | `82:83A3` | `83:AD7E` | Clear projectile activity, state, eligibility and +$2C words. |
| `83:ADD1` | `D7 AD` | `83` | `83:ADD7` | `83:ADCE` | Offset zero accelerates until the upward speed becomes negative. |
| `83:ADD3` | `F0 AD` | `83` | `83:ADF0` | `83:ADCE` | Offset two waits on the previous sequence flag. |
| `83:ADD5` | `1D AE` | `83` | `83:AE1D` | `83:ADCE` | Offset four descends and tests the floor. |
| `83:ADD8` | `E8 81 82` | encoded | `82:81E8` | `83:ADD7` | Vertical acceleration and fixed-point movement. |
| `83:AE37` | `A3 83 82` | encoded | `82:83A3` | `83:AE36` | Projectile-specific release. |
| `83:AE3B` | `45 A4 84` | encoded | `84:A445` | `83:AE3A` | Deferred explosion producer. |
| `84:A446` | `21 83 82` | encoded | `82:8321` | `84:A445` | Main actor allocation, distinct from the shot bank. |
| `80:FB3A` | `0A C7 87` | encoded | `87:C70A` | `80:FB39` | Explosion entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal reset data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB installs $86 from the pushed byte. Data-bank offsets below assume this mapping.
```

### 80:D257

Ordinary hostile projectile traversal precedes actor updates.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Scan eight $40-byte records from $1428 to below $1628. A later actor emission misses this pass.
```

### 80:D271

Ordinary actor traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Run the regular actor bank. Activation and restricted passes remain separate conditions.
```

### 80:D500

Fifteen actor slots are visited in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First slot starts at $0E68.
80:D505  16   8   TCD               ; Point D at the actor.
80:D506  16   8   SEP #$30          ; Reset both widths before reading activity.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a vacant record.
80:D50C   8   8   JSR $D546         ; Dispatch a nonzero record.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Add $40 bytes to the direct-page address.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at the exclusive end $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Actor family dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20          ; Resume byte reads and keep byte indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear eligibility bit 7 before the controller runs.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the family byte. $5B produces offset $B6.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the target word from the program bank, without a local range check.
```

### 80:FB8E

Type 3 $5B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB8E   8   8   JSL $87EBFE       ; Call with byte registers and D set to the actor.
80:FB92   8   8   RTS               ; Return to the actor traversal.
```

### 87:EBFE

Parent state dispatch precedes the player-weapon response.

```asm
; Source    M   X   Instruction       Interpretation
87:EBFE   8   8   LDA $35
87:EC00   8   8   TSB $11           ; Restore the cached flag mask to +$11.
87:EC02   8   8   LDX $01
87:EC04   8   8   JSR ($EC32,X)     ; Use the even byte at +$01 as a byte offset into four bank $87 words.
87:EC07   8   8   JSL $849B43       ; Process incoming hits after the state routine returns.
87:EC0B   8   8   BEQ $87:EC21      ; Zero skips the flag clear.
87:EC0D   8   8   BPL $87:EC1D      ; A positive result suppresses the cached bits for this visit.
87:EC0F   8   8   JSL $84A4AB       ; A negative result runs the first destruction service.
87:EC13   8   8   LDA #$01
87:EC15   8   8   JSL $84A37F       ; Request the second service with argument one.
87:EC19   8   8   JML $828398       ; Release directly rather than clearing the placement byte through $82:8387.
```

### 87:EC1D

Surviving body checks contact, then camera eligibility.

```asm
; Source    M   X   Instruction       Interpretation
87:EC1D   8   8   LDA #$0E
87:EC1F   8   8   TRB $11           ; Clear bits 1 through 3 of +$11.
87:EC21   8   8   JSL $849B03       ; Check outgoing contact independently of the subsequent camera test.
87:EC25   8   8   JSL $82808F       ; Use the extended camera test at $82:808F.
87:EC29   8   8   LDA $0E
87:EC2B   8   8   BEQ $87:EC2E      ; Zero eligibility releases the actor and clears its placement marker.
87:EC2D   8   8   RTL
```

### 87:EC2E

Out-of-range release.

```asm
; Source    M   X   Instruction       Interpretation
87:EC2E   8   8   JML $828387       ; The release helper clears the addressed placement byte when +$0C is nonzero.
```

### 87:EC3A

Subtype bit 0 can reject the placement before common initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:EC3A   8   8   LDA $0B
87:EC3C   8   8   AND #$01
87:EC3E   8   8   BEQ $87:EC4F      ; A clear bit bypasses the X test.
87:EC40   8   8   REP #$20
87:EC42  16   8   LDA $05
87:EC44  16   8   SEC
87:EC45  16   8   SBC $0BAD         ; Subtract player integer X from actor X as an unsigned word comparison.
87:EC48  16   8   BCS $87:EC4F      ; Actor X greater than or equal to player X is accepted.
87:EC4A  16   8   PLA               ; With M16 a single PLA discards the return word pushed by the state JSR.
87:EC4B  16   8   JML $828387       ; Reject actor X less than player X. Release returns directly to the bridge.
```

### 87:EC4F

Initialize an accepted body.

```asm
; Source    M   X   Instruction       Interpretation
87:EC4F  16   8   SEP #$20          ; The bit-clear path can arrive with M8. Both paths leave this instruction in M8.
87:EC51   8   8   JSL $82827D       ; Common setup loads resource fields and base flags before the subtype is applied.
87:EC55   8   8   LDA $0B
87:EC57   8   8   TSB $11           ; OR the complete subtype into +$11. Subtype $40 sets facing bit 6. Other subtypes do not force it clear.
87:EC59   8   8   LDA $11
87:EC5B   8   8   AND #$0E
87:EC5D   8   8   STA $35           ; Cache bits 1 through 3 for future visits.
87:EC5F   8   8   LDA #$04
87:EC61   8   8   STA $26           ; Store contact damage four.
87:EC63   8   8   LDA #$10
87:EC65   8   8   STA $27           ; Store health sixteen.
87:EC67   8   8   LDA #$06
87:EC69   8   8   STA $12           ; Set the queue selector to six.
87:EC6B   8   8   REP #$20
87:EC6D  16   8   LDA #$D4DD
87:EC70  16   8   STA $20           ; Bounds offset $D4DD resolves under DBR $86 to center (0,-1) and half-extents (30,16).
87:EC72  16   8   SEP #$20
87:EC74   8   8   LDA #$00
87:EC76   8   8   JSL $848F07       ; Initialize sequence zero.
87:EC7A   8   8   LDA #$02
87:EC7C   8   8   STA $01           ; Enter state two.
87:EC7E   8   8   STZ $02           ; Reset the first-visit flag.
87:EC80   8   8   RTS
```

### 87:EC81

Delay the first facing check, then retry each visit.

```asm
; Source    M   X   Instruction       Interpretation
87:EC81   8   8   JSL $848EEA       ; Advance the sequence at the start of the visit.
87:EC85   8   8   LDA $02
87:EC87   8   8   BNE $87:EC8F      ; Skip setup on later visits.
87:EC89   8   8   INC $02           ; Mark this phase initialized.
87:EC8B   8   8   LDA #$28
87:EC8D   8   8   STA $34           ; Load 40 only on the first visit.
87:EC8F   8   8   DEC $34           ; Decrement immediately, including the first visit.
87:EC91   8   8   BNE $87:ECA7      ; Test the player side only at zero.
87:EC93   8   8   JSR $ED71         ; Return N clear for the accepted side.
87:EC96   8   8   BPL $87:EC9B      ; Advance on an accepted side.
87:EC98   8   8   INC $34           ; A failed test restores the timer from zero to one for the next visit.
87:EC9A   8   8   RTS
```

### 87:EC9B

Open the first sequence phase.

```asm
; Source    M   X   Instruction       Interpretation
87:EC9B   8   8   LDA #$01
87:EC9D   8   8   JSL $848F07       ; Select sequence one.
87:ECA1   8   8   LDA #$06
87:ECA3   8   8   STA $01           ; Enter flag-driven state six.
87:ECA5   8   8   STZ $02           ; Reset the phase marker.
87:ECA7   8   8   RTS
```

### 87:ECA8

Second waiting phase requires sustained facing.

```asm
; Source    M   X   Instruction       Interpretation
87:ECA8   8   8   JSL $848EEA       ; Advance the sequence first.
87:ECAC   8   8   LDA $02
87:ECAE   8   8   BNE $87:ECB6      ; Skip timer setup once initialized.
87:ECB0   8   8   INC $02           ; Mark the first visit.
87:ECB2   8   8   LDA #$30
87:ECB4   8   8   STA $34           ; Set 48 visits.
87:ECB6   8   8   JSR $ED71         ; Check facing on every visit before decrement.
87:ECB9   8   8   BPL $87:ECC8      ; N clear permits the countdown.
87:ECBB   8   8   LDA #$00
87:ECBD   8   8   JSL $848F07       ; Wrong side restarts sequence zero.
87:ECC1   8   8   LDA #$02
87:ECC3   8   8   STA $01           ; Select the original 40-visit phase.
87:ECC5   8   8   STZ $02           ; Require a fresh initialization next visit.
87:ECC7   8   8   RTS
```

### 87:ECC8

Each accepted visit consumes one count.

```asm
; Source    M   X   Instruction       Interpretation
87:ECC8   8   8   DEC $34
87:ECCA   8   8   BNE $87:ECD8      ; Wait while the decremented count is nonzero.
87:ECCC   8   8   LDA #$02
87:ECCE   8   8   JSL $848F07       ; At zero select sequence two.
87:ECD2   8   8   LDA #$06
87:ECD4   8   8   STA $01           ; Enter state six.
87:ECD6   8   8   STZ $02           ; Reset the phase marker.
87:ECD8   8   8   RTS
```

### 87:ECD9

Advance before interpreting the current flag byte.

```asm
; Source    M   X   Instruction       Interpretation
87:ECD9   8   8   JSL $848EEA       ; The common sequence service can leave the flag unchanged while the duration is nonzero.
87:ECDD   8   8   LDA $0F
87:ECDF   8   8   BMI $87:ECE4      ; Bit 7 takes precedence and ends this phase.
87:ECE1   8   8   BNE $87:ECF1      ; Any remaining nonzero byte attempts a launch. No additional facing check occurs here.
87:ECE3   8   8   RTS               ; Zero returns without launching.
```

### 87:ECE4

Negative flags close the phase.

```asm
; Source    M   X   Instruction       Interpretation
87:ECE4   8   8   LDA #$01
87:ECE6   8   8   JSL $848F07       ; Restart sequence one.
87:ECEA   8   8   LDA #$04
87:ECEC   8   8   STA $01           ; Enter state four, the 48-visit check.
87:ECEE   8   8   STZ $02           ; Reset its first-visit flag.
87:ECF0   8   8   RTS
```

### 87:ED71

An unsigned subtraction chooses the player side.

```asm
; Source    M   X   Instruction       Interpretation
87:ED71   8   8   REP #$20
87:ED73  16   8   LDA $0BAD
87:ED76  16   8   SEC
87:ED77  16   8   SBC $05           ; Carry is set for player X greater than or equal to body X.
87:ED79  16   8   SEP #$20          ; Restoring M8 preserves carry from the subtraction.
87:ED7B   8   8   LDA $11
87:ED7D   8   8   BCS $87:ED86      ; Equality is grouped with the player on the right.
87:ED7F   8   8   AND #$40
87:ED81   8   8   BEQ $87:ED8A      ; For a player to the left, a clear facing bit accepts.
87:ED83   8   8   LDA #$80          ; The negative return value rejects the side.
87:ED85   8   8   RTS
```

### 87:ED86

Player on the right, including equality.

```asm
; Source    M   X   Instruction       Interpretation
87:ED86   8   8   AND #$40
87:ED88   8   8   BEQ $87:ED83      ; A clear bit 6 now rejects the side.
87:ED8A   8   8   LDA #$00          ; A zero result satisfies both callers' BPL tests.
87:ED8C   8   8   RTS
```

### 87:ECF1

Attempt the bomb first, preserving the player-facing mask.

```asm
; Source    M   X   Instruction       Interpretation
87:ECF1   8   8   REP #$10          ; Use word indexes for child allocation.
87:ECF3   8  16   JSL $828358       ; Scan the hostile bank. Success returns Z set, X16 and M8.
87:ECF7   8  16   BNE $87:ED6E      ; A full bank skips both the bomb and its companion.
87:ECF9   8  16   INC $0000,X       ; Claim the record.
87:ECFC   8  16   LDA #$25
87:ECFE   8  16   STA $000A,X       ; Write projectile family $25.
87:ED01   8  16   LDA $18
87:ED03   8  16   STA $0018,X       ; Copy resource byte +$18.
87:ED06   8  16   LDA $16
87:ED08   8  16   STA $0016,X       ; Copy family byte +$16.
87:ED0B   8  16   LDA $11
87:ED0D   8  16   ORA $35
87:ED0F   8  16   STA $0011,X       ; Combine +$11 with the saved mask into the child flags.
87:ED12   8  16   AND #$40
87:ED14   8  16   BNE $87:ED1A      ; Facing right remaps the marker. Facing left uses the byte unchanged.
87:ED16   8  16   LDA $0F
87:ED18   8  16   BRA $87:ED1E      ; Join at the marker comparison.
```

### 87:ED1A

Map the launch side from facing and the positive flag.

```asm
; Source    M   X   Instruction       Interpretation
87:ED1A   8  16   LDA $0F
87:ED1C   8  16   EOR #$03          ; Facing right swaps markers one and two by XOR with three.
87:ED1E   8  16   CMP #$01          ; Only a mapped value of one selects the negative displacement.
87:ED20   8  16   REP #$21          ; Set M16 and clear carry while retaining the comparison's Z flag.
87:ED22  16  16   BNE $87:ED29      ; All other values select +7.
87:ED24  16  16   LDA #$FFF9        ; Use X minus seven.
87:ED27  16  16   BRA $87:ED2C      ; Join at the coordinate addition.
```

### 87:ED29

Place the bomb before trying a small effect.

```asm
; Source    M   X   Instruction       Interpretation
87:ED29  16  16   LDA #$0007        ; The positive path starts with +7.
87:ED2C  16  16   ADC $05           ; Add the chosen displacement to the integer X word.
87:ED2E  16  16   STA $36           ; Save X for the second allocation.
87:ED30  16  16   STA $0005,X       ; Write integer projectile X without resetting its preceding fraction.
87:ED33  16  16   LDA #$FFE4
87:ED36  16  16   CLC
87:ED37  16  16   ADC $08           ; Compute Y minus 28 pixels.
87:ED39  16  16   STA $38           ; Cache the integer Y word.
87:ED3B  16  16   STA $0008,X       ; Write projectile Y. No owner pointer or aim velocity is set here.
87:ED3E  16  16   SEP #$20
87:ED40   8  16   JSL $8282D3       ; Now scan the separate small-effect bank.
87:ED44   8  16   BNE $87:ED6E      ; Failure preserves the projectile and skips the companion and following command.
```

### 87:ED46

Complete the optional companion effect.

```asm
; Source    M   X   Instruction       Interpretation
87:ED46   8  16   INC $0000,X       ; Claim the second slot.
87:ED49   8  16   LDA #$10
87:ED4B   8  16   STA $000A,X       ; Effect family $10.
87:ED4E   8  16   LDA #$28
87:ED50   8  16   STA $000B,X       ; Subtype $28.
87:ED53   8  16   LDA $11
87:ED55   8  16   ORA $35
87:ED57   8  16   STA $0011,X       ; Copy the combined flags.
87:ED5A   8  16   REP #$20
87:ED5C  16  16   LDA $36
87:ED5E  16  16   STA $0005,X       ; Use the saved muzzle X.
87:ED61  16  16   LDA $38
87:ED63  16  16   STA $0008,X       ; Use the saved muzzle Y.
87:ED66  16  16   SEP #$30          ; Restore byte widths for the command call.
87:ED68   8   8   LDA #$1E
87:ED6A   8   8   JSL $8088A2       ; This command requires both allocations to have succeeded.
87:ED6E   8   8   SEP #$30          ; Normalize widths on either failed allocation and after success.
87:ED70   8   8   RTS
```

### 80:D4F3

Projectile family dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3  16   8   SEP #$20          ; Restore byte accumulator after the position snapshot.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read the program-bank word at $F793 + twice the family.
```

### 80:F8AD

Projectile $25 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8AD   8   8   JSL $83AD4B       ; Call with D pointing at the projectile record.
80:F8B1   8   8   RTS
```

### 83:AD4B

Bomb state dispatch precedes contact handling.

```asm
; Source    M   X   Instruction       Interpretation
83:AD4B   8   8   LDX $01
83:AD4D   8   8   JSR ($AD82,X)     ; Use the even byte offset from +$01.
83:AD50   8   8   LDA $37
83:AD52   8   8   TSB $11           ; Restore cached flag bits after the state handler.
83:AD54   8   8   LDA $00
83:AD56   8   8   BNE $83:AD59      ; A live record continues to contact checks.
83:AD58   8   8   RTL               ; An already released record returns without attempting contact.
```

### 83:AD59

Contact and damage can request deferred explosion.

```asm
; Source    M   X   Instruction       Interpretation
83:AD59   8   8   JSL $849B03       ; Test outgoing contact.
83:AD5D   8   8   BNE $83:AD67      ; Nonzero schedules state four.
83:AD5F   8   8   JSL $849B43       ; Otherwise process incoming player-shot contact.
83:AD63   8   8   BEQ $83:AD75      ; Zero continues to the normal visibility test.
83:AD65   8   8   BPL $83:AD71      ; Positive response first clears flag bits. Negative schedules explosion.
83:AD67   8   8   LDA #$04
83:AD69   8   8   STA $01           ; Set state four for a later dispatch.
83:AD6B   8   8   STZ $02           ; Reset the substate.
83:AD6D   8   8   JML $8280B4       ; Tail-call the position service without a local visibility rejection here.
```

### 83:AD71

Regular visibility check can release a shot without creating an explosion.

```asm
; Source    M   X   Instruction       Interpretation
83:AD71   8   8   LDA #$0E
83:AD73   8   8   TRB $11           ; Clear bits 1 through 3 after a positive response.
83:AD75   8   8   JSL $8280B4       ; Update the eligibility byte.
83:AD79   8   8   LDA $0E
83:AD7B   8   8   BEQ $83:AD7E      ; A zero byte branches directly to release.
83:AD7D   8   8   RTL
```

### 83:AD7E

Direct out-of-range retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:AD7E   8   8   JML $8283A3       ; Skip the explosion producer on this release path.
```

### 83:AD88

Sample the target on projectile initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:AD88   8   8   REP #$20
83:AD8A  16   8   LDA #$C3BB
83:AD8D  16   8   STA $20           ; Set the $C3BB bounds offset. DBR $86 yields a centered box with half-extents three.
83:AD8F  16   8   LDA $0BAD         ; Read player integer X during the child's initialization visit.
83:AD92  16   8   SEC
83:AD93  16   8   SBC $05           ; Subtract the projectile integer X.
83:AD95  16   8   ASL A
83:AD96  16   8   ASL A
83:AD97  16   8   ASL A
83:AD98  16   8   STA $1A           ; Three shifts give eight times that difference modulo 65536 in 1/256 pixel units.
83:AD9A  16   8   LDA #$0606
83:AD9D  16   8   STA $1C           ; Initial upward velocity is 1542 subpixels per visit.
83:AD9F  16   8   SEP #$20
83:ADA1   8   8   LDA $11
83:ADA3   8   8   AND #$0E
83:ADA5   8   8   STA $37           ; Save flag bits 1 through 3.
83:ADA7   8   8   STZ $1F           ; Zero horizontal acceleration.
83:ADA9   8   8   LDA #$44
83:ADAB   8   8   STA $1E           ; Set downward acceleration to 68.
83:ADAD   8   8   LDA #$03
83:ADAF   8   8   STA $26           ; Store contact damage three.
83:ADB1   8   8   STA $28           ; Also set +$28 to three.
83:ADB3   8   8   LDA #$04
83:ADB5   8   8   STA $27           ; Set health four.
83:ADB7   8   8   STZ $2B           ; Clear contact flags.
83:ADB9   8   8   STZ $2F
83:ADBB   8   8   STZ $30
83:ADBD   8   8   LDA #$02
83:ADBF   8   8   STA $01           ; Select flight for the next projectile dispatch.
83:ADC1   8   8   STZ $02           ; Start with trajectory offset zero.
83:ADC3   8   8   STZ $03
83:ADC5   8   8   LDA #$05
83:ADC7   8   8   JSL $848F07       ; Initialize sequence five. No position integration occurs here.
83:ADCB   8   8   RTS
```

### 83:ADCC

Flight substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:ADCC   8   8   LDX $02
83:ADCE   8   8   JMP ($ADD1,X)     ; Three bank $83 words use +$02 as their byte offset.
```

### 83:ADD7

Gravity acts before the speed sign is tested.

```asm
; Source    M   X   Instruction       Interpretation
83:ADD7   8   8   JSL $8281E8       ; Subtract the low acceleration byte from upward speed and integrate both axes.
83:ADDB   8   8   REP #$20
83:ADDD  16   8   LDA $1C
83:ADDF  16   8   BPL $83:ADED      ; Remain while speed is nonnegative. Uninterrupted, 1542 minus 22 times 68 is +46 and the next step gives -22.
83:ADE1  16   8   SEP #$20
83:ADE3   8   8   LDA #$04
83:ADE5   8   8   JSL $848F07       ; Start sequence four after the sign change.
83:ADE9   8   8   LDA #$02
83:ADEB   8   8   STA $02           ; Select the intermediate flight phase.
83:ADED   8   8   SEP #$20          ; Restore M8 on both paths.
83:ADEF   8   8   RTS
```

### 83:ADF0

The intermediate phase examines flags before advancement.

```asm
; Source    M   X   Instruction       Interpretation
83:ADF0   8   8   LDA $0F
83:ADF2   8   8   BPL $83:AE14      ; Nonnegative flags continue acceleration and motion.
83:ADF4   8   8   LDA #$06
83:ADF6   8   8   JSL $848F07       ; On bit 7 set, select sequence six.
83:ADFA   8   8   REP #$20
83:ADFC  16   8   STZ $1A           ; Stop horizontal motion.
83:ADFE  16   8   LDA #$FE80
83:AE01  16   8   STA $1C           ; Set signed upward speed to -384, equivalent to 1.5 pixels down per visit.
83:AE03  16   8   LDA $08
83:AE05  16   8   SEC
83:AE06  16   8   SBC #$0003
83:AE09  16   8   STA $08           ; Move the integer Y origin up three immediately, preserving the fraction.
83:AE0B  16   8   SEP #$20
83:AE0D   8   8   LDA #$04
83:AE0F   8   8   STA $02           ; Select constant descent for the next visit.
83:AE11   8   8   STZ $03           ; Reset the next state byte.
83:AE13   8   8   RTS
```

### 83:AE14

Intermediate motion continues while the flag is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
83:AE14   8   8   JSL $8281E8       ; Apply the same vertical acceleration as during ascent.
83:AE18   8   8   JSL $848EEA       ; Advance the sequence after movement.
83:AE1C   8   8   RTS
```

### 83:AE1D

Final descent uses a vertical-only step.

```asm
; Source    M   X   Instruction       Interpretation
83:AE1D   8   8   JSL $82825D       ; Apply vertical velocity without another gravity addition.
83:AE21   8   8   JSL $848EEA       ; Advance the sequence.
83:AE25   8   8   JSL $8491BE       ; Resolve terrain only after this step.
83:AE29   8   8   LDA $2B
83:AE2B   8   8   BIT #$04
83:AE2D   8   8   BEQ $83:AE35      ; Continue unless floor bit 2 is set.
83:AE2F   8   8   LDA #$04
83:AE31   8   8   STA $01           ; Schedule state four. The outer controller can still process this visit.
83:AE33   8   8   STZ $02           ; Reset the flight substate.
83:AE35   8   8   RTS
```

### 83:AE36

Release before the explosion request.

```asm
; Source    M   X   Instruction       Interpretation
83:AE36   8   8   JSL $8283A3       ; Clear the projectile record's active words, retaining the coordinates.
83:AE3A   8   8   JSL $84A445       ; Try a separate actor slot. Failure does not resurrect the projectile.
83:AE3E   8   8   RTS
```

### 84:A445

Allocate the explosion in the actor bank.

```asm
; Source    M   X   Instruction       Interpretation
84:A445   8   8   JSL $828321       ; Request a $40-byte slot in [$0E68,$1228). X becomes 16-bit.
```

### 84:A449

Initialize the explosion request only on success.

```asm
; Source    M   X   Instruction       Interpretation
84:A449   8  16   BNE $84:A45F      ; If full, skip all actor writes.
84:A44B   8  16   INC $0000,X       ; Claim the record.
84:A44E   8  16   LDA #$4A
84:A450   8  16   STA $000A,X       ; Select actor $4A.
84:A453   8  16   REP #$20
84:A455  16  16   LDA $05
84:A457  16  16   STA $0005,X       ; Copy integer X.
84:A45A  16  16   LDA $08
84:A45C  16  16   STA $0008,X       ; Copy integer Y.
84:A45F  16  16   SEP #$30          ; Restore 8-bit accumulator and indexes.
84:A461   8   8   RTL
```

### 80:FB39

Actor $4A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB39   8   8   JSL $87C70A       ; This new actor uses the main actor pass, which can still run later in the same ordinary frame.
80:FB3D   8   8   RTS
```

### 87:C70A

Explosion initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:C70A   8   8   LDX $01
87:C70C   8   8   BNE $87:C747      ; A nonzero state selects the active check.
87:C70E   8   8   JSL $82827D       ; Run common actor setup.
87:C712   8   8   LDA $0BB9
87:C715   8   8   AND #$30
87:C717   8   8   STA $0000         ; Cache player flag bits 4 and 5.
87:C71A   8   8   LDA $11
87:C71C   8   8   AND #$01
87:C71E   8   8   ORA $0000
87:C721   8   8   ORA #$04
87:C723   8   8   STA $11           ; Merge these with bit 0 and forced bit 2.
87:C725   8   8   STZ $12           ; Clear the queue selector.
87:C727   8   8   LDA #$03
87:C729   8   8   STA $26           ; Set damage three.
87:C72B   8   8   STA $27           ; Set +$27 to three.
87:C72D   8   8   LDA #$00
87:C72F   8   8   JSL $848F07       ; Start sequence zero.
```

### 87:C73F

Both camera-check paths join here.

```asm
; Source    M   X   Instruction       Interpretation
87:C73F   8   8   REP #$20
87:C741  16   8   LDA #$D2F5
87:C744  16   8   STA $20           ; Offset $D2F5 under DBR $86 gives centered half-extents 20 and 20.
87:C746  16   8   RTL               ; Return in M16. The caller's slot traversal restores its own widths.
```

### 87:C747

Explosion termination uses the prior signed flag.

```asm
; Source    M   X   Instruction       Interpretation
87:C747   8   8   LDA $0F
87:C749   8   8   BPL $87:C74F      ; Nonnegative flags proceed to the damage test.
87:C74B   8   8   JML $828398       ; Bit 7 ends the explosion before another contact check.
```

### 87:C74F

Gate explosion contact on bit zero.

```asm
; Source    M   X   Instruction       Interpretation
87:C74F   8   8   LSR A
87:C750   8   8   BCC $87:C756      ; A clear low bit skips contact.
87:C752   8   8   JSL $849B03       ; Check contact only on enabled visits.
87:C756   8   8   JSL $848EEA       ; Advance the sequence after contact.
87:C75A   8   8   JML $8280B4       ; Refresh camera eligibility.
```

### 84:8EEA

Flag persistence relevant to the parent launch decision.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30          ; Use 8-bit duration and indexes.
84:8EEE   8   8   DEC $13           ; Decrement sequence duration.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero remainder jumps to status restoration without changing +$0F. The parent tests the current byte on every state-six visit.
```

### 84:8F38

New sequence entry on the advancement path.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16   8   STA $14           ; Install the new cursor.
84:8F3A  16   8   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load its duration.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Copy byte one into +$0F. The parent launch decision does not clear this byte.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/native/direct-control-source.json`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Enemies/MegaTortoise/MegaTortoise.cs`
- `XSharp/Engine/Entities/Enemies/MegaTortoise/MegaTortoiseBomb.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/11.xlevel`

## Open questions

- Stage and subtype below are hex. Each tuple gives decimal event index, X and Y for type 3 ID $5B. Stage 01 $01 has (4,415,416), (6,671,384). Stage 06 $01 has (67,5375,944), (76,5791,1184), (80,6047,1185). Stage 07 $40 has (22,1104,4816), (23,1091,5072), (25,1120,4560) and $00 has (28,1194,4688). Stage 09 $01 has (5,415,2432), (6,639,2400), (7,767,2464), (9,895,2416), (12,1055,2432). Stage 0B $01 has (3,193,674). Rows establish placements only. Activation, facing under different resource flags and live timing remain unverified.
- The enabled X1 fallback route calls AddMegaTortoise, which passes the origin without using subid. Enemy.OnSpawn can face the player. The reviewed ROM uses the subtype gate and merges subtype bits into +$11. Managed attack timing uses fixed loop offsets. Native launch frequency depends on the actual sequence flags, which this CPU-only review does not enumerate.
- The managed parent aims toward a point four pixels short of the player over 31 ticks at launch. The native bomb uses the integer X difference at initialization times eight in 1/256 pixel units. The managed transition uses fixed phase counters, starts contact damage at zero and sets damage three for an in-place explosion. The ROM stores three in bomb +$26, checks contact while active and allocates a separate explosion actor on retirement. The actual damage outcome and parity of host physics need traces.
