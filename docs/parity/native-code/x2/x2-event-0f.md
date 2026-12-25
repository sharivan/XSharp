# X2 — Stage 07 vertical BG2 switch and two-page rise

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Only type 2 ID $0F reaches $03:F6F5 in the 35-entry directory. Bank $80 mirrors $00 for this code. The word at $80:F856 selects $80:F8C5. Stage 07 row 97 at $29:EFC2 places it at (6112,384) with parameter zero. The camera reader admits its $BF column by position and a free type 2 slot. The adjacent row 96 at the same point is a separate type 1 event. Once active, this controller samples the player integer Y on every visit. Y below 256 hides BG2 while enabling half-speed camera tracking, then restores visibility after 20 decrements. Y at least 256 hides BG2 for two consecutive rises, then shows it and holds the second page. A band change preempts any action, including a wait. State $06 keeps sampling Y without releasing the event slot. Only a same-ID duplicate explicitly retires here. With one background pass before each event visit, a first request at tick 0 reaches the second request at 17 and the held position (256,256) at 34. These counts assume uninterrupted updates and no competing coordinate writes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$01 | 1 | Initialization flag. Zero tests duplicates before activation. Once set, the controller enters the band sampler directly. | `03:F6F5`, `03:F704` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$02 | 1 | Action byte, already a program-bank table offset. $00 and $04 share the tracking handler, $02 enters the two-rise sequence and $06 returns immediately. The band test precedes even the idle return. | `03:F708`, `03:F715`, `03:F74B`, `03:F796`, `03:F7BD` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$03 | 1 | Action-local substate. Zero or one for tracking and zero, two or four for the page sequence. Reset only on a band change in the reviewed controller. | `03:F723`, `03:F727`, `03:F74E`, `03:F75B`, `03:F77E`, `03:F7BF` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$04 | 1 | Current band byte. Initialized to $06, then $00 for Y below $0100 or $02 for Y at least $0100. | `03:F70C`, `03:F70E`, `03:F7B7` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$05 | 1 | Previous band saved before sampling. Reuses the streamed X low byte installed at $00:DD81. The handler has no subsequent anchor-X test. | `03:F710`, `03:F7B9` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$06 | 1 | Tracking countdown. Reuses the high X byte installed at $00:DD88. Its first decrement is on the visit after initialization. | `03:F72B`, `03:F740` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$0A | 1 | Event ID $0F. The duplicate scan compares this byte using occupied slot words. The adjacent parameter at +$0B is zero in this placement and does not select a branch. | `03:F6F9` |
| Type 2 direct page, $1D18 through $1E08 in steps of $10 | +$0C | 2 | Little-endian placement latch address in bank $7E. Duplicate disposal releases the latch if present. State $06 never calls the disposal routine. | `03:F700` |
| ROM source bank $29 | $EFC2 | 7 | Stage 07 record in column $BF. The type byte is $02, the Y word is $0180, the ID and parameter are $0F and $00, and packed X is $17E0. The package retains index 97, match zero and flags zero. These coordinates admit the record through the camera reader at $00:DD34. The controller then uses player Y. | `80:F8C5`, `03:F7A8` |
| ROM data bank $06 | $F17A | 2 | One unsigned little-endian threshold of $0100. The byte offset X starts at zero and advances by two only after the comparison. Bank $06 is the normal game data-bank assumption, consistent with $00:8038 and the adjoining X2 threshold table used by the exporter. | `03:F7A6`, `03:F7AB`, `03:F7B1` |
| Low WRAM | $09E0 | 2 | Player integer Y in pixels, compared as an unsigned word. Neither fractional Y nor a horizontal gate participates. | `03:F7A8`, `03:F7AB` |
| Low WRAM | $00C1 | 1 | Main-screen enable shadow. TRB clears BG2 bit $02 and TSB restores it without changing other bits. | `03:F72F`, `03:F746`, `03:F76F`, `03:F79A` |
| Low WRAM | $1F2B | 1 | A nonzero byte bypasses foreground, anchor and background work in this update sequence. The later type 2 scan has its own gate. | `00:CF21`, `00:CF24` |
| Low WRAM | $1F3A | 2 | The event polls a single low byte. The mode request sets that byte to $06. Completion uses a word clear spanning $1F3A and $1F3B. The adjacent byte has no established separate meaning here. | `03:F777`, `03:F78F`, `00:E005` |
| Background direct page D=$1E98 | +$00 | 1 | Gate for the extra background call. Tracking sets it to one. The final hold request clears it. The mode dispatch itself occurs before this test. | `03:F73C`, `00:DEF5`, `00:DEF9` |
| Background direct page D=$1E98 | +$01 | 1 | Mode byte at $1E99. $02 follows at half speed, $06 processes a rise, $0C holds. The table takes raw even offsets. | `03:F734`, `00:DEF0`, `00:DEF2`, `00:E001` |
| Background direct page D=$1E98 | +$02 | 1 | Rise substate at $1E9A. The request clears it and the first service visit sets it to two. | `00:DFDB`, `00:DFF0`, `00:E003` |
| Background direct page D=$1E98 | +$03 | 1 | Prior mode at $1E9B, saved by the request helper when the existing mode differs from $06. The final step restores this byte, then clears it as part of a word. | `03:F772`, `00:DFFF`, `00:E001`, `00:E003` |
| Background direct page D=$1E98 | +$05 | 2 | Background X in pixels at $1E9D. Page one writes a zero word. Page two writes low zero and high one on separate byte stores. | `03:F762`, `03:F782`, `03:F787`, `00:DEFC` |
| Background direct page D=$1E98 | +$08 | 2 | Background Y in pixels at $1EA0. The first page requests $0100. The second reuses the completed word. Mode $06 temporarily adds $0100 and subsequently subtracts $0010 per update. | `03:F768`, `00:DFE4`, `00:DFEC`, `00:DFF9` |
| Background direct page D=$1E98 | +$0A | 2 | Existing horizontal tracking offset at $1EA2, added to the unsigned half of foreground camera X. The event leaves it unchanged. | `00:E080` |
| Background direct page D=$1E98 | +$0C | 2 | Existing vertical tracking offset at $1EA4, added to the unsigned half of foreground camera Y. The event leaves it unchanged. | `00:E08A` |
| Background direct page D=$1E98 | +$12 | 1 | Snapshot inhibition byte at $1EAA. Zero enables saving both prior coordinates for tracking. The hold request sets $0C. | `03:F737`, `00:DEE4`, `00:DEE6` |
| Background direct page D=$1E98 | +$1C | 2 | Saved Y target at $1EB4 used for an exact equality stop in mode $06. | `00:DFE6`, `00:DFFB` |
| Background direct page D=$1E98 | +$22 | 2 | Previous X at $1EBA used by the tracking correction. | `00:DEEA`, `00:DF2D`, `00:DF46`, `00:DF68` |
| Background direct page D=$1E98 | +$24 | 2 | Previous Y at $1EBC used by the tracking correction. | `00:DEEE`, `00:DF72`, `00:DF8B`, `00:DFAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8C6` | `F5 F6 03` | encoded | `03:F6F5` | `80:F8C5` | Three-byte operand at $80:F8C6 calls the stage 07 vertical background controller. |
| `03:F6FA` | `4A DE 08` | encoded | `08:DE4A` | `03:F6F9` | Collect other live slots of the same ID without filtering by parameter or coordinates. |
| `03:F701` | `4B DB 00` | encoded | `00:DB4B` | `03:F700` | Duplicate retirement, with an optional streamed placement latch to clear. |
| `03:F713` | `A2 F7` | `03` | `03:F7A2` | `03:F712` | The band test can replace both action and substate before this update dispatches. |
| `03:F71B` | `23 F7` | `03` | `03:F723` | `03:F717` | Action $00 starts or advances the tracking delay. |
| `03:F71D` | `4E F7` | `03` | `03:F74E` | `03:F717` | Action $02 dispatches the two-page sequence. |
| `03:F71F` | `23 F7` | `03` | `03:F723` | `03:F717` | Action $04 shares the $00 handler. It is seeded before the first classification. |
| `03:F721` | `76 F7` | `03` | `03:F776` | `03:F717` | Action $06 lands on a bare RTS also used by the first page request. |
| `03:F753` | `59 F7` | `03` | `03:F759` | `03:F750` | Offset zero requests the first page. |
| `03:F755` | `77 F7` | `03` | `03:F777` | `03:F750` | Offset two waits for the first rise before requesting the next. |
| `03:F757` | `8F F7` | `03` | `03:F78F` | `03:F750` | Offset four waits for the second rise before revealing the background. |
| `03:F773` | `19 E0 00` | encoded | `00:E019` | `03:F772` | Start a vertical background rise at (0,256). |
| `03:F78B` | `19 E0 00` | encoded | `00:E019` | `03:F78A` | Request the second rise without writing the Y word again. |
| `03:F79E` | `09 E0 00` | encoded | `00:E009` | `03:F79D` | Leave the second position held and disable the extra update. |
| `00:CF2D` | `DC DE` | `00` | `00:DEDC` | `00:CF2C` | Local background dispatcher uses D=$1E98, separate from the type 2 slot. |
| `00:DF0B` | `24 DF` | `00` | `00:DF24` | `00:DEF2` | Mode $02 computes half-speed tracking for both axes. |
| `00:DF0F` | `DB DF` | `00` | `00:DFDB` | `00:DEF2` | Mode $06 selects a substate of the vertical rise. |
| `00:DF15` | `23 DF` | `00` | `00:DF23` | `00:DEF2` | Mode $0C selects the return at the end of the preceding mode. |
| `00:DF25` | `85 E0` | `00` | `00:E085` | `00:DF24` | Vertical half-camera target with the existing +$0C offset. |
| `00:DF28` | `7B E0` | `00` | `00:E07B` | `00:DF27` | Horizontal half-camera target with the existing +$0A offset. |
| `00:DFE0` | `E4 DF` | `00` | `00:DFE4` | `00:DFDD` | Rise substate zero, initial offset. |
| `00:DFE2` | `F3 DF` | `00` | `00:DFF3` | `00:DFDD` | Rise substate two, repeated subtraction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8C5

