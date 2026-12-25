# X3 — Stage $0C boss selection and the zero-HP weapon gate

Static review of X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. Two adjacent helpers have independent inputs. $04:D8CF compares the stage byte with $0C and returns the compare flags. At admission, five of the eight bosses additionally check a room selector. The other three reach the player-action wait directly on a rematch. The setup numbers and completion bits follow different orders. $04:D8D5 tests the player's low seven health bits in combat. Zero writes 1 to the boss's +$30. A live player leaves that byte alone. All eight sampled combat callers proceed to recovery and action selection before scanning weapons. A nonzero +$30 at scan time suppresses that scan. The actor direct page stays selected and low WRAM is accessed through DB. Byte dispatch and one-byte immediates establish M8/X8 in the boss callers. The scan widens indices explicitly and restores byte widths on its no-hit exit. These are ROM bus entries with direct long calls, with no work-RAM relocation required for the reviewed targets.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09FF | 1 | Player HP occupies bits 0 through 6. Zero bypasses the admission flag change and sets a body suppression byte during combat. | `04:D8D5`, `04:D8D8`, `04:D1CA`, `04:D1CD` |
| Low WRAM | $0A7D | 1 | Admission tests bit 4. The set path sets bit 5. The clear path removes bit 7. | `04:D1D1`, `04:D1D4`, `04:D1DF`, `04:D1EB` |
| Low WRAM | $1FB5 | 1 | Checkpoint number set to 1 during the shared rematch return. | `04:D8EA` |
| Boss direct page | +$30 | 1 | Weapon scan suppression byte. Zero HP in the player prepass writes 1. Positive HP does not clear it. The later scan tests its current value after the action. | `04:D8DE`, `04:CB7E`, `04:CB80` |
| Boss direct page | +$27 | 1 | The weapon pass clears bit 7 of boss health first. A zero result rejects the scan. | `04:CB76`, `04:CB78`, `04:CB7A`, `04:CB7C` |
| Boss direct page | +$0E | 1 | A zero body visibility value blocks weapon scanning. The release path clears this byte together with +$0F. | `04:CB82`, `04:CB84`, `02:D92E` |
| Boss direct page | +$2F | 1 | Nonzero skips a candidate of ID $12 without stopping later weapons. | `04:CB9C`, `04:CB9E` |
| Weapon slot at X | +$00 | 1 | A zero status skips the candidate. X ranges over $10D8 through $12D8, with stride $40. | `04:CB86`, `04:CB8B`, `04:CB8E`, `04:CBB6`, `04:CBBD` |
| Weapon slot at X | +$30 | 1 | An independent per-weapon inhibit byte, tested before the weapon ID. | `04:CB90`, `04:CB93` |
| Weapon slot at X | +$0A | 1 | Weapon ID. $12 has its own exclusion test. Eligible $0C and $15 end the pass. | `04:CB95`, `04:CB98`, `04:CBA2`, `04:CBA6` |
| Low WRAM | $1FBE | 1 | Blast Hornet ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `39:9C85`, `39:A14B` |
| Low WRAM | $1FC8 | 1 | Blizzard Buffalo ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `03:C8A7`, `03:CD9C` |
| Low WRAM | $1FC6 | 1 | Gravity Beetle ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `13:F27F`, `13:F7C1` |
| Low WRAM | $1FBC | 1 | Toxic Seahorse ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `13:E4D7`, `13:E9C7` |
| Low WRAM | $1FC0 | 1 | Volt Catfish ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `13:EAAB`, `13:F0BE` |
| Low WRAM | $1FC2 | 1 | Crush Crawfish ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `03:D088`, `03:D5B3` |
| Low WRAM | $1FCA | 1 | Tunnel Rhino ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `3F:E629`, `3F:EB12` |
| Low WRAM | $1FC4 | 1 | Neon Tiger ordinary ownership byte. Bit 6 selects the cleared-stage bypass. The ordinary exit writes $FF. | `13:DCE6`, `13:E3AA` |
| Low WRAM | $1FAE | 1 | Stage ID. $0C selects the rematch path. Tunnel Rhino inlines admission and setup comparisons. Crush Crawfish inlines the setup comparison only. | `04:D8CF`, `03:D0C3`, `3F:E622`, `3F:E664` |
| Low WRAM | $1FE0 | 1 | Room selector tested locally by Gravity Beetle ($06), Toxic Seahorse ($07), Crush Crawfish ($09), Tunnel Rhino ($0A) and Neon Tiger ($0B). A mismatch releases only this actor. | `13:F287`, `13:E4DF`, `03:D090`, `3F:E631`, `13:DCEE` |
| Low WRAM | $09DA | 1 | Player action byte. A nonzero value defers a matching rematch candidate without removing it. Ordinary ownership does not depend on this wait. | `39:9C8D`, `03:C8AF`, `13:F292`, `13:E4EA`, `13:EAB3`, `03:D09B`, `3F:E63C`, `13:DCF9` |
| Low WRAM | $1F18 | 1 | Rematch setup ID. Values $04 through $0B select Blast Hornet, Blizzard Buffalo, Gravity Beetle, Toxic Seahorse, Volt Catfish, Crush Crawfish, Tunnel Rhino and Neon Tiger in that order. | `39:9CBF`, `03:C8E8`, `13:F2CD`, `13:E51A`, `13:EAE3`, `03:D0CC`, `3F:E66D`, `13:DD29` |
| Low WRAM | $1FDA | 1 | Completion bits 0 through 7 represent Blast Hornet, Blizzard Buffalo, Toxic Seahorse, Neon Tiger, Volt Catfish, Gravity Beetle, Tunnel Rhino and Crush Crawfish in that order. Use the explicit mask, not a shift by setup ID minus four. | `39:A159`, `03:CDAA`, `13:F7CF`, `13:E9D5`, `13:F0CC`, `03:D5C1`, `3F:EB20`, `13:E3B8` |
| Low WRAM | $1F36 | 1 | Ordinary completion increments this byte. Rematch completion replaces it with $80 after selecting checkpoint 1. | `04:D8EF`, `39:A14E`, `03:CD9F`, `13:F7C4`, `13:E9CA`, `13:F0C1`, `03:D5B6`, `3F:EB15`, `13:E3AD` |
| Boss direct page | +$02 | 1 | Entry phase indexes the three-word dispatch by even byte offsets 0, 2 and 4. Offset zero selects admission. The combat code reuses this byte with a different action table. | `39:9C74`, `03:C896`, `13:F26E`, `13:E4C6`, `13:EA9A`, `03:D077`, `3F:E617`, `13:DCD5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Overlap check called with X pointing to the candidate weapon. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Same-bank jump to resolve the first overlap. |
| `39:9C79` | `7F 9C` | `39` | `39:9C7F` | `39:9C76` | Blast Hornet admission is the first word of the three-entry introduction dispatch. |
| `39:9C80` | `CF D8 04` | encoded | `04:D8CF` | `39:9C7F` | Blast Hornet stage comparison at admission. |
| `39:9C8B` | `43 A1` | `39` | `39:A143` | `39:9C8A` | Already-cleared Blast Hornet skips combat and still reaches progression writes. |
| `39:9CC3` | `DC B1 00` | encoded | `00:B1DC` | `39:9CC2` | Blast Hornet long call after selecting setup $04. |
| `39:9DF7` | `D5 D8 04` | encoded | `04:D8D5` | `39:9DF6` | Blast Hornet player-health prepass before recovery. |
| `39:9E04` | `74 CB 04` | encoded | `04:CB74` | `39:9E03` | Blast Hornet checks incoming weapons after the action. |
| `39:A154` | `E1 D8 04` | encoded | `04:D8E1` | `39:A153` | Blast Hornet uses the shared checkpoint return before applying mask $01. |
| `03:C89B` | `A1 C8` | `03` | `03:C8A1` | `03:C898` | Blizzard Buffalo admission is the first word of the three-entry introduction dispatch. |
| `03:C8A2` | `CF D8 04` | encoded | `04:D8CF` | `03:C8A1` | Blizzard Buffalo stage comparison at admission. |
| `03:C8AD` | `8F CD` | `03` | `03:CD8F` | `03:C8AC` | Already-cleared Blizzard Buffalo skips combat and still reaches progression writes. |
| `03:C8EC` | `DC B1 00` | encoded | `00:B1DC` | `03:C8EB` | Blizzard Buffalo long call after selecting setup $05. |
| `03:C9F8` | `D5 D8 04` | encoded | `04:D8D5` | `03:C9F7` | Blizzard Buffalo player-health prepass before recovery. |
| `03:CA0E` | `74 CB 04` | encoded | `04:CB74` | `03:CA0D` | Blizzard Buffalo checks incoming weapons after the action. |
| `03:CDA5` | `E1 D8 04` | encoded | `04:D8E1` | `03:CDA4` | Blizzard Buffalo uses the shared checkpoint return before applying mask $02. |
| `13:F273` | `79 F2` | `13` | `13:F279` | `13:F270` | Gravity Beetle admission is the first word of the three-entry introduction dispatch. |
| `13:F27A` | `CF D8 04` | encoded | `04:D8CF` | `13:F279` | Gravity Beetle stage comparison at admission. |
| `13:F285` | `B4 F7` | `13` | `13:F7B4` | `13:F284` | Already-cleared Gravity Beetle skips combat and still reaches progression writes. |
| `13:F2D1` | `DC B1 00` | encoded | `00:B1DC` | `13:F2D0` | Gravity Beetle long call after selecting setup $06. |
| `13:F3EB` | `D5 D8 04` | encoded | `04:D8D5` | `13:F3EA` | Gravity Beetle player-health prepass before recovery. |
| `13:F3F8` | `74 CB 04` | encoded | `04:CB74` | `13:F3F7` | Gravity Beetle checks incoming weapons after the action. |
| `13:F7CA` | `E1 D8 04` | encoded | `04:D8E1` | `13:F7C9` | Gravity Beetle uses the shared checkpoint return before applying mask $20. |
| `13:E4CB` | `D1 E4` | `13` | `13:E4D1` | `13:E4C8` | Toxic Seahorse admission is the first word of the three-entry introduction dispatch. |
| `13:E4D2` | `CF D8 04` | encoded | `04:D8CF` | `13:E4D1` | Toxic Seahorse stage comparison at admission. |
| `13:E4DD` | `BF E9` | `13` | `13:E9BF` | `13:E4DC` | Already-cleared Toxic Seahorse skips combat and still reaches progression writes. |
| `13:E51E` | `DC B1 00` | encoded | `00:B1DC` | `13:E51D` | Toxic Seahorse long call after selecting setup $07. |
| `13:E642` | `D5 D8 04` | encoded | `04:D8D5` | `13:E641` | Toxic Seahorse player-health prepass before recovery. |
| `13:E64F` | `74 CB 04` | encoded | `04:CB74` | `13:E64E` | Toxic Seahorse checks incoming weapons after the action. |
| `13:E9D0` | `E1 D8 04` | encoded | `04:D8E1` | `13:E9CF` | Toxic Seahorse uses the shared checkpoint return before applying mask $04. |
| `13:EA9F` | `A5 EA` | `13` | `13:EAA5` | `13:EA9C` | Volt Catfish admission is the first word of the three-entry introduction dispatch. |
| `13:EAA6` | `CF D8 04` | encoded | `04:D8CF` | `13:EAA5` | Volt Catfish stage comparison at admission. |
| `13:EAB1` | `B6 F0` | `13` | `13:F0B6` | `13:EAB0` | Already-cleared Volt Catfish skips combat and still reaches progression writes. |
| `13:EAE7` | `DC B1 00` | encoded | `00:B1DC` | `13:EAE6` | Volt Catfish long call after selecting setup $08. |
| `13:EBED` | `D5 D8 04` | encoded | `04:D8D5` | `13:EBEC` | Volt Catfish player-health prepass before recovery. |
| `13:EBFA` | `74 CB 04` | encoded | `04:CB74` | `13:EBF9` | Volt Catfish checks incoming weapons after the action. |
| `13:F0C7` | `E1 D8 04` | encoded | `04:D8E1` | `13:F0C6` | Volt Catfish uses the shared checkpoint return before applying mask $10. |
| `03:D07C` | `82 D0` | `03` | `03:D082` | `03:D079` | Crush Crawfish admission is the first word of the three-entry introduction dispatch. |
| `03:D083` | `CF D8 04` | encoded | `04:D8CF` | `03:D082` | Crush Crawfish stage comparison at admission. |
| `03:D08E` | `AB D5` | `03` | `03:D5AB` | `03:D08D` | Already-cleared Crush Crawfish skips combat and still reaches progression writes. |
| `03:D0D0` | `DC B1 00` | encoded | `00:B1DC` | `03:D0CF` | Crush Crawfish tail jump after selecting setup $09. |
| `03:D1E3` | `D5 D8 04` | encoded | `04:D8D5` | `03:D1E2` | Crush Crawfish player-health prepass before recovery. |
| `03:D1F0` | `74 CB 04` | encoded | `04:CB74` | `03:D1EF` | Crush Crawfish checks incoming weapons after the action. |
| `03:D5BC` | `E1 D8 04` | encoded | `04:D8E1` | `03:D5BB` | Crush Crawfish uses the shared checkpoint return before applying mask $80. |
| `3F:E61C` | `22 E6` | `3F` | `3F:E622` | `3F:E619` | Tunnel Rhino admission is the first word of the three-entry introduction dispatch. |
| `3F:E62F` | `0A EB` | `3F` | `3F:EB0A` | `3F:E62E` | Already-cleared Tunnel Rhino skips combat and still reaches progression writes. |
| `3F:E671` | `DC B1 00` | encoded | `00:B1DC` | `3F:E670` | Tunnel Rhino long call after selecting setup $0A. |
| `3F:E794` | `D5 D8 04` | encoded | `04:D8D5` | `3F:E793` | Tunnel Rhino player-health prepass before recovery. |
| `3F:E7A8` | `74 CB 04` | encoded | `04:CB74` | `3F:E7A7` | Tunnel Rhino checks incoming weapons after the action. |
| `3F:EB1B` | `E1 D8 04` | encoded | `04:D8E1` | `3F:EB1A` | Tunnel Rhino uses the shared checkpoint return before applying mask $40. |
| `13:DCDA` | `E0 DC` | `13` | `13:DCE0` | `13:DCD7` | Neon Tiger admission is the first word of the three-entry introduction dispatch. |
| `13:DCE1` | `CF D8 04` | encoded | `04:D8CF` | `13:DCE0` | Neon Tiger stage comparison at admission. |
| `13:DCEC` | `A2 E3` | `13` | `13:E3A2` | `13:DCEB` | Already-cleared Neon Tiger skips combat and still reaches progression writes. |
| `13:DD2D` | `DC B1 00` | encoded | `00:B1DC` | `13:DD2C` | Neon Tiger long call after selecting setup $0B. |
| `13:DE41` | `D5 D8 04` | encoded | `04:D8D5` | `13:DE40` | Neon Tiger player-health prepass before recovery. |
| `13:DE4E` | `74 CB 04` | encoded | `04:CB74` | `13:DE4D` | Neon Tiger checks incoming weapons after the action. |
| `13:E3B3` | `E1 D8 04` | encoded | `04:D8E1` | `13:E3B2` | Neon Tiger uses the shared checkpoint return before applying mask $08. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:D8CF

Return the stage comparison without converting it to a boolean.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CF   8   8   LDA $1FAE         ; Read the current stage byte. A retains this value on return.
04:D8D2   8   8   CMP #$0C          ; Set Z on stage $0C. C reports unsigned stage >= $0C, so the equality callers must test Z.
04:D8D4   8   8   RTL               ; RTL preserves the result of CMP for the caller's BEQ or BNE.
```

