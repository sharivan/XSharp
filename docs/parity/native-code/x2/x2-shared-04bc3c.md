# X2 — Agile reserves two child slots in descending role order

Entry `$04:BC3C` at file offset `$023C3C` in the unheadered image. Both the $04:B850 and $04:BB2C sequences try this allocator before initializing the Y history. D selects the type-three parent. DBR=$06 mirrors low WRAM. A enters as a byte and the routine widens both indexes. Role two has priority. Each pass scans the fifteen $40-byte slots independently through $00:DAE5, which accepts only a zero word header. A failed search ends the batch and leaves earlier children intact. The return narrows the indexes. Y counts the roles left and Z is set only on completion.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D | +$34 | 1 | Orientation mask. | `04:BC53` |
| Body at D | +$05 | 2 | Integer X at the moment of allocation. | `04:BC5E` |
| Child at X | +$00 | 2 | Word tested by the allocator. This caller increments the activity byte only. | `04:BC41`, `04:BC47` |
| Child at X | +$0A | 2 | Family $36 and descending role. | `04:BC4C`, `04:BC50` |
| Child at X | +$34 | 1 | Copied orientation mask. | `04:BC55` |
| Child at X | +$0C | 2 | Owner base from TDC. | `04:BC5B` |
| Child at X | +$05 | 2 | Copied integer X. | `04:BC60` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B851` | `3C BC` | `04` | `04:BC3C` | `04:B850` | Attempt both lagged children before the history reset. |
| `04:BB2D` | `3C BC` | `04` | `04:BC3C` | `04:BB2C` | Attempt both lagged children before the history reset. |
| `04:BC42` | `E5 DA 00` | encoded | `00:DAE5` | `04:BC41` | Find a zero word header with X16 and preserve the role counter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B850

Body allocation call.

```asm
; Source    M   X   Instruction       Interpretation
04:B850   8   8   JSR $BC3C         ; Attempt both lagged children before the history reset.
```

### 04:BB2C

Body allocation call.

```asm
; Source    M   X   Instruction       Interpretation
04:BB2C   8   8   JSR $BC3C         ; Attempt both lagged children before the history reset.
```

### 04:BC3C

Repeat the shared type-three search until both roles exist or one request fails.

```asm
; Source    M   X   Instruction       Interpretation
04:BC3C   8   8   REP #$10
04:BC3E   8  16   LDY #$0002        ; Start with role two.
04:BC41   8  16   JSL $00DAE5       ; Find a zero word header with X16 and preserve the role counter.
04:BC45   8  16   BNE $04:BC68      ; A nonzero status abandons the remaining roles.
04:BC47   8  16   INC $0000,X       ; Activate the selected record.
04:BC4A   8  16   LDA #$36
04:BC4C   8  16   STA $000A,X       ; Use the same event ID as the body.
04:BC4F   8  16   TYA
04:BC50   8  16   STA $000B,X       ; Store the low byte of Y as the role.
04:BC53   8  16   LDA $34
04:BC55   8  16   STA $0034,X       ; Copy the orientation mask.
04:BC58   8  16   REP #$20
04:BC5A  16  16   TDC
04:BC5B  16  16   STA $000C,X       ; Store the parent direct page as a word.
04:BC5E  16  16   LDA $05
04:BC60  16  16   STA $0005,X       ; Copy integer X. This path does not initialize integer Y.
04:BC63  16  16   SEP #$20
04:BC65   8  16   DEY
04:BC66   8  16   BNE $04:BC41      ; After the first success, request role one.
04:BC68   8  16   SEP #$10          ; Truncate X and Y before returning to the caller.
04:BC6A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- X2BossesModule lacks a $36 route. A single available slot produces the longer-lag role alone. Reserving both children as one operation or spawning role one first would change the visible result.
- Fill the first headers with $0100 and allow zero to three free slots at the end. Check the exact number of searches, first-failure exit, role order, Y and Z. The child Y sentinels seeded by the probe survive this helper. The first history read belongs to a later child dispatch.
- After failure both callers still initialize the parent history. This proves the local fallback, independent of the separate polling and retry logic described in x2-fortress-boss for the alternate Hunter bodies.
