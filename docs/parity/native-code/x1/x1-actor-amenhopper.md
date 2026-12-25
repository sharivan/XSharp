# X1 — Amenhopper movement, first-update order and two child pools

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Across 13 streams, type 3 ID $20 has 15 placements. Four in stage 01 and eleven in stage 02 match the two packages by index, position, parameter, match bits and flags. Two children both numbered $0C run in different pools. The hostile shot pass precedes the enemy pass. The splash pass follows it. The hash-checked ground and controlled-water captures give 29 body random draws, 11 successful shots entering on the following numbered frame and two splashes entering on their allocation frame. All eleven sampled jumps took 17 ballistic updates from VY $0421. The first negative result was -31. The next fall update replaced it with -64 without resetting VX. These counts describe the archived cases and ordinary scheduler, not every stage or gate combination.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $0E68 + $40 * i, i = 0..14 | +$01 | 1 | Mode byte. Offsets zero, two, four, six and eight dispatch initialization, fall, water, ground and jump. | `82:AAD4`, `82:AAD6`, `82:827F`, `82:ABF2`, `82:AC01`, `82:AD1B`, `82:ADB1` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$02 | 1 | Even substate offset. Fall and water each use four words. Jump has three. The next controller interprets zero as entry. | `82:AB3F`, `82:AC30`, `82:AD2C` |
| Body or shot direct page | +$04 | 3 | X in 16.8 pixels, low fraction first. Children receive only the upper two bytes from the parent. | `82:8211`, `82:821E`, `82:ABE2`, `82:AE06` |
| Body or shot direct page | +$07 | 3 | Y in 16.8 pixels, increasing downward. Surface alignment and the six-pixel lift preserve the low fraction. | `82:8225`, `82:823A`, `82:ABC1`, `82:AD6E`, `82:AE0B` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$0A | 1 | Body ID $20, used for dispatch and common initialization. | `80:D556`, `82:8285` |
| Body or shot direct page | +$0E | 1 | Draw value $81 is reduced to one by the next normal pass. Failure or release clears it. | `80:D554`, `80:D4F7`, `82:80DD`, `82:80D6`, `82:83A9` |
| Body or shot direct page | +$0F | 1 | Bit 7 signals the terminal script record after an animation tick. Fall, water and jump consume this bit independently. | `82:ABEC`, `82:ABFB`, `82:AC6A`, `82:AD62` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$11 | 1 | Bit 6 selects right. Bits 1 through 3 are restored by the body mask and cleared on weapon response. | `82:AAD2`, `82:AAE1`, `82:ACA8`, `82:ACF3`, `82:ADDF` |
| Body or shot direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per update. Water starts at plus or minus 1120. Jump uses plus or minus 320 and fall preserves it. | `82:AC60`, `82:AD49`, `82:820F` |
| Body or shot direct page | +$1C | 2 | Signed upward velocity in 1/256 pixel per update. Jump starts at 1057, fall resets zero and terminals use post-move clamps. | `82:AD4E`, `82:AB4E`, `82:AB7C`, `82:8E3B`, `82:8E5A` |
| Body or shot direct page | +$1E | 1 | Unsigned gravity. Body and dry shot use 64. Wet shot uses 32 and surface motion uses zero. | `82:AB54`, `82:AC4A`, `82:AD54`, `82:8DF8`, `82:8E2D`, `82:81EE` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$1F | 1 | Horizontal acceleration magnitude 28 in water. The sign depends on the integration entry. Vertical-only acceleration ignores this byte even when it retains 28. | `82:AC4E`, `82:AC85`, `82:ACD0`, `82:81EC` |
| Body or shot direct page | +$20 | 2 | DBR-relative collider pointer. Body $CB6A and shot $C129 assume bank $86, also observed in the archived child entry logs. | `82:AB30`, `82:8DEE` |
| Body or shot direct page | +$22 | 4 | Integer previous X and Y words saved before the ordinary controller call. | `80:D54A`, `80:D54E`, `80:D4ED`, `80:D4F1` |
| Body or shot direct page | +$26 | 1 | Contact damage two for body and one for shot. | `82:AB1F`, `82:8DE1` |
| Body or shot direct page | +$27 | 1 | Health two for body and one for shot. Body survival tests the low seven bits. | `82:AB23`, `82:8DDF`, `82:AAE5` |
| Body or shot direct page | +$2B | 1 | Contact flags. Body checks floor bit 2 ahead of water and bits 1 or 0 during left or right runs. A new shot clears initial contact after choosing stationary mode. | `82:AB80`, `82:AC90`, `82:ACDB`, `82:8E12` |
| Body or shot direct page | +$2E | 1 | Unmasked terrain-below byte. Water entry compares exact $0D or $0E. | `82:AB91`, `82:8E1D` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$33 | 1 | Saved resource attribute mask $0E restored with TSB before each dispatch. | `82:AB17`, `82:AAD0` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$34 | 1 | Ground timer. First wait one, later waits 120 after land jumps. A single attempt occurs on 41 to 40. | `82:AC0D`, `82:AD12`, `82:AD24` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$35 | 1 | Sixty moving water visits per attempt. Retained over pauses, reversals, jumps, fall and grounded attempts. | `82:AB27`, `82:ADE2`, `82:ADE8` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$36 | 2 | Spawn integer X. At absolute distance at least 128 pixels, turn toward this anchor instead of the player. | `82:AB34`, `82:ADBF`, `82:ADCA`, `82:ADCC` |
| Enemy $0E68 + $40 * i, i = 0..14 | +$38 | 1 | Land jump marker. Zero selects water correction during preparation and a single ground visit on landing. | `82:AB29`, `82:AC07`, `82:ACC9`, `82:AD1F`, `82:AD76` |
| Hostile shot $1428 + $40 * i, i = 0..7 | +$01 | 1 | Offsets zero, two, four and six dispatch initialization, dry descent, wet descent and stationary countdown. | `82:8D97`, `82:827F`, `82:8E29`, `82:8E10` |
| Hostile shot $1428 + $40 * i, i = 0..7 | +$0A | 1 | Hostile ID $0C, temporarily $20 during common initialization. | `82:ADFF`, `82:8DCF`, `82:8DD7`, `80:D4F9` |
| Hostile shot $1428 + $40 * i, i = 0..7 | +$37 | 1 | Stationary lifetime in updates or moving limit in pixels. Zero triggers the explosion before either overlap query. | `82:8E04`, `82:8E61`, `82:8E6B`, `82:8DA0` |
| Hostile shot $1428 + $40 * i, i = 0..7 | +$38 | 2 | Spawn integer Y. Only the low byte participates in the modulo-256 distance subtraction. | `82:8DF2`, `82:8E67` |
| Splash $1928 + $20 * i, i = 0..30 | +$0A | 2 | Small-effect ID $0C and subtype one, two separate bytes. The caller supplies the unadjusted surface height. | `82:ABD0`, `82:ABD5`, `82:ABDD`, `81:F131` |
| ROM bank $86 | $C13D | 4 | Four bytes at stride one contain 24, 48, 80 and 128. The child masks its own random return to two bits. | `82:8DFE`, `82:8E00`, `82:8E01` |
| Low WRAM | $1F2D | 1 | Low byte of the surface offset. Only the body adds this offset and subtracts seven when placing the parent at entry. The splash gets the aligned surface. | `82:ABB3`, `82:ABB6`, `82:AC1E`, `82:AD88` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F933` | `67 FA` | `80` | `80:FA67` | `80:D55A` | Enemy ID $20 at twice its ID from $80:F8F3. |
| `80:F7AB` | `30 F8` | `80` | `80:F830` | `80:D4FD` | Hostile $0C, byte offset $18 in the $F793 table. |
| `80:F3E7` | `93 F4` | `80` | `80:F493` | `80:D36F` | Small-effect $0C, byte offset $18 in the $F3CF table. |
| `82:AB05` | `0F AB` | `82` | `82:AB0F` | `82:AAD6` | Body initialization at raw byte offset 0. |
| `82:AB07` | `3F AB` | `82` | `82:AB3F` | `82:AAD6` | Falling at raw byte offset 2. |
| `82:AB09` | `10 AC` | `82` | `82:AC10` | `82:AAD6` | Water travel at raw byte offset 4. |
| `82:AB0B` | `0E AD` | `82` | `82:AD0E` | `82:AAD6` | Ground wait at raw byte offset 6. |
| `82:AB0D` | `2C AD` | `82` | `82:AD2C` | `82:AAD6` | Jump at raw byte offset 8. |
| `82:AB44` | `4C AB` | `82` | `82:AB4C` | `82:AB41` | Fall initialization at raw byte offset 0. |
| `82:AB46` | `64 AB` | `82` | `82:AB64` | `82:AB41` | Fall motion at raw byte offset 2. |
| `82:AB48` | `E8 AB` | `82` | `82:ABE8` | `82:AB41` | Water landing at raw byte offset 4. |
| `82:AB4A` | `F7 AB` | `82` | `82:ABF7` | `82:AB41` | Ground landing at raw byte offset 6. |
| `82:AC35` | `3D AC` | `82` | `82:AC3D` | `82:AC32` | Start water cycle at raw byte offset 0. |
| `82:AC37` | `66 AC` | `82` | `82:AC66` | `82:AC32` | Preparation tick at raw byte offset 2. |
| `82:AC39` | `81 AC` | `82` | `82:AC81` | `82:AC32` | Left run at raw byte offset 4. |
| `82:AC3B` | `CC AC` | `82` | `82:ACCC` | `82:AC32` | Right run at raw byte offset 6. |
| `82:AD31` | `37 AD` | `82` | `82:AD37` | `82:AD2E` | Enter jump at raw byte offset 0. |
| `82:AD33` | `5E AD` | `82` | `82:AD5E` | `82:AD2E` | Advance preparation at raw byte offset 2. |
| `82:AD35` | `9B AD` | `82` | `82:AD9B` | `82:AD2E` | Ballistic motion at raw byte offset 4. |
| `82:8DC5` | `CD 8D` | `82` | `82:8DCD` | `82:8D99` | Initialize shot at raw byte offset 0. |
| `82:8DC7` | `15 8E` | `82` | `82:8E15` | `82:8D99` | Dry descent at raw byte offset 2. |
| `82:8DC9` | `42 8E` | `82` | `82:8E42` | `82:8D99` | Wet descent at raw byte offset 4. |
| `82:8DCB` | `61 8E` | `82` | `82:8E61` | `82:8D99` | Stationary countdown at raw byte offset 6. |
| `80:FA68` | `D0 AA 82` | encoded | `82:AAD0` | `80:FA67` | Enemy body long call. |
| `80:F831` | `97 8D 82` | encoded | `82:8D97` | `80:F830` | Independent hostile projectile. |
| `80:F494` | `1D F1 81` | encoded | `81:F11D` | `80:F493` | Splash subtype one. |
| `82:AB10` | `7D 82 82` | encoded | `82:827D` | `82:AB0F` | Shared body initializer. |
| `82:8DD2` | `7D 82 82` | encoded | `82:827D` | `82:8DD1` | Shot borrows the same initializer. |
| `82:ABC6` | `D3 82 82` | encoded | `82:82D3` | `82:ABC5` | Allocate a splash. |
| `82:ADF5` | `58 83 82` | encoded | `82:8358` | `82:ADF4` | Allocate the hostile projectile. |
| `82:AC86` | `95 81 82` | encoded | `82:8195` | `82:AC85` | Apply positive horizontal drag on a left run. |
| `82:ACD1` | `74 81 82` | encoded | `82:8174` | `82:ACD0` | Apply negative horizontal drag on a right run. |
| `82:AD9C` | `E8 81 82` | encoded | `82:81E8` | `82:AD9B` | Gravity without a VX correction. |
| `82:ADEB` | `86 90 84` | encoded | `84:9086` | `82:ADEA` | Random gate before requesting the slot. |
| `82:8DFB` | `86 90 84` | encoded | `84:9086` | `82:8DFA` | Separate child draw for the timer or distance. |
| `82:AAFC` | `6E 80 82` | encoded | `82:806E` | `82:AAFB` | Larger retention check. |
| `82:8DBD` | `B4 80 82` | encoded | `82:80B4` | `82:8DBC` | Smaller draw window. |
| `82:8DB9` | `A3 83 82` | encoded | `82:83A3` | `82:8DB8` | Clean up the projectile. |
| `82:AB2E` | `6A CB` | `86` | `86:CB6A` | `82:AB2D` | Body collision descriptor stored at +$20. |
| `82:8DEC` | `29 C1` | `86` | `86:C129` | `82:8DEB` | Independent projectile descriptor. |
| `82:8E02` | `3D C1` | `86` | `86:C13D` | `82:8E01` | Byte table indexed by the low two random bits. |
| `82:828B` | `E4 A5` | `86` | `86:A5E4` | `82:828A` | Group and resource pairs indexed by twice (ID minus one). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Select the hostile pass before the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Sample the scheduling byte separately from the body gate.
80:D250   8   8   BEQ $80:D257      ; Zero permits the ordinary pass.
80:D252   8   8   JSR $D4C0         ; The alternate pass has a different range and status test.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Visit the hostile pool first.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; A later body allocation cannot be visited by this earlier sweep.
```

