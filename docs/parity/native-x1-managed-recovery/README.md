# B99 • Separating recovery timing from X1 walk phase

The [CPU evidence](../native-x1-pickup-walk/README.md) gives two
independent reference points. Each HP arrives four item visits after
the last one. A walking player continues the prior script on the first
free visit. Clearing the walk phase, as in the X3 experiment, loses
that correspondence in X1.

## Reproduction

The [optional control](../../../tools/parity/test_x1_pickup_managed.py)
uses an existing Release build of `XSharp.Tests` from
`999a448e642383ac27becbd99b747a622864db12`. Follow the
[build and symbol prerequisites](../native-field-controls/README.md).
This check uses no level package, ROM, recording or device input.
With the reference checkout in `XSHARP_REFERENCE`, run the following
in the research checkout with the .NET 9 SDK on the path.

```sh
export XSHARP_TEST_CLOCK_BUILD="$XSHARP_REFERENCE/XSharp.Tests/bin/Release/net9.0"
python tools/parity/test_x1_pickup_managed.py
```

Without that variable the tests skip. The shared runner compiles the
control alone in a temporary directory. The symbol check compares
21 source files to the local reference Git object and verifies the
assembly and portable PDB identifiers for their projects.

## Which clock advances

The fixture in `XSharp.Tests/X1TankCameraTests.cs` supplies the
strict player and an in-memory floor at Y 320. Begin walking at
(256, 303) and invoke the small or large object's `OnCollecting`
directly after the selected moving visit. This gives a common time
origin with the collision tests without relying on the managed item's
landing position or a particular collision shape. The capacity is 22.

The logical-frame runs call `AdvanceMovieLogic`. A pre-think callback
supplies held left and counts each admitted player update. The test
checks position, HP, freeze state, phase, time and the public walk
index at every observation. It uses the ordinary row throughout.
The CPU large-drop overlap at 14 HP uses the firing row. The separate
CPU matrix covers both rows at the same contact phase.

| Award and initial HP | Contact | CPU first move | Reference build | Four-update control | With release |
|---|---:|---:|---:|---:|---:|
| 2 at 14 | 19 | +10 | +10 | +8 | +10 |
| 8 at 14 | 18 | +34 | +40 | +32 | +34 |
| 8 at 21 | 18 | +6 | +5 | +4 | +6 |

The first difference in HP is at +4 in all three reference runs.
`BaseEngine.StartHealthRecovering` and `HealthRecoveringStep` use
`Freeze(4)`. The existing counter starts at zero and tests the prior
value. `HandleScreenEffects` awards one HP on +5 and then every five
updates. The last callback permits player logic on that update.
The small-drop return at +10 happens to coincide with the CPU result.

Both controls reuse the actual managed award callback.

1. `FreezeForUpdates(4, …)` schedules that callback after four
   updates. Any further award gets the same treatment. This aligns
   HP, but the first move is now two visits early in all three cases.
2. After the last award, schedule
   `FreezeForUpdates(1, engine.HoldPlayerForCurrentUpdate)`. The
   following visit releases the freeze with player admission held.
   The next one moves. HP and player admission now agree with all
   three measured CPU intervals.

The wrappers live only in the control. No persistent callback,
save-state behavior or change to other uses of `Freeze` is tested.

## Comparing the walk counters

The separate phase matrix uses `HandleScreenEffects` and the fixture's
`Tick` whenever the player is free. Start from each of the 26 ordinary
contact positions for each pickup size. Repeat with both
`x1WalkGunFrame` and `x1WalkGunRemaining` cleared exactly once after
the last screen call and before the first free player tick.

The original 52 runs keep the same phase as the CPU when aligned by
moving visits. With the reset, 50 first free cells disagree. Contact
after 26 steps already has the first ordinary cell with its entire
duration, masking the reset for each size. Both conditions give the
same position and HP at every measured update. This comparison checks
the walking state and counters. It omits display, camera matching and
other actors.
