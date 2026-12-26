# X1 — Stage-entry vertical sweep through equality and one overshoot

X1 USA v1.0, $80:90C3 at headerless file offset $0010C3. The setup path stores target Y and temporarily writes target minus 256. Subsequent visits to $80:90DB (file $0010DB) add 32 before the signed-result test. Equality still scans a row. A ninth step overshoots, restores the target and schedules the next phase without another scan. Under unchanged X and no external writes, the eight preceding scans request ten columns each. In the first recorded stage 03 demonstration the level loader yields Y=256. With D=0, DBR=$86, byte A and indexes at $80:90A7, the preload temporarily holds 0 and $FFE0 in the current and previous Y words, keeping the target in $D7. The eight requests reach 32, 64, 96, 128, 160, 192, 224 and 256. The ninth increment exceeds the target. Both words are set to 256, phase becomes two and $80:89BD publishes the $89C9 task at $70.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $003B | 2 | Subphase and setup latch. | `80:90A7`, `80:90B2`, `80:90B6`, `80:90FD` |
| Low WRAM | $0070 | 4 | Registration record. The request starts at $0101. The first scheduler pass changes it to $0202. The next countdown step gives $0102. | `80:89BF`, `80:89C6` |
| Low WRAM | $00D7 | 2 | Saved target Y. | `80:90C8`, `80:90E6`, `80:90F1` |
| Low WRAM | $1E4D | 2 | Foreground X. | `80:DCD0` |
| Low WRAM | $1E50 | 2 | Current Y. | `80:90C5`, `80:90CE`, `80:90E3`, `80:90F3`, `80:DCC2` |
| Low WRAM | $1E6C | 2 | Previous Y. | `80:90D5`, `80:90F6`, `80:DCAB` |
| Low WRAM | $1F82 | 1 | Nonzero preserves workspace. | `80:90B8`, `80:90BB` |
| Low WRAM | $0000 | 8 | Column X, row Y, height and remaining count, four words. | `80:DCC9`, `80:DCCE`, `80:DCD7`, `80:DCDC` |
| WRAM bank $7E | $FA02 | 1024 | Conditional reset range. | `80:DB7B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:90AC` | `B2 90` | `80` | `80:90B2` | `80:90A9` | Offset $00. Load and sweep. |
| `80:90AE` | `02 91` | `80` | `80:9102` | `80:90A9` | Offset $02. Update. |
| `80:90B0` | `7C 91` | `80` | `80:917C` | `80:90A9` | Offset $04. Later update. |
| `80:90BE` | `70 DB` | `80` | `80:DB70` | `80:90BD` | Clear occupancy. |
| `80:90C1` | `B4 9D` | `80` | `80:9DB4` | `80:90C0` | Stage resource loader and event index construction. Returns here after $80:DB87. |
| `80:90EF` | `4C DC` | `80` | `80:DC4C` | `80:90EE` | Tail-call the ordinary camera scan in byte mode. |
| `80:9100` | `BD 89` | `80` | `80:89BD` | `80:90FF` | Schedule a separate task and return through the registration helper. |
| `80:89C7` | `3B 81` | `80` | `80:813B` | `80:89C6` | Register $89C9. State $0101 at $0070, entry at $0072. X = $40, low A one. The tail consumes the original short return. |
| `80:DCDF` | `F1 DC` | `80` | `80:DCF1` | `80:DCDE` | Offer one column to the event lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:90A7

Task D zero, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:90A7   8   8   LDX $3B
80:90A9   8   8   JMP ($90AC,X)     ; Offset zero is stage entry.
```

### 80:90B2

First dispatch in x1-event-dispatch and x1-proximity.

```asm
; Source    M   X   Instruction       Interpretation
80:90B2   8   8   LDX $3C
80:90B4   8   8   BNE $80:90DB      ; Subsequent visits branch directly to the vertical step.
80:90B6   8   8   INC $3C           ; Increment once before loading.
80:90B8   8   8   LDA $1F82
80:90BB   8   8   BNE $80:90C0      ; Any nonzero $1F82 skips the workspace clear.
80:90BD   8   8   JSR $DB70         ; Clear occupancy.
80:90C0   8   8   JSR $9DB4         ; Stage resource loader and event index construction. Returns here after $80:DB87.
80:90C3   8   8   REP #$20
80:90C5  16   8   LDA $1E50
80:90C8  16   8   STA $D7           ; Save foreground target Y.
80:90CA  16   8   SEC
80:90CB  16   8   SBC #$0100
80:90CE  16   8   STA $1E50         ; Current Y = target - 256.
80:90D1  16   8   SEC
80:90D2  16   8   SBC #$0020
80:90D5  16   8   STA $1E6C         ; Previous Y = target - 288. Both wrap as words.
80:90D8  16   8   SEP #$20
80:90DA   8   8   RTS               ; Return without scanning at the initial position.
```

### 80:DB70

Occupancy reset.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   PHB
80:DB71   8   8   PHD
80:DB72   8   8   LDA #$7E
80:DB74   8   8   PHA
80:DB75   8   8   PLB               ; DBR temporarily $7E.
80:DB76   8   8   REP #$30
80:DB78  16  16   LDX #$03FE
80:DB7B  16  16   STZ $FA02,X       ; Zero 512 words descending from $FE00 to $FA02.
80:DB7E  16  16   DEX
80:DB7F  16  16   DEX
80:DB80  16  16   BPL $80:DB7B
80:DB82  16  16   SEP #$30
80:DB84   8   8   PLD
80:DB85   8   8   PLB               ; Restore DBR.
80:DB86   8   8   RTS
```

