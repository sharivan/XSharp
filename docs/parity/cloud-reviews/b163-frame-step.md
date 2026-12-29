# B163 · Why holding the frame-step key does not resume play

**The active binding consumes the key before the legacy hold timer.**
The XSharp control advances once per press, even with polls more
than 1,100 ms apart. The one-second test in `HandleInput` works in
a separate control that removes the binding entry entirely. Changing
that timeout alone leaves the default path unchanged.

## The two host paths

The [input test](../../../tools/parity/test_host_frame_step.py)
uses `LadderGapPhysicsTests` with a mock physical keyboard, a
switchable focus result and the real console. Each case starts with
a fresh host. Toggle frame advance using Pause and release it before
testing the next action. Observe `nextFrame` from `HandleInput`,
the `consoleStep` request and the private pause and legacy key
fields. Consume the request as [OnFrame](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/BaseEngine.cs#L2399-L2422)
does before its next input poll.

1. [DebugBindings](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/Console/DebugBindings.cs#L46)
   binds Backslash to `host_framestep`. [Polling](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/Console/EngineConsole.cs#L679-L698)
   samples each binding and flushes commands before testing legacy keys.
2. [DeveloperConsole.KeyState](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Console/DeveloperConsole.cs#L379-L405)
   enqueues the command on the first down transition. Further down
   polls find the name in `heldBindings`. This command has no
   paired minus action on release.
3. [host_framestep](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/Console/EngineConsole.cs#L184-L185)
   sets `frameAdvance` and `consoleStep` true. The first suppresses
   ordinary frames. The second requests one pass. `OnFrame` clears
   `consoleStep` before resolving the next demo input.
4. The [legacy shortcut](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp/Engine/BaseEngine.cs#L1551-L1599)
   sees a `ConsoleShortcutState`. It filters out every name that
   has a binding entry, including an explicitly emptied one.
   Under the default binding, `wasPressingNextFrame` remains false
   and `frameAdvanceStartTime` remains zero.

## Observed requests

| Control | First press | Held or interrupted | Release and next press |
| --- | --- | --- | --- |
| Default Backslash | One console step | No grants over 80 more polls, then none in two polls after at least 1,100 ms | Paused, then one step |
| Unbind Backslash and bind F6 | Backslash silent, F6 steps | Same immediate and delayed results on F6 | Paused, then F6 steps |
| Explicitly unbind only | Silent | Legacy latch clear | Still silent |
| Lose focus with Backslash down | One step | Unfocused poll releases bindings. First focused poll still down produces another single step | No continuous grant |
| Press Pause while still holding Backslash | One step | Ordinary frame grants resume immediately and continue after Pause goes up | Releasing Backslash leaves play running. Next step press pauses |
| Remove the binding entry via the console API | Legacy grant | Backdate the private raw timer by 2 s. Two held polls both grant frames | Release pauses, next press grants |

The differences are present at the **input gate**. No SNES input,
ROM or movie is necessary to trigger them. The test calls neither
the simulation nor the renderer. A grant alone cannot establish
normal pacing, OS keyboard delivery or the speed of the game.
The [existing smoke](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/tests/XSharp.LevelSmoke/FrameAdvanceBindingsSmoke.cs)
checks 80 held polls without specifying their elapsed duration.

## What BizHawk 2.11 measures

The optional [binary check](../../../tools/parity/bizhawk_frame_progress.py)
reads the two pinned Linux assemblies using Mono's `ikdasm`. The
default `Config.FrameProgressDelayMs` is **500 ms**. This is a
configurable host preference. R11 does not specify an exact delay.

In `MainForm.StepRunLoop_Core`, IL_0002–0035 converts elapsed
`Stopwatch` ticks to milliseconds and checks whether the delay
has been reached. The initial press records a timestamp and
pauses while granting the step. The held path at IL_00EC–00FE
can set `_runloopFrameProgress` and unpause. The release path
at IL_0100–0110 pauses again and clears the progress flag.
`StepRunLoop_Throttle` receives distinct frame-advance and
continuous-advance signals. These observations cover the
ordinary path. Lag skipping, forced stepping and Lua seeking
need separate timing checks.

## Checks for the implementation

Keep the timer associated with the active step action so that
a remapped key follows the same rule. Sample elapsed time from
a monotonic clock. Compare one tick before the chosen threshold,
at equality, and one tick later. A late input poll must not create
a burst of catch-up steps. Check ordinary speed using the real host
clock, with audio muted and a movie that has both lag and normal
frames. Compare the input row, simulation frame and pause state
on release.

Separate the pause caused by the step action from an intervening
Pause command. Test focus loss both before and after the threshold,
a key that is still down when focus returns, an opened console,
and a binding change while held. These decisions remain open for
the local implementation. Preserve the tap and explicit unbind
controls.

## Reproduction

Set `XSHARP_TEST_CA_BUILD` and `XSHARP_TEST_B2_BUILD` to the private
.NET 9 test outputs at `ca446c28` and `b278f85d`. The latter test
projection excludes `X3GravityWellLightTests.cs` due to CS0103.
The comparison verifies portable debug IDs and source hashes.
From `tools/parity` run

```sh
python -B -m unittest -v test_host_frame_step
python -B bizhawk_frame_progress.py --emulator "$BIZHAWK/EmuHawk.exe" --ikdasm "$MONO/ikdasm.exe"
```

The second command expects `mono` on PATH, the private 2.11
Linux release and a trusted Mono disassembler. It checks a small
set of field accesses, values and branches, then reports the delay.
No emulator binaries or disassembly files are written.
