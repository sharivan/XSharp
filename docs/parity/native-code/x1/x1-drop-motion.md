# X1 — Extra life from drop selection to collection

X1 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Selector result 5 requests a 48-byte slot of kind 4. Its controller separates initialization, launch, ascent, descent, support and retirement. Launch starts at +$02F5 in upward-positive 8.8 units. Each airborne step subtracts $37 before subtracting velocity from Y. A negative result ends ascent after the move. Landing consumes a previous support bit and takes one more step before the supported countdown begins. Contact consumes the object even at nine lives. XSharp routes Life through DropLifeUp before the other X1 drops reserve native slots and enable UseX1RecoveryMotion. Compare that path against the life-specific offsets, timing and slot state below. The bank-$86 interpretation of absolute ROM reads assumes the DBR established at $80:801B..801E. The controller uses byte registers outside explicit width changes. The placed path is independent of the weighted drop. test_x1_extra_life replays all six kind-zero selector-four placements with their $80 parameter on the original foreground. The first dispatch reaching $81:E44C is visit 11 in stage $02 and 9 in $04. The three stage $05 entries take 11, 6 and 6 visits in event order. The final one in stage $0B takes 6. With a player admitted on the following visit, lives rise from eight to nine and phase four frees the item one visit later. The receiver at $86:D8B3 (file $0358B3) overlaps a standing player from −11 to +13 in X and −24 to +22 in Y, inclusive, measured player minus item. The downward terrain probe consumes four separate bytes at $86:D8B8..D8BB. The tests do not credit offsets four or nine. The comparator control in test_x1_contact_comparator matches all 249 bytes at X1 $84:9C0E and X2 $08:D865. X3 $04:CC5C adds a vertical sign inversion under bit seven of each object’s +$11. Both horizontal and vertical offsets are signed and extent sums wrap as bytes. The preserved carry indicates overlap after the final inclusive subtraction. X misses skip the Y offsets. Synthetic WRAM boxes verify both facing bits, touching edges, wrapped extents, early null rejection and register restoration across all three titles.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Life slot at direct page | +$00 | 1 | Occupancy byte. The allocator tests this byte and the primary phase as a single word, then the producer increments the low byte. | `82:82BE`, `84:A3FD`, `82:839A` |
| Life slot at direct page | +$01 | 1 | Even primary phase. Zero initializes, 2 updates, 4 releases the record on its next dispatch. | `81:E32A`, `81:E338`, `81:E378`, `81:E462`, `81:E4A8`, `82:839A` |
| Life slot at direct page | +$02 | 1 | Even movement offset. Zero launches then rises, 2 falls, 4 checks support. | `81:E37B`, `81:E3B8`, `81:E3E9`, `81:E445`, `82:839C` |
| Life slot at direct page | +$03 | 1 | Launch latch. A zero value performs speed setup and becomes one. It is cleared with the movement word at cleanup. | `81:E386`, `81:E38A`, `82:839C` |
| Life slot at direct page | +$04 | 3 | Little-endian X with eight fractional bits. The drop copies only the 16-bit integer at +$05. Integration updates all three bytes. | `84:A409`, `80:D346`, `82:8211`, `82:821E` |
| Life slot at direct page | +$07 | 3 | Little-endian Y with eight fractional bits. The drop copies only the 16-bit integer at +$08. Motion subtracts signed vertical speed. | `84:A40E`, `80:D34A`, `82:8227`, `82:823A` |
| Life slot at direct page | +$0A | 1 | Object kind 4. Doubling this value locates the program-bank dispatch word at $80:F33E. | `84:A402`, `80:D354` |
| Life slot at direct page | +$0B | 1 | Bit 7 suppresses upward launch and supported expiry, and selects linked cleanup outside the active window. Its source depends on slot initialization elsewhere. | `81:E36D`, `81:E395`, `81:E450` |
| Life slot at direct page | +$0E | 1 | Display state. Bit 7 is cleared on normal item dispatch, before the current update can request display. | `80:D352`, `82:839E` |
| Life slot at direct page | +$11 | 1 | Item attributes initialized from player bits $30 plus $02. The overlap helper uses bit 6 of the saved byte to mirror the X offset. | `81:E34B`, `84:9C3F`, `84:9C8E` |
| Life slot at direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel per step. Cleared at launch, then integrated by addition. | `81:E38E`, `82:8191`, `82:820F` |
| Life slot at direct page | +$1C | 2 | Signed upward speed in 1/256 pixel per step. Initial value $02F5 or zero. Stored descent speed clamps to $FB00 after movement. | `81:E393`, `81:E399`, `82:8183`, `82:8225`, `81:E405`, `81:E447` |
| Life slot at direct page | +$1E | 1 | Unsigned downward acceleration of 55 subpixels per step squared, subtracted before moving. | `81:E39F`, `82:8178` |
| Life slot at direct page | +$1F | 1 | Unsigned horizontal deceleration, initially zero. | `81:E3A1`, `82:8186` |
| Life slot at direct page | +$20 | 2 | Descriptor word relative to the data bank. The life initializer loads $D8B3. A null pointer rejects contact. | `81:E354`, `84:9C0F`, `84:9C47` |
| Life slot at direct page | +$22 | 4 | Previous integer X and Y words captured on ordinary dispatch before the movement phase. | `80:D348`, `80:D34C` |
| Life slot at direct page | +$26 | 1 | Supported lifetime in eligible updates. Seed $FF, reload $F0 on a landing with bit 7 set, hold in flight and expire at zero. | `81:E342`, `81:E3EB`, `81:E3F1`, `81:E409`, `81:E454`, `81:E45C` |
| Life slot at direct page | +$27 | 1 | Blink counter. Cleared on landing, decremented when remaining time starts below 60. Odd parity suppresses display but allows collection. | `81:E3F3`, `81:E45A`, `81:E465` |
| Life slot at direct page | +$28 | 1 | A nonzero value bypasses terrain refresh and supported countdown. Initialization clears it. | `81:E33E`, `81:E0F9`, `81:E44C` |
| Life slot at direct page | +$2B | 1 | Terrain contact flags. Bit 3 terminates ascent. Bit 2 records support and is sampled before movement in fall and after the probe in the supported phase. | `81:E3A4`, `81:E3DF`, `81:E43D` |
| Life slot at direct page | +$2F | 1 | Nonzero during initial flight, cleared on landing. The floor path at $84:924F uses this value to override its probe setting. | `81:E34D`, `81:E3E5` |
| Life contact descriptor $86:D8B3 | +$00 | 4 | Signed X and Y center adjustments (+1, -2) followed by unsigned half-width 6 and half-height 9 in pixels. X can be mirrored by the item attribute byte. | `84:9C80`, `84:9CCE`, `84:9C4E`, `84:9C59` |
| WRAM | $0BCF | 1 | Low seven bits gate player collection in all three motion paths. | `81:E3C3`, `81:E41D`, `81:E46F` |
| WRAM | $1F80 | 1 | Unsigned lives. Below nine increment once, at nine leave unchanged, above nine replace with nine. | `81:E491`, `81:E498`, `81:E4A3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Choice 5 in the eight-word result table at $84:A397. The doubled masked choice indexes program bank $84. |
| `84:A3BA` | `F7 A3` | `84` | `84:A3F7` | `84:A3B9` | Near jump to the slot request for a life. |
| `84:A3F8` | `B9 82 82` | encoded | `82:82B9` | `84:A3F7` | Long call to the common 16-slot search. Z reports success, X16 gives the slot. |
| `80:F33E` | `74 F3` | `80` | `80:F374` | `80:D358` | Kind 4 at table base $80:F336 plus 4 times two, in program bank $80. |
| `80:F375` | `2A E3 81` | encoded | `81:E32A` | `80:F374` | Long call into the extra-life primary dispatcher. |
| `81:E330` | `36 E3` | `81` | `81:E336` | `81:E32C` | Phase 0 in the three-word primary table. |
| `81:E332` | `67 E3` | `81` | `81:E367` | `81:E32C` | Phase 2 enters movement after a bounds check. |
| `81:E334` | `8A E4` | `81` | `81:E48A` | `81:E32C` | Phase 4 releases the slot. |
| `81:E352` | `B3 D8` | `86` | `86:D8B3` | `81:E351` | Immediate word copied to +$20. The collision routine reloads it into X at $84:9C47 for absolute indexed reads with DBR assumed $86. |
| `81:E380` | `86 E3` | `81` | `81:E386` | `81:E37D` | Motion offset 0 initializes launch or runs ascent. |
| `81:E382` | `DF E3` | `81` | `81:E3DF` | `81:E37D` | Motion offset 2 handles descent and landing. |
| `81:E384` | `39 E4` | `81` | `81:E439` | `81:E37D` | Motion offset 4 checks support and countdown. |
| `81:E3AB` | `74 81 82` | encoded | `82:8174` | `81:E3AA` | Rise uses the shared signed velocity integrator. |
| `81:E3F6` | `74 81 82` | encoded | `82:8174` | `81:E3F5` | Fall calls the same integrator before clamping stored speed. |
| `81:E43A` | `F9 E0 81` | encoded | `81:E0F9` | `81:E439` | Supported motion checks terrain without gravity. |
| `81:E47C` | `0E 9C 84` | encoded | `84:9C0E` | `81:E47B` | Supported contact uses the two-box carry result also used during ascent and fall. |
| `81:E48B` | `98 83 82` | encoded | `82:8398` | `81:E48A` | Release of the occupied record after collection, expiry or ordinary offscreen retirement. |
| `81:82FE` | `52 A5` | `86` | `86:A552` | `81:82FD` | Standing receiver for the pickup controls. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D8B3` | `0358B3` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 55475. Life center offsets (+1, −2), half width 6 and half height 9. The Y byte also supplies the low byte at $84:9CCE. |
| `86:A552` | `032552` | `84:9C66`, `84:9C52`, `84:9C5D` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 42322. Standing player center offsets (0, −1) and half extents (6, 14), loaded by idle code at $81:82FD. |
| `86:D8B8` | `0358B8` | `84:9266`, `84:925D`, `84:928A`, `84:9261` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `86:0005`, first byte index 55475. Additional four bytes at +5..+8 used by the downward terrain tests. These operands have Y16 and M8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:A37F

