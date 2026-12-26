# X3 — Startup probes the cartridge mapping before selecting the diagnostic

$00:D8D2 (headerless file offset $0058D2). A near call from $00:820A with D=0, DBR=$06, M8 X8 reaches an eight-pair read from two ROM banks. A count of matching bytes governs a possible second trial and the value checked later at $05:F8C3. The pinned image takes the first success path when both ROM windows return the reviewed bytes. Device registers in bank $06 and WRAM bank $7F are distinct.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $088F | 1 | Expected value of the mapping register for the later diagnostic. | `00:D8DD`, `00:D936`, `00:D940` |
| Low WRAM | $0890 | 16 | First two eight-byte windows concatenated in increasing address order. | `00:D8EB`, `00:D8F2`, `00:D8FA` |
| Low WRAM | $08A0 | 16 | Optional second sample after switching the register. | `00:D917`, `00:D91E`, `00:D926` |
| Cartridge register in DBR $06 | $7F52 | 1 | Initial zero, changed to one only on a first mismatch. | `00:D8E0`, `00:D90C`, `00:D93D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:820B` | `D2 D8` | `00` | `00:D8D2` | `00:820A` | Enter the startup mapping probe. |
| `00:D8D7` | `25 86` | `00` | `00:8625` | `00:D8D6` | Rising transition. |
| `00:D8DA` | `C1 80 00` | encoded | `00:80C1` | `00:D8D9` | Install the control register defaults. |
| `00:D944` | `00 F8 05` | encoded | `05:F800` | `00:D943` | Invoke the diagnostic. |
| `00:D94B` | `47 86` | `00` | `00:8647` | `00:D94A` | Descending transition. |
| `00:D94E` | `F5 86` | `00` | `00:86F5` | `00:D94D` | Display cleanup. |
| `00:D951` | `62 81` | `00` | `00:8162` | `00:D950` | Yield once on the caller stack. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `00:FEF0` | `007EF0` | `00:D8E7` | 8 | 1 | 1 | 8 | First read window. |
| `32:FEF0` | `197EF0` | `00:D8EE` | 8 | 1 | 1 | 8 | Second read window. |
| `06:A629` | `032629` | `00:D8FD` | 16 | 1 | 1 | 16 | Reference bytes compared in descending order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:820A

Caller.

```asm
; Source    M   X   Instruction       Interpretation
00:820A   8   8   JSR $D8D2         ; Return via the final scheduler suspension.
00:820D   8   8   LDA $7EFFFF       ; The cold initialization decision uses this load, not a returned flag.
00:8211   8   8   BNE $00:8226
```

### 00:D8D2

Default configuration and comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:D8D2   8   8   LDX #$01
00:D8D4   8   8   LDY #$02
00:D8D6   8   8   JSR $8625         ; Rising shadow transition with delay one and step two.
00:D8D9   8   8   JSL $0080C1       ; Reinstall the cartridge control registers.
00:D8DD   8   8   STZ $088F         ; Initial expected value zero.
00:D8E0   8   8   STZ $7F52         ; Select zero at the separate cartridge register.
00:D8E3   8   8   LDX #$07
00:D8E5   8   8   LDY #$00
00:D8E7   8   8   LDA $00FEF0,X     ; Copy the last eight bytes of the first test range in descending order.
00:D8EB   8   8   STA $0890,X
00:D8EE   8   8   LDA $32FEF0,X     ; Read a second bank at the same offset.
00:D8F2   8   8   STA $0898,X
00:D8F5   8   8   DEX
00:D8F6   8   8   BPL $00:D8E7
00:D8F8   8   8   LDX #$0F
00:D8FA   8   8   LDA $0890,X
00:D8FD   8   8   CMP $A629,X       ; DBR=$06 supplies the reference sequence.
00:D900   8   8   BNE $00:D903
00:D902   8   8   INY               ; Count equal bytes in Y. All sixteen positions are visited.
00:D903   8   8   DEX
00:D904   8   8   BPL $00:D8FA
00:D906   8   8   CPY #$10
00:D908   8   8   BEQ $00:D943      ; If Y=$10, go directly to the diagnostic.
```

### 00:D90A

Second trial on a mismatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D90A   8   8   LDA #$01
00:D90C   8   8   STA $7F52         ; Select one before sampling the same ROM windows again.
00:D90F   8   8   LDX #$07
00:D911   8   8   LDY #$00
00:D913   8   8   LDA $00FEF0,X
00:D917   8   8   STA $08A0,X       ; Use a different destination so both samples survive.
00:D91A   8   8   LDA $32FEF0,X
00:D91E   8   8   STA $08A8,X
00:D921   8   8   DEX
00:D922   8   8   BPL $00:D913
00:D924   8   8   LDX #$0F
00:D926   8   8   LDA $08A0,X
00:D929   8   8   CMP $A629,X       ; Compare against the same reference.
00:D92C   8   8   BNE $00:D92F
00:D92E   8   8   INY
00:D92F   8   8   DEX
00:D930   8   8   BPL $00:D926
00:D932   8   8   CPY #$10
00:D934   8   8   BEQ $00:D93B      ; Only a full match reaches $D93B.
00:D936   8   8   STZ $088F         ; On a second mismatch, expected zero is retained. There is no matching reset of $7F52 here.
00:D939   8   8   BRA $00:D943
```

### 00:D93B

Convergence and scheduler return.

```asm
; Source    M   X   Instruction       Interpretation
00:D93B   8   8   LDA #$01
00:D93D   8   8   STA $7F52         ; Repeat the selection of one on the second success path.
00:D940   8   8   STA $088F         ; This time save one as expected readback.
00:D943   8   8   JSL $05F800       ; The diagnostic compares $7F52 against $088F before the other register pairs.
00:D947   8   8   LDX #$01
00:D949   8   8   TXY
00:D94A   8   8   JSR $8647         ; Request the descending shadow transition with both parameters one.
00:D94D   8   8   JSR $86F5
00:D950   8   8   JMP $8162         ; The final JMP yields on the existing near-call stack. Resume at $00:820D in byte widths. A, X, Y and arithmetic flags are temporary.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0087d7.md`
- `docs/parity/native-code/x3/x3-shared-008641.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`

## Open questions

- Regression. test_x3_boot_tail.py executes the actual startup before the first stage-zero request on two input routes. Neither reaches $00:D90A. The test supplies normal ROM reads for both windows and echo behavior for the control register. The fallback description follows instructions only and cannot establish the alternate hardware mapping.
- XSharp. BizHawkStart handles an imported state. Its stored WRAM values are separate evidence from these diagnostic samples at power-on. A write to the short operand $7F52 under DBR=$06 is not a write to any part of the stage buffer in bank $7F.
