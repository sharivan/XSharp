# X2 palette updates that share an upload

On the X2 USA image `637079014421563283cded6aeaa0604597b2e33c`, 47 distinct reads account for 1,728 source bytes before overlap with other studies. The [receipts](x2.json) contain addresses and SHA-256 hashes. Only reads reached in the two trials below contribute bytes. No palette entries are distributed.

## Wheel Gator sunset

Use [the selector $12 veneer](../native-code/x2/x2-event-12.md) at `$80:F8D0` (file `$0078D0`) and `$04:DDB0` (file `$025DB0`). D=$1D18, DBR=$06, A8 and X8. Supply one active stage 08 slot with the original marker coordinates, selector and raw parameter. The admission pass initializes the 16-bit delay to 4800 and replaces +6 with a byte offset into `$06:F1A0`. It returns through the veneer with byte widths and no decrement. Count the next pass as visit one.

The five original markers are paired with the exported level's positions, delay and start frames. The test compares each of the eleven 32-color blocks privately with the matching exported frame. Only two distinct initial offsets require timed runs. See the [level validator](../../../tools/levels/palette_programs.py) for the independent check of the packed program.

| Marker | Bus | X, Y | Start frame |
| ---: | --- | ---: | ---: |
| 1 | `29:F0B8` | 128, 656 | 0 |
| 56 | `29:F259` | 1568, 1664 | 0 |
| 102 | `29:F3B4` | 3104, 672 | 0 |
| 114 | `29:F40D` | 3264, 448 | 0 |
| 135 | `29:F4AB` | 3712, 1392 | 4 |

A nonzero low byte of `$1F2C` or zero in the low seven HP bits at `$09FF` freezes the countdown and the zero-time directory read. The paused test holds at 4800 and 4803 and uses HP $80 and $00 on 4801 and 4804. The two copies from the directory word use different index widths. `$04:DDEF` tests its sign with X8. `$04:DE01` reloads it with X16. `$04:DE08` reads from `$05:B100+X`, ascending by words. `$04:DE0C` stores to `$03A0+Y`. The 32nd word ends at $03DF. The controller then increments $00A1 and advances the cursor by two.

| Frame | Directory | Source | File | Start 0 | Start 4 | Four holds |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 0 | `06:F1A0` | `05:EC18` | `02EC18` | 4801 | — | 4805 |
| 1 | `06:F1A2` | `05:EC58` | `02EC58` | 6002 | — | 6006 |
| 2 | `06:F1A4` | `05:EC98` | `02EC98` | 7203 | — | 7207 |
| 3 | `06:F1A6` | `05:ECD8` | `02ECD8` | 8404 | — | 8408 |
| 4 | `06:F1A8` | `05:ED18` | `02ED18` | 9605 | 4801 | 9609 |
| 5 | `06:F1AA` | `05:ED58` | `02ED58` | 10806 | 6002 | 10810 |
| 6 | `06:F1AC` | `05:ED98` | `02ED98` | 12007 | 7203 | 12011 |
| 7 | `06:F1AE` | `05:EDD8` | `02EDD8` | 13208 | 8404 | 13212 |
| 8 | `06:F1B0` | `05:EE18` | `02EE18` | 14409 | 9605 | 14413 |
| 9 | `06:F1B2` | `05:EE58` | `02EE58` | 15610 | 10806 | 15614 |
| 10 | `06:F1B4` | `05:EE98` | `02EE98` | 16811 | 12007 | 16815 |

The first two visits that see the negative word at $06:F1B6 are 18012 and 18013 for frame zero, 13208 and 13209 for frame four and 18016 and 18017 with the holds. The timer stays zero. There is no next frame or new request.

## Roles eight and ten in the late scene

The [existing role tests](../../../tools/parity/test_x2_late_successors.py) established the individual durations and the reverse sequence. This trial advances both records before the upload. Run the setup at $00:A250 with $1FAD=3 and $1FB4=5 and the same scene inputs. It allocates actors $6B/08 and $6B/0A at $0D58 and $0D98. At $00:D211, supply each live D in that order with DBR=$06 and byte widths. [Role eight](../native-code/x2/x2-shared-2ffd7a.md) uses +$35 for the group and +$36 for the frame. [Role ten](../native-code/x2/x2-shared-2ffaf6.md) uses its own frame. Their shared $2F:FDB6 reads descending words through [$10],Y at D=0 with A16/X8. $2F:FDB8 writes $0300,X and the copy ends with byte widths. Both set $00A1 to one.

Of 43 updates, 27 publish alone and 8 pairs share a request. In each pair, role ten still sees one before its own store. Both WRAM slices match the two original source ranges when the service starts.

