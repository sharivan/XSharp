# X3 — Door fallthrough and its two descending Cx4 writes

$01:E3E5 (headerless file offset $00E3E5). Inner loop after $01:E3E0 sets $1F6A=1. The recorded door call site is bypassed in this revision. At $01:E1A7, JSR $E3DD yields A low=1 so BNE $E1BB skips $E1AC through $E1B7. The loop is tested by entering that fallthrough explicitly. DBR $06 selects the Cx4 window, D is the item, M8/X8 on entry. See x3-shared-0081c0 for the preceding task setup and x3-shared-00dd55 for the postlude and consumer.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cx4 window | DBR:$6B00 | 128 | Descending byte clear. This range excludes the second destination. | `01:E3EA` |
| Cx4 window | DBR:$6A00 | 32 | Destination of the indexed long loads. | `01:E3F4`, `01:E3F8` |
| Index | X | 2 | Word countdown during the clear, low byte countdown for the transfer. The caller does not recover the old X. | `01:E3E5`, `01:E3E7`, `01:E3ED`, `01:E3F0`, `01:E3F2`, `01:E3FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:E3F5` | `E0 9F 2F` | encoded | `2F:9FE0` | `01:E3F4` | Long source base encoded in the indexed LDA. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `2F:9FE0` | `179FE0` | `01:E3F4` | 32 | 1 | 1 | 32 | Descending source reads. The command and payload meaning are outside this transfer proof. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E3E5

Clear 128 bytes, then copy 32 bytes to a distinct destination.

```asm
; Source    M   X   Instruction       Interpretation
01:E3E5   8   8   REP #$10          ; Only the index width changes. STZ remains a byte store.
01:E3E7   8  16   LDX #$007F        ; First iteration at offset 127.
01:E3EA   8  16   STZ $6B00,X       ; Descending $06:6B7F..6B00.
01:E3ED   8  16   DEX
01:E3EE   8  16   BPL $01:E3EA      ; DEX sets N after zero wraps to $FFFF.
01:E3F0   8  16   SEP #$10          ; Truncate X and Y to eight bits.
01:E3F2   8   8   LDX #$1F          ; Restart at offset 31.
01:E3F4   8   8   LDA $2F9FE0,X     ; Explicit bank $2F. Source ends at $2F:9FFF.
01:E3F8   8   8   STA $6A00,X       ; Same descending offsets at $06:6A00, preserving order in memory.
01:E3FB   8   8   DEX
01:E3FC   8   8   BPL $01:E3F4      ; Fall through with X=$FF. $E3FE clears $1F6D and $1F6E, increments $1F6C modulo 256 and returns long. Final N/Z follow the count.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-shared-0081c0.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x2/x2-shared-01e32f.md`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`

## Open questions

- Regression. test_x3_life_successors confirms the predicate and the single literal JSL $01:E3E0 in the image. This byte search cannot exclude indirect or mirrored entries. The synthetic $E1AC run installs $0101/$96BF at $0080/$0082 and checks all 160 device writes. In separate opening mode $1F22=$0408, supply a readback pattern, real WRAM helper copy and ready status. $00:DD55 copies 544 bytes to $7F:C040 and requests 0, followed by 12 only for a nonzero postincrement count. Inputs 0,127,255 produce 1,128,0 with matching N/Z and preserved C/V. No Cx4 execution is inferred.
- Comparison. The 40 bytes from $01:E3E0 match X2 $01:E31D, where the Wheel Gator analysis documents a caller. At the same long source address 31 of 32 byte values differ between the reviewed images. The shared code alone cannot establish an active X3 door effect.
- XSharp. BossDoor controls camera constraints and player release. Keep the skipped setup separate from those observed effects. An additional reachable caller or runtime trace would be required to classify its absence as a behavior difference.
