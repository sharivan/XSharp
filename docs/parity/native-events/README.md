# Type 2 event directory and stage placements

Each of the three USA revisions has 35 entries. Double the selector to address a little-endian word in the table. The program bank and this word give the bridge address. A bridge either returns immediately or performs a `JSL` with a 24-bit destination followed by `RTS`. The handler links open the commented assembly and the field and pointer tables. A shared destination can still dispatch on the selector or the placement parameter.

The 1,619 records cover the type 2 entries in the 40 default level packages and the secondary X3 stream for stage `0E` in `11.xlevel`. The latter uses `events/vile-alive.json`. Stage numbers and IDs are hexadecimal. File names use decimal stage numbers. Counts refer to static placements. Zero leaves open the possibility of runtime creation. A handler entry does not establish that all paths are reachable or simulated in XSharp.

The verifier compares each package stream with the [placement inventory](../../levels/native-event-handlers-source.json), including order, source parameters and coordinates. It checks every directory word, bridge and destination against the local image and requires a matching instruction listing and long pointer for every call. See [camera regions and entry coordinates](../native-camera-locks/README.md) for selector zero. The [implementation matrix](../../levels/type2-runtime-coverage.md) tracks gameplay separately.

Set the [ROM paths](../native-code/README.md). Run `python -B tools/parity/native_events.py --write` to regenerate the report and [range hashes](ranges.json). Omit `--write` to verify them.

## X1

The directory starts at `80:F5B0`. 30 distinct long-call destinations, 0 immediate returns, 417 placed events using 26 different selectors.

