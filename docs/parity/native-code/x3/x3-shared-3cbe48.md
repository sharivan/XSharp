# X3 — Volt Kurageil port transfer queue and its interrupt reader

All seven JSR operands point to $3C:BE48 in program bank $3C. The caller supplies a zero-based transfer selector in 8-bit A. The routine expands a terminated list of byte runs into the shared $0600 buffer and publishes its new end offset in $00A5. The interrupt code copied from bank $08 to bank $7E later consumes that buffer. A normal lower-right close uses selector 8. If the linked body is gone or in mode 4 while that port is selected, the cleanup lookup instead requests 6, whose destination range belongs to the upper-right port.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Volt Kurageil port direct page | +$01 | 1 | Actor mode. When the linked body is absent or in mode 4 the local port enters mode 4, after selected-port cleanup if applicable. | `3C:B5FD`, `3C:B91A` |
| Volt Kurageil port direct page | +$03 | 1 | Even step offset within the current role's table. Opening and closing branches update it separately from the transfer selector. | `3C:B9D1`, `3C:B9F6`, `3C:BA76`, `3C:BA81`, `3C:BB28`, `3C:BB42`, `3C:BBAB` |
| Volt Kurageil port direct page | +$0B | 1 | Role 0 is the core. Ports 1 and 2 are upper left and right, 3 bottom, 4 and 5 lower left and right. Selection formulas and cleanup use these byte roles directly. | `3C:B8E7`, `3C:B8FD`, `3C:BAA6`, `3C:BB20`, `3C:BB63`, `3C:BB9D`, `3C:BEA7` |
| Volt Kurageil port direct page | +$0F | 1 | Bit 7 gates the bottom and upper closing requests. The lower pair uses a shared return latch instead. | `3C:BA5D`, `3C:BB16` |
| Volt Kurageil port direct page | +$39 | 1 | Per-port countdown. Bottom closes after decrement below zero. Upper delays advance on exact zero. | `3C:BA3F`, `3C:BA4A`, `3C:BAF2`, `3C:BAF8`, `3C:BB03` |
| Volt Kurageil port direct page | +$3E | 2 | Linked body direct page read with 16-bit X. Owner +$00 and +$01 determine whether cleanup replaces normal dispatch. | `3C:B8ED`, `3C:B8EF`, `3C:B8F4` |
| Shared bank $7F | +$CD90 | 1 | Selected port byte. The ordinary closing callers clear it after appending. The owner-loss caller tests it before appending. | `3C:B90B`, `3C:B9E8`, `3C:BA72`, `3C:BA96`, `3C:BB2C`, `3C:BB53`, `3C:BBA7` |
| Shared bank $7F | +$CD96 | 1 | Nonzero returning-shot latch permits normal lower closure. | `3C:BB97`, `3C:BB9B` |
| Low RAM with D = 0 | +$00 | 1 | Initially the selector via absolute addressing. After changing D the same byte holds the remaining run length and reaches zero after the final run. | `3C:BE49`, `3C:BE64`, `3C:BE85` |
| Low RAM with D = 0 | +$10 | 2 | Little-endian list base in the active data bank $06. Indirect reads add the 8-bit Y offset for lengths, addresses and payload bytes. | `3C:BE57`, `3C:BE60`, `3C:BE72`, `3C:BE7E` |
| Low RAM with D = 0 | +$A5 | 1 | Byte cursor shared between producer and interrupt reader. Existing contents are preserved until the new end is committed. The consumer clears it after draining. | `3C:BE5C`, `3C:BE8B`, `08:827F`, `08:82C6`, `08:82CA` |
| Queue record at $0600 + header offset | +$00 | 1 | VRAM increment mode $80. Supplied by the writer, absent from the source list. | `3C:BE6C`, `08:8290`, `08:8293` |
| Queue record at $0600 + header offset | +$01 | 2 | Little-endian VRAM word address copied by one 16-bit store after incrementing X. | `3C:BE72`, `3C:BE74`, `08:8296`, `08:829C` |
| Queue record at $0600 + header offset | +$03 | 1 | Number of following bytes. Nonzero and even for all ten lists. The consumer advances by 4 plus this count. | `3C:BE66`, `08:82A2`, `08:82A5`, `08:82C0` |
| Queue record at $0600 + header offset | +$04 | 1 | First byte of the variable-length payload. The transfer engine consumes exactly the preceding count. | `3C:BE80`, `08:82AF`, `08:82BC` |
| ROM list run in bank $06 | +$00 | 1 | Byte count n. Zero ends the list without an address or payload. | `3C:BE60`, `3C:BE62` |
| ROM list run in bank $06 | +$01 | 2 | Destination in word units, passed unchanged into the queue header. | `3C:BE69`, `3C:BE72` |
| ROM list run in bank $06 | +$03 | 1 | First of n data bytes. Y advances through each byte to the next run count. | `3C:BE7E`, `3C:BE83`, `3C:BE85` |
| ROM bank $06 | +$C97E | 6 | Cleanup map, indexed by raw role 0..5. Role 5 requests selector 6, sharing role 2's closing list. | `3C:BEA9` |
| ROM bank $06 | +$C984 | 20 | Ten little-endian addresses in the same bank. Selectors 0..4 open the five ports. Selectors 5..9 close the matching ordinary port. | `3C:BE4C`, `3C:BE54` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:C984` | `98 C9` | `06` | `06:C998` | `3C:BE54` | Selector 0. Open upper left. 6 runs, 19 distinct word addresses, 62 queued bytes. Source terminator at Y = $38. |
| `06:C986` | `D1 C9` | `06` | `06:C9D1` | `3C:BE54` | Selector 1. Open upper right. 6 runs, 19 distinct word addresses, 62 queued bytes. Source terminator at Y = $38. |
| `06:C988` | `0A CA` | `06` | `06:CA0A` | `3C:BE54` | Selector 2. Open lower left. 6 runs, 34 distinct word addresses, 92 queued bytes. Source terminator at Y = $56. |
| `06:C98A` | `61 CA` | `06` | `06:CA61` | `3C:BE54` | Selector 3. Open lower right. 6 runs, 34 distinct word addresses, 92 queued bytes. Source terminator at Y = $56. |
| `06:C98C` | `B8 CA` | `06` | `06:CAB8` | `3C:BE54` | Selector 4. Open bottom. 5 runs, 32 distinct word addresses, 84 queued bytes. Source terminator at Y = $4F. |
| `06:C98E` | `08 CB` | `06` | `06:CB08` | `3C:BE54` | Selector 5. Close upper left. 6 runs, 19 distinct word addresses, 62 queued bytes. Source terminator at Y = $38. |
| `06:C990` | `41 CB` | `06` | `06:CB41` | `3C:BE54` | Selector 6. Close upper right and also serve role 5 on selected-port cleanup. 6 runs, 19 distinct word addresses, 62 queued bytes. Source terminator at Y = $38. |
| `06:C992` | `7A CB` | `06` | `06:CB7A` | `3C:BE54` | Selector 7. Close lower left. 6 runs, 34 distinct word addresses, 92 queued bytes. Source terminator at Y = $56. |
| `06:C994` | `D1 CB` | `06` | `06:CBD1` | `3C:BE54` | Selector 8. Close lower right. 6 runs, 34 distinct word addresses, 92 queued bytes. Source terminator at Y = $56. |
| `06:C996` | `28 CC` | `06` | `06:CC28` | `3C:BE54` | Selector 9. Close bottom. 5 runs, 32 distinct word addresses, 84 queued bytes. Source terminator at Y = $4F. |
| `80:FAC3` | `79 FC` | `80` | `80:FC79` | `80:DD24` | Actor $4A in the bank $80 mirror. |
| `80:FC7A` | `FD B5 3C` | encoded | `3C:B5FD` | `80:FC79` | Long call to the body and attached ports. |
| `3C:B605` | `E7 B8` | `3C` | `3C:B8E7` | `3C:B5FF` | Active mode uses the role router. |
| `3C:B921` | `2D B9` | `3C` | `3C:B92D` | `3C:B901` | Byte offset $00 in the program-bank table at $B921. Core role 0. |
| `3C:B923` | `81 BA` | `3C` | `3C:BA81` | `3C:B901` | Byte offset $02 in the program-bank table at $B921. Upper left, role 1. |
| `3C:B925` | `81 BA` | `3C` | `3C:BA81` | `3C:B901` | Byte offset $04 in the program-bank table at $B921. Upper right, role 2. |
| `3C:B927` | `D1 B9` | `3C` | `3C:B9D1` | `3C:B901` | Byte offset $06 in the program-bank table at $B921. Bottom, role 3. |
| `3C:B929` | `42 BB` | `3C` | `3C:BB42` | `3C:B901` | Byte offset $08 in the program-bank table at $B921. Lower left, role 4. |
| `3C:B92B` | `42 BB` | `3C` | `3C:BB42` | `3C:B901` | Byte offset $0A in the program-bank table at $B921. Lower right, role 5. |
| `3C:B914` | `A7 BE` | `3C` | `3C:BEA7` | `3C:B913` | Selected port cleanup only. |
| `3C:B9DE` | `E8 B9` | `3C` | `3C:B9E8` | `3C:B9D3` | Byte offset $00 in the program-bank table at $B9DE. Bottom opening. |
| `3C:B9E0` | `08 BA` | `3C` | `3C:BA08` | `3C:B9D3` | Byte offset $02 in the program-bank table at $B9DE. Opening animation. |
| `3C:B9E2` | `23 BA` | `3C` | `3C:BA23` | `3C:B9D3` | Byte offset $04 in the program-bank table at $B9DE. Launch sequence. |
| `3C:B9E4` | `4A BA` | `3C` | `3C:BA4A` | `3C:B9D3` | Byte offset $06 in the program-bank table at $B9DE. Closing delay. |
| `3C:B9E6` | `5D BA` | `3C` | `3C:BA5D` | `3C:B9D3` | Byte offset $08 in the program-bank table at $B9DE. Bottom close. |
| `3C:BA8A` | `96 BA` | `3C` | `3C:BA96` | `3C:BA83` | Byte offset $00 in the program-bank table at $BA8A. Upper opening. |
| `3C:BA8C` | `BA BA` | `3C` | `3C:BABA` | `3C:BA83` | Byte offset $02 in the program-bank table at $BA8A. Spiral requests. |
| `3C:BA8E` | `F2 BA` | `3C` | `3C:BAF2` | `3C:BA83` | Byte offset $04 in the program-bank table at $BA8A. First delay. |
| `3C:BA90` | `03 BB` | `3C` | `3C:BB03` | `3C:BA83` | Byte offset $06 in the program-bank table at $BA8A. Second delay. |
| `3C:BA92` | `16 BB` | `3C` | `3C:BB16` | `3C:BA83` | Byte offset $08 in the program-bank table at $BA8A. Upper close. |
| `3C:BA94` | `39 BB` | `3C` | `3C:BB39` | `3C:BA83` | Byte offset $0A in the program-bank table at $BA8A. Hold. |
| `3C:BB4B` | `53 BB` | `3C` | `3C:BB53` | `3C:BB44` | Byte offset $00 in the program-bank table at $BB4B. Lower opening. |
| `3C:BB4D` | `78 BB` | `3C` | `3C:BB78` | `3C:BB44` | Byte offset $02 in the program-bank table at $BB4B. Returning shot request. |
| `3C:BB4F` | `97 BB` | `3C` | `3C:BB97` | `3C:BB44` | Byte offset $04 in the program-bank table at $BB4B. Return wait and close. |
| `3C:BB51` | `B2 BB` | `3C` | `3C:BBB2` | `3C:BB44` | Byte offset $06 in the program-bank table at $BB4B. Hold. |
| `3C:BA05` | `48 BE` | `3C` | `3C:BE48` | `3C:BA04` | Same-bank JSR with A8/X8. Bottom open, index 4. |
| `3C:BA6E` | `48 BE` | `3C` | `3C:BE48` | `3C:BA6D` | Same-bank JSR with A8/X8. Bottom close, index 9. |
| `3C:BAAA` | `48 BE` | `3C` | `3C:BE48` | `3C:BAA9` | Same-bank JSR with A8/X8. Upper open, role minus one. |
| `3C:BB26` | `48 BE` | `3C` | `3C:BE48` | `3C:BB25` | Same-bank JSR with A8/X8. Upper close, role plus four. |
| `3C:BB68` | `48 BE` | `3C` | `3C:BE48` | `3C:BB67` | Same-bank JSR with A8/X8. Lower open, role minus two. |
| `3C:BBA3` | `48 BE` | `3C` | `3C:BE48` | `3C:BBA2` | Same-bank JSR with A8/X8. Lower close, role plus three. |
| `3C:BEAD` | `48 BE` | `3C` | `3C:BE48` | `3C:BEAC` | Same-bank JSR with A8/X8. Selected port cleanup, byte lookup by role. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `06:8075` | Long target in the stub copied to the native NMI vector destination. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Relocated interrupt dispatch, source $08:82E0. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Byte offset $00 in the runtime table at $7E:22F2, copied from $08:82F2. Check the shared transfer gates. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Byte offset $02 in the runtime table at $7E:22F2, copied from $08:82F2. Join the same gate check. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Byte offset $04 in the runtime table at $7E:22F2, copied from $08:82F2. Enter the transfer services directly. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Runtime queue service. The code source is $08:819D. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Runtime queue service. The code source is $08:819D. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Runtime shortcut to the queue checks at source $08:8236. |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Tail jump in the WRAM copy. Target source $08:844E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:BE48

Expand one selected list into the pending transfer queue

```asm
; Source    M   X   Instruction       Interpretation
3C:BE48   8   8   PHD               ; Entry A8, X8, Y8. Save the actor direct page. This code never widens the index registers.
3C:BE49   8   8   STA $0000         ; Absolute store to low RAM $0000 under DBR $06. This is not actor +$00. The first nonempty run reuses this byte.
3C:BE4C   8   8   ASL A             ; Double the selector for the 16-bit table. This ASL sets C from bit 7. No later instruction here changes carry.
3C:BE4D   8   8   TAY               ; Y is the doubled byte offset for this one lookup.
3C:BE4E   8   8   PEA $0000
3C:BE51   8   8   PLD               ; Switch direct page to zero using the pushed literal.
3C:BE52   8   8   REP #$20
3C:BE54  16   8   LDA $C984,Y       ; A16. DBR $06 selects the word table at $06:C984,Y. The ten observed indices need no bank crossing.
3C:BE57  16   8   STA $0010         ; Store the little-endian list pointer in $0010..11.
3C:BE5A  16   8   SEP #$20          ; Back to A8 for the count and data bytes.
3C:BE5C   8   8   LDX $A5           ; X starts at the existing end offset. Earlier requests are retained.
3C:BE5E   8   8   LDY #$00          ; Y now measures bytes from the selected list base.
3C:BE60   8   8   LDA ($10),Y       ; Read count at DBR:($10)+Y, using the bank of the data table.
3C:BE62   8   8   BEQ $3C:BE8B      ; Zero terminates the entire list. No end record is appended.
3C:BE64   8   8   STA $00           ; Use $0000 as the remaining byte count.
3C:BE66   8   8   STA $0603,X       ; Store length in header byte 3 before writing the other fields.
3C:BE69   8   8   INY
3C:BE6A   8   8   LDA #$80
3C:BE6C   8   8   STA $0600,X       ; Header byte 0 is $80, later consumed as the VRAM increment mode.
3C:BE6F   8   8   INX
3C:BE70   8   8   REP #$20
3C:BE72  16   8   LDA ($10),Y       ; Read the next two bytes as a VRAM word address with A16.
3C:BE74  16   8   STA $0600,X       ; After the first INX, write that word into header bytes 1 and 2.
3C:BE77  16   8   SEP #$20
3C:BE79   8   8   INX               ; Advance three more destination bytes to skip the saved count and reach data.
3C:BE7A   8   8   INX
3C:BE7B   8   8   INX
3C:BE7C   8   8   INY               ; Advance two source bytes past the destination word.
3C:BE7D   8   8   INY
3C:BE7E   8   8   LDA ($10),Y       ; Copy one byte from the list under DBR $06.
3C:BE80   8   8   STA $0600,X       ; Append at the current destination offset.
3C:BE83   8   8   INY
3C:BE84   8   8   INX
3C:BE85   8   8   DEC $00           ; One DEC per byte. Each run consumes 3+n source bytes and 4+n queue bytes.
3C:BE87   8   8   BNE $3C:BE7E
3C:BE89   8   8   BRA $3C:BE60      ; Y already points at the next count. X is the next free queue offset.
```

### 3C:BE8B

Commit the pending length and restore the actor

```asm
; Source    M   X   Instruction       Interpretation
3C:BE8B   8   8   STX $A5           ; Publish X as the new byte cursor only after reaching the zero count.
3C:BE8D   8   8   PLD               ; Restore D. PLD sets N and Z from the saved direct page, replacing the count test flags.
3C:BE8E   8   8   RTS               ; RTS with low A zero, X at the new end, Y on the terminator, M8/X8. C is clear for 0..9. DBR is unchanged. No caller tests a result flag.
```

### 80:FC79

Stage actor veneer for $4A

```asm
; Source    M   X   Instruction       Interpretation
80:FC79   8   8   JSL $3CB5FD       ; The $80:FAC3 word selects this stub. JSL explicitly establishes program bank $3C.
80:FC7D   8   8   RTS
```

### 80:DD20

Actor directory lookup

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; Read actor ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Word at $80:FA2F + 2 * $4A reaches the stub.
```

