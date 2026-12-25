# X3 — Victoroid Customer armor link and grenade cycle

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The two roster names share type 3 ID $1E. The Customer name corresponds to subtype $01 in the six placements of decimal stage 11. The two subtype $00 records are confined to stage 4. No other subtype for this ID occurred in the 15 bank-$3C streams, including alternate stage 14. The body tests zero versus nonzero and creates a distinct projectile $0E subtype $04 as its armor receiver. Grenades use that projectile ID with subtype $00. The body and receiver hold reciprocal low WRAM addresses at +$3E. The two objects use separate dispatch and lifetime fields. The six Customer records match the default 11.xlevel stream and original_object subtype values at (736,1680), (832,1456), (1008,1136), (1152,1184), (3392,1648) and (3552,1968). The bank-$3C directory at $CE4B leads to normal records at $3C:DCA0 and $3C:DCA8 and Customer records at $3C:F5DC, $3C:F5EC, $3C:F628, $3C:F630, $3C:F731 and $3C:F758. On the ordinary path the projectile pass precedes the actor pass. Provided both slots are reached, a surviving receiver hit can affect the body within that cycle and the final destruction tick permits immediate normal initialization.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body slot | +$3E | 2 | Low WRAM address of the armor receiver. Only a successful request writes this link. | `07:D80E`, `07:D4CA` |
| Receiver slot | +$3E | 2 | Low WRAM address of the body. The receiver checks status and phase, with no ID or reciprocal-link check here. | `07:D80B`, `04:FCA5`, `04:FD24` |
| Body slot | +$00 | 1 | Status. The linked receiver retires when the status is zero. | `00:DCC8`, `04:FCA7` |
| Body slot | +$01 | 1 | Outer phase index. The receiver checks for four and can restore zero after its own destruction. | `07:D41D`, `07:D439`, `07:D4EC`, `04:FCAC`, `04:FD29` |
| Body slot | +$02 | 1 | Action offset. Zero selects regular shots, two selects grenades, four selects the jump and six selects waiting. | `07:D43D`, `07:D4BF`, `07:D6FA`, `07:D627`, `07:D705`, `07:D715` |
| Body slot | +$0A | 1 | Type 3 actor ID. Both roster names resolve through $1E. | `00:DD20` |
| Body slot | +$0B | 1 | Variant byte. Every nonzero value takes the Customer path. Receiver completion writes zero. | `07:D45A`, `07:D4C4`, `07:D6E0`, `07:D70A`, `04:FD26`, `07:D7A8` |
| Body slot | +$0F | 1 | Animation marker. During grenades exactly one means release and other nonzero values advance recovery. | `07:D614` |
| Body slot | +$11 | 1 | Attributes including bit 6 for the muzzle side. A receiver hit clears bits one through three. | `07:D4AB`, `07:D4DF`, `07:D74C` |
| Body slot | +$20 | 2 | Body bounds address $C129 in the ordinary actor data bank. | `07:D456` |
| Body slot | +$35 | 1 | Regular port selector. The optional upper shot temporarily substitutes value two. | `07:D443`, `07:D5CD`, `07:D65B`, `07:D661` |
| Body slot | +$36 | 1 | Countdown reused by wait, the arm cycle and the grenade recovery. | `07:D44F`, `07:D5D1`, `07:D5D9`, `07:D63B`, `07:D641`, `07:D6DC`, `07:D6EE` |
| Body slot | +$38 | 1 | Remaining attempts, three for the normal sequence and four for grenades. Pre-decrement parity selects a muzzle. | `07:D5C7`, `07:D61F`, `07:D6EA`, `07:D6FF`, `07:D745` |
| Body slot | +$39 | 1 | Arm-sequence latch. Windup sets it. The fourth grenade attempt and body initialization clear it. | `07:D43F`, `07:D5A6`, `07:D623`, `07:D6E4` |
| Body slot | +$3A | 1 | Upper-shot attempt latch, consumed even on failed allocation. This is a separate record from the receiver hit marker. | `07:D643`, `07:D652`, `07:D665` |
| Projectile slot | +$00 | 1 | Status. Activation increments the byte and armor setup sets bit 6. Allocation requires the whole status and phase word to be zero. | `02:D8E3`, `07:D72B`, `07:D7E2`, `04:FBF0`, `02:D935` |
| Projectile slot | +$01 | 1 | Projectile outer phase. Four queues impact or release, distinguished by action. | `04:FB24`, `04:FB3C`, `04:FC3A`, `04:FC8C`, `04:FD1E` |
| Projectile slot | +$02 | 1 | Even action index. Four selects active receiver processing or silent cleanup, depending on phase. | `04:FB3E`, `04:FC07`, `04:FC32`, `04:FC45`, `04:FD20` |
| Projectile slot | +$03 | 1 | Receiver substate. Offset zero invokes weapons, two runs destruction. | `04:FB40`, `04:FCB5`, `04:FCDB`, `04:FC53` |
| Projectile slot | +$0A | 1 | The receiver and grenade both use projectile ID $0E. | `07:D730`, `07:D7E7`, `00:DCB9`, `07:D791` |
| Projectile slot | +$0B | 1 | Even subtype offset into the initializer table. Zero selects grenade, two selects horizontal shot and four selects receiver. | `07:D742`, `07:D7F6`, `04:FB4A`, `04:FC49`, `07:D7A0` |
| Projectile slot | +$1A | 2 | Signed grenade horizontal speed. The difference from body X to player X is multiplied by eight in word arithmetic. | `07:D778` |
| Projectile slot | +$1C | 2 | Signed native vertical speed. The grenade starts at positive $0400, upward. | `04:FB69` |
| Projectile slot | +$1E | 1 | Gravity magnitude $40, subtracted from upward speed before displacement. | `04:FB74`, `04:FC6B` |
| Projectile slot | +$20 | 2 | Ordinary-bank bounds pointer. Grenade $D295 and armor $D2A9. | `04:FC01`, `04:FB6E` |
| Projectile slot | +$26 | 1 | Contact byte. Six on the grenade and ten on the armor, whose active handler has no direct player contact call. | `04:FBE8`, `04:FB58` |
| Projectile slot | +$27 | 1 | HP. Ten on the armor and nine on the grenade. | `04:FBE6`, `04:FB5C` |
| Projectile slot | +$28 | 1 | Damage row. The allocation default of three is overwritten by two on armor or $0D on grenades. | `02:D8FC`, `04:FBF6`, `04:FB62` |
| Projectile slot | +$35 | 1 | Armor destruction countdown, initialized to 96. Fragments are tested before decrementing. | `04:FCD7`, `04:FC5B`, `04:FD00`, `04:FD18` |
| Projectile slot | +$3A | 1 | Armor hit marker, reset before each admitted receiver update. Set only on a nonzero, nonnegative weapon result. | `04:FBF2`, `04:FCA1`, `04:FCD2`, `07:D4CC` |
| Low WRAM | $0A07 | 1 | Player byte used directly as the nonzero upper-shot condition. | `07:D64D` |
| Low WRAM | $1F26 | 1 | Projectile scheduling mode. Zero selects the ordinary eight-slot scan. | `00:D9B1`, `00:DC68` |
| Low WRAM | $1F27 | 1 | Actor scheduling mode. Zero selects the ordinary fifteen-slot scan. | `00:D9CB`, `00:DCCF` |
| ROM data bank $06 | $C133 | 16 | Four signed X,Y word pairs. Offsets zero, four, eight and twelve encode (-2,-26), (-14,-26), (2,-26) and (14,-26). | `07:D75C`, `07:D765` |
| Horizontal projectile slot | +$37 | 1 | Copy of the firing body subtype, independent of the shot's subtype two. | `07:D7AA` |
| Body slot | +$05 | 2 | Integer X copied to the receiver and used as the origin for both grenade muzzle and launch speed calculations. | `07:D800`, `07:D759`, `07:D76B` |
| Body slot | +$08 | 2 | Integer Y copied to the receiver and added to the grenade muzzle displacement. | `07:D805`, `07:D762` |
| Low WRAM | $09DD | 2 | Player integer X. Subtraction and two's-complement negation precede three shifts in word A. | `07:D76E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA6B` | `9D FB` | `00` | `00:FB9D` | `00:DD24` | Both body variants use the entry at $FA2F + 2 * $1E. |
| `00:FB9E` | `1D D4 07` | encoded | `07:D41D` | `00:FB9D` | The event veneer calls the shared body handler across banks. |
| `00:F8F4` | `7F F9` | `00` | `00:F97F` | `00:DCBD` | Projectile directory at $F8D8 plus twice $0E. |
| `07:D423` | `2F D4` | `07` | `07:D42F` | `07:D41F` | Shared body initialization at phase zero. |
| `07:D425` | `A9 D4` | `07` | `07:D4A9` | `07:D41F` | Active body phase two. |
| `07:D4FC` | `76 D5` | `07` | `07:D576` | `07:D4C1` | Ordinary arm sequence. |
| `07:D4FE` | `14 D6` | `07` | `07:D614` | `07:D4C1` | Grenade action for the armored body. |
| `07:D500` | `68 D6` | `07` | `07:D668` | `07:D4C1` | Jump action, gated off by a nonzero subtype while waiting. |
| `07:D502` | `DC D6` | `07` | `07:D6DC` | `07:D4C1` | Wait and choose the next action. |
| `04:FB2A` | `36 FB` | `04` | `04:FB36` | `04:FB26` | Projectile phase zero initializes the subtype. |
| `04:FB2C` | `22 FC` | `04` | `04:FC22` | `04:FB26` | Projectile phase two runs the active gate. |
| `04:FB2E` | `45 FC` | `04` | `04:FC45` | `04:FB26` | Projectile phase four distinguishes silent release, impact and alternate armor destruction. |
| `04:FB50` | `56 FB` | `04` | `04:FB56` | `04:FB4C` | Subtype zero initializes a grenade. |
| `04:FB52` | `81 FB` | `04` | `04:FB81` | `04:FB4C` | Subtype two initializes a horizontal shot. |
| `04:FB54` | `E4 FB` | `04` | `04:FBE4` | `04:FB4C` | Subtype four initializes the armor. |
| `04:FC3F` | `67 FC` | `04` | `04:FC67` | `04:FC34` | Grenade movement and ordered collisions. |
| `04:FC41` | `91 FC` | `04` | `04:FC91` | `04:FC34` | Horizontal shot update. |
| `04:FC43` | `A1 FC` | `04` | `04:FCA1` | `04:FC34` | Armor ownership and substate dispatch. |
| `04:FCC4` | `C8 FC` | `04` | `04:FCC8` | `04:FCB7` | Armor weapon checks. |
| `04:FCC6` | `DE FC` | `04` | `04:FCDE` | `04:FCB7` | Armor destruction countdown and handover. |
| `00:F980` | `24 FB 04` | encoded | `04:FB24` | `00:F97F` | The projectile veneer calls the controller shared by three subtypes. |
| `07:D7DD` | `DE D8 02` | encoded | `02:D8DE` | `07:D7DC` | Request a receiver slot. |
| `07:D724` | `DE D8 02` | encoded | `02:D8DE` | `07:D723` | Request a grenade slot. |
| `04:FCC9` | `74 CB 04` | encoded | `04:CB74` | `04:FCC8` | Weapon check against the armor. |
| `04:FC63` | `33 D9 02` | encoded | `02:D933` | `04:FC62` | Release the projectile record. |
| `04:FC6C` | `C2 D7 02` | encoded | `02:D7C2` | `04:FC6B` | Apply acceleration and integrate velocity. |
| `07:D4E2` | `31 CB 04` | encoded | `04:CB31` | `07:D4E1` | Shared body player and vehicle contact route. |
| `07:D4D6` | `74 CB 04` | encoded | `04:CB74` | `07:D4D5` | Body weapon check when subtype is zero. |
| `07:D430` | `5C E1 02` | encoded | `02:E15C` | `07:D42F` | Common enemy descriptor setup. |
| `04:FCFD` | `FB D6 04` | encoded | `04:D6FB` | `04:FCFC` | Destruction effect service before countdown. |
| `07:D479` | `DA D7` | `07` | `07:D7DA` | `07:D478` | Only nonzero subtypes request a linked receiver. |
| `07:D61D` | `23 D7` | `07` | `07:D723` | `07:D61C` | Release a grenade on marker one. |
| `07:D65E` | `84 D7` | `07` | `07:D784` | `07:D65D` | Horizontal shot with port two temporarily selected. |
| `07:D47E` | `13 D8` | `07` | `07:D813` | `07:D47D` | Variant selector adjustment. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Per-slot enemy dispatch. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Per-slot projectile dispatch. |
| `00:D9BC` | `59 DC` | `00` | `00:DC59` | `00:D9BB` | Ordinary projectile scan. |
| `00:D9D6` | `C0 DC` | `00` | `00:DCC0` | `00:D9D5` | Ordinary enemy scan later in the same path. |
| `07:D454` | `29 C1` | `06` | `06:C129` | `07:D453` | Immediate body bounds pointer for +$20. |
| `04:FBFF` | `A9 D2` | `06` | `06:D2A9` | `04:FBFE` | Immediate armor bounds pointer for +$20. |
| `04:FB6C` | `95 D2` | `06` | `06:D295` | `04:FB6B` | Immediate grenade bounds pointer for +$20. |
| `07:D785` | `DE D8 02` | encoded | `02:D8DE` | `07:D784` | The horizontal shot request competes with armor and grenades for projectile records. |
| `04:FD15` | `C0 D9 02` | encoded | `02:D9C0` | `04:FD14` | Fragment request using index $1B before the receiver decrements its timer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D41D

