# Crush Crawfish terrain

Static review of X3 USA SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
See [body actions](../X3-CrushCrawfish.md) and
[encounter placement](../../encounters/X3-CrushCrawfish.md).

## Foreground probes

The five bytes starting at descriptor offset 5 give the X and Y offsets,
X and Y radii and side sample inset. All four descriptors are centered.

| Slot | Descriptor | Bytes at +5 | Side samples relative to center Y | Downward lookahead |
| --- | --- | --- | --- | --- |
| Body | `$06:EC65` | `00 00 22 18 04` | 0, ±20 | 4 |
| Claw | `$06:EF74` | `00 00 16 12 03` | 0, ±15 | 4 |
| Volley | `$06:EF88` | `00 00 08 08 04` | 0, ±4 | 0 |
| Reverse-dash contact | `$06:EF7E` | `00 00 12 12 03` | 0, ±15 | 4 |

`$04:C0F7` calls `$04:C1E5` for the leading side **before** `$04:C126`
for the vertical axis. The center and both horizontal extremes for the
second probe use corrected X. `X3FlatTerrain` preserves fractional
coordinates and both flags at a corner. The body checks player overlap
before terrain on both dashes. It moves only on X during those actions.

The outbound claw probes at `$08:A889`. The returning claw skips terrain.
The volley sets `$2F` at initialization and probes while its contact
counter is nonzero at `$08:A946`. The horizontal carry decrements the low
byte of previous X before the initial probe at `$08:AA11`, selecting the
right edge without moving. Later carry probes follow horizontal movement.

## Packaged rooms

`X3CrushCrawfishTerrainTests` uses the foreground in each LevelSandbox
package. Coordinates are stage pixels. The side columns give the first
occupied pixel approached from inside the room.

| Package | Scene | Event index and position | Camera input | Left | Right | Open space starts at Y | Floor Y |
| --- | ---: | --- | --- | ---: | ---: | ---: | ---: |
| `06.xlevel` | 174 | 127 (6176, 1664) | (6144, 1536) | 6159 | 6384 | 1552 | 1728 |
| `12.xlevel` | 75 | 63 (2944, 1152) | (2816, 1024) | 2831 | 3056 | 1056 | 1216 |

Stage 06 door event 125 is at (6136, 1639). The left wall is a door
(`$3D`) from Y 1616 through 1663, then solid (`$3B`) at body height.
The rematch entrance is solid. The tests supply the camera origins and
check facing from the event position before camera-relative placement.

In both rooms, the descent starts at camera Y − 32. The first eligible
probe is move 62, after crossing camera Y + 152. Move 65 reaches local
Y 163 and samples Y 191. Move 66 reaches Y 166 and samples Y 194,
correcting the body to Y 167. This leaves the stored downward speed of
three intact. These checks cover flat geometry and controller inputs.
Live camera tracking, dynamic door edits and whole-fight timing remain
outside this fixture.
