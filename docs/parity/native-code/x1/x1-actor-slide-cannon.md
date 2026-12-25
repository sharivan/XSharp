# X1 — Slide Cannon patrol, rider contact and laser retirement

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The eight stage 7 type 2 owners use parameter one. The platform and gun advance separate regular $3F slots. Contact precedes each slide timer test. Only a shallow top overlap sets the rider bit and only a moving visit adds the change in the stored integer coordinates to the player. The platform suppresses underside damage with bit 7. The gun commits to its firing animation before requesting a slot, so exhaustion costs the shot while preserving patrol timing. The state handler runs before owner validation. On a successful launch the hostile $13 record has no owner check in the reviewed flight controller. It can retire on contact before moving or on a zero display result after moving, in addition to its 96-visit timeout.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Regular $3F direct page | +$01 | 1 | Even byte offset in the bank-$87 dispatch. The initializer sets two, slide sets four, flash six and gun firing eight. | `87:B216`, `82:827F`, `87:B318`, `87:B34E`, `87:B38C` |
| Regular $3F direct page | +$0B | 1 | Placement parameter. Nonzero sets facing bit 6 and initially selects positive motion. | `87:B291`, `87:B2DC` |
| Regular $3F direct page | +$0F | 1 | Bit 7 seen at the start of the firing visit returns the gun to waiting. | `87:B3B0`, `87:B3B2` |
| Regular $3F direct page | +$11 | 1 | Bit 6 controls shot direction independently of the signed patrol speed. | `87:B299`, `87:B400`, `87:B402` |
| Regular $3F direct page | +$16 | 1 | Regular descriptor selector copied into the hostile child. | `82:828D`, `87:B3F1` |
| Regular $3F direct page | +$1A | 2 | Signed 8.8 horizontal speed. Reversed only at the expiry of a pending wait. | `87:B2E6`, `87:B2EE`, `87:B310` |
| Regular $3F direct page | +$20 | 2 | Collision descriptor pointer, interpreted with DBR $86. | `87:B2D2`, `87:B2DA` |
| Regular $3F direct page | +$22 | 4 | Previous integer X and Y words captured by normal dispatch for displacement calculation. | `80:D54A`, `80:D54E`, `82:C714`, `82:C720` |
| Regular $3F direct page | +$27 | 1 | Starts at six. The low seven bits are the post-hit survival test. | `87:B29D`, `87:B23A`, `87:B23C` |
| Regular $3F direct page | +$2C | 1 | Reset to $80 on contact entry. Top overlap sets bit 0 by a word TSB. Sliding tests the low seven bits of the first byte only. | `87:B3CC`, `82:D82E`, `82:D849`, `87:B32A`, `87:B32C` |
| Regular $3F direct page | +$30 | 1 | Nonzero excludes incoming weapon scans. Constant for the platform and sampled from terrain for the gun. | `87:B227`, `87:B22E`, `87:B2AD` |
| Regular $3F direct page | +$33 | 1 | Visit countdown. Wait 90 initially, slide 69, flash 3, long platform dwell 82, short dwell 30, post-marker gun dwell 63. | `87:B2F4`, `87:B31C`, `87:B352`, `87:B39C`, `87:B3A3`, `87:B3B6` |
| Regular $3F direct page | +$34 | 1 | Pending reversal. Normal wait expiry clears it before sliding. If set at slide expiry, the controller takes an alternate 30-visit slide branch. | `87:B2C2`, `87:B314`, `87:B337`, `87:B3AD` |
| Regular $3F direct page | +$35 | 1 | Stop parity toggled at flash expiry. A new value of one selects the long stop. | `87:B2C4`, `87:B37E`, `87:B382` |
| Regular $3F direct page | +$36 | 2 | Low-WRAM address of the external type 2 owner. Checked after state execution and display on the ordinary path. | `87:B262`, `87:B264`, `87:B269` |
| Regular $3F direct page | +$38 | 1 | Role. Zero denotes gun and nonzero denotes platform. The owner emits one for the platform. | `87:B21B`, `87:B254`, `87:B386`, `87:B3CE` |
| Regular $3F direct page | +$39 | 2 | Rest and flash selector bytes respectively. Platform uses 0 and 4, gun uses 1 and 5. | `87:B2AF`, `87:B2B3`, `87:B2BC`, `87:B2C0` |
| Regular $3F direct page | +$3B | 1 | Saved attribute bits 1 through 3 used for restoration and projectile initialization. | `87:B28B`, `87:B24E`, `87:B3EA` |
| Hostile $13 direct page | +$0B | 1 | Animation selector three for this launch. | `87:B3F8`, `83:A676` |
| Hostile $13 direct page | +$0E | 1 | A zero display result after motion selects direct retirement. | `83:A69E`, `83:A6A0` |
| Hostile $13 direct page | +$16 | 1 | Inherited selector. Only $28 enables the additional destruction call on expiry or contact. | `87:B3F3`, `83:A6A5`, `83:A6A7` |
| Hostile $13 direct page | +$1A | 2 | Signed 8.8 speed, positive or negative two pixels per step. | `87:B40B`, `87:B41C` |
| Hostile $13 direct page | +$20 | 2 | Pointer to the centered collision descriptor at $86:D1C6. | `87:B436` |
| Hostile $13 direct page | +$28 | 1 | Cleared by launch and overwritten with one by initialization, normally bypassing the optional weapon scan. | `87:B3FD`, `83:A664`, `83:A684` |
| Hostile $13 direct page | +$39 | 1 | 96 flight visits. Only the first 95 are eligible for a movement step. | `83:A674`, `83:A67D` |
| Low WRAM | $0BAD | 2 | Player X in pixels. Side correction and rider translation use separate writes. | `82:D81A`, `82:C71A` |
| Low WRAM | $0BB0 | 2 | Player Y in pixels. Vertical correction precedes translation. | `82:D86C`, `82:C726` |
| Low WRAM | $0006 | 2 | Vertical overlap magnitude on successful intersection, equal to summed half heights minus absolute center distance plus one. | `84:9CF5`, `82:D7F3`, `82:D833`, `82:D85D` |
| Low WRAM | $0002 | 2 | Signed vertical overlap. A negative value selects the top-contact path when magnitude is below eight. | `84:9CFF`, `82:D826`, `82:D829` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F971` | `02 FB` | `80` | `80:FB02` | `80:D55A` | Regular-actor word $F8F3 + 2 * $3F. |
| `87:B279` | `83 B2` | `87` | `87:B283` | `87:B218` | Offset $00 initializes either role. |
| `87:B27B` | `FD B2` | `87` | `87:B2FD` | `87:B218` | Offset $02 waits and consumes reversal. |
| `87:B27D` | `1F B3` | `87` | `87:B31F` | `87:B218` | Offset $04 slides and carries the rider. |
| `87:B27F` | `5B B3` | `87` | `87:B35B` | `87:B218` | Offset $06 alternates the stop selectors. |
| `87:B281` | `B0 B3` | `87` | `87:B3B0` | `87:B218` | Offset $08 waits for the gun marker. Five words end immediately before initialization. |
| `80:F7B9` | `53 F8` | `80` | `80:F853` | `80:D4FD` | Hostile word $F793 + 2 * $13. |
| `83:A658` | `5C A6` | `83` | `83:A65C` | `83:A654` | Projectile state $00 initializes. |
| `83:A65A` | `7D A6` | `83` | `83:A67D` | `83:A654` | Projectile state $02 advances flight. Two words precede the initializer. |
| `80:FB03` | `16 B2 87` | encoded | `87:B216` | `80:FB02` | Shared actor entry. |
| `87:B284` | `7D 82 82` | encoded | `82:827D` | `87:B283` | Initialize regular slot fields and select the actor descriptor. |
| `87:B2FE` | `CA B3` | `87` | `87:B3CA` | `87:B2FD` | Wait-state contact refresh. |
| `87:B320` | `CA B3` | `87` | `87:B3CA` | `87:B31F` | Slide-state contact refresh before the timer test. |
| `87:B327` | `3E 82 82` | encoded | `82:823E` | `87:B326` | Horizontal fixed-point integration. |
| `87:B331` | `0E C7 82` | encoded | `82:C70E` | `87:B330` | Translate the rider by actual displacement. |
| `87:B35C` | `CA B3` | `87` | `87:B3CA` | `87:B35B` | Flash-state contact refresh. |
| `87:B395` | `D7 B3` | `87` | `87:B3D7` | `87:B394` | Request one projectile on the gun long stop. |
| `87:B3D3` | `D0 D7 82` | encoded | `82:D7D0` | `87:B3D2` | Platform solid-contact resolver. |
| `82:D7E0` | `0E 9C 84` | encoded | `84:9C0E` | `82:D7DF` | Player overlap result used for side versus vertical contact. |
| `87:B3D8` | `58 83 82` | encoded | `82:8358` | `87:B3D7` | Find an empty hostile slot. |
| `80:F854` | `52 A6 83` | encoded | `83:A652` | `80:F853` | Shared flight controller for hostile ID $13. |
| `83:A68D` | `03 9B 84` | encoded | `84:9B03` | `83:A68C` | Contact before displacement. |
| `83:A693` | `3E 82 82` | encoded | `82:823E` | `83:A692` | Move the shot. |
| `83:A69B` | `B4 80 82` | encoded | `82:80B4` | `83:A69A` | Display test before the direct retirement branch. |
| `83:A6B0` | `A3 83 82` | encoded | `82:83A3` | `83:A6AF` | Release the hostile slot. |
| `87:B2D0` | `BC D1` | `86` | `86:D1BC` | `87:B2CF` | Platform, half extents 33 and 9. Immediate pointer word stored in +$20. Absolute descriptor reads assume DBR $86. |
| `87:B2D8` | `C1 D1` | `86` | `86:D1C1` | `87:B2D7` | Gun, half extents 13 and 9. Immediate pointer word stored in +$20. Absolute descriptor reads assume DBR $86. |
| `87:B434` | `C6 D1` | `86` | `86:D1C6` | `87:B433` | Projectile, half extents 5 and 5. Immediate pointer word stored in +$20. Absolute descriptor reads assume DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary regular-actor pass over fifteen $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First record at $0E68.
80:D505  16   8   TCD               ; Set D to the current actor address.
80:D506  16   8   SEP #$30          ; Force A and both indexes to byte width before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip unoccupied slots.
80:D50C   8   8   JSR $D546         ; Use the entry that saves the old integer coordinates.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance one $40-byte record.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop at the exclusive end $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Capture both integer coordinates before motion and resolve the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the pre-step horizontal pixel word for rider displacement.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the corresponding vertical pixel word.
80:D550  16   8   SEP #$20          ; Restore byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the prior display bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double regular ID $3F to byte index $7E.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The word at $F8F3 + $7E resolves to the bank-$80 veneer.
```

