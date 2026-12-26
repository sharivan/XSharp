# X1 — Attract demonstration, input run lengths and restoration at end

X1 USA v1.0, $80:E3DF at headerless file offset $0063DF. The title countdown copies one fixed demonstration. Its first 8192 source bytes occupy $8C:E000..FFFF and the last MVN byte comes from the low WRAM mirror after X wraps. The interpreter reads 909 control pairs with a total duration of 8975 visits after initialization, including the visit that restores the original random state and clears input. This measures uninterrupted interpreter calls, independent of rendering and player simulation. The first-demo control links the title branch at $80:901C (file $00101C), the reset at $80:9074, stage 03 initialization and the first actual reader call at $80:E2D2. A filled $7F:8400..8403 stays below the copy. Reset clears only the reader state there. Count and saved seed survive until setup. On the controlled entry the previous clock 97 is incremented by the phase-two caller, then replaced by 18. The saved RNG $52EF is replaced by the header word $660D. The explicit draw and player initialization advance it twice to $96D5 before the first device boundary.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $003A | 1 | Current scene phase. | `80:8CB1`, `80:8FF3`, `80:9010`, `80:9074` |
| Low WRAM | $00D7 | 2 | Countdown. | `80:8FF5`, `80:8FFB`, `80:9006` |
| Low WRAM | $0B9C | 1 | Tick. | `80:9107`, `80:E3E8` |
| Low WRAM | $0BA6 | 2 | Random state. | `80:E42A`, `80:E434`, `80:E47D`, `80:E484` |
| Low WRAM | $0BDE | 6 | Held, previous and rising edge words. | `80:E2D2`, `80:E2D5`, `80:E441`, `80:E445`, `80:E449`, `80:E49D`, `80:E4AF`, `80:E4C0`, `80:E4CA` |
| Low WRAM | $1F7A | 1 | Stage. | `80:9065`, `80:E3EF` |
| Low WRAM | $1F81 | 1 | Checkpoint. | `80:908E`, `80:E3F6` |
| WRAM $7F:8400 | +$00 | 1 | Playback phase. | `80:9086`, `80:E3C7`, `80:E3DF`, `80:E477` |
| WRAM $7F:8400 | +$01 | 1 | Duration. A pre-copy $55 survives stage reset. The first read replaces it with 19. | `80:E3FF`, `80:E450`, `80:E456`, `80:E468` |
| WRAM $7F:8400 | +$02 | 2 | Random state to restore. The launch keeps $5555 intact through the preload in this control. Setup saves $52EF here before loading $660D. | `80:E42E`, `80:E47A`, `80:E481` |
| WRAM $7F:8400 | +$06 | 2 | Initial random word $660D. | `80:9038`, `80:E431` |
| WRAM $7F:8400 | +$08 | 2 | Even byte cursor. | `80:E438`, `80:E45B`, `80:E460`, `80:E48A` |
| WRAM $7F:8400 | +$0A | 3 | Tick 18, stage three, checkpoint zero. | `80:E3E5`, `80:E3EC`, `80:E3F3` |
| WRAM $7F:8400 | +$0D | 2 | Length $071A bytes. | `80:E470` |
| WRAM $7F:8400 | +$10 | 25 | Progress and equipment fields. | `80:E515`, `80:E531`, `80:E538`, `80:E53F`, `80:E548` |
| WRAM $7F:8400 | +$40 | 1818 | Two-byte input records, corresponding to $8C:E03A..E753. Termination also reads a duration beyond the last pair. | `80:E3FA`, `80:E463`, `80:E48D`, `80:E494` |
| WRAM $7E | $FFC7 | 1 | Retained counter, overwritten as a source selector before use. | `80:901F`, `80:9023`, `80:903E`, `80:9049` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:8CDF` | `04 90` | `80` | `80:9004` | `80:8CB3` | Offset $16 countdown. |
| `86:8878` | `00 E0` | `8C` | `8C:E000` | `80:902B` | Source word. MVN supplies the bank. |
| `80:E3D1` | `D7 E3` | `80` | `80:E3D7` | `80:E3CA` | Offset $00. Initialize. |
| `80:E3D3` | `4E E4` | `80` | `80:E44E` | `80:E3CA` | Offset $02. Advance. |
| `80:E3D5` | `C5 E4` | `80` | `80:E4C5` | `80:E3CA` | Offset $04. Clear. |
| `80:9013` | `79 88` | `80` | `80:8879` | `80:9012` | Queue CPU request. |
| `80:9016` | `95 89` | `80` | `80:8995` | `80:9015` | Fade before the copy. |
| `80:9071` | `01 B3` | `80` | `80:B301` | `80:9070` | Stage graphics setup. |
| `80:9094` | `90 8B` | `80` | `80:8B90` | `80:9093` | Reset window zero. |
| `80:9099` | `90 8B` | `80` | `80:8B90` | `80:9098` | Reset window one. |
| `80:909C` | `1B 89` | `80` | `80:891B` | `80:909B` | Display state. |
| `80:909F` | `55 DB` | `80` | `80:DB55` | `80:909E` | Clear ordinary stage work. |
| `80:90A2` | `CB 8B` | `80` | `80:8BCB` | `80:90A1` | Reset HDMA. |
| `80:90A5` | `45 8A` | `80` | `80:8A45` | `80:90A4` | Hide sprites and wait. |
| `80:910B` | `D2 E2` | `80` | `80:E2D2` | `80:910A` | Advance the demonstration before the pause gate. |
| `80:E2DF` | `BE E3` | `80` | `80:E3BE` | `80:E2DE` | Tail into the playback dispatcher. The neighboring recorder is not on this path. |
| `80:E3E3` | `15 E5` | `80` | `80:E515` | `80:E3E2` | Restore selected global fields. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:8878` | `030878` | `80:902B`, `80:9030` | 1 | 4 | 2 + 2 | 4 | Source offset and final move index. The following bank byte is supplied by the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8CB1

