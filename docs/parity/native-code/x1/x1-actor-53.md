# X1 — Snow Shooter aim limits and deferred projectile dispatch

X1 USA 1.0, revision byte $00, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The type 3 table routes ID $53 to $87:DE93 and BaseEngine binds it to SnowShooter. The stage 8 pointer at $85:82D2 selects $85:9A16. In decimal (stage, event index, ID, subtype, X, Y) order the five records are (8,76,83,0,6608,555), (8,77,83,0,6750,573), (8,78,83,0,6859,520), (8,81,83,0,7085,429) and (8,86,83,0,7308,348). All five have match zero and their flag values in this order are 4, 4, 0, 4 and 4. They begin at $85:9C6B, $85:9C73, $85:9C7B, $85:9C92 and $85:9CB8. The ROM stream, native event array and authored object placements agree. The integer angle test has different limits above and below the shooter. The body can allocate an independent shot before taking lethal damage on the same dispatch. The ordinary projectile pass precedes the body pass, so allocation, projectile initialization and first motion are three distinct steps. For a target on the facing side at nonzero horizontal distance H and vertical distance V, with both at most 8191, the right-facing test accepts 7V < 8H above and 8V <= 7H below. Left-facing swaps those limits. For H = 56, right-facing accepts 63 pixels above but rejects 64, and accepts 49 below but rejects 50. Exact overlap gives angle zero and fails both cones.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Snow Shooter record at $0E68 + $40 * slot | +$01 | 1 | Even phase offset 0, 2 or 4. Shared initialization sets phase two. Windup sets four. A release attempt reverts to two before allocation. | `87:DE93`, `87:DEFF`, `87:DF47`, `87:DFB6` |
| Snow Shooter record at $0E68 + $40 * slot | +$05 | 2 | Integer body X used for facing, target sampling and shot publication. | `87:9EDA`, `84:A07F`, `87:E018` |
| Snow Shooter record at $0E68 + $40 * slot | +$08 | 2 | Integer placement Y. Draw submission uses Y+32 temporarily. Fatal effects use Y+32 and bypass restoration. The shot copies Y+16. | `87:DEB0`, `87:DEDA`, `87:DEEA`, `87:E021`, `87:E024` |
| Snow Shooter record at $0E68 + $40 * slot | +$0A | 1 | Type 3 ID $53. The placement subtype is zero on every recorded row and the body does not branch on it. | `80:D556`, `80:D55A` |
| Snow Shooter record at $0E68 + $40 * slot | +$0C | 2 | Optional link to an activation byte in bank $7E. The body uses the linked removal entry after a fatal hit or camera exit. | `87:DEF4` |
| Snow Shooter record at $0E68 + $40 * slot | +$0E | 1 | Visibility state. The next dispatch clears bit 7, retaining bit 0 for the shared weapon and player gates before the next submission. | `80:D554`, `87:DE9C`, `87:DECE`, `87:DEDE` |
| Snow Shooter record at $0E68 + $40 * slot | +$11 | 1 | Flags. Bit 6 selects right facing. Bits 1 through 3 are cleared on a reported nonfatal hit and restored on a miss. | `87:9EE4`, `87:9EEF`, `87:DEC4`, `87:DECC`, `87:DF5E`, `87:DFF3` |
| Snow Shooter record at $0E68 + $40 * slot | +$12 | 1 | Queue selector four for the body. | `87:DF1B` |
| Snow Shooter record at $0E68 + $40 * slot | +$1A | 2 | Horizontal signed 8.8 speed retained from the accepted angle until publication. This does not move the body. | `87:DF99`, `87:E02A` |
| Snow Shooter record at $0E68 + $40 * slot | +$1C | 2 | Upward signed 8.8 speed retained from the same pair and copied to the child. | `87:DFA4`, `87:E02F` |
| Snow Shooter record at $0E68 + $40 * slot | +$20 | 2 | Descriptor word $D42F. In DBR $86 its first four bytes give signed center (0,32) and radii (7,17). | `87:DF1F`, `87:DF22`, `87:DECE` |
| Snow Shooter record at $0E68 + $40 * slot | +$26 | 1 | Body contact damage three. | `87:DF17` |
| Snow Shooter record at $0E68 + $40 * slot | +$27 | 1 | Starts at eight HP. The post-attack test uses bits 0 through 6. | `87:DF0F`, `87:DE98`, `87:DEA2`, `87:DEA4` |
| Snow Shooter record at $0E68 + $40 * slot | +$28 | 1 | Resistance row one, replacing the value supplied by common actor initialization. | `87:DF13` |
| Snow Shooter record at $0E68 + $40 * slot | +$33 | 1 | Byte countdown. Initially 20, 48 on windup, 90 after an attempt or rejected angle. The only sampling point is the call beginning at 20. | `87:DF28`, `87:DF31`, `87:DF3B`, `87:DF56`, `87:DF4B`, `87:DFAD`, `87:DFBA` |
| Snow Shooter record at $0E68 + $40 * slot | +$34 | 1 | Saved attribute mask. Used for recovery and for a child created while the current flags were modified. | `87:DF07`, `87:DEC8`, `87:DFE2` |
| Snow Shooter record at $0E68 + $40 * slot | +$35 | 1 | Direction code sampled before the windup. It is compared to the current facing interval and multiplied by four for the two-word velocity record. | `87:DF5C`, `87:DF7B`, `87:DF89`, `87:DF8B` |
| Projectile record at $1428 + $40 * slot | +$00 | 1 | Activity byte incremented on success. The allocator tests both +$00 and +$01 as a word. | `87:DFCF`, `87:DFD5` |
| Projectile record at $1428 + $40 * slot | +$01 | 1 | Initially zero from the occupancy check. Phase zero initializes the live shot and sets phase two. | `87:8968`, `87:8974` |
| Projectile record at $1428 + $40 * slot | +$05 | 2 | Integer X copied from the shooter. +$04 remains the recycled projectile's fractional byte. | `87:E01E`, `80:D4EB`, `87:89AA` |
| Projectile record at $1428 + $40 * slot | +$08 | 2 | Stored integer Y = body Y + 16. At initialization the combat center is back at the original body Y. +$07 is retained. | `87:E027`, `80:D4EF`, `87:8989` |
| Projectile record at $1428 + $40 * slot | +$0A | 1 | Enemy projectile ID $23, resolved by the separate projectile pass. | `87:DFDA`, `80:D4F9` |
| Projectile record at $1428 + $40 * slot | +$0B | 1 | Program selector two set by the parent. No owner pointer is established. | `87:DFF0`, `87:8991` |
| Projectile record at $1428 + $40 * slot | +$0E | 1 | Visibility result. A zero initialization result is retained until the active update can move and retest. The next pass strips only bit 7. | `80:D4F7`, `87:898D`, `87:89A6`, `87:89B2`, `87:89B6`, `82:83A9` |
| Projectile record at $1428 + $40 * slot | +$11 | 1 | Copy of the actor flags ORed with its saved attribute bits, including the stored facing sign. | `87:DFE2`, `87:DFE4`, `87:DFE6` |
| Projectile record at $1428 + $40 * slot | +$1A | 2 | Horizontal velocity added by the movement helper. | `87:E02C`, `87:89AA` |
| Projectile record at $1428 + $40 * slot | +$1C | 2 | Upward velocity subtracted by the same helper. | `87:E031`, `87:89AA` |
| Projectile record at $1428 + $40 * slot | +$20 | 2 | Descriptor $86:C3A2 has center (0,-16) and radii (5,5). | `87:8986`, `87:8989`, `87:89A6` |
| Projectile record at $1428 + $40 * slot | +$26 | 1 | Contact damage two. | `87:897A` |
| Projectile record at $1428 + $40 * slot | +$27 | 1 | Projectile HP initialized to two. No incoming weapon pass occurs in these two projectile handlers. | `87:8976` |
| Projectile record at $1428 + $40 * slot | +$38 | 1 | Lifetime initialized to $40. The 64th active decrement removes it before contact and motion if it has survived visibility checks. | `87:8999`, `87:89A2`, `87:89A4` |
| Low WRAM | $0BAD | 2 | Unsigned integer player X for facing. The angle helper separately treats the wrapped difference as a signed word. | `87:9ED6`, `84:A089`, `84:A0A6` |
| Low WRAM | $0BB0 | 2 | Integer player Y. The aim routine subtracts this from body Y so upward is positive. | `84:A08F`, `84:A0BB` |
| Low WRAM | $0000 | 4 | Two word scratch slots. After aiming, the body reuses their low bytes for lower and upper limits. During publication they hold signed Y subtractand -16 and X addend zero. | `87:DF66`, `87:DF6B`, `87:DF73`, `87:DF78`, `87:DFFE`, `87:E004`, `87:E00F`, `87:E015` |
| Low WRAM | $0008 | 2 | Horizontal magnitude at first. After sorting, the minor magnitude is scaled by eight modulo 65536. | `84:A0A8`, `84:A0B0`, `84:A0D9`, `84:A0E6` |
| Low WRAM | $000A | 2 | Vertical magnitude at first, then the major component and its accumulated odd multiples. | `84:A0BD`, `84:A0C5`, `84:A0D6`, `84:A0FA` |
| ROM bank $86 | $BB5A | 64 | Octant rows of eight bytes. Horizontal sign adds 32, vertical sign adds 16 and horizontal-major adds eight. Each row uses offsets zero through four, making 60 the maximum accessed index. | `84:A0B4`, `84:A0C9`, `84:A0DD`, `84:A0FC`, `84:A103` |
| ROM bank $86 | $EE37 | 128 | Thirty-two four-byte pairs of signed 8.8 components. The admitted angles are 4 through 11 and 20 through 27. Their negative doubled values already contain $F000, so X1SnowShooterData's short shift matches the extra native OR operation for all admitted pairs. | `87:DF8B`, `87:DF90`, `87:DF96`, `87:DF9B`, `87:DFA1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary projectile pool pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Later ordinary enemy pool pass. |
| `80:F999` | `66 FB` | `80` | `80:FB66` | `80:D55A` | The program-bank actor table at $80:F8F3 plus twice $53 reaches the body wrapper. |
| `80:FB67` | `93 DE 87` | encoded | `87:DE93` | `80:FB66` | The JSL at $80:FB66 calls the shooter with the current actor direct page. |
| `87:DEF9` | `FF DE` | `87` | `87:DEFF` | `87:DE95` | Offset zero initializes the actor. |
| `87:DEFB` | `31 DF` | `87` | `87:DF31` | `87:DE95` | Offset two handles the idle delay and samples aim. |
| `87:DEFD` | `B0 DF` | `87` | `87:DFB0` | `87:DE95` | Offset four handles the windup and allocation attempt. |
| `87:DE9D` | `43 9B 84` | encoded | `84:9B43` | `87:DE9C` | Test incoming attacks after the body state runs. |
| `87:DEB5` | `AB A4 84` | encoded | `84:A4AB` | `87:DEB4` | Shared impact effect at the displaced integer Y. |
| `87:DEBB` | `7F A3 84` | encoded | `84:A37F` | `87:DEBA` | Attempt an item drop before release. |
| `87:DECF` | `03 9B 84` | encoded | `84:9B03` | `87:DECE` | Contact check before submission offset. |
| `87:DEDF` | `B4 80 82` | encoded | `82:80B4` | `87:DEDE` | Submission using the temporary Y coordinate. |
| `87:DEEF` | `6E 80 82` | encoded | `82:806E` | `87:DEEE` | Retirement check after restoring Y. |
| `87:DEF5` | `87 83 82` | encoded | `82:8387` | `87:DEF4` | Linked placement release for the body. |
| `87:DF00` | `7D 82 82` | encoded | `82:827D` | `87:DEFF` | Common actor initialization. |
| `87:DF0A` | `D4 9E 87` | encoded | `87:9ED4` | `87:DF09` | Initial facing before the first aim sample. |
| `87:DF38` | `D4 9E 87` | encoded | `87:9ED4` | `87:DF37` | Update facing only during the earlier part of the retry interval. |
| `87:DF59` | `7C A0 84` | encoded | `84:A07C` | `87:DF58` | Actor and player integer positions feed the direction selector. |
| `87:DF20` | `2F D4` | `86` | `86:D42F` | `87:DF1F` | Immediate descriptor address written at +$20. The collision code uses DBR $86. |
| `87:DFBD` | `CD DF` | `87` | `87:DFCD` | `87:DFBC` | Attempt only one child after resetting the parent timer. |
| `87:DFD0` | `58 83 82` | encoded | `82:8358` | `87:DFCF` | First-free projectile allocator. X16 identifies the record when Z is set. |
| `80:F7D9` | `A3 F8` | `80` | `80:F8A3` | `80:D4FD` | The projectile table at $80:F793 plus twice $23 selects a separate bridge. |
| `80:F8A4` | `68 89 87` | encoded | `87:8968` | `80:F8A3` | Projectile bridge calls the two-state shot controller. |
| `87:896E` | `72 89` | `87` | `87:8972` | `87:896A` | Phase zero initializes the projectile. |
| `87:8970` | `A2 89` | `87` | `87:89A2` | `87:896A` | Phase two runs the active projectile. |
| `87:8987` | `A2 C3` | `86` | `86:C3A2` | `87:8986` | Immediate projectile descriptor address in DBR $86. |
| `87:89A7` | `03 9B 84` | encoded | `84:9B03` | `87:89A6` | Contact using the previous position and retained visibility. |
| `87:89AB` | `0A 82 82` | encoded | `82:820A` | `87:89AA` | Apply the stored signed velocity pair. |
| `87:89B3` | `B4 80 82` | encoded | `82:80B4` | `87:89B2` | Re-evaluate visibility after moving. |
| `87:89BB` | `A3 83 82` | encoded | `82:83A3` | `87:89BA` | Release the projectile without following a parent link. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Select the enemy projectile pass before the regular enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Read the shared projectile pass selector.
80:D250   8   8   BEQ $80:D257      ; Zero visits occupied projectile slots normally.
80:D252   8   8   JSR $D4C0         ; Otherwise call the restricted pass.
80:D255   8   8   BRA $80:D25A      ; Both paths rejoin at $80:D25A.
```

### 80:D257

Ordinary projectile traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Visit $1428 through $15E8 in $40-byte increments. This finishes before the shooter can publish a new projectile.
```

