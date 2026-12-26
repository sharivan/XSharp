# Map palette history across stage markers

At Blast Hornet's X = 2944 marker, returning to X = 2943 requests selector 1.
Its list replaces rows 5 and 7. It leaves the other six rows in place.
Starting from selector 2, those two writes reproduce their incoming values.
Binding the complete snapshot for selector 1 instead would change 30 map
entries. The same issue occurs on both axes across all three games.

The [directed cases and selector records](crossings.json) come from the
[local ROM and package reader](../../../tools/levels/stage_palette_writes.py).
The [generated C# table](../../../XSharp/Engine/IO/StagePaletteWriteMasks.Generated.cs)
contains the revision identifiers and one eight-bit row mask per supported key.
Bit zero selects entries 0 through 15. Bit seven selects entries 112 through 127.

| Game | Packaged selector keys | Placed markers | Directed cases | Complete snapshots that differ | Differing entries |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 56 | 31 | 78 | 11 | 201 |
| X2 | 58 | 58 | 116 | 18 | 761 |
| X3 | 60 | 49 | 98 | 12 | 218 |

The evidence at revision `6f01a924`, under `docs/parity/native-stage-palettes`,
records CPU dispatch on the three USA revisions. A separate data walk matched
its event addresses, destinations and selector choices in both directions,
all 174 packaged selector words and ordered transfers, and all 41 differing
cases' incoming, native and package digests. The remaining 251 crossings
serve as controls. X1 includes both inventory states where applicable.

## Engine and editor

The [shared selector lookup](../../../XSharp/Engine/IO/StagePaletteWrites.cs)
requires native events, enabled controllers, the matching game and stage ID,
a recognized source revision and a known selector. Other maps continue to
load complete resources. Initial checkpoint loads start with a fresh snapshot.
During traversal an object or background tile change retains the current map
colors. A palette event updates only the selected rows, including a second
request for the same selector. A held animation waits for its next write.

The editor camera applies the markers in crossing order. Its preview owns
the retained colors for each layer. Moving the camera or resetting the
preview never writes them into the project's palette assets. The preview
uses the editor's inventory defaults. Test the X1 inventory-dependent
branches in the engine. The editor self-test walks the [Hornet transition](../../levels/x3-hornet-first-room.md)
in both directions and checks two selectors in one move, tile-only changes,
reset, and the native-controller opt-out.

In X1 the backdrop is independent of the transparent first entry of each
tile palette. [The backdrop reader](../../../tools/levels/x1_stage_backdrops.py)
checks the original CGRAM zero value for each packaged stage and selector.
Storm Eagle uses `$7ECB` (RGB 88, 176, 248 in this renderer).

## CPU paths and table layout

[Type 2 placements](../native-placements/README.md) use ID `$17` for player X
and `$1A` for player Y. The handler remembers the side on admission. A negative
difference selects the high parameter nibble on a crossing. Returning to
equality selects the low nibble. Staying on the same side makes no request.
The store occurs even when the requested selector equals the current one.

| Game | Selector store | List service | Directory | Source bank | Row store | Pending word increment |
| --- | --- | --- | --- | --- | --- | --- |
| [X1](../native-code/x1/x1-event-15.md) | `83:FE3C` → `$1F0A` | [`80:B4FD`](../native-code/x1/x1-service-80b4f3.md) | `86:A260` | `$85` | `80:B56D` | `80:B57F` |
| [X2](../native-code/x2/x2-event-15.md) | `01:FDEC` → `$1F1A` | [`00:B1B2`](../native-code/x2/x2-dynamic-trigger.md) | `06:9DD1` | `$05` | `00:B224` | `00:B236` |
| [X3](../native-code/x3/x3-event-14.md) | `39:C05A` → `$1F1A` | `00:B684` | `06:A172` | `$0C` | `00:B6F6` | `00:B708` |

The X1 stage 04 test at `80:B51E` inspects bit 14 of the Shotgun Ice
word `$1F95`. Stage 06 tests the same bit of Storm Tornado at `$1F8F`
via `80:B512`. A set bit adds ten bytes, or five selector words.
X2 at `00:B1B7` and X3 at `00:B689` branch past the inventory code.

The following annotated operations summarize the X3 service. Addresses
refer to the headerless image on the CPU bus. Both offsets are relative to
the same directory. The stage array and the selector array contain words.

```text
00:B687–B689   clear extra displacement and branch directly to B6B1
00:B6B1–B6BB   selectorBytes = 2 * byte[$1F1A]
00:B6BD–B6C5   stageOffset = word[06:A172 + 2 * byte[$1FAE]]
00:B6C8–B6CF   cursor = 06:A172 + word[06:A172 + stageOffset + selectorBytes]
00:B6D0–B6D6   source = word[cursor]    exit on $FFFF before reading a destination
00:B6D8–B6E6   X = 2 * byte[cursor + 2]    source bank is $0C
00:B6EC–B6FF   copy 16 words in order from source to $0300 + X
00:B701–B706   restore the list position, advance by three bytes and repeat
00:B708        increment the 16-bit word at $00A1, including for empty lists
```

The selector words for X3 stage 04 selector 7 and stage 05 selector 1
share `06:A1D4`. The list at `06:A387` writes row 7. A stage's next
directory offset cannot safely bound its selectors. The table uses the
keys present in the published resource indices. Unknown selectors fail
lookup. Empty lists at X1 stage `$0C` selector 0 and X2 stage `$06`
selector 0 succeed with row mask zero.

X2 stage `$0B` selector 2 reads `06:9E5D` and selects `06:A11F`.
The destinations are rows 2, 4, 6, 2 and 3, in that order.
The second row-2 transfer from `05:E934` supersedes `05:FB2E`.
Before emitting a mask the reader applies the ordered transfers and checks
each final written row against its packaged value. It checks both layers
and every object/background binding, including X1 variants. This is why
the runtime can use the requested package for the selected rows.

## Reproduction

Start each independent case with its incoming package selection. Use the
listed object and background indices, keep the other coordinate fixed,
arm the marker on the incoming side and move by one pixel. For a sequence
of crossings keep the previous result as the live palette. A direct stage
load can have a different history.

| Case | Event | Move | Selectors | Written rows | First retained word that differs |
| --- | --- | --- | --- | --- | --- |
| `X1-06-004-F0` | `85:94F4` | X 415 → 416 | 0 → 4 | 7 | `7E:0344` |
| `X2-03-013-R0` | `29:DE65` | Y 960 → 959 | 9 → 8 | 1, 3 | `7E:0382` |
| `X3-01-046-R0` | `3C:D2BA` | X 2944 → 2943 | 2 → 1 | 5, 7 | `7E:0382` |

In the third case Y stays at 1408. Selector 1 reads `06:A1A4` and runs
`06:A273`. The forward control reads `06:A1A6` and runs `06:A27B`,
writing rows 1 through 7. The [checkpoint marker](../native-code/x3/x3-event-0b.md)
and [palette animation conditions](../native-code/x3/x3-map-animation.md)
are separate mechanisms at this location.

Use supported local ROMs under `XSharp/Assets/ROMs` or supply
`XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`.
Run from the repository root. Add `--write` to the first command to
regenerate both outputs. The second command checks the recorded cases
and source table without a ROM and replays the data walk for each
available revision.

```powershell
python -B tools/levels/stage_palette_writes.py
python -B -m unittest discover -s tools/levels -p test_stage_palette_writes.py
```

Each digest covers 128 little-endian packed RGBA words after projecting
the 15-bit colors to the map format, with transparent zero at each row's
first index. The cases isolate the selected map writes. They do not
measure backdrop color, sprite palettes, live animation phase, NMI
timing, water blending, final pixels or whole-scene parity.
