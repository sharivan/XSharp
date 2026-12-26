# X3 — Doppler I descending spike strips

Static analysis of USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 3 directory routes ID $36 to $07:F885. The catalog label Spikes is supported by the collision data. Each step rewrites three horizontal foreground rows at the same X origin, with solid cells above a lethal bottom row. The next step overwrites that previous spike row with a solid row. There are eight stage $0A placements in X3/10.xlevel, all at integer Y 1808. Subtypes 0 through 7 occur at X 1184, 1312, 1376, 1504, 1560, 1608, 1752 and 1800. Their respective step counts are 3, 3, 4, 3, 4, 5, 4 and 3. The first four use four cells per row, the last four use three. No separate damaging child is allocated by the reviewed controller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$01 | 1 | Outer mode offset. Zero initializes, two runs the strip, four clears the local slot. | `07:F885`, `07:F8A3`, `07:F8A8`, `07:F941` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$02 | 1 | Inner byte offset. Zero tests player proximity and two runs the countdown. | `07:F8AA`, `07:F8C2`, `07:F8F8` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$05 | 2 | Fixed integer X, used in pixels for the activation subtraction and as the horizontal patch anchor. | `07:F8E3`, `07:F96A` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$08 | 2 | Mutable integer Y. Each completed group adds sixteen pixels after subtracting 32 and adding sixteen three times. The low position fraction remains untouched. | `07:F917`, `07:F91D`, `07:F972`, `07:F978` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$0A | 1 | Type 3 object identifier. $36 is doubled to $6C in the dispatch directory. | `80:DD20` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$0B | 1 | Raw byte subtype. The level stream supplies 0 through 7. There is no local mask or range check on the array index. | `07:F897`, `07:F8FD`, `07:F937` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$34 | 1 | Countdown from eight. It starts on the proximity transition, then reloads after each complete group of three patch calls. | `07:F8F2`, `07:F910`, `07:F934` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$35 | 1 | Width flag. Zero uses a four-cell row with left offset 24. One uses a three-cell row with left offset 16. | `07:F8B2`, `07:F8BD`, `07:F8D9`, `07:F952` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$36 | 1 | Number of completed patch groups, incremented once after all three calls. The test uses the inclusive final index. | `07:F8AE`, `07:F8F4`, `07:F904`, `07:F930` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$39 | 2 | Left offset in pixels for each patch. Stored as a full word. | `07:F949`, `07:F960`, `07:F96D` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$3B | 2 | Threshold comparison word. Byte writes change only +$3B to $40 or $32. High byte +$3C participates in CMP and is not set here. | `07:F8D7`, `07:F8DF`, `07:F8E9` |
| Type 3 actor, direct page in $0D18..$10D7, stride $40 | +$3D | 1 | Current terrain patch selector forwarded through A. | `07:F950`, `07:F959`, `07:F982` |
| $06:C5BE, three selector pairs | +$00 | 1 | Wide selector at stride two. For the first, second and third calls the values are $11, $00 and $02. | `07:F94D` |
| $06:C5BE, three selector pairs | +$01 | 1 | Narrow selector in the same pair, in call order $12, $01 and $03. | `07:F956` |
| $06:C5C4, eight one-byte entries | +$00 | 1 | Mask 1 shifted left by subtype. Both the initial skip and the final flag store use this table. | `07:F89C`, `07:F939` |
| $06:C5CC, eight one-byte entries | +$00 | 1 | Parameters in subtype order are $02, $02, $03, $02, $83, $84, $83, $82. Bit seven chooses width. Low seven bits plus one give the number of patch groups. | `07:F8B4`, `07:F8FF` |
| Low WRAM | $1F54 | 1 | One completion bit per subtype. An already set bit suppresses the controller. The reviewed code sets its own bit only after all groups finish. | `07:F899`, `07:F93C` |
| Low WRAM | $09DD | 2 | Player integer X used by the horizontal trigger. | `07:F8E6` |
| Low WRAM | $002C | 2 | Absolute X origin, the actor X minus the selected offset. | `07:F96F` |
| Low WRAM | $002E | 2 | Absolute Y origin copied from the incremented actor coordinate for each patch. | `07:F97A` |
| Low WRAM | $1E89 | 1 | Horizontal shake duration, reset to sixteen on each eligible countdown update. | `04:D583` |
| Low WRAM | $09C2 | 3 | Stage collision pointer, built from a word and separate bank byte. Each map ID indexes one collision byte. | `80:BD40`, `80:BD4E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA9B` | `15 FC` | `80` | `80:FC15` | `80:DD24` | Directory word for type 3 ID $36. |
| `80:FC16` | `85 F8 07` | encoded | `07:F885` | `80:FC15` | Bridge operand. The long return resumes at $80:FC19. |
| `07:F88B` | `91 F8` | `07` | `07:F891` | `07:F887` | Mode zero, initialize or skip. |
| `07:F88D` | `C0 F8` | `07` | `07:F8C0` | `07:F887` | Mode two, active subdispatch. |
| `07:F88F` | `CC F8` | `07` | `07:F8CC` | `07:F887` | Mode four, clear the local record. |
| `07:F894` | `5C E1 02` | encoded | `02:E15C` | `07:F893` | Common type 3 initializer. |
| `07:F8C8` | `D3 F8` | `07` | `07:F8D3` | `07:F8C4` | Wait for one-sided proximity. |
| `07:F8CA` | `FB F8` | `07` | `07:F8FB` | `07:F8C4` | Apply timed groups and finish. |
| `07:F8CF` | `28 D9 02` | encoded | `02:D928` | `07:F8CE` | Shared record clear. |
| `07:F90D` | `77 D5 04` | encoded | `04:D577` | `07:F90C` | Refresh horizontal shake. |
| `07:F924` | `44 F9` | `07` | `07:F944` | `07:F923` | First solid run, Y index zero. |
| `07:F929` | `44 F9` | `07` | `07:F944` | `07:F928` | Second solid run, Y index two. |
| `07:F92E` | `44 F9` | `07` | `07:F944` | `07:F92D` | Lethal run, Y index four. |
| `07:F985` | `11 C4 02` | encoded | `02:C411` | `07:F984` | Apply a stage-specific map patch. |
| `06:8B8D` | `2B F1 14` | encoded | `14:F12B` | `80:BD3D` | Data pointer for stage $0A. The load at $80:BD3D reads the low word and $80:BD4B reads the bank. The exporter uses its high-bank mirror. |
| `05:E7BB` | `05 EE` | `05` | `05:EE05` | `02:C433` | Stage $0A patch $00, four solid cells. The offset comes from a word read in DBR $05. |
| `05:E7BD` | `0E EE` | `05` | `05:EE0E` | `02:C433` | Stage $0A patch $01, three solid cells. The offset comes from a word read in DBR $05. |
| `05:E7BF` | `17 EE` | `05` | `05:EE17` | `02:C433` | Stage $0A patch $02, four lethal cells using map $38. The offset comes from a word read in DBR $05. |
| `05:E7C1` | `20 EE` | `05` | `05:EE20` | `02:C433` | Stage $0A patch $03, three lethal cells using map $38. The offset comes from a word read in DBR $05. |
| `05:E7DD` | `D6 EE` | `05` | `05:EED6` | `02:C433` | Stage $0A patch $11, four solid cells. The offset comes from a word read in DBR $05. |
| `05:E7DF` | `DF EE` | `05` | `05:EEDF` | `02:C433` | Stage $0A patch $12, three solid cells. The offset comes from a word read in DBR $05. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1A

