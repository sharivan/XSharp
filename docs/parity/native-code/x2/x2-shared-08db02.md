# X2 — Strike Chain damage rows, repeated contact and a surviving target

X2 USA, $08:DB02 at headerless file offset $045B02. The ordinary and charged hooks subtract 5 and 1 from row three, or 20 and 5 from row one. Each charged overlap can be paid and followed by movement within the same scheduler pass. A returning hook crosses Sole Solar on seven consecutive hits, leaving one HP. The stage 02 weather switch takes eight hits on extension and five more on return.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver direct page | +$0E | 1 | Nonzero eligibility required by the weapon scan. | `08:D7A8` |
| Receiver direct page | +$27 | 1 | Low HP plus the transient numeric-hit flag. | `03:C7C5`, `04:98E9`, `08:D7A0`, `08:DAFD`, `08:DB09`, `08:DB28`, `08:DB36` |
| Receiver direct page | +$28 | 1 | ID-independent response row. Two unrelated receivers install one. | `03:C7CD`, `04:98FE`, `08:DAB2` |
| Receiver direct page | +$30 | 1 | Receiver-side veto, independent of the weapon gate. | `08:D7A4` |
| Weapon in X | +$01 | 1 | A surviving numeric hit selects eight. Lethal selects six. Reflection selects four. | `08:DB13`, `08:DB31`, `08:DB82` |
| Weapon in X | +$30 | 1 | A raised bit can block the next receiver in the same scan. | `08:D7B6`, `08:DB23`, `08:DB93` |
| Strike Chain direct page | +$3F | 1 | Saved charged phase is rewritten after each live phase dispatch. | `01:A870`, `01:A746` |
| Low WRAM | $1FC4 | 2 | The weapon energy balance receives both hooks’ payments. | `01:9A21`, `01:A894` |
| ROM bank $06 | $F416 | 1 | 20 ordinary, row one. | `08:DAD4`, `08:DB02` |
| ROM bank $06 | $F41F | 1 | 5 charged, row one. | `08:DAD4`, `08:DB02` |
| ROM bank $06 | $F4D4 | 1 | 5 ordinary, row three. | `08:DAD4`, `08:DB02` |
| ROM bank $06 | $F4DD | 1 | 1 charged, row three. | `08:DAD4`, `08:DB02` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Original overlap. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Response directory. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Auxiliary response request. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Surviving contact request. |
| `00:CF01` | `A0 D0` | `00` | `00:D0A0` | `00:CF00` | Normal late slot scan. |
| `01:9A0C` | `BA E2 08` | encoded | `08:E2BA` | `01:9A0B` | Adjust the ordinary cost. |
| `01:A869` | `F5 DF 08` | encoded | `08:DFF5` | `01:A868` | Charged item request. |
| `01:A87F` | `BA E2 08` | encoded | `08:E2BA` | `01:A87E` | Adjust the charged cost. |
| `01:A89A` | `33 A7` | `01` | `01:A733` | `01:A899` | Active charged processing. |
| `01:A7E6` | `3A 9C` | `01` | `01:9C3A` | `01:A7E5` | Attachment scan. |
| `01:A7F0` | `E3 D9 00` | encoded | `00:D9E3` | `01:A7EF` | Horizontal step. |
| `01:A7F4` | `6C 9B` | `01` | `01:9B6C` | `01:A7F3` | Gun crossing. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Row zero reflection word for control only. |
| `01:A75B` | `65 A7` | `01` | `01:A765` | `01:A741` | Setup phase. |
| `01:A75D` | `A2 A7` | `01` | `01:A7A2` | `01:A741` | Extension phase. |
| `01:A75F` | `E5 A7` | `01` | `01:A7E5` | `01:A741` | Return phase. |
| `01:A761` | `FD A7` | `01` | `01:A7FD` | `01:A741` | Pull phase. |
| `01:A763` | `48 A8` | `01` | `01:A848` | `01:A741` | Carry phase. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F3A4` | `0373A4` | `08:DAB9` | 1 | 2 | 2 | 2 | Controlled row zero directory word. |
| `06:F3A6` | `0373A6` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 2. Tiranos and switch directory word. |
| `06:F3AA` | `0373AA` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 6. Laser, Refleczer and Sole Solar directory word. |
| `06:F462` | `037462` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 190. Ordinary column on the isolated reflection control. |
| `06:F416` | `037416` | `08:DB02` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 114. Row one ordinary subtraction. |
| `06:F41F` | `03741F` | `08:DB02` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 123. Row one charged subtraction. |
| `06:F4D4` | `0374D4` | `08:DB02` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 304. Row three ordinary subtraction. |
| `06:F4DD` | `0374DD` | `08:DB02` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 313. Row three charged subtraction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:C7C3

Stage 08 marker 8. Tiranos before the patrol.

```asm
; Source    M   X   Instruction       Interpretation
03:C7C3   8   8   LDA #$0A
03:C7C5   8   8   STA $27           ; Ten HP.
03:C7C7   8   8   LDA #$02
03:C7C9   8   8   STA $26           ; Contact power two is unrelated to incoming damage.
03:C7CB   8   8   LDA #$01
03:C7CD   8   8   STA $28           ; Override the default with response row one.
```

### 04:98E7

Stage 02 marker 8. The weather switch is a separate high-HP receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:98E7   8   8   LDA #$40
04:98E9   8   8   STA $27           ; Sixty-four HP.
04:98EB   8   8   LDA #$04
04:98ED   8   8   STA $12
04:98EF   8   8   REP #$20
04:98F1  16   8   STZ $1A
04:98F3  16   8   STZ $1C
04:98F5  16   8   LDA #$C8B9
04:98F8  16   8   STA $20           ; The switch supplies a different hit record from Tiranos.
04:98FA  16   8   SEP #$20
04:98FC   8   8   LDA #$01
04:98FE   8   8   STA $28           ; Select the same row one.
```

