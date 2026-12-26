# Strict X1 wall-kick reservation

X1 USA 1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Native listing](../native-code/x1/x1-shared-81873c.md), [complete traces and source hashes](traces.json). Each row begins with a Dash press beside a right wall at X=240, player at (230,250), falling at one pixel per update with X1 boots. Maintain or release Dash for the delay and six subsequent Jump updates. Compare at the end of each update. An upward velocity has a negative sign and all coordinates use 1/256 pixel units.

| Delay | Dash | Ticks | Counter at impulse | Native X rate | Managed X rate | First difference |
| ---: | --- | ---: | ---: | ---: | ---: | --- |
| 3 | released | 10 | 1 | -885 | -885 | None |
| 3 | held | 10 | 1 | -885 | -885 | None |
| 4 | released | 11 | 0 | -376 | -376 | None |
| 4 | held | 11 | 0 | -376 | -885 | vx on tick 11 |

## Interpretation

The native impulse test reads the remaining reservation on wall-jump update six. Holding the original edge does not issue a second reservation. Compare the managed `PressingDash` and `commandWallDashRemaining` inputs at that decision before changing other profiles. Shared fields checked every tick are X, Y, horizontal and vertical rates and the remaining reservation. The managed trace also includes wall-jump age and held input. These are isolated collision and input tests. They stop at the prepared impulse and do not measure subsequent displacement, camera, animation or a complete stage.

## Reproduce

`python -B tools/parity/native_wall_dash_comparison.py` checks the committed trace against the cartridge fixture. Add `--compare-managed` to run the six existing release and equipment tests plus four new observations. This needs the .NET 9 SDK and the test project's NuGet dependencies. The comparison builds an isolated copy of the tracked C# sources and project references, without asset items or the two projects' resource extraction imports. It uses the original device-free `ReserveStrictX1WallDash` and `Player.Tick` fixture. Use `--compare-managed --write` to replace the measurements after reviewing engine changes.
