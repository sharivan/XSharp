# Morph Moth terrain and opening roof

The source is X2 USA `637079014421563283CDED6AEAA0604597B2E33C`. Dollar-prefixed values are hexadecimal. Positions are integer world pixels except where fractions are shown.

## Room geometry

| Package | Event 3B | Ceiling row | Roof divider | Floor | Open horizontal interval |
|---|---|---|---|---|---|
| 01 | #158 at ($1480,$710) | $600 | $700 | $7C0 | [$1410,$14F0) |
| 12 | #22 at ($480,$510) | $410 | $500 | $5C0 | [$410,$4F0) |

Both packages contain a solid $3B divider. After the transformation, the 14 central columns become passable. The side columns remain solid. The entrance on the lower left in 01 uses $3D at Y $790 through $7BF. The rematch room has a solid left wall.

### Roof writes

`$03:B16C` handles eight pairs. Each step processes the left side first, then the right. The first two centers at `$06:D380` are ($1478,$708) and ($1488,$708) for 01. The rematch samples ($478,$508) and ($488,$508). Each subsequent pair moves 16 pixels farther from the center.

`$06:D360` selects commands for each side. At `$2A:A811` the game reads the stage-relative table offset from `$04:DE24 + 2 × stage`, adds twice the selector and fetches a bank $04 command pointer. The selected records start with $01 $85 and carry a relative offset at +6 to two map IDs. Each command writes one map at the sample point and one 16 pixels below it.

| Package | Step | Left map IDs | Right map IDs |
|---|---|---|---|
| 01 | 0 | $049, $049 | $000, $000 |
| 01 | 1 | $048, $048 | $000, $000 |
| 01 | 2–6 | $000, $000 | $000, $000 |
| 01 | 7 | $285, $2AF | $161, $162 |
| 12 | 0–6 | $000, $000 | $000, $000 |
| 12 | 7 | $10D, $10E | $0EF, $10F |

`OpenRoofPair` emits room-local writes so shared scene and block definitions stay intact. The original sample points use the tile center on both axes. The host applies its world offset at the layout boundary.

## Terrain records

The second half of each [body record](Contact.md) supplies the offset, radii and side inset. The cocoon center is (0, −8 − shape). Its vertical radius is 8 + shape, so the origin is at the feet. The horizontal radius normally equals 10 + shape. At index six the ROM uses 18 instead of 16. All cocoon side probes use inset 4.

| Adult index | Center facing left | Radii | Inset |
|---|---|---|---|
| 0 | (0,7) | (26,22) | 8 |
| 1 | (0,8) | (26,16) | 8 |
| 2 | (0,16) | (26,42) | 8 |
| 3 | (−4,2) | (14,31) | 8 |

`$08:CD5E` resolves the leading horizontal edge before the vertical probes. The normal cocoon probes four pixels ahead of the feet. The adult sets +$2F at `$29:88FF` before each combat update to suppress that lookahead. Landing clears the byte. Position corrections preserve the fractional bytes. On a sweep wall impact `$29:8A90` calls `$08:CB5C` at corrected (X,Y + 48). It compares the full material byte to $33 before deciding whether a random draw is needed.

`X2MorphMothTerrainTests` reads both packages and simulates local edits. The zero-release case starts 80 pixels above the floor after lowering, falls for 25 updates and lands at floor − 1 + 0.25. The adult death shape stops at floor − 34. The optional `XSHARP_TEST_ROM_X2` test walks both native command tables and compares all 64 writes. This is a controller scenario with scripted hit, thread and animation inputs. Full scene playback remains to be validated.
