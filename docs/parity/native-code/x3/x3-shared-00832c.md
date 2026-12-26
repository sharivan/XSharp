# X3 — Opening palette sequence and the interrupted index push

$00:832C (headerless file offset $00032C). Task zero continues after the 30-count suspension at $00:8329. With D=0, DBR=$06, binary M8 X8 and the task stack active, it walks a brightness-related shadow, copies six 32-byte bands and transfers directly to the scripted sequence. An interruption inside the band loop skips the saved index pull. That difference survives entry to $00:885C.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Temporary packed row across the 32-byte copy. | `00:835B`, `00:8370` |
| Low WRAM | $00A1 | 1 | Palette request value $20 on a completed copy. | `00:836E` |
| Low WRAM | $00A8 | 2 | The high nibble of the OR drives interruption. | `00:83C2`, `00:83C5` |
| Low WRAM | $00B4 | 1 | Initial brightness $0F, then forced blank $80. | `00:832E`, `00:83A4` |
| Low WRAM | $00CA | 1 | Color-math shadow. $BF on the ramps, zero during copying and at the handoff. | `00:8332`, `00:834E`, `00:8387`, `00:83A9` |
| Low WRAM | $00CB | 3 | Encoded component shadows. $CB also supplies the point at which to resume. | `00:833C`, `00:833E`, `00:8340`, `00:8389`, `00:8397`, `00:8399`, `00:839B`, `00:83AD`, `00:83AF`, `00:83B1` |
| Low WRAM | $0340 | 32 | Copy target. The measured source bands begin at $0380, $03A0, $03C0, $03A0, $0380 and $0360. | `00:8362`, `00:8365` |
| Low WRAM | $1FAE | 1 | Temporary input latch. Cleared before the outer dispatch. | `00:83BD`, `00:83CC`, `00:83B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:832A` | `6E 81` | `00` | `00:816E` | `00:8329` | Prior 30-count wait. |
| `00:8345` | `6E 81` | `00` | `00:816E` | `00:8344` | Two-count wait. |
| `00:8348` | `BD 83` | `00` | `00:83BD` | `00:8347` | Inspect the interruption input. |
| `00:8353` | `6E 81` | `00` | `00:816E` | `00:8352` | Twenty-eight counts. |
| `00:8375` | `6E 81` | `00` | `00:816E` | `00:8374` | Table-driven count. |
| `00:8378` | `BD 83` | `00` | `00:83BD` | `00:8377` | Second interruption site. |
| `00:8383` | `6E 81` | `00` | `00:816E` | `00:8382` | Fifty counts. |
| `00:839E` | `62 81` | `00` | `00:8162` | `00:839D` | Single-count ramp step. |
| `00:83A7` | `62 81` | `00` | `00:8162` | `00:83A6` | Last one-count suspension. |
| `00:83B7` | `5C 88` | `00` | `00:885C` | `00:83B6` | Enter the outer sequence without creating a return link. |
| `00:83D0` | `67 85` | `00` | `00:8567` | `00:83CF` | Command queue helper. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8081` | `030081` | `00:8358` | 6 | 1 | 1 | 6 | Packed source displacement and delay. Iteration order is reversed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8327

First ramp and interruption polls.

```asm
; Source    M   X   Instruction       Interpretation
00:8327   8   8   LDA #$1E
00:8329   8   8   JSR $816E         ; The preceding wait is outside the measured $832C suffix.
00:832C   8   8   LDA #$0F          ; Set the brightness shadow to 15.
00:832E   8   8   STA $B4
00:8330   8   8   LDA #$BF
00:8332   8   8   STA $CA           ; Set the color-math shadow.
00:8334   8   8   LDY #$20
00:8336   8   8   DEY               ; First Y value $1F. Zero ends the loop without another delay.
00:8337   8   8   BEQ $00:834E
00:8339   8   8   TYA
00:833A   8   8   ORA #$E0
00:833C   8   8   STA $CB           ; Write the same encoded component to three shadows, descending $FF through $E1.
00:833E   8   8   STA $CC
00:8340   8   8   STA $CD
00:8342   8   8   LDA #$02
00:8344   8   8   JSR $816E         ; The real yield preserves the index and consumes the count in A.
00:8347   8   8   JSR $83BD
00:834A   8   8   BNE $00:8385      ; Nonzero goes directly to the return ramp.
00:834C   8   8   BRA $00:8336
```

### 00:834E

Second phase, with the low nibble as delay.

```asm
; Source    M   X   Instruction       Interpretation
00:834E   8   8   STZ $CA
00:8350   8   8   LDA #$1C          ; Pause for 28 counts before indexing the six-byte table.
00:8352   8   8   JSR $816E
00:8355   8   8   LDY #$05
00:8357   8   8   PHY               ; Push one byte. The taken branch at $837A bypasses the matching PLY.
00:8358   8   8   LDA $8081,Y       ; Read $06:8086 down to $06:8081.
00:835B   8   8   STA $00
00:835D   8   8   AND #$F0          ; The upper nibble is already a source displacement.
00:835F   8   8   TAX
00:8360   8   8   LDY #$00
00:8362   8   8   LDA $0300,X       ; Copy 32 ascending bytes, regardless of the previous or next source band.
00:8365   8   8   STA $0340,Y
00:8368   8   8   INX
00:8369   8   8   INY
00:836A   8   8   CPY #$20
00:836C   8   8   BCC $00:8362
00:836E   8   8   STY $A1           ; Publish $20 in the palette request shadow.
00:8370   8   8   LDA $00
00:8372   8   8   AND #$0F
00:8374   8   8   JSR $816E         ; Delays in visitation order are 5, 2, 4, 2, 5 and 1.
00:8377   8   8   JSR $83BD
00:837A   8   8   BNE $00:8385      ; Interrupting here leaves the original table index on the stack.
00:837C   8   8   PLY               ; Only the uninterrupted path restores and decrements Y.
00:837D   8   8   DEY
00:837E   8   8   BPL $00:8357
00:8380   8   8   LDA #$32
00:8382   8   8   JSR $816E         ; The extra 50-count wait follows all six copies.
```

### 00:8385

Resume from the current shadow.

```asm
; Source    M   X   Instruction       Interpretation
00:8385   8   8   LDA #$BF
00:8387   8   8   STA $CA
00:8389   8   8   LDA $CB           ; Use the previous low five bits.
00:838B   8   8   AND #$1F
00:838D   8   8   DEC A             ; Decrement is undone by INY before the first comparison.
00:838E   8   8   TAY
00:838F   8   8   INY
00:8390   8   8   CPY #$1F          ; Stop on $1F before writing it.
00:8392   8   8   BEQ $00:83A2
00:8394   8   8   TYA
00:8395   8   8   ORA #$E0
00:8397   8   8   STA $CB           ; Set the three components, then request one count.
00:8399   8   8   STA $CC
00:839B   8   8   STA $CD
00:839D   8   8   JSR $8162
00:83A0   8   8   BRA $00:838F
```

### 00:83A2

Force blank and enter the sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:83A2   8   8   LDA #$80
00:83A4   8   8   STA $B4           ; Write $80 to the brightness shadow.
00:83A6   8   8   JSR $8162         ; One final yield.
00:83A9   8   8   STZ $CA
00:83AB   8   8   LDA #$E0
00:83AD   8   8   STA $CB           ; Set all three component shadows to $E0.
00:83AF   8   8   STA $CC
00:83B1   8   8   STA $CD
00:83B3   8   8   STZ $1FAE         ; Clear the temporary stage byte used by the interruption test.
00:83B6   8   8   JMP $885C         ; No matching RTS here. The outer dispatcher inherits S.
```