Unique directory veneer for type 2 ID $0F.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C5   8   8   JSL $03F6F5       ; The ordinary and restricted pool scans force A8 and X8 before an indexed JSR through $F838 + 2*ID. For ID $0F the word at $F856 is $F8C5.
80:F8C9   8   8   RTS               ; RTS after the long return. The normal path retains X8. Duplicate disposal can return with X16, which does not affect the width-independent RTS.
```

### 03:F6F5

On the first visit check for an already occupied slot of this ID.

```asm
; Source    M   X   Instruction       Interpretation
03:F6F5   8   8   LDX $01           ; D points at one of sixteen $10-byte event records. +$01 is the local initialization flag.
03:F6F7   8   8   BNE $03:F70E      ; An initialized record skips the duplicate scan and retains its band history.
03:F6F9   8   8   JSL $08DE4A       ; Search $1D18 through $1E08. A nonzero first word and equal +$0A count even if the other record has yet to initialize. The helper excludes D itself and exits with SEP #$30.
03:F6FD   8   8   TYA               ; Y is twice the number of other matches. The maximum is 30, so an eight-bit transfer is sufficient.
03:F6FE   8   8   BEQ $03:F704      ; Only Y zero accepts this instance. Neither subtype nor position disambiguates duplicates.
03:F700   8   8   JML $00DB4B       ; Tail-call $00:DB4B. If +$0C is nonzero, release its bank-$7E marker. Clear words +$00, +$02 and +$0E and return long. There is no local offscreen retirement branch.
```

### 03:F704

Seed an impossible band and sample before dispatching the action.

```asm
; Source    M   X   Instruction       Interpretation
03:F704   8   8   INC $01           ; Set the zero initialization byte to one.
03:F706   8   8   LDA #$04
03:F708   8   8   STA $02           ; Provisional action $04 aliases the tracking action. The first band comparison overwrites it under the verified table bounds.
03:F70A   8   8   LDA #$06
03:F70C   8   8   STA $04           ; Band sentinel $06 differs from both legal scan results, $00 and $02.
03:F70E   8   8   LDA $04
03:F710   8   8   STA $05           ; Snapshot the previous band in +$05, replacing the low byte of the streamed X coordinate.
03:F712   8   8   JSR $F7A2         ; Run the Y test even during the countdown, page waits and idle action.
03:F715   8   8   LDX $02           ; Reload the resulting action, not the band. An unchanged band can have completed action $06.
03:F717   8   8   JSR ($F71B,X)     ; Use the raw even byte offset into four 16-bit program-bank pointers at $F71B.
03:F71A   8   8   RTL               ; Return long after the selected action returns locally.
```

### 03:F7A2

Unsigned Y classification and change detection.

```asm
; Source    M   X   Instruction       Interpretation
03:F7A2   8   8   REP #$20          ; Widen A for the position comparison. The immediate X and Y operands remain bytes.
03:F7A4  16   8   LDX #$00          ; Start at threshold byte offset zero.
03:F7A6  16   8   LDY #$01          ; Exactly one 16-bit threshold is tested.
03:F7A8  16   8   LDA $09E0         ; Use the player integer Y word at $09E0. The slot position, player X and parameter do not enter the decision.
03:F7AB  16   8   CMP $F17A,X       ; DB:$F17A + X. In the normal data bank $06 the sole word is $0100. The instruction does not use the program bank.
03:F7AE  16   8   BCC $03:F7B5      ; BCC means unsigned player Y below 256 selects band zero. Equality takes the increment path.
03:F7B0  16   8   INX
03:F7B1  16   8   INX               ; Increment X twice for a two-byte table stride and action offset $02.
03:F7B2  16   8   DEY
03:F7B3  16   8   BNE $03:F7AB      ; The one-entry bound leaves Y zero on the high path, so no second word is read.
03:F7B5  16   8   SEP #$20          ; Return to byte A before writing the band.
03:F7B7   8   8   STX $04           ; Store the current band unconditionally.
03:F7B9   8   8   CPX $05
03:F7BB   8   8   BEQ $03:F7C1      ; Equal to the saved band preserves the current action and all substate progress.
03:F7BD   8   8   STX $02           ; On a change, immediately replace the action with $00 or $02.
03:F7BF   8   8   STZ $03           ; Restart the new action at substate zero. This does not clear the background busy flag.
03:F7C1   8   8   RTS
```

### 03:F723

Enter the half-speed tracking branch.

```asm
; Source    M   X   Instruction       Interpretation
03:F723   8   8   LDX $03
03:F725   8   8   BNE $03:F740      ; Nonzero substate enters the timer decrement.
03:F727   8   8   INC $03           ; Change the zero substate to one. This is a flag, not an indexed dispatch in this branch.
03:F729   8   8   LDA #$14
03:F72B   8   8   STA $06           ; Seed $14, decimal 20. The entry visit returns without decrementing.
03:F72D   8   8   LDA #$02
03:F72F   8   8   TRB $00C1         ; Clear bit $02 in the main-screen shadow while preserving every other bit. $08:8334 forwards this byte to $212C.
03:F732   8   8   LDA #$02
03:F734   8   8   STA $1E99         ; Select background mode $02. No explicit write here clears the old transition busy flag or the camera offsets.
03:F737   8   8   STZ $1EAA         ; Allow the background dispatcher to snapshot its previous X and Y before tracking.
03:F73A   8   8   LDA #$01
03:F73C   8   8   STA $1E98         ; Enable the extra background update at $00:DEF9.
03:F73F   8   8   RTS
```

### 03:F740

Restore BG2 at the end of the tracking delay.

```asm
; Source    M   X   Instruction       Interpretation
03:F740   8   8   DEC $06           ; One byte decrement per subsequent controller visit, assuming the band stays unchanged.
03:F742   8   8   BNE $03:F74D      ; Nonzero returns without touching visibility.
03:F744   8   8   LDA #$02
03:F746   8   8   TSB $00C1         ; The twentieth decrement restores bit $02.
03:F749   8   8   LDA #$06
03:F74B   8   8   STA $02           ; Set action $06. Future visits still run the Y classifier.
03:F74D   8   8   RTS
```

### 03:F74E

Dispatch the three stages of the rise sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:F74E   8   8   LDX $03           ; The rise path uses +$03 as a byte offset $00, $02 or $04.
03:F750   8   8   JMP ($F753,X)     ; Three bank-local words precede the code at $F759. There is no extra index scaling.
```

