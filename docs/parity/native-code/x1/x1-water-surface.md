# X1 — Player submersion, surface marker edges and bubble allocation

The X1 player samples the full material byte at integer (X,Y+8) before the controller dispatch. Only $0E with nonzero +$27 latches the marker. A rising edge attempts one splash. The sign of the 16-bit Y difference selects exit, with equality treated as entry. Entry starts a 32-tick spray timer decremented immediately. A separate, later collision pass writes the submerged bit and movement values via ceiling and floor tables indexed by the low six material bits. Both $0D and $0E select wet handlers. Wet writes vertical acceleration $21 only at +$1E. Dry sets it to $40 and clears the independent horizontal acceleration byte at +$1F. The breath routine tests the whole +$70 byte and +$27, then clears its 60-tick counter even if the pool is full. Compare the order and failed allocation case with PlayerWaterEffects.cs, where the call follows movement and a failed breath allocation leaves the counter ready to retry. This is a static comparison on the pinned X1 image.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$05 | 2 | Integer X in pixels. The splash copies this word, spray offsets it and breath adds a signed horizontal offset. | `81:9B0E`, `81:9B4F`, `81:9BA1` |
| Player direct page $0BA8 | +$08 | 2 | Integer Y in pixels, sampled before the main controller dispatch for marker classification. | `80:D214`, `81:9AF8`, `81:9B18`, `81:9B60`, `81:9BA6`, `84:91ED` |
| Player direct page $0BA8 | +$24 | 2 | Saved integer Y at $0BCC. Used by both splash subtraction and vertical probe selection. | `80:D217`, `81:9AFB`, `84:91EF` |
| Player direct page $0BA8 | +$27 | 1 | Nonzero player status required for marker acceptance and breath counting. | `81:9AD1`, `81:9B75` |
| Player direct page $0BA8 | +$29 | 2 | Two signed pixel offsets for the material sampler, X then Y. The marker path requests (0,+8). | `81:9AC4`, `81:9AC8`, `81:9B13` |
| Player direct page $0BA8 | +$7E | 1 | Bit 4 forces a zero result at the marker sampler wrapper. | `81:9D70`, `81:9D72` |
| Player direct page $0BA8 | +$70 | 1 | Bit 0 records water state. The vertical handlers preserve all other bits. Breath uses any nonzero value, whereas the wall effect checks bit 0. | `84:9530`, `84:955E`, `84:96A3`, `84:9885`, `81:9B71`, `81:9BB5` |
| Player direct page $0BA8 | +$71 | 1 | Breath tick count. Paused while disqualified and cleared after an attempt, including failure. | `81:9B79`, `81:9B7D`, `81:9BB0` |
| Player direct page $0BA8 | +$72 | 1 | Marker sample history shifted once per call. Bit 0 is the current accepted sample and bit 1 the preceding one. | `81:9AC2`, `81:9AD7`, `81:9ADB` |
| Player direct page $0BA8 | +$74 | 1 | Entry spray countdown. Starts at 32 and dispatches at 28, 24, 20, 16, 12, 8, 4 and 0 after decrement. | `81:9B05`, `81:9B25`, `81:9B2A`, `81:9B2C` |
| Player direct page $0BA8 | +$69 | 1 | Facing bit 6 becomes the overflow flag when BIT reads the word starting at +$68. | `81:9B99`, `81:9B9B` |
| Player direct page $0BA8 | +$1E | 1 | Vertical acceleration at $0BC6. Dry writes set $40 and wet writes set $21. The movement helper masks this byte and subtracts it from upward-positive velocity. | `84:9536`, `84:9563`, `84:96A9`, `84:988A`, `82:8178`, `82:817A` |
| Player direct page $0BA8 | +$1F | 1 | Horizontal acceleration at $0BC7. The dry word stores clear it. Wet byte stores at +$1E leave it unchanged. The illustrated movement helper subtracts this unsigned byte from horizontal velocity. | `84:9536`, `84:96A9`, `82:8186`, `82:8188` |
| Player direct page $0BA8 | +$5F | 2 | Fall bound at $0C07 in upward-positive velocity units. $FA80 and $FD40 are -1408 and -704 as signed words. | `84:953C`, `84:9569`, `84:96AF`, `84:9890`, `81:85CE` |
| Player direct page $0BA8 | +$61 | 2 | Wall slide speed at $0C09. Wet writes $FF00 (-256). The shown dry handlers do not restore this word. | `84:956F`, `84:9896`, `81:88EB`, `81:88EF` |
| Player direct page $0BA8 | +$1C | 2 | Vertical velocity, positive upward. A slide delay can override the copied speed. | `81:85D0`, `81:85D4`, `81:88ED`, `81:88F1`, `81:88F9`, `81:88FB`, `84:91E5` |
| Low WRAM | $1F1C | 1 | Gate active during the player collision pass. It allows water-state writes and selects probe reach even when the prior water bit is clear. | `80:D276`, `80:D282`, `84:9247`, `84:9529`, `84:9557`, `84:969C`, `84:987E` |
| Low WRAM | $1F19 | 1 | A nonzero value skips the snapshot and the collision call at the shown sites. | `80:D209`, `80:D279` |
| Effect slot addressed by X | +$00 | 2 | Free when the entire word is zero. Water callers increment just the first byte to claim it. | `82:82D8`, `81:9AEB`, `81:9B39`, `81:9B87` |
| Effect slot addressed by X | +$05 | 2 | Integer spawn X. None of these writes initializes the preceding fractional byte. | `81:9B10`, `81:9B55`, `81:9BA3` |
| Effect slot addressed by X | +$08 | 2 | Integer spawn Y, tile-aligned only for the marker splash. | `81:9B1D`, `81:9B66`, `81:9BAB` |
| Effect slot addressed by X | +$0A | 1 | Effect family $0C for all three producers. | `81:9AF0`, `81:9B3E`, `81:9B8C` |
| Effect slot addressed by X | +$0B | 1 | Selector 0 for entry, 1 for exit, 2 for spray, 3 for breath. | `81:9B09`, `81:9B43`, `81:9B91` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player update on the $80:D203 path. |
| `81:814C` | `C2 9A` | `81` | `81:9AC2` | `81:814B` | Surface latch and splash request. |
| `81:814F` | `23 9B` | `81` | `81:9B23` | `81:814E` | Post-decrement spray scheduler. |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | Entry for offset $00 at the two-byte player dispatch table. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Entry for offset $02. No upper-bound test at this call site. |
| `81:8183` | `71 9B` | `81` | `81:9B71` | `81:8182` | Submerged breath timer and allocation. |
| `81:9ACB` | `70 9D` | `81` | `81:9D70` | `81:9ACA` | Conditional terrain probe. |
| `81:9AE0` | `D3 82 82` | encoded | `82:82D3` | `81:9ADF` | First free 32-byte slot in the effects pool. |
| `81:9D77` | `A0 90 84` | encoded | `84:90A0` | `81:9D76` | Actor-relative terrain sampler, returning the material byte. |
| `81:9AE8` | `CD 88 80` | encoded | `80:88CD` | `81:9AE7` | Queue the splash command with the selected slot preserved. |
| `81:9B34` | `D3 82 82` | encoded | `82:82D3` | `81:9B33` | A fresh slot is required for each spray particle. |
| `81:9B49` | `86 90 84` | encoded | `84:9086` | `81:9B48` | Status-preserving random update for X displacement. |
| `81:9B59` | `86 90 84` | encoded | `84:9086` | `81:9B58` | Second random update for Y displacement. |
| `81:9B82` | `D3 82 82` | encoded | `82:82D3` | `81:9B81` | Single breath allocation attempt. |
| `80:D27F` | `5D 9D 81` | encoded | `81:9D5D` | `80:D27E` | Set player direct page for the collision pass. |
| `81:9D6B` | `BE 91 84` | encoded | `84:91BE` | `81:9D6A` | Actor collision entry. |
| `84:91D9` | `ED 91` | `84` | `84:91ED` | `84:91D8` | Vertical collision chooses ceiling or floor. |
| `84:920F` | `73 94` | `84` | `84:9473` | `84:920E` | Ceiling material dispatch. |
| `84:9273` | `C4 95` | `84` | `84:95C4` | `84:9272` | Floor material dispatch. |
| `84:94A9` | `29 95` | `84` | `84:9529` | `84:9490` | Ceiling material $00 selects the dry-state writes. |
| `84:94C3` | `57 95` | `84` | `84:9557` | `84:9490` | Ceiling material $0D selects the submerged-state writes. |
| `84:94C5` | `57 95` | `84` | `84:9557` | `84:9490` | Ceiling material $0E selects the submerged-state writes. |
| `84:94C7` | `29 95` | `84` | `84:9529` | `84:9490` | Ceiling material $0F selects the dry-state writes. |
| `84:94C9` | `29 95` | `84` | `84:9529` | `84:9490` | Ceiling material $10 selects the dry-state writes. |
| `84:961C` | `9C 96` | `84` | `84:969C` | `84:9600` | Floor material $00 selects the dry-state writes. |
| `84:9636` | `7E 98` | `84` | `84:987E` | `84:9600` | Floor material $0D selects the submerged-state writes. |
| `84:9638` | `7E 98` | `84` | `84:987E` | `84:9600` | Floor material $0E selects the submerged-state writes. |
| `84:963A` | `9C 96` | `84` | `84:969C` | `84:9600` | Floor material $0F selects the dry-state writes. |
| `84:963C` | `9C 96` | `84` | `84:969C` | `84:9600` | Floor material $10 selects the dry-state writes. |
| `81:85D7` | `74 81 82` | encoded | `82:8174` | `81:85D6` | Separate vertical and horizontal acceleration reads before movement. |
| `81:9CF9` | `70 9D` | `81` | `81:9D70` | `81:9CF8` | Alternate caller of the terrain wrapper with 16-bit indexes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D209

