# X3 — Body armor damage, chip requests and the barrier effect

Static review and bounded CPU tests of the revision pinned by romlab and the X3 armor fixture. The contact path filters incoming +$26 to $01..$7F, credits eligible Hyper energy from the raw value, then calls the same protection helper as the player damage path at $04:D08C. Only X with body armor halves damage, rounding down. A complete normal pair in $1FFF takes one more point off and clears its request. A complete enhanced pair takes two off and leaves the flags intact. Any other combination only requests protection, and the adjusted damage has a minimum of one. Recovery can allocate a new effect or clear request bits on a duplicate, independently of the remaining effect lifetime. Preserve this distinction in XSharp. The contact caller enters the helper with M8/X16 and the alternate caller with M8/X8. No instruction in the shared helper depends on index width. Absolute low RAM accesses assume the game's normal WRAM mirror. The barrier follows the weapon pass. $00:D98F (file $00598F) admits the early pair with $1F35 zero. $00:D9D8 ($0059D8) admits the late pair with it nonzero. The first charged Frost Shield visit increments that byte in the early pair. At this transition $00:DC06 ($005C06) visits the same barrier twice within one actor update. The observed timer and flicker changes are per controller visit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Contact source direct page | +$26 | 1 | Source damage. Only $01..$7F reaches contact subtraction. The word read for energy is explicitly masked to this byte. | `04:CD6E`, `04:CD7A`, `04:CDAB` |
| Contact source direct page | +$05 | 2 | Horizontal coordinate compared unsigned against the player after HP adjustment. | `04:CE2B` |
| Absolute low WRAM | $0000 | 1 | Transient raw and adjusted damage. The recovery callback reuses the same address for an allocation bit at a different point in the update. | `04:CD7C`, `04:CE48`, `04:CE54`, `04:CE67`, `04:CE6A`, `04:CE8B`, `04:CE01`, `04:D089`, `04:D095`, `04:8807`, `04:880E`, `04:882E` |
| Absolute low WRAM | $0001 | 2 | Feedback scratch. The contact caller clears only the low byte, performs word increments and decrements, then reads the low byte as zero, positive or negative. | `04:CD7F`, `04:CDA2`, `04:CDBF`, `04:CDC2`, `04:CDE3` |
| Absolute low WRAM | $0A8E | 1 | Character selector. A nonzero value bypasses body protection and cancels an existing barrier. | `04:CD82`, `04:CE3C`, `01:86AB` |
| Absolute low WRAM | $1FD1 | 1 | Body armor ownership in bit 2, required for the base reduction and requests. | `04:CE41` |
| Absolute low WRAM | $1FD7 | 1 | Chip flags. Bit 5 gates contact energy credit and bit 6 selects the enhanced barrier request. A complete protection pair is checked before testing bit 6. | `04:CD87`, `04:CE6F` |
| Absolute low WRAM | $1FCB | 2 | Hyper energy in low 14 bits. Eligible raw damage adds $40 per unit and caps at $1C00. The store sets both high bits. | `04:CD97`, `04:CDA8`, `04:CDB7`, `04:CDDB` |
| Absolute low WRAM | $0A84 | 1 | Bit 7 bypasses the contact energy increment. Reaching the cap sets bit 1. | `04:CD8E`, `04:CDD0` |
| Absolute low WRAM | $1FFF | 1 | Barrier bits. $80 requests normal, $40 records its allocation, $20 requests enhanced, $10 records its allocation. Full pairs $C0 and $30 grant additional protection. Cleanup preserves the low nibble. | `04:CE4B`, `04:CE59`, `04:CE5E`, `04:CE78`, `04:CE7F`, `04:87FA`, `04:8814`, `04:881B`, `04:8831`, `01:86D4`, `01:8700`, `01:8725` |
| Absolute low WRAM | $09FE | 1 | Alternate player damage input. Zero skips the reduction helper and HP subtraction on this path. | `04:D084` |
| Absolute low WRAM | $09FF | 1 | Player HP in bits 0..6. The post-subtraction paths set bit 7. The effect cancellation test ignores it. | `04:CDFB`, `04:CE04`, `04:CE17`, `04:CE26`, `04:D08F`, `04:D098`, `04:D09F`, `04:D0AE`, `04:D0B5`, `01:86BB` |
| Absolute low WRAM | $09DA | 1 | Player state. $0C skips one contact feedback path. States $2C and $76 cancel the barrier. | `04:CDEE`, `01:86B0` |
| Absolute low WRAM | $0A41 | 1 | Contact side code, zero for source X below player X, $40 otherwise. | `04:CE34` |
| Absolute low WRAM | $0A7B | 1 | Contact result byte set to $8E for survival and $8C for depletion. | `04:CE0D`, `04:CE1C`, `04:D0A4` |
| Absolute low WRAM | $0A7D | 1 | Bit 7 is cleared on both contact HP outcomes and on alternate depletion. | `04:CE12`, `04:CE21`, `04:D0A9` |
| Player direct page ($09D8) | +$0F | 1 | Sign marker tested before recovery callbacks and cleared after one alternate transition. | `04:868D`, `04:86CB`, `04:876D` |
| Player direct page ($09D8) | +$6B | 1 | Timer loaded with $3C after either reviewed recovery call in the $04:86xx handler. | `04:8696`, `04:86C9` |
| Small effect direct page ($0B48 + $20 * slot) | +$00 | 1 | Status. The pool checks this byte and +$01 together for zero, then allocation decrements +$00 to $FF. A negative byte selects the type dispatch. Normal scan accepts any nonzero status. The gated path still dispatches $FF, but a positive status can only resubmit. | `02:D878`, `04:8826`, `00:DC2B`, `02:D92A`, `00:DC0E` |
| Small effect direct page ($0B48 + $20 * slot) | +$01 | 1 | Initialization latch. Nonzero bypasses setup until the release routine clears the status word. | `01:8671`, `01:8675`, `02:D92A` |
| Small effect direct page ($0B48 + $20 * slot) | +$02 | 1 | Byte offset into the handler table, $00 for formation, $02 normal, $04 enhanced. | `01:8677`, `01:86C5`, `01:86DB`, `01:86DD`, `01:86E9`, `02:D92C` |
| Small effect direct page ($0B48 + $20 * slot) | +$05 | 2 | Integer X copied from $09DD before animation advance. | `01:872E`, `01:8731` |
| Small effect direct page ($0B48 + $20 * slot) | +$08 | 2 | Integer Y copied from $09E0 before animation advance. | `01:8733`, `01:8736` |
| Small effect direct page ($0B48 + $20 * slot) | +$0A | 1 | Small-effect type $04. The dispatcher doubles this value before reading the word at $00:F8AC. | `04:882B`, `00:DC52` |
| Small effect direct page ($0B48 + $20 * slot) | +$0F | 1 | Animation byte. Its sign marks the transition out of formation. The low nibble contributes to the queued update index. | `01:86A1`, `01:86D0`, `01:8742`, `02:D92E` |
| Small effect direct page ($0B48 + $20 * slot) | +$10 | 1 | Previous animation byte used to avoid queuing the same value twice. | `01:86A3`, `01:8744`, `01:8746` |
| Small effect direct page ($0B48 + $20 * slot) | +$16 | 1 | Animation family $65, common to formation and both active variants. | `01:8699` |
| Small effect direct page ($0B48 + $20 * slot) | +$17 | 1 | Bit 7 gates the comparison against the previous animation byte. | `01:873E` |
| Small effect direct page ($0B48 + $20 * slot) | +$1A | 2 | Lifetime of $012C (300) active phase updates. Formation and its transition update do not decrement this word. Decrement to zero removes the slot before display. Counts visits, including an extra late pass on the first charged Frost Shield update. | `01:8693`, `01:86FA`, `01:8719` |
| Small effect direct page ($0B48 + $20 * slot) | +$1C | 1 | Intermittent display counter. Starts at three and reloads to three after each active-phase submission. | `01:8683`, `01:870A`, `01:8711` |
| WRAM mirror | $1F25 | 1 | Weapon/auxiliary mode. Gated scans for nonzero, independently reread before each walker. | `00:D997`, `00:D9A4`, `00:D9DD`, `00:D9EA` |
| WRAM mirror | $1F35 | 1 | Ordering counter. Zero selects early and nonzero selects late. The tests are separated in time. | `00:D992`, `00:D9D8`, `01:BAEA`, `01:BD3C` |
| WRAM mirror | $0A55 | 1 | Arm occupancy. The charged Frost Shield changes this even when its order count is about to change separately. | `01:BAE7`, `01:BD39` |
| WRAM mirror | $0A0D | 1 | Shot count decremented on retirement. | `01:BD36` |
| Small effect direct page ($0B48 + $20 * slot) | +$0E | 1 | Bit 7 records submission eligibility. Full dispatch clears only that bit before the controller. A gated positive record with the previous bit set goes through camera tests without the phase clock. | `00:DC36`, `00:DC50` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:CDE1` | `3C CE` | `04` | `04:CE3C` | `04:CDE0` | Contact path after the optional energy credit, with M8/X16. |
| `04:D08D` | `3C CE` | `04` | `04:CE3C` | `04:D08C` | Alternate damage input with M8/X8. |
| `04:8692` | `FA 87` | `04` | `04:87FA` | `04:8691` | Animation marker recovery path. |
| `04:86C5` | `FA 87` | `04` | `04:87FA` | `04:86C4` | Recovery after the alternate overlap test. |
| `04:8772` | `FA 87` | `04` | `04:87FA` | `04:8771` | Additional marker-driven call. |
| `04:8821` | `73 D8 02` | encoded | `02:D873` | `04:8820` | First available two-byte header in a twelve-slot small-effect pool. |
| `00:DC32` | `4C DC` | `00` | `00:DC4C` | `00:DC31` | Type dispatch on a negative status slot. |
| `00:F8AC` | `C9 F8` | `00` | `00:F8C9` | `00:DC56` | Type $04 selects the fifth word at $00:F8A4 + 2 * $04. The dispatcher assumes a valid type. |
| `00:F8CA` | `71 86 01` | encoded | `01:8671` | `00:F8C9` | Long bridge for effect type $04. |
| `01:86CA` | `D0 86` | `01` | `01:86D0` | `01:86C7` | Phase offset $00, formation. |
| `01:86CC` | `F8 86` | `01` | `01:86F8` | `01:86C7` | Phase offset $02, normal barrier. |
| `01:86CE` | `17 87` | `01` | `01:8717` | `01:86C7` | Phase offset $04, enhanced barrier. The controller writes only these three offsets. |
| `01:869E` | `67 B9 04` | encoded | `04:B967` | `01:869D` | Set formation selector zero. |
| `01:86E2` | `67 B9 04` | encoded | `04:B967` | `01:86E1` | Select normal animation. |
| `01:86EE` | `67 B9 04` | encoded | `04:B967` | `01:86ED` | Select enhanced animation. |
| `01:86F2` | `2C 87` | `01` | `01:872C` | `01:86F1` | Formation follow and animation update. |
| `01:8708` | `2C 87` | `01` | `01:872C` | `01:8707` | Shared active follow and animation update. |
| `01:8739` | `4A B9 04` | encoded | `04:B94A` | `01:8738` | Advance the current animation. |
| `01:8729` | `28 D9 02` | encoded | `02:D928` | `01:8728` | Tail transfer for slot cleanup. |
| `01:86F5` | `36 D6 02` | encoded | `02:D636` | `01:86F4` | Formation display submission. |
| `01:8714` | `36 D6 02` | encoded | `02:D636` | `01:8713` | Intermittent active display submission. |
| `00:D98C` | `00 80 04` | encoded | `04:8000` | `00:D98B` | Player logic. |
| `00:D99D` | `C1 DB` | `00` | `00:DBC1` | `00:D99C` | Early gated weapons. |
| `00:D9A2` | `9F DB` | `00` | `00:DB9F` | `00:D9A1` | Early weapons. |
| `00:D9AA` | `23 DC` | `00` | `00:DC23` | `00:D9A9` | Early gated auxiliary records. |
| `00:D9AF` | `06 DC` | `00` | `00:DC06` | `00:D9AE` | Early auxiliary records. |
| `00:D9E3` | `C1 DB` | `00` | `00:DBC1` | `00:D9E2` | Late gated weapons. |
| `00:D9E8` | `9F DB` | `00` | `00:DB9F` | `00:D9E7` | Late weapons. |
| `00:D9F0` | `23 DC` | `00` | `00:DC23` | `00:D9EF` | Late gated auxiliary records. |
| `00:D9F5` | `06 DC` | `00` | `00:DC06` | `00:D9F4` | Late auxiliary records. |
| `00:DC13` | `4C DC` | `00` | `00:DC4C` | `00:DC12` | Current auxiliary ID. |
| `01:BD40` | `33 D9 02` | encoded | `02:D933` | `01:BD3F` | Clear weapon. |
| `00:DC3B` | `36 D6 02` | encoded | `02:D636` | `00:DC3A` | Gated re-presentation of a positive record. |
| `00:F8A4` | `BA F8` | `00` | `00:F8BA` | `00:DC56` | Index 0, verified up to the call into $01:83A0. The selector alone does not establish a live auxiliary producer. |
| `00:F8A6` | `BF F8` | `00` | `00:F8BF` | `00:DC56` | Index 1, verified up to the call into $01:84C1. The selector alone does not establish a live auxiliary producer. |
| `00:F8A8` | `C4 F8` | `00` | `00:F8C4` | `00:DC56` | Index 2, verified up to the call into $01:85FC. The selector alone does not establish a live auxiliary producer. |
| `00:F8AA` | `C4 F8` | `00` | `00:F8C4` | `00:DC56` | Index 3, verified up to the call into $01:85FC. The selector alone does not establish a live auxiliary producer. |
| `00:F8AE` | `CE F8` | `00` | `00:F8CE` | `00:DC56` | Index 5, verified up to the call into $01:8851. The selector alone does not establish a live auxiliary producer. |
| `00:F8B0` | `CE F8` | `00` | `00:F8CE` | `00:DC56` | Index 6, verified up to the call into $01:8851. The selector alone does not establish a live auxiliary producer. |
| `00:F8B2` | `CE F8` | `00` | `00:F8CE` | `00:DC56` | Index 7, verified up to the call into $01:8851. The selector alone does not establish a live auxiliary producer. |
| `00:F8B4` | `D3 F8` | `00` | `00:F8D3` | `00:DC56` | Index 8, verified up to the call into $02:F263. The selector alone does not establish a live auxiliary producer. |
| `00:F8B6` | `D3 F8` | `00` | `00:F8D3` | `00:DC56` | Index 9, verified up to the call into $02:F263. The selector alone does not establish a live auxiliary producer. |
| `00:F8B8` | `D3 F8` | `00` | `00:F8D3` | `00:DC56` | Index 10, verified up to the call into $02:F263. The selector alone does not establish a live auxiliary producer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:CD65

Early return for ignored contact damage.

```asm
; Source    M   X   Instruction       Interpretation
04:CD65   8  16   SEP #$10          ; Restore byte indexes on this exit. The branch arrives with an eight-bit accumulator.
04:CD67   8   8   LDA #$01          ; Return one without proceeding to the armor or HP logic.
04:CD69   8   8   RTL
```

### 04:CD6A

Check the source damage before touching the armor state. Byte entry widths are shown for the two initial status instructions, which force M8/X16 regardless of the caller.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8   8   SEP #$20          ; Select byte arithmetic.
04:CD6C   8   8   REP #$10          ; Select word indexes through the HP and horizontal comparison path.
04:CD6E   8  16   LDA $26           ; Read the contact source damage from the current direct page.
04:CD70   8  16   BEQ $04:CD65      ; Ignore zero.
04:CD72   8  16   BMI $04:CD65      ; Ignore negative bytes, leaving only $01..$7F.
04:CD74   8  16   INC $0A08         ; Increment $0A08 on accepted contact.
04:CD77   8  16   INC $0A62         ; Increment $0A62 as well.
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Copy raw damage to absolute scratch for the protection helper.
04:CD7F   8  16   STZ $0001         ; Clear the low byte of the feedback selector.
04:CD82   8  16   LDA $0A8E
04:CD85   8  16   BNE $04:CDDE      ; Zero skips the energy credit and reaches the shared protection call.
04:CD87   8  16   LDA $1FD7
04:CD8A   8  16   BIT #$20          ; Test the separate $20 chip bit before the $40 body-chip gate further down.
04:CD8C   8  16   BEQ $04:CDDE      ; Bypass energy credit when clear.
04:CD8E   8  16   LDA $0A84
04:CD91   8  16   BIT #$80
04:CD93   8  16   BNE $04:CDDE      ; Also bypass it while bit 7 of $0A84 is set.
04:CD95   8  16   REP #$20          ; Use word arithmetic for the energy accumulator.
04:CD97  16  16   LDA $1FCB
04:CD9A  16  16   AND #$3FFF        ; Ignore its top two flags when checking the cap.
04:CD9D  16  16   CMP #$1C00
```

