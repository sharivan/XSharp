# Map changes from stage selectors to DMA requests

The [layout reader](../native-layouts/README.md) describes the initial scene grids. These programs change their 16-bit map entries during play. The reports inventory the directory, strip controls and source ranges without distributing the map words or tiles.

| Game | Directory | File offset | Stage rows | Pointer words | Stage/command pairs | Programs | Strips | Unique bytes |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| [X1](x1.json) | `84:B8A2` | `0238A2` | 13 | 96 | 96 | 93 | 205 | 4,048 |
| [X2](x2.json) | `04:DE24` | `025E24` | 13 | 164 | 164 | 164 | 303 | 4,291 |
| [X3](x3.json) | `05:E739` | `02E739` | 14 | 75 | 77 | 75 | 155 | 2,459 |

## What an entry proves

Stage and selector numbers are hexadecimal. The table extent is inferred from the next distinct displacement in address order, with the earliest first program bounding the last list. The code itself does not check this limit. The tests inject every selector in those intervals. A successful execution does not establish a caller or a reachable state for each. In X3 stages 0B and 0C share two pointer words. One byte between the last list and the first program remains outside the coverage. The zero-strip program at `05:EE89` returns without adding a packet.

The first entry clears `$002C` and `$002E`. The entry 17 bytes later retains these translation words. Use binary mode and a data bank with a low WRAM mirror. Both save P, D and DBR and set M and X to eight bits before doubling the selector. X1 adds the carry from that shift to a byte displacement. X2 and X3 clear it with `REP #$31`, then operate on word displacements. The program pointer is a near word within the directory bank. The tests stop a synthetic high-bit selector before dereferencing it.

All observed layer bytes are 1 or 2. The first strip starts at +1. Bits 1 through 6 of each flag give the number of 16-pixel cells, bit 0 switches the axis to Y and bit 7 is set in every nonterminal strip here. A zero low seven bits exits. The next three words are X, Y and the map-list displacement relative to the program. Addition wraps within the bank. A list may precede its program or serve several records. Only controls and selected source intervals count as byte evidence. The reports list interior gaps.

## Controlled executions

| Game | Off-camera calls | Map words written | Camera calls | Horizontal pairs | Vertical pairs | DMA starts | Largest queue in bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 192 | 3,292 | 96 | 260 | 147 | 814 | 712 |
| X2 | 328 | 2,420 | 164 | 246 | 291 | 1,074 | 336 |
| X3 | 154 | 1,424 | 77 | 127 | 184 | 622 | 320 |

Each off-camera case uses the base stage layout for the selected layer, zero outside its grid and both cameras at `$4000,$4000`. The two calls use M16/X8 and M8/X16 respectively. The second adds `$0137,$00F9`. Tests compare every write in order, the page resolver, layer base, definition base, restored flags, stack, direct page and data bank. A grid byte selects a 512-byte scene. Repeated scene indexes share their storage. No variant map or event history is assumed.

The third call translates the first strip to (240,240) with camera (224,224) on the active layer. The other camera stays away. The cell center is aligned down to 16 and offset by 8. With unsigned word arithmetic, let h be center X minus camera X plus 24 and v be center Y minus camera Y plus 8. Exactly h=304 accepts regardless of Y. Otherwise h must be below 304 and v at most 240. A strip saves the first accepted source and counts accepted cells.

The independent packet model predicts the entire `$7E:F000` queue. A row or column can split once at a page boundary. The tail is emitted first. Each portion produces two records, with four bytes per cell per record. The NMI reader then supplies their masked flag to `$2115`. Values `$80` and `$81` advance the VRAM word address by 1 and 32 respectively on the high-byte write. For each `$420B` start the check compares channel, mode, port, VMAIN, destination, source and byte count. In X2 and X3 the loader installs the actual reader in WRAM before execution. These tests use an empty queue per call and schedule the reader immediately afterwards. They cannot establish vblank capacity, timing, actual pixel output or parity of a complete scene.

## X1

See the [writer](../native-code/x1/x1-service-848000.md) at `84:8000` and [NMI reader](../native-code/x1/x1-service-8082c8.md) at `80:BA09`. 7 strips point backwards. Of 2,222 source bytes, 284 are selected by multiple strips in distinct program scans.

