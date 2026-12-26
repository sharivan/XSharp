# X1 — Selective weapon and charge-effect reset at $84:A2A7

X1 USA has six direct long calls to $84:A2A7. With normal DBR $86 the routine scans two low WRAM pools without checking occupancy. It preserves every weapon with ID $1B and every small player effect with ID $01. All other weapon records lose three words, while ordinary effects lose only two. The subsequent seven global byte clears are unconditional, including both shot counters. The retained records remain subject to their own lifetime checks. Door callers additionally clear other pools before this service. The pause caller reaches it only for a changed, valid selection. Weapon $1B follows a mine cart. Small effect $01 follows the player charge phase. XSharp puts the $1B attack on MineCart itself. Its selection and capsule code retires player-owned Weapon entities, while its charge effect uses controller state. Selection can also opt into simultaneous weapon families. These host paths do not directly implement an ID-filtered sweep of raw records. The routine leaves D and DBR intact and forces M8 X8. On the ordinary return low A is the equipped value, X is $18 and Y retains its low byte. For $06 the extra service returns low A one and Y zero, with X clobbered. In both cases C reports whether the equipped byte was at least six, and Z is clear.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapons $1228..$1427, stride $40 | +$00 | 2 | Occupancy and phase cleared together unless ID is $1B. The allocator tests the same word. | `84:A2B7`, `82:8343` |
| Weapons $1228..$1427, stride $40 | +$02 | 2 | Working substates cleared on unprotected records. | `84:A2BA` |
| Weapons $1228..$1427, stride $40 | +$0A | 1 | ID byte. Ignore the neighboring parameter. The $1B exemption identifies a cart attack. | `84:A2AC`, `84:A2AF`, `84:A2B2`, `88:9BD5`, `80:D449` |
| Weapon $1B | +$0C | 2 | Parent address supplied by the cart. The follower requires ID $2B and nonzero occupancy. | `88:9BDB`, `81:A770`, `81:A788`, `81:A78F` |
| Weapons $1228..$1427, stride $40 | +$0E | 2 | Visibility and marker bytes cleared together on unprotected weapons. | `84:A2BD` |
| Weapon $1B | +$20 | 2 | Cart attack descriptor $C036. The bank $86 entry contains offsets zero and extents 24 by 11. | `81:A768`, `81:A76C` |
| Effects $0C98..$0E17, stride $20 | +$00 | 2 | Occupancy and phase. ID one is retained. Successful charge allocation marks occupancy $FF. | `84:A2D9`, `82:82F2`, `81:9E3A` |
| Effects $0C98..$0E17, stride $20 | +$02 | 2 | Final word cleared in each unprotected small effect. | `84:A2DC` |
| Effects $0C98..$0E17, stride $20 | +$0A | 1 | Low-byte ID tested before clearing. ID one follows current charge phase. | `84:A2CE`, `84:A2D4`, `81:9E3F`, `80:D49C` |
| Low WRAM | $0BDB | 1 | Equipped weapon at player +$33. Menu values are doubled before publication. Only $06 takes the extra call. | `84:A2EC`, `80:CE50`, `88:D6C7`, `87:CCF2` |
| Low WRAM | $0C0B | 1 | Player +$63 cleared during reset. A nonzero value blocks the provisional ID six substitution. | `84:A2FB`, `80:CE7B`, `81:94C5` |
| Low WRAM | $0BDD | 1 | Player +$35, total shot count. Cleared unconditionally even if the cart attack survives. | `84:A2FE`, `80:CE78`, `81:99CE`, `83:8E95` |
| Low WRAM | $0C25 | 1 | Player +$7D charged ownership counter. Clearing it removes a charge admission veto. | `84:A301`, `81:97C8`, `83:9B94`, `83:9BBF` |
| Low WRAM | $0C35 | 1 | Player +$8D, independent count maintained by the $83:8DBF weapon initializer and its retirement path. | `84:A304`, `83:8DC5`, `83:8E92`, `81:A0E0` |
| Low WRAM | $0C30 | 1 | Player +$88. Redirects body contact when nonzero. | `84:A307`, `83:9C6E`, `83:9D81`, `84:9B17` |
| Low WRAM | $0C31 | 1 | Player +$89 set together with $0C32 by one weapon. Bulk reset clears $0C31 only. | `84:A30A`, `83:9B8E`, `83:9BB9` |
| Low WRAM | $0C32 | 1 | Independent contact veto. No write here in the bulk reset. | `83:9B91`, `84:9B12` |
| Low WRAM | $1F31 | 1 | Scene byte read by the shoulder-switch gate. Reset to zero after the counter clears. | `84:A30D`, `81:99D2`, `88:D6BE`, `87:CCEF` |
| Low WRAM | $0C00 | 1 | Player +$58 charge phase. Untouched by the selective reset, tested by retained effect one. | `81:A1CF` |
| Low WRAM | $0C0F | 1 | Shot limit. Callers can set it to three or load a menu-dependent limit. The bulk reset does not set it. | `80:CE75`, `87:CCFC`, `88:D6D1`, `83:9B97`, `83:9BC2` |
| Low WRAM | $1F13 | 1 | A nonzero filter restricts both scans to high-bit active slots for normal dispatch. | `81:E735`, `81:ECD7`, `80:D233`, `80:D240` |
| Pause direct page | +$0A | 1 | Undoubled menu selection. Only changed values below nine reach the reset. | `80:CE42`, `80:CE49`, `80:CE70` |
| Mine cart direct page | +$2C | 1 | Contact bit zero starts the cart attack once the first cart substate runs. | `88:9801`, `88:9807`, `88:9895` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CE6D` | `A7 A2 84` | encoded | `84:A2A7` | `80:CE6C` | Pause selection commit. |
| `81:E754` | `A7 A2 84` | encoded | `84:A2A7` | `81:E753` | Vertical door. |
| `81:ECF6` | `A7 A2 84` | encoded | `84:A2A7` | `81:ECF5` | Second door path. |
| `88:D6DD` | `A7 A2 84` | encoded | `84:A2A7` | `88:D6DC` | Actor $66. |
| `87:C0F2` | `A7 A2 84` | encoded | `84:A2A7` | `87:C0F1` | Contact path. |
| `87:CD13` | `A7 A2 84` | encoded | `84:A2A7` | `87:CD12` | Capsule acquisition. |
| `81:E748` | `87 A1 84` | encoded | `84:A187` | `81:E747` | Clear all primary actors. |
| `81:ECEA` | `A6 A1 84` | encoded | `84:A1A6` | `81:ECE9` | Keep primary actor $48. |
| `81:E74C` | `8B A2 84` | encoded | `84:A28B` | `81:E74B` | Enemy projectile reset. |
| `81:ECEE` | `8B A2 84` | encoded | `84:A28B` | `81:ECED` | Enemy projectile reset. |
| `87:C0EE` | `8B A2 84` | encoded | `84:A28B` | `87:C0ED` | Enemy projectile reset. |
| `81:E750` | `6F A2 84` | encoded | `84:A26F` | `81:E74F` | Clear the $1628 pool. |
| `81:ECF2` | `6F A2 84` | encoded | `84:A26F` | `81:ECF1` | Clear the $1628 pool. |
| `87:C0EB` | `5F C3` | `87` | `87:C35F` | `87:C0EA` | Caller-relative actor exception. |
| `84:A2F8` | `00 80 82` | encoded | `82:8000` | `84:A2F7` | Conditional explicit-X helper. |
| `80:CE69` | `00 80 82` | encoded | `82:8000` | `80:CE68` | Same helper in the pause caller. |
| `80:CE91` | `11 80 82` | encoded | `82:8011` | `80:CE90` | Final zero-offset variant. |
| `87:CD0D` | `11 80 82` | encoded | `82:8011` | `87:CD0C` | Zero-offset variant before capsule reset. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Filtered weapon pass. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary weapon pass. |
| `80:D246` | `6D D4` | `80` | `80:D46D` | `80:D245` | Filtered effect pass. |
| `80:D24B` | `50 D4` | `80` | `80:D450` | `80:D24A` | Ordinary effect pass. |
| `80:F6DB` | `68 F7` | `80` | `80:F768` | `80:D44D` | Weapon $1B. |
| `80:F769` | `51 A7 81` | encoded | `81:A751` | `80:F768` | Cart attack. |
| `81:A756` | `60 A7` | `81` | `81:A760` | `81:A753` | Initialize. |
| `81:A758` | `6E A7` | `81` | `81:A76E` | `81:A753` | Follow the parent at phase 2. |
| `81:A75A` | `6E A7` | `81` | `81:A76E` | `81:A753` | Follow the parent at phase 4. |
| `81:A75C` | `6E A7` | `81` | `81:A76E` | `81:A753` | Follow the parent at phase 6. |
| `81:A75E` | `6E A7` | `81` | `81:A76E` | `81:A753` | Follow the parent at phase 8. |
| `80:F949` | `9E FA` | `80` | `80:FA9E` | `80:D55A` | Primary actor $2B. |
| `80:FA9F` | `BA 97 88` | encoded | `88:97BA` | `80:FA9E` | Mine cart. |
| `88:97C1` | `F7 97` | `88` | `88:97F7` | `88:97BC` | Active cart phase. |
| `88:988B` | `95 98` | `88` | `88:9895` | `88:981A` | Initial contact substate. |
| `88:98B3` | `C5 9B` | `88` | `88:9BC5` | `88:98B2` | Request the cart attack. |
| `88:9BC6` | `3E 83 82` | encoded | `82:833E` | `88:9BC5` | Find a free weapon record. |
| `80:F779` | `84 F7` | `80` | `80:F784` | `80:D4A0` | Player effect one. |
| `80:F785` | `B5 A1 81` | encoded | `81:A1B5` | `80:F784` | Charge effect entry. |
| `81:987E` | `34 9E` | `81` | `81:9E34` | `81:987D` | Charge particle request. |
| `81:9E35` | `ED 82 82` | encoded | `82:82ED` | `81:9E34` | Small-effect allocator. |
| `81:A1D5` | `98 83 82` | encoded | `82:8398` | `81:A1D4` | Release a particle with no active charge. |
| `81:A795` | `A3 83 82` | encoded | `82:83A3` | `81:A794` | Release an invalid cart link. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB selects the ordinary bank whose low addresses mirror WRAM.
```