Select the type 3 handler from the active direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1A  16   8   SEP #$20          ; The regular $80:DD10 entry widens A and snapshots the two integer coordinates, arriving here with M16/X8. The alternate call at $80:DCF0 arrives with M8/X8 and skips the copies. This SEP converges both paths to byte A and byte indexes.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the local flag bit before dispatch.
80:DD20   8   8   LDA $0A           ; Load ID $36 from the placement.
80:DD22   8   8   ASL A             ; The doubled offset is $6C.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Word $FC15 at $80:FA9B selects the bridge in the program bank.
```

### 80:FC15

Cross from the enemy table into bank $07.

```asm
; Source    M   X   Instruction       Interpretation
80:FC15   8   8   JSL $07F885       ; The full 24-bit operand is $07:F885.
80:FC19   8   8   RTS               ; After the long return, return to the type 3 slot loop.
```

### 07:F885

Choose the outer phase by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:F885   8   8   LDX $01           ; Read the byte at +$01 without doubling it.
07:F887   8   8   JSR ($F88B,X)     ; The three bank-$07 words begin at $F88B. Only offsets zero, two and four are assigned here.
07:F88A   8   8   RTL               ; Return through the bridge after the selected local subroutine returns.
```

### 07:F891

Skip previously completed strips.

```asm
; Source    M   X   Instruction       Interpretation
07:F891   8   8   SEP #$20          ; Use byte A.
07:F893   8   8   JSL $02E15C       ; The common setup selects mode two, clears velocity words and returns byte A and indexes. The ID record at $06:E397 is at $E28E + 5 times ($36 minus one). It does not initialize +$3C.
07:F897   8   8   LDY $0B           ; Read the unscaled subtype. The eight physical placements use exactly 0 through 7.
07:F899   8   8   LDA $1F54
07:F89C   8   8   AND $C5C4,Y       ; Read one mask byte at $06:C5C4+Y. The entries are powers of two in ascending order.
07:F89F   8   8   BEQ $07:F8A6      ; An absent bit allows a fresh strip.
07:F8A1   8   8   LDA #$04
07:F8A3   8   8   STA $01           ; An already set bit selects retirement on the next outer dispatch, with no immediate map application.
07:F8A5   8   8   RTS
```