| ID | Word | Bridge | Handler | Shared with | Count | Stage × count |
| --- | --- | --- | --- | --- | ---: | --- |
| `00` | `80:F5B0` | `80:F5F6` | [`81:F69B`](../native-code/x1/x1-event-00.md) | — | 165 | `00` × 4, `01` × 10, `02` × 11, `03` × 25, `04` × 12, `05` × 11, `06` × 17, `07` × 14, `08` × 18, `09` × 15, `0A` × 12, `0B` × 15, `0C` × 1 |
| `01` | `80:F5B2` | `80:F5FB` | [`81:F762`](../native-code/x1/x1-event-01.md) | — | 0 | — |
| `02` | `80:F5B4` | `80:F600` | [`87:F797`](../native-code/x1/x1-event-02.md) | — | 7 | `09` × 1, `0A` × 1, `0B` × 5 |
| `03` | `80:F5B6` | `80:F605` | [`81:F875`](../native-code/x1/x1-event-03.md) | — | 2 | `05` × 2 |
| `04` | `80:F5B8` | `80:F60A` | [`81:F91A`](../native-code/x1/x1-event-04.md) | — | 18 | `02` × 2, `03` × 1, `05` × 10, `09` × 2, `0A` × 2, `0B` × 1 |
| `05` | `80:F5BA` | `80:F60F` | [`81:FC47`](../native-code/x1/x1-event-05.md) | — | 12 | `07` × 2, `09` × 3, `0A` × 4, `0B` × 3 |
| `06` | `80:F5BC` | `80:F614` | [`81:FCDD`](../native-code/x1/x1-event-06.md) | — | 0 | — |
| `07` | `80:F5BE` | `80:F619` | [`81:FD6C`](../native-code/x1/x1-event-07.md) | — | 0 | — |
| `08` | `80:F5C0` | `80:F61E` | [`87:F8A0`](../native-code/x1/x1-event-08.md) | — | 0 | — |
| `09` | `80:F5C2` | `80:F623` | [`81:FDF9`](../native-code/x1/x1-event-09.md) | — | 1 | `02` × 1 |
| `0A` | `80:F5C4` | `80:F628` | [`81:FE86`](../native-code/x1/x1-event-0a.md) | — | 0 | — |
| `0B` | `80:F5C6` | `80:F62D` | [`81:FF12`](../native-code/x1/x1-event-0b.md) | — | 20 | `00` × 1, `01` × 3, `02` × 2, `03` × 2, `04` × 2, `05` × 1, `06` × 2, `07` × 2, `08` × 2, `09` × 2, `0A` × 1 |
| `0C` | `80:F5C8` | `80:F632` | [`88:EBBA`](../native-code/x1/x1-event-0c.md) | — | 1 | `09` × 1 |
| `0D` | `80:F5CA` | `80:F637` | [`88:EBE7`](../native-code/x1/x1-event-0d.md) | — | 1 | `06` × 1 |
| `0E` | `80:F5CC` | `80:F63C` | [`82:FB2F`](../native-code/x1/x1-event-0e.md) | — | 1 | `00` × 1 |
| `0F` | `80:F5CE` | `80:F641` | [`82:FB6D`](../native-code/x1/x1-event-0f.md) | — | 5 | `01` × 5 |
| `10` | `80:F5D0` | `80:F646` | [`82:FCA9`](../native-code/x1/x1-event-10.md) | — | 2 | `06` × 2 |
| `11` | `80:F5D2` | `80:F64B` | [`82:FD03`](../native-code/x1/x1-event-11.md) | — | 0 | — |
| `12` | `80:F5D4` | `80:F650` | [`82:FDC6`](../native-code/x1/x1-event-12.md) | — | 0 | — |
| `13` | `80:F5D6` | `80:F655` | [`82:FE07`](../native-code/x1/x1-event-13.md) | — | 1 | `05` × 1 |
| `14` | `80:F5D8` | `80:F65A` | [`82:FE49`](../native-code/x1/x1-event-14.md) | — | 2 | `01` × 2 |
| `15` | `80:F5DA` | `80:F65F` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `16`, `17`, `18`, `19`, `1A` | 97 | `00` × 10, `01` × 11, `02` × 8, `03` × 9, `04` × 2, `05` × 10, `06` × 6, `07` × 6, `08` × 6, `09` × 9, `0A` × 9, `0B` × 11 |
| `16` | `80:F5DC` | `80:F664` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `15`, `17`, `18`, `19`, `1A` | 3 | `00` × 1, `01` × 2 |
| `17` | `80:F5DE` | `80:F669` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `15`, `16`, `18`, `19`, `1A` | 25 | `00` × 3, `01` × 4, `02` × 3, `04` × 2, `05` × 1, `06` × 4, `08` × 1, `09` × 3, `0A` × 3, `0B` × 1 |
| `18` | `80:F5E0` | `80:F66E` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `15`, `16`, `17`, `19`, `1A` | 16 | `02` × 1, `04` × 3, `05` × 2, `06` × 1, `07` × 6, `09` × 2, `0C` × 1 |
| `19` | `80:F5E2` | `80:F673` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `15`, `16`, `17`, `18`, `1A` | 0 | — |
| `1A` | `80:F5E4` | `80:F678` | [`83:FD7B`](../native-code/x1/x1-event-15.md) | `15`, `16`, `17`, `18`, `19` | 6 | `03` × 1, `04` × 2, `07` × 1, `08` × 1, `09` × 1 |
| `1B` | `80:F5E6` | `80:F67D` | [`83:FE44`](../native-code/x1/x1-event-1b.md) | — | 0 | — |
| `1C` | `80:F5E8` | `80:F682` | [`83:FEA0`](../native-code/x1/x1-event-1c.md) | — | 9 | `04` × 9 |
| `1D` | `80:F5EA` | `80:F687` | [`87:FB40`](../native-code/x1/x1-event-1d.md) | — | 1 | `02` × 1 |
| `1E` | `80:F5EC` | `80:F68C` | [`82:FE74`](../native-code/x1/x1-event-1e.md) | — | 8 | `07` × 8 |
| `1F` | `80:F5EE` | `80:F691` | [`87:FCE7`](../native-code/x1/x1-event-1f.md) | — | 9 | `06` × 9 |
| `20` | `80:F5F0` | `80:F696` | [`87:FD4F`](../native-code/x1/x1-event-20.md) | — | 2 | `05` × 1, `0A` × 1 |
| `21` | `80:F5F2` | `80:F69B` | [`87:FDC7`](../native-code/x1/x1-event-21.md) | — | 2 | `06` × 2 |
| `22` | `80:F5F4` | `80:F6A0` | [`82:FF5C`](../native-code/x1/x1-event-22.md) | — | 1 | `0A` × 1 |

## X2

The directory starts at `80:F838`. 21 distinct long-call destinations, 7 immediate returns, 529 placed events using 17 different selectors.

