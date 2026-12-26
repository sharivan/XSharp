# X1 captured position and stun overlap

USA 1.0 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The [observations](contacts.json) contain the pose runs, every overlap decision and the hashes of the fixture and relevant sources. These are two isolated decisions, independent of scene playback.

## Launch Octopus

At [81:C7CD](../native-code/x1/x1-shared-81c7cd.md), enter a hold through 81:C766. Start the boss at (128,112) and the player there with fractions (17,233) in 1/256 pixel units. Use 32 player health, no escape presses and no vortex child. Run the player action then the boss logic through the final lift. Suppress the palette request and stop at presentation. The managed probe uses `CapturePlayer` (legacy physics), `Captor` and `TryCapture`. It repeats the position argument used by `Octopus.OnThink` with a fixed control position. It measures `SetCapturedPose` independently of damage, ownership cancellation and release.

| Measurement | Consecutive visits × (X, Y) in 1/256 pixel units |
| --- | --- |
| Native | 481 × (32785, 37097) |
| Managed | 481 × (32768, 36864) |

Different positions on 481 of 481 visits. First differing visit 1. For a fix, check both the integer destination and the incoming player fractions. The native hold stores the integer words independently.

## Intro stun shot

Run [81:B3F9](../native-code/x1/x1-shared-81b3f9.md) via 81:B3D9 with previous visibility set. The standing descriptor places the center one pixel above the player's origin. Relative to the shot's integer position (130,128) after motion, vary the player center by X = −15…15 and Y = −23…23. Count entry to 84:9D07 after 84:9C0E. The managed predicate is `IntroStunMotion.Touches` with half extents (6,14) as supplied to the same integer comparison. Rows in the JSON advance Y, columns advance X, and `#` denotes a hit.

| Trials | Native hits | Managed hits | Both hit | Native only | Managed only |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1457 | 1305 | 1161 | 1161 | 144 | 0 |

The native overlap includes the perimeter at absolute X = 14 or absolute Y = 22 when the other axis is in range. The grid stops before the contact service. Whether it actually stuns a particular player requires that service and the player's eligibility checks.

## Reproduction

Run `python -B tools/parity/native_player_contacts.py` with `XSHARP_TEST_ROM_X1` set. Add `--compare-managed` to collect new managed observations in a temporary copy of the tracked sources using .NET 9 and the unit test packages. Resource imports and asset items are excluded as in the [wall comparison](../native-wall-dash/README.md). The separate capture test also checks suppression of motion while physical input changes. Review any changed call sites or field definitions before using `--compare-managed --write`.