### 80:D267

Select enemy processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Sample the vehicle and enemy gate after the preceding pools.
80:D26A   8   8   BEQ $80:D271      ; Zero enables ordinary enemy processing.
80:D26C   8   8   JSR $D51D         ; The restricted pass applies a sign test.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; This is the body pass between hostile and small-effect updates.
```

### 80:D293

Select the later small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; The small pool has its own scheduler gate.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary sweep.
80:D298   8   8   JSR $D380         ; The alternate sweep can delay a fresh positive record.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Process the small pool after the enemy.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; An active splash can be visited on its allocation update.
```

### 80:D500

Scan fifteen 64-byte enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First slot at $0E68.
80:D505  16   8   TCD               ; D becomes the current slot.
80:D506  16   8   SEP #$30          ; Normalize M and X to bytes before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an empty status byte.
80:D50C   8   8   JSR $D546         ; Snapshot and dispatch the enemy.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Stride by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve body ID $20.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Cache the integer X and Y words at +$22 and +$24.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 while retaining the low bit of a previous $81 draw flag.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID as an eight-bit table offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; In program bank $80, offset $40 selects the word at $F933.
```

### 80:FA67

Call the body by long address.

```asm
; Source    M   X   Instruction       Interpretation
80:FA67   8   8   JSL $82AAD0       ; The controller's RTL returns to this veneer before the scan resumes.
80:FA6B   8   8   RTS
```

### 82:AAD0

Run a mode before polling for weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
82:AAD0   8   8   LDA $33           ; Read the palette mask before even the first dispatch.
82:AAD2   8   8   TSB $11           ; Merge its set bits into the attribute byte.
82:AAD4   8   8   LDX $01           ; Mode is a byte offset with no local bounds check.
82:AAD6   8   8   JSR ($AB05,X)     ; Select one of five program-bank words.
82:AAD9   8   8   JSL $849B43       ; Poll weapons after the mode, so it can already have requested a child.
82:AADD   8   8   BEQ $82:AAF7      ; A zero return continues to the player test.
82:AADF   8   8   LDA #$0E
82:AAE1   8   8   TRB $11           ; Clear bits $0E for the hit presentation.
82:AAE3   8   8   LDA $27
82:AAE5   8   8   AND #$7F          ; Only the low seven HP bits determine survival.
82:AAE7   8   8   BNE $82:AAF7      ; Survivors still take the player and retention path.
82:AAE9   8   8   JSL $84A4AB       ; Request the body explosion first.
82:AAED   8   8   LDA #$01
82:AAEF   8   8   JSL $84A37F       ; Then pass drop selector one.
82:AAF3   8   8   JML $828387       ; Release the placement link and clear the slot header.
```