| ID | Word | Bridge | Handler | Shared with | Count | Stage × count |
| --- | --- | --- | --- | --- | ---: | --- |
| `00` | `80:F838` | `80:F87E` | [`02:EB1C`](../native-code/x2/x2-event-00.md) | — | 312 | `00` × 18, `01` × 31, `02` × 26, `03` × 39, `04` × 19, `05` × 15, `06` × 24, `07` × 30, `08` × 47, `09` × 24, `0A` × 14, `0B` × 25 |
| `01` | `80:F83A` | `80:F883` | [`01:F49E`](../native-code/x2/x2-event-01.md) | — | 0 | — |
| `02` | `80:F83C` | `80:F888` | [`01:F5B1`](../native-code/x2/x2-event-02.md) | — | 0 | — |
| `03` | `80:F83E` | `80:F88D` | [`01:F6BA`](../native-code/x2/x2-event-03.md) | — | 0 | — |
| `04` | `80:F840` | `80:F892` | [`01:F7B9`](../native-code/x2/x2-event-04.md) | — | 0 | — |
| `05` | `80:F842` | `80:F897` | [`01:FAE6`](../native-code/x2/x2-event-05.md) | — | 2 | `00` × 2 |
| `06` | `80:F844` | `80:F89C` | [`04:DB31`](../native-code/x2/x2-event-06.md) | — | 0 | — |
| `07` | `80:F846` | `80:F8A1` | [`04:DC11`](../native-code/x2/x2-event-07.md) | — | 2 | `00` × 2 |
| `08` | `80:F848` | `80:F8A6` | RTS | — | 0 | — |
| `09` | `80:F84A` | `80:F8A7` | [`01:FB4B`](../native-code/x2/x2-event-09.md) | — | 0 | — |
| `0A` | `80:F84C` | `80:F8AC` | [`01:FBD8`](../native-code/x2/x2-event-0a.md) | — | 0 | — |
| `0B` | `80:F84E` | `80:F8B1` | [`01:FC64`](../native-code/x2/x2-event-0b.md) | — | 32 | `00` × 2, `01` × 4, `02` × 2, `03` × 4, `04` × 2, `05` × 3, `06` × 3, `07` × 2, `08` × 5, `09` × 2, `0A` × 1, `0B` × 2 |
| `0C` | `80:F850` | `80:F8B6` | [`04:DC71`](../native-code/x2/x2-event-0c.md) | — | 2 | `02` × 2 |
| `0D` | `80:F852` | `80:F8BB` | [`2A:FA49`](../native-code/x2/x2-event-0d.md) | — | 0 | — |
| `0E` | `80:F854` | `80:F8C0` | [`03:F615`](../native-code/x2/x2-event-0e.md) | — | 2 | `07` × 2 |
| `0F` | `80:F856` | `80:F8C5` | [`03:F6F5`](../native-code/x2/x2-event-0f.md) | — | 1 | `07` × 1 |
| `10` | `80:F858` | `80:F8CA` | RTS | — | 0 | — |
| `11` | `80:F85A` | `80:F8CB` | [`04:DD70`](../native-code/x2/x2-event-11.md) | — | 3 | `06` × 3 |
| `12` | `80:F85C` | `80:F8D0` | [`04:DDB0`](../native-code/x2/x2-event-12.md) | — | 5 | `08` × 5 |
| `13` | `80:F85E` | `80:F8D5` | [`01:FCB2`](../native-code/x2/x2-event-13.md) | — | 0 | — |
| `14` | `80:F860` | `80:F8DA` | [`01:FCF4`](../native-code/x2/x2-event-14.md) | — | 0 | — |
| `15` | `80:F862` | `80:F8DF` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `16`, `17`, `18`, `19`, `1A`, `1C`, `1D` | 64 | `00` × 4, `01` × 10, `02` × 7, `03` × 4, `04` × 5, `05` × 7, `06` × 4, `07` × 8, `08` × 5, `09` × 4, `0A` × 3, `0B` × 3 |
| `16` | `80:F864` | `80:F8E4` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `17`, `18`, `19`, `1A`, `1C`, `1D` | 1 | `00` × 1 |
| `17` | `80:F866` | `80:F8E9` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `18`, `19`, `1A`, `1C`, `1D` | 26 | `00` × 2, `01` × 3, `02` × 5, `03` × 2, `04` × 4, `05` × 2, `07` × 6, `0A` × 1, `0B` × 1 |
| `18` | `80:F868` | `80:F8EE` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `17`, `19`, `1A`, `1C`, `1D` | 38 | `00` × 2, `01` × 4, `02` × 1, `03` × 5, `04` × 1, `05` × 2, `06` × 3, `07` × 2, `08` × 3, `09` × 6, `0A` × 2, `0B` × 7 |
| `19` | `80:F86A` | `80:F8F3` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `17`, `18`, `1A`, `1C`, `1D` | 1 | `00` × 1 |
| `1A` | `80:F86C` | `80:F8F8` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `17`, `18`, `19`, `1C`, `1D` | 32 | `00` × 2, `02` × 1, `03` × 13, `04` × 1, `05` × 3, `07` × 2, `08` × 5, `09` × 1, `0B` × 4 |
| `1B` | `80:F86E` | `80:F8FD` | [`01:FE05`](../native-code/x2/x2-event-1b.md) | — | 0 | — |
| `1C` | `80:F870` | `80:F902` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `17`, `18`, `19`, `1A`, `1D` | 5 | `00` × 1, `03` × 1, `07` × 3 |
| `1D` | `80:F872` | `80:F907` | [`01:FD1F`](../native-code/x2/x2-event-15.md) | `15`, `16`, `17`, `18`, `19`, `1A`, `1C` | 1 | `06` × 1 |
| `1E` | `80:F874` | `80:F90C` | RTS | — | 0 | — |
| `1F` | `80:F876` | `80:F90C` | RTS | — | 0 | — |
| `20` | `80:F878` | `80:F90C` | RTS | — | 0 | — |
| `21` | `80:F87A` | `80:F90C` | RTS | — | 0 | — |
| `22` | `80:F87C` | `80:F90C` | RTS | — | 0 | — |

