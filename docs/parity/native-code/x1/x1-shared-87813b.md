# X1 — Modal figure slots, cursor acquisition and the 39-visit idle animation

X1 USA v1.0, $87:813B at headerless file offset $03813B. The pass ascends through twelve $30-byte records while assigning logical cells eleven through zero. A selected idle figure starts immediately without a random call. An unselected one needs two successful draws. The cursor is tested again at the first end marker. This permits a selection change during the animation. The output modal seeds a position outside the grid, whereas the editor can hold a figure selected.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Figure D=$1628+48*slot | +$01 | 1 | Phase 0, 2, 4, 6 or 8. | `87:815C`, `87:8174`, `87:81DE`, `87:81F6`, `87:8201`, `87:8215`, `87:8228` |
| Figure D=$1628+48*slot | +$05 | 2 | Integer X. | `87:81AA`, `87:81AC` |
| Figure D=$1628+48*slot | +$08 | 2 | Integer Y. | `87:81BC`, `87:81BE` |
| Figure D=$1628+48*slot | +$0B | 1 | Logical index descending from 11 to zero. | `87:8170`, `87:818E`, `87:8233` |
| Figure D=$1628+48*slot | +$0F | 1 | Script end flag tested after ticking. | `87:81E5`, `87:821C` |
| Figure D=$1628+48*slot | +$11 | 1 | Random facing in bit six. | `87:817E`, `87:8182` |
| Figure D=$1628+48*slot | +$16 | 1 | Group $4D. | `87:8186` |
| Figure D=$1628+48*slot | +$1C | 1 | Temporary 16 times column or row. | `87:81A1`, `87:81A5`, `87:81B3`, `87:81B7` |
| Low WRAM | $00A7 | 2 | Held input bytes. | `80:F074`, `80:F07B` |
| Low WRAM | $1E48 | 2 | Active and phase. | `80:EFDC`, `80:EFE1`, `80:F011`, `80:F01B`, `80:F071`, `80:F084`, `80:F09D` |
| Low WRAM | $1E4C | 1 | Column. | `80:F017`, `87:8230` |
| Low WRAM | $1E4F | 1 | Row. | `80:F015`, `87:822B` |
| Group $4D at $AF:C525 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:C52F. Initial duration 18, marker $80 and image $00. | `87:818A`, `87:81D8`, `87:81F0`, `87:81FB` |
| Group $4D at $AF:C525 | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:C534. Initial duration 4, marker $00 and image $00. | `87:818A`, `87:81D8`, `87:81F0`, `87:81FB` |
| Group $4D at $AF:C525 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:C54E. Initial duration 4, marker $04 and image $02. | `87:818A`, `87:81D8`, `87:81F0`, `87:81FB` |
| Group $4D at $AF:C525 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:C55C. Initial duration 5, marker $04 and image $02. | `87:818A`, `87:81D8`, `87:81F0`, `87:81FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F006` | `0E F0` | `80` | `80:F00E` | `80:EFDE` | Offset $00. Output setup. |
| `80:F008` | `63 F0` | `80` | `80:F063` | `80:EFDE` | Offset $02. Fade in. |
| `80:F00A` | `74 F0` | `80` | `80:F074` | `80:EFDE` | Offset $04. Confirm. |
| `80:F00C` | `87 F0` | `80` | `80:F087` | `80:EFDE` | Offset $06. Fade out. |
| `87:8166` | `70 81` | `87` | `87:8170` | `87:815E` | Offset $00. Initialize. |
| `87:8168` | `C1 81` | `87` | `87:81C1` | `87:815E` | Offset $02. Wait. |
| `87:816A` | `E1 81` | `87` | `87:81E1` | `87:815E` | Offset $04. Enter. |
| `87:816C` | `04 82` | `87` | `87:8204` | `87:815E` | Offset $06. Hold. |
| `87:816E` | `18 82` | `87` | `87:8218` | `87:815E` | Offset $08. Return. |
| `80:9C07` | `D4 EF` | `80` | `80:EFD4` | `80:9C06` | Otherwise enter the same display path as life exhaustion. |
| `80:9DA6` | `D4 EF` | `80` | `80:EFD4` | `80:9DA5` | Output modal before replenishing spare lives. |
| `80:EFEA` | `3B 81 87` | encoded | `87:813B` | `80:EFE9` | Figures first. |
| `80:EFEE` | `00 80 87` | encoded | `87:8000` | `80:EFED` | Digits second. No editor cursor. |
| `80:EFF2` | `85 D5` | `80` | `80:D585` | `80:EFF1` | Consume presentation queues. |
| `80:EFF5` | `00 81` | `80` | `80:8100` | `80:EFF4` | Yield. |
| `80:F00F` | `55 DB` | `80` | `80:DB55` | `80:F00E` | Clear transient storage. |
| `80:F06C` | `73 89` | `80` | `80:8973` | `80:F06B` | Raise brightness through a yielding service. |
| `80:F08A` | `73 88` | `80` | `80:8873` | `80:F089` | Issue the fixed CPU command with Y four. |
| `80:F092` | `95 89` | `80` | `80:8995` | `80:F091` | Fade out. |
| `80:F09A` | `00 81` | `80` | `80:8100` | `80:F099` | Yield before clearing mode state. |
| `87:8149` | `5C 81` | `87` | `87:815C` | `87:8148` | Update this figure. |
| `87:8162` | `B4 80 82` | encoded | `82:80B4` | `87:8161` | Always attempt presentation after the phase returns. |
| `87:817B` | `86 90 84` | encoded | `84:9086` | `87:817A` | One random draw per new slot. |
| `87:818B` | `07 8F 84` | encoded | `84:8F07` | `87:818A` | Idle selector zero. |
| `87:81C2` | `2B 82` | `87` | `87:822B` | `87:81C1` | Compare with cursor. |
| `87:81C7` | `86 90 84` | encoded | `84:9086` | `87:81C6` | First draw. |
| `87:81CF` | `86 90 84` | encoded | `84:9086` | `87:81CE` | Second draw only on equality. |
| `87:81D9` | `07 8F 84` | encoded | `84:8F07` | `87:81D8` | Start selector one. |
| `87:81E2` | `EA 8E 84` | encoded | `84:8EEA` | `87:81E1` | Tick before checking sign. |
| `87:81EA` | `2B 82` | `87` | `87:822B` | `87:81E9` | Recheck the cursor when a negative marker is published. |
| `87:81F1` | `07 8F 84` | encoded | `84:8F07` | `87:81F0` | Still selected. Start selector two. |
| `87:81FC` | `07 8F 84` | encoded | `84:8F07` | `87:81FB` | Start selector three. |
| `87:8205` | `EA 8E 84` | encoded | `84:8EEA` | `87:8204` | Tick while selected. No marker gate. |
| `87:8209` | `2B 82` | `87` | `87:822B` | `87:8208` | Compare with cursor after ticking. |
| `87:8210` | `07 8F 84` | encoded | `84:8F07` | `87:820F` | On loss start selector three. |
| `87:8219` | `EA 8E 84` | encoded | `84:8EEA` | `87:8218` | Always tick. |
| `87:8223` | `07 8F 84` | encoded | `84:8F07` | `87:8222` | Start selector zero. |
| `AF:A0E7` | `25 C5 AF` | encoded | `AF:C525` | `87:818A` | Group $4D. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9BFF