### 82:AAF7

Check player contact and the larger body lifetime window.

```asm
; Source    M   X   Instruction       Interpretation
82:AAF7   8   8   JSL $849B03       ; The body polls the player after weapons, unlike the independent shot.
82:AAFB   8   8   JSL $82806E       ; Test the 64-pixel margins.
82:AAFF   8   8   BCS $82:AAF3      ; Out of range returns through linked retirement without a drop.
82:AB01   8   8   JML $8280B4       ; Submit a surviving body. A failed draw alone does not retire this controller.
```

### 82:AB0F

Initialize the body and its persistent anchor.

```asm
; Source    M   X   Instruction       Interpretation
82:AB0F   8   8   JSL $82827D       ; Common initialization selects mode two and clears velocities and accelerations.
82:AB13   8   8   LDA $11
82:AB15   8   8   AND #$0E
82:AB17   8   8   STA $33           ; Retain bits $0E for later body updates.
82:AB19   8   8   LDA #$04
82:AB1B   8   8   STA $12           ; Set the draw-table offset to four.
82:AB1D   8   8   LDA #$02
82:AB1F   8   8   STA $26           ; Contact damage is two.
82:AB21   8   8   LDA #$02
82:AB23   8   8   STA $27           ; Body HP is two.
82:AB25   8   8   LDA #$3C
82:AB27   8   8   STA $35           ; Load 60 for the water-only shot clock.
82:AB29   8   8   STZ $38           ; Clear the land-jump marker.
82:AB2B   8   8   REP #$20
82:AB2D  16   8   LDA #$CB6A
82:AB30  16   8   STA $20           ; Use the record at DBR:$CB6A.
82:AB32  16   8   LDA $05
82:AB34  16   8   STA $36           ; Save integer X once as the anchor.
82:AB36  16   8   SEP #$20
82:AB38   8   8   LDA #$04
82:AB3A   8   8   JSL $848F07       ; Start selector four. Fall runs on a later dispatch.
82:AB3E   8   8   RTS
```

### 82:AB3F

Select a fall substate.

```asm
; Source    M   X   Instruction       Interpretation
82:AB3F   8   8   LDX $02
82:AB41   8   8   JMP ($AB44,X)     ; Offsets 0, 2, 4 and 6 select entry, falling, water landing and ground landing.
```

### 82:AB4C

Reset vertical motion on entry to fall.

```asm
; Source    M   X   Instruction       Interpretation
82:AB4C   8   8   REP #$20
82:AB4E  16   8   STZ $1C           ; Clear both bytes of VY, including the negative result left by jump. Retain VX.
82:AB50  16   8   SEP #$20
82:AB52   8   8   LDA #$40
82:AB54   8   8   STA $1E           ; Set gravity to 64 subpixels per update squared.
82:AB56   8   8   LDA #$FF
82:AB58   8   8   STA $2F           ; Mark airborne with $FF.
82:AB5A   8   8   LDA #$04
82:AB5C   8   8   JSL $848F07       ; Select script four again.
82:AB60   8   8   LDA #$02
82:AB62   8   8   STA $02           ; Set substate two and fall through to movement.
```

### 82:AB64

Move before limiting descent and resolving landing priority.

```asm
; Source    M   X   Instruction       Interpretation
82:AB64   8   8   JSL $848EEA       ; Consume an animation tick first.
82:AB68   8   8   JSL $8281E8       ; Integrate VY minus gravity and the existing VX.
82:AB6C   8   8   JSL $8491BE       ; Resolve terrain before testing the speed.
82:AB70   8   8   REP #$20
82:AB72  16   8   LDA $1C
82:AB74  16   8   CMP #$F800
82:AB77  16   8   BPL $82:AB7E      ; BPL tests N after the word comparison, without signed overflow correction.
82:AB79  16   8   LDA #$F800
82:AB7C  16   8   STA $1C           ; Cap stored VY at -2048 on the ordinary descent path. The preceding move has already run.
82:AB7E  16   8   SEP #$20
82:AB80   8   8   LDA $2B
82:AB82   8   8   AND #$04
82:AB84   8   8   BEQ $82:AB91      ; Only the absence of floor contact permits a water check.
82:AB86   8   8   LDA #$06
82:AB88   8   8   STA $02           ; Floor contact selects landing six even over water.
82:AB8A   8   8   LDA #$05
82:AB8C   8   8   JSL $848F07       ; Load selector five for the landing wait.
82:AB90   8   8   RTS
```

### 82:AB91

Recognize exact surface bytes and align integer Y.

