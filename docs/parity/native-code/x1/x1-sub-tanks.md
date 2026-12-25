# X1 — Reserve ownership, recovery drops and pause transfer

Mega Man X USA 1.0, SHA1 449A00631208FBCC8D58209E66D0D488674B7FB1, header revision $00. The permanent pickup mask at $1F99 is distinct from four packed reserve bytes at $1F83. Acquisition claims the first nonnegative byte, full-HP drops search all four for an owned nonfull byte, and the pause display stops at the first ownership gap. A large drop can add two units to one slot but never crosses into the next. Below capacity the drop heals directly and cannot convert leftover HP. In the native pause menu the activation lookup uses masked HP minus ten, while four-update drain uses cursor minus ten. The HP clamp cannot stop drain. A zero-energy owned byte can lose ownership after one debit and terminate at $70 before compaction.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pickup actor direct page | +$00 | 1 | Actor status. Bit 7 is set during acquisition or direct healing and cleared before normal retirement. | `81:E674`, `81:E6A6`, `82:E54F`, `82:E5B6` |
| Pickup actor direct page | +$01 | 1 | Routine as a byte offset into a bank-local near-word table. $02 is active, $04 schedules removal. | `81:E4AB`, `81:E4C5`, `81:E654`, `82:E33B`, `82:E524` |
| Pickup actor direct page | +$02 | 1 | Phase. $06 dispatches the pickup-specific acquisition or recovery substates. | `81:E50D`, `81:E61C`, `82:E398`, `82:E4C3` |
| Pickup actor direct page | +$03 | 1 | Even substate byte. Permanent tank uses 0, 2 and 4. Recovery adds 6 for delayed retirement after both large-drop units were stored. | `81:E628`, `81:E659`, `81:E68B`, `82:E4CE`, `82:E516`, `82:E531`, `82:E582` |
| Pickup actor direct page | +$0B | 1 | Permanent item mask for the inventory flags. A health drop instead uses low seven bits as the size selector, zero large and nonzero small. | `81:E4BA`, `81:E646`, `82:E4E5`, `82:E557` |
| Pickup actor direct page | +$26 | 1 | Four-pass recovery timer, used for direct healing or delayed large-fill completion. | `82:E51A`, `82:E553`, `82:E56D`, `82:E573`, `82:E5BD` |
| Pickup actor direct page | +$27 | 1 | On the permanent item this counts down 80 updates. On direct recovery it counts remaining single HP increments, initially 8 or 2. | `81:E67C`, `81:E685`, `82:E55F`, `82:E592` |
| Low WRAM mirror | $0BCF | 1 | Health byte. Contacts and comparisons use the low seven bits. Direct healing sets bit 7 on write while pause healing writes the clamped value alone. | `81:E633`, `82:E4DB`, `82:E589`, `80:C6E9`, `80:C762` |
| Low WRAM mirror | $1F9A | 1 | Health capacity in whole HP. Only an exact initial match routes a drop to reserves. | `82:E4E0`, `82:E57B`, `80:C6EE`, `80:C752` |
| Low WRAM mirror | $1F83 | 4 | Four consecutive raw reserve bytes. Bit 7 denotes ownership and low nibble normally holds 0..14. Fill compares all eight bits. Pause decrements the full byte and tests only the low nibble for completion. | `81:E63C`, `81:E643`, `82:E4EE`, `82:E500`, `82:E50D`, `80:C76A`, `80:CDCF`, `80:CDD4` |
| Low WRAM mirror | $1F99 | 1 | Permanent inventory flags read and ORed with the placed pickup mask. This field is never rewritten by the reviewed reserve debit loop. | `81:E4B7`, `81:E648` |
| Low WRAM mirror | $1F13 | 7 | Consecutive dispatch holds. A new permanent tank uses the first six, direct healing uses all seven. Neither full-health storage branch sets them here. | `81:E65D`, `81:E66C`, `81:E69D`, `82:E535`, `82:E547`, `82:E5AD` |
| Low WRAM mirror | $1F3B | 1 | Shared permanent item marker. Contact writes $06. Final cleanup clears it. | `81:E620`, `81:E6AD` |
| Low WRAM mirror | $0BB6 | 1 | Player +$0E set to one on entry into the acquisition or direct healing hold. | `81:E66F`, `82:E54A` |
| Low WRAM mirror | $0BE3 | 1 | Pause input containing the activation mask $40. | `80:C6DC`, `80:C6DF` |
| Low WRAM mirror | $0BDB | 1 | Weapon selector divided by two to restore the menu cursor after completion. | `80:C77F`, `80:C782` |
| Pause direct page at $1EC8 | +$01 | 1 | Menu routine at $1EC9. Index $04 selects the navigation or active transfer dispatcher. | `80:C442`, `80:C444` |
| Pause direct page at $1EC8 | +$02 | 1 | Pause substate at $1ECA. Zero processes input and two drains the selected reserve. | `80:C4F4`, `80:C6F9`, `80:C77D` |
| Pause direct page at $1EC8 | +$0A | 1 | Cursor at $1ED2. Reserve indices use 10 through 13. Only a lower-bound check occurs in the activation slice. | `80:C6E3`, `80:C747`, `80:CDB7`, `80:C783` |
| Pause direct page at $1EC8 | +$10 | 1 | Countdown at $1ED8, reloaded to four every transfer step. | `80:C6FD`, `80:C739`, `80:C73F` |
| Pause direct page at $1EC8 | +$11 | 1 | Latched gain at $1ED9, one or two HP per selected-byte debit. | `80:C701`, `80:C70C`, `80:C758` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:E4B1` | `B7 E4` | `81` | `81:E4B7` | `81:E4AD` | Test the permanent mask. Near word at byte offset $00 in the program bank. |
| `81:E4B3` | `02 E5` | `81` | `81:E502` | `81:E4AD` | Active item processing. Near word at byte offset $02 in the program bank. |
| `81:E4B5` | `AD E6` | `81` | `81:E6AD` | `81:E4AD` | Clear the pickup marker and actor. Near word at byte offset $04 in the program bank. |
| `81:E518` | `28 E6` | `81` | `81:E628` | `81:E50F` | Dispatch permanent acquisition. Near word at byte offset $06 in the program bank. |
| `81:E62D` | `33 E6` | `81` | `81:E633` | `81:E62A` | Claim a slot. Near word at byte offset $00 in the program bank. |
| `81:E62F` | `85 E6` | `81` | `81:E685` | `81:E62A` | Count down acquisition. Near word at byte offset $02 in the program bank. |
| `81:E631` | `8E E6` | `81` | `81:E68E` | `81:E62A` | Release the holds. Near word at byte offset $04 in the program bank. |
| `82:E343` | `84 E3` | `82` | `82:E384` | `82:E33D` | Active health drop. Near word at byte offset $02 in the program bank. |
| `82:E345` | `CA E5` | `82` | `82:E5CA` | `82:E33D` | Release the health drop. Near word at byte offset $04 in the program bank. |
| `82:E3A3` | `CE E4` | `82` | `82:E4CE` | `82:E39A` | Dispatch health recovery. Near word at byte offset $06 in the program bank. |
| `82:E4D3` | `DB E4` | `82` | `82:E4DB` | `82:E4D0` | Choose storage or direct healing. Near word at byte offset $00 in the program bank. |
| `82:E4D5` | `66 E5` | `82` | `82:E566` | `82:E4D0` | Direct healing. Near word at byte offset $02 in the program bank. |
| `82:E4D7` | `9B E5` | `82` | `82:E59B` | `82:E4D0` | End direct healing. Near word at byte offset $04 in the program bank. |
| `82:E4D9` | `BD E5` | `82` | `82:E5BD` | `82:E4D0` | Delayed large-fill retirement. Near word at byte offset $06 in the program bank. |
| `80:C450` | `F1 C4` | `80` | `80:C4F1` | `80:C444` | Active pause handling. Near word at byte offset $04 in the program bank. |
| `80:C4F9` | `FD C4` | `80` | `80:C4FD` | `80:C4F6` | Navigation and activation. Near word at byte offset $00 in the program bank. |
| `80:C4FB` | `39 C7` | `80` | `80:C739` | `80:C4F6` | Timed transfer. Near word at byte offset $02 in the program bank. |
| `81:E613` | `0E 9C 84` | encoded | `84:9C0E` | `81:E612` | Test player contact. |
| `82:E3EF` | `0E 9C 84` | encoded | `84:9C0E` | `82:E3EE` | Test player contact. |
| `82:E456` | `0E 9C 84` | encoded | `84:9C0E` | `82:E455` | Test player contact. |
| `82:E4BA` | `0E 9C 84` | encoded | `84:9C0E` | `82:E4B9` | Test player contact. |
| `81:E4BF` | `98 83 82` | encoded | `82:8398` | `81:E4BE` | Shared pickup release. |
| `81:E6B1` | `98 83 82` | encoded | `82:8398` | `81:E6B0` | Shared pickup release. |
| `82:E5CB` | `98 83 82` | encoded | `82:8398` | `82:E5CA` | Shared pickup release. |
| `81:E677` | `85 9F 84` | encoded | `84:9F85` | `81:E676` | Enter the shared player hold. |
| `82:E562` | `85 9F 84` | encoded | `84:9F85` | `82:E561` | Enter the shared player hold. |
| `81:E6A9` | `AD 9F 84` | encoded | `84:9FAD` | `81:E6A8` | Restore normal player processing. |
| `82:E5B9` | `AD 9F 84` | encoded | `84:9FAD` | `82:E5B8` | Restore normal player processing. |
| `82:E3FD` | `CE E4` | `82` | `82:E4CE` | `82:E3FC` | Immediate recovery dispatch on moving contact. |
| `82:E464` | `CE E4` | `82` | `82:E4CE` | `82:E463` | Immediate recovery dispatch on moving contact. |
| `80:C500` | `95 C6` | `80` | `80:C695` | `80:C4FF` | Pause navigation and input. |
| `80:C6DA` | `86 C7` | `80` | `80:C786` | `80:C6D9` | Refresh cursor record. |
| `80:C767` | `56 CC` | `80` | `80:CC56` | `80:C766` | Update HP display. |
| `80:C76E` | `3D CD` | `80` | `80:CD3D` | `80:C76D` | Refresh one reserve display while preserving X. |
| `80:CD34` | `3D CD` | `80` | `80:CD3D` | `80:CD33` | Refresh one reserve display while preserving X. |
| `80:C778` | `B7 CD` | `80` | `80:CDB7` | `80:C777` | Shift consecutive eligible slots. |
| `80:C77B` | `2C CD` | `80` | `80:CD2C` | `80:C77A` | Refresh the contiguous owned prefix. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:E4AB

Dispatch the permanent pickup by routine byte.

```asm
; Source    M   X   Instruction       Interpretation
81:E4AB   8   8   LDX $01           ; Read +$01 as a near-word byte index. Immediate loads and compares in the selected routines establish byte A and indexes.
81:E4AD   8   8   JSR ($E4B1,X)     ; The three consecutive bank $81 words cover initialization, active processing and removal.
81:E4B0   8   8   RTL
```

### 81:E4B7

Suppress a previously collected permanent item.

```asm
; Source    M   X   Instruction       Interpretation
81:E4B7   8   8   LDA $1F99         ; Read the shared inventory flags. This check does not read reserve energy.
81:E4BA   8   8   AND $0B           ; Intersect with this pickup's +$0B mask.
81:E4BC   8   8   BEQ $81:E4C3      ; A zero intersection continues initialization at $E4C3. Otherwise clear the slot.
81:E4BE   8   8   JSL $828398       ; Clear actor status, phases and the word at +$0E through the shared slot service.
81:E4C2   8   8   RTS
```

### 81:E4C3

Begin an unclaimed pickup.

```asm
; Source    M   X   Instruction       Interpretation
81:E4C3   8   8   LDA #$02
81:E4C5   8   8   STA $01           ; Set routine $02 for active processing.
81:E4C7   8   8   STZ $12           ; Clear the local byte at +$12.
81:E4C9   8   8   STZ $18           ; Clear +$18.
81:E4CB   8   8   STZ $28           ; Clear +$28. Initial presentation setup continues beyond this excerpt.
```

### 81:E50D

Dispatch the active permanent item by phase.

```asm
; Source    M   X   Instruction       Interpretation
81:E50D   8   8   LDX $02           ; Load the phase byte.
81:E50F   8   8   JMP ($E512,X)     ; Phase $06 selects the acquisition substate dispatcher.
```

### 81:E606

Permanent pickup contact schedules a later acquisition pass.

```asm
; Source    M   X   Instruction       Interpretation
81:E606   8   8   LDA $0BCF
81:E609   8   8   AND #$7F
81:E60B   8   8   BEQ $81:E623      ; Do not test pickup when masked HP is zero.
81:E60D   8   8   REP #$10          ; Widen indexes for the player record.
81:E60F   8  16   LDX #$0BA8
81:E612   8  16   JSL $849C0E       ; Test contact using X = $0BA8.
81:E616   8  16   SEP #$10          ; Return to byte indexes without changing carry.
81:E618   8   8   BCC $81:E623      ; No contact skips the state writes.
81:E61A   8   8   LDA #$06
81:E61C   8   8   STA $02           ; Select phase $06.
81:E61E   8   8   STZ $03           ; Start at acquisition substate zero.
81:E620   8   8   STA $1F3B         ; Store the same $06 in the shared pickup marker.
81:E623   8   8   JSL $848EEA       ; Finish the active pass without entering acquisition inline.
81:E627   8   8   RTS
```

### 81:E628

Sub-tank acquisition substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:E628   8   8   LDX $03
81:E62A   8   8   JMP ($E62D,X)     ; Use even offsets zero, two and four for claim, hold and restoration.
```

