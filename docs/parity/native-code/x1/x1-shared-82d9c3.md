# X1 — From the ship placement to six live bomb slots

X1 USA v1.0, $82:D9C3 at headerless file offset $0159C3. The stage controller enters the freed object slot $1628 on 1232. One scheduler visit later the new hull at $0E68 has its authored coordinates and no bombs. The next visit admits all six bombs and initializes the two groups with distinct actions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Object $1628 | +$1A | 2 | Regular actor link. | `82:EBD2`, `82:EBEF` |
| Hull $0E68 | +$10 | 1 | Publication flag. | `82:D52A` |
| Hull $0E68 | +$12 | 4 | Horizontal and vertical pivots. | `82:D553`, `82:D558` |
| Bomb direct page | +$0B | 1 | Bomb subtype. | `87:C779` |
| Low WRAM | $1F3F | 6 | Logical occupancy for positions zero through five. | `82:D9B0`, `82:D9C3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:EBDF` | `21 83 82` | encoded | `82:8321` | `82:EBDE` | Initial hull allocation. |
| `82:D579` | `6E 80 82` | encoded | `82:806E` | `82:D578` | Hull margin check. |
| `82:D583` | `7A D9` | `82` | `82:D97A` | `82:D582` | Additional timed actor. |
| `82:D586` | `AB D9` | `82` | `82:D9AB` | `82:D585` | Bomb roster. |
| `82:D9B6` | `21 83 82` | encoded | `82:8321` | `82:D9B5` | Individual bomb allocation. |
| `87:C76A` | `7D 82 82` | encoded | `82:827D` | `87:C769` | Bomb setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:EBCC

Use the actual controller from marker 38.

```asm
; Source    M   X   Instruction       Interpretation
82:EBCC   8   8   LDA #$02
82:EBCE   8   8   STA $01           ; Initialize the placement at (4912,464).
82:EBD0   8   8   REP #$20
82:EBD2  16   8   STZ $1A           ; Clear the first link.
82:EBD4  16   8   STZ $1C
82:EBD6  16   8   SEP #$20
82:EBD8   8   8   LDA #$02
82:EBDA   8   8   STA $0F           ; Initial region two.
82:EBDC   8   8   STA $10
82:EBDE   8   8   JSL $828321       ; Reserve a regular slot.
```

### 82:EBE2

The successful call leaves X wide.

```asm
; Source    M   X   Instruction       Interpretation
82:EBE2   8  16   BNE $82:EBF1
82:EBE4   8  16   INC $0000,X       ; Reuse $0E68 after Anglerge.
82:EBE7   8  16   LDA #$28
82:EBE9   8  16   STA $000A,X       ; Set dynamic actor $28.
82:EBEC   8  16   STZ $000B,X       ; Parameter zero.
82:EBEF   8  16   STX $1A           ; Retain the hull link.
82:EBF1   8  16   SEP #$10
82:EBF3   8   8   RTL
```

### 82:D526

