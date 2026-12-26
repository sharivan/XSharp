# X3 — Charged Gravity Well weapon $15 in the $F7A8 pool

Equipment $0C with charge byte four selects ID $15 in the dynamic X3 weapon pool. The charged Gravity Well waits for the player marker, rises, then maintains a timed field. Each active scan checks two receiver pools and converts small slots before attempting a particle every fourth scan. The expiry predicate can extend the field one update at a time. No stage-placement family is assigned to this weapon table.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon direct page | +$00 | 1 | Weapon status. The restricted scan dispatches only if bit 7 is set. | `80:DBA7`, `80:DBC9`, `80:DBCD`, `04:A476` |
| Weapon direct page | +$01 | 1 | Primary routine offset. Zero initializes, offsets two through eight dispatch phases, ten releases. | `01:B915`, `01:B928`, `01:B98C` |
| Weapon direct page | +$02 | 1 | Secondary phase, normally zero for pose check, two for rise and four for field. | `01:B96C`, `01:B98E`, `01:B998`, `01:B9B9` |
| Weapon direct page | +$05 | 2 | Integer X, copied from the launch calculation without resetting fraction +$04. | `80:DBF1`, `01:8C89` |
| Weapon direct page | +$08 | 2 | Integer Y, copied without resetting fraction +$07. | `80:DBF5`, `01:8C9F` |
| Weapon direct page | +$0A | 1 | Local weapon table selector $15. | `80:DBFF`, `04:A547` |
| Weapon direct page | +$0E | 1 | Low bits carry camera eligibility into the next rise update. Bit 7 is cleared before dispatch. | `80:DBFD`, `01:B9A2`, `01:B9A9` |
| Weapon direct page | +$11 | 1 | Inherited player bits $70 plus $06, copied to particles. | `01:B940`, `01:BA03`, `01:8CA7` |
| Weapon direct page | +$1A | 2 | Horizontal velocity initialized to zero. | `01:B965` |
| Weapon direct page | +$1C | 2 | Upward-positive velocity in subpixels, initially zero. The rise adds 64 per update. | `01:B967`, `01:B9A5` |
| Weapon direct page | +$1E | 1 | Signed vertical acceleration byte $C0, subtracted from velocity by the common integrator. | `01:B95C`, `01:B9A5` |
| Weapon direct page | +$1F | 1 | Horizontal acceleration initialized to zero. | `01:B958` |
| Weapon direct page | +$22 | 2 | Previous integer X stored by normal scan. | `80:DBF3` |
| Weapon direct page | +$24 | 2 | Previous integer Y stored by normal scan. | `80:DBF7` |
| Weapon direct page | +$30 | 1 | Raised at initialization and cleared when the field becomes active. | `01:B937`, `01:B9BD` |
| Weapon direct page | +$37 | 2 | Countdown word initialized to 300 and extended one step at a time while pending. | `01:B963`, `01:B9C2`, `01:B9CB` |
| Weapon direct page | +$39 | 1 | Byte clock selecting every fourth active scan and alternating halves by bit 2. | `01:B9EA`, `01:B9ED`, `01:BA2E`, `01:BA30` |
| Low WRAM | $0000 | 2 | Scratch result for the pending search. Reused as the partial X coordinate for a particle. | `01:BA89`, `01:BAA6`, `01:BABA`, `01:BA2B` |
| Low WRAM | $0002 | 1 | Receiver delay set to one. | `01:B9DC` |
| Low WRAM | $0010 | 2 | Receiver stride $0040. | `01:BA5E`, `01:BA72`, `01:BAAF` |
| Low WRAM | $0014 | 2 | Exclusive end address of each receiver range. | `01:BA64`, `01:BA78`, `01:BAB2` |
| Low WRAM | $09DA | 1 | Player action must equal $6E while waiting. | `01:B983` |
| Low WRAM | $09E7 | 1 | Player release marker bit 6. | `01:B991`, `01:B994` |
| Low WRAM | $0A0D | 1 | Player active count, incremented through +$35 on activation and decremented on weapon release. | `01:BABE`, `04:A474` |
| Low WRAM | $0A55 | 1 | Counter incremented on initialization and decremented on release. | `01:B92A`, `01:BAC1` |
| Low WRAM | $1FD1 | 2 | Bit 1 selects -44 instead of -36 for the launch offset. | `01:8C8B`, `01:8C8E` |
| Low WRAM | $1FFF | 1 | Bit 3 is cleared on normal expiry before cleanup is scheduled. | `01:B9D3`, `04:A268`, `04:A2A4` |
| Receiver indexed by Y | +$00 | 1 | Nonzero receiver status. | `01:BA8E` |
| Receiver indexed by Y | +$01 | 1 | Primary routine must be six. | `01:BA93`, `01:BA96` |
| Receiver indexed by Y | +$0E | 1 | An eligible pending record requires a zero visibility byte. | `01:BA9A` |
| Receiver indexed by Y | +$33 | 1 | Response bit 6 must be set. | `01:BA9F`, `01:BAA2` |
| Particle indexed by X | +$00 | 1 | Allocated particle status $88. | `01:B9FB` |
| Particle indexed by X | +$02 | 1 | Secondary routine offset $1C. | `01:BA1B` |
| Particle indexed by X | +$05 | 2 | Camera-relative X, offset 0 through 255 depending on clock bit 2 and the second random draw. | `01:BA3C` |
| Particle indexed by X | +$08 | 2 | Camera Y plus 224. | `01:BA46` |
| Particle indexed by X | +$0A | 1 | Family 1 ID $10. | `01:BA00` |
| Particle indexed by X | +$0B | 1 | Parameter in the range 3 through 6 from the first draw. | `01:BA16` |
| Particle indexed by X | +$11 | 1 | Copied weapon attributes. | `01:BA05` |
| Particle indexed by X | +$1A | 2 | Initial horizontal velocity zero. | `01:BA49` |
| Particle indexed by X | +$1C | 2 | Initial upward velocity $1000. | `01:BA4F` |
| Particle indexed by X | +$1E | 2 | Both acceleration bytes cleared. | `01:BA52` |
| Player direct page | +$03 | 1 | Player-side action offset for this equipment selection. | `04:A25B`, `04:A270`, `04:A289`, `04:A2AB` |
| Player direct page | +$33 | 1 | Player equipment selector $0C for Gravity Well. | `04:A255`, `04:A257`, `04:A53A` |
| Player direct page | +$5E | 1 | Bit 2 selects the ground launch sequence. | `04:A274`, `04:A276` |
| Player direct page | +$59 | 1 | Player charge state checked for weapon eligibility and cleared when the firing branch returns. | `04:A4CA`, `04:A4C7` |
| Player direct page | +$35 | 1 | Active weapon count consulted by the higher charge branch for selector $0C. | `04:A4E6`, `04:A474` |
| Low WRAM | $0004 | 2 | Offset in bytes from the normal selector row to the charged row, $0B when charge is four. | `04:A596`, `04:A5CD`, `04:A53E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7D2` | `5D F8` | `80` | `80:F85D` | `80:DC03` | Weapon selector $15 selects the word at $F7A8 + $2A in bank $80. |
| `80:F85E` | `15 B9 01` | encoded | `01:B915` | `80:F85D` | Charged Gravity Well entry, with a full three-byte address. |
| `01:B9A6` | `C2 D7 02` | encoded | `02:D7C2` | `01:B9A5` | Move the rising field using signed acceleration. |
| `01:B9B6` | `36 D6 02` | encoded | `02:D636` | `01:B9B5` | Tail call to the camera and visibility handler. |
| `01:B9C7` | `58 BA` | `01` | `01:BA58` | `01:B9C6` | Use carry as the pending-receiver result. |
| `01:B9E0` | `AB A5` | `01` | `01:A5AB` | `01:B9DF` | Scan the fifteen slots from $0D18. |
| `01:B9E3` | `BE A5` | `01` | `01:A5BE` | `01:B9E2` | Scan the eight slots from $1318. |
| `01:B9E6` | `28 A6` | `01` | `01:A628` | `01:B9E5` | Scan forty $20-byte slots and remap eligible IDs to family 1 selector $07. |
| `01:BA6B` | `89 BA` | `01` | `01:BA89` | `01:BA6A` | First pending-receiver test. |
| `01:BA7F` | `89 BA` | `01` | `01:BA89` | `01:BA7E` | Second pending-receiver test. |
| `01:B91A` | `26 B9` | `01` | `01:B926` | `01:B917` | Initialize at offset zero. |
| `01:B91C` | `6C B9` | `01` | `01:B96C` | `01:B917` | Primary $02 selects the phase dispatcher. |
| `01:B91E` | `6C B9` | `01` | `01:B96C` | `01:B917` | Primary $04 also selects the phase dispatcher. |
| `01:B920` | `6C B9` | `01` | `01:B96C` | `01:B917` | Primary $06 also selects the phase dispatcher. |
| `01:B922` | `6C B9` | `01` | `01:B96C` | `01:B917` | Primary $08 also selects the phase dispatcher. |
| `01:B924` | `BE BA` | `01` | `01:BABE` | `01:B917` | Primary $0A decrements counters and releases the slot. |
| `01:B971` | `83 B9` | `01` | `01:B983` | `01:B96E` | Offset zero requires the player pose and release marker. |
| `01:B973` | `A5 B9` | `01` | `01:B9A5` | `01:B96E` | Offset two rises until camera eligibility clears. |
| `01:B975` | `C0 B9` | `01` | `01:B9C0` | `01:B96E` | Offset four counts down, scans and maintains the field. |
| `01:B99D` | `7C 8C 01` | encoded | `01:8C7C` | `01:B99C` | Player-relative launch helper called after the marker succeeds. |
| `01:B9F4` | `59 D8 02` | encoded | `02:D859` | `01:B9F3` | Scan forty status words from $1818 to $1CF8 in steps of $20. Success sets Z and failure clears it. |
| `01:BA0D` | `35 BE 04` | encoded | `04:BE35` | `01:BA0C` | Consume one shared seed update for the particle parameter. |
| `01:BA21` | `35 BE 04` | encoded | `04:BE35` | `01:BA20` | Consume a second shared seed update for the displacement. |
| `01:BAC5` | `33 D9 02` | encoded | `02:D933` | `01:BAC4` | Release the slot and clear the extra word at +$2C. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Normal weapon pass with snapshots. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Restricted weapon pass skips snapshots. |
| `01:8C82` | `A4 8C 01` | encoded | `01:8CA4` | `01:8C81` | Apply the orientation bit to the horizontal displacement. |
| `80:F600` | `63 F2 02` | encoded | `02:F263` | `80:F5FF` | Particle handler for family 1 ID $10. |
| `80:F547` | `FF F5` | `80` | `80:F5FF` | `80:DB1B` | The new family 1 ID $10 resolves through a bank $80 word. |
| `04:A260` | `66 A2` | `04` | `04:A266` | `04:A25D` | Offset zero asserts the bit-3 lock and selects a ground or air sequence. |
| `04:A262` | `83 A2` | `04` | `04:A283` | `04:A25D` | Offset two tests a player marker. |
| `04:A264` | `A4 A2` | `04` | `04:A2A4` | `04:A25D` | Offset four waits for bit 3 to clear. |
| `02:F2C8` | `14 F4` | `02` | `02:F414` | `02:F2A9` | The weapon seeds this movement offset on every successfully allocated particle. |
| `02:F415` | `8A D5 02` | encoded | `02:D58A` | `02:F414` | Outer margin before motion. |
| `02:F41B` | `28 D9 02` | encoded | `02:D928` | `02:F41A` | Release the particle without a parent notification. |
| `02:F423` | `8E D7 02` | encoded | `02:D78E` | `02:F422` | Move with the existing velocity words. |
| `02:F427` | `36 D6 02` | encoded | `02:D636` | `02:F426` | Apply the 32-pixel visibility margin after motion. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Search the same nine $40-byte records used by the $F7A8 dispatcher. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Select the weapon and return a status byte while keeping the candidate slot pointer. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Check energy and write the selector-row offset when the player bypass bit is clear. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8C7C