## X3

The directory starts at `80:F6CF`. 22 distinct long-call destinations, 2 immediate returns, 673 placed events using 17 different selectors.

| ID | Word | Bridge | Handler | Shared with | Count | Stage × count |
| --- | --- | --- | --- | --- | ---: | --- |
| `00` | `80:F6CF` | `80:F715` | [`03:DD76`](../native-code/x3/x3-event-00.md) | — | 405 | `00` × 23, `01` × 27, `02` × 26, `03` × 30, `04` × 27, `05` × 40, `06` × 33, `07` × 51, `08` × 22, `09` × 25, `0A` × 30, `0B` × 25, `0C` × 13, `0D` × 8, `0E` × 25 |
| `01` | `80:F6D1` | `80:F71A` | [`01:FE64`](../native-code/x3/x3-event-01.md) | — | 0 | — |
| `02` | `80:F6D3` | `80:F71F` | [`32:F1E0`](../native-code/x3/x3-event-02.md) | — | 0 | — |
| `03` | `80:F6D5` | `80:F724` | [`03:C17B`](../native-code/x3/x3-event-03.md) | — | 3 | `02` × 3 |
| `04` | `80:F6D7` | `80:F729` | [`03:C473`](../native-code/x3/x3-event-04.md) | — | 39 | `00` × 4, `01` × 3, `02` × 3, `03` × 1, `04` × 3, `05` × 2, `06` × 3, `07` × 5, `08` × 2, `09` × 5, `0A` × 4, `0B` × 1, `0C` × 1, `0E` × 2 |
| `05` | `80:F6D9` | `80:F72E` | [`03:C4CF`](../native-code/x3/x3-event-05.md) | — | 2 | `03` × 2 |
| `06` | `80:F6DB` | `80:F733` | [`03:F95C`](../native-code/x3/x3-event-06.md) | — | 0 | — |
| `07` | `80:F6DD` | `80:F738` | [`39:B6C4`](../native-code/x3/x3-event-07.md) | `08` | 0 | — |
| `08` | `80:F6DF` | `80:F738` | [`39:B6C4`](../native-code/x3/x3-event-07.md) | `07` | 5 | `04` × 2, `0A` × 1, `0B` × 2 |
| `09` | `80:F6E1` | `80:F73D` | [`03:C5A5`](../native-code/x3/x3-event-09.md) | — | 2 | `02` × 2 |
| `0A` | `80:F6E3` | `80:F742` | RTS | — | 0 | — |
| `0B` | `80:F6E5` | `80:F743` | [`3D:FF1D`](../native-code/x3/x3-event-0b.md) | — | 28 | `00` × 2, `01` × 2, `02` × 2, `03` × 2, `04` × 2, `05` × 2, `06` × 2, `07` × 2, `08` × 2, `09` × 1, `0A` × 3, `0B` × 2, `0C` × 2, `0E` × 2 |
| `0C` | `80:F6E7` | `80:F748` | [`03:C7B3`](../native-code/x3/x3-event-0c.md) | — | 9 | `01` × 1, `02` × 2, `03` × 1, `04` × 1, `06` × 3, `08` × 1 |
| `0D` | `80:F6E9` | `80:F74D` | [`39:BACE`](../native-code/x3/x3-event-0d.md) | — | 1 | `00` × 1 |
| `0E` | `80:F6EB` | `80:F752` | [`39:BB61`](../native-code/x3/x3-event-0e.md) | — | 8 | `04` × 8 |
| `0F` | `80:F6ED` | `80:F757` | [`39:BC7B`](../native-code/x3/x3-event-0f.md) | `10` | 0 | — |
| `10` | `80:F6EF` | `80:F757` | [`39:BC7B`](../native-code/x3/x3-event-0f.md) | `0F` | 1 | `00` × 1 |
| `11` | `80:F6F1` | `80:F75C` | [`39:BEFD`](../native-code/x3/x3-event-11.md) | `12` | 0 | — |
| `12` | `80:F6F3` | `80:F75C` | [`39:BEFD`](../native-code/x3/x3-event-11.md) | `11` | 0 | — |
| `13` | `80:F6F5` | `80:F761` | [`39:BF4B`](../native-code/x3/x3-event-13.md) | — | 0 | — |
| `14` | `80:F6F7` | `80:F766` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `15`, `16`, `17`, `18`, `19`, `1A`, `1C`, `1D` | 0 | — |
| `15` | `80:F6F9` | `80:F766` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `16`, `17`, `18`, `19`, `1A`, `1C`, `1D` | 93 | `00` × 4, `01` × 13, `02` × 5, `03` × 6, `04` × 8, `05` × 7, `06` × 8, `07` × 9, `08` × 7, `09` × 4, `0A` × 8, `0B` × 6, `0C` × 3, `0E` × 5 |
| `16` | `80:F6FB` | `80:F76B` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `17`, `18`, `19`, `1A`, `1C`, `1D` | 0 | — |
| `17` | `80:F6FD` | `80:F770` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `18`, `19`, `1A`, `1C`, `1D` | 34 | `00` × 4, `01` × 9, `02` × 1, `03` × 3, `04` × 2, `05` × 2, `06` × 3, `07` × 4, `08` × 1, `0A` × 3, `0B` × 1, `0C` × 1 |
| `18` | `80:F6FF` | `80:F775` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `17`, `19`, `1A`, `1C`, `1D` | 25 | `00` × 2, `02` × 2, `03` × 3, `04` × 1, `05` × 4, `06` × 1, `07` × 2, `09` × 2, `0A` × 3, `0B` × 1, `0D` × 3, `0E` × 1 |
| `19` | `80:F701` | `80:F77A` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `17`, `18`, `1A`, `1C`, `1D` | 0 | — |
| `1A` | `80:F703` | `80:F77F` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `17`, `18`, `19`, `1C`, `1D` | 15 | `00` × 3, `02` × 2, `03` × 2, `04` × 3, `06` × 2, `07` × 1, `08` × 1, `0D` × 1 |
| `1B` | `80:F705` | `80:F784` | [`39:C073`](../native-code/x3/x3-event-1b.md) | — | 0 | — |
| `1C` | `80:F707` | `80:F789` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `17`, `18`, `19`, `1A`, `1D` | 0 | — |
| `1D` | `80:F709` | `80:F78E` | [`39:BF8D`](../native-code/x3/x3-event-14.md) | `14`, `15`, `16`, `17`, `18`, `19`, `1A`, `1C` | 0 | — |
| `1E` | `80:F70B` | `80:F793` | [`04:E1E5`](../native-code/x3/x3-event-1e.md) | — | 2 | `03` × 2 |
| `1F` | `80:F70D` | `80:F798` | [`3D:F800`](../native-code/x3/x3-event-1f.md) | — | 0 | — |
| `20` | `80:F70F` | `80:F79D` | [`39:C0CB`](../native-code/x3/x3-event-20.md) | — | 0 | — |
| `21` | `80:F711` | `80:F7A2` | [`3A:FA48`](../native-code/x3/x3-event-21.md) | — | 1 | `0A` × 1 |
| `22` | `80:F713` | `80:F7A7` | RTS | — | 0 | — |
