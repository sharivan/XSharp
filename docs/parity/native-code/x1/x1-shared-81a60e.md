# X1 — Ally weapon $1C, charge geometry, impact and owner acknowledgment

X1 USA v1.0, $81:A60E at headerless file offset $00A60E. The Intro rescue weapon advances its descriptor during a ten-update stationary interval, then travels five pixels per update. The accepted hit on actor $32 schedules primary state eight. That path moves to the contact point, clears the enemy projectile pool and signals the linked ally on its next visit. The second request instead exits at the visibility boundary. This extends the startup in x1-actor-scrap-robo.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $0E at $AF:AB2D | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:AB41. Initial duration 2, marker $00 and image $00. | `81:A630`, `81:A65F`, `81:A6CE`, `81:A68E` |
| Group $0E at $AF:AB2D | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:AB52. Initial duration 2, marker $00 and image $04. | `81:A630`, `81:A65F`, `81:A6CE`, `81:A68E` |
| Group $0E at $AF:AB2D | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:AB60. Initial duration 2, marker $00 and image $00. | `81:A630`, `81:A65F`, `81:A6CE`, `81:A68E` |
| Group $0E at $AF:AB2D | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:AB6E. Initial duration 2, marker $00 and image $07. | `81:A630`, `81:A65F`, `81:A6CE`, `81:A68E` |
| D = player weapon $1228 in the probe | +$01 | 1 | Primary phase. | `81:A5AC`, `81:A60C`, `81:A61D`, `81:A699` |
| D = player weapon $1228 in the probe | +$02 | 1 | Action offset. | `81:A60E`, `81:A621`, `81:A63A`, `81:A66C`, `81:A6A5`, `81:A6C6`, `81:A6E7`, `81:A6F0` |
| D = player weapon $1228 in the probe | +$03 | 1 | One-time initialization. | `81:A628`, `81:A62C`, `81:A63C`, `81:A64E`, `81:A652` |
| D = player weapon $1228 in the probe | +$05 | 2 | Integer X. | `81:A67E`, `81:A6B6` |
| D = player weapon $1228 in the probe | +$08 | 2 | Integer Y. | `81:A682`, `81:A6BA` |
| D = player weapon $1228 in the probe | +$0C | 2 | Owner slot. | `81:A6D5` |
| D = player weapon $1228 in the probe | +$0E | 1 | Visibility result. | `81:A617` |
| D = player weapon $1228 in the probe | +$0F | 1 | Marker and shape offset. | `81:A634`, `81:A642`, `81:A693`, `81:A6EA` |
| D = player weapon $1228 in the probe | +$20 | 2 | Geometry in DBR $86. | `81:A649`, `81:A659` |
| D = player weapon $1228 in the probe | +$30 | 1 | Contact latch. | `81:A68A`, `81:A6C2` |
| D = player weapon $1228 in the probe | +$33 | 2 | Contact X. | `81:A67C`, `81:A6B4` |
| D = player weapon $1228 in the probe | +$35 | 2 | Contact Y. | `81:A680`, `81:A6B8` |
| X16 = ally address | +$3B | 1 | Rescue signal byte. | `81:A6D7`, `81:A6DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6DD` | `6D F7` | `80` | `80:F76D` | `80:D44D` | Weapon $1C. |
| `81:A5B6` | `C0 A5` | `81` | `81:A5C0` | `81:A5AE` | Offset $00. Initialize. |
| `81:A5B8` | `0E A6` | `81` | `81:A60E` | `81:A5AE` | Offset $02. Active. |
| `81:A5BA` | `6C A6` | `81` | `81:A66C` | `81:A5AE` | Offset $04. Alternate contact. |
| `81:A5BC` | `0A A6` | `81` | `81:A60A` | `81:A5AE` | Offset $06. Restore active. |
| `81:A5BE` | `A5 A6` | `81` | `81:A6A5` | `81:A5AE` | Offset $08. Impact or retirement. |
| `81:A624` | `28 A6` | `81` | `81:A628` | `81:A610` | Offset $00. Stationary. |
| `81:A626` | `4E A6` | `81` | `81:A64E` | `81:A610` | Offset $02. Move. |
| `81:A657` | `46 C0` | `86` | `86:C046` | `81:A656` | Flight descriptor in DBR $86. |
| `81:A676` | `7A A6` | `81` | `81:A67A` | `81:A66E` | Offset $00. Install pose three. |
| `81:A678` | `93 A6` | `81` | `81:A693` | `81:A66E` | Offset $02. Watch pose three. |
| `81:A6AA` | `B2 A6` | `81` | `81:A6B2` | `81:A6A7` | Offset $00. Apply contact. |
| `81:A6AC` | `D3 A6` | `81` | `81:A6D3` | `81:A6A7` | Offset $02. Notify ally. |
| `81:A6AE` | `EA A6` | `81` | `81:A6EA` | `81:A6A7` | Offset $04. Finish pose. |
| `81:A6B0` | `FB A6` | `81` | `81:A6FB` | `81:A6A7` | Offset $06. Free slot. |
| `80:F76E` | `AC A5 81` | encoded | `81:A5AC` | `80:F76D` | Call the rescue weapon controller. |
| `81:A5B2` | `CA 8F 84` | encoded | `84:8FCA` | `81:A5B1` | Handle the pending image request. |
| `81:A614` | `B4 80 82` | encoded | `82:80B4` | `81:A613` | Update visibility. |
| `81:A631` | `07 8F 84` | encoded | `84:8F07` | `81:A630` | Select group $0E pose zero. |
| `81:A63F` | `EA 8E 84` | encoded | `84:8EEA` | `81:A63E` | Advance even if action changed. |
| `81:A660` | `07 8F 84` | encoded | `84:8F07` | `81:A65F` | Select group $0E pose one. |
| `81:A664` | `0A 82 82` | encoded | `82:820A` | `81:A663` | Integrate the signed X rate set during startup and the zero upward rate. |
| `81:A668` | `EA 8E 84` | encoded | `84:8EEA` | `81:A667` | Advance flight pose. |
| `81:A672` | `B4 80 82` | encoded | `82:80B4` | `81:A671` | Update visibility. |
| `81:A68F` | `07 8F 84` | encoded | `84:8F07` | `81:A68E` | Select pose three. No enemy projectile purge here. |
| `81:A6A1` | `EA 8E 84` | encoded | `84:8EEA` | `81:A6A0` | Advance once. |
| `81:A6BF` | `8B A2 84` | encoded | `84:A28B` | `81:A6BE` | Clear words +$00, +$02 and +$0E of all eight enemy projectile records. |
| `81:A6C9` | `B4 80 82` | encoded | `82:80B4` | `81:A6C8` | Update visibility. |
| `81:A6CF` | `07 8F 84` | encoded | `84:8F07` | `81:A6CE` | Start group $0E pose two. |
| `81:A6E2` | `B4 80 82` | encoded | `82:80B4` | `81:A6E1` | Update visibility. |
| `81:A6F3` | `B4 80 82` | encoded | `82:80B4` | `81:A6F2` | Update visibility. |
| `81:A6F7` | `EA 8E 84` | encoded | `84:8EEA` | `81:A6F6` | Advance even when retiring on the next visit. |
| `81:A6FC` | `A3 83 82` | encoded | `82:83A3` | `81:A6FB` | Clear this weapon's words +$00, +$02, +$0E and +$2C. Both position words survive. |
| `AF:A02A` | `2D AB AF` | encoded | `AF:AB2D` | `81:A630` | Group $0E. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D449

