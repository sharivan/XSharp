# B167 • Hamma Hamma's contact policy in XSharp

The [X3 console tests](b167-x3-hamma.md) separate a vulnerable
primary region from a reflecting region above it. On the ordinary
guard in `ca446c28` and `b278f85d`, XSharp reflects a shot **at the center** and
misses the shot **28 pixels above**. The difference appears on
first contact, before any recovery timer can matter.

The [managed test](../../../tools/parity/test_x3_b167_hamma_managed.py)
uses 64 isolated cases. All start at 31 HP. The results below hold
for either actor heading.

| Initial location, ordinary actor | Ordinary Fang, CPU / host | Charged Fang, CPU / host |
| --- | --- | --- |
| Center or four pixels toward the front | 29 / reflect | 25 / reflect |
| Four pixels behind | 29 / 29 | 25 / 30 |
| 20 pixels above | 29 / reflect | reflect / miss |
| 24 or 28 pixels above | reflect / miss | reflect / miss |
| 40 pixels above | miss / miss | miss / miss |

Numbers give HP after the call. A reflection leaves 31 and spends
the projectile's current eligibility. A miss also leaves 31 but
does not change the weapon. The subtype-two center control gives
30 on both sides, for either drill.

## First different decisions

* `HammaHamma.GetHitbox` supplies the 34 by 32 primary region. This
  actor inherits `OwnsWeaponCollisionPass=false`. The drill tests
  its own hitbox against that single box. Both positions 24 and 28
  pixels above the origin fail before any upper response could run.
* The ordinary `EnemyDefense.FrontalShield` profile makes
  `ContentEnemy.OnTakeDamage` compare weapon X to actor X. Equality
  counts as front on either heading. The CPU uses the primary
  rectangle at equality and row 2 accepts either direction.
* Behind the actor, `HammaHamma.GetWeaponDamage` specializes only
  the floor guard. The ordinary type falls through to the base
  implementation. The observed charged debit is one, the raw
  `X3TornadoFangWeapon.GetBaseDamage` value. Row 2 on the CPU
  removes six. The floor guard uses row $0F in both cases.

## Linked contact

At (0,−14) on the ordinary body the test invokes `Launch(false)`.
The resulting mace points to its actual owner at relative position
(+1,−26) facing left or (−1,−26) facing right. Both the body and
the mace pass the drill's overlap predicate before either call.
Giving the mace the first call as in the CPU ordering reflects
both shots. The body predicate is then false. Moving only the
frame counter to 15 and 16 changes the charged predicate from
false to true at 16. The ordinary shot remains disabled.
`HammaHammaMace.OnTakeDamage` selects row $0D. The charged
`Reflect` records a deadline. The
[CPU reflection control](b167-x3-scanner.md) still finds the
weapon gated after 17 updates even if a receiver follows it.

This is an eligibility test. The managed probe supplies contact
order, holds weapon geometry fixed and calls `Hit` only after
`CanHit`. It does not predict the order of the engine partition,
whole-stage movement, a second damage callback at 16 or controller
animation. The independent CPU test includes the actual hostile
projectile and enemy walkers.

## Reproduction

Both `ca446c28` and `b278f85d` reproduce the results across 64
observations per build. The private `b278f85d` test project excluded
only `X3GravityWellLightTests.cs` because `StepGravityPlatform`
was unresolved (CS0103). The engine and selected test host used
their original source from that revision.

Use a trusted .NET 9 build including XSharp.Tests, XSharp.Enemies.Common,
XSharp.Enemies.X3 and their dependencies. The private test build
compiles unchanged enemy source with HammaHamma.json under its
usual resource name. It retains frame indices, timing and hitboxes
with zero palette values and empty one-pixel frames. It uses the
existing `LadderGapPhysicsTests.PrepareDrillReceiver` test host
and no rendered assets. The variable `XSHARP_TEST_X3_HAMMA_CA_MANAGED`
selects `ca446c28`. Use `XSHARP_TEST_X3_HAMMA_B2_MANAGED` separately
for `b278f85d`.

```sh
cd tools/parity
python -B -m unittest -v test_x3_b167_hamma_managed.HammaCA
python -B -m unittest -v test_x3_b167_hamma_managed.HammaB2
```
