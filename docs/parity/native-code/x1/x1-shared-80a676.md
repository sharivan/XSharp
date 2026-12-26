# X1 — Opening scene, two text workers and progress-gated camera changes

X1 USA v1.0, $80:A676 at headerless file offset $002676. A scene with D=$0E68 runs two layouts, $23 then $24, under the same outer call. $80:A6BF (file $0026BF) starts camera work after layout $23. $80:A89D (file $00289D) returns from loading layout $24. Fourteen substates use exact text milestones and local timers. Any nonzero held input can select exit after a substep. A final update and a yield precede cleanup. The scripted route reaches exit on the second task's first progress increment, before text termination resets progress.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 | +$01 | 1 | Primary phase. | `80:A655`, `80:A670`, `80:A738`, `80:A8F9` |
| D = $0E68 | +$02 | 1 | Secondary byte offset. | `80:A729`, `80:A763`, `80:A79B`, `80:A7C0`, `80:A881` |
| D = $0E68 | +$33 | 1 | Palette offset then signed pulse delta. | `80:A7DC`, `80:A7F9`, `80:A8D5`, `80:A906`, `80:A916` |
| D = $0E68 | +$34 | 1 | Palette timer. | `80:A7DA`, `80:A7DF`, `80:A7E5` |
| D = $0E68 | +$35 | 1 | Completion latch. | `80:A65A`, `80:A91B` |
| Low WRAM | $0039 | 1 | Outer substate. | `80:8C64`, `80:8C69`, `80:8C8F`, `80:A927` |
| Low WRAM | $0040 | 1 | Object worker. | `80:A6FC` |
| Low WRAM | $0060 | 1 | Text worker. | `80:E83C`, `80:A92C` |
| Low WRAM | $00A7 | 2 | Held input. | `80:A72E`, `80:A731` |
| Low WRAM | $00CB | 3 | Three color channels. | `80:A849`, `80:A84C`, `80:A84F`, `80:A868`, `80:A908` |
| Low WRAM | $0B9C | 1 | Loop counter. | `80:A652`, `80:A8E3`, `80:A8FC` |
| Low WRAM | $1E4D | 2 | Foreground X. | `80:A6B1`, `80:A71B`, `80:A81F`, `80:A89F` |
| Low WRAM | $1F35 | 1 | Optional next-cell write. | `80:A8DF` |
| Low WRAM | $1F3C | 1 | Live task progress. | `80:E98B`, `80:E83F`, `80:A76E`, `80:A780`, `80:A792`, `80:A7A4`, `80:A7C8`, `80:A808`, `80:A82E`, `80:A86F`, `80:A8F0` |
| Low WRAM | $1F7A | 1 | Layout index. | `80:A6A6`, `80:A6F3`, `80:A897` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8C85` | `8D 8C` | `80` | `80:8C8D` | `80:8C66` | Offset $00. Reset. |
| `80:8C87` | `AE 8C` | `80` | `80:8CAE` | `80:8C66` | Offset $02. Scene. |
| `80:8C89` | `B1 8C` | `80` | `80:8CB1` | `80:8C66` | Offset $04. Later sequence. |
| `80:8C8B` | `74 90` | `80` | `80:9074` | `80:8C66` | Offset $06. Attract transition. |
| `80:A668` | `6E A6` | `80` | `80:A66E` | `80:A657` | Offset $00. Setup. |
| `80:A66A` | `19 A7` | `80` | `80:A719` | `80:A657` | Offset $02. Update. |
| `80:A66C` | `1B A9` | `80` | `80:A91B` | `80:A657` | Offset $04. Finish. |
| `80:A745` | `61 A7` | `80` | `80:A761` | `80:A72B` | Offset $00. First text. |
| `80:A747` | `C8 A7` | `80` | `80:A7C8` | `80:A72B` | Offset $02. Wait for six. |
| `80:A749` | `DF A7` | `80` | `80:A7DF` | `80:A72B` | Offset $04. Palette timers. |
| `80:A74B` | `08 A8` | `80` | `80:A808` | `80:A72B` | Offset $06. Pan. |
| `80:A74D` | `2E A8` | `80` | `80:A82E` | `80:A72B` | Offset $08. Wait for twelve. |
| `80:A74F` | `5F A8` | `80` | `80:A85F` | `80:A72B` | Offset $0A. Color countdown. |
| `80:A751` | `6F A8` | `80` | `80:A86F` | `80:A72B` | Offset $0C. Second layout. |
| `80:A753` | `A4 A7` | `80` | `80:A7A4` | `80:A72B` | Offset $0E. Wait for five. |
| `80:A755` | `BE A7` | `80` | `80:A7BE` | `80:A72B` | Offset $10. Restore brightness. |
| `80:A757` | `B7 A8` | `80` | `80:A8B7` | `80:A72B` | Offset $12. Second text. |
| `80:A759` | `E3 A8` | `80` | `80:A8E3` | `80:A72B` | Offset $14. Pulse. |
| `80:A75B` | `6E A7` | `80` | `80:A76E` | `80:A72B` | Offset $16. Wait for two. |
| `80:A75D` | `80 A7` | `80` | `80:A780` | `80:A72B` | Offset $18. Wait for three. |
| `80:A75F` | `92 A7` | `80` | `80:A792` | `80:A72B` | Offset $1A. Wait for four. |
| `80:8C76` | `8B 88` | `80` | `80:888B` | `80:8C75` | Outer input can cause a separate request. |
| `80:8C9B` | `90 8B` | `80` | `80:8B90` | `80:8C9A` | Reset first destination. |
| `80:8CA0` | `90 8B` | `80` | `80:8B90` | `80:8C9F` | Reset second destination. |
| `80:8CA3` | `1B 89` | `80` | `80:891B` | `80:8CA2` | Reset display. |
| `80:8CA6` | `55 DB` | `80` | `80:DB55` | `80:8CA5` | Clear actor and camera storage, including $0E68. |
| `80:8CA9` | `CB 8B` | `80` | `80:8BCB` | `80:8CA8` | Disable HDMA. |
| `80:8CAC` | `45 8A` | `80` | `80:8A45` | `80:8CAB` | Return through display clearing. |
| `80:8CAF` | `4E A6` | `80` | `80:A64E` | `80:8CAE` | Retain the return to $8C69. |
| `80:A65F` | `46 A9` | `80` | `80:A946` | `80:A65E` | Temporarily use D zero while yielding. |
| `80:A689` | `11 80 82` | encoded | `82:8011` | `80:A688` | Palette selector $0174 needs Y16. |
| `80:A691` | `11 80 82` | encoded | `82:8011` | `80:A690` | Palette selector $12 with Y8. |
| `80:A697` | `01 B3` | `80` | `80:B301` | `80:A696` | Common list. |
| `80:A69A` | `00 81` | `80` | `80:8100` | `80:A699` | Yield. |
| `80:A69F` | `01 B3` | `80` | `80:B301` | `80:A69E` | Scene list. |
| `80:A6A2` | `00 81` | `80` | `80:8100` | `80:A6A1` | Yield. |
| `80:A6AA` | `D7 BA` | `80` | `80:BAD7` | `80:A6A9` | Layout $23 in x1-shared-80bad7. |
| `80:A6C3` | `84 B5` | `80` | `80:B584` | `80:A6C2` | Initial foreground work. |
| `80:A6C6` | `8D B5` | `80` | `80:B58D` | `80:A6C5` | Initial background work. |
| `80:A6F7` | `8B B0` | `80` | `80:B08B` | `80:A6F6` | Register object worker in slot $40. |
| `80:A6FA` | `00 81` | `80` | `80:8100` | `80:A6F9` | Yield at least once. |
| `80:A70A` | `52 B2` | `80` | `80:B252` | `80:A709` | Schedule resource work. |
| `80:A70F` | `8B 88` | `80` | `80:888B` | `80:A70E` | Queue CPU command $80. |
| `80:A712` | `73 89` | `80` | `80:8973` | `80:A711` | Raise brightness. |
| `80:A73F` | `7F 88 80` | encoded | `80:887F` | `80:A73E` | Append CPU command $F6 with parameter four. |
| `80:A743` | `31 A9` | `80` | `80:A931` | `80:A742` | Update even on the visit selecting exit. |
| `80:A768` | `EE E9 80` | encoded | `80:E9EE` | `80:A767` | Launch text selector $8F. |
| `80:A76C` | `50 A9` | `80` | `80:A950` | `80:A76B` | Attempt one allocation of short ID $3D. The separate actor's dependence on progress seven through eleven is in x1-pool-f3cf-3d. |
| `80:A77C` | `CD 88 80` | encoded | `80:88CD` | `80:A77B` | Append CPU request $89. |
| `80:A78E` | `CD 88 80` | encoded | `80:88CD` | `80:A78D` | Append CPU request $89. |
| `80:A7A0` | `CD 88 80` | encoded | `80:88CD` | `80:A79F` | Append CPU request $89. |
| `80:A7B1` | `95 89` | `80` | `80:8995` | `80:A7B0` | Fade to blank under global D. |
| `80:A7F4` | `11 80 82` | encoded | `82:8011` | `80:A7F3` | Wide selector $0176 plus zero, two, four or six. |
| `80:A855` | `CD 88 80` | encoded | `80:88CD` | `80:A854` | Append CPU request $86. |
| `80:A85B` | `7B 8A 80` | encoded | `80:8A7B` | `80:A85A` | Append transfer list at byte offset $18. |
| `80:A87C` | `95 89` | `80` | `80:8995` | `80:A87B` | Fade to blank under global D. |
| `80:A88A` | `11 80 82` | encoded | `82:8011` | `80:A889` | Palette request. |
| `80:A890` | `01 B3` | `80` | `80:B301` | `80:A88F` | Scene-specific list. |
| `80:A893` | `00 81` | `80` | `80:8100` | `80:A892` | Yield. |
| `80:A89B` | `D7 BA` | `80` | `80:BAD7` | `80:A89A` | Load layout $24. |
| `80:A8AB` | `84 B5` | `80` | `80:B584` | `80:A8AA` | Reinitialize foreground only. |
| `80:A8DA` | `EE E9 80` | encoded | `80:E9EE` | `80:A8D9` | Launch selector $90, resetting $1F35. |
| `80:A8ED` | `CD 88 80` | encoded | `80:88CD` | `80:A8EC` | Append request $85 even if this is the final visit. |
| `80:A919` | `F1 DD` | `80` | `80:DDF1` | `80:A918` | Apply foreground before the regular combined update. |
| `80:A923` | `95 89` | `80` | `80:8995` | `80:A922` | Fade with global D. |
| `80:A92D` | `47 81` | `80` | `80:8147` | `80:A92C` | Cancel slot $60 by clearing its first word. The task pointer survives. |
| `80:A934` | `5B D3` | `80` | `80:D35B` | `80:A933` | Short slots. |
| `80:A937` | `F1 DD` | `80` | `80:DDF1` | `80:A936` | Foreground camera. |
| `80:A93A` | `F1 DE` | `80` | `80:DEF1` | `80:A939` | Background camera. |
| `80:A941` | `85 D5` | `80` | `80:D585` | `80:A940` | Prepare display with global D. |
| `80:A94C` | `00 81` | `80` | `80:8100` | `80:A94B` | Yield under global D. |
| `80:E98F` | `00 81` | `80` | `80:8100` | `80:E98E` | Yield, making this counter value observable. |
| `80:E992` | `FF E6` | `80` | `80:E6FF` | `80:E991` | Resume interpreting. |
| `80:E848` | `F8 80` | `80` | `80:80F8` | `80:E847` | Return to scheduler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8C64

Outer task in x1-shared-8092a2. D zero, DBR $86, binary arithmetic and byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8C64   8   8   LDX $39
80:8C66   8   8   JSR ($8C85,X)     ; Offset two enters the scene.
80:8C69   8   8   LDX $39           ; The post-dispatch Start test only runs after the nested loop returns.
80:8C6B   8   8   BEQ $80:8C84
80:8C6D   8   8   LDA $AC
80:8C6F   8   8   BIT #$10
80:8C71   8   8   BEQ $80:8C84
80:8C73   8   8   LDA #$F1
80:8C75   8   8   JSR $888B         ; Outer input can cause a separate request.
80:8C78   8   8   LDA #$02
80:8C7A   8   8   STA $38           ; Switch to the next major state.
80:8C7C   8   8   STZ $39
80:8C7E   8   8   STZ $3A
80:8C80   8   8   STZ $3B
80:8C82   8   8   STZ $3C
80:8C84   8   8   RTS
```