Position the rising field relative to the player.

```asm
; Source    M   X   Instruction       Interpretation
01:8C7C   8   8   REP #$20
01:8C7E  16   8   LDA #$0002        ; Supply a two-pixel horizontal magnitude.
01:8C81  16   8   JSL $018CA4       ; Adjust its sign from the weapon attributes.
01:8C85  16   8   CLC
01:8C86  16   8   ADC $09DD
01:8C89  16   8   STA $05           ; Write integer X only, retaining the slot fraction.
01:8C8B  16   8   LDA $1FD1
01:8C8E  16   8   BIT #$0002
01:8C91  16   8   BNE $01:8C98      ; Player equipment bit 1 selects the higher launch.
01:8C93  16   8   LDA #$FFDC        ; Normal launch Y offset is -36.
01:8C96  16   8   BRA $01:8C9B
```

### 01:8C98

Finish the normal or raised launch.

```asm
; Source    M   X   Instruction       Interpretation
01:8C98  16   8   LDA #$FFD4        ; The alternate offset is -44 pixels.
01:8C9B  16   8   CLC               ; Both branches add the selected displacement to player Y.
01:8C9C  16   8   ADC $09E0
01:8C9F  16   8   STA $08           ; Keep the existing fractional Y byte.
01:8CA1  16   8   SEP #$20
01:8CA3   8   8   RTL
```