Position snapshot after REP #$20 and SEP #$10.

```asm
; Source    M   X   Instruction       Interpretation
80:D209  16   8   LDX $1F19
80:D20C  16   8   BNE $80:D21A      ; Nonzero $1F19 skips both position snapshots.
80:D20E  16   8   LDA $0BAD
80:D211  16   8   STA $0BCA         ; Copy the integer player X to +$22.
80:D214  16   8   LDA $0BB0
80:D217  16   8   STA $0BCC         ; Copy integer Y to +$24 before the player call.
80:D21A  16   8   SEP #$20          ; Resume byte accumulator operations.
```

### 80:D22C

Player call following the selected $1F15 path.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Runs marker and spray, then controller dispatch and later breath.
```

### 81:812E

Set the player direct page and run water routines in order.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Force byte accumulator and indexes.
81:8132   8   8   PEA $0BA8         ; Push the fixed player base.
81:8135   8   8   PLD               ; D becomes $0BA8.
81:8136   8   8   JSL $849ACD       ; Obtain the value stored at +$65.
81:813A   8   8   STA $65
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C
81:8140   8   8   STA $5E           ; Preserve combined +$2B and +$2C state.
81:8142   8   8   LDA $1F0C
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89
81:8149   8   8   STA $8A           ; Store the combined controller flags.
81:814B   8   8   JSR $9AC2         ; Probe the marker before controller dispatch.
81:814E   8   8   JSR $9B23         ; Consume the first spray tick immediately on successful entry.
```

