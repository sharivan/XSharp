# X1 — Airport background crossings and two-page rise

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The only type 2 ID $03 placements in stages $00..$0C are Airport $05 record 12 at $85:9202, (576,1280), seed $02, and record 53 at $85:933B, (3440,128), seed $00. Only a newly initialized duplicate checks for a competing slot. A surviving controller samples player Y before dispatching its action every update. Matching the seed leaves the first sample idle. Entering the Y < 1280 band starts a vertical rise at (1024,0), then another at X = 1280 without rewriting Y. Each uninterrupted request requires one mode-$06 dispatch to add 256 and sixteen more to subtract 16 each, before the final hold at mode $0C. A switch to Y >= 1280 takes precedence over any pending wait and selects mode $0E, half horizontal and full vertical tracking. These inequalities describe ordinary stage coordinates. The actual comparison tests the sign bit of a 16-bit subtraction.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event slot at D = $1D08 + $10*n | +$00 | 1 | Activity. The ordinary dispatcher checks this byte, while the duplicate search tests the word including +1. | `80:D3B9`, `84:A20D` |
| Event slot at D = $1D08 + $10*n | +$01 | 1 | Initialization latch. Only zero invokes the other-owner scan and seeds the previous band. | `81:F875`, `81:F884` |
| Event slot at D = $1D08 + $10*n | +$02 | 1 | Action table byte offset. Zero runs the transition steps, 2 selects half-X tracking, 4 is the idle RTS. | `81:F888`, `81:F895`, `81:F8E4`, `81:F8F8`, `81:F915` |
| Event slot at D = $1D08 + $10*n | +$03 | 1 | Transition substep, 0 initially, 2 awaiting the first page and 4 awaiting the second. Any band change resets it. | `81:F8A1`, `81:F8AE`, `81:F8CC`, `81:F917` |
| Event slot at D = $1D08 + $10*n | +$04 | 1 | Current band, initialized from the placement parameter. Player Y supplies 0 for an ordinary Y below 1280 and 2 otherwise. | `81:F88C`, `81:F88E`, `81:F90F` |
| Event slot at D = $1D08 + $10*n | +$05 | 1 | Previous band. Reuses the low X byte after admission. The controller compares its own band history, without testing event distance. | `81:F890`, `81:F911` |
| Event slot at D = $1D08 + $10*n | +$0A | 1 | Type 2 ID. The duplicate scan compares only this byte among occupied records. | `80:D3BD`, `84:A214`, `84:A217` |
| Event slot at D = $1D08 + $10*n | +$0B | 1 | Initial band supplied by the placement. Stage $05 record 12 uses 2 and record 53 uses 0. A matching first sample takes no transition. | `81:F88A` |
| Low WRAM | $0000 + Y | 2 | Scratch list of matching slot addresses. The cursor counts bytes and excludes the current direct page, even though that slot can write the next scratch word. | `84:A21E`, `84:A228`, `84:A22B` |
| Low WRAM | $0BB0 | 2 | Player integer Y word, sampled on every successful event dispatch. | `81:F8FF` |
| Bank $86 | $E459 | 2 | Single little-endian threshold $0500. CMP followed by BMI tests subtraction bit 15. Equality selects band 2. | `81:F902`, `81:F905`, `81:F909` |
| Low WRAM | $1F27 | 2 | The installer sets only the low byte to 6. Both event waits read the low byte. Successful mode-$06 completion zeros the entire word, including the adjacent byte. | `80:E047`, `81:F8C5`, `81:F8DD`, `80:E01A` |
| Low WRAM | $1F2E | 2 | Optional anchor pointer consumed before background dispatch in the normal stage path. A nonzero pointer can replace both coordinates. | `80:D55F`, `80:D56E`, `80:D57C`, `80:D57F` |
| Background at D = $1E88 | +$00 | 1 | Gate for the additional update at $B5F4. Tracking increments this byte and hold clears it. | `80:DF0A`, `81:F8F3`, `80:E029` |
| Background at D = $1E88 | +$01 | 1 | Background mode as an even byte offset into $80:DF1E. The relevant values are 6 for a rise, 12 for hold and 14 for half-X tracking. | `80:DF05`, `81:F8ED`, `80:E023`, `80:E041`, `80:E016` |
| Background at D = $1E88 | +$02 | 1 | Rise step. Zero prepares the vertical displacement, 2 moves back toward the stored Y. Completion clears both +2 and +3 together. | `80:E044`, `80:DFF0`, `80:E005`, `80:E018` |
| Background at D = $1E88 | +$03 | 1 | Return mode saved unless a rise was already active. Read before the completion word clear. | `80:E03C`, `80:E014`, `80:E018` |
| Background at D = $1E88 | +$05 | 2 | Background X in pixels. The first request writes 1024 as a word. The second writes 1280 as low and high bytes. | `81:F8B5`, `81:F8D0`, `81:F8D5`, `80:E0E7`, `80:DF11` |
| Background at D = $1E88 | +$08 | 2 | Background Y in pixels. The first request starts at zero. Each rise stores a baseline, adds 256 and then subtracts 16 until equality. | `81:F8BB`, `80:DFF9`, `80:E001`, `80:E00E`, `80:DF16` |
| Background at D = $1E88 | +$0A | 2 | Horizontal offset added after the unsigned half-X calculation. | `80:E0E5` |
| Background at D = $1E88 | +$0C | 2 | Vertical offset added to the full camera top in mode $0E. | `80:DFD6` |
| Background at D = $1E88 | +$12 | 1 | Nonzero skips copying the current position into the tracking snapshot. Hold sets $0C and half-X tracking clears it. | `80:DEF9`, `80:DEFB`, `80:E026`, `81:F8F0` |
| Background at D = $1E88 | +$1C | 2 | Original Y for the rise. Equality ends the movement and clears the busy word. | `80:DFFB`, `80:E010` |
| Background at D = $1E88 | +$22 | 2 | Previous background X. Used by the axis step and page corrections in mode $0E. | `80:DEFF`, `80:DF42`, `80:DF5B`, `80:DF7D` |
| Background at D = $1E88 | +$24 | 2 | Previous background Y. Both axes use the 16-pixel step and a 264-pixel page adjustment threshold on ordinary coordinates. | `80:DF03`, `80:DF87`, `80:DFA0`, `80:DFC2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B6` | `05 F6` | `80` | `80:F605` | `80:D3C1` | Type 2 table $F5B0 plus two times ID $03. |
| `80:F606` | `75 F8 81` | encoded | `81:F875` | `80:F605` | Long call from the Airport veneer. |
| `81:F87A` | `05 A2 84` | encoded | `84:A205` | `81:F879` | Scan matching type 2 owners across all slots. |
| `81:F881` | `87 83 82` | encoded | `82:8387` | `81:F880` | Shared placement rearm and slot release. |
| `81:F893` | `FB F8` | `81` | `81:F8FB` | `81:F892` | Player Y observation and band change detection. |
| `81:F89B` | `A1 F8` | `81` | `81:F8A1` | `81:F897` | Action 0 enters the page sequence. |
| `81:F89D` | `EB F8` | `81` | `81:F8EB` | `81:F897` | Action 2 requests half-X tracking. |
| `81:F89F` | `C4 F8` | `81` | `81:F8C4` | `81:F897` | Action 4 is a direct return. |
| `81:F8A6` | `AC F8` | `81` | `81:F8AC` | `81:F8A3` | Step 0 starts the first rise. |
| `81:F8A8` | `C5 F8` | `81` | `81:F8C5` | `81:F8A3` | Step 2 waits for the first completion. |
| `81:F8AA` | `DD F8` | `81` | `81:F8DD` | `81:F8A3` | Step 4 waits for the second completion. |
| `81:F8C1` | `2E E0 80` | encoded | `80:E02E` | `81:F8C0` | First rise request. |
| `81:F8D9` | `2E E0 80` | encoded | `80:E02E` | `81:F8D8` | Second rise request. |
| `81:F8E7` | `1E E0 80` | encoded | `80:E01E` | `81:F8E6` | Set hold mode. |
| `80:E02F` | `32 E0` | `80` | `80:E032` | `80:E02E` | Install the rise on the existing background state. |
| `80:D28E` | `5D D5` | `80` | `80:D55D` | `80:D28D` | Consume a possible camera anchor. |
| `80:D291` | `F1 DE` | `80` | `80:DEF1` | `80:D290` | Normal background update before the event pass. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 pass. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 pass. |
| `80:DF24` | `F0 DF` | `80` | `80:DFF0` | `80:DF07` | Mode $06 rise at table offset 6. |
| `80:DF2A` | `38 DF` | `80` | `80:DF38` | `80:DF07` | Mode $0C hold at offset 12. |
| `80:DF2C` | `DD DF` | `80` | `80:DFDD` | `80:DF07` | Mode $0E half X with full Y at offset 14. |
| `80:DF0F` | `F4 B5` | `80` | `80:B5F4` | `80:DF0E` | Optional update gated by $1E88. |
| `80:DFF5` | `F9 DF` | `80` | `80:DFF9` | `80:DFF2` | Rise step zero adds the initial page. |
| `80:DFF7` | `08 E0` | `80` | `80:E008` | `80:DFF2` | Rise step two subtracts one increment. |
| `80:DFDE` | `E0 E0` | `80` | `80:E0E0` | `80:DFDD` | Half-speed camera X calculation. |
| `80:DFDB` | `3F DF` | `80` | `80:DF3F` | `80:DFDA` | Apply per-axis movement and page adjustments. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Ordinary type 2 pass over sixteen 16-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Use $1D08 as the first direct-page base.
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30          ; Force byte registers before reading each slot.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; A zero activity byte skips the slot.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double ID $03 to reach byte offset 6.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Use the word in the program bank at $80:F5B6.
80:D3C4   8   8   REP #$21          ; Reestablish word A and clear carry. The duplicate exit can leave wider indexes, unused until the next SEP.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance to the next direct page by 16 bytes.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; The last base is $1DF8.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:F605

