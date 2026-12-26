# X1 — Checkpoint loader, paired task gates and stage resource publication

X1 USA v1.0, $80:9E36 at headerless file offset $001E36. The stage-five background condition has three exits to the same loader, after skipping the second pass for other stages, skipping for selector zero, or resuming after that pass. This joins $80:9DE6 (file $001DE6) to $80:9E62 (file $001E62) and the event index tail. The foreground and background camera activity bytes increment only after two ordered wait loops and the final palette service.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0040 | 4 | Object worker state, delay and entry word. | `80:B09C`, `80:B09F`, `80:9E62` |
| Low WRAM | $0050 | 4 | Tile worker state, delay and entry word. | `80:B441`, `80:B444`, `80:9E6D` |
| Low WRAM | $00A1 | 2 | Stage list publication counter. | `80:9E72` |
| Low WRAM | $1E48 | 1 | Foreground active. | `80:9E75` |
| Low WRAM | $1E88 | 1 | Background active. | `80:9E78` |
| Low WRAM | $1E8D | 2 | Current background X. | `80:9E25`, `80:9E2B` |
| Low WRAM | $1F08 | 3 | Object, tile and palette selectors. | `80:9DBF`, `80:9DC5`, `80:9DCB`, `80:9E1E` |
| Low WRAM | $1F0E | 2 | Active boss D. | `80:9DE0`, `80:9DE3` |
| Low WRAM | $1F7A | 1 | Stage. | `80:9DEF`, `80:9E17` |
| Low WRAM | $1F82 | 1 | Read before the zero-displacement branch. | `80:9DFB`, `80:9DFE` |
| WRAM bank $7F | $8000 | 1024 | Reset range. | `80:B136` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:B098` | `A7 B0` | `80` | `80:B0A7` | `80:B097` | Task entry word. |
| `80:B43D` | `4C B4` | `80` | `80:B44C` | `80:B43C` | Task entry word. |
| `80:9DBA` | `A4 E6` | `80` | `80:E6A4` | `80:9DB9` | Resolve stage and point through two directory levels. |
| `80:9DE7` | `2D B1` | `80` | `80:B12D` | `80:9DE6` | Clear $7F:8000..83FF, stopping before $8400. |
| `80:9DEC` | `11 80 82` | encoded | `82:8011` | `80:9DEB` | Common palette program $12. |
| `80:9DF8` | `11 80 82` | encoded | `82:8011` | `80:9DF7` | Stage program $60 plus twice stage. |
| `80:9E01` | `D7 BA` | `80` | `80:BAD7` | `80:9E00` | Stage layout setup in x1-shared-80bad7. |
| `80:9E06` | `90 8B` | `80` | `80:8B90` | `80:9E05` | Initialize VRAM using selector zero. |
| `80:9E09` | `00 81` | `80` | `80:8100` | `80:9E08` | Suspend for one scheduler count. |
| `80:9E0C` | `0D E6` | `80` | `80:E60D` | `80:9E0B` | Install selected camera values and scroll program. |
| `80:9E0F` | `84 B5` | `80` | `80:B584` | `80:9E0E` | First foreground pass. |
| `80:9E12` | `8D B5` | `80` | `80:B58D` | `80:9E11` | First background pass. |
| `80:9E15` | `00 81` | `80` | `80:8100` | `80:9E14` | Suspend before consulting live selectors. |
| `80:9E31` | `8D B5` | `80` | `80:B58D` | `80:9E30` | Repeat background pass. |
| `80:9E34` | `00 81` | `80` | `80:8100` | `80:9E33` | Additional suspension. |
| `80:9E3B` | `00 80 82` | encoded | `82:8000` | `80:9E3A` | Displaced palette call X $10, Y zero. |
| `80:9E43` | `00 80 82` | encoded | `82:8000` | `80:9E42` | Displaced palette call X $30, Y $40. |
| `80:9E49` | `01 B3` | `80` | `80:B301` | `80:9E48` | Submit the transfer list at byte offset zero in x1-shared-80b301. Its own waits are separate. |
| `80:9E50` | `00 80 82` | encoded | `82:8000` | `80:9E4F` | Displaced palette call X $20, Y $1C. |
| `80:9E56` | `11 80 82` | encoded | `82:8011` | `80:9E55` | Ordinary palette program $A0. |
| `80:9E5A` | `00 81` | `80` | `80:8100` | `80:9E59` | Suspend after requests. |
| `80:9E5D` | `8B B0` | `80` | `80:B08B` | `80:9E5C` | Register the object group worker at slot $40. |
| `80:9E60` | `00 81` | `80` | `80:8100` | `80:9E5F` | Suspend at least once before inspecting slot $40. |
| `80:9E68` | `30 B4` | `80` | `80:B430` | `80:9E67` | Register the tile worker at slot $50 only after slot $40 clears. |
| `80:9E6B` | `00 81` | `80` | `80:8100` | `80:9E6A` | Suspend at least once again. |
| `80:9E73` | `FD B4` | `80` | `80:B4FD` | `80:9E72` | Load stage palette list in x1-service-80b4f3. The completion word at $00A1 increments even for an empty list. |
| `80:9E7C` | `87 DB` | `80` | `80:DB87` | `80:9E7B` | Tail jump to the stage event index builder with M8/X8, D zero and DBR $86. The original short call still owns the return. |
| `80:B0A0` | `3B 81` | `80` | `80:813B` | `80:B09F` | Register entry and $0101 at slot $40. |
| `80:B445` | `3B 81` | `80` | `80:813B` | `80:B444` | Register entry and $0101 at slot $50. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9DB4

Stage task. D zero, DBR $86, M8/X8, binary arithmetic. Setup from x1-checkpoint-loader and x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:9DB4   8   8   REP #$10
80:9DB6   8  16   STZ $0BA1
80:9DB9   8  16   JSR $E6A4         ; Resolve stage and point through two directory levels.
80:9DBC   8  16   LDA $A780,X
80:9DBF   8  16   STA $1F08         ; Object group.
80:9DC2   8  16   LDA $A781,X
80:9DC5   8  16   STA $1F09         ; Tile group.
80:9DC8   8  16   LDA $A782,X
80:9DCB   8  16   STA $1F0A         ; Palette group.
80:9DCE   8  16   SEP #$10
80:9DD0   8   8   STZ $1F0B
80:9DD3   8   8   LDA #$04
80:9DD5   8   8   STA $1F12
80:9DD8   8   8   STZ $1F11
80:9DDB   8   8   LDA #$A0
80:9DDD   8   8   STA $0BCF         ; Set player health byte $A0.
80:9DE0   8   8   STZ $1F0E         ; Clear both bytes of active boss D.
80:9DE3   8   8   STZ $1F0F
```

