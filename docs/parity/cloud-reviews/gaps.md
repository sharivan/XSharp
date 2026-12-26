# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 90,346 | 50 | 70,473 | 0 | 765 | 19,873 |
| X2 | 102,806 | 80 | 65,537 | 0 | 740 | 37,269 |
| X3 | 175,683 | 118 | 122,987 | 0 | 1,067 | 52,696 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `86:D892` | `035892` | 1,167 |  |
| `83:D0DA` | `01D0DA` | 699 |  |
| `83:E94B` | `01E94B` | 693 |  |
| `80:CF3E` | `004F3E` | 691 |  |
| `80:F0A6` | `0070A6` | 457 | `80:F0A6`, `80:F1A2` |
| `86:C141` | `034141` | 404 |  |
| `86:DE2B` | `035E2B` | 370 |  |
| `99:9710` | `0C9710` | 360 |  |
| `86:CF71` | `034F71` | 333 |  |
| `86:D6B9` | `0356B9` | 315 |  |
| `86:E1F5` | `0361F5` | 303 |  |
| `86:C3A7` | `0343A7` | 302 |  |
| `86:D537` | `035537` | 293 |  |
| `80:8EEF` | `000EEF` | 249 |  |
| `86:C71F` | `03471F` | 236 |  |
| `86:CD7A` | `034D7A` | 231 |  |
| `88:A43D` | `04243D` | 223 |  |
| `86:BBBF` | `033BBF` | 216 |  |
| `86:F08B` | `03708B` | 210 |  |
| `86:CA3F` | `034A3F` | 209 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 29 | 68,842 | 17,587 |
| `00` | 21 | 1,631 | 141 |

## X2

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `A8:B000` | `143000` | 1,480 |  |
| `82:8A00` | `010A00` | 972 |  |
| `82:8600` | `010600` | 822 |  |
| `82:9400` | `011400` | 794 |  |
| `86:E34D` | `03634D` | 772 |  |
| `85:EC18` | `02EC18` | 704 |  |
| `85:F7E2` | `02F7E2` | 640 |  |
| `82:9000` | `011000` | 512 |  |
| `86:99A0` | `0319A0` | 508 |  |
| `82:8000` | `010000` | 474 |  |
| `84:8994` | `020994` | 430 |  |
| `87:DC95` | `03DC95` | 417 |  |
| `82:9A00` | `011A00` | 414 |  |
| `86:A153` | `032153` | 397 |  |
| `85:FDB8` | `02FDB8` | 384 |  |
| `82:8E00` | `010E00` | 382 |  |
| `82:8200` | `010200` | 366 |  |
| `81:C489` | `00C489` | 361 |  |
| `86:D390` | `035390` | 353 |  |
| `86:C9E6` | `0349E6` | 336 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 54 | 62,896 | 12,288 |
| `00` | 26 | 2,641 | 342 |

## X3

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `BB:B98A` | `1DB98A` | 1,462 |  |
| `B0:A620` | `182620` | 1,056 |  |
| `82:8A00` | `010A00` | 972 |  |
| `86:EF9A` | `036F9A` | 942 |  |
| `86:D567` | `035567` | 899 |  |
| `B1:C980` | `18C980` | 896 |  |
| `B9:9829` | `1C9829` | 896 |  |
| `AE:CC80` | `174C80` | 864 |  |
| `86:C129` | `034129` | 840 |  |
| `81:ED81` | `00ED81` | 836 |  |
| `82:8600` | `010600` | 822 |  |
| `82:9000` | `011000` | 822 |  |
| `8C:A820` | `062820` | 800 |  |
| `BF:F19E` | `1FF19E` | 795 |  |
| `82:9400` | `011400` | 794 |  |
| `86:C998` | `034998` | 766 |  |
| `86:BE51` | `033E51` | 710 |  |
| `86:9CC4` | `031CC4` | 673 |  |
| `86:EADF` | `036ADF` | 660 |  |
| `AE:FBE0` | `177BE0` | 576 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,685 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