### 01:8CA4

Compute the signed launch X displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4  16   8   PHP
01:8CA5  16   8   REP #$20
01:8CA7  16   8   BIT $10           ; The word BIT reads V from bit 6 of +$11.
01:8CA9  16   8   BVC $01:8CB1      ; If clear, return the supplied +2.
01:8CAB  16   8   EOR #$FFFF
01:8CAE  16   8   INC A             ; Otherwise negate to -2 before restoring status.
01:8CAF  16   8   PLP
```

### 01:8CB0

Return the negated displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0  16   8   RTL               ; The saved status restores wide A to the launch caller.
```

### 01:8CB1

Restore status on the positive displacement path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Keep the original magnitude in A.
```

### 01:8CB2

Return the unmodified displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2  16   8   RTL               ; The launch caller receives +2.
```

### 01:B915

Dispatch by an even primary state byte.

```asm
; Source    M   X   Instruction       Interpretation
01:B915   8   8   LDX $01           ; Read +$01 as the offset without a local range check.
01:B917   8   8   JMP ($B91A,X)     ; The table holds six bank-local words.
```

### 01:B926

Initialize the charged weapon and its 300-update timer.

```asm
; Source    M   X   Instruction       Interpretation
01:B926   8   8   LDA #$02
01:B928   8   8   STA $01           ; Set primary $02. This code does not clear +$02 or +$39.
01:B92A   8   8   INC $0A55         ; Increment the shared byte at $0A55.
01:B92D   8   8   LDA #$FF
01:B92F   8   8   STA $10
01:B931   8   8   STA $27           ; Both +$10 and +$27 become $FF.
01:B933   8   8   STZ $18
01:B935   8   8   STZ $12
01:B937   8   8   INC $30           ; Increment +$30 until the end of the rise.
01:B939   8   8   LDA $09E9
01:B93C   8   8   AND #$70
01:B93E   8   8   ORA #$06
01:B940   8   8   STA $11           ; Copy player bits 4 through 6 and force low bits 1 and 2.
01:B942   8   8   LDA #$1D
01:B944   8   8   STA $31           ; Write the low byte of the local $E31D word, followed by the high byte.
01:B946   8   8   LDA #$E3
01:B948   8   8   STA $32
01:B94A   8   8   LDA #$0F
01:B94C   8   8   STA $16
01:B94E   8   8   LDA #$04
01:B950   8   8   JSL $04B967       ; Pass selector four to the common state setup.
01:B954   8   8   JSL $04BCA2
01:B958   8   8   STZ $1F
01:B95A   8   8   LDA #$C0
01:B95C   8   8   STA $1E           ; The signed motion helper interprets $C0 as -64 subpixels of acceleration. The horizontal byte is zero.
01:B95E   8   8   REP #$20
01:B960  16   8   LDA #$012C
01:B963  16   8   STA $37           ; Set +$37 to $012C. No countdown occurs during the waiting and rising phases.
01:B965  16   8   STZ $1A
01:B967  16   8   STZ $1C           ; Both initial velocity words are zero.
01:B969  16   8   SEP #$20
01:B96B   8   8   RTL
```

