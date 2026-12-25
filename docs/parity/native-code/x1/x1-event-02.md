# X1 — Fortress gate opening and checkpoint reentry

X1 USA 1.0. The seven fortress placements in decimal stages 9, 10 and 11 use a four-phase gate controller. It tests the current checkpoint before scanning enemy slots. A cleared gate adjusts the left camera request and rearms its placement. A new opening repurposes the placement link as a three-word row pointer, commits map changes after 60, 70 and 80 subsequent dispatches and retires without rearming. The last row updates the right camera request before the map write and applies the checkpoint afterward. Each map write reaches WRAM even when its row is offscreen. Only the display queue is conditional on the expanded scroll window.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 gate direct page | +$01 | 1 | Phase byte. Offsets 0, 2, 4 and 6 select four consecutive bank $87 pointers. | `87:F797`, `87:F7EE`, `87:F826`, `87:F85E` |
| Type 2 gate direct page | +$03 | 1 | Countdown in subsequent dispatches. It starts at 60 and is reset to 10 after each of the first two writes. | `87:F7EA`, `87:F7F1`, `87:F822`, `87:F829`, `87:F85A`, `87:F861` |
| Type 2 gate direct page | +$05 | 2 | Integer marker X in pixels, shared by the shortcut calculation and all three map writes. | `87:F7B0`, `87:F800`, `87:F838`, `87:F87D` |
| Type 2 gate direct page | +$08 | 2 | Current integer row Y. The first and second phases each add 16 after staging the previous coordinate. | `87:F805`, `87:F80E`, `87:F83D`, `87:F846`, `87:F882` |
| Type 2 gate direct page | +$0A | 1 | Selector $02 is doubled for the dispatch directory. | `80:D3BD`, `80:D3BF` |
| Type 2 gate direct page | +$0B | 1 | Table index. Stage 9 uses 1 at (4344,392). Stage 10 uses 0 at (1784,1416). Stage 11 uses 2 through 6 at (504,648), (1016,392), (1528,664), (2552,920) and (3944,632). Stage and coordinate values are decimal. | `87:F7A4`, `87:F7D5`, `87:F86B`, `87:F891` |
| Type 2 gate direct page | +$0C | 2 | Initially a linked WRAM placement offset for rearming. After an empty scan it becomes a cursor into the bank $86 row list, advancing two bytes per completed nonfinal row. | `87:F7BC`, `87:F7DB`, `87:F7E4`, `87:F7FB`, `87:F814`, `87:F84C`, `87:F878`, `87:F89B` |
| Enemy pool | $0E68 + 64 * slot | 2 | First word of each of fifteen slots, tested for any nonzero value. The check is independent of the actor position and ID. | `87:F7C2`, `87:F7C5`, `87:F7C8`, `87:F7CC`, `87:F7D0` |
| Low WRAM | $1F81 | 1 | Current checkpoint, tested as an unsigned byte at phase zero. A final threshold with bit 7 clear is written even if the value changed during the delay. | `87:F7A6`, `87:F7A9`, `87:F898` |
| Low WRAM | $1E5E | 2 | Requested minimum camera X on reentry. The result is (marker X + 16) AND $FFF0, in integer pixels. | `87:F7B3`, `87:F7B6`, `87:F7B9` |
| Low WRAM | $1E60 | 2 | Maximum camera origin X in pixels when the bottom row opens. The seven table values are already origins, before the exporter adds a viewport width. | `87:F872`, `87:F875` |
| Bank $86 gate rows | $E41A + 6 * parameter | 6 | Three little-endian map words per parameter in vertical order. The seventh triplet ends at $E443. Parameters 2 and 4 point to separate but equal triplets. | `87:F7E1`, `87:F7FB`, `87:F833`, `87:F878` |
| Bank $86 camera origins | $E444 + 2 * parameter | 2 | Maximum origin words by parameter from 0 to 6, in decimal pixels, are 3328, 5120, 512, 1024, 1536, 2560 and 4096. | `87:F870`, `87:F872` |
| Bank $86 checkpoint thresholds | $E452 + parameter | 1 | Bytes in order are $01, $FF, $01, $02, $03, $04 and $05. With $FF, any ordinary checkpoint below 255 opens the gate and the final write is suppressed. An input checkpoint of $FF would still take the shortcut. | `87:F7A9`, `87:F893`, `87:F896` |
| Low WRAM | $0000 | 2 | Absolute scratch X before each foreground replacement. It is distinct from the event direct page. | `87:F802`, `87:F83A`, `87:F87F` |
| Low WRAM | $0002 | 2 | Absolute scratch Y for the map operation at the same location as the preceding effect request. | `87:F807`, `87:F83F`, `87:F884` |
| Low WRAM | $0008 | 2 | Replacement map word passed from the three-entry list to the foreground writer. | `87:F7FD`, `87:F835`, `87:F87A`, `84:9120` |
| Foreground layout in bank $7E | $E800 + 32 * scene row + scene column | 1 | Unsigned scene index. Each camera-independent scene coordinate uses bits 8 through 12 of its world coordinate. | `84:916D`, `84:9172`, `84:91A0`, `84:91A2`, `80:BA06`, `80:B94F` |
| Mutable foreground in bank $7E | $2000 + scene * 512 + row * 32 + column * 2 | 2 | One map word for each 16-pixel cell of a scene. The replacement happens even when the location is outside the display update window. | `84:91AB`, `84:9122`, `80:B975`, `80:B97F` |
| Low WRAM | $1FA3 | 2 | Copy of camera X. Queue eligible when marker X is in [camera X - 16, camera X + 272) under normal coordinate differences. | `80:BA72`, `80:B8EA`, `80:B8F6` |
| Low WRAM | $1FA5 | 2 | Copy of camera Y. Queue eligible when row Y is in [camera Y - 16, camera Y + 240). Each gate row is tested independently. | `80:BA78`, `80:B901`, `80:B90D` |
| Low WRAM | $1FAD | 3 | Active map definition pointer, assembled from two overlapping word stores. Each map word selects an eight-byte record within the indicated bank. | `80:BA96`, `80:BA9C`, `80:B985`, `80:B98D` |
| Low WRAM | $00A5 | 2 | Display queue cursor in bytes. Each eligible map write appends two eight-byte records and advances the cursor by 16. | `80:B91C`, `80:B9BD`, `80:B9C4` |
| Display queue in bank $7E | $F000 + cursor | 8 | Each entry contains control at +0, a destination word at +1, length at +3 and two data words at +4 and +6. The second entry starts at cursor plus 8. | `80:B921`, `80:B92E`, `80:B940`, `80:B99B`, `80:B9A5`, `80:B9AF`, `80:B9B9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B4` | `00 F6` | `80` | `80:F600` | `80:D3C1` | Directory word at $80:F5B0 plus twice the ID selects the bank $80 veneer. |
| `80:F601` | `97 F7 87` | encoded | `87:F797` | `80:F600` | Enter the gate controller for all seven placements. |
| `87:F79C` | `A4 F7` | `87` | `87:F7A4` | `87:F799` | Phase 0 tests the checkpoint and enemy slots. |
| `87:F79E` | `F1 F7` | `87` | `87:F7F1` | `87:F799` | Phase 2 waits for the first row. |
| `87:F7A0` | `29 F8` | `87` | `87:F829` | `87:F799` | Phase 4 waits for the middle row. |
| `87:F7A2` | `61 F8` | `87` | `87:F861` | `87:F799` | Phase 6 finishes the bottom row, camera and checkpoint. |
| `87:F7BD` | `87 83 82` | encoded | `82:8387` | `87:F7BC` | Rearm the placement and clear the event slot on a checkpoint shortcut. |
| `87:F7F6` | `AB A4 84` | encoded | `84:A4AB` | `87:F7F5` | Request the effect before advancing the row. |
| `87:F819` | `11 91 84` | encoded | `84:9111` | `87:F818` | Apply the foreground map change. |
| `87:F81D` | `D7 B8 80` | encoded | `80:B8D7` | `87:F81C` | Follow the map change with the display service. |
| `87:F82E` | `AB A4 84` | encoded | `84:A4AB` | `87:F82D` | Request the effect before advancing the row. |
| `87:F851` | `11 91 84` | encoded | `84:9111` | `87:F850` | Apply the foreground map change. |
| `87:F855` | `D7 B8 80` | encoded | `80:B8D7` | `87:F854` | Follow the map change with the display service. |
| `87:F866` | `AB A4 84` | encoded | `84:A4AB` | `87:F865` | Request the final row effect. |
| `87:F88A` | `11 91 84` | encoded | `84:9111` | `87:F889` | Apply the bottom foreground map. |
| `87:F88E` | `D7 B8 80` | encoded | `80:B8D7` | `87:F88D` | Request display work for the bottom row. |
| `87:F89C` | `98 83 82` | encoded | `82:8398` | `87:F89B` | Skip the rearm logic. Zero slot words at +$00, +$02 and +$0E, then return to the veneer. |
| `84:9112` | `15 91` | `84` | `84:9115` | `84:9111` | Resolve the foreground address and write the replacement map. |
| `84:911E` | `6A 91` | `84` | `84:916A` | `84:911D` | Compute the foreground map index from the staged coordinates. |
| `80:B8D8` | `DB B8` | `80` | `80:B8DB` | `80:B8D7` | Check the display window and enqueue the update if eligible. |
| `80:B8E5` | `69 BA` | `80` | `80:BA69` | `80:B8E4` | Set up current foreground display parameters. |
| `80:B8F4` | `C7 B9` | `80` | `80:B9C7` | `80:B8F3` | Leave without advancing the display queue cursor. |
| `80:B8FC` | `C7 B9` | `80` | `80:B9C7` | `80:B8FB` | Leave without advancing the display queue cursor. |
| `80:B90B` | `C7 B9` | `80` | `80:B9C7` | `80:B90A` | Leave without advancing the display queue cursor. |
| `80:B913` | `C7 B9` | `80` | `80:B9C7` | `80:B912` | Leave without advancing the display queue cursor. |
| `80:B916` | `CB B9` | `80` | `80:B9CB` | `80:B915` | Compute both the destination word and the scene lookup pointer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3BD

