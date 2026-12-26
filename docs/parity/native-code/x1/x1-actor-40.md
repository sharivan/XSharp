# X1 — Coil contact and forced player ascent

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. XSharp names this type 3 controller Coil through the X1-specific AddObjectEvent case $40. The native controller keeps a private vertical position and writes only the player's integer Y. Contact seeds that position from the coil, seven pixels above its origin. The next phase visit always takes one step. Each accepted step reduces upward speed by 1/4 pixel per update before subtracting it from the private position. With no interruption, step n gives an upward displacement of 8n - n(n+1)/8 pixels from the seed. Steps 31 and 32 are 124 pixels above it. The return overlap test first becomes eligible on step 34 because it reads velocity before the decrement. Any nonzero current or saved player contact byte can end the sequence after the mandatory step. The handler creates no child and writes neither player X nor player velocity. The only six placements across the 13 default stage streams occur in stage $09. All tuples below use decimal stage, index, ID, subtype, X and Y. (9,56,64,0,3368,1450) at $85:9E98, (9,59,64,0,3468,1386) at $85:9EB0, (9,60,64,0,3511,1386) at $85:9EB8, (9,62,64,0,3573,1418) at $85:9EC7, (9,65,64,0,3655,1450) at $85:9EDE and (9,68,64,0,3792,1450) at $85:9EF5. All six match the current stage package.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$01 | 1 | Even byte offset into the three program-bank words at $87:B45B. Initialization selects 2 through the common helper. Contact sets 4 and cancellation restores 2. | `87:B443`, `87:B445`, `87:B461`, `87:B4A6`, `87:B505` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$07 | 1 | Fractional Y byte of the fixed actor. Copied once per launch into the private position. | `87:B4BB`, `87:B4BD` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$08 | 2 | Actor integer Y in pixels. The launch seed is this word minus seven, not the player's starting Y. | `87:B4AC`, `87:B4AF`, `87:B4B2` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$0A | 1 | Type 3 ID $40 selects the dispatch word at $80:F973. | `80:D556`, `80:D558`, `80:D55A` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$0F | 1 | Script flags. Idle and launch both compare the whole byte to $81 before reinstalling script zero. | `87:B481`, `87:B483`, `87:B4CA`, `87:B4CC` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$1C | 2 | Signed upward-positive speed in units of 1/256 pixel per update. Begins at $0800. The descent check is made before the current subtraction. | `87:B4B7`, `87:B4E1`, `87:B512`, `87:B518`, `87:B51D` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$1E | 1 | Unsigned deceleration in subpixels per update squared. Only the low byte $40 is taken from the word load. | `87:B4C1`, `87:B50D`, `87:B50F` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$20 | 2 | Address of the contact record in bank $86. Zero center offsets and half-extents 7,7 describe the fixed actor's contact area. | `87:B473`, `87:B476`, `87:B492`, `87:B4EC` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$27 | 1 | Initialized to one before the common hit scan. This routine does not branch on the scan's return value. | `87:B467`, `87:B448` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$33 | 3 | Private Y in 16.8 fixed point, low byte fractional and +$34..+$35 the integer coordinate. The high byte propagates borrow and velocity sign. | `87:B4B2`, `87:B4BD`, `87:B51B`, `87:B51F`, `87:B52D`, `87:B532`, `87:B536` |
| Coil direct page, $0E68 + $40*n for n = 0..14 | +$36 | 1 | One-use latch set to 4 with the active phase. It is cleared immediately on the first phase-4 update and does not count down. | `87:B46B`, `87:B4A8`, `87:B4D6`, `87:B4DA` |
| Player at $0BA8 | +$08 | 2 | Integer player Y at $0BB0. Updated on accepted steps, without modifying horizontal position, player fraction or stored velocity here. | `87:B538` |
| Player at $0BA8 | +$2B | 1 | Current player contact byte at $0BD3. Every bit can cancel the launch after the first step. | `81:813C`, `87:B4F4`, `87:B4F7` |
| Player at $0BA8 | +$2C | 1 | Second contact byte included when constructing the saved mask. | `81:813E` |
| Player at $0BA8 | +$5E | 1 | Saved OR of +$2B and +$2C at $0C06. This is tested separately if the direct contact byte is zero. | `81:8140`, `87:B4FC`, `87:B4FF` |
| Low WRAM | $0000 | 1 | Temporary zero or $FF sign extension for the high-byte subtract. Carry from the low word is retained. | `87:B523`, `87:B52A`, `87:B52F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82D4` | `E8 9C` | `85` | `85:9CE8` | `80:DB9D` | Stage $09 event stream pointer, word at $82C2 + 2*9 in data bank $85. |
| `80:F973` | `07 FB` | `80` | `80:FB07` | `80:D55A` | Type 3 ID $40 word in the bank-$80 table at $F8F3. |
| `80:FB08` | `43 B4 87` | encoded | `87:B443` | `80:FB07` | Long-call operand of the verified JSL and RTS bridge. |
| `87:B45B` | `61 B4` | `87` | `87:B461` | `87:B445` | Phase 0 initializes the stationary actor. |
| `87:B45D` | `81 B4` | `87` | `87:B481` | `87:B445` | Phase 2 tests the player and seeds the private position. |
| `87:B45F` | `CA B4` | `87` | `87:B4CA` | `87:B445` | Phase 4 can end the launch or integrate one step. |
| `87:B449` | `43 9B 84` | encoded | `84:9B43` | `87:B448` | Common player-weapon scan. |
| `87:B44D` | `B4 80 82` | encoded | `82:80B4` | `87:B44C` | Standard presentation gate. |
| `87:B451` | `6E 80 82` | encoded | `82:806E` | `87:B450` | Return carry set outside the larger camera rectangle. |
| `87:B457` | `87 83 82` | encoded | `82:8387` | `87:B456` | Release and rearm a nonzero slot +$0C event address. |
| `87:B462` | `7D 82 82` | encoded | `82:827D` | `87:B461` | Common enemy initialization, returning byte A. |
| `87:B474` | `CB D1` | `86` | `86:D1CB` | `87:B473` | Immediate contact word stored at actor +$20. Contact fields are read in data bank $86. |
| `87:B493` | `0E 9C 84` | encoded | `84:9C0E` | `87:B492` | Idle contact test against X = $0BA8. |
| `87:B4ED` | `0E 9C 84` | encoded | `84:9C0E` | `87:B4EC` | Descending recontact test with the same target. |
| `87:B4DD` | `0A B5` | `87` | `87:B50A` | `87:B4DC` | Initial update transfers directly to vertical integration. |
| `87:B4FA` | `01 B5` | `87` | `87:B501` | `87:B4F9` | Cancel when current player contact is nonzero. |
| `87:B508` | `3D B5` | `87` | `87:B53D` | `87:B507` | Cancellation still advances the current script. |
| `87:B53E` | `EA 8E 84` | encoded | `84:8EEA` | `87:B53D` | Shared state advance with status restoration. |
| `81:A033` | `D3 82 82` | encoded | `82:82D3` | `81:A032` | Separate effect-pool allocator, included to distinguish the numeric ID. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB96