### 01:B96C

Select a charged phase by direct byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:B96C   8   8   LDX $02
01:B96E   8   8   JMP ($B971,X)     ; The three local words lead to $B983, $B9A5 and $B9C0. They skip the instructions at $B977.
```

### 01:B983

Cancel the cast when the required player action is missing.

```asm
; Source    M   X   Instruction       Interpretation
01:B983   8   8   LDA $09DA
01:B986   8   8   CMP #$6E
01:B988   8   8   BEQ $01:B991      ; Only $6E reaches the marker test.
01:B98A   8   8   LDA #$0A
01:B98C   8   8   STA $01           ; Select primary $0A for cleanup on a later dispatch. Expiry also enters here via $B98A.
01:B98E   8   8   STZ $02           ; Clear the secondary offset.
01:B990   8   8   RTL
```

### 01:B991

Gate the launch on a player marker.

```asm
; Source    M   X   Instruction       Interpretation
01:B991   8   8   LDA $09E7
01:B994   8   8   BIT #$40          ; Test bit 6 at $09E7.
01:B996   8   8   BEQ $01:B9A4      ; Return immediately while the marker is clear.
01:B998   8   8   INC $02
01:B99A   8   8   INC $02           ; Advance +$02 to offset two before calling the launch helper.
01:B99C   8   8   JSL $018C7C
01:B9A0   8   8   LDA #$01
01:B9A2   8   8   STA $0E           ; Seed +$0E with one. Movement starts next update.
01:B9A4   8   8   RTL
```

### 01:B9A5

Integrate the rising field before consulting +$0E.

```asm
; Source    M   X   Instruction       Interpretation
01:B9A5   8   8   JSL $02D7C2       ; The signed movement helper runs first.
01:B9A9   8   8   LDA $0E
01:B9AB   8   8   BEQ $01:B9B9      ; A zero status selects activation immediately.
01:B9AD   8   8   JSL $04B94A
01:B9B1   8   8   JSL $04BCA2
01:B9B5   8   8   JML $02D636       ; Otherwise continue via the camera service, whose status influences the next check.
```

### 01:B9B9

Enter the field phase.

```asm
; Source    M   X   Instruction       Interpretation
01:B9B9   8   8   INC $02           ; Advance the secondary offset by two.
01:B9BB   8   8   INC $02
01:B9BD   8   8   STZ $30           ; Clear +$30 before returning. The scans start on the next dispatch.
01:B9BF   8   8   RTL
```

### 01:B9C0

Count down the word timer and test for pending receivers at expiry.

```asm
; Source    M   X   Instruction       Interpretation
01:B9C0   8   8   REP #$20
01:B9C2  16   8   DEC $37           ; Decrement the word timer from 300. Nonzero bypasses the pending test.
01:B9C4  16   8   BNE $01:B9D8      ; With no extensions the first 299 calls scan. The 300th call exits before scanning.
01:B9C6  16   8   JSR $BA58         ; On zero, query the two receiver pools.
01:B9C9  16   8   BCC $01:B9CF      ; Carry clear takes the end path.
01:B9CB  16   8   INC $37           ; A pending receiver resets the word from zero to one and keeps this update active.
01:B9CD  16   8   BRA $01:B9D8      ; Re-enter the scan despite the original expiry. A pending record can extend the field again on the next update.
```

### 01:B9CF

Exit when no receiver still matches.

```asm
; Source    M   X   Instruction       Interpretation
01:B9CF  16   8   SEP #$20
01:B9D1   8   8   LDA #$08
01:B9D3   8   8   TRB $1FFF         ; Clear bit 3 of $1FFF without changing other bits.
01:B9D6   8   8   BRA $01:B98A      ; Use the cancellation state assignment. Skip all scans and particles this update.
```

### 01:B9D8

Run the three scans before particle allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:B9D8  16   8   SEP #$20
01:B9DA   8   8   LDA #$01
01:B9DC   8   8   STA $0002         ; Write delay one to $0002.
01:B9DF   8   8   JSR $A5AB         ; The $0D18 pool is checked first.
01:B9E2   8   8   JSR $A5BE         ; The $1318 pool follows.
01:B9E5   8   8   JSR $A628         ; The $1818 pool undergoes a separate in-place conversion pass, without a new allocation.
```

### 01:B9E8

Try one particle for every fourth increment of +$39.

