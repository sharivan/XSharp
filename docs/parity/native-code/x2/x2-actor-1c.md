# X2 — Greenhouse platform group, rider motion and BG2 scroll

On X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C, a walk of all 13 stage streams found exactly one type 3 ID $1C placement. Stage $02 row 46 at $29:DC2A has subtype zero and integer position (2400, 896). XSharp.Enemies.X2/Module.cs registers GreenhousePlatform.Create for this tuple of game, ID and subtype. The parent replaces its marker, attempts children 5 down to 1 once and controls BG2. Each child rises independently at one pixel per dispatched update and repeats after 1280 updates. Contact uses a second overlap test before carrying a rider by the integer displacement saved across the regular actor dispatch. The initial displacement can depend on prior slot contents. The normal data bank is $06 from startup at $00:8038..803B. The $80 program-bank addresses below mirror the same ROM bytes in bank $00.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1C direct page, 64 bytes | +$00 | 1 | Active byte set by the constructor after a successful allocation. Native slot bases run from $0D18 through $1098 in $40-byte steps. | `00:DAE7`, `00:DAED`, `00:DAF1`, `00:DAF8`, `02:B912` |
| Type 3 ID $1C direct page, 64 bytes | +$01 | 1 | One-time setup flag. A nonzero value skips child creation for the parent or coordinate initialization for a child. | `02:B81A`, `02:B81E`, `02:B868`, `02:B86C` |
| Type 3 ID $1C direct page, 64 bytes | +$02 | 1 | Child state is a direct byte offset into a two-word jump table. Zero enables contact and two runs the 30-update gap. No bounds test is performed. | `02:B896`, `02:B898`, `02:B8B3`, `02:B8C2` |
| Type 3 ID $1C direct page, 64 bytes | +$05 | 2 | Integer X, with fraction at +$04. Both initialization paths write 2432 even though the camera marker uses 2400. | `02:B825`, `02:B873`, `08:CD31` |
| Type 3 ID $1C direct page, 64 bytes | +$07..09 | 3 | Y position with eight fractional bits. Initialization and wrapping write only the integer word at +$08. The parent has no local wrap threshold, so its Y word can underflow and its anchor calculation remains modular. | `02:B82A`, `02:B87F`, `02:B8CB`, `00:DA08`, `00:DA16`, `00:D244` |
| Type 3 ID $1C direct page, 64 bytes | +$0A | 1 | Actor ID $1C in both generations. Its byte is doubled before the main type 3 table lookup. | `80:D221`, `80:D223`, `02:B917` |
| Type 3 ID $1C direct page, 64 bytes | +$0B | 1 | Zero selects the marker parent. The descending constructor writes 5, 4, 3, 2 and 1, stopping on failure. Only the first part of the sequence is then present. | `02:B816`, `02:B875`, `02:B909`, `02:B91B`, `02:B91E` |
| Type 3 ID $1C direct page, 64 bytes | +$12..15 | 4 | Parent-only unsigned word offsets 128 and 1392. $00:D228 reads these using the saved actor address. | `02:B82F`, `02:B834`, `00:D22F`, `00:D23C` |
| Type 3 ID $1C direct page, 64 bytes | +$1C | 2 | Signed 8.8 upward velocity. Both roles initialize $0100 and the vertical integrator subtracts it on every retained update, including the non-solid phase. | `02:B839`, `02:B884`, `02:B8BA`, `00:DA08` |
| Type 3 ID $1C direct page, 64 bytes | +$20 | 2 | Near address of the child collision descriptor. The two overlap probes use this slot and the player descriptor in the normal data bank. | `02:B889`, `08:CC98`, `08:D657` |
| Type 3 ID $1C direct page, 64 bytes | +$22..25 | 4 | Two saved integer coordinate words written before the regular actor dispatch. A rider receives current minus saved position in each axis. For selector 3 the first post-rise Y is 895, so a saved Y of 900 would give -5 rather than the ordinary -1. This is a conditional arithmetic example. | `80:D215`, `80:D219`, `08:CD34`, `08:CD40` |
| Type 3 ID $1C direct page, 64 bytes | +$2C | 1 | Bit 7 suppresses the alternate underside response. Bit zero is reset before the push and set on a shallow upper overlap. The second probe does not overwrite this rider decision. | `02:B8F3`, `08:CCE7`, `08:CD02`, `02:B8FD`, `02:B900` |
| Type 3 ID $1C direct page, 64 bytes | +$33 | 1 | Unsigned non-solid timer. After steady wrap there are 1250 contact-enabled moves from 1457 down through 207, then 30 more moves without contact. One full period is 1280 dispatched updates. | `02:B8B7`, `02:B8BE`, `02:B8C0`, `02:B8C8` |
| Data bank $06 | $C5FC..C5FF | 4 | Centered rectangle bytes with signed offsets (0, 0) and unsigned half-extents (64, 16). The last pair shares the apparent base of the height lookup. Selector zero is never used there. | `02:B886`, `02:B889`, `02:B8F5`, `02:B8F9` |
| Data bank $06 | $C600..C609 | 10 | Five height words at $C5FE + 2 * selector. Selectors 1 through 5 start at 384, 640, 896, 1152 and 1408. Their first arrivals at 207 occur on local updates 177, 433, 689, 945 and 1201. A lower-slot child can start one scan later. | `02:B87A`, `02:B87C`, `02:B87F`, `02:B8AA`, `02:B91B` |
| Low WRAM | $09DD | 2 | Integer player X. Values below 2176 retire. The eastern test uses X >= 2672, but hiding BG2 requires X > 2672. | `02:B8D2`, `02:B8D8`, `02:B8DD`, `02:B92B`, `02:B92E` |
| Low WRAM | $09E0 | 2 | Integer player Y. The eastern exit requires Y below 848. Player adjustment writes this same word during contact. | `02:B8E7`, `02:B8EA`, `08:CD25`, `08:CD46` |
| Low WRAM | $09FA | 2 | Saved integer player X, refreshed at the start of the pass only when $1F2B is zero. Crossing comparisons use it even at equality. | `00:CE81`, `02:B930`, `02:B93A` |
| Low WRAM | $00C1 | 1 | Main-screen shadow. Bit 1 enables BG2. TRB clears it on an eastward crossing, TSB sets it when returning to the western side. Retirement bypasses both writes. | `02:B853`, `02:B935`, `02:B93F` |
| Low WRAM | $0A04 | 1 | The second overlap probe sets bit 7. Bit 6 reflects the signed horizontal result. These flags are set independently of the child rider bit. | `08:D65F`, `08:D664`, `08:D66E` |
| Low WRAM | $1F2B | 1 | Nonzero skips the ordinary player snapshot and the camera, anchor and background call sequence. This is distinct from the anchor submission gate. | `00:CE79`, `00:CE7C`, `00:CF21`, `00:CF24` |
| Low WRAM | $1F3A | 1 | Nonzero blocks anchor submission after movement. It does not gate the visibility crossing routine. | `00:E270`, `00:E273`, `02:B849`, `02:B864` |
| Low WRAM | $1F42 | 2 | Pending direct-page address for the later camera pass. A successful submission replaces it. Zero means absent. A consumed nonzero entry is cleared. | `00:E283`, `00:E284`, `00:D22A`, `00:D22D`, `00:D24A` |
| Low WRAM | $1E9D and $1EA0 | 2 | Each word stores one integer BG2 camera coordinate. On the first retained parent update, X offset is 128 - 2432 = -2304 and Y offset is 1392 - 895 = 497 before later background processing. | `00:E277`, `00:E27D`, `00:D239`, `00:D247` |
| Low WRAM | $1EBA..1EBD | 4 | Previous BG2 X and Y words captured only on a successful parent submission. | `00:E27A`, `00:E280` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBC6` | `EA FC` | `80` | `80:FCEA` | `80:D225` | Type 3 ID $1C. The $80 program bank mirrors the word at $00:FBC6 and the bridge at $00:FCEA. |
| `80:FCEB` | `16 B8 02` | encoded | `02:B816` | `80:FCEA` | Long-call operand at the stage actor bridge. The return instruction follows the three address bytes. |
| `02:B83E` | `07 B9` | `02` | `02:B907` | `02:B83D` | Parent-only child allocation loop. |
| `02:B841` | `D0 B8` | `02` | `02:B8D0` | `02:B840` | Parent retention predicate. |
| `02:B846` | `4B DB 00` | encoded | `00:DB4B` | `02:B845` | Parent release including the placement link. |
| `02:B84A` | `24 B9` | `02` | `02:B924` | `02:B849` | Compare current and saved X before submitting the anchor. |
| `02:B861` | `02 DA 00` | encoded | `00:DA02` | `02:B860` | Move the parent vertically. |
| `02:B865` | `6D E2 00` | encoded | `00:E26D` | `02:B864` | Tail-call the pending camera anchor producer. |
| `02:B88E` | `D0 B8` | `02` | `02:B8D0` | `02:B88D` | Child retention predicate. |
| `02:B893` | `5C DB 00` | encoded | `00:DB5C` | `02:B892` | Child release bypassing the placement link. |
| `02:B89B` | `9F B8` | `02` | `02:B89F` | `02:B898` | Offset zero in the bank-$02 child table enables contact. |
| `02:B89D` | `BA B8` | `02` | `02:B8BA` | `02:B898` | Offset two in the child table handles the returning platform. |
| `02:B8A0` | `02 DA 00` | encoded | `00:DA02` | `02:B89F` | Move the solid child before contact. |
| `02:B8A4` | `F1 B8` | `02` | `02:B8F1` | `02:B8A3` | Run the platform contact sequence. |
| `02:B8BB` | `02 DA 00` | encoded | `00:DA02` | `02:B8BA` | Move the non-solid child before the wrap check. |
| `02:B8F6` | `7F CC 08` | encoded | `08:CC7F` | `02:B8F5` | First overlap and push. |
| `02:B8FA` | `51 D6 08` | encoded | `08:D651` | `02:B8F9` | Independent side test after the first push. |
| `02:B903` | `2E CD 08` | encoded | `08:CD2E` | `02:B902` | Conditional rider displacement using the actor position snapshots. |
| `02:B90D` | `E5 DA 00` | encoded | `00:DAE5` | `02:B90C` | Find a free enemy record while preserving the word counter in Y. |
| `00:CF2A` | `28 D2` | `00` | `00:D228` | `00:CF29` | Consume the published actor pointer after the camera update. |
| `02:B887` | `FC C5` | `06` | `06:C5FC` | `02:B886` | Immediate collision-record address loaded into A and stored at child +$20. The shared descriptor reads use DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Save the old position and dispatch a regular 64-byte enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; The regular scan at $00:D1C1 sets D to the slot base and chooses M8 and X8 at $00:D1C7. Widen A here.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X before calling any initialization.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save integer Y before calling any initialization.
80:D21B  16   8   SEP #$20          ; The restricted pass can enter here without the two snapshots.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the presentation byte.
80:D221   8   8   LDA $0A           ; Use the ID byte, doubled in M8, as a table displacement.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Table $80:FB8E plus $38 selects the word at $80:FBC6. The bank-zero mirror gives the identical bridge.
```

