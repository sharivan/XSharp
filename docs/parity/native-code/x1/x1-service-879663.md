# X1 — Flame Mammoth attack rerolls and the separate oil launch draw

X1 USA 1.0. The body selector already covered in the first review was checked again against the oil slot lifecycle. It consumes a low-nibble sample for each candidate. Oil-cap and repeat rejections jump to different entries. An accepted oil choice does not itself draw a velocity. A later positive marker must reserve a slot, whose first live-parent dispatch takes a separate seven-bit sample with word A. All six oil phases retain type $21, including the burning phase. A static comparison covered the 1536 band and byte combinations and both signed velocity bases for all 65536 seed words. For an intact trunk, distance 60, screen row 112, last attack jump and a single previous jump, seed $1082 yields low byte $B3 (oil), then $48 (fire). With two active oils outside slot zero the second draw belongs to the chooser, leaving state $9548. With one oil, the first roll suffices and leaves $31B3. This example assumes no concurrent seed changes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Flame Mammoth direct page | +$02 | 1 | Even action offset 0 jump, 2 oil, 4 fire, 6 reversal. Candidate writes can precede rejection. | `87:9307`, `87:962A`, `87:9675`, `87:96C2`, `87:96F9` |
| Flame Mammoth direct page | +$36 | 1 | Nonzero selects intact rows and enforces repetition rejection. Zero adds 48 table bytes and disables that rejection. | `87:96AA`, `87:970D` |
| Flame Mammoth direct page | +$3B | 1 | Previously accepted action offset, separate from the current candidate. | `87:962C`, `87:9679`, `87:96FB`, `87:96FF` |
| Flame Mammoth direct page | +$3C | 1 | Consecutive action count in one byte. Ordinary intact draws reroll when the same action already occurred at least three times. | `87:9630`, `87:9681`, `87:9684`, `87:9703`, `87:9707`, `87:9715` |
| ROM data bank $86 | $C843 | 96 | Six rows of 16 byte offsets. At distances 0..79, 80..127 and 128 or more, the intact rows have 4, 5 and 2 oil entries. Trunkless rows contain none. Counts describe raw indices, before any rejection. | `87:9695`, `87:96A0`, `87:96AF`, `87:96BF` |
| Low WRAM mirror | $0000 | 2 | Transient scratch. The body uses the low byte for row then remaining matches. Oil launch stores a signed speed base as a word. Drag reuses the word as a rounding correction. | `87:96B1`, `87:96CA`, `87:96DE`, `87:8729`, `87:8734`, `87:88A1`, `87:88AC` |
| Low WRAM mirror | $0BA6 | 2 | Shared little-endian generator state. Body selection consumes the new low nibble. Launch consumes the low seven bits of another step. | `84:9089`, `84:9094`, `84:9098`, `84:909B` |
| Low WRAM mirror | $1428 | 512 | Eight projectile records of $40 bytes, exclusive end $1628. The cap and ignition checks inspect active and type bytes. | `87:96CF`, `87:96EC`, `87:96F2`, `80:D4A5`, `80:D4B5`, `80:D4B8`, `87:8795`, `87:87C4`, `87:87CA` |
| Oil projectile direct page | +$00 | 1 | Active byte. The allocator checks a zero word including phase. Scans instead require this byte alone to be nonzero before inspecting type. | `87:94AB`, `87:96D2`, `80:D4AB`, `87:8798`, `82:83A5` |
| Oil projectile direct page | +$01 | 1 | Even phase offsets 0, 2, 4, 6, 8, 10 select initialization, flight, puddle, ignition, rising and burn. The type does not change across these phases. | `87:86EE`, `87:8703`, `87:8771`, `87:87AE`, `87:87EA`, `87:884A` |
| Oil projectile direct page | +$0A | 1 | Type $21 persists after ignition. Type $20 is the separate projectile checked for ignition. | `87:94B0`, `87:96D7`, `80:D4F9`, `87:879D` |
| Oil projectile direct page | +$0C | 2 | Parent record base stored from D. Indirect indexed load tests bits 0..6 at parent +$27 before dispatch. | `87:94D6`, `87:86E4` |
| Oil projectile direct page | +$11 | 1 | Flags. Parent bit 6 is copied on spawn and combined with a bank $7F parameter before choosing the signed speed base. | `87:94B7`, `87:8719`, `87:871B`, `87:87F6` |
| Oil projectile direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixels per movement update. Launch adds 0..127 to +640 or -768. | `87:8737` |
| Oil projectile direct page | +$1C | 2 | Signed vertical velocity in 1/256 pixels per update. Positive is upward. Launch writes +512. | `87:873C` |
| Oil projectile direct page | +$1E | 1 | Gravity magnitude 48, subtracted from upward velocity before movement. | `87:8747` |
| Oil projectile direct page | +$20 | 2 | Descriptor offset into the assumed data bank. Oil uses $C36F, flame $C383, rising contact temporarily $C38D plus the low marker nibble. | `87:8741`, `87:880F`, `87:8833`, `87:8840` |
| Oil projectile direct page | +$2B | 1 | Terrain mask. Bit 2 enters the puddle phase. Bits 0 or 1 cause removal in later phases. | `87:8763`, `87:8881` |
| Oil projectile direct page | +$37 | 1 | Remaining burn updates. The zero tick frees the record before contact. | `87:8854`, `87:8867`, `87:8873` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:9472` | `63 96` | `87` | `87:9663` | `87:9471` | Bank $87 recovery jump, no new stack frame. |
| `87:9500` | `63 96` | `87` | `87:9663` | `87:94FF` | Bank $87 recovery jump, no new stack frame. |
| `87:95B1` | `63 96` | `87` | `87:9663` | `87:95B0` | Bank $87 recovery jump, no new stack frame. |
| `87:9636` | `63 96` | `87` | `87:9663` | `87:9635` | Bank $87 recovery jump, no new stack frame. |
| `87:96B5` | `86 90 84` | encoded | `84:9086` | `87:96B4` | Shared RNG entered with byte A during body selection. |
| `87:96E6` | `63 96` | `87` | `87:9663` | `87:96E5` | Two-oil rejection returns to the top of the selector. |
| `87:9712` | `87 96` | `87` | `87:9687` | `87:9711` | Repeat rejection enters the distance test. |
| `87:9718` | `3C 97` | `87` | `87:973C` | `87:9717` | The separate proximity override consults the first physical slot only. |
| `87:9396` | `75 94` | `87` | `87:9475` | `87:9309` | Oil entry, second of four words beginning at $9394. |
| `87:947C` | `97 94` | `87` | `87:9497` | `87:9477` | Oil emission handler for step $02. |
| `87:94A6` | `58 83 82` | encoded | `82:8358` | `87:94A5` | Shared projectile allocation scans words from $1428 to below $1628. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Short dispatcher call from the projectile loop. |
| `80:F7D5` | `99 F8` | `80` | `80:F899` | `80:D4FD` | Projectile type $21 selects word $F793 + $42 in bank $80. |
| `80:F89A` | `E2 86 87` | encoded | `87:86E2` | `80:F899` | Long oil handler address. |
| `87:86EB` | `A3 83 82` | encoded | `82:83A3` | `87:86EA` | Early release on zero parent health. |
| `87:86F3` | `01 87` | `87` | `87:8701` | `87:86F0` | Launch at byte offset $00. |
| `87:86F5` | `5B 87` | `87` | `87:875B` | `87:86F0` | Flight at byte offset $02. |
| `87:86F7` | `7F 87` | `87` | `87:877F` | `87:86F0` | Puddle at byte offset $04. |
| `87:86F9` | `D3 87` | `87` | `87:87D3` | `87:86F0` | Ignition at byte offset $06. |
| `87:86FB` | `17 88` | `87` | `87:8817` | `87:86F0` | Rising flame at byte offset $08. |
| `87:86FD` | `5A 88` | `87` | `87:885A` | `87:86F0` | Burning at byte offset $0A. |
| `87:872D` | `86 90 84` | encoded | `84:9086` | `87:872C` | Same RNG used by the chooser, this time entered with word A. |
| `87:8788` | `86 88` | `87` | `87:8886` | `87:8787` | Local player drag helper. |
| `87:87A5` | `0E 9C 84` | encoded | `84:9C0E` | `87:87A4` | Compare the oil direct page with the fire candidate at word X. |
| `87:878B` | `81 88` | `87` | `87:8881` | `87:878A` | Common two-bit side test in bank $87. |
| `87:87DC` | `81 88` | `87` | `87:8881` | `87:87DB` | Common two-bit side test in bank $87. |
| `87:8820` | `81 88` | `87` | `87:8881` | `87:881F` | Common two-bit side test in bank $87. |
| `87:8863` | `81 88` | `87` | `87:8881` | `87:8862` | Common two-bit side test in bank $87. |
| `87:888C` | `0E 9C 84` | encoded | `84:9C0E` | `87:888B` | Compare the current puddle to the player at X = $0BA8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:9471

Jump recovery expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:9471   8   8   JMP $9663         ; Tail jump with byte A and X after the recovery timer reaches zero.
```

