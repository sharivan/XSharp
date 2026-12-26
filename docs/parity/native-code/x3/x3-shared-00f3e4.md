# X3 — Dedicated pair of palette effects after the display grid

$00:F3E4 (headerless file offset $0073E4). The stage-end and companion screens initialize two adjacent small effects through $00:F3AE (file $0073AE). Their short update entry forces M8, swaps D twice, uses the existing long $02:FE6C consumer and restores the caller’s D. The dispatcher expects byte X and DBR=$06. The pair uses selectors $49 and $4A with identical player rectangles, distinct headers and non-overlapping output ranges. No local activity test precedes either call.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09FF | 1 | Health value one satisfies only the first part of the consumer gate. | `00:F3B3`, `02:FEF1`, `02:FEF4` |
| Low WRAM | $09DD | 2 | Player X, unsigned and independent of these screen records. | `02:FF08`, `02:FF0B`, `02:FF10` |
| Low WRAM | $09E0 | 2 | Player Y, also half-open. | `02:FF15`, `02:FF18`, `02:FF1D` |
| Low WRAM | $1A38 | 32 | First effect record. | `00:F3B8`, `00:F3EA`, `00:F3ED` |
| Low WRAM | $1A58 | 32 | Second effect record. | `00:F3CE`, `00:F3F6`, `00:F3F9` |
| Effect D | +$00 | 1 | Incremented once at setup, marked by admission. | `00:F3BE`, `00:F3D4` |
| Effect D | +$01 | 2 | Byte dispatch offset and adjacent reset byte. | `00:F3C8`, `00:F3CA`, `00:F3DE`, `00:F3E0`, `02:FE6C` |
| Effect D | +$0A | 2 | Effect ID $33 with selector $49 or $4A. | `00:F3C2`, `00:F3C6`, `00:F3D8`, `00:F3DC`, `02:FEFF` |
| Effect D | +$0F | 1 | Byte offsets $B8 and $C2. Their headers specify three and four output words respectively. | `04:BC39`, `04:BC42` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EDFF` | `AE F3` | `00` | `00:F3AE` | `00:EDFE` | Other setup. |
| `00:EF80` | `AE F3` | `00` | `00:F3AE` | `00:EF7F` | Stage-end setup. |
| `00:ED63` | `E4 F3` | `00` | `00:F3E4` | `00:ED62` | Other update. |
| `00:EF08` | `E4 F3` | `00` | `00:F3E4` | `00:EF07` | Stage-end update. |
| `00:F3EE` | `6C FE 02` | encoded | `02:FE6C` | `00:F3ED` | Selector $49. |
| `00:F3FA` | `6C FE 02` | encoded | `02:FE6C` | `00:F3F9` | Selector $4A. |
| `02:FE71` | `77 FE` | `02` | `02:FE77` | `02:FE6E` | Admission. |
| `02:FE73` | `D1 FE` | `02` | `02:FED1` | `02:FE6E` | Wait for gate. |
| `02:FE75` | `E1 FE` | `02` | `02:FEE1` | `02:FE6E` | Clock. |
| `05:8092` | `2C 86` | `05` | `05:862C` | `04:BC39` | Three words starting at $03B8. |
| `05:8094` | `3D 86` | `05` | `05:863D` | `04:BC39` | Four words starting at $03C2. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DE29` | `035E29` | `02:FF0B`, `02:FF10`, `02:FF18`, `02:FF1D` | 2 | 8 | 2 + 2 + 2 + 2 | 16 | Operand `06:DBE1`, first byte index 584. Only the two activation rectangles. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EDFE

Other screen setup.

```asm
; Source    M   X   Instruction       Interpretation
00:EDFE   8   8   JSR $F3AE         ; Initialize both palette records after the list copy.
00:EE01   8   8   RTS
```

### 00:EF7C

Stage-end setup.

```asm
; Source    M   X   Instruction       Interpretation
00:EF7C   8  16   SEP #$10
00:EF7E   8   8   PLD               ; Return to the prior screen D after the palette resource load.
00:EF7F   8   8   JSR $F3AE         ; Initialize the same pair.
00:EF82   8   8   RTS
```

### 00:ED62

Other screen dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:ED62   8   8   JSR $F3E4         ; The separate prompt precedes this call.
00:ED65   8   8   PEA $0000
```

### 00:EF07

Stage-end dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:EF07   8   8   JSR $F3E4         ; Call once after all sixteen cells and before the common update and scheduler.
00:EF0A   8   8   JSR $DD59
00:EF0D   8   8   JSR $8162
```

### 00:F3AE

Health gate and two slot seeds.

```asm
; Source    M   X   Instruction       Interpretation
00:F3AE   8   8   PHD
00:F3AF   8   8   SEP #$20
00:F3B1   8   8   LDA #$01
00:F3B3   8   8   STA $09FF         ; Set the player-health byte to one. No coordinate writes here.
00:F3B6   8   8   REP #$20
00:F3B8  16   8   LDA #$1A38
00:F3BB  16   8   TCD               ; First record after the prompt.
00:F3BC  16   8   SEP #$20
00:F3BE   8   8   INC $00           ; Increment the activity byte. This is not an unconditional store of one.
00:F3C0   8   8   LDA #$33
00:F3C2   8   8   STA $0A           ; Small effect $33.
00:F3C4   8   8   LDA #$49
00:F3C6   8   8   STA $0B           ; Selector $49.
00:F3C8   8   8   STZ $01           ; Clear state and adjacent byte only.
00:F3CA   8   8   STZ $02
00:F3CC   8   8   REP #$20
00:F3CE  16   8   LDA #$1A58
00:F3D1  16   8   TCD
00:F3D2  16   8   SEP #$20
00:F3D4   8   8   INC $00           ; Same increment at the second record, $20 bytes later.
00:F3D6   8   8   LDA #$33
00:F3D8   8   8   STA $0A
00:F3DA   8   8   LDA #$4A
00:F3DC   8   8   STA $0B           ; Selector $4A.
00:F3DE   8   8   STZ $01
00:F3E0   8   8   STZ $02
00:F3E2   8   8   PLD
00:F3E3   8   8   RTS               ; B:A=$1A4A. M8, X/Y and index width untouched. N/Z from restored D and C/V preserved.
```