Select a weighted outcome. M8/X8 is consistent with the indexed byte row and the caller at $87:D620.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A             ; Three shifts multiply the row argument by eight with byte wrap.
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; Start one byte before the selected row, wrapping in eight bits.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; Advance RNG once, before a possible allocation. The helper restores P.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract an unsigned byte at DBR:$BB9F+X. Row 1 starts at $86:BBA7.
84:A38D   8   8   BCS $84:A388      ; Carry set means this bucket was exhausted. Advance X and try the next.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Keep the low three bits, then double for eight possible word entries.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Result 5 uses offset $0A. In row 1 only draws $FE and $FF reach that bucket.
```

### 84:A3B9

Resolve the extra-life outcome.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; Tail jump to the life allocator with byte index registers.
```

### 84:A3F7

Request the first free item slot.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; The search at $82:82B9 scans $1628 to below $1928 in $30-byte steps. Both exits restore M8 but leave X16.
```

### 84:A3FB

Publish a slot after a successful search. The allocator returns X16.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; Z clear skips all allocation writes and goes to the width reset at $84:A420.
84:A3FD   8  16   INC $0000,X       ; The allocator found a zero first word. Increment the low byte to mark this slot active in phase 0.
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Kind 4 selects the life entry. This path does not initialize +$0B.
84:A405   8  16   REP #$20          ; Widen only A to copy each integer coordinate.
84:A407  16  16   LDA $05
84:A409  16  16   STA $0005,X       ; Copy the source integer X. Fraction +$04 is outside this store.
84:A40C  16  16   LDA $08
84:A40E  16  16   STA $0008,X       ; Copy integer Y, leaving the fraction at +$07 unchanged.
84:A411  16  16   SEP #$20          ; Restore byte A. The subsequent comparison and conditional write at $84:A413..A41D are outside the motion analysis.
```

