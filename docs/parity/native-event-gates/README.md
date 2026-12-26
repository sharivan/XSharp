# Event timing and resource availability in X1 and X2

Compare 1,452 visits in eight independent trials. Each pair in these tables gives the native result first and the managed result second. A dash means that no event or difference occurred within the trial.

## X1 rescue with a busy weapon pool

Start with the recorded armor and player coordinates in [rescue.csv](../x1-intro/rescue.csv). Hold camera left at 7203. The [native attempt](../native-code/x1/x1-shared-88a708.md) uses eight weapon slots at `$1228`. Make the last 0, 7 or 8 slots unavailable. After age 201, release one of the initially busy slots if present. Advance weapon, armor and ally in order, with the recorded player position each visit.

| Busy slots | Attempt ages | Admitted ages | Impact ages | Active visits | First different ally state | Final phase and step |
| ---: | --- | --- | --- | --- | ---: | --- |
| 0 | 201 / 201 | 201 / 201 | 244 / 244 | 55 / 55 | – | 10,4 / 10,4 |
| 7 | 201 / 201 | 201 / 201 | 244 / 244 | 55 / 55 | – | 10,4 / 10,4 |
| 8 | 201 / 201 | – / – | – / 244 | 0 / 55 | 246 | 10,2 / 10,4 |

The [native log](rescue.csv) counts admission at `$88:A74A`, occupancy of weapon 1C and an impact at `$83:CFE1`. The C# trial uses `IntroRescueMotion.Advance` with a flat floor at Y=448 and attempts `IntroRescueShot.Launch` when requested. The fixture keeps the returned reference and does not tick a separate shot entity. Read admission only at an attempt and subsequent activity as the controller's shot state. Compare the impact signal before diagnosing the ally's later transition.

## X2 Rocket white transition

Use the [post-braking entry](../native-code/x2/x2-shared-01cc61.md) in the image. In C# board, wait, fly for 511 updates and enter Whitening. Start the 64 visits at three different low-byte clocks with seed `$1234`. On visits 3–64 the native gate `$08:E10B` tests the logic clock. A multiple of 16 consumes one draw for a command before the two effect draws on each multiple of four. The [native log](white.csv) records calls, color level, step, transfer coordinates and background displacement.

| First tick | Effects | Commands | Draws | Final seeds | First draw difference | First level difference | First transfer difference | First destination difference |
| ---: | --- | --- | --- | --- | ---: | ---: | ---: | ---: |
| 1 | 16 / 1 | 4 / 1 | 36 / 3 | C6AB / E9F6 | 4 | – | – | – |
| 0 | 15 / 0 | 3 / 0 | 33 / 0 | C4AB / 1234 | 5 | – | – | – |
| 254 | 16 / 0 | 4 / 0 | 36 / 0 | C6AB / 1234 | 3 | – | – | – |

`OverdriveRocketControl.Advance` supplies the effect and command flags. The fixture follows the draw order in `OverdriveRocket.cs` using the engine RNG. It does not execute the host effects. Compare player (6127,96) and camera (5984,0) only on a common transfer. The native transfer occurs on visit 64. Color levels measure logic, without observing the screen.

## X2 Pararoid S-38 defeat

Start at (4000,1888) with seed `$1234` and a full small-effect pool. Skip the initial uncounted call in `PararoidS38Arena.AdvanceDefeat`. Observe 180 counted visits in each trial.

| First tick | Draws | Final seeds | First draw difference | First counter difference | First retirement difference |
| ---: | --- | --- | ---: | ---: | ---: |
| 0 | 37 / 36 | 54FF / C6AB | 180 | – | – |
| 13 | 37 / 36 | 54FF / C6AB | 180 | – | – |

The [native defeat log](defeat.csv) includes the three restored arena bounds and the [final item call](../native-code/x2/x2-shared-01c9b1.md) at `$08:DFF5`. With these seeds an available slot receives item 04 at (4000,1888). The C# probe creates a live body and an arena without encounter bounds and observes the real RNG event, counter and removal flag. It does not count item entities, run the ordinary opening or compare the restored camera limits.

## Reproduce the observations

Run `python -B tools/parity/native_event_gates.py` with the pinned X1 and X2 images. Use `--compare-managed` to repeat eight temporary .NET 9 tests and `--write` with it to replace reviewed observations. The [comparison](comparison.json) includes source hashes and the visits where each field differs. [Managed rows](managed.csv) start with the case key, then visit number and the fields below.

- `rescue-N` records attempt, returned reference, active controller, impact, phase, step, free slot count and integer shot X and Y.
- `white-T` records tick, seed before and after, draws, effect, command, white level, transfer, player X and Y, camera X and Y.
- `defeat-T` records tick, seed before and after, draws, remaining visits and removal flag.

These are isolated mechanics. All native inputs come from controlled CPU probes. No trial establishes whole-scene parity.
