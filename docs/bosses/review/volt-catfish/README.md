# Volt Catfish in stage 05

[Stage event](../../encounters/X3-VoltCatfish.md) `$58` now uses the [body](../../../../XSharp.Bosses.X3/VoltCatfish.cs)
through the X3 module. [Body timing](Timing.md), [terrain](Terrain.md),
[weapon responses](Contact.md), [projectile signals](Projectile.md) and
[art regeneration](Art.md) document the source evidence and test scope.

Run the [packaged regression](../../../../tests/XSharp.LevelSmoke/VoltCatfishSmoke.cs)
from checkpoint 2 with `--volt-catfish`. The original package starts X at
(3200,2975) after landing. Door closure at camera (3328,2816) admits the
boss. Leaving X against the entry wall can cause repeated jumps when
the selected volley would face outside. The test walks toward the center
to permit the inward volley. It uses GodMode, deterministic random seeds
and placed X3 buster entities to advance the HP thresholds.

Local updates from the fixture start include admission at 296, health
fill at 400, combat at 466, single shot at 563 and the first volley wait
at 732. The test restores a save with three projectiles active and checks
192 further updates through the finisher. Below 16 HP it exercises the
charge effect, attached pair, 24 pulses over 328 updates, dash contact
and wall reset. Lethal damage at 5075 led to one notification at 5678.
These are regression observations, not timings taken from an original movie.

Pending work includes stage 12 teleporter selection, simultaneous effect
pressure, paired landing dust ($13:F0D3), weapon interactions in live play,
audio panning, defeat choreography and whole-scene parity including hidden
entities. The current controller tests cover the reflected Fang penalty.
