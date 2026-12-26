# X2 — Wheel Gator room initialization between Cx4 clearing and command publication

Entry `$01:E32F` at file offset `$00E32F` in the unheadered image. This loop fills the exact gap between $01:E32D and $01:E33B of x2-pool-f59a-07. The stage-eight door at $29:F4C8 (type zero, ID seven, parameter $8F) reaches $01:E31D from $01:E0DB. A second caller, $00:9CE8, requires stage $0C and checkpoint nine. Both first post task $00:9371 through $00:81AC using B:A=$9371, X=$50. D is restored to the door slot or zero. $01:E31D sets $1F6A, clears 128 bytes descending at $6B00 using X16, then narrows X. The intervening A8/X8 copy uses a long ROM source, DBR=$06 for the device and no direct-page operands. The following stores clear $1F6D and $1F6E and increment the byte $1F6C. Return flags N and Z follow that increment.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cx4 window in DBR $06 | $6A00 | 32 | Destination immediately after the descending $6B00..6B7F clear. | `01:E335` |
| X8 | index | 1 | Descending byte offset. Exit value $FF derives from DEX at zero. | `01:E32F`, `01:E338`, `01:E339` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:E332` | `E0 9F 2F` | encoded | `2F:9FE0` | `01:E331` | Base of the descending source span. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `2F:9FE0` | `179FE0` | `01:E331` | 32 | 1 | 1 | 32 | The loop reads each byte from offset 31 down to zero. The receipt records the source range only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E32F

Initialize 32 device bytes in reverse order after the wide-index clear.

```asm
; Source    M   X   Instruction       Interpretation
01:E32F   8   8   LDX #$1F          ; Set X8 to 31. The prior clear ended with X=$FFFF before SEP.
01:E331   8   8   LDA $2F9FE0,X     ; Read one long-indexed source byte. The source bank is independent of DBR.
01:E335   8   8   STA $6A00,X       ; Write the same byte offset in the DBR-mapped device window.
01:E338   8   8   DEX               ; DEX changes N and Z based on the narrow index.
01:E339   8   8   BPL $01:E331      ; Index zero is included. The next decrement produces $FF, sets N and exits to $E33B.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f59a-07.md`
- `docs/parity/native-code/x2/x2-shared-008641.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/levels/native-boss-doors.md`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp.Bosses.X2/Controllers/WheelGatorControl.cs`
- `tools/parity/test_x2_bank01_handoffs.py`

## Open questions

- Both callers write $0101 and $9371 at $0080 and $0082 before the first device write. Compare 128 descending zeros and 32 descending source reads with no extra writes, X=$FF on return. The regression tests negative and nonnegative door parameters, wrong stage and ID, two neighboring checkpoint indices and old counters 0,126,127,255.
- Run the real $00:CE41 loader, seed idle status at $7F5E and enter the display continuation at $00:D2AF with D=0, A8/X16. The nonzero $1F6A stages 544 synthetic device bytes at $7F:C040 even if $1F6C wrapped to zero. Otherwise $1F6C is consumed, six zero parameter bytes are sent to $7F80..85, $7E:2680 receives command $0C with X=1 and Y=0, and $00:8707 advances the queue cursor by eight. The test deliberately omits an intervening task update to isolate the producer and consumer contract.
- BossDoor exposes the opening and closing events. WheelGatorControl.Enter represents room readiness, rematch status and loading. Those boundaries do not independently establish this task slot or the byte ordering of the device setup. The CPU regression verifies transaction order only. Hardware processing, scheduling between the two entries, visible output and any cross-title counterpart remain unmeasured.