Shared Victoroid actor entry. The outer phase is a byte offset into a same-bank word table.

```asm
; Source    M   X   Instruction       Interpretation
07:D41D   8   8   LDX $01           ; Select a phase from the byte at +$01, independently of the roster subtype.
07:D41F   8   8   JSR ($D423,X)     ; Offset zero reaches common setup. Offset two reaches the body controller.
07:D422   8   8   RTL               ; Return to the type 3 veneer after the selected routine returns.
```

### 07:D614

A zero result waits. The exact marker one attempts a release, and all other nonzero values enter recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:D614   8   8   LDA $0F           ; Read the complete marker byte.
07:D616   8   8   BEQ $07:D667      ; A zero marker leaves the counters alone.
07:D618   8   8   CMP #$01
07:D61A   8   8   BNE $07:D635      ; Only the exact value one releases a grenade. Any other nonzero value takes the recovery branch.
07:D61C   8   8   JSR $D723         ; Try one grenade. Successful allocation restores byte indexes and failure leaves word indexes.
```

### 07:D635

Recovery begins on a nonzero marker other than one.

```asm
; Source    M   X   Instruction       Interpretation
07:D635   8   8   LDA #$0F
07:D637   8   8   JSL $04B967       ; Request idle before decrementing the countdown.
07:D63B   8   8   DEC $36           ; Consume one recovery count on this visit.
07:D63D   8   8   BNE $07:D64D      ; A nonzero remainder may allow the extra horizontal shot.
07:D63F   8   8   LDA #$10
07:D641   8   8   STA $36           ; Reload 16 only at zero.
07:D643   8   8   STZ $3A           ; Clear the upper-shot latch for the next release interval.
07:D645   8   8   LDA #$18
07:D647   8   8   JSL $04B967       ; Select the next grenade state.
07:D64B   8   8   BRA $07:D667      ; This reset visit does not try an upper shot.
```

### 07:D64D

Optional upper shot. The test uses the player byte itself and a separate body latch.

```asm
; Source    M   X   Instruction       Interpretation
07:D64D   8   8   LDA $0A07         ; Read player +$2F at absolute $0A07.
07:D650   8   8   BEQ $07:D667      ; Zero suppresses the attempt.
07:D652   8   8   LDA $3A
07:D654   8   8   BNE $07:D667      ; A nonzero +$3A means an attempt was already made.
07:D656   8   8   LDA $35
07:D658   8   8   PHA               ; Save the previous horizontal port index.
07:D659   8   8   LDA #$02
07:D65B   8   8   STA $35           ; Force index two for the auxiliary shot.
07:D65D   8   8   JSR $D784         ; Try the shared horizontal-shot allocator.
```

### 07:D6DC

On expiry, the Customer selects grenades only after starting its ordinary volley.

```asm
; Source    M   X   Instruction       Interpretation
07:D6DC   8   8   DEC $36           ; Decrement the wait timer.
07:D6DE   8   8   BNE $07:D70A      ; A remaining count checks the normal-only interruption route.
07:D6E0   8   8   LDA $0B
07:D6E2   8   8   BEQ $07:D6FD      ; Subtype zero always resumes the ordinary sequence.
07:D6E4   8   8   LDA $39
07:D6E6   8   8   BEQ $07:D6FD      ; Normal attacks come first while +$39 is clear. The first arm windup sets this latch before any projectile succeeds.
07:D6E8   8   8   LDA #$04
07:D6EA   8   8   STA $38           ; Schedule four attempts, independent of the earlier projectile allocation results.
07:D6EC   8   8   LDA #$10
07:D6EE   8   8   STA $36           ; Initialize a 16-count recovery interval.
07:D6F0   8   8   STZ $37           ; Reset +$37. The upper-shot latch at +$3A is a separate byte.
07:D6F2   8   8   LDA #$18
07:D6F4   8   8   JSL $04B967       ; Request the grenade selector.
07:D6F8   8   8   LDA #$02
07:D6FA   8   8   STA $02           ; Select action offset two.
07:D6FC   8   8   RTS               ; Return before evaluating a release marker.
```

### 07:D6FD

Shared initial or post-grenade selection.

```asm
; Source    M   X   Instruction       Interpretation
07:D6FD   8   8   LDA #$03
07:D6FF   8   8   STA $38           ; Prepare three normal shots.
07:D701   8   8   LDA #$01
07:D703   8   8   STA $36           ; Set the first countdown to one.
07:D705   8   8   STZ $02           ; Select the normal arm action.
07:D707   8   8   STZ $03           ; Clear its substate.
07:D709   8   8   RTS
```

### 07:D723

Grenade allocation receives the body direct page and a byte accumulator.

```asm
; Source    M   X   Instruction       Interpretation
07:D723   8   8   JSL $02D8DE       ; Request a projectile before changing any child record. The allocator leaves word X and byte A.
```

### 07:D729

Create projectile $0E subtype zero and compute an alternating muzzle and an independent body-relative speed.

```asm
; Source    M   X   Instruction       Interpretation
07:D729   8  16   REP #$10          ; Ensure word indexes for the slot address and port index.
07:D72B   8  16   INC $0000,X       ; Activate the selected slot.
07:D72E   8  16   LDA #$0E
07:D730   8  16   STA $000A,X       ; Set its projectile ID to $0E.
07:D733   8  16   LDA $18
07:D735   8  16   STA $0018,X       ; Copy body field +$18.
07:D738   8  16   LDA $16
07:D73A   8  16   STA $0016,X       ; Copy body field +$16.
07:D73D   8  16   LDA $11
07:D73F   8  16   STA $0011,X       ; Copy the facing and attribute byte.
07:D742   8  16   STZ $000B,X       ; Subtype zero selects the grenade initializer.
07:D745   8  16   LDA $38           ; Take parity from the remaining attempts before the caller decrements it.
07:D747   8  16   AND #$01
07:D749   8  16   ASL A
07:D74A   8  16   ASL A
07:D74B   8  16   TAY               ; Transfer the offset to word Y. The successful allocator loaded a zero status and phase word, leaving the hidden accumulator high byte zero through the intervening byte operations. The result is zero or four.
07:D74C   8  16   LDA $11
07:D74E   8  16   BIT #$40
07:D750   8  16   BEQ $07:D757      ; With facing bit 6 clear, keep the negative-X half.
07:D752   8  16   TYA
07:D753   8  16   CLC
07:D754   8  16   ADC #$08          ; The opposite facing adds eight to the offset.
07:D756   8  16   TAY               ; Transfer the adjusted byte to word Y. The complete offset is now eight or twelve.
07:D757   8  16   REP #$20          ; Widen A for signed offsets and integer coordinates.
07:D759  16  16   LDA $05
07:D75B  16  16   CLC
07:D75C  16  16   ADC $C133,Y       ; Add signed X displacement from the first word at $06:C133 plus Y.
07:D75F  16  16   STA $0005,X       ; Write the integer muzzle X without changing the existing fractional byte.
07:D762  16  16   LDA $08
07:D764  16  16   CLC
07:D765  16  16   ADC $C135,Y       ; Add the paired Y displacement of minus 26.
07:D768  16  16   STA $0008,X       ; Write the integer muzzle Y.
07:D76B  16  16   LDA $05           ; Reload body X, independently of the just-written muzzle.
07:D76D  16  16   SEC
07:D76E  16  16   SBC $09DD         ; Subtract player X in word arithmetic.
07:D771  16  16   EOR #$FFFF
07:D774  16  16   INC A             ; Complement then increment, giving player X minus body X modulo 65536.
07:D775  16  16   ASL A
07:D776  16  16   ASL A
07:D777  16  16   ASL A             ; Three left shifts scale the difference by eight.
07:D778  16  16   STA $001A,X       ; Store signed 16-bit horizontal speed in subpixels per update, with wraparound.
```

### 07:D7DA

Request a second, linked record for the armor. Word-sized links are written on success only.

```asm
; Source    M   X   Instruction       Interpretation
07:D7DA   8   8   REP #$10          ; Widen the indexes before requesting a projectile slot.
07:D7DC   8  16   JSL $02D8DE       ; Use the same allocator as projectiles.
07:D7E0   8  16   BNE $07:D810      ; On failure, jump directly to the width restore. Neither link is initialized by this attempt.
07:D7E2   8  16   INC $0000,X       ; Activate the record.
07:D7E5   8  16   LDA #$0E
07:D7E7   8  16   STA $000A,X       ; Use projectile type $0E.
07:D7EA   8  16   LDA $18
07:D7EC   8  16   STA $0018,X       ; Copy the owner's +$18.
07:D7EF   8  16   LDA $16
07:D7F1   8  16   STA $0016,X       ; Copy the owner's +$16.
07:D7F4   8  16   LDA #$04
07:D7F6   8  16   STA $000B,X       ; Write subtype four, selecting the auxiliary armor initializer.
07:D7F9   8  16   LDA $11
07:D7FB   8  16   STA $0011,X       ; Copy the owner attribute byte.
07:D7FE   8  16   REP #$20          ; Switch to word A for coordinates and links.
07:D800  16  16   LDA $05
07:D802  16  16   STA $0005,X       ; Copy the integer body X.
07:D805  16  16   LDA $08
07:D807  16  16   STA $0008,X       ; Copy the integer body Y.
07:D80A  16  16   TDC               ; Get the owner's direct-page base.
07:D80B  16  16   STA $003E,X       ; Store the body address in receiver +$3E.
07:D80E  16  16   STX $3E           ; Store the receiver address in body +$3E.
07:D810  16  16   SEP #$20          ; Restore byte A on the success path. Failure already has byte A. Either exit leaves word indexes.
07:D812   8  16   RTS               ; Return to the body initializer.
```

### 04:FCDE

Countdown and release after receiver depletion. The body subtype changes only after the last count.

```asm
; Source    M   X   Instruction       Interpretation
04:FCDE   8   8   REP #$20          ; Use words for the four effect parameters.
04:FCE0  16   8   LDA #$FFF8
04:FCE3  16   8   STA $0000         ; Use horizontal offset minus eight.
04:FCE6  16   8   LDA #$FFF0
04:FCE9  16   8   STA $0002         ; Use vertical offset minus sixteen.
04:FCEC  16   8   LDA #$0011
04:FCEF  16   8   STA $0004         ; Supply mask $0011 for the first displacement.
04:FCF2  16   8   STA $0006         ; Use that mask for the other axis too.
04:FCF5  16   8   SEP #$20          ; Restore byte A before writing the cadence mask.
04:FCF7   8   8   LDA #$07
04:FCF9   8   8   STA $0008         ; Pass mask seven to the common destruction helper.
04:FCFC   8   8   JSL $04D6FB       ; Run the burst helper before checking the receiver timer.
04:FD00   8   8   LDA $35           ; Sample the remaining count before decrementing.
04:FD02   8   8   AND #$1F
04:FD04   8   8   CMP #$10
04:FD06   8   8   BNE $04:FD18      ; The fragment request is made only when the low five bits equal 16, at counts 80, 48 and 16.
04:FD08   8   8   LDA #$02
04:FD0A   8   8   STA $0000         ; Set the first request parameter to two.
04:FD0D   8   8   LDA #$2B
04:FD0F   8   8   STA $0001         ; Set the second parameter to $2B.
04:FD12   8   8   LDA #$1B
04:FD14   8   8   JSL $02D9C0       ; Ask for fragment $1B with parameters two and $2B.
04:FD18   8   8   DEC $35           ; Consume one destruction update.
04:FD1A   8   8   BNE $04:FD2E      ; Return until the count reaches zero.
04:FD1C   8   8   LDA #$04
04:FD1E   8   8   STA $01           ; Set the receiver's outer phase to four.
04:FD20   8   8   STA $02           ; Set the receiver's action to four as well.
04:FD22   8   8   REP #$10          ; Select word X while keeping A byte-sized.
04:FD24   8  16   LDX $3E           ; Read the reciprocal link as the body address.
04:FD26   8  16   STZ $000B,X       ; Clear the body subtype through the receiver link, without modifying the event source row.
04:FD29   8  16   STZ $0001,X       ; Clear only body +$01, causing its next dispatch to initialize as the normal variant.
04:FD2C   8  16   SEP #$10          ; Restore byte indexes.
04:FD2E   8   8   RTS               ; Return to receiver dispatch. The stores through X cleared only two nonadjacent owner bytes.
```

### 00:FB9D

Shared type 3 event $1E veneer for the two roster entries.

```asm
; Source    M   X   Instruction       Interpretation
00:FB9D   8   8   JSL $07D41D       ; Long-call the common actor entry. Direct page identifies the enemy slot.
00:FBA1   8   8   RTS               ; Return in the dispatcher's program bank.
```

### 07:D42F

Initialize the body. The branch tests the entire subtype byte before asking for a receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:D42F   8   8   JSL $02E15C       ; The common initializer indexes five-byte records by ID minus one. $06:E28E + 5 * ($1E - 1) = $06:E31F supplies contact eight, HP 30 and receiver two.
07:D433   8   8   LDA #$06
07:D435   8   8   STA $12           ; Set the body control byte to six.
07:D437   8   8   LDA #$02
07:D439   8   8   STA $01           ; Select active outer phase two.
07:D43B   8   8   LDA #$06
07:D43D   8   8   STA $02           ; Start with action offset six, the wait controller.
07:D43F   8   8   STZ $39           ; Clear the arm-sequence latch used by the later wait decision.
07:D441   8   8   STZ $37           ; Clear the arm sequence step.
07:D443   8   8   STZ $35           ; Reset the normal port index. No corresponding local clear of +$3A or +$3E appears here.
07:D445   8   8   JSL $02E13F       ; Determine the starting facing from the player's X.
07:D449   8   8   LDA $11
07:D44B   8   8   STA $10           ; Save the initial attributes in +$10.
07:D44D   8   8   LDA #$30
07:D44F   8   8   STA $36           ; Set 48 wait counts.
07:D451   8   8   REP #$20          ; Use a word for the descriptor address.
07:D453  16   8   LDA #$C129
07:D456  16   8   STA $20           ; Install the body box at $06:C129.
07:D458  16   8   SEP #$20          ; Restore byte A before the subtype test.
07:D45A   8   8   LDA $0B
07:D45C   8   8   BEQ $07:D47B      ; Zero skips the receiver request. Every nonzero value reaches it, with no comparison to one.
07:D45E   8   8   REP #$10          ; Use word X and Y for the resource request.
07:D460   8  16   LDA $11
07:D462   8  16   AND #$0E          ; Keep attribute bits one through three.
07:D464   8  16   ASL A
07:D465   8  16   ASL A
07:D466   8  16   ASL A
07:D467   8  16   REP #$20
07:D469  16  16   AND #$00FF        ; Retain the low byte after multiplying by eight.
07:D46C  16  16   TAX
07:D46D  16  16   LDY #$01D0        ; Select resource $01D0.
07:D470  16  16   SEP #$20
07:D472   8  16   JSL $01804A       ; Run the setup request using the computed index.
07:D476   8  16   SEP #$10          ; Switch to byte indexes for the local call.
07:D478   8   8   JSR $D7DA         ; Request the linked armor receiver, returning with word indexes.
```