### 87:94FF

Oil recovery expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:94FF   8   8   JMP $9663         ; The oil action can return to the selector while earlier projectiles are still active.
```

### 87:95B0

Fire recovery expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:95B0   8   8   JMP $9663         ; Reuse the indexed combat return address.
```

### 87:9624

Decide whether reversal recovery needs a draw.

```asm
; Source    M   X   Instruction       Interpretation
87:9624   8   8   LDA $35           ; Read the count of unspent fire attempts.
87:9626   8   8   BEQ $87:9635      ; Zero enters the common chooser through $87:9635.
87:9628   8   8   LDA #$04
87:962A   8   8   STA $02           ; A pending burst resumes fire without consulting position or RNG.
87:962C   8   8   STA $3B           ; Set the history byte to fire as well.
87:962E   8   8   LDA #$01
87:9630   8   8   STA $3C           ; Reset run length to one.
87:9632   8   8   STZ $03           ; Restart at substate zero.
87:9634   8   8   RTS
```

### 87:9635

Reversal with no pending fire.

```asm
; Source    M   X   Instruction       Interpretation
87:9635   8   8   JMP $9663         ; Jump directly to the same routine as the other three expiry paths.
```

### 87:9663

Force jump before any draw if the player is high on the screen.

```asm
; Source    M   X   Instruction       Interpretation
87:9663   8   8   STZ $03           ; Byte A and indices on all four normal entries and the oil-cap retry. Clear only the attack substate.
87:9665   8   8   REP #$20          ; Use word arithmetic for screen Y.
87:9667  16   8   LDA $0BB0
87:966A  16   8   SEC
87:966B  16   8   SBC $1E50         ; Compute (player Y - camera Y) modulo 65536 in integer pixels.
87:966E  16   8   CMP #$0070
87:9671  16   8   BCS $87:9687      ; Unsigned values 112 or larger proceed to the distance test, including wrapped negative differences.
87:9673  16   8   SEP #$20          ; Return to byte A.
87:9675   8   8   STZ $02           ; Force the jump offset and reset its step.
87:9677   8   8   STZ $03
87:9679   8   8   LDA $3B
87:967B   8   8   BEQ $87:9684      ; If history is already jump, increment the run even past the ordinary limit.
87:967D   8   8   STZ $3B           ; Otherwise replace the history with jump.
87:967F   8   8   LDA #$01
87:9681   8   8   STA $3C           ; Start a run of one. This bypasses both oil checks.
87:9683   8   8   RTS
```