### 81:E633

Claim the first slot with bit 7 clear.

```asm
; Source    M   X   Instruction       Interpretation
81:E633   8   8   LDA $0BCF
81:E636   8   8   AND #$7F
81:E638   8   8   BEQ $81:E652      ; Recheck masked HP after the contact pass. Zero diverts to removal.
81:E63A   8   8   LDX #$00          ; Scan from slot zero with byte X.
81:E63C   8   8   LDA $1F83,X
81:E63F   8   8   BMI $81:E64D      ; A negative byte is owned, even if its low nibble is zero.
81:E641   8   8   LDA #$80
81:E643   8   8   STA $1F83,X       ; Write exactly $80 over the first unowned byte. Any old residue is discarded.
81:E646   8   8   LDA $0B
81:E648   8   8   TSB $1F99         ; OR the item's mask into permanent flags. No slot number is encoded by this operation.
81:E64B   8   8   BRA $81:E657      ; Start the hold only after both writes.
```

### 81:E64D

Remove without claiming when no slot is available.

```asm
; Source    M   X   Instruction       Interpretation
81:E64D   8   8   INX
81:E64E   8   8   CPX #$04
81:E650   8   8   BNE $81:E63C      ; Continue until X reaches four. All owned slots leave the item mask unchanged.
81:E652   8   8   LDA #$04
81:E654   8   8   STA $01           ; Schedule removal, also used for zero HP.
81:E656   8   8   RTS
```