### 80:FCEA

Type 3 ID $1C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCEA   8   8   JSL $02B816       ; Long-call the shared handler for parent and children.
80:FCEE   8   8   RTS               ; Return to the scan. On the parent retirement branch X can be 16 bits, which does not affect RTS.
```

### 02:B816

Distinguish parent from child and initialize the parent once.

```asm
; Source    M   X   Instruction       Interpretation
02:B816   8   8   LDA $0B           ; Subtype zero denotes the only stage placement.
02:B818   8   8   BNE $02:B868      ; Nonzero selectors go to the independent child path.
02:B81A   8   8   LDX $01
02:B81C   8   8   BNE $02:B840      ; Skip initialization if +$01 is already nonzero.
02:B81E   8   8   INC $01           ; Increment the phase before allocating. The next update cannot retry a partial group.
02:B820   8   8   REP #$20
02:B822  16   8   LDA #$0980
02:B825  16   8   STA $05           ; Replace integer marker X with 2432 without changing the fraction.
02:B827  16   8   LDA #$0380
02:B82A  16   8   STA $08           ; Use integer Y 896.
02:B82C  16   8   LDA #$0080
02:B82F  16   8   STA $12           ; Set horizontal camera offset 128.
02:B831  16   8   LDA #$0570
02:B834  16   8   STA $14           ; Set vertical camera offset 1392.
02:B836  16   8   LDA #$0100
02:B839  16   8   STA $1C           ; Set upward 8.8 velocity to one pixel per update.
02:B83B  16   8   SEP #$20
02:B83D   8   8   JSR $B907         ; Attempt all five children before the first retention test. The helper restores X8.
```

### 02:B840

Retire the parent before doing any further work.

```asm
; Source    M   X   Instruction       Interpretation
02:B840   8   8   JSR $B8D0         ; Call the same coordinate predicate used by each child.
02:B843   8   8   BEQ $02:B849      ; Z set keeps the actor.
02:B845   8   8   JML $00DB4B       ; Release the parent through the entry that first clears its nonzero placement link. Children are not traversed.
```

### 02:B849

Update visibility, test the periodic request and submit the moving parent.

```asm
; Source    M   X   Instruction       Interpretation
02:B849   8   8   JSR $B924         ; Apply the crossing rule before checking the mask.
02:B84C   8   8   LDA $09CC
02:B84F   8   8   AND #$1F
02:B851   8   8   BNE $02:B860      ; Skip the request unless the low five bits of the global counter are zero.
02:B853   8   8   LDA $00C1
02:B856   8   8   BIT #$02
02:B858   8   8   BEQ $02:B860      ; Skip it when the BG2 main-screen bit is clear.
02:B85A   8   8   LDA #$71
02:B85C   8   8   JSL $00851E       ; The shared request helper saves and restores status and index registers.
02:B860   8   8   JSL $00DA02       ; Subtract the upward velocity from the 24-bit Y position. The helper restores caller widths.
02:B864   8   8   JML $00E26D       ; Tail-call the anchor producer even when the periodic request was skipped.
```

### 02:B868

Initialize a child from the subtype instead of the placement marker.

```asm
; Source    M   X   Instruction       Interpretation
02:B868   8   8   LDX $01
02:B86A   8   8   BNE $02:B88D      ; A child in a later slot can reach this path in the same ascending scan. A nonzero initialization byte skips setup.
02:B86C   8   8   INC $01           ; Set the initialized flag.
02:B86E   8   8   REP #$20
02:B870  16   8   LDA #$0980
02:B873  16   8   STA $05           ; Set integer X to 2432.
02:B875  16   8   LDA $0B
02:B877  16   8   AND #$00FF        ; Mask the selector to a byte before doubling. X8 keeps the low byte of the result.
02:B87A  16   8   ASL A
02:B87B  16   8   TAX
02:B87C  16   8   LDA $C5FE,X       ; Load the Y word from $06:C5FE + 2 * selector. The valid first address is $06:C600 for selector 1.
02:B87F  16   8   STA $08           ; Replace only integer Y. The earlier snapshot at +$24 is not reset.
02:B881  16   8   LDA #$0100
02:B884  16   8   STA $1C           ; Set the same upward velocity as the parent.
02:B886  16   8   LDA #$C5FC
02:B889  16   8   STA $20           ; Point +$20 at the centered four-byte rectangle in bank $06.
02:B88B  16   8   SEP #$20
```

### 02:B88D

Retire each child independently.

```asm
; Source    M   X   Instruction       Interpretation
02:B88D   8   8   JSR $B8D0         ; Test the player on every phase, including the non-solid interval.
02:B890   8   8   BEQ $02:B896      ; Z set admits the current phase.
02:B892   8   8   JML $00DB5C       ; Bypass the camera-link clear. The release tail clears +$00..03 and +$0E..0F.
```

### 02:B896

Dispatch a child by the phase byte.

```asm
; Source    M   X   Instruction       Interpretation
02:B896   8   8   LDX $02           ; The phase is a byte displacement, either 0 or 2 on the ordinary path.
02:B898   8   8   JMP ($B89B,X)     ; Jump through two words in program bank $02. The allocator does not explicitly initialize +$02.
```

### 02:B89F

Move a solid platform, run contact and then test its new height.

```asm
; Source    M   X   Instruction       Interpretation
02:B89F   8   8   JSL $00DA02       ; The first dispatched update already moves upward.
02:B8A3   8   8   JSR $B8F1         ; This call still runs on the update that reaches Y = 207.
02:B8A6   8   8   REP #$20
02:B8A8  16   8   LDA $08
02:B8AA  16   8   CMP #$00D0        ; Compare the unsigned integer height against 208.
02:B8AD  16   8   SEP #$20
02:B8AF   8   8   BCS $02:B8B9      ; A value of 208 or greater remains solid. SEP preserved the comparison carry.
02:B8B1   8   8   LDA #$02
02:B8B3   8   8   STA $02           ; Select the non-solid phase for the next call.
02:B8B5   8   8   LDA #$1E
02:B8B7   8   8   STA $33           ; Start the 30-update interval without decrementing it now.
02:B8B9   8   8   RTL
```

### 02:B8BA

Continue rising with contact disabled and wrap on the final decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:B8BA   8   8   JSL $00DA02       ; Move even on the last non-solid update.
02:B8BE   8   8   DEC $33           ; Count one dispatched child update.
02:B8C0   8   8   BNE $02:B8CF      ; Nonzero returns without a wrap.
02:B8C2   8   8   STZ $02           ; Restore phase zero for the following update.
02:B8C4   8   8   REP #$21
02:B8C6  16   8   LDA $08
02:B8C8  16   8   ADC #$0500        ; After 30 upward steps from 207, add 1280 to 177.
02:B8CB  16   8   STA $08           ; Store integer Y = 1457. The fractional byte stays intact.
02:B8CD  16   8   SEP #$20
02:B8CF   8   8   RTL
```