### 80:FB02

Shared gun and platform veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB02   8   8   JSL $87B216       ; Pass the same direct page to bank $87.
80:FB06   8   8   RTS
```

### 87:B216

Run a role state before combat, presentation and owner validation.

```asm
; Source    M   X   Instruction       Interpretation
87:B216   8   8   LDX $01           ; Read a byte offset in the five-word state table.
87:B218   8   8   JSR ($B279,X)     ; Dispatch in bank $87. A firing request or rider move occurs before the owner check.
87:B21B   8   8   LDA $38
87:B21D   8   8   BNE $87:B230      ; The platform skips the center terrain probe.
87:B21F   8   8   JSL $8490A0       ; Sample terrain at the gun after the state handler.
87:B223   8   8   CMP #$00
87:B225   8   8   BNE $87:B22C      ; A nonzero sample excludes incoming shots.
87:B227   8   8   STZ $30           ; Zero reopens the scan for this update.
87:B229   8   8   JMP $B230         ; Continue to the common weapon test.
```

### 87:B22C

Apply the hit gate and branch on the surviving low seven HP bits.

```asm
; Source    M   X   Instruction       Interpretation
87:B22C   8   8   LDA #$01
87:B22E   8   8   STA $30           ; Set the shot exclusion byte on a blocked gun.
87:B230   8   8   LDA $27
87:B232   8   8   BEQ $87:B254      ; A zero status bypasses the weapon scan.
87:B234   8   8   JSL $849B43       ; The shared scan tests +$30 before walking weapon slots.
87:B238   8   8   BEQ $87:B24E      ; A zero result uses the saved attribute bits.
87:B23A   8   8   LDA $27
87:B23C   8   8   AND #$7F
87:B23E   8   8   BNE $87:B246      ; Surviving HP selects the masked attribute path.
87:B240   8   8   JSL $84A4AB       ; Run the destruction service.
87:B244   8   8   BRA $87:B270      ; Go directly to this record release. No sibling pointer is consulted.
```

### 87:B246

Surviving hit response.

```asm
; Source    M   X   Instruction       Interpretation
87:B246   8   8   LDA #$F1
87:B248   8   8   AND $11
87:B24A   8   8   STA $11           ; Clear attribute bits 1 through 3, retaining the facing bit.
87:B24C   8   8   BRA $87:B254      ; Join the role-specific contact test.
```

### 87:B24E

Present the actor before checking the external event link.

```asm
; Source    M   X   Instruction       Interpretation
87:B24E   8   8   LDA $3B
87:B250   8   8   ORA $11
87:B252   8   8   STA $11           ; OR the cached attribute bits back into the current flags.
87:B254   8   8   LDA $38
87:B256   8   8   BNE $87:B25C      ; A nonzero role skips the player damage service.
87:B258   8   8   JSL $849B03       ; Process gun contact independently of the center terrain gate.
87:B25C   8   8   JSL $8280B4       ; Run the camera-relative display service.
87:B260   8   8   REP #$10          ; Widen indexes only. The owner fields remain byte reads.
87:B262   8  16   LDX $36           ; Load the 16-bit owner slot address, distinct from the sibling.
87:B264   8  16   LDA $0000,X
87:B267   8  16   BEQ $87:B270      ; An unoccupied owner forces release.
87:B269   8  16   LDA $000A,X
87:B26C   8  16   CMP #$1E          ; Check the referenced type 2 ID against $1E.
87:B26E   8  16   BEQ $87:B276      ; Matching ID and nonzero occupancy suffice. No generation or location is compared.
```

### 87:B270

Release the current record on owner failure or destruction.

```asm
; Source    M   X   Instruction       Interpretation
87:B270   8  16   SEP #$10          ; Restore byte indexes. The destruction branch can already have byte indexes.
87:B272   8   8   JSL $828398       ; Clear the current direct-page record.
```

### 87:B276

Return after either owner outcome.

```asm
; Source    M   X   Instruction       Interpretation
87:B276   8  16   SEP #$10          ; Select byte indexes also on the matching-owner branch.
87:B278   8   8   RTL
```

### 87:B283

Initialize the common actor and the platform-specific selectors.

```asm
; Source    M   X   Instruction       Interpretation
87:B283   8   8   JSL $82827D       ; The common setup writes state offset two, so the next visit enters the wait.
87:B287   8   8   LDA $11
87:B289   8   8   AND #$0E
87:B28B   8   8   STA $3B           ; Save bits 1 through 3 from the initialized attributes.
87:B28D   8   8   STZ $29           ; Clear the two adjacent local bytes.
87:B28F   8   8   STZ $2A
87:B291   8   8   LDA $0B
87:B293   8   8   BEQ $87:B29B      ; A zero facing parameter bypasses the bit set.
87:B295   8   8   LDA #$40
87:B297   8   8   ORA $11
87:B299   8   8   STA $11           ; A nonzero parameter sets bit 6 for firing direction.
87:B29B   8   8   LDA #$06
87:B29D   8   8   STA $27           ; Set HP to six.
87:B29F   8   8   LDA #$02
87:B2A1   8   8   STA $26           ; Set contact damage to two. The role gate skips this service on the platform.
87:B2A3   8   8   LDA #$08
87:B2A5   8   8   STA $12           ; Set the display selector.
87:B2A7   8   8   LDA $38
87:B2A9   8   8   BEQ $87:B2B8      ; Role zero chooses the gun selectors.
87:B2AB   8   8   LDA #$01
87:B2AD   8   8   STA $30           ; Exclude the platform from incoming weapon checks.
87:B2AF   8   8   STZ $39           ; Idle selector zero for the platform.
87:B2B1   8   8   LDA #$04
87:B2B3   8   8   STA $3A           ; Flash selector four for the platform.
87:B2B5   8   8   JMP $B2C2         ; Join the shared clock initialization.
```

### 87:B2B8

Gun selectors and common role-dependent collision lookup.

```asm
; Source    M   X   Instruction       Interpretation
87:B2B8   8   8   LDA #$01
87:B2BA   8   8   STA $28           ; Set the gun control byte to one.
87:B2BC   8   8   STA $39           ; The gun rests on selector one.
87:B2BE   8   8   LDA #$05
87:B2C0   8   8   STA $3A           ; The gun flashes on selector five.
87:B2C2   8   8   STZ $34           ; Clear the pending reversal.
87:B2C4   8   8   STZ $35           ; Clear stop parity so the first completed flash selects the long stop.
87:B2C6   8   8   REP #$20
87:B2C8  16   8   LDA $38
87:B2CA  16   8   AND #$00FF
87:B2CD  16   8   BEQ $87:B2D7      ; Mask out the adjacent selector before testing the role.
87:B2CF  16   8   LDA #$D1BC
87:B2D2  16   8   STA $20           ; Use $86:D1BC for the platform under the normal $86 data bank.
87:B2D4  16   8   JMP $B2DC         ; Skip the gun box.
```

### 87:B2D7

Choose the gun box and initial horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
87:B2D7  16   8   LDA #$D1C1
87:B2DA  16   8   STA $20           ; Use $86:D1C1 for the gun.
87:B2DC  16   8   LDA $0B
87:B2DE  16   8   AND #$00FF
87:B2E1  16   8   BEQ $87:B2EB      ; Only the low parameter byte controls the sign.
87:B2E3  16   8   LDA #$0100
87:B2E6  16   8   STA $1A           ; Positive one pixel per moving step in signed 8.8.
87:B2E8  16   8   JMP $B2F0         ; Join the first wait setup.
```

