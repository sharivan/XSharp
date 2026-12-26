# X3 — Virus entrance transfer order and repeated palette word

$05:A00B (headerless file offset $02A00B). The $60 actor dispatches step two through the word at $05:9FA8 to $05:9FCB. The opening code in x3-event-20 sets world coordinates, box $06:EDAF and HP $40. This continuation initializes one palette word in three adjacent positions, pairs the directory bytes in x3-shared-05a216 and submits the first transfer. D addresses the actor, M=X=8, DBR=$06. The short load at $05:A291 uses that bank even though the two intervening long reads at $05:A018 and $05:A022 use bank $08.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute | $0894 | 2 | Selector zero followed by one. The second byte is set after the color helper returns. | `05:A00B`, `05:A015` |
| Absolute | $0302 | 6 | Three matched words. The adjacent background entries remain untouched by this helper. | `05:A294`, `05:A29A`, `05:A2A0` |
| Absolute | $00A1 | 1 | Palette update request incremented with byte wraparound. | `05:A2A5` |
| Absolute | $00CE | 2 | Both bytes set to nine following the transfer call. | `05:A034`, `05:A039` |
| Absolute | $00C1 | 1 | Main layer shadow $13 before returning to the remaining initialization. | `05:A03E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:A011` | `8B A2` | `05` | `05:A28B` | `05:A010` | Shared one-word replication helper. |
| `05:A02F` | `2F 87 00` | encoded | `00:872F` | `05:A02E` | Background transfer descriptor producer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EDB3` | `036DB3` | `05:A291` | 1 | 2 | 2 | 2 | Caller supplies zero. The next two loads repeat this same word. |
| `06:EDBB` | `036DBB` | `05:A291` | 1 | 2 | 2 | 2 | Operand `06:EDB3`, first byte index 8. Isolated control with selector 1. Only the selected word is counted. |
| `06:EDC3` | `036DC3` | `05:A291` | 1 | 2 | 2 | 2 | Operand `06:EDB3`, first byte index 16. Isolated control with selector 2. Only the selected word is counted. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:A00B

Reset the selector before the three identical word writes.

```asm
; Source    M   X   Instruction       Interpretation
05:A00B   8   8   STZ $0894         ; Only the low byte is cleared here.
05:A00E   8   8   LDA #$00
05:A010   8   8   JSR $A28B         ; Pass selector zero. The helper returns with A in byte mode.
05:A013   8   8   LDA #$01
05:A015   8   8   STA $0895         ; The pair at $0894 now reads $0100. The next four stores duplicate the two directory bytes into $0882..83 and $0896..97.
```

### 05:A02C

Issue the first queue request before the delayed second request.

```asm
; Source    M   X   Instruction       Interpretation
05:A02C   8   8   LDY #$A2
05:A02E   8   8   JSL $00872F       ; Y=$A2. With an empty queue this advances $A4 by eight.
05:A032   8   8   LDA #$09
05:A034   8   8   STA $00CF         ; Write $09 to $CF first, then $CE.
05:A037   8   8   LDA #$09
05:A039   8   8   STA $00CE
05:A03C   8   8   LDA #$13
05:A03E   8   8   STA $00C1         ; Repeat the $13 layer byte already set at $05:9FF8. The existing $05:A041 continuation installs a 126-visit counter.
```

### 05:A28B

Copy the same selected color three times (headerless file offset $02A28B).

```asm
; Source    M   X   Instruction       Interpretation
05:A28B   8   8   ASL A             ; All shifts precede REP. The effective index is (selector times 8) modulo 256.
05:A28C   8   8   ASL A
05:A28D   8   8   ASL A
05:A28E   8   8   TAX               ; Transfer the byte offset, leaving X in byte mode throughout.
05:A28F   8   8   REP #$20
05:A291  16   8   LDA $EDB3,X       ; Word at $06:EDB3+X. The only direct caller found supplies zero.
05:A294  16   8   STA $0302
05:A297  16   8   LDA $EDB3,X       ; Same source word, no index adjustment.
05:A29A  16   8   STA $0304
05:A29D  16   8   LDA $EDB3,X       ; Third identical read. Do not use three consecutive table words.
05:A2A0  16   8   STA $0306
05:A2A3  16   8   SEP #$20
05:A2A5   8   8   INC $00A1         ; Increment the single dirty byte. N and Z follow its new value. Carry is still the final shift carry. V is preserved.
05:A2A8   8   8   RTS               ; A retains the full word in B:A. Y, D and DBR are unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/bosses/X3.md`
- `docs/parity/native-placements/x3.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `XSharp.Bosses.X3/Module.cs`
- `tools/parity/test_x3_sigma_defeat.py`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-shared-05a216.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`

## Open questions

- Regression. test_x3_sigma_opening.py starts an isolated $60 at step two with camera (1792,2560). The body reaches (1920,2632). The three words are $1B62. The two duplicated pairs read $7272 and $1F1F. At t0 the queue fields $0501/$0503/$0505 are $0800/$0800/$D000. With prior requests consumed, t126 produces $0C00/$0800/$D800. The first paired request via $05:A216 occurs at t127 and moves the owner to phase two.
- The isolated helper receives selectors 0, 1, 2 and 32. Index 32 aliases zero after the byte shifts and leaves carry set. All four controls start at dirty byte $FF and return zero with Z set. The additional selectors test arithmetic only. They do not establish other valid palette choices in play.
- XSharp. SigmaVirus.cs declares an empty Boss subclass and XSharp.Bosses.X3/Module.cs provides no matching controller. Keep predecessor handoff, the two transfers and the later dynamic event $20 separate. Compare the request ordering before drawing conclusions about CX4 processing or the visible color of a frame.