### 02:B8D0

Determine retention from the player position, independent of actor coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:B8D0   8   8   REP #$20
02:B8D2  16   8   LDA $09DD         ; Read unsigned integer player X.
02:B8D5  16   8   CMP #$0880
02:B8D8  16   8   BCC $02:B8E2      ; X below 2176 releases.
02:B8DA  16   8   CMP #$0A70
02:B8DD  16   8   BCS $02:B8E7      ; X at least 2672 requires the Y check, including equality.
02:B8DF  16   8   SEP #$22          ; Explicitly set Z and M8 to return keep. No accumulator value is required.
02:B8E1   8   8   RTS
```

### 02:B8E2

Signal retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:B8E2  16   8   SEP #$20
02:B8E4   8   8   LDA #$01          ; Load one to clear Z while returning with M8.
02:B8E6   8   8   RTS
```

### 02:B8E7

Check the eastern Y cutoff.

```asm
; Source    M   X   Instruction       Interpretation
02:B8E7  16   8   LDA $09E0
02:B8EA  16   8   CMP #$0350        ; Compare integer player Y with 848.
02:B8ED  16   8   BCC $02:B8E2      ; Below 848 releases without a visibility change.
02:B8EF  16   8   BRA $02:B8DF      ; Equality and larger values retain the actor.
```