### 80:8C8D

Previous phase establishes the zeroed scene record.

```asm
; Source    M   X   Instruction       Interpretation
80:8C8D   8   8   LDA #$02
80:8C8F   8   8   STA $39           ; Select offset two.
80:8C91   8   8   STZ $0BA1
80:8C94   8   8   STZ $C3
80:8C96   8   8   STZ $C3
80:8C98   8   8   LDX #$00
80:8C9A   8   8   JSR $8B90         ; Reset first destination.
80:8C9D   8   8   LDX #$01
80:8C9F   8   8   JSR $8B90         ; Reset second destination.
80:8CA2   8   8   JSR $891B         ; Reset display.
80:8CA5   8   8   JSR $DB55         ; Clear actor and camera storage, including $0E68.
80:8CA8   8   8   JSR $8BCB         ; Disable HDMA.
80:8CAB   8   8   JMP $8A45         ; Return through display clearing.
```

### 80:8CAE

Scene entry.

```asm
; Source    M   X   Instruction       Interpretation
80:8CAE   8   8   JMP $A64E         ; Retain the return to $8C69.
```

### 80:A64E

Loop from x1-pool-f3cf-3d.

```asm
; Source    M   X   Instruction       Interpretation
80:A64E   8   8   PEA $0E68
80:A651   8   8   PLD               ; D now points to scene state.
80:A652   8   8   INC $0B9C         ; Increment once before each dispatch.
80:A655   8   8   LDX $01
80:A657   8   8   JSR ($A668,X)     ; Primary phase zero, two or four.
80:A65A   8   8   LDA $35
80:A65C   8   8   BNE $80:A663      ; Completion alone bypasses the yield.
80:A65E   8   8   JSR $A946         ; Temporarily use D zero while yielding.
80:A661   8   8   BRA $80:A652
```