### 84:A420

Finish either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
84:A420   8  16   SEP #$10          ; Restore byte indexes before returning to the original drop caller.
84:A422   8   8   RTL
```

### 80:D344

Normal item pass at $80:D2FA sets M8/X8 before $80:D300 calls this dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Snapshot integer X for the subsequent terrain comparison.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Snapshot integer Y before any update moves the slot.
80:D34E  16   8   SEP #$20          ; Restore byte A. Index registers are still eight bits.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear the previous high display bit before this tick decides whether to submit the item.
80:D354   8   8   LDA $0A           ; Load the slot kind. Kind 4 becomes byte offset 8.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Dispatch via a program-bank word in $80:F336. No bounds check in this fragment.
```

### 80:F374

Bridge the kind-4 entry from bank $80 to bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F374   8   8   JSL $81E32A       ; Enter the life controller with this record as direct page.
80:F378   8   8   RTS
```

### 81:E32A

Dispatch a life by its primary phase with X8.

```asm
; Source    M   X   Instruction       Interpretation
81:E32A   8   8   LDX $01           ; Read the phase as a byte offset. Reviewed values are 0, 2 and 4.
81:E32C   8   8   JSR ($E330,X)     ; Call initialization, update or cleanup within bank $81.
81:E32F   8   8   RTL               ; Return to the kind handler. RTL is width independent even on the linked offscreen exit that leaves X16.
```

### 81:E336

Initialize the life. This update does not integrate motion.

```asm
; Source    M   X   Instruction       Interpretation
81:E336   8   8   LDA #$02
81:E338   8   8   STA $01           ; Schedule phase 2 for the next dispatch.
81:E33A   8   8   STZ $12           ; Clear the display-list selector.
81:E33C   8   8   STZ $18           ; Clear the auxiliary byte at +$18.
81:E33E   8   8   STZ $28           ; Enable terrain probing and the ordinary lifetime path.
81:E340   8   8   LDA #$FF
81:E342   8   8   STA $26           ; Seed the timer with $FF so the initial landing loads $F0.
81:E344   8   8   LDA $0BB9
81:E347   8   8   AND #$30
81:E349   8   8   ORA #$02
81:E34B   8   8   STA $11           ; Use player attribute bits $30 with bit 1 set.
81:E34D   8   8   STA $2F           ; The same nonzero byte selects the initial floor probe setting.
81:E34F   8   8   REP #$20
81:E351  16   8   LDA #$D8B3        ; Load the bank-relative descriptor address for contact and terrain.
81:E354  16   8   STA $20           ; Store the word at +$20. A is 16 bits for this store.
81:E356  16   8   SEP #$20
81:E358   8   8   JSL $8280B4       ; Run the display-window helper before choosing the initial sequence.
81:E35C   8   8   LDA #$11
81:E35E   8   8   STA $16           ; Set selector $11.
81:E360   8   8   LDA #$00
81:E362   8   8   JSL $848F07       ; Initialize sequence 0 for that selector.
81:E366   8   8   RTS
```

### 81:E367

Check the active window before consulting the movement phase.

```asm
; Source    M   X   Instruction       Interpretation
81:E367   8   8   JSL $82806E       ; Carry clear requires signed camera-relative X in [-64,320) and Y in [-64,288) for ordinary coordinate differences.
81:E36B   8   8   BCC $81:E37B      ; Inside the window, dispatch movement.
81:E36D   8   8   LDA $0B
81:E36F   8   8   BPL $81:E376      ; Outside the window, a clear high bit takes the deferred removal path.
81:E371   8   8   JSL $828387       ; For bit 7 set, clear a nonzero linked WRAM marker via +$0C and release the slot immediately. The helper leaves X16.
```

### 81:E375

Return from the linked release path with X16.

```asm
; Source    M   X   Instruction       Interpretation
81:E375   8  16   RTS               ; No further movement or player test on this exit.
```

### 81:E376

Defer ordinary offscreen release.

```asm
; Source    M   X   Instruction       Interpretation
81:E376   8   8   LDA #$04
81:E378   8   8   STA $01           ; Set primary phase 4 and end the current update.
81:E37A   8   8   RTS
```

### 81:E37B

Select the in-window movement handler.

```asm
; Source    M   X   Instruction       Interpretation
81:E37B   8   8   LDX $02           ; Use the motion byte directly as an even offset.
81:E37D   8   8   JMP ($E380,X)     ; The three entries cover launch and rise, fall, then supported motion.
```

### 81:E386

Initialize velocity once on the phase-0 path.

```asm
; Source    M   X   Instruction       Interpretation
81:E386   8   8   LDX $03
81:E388   8   8   BNE $81:E3A4      ; A nonzero latch enters the ascent update instead.
81:E38A   8   8   INC $03           ; Set the latch before changing widths.
81:E38C   8   8   REP #$20
81:E38E  16   8   STZ $1A           ; Clear both horizontal velocity bytes.
81:E390  16   8   LDA #$02F5
81:E393  16   8   STA $1C           ; Launch at +757 subpixels per step in the native upward-positive convention.
81:E395  16   8   LDY $0B           ; Y remains eight bits while A is wide. Read only the flag byte.
81:E397  16   8   BPL $81:E39B      ; Bit 7 clear preserves the upward launch.
81:E399  16   8   STZ $1C           ; Bit 7 set suppresses the launch by zeroing vertical speed.
81:E39B  16   8   SEP #$20
81:E39D   8   8   LDA #$37
81:E39F   8   8   STA $1E           ; Subtract 55 subpixels per step from vertical speed on each integration.
81:E3A1   8   8   STZ $1F           ; Disable horizontal acceleration. Return before any integration or contact check.
81:E3A3   8   8   RTS
```

### 81:E3A4

Apply ascent and handle its two possible exits.

```asm
; Source    M   X   Instruction       Interpretation
81:E3A4   8   8   LDA $2B
81:E3A6   8   8   BIT #$08
81:E3A8   8   8   BNE $81:E3B6      ; A prior ceiling flag skips this movement and joins the speed reset.
81:E3AA   8   8   JSL $828174       ; Integrate acceleration and position in that order.
81:E3AE   8   8   JSL $8280B4       ; Run the display-window helper even on an integrated apex tick.
81:E3B2   8   8   LDA $1D
81:E3B4   8   8   BPL $81:E3BF      ; Nonnegative speed still allows probing and collection. With an uninterrupted normal launch, step 13 leaves +42 and step 14 gives -13.
81:E3B6   8   8   LDA #$02
81:E3B8   8   8   STA $02           ; Schedule fall. The negative step has already moved the object downward by its small remainder.
81:E3BA   8   8   STZ $1C           ; Clear the low speed byte.
81:E3BC   8   8   STZ $1D           ; Clear the high speed byte and exit before terrain, player overlap and animation advancement.
81:E3BE   8   8   RTS
```

### 81:E3BF

Probe the terrain and then test the player during ascent.

```asm
; Source    M   X   Instruction       Interpretation
81:E3BF   8   8   JSL $81E0F9       ; Refresh contact for a later movement decision unless +$28 blocks the probe.
81:E3C3   8   8   LDA $0BCF
81:E3C6   8   8   AND #$7F
81:E3C8   8   8   BEQ $81:E3DA      ; A zero low-seven-bit player health value suppresses collection.
81:E3CA   8   8   REP #$10
81:E3CC   8  16   LDX #$0BA8        ; Pass the player slot address as a 16-bit index.
81:E3CF   8  16   JSL $849C0E       ; Compare the current item and player boxes.
81:E3D3   8  16   SEP #$10
81:E3D5   8   8   BCC $81:E3DA      ; No overlap continues the animation.
81:E3D7   8   8   JMP $E48F         ; Carry set transfers directly to the shared award path.
```

### 81:E3DA

Finish an uncollected ascent tick.

```asm
; Source    M   X   Instruction       Interpretation
81:E3DA   8   8   JSL $848EEA       ; Advance the sequence after the player test.
81:E3DE   8   8   RTS
```

### 81:E3DF

Consume the previous support bit before falling. A landing still takes this final integrated step.

```asm
; Source    M   X   Instruction       Interpretation
81:E3DF   8   8   LDA $2B
81:E3E1   8   8   BIT #$04
81:E3E3   8   8   BEQ $81:E3F5      ; Without prior floor contact, skip timer and phase setup.
81:E3E5   8   8   STZ $2F           ; Clear the floor probe override before this final terrain pass.
81:E3E7   8   8   LDA #$04
81:E3E9   8   8   STA $02           ; Select supported phase 4 for the next movement dispatch.
81:E3EB   8   8   LDA $26
81:E3ED   8   8   BPL $81:E3F3      ; A clear high bit preserves the old timer on landing. The branch tests its sign.
81:E3EF   8   8   LDA #$F0
81:E3F1   8   8   STA $26           ; Any high-bit timer, including $FF on a first landing, resets to 240.
81:E3F3   8   8   STZ $27           ; Restart the blink phase on every transition to support.
81:E3F5   8   8   JSL $828174       ; Integrate position first, including on the landing transition.
81:E3F9   8   8   REP #$20
81:E3FB  16   8   LDA $1C
81:E3FD  16   8   CMP #$FB00
81:E400  16   8   BPL $81:E407      ; Test N after comparing with -$0500. In normal descent, retain a speed at or above that bound.
81:E402  16   8   LDA #$FB00
81:E405  16   8   STA $1C           ; Limit stored downward speed to five pixels per step after displacement. The next step again applies gravity before moving.
81:E407  16   8   SEP #$20
81:E409   8   8   LDA $26
81:E40B   8   8   CMP #$3C
81:E40D   8   8   BCS $81:E415      ; A remaining count of at least 60 always reaches the display helper.
81:E40F   8   8   LDA $0B9C
81:E412   8   8   LSR A
81:E413   8   8   BCC $81:E419      ; Below 60, an even $0B9C suppresses only the display call.
81:E415   8   8   JSL $8280B4       ; Apply the display-window check.
81:E419   8   8   JSL $81E0F9       ; Probe terrain after the speed clamp. The fall path has no timer decrement.
81:E41D   8   8   LDA $0BCF
81:E420   8   8   AND #$7F
81:E422   8   8   BEQ $81:E434      ; Skip player overlap at zero low-seven-bit health.
81:E424   8   8   REP #$10
81:E426   8  16   LDX #$0BA8        ; Use the player slot as the other box.
81:E429   8  16   JSL $849C0E       ; Return overlap in carry.
81:E42D   8  16   SEP #$10
81:E42F   8   8   BCC $81:E434      ; A miss continues animation.
81:E431   8   8   JMP $E48F         ; A hit uses the common award routine.
```

### 81:E434

Finish an uncollected fall tick.

```asm
; Source    M   X   Instruction       Interpretation
81:E434   8   8   JSL $848EEA       ; Advance the sequence independently of the display decision.
81:E438   8   8   RTS
```

### 81:E439

Recheck support before any time or contact accounting.

```asm
; Source    M   X   Instruction       Interpretation
81:E439   8   8   JSL $81E0F9       ; Probe without calling the velocity integrator.
81:E43D   8   8   LDA $2B
81:E43F   8   8   BIT #$04
81:E441   8   8   BNE $81:E44C      ; Continue to the timer only if the floor flag is set.
81:E443   8   8   LDA #$02
81:E445   8   8   STA $02           ; Lost support schedules fall for the next update.
81:E447   8   8   STZ $1C           ; Reset vertical speed low byte.
81:E449   8   8   STZ $1D           ; Clear the high byte and return with the timer unchanged. This tick skips the player test.
81:E44B   8   8   RTS
```

### 81:E44C

Count only eligible supported updates.

```asm
; Source    M   X   Instruction       Interpretation
81:E44C   8   8   LDA $28
81:E44E   8   8   BNE $81:E46B      ; Nonzero +$28 bypasses both decrements and goes to display.
81:E450   8   8   LDA $0B
81:E452   8   8   BMI $81:E46B      ; Flag bit 7 also bypasses both decrements.
81:E454   8   8   LDA $26
81:E456   8   8   CMP #$3C
81:E458   8   8   BCS $81:E45C      ; Compare the pre-decrement count against 60.
81:E45A   8   8   DEC $27           ; Below 60 decrement the independent blink byte. From zero the first odd value occurs on 59 to 58.
81:E45C   8   8   DEC $26           ; Consume one supported tick.
81:E45E   8   8   BNE $81:E465      ; Nonzero remaining time still allows collection.
81:E460   8   8   LDA #$04
81:E462   8   8   STA $01           ; On expiry schedule cleanup immediately, before any overlap or animation call.
81:E464   8   8   RTS
```

### 81:E465

Blink without disabling collection.

```asm
; Source    M   X   Instruction       Interpretation
81:E465   8   8   LDA $27
81:E467   8   8   BIT #$01
81:E469   8   8   BNE $81:E46F      ; An odd blink byte suppresses display only.
81:E46B   8   8   JSL $8280B4       ; Submit through the display-window helper.
81:E46F   8   8   LDA $0BCF
81:E472   8   8   AND #$7F
81:E474   8   8   BEQ $81:E485      ; Zero low-seven-bit health skips player contact.
81:E476   8   8   REP #$10
81:E478   8  16   LDX #$0BA8        ; Load the 16-bit player address.
81:E47B   8  16   JSL $849C0E       ; Test overlap even when this tick skipped display.
81:E47F   8  16   SEP #$10
81:E481   8   8   BCC $81:E485      ; A miss advances animation.
81:E483   8   8   BRA $81:E48F      ; A hit joins the same award code as either flight phase.
```

### 81:E485

Finish an uncollected supported tick.

```asm
; Source    M   X   Instruction       Interpretation
81:E485   8   8   JSL $848EEA       ; Advance animation after the overlap decision.
81:E489   8   8   RTS
```

### 81:E48A

Run cleanup on primary phase 4.

```asm
; Source    M   X   Instruction       Interpretation
81:E48A   8   8   JSL $828398       ; Clear the active and phase words and the display word through the common release routine.
81:E48E   8   8   RTS
```

### 81:E48F

Handle counts at or above the life cap.

```asm
; Source    M   X   Instruction       Interpretation
81:E48F   8   8   LDA #$09
81:E491   8   8   CMP $1F80         ; Compare 9 against the unsigned life count, in that operand order.
81:E494   8   8   BEQ $81:E4A6      ; At exactly 9, consume the pickup without another award.
81:E496   8   8   BCS $81:E49D      ; If 9 is greater than the count, branch to increment.
81:E498   8   8   STA $1F80         ; Repair a count above 9 by storing 9.
81:E49B   8   8   BRA $81:E4A6      ; Over-cap and at-cap paths both skip the award call.
```

### 81:E49D

Award one life when below the cap, then retire in every case.

```asm
; Source    M   X   Instruction       Interpretation
81:E49D   8   8   LDA #$28
81:E49F   8   8   JSL $8088CD       ; Issue event $28 only on the incrementing path.
81:E4A3   8   8   INC $1F80         ; Increase the life count by one.
81:E4A6   8   8   LDA #$04
81:E4A8   8   8   STA $01           ; All three outcomes select primary phase 4. Slot release waits for the cleanup dispatch.
81:E4AA   8   8   RTS
```

### 81:E0F9

Shared item wrapper around the terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
81:E0F9   8   8   LDA $28
81:E0FB   8   8   BNE $81:E109      ; Return without refreshing contacts while +$28 is nonzero.
81:E0FD   8   8   LDA $30           ; Read the byte at D+$30, the next record boundary in this pool.
81:E0FF   8   8   PHA
81:E100   8   8   STZ $30           ; Mask that byte for the duration of terrain evaluation.
81:E102   8   8   JSL $8491BE       ; Run terrain collision with this item as direct page.
81:E106   8   8   PLA
81:E107   8   8   STA $30           ; Restore the neighboring byte from the stack.
81:E109   8   8   RTL
```

