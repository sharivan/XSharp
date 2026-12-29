# X2 fortress return rooms

## Recovering the transport destinations

[The stage 12 checkpoint review](../native-code/x2/x2-additional-checkpoints-12.md) identifies ten 31-byte records at $06:ABC8. The packaged level exposes only checkpoint zero. The exporter counted ordinary checkpoint events but missed type 1, ID $40. A single marker with selector 4 previously gave one checkpoint instead of five. It now includes selectors through 4. The extraction rule accepts selectors 1 through 9 only on the original X2 stage 12 directory. An unrelated family, a different stage and an inserted high bit all leave the count unchanged.

| Checkpoint | Destination | Object selector | Tile selector | Palette selector |
| ---: | --- | ---: | ---: | ---: |
| 0 | Entrance | 0 | 0 | 0 |
| 1 | Hub | 0 | 0 | 0 |
| 2 | Morph Moth | 2 | 0 | 1 |
| 3 | Wire Sponge | 3 | 0 | 0 |
| 4 | Bubble Crab | 4 | 0 | 0 |
| 5 | Flame Stag | 5 | 0 | 0 |
| 6 | Magna Centipede | 6 | 0 | 0 |
| 7 | Crystal Snail | 7 | 0 | 0 |
| 8 | Overdrive Ostrich | 8 | 0 | 0 |
| 9 | Wheel Gator | 9 | 0 | 0 |

The compatibility path reads the checkpoint directory through $06:A4C5 and the map palette program through $06:9DD1 during a local build. A digest covers all ten records and the single 16-color edit. The generated resource stays under the intermediate build path. The loader uses this data only for the recognized original one-checkpoint package with the matching first native record, native controllers enabled, a single resource state and the complete set of selector events. An explicit checkpoint list, a different package or a build without that local resource retains its own data.

The hub and entrance share the same graphics state. The Moth palette follows the stage-relative request at $00:B1A8. It changes one map row in both planes and preserves the transparent first entry. The view uses the existing tilemaps. Changing the room does not rewrite the source archive.

## Checks

`X2RematchRoomTests` covers the three reachable exporter examples, six neighboring controls, five unrelated or edited packages and a local source comparison. The comparison tests the ten positions, camera bounds, starting and forced background coordinates, scroll byte, teleport collision delay, all graphics selectors and the map palette digests. It also checks a reload from the second palette and confirms that the original checkpoint list and map colors have not changed. The [two-pad controller measurements](linux-x2-rematch.md) provide independent evidence for the entrance, hub and Bubble Crab coordinates.

This verifies checkpoint data and resource selection. It leaves live transport timing, encounters, the all-clear sequence and rendered order to separate tests.