### 81:E657

Begin the acquisition hold.

```asm
; Source    M   X   Instruction       Interpretation
81:E657   8   8   LDA #$02
81:E659   8   8   STA $03           ; Select the countdown substate.
81:E65B   8   8   LDA #$01
81:E65D   8   8   STA $1F13         ; Start setting six consecutive dispatch holds to one.
81:E660   8   8   STA $1F14
81:E663   8   8   STA $1F15
81:E666   8   8   STA $1F16
81:E669   8   8   STA $1F17
81:E66C   8   8   STA $1F18         ; The last store here is $1F18, one byte short of the direct recovery path.
81:E66F   8   8   STA $0BB6         ; Set player +$0E.
81:E672   8   8   LDA #$80
81:E674   8   8   TSB $00           ; Set actor status bit 7 without disturbing lower bits.
81:E676   8   8   JSL $849F85       ; Call the shared player hold routine.
81:E67A   8   8   LDA #$50
81:E67C   8   8   STA $27           ; Seed +$27 with $50 for 80 countdown passes.
81:E67E   8   8   LDA #$29
81:E680   8   8   JSL $8088CD       ; Submit the acquisition notification to the CPU command service.
81:E684   8   8   RTS
```

### 81:E685

Count 80 admitted hold updates.

```asm
; Source    M   X   Instruction       Interpretation
81:E685   8   8   DEC $27
81:E687   8   8   BNE $81:E68D      ; Continue while +$27 is nonzero.
81:E689   8   8   LDA #$04
81:E68B   8   8   STA $03           ; Select restoration for the next dispatch.
81:E68D   8   8   RTS
```

