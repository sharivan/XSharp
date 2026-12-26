# Armored Armadillo from admission to the opening attack

The [observations](managed.csv) are visits to the XSharp controller. The [comparison](comparison.json) lists all differences against the X1 USA v1.0 probes, with hashes of the inputs, complete native traces and managed output. This is a controller test with native terrain results supplied.

| Stage | Initial RNG word | Visits | Native impact calls | Motion or state differences | Shake differences |
| --- | --- | ---: | ---: | ---: | ---: |
| 03 | 0 | 480 | 1 | 0 | 1 |
| 03 | 9 | 480 | 6 | 0 | 0 |
| 0B | 0 | 480 | 1 | 0 | 1 |
| 0B | 9 | 480 | 6 | 0 | 0 |

## Controlled inputs

Load the two original foreground layouts and event 14 hex placements. Start at (5328,2568) or (464,520) respectively, keep player X at spawn X minus 56 and use an odd first tick. There are no player attacks. The native fixture holds the camera, bypasses body contact and leaves allocated debris slots occupied. It enters the original actor dispatcher each visit. See the [entry](../native-code/x1/x1-shared-83b2a4.md), [roll decision](../native-code/x1/x1-shared-83b4cd.md) and [volley](../native-code/x1/x1-shared-83b6d2.md).

The managed fixture compiles `ArmoredArmadilloControl.Step` with the reviewed source. It gives the controller the previous native integer center, current contact bits and decision nibble. Stage 0B selects the rematch. Eight shot slots are available for the attack check. The CPU determines terrain and RNG independently. No engine collision resolver, debris simulation, real camera movement or RNG stream is being compared. `vx`, `vy` and attempted `moveX` and `moveY` are signed subpixels with Y positive up. The caller's floor latch survives the rebound even on a visit without a new terrain probe.

## Impact order

The service records I for an impact and D for a decision draw. It compiles the condition following debris creation in `IArmadilloFrame.Impact` and the two entry shake requests from `Armadillo.cs`. The impact callback observes the controller state at call time. The table shows the final state for the visit. The draw column counts all native draws, including debris. Shake columns give the requested duration in X and Y order.

| Stage | Seed | Visit | Final state | Offset | Native draws | C# order | Native shake | C# shake |
| --- | ---: | ---: | --- | --- | ---: | --- | --- | --- |
| 03 | 0 | 360 | Open | [-16, 0] | 10 | ID | [0, 0] | [8, 0] |
| 03 | 9 | 360 | Ricochet | [-16, 0] | 10 | ID | [8, 0] | [8, 0] |
| 03 | 9 | 391 | Ricochet | [0, -16] | 9 | I | [0, 8] | [0, 8] |
| 03 | 9 | 406 | Ricochet | [16, 0] | 3 | I | [8, 0] | [8, 0] |
| 03 | 9 | 422 | Ricochet | [0, 16] | 2 | DI | [0, 8] | [0, 8] |
| 03 | 9 | 452 | Ricochet | [-16, 0] | 1 | I | [8, 0] | [8, 0] |
| 03 | 9 | 454 | Ricochet | [0, -16] | 1 | I | [0, 8] | [0, 8] |
| 0B | 0 | 360 | Open | [-16, 0] | 10 | ID | [0, 0] | [8, 0] |
| 0B | 9 | 360 | Ricochet | [-16, 0] | 10 | ID | [8, 0] | [8, 0] |
| 0B | 9 | 391 | Ricochet | [0, -16] | 9 | I | [0, 8] | [0, 8] |
| 0B | 9 | 406 | Ricochet | [16, 0] | 3 | I | [8, 0] | [8, 0] |
| 0B | 9 | 422 | Ricochet | [0, 16] | 2 | DI | [0, 8] | [0, 8] |
| 0B | 9 | 452 | Ricochet | [-16, 0] | 1 | I | [8, 0] | [8, 0] |
| 0B | 9 | 454 | Ricochet | [0, -16] | 1 | I | [0, 8] | [0, 8] |

The discriminating case is visit 360 with the zero seed. The wall impact precedes the decision at `$83:B4CD`. The native opening path omits `$84:A311`. With seed 9 the same impact leads to Ricochet. On the floor at visit 422 the decision is made before impact. Preserve the ordering of debris draws if changing the shake decision. A changed effect pool can affect subsequent draws.

## Verification

Run `python -B tools/parity/native_armadillo_visits.py` with the pinned X1 image to compare the current native traces with the recorded C# visits. Use `--compare-managed` to repeat the .NET 9 measurement and `--compare-managed --write` to publish a reviewed update.