Resolve the stage event stream from the current stage byte.

```asm
; Source    M   X   Instruction       Interpretation
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Use a two-byte index into the table under DB = $85.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage $09 reads $9CE8 at $85:82D4, the source stream for the six records.
80:DBA0  16   8   STA $10           ; Store this bank-relative source cursor before the column builder.
```

### 80:D556

Resolve the type 3 dispatch word using the actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the byte at actor +$0A with D pointing into the enemy pool.
80:D558   8   8   ASL A             ; ID $40 becomes byte offset $80.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use program bank $80 at $F8F3 + $80 to reach $FB07.
```

### 80:FB07

Coil bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB07   8   8   JSL $87B443       ; Enter the controller in bank $87 with byte A and byte indexes.
80:FB0B   8   8   RTS               ; Return to the enemy iterator. No operand depends on whether retirement widened X.
```

### 87:B443

Run one state, then shared hit, presentation and retirement services.

```asm
; Source    M   X   Instruction       Interpretation
87:B443   8   8   LDX $01           ; Read phase as an even byte offset.
87:B445   8   8   JSR ($B45B,X)     ; Use the program-bank table at $87:B45B. A descending miss can return with X = 16.
87:B448   8   8   JSL $849B43       ; The shared weapon scan widens X on entry. Its result is not branched on here.
87:B44C   8   8   JSL $8280B4       ; Submit the stationary actor through the standard visibility service.
87:B450   8   8   JSL $82806E       ; Test the actor origin against the larger camera rectangle, relative X in [-64,320) and Y in [-64,288).
87:B454   8   8   BCC $87:B45A      ; Carry clear retains the actor.
87:B456   8   8   JSL $828387       ; Rearm the linked event if present and release the slot, even if a Y write occurred earlier in this dispatch.
87:B45A   8   8   RTL               ; Return to the bridge.
```