### 80:A663

Completed.

```asm
; Source    M   X   Instruction       Interpretation
80:A663   8   8   PEA $0000
80:A666   8   8   PLD               ; Restore D zero explicitly.
80:A667   8   8   RTS
```

### 80:A66E

Setup phase.

```asm
; Source    M   X   Instruction       Interpretation
80:A66E   8   8   LDA #$02
80:A670   8   8   STA $01           ; Select phase two for the next iteration.
80:A672   8   8   PEA $0000
80:A675   8   8   PLD               ; Use global D.
```

### 80:A676

Load the first scene.

```asm
; Source    M   X   Instruction       Interpretation
80:A676   8   8   LDA #$09
80:A678   8   8   STA $2105         ; Mode nine.
80:A67B   8   8   LDA #$04
80:A67D   8   8   STA $1F12
80:A680   8   8   STA $1F11         ; Both bars receive phase four.
80:A683   8   8   REP #$10
80:A685   8  16   LDY #$0174
80:A688   8  16   JSL $828011       ; Palette selector $0174 needs Y16.
80:A68C   8  16   SEP #$10
80:A68E   8   8   LDY #$12
80:A690   8   8   JSL $828011       ; Palette selector $12 with Y8.
80:A694   8   8   LDY #$20
80:A696   8   8   JSR $B301         ; Common list.
80:A699   8   8   JSR $8100         ; Yield.
80:A69C   8   8   LDY #$58
80:A69E   8   8   JSR $B301         ; Scene list.
80:A6A1   8   8   JSR $8100         ; Yield.
80:A6A4   8   8   LDA #$23
80:A6A6   8   8   STA $1F7A
80:A6A9   8   8   JSR $BAD7         ; Layout $23 in x1-shared-80bad7.
80:A6AC   8   8   REP #$20
80:A6AE  16   8   LDA #$0100
80:A6B1  16   8   STA $1E4D         ; Foreground X starts at 256.
80:A6B4  16   8   STZ $1E50
80:A6B7  16   8   STZ $1E8D
80:A6BA  16   8   STZ $1E90         ; Other integer coordinates start at zero.
80:A6BD  16   8   SEP #$20
```