### 07:D47B

Resolve the starting selector after setup. The Customer path arrives with word indexes and the normal path with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:D47B   8  16   LDA #$00          ; Request base selector zero.
07:D47D   8  16   JSR $D813         ; Apply the nonzero-subtype bias.
07:D480   8  16   JSL $04B967       ; Initialize the selected state. The helper uses PHP and PLP to preserve caller widths.
07:D484   8  16   RTS               ; Return without running the wait timer.
```

### 07:D813

Select the normal or Customer pose family without requiring a specific index width.

```asm
; Source    M   X   Instruction       Interpretation
07:D813   8  16   XBA               ; Save the incoming byte in the hidden high accumulator byte.
07:D814   8  16   LDA $0B
07:D816   8  16   BEQ $07:D81D      ; Subtype zero bypasses the increment.
07:D818   8  16   XBA               ; Recover the requested selector.
07:D819   8  16   CLC
07:D81A   8  16   ADC #$0F          ; Add fifteen to the base for nonzero subtype.
07:D81C   8  16   XBA
07:D81D   8  16   XBA               ; Return the original or adjusted selector as byte A.
07:D81E   8  16   RTS
```

### 07:D4A9

The active body locks its facing and tests camera retention before selecting the action.

```asm
; Source    M   X   Instruction       Interpretation
07:D4A9   8   8   LDA $10
07:D4AB   8   8   TSB $11           ; Restore saved attribute bits before facing.
07:D4AD   8   8   JSL $02E13F       ; Update facing from player X.
07:D4B1   8   8   LDA $11
07:D4B3   8   8   STA $10           ; Save the result.
07:D4B5   8   8   JSL $02D636       ; Run the submission check before the action.
07:D4B9   8   8   JSL $02D58A       ; Test the wider camera retention window.
07:D4BD   8   8   BCS $07:D4EA      ; Outside it, queue body exit before following any receiver link.
07:D4BF   8   8   LDX $02           ; Use the even action byte as a direct index.
07:D4C1   8   8   JSR ($D4FC,X)     ; The action table at $07:D4FC includes the Customer grenade controller at offset two.
```

### 07:D4D5

Ordinary weapon scan and shared contact tail.

```asm
; Source    M   X   Instruction       Interpretation
07:D4D5   8   8   JSL $04CB74       ; Weapon checks occur here only for the unarmored branch.
07:D4D9   8   8   BMI $07:D4F1      ; A negative result transfers to body defeat setup.
07:D4DB   8   8   BEQ $07:D4E1      ; A zero result skips the attribute clear.
07:D4DD   8   8   LDA #$0E
07:D4DF   8   8   TRB $11           ; Clear mask $0E in +$11 on a positive ordinary hit or a nonzero receiver marker.
07:D4E1   8   8   JSL $04CB31       ; Run the player or vehicle contact pass for either variant.
07:D4E5   8   8   JSL $04B94A       ; Advance animation after the action and contact checks.
07:D4E9   8   8   RTS
```

### 07:D4EA

Body leaves the active camera window.

```asm
; Source    M   X   Instruction       Interpretation
07:D4EA   8   8   LDA #$04
07:D4EC   8   8   STA $01           ; Queue outer phase four.
07:D4EE   8   8   STA $02           ; Set action four. The linked receiver checks the owner's phase on its own pass.
07:D4F0   8   8   RTS
```

### 02:D8DE

Projectile allocator. Either byte or word indexes may enter. Both return paths leave word X and byte A.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30          ; Set both widths to sixteen before testing the slot words.
02:D8E0  16  16   LDX #$1318        ; Start at the first of eight projectile records.
02:D8E3  16  16   LDA $0000,X       ; A slot is free only when its first word is zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Choose the lowest free address.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; Stop before $1518.
02:D8F1  16  16   BCC $02:D8E3      ; Repeat while X is lower than the exclusive bound.
02:D8F3  16  16   SEP #$20          ; Narrow only A.
02:D8F5   8  16   LDA #$01          ; Return one with Z clear and X at the exclusive bound.
02:D8F7   8  16   RTL
```

