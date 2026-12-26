# X2 — Stage Select prepares eight lists and initializes three Hunter records

Entry `$00:BC9C` at file offset `$003C9C` in the unheadered image. The $00:96F2 tail enters $BC69 and installs D=$1E58. Offset zero at +$01 selects this initialization with M8/X8, DBR=$06 and binary mode. The bulk reset clears the working region, including this direct page. With D temporarily zero the routine submits eight lists separated by eight yields. Three palette calls follow with word indexes, then Cx4 vector two and a direct $7F4C request. The menu installs BGMODE shadow nine and BG1SC $52 before the existing completion and Hunter checks. Three type $3D requests with parameters $80 through $82 precede phase two.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D | +$01 | 3 | Outer phase and two nested control bytes. | `00:BC6E`, `00:BD5B`, `00:BD5D`, `00:BD5F` |
| Menu D | +$29 | 1 | Cursor byte offset, initially from $1FD5 or forced to 63. | `00:BD20`, `00:BD23`, `00:BD35` |
| Menu D | +$2C | 1 | Number of qualifying weapon flags. | `00:BD25`, `00:BD29` |
| Low WRAM | $1F57 | 2 | Two marker controls reset before Hunter assignment. | `00:BD45`, `00:BD48`, `00:BD4B` |
| Low WRAM | $00CF | 1 | BGMODE shadow for the menu. | `00:BD18` |
| PPU | $2107 | 1 | BG1 screen register. | `00:BD1D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BC8E` | `9C BC` | `00` | `00:BC9C` | `00:BC70` | Initialize the screen. |
| `00:BC90` | `62 BD` | `00` | `00:BD62` | `00:BC70` | Append conditional transfers. |
| `00:BC92` | `DE BD` | `00` | `00:BDDE` | `00:BC70` | Run the brightness ramp. |
| `00:BC9D` | `55 DA` | `00` | `00:DA55` | `00:BC9C` | Clear the working region through $1F75 while retaining the high inventory and cursor bytes. |
| `00:BCA7` | `B6 AF` | `00` | `00:AFB6` | `00:BCA6` | Submit display list $2E. |
| `00:BCAA` | `5F 81` | `00` | `00:815F` | `00:BCA9` | Suspend after list 1. |
| `00:BCAF` | `B6 AF` | `00` | `00:AFB6` | `00:BCAE` | Submit display list $72. |
| `00:BCB2` | `5F 81` | `00` | `00:815F` | `00:BCB1` | Suspend after list 2. |
| `00:BCB7` | `B6 AF` | `00` | `00:AFB6` | `00:BCB6` | Submit display list $40. |
| `00:BCBA` | `5F 81` | `00` | `00:815F` | `00:BCB9` | Suspend after list 3. |
| `00:BCBF` | `B6 AF` | `00` | `00:AFB6` | `00:BCBE` | Submit display list $20. |
| `00:BCC2` | `5F 81` | `00` | `00:815F` | `00:BCC1` | Suspend after list 4. |
| `00:BCC7` | `B6 AF` | `00` | `00:AFB6` | `00:BCC6` | Submit display list $44. |
| `00:BCCA` | `5F 81` | `00` | `00:815F` | `00:BCC9` | Suspend after list 5. |
| `00:BCCF` | `B6 AF` | `00` | `00:AFB6` | `00:BCCE` | Submit display list $42. |
| `00:BCD2` | `5F 81` | `00` | `00:815F` | `00:BCD1` | Suspend after list 6. |
| `00:BCD7` | `B6 AF` | `00` | `00:AFB6` | `00:BCD6` | Submit display list $7A. |
| `00:BCDA` | `5F 81` | `00` | `00:815F` | `00:BCD9` | Suspend after list 7. |
| `00:BCDF` | `B6 AF` | `00` | `00:AFB6` | `00:BCDE` | Submit display list $80. |
| `00:BCE2` | `5F 81` | `00` | `00:815F` | `00:BCE1` | Suspend after list 8. |
| `00:BCEB` | `11 80 01` | encoded | `01:8011` | `00:BCEA` | Program $18 with no added bias. |
| `00:BCF5` | `00 80 01` | encoded | `01:8000` | `00:BCF4` | Bias $40, program $F6. |
| `00:BCFF` | `00 80 01` | encoded | `01:8000` | `00:BCFE` | Bias $70, program $150. |
| `00:BD0E` | `86 26 7E` | encoded | `7E:2686` | `00:BD0D` | Select the relocated Cx4 vector with A=2 and X=0. |
| `00:BD26` | `A2 AB 2A` | encoded | `2A:ABA2` | `00:BD25` | Count bit six of eight alternating bytes and set Z when all eight are present. |
| `00:BD2E` | `57 84 00` | encoded | `00:8457` | `00:BD2D` | Issue command $1D. |
| `00:BD3A` | `57 84 00` | encoded | `00:8457` | `00:BD39` | Issue command $23. |
| `00:BD4C` | `B7 AB 2A` | encoded | `2A:ABB7` | `00:BD4B` | Run the reviewed Hunter assignment logic. |
| `00:BD52` | `CB BE` | `00` | `00:BECB` | `00:BD51` | Try to reserve a type $3D effect with the current high-bit parameter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BC69

