# Contact rectangles from additional +$20 stores

A new set of 44 regression methods ties 62 pointer stores to 59
four-byte contact records. The routes are disjoint from the tests
used by the [first X1 study](../native-x1-contact-boxes/README.md)
and [first X2/X3 study](../native-x23-contact-boxes/README.md).
Each game page lists bus and ROM addresses, source instructions
and the reader's signed offsets and unsigned half-extents.

| Game | Tests | Stores | Records | Physical bytes | X reads | Y reads | Records with no Y read |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 14 | 26 | 26 | 104 | 24,580 | 2,753 | 5 |
| [X2](x2.md) | 17 | 26 | 23 | 92 | 16,265 | 2,682 | 4 |
| [X3](x3.md) | 13 | 10 | 10 | 40 | 1,074 | 89 | 3 |

## Integrated producer controls

Replaying the same 44 methods with the integrated sources adds 156
horizontal reads for Slimer. The three ground jump variants in
`da339c7af` each run for 13 visits. The three bolt slots and the
body each add 39 reads, with no additional vertical reads. The
previous-display checks for Pararoid in `bccc56e12` add 12 horizontal
reads at `06:C33E` and nine at `06:C41B`. Three of the latter reach
the vertical read. X3 has new source signatures and unchanged counts.
No record, extent, store, exclusion or edge result changed.

## Reproducing the attribution

Use the [selected cases](../../../tools/parity/native_contact_followup_cases.json)
with the [observer](../../../tools/parity/native_contact_followup.py)
and its [regression tests](../../../tools/parity/test_native_contact_followup.py).
Only a 16-bit immediate load followed by the matching direct
store can earn a pointer. The reader then has to use it. A miss
on X can suppress a later read on Y. A store alone, a manually
assigned pointer or a different last writer earns no receipt.

X1 includes the second $30-byte door record at $1658. A blanket
$40-byte stride would incorrectly exclude its `81:E6EE` store.
The fixed column at $1988 in the Launch course supplied four
unresolved rows. They remain controls. The [X1](x1.json),
[X2](x2.json) and [X3](x3.json) reports preserve 77, 83 and 48
control groups, respectively. Each witness groups repeated hits
by test, slot, register, descriptor, origin and last writer.

## Using the controls in the engine

At each documented address, try both sides of each axis and the
four corners against standing X. For each of four combinations of
orientation bits, a one-pixel overlap and exact equality admit
contact. One pixel farther rejects it. All 5,664 controlled CPU
comparisons check the geometry. The controls do not test actor
eligibility, hit response, weapon priority or a compiled engine.
The 236 physical bytes are disjoint from the two earlier contact
studies. Other coverage sources may overlap them.

Set the corresponding `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2`
or `XSHARP_TEST_ROM_X3` private path. Run from `tools/parity`.
The default command checks source hashes, reader instructions,
receipts, stored evidence and all edge controls. Replay also
executes the selected producer tests. Use `--game X1`, `--game X2`
or `--game X3` to isolate a cartridge.

```sh
python -B native_contact_followup.py
python -B -m unittest test_native_contact_followup
python -B native_contact_followup.py --replay
python -B native_contact_followup.py --write
```
