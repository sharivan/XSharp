# X2 — Player pose cache and conditional queue call

At 08:949C, headerless file 04149C, the caller has returned from JSR $C12D. The player update has D=$09D8, DB=$06 and M8/X8. Bit six of absolute $0CD8 or a different seven-bit pose requests a call to $08:C9B8. A call with a clean +$17 returns without descriptors. Equal poses without a forced call preserve a pending bit. The code always updates the separate cached low seven bits before continuing at $08:94B3.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute low WRAM | $0CD8 | 1 | Bit six forces the call independently of image equality. This gate does not clear it. | `08:949C`, `08:949F` |
| Player D=$09D8 | +$17 | 1 | The low seven bits select a relative pointer, and the pending bit is cleared by the writer only if it runs. The byte can keep its high bit across successive cache hits. | `08:94A1`, `08:94A3`, `08:94A9`, `08:94AD`, `08:94AF` |
| Player D=$09D8 | +$A4 | 1 | Previous pose at $0A7C, compared as an unmasked byte. The final store limits it to $00 through $7F. This is distinct from the absolute queue cursor at $00A4. | `08:94A5`, `08:94A7`, `08:94B1` |
| Player D=$09D8 | +$31 | 2 | Table for the pending writer, $9609 throughout the existing Gap Jumps callback fixture. The writer changes DB to $05 to read the relative offsets. | `08:94A9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:94AA` | `B8 C9 08` | encoded | `08:C9B8` | `08:94A9` | Long call to the pose queue service. Its PLP restores the flags at the call. Control resumes at $08:94AD. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:949C

Enter after animation processing. Compare only the image bits unless the absolute force latch overrides the comparison. The cache is relative to D. The queue cursor of the same low byte is absolute.

```asm
; Source    M   X   Instruction       Interpretation
08:949C   8   8   BIT $0CD8         ; BIT copies memory bit six to V. Its Z result is irrelevant to this branch.
08:949F   8   8   BVS $08:94A9      ; When V is set, skip the cache comparison and call the writer even with a clean image.
08:94A1   8   8   LDA $17           ; Load image bits and the pending flag.
08:94A3   8   8   AND #$7F          ; Mask only A. The flag in RAM remains live.
08:94A5   8   8   CMP $A4           ; Compare the seven-bit image against the previous cached byte.
08:94A7   8   8   BEQ $08:94AD      ; An unchanged pose bypasses the call and leaves bit seven in RAM untouched.
08:94A9   8   8   JSL $08C9B8       ; The writer tests the pending bit. A pending entry consumes it even for an empty list.
08:94AD   8   8   LDA $17           ; Read the resulting flag byte on both paths. This is the second capture boundary.
08:94AF   8   8   AND #$7F          ; A now contains the post-call image. N clears. Z reports image zero.
08:94B1   8   8   STA $A4           ; Store to $0A7C without changing flags. Fall through to the remaining player cleanup.
```

## Sources

- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-pose-programs/README.md`
- `XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs`
- `XSharp.Gameplay.X2/X2PlayerGraphicsData.cs`
- `XSharp.Tests/X2SpriteGraphicsControlTests.cs`
- `XSharp.Tests/Fixtures/X2/x2-player-graphics-source.json`
- `XSharp.Tests/Fixtures/X2/player-graphics-transfers-gap.csv`
- `tools/parity/test_native_pose_cpu.py`
- `tools/parity/native_pose_comparison.py`

## Open questions

- The CPU replay consumes the 4,185 recorded callback pairs, carries the cache forward and checks flags and 2,097 complete request tuples. Frame 2,185 has no callback row. The isolated test does not advance the machine through that interval.
- X2SpriteGraphicsControl.Step matches the conditional consumption of bit seven, including an unchanged pending image. The independent .NET 9 comparison also covers the compiled 112-pose player table. The component returns requests without claiming to reproduce native CPU time or shared queue pressure.
- X1 uses a five-byte descriptor and X3 supports an alternate $1000 bias and a table-byte comparison. See the separate worker and controller reviews before applying this cache key to another title.