### 82:8174

Shared integration entry reached from life ascent and fall with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP               ; Save caller widths and flags.
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF        ; Use only unsigned acceleration +$1E.
82:817D  16   8   SBC $1C           ; Form acceleration minus the old vertical velocity.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Complement and increment give old velocity minus acceleration, modulo 65536.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Use the horizontal acceleration byte.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store horizontal velocity minus acceleration.
82:8193  16   8   BRA $82:820B      ; Apply the new velocities to the fixed-point coordinates.
```

### 82:820B

Integrate two 24-bit positions. The branch into this block leaves M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry for the horizontal addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add velocity to the fraction and low pixel byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use zero extension for nonnegative horizontal speed and $FF for negative speed.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate carry and sign into the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract vertical velocity. Positive native values move upward.
82:8227  16   8   STA $07           ; Commit the fraction and low Y byte before handling the borrow.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Prepare a zero high extension in scratch memory.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative velocity requires a high extension of $FF.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Commit high Y after subtracting the extension and any borrow.
82:823C   8   8   PLP               ; Restore the caller status saved by the integration entry.
```

### 82:823D

Return to a life caller after restoring M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The caller reads the updated slot after the saved flags are restored.
```

### 82:8398

Release the ordinary life slot with M8/X8 on entry.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear occupancy and primary phase together.
82:839C  16   8   STZ $02           ; Clear the movement phase and launch latch.
82:839E  16   8   STZ $0E           ; Clear the display word. The remaining fields survive this cleanup. The linked exit reaches these stores with X16, which does not affect their widths.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:82B9

Search the item pool before publishing the new kind.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30          ; Force both register groups to 16 bits.
82:82BB  16  16   LDX #$1628        ; First record address.
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B      ; The first two bytes must both be zero for this record to qualify.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance by one 48-byte slot.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Try records strictly below $1928. The pool has 16 candidate slots.
82:82CE  16  16   SEP #$20
82:82D0   8  16   LDA #$01          ; Return nonzero A8 with Z clear on exhaustion, keeping X16.
82:82D2   8  16   RTL
```