### 80:D267

Later in the same dispatcher, select the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Read the enemy pass selector after the intervening object pass.
80:D26A   8   8   BEQ $80:D271      ; Zero selects normal actor processing.
80:D26C   8   8   JSR $D51D         ; Nonzero uses a restricted pass.
80:D26F   8   8   BRA $80:D274      ; Rejoin at $80:D274.
```

### 80:D271

Normal type 3 traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Visit 15 slots at $0E68 through $11E8, stride $40. The loop sets D to the active actor and M8/X8 before the type dispatch.
```

### 80:D546

Ordinary actor dispatch. The alternate entry at $80:D550 omits the position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Copy integer X to previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Copy integer Y to previous Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear only bit 7 of the prior submission byte. Visible $81 becomes $01.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the unsigned byte ID. $53 becomes $A6.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank word at $80:F8F3 + $A6 points at the Snow Shooter bridge.
```

### 80:FB66

Type 3 actor $53 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB66   8   8   JSL $87DE93       ; Call the controller with D at the actor record and M8/X8.
80:FB6A   8   8   RTS               ; Return to the actor loop. RTS does not depend on the index width left by a retirement.
```

### 87:DE93

Run the body state first, then test weapons. A lethal result takes an immediate effect and release path.

```asm
; Source    M   X   Instruction       Interpretation
87:DE93   8   8   LDX $01           ; Use phase as an even byte offset in a three-word table.
87:DE95   8   8   JSR ($DEF9,X)     ; Run exactly one local phase handler. This can publish a shot before damage is considered.
87:DE98   8   8   LDA $27
87:DE9A   8   8   BEQ $87:DED2      ; A zero raw health byte skips both attack and player contact processing.
87:DE9C   8   8   JSL $849B43       ; The attack helper strips the high HP bit and checks +$30 and the previous +$0E. Its ordinary returns restore byte widths.
87:DEA0   8   8   BEQ $87:DEC8      ; A zero hit result restores the saved attribute bits.
87:DEA2   8   8   LDA $27
87:DEA4   8   8   AND #$7F          ; Check remaining health in the low seven bits.
87:DEA6   8   8   BNE $87:DEC0      ; A nonfatal reported hit branches to the temporary attribute clear.
87:DEA8   8   8   REP #$20
87:DEAA  16   8   LDA $08
87:DEAC  16   8   CLC
87:DEAD  16   8   ADC #$0020
87:DEB0  16   8   STA $08           ; Move integer Y down 32 pixels for the common destruction and drop calls.
87:DEB2  16   8   SEP #$20
87:DEB4   8   8   JSL $84A4AB       ; Request the shared impact effect.
87:DEB8   8   8   LDA #$01
87:DEBA   8   8   JSL $84A37F       ; Use drop row one at the displaced Y.
87:DEBE   8   8   BRA $87:DEF4      ; Jump straight to body release. The normal Y restoration is bypassed.
```

