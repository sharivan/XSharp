# X1 — Sine Faller spawn countdown and camera lifetime

X1 USA v1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 2 marker $05 has 12 inventoried placements, all parameter zero. Decimal stages 7, 9, 10 and 11 have 2, 3, 4 and 3 placements respectively. A live marker attempts its first spawn on the first update within 127 integer pixels of the player on both axes. It waits another 420 qualifying updates after each attempt, even on pool exhaustion. Every visit ends with a separate camera-lifetime check, including updates that left the timer untouched. On success, enemy $10 starts at camera left plus 144 and camera top. The original marker position remains a separate escape anchor. Child initialization enforces the shared two-instance limit by comparing twice the number of other active matches with three. The placed child falls before checking its anchor. Distance of at least 256 horizontally or 192 vertically selects escape for the next phase update. The managed emitter and existing integration tests cover the ordinary countdown, anchor and two-instance behavior.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Allocated enemy at X, $0E68 + slot number times $40 | +$00 | 1 | Activation byte incremented after the allocator finds the first zero status word among 15 candidate slots. The allocator scans from $0E68 in $40-byte steps, with $1228 excluded. | `81:FC65`, `81:FC92` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$05 | 2 | Integer X at camera left plus 144 pixels modulo 65536. The emitter leaves the fractional byte at +$04 untouched. | `81:FC78` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$08 | 2 | Integer Y at camera top. The emitter does not write the fraction at +$07. | `81:FC7E` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$0A | 1 | Enemy selector $10 for the Sine Faller controller. | `81:FC8F` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$0B | 1 | Raw parameter copied from the marker, zero for all inventoried placements. | `81:FC97` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$0C | 2 | The parent marker direct-page address copied with TDC. This is the marker slot address itself, distinct from the event-record offset stored in the marker at +$0C. | `81:FC6D`, `81:FC6E` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$37 | 2 | Marker X anchor in integer pixels. It can differ from the camera-relative spawn X. | `81:FC83`, `81:D4FE` |
| Allocated enemy at X, $0E68 + slot number times $40 | +$39 | 2 | Marker Y anchor in integer pixels. | `81:FC88`, `81:D50F` |
| Enemy direct page during object $10 update | +$00 | 1 | Active-status byte. Zero bypasses the anchor test. | `81:D4F8` |
| Enemy direct page during object $10 update | +$01 | 1 | Primary state, expressed as an even byte displacement in the actor table. Escape selects six. | `81:D2D3`, `81:D399`, `81:D527` |
| Enemy direct page during object $10 update | +$02 | 1 | Secondary state. Reset on the anchor-triggered transition. | `81:D529`, `81:D447`, `81:D44B` |
| Enemy direct page during object $10 update | +$0A | 1 | Object selector. The peer count compares this byte, so a different parameter does not give the same object a separate limit. | `84:A1E2` |
| Enemy direct page during object $10 update | +$0B | 1 | Child parameter read in setup and escape. Zero follows the airborne route. | `81:D356`, `81:D45C`, `81:D46E` |
| Enemy direct page during object $10 update | +$11 | 1 | Actor flags. Setup saves bits 1 through 3 and the zero-parameter path sets bits 4 and 5. | `81:D32C`, `81:D32E`, `81:D377`, `81:D45A` |
| Enemy direct page during object $10 update | +$1A | 2 | Horizontal velocity in 1/256 pixel units, cleared for descent and escape. | `81:D342`, `81:D454` |
| Enemy direct page during object $10 update | +$1C | 2 | Signed vertical velocity in 1/256 pixel units, positive upward. Descent uses minus 512 and escape uses plus 1024. | `81:D347`, `81:D452` |
| Enemy direct page during object $10 update | +$36 | 1 | Saved actor flag mask reapplied at dispatch and on escape entry. | `81:D2CF`, `81:D330`, `81:D458` |
| Enemy scan scratch in low WRAM | $0000,Y | 2 | Matching slot offsets are stored as words. Y counts bytes of other matching slots. The current actor can also write at the current cursor but is excluded from the returned length. | `84:A1E9`, `84:A1F3`, `84:A1F5` |
| Enemy scan scratch in low WRAM | $002C | 2 | Direct-page address of the caller used to exclude it from the peer count. | `84:A1ED`, `84:A1F0` |
| Low WRAM mirror | $0BAD | 2 | Player integer X in pixels. | `81:FCA9`, `81:D501` |
| Low WRAM mirror | $0BB0 | 2 | Player integer Y in pixels. | `81:FCBA`, `81:D512` |
| Low WRAM mirror | $1E4D | 2 | Camera left in pixels, sampled during allocation. | `81:FC71` |
| Low WRAM mirror | $1E50 | 2 | Camera top in pixels, sampled during allocation. | `81:FC7B`, `81:D384` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$00 | 1 | The regular type 2 loop skips a zero status. The alternative pass at $80:D3DC selects negative status bytes. | `80:D3B9` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$01 | 1 | Initialization latch. Any nonzero value bypasses timer seeding. The marker pool holds 16 slots. | `81:FC47`, `81:FC50` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$05 | 2 | Unsigned integer X in pixels, used for activation, the child anchor and the later camera test. | `81:FC81`, `81:FCA6`, `81:FCD2` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$08 | 2 | Unsigned integer Y in pixels with the same three uses. | `81:FC86`, `81:FCB7`, `81:FCD2` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$0A | 1 | Type 2 selector, $05 for the recurring Sine Faller emitter. | `80:D3BD` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$0B | 1 | Source parameter passed intact to the child. All 12 placements in the X1 inventory supply $00. | `81:FC95` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$0C | 2 | Offset of the expanded event record in WRAM bank $7E. Retirement clears its first byte when this offset is nonzero. This is distinct from the parent address passed to the child. | `81:FCD8` |
| Type 2 marker at D, $1D08 + slot number times $10 | +$0E | 2 | Little-endian countdown in eligible updates. Initialized to one, decremented only inside both limits and reloaded to $01A4 on either allocation result. | `81:FC54`, `81:FC56`, `81:FC5F`, `81:FC9D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5BA` | `0F F6` | `80` | `80:F60F` | `80:D3C1` | Entry $05 in the 35-word type 2 table beginning at $80:F5B0. The scanner doubles the byte selector without a local bounds check. |
| `80:F610` | `47 FC 81` | encoded | `81:FC47` | `80:F60F` | Long call encoded in the five-byte veneer for type 2 event $05. |
| `81:D30F` | `1B D3` | `81` | `81:D31B` | `81:D2D5` | State 0 for child initialization. Entries are program-bank words selected by an even byte displacement. |
| `81:D311` | `7A D3` | `81` | `81:D37A` | `81:D2D5` | State 2, the descent routine selected by common initialization. |
| `81:D313` | `A0 D3` | `81` | `81:D3A0` | `81:D2D5` | State 4, the pursuit entry after crossing the camera threshold. |
| `81:D315` | `47 D4` | `81` | `81:D447` | `81:D2D5` | State 6, the escape path selected by a failed anchor comparison. |
| `81:D31C` | `D0 A1 84` | encoded | `84:A1D0` | `81:D31B` | Count matching objects in the regular enemy pool, excluding the current slot. |
| `81:D324` | `98 83 82` | encoded | `82:8398` | `81:D323` | Release the rejected child without dereferencing its parent field. |
| `81:D329` | `7D 82 82` | encoded | `82:827D` | `81:D328` | Common initialization sets phase two. |
| `81:D353` | `07 8F 84` | encoded | `84:8F07` | `81:D352` | Select the initial child pose. |
| `81:D37B` | `EA 8E 84` | encoded | `84:8EEA` | `81:D37A` | Advance the falling pose before movement. |
| `81:D37F` | `0A 82 82` | encoded | `82:820A` | `81:D37E` | Apply the native displacement using the child velocity words. |
| `81:D39E` | `F8 D4` | `81` | `81:D4F8` | `81:D39D` | Branch to the saved-anchor comparison. |
| `81:D463` | `07 8F 84` | encoded | `84:8F07` | `81:D462` | Select the escape pose on first entry for the zero-parameter child. |
| `81:D467` | `0A 82 82` | encoded | `82:820A` | `81:D466` | Apply upward movement during escape. |
| `81:D46B` | `EA 8E 84` | encoded | `84:8EEA` | `81:D46A` | Update the escape pose after movement. |
| `81:D473` | `2C D5` | `81` | `81:D52C` | `81:D472` | Tail transfer for the alternative nonzero parameter. |
| `81:FC4E` | `D2 FC` | `81` | `81:FCD2` | `81:FC4D` | Near jump to the common lifetime check. |
| `81:FC59` | `A4 FC` | `81` | `81:FCA4` | `81:FC58` | Check the two player distances before advancing time. |
| `81:FC66` | `21 83 82` | encoded | `82:8321` | `81:FC65` | Search the 15-slot enemy pool and report availability through Z. |
| `81:FCA2` | `4D FC` | `81` | `81:FC4D` | `81:FCA1` | Return through the shared event-exit trampoline. |
| `81:FCD3` | `6E 80 82` | encoded | `82:806E` | `81:FCD2` | Test the marker against both padded camera intervals after any child creation. |
| `81:FCD9` | `87 83 82` | encoded | `82:8387` | `81:FCD8` | Long tail jump to the shared event release path. Its long return resumes at the veneer with wide indexes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B9

