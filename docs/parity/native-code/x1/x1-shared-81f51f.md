# X1 — Three whirlpool activations under continuous control

X1 USA v1.0, $81:F51F at headerless file offset $00F51F. Marker 35 appears while the player is at (4416,585) on 990. The first countdown tick waits until X is 4444 on 1009. The 240, 60 and 255 visit phases then run without losing time over two complete cycles and the third activation at the shell slope.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record $1988 | +$01 | 1 | One-time latch. | `81:F483`, `81:F487` |
| Small record $1988 | +$02 | 1 | Even phase. | `81:F4D0`, `81:F4EB`, `81:F537`, `81:F564` |
| Small record $1988 | +$0B | 1 | Remaining phase visits. | `81:F48B`, `81:F4DB`, `81:F4E7`, `81:F52B`, `81:F53B`, `81:F554`, `81:F55A` |
| Small record $1988 | +$0C | 1 | Maximum allocated children. | `81:F51F` |
| Low WRAM | $0BAD | 2 | Current player X. | `81:F4A0` |
| Low WRAM | $0BB0 | 2 | Current player Y. | `81:F4AD` |
| Low WRAM | $0BC4 | 1 | Low vertical velocity byte. | `81:F561` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:F4D5` | `DB F4` | `81` | `81:F4DB` | `81:F4D2` | Delay. |
| `81:F4D7` | `2B F5` | `81` | `81:F52B` | `81:F4D2` | Warning. |
| `81:F4D9` | `43 F5` | `81` | `81:F543` | `81:F4D2` | Active. |
| `81:F4CA` | `FE F5` | `81` | `81:F5FE` | `81:F4C9` | Column motion. |
| `81:F506` | `11 80 84` | encoded | `84:8011` | `81:F505` | Warning pair. |
| `81:F540` | `8B F6` | `81` | `81:F68B` | `81:F53F` | Initialize active columns. |
| `81:F55F` | `8B F6` | `81` | `81:F68B` | `81:F55E` | Remove columns. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:F483

Initialization in the small-record pool.

```asm
; Source    M   X   Instruction       Interpretation
81:F483   8   8   LDX $01
81:F485   8   8   BNE $81:F49E      ; The first update is 991.
81:F487   8   8   INC $01
81:F489   8   8   LDA #$F0
81:F48B   8   8   STA $0B           ; Load 240 without decrement.
81:F48D   8   8   STZ $1F           ; Clear the motion flag.
81:F48F   8   8   LDA #$02
81:F491   8   8   STA $1E
81:F493   8   8   STZ $1A
81:F495   8   8   STZ $1B
81:F497   8   8   LDA #$01
81:F499   8   8   JSL $848F7D
81:F49D   8   8   RTL
```

### 81:F49E

Admission uses current player coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:F49E   8   8   REP #$20
81:F4A0  16   8   LDA $0BAD
81:F4A3  16   8   CMP #$115C
81:F4A6  16   8   BCC $81:F49D      ; Hold the timer at 240 before crossing X 4444.
81:F4A8  16   8   CMP #$1800
81:F4AB  16   8   BCS $81:F49D      ; X remains below 6144 through 2419.
81:F4AD  16   8   LDA $0BB0
81:F4B0  16   8   CMP #$0350
81:F4B3  16   8   BCS $81:F49D      ; Y is below 848 throughout the accepted run.
81:F4B5  16   8   SEP #$20
81:F4B7   8   8   LDA $0BCF
81:F4BA   8   8   CMP #$80
81:F4BC   8   8   BNE $81:F4C2      ; Live player reaches the ordinary gate.
```

### 81:F4C2