### 02:B8F1

Run the platform-specific push, side test and carry in that order.

```asm
; Source    M   X   Instruction       Interpretation
02:B8F1   8   8   LDA #$80
02:B8F3   8   8   STA $2C           ; Reset the local contact byte to bit 7 only. This suppresses the alternate underside branch at $08:CD02 and clears any previous rider bit.
02:B8F5   8   8   JSL $08CC7F       ; The push helper saves status. It can set bit 0 for a top contact.
02:B8F9   8   8   JSL $08D651       ; Always perform a separate overlap check after the push. This helper also restores M8 and X8.
02:B8FD   8   8   LDA $2C
02:B8FF   8   8   LSR A             ; Shift the local rider flag into carry.
02:B900   8   8   BCC $02:B906      ; Skip displacement when bit 0 was clear. The side-test result is not used for this branch.
02:B902   8   8   JSL $08CD2E       ; Apply both coordinate differences after the side probe.
02:B906   8   8   RTS
```

### 02:B907

Create up to five children with no ownership list or rollback.

```asm
; Source    M   X   Instruction       Interpretation
02:B907   8   8   REP #$10
02:B909   8  16   LDY #$0005        ; Use a 16-bit descending counter beginning at five.
02:B90C   8  16   JSL $00DAE5       ; The helper scans $0D18 through $1098 in steps of $40 for a zero first word. It preserves Y and returns M8 and X16, with Z set on success.
02:B910   8  16   BNE $02:B921      ; Exhaustion ends the loop immediately, retaining earlier allocations.
02:B912   8  16   INC $0000,X       ; Activate the slot by incrementing its first byte.
02:B915   8  16   LDA #$1C
02:B917   8  16   STA $000A,X       ; Set the child ID to $1C.
02:B91A   8  16   TYA
02:B91B   8  16   STA $000B,X       ; Store the low byte of Y as the child selector. There is no position or parent-pointer store.
02:B91E   8  16   DEY
02:B91F   8  16   BNE $02:B90C      ; A successful allocation continues through selector 1.
02:B921   8  16   SEP #$10          ; Restore byte indices on either exit.
02:B923   8   8   RTS
```

