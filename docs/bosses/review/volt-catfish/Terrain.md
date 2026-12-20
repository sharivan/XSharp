# Volt Catfish terrain and pull

Static review of the supplied X3 USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. See the
[body review](../X3-VoltCatfish.md) and [encounter notes](../../encounters/X3-VoltCatfish.md).

## Terrain descriptors

The last five bytes of each descriptor give the terrain center offsets,
horizontal and vertical radii and the side sample inset.

| Selection | Descriptor | Bytes at +5 | Users |
| --- | --- | --- | --- |
| `$13:EB30` | `$06:ECF2` | `00 00 18 18 00` | Body, including dash |
| `$08:AEFD` | `$06:EFF7` | `00 00 06 06 04` | Single shot and both outbound volleys |

`$04:C0F7` probes the leading side before the vertical axis. The side
samples include the body center and both extremes at Y ±24. The shot
samples use Y and Y ±2. Corrections preserve subpixels. Both flags can
survive a corner collision. The ordinary jump gives floor contact priority
over a side hit at `$13:ED3D`.

`X3FlatTerrain` handles the flat tiles in these rooms. In the normal
arena mode, the downward probe looks four pixels beyond the foot unless
`$2F` is set. The jump and charge jump set it at `$13:ED21` and
`$13:EF21`. The dash at `$13:F02A` advances X alone. The single shot
checks the sides then, on subsequent vertical updates, the ceiling.
Volley return at `$08:B092` uses owner proximity without a terrain call.
The finisher, pulse and charge pair also skip the probe.

## Packaged foreground

`X3VoltCatfishTerrainTests` reads the foreground collision maps in the
LevelSandbox X3 packages. Coordinates here are stage pixels. Each side
column lists the first occupied pixel approached from inside the arena.

| Package | Left | Right | Floor | Resting body Y | Center ceiling bottom (inclusive) |
| --- | ---: | ---: | ---: | ---: | ---: |
| `05.xlevel` | 3343 | 3568 | 2992 | 2967 | 2847 |
| `12.xlevel` | 3087 | 3312 | 1216 | 1191 | 1055 |

The stage entrance at resting body height is a door (`$3D`). The rematch
has a solid tile (`$3B`) there. Drop tests use camera inputs at the
respective scene origins. They check the controller transition on those
inputs independently of live camera tracking.

## Player displacement

At `$13:EE8C`, either side bit in `$0A03 & 3` prevents movement.
The player and boss X comparison uses low bytes. The controller supplies
the signed step. Apply it once, wrapping only the low integer byte as
`DEC $09DD` or `INC $09DD` would. The tests cover both wrap directions
and preserve fractional position. They do not establish frame parity
for the engine's player contact flags or the whole encounter.