Existing entry retained for the first three phase words.

```asm
; Source    M   X   Instruction       Interpretation
00:BC69   8   8   PHD               ; Preserve D around the selected handler.
00:BC6A   8   8   PEA $1E58
00:BC6D   8   8   PLD               ; Install menu D=$1E58.
00:BC6E   8   8   LDX $01
00:BC70   8   8   JSR ($BC8E,X)     ; Use +$01 as a byte index into the phase table.
```

### 00:BC9C

Reset and ordered display requests.

```asm
; Source    M   X   Instruction       Interpretation
00:BC9C   8   8   JSR $DA55         ; Clear the working region through $1F75 while retaining the high inventory and cursor bytes.
00:BC9F   8   8   PHD
00:BCA0   8   8   PEA $0000
00:BCA3   8   8   PLD               ; Use D=0 for all list calls and waits.
00:BCA4   8   8   LDY #$2E
00:BCA6   8   8   JSR $AFB6         ; Submit display list $2E.
00:BCA9   8   8   JSR $815F         ; Suspend after list 1.
00:BCAC   8   8   LDY #$72
00:BCAE   8   8   JSR $AFB6         ; Submit display list $72.
00:BCB1   8   8   JSR $815F         ; Suspend after list 2.
00:BCB4   8   8   LDY #$40
00:BCB6   8   8   JSR $AFB6         ; Submit display list $40.
00:BCB9   8   8   JSR $815F         ; Suspend after list 3.
00:BCBC   8   8   LDY #$20
00:BCBE   8   8   JSR $AFB6         ; Submit display list $20.
00:BCC1   8   8   JSR $815F         ; Suspend after list 4.
00:BCC4   8   8   LDY #$44
00:BCC6   8   8   JSR $AFB6         ; Submit display list $44.
00:BCC9   8   8   JSR $815F         ; Suspend after list 5.
00:BCCC   8   8   LDY #$42
00:BCCE   8   8   JSR $AFB6         ; Submit display list $42.
00:BCD1   8   8   JSR $815F         ; Suspend after list 6.
00:BCD4   8   8   LDY #$7A
00:BCD6   8   8   JSR $AFB6         ; Submit display list $7A.
00:BCD9   8   8   JSR $815F         ; Suspend after list 7.
00:BCDC   8   8   LDY #$80
00:BCDE   8   8   JSR $AFB6         ; Submit display list $80.
00:BCE1   8   8   JSR $815F         ; Suspend after list 8.
```

### 00:BCE4