Normal type 2 slot scan after $80:D3B7 sets byte A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B9   8   8   LDA $00           ; Read the live marker status. The outer loop starts D at $1D08 and advances by $10 up to the exclusive limit $1E08.
80:D3BB   8   8   BEQ $80:D3C4      ; An empty marker slot advances to the next slot.
80:D3BD   8   8   LDA $0A           ; Fetch the selector from +$0A in the marker slot.
80:D3BF   8   8   ASL A             ; Multiply the selector by two bytes per table entry.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call the bank $80 veneer. Selector $05 chooses $F5BA. The alternate pass at $D3E2 uses the same directory but requires bit 7 of the slot status.
```

### 80:F60F

Type 2 event $05 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F60F   8   8   JSL $81FC47       ; Call the event routine in bank $81 with the live marker slot in D.
```

### 80:F613

Near return after the long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F613   8   8   RTS               ; Return to the near dispatcher. The keep path has byte indexes as shown. Retirement returns with wide indexes and this RTS is independent of width.
```

### 81:FC47

Distinguish the first visit from all later visits.

```asm
; Source    M   X   Instruction       Interpretation
81:FC47   8   8   LDA $01           ; Read the event initialization byte.
81:FC49   8   8   BEQ $81:FC50      ; Only zero enters the one-time initialization.
81:FC4B   8   8   BRA $81:FC58      ; Every nonzero value reuses the current timer and jumps directly to the proximity test.
```

### 81:FC4D

Shared exit trampoline.

```asm
; Source    M   X   Instruction       Interpretation
81:FC4D   8   8   JMP $FCD2         ; Jump to the camera-lifetime check, which runs even if the distance test failed.
```

### 81:FC50

Arm the initial countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:FC50   8   8   INC $01           ; Increment the zero initialization byte to one.
81:FC52   8   8   LDA #$01
81:FC54   8   8   STA $0E           ; Set the timer low byte to one.
81:FC56   8   8   STZ $0F           ; Clear the timer high byte. Fall through to test this same update.
```