### 03:F759

Hide BG2 and request the first rise.

```asm
; Source    M   X   Instruction       Interpretation
03:F759   8   8   LDA #$02
03:F75B   8   8   STA $03           ; Install the first wait state.
03:F75D   8   8   REP #$20          ; The two coordinates are written as words.
03:F75F  16   8   LDA #$0000
03:F762  16   8   STA $1E9D         ; Set background X to zero.
03:F765  16   8   LDA #$0100
03:F768  16   8   STA $1EA0         ; Set the requested background Y to 256.
03:F76B  16   8   SEP #$20          ; Restore byte A before the mask operation.
03:F76D   8   8   LDA #$02
03:F76F   8   8   TRB $00C1         ; Clear BG2 in the main-screen shadow.
03:F772   8   8   JSL $00E019       ; Request mode $06 through $00:E019. Its helper at $E01D saves a non-$06 prior mode in $1E9B, writes $06 to $1E99 and $1F3A and clears $1E9A.
03:F776   8   8   RTS               ; Return. Action $06 also jumps directly to this instruction and performs none of the preceding writes.
```

### 03:F777

Wait for the first completion and change only the horizontal coordinate.

```asm
; Source    M   X   Instruction       Interpretation
03:F777   8   8   LDA $1F3A
03:F77A   8   8   BNE $03:F78E      ; While the busy byte is nonzero, return. The player Y classifier still precedes this wait on every visit.
03:F77C   8   8   LDA #$04
03:F77E   8   8   STA $03           ; Set the final wait offset.
03:F780   8   8   LDA #$00
03:F782   8   8   STA $1E9D         ; Write low X byte zero.
03:F785   8   8   LDA #$01
03:F787   8   8   STA $1E9E         ; Write high X byte one, giving 256. Background Y is inherited from the first completion.
03:F78A   8   8   JSL $00E019       ; Restart mode $06 at this X. It will snapshot the current Y on the next background tick.
03:F78E   8   8   RTS
```

