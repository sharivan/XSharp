# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 177,341 | 75 | 72,015 | 0 | 912 | 105,326 |
| X2 | 158,349 | 85 | 65,788 | 0 | 928 | 92,561 |
| X3 | 245,722 | 143 | 129,286 | 0 | 1,187 | 116,436 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `AC:84C0` | `1604C0` | 17,120 |  |
| `8C:E000` | `066000` | 7,228 |  |
| `84:DE49` | `025E49` | 4,849 |  |
| `AB:E1E4` | `15E1E4` | 3,836 |  |
| `84:D04A` | `02504A` | 3,502 |  |
| `AC:EC18` | `166C18` | 3,263 |  |
| `AB:AAE1` | `15AAE1` | 3,039 |  |
| `AB:D6E0` | `15D6E0` | 2,767 |  |
| `AB:C2E0` | `15C2E0` | 2,047 |  |
| `84:B96B` | `02396B` | 1,805 |  |
| `84:C1B0` | `0241B0` | 1,780 |  |
| `84:893D` | `02093D` | 1,453 |  |
| `95:B230` | `0AB230` | 1,344 |  |
| `86:D801` | `035801` | 1,312 |  |
| `AC:8000` | `160000` | 1,184 |  |
| `86:88D6` | `0308D6` | 1,094 |  |
| `AB:B8E0` | `15B8E0` | 1,024 |  |
| `99:E3E0` | `0CE3E0` | 944 |  |
| `AB:CB00` | `15CB00` | 927 |  |
| `84:C8CC` | `0248CC` | 852 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 37 | 69,309 | 17,587 |
| `00` | 37 | 2,674 | 292 |
| `14` | 1 | 32 | 32 |

## X2

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `A7:E75B` | `13E75B` | 6,309 |  |
| `AB:ADA2` | `15ADA2` | 4,350 |  |
| `A8:E012` | `146012` | 3,965 |  |
| `88:85DF` | `0405DF` | 3,657 |  |
| `AB:9F80` | `159F80` | 3,584 |  |
| `85:EB58` | `02EB58` | 2,410 |  |
| `84:E5B4` | `0265B4` | 2,379 |  |
| `A7:DE9C` | `13DE9C` | 2,113 |  |
| `A8:B000` | `143000` | 1,480 |  |
| `85:F6AC` | `02F6AC` | 1,218 |  |
| `93:F800` | `09F800` | 987 |  |
| `82:8A00` | `010A00` | 972 |  |
| `AF:FA40` | `17FA40` | 949 |  |
| `85:C8A0` | `02C8A0` | 896 |  |
| `8C:E000` | `066000` | 836 |  |
| `82:8600` | `010600` | 822 |  |
| `84:DF6A` | `025F6A` | 806 |  |
| `82:9400` | `011400` | 794 |  |
| `86:E34D` | `03634D` | 772 |  |
| `A7:D85A` | `13D85A` | 698 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 56 | 63,015 | 12,288 |
| `00` | 29 | 2,773 | 342 |

## X3

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `B9:DA03` | `1CDA03` | 9,725 |  |
| `88:E006` | `046006` | 6,972 |  |
| `82:C73F` | `01473F` | 3,659 |  |
| `B9:C24C` | `1CC24C` | 2,472 |  |
| `86:BCF7` | `033CF7` | 2,305 |  |
| `85:E7E9` | `02E7E9` | 2,292 |  |
| `BE:F580` | `1F7580` | 2,143 |  |
| `AB:F800` | `15F800` | 2,048 |  |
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

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,303 | 23,952 |
| `00` | 67 | 10,983 | 2,561 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
