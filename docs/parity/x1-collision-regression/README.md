# X1 walking and dash stops against world walls

The user recorded `X Physics Collision Regresion in XSharp.bk2` and identified
walking/dashing animations continuing against walls in XSharpDemo. Demo selects
the strict X1 player profile. The movie has 1149 inputs; its SHA-256 is
`4C4AC7FD9D7BA1C6521A0AA514E1A8F3FEA57D5CC7961E41D7EEE962EB0A4E40`.

`native-frames.csv`, `native-scene.bin.gz` and `native-metadata.json` retain the
consecutive X1 USA Rev1 reference. The embedded movie state requires its original
BSNESv115+ core, which ran muted on the private non-input desktop. No memory
editing or substituted input was used. New independent X1 work still uses Snes9x.

`source.json` retains reviewed USA1.0/Rev1 source bytes for the preceding-facing
idle test, blocked-direction helper, dash/post-dash controller and dash hull.
The native dash hull has half-width 9, versus 7 for the ordinary standing hull.
The dash controller consumes preceding side contact before displacement and
requests post-dash without erasing its stored horizontal speed. Idle turning
away from a blocked old facing consumes a request update before pre-walking.

The correction selects the native dash hull and existing original dash-stop
timing in the strict X1 profile. Its turn-away request is gated by original
walking-start timing. Other profile hulls/defaults remain unchanged.

`fixture.json` contains 1150 retained states plus collision geometry extracted
from the imported Kuwanger level, translated by (1024,4352) for headless tests.
Regenerate it with `tools/parity/extract_x1_wall_stop_fixture.py` and the capture,
movie and both supported ROM revisions. No runtime entity gains a native subid.

`XSharp.Tests/X1WallStopRegressionTests.cs` runs two uninterrupted native-input
clips (results 1..605 and 741..833) through production player logic/physics and
checks every X/Y/VX/VY, locomotion state and animation sequence name. Twenty
additional cases exercise walking/dash against left/right walls across legacy,
general X1, strict X1, X2 and X3 profiles. The shared test sprite setup now names
its idle sequence `Stand`, as required by the production animation hook; the
previous `Standing` label could leave the idle animation unset.

## Continuous terrain replay and outgoing images

`X1WallReplayTests` starts with the captured idle state and advances the
terrain fixture for 1,149 inputs, comparing X, Y, both velocity components,
facing, movement state and walking restart counter after each update.
It also exercises separate starts at 740 and 919. When available, the
external movie supplies the inputs for the full run. The check compares
its SHA-256, 8 KiB of initial low memory and every button row with the
retained data. The first input corresponds to row 1. There is no lag
between those rows in this recording.

Two X1 Rev 1 dispatch rules matter here. Dash acceptance at `$81:9793`
can preempt idle. A jump request at `$81:8340` can leave before the
decrement of `+4F` at `$834D` and the new facing at `$8353`. These
explain the restart counter at 791 and the facing at 1042. The other
physics profiles retain their own control order.

A simultaneous button dash and change of direction probes the incoming
side at `$81:9777`. A blocked request leaves idle free to turn. An accepted
request keeps the old signed speed and enters the stop at `$81:9D24`
before moving. The separate direction command at `$81:9761` sets facing
before dispatch. Tests exercise both incoming sides with and without a
wall.

The dash tests also read `$0BBF` at updates 741–856 and 920–1042. On
a request the old image can outlive the state. For example, contact at
796 retains `$38`, then 797–804 show `$36`, including the exit request.
Jump at 852 retains `$37`. A separate firing case from Penguin Fight
(921–924) switches from `$37` to `$3A` on the jump request.