### 87:9684

Successive forced jumps.

```asm
; Source    M   X   Instruction       Interpretation
87:9684   8   8   INC $3C           ; Increment the run byte modulo 256 without an RNG call.
87:9686   8   8   RTS
```

### 87:9687

Compute unsigned distance and the far band.

```asm
; Source    M   X   Instruction       Interpretation
87:9687  16   8   REP #$20          ; The screen test arrives with word A and the repeat retry with byte A. REP normalizes both before the first operand.
87:9689  16   8   LDA $05
87:968B  16   8   SEC
87:968C  16   8   SBC $0BAD         ; Subtract integer player X from body X.
87:968F  16   8   BCS $87:9695      ; No borrow means the difference is already nonnegative as an unsigned distance.
87:9691  16   8   EOR #$FFFF
87:9694  16   8   INC A             ; Otherwise finish the two-byte negation.
87:9695  16   8   CMP #$0080        ; Compare the full distance against 128 before narrowing A.
87:9698  16   8   SEP #$20
87:969A   8   8   BCC $87:96A0      ; Only values 0 through 127 reach the byte comparison.
87:969C   8   8   LDA #$20
87:969E   8   8   BRA $87:96AA      ; Start the far band at offset $20.
```

### 87:96A0

Select the two nearby bands.

```asm
; Source    M   X   Instruction       Interpretation
87:96A0   8   8   CMP #$50
87:96A2   8   8   BCC $87:96A8      ; Distances below 80 take the zero base.
87:96A4   8   8   LDA #$10
87:96A6   8   8   BRA $87:96AA      ; Distances 80 through 127 enter with base $10.
```

### 87:96A8

Draw an attack and reject a third active oil.

```asm
; Source    M   X   Instruction       Interpretation
87:96A8   8   8   LDA #$00          ; Close band only. The other two bands enter at $96AA.
87:96AA   8   8   LDX $36
87:96AC   8   8   BNE $87:96B1      ; A nonzero trunk strength keeps the first three rows.
87:96AE   8   8   CLC
87:96AF   8   8   ADC #$30          ; With no trunk advance by three rows of 16 bytes.
87:96B1   8   8   STA $0000         ; Save the row in absolute scratch, distinct from the current direct page.
87:96B4   8   8   JSL $849086       ; Consume one shared sample with byte A. Rejections can return here on the same update.
87:96B8   8   8   AND #$0F          ; Use only the low nibble, unlike the oil launch draw.
87:96BA   8   8   CLC
87:96BB   8   8   ADC $0000         ; The combined index is 0 through 95.
87:96BE   8   8   TAX
87:96BF   8   8   LDA $C843,X       ; Read a byte through DBR $86. The output is already an even offset into the action table.
87:96C2   8   8   STA $02           ; Store the candidate separately from the last accepted action.
87:96C4   8   8   CMP #$02
87:96C6   8   8   BNE $87:96F9      ; Only an oil candidate scans the projectile array.
87:96C8   8   8   LDA #$02
87:96CA   8   8   STA $0000         ; Reuse scratch as a countdown of two matches.
87:96CD   8   8   REP #$10          ; Widen indices while retaining byte occupancy and type loads.
87:96CF   8  16   LDX #$1428
87:96D2   8  16   LDA $0000,X
87:96D5   8  16   BEQ $87:96E8      ; Ignore entries with a zero active byte.
87:96D7   8  16   LDA $000A,X
87:96DA   8  16   CMP #$21
87:96DC   8  16   BNE $87:96E8      ; Require type $21. This loop checks neither owner nor projectile phase.
87:96DE   8  16   DEC $0000         ; Subtract one per active oil.
87:96E1   8  16   BNE $87:96E8      ; One match still allows the candidate.
87:96E3   8  16   SEP #$10          ; Restore byte indices on the early reject path.
87:96E5   8   8   JMP $9663         ; The second match discards the draw and rechecks player height before the next roll.
```

