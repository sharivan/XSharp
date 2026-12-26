# X1 — Launch Octopus torpedoes, projectile ID $1E

X1 USA enemy $07 requests projectile $1E from an eight-record pool, with subtypes 2, 1 then 0 until the first failure. Both attack branches use Y minus 7 and mirror the X offset from the marker. Normal scheduling visits projectiles before enemies, so the volley misses that projectile pass. Initialization only submits the origin. Flight accelerates before moving, then tests body, weapons and camera in that order. The first signed (X, upward) speeds in subtype order 0, 1, 2 are (511,127), (528,66), (511,-127) with the merged facing bit set, and (-511,-127), (-528,66), (-511,127) when clear. There is no parent link, aim update or lifetime timer in flight.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page | +$00 | 1 | Activation sets 1. Nonzero admits a normal update, negative is required for full dispatch on the restricted pass. | `81:CA62`, `80:D4AB`, `80:D4CC`, `82:83A5` |
| Projectile direct page | +$01 | 1 | Mode 0 initializes and mode 2 performs every movement step. No separate lifetime counter. | `87:84D8`, `87:84E3` |
| Projectile direct page | +$04 | 3 | Fraction-first 16.8 X. The producer overwrites only the two integer bytes. | `81:CA86`, `82:820D`, `82:8211`, `82:821E` |
| Projectile direct page | +$07 | 3 | Fraction-first 16.8 Y, decreasing with positive upward velocity. | `81:CA8F`, `82:8223`, `82:8227`, `82:823A` |
| Projectile direct page | +$0A | 1 | ID $1E for the $F793 projectile directory. | `81:CA67`, `80:D4F9` |
| Projectile direct page | +$0B | 1 | Spawn subtype 2, 1 or 0. It selects one of three angular offsets from the facing base. | `81:CA6D`, `87:8504` |
| Projectile direct page | +$0E | 1 | Camera flags. The normal sweep removes bit 7 before contact, leaving bit 0 after previous acceptance. Current acceptance sets $81. | `80:D4F7`, `84:9B09`, `84:9B51`, `82:80DD`, `87:858A` |
| Projectile direct page | +$11 | 1 | Inherit owner facing bit 6, then OR the global attribute byte. Two shifts move the resulting bit 6 to carry. | `81:CA74`, `87:84F9`, `87:84FC` |
| Projectile direct page | +$16 | 1 | Family selector $76 for script setup. | `87:84EB` |
| Projectile direct page | +$18 | 1 | Inherited bank $7F parameter. | `87:84F1` |
| Projectile direct page | +$1A | 2 | Signed horizontal velocity in 8.8 units. | `87:8511`, `87:8554`, `82:8191`, `82:81E4` |
| Projectile direct page | +$1C | 2 | Signed upward velocity in 8.8 units, substituting +64 when the table gives zero. | `87:8528`, `87:8550`, `82:8183`, `82:81DA` |
| Projectile direct page | +$1E | 1 | Unsigned vertical increment. For these spawns the magnitude is 2 or 3. | `87:8535`, `82:8178`, `82:81D3` |
| Projectile direct page | +$1F | 1 | Unsigned horizontal increment 15 or 16. | `87:851E`, `82:8186`, `82:81DD` |
| Projectile direct page | +$20 | 2 | Box offset $C35C in the normal actor data bank. | `87:853A` |
| Projectile direct page | +$22 | 4 | Previous integer X and Y, captured in a normal sweep. | `80:D4ED`, `80:D4F1` |
| Projectile direct page | +$26 | 1 | Contact strength 2. | `87:8544` |
| Projectile direct page | +$27 | 1 | HP starts at 127. Body eligibility tests the whole byte, weapon scan masks away bit 7. | `87:8540`, `84:9B05`, `84:9B49`, `84:9EA2` |
| Projectile direct page | +$28 | 1 | Weapon response row index 3. | `87:84E7`, `84:9E1E` |
| Projectile direct page | +$30 | 1 | Nonzero inhibits the weapon scan, independently of body contact. | `84:9B4D` |
| Projectile direct page | +$37 | 1 | Launch heading. The active code rechecks velocity signs, never the parent or a target position. | `87:8507` |
| Launch Octopus direct page | +$02 | 1 | Attack table offset 0 for the jumping volley or 6 for standing. | `81:C534` |
| Launch Octopus direct page | +$03 | 1 | Byte offset into the selected substep table. | `81:C5E3`, `81:C630`, `81:C65C`, `81:C92E`, `81:C95E` |
| Launch Octopus direct page | +$0F | 1 | Pose marker. Bit 0 selects muzzle offset and bit 7 ends later firing steps. | `81:C627`, `81:C651`, `81:C953`, `81:CA4D` |
| Launch Octopus direct page | +$11 | 1 | Facing mask $40 also mirrors the selected X offset. | `81:CA70` |
| Launch Octopus direct page | +$17 | 1 | Bit 7 is the fresh-pose latch consumed even when no slot can be reserved. | `81:C636`, `81:C64F`, `81:C951` |
| Launch Octopus direct page | +$34 | 1 | Standing and landing recovery counter, initialized to 30. | `81:C681`, `81:C68C`, `81:C967`, `81:C96E` |
| Launch Octopus direct page | +$37 | 2 | Signed unmirrored muzzle offset +6 or -11, distinct from child +37. | `81:CA5A`, `81:CA7B` |
| Low WRAM | +$0000 | 2 | Batch counter descends from 2. Final low byte 2, 1, 0 or $FF indicates zero, one, two or three successful allocations. | `81:CA47`, `81:CA4A`, `81:CA6A`, `81:CA92`, `81:CA99` |
| Low WRAM | +$1F14 | 1 | Projectile sweep selector. Zero selects the normal eight-record pass. | `80:D24D` |
| Low WRAM | +$1F15 | 1 | Enemy sweep selector, read independently after the projectile sweep. | `80:D267` |
| Low WRAM | +$0C30 | 1 | Nonzero redirects the body test to the vehicle. | `84:9B17` |
| Low WRAM | +$0C32 | 1 | Another vehicle routing gate. | `84:9B12` |
| Low WRAM | +$1F0C | 1 | Nonzero suppresses the body path before the choice of player or vehicle. | `84:9B0D` |
| ROM bank $86 | +$EE37 | 128 | Four bytes per direction with horizontal and upward signed words. Right-facing subtypes 0..2 select 7,8,9. Left-facing select 23,24,25. | `87:850E`, `87:8520` |
| ROM bank $86 | +$C35C | 4 | Centered contact box. Signed offsets 0 and 0, half-extents 6 and 3. | `87:853A` |
| ROM bank $86 | +$EF3D | 2 | Displacement $00A0 relative to $EF37, selecting row $86:EFD7 for this projectile. | `84:9E25` |
| ROM bank $86 | +$EFD7 | 30 | Row 3 has 30 single-byte responses. Column $11 is zero. The standard response can still mark the attacking weapon and return zero to the torpedo. | `84:9E40`, `84:9E6E` |
| ROM bank $86 | +$EE53 | 12 | Facing bit set, subtypes 0, 1, 2. Signed (X, upward) vector pairs in subpixels are (496,124), (512,0), (496,-124). | `87:850E`, `87:8520` |
| ROM bank $86 | +$EE93 | 12 | Facing bit clear, subtypes 0, 1, 2. Signed pairs are (-496,-124), (-512,0), (-496,124). The middle entry in both groups substitutes +64 upward during setup. | `87:850E`, `87:8520` |
| WRAM bank $7F | +$826A | 1 | Global parameter copied to projectile +18. | `87:84ED`, `87:84F1` |
| WRAM bank $7F | +$836A | 1 | Global attribute mask ORed into the inherited owner byte before testing facing. | `87:84F3`, `87:84F7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7CF` | `8A F8` | `80` | `80:F88A` | `80:D4FD` | Word at byte displacement $3C. Selector $1E. |
| `80:F88B` | `D8 84 87` | encoded | `87:84D8` | `80:F88A` | Far transfer to the assigned controller |
| `80:F901` | `EA F9` | `80` | `80:F9EA` | `80:D55A` | Word at byte displacement $0E. Type 3 ID $07 Launch Octopus. |
| `81:C432` | `30 C5` | `81` | `81:C530` | `81:C42B` | Word at byte displacement $04. Combat mode. |
| `81:C5D7` | `E3 C5` | `81` | `81:C5E3` | `81:C536` | Word at byte displacement $00. Jumping volley. |
| `81:C5DD` | `2E C9` | `81` | `81:C92E` | `81:C536` | Word at byte displacement $06. Standing volley. |
| `81:C5EA` | `1F C6` | `81` | `81:C61F` | `81:C5E5` | Word at byte displacement $02. Initial release. |
| `81:C5EC` | `39 C6` | `81` | `81:C639` | `81:C5E5` | Word at byte displacement $04. Airborne repeats. |
| `81:C935` | `47 C9` | `81` | `81:C947` | `81:C930` | Word at byte displacement $02. Standing release. |
| `87:84DD` | `E1 84` | `87` | `87:84E1` | `87:84DA` | Word at byte displacement $00. Initialize. |
| `87:84DF` | `50 85` | `87` | `87:8550` | `87:84DA` | Word at byte displacement $02. Accelerate, move and collide. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted weapon and projectile sweep |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Normal projectile sweep |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal enemy sweep |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Snapshot then dispatch |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Dispatch without snapshots |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Dispatch owner enemy |
| `80:F9EB` | `29 C4 81` | encoded | `81:C429` | `80:F9EA` | Launch Octopus body |
| `81:C62C` | `45 CA` | `81` | `81:CA45` | `81:C62B` | First jump volley |
| `81:C658` | `45 CA` | `81` | `81:CA45` | `81:C657` | Jumping repeat volley |
| `81:C95A` | `45 CA` | `81` | `81:CA45` | `81:C959` | Standing volley |
| `81:CA5D` | `58 83 82` | encoded | `82:8358` | `81:CA5C` | Reserve one projectile |
| `87:8549` | `07 8F 84` | encoded | `84:8F07` | `87:8548` | Initialize script $10 |
| `87:854D` | `B4 80 82` | encoded | `82:80B4` | `87:854C` | Initial camera test |
| `87:8559` | `74 81 82` | encoded | `82:8174` | `87:8558` | Negative X and Y |
| `87:855F` | `95 81 82` | encoded | `82:8195` | `87:855E` | Positive X and negative Y |
| `87:8569` | `B2 81 82` | encoded | `82:81B2` | `87:8568` | Negative X and positive Y |
| `87:856F` | `CF 81 82` | encoded | `82:81CF` | `87:856E` | Positive X and Y |
| `87:8573` | `03 9B 84` | encoded | `84:9B03` | `87:8572` | Body contact before weapons |
| `87:8579` | `AB A4 84` | encoded | `84:A4AB` | `87:8578` | Request impact |
| `87:857D` | `A3 83 82` | encoded | `82:83A3` | `87:857C` | Retire the projectile |
| `87:8581` | `43 9B 84` | encoded | `84:9B43` | `87:8580` | Resolve a weapon contact |
| `87:8587` | `B4 80 82` | encoded | `82:80B4` | `87:8586` | Refresh camera test after both contact checks |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve first overlapping weapon |
| `84:A468` | `D3 82 82` | encoded | `82:82D3` | `84:A467` | Try to reserve an impact effect |
| `81:C5EE` | `64 C6` | `81` | `81:C664` | `81:C5E5` | Word at byte displacement $06. Floor wait. |
| `81:C5F0` | `84 C6` | `81` | `81:C684` | `81:C5E5` | Word at byte displacement $08. Landing cooldown. |
| `81:C937` | `6A C9` | `81` | `81:C96A` | `81:C930` | Word at byte displacement $04. Standing cooldown. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4F9