```asm
; Source    M   X   Instruction       Interpretation
01:B9E8   8   8   SEP #$20
01:B9EA   8   8   LDA $39
01:B9EC   8   8   INC A
01:B9ED   8   8   STA $39           ; Increment the byte even if there are no free slots.
01:B9EF   8   8   AND #$03
01:B9F1   8   8   BNE $01:BA55      ; Skip the request unless the low two bits are zero.
01:B9F3   8   8   JSL $02D859       ; $02:D859 returns a 16-bit X and byte A. The long call changes index width.
```

### 01:B9F7

Populate the first free family 1 slot and draw one random selector.

```asm
; Source    M   X   Instruction       Interpretation
01:B9F7   8  16   BNE $01:BA55      ; On exhaustion branch directly to return. Neither random draw occurs.
01:B9F9   8  16   LDA #$88
01:B9FB   8  16   STA $0000,X       ; Status $88 is eligible for both the full and restricted scans.
01:B9FE   8  16   LDA #$10
01:BA00   8  16   STA $000A,X       ; Set the family 1 ID to $10, independent of this weapon ID.
01:BA03   8  16   LDA $11
01:BA05   8  16   STA $0011,X       ; Inherit the field attribute byte.
01:BA08   8  16   STZ $0018,X
01:BA0B   8  16   PHX               ; Preserve the word-sized slot index across the first random draw.
01:BA0C   8  16   JSL $04BE35
01:BA10   8  16   PLX
01:BA11   8  16   AND #$03
01:BA13   8  16   CLC
01:BA14   8  16   ADC #$03
01:BA16   8  16   STA $000B,X       ; Parameter = 3 + (random byte AND 3), giving 3 through 6.
01:BA19   8  16   LDA #$1C
01:BA1B   8  16   STA $0002,X       ; Set secondary offset $1C.
```

### 01:BA1E

Draw the horizontal displacement and initialize particle motion.

```asm
; Source    M   X   Instruction       Interpretation
01:BA1E   8  16   REP #$20
01:BA20  16  16   JSL $04BE35       ; The second random draw supplies a seven-bit displacement.
01:BA24  16  16   AND #$007F
01:BA27  16  16   CLC
01:BA28  16  16   ADC $1E5D         ; Add camera X and preserve the partial sum.
01:BA2B  16  16   STA $0000
01:BA2E  16  16   LDA $39
01:BA30  16  16   AND #$0004        ; The mask uses only bit 2 of the field clock.
01:BA33  16  16   BEQ $01:BA38
01:BA35  16  16   LDA #$0080        ; Set the high-half bias to 128. Bit clear leaves the bias zero.
01:BA38  16  16   CLC
01:BA39  16  16   ADC $0000
01:BA3C  16  16   STA $0005,X       ; Store integer X only, preserving the fractional byte.
01:BA3F  16  16   LDA $1E60
01:BA42  16  16   CLC
01:BA43  16  16   ADC #$00E0
01:BA46  16  16   STA $0008,X       ; Place integer Y at camera Y plus 224, also preserving the fraction.
01:BA49  16  16   STZ $001A,X       ; Clear VX.
01:BA4C  16  16   LDA #$1000
01:BA4F  16  16   STA $001C,X       ; Set upward VY to $1000, or 16 pixels per movement update.
01:BA52  16  16   STZ $001E,X       ; Clear both acceleration bytes. No backlink to this weapon is assigned.
```

### 01:BA55

Return after a successful, skipped or failed request.

```asm
; Source    M   X   Instruction       Interpretation
01:BA55  16  16   SEP #$20          ; Normalize A to byte width. X stays wide after allocation and byte-wide when no request was made.
01:BA57   8  16   RTL
```

### 01:BA58

Check the two receiver pools with a shared predicate.

```asm
; Source    M   X   Instruction       Interpretation
01:BA58  16   8   PHP
01:BA59  16   8   REP #$30          ; Both ranges use word arithmetic and $40-byte records.
01:BA5B  16  16   LDA #$0040
01:BA5E  16  16   STA $0010
01:BA61  16  16   LDA #$10D8
01:BA64  16  16   STA $0014
01:BA67  16  16   LDY #$0D18
01:BA6A  16  16   JSR $BA89         ; Search $0D18 through $1098.
01:BA6D  16  16   BNE $01:BA86      ; A match skips the second scan.
01:BA6F  16  16   LDA #$0040        ; An exhausted first search returns M16/X16, so the second stride load is still word-wide.
01:BA72  16  16   STA $0010
01:BA75  16  16   LDA #$1518
01:BA78  16  16   STA $0014
01:BA7B  16  16   LDY #$1318
01:BA7E  16  16   JSR $BA89         ; Search $1318 through $14D8 only if needed.
01:BA81  16  16   BNE $01:BA86
01:BA83  16  16   PLP               ; Restore caller flags before explicitly reporting carry.
```

### 01:BA84

Return a negative pending test.

```asm
; Source    M   X   Instruction       Interpretation
01:BA84  16   8   CLC               ; After restoring status, explicitly clear carry.
01:BA85  16   8   RTS
```

### 01:BA86

Restore flags after a matching receiver.

```asm
; Source    M   X   Instruction       Interpretation
01:BA86   8  16   PLP               ; The matching predicate returned byte A and a word index. PLP restores word A and byte index.
```

### 01:BA87