### 87:DEC0

Nonfatal hit.

```asm
; Source    M   X   Instruction       Interpretation
87:DEC0   8   8   LDA #$F1
87:DEC2   8   8   AND $11
87:DEC4   8   8   STA $11           ; Clear attribute bits 1 through 3 while preserving facing.
87:DEC6   8   8   BRA $87:DECE      ; Proceed to contact without the no-hit restoration.
```

### 87:DEC8

Restore attributes, test contact and check two different camera rectangles.

```asm
; Source    M   X   Instruction       Interpretation
87:DEC8   8   8   LDA $34
87:DECA   8   8   ORA $11
87:DECC   8   8   STA $11           ; OR back the bits saved on initialization.
87:DECE   8   8   JSL $849B03       ; Test player contact before changing Y or refreshing visibility.
87:DED2   8   8   REP #$20
87:DED4  16   8   LDA $08
87:DED6  16   8   CLC
87:DED7  16   8   ADC #$0020
87:DEDA  16   8   STA $08           ; Temporarily substitute Y+32 as the integer body origin.
87:DEDC  16   8   SEP #$20
87:DEDE   8   8   JSL $8280B4       ; Submit using margins of 32 horizontally and 16 vertically. This writes the new +$0E.
87:DEE2   8   8   REP #$20
87:DEE4  16   8   LDA $08
87:DEE6  16   8   SEC
87:DEE7  16   8   SBC #$0020
87:DEEA  16   8   STA $08           ; Restore the original integer Y by subtracting 32.
87:DEEC  16   8   SEP #$20
87:DEEE   8   8   JSL $82806E       ; Check the larger retirement rectangle using stored X and Y and 64-pixel margins.
87:DEF2   8   8   BCC $87:DEF8      ; Carry clear keeps the slot.
87:DEF4   8   8   JSL $828387       ; Release on either fatal damage or camera exit. $82:8387 clears the optional linked placement byte in $7E before freeing the local slot.
```

