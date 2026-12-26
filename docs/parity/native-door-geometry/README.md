# Standard vertical door geometry in XSharp

The [native door study](../native-door-maps/README.md) measures the call sites and the collision and transfer effects. This comparison isolates all 89 placed type 0 ID `07` doors on their base stage layouts, including the secondary X3 stage 14 event stream. Each fixture starts with a separate sparse foreground containing the six edited cells and every additional owner of their native scene bytes. The initial map IDs, world positions and scene sharing come from the pinned images. Opening and closing lists come from the matching `boss_door` entity in the level package.

## Method

The .NET 9 fixture uses the managed `World`, `BossDoor`, `EntitySchema` and foreground geometry methods. A mock engine creates device-free scenes, following `XSharp.Tests/LocalMapChangesTests.cs`. It verifies every initial map ID, then invokes `OnStartClosed(false)`, `OnStartOpening()` and `OnStartClosed(true)`. The initial and repeat native edits are compared to the same opening sample. XSharp has one opening callback here. The six main samples use the nominal two vertical strips. Additional samples query the same in-scene coordinates at other grid positions.

This isolates map identity. It supplies no stage script, earlier map patch, player, actor cleanup, animation clock, second simultaneous door or encounter state. It does not exercise collision in C#, scroll, application of a game profile or rendering. The native material in each difference row is the measured result at the named native step. Managed maps are constructed with matching IDs and no art.

## Map ID differences

| Title | Doors | Points per sample, local / remote | Before vs ready | Initial vs open | Repeat vs open | Restore vs closed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 28 | 168 / 6 | 3 / 0 | 0 / 6 | 0 / 6 | 0 / 0 |
| X2 | 21 | 126 / 0 | 0 / 0 | 0 / 0 | 0 / 0 | 0 / 0 |
| X3 | 40 | 240 / 24 | 9 / 0 | 1 / 24 | 0 / 24 | 6 / 0 |

The pairs count local differences first, followed by differences at other world positions. A point reached by two independent door scenarios contributes once per scenario. All 534 local cells agree at repeated opening.

- **Other scene owners.** In X1 stage 1, events 60 and 64 share scene `14` with a row above the doors. At (7176,423) event 60 changes the native map from 337 to 595, while the managed query remains 337. In X3 stage 10, events 105, 107, 122 and 124 have two other owners of scene `1B`. These six doors account for all 30 remote differences at both opening samples. The ROM changes the single scene definition in WRAM. `LayoutMapChanges.WriteLocalMap` copies the edited scene, and `LayoutWorldGeometry.PlaceGeometry` indexes covers by world cell.
- **X3 stage 9, event 32.** Parameter `11` takes the close bypass at `01:E21D`. The six native maps stay open with material `00`. The managed callback places 13,14,15 on each strip. A follow-up playback should check whether the controller actually calls this callback and whether the actor is subsequently removed.
- **X3 stage 10, event 43.** Parameter `43` skips the initial call at `01:E13D`. The bottom left remains 424 while the managed opening already shows 308. Both have native material `00`. The call at `01:E18A` then writes 308.
- **Readiness.** Closing the managed door on initialization differs at three door positions compared with the raw foreground. X1 stage 10 event 75 changes its right strip, X3 stage 10 event 43 changes both strips, and X3 stage 10 event 105 changes its left strip. Check preceding room patches before drawing conclusions about an actual level entry. All numbers in the event keys use decimal.

## Reproduction

Run `python tools/parity/native_door_geometry.py` with all three configured ROMs. The default reruns the native samples, checks source hashes and the generated fixture digest, then compares with the [recorded managed observations](comparison.json). Use `--compare-managed` to run a fresh .NET 9 measurement in a temporary tracked-source build. Add `--write` only after reviewing changed inputs and expected behavior.

In the JSON, indices 0–5 are the local strip order. Later indices follow the alias list of the corresponding base case in the native door study. Per-case arrays in `observed` contain only map IDs. The first measurement used a reduced xUnit project with assemblies from the tracked-source build. The standard command compiles the same fixture in the temporary XSharp.Tests project.