Palette and display preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:BCE4   8   8   PLD               ; Restore the menu page.
00:BCE5   8   8   REP #$10          ; Use word indexes for three palette calls.
00:BCE7   8  16   LDY #$0018
00:BCEA   8  16   JSL $018011       ; Program $18 with no added bias.
00:BCEE   8  16   LDX #$0040
00:BCF1   8  16   LDY #$00F6
00:BCF4   8  16   JSL $018000       ; Bias $40, program $F6.
00:BCF8   8  16   LDX #$0070
00:BCFB   8  16   LDY #$0150
00:BCFE   8  16   JSL $018000       ; Bias $70, program $150.
00:BD02   8  16   SEP #$10          ; Narrow indexes before the device call.
00:BD04   8   8   LDA #$04
00:BD06   8   8   STA $1F23
00:BD09   8   8   LDA #$02
00:BD0B   8   8   LDX #$00
00:BD0D   8   8   JSL $7E2686       ; Select the relocated Cx4 vector with A=2 and X=0.
00:BD11   8   8   LDA #$01
00:BD13   8   8   STA $7F4C         ; Write one to the command port in the DBR mirror.
00:BD16   8   8   LDA #$09
00:BD18   8   8   STA $00CF         ; Set BGMODE shadow nine.
00:BD1B   8   8   LDA #$52
00:BD1D   8   8   STA $2107         ; Request BG1SC=$52 directly.
```

### 00:BD20

Reuse the flag count, whose result is also read by phase two.

```asm
; Source    M   X   Instruction       Interpretation
00:BD20   8   8   LDA $1FD5
00:BD23   8   8   STA $29           ; Use the retained cursor for the incomplete route.
00:BD25   8   8   JSL $2AABA2       ; Count bit six of eight alternating bytes and set Z when all eight are present.
00:BD29   8   8   BEQ $00:BD33      ; All eight use a different cursor and command.
00:BD2B   8   8   LDA #$1D
00:BD2D   8   8   JSL $008457       ; Issue command $1D.
00:BD31   8   8   BRA $00:BD3D
```

### 00:BD33

Finish initialization through the existing Hunter constructors.

```asm
; Source    M   X   Instruction       Interpretation
00:BD33   8   8   LDA #$3F
00:BD35   8   8   STA $29           ; Overwrite the cursor with 63.
00:BD37   8   8   LDA #$23
00:BD39   8   8   JSL $008457       ; Issue command $23.
00:BD3D   8   8   LDA #$FF
00:BD3F   8   8   STA $2A
00:BD41   8   8   STZ $2E
00:BD43   8   8   STZ $2B
00:BD45   8   8   STZ $1F57         ; Clear both marker controls.
00:BD48   8   8   STZ $1F58
00:BD4B   8   8   JSL $2AABB7       ; Run the reviewed Hunter assignment logic.
00:BD4F   8   8   LDA #$80
00:BD51   8   8   JSR $BECB         ; Try to reserve a type $3D effect with the current high-bit parameter.
00:BD54   8   8   INC A
00:BD55   8   8   CMP #$83
00:BD57   8   8   BNE $00:BD51      ; On the observed success path, stop after $82.
00:BD59   8   8   LDA #$02
00:BD5B   8   8   STA $01           ; Advance to phase two and clear both nested offsets.
00:BD5D   8   8   STZ $02
00:BD5F   8   8   STZ $03
00:BD61   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-hunter-rotation.md`
- `docs/parity/native-code/x2/x2-pool-f653-25.md`
- `docs/parity/native-code/x2/x2-pool-f653-3d.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `tools/parity/test_x2_bank00_select.py`

## Open questions

- The regression starts with stored cursor 18. Without the eight qualifying weapons the initial offset remains 18 and the command is $1D. With all eight flags set the offset becomes 63 and the command is $23. Check the order of all eight list selectors, the real palette services, the relocated vector and the direct display request. The two fixtures use empty slots and clear device busy status.
- CampaignGameManager can route a player to an authored StageSelectionLevelId after a native pause exit. Loading that level does not establish the eight intervening yields or the display initialization state. Trace the actual task schedule, external list completion and visible result. List operations, scheduling and the command interface are intercepted here.