### 81:8160

Controller entry follows the surface calls.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01           ; Use the byte at +$01 as a table offset.
81:8162   8   8   JSR ($819A,X)     ; Dispatch by program-bank word from $81:819A.
```

### 81:8182

Breath is requested later in this player update.

```asm
; Source    M   X   Instruction       Interpretation
81:8182   8   8   JSR $9B71         ; The subsequent collision pass at $80:D274 has yet to run.
```

### 81:9AC2

Advance marker history and test the leading edge.

```asm
; Source    M   X   Instruction       Interpretation
81:9AC2   8   8   ASL $72           ; Shift the previous accepted probe into bit 1 and clear bit 0.
81:9AC4   8   8   STZ $29           ; Probe directly below the integer player X.
81:9AC6   8   8   LDA #$08
81:9AC8   8   8   STA $2A           ; Use a positive eight-pixel Y offset.
81:9ACA   8   8   JSR $9D70         ; Call with byte indexes. The side probe at $81:9CF8 reaches the same wrapper with 16-bit indexes.
81:9ACD   8   8   CMP #$0E          ; Compare the full byte with $0E. No low-six-bit mask here.
81:9ACF   8   8   BNE $81:9B20      ; A mismatch skips allocation with bit 0 already clear.
81:9AD1   8   8   LDA $27
81:9AD3   8   8   BEQ $81:9B20      ; A zero +$27 also prevents the new marker from being latched.
81:9AD5   8   8   LDA #$01
81:9AD7   8   8   TSB $72           ; Latch bit 0 before testing the previous sample or reserving a slot.
81:9AD9   8   8   LDA #$02
81:9ADB   8   8   BIT $72
81:9ADD   8   8   BNE $81:9B20      ; Bit 1 suppresses repeated splashes, including retries after a failed allocation.
81:9ADF   8   8   JSL $8282D3       ; Search the small effect pool. The routine returns M8 and X16.
```

### 81:9D70

Terrain wrapper shown at M8/X8 for the marker caller. The side probe uses M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
81:9D70   8   8   LDA $7E
81:9D72   8   8   BIT #$10
81:9D74   8   8   BNE $81:9D7B      ; Set bit 4 selects the forced-zero path.
81:9D76   8   8   JSL $8490A0       ; Pass the signed offsets to the actor-relative sampler. The wrapper does not force an index width.
81:9D7A   8   8   RTS
```

### 81:9D7B

Suppressed sample shown at the marker caller widths.

```asm
; Source    M   X   Instruction       Interpretation
81:9D7B   8   8   LDA #$00          ; Zero cannot match marker $0E.
81:9D7D   8   8   RTS
```

### 81:9AE3

Use the returned slot index and classify the splash.