### 07:F8A6

Start a fresh strip and decode the width flag.

```asm
; Source    M   X   Instruction       Interpretation
07:F8A6   8   8   LDA #$02
07:F8A8   8   8   STA $01           ; Mode two is the active controller.
07:F8AA   8   8   STZ $02           ; Select the proximity test.
07:F8AC   8   8   STZ $35
07:F8AE   8   8   STZ $36           ; Reset the number of completed steps.
07:F8B0   8   8   LDA #$00
07:F8B2   8   8   STA $35           ; Default to the wide variant.
07:F8B4   8   8   LDA $C5CC,Y       ; Read the packed parameter byte at DBR:$C5CC+Y. The normal data bank is $06.
07:F8B7   8   8   BMI $07:F8BB      ; Bit 7 selects the narrower row.
07:F8B9   8   8   BRA $07:F8BF      ; A clear bit keeps the wide variant.
```

### 07:F8BB

Latch narrow width if selected and return.

```asm
; Source    M   X   Instruction       Interpretation
07:F8BB   8   8   LDA #$01
07:F8BD   8   8   STA $35           ; Store one as a variant flag, without touching the step counter.
07:F8BF   8   8   RTS               ; Both width paths finish initialization without a proximity test.
```

### 07:F8C0

Select waiting or stepping.

```asm
; Source    M   X   Instruction       Interpretation
07:F8C0   8   8   SEP #$20
07:F8C2   8   8   LDX $02           ; Use +$02 as a byte displacement.
07:F8C4   8   8   JSR ($F8C8,X)     ; Offsets zero and two index the word pair at $07:F8C8.
07:F8C7   8   8   RTS               ; Return to the outer dispatcher.
```

### 07:F8CC

Clear the retired slot.

```asm
; Source    M   X   Instruction       Interpretation
07:F8CC   8   8   SEP #$20
07:F8CE   8   8   JSL $02D928       ; $02:D928 clears the words at +$00, +$02 and +$0E. It leaves the separate completion bits and map changes intact.
07:F8D2   8   8   RTS               ; Return to the outer RTL.
```

### 07:F8D3

