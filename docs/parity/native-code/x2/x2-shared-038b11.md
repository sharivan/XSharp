# X2 — Mounted destruction begins with nine effects and a two-effect continuation

Entry `$03:8B11` at file offset `$018B11` in the unheadered image. The Rideroid G defeat handler at $03:9C9B selects a thirty-call countdown for a mounted actor and runs three batches on its entry visit. Entry $03:8B11 requests nine ID $2B slots, parameters $38 through $40. Entry $03:8B02 (file $018B02) requests two ID $37 slots, parameters zero and one, through the same allocation loop. The separate last batch uses $03:8B7C. D stays on the source, DBR=$06, A is a byte, and the helpers widen indexes for allocation. The alternate singleton sequence at $03:89E5 omits the two ID $37 requests.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent at D | +$10 | 1 | Mounted marker in bit six. | `03:9CA5` |
| Parent at D | +$34 | 1 | Delay one or thirty. No decrement in this block. | `03:9CA3`, `03:9CAB` |
| Parent at D | +$33 | 1 | Source attribute before forcing bits four and five. | `03:8B3E`, `03:8B40` |
| Low WRAM | $0000 | 2 | Next parameter and selected ID. | `03:8B04`, `03:8B09`, `03:8B1B`, `03:8B20`, `03:8B3B` |
| Child at X | +$0A | 2 | Family and raw parameter. No high-bit forcing. | `03:8B32`, `03:8B38` |
| Child at X | +$0C | 2 | Link cleared by the shared loop. | `03:8B4F` |
| Child at X | +$11 | 1 | Source attribute OR $30. | `03:8B42` |
| Child at X | +$1A | 4 | Signed horizontal and upward 8.8 velocities. | `03:8B62`, `03:8B70` |
| Child at X | +$1E | 2 | Vertical acceleration 48 and horizontal acceleration zero. | `03:8B45`, `03:8B4A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9CAE` | `11 8B` | `03` | `03:8B11` | `03:9CAD` | First attempt nine ID $2B allocations. |
| `03:9CB1` | `02 8B` | `03` | `03:8B02` | `03:9CB0` | Then request the two ID $37 records. |
| `03:9CB4` | `7C 8B` | `03` | `03:8B7C` | `03:9CB3` | Finish with the eight alternating records. |
| `03:8B16` | `1E 85 00` | encoded | `00:851E` | `03:8B15` | Submit CPU request $29 once before attempting allocation. |
| `03:8B27` | `97 DA 00` | encoded | `00:DA97` | `03:8B26` | Scan the forty type-one headers and leave X as a word. |
| `03:8B53` | `D4 E2 08` | encoded | `08:E2D4` | `03:8B52` | Copy the two integer position words to the child. |
| `03:8B58` | `42 CB 08` | encoded | `08:CB42` | `03:8B57` | Draw the horizontal velocity offset. |
| `03:8B66` | `42 CB 08` | encoded | `08:CB42` | `03:8B65` | Draw a fresh offset for upward speed. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B2C8` | `0332C8` | `03:8B5F` | 4 | 2 | 2 | 8 | Horizontal velocity choices for both batches in signed 8.8 units. |
| `06:B2D0` | `0332D0` | `03:8B6D` | 4 | 2 | 2 | 8 | Upward velocity choices indexed using a second random draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:9C9B

Previously reviewed death entry and group order.

```asm
; Source    M   X   Instruction       Interpretation
03:9C9B   8   8   LDX $02
03:9C9D   8   8   BNE $03:9CB7      ; Later calls select the separate countdown.
03:9C9F   8   8   INC $02
03:9CA1   8   8   LDA #$01
03:9CA3   8   8   STA $34           ; Default to a one-call delay.
03:9CA5   8   8   BIT $10
03:9CA7   8   8   BVC $03:9CB6      ; Bit six clear skips all three batches.
03:9CA9   8   8   LDA #$1E
03:9CAB   8   8   STA $34           ; Mounted delay is thirty. This visit does not decrement it.
03:9CAD   8   8   JSR $8B11         ; First attempt nine ID $2B allocations.
03:9CB0   8   8   JSR $8B02         ; Then request the two ID $37 records.
03:9CB3   8   8   JSR $8B7C         ; Finish with the eight alternating records.
03:9CB6   8   8   RTL
```

### 03:8B02

Second batch enters the shared loop with its own parameter and count.

```asm
; Source    M   X   Instruction       Interpretation
03:8B02   8   8   REP #$10
03:8B04   8  16   STZ $0000         ; Parameter zero in absolute low WRAM.
03:8B07   8  16   LDA #$37
03:8B09   8  16   STA $0001         ; Override the previous family with ID $37.
03:8B0C   8  16   LDY #$0001        ; Y=1 yields two attempts if space remains.
03:8B0F   8  16   BRA $03:8B26      ; Skip the CPU request and first-batch setup.
```

### 03:8B11

First batch setup.

```asm
; Source    M   X   Instruction       Interpretation
03:8B11   8   8   REP #$10          ; Keep byte A and widen both indexes.
03:8B13   8  16   LDA #$29
03:8B15   8  16   JSL $00851E       ; Submit CPU request $29 once before attempting allocation.
03:8B19   8  16   LDA #$38
03:8B1B   8  16   STA $0000         ; Seed the subtype byte at $38.
03:8B1E   8  16   LDA #$2B
03:8B20   8  16   STA $0001         ; Select ID $2B.
03:8B23   8  16   LDY #$0008        ; Count nine attempts with a signed inclusive word loop.
```

### 03:8B26

Shared child writes and independent velocity draws.

```asm
; Source    M   X   Instruction       Interpretation
03:8B26   8  16   JSL $00DA97       ; Scan the forty type-one headers and leave X as a word.
03:8B2A   8  16   BNE $03:8B79      ; A failed allocation aborts this batch before consuming random values.
03:8B2C   8  16   INC $0000,X       ; Increment the first free status byte.
03:8B2F   8  16   LDA $0001
03:8B32   8  16   STA $000A,X       ; Copy the family ID from absolute scratch.
03:8B35   8  16   LDA $0000
03:8B38   8  16   STA $000B,X       ; Copy the current parameter before incrementing it.
03:8B3B   8  16   INC $0000
03:8B3E   8  16   LDA $33
03:8B40   8  16   ORA #$30          ; Derive the attribute from parent +$33 OR $30.
03:8B42   8  16   STA $0011,X
03:8B45   8  16   STZ $001F,X
03:8B48   8  16   LDA #$30
03:8B4A   8  16   STA $001E,X       ; Set vertical acceleration 48 after zeroing horizontal acceleration.
03:8B4D   8  16   REP #$20
03:8B4F  16  16   STZ $000C,X       ; Clear the link as a word in these two groups.
03:8B52  16  16   JSL $08E2D4       ; Copy the two integer position words to the child.
03:8B56  16  16   PHY               ; Save the remaining count while Y indexes velocity tables.
03:8B57  16  16   JSL $08CB42       ; Draw the horizontal velocity offset.
03:8B5B  16  16   AND #$0006
03:8B5E  16  16   TAY
03:8B5F  16  16   LDA $B2C8,Y       ; Use bits one and two as an even word-table offset.
03:8B62  16  16   STA $001A,X
03:8B65  16  16   JSL $08CB42       ; Draw a fresh offset for upward speed.
03:8B69  16  16   AND #$0006
03:8B6C  16  16   TAY
03:8B6D  16  16   LDA $B2D0,Y
03:8B70  16  16   STA $001C,X       ; Store the second word independently.
03:8B73  16  16   PLY
03:8B74  16  16   SEP #$20
03:8B76   8  16   DEY
03:8B77   8  16   BPL $03:8B26      ; Continue through Y=0. Completing the loop underflows Y to $FFFF.
03:8B79   8  16   SEP #$10          ; Restore byte indexes on both exits. A full batch leaves N set, Y=$FF.
03:8B7B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-f90d-19.md`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RideroidG.OnBreak uses an extra update before the mounted thirty-count delay and the on-foot one-count delay. Its visible destruction branch decrements the counter and calls Break. Check the three independent allocation groups and random consumption separately. The X2DebrisMotion initializer does not accept the $38 through $40 range.
- Seed zero through nineteen free headers. The first failed search aborts its own loop only. A later caller still issues the next batch, so a full pool incurs three unsuccessful scans and one intercepted CPU request $29. Nineteen free slots cause 38 velocity draws before any independent child updates.
- The tests fix the pool at handler entry and supply a command-return hook. They do not infer natural free-slot counts or a rendered effect lifetime. Fresh allocation writes coordinates and accelerations directly. Later child initialization is a separate execution phase.
