# X2 — Sea Canthller gate timing and stage 03 foreground writes

On the X2 USA revision, active route opcode $02 at offsets $05 and $3D takes a gate number and an inclusive last cell. The controller advances the stream before waiting four updates per write. It opens gate 0 upwards with eight map-4 cells at x=296, y=1272 through 1160 and gate 1 leftwards with fourteen map-6 cells at y=1352, x=1112 through 904. The $5D request follows each write. The final write sets the next velocity before the same update integrates it. XSharp should keep the gate number, map selector and directory byte offset separate. The body fixture records gate 0 on logic ticks 74, 78, 82, 86, 90, 94, 98 and 102, with raw X velocity 256 on the last tick. This is a static decode plus an existing fixture check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sea Canthller body direct page | +$01 | 1 | Phase byte, value $02 selects active travel. | `07:D762`, `07:D804` |
| Sea Canthller body direct page | +$02 | 1 | Even operation offset. Value $02 dispatches the gate handler, independently of the phase field. | `07:D809`, `07:D817`, `07:D9CB`, `07:D9D7` |
| Sea Canthller body direct page | +$03 | 1 | Gate phase offsets $00, $02 and $04 select preparation, cell updates and motion. The caller also checks bit 7 for exit. | `07:D80B`, `07:D81C`, `07:D91A`, `07:D94E`, `07:D9B3`, `07:D9D9` |
| Sea Canthller body direct page | +$1A | 2 | Signed horizontal velocity, in units of 1/256 pixel per update. The last gate-0 write starts rightward travel. | `07:D927`, `07:D9A3`, `07:D9BB`, `07:D9BD` |
| Sea Canthller body direct page | +$1C | 2 | Signed native vertical velocity. Gate 1 sets $FF00. Subtracting that signed word adds one pixel per update to screen Y. | `07:D929`, `07:D9A8`, `07:D9BF`, `07:D9C1` |
| Sea Canthller body direct page | +$1F | 1 | Unscaled gate number. Zero displaces Y and the other opening command displaces X. Double it to obtain the map selector. | `07:D939`, `07:D969`, `07:D993`, `07:D998`, `07:D9C3`, `07:D9DD` |
| Sea Canthller body direct page | +$33 | 1 | Countdown in active body updates. Four per cell, then 192 or 80 for post-gate movement. | `07:D94A`, `07:D951`, `07:D98C`, `07:D9AF`, `07:D9B6` |
| Sea Canthller body direct page | +$34 | 1 | Inclusive descending cell index, $07 or $0D initially. Decrementing zero to $FF starts motion in the same update. | `07:D934`, `07:D958`, `07:D98E` |
| Sea Canthller body direct page | +$35 | 2 | Byte offset from $06:CB7D. Advances by three during preparation, before any map changes. | `07:D92F`, `07:D944`, `07:D9D2` |
| Sea Canthller body direct page | +$3B | 1 | Attack command. The gate routine suppresses the value produced by the earlier attack update on every gate tick. | `07:D918` |
| Route record in $06:CB7D + cursor | +$01 | 1 | Gate number $00 at command $06:CB82 and $01 at command $06:CBBA. | `07:D936` |
| Route record in $06:CB7D + cursor | +$02 | 1 | Last cell index, 7 and 13 respectively. Both records are three bytes including opcode $02. | `07:D931` |
| Motion record in $06:CB66 + 5 * gate number | +$00 | 2 | Signed X velocity word. The two opening records supply $0100 and $0000. | `07:D9A0` |
| Motion record in $06:CB66 + 5 * gate number | +$02 | 2 | Signed Y velocity word. The two opening records supply $0000 and $FF00. | `07:D9A5` |
| Motion record in $06:CB66 + 5 * gate number | +$04 | 1 | Post-write movement duration in updates, $C0 or $50. | `07:D9AC` |
| WRAM mirror | $1FAD | 1 | Stage ID. The decoder masks away the upper byte and doubles the ID to address a relative directory word. | `2A:A826`, `2A:A829`, `2A:A82C` |
| Stage directory at $04:DE24 | +$06 | 2 | Stage 03 relative byte offset $0060. Add this to the directory base and then add two bytes per selector. | `2A:A82F`, `2A:A833` |
| Map helper direct page $0000 | +$2C | 2 | Horizontal displacement in pixels. Set before the helper changes the direct page, read with D zero. | `07:D961`, `07:D971`, `07:D97A`, `2A:A896` |
| Map helper direct page $0000 | +$2E | 2 | Vertical displacement in pixels. Set explicitly to zero for the second gate. | `07:D964`, `07:D974`, `2A:A89F` |
| Map helper direct page $0000 | +$20 | 2 | Absolute recipe address within data bank $04. Also the origin of the relative map data offsets. | `2A:A836`, `2A:A847`, `2A:A873`, `2A:A8A8` |
| Bank $04 gate recipe | +$00 | 1 | Header with bit 0 set for foreground. | `2A:A847`, `2A:A84E`, `2A:A84F` |
| Bank $04 gate recipe | +$01 | 1 | Control $83 or $82. Bit 0 selects the axis and bits 1 through 6 encode a one-cell strip. A zero low seven-bit value at +$08 ends the recipe. | `2A:A873`, `2A:A875`, `2A:A878`, `2A:A87A`, `2A:A88F` |
| Bank $04 gate recipe | +$02 | 2 | Unsigned base X in pixels, 296 for gate 0 or 904 for gate 1. | `2A:A893` |
| Bank $04 gate recipe | +$04 | 2 | Unsigned base Y in pixels, 1160 for gate 0 or 1352 for gate 1. | `2A:A89C` |
| Bank $04 gate recipe | +$06 | 2 | Offset relative to the recipe header. $0075 at $04:E296 resolves to $04:E305. $0067 at $04:E2A8 resolves to $04:E309. | `2A:A8A5`, `2A:A8A8` |
| Map helper direct page $0000 | +$24 | 2 | Constructed map pointer in bank $04. Advance by two after each cell. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB`, `2A:A8CD` |
| Map helper direct page $0000 | +$00 | 2 | Computed X coordinate in pixels, later used for local column and scene column. | `2A:A898`, `08:CC4E`, `08:CC5E` |
| Map helper direct page $0000 | +$02 | 2 | Computed Y coordinate in pixels, later used for local row and scene row. | `2A:A8A1`, `08:CC46`, `08:CC66` |
| Map helper direct page $0000 | +$10 | 3 | Long foreground layout pointer $7E:E800. The bank is set by a word write which also zeros the following byte. | `08:CC3F`, `08:CC44`, `08:CC72` |
| Map helper direct page $0000 | +$06 | 2 | Byte offset within a scene. A scene has 16 rows of 16 little-endian cell words. | `08:CC5C`, `08:CC7B` |
| WRAM foreground scene data | $7E:2800 + X | 2 | Map ID word, 4 or 6 here. The byte offset X uses the runtime layout ID times $0200 plus the within-scene offset, with 16-bit arithmetic. | `08:CC7B`, `2A:A8C1`, `2A:A8C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D769` | `0E D8` | `07` | `07:D80E` | `07:D764` | Active body phase at byte offset $02 of the program-bank phase table. |
| `07:D84C` | `18 D9` | `07` | `07:D918` | `07:D819` | Gate command $02 in the seven-entry active operation table at $07:D84A. |
| `07:D91F` | `25 D9` | `07` | `07:D925` | `07:D91C` | Gate substate $00 prepares the three-byte record. |
| `07:D921` | `51 D9` | `07` | `07:D951` | `07:D91C` | Gate substate $02 waits and writes a single cell when due. |
| `07:D923` | `B6 D9` | `07` | `07:D9B6` | `07:D91C` | Gate substate $04 counts down motion before resuming the route. |
| `07:D93E` | `DD DC 08` | encoded | `08:DCDD` | `07:D93D` | First-gate setup with the 16-bit route index live. |
| `07:D981` | `11 A8 2A` | encoded | `2A:A811` | `07:D980` | Common map decoder called with an already doubled gate number. |
| `07:D987` | `1E 85 00` | encoded | `00:851E` | `07:D986` | Body-relative request for command $5D after every gate write. |
| `07:D9E2` | `02 DD 08` | encoded | `08:DD02` | `07:D9E1` | First-gate release after the motion countdown. |
| `04:DE84` | `90 E2` | `04` | `04:E290` | `2A:A833` | Stage 03 selector 0 in a directory of two-byte recipe addresses. Data bank $04 is installed at $2A:A81F. |
| `04:DE88` | `A2 E2` | `04` | `04:E2A2` | `2A:A833` | Stage 03 selector 2, four bytes past the first recipe pointer. The intervening selector 1 is skipped. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Foreground coordinate lookup with both widths set to 16 bits. |
| `08:CC29` | `3C CC` | `08` | `08:CC3C` | `08:CC28` | Select the foreground layout pointer and run the common pixel calculation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D762

Select the body phase using even offsets in program bank $07.

```asm
; Source    M   X   Instruction       Interpretation
07:D762   8   8   LDX $01           ; Load the phase byte. Active phase $02 uses the entry at $07:D769.
07:D764   8   8   JMP ($D767,X)     ; Jump through the phase table. The active path enters at $07:D80E.
```

### 07:D800

Finish initialization in 8-bit accumulator and index mode.

```asm
; Source    M   X   Instruction       Interpretation
07:D800  16  16   SEP #$30          ; SEP forces both registers to byte mode after word initialization.
07:D802   8   8   LDA #$02
07:D804   8   8   STA $01           ; Select phase $02.
07:D806   8   8   LDA $CB7D         ; Read the first stream opcode using the route data bank, assumed $06 from the matched receipt.
07:D809   8   8   STA $02           ; Initialize the current operation.
07:D80B   8   8   STZ $03           ; Prepare substate zero.
07:D80D   8   8   RTL
```

### 07:D80E

Call the active route operation before the velocity integrator.

```asm
; Source    M   X   Instruction       Interpretation
07:D80E   8   8   LDA $3F           ; Read the surviving-part count in the body direct page.
07:D810   8   8   BEQ $07:D833      ; Zero enters teardown before the command can run.
07:D812   8   8   BMI $07:D833      ; A negative byte also exits through $07:D833.
07:D814   8   8   JSR $DB13         ; Update the attack command first. The gate routine clears it again.
07:D817   8   8   LDX $02           ; Use the current operation as an even byte offset.
07:D819   8   8   JSR ($D84A,X)     ; Table $07:D84A has seven words. Offset $02 calls $07:D918.
07:D81C   8   8   LDA $03
07:D81E   8   8   BMI $07:D833      ; A negative substate requests teardown instead of movement.
07:D820   8   8   JSR $DB87         ; Update the next movement magnitude.
07:D823   8   8   JSL $00D9AF       ; Integrate current velocity, including a new value set on the last gate write.
07:D827   8   8   LDA #$01
07:D829   8   8   STA $0E           ; Store $01 in the body before the final helper calls.
07:D82B   8   8   JSL $08D79A       ; Continue with the body update after motion.
07:D82F   8   8   JML $08D752       ; Tail transfer to the common handler.
```

### 07:D918

Dispatch the three gate substates from route opcode $02.

```asm
; Source    M   X   Instruction       Interpretation
07:D918   8   8   STZ $3B           ; Clear the attack command every invocation, including timer-only updates.
07:D91A   8   8   LDX $03           ; Read the substate as a byte offset, $00, $02 or $04.
07:D91C   8   8   JMP ($D91F,X)     ; Jump through three program-bank words. Each handler returns to the caller of $07:D819.
```

### 07:D925

Read the three-byte route record and advance the cursor before opening.

```asm
; Source    M   X   Instruction       Interpretation
07:D925   8   8   REP #$20
07:D927  16   8   STZ $1A           ; Zero both bytes of X velocity.
07:D929  16   8   STZ $1C           ; Zero both bytes of Y velocity.
07:D92B  16   8   SEP #$20
07:D92D   8   8   REP #$10          ; Use 16-bit indexes for the route cursor while loading byte fields.
07:D92F   8  16   LDX $35           ; Read the offset from $06:CB7D. Entries at $05 and $3D are the two opening commands.
07:D931   8  16   LDA $CB7F,X       ; Record byte 2 is $07 or $0D, the inclusive last cell.
07:D934   8  16   STA $34           ; Keep the current cell separately from the route cursor.
07:D936   8  16   LDA $CB7E,X       ; Record byte 1 selects gate 0 or 1.
07:D939   8  16   STA $1F           ; Save the unscaled gate number for the offset axis and motion table.
07:D93B   8  16   BNE $07:D941      ; Only zero invokes the first-gate setup helper.
07:D93D   8  16   JSL $08DCDD       ; Call with 16-bit indexes. The helper does not change X.
07:D941   8  16   INX
07:D942   8  16   INX
07:D943   8  16   INX
07:D944   8  16   STX $35           ; Commit cursor + 3 now, giving $0008 or $0040 before the first wait.
07:D946   8  16   SEP #$10          ; Return to byte indexes.
07:D948   8   8   LDA #$04
07:D94A   8   8   STA $33           ; Wait four active updates before the first write.
07:D94C   8   8   LDA #$02
07:D94E   8   8   STA $03           ; Select substate $02.
07:D950   8   8   RTS
```

### 07:D951

Count down to the next cell.

```asm
; Source    M   X   Instruction       Interpretation
07:D951   8   8   DEC $33           ; Decrement the byte timer once per gate invocation.
07:D953   8   8   BEQ $07:D956      ; Branch to the write at $07:D956 when the counter reaches zero.
07:D955   8   8   RTS               ; Return without a map or cue on intermediate ticks.
```

### 07:D956

Convert the cell into pixel offsets and request one map change and one cue.

```asm
; Source    M   X   Instruction       Interpretation
07:D956   8   8   REP #$20
07:D958  16   8   LDA $34           ; The word includes the neighboring cursor byte at +$35. The shift and mask remove it.
07:D95A  16   8   ASL A
07:D95B  16   8   ASL A
07:D95C  16   8   ASL A
07:D95D  16   8   ASL A
07:D95E  16   8   AND #$00FF        ; Retain (cell * 16) & $FF, so only the low nibble of the cell contributes.
07:D961  16   8   STA $002C         ; Default to a horizontal displacement.
07:D964  16   8   STZ $002E         ; Set the Y displacement to zero.
07:D967  16   8   SEP #$20
07:D969   8   8   LDA $1F
07:D96B   8   8   CMP #$01
07:D96D   8   8   BCS $07:D97F      ; Gate numbers at least 1 keep the horizontal displacement.
07:D96F   8   8   REP #$10
07:D971   8  16   LDX $002C
07:D974   8  16   STX $002E         ; Gate 0 copies the displacement into the Y word.
07:D977   8  16   LDY #$0000
07:D97A   8  16   STY $002C         ; Gate 0 also clears the X word. A still holds the gate number.
07:D97D   8  16   SEP #$10
07:D97F   8   8   ASL A             ; Double the gate number, selecting even directory entries 0 and 2. The decoder scales this again for word indexing.
07:D980   8   8   JSL $2AA811       ; Read the stage recipe and write the map cell before requesting the cue.
07:D984   8   8   LDA #$5D
07:D986   8   8   JSL $00851E       ; Request $5D at the body. This is a command, with no assumption about audible output.
07:D98A   8   8   LDA #$04
07:D98C   8   8   STA $33           ; Reload four ticks. A terminal cell replaces this with a motion duration.
07:D98E   8   8   DEC $34           ; Count from the supplied last cell through zero inclusive.
07:D990   8   8   BMI $07:D993      ; Negative after decrement enters motion setup immediately.
07:D992   8   8   RTS               ; Return while more cells remain.
```

### 07:D993

Load post-gate motion from a five-byte record during the final write.

```asm
; Source    M   X   Instruction       Interpretation
07:D993   8   8   LDA $1F
07:D995   8   8   ASL A
07:D996   8   8   ASL A
07:D997   8   8   CLC
07:D998   8   8   ADC $1F           ; Compute 5 times the original gate number, independent of the doubled recipe selector.
07:D99A   8   8   REP #$20
07:D99C  16   8   AND #$00FF        ; Clear the previous high accumulator byte before the table lookup.
07:D99F  16   8   TAX
07:D9A0  16   8   LDA $CB66,X       ; Read signed 8.8 X velocity from $06:CB66 + 5*g.
07:D9A3  16   8   STA $1A           ; Gate 0 sets +$0100 and gate 1 sets zero.
07:D9A5  16   8   LDA $CB68,X       ; Read signed 8.8 Y velocity from the next word.
07:D9A8  16   8   STA $1C           ; Gate 0 sets zero. Gate 1 sets $FF00, which moves the actor down when subtracted from Y.
07:D9AA  16   8   SEP #$20
07:D9AC   8   8   LDA $CB6A,X       ; The duration byte is $C0 for gate 0 and $50 for gate 1.
07:D9AF   8   8   STA $33           ; Start the motion countdown immediately.
07:D9B1   8   8   LDA #$04
07:D9B3   8   8   STA $03           ; Select substate $04.
07:D9B5   8   8   RTS
```

### 07:D9B6

Count down the movement interval.

```asm
; Source    M   X   Instruction       Interpretation
07:D9B6   8   8   DEC $33           ; The first decrement occurs on the update after the final map write.
07:D9B8   8   8   BEQ $07:D9BB      ; On zero, clear velocity before the active caller integrates movement again.
07:D9BA   8   8   RTS
```

### 07:D9BB

Stop movement and check the special gate branch.

```asm
; Source    M   X   Instruction       Interpretation
07:D9BB   8   8   STZ $1A           ; Clear the X low byte.
07:D9BD   8   8   STZ $1B           ; Clear the X high byte.
07:D9BF   8   8   STZ $1C           ; Clear the Y low byte.
07:D9C1   8   8   STZ $1D           ; Clear the Y high byte.
07:D9C3   8   8   LDA $1F
07:D9C5   8   8   CMP #$02
07:D9C7   8   8   BNE $07:D9D0      ; Both opening records branch to the ordinary resume path. Gate number 2 would take the special path.
07:D9C9   8   8   LDA #$0A
07:D9CB   8   8   STA $02           ; Force command $0A in the special path.
07:D9CD   8   8   STZ $03           ; Reset its substate.
07:D9CF   8   8   RTS
```

### 07:D9D0

Resume from the previously advanced route cursor.

```asm
; Source    M   X   Instruction       Interpretation
07:D9D0   8   8   REP #$10
07:D9D2   8  16   LDX $35           ; Reload the 16-bit next-command offset.
07:D9D4   8  16   LDA $CB7D,X       ; Read the opcode at the new offset. Both opening records lead to waypoints.
07:D9D7   8  16   STA $02           ; Store the operation for the next active update.
07:D9D9   8  16   STZ $03           ; Select its initial substate.
07:D9DB   8  16   SEP #$10
07:D9DD   8   8   LDA $1F
07:D9DF   8   8   BNE $07:D9E8      ; Gate 1 skips the paired cleanup.
07:D9E1   8   8   JSL $08DD02       ; Gate 0 invokes the matching release helper.
07:D9E5   8   8   STZ $1F5C         ; Clear the shared byte at $1F5C after the release.
07:D9E8   8   8   RTS
```

### 2A:A811

Resolve the foreground recipe from the stage directory and the caller's selector.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Preserve caller flags for the return to the gate routine.
2A:A812   8   8   SEP #$30          ; Force byte widths before clearing the hidden accumulator byte and doubling the selector.
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Convert selector 0 or 2 to byte offset 0 or 4.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Save the body direct page.
2A:A81B   8   8   PHB               ; Save the route data bank.
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Install data bank $04 for the directory, recipe and map words.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Install direct page zero so +$2C and +$2E name global displacement words.
2A:A824   8   8   REP #$31          ; Use word widths and clear carry. The subsequent masked stage shift also leaves carry clear.
2A:A826  16  16   LDA $1FAD         ; Read the stage and adjacent byte, retaining just the low stage byte.
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; Index the first directory in words. Stage 03 contributes $0006.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the stage-relative offset at $04:DE2A ($0060) to the selector byte offset in A.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the absolute recipe address from $04:DE84 or $04:DE88 for the two active gates.
2A:A836  16  16   STA $20           ; Store its low word. The pointer reads use the installed data bank.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Seed the first layer parameter with $5000.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Copy the word at $09C5 as its companion parameter.
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Read header and first control together. Both gate records have low byte $01.
2A:A849  16  16   BNE $2A:A84E      ; A nonzero word continues to the layer test.
2A:A84B  16  16   JMP $A8EB         ; An empty word takes the common return.
```