Airport handler veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F605   8   8   JSL $81F875       ; Enter the bank-$81 controller with D at the current slot.
80:F609   8   8   RTS               ; Return to the type 2 iterator after the long return.
```

### 81:F875

On first dispatch, reject another live Airport owner.

```asm
; Source    M   X   Instruction       Interpretation
81:F875   8   8   LDX $01
81:F877   8   8   BNE $81:F88E      ; A nonzero initialization byte skips the duplicate check.
81:F879   8   8   JSL $84A205       ; Return twice the number of other occupied slots with the same ID in Y.
81:F87D   8   8   TYA
81:F87E   8   8   BEQ $81:F884      ; Zero permits initialization.
81:F880   8   8   JML $828387       ; Rearm this placement through its +$0C pointer and clear the duplicate slot via the shared exit.
```

### 81:F884

Seed the previous band once and check it before every action.

```asm
; Source    M   X   Instruction       Interpretation
81:F884   8   8   INC $01           ; Mark the slot initialized.
81:F886   8   8   LDA #$04
81:F888   8   8   STA $02           ; Start idle, selecting the return instruction at $F8C4.
81:F88A   8   8   LDA $0B           ; The parameter is an initial band code, not the Y threshold.
81:F88C   8   8   STA $04           ; Seed the value copied to previous on this same update.
81:F88E   8   8   LDA $04
81:F890   8   8   STA $05           ; Save the preceding sample in +5. This overwrites a byte of placement X after activation.
81:F892   8   8   JSR $F8FB         ; Refresh the band even while a transition is pending.
81:F895   8   8   LDX $02
81:F897   8   8   JSR ($F89B,X)     ; Use the action as an even byte offset into three program-bank words.
81:F89A   8   8   RTL
```

### 81:F8A1

Action zero selects a three-step transition.

```asm
; Source    M   X   Instruction       Interpretation
81:F8A1   8   8   LDX $03           ; Read the substep as an unscaled byte offset.
81:F8A3   8   8   JMP ($F8A6,X)     ; Tail jump to the indicated step. Each step returns to the main action caller.
```

### 81:F8AC

Start the first rise immediately, with no busy-flag test.

```asm
; Source    M   X   Instruction       Interpretation
81:F8AC   8   8   LDA #$02
81:F8AE   8   8   STA $03           ; Set the next substep to the first wait.
81:F8B0   8   8   REP #$20
81:F8B2  16   8   LDA #$0400
81:F8B5  16   8   STA $1E8D         ; Start the background X word at 1024.
81:F8B8  16   8   LDA #$0000
81:F8BB  16   8   STA $1E90         ; Set the background Y word to zero.
81:F8BE  16   8   SEP #$20          ; Return to byte A for the request.
81:F8C0   8   8   JSL $80E02E       ; Schedule mode $06 and set the busy byte.
81:F8C4   8   8   RTS               ; This RTS also serves action $04 by itself.
```

### 81:F8C5

Wait for the first rise before starting the second.

```asm
; Source    M   X   Instruction       Interpretation
81:F8C5   8   8   LDA $1F27
81:F8C8   8   8   BNE $81:F8DC      ; Remain at substep 2 while the busy byte is nonzero.
81:F8CA   8   8   LDA #$04
81:F8CC   8   8   STA $03           ; The next substep waits for the second completion.
81:F8CE   8   8   LDA #$00
81:F8D0   8   8   STA $1E8D         ; Write the low byte of background X.
81:F8D3   8   8   LDA #$05
81:F8D5   8   8   STA $1E8E         ; Complete X = $0500 with a separate high byte store. Y is left unchanged.
81:F8D8   8   8   JSL $80E02E       ; Start another rise using the current Y.
81:F8DC   8   8   RTS
```

### 81:F8DD

Wait for the second completion and enter hold.

```asm
; Source    M   X   Instruction       Interpretation
81:F8DD   8   8   LDA $1F27
81:F8E0   8   8   BNE $81:F8EA      ; Leave this substep unchanged while busy.
81:F8E2   8   8   LDA #$04
81:F8E4   8   8   STA $02           ; Return to the idle action once the second completion is observed.
81:F8E6   8   8   JSL $80E01E       ; Select hold mode and stop the conditional background update.
81:F8EA   8   8   RTS
```

### 81:F8EB

Switch to tracking on entering the Y >= 1280 band.

```asm
; Source    M   X   Instruction       Interpretation
81:F8EB   8   8   LDA #$0E
81:F8ED   8   8   STA $1E89         ; Write mode $0E even if a rise is in progress.
81:F8F0   8   8   STZ $1E9A         ; Allow background dispatch to snapshot its old X and Y.
81:F8F3   8   8   INC $1E88         ; Increment the update gate as a byte. This is not a constant assignment.
81:F8F6   8   8   LDA #$04
81:F8F8   8   8   STA $02           ; Return to idle without clearing $1F27.
81:F8FA   8   8   RTS
```

### 81:F8FB

Classify player Y, then replace an in-progress action only on a band change.

```asm
; Source    M   X   Instruction       Interpretation
81:F8FB   8   8   REP #$20
81:F8FD  16   8   LDX #$00          ; Use byte index zero into the threshold table.
81:F8FF  16   8   LDA $0BB0         ; Read the player Y word, independent of event Y.
81:F902  16   8   CMP $E459,X       ; With DB = $86, the single tested word at $86:E459 is $0500.
81:F905  16   8   BMI $81:F90D      ; Branch on the sign bit of Y minus $0500. Equality falls through.
81:F907  16   8   INX
81:F908  16   8   INX
81:F909  16   8   CPX #$02          ; Two increments reach offset 2, the loop limit.
81:F90B  16   8   BNE $81:F902      ; No second threshold is reached from index zero.
81:F90D  16   8   SEP #$20
81:F90F   8   8   STX $04           ; Store the current band, 0 or 2.
81:F911   8   8   CPX $05
81:F913   8   8   BEQ $81:F919      ; An unchanged band preserves action and transition progress.
81:F915   8   8   STX $02           ; Select the new action with no consultation of $1F27.
81:F917   8   8   STZ $03           ; Reset the substep before dispatching in the same update.
81:F919   8   8   RTS
```

### 84:A205

Count other live slots with the same type 2 ID, regardless of subtype.

```asm
; Source    M   X   Instruction       Interpretation
84:A205   8   8   REP #$30          ; Use word A, X and Y for slot bases and the output cursor.
84:A207  16  16   LDY #$0000        ; Initialize the byte length of the matching address list.
84:A20A  16  16   LDX #$1D08
84:A20D  16  16   LDA $0000,X
84:A210  16  16   BEQ $84:A22C      ; Skip a zero first word. This test includes the initialization byte.
84:A212  16  16   SEP #$20
84:A214   8  16   LDA $000A,X       ; Compare the candidate's byte ID at +$0A with the caller's.
84:A217   8  16   CMP $0A
84:A219   8  16   REP #$20
84:A21B  16  16   BNE $84:A22C      ; A different ID does not count.
84:A21D  16  16   TXA
84:A21E  16  16   STA $0000,Y       ; Write the matching base into low RAM before testing for self.
84:A221  16  16   TDC
84:A222  16  16   STA $002C         ; Store the caller's direct-page base for comparison.
84:A225  16  16   CPX $002C
84:A228  16  16   BEQ $84:A22C      ; If this is the caller, do not advance Y. Its scratch word can be overwritten.
84:A22A  16  16   INY
84:A22B  16  16   INY               ; Count two bytes for each other match.
84:A22C  16  16   TXA
84:A22D  16  16   CLC
84:A22E  16  16   ADC #$0010        ; Step by $10 across the same sixteen type 2 slots.
84:A231  16  16   TAX
84:A232  16  16   CMP #$1E08
84:A235  16  16   BCC $84:A20D      ; End at the exclusive bound $1E08.
84:A237  16  16   SEP #$30          ; Return byte registers. At most 15 other live owners contribute 30 bytes.
84:A239   8   8   RTL
```

### 80:E02E

Enter the background rise request routine.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Call the local installer without changing D.
80:E031   8   8   RTL
```