### 03:F78F

Finish the second rise.

```asm
; Source    M   X   Instruction       Interpretation
03:F78F   8   8   LDA $1F3A
03:F792   8   8   BNE $03:F7A1      ; Require the busy byte to clear a second time.
03:F794   8   8   LDA #$06
03:F796   8   8   STA $02           ; Set action $06. Substate $04 remains until another band change.
03:F798   8   8   LDA #$02
03:F79A   8   8   TSB $00C1         ; Restore BG2 visibility.
03:F79D   8   8   JSL $00E009       ; $00:E009 sets mode and snapshot gate to $0C and clears $1E98. The corresponding background action returns immediately.
03:F7A1   8   8   RTS
```

### 00:CF21

Background work precedes the type 2 update in this ordinary loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; A nonzero $1F2B skips these three calls. Counts of background updates can therefore differ from counts of visits to the event.
00:CF26   8   8   JSR $DDDC         ; Advance the foreground camera first. This call restores status.
00:CF29   8   8   JSR $D228         ; Apply a pending camera anchor. The function exits via SEP #$30 at $D24D.
00:CF2C   8   8   JSR $DEDC         ; Advance the background before the later type 2 passes at $CF41 or $CF46. A rise requested there begins on a subsequent background update.
```

### 00:DEDC

Switch to the background direct page and dispatch its current mode.

```asm
; Source    M   X   Instruction       Interpretation
00:DEDC   8   8   PHP               ; Preserve caller flags and direct page.
00:DEDD   8   8   PHD
00:DEDE   8   8   REP #$20          ; Use word A and keep byte X. The caller at $CF2C has just received SEP #$30 from $D228.
00:DEE0  16   8   LDA #$1E98
00:DEE3  16   8   TCD               ; D=$1E98 makes +$05 and +$08 the background position words.
00:DEE4  16   8   LDX $12
00:DEE6  16   8   BNE $00:DEF0      ; Nonzero +$12 skips both snapshots. The tracking entry clears this gate.
00:DEE8  16   8   LDA $05
00:DEEA  16   8   STA $22           ; Save the previous horizontal position.
00:DEEC  16   8   LDA $08
00:DEEE  16   8   STA $24           ; Save the previous vertical position.
00:DEF0  16   8   LDX $01
00:DEF2  16   8   JSR ($DF09,X)     ; Use mode +$01 as the unscaled even offset into $DF09.
00:DEF5  16   8   LDX $00
00:DEF7  16   8   BEQ $00:DEFC      ; Skip the extra update when +$00 is zero.
00:DEF9  16   8   JSR $B3B7         ; The enabled path enters $B3B7, which saves and restores D and P. Its downstream work is outside the position calculation.
00:DEFC  16   8   LDA $05
00:DEFE  16   8   STA $00B9         ; Publish the horizontal position to $00B9.
00:DF01  16   8   LDA $08
00:DF03  16   8   STA $00BB         ; Publish the vertical position to $00BB even on the held mode.
00:DF06  16   8   PLD               ; Return to the caller direct page.
00:DF07  16   8   PLP               ; Restore its flags.
```

### 00:DF08

Return to the ordinary loop.

```asm
; Source    M   X   Instruction       Interpretation
00:DF08   8   8   RTS               ; For the $CF2C caller, restored A and indices are byte-sized.
```

### 00:DF23

Hold the existing coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:DF23  16   8   RTS               ; Mode $0C returns immediately. The dispatcher still publishes +$05 and +$08.
```

