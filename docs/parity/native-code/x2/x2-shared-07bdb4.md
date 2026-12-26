# X2 — Crystal Snail facing at the end of the opening animation

Entry `$07:BDB4` at file offset `$03BDB4` in the unheadered image. The JSR at $07:BA22 runs on the negative animation marker before the already reviewed ground decision at $07:BE9B. D identifies the boss body. DBR=$06 supplies the low WRAM mirror. Enter with A and indexes eight bits. Widen A only, compare unsigned integer player X to body X and store $40 when player X is greater than or equal, zero otherwise. Return short with M8/X8, the full player word in B:A, X equal to the written direction, Y unchanged and carry set for the right-facing result. On the right branch LDX clears N and Z. On the left branch they still reflect the word comparison.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crystal Snail body at D | +$05 | 2 | Integer body X. | `07:BDBB` |
| Crystal Snail body at D | +$39 | 1 | Facing latch zero or $40. | `07:BDC1` |
| Low WRAM | $09DD | 2 | Integer player X. | `07:BDB8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BA23` | `B4 BD` | `07` | `07:BDB4` | `07:BA22` | Refresh the retained direction. |
| `07:BA26` | `9B BE` | `07` | `07:BE9B` | `07:BA25` | Choose idle or fall independently from floor bit two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BA22

Opening completion from the shared ground review.

```asm
; Source    M   X   Instruction       Interpretation
07:BA22   8   8   JSR $BDB4         ; Refresh the retained direction.
07:BA25   8   8   JMP $BE9B         ; Choose idle or fall independently from floor bit two.
```

### 07:BDB4

Word comparison and byte direction.

```asm
; Source    M   X   Instruction       Interpretation
07:BDB4   8   8   REP #$20          ; Word accumulator only.
07:BDB6  16   8   LDX #$00          ; Default to a zero direction byte.
07:BDB8  16   8   LDA $09DD         ; Read the integer player coordinate.
07:BDBB  16   8   CMP $05
07:BDBD  16   8   BCC $07:BDC1      ; Player left of the body preserves X=0.
07:BDBF  16   8   LDX #$40          ; Equality also chooses $40.
07:BDC1  16   8   STX $39           ; Write just one byte, preserving the adjacent shell byte.
07:BDC3  16   8   SEP #$20          ; Restore M8 without changing comparison carry.
07:BDC5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-shared-07be9b.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `tools/parity/test_x2_bank07_scene_bosses.py`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- The earlier ground-decision test already covers equality at zero. Exercise both sides around $1234, the $7FFF/$8000 split and full word wrap. With player zero and body $FFFF, C is clear and N is also clear. This is an unsigned decision. The following jump overwrites X but retains +$39.
- CrystalSnailControl.Fight uses PlayerX >= X in the Phase.Open end branch before LandOrFall, matching this order. The recoil and slow-time callers also use LandOrFall but do not run this facing update there. Compare the next body attribute update separately from the direction latch.