### 04:D8D5

Latch weapon suppression if the player has no remaining HP.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D5   8   8   LDA $09FF         ; Read the player's health byte, independently of the current boss's direct page.
04:D8D8   8   8   AND #$7F          ; Ignore bit 7. Both $00 and $80 count as zero health.
04:D8DA   8   8   BNE $04:D8E0      ; A live player returns immediately, preserving any prior +$30 value.
04:D8DC   8   8   LDA #$01
04:D8DE   8   8   STA $30           ; Overwrite the boss byte with 1. This is a store, so other bits are replaced.
04:D8E0   8   8   RTL               ; Both paths return nonzero in A. There is no early exit from the caller's action here.
```

### 04:D1CA

Handle player flags at admission, separately from combat suppression.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF         ; Read the same player health source used later in combat.
04:D1CD   8   8   AND #$7F
04:D1CF   8   8   BEQ $04:D1EE      ; Zero after masking skips every write in this routine. The caller still resumes.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Bit $10 set selects the alternate flag update at $04:D1E9.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Write $9E to the player control byte.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Clear bit 7 of $0A7D without modifying its other bits.
04:D1E2   8   8   STA $0A46         ; Reuse the $80 mask as the value stored in $0A46.
04:D1E5   8   8   STZ $0A08         ; Clear $0A08 on this path only.
04:D1E8   8   8   RTL
```

