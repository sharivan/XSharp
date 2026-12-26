# X2 — Detailed check three and the mirrored internal ROM sum

Entry `$13:F96E` at file offset `$09F96E` in the unheadered image. The detailed route enters at primary displacement two and secondary displacement six. D=0, DBR=$06, binary mode and byte widths are required. The worker $13:FAE0 uses 48 outer iterations of 16 requests. Each stages an $0800-byte transfer from a high half-bank to $6000, then calls command $40 with alternating X=0 and X=1. The low response word contributes to a running 16-bit total. Starting at source bank $20, a second word accumulates the same responses. The final sum therefore counts the last sixteen of 48 physical banks twice and compares with $00:FFDE. The handler enables NMI and advances $D1 by two before the status writer. The worker returns M8/X8. Z is set by equality or updated by INC on mismatch.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0880 | 3 | Source long pointer. Middle and high bytes form the advancing cursor word. | `13:FAF4`, `13:FAF9`, `13:FAFE`, `13:FB2C`, `13:FB45`, `13:FB51`, `13:FBB2`, `13:FBB8`, `13:FBBE` |
| Low WRAM | $0883 | 2 | Remaining banks and remaining blocks in the current bank, both bytes. | `13:FB03`, `13:FB08`, `13:FB4A`, `13:FB54` |
| Low WRAM | $0885 | 2 | Running total of all responses modulo 65536. | `13:FAE6`, `13:FB23`, `13:FB29`, `13:FB5B` |
| Low WRAM | $0887 | 2 | Running total for banks $20..2F only. | `13:FAEC`, `13:FB35`, `13:FB3B`, `13:FB5E` |
| Low WRAM | $0889 | 1 | Alternating command parameter. | `13:FAE3`, `13:FB10`, `13:FB19`, `13:FB1E` |
| Low WRAM | $1F56 | 1 | Mismatch count for the final header comparison. | `13:FB69` |
| Cx4 I/O | $7F40 | 7 | Source pointer, length word $0800 and destination word $6000. | `13:FBB5`, `13:FBBB`, `13:FBC1`, `13:FBC4`, `13:FBC9`, `13:FBCC`, `13:FBD1` |
| Cx4 I/O | $7F5E | 1 | Busy indicator, bit six. | `13:FBAD`, `13:FBB0` |
| Cx4 I/O | $7F80 | 2 | Low response word, read a second time for each of the final 256 blocks. | `13:FB26`, `13:FB38` |
| LoROM header | $00:FFDE | 2 | Stored sum, compared as little-endian word. | `13:FB61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F971` | `57 FA` | `13` | `13:FA57` | `13:F970` | Select label three. |
| `13:F974` | `D7 FA` | `13` | `13:FAD7` | `13:F973` | Mask NMI. |
| `13:F977` | `E0 FA` | `13` | `13:FAE0` | `13:F976` | Check the mirrored total against the header. |
| `13:F97A` | `CE FA` | `13` | `13:FACE` | `13:F979` | Enable NMI. |
| `13:F983` | `6F FA` | `13` | `13:FA6F` | `13:F982` | Report result three. |
| `13:FB0C` | `AD FB` | `13` | `13:FBAD` | `13:FB0B` | Stage a Cx4 transfer and wait for the helper. |
| `13:FB16` | `80 26 7E` | encoded | `7E:2680` | `13:FB15` | Real relocated command wrapper. Polls busy before returning. |
| `13:FBD7` | `89 26 7E` | encoded | `7E:2689` | `13:FBD6` | A=0 to the $7E:2689 vector, which publishes $7F47. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F96E

Detailed test three wrapper.

```asm
; Source    M   X   Instruction       Interpretation
13:F96E   8   8   LDA #$03
13:F970   8   8   JSR $FA57         ; Select label three.
13:F973   8   8   JSR $FAD7         ; Mask NMI.
13:F976   8   8   JSR $FAE0         ; Check the mirrored total against the header.
13:F979   8   8   JSR $FACE         ; Enable NMI.
13:F97C   8   8   INC $D1           ; Advance the secondary displacement by two.
13:F97E   8   8   INC $D1
13:F980   8   8   LDA #$03
13:F982   8   8   JMP $FA6F         ; Report result three.
```

### 13:FAE0

Initialize source cursor, two totals and counters. Submit the next transfer.

```asm
; Source    M   X   Instruction       Interpretation
13:FAE0   8   8   STZ $7F4C         ; Clear the cartridge register before the scan.
13:FAE3   8   8   STZ $0889         ; First command uses X=0.
13:FAE6   8   8   STZ $0885         ; Zero both 16-bit totals as four byte stores.
13:FAE9   8   8   STZ $0886
13:FAEC   8   8   STZ $0887
13:FAEF   8   8   STZ $0888
13:FAF2   8   8   LDA #$00
13:FAF4   8   8   STA $0880         ; Low source byte stays at zero.
13:FAF7   8   8   LDA #$80
13:FAF9   8   8   STA $0881         ; Middle byte starts at $80.
13:FAFC   8   8   LDA #$00
13:FAFE   8   8   STA $0882         ; Bank starts at zero.
13:FB01   8   8   LDA #$30
13:FB03   8   8   STA $0883         ; 48 outer iterations.
13:FB06   8   8   LDA #$10
13:FB08   8   8   STA $0884         ; Sixteen 2048-byte units per bank.
13:FB0B   8   8   JSR $FBAD         ; Stage a Cx4 transfer and wait for the helper.
13:FB0E   8   8   LDA #$0E
13:FB10   8   8   LDX $0889
13:FB13   8   8   LDY #$40          ; Command $40 with selector from $0889.
13:FB15   8   8   JSL $7E2680       ; Real relocated command wrapper. Polls busy before returning.
13:FB19   8   8   LDA $0889
13:FB1C   8   8   EOR #$01          ; Flip the selector for the next call.
13:FB1E   8   8   STA $0889
```