$80:D439 saves position and clears the pending image bit. D selects one of eight player weapon slots. M8/X8 with DBR $86, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:D449   8   8   LDA $0A           ; Weapon ID, with a separate directory from regular actor $1C.
80:D44B   8   8   ASL A             ; Double the ID.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Read program-bank pointer.
```

### 80:F76D

Weapon bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F76D   8   8   JSL $81A5AC       ; Call the rescue weapon controller.
80:F771   8   8   RTS
```

### 81:A5AC

Top-level table in x1-actor-scrap-robo. The scheduler visits weapons before regular actors.

```asm
; Source    M   X   Instruction       Interpretation
81:A5AC   8   8   LDX $01           ; Primary state, already even.
81:A5AE   8   8   JSR ($A5B6,X)     ; Subroutines return to common presentation work.
81:A5B1   8   8   JSL $848FCA       ; Handle the pending image request.
81:A5B5   8   8   RTL
```

### 81:A60A

Primary six rejoins two. Visibility is checked after every active movement.

```asm
; Source    M   X   Instruction       Interpretation
81:A60A   8   8   LDA #$02
81:A60C   8   8   STA $01           ; Restore primary two.
81:A60E   8   8   LDX $02           ; Even action offset.
81:A610   8   8   JSR ($A624,X)     ; Stationary or flight.
81:A613   8   8   JSL $8280B4       ; Update visibility.
81:A617   8   8   LDA $0E
81:A619   8   8   BNE $81:A623      ; Any nonzero +$0E preserves the active state.
81:A61B   8   8   LDA #$08
81:A61D   8   8   STA $01           ; Outside selects primary eight.
81:A61F   8   8   LDA #$06
81:A621   8   8   STA $02           ; Skip all impact work by entering action six.
81:A623   8   8   RTS
```

