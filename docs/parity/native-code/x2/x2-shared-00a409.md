# X2 — Stage 03/5 fixed-color sweep and paired actor requests

Entry `$00:A409` at file offset `$002409` in the unheadered image. This is phase two of the indirect COLDATA animation following the stage 03 checkpoint-five setup. $00:A3BD calls by $D4, then $00:A3EB jumps by $D5. Both selectors are byte offsets into bank-zero word tables. D=0, DBR=$06, M8/X8. The six inner phases use a 60-visit wait, seven odd logic ticks to open the band, 23 odd ticks to reach maximum intensity, another 60 visits, 31 odd ticks back to minimum, then a 30-visit delay. Counters advance by scene visit. Only color changes require odd $09CC. The two invocations of $00:A6C6 can fail independently. All inner exits return short to $00:A3C2 with byte widths and no shared flag result.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D=0 | $D4 | 1 | Outer byte offset zero, two or four along this path. | `00:A3BD`, `00:A3E6`, `00:A4B1` |
| D=0 | $D5 | 1 | First-visit latch in phase zero, even offset into the color sequence in phase two. | `00:A3D0`, `00:A3D9`, `00:A3E8`, `00:A3EB`, `00:A406`, `00:A439`, `00:A466`, `00:A46F`, `00:A49E`, `00:A4B3` |
| D=0 | $DE | 1 | Sweep edge 12, 10, 8, 6, 4, 2, 0, then $FE. | `00:A402`, `00:A40F`, `00:A42B`, `00:A42D`, `00:A42F` |
| D=0 | $E0 | 1 | Visit counter, independent of the parity test. | `00:A3E2`, `00:A3FC`, `00:A462`, `00:A469`, `00:A49A`, `00:A4A1`, `00:A4AD` |
| Low WRAM | $09CC | 1 | Logic parity used for the three color edits. | `00:A409`, `00:A43C`, `00:A472` |
| Low WRAM | $1E59 | 1 | Scene byte written on the first visit. | `00:A3D6` |
| WRAM bank $7F | $E200 | 1 | Opening 56-line source. Held at $E0 after phase-four visits. | `00:A411`, `00:A44B`, `00:A454` |
| WRAM bank $7F | $E201 | 13 | Thirteen interior eight-line sources. The following one-line source $E20E is never edited here. | `00:A415`, `00:A41C`, `00:A425`, `00:A444`, `00:A44B`, `00:A458`, `00:A47A`, `00:A47F`, `00:A486` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A3C8` | `D0 A3` | `00` | `00:A3D0` | `00:A3BF` | Outer offset 0. |
| `00:A3CA` | `EB A3` | `00` | `00:A3EB` | `00:A3BF` | Outer offset 2. |
| `00:A3F0` | `FC A3` | `00` | `00:A3FC` | `00:A3ED` | Inner offset 0. |
| `00:A3F2` | `09 A4` | `00` | `00:A409` | `00:A3ED` | Inner offset 2. |
| `00:A3F4` | `3C A4` | `00` | `00:A43C` | `00:A3ED` | Inner offset 4. |
| `00:A3F6` | `69 A4` | `00` | `00:A469` | `00:A3ED` | Inner offset 6. |
| `00:A3F8` | `72 A4` | `00` | `00:A472` | `00:A3ED` | Inner offset 8. |
| `00:A3FA` | `A1 A4` | `00` | `00:A4A1` | `00:A3ED` | Inner offset 10. |
| `00:A3DD` | `64 DC 08` | encoded | `08:DC64` | `00:A3DC` | Save the previous player state and request state $18 through $08:DC64. |
| `00:A434` | `49 85 00` | encoded | `00:8549` | `00:A433` | Queue a single nonspatial request. |
| `00:A491` | `C6 A6` | `00` | `00:A6C6` | `00:A490` | Attempt type $6B with argument eight. |
| `00:A496` | `C6 A6` | `00` | `00:A6C6` | `00:A495` | Attempt type $6B with argument ten regardless of prior success. |
| `00:A4A8` | `57 84 00` | encoded | `00:8457` | `00:A4A7` | Pass request $2F to the regular control wrapper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A3BD

Outer dispatch from the existing scene review.

```asm
; Source    M   X   Instruction       Interpretation
00:A3BD   8   8   LDX $D4           ; $D4 indexes the outer phase in bytes.
00:A3BF   8   8   JSR ($A3C8,X)     ; Return to $00:A3C2 for actor and display work.
```

### 00:A3D0

Initial two visits before the color sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A3D0   8   8   LDA $D5
00:A3D2   8   8   BNE $00:A3DC      ; The second call takes the transition.
00:A3D4   8   8   LDA #$04
00:A3D6   8   8   STA $1E59         ; Write four to the shared scene byte.
00:A3D9   8   8   INC $D5           ; Mark the first visit.
00:A3DB   8   8   RTS
```

