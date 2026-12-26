# X2 defeat timing and X3 Snow Rider movement

The [samples](samples.json) include both revision identifiers and hashes of the test inputs. These tests compare control decisions in isolation. Neither is a recorded scene.

## X2 defeat palette

[00:93A8](../native-code/x2/x2-shared-0093a8.md) begins at zero with `$1F72 = 0`. Each wait advances the native count by its requested duration. The CPU visits the first word in each selected range with an initially black palette. At 00:9628 the script has just requested white for two counts. The full-range flash test is in [00:95FA](../native-code/x2/x2-shared-0095fa.md). The third value of each native sample is the task status at `$0058`.

The managed counter starts at zero on a test subclass with `Exploding` set. It calls the original `Boss.OnThink` for 522 consecutive visits in the X2 context. The end sound is suppressed, no player is attached and the test uses memory-only sheets. The four measured levels are the global RGB level, the common foreground and background RGB level, the boss RGB level and the boss alpha level after each call. The fixture asserts equal layer levels and equal global and layer RGB channels. `FlameStag.OnThink` reads the counter after the base update for its own phase checks.

The native flash starts are 70, 80, 90, 162, 172, 182. The global managed level reaches one at 150, 154, 158. The native final return covers counts 489 through 520. Managed layout levels decrease on 31 visits. The table aligns numeric counters for inspection. No equivalence of scheduler units, colors on screen or frames is assumed.

| Count | Native $0300 | Native $0480 | $0058 | Global | Layouts | Boss | Boss alpha |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
| 0 | `0000` | `0000` | `00` | 0 | 0 | 0 | 0 |
| 62 | `7C00` | `7C00` | `01` | 0 | 0 | 0 | 0 |
| 70 | `7FFF` | `7FFF` | `01` | 0 | 0 | 0 | 0 |
| 72 | `7C00` | `7C00` | `01` | 0 | 0 | 0 | 0 |
| 150 | `7FA0` | `7C00` | `01` | 1 | 0 | 0 | 0 |
| 151 | `7FA0` | `7C00` | `01` | 1 | 0 | 0 | 0 |
| 162 | `7FFF` | `7FFF` | `02` | 0 | 0 | 0 | 0 |
| 182 | `7FFF` | `7FFF` | `02` | 0 | 0.288136 | 0.288136 | 0 |
| 246 | `7FFF` | `0000` | `03` | 0 | 1 | 1 | 0 |
| 390 | `7FFF` | `7FFF` | `04` | 0 | 1 | 1 | 1 |
| 391 | `7FFF` | `7FFF` | `04` | 0 | 0.967742 | 1 | 1 |
| 421 | `7FFF` | `7FFF` | `04` | 0 | 0 | 1 | 1 |
| 488 | `7FFF` | `7FFF` | `05` | 0 | 0 | 1 | 1 |
| 489 | `7FFF` | `7FFF` | `05` | 0 | 0 | 1 | 1 |
| 520 | `0000` | `0000` | `FF` | 0 | 0 | 1 | 1 |

## X3 Snow Rider

Start the mounted [actor](../native-code/x3/x3-shared-08bdf5.md) and target at (100,100). In the forward column put material 1 at (112,96), leaving the lower sample empty. The first four movement visits use the existing `X3SnowRiderReviewTests` setup on the managed side and the cartridge slot sweep on the native side. The final managed field is the animation frame. Native state and timer are separate observations. Positions use 1/256 pixel units in both traces.

| Visit | Native X | Native Y | State | Timer | Managed X | Managed Y | Frame |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 26240 | 25600 | 2 | 128 | 26240 | 25600 | 0 |
| 2 | 26240 | 25600 | 2 | 127 | 26880 | 25600 | 1 |
| 3 | 26240 | 25600 | 2 | 126 | 27520 | 25600 | 1 |
| 4 | 26240 | 25600 | 2 | 125 | 28160 | 25600 | 0 |

Differing position visits are 2, 3, 4. The native upper hit bypasses the lower test and enters the wait state. Recheck the upper-only, lower-only, both and neither cases in both directions when changing `SnowRider.UpdateController`. Keep the signed underflow check on the wait byte.

## Verification

Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` to the pinned USA revisions. Run `python -B tools/parity/native_actor_comparison.py` to re-evaluate the reference. Add `--compare-managed` to build and run the device-free .NET 9 tests using a temporary copy of the tracked projects. The in-memory enemy catalog requires the existing `Assets/Enemies/*.json` sidecars. The fixture excludes images, ROMs, extraction imports and other asset items. Use `--compare-managed --write` after reviewing changes to either model.