### 81:E68E

Release the six holds before retiring.

```asm
; Source    M   X   Instruction       Interpretation
81:E68E   8   8   STZ $1F13         ; Clear the dispatch holds from $1F13 onward.
81:E691   8   8   STZ $1F14
81:E694   8   8   STZ $1F15
81:E697   8   8   STZ $1F16
81:E69A   8   8   STZ $1F17
81:E69D   8   8   STZ $1F18         ; Stop after $1F18.
81:E6A0   8   8   LDA #$04
81:E6A2   8   8   STA $01           ; Schedule routine $04.
81:E6A4   8   8   LDA #$80
81:E6A6   8   8   TRB $00           ; Clear only bit 7 of actor status.
81:E6A8   8   8   JSL $849FAD       ; Restore shared player processing.
81:E6AC   8   8   RTS
```

### 81:E6AD

Clear the shared marker and release the permanent item.

```asm
; Source    M   X   Instruction       Interpretation
81:E6AD   8   8   STZ $1F3B         ; Clear $1F3B on the final routine.
81:E6B0   8   8   JSL $828398       ; Release the actor through the common clear service.
81:E6B4   8   8   RTS
```

### 82:E33B

Dispatch the health drop by its routine byte.

```asm
; Source    M   X   Instruction       Interpretation
82:E33B   8   8   LDX $01
82:E33D   8   8   JSR ($E341,X)     ; Routine $02 selects active processing and $04 selects the common release call.
82:E340   8   8   RTL
```

### 82:E398