### 04:D1E9

Alternate admission flag update.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit 5 of $0A7D, preserving the remaining bits.
04:D1EE   8   8   RTL               ; Zero health also returns here without changing the player bytes.
```

### 04:D8E1

Request the return transition after a rematch.

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   LDA $8917         ; Read one byte from DB:$8917 for a separate external service.
04:D8E4   8   8   JSL $0084BC       ; Call that service before writing the transition fields. Its payload is outside this review.
04:D8E8   8   8   LDA #$01
04:D8EA   8   8   STA $1FB5         ; Set checkpoint 1 before the caller records its own completion mask.
04:D8ED   8   8   LDA #$80
04:D8EF   8   8   STA $1F36         ; Replace the transition byte with $80, independent of its previous value.
04:D8F2   8   8   RTL
```

### 02:D928

Release the current actor without awarding completion.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Switch to word stores while keeping the current actor direct page.
02:D92A  16   8   STZ $00           ; Clear status and the adjacent lifecycle byte.
02:D92C  16   8   STZ $02           ; Clear both local state bytes at +$02 and +$03.
02:D92E  16   8   STZ $0E           ; Clear the +$0E and +$0F pair.
02:D930  16   8   SEP #$20          ; Restore byte A for the long return. Both selector mismatch and completion can tail-jump here.
02:D932   8   8   RTL
```

### 04:CB74

Apply the body gate before iterating weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and widen indices. A remains byte-wide for the body fields.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Write back body health with bit 7 cleared even when the next check rejects this scan.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero body health returns the no-hit result.
04:CB7E   8  16   LDA $30           ; Read the same direct-page byte that $04:D8D5 may have set before the action.
04:CB80   8  16   BNE $04:CBBF      ; Any nonzero value bypasses the complete weapon loop.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero visibility byte also bypasses the loop.
04:CB86   8  16   LDX #$10D8        ; Start at the first 64-byte weapon slot, $10D8.
```