Victory caller in x1-boss-victory.

```asm
; Source    M   X   Instruction       Interpretation
80:9BFF   8   8   LDA $1F7B
80:9C02   8   8   CMP #$04
80:9C04   8   8   BEQ $80:9C09      ; Fortress progress four skips the output modal.
80:9C06   8   8   JSR $EFD4         ; Otherwise enter the same display path as life exhaustion.
```

### 80:9DA5

Exhaustion caller from x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:9DA5   8   8   JSR $EFD4         ; Output modal before replenishing spare lives.
```

### 80:EFD4

Output controller in x1-life-cycle.

```asm
; Source    M   X   Instruction       Interpretation
80:EFD4   8   8   PHP
80:EFD5   8   8   PHD
80:EFD6   8   8   SEP #$30
80:EFD8   8   8   PEA $1E48
80:EFDB   8   8   PLD               ; Mode D=$1E48.
80:EFDC   8   8   LDX $01
80:EFDE   8   8   JSR ($F006,X)     ; Phase offset in program bank $80.
80:EFE1   8   8   LDA $00
80:EFE3   8   8   BEQ $80:EFF9      ; Exit only on zero active byte, regardless of the new phase.
80:EFE5   8   8   PEA $0000
80:EFE8   8   8   PLD               ; D zero for the output calls. The editor at $80:EEAF enters with D=$1E48.
80:EFE9   8   8   JSL $87813B       ; Figures first.
80:EFED   8   8   JSL $878000       ; Digits second. No editor cursor.
80:EFF1   8   8   JSR $D585         ; Consume presentation queues.
80:EFF4   8   8   JSR $8100         ; Yield.
80:EFF7   8   8   BRA $80:EFD6
```

### 80:F00E

Output setup prefix only.

```asm
; Source    M   X   Instruction       Interpretation
80:F00E   8   8   JSR $DB55         ; Clear transient storage.
80:F011   8   8   INC $00           ; Set active.
80:F013   8   8   LDA #$03
80:F015   8   8   STA $07
80:F017   8   8   STA $04           ; Row and column both three, outside the figure grid.
80:F019   8   8   LDA #$02
80:F01B   8   8   STA $01           ; Next phase two.
80:F01D   8   8   LDA #$04
80:F01F   8   8   STA $1F12
80:F022   8   8   STA $1F11
```

### 80:F063

Output phase two.

```asm
; Source    M   X   Instruction       Interpretation
80:F063   8   8   PHD
80:F064   8   8   PEA $0000
80:F067   8   8   PLD
80:F068   8   8   STZ $00B3
80:F06B   8   8   JSR $8973         ; Raise brightness through a yielding service.
80:F06E   8   8   PLD
80:F06F   8   8   LDA #$04
80:F071   8   8   STA $01           ; Select phase four without sampling input yet.
80:F073   8   8   RTS
```

### 80:F074

Output phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:F074   8   8   LDA $00A8
80:F077   8   8   AND #$D0          ; Any held $D0 bit at $A8.
80:F079   8   8   BNE $80:F082
80:F07B   8   8   LDA $00A7
80:F07E   8   8   AND #$C0          ; Or $C0 at $A7.
80:F080   8   8   BEQ $80:F086
80:F082   8   8   LDA #$06
80:F084   8   8   STA $01           ; Select six. The figure and digit passes still run on confirmation.
80:F086   8   8   RTS
```

