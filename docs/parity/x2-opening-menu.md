# X2 opening menu control

[`X2OpeningMenuControl`](../../XSharp.Gameplay.X2/X2OpeningMenuControl.cs)
covers the choice, confirmation and transition tasks in the US revision.
It starts after `$00:9151` with the opening latch cleared. It stops at the
timeout request (`$00:91B4`) or before the selected route's cleanup
(`$00:91F5`). The trace runner still rejects power-on replay.

The caller supplies enabled controller polls and admitted task visits
separately. The [port-one latch](native-code/x2/x2-interrupts.md)
retains held, previous and pressed keys across a bypass. Here the inputs
are decoded SNES keys. The controller assumes one ordinary menu task and
one slot-four visit per admitted pass, without competing brightness writes.

* [Entry and task order](native-code/x2/x2-shared-0081bd.md) place the
  first brightness step in the pass that sets the initial timer to 255.
* [Selection](native-code/x2/x2-shared-0084ef.md) gives Up priority over
  Down or Select before checking Start. Changing the choice reloads 240.
  Each unconfirmed visit draws once from the caller's RNG, then decrements
  the timer. A confirmed visit instead loads 60 and preserves the seed.
* A later Start edge can clear the timer. Posting the
  [opposite task](native-code/x2/x2-shared-008641.md) requires the next visit.
  It replaces the [rise](native-code/x2/x2-shared-0085f7.md) even while busy.
  The [descent](native-code/x2/x2-shared-008619.md) keeps zero and forced
  blank separate. The menu reads the slot before the task can release it.

## Regression scope

Run the synthetic tests with the following command.

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2OpeningMenuControlTests
```

The optional capture case reads `XSHARP_TEST_X2_OPENING` as a directory
containing a matching `metadata.json`, `source.bk2` and `scene-memory.bin`
from the X2 BSNESv115+ power-on capture. It verifies both raw file digests.
It locates the first completed setup by control state, checks for consecutive
scheduler passes and compares the menu up to the route handoff.
All inputs come from the BK2. The controller starts from its documented
initial state and the common reset seed. No subsequent reference values
are applied to the simulation.

This component does not initialize hardware, select when to dispatch an
opening task, run the menu actors, produce graphics or audio, decode the
continuation grid, or enter a stage. The [reset study](native-code/x2/x2-boot-scheduler.md),
[startup skip latch](native-code/x2/x2-shared-0084f5.md) and
[opening Start edge](native-code/x2/x2-shared-00885b.md) describe separate
upstream phases. The [stage handoff](native-code/x2/x2-stage-route.md)
is downstream of the route decision.
