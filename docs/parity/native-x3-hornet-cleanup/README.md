# X3 Blast Hornet projectile retirement

With the owner entering defeat **after projectile initialization**,
2 of 6 paired cases differ. In a separate control with
defeat supplied **before initialization**, 3 of 3
cases differ. Each row compares one projectile and two scans. An em dash
means no matching event was recorded during those scans.

| Role | Case | SNES removal | SNES command | SNES effect | XSharp removal | XSharp command | XSharp effect | First difference |
|---|---|---|---|---|---|---|---|---|
| Volley | Left | t2 | `$23` t2 | (60, 110) | t2 | `$23` t2 | (60, 110) | — |
| Volley | Right | t2 | `$23` t2 | (124, 110) | t2 | `$23` t2 | (124, 110) | — |
| Volley | Early, right | t2 | `$23` t2 | (124, 110) | t1 | `$23` t1 | (124, 110) | t1 |
| Bee | Left | t2 | `$23` t2 | (66, 142) | t2 | `$23` t2 | (66, 142) | — |
| Bee | Right | t2 | `$23` t2 | (109, 144) | t2 | `$23` t2 | (109, 144) | — |
| Bee | Early, right | t2 | `$23` t2 | (109, 144) | t1 | — | — | t1 |
| Tracker | Left | t2 | `$23` t2 | (84, 101) | t2 | — | — | t2 |
| Tracker | Right | t2 | `$23` t2 | (100, 101) | t2 | — | — | t2 |
| Tracker | Early, right | t2 | `$23` t2 | (100, 101) | t1 | — | — | t1 |

## Where the order changes

The [native cleanup](../native-code/x3/x3-shared-08a2fa.md) starts at
`$08:A1DA` only for an active projectile. If `$1F54=4`, it sets role 6,
then jumps through the retirement table. At `$08:A506` a single call
to `$04:D6E0` queues command `$23` before attempting to reserve a small
effect. Success writes ID 2, parameter 5 and the integer shot origin.
Failure still reaches `$08:A50A` and clears the projectile. There is no
bee return or tracker expiry callback on this route.

In the historical managed run, `BlastHornetProjectile.OnThink` reaches
`Interrupt` before the role switch. Once the shot has initialized, the
volley and bee each request an explosion at the same coordinates as the
ROM for both facings. The tracker is removed without the explosion or its
command. This difference concerns the command request and effect slot.
The fixture records neither audio playback nor rendered pixels.

The **early** control asks what happens if defeat is already visible on
the first visit. Native `$08:A112` initializes the shot without testing
`$1F54`. XSharp evaluates the interruption on the first call. This can
also change the bee position because its first controller visit normally
replaces the launch origin with an orbit point. No room route is known
to produce this timing. These controls are independent of shield hits.

## Setup

- SNES. Supply body D=`$0D18` at (92,125), facing left or right, and X
  at (114,108). Choose one real producer, `$39:A1DA`, `$39:A1A1` or
  `$39:A211`, with a free projectile slot. Advance the real `$00:DC59`
  sweep twice and supply `$1F54=4` before t2, or t1 in the early cases.
  There is room for the effect in this comparison. The separate CPU
  capacity test holds 39 or 40 of the 40 small effect records.
- XSharp. Use the .NET 9 test host with empty sequences. Set the owner
  alive with the same origin and facing. Launch one shot through
  `BlastHornetProjectiles.Launch` at the corresponding producer position.
  Set the owner state to Defeat before the chosen visit. Run the actual
  entity methods through PostThink unless already marked for removal.
  Count command requests with `NativeSoundRequested` and the pending
  `ExplosionEffect` in the entity collection. The effect itself never
  advances. Player and boss movement, the lethal hit, full-room timing
  and managed saturation are excluded.

Each CSV has no header. The scenario key precedes
visit, x, y, removed, command, effect, effectX, effectY, returns, expired, locked. The command belongs to the current visit. Effect
presence and origin persist until the end of the window. Removal means
a cleared native status or a managed removal mark. Return counts and
tracker flags are sampled on the owner.