### 00:A3DC

Player transition and timer setup.

```asm
; Source    M   X   Instruction       Interpretation
00:A3DC   8   8   JSL $08DC64       ; Save the previous player state and request state $18 through $08:DC64.
00:A3E0   8   8   LDA #$3C
00:A3E2   8   8   STA $E0           ; Delay 60 visits.
00:A3E4   8   8   LDA #$02
00:A3E6   8   8   STA $D4           ; Select the inner phase family.
00:A3E8   8   8   STZ $D5           ; Start on offset zero.
00:A3EA   8   8   RTS
```

### 00:A3EB

Inner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:A3EB   8   8   LDX $D5           ; Six offsets from zero through ten.
00:A3ED   8   8   JMP ($A3F0,X)     ; Jump within bank zero without another stacked return.
```

### 00:A3FC

Phase zero. Wait for the first edge.

```asm
; Source    M   X   Instruction       Interpretation
00:A3FC   8   8   DEC $E0           ; Count every visit.
00:A3FE   8   8   BNE $00:A408
00:A400   8   8   LDA #$0C
00:A402   8   8   STA $DE           ; First moving edge is indirect source twelve.
00:A404   8   8   LDA #$02
00:A406   8   8   STA $D5           ; Select the opening sweep.
00:A408   8   8   RTS
```

### 00:A409

Phase two. Open the band on odd logic ticks.

```asm
; Source    M   X   Instruction       Interpretation
00:A409   8   8   LDA $09CC
00:A40C   8   8   LSR A             ; Carry receives the low bit.
00:A40D   8   8   BCC $00:A43B      ; Even ticks leave all sources untouched.
00:A40F   8   8   LDX $DE
00:A411   8   8   BEQ $00:A419      ; Keep entry zero at $E0.
00:A413   8   8   LDA #$E6
00:A415   8   8   STA $7FE200,X     ; At a nonzero edge install intensity six.
00:A419   8   8   INX
00:A41A   8   8   LDA #$E8
00:A41C   8   8   STA $7FE200,X     ; Intensity eight starts one entry later.
00:A420   8   8   INX
00:A421   8   8   CPX #$0E
00:A423   8   8   BEQ $00:A42B      ; Exclude index fourteen.
00:A425   8   8   STA $7FE200,X     ; Fill through thirteen.
00:A429   8   8   BRA $00:A420
```

### 00:A42B

Phase two. Advance the edge.

```asm
; Source    M   X   Instruction       Interpretation
00:A42B   8   8   DEC $DE           ; Subtract two in separate byte operations.
00:A42D   8   8   DEC $DE
00:A42F   8   8   BPL $00:A43B      ; $FE marks completion after seven adjustments.
00:A431   8   8   LDA #$29
00:A433   8   8   JSL $008549       ; Queue a single nonspatial request.
00:A437   8   8   LDA #$04
00:A439   8   8   STA $D5           ; Select the brighter phase.
00:A43B   8   8   RTS
```

### 00:A43C

Phase four. Saturate each byte independently.

```asm
; Source    M   X   Instruction       Interpretation
00:A43C   8   8   LDA $09CC
00:A43F   8   8   LSR A
00:A440   8   8   BCC $00:A468      ; Skip even ticks.
00:A442   8   8   LDX #$0D          ; Start at thirteen. Entry fourteen is outside the loop.
00:A444   8   8   LDA $7FE200,X
00:A448   8   8   INC A
00:A449   8   8   BEQ $00:A44F      ; Skip a store on $FF to zero wrap.
00:A44B   8   8   STA $7FE200,X     ; Otherwise commit the new byte.
00:A44F   8   8   DEX
00:A450   8   8   BPL $00:A444      ; Include zero.
00:A452   8   8   LDA #$E0
00:A454   8   8   STA $7FE200       ; Restore the first entry to intensity zero.
00:A458   8   8   LDA $7FE201
00:A45C   8   8   CMP #$FF
00:A45E   8   8   BNE $00:A468      ; Entry one alone controls the exit.
00:A460   8   8   LDA #$3C
00:A462   8   8   STA $E0           ; Wait another 60 visits.
00:A464   8   8   LDA #$06
00:A466   8   8   STA $D5           ; Select offset six.
00:A468   8   8   RTS
```

### 00:A469

Phase six. Wait while the band is bright.

```asm
; Source    M   X   Instruction       Interpretation
00:A469   8   8   DEC $E0           ; Count even and odd visits.
00:A46B   8   8   BNE $00:A471
00:A46D   8   8   LDA #$08
00:A46F   8   8   STA $D5           ; Select the return sweep.
00:A471   8   8   RTS
```

### 00:A472

Phase eight. Replicate the dimmed last interior entry.

```asm
; Source    M   X   Instruction       Interpretation
00:A472   8   8   LDA $09CC
00:A475   8   8   LSR A
00:A476   8   8   BCC $00:A4A0      ; Wait for an odd tick.
00:A478   8   8   LDX #$0D
00:A47A   8   8   LDA $7FE200,X     ; Read index thirteen exactly once.
00:A47E   8   8   DEC A             ; Decrement once with byte wrap.
00:A47F   8   8   STA $7FE200,X     ; Store the same result in thirteen through one.
00:A483   8   8   DEX
00:A484   8   8   BNE $00:A47F      ; Terminate before index zero.
00:A486   8   8   LDA $7FE201
00:A48A   8   8   CMP #$E0
00:A48C   8   8   BNE $00:A4A0      ; Repeat until entry one is exactly $E0.
00:A48E   8   8   LDA #$08
00:A490   8   8   JSR $A6C6         ; Attempt type $6B with argument eight.
00:A493   8   8   LDA #$0A
00:A495   8   8   JSR $A6C6         ; Attempt type $6B with argument ten regardless of prior success.
00:A498   8   8   LDA #$1E
00:A49A   8   8   STA $E0           ; Next wait lasts 30 visits.
00:A49C   8   8   LDA #$0A
00:A49E   8   8   STA $D5           ; Select offset ten.
00:A4A0   8   8   RTS
```

### 00:A4A1

Phase ten. Leave the color sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A4A1   8   8   DEC $E0           ; Decrement before testing.
00:A4A3   8   8   BNE $00:A4B5
00:A4A5   8   8   LDA #$2F
00:A4A7   8   8   JSL $008457       ; Pass request $2F to the regular control wrapper.
00:A4AB   8   8   LDA #$1E
00:A4AD   8   8   STA $E0           ; Seed 30 for the next outer phase.
00:A4AF   8   8   LDA #$04
00:A4B1   8   8   STA $D4           ; Switch to $D4=4.
00:A4B3   8   8   STZ $D5           ; Rewind the nested selector.
00:A4B5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression reaches $00:A3C2 after each visit. It checks both parities, every intermediate color entry, waits, the single command at the end of the sweep and actor requests $6B/08 and $6B/0A in order. A second case seeds unequal rows. The brighter phase increments each byte separately with a guard for $FF, while the dimmer phase replaces thirteen bytes with the single decremented value of row thirteen. Full actor records still advance to the final delay.
- SnesWindowColorFrame.Configure accepts a single main-screen mask and one RGB triple alongside its per-row window arrays. This scene changes both TM and COLDATA within the field. The direct table helper cannot by itself resolve the fifteen indirect addresses. Compare a live row at lines 56, 64, 152 and 160 with a renderer supplied those row-specific inputs.
- The probe isolates the $00:8457 request and stops before scene actor processing. Confirm the correlation of $09CC with the task scheduler and count interruptions and actor-side effects before translating these counts to display frames.