### 04:CDA0

Credit raw damage before armor reduction, with a distinct feedback path on reaching the cap.

```asm
; Source    M   X   Instruction       Interpretation
04:CDA0  16  16   BCS $04:CDDE      ; Skip this credit if the low 14 bits already reach $1C00.
04:CDA2  16  16   INC $0001         ; Increment the scratch word starting at $0001. Only its low byte is read for feedback here.
04:CDA5  16  16   LDA #$C000
04:CDA8  16  16   TRB $1FCB         ; Clear the two flags in the stored energy before adding.
04:CDAB  16  16   LDA $26           ; Reload the original source value. The mask removes the adjacent byte.
04:CDAD  16  16   AND #$00FF
04:CDB0  16  16   ASL A             ; Six left shifts scale the unsigned damage by 64.
04:CDB1  16  16   ASL A
04:CDB2  16  16   ASL A
04:CDB3  16  16   ASL A
04:CDB4  16  16   ASL A
04:CDB5  16  16   ASL A
04:CDB6  16  16   CLC
04:CDB7  16  16   ADC $1FCB         ; Add the scaled raw hit to the energy word.
04:CDBA  16  16   CMP #$1C00
04:CDBD  16  16   BCC $04:CDD8      ; Below the cap, keep the sum and the positive feedback selector.
04:CDBF  16  16   DEC $0001         ; The two decrements turn the low byte from $01 into $FF at saturation.
04:CDC2  16  16   DEC $0001
04:CDC5  16  16   LDA #$0018
04:CDC8  16  16   JSL $01802B       ; Queue feedback $18. The common routine restores status through PLP at $01:8046.
04:CDCC  16  16   SEP #$20
04:CDCE   8  16   LDA #$02
04:CDD0   8  16   TSB $0A84         ; Set bit 1 of $0A84 on reaching the cap.
04:CDD3   8  16   REP #$20
04:CDD5  16  16   LDA #$1C00        ; Clamp the credit to $1C00.
```

