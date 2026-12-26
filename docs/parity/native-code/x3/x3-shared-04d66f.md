# X3 — Reward result six, the reachable weights and the unused zero mask

$04:D66F (headerless file offset $02566F). Sub Tank allocator for result six of the weighted reward dispatcher. Selection is supplied directly in the control. None of the 25 literal long callers to $04:D5E5, including their weapon overrides for columns 0..37, requests a row that reaches result six. No ordinary item drop is inferred for this ID. The routine sets +$0B to zero, unlike the four placed Sub Tanks whose masks are $10, $20, $40 and $80.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$05 | 2 | Source integer X. No fraction transfer. | `04:D682` |
| Actor D | +$08 | 2 | Source integer Y. | `04:D687` |
| Stage-object slot at X | +$00 | 1 | Promoted free slot. | `04:D675` |
| Stage-object slot at X | +$05 | 2 | Destination X. | `04:D684` |
| Stage-object slot at X | +$08 | 2 | Destination Y. | `04:D689` |
| Stage-object slot at X | +$0A | 1 | Type-zero selector five. | `04:D67A` |
| Stage-object slot at X | +$0B | 1 | Zero ownership mask. | `04:D67D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:D609` | `22 D6` | `04` | `04:D622` | `04:D5FA` | Result 6 only, X=$0C. |
| `04:D623` | `6F D6` | `04` | `04:D66F` | `04:D622` | Attempt the zero-mask stage object. |
| `04:D670` | `3F D8 02` | encoded | `02:D83F` | `04:D66F` | Word-header allocation in the stage-object pool. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B473` | `033473` | `04:D5F0` | 6 | 1 | 1 | 6 | Row 0 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B47B` | `03347B` | `04:D5F0` | 6 | 1 | 1 | 6 | Operand `06:B473`, first byte index 8. Row 1 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B483` | `033483` | `04:D5F0` | 3 | 1 | 1 | 3 | Operand `06:B473`, first byte index 16. Row 2 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B48B` | `03348B` | `04:D5F0` | 5 | 1 | 1 | 5 | Operand `06:B473`, first byte index 24. Row 3 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B493` | `033493` | `04:D5F0` | 3 | 1 | 1 | 3 | Operand `06:B473`, first byte index 32. Row 4 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B49B` | `03349B` | `04:D5F0` | 5 | 1 | 1 | 5 | Operand `06:B473`, first byte index 40. Row 5 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B4A3` | `0334A3` | `04:D5F0` | 6 | 1 | 1 | 6 | Operand `06:B473`, first byte index 48. Row 6 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B4AB` | `0334AB` | `04:D5F0` | 3 | 1 | 1 | 3 | Operand `06:B473`, first byte index 56. Row 7 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B4B3` | `0334B3` | `04:D5F0` | 5 | 1 | 1 | 5 | Operand `06:B473`, first byte index 64. Row 8 reachable prefix. Stops at the first cumulative total of 256. |
| `06:B4BB` | `0334BB` | `04:D5F0` | 2 | 1 | 1 | 2 | Operand `06:B473`, first byte index 72. Row 9 reachable prefix. Synthetic input, no literal producer identified. |
| `06:B4C3` | `0334C3` | `04:D5F0` | 4 | 1 | 1 | 4 | Operand `06:B473`, first byte index 80. Row 10 reachable prefix. Stops at the first cumulative total of 256. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:D5F0

Reuse the existing $04:D5E5 selector tail to account for the reachable table spans.

```asm
; Source    M   X   Instruction       Interpretation
04:D5F0   8   8   SBC $B473,X       ; DBR $06, M8/X8. INX and SEC precede each weight. The first index is row × 8. A is the residual draw byte.
04:D5F3   8   8   BCS $04:D5EE      ; Continue on carry, including equality. A zero weight cannot win. The tested prefixes each total 256.
04:D5F5   8   8   TXA
04:D5F6   8   8   AND #$07          ; The low three bits of the winning index name the result. This is not the input row number.
04:D5F8   8   8   ASL A
04:D5F9   8   8   TAX
04:D5FA   8   8   JMP ($D5FD,X)     ; Double the result for the word table in bank $04. The synthetic control sets X=$0C here.
```

### 04:D622

The word at $04:D609 selects this trampoline.

```asm
; Source    M   X   Instruction       Interpretation
04:D622   8   8   JMP $D66F         ; Jump within bank $04. No second draw or caller-side validation.
```

### 04:D66F

Result six. D remains the source actor while the stage-object scan returns X16.

```asm
; Source    M   X   Instruction       Interpretation
04:D66F   8   8   JSL $02D83F       ; First vacant word among 16 stage objects at $1518, stride $30. A slot with header $0100 is occupied.
04:D673   8   8   BNE $04:D68E      ; Z clear means full. Do not touch the slot array or retry.
04:D675   8   8   INC $0000,X       ; In M8, promote the free low byte to one.
04:D678   8   8   LDA #$05
04:D67A   8   8   STA $000A,X       ; Store type-zero object ID $05.
04:D67D   8   8   STZ $000B,X       ; Zero the mask byte, leaving no bit that can pass the existing-ownership AND at $01:DAE4.
04:D680   8   8   REP #$20          ; Copy integer coordinates only. Keep the target fractions at +$04 and +$07.
04:D682  16   8   LDA $05
04:D684  16   8   STA $0005,X
04:D687  16   8   LDA $08
04:D689  16   8   STA $0008,X
04:D68C  16   8   SEP #$20
04:D68E   8   8   SEP #$10          ; Return M8/X8. On success, N/Z result from the word Y load, not an allocator flag.
04:D690   8   8   RTL               ; Return long to the original caller. This expansion uses a direct dispatch control.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-shared-07afba.md`
- `docs/parity/native-code/x3/x3-shared-07cb3f.md`
- `docs/parity/native-code/x3/x3-shared-39954c.md`
- `docs/parity/native-code/x3/x3-shared-01dae1.md`
- `docs/parity/native-code/x3/x3-shared-01dabd.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `docs/parity/native-code/x3/x3-pool-f49b-01.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharpShared/Engine/Parity/SnesObjectSlotPool.cs`

## Open questions

- Regression. test_x3_drop_rows checks the entry prefixes of 14 constant and 11 weapon-indexed calls. Execute all 38 reviewed columns at each indexed site and confirm only rows 0..8 and 10 are requested. This inventory does not cover arbitrary indirect calls or previously branched-in values. Row 9 is a synthetic control. Each of the 11 rows receives all 256 byte inputs from $04:BE35 by setting the old low seed byte to zero and the high byte to 171 times the desired input modulo 256.
- The six observed results are empty, small health, big health, small ammo, big ammo and life. Results 1..4 write ID and subtype. Life writes ID 4 and leaves the previous subtype alone. Test blocked allocations on row one and all 256 draws with the last vacancy at $17E8. Check stored fractions independently. For a forced result six at $04:D5FA, test both edge vacancies and a full pool. At $01:DAD2 compare mask zero and $10 with $1FD1=$FF. Stop before any acquisition.
- XSharp. In the historical lightweight .NET 9 fixture, X3WeaponDrops.Roll matched the class, slot address, coordinates and one RNG step for all 2560 draws on rows with producers. Full and last-free controls matched too. Directly supplying row 9 makes the managed default behave as row zero. Its first difference is byte 191. There are 65 such differences, isolated to this synthetic row. See docs/parity/native-drop-rows for the measured scope. No claim about a missing Sub Tank drop, pickup timing or random probabilities follows.