Select the ordinary event veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A           ; The active-record loop sets both widths to 8 at $80:D3B7. Direct page is a 16-byte event slot starting at $1D08 plus a multiple of $10.
80:D3BF   8   8   ASL A             ; Double ID $02 to byte offset 4.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Call the program-bank veneer through the directory. The restricted dispatcher at $80:D3E2 uses the same words.
```

### 80:F600

Enter the gate through a long call.

```asm
; Source    M   X   Instruction       Interpretation
80:F600   8   8   JSL $87F797       ; Keep the event direct page and DB while switching program banks.
80:F604   8   8   RTS               ; Return to the record loop. An occupied slot or a release can leave different widths, with no width-dependent operand in this RTS.
```

### 87:F797

Select the current gate phase.

```asm
; Source    M   X   Instruction       Interpretation
87:F797   8   8   LDX $01           ; Load the phase byte directly. Its values are offsets, already scaled by two.
87:F799   8   8   JMP ($F79C,X)     ; Jump through the four words in program bank $87. No bounds check is present.
```

### 87:F7A4

Handle an already-cleared gate before inspecting enemies.

```asm
; Source    M   X   Instruction       Interpretation
87:F7A4   8   8   LDX $0B           ; Use the unscaled placement parameter as an unsigned byte index. The seven observed indices are 0 through 6.
87:F7A6   8   8   LDA $1F81
87:F7A9   8   8   CMP $E452,X       ; Compare current checkpoint with the threshold in DB=$86. This comparison is unsigned, including threshold $FF.
87:F7AC   8   8   BCC $87:F7C0      ; A smaller checkpoint takes the opening path. Equality takes the shortcut.
87:F7AE   8   8   REP #$20
87:F7B0  16   8   LDA $05
87:F7B2  16   8   CLC
87:F7B3  16   8   ADC #$0010        ; Add 16 to the integer X origin, then clear the low four bits. An aligned origin still advances one column.
87:F7B6  16   8   AND #$FFF0
87:F7B9  16   8   STA $1E5E         ; Request that next column as minimum camera X. No map or checkpoint write occurs on this path.
87:F7BC  16   8   JML $828387       ; Tail-call the rearming release while +$0C still identifies a placement in WRAM. The helper clears its flag if the pointer is nonzero.
```

### 87:F7C0

Wait until every enemy header is zero, then commit to opening.

```asm
; Source    M   X   Instruction       Interpretation
87:F7C0   8   8   REP #$30
87:F7C2  16  16   LDX #$0E68        ; Visit the first header at $0E68 with word indexes.
87:F7C5  16  16   LDA $0000,X       ; Read the entire first word of each slot. A nonzero high byte alone also blocks the gate.
87:F7C8  16  16   BNE $87:F7F0      ; Return without changing phase, timer or placement pointer. The next dispatch repeats the checkpoint comparison.
87:F7CA  16  16   TXA
87:F7CB  16  16   CLC
87:F7CC  16  16   ADC #$0040        ; Advance by 64 bytes.
87:F7CF  16  16   TAX
87:F7D0  16  16   CMP #$1228
87:F7D3  16  16   BCC $87:F7C5      ; Visit fifteen headers through $11E8. The exclusive upper address is $1228.
87:F7D5  16  16   LDA $0B
87:F7D7  16  16   AND #$00FF        ; Keep the parameter byte and discard the neighboring placement-link byte.
87:F7DA  16  16   ASL A
87:F7DB  16  16   STA $0C           ; Overwrite +$0C with twice the parameter. The original event link is no longer available.
87:F7DD  16  16   ASL A
87:F7DE  16  16   ADC $0C           ; Add twice the parameter to four times the parameter. The preceding shift cannot set carry for a masked byte.
87:F7E0  16  16   CLC
87:F7E1  16  16   ADC #$E41A
87:F7E4  16  16   STA $0C           ; Store the bank $86 cursor $E41A + 6 * parameter over the link.
87:F7E6  16  16   SEP #$30
87:F7E8   8   8   LDA #$3C
87:F7EA   8   8   STA $03           ; Load 60 without decrementing this update.
87:F7EC   8   8   LDA #$02
87:F7EE   8   8   STA $01           ; Set phase 2. Later enemy arrivals and checkpoint changes do not restart the scan.
87:F7F0   8   8   RTL               ; The successful path returns with byte registers. An occupied header branches here with both widths 16.
```

### 87:F7F1

Write the top row after 60 subsequent dispatches.

```asm
; Source    M   X   Instruction       Interpretation
87:F7F1   8   8   DEC $03           ; Decrement the byte countdown once per visit.
87:F7F3   8   8   BNE $87:F828      ; Return while the remaining count is nonzero.
87:F7F5   8   8   JSL $84A4AB       ; Request the small explosion at the current row before moving its Y coordinate.
87:F7F9   8   8   REP #$20
87:F7FB  16   8   LDA ($0C)         ; Read the current map word through the direct-page pointer in DB.
87:F7FD  16   8   STA $0008         ; Publish the map word to absolute scratch $0008.
87:F800  16   8   LDA $05
87:F802  16   8   STA $0000         ; Stage the original world X for both map services.
87:F805  16   8   LDA $08
87:F807  16   8   STA $0002         ; Preserve the current row Y in absolute scratch $0002.
87:F80A  16   8   CLC
87:F80B  16   8   ADC #$0010
87:F80E  16   8   STA $08           ; Advance the event Y by 16 pixels before the services consume the saved coordinate.
87:F810  16   8   LDA $0C
87:F812  16   8   INC A
87:F813  16   8   INC A
87:F814  16   8   STA $0C           ; Advance the row pointer by two bytes.
87:F816  16   8   SEP #$20
87:F818   8   8   JSL $849111       ; Update the foreground map using the prepared coordinates and map word.
87:F81C   8   8   JSL $80B8D7       ; Request the corresponding display update.
87:F820   8   8   LDA #$0A
87:F822   8   8   STA $03           ; Set a fresh ten-dispatch countdown.
87:F824   8   8   LDA #$04
87:F826   8   8   STA $01           ; Advance to phase 4.
87:F828   8   8   RTL
```

### 87:F829

Write the middle row after 70 subsequent dispatches.

```asm
; Source    M   X   Instruction       Interpretation
87:F829   8   8   DEC $03           ; Decrement the byte countdown once per visit.
87:F82B   8   8   BNE $87:F860      ; Return while the remaining count is nonzero.
87:F82D   8   8   JSL $84A4AB       ; Request the small explosion at the current row before moving its Y coordinate.
87:F831   8   8   REP #$20
87:F833  16   8   LDA ($0C)         ; Read the current map word through the direct-page pointer in DB.
87:F835  16   8   STA $0008         ; Publish the map word to absolute scratch $0008.
87:F838  16   8   LDA $05
87:F83A  16   8   STA $0000         ; Stage the original world X for both map services.
87:F83D  16   8   LDA $08
87:F83F  16   8   STA $0002         ; Preserve the current row Y in absolute scratch $0002.
87:F842  16   8   CLC
87:F843  16   8   ADC #$0010
87:F846  16   8   STA $08           ; Advance the event Y by 16 pixels before the services consume the saved coordinate.
87:F848  16   8   LDA $0C
87:F84A  16   8   INC A
87:F84B  16   8   INC A
87:F84C  16   8   STA $0C           ; Advance the row pointer by two bytes.
87:F84E  16   8   SEP #$20
87:F850   8   8   JSL $849111       ; Update the foreground map using the prepared coordinates and map word.
87:F854   8   8   JSL $80B8D7       ; Request the corresponding display update.
87:F858   8   8   LDA #$0A
87:F85A   8   8   STA $03           ; Set a fresh ten-dispatch countdown.
87:F85C   8   8   LDA #$06
87:F85E   8   8   STA $01           ; Advance to phase 6.
87:F860   8   8   RTL
```

### 87:F861

Complete the bottom row, right camera request and checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
87:F861   8   8   DEC $03           ; Count down the last ten dispatches.
87:F863   8   8   BNE $87:F89F      ; Return early while work remains.
87:F865   8   8   JSL $84A4AB       ; Request the last explosion at the original Y plus 32.
87:F869   8   8   REP #$30
87:F86B  16  16   LDA $0B
87:F86D  16  16   AND #$00FF        ; Remove the high byte overlapping the map pointer and double the parameter.
87:F870  16  16   ASL A
87:F871  16  16   TAX
87:F872  16  16   LDA $E444,X       ; Read a word from the seven-entry maximum-camera-origin table in DB.
87:F875  16  16   STA $1E60         ; Set the maximum X request before changing the bottom row. The exporter adds 256 pixels to convert this origin into a right edge.
87:F878  16  16   LDA ($0C)         ; Fetch the third and last map word without advancing the cursor again.
87:F87A  16  16   STA $0008         ; Pass that word in absolute scratch.
87:F87D  16  16   LDA $05
87:F87F  16  16   STA $0000         ; Copy the unchanged gate X.
87:F882  16  16   LDA $08
87:F884  16  16   STA $0002         ; Copy the current Y, already advanced twice.
87:F887  16  16   SEP #$30
87:F889   8   8   JSL $849111       ; Apply the last map change.
87:F88D   8   8   JSL $80B8D7       ; Request its display update before considering checkpoint progression.
87:F891   8   8   LDX $0B
87:F893   8   8   LDA $E452,X       ; Read the same threshold byte used on reentry.
87:F896   8   8   BMI $87:F89B      ; Bit 7 now suppresses the checkpoint write. Unlike the first comparison this branch uses the sign bit.
87:F898   8   8   STA $1F81         ; Store the table byte unconditionally on the nonnegative path, without comparing the current checkpoint again.
87:F89B   8   8   JML $828398       ; Release without following +$0C. That word now points into the ROM row table and has lost the original WRAM placement.
```