### 87:DEF8

Return through the type 3 bridge.

```asm
; Source    M   X   Instruction       Interpretation
87:DEF8   8   8   RTL               ; Width-independent RTL. The ordinary retained path uses X8, while the release helper can leave X16.
```

### 87:DEFF

Phase zero. Enter idle with the first 20-count delay and a captured facing direction.

```asm
; Source    M   X   Instruction       Interpretation
87:DEFF   8   8   JSL $82827D       ; The shared setup writes phase two, prepares flags and clears velocity and the attack gate.
87:DF03   8   8   LDA $11
87:DF05   8   8   AND #$0E
87:DF07   8   8   STA $34           ; Save bits 1 through 3 of the original attributes.
87:DF09   8   8   JSL $879ED4       ; Set facing from the unsigned player and body X words.
87:DF0D   8   8   LDA #$08
87:DF0F   8   8   STA $27           ; Initialize health to eight.
87:DF11   8   8   LDA #$01
87:DF13   8   8   STA $28           ; Select damage row one, overriding the common row.
87:DF15   8   8   LDA #$03
87:DF17   8   8   STA $26           ; Set contact damage three.
87:DF19   8   8   LDA #$04
87:DF1B   8   8   STA $12           ; Use submission queue byte offset four.
87:DF1D   8   8   REP #$20
87:DF1F  16   8   LDA #$D42F
87:DF22  16   8   STA $20           ; Set the $86:D42F body collision descriptor.
87:DF24  16   8   SEP #$20
87:DF26   8   8   LDA #$14
87:DF28   8   8   STA $33           ; Start at 20. The first aim check occurs on the following body dispatch.
87:DF2A   8   8   LDA #$01
87:DF2C   8   8   JSL $848F07       ; Select idle program one and return without decrementing.
87:DF30   8   8   RTS
```

