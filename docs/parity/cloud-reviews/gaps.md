# Unexplained intervals by byte pattern

Start with the [bank inventory](banks.md). Each unaccounted interval is split at maximal runs of 32 or more copies of one byte. The threshold helps prioritize inspection. Runs end at bank boundaries and at verified evidence, even when the next byte has the same value. A repeated byte can belong to a table, an operand or a resource. Establish its reader before calling it padding. Both columns remain outside the current documented and local byte totals.

The [machine-readable inventory](frontier.json) stores every interval under `gapSurvey`. `uniformRuns` includes the byte and SHA-256 of each run. `remaining` is ordered by size. The targets column includes direct transfers and candidate successors whose file positions lie anywhere in the interval. A blank column leaves indirect readers and data access open. Targets use the runtime bank. Other bus labels use the high LoROM mirror.

| Game | Unknown bytes | Uniform runs | Bytes in runs | Runs with targets | Other intervals | Other bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 83,358 | 50 | 70,473 | 0 | 865 | 12,885 |
| X2 | 84,984 | 80 | 65,537 | 0 | 754 | 19,447 |
| X3 | 153,727 | 118 | 122,987 | 0 | 958 | 30,740 |

## X1

### Largest intervals after splitting

| High mirror | File | Bytes | Targets |
| --- | --- | ---: | --- |
| `80:F0A6` | `0070A6` | 457 | `80:F0A6`, `80:F1A2` |
| `86:C14F` | `03414F` | 386 |  |
| `99:9710` | `0C9710` | 360 |  |
| `80:8EEF` | `000EEF` | 249 |  |
| `86:BBBF` | `033BBF` | 216 |  |
| `86:D57D` | `03557D` | 198 |  |
| `86:807B` | `03007B` | 184 |  |
| `86:BEB0` | `033EB0` | 184 |  |
| `99:AE08` | `0CAE08` | 184 |  |
| `86:E115` | `036115` | 172 |  |
| `86:BF84` | `033F84` | 152 |  |
| `80:E04C` | `00604C` | 148 |  |
| `AF:AEE3` | `17AEE3` | 145 |  |
| `86:C83D` | `03483D` | 142 |  |
| `86:C319` | `034319` | 137 |  |
| `86:DFA0` | `035FA0` | 133 |  |
| `98:CD40` | `0C4D40` | 128 |  |
| `84:A108` | `022108` | 127 |  |
| `86:A6F1` | `0326F1` | 125 |  |
| `86:CD9E` | `034D9E` | 120 |  |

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
| `86:C9EA` | `0349EA` | 332 |  |
| `86:D3A8` | `0353A8` | 329 |  |
| `86:B85D` | `03385D` | 320 |  |
| `86:D164` | `035164` | 311 |  |
| `80:F163` | `007163` | 282 |  |
| `85:BE00` | `02BE00` | 256 |  |
| `85:C780` | `02C780` | 256 |  |
| `85:FBAE` | `02FBAE` | 256 |  |
| `86:8087` | `030087` | 243 |  |
| `86:8751` | `030751` | 233 |  |
| `86:F74D` | `03774D` | 228 |  |
| `86:F4EE` | `0374EE` | 227 |  |
| `86:F0C3` | `0370C3` | 221 |  |
| `80:E29A` | `00629A` | 214 |  |
| `81:DB07` | `00DB07` | 208 |  |
| `86:C0ED` | `0340ED` | 202 |  |
| `AB:D038` | `15D038` | 196 |  |
| `86:C54D` | `03454D` | 194 |  |
| `86:E591` | `036591` | 192 |  |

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
| `B1:C980` | `18C980` | 896 |  |
| `B9:9829` | `1C9829` | 896 |  |
| `AE:CC80` | `174C80` | 864 |  |
| `8C:A820` | `062820` | 800 |  |
| `BF:F19E` | `1FF19E` | 795 |  |
| `86:C1F4` | `0341F4` | 623 |  |
| `AE:FBE0` | `177BE0` | 576 |  |
| `BE:C400` | `1F4400` | 512 |  |
| `98:EF58` | `0C6F58` | 480 |  |
| `84:FD5D` | `027D5D` | 460 |  |
| `86:A4A6` | `0324A6` | 371 |  |
| `94:CC00` | `0A4C00` | 352 |  |
| `86:EF9A` | `036F9A` | 339 |  |
| `80:F206` | `007206` | 284 | `00:F206` |
| `86:D305` | `035305` | 274 |  |
| `85:FAEB` | `02FAEB` | 259 |  |
| `86:8087` | `030087` | 249 |  |
| `86:CF11` | `034F11` | 244 |  |

### Repeated bytes by value

| Value | Runs | Bytes | Longest |
| --- | ---: | ---: | ---: |
| `FF` | 76 | 118,302 | 23,952 |
| `00` | 42 | 4,685 | 367 |

Regenerate from the three revisions with `python -B tools/parity/native_review_queue.py --write`.
