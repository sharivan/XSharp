# Wire Sponge terrain

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. These are static controller and package findings. World coordinates and update counts are decimal.

## Entry

During loading, `$04:9ABD` masks each camera coordinate with `$1F00` and adds 208 pixels horizontally in the ordinary room, 192 in the rematch. The body initially overlaps the upper row of solid material. At `$04:9BC3` it moves downward by two pixels, then calls `$08:CD5E`. There is no horizontal displacement and no upward movement on this leg. Only the foot probes run, below the ceiling from the first movement update.

| X2 map | Native event | Camera origin | Interior X | Interior Y | First floor probe | Corrected landing |
|---|---|---|---|---|---|---|
| 02 | #107 | (6144,0) | [6160,6384) | [16,192) | Move 82 at Y 164 | (6352,166) |
| 12 | #19 | (768,1024) | [800,992) | [1040,1200) | Move 74 at Y 1172 | (960,1174) |

The camera origins above describe the rooms used in the targeted tests. They do not establish how the rematch teleporter selects its room. In 02 the left wall at Y 112–159 is the closed door, material `$3D`. The surrounding solid tiles and floor are `$3B`.

The landing condition at `$04:9BCB` requires the floor bit and an expired +$33 counter **before** its decrement. On acceptance, the body releases the links, clears both bytes of upward speed and selects script 13. `$04:9BF3` waits for the marker. `$04:9C01` then waits for the owner's end bit without advancing the script. The returning hook compares Y against owner Y minus 41 at `$03:D9BC`. Equality still waits. A larger Y snaps it to its owner and writes `$80` into owner +$0F.

## Geometry and flight

The body descriptors at `$06:C989` and `$06:C993` have identical terrain rows centered on the body with radii (17,25). The linked shape at `$06:C99D` changes the center to (−1,−3) facing left and (+1,−3) facing right, with radii (14,29). All three use inset 4. The seed descriptor at `$06:DF3D` uses radii (4,4), inset 2. Its motion at `$03:DAAA` integrates before clamping the stored fall speed to eight pixels and then resolving contacts.

`$08:CE4C` first compares integer X and tests the leading side at the center, upper inset and lower inset. `$08:CD8D` then samples the corrected X, left edge and right edge. For a subpixel movement that preserves integer Y, the stored vertical speed selects the vertical direction. The actor retains both fractional bytes through correction. A grounded actor stops one pixel above the floor, a rising actor immediately below the ceiling.

`$08:CDE2` adds four pixels of NPC floor lookahead unless +$2F is nonzero. The jump, throw and climb actions set the byte at `$04:9DF1`, `$04:9EC2` and `$04:A282`. The ordinary falling, rebound and split paths also set it before movement. Recoil restores the standing descriptor but inherits this byte. `$08:D265` clears it on a flat floor. Consequently in the ordinary room the normal body can first detect the floor at Y 163 while the short probe waits for Y 167. Both correct to Y 166. The linked shape stops at Y 48 on the ceiling and Y 165 on the floor.

`X2WireSpongeTerrainTests` covers both packaged rooms, the entry transition and wait, flight, wall and ceiling correction, mirrored offsets and seed sampling order. The body, seed and split callers use the same flat collision service as Flame Stag. These two rooms do not require slope or conveyor behavior.