Slot dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Double +0A and select the program-bank word.
```

### 80:F88A

Bank $80 veneer

```asm
; Source    M   X   Instruction       Interpretation
80:F88A   8   8   JSL $8784D8       ; Return from a long call before the local RTS.
80:F88E   8   8   RTS
```

### 87:84D8

Torpedo mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
87:84D8   8   8   LDX $01
87:84DA   8   8   JMP ($84DD,X)     ; Use the raw byte offset in +01 to select one of two bank $87 words.
```

### 87:84E1

Initialize torpedo

```asm
; Source    M   X   Instruction       Interpretation
87:84E1   8   8   LDA #$02
87:84E3   8   8   STA $01           ; Select mode 2 before the first camera test.
87:84E5   8   8   LDA #$03
87:84E7   8   8   STA $28           ; Set receiver row 3.
87:84E9   8   8   LDA #$76
87:84EB   8   8   STA $16
87:84ED   8   8   LDA $7F826A
87:84F1   8   8   STA $18
87:84F3   8   8   LDA $7F836A
87:84F7   8   8   ORA $11           ; Merge inherited facing with the global attribute byte.
87:84F9   8   8   STA $11
87:84FB   8   8   ASL A
87:84FC   8   8   ASL A
87:84FD   8   8   LDA #$08
87:84FF   8   8   BCS $87:8503      ; Two left shifts put bit 6 into carry. It selects base 8 when set or 24 otherwise.
87:8501   8   8   LDA #$18
87:8503   8   8   CLC
87:8504   8   8   ADC $0B
87:8506   8   8   DEC A             ; Heading equals base plus subtype minus one. The producer attempts 2, 1 and 0 in order.
87:8507   8   8   STA $37
87:8509   8   8   ASL A
87:850A   8   8   ASL A
87:850B   8   8   TAX
87:850C   8   8   REP #$20
87:850E  16   8   LDA $EE37,X       ; Read signed horizontal velocity from the four-byte vector table.
87:8511  16   8   STA $1A
87:8513  16   8   BPL $87:8519
87:8515  16   8   EOR #$FFFF
87:8518  16   8   INC A
87:8519  16   8   ASL A
87:851A  16   8   ASL A
87:851B  16   8   ASL A
87:851C  16   8   XBA
87:851D  16   8   TAY
87:851E  16   8   STY $1F           ; Store the low byte of absolute magnitude divided by 32.
87:8520  16   8   LDA $EE39,X
87:8523  16   8   BNE $87:8528
87:8525  16   8   LDA #$0040        ; Replace a zero upward component with +64 before deriving its acceleration.
87:8528  16   8   STA $1C
87:852A  16   8   BPL $87:8530
87:852C  16   8   EOR #$FFFF
87:852F  16   8   INC A
87:8530  16   8   ASL A
87:8531  16   8   ASL A
87:8532  16   8   ASL A
87:8533  16   8   XBA
87:8534  16   8   TAY
87:8535  16   8   STY $1E           ; Vertical acceleration occupies +1E, one byte before the horizontal value.
87:8537  16   8   LDA #$C35C
87:853A  16   8   STA $20           ; Select the centered box of half-extents 6 by 3.
87:853C  16   8   SEP #$20
87:853E   8   8   LDA #$7F
87:8540   8   8   STA $27
87:8542   8   8   LDA #$02
87:8544   8   8   STA $26
87:8546   8   8   LDA #$10
87:8548   8   8   JSL $848F07       ; Install script $10.
87:854C   8   8   JML $8280B4       ; Submit without moving or processing contacts.
```

