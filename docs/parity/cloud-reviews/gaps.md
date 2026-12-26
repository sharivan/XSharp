# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 97,315 | 51 | 70,508 | 0 | 763 | 26,807 |
| X2 | 112,967 | 80 | 65,537 | 0 | 789 | 47,430 |
| X3 | 185,462 | 118 | 122,987 | 0 | 1,057 | 62,475 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `86:D802` | `035802` | 1,311 |  |
| `86:88E8` | `0308E8` | 1,076 |  |
| `85:FB00` | `02FB00` | 768 |  |
| `83:D0DA` | `01D0DA` | 699 |  |
| `83:E94B` | `01E94B` | 693 |  |
| `80:CF3E` | `004F3E` | 691 |  |
| `86:9C27` | `031C27` | 635 |  |
| `88:E0F3` | `0460F3` | 465 |  |
| `80:F0A6` | `0070A6` | 457 | `80:F0A6`, `80:F1A2` |
| `86:DDD9` | `035DD9` | 452 |  |
| `86:D4EC` | `0354EC` | 444 |  |
| `85:8112` | `028112` | 432 |  |
| `86:E1F5` | `0361F5` | 423 |  |
| `86:C141` | `034141` | 404 |  |
| `86:9EC4` | `031EC4` | 379 |  |
| `99:9710` | `0C9710` | 360 |  |
| `85:E480` | `02E480` | 352 |  |
| `86:CF71` | `034F71` | 333 |  |
| `86:D6B9` | `0356B9` | 315 |  |
| `86:C3A7` | `0343A7` | 302 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 29 | 68,842 | 17,587 |
| `00` | 22 | 1,666 | 141 |

## X2

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `A8:B000` | `143000` | 1,480 |  |
| `85:EC18` | `02EC18` | 1,148 |  |
| `82:8A00` | `010A00` | 972 |  |
| `85:C8A0` | `02C8A0` | 896 |  |
| `82:8600` | `010600` | 822 |  |
| `82:9400` | `011400` | 794 |  |
| `86:E34D` | `03634D` | 772 |  |
| `85:F78A` | `02F78A` | 752 |  |
| `86:D01F` | `03501F` | 636 |  |
| `86:EE58` | `036E58` | 587 |  |
| `85:8349` | `028349` | 568 |  |
| `85:810D` | `02810D` | 558 |  |
| `82:9000` | `011000` | 512 |  |
| `86:99A0` | `0319A0` | 508 |  |
| `86:D300` | `035300` | 497 |  |
| `85:FD4E` | `02FD4E` | 490 |  |
| `82:8000` | `010000` | 474 |  |
| `84:8994` | `020994` | 430 |  |
| `83:883D` | `01883D` | 420 |  |
| `87:DC95` | `03DC95` | 417 |  |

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
| `85:8096` | `028096` | 977 |  |
| `82:8A00` | `010A00` | 972 |  |
| `86:EF9A` | `036F9A` | 942 |  |
| `8C:CBEA` | `064BEA` | 914 |  |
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
| `85:84A3` | `0284A3` | 711 |  |
| `86:BE51` | `033E51` | 710 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,685 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