### 80:E032

Preserve the previous mode before installing the page rise.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30          ; Use byte mode for these absolute state writes.
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F      ; An existing $06 must not replace the saved return mode.
80:E03C   8   8   STA $1E8B         ; Remember the mode to restore after the rise.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89         ; Install mode $06.
80:E044   8   8   STZ $1E8A         ; Reset its internal step to zero.
80:E047   8   8   STA $1F27         ; Set the single busy byte to 6. Completion later clears a word.
80:E04A   8   8   PLP               ; Restore the caller's status.
```

### 80:E04B

Return from the installer.

```asm
; Source    M   X   Instruction       Interpretation
80:E04B   8   8   RTS               ; Return to the long-call wrapper.
```

### 80:E01E

Install the final hold state.

```asm
; Source    M   X   Instruction       Interpretation
80:E01E   8   8   PHP
80:E01F   8   8   SEP #$20
80:E021   8   8   LDA #$0C
80:E023   8   8   STA $1E89         ; Select mode $0C, whose handler is just RTS.
80:E026   8   8   STA $1E9A         ; Write the same nonzero value to the snapshot suppression byte.
80:E029   8   8   STZ $1E88         ; Disable the optional call at $80:DF0E.
80:E02C   8   8   PLP               ; Restore the caller's status.
```

### 80:E02D

Return to the Airport event.

```asm
; Source    M   X   Instruction       Interpretation
80:E02D   8   8   RTL               ; The completed pair stays idle until a new band change.
```

### 80:D285

The normal stage pass updates the camera and background before processing type 2 slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; A nonzero $1F19 skips this camera and background group.
80:D28A   8   8   JSR $DDF1         ; Update the camera.
80:D28D   8   8   JSR $D55D         ; A pending anchor can replace the current background coordinates before mode dispatch.
80:D290   8   8   JSR $DEF1         ; A completed rise can clear $1F27 before this same pass tests the event's waits.
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Choose the intervening object pass according to $1F17.
80:D298   8   8   JSR $D380         ; Run the alternate object pass.
80:D29B   8   8   BRA $80:D2A0      ; Continue at the type 2 gate.
```

