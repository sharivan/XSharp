# X1 — Optional weapon demonstration, text waits and scripted player input

X1 USA v1.0, $80:ABB0 at headerless file offset $002BB0. The completion path checks $1FA0 before entering this scene. On the reviewed new-stage route the eligible indices are one through eight with no prior clear. The scene reuses a cleared actor record as a controller, substitutes a resource stage twice and eventually selects the stage weapon directly. It pulses the mapped player input six times, or 51 times for stage four, if the 240-visit demonstration runs without interruption. Any held input sampled after a play step requests an early fade.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 | +$01 | 1 | Outer phase 0, 2 or 4. | `80:ABB7`, `80:ABD2`, `80:ACE5`, `80:AF16` |
| D = $0E68 | +$02 | 1 | Even local step $00..$1E. The $0E to $1C and $1E to $10 edges change the table order. | `80:ACD6`, `80:ADEF`, `80:AE3E` |
| D = $0E68 | +$1A | 2 | Foreground signed 8.8 Y increment. | `80:AD21`, `80:AF06`, `80:AF31` |
| D = $0E68 | +$1C | 2 | Background signed 8.8 Y increment. | `80:AD26`, `80:AF0B`, `80:AF45` |
| D = $0E68 | +$33 | 1 | Ramp, delay, saved stage and finally pulse countdown. | `80:AD46`, `80:AD59`, `80:AE25`, `80:AFDB`, `80:B003`, `80:AEA3`, `80:AEC8` |
| D = $0E68 | +$34 | 1 | 240 demonstration visits, later 32 departure visits. | `80:AEA7`, `80:AEAC`, `80:AEFF`, `80:AF10` |
| D = $0E68 | +$35 | 1 | Scene completion. | `80:ABBC`, `80:AF1B` |
| D = $0E68 | +$36 | 2 | Palette phase byte and separate eight-tick counter. | `80:AD18`, `80:AD1A`, `80:B056`, `80:B062` |
| Low WRAM | $1FA0 | 1 | Nonzero suppresses this scene. | `80:95A6`, `80:95B2`, `80:9B10`, `80:9BEB` |
| Low WRAM | $1F7A | 1 | Real stage, alternate resource stage or temporary player stage zero. | `80:AC24`, `80:AC30`, `80:AC9B`, `80:ACAF`, `80:AFDD`, `80:B011` |
| Low WRAM | $1F99 | 1 | Armor bits select the map patch and four fixed small records. | `80:AC35`, `80:AC38`, `80:AF82` |
| Low WRAM | $1F27 | 1 | Background service status. Six when requested. | `80:E047`, `80:AD88` |
| Low WRAM | $0040 | 1 | Object staging status. | `80:AC9E`, `80:ACA4` |
| Low WRAM | $0060 | 2 | Text slot. Poll the first byte and clear both on exit. | `80:ADD0`, `80:ADE8`, `80:AF27` |
| Low WRAM | $00A7 | 2 | Held input. Either byte nonzero requests exit after the local step. | `80:ACDB`, `80:ACDE` |
| Low WRAM | $0B9C | 1 | Outer iteration counter, wraps at 256. | `80:ABB4` |
| Low WRAM | $00CB | 3 | Fixed color components. | `80:AC89`, `80:AD63`, `80:ADC4`, `80:ADF7`, `80:AE27`, `80:AE59` |
| Low WRAM | $1E4C | 6 | Foreground X and Y, each a fractional byte followed by an integer word. | `80:ACBF`, `80:ACC5`, `80:AF31`, `80:AF3D` |
| Low WRAM | $1E6A | 4 | Foreground snapshots, integer X and Y only. | `80:ACBF`, `80:ACC5` |
| Low WRAM | $1E8C | 6 | Background X and Y, each a fractional byte followed by an integer word. | `80:ACCB`, `80:ACD1`, `80:AF45`, `80:AF51` |
| Low WRAM | $1EAA | 4 | Background snapshots, integer X and Y only. | `80:ACCB`, `80:ACD1` |
| Low WRAM | $1928 | 128 | First four small records, stride 32. Status +0, mode +2, integer X/Y +5/+8, selectors +$0A/$0B and parameter +$11. | `80:AF8D`, `80:AF95`, `80:AF9A`, `80:AF9F`, `80:AFA6`, `80:AFAB`, `80:AFB3`, `80:AFC1` |
| Low WRAM | $0BAA | 2 | Player action and nested step during departure. | `80:AEB6`, `80:AEB9` |
| Low WRAM | $0BB0 | 2 | Player integer Y. Thresholds use unsigned word comparisons. | `80:B052`, `80:AE8E`, `80:AEF2` |
| Low WRAM | $0BDB | 1 | Equipped even offset. | `80:B006`, `80:B014`, `80:B01F`, `80:B039` |
| Low WRAM | $1F87 | 16 | Eight packed weapon words. High byte is written at $1F86 plus the equipped offset. | `80:B00C` |
| Low WRAM | $0C0F | 1 | Weapon parameter indexed by stage. | `80:B024`, `80:B027` |
| Low WRAM | $0BE3 | 1 | Mapped player input byte during the demonstration. | `80:AEC5`, `80:AEE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:ABCA` | `D0 AB` | `80` | `80:ABD0` | `80:ABB9` | Offset $00. Setup. |
| `80:ABCC` | `BA AC` | `80` | `80:ACBA` | `80:ABB9` | Offset $02. Update. |
| `80:ABCE` | `1B AF` | `80` | `80:AF1B` | `80:ABB9` | Offset $04. Fade and cancel. |
| `80:ACF2` | `12 AD` | `80` | `80:AD12` | `80:ACD8` | Offset $00. Initialize. |
| `80:ACF4` | `2B AD` | `80` | `80:AD2B` | `80:ACD8` | Offset $02. Move planes. |
| `80:ACF6` | `56 AD` | `80` | `80:AD56` | `80:ACD8` | Offset $04. Ramp up. |
| `80:ACF8` | `6D AD` | `80` | `80:AD6D` | `80:ACD8` | Offset $06. Background request and armor. |
| `80:ACFA` | `88 AD` | `80` | `80:AD88` | `80:ACD8` | Offset $08. Wait for background. |
| `80:ACFC` | `AF AD` | `80` | `80:ADAF` | `80:ACD8` | Offset $0A. Ramp down. |
| `80:ACFE` | `D0 AD` | `80` | `80:ADD0` | `80:ACD8` | Offset $0C. First text wait. |
| `80:AD00` | `E8 AD` | `80` | `80:ADE8` | `80:ACD8` | Offset $0E. Second text wait. |
| `80:AD02` | `47 AE` | `80` | `80:AE47` | `80:ACD8` | Offset $10. Short ramp. |
| `80:AD04` | `65 AE` | `80` | `80:AE65` | `80:ACD8` | Offset $12. Move background left. |
| `80:AD06` | `85 AE` | `80` | `80:AE85` | `80:ACD8` | Offset $14. Player arrival. |
| `80:AD08` | `AC AE` | `80` | `80:AEAC` | `80:ACD8` | Offset $16. Scripted input. |
| `80:AD0A` | `E9 AE` | `80` | `80:AEE9` | `80:ACD8` | Offset $18. Player departure. |
| `80:AD0C` | `10 AF` | `80` | `80:AF10` | `80:ACD8` | Offset $1A. Separate the planes. |
| `80:AD0E` | `08 AE` | `80` | `80:AE08` | `80:ACD8` | Offset $1C. Four-visit delay. |
| `80:AD10` | `38 AE` | `80` | `80:AE38` | `80:ACD8` | Offset $1E. Sixty-visit delay. |
| `80:95C0` | `01 A0` | `80` | `80:A001` | `80:95BF` | Clear mask. |
| `80:9BF1` | `B0 AB` | `80` | `80:ABB0` | `80:9BF0` | Optional call. |
| `80:ABC1` | `55 AF` | `80` | `80:AF55` | `80:ABC0` | Yield. |
| `80:ABED` | `B0 87` | `80` | `80:87B0` | `80:ABEC` | Initial command. |
| `80:AC03` | `01 B3` | `80` | `80:B301` | `80:AC02` | List $20. |
| `80:AC0B` | `01 B3` | `80` | `80:B301` | `80:AC0A` | List $54. |
| `80:AC19` | `01 B3` | `80` | `80:B301` | `80:AC18` | Stage list. |
| `80:AC28` | `D7 BA` | `80` | `80:BAD7` | `80:AC27` | Level loader. |
| `80:AC6E` | `84 B5` | `80` | `80:B584` | `80:AC6D` | Foreground setup. |
| `80:AC71` | `8D B5` | `80` | `80:B58D` | `80:AC70` | Background setup. |
| `80:AC9F` | `8B B0` | `80` | `80:B08B` | `80:AC9E` | Group request. |
| `80:ACB3` | `73 89` | `80` | `80:8973` | `80:ACB2` | Fade in. |
| `80:ACEC` | `7F 88 80` | encoded | `80:887F` | `80:ACEB` | Skip command. |
| `80:ACF0` | `5F AF` | `80` | `80:AF5F` | `80:ACEF` | Update tail. |
| `80:AD2C` | `2C AF` | `80` | `80:AF2C` | `80:AD2B` | Converge. |
| `80:AD7E` | `2E E0 80` | encoded | `80:E02E` | `80:AD7D` | Background change. |
| `80:AD86` | `80 AF` | `80` | `80:AF80` | `80:AD85` | Armor bits. |
| `80:ADC0` | `EE E9 80` | encoded | `80:E9EE` | `80:ADBF` | Initial text. |
| `80:ADCE` | `56 B0` | `80` | `80:B056` | `80:ADCD` | Palette tick. |
| `80:ADE2` | `EE E9 80` | encoded | `80:E9EE` | `80:ADE1` | Stage text. |
| `80:AE1E` | `11 80 82` | encoded | `82:8011` | `80:AE1D` | Stage palette. |
| `80:AE80` | `D6 AF` | `80` | `80:AFD6` | `80:AE7F` | Player setup. |
| `80:AE88` | `2E 81 81` | encoded | `81:812E` | `80:AE87` | Player arrival. |
| `80:AEE5` | `2E 81 81` | encoded | `81:812E` | `80:AEE4` | Player input. |
| `80:AEEA` | `2E 81 81` | encoded | `81:812E` | `80:AEE9` | Player departure. |
| `80:AF19` | `2C AF` | `80` | `80:AF2C` | `80:AF18` | Diverge. |
| `80:AF23` | `95 89` | `80` | `80:8995` | `80:AF22` | Fade out. |
| `80:AF28` | `47 81` | `80` | `80:8147` | `80:AF27` | Task cancellation. |
| `80:AF5B` | `00 81` | `80` | `80:8100` | `80:AF5A` | Yield. |
| `80:AF62` | `F3 D3` | `80` | `80:D3F3` | `80:AF61` | Weapon pass. |
| `80:AF65` | `5B D3` | `80` | `80:D35B` | `80:AF64` | Small actor pass. |
| `80:AF68` | `F1 DD` | `80` | `80:DDF1` | `80:AF67` | Foreground. |
| `80:AF6B` | `F1 DE` | `80` | `80:DEF1` | `80:AF6A` | Background. |
| `80:AF6E` | `D3 D2` | `80` | `80:D2D3` | `80:AF6D` | Actor pass. |
| `80:AF71` | `50 D4` | `80` | `80:D450` | `80:AF70` | Actor pass. |
| `80:AF78` | `85 D5` | `80` | `80:D585` | `80:AF77` | Display. |
| `80:AFE9` | `2E 81 81` | encoded | `81:812E` | `80:AFE8` | Initial player update. |
| `80:B01C` | `7B 8A 80` | encoded | `80:8A7B` | `80:B01B` | Weapon list. |
| `80:B034` | `00 80 82` | encoded | `82:8000` | `80:B033` | Weapon palette. |
| `80:B044` | `11 80 82` | encoded | `82:8011` | `80:B043` | Wide palette. |
| `80:B074` | `11 80 82` | encoded | `82:8011` | `80:B073` | Alternating stage palette. |
| `80:B081` | `11 80 82` | encoded | `82:8011` | `80:B080` | Plain palette. |
| `86:F5C7` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 1. |
| `86:F5C9` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 2. |
| `86:F5CB` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 3. |
| `86:F5CD` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 4. |
| `86:F5CF` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 5. |
| `86:F5D1` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 6. |
| `86:F5D3` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 7. |
| `86:F5D5` | `C1 F6` | `86` | `86:F6C1` | `80:AC18` | Staging list at stage 8. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:88C0` | `0308C0` | `80:95B6` | 13 | 1 | 1 | 13 | Stages zero through twelve. Only one through eight have a nonzero enable. Stage zero exits before this load. |
| `86:88CD` | `0308CD` | `80:95C5` | 9 | 1 | 1 | 9 | Zero followed by ascending one-bit masks for stages one through eight. Only the latter are admitted. |
| `86:BAB8` | `033AB8` | `80:B024` | 9 | 1 | 1 | 9 | Per-weapon values 3, 2, 1, 1, 6, 1, 3, 3, 1. Index zero is a synthetic baseline outside the ordinary scene gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:95A6

Stage entry gate. D zero and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:95A6   8   8   STZ $1FA0         ; Default to permitting the later demonstration.
80:95A9   8   8   LDX $1F7A
80:95AC   8   8   BNE $80:95B6      ; Stage zero bypasses it.
80:95AE   8   8   LDA #$16
80:95B0   8   8   STA $D3           ; Select outer phase $16.
80:95B2   8   8   STA $1FA0         ; The same nonzero value suppresses the scene.
80:95B5   8   8   RTS
```