### 00:DF24

Start tracking and adjust a nonnegative horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DF24  16   8   JSR $E085         ; Form target Y using unsigned half camera Y plus its stored offset.
00:DF27  16   8   JSR $E07B         ; Form target X in the same way.
00:DF2A  16   8   SEC
00:DF2B  16   8   LDA $05
00:DF2D  16   8   SBC $22
00:DF2F  16   8   BMI $00:DF4F      ; A set sign bit on target X minus saved X selects the negative path.
00:DF31  16   8   CMP #$0010
00:DF34  16   8   BMI $00:DF6F      ; For ordinary displacements below 16, keep the target. The tests use N after CMP.
00:DF36  16   8   CMP #$0108
00:DF39  16   8   BMI $00:DF45      ; In the ordinary 16 through 263 range take one positive step from the previous X.
00:DF3B  16   8   SEC
00:DF3C  16   8   LDA $05
00:DF3E  16   8   SBC #$0100
00:DF41  16   8   STA $05           ; On the large positive branch store target X minus 256.
00:DF43  16   8   BRA $00:DF6F      ; Continue with the Y axis.
```

### 00:DF45

Positive horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF45  16   8   CLC
00:DF46  16   8   LDA $22
00:DF48  16   8   ADC #$0010
00:DF4B  16   8   STA $05           ; Write saved X plus 16 instead of using the target directly.
00:DF4D  16   8   BRA $00:DF6F      ; Continue to Y.
```