Initialize the hull in the same scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
82:D526   8   8   LDA #$02
82:D528   8   8   STA $01           ; Start the normal hull phase.
82:D52A   8   8   STZ $10           ; Publication is initially disabled.
82:D52C   8   8   LDA #$40
82:D52E   8   8   STA $27           ; The undamaged hull starts at 64.
82:D530   8   8   LDA #$01
82:D532   8   8   STA $0E
82:D534   8   8   LDA #$08
82:D536   8   8   STA $28
82:D538   8   8   STZ $11
82:D53A   8   8   STZ $17
82:D53C   8   8   REP #$20
82:D53E  16   8   LDA $0B
82:D540  16   8   AND #$00FF
82:D543  16   8   ASL A
82:D544  16   8   ASL A
82:D545  16   8   TAX               ; Parameter zero selects the initial quartet.
82:D546  16   8   LDA $CDAE,X
82:D549  16   8   STA $05           ; X 5472.
82:D54B  16   8   LDA $CDB0,X
82:D54E  16   8   STA $08           ; Y 392.
82:D550  16   8   LDA $CDB2,X
82:D553  16   8   STA $12           ; Horizontal pivot 2925.
82:D555  16   8   LDA $CDB4,X
82:D558  16   8   STA $14           ; Vertical pivot 32.
82:D55A  16   8   STZ $1A
82:D55C  16   8   LDA #$0040
82:D55F  16   8   STA $1C           ; Initial upward velocity 64 subpixels.
82:D561  16   8   SEP #$20
82:D563   8   8   JSR $D8E2
82:D566   8   8   JSR $B7DB
82:D569   8   8   STZ $1F
82:D56B   8   8   LDA #$01
82:D56D   8   8   STA $1E
82:D56F   8   8   LDA #$41
82:D571   8   8   STA $0F           ; Load 65.
82:D573   8   8   STZ $16
82:D575   8   8   RTL
```

### 82:D576

Run both producers even when the hull is beyond the camera margin.

```asm
; Source    M   X   Instruction       Interpretation
82:D576   8   8   STZ $30
82:D578   8   8   JSL $82806E
82:D57C   8   8   BCC $82:D580
82:D57E   8   8   INC $30           ; Record the margin result.
82:D580   8   8   STZ $2C
82:D582   8   8   JSR $D97A         ; Separate timer for the $49 child.
82:D585   8   8   JSR $D9AB         ; Visit the six-position bomb roster.
```

### 82:D9AB

Track logical occupancy separately from physical actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:D9AB   8   8   REP #$10
82:D9AD   8  16   LDY #$0005        ; Start at logical position five.
82:D9B0   8  16   LDA $1F3F,Y
82:D9B3   8  16   BNE $82:D9E2      ; Retain every existing occupant.
82:D9B5   8  16   JSL $828321       ; Probe only the vacancies.
82:D9B9   8  16   BNE $82:D9E5
82:D9BB   8  16   INC $0000,X       ; First fill uses $0EA8 through $0FE8.
82:D9BE   8  16   LDA #$4B
82:D9C0   8  16   STA $000A,X       ; ID $4B.
82:D9C3   8  16   STA $1F3F,Y       ; Reserve the logical position by ID.
82:D9C6   8  16   TYA
82:D9C7   8  16   STA $000B,X       ; Subtype equals the position.
82:D9CA   8  16   PHY
82:D9CB   8  16   REP #$20
82:D9CD  16  16   AND #$00FF
82:D9D0  16  16   ASL A
82:D9D1  16  16   ASL A
82:D9D2  16  16   TAY               ; Four-byte stride.
82:D9D3  16  16   LDA $CDDA,Y
82:D9D6  16  16   STA $0005,X       ; First group X values 5546, 5530 and 5514. Second group 5562, 5546 and 5530.
82:D9D9  16  16   LDA $CDDC,Y
82:D9DC  16  16   STA $0008,X       ; Initial Y values 423 and 403 respectively.
82:D9DF  16  16   SEP #$20
82:D9E1   8  16   PLY
82:D9E2   8  16   DEY
82:D9E3   8  16   BPL $82:D9B0      ; Finish with position zero.
82:D9E5   8  16   SEP #$10
82:D9E7   8   8   RTS
```

### 87:C769

The new records initialize before the pass ends.

```asm
; Source    M   X   Instruction       Interpretation
87:C769   8   8   JSL $82827D
87:C76D   8   8   LDA #$06
87:C76F   8   8   STA $12
87:C771   8   8   LDA #$03
87:C773   8   8   STA $26           ; Contact value three.
87:C775   8   8   STA $27
87:C777   8   8   STZ $28
87:C779   8   8   LDA $0B
87:C77B   8   8   CMP #$03
87:C77D   8   8   BCC $87:C783      ; Positions zero through two retain action zero.
87:C77F   8   8   LDA #$02
87:C781   8   8   STA $02           ; Positions three through five start in action two.
87:C783   8   8   REP #$20
87:C785  16   8   LDA #$D2F9
87:C788  16   8   STA $20           ; Default body descriptor $D2F9.
87:C78A  16   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1SinkingShipController.cs uses the placement as a controller and X1ShipBomb.cs distinguishes the starting motions. This route leaves the ship intact. Sinking or losing a roster allocation to a full pool requires another input path.