### 82:833B

Success exit of the search.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z together. X remains wide and holds the slot address.
82:833D   8  16   RTL
```

### 84:9C0E

Reject an absent item descriptor. The life callers pass M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Fetch the item record pointer from its direct page.
84:9C11   8  16   BNE $84:9C16      ; Only a nonzero pointer allows the second descriptor check.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Signal no contact.
84:9C15   8  16   RTL
```

### 84:9C16

Reject an absent player descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Fetch the pointer from the player slot selected by X.
84:9C19   8  16   BNE $84:9C1E      ; Both pointers must be present.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A missing player box also clears carry.
84:9C1D   8  16   RTL
```

### 84:9C1E

Resolve the two box pointers and accumulate their half-extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save player integer X in absolute scratch.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save player integer Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save item integer X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save item integer Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save player attributes for offset mirroring.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save item attributes.
84:9C44   8  16   LDY $0020,X       ; Y points at the player descriptor in the current data bank.
84:9C47   8  16   LDX $20           ; X points at the life descriptor, normally $D8B3.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Set direct page to scratch base zero after preserving the current slot.
84:9C4E   8  16   LDA $0002,X       ; Read item horizontal half-extent 6.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the player horizontal half-extent in A8.
84:9C55   8  16   STA $00           ; Store the summed half-width and zero the high byte.
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X       ; Read item vertical half-extent 9.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the player vertical half-extent.
84:9C60   8  16   STA $02           ; Store the summed half-height and zero the high byte.
84:9C62   8  16   STZ $03
```