### 00:DF4F

Negative horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DF4F  16   8   EOR #$FFFF
00:DF52  16   8   INC A             ; Form the 16-bit two’s complement magnitude.
00:DF53  16   8   CMP #$0010
00:DF56  16   8   BMI $00:DF6F      ; Small negative changes keep the target.
00:DF58  16   8   CMP #$0108
00:DF5B  16   8   BMI $00:DF67      ; The middle range uses the negative step.
00:DF5D  16   8   CLC
00:DF5E  16   8   LDA $05
00:DF60  16   8   ADC #$0100
00:DF63  16   8   STA $05           ; On the large negative branch store target X plus 256.
00:DF65  16   8   BRA $00:DF6F      ; Continue to Y.
```

### 00:DF67

Negative horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF67  16   8   SEC
00:DF68  16   8   LDA $22
00:DF6A  16   8   SBC #$0010
00:DF6D  16   8   STA $05           ; Store saved X minus 16 and fall through to Y.
```

### 00:DF6F

Nonnegative vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DF6F  16   8   SEC
00:DF70  16   8   LDA $08
00:DF72  16   8   SBC $24
00:DF74  16   8   BMI $00:DF94      ; The high bit of target Y minus saved Y selects the negative path.
00:DF76  16   8   CMP #$0010
00:DF79  16   8   BMI $00:DFB4      ; A small difference keeps target Y.
00:DF7B  16   8   CMP #$0108
00:DF7E  16   8   BMI $00:DF8A      ; The middle range takes one positive step.
00:DF80  16   8   SEC
00:DF81  16   8   LDA $08
00:DF83  16   8   SBC #$0100
00:DF86  16   8   STA $08           ; For the large positive case use target Y minus 256.
00:DF88  16   8   BRA $00:DFB4      ; Join the return.
```

### 00:DF8A

Positive vertical step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF8A  16   8   CLC
00:DF8B  16   8   LDA $24
00:DF8D  16   8   ADC #$0010
00:DF90  16   8   STA $08           ; Store saved Y plus 16.
00:DF92  16   8   BRA $00:DFB4      ; Join the return.
```

