# X1 — First post-Sigma record, equipment transfer and the enclosing scene clock

X1 USA v1.0, $80:A1CA at headerless file offset $0021CA. After all eight progress bits and fortress state four select $80:9C8F, the modal dispatcher runs the record at $1428 first among five companions. The record starts at (160,0), advances eight pixels down and attempts submission on each of ten visits. On the tenth movement it queues five equipment-dependent rows. After a separate 30-visit delay, 64 admitted clock values move horizontal scroll by minus one each. The global controller independently waits for a text task before the stage-zero handoff. The paired scene and checkpoint test observes the stage-zero handoff through the first special player action. It starts independently at $80:9C09 after the earlier departure boundary.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1428 | +$01 | 1 | Even local phase 0, 2, 4, 6, 8. | `80:A1CE`, `80:A1DF`, `80:A221`, `80:A239`, `80:A254` |
| D = $1428 | +$05 | 2 | Integer X, fixed at 160. | `80:A1F9` |
| D = $1428 | +$07 | 3 | Vertical 16.8 position, fractional byte first. | `80:A1F4`, `80:A217` |
| D = $1428 | +$10 | 1 | Staging displacement selector. | `80:A1E9`, `80:A208` |
| D = $1428 | +$16 | 1 | Pose group zero. | `80:A1EB`, `80:A204` |
| D = $1428 | +$1C | 2 | Vertical 8.8 speed subtracted each move. | `80:A1FE`, `80:A217` |
| D = $1428 | +$1E | 1 | 30-visit delay. | `80:A225`, `80:A22F` |
| D = $1428 | +$1F | 1 | Motion count ten and later accepted scroll count 64. | `80:A20E`, `80:A21B`, `80:A235`, `80:A24E` |
| D = $1428 | +$31 | 2 | Image directory in bank $85. | `80:A1F2`, `80:A208` |
| Low WRAM | $1E48 | 2 | Scene activity and even phase. The low byte controls looping after the display pass. | `80:A064`, `80:A0A2`, `80:A0A6`, `80:A1BF` |
| Low WRAM | $1E58 | 2 | Scene countdown, word 720 then only the low byte for the later waits. | `80:A0FC`, `80:A165`, `80:A1A0` |
| Low WRAM | $0060 | 1 | Worker status. Zero releases the modal dispatcher. | `80:A1BA`, `80:A1BF` |
| Low WRAM | $0B9C | 1 | Separate stage clock incremented during the final wait. | `80:A1B7` |
| Low WRAM | $0B9B | 1 | Scheduler counter gates horizontal scrolling separately from the outer channel sequence. | `80:A23C` |
| Low WRAM | $00B4 | 2 | Horizontal scroll shadow. Decremented modulo 65536. | `80:A245`, `80:A249` |
| Low WRAM | $1F99 | 1 | Raw X1 equipment flags. Native mask $05 is helmet and body. | `80:A472`, `80:A475` |
| Low WRAM | $0000 | 6 | Three word scratch locations for source, destination and row count. | `80:A491`, `80:A497`, `80:A49D` |
| Low WRAM | $00A3 | 1 | Exclusive byte offset of transfer list at $0500. | `80:A4A0`, `80:A4DB` |
| Low WRAM | $0500 + X | 8 | Control $80, destination word, byte count, source word and bank $86. | `80:A4C9`, `80:A4A8`, `80:A4B5`, `80:A4BB`, `80:A4CE` |
| Group $00 at $AF:A210 | +$008E | 2 | Selector $47. Add the word to the group base for $AF:A345. Initial duration 255, marker $80 and image $3C. | `80:A204` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A08B` | `99 A0` | `80` | `80:A099` | `80:A04B` | Offset $00. Clear and stage. |
| `80:A08D` | `01 A1` | `80` | `80:A101` | `80:A04B` | Offset $02. Wait 720. |
| `80:A08F` | `3A A1` | `80` | `80:A13A` | `80:A04B` | Offset $04. Update HDMA. |
| `80:A091` | `65 A1` | `80` | `80:A165` | `80:A04B` | Offset $06. Reduce fixed color. |
| `80:A093` | `8D A1` | `80` | `80:A18D` | `80:A04B` | Offset $08. Wait 60. |
| `80:A095` | `A0 A1` | `80` | `80:A1A0` | `80:A04B` | Offset $0A. Wait 60 and start text. |
| `80:A097` | `B7 A1` | `80` | `80:A1B7` | `80:A04B` | Offset $0C. Wait for release. |
| `80:A1D3` | `DD A1` | `80` | `80:A1DD` | `80:A1D0` | Offset $00. Setup. |
| `80:A1D5` | `17 A2` | `80` | `80:A217` | `80:A1D0` | Offset $02. Move and submit. |
| `80:A1D7` | `2F A2` | `80` | `80:A22F` | `80:A1D0` | Offset $04. Delay. |
| `80:A1D9` | `3C A2` | `80` | `80:A23C` | `80:A1D0` | Offset $06. Clocked scroll. |
| `80:A1DB` | `57 A2` | `80` | `80:A257` | `80:A1D0` | Offset $08. Idle. |
| `80:9C90` | `3E A0` | `80` | `80:A03E` | `80:9C8F` | Enclosing modal task. |
| `80:A04F` | `CA A1` | `80` | `80:A1CA` | `80:A04E` | First companion. |
| `80:A052` | `58 A2` | `80` | `80:A258` | `80:A051` | Moving record. |
| `80:A055` | `CD A2` | `80` | `80:A2CD` | `80:A054` | Small record pass. |
| `80:A058` | `71 A3` | `80` | `80:A371` | `80:A057` | Follower. |
| `80:A05B` | `41 A4` | `80` | `80:A441` | `80:A05A` | Fixed record. |
| `80:A062` | `85 D5` | `80` | `80:D585` | `80:A061` | Consume the pointer lists. |
| `80:A1A7` | `EE E9 80` | encoded | `80:E9EE` | `80:A1A6` | Text registration. |
| `80:A205` | `07 8F 84` | encoded | `84:8F07` | `80:A204` | Pose selection. |
| `80:A209` | `CA 8F 84` | encoded | `84:8FCA` | `80:A208` | Queue the image. |
| `80:A218` | `5D 82 82` | encoded | `82:825D` | `80:A217` | Move vertically. |
| `80:A228` | `72 A4` | `80` | `80:A472` | `80:A227` | Equipment transfer. |
| `80:A22B` | `B4 80 82` | encoded | `82:80B4` | `80:A22A` | Standard view test. |
| `80:A1F0` | `97 A5` | `85` | `85:A597` | `80:A1EF` | Image directory. Add the word at offset $78 for the image $3C list at $85:A7F0. |
| `80:A48F` | `E8 88` | `86` | `86:88E8` | `80:A48E` | First of four 40-byte sources. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `80:A204` | Group $00. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9C13

Existing eight-bit completion test has succeeded. x1-actor-65 identifies the producer of fortress value four at $88:CE6D.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04          ; Only value four takes this route.
80:9C18   8   8   BNE $80:9C1D
80:9C1A   8   8   JMP $9C8F         ; Enter the special scene continuation.
```