### 87:96E8

Advance through the eight physical projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
87:96E8   8  16   REP #$20
87:96EA  16  16   TXA
87:96EB  16  16   CLC
87:96EC  16  16   ADC #$0040        ; Increment the word address by $40.
87:96EF  16  16   TAX
87:96F0  16  16   SEP #$20
87:96F2   8  16   CPX #$1628        ; Compare with the exclusive bound $1628.
87:96F5   8  16   BCC $87:96D2      ; Loop from $1428 through $15E8 inclusive.
87:96F7   8  16   SEP #$10          ; Return to byte indices before history handling.
```

### 87:96F9

Accept a changed candidate.

```asm
; Source    M   X   Instruction       Interpretation
87:96F9   8   8   LDA $02
87:96FB   8   8   CMP $3B
87:96FD   8   8   BEQ $87:9707      ; Equal candidates must pass the repetition rule first.
87:96FF   8   8   STA $3B           ; Record the new action.
87:9701   8   8   LDA #$01
87:9703   8   8   STA $3C           ; The first occurrence counts as one.
87:9705   8   8   BRA $87:9717      ; The first-slot reversal rule may still override the accepted action.
```

### 87:9707

Reject a fourth ordinary repeat only with a trunk.

```asm
; Source    M   X   Instruction       Interpretation
87:9707   8   8   LDA $3C
87:9709   8   8   CMP #$03
87:970B   8   8   BCC $87:9714      ; Run lengths zero through two allow another occurrence.
87:970D   8   8   LDX $36
87:970F   8   8   BEQ $87:9714      ; An absent trunk disables this rejection.
87:9711   8   8   JMP $9687         ; Unlike oil-cap retries, repeat rejection resumes at distance calculation, omitting the height check.
```

### 87:9714

Commit a repeat before applying the edge override.

```asm
; Source    M   X   Instruction       Interpretation
87:9714   8   8   INC A
87:9715   8   8   STA $3C           ; Write the incremented run byte.
87:9717   8   8   JSR $973C         ; Either accepted path calls the first-slot edge test. A reversal replacement does not refund the consumed draw.
87:971A   8   8   RTS               ; Return to the indexed combat caller.
```

### 87:9307

Dispatch the body action in the combat phase.

```asm
; Source    M   X   Instruction       Interpretation
87:9307   8   8   LDX $02           ; Use the selected even byte offset, now subject to any previous overrides.
87:9309   8   8   JSR ($9394,X)     ; Offset two calls the oil substate dispatcher in program bank $87.
```

### 87:9475

Locate the oil emission step.

```asm
; Source    M   X   Instruction       Interpretation
87:9475   8   8   LDX $03           ; Read the even action step.
87:9477   8   8   JMP ($947A,X)     ; Step two selects the middle of three words in bank $87.
```

### 87:9497

Request a projectile only on a positive marker.

```asm
; Source    M   X   Instruction       Interpretation
87:9497   8   8   JSL $848EEA       ; Advance animation before inspecting its marker.
87:949B   8   8   JSL $8491BE       ; Apply the terrain helper.
87:949F   8   8   LDA $0F
87:94A1   8   8   BEQ $87:94EE      ; Zero returns without attempting allocation.
87:94A3   8   8   BMI $87:94DC      ; Bit 7 marks the end path rather than an emission.
87:94A5   8   8   JSL $828358       ; The allocator returns byte A, word X and Z set on success. No launch draw occurs in this call.
```

### 87:94A9

Populate a newly reserved type $21 slot.

```asm
; Source    M   X   Instruction       Interpretation
87:94A9   8  16   BNE $87:94D9      ; If allocation failed, skip all writes and restore byte indices.
87:94AB   8  16   INC $0000,X       ; Increment the low active byte using the returned word slot address.
87:94AE   8  16   LDA #$21
87:94B0   8  16   STA $000A,X       ; Set type $21. This is already visible to the later oil-count loop.
87:94B3   8  16   LDA $11
87:94B5   8  16   AND #$40
87:94B7   8  16   STA $0011,X       ; Copy only parent facing bit 6 into the projectile.
87:94BA   8  16   ASL A
87:94BB   8  16   ASL A             ; The second shift moves that bit into carry.
87:94BC   8  16   REP #$20
87:94BE  16  16   LDA #$002E
87:94C1  16  16   BCS $87:94C6      ; Carry selects +46 pixels, otherwise use -46.
87:94C3  16  16   LDA #$FFD2
87:94C6  16  16   CLC
87:94C7  16  16   ADC $05
87:94C9  16  16   STA $0005,X       ; Write the integer X word without replacing its subpixel byte.
87:94CC  16  16   LDA $08
87:94CE  16  16   SEC
87:94CF  16  16   SBC #$0006
87:94D2  16  16   STA $0008,X       ; Write integer Y six pixels above the body.
87:94D5  16  16   TDC               ; Read the parent direct-page base.
87:94D6  16  16   STA $000C,X       ; Store it as a word in the child. Both success and failure reach the width reset.
```

### 87:94D9

Restore byte mode on either allocation result.

```asm
; Source    M   X   Instruction       Interpretation
87:94D9  16  16   SEP #$30          ; Success reaches SEP with word A and failure with byte A. Both arrive with word X. No operand depends on that incoming A width.
87:94DB   8   8   RTS
```

### 80:D4A3

Run a projectile update only for a nonzero active byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20          ; REP forces word A before the first immediate. SEP at $D4A9 sets the widths for every slot.
80:D4A5  16   8   LDA #$1428        ; Start at the first of eight projectile records.
80:D4A8  16   8   TCD               ; The current record becomes the direct page.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Inactive entries do not dispatch.
80:D4AF   8   8   JSR $D4E9         ; Call the projectile directory wrapper.
80:D4B2   8   8   REP #$21          ; Clear carry and select word A.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Add the $40-byte stride.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Continue below the exclusive bound $1628.
80:D4BD  16   8   SEP #$30          ; Restore byte widths.
80:D4BF   8   8   RTS
```