### 87:B461

Initialize the fixed contact area and idle state.

```asm
; Source    M   X   Instruction       Interpretation
87:B461   8   8   JSL $82827D       ; Common setup selects phase 2 and clears the velocity and acceleration words.
87:B465   8   8   LDA #$01
87:B467   8   8   STA $27           ; Set the health byte to one.
87:B469   8   8   STZ $28           ; Clear the common +$28 setting.
87:B46B   8   8   STZ $36           ; Clear the first-step latch.
87:B46D   8   8   LDA #$04
87:B46F   8   8   STA $12           ; Select presentation group 4.
87:B471   8   8   REP #$20
87:B473  16   8   LDA #$D1CB        ; Load a little-endian contact-record pointer in word mode.
87:B476  16   8   STA $20           ; Install $86:D1CB, centered with half-extents 7 by 7.
87:B478  16   8   SEP #$20
87:B47A   8   8   LDA #$00
87:B47C   8   8   JSL $848F07       ; Start script zero. The first contact test waits for the next dispatch.
87:B480   8   8   RTS
```

### 87:B481

Test the player in idle and prepare a launch on contact.

```asm
; Source    M   X   Instruction       Interpretation
87:B481   8   8   LDA $0F
87:B483   8   8   CMP #$81          ; Only exact flag byte $81 restarts script zero.
87:B485   8   8   BNE $87:B48D      ; Other values skip the restart without skipping contact.
87:B487   8   8   LDA #$00
87:B489   8   8   JSL $848F07       ; Select script zero.
87:B48D   8   8   REP #$10          ; Use 16-bit X for the target address.
87:B48F   8  16   LDX #$0BA8        ; Target the player record at $0BA8.
87:B492   8  16   JSL $849C0E       ; The common box test returns overlap in carry, including equality at the summed half-extents. Missing contact pointers clear carry.
87:B496   8  16   BCC $87:B4C3      ; A miss goes directly to index restoration and script advance.
87:B498   8  16   LDA #$01
87:B49A   8  16   JSL $848F07       ; On overlap select script 1. The helper saves and restores processor status.
87:B49E   8  16   LDA #$70
87:B4A0   8  16   JSL $8088CD       ; Issue the contact command once on admission. The service restores the incoming index width.
87:B4A4   8  16   LDA #$04
87:B4A6   8  16   STA $01           ; Set phase 4.
87:B4A8   8  16   STA $36           ; Copy 4 to the latch. The next dispatch clears it in one operation.
87:B4AA   8  16   REP #$20
87:B4AC  16  16   LDA $08
87:B4AE  16  16   SEC
87:B4AF  16  16   SBC #$0007        ; Subtract seven from the actor's integer Y.
87:B4B2  16  16   STA $34           ; Seed the high 16 bits of the private position, without changing the actor's own Y.
87:B4B4  16  16   LDA #$0800
87:B4B7  16  16   STA $1C           ; Set the initial upward speed to $0800, or 8 pixels per update.
87:B4B9  16  16   SEP #$20
87:B4BB   8  16   LDA $07
87:B4BD   8  16   STA $33           ; Copy the actor's own fractional Y byte into the low position byte.
87:B4BF   8  16   LDA #$40
87:B4C1   8  16   STA $1E           ; Set the decrement to $40 subpixels, one quarter pixel.
87:B4C3   8  16   SEP #$10          ; Normalize to byte indexes on hit or miss.
87:B4C5   8   8   JSL $848EEA       ; Advance the script. No player position is written on the admission update.
87:B4C9   8   8   RTS
```