### 84:A2A7

First loop, eight $40-byte weapon records.

```asm
; Source    M   X   Instruction       Interpretation
84:A2A7   8   8   REP #$30          ; REP forces M16 and X16. No argument register or caller D is needed to index slots.
84:A2A9  16  16   LDX #$1228        ; Start at $1228.
84:A2AC  16  16   LDA $000A,X       ; Read ID and adjacent parameter without an occupancy check.
84:A2AF  16  16   AND #$00FF        ; Discard the parameter.
84:A2B2  16  16   CMP #$001B
84:A2B5  16  16   BEQ $84:A2C0      ; ID $1B bypasses every slot write, including inactive records carrying this ID.
84:A2B7  16  16   STZ $0000,X       ; Clear occupancy and phase.
84:A2BA  16  16   STZ $0002,X       ; Clear the two working state bytes.
84:A2BD  16  16   STZ $000E,X       ; Clear the visibility and marker word.
84:A2C0  16  16   TXA
84:A2C1  16  16   CLC               ; Start a fresh addition independent of incoming carry.
84:A2C2  16  16   ADC #$0040
84:A2C5  16  16   TAX
84:A2C6  16  16   CMP #$1428        ; The last processed base is $13E8. The exclusive end is $1428.
84:A2C9  16  16   BCC $84:A2AC
```

### 84:A2CB

Second loop, twelve $20-byte player effects.

```asm
; Source    M   X   Instruction       Interpretation
84:A2CB  16  16   LDX #$0C98        ; Start the independent pool at $0C98.
84:A2CE  16  16   LDA $000A,X
84:A2D1  16  16   AND #$00FF        ; Again test only the ID byte.
84:A2D4  16  16   CMP #$0001
84:A2D7  16  16   BEQ $84:A2DF      ; Preserve ID one. This exemption belongs only to the small pool.
84:A2D9  16  16   STZ $0000,X       ; Clear occupancy and phase together.
84:A2DC  16  16   STZ $0002,X       ; Clear +$02 and +$03, leaving +$0E and +$0F intact.
84:A2DF  16  16   TXA
84:A2E0  16  16   CLC
84:A2E1  16  16   ADC #$0020
84:A2E4  16  16   TAX
84:A2E5  16  16   CMP #$0E18        ; The last processed base is $0DF8. Exit at $0E18.
84:A2E8  16  16   BCC $84:A2CE
```