### 80:90DB

Vertical step.

```asm
; Source    M   X   Instruction       Interpretation
80:90DB   8   8   REP #$21          ; Select word A and clear C.
80:90DD  16   8   LDA $1E50
80:90E0  16   8   ADC #$0020
80:90E3  16   8   STA $1E50         ; Write before comparison.
80:90E6  16   8   CMP $D7
80:90E8  16   8   BEQ $80:90EC      ; Equal takes the same scan as a negative difference.
80:90EA  16   8   BPL $80:90F1      ; Positive after excluding zero. BMI/BPL uses N from the 16-bit subtraction. No overflow correction.
80:90EC  16   8   SEP #$20
80:90EE   8   8   JMP $DC4C         ; Tail-call the ordinary camera scan in byte mode.
```

### 80:90F1

Positive difference.

```asm
; Source    M   X   Instruction       Interpretation
80:90F1  16   8   LDA $D7
80:90F3  16   8   STA $1E50         ; Undo the overshoot.
80:90F6  16   8   STA $1E6C         ; Synchronize previous Y.
80:90F9  16   8   SEP #$20
80:90FB   8   8   LDA #$02
80:90FD   8   8   STA $3B           ; Next subphase two.
80:90FF   8   8   JMP $89BD         ; Schedule a separate task and return through the registration helper.
```

### 80:89BD

Task wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:89BD   8   8   SEP #$30
80:89BF   8   8   LDX #$40          ; Slot offset $40, record $0070.
80:89C1   8   8   LDA #$89
80:89C3   8   8   XBA
80:89C4   8   8   LDA #$C9
80:89C6   8   8   JMP $813B         ; Register $89C9. State $0101 at $0070, entry at $0072. X = $40, low A one. The tail consumes the original short return.
```

### 80:DCA8

Vertical branch of x1-event-dispatch. Unchanged X columns reach here without the horizontal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA8  16  16   LDA $1E50
80:DCAB  16  16   CMP $1E6C
80:DCAE  16  16   BEQ $80:DCED      ; Zero delta would skip all rows.
80:DCB0  16  16   BPL $80:DCC2      ; Positive delta selects the lower edge.
80:DCB2  16  16   LDA $1E50
80:DCB5  16  16   SEC
80:DCB6  16  16   SBC #$0020
80:DCB9  16  16   STA $02           ; Negative delta uses Y minus 32.
80:DCBB  16  16   LDA #$0020
80:DCBE  16  16   STA $04
80:DCC0  16  16   BRA $80:DCD0
```

### 80:DCC2

Expected downward scan here.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC2  16  16   LDA $1E50
80:DCC5  16  16   CLC
80:DCC6  16  16   ADC #$00F0
80:DCC9  16  16   STA $02           ; Row top = current Y plus 240.
80:DCCB  16  16   LDA #$0020
80:DCCE  16  16   STA $04           ; Height 32.
80:DCD0  16  16   LDA $1E4D
80:DCD3  16  16   SEC
80:DCD4  16  16   SBC #$0020
80:DCD7  16  16   STA $00           ; First X = current X minus 32.
80:DCD9  16  16   LDA #$000A
80:DCDC  16  16   STA $06           ; Ten columns.
80:DCDE  16  16   JSR $DCF1         ; Offer one column to the event lookup.
80:DCE1  16  16   LDA $00
80:DCE3  16  16   CLC
80:DCE4  16  16   ADC #$0020
80:DCE7  16  16   STA $00           ; Step 32 pixels.
80:DCE9  16  16   DEC $06
80:DCEB  16  16   BNE $80:DCDE
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `tools/parity/native_notes/x1-shared-809e36.json`
- `tools/parity/test_x1_bank80_successors.py`
- `tools/parity/test_x1_attract_edges.py`
- `tools/parity/native_attract_inputs.py`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`
- `docs/parity/native-code/x1/x1-shared-809126.md`
- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-shared-80c8db.md`

## Open questions

- Regression case. Seed matching foreground X and previous X, including wraparound Y targets zero and $7FF0. For steps one through eight capture row tops target +16, +48, ..., +240, with ten X positions each. Step nine must restore both Y words, set $3B to two and publish $89C9 without calling the scan.
- CameraEventScanner.Step uses the same ten-column arithmetic for downward motion. Its uninitialized branch constructs a single 288-pixel band per column starting at Y minus 32. At final Y the standalone initial band spans [-32,256) relative to the target, whereas these eight native rows span [16,272). CameraEventSpawner.Scan supplies camera positions and RestartScan resets the scanner. Check which path feeds initial candidates before assuming identical admission timing.
- The synthetic coordinate tests supply loader output and intercept the lookup. The separate test_x1_attract_edges.py uses the checked foreground, first-wait job completion and unmodified column probes. Graphics data transfer and asynchronous progress are outside the isolated loader. A difference between requests and host initial bands does not prove missing actors or an X2/X3 discrepancy.
- Regression case. light_trace advances the scheduled $70 slot with X=$40, stack base $023F from $86:806F and $B3=$80. The carry from CMP #$0F is set on the first add, so the first level is two. Each level from two through fifteen spans two visits. Visit 29 releases the worker at fifteen. These match frames 8667..8695 of the first Snes9x sample. The helper checks the two saved RTS continuations before resuming the interrupted pieces. No other worker or physical transfer runs in that probe.
