# X2 — Giga Crush phase clocks, line expansion and channel setup

Entry `$08:9F23` at file offset `$041F23` in the unheadered image. The existing pool notes identify the $58 action switch, restriction gates, companion requests and $0E to $10 transition. This review follows the intervening window updates from the same table, including the missing halves of the setup transfers. D=$09D8 and DBR=$06 on dispatch, A and indexes eight bits and decimal clear. Offsets are even byte positions in the phase table. At $02 and $04 the old radius is drawn before the clocks change. A borrow in $04 initiates a ten-update hold, then $08 expands a single line. A carry selects the two-window setup. The later $0E replaces the two indirect windows with direct bounds for horizontal expansion. The $14 fade ends one update before $16 leaves the action.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$03 | 1 | Even byte phase selected by $08:9E23. | `08:9E21`, `08:9F55`, `08:9F9A`, `08:9FC9`, `08:9FFC`, `08:A199` |
| Player at $09D8 | +$4E | 1 | Outer radius, hold duration or single-line half-width depending on phase. | `08:9F4D`, `08:9F94`, `08:9F9E`, `08:9FC3`, `08:9FCD`, `08:9FF6`, `08:A036` |
| Player at $09D8 | +$87 | 1 | Bit $04 selects the next outer buffer. | `08:9F30`, `08:9F67` |
| Player at $09D8 | +$8B | 1 | Saturated color clock, later decremented to zero. | `08:9F3D`, `08:9F74`, `08:A191` |
| Player at $09D8 | +$91 | 2 | Camera-relative center. Window arithmetic consumes the low byte. | `08:9FD6`, `08:9FE2`, `08:A0E8` |
| Player at $09D8 | +$93 | 2 | Doubled line offset captured at the end of $04. | `08:9FAE`, `08:9FD4` |
| Low WRAM | $00CB | 3 | Color intensities with phase-specific arithmetic. | `08:9F3F`, `08:9F42`, `08:9F45`, `08:9F76`, `08:9F81`, `08:9F8C`, `08:A19E` |
| Low WRAM | $08D1 | 14 | Two seven-byte configurations. The third transfer reuses the first record. | `08:9F01`, `08:A044`, `08:A0F4` |
| Low WRAM | $0952 | 20 | Two ten-byte staging packets, separate from the interrupt copy at $0902. | `08:9F0D`, `08:9FBA`, `08:A050`, `08:A100` |
| Low WRAM | $1F1D | 1 | Shared byte decremented twice on exit. | `08:A1AA`, `08:A1AD` |
| Low WRAM | $1F4F | 1 | Release one action hold. | `08:A1B0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9E28` | `23 9F` | `08` | `08:9F23` | `08:9E23` | Phase $02. Coarse decrease. |
| `08:9E2A` | `5A 9F` | `08` | `08:9F5A` | `08:9E23` | Phase $04. Fine decrease through radius zero. |
| `08:9E2C` | `C3 9F` | `08` | `08:9FC3` | `08:9E23` | Phase $06. Ten-update hold. |
| `08:9E2E` | `D2 9F` | `08` | `08:9FD2` | `08:9E23` | Phase $08. Widen one line. |
| `08:9E34` | `B4 A0` | `08` | `08:A0B4` | `08:9E23` | Phase $0E. Replace the indirect window by a direct one. |
| `08:9E3A` | `91 A1` | `08` | `08:A191` | `08:9E23` | Phase $14. Last fade. |
| `08:9E3C` | `AA A1` | `08` | `08:A1AA` | `08:9E23` | Phase $16. Leave the action. |
| `08:9E40` | `7D 9E` | `08` | `08:9E7D` | `08:9E23` | Phase $1A. First window setup. |
| `08:9F24` | `0E A2` | `08` | `08:A20E` | `08:9F23` | Clear the outer extent scratch. |
| `08:9F27` | `76 A2` | `08` | `08:A276` | `08:9F26` | Generate the midpoint extents. |
| `08:9F2A` | `8E A3` | `08` | `08:A38E` | `08:9F29` | Plot into the currently selected outer buffer. |
| `08:9F58` | `5F C6` | `08` | `08:C65F` | `08:9F57` | Tail-call sequence advance. |
| `08:9F5B` | `0E A2` | `08` | `08:A20E` | `08:9F5A` | Reset the same outer scratch. |
| `08:9F5E` | `76 A2` | `08` | `08:A276` | `08:9F5D` | Radius zero tail-calls the plotter here. |
| `08:9F61` | `8E A3` | `08` | `08:A38E` | `08:9F60` | Plot even after that zero-radius tail call. |
| `08:9FC1` | `5F C6` | `08` | `08:C65F` | `08:9FC0` | Advance the sequence on both paths. |
| `08:9FD0` | `5F C6` | `08` | `08:C65F` | `08:9FCF` | Resume sequence processing. |
| `08:A055` | `56 A2` | `08` | `08:A256` | `08:A054` | Initialize both inner buffers to empty bounds. |
| `08:A05A` | `5F C6` | `08` | `08:C65F` | `08:A059` | Resume player sequence processing. |
| `08:A109` | `49 85 00` | encoded | `00:8549` | `08:A108` | Issue event $57. |
| `08:A1A8` | `5F C6` | `08` | `08:C65F` | `08:A1A7` | Advance the player sequence. |
| `08:A1B4` | `25 BA` | `08` | `08:BA25` | `08:A1B3` | Select the fall path at $08:BA25. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AFFA` | `032FFA` | `08:9F01` | 7 | 1 | 1 | 7 | Outer indirect channel. |
| `06:B00F` | `03300F` | `08:9F0D` | 10 | 1 | 1 | 10 | Outer A packet. |
| `06:B00F` | `03300F` | `08:9FBA` | 10 | 1 | 1 | 10 | Reset packet on borrow. |
| `06:B001` | `033001` | `08:A044` | 7 | 1 | 1 | 7 | Inner indirect channel. |
| `06:B023` | `033023` | `08:A050` | 10 | 1 | 1 | 10 | Inner A packet. |
| `06:B008` | `033008` | `08:A0F4` | 7 | 1 | 1 | 7 | Direct channel. |
| `06:B037` | `033037` | `08:A100` | 10 | 1 | 1 | 10 | Direct bounds packet. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9E21

Action $58 dispatch from the pool reviews.

```asm
; Source    M   X   Instruction       Interpretation
08:9E21   8   8   LDX $03           ; Read the phase byte directly.
08:9E23   8   8   JMP ($9E26,X)     ; Use its even value as a byte offset into a short pointer table in bank $08.
```

### 08:9EF8

Phase $1A continuation after the freeze stores. REP #$31 has already cleared M, X and carry.

```asm
; Source    M   X   Instruction       Interpretation
08:9EF8  16  16   LDX #$AFFA        ; First seven-byte channel configuration.
08:9EFB  16  16   LDY #$08D1
08:9EFE  16  16   LDA #$0006
08:9F01  16  16   MVN $06,$00       ; Configure indirect writes to WH0 and WH1. DBR becomes $00.
08:9F04  16  16   LDX #$B00F        ; Ten-byte indirect table for outer buffer A.
08:9F07  16  16   LDY #$0952
08:9F0A  16  16   LDA #$0009
08:9F0D  16  16   MVN $06,$00       ; Stage it at $0952 before the wide fill at $08:9F10.
```

### 08:9F23

Phase $02. Starting at 126 gives five draws at radii 126, 110, 94, 78 and 62.

```asm
; Source    M   X   Instruction       Interpretation
08:9F23   8   8   JSR $A20E         ; Clear the outer extent scratch.
08:9F26   8   8   JSR $A276         ; Generate the midpoint extents.
08:9F29   8   8   JSR $A38E         ; Plot into the currently selected outer buffer.
08:9F2C   8   8   LDA $87
08:9F2E   8   8   EOR #$04          ; Toggle the side only after the plot.
08:9F30   8   8   STA $87
08:9F32   8   8   LDA $8B
08:9F34   8   8   CLC
08:9F35   8   8   ADC #$02          ; Add two to the color clock.
08:9F37   8   8   CMP #$1F
08:9F39   8   8   BCC $08:9F3D
08:9F3B   8   8   LDA #$1F          ; Saturate the clock at 31.
08:9F3D   8   8   STA $8B
08:9F3F   8   8   STA $00CB         ; Use the same value for all three color shadows.
08:9F42   8   8   STA $00CC
08:9F45   8   8   STA $00CD
08:9F48   8   8   LDA $4E
08:9F4A   8   8   SEC
08:9F4B   8   8   SBC #$10          ; Subtract sixteen as a byte.
08:9F4D   8   8   STA $4E
08:9F4F   8   8   CMP #$30
08:9F51   8   8   BCS $08:9F57      ; Keep $02 for results at least 48. The standard last result is 46.
08:9F53   8   8   LDA #$04
08:9F55   8   8   STA $03
08:9F57   8   8   JMP $C65F         ; Tail-call sequence advance.
```

### 08:9F5A

Phase $04. Draw all radii from 46 through zero inclusive.

```asm
; Source    M   X   Instruction       Interpretation
08:9F5A   8   8   JSR $A20E         ; Reset the same outer scratch.
08:9F5D   8   8   JSR $A276         ; Radius zero tail-calls the plotter here.
08:9F60   8   8   JSR $A38E         ; Plot even after that zero-radius tail call.
08:9F63   8   8   LDA $87
08:9F65   8   8   EOR #$04          ; Toggle the selected buffer once.
08:9F67   8   8   STA $87
08:9F69   8   8   LDA $8B
08:9F6B   8   8   CLC
08:9F6C   8   8   ADC #$01          ; Increment the red clock and saturate at 31.
08:9F6E   8   8   CMP #$1F
08:9F70   8   8   BCC $08:9F74
08:9F72   8   8   LDA #$1F
08:9F74   8   8   STA $8B
08:9F76   8   8   STA $00CB
08:9F79   8   8   LDA $00CC
08:9F7C   8   8   CLC
08:9F7D   8   8   ADC #$03          ; Green advances by three modulo 32.
08:9F7F   8   8   AND #$1F
08:9F81   8   8   STA $00CC
08:9F84   8   8   LDA $00CD
08:9F87   8   8   CLC
08:9F88   8   8   ADC #$04          ; Blue advances by four modulo 32.
08:9F8A   8   8   AND #$1F
08:9F8C   8   8   STA $00CD
08:9F8F   8   8   LDA $4E
08:9F91   8   8   SEC
08:9F92   8   8   SBC #$01          ; Subtract one from the radius.
08:9F94   8   8   STA $4E
08:9F96   8   8   BCS $08:9FC0      ; Carry set includes the transition from one to zero. Only a borrow changes phase.
```

### 08:9F98

Borrow on radius zero. Replace the plot cursor by a single line offset.

```asm
; Source    M   X   Instruction       Interpretation
08:9F98   8   8   LDA #$06
08:9F9A   8   8   STA $03           ; Move to $06.
08:9F9C   8   8   LDA #$0A
08:9F9E   8   8   STA $4E           ; Reuse the radius as a ten-update wait.
08:9FA0   8   8   REP #$30
08:9FA2  16  16   LDA $08
08:9FA4  16  16   SEC
08:9FA5  16  16   SBC $1E60         ; Signed test uses N from player integer Y minus camera Y.
08:9FA8  16  16   BPL $08:9FAD
08:9FAA  16  16   LDA #$0000
08:9FAD  16  16   ASL A             ; Double max(0,difference) with no upper clamp.
08:9FAE  16  16   STA $93           ; Save the byte offset used by phase $08.
08:9FB0  16  16   PHB
08:9FB1  16  16   LDX #$B00F
08:9FB4  16  16   LDY #$0952
08:9FB7  16  16   LDA #$0009
08:9FBA  16  16   MVN $06,$00       ; Restage outer buffer A regardless of the last side.
08:9FBD  16  16   PLB               ; Restore bank $06.
08:9FBE  16  16   SEP #$30
08:9FC0   8   8   JMP $C65F         ; Advance the sequence on both paths.
```

### 08:9FC3

Phase $06 hold.

```asm
; Source    M   X   Instruction       Interpretation
08:9FC3   8   8   DEC $4E           ; Predecrement the byte countdown.
08:9FC5   8   8   BNE $08:9FCF
08:9FC7   8   8   LDA #$08
08:9FC9   8   8   STA $03           ; At zero select phase $08.
08:9FCB   8   8   LDA #$10
08:9FCD   8   8   STA $4E           ; Set the first half-width to sixteen.
08:9FCF   8   8   JMP $C65F         ; Resume sequence processing.
```

### 08:9FD2

Phase $08. Direct long stores can alias scratch when the line is below the screen.

```asm
; Source    M   X   Instruction       Interpretation
08:9FD2   8   8   REP #$11          ; Clear carry and widen the indexes only.
08:9FD4   8  16   LDX $93           ; Use the line offset left by phase $04.
08:9FD6   8  16   LDA $91
08:9FD8   8  16   ADC $4E           ; Center low byte plus current half-width.
08:9FDA   8  16   BCC $08:9FDE
08:9FDC   8  16   LDA #$FF
08:9FDE   8  16   STA $7FB801,X     ; Write the saturated right bound first.
08:9FE2   8  16   LDA $91
08:9FE4   8  16   SEC
08:9FE5   8  16   SBC $4E           ; Clamp unsigned subtraction at zero on a borrow.
08:9FE7   8  16   BCS $08:9FEB
08:9FE9   8  16   LDA #$00
08:9FEB   8  16   STA $7FB800,X     ; Write the left bound.
08:9FEF   8  16   SEP #$10
08:9FF1   8   8   LDA $4E
08:9FF3   8   8   CLC
08:9FF4   8   8   ADC #$10          ; Advance the byte width by sixteen.
08:9FF6   8   8   STA $4E
08:9FF8   8   8   BCC $08:A059      ; Fifteen draws from 16 to 240 reach the first carry.
```

### 08:9FFA

Carry selects the two-window mode.

```asm
; Source    M   X   Instruction       Interpretation
08:9FFA   8   8   LDA #$0A
08:9FFC   8   8   STA $03           ; Enter phase $0A.
08:9FFE   8   8   LDA #$1F          ; Set the three color bytes to 31.
08:A000   8   8   STA $00CB
08:A003   8   8   LDA #$1F
08:A005   8   8   STA $00CC
08:A008   8   8   LDA #$1F
08:A00A   8   8   STA $00CD
08:A00D   8   8   LDA #$A0
08:A00F   8   8   STA $00C8         ; Select the new window and math control.
08:A012   8   8   LDA #$BB
08:A014   8   8   LDX $1FAD
08:A017   8   8   CPX #$07
08:A019   8   8   BEQ $08:A026      ; Stages seven and eight always retain $BB.
08:A01B   8   8   CPX #$08
08:A01D   8   8   BEQ $08:A026
08:A01F   8   8   LDX $1EAA
08:A022   8   8   BEQ $08:A026
08:A024   8   8   LDA #$0B          ; Other stages with nonzero scene mode use $0B.
08:A026   8   8   STA $00C5
08:A029   8   8   STA $00C6
08:A02C   8   8   LDA #$08
08:A02E   8   8   STA $212B         ; Write WOBJLOG immediately.
08:A031   8   8   STA $1FAB         ; Mirror that value in the shadow.
08:A034   8   8   LDA #$08
08:A036   8   8   STA $4E           ; Wait eight updates before opening the two circles.
```

### 08:A038

Install the second indirect window.

```asm
; Source    M   X   Instruction       Interpretation
08:A038   8   8   REP #$31          ; Widen both register classes and clear carry.
08:A03A  16  16   PHB
08:A03B  16  16   LDX #$B001
08:A03E  16  16   LDY #$08D8
08:A041  16  16   LDA #$0006
08:A044  16  16   MVN $06,$00       ; Configure the indirect channel for WH2 and WH3 at $08D8.
08:A047  16  16   LDX #$B023
08:A04A  16  16   LDY #$095C
08:A04D  16  16   LDA #$0009
08:A050  16  16   MVN $06,$00       ; Copy the ten-byte packet to $095C.
08:A053  16  16   PLB               ; Recover DBR before the short fill call.
08:A054  16  16   JSR $A256         ; Initialize both inner buffers to empty bounds.
08:A057  16  16   SEP #$30
08:A059   8   8   JMP $C65F         ; Resume player sequence processing.
```

### 08:A0E0

Phase $0E continuation. The pool review gives the preceding stage selection and width reset.

```asm
; Source    M   X   Instruction       Interpretation
08:A0E0   8   8   REP #$30
08:A0E2  16  16   LDA $05
08:A0E4  16  16   SEC
08:A0E5  16  16   SBC $1E5D         ; Subtract the camera once at setup.
08:A0E8  16  16   STA $91           ; Retain this center through the later phase-$10 width test.
08:A0EA  16  16   PHB
08:A0EB  16  16   LDX #$B008
08:A0EE  16  16   LDY #$08D1
08:A0F1  16  16   LDA #$0006
08:A0F4  16  16   MVN $06,$00       ; Replace the first channel with a direct two-byte transfer.
08:A0F7  16  16   LDX #$B037
08:A0FA  16  16   LDY #$0952
08:A0FD  16  16   LDA #$0009
08:A100  16  16   MVN $06,$00       ; Copy the direct packet to $0952.
08:A103  16  16   PLB               ; Restore DBR then narrow both register classes.
08:A104  16  16   SEP #$30
08:A106   8   8   LDA #$57
08:A108   8   8   JSL $008549       ; Issue event $57.
08:A10C   8   8   RTS               ; Return without advancing the sequence.
```

### 08:A191

Phase $14. A zero result returns before touching the color shadows.

```asm
; Source    M   X   Instruction       Interpretation
08:A191   8   8   DEC $8B           ; Predecrement the clock.
08:A193   8   8   LDA $8B
08:A195   8   8   BNE $08:A19C      ; Only nonzero results are written to the color channels.
08:A197   8   8   LDA #$16
08:A199   8   8   STA $03           ; Set the exit phase $16.
08:A19B   8   8   RTS
```

### 08:A19C

Nonzero fade result.

```asm
; Source    M   X   Instruction       Interpretation
08:A19C   8   8   STA $8B           ; Store the same byte back to the countdown.
08:A19E   8   8   STA $00CB         ; Set all three intensity shadows.
08:A1A1   8   8   STA $00CC
08:A1A4   8   8   STA $00CD
08:A1A7   8   8   JMP $C65F         ; Advance the player sequence.
```

### 08:A1AA

Phase $16 release.

```asm
; Source    M   X   Instruction       Interpretation
08:A1AA   8   8   DEC $1F1D         ; Subtract two from $1F1D as two byte writes.
08:A1AD   8   8   DEC $1F1D
08:A1B0   8   8   DEC $1F4F         ; Balance the $1F4F increment at $08:9E46.
08:A1B3   8   8   JMP $BA25         ; Select the fall path at $08:BA25.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs`
- `XSharp.Tests/Fixtures/Armor/x2-giga-raster.csv`
- `XSharp.Tests/Fixtures/Armor/x2-giga-window-boundaries.csv`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- The probe replays all 1,053 rows of the raster and boundary captures across five independent starts. It seeds each initial snapshot, then supplies only player position, camera, stage and scene mode from each row. It checks the phase, both radii, timer, player flags, ten display shadow bytes, two masks, twenty staging bytes, fourteen channel bytes and six bank-$7F buffers at every row. The final edge_320 group stops at 137 rows. This tests CPU updates, not elapsed NMI time. Pose and sound services, pool handling and the final fall transition are excluded.
- X2GigaWindowControl.Step preserves the distinction between the clamped circle center and the unclamped line offset. At Y minus camera Y equal to 320 the line pair lands at $7F:BA80 in scratch. At the phase-$08 carry, stage 2 with nonzero $1EAA selects $0B instead of $BB. PlayerGigaCrush passes true for extendedWindows. Measure a host room with that context before claiming a visible difference.
- The phase-$10 termination gate at $08:A10D reads the X latched by $08:A0E2 on phase $0E. PlayerGigaCrush supplies the centered view to X2GigaWindowControl but passes the current camera left edge to X2GigaCrushControl.Step. With width 320, left 0 and player X 160 the two formulas give offsets 32 and 0. Replaying the native expansion with those latches takes 14 versus 16 updates to enter $12. Later camera movement has no effect on the native result. Check the host freeze and companion count in a wide view and across a save at $10. This synthetic difference does not establish a mismatch in the five captured attacks.