### 80:9C8F

The stage-zero redirect takes place after the modal call.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E         ; Wait here for the whole scene.
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F         ; Route byte one.
80:9C97   8   8   STZ $1F7A         ; Select stage zero.
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; Outer mode two, phase $16.
80:9CA2   8   8   RTS
```

### 80:A045

One iteration in x1-shared-80891b. DBR $86, M8/X8. Each companion installs its own D.

```asm
; Source    M   X   Instruction       Interpretation
80:A045   8   8   PEA $1E48
80:A048   8   8   PLD               ; D = $1E48 for the enclosing phase.
80:A049   8   8   LDX $01
80:A04B   8   8   JSR ($A08B,X)     ; Dispatch first, including on the pass that eventually clears +$00.
80:A04E   8   8   JSR $A1CA         ; Replace D with $1428.
80:A051   8   8   JSR $A258         ; Replace D with $0E68.
80:A054   8   8   JSR $A2CD         ; Scan the small records after possible creation.
80:A057   8   8   JSR $A371         ; Update the linked record at $0EA8.
80:A05A   8   8   JSR $A441         ; Submit the fixed record at $0EE8 last.
80:A05D   8   8   PEA $0000
80:A060   8   8   PLD               ; D zero for presentation.
80:A061   8   8   JSR $D585
80:A064   8   8   LDA $1E48
80:A067   8   8   BEQ $80:A06E      ; The companions and display still ran on the terminating pass.
80:A069   8   8   JSR $8100         ; Only an active scene yields here.
80:A06C   8   8   BRA $80:A045
```

### 80:A099

Outer phase zero. This completes the setup after the three resets reviewed in x1-shared-80891b.

```asm
; Source    M   X   Instruction       Interpretation
80:A099   8   8   JSR $DB55         ; Clear transient records, including the five companions' work areas.
80:A09C   8   8   JSR $8BCB
80:A09F   8   8   JSR $891B
80:A0A2   8   8   INC $00           ; Mark the scene active after the clear.
80:A0A4   8   8   LDA #$02
80:A0A6   8   8   STA $01           ; Select phase two.
80:A0A8   8   8   LDA #$04
80:A0AA   8   8   STA $1F12
80:A0AD   8   8   STA $1F11
80:A0B0   8   8   PHD
80:A0B1   8   8   PEA $0000
80:A0B4   8   8   PLD               ; D zero for the staging sequences.
80:A0B5   8   8   LDY #$6A
80:A0B7   8   8   JSR $B301         ; Load byte selectors $6A, $6C, $6E, $70 with one explicit wait after each.
80:A0BA   8   8   JSR $8100
80:A0BD   8   8   LDY #$6C
80:A0BF   8   8   JSR $B301
80:A0C2   8   8   JSR $8100
80:A0C5   8   8   LDY #$6E
80:A0C7   8   8   JSR $B301
80:A0CA   8   8   JSR $8100
80:A0CD   8   8   LDY #$70
80:A0CF   8   8   JSR $B301
80:A0D2   8   8   JSR $8100
80:A0D5   8   8   REP #$10          ; Widen indexes before the next pair of selectors.
80:A0D7   8  16   LDY #$01F6
80:A0DA   8  16   JSL $828011
80:A0DE   8  16   LDX #$0040
80:A0E1   8  16   LDY #$01F2
80:A0E4   8  16   JSL $828000       ; Add displacement $40 in colors.
80:A0E8   8  16   LDY #$0000
80:A0EB   8  16   JSL $828011
80:A0EF   8  16   SEP #$10
80:A0F1   8   8   STZ $B3
80:A0F3   8   8   JSR $89BD         ; Start the separate $40 task.
80:A0F6   8   8   PLD               ; D returns to $1E48.
80:A0F7   8   8   REP #$20
80:A0F9  16   8   LDA #$02D0
80:A0FC  16   8   STA $10           ; The first countdown is 720 visits, word-sized. Phase zero does not decrement it.
80:A0FE  16   8   SEP #$20
80:A100   8   8   RTS
```

### 80:A133

End of phase two. Reuse the 720-count wait, channel search and phase-four pointer updates in x1-shared-808bcb.

```asm
; Source    M   X   Instruction       Interpretation
80:A133   8   8   LDA #$21
80:A135   8   8   JSL $8088CD       ; Issue command $21 after acquiring the slot. Phase four advances on 20 samples with $0B9B divisible by four.
80:A139   8   8   RTS
```

### 80:A165

Outer phase six starts with timer 60 and three color bytes at 31.

```asm
; Source    M   X   Instruction       Interpretation
80:A165   8   8   DEC $10           ; Only the low timer byte now changes.
80:A167   8   8   BNE $80:A18C
80:A169   8   8   LDA #$02
80:A16B   8   8   STA $10           ; After the initial 60, each additional decrement takes two visits.
80:A16D   8   8   LDA $00CB
80:A170   8   8   DEC A
80:A171   8   8   STA $00CB         ; Write the same decremented amount to all three components.
80:A174   8   8   STA $00CC
80:A177   8   8   STA $00CD
80:A17A   8   8   CMP #$00
80:A17C   8   8   BNE $80:A18C
80:A17E   8   8   LDA #$08
80:A180   8   8   STA $01           ; 31 steps take 120 visits, then enter phase eight.
80:A182   8   8   STZ $00CA         ; Clear the color control pair.
80:A185   8   8   STZ $00C9
80:A188   8   8   LDA #$3C
80:A18A   8   8   STA $10           ; Wait another 60.
80:A18C   8   8   RTS
```

### 80:A18D

Outer phase eight.

```asm
; Source    M   X   Instruction       Interpretation
80:A18D   8   8   DEC $10
80:A18F   8   8   BNE $80:A19F
80:A191   8   8   LDA #$2C
80:A193   8   8   JSL $8087A2       ; Forward command $2C once on expiry.
80:A197   8   8   LDA #$3C
80:A199   8   8   STA $10           ; Reload 60 visits.
80:A19B   8   8   LDA #$0A
80:A19D   8   8   STA $01           ; Advance to $0A.
80:A19F   8   8   RTS
```

### 80:A1A0

Outer phase $0A.

```asm
; Source    M   X   Instruction       Interpretation
80:A1A0   8   8   DEC $10
80:A1A2   8   8   BNE $80:A1B6
80:A1A4   8   8   LDA #$60
80:A1A6   8   8   JSL $80E9EE       ; Request text program $60 using task displacement $30.
80:A1AA   8   8   LDA #$01
80:A1AC   8   8   STA $1F34         ; Override the worker defaults after registration.
80:A1AF   8   8   STA $1F37         ; Set this option to one as well.
80:A1B2   8   8   LDA #$0C
80:A1B4   8   8   STA $01           ; Enter the completion wait.
80:A1B6   8   8   RTS
```

### 80:A1B7

Outer phase $0C.

```asm
; Source    M   X   Instruction       Interpretation
80:A1B7   8   8   INC $0B9C         ; Count even a visit that sees a busy text task.
80:A1BA   8   8   LDA $0060
80:A1BD   8   8   BNE $80:A1C9      ; Any nonzero state keeps the scene active.
80:A1BF   8   8   STZ $00           ; On zero clear the enclosing active byte.
80:A1C1   8   8   LDA #$F6
80:A1C3   8   8   LDY #$03
80:A1C5   8   8   JSL $80887F       ; Issue command $F6 with Y = 3 before the final companion pass.
80:A1C9   8   8   RTS
```

### 80:A1CA

First companion, M8/X8, DBR $86. D is replaced, independent of incoming value. Binary arithmetic throughout.

```asm
; Source    M   X   Instruction       Interpretation
80:A1CA   8   8   PEA $1428
80:A1CD   8   8   PLD               ; D = $1428 until the next companion.
80:A1CE   8   8   LDX $01           ; Read a byte phase from $1429.
80:A1D0   8   8   JMP ($A1D3,X)     ; Jump by even displacement to a local RTS. There is no phase bounds check.
```

### 80:A1DD

Companion phase zero only initializes and requests transfers.

```asm
; Source    M   X   Instruction       Interpretation
80:A1DD   8   8   LDA #$02
80:A1DF   8   8   STA $01           ; Choose phase two.
80:A1E1   8   8   LDA #$20
80:A1E3   8   8   STA $11           ; Set display attributes.
80:A1E5   8   8   STZ $18
80:A1E7   8   8   LDA #$FF
80:A1E9   8   8   STA $10           ; Resource ID $FF selects the source displacement at $7F:81FE.
80:A1EB   8   8   STZ $16           ; Pose group zero.
80:A1ED   8   8   REP #$20
80:A1EF  16   8   LDA #$A597
80:A1F2  16   8   STA $31           ; Image directory pointer in bank $85.
80:A1F4  16   8   STZ $08           ; Set integer Y to zero. Fractions come from the previous transient clear.
80:A1F6  16   8   LDA #$00A0
80:A1F9  16   8   STA $05           ; Integer X = 160.
80:A1FB  16   8   LDA #$F800
80:A1FE  16   8   STA $1C           ; Vertical 8.8 value minus eight. Movement subtracts it.
80:A200  16   8   SEP #$20
80:A202   8   8   LDA #$47
80:A204   8   8   JSL $848F07       ; Pose $47 selects $AF:A345. Its first marker is already negative.
80:A208   8   8   JSL $848FCA       ; Consume the image request. No frame-advance service runs in this record.
80:A20C   8   8   LDA #$0A
80:A20E   8   8   STA $1F           ; Ten motion visits.
80:A210   8   8   LDA #$0E
80:A212   8   8   JSL $8088CD       ; Issue command $0E. No actor submission on setup.
80:A216   8   8   RTS
```

### 80:A217

Companion phase two.

```asm
; Source    M   X   Instruction       Interpretation
80:A217   8   8   JSL $82825D       ; Subtract signed vertical speed from the 16.8 coordinate.
80:A21B   8   8   DEC $1F           ; Count down after each move.
80:A21D   8   8   BNE $80:A22A
80:A21F   8   8   LDA #$04
80:A221   8   8   STA $01           ; On zero enter phase four.
80:A223   8   8   LDA #$1E
80:A225   8   8   STA $1E           ; Set a distinct 30-visit timer.
80:A227   8   8   JSR $A472         ; Append five equipment rows before the last submission.
80:A22A   8   8   JSL $8280B4       ; Try the standard queue even on the tenth move to Y = 80.
80:A22E   8   8   RTS
```

### 80:A22F

Companion phase four.

```asm
; Source    M   X   Instruction       Interpretation
80:A22F   8   8   DEC $1E           ; No submissions during this delay.
80:A231   8   8   BNE $80:A23B
80:A233   8   8   LDA #$40
80:A235   8   8   STA $1F           ; Prepare 64 accepted scroll writes.
80:A237   8   8   LDA #$06
80:A239   8   8   STA $01           ; Enable the scheduler gate on later visits.
80:A23B   8   8   RTS
```

### 80:A23C

Companion phase six.

```asm
; Source    M   X   Instruction       Interpretation
80:A23C   8   8   LDA $0B9B
80:A23F   8   8   AND #$03          ; Only the low two scheduler bits matter.
80:A241   8   8   BNE $80:A256      ; No change on three of four counts.
80:A243   8   8   REP #$20
80:A245  16   8   LDA $00B4
80:A248  16   8   DEC A             ; Decrement the scroll shadow as a word, including wrap at zero.
80:A249  16   8   STA $00B4
80:A24C  16   8   SEP #$20
80:A24E   8   8   DEC $1F           ; Only a real scroll write spends a count.
80:A250   8   8   BNE $80:A256
80:A252   8   8   LDA #$08
80:A254   8   8   STA $01           ; Finish at phase eight. No global completion test uses this byte.
80:A256   8   8   RTS
```

### 80:A257

Companion phase eight.

```asm
; Source    M   X   Instruction       Interpretation
80:A257   8   8   RTS               ; Idle. All phases return M8/X8 and D = $1428, without a stable arithmetic result. In idle X = 8, N/Z clear from LDX.
```

### 80:A472

Equipment rows at file offset $002472. The absolute scratch accesses deliberately ignore D = $1428.

```asm
; Source    M   X   Instruction       Interpretation
80:A472   8   8   LDA $1F99
80:A475   8   8   AND #$05          ; Keep native helmet bit zero and body bit two.
80:A477   8   8   LSR A             ; Shift the body bit down to bit one.
80:A478   8   8   BCC $80:A47C
80:A47A   8   8   ORA #$01          ; Put the old helmet bit back at bit zero via carry.
80:A47C   8   8   REP #$20
80:A47E  16   8   AND #$0003        ; Index zero through three.
80:A481  16   8   ASL A
80:A482  16   8   ASL A
80:A483  16   8   ASL A
80:A484  16   8   STA $0000         ; First multiply by eight.
80:A487  16   8   ASL A
80:A488  16   8   ASL A
80:A489  16   8   CLC
80:A48A  16   8   ADC $0000         ; Now 32 + 8 bytes per index.
80:A48D  16   8   CLC
80:A48E  16   8   ADC #$88E8        ; First source byte $86:88E8 + 40 times the index.
80:A491  16   8   STA $0000
80:A494  16   8   LDA #$5172
80:A497  16   8   STA $0002         ; Destination starts at VRAM word $5172.
80:A49A  16   8   LDA #$0005
80:A49D  16   8   STA $0004         ; Five rows.
80:A4A0  16   8   LDX $00A3         ; Start at the live byte cursor.
80:A4A3  16   8   REP #$20
80:A4A5  16   8   LDA $0002
80:A4A8  16   8   STA $0501,X
80:A4AB  16   8   CLC
80:A4AC  16   8   ADC #$0020        ; Advance 32 VRAM words per row.
80:A4AF  16   8   STA $0002
80:A4B2  16   8   LDA #$0008
80:A4B5  16   8   STA $0503,X       ; Each row is eight bytes.
80:A4B8  16   8   LDA $0000
80:A4BB  16   8   STA $0505,X
80:A4BE  16   8   CLC
80:A4BF  16   8   ADC #$0008        ; Advance the low source word by eight.
80:A4C2  16   8   STA $0000
80:A4C5  16   8   SEP #$20
80:A4C7   8   8   LDA #$80
80:A4C9   8   8   STA $0500,X       ; Transfer mode byte $80.
80:A4CC   8   8   LDA #$86
80:A4CE   8   8   STA $0507,X       ; Fixed bank $86.
80:A4D1   8   8   TXA
80:A4D2   8   8   CLC
80:A4D3   8   8   ADC #$08          ; Advance cursor modulo 256 without checking capacity.
80:A4D5   8   8   TAX
80:A4D6   8   8   DEC $0004         ; Only decrement the low byte of the counter.
80:A4D9   8   8   BNE $80:A4A3
80:A4DB   8   8   STX $00A3         ; Publish once after 40 descriptor bytes. Z set by the last DEC. C/V come from the final cursor addition.
80:A4DE   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-65.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-shared-808a45.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-80c8db.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-44.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `XSharp.Tests/BossVictoryTests.cs`
- `tools/parity/test_x1_scene_services.py`
- `docs/parity/native-code/x1/x1-shared-84a014.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-shared-80e8b5.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-shared-809a07.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `tools/parity/test_x1_sigma_window.py`
- `tools/parity/test_x1_sigma_return.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_bank80_scenes.py`

## Open questions

- Regression case. The ten moves end at Y = 80 on local visit eleven. For every native armor nibble verify five records starting at VRAM word $5172. A starting cursor of $D8 wraps to zero. After 30 unsubmitted visits, only 64 zero residues of the scheduler byte advance the scroll.
- ArmorParts uses Helmet = 1, Body = 2 and Arms = 4. The raw native test uses Helmet = 1 and Body = 4. NativePauseMenu constructs yet another order for its view. Derive the two scene bits by part identity. Reusing either managed mask verbatim would select the wrong source for some combinations.
- The control enters $80:9C09 with D zero, DBR $86, M8 and X8. $80:A001 packs bit 6 from $1F88 through $1F96 at stride two. Each single missing bit rejects the route. With the full mask only progression four at $1F7B takes $80:9C8F in the 3, 4 and 5 controls. This independently supplied state does not assert that the device boundary after $80:9AF5 was traversed.
- The first scheduler visit is zero. Supply $0B9B as the low visit byte, $0B9C initially zero and empty presentation queues each visit. The foreground and two posted jobs share WRAM and use separate stack tops from $86:8067. Record resource selectors $6A, $6C, $6E and $70 on visits zero through three. The light task starts at 4 and retires at 34. The foreground enters steps 4, 6, 8, 10 and 12 at visits 724, 804, 924, 984 and 1044, respectively. $80:A1A6 posts text selector $60 with step and gate one. The task runs after the foreground on the posting visit.
- The text task clears $0060 at visit 7318 after 6275 opportunities, consistent with 6274 suspension units in x1-shared-80e8b5. The foreground observes zero at 7319. The final companion calls still precede the fade. The scene returns on visit 7351, writes $1F7F=1, stage zero and mode 2 with phase $16. The old checkpoint is still present. Run test_x1_sigma_return.py --complete to execute the five companion bodies on all 7316 display passes. The compact run omits only those five bodies in addition to the common boundaries. Both replay the same phase checks and scheduler continuations.
- The next dispatcher visits follow $80:953F, $80:9589 and $80:991B. Two explicit waits precede the checkpoint choice. $80:995D clears $1F81, then $80:9967 selects checkpoint 3 for a nonzero $1F7F. The supplied zero control leaves checkpoint zero. Materialise the verified stage-zero foreground without replacing the route bytes. Camera X is 7936 and Y advances from 512 to 768 in eight steps of 32. The next visit selects (8208,895) and reaches the terminal command call. Under the same command-return assumption as test_x1_bank80_scenes, the subsequent phase enters active play. $81:81C9 first writes $22, then $81:81D2 replaces it with $44. Stop before $81:8246. The checkpoint, player mode and action are separate effects.
- The X3 progress-five route at $00:9DD8 selects stage zero and checkpoint 4 at $00:AB9B, unlike the later checkpoint write after the X1 scene. Their scene durations do not establish comparable frame counts. X2 equivalence, actual DMA and clock residue at arrival and a managed campaign replay remain open. The X1 tests control presentation, resource delivery, queue draining and command boundaries, and do not verify media playback.