### 87:B4CA

Perform the first launch step without checking player contacts.

```asm
; Source    M   X   Instruction       Interpretation
87:B4CA   8   8   LDA $0F
87:B4CC   8   8   CMP #$81
87:B4CE   8   8   BNE $87:B4D6      ; As in idle, restart the script only for $81.
87:B4D0   8   8   LDA #$00
87:B4D2   8   8   JSL $848F07       ; Install script zero without changing the launch phase.
87:B4D6   8   8   LDA $36
87:B4D8   8   8   BEQ $87:B4DF      ; A zero latch enables the normal exit checks.
87:B4DA   8   8   STZ $36           ; Consume any nonzero latch immediately.
87:B4DC   8   8   JMP $B50A         ; The first step bypasses the overlap and both contact-byte gates.
```

### 87:B4DF

Retest player overlap only when the previous speed is negative.

```asm
; Source    M   X   Instruction       Interpretation
87:B4DF   8   8   REP #$20
87:B4E1  16   8   LDA $1C           ; Read the full signed 8.8 speed before deceleration.
87:B4E3  16   8   BPL $87:B4F2      ; Nonnegative speeds, including zero, skip the overlap test.
87:B4E5  16   8   REP #$10          ; Widen indexes again on descent.
87:B4E7  16  16   SEP #$20
87:B4E9   8  16   LDX #$0BA8        ; Compare with the same player record.
87:B4EC   8  16   JSL $849C0E       ; Test player contact against the fixed coil origin, independent of the private launch Y.
87:B4F0   8  16   BCS $87:B501      ; A descending overlap returns to idle before any new Y write.
```

### 87:B4F2

Check the current contact byte.

```asm
; Source    M   X   Instruction       Interpretation
87:B4F2  16   8   SEP #$20          ; A nonnegative speed arrives with word A and byte X. A descending miss arrives with byte A and word X. Only byte A is needed below.
87:B4F4   8   8   LDA $0BD3         ; Read the player's live contact byte at +$2B.
87:B4F7   8   8   BEQ $87:B4FC      ; Only zero permits the second check. The entire byte participates.
87:B4F9   8   8   JMP $B501         ; Any nonzero value returns to idle.
```

### 87:B4FC

Check the saved contact mask and end the launch when blocked.

```asm
; Source    M   X   Instruction       Interpretation
87:B4FC   8   8   LDA $0C06         ; Read the +$5E snapshot of player +$2B OR +$2C.
87:B4FF   8   8   BEQ $87:B50A      ; Zero permits integration. X can still be 16 bits on a descending miss.
87:B501   8   8   SEP #$10          ; Normalize indexes for every cancellation path.
87:B503   8   8   LDA #$02
87:B505   8   8   STA $01           ; Set phase 2 immediately. There is no cooldown assignment here.
87:B507   8   8   JMP $B53D         ; Skip both the velocity update and the player position write.
```

### 87:B50A

Integrate the private position with a signed speed, then overwrite only integer player Y.

