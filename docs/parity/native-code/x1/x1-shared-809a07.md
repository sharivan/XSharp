# X1 — Checkpoint handoff, READY lifetime and the separate victory transition

X1 USA v1.0, $80:9A07 at headerless file offset $001A07. On the ordinary entry path, the update after camera equality installs the player, then selects a stage-specific CPU command. The next visit claims the last short slot for READY. In the special route the same slot is disabled immediately, but brightness is still scheduled. The victory path at $80:9D0E (file $001D0E) also installs a checkpoint after overshoot, but it uses a fixed command, raises brightness inline and stays under the victory dispatcher.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00D3 | 2 | Stage phase and phase-local offset or latch. | `80:9976`, `80:9989`, `80:9A03`, `80:9A05`, `80:9A34`, `80:9A62`, `80:9BA3`, `80:9D06` |
| Low WRAM | $00D7 | 2 | Target foreground Y. | `80:99E2`, `80:99ED`, `80:9CE3`, `80:9CEE` |
| Low WRAM | $1CE8 | 32 | Last short slot. Status +0, type +$0A. | `80:9A3E`, `80:9A43`, `80:9A4B`, `80:9A5B` |
| Low WRAM | $1E50 | 2 | Foreground Y. | `80:99DF`, `80:99EF`, `80:9CE0`, `80:9CF0` |
| Low WRAM | $1E6C | 2 | Previous foreground Y. | `80:99F2`, `80:9CF3` |
| Low WRAM | $1F11 | 2 | Player and weapon display selectors. | `80:9A1F`, `80:9A22`, `80:9A38` |
| Low WRAM | $1F26 | 1 | Request gate. | `80:9A66` |
| Low WRAM | $1F31 | 1 | Route-dependent gate. | `80:9A27`, `80:9D08` |
| Low WRAM | $1F3B | 1 | Pause admission blocked while nonzero. | `80:9A2A`, `80:9D0B` |
| Low WRAM | $1F7A | 1 | Stage index. | `80:9A07` |
| Low WRAM | $1F7F | 1 | Special route test. | `80:9A0D`, `80:9A46` |
| D = $1CE8 | +$0C | 1 | READY delay. | `81:F0A4`, `81:F0B0`, `81:F0B4` |
| D = $1CE8 | +$0F | 1 | Negative terminal marker. | `81:F0B7`, `81:F0B9` |
| D = $1CE8 | +$13 | 4 | Pose ticks, script cursor and group. | `81:F0A8`, `81:F0AC`, `81:F0BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Offset $00. Preload. |
| `80:997D` | `30 9A` | `80` | `80:9A30` | `80:9978` | Offset $02. READY. |
| `80:997F` | `6A 9A` | `80` | `80:9A6A` | `80:9978` | Offset $04. Active. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Offset $06. Death. |
| `80:9983` | `86 9B` | `80` | `80:9B86` | `80:9978` | Offset $08. Departure. |
| `80:9985` | `A3 9B` | `80` | `80:9BA3` | `80:9978` | Offset $0A. Victory. |
| `80:9987` | `4C 9D` | `80` | `80:9D4C` | `80:9978` | Offset $0C. Later scene. |
| `80:9BA8` | `B2 9B` | `80` | `80:9BB2` | `80:9BA5` | Offset $00. Delay setup. |
| `80:9BAA` | `C3 9B` | `80` | `80:9BC3` | `80:9BA5` | Offset $02. Countdown. |
| `80:9BAC` | `D8 9C` | `80` | `80:9CD8` | `80:9BA5` | Offset $04. Camera. |
| `80:9BAE` | `16 9D` | `80` | `80:9D16` | `80:9BA5` | Offset $06. Departure poll. |
| `80:9BB0` | `CD 9C` | `80` | `80:9CCD` | `80:9BA5` | Offset $08. Later wait. |
| `80:F3E3` | `89 F4` | `80` | `80:F489` | `80:D36F` | Short slot $0A. |
| `80:99EB` | `4C DC` | `80` | `80:DC4C` | `80:99EA` | Return via the event scan. |
| `80:99FD` | `89 E6 80` | encoded | `80:E689` | `80:99FC` | Resolve current stage and checkpoint. Write +$64 from record byte 28 and integer X and Y from words at offsets three and five. |
| `80:9A18` | `11 80 82` | encoded | `82:8011` | `80:9A17` | Apply the palette program before the changed request. |
| `80:9A2E` | `B0 87` | `80` | `80:87B0` | `80:9A2D` | Tail-call the local CPU command path. The caller already has D zero. See x1-shared-8087a2 for request handling. |
| `80:9A3C` | `85 D5` | `80` | `80:D585` | `80:9A3B` | Prepare display before claiming the slot. |
| `80:9A4F` | `BD 89` | `80` | `80:89BD` | `80:9A4E` | Both routes schedule the brightness worker at $70. |
| `80:9A54` | `5B D3` | `80` | `80:D35B` | `80:9A53` | Scan all 31 short slots, changing D. |
| `80:9A59` | `85 D5` | `80` | `80:D585` | `80:9A58` | Prepare display again. |
| `80:F48A` | `81 F0 81` | encoded | `81:F081` | `80:F489` | Call the slot handler with D unchanged. |
| `81:F0AD` | `07 8F 84` | encoded | `84:8F07` | `81:F0AC` | Select index zero. |
| `81:F0BC` | `98 83 82` | encoded | `82:8398` | `81:F0BB` | A previously negative marker releases the slot. |
| `81:F0C0` | `EA 8E 84` | encoded | `84:8EEA` | `81:F0BF` | Pose update can produce the terminal marker. |
| `81:F0C4` | `B4 80 82` | encoded | `82:80B4` | `81:F0C3` | Still submit on the update that produced the marker. |
| `80:9CEC` | `4C DC` | `80` | `80:DC4C` | `80:9CEB` | Return via event scan. |
| `80:9CFE` | `89 E6 80` | encoded | `80:E689` | `80:9CFD` | Use the same checkpoint service under player D. |
| `80:9D11` | `B0 87` | `80` | `80:87B0` | `80:9D10` | This call returns here. |
| `80:9D14` | `73 89` | `80` | `80:8973` | `80:9D13` | Enter the brightness ramp inline. It uses the original short return. No READY registration. |
| `80:9D24` | `59 E5` | `80` | `80:E559` | `80:9D23` | Translate current input. |
| `80:9D27` | `03 D2` | `80` | `80:D203` | `80:9D26` | Stage update. |
| `80:9D2A` | `85 D5` | `80` | `80:D585` | `80:9D29` | Prepare display. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:88B0` | `0308B0` | `80:9A0A` | 13 | 1 | 1 | 13 | CPU request selector for ordinary stages zero through twelve, before the optional override. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9976

