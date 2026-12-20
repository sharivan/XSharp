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

The door initially locks one screen. The body waits for a trunk slot and
counts down 60 ticks. At $87:924C the right bound grows by 112 and the boss
moves 64 pixels to the right of its event. X can walk in until the unsigned
horizontal distance is under 128. Selector 12 takes 21 ticks to reach its
marker. Filling 32 HP on odd ticks takes 63 ticks. The same timer then
counts back down to zero. The first jump follows the handoff.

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

Both rooms reach the following updates relative to admission. Reversal,
oil and fire branch independently from the same decision state.

| Event | Update |
| --- | ---: |
| Body enters beyond the right edge | 60 |
| Approach locks X on this route | 153 |
| Full gauge | 237 |
| Control returns | 300 |
| Landing | 376 |
| First decision checkpoint | 445 |
| Fire branch launches | 467 |
| Reversal branch requests A1 | 468 |
| Oil branch splashes | 521 |
| Reversal branch swaps the maps | 528 |

These tests observe sound requests with muted output. Full movie parity,
pixel and audio comparisons, general player conveyor behavior outside these
rooms, exact stun pose, natural ignition frequency, crowded projectile pools
and the route through the preceding fortress rooms still need validation.