### 80:A6BF

Initialize the layers, object worker and resource request.

```asm
; Source    M   X   Instruction       Interpretation
80:A6BF   8   8   INC $1E9A
80:A6C2   8   8   JSR $B584         ; Initial foreground work.
80:A6C5   8   8   JSR $B58D         ; Initial background work.
80:A6C8   8   8   INC $1E48
80:A6CB   8   8   INC $1E88
80:A6CE   8   8   LDA #$04
80:A6D0   8   8   STA $1E49         ; Hold foreground coordinates.
80:A6D3   8   8   LDA #$0C
80:A6D5   8   8   STA $1E89         ; Hold background coordinates.
80:A6D8   8   8   LDA #$04
80:A6DA   8   8   STA $C0           ; Main mask four.
80:A6DC   8   8   LDA #$10
80:A6DE   8   8   STA $C1           ; Sub mask sixteen.
80:A6E0   8   8   LDA #$02
80:A6E2   8   8   STA $C9
80:A6E4   8   8   LDA #$41
80:A6E6   8   8   STA $CA           ; Color operation $41.
80:A6E8   8   8   STZ $CB
80:A6EA   8   8   STZ $CC
80:A6EC   8   8   STZ $CD
80:A6EE   8   8   STZ $1F08         ; Group zero.
80:A6F1   8   8   LDA #$23
80:A6F3   8   8   STA $1F7A
80:A6F6   8   8   JSR $B08B         ; Register object worker in slot $40.
80:A6F9   8   8   JSR $8100         ; Yield at least once.
80:A6FC   8   8   LDA $0040
80:A6FF   8   8   BNE $80:A6F9      ; Continue while the slot is active.
80:A701   8   8   LDA #$9D
80:A703   8   8   STA $98           ; Select $9D.
80:A705   8   8   STZ $F8
80:A707   8   8   STZ $F9
80:A709   8   8   JSR $B252         ; Schedule resource work.
80:A70C   8   8   LDA #$80
80:A70E   8   8   JSR $888B         ; Queue CPU command $80.
80:A711   8   8   JSR $8973         ; Raise brightness.
80:A714   8   8   PEA $0E68
80:A717   8   8   PLD               ; Restore the scene page.
80:A718   8   8   RTS
```