Test a one-sided horizontal threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:F8D3   8   8   SEP #$20
07:F8D5   8   8   LDA #$40
07:F8D7   8   8   STA $3B           ; Write only the low byte $40 for a wide strip.
07:F8D9   8   8   LDA $35
07:F8DB   8   8   BEQ $07:F8E1      ; A zero width flag keeps $40.
07:F8DD   8   8   LDA #$32
07:F8DF   8   8   STA $3B           ; A narrow strip writes $32 instead.
07:F8E1   8   8   REP #$20          ; Use a word accumulator for both subtraction and comparison.
07:F8E3  16   8   LDA $05
07:F8E5  16   8   SEC
07:F8E6  16   8   SBC $09DD         ; Subtract player integer X from actor integer X. There is no absolute value, vertical gate or player-state test here.
07:F8E9  16   8   CMP $3B           ; CMP reads the word at +$3B, including +$3C. Only the low byte was initialized above.
07:F8EB  16   8   SEP #$20          ; SEP narrows A without changing N from the comparison.
07:F8ED   8   8   BMI $07:F8F0      ; Arm if bit 15 of the wrapped result actorX minus playerX minus threshold is set. With +$3C zero in ordinary room coordinates, equality still waits.
07:F8EF   8   8   RTS               ; Reevaluate each waiting update.
```

### 07:F8F0

Arm the first eight-update interval.

```asm
; Source    M   X   Instruction       Interpretation
07:F8F0   8   8   LDA #$08
07:F8F2   8   8   STA $34           ; Load eight without decrementing it on the admission pass.
07:F8F4   8   8   STZ $36           ; Start from completed count zero.
07:F8F6   8   8   LDA #$02
07:F8F8   8   8   STA $02           ; Enter stepping. The player position is no longer consulted by this local controller.
07:F8FA   8   8   RTS
```

### 07:F8FB

Check the inclusive step bound and refresh horizontal shake.

```asm
; Source    M   X   Instruction       Interpretation
07:F8FB   8   8   SEP #$20
07:F8FD   8   8   LDY $0B
07:F8FF   8   8   LDA $C5CC,Y       ; Re-read the packed byte for the current subtype.
07:F902   8   8   AND #$7F          ; Keep the low seven bits as the highest permitted zero-based step.
07:F904   8   8   CMP $36           ; Compare the limit against completed count, in that order.
07:F906   8   8   BMI $07:F937      ; For these small counts, branch only when completed exceeds the limit. Equality still processes one full step.
07:F908   8   8   LDA #$10
07:F90A   8   8   LDX #$01          ; X is set to one, but the called preset replaces X with three.
07:F90C   8   8   JSL $04D577       ; Refresh the horizontal shake preset with duration $10 before every countdown decrement, not just when the row changes. The service returns in byte mode.
07:F910   8   8   DEC $34           ; Decrement once per active pass.
07:F912   8   8   BEQ $07:F915      ; At zero apply three rows.
07:F914   8   8   RTS               ; A nonzero timer returns without changing the map.
```

### 07:F915

Apply three rows in a fixed order and advance a net sixteen pixels.

```asm
; Source    M   X   Instruction       Interpretation
07:F915   8   8   REP #$20
07:F917  16   8   LDA $08
07:F919  16   8   SEC
07:F91A  16   8   SBC #$0020        ; Subtract 32 from integer Y before the three calls.
07:F91D  16   8   STA $08           ; Store the temporary Y without changing +$07.
07:F91F  16   8   SEP #$20
07:F921   8   8   LDY #$00
07:F923   8   8   JSR $F944         ; Y index zero picks the first solid row. Relative to the original Y the write is at -16.
07:F926   8   8   LDY #$02
07:F928   8   8   JSR $F944         ; Index two picks the second solid row at the original Y.
07:F92B   8   8   LDY #$04
07:F92D   8   8   JSR $F944         ; Index four picks the lethal row at original Y plus 16. Each call changes the actor Y itself.
07:F930   8   8   INC $36           ; Count one complete step only after all three writes.
07:F932   8   8   LDA #$08
07:F934   8   8   STA $34           ; Reload eight. A separate update will determine whether the last step was already completed.
07:F936   8   8   RTS
```

### 07:F937

Record completion before clearing the actor.

```asm
; Source    M   X   Instruction       Interpretation
07:F937   8   8   LDY $0B
07:F939   8   8   LDA $C5C4,Y       ; Load the same subtype mask used on entry.
07:F93C   8   8   TSB $1F54         ; TSB sets just that bit of $1F54. No other completion bits are cleared.
07:F93F   8   8   LDA #$04
07:F941   8   8   STA $01           ; Select outer mode four for the next pass. No final shake call occurs on this branch.
07:F943   8   8   RTS
```

### 07:F944

Choose one of two patch columns and send the absolute origin.

```asm
; Source    M   X   Instruction       Interpretation
07:F944   8   8   REP #$20
07:F946  16   8   LDA #$0018
07:F949  16   8   STA $39           ; Use 24 pixels of leftward offset by default.
07:F94B  16   8   SEP #$20
07:F94D   8   8   LDA $C5BE,Y       ; Even selectors at $06:C5BE+Y are $11, $00 and $02 for Y=0,2,4.
07:F950   8   8   STA $3D           ; Cache the patch ID.
07:F952   8   8   LDA $35
07:F954   8   8   BEQ $07:F964      ; Wide strips keep this ID and 24-pixel offset.
07:F956   8   8   LDA $C5BF,Y       ; Adjacent selectors at $06:C5BF+Y are $12, $01 and $03.
07:F959   8   8   STA $3D
07:F95B   8   8   REP #$20
07:F95D  16   8   LDA #$0010
07:F960  16   8   STA $39           ; Narrow strips use a 16-pixel offset.
07:F962  16   8   SEP #$20
07:F964   8   8   TYA
07:F965   8   8   ASL A
07:F966   8   8   ASL A
07:F967   8   8   TAY               ; The incoming Y index is multiplied by four. The patch resolver overwrites Y using the A selector.
07:F968   8   8   REP #$21
07:F96A  16   8   LDA $05
07:F96C  16   8   SEC
07:F96D  16   8   SBC $39           ; Subtract the chosen pixel offset from the fixed horizontal position.
07:F96F  16   8   STA $002C         ; Store patch X in absolute scratch $002C, distinct from actor +$2C.
07:F972  16   8   LDA $08
07:F974  16   8   CLC
07:F975  16   8   ADC #$0010        ; Add sixteen to the current integer Y before each patch.
07:F978  16   8   STA $08           ; Commit the new actor Y.
07:F97A  16   8   STA $002E         ; Pass the same Y in absolute scratch $002E.
07:F97D  16   8   AND #$00FF
07:F980  16   8   SEP #$20
07:F982   8   8   LDA $3D           ; A is the byte-sized patch ID, replacing the low result of the preceding AND.
07:F984   8   8   JSL $02C411       ; The map service sets its own data bank and direct page, then restores both and the input status.
07:F988   8   8   RTS               ; Return for the next row or the count update.
```

### 04:D577

Select the horizontal shake preset used here.

```asm
; Source    M   X   Instruction       Interpretation
04:D577   8   8   PHP               ; Preserve caller status.
04:D578   8   8   SEP #$30
04:D57A   8   8   LDX #$03          ; Replace the incoming X value with three.
04:D57C   8   8   LDY #$01          ; Select Y value one.
04:D57E   8   8   BRA $04:D583      ; Enter the shared initializer with unchanged A=$10.
```

### 04:D583

Restart a single shake clock on every active countdown pass.

```asm
; Source    M   X   Instruction       Interpretation
04:D583   8   8   STA $1E89         ; Write duration sixteen.
04:D586   8   8   STX $1E92         ; Store parameter three.
04:D589   8   8   STY $1E8E         ; Store one in each of $1E8E and $1E90.
04:D58C   8   8   STY $1E90
04:D58F   8   8   STZ $1E94         ; Reset $1E94.
04:D592   8   8   LDA #$01
04:D594   8   8   TSB $1E88         ; Set bit zero in the common shake mask without clearing the other direction.
04:D597   8   8   PLP               ; Restore the saved status.
```

### 04:D598

Return in the byte mode of the strip controller.

```asm
; Source    M   X   Instruction       Interpretation
04:D598   8   8   RTL               ; The caller immediately decrements its own timer.
```

### 02:C411

Resolve the current stage and the selected patch through bank $05.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Save the incoming widths.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the patch ID and keep this byte offset in Y.
02:C419   8   8   TAY
02:C41A   8   8   PHD               ; Save the actor direct page and data bank.
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Select data bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero for the scratch words supplied by the actor.
02:C424   8   8   REP #$31          ; Widen A and indexes and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Double stage $0A to form index $14.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the stage-relative offset $0082 from $05:E74D to twice the selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; At $05:E7BB + 2 times selector read the absolute patch word in bank $05.
02:C436  16  16   STA $20           ; Store the pointer for the patch reader.
```

