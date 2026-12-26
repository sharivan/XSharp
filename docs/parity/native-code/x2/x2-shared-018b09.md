# X2 — Full-charge launch still runs the camera test before the first movement

Entry `$01:8B09` at file offset `$008B09` in the unheadered image. The ID-three weapon wrapper at $00:F968 enters $01:8AC7 with D in the weapon pool, DBR=$06, M8/X8 and binary arithmetic. Preparation returns through $8C07 with word A. Flight returns with byte A. In both cases $8B09 updates the tile queue and preserves that width until $00:D859, whose two exits return byte A. A failed cull selects routine eight, state four and gate four. Both results then derive the hitbox from the low nibble of +$0F. First flight sets velocity and animation with no displacement. The culling decision still happens on this visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$01 | 3 | Routine, nested state and setup latch. | `01:8AC7`, `01:8B00`, `01:8B04`, `01:8B17`, `01:8B1B`, `01:8B45`, `01:8B49` |
| Weapon D | +$05 | 2 | Integer X, changed on flight updates after setup. | `01:8B64`, `01:8B7C`, `01:8BCF` |
| Weapon D | +$08 | 2 | Integer Y copied from the contact with fraction preserved. | `01:8B80`, `01:8BD3` |
| Weapon D | +$0E | 1 | Result of display culling, tested even at launch. | `01:8B0D`, `01:8B11` |
| Weapon D | +$0F | 1 | Bit seven marks the end, low nibble selects the box. | `01:8B99`, `01:8BE4`, `01:8BF8`, `01:8BFA` |
| Weapon D | +$17 | 1 | Tile request bit sampled before the impact animation tick. | `01:8B09`, `01:8BA5`, `01:8BA9` |
| Weapon D | +$1A | 2 | Horizontal velocity, first installed during launch. | `01:8B59`, `01:8B64` |
| Weapon D | +$20 | 2 | Display-independent DBR-relative descriptor pointer. | `01:8BFF`, `01:8C02` |
| Weapon D | +$30 | 1 | Receiver gate. A failed cull sets four. | `01:8B02`, `01:8B1D`, `01:8B4B`, `01:8B84`, `01:8BDB` |
| Weapon D | +$33 | 4 | Integer X and Y captured by the contact handler. | `01:8B7A`, `01:8B7E`, `01:8BCD`, `01:8BD1` |
| Low WRAM | $0A0D | 1 | Total shot count. | `01:8BAE`, `01:8BB4` |
| Low WRAM | $0A55 | 1 | Shared charged-shot count. | `01:8BB1`, `01:8BB4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8ACD` | `D7 8A` | `01` | `01:8AD7` | `01:8AC9` | Setup. |
| `01:8ACF` | `04 8B` | `01` | `01:8B04` | `01:8AC9` | Active. |
| `01:8AD1` | `B9 8B` | `01` | `01:8BB9` | `01:8AC9` | Reflection. |
| `01:8AD3` | `FE 8A` | `01` | `01:8AFE` | `01:8AC9` | Resume after lethal contact. |
| `01:8AD5` | `6D 8B` | `01` | `01:8B6D` | `01:8AC9` | Impact or release. |
| `01:8B22` | `26 8B` | `01` | `01:8B26` | `01:8B06` | First nested phase. |
| `01:8B24` | `45 8B` | `01` | `01:8B45` | `01:8B06` | Following nested phase. |
| `01:8B72` | `78 8B` | `01` | `01:8B78` | `01:8B6F` | First nested phase. |
| `01:8B74` | `99 8B` | `01` | `01:8B99` | `01:8B6F` | Following nested phase. |
| `01:8B76` | `AE 8B` | `01` | `01:8BAE` | `01:8B6F` | Release. |
| `01:8BC7` | `CB 8B` | `01` | `01:8BCB` | `01:8BBB` | First nested phase. |
| `01:8BC9` | `E4 8B` | `01` | `01:8BE4` | `01:8BBB` | Following nested phase. |
| `01:8C00` | `88 B6` | `06` | `06:B688` | `01:8BFF` | Add four times that index to $06:B688. |
| `01:8B0A` | `B8 C9 08` | encoded | `08:C9B8` | `01:8B09` | Run the tile service before culling. Its PHP and PLP preserve the incoming width. |
| `01:8B0E` | `59 D8 00` | encoded | `00:D859` | `01:8B0D` | Cull and submit. Both visible and rejected paths return byte A. |
| `01:8B20` | `F6 8B` | `01` | `01:8BF6` | `01:8B1F` | Refresh the descriptor even after a failed cull. |
| `01:8B60` | `90 C6 08` | encoded | `08:C690` | `01:8B5F` | Select pose one and leave its timer unconsumed. |
| `01:8B65` | `E3 D9 00` | encoded | `00:D9E3` | `01:8B64` | Integrate signed horizontal velocity only. |
| `01:8B69` | `73 C6 08` | encoded | `08:C673` | `01:8B68` | Tick before returning to tile processing. |
| `01:8B8B` | `59 D8 00` | encoded | `00:D859` | `01:8B8A` | Submit at the contact point. |
| `01:8B91` | `90 C6 08` | encoded | `08:C690` | `01:8B90` | Start impact selector two. |
| `01:8B95` | `B8 C9 08` | encoded | `08:C9B8` | `01:8B94` | Process that selector before returning. |
| `01:8BA2` | `59 D8 00` | encoded | `00:D859` | `01:8BA1` | Submit before the tile update. |
| `01:8BA6` | `B8 C9 08` | encoded | `08:C9B8` | `01:8BA5` | Consume the old pending pose. |
| `01:8BAA` | `73 C6 08` | encoded | `08:C673` | `01:8BA9` | Advance last, possibly leaving a new pending pose. |
| `01:8BB5` | `67 DB 00` | encoded | `00:DB67` | `01:8BB4` | Clear the slot header and return with no tile call. |
| `01:8BBF` | `B8 C9 08` | encoded | `08:C9B8` | `01:8BBE` | Consume pending pose changes. |
| `01:8BC3` | `59 D8 00` | encoded | `00:D859` | `01:8BC2` | Submit the resulting record. |
| `01:8BE0` | `90 C6 08` | encoded | `08:C690` | `01:8BDF` | Start selector three. |
| `01:8BF2` | `73 C6 08` | encoded | `08:C673` | `01:8BF1` | Advance before the common reflected tile and display calls. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8AC7