### 08:D79A

D on the receiver, DBR $06. Independent forks change one byte at the first proven ordinary overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Widen both indexes and clear V. A is still byte sized.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Strip the previous high HP flag before looking again.
08:D7A2   8  16   BEQ $08:D7D0      ; Raw $80 is empty.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero receiver gate also stops the scan.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; This path requires a nonzero eligibility byte.
08:D7AC   8  16   LDX #$10D8        ; The controlled hook is at the first address.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Its own +$30 can veto the same geometry.
08:D7BB   8  16   JSL $08D865       ; Run the original shape test.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Carry set enters row lookup.
```

### 08:DA9B

Keep the word index X on the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Publish the slot pointer.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Keep the low ID byte.
08:DAA6  16  16   STA $0000         ; Record decimal 12 or 21.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Both skip the special ID seven link.
```

### 08:DAB2

Directory words are relative to DB:$F3A4. The second read uses byte A and word Y.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; Read response row from the receiver.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double it for a word directory.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; $06:F3A6 holds $0066 for row one. $06:F3AA holds $0124 for row three.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID, with no scaling.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20          ; Narrow A while Y retains the entire displacement.
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default feedback result is positive.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read $06:F416 or $06:F41F on row one and $06:F4D4 or $06:F4DD on row three.
08:DAD7   8  16   BPL $08:DAE7      ; All four values are numeric. A separate row zero control reads $80.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F          ; The high-bit handler uses offset zero for that control.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; The word at $08:DB79 dispatches reflection.
```

### 08:DAE2

Special response bypasses subtraction.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE2   8  16   LDX $0000         ; Restore X to the weapon.
08:DAE5   8  16   BRA $08:DB38      ; Resume feedback without changing low HP.
```

### 08:DB7D

Row zero control only. The hook receives reflection instead of a numeric subtraction.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the slot pointer.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Select routine four.
08:DB85   8  16   STZ $0002,X       ; Clear the nested phase.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; Raise the gate.
08:DB96   8  16   STZ $0004         ; No numeric hit result.
08:DB99   8  16   INC $0005         ; Set the auxiliary flag.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:DAFD