### 00:83BD

Interruption helper.

```asm
; Source    M   X   Instruction       Interpretation
00:83BD   8   8   LDA $1FAE         ; A prior nonzero latch returns Z clear immediately.
00:83C0   8   8   BNE $00:83D4
00:83C2   8   8   LDA $00A8
00:83C5   8   8   ORA $00A9         ; Either supplied byte can set one of the high four bits.
00:83C8   8   8   AND #$F0
00:83CA   8   8   BEQ $00:83D4      ; Zero returns to the caller with Z set.
00:83CC   8   8   STA $1FAE         ; Preserve the mask until the force-blank path clears it.
00:83CF   8   8   JSR $8567         ; Enqueue the existing command, then force A=1 and Z clear.
00:83D2   8   8   LDA #$01
00:83D4   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-shared-008561.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. test_x3_boot_tail.py executes this suffix with immediate returns for the two wait services. Without interruption, requests total 190 counts and S returns to $013F at $885C. With a high input bit on wait call one, three counts suffice and no band is copied. At calls 33, 36 and 38, one, four and six bands complete. S is then $013E, with the unpulled Y at $013F equal to 5, 2 or 0. These are requested counts, not measured video frames.
- The complete startup tests keep these input bytes clear. Their Start diversion comes later through $AD. Do not infer the orphaned stack byte on the latter route. X3StageOpening quantifies a specific stage-ready phase and does not establish these earlier wait counts. Verify the interruption timing and stack handoff on an interrupt-driven system before using them for a movie clock.