### 02:B924

Detect crossings from X at most 2672 to X above 2672.

```asm
; Source    M   X   Instruction       Interpretation
02:B924   8   8   REP #$10
02:B926   8  16   LDA #$02          ; Mask bit 1 of the main-screen shadow.
02:B928   8  16   LDX #$0A70
02:B92B   8  16   CPX $09DD         ; CPX subtracts current player X from the threshold.
02:B92E   8  16   BCS $02:B93A      ; Current X at or below the threshold goes to the reverse check.
02:B930   8  16   CPX $09FA
02:B933   8  16   BCC $02:B942      ; Prior X already above the threshold leaves the mask unchanged.
02:B935   8  16   TRB $00C1         ; Clear only the BG2 bit when crossing east.
02:B938   8  16   BRA $02:B942      ; Finish without testing the opposite edge.
```

### 02:B93A

Detect crossings from X above 2672 to X at most 2672.

```asm
; Source    M   X   Instruction       Interpretation
02:B93A   8  16   CPX $09FA         ; Compare the threshold against saved player X.
02:B93D   8  16   BCS $02:B942      ; Previous X at or below the threshold means no crossing.
02:B93F   8  16   TSB $00C1         ; Set only the BG2 bit.
02:B942   8  16   SEP #$10          ; Return to byte indices for both directions.
```

