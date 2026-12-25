# X3 — Unplaced three-cell gate and checkpoint changes

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 2 directory at $80:F6CF uses the word at $80:F6D3 for ID $02, selecting $80:F71F and the ROM handler at $32:F1E0. None of the 673 type 2 placements across 15 stage streams use this ID. The 14 primary packages and the alternate stage 14 list in X3/11.xlevel matched the ROM type 2 IDs, subtypes and coordinates in order and the inventory hashes. If invoked, the initial state compares the checkpoint selector with an unsigned threshold. At or above it, the controller requests a left camera limit and rearms the event. Below it, all 15 primary enemy slots must be clear before the countdown starts. The next three states replace a vertical column of metatiles after 60, 10 and 10 visits. The last write requests a right camera limit and may set a checkpoint. This path retires without rearming. The slot reuses its own source-link word for a table cursor.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 direct page, $1D18 + $10 times slot index | +$01 | 1 | Even state byte used directly as a table offset. Initial 0 waits for the checkpoint or pool condition. Values 2, 4 and 6 select the three timed writes. | `32:F1E0`, `32:F237`, `32:F26F`, `32:F2A7` |
| Type 2 direct page, $1D18 + $10 times slot index | +$03 | 1 | Eight-bit predecrement counter. Durations are 60, 10 and 10 handler visits after initialization. The three writes occur on visits 60, 70 and 80 counted from the next visit. | `32:F233`, `32:F23A`, `32:F26B`, `32:F272`, `32:F2A3`, `32:F2AA` |
| Type 2 direct page, $1D18 + $10 times slot index | +$05 | 2 | Integer X in pixels. It determines the left limit on the early path and stays unchanged through all three map writes. | `32:F1F9`, `32:F249`, `32:F281`, `32:F2C6` |
| Type 2 direct page, $1D18 + $10 times slot index | +$08 | 2 | Integer Y in pixels. Advanced by 16 after staging each of the first two writes, giving a total displacement of 32. | `32:F24E`, `32:F257`, `32:F286`, `32:F28F`, `32:F2CB` |
| Type 2 direct page, $1D18 + $10 times slot index | +$0B | 1 | Unsigned subtype. The same index selects a six-byte map row, a word right limit and a byte checkpoint threshold. No subtype mask narrows it below eight bits. | `32:F1ED`, `32:F21E`, `32:F2B4`, `32:F2DA` |
| Type 2 direct page, $1D18 + $10 times slot index | +$0C | 2 | Initially the WRAM event marker link for a streamed event. After the room clears it becomes a bank-relative map cursor, advancing one word per intermediate write. The terminal path avoids the marker-clearing service. | `32:F205`, `32:F224`, `32:F22D`, `32:F244`, `32:F25D`, `32:F27C`, `32:F295`, `32:F2C1`, `32:F2E4` |
| Low WRAM | $1FB5 | 1 | Checkpoint selector. Initially compared as unsigned. On final expiry an update is suppressed only by the sign bit of the table byte. | `32:F1EF`, `32:F1F2`, `32:F2DF`, `32:F2E1` |
| Low WRAM | $1E6E | 2 | Requested left camera bound in pixels, calculated as (event X + 16) AND $FFF0 with sixteen-bit addition. | `32:F1FC`, `32:F1FF`, `32:F202` |
| Low WRAM | $1E70 | 2 | Requested right camera bound in pixels. Copied from the word table, without adding the viewport width here. | `32:F2BB`, `32:F2BE` |
| Primary enemy pool at $0D18 + $40 times index | +$00 | 2 | Each of the fifteen slot header words must be zero on one qualifying visit. The code checks neither distance nor health. No search of the secondary pool occurs in this gate. | `32:F20B`, `32:F20E`, `32:F211`, `32:F215`, `32:F219` |
| Program bank $32 | $F1E5 | 8 | Four little-endian code offsets in order for states 0, 2, 4 and 6. An odd or larger state has no local guard. | `32:F1E0`, `32:F1E2` |
| Inherited data bank, reviewed as $06 | $DF31 | 42 | Seven adjacent six-byte rows, each containing three little-endian foreground map IDs in top, middle, bottom order. The cursor is $DF31 + 6 times subtype. Seven rows end exactly at the right-limit table. Subtypes 2 and 4 share their three map IDs but differ in right bound and checkpoint. | `32:F227`, `32:F22A`, `32:F22D`, `32:F244`, `32:F27C`, `32:F2C1` |
| Inherited data bank, reviewed as $06 | $DF5B | 14 | Seven little-endian right limits for subtypes 0 through 6 in order, in integer pixels. The words are $0D00, $1400, $0200, $0400, $0600, $0A00 and $1000. | `32:F2B9`, `32:F2BB`, `32:F2BE` |
| Inherited data bank, reviewed as $06 | $DF69 | 7 | Thresholds for subtypes 0 through 6 are 1, $FF, 1, 2, 3, 4 and 5. The $FF byte acts as a large unsigned threshold first, then as a negative value preventing the final checkpoint assignment. | `32:F1F2`, `32:F1F5`, `32:F2DC`, `32:F2DF` |
| Absolute low WRAM scratch | $0000 | 2 | Map X coordinate shared by the WRAM writer and the subsequent display update. | `32:F24B`, `32:F283`, `32:F2C8` |
| Absolute low WRAM scratch | $0002 | 2 | Map Y coordinate staged before incrementing the slot position. | `32:F250`, `32:F288`, `32:F2CD` |
| Absolute low WRAM scratch | $0008 | 2 | Foreground map ID passed to $04:BEC0. The derived WRAM location is relative to $7E:2800, using the layout index at $7E:E800 and the cell within a 256-pixel region. | `32:F246`, `32:F27E`, `32:F2C3`, `32:F261`, `32:F299`, `32:F2D2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F720` | `E0 F1 32` | encoded | `32:F1E0` | `80:F71F` | ID $02 long-call operand. The veneer returns via $80:F723 after the handler or a tail-called retirement service returns. |
| `32:F1E5` | `ED F1` | `32` | `32:F1ED` | `32:F1E2` | State 0 selects checkpoint and empty-pool checks through a two-byte program-bank word. |
| `32:F1E7` | `3A F2` | `32` | `32:F23A` | `32:F1E2` | State 2 selects top write through a two-byte program-bank word. |
| `32:F1E9` | `72 F2` | `32` | `32:F272` | `32:F1E2` | State 4 selects middle write through a two-byte program-bank word. |
| `32:F1EB` | `AA F2` | `32` | `32:F2AA` | `32:F1E2` | State 6 selects bottom write and retirement through a two-byte program-bank word. |
| `32:F206` | `17 D9 02` | encoded | `02:D917` | `32:F205` | Tail jump to clear the linked marker if present, then retire the slot. |
| `32:F23F` | `E0 D6 04` | encoded | `04:D6E0` | `32:F23E` | Attempt a secondary slot at the top cell before the map change. The service restores caller status even if allocation fails. |
| `32:F277` | `E0 D6 04` | encoded | `04:D6E0` | `32:F276` | Attempt a secondary slot at the middle cell before the map change. The service restores caller status even if allocation fails. |
| `32:F2AF` | `E0 D6 04` | encoded | `04:D6E0` | `32:F2AE` | Attempt a secondary slot at the bottom cell before the map change. The service restores caller status even if allocation fails. |
| `32:F262` | `C0 BE 04` | encoded | `04:BEC0` | `32:F261` | Write the top foreground cell to WRAM via the staged coordinates and map word. |
| `32:F266` | `6C BB 00` | encoded | `00:BB6C` | `32:F265` | For the top cell, the refresh helper queues two rows only if the wrapped camera deltas plus 16 fall below 288 horizontally and 256 vertically. |
| `32:F29A` | `C0 BE 04` | encoded | `04:BEC0` | `32:F299` | Write the middle foreground cell to WRAM via the staged coordinates and map word. |
| `32:F29E` | `6C BB 00` | encoded | `00:BB6C` | `32:F29D` | For the middle cell, the refresh helper queues two rows only if the wrapped camera deltas plus 16 fall below 288 horizontally and 256 vertically. |
| `32:F2D3` | `C0 BE 04` | encoded | `04:BEC0` | `32:F2D2` | Write the bottom foreground cell to WRAM via the staged coordinates and map word. |
| `32:F2D7` | `6C BB 00` | encoded | `00:BB6C` | `32:F2D6` | For the bottom cell, the refresh helper queues two rows only if the wrapped camera deltas plus 16 fall below 288 horizontally and 256 vertically. |
| `32:F2E5` | `28 D9 02` | encoded | `02:D928` | `32:F2E4` | Slot-only retirement. This entry never dereferences the repurposed link. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F71F

