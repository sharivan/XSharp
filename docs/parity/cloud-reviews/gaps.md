# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 111,038 | 51 | 70,508 | 0 | 791 | 40,530 |
| X2 | 124,460 | 81 | 65,572 | 0 | 853 | 58,888 |
| X3 | 199,188 | 118 | 122,989 | 0 | 1,136 | 76,199 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `84:B96B` | `02396B` | 1,805 |  |
| `84:C1B0` | `0241B0` | 1,750 |  |
| `84:893D` | `02093D` | 1,453 |  |
| `95:B230` | `0AB230` | 1,344 |  |
| `86:D801` | `035801` | 1,312 |  |
| `86:88E8` | `0308E8` | 1,076 |  |
| `99:E3E0` | `0CE3E0` | 944 |  |
| `85:FB00` | `02FB00` | 768 |  |
| `86:A260` | `032260` | 754 |  |
| `83:E939` | `01E939` | 711 | `83:E939` |
| `83:D0DA` | `01D0DA` | 699 |  |
| `80:CF3E` | `004F3E` | 691 |  |
| `85:E940` | `02E940` | 640 |  |
| `86:9C27` | `031C27` | 635 |  |
| `84:A76D` | `02276D` | 608 | `84:A76D` |
| `85:F300` | `02F300` | 544 |  |
| `85:DFE0` | `02DFE0` | 512 |  |
| `85:E3E0` | `02E3E0` | 512 |  |
| `88:E0F3` | `0460F3` | 465 |  |
| `80:F0A6` | `0070A6` | 457 | `80:F0A6`, `80:F1A2` |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 29 | 68,842 | 17,587 |
| `00` | 22 | 1,666 | 141 |

## X2

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `85:EB58` | `02EB58` | 2,410 |  |
| `84:E5B4` | `0265B4` | 2,379 |  |
| `A8:B000` | `143000` | 1,480 |  |
| `85:F6AC` | `02F6AC` | 1,218 |  |
| `82:8A00` | `010A00` | 972 |  |
| `85:C8A0` | `02C8A0` | 896 |  |
| `82:8600` | `010600` | 822 |  |
| `84:DF6A` | `025F6A` | 806 |  |
| `82:9400` | `011400` | 794 |  |
| `86:E34D` | `03634D` | 772 |  |
| `84:E2C6` | `0262C6` | 665 |  |
| `86:9E9C` | `031E9C` | 643 |  |
| `86:D01F` | `03501F` | 636 |  |
| `85:FCCE` | `02FCCE` | 618 |  |
| `86:EE58` | `036E58` | 587 |  |
| `85:DBE0` | `02DBE0` | 576 |  |
| `85:8349` | `028349` | 568 |  |
| `85:E520` | `02E520` | 562 |  |
| `85:810D` | `02810D` | 558 |  |
| `82:9000` | `011000` | 512 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 54 | 62,897 | 12,288 |
| `00` | 27 | 2,675 | 342 |

## X3

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `85:E7E9` | `02E7E9` | 2,292 |  |
| `BB:B98A` | `1DB98A` | 1,462 |  |
| `86:A190` | `032190` | 1,351 |  |
| `8C:CA6A` | `064A6A` | 1,298 |  |
| `8C:C03E` | `06403E` | 1,128 |  |
| `B0:A620` | `182620` | 1,056 |  |
| `85:8096` | `028096` | 977 |  |
| `85:F81D` | `02F81D` | 977 | `05:F81D`, `05:F835` |
| `82:8A00` | `010A00` | 972 |  |
| `86:EF9A` | `036F9A` | 942 |  |
| `86:D567` | `035567` | 899 |  |
| `B1:C980` | `18C980` | 896 |  |
| `B9:9829` | `1C9829` | 896 |  |
| `AE:CC80` | `174C80` | 864 |  |
| `86:C129` | `034129` | 840 |  |
| `81:ED81` | `00ED81` | 836 |  |
| `8C:BC00` | `063C00` | 830 |  |
| `82:8600` | `010600` | 822 |  |
| `82:9000` | `011000` | 822 |  |
| `8C:A820` | `062820` | 800 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,687 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