### 02:B944

Return from the crossing check.

```asm
; Source    M   X   Instruction       Interpretation
02:B944   8   8   RTS               ; Continue with the periodic counter test.
```

### 00:DAE5

Find an enemy slot without clearing its position or later fields.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Use words for the occupancy check and 16-bit slot offsets.
00:DAE7  16  16   LDX #$0D18        ; Start at the first of fifteen slots.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; Only the first word must be zero.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance by 64 bytes on a miss.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop before $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return one in M8 for failure, leaving X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z explicitly without changing X or Y. The caller needs both word indices.
00:DB01   8  16   RTL
```

### 08:CC7F

Check eligibility for the first push probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP               ; Save caller status before selecting M8 and X16.
08:CC80   8   8   SEP #$20
08:CC82   8   8   REP #$10
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E      ; A set vehicle bit 6 bypasses this probe.
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E      ; A nonzero player-related byte at $0A3C also bypasses it.
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F
08:CC93   8  16   BEQ $08:CC9E      ; Ignore HP bit 7 and require a nonzero remainder.
08:CC95   8  16   LDX #$09D8
08:CC98   8  16   JSL $08D865       ; Compare the current descriptor with the player at $09D8. The shared test returns M8 and X16, using carry for inclusive overlap.
08:CC9C   8  16   BCS $08:CCA0      ; Only carry set reaches push resolution.
08:CC9E   8  16   PLP               ; Restore saved widths on this early exit.
```

### 08:CC9F

Return from a skipped or missed push.

```asm
; Source    M   X   Instruction       Interpretation
08:CC9F   8   8   RTL               ; The local caller still invokes the second test.
```

### 08:CCA0

Separate shallow vertical contact from the horizontal push.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA         ; Subtract saved player X from current X.
08:CCA9  16  16   STA $0008         ; Store that difference in scratch.
08:CCAC  16  16   LDA $0006         ; Read the inclusive vertical overlap. The rectangle service at $08:D949..D94C includes one extra unit.
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; An overlap below eight enters the vertical branch. An inclusive overlap of eight or more takes the side push.
```

### 08:CCDC

Record the rider and calculate the shallow top push.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002         ; Read the signed vertical separation result.
08:CCE2  16  16   BPL $08:CCFE      ; The nonnegative result takes the underside path and leaves the rider bit clear.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit 0 at actor +$2C using a word TSB. The adjacent byte is unchanged.
08:CCE9  16  16   LDX #$0004        ; Select top-contact bit 2 for the player.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7      ; Clamp the inclusive overlap to three.
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; Subtract the inclusive unit, then negate to move up by zero through two pixels.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21      ; Join the vertical push write before the second test.
```

### 08:CCFE

