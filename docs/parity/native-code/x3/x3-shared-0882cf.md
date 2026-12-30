# X3 — Four Mode 7 port writes after the inline queue jump

X3 USA file $0402CF, source $08:82CF, execution at $7E:22CF. The descending word loop at $00:802B installs all 17 bytes before the first scheduler pass. The sequence crosses word boundaries because its first address is odd. With M8 and DBR=$06, direct entry writes zero then one to each of $211B and $211C, in that order. The preceding queue jump goes to $7E:244E, skipping the entire sequence. The next instruction after the RTS begins a separate display selector at $7E:22E0.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| PPU ports | $211B | 1 | Two successive byte writes to M7A. The latch is internal to the PPU. The test observes the CPU bus only. | `08:82CF`, `08:82D4` |
| PPU ports | $211C | 1 | Two successive byte writes to M7B. The latch is internal to the PPU. The test observes the CPU bus only. | `08:82D7`, `08:82DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Program-bank jump to the reader stored at $08:844E. Its RTS returns directly to the NMI display caller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:82CC

Independent control at the end of the short inline queue.

Executed from `7E:22CC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82CC  7E:22CC   8   8   JMP $244E         ; Unconditional tail jump. The following opcode is not a return site.
```

### 08:82CF

Direct entry with byte accumulator. No index operand depends on X width.

Executed from `7E:22CF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82CF  7E:22CF   8   8   STZ $211B         ; Write zero to M7A. STZ does not set Z.
08:82D2  7E:22D2   8   8   LDA #$01          ; Load the low accumulator with one. Clear N and Z and preserve the hidden high byte.
08:82D4  7E:22D4   8   8   STA $211B         ; Complete the two writes to M7A. With the usual Mode 7 latch the pair encodes $0100.
08:82D7  7E:22D7   8   8   STZ $211C         ; Restart the write pair with zero at M7B.
08:82DA  7E:22DA   8   8   LDA #$01          ; Reload one even though the preceding store did not change A.
08:82DC  7E:22DC   8   8   STA $211C         ; Complete the two M7B writes. No product register is read in the fragment.
08:82DF  7E:22DF   8   8   RTS               ; Short return. The direct-entry probe stops here with A low = 1. There is no internal stack or direct-page traffic.
```

## Sources

- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `tools/parity/test_native_matrix_pair.py`
- `docs/parity/native-select-packets/README.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`

## Open questions

- The three sources are identical. The known queue path bypasses them. No ordinary caller is established. Check indirect jumps or return-address manipulation before treating the writes as live.
- The observed contract is M8, X8 or X16, D and indices preserved, C, V, decimal and interrupt flags unchanged. A different accumulator width would change the immediate length. The DBR must expose PPU ports.
- A simultaneous write from another context can change the shared latch. Timing, multiplication, display effects and XSharp parity are untested.