Enter the bank-$32 gate handler and return to the slot loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F71F   8   8   JSL $32F1E0       ; ID $02 gives byte offset four. The program-bank word at $80:F6D3 is $F71F. The type 2 loop sets byte widths before each occupied slot dispatch and places the 16-byte slot base in D.
80:F723   8   8   RTS               ; RTS returns from the outer indexed JSR. The busy return from state zero can retain word widths. The caller widens A for slot advance and resets both widths before the next slot test.
```

### 32:F1E0

Select a state by its byte offset.

```asm
; Source    M   X   Instruction       Interpretation
32:F1E0   8   8   LDX $01           ; Load the state from slot +1 as an eight-bit index.
32:F1E2   8   8   JMP ($F1E5,X)     ; Read a little-endian word in program bank $32. The four paths use offsets 0, 2, 4 and 6. There is no local bounds check.
```

### 32:F1ED

Handle a checkpoint already at or beyond the gate threshold.

```asm
; Source    M   X   Instruction       Interpretation
32:F1ED   8   8   LDX $0B           ; Use all eight subtype bits as the index.
32:F1EF   8   8   LDA $1FB5         ; Load the current checkpoint selector as a byte.
32:F1F2   8   8   CMP $DF69,X       ; Compare without sign extension to the threshold byte in the inherited data bank.
32:F1F5   8   8   BCC $32:F209      ; If the current selector is below the threshold, try the empty-pool wait. A threshold of $FF takes that path for every selector below $FF.
32:F1F7   8   8   REP #$20          ; Select a word accumulator for the position calculation.
32:F1F9  16   8   LDA $05           ; Read the integer X position.
32:F1FB  16   8   CLC
32:F1FC  16   8   ADC #$0010        ; Add 16 pixels with word wraparound.
32:F1FF  16   8   AND #$FFF0        ; Clear the low nibble. Aligned X advances a full cell instead of remaining unchanged.
32:F202  16   8   STA $1E6E         ; Request the next 16-pixel boundary as the left camera limit.
32:F205  16   8   JML $02D917       ; Tail-call the rearming service while +$0C still points at the WRAM row. A null source suppresses its marker write.
```

### 32:F209

Wait for the entire enemy pool to clear, then repurpose the source link.

```asm
; Source    M   X   Instruction       Interpretation
32:F209   8   8   REP #$30          ; Use word A and word indices before scanning the low WRAM mirror.
32:F20B  16  16   LDX #$0D18        ; Begin at the first of fifteen 64-byte slots.
32:F20E  16  16   LDA $0000,X       ; Test the complete first word, including the byte following the occupancy flag.
32:F211  16  16   BNE $32:F239      ; Any nonzero word returns directly through $F239. State, timer and source link are unchanged. This path bypasses SEP and returns with A16 and X16.
32:F213  16  16   TXA
32:F214  16  16   CLC
32:F215  16  16   ADC #$0040        ; Add the $40-byte stride.
32:F218  16  16   TAX
32:F219  16  16   CMP #$10D8        ; After slot $1098 the next address is the exclusive limit $10D8.
32:F21C  16  16   BCC $32:F20E      ; Keep checking while the address is below the limit.
32:F21E  16  16   LDA $0B
32:F220  16  16   AND #$00FF        ; Retain only the unsigned subtype byte. The overlapping high byte belongs to the old source link.
32:F223  16  16   ASL A
32:F224  16  16   STA $0C           ; Store twice the subtype in +$0C. This destroys the original WRAM row offset.
32:F226  16  16   ASL A             ; Double again. Since the original subtype fits in a byte, this word shift necessarily clears carry.
32:F227  16  16   ADC $0C           ; Add the saved double to obtain six times the subtype, with no carry-in.
32:F229  16  16   CLC
32:F22A  16  16   ADC #$DF31        ; Add the base of the three-word record table.
32:F22D  16  16   STA $0C           ; Replace the temporary product with the data-bank offset of the first map word.
32:F22F  16  16   SEP #$30          ; Return to byte A and indices before changing individual slot fields.
32:F231   8   8   LDA #$3C
32:F233   8   8   STA $03           ; Seed the first countdown with decimal 60.
32:F235   8   8   LDA #$02
32:F237   8   8   STA $01           ; Select state 2. No cell changes in this visit.
32:F239   8   8   RTL               ; Return after either the first occupied slot or successful initialization.
```

### 32:F23A

Replace the top cell on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
32:F23A   8   8   DEC $03           ; Decrement the byte before testing it. Entering with zero would wrap to $FF.
32:F23C   8   8   BNE $32:F271      ; Any nonzero remainder returns through $F271 without updating the map.
32:F23E   8   8   JSL $04D6E0       ; The helper saves P, attempts a secondary slot at the current event position and restores P. A full secondary pool does not cancel the following map write.
32:F242   8   8   REP #$20          ; Use word A while staging the map and coordinates.
32:F244  16   8   LDA ($0C)         ; Dereference the top word via slot +$0C in the inherited data bank.
32:F246  16   8   STA $0008         ; Stage the map word at absolute $0008, distinct from direct-page +$08.
32:F249  16   8   LDA $05
32:F24B  16   8   STA $0000         ; Stage the original event X at absolute $0000.
32:F24E  16   8   LDA $08
32:F250  16   8   STA $0002         ; Stage the current Y at absolute $0002 before advancing the slot.
32:F253  16   8   CLC
32:F254  16   8   ADC #$0010
32:F257  16   8   STA $08           ; Move the persistent Y coordinate down 16 pixels for the next visit.
32:F259  16   8   LDA $0C
32:F25B  16   8   INC A
32:F25C  16   8   INC A
32:F25D  16   8   STA $0C           ; Advance the data-bank map cursor by two bytes.
32:F25F  16   8   SEP #$20          ; Return A to byte width before the two long calls.
32:F261   8   8   JSL $04BEC0       ; Commit the staged map word to the WRAM foreground using the saved coordinates. The helper restores P and D.
32:F265   8   8   JSL $00BB6C       ; Request a viewport refresh. Off-camera rejection here does not undo the WRAM write.
32:F269   8   8   LDA #$0A
32:F26B   8   8   STA $03           ; Set the next countdown to decimal ten.
32:F26D   8   8   LDA #$04
32:F26F   8   8   STA $01           ; Set the even state offset to 4.
32:F271   8   8   RTL               ; End this handler visit.
```

