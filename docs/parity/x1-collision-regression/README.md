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

These terrain clips are automated original-game references, not proof of an
autonomous replay of the entire scene. A full production-host run of this movie
took enemy damage at frame 3 because the diagnostic imports only player state,
not the original actor pools. It cannot validate the full movie's trajectory
until that initializer limitation is addressed. Actor mismatches are not hidden
by forcing the player's motion or declaring the whole movie faithful.