### 87:B2EB

Set leftward motion if selected, then seed the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
87:B2EB  16   8   LDA #$FF00
87:B2EE  16   8   STA $1A           ; Negative one pixel per moving step.
87:B2F0  16   8   SEP #$20
87:B2F2   8   8   LDA #$5A
87:B2F4   8   8   STA $33           ; Set 90 remaining visits without consuming a wait tick here.
87:B2F6   8   8   LDA $39
87:B2F8   8   8   JSL $848F07       ; Start the role-specific rest selector.
87:B2FC   8   8   RTS
```

### 87:B2FD

State $02. Resolve contact before reducing the dwell timer.

```asm
; Source    M   X   Instruction       Interpretation
87:B2FD   8   8   JSR $B3CA         ; Refresh the contact byte even on the wait-expiry visit.
87:B300   8   8   DEC $33
87:B302   8   8   BNE $87:B31E      ; If the timer survives, leave the stored speed unchanged.
87:B304   8   8   LDA $34
87:B306   8   8   BEQ $87:B316      ; The first wait expires without reversing.
87:B308   8   8   REP #$20
87:B30A  16   8   LDA $1A
87:B30C  16   8   EOR #$FFFF
87:B30F  16   8   INC A
87:B310  16   8   STA $1A           ; Subsequent waits negate the 16-bit speed while leaving facing untouched.
87:B312  16   8   SEP #$20
87:B314   8   8   STZ $34           ; Consume the pending reversal.
87:B316   8   8   LDA #$04
87:B318   8   8   STA $01           ; Select sliding for the next actor visit.
87:B31A   8   8   LDA #$45
87:B31C   8   8   STA $33           ; Load 69. The final visit reaches zero before movement.
87:B31E   8   8   RTS
```

### 87:B31F

State $04. Test the old platform position, move, then apply actual displacement to a rider.

```asm
; Source    M   X   Instruction       Interpretation
87:B31F   8   8   JSR $B3CA         ; Resolve platform contact before motion and reset the gun contact marker.
87:B322   8   8   DEC $33
87:B324   8   8   BEQ $87:B337      ; Timer expiry skips movement and the rider translation service.
87:B326   8   8   JSL $82823E       ; Integrate horizontal speed on the other 68 visits.
87:B32A   8   8   LDA $2C
87:B32C   8   8   AND #$7F          ; Exclude bit 7 from the carry decision.
87:B32E   8   8   BEQ $87:B334      ; A zero low-seven-bit result skips rider translation.
87:B330   8   8   JSL $82C70E       ; Apply the post-step minus pre-step integer coordinate pair to the player.
87:B334   8   8   JMP $B35A         ; Return without processing a stop.
```

### 87:B337

Alternate expiry path guarded by the pending reversal byte.

```asm
; Source    M   X   Instruction       Interpretation
87:B337   8   8   LDA $34
87:B339   8   8   BEQ $87:B34C      ; Ordinary wait expiry cleared +$34, so normal sliding enters the flash path.
87:B33B   8   8   LDA #$04
87:B33D   8   8   STA $01           ; If +$34 is already nonzero, retain state $04 rather than entering the wait.
87:B33F   8   8   LDA #$1E
87:B341   8   8   STA $33           ; Reload 30 for that alternate slide path.
87:B343   8   8   LDA $39
87:B345   8   8   JSL $848F07       ; Restore the rest selector.
87:B349   8   8   JMP $B35A         ; Skip the flash initializer.
```

### 87:B34C

Start the three-visit flash from normal slide expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:B34C   8   8   LDA #$06
87:B34E   8   8   STA $01           ; Select state $06.
87:B350   8   8   LDA #$03
87:B352   8   8   STA $33           ; Load three.
87:B354   8   8   LDA $3A
87:B356   8   8   JSL $848F07       ; The first flash pose is requested on the stationary slide-expiry visit.
87:B35A   8   8   RTS
```