### 04:CB89

Reject inactive or inhibited weapons before the ID-specific tests.

```asm
; Source    M   X   Instruction       Interpretation
04:CB89   8  16   SEP #$20          ; Return to byte A on each iteration. The first entry is already byte-wide.
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip an inactive weapon slot.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip this weapon if its own +$30 is nonzero. X distinguishes it from the body.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; IDs other than $12 proceed to the two whole-scan termination tests.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; For ID $12, a nonzero body +$2F skips only this slot.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise test this slot for overlap.
```

### 04:CBA2

Terminate the scan for two specific IDs or process the first overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; An eligible ID $0C ends the entire scan.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 has the same terminating behavior.
04:CBAA   8  16   JSL $04CC5C       ; The overlap helper returns with byte A and word indices. Its missing-descriptor exits clear carry.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear continues the slot loop.
04:CBB0   8  16   JMP $CEDC         ; Carry set transfers the current weapon to the response logic, with no further iteration here.
```

### 04:CBB3

Advance one slot with a 16-bit comparison.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Widen A and clear carry for the pointer increment.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add 64 bytes per weapon slot.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Continue below $1318. The half-open range includes nine slots, ending at $12D8.
```

### 04:CBBF

Return the no-hit result.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF   8  16   SEP #$30          ; Normalize both widths. Early rejections arrive with byte A and loop exhaustion arrives with word A.
04:CBC1   8   8   LDA #$00          ; Return zero with Z set and N clear.
04:CBC3   8   8   RTL
```

### 39:9C74

Blast Hornet entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
39:9C74   8   8   LDX $02           ; Read the entry phase as a byte offset.
39:9C76   8   8   JMP ($9C79,X)     ; Use the program-bank word at $9C79 for phase 0. The next two words belong to later entry phases.
```

### 39:9C7F

Blast Hornet stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
39:9C7F   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
39:9C83   8   8   BEQ $39:9C8D      ; Stage $0C jumps directly to the player action check without a local selector comparison.
39:9C85   8   8   BIT $1FBE         ; BIT copies bit 6 of $1FBE into V.
39:9C88   8   8   BVC $39:9C92      ; V clear admits the ordinary encounter without the rematch wait.
39:9C8A   8   8   JMP $A143         ; An already cleared room jumps to the Blast Hornet completion path.
```

### 39:9C8D

Blast Hornet final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
39:9C8D   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
39:9C90   8   8   BNE $39:9CC6      ; A nonzero action returns via the local RTL and leaves the candidate pending.
39:9C92   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 39:9CB7

Blast Hornet rematch setup $04.

```asm
; Source    M   X   Instruction       Interpretation
39:9CB7   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
39:9CBB   8   8   BNE $39:9CC6      ; Ordinary stages skip the rematch setup request.
39:9CBD   8   8   LDA #$04
39:9CBF   8   8   STA $1F18         ; Write setup $04. This ID is separate from completion mask $01.
39:9CC2   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
39:9CC6   8   8   RTL
```

### 39:9DF6

Blast Hornet combat call order.

```asm
; Source    M   X   Instruction       Interpretation
39:9DF6   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
39:9DFA   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
39:9DFE   8   8   LDX $02
39:9E00   8   8   JSR ($9E76,X)     ; Call the current Blast Hornet action before the weapon scan.
39:9E03   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 39:A143

Blast Hornet ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
39:A143   8   8   JSL $04D8CF       ; Recheck stage on exit.
39:A147   8   8   BEQ $39:A153      ; A rematch bypasses the ordinary $1FBE write.
39:A149   8   8   LDA #$FF
39:A14B   8   8   STA $1FBE         ; Replace $1FBE with $FF, including bit 6 tested on admission.
39:A14E   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
39:A151   8   8   BRA $39:A15C      ; Skip the rematch path and release the actor.
```

### 39:A153

Blast Hornet rematch completion mask $01.

```asm
; Source    M   X   Instruction       Interpretation
39:A153   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
39:A157   8   8   LDA #$01
39:A159   8   8   TSB $1FDA         ; OR $01 into $1FDA, preserving the previous rematch bits.
39:A15C   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 03:C896

Blizzard Buffalo entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C896   8   8   LDX $02           ; Read the entry phase as a byte offset.
03:C898   8   8   JMP ($C89B,X)     ; Use the program-bank word at $C89B for phase 0. The next two words belong to later entry phases.
```

### 03:C8A1

Blizzard Buffalo stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
03:C8A1   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
03:C8A5   8   8   BEQ $03:C8AF      ; Stage $0C jumps directly to the player action check without a local selector comparison.
03:C8A7   8   8   BIT $1FC8         ; BIT copies bit 6 of $1FC8 into V.
03:C8AA   8   8   BVC $03:C8B4      ; V clear admits the ordinary encounter without the rematch wait.
03:C8AC   8   8   JMP $CD8F         ; An already cleared room jumps to the Blizzard Buffalo completion path.
```

### 03:C8AF

Blizzard Buffalo final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
03:C8AF   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
03:C8B2   8   8   BNE $03:C8EF      ; A nonzero action returns via the local RTL and leaves the candidate pending.
03:C8B4   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 03:C8E0