### 3C:B5FD

Actor mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
3C:B5FD   8   8   LDX $01           ; Mode is a raw even byte offset.
3C:B5FF   8   8   JSR ($B603,X)     ; Active mode 2 indexes $3C:B605.
3C:B602   8   8   RTL
```

### 3C:B8E7

Check the linked core before routing by role

```asm
; Source    M   X   Instruction       Interpretation
3C:B8E7   8   8   LDA $0B
3C:B8E9   8   8   BEQ $3C:B8FD      ; Core role 0 skips the parent check.
3C:B8EB   8   8   REP #$10
3C:B8ED   8  16   LDX $3E           ; For roles 1..5, read the 16-bit parent direct page.
3C:B8EF   8  16   LDA $0000,X
3C:B8F2   8  16   BEQ $3C:B909      ; An empty owner takes the cleanup branch.
3C:B8F4   8  16   LDA $0001,X
3C:B8F7   8  16   CMP #$04
3C:B8F9   8  16   BEQ $3C:B909      ; So does owner mode 4.
3C:B8FB   8  16   SEP #$10          ; Restore 8-bit X before the role dispatch.
3C:B8FD   8   8   LDA $0B
3C:B8FF   8   8   ASL A             ; Double +$0B for the program-bank word table.
3C:B900   8   8   TAX
3C:B901   8   8   JSR ($B921,X)     ; Role selects a controller, not a transfer index.
3C:B904   8   8   LDA $0B
3C:B906   8   8   BEQ $3C:B908
3C:B908   8   8   RTS
```

### 3C:B909

Remove a port after owner loss or defeat

```asm
; Source    M   X   Instruction       Interpretation
3C:B909   8  16   SEP #$10          ; This branch receives X16 from the parent lookup and switches back to X8.
3C:B90B   8   8   LDA $7FCD90       ; Compare selected role in shared WRAM with this port.
3C:B90F   8   8   CMP $0B
3C:B911   8   8   BNE $3C:B916      ; Unselected ports bypass the transfer.
3C:B913   8   8   JSR $BEA7         ; Run the cleanup lookup even if the ordinary close has not started.
3C:B916   8   8   LDA #$04
3C:B918   8   8   STA $3B
3C:B91A   8   8   STA $01           ; Switch the local slot to mode 4, clearing both lower states. This path does not clear the shared selected-role byte.
3C:B91C   8   8   STZ $02
3C:B91E   8   8   STZ $03
3C:B920   8   8   RTS
```

### 3C:BEA7

Use a separate cleanup selector table

```asm
; Source    M   X   Instruction       Interpretation
3C:BEA7   8   8   LDX $0B           ; X receives the byte role directly, without doubling.
3C:BEA9   8   8   LDA $C97E,X       ; Read the DBR $06 byte table at $C97E. Entries for roles 1..5 are 5,6,9,7,6. The role-0 entry 9 is bypassed by the owner check.
3C:BEAC   8   8   JSR $BE48         ; Append cleanup from the table. For role 5 this reaches $06:CB41 instead of the ordinary $06:CBD1.
3C:BEAF   8   8   RTS               ; Return to the mode-4 transition.
```

### 3C:B9D1

Bottom transfer routing

```asm
; Source    M   X   Instruction       Interpretation
3C:B9D1   8   8   LDX $03
3C:B9D3   8   8   JSR ($B9DE,X)     ; Step offsets 0 and 8 eventually request the two transfers.
3C:B9D6   8   8   JSL $04CB74       ; Check weapons after the dispatched step.
3C:B9DA   8   8   JSR $BE2A         ; Refresh position after state processing.
3C:B9DD   8   8   RTS
```

### 3C:B9E8

Activate the bottom port

```asm
; Source    M   X   Instruction       Interpretation
3C:B9E8   8   8   LDA $7FCD90
3C:B9EC   8   8   CMP #$03          ; Require selected role 3.
3C:B9EE   8   8   BNE $3C:BA07
3C:B9F0   8   8   LDA #$02
3C:B9F2   8   8   STA $12
3C:B9F4   8   8   LDA #$02
3C:B9F6   8   8   STA $03           ; Set step 2 before appending the opening.
3C:B9F8   8   8   LDA #$05
3C:B9FA   8   8   STA $3A           ; Seed the descending attack index at 5.
3C:B9FC   8   8   LDA #$04
3C:B9FE   8   8   JSL $04B967       ; The animation service preserves caller widths.
3C:BA02   8   8   LDA #$04          ; A = 4 is the transfer selector.
3C:BA04   8   8   JSR $BE48         ; Append selector 4 and return immediately.
3C:BA07   8   8   RTS
```

### 3C:BA3D

Arm the bottom closing delay

```asm
; Source    M   X   Instruction       Interpretation
3C:BA3D   8   8   LDA #$50
3C:BA3F   8   8   STA $39           ; Start at 80.
3C:BA41   8   8   LDA #$06
3C:BA43   8   8   STA $03           ; Step 6 runs the signed countdown.
3C:BA45   8   8   JSL $02D636
3C:BA49   8   8   RTS
```

### 3C:BA4A

Wait for bottom closure

```asm
; Source    M   X   Instruction       Interpretation
3C:BA4A   8   8   DEC $39
3C:BA4C   8   8   BPL $3C:BA58      ; Zero is still nonnegative. Enter the closing script on decrement 81, when 0 becomes $FF.
3C:BA4E   8   8   LDA #$08
3C:BA50   8   8   JSL $04B967
3C:BA54   8   8   LDA #$08
3C:BA56   8   8   STA $03           ; Step 8 waits for script completion.
3C:BA58   8   8   JSL $02D636
3C:BA5C   8   8   RTS
```

### 3C:BA5D

Close the bottom port

```asm
; Source    M   X   Instruction       Interpretation
3C:BA5D   8   8   LDA $0F
3C:BA5F   8   8   BPL $3C:BA78      ; Without bit 7 skip the transfer and continue animation and submission.
3C:BA61   8   8   LDA #$03
3C:BA63   8   8   JSL $04B967
3C:BA67   8   8   LDA #$0C
3C:BA69   8   8   STA $12
3C:BA6B   8   8   LDA #$09          ; Use constant 9.
3C:BA6D   8   8   JSR $BE48         ; Append the normal bottom close.
3C:BA70   8   8   LDA #$00
3C:BA72   8   8   STA $7FCD90       ; Clear the global selection.
3C:BA76   8   8   STZ $03           ; Reset step zero.
3C:BA78   8   8   JSL $04B94A
3C:BA7C   8   8   JSL $02D636
3C:BA80   8   8   RTS
```

### 3C:BA81

Upper transfer routing

```asm
; Source    M   X   Instruction       Interpretation
3C:BA81   8   8   LDX $03
3C:BA83   8   8   JSR ($BA8A,X)     ; Dispatch one of six upper steps.
3C:BA86   8   8   JSR $BE2A         ; Refresh position after the step.
3C:BA89   8   8   RTS
```

### 3C:BA96

Open an upper port

```asm
; Source    M   X   Instruction       Interpretation
3C:BA96   8   8   LDA $7FCD90
3C:BA9A   8   8   BEQ $3C:BAB4      ; No selection returns immediately.
3C:BA9C   8   8   CMP $0B
3C:BA9E   8   8   BNE $3C:BAB5      ; A different selected role moves this port to hold.
3C:BAA0   8   8   LDA #$01
3C:BAA2   8   8   JSL $04B967
3C:BAA6   8   8   LDA $0B           ; Subtract one from role 1 or 2.
3C:BAA8   8   8   DEC A
3C:BAA9   8   8   JSR $BE48         ; Append selector 0 or 1.
3C:BAAC   8   8   LDA #$02
3C:BAAE   8   8   STA $03           ; Move to step 2 and submit.
3C:BAB0   8   8   JSL $02D636
3C:BAB4   8   8   RTS
```

### 3C:BAB5

Hold an unselected upper port

```asm
; Source    M   X   Instruction       Interpretation
3C:BAB5   8   8   LDA #$0A          ; Use step $0A until selection clears.
3C:BAB7   8   8   STA $03
3C:BAB9   8   8   RTS
```

### 3C:BAF2

Finish the first upper delay

```asm
; Source    M   X   Instruction       Interpretation
3C:BAF2   8   8   DEC $39
3C:BAF4   8   8   BNE $3C:BAFE      ; Wait for the existing timer to become zero.
3C:BAF6   8   8   LDA #$70
3C:BAF8   8   8   STA $39           ; Set the second interval to 112.
3C:BAFA   8   8   LDA #$06
3C:BAFC   8   8   STA $03           ; Continue at step 6.
3C:BAFE   8   8   JSL $02D636
3C:BB02   8   8   RTS
```

### 3C:BB03

Start the upper closing animation

```asm
; Source    M   X   Instruction       Interpretation
3C:BB03   8   8   DEC $39
3C:BB05   8   8   BNE $3C:BB11      ; Wait for timer expiry.
3C:BB07   8   8   LDA #$07
3C:BB09   8   8   JSL $04B967
3C:BB0D   8   8   LDA #$08
3C:BB0F   8   8   STA $03           ; Enter step 8. No transfer until the script ends.
3C:BB11   8   8   JSL $02D636
3C:BB15   8   8   RTS
```

### 3C:BB16

Close an upper port

```asm
; Source    M   X   Instruction       Interpretation
3C:BB16   8   8   LDA $0F
3C:BB18   8   8   BPL $3C:BB30      ; Bit 7 gates the closing request.
3C:BB1A   8   8   LDA #$00
3C:BB1C   8   8   JSL $04B967
3C:BB20   8   8   LDA $0B
3C:BB22   8   8   CLC
3C:BB23   8   8   ADC #$04          ; Add four to role 1 or 2.
3C:BB25   8   8   JSR $BE48         ; Append selector 5 or 6.
3C:BB28   8   8   STZ $03           ; Reset the step.
3C:BB2A   8   8   LDA #$00
3C:BB2C   8   8   STA $7FCD90       ; Clear selection before submission and animation.
3C:BB30   8   8   JSL $02D636
3C:BB34   8   8   JSL $04B94A
3C:BB38   8   8   RTS
```

### 3C:BB39

Release upper hold

```asm
; Source    M   X   Instruction       Interpretation
3C:BB39   8   8   LDA $7FCD90
3C:BB3D   8   8   BNE $3C:BB41      ; Stay held while another role owns the attack.
3C:BB3F   8   8   STZ $03
3C:BB41   8   8   RTS
```

### 3C:BB42

Lower transfer routing

```asm
; Source    M   X   Instruction       Interpretation
3C:BB42   8   8   LDX $03
3C:BB44   8   8   JSR ($BB4B,X)     ; Dispatch by lower step, offsets 0 through 6.
3C:BB47   8   8   JSR $BE2A         ; Refresh position after the step.
3C:BB4A   8   8   RTS
```

### 3C:BB53

Open a lower port

```asm
; Source    M   X   Instruction       Interpretation
3C:BB53   8   8   LDA $7FCD90
3C:BB57   8   8   BEQ $3C:BB72      ; No selection means no transfer.
3C:BB59   8   8   CMP $0B
3C:BB5B   8   8   BNE $3C:BB73      ; A different selection enters lower hold.
3C:BB5D   8   8   LDA #$00
3C:BB5F   8   8   JSL $04B967
3C:BB63   8   8   LDA $0B           ; Subtract two from role 4 or 5.
3C:BB65   8   8   DEC A
3C:BB66   8   8   DEC A
3C:BB67   8   8   JSR $BE48         ; Append selector 2 or 3.
3C:BB6A   8   8   LDA #$02
3C:BB6C   8   8   STA $03           ; Advance to step 2 and submit.
3C:BB6E   8   8   JSL $02D636
3C:BB72   8   8   RTS
```

### 3C:BB73

Hold an unselected lower port

```asm
; Source    M   X   Instruction       Interpretation
3C:BB73   8   8   LDA #$06          ; Select step 6.
3C:BB75   8   8   STA $03
3C:BB77   8   8   RTS
```

### 3C:BB97

Close a lower port on the return latch

```asm
; Source    M   X   Instruction       Interpretation
3C:BB97   8   8   LDA $7FCD96
3C:BB9B   8   8   BEQ $3C:BBAD      ; Zero $7F:CD96 keeps waiting. No local countdown substitutes for this test.
3C:BB9D   8   8   LDA $0B
3C:BB9F   8   8   CLC
3C:BBA0   8   8   ADC #$03          ; Add three to role 4 or 5.
3C:BBA2   8   8   JSR $BE48         ; Append selector 7 or 8.
3C:BBA5   8   8   LDA #$00
3C:BBA7   8   8   STA $7FCD90       ; Clear selection.
3C:BBAB   8   8   STZ $03           ; Return to step zero.
3C:BBAD   8   8   JSL $02D636
3C:BBB1   8   8   RTS
```

### 3C:BBB2

Release lower hold

```asm
; Source    M   X   Instruction       Interpretation
3C:BBB2   8   8   LDA $7FCD90
3C:BBB6   8   8   BNE $3C:BBBA      ; Return to idle only after the shared selection clears.
3C:BBB8   8   8   STZ $03
3C:BBBA   8   8   RTS
```

### 00:801A

Startup installation of the queue reader and its interrupt vector

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08          ; Set DBR to $08 for the source copy.
00:801C   8   8   PHA
00:801D   8   8   PLB
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; ($8623 - $8000) rounded down to an even word offset is $0622.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Load source words backward from bank $08.
00:802E  16  16   STA $7E2000,X     ; Write to $7E:2000,X. The copied region covers $08:8000..8623 inclusive.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Two decrements per iteration include the word at offset zero.
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Restore DBR $06. Actor list reads also use this ordinary data bank.
00:803C   8   8   LDX #$0B
00:803E   8   8   LDA $8075,X       ; Read twelve bytes from $06:8075..8080.
00:8041   8   8   STA $1FF3,X       ; Install the interrupt stubs at $1FF3..1FFE. The native NMI vector at $00:FFEA contains $1FF3.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E
```