### 87:8550

Negative vertical and negative horizontal velocity

```asm
; Source    M   X   Instruction       Interpretation
87:8550   8   8   LDA $1D
87:8552   8   8   BPL $87:8564      ; Branch on the current Y sign rather than a heading comparison.
87:8554   8   8   LDA $1B
87:8556   8   8   BPL $87:855E
87:8558   8   8   JSL $828174       ; Apply both negative increments then move.
87:855C   8   8   BRA $87:8572
```

### 87:855E

Negative vertical and nonnegative horizontal velocity

```asm
; Source    M   X   Instruction       Interpretation
87:855E   8   8   JSL $828195       ; Increase X speed and decrease upward speed.
87:8562   8   8   BRA $87:8572
```

### 87:8564

Nonnegative vertical velocity

```asm
; Source    M   X   Instruction       Interpretation
87:8564   8   8   LDA $1B
87:8566   8   8   BPL $87:856E      ; Nonnegative horizontal speed selects the final movement service.
87:8568   8   8   JSL $8281B2       ; Increase upward speed and decrease horizontal speed.
87:856C   8   8   BRA $87:8572
```

### 87:856E

Positive vector

```asm
; Source    M   X   Instruction       Interpretation
87:856E   8   8   JSL $8281CF       ; Add both magnitudes before motion.
```