### 00:F3E4

Update both fixed records.

```asm
; Source    M   X   Instruction       Interpretation
00:F3E4   8   8   PHD
00:F3E5   8   8   REP #$20
00:F3E7  16   8   LDA #$1A38
00:F3EA  16   8   TCD               ; D=$1A38.
00:F3EB  16   8   SEP #$20
00:F3ED   8   8   JSL $02FE6C       ; Existing admission, eligible initialization or running clock.
00:F3F1   8   8   REP #$20
00:F3F3  16   8   LDA #$1A58
00:F3F6  16   8   TCD               ; D=$1A58 regardless of the first result.
00:F3F7  16   8   SEP #$20
00:F3F9   8   8   JSL $02FE6C       ; Independent state, timer and activation test. After an earlier duplicate cleanup this call can enter with X16. The seed cleared the neighboring +2 byte.
00:F3FD   8   8   PLD
00:F3FE   8   8   RTS               ; PLD restores D and sets N/Z. Ordinary paths leave M8/X8. A duplicate in the second record leaves M8/X16. Other working registers and C/V depend on the consumer.
```

### 02:FE6C

Existing state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:FE6C   8   8   LDX $01
02:FE6E   8   8   JMP ($FE71,X)     ; Offsets zero, two and four are admission, waiting and running.
```

### 02:D917

Existing duplicate cleanup, reached from the word-width scan.

```asm
; Source    M   X   Instruction       Interpretation
02:D917  16  16   SEP #$20
02:D919   8  16   REP #$10          ; Select word indexes even when the caller used byte X.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Clear an optional marker if its offset is nonzero.
02:D927   8  16   PLB
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear three words in the rejected record.
02:D92C  16  16   STZ $02
02:D92E  16  16   STZ $0E
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; M8 but indexes still sixteen. The enclosing short update does not save P.
```

### 02:FEF1

Existing eligibility check for these two selectors.

```asm
; Source    M   X   Instruction       Interpretation
02:FEF1   8   8   LDA $09FF
02:FEF4   8   8   AND #$7F          ; Health low seven bits must be nonzero.
02:FEF6   8   8   BEQ $02:FF25
02:FEF8   8   8   BIT $1F5F
02:FEFB   8   8   BMI $02:FF25      ; Global suppression bit seven must be clear.
02:FEFD   8   8   REP #$30
02:FEFF  16  16   LDA $0B
02:FF01  16  16   AND #$00FF
02:FF04  16  16   ASL A
02:FF05  16  16   ASL A
02:FF06  16  16   ASL A
02:FF07  16  16   TAX               ; X=selector times eight with word indexes.
02:FF08  16  16   LDA $09DD
02:FF0B  16  16   CMP $DBE1,X       ; Both selectors require X in [$0100,$16FF).
02:FF0E  16  16   BCC $02:FF25
02:FF10  16  16   CMP $DBE3,X
02:FF13  16  16   BCS $02:FF25
02:FF15  16  16   LDA $09E0
02:FF18  16  16   CMP $DBE5,X       ; Both require Y in [$0100,$08FF).
02:FF1B  16  16   BCC $02:FF25
02:FF1D  16  16   CMP $DBE7,X
02:FF20  16  16   BCS $02:FF25
02:FF22  16  16   SEP #$31          ; M8/X8 with carry set on success.
02:FF24   8   8   RTS
```

### 04:BC34

Existing palette header selection.

```asm
; Source    M   X   Instruction       Interpretation
04:BC34  16  16   AND #$00FF
04:BC37  16  16   ASL A
04:BC38  16  16   TAX
04:BC39  16  16   LDA $8000,X       ; DBR switched to $05 by the initializer. Selectors $49 and $4A use different directory words.
04:BC3C  16  16   STA $14
04:BC3E  16  16   SEP #$20
04:BC40   8  16   LDA ($14)
04:BC42   8  16   STA $0F           ; Store the destination byte offset within the palette staging buffer.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x2/x2-shared-00f4a4.md`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp/Engine/Demos/X3SmallEffectImport.cs`

## Open questions

- Regression. Use the real two-stage $02:FE6C path with zero and boundary coordinates. Verify the first dispatch changes state without a transfer, initial writes still occur with $1F2C set and the four ten-visit periods wrap independently. Suppress one selector with a duplicate and check the other still executes.
- PaletteAnimation.AdvanceSequence supports activation bounds and RequireLivingPlayer. X3SmallEffectImport advances ordinary world actors outside the interface list. These screen calls instead seed $09FF directly, retain the player-coordinate gate and address the records without a gameplay scan. The managed stage controller cannot establish how a dedicated screen would supply those values.
- The 54 initializer bytes are identical to X2 $00:F4A4. The subsequent X2 and X3 tests differ at zero coordinates and on clock reloads. X2 admits zero coordinates for these selectors and starts at six. X3 requires both lower bounds of 256 and starts at ten.
- After the isolated stage-end work clear both coordinates are zero. The pair then stays in the waiting state despite the health write. Confirm whether any outer task supplies in-range values during an actual screen. The eligible fixtures test the consumer, not live admission or visible colors.