### 80:9DE6

First reset and requests.

```asm
; Source    M   X   Instruction       Interpretation
80:9DE6   8   8   JSR $B12D         ; Clear $7F:8000..83FF, stopping before $8400.
80:9DE9   8   8   LDY #$12
80:9DEB   8   8   JSL $828011       ; Common palette program $12.
80:9DEF   8   8   LDA $1F7A
80:9DF2   8   8   ASL A
80:9DF3   8   8   CLC
80:9DF4   8   8   ADC #$60
80:9DF6   8   8   TAY
80:9DF7   8   8   JSL $828011       ; Stage program $60 plus twice stage.
80:9DFB   8   8   LDA $1F82
80:9DFE   8   8   BEQ $80:9E00      ; Branch displacement zero. Both outcomes enter $9E00.
80:9E00   8   8   JSR $BAD7         ; Stage layout setup in x1-shared-80bad7.
80:9E03   8   8   LDX #$00
80:9E05   8   8   JSR $8B90         ; Initialize VRAM using selector zero.
80:9E08   8   8   JSR $8100         ; Suspend for one scheduler count.
```

### 80:B12D

Shared reset.

```asm
; Source    M   X   Instruction       Interpretation
80:B12D   8   8   PHP
80:B12E   8   8   REP #$30
80:B130  16  16   LDX #$03FE        ; Word index begins at $03FE.
80:B133  16  16   LDA #$0000
80:B136  16  16   STA $7F8000,X     ; Write zero words in descending order.
80:B13A  16  16   DEX
80:B13B  16  16   DEX
80:B13C  16  16   BPL $80:B136      ; 512 iterations including offset zero.
80:B13E  16  16   PLP               ; Restore caller P. X reaches $FFFE before restoring the index width.
```

### 80:B13F

Byte-mode return to the reviewed caller.

```asm
; Source    M   X   Instruction       Interpretation
80:B13F   8   8   RTS               ; X = $FE and low A = zero. Status, Y, D and DBR preserved.
```

### 80:9E0B

Background exception from x1-checkpoint-loader.

```asm
; Source    M   X   Instruction       Interpretation
80:9E0B   8   8   JSR $E60D         ; Install selected camera values and scroll program.
80:9E0E   8   8   JSR $B584         ; First foreground pass.
80:9E11   8   8   JSR $B58D         ; First background pass.
80:9E14   8   8   JSR $8100         ; Suspend before consulting live selectors.
80:9E17   8   8   LDA $1F7A
80:9E1A   8   8   CMP #$05
80:9E1C   8   8   BNE $80:9E36      ; Other stages go directly to $9E36.
80:9E1E   8   8   LDA $1F08
80:9E21   8   8   BEQ $80:9E36      ; Stage five also skips the repeat for object group zero.
80:9E23   8   8   REP #$21
80:9E25  16   8   LDA $1E8D
80:9E28  16   8   ADC #$0100
80:9E2B  16   8   STA $1E8D         ; Add 256 to current background X only.
80:9E2E  16   8   SEP #$20
80:9E30   8   8   JSR $B58D         ; Repeat background pass.
80:9E33   8   8   JSR $8100         ; Additional suspension.
```

### 80:9E36

Three-way join and two independent serial waits.