### 87:F89F

Retain phase 6 while the final timer runs.

```asm
; Source    M   X   Instruction       Interpretation
87:F89F   8   8   RTL               ; Return directly to the veneer when the countdown has not expired.
```

### 84:9111

Enter the foreground mutation service.

```asm
; Source    M   X   Instruction       Interpretation
84:9111   8   8   JSR $9115         ; The gate forces byte A and indexes before the long call. This wrapper uses a local call and returns with RTL.
84:9114   8   8   RTL
```

### 84:9115

Write the map before checking if a display update is needed.

```asm
; Source    M   X   Instruction       Interpretation
84:9115   8   8   PHP
84:9116   8   8   PHD
84:9117   8   8   REP #$30          ; Save the incoming status and direct page, then select word registers.
84:9119  16  16   LDA #$0000
84:911C  16  16   TCD               ; Use direct page zero to access the coordinates prepared by the gate.
84:911D  16  16   JSR $916A         ; Resolve a foreground map byte offset in X.
84:9120  16  16   LDA $08           ; Read the replacement word at direct page zero plus 8.
84:9122  16  16   STA $7E2000,X     ; Store the replacement word to the mutable foreground map in WRAM. The later display service has independent eligibility checks.
84:9126  16  16   PLD
84:9127  16  16   PLP               ; Restore the byte mode saved by PHP.
```