### 00:F97F

Common projectile $0E veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F97F   8   8   JSL $04FB24       ; The same projectile controller owns the grenade, horizontal shot and linked armor.
00:F983   8   8   RTS               ; Return to the projectile dispatcher.
```

### 04:FB24

Projectile outer phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:FB24   8   8   LDX $01           ; Read the projectile's own +$01.
04:FB26   8   8   JSR ($FB2A,X)     ; Use the even selector to index a program-bank word table.
04:FB29   8   8   RTL               ; Return after the selected local phase.
```

### 04:FB36

Projectile initialization dispatches on an even subtype after resetting the local state.

```asm
; Source    M   X   Instruction       Interpretation
04:FB36   8   8   LDA #$04
04:FB38   8   8   STA $12           ; Initialize +$12 before variant setup.
04:FB3A   8   8   LDA #$02
04:FB3C   8   8   STA $01           ; Install active phase two.
04:FB3E   8   8   STZ $02           ; Start action zero.
04:FB40   8   8   STZ $03           ; Start substate zero.
04:FB42   8   8   STZ $1E           ; Clear the first acceleration byte.
04:FB44   8   8   STZ $1F           ; Clear the second acceleration byte.
04:FB46   8   8   LDA $11
04:FB48   8   8   STA $10           ; Cache attributes for later motion.
04:FB4A   8   8   LDX $0B           ; Use subtype as an existing byte offset, without doubling it.
04:FB4C   8   8   JSR ($FB50,X)     ; Offsets zero, two and four select grenade, horizontal shot and armor respectively.
04:FB4F   8   8   RTS
```

