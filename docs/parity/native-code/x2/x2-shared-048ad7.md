# X2 — Pararoid subtype six follows the chassis then plays a separate one-shot animation

Entry `$04:8AD7` at file offset `$020AD7` in the unheadered image. X2 USA. The ID $14 subtype dispatch at $04:8334 selects this routine with byte offset six. D points to the $0F58 child in the fixture. DBR=$06, M8/X8, binary arithmetic. This part waits on the parent display byte, then advances its own marker-based sequence. The initial wait phase checks only the low header byte. Once animation starts it keeps following the parent position but no longer repeats the liveness test. A cleanup call still returns to $00:D859. On the wait return path the caller may see wide indexes when the camera gate rejects the slot.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Lifecycle offset. | `04:8AD7`, `04:8B2B`, `04:8B36` |
| Actor at D | +$02 | 1 | Wait at zero or advance at two. | `04:8AF5`, `04:8B0E`, `04:8B22` |
| Actor at D | +$05 | 2 | Integer parent X. | `04:8AFE` |
| Actor at D | +$08 | 2 | Integer parent Y. | `04:8B03` |
| Actor at D | +$0F | 1 | Negative on the final record. | `04:8B30` |
| Actor at D | +$11 | 1 | Attributes copied from the chassis. | `04:8B0A` |
| Actor at D | +$12 | 1 | Display group two. | `04:8AED` |
| Actor at D | +$33 | 2 | Low-memory pointer to the chassis. | `04:8AF9`, `04:8B19` |
| Chassis at X | +$00 | 1 | Low header byte, tested only while waiting. | `04:8B24` |
| Chassis at X | +$0E | 1 | Presentation signal. Any nonzero byte starts the next phase. | `04:8B1B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8AE1` | `E7 8A` | `04` | `04:8AE7` | `04:8AD9` | Initialize sheet and selector. |
| `04:8AE3` | `F7 8A` | `04` | `04:8AF7` | `04:8AD9` | Copy coordinates and dispatch. |
| `04:8AE5` | `3D 8B` | `04` | `04:8B3D` | `04:8AD9` | Clear the slot header. |
| `04:8B13` | `17 8B` | `04` | `04:8B17` | `04:8B10` | Action zero waits for the parent. |
| `04:8B15` | `30 8B` | `04` | `04:8B30` | `04:8B10` | Action two runs through the final marker. |
| `04:8ADD` | `59 D8 00` | encoded | `00:D859` | `04:8ADC` | Submit after the handler even if it just cleared the leading words. |
| `04:8AE8` | `22 DA 00` | encoded | `00:DA22` | `04:8AE7` | Use ID $14 defaults, including lifecycle two and sheet $23. |
| `04:8AF2` | `90 C6 08` | encoded | `08:C690` | `04:8AF1` | Install its first record. |
| `04:8B39` | `73 C6 08` | encoded | `08:C673` | `04:8B38` | Tick even after posting the clear. |
| `04:8B3E` | `5C DB 00` | encoded | `00:DB5C` | `04:8B3D` | Clear the three header words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8AD7

Dispatch by lifecycle and always invoke the camera check. The display call accepts X8 or X16.

```asm
; Source    M   X   Instruction       Interpretation
04:8AD7   8   8   LDX $01           ; Load lifecycle zero, two or four.
04:8AD9   8   8   JSR ($8AE1,X)     ; Call the selected near handler.
04:8ADC   8   8   JSL $00D859       ; Submit after the handler even if it just cleared the leading words.
```

### 04:8AE0

The visible branch returns X8. A culled waiting child can retain X16.

```asm
; Source    M   X   Instruction       Interpretation
04:8AE0   8   8   RTS               ; Return near to the shared subtype wrapper.
```

### 04:8AE7