### 04:CDD8

Contact entry to the body armor helper and feedback selection.

```asm
; Source    M   X   Instruction       Interpretation
04:CDD8  16  16   ORA #$C000        ; Restore both high flags before committing the energy.
04:CDDB  16  16   STA $1FCB         ; Store the new energy before computing protected damage.
04:CDDE  16  16   SEP #$20          ; The credit path reaches this SEP with M16. Earlier gates can also arrive with M8. All leave it in M8.
04:CDE0   8  16   JSR $CE3C         ; Call the shared helper with word indexes. The adjusted damage is returned in $0000.
04:CDE3   8  16   LDA $0001
04:CDE6   8  16   BMI $04:CDFB      ; A negative selector already requested the cap feedback.
04:CDE8   8  16   BEQ $04:CDEE      ; A zero selector uses the player-state test.
04:CDEA   8  16   LDA #$0E
04:CDEC   8  16   BRA $04:CDF7      ; The positive selector submits $0E instead.
```

### 04:CDEE

Apply the effective contact damage to the low seven HP bits.

```asm
; Source    M   X   Instruction       Interpretation
04:CDEE   8  16   LDA $09DA
04:CDF1   8  16   CMP #$0C
04:CDF3   8  16   BEQ $04:CDFB      ; State $0C skips the default feedback request.
04:CDF5   8  16   LDA #$0D
04:CDF7   8  16   JSL $01802B       ; Submit $0D or $0E and preserve the caller status.
04:CDFB   8  16   LDA $09FF
04:CDFE   8  16   AND #$7F          ; Exclude the high HP flag from the subtraction.
04:CE00   8  16   SEC
04:CE01   8  16   SBC $0000         ; Subtract the byte left by the protection helper.
04:CE04   8  16   STA $09FF         ; Write the difference before testing for zero or underflow.
04:CE07   8  16   BEQ $04:CE17      ; Zero goes to the depleted branch.
04:CE09   8  16   BMI $04:CE17      ; A negative result also takes the depleted branch.
04:CE0B   8  16   LDA #$8E
04:CE0D   8  16   STA $0A7B         ; Write $8E for a surviving hit.
04:CE10   8  16   LDA #$80
04:CE12   8  16   TRB $0A7D         ; Clear bit 7 at $0A7D.
04:CE15   8  16   BRA $04:CE24      ; Join the common HP flag and direction logic.
```