Blizzard Buffalo rematch setup $05.

```asm
; Source    M   X   Instruction       Interpretation
03:C8E0   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
03:C8E4   8   8   BNE $03:C8EF      ; Ordinary stages skip the rematch setup request.
03:C8E6   8   8   LDA #$05
03:C8E8   8   8   STA $1F18         ; Write setup $05. This ID is separate from completion mask $02.
03:C8EB   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
03:C8EF   8   8   RTL
```

### 03:C9F7

Blizzard Buffalo combat call order.

```asm
; Source    M   X   Instruction       Interpretation
03:C9F7   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
03:C9FB   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
03:C9FF   8   8   LDA #$FF
03:CA01   8   8   STA $2126         ; Write $FF to the first window boundary before dispatch.
03:CA04   8   8   INC A
03:CA05   8   8   STA $2127         ; The byte increment wraps to zero for the second boundary.
03:CA08   8   8   LDX $02
03:CA0A   8   8   JSR ($CA97,X)     ; Call the current Blizzard Buffalo action before the weapon scan.
03:CA0D   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 03:CD8F

Blizzard Buffalo completion prelude.

```asm
; Source    M   X   Instruction       Interpretation
03:CD8F   8   8   LDA #$80
03:CD91   8   8   TRB $1F3F         ; Remove bit 7 of $1F3F before the stage comparison, including the already-cleared route.
```

### 03:CD94

Blizzard Buffalo ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
03:CD94   8   8   JSL $04D8CF       ; Recheck stage on exit.
03:CD98   8   8   BEQ $03:CDA4      ; A rematch bypasses the ordinary $1FC8 write.
03:CD9A   8   8   LDA #$FF
03:CD9C   8   8   STA $1FC8         ; Replace $1FC8 with $FF, including bit 6 tested on admission.
03:CD9F   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
03:CDA2   8   8   BRA $03:CDAD      ; Skip the rematch path and release the actor.
```

### 03:CDA4

Blizzard Buffalo rematch completion mask $02.

```asm
; Source    M   X   Instruction       Interpretation
03:CDA4   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
03:CDA8   8   8   LDA #$02
03:CDAA   8   8   TSB $1FDA         ; OR $02 into $1FDA, preserving the previous rematch bits.
03:CDAD   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 13:F26E

Gravity Beetle entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:F26E   8   8   LDX $02           ; Read the entry phase as a byte offset.
13:F270   8   8   JMP ($F273,X)     ; Use the program-bank word at $F273 for phase 0. The next two words belong to later entry phases.
```

### 13:F279

Gravity Beetle stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
13:F279   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
13:F27D   8   8   BEQ $13:F287      ; Stage $0C requires selection $06 before testing the player action.
13:F27F   8   8   BIT $1FC6         ; BIT copies bit 6 of $1FC6 into V.
13:F282   8   8   BVC $13:F297      ; V clear admits the ordinary encounter without the rematch wait.
13:F284   8   8   JMP $F7B4         ; An already cleared room jumps to the Gravity Beetle completion path.
```

### 13:F287

Gravity Beetle room selection.

```asm
; Source    M   X   Instruction       Interpretation
13:F287   8   8   LDA $1FE0         ; Read the selected rematch encounter.
13:F28A   8   8   CMP #$06
13:F28C   8   8   BEQ $13:F292      ; Only selection $06 reaches the player-action gate.
13:F28E   8   8   JML $02D928       ; Wrong selection releases this actor immediately without completion writes.
```

### 13:F292

Gravity Beetle final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
13:F292   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
13:F295   8   8   BNE $13:F2D4      ; A nonzero action returns via the local RTL and leaves the candidate pending.
13:F297   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 13:F2C5

Gravity Beetle rematch setup $06.

```asm
; Source    M   X   Instruction       Interpretation
13:F2C5   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
13:F2C9   8   8   BNE $13:F2D4      ; Ordinary stages skip the rematch setup request.
13:F2CB   8   8   LDA #$06
13:F2CD   8   8   STA $1F18         ; Write setup $06. This ID is separate from completion mask $20.
13:F2D0   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
13:F2D4   8   8   RTL
```

### 13:F3EA

Gravity Beetle combat call order.

```asm
; Source    M   X   Instruction       Interpretation
13:F3EA   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
13:F3EE   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
13:F3F2   8   8   LDX $02
13:F3F4   8   8   JSR ($F495,X)     ; Call the current Gravity Beetle action before the weapon scan.
13:F3F7   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 13:F7B4

Gravity Beetle completion prelude.

```asm
; Source    M   X   Instruction       Interpretation
13:F7B4   8   8   LDA #$80
13:F7B6   8   8   TRB $1F3F         ; Remove bit 7 of $1F3F before the stage comparison, including the already-cleared route.
```

### 13:F7B9

Gravity Beetle ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
13:F7B9   8   8   JSL $04D8CF       ; Recheck stage on exit.
13:F7BD   8   8   BEQ $13:F7C9      ; A rematch bypasses the ordinary $1FC6 write.
13:F7BF   8   8   LDA #$FF
13:F7C1   8   8   STA $1FC6         ; Replace $1FC6 with $FF, including bit 6 tested on admission.
13:F7C4   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
13:F7C7   8   8   BRA $13:F7D2      ; Skip the rematch path and release the actor.
```

### 13:F7C9

Gravity Beetle rematch completion mask $20.

```asm
; Source    M   X   Instruction       Interpretation
13:F7C9   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
13:F7CD   8   8   LDA #$20
13:F7CF   8   8   TSB $1FDA         ; OR $20 into $1FDA, preserving the previous rematch bits.
13:F7D2   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 13:E4C6

Toxic Seahorse entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:E4C6   8   8   LDX $02           ; Read the entry phase as a byte offset.
13:E4C8   8   8   JMP ($E4CB,X)     ; Use the program-bank word at $E4CB for phase 0. The next two words belong to later entry phases.
```

### 13:E4D1

Toxic Seahorse stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
13:E4D1   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
13:E4D5   8   8   BEQ $13:E4DF      ; Stage $0C requires selection $07 before testing the player action.
13:E4D7   8   8   BIT $1FBC         ; BIT copies bit 6 of $1FBC into V.
13:E4DA   8   8   BVC $13:E4EF      ; V clear admits the ordinary encounter without the rematch wait.
13:E4DC   8   8   JMP $E9BF         ; An already cleared room jumps to the Toxic Seahorse completion path.
```