### 84:9C64

Measure integer X separation with signed, mirrored offsets. Test against the summed half-width.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21          ; Select A16 and clear carry for the position sum.
84:9C66  16  16   LDA $0000,Y       ; Read the player X adjustment in the low byte.
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend negative adjustments.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; When bit 6 of the saved player attributes is set, negate the signed offset.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Save the resulting horizontal adjustment.
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X       ; Read the life X adjustment, +1 before mirroring.
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend the item adjustment as well.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96      ; Mirror when bit 6 of item attributes is set.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Add the adjusted offset to item X.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract player X and the adjusted player offset.
84:9C9E  16  16   BPL $84:9CA6      ; Convert negative separation to its magnitude and remember the side.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Save the absolute X distance.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Carry remains set when distance equals the summed half-width.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04           ; Save one plus the remaining overlap.
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Select the signed response using the saved side. Carry survives these operations.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Save horizontal response.
84:9CBA  16  16   BCC $84:9D01      ; A separation greater than the summed half-width skips Y and returns clear carry.
```

### 84:9CBC

Apply the inclusive Y comparison and preserve its carry through register restoration.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y       ; Load player vertical offset.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend the offset.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save player Y adjustment.
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X       ; The life descriptor supplies $FE, meaning negative two pixels.
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Extend the sign of the item adjustment.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Apply the signed item offset to integer Y.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Subtract player Y and its offset.
84:9CE5  16  16   BPL $84:9CED      ; For negative separation, save the side and negate the difference.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Save absolute Y distance.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Carry set means the distance fits the summed half-height including equality.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Store one plus the overlap without changing carry.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Apply the saved sign to the response.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Save the vertical response.
84:9D01  16  16   SEP #$20          ; Return to A8. This is also the early X miss target.
84:9D03   8  16   PLD               ; Restore the original direct page, then the two 16-bit indexes.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Carry reaches the life controller unchanged.
```

