# B167 • Tornado Fang in the X3 enemy pass

The [console comparison](b167-x3-fang.md) finds two different effects
of surviving a drill. The ordinary drill should be available to another
receiver in the same pass **after a kill**. For a charged drill the
second receiver must wait **after a nonlethal hit**. The
[host control](../../../tools/parity/test_x3_b167_fang_managed.py)
observes the converse errors in the two implementations in `ca446c28`
and `b278f85d`.

## First differing field

The table gives HP **after the first pass**. The same shot overlaps
both Crablasters and the two calls run in the given order.

| Shot | Initial | CPU | XSharp | Decision on the second receiver |
| --- | --- | --- | --- | --- |
| Ordinary | 12, 12 | 10, 12 | 10, 12 | Both block |
| Ordinary | 2, 12 | 0, 10 | 0, 12 | XSharp blocks after a kill |
| Ordinary | 12, 2 | 10, 2 | 10, 2 | Both block |
| Ordinary | 2, 2 | 0, 0 | 0, 2 | XSharp blocks after a kill |
| Charged | 12, 12 | 6, 12 | 6, 6 | XSharp admits after survival |
| Charged | 6, 12 | 0, 6 | 0, 6 | Both admit |
| Charged | 12, 6 | 6, 6 | 6, 0 | XSharp admits after survival |
| Charged | 2, 2 | 0, 0 | 0, 0 | Both admit |

`X3TornadoFangWeapon.OnHit` calls `normal.DrillContact` before HP
subtraction. The controller sets `contactPending` for both outcomes.
`normal.CanDamage` then becomes false even for a kill and `Sync`
publishes zero raw damage. The console lets routine $06 carry the
pending event while the weapon gate remains clear.

The charged branch keeps raw damage enabled while the attachment
lives. `CanHit` excludes each victim until the recorded deadline,
so it still admits the untouched second body on visit zero. On the
console, $04:CF57 blocks it until the late weapon visit at $01:BEAE.
For two 12-HP bodies the console next debits the second on 1, then
kills the pair on 17 and 18. Both in the engine die on 17.

## One body and an early shell break

A 12-HP target shows why a contact predicate alone cannot establish
the next hit. The host's charged `CanHit` already returns true on
visit 16. `Crablaster` spends that visit exiting `DrillTicks`. Both
implementations debit the target again on 17. The ordinary case
returns on 30. The test also moves the only receiver away on visits
1–6. Both deadlines hold. Keeping it away until 20 charged or 33
ordinary moves the debit to the return visit.

At **10 HP** the charged contact leaves four. Both sides release
the body's lock on visit 1 and break the shell on 2. The CPU debits
again at 2. The host retains four HP through 15 and debits on 16.
One separate process-local control changes only the first charged
`victimDeadlines` entry from 16 to 2 immediately before the scan.
The 10-HP target now dies on 2. The 12-HP control still dies on
17, since its actor hold is active. This isolates a target deadline
that can outlive the body's own protection.

## Scope and reproduction

Both `ca446c28` and `b278f85d` reproduce the results across 442
observations per build. The private `b278f85d` test project excluded
only `X3GravityWellLightTests.cs` because `StepGravityPlatform`
was unresolved (CS0103). The engine and selected test host used
their original source from that revision.

Each run uses 442 observations from `PrepareCrablasterContact`,
`SpawnCrablaster`, the actual `CheckFirstX3Weapon` path and the
weapon and enemy classes. The fixture sets the X3 profile, places
X away from contact and supplies the frame counter. It steps ordinary
drills from the first contact onward. The charged attachment stays
at its initialized location to isolate receiver calls. Checks sample
`CanHit` before each body and omit dead bodies from subsequent calls.
The paired probes control visit order directly, without assigning
native addresses. A draw suppression control sets `Visible=false`
before the first scan on every visit. The accepted visits match the
visible control. This flag does not reproduce the console's loss of
all previous submission bits, which can also request retirement.

Use a private .NET 9 build containing XSharp.Tests, XSharp.Enemies.Common,
XSharp.Enemies.X3 and dependencies. The isolated local assembly uses
unchanged enemy source, logical sequences, timings and collision
metadata. Its Crablaster.json and Crablaster.animations.json retain
their original resource names. All frames are empty one-pixel entries
with a zero palette. No engine graphics, input movie or ROM are needed
by the host check. Point `XSHARP_TEST_X3_DRILL_CA_MANAGED` at the
trusted `ca446c28` directory. A separate
`XSHARP_TEST_X3_DRILL_B2_MANAGED` selects `b278f85d`.
The latter revision changes charged Frost Shield and the rotor's
shield response. The Fang and Crablaster sources above are unchanged.

```sh
cd tools/parity
python -B -m unittest -v test_x3_b167_fang_managed.FangCA
python -B -m unittest -v test_x3_b167_fang_managed.FangB2
```