### 87:8572

Body contact first

```asm
; Source    M   X   Instruction       Interpretation
87:8572   8   8   JSL $849B03       ; Test player or vehicle before checking weapons or refreshing camera acceptance.
87:8576   8   8   BEQ $87:8580      ; Zero continues to the weapon scan.
87:8578   8   8   JSL $84A4AB       ; Nonzero requests impact first, then releases even on effect allocation failure.
87:857C   8   8   JML $8283A3
```

### 87:8580

Weapon contact and bounds

```asm
; Source    M   X   Instruction       Interpretation
87:8580   8   8   JSL $849B43
87:8584   8   8   BNE $87:8578      ; Nonzero follows the same impact path.
87:8586   8   8   JSL $8280B4       ; Only survivors refresh camera acceptance.
87:858A   8   8   LDA $0E
87:858C   8   8   BEQ $87:857C      ; Zero releases without the impact request.
87:858E   8   8   RTL
```

### 81:C61F

First jumping release

```asm
; Source    M   X   Instruction       Interpretation
81:C61F   8   8   JSL $84AC9B
81:C623   8   8   JSL $848EEA
81:C627   8   8   LDA $0F
81:C629   8   8   BEQ $81:C638      ; Any nonzero marker qualifies.
81:C62B   8   8   JSR $CA45         ; Call the batch then enter step 4 and clear the pose latch.
81:C62E   8   8   LDA #$04
81:C630   8   8   STA $03
81:C632   8   8   LDA $17
81:C634   8   8   AND #$7F
81:C636   8   8   STA $17
81:C638   8   8   RTS
```