### 80:95B6

Only the ordinary first-clear path leaves $1FA0 zero here.

```asm
; Source    M   X   Instruction       Interpretation
80:95B6   8   8   LDA $88C0,X       ; Read the stage-enable byte before the range test.
80:95B9   8   8   BEQ $80:95AE
80:95BB   8   8   CPX #$09
80:95BD   8   8   BCS $80:95AE      ; Stage nine and above select the bypass.
80:95BF   8   8   JSR $A001         ; Pack bit six of the eight weapon high bytes into the clear mask.
80:95C2   8   8   LDX $1F7A
80:95C5   8   8   AND $88CD,X       ; Test 1 shifted left by stage minus one.
80:95C8   8   8   BNE $80:95AE      ; Already cleared selects the bypass.
80:95CA   8   8   LDA #$02
80:95CC   8   8   STA $D3           ; Otherwise continue at phase two.
```

### 80:9B0A

Alternative exit. This path can still disable the demonstration during gameplay.

```asm
; Source    M   X   Instruction       Interpretation
80:9B0A   8   8   LDA #$0A
80:9B0C   8   8   STA $D3           ; Phase $0A.
80:9B0E   8   8   STZ $D4
80:9B10   8   8   STA $1FA0         ; Override the earlier decision.
80:9B13   8   8   RTS
```

