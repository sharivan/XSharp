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

These terrain clips are automated original-game references, not proof of an
autonomous replay of the entire scene. A full production-host run of this movie
took enemy damage at frame 3 because the diagnostic imports only player state,
not the original actor pools. It cannot validate the full movie's trajectory
until that initializer limitation is addressed. Actor mismatches are not hidden
by forcing the player's motion or declaring the whole movie faithful.
