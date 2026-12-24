# Ray Splasher in X3

Use the [weapon test settings](../../player-weapon-testing.md) to try either
shot in LevelSandbox. The controller is registered only with the X3 package.
The table addresses below refer to the supplied USA image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`.

## Controller and energy

| Addresses | Behavior |
| --- | --- |
| $04:A412, $04:A4CA, $06:B385 | One emitter at a time. Each ray needs a separate free X3 weapon record. |
| $04:A55A, $06:B35C, $06:B372 | Debit 256 units on fire and an additional 384 for the charged release before armor discounts. The child records do not consume ammunition. |
| $00:F82B, $01:A18B, $01:8C24 | Normal emitter $0B follows the current arm socket. Cue $43, pose selector 10, duration 60. A lost socket ends the burst. |
| $01:A210, $06:B9C8 | Emit every eight updates starting at 8 and ending at 56. Read the angle before incrementing the pattern index. Reverse the heading by 16 steps when facing left. |
| $04:A600, $04:A7F5, $04:A26B | Charged action 4 selects state $70. Select the throw by footing. Bit 6 of the player script releases the orb before the animation ends. |
| $00:F858, $01:B7B6, $01:8C7C | Charged emitter $14 uses a 16 by 8 half-extent. Release at 36 updates on the ground or 25 in the air. X3 arms raise the launch origin by eight pixels. |
| $01:B83C, $02:D7C2 | Start at 768 subpixels upward and subtract 32 before each integration. Stop after 24 updates at a rise of 34.5 pixels. |
| $01:B858, $01:B8E0, $06:B9D0 | Fire 22 rays at 8-update intervals during a 180-update hover. Increment before reading the absolute direction. Neither pattern advances if allocation fails. |
| $00:F880, $01:A243, $06:E18E | Both emitters create actor $1C. Multiply the two signed components by eight and convert upward velocity to screen coordinates. The ray travels through terrain. |
| $01:A34B, $01:A369, $01:8578, $06:B7DA | Trail records sample the last two positions before the latest write. After impact or retirement, invalid samples flush the trail before the slot is freed. |
| $01:B890, $02:D9A8, $02:FD23 | Four particles at the center and two caps at X offsets of −8 and +8 use the same motion service as Frost Shield fragments. |

## Presentation and verification

The build reads the $48 selection request via $06:97F5. The transfer at
$06:99F3 loads 1,536 bytes from $2C:BF20 at VRAM word $6300. The 32 poses
of assembly $0D need no per-pose transfers. The palette is $4A at $0C:B020.
The weapon and throw scripts are at $3F:8982 and $3F:D26A respectively.

Ground throw images 37 and 38 extend past Y = −32. Their 64 by 64 textures
use origin (32, 40), keeping every cannon pixel at its original world
coordinate. The five layers of each cast pose are checked against an
independent planar decode. The graphic checks include the existing Triad
Thunder poses shared with this throw.

`RaySplasherTests` compares the package against the original data and tests
the marker boundaries, poses and directions. LevelSmoke `--ray-splasher`
exercises X3/01 checkpoint 0 with and without `--original-object-slots`.
The scenarios cover player input, arm and trail timing, allocation failure,
the two launch conditions, the full hover, reflection and ammo. Restoring a
save one update before the standing release must reproduce the original
launch coordinates, with and without the native slot limit.

`RaySplasherInterruptionTests` covers boarding a vehicle and yielding player
control to an encounter. The arm stops at either boundary of the first
emission (ticks 7 and 8) and the aerial throw (24 and 25). A released orb
continues upward. An emitted ray keeps its reservation. The interruption
does not debit ammunition again. These checks exercise XSharp ownership
and slot lifetimes with a synthetic driver.

This is a static source review and headless simulation. Whole-movie parity
remains unverified, including native interrupts during recovery, slot ordering
on simultaneous receiver hits, effect flicker and mixed-game armor rendering.