### 06:8075

Source of the installed NMI jump

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8075  00:1FF3   8   8   JML $7E2000       ; This instruction is copied to $00:1FF3 before execution. Its 24-bit target is $7E:2000. Incoming M/X do not affect JML.
```

### 08:8000

Interrupt entry at runtime $7E:2000

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Incoming widths depend on the interrupted instruction. Shown from an 8/8 caller. REP forces both to 16 and clears decimal mode before saving registers.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D to zero for shared storage.
08:800B  7E:200B  16  16   SEP #$30          ; Return A and indexes to eight bits.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; DBR = $06. Low RAM and I/O are mirrored in this bank.
08:8011  7E:2011   8   8   STZ $1E18
08:8014  7E:2014   8   8   INC $09CF
08:8017  7E:2017   8   8   LDA $4210
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100
08:8024  7E:2024   8   8   JSR $22E0         ; JSR $22E0 uses program bank $7E, from the ROM source at $08:8024.
```

### 08:82E0

Interrupt path selection at $7E:22E0

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default byte offset 4.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Nonzero $09D5 keeps that default.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise select by $09D1.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Indirect word table runs at $7E:22F2. Its original bytes are at $08:82F2.
```

### 08:82F8

Conditional service path at $7E:22F8

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209
08:8303  7E:2303   8   8   LDA $09CE         ; Check $09CE OR $09D0.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; If nonzero, bypass these two calls.
08:830B  7E:230B   8   8   JSR $2043
08:830E  7E:230E   8   8   JSR $219D         ; Call the queue service with 8-bit registers.
```