### 80:9BD5

Stage completion transition. M8/X8 and D zero. Transient resets straddle the optional call.

```asm
; Source    M   X   Instruction       Interpretation
80:9BD5   8   8   LDX #$00
80:9BD7   8   8   JSR $8B90
80:9BDA   8   8   LDX #$01
80:9BDC   8   8   JSR $8B90
80:9BDF   8   8   JSR $891B         ; Clear transient records, including the $0E68 controller.
80:9BE2   8   8   JSR $DB55
80:9BE5   8   8   JSR $8BCB
80:9BE8   8   8   JSR $8A45
80:9BEB   8   8   LDA $1FA0         ; Recheck the suppression byte.
80:9BEE   8   8   BNE $80:9BF3
80:9BF0   8   8   JSR $ABB0         ; Enter only on zero.
80:9BF3   8   8   JSR $891B         ; Common reset on both paths.
80:9BF6   8   8   JSR $DB55
80:9BF9   8   8   JSR $8BCB
80:9BFC   8   8   JSR $8A45
```

### 80:ABB0

Main scene dispatcher. M8/X8, DBR $86, binary mode. Even offsets are trusted and the scene requires a zeroed controller.

```asm
; Source    M   X   Instruction       Interpretation
80:ABB0   8   8   PEA $0E68
80:ABB3   8   8   PLD               ; Install D = $0E68. The player remains at $0BA8.
80:ABB4   8   8   INC $0B9C         ; Increment this byte once per outer visit. Nested service waits do not execute this increment.
80:ABB7   8   8   LDX $01
80:ABB9   8   8   JSR ($ABCA,X)     ; Three program-bank words indexed by +$01.
80:ABBC   8   8   LDA $35
80:ABBE   8   8   BNE $80:ABC5      ; Any nonzero completion byte finishes the scene.
80:ABC0   8   8   JSR $AF55         ; Yield with D zero, then restore the controller.
80:ABC3   8   8   BRA $80:ABB4      ; Repeat.
```

### 80:ABC5

Exit.

```asm
; Source    M   X   Instruction       Interpretation
80:ABC5   8   8   PEA $0000
80:ABC8   8   8   PLD               ; Force D zero, setting Z and clearing N. M8/X8. No preserved A, X, Y or carry contract.
80:ABC9   8   8   RTS               ; Resume at $80:9BF3.
```

### 80:ABD0

Phase zero, initial resources.

```asm
; Source    M   X   Instruction       Interpretation
80:ABD0   8   8   LDA #$02
80:ABD2   8   8   STA $01           ; Advance before waiting.
80:ABD4   8   8   PEA $0000
80:ABD7   8   8   PLD               ; D zero until the setup returns.
80:ABD8   8   8   LDA #$09
80:ABDA   8   8   STA $2105         ; Write BGMODE directly.
80:ABDD   8   8   LDA #$13
80:ABDF   8   8   STA $00C0
80:ABE2   8   8   LDA #$04
80:ABE4   8   8   STA $1F12
80:ABE7   8   8   STA $1F11         ; Set both layer controls to four.
80:ABEA   8   8   LDA #$27
80:ABEC   8   8   JSR $87B0         ; Issue command $27.
80:ABEF   8   8   REP #$30
80:ABF1  16  16   LDY #$0170
80:ABF4  16  16   JSL $828011       ; Wide selector $0170.
80:ABF8  16  16   SEP #$30
80:ABFA   8   8   LDY #$12
80:ABFC   8   8   JSL $828011       ; Byte selector $12.
80:AC00   8   8   LDY #$20
80:AC02   8   8   JSR $B301         ; Stage list $20, then wait.
80:AC05   8   8   JSR $8100
80:AC08   8   8   LDY #$54
80:AC0A   8   8   JSR $B301         ; Stage list $54, then wait.
80:AC0D   8   8   JSR $8100
80:AC10   8   8   LDA $1F7A
80:AC13   8   8   ASL A
80:AC14   8   8   CLC
80:AC15   8   8   ADC #$56          ; Add twice the real stage to $56.
80:AC17   8   8   TAY
80:AC18   8   8   JSR $B301         ; Indices $58..$66 at stride two all select the same list.
80:AC1B   8   8   JSR $8100
80:AC1E   8   8   LDA $1F7A
80:AC21   8   8   CLC
80:AC22   8   8   ADC #$1A
80:AC24   8   8   STA $1F7A         ; First substitution. Use stage + $1A.
80:AC27   8   8   JSR $BAD7         ; Load the alternate level data. See x1-shared-80bad7.
80:AC2A   8   8   LDA $1F7A
80:AC2D   8   8   SEC
80:AC2E   8   8   SBC #$1A
80:AC30   8   8   STA $1F7A         ; Restore by subtraction.
```