```asm
; Source    M   X   Instruction       Interpretation
82:AB91   8   8   LDA $2E
82:AB93   8   8   CMP #$0E
82:AB95   8   8   BEQ $82:AB9B      ; An exact $0E qualifies.
82:AB97   8   8   CMP #$0D
82:AB99   8   8   BNE $82:ABE7      ; Any other result except $0D returns without a splash.
82:AB9B   8   8   LDA #$04
82:AB9D   8   8   STA $02           ; Select water landing before allocation.
82:AB9F   8   8   LDA #$05
82:ABA1   8   8   JSL $848F07       ; Select the same landing script as on ground.
82:ABA5   8   8   REP #$20
82:ABA7  16   8   LDA $08
82:ABA9  16   8   CLC
82:ABAA  16   8   ADC #$0007
82:ABAD  16   8   AND #$FFF0        ; Round (integer Y + 7) down to a multiple of 16.
82:ABB0  16   8   STA $0000         ; Keep the unadjusted surface for the child.
82:ABB3  16   8   LDA $1F2D
82:ABB6  16   8   AND #$00FF        ; Use only the low byte of $1F2D.
82:ABB9  16   8   CLC
82:ABBA  16   8   ADC $0000
82:ABBD  16   8   SEC
82:ABBE  16   8   SBC #$0007
82:ABC1  16   8   STA $08           ; Store surface plus offset minus seven, preserving the Y fraction.
82:ABC3  16   8   SEP #$20
82:ABC5   8   8   JSL $8282D3       ; Ask for a 32-byte small-effect slot. The allocator returns byte A and wide indexes.
```

### 82:ABC9

Install the splash at the unadjusted surface.

```asm
; Source    M   X   Instruction       Interpretation
82:ABC9   8  16   BNE $82:ABE5      ; A full pool skips only child creation.
82:ABCB   8  16   INC $0000,X       ; Mark the free slot active.
82:ABCE   8  16   LDA #$0C
82:ABD0   8  16   STA $000A,X       ; Assign small-effect ID $0C.
82:ABD3   8  16   LDA #$01
82:ABD5   8  16   STA $000B,X       ; Supply subtype one.
82:ABD8   8  16   REP #$20
82:ABDA  16  16   LDA $0000
82:ABDD  16  16   STA $0008,X       ; Copy the aligned surface, not the parent's adjusted Y.
82:ABE0  16  16   LDA $05
82:ABE2  16  16   STA $0005,X       ; Copy only integer X. Both child fractions survive.
```

### 82:ABE5

Unify both splash allocation exits.

```asm
; Source    M   X   Instruction       Interpretation
82:ABE5  16  16   SEP #$30          ; Success has word A and failure byte A. SEP restores byte widths on both.
82:ABE7   8   8   RTS               ; An ordinary non-water fall can also return here.
```

### 82:ABE8

Wait for the water landing script.

```asm
; Source    M   X   Instruction       Interpretation
82:ABE8   8   8   JSL $848EEA
82:ABEC   8   8   LDA $0F
82:ABEE   8   8   BPL $82:ABF6      ; The terminal flag must be set after advancement.
82:ABF0   8   8   LDA #$04
82:ABF2   8   8   STA $01           ; Select water mode four.
82:ABF4   8   8   STZ $02           ; Clear substate for the next dispatch.
82:ABF6   8   8   RTS
```

### 82:ABF7

Choose the first or subsequent ground delay.

```asm
; Source    M   X   Instruction       Interpretation
82:ABF7   8   8   JSL $848EEA
82:ABFB   8   8   LDA $0F
82:ABFD   8   8   BPL $82:AC0F      ; Keep waiting for the terminal flag.
82:ABFF   8   8   LDA #$06
82:AC01   8   8   STA $01           ; Select mode six.
82:AC03   8   8   STZ $02
82:AC05   8   8   LDA #$01
82:AC07   8   8   LDX $38
82:AC09   8   8   BEQ $82:AC0D      ; A zero marker keeps the initial delay of one.
82:AC0B   8   8   LDA #$78          ; A previous land jump requests 120 visits.
82:AC0D   8   8   STA $34           ; Commit the delay without decrementing it yet.
82:AC0F   8   8   RTS
```

### 82:AC10

Snap before every water substate.

```asm
; Source    M   X   Instruction       Interpretation
82:AC10   8   8   REP #$20
82:AC12  16   8   LDA $08
82:AC14  16   8   CLC
82:AC15  16   8   ADC #$0007
82:AC18  16   8   AND #$FFF0        ; Recalculate the aligned surface from the current integer Y.
82:AC1B  16   8   STA $0000
82:AC1E  16   8   LDA $1F2D
82:AC21  16   8   AND #$00FF        ; Ignore the adjacent high byte of the word read.
82:AC24  16   8   CLC
82:AC25  16   8   ADC $0000
82:AC28  16   8   SEC
82:AC29  16   8   SBC #$0007
82:AC2C  16   8   STA $08           ; Apply offset minus seven before motion.
82:AC2E  16   8   SEP #$20
82:AC30   8   8   LDX $02
82:AC32   8   8   JMP ($AC35,X)     ; Select preparation, waiting, left or right.
```

### 82:AC3D

Choose a facing and prepare a water run.

```asm
; Source    M   X   Instruction       Interpretation
82:AC3D   8   8   JSR $ADB6         ; Face the player or anchor according to horizontal distance.
82:AC40   8   8   LDA #$02
82:AC42   8   8   STA $02
82:AC44   8   8   LDA #$01
82:AC46   8   8   JSL $848F07       ; Start preparation selector one.
82:AC4A   8   8   STZ $1E           ; Disable gravity.
82:AC4C   8   8   LDA #$1C
82:AC4E   8   8   STA $1F           ; Store 28 as the horizontal acceleration magnitude.
82:AC50   8   8   LDA $11
82:AC52   8   8   ASL A
82:AC53   8   8   ASL A             ; Shift facing bit 6 into carry.
82:AC54   8   8   REP #$20
82:AC56  16   8   BCC $82:AC5D      ; Clear carry selects negative VX.
82:AC58  16   8   LDA #$0460        ; Right starts at +1120 subpixels per update.
82:AC5B  16   8   BRA $82:AC60      ; Join the word stores with M16.
```

### 82:AC5D

Install signed run speed and zero VY.

```asm
; Source    M   X   Instruction       Interpretation
82:AC5D  16   8   LDA #$FBA0        ; Left begins at -1120.
82:AC60  16   8   STA $1A           ; Both paths store VX here.
82:AC62  16   8   STZ $1C           ; Clear VY before the wait.
82:AC64  16   8   SEP #$20
```

### 82:AC66

Wait for preparation before allowing water motion.

```asm
; Source    M   X   Instruction       Interpretation
82:AC66   8   8   JSL $848EEA       ; Entry falls through, spending the first tick immediately.
82:AC6A   8   8   LDA $0F
82:AC6C   8   8   BPL $82:AC80      ; Without the terminal flag, return without moving or aging +$35.
82:AC6E   8   8   LDA #$02
82:AC70   8   8   JSL $848F07       ; Select script two.
82:AC74   8   8   LDA $11
82:AC76   8   8   ASL A
82:AC77   8   8   ASL A
82:AC78   8   8   LDA #$04
82:AC7A   8   8   BCC $82:AC7E      ; Clear carry keeps left substate four.
82:AC7C   8   8   LDA #$06
82:AC7E   8   8   STA $02           ; Right selects six. The first move waits for another update.
82:AC80   8   8   RTS
```