### 81:A628

Stationary charge. Pose flags are read twice around one advancement.

```asm
; Source    M   X   Instruction       Interpretation
81:A628   8   8   LDX $03
81:A62A   8   8   BNE $81:A634      ; Only the first active call restarts pose zero.
81:A62C   8   8   INC $03
81:A62E   8   8   LDA #$00
81:A630   8   8   JSL $848F07       ; Select group $0E pose zero.
81:A634   8   8   LDA $0F           ; Read marker before ticking.
81:A636   8   8   BPL $81:A63E      ; N clear postpones flight.
81:A638   8   8   LDA #$02
81:A63A   8   8   STA $02           ; Set action two, still stationary for this visit.
81:A63C   8   8   STZ $03           ; Clear first-call latch.
81:A63E   8   8   JSL $848EEA       ; Advance even if action changed.
81:A642   8   8   LDA $0F
81:A644   8   8   AND #$7F          ; Read the new low seven marker bits.
81:A646   8   8   CLC
81:A647   8   8   ADC #$3A          ; Add to low descriptor address byte.
81:A649   8   8   STA $20           ; Keep high byte $C0 from startup.
81:A64B   8   8   SEP #$20
81:A64D   8   8   RTS
```

### 81:A64E

Horizontal flight.

```asm
; Source    M   X   Instruction       Interpretation
81:A64E   8   8   LDX $03
81:A650   8   8   BNE $81:A663      ; Nonzero skips setup.
81:A652   8   8   INC $03
81:A654   8   8   REP #$20
81:A656  16   8   LDA #$C046
81:A659  16   8   STA $20           ; Install the largest descriptor before motion.
81:A65B  16   8   SEP #$20
81:A65D   8   8   LDA #$01
81:A65F   8   8   JSL $848F07       ; Select group $0E pose one.
81:A663   8   8   JSL $82820A       ; Integrate the signed X rate set during startup and the zero upward rate.
81:A667   8   8   JSL $848EEA       ; Advance flight pose.
81:A66B   8   8   RTS
```

### 81:A66C

Alternative primary four. Covered with a forced contact state.

```asm
; Source    M   X   Instruction       Interpretation
81:A66C   8   8   LDX $02
81:A66E   8   8   JSR ($A676,X)     ; Separate pair of contact handlers.
81:A671   8   8   JSL $8280B4       ; Update visibility.
81:A675   8   8   RTS
```

### 81:A67A

Contact type four.

```asm
; Source    M   X   Instruction       Interpretation
81:A67A   8   8   REP #$31
81:A67C  16  16   LDA $33
81:A67E  16  16   STA $05           ; Replace integer X only.
81:A680  16  16   LDA $35
81:A682  16  16   STA $08           ; Replace integer Y only.
81:A684  16  16   SEP #$30
81:A686   8   8   LDA #$02
81:A688   8   8   STA $02           ; Enter marker wait.
81:A68A   8   8   INC $30           ; Increment contact latch.
81:A68C   8   8   LDA #$03
81:A68E   8   8   JSL $848F07       ; Select pose three. No enemy projectile purge here.
81:A692   8   8   RTS
```

### 81:A693

Pose three finished.

```asm
; Source    M   X   Instruction       Interpretation
81:A693   8   8   LDA $0F
81:A695   8   8   BPL $81:A6A0      ; N clear advances.
81:A697   8   8   LDA #$08
81:A699   8   8   STA $01
81:A69B   8   8   LDA #$06
81:A69D   8   8   STA $02           ; Schedule retirement.
81:A69F   8   8   RTS
```

### 81:A6A0

Pose three continues.

```asm
; Source    M   X   Instruction       Interpretation
81:A6A0   8   8   JSL $848EEA       ; Advance once.
81:A6A4   8   8   RTS
```

### 81:A6A5