### 81:FC58

Count only updates inside the square and try to allocate on expiry.

```asm
; Source    M   X   Instruction       Interpretation
81:FC58   8   8   JSR $FCA4         ; Compare the marker and player integer coordinates. The helper returns byte A with Z set for inside.
81:FC5B   8   8   BNE $81:FCA1      ; Outside the square, skip the decrement and retain any time remaining.
81:FC5D   8   8   REP #$20          ; Widen A for the memory decrement.
81:FC5F  16   8   DEC $0E           ; Decrement the entire 16-bit countdown in place.
81:FC61  16   8   SEP #$20          ; Restore byte A while preserving the zero result of the word decrement.
81:FC63   8   8   BNE $81:FCA1      ; With time left, skip allocation and proceed to the camera check.
81:FC65   8   8   JSL $828321       ; Request one enemy slot from $82:8321. Both returns have byte A and 16-bit indexes.
```

### 81:FC69

Initialize the allocated child relative to the camera and retain its marker coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:FC69   8  16   BNE $81:FC9A      ; On allocation failure, bypass all child writes and still reload the full delay.
81:FC6B   8  16   REP #$20          ; Use word A for the parent address and integer coordinates.
81:FC6D  16  16   TDC               ; Read the live direct-page register, the address of this marker slot.
81:FC6E  16  16   STA $000C,X       ; Write the marker slot address to child +$0C. The marker itself has a separate +$0C record offset.
81:FC71  16  16   LDA $1E4D         ; Read camera left in integer pixels.
81:FC74  16  16   CLC
81:FC75  16  16   ADC #$0090        ; Add 144 pixels. This horizontal placement does not use the marker X.
81:FC78  16  16   STA $0005,X       ; Write the child integer X. Fractional X is not initialized here.
81:FC7B  16  16   LDA $1E50         ; Read camera top in pixels.
81:FC7E  16  16   STA $0008,X       ; Store the child integer Y at that top edge.
81:FC81  16  16   LDA $05           ; Read the marker X separately.
81:FC83  16  16   STA $0037,X       ; Store the marker X anchor in the child.
81:FC86  16  16   LDA $08           ; Read the marker Y.
81:FC88  16  16   STA $0039,X       ; Store the marker Y anchor in the child.
81:FC8B  16  16   SEP #$20          ; Use byte A for the actor selector, activation and parameter.
81:FC8D   8  16   LDA #$10
81:FC8F   8  16   STA $000A,X       ; Set the enemy selector to $10.
81:FC92   8  16   INC $0000,X       ; Increment the first byte of the free slot from zero to one.
81:FC95   8  16   LDA $0B           ; Read the marker parameter without a mask.
81:FC97   8  16   STA $000B,X       ; Pass the parameter to the activated child before reloading the timer.
```

### 81:FC9A

Restart the timer after either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
81:FC9A   8  16   LDX #$01A4        ; The allocator leaves wide indexes. Load 420, measured in eligible updates.
81:FC9D   8  16   STX $0E           ; Replace the full timer word, including on pool exhaustion.
81:FC9F   8  16   SEP #$10          ; Restore byte indexes for the event exit.
```