### 04:CE17

Clamp depleted HP and record the contact side.

```asm
; Source    M   X   Instruction       Interpretation
04:CE17   8  16   STZ $09FF         ; Clamp a depleted or negative result to zero.
04:CE1A   8  16   LDA #$8C
04:CE1C   8  16   STA $0A7B         ; Write $8C for the depleted path.
04:CE1F   8  16   LDA #$80
04:CE21   8  16   TRB $0A7D         ; Clear bit 7 at $0A7D.
04:CE24   8  16   LDA #$80
04:CE26   8  16   TSB $09FF         ; Mark the HP byte on either outcome, including $80 for zero HP.
04:CE29   8  16   LDA #$00
04:CE2B   8  16   LDY $05           ; Word Y reads the source horizontal coordinate.
04:CE2D   8  16   CPY $09DD
04:CE30   8  16   BCC $04:CE34      ; A source left of the player selects zero. Equality and greater values select $40.
04:CE32   8  16   LDA #$40
04:CE34   8  16   STA $0A41         ; Store the side code.
04:CE37   8  16   SEP #$10          ; Restore byte indexes before returning.
04:CE39   8   8   LDA #$01
04:CE3B   8   8   RTL
```

### 04:CE3C

Adjust damage for X with body armor. The contact caller sets X16 and the alternate caller sets X8.

```asm
; Source    M   X   Instruction       Interpretation
04:CE3C   8  16   LDA $0A8E
04:CE3F   8  16   BNE $04:CE8E      ; A nonzero character selector bypasses every adjustment, including the minimum.
04:CE41   8  16   LDA $1FD1
04:CE44   8  16   BIT #$04          ; Test the body armor ownership bit.
04:CE46   8  16   BEQ $04:CE8E      ; Missing body armor also bypasses the helper.
04:CE48   8  16   LSR $0000         ; Shift the damage byte right once. The discarded low bit is never added back.
04:CE4B   8  16   LDA $1FFF
04:CE4E   8  16   AND #$C0
04:CE50   8  16   CMP #$C0
04:CE52   8  16   BNE $04:CE5E      ; The normal path requires both $80 and $40 and takes priority if both pairs are present.
04:CE54   8  16   DEC $0000         ; Apply one extra point of protection.
04:CE57   8  16   LDA #$80
04:CE59   8  16   TRB $1FFF         ; Consume only $80. The $40 allocation bit survives until cleanup.
04:CE5C   8  16   BRA $04:CE82      ; Go directly to the minimum check.
```

### 04:CE5E

Check both enhanced barrier flags.

```asm
; Source    M   X   Instruction       Interpretation
04:CE5E   8  16   LDA $1FFF
04:CE61   8  16   AND #$30
04:CE63   8  16   CMP #$30
04:CE65   8  16   BNE $04:CE6F      ; If the pair is incomplete, branch to the chip-dependent request.
04:CE67   8  16   DEC $0000         ; First decrement of the halved value.
04:CE6A   8  16   DEC $0000         ; Second decrement, preserving both enhanced bits.
04:CE6D   8  16   BRA $04:CE82      ; Proceed to the same minimum check.
```

### 04:CE6F

Create a normal request on an unprotected hit without the body chip.

```asm
; Source    M   X   Instruction       Interpretation
04:CE6F   8  16   LDA $1FD7
04:CE72   8  16   BIT #$40          ; Check chip bit $40 only after both complete-pair tests failed.
04:CE74   8  16   BNE $04:CE7D      ; The chip takes the enhanced request branch.
04:CE76   8  16   LDA #$80
04:CE78   8  16   TSB $1FFF         ; Set $80 without changing any other flags.
04:CE7B   8  16   BRA $04:CE82      ; A request alone grants no additional deduction on this hit.
```

### 04:CE7D

Set the enhanced request or finish the shared minimum-damage check.

```asm
; Source    M   X   Instruction       Interpretation
04:CE7D   8  16   LDA #$20
04:CE7F   8  16   TSB $1FFF         ; Set $20 for a body-chip request.
04:CE82   8  16   LDA $0000
04:CE85   8  16   BEQ $04:CE89      ; Replace zero with one.
04:CE87   8  16   BPL $04:CE8E      ; Return positive damage unchanged. Underflow from the extra decrements falls through.
04:CE89   8  16   LDA #$01
04:CE8B   8  16   STA $0000         ; Store one for zero or negative results.
04:CE8E   8  16   RTS               ; Return to the caller with the same index width as on entry.
```

### 04:D084

Alternate player damage path. The entry stubs select byte widths at $04:D066, $04:D06B or $04:D070.