### 87:B35B

State $06. Resolve contact and alternate selectors.

```asm
; Source    M   X   Instruction       Interpretation
87:B35B   8   8   JSR $B3CA         ; Refresh contact on each flash visit.
87:B35E   8   8   DEC $33
87:B360   8   8   BEQ $87:B37A      ; Zero ends the flash and selects a stop.
87:B362   8   8   LDA $33
87:B364   8   8   AND #$01
87:B366   8   8   BNE $87:B371      ; Odd remaining count selects the flash pose.
87:B368   8   8   LDA $39
87:B36A   8   8   JSL $848F07       ; Even remaining count selects the resting pose.
87:B36E   8   8   JMP $B3AF         ; Return without changing stop parity.
```

### 87:B371

Odd flash visit.

```asm
; Source    M   X   Instruction       Interpretation
87:B371   8   8   LDA $3A
87:B373   8   8   JSL $848F07       ; Request the role-specific flash selector.
87:B377   8   8   JMP $B3AF         ; Return with one flash visit remaining.
```

### 87:B37A

Select the long or short stop. Commit gun firing before checking projectile availability.

```asm
; Source    M   X   Instruction       Interpretation
87:B37A   8   8   LDA #$02
87:B37C   8   8   STA $01           ; Preselect the normal waiting state.
87:B37E   8   8   LDA $35
87:B380   8   8   EOR #$01
87:B382   8   8   STA $35           ; Toggle the one-bit stop history.
87:B384   8   8   BEQ $87:B3A1      ; Even-numbered stops select the short wait for both roles.
87:B386   8   8   LDA $38
87:B388   8   8   BNE $87:B39A      ; On odd stops the platform waits directly.
87:B38A   8   8   LDA #$08
87:B38C   8   8   STA $01           ; The gun enters firing state $08.
87:B38E   8   8   LDA #$02
87:B390   8   8   JSL $848F07       ; Start selector two before the allocation request.
87:B394   8   8   JSR $B3D7         ; Request one shot. No retry or result test follows.
87:B397   8   8   JMP $B3AB         ; Both allocation outcomes mark the reversal pending.
```