### 80:A719

Primary phase two.

```asm
; Source    M   X   Instruction       Interpretation
80:A719   8   8   REP #$20
80:A71B  16   8   LDA $1E4D
80:A71E  16   8   STA $1E6A         ; Save integer foreground X.
80:A721  16   8   LDA $1E50
80:A724  16   8   STA $1E6C         ; Save integer foreground Y.
80:A727  16   8   SEP #$20
80:A729   8   8   LDX $02
80:A72B   8   8   JSR ($A745,X)     ; Raw even byte offset into fourteen local words.
80:A72E   8   8   LDA $00A7
80:A731   8   8   ORA $00A8         ; Combine both held bytes after the substep.
80:A734   8   8   BEQ $80:A742      ; All sixteen bits participate.
80:A736   8   8   LDA #$04
80:A738   8   8   STA $01           ; Any held input selects primary phase four.
80:A73A   8   8   LDY #$04
80:A73C   8   8   LDA #$F6
80:A73E   8   8   JSL $80887F       ; Append CPU command $F6 with parameter four.
80:A742   8   8   JMP $A931         ; Update even on the visit selecting exit.
```

### 80:A761

Substep zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A761   8   8   LDA #$16
80:A763   8   8   STA $02           ; Offset $16 comes next, skipping the middle of the table.
80:A765   8   8   LDA #$8F
80:A767   8   8   JSL $80E9EE       ; Launch text selector $8F.
80:A76B   8   8   JMP $A950         ; Attempt one allocation of short ID $3D. The separate actor's dependence on progress seven through eleven is in x1-pool-f3cf-3d.
```

### 80:A76E

Progress equals 2.

```asm
; Source    M   X   Instruction       Interpretation
80:A76E   8   8   LDA $1F3C
80:A771   8   8   CMP #$02
80:A773   8   8   BNE $80:A77F      ; An overshoot also waits.
80:A775   8   8   LDA #$18
80:A777   8   8   STA $02           ; Select offset $18.
80:A779   8   8   LDA #$89
80:A77B   8   8   JSL $8088CD       ; Append CPU request $89.
80:A77F   8   8   RTS
```

### 80:A780

Progress equals 3.

```asm
; Source    M   X   Instruction       Interpretation
80:A780   8   8   LDA $1F3C
80:A783   8   8   CMP #$03
80:A785   8   8   BNE $80:A791      ; An overshoot also waits.
80:A787   8   8   LDA #$1A
80:A789   8   8   STA $02           ; Select offset $1A.
80:A78B   8   8   LDA #$89
80:A78D   8   8   JSL $8088CD       ; Append CPU request $89.
80:A791   8   8   RTS
```

### 80:A792

Progress equals 4.

```asm
; Source    M   X   Instruction       Interpretation
80:A792   8   8   LDA $1F3C
80:A795   8   8   CMP #$04
80:A797   8   8   BNE $80:A7A3      ; An overshoot also waits.
80:A799   8   8   LDA #$0E
80:A79B   8   8   STA $02           ; Select offset $0E.
80:A79D   8   8   LDA #$89
80:A79F   8   8   JSL $8088CD       ; Append CPU request $89.
80:A7A3   8   8   RTS
```

### 80:A7A4

Offset fourteen.

```asm
; Source    M   X   Instruction       Interpretation
80:A7A4   8   8   LDA $1F3C
80:A7A7   8   8   CMP #$05
80:A7A9   8   8   BNE $80:A7BD      ; Wait for five.
80:A7AB   8   8   PHD
80:A7AC   8   8   PEA $0000
80:A7AF   8   8   PLD
80:A7B0   8   8   JSR $8995         ; Fade to blank under global D.
80:A7B3   8   8   PLD
80:A7B4   8   8   LDA #$10
80:A7B6   8   8   STA $02
80:A7B8   8   8   LDA #$04
80:A7BA   8   8   TSB $00A2         ; Set bit two of the display request.
80:A7BD   8   8   RTS
```

### 80:A7BE

Offset sixteen.

```asm
; Source    M   X   Instruction       Interpretation
80:A7BE   8   8   LDA #$02
80:A7C0   8   8   STA $02           ; Return to offset two.
80:A7C2   8   8   LDA #$0F
80:A7C4   8   8   STA $00B3         ; Set brightness fifteen directly.
80:A7C7   8   8   RTS
```

### 80:A7C8

Offset two.

```asm
; Source    M   X   Instruction       Interpretation
80:A7C8   8   8   LDA $1F3C
80:A7CB   8   8   CMP #$06
80:A7CD   8   8   BNE $80:A7DE      ; Only progress six advances.
80:A7CF   8   8   LDA #$04
80:A7D1   8   8   STA $02
80:A7D3   8   8   LDA #$01
80:A7D5   8   8   TSB $00C0         ; Enable bit zero of the main mask.
80:A7D8   8   8   LDA #$1E
80:A7DA   8   8   STA $34           ; Thirty visits per request.
80:A7DC   8   8   STZ $33           ; Reset relative selector.
80:A7DE   8   8   RTS
```

### 80:A7DF

Offset four.

```asm
; Source    M   X   Instruction       Interpretation
80:A7DF   8   8   DEC $34
80:A7E1   8   8   BNE $80:A807      ; Decrement before testing.
80:A7E3   8   8   LDA #$1E
80:A7E5   8   8   STA $34           ; Reload thirty even on the fourth request.
80:A7E7   8   8   REP #$30
80:A7E9  16  16   LDA $33
80:A7EB  16  16   AND #$00FF        ; Discard the adjacent counter.
80:A7EE  16  16   CLC
80:A7EF  16  16   ADC #$0176
80:A7F2  16  16   TAY
80:A7F3  16  16   JSL $828011       ; Wide selector $0176 plus zero, two, four or six.
80:A7F7  16  16   SEP #$30
80:A7F9   8   8   INC $33
80:A7FB   8   8   INC $33
80:A7FD   8   8   LDA $33
80:A7FF   8   8   CMP #$08
80:A801   8   8   BCC $80:A807      ; Carry clear repeats until the relative selector reaches eight.
80:A803   8   8   LDA #$06
80:A805   8   8   STA $02
80:A807   8   8   RTS
```

### 80:A808

Offset six.

```asm
; Source    M   X   Instruction       Interpretation
80:A808   8   8   LDA $1F3C
80:A80B   8   8   CMP #$09
80:A80D   8   8   BNE $80:A82D      ; Progress must equal nine on every movement visit.
80:A80F   8   8   LDA #$04
80:A811   8   8   TSB $00A2
80:A814   8   8   REP #$21          ; Clear carry, enter word mode.
80:A816  16   8   STZ $00BE
80:A819  16   8   LDA $1E4D
80:A81C  16   8   ADC #$FFF8
80:A81F  16   8   STA $1E4D         ; Subtract eight.
80:A822  16   8   CMP #$0080
80:A825  16   8   SEP #$20
80:A827   8   8   BNE $80:A82D      ; SEP preserves comparison Z. Exact X=128 advances after sixteen steps from 256.
80:A829   8   8   LDA #$08
80:A82B   8   8   STA $02
80:A82D   8   8   RTS
```

### 80:A82E

Offset eight.

```asm
; Source    M   X   Instruction       Interpretation
80:A82E   8   8   LDA $1F3C
80:A831   8   8   CMP #$0C
80:A833   8   8   BNE $80:A85E      ; Wait for progress twelve.
80:A835   8   8   LDA #$0A
80:A837   8   8   STA $02
80:A839   8   8   STZ $00BE
80:A83C   8   8   STZ $00BF
80:A83F   8   8   STZ $00C9
80:A842   8   8   LDA #$84
80:A844   8   8   STA $00CA         ; Switch color operation to $84.
80:A847   8   8   LDA #$1F
80:A849   8   8   STA $00CB
80:A84C   8   8   STA $00CC
80:A84F   8   8   STA $00CD         ; Seed all three counters with 31.
80:A852   8   8   LDA #$86
80:A854   8   8   JSL $8088CD       ; Append CPU request $86.
80:A858   8   8   LDY #$18
80:A85A   8   8   JSL $808A7B       ; Append transfer list at byte offset $18.
80:A85E   8   8   RTS
```

### 80:A85F

Offset ten.

```asm
; Source    M   X   Instruction       Interpretation
80:A85F   8   8   DEC $00CB
80:A862   8   8   DEC $00CC
80:A865   8   8   DEC $00CD
80:A868   8   8   BNE $80:A86E      ; Decrement all three but branch only on the last result.
80:A86A   8   8   LDA #$0C
80:A86C   8   8   STA $02           ; Select offset twelve.
80:A86E   8   8   RTS
```

### 80:A86F

Offset twelve.

```asm
; Source    M   X   Instruction       Interpretation
80:A86F   8   8   LDA $1F3C
80:A872   8   8   CMP #$0D
80:A874   8   8   BNE $80:A8B6      ; Progress thirteen is the last increment of the first text task.
80:A876   8   8   PHD
80:A877   8   8   PEA $0000
80:A87A   8   8   PLD
80:A87B   8   8   JSR $8995         ; Fade to blank under global D.
80:A87E   8   8   PLD
80:A87F   8   8   LDA #$12
80:A881   8   8   STA $02           ; Write next substep under scene D.
80:A883   8   8   PEA $0000
80:A886   8   8   PLD               ; Return to global D.
80:A887   8   8   LDY #$7C
80:A889   8   8   JSL $828011       ; Palette request.
80:A88D   8   8   LDY #$68
80:A88F   8   8   JSR $B301         ; Scene-specific list.
80:A892   8   8   JSR $8100         ; Yield.
80:A895   8   8   LDA #$24
80:A897   8   8   STA $1F7A
80:A89A   8   8   JSR $BAD7         ; Load layout $24.
```

### 80:A89D

Return from the second layout.

```asm
; Source    M   X   Instruction       Interpretation
80:A89D   8   8   REP #$20
80:A89F  16   8   STZ $1E4D         ; Reset foreground X.
80:A8A2  16   8   STZ $1E50         ; Reset foreground Y.
80:A8A5  16   8   SEP #$20
80:A8A7   8   8   INC $1E9A
80:A8AA   8   8   JSR $B584         ; Reinitialize foreground only.
80:A8AD   8   8   PEA $0E68
80:A8B0   8   8   PLD               ; Restore scene D.
80:A8B1   8   8   LDA #$04
80:A8B3   8   8   TSB $00A2         ; Set display request bit two.
80:A8B6   8   8   RTS
```

### 80:A8B7

Offset eighteen, shared with x1-shared-80e709.

```asm
; Source    M   X   Instruction       Interpretation
80:A8B7   8   8   LDA #$14
80:A8B9   8   8   STA $02
80:A8BB   8   8   LDA #$0F
80:A8BD   8   8   STA $00B3         ; Brightness fifteen.
80:A8C0   8   8   LDA #$02
80:A8C2   8   8   STA $00C9
80:A8C5   8   8   LDA #$20
80:A8C7   8   8   STA $00CA         ; Color operation $20.
80:A8CA   8   8   STZ $00CB
80:A8CD   8   8   STZ $00CC
80:A8D0   8   8   STZ $00CD
80:A8D3   8   8   LDA #$01
80:A8D5   8   8   STA $33           ; Initial pulse delta is positive one.
80:A8D7   8   8   LDA #$90
80:A8D9   8   8   JSL $80E9EE       ; Launch selector $90, resetting $1F35.
80:A8DD   8   8   LDA #$01
80:A8DF   8   8   STA $1F35         ; Enable the optional next-cell write immediately afterward.
80:A8E2   8   8   RTS
```

### 80:A8E3

Offset twenty.

```asm
; Source    M   X   Instruction       Interpretation
80:A8E3   8   8   LDA $0B9C
80:A8E6   8   8   AND #$1F          ; Check counter modulo 32.
80:A8E8   8   8   BNE $80:A8F0
80:A8EA   8   8   LDA #$85
80:A8EC   8   8   JSL $8088CD       ; Append request $85 even if this is the final visit.
80:A8F0   8   8   LDA $1F3C
80:A8F3   8   8   CMP #$01
80:A8F5   8   8   BNE $80:A8FC      ; Continue unless progress equals one.
80:A8F7   8   8   LDA #$04
80:A8F9   8   8   STA $01           ; Select exit without pulsing.
80:A8FB   8   8   RTS
```

### 80:A8FC

Pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:A8FC   8   8   LDA $0B9C
80:A8FF   8   8   LSR A
80:A900   8   8   BCC $80:A918      ; Carry clear on even ticks skips arithmetic.
80:A902   8   8   LDA $00CB
80:A905   8   8   CLC
80:A906   8   8   ADC $33
80:A908   8   8   STA $00CB         ; Only the first channel changes.
80:A90B   8   8   BEQ $80:A911      ; Reverse at zero.
80:A90D   8   8   CMP #$0F
80:A90F   8   8   BNE $80:A918      ; Also reverse at fifteen.
80:A911   8   8   LDA $33
80:A913   8   8   EOR #$FF
80:A915   8   8   INC A
80:A916   8   8   STA $33           ; Negate delta in byte arithmetic.
80:A918   8   8   JMP $DDF1         ; Apply foreground before the regular combined update.
```