### 2A:A84E

Select the foreground path for a header with bit 0 set.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A             ; Shift the header bit into carry.
2A:A84F  16  16   BCS $2A:A860      ; Both opening records branch with X still zero, skipping the alternate layer.
```

### 2A:A860

Decode each strip, combine its coordinates with the caller's offsets and resolve its map source.

```asm
; Source    M   X   Instruction       Interpretation
2A:A860  16  16   STX $28           ; Save the foreground layer offset, zero for these writes.
2A:A862  16  16   LDY #$0001        ; The first strip starts one byte after the header.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Reset the per-strip first-cell latch.
2A:A86A  16  16   STZ $1FE0         ; Reset the count tested at the end of the strip.
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Default to updating the X coordinate.
2A:A873  16  16   LDA ($20),Y       ; Read the control byte and its neighbor as a word.
2A:A875  16  16   AND #$007F        ; Ignore bit 7 and the neighbor for the length and axis tests.
2A:A878  16  16   BEQ $2A:A8EB      ; Zero ends the strip list. Both recipes terminate at +8.
2A:A87A  16  16   LSR A             ; Bits 1 through 6 give the cell count. Bit 0 selects the increment axis.
2A:A87B  16  16   BCC $2A:A886      ; Gate 1 control $82 keeps the horizontal path. Gate 0 control $83 takes the vertical path. Each supplies one cell.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6
2A:A883  16  16   INC $1FE6         ; The two increments select coordinate word +$02 for vertical strips.
2A:A886  16  16   STX $08           ; Store the direction-dependent parameter $0001 or $0020.
2A:A888  16  16   STA $0A           ; Keep one cell for either opening recipe.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Save bits 7 and 0 separately for downstream processing.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y       ; Read the strip X base, 296 or 904.
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add the displacement set in the body routine.
2A:A898  16  16   STA $00           ; Store the resulting X pixel coordinate.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y       ; Read the strip Y base, 1160 or 1352.
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add its Y displacement independently.
2A:A8A1  16  16   STA $02           ; Store the resulting Y pixel coordinate.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y       ; Read the relative map offset at recipe +6, $0075 or $0067.
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the recipe base within data bank $04. The resulting addresses are $04:E305 and $04:E309.
2A:A8AA  16  16   STA $24           ; Store the calculated map pointer, separate from the recipe pointer.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Save the cursor of the next control byte across coordinate lookup.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; A nonzero layer offset would take the alternate helper. Gate recipes stay on the foreground path.
2A:A8B3  16  16   JSL $08CC28       ; Convert the pixel pair to a foreground map byte offset.
2A:A8B7  16  16   BRA $2A:A8BD      ; Skip the alternate layer helper.
```

### 2A:A8BD

Commit the map word to WRAM before any per-cell display helper.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY               ; Recover the next strip position.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Apply the layer bias to the coordinate result, zero on the foreground path.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Dereference the calculated map pointer in bank $04, obtaining $0004 or $0006.
2A:A8C4  16  16   STA $7E2800,X     ; Write the foreground word at $7E:2800 plus the resolved byte index.
2A:A8C8  16  16   JSR $A8EF         ; Call the per-cell helper after the WRAM write. Its result cannot skip that write.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24           ; Advance the map source by a word across the two increments.
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Select which coordinate to advance, 0 for X or 2 for Y.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Store the selected coordinate plus 16 pixels.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A           ; Decrement the strip length.
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat for a longer strip. Each gate call consumes exactly one cell.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; Skip the trailing helper if the strip count stayed zero.
2A:A8E5  16  16   JSR $A95A         ; Run the trailing helper conditionally.
2A:A8E8  16  16   JMP $A867         ; Read the next seven-byte strip or its terminator.
```

