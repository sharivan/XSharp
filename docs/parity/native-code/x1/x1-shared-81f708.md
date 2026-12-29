# X1 — Thunder Slimer approach through both camera rectangles and the ladder

X1 USA v1.0, $81:F708 at headerless file offset $00F708. Starting before marker 39 lets the scanner admit both the upper lock and the background controller. Descending the ladder admits the lower locks. The same run switches background pages, reaches the bottom corridor, admits marker 41 and publishes the room anchor.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Camera event | +$04 | 2 | Saved rectangle address. | `81:F6CA`, `81:F6CE` |
| Low WRAM | $1E52 | 2 | Convergence step. | `81:F6ED` |
| Low WRAM | $1E89 | 1 | Background mode. | `80:E023`, `84:B3F8` |
| Low WRAM | $1F27 | 1 | Pending page request. | `88:EC5A`, `88:EC72`, `84:B3F3` |
| Low WRAM | $1F2E | 2 | One-visit owner. | `84:B40E`, `80:D57F` |
| Low WRAM | $1E8D | 2 | Horizontal background origin. | `88:EC45`, `88:EC65`, `88:EC6A`, `80:D56E` |
| Low WRAM | $1E90 | 2 | Vertical background origin. | `88:EC4B`, `80:D57C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:F6A4` | `A8 F6` | `81` | `81:F6A8` | `81:F69D` | Initialize. |
| `81:F6A6` | `CC F6` | `81` | `81:F6CC` | `81:F69D` | Retest. |
| `81:F6A1` | `12 F7` | `81` | `81:F712` | `81:F6A0` | Event retirement. |
| `88:EC56` | `2E E0 80` | encoded | `80:E02E` | `88:EC55` | First request. |
| `88:EC6E` | `2E E0 80` | encoded | `80:E02E` | `88:EC6D` | Second request. |
| `88:EC81` | `1E E0 80` | encoded | `80:E01E` | `88:EC80` | Hold. |
| `86:E592` | `3B E9` | `86` | `86:E93B` | `81:F6C7` | Stage six camera rectangle. |
| `86:E594` | `46 E9` | `86` | `86:E946` | `81:F6C7` | Stage six camera rectangle. |
| `86:E596` | `51 E9` | `86` | `86:E951` | `81:F6C7` | Stage six camera rectangle. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:F69B