### 84:A2EA

Apply the selected-weapon branch and clear global latches.

```asm
; Source    M   X   Instruction       Interpretation
84:A2EA  16  16   SEP #$30          ; Force both widths to eight. X becomes $18 and any high half of Y is lost.
84:A2EC   8   8   LDA $0BDB         ; Read the selected weapon byte, independent of both exempt IDs.
84:A2EF   8   8   CMP #$06
84:A2F1   8   8   BNE $84:A2FB      ; Only $06, the Rolling Shield selection, takes the extra call.
84:A2F3   8   8   LDX #$30
84:A2F5   8   8   LDY #$46          ; The loads of $30 and $46 clear N and Z but retain the comparison carry.
84:A2F7   8   8   JSL $828000       ; Use the explicit-X service variant with narrow registers.
84:A2FB   8   8   STZ $0C0B         ; Reset player +$63 on both paths.
84:A2FE   8   8   STZ $0BDD         ; Clear total shot ownership independently of surviving slots.
84:A301   8   8   STZ $0C25         ; Clear charged-shot ownership independently.
84:A304   8   8   STZ $0C35         ; Reset player +$8D.
84:A307   8   8   STZ $0C30         ; Reset +$88 and then +$89. No write to the adjacent +$8A.
84:A30A   8   8   STZ $0C31
84:A30D   8   8   STZ $1F31         ; Clear the scene gate even if a caller set it just before this call.
84:A310   8   8   RTL               ; Return M8 X8. STZ leaves carry from CMP intact on both paths. No caller branches on it.
```

### 82:8000

Explicit-X helper prologue on the $06 path.

```asm
; Source    M   X   Instruction       Interpretation
82:8000   8   8   PHP               ; Preserve status and direct page.
82:8001   8   8   PHD
82:8002   8   8   SEP #$20
82:8004   8   8   REP #$10
82:8006   8  16   STX $0002         ; Keep the low input X byte as an offset.
82:8009   8  16   STZ $0003
82:800C   8  16   ASL $0002         ; Double it before the common helper body.
82:800F   8  16   BRA $82:801D      ; Skip the zero-offset prologue.
```

### 82:8011

Companion helper entry used by several callers.

```asm
; Source    M   X   Instruction       Interpretation
82:8011   8  16   PHP               ; Preserve the incoming status and direct page.
82:8012   8  16   PHD
82:8013   8  16   SEP #$20
82:8015   8  16   REP #$10
82:8017   8  16   STZ $0002         ; Use offset zero for this entry.
82:801A   8  16   STZ $0003
```

### 82:801D

Enter the common helper.

```asm
; Source    M   X   Instruction       Interpretation
82:801D   8  16   PEA $0000
82:8020   8  16   PLD               ; Use D zero temporarily. Subsequent processing converges on the termination test.
```

### 82:8031

Check for the helper exit.

```asm
; Source    M   X   Instruction       Interpretation
82:8031   8  16   SEP #$30          ; Normalize both widths. The initial path arrives with M8 X16 and later iterations can enter with M16 X16.
82:8033   8   8   LDY #$00          ; Clear Y before the terminating read.
82:8035   8   8   LDA ($10),Y
82:8037   8   8   BEQ $82:8067      ; The zero case branches to the common restore path.
```

### 82:8067