### 00:DF94

Negative vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DF94  16   8   EOR #$FFFF
00:DF97  16   8   INC A             ; Form the two’s complement magnitude.
00:DF98  16   8   CMP #$0010
00:DF9B  16   8   BMI $00:DFB4      ; Keep a small change.
00:DF9D  16   8   CMP #$0108
00:DFA0  16   8   BMI $00:DFAC      ; The middle range uses a negative step.
00:DFA2  16   8   CLC
00:DFA3  16   8   LDA $08
00:DFA5  16   8   ADC #$0100
00:DFA8  16   8   STA $08           ; For the large negative case store target Y plus 256.
00:DFAA  16   8   BRA $00:DFB4      ; Join the return.
```

### 00:DFAC

Negative vertical step and shared tracking return.

```asm
; Source    M   X   Instruction       Interpretation
00:DFAC  16   8   SEC
00:DFAD  16   8   LDA $24
00:DFAF  16   8   SBC #$0010
00:DFB2  16   8   STA $08           ; Store saved Y minus 16.
00:DFB4  16   8   RTS               ; All tracking paths rejoin the dispatcher here.
```

### 00:E07B

Resolve the half-speed horizontal target.

```asm
; Source    M   X   Instruction       Interpretation
00:E07B  16   8   LDA $1E5D
00:E07E  16   8   LSR A             ; Unsigned shift of foreground camera X.
00:E07F  16   8   CLC
00:E080  16   8   ADC $0A           ; Use the separate horizontal offset at $1EA2.
00:E082  16   8   STA $05           ; Write the tentative X position before adjustment.
00:E084  16   8   RTS
```

### 00:E085

Resolve the half-speed vertical target.

```asm
; Source    M   X   Instruction       Interpretation
00:E085  16   8   LDA $1E60
00:E088  16   8   LSR A             ; Unsigned shift of foreground camera Y.
00:E089  16   8   CLC
00:E08A  16   8   ADC $0C           ; Use the vertical offset at $1EA4.
00:E08C  16   8   STA $08           ; Write the tentative Y before adjustment.
00:E08E  16   8   RTS
```

### 00:DFDB

Rise mode selects one of two local handlers.

```asm
; Source    M   X   Instruction       Interpretation
00:DFDB  16   8   LDX $02           ; Use byte X to read the substate. The accumulator is still 16 bits.
00:DFDD  16   8   JMP ($DFE0,X)     ; Read one of two words at $DFE0 indexed by substate zero or two.
```

### 00:DFE4

On the first background visit store target Y and add 256.

```asm
; Source    M   X   Instruction       Interpretation
00:DFE4  16   8   LDA $08
00:DFE6  16   8   STA $1C           ; Snapshot target Y in +$1C ($1EB4).
00:DFE8  16   8   CLC
00:DFE9  16   8   ADC #$0100
00:DFEC  16   8   STA $08           ; Store target plus $0100. For page one the value becomes $0200.
00:DFEE  16   8   LDX #$02
00:DFF0  16   8   STX $02           ; Set substate $02 with byte X, preserving the saved prior mode at +$03.
00:DFF2  16   8   RTS
```

### 00:DFF3

Subtract 16 per later visit, restore the prior mode and release the wait.

```asm
; Source    M   X   Instruction       Interpretation
00:DFF3  16   8   LDA $08
00:DFF5  16   8   SEC
00:DFF6  16   8   SBC #$0010
00:DFF9  16   8   STA $08           ; Write Y minus $10.
00:DFFB  16   8   CMP $1C
00:DFFD  16   8   BNE $00:E008      ; Stop only on exact equality with the saved target. With no competing write this takes 16 subtractions after the first offset visit.
00:DFFF  16   8   LDX $03           ; Read the previously saved mode as a byte.
00:E001  16   8   STX $01           ; Restore +$01 before clearing the saved byte.
00:E003  16   8   STZ $02           ; Word STZ clears both substate +$02 and saved mode +$03.
00:E005  16   8   STZ $1F3A         ; A remains 16-bit. Clear $1F3A and adjacent $1F3B. The event reads only the low byte.
00:E008  16   8   RTS               ; Return to the dispatcher. The later event visit can observe completion in this same update.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/x2-event-review.md`
- `docs/levels/native-level-animation.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/X2BackgroundTransitionTests.cs`

## Open questions

- The stage 07 package retains native row 97, but its authored entities contain no background transition or follow receiver. MMXCoreLoader has an event $0F case for Type 0 (X1) and an X2 background transition for ID $0C on stage 02. The X2 Item Tracer fallback reads type 1 ID $3B. No equivalent stage 07 type 2 $0F route was found. The separate stage 07 type 1 ID $32 overlay does not establish this behavior.
- XSharp BackgroundTransition.OnThink is a greenhouse controller with X bands and X-dependent retirement. This event selects only by unsigned Y and has no equivalent position retirement. The greenhouse controller calls Change(default, Half). This event writes mode $02 without explicitly zeroing the existing X and Y offsets. A visible difference depends on the incoming offsets.
- A change to tracking during a rise replaces mode $06 without a local clear of $1F3A. A later change back requests a fresh first page. No live trace established how competing background writers, stage teardown, restricted scheduler passes or interruption affect the final display.
- Static admission example from $00:DC59 and $00:DD21. A normal rightward boundary crossing from camera X 5855 to 5856 probes column $BF and accepts Y 384 when camera Y is 129 through 416, given an available slot and clear latch. Initial loading and vertical exposure can also admit it. No controller-only visit or timing measurement was performed.
