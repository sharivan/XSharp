# Open direct transfers

This queue is regenerated from live annotated callers. Start with the linked caller and confirm its program bank, direct page, data bank, status and execution gates. The widths shown belong to that call instruction. A new note can expose additional destinations. See the [original queue](README.md), [completed follow-ups](follow-ups.md) and [byte partition](banks.md).

A documented byte already has a verified range in the documentation. Local only means the evidence is in a test or catalog. Neither implies an instruction starts there. Before extending a note, use `python -B tools/parity/native_lookup.py X2 --bus 7E:2683` with the wanted game and address. Check prior actor studies and symbol catalogs. Treat an unmapped target as a bank or runtime question before decoding.

The [JSON inventory](frontier.json) includes all direct callers and a separate list of possible missing successors at relative branches and block ends. They can overlap the direct queue. A return site can be inline data, a jump may never run and a restored P can change widths. These candidates need independent evidence. Indirect dispatch, unmatched data references and paths with no reviewed predecessor remain outside this inventory.

| Game | Direct targets | Distinct callers | Already documented | Local only | Unknown | Unmapped or outside | Possible successors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 2 | 2 | 0 | 0 | 2 | 0 | 6 |
| X2 | 3 | 3 | 0 | 0 | 3 | 0 | 138 |
| X3 | 0 | 0 | 0 | 0 | 0 | 0 | 135 |

## X1

The [call index](../native-code/x1-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `80:F0A6` | `0070A6` | unaccounted | 1 | [JSR 80:F025](../native-code/x1/x1-shared-80ef64.md) | 8/8 |
| `80:F1A2` | `0071A2` | unaccounted | 1 | [JSR 80:EF8E](../native-code/x1/x1-shared-80ef64.md) | 8/8 |

## X2

The [call index](../native-code/x2-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `00:F30B` | `00730B` | unaccounted | 1 | [JSR 00:EDD8](../native-code/x2/x2-shared-00edd8.md) | 8/8 |
| `08:DD43` | `045D43` | unaccounted | 1 | [JSL 01:CBBB](../native-code/x2/x2-shared-01cb41.md) | 8/8 |
| `2A:DC1E` | `155C1E` | unaccounted | 1 | [JSR 2A:D792](../native-code/x2/x2-shared-2ad674.md) | 8/8 |

## X3

The [call index](../native-code/x3-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |

Run `python -B tools/parity/native_review_queue.py --write` to update this list after regenerating the native code and staging any new evidence files.