### 04:FBE4

Armor setup uses a distinct receiver, record flag and bounds.

```asm
; Source    M   X   Instruction       Interpretation
04:FBE4   8   8   LDA #$0A
04:FBE6   8   8   STA $27           ; Set receiver HP to ten.
04:FBE8   8   8   STA $26           ; The native record also stores ten at +$26. Its active receiver path does not call the player contact helper.
04:FBEA   8   8   STZ $30           ; Clear receiver +$30.
04:FBEC   8   8   STZ $2F           ; Clear receiver +$2F.
04:FBEE   8   8   LDA #$40
04:FBF0   8   8   TSB $00           ; Set status bit 6, retaining the active byte.
04:FBF2   8   8   STZ $3A           ; Clear the receiver hit marker.
04:FBF4   8   8   LDA #$02
04:FBF6   8   8   STA $28           ; Select damage row two.
04:FBF8   8   8   LDA #$0C
04:FBFA   8   8   STA $12           ; Write $0C to the receiver control byte.
04:FBFC   8   8   REP #$20          ; Widen A for the bounds pointer.
04:FBFE  16   8   LDA #$D2A9
04:FC01  16   8   STA $20           ; Use $06:D2A9, two identical five-byte rectangles centered nine pixels up with radii 19 and 25.
04:FC03  16   8   SEP #$20          ; Restore byte A.
04:FC05   8   8   LDA #$04
04:FC07   8   8   STA $02           ; Choose action four for owner and receiver handling.
04:FC09   8   8   RTS
```

### 04:FC22

Active projectile dispatch. Armor and grenade both use the camera gate before their distinct controllers.