Stage dispatcher in x1-checkpoint-loader. D zero, DBR $86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; Select the stage phase by even byte offset. Ordinary entry uses zero. Victory uses $0A.
```

### 80:9989

Ordinary entry.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; Nonzero local latch resumes the camera sweep.
80:998D   8   8   INC $D4
```

### 80:99D7

After resource setup in x1-checkpoint-loader.

```asm
; Source    M   X   Instruction       Interpretation
80:99D7   8   8   REP #$21
80:99D9  16   8   LDA $1E50
80:99DC  16   8   ADC #$0020
80:99DF  16   8   STA $1E50         ; Write current Y plus 32.
80:99E2  16   8   CMP $D7
80:99E4  16   8   BEQ $80:99E8      ; Equality still scans.
80:99E6  16   8   BPL $80:99ED      ; Only Z clear and N clear after the word comparison reaches the clamp.
80:99E8  16   8   SEP #$20
80:99EA   8   8   JMP $DC4C         ; Return via the event scan.
```

### 80:99ED

Overshoot.

```asm
; Source    M   X   Instruction       Interpretation
80:99ED  16   8   LDA $D7
80:99EF  16   8   STA $1E50         ; Restore target Y.
80:99F2  16   8   STA $1E6C         ; Synchronize previous Y.
80:99F5  16   8   SEP #$20
80:99F7   8   8   PHD
80:99F8   8   8   PEA $0BA8
80:99FB   8   8   PLD               ; Player D = $0BA8.
80:99FC   8   8   JSL $80E689       ; Resolve current stage and checkpoint. Write +$64 from record byte 28 and integer X and Y from words at offsets three and five.
80:9A00   8   8   PLD               ; Restore D zero.
80:9A01   8   8   LDA #$02
80:9A03   8   8   STA $D3           ; Select phase two.
80:9A05   8   8   STZ $D4           ; Reset its local latch.
```

### 80:9A07

Request at the end of overshoot.

```asm
; Source    M   X   Instruction       Interpretation
80:9A07   8   8   LDX $1F7A
80:9A0A   8   8   LDA $88B0,X       ; Read a byte for the stage number at DBR $86.
80:9A0D   8   8   LDX $1F7F
80:9A10   8   8   BEQ $80:9A2D      ; Zero route uses that byte directly.
80:9A12   8   8   REP #$10
80:9A14   8  16   LDY #$01F4        ; Special route needs Y16 for selector $01F4.
80:9A17   8  16   JSL $828011       ; Apply the palette program before the changed request.
80:9A1B   8  16   SEP #$10          ; Restore byte indexes.
80:9A1D   8   8   LDA #$04
80:9A1F   8   8   STA $1F11         ; Player and weapon HUDs receive phase four.
80:9A22   8   8   STA $1F12
80:9A25   8   8   LDA #$2D
80:9A27   8   8   STA $1F31         ; Replace A with $2D for both gate bytes.
80:9A2A   8   8   STA $1F3B
80:9A2D   8   8   JMP $87B0         ; Tail-call the local CPU command path. The caller already has D zero. See x1-shared-8087a2 for request handling.
```