Common helper exit.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01          ; Leave one in low A.
82:8069   8   8   STA $A1
82:806B   8   8   PLD               ; Restore the caller D.
82:806C   8   8   PLP               ; Restore the saved status, including carry and both widths.
```

### 82:806D

Return from the optional service.

```asm
; Source    M   X   Instruction       Interpretation
82:806D   8   8   RTL               ; The $84:A2F7 caller saved M8 and X8. Other entries restore their own widths.
```

### 80:CE3E

Pause selection commit, including the earlier bypasses.

```asm
; Source    M   X   Instruction       Interpretation
80:CE3E   8   8   LDA $0BDB
80:CE41   8   8   LSR A             ; Halve the equipped byte for comparison with the menu index.
80:CE42   8   8   CMP $0A
80:CE44   8   8   BEQ $80:CE83      ; Same selection branches past the reset.
80:CE46   8   8   JSR $CE97
80:CE49   8   8   LDA $0A
80:CE4B   8   8   CMP #$09
80:CE4D   8   8   BCS $80:CE83      ; Index nine or above also skips the reset.
80:CE4F   8   8   ASL A
80:CE50   8   8   STA $0BDB         ; Publish twice the menu index before calling the shared routine.
80:CE53   8   8   CMP #$00
80:CE55   8   8   BEQ $80:CE5F
80:CE57   8   8   CLC
80:CE58   8   8   ADC #$3E
80:CE5A   8   8   TAY
80:CE5B   8   8   JSL $808A7B
80:CE5F   8   8   LDX #$30
80:CE61   8   8   LDA $0BDB
80:CE64   8   8   CLC
80:CE65   8   8   ADC #$40
80:CE67   8   8   TAY
80:CE68   8   8   JSL $828000       ; Issue a first call with Y equal to $40 plus the new weapon byte.
80:CE6C   8   8   JSL $84A2A7       ; Changed index three therefore reaches the shared routine with $06 and issues another $30,$46 call.
80:CE70   8   8   LDX $0A           ; Reload X from the menu, independent of the clobbered return value.
80:CE72   8   8   LDA $BAB8,X
80:CE75   8   8   STA $0C0F         ; Replace the simultaneous-shot limit from $86:BAB8.
80:CE78   8   8   STZ $0BDD         ; Repeat the total counter and +$63 clears.
80:CE7B   8   8   STZ $0C0B
80:CE7E   8   8   LDA #$40
80:CE80   8   8   TSB $1F24         ; Set bit 6 of $1F24.
80:CE83   8   8   REP #$30          ; The bypasses rejoin here for the common final operation.
80:CE85  16  16   LDA $0BDB
80:CE88  16  16   AND #$00FF
80:CE8B  16  16   CLC
80:CE8C  16  16   ADC #$0100
80:CE8F  16  16   TAY
80:CE90  16  16   JSL $828011
80:CE94  16  16   SEP #$30
80:CE96   8   8   RTS
```

### 81:E72E

Vertical door transition.

```asm
; Source    M   X   Instruction       Interpretation
81:E72E  16  16   SEP #$30          ; Select M8 and X8.
81:E730   8   8   LDA #$01
81:E732   8   8   TSB $0BB6
81:E735   8   8   STA $1F13         ; Mark $1F13 through $1F18 with one.
81:E738   8   8   STA $1F14
81:E73B   8   8   STA $1F15
81:E73E   8   8   STA $1F16
81:E741   8   8   STA $1F17
81:E744   8   8   STA $1F18
81:E747   8   8   JSL $84A187       ; Clear all primary actor slots.
81:E74B   8   8   JSL $84A28B       ; Clear enemy projectiles.
81:E74F   8   8   JSL $84A26F       ; Clear the $1628 pool.
81:E753   8   8   JSL $84A2A7       ; Finish with selective weapon and effect reset.
81:E757   8   8   LDA #$FF
81:E759   8   8   STA $00           ; Use the preserved caller D to set occupancy to $FF.
81:E75B   8   8   LDA #$04
81:E75D   8   8   STA $01           ; Advance the door to phase four.
81:E75F   8   8   JSR $E8CB         ; Continue through the shared door setup.
81:E762   8   8   JSL $8280B4
81:E766   8   8   RTS
```

### 81:ECD0

Second door path, selector $16 in the $F336 pool.

```asm
; Source    M   X   Instruction       Interpretation
81:ECD0  16  16   SEP #$30          ; Normalize registers before writing the same transition flags.
81:ECD2   8   8   LDA #$01
81:ECD4   8   8   TSB $0BB6
81:ECD7   8   8   STA $1F13
81:ECDA   8   8   STA $1F14
81:ECDD   8   8   STA $1F15
81:ECE0   8   8   STA $1F16
81:ECE3   8   8   STA $1F17
81:ECE6   8   8   STA $1F18
81:ECE9   8   8   JSL $84A1A6       ; Unlike the first door, preserve primary actors with ID $48.
81:ECED   8   8   JSL $84A28B       ; Clear enemy projectiles.
81:ECF1   8   8   JSL $84A26F       ; Clear the $1628 pool.
81:ECF5   8   8   JSL $84A2A7       ; Call the same selective reset.
81:ECF9   8   8   LDA #$FF
81:ECFB   8   8   STA $00           ; Update the original door record through D.
81:ECFD   8   8   LDA #$04
81:ECFF   8   8   STA $01           ; Advance to phase four.
81:ED01   8   8   JSR $E8CB         ; Reuse the first door setup.
81:ED04   8   8   JSL $8280B4
81:ED08   8   8   RTS
```

### 88:D6A4

Actor $66, scene transition at player X $0BB8.

```asm
; Source    M   X   Instruction       Interpretation
88:D6A4   8   8   REP #$20
88:D6A6  16   8   LDA $0BAD
88:D6A9  16   8   CMP #$0BB8
88:D6AC  16   8   SEP #$20
88:D6AE   8   8   BCC $88:D6FC      ; Skip preparation below the threshold.
88:D6B0   8   8   LDA #$26
88:D6B2   8   8   JSL $8087A2
88:D6B6   8   8   JSL $849FE6
88:D6BA   8   8   LDA #$04
88:D6BC   8   8   STA $03
88:D6BE   8   8   STA $1F31         ; Initially write four to $1F31, $1F3B and $1F49.
88:D6C1   8   8   STA $1F3B
88:D6C4   8   8   STA $1F49
88:D6C7   8   8   STZ $0BDB         ; Select the base weapon.
88:D6CA   8   8   LDA #$04
88:D6CC   8   8   STA $1F12
88:D6CF   8   8   LDA #$03
88:D6D1   8   8   STA $0C0F         ; Set a three-shot limit.
88:D6D4   8   8   LDX #$30
88:D6D6   8   8   LDY #$40
88:D6D8   8   8   JSL $828000
88:D6DC   8   8   JSL $84A2A7       ; The reset now clears $1F31 alone among those three scene bytes. Zero equipment bypasses its conditional call.
88:D6E0   8   8   LDA #$01
88:D6E2   8   8   STA $0BB6         ; Continue with one in $0BB6.
88:D6E5   8   8   REP #$10          ; Explicitly widen indexes after the reset.
88:D6E7   8  16   LDY #$0100
88:D6EA   8  16   JSL $828011
88:D6EE   8  16   LDX #$0B38
88:D6F1   8  16   STX $1E5E         ; Write the word $0B38 to $1E5E.
88:D6F4   8  16   SEP #$10
```

### 87:C0D6

Additional contact-gated caller.

```asm
; Source    M   X   Instruction       Interpretation
87:C0D6   8   8   LDA $2C
87:C0D8   8   8   BEQ $87:C100      ; A zero contact byte skips both resets.
87:C0DA   8   8   LDA #$02
87:C0DC   8   8   STA $02
87:C0DE   8   8   STA $0C0C
87:C0E1   8   8   LDA #$02
87:C0E3   8   8   STA $1F81
87:C0E6   8   8   JSL $849FF2
87:C0EA   8   8   JSR $C35F         ; The local clear protects the current direct page.
87:C0ED   8   8   JSL $84A28B       ; Clear the enemy projectile pool.
87:C0F1   8   8   JSL $84A2A7       ; The shared selective reset leaves D on the current actor.
87:C0F5   8   8   INC $1F41         ; Increment $1F41 and save the actor Y word in +$33.
87:C0F8   8   8   REP #$20
87:C0FA  16   8   LDA $08
87:C0FC  16   8   STA $33
87:C0FE  16   8   SEP #$20
87:C100   8   8   JMP $C242
```

### 87:CCE6

Additional caller in capsule acquisition.

```asm
; Source    M   X   Instruction       Interpretation
87:CCE6  16   8   SEP #$20
87:CCE8   8   8   LDA #$14
87:CCEA   8   8   STA $33
87:CCEC   8   8   STA $1F48
87:CCEF   8   8   STA $1F31         ; Write $14 to $1F31 during scene setup.
87:CCF2   8   8   STZ $0BDB         ; Set equipment to zero.
87:CCF5   8   8   LDA #$04
87:CCF7   8   8   STA $1F12
87:CCFA   8   8   LDA #$03
87:CCFC   8   8   STA $0C0F         ; Replace the shot cap with three.
87:CCFF   8   8   LDX #$30
87:CD01   8   8   LDY #$40
87:CD03   8   8   JSL $828000
87:CD07   8   8   REP #$10
87:CD09   8  16   LDY #$0100
87:CD0C   8  16   JSL $828011
87:CD10   8  16   SEP #$10          ; Return to narrow indexes.
87:CD12   8   8   JSL $84A2A7       ; The selective reset clears the new $1F31 value. $1F48 retains its independent $14 write.
87:CD16   8   8   LDA #$4B
87:CD18   8   8   JSL $8088A2
87:CD1C   8   8   JSL $849FE6       ; Proceed into player lock.
87:CD20   8   8   STZ $0C16         ; Then clear $0C16 locally.
87:CD23   8   8   RTS
```

### 84:A187

Unconditional primary actor reset.

```asm
; Source    M   X   Instruction       Interpretation
84:A187   8   8   REP #$30
84:A189  16  16   LDX #$0E68
84:A18C  16  16   STZ $0000,X       ; Clear four words per actor.
84:A18F  16  16   STZ $0002,X
84:A192  16  16   STZ $0027,X       ; This pass additionally clears the unaligned pair +$27 and +$28.
84:A195  16  16   STZ $000E,X
84:A198  16  16   TXA
84:A199  16  16   CLC
84:A19A  16  16   ADC #$0040
84:A19D  16  16   TAX
84:A19E  16  16   CMP #$1228        ; Process fifteen records before $1228.
84:A1A1  16  16   BCC $84:A18C
84:A1A3  16  16   SEP #$30
84:A1A5   8   8   RTL
```

### 84:A1A6

Primary actor reset with one ID exception.

```asm
; Source    M   X   Instruction       Interpretation
84:A1A6   8   8   REP #$30
84:A1A8  16  16   LDX #$0E68        ; Start at the same actor pool.
84:A1AB  16  16   LDA $000A,X
84:A1AE  16  16   AND #$00FF
84:A1B1  16  16   CMP #$0048
84:A1B4  16  16   BEQ $84:A1C2      ; An ID of $48 skips all four stores, independent of the parameter.
84:A1B6  16  16   STZ $0000,X
84:A1B9  16  16   STZ $0002,X
84:A1BC  16  16   STZ $0027,X
84:A1BF  16  16   STZ $000E,X
84:A1C2  16  16   TXA
84:A1C3  16  16   CLC
84:A1C4  16  16   ADC #$0040
84:A1C7  16  16   TAX
84:A1C8  16  16   CMP #$1228        ; Stop before the weapon pool.
84:A1CB  16  16   BCC $84:A1AB
84:A1CD  16  16   SEP #$30
84:A1CF   8   8   RTL
```

### 84:A26F

Reset a separate sixteen-record pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A26F   8   8   REP #$30
84:A271  16  16   LDX #$1628        ; Start at $1628.
84:A274  16  16   STZ $0000,X
84:A277  16  16   STZ $0002,X
84:A27A  16  16   STZ $000E,X       ; Clear the third word at +$0E.
84:A27D  16  16   TXA
84:A27E  16  16   CLC
84:A27F  16  16   ADC #$0030        ; Advance by $30 bytes.
84:A282  16  16   TAX
84:A283  16  16   CMP #$1928        ; The $1928 family is beyond the end.
84:A286  16  16   BCC $84:A274
84:A288  16  16   SEP #$30
84:A28A   8   8   RTL
```