Test the local platform policy on underside contact.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; Bit 7 was set at $02:B8F3. It bypasses the intervening player-state branch for this actor.
```

### 08:CD14

Resolve the underside push or commit the top adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:CD14   8  16   REP #$20
08:CD16  16  16   LDA $0006
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21      ; Use at most three pixels for an underside push. This path keeps the inclusive unit.
08:CD1E  16  16   LDA #$0003
08:CD21  16  16   CLC
08:CD22  16  16   ADC $09E0         ; Add the signed displacement to player integer Y.
08:CD25  16  16   STA $09E0         ; Store the pushed position before the wall-side probe.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; Merge the contact bits into the player word at $0A04.
08:CD2C  16  16   PLP               ; Restore caller status. Horizontal contact also reaches this return.
```

### 08:CD2D

Return to the unconditional side test.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2D   8   8   RTL               ; The platform calls again with M8 and X8.
```

### 08:D651

Probe the updated rectangles independently and set the wall-side bits.

```asm
; Source    M   X   Instruction       Interpretation
08:D651   8   8   PHP               ; Save status before using word indices.
08:D652   8   8   REP #$10
08:D654   8  16   LDX #$09D8
08:D657   8  16   JSL $08D865       ; The same rectangle service returns carry clear if either descriptor is missing or the rectangles no longer overlap.
08:D65B   8  16   BCC $08:D671      ; On a miss leave player contact bits untouched.
08:D65D   8  16   LDA #$80
08:D65F   8  16   TSB $0A04         ; Set bit 7 of $0A04 to record contact.
08:D662   8  16   LDA #$40
08:D664   8  16   TSB $0A04         ; Initially set bit 6.
08:D667   8  16   LDY $0000
08:D66A   8  16   BPL $08:D671      ; A nonnegative horizontal result retains bit 6.
08:D66C   8  16   LDA #$40
08:D66E   8  16   TRB $0A04         ; A negative result clears bit 6. Equal centered X gives the negative overlap from $08:D8F5..D90F.
08:D671   8  16   PLP               ; Restore the caller widths.
```

### 08:D672

Return to the local rider test.

```asm
; Source    M   X   Instruction       Interpretation
08:D672   8   8   RTL               ; This helper did not write actor +$2C.
```

### 08:CD2E

Carry by the actual integer movement since the regular actor snapshot.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; Subtract saved actor X from current actor X, both 16-bit words.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD         ; Add this X delta to the player.
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Subtract saved actor Y from current actor Y.
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; Apply that Y delta after the previous push. In established solid motion the delta is -1.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP               ; Restore the saved status. The player fractional bytes have not been written.
```

### 08:CD4C

Return from rider displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:CD4C   8   8   RTL               ; Resume the actor height comparison.
```

### 00:CE73

Conditionally refresh the coordinates used as the previous player position.

```asm
; Source    M   X   Instruction       Interpretation
00:CE73   8   8   PHP
00:CE74   8   8   PHD
00:CE75   8   8   REP #$20          ; Select word accumulator and byte indices independently of the caller.
00:CE77  16   8   SEP #$10
00:CE79  16   8   LDX $1F2B
00:CE7C  16   8   BNE $00:CE8A      ; Nonzero $1F2B skips both coordinate snapshots.
00:CE7E  16   8   LDA $09DD
00:CE81  16   8   STA $09FA         ; Save the integer X used later at $02:B930 and $02:B93A.
00:CE84  16   8   LDA $09E0
00:CE87  16   8   STA $09FC         ; Also snapshot Y, although the crossing routine uses only X.
00:CE8A  16   8   SEP #$20
```

### 00:E26D

Publish a single pending actor pointer when the rise gate permits it.

```asm
; Source    M   X   Instruction       Interpretation
00:E26D   8   8   PHP
00:E26E   8   8   SEP #$30          ; Normalize both widths to eight.
00:E270   8   8   LDA $1F3A
00:E273   8   8   BNE $00:E289      ; When $1F3A is nonzero, skip the snapshots and pointer write without clearing a prior pointer.
00:E275   8   8   REP #$20
00:E277  16   8   LDA $1E9D
00:E27A  16   8   STA $1EBA         ; Save the current BG2 horizontal coordinate.
00:E27D  16   8   LDA $1EA0
00:E280  16   8   STA $1EBC         ; Save its paired vertical coordinate.
00:E283  16   8   TDC               ; Take the actor direct-page address, not a copy of its current coordinates.
00:E284  16   8   STA $1F42         ; Replace the word at $1F42. This is a single pointer, not a queue.
00:E287  16   8   SEP #$20
00:E289   8   8   PLP               ; Restore saved status on both paths.
```

### 00:E28A

Return through the actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:E28A   8   8   RTL               ; The parent used JML so this RTL unwinds the original bridge call.
```