### 81:FCA1

Unify all outcomes.

```asm
; Source    M   X   Instruction       Interpretation
81:FCA1   8   8   JMP $FC4D         ; Take the same camera-lifetime exit after a spawn, a failed allocation, an unfinished countdown or an out-of-range update.
```

### 81:FCA4

Check the two integer distances independently with exclusive 128-pixel bounds.

```asm
; Source    M   X   Instruction       Interpretation
81:FCA4   8   8   REP #$20          ; Switch to 16-bit coordinate arithmetic.
81:FCA6  16   8   LDA $05           ; Start with the marker X.
81:FCA8  16   8   SEC
81:FCA9  16   8   SBC $0BAD         ; Subtract the player X word, setting carry on unsigned no-borrow.
81:FCAC  16   8   BCS $81:FCB2      ; If the marker X is greater than or equal to player X, retain the difference.
81:FCAE  16   8   EOR #$FFFF        ; Otherwise complement and increment to get the unsigned magnitude.
81:FCB1  16   8   INC A
81:FCB2  16   8   CMP #$0080        ; Compare against 128 pixels.
81:FCB5  16   8   BCS $81:FCCD      ; A distance of 128 or more fails without a Y test.
81:FCB7  16   8   LDA $08           ; Read the marker Y.
81:FCB9  16   8   SEC
81:FCBA  16   8   SBC $0BB0         ; Subtract integer player Y.
81:FCBD  16   8   BCS $81:FCC3      ; Skip negation when there was no borrow.
81:FCBF  16   8   EOR #$FFFF        ; Convert the borrowed result to its magnitude.
81:FCC2  16   8   INC A
81:FCC3  16   8   CMP #$0080        ; Apply the same threshold on Y.
81:FCC6  16   8   BCS $81:FCCD      ; Equality is outside the square on this axis as well.
81:FCC8  16   8   SEP #$20          ; Restore byte A.
81:FCCA   8   8   LDA #$00          ; Return zero for two accepted axes.
81:FCCC   8   8   RTS
```

### 81:FCCD

Return an outside result.

```asm
; Source    M   X   Instruction       Interpretation
81:FCCD  16   8   SEP #$20          ; Both early rejects arrive with a word accumulator.
81:FCCF   8   8   LDA #$01          ; Return one and clear Z to suspend the timer.
81:FCD1   8   8   RTS
```