### 02:C467

Interpret the run lengths of the six selected patches.

```asm
; Source    M   X   Instruction       Interpretation
02:C467  16  16   STZ $1FE6
02:C46A  16  16   STZ $1FE4
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA
02:C473  16  16   LDA ($20),Y       ; After the foreground header byte, these records contain a single run with control byte $88 or $86.
02:C475  16  16   AND #$007F        ; Mask to eight or six before shifting. The next zero control terminates the list.
02:C478  16  16   BEQ $02:C4EB      ; Return on the terminating control.
02:C47A  16  16   LSR A             ; Halve the masked control to get four or three cells.
02:C47B  16  16   BCC $02:C486      ; Bit zero is clear in all six, leaving the axis offset at zero for X.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08           ; Keep the horizontal step parameter.
02:C488  16  16   STA $0A           ; Store the cell count.
```

### 02:C4BD

Write foreground cells and advance along X.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; The six selected headers use foreground base offset zero.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read the next two-byte map ID from the run.
02:C4C4  16  16   STA $7E2800,X     ; Write to the foreground map in work RAM. Collision is determined by the new ID.
02:C4C8  16  16   JSR $C4EF         ; The shared refresh path is outside this review.
02:C4CB  16  16   INC $24           ; Advance the data pointer by two bytes.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; For the selected controls this offset is zero, selecting the X word.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Increase the horizontal sample by sixteen pixels per cell.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; One fewer cell remains.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat the position lookup while the count is nonzero.
```

### 02:C4EB

Restore the actor execution context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore the previous data bank.
02:C4EC  16  16   PLD               ; Restore D to the original actor slot.
02:C4ED  16  16   PLP               ; Restore the status saved at entry.
```