Report a pending receiver.

```asm
; Source    M   X   Instruction       Interpretation
01:BA87  16   8   SEC               ; Set carry after PLP so the caller can extend the timer.
01:BA88  16   8   RTS
```

### 01:BA89

Require a live receiver in state six with zero +$0E and bit 6 of +$33 set.

```asm
; Source    M   X   Instruction       Interpretation
01:BA89  16  16   STZ $0000         ; Clear the scratch result word before each pool.
01:BA8C  16  16   SEP #$20
01:BA8E   8  16   LDA $0000,Y
01:BA91   8  16   BEQ $01:BAAB      ; Ignore unused records.
01:BA93   8  16   LDA $0001,Y
01:BA96   8  16   CMP #$06
01:BA98   8  16   BNE $01:BAAB      ; The primary mode must be six.
01:BA9A   8  16   LDA $000E,Y
01:BA9D   8  16   BNE $01:BAAB      ; A nonzero +$0E rejects this record.
01:BA9F   8  16   LDA $0033,Y
01:BAA2   8  16   BIT #$40
01:BAA4   8  16   BEQ $01:BAAB      ; Skip records without bit 6 set in their response.
01:BAA6   8  16   INC $0000         ; Record success and return immediately. No weapon back-reference is compared.
01:BAA9   8  16   BRA $01:BABA
```

### 01:BAAB

Advance to the next receiver when a condition fails.

```asm
; Source    M   X   Instruction       Interpretation
01:BAAB   8  16   REP #$20
01:BAAD  16  16   TYA
01:BAAE  16  16   CLC
01:BAAF  16  16   ADC $0010         ; Add the scratch stride to Y.
01:BAB2  16  16   CMP $0014
01:BAB5  16  16   BCS $01:BABA      ; The upper limit is exclusive.
01:BAB7  16  16   TAY
01:BAB8  16  16   BRA $01:BA8C      ; Re-enter after the scratch result reset.
```

### 01:BABA

Return the scratch result in A and Z.

```asm
; Source    M   X   Instruction       Interpretation
01:BABA  16  16   LDA $0000         ; An exhausted search returns word zero. A matching record arrives with byte A and returns one. Either result sets Z correctly.
01:BABD  16  16   RTS
```

### 01:BABE

Account for the retiring weapon and free its slot.

```asm
; Source    M   X   Instruction       Interpretation
01:BABE   8   8   DEC $0A0D         ; Decrement $0A0D as well as the counter at $0A55.
01:BAC1   8   8   DEC $0A55
01:BAC4   8   8   JML $02D933       ; Tail-call the common weapon release service.
```

### 02:F263

Initialize the allocated particle separately from movement.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; A nonzero +$01 selects the movement dispatch. The allocator found a zero status word and the spawner wrote only the low byte.
02:F267   8   8   INC $01
02:F269   8   8   LDA $0B
02:F26B   8   8   STZ $0B           ; Consume and clear the parameter.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A
02:F26F   8   8   TAY               ; Use a four-byte record stride. This first update does not execute the movement substate.
```

### 02:F2A7

Use the child secondary routine byte on subsequent updates.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; Byte offset $1C selects the word at $F2C8.
```

### 02:F414

Retire the particle before movement if outside the wider camera margin.

```asm
; Source    M   X   Instruction       Interpretation
02:F414   8   8   JSL $02D58A       ; Test the 64-pixel margin first.
02:F418   8   8   BCC $02:F41E      ; Carry clear allows movement.
02:F41A   8   8   JML $02D928       ; Otherwise release this slot immediately.
```

### 02:F41E

Move the particle and apply the narrower camera test.

```asm
; Source    M   X   Instruction       Interpretation
02:F41E   8   8   JSL $04B94A
02:F422   8   8   JSL $02D78E       ; Integrate the stored velocity with no new acceleration.
02:F426   8   8   JML $02D636       ; Call the narrower camera service after movement.
```

### 04:A255

Select the charged player-side action for equipment selector $0C.

```asm
; Source    M   X   Instruction       Interpretation
04:A255   8   8   LDA $33
04:A257   8   8   CMP #$0C
04:A259   8   8   BNE $04:A292      ; Other equipment branches away. This selector is distinct from the $15 weapon slot ID.
04:A25B   8   8   LDX $03
04:A25D   8   8   JMP ($A260,X)     ; Use the player +$03 byte as a direct offset into three bank $04 words.
```

### 04:A266

Set the field lock and select the airborne path when appropriate.

```asm
; Source    M   X   Instruction       Interpretation
04:A266   8   8   LDA #$08
04:A268   8   8   TSB $1FFF         ; Set bit 3 of $1FFF. Normal field expiry clears this bit.
04:A26B   8   8   JSR $A68A
04:A26E   8   8   STZ $64
04:A270   8   8   INC $03
04:A272   8   8   INC $03           ; Advance the player state offset from zero to two.
04:A274   8   8   LDA $5E
04:A276   8   8   BIT #$04
04:A278   8   8   BNE $04:A27E      ; Bit 2 of player +$5E selects the ground branch.
04:A27A   8   8   LDA #$24          ; Air selector $24 joins at $A280.
04:A27C   8   8   BRA $04:A280
```

### 04:A27E

Set the ground selector and test the subsequent player marker.