### 82:AC81

Move left, attempt a shot and choose the obstacle response.

```asm
; Source    M   X   Instruction       Interpretation
82:AC81   8   8   JSL $848EEA
82:AC85   8   8   JSL $828195       ; Add 28 before moving. The first unobstructed step is -1092 subpixels.
82:AC89   8   8   JSR $ADE2         ; Age the shot clock before the terrain call.
82:AC8C   8   8   JSL $8491BE       ; Terrain can change integer position after the shot origin was copied.
82:AC90   8   8   LDA $2B
82:AC92   8   8   AND #$02
82:AC94   8   8   BEQ $82:ACB8      ; Without contact bit 1, go directly to the zero-speed test.
82:AC96   8   8   LDA #$E6
82:AC98   8   8   STA $29           ; Probe 26 pixels left.
82:AC9A   8   8   LDA #$E0
82:AC9C   8   8   STA $2A           ; Use -32 pixels vertically.
82:AC9E   8   8   JSL $8490A0       ; Read the side material.
82:ACA2   8   8   CMP #$34
82:ACA4   8   8   BCC $82:ACC3      ; An unsigned byte below $34 starts a water jump even when VX just reached zero.
82:ACA6   8   8   LDA #$40
82:ACA8   8   8   TSB $11           ; A higher or equal result sets facing right.
82:ACAA   8   8   LDA #$06
82:ACAC   8   8   STA $02           ; Switch substate without a new preparation.
82:ACAE   8   8   REP #$20
82:ACB0  16   8   LDA $1A
82:ACB2  16   8   EOR #$FFFF
82:ACB5  16   8   INC A
82:ACB6  16   8   STA $1A           ; Negate the post-move velocity in 16 bits.
82:ACB8  16   8   REP #$20          ; Normalize A after both paths.
82:ACBA  16   8   LDA $1A
82:ACBC  16   8   SEP #$20
82:ACBE   8   8   BNE $82:ACC2      ; Test the full word loaded before SEP. Nonzero continues.
82:ACC0   8   8   STZ $02           ; Zero requests fresh preparation.
82:ACC2   8   8   RTS
```

### 82:ACC3

Select a jump from water.

```asm
; Source    M   X   Instruction       Interpretation
82:ACC3   8   8   LDA #$08
82:ACC5   8   8   STA $01           ; Install mode eight without jumping immediately.
82:ACC7   8   8   STZ $02           ; Reset its substate.
82:ACC9   8   8   STZ $38           ; Clear the land flag so preparation still snaps to the surface.
82:ACCB   8   8   RTS
```

### 82:ACCC

Move right with symmetric drag and a distinct contact bit.

```asm
; Source    M   X   Instruction       Interpretation
82:ACCC   8   8   JSL $848EEA
82:ACD0   8   8   JSL $828174       ; Subtract 28 before movement. The first unobstructed step is +1092 subpixels.
82:ACD4   8   8   JSR $ADE2         ; Use the same persistent clock as the left path.
82:ACD7   8   8   JSL $8491BE       ; Resolve the moved body.
82:ACDB   8   8   LDA $2B
82:ACDD   8   8   AND #$01
82:ACDF   8   8   BEQ $82:AD03      ; Right checks contact bit zero.
82:ACE1   8   8   LDA #$1A
82:ACE3   8   8   STA $29           ; Set the horizontal probe to +26.
82:ACE5   8   8   LDA #$E0
82:ACE7   8   8   STA $2A           ; Set the vertical probe to -32.
82:ACE9   8   8   JSL $8490A0
82:ACED   8   8   CMP #$34
82:ACEF   8   8   BCC $82:ACC3      ; Codes below $34 use the shared jump path. There is no six-bit mask in this comparison.
82:ACF1   8   8   LDA #$40
82:ACF3   8   8   TRB $11           ; Clear facing bit 6 for left.
82:ACF5   8   8   LDA #$04
82:ACF7   8   8   STA $02           ; Select substate four.
82:ACF9   8   8   REP #$20
82:ACFB  16   8   LDA $1A
82:ACFD  16   8   EOR #$FFFF
82:AD00  16   8   INC A
82:AD01  16   8   STA $1A           ; Negate VX after movement.
82:AD03  16   8   REP #$20
82:AD05  16   8   LDA $1A
82:AD07  16   8   SEP #$20
82:AD09   8   8   BNE $82:AD0D      ; Nonzero stays in motion. Forty unobstructed steps sum to 21840 subpixels in magnitude.
82:AD0B   8   8   STZ $02           ; Restart preparation without resetting the shot timer.
82:AD0D   8   8   RTS
```

### 82:AD0E

Advance the ground wait.

```asm
; Source    M   X   Instruction       Interpretation
82:AD0E   8   8   JSL $848EEA
82:AD12   8   8   DEC $34           ; Decrement after the animation tick.
82:AD14   8   8   BNE $82:AD22      ; Only a nonzero remainder can request a shot.
82:AD16   8   8   JSR $ADB6         ; Recompute facing on expiry.
82:AD19   8   8   LDA #$08
82:AD1B   8   8   STA $01           ; Select jump mode eight.
82:AD1D   8   8   LDA #$01
82:AD1F   8   8   STA $38           ; Mark a land jump before returning.
82:AD21   8   8   RTS
```

### 82:AD22

Attempt a shot at 40 remaining ground visits.

```asm
; Source    M   X   Instruction       Interpretation
82:AD22   8   8   LDA $34
82:AD24   8   8   CMP #$28
82:AD26   8   8   BNE $82:AD2B      ; The test uses the decremented count, so it is the 41 to 40 transition.
82:AD28   8   8   JSR $ADEA         ; Enter the random gate directly. Do not decrement or reload the water timer.
82:AD2B   8   8   RTS
```

### 82:AD2C

Dispatch jump entry, preparation and flight.

```asm
; Source    M   X   Instruction       Interpretation
82:AD2C   8   8   LDX $02
82:AD2E   8   8   JMP ($AD31,X)     ; Use raw byte offsets zero, two and four.
```

### 82:AD37

Prepare a fixed launch without immediately integrating.

```asm
; Source    M   X   Instruction       Interpretation
82:AD37   8   8   LDA #$02
82:AD39   8   8   STA $02           ; Set substate two.
82:AD3B   8   8   LDA $11
82:AD3D   8   8   ASL A
82:AD3E   8   8   ASL A             ; Facing bit 6 becomes carry.
82:AD3F   8   8   REP #$20
82:AD41  16   8   LDA #$0140
82:AD44  16   8   BCS $82:AD49      ; Carry set keeps +320. Otherwise load -320.
82:AD46  16   8   LDA #$FEC0
82:AD49  16   8   STA $1A           ; Store signed VX.
82:AD4B  16   8   LDA #$0421
82:AD4E  16   8   STA $1C           ; Store upward speed 1057.
82:AD50  16   8   SEP #$20
82:AD52   8   8   LDA #$40
82:AD54   8   8   STA $1E           ; Install gravity 64.
82:AD56   8   8   LDA #$03
82:AD58   8   8   JSL $848F07       ; Select script three.
82:AD5C   8   8   BRA $82:AD76      ; Skip the preparation tick and join the optional water correction.
```