### 2A:A8EB

Restore the body context after the terminator.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore the route data bank.
2A:A8EC  16  16   PLD               ; Restore the body direct page.
2A:A8ED  16  16   PLP               ; Restore the saved width flags, both byte-sized at the gate caller.
```

### 2A:A8EE

Return to the body with the saved widths.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Resume at $07:D984 for the opening cue.
```

### 08:CC28

Enter the foreground address calculation with word registers.

```asm
; Source    M   X   Instruction       Interpretation
08:CC28  16  16   JSR $CC3C         ; Start the foreground layout lookup.
08:CC2B  16  16   RTL               ; Return the byte offset in A as well as X.
```

### 08:CC3C

Convert pixels to a word-aligned byte offset using the stage layout in WRAM.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10           ; Low word of the foreground layout base.
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Set its bank byte to $7E via a word store.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; The local Y cell row contributes (Y & $F0) << 1, a 32-byte row stride.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE        ; The local X cell column contributes ((X & $FF) >> 3) & $FE.
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Save the sum, the byte offset within a 16 by 16 cell scene.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F        ; Mask the high X byte to a five-bit scene column.
08:CC64  16  16   STA $04           ; Reuse scratch +$04 for the scene column.
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00        ; Select the five-bit scene row and shift it down three places for a 32-column layout.
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04           ; Add the scene column. Gate 0 uses layout index $81. Gate 1 crosses from $A4 to $A3.
08:CC71  16  16   TAY
08:CC72  16  16   LDA [$10],Y       ; Read the layout word at $7E:E800 plus the scene index.
08:CC74  16  16   AND #$00FF        ; Only the low byte supplies the scene ID.
08:CC77  16  16   TAY
08:CC78  16  16   XBA
08:CC79  16  16   ASL A             ; After XBA the shift multiplies the ID by $0200 in a 16-bit accumulator.
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06           ; Add the within-scene byte offset. The actual scene ID depends on loaded WRAM.
08:CC7D  16  16   TAX               ; Return the result in X and A.
08:CC7E  16  16   RTS
```

## Sources

- `docs/enemies/native/sea-canthller-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `MegaEDXCore/MegaEDX/Mmx2SeaCanthllerGateMaps.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `XSharp.Tests/Fixtures/Enemies/sea-canthller-body.csv`

## Open questions

- The stream and motion reads assume data bank $06, consistent with the pinned receipt and the two gate records. The outer bank setup and the general actor scheduler are outside these blocks. The startup SEP, byte operands and local REP/SEP pairs support 8-bit actor entry widths.
- The special gate number 2 path exists in code. Neither opening record selects it. The early-exit restoration sequence and the final silent write use a separate exit handler and are outside this review.
- The loaded scene IDs at $7E:E881, $7E:E8A4 and $7E:E8A3 determine the final WRAM addresses. These were not sampled. The conditional display helpers, actual screen updates, cue playback and full-scene timing have not been validated here.