| Stage | Displacement at | Pointer list | Entries | Layer 1 | Layer 2 |
| --- | --- | --- | ---: | ---: | ---: |
| 00 | `84:B8A2` | `84:B8AF` | 12 | 12 | 0 |
| 01 | `84:B8A3` | `84:B8C7` | 24 | 21 | 3 |
| 02 | `84:B8A4` | `84:B905` | 7 | 7 | 0 |
| 03 | `84:B8A5` | `84:B913` | 1 | 1 | 0 |
| 04 | `84:B8A6` | `84:B915` | 5 | 5 | 0 |
| 05 | `84:B8A7` | `84:B91F` | 21 | 21 | 0 |
| 06 | `84:B8A8` | `84:B8F7` | 7 | 7 | 0 |
| 07 | `84:B8A9` | `84:B949` | 1 | 1 | 0 |
| 08 | `84:B8AA` | `84:B94B` | 1 | 1 | 0 |
| 09 | `84:B8AB` | `84:B94D` | 3 | 3 | 0 |
| 0A | `84:B8AC` | `84:B953` | 8 | 8 | 0 |
| 0B | `84:B8AD` | `84:B963` | 4 | 4 | 0 |
| 0C | `84:B8AE` | `84:B96B` | 2 | 2 | 0 |

## X2

See the [writer](../native-code/x2/x2-actor-51.md) at `2A:A800` and [NMI reader](../native-code/x2/x2-service-7e219d.md) at `7E:2408`. 91 strips point backwards. Of 1,488 source bytes, 290 are selected by multiple strips in distinct program scans.

| Stage | Displacement at | Pointer list | Entries | Layer 1 | Layer 2 |
| --- | --- | --- | ---: | ---: | ---: |
| 00 | `04:DE24` | `04:DE3E` | 12 | 12 | 0 |
| 01 | `04:DE26` | `04:DE56` | 7 | 7 | 0 |
| 02 | `04:DE28` | `04:DE82` | 1 | 1 | 0 |
| 03 | `04:DE2A` | `04:DE84` | 13 | 13 | 0 |
| 04 | `04:DE2C` | `04:DE9E` | 10 | 4 | 6 |
| 05 | `04:DE2E` | `04:DEB2` | 14 | 14 | 0 |
| 06 | `04:DE30` | `04:DE64` | 15 | 15 | 0 |
| 07 | `04:DE32` | `04:DECE` | 12 | 12 | 0 |
| 08 | `04:DE34` | `04:DEE6` | 10 | 10 | 0 |
| 09 | `04:DE36` | `04:DEFA` | 49 | 49 | 0 |
| 0A | `04:DE38` | `04:DF5C` | 7 | 0 | 7 |
| 0B | `04:DE3A` | `04:DF6A` | 10 | 10 | 0 |
| 0C | `04:DE3C` | `04:DF7E` | 4 | 4 | 0 |

## X3

See the [writer](../native-code/x3/x3-service-04be4f.md) at `02:C400` and [NMI reader](../native-code/x3/x3-service-7e219d.md) at `7E:244E`. 0 strips point backwards. Of 1,046 source bytes, 164 are selected by multiple strips in distinct program scans.

| Stage | Displacement at | Pointer list | Entries | Layer 1 | Layer 2 |
| --- | --- | --- | ---: | ---: | ---: |
| 00 | `05:E739` | `05:E755` | 3 | 3 | 0 |
| 01 | `05:E73B` | `05:E75B` | 7 | 7 | 0 |
| 02 | `05:E73D` | `05:E769` | 9 | 9 | 0 |
| 03 | `05:E73F` | `05:E77B` | 4 | 4 | 0 |
| 04 | `05:E741` | `05:E783` | 1 | 1 | 0 |
| 05 | `05:E743` | `05:E785` | 1 | 1 | 0 |
| 06 | `05:E745` | `05:E787` | 8 | 8 | 0 |
| 07 | `05:E747` | `05:E797` | 13 | 9 | 4 |
| 08 | `05:E749` | `05:E7B1` | 2 | 2 | 0 |
| 09 | `05:E74B` | `05:E7B5` | 3 | 3 | 0 |
| 0A | `05:E74D` | `05:E7BB` | 20 | 16 | 4 |
| 0B | `05:E74F` | `05:E7E3` | 2 | 2 | 0 |
| 0C | `05:E751` | `05:E7E3` | 2 | 2 | 0 |
| 0D | `05:E753` | `05:E7E7` | 2 | 2 | 0 |

## Reproduce

Run from the XSharp root with the [pinned revisions](../native-code/README.md). Lookup accepts a mapped SNES address and returns all references to the same file byte.

```sh
python -B tools/parity/native_map_programs.py
python -B tools/parity/native_map_programs.py --lookup X1 84:C1B0
python -B tools/parity/native_map_programs.py --write
```

The writing command regenerates structural metadata and digests only. Each report contains SHA-256 receipts for the exact union of the selected directory, program and source ranges. The execution digests bind writes to their stage, selector and entry type.
