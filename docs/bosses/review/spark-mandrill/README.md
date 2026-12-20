# Spark Mandrill in the LevelSandbox

The optional X1 module registers event `31` for the power plant and the
fortress rematch. Both use the same body and animation data. The
[room records](../../encounters/X1-SparkMandrill.md) identify the door,
load set and gate. The [control review](../X1-SparkMandrill.md) records
the source dispatch and marker order. Addresses refer to X1 USA v1.0.
The [symbol catalog](../../../../MegaEDXCore/Research/mmx1-spark-mandrill.json)
pins the byte ranges by hash for HunterBaseStudio.

## Checkpoint and room ownership

At checkpoint 2 in 06 the strict X1 beam starts at (7296,768) with an
eight-update delay. At Y=824 the old foot at 840 still overlaps the slab
but the next sample at 848 is clear. The old sweep stopped the beam inside
the slab. The latched teleport path now uses the same solid-to-empty step
as the delayed X2 descent. The test walks from (7296,879) to the real door.
See the [X1 teleport study](../../../x1-checkpoint-spawn.md).

In 11 the test starts from checkpoint 2 and places X on the last approach
to the door. It does not test the preceding shaft. On closing, the door
dispatches to an active rematch at the destination before scheduling the
stage boss. The room at (1280,512) takes the slot temporarily. The defeat
path restores D-Rex, requests track 1C and lets the gate extend the right
limit to 1792. The same music return helper defaults to 1A for Kuwanger.

## Art and tests

The load records at $86:B386 and $86:B06D match. Rebuild the indexed sheet
and C# data from the reviewed local image with
`dotnet run --project EnemyExtractor -- --rom <image> --x1-mandrill-art --output <directory>`.
The assembly has 31 poses, with 25 and 27 sharing an OAM list. The animation
set has 19 selectors. Source-backed tests compare both loads, palettes,
script bytes, decoded pixels, contact descriptors and weapon damage.
The offline check covers 512 advances per selector, including flags and
remaining duration.

`tools/Test-Regressions.ps1` runs `--mandrill` on both packaged levels at
checkpoint 2. These are engine updates relative to the first locked tick.

| Event | Update |
| --- | ---: |
| Admission, 59 left | 0 |
| Reveal | 59 |
| Landing | 238 |
| Full meter in these runs | 397 |
| First decision | 427 |
| First discharge marker with seed 0 | 438 |

The odd-frame fill can shift by one tick. Restoring the full meter with
seeds 1, 2 and 3 exercises the climb and drop, running fist hitting the
wall and leap. Another save checks 40 updates with both sparks active.
A weapon probe exercises the ice column, immunity, thaw and lethal column.
These checks do not measure the flight of a player-fired Shotgun Ice.

## Open comparisons

The regression records XSharp behavior against the static control and
tables. It does not certify a frame-matched original movie. Compare the
brightness blend, spark and ice colors, wall-stagger eligibility, slot
contention with unrelated actors and the audio mix on original footage.
The smoke checks cue requests with playback muted. Full traversal of the
fortress and campaign rewards remain separate tests.