Numeric path. A remains eight bits through both HP tests.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Keep the low seven bits of HP.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the same response byte read at $08:DAD4.
08:DB05   8  16   BMI $08:DB28      ; An ordinary five against four HP takes the negative branch.
08:DB07   8  16   BEQ $08:DB28      ; A last point against one HP reaches the same lethal code through Z.
08:DB09   8  16   STA $27           ; Only a positive remainder is stored here.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Routine eight for a surviving receiver.
08:DB16   8  16   STZ $0002,X       ; Zero the current phase but leave charged +$3F intact.
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; Close this shot to a later receiver in the same scan.
08:DB26   8  16   BRA $08:DB34      ; Join the high-bit write.
```

### 08:DB28

Lethal and shared tails.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear low HP on both underflow and equality.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Negative feedback selects the laser defeat path.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Routine six leaves the phase and response gate alone.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark this hit. A new call at $08:D79A consumes the flag.
```

### 00:CEF1

At the end of the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF1   8   8   LDA $1F35         ; Read the late weapon request.
00:CEF4   8   8   BEQ $00:CF10      ; A zero request skips this pass.
00:CEF6   8   8   LDA $1F25
00:CEF9   8   8   BEQ $00:CF00      ; Normal mode reaches $00:CF00 in all scored contacts.
```

### 00:CF00

Late weapon call.

```asm
; Source    M   X   Instruction       Interpretation
00:CF00   8   8   JSR $D0A0         ; Dispatch the same slot after the actor has committed a selector.
```

### 01:99F9

The lethal regular entry.

```asm
; Source    M   X   Instruction       Interpretation
01:99F9   8   8   LDA #$02
01:99FB   8   8   STA $01           ; Reactivate the shot for a later pass.
01:99FD   8   8   BRA $01:9A03      ; Go to payment without taking another movement step.
```

### 01:99FF

Other ordinary impacts request cleanup before paying.

```asm
; Source    M   X   Instruction       Interpretation
01:99FF   8   8   LDA #$0A
01:9A01   8   8   STA $01           ; The weather switch retains 44 HP. Its regular hit ends the shot.
01:9A03   8   8   REP #$20
01:9A05  16   8   LDA #$0080        ; Prepare an energy cost of 128.
01:9A08  16   8   STA $0000
01:9A0B  16   8   JSL $08E2BA       ; Apply the armor rule before subtraction.
01:9A0F  16   8   LDA $1FC4
01:9A12  16   8   AND #$3FFF
01:9A15  16   8   SEC
01:9A16  16   8   SBC $0000
01:9A19  16   8   BPL $01:9A1E      ; The prepared balance covers this hit.
```

### 01:9A1E

Regular payment with enough energy.

```asm
; Source    M   X   Instruction       Interpretation
01:9A1E  16   8   ORA #$C000
01:9A21  16   8   STA $1FC4         ; The observed balance goes from $DB80 to $DB00.
01:9A24  16   8   SEP #$20
```

### 01:A866

Charged recovery in the late pass.

```asm
; Source    M   X   Instruction       Interpretation
01:A866   8   8   LDA #$07          ; Routine six alone requests a row-seven item roll.
01:A868   8   8   JSL $08DFF5
01:A86C   8   8   LDA #$02          ; Select routine two for all three charged impacts.
01:A86E   8   8   STA $01
01:A870   8   8   LDA $3F           ; Load the saved phase, including four on return and six when anchored.
01:A872   8   8   STA $02
01:A874   8   8   STZ $30           ; Reopen the shot before the next receiver pass.
01:A876   8   8   REP #$20
01:A878  16   8   LDA #$0010        ; The prepared armor-free player pays sixteen per charged impact.
01:A87B  16   8   STA $0000
01:A87E  16   8   JSL $08E2BA
01:A882  16   8   LDA $1FC4
01:A885  16   8   AND #$3FFF
01:A888  16   8   SEC
01:A889  16   8   SBC $0000         ; This subtraction is energy. HP has already changed.
01:A88C  16   8   BPL $01:A891
```

### 01:A891

Charged payment with enough energy.

```asm
; Source    M   X   Instruction       Interpretation
01:A891  16   8   ORA #$C000
01:A894  16   8   STA $1FC4         ; Commit the new balance.
01:A897  16   8   SEP #$20
01:A899   8   8   JMP $A733         ; Return straight to active charged logic in this pass.
```

### 01:A73F

Active charged phase.

```asm
; Source    M   X   Instruction       Interpretation
01:A73F   8   8   LDX $02
01:A741   8   8   JSR ($A75B,X)     ; Choose the phase by its even byte offset.
01:A744   8   8   LDA $02
01:A746   8   8   STA $3F           ; Save the resulting phase after its handler returns.
```

### 01:A7E5

Charged return with an eligible item.

```asm
; Source    M   X   Instruction       Interpretation
01:A7E5   8   8   JSR $9C3A         ; Scan the item slots before movement.
01:A7E8   8   8   BEQ $01:A7EF
01:A7EA   8   8   LDA #$08
01:A7EC   8   8   STA $02           ; After the lethal switch hit on 41, enter carry on age 42.
01:A7EE   8   8   RTS
```

### 01:A7EF

Charged return in free motion.

```asm
; Source    M   X   Instruction       Interpretation
01:A7EF   8   8   JSL $00D9E3       ; Take a new signed step after each of the seven surviving Sole Solar hits.
01:A7F3   8   8   JSR $9B6C         ; Compare to the current gun.
01:A7F6   8   8   BEQ $01:A7FC
01:A7F8   8   8   LDA #$0A
01:A7FA   8   8   STA $01           ; Crossing requests cleanup.
01:A7FC   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-actor-refleczer.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-actor-20.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-01a874.md`
- `docs/parity/native-placements/x2.md`
- `tools/parity/test_x2_solar_flight.py`
- `tools/parity/test_x2_solar_chain.py`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp.Enemies.X2/Enemies/Functional/BariteLaser.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Tiranos.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Refleczer.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs`
- `tools/parity/test_x2_strike_receivers.py`
- `XSharp/Engine/Entities/Weapons/Weapon.cs`

