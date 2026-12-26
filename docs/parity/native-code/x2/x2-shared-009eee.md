# X2 — Common palette calls and two serialized resource tasks

Entry `$00:9EEE` at file offset `$001EEE` in the unheadered image. After the conditional second-camera pass, all routes join at $9EEE. M8/X8, D=0, DBR=$06, binary arithmetic. Two partial palette requests precede list zero. A third partial request and a full descriptor follow. After one scheduler count, $AD1C registers entry $AD38 on slot $10 and $B0E5 later registers $B101 on slot $20. Each registration is followed by at least one suspension before the first poll of its active byte. The second registration waits for the first byte to clear. Only when the second active byte clears does $9F2A continue with $B1B2, camera activation and event indexing.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0040 | 4 | First task state, delay and entry. Only the state byte is tested. | `00:9F14`, `00:9F1A`, `00:9F1D` |
| Low WRAM | $0050 | 4 | Second task state, delay and entry. The first task must have cleared its state before this assignment. | `00:9F1F`, `00:9F25`, `00:9F28` |
| Low WRAM | $0300 | 512 | Palette staging base used by the partial and full descriptor helpers. No claim that these calls replace every byte. | `00:9EF2`, `00:9EFA`, `00:9F07`, `00:9F0D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9EF3` | `00 80 01` | encoded | `01:8000` | `00:9EF2` | Partial palette X=$10, Y=0. |
| `00:9EFB` | `00 80 01` | encoded | `01:8000` | `00:9EFA` | Second partial palette X=$30, Y=$40. |
| `00:9F01` | `B6 AF` | `00` | `00:AFB6` | `00:9F00` | Submit list zero between palette pairs. |
| `00:9F08` | `00 80 01` | encoded | `01:8000` | `00:9F07` | Third partial palette X=$20, Y=$1C. |
| `00:9F0E` | `11 80 01` | encoded | `01:8011` | `00:9F0D` | Load full descriptor $A0. |
| `00:9F12` | `5F 81` | `00` | `00:815F` | `00:9F11` | Yield before starting the first worker. |
| `00:9F15` | `1C AD` | `00` | `00:AD1C` | `00:9F14` | Register $AD38 with state and delay word $0101 at $0040. |
| `00:9F18` | `5F 81` | `00` | `00:815F` | `00:9F17` | Always wait before observing slot one. |
| `00:9F20` | `E5 B0` | `00` | `00:B0E5` | `00:9F1F` | Register $B101 with word $0101 at $0050. |
| `00:9F23` | `5F 81` | `00` | `00:815F` | `00:9F22` | Always wait before observing slot two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9EEE

Common continuation across both camera paths.

```asm
; Source    M   X   Instruction       Interpretation
00:9EEE   8   8   LDX #$10
00:9EF0   8   8   LDY #$00
00:9EF2   8   8   JSL $018000       ; Partial palette X=$10, Y=0.
00:9EF6   8   8   LDX #$30
00:9EF8   8   8   LDY #$40
00:9EFA   8   8   JSL $018000       ; Second partial palette X=$30, Y=$40.
00:9EFE   8   8   LDY #$00
00:9F00   8   8   JSR $AFB6         ; Submit list zero between palette pairs.
00:9F03   8   8   LDX #$20
00:9F05   8   8   LDY #$1C
00:9F07   8   8   JSL $018000       ; Third partial palette X=$20, Y=$1C.
00:9F0B   8   8   LDY #$A0
00:9F0D   8   8   JSL $018011       ; Load full descriptor $A0.
00:9F11   8   8   JSR $815F         ; Yield before starting the first worker.
```

### 00:9F14

Ordered registrations and do-while waits.

```asm
; Source    M   X   Instruction       Interpretation
00:9F14   8   8   JSR $AD1C         ; Register $AD38 with state and delay word $0101 at $0040.
00:9F17   8   8   JSR $815F         ; Always wait before observing slot one.
00:9F1A   8   8   LDA $0040         ; Inspect just the low state byte.
00:9F1D   8   8   BNE $00:9F17      ; Nonzero repeats the suspension. The next registration has not happened yet.
00:9F1F   8   8   JSR $B0E5         ; Register $B101 with word $0101 at $0050.
00:9F22   8   8   JSR $815F         ; Always wait before observing slot two.
00:9F25   8   8   LDA $0050         ; Read the second state byte.
00:9F28   8   8   BNE $00:9F22      ; Any nonzero state repeats. Zero leaves A.low=0 and Z=1 at $9F2A.
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-shared-00a151.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-00c46e.md`
- `docs/parity/native-code/x2/x2-service-00b110.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-shared-00b347.md`
- `tools/parity/test_x2_bank00_checkpoint.py`

## Open questions

- Regression records the common call order after both stage-zero outcomes and three stage-seven points. An extra second-camera pass wraps $FF80 to $0080 temporarily and restores $FF80. Both outcomes of the preceding $1FB5 test still call $B83A. The palette and scene-loading operations in that test are intercepted.
- The second regression runs both registration services with real task headers. It simulates retirement after either one and one or three and four waits. Nonzero high delay bytes do not prevent the following step. The final two camera increments precede event indexing, even when the first wraps from $FF to zero. No timeout occurs in either poll loop.
- MMXCore exposes checkpoint resource selectors. The two native active-byte handoffs separate selection from completion. Compare host visibility of both resources and the first event scan before treating synchronous import as equivalent. The worker internals, interrupt latency and transfer payloads are outside the ordering probe.