```asm
; Source    M   X   Instruction       Interpretation
81:9AE3   8  16   BNE $81:9B20      ; Z clear means the pool is exhausted. Skip the cue, effect and entry timer.
81:9AE5   8  16   LDA #$2E
81:9AE7   8  16   JSL $8088CD       ; Submit command $2E after a slot has been found.
81:9AEB   8  16   INC $0000,X       ; Activate the selected slot by incrementing its first byte.
81:9AEE   8  16   LDA #$0C
81:9AF0   8  16   STA $000A,X       ; Write effect family $0C.
81:9AF3   8  16   LDY #$0001        ; Default to selector 1 with a 16-bit Y register.
81:9AF6   8  16   REP #$20
81:9AF8  16  16   LDA $08
81:9AFA  16  16   SEC
81:9AFB  16  16   SBC $24           ; Subtract saved integer Y from current Y using 16-bit arithmetic.
81:9AFD  16  16   SEP #$20          ; Changing M leaves N and Z from the word subtraction intact.
81:9AFF   8  16   BEQ $81:9B03      ; An unchanged integer Y counts as entry.
81:9B01   8  16   BMI $81:9B08      ; A negative result keeps exit selector 1 and leaves any previous spray timer intact.
81:9B03   8  16   LDA #$20
81:9B05   8  16   STA $74           ; Entry sets the spray countdown to 32.
81:9B07   8  16   DEY               ; Convert selector 1 to 0 on entry.
81:9B08   8  16   TYA
81:9B09   8  16   STA $000B,X       ; Write the chosen selector as a byte.
81:9B0C   8  16   REP #$21          ; REP clears M and carry, preparing the Y addition.
81:9B0E  16  16   LDA $05
81:9B10  16  16   STA $0005,X       ; Copy only the integer X word.
81:9B13  16  16   LDA $2A
81:9B15  16  16   AND #$00FF        ; Keep the low byte of the Y offset.
81:9B18  16  16   ADC $08
81:9B1A  16  16   AND #$FFF0        ; Snap Y+8 down to the 16-pixel tile boundary.
81:9B1D  16  16   STA $0008,X       ; Store the integer surface Y without writing the fractional byte.
```

### 81:9B20

Common return shown at successful fall-through widths.

```asm
; Source    M   X   Instruction       Interpretation
81:9B20  16  16   SEP #$30          ; Early exits may arrive in M8 with either index width. SEP normalizes all returns to 8/8.
81:9B22   8   8   RTS
```

### 81:9B23

Countdown and up to three spray particles per eligible tick.

```asm
; Source    M   X   Instruction       Interpretation
81:9B23   8   8   REP #$10          ; Switch to 16-bit indexes for the pool and loop count.
81:9B25   8  16   LDA $74
81:9B27   8  16   BEQ $81:9B6E      ; Do nothing at zero on entry.
81:9B29   8  16   DEC A
81:9B2A   8  16   STA $74           ; Save the decremented timer before testing cadence.
81:9B2C   8  16   AND #$03
81:9B2E   8  16   BNE $81:9B6E      ; Run only for multiples of four after decrement, including zero.
81:9B30   8  16   LDY #$0003        ; Attempt up to three allocations.
81:9B33   8  16   JSL $8282D3       ; Find a slot before either random draw.
81:9B37   8  16   BNE $81:9B6E      ; Stop this batch on the first failure. The timer is already advanced.
81:9B39   8  16   INC $0000,X       ; Make this slot unavailable to the next iteration.
81:9B3C   8  16   LDA #$0C
81:9B3E   8  16   STA $000A,X       ; Store family $0C.
81:9B41   8  16   LDA #$02
81:9B43   8  16   STA $000B,X       ; Store spray selector 2.
81:9B46   8  16   REP #$21          ; Set 16-bit accumulator and clear carry before the random helper, which saves and restores status.
81:9B48  16  16   JSL $849086       ; Take the first random value.
81:9B4C  16  16   AND #$000F
81:9B4F  16  16   ADC $05
81:9B51  16  16   SEC
81:9B52  16  16   SBC #$0008
81:9B55  16  16   STA $0005,X       ; Integer X is player X plus the low nibble minus eight.
81:9B58  16  16   JSL $849086       ; Take the second random value.
81:9B5C  16  16   AND #$0007
81:9B5F  16  16   CLC
81:9B60  16  16   ADC $08
81:9B62  16  16   CLC
81:9B63  16  16   ADC #$0008
81:9B66  16  16   STA $0008,X       ; Integer Y is player Y plus eight through fifteen.
81:9B69  16  16   SEP #$20          ; Reenter the loop with an 8-bit accumulator.
81:9B6B   8  16   DEY
81:9B6C   8  16   BNE $81:9B33      ; Repeat until three successes or an allocation failure.
81:9B6E   8  16   SEP #$30          ; Restore byte indexes before return.
81:9B70   8   8   RTS
```

### 81:9B71

Count qualified breath updates.