### 82:AD5E

On the terminal flag lift the integer origin by six.

```asm
; Source    M   X   Instruction       Interpretation
82:AD5E   8   8   JSL $848EEA
82:AD62   8   8   LDA $0F
82:AD64   8   8   BPL $82:AD76      ; While waiting, skip the lift but still check the water correction.
82:AD66   8   8   REP #$20
82:AD68  16   8   LDA $08
82:AD6A  16   8   SEC
82:AD6B  16   8   SBC #$0006        ; Subtract six pixels from integer Y only.
82:AD6E  16   8   STA $08           ; The surface correction can subsequently replace this result.
82:AD70  16   8   SEP #$20
82:AD72   8   8   LDA #$04
82:AD74   8   8   STA $02           ; Select substate four for the next visit.
```

### 82:AD76

Apply the jump preparation water correction.

```asm
; Source    M   X   Instruction       Interpretation
82:AD76   8   8   LDA $38
82:AD78   8   8   BNE $82:AD98      ; A nonzero land flag skips the correction entirely.
82:AD7A   8   8   REP #$20
82:AD7C  16   8   LDA $08
82:AD7E  16   8   CLC
82:AD7F  16   8   ADC #$0007
82:AD82  16   8   AND #$FFF0        ; Realign using the current integer Y, including a possible six-pixel lift.
82:AD85  16   8   STA $0000
82:AD88  16   8   LDA $1F2D
82:AD8B  16   8   AND #$00FF        ; Again use only the unsigned low byte of the global offset.
82:AD8E  16   8   CLC
82:AD8F  16   8   ADC $0000
82:AD92  16   8   SEC
82:AD93  16   8   SBC #$0007
82:AD96  16   8   STA $08           ; Commit the adjusted integer Y without replacing its fraction.
82:AD98  16   8   SEP #$20          ; Normalize byte A even if no correction ran.
82:AD9A   8   8   RTS
```

### 82:AD9B

Advance the ballistic phase through its first negative VY.

```asm
; Source    M   X   Instruction       Interpretation
82:AD9B   8   8   JSL $8281E8       ; Subtract gravity before moving. This entry ignores the horizontal drag byte left by water.
82:AD9F   8   8   JSL $848EEA       ; The animation advances after motion.
82:ADA3   8   8   JSL $8491BE       ; Resolve terrain before testing the stored VY word.
82:ADA7   8   8   REP #$20
82:ADA9  16   8   LDA $1C
82:ADAB  16   8   SEP #$20
82:ADAD   8   8   BPL $82:ADB5      ; A nonnegative velocity keeps flight. At constant gravity, visit 16 leaves +33 and visit 17 leaves -31.
82:ADAF   8   8   LDA #$02
82:ADB1   8   8   STA $01           ; Request fall only after the negative step has already moved.
82:ADB3   8   8   STZ $02           ; The next update enters fall zero, which resets VY but retains VX.
82:ADB5   8   8   RTS
```

### 82:ADB6

Choose player or anchor by unsigned X distance.

```asm
; Source    M   X   Instruction       Interpretation
82:ADB6   8   8   LDA #$40
82:ADB8   8   8   TRB $11           ; Clear facing bit 6 before computing a new value.
82:ADBA   8   8   REP #$20
82:ADBC  16   8   LDA $05
82:ADBE  16   8   SEC
82:ADBF  16   8   SBC $36
82:ADC1  16   8   BCS $82:ADC7      ; If current X is at least the anchor, skip negation.
82:ADC3  16   8   EOR #$FFFF
82:ADC6  16   8   INC A             ; Otherwise complete the two's complement to get absolute distance.
82:ADC7  16   8   CMP #$0080
82:ADCA  16   8   BCC $82:ADD3      ; Strictly below 128 pixels, target the player.
82:ADCC  16   8   LDA $36
82:ADCE  16   8   SEC
82:ADCF  16   8   SBC $05           ; At 128 or beyond, compare anchor against current X.
82:ADD1  16   8   BRA $82:ADD9      ; Carry is the unsigned greater-or-equal result.
```

### 82:ADD3

Encode target X greater than or equal to current X as facing right.

```asm
; Source    M   X   Instruction       Interpretation
82:ADD3  16   8   LDA $0BAD         ; Read the player's integer X only on the near-anchor route.
82:ADD6  16   8   SEC
82:ADD7  16   8   SBC $05           ; Equality sets carry and therefore faces right.
82:ADD9  16   8   SEP #$20          ; SEP and LDA leave carry intact on either route.
82:ADDB   8   8   LDA #$00
82:ADDD   8   8   ROR A
82:ADDE   8   8   ROR A             ; The second rotation moves the original carry into bit 6.
82:ADDF   8   8   TSB $11           ; Merge the resulting mask into the attributes.
82:ADE1   8   8   RTS
```

### 82:ADE2

Count only moving water updates.

```asm
; Source    M   X   Instruction       Interpretation
82:ADE2   8   8   DEC $35           ; Both movement directions decrement this byte.
82:ADE4   8   8   BNE $82:AE10      ; A nonzero result returns without consuming a random value.
82:ADE6   8   8   LDA #$3C
82:ADE8   8   8   STA $35           ; Reload 60 before testing randomness or slot pressure.
```

### 82:ADEA

Draw one random value before asking for a hostile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:ADEA   8   8   JSL $849086       ; Ground attempts enter here without touching +$35.
82:ADEE   8   8   AND #$1F
82:ADF0   8   8   CMP #$0B          ; The low five bits must be in 0 through 10 inclusive.
82:ADF2   8   8   BCS $82:AE0E      ; Reject 11 through 31 before scanning the pool.
82:ADF4   8   8   JSL $828358       ; A successful gate requests a free 64-byte record.
```

### 82:ADF8

Publish hostile family $0C before terrain resolution.

```asm
; Source    M   X   Instruction       Interpretation
82:ADF8   8  16   BNE $82:AE0E      ; A full pool skips all child stores.
82:ADFA   8  16   INC $0000,X       ; Increment the free status byte, leaving the phase zero.
82:ADFD   8  16   LDA #$0C
82:ADFF   8  16   STA $000A,X       ; ID $0C here uses the hostile directory, not the splash directory.
82:AE02   8  16   REP #$20
82:AE04  16  16   LDA $05
82:AE06  16  16   STA $0005,X       ; Copy the current integer X without its fraction.
82:AE09  16  16   LDA $08
82:AE0B  16  16   STA $0008,X       ; Copy the integer Y in the same way. This path writes no parent pointer or subtype.
```

### 82:AE0E

Restore byte widths after a shot attempt.

```asm
; Source    M   X   Instruction       Interpretation
82:AE0E  16  16   SEP #$30          ; The random rejection, allocation failure and success paths enter with different widths. SEP normalizes them.
82:AE10   8   8   RTS               ; A non-expired moving clock also returns here.
```

### 80:D4A3

Visit eight hostile slots of 64 bytes each.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Begin at $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Ignore empty slots.
80:D4AF   8   8   JSR $D4E9         ; Snapshot the previous position and dispatch.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by 64 bytes.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Look up a hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save both integer coordinates for collision.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of +$0E, leaving the prior $81 draw result as one.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double the family ID.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; For $0C use $80:F7AB in program bank $80.
```