### 80:D4E9

Dispatch the projectile by type.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot integer X before the handler.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot integer Y before the handler.
80:D4F3  16   8   SEP #$20          ; Restore byte A.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear flag bit 7 for this update.
80:D4F9   8   8   LDA $0A           ; Read type $21 for oil.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; The doubled byte indexes words in program bank $80, not the DBR used by the selection data.
```

### 80:F899

Bridge the slot directory to the oil controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F899   8   8   JSL $8786E2       ; Call the oil handler with byte widths and the projectile direct page.
80:F89D   8   8   RTS
```

### 87:86E2

Check the parent before dispatch or RNG use.

```asm
; Source    M   X   Instruction       Interpretation
87:86E2   8   8   LDY #$27          ; Index the parent record at its health byte.
87:86E4   8   8   LDA ($0C),Y       ; Read through the word previously stored at child +$0C, with the low WRAM mirror in DBR.
87:86E6   8   8   AND #$7F          ; Ignore the high flag bit.
87:86E8   8   8   BNE $87:86EE      ; A nonzero amount continues to the phase table.
87:86EA   8   8   JML $8283A3       ; Zero releases the slot before even a new projectile can draw.
```

### 87:86EE

Dispatch all six oil phases.

```asm
; Source    M   X   Instruction       Interpretation
87:86EE   8   8   LDX $01           ; Valid offsets are even, $00 through $0A.
87:86F0   8   8   JMP ($86F3,X)     ; No bounds check is present. Program bank $87 supplies six little-endian words.
```

### 87:8701

Spend one separate random sample on initial velocity, with word A.

