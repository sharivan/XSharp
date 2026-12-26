# X2 Wire Sponge landing and guard links

[Landing](../native-code/x2/x2-shared-049a56.md) · [Guard](../native-code/x2/x2-shared-03ee4f.md) · [Controller](../../../XSharp.Bosses.X2/Controllers/WireSpongeHook.cs) · [Paired results](comparison.json)

## Landing

Hook admission is visit 0 of the setup. Set the corrected floor to Y=159 on 67 and give the owner its marker on 68. Hold the owner while the hook advances. In the table n=0 is visit 93. Consume the landing acknowledgement before n=1 and leave the owner in its pause. The comparison uses the original hook instruction order and the same inputs as the controller test.

First timer difference at n=0. CPU 20, C# 19. There are 0 position differences and 0 landing signal differences in 83 samples. CPU draw means submission to the draw routine. C# reports its Visible field. Neither proves the final pixel.

| n | Y | Timer CPU / C# | Draw CPU / C# | Removed CPU / C# |
| ---: | ---: | --- | --- | --- |
| -2 | 118 | 0 / 0 | 1 / 1 | 0 / 0 |
| -1 | 124 | 0 / 0 | 1 / 1 | 0 / 0 |
| 0 | 159 | 20 / 19 | 0 / 0 | 0 / 0 |
| 1 | 159 | 19 / 18 | 0 / 0 | 0 / 0 |
| 18 | 159 | 2 / 1 | 0 / 0 | 0 / 0 |
| 19 | 159 | 1 / 60 | 0 / 0 | 0 / 0 |
| 20 | 159 | 60 / 59 | 0 / 1 | 0 / 0 |
| 21 | 159 | 59 / 58 | 1 / 1 | 0 / 0 |
| 78 | 159 | 2 / 1 | 1 / 1 | 0 / 0 |
| 79 | 159 | 1 / 0 | 1 / 0 | 0 / 1 |
| 80 | 159 | 0 / 0 | 0 / 0 | 1 / 1 |

At `$03:D9E6` the branch to `$03:DA01` returns before the decrement. The hold lasts 20 subsequent visits. In the measured source, Entry reaches Hold on the alignment visit itself.

## Guard reversal with the hook after the marker

Start the owner at (208,160) in Choose with player X=150 and roll 11. Allow all ten links and no wall collision. Match the native cast marker at visit 144 to n=0. Update the hook before its links, in index order. Consume signal 2 before the final hook update. A retired slot is −1.

The hook X, extension and signal differ on 0 of 42 visits. 164 of the 420 link X or retirement comparisons differ across 20 visits.

| n | Hook X | Signal | Link 0 CPU / C# | Link 5 CPU / C# | Link 9 CPU / C# |
| ---: | ---: | ---: | --- | --- | --- |
| 0 | 174 | 0 | 182 / 182 | 182 / 182 | 182 / 182 |
| 19 | 41 | 0 | 182 / 182 | 112 / 112 | 56 / 56 |
| 20 | 41 | 1 | 182 / 182 | 112 / 112 | 56 / 56 |
| 21 | 48 | 1 | 189 / 182 | 119 / 112 | 63 / 56 |
| 22 | 55 | 1 | 196 / 182 | 126 / 112 | 70 / 56 |
| 23 | 62 | 1 | -1 / 182 | 133 / 112 | 77 / 56 |
| 30 | 111 | 1 | -1 / 182 | 182 / 119 | 126 / 56 |
| 39 | 174 | 1 | -1 / 182 | -1 / 182 | 189 / 70 |
| 40 | 174 | 2 | -1 / 182 | -1 / 189 | 196 / 77 |
| 41 | -1 | 2 | -1 / -1 | -1 / -1 | -1 / -1 |

At n=21 all ten native X coordinates advance by seven. The dispatch table at `$03:EDBA` routes state 6 to `$03:EE60`. The isolated code at `$03:EE3D` is outside this observed path. Check GuardLink's wait for the extension to reach each index.

## Projectile, owner and then small effects

Run [the scheduler](../native-code/x2/x2-shared-04a1be.md) from `$00:CED4`. The regular projectile scan reaches the hook before the body sees its marker. The ten link slots receive their first visit later in the same pass. In C# call the hook first, pass its signal to the body, then update the ten links. Keep the player at X=150, the body at (208,160), roll 11 and all slots available. This is a controlled call order, independent of how a live scene schedules the controllers.

The native hook stays at X=208 on the cast visit. Native visits 1–40 now agree with visits 0–39 above. On 41 the body consumes signal 2 and releases the last link, then on 42 the hook retires. Counting from the marker without respecting this ordering can introduce a one-visit error before a single link reverses.

The scheduled comparison has 1 differing hook rows and 158 differing link coordinates or retirements of 430. See [the complete sequence](scheduled.csv).

| n | Hook X CPU / C# | Signal CPU / C# | Link 0 CPU / C# | Link 5 CPU / C# | Link 9 CPU / C# |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 208 / 208 | 0 / 0 | 182 / 182 | 182 / 182 | 182 / 182 |
| 1 | 174 / 174 | 0 / 0 | 182 / 182 | 182 / 182 | 182 / 182 |
| 20 | 41 / 41 | 0 / 0 | 182 / 182 | 112 / 112 | 56 / 56 |
| 21 | 41 / 41 | 1 / 1 | 182 / 182 | 112 / 112 | 56 / 56 |
| 22 | 48 / 48 | 1 / 1 | 189 / 182 | 119 / 112 | 63 / 56 |
| 23 | 55 / 55 | 1 / 1 | 196 / 182 | 126 / 112 | 70 / 56 |
| 31 | 111 / 111 | 1 / 1 | -1 / 182 | 182 / 119 | 126 / 56 |
| 40 | 174 / 174 | 1 / 1 | -1 / 182 | -1 / 182 | 189 / 70 |
| 41 | 174 / 174 | 2 / 2 | -1 / -1 | -1 / -1 | -1 / -1 |
| 42 | -1 / -1 | 2 / 2 | -1 / -1 | -1 / -1 | -1 / -1 |

The [entry trace](entry.csv) and [guard trace](guard.csv) use native state numbers. In [managed.csv](managed.csv) each row begins with the case. The remaining columns follow the corresponding trace with the managed enum in place of the native phase and an extra script number for entry.

Recheck with `python -B tools/parity/native_wire_handoff.py`. Add `--compare-managed` to exercise the checkout, and `--write` with that flag to deliberately replace a measurement.