| Visit | Role | Group | Frame | Bus | File | Bytes | WRAM | $A1 in |
| ---: | ---: | ---: | ---: | --- | --- | ---: | --- | ---: |
| 2 | 8 | 0 | 0 | `05:FDB8` | `02FDB8` | 32 | `00:0380` | 0 |
| 2 | 10 | — | 0 | `05:FEB8` | `02FEB8` | 16 | `00:0342` | 1 |
| 81 | 8 | 0 | 1 | `05:FDD8` | `02FDD8` | 32 | `00:0380` | 0 |
| 81 | 10 | — | 1 | `05:FEC8` | `02FEC8` | 16 | `00:0342` | 1 |
| 160 | 8 | 0 | 2 | `05:FDF8` | `02FDF8` | 32 | `00:0380` | 0 |
| 160 | 10 | — | 2 | `05:FED8` | `02FED8` | 16 | `00:0342` | 1 |
| 239 | 8 | 0 | 3 | `05:FE18` | `02FE18` | 32 | `00:0380` | 0 |
| 239 | 10 | — | 3 | `05:FEE8` | `02FEE8` | 16 | `00:0342` | 1 |
| 318 | 8 | 0 | 4 | `05:FE38` | `02FE38` | 32 | `00:0380` | 0 |
| 318 | 10 | — | 4 | `05:FEF8` | `02FEF8` | 16 | `00:0342` | 1 |
| 397 | 8 | 0 | 5 | `05:FE58` | `02FE58` | 32 | `00:0380` | 0 |
| 397 | 10 | — | 5 | `05:FF08` | `02FF08` | 16 | `00:0342` | 1 |
| 476 | 8 | 0 | 6 | `05:FE78` | `02FE78` | 32 | `00:0380` | 0 |
| 476 | 10 | — | 6 | `05:FF18` | `02FF18` | 16 | `00:0342` | 1 |
| 555 | 8 | 0 | 7 | `05:FE98` | `02FE98` | 32 | `00:0380` | 0 |
| 555 | 10 | — | 7 | `05:FF28` | `02FF28` | 16 | `00:0342` | 1 |
| 634 | 8 | 1 | 0 | `05:F7E2` | `02F7E2` | 32 | `00:0380` | 0 |
| 713 | 8 | 1 | 1 | `05:F802` | `02F802` | 32 | `00:0380` | 0 |
| 792 | 8 | 1 | 2 | `05:F822` | `02F822` | 32 | `00:0380` | 0 |
| 871 | 8 | 1 | 3 | `05:F842` | `02F842` | 32 | `00:0380` | 0 |
| 950 | 8 | 1 | 4 | `05:F862` | `02F862` | 32 | `00:0380` | 0 |
| 1029 | 8 | 1 | 5 | `05:F882` | `02F882` | 32 | `00:0380` | 0 |
| 1108 | 8 | 1 | 6 | `05:F8A2` | `02F8A2` | 32 | `00:0380` | 0 |
| 1187 | 8 | 1 | 7 | `05:F8C2` | `02F8C2` | 32 | `00:0380` | 0 |
| 1266 | 8 | 2 | 0 | `05:F8E2` | `02F8E2` | 32 | `00:0380` | 0 |
| 1345 | 8 | 2 | 1 | `05:F902` | `02F902` | 32 | `00:0380` | 0 |
| 1424 | 8 | 2 | 2 | `05:F922` | `02F922` | 32 | `00:0380` | 0 |
| 1503 | 8 | 2 | 3 | `05:F942` | `02F942` | 32 | `00:0380` | 0 |
| 1582 | 8 | 2 | 4 | `05:F962` | `02F962` | 32 | `00:0380` | 0 |
| 1597 | 8 | 2 | 5 | `05:F982` | `02F982` | 32 | `00:0380` | 0 |
| 1612 | 8 | 2 | 6 | `05:F9A2` | `02F9A2` | 32 | `00:0380` | 0 |
| 1627 | 8 | 2 | 7 | `05:F9C2` | `02F9C2` | 32 | `00:0380` | 0 |
| 1642 | 8 | 3 | 0 | `05:F9E2` | `02F9E2` | 32 | `00:0380` | 0 |
| 1721 | 8 | 3 | 1 | `05:FA02` | `02FA02` | 32 | `00:0380` | 0 |
| 1736 | 8 | 3 | 2 | `05:FA22` | `02FA22` | 32 | `00:0380` | 0 |
| 1751 | 8 | 3 | 3 | `05:FA42` | `02FA42` | 32 | `00:0380` | 0 |
| 1766 | 8 | 3 | 2 | `05:FA22` | `02FA22` | 32 | `00:0380` | 0 |
| 1781 | 8 | 3 | 1 | `05:FA02` | `02FA02` | 32 | `00:0380` | 0 |
| 1796 | 8 | 3 | 0 | `05:F9E2` | `02F9E2` | 32 | `00:0380` | 0 |
| 1875 | 8 | 3 | 0 | `05:F9E2` | `02F9E2` | 32 | `00:0380` | 0 |
| 1954 | 8 | 3 | 1 | `05:FA02` | `02FA02` | 32 | `00:0380` | 0 |
| 1969 | 8 | 3 | 2 | `05:FA22` | `02FA22` | 32 | `00:0380` | 0 |
| 1984 | 8 | 3 | 3 | `05:FA42` | `02FA42` | 32 | `00:0380` | 0 |

## From staged bytes to DMA

The [relocated service](../native-code/x2/x2-service-7e2043.md) is installed by the original reset copy. Enter $7E:2043 with D=0 after the controller visits. It requests OAM first. `$7E:2079` reads $A1 as a byte. A full transfer takes precedence over $A2. Each table entry lists only the palette request, after OAM. Stop at $7E:20BB with both flags clear, A8 and X16.

| $A1 | $A2 | Channel zero source | Bytes | First CGRAM color |
| ---: | ---: | --- | ---: | ---: |
| 0 | 0 | — | 0 | — |
| 0 | 1 | `00:0420` | 96 | 144 |
| 1 | 0 | `00:0300` | 512 | 0 |
| 1 | 1 | `00:0300` | 512 | 0 |
| 255 | 1 | `00:0300` | 512 | 0 |

The selected service is called after the bounded passes. No beam position, live NMI schedule, resulting pixels or complete level parity is inferred. The role order is a supplied slot schedule. This trial keeps the negative exit signal clear and stops on the 35th update of role eight.

Use the private X2 image and Python 3.14.

```sh
python -B tools/parity/native_x2_palette_requests.py
python -B tools/parity/native_x2_palette_requests.py --write
```