### 81:C639

Further jumping releases

```asm
; Source    M   X   Instruction       Interpretation
81:C639   8   8   JSL $84AC9B
81:C63D   8   8   JSL $8281E8
81:C641   8   8   JSL $8491BE
81:C645   8   8   JSL $848EEA
81:C649   8   8   LDA $17
81:C64B   8   8   BPL $81:C663      ; Require a new pose.
81:C64D   8   8   AND #$7F
81:C64F   8   8   STA $17           ; Consume it before checking the marker.
81:C651   8   8   LDA $0F
81:C653   8   8   BEQ $81:C663
81:C655   8   8   BMI $81:C65A
81:C657   8   8   JMP $CA45         ; A positive marker tail-calls the batch.
```

### 81:C947

Standing releases

```asm
; Source    M   X   Instruction       Interpretation
81:C947   8   8   JSL $848EEA
81:C94B   8   8   LDA $17
81:C94D   8   8   BPL $81:C969      ; Reject stale poses.
81:C94F   8   8   AND #$7F
81:C951   8   8   STA $17           ; Consume the latch even if the marker is zero or negative.
81:C953   8   8   LDA $0F
81:C955   8   8   BEQ $81:C969
81:C957   8   8   BMI $81:C95C
81:C959   8   8   JMP $CA45         ; Positive markers tail-call the same batch.
```

### 81:CA45

Batch origin and first allocation

```asm
; Source    M   X   Instruction       Interpretation
81:CA45   8   8   LDA #$02
81:CA47   8   8   STA $0000         ; Seed a 16-bit shared counter at 2.
81:CA4A   8   8   STZ $0001
81:CA4D   8   8   LDA $0F
81:CA4F   8   8   LSR A
81:CA50   8   8   REP #$20
81:CA52  16   8   LDA #$FFF5
81:CA55  16   8   BCS $81:CA5A      ; Marker bit 0 selects -11 when set, +6 otherwise.
81:CA57  16   8   LDA #$0006
81:CA5A  16   8   STA $37
81:CA5C  16   8   JSL $828358       ; Request a projectile with wide A. X starts narrow and is wide on subsequent requests. The allocator widens both on entry and returns narrow A.
```

### 81:CA60

Populate one projectile

```asm
; Source    M   X   Instruction       Interpretation
81:CA60   8  16   BNE $81:CA97      ; A failed request exits the whole batch immediately.
81:CA62   8  16   INC $0000,X       ; Activate the zero header and set ID $1E.
81:CA65   8  16   LDA #$1E
81:CA67   8  16   STA $000A,X
81:CA6A   8  16   LDA $0000
81:CA6D   8  16   STA $000B,X       ; Save the descending subtype before decrementing.
81:CA70   8  16   LDA $11
81:CA72   8  16   AND #$40
81:CA74   8  16   STA $0011,X       ; Supply only facing bit 6.
81:CA77   8  16   ASL A
81:CA78   8  16   ASL A
81:CA79   8  16   REP #$20
81:CA7B  16  16   LDA $37
81:CA7D  16  16   BCC $81:CA83      ; Negate the X displacement when facing right.
81:CA7F  16  16   EOR #$FFFF
81:CA82  16  16   INC A
81:CA83  16  16   CLC
81:CA84  16  16   ADC $05
81:CA86  16  16   STA $0005,X       ; Write the integer coordinate only. Preserve both position fractions.
81:CA89  16  16   LDA $08
81:CA8B  16  16   SEC
81:CA8C  16  16   SBC #$0007        ; All three children use Y minus seven.
81:CA8F  16  16   STA $0008,X
81:CA92  16  16   DEC $0000
81:CA95  16  16   BPL $81:CA5C      ; Continue while the decremented word is nonnegative.
```