`HorizontalDashPresentationTests` checks the six images against
independent hashes of all five indexed planes per image. The X1 package
uses the existing transfers at `$85:A7D2/A7DC/A7E6` and object lists
from `$8D:8000` for the scripts at `$AF:A4BB/A4D1`. The X1 leg plane
carries the startup spark and part of the torso. The renderer pairs it
with the X1 base or helmet. When X1 supplies the head and X2 or X3
supplies the boots, the renderer draws that game's unarmored body under
the upper layer. A missing set falls back to the shared cells. The calls
and indices are tested in memory. Final composed pixels on each GPU backend, the actors
and the camera are outside these terrain checks.

## Saved wall replay in the production host

The complete regression runner resolves `XSHARP_TEST_X1_WALL_MOVIE` or
the recorded `X Physics Collision Regresion in XSharp.bk2` in the movie
directory. The `x1-wall-production` phase uses `playdemo ... partial` on
the muted X1 strict host. The movie supplies its own start and inputs.
The comparison reads the trace independently. No reference-derived input
holds, state changes or position corrections are enabled.

Before the change, a fresh Mega Tortoise hit X on update 3, taking HP
from 13 to 9. X1's camera scanner at `$00:DC61` leaves admission flags
at `$7E:F800..FFFF`. The first 257 little-endian words locate the
five-byte entries starting at `$FA02`. In this save, placements 22, 25
and 28 have been spent. Their former slot pointers are still present
but those slots are vacant. The loader checks column boundaries, row
heights, status, type, authored position and variant before excluding a
non-respawning enemy. Missing, mismatched or ambiguous placements stay
on the ordinary path. A live owner retains its placement.

The occupied elevator slot `$0E68` points to entry 31 at `$FA9D`.
X1 USA Rev 1 `$87:ADEE` replaces integer coordinate words. The saved
position is (1408, 4480.5) even though the event marker at (1280, 4416)
is above the initial camera band. On update 620 that marker enters the
band. The old host created the elevator then and discarded its half
pixel. The current importer reuses the existing placement before the
first scan and also recognizes the arrived, already announced state
(`$87:AEA2`, subphase 1) in Iceless. Moving lifts still need separate
travel, lock and timer validation.

The regression checks the initial sample and 1,149 inputs, matching
position, velocity, facing, locomotion categories, HP, RNG and both
logical and rendered camera coordinates. It also checks the unique
waiting elevator, its live slot, position and velocity, and the absence
of active or queued Mega Tortoises. All 1,150 states check the three
resource selectors at $1F08 through $1F0A. The saved state starts with
(3, 0, 0), while checkpoint zero would have selected (0, 0, 0).

## Idle blink and outgoing poses

The [walking receipt](../iceless/walking-source.json) records the Rev 1
idle branch at `81:8366`. A zero restart counter keeps the pre-walk
request and reaches the animation tail at `81:956A`. A direct walk
returns at `81:836C`. A prepared jump and support loss also return
before the idle animation advances.

The saved player starts at cursor `A378` with 28 ticks remaining.
At update 115 the last eye-closed cell at `A396` has one tick left.
The pre-walk request at 116 reaches `A399`, image `01`, timer 4.
Pre-walk initializes on 117. Another pre-walk request at 434 advances
from `A381` to `A384` and shows `00`. The direct walk on 934 and jump
on 1042 preserve the preceding idle timer. The controller selects the
outgoing image from the active script, independent of the atlas clock.

The [post-dash receipt](source.json) shows Rev 1 `81:89DA` decrementing
the stop timer and `81:89E0` requesting idle through `81:95D6` at zero.
Updates 804 and 975 still have cursor `A4CC`, image `36` and one tick left.
On 805 and 976 the first idle visit advances `A378` from 80 ticks to 79.
The renderer must not spend an idle tick during the outgoing dash request.

The production replay requires all 1,150 player images or matching
atlas cells. Expected samples include 563 standing, 27 outgoing requests,
32 pre-walk, 381 walking, 104 airborne and 43 dash. The check includes
the cursor and timer while standing and the timers while walking and
airborne. Final rendered pixels, other animation clocks, effects, door
lifetimes and other scene state still require independent checks.
The full-scene registry remains unchanged.
