# Open direct transfers

This queue is regenerated from live annotated callers. Start with the linked caller and confirm its program bank, direct page, data bank, status and execution gates. The widths shown belong to that call instruction. A new note can expose additional destinations. See the [original queue](README.md), [completed follow-ups](follow-ups.md) and [byte partition](banks.md).

A documented byte already has a verified range in the documentation. Local only means the evidence is in a test or catalog. Neither implies an instruction starts there. Before extending a note, use `python -B tools/parity/native_lookup.py X2 --bus 7E:2683` with the wanted game and address. Check prior actor studies and symbol catalogs. Treat an unmapped target as a bank or runtime question before decoding.

The [JSON inventory](frontier.json) includes all direct callers and a separate list of possible missing successors at relative branches and block ends. They can overlap the direct queue. A return site can be inline data, a jump may never run and a restored P can change widths. These candidates need independent evidence. Indirect dispatch, unmatched data references and paths with no reviewed predecessor remain outside this inventory.

| Game | Direct targets | Distinct callers | Already documented | Local only | Unknown | Unmapped or outside | Possible successors |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 2 | 2 | 0 | 0 | 2 | 0 | 86 |
| X2 | 8 | 8 | 0 | 0 | 8 | 0 | 202 |
| X3 | 38 | 38 | 1 | 8 | 29 | 0 | 184 |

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
| `2A:D8EB` | `1558EB` | unaccounted | 1 | [JSR 2A:D68F](../native-code/x2/x2-shared-2ac082.md) | 8/8 |
| `2A:D9DF` | `1559DF` | unaccounted | 1 | [JSL 29:CF38](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DCB8` | `155CB8` | unaccounted | 1 | [JSR 2A:D1D9](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DCC7` | `155CC7` | unaccounted | 1 | [JSR 2A:D0D9](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:DD14` | `155D14` | unaccounted | 1 | [JSR 2A:DC94](../native-code/x2/x2-actor-fishern.md) | 8/8 |
| `2A:E5E4` | `1565E4` | unaccounted | 1 | [JSL 2A:E28B](../native-code/x2/x2-pool-fa37-30.md) | 16/8 |
| `2A:F4F3` | `1574F3` | unaccounted | 1 | [JSR 2A:F35A](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |
| `2A:F514` | `157514` | unaccounted | 1 | [JSR 2A:F33A](../native-code/x2/x2-additional-checkpoints-00.md) | 8/8 |

## X3

The [call index](../native-code/x3-calls.md) links the remaining sites. Rows are sorted by number of distinct instruction offsets and then by runtime address.

| Target | File | Evidence | Sites | Example caller | M/X |
| --- | --- | --- | ---: | --- | --- |
| `05:AA37` | `02AA37` | local only | 1 | [JSR 05:A6B6](../native-code/x3/x3-actor-61.md) | 8/8 |
| `05:AA52` | `02AA52` | local only | 1 | [JSR 05:A7DB](../native-code/x3/x3-actor-61.md) | 8/8 |
| `05:AAD1` | `02AAD1` | local only | 1 | [JSR 05:AA06](../native-code/x3/x3-doppler-route.md) | 8/8 |
| `05:B050` | `02B050` | local only | 1 | [JSR 05:AF56](../native-code/x3/x3-actor-63.md) | 8/8 |
| `05:B075` | `02B075` | local only | 1 | [JSR 05:AE51](../native-code/x3/x3-actor-63.md) | 8/8 |
| `05:C2A5` | `02C2A5` | unaccounted | 1 | [JSR 05:C129](../native-code/x3/x3-actor-trapper.md) | 8/8 |
| `07:829B` | `03829B` | unaccounted | 1 | [JSR 07:80D2](../native-code/x3/x3-shared-0088a2.md) | 8/8 |
| `07:82DA` | `0382DA` | unaccounted | 1 | [JSR 07:80CF](../native-code/x3/x3-shared-0088a2.md) | 8/8 |
| `07:8321` | `038321` | unaccounted | 1 | [JSL 00:8997](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `07:8363` | `038363` | unaccounted | 1 | [JSL 00:899B](../native-code/x3/x3-shared-0084ca.md) | 8/8 |
| `07:8367` | `038367` | unaccounted | 1 | [JSR 07:80CC](../native-code/x3/x3-shared-0088a2.md) | 8/8 |
| `07:839E` | `03839E` | unaccounted | 1 | [JSR 07:80E4](../native-code/x3/x3-shared-0088a2.md) | 8/8 |
| `07:A22D` | `03A22D` | unaccounted | 1 | [JSR 07:A293](../native-code/x3/x3-actor-0a.md) | 8/8 |
| `07:A254` | `03A254` | unaccounted | 1 | [JSR 07:A1A6](../native-code/x3/x3-actor-0a.md) | 8/16 |
| `07:A275` | `03A275` | unaccounted | 1 | [JSR 07:A290](../native-code/x3/x3-actor-0a.md) | 8/8 |
| `07:AFBA` | `03AFBA` | unaccounted | 1 | [JSR 07:AD78](../native-code/x3/x3-actor-wall-cancer.md) | 8/8 |
| `07:AFE1` | `03AFE1` | unaccounted | 1 | [JSR 07:AD75](../native-code/x3/x3-actor-wall-cancer.md) | 8/8 |
| `07:B2EE` | `03B2EE` | unaccounted | 1 | [JSR 07:B0DC](../native-code/x3/x3-actor-carry-arm.md) | 8/8 |
| `07:BAAA` | `03BAAA` | unaccounted | 1 | [JSR 07:BA95](../native-code/x3/x3-event-0c.md) | 8/8 |
| `07:BAF7` | `03BAF7` | unaccounted | 1 | [JSR 07:BAA2](../native-code/x3/x3-event-0c.md) | 8/16 |
| `07:D312` | `03D312` | unaccounted | 1 | [JSR 07:D2AD](../native-code/x3/x3-actor-wild-tank.md) | 8/8 |
| `07:D3E8` | `03D3E8` | unaccounted | 1 | [JSR 07:D168](../native-code/x3/x3-actor-wild-tank.md) | 8/8 |
| `07:FD20` | `03FD20` | unaccounted | 1 | [JSL 04:97C6](../native-code/x3/x3-pool-f527-13.md) | 8/16 |
| `07:FDD6` | `03FDD6` | unaccounted | 1 | [JSL 00:AD4D](../native-code/x3/x3-shared-0095dc.md) | 8/8 |
| `08:972A` | `04172A` | unaccounted | 1 | [JSL 13:DAA6](../native-code/x3/x3-actor-48.md) | 8/8 |
| `08:A55F` | `04255F` | unaccounted | 1 | [JSR 08:A3EA](../native-code/x3/x3-blast-hornet.md) | 8/8 |
| `08:BDF5` | `043DF5` | unaccounted | 1 | [JSR 08:BDA8](../native-code/x3/x3-actor-snow-rider.md) | 8/8 |
| `08:C69C` | `04469C` | unaccounted | 1 | [JSR 08:C4CC](../native-code/x3/x3-actor-drill-waying.md) | 8/8 |
| `13:C591` | `09C591` | documented byte | 1 | [JMP 13:C20C](../native-code/x3/x3-service-04d4c9.md) | 8/8 |
| `13:D17E` | `09D17E` | local only | 1 | [JSR 13:CA98](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `13:D1ED` | `09D1ED` | local only | 1 | [JSR 13:C643](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `13:D299` | `09D299` | local only | 1 | [JSR 13:C7DD](../native-code/x3/x3-actor-5a.md) | 8/8 |
| `3C:A73B` | `1E273B` | unaccounted | 1 | [JSR 3C:A0CD](../native-code/x3/x3-pool-f527-20.md) | 8/8 |
| `3C:A8AA` | `1E28AA` | unaccounted | 1 | [JSR 3C:A51E](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3C:A9CA` | `1E29CA` | unaccounted | 1 | [JSR 3C:A616](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3C:A9DB` | `1E29DB` | unaccounted | 1 | [JSR 3C:A213](../native-code/x3/x3-actor-hell-crusher.md) | 8/8 |
| `3F:E2FC` | `1FE2FC` | unaccounted | 1 | [JSR 3F:E252](../native-code/x3/x3-boss-victory.md) | 8/8 |
| `3F:E34A` | `1FE34A` | unaccounted | 1 | [JMP 3F:E255](../native-code/x3/x3-boss-victory.md) | 8/8 |

Run `python -B tools/parity/native_review_queue.py --write` to update this list after regenerating the native code and staging any new evidence files.