### 87:DF31

Phase two. Countdown and facing use separate thresholds.

```asm
; Source    M   X   Instruction       Interpretation
87:DF31   8   8   LDA $33
87:DF33   8   8   CMP #$15          ; Subtract 21 for flags only.
87:DF35   8   8   BMI $87:DF3B      ; The sign test suppresses refacing at counts 0 to 20 in the normal domain. It also suppresses counts $95 through $FF.
87:DF37   8   8   JSL $879ED4       ; Re-evaluate facing during the long retry until and including count 21.
87:DF3B   8   8   LDA $33
87:DF3D   8   8   CMP #$14
87:DF3F   8   8   BEQ $87:DF56      ; Exactly 20 samples the angle without updating facing on this call.
87:DF41   8   8   DEC $33           ; Decrement on all other idle updates.
87:DF43   8   8   BNE $87:DFAF      ; Return while the delay remains nonzero.
87:DF45   8   8   LDA #$04
87:DF47   8   8   STA $01           ; Transition to phase four.
87:DF49   8   8   LDA #$30
87:DF4B   8   8   STA $33           ; Store 48 windup dispatches.
87:DF4D   8   8   LDA #$00
87:DF4F   8   8   JSL $848F07       ; Start program zero.
87:DF53   8   8   JMP $DFAF         ; Skip an extra animation advance on the transition.
```

### 87:DF56

Capture the direction code once and construct the left-facing interval.

```asm
; Source    M   X   Instruction       Interpretation
87:DF56   8   8   DEC $33           ; Decrement 20 to 19 before sampling.
87:DF58   8   8   JSL $84A07C       ; Use the integer body origin and the current player position. This helper returns an angle from 0 through 31.
87:DF5C   8   8   STA $35           ; Store the selected angle for the two bounds tests.
87:DF5E   8   8   LDA $11
87:DF60   8   8   AND #$40
87:DF62   8   8   BNE $87:DF71      ; Bit 6 chooses the right-facing interval. This bit came from an earlier dispatch.
87:DF64   8   8   LDA #$14
87:DF66   8   8   STA $0000         ; Left lower bound is 20 inclusive.
87:DF69   8   8   LDA #$1C
87:DF6B   8   8   STA $0002         ; Left upper bound is 28 exclusive.
87:DF6E   8   8   JMP $DF7B         ; Join the common interval comparison.
```

### 87:DF71

Right-facing angular interval.

```asm
; Source    M   X   Instruction       Interpretation
87:DF71   8   8   LDA #$04
87:DF73   8   8   STA $0000         ; Lower bound 4 inclusive.
87:DF76   8   8   LDA #$0C
87:DF78   8   8   STA $0002         ; Upper bound 12 exclusive.
```

### 87:DF7B

Accept a half-open angle interval and save both velocities. The angle and bounds fit within signed byte subtraction.

