# X1 — Four Mode 7 port writes after the inline queue jump

X1 USA file $0003C8, source $80:83C8, execution at $80:83C8. The CPU can fetch these 17 bytes in place. With M8 and DBR=$86, direct entry writes zero then one to each of $211B and $211C, in that order. The preceding queue jump goes to $80:BA09, skipping the entire sequence. The next instruction after the RTS begins a separate display selector at $80:83D9.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| PPU ports | $211B | 1 | Two successive byte writes to M7A. The latch is internal to the PPU. The test observes the CPU bus only. | `80:83C8`, `80:83CD` |
| PPU ports | $211C | 1 | Two successive byte writes to M7B. The latch is internal to the PPU. The test observes the CPU bus only. | `80:83D0`, `80:83D5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:83C6` | `09 BA` | `80` | `80:BA09` | `80:83C5` | Tail transfer to the $7E:F000 inline packet consumer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:83C5

Independent control at the end of the short inline queue.

```asm
; Source    M   X   Instruction       Interpretation
80:83C5   8   8   JMP $BA09         ; Unconditional tail jump. The following opcode is not a return site.
```

### 80:83C8

Direct entry with byte accumulator. No index operand depends on X width.

```asm
; Source    M   X   Instruction       Interpretation
80:83C8   8   8   STZ $211B         ; Write zero to M7A. STZ does not set Z.
80:83CB   8   8   LDA #$01          ; Load the low accumulator with one. Clear N and Z and preserve the hidden high byte.
80:83CD   8   8   STA $211B         ; Complete the two writes to M7A. With the usual Mode 7 latch the pair encodes $0100.
80:83D0   8   8   STZ $211C         ; Restart the write pair with zero at M7B.
80:83D3   8   8   LDA #$01          ; Reload one even though the preceding store did not change A.
80:83D5   8   8   STA $211C         ; Complete the two M7B writes. No product register is read in the fragment.
80:83D8   8   8   RTS               ; Short return. The direct-entry probe stops here with A low = 1. There is no internal stack or direct-page traffic.
```

## Sources

- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `tools/parity/test_native_matrix_pair.py`
- `docs/parity/native-select-packets/README.md`

## Open questions

- The three sources are identical. The known queue path bypasses them. No ordinary caller is established. Check indirect jumps or return-address manipulation before treating the writes as live.
- The observed contract is M8, X8 or X16, D and indices preserved, C, V, decimal and interrupt flags unchanged. A different accumulator width would change the immediate length. The DBR must expose PPU ports.
- A simultaneous write from another context can change the shared latch. Timing, multiplication, display effects and XSharp parity are untested.