Logical event $00, DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
81:F69B   8   8   LDX $01
81:F69D   8   8   JSR ($F6A4,X)     ; Initialize or retest a rectangle.
81:F6A0   8   8   JSR $F712         ; Camera retirement follows the player check.
```

### 81:F6A8

Resolve the stage and subtype table.

```asm
; Source    M   X   Instruction       Interpretation
81:F6A8   8   8   LDA #$02
81:F6AA   8   8   STA $01
81:F6AC   8   8   REP #$30
81:F6AE  16  16   LDA $0B
81:F6B0  16  16   AND #$00FF
81:F6B3  16  16   ASL A             ; Twice the low subtype.
81:F6B4  16  16   STA $0000
81:F6B7  16  16   LDA $1F7A
81:F6BA  16  16   AND #$00FF
81:F6BD  16  16   ASL A
81:F6BE  16  16   TAX
81:F6BF  16  16   LDA $E4E2,X       ; Stage six selects the directory at $86:E58A.
81:F6C2  16  16   CLC
81:F6C3  16  16   ADC $0000
81:F6C6  16  16   TAX
81:F6C7  16  16   LDA $0000,X       ; Subtypes four, five and six use $E93B, $E946 and $E951.
81:F6CA  16  16   STA $04           ; Keep the rectangle pointer.
```

### 81:F6CC

Retest and execute selectors on every player match.

```asm
; Source    M   X   Instruction       Interpretation
81:F6CC   8   8   REP #$30
81:F6CE  16  16   LDX $04
81:F6D0  16  16   LDA $0BAD
81:F6D3  16  16   CMP $0000,X
81:F6D6  16  16   BCS $81:F70F      ; The right bound is exclusive.
81:F6D8  16  16   CMP $0002,X
81:F6DB  16  16   BCC $81:F70F      ; The left bound is inclusive.
81:F6DD  16  16   LDA $0BB0
81:F6E0  16  16   CMP $0004,X
81:F6E3  16  16   BCS $81:F70F      ; The bottom bound is exclusive.
81:F6E5  16  16   CMP $0006,X
81:F6E8  16  16   BCC $81:F70F      ; The top bound is inclusive.
81:F6EA  16  16   LDA #$0002
81:F6ED  16  16   STA $1E52         ; Set convergence to two.
81:F6F0  16  16   SEP #$20
81:F6F2   8  16   LDA $0008,X
81:F6F5   8  16   BEQ $81:F70F      ; Stop at a zero command.
81:F6F7   8  16   REP #$20
81:F6F9  16  16   AND #$00FF
81:F6FC  16  16   DEC A
81:F6FD  16  16   ASL A
81:F6FE  16  16   ASL A
81:F6FF  16  16   TAY
81:F700  16  16   PHX
81:F701  16  16   LDA $ECD0,Y       ; Load a destination from a four-byte record.
81:F704  16  16   TAX
81:F705  16  16   LDA $ECD2,Y
81:F708  16  16   STA $0000,X       ; Store the target value. The live camera limits can still differ.
81:F70B  16  16   PLX
81:F70C  16  16   INX
81:F70D  16  16   BRA $81:F6F0      ; Consider another command.
```

### 88:EC85

Event $0D during the downward crossing.

```asm
; Source    M   X   Instruction       Interpretation
88:EC85   8   8   REP #$20
88:EC87  16   8   LDX #$00
88:EC89  16   8   LDA $0BB0
88:EC8C  16   8   CMP $E479,X       ; Compare player Y with 768.
88:EC8F  16   8   BCC $88:EC93
88:EC91  16   8   LDX #$02          ; At equality select offset two.
88:EC93  16   8   SEP #$20
88:EC95   8   8   STX $04
88:EC97   8   8   CPX $05
88:EC99   8   8   BEQ $88:EC9F      ; No restart while the player remains on the same side.
88:EC9B   8   8   STX $02
88:EC9D   8   8   STZ $03
88:EC9F   8   8   RTS
```

### 88:EC3C

First page request.

```asm
; Source    M   X   Instruction       Interpretation
88:EC3C   8   8   LDA #$02
88:EC3E   8   8   STA $03
88:EC40   8   8   REP #$20
88:EC42  16   8   LDA #$0000
88:EC45  16   8   STA $1E8D         ; X zero.
88:EC48  16   8   LDA #$0400
88:EC4B  16   8   STA $1E90         ; Y 1024.
88:EC4E  16   8   SEP #$20
88:EC50   8   8   LDA #$02
88:EC52   8   8   TRB $00C0         ; Clear bit one before the transfer request.
88:EC55   8   8   JSL $80E02E
88:EC59   8   8   RTS
```

### 88:EC5A

Second page request.

```asm
; Source    M   X   Instruction       Interpretation
88:EC5A   8   8   LDA $1F27
88:EC5D   8   8   BNE $88:EC71      ; Wait for completion of the first page.
88:EC5F   8   8   LDA #$04
88:EC61   8   8   STA $03
88:EC63   8   8   LDA #$00
88:EC65   8   8   STA $1E8D
88:EC68   8   8   LDA #$01
88:EC6A   8   8   STA $1E8E         ; X 256.
88:EC6D   8   8   JSL $80E02E
88:EC71   8   8   RTS
```

### 88:EC72

Hold when the second request completes.

```asm
; Source    M   X   Instruction       Interpretation
88:EC72   8   8   LDA $1F27
88:EC75   8   8   BNE $88:EC84
88:EC77   8   8   LDA #$04
88:EC79   8   8   STA $02
88:EC7B   8   8   LDA #$02
88:EC7D   8   8   TSB $00C0         ; Restore bit one.
88:EC80   8   8   JSL $80E01E       ; Install the hold mode.
88:EC84   8   8   RTS
```

### 80:E01E

Save and restore status.

```asm
; Source    M   X   Instruction       Interpretation
80:E01E   8   8   PHP
80:E01F   8   8   SEP #$20
80:E021   8   8   LDA #$0C
80:E023   8   8   STA $1E89         ; Mode twelve permits the later actor handoff.
80:E026   8   8   STA $1E9A
80:E029   8   8   STZ $1E88         ; Clear the pending step.
80:E02C   8   8   PLP
```

### 84:B3F3

Thunder Slimer publishes its direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:B3F3   8   8   LDA $1F27
84:B3F6   8   8   BNE $84:B413      ; No transfer outstanding.
84:B3F8   8   8   LDA $1E89
84:B3FB   8   8   CMP #$0C
84:B3FD   8   8   BNE $84:B413      ; Require hold mode.
84:B3FF   8   8   REP #$20
84:B401  16   8   LDA $1E8D
84:B404  16   8   STA $1EAA
84:B407  16   8   LDA $1E90
84:B40A  16   8   STA $1EAC
84:B40D  16   8   TDC
84:B40E  16   8   STA $1F2E         ; Pending owner $0E68.
84:B411  16   8   SEP #$20
84:B413   8   8   RTS
```