### 84:9128

Finish the foreground mutation.

```asm
; Source    M   X   Instruction       Interpretation
84:9128   8   8   RTS               ; Return to the wrapper with the event direct page and byte register widths restored.
```

### 80:B8D7

Request a display update for the affected location.

```asm
; Source    M   X   Instruction       Interpretation
80:B8D7   8   8   JSR $B8DB         ; The preceding map service already committed the word in bank $7E.
80:B8DA   8   8   RTL
```

### 84:916A

Resolve the foreground scene and map offset.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Put $E800 in the low word of a long pointer.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12           ; Set its bank to $7E. The caller has established direct page zero.
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; Each row within a 256-pixel scene occupies 32 bytes, selected by Y bits 4 through 7.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE        ; Round the shifted low X byte down to an even offset, giving two bytes per 16-pixel column.
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Save the combined within-scene map offset.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F
84:9192  16  16   STA $04           ; Use X bits 8 through 12 for the scene column.
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00        ; Y bits 8 through 12 supply the scene row. Three right shifts give a stride of 32 bytes.
84:9199  16  16   LSR A
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04
84:919F  16  16   TAY
84:91A0  16  16   LDA [$10],Y       ; Read the scene index from the bank $7E layout. The word read is masked to its low byte.
84:91A2  16  16   AND #$00FF
84:91A5  16  16   TAY
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; Multiply the scene index by 512 via XBA and one shift.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06
84:91AB  16  16   TAX               ; Return the 16-bit byte offset 512 * scene + 32 * row + 2 * column in X. The caller adds the long base $7E:2000.
84:91AC  16  16   RTS
```

### 80:B8DB

Prepare the display window and test the left edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B8DB   8   8   PHB               ; Save the original data bank, event direct page and flags.
80:B8DC   8   8   PHD
80:B8DD   8   8   PHP
80:B8DE   8   8   REP #$30
80:B8E0  16  16   LDA #$0000
80:B8E3  16  16   TCD               ; Select direct page zero for the absolute scratch values staged by the event.
80:B8E4  16  16   JSR $BA69         ; Initialize the foreground layout, screen base, definition pointer and current scroll copies.
80:B8E7  16  16   LDA $00
80:B8E9  16  16   SEC
80:B8EA  16  16   SBC $1FA3         ; Subtract the current camera left from the staged marker X.
80:B8ED  16  16   CLC
80:B8EE  16  16   ADC #$0010
80:B8F1  16  16   BPL $80:B8F6      ; For ordinary stage coordinates accept X at least scroll X minus 16. The CPU tests the sign of the 16-bit result.
80:B8F3  16  16   JMP $B9C7         ; Outside the display window the map word is still changed, but no queue records are built.
```