### 80:AC33

Optional map patch and initial integer camera positions.

```asm
; Source    M   X   Instruction       Interpretation
80:AC33   8   8   REP #$20
80:AC35  16   8   LDA $1F99
80:AC38  16   8   BIT #$0002        ; Test mask $0002 in the armor word.
80:AC3B  16   8   BEQ $80:AC59
80:AC3D  16   8   LDA #$006A
80:AC40  16   8   STA $7E2556       ; Top pair, four bytes between words.
80:AC44  16   8   LDA #$006B
80:AC47  16   8   STA $7E255A
80:AC4B  16   8   LDA #$0068
80:AC4E  16   8   STA $7E2576       ; Second pair, $20 bytes farther on.
80:AC52  16   8   LDA #$0069
80:AC55  16   8   STA $7E257A
80:AC59  16   8   STZ $1E4D         ; Foreground X and Y start at zero.
80:AC5C  16   8   STZ $1E50
80:AC5F  16   8   STZ $1E8D
80:AC62  16   8   LDA #$0200
80:AC65  16   8   STA $1E90         ; Background starts at (0,$0200).
```

### 80:AC68

Continue in M8/X8 after setting the camera origins.

```asm
; Source    M   X   Instruction       Interpretation
80:AC68   8   8   SEP #$20
80:AC6A   8   8   INC $1E9A
80:AC6D   8   8   JSR $B584         ; Prepare foreground.
80:AC70   8   8   JSR $B58D         ; Prepare background.
80:AC73   8   8   INC $1E48
80:AC76   8   8   INC $1E88
80:AC79   8   8   LDA #$04
80:AC7B   8   8   STA $1E49         ; Foreground phase four.
80:AC7E   8   8   LDA #$0C
80:AC80   8   8   STA $1E89         ; Background phase $0C.
80:AC83   8   8   STZ $00C9
80:AC86   8   8   STZ $00CA
80:AC89   8   8   STZ $00CB
80:AC8C   8   8   STZ $00CC
80:AC8F   8   8   STZ $00CD
80:AC92   8   8   STZ $1F08         ; Group zero.
80:AC95   8   8   LDA $1F7A
80:AC98   8   8   CLC
80:AC99   8   8   ADC #$1A
80:AC9B   8   8   STA $1F7A         ; Second substitution. The alternate stage must persist across the waits.
80:AC9E   8   8   JSR $B08B         ; Queue the object group task.
80:ACA1   8   8   JSR $8100         ; Yield at least once.
80:ACA4   8   8   LDA $0040
80:ACA7   8   8   BNE $80:ACA1      ; Remain here until the task byte is zero.
80:ACA9   8   8   LDA $1F7A
80:ACAC   8   8   CLC
80:ACAD   8   8   ADC #$E6
80:ACAF   8   8   STA $1F7A         ; Add $E6 modulo 256 to recover the real stage.
80:ACB2   8   8   JSR $8973         ; Fade in.
80:ACB5   8   8   PEA $0E68
80:ACB8   8   8   PLD               ; Install the controller again.
80:ACB9   8   8   RTS
```

### 80:ACBA

Phase two, one scene update.

```asm
; Source    M   X   Instruction       Interpretation
80:ACBA   8   8   REP #$20
80:ACBC  16   8   LDA $1E4D
80:ACBF  16   8   STA $1E6A         ; Snapshot foreground integer X and Y before moving either plane.
80:ACC2  16   8   LDA $1E50
80:ACC5  16   8   STA $1E6C
80:ACC8  16   8   LDA $1E8D
80:ACCB  16   8   STA $1EAA         ; Also snapshot background X and Y.
80:ACCE  16   8   LDA $1E90
80:ACD1  16   8   STA $1EAC
80:ACD4  16   8   SEP #$20
80:ACD6   8   8   LDX $02
80:ACD8   8   8   JSR ($ACF2,X)     ; Call one of 16 local steps.
80:ACDB   8   8   LDA $00A7         ; Only now sample the first controller. This uses both held bytes.
80:ACDE   8   8   ORA $00A8
80:ACE1   8   8   BEQ $80:ACEF      ; Zero still runs the update tail.
80:ACE3   8   8   LDA #$04
80:ACE5   8   8   STA $01           ; Even a held button selects phase four.
80:ACE7   8   8   LDY #$04
80:ACE9   8   8   LDA #$F6
80:ACEB   8   8   JSL $80887F       ; Request $F6 with argument four on the skip path.
80:ACEF   8   8   JMP $AF5F         ; Always process actors and display for this visit.
```

### 80:AD12

Step zero.

```asm
; Source    M   X   Instruction       Interpretation
80:AD12   8   8   LDA #$02
80:AD14   8   8   STA $02
80:AD16   8   8   LDA #$08
80:AD18   8   8   STA $37           ; Eight calls per palette toggle.
80:AD1A   8   8   STZ $36           ; First toggle sets bit seven.
80:AD1C   8   8   REP #$20
80:AD1E  16   8   LDA #$0800
80:AD21  16   8   STA $1A           ; Foreground Y plus eight.
80:AD23  16   8   LDA #$F800
80:AD26  16   8   STA $1C           ; Background Y minus eight.
80:AD28  16   8   SEP #$20
80:AD2A   8   8   RTS
```

### 80:AD2B

Step two.

