# X2 — Giga Crush seven suspension bits and increment-based restore

Entry `$08:A59F` at file offset `$04259F` in the unheadered image. At $08:9ED8 the setup calls $08:A59F. At $08:A160 the double-clamp exit calls $08:A5C3 at file $0425C3. Both use M8/X8, DBR=$06 and binary arithmetic. All operands are absolute or long, so player D=$09D8 is unchanged. X takes $31, $2A, $23, $1C, $15, $0E and $07. The addressed bytes are $0902, $08FB, $08F4, $08ED, $08E6, $08DF and $08D8. That span includes the first active packet byte and skips the $08D1 record. The save consumes each original byte as a Boolean, clears it and packs bits seven to one. The restore increments the current byte only for set bits. The next short call clears $08D1 and $08D8 unconditionally.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 1 | Temporary shift register shared by both passes. | `08:A59F`, `08:A5AE`, `08:A5B8`, `08:A5C7`, `08:A5CC` |
| Low WRAM | $08D8 | 43 | Only every seventh byte through $0902 is visited. $08D1 is excluded from this loop. | `08:A5A5`, `08:A5A8`, `08:A5D1` |
| Bank $7F | $CD4C | 1 | Bits 7 through 1 remember whether each addressed byte was nonzero. | `08:A5BE`, `08:A5C3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9ED9` | `9F A5 08` | encoded | `08:A59F` | `08:9ED8` | Suspend the seven positions before installing the new channels. |
| `08:A161` | `C3 A5 08` | encoded | `08:A5C3` | `08:A160` | Restore the saved bits as conditional increments. |
| `08:A165` | `D0 A4` | `08` | `08:A4D0` | `08:A164` | Restore window shadows and clear both private channel starts. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9ED8

Setup before the phase-$1A word transfers.

```asm
; Source    M   X   Instruction       Interpretation
08:9ED8   8   8   JSL $08A59F       ; Suspend the seven positions before installing the new channels.
```

### 08:A160

Phase-$10 completion after releasing the freeze.

```asm
; Source    M   X   Instruction       Interpretation
08:A160   8   8   JSL $08A5C3       ; Restore the saved bits as conditional increments.
08:A164   8   8   JSR $A4D0         ; Restore window shadows and clear both private channel starts.
08:A167   8   8   RTS               ; Return to the player dispatcher.
```

### 08:A59F

Boolean snapshot and clear.

```asm
; Source    M   X   Instruction       Interpretation
08:A59F   8   8   STZ $0000         ; Clear the scratch mask.
08:A5A2   8   8   LDX #$31          ; Start at $08D1 plus $31, which is $0902.
08:A5A4   8   8   CLC               ; Prepare a zero bit.
08:A5A5   8   8   LDA $08D1,X
08:A5A8   8   8   STZ $08D1,X       ; STZ does not replace Z from LDA.
08:A5AB   8   8   BEQ $08:A5AE
08:A5AD   8   8   SEC               ; Record one for any nonzero value.
08:A5AE   8   8   ROL $0000         ; Shift carry into bit zero.
08:A5B1   8   8   TXA
08:A5B2   8   8   SEC
08:A5B3   8   8   SBC #$07          ; Step down by seven.
08:A5B5   8   8   TAX
08:A5B6   8   8   BNE $08:A5A4      ; Stop before X=0 is processed.
08:A5B8   8   8   ASL $0000         ; Leave bit zero clear. The previous high bit was zero.
08:A5BB   8   8   LDA $0000
08:A5BE   8   8   STA $7FCD4C       ; Save the even mask. Return A.low=mask, X=0, C=V=0 and N/Z from the mask.
08:A5C2   8   8   RTL
```

### 08:A5C3

Conditional increment restore.

```asm
; Source    M   X   Instruction       Interpretation
08:A5C3   8   8   LDA $7FCD4C
08:A5C7   8   8   STA $0000         ; Copy the saved bits. The bank-$7F mask survives.
08:A5CA   8   8   LDX #$31
08:A5CC   8   8   ASL $0000         ; Bit seven goes to carry first.
08:A5CF   8   8   BCC $08:A5D4      ; Leave an unselected byte untouched.
08:A5D1   8   8   INC $08D1,X       ; Increment the current byte modulo 256.
08:A5D4   8   8   TXA
08:A5D5   8   8   SEC
08:A5D6   8   8   SBC #$07          ; Move to the preceding seven-byte stride.
08:A5D8   8   8   TAX
08:A5D9   8   8   BNE $08:A5CC      ; Stop before $08D1. The low accumulator, X and scratch are zero for a saved even mask.
08:A5DB   8   8   RTL               ; RTL with Z=C=1 and N=V=0.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `docs/parity/native-code/x2/x2-shared-00c96c.md`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- All 128 masks are tested with original nonzero bytes of $80. While suspended, replace $08D8 by $FF and $0902 by $7F. Restore may wrap the former to zero and raise the latter to $80. It never writes the original $80 values back merely because they were nonzero. A separate phase-$10 run observes the transient $08D8 increment followed by a clear.
- X2GigaWindowControl retains only the two private channel records and staging data. Its final clear of both channel enables agrees with the capture. It has no representation of the other six affected addresses as independent enable or live packet bytes. Measure concurrent room HDMA and interrupt copies to $0902 before changing engine behavior.
- The initial header byte can change while the player owns the windows. The CPU probe observes the exact increment and clear order. It does not model a simultaneous HDMA read.