### 80:9A30

First READY phase visit, from x1-pool-f3cf-0a.

```asm
; Source    M   X   Instruction       Interpretation
80:9A30   8   8   LDX $D4
80:9A32   8   8   BNE $80:9A51      ; Resume existing slot only on later visits.
80:9A34   8   8   INC $D4           ; Set the local latch.
80:9A36   8   8   LDA #$04
80:9A38   8   8   STA $1F12
80:9A3B   8   8   JSR $D585         ; Prepare display before claiming the slot.
80:9A3E   8   8   INC $1CE8         ; Increment status in place, no free search.
80:9A41   8   8   LDA #$0A
80:9A43   8   8   STA $1CF2         ; Short slot ID $0A.
80:9A46   8   8   LDA $1F7F
80:9A49   8   8   BEQ $80:9A4E      ; Ordinary route keeps the status.
80:9A4B   8   8   STZ $1CE8         ; Special route clears status immediately. ID survives.
80:9A4E   8   8   JMP $89BD         ; Both routes schedule the brightness worker at $70.
```

### 80:9A51

Later visit.

```asm
; Source    M   X   Instruction       Interpretation
80:9A51   8   8   PHP
80:9A52   8   8   PHD
80:9A53   8   8   JSR $D35B         ; Scan all 31 short slots, changing D.
80:9A56   8   8   PLD               ; Recover global D.
80:9A57   8   8   PLP               ; Restore P.
```

### 80:9A58

After scan.

```asm
; Source    M   X   Instruction       Interpretation
80:9A58   8   8   JSR $D585         ; Prepare display again.
80:9A5B   8   8   LDA $1CE8
80:9A5E   8   8   BNE $80:9A69      ; Wait on this exact slot after the update.
80:9A60   8   8   LDA #$04
80:9A62   8   8   STA $D3           ; When status clears, select phase four.
80:9A64   8   8   STZ $D4           ; Reset the next local latch.
80:9A66   8   8   INC $1F26         ; Increment the CPU request gate. N and Z from this byte on transition.
80:9A69   8   8   RTS
```

### 80:D35B

Existing x1-pool-f3cf-0a slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; D = $1928 plus slot number times 32.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive slots.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear previous submission bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Type $0A maps to the bridge at $F489.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; Stop before $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:F489