```asm
; Source    M   X   Instruction       Interpretation
87:DF7B   8   8   LDA $35
87:DF7D   8   8   CMP $0000
87:DF80   8   8   BMI $87:DFAB      ; Reject an angle below the lower bound.
87:DF82   8   8   LDA $35
87:DF84   8   8   CMP $0002
87:DF87   8   8   BPL $87:DFAB      ; Reject the upper bound itself and all larger angles.
87:DF89   8   8   LDA $35
87:DF8B   8   8   ASL A             ; Two shifts give four bytes per angle.
87:DF8C   8   8   ASL A
87:DF8D   8   8   TAX
87:DF8E   8   8   REP #$20
87:DF90  16   8   LDA $EE37,X       ; Read the signed horizontal 8.8 word from bank $86.
87:DF93  16   8   ASL A
87:DF94  16   8   BPL $87:DF99      ; After doubling, skip the upper mask if bit 15 is clear.
87:DF96  16   8   ORA #$F000        ; Set the high nibble on negative results. All admitted negative doubles already have this nibble set.
87:DF99  16   8   STA $1A           ; Save horizontal velocity until publication.
87:DF9B  16   8   LDA $EE39,X       ; Read the upward word at pair offset two.
87:DF9E  16   8   ASL A
87:DF9F  16   8   BPL $87:DFA4      ; Test the sign of the doubled upward value.
87:DFA1  16   8   ORA #$F000        ; Apply the same high-nibble rule.
87:DFA4  16   8   STA $1C           ; Save upward velocity. This is subtracted from Y by the projectile mover.
87:DFA6  16   8   SEP #$20
87:DFA8   8   8   JMP $DFAF         ; Keep the remaining 19 idle ticks.
```

### 87:DFAB

Rejected sample and common idle return.

```asm
; Source    M   X   Instruction       Interpretation
87:DFAB   8   8   LDA #$5A
87:DFAD   8   8   STA $33           ; Reset the idle count to 90 without publishing a child. The next sample is 71 idle calls later.
87:DFAF   8   8   RTS               ; Shared return for accepted, rejected and ordinary countdown paths.
```

### 87:DFB0

Phase four. The attempt always resets the body before allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:DFB0   8   8   DEC $33           ; Decrement the windup counter first.
87:DFB2   8   8   BNE $87:DFC8      ; While positive, advance the windup program once.
87:DFB4   8   8   LDA #$02
87:DFB6   8   8   STA $01           ; Restore phase two before testing projectile capacity.
87:DFB8   8   8   LDA #$5A
87:DFBA   8   8   STA $33           ; Reload 90, even when the projectile pool is full.
87:DFBC   8   8   JSR $DFCD         ; Attempt one shot using stored rates. The first uninterrupted attempt is active update 68, then 138 updates apart for repeated valid aim.
87:DFBF   8   8   LDA #$01
87:DFC1   8   8   JSL $848F07       ; Restore idle program one on both outcomes.
87:DFC5   8   8   JMP $DFCC         ; Return without advancing the newly selected program.
```

### 87:DFC8

Windup continuation.

```asm
; Source    M   X   Instruction       Interpretation
87:DFC8   8   8   JSL $848EEA       ; Advance only on the 47 non-expiring windup updates.
87:DFCC   8   8   RTS               ; Return to the shared attack scan.
```

### 87:DFCD

Reserve the first free enemy projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
87:DFCD   8   8   REP #$10          ; Widen X and Y to address the projectile pool.
87:DFCF   8  16   JSL $828358       ; $82:8358 scans $1428 through $15E8 by $40 for a zero first word. Its $82:833B success return sets Z. Both outcomes leave M8/X16.
```

### 87:DFD3

Initialize an independent child while D still points to the shooter.

```asm
; Source    M   X   Instruction       Interpretation
87:DFD3   8  16   BNE $87:E034      ; Allocation failure skips all child writes and restores widths.
87:DFD5   8  16   INC $0000,X       ; Increment the activity byte from zero. The high byte of the empty word leaves child phase zero.
87:DFD8   8  16   LDA #$23
87:DFDA   8  16   STA $000A,X       ; Write projectile ID $23 in its own dispatch namespace.
87:DFDD   8  16   LDA $18
87:DFDF   8  16   STA $0018,X       ; Copy body +$18.
87:DFE2   8  16   LDA $34
87:DFE4   8  16   ORA $11
87:DFE6   8  16   STA $0011,X       ; Copy body flags with the stored attribute bits restored.
87:DFE9   8  16   LDA $16
87:DFEB   8  16   STA $0016,X       ; Copy the program family byte.
87:DFEE   8  16   LDA #$02
87:DFF0   8  16   STA $000B,X       ; Set child parameter two for the initialization selector.
87:DFF3   8  16   LDA $11
87:DFF5   8  16   AND #$40
87:DFF7   8  16   BEQ $87:E00A      ; A clear facing bit takes the second setup path.
87:DFF9   8  16   REP #$20
87:DFFB  16  16   LDA #$FFF0
87:DFFE  16  16   STA $0000         ; Right-facing Y subtractand is -16.
87:E001  16  16   LDA #$0000
87:E004  16  16   STA $0002         ; Right-facing X addition is zero.
87:E007  16  16   JMP $E018         ; Join the coordinate stores.
```

### 87:E00A

Left-facing setup and common position and speed copies.