Attract scene dispatch in x1-shared-809390. D zero, DBR $86, byte registers and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:8CB1   8   8   LDX $3A
80:8CB3   8   8   JSR ($8CC9,X)     ; Offset $16 reaches the countdown.
80:8CB6   8   8   PHB
80:8CB7   8   8   REP #$30
80:8CB9  16  16   LDX #$D000
80:8CBC  16  16   LDY #$D200
80:8CBF  16  16   LDA #$01BF
80:8CC2  16  16   MVN $7F,$7F       ; Separate work-buffer copy after the scene call.
80:8CC5  16  16   SEP #$30
80:8CC7   8   8   PLB
80:8CC8   8   8   RTS
```

### 80:8FE8

Incoming scene transition.

```asm
; Source    M   X   Instruction       Interpretation
80:8FE8   8   8   LDA $D9
80:8FEA   8   8   DEC A
80:8FEB   8   8   STA $D9
80:8FED   8   8   CMP #$E0
80:8FEF   8   8   BNE $80:8FFD      ; Only the step reaching $E0 replaces the phase.
80:8FF1   8   8   LDA #$16
80:8FF3   8   8   STA $3A           ; Select offset $16.
80:8FF5   8   8   LDA #$38
80:8FF7   8   8   STA $D7
80:8FF9   8   8   LDA #$04
80:8FFB   8   8   STA $D8           ; Countdown word $0438, 1080 visits.
80:8FFD   8   8   LDA $D9
80:8FFF   8   8   STA $2132         ; Publish the current fixed-color byte.
80:9002   8   8   RTS
```

### 80:9004

Countdown and demonstration copy.

```asm
; Source    M   X   Instruction       Interpretation
80:9004   8   8   REP #$20
80:9006  16   8   DEC $D7           ; Decrement the full word.
80:9008  16   8   SEP #$20
80:900A   8   8   BNE $80:9073      ; Only the one-to-zero transition continues.
80:900C   8   8   LDA #$06
80:900E   8   8   STA $39           ; Advance $39 to six and clear $3A.
80:9010   8   8   STZ $3A
80:9012   8   8   JSR $8879         ; Queue CPU request.
80:9015   8   8   JSR $8995         ; Fade before the copy.
80:9018   8   8   LDA $7EFFC6
80:901C   8   8   PHB
80:901D   8   8   REP #$30
80:901F  16  16   LDA $7EFFC7       ; Read a retained word. It is overwritten immediately.
80:9023  16  16   LDA #$0000        ; Force zero before masking and doubling.
80:9026  16  16   AND #$00FF
80:9029  16  16   ASL A
80:902A  16  16   TAX
80:902B  16  16   LDA $868878,X     ; The resulting index is always zero. Source offset $E000.
80:902F  16  16   PHA               ; Keep source on stack for PLX.
80:9030  16  16   LDA $86887A,X     ; Last offset $2000 means 8193 MVN iterations.
80:9034  16  16   PLX
80:9035  16  16   LDY #$8406        ; Destination starts at $7F:8406.
80:9038  16  16   MVN $8C,$7F       ; Copy $8C:E000..FFFF into $7F:8406..A405. The last read is $8C:0000, so $7F:A406 receives a WRAM byte.
80:903B  16  16   PLB               ; Restore DBR $86.
80:903C  16  16   SEP #$30
80:903E   8   8   LDA $7EFFC7
80:9042   8   8   INC A
80:9043   8   8   CMP #$02
80:9045   8   8   BCC $80:9049
80:9047   8   8   LDA #$00
80:9049   8   8   STA $7EFFC7       ; Increment the retained counter with wrap at two, despite the forced source index.
80:904D   8   8   BRA $80:9061      ; Skip the neighboring copy path.
```

### 80:9061

After copying.

```asm
; Source    M   X   Instruction       Interpretation
80:9061   8   8   LDA $7F840B       ; Read stage ID three from the copied header.
80:9065   8   8   STA $1F7A
80:9068   8   8   LDA $1F7A
80:906B   8   8   ASL A
80:906C   8   8   CLC
80:906D   8   8   ADC #$04          ; Transfer selector = four plus twice stage.
80:906F   8   8   TAY
80:9070   8   8   JSR $B301         ; Stage graphics setup.
80:9073   8   8   RTS
```

### 80:9074

Stage entry in the next scene.

```asm
; Source    M   X   Instruction       Interpretation
80:9074   8   8   LDX $3A
80:9076   8   8   BNE $80:90A7      ; Later visits go directly to the subphase table in x1-shared-8090c3.
80:9078   8   8   LDA #$02
80:907A   8   8   STA $3A           ; Mark this setup complete.
80:907C   8   8   STZ $1F99
80:907F   8   8   LDA #$0A
80:9081   8   8   STA $1F9A
80:9084   8   8   LDA #$00
80:9086   8   8   STA $7F8400       ; Interpreter phase zero.
80:908A   8   8   LDA $7F840C
80:908E   8   8   STA $1F81         ; Select checkpoint from the same header before stage setup.
80:9091   8   8   LDX #$00
80:9093   8   8   JSR $8B90         ; Reset window zero.
80:9096   8   8   LDX #$01
80:9098   8   8   JSR $8B90         ; Reset window one.
80:909B   8   8   JSR $891B         ; Display state.
80:909E   8   8   JSR $DB55         ; Clear ordinary stage work.
80:90A1   8   8   JSR $8BCB         ; Reset HDMA.
80:90A4   8   8   JMP $8A45         ; Hide sprites and wait.
```

### 80:9102

Gameplay phase two in the attract sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:9102   8   8   LDA #$01
80:9104   8   8   STA $1E08
80:9107   8   8   INC $0B9C         ; Increment tick before input. Initialization can overwrite it.
80:910A   8   8   JSR $E2D2         ; Advance the demonstration before the pause gate.
```