### 81:CA97

Batch completion

```asm
; Source    M   X   Instruction       Interpretation
81:CA97  16  16   SEP #$30          ; Restore byte widths after success or failure.
81:CA99   8   8   LDA $0000
81:CA9C   8   8   CMP #$02
81:CA9E   8   8   BEQ $81:CAA6      ; An unchanged counter means no slot was allocated. Otherwise issue a single cue for the partial or complete batch.
81:CAA0   8   8   LDA #$1E
81:CAA2   8   8   JSL $8088A2
81:CAA6   8   8   RTS
```

### 82:8358

Projectile allocation

```asm
; Source    M   X   Instruction       Interpretation
82:8358  16   8   REP #$30          ; Normalize both widths, including repeated requests within the same batch.
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X       ; Test the entire leading word for zero.
82:8360  16  16   BEQ $82:833B
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Search eight slots spaced by $40 starting at $1428.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return A=1 on exhaustion.
82:8371   8  16   RTL
```

### 82:833B

Allocation succeeded

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Preserve wide X and set Z while narrowing A.
82:833D   8  16   RTL
```

### 80:D4A3

Normal projectile pool

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Snapshot and dispatch any occupied slot.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; Exclusive stop at $1628.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted scan

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; Begin at $1228, including the eight preceding bases.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; Only a negative active byte receives full dispatch.
80:D4CE   8   8   JSR $D4F3         ; Bypass the usual coordinate snapshot.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Restricted fallback

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Positive active slots only resubmit if +0E is negative.
80:D4D7   8   8   JSL $8280B4
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Same exclusive end as the normal projectile scan.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Prior coordinates

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Store previous integer X and Y.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 in +0E before either dispatch path.
```

### 82:8174

Negative X and Y

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Subtract +1E from signed upward velocity using a reversed subtraction and negation.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Do the same with +1F and horizontal speed.
82:8193  16   8   BRA $82:820B
```

### 82:8195

Positive X, negative Y

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Subtract the vertical magnitude.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF
82:81AC  16   8   ADC $1A
82:81AE  16   8   STA $1A           ; Add the horizontal magnitude.
82:81B0  16   8   BRA $82:820B
```

### 82:81B2

Negative X, positive Y

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Add the vertical magnitude.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Subtract the horizontal magnitude.
82:81CD  16   8   BRA $82:820B
```

### 82:81CF

Positive X and Y

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF
82:81D8  16   8   ADC $1C
82:81DA  16   8   STA $1C           ; Add vertical magnitude.
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF
82:81E2  16   8   ADC $1A
82:81E4  16   8   STA $1A           ; Add horizontal magnitude.
82:81E6  16   8   BRA $82:820B
```

### 82:820B

Integrate both axes

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add the new horizontal speed to X, carrying and sign extending into +06.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the new upward speed from Y, propagating borrow into +09.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore saved status.
```

### 82:823D

Movement return

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The four movement callers entered with byte A and byte indexes.
```

### 82:80B4

Camera test

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned (X minus camera X plus 32) >= 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y only when unsigned (Y minus camera Y plus 16) < 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +0E outside the window.
82:80D8   8   8   RTL
```

### 82:80D9

Accepted position

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set $81 before dispatching by priority. Queue success is not tested by the torpedo.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)
```

### 82:83A3

Release projectile

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear words +00, +02, +0E and +2C. Fractions survive this release.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 84:9B03

Body collision eligibility

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require nonzero prior +0E and a clear $1F0C.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either nonzero player gate selects the fixed vehicle instead.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; Check the player slot at $0BA8.
84:9B23   8  16   BCC $84:9B3E
84:9B25   8  16   JMP $9D07
```

### 84:9B28

Ride Armor check

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Require active vehicle and a zero +30 in that record.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E
84:9B39   8  16   BCC $84:9B3E      ; No fallback to player on a miss.
84:9B3B   8  16   JMP $9D7E
```

### 84:9B3E

Body miss

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return zero with byte indexes.
84:9B42   8   8   RTL
```

### 84:9B43

Weapon scan

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Strip HP bit 7, then require remaining HP, clear +30 and nonzero prior +0E.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79
84:9B55   8  16   LDX #$1228
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip inhibited weapons.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D
84:9B6A   8  16   JMP $9E10         ; First overlap transfers to response lookup.
```