### 80:F830

Dispatch the hostile child.

```asm
; Source    M   X   Instruction       Interpretation
80:F830   8   8   JSL $828D97       ; This veneer calls the independent projectile controller.
80:F834   8   8   RTS
```

### 80:D35B

Visit the distinct small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip free records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear only the high presentation bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; For ID $0C select $80:F3E7, not $80:F7AB.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Use a 32-byte stride.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; The exclusive end $1D08 allows 31 entries.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F493

Dispatch the surface splash.

```asm
; Source    M   X   Instruction       Interpretation
80:F493   8   8   JSL $81F11D       ; The small-effect veneer reaches $81:F11D.
80:F497   8   8   RTS
```

### 81:F11D

Identify the splash subtype-one initialization route.

```asm
; Source    M   X   Instruction       Interpretation
81:F11D   8   8   LDA $01
81:F11F   8   8   BNE $81:F165      ; Subsequent calls bypass the initialization prefix.
81:F121   8   8   INC $01           ; Mark the first visit.
81:F123   8   8   LDA $7F8218
81:F127   8   8   STA $18
81:F129   8   8   LDA #$25
81:F12B   8   8   STA $11
81:F12D   8   8   LDA #$1A
81:F12F   8   8   STA $16           ; Select group $1A.
81:F131   8   8   LDA $0B
81:F133   8   8   AND #$7F          ; Use the low seven subtype bits for the selector.
81:F135   8   8   JSL $848F07       ; Load selector one in the body-created splash.
81:F139   8   8   STZ $12
81:F13B   8   8   LDA $0B
81:F13D   8   8   BIT #$02
81:F13F   8   8   BEQ $81:F165      ; Subtype one has bit 1 clear, joining the ordinary continuation at $81:F165.
```

### 82:8D97

Run the child mode before prioritizing terminal conditions.

```asm
; Source    M   X   Instruction       Interpretation
82:8D97   8   8   LDX $01
82:8D99   8   8   JSR ($8DC5,X)     ; Four words dispatch initialization, dry descent, wet descent or a stationary timer.
82:8D9C   8   8   LDA $2B
82:8D9E   8   8   BNE $82:8DB4      ; Any nonzero contact short-circuits fuse and receiver checks.
82:8DA0   8   8   LDA $37
82:8DA2   8   8   BEQ $82:8DB4      ; Zero remaining also explodes immediately.
82:8DA4   8   8   JSL $849B03       ; Test the player before weapons.
82:8DA8   8   8   BNE $82:8DB4      ; A player hit bypasses the weapon drop path.
82:8DAA   8   8   JSL $849B43
82:8DAE   8   8   BEQ $82:8DBC      ; No weapon hit goes to draw.
82:8DB0   8   8   JSL $84A37F       ; Pass the weapon result to the drop routine before explosion.
82:8DB4   8   8   JSL $84A4AB       ; All three terminal tests and the weapon path request the explosion.
82:8DB8   8   8   JML $8283A3       ; Use projectile cleanup without releasing a body reservation.
```

### 82:8DBC

Draw only a surviving projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:8DBC   8   8   JSL $8280B4       ; Attempt a draw after the queries.
82:8DC0   8   8   LDA $0E
82:8DC2   8   8   BEQ $82:8DB8      ; Zero draw state skips the explosion and reaches cleanup directly.
82:8DC4   8   8   RTL
```

### 82:8DCD

Temporarily borrow the body identity and initialize the projectile lifetime.

```asm
; Source    M   X   Instruction       Interpretation
82:8DCD   8   8   LDA #$20
82:8DCF   8   8   STA $0A           ; Use ID $20 only while selecting common resource metadata.
82:8DD1   8   8   JSL $82827D       ; Set mode two and clear velocity and accelerations.
82:8DD5   8   8   LDA #$0C
82:8DD7   8   8   STA $0A           ; Restore the hostile ID $0C.
82:8DD9   8   8   LDA #$04
82:8DDB   8   8   STA $12
82:8DDD   8   8   LDA #$01
82:8DDF   8   8   STA $27           ; Set HP and contact damage to one.
82:8DE1   8   8   STA $26
82:8DE3   8   8   LDA #$06
82:8DE5   8   8   JSL $848F07       ; Select script six.
82:8DE9   8   8   REP #$20
82:8DEB  16   8   LDA #$C129
82:8DEE  16   8   STA $20           ; Use DBR:$C129 independently of the body descriptor.
82:8DF0  16   8   LDA $08
82:8DF2  16   8   STA $38           ; Capture the spawn Y word as the distance origin.
82:8DF4  16   8   SEP #$20
82:8DF6   8   8   LDA #$40
82:8DF8   8   8   STA $1E           ; Set acceleration to 64.
82:8DFA   8   8   JSL $849086       ; Use a separate random draw from the parent's admission draw.
82:8DFE   8   8   AND #$03
82:8E00   8   8   TAX
82:8E01   8   8   LDA $C13D,X       ; The two-bit index selects one of four distances or timer values.
82:8E04   8   8   STA $37
82:8E06   8   8   JSL $8491BE       ; Test terrain before the first draw.
82:8E0A   8   8   LDA $2B
82:8E0C   8   8   BEQ $82:8E14      ; Without initial contact, retain mode two.
82:8E0E   8   8   LDA #$06
82:8E10   8   8   STA $01           ; Any initial contact selects mode six.
82:8E12   8   8   STZ $2B           ; Clear contact so the outer test does not explode the newly stationary shot.
82:8E14   8   8   RTS
```

### 82:8E15

Advance dry descent and detect the water transition.

```asm
; Source    M   X   Instruction       Interpretation
82:8E15   8   8   JSL $8281E8       ; Apply the existing gravity before checking water.
82:8E19   8   8   JSL $8491BE
82:8E1D   8   8   LDA $2E
82:8E1F   8   8   CMP #$0E
82:8E21   8   8   BEQ $82:8E27      ; Only exact $0E or $0D select the wet mode.
82:8E23   8   8   CMP #$0D
82:8E25   8   8   BNE $82:8E2F      ; Other values bypass the mode change.
82:8E27   8   8   LDA #$04
82:8E29   8   8   STA $01           ; The wet controller starts on the next dispatch.
82:8E2B   8   8   LDA #$20
82:8E2D   8   8   STA $1E           ; Change gravity to 32 after the present move.
82:8E2F   8   8   REP #$20
82:8E31  16   8   LDA $1C
82:8E33  16   8   CMP #$FC00
82:8E36  16   8   BPL $82:8E3D      ; The current update still compares against the dry limit -1024.
82:8E38  16   8   LDA #$FC00
82:8E3B  16   8   STA $1C           ; Limit stored VY after moving.
82:8E3D  16   8   SEP #$20
82:8E3F   8   8   JMP $8E64         ; Continue in byte mode to the distance check.
```

### 82:8E42

Advance the wet projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:8E42   8   8   JSL $8281E8       ; Integrate with the reduced acceleration.
82:8E46   8   8   JSL $848EEA       ; Advance the animation only on this moving wet route.
82:8E4A   8   8   JSL $8491BE
82:8E4E   8   8   REP #$20
82:8E50  16   8   LDA $1C
82:8E52  16   8   CMP #$FE00        ; Use the negative flag of the comparison with -512.
82:8E55  16   8   BPL $82:8E5C
82:8E57  16   8   LDA #$FE00
82:8E5A  16   8   STA $1C           ; Limit stored descent speed after movement.
82:8E5C  16   8   SEP #$20
82:8E5E   8   8   JMP $8E64         ; Use the same displacement check as on dry descent.
```