### 80:D55D

Consume the owner after camera follow.

```asm
; Source    M   X   Instruction       Interpretation
80:D55D   8   8   REP #$31
80:D55F  16  16   LDX $1F2E
80:D562  16  16   BEQ $80:D582
80:D564  16  16   LDA $0012,X
80:D567  16  16   ADC $1E4D
80:D56A  16  16   SEC
80:D56B  16  16   SBC $0005,X
80:D56E  16  16   STA $1E8D         ; Camera left plus 72 minus body X.
80:D571  16  16   LDA $0014,X
80:D574  16  16   CLC
80:D575  16  16   ADC $1E50
80:D578  16  16   SEC
80:D579  16  16   SBC $0008,X
80:D57C  16  16   STA $1E90         ; Camera top plus 1112 minus body Y.
80:D57F  16  16   STZ $1F2E         ; Clear the pending owner.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-03.md`
- `docs/parity/native-code/x1/x1-pool-f793-19.md`
- `docs/parity/native-code/x1/x1-pool-f793-18.md`
- `docs/parity/native-code/x1/x1-event-00.md`
- `docs/parity/native-code/x1/x1-event-0d.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_slimer_anchor.py`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/SlimerProjectile.cs`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `tools/parity/test_x1_slimer_goo.py`

## Open questions

- Stage 06, checkpoint zero. Use the foreground and READY sequence from test_x1_chameleon_axemax and right through visit 215. Run the reset seed store and align once on the upper corridor at (2846,591), camera (2718,512) with horizontal bounds 0 and 2816 and vertical bounds 512. Only raw input and queue consumption follow. Visit numbers count scheduler calls. The route to that starting alignment, cartridge checks, device responses, interrupts and presentation remain outside the probes.
- Use right through 333, down through 425, left through 523, right through 727 and no input through 747. The shared action and facing windows keep WRAM. Fall entry stops at $81:8526 and a separate suffix starts at $81:8542 with the CPU return stack intact. This occurs on visits 223, 268, 313, 418, 514 and 537 during the approach.
- Marker 39 enters on visit 217 and marker 40 on 239. At (2977,655) on 306 the two writes request bottom 768 and left 2816. Live bounds still equal their starting values. Descending at X 3016 admits marker 36 on 346 and markers 34 and 35 on 373. The transition starts at Y 768 on 383. Shadow coordinates progress through (1408,704), (0,1280), (256,1280) and (256,1024) on 383, 384, 401 and 417.
- At (2876,882) on 525 the next two writes request right 5376 and top 768 while live bounds remain 2816, 2816, 512 and 768. On visit 595 the camera is at (2849,768) and all four live limits match the lower corridor. The scanner claims marker 41 ($FACF) for the $03 body at (3126,929). There is no intervening repositioning between event 40 and the body.
- Map programs four through six run on visits 596, 604 and 612. The first anchor handoff occurs on 621. From there the checks compare the two shadow words against the same visit's body and camera through visit 1101, including the subsequent conditional contact windows. Background transfer contents and visible color are untested.