### 08:8332

Alternate interrupt offset

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Branch to the same gate check at runtime $7E:2303.
```

### 08:833F

Direct service path at $7E:233F

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Run the preceding interrupt service.
08:8342  7E:2342   8   8   JSR $219D         ; Then call the queue service without the $09CE/$09D0 test.
```

### 08:819D

Queue service at $7E:219D

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3
08:819F  7E:219F   8   8   BNE $08:81A4      ; Nonzero $A3 enters an earlier transfer pass.
08:81A1  7E:21A1   8   8   JMP $2236         ; With $A3 clear, skip directly to the next queue tests.
```

### 08:8234

Transition between pending transfer classes

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8  16   SEP #$30          ; Longer path restores eight-bit indexes.
08:8236  7E:2236   8   8   JSR $25D6         ; The $A3 shortcut enters here, already in 8/8.
08:8239  7E:2239   8   8   LDA $A4
08:823B  7E:223B   8   8   BEQ $08:827F      ; An empty $A4 queue branches to the $A5 reader. Otherwise $A4 is serviced first.
```

### 08:827A

End of the preceding transfer pass

Executed from `7E:227A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827A  7E:227A   8   8   STZ $A4           ; Clear the earlier cursor and its flag before falling through.
08:827C  7E:227C   8   8   STZ $1F38
```

