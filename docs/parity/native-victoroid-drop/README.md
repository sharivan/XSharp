# X3 Victoroid’s delayed reward

The item differed in **14 of 24** two-target comparisons.
Every case starts at t0 with a one-HP ordinary Victoroid taking a fatal hit.
At t65 its timer is already zero. The [weight table](../native-drop-rows/README.md)
has a separate comparison with a fixed row. Here a second attack can change
which row reaches the draw.

| Defeated slot | Lethal column | Other hit | CPU 127 | .NET 127 | CPU 128 | .NET 128 |
| --- | ---: | --- | --- | --- | --- | --- |
| `$0D18` | 0 | none | none | none | small HP | small HP |
| `$0D18` | 13 | none | small HP | small HP | big HP | big HP |
| `$0D18` | 7 | none | small ammo | small ammo | big ammo | big ammo |
| `$0D18` | 0 | 13 at t1 | small HP | none | big HP | small HP |
| `$0D18` | 0 | 13 at t64 | small HP | none | big HP | small HP |
| `$0D18` | 0 | 13 at t65 | none | none | small HP | small HP |
| `$0D58` | 0 | 13 at t65 | small HP | none | big HP | small HP |
| `$0D18` | 0 | 7 at t32 | small ammo | none | big ammo | small HP |
| `$0D18` | 7 | 13 at t64 | small HP | small ammo | big HP | big ammo |
| `$0D18` | 13 | 7 at t64 | small ammo | small HP | big ammo | big HP |
| `$0D58` | 13 | 0 at t65 | none | small HP | small HP | big HP |
| `$0D18` | 13 | 13 at t64 | small HP | small HP | big HP | big HP |

## Why the second hit matters

On the US cartridge, the collision path writes the weapon column at
`$04:CF03`. [The defeated body](../native-code/x3/x3-shared-07d508.md)
reads `$1F2F` at `$07:D553` after the last burst check. The other target
can update this shared byte during the countdown. Even on t65,
`$0D18` acts before `$0D58`. A column 13 hit against the first slot
can change the second slot’s pending reward. A hit against the second
slot in that pass is too late to affect the first. The historical
`Victoroid.OnDamaged` chooses a private `dropRow` at the fatal hit.
`UpdateDefeat` passes the saved row to `X3WeaponDrops.Roll`.

| Observation | Different out of 24 |
| --- | ---: |
| remainingHP | 0 |
| bodyPosts | 0 |
| draws | 0 |
| rngWord | 0 |
| item | 14 |
| release65 | 24 |
| release66 | 0 |

The CPU makes 22 body queue requests during the countdown and clears the
slot via `$02:D917` on t65. For .NET the corresponding observations are
visible steps and `MarkedToRemove`. These flags describe different layers
of the two engines. They do not establish a rendered pixel, a final removal
time or the first moment at which the slot could be allocated again.

## Scope and reproduction

1. The CPU uses both ordinary stage 04 markers at (704,1968) and (928,1952)
   with the original foreground. Supply the two slots in X order, camera
   (688,1808) and stationary player (816,1919). Initialize each body and
   run one active enemy pass before t0. Supply the same pellet rectangle
   at the selected target for each column. Execute `$00:D9CB` through the
   enemy pass ending before `$00:D9D8`. There is no write to `$1F2F`
   by the test. The second target starts with its native 30 HP.
2. The .NET 9 comparison uses the in-memory CommonEnemyIntegrationTests
   setup and two bodies. Call `Sprite.Hurt` with matching X3 weapon columns.
   Only the defeated actor’s PreThink, DoFrame and PostThink advance.
   Inject the later hit before or after that step according to slot order.
   The historical recording used prebuilt test assemblies. This scenario
   isolates selection after damage and omits weapon travel, a player route,
   the other actor’s movement, camera scrolling and pickup collection.
3. Hold the logic clock at 1 and supply seed 126 or 127 just before t65.
   The resulting single draws are 127 and 128. A separate CPU control in
   `test_x3_victoroid_drop` advances the clock to trigger a burst at t65
   before selection. It is outside this comparison.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_victoroid_drop.py` for the CPU replay.
   Add `--compare-managed` for a clean managed run. Use `--write` only
   with a fresh managed run to update the recording.

Both CSV files have no header. Each line holds `pairs`, defeated slot index
(0 or 1), lethal column, other column (−1 for none), other hit time, seed,
remaining HP of the second target, post or visibility count, t65 draws,
t65 RNG word, reward class (0 none, 1 small HP, 2 big HP, 3 small ammo,
4 big ammo), then release observations on t65 and t66.
