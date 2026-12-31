# P02. Live Frost Shield receiver scans

The [visibility check](p02-x3-live-motion.md) exposes both accepted
and rejected draw requests. The collision pass uses the actor state
at the moment of the request. It reads the previous submission bit
for the Earth Commander body and rotor. At 265 the body still has
that bit clear. At 395 both receivers check their weapons before
the new visibility decision rejects the draw.

The platform compares X before the terrain correction. Using the
post-update height would change that input at 104, 498 and 509.
On the recovery visit at 349 the projectile checks and pickup run
before the enemy pass stops. The first resumed enemy pass at 358
still skips projectile checks.

## US CPU

The scans at 290 and 720 visit the rotor, Crablaster and commander
body in this order. The destroying hits leave the shield enabled until
the following weapon update. `$04:D784` repeats the winning overlap
test for the impact point. Both overlap values match the nested
`$04:CC5C` comparison. The second hit stops the Crablaster scan at
the first weapon. The next receiver still tests both weapons.

| Update | Weapon comparisons by receiver | Impact X, Y | Disabled on the next visit |
| ---: | --- | --- | ---: |
| 290 | 1, 1, 1 | −3, −15 | 8 |
| 720 | 2, 1, 2 | −5, −15 | 8 |

## XSharp

The Release calculation takes live actor motion and controller state,
including the weapon's disabled byte and hitbox. It rebuilds 1,206
direct pairs, 361 receiver scans and 392 nested comparisons through
733. They agree with the CPU observations and account for 4,477,620
master clocks, including 21,050 on update 733. The scoped runs passed
134 Python and 429 Release tests. The previous export passed 428
Release tests and skipped one optional sensitivity check.

The mixed calculation still needs display service inputs and other
actor internals. The independent run remains one update ahead at 734.