### 00:CF21

Consume the pending anchor between the camera and background calls.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; Nonzero $1F2B skips the entire sequence, including consumption.
00:CF26   8   8   JSR $DDDC         ; Update the camera first.
00:CF29   8   8   JSR $D228         ; Resolve the pending pointer against that camera.
00:CF2C   8   8   JSR $DEDC         ; Continue to ordinary background processing.
```

### 00:D228

Resolve the pending actor address in low WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:D228   8   8   REP #$31          ; Use word registers and clear carry for the first addition.
00:D22A  16  16   LDX $1F42         ; Load the actor base from the single pending word.
00:D22D  16  16   BEQ $00:D24D      ; Skip zero. There is no ID or activity check before using a nonzero pointer.
00:D22F  16  16   LDA $0012,X       ; Read the horizontal offset from actor +$12.
00:D232  16  16   ADC $1E5D
00:D235  16  16   SEC
00:D236  16  16   SBC $0005,X
00:D239  16  16   STA $1E9D         ; Set BG2 X to foreground X plus 128 minus the current parent X, modulo 65536.
00:D23C  16  16   LDA $0014,X       ; Use the paired actor offset at +$14.
00:D23F  16  16   CLC
00:D240  16  16   ADC $1E60
00:D243  16  16   SEC
00:D244  16  16   SBC $0008,X
00:D247  16  16   STA $1EA0         ; Set BG2 Y to foreground Y plus 1392 minus the current parent Y, modulo 65536.
00:D24A  16  16   STZ $1F42         ; Consume the pointer exactly once.
00:D24D  16  16   SEP #$30          ; Return in M8 and X8.
00:D24F   8   8   RTS
```

### 00:DA02

Vertical-only integrator on the platform path.

```asm
; Source    M   X   Instruction       Interpretation
00:DA02   8   8   PHP
00:DA03   8   8   REP #$20          ; Keep the index width and use a word accumulator.
00:DA05  16   8   LDA $07
00:DA07  16   8   SEC
00:DA08  16   8   SBC $1C           ; Subtract $0100 from fraction and low integer Y together.
00:DA0A  16   8   STA $07           ; Store the low result, preserving the fractional byte for this speed.
00:DA0C  16   8   SEP #$20
00:DA0E   8   8   BIT $1D
00:DA10   8   8   BMI $00:DA1A      ; Negative velocities use a separate sign-extension branch. These actors initialize the high speed byte to $01.
00:DA12   8   8   LDA $09
00:DA14   8   8   SBC #$00          ; Propagate the low-word borrow into the high integer byte.
00:DA16   8   8   STA $09           ; Commit the upper byte, including a wrap at zero.
00:DA18   8   8   PLP               ; Restore caller status.
```

### 00:DA19

Return after positive upward motion.

```asm
; Source    M   X   Instruction       Interpretation
00:DA19   8   8   RTL               ; The selected actor entered with M8 and X8.
```

## Sources

- `docs/levels/x2-event-review.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GreenhousePlatform.cs`
- `XSharp.Tests/X2GreenhousePlatformTests.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The allocator writes the new child active byte, ID and selector, without assigning coordinates. The regular dispatcher copies prior slot X and Y into +$22 and +$24 before child initialization. On a first-call rider overlap, the native displacement therefore need not be (0, -1). GreenhousePlatform.ResolveContact always subtracts one extra Y pixel for a rider. No captured slot history proves that this case occurs on a normal route.
- The native push can return early on vehicle occupancy, a nonzero $0A3C or zero masked HP. The subsequent side test still runs and can report overlap if both descriptors are present. The host returns before both tests for some player states. Actual descriptor availability in those states was not established.
- Nonzero $1F2B skips both the previous-coordinate refresh and the normal anchor consumer. Host OnPreThink saves player X when a player is available. Equivalence during restricted passes, pending pointer lifetime, camera transitions and visible BG2 timing require a live comparison. This is static evidence only.