Primary eight dispatch. The jump preserves the original return to $81:A5B1.

```asm
; Source    M   X   Instruction       Interpretation
81:A6A5   8   8   LDX $02
81:A6A7   8   8   JMP ($A6AA,X)     ; Four offsets including direct retirement.
```

### 81:A6B2

First visit after rescue impact.

```asm
; Source    M   X   Instruction       Interpretation
81:A6B2   8   8   REP #$31
81:A6B4  16  16   LDA $33
81:A6B6  16  16   STA $05           ; Copy integer contact X without resetting fraction.
81:A6B8  16  16   LDA $35
81:A6BA  16  16   STA $08           ; Copy integer contact Y.
81:A6BC  16  16   SEP #$30
81:A6BE   8   8   JSL $84A28B       ; Clear words +$00, +$02 and +$0E of all eight enemy projectile records.
81:A6C2   8   8   INC $30           ; Increment contact latch.
81:A6C4   8   8   LDA #$02
81:A6C6   8   8   STA $02           ; Schedule acknowledgment.
81:A6C8   8   8   JSL $8280B4       ; Update visibility.
81:A6CC   8   8   LDA #$02
81:A6CE   8   8   JSL $848F07       ; Start group $0E pose two.
81:A6D2   8   8   RTS
```

### 81:A6D3

Second active visit after contact.

```asm
; Source    M   X   Instruction       Interpretation
81:A6D3   8   8   REP #$10
81:A6D5   8  16   LDX $0C           ; Read 16-bit owner pointer written by $88:A771.
81:A6D7   8  16   LDA $003B,X
81:A6DA   8  16   ORA #$80          ; Keep the other ally signal bits.
81:A6DC   8  16   STA $003B,X       ; Owner +$3B bit seven means the first shot has connected.
81:A6DF   8  16   SEP #$10
81:A6E1   8   8   JSL $8280B4       ; Update visibility.
81:A6E5   8   8   LDA #$04
81:A6E7   8   8   STA $02           ; Schedule ordinary marker wait.
81:A6E9   8   8   RTS
```

### 81:A6EA

Pose two.

```asm
; Source    M   X   Instruction       Interpretation
81:A6EA   8   8   LDA $0F
81:A6EC   8   8   BPL $81:A6F2      ; N clear keeps waiting.
81:A6EE   8   8   LDA #$06
81:A6F0   8   8   STA $02           ; Schedule retirement.
81:A6F2   8   8   JSL $8280B4       ; Update visibility.
81:A6F6   8   8   JSL $848EEA       ; Advance even when retiring on the next visit.
81:A6FA   8   8   RTS
```

### 81:A6FB

Retire.

```asm
; Source    M   X   Instruction       Interpretation
81:A6FB   8   8   JSL $8283A3       ; Clear this weapon's words +$00, +$02, +$0E and +$2C. Both position words survive.
81:A6FF   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-84a2a7.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-2d.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/x1-intro/rescue.csv`
- `docs/parity/x1-intro/encounter-camera.csv`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs`
- `tools/parity/test_x1_bank83_riders.py`

## Open questions

- Regression case. The regular actor requests the shot on frame 1504 after that clock's weapon pass. The first weapon visit is 1505. By frames 1505, 1508, 1510 and 1512 descriptors are $C03A, $C03E, $C042 and $C046. Action two is committed on 1514 and motion begins on 1515. The first impact schedules primary eight on 1547. It copies contact on 1548 and signals the ally on clock 96, the repeated clock ending at 1565. The weapon retires on 1575.
- A second shot born on 1935 reaches X 7539 + 192/256 against camera left 7251 on 1979. The hidden weapon still occupies the slot until 1980. The coupled test compares both raw slot coordinates from 1504 through 2016, including the retained coordinates after both retirements. An independent injected contact compares primary four to eight without assigning a natural target to four.
- IntroRescueMotion.Advance models cast age, five-pixel steps, contact snap and the 32-pixel visibility margin. It constructs the integer position from Ally.RoundToFloor. IntroRescueShot.Launch stores the reserved slot fractions when native slots are enabled and Sync adds them to the controller coordinates. This matters because the CPU preserves the initial 192/256 horizontal fraction in the fixture. RoadAttackerPassengerRescueOnShippedRoadThroughBoarding compares visible shots as integer pixels. Verify raw coordinates in the live entity under both slot modes. Primary six and altered camera timings are outside the coupled capture.