### 80:E2D2

Input wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:E2D2   8   8   LDA $0BDE
80:E2D5   8   8   STA $0BE0         ; Copy the low byte of the previous held word.
80:E2D8   8   8   LDA $0BDF
80:E2DB   8   8   STA $0BE1         ; Copy the high byte.
80:E2DE   8   8   JMP $E3BE         ; Tail into the playback dispatcher. The neighboring recorder is not on this path.
```

### 80:E3BE

Playback dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:E3BE   8   8   PHB
80:E3BF   8   8   PHD
80:E3C0   8   8   PHP               ; Save P after DBR and D.
80:E3C1   8   8   SEP #$30
80:E3C3   8   8   LDA #$7F
80:E3C5   8   8   PHA
80:E3C6   8   8   PLB               ; Use DBR $7F. D remains zero for direct scratch.
80:E3C7   8   8   LDX $8400         ; Even phase byte.
80:E3CA   8   8   JSR ($E3D1,X)     ; Dispatch by unscaled offset.
80:E3CD   8   8   PLP               ; Restore P including M/X.
```

### 80:E3CE

Return to the calling stage task.

```asm
; Source    M   X   Instruction       Interpretation
80:E3CE   8   8   PLD               ; Restore D.
80:E3CF   8   8   PLB               ; PLB sets N and Z from the incoming bank, here $86.
80:E3D0   8   8   RTS               ; RTS with original widths.
```

### 80:E3D7