### 80:D29D

Choose the ordinary or restricted type 2 iterator.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the ordinary intervening object pass.
80:D2A0   8   8   LDX $1F18
80:D2A3   8   8   BEQ $80:D2AA      ; A zero $1F18 selects normal event processing.
80:D2A5   8   8   JSR $D3D2         ; The alternate pass calls only slots with a negative activity byte.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary pass.
```

### 80:D2AA

Ordinary type 2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Visit every nonempty activity byte in ascending slot order.
```

### 80:D55D

Apply a pending camera-relative anchor before the mode update.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31          ; Use word registers with carry clear.
80:D55F  16  16   LDX $1F2E
80:D562  16  16   BEQ $80:D582      ; A zero anchor pointer leaves X and Y alone.
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Set background X to anchor +$12 plus camera X minus anchor +5.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Set background Y to anchor +$14 plus camera Y minus anchor +8.
80:D57F  16  16   STZ $1F2E         ; Consume the pending pointer.
80:D582  16  16   SEP #$30          ; Restore byte registers before the background dispatcher.
80:D584   8   8   RTS
```

### 80:DEF1

Update the independent background record with word coordinates and byte mode offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:DEF1   8   8   PHP
80:DEF2   8   8   PHD
80:DEF3   8   8   REP #$20          ; Widen A, leaving X at the caller's eight bits.
80:DEF5  16   8   LDA #$1E88
80:DEF8  16   8   TCD               ; D now points to the background record at $1E88.
80:DEF9  16   8   LDX $12
80:DEFB  16   8   BNE $80:DF05      ; Skip the previous-position snapshot when +$12 is nonzero.
80:DEFD  16   8   LDA $05
80:DEFF  16   8   STA $22           ; Save previous X at +$22.
80:DF01  16   8   LDA $08
80:DF03  16   8   STA $24           ; Save previous Y at +$24.
80:DF05  16   8   LDX $01
80:DF07  16   8   JSR ($DF1E,X)     ; Mode is a byte offset into bank-$80 words at $DF1E.
80:DF0A  16   8   LDX $00
80:DF0C  16   8   BEQ $80:DF11      ; A zero gate bypasses the additional update call.
80:DF0E  16   8   JSR $B5F4         ; Run the background update helper. Its status and D are saved and restored.
80:DF11  16   8   LDA $05
80:DF13  16   8   STA $00B8         ; Publish the background X word.
80:DF16  16   8   LDA $08
80:DF18  16   8   STA $00BA         ; Publish the background Y word.
80:DF1B  16   8   PLD               ; Restore the preceding direct page.
80:DF1C  16   8   PLP               ; Restore caller status.
```

