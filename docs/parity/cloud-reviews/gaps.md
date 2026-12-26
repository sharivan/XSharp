# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 87,424 | 50 | 70,473 | 0 | 807 | 16,951 |
| X2 | 96,368 | 80 | 65,537 | 0 | 728 | 30,831 |
| X3 | 166,698 | 118 | 122,987 | 0 | 1,023 | 43,711 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `80:CF3E` | `004F3E` | 691 |  |
| `80:F0A6` | `0070A6` | 457 | `80:F0A6`, `80:F1A2` |
| `86:C141` | `034141` | 404 |  |
| `86:DE2B` | `035E2B` | 370 |  |
| `99:9710` | `0C9710` | 360 |  |
| `86:E1F5` | `0361F5` | 303 |  |
| `86:D537` | `035537` | 293 |  |
| `80:8EEF` | `000EEF` | 249 |  |
| `86:C71F` | `03471F` | 236 |  |
| `86:CD7A` | `034D7A` | 231 |  |
| `86:D6B9` | `0356B9` | 223 |  |
| `88:A43D` | `04243D` | 223 |  |
| `86:BBBF` | `033BBF` | 216 |  |
| `86:F08B` | `03708B` | 210 |  |
| `86:CA3F` | `034A3F` | 209 |  |
| `85:81F6` | `0281F6` | 204 |  |
| `86:C2DA` | `0342DA` | 200 |  |
| `86:CB74` | `034B74` | 193 |  |
| `86:E115` | `036115` | 192 |  |
| `86:807B` | `03007B` | 184 |  |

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
| `85:EC18` | `02EC18` | 704 |  |
| `85:F7E2` | `02F7E2` | 640 |  |
| `86:99A0` | `0319A0` | 508 |  |
| `84:8994` | `020994` | 430 |  |
| `87:DC95` | `03DC95` | 417 |  |
| `86:A153` | `032153` | 397 |  |
| `85:FDB8` | `02FDB8` | 384 |  |
| `81:C489` | `00C489` | 361 |  |
| `86:D390` | `035390` | 353 |  |
| `86:C9E6` | `0349E6` | 336 |  |
| `86:C069` | `034069` | 334 |  |
| `86:B85D` | `03385D` | 320 |  |
| `86:EBE4` | `036BE4` | 316 |  |
| `86:D164` | `035164` | 311 |  |
| `86:D7E3` | `0357E3` | 300 |  |
| `80:F163` | `007163` | 282 |  |
| `A9:9EE7` | `149EE7` | 269 |  |
| `86:E165` | `036165` | 265 |  |
| `A9:AD11` | `14AD11` | 262 | `29:AD11` |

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
| `86:EF9A` | `036F9A` | 942 |  |
| `B1:C980` | `18C980` | 896 |  |
| `B9:9829` | `1C9829` | 896 |  |
| `AE:CC80` | `174C80` | 864 |  |
| `86:C129` | `034129` | 840 |  |
| `81:ED81` | `00ED81` | 836 |  |
| `8C:A820` | `062820` | 800 |  |
| `BF:F19E` | `1FF19E` | 795 |  |
| `86:C998` | `034998` | 766 |  |
| `86:BE51` | `033E51` | 710 |  |
| `86:9CC4` | `031CC4` | 673 |  |
| `86:EADF` | `036ADF` | 660 |  |
| `AE:FBE0` | `177BE0` | 576 |  |
| `83:AFD5` | `01AFD5` | 552 |  |
| `BE:C400` | `1F4400` | 512 |  |
| `98:EF58` | `0C6F58` | 480 |  |
| `86:D249` | `035249` | 462 |  |
| `84:FD5D` | `027D5D` | 460 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,685 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