### 81:FCD2

Retire or retain this marker after the spawn decision.

```asm
; Source    M   X   Instruction       Interpretation
81:FCD2   8   8   JSL $82806E       ; The camera check reads the marker coordinates from D. For ordinary stage coordinates, carry stays clear for X relative to camera left in [-64,320) and Y relative to camera top in [-64,288).
81:FCD6   8   8   BCC $81:FCDC      ; Keep the event slot when both coordinates are in range.
81:FCD8   8   8   JML $828387       ; Tail-transfer to retirement on carry set. The helper clears the referenced event record byte if present and zeros the marker slot words at +$00, +$02 and +$0E.
```

### 81:FCDC

Keep the marker active.

```asm
; Source    M   X   Instruction       Interpretation
81:FCDC   8   8   RTL               ; Return to the veneer with the countdown retained.
```

### 81:D2CF

Child object $10 state selection once the enemy update reaches this slot.

```asm
; Source    M   X   Instruction       Interpretation
81:D2CF   8   8   LDA $36           ; Read the saved bits from the child, now addressed through D.
81:D2D1   8   8   TSB $11           ; Merge the saved mask into the actor flags.
81:D2D3   8   8   LDX $01           ; The primary state byte supplies an even byte displacement into the six-word table.
81:D2D5   8   8   JSR ($D30F,X)     ; Call the state in bank $81. The marker acquired a child slot whose first word was zero, so the child starts at offset zero.
```

### 81:D31B

Reject a third active object of the same ID during child initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:D31B   8   8   JSL $84A1D0       ; Count other occupied enemy slots with the same object selector. Return Y is twice that count, with byte indexes.
81:D31F   8   8   CPY #$03          ; Compare this even byte count with three. Zero or one peer passes, two or more peers fail.
81:D321   8   8   BCC $81:D328      ; A value below three continues normal setup.
81:D323   8   8   JSL $828398       ; Release this child through the slot-only cleanup entry. This skips the parent-byte clear at $82:8394.
81:D327   8   8   RTS               ; Return to the actor dispatcher after the rejected setup.
```

### 84:A1D0

Count other occupied slots sharing this enemy selector.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30          ; Use word A and indexes while walking the 15 enemy slots.
84:A1D2  16  16   LDY #$0000        ; Initialize the list byte offset to zero.
84:A1D5  16  16   LDX #$0E68        ; Start at the first regular enemy slot.
84:A1D8  16  16   LDA $0000,X       ; Read each candidate first word, including its primary state byte.
84:A1DB  16  16   BEQ $84:A1F7      ; Skip an empty slot.
84:A1DD  16  16   SEP #$20          ; Use byte A to compare selectors.
84:A1DF   8  16   LDA $000A,X       ; Read the candidate selector at +$0A.
84:A1E2   8  16   CMP $0A           ; Match the current selector without considering subtype.
84:A1E4   8  16   REP #$20          ; Restore word A while retaining Z from the comparison.
84:A1E6  16  16   BNE $84:A1F7      ; Skip other enemy types.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write this candidate address at the current scratch-list offset before excluding the caller.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Save the direct-page address of the caller for comparison.
84:A1F0  16  16   CPX $002C         ; Compare the candidate slot address against the caller address.
84:A1F3  16  16   BEQ $84:A1F7      ; The caller can write a scratch word but does not advance the returned list length.
84:A1F5  16  16   INY               ; Advance Y twice for a matching peer, counting bytes rather than actors.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Move to the next $40-byte slot.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228        ; Use the address immediately beyond the 15-slot pool as the exclusive bound.
84:A200  16  16   BCC $84:A1D8      ; Continue through the remaining slots.
84:A202  16  16   SEP #$30          ; Narrow A and both indexes. Fourteen peers give a maximum returned Y of 28.
84:A204   8   8   RTL
```

### 81:D328

Accepted child setup and the parameter check.

