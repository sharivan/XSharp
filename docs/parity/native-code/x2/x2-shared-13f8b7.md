# X2 — Cx4 register readback, triplet pattern and descending RAM checks

Entry `$13:F8B7` at file offset `$09F8B7` in the unheadered image. At $13:F8B7, $F8E9 and $F92F the two routes run the same first three checks. The first repeats after all other tests. With D=0, DBR=$06 and A8/X8, each handler calls the label prefix, disables NMI, executes the check, enables NMI, advances the secondary displacement by two and tail-jumps to its result writer with byte widths. The register check accumulates mismatches across both visits. The triplet check stops on the first mismatch. The RAM check continues after a mismatch with its failure flag set. Each handler returns through the report writer to its current dispatcher.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $D1 | 1 | Secondary byte displacement incremented twice after each handler. | `13:F8E0`, `13:F8E2`, `13:F926`, `13:F928`, `13:F965`, `13:F967` |
| Low WRAM | $1F53 | 1 | Mismatch count across both register comparisons. | `13:F8D3` |
| Low WRAM | $1F54 | 1 | First bad triplet read sets this byte to one. | `13:F911` |
| Low WRAM | $1F55 | 1 | RAM mismatch sets this byte to one without ending the scan. | `13:F951` |
| Low WRAM | $0000 | 1 | Saved pattern used for the RAM compare and next subtraction. | `13:F941`, `13:F94A`, `13:F954` |
| Cx4 I/O | $7F80 | 48 | Sixteen three-byte groups written and read with patterns $00..FF in steps of $11. | `13:F8F7`, `13:F8FA`, `13:F8FD`, `13:F900`, `13:F905`, `13:F90A` |
| Cx4 RAM | $6000 | 3072 | The RAM pattern loop writes and reads $6BFF down to $6000 inclusive. | `13:F944`, `13:F947` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F8BA` | `57 FA` | `13` | `13:FA57` | `13:F8B9` | Prefix for test zero. |
| `13:F8BD` | `D7 FA` | `13` | `13:FAD7` | `13:F8BC` | Mask NMI for the body. |
| `13:F8DE` | `CE FA` | `13` | `13:FACE` | `13:F8DD` | Enable NMI. |
| `13:F8E7` | `6F FA` | `13` | `13:FA6F` | `13:F8E6` | Report slot zero. |
| `13:F8EC` | `57 FA` | `13` | `13:FA57` | `13:F8EB` | Prefix for test one. |
| `13:F8EF` | `D7 FA` | `13` | `13:FAD7` | `13:F8EE` | Mask NMI. |
| `13:F924` | `CE FA` | `13` | `13:FACE` | `13:F923` | Enable NMI. |
| `13:F92D` | `6F FA` | `13` | `13:FA6F` | `13:F92C` | Report slot one. |
| `13:F932` | `57 FA` | `13` | `13:FA57` | `13:F931` | Prefix for test two. |
| `13:F935` | `D7 FA` | `13` | `13:FAD7` | `13:F934` | Mask NMI. |
| `13:F963` | `CE FA` | `13` | `13:FACE` | `13:F962` | Enable NMI with indexes back to eight bits. |
| `13:F96C` | `6F FA` | `13` | `13:FA6F` | `13:F96B` | Report slot two. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A2F6` | `0322F6` | `13:F8C6`, `13:F8CB` | 10 | 3 | 2 + 1 | 30 | Ten address/value records. The negative sentinel after these rows is read as a word only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:F8B7

Check zero. Compare register values at ten addresses.

```asm
; Source    M   X   Instruction       Interpretation
13:F8B7   8   8   LDA #$00
13:F8B9   8   8   JSR $FA57         ; Prefix for test zero.
13:F8BC   8   8   JSR $FAD7         ; Mask NMI for the body.
13:F8BF   8   8   SEP #$20
13:F8C1   8   8   REP #$10          ; Word indexes and byte data let one row contain a 16-bit address and an 8-bit expected value.
13:F8C3   8  16   LDY #$0000
13:F8C6   8  16   LDX $A2F6,Y       ; Load X from DBR:$A2F6+Y.
13:F8C9   8  16   BMI $13:F8DB      ; The next word is $FFFF at Y=30. Exit without reading the following byte.
13:F8CB   8  16   LDA $A2F8,Y       ; Third byte of a nonterminal row.
13:F8CE   8  16   CMP $0000,X       ; Compare through the same bank, here a hardware mirror.
13:F8D1   8  16   BEQ $13:F8D6
13:F8D3   8  16   INC $1F53         ; Increment on every mismatch, preserving earlier failures on the repeat pass.
13:F8D6   8  16   INY
13:F8D7   8  16   INY
13:F8D8   8  16   INY
13:F8D9   8  16   BRA $13:F8C6      ; Advance Y by three.
```

### 13:F8DB

Finish check zero.

```asm
; Source    M   X   Instruction       Interpretation
13:F8DB   8  16   SEP #$10          ; Return to narrow indexes.
13:F8DD   8   8   JSR $FACE         ; Enable NMI.
13:F8E0   8   8   INC $D1           ; Next secondary displacement is two bytes larger.
13:F8E2   8   8   INC $D1
13:F8E4   8   8   LDA #$00
13:F8E6   8   8   JMP $FA6F         ; Report slot zero.
```