```asm
; Source    M   X   Instruction       Interpretation
87:E00A   8  16   REP #$20
87:E00C  16  16   LDA #$FFF0
87:E00F  16  16   STA $0000         ; The left-facing path also supplies -16.
87:E012  16  16   LDA #$0000
87:E015  16  16   STA $0002         ; The horizontal adjustment is zero on both sides.
87:E018  16  16   LDA $05
87:E01A  16  16   CLC
87:E01B  16  16   ADC $0002
87:E01E  16  16   STA $0005,X       ; Copy integer X while retaining the projectile slot's own fraction.
87:E021  16  16   LDA $08
87:E023  16  16   SEC
87:E024  16  16   SBC $0000
87:E027  16  16   STA $0008,X       ; Subtract -16 to place the stored integer Y at body Y+16, modulo 65536.
87:E02A  16  16   LDA $1A
87:E02C  16  16   STA $001A,X       ; Copy the previously sampled horizontal speed.
87:E02F  16  16   LDA $1C
87:E031  16  16   STA $001C,X       ; Copy the upward speed. Neither +$0C nor any other owner address is written.
```

### 87:E034

Converge after the allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
87:E034  16  16   SEP #$30          ; Return both widths to eight bits. The failure path arrives M8/X16 and success arrives M16/X16.
87:E036   8   8   RTS
```

### 87:9ED4

Facing helper used by initialization and the early part of the retry count.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20
87:9ED6  16   8   LDA $0BAD
87:9ED9  16   8   SEC
87:9EDA  16   8   SBC $05           ; Subtract body X from player X as unsigned integers.
87:9EDC  16   8   BCC $87:9EE9      ; A borrow means the player is strictly left of the body.
87:9EDE  16   8   SEP #$20
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11
87:9EE4   8   8   STA $11           ; Set facing bit 6 for equality or greater X.
87:9EE6   8   8   JMP $9EF1         ; Return with a byte accumulator.
```

### 87:9EE9

Left-facing result.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20
87:9EEB   8   8   LDA #$BF
87:9EED   8   8   AND $11
87:9EEF   8   8   STA $11           ; Clear only bit 6, preserving the rest of the attribute byte.
87:9EF1   8   8   RTL               ; Return from either side.
```

### 84:A07C

Actor-relative entry into the 32-direction integer selector.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Save the M8/X8 caller status.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Store the body X word.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Store the original Y word before any submission offset.
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Store player X.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006         ; Store player Y.
84:A095  16   8   BRA $84:A09A      ; Enter the common ratio algorithm at M16, bypassing the alternate prologue.
```

### 84:A09A

Form absolute word magnitudes and the sign and major-axis parts of the table index.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10
84:A09C  16   8   PHD               ; Preserve the actor direct page.
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Use direct page zero for the staged words.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; Compute dx = player X minus shooter X with 16-bit wrap.
84:A0A8  16   8   STA $08           ; Save the horizontal difference.
84:A0AA  16   8   BPL $84:A0B8      ; When bit 15 is clear, no horizontal sign code is required.
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08           ; Replace negative dx by its unsigned magnitude.
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; Add 32 to the table index for negative dx.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; Compute upward dy = shooter Y minus player Y.
84:A0BD  16   8   STA $0A           ; Save the vertical difference.
84:A0BF  16   8   BPL $84:A0CD      ; Keep nonnegative dy as is.
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A           ; Replace negative dy by its unsigned magnitude.
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; Add 16 for negative dy.
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Vertical is major on a tie. A strictly larger horizontal magnitude causes the swap.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A           ; Move the larger horizontal magnitude into the major word.
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08           ; Keep the smaller vertical magnitude at +$08.
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Add eight for the horizontal-major case.
84:A0E0  16   8   TAX
```

### 84:A0E1

Approximate the ratio by at most four comparisons of odd multiples of the major magnitude with eight times the minor.

```asm
; Source    M   X   Instruction       Interpretation
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Save eight times the minor component modulo 65536.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Keep twice the major as the loop increment.
84:A0ED  16   8   LDY #$04          ; At most four increments give five possible ratio bins in each octant.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Stop when the current major multiple is at least the scaled minor. Equality stays in the lower bin.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A           ; For nonwrapping inputs the compared multiples are 1, 3, 5 and 7.
84:A0FC  16   8   INX               ; Advance one ratio bucket.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; Stop after the fourth increment even if the scaled minor is larger.
84:A100  16   8   PLD               ; Restore the actor direct page before returning.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Index the byte table in bank $86 with sign bits, major-axis bit and the ratio bin.
84:A106   8   8   PLP               ; Restore M8/X8. The caller stores the returned byte before doing its own comparisons.
```

### 84:A107

Return to Snow Shooter.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; The selected angle is in the low accumulator byte.
```

### 80:D4E9

Ordinary projectile dispatch when its slot is visited. The projectile has its own table and position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save previous integer X at +$22.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save previous integer Y at +$24.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the previous high visibility bit before contact testing.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double projectile ID $23 to obtain $46.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; The program-bank word at $80:F793 + $46 points to $80:F8A3.
```

### 80:F8A3

Projectile $23 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8A3   8   8   JSL $878968       ; Call $87:8968 with D now pointing to the projectile.
80:F8A7   8   8   RTS               ; Resume the projectile loop.
```