### 13:E4DF

Toxic Seahorse room selection.

```asm
; Source    M   X   Instruction       Interpretation
13:E4DF   8   8   LDA $1FE0         ; Read the selected rematch encounter.
13:E4E2   8   8   CMP #$07
13:E4E4   8   8   BEQ $13:E4EA      ; Only selection $07 reaches the player-action gate.
13:E4E6   8   8   JML $02D928       ; Wrong selection releases this actor immediately without completion writes.
```

### 13:E4EA

Toxic Seahorse final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
13:E4EA   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
13:E4ED   8   8   BNE $13:E521      ; A nonzero action returns via the local RTL and leaves the candidate pending.
13:E4EF   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 13:E512

Toxic Seahorse rematch setup $07.

```asm
; Source    M   X   Instruction       Interpretation
13:E512   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
13:E516   8   8   BNE $13:E521      ; Ordinary stages skip the rematch setup request.
13:E518   8   8   LDA #$07
13:E51A   8   8   STA $1F18         ; Write setup $07. This ID is separate from completion mask $04.
13:E51D   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
13:E521   8   8   RTL
```

### 13:E641

Toxic Seahorse combat call order.

```asm
; Source    M   X   Instruction       Interpretation
13:E641   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
13:E645   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
13:E649   8   8   LDX $02
13:E64B   8   8   JSR ($E6C8,X)     ; Call the current Toxic Seahorse action before the weapon scan.
13:E64E   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 13:E9BF

Toxic Seahorse ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
13:E9BF   8   8   JSL $04D8CF       ; Recheck stage on exit.
13:E9C3   8   8   BEQ $13:E9CF      ; A rematch bypasses the ordinary $1FBC write.
13:E9C5   8   8   LDA #$FF
13:E9C7   8   8   STA $1FBC         ; Replace $1FBC with $FF, including bit 6 tested on admission.
13:E9CA   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
13:E9CD   8   8   BRA $13:E9D8      ; Skip the rematch path and release the actor.
```

### 13:E9CF

Toxic Seahorse rematch completion mask $04.

```asm
; Source    M   X   Instruction       Interpretation
13:E9CF   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
13:E9D3   8   8   LDA #$04
13:E9D5   8   8   TSB $1FDA         ; OR $04 into $1FDA, preserving the previous rematch bits.
13:E9D8   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 13:EA9A

Volt Catfish entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:EA9A   8   8   LDX $02           ; Read the entry phase as a byte offset.
13:EA9C   8   8   JMP ($EA9F,X)     ; Use the program-bank word at $EA9F for phase 0. The next two words belong to later entry phases.
```

### 13:EAA5

Volt Catfish stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
13:EAA5   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
13:EAA9   8   8   BEQ $13:EAB3      ; Stage $0C jumps directly to the player action check without a local selector comparison.
13:EAAB   8   8   BIT $1FC0         ; BIT copies bit 6 of $1FC0 into V.
13:EAAE   8   8   BVC $13:EAB8      ; V clear admits the ordinary encounter without the rematch wait.
13:EAB0   8   8   JMP $F0B6         ; An already cleared room jumps to the Volt Catfish completion path.
```

### 13:EAB3

Volt Catfish final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
13:EAB3   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
13:EAB6   8   8   BNE $13:EAEA      ; A nonzero action returns via the local RTL and leaves the candidate pending.
13:EAB8   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 13:EADB

Volt Catfish rematch setup $08.

```asm
; Source    M   X   Instruction       Interpretation
13:EADB   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
13:EADF   8   8   BNE $13:EAEA      ; Ordinary stages skip the rematch setup request.
13:EAE1   8   8   LDA #$08
13:EAE3   8   8   STA $1F18         ; Write setup $08. This ID is separate from completion mask $10.
13:EAE6   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
13:EAEA   8   8   RTL
```

### 13:EBEC

Volt Catfish combat call order.

```asm
; Source    M   X   Instruction       Interpretation
13:EBEC   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
13:EBF0   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
13:EBF4   8   8   LDX $02
13:EBF6   8   8   JSR ($EC8E,X)     ; Call the current Volt Catfish action before the weapon scan.
13:EBF9   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 13:F0B6

Volt Catfish ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
13:F0B6   8   8   JSL $04D8CF       ; Recheck stage on exit.
13:F0BA   8   8   BEQ $13:F0C6      ; A rematch bypasses the ordinary $1FC0 write.
13:F0BC   8   8   LDA #$FF
13:F0BE   8   8   STA $1FC0         ; Replace $1FC0 with $FF, including bit 6 tested on admission.
13:F0C1   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
13:F0C4   8   8   BRA $13:F0CF      ; Skip the rematch path and release the actor.
```

### 13:F0C6

Volt Catfish rematch completion mask $10.

```asm
; Source    M   X   Instruction       Interpretation
13:F0C6   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
13:F0CA   8   8   LDA #$10
13:F0CC   8   8   TSB $1FDA         ; OR $10 into $1FDA, preserving the previous rematch bits.
13:F0CF   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 03:D077

Crush Crawfish entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:D077   8   8   LDX $02           ; Read the entry phase as a byte offset.
03:D079   8   8   JMP ($D07C,X)     ; Use the program-bank word at $D07C for phase 0. The next two words belong to later entry phases.
```

### 03:D082

Crush Crawfish stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
03:D082   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
03:D086   8   8   BEQ $03:D090      ; Stage $0C requires selection $09 before testing the player action.
03:D088   8   8   BIT $1FC2         ; BIT copies bit 6 of $1FC2 into V.
03:D08B   8   8   BVC $03:D0A0      ; V clear admits the ordinary encounter without the rematch wait.
03:D08D   8   8   JMP $D5AB         ; An already cleared room jumps to the Crush Crawfish completion path.
```

### 03:D090