```asm
; Source    M   X   Instruction       Interpretation
81:9B71   8   8   LDA $70
81:9B73   8   8   BEQ $81:9BB2      ; A zero +$70 pauses the timer without clearing it. This loads the full byte.
81:9B75   8   8   LDA $27
81:9B77   8   8   BEQ $81:9BB2      ; A zero +$27 also pauses the timer.
81:9B79   8   8   INC $71           ; Increment the byte counter once per qualifying call.
81:9B7B   8   8   LDA $71
81:9B7D   8   8   CMP #$3C
81:9B7F   8   8   BCC $81:9BB2      ; Below 60, leave the incremented value for the next update.
81:9B81   8   8   JSL $8282D3       ; At or above 60, request one effect slot. Returns M8 and X16.
```

### 81:9B85

Breath selector and carry-dependent offsets.

```asm
; Source    M   X   Instruction       Interpretation
81:9B85   8  16   BNE $81:9BAE      ; Allocation failure branches directly to the timer-reset epilogue.
81:9B87   8  16   INC $0000,X       ; Activate the effect slot.
81:9B8A   8  16   LDA #$0C
81:9B8C   8  16   STA $000A,X       ; Write family $0C.
81:9B8F   8  16   LDA #$03
81:9B91   8  16   STA $000B,X       ; Write breath selector 3.
81:9B94   8  16   REP #$21
81:9B96  16  16   LDA #$0007
81:9B99  16  16   BIT $68           ; A word BIT on +$68 tests bit 6 of +$69 via V.
81:9B9B  16  16   BVS $81:9BA0      ; Keep +7 when V is set. Otherwise load -7.
81:9B9D  16  16   LDA #$FFF9
81:9BA0  16  16   CLC
81:9BA1  16  16   ADC $05
81:9BA3  16  16   STA $0005,X       ; Save mouth X. The prior addition leaves carry for the next ADC.
81:9BA6  16  16   LDA $08
81:9BA8  16  16   ADC #$FFFA        ; Y equals integer player Y minus six plus carry from the X addition.
81:9BAB  16  16   STA $0008,X       ; Store the resulting integer Y.
```

### 81:9BAE

Reset the counter after a successful or failed attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:9BAE  16  16   SEP #$20          ; The failure branch arrives in M8. Success arrives in M16.
81:9BB0   8  16   STZ $71           ; Both paths reset +$71. PlayerWaterEffects.cs currently resets only on success.
81:9BB2   8  16   SEP #$30          ; Short-circuit paths also return with byte accumulator and indexes.
81:9BB4   8   8   RTS
```

### 82:82D3

Pool scan shown with the first splash caller's index width.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force word accumulator and indexes, including when entered with X16.
82:82D5  16  16   LDX #$1928        ; Start at the first effect record.
82:82D8  16  16   LDA $0000,X       ; Test the whole leading word for zero.
82:82DB  16  16   BEQ $82:833B      ; A free slot exits with the record address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance one 32-byte record.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Exclusive end $1D08 gives 31 records from $1928.
82:82E8  16  16   SEP #$20          ; Return an 8-bit accumulator, keeping 16-bit indexes.
82:82EA   8  16   LDA #$01          ; A=1 clears Z, signaling failure.
82:82EC   8  16   RTL
```

### 82:833B

Free record found.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. The caller must mark the record active.
82:833D   8  16   RTL
```

### 80:D274

Enable state-changing player collision after the player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Set $1F1C to $80 during this pass. This gate can be active before water is encountered.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; Nonzero $1F19 bypasses the call.
80:D27E   8   8   JSL $819D5D       ; Check the player collision guard and process terrain.
80:D282   8   8   STZ $1F1C         ; Clear the gate on both paths.
```

### 81:9D5D

Run collision from the player direct page.

```asm
; Source    M   X   Instruction       Interpretation
81:9D5D   8   8   PHD
81:9D5E   8   8   REP #$20
81:9D60  16   8   LDA #$0BA8
81:9D63  16   8   TCD               ; Select $0BA8 as the direct page.
81:9D64  16   8   SEP #$20
81:9D66   8   8   LDA $64
81:9D68   8   8   BNE $81:9D6E      ; Skip collision when +$64 is nonzero.
81:9D6A   8   8   JSL $8491BE       ; Handle actor terrain with player writes enabled on the $80:D27E path.
81:9D6E   8   8   PLD               ; Restore the caller's direct page.
81:9D6F   8   8   RTL
```

### 84:91BE