### 13:F8E9

Check one. Write repeated byte patterns to register triplets.

```asm
; Source    M   X   Instruction       Interpretation
13:F8E9   8   8   LDA #$01
13:F8EB   8   8   JSR $FA57         ; Prefix for test one.
13:F8EE   8   8   JSR $FAD7         ; Mask NMI.
13:F8F1   8   8   LDX #$00          ; Triplet byte offset starts at zero.
13:F8F3   8   8   LDY #$10          ; Sixteen byte patterns per triplet.
13:F8F5   8   8   LDA #$00
13:F8F7   8   8   STA $7F80,X       ; Write the same pattern to three consecutive ports.
13:F8FA   8   8   STA $7F81,X
13:F8FD   8   8   STA $7F82,X
13:F900   8   8   CMP $7F80,X       ; Read the ports back in ascending order. Each comparison can stop the scan.
13:F903   8   8   BNE $13:F90F
13:F905   8   8   CMP $7F81,X
13:F908   8   8   BNE $13:F90F
13:F90A   8   8   CMP $7F82,X
13:F90D   8   8   BEQ $13:F916
13:F90F   8   8   LDA #$01
13:F911   8   8   STA $1F54         ; Set the failure byte to one.
13:F914   8   8   BRA $13:F923      ; Skip all remaining patterns and triplets on mismatch.
```

### 13:F916

Advance the byte and the triplet or report the first error.

```asm
; Source    M   X   Instruction       Interpretation
13:F916   8   8   CLC
13:F917   8   8   ADC #$11          ; Add $11 with clear carry after a match. Last tested byte is $FF.
13:F919   8   8   DEY
13:F91A   8   8   BNE $13:F8F7
13:F91C   8   8   INX               ; Increase X by three.
13:F91D   8   8   INX
13:F91E   8   8   INX
13:F91F   8   8   CPX #$30          ; Stop at byte offset $30, after the triplet ending at $7FAF.
13:F921   8   8   BNE $13:F8F3
13:F923   8   8   JSR $FACE         ; Enable NMI.
13:F926   8   8   INC $D1           ; Advance the secondary byte offset by two.
13:F928   8   8   INC $D1
13:F92A   8   8   LDA #$01
13:F92C   8   8   JMP $FA6F         ; Report slot one.
```

### 13:F92F

Check two. Descend over 3072 addresses, 16 byte patterns each.

```asm
; Source    M   X   Instruction       Interpretation
13:F92F   8   8   LDA #$02
13:F931   8   8   JSR $FA57         ; Prefix for test two.
13:F934   8   8   JSR $FAD7         ; Mask NMI.
13:F937   8   8   REP #$10          ; Word indexes for $0BFF down to zero.
13:F939   8  16   LDX #$0BFF
13:F93C   8  16   LDA #$FF          ; Each address starts with $FF.
13:F93E   8  16   LDY #$0010
13:F941   8  16   STA $0000         ; Save the pattern before overwriting A with readback.
13:F944   8  16   STA $6000,X       ; Write through DBR into the Cx4 range.
13:F947   8  16   LDA $6000,X
13:F94A   8  16   CMP $0000         ; Compare readback with the saved byte.
13:F94D   8  16   BEQ $13:F954
13:F94F   8  16   LDA #$01
13:F951   8  16   STA $1F55         ; Sticky failure. Continue testing.
13:F954   8  16   LDA $0000         ; Reload the intended pattern even after a mismatch.
13:F957   8  16   SEC
13:F958   8  16   SBC #$11          ; Subtract $11 with SEC in binary arithmetic.
13:F95A   8  16   DEY
13:F95B   8  16   BNE $13:F941      ; After 16 writes the final tested pattern was zero.
13:F95D   8  16   DEX
13:F95E   8  16   BPL $13:F93C      ; Exit when X wraps to $FFFF.
13:F960   8  16   SEP #$10
13:F962   8   8   JSR $FACE         ; Enable NMI with indexes back to eight bits.
13:F965   8   8   INC $D1           ; Advance the secondary byte offset by two.
13:F967   8   8   INC $D1
13:F969   8   8   LDA #$02
13:F96B   8   8   JMP $FA6F         ; Report slot two.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `tools/parity/test_native_cartridge.py`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- The CPU test matches the ten expected register rows against the writes at $00:80BE and confirms that the additional $7F4C setup write has no row. It injects two mismatches, then checks a separate entry with an already nonzero result. The triplet probe exercises all 16 triplets, all 16 values, and a first mismatch in each byte. The RAM probe checks the highest address and runs the final two addresses including a transient fault. The complete RAM iteration count is derived from the loops.
- X2Cx4Geometry exposes heading and polar velocity functions. A matching geometry result provides no register readback or Cx4 RAM model for these checks. Device fixtures provide explicit responses, and the full effect of cartridge timing, retries and NMI traffic remains open.
- The register table ends with a negative word sentinel. Tests use the boot register state in X2 USA. Additional Cx4 software versions and other games are outside this mapping.