Crush Crawfish room selection.

```asm
; Source    M   X   Instruction       Interpretation
03:D090   8   8   LDA $1FE0         ; Read the selected rematch encounter.
03:D093   8   8   CMP #$09
03:D095   8   8   BEQ $03:D09B      ; Only selection $09 reaches the player-action gate.
03:D097   8   8   JML $02D928       ; Wrong selection releases this actor immediately without completion writes.
```

### 03:D09B

Crush Crawfish final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
03:D09B   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
03:D09E   8   8   BNE $03:D0D3      ; A nonzero action returns via the local RTL and leaves the candidate pending.
03:D0A0   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 03:D0C3

Crush Crawfish rematch setup $09.

```asm
; Source    M   X   Instruction       Interpretation
03:D0C3   8   8   LDA $1FAE         ; Read the stage byte directly for the inline comparison.
03:D0C6   8   8   CMP #$0C          ; Use the same $0C equality test as the common helper.
03:D0C8   8   8   BNE $03:D0D3      ; Ordinary stages skip the rematch setup request.
03:D0CA   8   8   LDA #$09
03:D0CC   8   8   STA $1F18         ; Write setup $09. This ID is separate from completion mask $80.
03:D0CF   8   8   JML $00B1DC       ; Tail-jump to the setup routine. The ordinary path reaches the local RTL.
```

### 03:D0D3

Crush Crawfish waiting or ordinary return.

```asm
; Source    M   X   Instruction       Interpretation
03:D0D3   8   8   RTL               ; Reached without invoking the rematch setup.
```

### 03:D1E2

Crush Crawfish combat call order.

```asm
; Source    M   X   Instruction       Interpretation
03:D1E2   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
03:D1E6   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
03:D1EA   8   8   LDX $02
03:D1EC   8   8   JSR ($D2A3,X)     ; Call the current Crush Crawfish action before the weapon scan.
03:D1EF   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 03:D5AB

Crush Crawfish ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
03:D5AB   8   8   JSL $04D8CF       ; Recheck stage on exit.
03:D5AF   8   8   BEQ $03:D5BB      ; A rematch bypasses the ordinary $1FC2 write.
03:D5B1   8   8   LDA #$FF
03:D5B3   8   8   STA $1FC2         ; Replace $1FC2 with $FF, including bit 6 tested on admission.
03:D5B6   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
03:D5B9   8   8   BRA $03:D5C4      ; Skip the rematch path and release the actor.
```

### 03:D5BB

Crush Crawfish rematch completion mask $80.

```asm
; Source    M   X   Instruction       Interpretation
03:D5BB   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
03:D5BF   8   8   LDA #$80
03:D5C1   8   8   TSB $1FDA         ; OR $80 into $1FDA, preserving the previous rematch bits.
03:D5C4   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 3F:E617

Tunnel Rhino entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3F:E617   8   8   LDX $02           ; Read the entry phase as a byte offset.
3F:E619   8   8   JMP ($E61C,X)     ; Use the program-bank word at $E61C for phase 0. The next two words belong to later entry phases.
```

### 3F:E622

Tunnel Rhino stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
3F:E622   8   8   LDA $1FAE         ; Read stage directly for the inline equivalent of the shared comparison.
3F:E625   8   8   CMP #$0C          ; Compare the stage against $0C in the caller.
3F:E627   8   8   BEQ $3F:E631      ; Stage $0C requires selection $0A before testing the player action.
3F:E629   8   8   BIT $1FCA         ; BIT copies bit 6 of $1FCA into V.
3F:E62C   8   8   BVC $3F:E641      ; V clear admits the ordinary encounter without the rematch wait.
3F:E62E   8   8   JMP $EB0A         ; An already cleared room jumps to the Tunnel Rhino completion path.
```

### 3F:E631

Tunnel Rhino room selection.

```asm
; Source    M   X   Instruction       Interpretation
3F:E631   8   8   LDA $1FE0         ; Read the selected rematch encounter.
3F:E634   8   8   CMP #$0A
3F:E636   8   8   BEQ $3F:E63C      ; Only selection $0A reaches the player-action gate.
3F:E638   8   8   JML $02D928       ; Wrong selection releases this actor immediately without completion writes.
```

### 3F:E63C

Tunnel Rhino final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
3F:E63C   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
3F:E63F   8   8   BNE $3F:E674      ; A nonzero action returns via the local RTL and leaves the candidate pending.
3F:E641   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 3F:E664

Tunnel Rhino rematch setup $0A.

```asm
; Source    M   X   Instruction       Interpretation
3F:E664   8   8   LDA $1FAE         ; Read the stage byte directly for the inline comparison.
3F:E667   8   8   CMP #$0C          ; Use the same $0C equality test as the common helper.
3F:E669   8   8   BNE $3F:E674      ; Ordinary stages skip the rematch setup request.
3F:E66B   8   8   LDA #$0A
3F:E66D   8   8   STA $1F18         ; Write setup $0A. This ID is separate from completion mask $40.
3F:E670   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
3F:E674   8   8   RTL
```

### 3F:E793

Tunnel Rhino combat call order.

```asm
; Source    M   X   Instruction       Interpretation
3F:E793   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
3F:E797   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
3F:E79B   8   8   LDX $02
3F:E79D   8   8   JSR ($E84F,X)     ; Call the current Tunnel Rhino action before the weapon scan.
3F:E7A0   8   8   LDA $36
3F:E7A2   8   8   BNE $3F:E7A7      ; Nonzero +$36 bypasses the additional local helper.
3F:E7A4   8   8   JSR $EB88         ; Run the local helper before the weapon pass.
3F:E7A7   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 3F:EB0A