```asm
; Source    M   X   Instruction       Interpretation
87:8701   8   8   LDA #$02
87:8703   8   8   STA $01           ; Set phase two immediately. The branch to movement waits for a future dispatch.
87:8705   8   8   STA $12
87:8707   8   8   STA $28           ; Set the receiver index to two.
87:8709   8   8   LDA #$02
87:870B   8   8   STA $26           ; Set the contact amount to two.
87:870D   8   8   STA $27           ; Initialize the local health byte to two.
87:870F   8   8   LDA $7F8201
87:8713   8   8   STA $18           ; Copy the bank $7F parameter byte.
87:8715   8   8   LDA $7F8301
87:8719   8   8   ORA $11
87:871B   8   8   STA $11           ; Merge the second parameter with the flags inherited on spawn.
87:871D   8   8   ASL A
87:871E   8   8   ASL A             ; Carry now contains bit 6 of the merged flags.
87:871F   8   8   REP #$20          ; Widen A without changing carry or index width.
87:8721  16   8   LDA #$0280
87:8724  16   8   BCS $87:8729      ; Set bit 6 retains +$0280. Clear loads -$0300.
87:8726  16   8   LDA #$FD00
87:8729  16   8   STA $0000         ; Use an absolute scratch word, not the projectile active and phase bytes.
87:872C  16   8   JSL $849086       ; Enter the shared generator with word A and byte indices. PHP and PLP restore that width.
87:8730  16   8   AND #$007F        ; Mask off the entire high byte and bit 7 of the returned low byte.
87:8733  16   8   CLC
87:8734  16   8   ADC $0000         ; Add unsigned jitter 0 through 127 to either signed base. Negative velocity becomes less negative.
87:8737  16   8   STA $1A           ; Signed X speed is +640..+767 or -768..-641 in 1/256 pixels per movement update.
87:8739  16   8   LDA #$0200
87:873C  16   8   STA $1C           ; Initial stored upward velocity is +512 in the same units.
87:873E  16   8   LDA #$C36F
87:8741  16   8   STA $20           ; Use the oil descriptor at offset $C36F.
87:8743  16   8   SEP #$20          ; Restore byte A.
87:8745   8   8   LDA #$30
87:8747   8   8   STA $1E           ; Set gravity to 48 velocity units per flight update.
87:8749   8   8   LDA #$06
87:874B   8   8   STA $16           ; Store the initial animation group byte.
87:874D   8   8   LDA #$0E
87:874F   8   8   JSL $848F07       ; Select script $0E.
87:8753   8   8   LDA #$FF
87:8755   8   8   STA $2F           ; Set the airborne flag byte.
87:8757   8   8   JML $8280B4       ; Leave without a motion call. Launch and first movement are separate updates.
```

### 84:9086

Trace the generator specifically for the word-width launch call.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16   8   PHP               ; Save status. Here A is 16 bits and X is 8 bits. The body call saves 8 and 8 instead.
84:9087  16   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Read shared state S as a word.
84:908C  16   8   ASL A
84:908D  16   8   CLC               ; Discard carry from the left shift.
84:908E  16   8   ADC $0BA6         ; In binary mode form 3*S modulo 65536.
84:9091  16   8   XBA               ; Swap the product bytes. Its original low byte becomes B.
84:9092  16   8   SEP #$20          ; Use byte operations from this point to PLP.
84:9094   8   8   STA $0BA7         ; Commit the high byte H of the product as the new state high.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add H to the original low byte after clearing carry.
84:909B   8   8   STA $0BA6         ; Store new low byte L and leave it in A.
84:909E   8   8   PLP               ; Restore the incoming width. For launch, the returned word is (low(3*S) << 8) | L, not necessarily the committed seed.
```

### 84:909F

Return from the word-width generator call.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16   8   RTL               ; The launch mask discards the product byte in B. The selector reads only four bits of L.
```

### 87:875B

Flight changes phase without changing the counted type.

```asm
; Source    M   X   Instruction       Interpretation
87:875B   8   8   JSL $8281E8       ; Apply gravity before displacement. The uncorrected first upward step is 512 - 48 = 464 subpixels.
87:875F   8   8   JSL $8491BE       ; Resolve terrain after the motion step.
87:8763   8   8   LDA $2B
87:8765   8   8   AND #$04
87:8767   8   8   BEQ $87:877B      ; Only bit 2 leads to landing.
87:8769   8   8   LDA #$56
87:876B   8   8   JSL $8088A2       ; Issue the external landing request.
87:876F   8   8   LDA #$04
87:8771   8   8   STA $01           ; Phase $04 is a grounded puddle.
87:8773   8   8   STZ $2F           ; Clear the airborne byte.
87:8775   8   8   LDA #$0F
87:8777   8   8   JSL $848F07       ; Select the puddle script.
87:877B   8   8   JML $8280B4       ; Leave through the common tail.
```

### 87:877F

Test the puddle against the player and terrain before fire.

```asm
; Source    M   X   Instruction       Interpretation
87:877F   8   8   JSL $848EEA       ; Advance the script.
87:8783   8   8   JSL $8491BE       ; Refresh terrain flags.
87:8787   8   8   JSR $8886         ; Check player overlap and apply the midpoint adjustment first.
87:878A   8   8   JSR $8881         ; Test the two side bits.
87:878D   8   8   BEQ $87:8793      ; Only a clear result permits a fire scan.
87:878F   8   8   JML $8283A3       ; Side contact releases the record immediately.
```

### 87:8793

Search for an active fire slot before igniting.