### 84:A28B

Reset all eight enemy projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
84:A28B   8   8   REP #$30
84:A28D  16  16   LDX #$1428        ; Start at the exclusive end of the weapon pool.
84:A290  16  16   STZ $0000,X
84:A293  16  16   STZ $0002,X
84:A296  16  16   STZ $000E,X       ; Each slot loses the same three words as an ordinary weapon.
84:A299  16  16   TXA
84:A29A  16  16   CLC
84:A29B  16  16   ADC #$0040
84:A29E  16  16   TAX
84:A29F  16  16   CMP #$1628        ; Stop before $1628. No ID is exempt.
84:A2A2  16  16   BCC $84:A290
84:A2A4  16  16   SEP #$30
84:A2A6   8   8   RTL
```

### 87:C35F

Caller-local primary actor reset.

```asm
; Source    M   X   Instruction       Interpretation
87:C35F   8   8   REP #$30
87:C361  16  16   LDX #$0E68
87:C364  16  16   TDC               ; Save the active D address.
87:C365  16  16   STA $0000
87:C368  16  16   CPX $0000
87:C36B  16  16   BEQ $87:C379      ; The one protected record is selected by address instead of ID.
87:C36D  16  16   STZ $0000,X
87:C370  16  16   STZ $0002,X
87:C373  16  16   STZ $0027,X
87:C376  16  16   STZ $000E,X
87:C379  16  16   TXA
87:C37A  16  16   CLC
87:C37B  16  16   ADC #$0040
87:C37E  16  16   TAX
87:C37F  16  16   CMP #$1228        ; Use the normal actor pool end.
87:C382  16  16   BCC $87:C364
87:C384  16  16   SEP #$30          ; Return to both narrow widths.
87:C386   8   8   RTS
```

### 80:D233

Select the player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13         ; Read the filter written by the two door paths.
80:D236   8   8   BEQ $80:D23D      ; Zero chooses the ordinary scan.
80:D238   8   8   JSR $D410         ; Nonzero chooses the restricted scan.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Ordinary weapon scan call.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Dispatch every occupied slot.
```

### 80:D3F3

Scan weapons at the same bases as the first reset loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Set D from $1228.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Unlike reset, the live pass checks occupancy.
80:D3FF   8   8   JSR $D439
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40.
80:D408  16   8   CMP #$1428        ; Stop before $1428.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Filtered weapon scan prefix.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; A positive active byte skips the weapon routine. A newly allocated cart record normally has value one.
80:D41E   8   8   JSR $D443         ; Only a negative byte enters the shared ID dispatch here.
80:D421   8   8   BRA $80:D42B
```

### 80:D439

Resolve the first exemption in its own dispatch pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E
80:D449   8   8   LDA $0A           ; Double the one-byte ID.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Index $80:F6A5. ID $1B uses offset $36.
```

