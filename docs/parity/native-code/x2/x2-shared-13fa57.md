# X2 — Cx4 check labels, status records and NMI gates

Entry `$13:FA57` at file offset `$09FA57` in the unheadered image. Each check supplies its own byte index in A before and after testing, with D=0, DBR=$06 and M8/X8. The prefix requests a label and one count in detailed mode only. A failing check emits a label again even if already shown. The suffix omits successful short-route rows. All other rows append a four-byte header and either six or twelve bytes to the staging queue. Destination $08F8 + 64×index means the repeated register check targets the same row. The result returns via RTS with M8/X8. Appended rows leave Y at the terminator offset, X at the new queue cursor and Z set from the terminating word. No cursor or index limit is tested here.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $C3 | 1 | NMITIMEN shadow shared with the Cx4 command wrappers. | `13:FAD0`, `13:FAD9` |
| D | $D8 | 1 | Check identifier reused for the label and row arithmetic. | `13:FA57`, `13:FA5D`, `13:FA6C`, `13:FA6F`, `13:FAA6` |
| D | $DA | 1 | Zero suppresses labels and rows for successes. | `13:FA59`, `13:FA77` |
| D | $A5 | 1 | Byte cursor before and after the four-byte header and selected words. | `13:FA99`, `13:FAC9` |
| Low WRAM | $0600+X | 4 | Status header, control byte, destination word and payload byte count. X is the incoming cursor. | `13:FA9B`, `13:FAA0`, `13:FAB5` |
| Low WRAM | $0604+X | 12 | Six or twelve bytes excluding the terminating zero word. X here denotes the incoming cursor. | `13:FABB`, `13:FAC0` |
| Low WRAM | $1F53 | 8 | One status byte per test, addressed by the test index. | `13:FA72` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:FA63` | `65 86 00` | encoded | `00:8665` | `13:FA62` | General text request $4C..53. |
| `13:FA69` | `80 81 00` | encoded | `00:8180` | `13:FA68` | Request exactly one scheduler count. |
| `13:FA7E` | `8F FA` | `13` | `13:FA8F` | `13:FA7D` | Detailed success requests six data bytes. |
| `13:FA87` | `65 86 00` | encoded | `00:8665` | `13:FA86` | Request the check label. In detailed mode this repeats the prefix. |
| `13:FA8D` | `8F FA` | `13` | `13:FA8F` | `13:FA8C` | Select the longer twelve-byte form. |
| `13:FAD3` | `7B E4 08` | encoded | `08:E47B` | `13:FAD2` | Force the enabled shadow to NMITIMEN. Other bits follow the current shadow. |
| `13:FADC` | `84 E4 08` | encoded | `08:E484` | `13:FADB` | Temporarily publish just bit zero of the shadow. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A2E0` | `0322E0` | `13:FABB` | 11 | 2 | 2 | 22 | Three words and a terminator, then six words and a terminator. Success and failure start at byte offsets zero and eight respectively. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:FA57

Prefix entered with the check index in A.

```asm
; Source    M   X   Instruction       Interpretation
13:FA57   8   8   STA $D8           ; Save the byte index for the label calculation.
13:FA59   8   8   LDA $DA
13:FA5B   8   8   BEQ $13:FA6E      ; Short route returns A=0 immediately.
13:FA5D   8   8   LDA $D8
13:FA5F   8   8   CLC               ; Clear carry before adding the label base.
13:FA60   8   8   ADC #$4C
13:FA62   8   8   JSL $008665       ; General text request $4C..53.
13:FA66   8   8   LDA #$01
13:FA68   8   8   JSL $008180       ; Request exactly one scheduler count.
13:FA6C   8   8   LDA $D8           ; Recover the index into A for detailed mode.
13:FA6E   8   8   RTS
```

### 13:FA6F

Status selection on the tail path of every test.

```asm
; Source    M   X   Instruction       Interpretation
13:FA6F   8   8   STA $D8           ; Save the index again. X now addresses its result.
13:FA71   8   8   TAX
13:FA72   8   8   LDA $1F53,X       ; Any nonzero byte represents a failure.
13:FA75   8   8   BNE $13:FA81
13:FA77   8   8   LDA $DA
13:FA79   8   8   BEQ $13:FA80      ; No row for a successful short check.
13:FA7B   8   8   LDA #$06
13:FA7D   8   8   JMP $FA8F         ; Detailed success requests six data bytes.
```

### 13:FA80

Silent success.