Initialization, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:E3D7   8   8   LDA #$00
80:E3D9   8   8   STA $001F26       ; Clear the request gate from x1-shared-8087a2.
80:E3DD   8   8   LDA #$02
80:E3DF   8   8   STA $8400         ; Switch to phase two.
80:E3E2   8   8   JSR $E515         ; Restore selected global fields.
80:E3E5   8   8   LDA $840A
80:E3E8   8   8   STA $000B9C       ; Tick from header.
80:E3EC   8   8   LDA $840B
80:E3EF   8   8   STA $001F7A       ; Stage.
80:E3F3   8   8   LDA $840C
80:E3F6   8   8   STA $001F81       ; Checkpoint.
80:E3FA   8   8   LDA $8441
80:E3FD   8   8   AND #$3F
80:E3FF   8   8   STA $8401         ; First duration from the second byte, low six bits.
80:E402   8   8   LDA $8440
80:E405   8   8   AND #$CF
80:E407   8   8   STA $00
80:E409   8   8   LDA $8441
80:E40C   8   8   LSR A
80:E40D   8   8   LSR A
80:E40E   8   8   AND #$10
80:E410   8   8   ORA $00
80:E412   8   8   STA $000BDF       ; Tentative high-byte decode.
80:E416   8   8   LDA $8440
80:E419   8   8   AND #$30
80:E41B   8   8   STA $00
80:E41D   8   8   LDA $8441
80:E420   8   8   AND #$80
80:E422   8   8   ORA $00
80:E424   8   8   STA $000BDE       ; Tentative low-byte decode. Both are overwritten below.
```

### 80:E428

Save the caller's random state and replace the initial held word.

```asm
; Source    M   X   Instruction       Interpretation
80:E428   8   8   REP #$20
80:E42A  16   8   LDA $000BA6
80:E42E  16   8   STA $8402         ; Preserve the live random state.
80:E431  16   8   LDA $8406
80:E434  16   8   STA $000BA6       ; Install the header random state.
80:E438  16   8   STZ $8408         ; Reset the pair cursor.
80:E43B  16   8   LDA $843F
80:E43E  16   8   AND #$FF00        ; Keep only the first pair byte in the high position. Ignore $843F.
80:E441  16   8   STA $000BDE       ; Override the earlier decode.
80:E445  16   8   STA $000BE0       ; Set previous to the same word.
80:E449  16   8   STA $000BE2       ; Set edge to that same word too. Return in M16/X8.
80:E44D  16   8   RTS
```

### 80:E515

Header restore, DBR $7F.

```asm
; Source    M   X   Instruction       Interpretation
80:E515   8   8   LDA $8410
80:E518   8   8   STA $001F83       ; $8410..13 to $00:1F83..86.
80:E51C   8   8   LDA $8411
80:E51F   8   8   STA $001F84
80:E523   8   8   LDA $8412
80:E526   8   8   STA $001F85
80:E52A   8   8   LDA $8413
80:E52D   8   8   STA $001F86
80:E531   8   8   LDA $8414
80:E534   8   8   STA $001F9A       ; $8414 to $00:1F9A.
80:E538   8   8   LDA $8415
80:E53B   8   8   STA $001F99       ; $8415 to $00:1F99.
80:E53F   8   8   LDA $8428
80:E542   8   8   STA $001F9C       ; $8428 to $00:1F9C.
80:E546   8   8   LDX #$11
80:E548   8   8   LDA $8416,X
80:E54B   8   8   STA $001F87,X     ; Copy eighteen bytes from $8416..27 to $00:1F87..98 in descending order.
80:E54F   8   8   DEX
80:E550   8   8   BPL $80:E548
80:E552   8   8   STZ $1F7B         ; Absolute STZ here uses $7F:1F7B.
80:E555   8   8   STZ $1F7E         ; Likewise $7F:1F7E. The similarly numbered globals in bank zero are untouched.
80:E558   8   8   RTS
```

### 80:E44E

Phase two, byte A and then word indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:E44E   8   8   REP #$10
80:E450   8  16   LDA $8401
80:E453   8  16   DEC A             ; Predecrement the remaining duration. Zero underflows to 255.
80:E454   8  16   BEQ $80:E45B      ; Only old one changes pair.
80:E456   8  16   STA $8401
80:E459   8  16   BRA $80:E48A      ; Keep the cursor, decode again.
```

### 80:E45B

Transition to the next pair.

```asm
; Source    M   X   Instruction       Interpretation
80:E45B   8  16   LDX $8408
80:E45E   8  16   INX
80:E45F   8  16   INX
80:E460   8  16   STX $8408         ; Write cursor plus two before any end test.
80:E463   8  16   LDA $8441,X
80:E466   8  16   AND #$3F
80:E468   8  16   STA $8401         ; Fetch and save the new duration even on termination.
80:E46B   8  16   CPX #$1BFE
80:E46E   8  16   BEQ $80:E475      ; Exact equality with byte offset $1BFE ends early.
80:E470   8  16   CPX $840D
80:E473   8  16   BCC $80:E48A      ; Otherwise continue only for unsigned cursor below the stored byte length.
80:E475   8  16   LDA #$04
80:E477   8  16   STA $8400         ; Phase four.
80:E47A   8  16   LDA $8402
80:E47D   8  16   STA $000BA6       ; Restore random low byte.
80:E481   8  16   LDA $8403
80:E484   8  16   STA $000BA7       ; Restore random high byte.
80:E488   8  16   BRA $80:E4C5      ; Clear held, previous and edge words on this same visit.
```