### 80:F768

Weapon $1B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F768   8   8   JSL $81A751       ; Long call to the cart-linked weapon.
80:F76C   8   8   RTS
```

### 81:A751

Dispatch the retained weapon.

```asm
; Source    M   X   Instruction       Interpretation
81:A751   8   8   LDX $01
81:A753   8   8   JMP ($A756,X)     ; Five bank $81 words. All four nonzero offsets share one target.
```

### 81:A760

Initialize the cart attack proxy.

```asm
; Source    M   X   Instruction       Interpretation
81:A760   8   8   LDA #$02
81:A762   8   8   STA $01           ; Select phase two.
81:A764   8   8   STZ $30           ; Clear the collision gate.
81:A766   8   8   LDA #$36
81:A768   8   8   STA $20
81:A76A   8   8   LDA #$C0
81:A76C   8   8   STA $21           ; Finish composing descriptor $C036 from two byte stores, then fall into parent following.
```

### 81:A76E

Read the parent record before validating it.

```asm
; Source    M   X   Instruction       Interpretation
81:A76E   8   8   REP #$30
81:A770  16  16   LDX $0C           ; Use the saved 16-bit low-WRAM address, not an ID.
81:A772  16  16   LDA $0005,X
81:A775  16  16   STA $05           ; Copy X, then Y and horizontal speed.
81:A777  16  16   LDA $0008,X
81:A77A  16  16   STA $08
81:A77C  16  16   LDA $001A,X
81:A77F  16  16   STA $1A
81:A781  16  16   SEP #$20
81:A783   8  16   LDA $0011,X
81:A786   8  16   STA $11           ; Copy the parent attributes.
81:A788   8  16   LDA $000A,X
81:A78B   8  16   CMP #$2B
81:A78D   8  16   BNE $81:A794      ; Wrong parent ID releases this slot.
81:A78F   8  16   LDA $0000,X
81:A792   8  16   BNE $81:A798      ; Only a still-occupied $2B record survives.
81:A794   8  16   JML $8283A3       ; The ordinary large-slot release is separate from the selective reset.
```

### 81:A798

Cart is still active.

```asm
; Source    M   X   Instruction       Interpretation
81:A798   8  16   RTL               ; Return with the link and attack record intact. X is still wide.
```

### 80:D556

Resolve the cart in the primary actor pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Primary ID $2B selects $80:F949.
```

### 80:FA9E

Primary actor $2B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA9E   8   8   JSL $8897BA       ; Enter the cart controller.
80:FAA2   8   8   RTS
```

### 88:97BA

Cart phase selector.

```asm
; Source    M   X   Instruction       Interpretation
88:97BA   8   8   LDX $01
88:97BC   8   8   JMP ($97BF,X)     ; Offset two selects the active controller.
```

### 88:97F7

Cart activity check.

```asm
; Source    M   X   Instruction       Interpretation
88:97F7   8   8   JSL $82806E
88:97FB   8   8   BCC $88:9801      ; Carry clear continues to the active step.
88:97FD   8   8   JML $828387       ; Otherwise use common retirement.
```

### 88:9801

Update contact before choosing the cart attack.

```asm
; Source    M   X   Instruction       Interpretation
88:9801   8   8   LDA $2C
88:9803   8   8   STA $38           ; Keep the old contact byte.
88:9805   8   8   LDA #$80
88:9807   8   8   STA $2C           ; Start a fresh contact calculation.
88:9809   8   8   LDA $11
88:980B   8   8   AND #$3F
88:980D   8   8   ORA $33
88:980F   8   8   STA $11
88:9811   8   8   JSR $9A97
88:9814   8   8   JSL $82D7D0       ; Evaluate contact before dispatch.
88:9818   8   8   LDX $02
88:981A   8   8   JSR ($988B,X)     ; Offset zero enters the first rider check.
```

### 88:9895

First cart contact requests the retained attack.

```asm
; Source    M   X   Instruction       Interpretation
88:9895   8   8   LDA $2C
88:9897   8   8   LSR A
88:9898   8   8   BCC $88:98B5      ; Only bit zero set permits the request.
88:989A   8   8   LDA #$02
88:989C   8   8   STA $02           ; Advance to offset two before requesting the attack.
88:989E   8   8   REP #$20
88:98A0  16   8   LDA #$0100
88:98A3  16   8   BIT $32
88:98A5  16   8   BVS $88:98AA
88:98A7  16   8   LDA #$FF00
88:98AA  16   8   STA $1A           ; Store signed horizontal speed.
88:98AC  16   8   STZ $1C
88:98AE  16   8   STZ $1E
88:98B0  16   8   SEP #$20
88:98B2   8   8   JSR $9BC5         ; Request a weapon slot after returning to M8.
88:98B5   8   8   RTS
```

### 88:9BC5

Cart attack allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:9BC5   8   8   JSL $82833E       ; The search returns M8, X16. The exhaustion branch does not abort.
```

### 82:833E

Find a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228
82:8343  16  16   LDA $0000,X       ; Both occupancy and phase must be zero.
82:8346  16  16   BEQ $82:833B      ; Success leaves X on that record.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The exhausted loop ends with X and A16 equal to $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Replace only low A with one. The hidden high byte stays $14.
82:8357   8  16   RTL
```

### 82:833B

Successful search.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing X.
82:833D   8  16   RTL
```

### 88:9BC9

Store the parent address in the attack record.

```asm
; Source    M   X   Instruction       Interpretation
88:9BC9   8  16   BEQ $88:9BD0      ; Success skips the fallback.
88:9BCB   8  16   TXA               ; Exhaustion copies only X low $28 into A8.
88:9BCC   8  16   SEC
88:9BCD   8  16   SBC #$40          ; A byte subtraction gives $E8. There is no borrow propagation into the hidden accumulator byte.
88:9BCF   8  16   TAX               ; A wide TAX thus predicts $14E8 on exhaustion, inside the enemy projectile pool. This is a static register trace.
88:9BD0   8  16   INC $0000,X       ; Increment occupancy rather than assigning a fixed value.
88:9BD3   8  16   LDA #$1B
88:9BD5   8  16   STA $000A,X       ; Write ID $1B.
88:9BD8   8  16   REP #$20
88:9BDA  16  16   TDC
88:9BDB  16  16   STA $000C,X       ; Store the cart direct page in the record link.
88:9BDE  16  16   SEP #$30          ; Restore both narrow widths.
88:9BE0   8   8   RTS
```