Existing outer dispatch establishes the five phase words.

```asm
; Source    M   X   Instruction       Interpretation
01:8AC7   8   8   LDX $01
01:8AC9   8   8   JSR ($8ACD,X)     ; Call one handler through the byte offset at +$01.
01:8ACC   8   8   RTL               ; No common tile call after this return.
```

### 01:8AFE

Offset six resumes active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8AFE   8   8   LDA #$02          ; Resume routine two.
01:8B00   8   8   STA $01
01:8B02   8   8   STZ $30           ; Clear the receiver gate without resetting the nested phase.
01:8B04   8   8   LDX $02
01:8B06   8   8   JSR ($8B22,X)     ; Preparation returns with word A and flight with byte A.
```

### 01:8B09

Preparation return shown with word A. Flight uses byte A at the same long calls.

```asm
; Source    M   X   Instruction       Interpretation
01:8B09  16   8   JSL $08C9B8       ; Run the tile service before culling. Its PHP and PLP preserve the incoming width.
01:8B0D  16   8   JSL $00D859       ; Cull and submit. Both visible and rejected paths return byte A.
```

### 01:8B11

Active visibility gate and hitbox tail.

```asm
; Source    M   X   Instruction       Interpretation
01:8B11   8   8   LDA $0E
01:8B13   8   8   BNE $01:8B1F      ; Nonzero bypasses cleanup setup.
01:8B15   8   8   LDA #$08
01:8B17   8   8   STA $01           ; Select routine eight.
01:8B19   8   8   LDA #$04
01:8B1B   8   8   STA $02           ; Select immediate release on the following visit.
01:8B1D   8   8   STA $30           ; Suppress receiver scans before leaving this update.
01:8B1F   8   8   JMP $8BF6         ; Refresh the descriptor even after a failed cull.
```

### 01:8B45

Flight setup defers movement.

```asm
; Source    M   X   Instruction       Interpretation
01:8B45   8   8   LDX $03
01:8B47   8   8   BNE $01:8B64      ; A live substate moves immediately.
01:8B49   8   8   INC $03
01:8B4B   8   8   STZ $30           ; Re-enable receiver checks.
01:8B4D   8   8   REP #$21
01:8B4F  16   8   LDA #$0800
01:8B52  16   8   BIT $10           ; Use +$11 bit six to choose the sign.
01:8B54  16   8   BVS $01:8B59
01:8B56  16   8   LDA #$F800
01:8B59  16   8   STA $1A           ; Store eight pixels per update in 8.8.
01:8B5B  16   8   SEP #$20
01:8B5D   8   8   LDA #$01
01:8B5F   8   8   JSL $08C690       ; Select pose one and leave its timer unconsumed.
01:8B63   8   8   RTS               ; Return to $8B09 without moving.
```

### 01:8B64

Later flight updates.

```asm
; Source    M   X   Instruction       Interpretation
01:8B64   8   8   JSL $00D9E3       ; Integrate signed horizontal velocity only.
01:8B68   8   8   JSL $08C673       ; Tick before returning to tile processing.
01:8B6C   8   8   RTS
```

### 01:8B6D

Impact state table.

```asm
; Source    M   X   Instruction       Interpretation
01:8B6D   8   8   LDX $02
01:8B6F   8   8   JMP ($8B72,X)     ; Offsets zero, two and four select setup, wait and release.
```

### 01:8B78

Impact setup.

```asm
; Source    M   X   Instruction       Interpretation
01:8B78   8   8   REP #$30          ; Copy integer contact coordinates to the slot.
01:8B7A  16  16   LDA $33
01:8B7C  16  16   STA $05
01:8B7E  16  16   LDA $35
01:8B80  16  16   STA $08
01:8B82  16  16   SEP #$30
01:8B84   8   8   INC $30           ; Increment the receiver gate.
01:8B86   8   8   LDA #$02
01:8B88   8   8   STA $02
01:8B8A   8   8   JSL $00D859       ; Submit at the contact point.
01:8B8E   8   8   LDA #$02
01:8B90   8   8   JSL $08C690       ; Start impact selector two.
01:8B94   8   8   JSL $08C9B8       ; Process that selector before returning.
01:8B98   8   8   RTS
```

### 01:8B99

Impact wait.

```asm
; Source    M   X   Instruction       Interpretation
01:8B99   8   8   LDA $0F
01:8B9B   8   8   BPL $01:8BA1      ; A negative marker schedules cleanup.
01:8B9D   8   8   LDA #$04
01:8B9F   8   8   STA $02
01:8BA1   8   8   JSL $00D859       ; Submit before the tile update.
01:8BA5   8   8   JSL $08C9B8       ; Consume the old pending pose.
01:8BA9   8   8   JSL $08C673       ; Advance last, possibly leaving a new pending pose.
01:8BAD   8   8   RTS
```

### 01:8BAE

Release both counters.

```asm
; Source    M   X   Instruction       Interpretation
01:8BAE   8   8   DEC $0A0D         ; Decrement the total.
01:8BB1   8   8   DEC $0A55         ; Decrement the charged counter.
01:8BB4   8   8   JSL $00DB67       ; Clear the slot header and return with no tile call.
01:8BB8   8   8   RTS
```

### 01:8BB9

Reflection processes tiles before culling.

```asm
; Source    M   X   Instruction       Interpretation
01:8BB9   8   8   LDX $02
01:8BBB   8   8   JSR ($8BC7,X)     ; Dispatch the reflected burst.
01:8BBE   8   8   JSL $08C9B8       ; Consume pending pose changes.
01:8BC2   8   8   JSL $00D859       ; Submit the resulting record.
01:8BC6   8   8   RTS
```

### 01:8BCB

Reflected burst setup.

```asm
; Source    M   X   Instruction       Interpretation
01:8BCB   8   8   REP #$30          ; Retain fractional bytes while copying the integer contact.
01:8BCD  16  16   LDA $33
01:8BCF  16  16   STA $05
01:8BD1  16  16   LDA $35
01:8BD3  16  16   STA $08
01:8BD5  16  16   SEP #$30
01:8BD7   8   8   LDA #$02
01:8BD9   8   8   STA $02           ; Advance to state two.
01:8BDB   8   8   INC $30           ; Increment the receiver gate.
01:8BDD   8   8   LDA #$03
01:8BDF   8   8   JSL $08C690       ; Start selector three.
01:8BE3   8   8   RTS
```

### 01:8BE4

Reflection marker exit.

```asm
; Source    M   X   Instruction       Interpretation
01:8BE4   8   8   LDA $0F
01:8BE6   8   8   BPL $01:8BF1      ; A nonnegative record advances normally.
01:8BE8   8   8   LDA #$08
01:8BEA   8   8   STA $01           ; Switch to routine eight.
01:8BEC   8   8   LDA #$04
01:8BEE   8   8   STA $02           ; State four releases directly on the next visit.
01:8BF0   8   8   RTS
```

### 01:8BF1

Reflection wait.

```asm
; Source    M   X   Instruction       Interpretation
01:8BF1   8   8   JSL $08C673       ; Advance before the common reflected tile and display calls.
01:8BF5   8   8   RTS
```

### 01:8BF6

Four-byte descriptor selection.

```asm
; Source    M   X   Instruction       Interpretation
01:8BF6   8   8   REP #$21          ; Widen A and clear carry.
01:8BF8  16   8   LDA $0F
01:8BFA  16   8   AND #$000F        ; Keep only the low nibble of the flags.
01:8BFD  16   8   ASL A
01:8BFE  16   8   ASL A
01:8BFF  16   8   ADC #$B688        ; Add four times that index to $06:B688.
01:8C02  16   8   STA $20           ; Publish the box after the culling decision.
01:8C04  16   8   SEP #$20          ; Return in byte mode.
01:8C06   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `tools/parity/test_x2_bank01_buster.py`