### 80:DF1D

Return from the stage background update.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1D   8   8   RTS               ; The stage loop subsequently reaches the type 2 pass.
```

### 80:DFF0

Mode $06 dispatches the rise by its own step.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF0  16   8   LDX $02           ; Read byte step +2 from the background record.
80:DFF2  16   8   JMP ($DFF5,X)     ; Step zero jumps to setup and step two jumps to the upward movement.
```

### 80:DFF9

One setup visit adds one page to Y.

```asm
; Source    M   X   Instruction       Interpretation
80:DFF9  16   8   LDA $08
80:DFFB  16   8   STA $1C           ; Save the original Y as the exact completion value.
80:DFFD  16   8   CLC
80:DFFE  16   8   ADC #$0100        ; Add 256 pixels to current Y with word wrap.
80:E001  16   8   STA $08           ; Store the displaced Y.
80:E003  16   8   LDX #$02
80:E005  16   8   STX $02           ; Select step 2 for the next background visit.
80:E007  16   8   RTS
```

### 80:E008

Move up 16 pixels per visit until the saved Y is reached.

```asm
; Source    M   X   Instruction       Interpretation
80:E008  16   8   LDA $08
80:E00A  16   8   SEC
80:E00B  16   8   SBC #$0010        ; Subtract 16 with word wrap.
80:E00E  16   8   STA $08           ; Store Y before comparing against the saved value.
80:E010  16   8   CMP $1C
80:E012  16   8   BNE $80:E01D      ; A mismatch leaves the busy flag set. No overshoot clamp appears here.
80:E014  16   8   LDX $03
80:E016  16   8   STX $01           ; Restore the saved mode via byte X.
80:E018  16   8   STZ $02           ; Reset the internal step as a word, also clearing the saved mode byte after reading it.
80:E01A  16   8   STZ $1F27         ; Clear the word at $1F27, including $1F28. The event waits on the low byte only.
80:E01D  16   8   RTS
```