Advance motion before phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:F4C2   8   8   AND #$7F
81:F4C4   8   8   BEQ $81:F4C1      ; The no-jump control ends at zero HP.
81:F4C6   8   8   STZ $0BE4         ; Clear the previous response latch.
81:F4C9   8   8   JSR $F5FE         ; Advance the displacement.
81:F4CC   8   8   JSL $848F52
81:F4D0   8   8   LDX $02
81:F4D2   8   8   JMP ($F4D5,X)     ; Index by even phase.
```

### 81:F4DB

Request the warning pairs before arming the quota.

```asm
; Source    M   X   Instruction       Interpretation
81:F4DB   8   8   DEC $0B
81:F4DD   8   8   BNE $81:F52A      ; First expiry on 1248. The next two occur on 1803 and 2358.
81:F4DF   8   8   LDA #$00
81:F4E1   8   8   JSL $848F7D
81:F4E5   8   8   LDA #$3C
81:F4E7   8   8   STA $0B           ; Load 60.
81:F4E9   8   8   LDA #$02
81:F4EB   8   8   STA $02           ; Select phase two.
81:F4ED   8   8   LDX #$06
81:F4EF   8   8   LDY #$0C
81:F4F1   8   8   REP #$20
81:F4F3  16   8   LDA $DE13,Y       ; The column stride is four bytes.
81:F4F6  16   8   STA $002C
81:F4F9  16   8   LDA $DE23,X       ; The map Y stride is two bytes.
81:F4FC  16   8   STA $002E
81:F4FF  16   8   SEP #$20
81:F501   8   8   LDA #$0B
81:F503   8   8   PHX
81:F504   8   8   PHY
81:F505   8   8   JSL $848011       ; Four requests account for eight word locations.
81:F509   8   8   PLY
81:F50A   8   8   PLX
81:F50B   8   8   DEY
81:F50C   8   8   DEY
81:F50D   8   8   DEY
81:F50E   8   8   DEY
81:F50F   8   8   DEX
81:F510   8   8   DEX
81:F511   8   8   BPL $81:F4F1      ; Run in descending column order.
81:F513   8   8   LDA #$25
81:F515   8   8   STA $16           ; Set motion count 37.
81:F517   8   8   STZ $17
81:F519   8   8   LDA #$01
81:F51B   8   8   STA $03           ; First eligible column can consume this immediately.
81:F51D   8   8   LDA #$08
81:F51F   8   8   STA $0C           ; Quota eight.
81:F521   8   8   REP #$20
81:F523  16   8   LDA #$0049
81:F526  16   8   STA $1C           ; Load vertical speed 73.
81:F528  16   8   STZ $08           ; Clear the integer part of the displacement.
81:F52A  16   8   RTL
```

### 81:F52B

Start the active phase without testing player overlap yet.

```asm
; Source    M   X   Instruction       Interpretation
81:F52B   8   8   DEC $0B
81:F52D   8   8   BNE $81:F542      ; Activation on 1308, 1863 and 2418.
81:F52F   8   8   LDA #$01
81:F531   8   8   JSL $848F7D
81:F535   8   8   LDA #$04
81:F537   8   8   STA $02           ; Switch to four.
81:F539   8   8   LDA #$FF
81:F53B   8   8   STA $0B           ; Load 255.
81:F53D   8   8   LDX #$10
81:F53F   8   8   JSR $F68B         ; The active columns change 116 word locations.
81:F542   8   8   RTL
```

### 81:F550

Reach zero after the final 254 active scan visits.

```asm
; Source    M   X   Instruction       Interpretation
81:F550   8   8   JSL $848F52
81:F554   8   8   DEC $0B
81:F556   8   8   BNE $81:F567      ; Nonzero continues to the column walk.
81:F558   8   8   LDA #$F0
81:F55A   8   8   STA $0B           ; Reset to 240 on 1563 and 2118.
81:F55C   8   8   LDX #$0C
81:F55E   8   8   JSR $F68B         ; Another 116 writes at each reset.
81:F561   8   8   STZ $0BC4         ; Byte A clears only the low velocity byte.
81:F564   8   8   STZ $02           ; Return to phase zero.
81:F566   8   8   RTL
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
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1WhirlpoolController.cs uses the same coordinate window, timers and quota. At camera (5912,511), the player reaches X 6040 on 2310 in phase zero with 48 visits remaining. Holding still gives phase two on 2358 and phase four on 2418. Control timing matters when comparing nominally identical camera positions.