## Open questions

- Use pose two, facing right, player (100,100) and slot fractions (128,64). Initialization is visit zero and step five leaves state two, substate zero. Set camera X to 157 or 158 at step six. Integer X=125 is exactly 32 or 33 pixels left of the camera. In the former case the weapon survives at X=125.5 and moves to 133.5 on step seven. In the latter case step six schedules cleanup with state pair (4,1) and the next pass releases a stationary slot. Both cases use $06:B68C on step six. The test checks A widths at $8B09, $8B0D and $8B11 in both facing directions.
- X2BusterControl.Step returns from the first ID-three flight setup before InBounds. This preserves a live, damaging shot in the X=158 fixture. Its next movement can bring it back into range. The controller also initializes a speed before launch while the first native visit leaves the old word untouched. Use the paired camera test separately from the existing in-bounds movie-state comparisons. The synthetic camera change isolates this branch. Its frequency during ordinary play and the timing of entity removal still need a stage replay.
- The independent reflected and impact fixtures preserve both slot fractions. From their first respective dispatches counted as one, selector three retires on visit 15 and selector two on visit nine. The reflected wait ticks before tile submission and culling. The impact wait culls and submits tiles before the tick, so a new pending image may survive this visit. On impact visit seven +$17 bit seven is set with no queue increment. The ID-one comparison has already cleared that bit and queued 16 bytes. The test resets queue cursors between visits and makes no device-side timing claim.