```asm
; Source    M   X   Instruction       Interpretation
87:B50A   8   8   REP #$20          ; Widen A. The first-step and rising paths use byte X. An accepted descending path can retain word X, unused by these operands.
87:B50C  16   8   SEC
87:B50D  16   8   LDA $1E
87:B50F  16   8   AND #$00FF        ; Mask the decrement to its unsigned low byte.
87:B512  16   8   SBC $1C           ; Form decrement minus previous velocity in a word.
87:B514  16   8   EOR #$FFFF
87:B517  16   8   INC A             ; Complement followed by increment reverses that subtraction.
87:B518  16   8   STA $1C           ; Store v = v - $0040 before motion. The first applied speed is $07C0.
87:B51A  16   8   SEC
87:B51B  16   8   LDA $33
87:B51D  16   8   SBC $1C           ; Subtract the new velocity from the low 16 bits of the private 24-bit coordinate.
87:B51F  16   8   STA $33           ; Store the fractional and low integer bytes while preserving borrow.
87:B521  16   8   SEP #$20
87:B523   8   8   STZ $0000         ; Set the high extension byte to zero without disturbing carry.
87:B526   8   8   BIT $1D           ; Check bit 7 of the velocity high byte. BIT also preserves carry.
87:B528   8   8   BPL $87:B52D      ; A nonnegative velocity uses the zero high extension.
87:B52A   8   8   DEC $0000         ; A negative velocity uses $FF.
87:B52D   8   8   LDA $35
87:B52F   8   8   SBC $0000         ; Subtract the extension and borrow from the high coordinate byte.
87:B532   8   8   STA $35           ; Complete the 24-bit position update.
87:B534   8   8   REP #$20
87:B536  16   8   LDA $34           ; Read the upper two bytes, dropping the fraction.
87:B538  16   8   STA $0BB0         ; Overwrite the player Y word at +8. The player's own fractional byte at +7 is untouched.
87:B53B  16   8   SEP #$20
87:B53D   8   8   JSL $848EEA       ; Advance the script on both continuing and cancelled updates. The helper preserves register widths.
87:B541   8   8   RTS
```

### 81:813C

Identify the source of the saved player contact mask.

```asm
; Source    M   X   Instruction       Interpretation
81:813C   8   8   LDA $2B           ; D = $0BA8 in the player update. Begin with the contact byte also checked directly by Coil.
81:813E   8   8   ORA $2C           ; Include the second contact byte.
81:8140   8   8   STA $5E           ; Store the combined mask at $0C06.
```

### 81:A02D

Disambiguate a separate ID $40 write in the effect pool.

```asm
; Source    M   X   Instruction       Interpretation
81:A02D   8   8   REP #$10          ; Select 16-bit indexes for this producer.
81:A02F   8  16   LDY #$0007
81:A032   8  16   JSL $8282D3       ; The allocator scans $1928..$1CE8 in steps of $20. These records do not use the enemy table at $80:F8F3.
81:A036   8  16   BNE $81:A055      ; Skip the writes on exhaustion.
81:A038   8  16   INC $0000,X       ; Activate the selected effect slot.
81:A03B   8  16   LDA #$40
81:A03D   8  16   STA $000A,X       ; Write the same numeric ID $40 into this other pool.
81:A040   8  16   TYA
81:A041   8  16   STA $000B,X       ; Use the loop counter as its parameter.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Objects/Coil.cs`
- `docs/parity/native-code/x1/x1-wall-contact.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`

## Open questions

- The stage package stores all six rows as original_object with decimal ID 64. With enemies enabled and no earlier content registration handling this ID, BaseEngine.AddObjectEvent selects AddCoil. That method places the entity at the supplied origin. Coil.cs defines an empty Sprite subclass with no matching phase logic or player-Y writes. The fallback mapping alone does not establish runtime activation.
- The arithmetic is conditional on consecutive accepted integrations. Collision timing, competing player-position writes, offscreen exits and actual traversal were not tested. The native branch has no fixed flight timer. A nonnegative speed skips recontact but does not bypass the contact bytes after the first step.
- The controller does not read a subtype or child link in its three states. Another ID $40 assignment at $81:A03B follows the separate $82:82D3 allocator for the $1928 pool, so that assignment is not evidence of a dynamically spawned Coil.