### 80:A91B

Primary phase four from x1-shared-808147.

```asm
; Source    M   X   Instruction       Interpretation
80:A91B   8   8   INC $35           ; Mark complete under scene D.
80:A91D   8   8   PHD
80:A91E   8   8   PEA $0000
80:A921   8   8   PLD
80:A922   8   8   JSR $8995         ; Fade with global D.
80:A925   8   8   LDA #$04
80:A927   8   8   STA $0039         ; Outer substate four.
80:A92A   8   8   LDX #$30
80:A92C   8   8   JSR $8147         ; Cancel slot $60 by clearing its first word. The task pointer survives.
80:A92F   8   8   PLD               ; Restore scene D for the completion test.
80:A930   8   8   RTS
```

### 80:A931

Combined pass.

```asm
; Source    M   X   Instruction       Interpretation
80:A931   8   8   PHP
80:A932   8   8   PHD
80:A933   8   8   JSR $D35B         ; Short slots.
80:A936   8   8   JSR $DDF1         ; Foreground camera.
80:A939   8   8   JSR $DEF1         ; Background camera.
80:A93C   8   8   PEA $0000
80:A93F   8   8   PLD
80:A940   8   8   JSR $D585         ; Prepare display with global D.
80:A943   8   8   PLD               ; Restore scene D.
80:A944   8   8   PLP
```