### 84:9B6D

Continue scan

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428        ; Scan eight $40-byte weapon records ending before the projectile pool.
84:9B77  16  16   BCC $84:9B58
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero if none qualifies.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve weapon overlap

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Use the unsigned weapon ID as a column.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read the relative row displacement selected by twice receiver +28.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read response in data bank $86. Negative values use secondary dispatch.
84:9E43   8  16   BPL $84:9E53
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:A4AB

Request impact

```asm
; Source    M   X   Instruction       Interpretation
84:A4AB   8   8   PHP
84:A4AC   8   8   LDA #$23
84:A4AE   8   8   JSL $8088A2       ; First issue the cue request.
84:A4B2   8   8   REP #$20
84:A4B4  16   8   LDA $05
84:A4B6  16   8   STA $0000         ; Pass the integer X and Y as scratch words.
84:A4B9  16   8   LDA $08
84:A4BB  16   8   STA $0002
84:A4BE  16   8   LDA #$0508
84:A4C1  16   8   STA $0004         ; Set the effect selector pair before transferring to common allocation.
84:A4C4  16   8   BRA $84:A463
```

### 84:A463

Attempt effect allocation

```asm
; Source    M   X   Instruction       Interpretation
84:A463  16   8   REP #$10
84:A465  16  16   SEP #$20
84:A467   8  16   JSL $8282D3       ; Search the separate $20-byte pool.
84:A46B   8  16   BNE $84:A4A9      ; Failure goes directly to the saved-status return.
```

### 84:A484

Populate impact slot

```asm
; Source    M   X   Instruction       Interpretation
84:A484   8  16   INC $0000,X
84:A487   8  16   LDA #$02
84:A489   8  16   STA $000A,X       ; Effect ID 2 belongs to a different pool.
84:A48C   8  16   LDA $0004
84:A48F   8  16   STA $0016,X
84:A492   8  16   LDA $0005
84:A495   8  16   STA $000B,X
84:A498   8  16   STZ $0018,X
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy impact position.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X
84:A4A9  16  16   PLP               ; Both outcomes restore the caller status.
```

### 82:82D3

Small effect allocator

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; Search from $1928 with a $20 stride. The 31-slot pool is independent of the eight projectiles.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 80:D24D

Scheduler selector

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; A nonzero $1F14 selects the restricted sweep.
80:D252   8   8   JSR $D4C0
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Ordinary projectile sweep

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; This scheduler visits projectiles before Launch Octopus runs as an enemy.
```

### 80:D267

Enemy selector

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Select by $1F15 independently of the projectile pass.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Ordinary enemy sweep

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A launch in this pass has already missed the ordinary projectile sweep for this invocation.
```

### 80:D500

Enemy sweep

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Process each active enemy before stepping to the next $40-byte record.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Owner ID dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Double enemy ID 7 for the $F8F3 directory.
```

### 80:F9EA

Owner bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9EA   8   8   JSL $81C429       ; Long call to Launch Octopus with D at the enemy.
80:F9EE   8   8   RTS
```

### 81:C429

Owner mode

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01
81:C42B   8   8   JMP ($C42E,X)     ; Offset 4 selects combat.
```

### 81:C530

Attack selection

```asm
; Source    M   X   Instruction       Interpretation
81:C530   8   8   LDA $33
81:C532   8   8   TSB $11
81:C534   8   8   LDX $02
81:C536   8   8   JSR ($C5D7,X)     ; Call the handler indexed by offset +02. Offsets 0 and 6 can launch $1E.
```

### 81:C5E3

Jumping substeps

```asm
; Source    M   X   Instruction       Interpretation
81:C5E3   8   8   LDX $03
81:C5E5   8   8   JMP ($C5E8,X)     ; Select via +03. Steps 2 and 4 can call the batch.
```

### 81:C92E

Standing substeps

```asm
; Source    M   X   Instruction       Interpretation
81:C92E   8   8   LDX $03
81:C930   8   8   JMP ($C933,X)     ; Step 2 tests the pose latch.
```

### 81:C65A

End airborne releases

```asm
; Source    M   X   Instruction       Interpretation
81:C65A   8   8   LDA #$06
81:C65C   8   8   STA $03           ; A negative marker selects step 6 instead of allocating.
81:C65E   8   8   LDA #$01
81:C660   8   8   JSR $CA35
81:C663   8   8   RTS
```

### 81:C95C

End standing releases

```asm
; Source    M   X   Instruction       Interpretation
81:C95C   8   8   LDA #$04
81:C95E   8   8   STA $03           ; A negative marker selects step 4.
81:C960   8   8   LDA #$00
81:C962   8   8   JSR $CA35
81:C965   8   8   LDA #$1E
81:C967   8   8   STA $34           ; Set recovery counter to 30.
81:C969   8   8   RTS
```

### 84:9E53

Normal response

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero response resets the result byte, but still processes weapon contact.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the row entry from low-seven-bit HP.
84:9E71   8  16   BMI $84:9E94
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Nonlethal path selects weapon mode 8.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; Except for weapon $1D, inhibit further weapon contact.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Lethal response and direction

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004         ; Return status $FF on defeat.
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Set HP bit 7 on both ordinary outcomes.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Resolve stationary contact

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; If the weapon is stationary compare its X with the projectile X.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Return contact result

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Preserve the response status before computing impact coordinates.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Store the X and Y results in the attacking weapon.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Restore A last. The torpedo tests Z from this pull, so overlap alone does not require impact.
84:9EE4   8   8   RTL
```

