# X1 — Ship entry with and without the last pre-hull jump

X1 USA v1.0, $82:EC48 at headerless file offset $016C48. Both controller histories first reach X 5120 on visit 1532. The same hull and camera X yield BG2 origins (2445,17) and (2445,131) because camera Y differs by 114. Each controller then runs two complete 17-visit requests before publishing the moving anchor again.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Object $1628 | +$03 | 1 | Middle substep. | `82:ED44`, `82:EC05`, `82:EC18`, `82:EC36`, `82:EC4C`, `82:EC67`, `82:EC79` |
| Hull $0E68 | +$10 | 1 | Hull publication gate. | `82:D7B7` |
| Low WRAM | $1F2E | 2 | Anchor source. | `82:D7CA`, `80:D55F`, `80:D57F` |
| Low WRAM | $1E8D | 2 | BG2 X. | `82:EC26`, `82:EC56`, `82:EC71`, `80:D56E` |
| Low WRAM | $1E90 | 2 | BG2 Y. | `82:EC2C`, `80:D57C` |
| Low WRAM | $1F27 | 1 | Pending request. | `82:EC45`, `82:EC60` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:EC01` | `05 EC` | `82` | `82:EC05` | `82:EBF9` | Middle region. |
| `82:EC0A` | `16 EC` | `82` | `82:EC16` | `82:EC07` | Entrance. |
| `82:EC0C` | `34 EC` | `82` | `82:EC34` | `82:EC07` | First request. |
| `82:EC0E` | `45 EC` | `82` | `82:EC45` | `82:EC07` | Second request. |
| `82:EC10` | `60 EC` | `82` | `82:EC60` | `82:EC07` | Undo X. |
| `82:EC12` | `77 EC` | `82` | `82:EC77` | `82:EC07` | Publish. |
| `82:EC14` | `87 EC` | `82` | `82:EC87` | `82:EC07` | Restore visibility. |
| `82:EBF5` | `1F ED` | `82` | `82:ED1F` | `82:EBF4` | Region check. |
| `82:EC1B` | `5B ED` | `82` | `82:ED5B` | `82:EC1A` | Mask both. |
| `82:EC1E` | `1E E0 80` | encoded | `80:E01E` | `82:EC1D` | Prepare hold. |
| `82:EC32` | `64 ED` | `82` | `82:ED64` | `82:EC31` | Initial publication. |
| `82:EC3F` | `2E E0 80` | encoded | `80:E02E` | `82:EC3E` | First request. |
| `82:EC43` | `72 ED` | `82` | `82:ED72` | `82:EC42` | Suspend. |
| `82:EC5C` | `2E E0 80` | encoded | `80:E02E` | `82:EC5B` | Second request. |
| `82:EC85` | `64 ED` | `82` | `82:ED64` | `82:EC84` | Resume. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:EBF4

Poll the player before selecting the controller action.

```asm
; Source    M   X   Instruction       Interpretation
82:EBF4   8   8   JSR $ED1F         ; Read the current horizontal region.
82:EBF7   8   8   LDX $02
82:EBF9   8   8   JSR ($EBFD,X)     ; Use the resulting even action offset.
82:EBFC   8   8   RTL
```

### 82:ED1F

Exact horizontal crossings during the approach and exit.

```asm
; Source    M   X   Instruction       Interpretation
82:ED1F   8   8   REP #$20
82:ED21  16   8   LDX $0F
82:ED23  16   8   STX $10           ; Preserve the old region.
82:ED25  16   8   LDX #$02
82:ED27  16   8   LDA $0BAD
82:ED2A  16   8   CMP #$1400        ; Region two ends immediately before X 5120.
82:ED2D  16   8   BCC $82:ED38
82:ED2F  16   8   INX
82:ED30  16   8   INX
82:ED31  16   8   CMP #$1710        ; Region four ends immediately before X 5904.
82:ED34  16   8   BCC $82:ED38
82:ED36  16   8   INX
82:ED37  16   8   INX
82:ED38  16   8   STX $0F
82:ED3A  16   8   SEP #$20
82:ED3C   8   8   LDA $0F
82:ED3E   8   8   CMP $10
82:ED40   8   8   BEQ $82:ED46      ; Only a change resets the substep.
82:ED42   8   8   STA $02           ; Action four on 1532 and action six on 2218.
82:ED44   8   8   STZ $03
82:ED46   8   8   RTS
```

### 82:EC05

Dispatch by the placement's substep.

```asm
; Source    M   X   Instruction       Interpretation
82:EC05   8   8   LDX $03
82:EC07   8   8   JMP ($EC0A,X)     ; Six successive words supply entry, two page requests, horizontal restoration, publication and visibility.
```

### 82:EC16

Crossing X 5120 on 1532.

```asm
; Source    M   X   Instruction       Interpretation
82:EC16   8   8   LDA #$02
82:EC18   8   8   STA $03
82:EC1A   8   8   JSR $ED5B         ; Mask the layer.
82:EC1D   8   8   JSL $80E01E       ; Prepare mode twelve.
82:EC21   8   8   REP #$20
82:EC23  16   8   LDA #$0A08
82:EC26  16   8   STA $1E8D         ; Temporary X 2568.
82:EC29  16   8   LDA #$0098
82:EC2C  16   8   STA $1E90         ; Temporary Y 152.
82:EC2F  16   8   SEP #$20
82:EC31   8   8   JMP $ED64         ; Enable hull publication. The live camera-dependent origin replaces both temporary words this visit.
```

### 82:EC34

Start page one on 1533.

```asm
; Source    M   X   Instruction       Interpretation
82:EC34   8   8   LDA #$04
82:EC36   8   8   STA $03           ; Choose the first wait.
82:EC38   8   8   INC $1E88
82:EC3B   8   8   STZ $1E9A
82:EC3E   8   8   JSL $80E02E       ; Request mode six.
82:EC42   8   8   JMP $ED72         ; Stop hull publication so the request can keep its anchor.
```

### 82:EC45

Poll page one before the background pass.

```asm
; Source    M   X   Instruction       Interpretation
82:EC45   8   8   LDA $1F27
82:EC48   8   8   BNE $82:EC5F      ; Still waiting at controller entry on 1549.
82:EC4A   8   8   LDA #$06
82:EC4C   8   8   STA $03           ; Advance on 1550.
82:EC4E   8   8   REP #$21
82:EC50  16   8   LDA $1E8D
82:EC53  16   8   ADC #$0100        ; Shift right one page.
82:EC56  16   8   STA $1E8D         ; X 2701.
82:EC59  16   8   SEP #$20
82:EC5B   8   8   JSL $80E02E       ; Issue the second request.
82:EC5F   8   8   RTS
```

### 82:EC60

Poll page two.

```asm
; Source    M   X   Instruction       Interpretation
82:EC60   8   8   LDA $1F27
82:EC63   8   8   BNE $82:EC76      ; Observe completion on 1567.
82:EC65   8   8   LDA #$08
82:EC67   8   8   STA $03
82:EC69   8   8   REP #$21
82:EC6B  16   8   LDA $1E8D
82:EC6E  16   8   ADC #$FF00        ; Undo the page displacement.
82:EC71  16   8   STA $1E8D         ; Return to X 2445 for one visit.
82:EC74  16   8   SEP #$20
82:EC76   8   8   RTS
```

### 82:EC77

Resume publication on 1568.

```asm
; Source    M   X   Instruction       Interpretation
82:EC77   8   8   LDA #$0A
82:EC79   8   8   STA $03           ; Set step ten.
82:EC7B   8   8   JSL $80E01E
82:EC7F   8   8   LDA #$01
82:EC81   8   8   STA $1E88         ; Re-enable the background update.
82:EC84   8   8   JMP $ED64         ; Enable the hull before its update.
```

### 82:ED5B

Remove bit one from both masks.

```asm
; Source    M   X   Instruction       Interpretation
82:ED5B   8   8   LDA #$02
82:ED5D   8   8   TRB $00C0         ; The first mask changes from $17 to $15.
82:ED60   8   8   TRB $00C1         ; Clear the same bit in the other mask.
82:ED63   8   8   RTS
```

### 82:ED64

Enable the live link.

```asm
; Source    M   X   Instruction       Interpretation
82:ED64   8   8   REP #$10
82:ED66   8  16   LDX $1A
82:ED68   8  16   BEQ $82:ED6F
82:ED6A   8  16   LDA #$01
82:ED6C   8  16   STA $0010,X       ; Hull +$10 receives one.
82:ED6F   8  16   SEP #$10
82:ED71   8   8   RTS
```

### 82:ED72

Disable the live link.

```asm
; Source    M   X   Instruction       Interpretation
82:ED72   8   8   REP #$10
82:ED74   8  16   LDX $1A
82:ED76   8  16   STZ $0010,X       ; Hull +$10 receives zero.
82:ED79   8  16   SEP #$10
82:ED7B   8   8   RTS
```

### 82:D7B7

Publish the direct page when permitted.

```asm
; Source    M   X   Instruction       Interpretation
82:D7B7   8   8   LDA $10
82:D7B9   8   8   BEQ $82:D7CF      ; While both requests run, leave the origin with the background pass.
82:D7BB   8   8   REP #$20
82:D7BD  16   8   LDA $1E8D
82:D7C0  16   8   STA $1EAA         ; Save previous X.
82:D7C3  16   8   LDA $1E90
82:D7C6  16   8   STA $1EAC         ; Save previous Y.
82:D7C9  16   8   TDC
82:D7CA  16   8   STA $1F2E         ; The published address is the hull record.
82:D7CD  16   8   SEP #$20
82:D7CF   8   8   RTS
```

### 80:D55D

Consume the current anchor before background dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31
80:D55F  16  16   LDX $1F2E         ; Read the word link.
80:D562  16  16   BEQ $80:D582
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; 2925 plus 4992 minus 5472 gives 2445 on both approaches.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; 32 plus camera top minus hull Y. Camera 370 or 484 with hull 385 gives 17 or 131.
80:D57F  16  16   STZ $1F2E         ; Publication is consumed once.
80:D582  16  16   SEP #$30
80:D584   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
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
- The player reaches (5120,487) on the jump route and (5120,602) on the alternative. By 1568, camera tops 462 and 543 yield BG2 Y 108 and 189 with hull Y 386. Both branches have X 5173. Without the jump the player has zero HP at Y 705. The main route survives.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. Compare X1SinkingShipController.cs and docs/levels/launch-octopus-columns.md. The published height depends on the actual approach. The separate controlled test there supplies camera top 511. Its reported Y 152 is specific to that fixture.