### 80:F087

Output phase six.

```asm
; Source    M   X   Instruction       Interpretation
80:F087   8   8   LDY #$04
80:F089   8   8   JSR $8873         ; Issue the fixed CPU command with Y four.
80:F08C   8   8   PHD
80:F08D   8   8   PEA $0000
80:F090   8   8   PLD
80:F091   8   8   JSR $8995         ; Fade out.
80:F094   8   8   LDA #$07
80:F096   8   8   TSB $00A2
80:F099   8   8   JSR $8100         ; Yield before clearing mode state.
80:F09C   8   8   PLD
80:F09D   8   8   STZ $00           ; Clear active, preventing another figure pass.
80:F09F   8   8   STZ $01
80:F0A1   8   8   STZ $02
80:F0A3   8   8   STZ $03
80:F0A5   8   8   RTS
```

### 87:813B

Figure pass. Both callers use DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
87:813B   8   8   PHP
87:813C   8   8   PHD
87:813D   8   8   SEP #$30
87:813F   8   8   PEA $1628         ; First record is $1628.
87:8142   8   8   PLD
87:8143   8   8   LDY #$0B          ; Logical cell eleven.
87:8145   8   8   SEP #$30
87:8147   8   8   PHY               ; Preserve one byte across update and submission.
87:8148   8   8   JSR $815C         ; Update this figure.
87:814B   8   8   SEP #$30          ; Force byte indices before popping.
87:814D   8   8   PLY
87:814E   8   8   REP #$20
87:8150  16   8   TDC
87:8151  16   8   CLC
87:8152  16   8   ADC #$0030        ; Advance the physical record by 48 bytes.
87:8155  16   8   TCD
87:8156  16   8   DEY
87:8157  16   8   BPL $87:8145      ; Reverse logical order independently of physical traversal.
87:8159  16   8   PLD
87:815A  16   8   PLP               ; Restore caller flags and widths after restoring D.
```

### 87:815B

Return.

```asm
; Source    M   X   Instruction       Interpretation
87:815B   8   8   RTL               ; RTL with A=$1868 and Y=$FF. X scratch. Caller D, P and DBR survive.
```

### 87:815C

Single figure.

```asm
; Source    M   X   Instruction       Interpretation
87:815C   8   8   LDX $01
87:815E   8   8   JSR ($8166,X)     ; Even byte phase, without range checking.
87:8161   8   8   JSL $8280B4       ; Always attempt presentation after the phase returns.
87:8165   8   8   RTS
```

### 87:8170

Phase zero. No occupancy test.

```asm
; Source    M   X   Instruction       Interpretation
87:8170   8   8   STY $0B           ; Store the descending logical index.
87:8172   8   8   LDA #$02
87:8174   8   8   STA $01           ; Select phase two.
87:8176   8   8   LDA #$30
87:8178   8   8   STA $18
87:817A   8   8   JSL $849086       ; One random draw per new slot.
87:817E   8   8   AND #$40
87:8180   8   8   ORA #$38
87:8182   8   8   STA $11           ; Attributes $38 or $78.
87:8184   8   8   LDA #$4D
87:8186   8   8   STA $16           ; Group $4D.
87:8188   8   8   LDA #$00
87:818A   8   8   JSL $848F07       ; Idle selector zero.
87:818E   8   8   LDA $0B
87:8190   8   8   LDY #$00
87:8192   8   8   SEC
87:8193   8   8   SBC #$04          ; Count complete rows of four in Y.
87:8195   8   8   BCC $87:819A
87:8197   8   8   INY
87:8198   8   8   BRA $87:8192
```

### 87:819A

Initial position.

```asm
; Source    M   X   Instruction       Interpretation
87:819A   8   8   CLC
87:819B   8   8   ADC #$04          ; Column remainder.
87:819D   8   8   ASL A
87:819E   8   8   ASL A
87:819F   8   8   ASL A
87:81A0   8   8   ASL A
87:81A1   8   8   STA $1C
87:81A3   8   8   ASL A
87:81A4   8   8   CLC
87:81A5   8   8   ADC $1C
87:81A7   8   8   CLC
87:81A8   8   8   ADC #$3C
87:81AA   8   8   STA $05           ; X = 60 plus 48 times column.
87:81AC   8   8   STZ $06
87:81AE   8   8   TYA
87:81AF   8   8   ASL A
87:81B0   8   8   ASL A
87:81B1   8   8   ASL A
87:81B2   8   8   ASL A
87:81B3   8   8   STA $1C
87:81B5   8   8   ASL A
87:81B6   8   8   CLC
87:81B7   8   8   ADC $1C
87:81B9   8   8   CLC
87:81BA   8   8   ADC #$37
87:81BC   8   8   STA $08           ; Y = 55 plus 48 times row.
87:81BE   8   8   STZ $09
87:81C0   8   8   RTS
```

### 87:81C1

Phase two, waiting. No tick.

```asm
; Source    M   X   Instruction       Interpretation
87:81C1   8   8   JSR $822B         ; Compare with cursor.
87:81C4   8   8   BEQ $87:81D6      ; A match bypasses both draws.
87:81C6   8   8   JSL $849086       ; First draw.
87:81CA   8   8   CMP #$3A          ; Require low byte $3A.
87:81CC   8   8   BNE $87:81E0
87:81CE   8   8   JSL $849086       ; Second draw only on equality.
87:81D2   8   8   AND #$03          ; Accept if its bottom two bits are clear.
87:81D4   8   8   BNE $87:81E0
87:81D6   8   8   LDA #$01
87:81D8   8   8   JSL $848F07       ; Start selector one.
87:81DC   8   8   LDA #$04
87:81DE   8   8   STA $01           ; Select phase four.
87:81E0   8   8   RTS
```

### 87:81E1

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
87:81E1   8   8   JSL $848EEA       ; Tick before checking sign.
87:81E5   8   8   LDA $0F
87:81E7   8   8   BPL $87:8203      ; Return while nonnegative.
87:81E9   8   8   JSR $822B         ; Recheck the cursor when a negative marker is published.
87:81EC   8   8   BNE $87:81F9
87:81EE   8   8   LDA #$02
87:81F0   8   8   JSL $848F07       ; Still selected. Start selector two.
87:81F4   8   8   LDA #$06
87:81F6   8   8   STA $01           ; Hold at phase six.
87:81F8   8   8   RTS
```