```asm
; Source    M   X   Instruction       Interpretation
04:D084   8   8   LDA $09FE         ; Read the player damage byte instead of an external contact source.
04:D087   8   8   BEQ $04:D0B3      ; Zero skips protection and subtraction and joins the HP mark path. No sign test precedes this call.
04:D089   8   8   STA $0000         ; Use the same damage scratch byte as the contact path.
04:D08C   8   8   JSR $CE3C         ; Call the shared armor logic with byte indexes.
04:D08F   8   8   LDA $09FF
04:D092   8   8   AND #$7F          ; Isolate current HP.
04:D094   8   8   SEC
04:D095   8   8   SBC $0000         ; Subtract the adjusted damage.
04:D098   8   8   STA $09FF         ; Store the provisional result.
04:D09B   8   8   BEQ $04:D09F      ; A zero result reaches the depleted path.
04:D09D   8   8   BPL $04:D0B3      ; A positive result goes to the HP mark and feedback path.
04:D09F   8   8   STZ $09FF         ; Set depleted HP to zero for zero or negative results.
04:D0A2   8   8   LDA #$8C
04:D0A4   8   8   STA $0A7B         ; Record $8C.
04:D0A7   8   8   LDA #$80
04:D0A9   8   8   TRB $0A7D         ; Clear bit 7 at $0A7D.
04:D0AC   8   8   LDA #$80
04:D0AE   8   8   TSB $09FF         ; Set the HP flag even on depletion.
04:D0B1   8   8   PLP               ; The saved caller widths are restored before RTL at $04:D0B2.
```

### 04:D0B3

Feedback for the alternate nondepleted or zero-input path.

```asm
; Source    M   X   Instruction       Interpretation
04:D0B3   8   8   LDA #$80
04:D0B5   8   8   TSB $09FF         ; Set the HP flag even when the input damage was zero.
04:D0B8   8   8   LDA #$0D
04:D0BA   8   8   JSL $01802B       ; Submit feedback $0D.
04:D0BE   8   8   PLP               ; Restore caller status before RTL at $04:D0BF.
```

### 04:868B

One hurt recovery path checks the sign of the player animation byte before allocating.

```asm
; Source    M   X   Instruction       Interpretation
04:868B  16   8   SEP #$20          ; The word comparison at $04:8685 runs after REP #$20 at $04:8680. Switch back to byte A before reading the animation. Nearby LDX immediates at $04:8664 and $04:8673 are byte-sized.
04:868D   8   8   LDA $0F
04:868F   8   8   BPL $04:86B3      ; A clear marker skips this immediate request and goes to $04:86B3.
04:8691   8   8   JSR $87FA         ; A set marker runs the barrier allocator.
04:8694   8   8   LDA #$3C
04:8696   8   8   STA $6B           ; Write $3C to the player timer even if the allocator did not create an effect.
```

### 04:86B3

The alternate contact check can also reach the recovery allocator.

```asm
; Source    M   X   Instruction       Interpretation
04:86B3   8   8   JSR $B8FB         ; Call the local update before testing the player flags.
04:86B6   8   8   LDA $37
04:86B8   8   8   AND #$03
04:86BA   8   8   BIT $5E           ; Check whether $5E overlaps either selected low bit of $37.
04:86BC   8   8   BEQ $04:86CD      ; Skip this allocation path on no overlap.
04:86BE   8   8   JSR $A62A         ; Run the first local transition helper.
04:86C1   8   8   JSR $A78D         ; Run the second local transition helper.
04:86C4   8   8   JSR $87FA         ; Attempt barrier allocation on this path as well.
04:86C7   8   8   LDA #$3C
04:86C9   8   8   STA $6B           ; Write the same $3C timer.
04:86CB   8   8   STZ $0F           ; Clear the animation byte afterward.
```

### 04:876D

Additional recovery callback with M8 from $04:875F.

```asm
; Source    M   X   Instruction       Interpretation
04:876D   8   8   BIT $0F
04:876F   8   8   BPL $04:8783      ; A clear sign bit on player +$0F skips this call.
04:8771   8   8   JSR $87FA         ; Attempt barrier allocation with the animation marker set.
```

### 04:87FA

Choose a pending request, preferring the normal one.

```asm
; Source    M   X   Instruction       Interpretation
04:87FA   8   8   LDA $1FFF
04:87FD   8   8   BIT #$80
04:87FF   8   8   BNE $04:880C      ; Normal request $80 selects allocation mask $40.
04:8801   8   8   BIT #$20
04:8803   8   8   BEQ $04:8834      ; Neither request bit is present, so leave through the width-reset exit.
04:8805   8   8   LDA #$10
04:8807   8   8   STA $0000         ; Store allocation mask $10 for an enhanced request.
04:880A   8   8   BRA $04:8811      ; Continue with the common duplicate check.
```

### 04:880C

Handle requests on an already allocated effect.

```asm
; Source    M   X   Instruction       Interpretation
04:880C   8   8   LDA #$40
04:880E   8   8   STA $0000         ; Use $40 as the normal allocation mask.
04:8811   8   8   LDA $0000
04:8814   8   8   BIT $1FFF         ; Test the chosen allocation bit against the current flags.
04:8817   8   8   BEQ $04:8820      ; Only a missing allocation proceeds to the slot search.
04:8819   8   8   LDA #$A0
04:881B   8   8   TRB $1FFF         ; On a duplicate clear BOTH requests ($A0), leaving the allocation and slot untouched.
04:881E   8   8   BRA $04:8834      ; Return without resetting the effect timer.
```

### 04:8820

Find a free small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
04:8820   8   8   JSL $02D873       ; The pool search returns M8/X16 on both success and failure. Z indicates success.
```

### 04:8824

Commit a successful allocation using word X and byte A.

```asm
; Source    M   X   Instruction       Interpretation
04:8824   8  16   BNE $04:8834      ; On failure preserve the pending request and exit without allocating.
04:8826   8  16   DEC $0000,X       ; Decrement the free slot low byte from $00 to $FF, selecting its active dispatch path.
04:8829   8  16   LDA #$04
04:882B   8  16   STA $000A,X       ; Assign small-effect type $04.
04:882E   8  16   LDA $0000         ; Reload the selected allocation bit from shared scratch.
04:8831   8  16   TSB $1FFF         ; Set the allocation bit beside the still-present request bit.
04:8834   8  16   SEP #$30          ; Restore M8/X8 for all exits, including the early exits which already had X8.
04:8836   8   8   RTS
```

### 02:D873

The allocator checks twelve $20-byte slots from $0B48 to $0CA8 inclusive.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8   8   REP #$30          ; Use word A and X to test the two-byte slot header.
02:D875  16  16   LDX #$0B48        ; Start at the first slot.
02:D878  16  16   LDA $0000,X
02:D87B  16  16   BEQ $02:D8C1      ; A zero word branches to the success return with X still pointing to the slot.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Advance exactly one slot.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8
02:D886  16  16   BCC $02:D878      ; Repeat below the exclusive bound $0CC8.
02:D888  16  16   SEP #$20
02:D88A   8  16   LDA #$01          ; Pool full returns byte $01 with Z clear and X still wide.
02:D88C   8  16   RTL
```