```asm
; Source    M   X   Instruction       Interpretation
87:8793   8   8   REP #$10          ; Use word indices and byte A.
87:8795   8  16   LDX #$1428        ; Start at physical slot zero.
87:8798   8  16   LDA $0000,X
87:879B   8  16   BEQ $87:87C0      ; Skip inactive slots.
87:879D   8  16   LDA $000A,X
87:87A0   8  16   CMP #$20
87:87A2   8  16   BNE $87:87C0      ; Only type $20 can ignite a puddle. No parent-address comparison occurs.
87:87A4   8  16   JSL $849C0E       ; The overlap helper takes the candidate in X, restores X and returns the overlap result in carry.
87:87A8   8  16   BCC $87:87C0      ; A miss advances the slot.
87:87AA   8  16   SEP #$10          ; On a hit restore byte indices.
87:87AC   8   8   LDA #$06
87:87AE   8   8   STA $01           ; Change the oil phase to $06 while retaining type $21.
87:87B0   8   8   LDA #$11
87:87B2   8   8   JSL $848F07       ; Select ignition script $11.
87:87B6   8   8   LDA #$5C
87:87B8   8   8   JSL $8088A2       ; Issue the external ignition request.
87:87BC   8   8   JML $8280B4       ; First overlap ends the search.
```

### 87:87C0

Bound the scan on no match.

```asm
; Source    M   X   Instruction       Interpretation
87:87C0   8  16   REP #$20
87:87C2  16  16   TXA
87:87C3  16  16   CLC
87:87C4  16  16   ADC #$0040        ; Advance by one $40-byte projectile record.
87:87C7  16  16   TAX
87:87C8  16  16   SEP #$20          ; Restore byte A only.
87:87CA   8  16   CPX #$1628
87:87CD   8  16   BCC $87:8798      ; The last candidate is $15E8.
87:87CF   8  16   JML $8280B4       ; No hit leaves through the common tail with word indices.
```

### 87:87D3

Ignition can still be removed by a side hit.

```asm
; Source    M   X   Instruction       Interpretation
87:87D3   8   8   JSL $8491BE       ; Here terrain precedes animation.
87:87D7   8   8   JSL $848EEA       ; Advance the ignition script.
87:87DB   8   8   JSR $8881         ; Read only the two side flags.
87:87DE   8   8   BEQ $87:87E4      ; A zero result permits the marker test.
87:87E0   8   8   JML $8283A3       ; Remove the slot on either side flag.
```

### 87:87E4

A negative marker raises the flame by 16 pixels.

```asm
; Source    M   X   Instruction       Interpretation
87:87E4   8   8   LDA $0F
87:87E6   8   8   BPL $87:8813      ; A clear sign bit keeps ignition active.
87:87E8   8   8   LDA #$08
87:87EA   8   8   STA $01           ; Enter phase $08.
87:87EC   8   8   LDA $7F8205
87:87F0   8   8   STA $18           ; Replace the parameter byte with the flame value.
87:87F2   8   8   LDA $7F8305
87:87F6   8   8   STA $11           ; Replace the flags rather than merging the inherited facing bit.
87:87F8   8   8   LDA #$0C
87:87FA   8   8   STA $16           ; Select the flame animation group.
87:87FC   8   8   LDA #$02
87:87FE   8   8   JSL $848F07       ; Start script two.
87:8802   8   8   REP #$20
87:8804  16   8   LDA $08
87:8806  16   8   SEC
87:8807  16   8   SBC #$0010
87:880A  16   8   STA $08           ; Subtract 16 from the integer Y word. The fraction remains unchanged.
87:880C  16   8   LDA #$C383
87:880F  16   8   STA $20           ; Install the default flame descriptor.
87:8811  16   8   SEP #$20
87:8813   8   8   JML $8280B4       ; Exit without changing the projectile type.
```

### 87:8817

Prepare rising-flame contact.

```asm
; Source    M   X   Instruction       Interpretation
87:8817   8   8   JSL $848EEA       ; Advance the animation before reading the marker.
87:881B   8   8   JSL $8491BE       ; Update terrain.
87:881F   8   8   JSR $8881         ; Check the side bits.
87:8822   8   8   BEQ $87:8828      ; Clear allows the temporary descriptor.
87:8824   8   8   JML $8283A3       ; Release on either side flag.
```

### 87:8828

Apply the marker-dependent descriptor and enter the burn phase.

```asm
; Source    M   X   Instruction       Interpretation
87:8828   8   8   LDA $0F
87:882A   8   8   REP #$20
87:882C  16   8   AND #$000F        ; Keep the low four bits of the animation marker.
87:882F  16   8   CLC
87:8830  16   8   ADC #$C38D        ; Add the nibble as a byte offset, without scaling it.
87:8833  16   8   STA $20           ; Write the temporary descriptor offset.
87:8835  16   8   SEP #$20
87:8837   8   8   JSL $849B03       ; Perform contact using that descriptor.
87:883B   8   8   REP #$20
87:883D  16   8   LDA #$C383
87:8840  16   8   STA $20           ; Restore the default descriptor $C383.
87:8842  16   8   SEP #$20
87:8844   8   8   LDA $0F
87:8846   8   8   BPL $87:8856      ; A nonnegative marker keeps the rising phase.
87:8848   8   8   LDA #$0A
87:884A   8   8   STA $01           ; Set phase $0A.
87:884C   8   8   LDA #$00
87:884E   8   8   JSL $848F07       ; Select the burn script.
87:8852   8   8   LDA #$B4
87:8854   8   8   STA $37           ; Start 180 updates. The first decrement occurs in the next phase.
87:8856   8   8   JML $8280B4       ; Exit with type $21 still active.
```