Health drop active phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:E398   8   8   LDX $02
82:E39A   8   8   JMP ($E39D,X)     ; Phase $06 selects the recovery substate dispatcher at $E4CE.
```

### 82:E3E2

Health contact during a movement pass.

```asm
; Source    M   X   Instruction       Interpretation
82:E3E2   8   8   LDA $0BCF
82:E3E5   8   8   AND #$7F
82:E3E7   8   8   BEQ $82:E3FF      ; Skip the contact test when masked HP is zero.
82:E3E9   8   8   REP #$10          ; Widen indexes to address the player record.
82:E3EB   8  16   LDX #$0BA8
82:E3EE   8  16   JSL $849C0E       ; Test contact against X = $0BA8.
82:E3F2   8  16   SEP #$10          ; Restore byte indexes, preserving carry.
82:E3F4   8   8   BCC $82:E3FF      ; Carry clear skips recovery.
82:E3F6   8   8   LDA #$06
82:E3F8   8   8   STA $02           ; Select phase $06.
82:E3FA   8   8   STZ $03           ; Clear its substate.
82:E3FC   8   8   JMP $E4CE         ; Unlike permanent acquisition, contact reaches the recovery dispatcher in this same pass.
```

### 82:E449

Health contact during a movement pass.

```asm
; Source    M   X   Instruction       Interpretation
82:E449   8   8   LDA $0BCF
82:E44C   8   8   AND #$7F
82:E44E   8   8   BEQ $82:E466      ; Skip the contact test when masked HP is zero.
82:E450   8   8   REP #$10          ; Widen indexes to address the player record.
82:E452   8  16   LDX #$0BA8
82:E455   8  16   JSL $849C0E       ; Test contact against X = $0BA8.
82:E459   8  16   SEP #$10          ; Restore byte indexes, preserving carry.
82:E45B   8   8   BCC $82:E466      ; Carry clear skips recovery.
82:E45D   8   8   LDA #$06
82:E45F   8   8   STA $02           ; Select phase $06.
82:E461   8   8   STZ $03           ; Clear its substate.
82:E463   8   8   JMP $E4CE         ; Unlike permanent acquisition, contact reaches the recovery dispatcher in this same pass.
```

### 82:E4AD

Health contact while settled.

```asm
; Source    M   X   Instruction       Interpretation
82:E4AD   8   8   LDA $0BCF
82:E4B0   8   8   AND #$7F
82:E4B2   8   8   BEQ $82:E4C9      ; Skip the contact test when masked HP is zero.
82:E4B4   8   8   REP #$10          ; Widen indexes to address the player record.
82:E4B6   8  16   LDX #$0BA8
82:E4B9   8  16   JSL $849C0E       ; Test contact against X = $0BA8.
82:E4BD   8  16   SEP #$10          ; Restore byte indexes, preserving carry.
82:E4BF   8   8   BCC $82:E4C9      ; Carry clear skips recovery.
82:E4C1   8   8   LDA #$06
82:E4C3   8   8   STA $02           ; Select phase $06.
82:E4C5   8   8   STZ $03           ; Clear its substate.
82:E4C7   8   8   BRA $82:E4CE      ; Unlike permanent acquisition, contact reaches the recovery dispatcher in this same pass.
```

### 82:E4CE

Dispatch the four recovery substates.

```asm
; Source    M   X   Instruction       Interpretation
82:E4CE   8   8   LDX $03           ; Load the unscaled byte offset.
82:E4D0   8   8   JMP ($E4D3,X)     ; Select initial routing, direct heal, hold release or delayed retirement by near word.
```

### 82:E4DB

Route exact full HP to the first usable reserve and add one or two units.

```asm
; Source    M   X   Instruction       Interpretation
82:E4DB   8   8   LDA $0BCF
82:E4DE   8   8   AND #$7F          ; Strip bit 7 from player HP.
82:E4E0   8   8   CMP $1F9A
82:E4E3   8   8   BNE $82:E52F      ; Only equality with capacity allows storage. All other values enter direct healing.
82:E4E5   8   8   LDA $0B
82:E4E7   8   8   AND #$7F          ; Mask off the item high bit. Zero means large, nonzero small.
82:E4E9   8   8   STA $0000         ; Save the size selector in absolute scratch.
82:E4EC   8   8   LDX #$00          ; Start the slot scan at zero.
82:E4EE   8   8   LDA $1F83,X
82:E4F1   8   8   BPL $82:E51D      ; Skip an unowned byte but do not stop at an ownership gap.
82:E4F3   8   8   CMP #$8E
82:E4F5   8   8   BCS $82:E51D      ; Skip any raw value at least $8E, not just low nibble $E.
82:E4F7   8   8   PHA               ; Preserve the accepted raw byte across the notification call.
82:E4F8   8   8   LDA #$0D
82:E4FA   8   8   JSL $8088CD       ; Queue the fill notification before the write. The service saves and restores X and Y.
82:E4FE   8   8   PLA
82:E4FF   8   8   INC A
82:E500   8   8   STA $1F83,X       ; Add one to the packed byte in place.
82:E503   8   8   CMP #$8E
82:E505   8   8   BEQ $82:E527      ; Reaching $8E ends storage immediately, including the first unit of a large drop.
82:E507   8   8   LDY $0000
82:E50A   8   8   BNE $82:E522      ; Nonzero size selector finishes after a single unit.
82:E50C   8   8   INC A
82:E50D   8   8   STA $1F83,X       ; A large drop adds its second unit immediately to this same byte.
82:E510   8   8   CMP #$8E
82:E512   8   8   BEQ $82:E527      ; If now full, notify completion without a delayed substate.
82:E514   8   8   LDA #$06
82:E516   8   8   STA $03           ; Only a still-partial large fill enters substate $06.
82:E518   8   8   LDA #$04
82:E51A   8   8   STA $26           ; Delay four updates. Both units have already been credited.
82:E51C   8   8   RTS
```

### 82:E51D

Search the rest of the four-byte bank or finish.

```asm
; Source    M   X   Instruction       Interpretation
82:E51D   8   8   INX
82:E51E   8   8   CPX #$04
82:E520   8   8   BNE $82:E4EE      ; Advance until slot index four. Exhaustion discards the pickup with no bank write.
82:E522   8   8   LDA #$04
82:E524   8   8   STA $01           ; Schedule removal for ordinary completion, exhaustion or a saturated fill.
82:E526   8   8   RTS
```

### 82:E527

Finish a saturated reserve.

```asm
; Source    M   X   Instruction       Interpretation
82:E527   8   8   LDA #$2B
82:E529   8   8   JSL $8088CD       ; Queue the completion notification immediately after the store reaching $8E.
82:E52D   8   8   BRA $82:E522      ; Go directly to removal scheduling, never the following slot.
```

### 82:E52F

Start direct healing when HP differs from capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:E52F   8   8   LDA #$02
82:E531   8   8   STA $03           ; Enter direct-heal substate $02.
82:E533   8   8   LDA #$01
82:E535   8   8   STA $1F13         ; Set the first dispatcher hold to one.
82:E538   8   8   STA $1F14
82:E53B   8   8   STA $1F15
82:E53E   8   8   STA $1F16
82:E541   8   8   STA $1F17
82:E544   8   8   STA $1F18
82:E547   8   8   STA $1F19         ; This path includes $1F19 for seven consecutive holds.
82:E54A   8   8   STA $0BB6         ; Set player +$0E.
82:E54D   8   8   LDA #$80
82:E54F   8   8   TSB $00           ; Keep the current drop's status high bit set during the hold.
82:E551   8   8   LDA #$04
82:E553   8   8   STA $26           ; Initialize the four-pass timer.
82:E555   8   8   LDX #$08          ; Default budget is eight single-HP steps.
82:E557   8   8   LDA $0B
82:E559   8   8   AND #$7F
82:E55B   8   8   BEQ $82:E55F      ; Large keeps eight. A nonzero masked selector replaces it with two.
82:E55D   8   8   LDX #$02
82:E55F   8   8   STX $27           ; Write remaining HP budget, not the amount to store in a reserve.
82:E561   8   8   JSL $849F85       ; Enter the shared player hold.
82:E565   8   8   RTS
```