### 80:DF38

Mode $0C holds the coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DF38  16   8   RTS               ; Return without movement.
```

### 80:DFDD

Mode $0E computes half-speed X and full-speed Y.

```asm
; Source    M   X   Instruction       Interpretation
80:DFDD  16   8   JSR $E0E0         ; Build the half-X target first.
80:DFE0  16   8   BRA $80:DFD2      ; Join the full-Y calculation in the middle of the full-speed handler.
```

### 80:E0E0

Build the horizontal target from current camera X.

```asm
; Source    M   X   Instruction       Interpretation
80:E0E0  16   8   LDA $1E4D
80:E0E3  16   8   LSR A             ; Unsigned divide by two before applying the offset.
80:E0E4  16   8   CLC
80:E0E5  16   8   ADC $0A           ; Add the horizontal offset modulo 65536.
80:E0E7  16   8   STA $05           ; Write the target X for subsequent adjustment.
80:E0E9  16   8   RTS
```

### 80:DFD2

Compute vertical tracking without a shift.

```asm
; Source    M   X   Instruction       Interpretation
80:DFD2  16   8   LDA $1E50         ; Read the full camera top.
80:DFD5  16   8   CLC
80:DFD6  16   8   ADC $0C           ; Apply the vertical offset.
80:DFD8  16   8   STA $08           ; Write the target Y.
80:DFDA  16   8   JMP $DF3F         ; Adjust both axes relative to the saved position.
```

### 80:DF3F

Classify horizontal displacement by the sign of the word difference.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F  16   8   SEC
80:DF40  16   8   LDA $05
80:DF42  16   8   SBC $22
80:DF44  16   8   BMI $80:DF64      ; Negative X delta takes the magnitude branch.
80:DF46  16   8   CMP #$0010
80:DF49  16   8   BMI $80:DF84      ; For a normal positive delta below 16 retain the target.
80:DF4B  16   8   CMP #$0108
80:DF4E  16   8   BMI $80:DF5A      ; Deltas 16 through 263 advance by 16 from the previous coordinate.
80:DF50  16   8   SEC
80:DF51  16   8   LDA $05
80:DF53  16   8   SBC #$0100
80:DF56  16   8   STA $05           ; With a positive delta of at least 264, use target X minus 256.
80:DF58  16   8   BRA $80:DF84      ; Continue with the Y axis.
```