```asm
; Source    M   X   Instruction       Interpretation
80:9E36   8   8   LDX #$10
80:9E38   8   8   LDY #$00
80:9E3A   8   8   JSL $828000       ; Displaced palette call X $10, Y zero.
80:9E3E   8   8   LDX #$30
80:9E40   8   8   LDY #$40
80:9E42   8   8   JSL $828000       ; Displaced palette call X $30, Y $40.
80:9E46   8   8   LDY #$00
80:9E48   8   8   JSR $B301         ; Submit the transfer list at byte offset zero in x1-shared-80b301. Its own waits are separate.
80:9E4B   8   8   LDX #$20
80:9E4D   8   8   LDY #$1C
80:9E4F   8   8   JSL $828000       ; Displaced palette call X $20, Y $1C.
80:9E53   8   8   LDY #$A0
80:9E55   8   8   JSL $828011       ; Ordinary palette program $A0.
80:9E59   8   8   JSR $8100         ; Suspend after requests.
80:9E5C   8   8   JSR $B08B         ; Register the object group worker at slot $40.
80:9E5F   8   8   JSR $8100         ; Suspend at least once before inspecting slot $40.
80:9E62   8   8   LDA $0040         ; Test the low state byte only.
80:9E65   8   8   BNE $80:9E5F      ; No timeout or group retry.
80:9E67   8   8   JSR $B430         ; Register the tile worker at slot $50 only after slot $40 clears.
80:9E6A   8   8   JSR $8100         ; Suspend at least once again.
80:9E6D   8   8   LDA $0050
80:9E70   8   8   BNE $80:9E6A      ; Wait for the low state byte at $50.
80:9E72   8   8   JSR $B4FD         ; Load stage palette list in x1-service-80b4f3. The completion word at $00A1 increments even for an empty list.
80:9E75   8   8   INC $1E48         ; Increment foreground activity.
80:9E78   8   8   INC $1E88         ; Increment background activity. This last INC determines N and Z.
80:9E7B   8   8   JMP $DB87         ; Tail jump to the stage event index builder with M8/X8, D zero and DBR $86. The original short call still owns the return.
```

### 80:B08B

Object group wrapper from x1-service-80b087.

```asm
; Source    M   X   Instruction       Interpretation
80:B08B   8   8   PHX
80:B08C   8   8   PHY
80:B08D   8   8   PHP
80:B08E   8   8   PHD
80:B08F   8   8   REP #$20
80:B091  16   8   SEP #$10
80:B093  16   8   LDA #$0000
80:B096  16   8   TCD
80:B097  16   8   LDA #$B0A7        ; Worker $80:B0A7.
80:B09A  16   8   LDX #$10
80:B09C  16   8   STX $0040         ; Temporary byte $10 at $0040.
80:B09F  16   8   JSR $813B         ; Register entry and $0101 at slot $40.
80:B0A2  16   8   PLD
80:B0A3  16   8   PLP
```

### 80:B0A4

Byte index caller.

```asm
; Source    M   X   Instruction       Interpretation
80:B0A4   8   8   PLY
80:B0A5   8   8   PLX
80:B0A6   8   8   RTS               ; Return after registration.
```

### 80:B430

Tile group wrapper from x1-service-80b42c.

```asm
; Source    M   X   Instruction       Interpretation
80:B430   8   8   PHX
80:B431   8   8   PHY
80:B432   8   8   PHP
80:B433   8   8   PHD
80:B434   8   8   REP #$20
80:B436  16   8   SEP #$10
80:B438  16   8   LDA #$0000
80:B43B  16   8   TCD
80:B43C  16   8   LDA #$B44C        ; Worker $80:B44C.
80:B43F  16   8   LDX #$20
80:B441  16   8   STX $0050         ; Temporary byte $20 at $0050.
80:B444  16   8   JSR $813B         ; Register entry and $0101 at slot $50.
80:B447  16   8   PLD
80:B448  16   8   PLP
```

### 80:B449

Byte index caller.

```asm
; Source    M   X   Instruction       Interpretation
80:B449   8   8   PLY
80:B44A   8   8   PLX
80:B44B   8   8   RTS               ; Return after registration.
```

### 80:813B

Register A16 at slot offset X8.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP
80:813C  16   8   REP #$20
80:813E  16   8   STA $32,X         ; Entry word.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; State and delay one each.
80:8145  16   8   PLP
```

### 80:8146

Worker wrapper return.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; RTS.
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-service-80b42c.md`
- `docs/parity/native-code/x1/x1-service-80b4f3.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `tools/parity/test_x1_bank80_successors.py`

## Open questions

- Regression case. Exercise all 44 physical checkpoint records. Stage five points one and two load groups four and seven. Both change current background X from $0300 to $0400 while $1EAA stays $0300. Compare point zero and other stages. Delay each worker independently and check registration order, one minimum wait per worker and the palette counter carry from $00FF to $0100.
- MMXCore.BackgroundPos reads the raw checkpoint position. JsonLevelLoader extracts camera, background and LevelResourceState from a package. Those reads alone do not describe the extra stage-five pass or prove the order in which runtime resources become usable. Compare the published stage resources separately from intermediate presents.
- The CPU probes execute selector lookup, camera installation, task registration and final list handling. Transfer preparation and wait calls are substituted. No asynchronous worker or asset output is generated. Verify live scheduling and actual completion in X1 gameplay. No other title is assumed to share these offsets.
