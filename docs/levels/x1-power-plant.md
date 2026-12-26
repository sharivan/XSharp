# X1 Spark Mandrill power plant

The X1 USA image used for this review has SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Addresses below are SNES
addresses. No external recordings are required to regenerate this map.

## Selecting a route

Use F8 in LevelSandbox and choose X1 stage 06. The ordinary row keeps
the electricity on. The Storm Eagle defeated row disables the electric
discharges and changes the lighting in both corridors. The selector
overrides the test of bit 6 in $1F90 locally. Loading the map in automatic
mode uses ownership of Storm Tornado, even if ammunition is empty.

## Discharges

$80:F5B0 dispatches type 2 events through $80:F691 ($1F) to $87:FCE7.
The nine placements form a grid at X 498, 818, 1138 and Y 678, 806, 934.
The exporter emits an `env_electric_discharge` for each placement. It
decodes the direction and period into properties. All nine travel left
on a 64-update interval. The first countdown starts at one. If the
$82:8321 allocation fails at zero, the byte rolls over on the next
decrement. The source gets another attempt 256 updates later. Leaving
the camera band retires the emitter independently of existing shots.

The $45 actor at $87:BBBE delays movement for 64 updates, then moves
three pixels per update and retires at a distance of at least 320 pixels.
The contact box at $86:D22F has half extents 11 and 12. A successful
one-point hit on X consumes the arc. The optional original slot model
uses separate pools for the source ($1D08) and the moving actor ($0E68).
Only the integer coordinates are replaced when reusing an actor slot.

$AF:D899 cycles through frames 0, 0, 1, 2, 2, 1 during both the delay
and movement. $86:B30D and $86:B320 identify graphics $73 and palette
$014E. The X1 asset build reads the original compressed tiles, palette
and three part lists from the supplied image. The tests check the
binary payload and each composed frame relative to its origin.

## Lighting

$80:F69B dispatches type 2 event $21 to $87:FDC7. The camera can admit
a marker at (304, 895) or (3598, 939). The second is a fallback when
the first controller is absent. The exported `env_power_plant_light`
markers share a circuit so either entry can manage both areas. The
controller allocates effect $3A in the small-effect pool when X enters
an active range. Each range below includes its left edge and excludes
its right edge. The inner thresholds come from $86:E40A.

| Effect origin | Active X | Powered dark X | Outage dark X |
| --- | --- | --- | --- |
| (325, 1015) | 304–2867 | 1256–2561 | 515–2561 |
| (3584, 937) | 3452–7138 | 6199–6912 | 3743–6912 |

$87:F5FF programs $2131 with $AF. The renderer subtracts the same
five-bit intensity from each color channel of the tile layers while
keeping sprite and HUD colors unchanged. The ramp advances every other
update. Its last upward step changes state without writing a new color,
so counter limits 23 and 31 display levels 22 and 30. During an outage
the effect holds for 96 updates at either end of the cycle and brightens
to 15 between peaks. Leaving the inner range permits recovery to zero.
$87:F785 clears the effect on death.

### Timing of the color window

The NMI at `$80:8270/8277/827E` publishes the previous fixed color.
The HDMA window pairs also describe the previous actor update. Opening
the gate is different. The direct write to `$2130` at `$87:A749`
can expose both pairs immediately, while `$87:A970` clears the shadow
on exit. The final pair survives the update that removes its owner.

The live register and layer controls in `da44bd2a` distinguish the
displayed rows from the CPU buffers. At update 2718, row 56 begins at
102 while the next buffer already begins at 96. At 2758 the last lit
range still covers x=0 through 39 on row 42. `HotarionDisplayTimingTests`
checks these cases, repeated drawing, save and resume, and a second
window sharing the gate. The stored masks are unscaled so resizing
does not require advancing the actors.

## Regression boundary

Use `python tools/levels/regenerate_levels.py --game X1 --stage 6 --check`
to compare the generated package, catalog and editable project. The
managed tests cover the two route definitions, controller timing, slot
failure, subpixels, reference bytes and image composition. The selector
smoke uses actual map entities and advances the game with a controlled
camera. [Thunder Slimer](../bosses/encounters/X1-ThunderSlimer.md)
covers the power-dependent branch at $84:B110, the bolt offset and
the two room seals. Complete PPU window behavior and full movie parity
remain unverified.