### 87:B39A

Long platform stop.

```asm
; Source    M   X   Instruction       Interpretation
87:B39A   8   8   LDA #$52
87:B39C   8   8   STA $33           ; Set 82 visits.
87:B39E   8   8   JMP $B3A5         ; Join the common rest selector.
```

### 87:B3A1

Short stop and reversal latch.

```asm
; Source    M   X   Instruction       Interpretation
87:B3A1   8   8   LDA #$1E
87:B3A3   8   8   STA $33           ; Load 30 for both roles on an even stop.
87:B3A5   8   8   LDA $39
87:B3A7   8   8   JSL $848F07       ; Restart the resting selector for either ordinary dwell.
87:B3AB   8   8   LDA #$01
87:B3AD   8   8   STA $34           ; Defer direction reversal until wait expiry, including after the gun firing animation.
87:B3AF   8   8   RTS
```

### 87:B3B0

State $08. Test the existing marker before advancing the gun animation.

```asm
; Source    M   X   Instruction       Interpretation
87:B3B0   8   8   LDA $0F
87:B3B2   8   8   BPL $87:B3C5      ; A clear sign bit takes the advance path.
87:B3B4   8   8   LDA #$3F
87:B3B6   8   8   STA $33           ; The terminal marker starts 63 remaining wait visits.
87:B3B8   8   8   LDA #$02
87:B3BA   8   8   STA $01           ; Return to state $02 without decrementing the new timer.
87:B3BC   8   8   LDA #$01
87:B3BE   8   8   JSL $848F07       ; Restore the gun rest selector.
87:B3C2   8   8   JMP $B3C9         ; Skip animation advance on the transition visit.
```