### 87:885A

End the active oil on a side hit or timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:885A   8   8   JSL $848EEA       ; Advance the burn script.
87:885E   8   8   JSL $8491BE       ; Update terrain.
87:8862   8   8   JSR $8881         ; Read the side flags.
87:8865   8   8   BNE $87:886B      ; A side hit bypasses the decrement and terminates immediately.
87:8867   8   8   DEC $37           ; Spend one burn update.
87:8869   8   8   BNE $87:886F      ; Only positive remaining time permits contact.
87:886B   8   8   JML $8283A3       ; Release the slot before contact on the zero update.
```

### 87:886F

Check contact even on updates that omit the common display tail.

```asm
; Source    M   X   Instruction       Interpretation
87:886F   8   8   JSL $849B03       ; Contact runs before the countdown parity test.
87:8873   8   8   LDA $37
87:8875   8   8   CMP #$1E
87:8877   8   8   BCS $87:887D      ; Remaining times of at least 30 use the common tail.
87:8879   8   8   LSR A
87:887A   8   8   BCS $87:887D      ; Below 30, odd counts also use that tail.
87:887C   8   8   RTL               ; Even remaining times below 30 return directly without clearing the slot.
```

### 87:887D

Use the shared presentation tail.

```asm
; Source    M   X   Instruction       Interpretation
87:887D   8   8   JML $8280B4       ; This path does not explicitly release the slot.
```

### 87:8881

Return side flags in A and Z.

```asm
; Source    M   X   Instruction       Interpretation
87:8881   8   8   LDA $2B
87:8883   8   8   AND #$03          ; The four grounded phases use bits 0 and 1. Ground bit 2 does not trigger this release.
87:8885   8   8   RTS
```

### 87:8886

Adjust player X before side removal and the ignition test.

```asm
; Source    M   X   Instruction       Interpretation
87:8886   8   8   REP #$10
87:8888   8  16   LDX #$0BA8        ; Use the player record at $0BA8 as the other overlap operand.
87:888B   8  16   JSL $849C0E       ; Call the same carry-returning helper used for fire.
87:888F   8  16   BCC $87:88B2      ; No overlap skips all movement.
87:8891   8  16   REP #$20
87:8893  16  16   LDX #$0000        ; Default rounding correction to zero.
87:8896  16  16   LDA $0BCA
87:8899  16  16   CMP $0BAD         ; Compare previous X with current X as unsigned words.
87:889C  16  16   BCS $87:88A1      ; If the player moved right, use correction one. Otherwise keep zero.
87:889E  16  16   LDX #$0001
87:88A1  16  16   STX $0000         ; Save the correction word in absolute scratch.
87:88A4  16  16   CLC
87:88A5  16  16   ADC $0BAD         ; Sum integer positions modulo 65536.
87:88A8  16  16   LSR A             ; Divide by two and preserve parity in carry.
87:88A9  16  16   BCC $87:88AF      ; Even sums need no correction.
87:88AB  16  16   CLC
87:88AC  16  16   ADC $0000         ; For odd sums round toward the current position in the nonwrapping case.
87:88AF  16  16   STA $0BAD         ; Replace only integer player X.
87:88B2  16  16   SEP #$30          ; Both branches restore byte A and indices.
87:88B4   8   8   RTS
```

### 82:83A3

Free the oil slot without clearing every byte.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Word zero clears occupancy and phase, making the stale type invisible to both scanners.
82:83A7  16   8   STZ $02           ; Clear offsets two and three.
82:83A9  16   8   STZ $0E           ; Clear offsets $0E and $0F.
82:83AB  16   8   STZ $2C           ; Clear offsets $2C and $2D. The fractional positions and type byte are untouched here.
82:83AD  16   8   SEP #$20          ; Restore byte A for the caller.
82:83AF   8   8   RTL
```

## Sources

- `docs/bosses/review/X1-FlameMammoth.md`
- `MegaEDXCore/Research/mmx1-flame-mammoth.json`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp.Bosses.X1/Mammoth.cs`
- `XSharp.Bosses.X1/MammothShot.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/X1FlameMammothControlTests.cs`

## Open questions

- The ROM cap and ignition loops do not filter by owner, whereas MammothShot.OilSlots and AfterMotion enumerate Shots(parent). No scene with multiple live owners was demonstrated. The single-owner case does not establish equivalence under mixed ownership.
- FlameMammothShotControl takes spawn facing directly, while ROM merges a bank $7F flag before testing bit 6. The value of that bit in every live room load was not captured.
- Data reads assume DBR $86 from the startup setup at $80:801B. The bank lifetime, animation flag timing, interleaving with other RNG consumers and exact slot scheduling have not been replayed. All arithmetic checks were offline and did not execute the engine.
