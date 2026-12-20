# Tunnel Rhino foreground collision

The supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) dispatches the drop, charge and rush to `$04:C0F7` at `$3F:E726/E898/E997`. Projectile travel uses the same routine at `$08:ACB2/AD26/ADD9`. The controller calls the resolver after its attempted move. All positions below use stage pixels before the host world offset.

| Actor | Descriptor | Center offset | Radii | Side inset |
| --- | --- | --- | --- | --- |
| Body | `$86:EC87` | (0, -3) | (30, 26) | 4 |
| Line and spread 1 | `$86:EFC2` | (0, 0) | (12, 8) | 4 |
| Spread 2 and 3 | `$86:EFB8` | (0, 0) | (8, 8) | 4 |
| Carry | `$86:EFCC` | (0, 0) | (8, 16) | 8 |

The five bytes at descriptor +5 drive `$04:C1E5` and `$04:C126`. The horizontal probe samples the center and the two inset heights. The vertical probe uses corrected X. In these rooms the downward probe looks ahead four pixels. Integer correction preserves fractions and allows simultaneous side and floor flags. The carry branch at `$08:AD2A` tests the floor first, so a corner landing retires the slot without another player move.

| LevelSandbox map | Room origin | First open Y | Floor Y | Body rest Y | Body X limits |
| --- | --- | --- | --- | --- | --- |
| 07 | (5888, 256) | 272 | 448 | 424 | 5934 to 6097 |
| 12 | (3840, 768) | 800 | 960 | 936 | 3886 to 4049 |

Both rooms have open X from +16 through +239. The left edge at body height is a door (`$3D`) on 07 and solid (`$3B`) on 12. From Y -32 the first three-pixel step passing +152 is move 62 (+154). Floor sampling reaches +192 at body Y +165. Move 65 reaches +163 and move 66 reaches +166, corrected to +168.

`X3TunnelRhinoTerrainTests` reads both level packages and exercises entry, contact boundaries, embedded drill velocities, ceiling corrections and carry retirement. These are flat-tile controller tests. They do not validate camera placement, door scheduling or full-scene timing against an emulator.