### 32:F272

Replace the middle cell on countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
32:F272   8   8   DEC $03           ; Decrement the byte before testing it. Entering with zero would wrap to $FF.
32:F274   8   8   BNE $32:F2A9      ; Any nonzero remainder returns through $F2A9 without updating the map.
32:F276   8   8   JSL $04D6E0       ; The helper saves P, attempts a secondary slot at the current event position and restores P. A full secondary pool does not cancel the following map write.
32:F27A   8   8   REP #$20          ; Use word A while staging the map and coordinates.
32:F27C  16   8   LDA ($0C)         ; Dereference the middle word via slot +$0C in the inherited data bank.
32:F27E  16   8   STA $0008         ; Stage the map word at absolute $0008, distinct from direct-page +$08.
32:F281  16   8   LDA $05
32:F283  16   8   STA $0000         ; Stage the original event X at absolute $0000.
32:F286  16   8   LDA $08
32:F288  16   8   STA $0002         ; Stage the current Y at absolute $0002 before advancing the slot.
32:F28B  16   8   CLC
32:F28C  16   8   ADC #$0010
32:F28F  16   8   STA $08           ; Move the persistent Y coordinate down 16 pixels for the next visit.
32:F291  16   8   LDA $0C
32:F293  16   8   INC A
32:F294  16   8   INC A
32:F295  16   8   STA $0C           ; Advance the data-bank map cursor by two bytes.
32:F297  16   8   SEP #$20          ; Return A to byte width before the two long calls.
32:F299   8   8   JSL $04BEC0       ; Commit the staged map word to the WRAM foreground using the saved coordinates. The helper restores P and D.
32:F29D   8   8   JSL $00BB6C       ; Request a viewport refresh. Off-camera rejection here does not undo the WRAM write.
32:F2A1   8   8   LDA #$0A
32:F2A3   8   8   STA $03           ; Set the next countdown to decimal ten.
32:F2A5   8   8   LDA #$06
32:F2A7   8   8   STA $01           ; Set the even state offset to 6.
32:F2A9   8   8   RTL               ; End this handler visit.
```

### 32:F2AA

Replace the bottom cell, request the right limit and optionally update the checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
32:F2AA   8   8   DEC $03           ; Decrement the final ten-visit timer.
32:F2AC   8   8   BNE $32:F2E8      ; A nonzero remainder returns without changing the slot beyond the decrement.
32:F2AE   8   8   JSL $04D6E0       ; Attempt the same secondary allocation at the bottom cell. Its status is not tested.
32:F2B2   8   8   REP #$30          ; Use A16 and X16 to read the right bound.
32:F2B4  16  16   LDA $0B
32:F2B6  16  16   AND #$00FF        ; Discard the low map-pointer byte that overlapped the word load.
32:F2B9  16  16   ASL A             ; Double the subtype for a two-byte table stride.
32:F2BA  16  16   TAX
32:F2BB  16  16   LDA $DF5B,X       ; Read the requested camera right bound from the table following the seven six-byte rows.
32:F2BE  16  16   STA $1E70         ; Publish the right limit before the final map write.
32:F2C1  16  16   LDA ($0C)         ; Read the third map word through the cursor, now four bytes past the record base.
32:F2C3  16  16   STA $0008         ; Stage the bottom map at absolute $0008.
32:F2C6  16  16   LDA $05
32:F2C8  16  16   STA $0000         ; Stage the unmodified event X at $0000.
32:F2CB  16  16   LDA $08
32:F2CD  16  16   STA $0002         ; Stage the event Y, now 32 pixels below the original position.
32:F2D0  16  16   SEP #$30          ; Restore both byte widths for the calls and threshold test.
32:F2D2   8   8   JSL $04BEC0       ; Write the last map word. There is no further Y or cursor advance.
32:F2D6   8   8   JSL $00BB6C       ; Request the last conditional display refresh. P, D and DBR are restored by the helper.
32:F2DA   8   8   LDX $0B           ; Use the original subtype byte again.
32:F2DC   8   8   LDA $DF69,X       ; Reload the same byte used for the unsigned initial comparison.
32:F2DF   8   8   BMI $32:F2E4      ; The sign bit now skips the checkpoint write. In the seven reviewed entries this applies only to subtype 1.
32:F2E1   8   8   STA $1FB5         ; Write the nonnegative threshold directly to the checkpoint selector. No second comparison with the current checkpoint occurs.
32:F2E4   8   8   JML $02D928       ; Retire through slot-only cleanup. The source row is not rearmed and the map cursor is not interpreted as a source pointer.
```

### 32:F2E8

Return during the last countdown.

```asm
; Source    M   X   Instruction       Interpretation
32:F2E8   8   8   RTL               ; The controller remains active in state 6 with the decremented timer.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-event-handlers.md`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- No type 2 ID $02 placement was found for stage indices 0..14, including the alternate stage 14 event array. The veneer exists, but no stage activation, dynamic construction, visible result or frame timing is established. This is a static review without emulation.
- The data addresses below assume inherited DBR $06, consistent with initialization at $00:803B. Absolute reads in this handler never change DBR. Seven coherent rows fit the adjacent tables, but the native code does not validate the subtype or state. Values beyond those rows are not interpreted.
- MMXCoreLoader.cs restricts its explicit logic_clear_gate export to X1 subtypes below seven. The later generic ID $02 branch would emit trigger_checkpoint with the low nibble for an X3 record. LevelEntityLoader.cs populates its legacy gate set only for X1. The distinction is hypothetical for the current X3 packages because they contain no such marker.
- The waits count handler visits. The two intermediate visits do not retest the enemy pool or checkpoint, so pausing dispatch or spawning more actors can differ from a continuous empty-room assumption. Transfer queue consumption and the timing of camera convergence are outside the handler.