```asm
; Source    M   X   Instruction       Interpretation
80:AD2B   8   8   JSR $AF2C         ; Move the planes toward each other.
80:AD2E   8   8   REP #$20
80:AD30  16   8   LDA #$0100
80:AD33  16   8   CMP $1E90
80:AD36  16   8   BCC $80:AD53      ; Unsigned. Stay here if background Y remains greater than $0100.
80:AD38  16   8   STA $1E50         ; Clamp both integer Y coordinates at equality on move 32.
80:AD3B  16   8   STA $1E90
80:AD3E  16   8   SEP #$20
80:AD40   8   8   LDA #$04
80:AD42   8   8   STA $02
80:AD44   8   8   LDA #$E0
80:AD46   8   8   STA $33           ; Counter $E0 for the first ramp.
80:AD48   8   8   LDA #$37
80:AD4A   8   8   STA $00CA
80:AD4D   8   8   LDA #$2D
80:AD4F   8   8   JSL $8088CD       ; Issue $2D with parameter zero.
80:AD53   8   8   SEP #$20
80:AD55   8   8   RTS
```

### 80:AD56

Step four.

```asm
; Source    M   X   Instruction       Interpretation
80:AD56   8   8   LDA $33
80:AD58   8   8   INC A
80:AD59   8   8   STA $33
80:AD5B   8   8   CMP #$FF          ; Count $E1..$FF inclusive.
80:AD5D   8   8   BNE $80:AD63
80:AD5F   8   8   LDX #$06
80:AD61   8   8   STX $02           ; Choose step six after 31 visits.
80:AD63   8   8   STA $00CB
80:AD66   8   8   STA $00CC
80:AD69   8   8   STA $00CD         ; All three fixed color shadows receive the counter.
80:AD6C   8   8   RTS
```

### 80:AD6D

Step six.

```asm
; Source    M   X   Instruction       Interpretation
80:AD6D   8   8   REP #$30
80:AD6F  16  16   LDA #$0000
80:AD72  16  16   STA $1E4D         ; Place the two X positions at zero and $0200.
80:AD75  16  16   LDA #$0200
80:AD78  16  16   STA $1E8D
80:AD7B  16  16   SEP #$30
80:AD7D   8   8   JSL $80E02E       ; Ask the background worker for a transition.
80:AD81   8   8   LDA #$08
80:AD83   8   8   STA $02           ; Advance before touching the small records.
80:AD85   8   8   JMP $AF80         ; Tail call the armor projection.
```

### 80:E02E

Transition entry.

```asm
; Source    M   X   Instruction       Interpretation
80:E02E   8   8   JSR $E032         ; Short call into the same program bank.
80:E031   8   8   RTL
```

### 80:E032

Background request.

```asm
; Source    M   X   Instruction       Interpretation
80:E032   8   8   PHP
80:E033   8   8   SEP #$30
80:E035   8   8   LDA $1E89
80:E038   8   8   CMP #$06
80:E03A   8   8   BEQ $80:E03F      ; Do not overwrite the resume byte if already in phase six.
80:E03C   8   8   STA $1E8B         ; Save the previous phase.
80:E03F   8   8   LDA #$06
80:E041   8   8   STA $1E89         ; Enter phase six and restart at step zero.
80:E044   8   8   STZ $1E8A
80:E047   8   8   STA $1F27         ; Publish six as the pending byte.
80:E04A   8   8   PLP               ; Restore flags.
```

### 80:E04B

Request exit.

```asm
; Source    M   X   Instruction       Interpretation
80:E04B   8   8   RTS               ; Return to the long-call wrapper.
```

### 80:AD88

Step eight, completion.

```asm
; Source    M   X   Instruction       Interpretation
80:AD88   8   8   LDA $1F27
80:AD8B   8   8   BNE $80:ADA1      ; Any nonzero status keeps scrolling.
80:AD8D   8   8   LDA #$0A
80:AD8F   8   8   STA $02
80:AD91   8   8   LDA #$17
80:AD93   8   8   STA $00C0         ; Change the layer mask.
80:AD96   8   8   LDA #$00
80:AD98   8   8   STA $1E4D
80:AD9B   8   8   LDA #$01
80:AD9D   8   8   STA $1E4E         ; Snap foreground X to $0100 in two byte stores.
80:ADA0   8   8   RTS
```

### 80:ADA1

Step eight, pending.

```asm
; Source    M   X   Instruction       Interpretation
80:ADA1   8   8   REP #$21          ; Clear carry and select word A.
80:ADA3  16   8   LDA $1E4D
80:ADA6  16   8   ADC #$0010
80:ADA9  16   8   STA $1E4D         ; Advance by 16. There is no local bound or timeout.
80:ADAC  16   8   SEP #$20
80:ADAE   8   8   RTS
```

### 80:ADAF

Step $0A.

```asm
; Source    M   X   Instruction       Interpretation
80:ADAF   8   8   LDA $33
80:ADB1   8   8   DEC A
80:ADB2   8   8   STA $33
80:ADB4   8   8   CMP #$E0          ; Reverse the earlier ramp in 31 visits.
80:ADB6   8   8   BNE $80:ADC4
80:ADB8   8   8   LDX #$0C
80:ADBA   8   8   STX $02
80:ADBC   8   8   PHA
80:ADBD   8   8   LDA #$C2
80:ADBF   8   8   JSL $80E9EE       ; On the last visit request text $C2.
80:ADC3   8   8   PLA               ; Restore the fixed color byte.
80:ADC4   8   8   STA $00CB
80:ADC7   8   8   STA $00CC
80:ADCA   8   8   STA $00CD
80:ADCD   8   8   JMP $B056         ; Count a palette tick on every visit including the transition.
```

### 80:ADD0

Step $0C.

```asm
; Source    M   X   Instruction       Interpretation
80:ADD0   8   8   LDA $0060
80:ADD3   8   8   BNE $80:ADE5      ; Even a busy wait counts a palette tick.
80:ADD5   8   8   LDA #$0E
80:ADD7   8   8   STA $02
80:ADD9   8   8   LDA $1F7A
80:ADDC   8   8   CLC
80:ADDD   8   8   ADC #$02
80:ADDF   8   8   ORA #$C0          ; Form $C0 OR (stage + 2).
80:ADE1   8   8   JSL $80E9EE       ; Request the stage-dependent text.
80:ADE5   8   8   JMP $B056
```

### 80:ADE8

Step $0E.