### 02:C4EE

Return from the foreground map service.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; The strip caller regains byte registers.
```

### 80:BEC4

Build the three-byte stage-directory displacement.

```asm
; Source    M   X   Instruction       Interpretation
80:BEC4   8   8   STA $0000         ; The stage selector at $80:BE98 passes stage $0A unchanged. Store it temporarily.
80:BEC7   8   8   ASL A
80:BEC8   8   8   CLC
80:BEC9   8   8   ADC $0000         ; Add the original stage to twice its value to obtain $1E.
80:BECC   8   8   TAX               ; X is the byte offset used by the level loader.
80:BECD   8   8   RTS
```

### 80:BD3D

Load the stage collision directory pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:BD3D  16   8   LDA $8B6F,X       ; Use $06:8B6F + $1E, mirrored at $86:8B8D. The word is $F12B.
80:BD40  16   8   STA $09C2         ; Store the low two pointer bytes.
80:BD43  16   8   SEP #$20          ; Load bank bytes with byte A.
80:BD45   8   8   LDA $8B02,X
80:BD48   8   8   STA $09C7
80:BD4B   8   8   LDA $8B71,X       ; Read the collision bank $14 from the third byte of the same entry.
80:BD4E   8   8   STA $09C4         ; Complete the pointer $14:F12B. Here map ID $38 has collision $3F and the other selected map IDs have $3B.
```

## Sources

- `EnemyExtractor/Data/catalog.json`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `docs/levels/native-stage-variants.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/Demos/X3MovieShake.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/enemies/common-enemy-inventory.json`

## Open questions

- With ordinary nonwrapping coordinates and +$3C zero, the first eligible integer player X values are 1121, 1249, 1313, 1441, 1511, 1559, 1703 and 1751 in subtype order. Whether +$3C is always zero at allocation was not established. The exact sign-bit comparison is documented instead of assuming a fixed threshold for every reused slot.
- Each admitted strip requires 24, 32 or 40 stepping passes. One more stepping call sets the bit, then a separate outer call clears the slot. The final lethal-row Y values computed from the eight placements are 1856, 1856, 1872, 1856, 1872, 1888, 1872 and 1856. These are static coordinate calculations. Slot contention, interruptions and actual player contact were not emulated.
- The stage package retains the eight placements as original_object. LevelEntityLoader sends these entries to AddObjectEvent. The fallback for $36 there is X1-only. No X3 registration was identified in the reviewed roster and common enemy inventory. This does not rule out other optional modules or establish runtime behavior.
- Collision classifications come from the stage-specific directory and the local CollisionData enum. The $1F54 reset lifetime, map preservation after room reload, camera update schedule and final damage response remain unverified. No controller or map edits were made.