### 80:DF5A

Limit moderate positive horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
80:DF5A  16   8   CLC
80:DF5B  16   8   LDA $22
80:DF5D  16   8   ADC #$0010
80:DF60  16   8   STA $05           ; Set X to previous X plus 16.
80:DF62  16   8   BRA $80:DF84      ; Continue to vertical adjustment.
```

### 80:DF64

Adjust negative horizontal differences using their two's complement magnitude.

```asm
; Source    M   X   Instruction       Interpretation
80:DF64  16   8   EOR #$FFFF
80:DF67  16   8   INC A
80:DF68  16   8   CMP #$0010
80:DF6B  16   8   BMI $80:DF84      ; Keep the target if the magnitude is below 16.
80:DF6D  16   8   CMP #$0108
80:DF70  16   8   BMI $80:DF7C      ; Magnitudes from 16 through 263 use the fixed negative step.
80:DF72  16   8   CLC
80:DF73  16   8   LDA $05
80:DF75  16   8   ADC #$0100
80:DF78  16   8   STA $05           ; For a larger magnitude add 256 to the target X once.
80:DF7A  16   8   BRA $80:DF84      ; Continue to vertical adjustment.
```

### 80:DF7C

Limit moderate negative horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
80:DF7C  16   8   SEC
80:DF7D  16   8   LDA $22
80:DF7F  16   8   SBC #$0010
80:DF82  16   8   STA $05           ; Set X to previous X minus 16.
```