```asm
; Source    M   X   Instruction       Interpretation
80:ADE8   8   8   LDA $0060
80:ADEB   8   8   BNE $80:AE05      ; Wait for the second task.
80:ADED   8   8   LDA #$1C
80:ADEF   8   8   STA $02           ; Jump ahead to step $1C, outside the sequential order of the table.
80:ADF1   8   8   LDA #$04
80:ADF3   8   8   STA $33           ; Start a four-visit delay.
80:ADF5   8   8   LDA #$1F
80:ADF7   8   8   STA $00CB
80:ADFA   8   8   STA $00CC
80:ADFD   8   8   STA $00CD         ; Restore all three components to 31.
80:AE00   8   8   LDA #$37
80:AE02   8   8   STA $00CA
80:AE05   8   8   JMP $B056
```

### 80:AE08

Step $1C.

```asm
; Source    M   X   Instruction       Interpretation
80:AE08   8   8   DEC $33
80:AE0A   8   8   BNE $80:AE35      ; Spend four ticks.
80:AE0C   8   8   LDA #$1E
80:AE0E   8   8   STA $02           ; Advance to step $1E.
80:AE10   8   8   REP #$31
80:AE12  16  16   LDA $1F7A
80:AE15  16  16   AND #$00FF
80:AE18  16  16   ASL A
80:AE19  16  16   ADC #$01AE        ; The mask ensures ASL clears carry. Add $01AE to the doubled stage.
80:AE1C  16  16   TAY
80:AE1D  16  16   JSL $828011       ; Apply this selector before the palette toggle.
80:AE21  16  16   SEP #$30
80:AE23   8   8   LDA #$3C
80:AE25   8   8   STA $33           ; Sixty visits.
80:AE27   8   8   STZ $00CB
80:AE2A   8   8   STZ $00CC
80:AE2D   8   8   STZ $00CD
80:AE30   8   8   LDA #$B5
80:AE32   8   8   STA $00CA         ; Use control $B5 with fixed color zero.
80:AE35   8   8   JMP $B056
```

### 80:AE38

Step $1E.

```asm
; Source    M   X   Instruction       Interpretation
80:AE38   8   8   DEC $33
80:AE3A   8   8   BNE $80:AE44      ; Wait for exact zero.
80:AE3C   8   8   LDA #$10
80:AE3E   8   8   STA $02           ; Return to the earlier table slot $10.
80:AE40   8   8   LDA #$E0
80:AE42   8   8   STA $33           ; Start the shorter ramp at $E0.
80:AE44   8   8   JMP $B056
```

### 80:AE47

Step $10.

```asm
; Source    M   X   Instruction       Interpretation
80:AE47   8   8   LDA $33
80:AE49   8   8   INC A
80:AE4A   8   8   STA $33
80:AE4C   8   8   CMP #$F0          ; Sixteen increments to $F0.
80:AE4E   8   8   BNE $80:AE59
80:AE50   8   8   LDX #$13
80:AE52   8   8   STX $00C0         ; Layer mask $13.
80:AE55   8   8   LDX #$12
80:AE57   8   8   STX $02           ; Enter step $12.
80:AE59   8   8   STA $00CB
80:AE5C   8   8   STA $00CC
80:AE5F   8   8   STA $00CD
80:AE62   8   8   JMP $B056         ; Last palette tick.
```

### 80:AE65

Step $12.

```asm
; Source    M   X   Instruction       Interpretation
80:AE65   8   8   REP #$21
80:AE67  16   8   LDA $1E8D
80:AE6A  16   8   ADC #$FFF0        ; Subtract 16 via ADC with carry clear.
80:AE6D  16   8   STA $1E8D
80:AE70  16   8   CMP #$0100
80:AE73  16   8   BCS $80:AE82      ; Unsigned. Equality keeps waiting. From $0200 this requires 17 visits.
80:AE75  16   8   LDX #$14
80:AE77  16   8   STX $02
80:AE79  16   8   LDA #$0100
80:AE7C  16   8   STA $1E8D         ; Clamp back to $0100.
80:AE7F  16   8   JSR $AFD6         ; Enter the player initializer with M16/X8 and D = $0E68.
80:AE82  16   8   SEP #$20
80:AE84   8   8   RTS
```

### 80:AE85

Step $14.

```asm
; Source    M   X   Instruction       Interpretation
80:AE85   8   8   REP #$20
80:AE87  16   8   JSL $81812E       ; Update the player first, with word A.
80:AE8B  16   8   LDA #$0180
80:AE8E  16   8   CMP $0BB0
80:AE91  16   8   BCS $80:AEA9      ; Advance only if player Y is strictly greater than $0180.
80:AE93  16   8   STA $0BB0         ; Clamp integer Y.
80:AE96  16   8   SEP #$20
80:AE98   8   8   LDA #$04
80:AE9A   8   8   STA $0BD3
80:AE9D   8   8   LDA #$16
80:AE9F   8   8   STA $02
80:AEA1   8   8   LDA #$14
80:AEA3   8   8   STA $33           ; First pulse after 20 visits, even for stage four.
80:AEA5   8   8   LDA #$F0
80:AEA7   8   8   STA $34           ; Start a 240-visit demonstration.
80:AEA9   8   8   SEP #$20
80:AEAB   8   8   RTS
```

### 80:AEAC