### 81:82F6

Idle player descriptor used by the bounded pickup comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:82F6   8   8   REP #$20          ; Widen A for the two-word idle prefix.
81:82F8  16   8   LDA #$0178
81:82FB  16   8   STA $5C
81:82FD  16   8   LDA #$A552        ; Select the normal receiver at $86:A552.
81:8300  16   8   STA $20           ; Write the player +$20 word. The fixture returns control to the item pass here.
```

### 84:925B

Downward terrain row after the shared $84:91BE check. D=0 and X is the life slot.

```asm
; Source    M   X   Instruction       Interpretation
84:925B   8  16   LDY $20,X         ; Index by the same +$20 pointer used in the overlap test.
84:925D   8  16   LDA $0006,Y       ; Vertical terrain offset −2.
84:9260   8  16   CLC
84:9261   8  16   ADC $0008,Y       ; Add nine to reach the lower edge.
84:9264   8  16   STA $2A,X
84:9266   8  16   LDA $0005,Y       ; X offset +1 before any bit-six reflection.
84:9269   8  16   BIT $11,X
84:926B   8  16   BVC $84:9270
84:926D   8  16   EOR #$FF
84:926F   8  16   INC A
84:9270   8  16   STA $29,X
84:9272   8  16   JSR $95C4         ; Try the center first. A successful probe can skip the corners.
84:9275   8  16   BNE $84:92A9
```

### 84:9277

After a miss at the center, test the left edge.

```asm
; Source    M   X   Instruction       Interpretation
84:9277   8  16   LDA $08
84:9279   8  16   AND #$7F
84:927B   8  16   STA $08
84:927D   8  16   LDY $20,X         ; Reload the descriptor after the terrain routine.
84:927F   8  16   LDA $0005,Y
84:9282   8  16   BIT $11,X
84:9284   8  16   BVC $84:9289
84:9286   8  16   EOR #$FF
84:9288   8  16   INC A
84:9289   8  16   SEC
84:928A   8  16   SBC $0007,Y       ; Subtract half width six from the adjusted X offset.
84:928D   8  16   STA $29,X
84:928F   8  16   JSR $95C4         ; Try the left location before the right.
84:9292   8  16   BNE $84:92A9
```

## Sources

- `MegaEDXCore/Research/mmx1-item-drops.json`
- `XSharpShared/Engine/Enemies/X1/X1ItemDrops.cs`
- `XSharp/Engine/NativeX1ItemDrops.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Items/LifeUp.cs`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Items/X1DropImport.cs`
- `tools/parity/test_x1_extra_life.py`
- `tools/parity/test_x1_contact_comparator.py`
- `tools/parity/test_x1_platform_contacts.py`
- `tools/parity/test_x1_bank81_effects.py`

## Open questions

- The allocation path writes integer positions and kind, leaving the fractions, +$0B and contact history untouched here. Which values actually survive previous slot owners requires a trace. The bit-7 route is conditional and does not establish how often a dropped life takes it.
- Bank $86 matches the startup data bank and the reviewed weight rows. Temporary DBR changes outside this call chain, special object passes, carrier ownership, individual terrain maps and sprite output were not traced.
- The tests now distinguish row-one draws $FE/$FF under full and reused pools, an injected ceiling, lost and restored support at timers $7F and $80, and final-overlap timing with eight, nine and ten lives. A timer of one expires before the test. A timer of two still checks the player and saturates to nine. On successful allocation the probe stops at $84:A413. That boundary is separate from the placed-item traces. LifeUp.OnCollecting increments below MAX_LIVES but has no explicit correction above nine. Check whether the property can ever exceed nine before treating this defensive branch as a game-visible difference. Live player scheduling and managed collision results remain open.