```asm
; Source    M   X   Instruction       Interpretation
04:FC22   8   8   LDA $02
04:FC24   8   8   CMP #$02
04:FC26   8   8   BEQ $04:FC32      ; Only the horizontal shot bypasses these two checks.
04:FC28   8   8   JSL $02D636       ; Check the current position for display submission.
04:FC2C   8   8   JSL $02D58A       ; Test the wider retention window.
04:FC30   8   8   BCS $04:FC38      ; Outside the window, retire before checking the receiver's owner or countdown.
04:FC32   8   8   LDX $02           ; Read the projectile action offset.
04:FC34   8   8   JSR ($FC3F,X)     ; Dispatch through three program-bank words.
04:FC37   8   8   RTS
```

### 04:FC38

Queue a silent projectile release.

```asm
; Source    M   X   Instruction       Interpretation
04:FC38   8   8   LDA #$04
04:FC3A   8   8   STA $01           ; Set outer phase four.
04:FC3C   8   8   STA $02           ; Keep action nonzero so the release path skips the impact effect.
04:FC3E   8   8   RTS
```

### 04:FCA1

Receiver active update. Validate owner status and phase before consuming the next substate.

```asm
; Source    M   X   Instruction       Interpretation
04:FCA1   8   8   STZ $3A           ; Reset receiver +$3A before any owner or hit check.
04:FCA3   8   8   REP #$10          ; Enable word X for the owner link.
04:FCA5   8  16   LDX $3E           ; Load owner address from receiver +$3E.
04:FCA7   8  16   LDA $0000,X
04:FCAA   8  16   BEQ $04:FCBB      ; A zero owner status retires the receiver.
04:FCAC   8  16   LDA $0001,X
04:FCAF   8  16   CMP #$04          ; Compare owner phase with four.
04:FCB1   8  16   BEQ $04:FCBB      ; Retire on an exiting body before continuing the destruction timer.
04:FCB3   8  16   SEP #$10          ; Restore byte indexes for substate dispatch.
04:FCB5   8   8   LDX $03
04:FCB7   8   8   JSR ($FCC4,X)     ; Offset zero checks weapons. Offset two runs destruction.
04:FCBA   8   8   RTS
```

### 04:FCBB

Abandon the receiver after owner loss or exit.

```asm
; Source    M   X   Instruction       Interpretation
04:FCBB   8  16   SEP #$10          ; Return indexes to byte width.
04:FCBD   8   8   LDA #$04
04:FCBF   8   8   STA $01           ; Set outer phase four.
04:FCC1   8   8   STA $02           ; Set action four to select silent release.
04:FCC3   8   8   RTS
```

### 04:FCC8

Interpret the weapon service result using zero and sign flags.

```asm
; Source    M   X   Instruction       Interpretation
04:FCC8   8   8   JSL $04CB74       ; Call the shared weapon pass on the receiver alone.
04:FCCC   8   8   BEQ $04:FCD4      ; Zero preserves the cleared hit marker.
04:FCCE   8   8   BMI $04:FCD5      ; A negative result starts destruction without setting a positive hit marker.
04:FCD0   8   8   LDA #$01
04:FCD2   8   8   STA $3A           ; A positive result writes one for the body's later attribute check.
04:FCD4   8   8   RTS
```

### 04:FCD5

Initialize the destruction state without consuming its first tick here.

```asm
; Source    M   X   Instruction       Interpretation
04:FCD5   8   8   LDA #$60
04:FCD7   8   8   STA $35           ; Load $60, or 96 scheduled receiver updates.
04:FCD9   8   8   LDA #$02
04:FCDB   8   8   STA $03           ; Use substate offset two on the next admitted pass.
04:FCDD   8   8   RTS
```

### 07:D727

The allocator returns byte A, word X and a zero flag indicating success.

```asm
; Source    M   X   Instruction       Interpretation
07:D727   8  16   BNE $07:D783      ; Nonzero return skips the record writes. The caller will still consume one release.
```

### 07:D61F

Consume the attempt regardless of the allocator result. A failed release can leave word indexes, unused by the following instructions.

```asm
; Source    M   X   Instruction       Interpretation
07:D61F   8   8   DEC $38           ; Consume one release unconditionally, including a failed allocation.
07:D621   8   8   BNE $07:D667      ; With another release pending, return immediately.
07:D623   8   8   STZ $39           ; Clear the arm-sequence latch after the fourth attempt.
07:D625   8   8   LDA #$06
07:D627   8   8   STA $02           ; Return to the wait action at offset six.
07:D629   8   8   LDA #$30
07:D62B   8   8   STA $36           ; Load 48 wait counts.
07:D62D   8   8   LDA #$0F
07:D62F   8   8   JSL $04B967       ; Select the Customer idle state directly.
07:D633   8   8   BRA $07:D667      ; Skip recovery and the upper shot on the final release.
```

### 07:D660

The post-attempt latch is independent of the horizontal slot result. The failure path can leave word indexes, unused here.

```asm
; Source    M   X   Instruction       Interpretation
07:D660   8   8   PLA               ; Restore the saved byte from the stack.
07:D661   8   8   STA $35           ; Restore the normal port selection.
07:D663   8   8   LDA #$01
07:D665   8   8   STA $3A           ; Latch the attempt without testing for allocation success.
07:D667   8   8   RTS               ; Common return also used by non-release updates.
```

### 07:D4C4

After the action, a nonzero body subtype skips the body weapon check. A failed projectile request can leave word indexes. REP normalizes that width before reading the link.

```asm
; Source    M   X   Instruction       Interpretation
07:D4C4   8   8   LDA $0B           ; Check the subtype again after the selected action.
07:D4C6   8   8   BEQ $07:D4D5      ; Only subtype zero executes the body's own weapon scan.
07:D4C8   8   8   REP #$10          ; Force word X before following the body link.
07:D4CA   8  16   LDX $3E           ; Read the receiver address from body +$3E. There is no local check for zero or allocation failure.
07:D4CC   8  16   LDA $003A,X       ; Read receiver +$3A, distinct from the body's own upper-shot latch at the same offset.
07:D4CF   8  16   SEP #$10          ; Restore byte indexes, retaining Z from the receiver read.
07:D4D1   8   8   BNE $07:D4DD      ; A nonzero receiver marker clears the body's attribute bits.
07:D4D3   8   8   BRA $07:D4E1      ; A zero marker goes straight to body contact. It never falls back to the body weapon scan.
```

### 02:D8F8

Shared projectile allocation success. The caller still owns activation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Restore byte A while retaining word X.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize receiver byte +$28 to three before the variant overwrites it.
02:D8FF   8  16   SEP #$22          ; Force Z set, independently of the nonzero value in A.
02:D901   8  16   RTL               ; Return the free address in X.
```

### 07:D77B

Only a successful grenade allocation reaches the feedback call.

```asm
; Source    M   X   Instruction       Interpretation
07:D77B  16  16   SEP #$30          ; Narrow both widths before the external request.
07:D77D   8   8   LDA #$42
07:D77F   8   8   JSL $01802B       ; Submit the shared feedback request only after the child is populated.
```

### 07:D783

Common grenade return. A failure arrives with word indexes, while success has byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:D783   8   8   RTS               ; Return without reporting a separate success value to the release counter.
```

### 07:D70A

A waiting Customer bypasses the normal jump interrupt.