### 82:E566

Advance direct healing and discard any unused budget at capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:E566   8   8   LDA $0BCF
82:E569   8   8   AND #$7F
82:E56B   8   8   BEQ $82:E596      ; If HP reached zero, schedule restoration without healing.
82:E56D   8   8   DEC $26
82:E56F   8   8   BNE $82:E59A      ; Do nothing until the fourth countdown pass.
82:E571   8   8   LDA #$04
82:E573   8   8   STA $26           ; Reset the interval to four.
82:E575   8   8   LDA $0BCF
82:E578   8   8   AND #$7F
82:E57A   8   8   INC A             ; Increment masked HP by one.
82:E57B   8   8   CMP $1F9A
82:E57E   8   8   BCC $82:E587      ; Below capacity, keep the incremented value.
82:E580   8   8   LDA #$04
82:E582   8   8   STA $03           ; At or above capacity, schedule release even with budget left.
82:E584   8   8   LDA $1F9A         ; Clamp the result to the current maximum.
82:E587   8   8   ORA #$80          ; Set the high bit for the direct pickup HP write.
82:E589   8   8   STA $0BCF         ; Store the updated player HP.
82:E58C   8   8   LDA #$0C
82:E58E   8   8   JSL $8088CD       ; Notify the CPU service after the HP store.
82:E592   8   8   DEC $27           ; Spend one unit of direct healing.
82:E594   8   8   BNE $82:E59A      ; A remaining budget preserves any release decision already made at capacity.
82:E596   8   8   LDA #$04
82:E598   8   8   STA $03           ; Exhausted budget or zero health selects release.
82:E59A   8   8   RTS
```

### 82:E59B

End direct healing.

```asm
; Source    M   X   Instruction       Interpretation
82:E59B   8   8   STZ $1F13         ; Release the first hold.
82:E59E   8   8   STZ $1F14
82:E5A1   8   8   STZ $1F15
82:E5A4   8   8   STZ $1F16
82:E5A7   8   8   STZ $1F17
82:E5AA   8   8   STZ $1F18
82:E5AD   8   8   STZ $1F19         ; Release through $1F19.
82:E5B0   8   8   LDA #$04
82:E5B2   8   8   STA $01           ; Schedule drop removal.
82:E5B4   8   8   LDA #$80
82:E5B6   8   8   TRB $00           ; Clear the high status bit.
82:E5B8   8   8   JSL $849FAD       ; Restore the held player. There is no second storage decision.
82:E5BC   8   8   RTS
```

### 82:E5BD

Delayed large-fill completion.

```asm
; Source    M   X   Instruction       Interpretation
82:E5BD   8   8   DEC $26
82:E5BF   8   8   BNE $82:E5C9      ; Wait until the timer reaches zero.
82:E5C1   8   8   LDA #$0D
82:E5C3   8   8   JSL $8088CD       ; Send a second notification with no reserve mutation.
82:E5C7   8   8   BRA $82:E5CA      ; Release the actor directly on this pass.
```

### 82:E5C9

Return while waiting.

```asm
; Source    M   X   Instruction       Interpretation
82:E5C9   8   8   RTS               ; Leave the substate and slot intact.
```

### 82:E5CA

Common health drop release.

```asm
; Source    M   X   Instruction       Interpretation
82:E5CA   8   8   JSL $828398       ; Clear the local actor record.
82:E5CE   8   8   RTS
```

### 82:8398

Shared release for both pickup classes.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear active and routine bytes together.
82:839C  16   8   STZ $02           ; Clear the phase and substate.
82:839E  16   8   STZ $0E           ; Clear the word at +$0E. The entire record is not zeroed.
82:83A0  16   8   SEP #$20          ; Return to byte accumulator.
82:83A2   8   8   RTL
```

### 80:C43A

Select the pause direct page and its routine.

```asm
; Source    M   X   Instruction       Interpretation
80:C43A   8   8   PHP               ; Save incoming status. Widths before SEP are immaterial to PHP and PHD. This block shows the byte-mode entry convention.
80:C43B   8   8   PHD
80:C43C   8   8   SEP #$30          ; Force byte accumulator and byte indexes before routine dispatch.
80:C43E   8   8   PEA $1EC8
80:C441   8   8   PLD               ; Set D = $1EC8 from the stacked word.
80:C442   8   8   LDX $01
80:C444   8   8   JSR ($C44C,X)     ; Use the routine at $1EC9 as a byte index in bank $80.
80:C447   8   8   PLD               ; Restore the previous direct page when the routine returns.
80:C448   8   8   PLP               ; Restore caller status.
```

### 80:C4F1

Select pause navigation or active transfer.

```asm
; Source    M   X   Instruction       Interpretation
80:C4F1   8   8   JSR $C8DB         ; Run the pause overlay helper, which saves status and direct page.
80:C4F4   8   8   LDX $02           ; Read pause +$02 at $1ECA.
80:C4F6   8   8   JMP ($C4F9,X)     ; Offset zero handles input and offset two steps the transfer.
```

### 80:C4FD

Pause input entry.