Select the actor by X, with D zero for collision scratch.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30          ; Use 16-bit accumulator and indexes for actor addresses.
84:91C2  16  16   LDA $20
84:91C4  16  16   BEQ $84:91DB      ; A null +$20 skips the probes.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; Transfer the former direct-page address to X.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Use direct page zero for scratch fields.
84:91CC  16  16   STZ $14           ; Clear the scratch flag at $14.
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear +$2B while preserving +$2C.
84:91D5  16  16   JSR $92AC         ; Run horizontal collision first.
84:91D8  16  16   JSR $91ED         ; Select vertical probes using current and saved integer Y.
84:91DB  16  16   PLD
84:91DC  16  16   PLP               ; Restore caller status before RTL.
```

### 84:91ED

Select the direction of vertical probes.

```asm
; Source    M   X   Instruction       Interpretation
84:91ED  16  16   LDA $08,X
84:91EF  16  16   CMP $24,X         ; Compare current integer Y to saved integer Y.
84:91F1  16  16   BEQ $84:91E5      ; At equality inspect vertical speed via $84:91E5.
84:91F3  16  16   BPL $84:9242      ; With unequal Y and N clear, select the floor path.
84:91F5  16  16   SEP #$20          ; Ceiling probe preparation uses M8 and X16.
```

### 84:91E5

Direction at unchanged integer height.

```asm
; Source    M   X   Instruction       Interpretation
84:91E5  16  16   LDA $1C,X
84:91E7  16  16   BEQ $84:91DE      ; Zero velocity takes the separate $84:91DE path.
84:91E9  16  16   BPL $84:91F5      ; Positive upward velocity selects ceiling probes.
84:91EB  16  16   BRA $84:9242      ; Negative upward velocity selects floor probes.
```

### 84:920E

First ceiling sample after the probe offsets are prepared.

```asm
; Source    M   X   Instruction       Interpretation
84:920E   8  16   JSR $9473         ; Probe material through the ceiling directory.
84:9211   8  16   BNE $84:923F      ; A solid hit skips the remaining ceiling samples.
```

### 84:9242

Reach selection on the floor path.

```asm
; Source    M   X   Instruction       Interpretation
84:9242  16  16   SEP #$20          ; Force M8 with 16-bit Y.
84:9244   8  16   LDY #$0004
84:9247   8  16   LDA $1F1C
84:924A   8  16   BEQ $84:924F      ; A zero player gate keeps the starting reach of four pixels.
84:924C   8  16   LDY #$0006        ; A nonzero $1F1C selects six pixels irrespective of +$70.
84:924F   8  16   LDA $2F,X
84:9251   8  16   BEQ $84:9256      ; Zero +$2F preserves the chosen reach.
84:9253   8  16   LDY #$0000        ; Nonzero +$2F overrides reach to zero.
84:9256   8  16   TYA
84:9257   8  16   ORA #$80
84:9259   8  16   STA $08           ; Store reach with bit 7 set for the first sample.
```

### 84:9272

First floor sample after setting the probe offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9272   8  16   JSR $95C4         ; Call the floor material dispatcher.
84:9275   8  16   BNE $84:92A9      ; Stop sampling if the handler reported support.
```

### 84:9473

Ceiling material lookup.

```asm
; Source    M   X   Instruction       Interpretation
84:9473   8  16   LDA #$F7
84:9475   8  16   AND $2B,X
84:9477   8  16   STA $2B,X         ; Clear ceiling contact bit 3.
84:9479   8  16   JSR $90B3         ; Sample the material for this offset pair.
84:947C   8  16   LDY $05,X
84:947E   8  16   STY $10
84:9480   8  16   LDY $08,X
84:9482   8  16   STY $12
84:9484   8  16   STA $2E,X         ; Store the original material byte.
84:9486   8  16   STX $2C           ; Save the actor before replacing X with the table offset.
84:9488   8  16   AND #$3F          ; Use only six low material bits.
84:948A   8  16   ASL A             ; Two-byte entries. XBA, LDA #$00 and XBA clear the high byte.
84:948B   8  16   XBA
84:948C   8  16   LDA #$00
84:948E   8  16   XBA
84:948F   8  16   TAX
84:9490   8  16   JSR ($94A9,X)     ; Call one of 64 in-bank targets through $94A9.
84:9493   8  16   BEQ $84:94A3      ; Dry and wet handlers both return zero, bypassing solid contact.
```

### 84:95C4

Floor material lookup.