### 80:D450

Scan the twelve small player effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D450   8   8   REP #$20
80:D452  16   8   LDA #$0C98        ; The second reset loop starts here.
80:D455  16   8   TCD
80:D456  16   8   SEP #$30
80:D458   8   8   LDA $00
80:D45A   8   8   BEQ $80:D45F
80:D45C   8   8   JSR $D496         ; Run occupied records.
80:D45F   8   8   REP #$21
80:D461  16   8   TDC
80:D462  16   8   ADC #$0020
80:D465  16   8   CMP #$0E18        ; Stop at $0E18.
80:D468  16   8   BCC $80:D455
80:D46A  16   8   SEP #$30
80:D46C   8   8   RTS
```

### 80:D46D

Restricted small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D46D   8   8   REP #$20
80:D46F  16   8   LDA #$0C98
80:D472  16   8   TCD
80:D473  16   8   SEP #$30
80:D475   8   8   LDA $00
80:D477   8   8   BEQ $80:D488
80:D479   8   8   BPL $80:D480      ; Only negative active bytes reach the handler. A successful charge particle starts at $FF.
80:D47B   8   8   JSR $D496         ; Enter the same small-effect dispatch.
80:D47E   8   8   BRA $80:D488
```

### 80:D496

Resolve the second exemption.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E
80:D49C   8   8   LDA $0A           ; Read the slot ID and double it.
80:D49E   8   8   ASL A
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; ID $01 uses the word at $80:F779 in this separate pool.
```

### 80:F784

Small-effect $01 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F784   8   8   JSL $81A1B5       ; Enter the charge particle handler.
80:F788   8   8   RTS
```

### 81:9875

Player requests the charge effect.

```asm
; Source    M   X   Instruction       Interpretation
81:9875   8   8   LDA #$03
81:9877   8   8   STA $5B
81:9879   8   8   STA $5A           ; Set the two selectors before the allocation attempt.
81:987B   8   8   STZ $82
81:987D   8   8   JSR $9E34         ; Call the player-effect factory.
```

### 81:9E34

Allocate a small player effect.

```asm
; Source    M   X   Instruction       Interpretation
81:9E34   8   8   JSL $8282ED       ; Return a wide index and a success Z flag.
```

### 82:82ED

Find a free small-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30
82:82EF  16  16   LDX #$0C98
82:82F2  16  16   LDA $0000,X       ; Check the same two-byte occupancy and phase word.
82:82F5  16  16   BEQ $82:833B      ; Share the successful return with weapon allocation.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18        ; Stop at the same exclusive bound as the reset.
82:8300  16  16   BCC $82:82F2
82:8302  16  16   SEP #$20
82:8304   8  16   LDA #$01          ; Return nonzero on exhaustion.
82:8306   8  16   RTL
```

### 81:9E38

Mark a charge particle for both live passes.

```asm
; Source    M   X   Instruction       Interpretation
81:9E38   8  16   BNE $81:9E42      ; Exhaustion skips slot writes.
81:9E3A   8  16   DEC $0000,X       ; Decrement zero into $FF.
81:9E3D   8  16   LDA #$01
81:9E3F   8  16   STA $000A,X       ; Set ID one.
81:9E42   8  16   SEP #$10          ; Restore narrow indexes.
81:9E44   8   8   RTS
```

### 81:A1B5

The exempt charge effect still has a lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
81:A1B5   8   8   LDX $01
81:A1B7   8   8   BNE $81:A1CF      ; An initialized slot bypasses setup.
81:A1B9   8   8   INC $01
81:A1BB   8   8   STZ $18
81:A1BD   8   8   LDA #$02
81:A1BF   8   8   STA $12
81:A1C1   8   8   LDA #$6F
81:A1C3   8   8   STA $16
81:A1C5   8   8   STZ $11
81:A1C7   8   8   STZ $10
81:A1C9   8   8   LDA #$00
81:A1CB   8   8   JSL $848F07
81:A1CF   8   8   LDA $0C00         ; Read the live player charge phase. The shared reset does not clear $0C00.
81:A1D2   8   8   BNE $81:A1D8      ; A nonzero phase keeps the effect.
81:A1D4   8   8   JML $828398       ; Zero takes the small-slot release path.
```

### 81:A1D8

Advance the retained effect according to player state.

```asm
; Source    M   X   Instruction       Interpretation
81:A1D8   8   8   LDX #$70
81:A1DA   8   8   LDA $0BFF
81:A1DD   8   8   CMP #$50
81:A1DF   8   8   BEQ $81:A1F9      ; Countdown $50 selects a stage regardless of armor.
81:A1E1   8   8   LDA $1F99
81:A1E4   8   8   BIT #$02
81:A1E6   8   8   BEQ $81:A1FF      ; The next transition requires armor bit one.
81:A1E8   8   8   LDX #$71
81:A1EA   8   8   LDA $0BFF
81:A1ED   8   8   CMP #$01
81:A1EF   8   8   BNE $81:A1FF      ; Only countdown one takes the upgraded step.
81:A1F1   8   8   STX $16
81:A1F3   8   8   LDA #$06
81:A1F5   8   8   TSB $10
81:A1F7   8   8   BRA $81:A1FF
```

### 81:A1F9

Intermediate transition.

```asm
; Source    M   X   Instruction       Interpretation
81:A1F9   8   8   STX $16           ; Store the intermediate selector.
81:A1FB   8   8   LDA #$04
81:A1FD   8   8   TSB $10
```

### 81:A1FF

Follow player position while charged.

```asm
; Source    M   X   Instruction       Interpretation
81:A1FF   8   8   REP #$20
81:A201  16   8   LDA $0BAD
81:A204  16   8   STA $05           ; Use player X.
81:A206  16   8   LDA $0BB0
81:A209  16   8   STA $08           ; Use player Y.
81:A20B  16   8   SEP #$20
81:A20D   8   8   LDA $0BB9
81:A210   8   8   AND #$70
81:A212   8   8   ORA $10
81:A214   8   8   STA $11
81:A216   8   8   JSL $848EEA       ; Advance timing.
81:A21A   8   8   JML $8280B4       ; Tail-call the camera test.
```