```asm
; Source    M   X   Instruction       Interpretation
81:D328   8   8   JSL $82827D       ; The common initializer writes primary state two before returning.
81:D32C   8   8   LDA $11
81:D32E   8   8   AND #$0E
81:D330   8   8   STA $36           ; Preserve bits 1..3 of the actor flags.
81:D332   8   8   STZ $3B           ; Clear the contact latch for this child.
81:D334   8   8   LDA #$01
81:D336   8   8   STA $27           ; Set the low health byte to one.
81:D338   8   8   LDA #$02
81:D33A   8   8   STA $26           ; Write two to the child byte at +$26.
81:D33C   8   8   LDA #$04
81:D33E   8   8   STA $12           ; Initialize +$12 to four.
81:D340   8   8   REP #$20          ; Use words for velocity and the collision descriptor offset.
81:D342  16   8   STZ $1A           ; Zero horizontal speed.
81:D344  16   8   LDA #$FE00
81:D347  16   8   STA $1C           ; Set the native upward-positive velocity word to $FE00. The displacement routine subtracts it, moving down two pixels per update.
81:D349  16   8   LDA #$C8D5
81:D34C  16   8   STA $20           ; Store the child collision descriptor offset $C8D5.
81:D34E  16   8   SEP #$20          ; Return to byte A.
81:D350   8   8   LDA #$00
81:D352   8   8   JSL $848F07       ; Request the initial pose with selector zero. The pose service saves and restores the caller status.
81:D356   8   8   LDA $0B           ; Read the parameter supplied by the event.
81:D358   8   8   BEQ $81:D375      ; All inventoried placements take the zero branch. The alternative setup at $D35A is outside the placed emitter path.
```

### 81:D375

Zero-parameter path for the 12 placed emitters.

```asm
; Source    M   X   Instruction       Interpretation
81:D375   8   8   LDA #$30          ; Use the airborne flag mask.
81:D377   8   8   TSB $11           ; Set bits 4 and 5 of the actor flags without clearing the other bits.
81:D379   8   8   RTS
```

### 81:D37A