### 08:827F

Consume the port-compatible queue at runtime $7E:227F

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5           ; D = 0. Read the byte end offset published by $3C:BE8B.
08:8281  7E:2281   8   8   BEQ $08:82CC      ; Zero skips the queue and enters the next service.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Channel 0 mode 1 alternates the two destination registers.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Target register $18 starts at $2118.
08:828D  7E:228D   8   8   CLC               ; Clear carry for the first record advance.
08:828E  7E:228E   8   8   LDX #$00          ; X begins at the first queued header.
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Header byte 0 goes to $2115. The producer supplies $80.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Header bytes 1 and 2 give the little-endian VRAM address via $2116 and $2117.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Header byte 3 is a byte count. Clear its high byte.
08:82A8  7E:22A8   8   8   STZ $4306
08:82AB  7E:22AB   8   8   INX
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Four increments have selected the payload. Form the source address $00:0600 + X.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303
08:82B7  7E:22B7   8   8   STZ $4304
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Start DMA channel 0. Transfer occurs here, separately from the actor.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Advance by the byte count just before the payload. On repeated iterations CPX was below the end for a valid packet.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; This is a carry self-branch, not ordinary queue wrapping. Normal packet accounting assumes the sum fits.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5           ; Compare the next header offset with the published cursor. No terminator byte is read here.
08:82C8  7E:22C8   8   8   BNE $08:8290
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the cursor after processing the last record.
08:82CC  7E:22CC   8   8   JMP $244E         ; Jump to the next transfer service at $7E:244E.
```

## Sources

- `docs/bosses/encounters/X3-VoltKurageil.md`
- `docs/levels/native-stage-variants.md`
- `docs/levels/x3-event-review.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/VoltKurageil.cs`
- `XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs`
- `XSharp.Tests/VoltKurageilTests.cs`

## Open questions

- Static review of the local X3 USA image. The stage $0B type 3 record at $3C:F851 is index 87, ID $4A, parameter 0, position (4384,384). The supplied placement inventory contains no second $4A row. The alternate stage stream and factory gate are described in native-stage-variants.md and Module.cs. The one placement supplies the body. The numbered ports are separate runtime slots.
- BackgroundPages reads each byte count, converts the word destination relative to $5800 and checks that each normal closing list undoes its paired opening. OpeningAndClosingWriteTheSameBackgroundAddresses and PortTracksPlayerThenHoldsUntilClosing exercise those normal pairs. Only list metadata and address footprints were checked here. The tests were read, not executed, and no transfer payload or graphic was reconstructed.
- VoltKurageilControl.Advance returns the same five ordinary pairs. VoltKurageil.OnThink selects the precomputed page, treating all closing IDs as idle. OnDying calls Defeat and selects idle directly. That path does not reproduce the role-5 cleanup address choice at $06:C983. The native cleanup destinations and normal lower-right destinations are disjoint. Whether the interrupted port has opened, another transfer supersedes it or any difference appears on screen requires a trace.
- Packet lengths assume an available queue and the ten selectors reached by these callers. The writer does not check the byte cursor against remaining capacity, reserve an effect slot or report allocation failure. Nothing here establishes the available capacity at a particular update. Queueing does not guarantee that the interrupt consumes the request on that frame.
- ROM-source locations $08:8000..8623 are listed at their original addresses. Code in this range runs at $7E:2000..2623 after startup. For a source instruction in that interval, subtract $6000 from the low word for its runtime offset. Relocated short pointers below use runtime bank $7E. Relative branch labels printed against the ROM image represent the same offsets in the relocated copy. The seven port calls themselves run in bank $3C.