### 80:D240

Select the small player-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D240   8   8   LDX $1F13
80:D243   8   8   BEQ $80:D24A      ; Filter zero selects the ordinary pass.
80:D245   8   8   JSR $D46D         ; A nonzero filter selects the restricted pass.
80:D248   8   8   BRA $80:D24D
```

### 80:D24A

Ordinary small-effect call.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450         ; Scan all occupied player effects.
```

### 81:99C8

Shoulder-switch early exit.

```asm
; Source    M   X   Instruction       Interpretation
81:99C8   8   8   RTS               ; A failed gate leaves the weapon unchanged.
```

### 81:99C9

Two cleared bytes gate shoulder switching.

```asm
; Source    M   X   Instruction       Interpretation
81:99C9   8   8   LDA $1F23
81:99CC   8   8   BNE $81:99C8
81:99CE   8   8   LDA $35
81:99D0   8   8   BNE $81:99C8      ; Reject if total shot ownership remains nonzero.
81:99D2   8   8   LDA $1F31
81:99D5   8   8   BNE $81:99C8      ; The reset also clears this second veto, but the surrounding state tests still apply.
81:99D7   8   8   LDA $02
81:99D9   8   8   CMP #$18
81:99DB   8   8   BEQ $81:99C8
81:99DD   8   8   CMP #$42
81:99DF   8   8   BEQ $81:99C8
```

### 81:97C8

Charged-shot ownership limits a new charge.

```asm
; Source    M   X   Instruction       Interpretation
81:97C8   8   8   LDA $7D
81:97CA   8   8   BNE $81:97F8      ; Zero ownership allows the health check.
81:97CC   8   8   LDA $27
81:97CE   8   8   BEQ $81:97F8
```

### 81:94BF

Player +$63 affects a provisional weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE      ; A nonzero +$63 skips this special substitution.
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; Provisional ID $06 also requires +$55 set and prior ID zero.
```

### 81:A0E0

Player +$8D is checked separately from charged ownership.

```asm
; Source    M   X   Instruction       Interpretation
81:A0E0   8   8   LDA $8D
81:A0E2   8   8   BNE $81:A109      ; A nonzero value exits.
81:A0E4   8   8   LDA $7D
81:A0E6   8   8   BNE $81:A109      ; The charged count is an independent veto.
81:A0E8   8   8   LDA $33
81:A0EA   8   8   BNE $81:A109
81:A0EC   8   8   LDA $27
81:A0EE   8   8   CMP #$20
81:A0F0   8   8   BNE $81:A109
81:A0F2   8   8   LDA $1F7E         ; Further checks include equipment, health and the learned special attack bit.
81:A0F5   8   8   AND #$80
```

### 83:8DBF

Owner of the +$8D count.

```asm
; Source    M   X   Instruction       Interpretation
83:8DBF   8   8   LDA #$02
83:8DC1   8   8   STA $01
83:8DC3   8   8   STA $30
83:8DC5   8   8   INC $0C35         ; This init path increments $0C35.
```

### 83:8E92

Matching projectile retirement.

```asm
; Source    M   X   Instruction       Interpretation
83:8E92   8   8   DEC $0C35         ; Decrement $0C35.
83:8E95   8   8   DEC $0BDD         ; Total shot ownership is separately decremented.
83:8E98   8   8   JSL $8283A3
83:8E9C   8   8   RTS
```

### 83:9B88

Separate charged weapon latches.

```asm
; Source    M   X   Instruction       Interpretation
83:9B88   8   8   LDA #$02
83:9B8A   8   8   STA $01
83:9B8C   8   8   STA $30
83:9B8E   8   8   STA $0C31         ; Write two to $0C31.
83:9B91   8   8   STA $0C32         ; Also set the neighboring byte. The global reset clears only the first of this pair.
83:9B94   8   8   INC $0C25         ; Count charged ownership.
83:9B97   8   8   INC $0C0F
```

### 83:9BB9

Ordinary retirement bookkeeping.

```asm
; Source    M   X   Instruction       Interpretation
83:9BB9   8   8   STZ $0C31         ; Clear $0C31 locally.
83:9BBC   8   8   DEC $0BDD
83:9BBF   8   8   DEC $0C25
83:9BC2   8   8   DEC $0C0F         ; This path also decrements the cap, which the bulk reset does not do.
```

### 83:9C66

Set the other charged weapon latch.

```asm
; Source    M   X   Instruction       Interpretation
83:9C66   8   8   LDA #$02
83:9C68   8   8   STA $01
83:9C6A   8   8   LDA #$FF
83:9C6C   8   8   STA $10
83:9C6E   8   8   STA $0C30         ; Write $FF to $0C30.
```

### 83:9D81

End the weapon latch.

```asm
; Source    M   X   Instruction       Interpretation
83:9D81   8   8   STZ $0C30         ; Reset $0C30 before local slot release.
83:9D84   8   8   JSL $8283A3
83:9D88   8   8   RTS
```

### 84:9B12

Observe the two independent body-contact gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero $0C32 can still divert this test after the bulk reset.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; A nonzero $0C30 has the same effect.
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; Only after both tests reach the direct player contact call.
84:9B23   8  16   BCC $84:9B3E
```

## Sources

- `docs/parity/native-code/x1/x1-boss-door.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-actor-metal-wing.md`
- `docs/parity/native-code/x1/x1-service-819e34.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/x1-charge-admission.md`
- `tools/parity/extract_x1_capsule_player.py`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/PlayerWeaponPolicy.cs`
- `XSharp/Engine/Entities/Objects/X1CapsulePlayerScene.cs`
- `XSharp.Tests/PlayerWeaponPolicyTests.cs`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharp.Tests/MineCartCombatTests.cs`
- `XSharp/Engine/Players/NativeChargeParticles.cs`

## Open questions

- Static analysis of the local image. No emulator, timing capture or host tests were run. The direct call scan cannot exclude indirect entries.
- The conditional service call is traced for status restoration and register behavior only. Its resource data is outside this review.
- The cart fallback predicts a write to $14E8 on an exhausted weapon pool under binary arithmetic and the observed width transitions. Its occurrence in play and the state of that enemy projectile slot are unverified. None of the direct reset callers relies on the incidental return flags.