```asm
; Source    M   X   Instruction       Interpretation
07:D70A   8   8   LDA $0B
07:D70C   8   8   BNE $07:D722      ; All nonzero subtypes return before the player ownership test.
07:D70E   8   8   LDA $0A55
07:D711   8   8   BEQ $07:D722      ; Subtype zero can enter the jump only if $0A55 is nonzero.
07:D713   8   8   LDA #$04
07:D715   8   8   STA $02           ; Select the normal jump action.
07:D717   8   8   LDA #$09
07:D719   8   8   JSL $04B967       ; Request its initial state.
07:D71D   8   8   JSR $D81F         ; Run the local motion reset.
07:D720   8   8   STZ $37           ; Reset the sequence step.
07:D722   8   8   RTS
```

### 07:D592

The latch enabling the later special attack is set when beginning an arm sequence, before weapon allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:D592   8   8   LDA #$01
07:D594   8   8   XBA               ; Hold the first base selector in the hidden byte.
07:D595   8   8   LDA $35
07:D597   8   8   BEQ $07:D59C      ; Use that selector if the port is zero.
07:D599   8   8   LDA #$05          ; Use base selector five for the alternate port.
07:D59B   8   8   XBA
07:D59C   8   8   XBA
07:D59D   8   8   JSR $D813         ; Apply the subtype bias.
07:D5A0   8   8   JSL $04B967       ; Install the prepared state.
07:D5A4   8   8   LDA #$01
07:D5A6   8   8   STA $39           ; Mark the arm sequence started, independent of any projectile allocation.
07:D5A8   8   8   LDA #$02
07:D5AA   8   8   STA $03           ; Enter the arm-update substate.
07:D5AC   8   8   STZ $37           ; Clear the arm step.
07:D5AE   8   8   RTS
```

### 07:D5C7

Complete one arm cycle and choose a subtype-dependent wait.

```asm
; Source    M   X   Instruction       Interpretation
07:D5C7   8   8   DEC $38           ; Debit a normal shot at recovery.
07:D5C9   8   8   LDA $35
07:D5CB   8   8   EOR #$01
07:D5CD   8   8   STA $35           ; Toggle the saved port between zero and one.
07:D5CF   8   8   LDA #$10
07:D5D1   8   8   STA $36           ; Default to sixteen updates.
07:D5D3   8   8   LDA $0B
07:D5D5   8   8   BNE $07:D5DB      ; Any nonzero subtype keeps sixteen.
07:D5D7   8   8   LDA #$40
07:D5D9   8   8   STA $36           ; Subtype zero replaces it with 64.
07:D5DB   8   8   LDA #$00
07:D5DD   8   8   JSR $D813         ; Adjust the idle selector for the current variant.
07:D5E0   8   8   JSL $04B967       ; Request idle.
07:D5E4   8   8   STZ $03           ; Return to the arm countdown.
07:D5E6   8   8   RTS
```

### 04:FB56

Grenade setup. The launch supplies horizontal velocity separately.

```asm
; Source    M   X   Instruction       Interpretation
04:FB56   8   8   LDA #$06
04:FB58   8   8   STA $26           ; Write contact damage six.
04:FB5A   8   8   LDA #$09
04:FB5C   8   8   STA $27           ; Set the HP byte to nine.
04:FB5E   8   8   STZ $30           ; Clear +$30.
04:FB60   8   8   LDA #$0D
04:FB62   8   8   STA $28           ; Select receiver $0D.
04:FB64   8   8   REP #$20          ; Use word A for velocity and the bounds address.
04:FB66  16   8   LDA #$0400
04:FB69  16   8   STA $1C           ; Native vertical velocity is +$0400, with positive upward motion.
04:FB6B  16   8   LDA #$D295
04:FB6E  16   8   STA $20           ; Use $06:D295 for two centered boxes of radii five.
04:FB70  16   8   SEP #$20          ; Return to byte A.
04:FB72   8   8   LDA #$40
04:FB74   8   8   STA $1E           ; Gravity byte $40 is subtracted before moving.
04:FB76   8   8   LDA #$01
04:FB78   8   8   STA $2F           ; Set projectile +$2F to one.
04:FB7A   8   8   LDA #$1A
04:FB7C   8   8   JSL $04B967       ; Initialize the grenade state.
04:FB80   8   8   RTS
```

### 04:FC67

Grenade movement and ordered collision tests.

```asm
; Source    M   X   Instruction       Interpretation
04:FC67   8   8   LDA $10
04:FC69   8   8   TSB $11           ; Restore the saved attribute bits.
04:FC6B   8   8   JSL $02D7C2       ; Apply acceleration before integrating. The first upward displacement is $03C0 subpixels.
04:FC6F   8   8   JSL $04C0F7       ; Resolve terrain at the moved position.
04:FC73   8   8   LDA $2B
04:FC75   8   8   BNE $04:FC8A      ; Any nonzero contact byte queues impact.
04:FC77   8   8   JSL $04CB31       ; Test player or vehicle only after terrain was clear.
04:FC7B   8   8   BNE $04:FC8A      ; Nonzero contact also queues impact.
04:FC7D   8   8   JSL $04CB74       ; Only then run the weapon handler.
04:FC81   8   8   BEQ $04:FC89      ; Zero leaves the projectile active.
04:FC83   8   8   BMI $04:FC8A      ; A negative result queues impact. A positive result changes attributes only.
04:FC85   8   8   LDA #$0E
04:FC87   8   8   TRB $11           ; Clear bits $0E in +$11.
04:FC89   8   8   RTS
```

### 04:FC8A

Defer the impact response to a later projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:FC8A   8   8   LDA #$04
04:FC8C   8   8   STA $01           ; Select outer phase four.
04:FC8E   8   8   STZ $02           ; Zero action distinguishes impact from silent release.
04:FC90   8   8   RTS
```

### 04:FC45

Outer phase four checks the projectile action before subtype. This can also enter armor destruction through an alternate route.

```asm
; Source    M   X   Instruction       Interpretation
04:FC45   8   8   LDA $02
04:FC47   8   8   BNE $04:FC62      ; A nonzero action goes straight to record cleanup.
04:FC49   8   8   LDA $0B
04:FC4B   8   8   CMP #$04
04:FC4D   8   8   BNE $04:FC5E      ; For zero action, a subtype other than four requests the impact effect.
04:FC4F   8   8   LDA #$02
04:FC51   8   8   STA $01           ; A subtype-four record with action zero returns to active outer phase two.
04:FC53   8   8   STA $03           ; Set receiver substate two.
04:FC55   8   8   LDA #$04
04:FC57   8   8   STA $02           ; Restore the linked receiver action.
04:FC59   8   8   LDA #$60
04:FC5B   8   8   STA $35           ; Start a new 96-count destruction timer on this route.
04:FC5D   8   8   RTS
```

### 04:FC5E

Ordinary projectile impact and shared cleanup.

```asm
; Source    M   X   Instruction       Interpretation
04:FC5E   8   8   JSL $04D6E0       ; Request the impact effect before clearing the record.
04:FC62   8   8   JSL $02D933       ; Release the record, also the destination for silent exits.
04:FC66   8   8   RTS               ; Return after cleanup.
```

### 00:DD10