### 87:B3C5

Advance the gun while firing.

```asm
; Source    M   X   Instruction       Interpretation
87:B3C5   8   8   JSL $848EEA       ; A newly set marker will be read on the next actor visit.
87:B3C9   8   8   RTS
```

### 87:B3CA

Shared solid-contact gate for wait, slide and flash.

```asm
; Source    M   X   Instruction       Interpretation
87:B3CA   8   8   LDA #$80
87:B3CC   8   8   STA $2C           ; Write exactly $80. This clears all stale rider bits and suppresses the underside damage branch.
87:B3CE   8   8   LDA $38
87:B3D0   8   8   BEQ $87:B3D6      ; The gun returns with only bit 7 set.
87:B3D2   8   8   JSL $82D7D0       ; Only the platform calls the solid resolver.
87:B3D6   8   8   RTS
```

### 82:D7D0

Platform occupancy test. Preserve the byte-mode caller status.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10          ; Use a 16-bit player slot address.
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; Skip contact when the low seven player HP bits are zero.
82:D7DC   8  16   LDX #$0BA8
82:D7DF   8  16   JSL $849C0E       ; Intersect the platform box and the player box. The shared helper returns overlap words and carry.
82:D7E3   8  16   BCS $82:D7E7      ; Carry set selects resolution.
82:D7E5   8  16   PLP               ; Restore byte indexes on the no-contact path.
```

### 82:D7E6

No solid contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; Leave the original $80 marker unchanged.
```

### 82:D7E7

Handle side contact when the vertical overlap word is at least eight.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA
82:D7F0  16  16   STA $0008         ; Save the player horizontal change in scratch.
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; Vertical overlap below eight selects vertical resolution.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Cap horizontal overlap at seven before the subtraction.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A             ; Use the capped overlap minus one as the side correction.
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816      ; The signed horizontal overlap selects correction direction.
82:D80F  16  16   LDX #$0001
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Adjust the player X word immediately.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4         ; Set the side flag in the player contact word.
82:D821  16  16   BRA $82:D873      ; Return without setting the rider bit.
```

### 82:D823

Resolve shallow vertical overlap on top of the platform.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; A nonnegative signed Y overlap selects the underside.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit 0 in the platform contact word, retaining bit 7. This is the carry condition used by the slide.
82:D830  16  16   LDX #$0004        ; Choose player contact bit 2.
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E      ; Cap the overlap word at three.
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A             ; Negating the decremented result gives 1 minus the capped overlap.
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; Join the vertical correction.
```

### 82:D845

Resolve the underside and commit vertical correction.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C
82:D849   8  16   BMI $82:D85B      ; The Slide Cannon platform entered with bit 7 set, bypassing the conditional damage service.
82:D84B   8  16   LDA $0BD3
82:D84E   8  16   BIT #$04
82:D850   8  16   BEQ $82:D85B      ; For other callers, a clear tested bit also bypasses damage.
82:D852   8  16   LDA #$7F
82:D854   8  16   STA $0BCE         ; Set the damage argument for the unmasked path.
82:D857   8  16   JSL $849F2A       ; Conditional service outside the ordinary platform path.
82:D85B   8  16   REP #$20
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868      ; Limit downward correction to three.
82:D865  16  16   LDA #$0003
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Write the corrected player Y.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Set the selected vertical contact flag.
82:D873  16  16   PLP               ; Restore the caller status.
```

### 82:D874

Return to the platform helper.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Resume the actor with byte widths.
```

### 82:C70E

Translate the player by the platform displacement after motion.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Subtract the integer X snapshot saved by the normal dispatch.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; Add the difference to player X, preserving any preceding collision correction.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; Compute the Y difference independently.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Apply that difference to player Y. The routine never reads the stored speed.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Recover caller status.
```

### 82:C72C

Return to the slide state.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; Resume after the only rider translation call in these states.
```

### 87:B3D7