### 87:81F9

No longer selected.

```asm
; Source    M   X   Instruction       Interpretation
87:81F9   8   8   LDA #$03
87:81FB   8   8   JSL $848F07       ; Start selector three.
87:81FF   8   8   LDA #$08
87:8201   8   8   STA $01           ; Return via phase eight.
87:8203   8   8   RTS
```

### 87:8204

Phase six.

```asm
; Source    M   X   Instruction       Interpretation
87:8204   8   8   JSL $848EEA       ; Tick while selected. No marker gate.
87:8208   8   8   JSR $822B         ; Compare with cursor after ticking.
87:820B   8   8   BEQ $87:8217
87:820D   8   8   LDA #$03
87:820F   8   8   JSL $848F07       ; On loss start selector three.
87:8213   8   8   LDA #$08
87:8215   8   8   STA $01           ; Set phase eight.
87:8217   8   8   RTS
```

### 87:8218

Phase eight.

```asm
; Source    M   X   Instruction       Interpretation
87:8218   8   8   JSL $848EEA       ; Always tick.
87:821C   8   8   LDA $0F
87:821E   8   8   BPL $87:822A      ; Wait for negative marker, ignoring cursor changes.
87:8220   8   8   LDA #$00
87:8222   8   8   JSL $848F07       ; Start selector zero.
87:8226   8   8   LDA #$02
87:8228   8   8   STA $01           ; Return to phase two. Earliest new draw is next visit.
87:822A   8   8   RTS
```