```asm
; Source    M   X   Instruction       Interpretation
04:A27E   8   8   LDA #$23          ; Select $23 for the ground path.
04:A280   8   8   JSR $B8F4         ; The airborne branch also enters this helper call.
04:A283   8   8   LDA $0F
04:A285   8   8   BIT #$20          ; The player action advances on bit 5, distinct from the bit-6 test in the weapon.
04:A287   8   8   BEQ $04:A28E
04:A289   8   8   INC $03
04:A28B   8   8   INC $03           ; Advance the player offset to four.
04:A28D   8   8   RTS
```

### 04:A28E

Resolve the continuation when the player marker bit is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:A28E   8   8   LDA $0F
04:A290   8   8   BPL $04:A2A1      ; A nonnegative marker continues via $A2A1.
04:A292   8   8   LDA $5E
04:A294   8   8   BIT #$04
04:A296   8   8   BNE $04:A29E      ; Otherwise the ground bit selects another helper before the shared continuation.
04:A298   8   8   JSR $A75B
04:A29B   8   8   JMP $B8FB         ; Return to the common player sequence logic.
```

### 04:A29E

Grounded continuation of the player cast.

```asm
; Source    M   X   Instruction       Interpretation
04:A29E   8   8   JSR $A6EA         ; Invoke the alternate player helper.
04:A2A1   8   8   JMP $B8FB         ; Rejoin the common continuation.
```

### 04:A2A4

Observe the shared lock from the player routine.

```asm
; Source    M   X   Instruction       Interpretation
04:A2A4   8   8   LDA $1FFF
04:A2A7   8   8   BIT #$08
04:A2A9   8   8   BNE $04:A2B2      ; While bit 3 is set, return without changing the offset.
04:A2AB   8   8   DEC $03
04:A2AD   8   8   DEC $03           ; After it clears, back up one word-table offset before calling the player helper.
04:A2AF   8   8   JSR $B8FB
04:A2B2   8   8   RTS
```

### 04:A44A

One player firing branch searches the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; $02:D8C4 searches nine status words in steps of $40 and returns a word-sized X with byte A.
```

### 04:A44E

Reject failed searches and failed weapon selection before initializing the new slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; No free record skips to the common return path.
04:A450   8  16   JSR $A4CA         ; Call the selector helper with X holding the free slot.
04:A453   8  16   BEQ $04:A4C5      ; A zero result also bypasses activation.
04:A455   8  16   INC A
04:A456   8  16   STA $1F1E         ; Preserve the incremented result in $1F1E.
```

### 04:A470

Finish activating the chosen weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; A nonzero player +$3D suppresses activation.
04:A474   8  16   INC $35           ; Increment the active count before setting the allocated status.
04:A476   8  16   INC $0000,X       ; Increment the candidate slot status from zero to one.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000        ; Parameter defaults to zero for nonzero equipment.
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store the parameter at weapon +$0B.
```

### 04:A4C5

Normalize player state after the firing attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Shrink the index registers.
04:A4C7   8   8   STZ $59           ; Clear the player charge byte before returning.
04:A4C9   8   8   RTS
```

### 04:A4CA

Gate the selector by charge state, equipment and active counters.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; A zero charge byte enters the common assignment logic.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; Value one also enters that path.
04:A4D2   8  16   LDA $33           ; Nonzero special equipment has additional gates for higher charge values.
04:A4D4   8  16   BEQ $04:A4F7
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3
04:A4E6   8  16   LDA $35           ; Selector $0C reaches the active-count test after bypassing four exceptions.
04:A4E8   8  16   BNE $04:A4F0
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; The $7D and $AA bytes must both be zero to proceed here.
04:A4F0   8  16   LDA #$00          ; Immediate rejection returns zero.
04:A4F2   8  16   RTS
```

### 04:A4F7

Select a weapon ID and restore the allocated slot pointer on success.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F7   8  16   TXY               ; Keep the candidate address in word-sized Y while using X for table offsets.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X
04:A50A   8  16   STA $000A,Y       ; Store a preliminary selector that the special-weapon path can replace.
04:A50D   8  16   BNE $04:A51C
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; Equipment $0C proceeds to the special-weapon branch.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit 3 of +$AC bypasses the consumption helper.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Otherwise pass the charge byte to the helper.
04:A532   8  16   BCS $04:A553      ; Carry set exits before the special ID write.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Halve equipment $0C to column six.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the selected row displacement in scratch $0004.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; Bank $06 at $B38B + 6 gives ordinary ID $0C. Adding $0B selects $B39C and charged ID $15.
04:A545   8  16   BMI $04:A553      ; A negative lookup exits before writing the final selector.
04:A547   8  16   STA $000A,Y       ; Assign the selected ID at +$0A of the candidate weapon.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Return the slot address to X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A55A