```asm
; Source    M   X   Instruction       Interpretation
80:C4FD   8   8   SEP #$30          ; Reassert byte widths.
80:C4FF   8   8   JSR $C695         ; The navigation handler reaches the reserve test after handling cursor changes.
80:C502   8   8   RTS
```

### 80:C6D9

Activate a transfer using the HP-derived gain index.

```asm
; Source    M   X   Instruction       Interpretation
80:C6D9   8   8   JSR $C786         ; Refresh the selected cursor record before the button test.
80:C6DC   8   8   LDA $0BE3         ; Read the player input byte.
80:C6DF   8   8   BIT #$40
80:C6E1   8   8   BEQ $80:C70F      ; A clear $40 bit falls through to other pause input handling.
80:C6E3   8   8   LDA $0A
80:C6E5   8   8   CMP #$0A
80:C6E7   8   8   BCC $80:C70F      ; Cursor values less than ten do not activate reserves.
80:C6E9   8   8   LDA $0BCF
80:C6EC   8   8   AND #$7F          ; Mask the current HP to seven bits.
80:C6EE   8   8   CMP $1F9A
80:C6F1   8   8   BEQ $80:C70F      ; Reject equality with capacity. The selected reserve byte has not been inspected.
80:C6F3   8   8   SEC
80:C6F4   8   8   SBC #$0A          ; Subtract decimal ten from HP still in A. This is not the cursor value.
80:C6F6   8   8   TAX               ; Transfer the wrapped byte into X. HP 1..9 yields $F7..$FF.
80:C6F7   8   8   LDA #$02
80:C6F9   8   8   STA $02           ; Set pause transfer state two.
80:C6FB   8   8   LDA #$04
80:C6FD   8   8   STA $10           ; Initialize the countdown to four.
80:C6FF   8   8   LDA #$01
80:C701   8   8   STA $11           ; Default to one HP per debit.
80:C703   8   8   LDA $1F83,X       ; Read at $1F83 + X. Only HP 10..13 index the four actual reserves. HP 1..9 address $207A..$2082.
80:C706   8   8   AND #$0F          ; Ignore all except the low nibble, including any ownership bit.
80:C708   8   8   CMP #$0E
80:C70A   8   8   BCC $80:C70E      ; Keep one HP when the nibble is below 14.
80:C70C   8   8   INC $11           ; Use two HP for nibble 14 or 15. Gain remains latched during this transfer.
80:C70E   8   8   RTS
```

### 80:C739

Drain the cursor-selected byte every fourth pause update.

```asm
; Source    M   X   Instruction       Interpretation
80:C739   8   8   DEC $10
80:C73B   8   8   BNE $80:C785      ; A nonzero countdown returns immediately.
80:C73D   8   8   LDA #$04
80:C73F   8   8   STA $10           ; Reload four before processing the debit.
80:C741   8   8   LDA #$0C
80:C743   8   8   JSL $8088CD       ; Notify the CPU service even on a debit at full HP.
80:C747   8   8   LDA $0A           ; Reload the cursor rather than the activation index.
80:C749   8   8   SEC
80:C74A   8   8   SBC #$0A          ; Subtract ten and use byte X as the selected slot.
80:C74C   8   8   TAX
80:C74D   8   8   LDA $0BCF
80:C750   8   8   AND #$7F
80:C752   8   8   CMP $1F9A
80:C755   8   8   BEQ $80:C76A      ; At maximum HP skip healing and the health display update. Still decrement the reserve.
80:C757   8   8   CLC
80:C758   8   8   ADC $11           ; Add the latched one- or two-point gain.
80:C75A   8   8   CMP $1F9A
80:C75D   8   8   BCC $80:C762      ; Below capacity keep the tentative HP. Otherwise clamp.
80:C75F   8   8   LDA $1F9A
80:C762   8   8   STA $0BCF         ; Store the unflagged HP byte, unlike the direct pickup path.
80:C765   8   8   PHX               ; Preserve the drain slot around the HP display service.
80:C766   8   8   JSR $CC56         ; Refresh the HP display.
80:C769   8   8   PLX               ; Restore the selected slot.
80:C76A   8   8   DEC $1F83,X       ; Decrement the entire packed byte with wrap. An empty $80 becomes $7F and loses bit 7.
80:C76D   8   8   JSR $CD3D         ; Update the selected meter unconditionally. $CD3D preserves X.
80:C770   8   8   LDA $1F83,X       ; Reload the raw reserve after its update.
80:C773   8   8   AND #$0F
80:C775   8   8   BNE $80:C785      ; Continue while the low nibble is nonzero, regardless of ownership or current HP.
80:C777   8   8   JSR $CDB7         ; Compact only the nonempty consecutive owned tail.
80:C77A   8   8   JSR $CD2C         ; Refresh the owned prefix, which can stop before a later owned slot.
80:C77D   8   8   STZ $02           ; Clear the transfer substate on the same update as the final debit.
80:C77F   8   8   LDA $0BDB
80:C782   8   8   LSR A             ; Divide the equipped weapon offset by two.
80:C783   8   8   STA $0A           ; Return the cursor to that weapon index.
80:C785   8   8   RTS
```

### 80:CDB7

Shift the contiguous eligible tail toward the drained slot.