### 82:8E61

Consume the stationary timer.

```asm
; Source    M   X   Instruction       Interpretation
82:8E61   8   8   DEC $37           ; One decrement per stationary visit, without translation or animation advancement.
82:8E63   8   8   RTS
```

### 82:8E64

Test unsigned vertical distance using only low bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:8E64   8   8   LDA $08           ; Both incoming jumps have already restored byte A.
82:8E66   8   8   SEC
82:8E67   8   8   SBC $38           ; Subtract the low spawn Y from the low current Y modulo 256. The high bytes do not participate.
82:8E69   8   8   SEP #$20
82:8E6B   8   8   CMP $37           ; Compare with the original threshold. Moving shots do not age it by decrement.
82:8E6D   8   8   BCC $82:8E71      ; Only a strictly smaller displacement survives.
82:8E6F   8   8   STZ $37           ; Set zero so the outer routine explodes the child.
82:8E71   8   8   RTS
```

### 82:827D

Resolve common resources and reset movement.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase two for either caller.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Double ID minus one. The body and temporary projectile ID $20 select byte offset $3E.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; With DBR $86 the entry at $86:A622 supplies group $2E.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The second byte $2C indexes the two WRAM resource arrays.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Load the current attributes from the resource mapping.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear VX and then VY.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E           ; A single word clears both acceleration bytes.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:81E8

Apply vertical acceleration without the horizontal term.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Mask off the separate horizontal byte.
82:81F1  16   8   SBC $1C
82:81F3  16   8   EOR #$FFFF        ; Complement and increment the difference to obtain VY minus gravity.
82:81F6  16   8   INC A
82:81F7  16   8   STA $1C           ; Store VY before moving.
82:81F9  16   8   BRA $82:820B      ; The shared integrator still applies VX. It never reads the horizontal acceleration here.
```

### 82:820B

Apply signed 8.8 velocities to 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; The gravity path enters with M16. Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add VX to the fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Negative VX needs $FF for sign extension.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Commit the high X byte with carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward-positive VY from screen Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative VY uses $FF as its high extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Propagate the borrow into the high Y byte.
82:823C   8   8   PLP               ; Restore caller status saved by the movement entry.
```

### 82:823D

Return from integration.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; These calls restore byte A and indexes.
```

### 82:806E

Use the larger body retention interval.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Unsigned X minus camera X plus 64 must be under 384.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned Y minus camera Y plus 64 must be under 352.
82:808C  16   8   SEP #$20          ; Restore byte A without changing comparison carry.
82:808E   8   8   RTL
```

### 82:80B4

Evaluate the smaller draw interval.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require X relative to camera in [-32, 288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require Y relative to camera in [-16, 240).
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; A failed draw clears the entire draw byte.
82:80D8   8   8   RTL
```

### 82:80D9

Mark a successful draw before selecting the draw routine.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81. The next normal pool sweep strips the high bit only.
82:80DF   8   8   SEP #$30          ; Restore byte widths.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch through the selected word. Submission is outside this controller review.
```

### 82:8358

Find a free hostile record.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Scan from $1428 in steps of $40.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A zero word selects the common success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Terminate below $1628, for eight slots.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns one with wide X.
82:8371   8  16   RTL
```

### 82:82D3

Find a free small-effect record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Scan from $1928 in steps of $20.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Check the leading word, not just the activity byte.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08, for 31 slots.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns one with wide X.
82:82EC   8  16   RTL
```

### 82:833B

Return success for either pool.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and select byte A without narrowing the slot address in X.
82:833D   8  16   RTL
```

### 82:83A3

Release a hostile shot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity, mode and the next word.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E           ; Clear the draw and flag bytes together.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. This sequence leaves coordinate fractions intact.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-Amenhopper.md`
- `docs/enemies/native/amenhopper-source.json`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`
- `XSharp.Enemies.X1/Enemies/Functional/AmenhopperMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Amenhopper.cs`
- `XSharp.Enemies.X1/Enemies/Functional/AmenhopperProjectile.cs`
- `XSharp.Enemies.X1/Enemies/Functional/AmenhopperProjectileMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/AmenhopperSplash.cs`
- `docs/enemies/native/captures/amenhopper-ground-actors.csv`
- `docs/enemies/native/captures/amenhopper-ground-allocations.csv`
- `docs/enemies/native/captures/amenhopper-ground-child-entries.csv`
- `docs/enemies/native/captures/amenhopper-ground-random.csv`
- `docs/enemies/native/captures/amenhopper-water-actors.csv`
- `docs/enemies/native/captures/amenhopper-water-allocations.csv`
- `docs/enemies/native/captures/amenhopper-water-child-entries.csv`
- `docs/enemies/native/captures/amenhopper-water-random.csv`
- `docs/enemies/native/captures/amenhopper-water-splash-inputs.csv`

## Open questions

- The ground and controlled-water fixtures each contain 1800 body rows. Water queries and some receiver outcomes were substituted in the archived experiment. The six ground shots and five water shots all used $1428, and both water splashes used $1968. These samples do not test a saturated pool, fresh random sequences, all placements or render timing.
- The XSharp body rounds shot origins to integer pixels, the slot bridge reapplies retained fractions and the projectile skips its spawn frame. The splash calls Advance on spawn. These choices agree with the reviewed ordering. The optional slot mode, scheduler interruptions, external damage, natural water offsets and live world collision equivalence were not run here.
- The arithmetic examples assume ordinary in-range motion. The native speed comparisons test N after CMP without correcting signed overflow. The managed signed comparison is not evidence for arbitrary out-of-range inputs. Absolute data reads assume DBR $86. Other callers and the continuation of the splash controller are outside this review.