### 13:FB21

Add the returned word and advance the source.

```asm
; Source    M   X   Instruction       Interpretation
13:FB21   8   8   REP #$21          ; REP #$21 widens A and clears carry.
13:FB23  16   8   LDA $0885
13:FB26  16   8   ADC $7F80         ; Add the response to the total for all physical banks.
13:FB29  16   8   STA $0885
13:FB2C  16   8   LDA $0881
13:FB2F  16   8   CMP #$2000        ; Cursor word is bank shifted by eight plus the middle address byte.
13:FB32  16   8   BCC $13:FB3E      ; No second contribution below bank $20.
13:FB34  16   8   CLC               ; Do not carry overflow from either comparison or first addition.
13:FB35  16   8   LDA $0887
13:FB38  16   8   ADC $7F80         ; Include the same response in the mirrored-tail subtotal.
13:FB3B  16   8   STA $0887
13:FB3E  16   8   CLC               ; Discard prior carry before updating the cursor.
13:FB3F  16   8   LDA $0881
13:FB42  16   8   ADC #$0008        ; Eight units of $100 bytes. A transition from $F8 to zero also increments the bank.
13:FB45  16   8   STA $0881
13:FB48  16   8   SEP #$20
13:FB4A   8   8   DEC $0884
13:FB4D   8   8   BNE $13:FB0B      ; Repeat until all 16 blocks have been submitted.
13:FB4F   8   8   LDA #$80
13:FB51   8   8   STA $0881         ; Restore $80 as middle address for the next high half-bank.
13:FB54   8   8   DEC $0883
13:FB57   8   8   BNE $13:FB06      ; After the terminal decrement the stored source is $30:8000.
```

### 13:FB59

Combine totals and compare with the stored word.

```asm
; Source    M   X   Instruction       Interpretation
13:FB59   8   8   REP #$21          ; Clear carry and widen A only.
13:FB5B  16   8   LDA $0885
13:FB5E  16   8   ADC $0887         ; Add the mirrored-tail subtotal modulo 65536.
13:FB61  16   8   CMP $00FFDE       ; Read the internal header through a long operand.
13:FB65  16   8   SEP #$20
13:FB67   8   8   BEQ $13:FB6C      ; SEP preserves the comparison zero flag.
13:FB69   8   8   INC $1F56         ; Mismatch increments result three.
13:FB6C   8   8   RTS
```

### 13:FBAD

Set up the CPU-side copy request and wait for submission.

```asm
; Source    M   X   Instruction       Interpretation
13:FBAD   8   8   BIT $7F5E         ; Memory BIT loads V from bit six of status.
13:FBB0   8   8   BVS $13:FBAD      ; Poll again while busy, with no local timeout.
13:FBB2   8   8   LDA $0880
13:FBB5   8   8   STA $7F40         ; Low source address byte.
13:FBB8   8   8   LDA $0881
13:FBBB   8   8   STA $7F41         ; Middle address byte.
13:FBBE   8   8   LDA $0882
13:FBC1   8   8   STA $7F42         ; Bank byte.
13:FBC4   8   8   STZ $7F43         ; Length low byte zero.
13:FBC7   8   8   LDA #$08
13:FBC9   8   8   STA $7F44         ; Length high byte eight.
13:FBCC   8   8   STZ $7F45         ; Destination low byte zero.
13:FBCF   8   8   LDA #$60
13:FBD1   8   8   STA $7F46         ; Destination high byte $60.
13:FBD4   8   8   LDA #$00
13:FBD6   8   8   JSL $7E2689       ; A=0 to the $7E:2689 vector, which publishes $7F47.
13:FBDA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/native_cartridge.py`
- `tools/parity/test_native_cartridge.py`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression runs the real loader, both WRAM calls, all 768 address advances and the full CPU accumulation. The first two simulated status reads are busy. Every response is supplied explicitly as a 2048-byte sum from the matching source range. The first accumulator ends at $1052 and the second at $F965. Their low word $09B7 matches both the header and native_cartridge.checksum(image,11). Incrementing only the scratch total selects the error path.
- The physical extent remains $180000 bytes. The second addition matches the 2 MiB logical mirroring model used by the offline cartridge verifier. No extra file bytes are counted or stored. The register and cursor trace verifies the CPU-side algorithm. The actual command calculation, completion delay and device access arbitration still need a hardware trace.
- X2Cx4Geometry implements heading and velocity. It supplies neither these device requests nor the boot result state. A host cartridge validator can compare the right total without modeling the command sequence. This is independent of in-game geometry parity.