### 80:B8F6

Test the right edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B8F6  16  16   CMP #$0120
80:B8F9  16  16   BMI $80:B8FE      ; Require X minus scroll X plus 16 below 288. Equality fails.
80:B8FB  16  16   JMP $B9C7         ; Skip the queue for X at or beyond scroll X plus 272.
```

### 80:B8FE

Test the top edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B8FE  16  16   LDA $02
80:B900  16  16   SEC
80:B901  16  16   SBC $1FA5         ; Subtract the current camera top from the staged row Y.
80:B904  16  16   CLC
80:B905  16  16   ADC #$0010
80:B908  16  16   BPL $80:B90D      ; Proceed for Y at least scroll Y minus 16.
80:B90A  16  16   JMP $B9C7         ; Skip the queue above the expanded window.
```

### 80:B90D

Test the bottom edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B90D  16  16   CMP #$0100
80:B910  16  16   BMI $80:B915      ; Require Y minus scroll Y plus 16 below 256.
80:B912  16  16   JMP $B9C7         ; Skip the queue for Y at or beyond scroll Y plus 240.
```

### 80:B915

Prepare the two display queue headers.

```asm
; Source    M   X   Instruction       Interpretation
80:B915  16  16   JSR $B9CB         ; Compute the upper destination and scene-layout byte address for this marker.
80:B918  16  16   SEP #$20
80:B91A   8  16   REP #$10
80:B91C   8  16   LDX $00A5         ; Read the 16-bit byte cursor for the queue in bank $7E.
80:B91F   8  16   LDA #$80
80:B921   8  16   STA $7EF000,X     ; Both records start with control byte $80.
80:B925   8  16   STA $7EF008,X     ; The second record starts eight bytes after the first.
80:B929   8  16   INX
80:B92A   8  16   REP #$20
80:B92C  16  16   LDA $10
80:B92E  16  16   STA $7EF000,X     ; Write the upper destination word at record offset 1.
80:B932  16  16   CLC
80:B933  16  16   ADC #$0020
80:B936  16  16   STA $7EF008,X     ; The lower destination is $20 words after the upper destination.
80:B93A  16  16   INX
80:B93B  16  16   INX
80:B93C  16  16   SEP #$20
80:B93E   8  16   LDA #$04
80:B940   8  16   STA $7EF000,X     ; Each record carries four payload bytes at +4.
80:B944   8  16   STA $7EF008,X     ; Copy the same length into the lower record.
80:B948   8  16   INX
80:B949   8  16   SEP #$20
80:B94B   8  16   LDA #$7E
80:B94D   8  16   PHA
80:B94E   8  16   PLB               ; Select bank $7E for reading the scene-layout byte.
```

### 80:B94F

Locate the foreground map word for the display update.

```asm
; Source    M   X   Instruction       Interpretation
80:B94F   8  16   LDA ($14)         ; Read the active scene ID through the layout pointer at +$14 in bank $7E.
80:B951   8  16   REP #$20
80:B953  16  16   AND #$00FF
80:B956  16  16   XBA
80:B957  16  16   ASL A
80:B958  16  16   CLC
80:B959  16  16   ADC $001FAB       ; Add 512 times the scene ID to the foreground map base $2000.
80:B95D  16  16   STA $0E
80:B95F  16  16   LDA $00
80:B961  16  16   AND #$00F0
80:B964  16  16   LSR A
80:B965  16  16   LSR A
80:B966  16  16   LSR A
80:B967  16  16   CLC
80:B968  16  16   ADC $0E
80:B96A  16  16   STA $0E           ; Add the even byte offset for the current 16-pixel column.
80:B96C  16  16   LDA $02
80:B96E  16  16   AND #$00F0
80:B971  16  16   ASL A
80:B972  16  16   CLC
80:B973  16  16   ADC $0E
80:B975  16  16   STA $18           ; Add the 32-byte row offset and keep the resulting bank $7E pointer at +$18.
80:B977  16  16   SEP #$20
```

### 80:B979

Resolve the map definition and publish both records.

```asm
; Source    M   X   Instruction       Interpretation
80:B979   8  16   LDA #$7E
80:B97B   8  16   PHA
80:B97C   8  16   PLB
80:B97D   8  16   REP #$20
80:B97F  16  16   LDA ($18)         ; Read the current foreground map word, which the gate service already replaced.
80:B981  16  16   ASL A
80:B982  16  16   ASL A
80:B983  16  16   ASL A
80:B984  16  16   CLC
80:B985  16  16   ADC $001FAD       ; Multiply by eight and add the 16-bit definition base.
80:B989  16  16   STA $1C           ; Store the definition address within its data bank.
80:B98B  16  16   SEP #$20
80:B98D   8  16   LDA $001FAF
80:B991   8  16   PHA
80:B992   8  16   PLB               ; Load the bank copied from the active definition pointer.
80:B993   8  16   REP #$20
80:B995  16  16   LDA ($1C)
80:B997  16  16   INC $1C
80:B999  16  16   INC $1C
80:B99B  16  16   STA $7EF000,X     ; Write the first word of the upper payload. X already includes the four-byte header.
80:B99F  16  16   LDA ($1C)
80:B9A1  16  16   INC $1C
80:B9A3  16  16   INC $1C
80:B9A5  16  16   STA $7EF002,X     ; Complete the upper record with the next word.
80:B9A9  16  16   LDA ($1C)
80:B9AB  16  16   INC $1C
80:B9AD  16  16   INC $1C
80:B9AF  16  16   STA $7EF008,X     ; The third word begins the lower payload.
80:B9B3  16  16   LDA ($1C)
80:B9B5  16  16   INC $1C
80:B9B7  16  16   INC $1C
80:B9B9  16  16   STA $7EF00A,X     ; The fourth word completes the lower record.
80:B9BD  16  16   LDA $00A5
80:B9C0  16  16   CLC
80:B9C1  16  16   ADC #$0010
80:B9C4  16  16   STA $00A5         ; Publish both entries by advancing the queue offset 16 bytes.
80:B9C7  16  16   PLP               ; All window failures also arrive here before any enqueue. Restore the flags saved at $80:B8DD.
```

### 80:B9C8

Return from the display service.

```asm
; Source    M   X   Instruction       Interpretation
80:B9C8   8   8   PLD               ; Restore the event direct page and original DB before returning to the long-call wrapper.
80:B9C9   8   8   PLB
80:B9CA   8   8   RTS
```

### 80:B9CB

Compute the screen destination and scene-layout byte pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:B9CB  16  16   LDA $00
80:B9CD  16  16   AND #$0100        ; Horizontal bit 8 selects the alternating 256-pixel screen page.
80:B9D0  16  16   ASL A
80:B9D1  16  16   ASL A
80:B9D2  16  16   CLC
80:B9D3  16  16   ADC $1FA1
80:B9D6  16  16   STA $10           ; Save $5000 plus either 0 or $0400 words.
80:B9D8  16  16   LDA $00
80:B9DA  16  16   AND #$00F0
80:B9DD  16  16   LSR A
80:B9DE  16  16   LSR A
80:B9DF  16  16   LSR A
80:B9E0  16  16   STA $0E           ; The within-page column contributes two words per 16 pixels.
80:B9E2  16  16   LDA $02
80:B9E4  16  16   AND #$00F0
80:B9E7  16  16   ASL A
80:B9E8  16  16   ASL A
80:B9E9  16  16   CLC
80:B9EA  16  16   ADC $0E
80:B9EC  16  16   ADC $10
80:B9EE  16  16   STA $10           ; Add the vertical term, 64 words per 16 pixels, to the column and page base.
80:B9F0  16  16   LDA $00
80:B9F2  16  16   XBA
80:B9F3  16  16   AND #$001F
80:B9F6  16  16   STA $0E           ; Take bits 8 through 12 of X for the scene column.
80:B9F8  16  16   LDA $02
80:B9FA  16  16   AND #$1F00
80:B9FD  16  16   LSR A
80:B9FE  16  16   LSR A
80:B9FF  16  16   LSR A
80:BA00  16  16   CLC
80:BA01  16  16   ADC $0E           ; Combine with the Y scene row multiplied by 32.
80:BA03  16  16   ADC $1FB0
80:BA06  16  16   STA $14           ; Store the layout byte address after adding $E800. The caller supplies DB=$7E.
80:BA08  16  16   RTS
```