```asm
; Source    M   X   Instruction       Interpretation
80:CDB7   8   8   LDA $0A
80:CDB9   8   8   SEC
80:CDBA   8   8   SBC #$0A
80:CDBC   8   8   TAX               ; Recover the drained slot from cursor minus ten.
80:CDBD   8   8   CPX #$03
80:CDBF   8   8   BEQ $80:CDDA      ; Stop at slot three without reading a fifth byte.
80:CDC1   8   8   TXY
80:CDC2   8   8   INY               ; Select the following slot as source.
80:CDC3   8   8   LDA $1F83,Y
80:CDC6   8   8   BPL $80:CDDA      ; Stop at a missing ownership bit. No search past this gap.
80:CDC8   8   8   AND #$0F
80:CDCA   8   8   BEQ $80:CDDA      ; Stop at an owned but empty low nibble too.
80:CDCC   8   8   LDA $1F83,Y       ; Reload the entire packed source byte after the empty test.
80:CDCF   8   8   STA $1F83,X       ; Copy all eight bits into the current vacancy.
80:CDD2   8   8   LDA #$80
80:CDD4   8   8   STA $1F83,Y       ; Replace the moved source with an owned empty byte.
80:CDD7   8   8   INX               ; Move the vacancy one position forward.
80:CDD8   8   8   BRA $80:CDBD      ; Repeat through the last slot.
```

### 80:CDDA

Finish compaction.

```asm
; Source    M   X   Instruction       Interpretation
80:CDDA   8   8   RTS               ; A gap or the final index ends the shift without normalizing other bytes.
```

### 80:CD2C

Refresh the contiguous owned prefix.

```asm
; Source    M   X   Instruction       Interpretation
80:CD2C   8   8   LDX #$00          ; Begin at slot zero independently of the previous cursor.
80:CD2E   8   8   LDA $1F83,X
80:CD31   8   8   BPL $80:CD3B      ; A missing sign bit stops the entire pass, unlike the drop fill scan.
80:CD33   8   8   JSR $CD3D         ; Refresh one meter. Empty but owned entries still qualify.
80:CD36   8   8   INX
80:CD37   8   8   CPX #$04
80:CD39   8   8   BCC $80:CD2E      ; Repeat for at most four slots.
80:CD3B   8   8   RTS
```

### 80:CD3D

Normalize a meter value without changing the reserve byte.

```asm
; Source    M   X   Instruction       Interpretation
80:CD3D   8   8   PHX               ; Preserve byte index X. PLX at $CD8C restores it before RTS.
80:CD3E   8   8   TXY               ; Y retains the selected slot while X is doubled.
80:CD3F   8   8   TXA
80:CD40   8   8   ASL A
80:CD41   8   8   TAX
80:CD42   8   8   LDA $1F83,Y       ; Read the selected byte without an ownership check.
80:CD45   8   8   AND #$0F
80:CD47   8   8   CMP #$0F
80:CD49   8   8   BCC $80:CD4D      ; A low nibble of fifteen falls through to the clamp.
80:CD4B   8   8   LDA #$0E          ; Render the same value as fourteen after the first empty-tank debit.
80:CD4D   8   8   STA $0000         ; Write only display scratch. The raw bank is unaffected.
```

### 80:CD8C

End the meter update after its internal calls.

```asm
; Source    M   X   Instruction       Interpretation
80:CD8C   8   8   PLX               ; The helper at $CD8E returns M8/X8. Recover the original slot index saved by PHX.
80:CD8D   8   8   RTS
```

## Sources

- `docs/objects/native-sub-tank-source.json`
- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/x1-reserve-activation.csv`
- `docs/parity/pause-menus/x1-empty-reserve.csv`
- `docs/parity/pause-menus/x1-empty-reserve.json`
- `XSharpShared/Engine/Menus/X1ReserveBank.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuController.cs`
- `XSharp/Engine/NativeX1Reserve.cs`
- `XSharp/Engine/SubTanks.cs`
- `XSharp/Engine/Entities/Items/BigHealthRecover.cs`
- `XSharp/Engine/Entities/Items/SmallHealthRecover.cs`
- `XSharp.Tests/X1ReserveBankTests.cs`
- `tools/parity/extract_x1_item_drop_source.py`

## Open questions

- USA 1.0 only. Revision 1 has a distinct ROM digest. These addresses and behaviors are unverified there. This review used static code and existing local traces, with no new emulation or managed test runs.
- The existing 31 activation rows record $1F at HP 1 through 9. The arithmetic proves the address, not a universal unmapped-bus result. X1PauseMenuController models this observed value and logical weapon energy for higher HP. Other bus histories and nonstandard energy bytes were not measured.
- An empty selected slot can reach $70 after 16 debits. The 828 archived rows cover twelve layouts and starting HP combinations. The independent arithmetic comparison here checks state, HP and all raw bytes, not graphical timing or whole-game parity.
- The original admission snippet has no selected-energy or selected-ownership check. XSharp has a dedicated native reserve model and a separate custom menu that explicitly rejects zero units. The custom behavior is not equivalent for this case.
- The native drop sends the initial notification before mutating the bank. TryStoreNativeX1ReserveHealth saves the new bank before issuing its notification. No observable presentation difference was measured.
- Individual stage masks and offscreen eligibility are outside this slice. Permanent pickup suppression consults $1F99 while debit operates on $1F83..$1F86. A lost sign bit alone does not clear the permanent flag in this code.