### 84:A4AA

Effect return

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA   8   8   RTL               ; Resume the torpedo at its unconditional release.
```

### 81:C664

Owner landing

```asm
; Source    M   X   Instruction       Interpretation
81:C664   8   8   JSL $84AC9B
81:C668   8   8   JSL $8281E8
81:C66C   8   8   JSL $8491BE
81:C670   8   8   LDA $2B
81:C672   8   8   AND #$04          ; Test the floor bit.
81:C674   8   8   BEQ $81:C683
81:C676   8   8   LDA #$08
81:C678   8   8   STA $03
81:C67A   8   8   LDA #$00
81:C67C   8   8   JSR $CA35
81:C67F   8   8   LDA #$1E
81:C681   8   8   STA $34           ; Start a 30-update cooldown after the landing transition.
81:C683   8   8   RTS
```

### 81:C684

Landing cooldown

```asm
; Source    M   X   Instruction       Interpretation
81:C684   8   8   JSL $84AC9B
81:C688   8   8   JSL $848EEA
81:C68C   8   8   DEC $34
81:C68E   8   8   BNE $81:C693      ; Continue until the decremented counter reaches zero.
81:C690   8   8   JMP $C9F7
```

### 81:C693

Return during landing cooldown

```asm
; Source    M   X   Instruction       Interpretation
81:C693   8   8   RTS               ; Wait for another update.
```

### 81:C975

Return during standing cooldown

```asm
; Source    M   X   Instruction       Interpretation
81:C975   8   8   RTS               ; Wait for another update.
```

### 81:C96A

Standing cooldown

```asm
; Source    M   X   Instruction       Interpretation
81:C96A   8   8   JSL $848EEA
81:C96E   8   8   DEC $34
81:C970   8   8   BNE $81:C975      ; Reach the next attack decision on the decrement to zero.
81:C972   8   8   JMP $C9F7
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/bosses/encounters/X1-LaunchOctopus.md`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/OctopusShot.cs`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`

## Open questions

- This pool has no direct event family. Type 3 owner $07 occurs at stage $01 index 66 (7616,512) and stage $0B index 52 (2496,768), both parameter 0. Placement does not prove any attack, pool availability or live update order.
- Data reads assume the standard X1 DBR $86. Script service $84:8F07 restores caller widths. Absolute vector reads lack a local subtype guard. The observed producer limits the counter to 2..0. The initial content of the global OR mask and reused slot fractions depends on context.
- LaunchOctopusControl.Projectile derives acceleration from fixed heading. The ROM chooses signs from current speeds every update. The six starting vectors agree through the first moving step. Speed wrap could separate the implementations if a projectile survived that long. The managed torpedo constructor takes facing directly and the host advances a script each surviving step. The reviewed native flight path contains no explicit script-advance call.
- OctopusShot.Contact handles player or vehicle before weapons. Its callback and hitWeapon latch do not by themselves establish equivalence to previous camera flags or response row 3. Column $11 can return zero despite overlap. A targeted runtime test should distinguish this case from a nonzero response and a simultaneous body hit.
- Existing tests cover partial reservation, retained fractions and right-facing first movement after parent loss. They were inspected only. All findings here are static, with no emulator, test execution or claim of complete parity.