Request a hostile projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
87:B3D7   8   8   JSL $828358       ; Allocator returns byte A and a word X address on success.
```

### 87:B3DB

Initialize the hostile record and branch on fixed facing.

```asm
; Source    M   X   Instruction       Interpretation
87:B3DB   8  16   BNE $87:B440      ; Failure jumps directly to width restoration without publishing or issuing a command.
87:B3DD   8  16   INC $0000,X       ; Increment occupancy on the selected zero header.
87:B3E0   8  16   LDA #$13
87:B3E2   8  16   STA $000A,X       ; Assign hostile ID $13.
87:B3E5   8  16   LDA $18
87:B3E7   8  16   STA $0018,X       ; Copy the gun presentation byte.
87:B3EA   8  16   LDA $3B
87:B3EC   8  16   ORA $11
87:B3EE   8  16   STA $0011,X       ; Copy attributes ORed with the cached bits.
87:B3F1   8  16   LDA $16
87:B3F3   8  16   STA $0016,X       ; Inherit the gun selector used by the later projectile cleanup test.
87:B3F6   8  16   LDA #$03
87:B3F8   8  16   STA $000B,X       ; Choose projectile animation selector three.
87:B3FB   8  16   LDA #$00
87:B3FD   8  16   STA $0028,X       ; Clear the initial scan control byte. Projectile initialization writes one before normal motion.
87:B400   8  16   LDA $11
87:B402   8  16   AND #$40
87:B404   8  16   BEQ $87:B417      ; Bit 6 clear selects left. Stored patrol velocity is not consulted.
87:B406   8  16   REP #$20
87:B408  16  16   LDA #$0200
87:B40B  16  16   STA $001A,X       ; Write positive two pixels per visit in signed 8.8.
87:B40E  16  16   LDA #$0017
87:B411  16  16   STA $0000         ; Prepare positive 23 pixels of muzzle displacement.
87:B414  16  16   JMP $B425         ; Join common placement.
```

### 87:B417

Left-facing launch.

```asm
; Source    M   X   Instruction       Interpretation
87:B417   8  16   REP #$20
87:B419  16  16   LDA #$FE00
87:B41C  16  16   STA $001A,X       ; Write negative two pixels per visit.
87:B41F  16  16   LDA #$FFE9
87:B422  16  16   STA $0000         ; Prepare negative 23 pixels of muzzle displacement.
```

### 87:B425

Write projectile integer coordinates and collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
87:B425  16  16   LDA $05
87:B427  16  16   CLC
87:B428  16  16   ADC $0000
87:B42B  16  16   STA $0005,X       ; Write gun X plus the signed muzzle displacement.
87:B42E  16  16   LDA $08
87:B430  16  16   STA $0008,X       ; Copy gun Y without vertical displacement.
87:B433  16  16   LDA #$D1C6
87:B436  16  16   STA $0020,X       ; Set the collision descriptor to $86:D1C6 under the normal data bank.
87:B439  16  16   LDA #$0033
87:B43C  16  16   JSL $8088A2       ; Issue the launch command only after a successful allocation.
```

### 87:B440

Join success and failure exits.

```asm
; Source    M   X   Instruction       Interpretation
87:B440  16  16   SEP #$30          ; Restore both widths to eight bits. Allocation failure arrives with byte A and wide indexes.
87:B442   8   8   RTS
```

### 82:8358

Check eight $40-byte hostile slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X       ; Read the first word, covering occupancy and primary state.
82:8360  16  16   BEQ $82:833B      ; A zero header qualifies for allocation.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step by 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop at exclusive end $1628.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Return Z clear on exhaustion.
82:8371   8  16   RTL
```

### 82:833B

Success preserves the 16-bit slot index.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z for the caller.
82:833D   8  16   RTL
```

### 80:D4A3

Ordinary hostile projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Use the same base address as the allocator.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Set both widths to eight bits.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip zero occupancy.
80:D4AF   8   8   JSR $D4E9         ; Save the pre-step coordinates and dispatch this projectile.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Repeat below $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Hostile projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot integer Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the previous display bit.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double ID $13 to offset $26.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Select the word at $F793 + $26 = $F7B9.
```

### 80:F853

Hostile ID $13 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F853   8   8   JSL $83A652       ; Execute the shared projectile controller.
80:F857   8   8   RTS
```

### 83:A652

Two-state projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:A652   8   8   LDX $01           ; Read the byte offset from the hostile record.
83:A654   8   8   JSR ($A658,X)     ; Select initialization or flight via a bank-$83 word.
83:A657   8   8   RTL
```

### 83:A65C

Initialize without a horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
83:A65C   8   8   LDA #$02
83:A65E   8   8   STA $01           ; Select flight for the next visit.
83:A660   8   8   STA $27           ; Set projectile HP/status to two.
83:A662   8   8   LDA #$01
83:A664   8   8   STA $28           ; Set the control byte to one, bypassing the optional shot scan during ordinary flight.
83:A666   8   8   LDA #$02
83:A668   8   8   STA $26           ; Set contact damage to two.
83:A66A   8   8   LDA #$02
83:A66C   8   8   STA $12           ; Set display selector two.
83:A66E   8   8   JSL $8280B4       ; Run the display service once at the initial coordinates.
83:A672   8   8   LDA #$60
83:A674   8   8   STA $39           ; Start a 96-visit timer.
83:A676   8   8   LDA $0B
83:A678   8   8   JSL $848F07       ; Use the constructor-supplied animation selector.
83:A67C   8   8   RTS
```