### 80:DF84

Apply the same step and page thresholds to Y.

```asm
; Source    M   X   Instruction       Interpretation
80:DF84  16   8   SEC
80:DF85  16   8   LDA $08
80:DF87  16   8   SBC $24
80:DF89  16   8   BMI $80:DFA9      ; Handle negative differences separately.
80:DF8B  16   8   CMP #$0010
80:DF8E  16   8   BMI $80:DFC9      ; A small positive difference retains the target.
80:DF90  16   8   CMP #$0108
80:DF93  16   8   BMI $80:DF9F      ; For 16 through 263 use a fixed positive step.
80:DF95  16   8   SEC
80:DF96  16   8   LDA $08
80:DF98  16   8   SBC #$0100
80:DF9B  16   8   STA $08           ; For larger positive deltas subtract 256 from target Y once.
80:DF9D  16   8   BRA $80:DFC9      ; Return after the Y adjustment.
```

### 80:DF9F

Limit moderate positive vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
80:DF9F  16   8   CLC
80:DFA0  16   8   LDA $24
80:DFA2  16   8   ADC #$0010
80:DFA5  16   8   STA $08           ; Set Y to previous Y plus 16.
80:DFA7  16   8   BRA $80:DFC9      ; Return after the Y adjustment.
```

### 80:DFA9

Adjust negative Y differences by magnitude.

```asm
; Source    M   X   Instruction       Interpretation
80:DFA9  16   8   EOR #$FFFF
80:DFAC  16   8   INC A
80:DFAD  16   8   CMP #$0010
80:DFB0  16   8   BMI $80:DFC9      ; Keep target Y when the magnitude is below 16.
80:DFB2  16   8   CMP #$0108
80:DFB5  16   8   BMI $80:DFC1      ; A moderate difference uses a fixed negative step.
80:DFB7  16   8   CLC
80:DFB8  16   8   LDA $08
80:DFBA  16   8   ADC #$0100
80:DFBD  16   8   STA $08           ; A large negative difference adds 256 to the target Y once.
80:DFBF  16   8   BRA $80:DFC9      ; Return after the Y adjustment.
```

### 80:DFC1

Limit moderate negative vertical movement and return.

```asm
; Source    M   X   Instruction       Interpretation
80:DFC1  16   8   SEC
80:DFC2  16   8   LDA $24
80:DFC4  16   8   SBC #$0010
80:DFC7  16   8   STA $08           ; Set Y to previous Y minus 16.
80:DFC9  16   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-event-review.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`

## Open questions

- The reviewed X1 package retains both records in events/native.json. Its env_background_follow sets CheckpointModes to HalfX,Hold and the entity at (3440,128) is a separate palette animation. There is no Airport crossing controller in entities/entities.json. The exporter's type 2 case $03 targets X3 snow. BackgroundFollow implements related tracking and rise arithmetic, while BackgroundTransition uses X2 horizontal bands, visibility and admission rules.
- No live test established which placement initializes first, simultaneous activation order, interruption frequency or visible output. Seventeen uninterrupted mode-$06 visits are a service count. Other passes can skip background processing or change coordinates before dispatch.
- Switching to mode $0E during a rise overwrites the action and does not clear $1F27. The next upward crossing starts a new request without waiting on that stale flag. Other writers and all recovery paths outside this controller were not audited.
- The ordinary data bank is assumed to remain $86, as established during startup. No addresses or timings here were verified for the separate USA Rev 1 image.
