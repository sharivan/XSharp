# X1 Hover Platform and Turn Cannon table reads

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The native camera scanner admits the original marker with an otherwise empty actor pool. The setup loads the original foreground and object metadata for the indicated set. It then holds the camera at marker X minus 128 and Y minus 96, sets player `+$8A` to one and executes only the platform and cannon slots. The fixtures use the same image and a controlled intro scene. Their frame zero corresponds to visit one here.

| Stage | Marker | Bus | File | Set | Origin | Parameter | Cannon | Visits matching stored trace |
| --- | ---: | --- | --- | ---: | --- | --- | --- | ---: |
| `07` | 39 | `85:98DC` | `0298DC` | 8 | (1388, 545) | `$81` | `$80` | 191 |
| `06` | 50 | `85:9658` | `029658` | 4 | (4127, 873) | `$01` | `$01` | 191 |

Both controlled entries match the first 191 rows of their Snes9x fixtures in [XSharp.Tests](../../../XSharp.Tests/Fixtures/TurnCannon), including the first two bursts. The mounted trace also compares the platform pause byte. The fixed cannon has no parent, so that column is zero. No new emulator input was used.

## Mounted motion

Slot `$0E68` creates `$0EA8` at the platform integer X and Y minus 17. On the creation visit the cannon already runs. Later visits dispatch the platform first. The following rows record every velocity or pause change after both slots, with X in pixels, fraction in 1/256 pixel and signed velocity in 1/256 pixel per visit.

| Visit | X | Fraction | Velocity | Pause |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 1388 | 0 | -384 | 0 |
| 33 | 1340 | 0 | 384 | 0 |
| 51 | 1367 | 0 | 384 | 1 |
| 119 | 1367 | 0 | 384 | 0 |
| 159 | 1427 | 0 | 384 | 1 |

## Launch offsets

The test holds children in their slots without dispatching them. All pairs below are signed integer offsets from the current cannon center. The [observations](x1.json) include each burst's indexed reads in execution order.

| Cannon | Visit | Marker | Shot ID | Projectiles | Smoke |
| --- | ---: | ---: | --- | --- | --- |
| `$80` | 82 | 1 | `$27` | (-9, -8) and (9, -8) | (-12, -11) and (12, -11) |
| `$80` | 191 | 2 | `$13` | (-16, 0) and (16, 0) | (-20, 0) and (20, 0) |
| `$01` | 82 | 1 | `$27` | (-9, 8) and (9, 8) | (-12, 11) and (12, 11) |
| `$01` | 191 | 2 | `$13` | (-16, 0) and (16, 0) | (-20, 0) and (20, 0) |

## CPU receipts

Separate fixed-cannon and active-shot checks clear `$0C32` and place a visible player at the same X and 60 pixels below each slot. The resulting vertical misses examine the complete four-byte contact records. The script only records bytes fetched by the listed instructions.

| Bus | File | Size | Consumer | Instructions |
| --- | --- | ---: | --- | --- |
| `86:CA3F` | `034A3F` | 4 | platform rider | `84:9C4E`, `84:9C59`, `84:9C80` |
| `86:CA44` | `034A44` | 5 | platform terrain | `84:925D`, `84:9261`, `84:9266`, `84:927F`, `84:928A`, `84:9296`, `84:92A1`, `84:92BB`, `84:92CA`, `84:92D0`, `84:92D5`, `84:92E1`, `84:92E5`, `84:92E9`, `84:92F5`, `84:92F9`, `84:92FD` |
| `86:CA49` | `034A49` | 4 | secondary rider test | `84:9C4E`, `84:9C59`, `84:9C80` |
| `86:CA4D` | `034A4D` | 4 | cannon body | `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| `86:CA57` | `034A57` | 4 | shot contact | `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| `86:CA5C` | `034A5C` | 8 | horizontal shot origins | `87:9ABE`, `87:9AC9` |
| `86:CA6C` | `034A6C` | 16 | diagonal shot origins | `87:9B1D`, `87:9B28` |
| `86:CA7C` | `034A7C` | 32 | smoke origins | `87:9B59`, `87:9B64` |

These paths read 77 distinct bytes in `$86:CA3F..CA9B`. They do not read `$CA43`, `$CA51..CA56` or `$CA5B`. The horizontal shot path at `$87:9A90` sees Y zero and four even for an inverted cannon. The smoke helper adds eight for that orientation. A separate control forces Y eight and twelve at the first shot constructor. Those calls read `$CA64..CA6B` and both choose positive X velocity, even for the negative origin offset. No ordinary producer for those indices was found. The eight injected bytes stay outside `ranges`.

## Reproduction

Set `XSHARP_TEST_ROM_X1` to the approved image.

```sh
python -B tools/parity/native_x1_platform_tables.py --write
python -B tools/parity/native_x1_platform_tables.py
python -B -m unittest discover -s tools/parity -p test_x1_platform_tables.py
```