Advance descent before testing the moving camera threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:D37A   8   8   JSL $848EEA       ; Step the pose before updating the position.
81:D37E   8   8   JSL $82820A       ; Advance coordinates using the stored velocities. The helper preserves operand widths.
81:D382   8   8   REP #$20          ; Compare integer Y as a word.
81:D384  16   8   LDA $1E50         ; Read the camera top again on this update.
81:D387  16   8   CLC
81:D388  16   8   ADC #$0020        ; Place the comparison line 32 pixels below the top.
81:D38B  16   8   SEC
81:D38C  16   8   SBC $08           ; Subtract the post-move child Y word.
81:D38E  16   8   BCS $81:D39B      ; No unsigned borrow leaves the phase unchanged before the anchor check.
81:D390  16   8   CMP #$0040        ; On borrow, examine the wrapped difference.
81:D393  16   8   BCC $81:D39B      ; A wrapped difference below $0040 also leaves this phase unchanged.
81:D395  16   8   SEP #$20          ; Switch to byte A for the state transition.
81:D397   8   8   LDA #$04
81:D399   8   8   STA $01           ; Select pursuit at byte offset four before the independent anchor check.
```

### 81:D39B

Converge on the child anchor test.

```asm
; Source    M   X   Instruction       Interpretation
81:D39B  16   8   SEP #$20          ; Normalize to byte A. The conditional edges arrive with word A, while the pursuit write falls through with byte A.
81:D39D   8   8   JMP $D4F8         ; Tail-call the anchor test. It can override pursuit with escape in the same update.
```

### 81:D4F8

Check the active child against the copied marker after movement.

```asm
; Source    M   X   Instruction       Interpretation
81:D4F8   8   8   LDA $00           ; Read the child status byte in its own direct page.
81:D4FA   8   8   BEQ $81:D522      ; A zero child status bypasses this distance check.
81:D4FC   8   8   REP #$20          ; Use word A for both anchor distances.
81:D4FE  16   8   LDA $37           ; Read the anchor copied by $FC83, independent of current child X.
81:D500  16   8   SEC
81:D501  16   8   SBC $0BAD         ; Subtract the unsigned player coordinate.
81:D504  16   8   BCS $81:D50A      ; Keep the difference on no borrow.
81:D506  16   8   EOR #$FFFF        ; Negate the borrowed difference to get its magnitude.
81:D509  16   8   INC A
81:D50A  16   8   CMP #$0100        ; Use a 256-pixel horizontal threshold.
81:D50D  16   8   BCS $81:D523      ; Equality or greater triggers escape.
81:D50F  16   8   LDA $39           ; Read the marker Y copied by $FC88.
81:D511  16   8   SEC
81:D512  16   8   SBC $0BB0         ; Subtract player Y.
81:D515  16   8   BCS $81:D51B      ; A nonnegative unsigned difference already holds the magnitude.
81:D517  16   8   EOR #$FFFF        ; Negate the borrowed result.
81:D51A  16   8   INC A
81:D51B  16   8   CMP #$00C0        ; Use a 192-pixel vertical threshold.
81:D51E  16   8   BCS $81:D523      ; Equality or greater also triggers escape.
81:D520  16   8   SEP #$20          ; Restore byte A on the no-change path.
81:D522   8   8   RTS
```

### 81:D523

Enter the escape state at either anchor limit.

```asm
; Source    M   X   Instruction       Interpretation
81:D523  16   8   SEP #$20          ; Narrow A for byte-state writes.
81:D525   8   8   LDA #$06
81:D527   8   8   STA $01           ; Set the primary byte offset to six.
81:D529   8   8   STZ $02           ; Clear the secondary state to request the escape initialization.
81:D52B   8   8   RTS
```

### 81:D447

Run the escape phase selected by the anchor limits.

```asm
; Source    M   X   Instruction       Interpretation
81:D447   8   8   LDA $02           ; Read the secondary state cleared by the distance check.
81:D449   8   8   BNE $81:D466      ; Skip the one-time setup on later visits.
81:D44B   8   8   INC $02           ; Mark escape as initialized.
81:D44D   8   8   REP #$20          ; Use word speeds.
81:D44F  16   8   LDA #$0400
81:D452  16   8   STA $1C           ; Store $0400, equivalent to four pixels upward when the movement service subtracts this velocity.
81:D454  16   8   STZ $1A           ; Remove horizontal motion.
81:D456  16   8   SEP #$20          ; Switch back to byte A.
81:D458   8   8   LDA $36
81:D45A   8   8   TSB $11           ; Merge the saved flag bits.
81:D45C   8   8   LDA $0B
81:D45E   8   8   BNE $81:D466      ; A nonzero parameter skips the pose request.
81:D460   8   8   LDA #$01
81:D462   8   8   JSL $848F07       ; Select the escape pose for the placed zero-parameter children.
81:D466   8   8   JSL $82820A       ; Apply displacement on the first escape-phase visit and subsequent visits.
81:D46A   8   8   JSL $848EEA       ; Advance the pose after moving.
81:D46E   8   8   LDA $0B
81:D470   8   8   BEQ $81:D475      ; The placed zero-parameter route returns immediately.
81:D472   8   8   JMP $D52C         ; A nonzero parameter instead transfers to the terrain resolver.
```

### 81:D475

Airborne escape phase return.

```asm
; Source    M   X   Instruction       Interpretation
81:D475   8   8   RTS               ; Resume the common actor processing after the airborne phase.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X1/Module.cs`
- `XSharp.Enemies.X1/Enemies/SineFallerSpawner.cs`
- `XSharp.Enemies.X1/Enemies/SineFaller.cs`
- `XSharp.Enemies.X1/Enemies/SineFallerMotion.cs`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/enemies/native/ground-sine-faller-source.json`
- `docs/enemies/native/review/X1-GroundSineFaller.md`
- `XSharp.Tests/SineFallerIntegrationTests.cs`

## Open questions

- The event inventory establishes placements, not their activation order in gameplay. This static review did not measure live timing, spawn admission order or which markers persist between camera updates. The child pursuit, damage processing and nonzero-parameter terrain path are outside the selected continuation.
- XSharp SineFallerSpawner checks a live player and optionally uses the original slot pool. The ROM handler reads the player words directly and always scans the native pool. The event carries its slot address at child +$0C, while the managed emitter explicitly passes EmitterOrigin. No dependency on that address beyond the shown writes and cleanup distinction is inferred.
- The native proximity and anchor checks compare unsigned coordinate words. The managed airborne emitter and motion class subtract signed floor values. For example, a synthetic anchor at 8 and player X of -1 gives native distance 65527 versus managed distance 9. This boundary difference was derived from code and is not established for the placed markers.