The actor dispatcher snapshots coordinates, then dispatches on twice the type 3 ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; Use words for the two integer coordinates.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save X to +$22.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save Y to +$24.
00:DD1A  16   8   SEP #$20          ; Restore byte A.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:DD20   8   8   LDA $0A           ; Read event ID $1E for either Victoroid subtype.
00:DD22   8   8   ASL A             ; Double it to obtain byte offset $3C.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Read $00:FA6B from the program-bank directory and jump to the actor veneer.
```

### 02:D933

Projectile release clears only four words and preserves the old coordinates and links.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Use word A for the clears.
02:D935  16   8   STZ $00           ; Vacate the status and phase word.
02:D937  16   8   STZ $02           ; Reset action and substate.
02:D939  16   8   STZ $0E           ; Reset the word at +$0E.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. Fractional coordinates and the links at +$3E are untouched.
02:D93D  16   8   SEP #$20          ; Return to byte A.
02:D93F   8   8   RTL
```

### 00:D9B1

Projectile scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B1   8   8   LDA $1F26         ; Test the mode for the projectile pass.
00:D9B4   8   8   BEQ $00:D9BB      ; Zero takes the ordinary scan.
00:D9B6   8   8   JSR $DC7B         ; The alternate mode has its own entry.
00:D9B9   8   8   BRA $00:D9BE      ; Rejoin the intervening slot pass.
```

### 00:D9BB

Ordinary projectiles run before the intervening slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; The armor can update its marker or clear its owner phase on this call.
00:D9BE   8   8   LDX $1F28         ; Select the intervening pass.
00:D9C1   8   8   BEQ $00:D9C8
00:D9C3   8   8   JSR $DAC2
00:D9C6   8   8   BRA $00:D9CB      ; Both routes rejoin before selecting the enemy pass.
```

### 00:D9C8

Both intervening routes continue to the enemy scheduling gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Run the ordinary intervening pass.
00:D9CB   8   8   LDA $1F27         ; Read the enemy pass mode.
00:D9CE   8   8   BEQ $00:D9D5      ; Zero reaches the ordinary actor scan.
00:D9D0   8   8   JSR $DCE2         ; Alternate mode runs a distinct scan.
00:D9D3   8   8   BRA $00:D9D8
```

### 00:D9D5

Ordinary body scan follows ordinary projectile scan when both modes are zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; If both slots are visited, the body can already see this pass's receiver writes.
```

### 00:DC59

Eight projectile records, including receivers, use the same 64-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; Start at $1318.
00:DC5E  16   8   TCD               ; Use this record as direct page.
00:DC5F  16   8   SEP #$30
00:DC61   8   8   LDA $00           ; Test the status byte for dispatch, distinct from the allocator's word test.
00:DC63   8   8   BEQ $00:DC68
00:DC65   8   8   JSR $DCA9         ; Dispatch active projectiles.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A change in mode branches out of the ordinary loop.
00:DC6D   8   8   REP #$21          ; Widen A and clear carry.
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Advance by $40.
00:DC73  16   8   CMP #$1518        ; Stop before $1518.
00:DC76  16   8   BCC $00:DC5E      ; Continue on an unsigned lower address.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Projectile directory lookup first snapshots both integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20          ; Use words for the snapshot.
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save Y.
00:DCB3  16   8   SEP #$20          ; Restore byte A.
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:DCB9   8   8   LDA $0A           ; Read the projectile ID.
00:DCBB   8   8   ASL A             ; Double it to select a word.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Type $0E reaches $00:F8F4 in the program-bank table.
```

### 00:DCC0

Fifteen ordinary actor slots also use $40 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Start at $0D18.
00:DCC5  16   8   TCD               ; Install the slot as direct page.
00:DCC6  16   8   SEP #$30
00:DCC8   8   8   LDA $00           ; Dispatch only on a nonzero status byte.
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10         ; Run the event dispatcher for this slot.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; Leave this ordinary loop if its mode has changed.
00:DCD4   8   8   REP #$21          ; Use word A and clear carry.
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance by one record.
00:DCDA  16   8   CMP #$10D8        ; The exclusive upper address is $10D8.
00:DCDD  16   8   BCC $00:DCC5      ; Repeat using an unsigned comparison.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 07:D784

The optional upper shot shares the ordinary horizontal allocator.

```asm
; Source    M   X   Instruction       Interpretation
07:D784   8   8   JSL $02D8DE       ; Request the same eight-record pool used by the receiver and the grenade. Return with word indexes.
```

### 07:D788

Horizontal projectile header preserves the firing variant separately from its own subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:D788   8  16   BNE $07:D7D9      ; Failure bypasses all child writes, while the caller still latches the attempt.
07:D78A   8  16   REP #$10
07:D78C   8  16   INC $0000,X       ; Increment the free status byte to activate the shot.
07:D78F   8  16   LDA #$0E
07:D791   8  16   STA $000A,X       ; Store projectile ID $0E.
07:D794   8  16   LDA $18
07:D796   8  16   STA $0018,X
07:D799   8  16   LDA $16
07:D79B   8  16   STA $0016,X
07:D79E   8  16   LDA #$02
07:D7A0   8  16   STA $000B,X       ; Subtype two selects the horizontal projectile initializer.
07:D7A3   8  16   LDA $11
07:D7A5   8  16   STA $0011,X       ; Copy the body's attribute byte.
07:D7A8   8  16   LDA $0B           ; Read the current body subtype after writing the child's subtype.
07:D7AA   8  16   STA $0037,X       ; Preserve the body subtype in child +$37. A Customer shot therefore retains value one here even though the projectile's own subtype is two.
```

## Sources

- `docs/enemies/native/review/X3-VictoroidCustomer.md`
- `docs/enemies/native/review/X3-Victoroid.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/VictoroidCustomer.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Victoroid.cs`
- `XSharp.Tests/X3VictoroidCustomerReviewTests.cs`
- `XSharp.Tests/X3CarrierVictoroidSlotTests.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- The X3 roster picks VictoroidCustomer only for subtype one. The ROM takes the armor branch for any nonzero subtype. All eight original placements use zero or one, so this predicate difference concerns other inputs only.
- On failed receiver allocation, $07:D7E0 bypasses both link stores. The body still takes the nonzero-subtype path at $07:D4C6 and reads +$3A through whatever word remains in +$3E. This read controls an attribute mask, never the body weapon scan. VictoroidCustomer.OnSpawn sets IgnoreShots only after successful allocation. The original fallback value, slot history and other damage routes remain unverified.
- C# sets the armor's ContactDamage to zero. Native receiver +$26 is ten, but its active path calls only the weapon helper. The body retains the player contact call. The different stored byte alone does not establish different contact damage.
- The ROM's $0A07 gate is a player byte. The C# predicate approximates it from player motion and hurt states. The upper-shot attempt latch at body +$3A is independent of receiver +$3A. It resets at $07:D643, with no explicit local reset in the body initializer or when selecting the first grenade. External slot clearing and rare player states need observation.
- The ROM gates active armor on the wider camera window before checking the owner or countdown. VictoroidArmor.UpdateController checks X3ProjectileSlots.InDrawWindow for weapon handling and handles owner exit. Whether another host pass reproduces the independent retention check before destruction updates is unresolved.
- Static source and ROM review only. Complete frame timing, effective activity during freezes, circumstances entering the alternate armor destruction branch and behavior of recycled links have not been checked in an emulator. The $06 data bank is the ordinary actor convention, consistent with the checked descriptors and signed muzzle tables.
