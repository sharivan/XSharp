# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 133,350 | 58 | 70,941 | 0 | 862 | 62,409 |
| X2 | 147,844 | 84 | 65,754 | 0 | 917 | 82,090 |
| X3 | 228,786 | 118 | 122,989 | 0 | 1,137 | 105,797 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `8C:E000` | `066000` | 7,228 |  |
| `84:DE49` | `025E49` | 4,849 |  |
| `84:D04A` | `02504A` | 3,502 |  |
| `84:B96B` | `02396B` | 1,805 |  |
| `84:C1B0` | `0241B0` | 1,780 |  |
| `84:893D` | `02093D` | 1,453 |  |
| `95:B230` | `0AB230` | 1,344 |  |
| `86:D801` | `035801` | 1,312 |  |
| `86:88D6` | `0308D6` | 1,094 |  |
| `99:E3E0` | `0CE3E0` | 944 |  |
| `84:C8CC` | `0248CC` | 852 |  |
| `85:FB00` | `02FB00` | 768 |  |
| `86:A260` | `032260` | 754 |  |
| `80:9633` | `001633` | 744 | `80:9633` |
| `83:E939` | `01E939` | 711 | `83:E939` |
| `83:D0DA` | `01D0DA` | 699 |  |
| `80:CF3E` | `004F3E` | 691 |  |
| `85:E940` | `02E940` | 640 |  |
| `86:9C27` | `031C27` | 635 |  |
| `84:A76D` | `02276D` | 608 | `84:A76D` |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 36 | 69,275 | 17,587 |
| `00` | 22 | 1,666 | 141 |

## X2

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `A7:E75B` | `13E75B` | 6,309 |  |
| `A8:E012` | `146012` | 3,965 |  |
| `88:85DF` | `0405DF` | 3,657 |  |
| `85:EB58` | `02EB58` | 2,410 |  |
| `84:E5B4` | `0265B4` | 2,379 |  |
| `A7:DE9C` | `13DE9C` | 2,113 |  |
| `A8:B000` | `143000` | 1,480 |  |
| `85:F6AC` | `02F6AC` | 1,218 |  |
| `93:F800` | `09F800` | 987 |  |
| `82:8A00` | `010A00` | 972 |  |
| `AF:FA40` | `17FA40` | 906 |  |
| `85:C8A0` | `02C8A0` | 896 |  |
| `8C:E000` | `066000` | 836 |  |
| `82:8600` | `010600` | 822 |  |
| `84:DF6A` | `025F6A` | 806 |  |
| `82:9400` | `011400` | 794 |  |
| `86:E34D` | `03634D` | 772 |  |
| `A7:D85A` | `13D85A` | 698 |  |
| `84:E2C6` | `0262C6` | 665 |  |
| `80:93AB` | `0013AB` | 646 | `00:93AB` |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 56 | 63,015 | 12,288 |
| `00` | 28 | 2,739 | 342 |

## X3

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `B9:DA03` | `1CDA03` | 9,725 |  |
| `88:E006` | `046006` | 6,972 |  |
| `82:C73F` | `01473F` | 3,659 |  |
| `B9:C24C` | `1CC24C` | 2,472 |  |
| `85:E7E9` | `02E7E9` | 2,292 |  |
| `86:BCF7` | `033CF7` | 1,914 |  |
| `86:A190` | `032190` | 1,511 |  |
| `BB:B98A` | `1DB98A` | 1,462 |  |
| `8C:CA6A` | `064A6A` | 1,298 |  |
| `8C:C03E` | `06403E` | 1,128 |  |
| `B0:A620` | `182620` | 1,056 |  |
| `8C:A000` | `062000` | 1,024 |  |
| `85:8096` | `028096` | 977 |  |
| `85:F81D` | `02F81D` | 977 | `05:F81D`, `05:F835` |
| `82:8A00` | `010A00` | 972 |  |
| `86:EF9A` | `036F9A` | 942 |  |
| `86:D567` | `035567` | 899 |  |
| `B1:C980` | `18C980` | 896 |  |
| `B9:9829` | `1C9829` | 896 |  |
| `AE:CC80` | `174C80` | 864 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,687 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
