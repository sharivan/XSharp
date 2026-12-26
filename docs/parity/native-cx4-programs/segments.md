# From CPU command 08 to the CX4 segment reader

[Program map](README.md) · [Page 08](program.md#page-08) · [Page 0A](program.md#page-0a) · [Trace counts](commands.json) · [Queue input formats](../native-cx4-inputs/README.md)

## What the host submits

The test executes the original producers with the [directory study's entry states](../../../tools/parity/native_cx4_inputs.py). It runs the service installer and the queue, including the relocated wrappers. Busy is clear and `$C3=81` hex. For each producer a fresh device starts with an internal buffer filled with a sentinel. The second command, where present, receives the results of the first.

| Game | Installer | Queue | Service | Source bank |
| --- | --- | --- | --- | --- |
| X2 | `00:CE41` | `08:E48E` | `7E:2680` | `28` |
| X3 | `00:D8BF` | `04:DA7E` | `7E:26A0` | `08` |

| Host bytes | Meaning at the start of this command |
| --- | --- |
| `7F80–82` | R0 points to the first record. The word store also writes zero to `7F83`. |
| `7F86–88` | R2 holds the three angle controls, low byte first. |
| `7F8F–91` | R5 is the projection multiplier. |
| `7FA4–A6` | R12 shifts the depth origin. |
| `6295–96` | Record count and one adjacent byte. Only the low byte is consumed. |
| `7F4D–4E, 7F48, 7F4F` | Page 08, cache 1, PC 01 for the first command and 00 for an append. |

The final page 02 preload selects cache 0 without a start write. These trials finish with the host queue empty and `$1F67=1`. CPU writes and CX4 execution are joined at command boundaries. Neither CPU polling time nor PPU delivery is measured.

## Record and count checks

At `08:01` the clear loop writes each byte from `$300` through `$BFF` once. Entry `08:00` skips the clear. Both paths join at `08:15`. Internal RAM at `$280–289` holds endpoint bytes at offsets 0, 3, 6 and 9. `$28C–294` temporarily saves R6–R8. The record counter at `$295` is decremented after every segment and the low byte is tested for zero. The host never supplies an empty list in these trials.

Each five-byte record supplies two big-endian near addresses and an attribute byte. A first pointer of `FFFF` reuses the last projected endpoint. Otherwise the bank at `08:3B` completes the first address. The second bank comes from `0A:C4`. The helper at `0A:CD` advances through three big-endian components shifted left eight bits and restores the caller's MAR. The fifth byte contributes bits 0 and 1 to bits 7 and 15 of R1.

| Game | Command rows | Records | Reused | Point fetches | External bytes read |
| --- | ---: | ---: | ---: | ---: | ---: |
| X2 | 5 | 435 | 114 | 756 | 6,711 |
| X3 | 11 | 806 | 538 | 1074 | 10,474 |

The probe checks every address in order, all component and cursor returns, both bytes of each internal row update and the final halt. Each trial repeats with all bits at `$296` inverted. Branches, registers, address traces and the remaining internal RAM agree. The command reads and writes that neighbor zero times. This resolves the adjacent-byte question for the tested lists only.

## Fixed-point controls

The [independent calculation](../../../tools/parity/native_cx4_geometry.py) uses signed 24-bit coordinates. Each angle byte selects a phase in units of 1/128 turn. `0A:8C` folds the phase into the data ROM and handles a quarter turn explicitly. The factor pair has a maximum positive magnitude of 65535. The three rotations operate on Y/Z, X/Z and X/Y in order. Each signed product is shifted right 16 before combining terms. The final coordinates take the signed high half of the products with R5 plus 48. The stored endpoint keeps the low byte.

The walk at `0A:00` takes the larger absolute difference plus one samples. For a tie it chooses Y. The dominant step has magnitude 256. The minor step uses the smaller absolute difference times the reciprocal table word for the larger difference shifted right 15. For zero minor difference it skips the lookup. The internal row address is `$300 + 192 × (y >> 3) + 16 × (x >> 3) + 2 × (y & 7)`. The word gains `R1 >> (x & 7)` by bitwise OR.

In the isolated host setup R2 and R5 start at zero. All projected endpoints coincide. The two synthetic controls replace those registers to exercise other paths. No in-game distribution or measured frame is implied.

| Game | Trial | R2 / R5 hex | Executed words | Distinct PCs | Branches both ways | Row updates |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| X2 | host | host | 241,277 | 466 | 3/15 | 435 |
| X2 | oblique | `13762D / 001400` | 267,436 | 500 | 14/15 | 1,046 |
| X2 | axes | `602040 / 002000` | 279,923 | 505 | 15/15 | 1,357 |
| X3 | host | host | 419,857 | 466 | 3/15 | 806 |
| X3 | oblique | `13762D / 001400` | 480,736 | 500 | 14/15 | 2,224 |
| X3 | axes | `602040 / 002000` | 502,750 | 505 | 15/15 | 2,808 |

The axis control visits all words in pages 08 and 0A. Counts are per primary execution. The neighbor control is excluded from the totals. A branch pair in the JSON counts fall-through and taken outcomes in that order. The ROM read digest hashes the sequence of 24-bit little-endian addresses. The receipts omit point arrays, firmware values and the internal output buffer.

The [XSharp heading and polar velocity utility](../../../XSharpShared/Engine/Parity/X2Cx4Geometry.cs) has a different contract. These tests do not compare that utility with command 08. A live match for the projected frame and the consumer of the transfer remain open.

## Reproduction

With the supported X2 and X3 images configured, run `python -B tools/parity/native_cx4_segments.py` to recheck the host and recorded receipts. To repeat the instruction probes supply `--execute --cx4 PATH` or set `XSHARP_TEST_CX4` and pass `--execute`. The private file must contain 1024 little-endian 24-bit words with SHA-1 `a002f4efba42775a31185d443f3ed1790b0e949a`. Add `--write` to that execution to regenerate both reports.