### 80:A945

Return.

```asm
; Source    M   X   Instruction       Interpretation
80:A945   8   8   RTS               ; Byte widths restored by PLP.
```

### 80:A946

Loop yield.

```asm
; Source    M   X   Instruction       Interpretation
80:A946   8   8   PHD
80:A947   8   8   PEA $0000
80:A94A   8   8   PLD
80:A94B   8   8   JSR $8100         ; Yield under global D.
80:A94E   8   8   PLD               ; Restore scene D.
80:A94F   8   8   RTS
```

### 80:E98B

Progress producer inside task $80:E6C7. D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:E98B   8   8   INC $1F3C         ; Increment the global counter.
80:E98E   8   8   JSR $8100         ; Yield, making this counter value observable.
80:E991   8   8   JMP $E6FF         ; Resume interpreting.
```

### 80:E83C

Task termination.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060         ; Clear status.
80:E83F   8   8   STZ $1F3C         ; Reset progress, including the final value one or thirteen.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Set the adjacent byte to one.
80:E847   8   8   JMP $80F8         ; Return to scheduler.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-8092a2.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-45.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-80e709.md`
- `docs/parity/native-code/x1/x1-shared-80e9d8.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`
- `XSharp/Engine/Demos/BizHawkImport.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `tools/parity/test_x1_bank80_scenes.py`

## Open questions

- Regression case. Inject milestones at explicit loop yields, including overshoots. Check four 30-visit palette waits, sixteen eight-pixel steps, the 31-visit color descent and an entire 60-visit pulse. Each single held bit must allow the current substep to finish before selecting exit. Independently run both actual text tasks with empty queues and no input. The first emits thirteen progress increments and requests 2599 total wait units. The second emits one increment and requests 3673. Their last increments each precede a single yield and termination.
- X1CapsuleDialogueTextControl models increment and termination through Visible. The scene uses exact values, including the short terminal windows. Its second task also enables the provisional write in x1-shared-80e709. A campaign importer treating $0E68 as ordinary enemy storage, as in BizHawkImport's gameplay scan, would miss the scene page and nested substate.
- Wait totals count one for $8100 and the byte delay for $810C with zero meaning 256. Queue consumption is assumed between waits. The scene test isolates resource loads, display preparation, scheduler waits and closing fades. The producer test is independent, so true interleaving and screen duration remain open. Neither test establishes the X2 or X3 opening path.
