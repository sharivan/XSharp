# X2 — Default IRQ target, its self-loop and the alternate trampoline

The X2 native IRQ vector at $00:FFEE contains $1FF3. The reset-time copy from $06:8079 installs JML $7E:23C0 there. At file $0403C0 the three source bytes decode as NOP followed by BRA back to the branch itself. With no outside intervention there is no fallthrough, return, counter or register change. The command reader at $7E:23C3 is a distinct entry reached by JSR from $7E:202F. Neither the branch nor the jump depends on M, X, D, DBR or incoming arithmetic flags. The M8/X8 columns show one decode context, not an interrupt precondition.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FF3 | 4 | JML opcode and three-byte operand. Only the low and high bytes of the destination are changed by these writers. | `06:8079`, `07:8037`, `07:803C`, `00:8864` |
| Copied instructions | $7E:23C0 | 3 | Default target. There are two instruction starts and no state-dependent exit. | `08:83C0`, `08:83C1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FFEE` | `F3 1F` | `00` | `00:1FF3` | `06:8079` | Hardware IRQ vector to the execution address of the copied second stub. The use column identifies the relocated JML, not a CPU load of the vector. |
| `06:807A` | `C0 23 7E` | encoded | `7E:23C0` | `06:8079` | Unmodified IRQ template. A prior patch can select a different address. |
| `00:8862` | `C0 23` | `7E` | `7E:23C0` | `00:8861` | Immediate destination word. The retained high bank byte in WRAM is $7E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 06:8079

Template for the second stub, executed at $00:1FF3 after reset.

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8079  00:1FF3   8   8   JML $7E23C0       ; Use the three-byte destination in place at IRQ time. JML adds no return address.
```

### 08:83C0

Validate the short gap before the separate reader.

Executed from `7E:23C0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83C0  7E:23C0   8   8   NOP               ; No width change or status write.
08:83C1  7E:23C1   8   8   BRA $08:83C1      ; The signed displacement is minus two. The next PC is $7E:23C1 again, without reaching $7E:23C3.
```

### 07:8035

Alternate handler selection, expanding the existing $07:D081 review only at its IRQ boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:8035   8   8   LDA #$68          ; Byte A, DBR in a low-WRAM mirror. The second byte of the destination still reads $23.
07:8037   8   8   STA $1FF4         ; First write changes the low byte to $68. After this store the destination would be $7E:2368.
07:803A   8   8   LDA #$24
07:803C   8   8   STA $1FF5         ; Now the destination is $7E:2468. The bank stays $7E.
```

### 00:885F

Word restoration from the normal task path.

```asm
; Source    M   X   Instruction       Interpretation
00:885F   8   8   REP #$20          ; Widen A only.
00:8861  16   8   LDA #$23C0        ; Address word for the NOP entry.
00:8864  16   8   STA $1FF4         ; Restore both address bytes. The continuation narrows A, updates $00C3 and enables NMI before SEI.
```

## Sources

- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `tools/parity/test_native_relocation.py`

## Open questions

- The bounded probe runs both boot copies and all twelve stub bytes. It follows the unmodified jump to the loop, redirects it to $7E:2468 through the two real stores, then restores it via $00:885F. It never injects an interrupt or assumes one is enabled between those stores.
- X3 uses $00:1FF7 for IRQ. Its $7E:23C0 begins REP #$38 and enters the handler reviewed in x3-interrupts. The identical long target in the two ROM templates does not imply the same routine.
- Do not infer a gameplay hang or add a stall to XSharp from the unmodified template alone. An actual IRQ while that template is selected and the conditions for leaving a preempted wait remain unmeasured.