### 87:822B

Cursor test.

```asm
; Source    M   X   Instruction       Interpretation
87:822B   8   8   LDA $1E4F
87:822E   8   8   ASL A
87:822F   8   8   ASL A             ; Second ASL leaves carry clear for legal rows zero through three.
87:8230   8   8   ADC $1E4C         ; Four times row plus column.
87:8233   8   8   CMP $0B           ; Z indicates selection. C is the unsigned comparison result.
87:8235   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp.Tests/X1PasswordScreenTests.cs`
- `tools/parity/native_notes/x1-shared-878000.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Seed $0BA6 with $76FF before initialization. Twelve draws leave $3B1E. On an unselected trigger count the trigger visit as one. Selector one reaches its negative marker on visit 28 and changes immediately to three. Return to idle on visit 40. Move onto that cell just before visit 28 and verify the hold instead, then leave during phase six.
- X1PasswordScreen.Advance iterates descending, uses the same bit-six flip and conditional second draw, and resets after 39 active animation ticks. That matches the unselected output case. Its comments and X1PasswordScreenTests refer to USA Rev 1. The tests here bind the project's distinct revision-zero addresses and do not infer identical scheduling across revisions.
- These are instruction counts and service visits. Confirm fade yields and queue consumption against an interrupt trace before comparing absolute frame numbers. The input fixture supplies existing modal state. Persistent data, rendering and other titles' menu timing remain outside this measurement.