```asm
; Source    M   X   Instruction       Interpretation
84:95C4   8  16   LDA $2A,X
84:95C6   8  16   PHA               ; Save the original vertical offset.
84:95C7   8  16   LDA $08
84:95C9   8  16   AND #$7F
84:95CB   8  16   CLC
84:95CC   8  16   ADC $2A,X
84:95CE   8  16   STA $2A,X         ; Add the low seven reach bits to the probe offset.
84:95D0   8  16   JSR $90B3         ; Read the material at this point.
84:95D3   8  16   STA $2E,X         ; Keep the unmasked material in the actor.
84:95D5   8  16   STA $18
84:95D7   8  16   AND #$3F          ; Limit the material index to 0 through 63.
84:95D9   8  16   ASL A             ; Double and zero-extend the byte index for the pointer table.
84:95DA   8  16   XBA
84:95DB   8  16   LDA #$00
84:95DD   8  16   XBA
84:95DE   8  16   TAY
84:95DF   8  16   STY $28           ; Save the byte offset in scratch $28.
84:95E1   8  16   STX $2C           ; Save the actor index.
84:95E3   8  16   PLA
84:95E4   8  16   STA $2A,X         ; Restore the original probe offset.
84:95E6   8  16   LDX $2C
84:95E8   8  16   LDA #$FB
84:95EA   8  16   AND $2B,X
84:95EC   8  16   STA $2B,X         ; Clear floor contact bit 2.
84:95EE   8  16   STZ $01
84:95F0   8  16   LDA $2A,X
84:95F2   8  16   STA $02
84:95F4   8  16   STZ $03
84:95F6   8  16   LDY $05,X
84:95F8   8  16   STY $10
84:95FA   8  16   LDY $08,X
84:95FC   8  16   STY $12
84:95FE   8  16   LDX $28           ; Reload the two-byte table offset.
84:9600   8  16   JSR ($961C,X)     ; Call the handler in the program bank through $961C.
84:9603   8  16   BEQ $84:9616      ; Dry and wet handlers return zero, bypassing floor contact.
```

### 84:9529

Dry ceiling material.

```asm
; Source    M   X   Instruction       Interpretation
84:9529   8  16   LDA $1F1C
84:952C   8  16   BEQ $84:953F      ; Skip state changes if the player gate is clear.
84:952E   8  16   LDA #$01
84:9530   8  16   TRB $0C18         ; Clear just bit 0 in player +$70.
84:9533   8  16   LDY #$0040
84:9536   8  16   STY $0BC6         ; Store $0040 across two fields. Vertical acceleration becomes $40 and horizontal acceleration becomes zero.
84:9539   8  16   LDY #$FA80
84:953C   8  16   STY $0C07         ; Restore the signed fall limit $FA80. This handler leaves +$61 untouched.
84:953F   8  16   LDA #$00          ; No solid ceiling.
84:9541   8  16   RTS
```

### 84:9557

Wet ceiling material.

```asm
; Source    M   X   Instruction       Interpretation
84:9557   8  16   LDA $1F1C
84:955A   8  16   BEQ $84:9572      ; Skip state changes outside the enabled pass.
84:955C   8  16   LDA #$01
84:955E   8  16   TSB $0C18         ; Set bit 0 of player +$70 without touching other bits.
84:9561   8  16   LDA #$21
84:9563   8  16   STA $0BC6         ; Set vertical acceleration to $21. Horizontal acceleration at +$1F is unchanged.
84:9566   8  16   LDY #$FD40
84:9569   8  16   STY $0C07         ; Set the signed fall limit to $FD40.
84:956C   8  16   LDY #$FF00
84:956F   8  16   STY $0C09         ; Store the slide speed word $FF00.
84:9572   8  16   LDA #$00          ; Return zero for no solid ceiling.
84:9574   8  16   RTS
```

### 84:969C

Dry floor material.

```asm
; Source    M   X   Instruction       Interpretation
84:969C   8  16   LDA $1F1C
84:969F   8  16   BEQ $84:96B2      ; Skip state changes outside the enabled pass.
84:96A1   8  16   LDA #$01
84:96A3   8  16   TRB $0C18         ; Clear player water bit 0.
84:96A6   8  16   LDY #$0040
84:96A9   8  16   STY $0BC6         ; The $0040 word sets vertical acceleration to $40 and clears horizontal acceleration.
84:96AC   8  16   LDY #$FA80
84:96AF   8  16   STY $0C07         ; Restore the signed fall limit $FA80 without changing +$61.
84:96B2   8  16   LDA #$00          ; No solid floor.
84:96B4   8  16   RTS
```

### 84:987E

Wet floor material.

```asm
; Source    M   X   Instruction       Interpretation
84:987E   8  16   LDA $1F1C
84:9881   8  16   BEQ $84:9899      ; Require nonzero $1F1C to modify the player.
84:9883   8  16   LDA #$01
84:9885   8  16   TSB $0C18         ; Set player water bit 0.
84:9888   8  16   LDA #$21
84:988A   8  16   STA $0BC6         ; Set vertical acceleration to $21 without changing horizontal acceleration at +$1F.
84:988D   8  16   LDY #$FD40
84:9890   8  16   STY $0C07         ; Set the signed fall limit to $FD40.
84:9893   8  16   LDY #$FF00
84:9896   8  16   STY $0C09         ; Store slide speed $FF00.
84:9899   8  16   LDA #$00          ; Return zero for no solid floor.
84:989B   8  16   RTS
```

