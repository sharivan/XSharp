# B159 · The first available flame slot exposes the load failure

**The exception moves with the first free slot.** The same stage 04
Morgun can pass two failed allocations without error and still throw
on the third marker. The [isolated test](../../../tools/parity/test_x2_morgun_precache.py)
reproduces the named exception in the [R06 report](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r06-x2-stag-sandbox-crash-b159).
Its visits count from setup of a single actor. They have no established
mapping to Windows frame 17610.

## Native reference and allocation

Reuse the [Morgun firing route](../native-morgun/firing.md) with X2
USA marker 76 at (2672,264), player (2752,214), seed 1. The
[CPU checks](../../../tools/parity/test_x2_morgun_fire.py)
already cover the three attempts, failure without retry at a given
offset and the eight-slot allocator. The actor tests the marker at
`$02:BB7D` and requests the shot sound at `$02:BB83` before trying to
reserve a projectile. In the compiled actor, `FireOne` requests sound
`$39` and checks the pool. A full pool bypasses `TryCreate`. The aim
index still advances by two. Preserve that timing on any preload fix.

## Cold and preloaded runs

The comparison uses [ca446c28](https://github.com/sharivan/XSharp/tree/ca446c283199bf107b5a92f8aff9a1259dec39bd).
`PrepareMorgunVolley(1)` sets up one usable record at `$1318` and
seven occupied records. The fixture explicitly marks the flame action
called. Remove that one test shortcut in both runs. The engine's
`EntityAssetDependencies.For(typeof(Morgun))` does not return
`MorgunFlame`. In the second run only, invoke the real
`CallPrecacheAction` for the flame during setup. Set
`LevelAssetsPrecached` to true in both runs before stepping. Hold the
last free slot with a test owner and release it just before the
indicated attempt. Keep any successful projectile allocated.

| Release | Index at failure without preload | Free slots after failure | With flame action run at load |
|---|---|---|---|
| 95 | 0 | 1 | First flame on 95 |
| 98 | 2 | 1 | First flame on 98 |
| 99 | 4 | 1 | First flame on 99 |
| None through 99 | No exception, final index 6 | 0 | No flame, final index 6 |

Every failure is an `InvalidOperationException` naming the missing
flame, with `FireOne`, `TryCreate` and `RequireAssetPrecache` on its
stack. It occurs before the slot reservation and index advance. With
the declaration control, each release run ends at index 6 with one
flame and no free slot. The guard remains enabled.

## Where to check the engine

* `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs` prepares its definition.
  The separate flame has an empty annotated preload method. Its action
  still matters because `PrecacheAction.Call` checks permission before
  invoking the method.
* `XSharp/Engine/Entities/EntityAssetDependencies.cs` follows the
  factory's `Create` calls. The `TryCreate` wrapper in
  `EntityFactory.cs` catches capacity failures only. Inspect explicit
  child declaration at load and check other optional projectile paths
  separately before changing the discovery rule.
* Check checkpoint 1 on Windows with the actual stage load, including
  an initial full pool. The isolated control exercises the child action,
  actor updates, pool and guard. It does not run the entire dependency
  graph, create a graphics device or replay the private failure dump.

## Reproduce

Set `XSHARP_TEST_CA_BUILD` to a trusted .NET 9 test output directory
from the pinned checkout. Keep that checkout's stage 04 package at the
source location used by the test project. The control checks DLL and
portable PDB identity and 15 source documents. Set `XSHARP_TEST_ROM_X2`
to the private X2 USA image for the separate native comparison. From
`tools/parity` run

```sh
python -B -m unittest -v test_x2_morgun_precache test_x2_morgun_fire
```
