# X1 post-Sigma scene scroll

X1 USA 1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. Selector `$60` reads the 602-byte program at `$84:E8C7` (file `$0268C7`). The [scene](../native-code/x1/x1-shared-80a1ca.md) sets both the pixel increment `$1F34` and the throttle `$1F37` to one after registering the [text worker](../native-code/x1/x1-shared-80e8b5.md). The [program census](../native-dialogue-programs/x1.md) uses the worker defaults.

With clock zero the ROM consumes **6,274** suspension units and `X1CapsuleDialogueTextControl` with `SlowScroll` consumes **3,138**. The first accepted increment at unit 8 is 1 pixel in the ROM and 2 pixels in the controller. Both clear 98 rows in the same order and end at offset 784. The first row clears at units 64 and 32, respectively.

| Profile | Initial clock | Native increment | Throttle | Native waits | Managed waits | Difference |
| --- | ---: | ---: | --- | ---: | ---: | ---: |
| Scene | 0 | 1 | Every eighth clock | 6274 | 3138 | 3136 |
| Scene | 1 | 1 | Every eighth clock | 6273 | 3137 | 3136 |
| Scene | 2 | 1 | Every eighth clock | 6272 | 3136 | 3136 |
| Scene | 3 | 1 | Every eighth clock | 6271 | 3135 | 3136 |
| Scene | 4 | 1 | Every eighth clock | 6270 | 3134 | 3136 |
| Scene | 5 | 1 | Every eighth clock | 6269 | 3133 | 3136 |
| Scene | 6 | 1 | Every eighth clock | 6268 | 3132 | 3136 |
| Scene | 7 | 1 | Every eighth clock | 6267 | 3131 | 3136 |
| Step override | 0 | 2 | Every eighth clock | 3138 | 3138 | 0 |
| Worker defaults | 0 | 2 | Every clock | 425 | 425 | 0 |

## Interpretation

Unit zero starts at worker entry. Buttons are idle. The inline queue drains at every yield. Model one increment of `$0B9C` per suspension, as in the active scene hold at `$80:A1B7`. With the throttle enabled, only clocks divisible by eight advance. The last row suspension and the extra wait under `$1F7F=0` both precede termination. The counts exclude display latency, fade, other actors and the surrounding scene.

The final two rows change WRAM only between registration and worker entry. Restoring the two-pixel default while retaining the throttle tests the increment independently. Clearing the throttle as well reproduces the census profile. A scene implementation using this controller needs to represent the caller's increment separately from the clock gate. The test uses this controller in isolation. It does not establish that the current game routes the post-Sigma scene through it.

The [measurements](timing.json) record exact progressions after verifying every movement time and every row. Native movements use the executed store times and the step byte, checked against the scroll word and request address at every crossing. Managed measurements use the actual scroll and clear commands. The stored strides are the regular intervals. Without throttling, add one unit after each listed extra-wait offset. With throttling, the 31 intermediate tail waits fall inside the seven skipped clocks. For row `i` from 1 to 98 the word address is `$0800 + 32 × ((i + 28) mod 64)`. Only aggregate timing and source identities are stored.

## Reproduce

Set `XSHARP_TEST_ROM_X1` to the pinned image. Run `python -B tools/parity/native_x1_scene_scroll.py` to check the cartridge results and the recorded managed measurements. Add `--compare-managed` to compile the existing controller and its serialization attribute in a temporary .NET 9 project. Use `--compare-managed --write` to refresh both files after reviewing changes.