Consume equipment energy and choose the charged selector row.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY               ; Preserve the candidate address and processor flags before narrowing the indexes.
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20
04:A55E  16  16   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006
04:A566  16   8   LDX $0A0B         ; Player equipment $0C selects the energy words at $06:B35E and $06:B374.
04:A569  16   8   BEQ $04:A5D0
04:A56B  16   8   LDA $B352,X       ; The base cost here is 256 units.
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F
04:A57C  16   8   LSR $0002         ; Both tested equipment bits must be present to halve that base cost.
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Zero remaining energy branches to the carry-set rejection.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; Clamp a negative remainder to zero before OR with $C000.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X
04:A596  16   8   STZ $0004         ; Default to row displacement zero.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004        ; Only charge byte four selects the additional cost and charged row.
04:A5A2  16   8   BNE $04:A5D0
04:A5A4  16   8   LDA $B368,X       ; The additional cost for this equipment is zero.
04:A5A7  16   8   STA $0002
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5
04:A5B2  16   8   LSR $0002
04:A5B5  16   8   LDA $1FB9,X
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002
04:A5BF  16   8   BPL $04:A5C4
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Set row displacement $0B. Equipment column six now selects ID $15.
04:A5D0  16   8   PLP               ; Restore M8/X16 on this call path.
```

### 04:A5D1

Accept the selected row.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY               ; Restore the candidate address to Y and clear carry.
04:A5D2   8  16   CLC
04:A5D3   8  16   RTS
```

### 04:A5D4

Restore caller widths on energy rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore flags before popping the word-sized slot pointer.
```

### 04:A5D5

Reject depleted equipment.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY               ; Recover the saved candidate address in Y.
04:A5D6   8  16   SEP #$03          ; SEP sets both carry and zero before returning.
04:A5D8   8  16   RTS
```

### 80:DB0D

Dispatch nonempty records in the small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB0D  16   8   SEP #$30          ; The caller has installed the small slot as D.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Twice $10 selects $F547.
```

### 80:DB9F

Normal weapon scan across nine records with $40-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8 and install each record as direct page.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Only nonzero status reaches the controller.
80:DBAB   8   8   JSR $DBEF
80:DBAE   8   8   LDA $1F25         ; The shared byte at $1F25 can switch which scan advances to the next slot.
80:DBB1   8   8   BNE $80:DBDC
80:DBB3   8   8   REP #$21          ; Force word A and clear carry even when a previous weapon returned with wide indexes.
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040
80:DBB9  16   8   CMP #$1318        ; Stop before $1318.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted scan admits only negative-status slots to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; Positive status reaches the visibility-only branch.
80:DBCF   8   8   JSR $DBF9         ; Enter below the position snapshot, immediately before the bit-7 clear.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Handle visibility-only slots and advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip the helper when +$0E has bit 7 clear.
80:DBD8   8   8   JSL $02D636
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; A zero $1F25 switches back to the normal scan continuation.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318        ; Both scans share the same exclusive limit.
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 80:DBEF

Snapshot integer coordinates and dispatch the local selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Copy X and Y to +$22 and +$24 in the full scan.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20          ; The restricted scan enters here.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Only clear bit 7 of +$0E. Low bits persist into the weapon update.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Use twice the byte ID as a bank $80 table offset.
```

### 80:F5FF

Follow the spawned particle through the family 1 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FF   8   8   JSL $02F263       ; Selector $10 in the $F527 pool reaches a different controller from the weapon.
80:F603   8   8   RTS
```

### 80:F85D

Bridge the bank $80 weapon dispatch to bank $01.

```asm
; Source    M   X   Instruction       Interpretation
80:F85D   8   8   JSL $01B915       ; The long call returns by RTL to the local RTS.
80:F861   8   8   RTS
```

## Sources

- `docs/parity/x3-gravity-well/README.md`
- `docs/parity/x3-gravity-well/native/charged.asm`
- `XSharp/Engine/Entities/Weapons/X3GravityWellWeapon.cs`
- `XSharp.Tests/GravityWellIntegrationTests.cs`
- `XSharp.Tests/GravityWellTests.cs`
- `XSharp/Engine/Players/X3GravityWellControl.cs`
- `XSharp/Engine/Entities/Effects/X3GravityParticle.cs`
- `XSharp/Engine/NativeGravityWell.cs`

## Open questions

- Static review only. The charged weapon is dynamically selected and has no direct stage record. The code at $01:B977 is skipped by all three phase entries. No route to it, or local writer of primary offsets four through eight, is established here.
- The recovered charged.asm listing labels X as 8-bit after $01:B9F3. $02:D859 and its $02:D8C1 success exit leave X at 16 bits. PHX and PLX therefore preserve the full particle slot address. The blocks here use the helper return widths.
- A fresh $01:B926 initialization does not itself reset the field clock. With +$39 initially zero, no extensions and no interruptions, 299 scans yield 74 requests before expiry. An extension allows scan 300 and its request. Verify reused slots, interrupted casts and the resulting lock and counter values in a trace.
- X3GravityWellControl.Begin sets effectClock to zero and StepCharged implements the countdown and extension. X3GravityWellWeapon.Sample checks Enemy.HoldsGravityWell(this), while the native pending predicate tests two pools without a weapon pointer comparison. The host requests the particle before binding enemies. The native scans precede the request. The cited tests cover specific controller and particle cases. No test or emulator was run, and full ordering parity remains open.
- The managed particle emitter scales the sampled X and uses the camera height for Y. The ROM uses offsets in the native 256 by 224 window. The cited tests describe intended behavior, without demonstrating non-native viewport equivalence.
- The assignment path assumes the ordinary energy check runs. Player +$AC bit 3 bypasses that helper. The source of the row offset on that alternate path is unresolved.
