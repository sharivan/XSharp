# X2 — Morph Moth catch flag and the first pull visit

Entry `$03:AE80` at file offset `$01AE80` in the unheadered image. X2 USA type 3 ID $3B with D at the cocoon, DBR=$06, M8, X8 and binary arithmetic on dispatch. Action $04 creates the thread head and then polls $1F55 during phase two. The counter stops incrementing at three but it does not gate readiness. A nonzero flag sets horizontal velocity zero, upward velocity $0100 and both pull counters to zero before selecting phase four. The existing pull loop starts on the next body visit. The head and link reviews describe their separate allocation and removal paths.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $3B | $03 | 1 | Current Catch substate. | `03:AE1C`, `03:AE91` |
| Type 3 ID $3B | $1A | 2 | Horizontal Q8 speed, reset at readiness. | `03:AE82` |
| Type 3 ID $3B | $1C | 2 | Positive upward Q8 speed. | `03:AE87` |
| Type 3 ID $3B | $34 | 1 | Wait counter, reused for pull cadence. | `03:AE71`, `03:AE78`, `03:AE8B` |
| Type 3 ID $3B | $36 | 1 | Byte index into the strand pointer list. | `03:AE8D` |
| Low WRAM | $1F55 | 1 | Ready flag written by the head. | `03:AE7A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AE21` | `29 AE` | `03` | `03:AE29` | `03:AE1E` | Catch phase $00. |
| `03:AE23` | `71 AE` | `03` | `03:AE71` | `03:AE1E` | Catch phase $02. |
| `03:AE25` | `94 AE` | `03` | `03:AE94` | `03:AE1E` | Catch phase $04. |
| `03:AE27` | `CA AE` | `03` | `03:AECA` | `03:AE1E` | Catch phase $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:AE1C

Existing substate dispatcher anchoring the selected bank-$03 words.

```asm
; Source    M   X   Instruction       Interpretation
03:AE1C   8   8   LDX $03           ; Read the even substate byte.
03:AE1E   8   8   JMP ($AE21,X)     ; Jump through the bank-$03 local table indexed by bytes.
```

### 03:AE71

Existing wait loop and the readiness branch.

```asm
; Source    M   X   Instruction       Interpretation
03:AE71   8   8   LDA $34
03:AE73   8   8   CMP #$03          ; Compare the byte counter with three.
03:AE75   8   8   BCS $03:AE7A      ; Skip the increment for three or greater.
03:AE77   8   8   INC A
03:AE78   8   8   STA $34
03:AE7A   8   8   LDA $1F55         ; Read the ready flag after this timer update.
03:AE7D   8   8   BNE $03:AE80      ; Any nonzero value permits Pull regardless of length or timer.
03:AE7F   8   8   RTS
```

### 03:AE80

Initialize upward motion and select the existing pull loop.

```asm
; Source    M   X   Instruction       Interpretation
03:AE80   8   8   REP #$20
03:AE82  16   8   STZ $1A           ; Clear the rolling velocity including any positive fraction.
03:AE84  16   8   LDA #$0100
03:AE87  16   8   STA $1C           ; Set one pixel upward per subsequent visit.
03:AE89  16   8   SEP #$20
03:AE8B   8   8   STZ $34           ; Clear the shared delay before it becomes a modulo-eight counter.
03:AE8D   8   8   STZ $36           ; Reset the pointer byte offset.
03:AE8F   8   8   LDA #$04
03:AE91   8   8   STA $03           ; Store phase four. No movement here.
03:AE93   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-morph-moth.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `docs/parity/native-code/x2/x2-shared-03b4ac.md`
- `docs/parity/native-code/x2/x2-shared-03b650.md`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-pool-f59a-13.md`
- `docs/parity/native-code/x2/x2-pool-f653-2d.md`
- `docs/parity/native-code/x2/x2-pool-f653-2e.md`
- `XSharp.Tests/X2MorphMothThreadTests.cs`
- `tools/parity/test_x2_bank03_moth.py`

## Open questions

- Run the body substate, item scan $00:CFA1 and small-effect scan $00:D008 in that order. Use either original foreground and the rightward roll endpoint at X=117+72/256 and Y=191 from the room corner. Visit one allocates the head at $1518. On visit 44 the body still sees phase two and counter three. The head then reaches Y=21 and sets $1F55=$FF with 21 strands. Visit 45 selects Pull without moving. The first upward step is 46.
- Removal visits 53,61,…,117 leave twelve strands and move the body up 72 pixels. The actor offset advances by two for every pointer. Visit 118 rebuilds twelve ID $2D links and enters action six. Direct controls separate the flag from $1F56. Even length zero permits the transition when ready, and length 21 alone cannot start it. A timer already above three stays unchanged on an unready visit.
- MorphMothThread.Apply exposes a nullable ThreadLength and MorphMothControl.WaitForThread accepts its presence. The normal successful room run is consistent with that order. The older head review records the capacity and failed-allocation limits. These tests do not assert behavior past the thirty-pointer span or side effects of a missing head.
