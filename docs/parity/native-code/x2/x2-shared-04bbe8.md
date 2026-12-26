# X2 — Agile delayed copies, two lag offsets and final queue post

Entry `$04:BBE8` at file offset `$023BE8` in the unheadered image. At $04:B793 a nonzero type-three $36 role dispatches through the child table instead of the roaming selector. D is the child record, DBR=$06, A and indexes are bytes and arithmetic is binary. A zero phase runs setup and immediately samples the history. Phase two samples only. The parent cursor at +$10 is a byte offset into a 128-word buffer. Role one looks back 16 bytes and role two 32 bytes. The only invalid sample is $FFFF. The child keeps its prior Y, sets phase four and still requests a draw. Its next visit clears the record.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child at D | +$01 | 1 | Phase offset in the local table. | `04:BBE8`, `04:BC0B` |
| Child at D | +$0B | 1 | Nonzero role. The two generated values are one and two. | `04:B793`, `04:BC96` |
| Child at D | +$0C | 2 | Immediate parent slot base in low WRAM. | `04:BC94` |
| Child at D | +$08 | 2 | Integer Y retained when the delayed value is $FFFF. | `04:BCB5` |
| Child at D | +$11 | 1 | Attribute after inherited orientation. | `04:BBF9` |
| Child at D | +$12 | 1 | Queue offset four. | `04:BBFD` |
| Child at D | +$34 | 1 | Inherited mask from the allocation pass. | `04:BBF7` |
| Parent at X | +$10 | 1 | Even byte cursor. The reader discards the upper byte of the word load. | `04:BC9E`, `04:BCA1` |
| Long WRAM | $7F:D000 | 256 | Circular history of 128 Y values, shared by the two children. | `04:BCAC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BBED` | `F3 BB` | `04` | `04:BBF3` | `04:BBEA` | Initialize and sample. |
| `04:BBEF` | `04 BC` | `04` | `04:BC04` | `04:BBEA` | Sample and post. |
| `04:BBF1` | `11 BC` | `04` | `04:BC11` | `04:BBEA` | Retire. |
| `04:B798` | `E8 BB` | `04` | `04:BBE8` | `04:B797` | Route a nonzero role to the independent phase table. |
| `04:BBF4` | `22 DA 00` | encoded | `00:DA22` | `04:BBF3` | Initialize ID $36. The slot moves to phase two before returning. |
| `04:BC02` | `2D BC` | `04` | `04:BC2D` | `04:BC01` | Load animation zero and fall into the regular reader. |
| `04:BC05` | `92 BC` | `04` | `04:BC92` | `04:BC04` | Fetch the lagged word through the parent pointer. |
| `04:BC0E` | `59 D8 00` | encoded | `00:D859` | `04:BC0D` | Check camera and post the child using its current coordinates. |
| `04:BC12` | `5C DB 00` | encoded | `00:DB5C` | `04:BC11` | Clear the ordinary slot header and visibility word. |
| `04:BC2E` | `90 C6 08` | encoded | `08:C690` | `04:BC2D` | Load the animation selected by A. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CFE1` | `034FE1` | `04:BCA5` | 2 | 2 | 2 | 4 | Two signed byte displacements into the word history. Roles one and two select them in order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B793

Shared event entry.

```asm
; Source    M   X   Instruction       Interpretation
04:B793   8   8   LDA $0B
04:B795   8   8   BEQ $04:B79A      ; Zero role keeps the original selector and body path.
04:B797   8   8   JMP $BBE8         ; Route a nonzero role to the independent phase table.
```

### 04:BBE8

Three word entries indexed by a byte phase.

```asm
; Source    M   X   Instruction       Interpretation
04:BBE8   8   8   LDX $01           ; Phase is already a byte displacement.
04:BBEA   8   8   JMP ($BBED,X)     ; Dispatch locally in program bank $04.
```

### 04:BBF3

Phase zero initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:BBF3   8   8   JSL $00DA22       ; Initialize ID $36. The slot moves to phase two before returning.
04:BBF7   8   8   LDA $34
04:BBF9   8   8   TSB $11           ; Add the inherited orientation to the default attribute.
04:BBFB   8   8   LDA #$04
04:BBFD   8   8   STA $12           ; Queue selector four.
04:BBFF   8   8   LDA #$00
04:BC01   8   8   JSR $BC2D         ; Load animation zero and fall into the regular reader.
```

### 04:BC04

Phase two and the final admission attempt.

```asm
; Source    M   X   Instruction       Interpretation
04:BC04   8   8   JSR $BC92         ; Fetch the lagged word through the parent pointer.
04:BC07   8   8   BNE $04:BC0D      ; Z clear means Y was copied, even if Y itself is zero.
04:BC09   8   8   LDA #$04
04:BC0B   8   8   STA $01           ; Set phase four on the sentinel without clearing the slot yet.
04:BC0D   8   8   JML $00D859       ; Check camera and post the child using its current coordinates.
```

### 04:BC11

Phase four retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:BC11   8   8   JML $00DB5C       ; Clear the ordinary slot header and visibility word.
```

### 04:BC2D

Local animation wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:BC2D   8   8   JSL $08C690       ; Load the animation selected by A.
04:BC31   8   8   RTS
```

### 04:BC92

Lagged Y lookup with word compare preserved across SEP.

```asm
; Source    M   X   Instruction       Interpretation
04:BC92   8   8   REP #$30          ; Use word A and indexes.
04:BC94  16  16   LDX $0C           ; Read the parent pointer before masking the role.
04:BC96  16  16   LDA $0B
04:BC98  16  16   AND #$00FF
04:BC9B  16  16   DEC A
04:BC9C  16  16   ASL A             ; Y becomes twice (role minus one).
04:BC9D  16  16   TAY
04:BC9E  16  16   LDA $0010,X       ; Read a word starting at the parent cursor.
04:BCA1  16  16   AND #$00FF        ; Discard the neighboring attribute byte.
04:BCA4  16  16   CLC
04:BCA5  16  16   ADC $CFE1,Y       ; Add signed -16 or -32 from DBR $06.
04:BCA8  16  16   AND #$00FF        ; Wrap the byte offset modulo 256.
04:BCAB  16  16   TAX
04:BCAC  16  16   LDA $7FD000,X     ; Read one word from the explicit bank $7F ring.
04:BCB0  16  16   CMP #$FFFF        ; Both C and Z identify $FFFF.
04:BCB3  16  16   BEQ $04:BCB7
04:BCB5  16  16   STA $08           ; Ordinary samples update only the integer Y word.
04:BCB7  16  16   SEP #$30          ; Narrow the registers without altering the comparison flags.
04:BCB9   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- X2BossesModule has no event $36 registration. A candidate implementation needs separately admitted child records, lag measured in cursor advances and a retained prior Y for the final draw. The ordinary admission routine can still reject an offscreen or over-capacity child.
- Run both $04:B881 and $04:BB40 endings using a cursor of $FA. After 8 and 16 advances, the two lagged samples hit the sentinel. The test checks a real queue post through $07C0 on each last active visit and a clear on the next. Check zero and $FFFE as valid Y values alongside the reserved word.
- The probe steps the body before its children. In a full frame, slot ordering and already-active lower addresses can alter the observed delay. Neither parent validity nor role bounds are checked in this reader.