```asm
; Source    M   X   Instruction       Interpretation
13:FA80   8   8   RTS               ; Return with A=0 and Z set.
```

### 13:FA81

Failure in either mode.

```asm
; Source    M   X   Instruction       Interpretation
13:FA81   8   8   LDA $D8
13:FA83   8   8   CLC
13:FA84   8   8   ADC #$4C
13:FA86   8   8   JSL $008665       ; Request the check label. In detailed mode this repeats the prefix.
13:FA8A   8   8   LDA #$0C
13:FA8C   8   8   JMP $FA8F         ; Select the longer twelve-byte form.
```

### 13:FA8F

Status words at DBR:$A2E0.

```asm
; Source    M   X   Instruction       Interpretation
13:FA8F   8   8   CMP #$06
13:FA91   8   8   BNE $13:FA97      ; Only six selects the first list.
13:FA93   8   8   LDY #$00
13:FA95   8   8   BRA $13:FA99      ; Success starts at index zero.
```

### 13:FA97

Write the command header, then the selected words.

```asm
; Source    M   X   Instruction       Interpretation
13:FA97   8   8   LDY #$08          ; Failure list starts at the next word after the first terminator.
13:FA99   8   8   LDX $A5           ; Append at the existing byte cursor.
13:FA9B   8   8   STA $0603,X       ; Declared payload length in bytes.
13:FA9E   8   8   LDA #$80
13:FAA0   8   8   STA $0600,X       ; Control byte $80 precedes a two-byte destination and the count.
13:FAA3   8   8   INX
13:FAA4   8   8   REP #$20          ; Widen A while keeping both indexes narrow.
13:FAA6  16   8   LDA $D8
13:FAA8  16   8   AND #$00FF        ; Mask the high adjacent byte before six doublings.
13:FAAB  16   8   ASL A
13:FAAC  16   8   ASL A
13:FAAD  16   8   ASL A
13:FAAE  16   8   ASL A
13:FAAF  16   8   ASL A
13:FAB0  16   8   ASL A
13:FAB1  16   8   CLC
13:FAB2  16   8   ADC #$08F8        ; Compute $08F8 + 64 times the check number.
13:FAB5  16   8   STA $0600,X
13:FAB8  16   8   INX
13:FAB9  16   8   INX
13:FABA  16   8   INX
13:FABB  16   8   LDA $A2E0,Y       ; Read one word from $06:A2E0+Y.
13:FABE  16   8   BEQ $13:FAC9      ; Zero terminates without copying it.
13:FAC0  16   8   STA $0600,X       ; Copy a word, advance byte offsets by two.
13:FAC3  16   8   INX
13:FAC4  16   8   INX
13:FAC5  16   8   INY
13:FAC6  16   8   INY
13:FAC7  16   8   BRA $13:FABB
```

### 13:FAC9

Finish the row.

```asm
; Source    M   X   Instruction       Interpretation
13:FAC9  16   8   STX $A5           ; Publish the end cursor and restore M8.
13:FACB  16   8   SEP #$20
13:FACD   8   8   RTS
```

### 13:FACE

After a test.

```asm
; Source    M   X   Instruction       Interpretation
13:FACE   8   8   LDA #$80
13:FAD0   8   8   TSB $C3           ; Set the NMI bit in the shadow.
13:FAD2   8   8   JSL $08E47B       ; Force the enabled shadow to NMITIMEN. Other bits follow the current shadow.
13:FAD6   8   8   RTS
```

### 13:FAD7

Before a test.

```asm
; Source    M   X   Instruction       Interpretation
13:FAD7   8   8   LDA #$80
13:FAD9   8   8   TRB $C3           ; Clear the NMI bit in the shadow.
13:FADB   8   8   JSL $08E484       ; Temporarily publish just bit zero of the shadow.
13:FADF   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression isolates calls to the general text and delay services while running the native status writer with a nonzero initial cursor. Successful checks in short mode append nothing. The same check in detailed mode appends ten bytes. A failure appends sixteen and can issue a second label. Another case verifies the next destination at $0938.
- The test seeds NMITIMEN shadow $B1. The disable and restore pair requests $01 and $B1 at $4200. It would enable NMI on return even if bit seven had been clear on entry. Compare this pair and the repeated prefix against the X2NormalNmiWorkPlanner normal-frame scope before using that budget here.
- Queue consumption, label rendering, interrupts between calls and the appearance of the resulting status remain unmeasured. The word records are identified by their readers and extents only.