Step $16, expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:AEAC   8   8   DEC $34
80:AEAE   8   8   BNE $80:AEC5      ; Decrement before deciding whether to call the player.
80:AEB0   8   8   LDA #$18
80:AEB2   8   8   STA $02
80:AEB4   8   8   LDA #$34
80:AEB6   8   8   STA $0BAA         ; Force player action $34 and substep zero.
80:AEB9   8   8   STZ $0BAB
80:AEBC   8   8   LDY #$02
80:AEBE   8   8   LDA #$F6
80:AEC0   8   8   JSL $80887F       ; Issue $F6 with argument two. No player call on the final visit.
80:AEC4   8   8   RTS
```

### 80:AEC5

Step $16, scripted control.

```asm
; Source    M   X   Instruction       Interpretation
80:AEC5   8   8   STZ $0BE3         ; Clear this input byte on each of the first 239 visits.
80:AEC8   8   8   DEC $33
80:AECA   8   8   BNE $80:AEE4      ; Count down independently.
80:AECC   8   8   LDA $34
80:AECE   8   8   CMP #$78
80:AED0   8   8   BCC $80:AEE4      ; Below 120 remaining, suppress both the pulse and reload. The byte wraps on the following decrement.
80:AED2   8   8   LDA #$14
80:AED4   8   8   LDX $1F7A
80:AED7   8   8   CPX #$04
80:AED9   8   8   BNE $80:AEDD
80:AEDB   8   8   LDA #$02          ; Stage four reloads two instead of 20.
80:AEDD   8   8   STA $33
80:AEDF   8   8   LDA #$40
80:AEE1   8   8   STA $0BE3         ; Input $40 at remaining counts 220 through 120 inclusive, stride two or 20.
80:AEE4   8   8   JSL $81812E       ; One player call per nonfinal visit with M8/X8.
80:AEE8   8   8   RTS
```

### 80:AEE9

Step $18.

```asm
; Source    M   X   Instruction       Interpretation
80:AEE9   8   8   JSL $81812E       ; Run the player before testing integer Y.
80:AEED   8   8   REP #$20
80:AEEF  16   8   LDA $0BB0
80:AEF2  16   8   CMP #$0100
80:AEF5  16   8   SEP #$20
80:AEF7   8   8   BCS $80:AF0F      ; SEP preserves carry. Require player Y strictly below $0100.
80:AEF9   8   8   LDA #$1A
80:AEFB   8   8   STA $02
80:AEFD   8   8   LDA #$20
80:AEFF   8   8   STA $34           ; Start 32 departure ticks.
80:AF01   8   8   REP #$20
80:AF03  16   8   LDA #$0800
80:AF06  16   8   STA $1A
80:AF08  16   8   LDA #$F800
80:AF0B  16   8   STA $1C           ; Same signed velocities as step two.
80:AF0D  16   8   SEP #$20
80:AF0F   8   8   RTS
```

### 80:AF10

Step $1A.

```asm
; Source    M   X   Instruction       Interpretation
80:AF10   8   8   DEC $34
80:AF12   8   8   BNE $80:AF18      ; Spend one tick.
80:AF14   8   8   LDA #$04
80:AF16   8   8   STA $01           ; On zero choose the final outer phase.
80:AF18   8   8   JMP $AF2C         ; Move even on the transition visit.
```

### 80:AF1B

Outer phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:AF1B   8   8   INC $35           ; Increment completion from zero to one.
80:AF1D   8   8   PHD
80:AF1E   8   8   PEA $0000
80:AF21   8   8   PLD
80:AF22   8   8   JSR $8995         ; Fade with D zero.
80:AF25   8   8   LDX #$30
80:AF27   8   8   JSR $8147         ; Cancel scheduler slot $30. Clear both bytes at $0060 as documented in x1-shared-808147.
80:AF2A   8   8   PLD               ; Restore D = $0E68 before the outer test.
80:AF2B   8   8   RTS
```

### 80:AF2C

Shared 16.8 motion. High-byte extensions are fixed for the two signs used here.

```asm
; Source    M   X   Instruction       Interpretation
80:AF2C   8   8   REP #$21
80:AF2E  16   8   LDA $1E4F
80:AF31  16   8   ADC $1A           ; Add the 8.8 step to fraction and low pixel byte.
80:AF33  16   8   STA $1E4F
80:AF36  16   8   SEP #$20
80:AF38   8   8   LDA $1E51
80:AF3B   8   8   ADC #$00          ; Propagate carry into the high pixel byte with zero extension.
80:AF3D   8   8   STA $1E51
80:AF40   8   8   REP #$21
80:AF42  16   8   LDA $1E8F
80:AF45  16   8   ADC $1C           ; Repeat for the opposing plane with a fresh carry.
80:AF47  16   8   STA $1E8F
80:AF4A  16   8   SEP #$20
80:AF4C   8   8   LDA $1E91
80:AF4F   8   8   ADC #$FF          ; Here the high extension is $FF.
80:AF51   8   8   STA $1E91
80:AF54   8   8   RTS
```

### 80:AF55

Yield wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:AF55   8   8   PHD
80:AF56   8   8   PEA $0000
80:AF59   8   8   PLD
80:AF5A   8   8   JSR $8100         ; Call the scheduler with D zero.
80:AF5D   8   8   PLD               ; Restore controller D.
80:AF5E   8   8   RTS
```

### 80:AF5F

Common update tail.

```asm
; Source    M   X   Instruction       Interpretation
80:AF5F   8   8   PHP
80:AF60   8   8   PHD
80:AF61   8   8   JSR $D3F3         ; Weapon records, then small records.
80:AF64   8   8   JSR $D35B
80:AF67   8   8   JSR $DDF1         ; Foreground, then background.
80:AF6A   8   8   JSR $DEF1
80:AF6D   8   8   JSR $D2D3         ; Remaining actor passes.
80:AF70   8   8   JSR $D450
80:AF73   8   8   PEA $0000
80:AF76   8   8   PLD
80:AF77   8   8   JSR $D585         ; Compose display data with D zero.
80:AF7A   8   8   PLD
80:AF7B   8   8   PLP               ; Restore saved flags.
```

### 80:AF7C

Return to the outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:AF7C   8   8   STZ $1F0D         ; Clear $1F0D. Caller uses +$35, ignoring the restored flags.
80:AF7F   8   8   RTS
```

### 80:AF80

Fixed small-record projection. The ordinary vacancy allocator is bypassed.

```asm
; Source    M   X   Instruction       Interpretation
80:AF80   8   8   REP #$10
80:AF82   8  16   LDA $1F99
80:AF85   8  16   AND #$0F
80:AF87   8  16   STA $0000         ; Keep four equipment bits in absolute scratch.
80:AF8A   8  16   LDY #$0003
80:AF8D   8  16   LDX #$1928        ; First record at $1928.
80:AF90   8  16   LSR $0000         ; Process bits zero through three in ascending order.
80:AF93   8  16   BCC $80:AFC6
80:AF95   8  16   INC $0000,X       ; Increment the low status byte without checking occupancy.
80:AF98   8  16   LDA #$10
80:AF9A   8  16   STA $000A,X
80:AF9D   8  16   LDA #$06
80:AF9F   8  16   STA $0002,X       ; Set +$02 to six.
80:AFA2   8  16   TYA
80:AFA3   8  16   CLC
80:AFA4   8  16   ADC #$21
80:AFA6   8  16   STA $000B,X       ; Variant $24 minus the bit index.
80:AFA9   8  16   LDA #$20
80:AFAB   8  16   STA $0011,X
80:AFAE   8  16   REP #$20
80:AFB0  16  16   LDA #$0148
80:AFB3  16  16   STA $0005,X       ; X = $0148 for every record.
80:AFB6  16  16   LDA #$016E
80:AFB9  16  16   CPY #$0000
80:AFBC  16  16   BNE $80:AFC1
80:AFBE  16  16   LDA #$019E        ; Only bit three gets Y = $019E. The others use $016E.
80:AFC1  16  16   STA $0008,X
80:AFC4  16  16   SEP #$20
80:AFC6   8  16   REP #$20
80:AFC8  16  16   TXA
80:AFC9  16  16   CLC
80:AFCA  16  16   ADC #$0020        ; Advance by $20 even for a missing bit.
80:AFCD  16  16   TAX
80:AFCE  16  16   SEP #$20
80:AFD0   8  16   DEY
80:AFD1   8  16   BPL $80:AF90      ; Signed Y16 loop ends at $FFFF.
80:AFD3   8  16   SEP #$10
80:AFD5   8   8   RTS
```