### 87:8968

Projectile state dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
87:8968   8   8   LDX $01           ; Read the projectile phase byte.
87:896A   8   8   JSR ($896E,X)     ; Index a two-word local table with offsets zero and two.
87:896D   8   8   RTL               ; Return through the projectile wrapper.
```

### 87:8972

Phase zero sets up the shot without movement, contact or a timer decrement.

```asm
; Source    M   X   Instruction       Interpretation
87:8972   8   8   LDA #$02
87:8974   8   8   STA $01           ; Advance projectile phase to two.
87:8976   8   8   STA $27           ; Initialize two HP.
87:8978   8   8   LDA #$02
87:897A   8   8   STA $26           ; Set contact damage to two.
87:897C   8   8   LDA #$06
87:897E   8   8   STA $12           ; Use queue selector six.
87:8980   8   8   LDA #$01
87:8982   8   8   STA $28           ; Install row one.
87:8984   8   8   REP #$20
87:8986  16   8   LDA #$C3A2
87:8989  16   8   STA $20           ; Set the $86:C3A2 descriptor centered 16 pixels above the stored Y.
87:898B  16   8   SEP #$20
87:898D   8   8   JSL $8280B4       ; Set initial visibility. This path does not retire an invisible shot.
87:8991   8   8   LDA $0B           ; Read child parameter two set by the shooter.
87:8993   8   8   JSL $848F07       ; Select the child program.
87:8997   8   8   LDA #$40
87:8999   8   8   STA $38           ; Set the lifetime to 64 active updates.
87:899B   8   8   LDA #$34
87:899D   8   8   JSL $8088A2       ; The initialization-only request goes through the common service. No equivalent request occurs during reservation.
87:89A1   8   8   RTS
```

### 87:89A2

Phase two checks expiry before contact, then moves and retires according to the new visibility result.

```asm
; Source    M   X   Instruction       Interpretation
87:89A2   8   8   DEC $38           ; Decrement the lifetime before any contact or movement.
87:89A4   8   8   BEQ $87:89BA      ; Zero goes straight to removal, allowing at most 63 movement updates.
87:89A6   8   8   JSL $849B03       ; The shared contact path uses the previously retained visibility byte and the position before motion.
87:89AA   8   8   JSL $82820A       ; Apply signed 8.8 horizontal velocity and subtract signed upward velocity from the 16.8 stored position.
87:89AE   8   8   JSL $848EEA       ; Advance the child's program after motion.
87:89B2   8   8   JSL $8280B4       ; Refresh visibility at the new stored coordinates.
87:89B6   8   8   LDA $0E
87:89B8   8   8   BNE $87:89BE      ; Keep a visible shot.
87:89BA   8   8   JSL $8283A3       ; Release via the projectile-specific clear routine on timeout or invisibility. There is no terrain check on this route.
87:89BE   8   8   RTS
```

### 82:83A3

Projectile release differs from the body's linked placement release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase as one word.
82:83A7  16   8   STZ $02           ; Clear the local state word.
82:83A9  16   8   STZ $0E           ; Clear the visibility and program flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. Both coordinate fractions remain in the free record.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

## Sources

- `docs/enemies/native/snow-shooter-controller.md`
- `docs/enemies/native/snow-shooter-source.json`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/SnowShooter/SnowShooter.cs`
- `XSharp/Engine/Entities/Enemies/SnowShooter/SnowShooterShot.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp/Engine/Entities/Weapons/Weapon.cs`
- `XSharpShared/Engine/Enemies/X1/X1SnowShooterControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1SnowShooterData.g.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X1SnowShooterControlTests.cs`
- `XSharp.Tests/SnowShooterNativeTests.cs`

## Open questions

- The native ordinary pass visits projectile slots before body slots. SnowShooterShot opts into InitializeInCurrentUpdate. In the branch without early player dispatch in BaseEngine.AdvanceEntityControllers, InitializeLateSpawns can complete the shot during the same update as its emission. The shot suppresses motion on that initialization frame. Compare continuous traces before treating their clocks as equivalent. Neither native nor managed code was executed here.
- The native body scans attacks before refreshing visibility or retiring. SnowShooter.OnOriginalThink updates its viewport first and can retire before calling CheckOriginalWeapons. Its owned collision path and the default Weapon.CanHit do not explicitly test the previous native visibility byte. Check the last visible update and overlapping weapons before inferring a live hit difference.
- The timer comparison at $87:DF35 branches on the subtraction sign. X1SnowShooterControl uses an unsigned threshold. These agree from zero through the normal maximum of 90. Noncanonical counter values $95 through $FF differ. No producer of such values was identified in the reviewed cycle.
- The placement records and bridges establish the static route. Admission order during freezes, actual slot pressure, clipping, first visible frame and hit results remain unmeasured. No other revision is covered.