## Open questions

- The fixture loads the stage foreground, places type 3 markers and runs four preparatory object passes in stages 06 and 09, five in 02 and sixteen in 08. Supply a falling player with Shot held and an edge for ordinary or request four for charged. The fall branch at $08:98CD writes pose base four before allocation. Age zero is the first $00:CEAB..CF10 pass after this request. The camera is fixed. The player can be displaced by the original object code. No intervening player physics, event admission, screen updates, scene services or late effect scans. The controls isolate collisions and leave a full playthrough unverified.
- Row three. The stage 09 wall laser at index 75 and the two mounted children of 74 and 84 lose four HP in one regular contact or one on each of four charged contacts. Stage 06 Refleczer 14 starts at five HP. The separate $07:DF4F review records timing and pull positions.
- Stage 02, Sole Solar index 10. Place the player at (975,922) facing left. Age zero tip (950,914). Reversal starts at X=848 on age 29. With no HP, pose, marker or phase edits, the returning hook hits at X=884, 890, 896, 902, 908, 914 and 920 on ages 36–42. The live actor retains one HP through weapon cleanup at age 48. The seven charged debits leave $DB10. No charged item request occurs.
- Row one. Stage 08 Tiranos 8 with the player at (400,1903) dies on age 12 to a single ordinary 20 against ten HP or to two charged hits of five on ages 16 and 17. For stage 02 switch 8 with player (655,856), ordinary leaves 44 of 64 HP and selects cleanup on 9. Charged lands eight outgoing hits on 15–22, leaves 24 HP, turns at X=782 and lands five returning hits on 37–41. The lethal request preserves phase four and age 42 selects carry. Thirteen debits leave $DAB0.
- Controlled forks before a proven wall overlap independently veto through receiver +$30, +$0E, empty low HP or weapon +$30. A synthetic six-HP control survives five and ends the ordinary shot. A separate response row zero control reflects, keeps four HP and selects routine four. The positive damage table entries above do not characterize boss, invulnerability or all multi-receiver behavior. See the Sole Solar seeker tests for two slots in one scan.
- Source comparison with XSharp master 999a448e642383ac27becbd99b747a622864db12 for docs/parity/cloud-reviews/field-reports-2026-12-27.md B51. X2StrikeChainWeapon.GetBaseDamage returns 2 ordinary and 4 charged. Sync uses BaseDamage, Weapon.Hit passes Damage and the reviewed BariteLaser, OriginalAnimatedEnemy, ContentEnemy and Enemy.GetWeaponDamage path has no X2 row-three correction. X2CommonDamage.ClassThree at this revision already contains the native 5 and 1 at columns $0C and $15. Applying the fallback alone would leave two HP on the ordinary contact and kill on the first charged contact. This is a source-level discrepancy. No managed playthrough or global damage rule is inferred.