### 81:85CE

Downward speed limit in the 16-bit arithmetic section following $81:85C7.

```asm
; Source    M   X   Instruction       Interpretation
81:85CE  16   8   LDA $5F           ; Read the signed bound last set at +$5F.
81:85D0  16   8   CMP $1C
81:85D2  16   8   BMI $81:85D6      ; If the word difference bound minus vertical speed is negative, keep the speed.
81:85D4  16   8   STA $1C           ; Otherwise clamp +$1C to the bound.
81:85D6  16   8   JSL $828174       ; Apply the two independently masked acceleration bytes to the signed velocity words.
```

### 81:88EB

Wall slide velocity transfer.

```asm
; Source    M   X   Instruction       Interpretation
81:88EB   8   8   LDA $61           ; Read the low byte from +$61.
81:88ED   8   8   STA $1C
81:88EF   8   8   LDA $62
81:88F1   8   8   STA $1D           ; Copy its high byte into vertical speed as well.
81:88F3   8   8   LDA $77
81:88F5   8   8   BEQ $81:88FD      ; No delay permits the loaded speed to reach movement.
81:88F7   8   8   DEC $77           ; Otherwise consume one delay tick.
81:88F9   8   8   STZ $1C
81:88FB   8   8   STZ $1D           ; Both speed bytes are zero during the delayed step.
81:88FD   8   8   JSL $82820A       ; Move with the selected speed.
81:8901   8   8   JMP $9BB5         ; Continue to the wall effect gate.
```

### 81:9BB5

Wall effect uses a narrower test than breath.

```asm
; Source    M   X   Instruction       Interpretation
81:9BB5   8   8   LDA $70
81:9BB7   8   8   BIT #$01          ; Test only the low water bit.
81:9BB9   8   8   BNE $81:9C08      ; Water suppresses this effect.
```

### 82:8174

Movement helper shown at the fall clamp call widths. REP forces word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:8174  16   8   PHP               ; Save the caller status.
82:8175  16   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E           ; Read +$1E and its neighbor as a word.
82:817A  16   8   AND #$00FF        ; Isolate unsigned vertical acceleration.
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Negating acceleration minus velocity yields old upward speed minus vertical acceleration.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F           ; Read a separate word beginning at +$1F.
82:8188  16   8   AND #$00FF        ; Isolate unsigned horizontal acceleration. The following pointer byte does not contribute.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Store old horizontal speed minus horizontal acceleration.
82:8193  16   8   BRA $82:820B      ; Continue to the common movement path.
```

### 81:9CD3

Alternate side-probe caller establishes M8 and X16 before invoking the same terrain wrapper.

```asm
; Source    M   X   Instruction       Interpretation
81:9CD3   8   8   SEP #$20          ; Force a byte accumulator.
81:9CD5   8   8   REP #$11          ; Clear the index-width bit and carry.
81:9CD7   8  16   LDX $20           ; Load the 16-bit bounds pointer.
81:9CD9   8  16   LDA $0007,X
81:9CDC   8  16   ADC #$08
81:9CDE   8  16   BIT $4F
81:9CE0   8  16   BVS $81:9CE5      ; When V is set, keep the positive offset.
81:9CE2   8  16   EOR #$FF
81:9CE4   8  16   INC A
81:9CE5   8  16   CLC
81:9CE6   8  16   ADC $0005,X
81:9CE9   8  16   STA $29           ; Save the side-probe X offset.
81:9CEB   8  16   LDA $0006,X
81:9CEE   8  16   CLC
81:9CEF   8  16   ADC $0008,X
81:9CF2   8  16   SEC
81:9CF3   8  16   SBC $0009,X
81:9CF6   8  16   STA $2A           ; Save the side-probe Y offset.
81:9CF8   8  16   JSR $9D70         ; The same terrain wrapper now receives 16-bit indexes.
81:9CFB   8  16   CMP #$3C          ; This caller compares against $3C rather than the water marker.
81:9CFD   8  16   SEP #$10          ; Restore byte indexes after the comparison.
81:9CFF   8   8   RTS
```

## Sources

- `XSharp/Engine/Entities/PlayerWaterEffects.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/PlayerWaterEffectTests.cs`
- `MegaEDXCore/Research/mmx1-slope-contact.json`

## Open questions

- The inspected $80:D203 path can snapshot Y before the marker check. Other calls to the player entry and intervening movement can affect the sign. A live trace is needed to establish when an upward exit is selected and whether XSharp differs frame by frame.
- No emulator run or new regression test. Pool saturation, partial spray, death and mixed-material probes need dedicated comparisons. The precedence of multiple probes in specific scenes has not been measured.
- The movement fields are reported as stored words or bytes. Consumers beyond the shown clamp and slide loads, alternate water writers, level-specific terrain setup and effect lifetimes are outside this review.