### 80:BA69

Initialize the foreground display context.

```asm
; Source    M   X   Instruction       Interpretation
80:BA69  16  16   LDA #$5000
80:BA6C  16  16   STA $1FA1         ; Use screen destination base $5000 in words.
80:BA6F  16  16   LDA $1E4D
80:BA72  16  16   STA $1FA3         ; Copy the current scroll X used by the display window.
80:BA75  16  16   LDA $1E50
80:BA78  16  16   STA $1FA5         ; Copy the current scroll Y.
80:BA7B  16  16   LDA $1E6A
80:BA7E  16  16   STA $1FA7         ; The helper also copies $1E6A and $1E6C, which this gate path does not use for its window comparisons.
80:BA81  16  16   LDA $1E6C
80:BA84  16  16   STA $1FA9
80:BA87  16  16   LDA #$E800
80:BA8A  16  16   STA $1FB0         ; Set the scene-layout base to $E800 in bank $7E.
80:BA8D  16  16   LDA #$2000
80:BA90  16  16   STA $1FAB         ; Set the scene map base to $2000 in the same bank.
80:BA93  16  16   LDA $0B95
80:BA96  16  16   STA $1FAD         ; Copy the low word of the active definition pointer.
80:BA99  16  16   LDA $0B96
80:BA9C  16  16   STA $1FAE         ; An overlapping word store completes the three-byte pointer from $0B95 through $0B97.
80:BA9F  16  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/ClearGate.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Tests/FortressCheckpointTests.cs`

## Open questions

- Static review of X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Addresses are revision-specific. No emulator, tests or movie comparisons were run. Timing counts controller dispatches after an empty scan. Admission and boss retirement order remain unmeasured.
- ClearGate.Occupied also accepts live or spawning Enemy instances without native slot reservations. The ROM tests only the first word of each of the fifteen slots. Matching occupancy across real encounters is unproven.
- ClearGate.OnThink replaces the last map before setting camera bounds, requires CameraRight above the current left bound and checks checkpoint list length. The ROM writes $1E60 before the map and checks only the sign of the checkpoint byte. These source differences do not establish a visible discrepancy.
- The effect request may fail to reserve an effect slot. No return condition gates the subsequent map operation. Display queue consumption and actual presentation timing are outside this review.