Lifecycle zero prepares selector five and falls into attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:8AE7   8   8   JSL $00DA22       ; Use ID $14 defaults, including lifecycle two and sheet $23.
04:8AEB   8   8   LDA #$02          ; Choose display group two.
04:8AED   8   8   STA $12           ; Publish the group.
04:8AEF   8   8   LDA #$05          ; Select animation five.
04:8AF1   8   8   JSL $08C690       ; Install its first record.
04:8AF5   8   8   STZ $02           ; Reset the action before following the parent.
```

### 04:8AF7

Lifecycle two. Copy integer positions on both actions.

```asm
; Source    M   X   Instruction       Interpretation
04:8AF7   8   8   REP #$30          ; Widen accumulator and indexes.
04:8AF9  16  16   LDX $33           ; Read the parent slot pointer.
04:8AFB  16  16   LDA $0005,X       ; Fetch parent X.
04:8AFE  16  16   STA $05           ; Copy the integer word, preserving +$04.
04:8B00  16  16   LDA $0008,X       ; Fetch parent Y.
04:8B03  16  16   STA $08           ; Copy the integer word, preserving +$07.
04:8B05  16  16   SEP #$20          ; Select byte A.
04:8B07   8  16   LDA $0011,X       ; Read the parent attribute byte.
04:8B0A   8  16   STA $11           ; Set the child's attributes.
04:8B0C   8  16   SEP #$10          ; Restore byte indexes.
04:8B0E   8   8   LDX $02           ; Read the action offset.
04:8B10   8   8   JMP ($8B13,X)     ; Tail dispatch through the two-entry bank-four table.
```

### 04:8B17

Action zero waits for the presentation signal and then checks the low header.

```asm
; Source    M   X   Instruction       Interpretation
04:8B17   8   8   REP #$10          ; Select wide indexes.
04:8B19   8  16   LDX $33           ; Re-read the parent pointer.
04:8B1B   8  16   LDA $000E,X       ; Load the parent presentation byte.
04:8B1E   8  16   BEQ $04:8B24      ; Zero keeps the action unchanged.
04:8B20   8  16   LDA #$02          ; Select action two.
04:8B22   8  16   STA $02           ; Store it for a later visit without advancing the animation yet.
04:8B24   8  16   LDA $0000,X       ; Check only the parent's low header byte.
04:8B27   8  16   BNE $04:8B2D      ; Nonzero leaves lifecycle two.
04:8B29   8  16   LDA #$04          ; Otherwise request lifecycle four.
04:8B2B   8  16   STA $01           ; Store the request without clearing the pending action.
04:8B2D   8  16   REP #$10          ; REP leaves the index registers wide on this path.
04:8B2F   8  16   RTS               ; Return to $04:8ADC with M8/X16.
```

### 04:8B30

Action two uses the marker from the previous record.

```asm
; Source    M   X   Instruction       Interpretation
04:8B30   8   8   LDA $0F           ; Read the current animation flags.
04:8B32   8   8   BPL $04:8B38      ; A nonnegative byte permits an ordinary tick.
04:8B34   8   8   LDA #$04          ; Otherwise select lifecycle four.
04:8B36   8   8   STA $01           ; Post the clear for the next dispatch.
04:8B38   8   8   JSL $08C673       ; Tick even after posting the clear.
04:8B3C   8   8   RTS               ; Return to the display call.
```

### 04:8B3D

Lifecycle four, independent of the parent.

```asm
; Source    M   X   Instruction       Interpretation
04:8B3D   8   8   JSL $00DB5C       ; Clear the three header words.
04:8B41   8   8   RTS               ; Return to the unconditional display call.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-048516.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-01c8b7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank04_pararoid.py`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv`
- `tests/XSharp.LevelSmoke/PararoidS38Smoke.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `tools/parity/test_x2_pararoid_release.py`

## Open questions

- With $0D58 as the parent and its +$0E zero, the test starts at script $2F:B572, duration five and offset zero. A nonzero parent +$0E selects offset two without consuming a count. Remove the parent header after this signal and continue moving its coordinate words. The child still copies all 18 samples. Its 17th active call installs $2F:B57B with negative marker, the 18th selects lifecycle four and still ticks. The 19th clears the header. The unchanged camera position permits a submission on that final visit, leaving +$0E=$81 despite a zero leading word.
- Before the signal, clearing only the parent's low byte posts lifecycle four even when the next header byte remains two. At camera X=2816 and parent X=3022 the display path sets M8/X8. With parent X=1000 it exits M8/X16 through the early cull. The active enemy walker later forces byte indexes for the next slot. Treat the width at $04:8ADC as path dependent.
- PararoidS38Components.Advance sends attached parts their delayed coordinates and drives the center visual from a pose and an active flag. Its center motion corresponds to $14/04. No separate $14/06 display-gated lifetime was identified in those two classes. A distinct managed presentation path or artist-combined sequence is possible. Check which submitted records actually reach OAM before assigning a visible difference. The other titles were not measured.