Tunnel Rhino ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB0A   8   8   JSL $04D8CF       ; Recheck stage on exit.
3F:EB0E   8   8   BEQ $3F:EB1A      ; A rematch bypasses the ordinary $1FCA write.
3F:EB10   8   8   LDA #$FF
3F:EB12   8   8   STA $1FCA         ; Replace $1FCA with $FF, including bit 6 tested on admission.
3F:EB15   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
3F:EB18   8   8   BRA $3F:EB23      ; Skip the rematch path and release the actor.
```

### 3F:EB1A

Tunnel Rhino rematch completion mask $40.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB1A   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
3F:EB1E   8   8   LDA #$40
3F:EB20   8   8   TSB $1FDA         ; OR $40 into $1FDA, preserving the previous rematch bits.
3F:EB23   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

### 13:DCD5

Neon Tiger entry dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:DCD5   8   8   LDX $02           ; Read the entry phase as a byte offset.
13:DCD7   8   8   JMP ($DCDA,X)     ; Use the program-bank word at $DCDA for phase 0. The next two words belong to later entry phases.
```

### 13:DCE0

Neon Tiger stage and ordinary ownership gate.

```asm
; Source    M   X   Instruction       Interpretation
13:DCE0   8   8   JSL $04D8CF       ; Call the shared stage comparison with byte A.
13:DCE4   8   8   BEQ $13:DCEE      ; Stage $0C requires selection $0B before testing the player action.
13:DCE6   8   8   BIT $1FC4         ; BIT copies bit 6 of $1FC4 into V.
13:DCE9   8   8   BVC $13:DCFE      ; V clear admits the ordinary encounter without the rematch wait.
13:DCEB   8   8   JMP $E3A2         ; An already cleared room jumps to the Neon Tiger completion path.
```

### 13:DCEE

Neon Tiger room selection.

```asm
; Source    M   X   Instruction       Interpretation
13:DCEE   8   8   LDA $1FE0         ; Read the selected rematch encounter.
13:DCF1   8   8   CMP #$0B
13:DCF3   8   8   BEQ $13:DCF9      ; Only selection $0B reaches the player-action gate.
13:DCF5   8   8   JML $02D928       ; Wrong selection releases this actor immediately without completion writes.
```

### 13:DCF9

Neon Tiger final admission condition.

```asm
; Source    M   X   Instruction       Interpretation
13:DCF9   8   8   LDA $09DA         ; Only the rematch route tests the player's action here.
13:DCFC   8   8   BNE $13:DD30      ; A nonzero action returns via the local RTL and leaves the candidate pending.
13:DCFE   8   8   JSL $04D1CA       ; Both accepted routes run the shared player admission helper.
```

### 13:DD21

Neon Tiger rematch setup $0B.

```asm
; Source    M   X   Instruction       Interpretation
13:DD21   8   8   JSL $04D8CF       ; Compare stage again after admission setup.
13:DD25   8   8   BNE $13:DD30      ; Ordinary stages skip the rematch setup request.
13:DD27   8   8   LDA #$0B
13:DD29   8   8   STA $1F18         ; Write setup $0B. This ID is separate from completion mask $08.
13:DD2C   8   8   JSL $00B1DC       ; Request the selected rematch setup, then return to the caller.
13:DD30   8   8   RTL
```

### 13:DE40

Neon Tiger combat call order.

```asm
; Source    M   X   Instruction       Interpretation
13:DE40   8   8   JSL $04D8D5       ; Test the player's masked HP and conditionally overwrite the boss suppression byte.
13:DE44   8   8   JSL $02DF64       ; Recovery runs regardless of the previous result.
13:DE48   8   8   LDX $02
13:DE4A   8   8   JSR ($DEC0,X)     ; Call the current Neon Tiger action before the weapon scan.
13:DE4D   8   8   JSL $04CB74       ; The weapon pass reads +$30 after the action. Its return is consumed by the subsequent combat logic.
```

### 13:E3A2

Neon Tiger ordinary completion.

```asm
; Source    M   X   Instruction       Interpretation
13:E3A2   8   8   JSL $04D8CF       ; Recheck stage on exit.
13:E3A6   8   8   BEQ $13:E3B2      ; A rematch bypasses the ordinary $1FC4 write.
13:E3A8   8   8   LDA #$FF
13:E3AA   8   8   STA $1FC4         ; Replace $1FC4 with $FF, including bit 6 tested on admission.
13:E3AD   8   8   INC $1F36         ; Increment the transition byte on an ordinary completion.
13:E3B0   8   8   BRA $13:E3BB      ; Skip the rematch path and release the actor.
```

### 13:E3B2

Neon Tiger rematch completion mask $08.

```asm
; Source    M   X   Instruction       Interpretation
13:E3B2   8   8   JSL $04D8E1       ; Request a checkpoint return before modifying the completion mask.
13:E3B6   8   8   LDA #$08
13:E3B8   8   8   TSB $1FDA         ; OR $08 into $1FDA, preserving the previous rematch bits.
13:E3BB   8   8   JML $02D928       ; The ordinary and rematch exits converge on the actor release.
```

## Sources

- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `XSharp.Bosses.X3/GravityBeetle.cs`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Bosses.X3/BlizzardBuffalo.cs`
- `XSharp.Bosses.X3/ToxicSeahorse.cs`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `docs/bosses/encounters/X3-BlizzardBuffalo.md`
- `docs/bosses/encounters/X3-GravityBeetle.md`
- `docs/bosses/encounters/X3-ToxicSeahorse.md`
- `docs/bosses/encounters/X3-VoltCatfish.md`
- `docs/bosses/encounters/X3-CrushCrawfish.md`
- `docs/bosses/encounters/X3-TunnelRhino.md`
- `docs/bosses/encounters/X3-NeonTiger.md`

## Open questions

- GravityBeetle.cs, ToxicSeahorse.cs, BlastHornet.cs and BlizzardBuffalo.cs return from OnThink before ordinary controller advancement when the player is dying or has zero health. In a dispatched native combat update, $04:D8D5 instead writes +$30 and the sampled callers still run recovery and action selection. A trace of the outer game scheduler is needed to tell whether combat updates actually continue during player death. The local control-flow difference alone does not establish a visible discrepancy.
- The three candidates without a local $1FE0 check may still be filtered by room loading or activation elsewhere. The setup transfer at $00:B1DC, portal placement, completion persistence and transition timing are outside this review.
- Check the intervening action for writes to +$30 before assuming suppression lasts through the weapon pass. Overlap geometry, damage response and player contact are separate operations. No live test, emulator run or build was performed.