### 02:D8C1

Pool success return.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together. X remains 16-bit for the caller to access the free slot.
02:D8C3   8  16   RTL
```

### 00:DC23

Effect update loop uses the same pool base and installs the slot as direct page. Initial byte widths are assumed until the first REP and SEP establish the exact dispatch widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DC23   8   8   REP #$20          ; Force word A for the initial address.
00:DC25  16   8   LDA #$0B48
00:DC28  16   8   TCD               ; Set D to the current slot address.
00:DC29  16   8   SEP #$30          ; Establish byte widths for effect dispatch.
00:DC2B   8   8   LDA $00
00:DC2D   8   8   BEQ $00:DC3E      ; Skip slots with an empty status byte.
00:DC2F   8   8   BPL $00:DC36      ; A positive status takes the separate display path.
00:DC31   8   8   JSR $DC4C         ; Negative status such as the allocated $FF enters the type dispatcher.
00:DC34   8   8   BRA $00:DC3E      ; Advance to the next slot.
```

### 00:DC36

Advance the small-effect scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DC36   8   8   LDA $0E
00:DC38   8   8   BPL $00:DC3E      ; Skip display when +$0E has no high bit.
00:DC3A   8   8   JSL $02D636       ; Submit the positive-status slot through the common display entry.
00:DC3E   8   8   REP #$21          ; Use word A and clear carry.
00:DC40  16   8   TDC
00:DC41  16   8   ADC #$0020        ; Add $20 to the current direct-page base.
00:DC44  16   8   CMP #$0CC8
00:DC47  16   8   BCC $00:DC28      ; Install the next direct page while below $0CC8.
00:DC49  16   8   SEP #$30          ; Return with byte registers.
00:DC4B   8   8   RTS
```

### 00:DC4C

Select the small-effect wrapper by type.

```asm
; Source    M   X   Instruction       Interpretation
00:DC4C   8   8   SEP #$20
00:DC4E   8   8   LDA #$80
00:DC50   8   8   TRB $0E           ; Clear the previous high flag in +$0E.
00:DC52   8   8   LDA $0A           ; Load the effect type stored by the allocator.
00:DC54   8   8   ASL A             ; Double type $04 into byte offset $08.
00:DC55   8   8   TAX
00:DC56   8   8   JMP ($F8A4,X)     ; Read the bank-$00 word at $F8A4 + $08. No index bound check here.
```

### 00:F8C9

Type $04 bridge to the body barrier.

```asm
; Source    M   X   Instruction       Interpretation
00:F8C9   8   8   JSL $018671       ; Long call enters bank $01 with the slot still addressing the direct page.
00:F8CD   8   8   RTS               ; Return to the scan loop after the effect returns.
```

### 01:8671

Initialize the slot once, then reject cancellation conditions before updating the phase.

```asm
; Source    M   X   Instruction       Interpretation
01:8671   8   8   LDX $01
01:8673   8   8   BNE $01:86AB      ; A nonzero initialization byte skips setup.
01:8675   8   8   INC $01           ; Mark initialized.
01:8677   8   8   STZ $02           ; Begin phase $00.
01:8679   8   8   LDA #$38
01:867B   8   8   STA $18           ; Seed +$18 with $38.
01:867D   8   8   LDA #$00
01:867F   8   8   STA $12           ; Clear +$12.
01:8681   8   8   LDA #$03
01:8683   8   8   STA $1C           ; Initialize the intermittent display counter to three.
01:8685   8   8   LDA $09E9
01:8688   8   8   AND #$30
01:868A   8   8   ORA #$04
01:868C   8   8   STA $11           ; Copy player bits $30 and include $04.
01:868E   8   8   REP #$20
01:8690  16   8   LDA #$012C
01:8693  16   8   STA $1A           ; Write the full $012C lifetime as a word.
01:8695  16   8   SEP #$20
01:8697   8   8   LDA #$65
01:8699   8   8   STA $16           ; Select animation family $65.
01:869B   8   8   LDA #$00
01:869D   8   8   JSL $04B967       ; Start selector zero. The animation setter saves and restores status.
01:86A1   8   8   LDA $0F
01:86A3   8   8   STA $10           ; Remember the initial animation byte.
01:86A5   8   8   LDY #$26
01:86A7   8   8   JSL $00872F       ; Queue the initial update using Y=$26. The called path selects byte widths at $00:8799.
01:86AB   8   8   LDA $0A8E
01:86AE   8   8   BNE $01:86C2      ; Cancel for a nonzero character selector.
01:86B0   8   8   LDA $09DA
01:86B3   8   8   CMP #$2C
01:86B5   8   8   BEQ $01:86C2      ; Cancel for player state $2C.
01:86B7   8   8   CMP #$76
01:86B9   8   8   BEQ $01:86C2      ; Also cancel for state $76.
01:86BB   8   8   LDA $09FF
01:86BE   8   8   AND #$7F
01:86C0   8   8   BNE $01:86C5      ; Dispatch only if the low seven HP bits are nonzero.
01:86C2   8   8   JMP $8721         ; All cancellation exits share the same cleanup.
```

### 01:86C5

Use an already doubled phase offset.

```asm
; Source    M   X   Instruction       Interpretation
01:86C5   8   8   LDX $02           ; Load $00, $02 or $04 directly into byte X.
01:86C7   8   8   JMP ($86CA,X)     ; Read the corresponding 16-bit handler address in bank $01. There is no range guard.
```

### 01:86D0

Finish formation on the sign marker, selecting the normal phase when both enhanced bits are clear.

```asm
; Source    M   X   Instruction       Interpretation
01:86D0   8   8   LDA $0F
01:86D2   8   8   BPL $01:86F1      ; Before the marker skip selection and advance the formation animation.
01:86D4   8   8   LDA $1FFF
01:86D7   8   8   BIT #$30          ; Test either enhanced flag, a weaker condition than the requirement for extra damage protection.
01:86D9   8   8   BNE $01:86E7      ; Any bit in $30 selects the enhanced phase.
01:86DB   8   8   INC $02           ; The two increments turn $00 into byte offset $02.
01:86DD   8   8   INC $02
01:86DF   8   8   LDA #$01
01:86E1   8   8   JSL $04B967       ; Load selector $01 for normal protection.
01:86E5   8   8   BRA $01:86F1      ; Transition still uses the formation update and display path.
```

### 01:86E7

Select enhanced protection or finish the formation update.

```asm
; Source    M   X   Instruction       Interpretation
01:86E7   8   8   LDA #$04
01:86E9   8   8   STA $02           ; Set phase offset $04.
01:86EB   8   8   LDA #$02
01:86ED   8   8   JSL $04B967       ; Load selector $02.
01:86F1   8   8   JSR $872C         ; Copy player coordinates and advance animation on every formation update.
01:86F4   8   8   JML $02D636       ; Submit for display without decrementing the lifetime, even on the transition update.
```

### 01:86F8

Normal active phase and shared intermittent display.

```asm
; Source    M   X   Instruction       Interpretation
01:86F8   8   8   REP #$20
01:86FA  16   8   DEC $1A           ; Decrement lifetime as a word.
01:86FC  16   8   SEP #$20
01:86FE   8   8   BEQ $01:8721      ; Zero expires the effect before the follow update.
01:8700   8   8   LDA $1FFF
01:8703   8   8   BIT #$80
01:8705   8   8   BEQ $01:8721      ; A consumed normal request also expires it. Enhanced phase bypasses this test.
01:8707   8   8   JSR $872C         ; Follow the player and advance animation even when the effect will not be submitted.
01:870A   8   8   DEC $1C           ; Count down one active controller visit. There can be two per actor update.
01:870C   8   8   BEQ $01:870F      ; Submit only when the display counter reaches zero.
01:870E   8   8   RTL               ; Return without display.
```

### 01:870F

Reload the three-update display counter.

```asm
; Source    M   X   Instruction       Interpretation
01:870F   8   8   LDA #$03
01:8711   8   8   STA $1C           ; Reset to three.
01:8713   8   8   JML $02D636       ; Submit this active update to the display routine.
```

### 01:8717

Enhanced active phase.

```asm
; Source    M   X   Instruction       Interpretation
01:8717   8   8   REP #$20
01:8719  16   8   DEC $1A           ; Decrement the same word lifetime.
01:871B  16   8   SEP #$20
01:871D   8   8   BEQ $01:8721      ; Expire on zero.
01:871F   8   8   BRA $01:8707      ; Join at the follow update without checking either request bit. A duplicate recovery can therefore leave an effect running with only $10.
```

### 01:8721

Release all barrier flags and retire the slot.

```asm
; Source    M   X   Instruction       Interpretation
01:8721   8   8   SEP #$20
01:8723   8   8   LDA #$F0
01:8725   8   8   TRB $1FFF         ; Clear the high nibble only. Low bits in the global byte survive.
01:8728   8   8   JML $02D928       ; Tail call the slot cleaner, which clears words +$00, +$02 and +$0E.
```

### 01:872C

Position, animation advance and conditional update queue.

```asm
; Source    M   X   Instruction       Interpretation
01:872C   8   8   REP #$20
01:872E  16   8   LDA $09DD
01:8731  16   8   STA $05           ; Copy the player integer X word.
01:8733  16   8   LDA $09E0
01:8736  16   8   STA $08           ; Copy the player integer Y word.
01:8738  16   8   JSL $04B94A       ; Advance the animation with M16/X8. Its status is saved and restored via PHP and PLP.
01:873C  16   8   SEP #$20
01:873E   8   8   BIT $17
01:8740   8   8   BPL $01:8755      ; Skip the queue check without bit 7 at +$17.
01:8742   8   8   LDA $0F
01:8744   8   8   CMP $10
01:8746   8   8   STA $10           ; Save the new byte after the comparison. STA preserves the zero flag.
01:8748   8   8   BEQ $01:8755      ; Skip a repeated byte.
01:874A   8   8   AND #$0F          ; Only the low nibble selects the queued entry.
01:874C   8   8   CLC
01:874D   8   8   ADC #$13
01:874F   8   8   ASL A             ; Double the sum of that nibble and $13 for the index in Y.
01:8750   8   8   TAY
01:8751   8   8   JSL $00872F       ; Queue the changed entry through the initialization helper.
01:8755   8   8   RTS
```

### 02:D928

Effect release resets the two-byte free test while leaving the prior timer storage untouched.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear status and initialization together.
02:D92C  16   8   STZ $02           ; Clear the phase and adjacent byte.
02:D92E  16   8   STZ $0E           ; Clear display and animation bytes. The next allocation initializes its own lifetime.
02:D930  16   8   SEP #$20          ; Return to byte A.
02:D932   8   8   RTL
```