### 80:E48A

Current pair. Call bytes a and b in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:E48A   8  16   LDX $8408
80:E48D   8  16   LDA $8440,X
80:E490   8  16   AND #$CF
80:E492   8  16   STA $00
80:E494   8  16   LDA $8441,X
80:E497   8  16   LSR A
80:E498   8  16   LSR A
80:E499   8  16   AND #$10
80:E49B   8  16   ORA $00
80:E49D   8  16   STA $000BDF       ; High = (a AND $CF) OR ((b shifted right twice) AND $10).
80:E4A1   8  16   LDA $8440,X
80:E4A4   8  16   AND #$30
80:E4A6   8  16   STA $00
80:E4A8   8  16   LDA $8441,X
80:E4AB   8  16   AND #$80
80:E4AD   8  16   ORA $00
80:E4AF   8  16   STA $000BDE       ; Low = (a AND $30) OR (b AND $80).
80:E4B3   8  16   REP #$20
80:E4B5  16  16   LDA $000BE0
80:E4B9  16  16   EOR #$FFFF        ; Invert the previous held mask.
80:E4BC  16  16   AND $000BDE
80:E4C0  16  16   STA $000BE2       ; Rising edge = current AND inverse previous.
80:E4C4  16  16   RTS               ; M16/X16 through RTS to status restoration.
```

### 80:E4C5

Phase four, also entered by BRA with X16 on the end visit.

```asm
; Source    M   X   Instruction       Interpretation
80:E4C5   8   8   REP #$20
80:E4C7  16   8   LDA #$0000
80:E4CA  16   8   STA $000BDE       ; Clear three consecutive global words. Leave the random state untouched here.
80:E4CE  16   8   STA $000BE0
80:E4D2  16   8   STA $000BE2
80:E4D6  16   8   RTS               ; M16, indexes unchanged.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-shared-809390.md`
- `docs/parity/native-code/x1/x1-shared-808b90.md`
- `docs/parity/native-code/x1/x1-shared-8090c3.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `XSharp/Engine/Demos/DemoSession.cs`
- `XSharp/Engine/Demos/DemoController.cs`
- `XSharp/Engine/Demos/DemoFrame.cs`
- `tools/parity/test_x1_bank80_returns.py`
- `tools/parity/test_x1_attract_edges.py`
- `tools/parity/native_attract_inputs.py`
- `docs/parity/native-code/x1/x1-shared-809126.md`
- `docs/parity/native-code/x1/x1-shared-819fd7.md`

## Open questions

- Regression case. Run with both retained counter values. Test the extra byte after the source bank wraps. Check the first duration of 19 normally, then force each remaining duration to one immediately before expiry and compare every pair boundary with the source. A separate uninterrupted interpreter run took 8976 calls including initialization and termination. Synthetic cases check zero duration, the first-word override, the exact $1BFE stop and the two $7F absolute clears.
- DemoSession.TryResolveInput advances a flat input index per accepted host tick and enters Completed on the last input. DemoController has separate state restoration. A native attract adapter needs the header, first-visit override, old-mask edge and RNG restoration to reproduce these boundaries. Checking only DemoFrame.Input would miss changes in the random state.
- The original reader test isolates calls. The additional entrance_trace in test_x1_attract_edges.py stubs the prior fade, graphics uploads and concurrent job completion, leaving the actual stage index, dispatch and foreground scans intact. The controlled $55 fill, decimal clock 97 and RNG 21231 match the pre-read sample. Changing them to $A9, 255 and $1234 leaves the recorded clock and first two draws identical. The CPU probe stops before $81:8246. Start, death, pauses and scene changes can shorten or interrupt a demonstration. The adjacent alternative copy path is skipped. See native_attract_inputs.py for independent X2/X3 directories and duration checks.
- Regression case. In the first Snes9x sample the post-copy title state is visible at frame 8577, reset at 8604, the armed phase at 8667 and the first end-of-frame input at 8668. Use state, cursor and counter to align runs. These sample frames include waits and need not be adjacent CPU visits. The post-player input edges are a separate observation point from the reader, as detailed in x1-shared-819fd7.