### 80:AFD6

Player initialization in controller context. M16/X8 on entry and return.

```asm
; Source    M   X   Instruction       Interpretation
80:AFD6  16   8   SEP #$20
80:AFD8   8   8   LDA $1F7A
80:AFDB   8   8   STA $33           ; Save the real stage over the expired ramp byte.
80:AFDD   8   8   STZ $1F7A         ; Force stage zero for one player update.
80:AFE0   8   8   STZ $0BA9         ; Reset the player phase.
80:AFE3   8   8   LDA #$10
80:AFE5   8   8   TSB $0C26         ; Merge mask $10.
80:AFE8   8   8   JSL $81812E       ; Invoke with M8/X8.
80:AFEC   8   8   LDA #$40
80:AFEE   8   8   STA $0C11
80:AFF1   8   8   ORA #$32
80:AFF3   8   8   STA $0BB9
80:AFF6   8   8   STZ $0BD7
80:AFF9   8   8   LDA #$01
80:AFFB   8   8   STA $0C0C
80:AFFE   8   8   LDA #$10
80:B000   8   8   STA $0BCF         ; Set player HP to 16.
80:B003   8   8   LDA $33
80:B005   8   8   ASL A
80:B006   8   8   STA $0BDB         ; Equipped byte is twice the saved stage.
80:B009   8   8   TAX
80:B00A   8   8   LDA #$FF
80:B00C   8   8   STA $1F86,X       ; Overwrite only the high byte with $FF. Both flags and six integer energy bits become one. The fractional byte survives.
80:B00F   8   8   LDA $33
80:B011   8   8   STA $1F7A         ; Restore stage before the subsequent resource calls.
80:B014   8   8   LDA $0BDB
80:B017   8   8   CLC
80:B018   8   8   ADC #$3E
80:B01A   8   8   TAY
80:B01B   8   8   JSL $808A7B       ; Select $3E plus the equipped byte.
80:B01F   8   8   LDA $0BDB
80:B022   8   8   LSR A
80:B023   8   8   TAX
80:B024   8   8   LDA $BAB8,X       ; Read the per-weapon parameter with the undoubled index.
80:B027   8   8   STA $0C0F         ; Publish the shot limit.
80:B02A   8   8   LDX #$30
80:B02C   8   8   LDA $0BDB
80:B02F   8   8   CLC
80:B030   8   8   ADC #$40
80:B032   8   8   TAY
80:B033   8   8   JSL $828000       ; X = $30, Y = $40 plus the equipped byte.
80:B037   8   8   REP #$31
80:B039  16  16   LDA $0BDB
80:B03C  16  16   AND #$00FF
80:B03F  16  16   ADC #$0100
80:B042  16  16   TAY
80:B043  16  16   JSL $828011       ; Word selector $0100 plus the equipped byte.
80:B047  16  16   SEP #$10
80:B049  16   8   LDA #$0140
80:B04C  16   8   STA $0BAD         ; Player X = $0140.
80:B04F  16   8   LDA #$0100
80:B052  16   8   STA $0BB0         ; Player Y = $0100.
80:B055  16   8   RTS
```

### 80:B056

Shared palette tick from steps $0A,$0C,$0E,$1C,$1E,$10.

```asm
; Source    M   X   Instruction       Interpretation
80:B056   8   8   DEC $37
80:B058   8   8   BNE $80:B086      ; Only expiry acts.
80:B05A   8   8   LDA #$08
80:B05C   8   8   STA $37           ; Reload eight.
80:B05E   8   8   LDA $36
80:B060   8   8   EOR #$80
80:B062   8   8   STA $36
80:B064   8   8   BPL $80:B07B      ; Toggle bit seven and use the resulting N.
80:B066   8   8   REP #$31
80:B068  16  16   LDA $1F7A
80:B06B  16  16   AND #$00FF
80:B06E  16  16   ASL A
80:B06F  16  16   ADC #$01C0
80:B072  16  16   TAY
80:B073  16  16   JSL $828011       ; Negative selects $01C0 plus twice the stage, M16/X16.
80:B077  16  16   SEP #$30
80:B079   8   8   BRA $80:B086      ; Rejoin the common return.
```

### 80:B07B

Positive half of the toggle.

```asm
; Source    M   X   Instruction       Interpretation
80:B07B   8   8   REP #$10
80:B07D   8  16   LDY #$01C0
80:B080   8  16   JSL $828011       ; Use selector $01C0 with M8/X16.
80:B084   8  16   SEP #$10
80:B086   8   8   RTS               ; RTS with both registers narrow.
```

## Sources

- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-shared-809f0f.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-service-80b58d.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-event-0d.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-shared-80c8db.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-04.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-07.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0b.md`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. Hold a controller byte through setup and verify exactly one local step and update tail before the skip fade. With input clear, keep background X at $0100 for the sixteenth leftward move. Only the next move initializes the player. Count $40 pulses at 220..120 remaining, including both endpoints.
- PlayerX1Victory hands its fade to OnPlayerTeleported. CampaignGameManager.OnBossDefeated records progression. TrySelectWeaponCore checks availability and GetWeaponEnergy clamps the reported value. The scene writes its own even offset and a packed high byte of $FF before sending scripted input. Test this as a temporary scene state separately from the normal $DC00 refill in x1-shared-809f0f.
- The CPU probes substitute player updates, selected staging calls and task completion. They verify pulses delivered to the player boundary. Confirm live shot counts, any persistence of the temporary balance, task latencies, skip input filtering and X2/X3 scene differences with independent traces.