### 00:D98B

Player update and possible early gated weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D98B   8   8   JSL $048000       ; DBR $06, M8/X8 in these controls. On the last supplied hurt update X recovers and requests the effect before any actor scan.
00:D98F   8   8   STZ $0A04         ; Clear the player byte at +$2C.
00:D992   8   8   LDA $1F35         ; First read of the order counter.
00:D995   8   8   BNE $00:D9B1      ; A nonzero value bypasses both early pools, regardless of sign.
00:D997   8   8   LDA $1F25         ; Choose gated weapons for any nonzero value.
00:D99A   8   8   BEQ $00:D9A1
00:D99C   8   8   JSR $DBC1         ; Nine weapon slots from $10D8 through $12D8.
00:D99F   8   8   BRA $00:D9A4      ; Re-read the scan gate after the weapons.
```

### 00:D9A1

Early normal weapon scan and independent auxiliary gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A1   8   8   JSR $DB9F         ; A charged Frost Shield can change $1F35 at $01:BAEA before this call returns.
00:D9A4   8   8   LDA $1F25         ; Recheck $1F25 only. No second $1F35 test yet.
00:D9A7   8   8   BEQ $00:D9AE
00:D9A9   8   8   JSR $DC23         ; Gated auxiliary pass still accepts the negative barrier header.
00:D9AC   8   8   BRA $00:D9B1      ; Continue with the projectile pool.
```

### 00:D9AE

Early normal auxiliary call and intervening work.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AE   8   8   JSR $DC06         ; On the first charged release this runs with $1F35 already one.
00:D9B1   8   8   LDA $1F26         ; Default gates visit $DC59, $DAA0 and $DCC0 in order before the second test at $D9D8.
```

### 00:D9D8

Late pair admitted from a fresh read, not the earlier branch result.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D8   8   8   LDA $1F35         ; On first release the zero-to-one change admits both passes. The next two updates admit only this pair.
00:D9DB   8   8   BEQ $00:D9F7      ; Zero goes directly to $D9F7.
00:D9DD   8   8   LDA $1F25         ; Read the gate before the late weapon pass.
00:D9E0   8   8   BEQ $00:D9E7
00:D9E2   8   8   JSR $DBC1         ; Use the alternate weapon walker.
00:D9E5   8   8   BRA $00:D9EA      ; Join the gate for the last auxiliary pass.
```