### 83:A67D

Predecrement projectile lifetime.

```asm
; Source    M   X   Instruction       Interpretation
83:A67D   8   8   DEC $39
83:A67F   8   8   BNE $83:A684      ; Only surviving visits examine contact and move.
83:A681   8   8   JMP $A6A5         ; The 96th flight visit reaches the conditional destruction path before movement.
```

### 83:A684

Flight can end before the lifetime limit.

```asm
; Source    M   X   Instruction       Interpretation
83:A684   8   8   LDA $28
83:A686   8   8   BNE $83:A68C      ; Nonzero control skips incoming-weapon processing.
83:A688   8   8   JSL $849B43       ; Optional scan for a cleared control byte.
83:A68C   8   8   JSL $849B03       ; Run player contact before horizontal integration.
83:A690   8   8   BNE $83:A6A5      ; A nonzero contact result also selects conditional destruction before movement.
83:A692   8   8   JSL $82823E       ; Move by the signed horizontal speed.
83:A696   8   8   JSL $848EEA       ; Advance animation.
83:A69A   8   8   JSL $8280B4       ; Run the camera-relative display service after movement.
83:A69E   8   8   LDA $0E
83:A6A0   8   8   BNE $83:A6B3      ; A nonzero display byte retains the projectile.
83:A6A2   8   8   JMP $A6AF         ; A zero display byte releases directly without the selector comparison.
```

### 83:A6A5

Conditional destruction and final release.

```asm
; Source    M   X   Instruction       Interpretation
83:A6A5   8   8   LDA $16
83:A6A7   8   8   CMP #$28          ; Compare the inherited selector to $28.
83:A6A9   8   8   BNE $83:A6AF      ; Other values skip the destruction service. The regular $3F lookup gives $69 under DBR $86.
83:A6AB   8   8   JSL $84A4AB       ; Call destruction only for the matching shared variant.
83:A6AF   8   8   JSL $8283A3       ; Release this projectile, clearing its own record.
83:A6B3   8   8   RTS
```

### 82:827D

Regular initialization selects the inherited actor descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set the next state offset to two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Seed the common control byte before any role override.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX               ; Regular ID $3F produces ($3F - 1) * 2 = $7C.
82:828A   8   8   LDA $A5E4,X       ; Read $86:A660 under DBR $86. The selector byte is $69.
82:828D   8   8   STA $16           ; Save that selector, later copied to the projectile.
82:828F   8   8   LDA $A5E5,X       ; The neighboring byte selects a shared cache entry.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Write the first presentation byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Write the initial attributes before the facing override.
82:829F   8   8   STZ $30           ; Initially enable the incoming scan.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear three successive motion words before selecting the patrol speed.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:9CE5

Vertical overlap result from the common box tester. D has been temporarily set to zero. The sign comes from the platform center minus the player center, including box offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9CE5  16  16   BPL $84:9CED      ; A nonnegative difference bypasses negation.
84:9CE7  16  16   DEC $10           ; Record a negative difference for the orientation test.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Store the absolute center distance.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Subtract it from the sum of half heights, preserving carry for acceptance.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; The magnitude used for platform resolution includes one extra pixel.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; A negative original difference keeps positive overlap. Otherwise negate the overlap for the top-contact path.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Store the signed vertical overlap in scratch.
84:9D01  16  16   SEP #$20          ; Return with byte A and wide indexes.
84:9D03   8  16   PLD               ; Restore the platform direct page.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X1-SlideCannon.md`
- `docs/enemies/native/review/X1-SlideCannonBase.md`
- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Tests/X1SlideCannonReviewTests.cs`
- `XSharp.Tests/X1SlideCannonBaseReviewTests.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SlideCannon.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SlideCannonBase.cs`
- `XSharp.Enemies.X1/Enemies/Functional/X1SlideCannonControl.cs`

## Open questions

- The reviewed C# gun starts a platform from a standalone placement. The coverage report leaves the native type 2 owner route open. Admission under pool pressure and late invalidation timing have not been observed in play.
- The C# platform uses solid-sprite physics with the actual displacement. Native overlap magnitude below eight, the signed side choice, the top correction and rider carry are separate checks. Equivalence at those boundaries needs a runtime comparison.
- The alternate slide-expiry branch with +$34 already set retains state four and reloads 30. Ordinary reviewed state transitions clear that byte before sliding. Its reachability from external writes is unknown.
- The native projectile collision descriptor has half extents 5 by 5. EnemyShot.Configure obtains its box from the source projectile frame. Existing Slide Cannon documentation reports a 16 by 8 host box. This review did not measure live collision or visual behavior.
- The descriptor bank assumes normal X1 DBR $86. The local ROM and control flow were checked statically. No other revision or runtime behavior was verified.
