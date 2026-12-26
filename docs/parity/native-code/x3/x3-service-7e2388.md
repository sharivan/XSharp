# X3 — One-shot VRAM transfer following the paired Cx4 record consumer

The $7E:2311 short call runs inside the relocated interrupt code. Its destination at $7E:2388 uses the 56-byte ROM block $08:8388..83BF (file $040388..0403BF). X2 has identical bytes. In X3 the $04:DA7E consumer increments $1F67 after a nonempty drain, and $05:A216 sets up the two fixed rows and zero destination. The worker uses M8/X8 and DBR in a low-WRAM and I/O mirror. D is unused. Zero leaves the channel and indices untouched and returns A low zero with Z set and N clear. Every nonzero value, even $FF, is consumed as one request. The active RTS leaves A low one, X zero, N/Z clear and both widths eight. Both paths preserve B, Y, D, DBR, C and V.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F67 | 1 | Byte flag tested and cleared before DMA. Multiple increments can coalesce or wrap to zero. | `08:8388`, `08:838B`, `08:838D` |
| Low WRAM | $1F73 | 2 | Destination in VRAM words. The worker does not advance the WRAM copy. | `08:8397`, `08:839A` |
| PPU | $2115..2117 | 3 | VRAM increment control followed by a 16-bit destination. | `08:8392`, `08:839A` |
| DMA channel 0 | $4300..4306 | 7 | Transfer mode, B-bus destination byte, 24-bit start and little-endian count. | `08:839F`, `08:83A4`, `08:83AA`, `08:83AF`, `08:83B5` |
| CPU I/O | $420B | 1 | Start the programmed channel only after all seven fields are present. | `08:83BA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | PBR is $7E after relocation, not the source bank $08. |
| `08:83A8` | `00 63` | `00` | `00:6300` | `08:83A7` | The immediate offset in X is paired with the zero bank written at $7E:23AF. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:8311

Call with the program bank already at $7E.

Executed from `7E:2311` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8311  7E:2311   8   8   JSR $2388         ; The operand selects a WRAM function in the same bank. Both paths resume at $7E:2314.
```

### 08:8388

Consume a byte flag and program channel zero. One pass never loops on the previous count.

Executed from `7E:2388` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8388  7E:2388   8   8   LDA $1F67         ; Read only the low flag, independently of $1F68.
08:838B  7E:238B   8   8   BEQ $08:83BF      ; Zero skips every store and every width change.
08:838D  7E:238D   8   8   STZ $1F67         ; Clear the request before the first display register write.
08:8390  7E:2390   8   8   LDA #$80
08:8392  7E:2392   8   8   STA $2115         ; Increment the VRAM word address after the high byte.
08:8395  7E:2395   8   8   REP #$10          ; Keep A in bytes. X and Y widen.
08:8397  7E:2397   8  16   LDX $1F73         ; Read the destination word selected by the producer.
08:839A  7E:239A   8  16   STX $2116         ; One word store programs both address bytes.
08:839D  7E:239D   8  16   LDA #$01
08:839F  7E:239F   8  16   STA $4300         ; DMA mode 1 with incrementing source.
08:83A2  7E:23A2   8  16   LDA #$18
08:83A4  7E:23A4   8  16   STA $4301         ; Alternate $2118 and $2119.
08:83A7  7E:23A7   8  16   LDX #$6300
08:83AA  7E:23AA   8  16   STX $4302         ; Source offset $6300.
08:83AD  7E:23AD   8  16   LDA #$00
08:83AF  7E:23AF   8  16   STA $4304         ; Bank zero, yielding $00:6300.
08:83B2  7E:23B2   8  16   LDX #$0900
08:83B5  7E:23B5   8  16   STX $4305         ; Length $0900 bytes, equivalent to $0480 destination words.
08:83B8  7E:23B8   8  16   LDA #$01
08:83BA  7E:23BA   8  16   STA $420B         ; Enable just channel zero.
08:83BD  7E:23BD   8  16   SEP #$10          ; Discard X high $09. X low is zero. Y was widened without modification.
08:83BF  7E:23BF   8   8   RTS               ; The zero branch and the active path share the return.
```

## Sources

- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-shared-05a216.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x2/x2-shared-04cb8e.md`
- `tools/parity/test_native_relocation.py`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- The regression connects each two-row producer to the corresponding consumer and the relocated transfer worker. A status fixture reports ready. The executed wrappers write selectors 8, 8, 2 and X values 1, 1, 0. Only the first two also submit Y values 1, 0. Starting at $1F67=$FF suppresses the transfer by wrapping to zero. A prior value of five still requests only one transfer. The test invokes each stage in turn, without modeling interrupt arrival.
- The tests execute the real boot copy, the short call and the stores with an empty flag and four distinct nonzero values. The probe records the hardware request only. It does not move the payload or determine whether rendering observes it.
- Compare actor $60 with the shorter producers at $10 and $4F. BaseEngine.UpdateSpriteLayer deals with managed display order. It cannot establish the VRAM address or timing of this transfer. X2 actor $6D uses destination $1000 with the same worker bytes, whereas the X3 actor $60 producer writes zero.
