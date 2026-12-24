# Flame Mammoth in the LevelSandbox

The optional X1 module handles event 0C in the factory and the last Maverick
room in stage 11. Both the numeric event and the editor alias use the registry.
The [controller review](../X1-FlameMammoth.md) and the
[encounter notes](../../encounters/X1-FlameMammoth.md) describe the original
state machine. The [Studio catalog](../../../../MegaEDXCore/Research/mmx1-flame-mammoth.json)
records the addresses, lengths and source hashes.

## Source and graphics

The two records starting at $86:B615 recur at $86:B0D7. Graphics 01 and 05
use palette rows 015A and 015E. Assembly 06 provides the body, the detachable
trunk, the oil and the fire shot. The burning puddle switches to assembly 0C.
The latter runs selector 2 then 0. Its runtime sheet contains poses 0–5
and 10–12 with explicit native indices. The earlier claim that pose 7
referenced an unavailable tile was incorrect. At $86:F33A the three OBJ
transfers write slots 00–1F, 20–2E and 30–3E. Slot 2F remains unwritten.
The last source tile thus reaches slot 3E. Using consecutive indices instead
shifted the bottom tiles of active poses 0, 4, 11 and 12. The static layout
test covers all 13 poses, including those outside the two active scripts.
See the [OBJ transfer review](../X1-LaunchOctopus.md#static-obj-transfers).
Tests walk
all 25 combat selectors of assembly 06 and both used selectors of assembly 0C
for 512 ticks each. They compare pose, marker bits and remaining time.

Regenerate the sheets, cut tables, scripts, palettes and belt strips with
`dotnet run --project EnemyExtractor -- --rom <image> --x1-mammoth-art --output <directory>`.
Use X1 USA v1.0. Place the PNGs in the X1 boss asset folder and the generated
C# files in its Controllers folder. The runtime uses only packaged resources.
Set `XSHARP_TEST_ROM_X1` to run the additional source checks.

## Floor and approach

The door initially locks one screen. $81:E7DE requests action $1E.
The landing code at $81:8B4D settles X on the moving floor. Its first
half-pixel push is on the landing tick. $81:E804 gives control back and
$87:91F3 calls $84:9FE6 to request another wait when the trunk is allocated.
X stays in the standing sequence with the saved controller velocities.
Neither holding Right nor attempting a jump advances this approach.

The body waits 60 ticks and enters 64 pixels to the right of its event.
$80:D267 dispatches actors before $80:D27E runs collision. At $87:9287
the unsigned integer difference between boss X and player X drops below
128. Incrementing $0C0C suppresses the $81:9D5D floor pass on that same
tick. Selector 12 takes 21 ticks to reach its marker. Filling 32 HP on odd
ticks takes 63 ticks. The same timer then counts back down to zero.
$87:92EA enables the belt on the release tick. In custom rooms without
a working rightward belt, the player can approach manually.

At $87:924C the requested right bound grows by 112. $1E74/76 capture
integer player X minus camera left before the belt moves X. This gives
91 on the factory route. $80:D28A runs the camera, with a horizontal step
limit at $80:DE94 and the current bounds at $80:E0F4. $80:E20B updates
the effective limit for the next tick. $80:E220 uses the focus window
from offset minus two through offset. At full HP, $87:92C4 restores
the center and limits travel to two pixels per update. The release at
$87:92ED restores the eight-pixel step.

$84:8000 indexes the stage directory at $84:B8A2. Command AA writes 21
foreground maps starting 16 pixels inside the arena at Y=704. Each command
holds its own relative data offset. The strips change both graphics and
collision. The factory also stops the belt on defeat.

| Room | Right, material 38 | Left, material 37 | Stop, material 3B |
| --- | --- | --- | --- |
| Factory | $84:C0D0 | $84:C0D9 | $84:C0E2 |
| Fortress | $84:B99A | $84:B9A3 | — |

$84:98FA and $84:9908 apply a signed half pixel after floor correction and
check the side again. The encounter uses the shared enemy terrain resolver
for the body and projectiles. The grounded player receives the matching
horizontal displacement. The reversal cue A1 precedes the strip swap by 60
updates. On landing the 75-tick vertical shake and the 30-tick stun window
have separate clocks.

## Regressions and limits

Run `--mammoth` in XSharp.LevelSmoke on X1/04 checkpoint 2 or X1/11
checkpoint 0. The factory test starts at the checkpoint. The fortress test
places X on the approach to the real door. The test branches from saved
states to exercise different decisions. It controls the random seed, tests
a player-fired buster, restores a moving oil puddle, places a fire shot at
the puddle to test ignition, and supplies the weapon columns for the three
cuts and lethal hit. The first landing locks grounded X for 30 ticks.
The test replays that jump with GodMode and requires uninterrupted control.
The rematch must return the dormant D-Rex slot and
allow the clear gate to extend the right bound to 4352.

The packaged tests reach these updates relative to admission. Reversal,
oil and fire branch independently from the same decision state.

| Event | Factory | Fortress |
| --- | ---: | ---: |
| Body enters beyond the right edge | 60 | 60 |
| Belt movement stops | 287 | 285 |
| Full gauge | 371 | 369 |
| Control returns | 434 | 432 |
| Landing | 510 | 508 |
| First decision checkpoint | 579 | 577 |
| Fire branch launches | 601 | 599 |
| Reversal branch requests A1 | 602 | 600 |
| Oil branch splashes | 655 | 653 |
| Reversal branch swaps the maps | 662 | 660 |

### Factory reference

Two muted Snes9x runs on X1 USA 1.0 (SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`) produced identical memory
logs per input branch. Stage Select used the intro-clear flag, then
selected stage 4 by input. The probe set checkpoint 2, requested a death
and let the game respawn X. From that state it held Right to the door
and tried neutral, Right or Left with alternating Jump at admission.
This is an assisted logic probe. It did not sample graphics.

Count completed gameplay updates from the first complete admission sample
(i331, X 7742.375, Y 687). Partial updates during lag do not count again.
The distance gate closes at i618 (X 7885.375, boss X 8012.5). HP reaches
32 at i702. The release starts at i765 and finishes at i771 with X at
7885.875. The three input branches first differ at i772. The packaged
factory test checks the camera and the standing sequence throughout the
wait, and repeats the approach with Right held. The later contact and
recoil trajectory and the fortress route lack the same reference coverage.

These tests observe sound requests with muted output. Full movie parity,
pixel and audio comparisons, general player conveyor behavior outside these
rooms, exact stun pose, natural ignition frequency, crowded projectile pools
and the route through the preceding fortress rooms still need validation.