READY bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F489   8   8   JSL $81F081       ; Call the slot handler with D unchanged.
80:F48D   8   8   RTS
```

### 81:F081

READY setup in x1-pool-f3cf-0a.

```asm
; Source    M   X   Instruction       Interpretation
81:F081   8   8   LDA $01
81:F083   8   8   BNE $81:F0B0      ; An initialized actor skips setup.
81:F085   8   8   INC $01
81:F087   8   8   STZ $18
81:F089   8   8   LDA #$32
81:F08B   8   8   STA $11           ; Store $32.
81:F08D   8   8   REP #$21
81:F08F  16   8   LDA $1E4D
81:F092  16   8   ADC #$0080
81:F095  16   8   STA $05           ; Position at current camera X plus 128.
81:F097  16   8   LDA $1E50
81:F09A  16   8   CLC
81:F09B  16   8   ADC #$0070
81:F09E  16   8   STA $08           ; Position at current camera Y plus 112.
81:F0A0  16   8   SEP #$20
81:F0A2   8   8   LDA #$20
81:F0A4   8   8   STA $0C           ; Delay 32.
81:F0A6   8   8   LDA #$19
81:F0A8   8   8   STA $16           ; Pose group $19.
81:F0AA   8   8   LDA #$00
81:F0AC   8   8   JML $848F07       ; Select index zero.
```

### 81:F0B0

Later visits.

```asm
; Source    M   X   Instruction       Interpretation
81:F0B0   8   8   LDA $0C
81:F0B2   8   8   BEQ $81:F0B7      ; Only an old zero tests the marker.
81:F0B4   8   8   DEC $0C           ; Count to zero without a pose advance.
81:F0B6   8   8   RTL
```

### 81:F0B7

Terminal gate.

```asm
; Source    M   X   Instruction       Interpretation
81:F0B7   8   8   LDA $0F
81:F0B9   8   8   BPL $81:F0BF      ; Nonnegative advances the pose.
81:F0BB   8   8   JML $828398       ; A previously negative marker releases the slot.
```

### 81:F0BF

Advance and present.

```asm
; Source    M   X   Instruction       Interpretation
81:F0BF   8   8   JSL $848EEA       ; Pose update can produce the terminal marker.
81:F0C3   8   8   JML $8280B4       ; Still submit on the update that produced the marker.
```

### 80:9BA3

Victory dispatcher in x1-boss-victory.

```asm
; Source    M   X   Instruction       Interpretation
80:9BA3   8   8   LDX $D4
80:9BA5   8   8   JMP ($9BA8,X)     ; Use $D4 as an even byte offset.
```

### 80:9CD8

Stage nine and checkpoint three, prepared by x1-boss-victory.

```asm
; Source    M   X   Instruction       Interpretation
80:9CD8   8   8   REP #$21
80:9CDA  16   8   LDA $1E50
80:9CDD  16   8   ADC #$0020
80:9CE0  16   8   STA $1E50         ; Same 32-pixel increment.
80:9CE3  16   8   CMP $D7
80:9CE5  16   8   BEQ $80:9CE9      ; Still scan at equality.
80:9CE7  16   8   BPL $80:9CEE      ; N clear after excluding equality clamps.
80:9CE9  16   8   SEP #$20
80:9CEB   8   8   JMP $DC4C         ; Return via event scan.
```

### 80:9CEE

Different overshoot continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:9CEE  16   8   LDA $D7
80:9CF0  16   8   STA $1E50
80:9CF3  16   8   STA $1E6C         ; Synchronize both Y words.
80:9CF6  16   8   SEP #$20
80:9CF8   8   8   PHD
80:9CF9   8   8   PEA $0BA8
80:9CFC   8   8   PLD
80:9CFD   8   8   JSL $80E689       ; Use the same checkpoint service under player D.
80:9D01   8   8   PLD               ; Restore caller D.
80:9D02   8   8   SEP #$20
80:9D04   8   8   LDA #$06
80:9D06   8   8   STA $D4           ; Set nested state six. Leave $D3 at $0A.
80:9D08   8   8   STA $1F31         ; Publish six to both gate bytes.
80:9D0B   8   8   STA $1F3B
80:9D0E   8   8   LDA #$25          ; Issue fixed CPU command $25.
80:9D10   8   8   JSR $87B0         ; This call returns here.
80:9D13   8   8   JMP $8973         ; Enter the brightness ramp inline. It uses the original short return. No READY registration.
```

### 80:9D16

Next victory visit in x1-boss-victory.

```asm
; Source    M   X   Instruction       Interpretation
80:9D16   8   8   INC $0B9C
80:9D19   8   8   LDA #$00
80:9D1B   8   8   STA $1E68         ; Set both bytes of $1E68 to form $0500.
80:9D1E   8   8   LDA #$05
80:9D20   8   8   STA $1E69
80:9D23   8   8   JSR $E559         ; Translate current input.
80:9D26   8   8   JSR $D203         ; Stage update.
80:9D29   8   8   JSR $D585         ; Prepare display.
80:9D2C   8   8   LDA $1F23
80:9D2F   8   8   BPL $80:9D4B      ; Wait for negative departure latch.
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0a.md`
- `docs/parity/native-code/x1/x1-shared-8090c3.md`
- `docs/parity/native-code/x1/x1-shared-809e36.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `XSharp/Engine/Demos/X1StageOpening.cs`
- `XSharp/Engine/Demos/StageReadySequence.cs`
- `XSharp.Tests/X1StageOpeningTests.cs`
- `tools/parity/test_x1_bank80_scenes.py`

## Open questions

- Regression case. Check all 44 checkpoint records through the placement and CPU request boundary. For stage zero sweep the eight 32-pixel steps, then overshoot. Track 164 consecutive occupied READY intervals including the allocation and terminal marker. The next update releases the slot. Compare special stage zero point three, where status is already zero after allocation, with victory stage nine point three, which bypasses allocation completely.
- X1StageOpening and StageReadySequence agree on 164 occupied intervals, the delay, all pose cursor and tick pairs, and the final single terminal interval. StageReadySequence cites $81:F091 for release. In this revision $F091 lies inside the operand of LDA at $F08F. The actual long jump to release is $81:F0BB. X1StageOpening.LoadingIntro deliberately restricts admission. Its timing should not be generalized to the two special branches.
- The probe runs actual slot and display logic with the other actors absent. It stops before the ordinary CPU command service, substitutes the victory request and wait, and does not advance other scheduler slots. This checks controller visits and ordering independently of video timing. Other titles' shared sequence parameters require separate ROM confirmation.
