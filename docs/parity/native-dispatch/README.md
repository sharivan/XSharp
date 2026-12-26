# Object dispatch tables

Each jump reads the selector at direct page offset `+$0A`, doubles it and indexes a word in the program bank. Each first word also identifies the end of the table. The code at the selected address either returns immediately or calls a 24-bit target and returns. Distinct words may point to the same bridge. Distinct bridges may call the same target. The per-game totals count each physical target once.

Follow a target link to its annotated assembly, fields and pointer references. Links mean that the target is a verified instruction start. They establish neither coverage of every branch nor frame parity. A bare address needs a review. A return-only slot has no long-call target.

| Game | Tables | Dispatch sites | Words | Immediate returns | Targets | Linked |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.md) | 6 | 8 | 317 | 7 | 301 | 301 |
| [X2](x2.md) | 7 | 9 | 342 | 19 | 301 | 301 |
| [X3](x3.md) | 7 | 9 | 342 | 16 | 281 | 281 |

The family 3 addresses agree with the extractor profiles in `EnemyExtractor/RomImage.cs`. The [family 2 review](../native-events/README.md) also checks the bridge and long operand inside each detailed handler note. A zero placement count is compatible with runtime creation.

Configure the [image paths](../native-code/README.md). Run `python -B tools/parity/native_dispatch.py --write` to update these pages and the [range hashes](ranges.json). Omit `--write` to verify them.