### 00:D9E7

The final auxiliary test is independent of any weapon retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E7   8   8   JSR $DB9F         ; A last Frost Shield retiring via $01:BD3C can change $1F35 back to zero here.
00:D9EA   8   8   LDA $1F25         ; Only $1F25 is read again.
00:D9ED   8   8   BEQ $00:D9F4
00:D9EF   8   8   JSR $DC23         ; Gated auxiliary scan.
00:D9F2   8   8   BRA $00:D9F7      ; Continue to the collision gate.
```

### 00:D9F4

Late normal auxiliary call.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F4   8   8   JSR $DC06         ; Use the same actor records and current state. There is no per-frame barrier lock.
```

### 00:DC06

Normal auxiliary scan as observed from program bank $00. The $80 mirror is in x3-pool-f8a4-00.

```asm
; Source    M   X   Instruction       Interpretation
00:DC06   8   8   REP #$20          ; Word A loads $0B48 and transfers it to D. The caller does not restore the incoming D at this boundary.
00:DC08  16   8   LDA #$0B48
00:DC0B  16   8   TCD
00:DC0C  16   8   SEP #$30          ; Force byte registers at every slot.
00:DC0E   8   8   LDA $00           ; Only the low status byte selects work. The allocator tests a full word.
00:DC10   8   8   BEQ $00:DC15
00:DC12   8   8   JSR $DC4C         ; Dispatch each nonzero slot with D at its base.
00:DC15   8   8   REP #$21          ; Word A, clear carry, step by $20.
00:DC17  16   8   TDC
00:DC18  16   8   ADC #$0020
00:DC1B  16   8   CMP #$0CC8        ; Compare the computed next address with exclusive end $0CC8.
00:DC1E  16   8   BCC $00:DC0B
00:DC20  16   8   SEP #$30          ; Last slot $0CA8 remains in D. A=$0CC8, C=Z=1, N=V=0, both widths return to eight.
00:DC22   8   8   RTS
```

### 01:BAE7

First charged Frost Shield pass. This is a weapon direct page, distinct from the barrier.

```asm
; Source    M   X   Instruction       Interpretation
01:BAE7   8   8   INC $0A55         ; Increment arm occupancy.
01:BAEA   8   8   INC $1F35         ; Increment the ordering count before the early auxiliary call.
```

### 01:BD36

Control with a single retiring weapon in the late pair.

```asm
; Source    M   X   Instruction       Interpretation
01:BD36   8   8   DEC $0A0D         ; Outer $0A and nonzero inner byte select the removal edge. Decrement the shot count.
01:BD39   8   8   DEC $0A55         ; Release one arm count.
01:BD3C   8   8   DEC $1F35         ; A one-to-zero change does not cancel the late auxiliary call.
01:BD3F   8   8   JML $02D933       ; Tail to the common weapon clear.
```

## Sources

- `docs/parity/player-armor-source.json`
- `XSharp/Engine/Players/X3BodyBarrierControl.cs`
- `XSharp.Tests/X3BodyBarrierTests.cs`
- `XSharp.Tests/Fixtures/Armor/x3-body-barrier-capture.json`
- `XSharp.Tests/Fixtures/Armor/x3-body-barrier.csv`
- `docs/parity/native-code/x3/x3-pool-f8a4-00.md`
- `docs/parity/native-code/x3/x3-shared-01bad9.md`
- `docs/parity/native-code/x3/x3-shared-01befe.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`
- `XSharp/Engine/Entities/Effects/X3BodyBarrierEffect.cs`
- `XSharp.Tests/PlayerBodyBarrierIntegrationTests.cs`
- `XSharp.Tests/FrostShieldIntegrationTests.cs`

## Open questions

- The existing controlled fixture has 1,524 rows and matches its capture-manifest digest. Its four cases enter the slot at step 21 and leave formation at step 29 with lifetime 300. Normal consumption at step 80 was forced by clearing a request bit. Other cases expire at step 329. This evidence does not reproduce natural hit acceptance or prove damage arithmetic dynamically.
- The earlier fixture did not sample either damage caller. New standalone CPU tests exercise $04:CE3C with damage eight and with X wearing body armor, and exercise the recovery path and both pass orders. They supply action $0E/00 instead of running a contact. The alternate caller does not reject high-bit input here. Its attainable input range remains unverified.
- The reviewed recovery sites do not establish every possible caller or the meaning of all player transition flags. Unknown low bits of $1FFF are outside the barrier model. Display submission is distinct from proving final pixels or visibility.
- Regression. test_x3_secondary_scan.py uses X3/01 flat terrain, $1FD1=6, $1FD7=0 or $40, damage eight and supplied hurt action $0E/00. The real recovery calls $04:87FA on update 21 and allocates $0B48 before the early scan. Relative t0 starts formation there, t8 selects phase 2 or 4, and t9 reaches lifetime 299 with flicker 2. Supplying charged release at t10, with the first or last weapon slot free, reaches 297 with flicker 3 and +$0E bit 7 set. No request and all nine slots reserved both give 298 with flicker 1 and bit 7 clear. The reservation controls set only high header bytes. Starting the same release at synthetic lifetime two clears the slot and flags inside the second pass.
- Held control. Supply only mapped Shot held with no new edge on t1..147, then release at t148. Charge reaches counter 146 and phase eight. In both armor variants the weapon enters $10D8 and the barrier drops from 161 through 160 to 159 in this single update. This excludes a supplied charged request as a prerequisite. The player, foreground, charged weapon selection and damage setup remain controlled. No controller mapper, scene timing or final pixels are claimed.
- The two bank aliases resolve all eleven tested indices to the same long callees with M8/X8, X=A low=twice the ID, C=N=0, Z set for zero, V unchanged. Synthetic positive gated records with previous submission pass for relative X from -32 through 287 and Y from -32 through 255. The next pixel on each side clears +$0E. Prior bit 7 clear skips the camera call.
- XSharp comparison at 62966228. The real X3BodyBarrierEffect advances on spawn and on later Think calls. BaseEngine.AdvanceEntityControllers and DispatchRemainingActors visit it once even when the new charged weapon requests the late pass. In controlled tests with the actual effect, weapon and controller scheduler, the first differing lifetime is 298 versus native 297 on t10, or 160 versus 159 on held release t148. The no-request and full-weapon controls agree. This does not compare renderer output, complete input mapping, or the managed limit for auxiliary effects.
