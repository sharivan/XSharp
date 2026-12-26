# X2 — Sub-tank constructor at drop index six with zero weight

Entry `$08:E07F` at file offset `$04607F` in the unheadered image. The existing jump table at $08:E00D points offset $0C to $08:E032, which tail-jumps to $08:E07F. With M8/X8, D on the source and DBR=$06, the constructor calls $00:DA7D. That allocator examines sixteen word-status records at $1518 through $17E8 in $30-byte strides, returning M8/X16 and Z set for a free word. On success the constructor increments the status low byte, selects family-zero ID five with argument zero and copies only integer X and Y. Its return forces byte indexes. The existing family-zero dispatch links ID five to the sub-tank action at $01:DA9E. The existence of this branch does not establish a live random sub-tank drop.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Source at D | +$05 | 2 | Integer X. | `08:E092` |
| Source at D | +$08 | 2 | Integer Y. | `08:E097` |
| Family-zero record at X | +$00 | 1 | Low byte set to one only after a zero word was found. | `08:E085` |
| Family-zero record at X | +$05 | 2 | Copied integer X. | `08:E094` |
| Family-zero record at X | +$08 | 2 | Copied integer Y. | `08:E099` |
| Family-zero record at X | +$0A | 2 | ID five and argument zero. | `08:E08A`, `08:E08D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E00D` | `35 E0` | `08` | `08:E035` | `08:E00A` | Drop index 0. |
| `08:E00F` | `2A E0` | `08` | `08:E02A` | `08:E00A` | Drop index 1. |
| `08:E011` | `26 E0` | `08` | `08:E026` | `08:E00A` | Drop index 2. |
| `08:E013` | `21 E0` | `08` | `08:E021` | `08:E00A` | Drop index 3. |
| `08:E015` | `1D E0` | `08` | `08:E01D` | `08:E00A` | Drop index 4. |
| `08:E017` | `2F E0` | `08` | `08:E02F` | `08:E00A` | Drop index 5. |
| `08:E019` | `32 E0` | `08` | `08:E032` | `08:E00A` | Drop index 6. |
| `08:DFFB` | `42 CB 08` | encoded | `08:CB42` | `08:DFFA` | Obtain one random byte before testing any weights. |
| `08:E033` | `7F E0` | `08` | `08:E07F` | `08:E032` | Route index six to the ID-five constructor. |
| `08:E080` | `7D DA 00` | encoded | `00:DA7D` | `08:E07F` | Return X16 and M8 from the family-zero slot scan. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B096` | `033096` | `08:E000` | 6 | 1 | 1 | 6 | Row 0 through its final reachable weight. |
| `06:B09E` | `03309E` | `08:E000` | 6 | 1 | 1 | 6 | Operand `06:B096`, first byte index 8. Row 1 through its final reachable weight. |
| `06:B0A6` | `0330A6` | `08:E000` | 3 | 1 | 1 | 3 | Operand `06:B096`, first byte index 16. Row 2 through its final reachable weight. |
| `06:B0AE` | `0330AE` | `08:E000` | 5 | 1 | 1 | 5 | Operand `06:B096`, first byte index 24. Row 3 through its final reachable weight. |
| `06:B0B6` | `0330B6` | `08:E000` | 3 | 1 | 1 | 3 | Operand `06:B096`, first byte index 32. Row 4 through its final reachable weight. |
| `06:B0BE` | `0330BE` | `08:E000` | 5 | 1 | 1 | 5 | Operand `06:B096`, first byte index 40. Row 5 through its final reachable weight. |
| `06:B0C6` | `0330C6` | `08:E000` | 6 | 1 | 1 | 6 | Operand `06:B096`, first byte index 48. Row 6 through its final reachable weight. |
| `06:B0CE` | `0330CE` | `08:E000` | 4 | 1 | 1 | 4 | Operand `06:B096`, first byte index 56. Row 7 through its final reachable weight. |
| `06:B0D6` | `0330D6` | `08:E000` | 5 | 1 | 1 | 5 | Operand `06:B096`, first byte index 64. Row 8 through its final reachable weight. |
| `06:B0DE` | `0330DE` | `08:E000` | 2 | 1 | 1 | 2 | Operand `06:B096`, first byte index 72. Row 9 through its final reachable weight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DFF5

Weighted selector from the existing drop reviews, here exercised across ten complete rows.

```asm
; Source    M   X   Instruction       Interpretation
08:DFF5   8   8   ASL A             ; Multiply the row by eight in byte A.
08:DFF6   8   8   ASL A
08:DFF7   8   8   ASL A
08:DFF8   8   8   DEC A             ; Prepare the predecessor of the first row index.
08:DFF9   8   8   TAX
08:DFFA   8   8   JSL $08CB42       ; Obtain one random byte before testing any weights.
08:DFFE   8   8   INX               ; Advance to the next weight.
08:DFFF   8   8   SEC
08:E000   8   8   SBC $B096,X       ; Subtract this byte with carry set.
08:E003   8   8   BCS $08:DFFE      ; A covered weight advances again. The first borrow selects the bucket.
08:E005   8   8   TXA
08:E006   8   8   AND #$07          ; Keep the low three index bits.
08:E008   8   8   ASL A             ; Convert to a byte offset in the short pointer table.
08:E009   8   8   TAX
08:E00A   8   8   JMP ($E00D,X)     ; Dispatch in the program bank.
```

### 08:E032

Directly entered for the allocation tests.

```asm
; Source    M   X   Instruction       Interpretation
08:E032   8   8   JMP $E07F         ; Route index six to the ID-five constructor.
```

### 08:E07F

Long allocator call.

```asm
; Source    M   X   Instruction       Interpretation
08:E07F   8   8   JSL $00DA7D       ; Return X16 and M8 from the family-zero slot scan.
```

### 08:E083

Initialize a single slot.

```asm
; Source    M   X   Instruction       Interpretation
08:E083   8  16   BNE $08:E09E      ; On failure skip all record writes.
08:E085   8  16   INC $0000,X       ; Increment the low status from zero to one.
08:E088   8  16   LDA #$05
08:E08A   8  16   STA $000A,X       ; Set family-zero ID five.
08:E08D   8  16   STZ $000B,X       ; Force a zero argument even if stale data remains.
08:E090   8  16   REP #$20          ; Use word coordinates.
08:E092  16  16   LDA $05
08:E094  16  16   STA $0005,X       ; Leave the fractional X byte untouched.
08:E097  16  16   LDA $08
08:E099  16  16   STA $0008,X       ; Leave the fractional Y byte untouched.
08:E09C  16  16   SEP #$20          ; Restore M8.
```

### 08:E09E

Shared exit.

```asm
; Source    M   X   Instruction       Interpretation
08:E09E   8  16   SEP #$10          ; Truncate the slot pointer or exclusive bound to a byte.
08:E0A0   8   8   RTL               ; Return through the original long call.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-shared-07dc0b.md`
- `docs/parity/native-code/x2/x2-shared-01dc7e.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-dispatch/x2.md`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverDrop.cs`
- `XSharp/Engine/Entities/Items/SubTankItem.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- The ten consecutive eight-byte distributions at $06:B096 through $06:B0E5 each total 256. Run all 256 input bytes through the real subtraction loop for each row, substituting only the byte returned by $08:CB42. All 2,560 results match the individual weights and none select index six. The verified reads below stop at each row’s last positive index. The test also checks the trailing unused bytes directly.
- Force the jump at $08:E032 separately. With the first fifteen word statuses set to $0100 the last slot succeeds and retains both fractions. Running again with all slots occupied returns A.low=1, X=$18 and no record writes. These forced tests say nothing about normal drop probability.
- CannonDriverDrop.Select uses row four and names its three possible results. That row needs no random sub-tank case. SubTankItem placement and the four family-zero stage references remain separate evidence. Check any caller supplying a row outside the ten distributions before extending the reachability conclusion.
