# X2 — Overdrive Ostrich decision rows, forced volleys and retry limits

Entry `$08:EA62` at file offset `$046A62` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. The primary actor in live mode 2 goes through $08:E97D and $08:E98B. The preamble sets +$30=1 on zero seven-bit player HP and restores presentation bits 1–3 in +$11 from +$33. Action zero reaches this decision from the first word at $08:EA52. A cleared display byte leaves without drawing. Otherwise the actor draws first, even when low HP forces a volley. With HP masked to seven bits, 11 and above select $06:CF40 and lower values select $06:CF50. Both rows map low nibble 0–3 to Run and 4–7 to Hop. Single spans 8–12 at normal HP and 8–10 at low HP. The remaining values select Volley. A higher player redirects Single to Volley only after recording the original choice. Each selected action starts at step zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Active action displacement. | `08:E989`, `08:EA68`, `08:EA88`, `08:EA9D`, `08:EAD3`, `08:EAF0` |
| Type 3 ID $35 at D | +$03 | 1 | Next step starts at zero. | `08:EA6A`, `08:EA8A`, `08:EA9F`, `08:EAD5` |
| Type 3 ID $35 at D | +$08 | 2 | Boss integer Y. | `08:EAE8` |
| Type 3 ID $35 at D | +$0E | 1 | Previous display byte after clearing the sign bit. | `08:EA62` |
| Type 3 ID $35 at D | +$20 | 2 | Standing descriptor restored by the table path. | `08:EAF7` |
| Type 3 ID $35 at D | +$27 | 1 | Masked HP controls the choice row. | `08:EA74` |
| Type 3 ID $35 at D | +$3C | 1 | Eight-bit count of repeated choices. | `08:EA8C`, `08:EAA3`, `08:EAB4`, `08:EABD`, `08:EAC5`, `08:EAD1` |
| Type 3 ID $35 at D | +$3D | 1 | Recorded pre-redirect choice. | `08:EA86`, `08:EA8F`, `08:EA9B`, `08:EAB0`, `08:EACB`, `08:EACF` |
| Type 3 ID $35 at D | +$3E | 1 | Negative initial sentinel or remaining volleys. | `08:EA7C`, `08:EA82`, `08:EA95`, `08:EAA5`, `08:EADD` |
| Low WRAM | $09D6 | 2 | Random state advanced once per attempt. | `08:EA6D` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `08:EAE5` |
| Low WRAM | $1FAD | 1 | Stage 7 selects the smaller repeat limit. | `08:EAB6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EA52` | `62 EA` | `08` | `08:EA62` | `08:E98B` | Choose the next action. |
| `08:EA5E` | `B8 F0` | `08` | `08:F0B8` | `08:E98B` | Leave and wait for the return runner. |
| `08:EA60` | `13 F1` | `08` | `08:F113` | `08:E98B` | Direct player-alignment entry also reached from Leave step 4. |
| `08:EAF5` | `06 CF` | `06` | `06:CF06` | `08:EAF4` | Bank $06 standing descriptor. |
| `08:EA6E` | `42 CB 08` | encoded | `08:CB42` | `08:EA6D` | Advance $09D6 once on every attempt, including retries. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CF40` | `034F40` | `08:EAAD` | 32 | 1 | 1 | 32 | Two 16-byte rows of even action displacements, normal HP followed by low HP. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E989

Live primary and action dispatch anchor

```asm
; Source    M   X   Instruction       Interpretation
08:E989   8   8   LDX $02           ; Use the action as a byte displacement, shared with the existing projectile review.
08:E98B   8   8   JSR ($EA52,X)     ; The selected routine returns to the receiver at $08:E98E.
```

### 08:EA62

Check the surviving display flags

```asm
; Source    M   X   Instruction       Interpretation
08:EA62   8   8   LDA $0E           ; $00:D21F has already cleared bit 7. $80 alone therefore reaches this point as zero.
08:EA64   8   8   BNE $08:EA6D      ; A remaining low bit admits a draw.
08:EA66   8   8   LDA #$0C
08:EA68   8   8   STA $02           ; Request Leave without touching history or random state.
08:EA6A   8   8   STZ $03           ; Clear its step.
08:EA6C   8   8   RTS               ; Return to the live receiver.
```

### 08:EA6D

Draw and test the low-health override

```asm
; Source    M   X   Instruction       Interpretation
08:EA6D   8   8   JSL $08CB42       ; Advance $09D6 once on every attempt, including retries.
08:EA71   8   8   AND #$0F          ; Keep the low nibble.
08:EA73   8   8   TAX               ; X retains the candidate index through the HP checks.
08:EA74   8   8   LDA $27
08:EA76   8   8   AND #$7F          ; Discard the high HP flag.
08:EA78   8   8   CMP #$0B
08:EA7A   8   8   BPL $08:EAAD      ; HP ≥11 uses the first row, skipping both overrides.
08:EA7C   8   8   LDA $3E
08:EA7E   8   8   BPL $08:EA8F      ; With low HP, a negative count starts a forced series.
08:EA80   8   8   LDA #$03
08:EA82   8   8   STA $3E           ; Store three future repetitions.
08:EA84   8   8   LDA #$0A
08:EA86   8   8   STA $3D           ; Record Volley as the history.
08:EA88   8   8   STA $02           ; Commit Volley immediately.
08:EA8A   8   8   STZ $03
08:EA8C   8   8   STZ $3C           ; Clear the repeat counter.
08:EA8E   8   8   RTS               ; Exit before the common standing pointer write.
```

### 08:EA8F

Continue a forced or table-started volley series

```asm
; Source    M   X   Instruction       Interpretation
08:EA8F   8   8   LDA $3D
08:EA91   8   8   CMP #$0A          ; Check the recorded choice.
08:EA93   8   8   BNE $08:EAA8      ; Other actions fall through to the low HP row.
08:EA95   8   8   LDA $3E
08:EA97   8   8   BEQ $08:EAA8      ; An exhausted series also returns to the table.
08:EA99   8   8   LDA #$0A
08:EA9B   8   8   STA $3D
08:EA9D   8   8   STA $02           ; Continue Volley with a zero step.
08:EA9F   8   8   STZ $03
08:EAA1   8   8   LDA #$03
08:EAA3   8   8   STA $3C           ; Force the repeat count to 3.
08:EAA5   8   8   DEC $3E           ; Consume one continuation.
08:EAA7   8   8   RTS               ; Return with the old collision pointer.
```

### 08:EAA8

Row selection and repeat handling outside stage 7

```asm
; Source    M   X   Instruction       Interpretation
08:EAA8   8   8   TXA
08:EAA9   8   8   CLC
08:EAAA   8   8   ADC #$10          ; Add 16 to select the low HP row.
08:EAAC   8   8   TAX
08:EAAD   8   8   LDA $CF40,X       ; Fetch the action byte at X in [0,32).
08:EAB0   8   8   CMP $3D
08:EAB2   8   8   BNE $08:EACF      ; A changed choice clears the repeat counter.
08:EAB4   8   8   INC $3C           ; Count a matching candidate before deciding whether to redraw.
08:EAB6   8   8   LDA $1FAD
08:EAB9   8   8   CMP #$07
08:EABB   8   8   BEQ $08:EAC5      ; Stage 7 has a smaller limit.
08:EABD   8   8   LDA $3C
08:EABF   8   8   CMP #$04          ; Compare the incremented byte against 4.
08:EAC1   8   8   BPL $08:EA6D      ; N clear repeats the draw, retaining the incremented counter.
08:EAC3   8   8   BRA $08:EACB      ; Otherwise reuse the existing choice.
```

### 08:EAC5

Stage 7 retry and shared acceptance

```asm
; Source    M   X   Instruction       Interpretation
08:EAC5   8   8   LDA $3C
08:EAC7   8   8   CMP #$03          ; Compare against 3 instead.
08:EAC9   8   8   BPL $08:EA6D      ; BPL uses bit 7 of the byte difference. At $83 the difference is $80.
08:EACB   8   8   LDA $3D           ; The accepted repeat preserves the prior choice.
08:EACD   8   8   BRA $08:EAD3      ; Join the action store without resetting the count.
```

### 08:EACF

Record the candidate before the player-height redirect

```asm
; Source    M   X   Instruction       Interpretation
08:EACF   8   8   STA $3D           ; Record the new table choice.
08:EAD1   8   8   STZ $3C           ; Reset repeats only for a changed candidate.
08:EAD3   8   8   STA $02           ; Commit the active action.
08:EAD5   8   8   STZ $03           ; Clear its step.
08:EAD7   8   8   CMP #$0A
08:EAD9   8   8   BNE $08:EADF      ; Only a table Volley refreshes the continuation count here.
08:EADB   8   8   LDA #$03
08:EADD   8   8   STA $3E           ; Store 3. A now also contains 3 and skips the Single test.
08:EADF   8   8   CMP #$08          ; Check Single.
08:EAE1   8   8   BNE $08:EAF2
08:EAE3   8   8   REP #$20
08:EAE5  16   8   LDA $09E0
08:EAE8  16   8   CMP $08           ; Compute N from player Y minus boss Y using word A.
08:EAEA  16   8   SEP #$20
08:EAEC   8   8   BPL $08:EAF2      ; Equality keeps Single.
08:EAEE   8   8   LDA #$0A
08:EAF0   8   8   STA $02           ; A higher player replaces only the active action with Volley.
08:EAF2   8   8   REP #$20
08:EAF4  16   8   LDA #$CF06        ; Load the standing collision descriptor in bank $06.
08:EAF7  16   8   STA $20           ; Both ordinary and redirected table choices restore the descriptor.
08:EAF9  16   8   SEP #$20
08:EAFB   8   8   RTS               ; Return to the live receiver with M8 X8.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x2_banks15_29.py`
- `tools/parity/test_x2_bank08_ostrich_decisions.py`

## Open questions

- The probe covers all 16 draws with HP 10, 11, 138 and 139 and player Y one above, equal to or one below the boss. On a redirected Single, +$02=10 and +$3D=8 while the old +$3E survives. A table Volley sets +$3E=3. A negative +$3E at low HP forces Volley and three continuations, each consuming a draw. Forced returns leave the shape pointer untouched. Only the table path restores $06:CF06. The ordinary post-action receiver begins at $08:E98E.
- OverdriveOstrichControl.Choose has the same rows, draw order, redirect and limits for standard stage 7 and rematch stage 12. The ROM uses stage==7 versus every other stage. The C# method uses Rematch and an integer repeat count. A synthetic fixed generator state $0001 gets through the CPU signed difference after exactly 129 draws at the retry boundary. The managed comparison would continue beyond that count. This is a directed control, with no demonstrated live hang.
- Using the recurrence in RNG.NextValue and the reset seed $0D37 gives a cycle of 43,534 states excluding $0001. Neither row produces more than seven identical consecutive choices on that stream. A real CPU reroll starting at $48EA with a saturated Hop history rejects seven Hop draws and accepts Volley on draw eight, leaving $179D. This bound assumes uninterrupted generator use without replacing the seed during the retry loop.
- Action $0E directly targets the same player-alignment code as action $0C step 4. Both directed dispatches reach (6176,775) facing left with upward rate −1280. The preceding $0C step 2 normally selects step 4. A natural producer of action $0E remains to be identified.
