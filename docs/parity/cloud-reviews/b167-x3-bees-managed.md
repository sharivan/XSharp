# B167 · Charged Bomb admission and the two damage clocks

In the `b278f85d` [compiled control](../../../tools/parity/test_x3_b167_bees_managed.py)
the two children first debit overlapping Crablasters at t49 and t52.
The [USA CPU control](b167-x3-bees.md) reaches them at t53 and t59.
The first discrepancy is already visible in t1.

## Check both sides of PostSpawn

With Shot held, `TickOnlyWeaponInput` requests one cursor per visit.
Each `X3ParasiticBombWeapon.OnSpawn` sets the intended position.
The first two cursors appear at (−16,−20), (−16,+20) and the next
two at (+16,−20), (+16,+20) relative to the standing player.
`Entity.OnPostSpawn` calls `ApplyInitParams(postSpawn: true)`.
After `PostSpawn` all four measure (0,0) on their creation visit.
For both children the same two observations give (−14,−4) and
(−17,−2). The latter is the origin supplied by `SpawnBomb`.

| Event | USA | Held input | Four direct attempts at t1 |
| --- | --- | --- | --- |
| Cursors admitted | Four t1 | One each t1–4 | Four t1 |
| First two target reservations | 3, 7 | 5, 6 | 5, 5 |
| Lock | 17, 23 | 17, 20 | 17, 19 |
| Child admission | 34, 40 | 33, 36 | 33, 35 |
| Pursuit | 44, 50 | 42, 45 | 42, 44 |
| Damage | 53, 59 | 49, 52 | 49, 51 |

The direct variant calls `TryFireSelectedWeapon` four times instead
of advancing weapon input. Both compiled variants spend 256 units
per child and finish at 6656. Restoring just the two child origins
to (−14,−4) after `PostSpawn` with ordinary held input gives t50
and t53. Neither intervention explains the full difference.

## Arming, lethal hits and release

`UpdateBee` advances `Origin` before testing cursor overlap.
Supply the first child at relative X −67 or −68, Y −4, velocity
(−4,0) before t47. Both variants arm and deal 5 that visit, at X −71
and −72 respectively. The CPU tests the incoming X. Its −67 variant
waits one visit and its −68 variant opens immediately.

| Starting HP | Compiled after t49 | Compiled after t52 | USA after t53 | USA after t59 |
| --- | --- | --- | --- | --- |
| 12,12 | 7,12 | 2,12 | 7,12 | 2,12 |
| 5,12 | 0,12 | 0,7 | 0,7 | 0,2 |
| 6,12 | 1,12 | 0,12 | 1,12 | 0,7 |

Each compiled hit targets only one receiver here. The lethal
case loses the extra debit seen in the CPU scan, as for the
[ordinary shot](b167-x3-bomb-managed.md). Releasing Shot at t49,
the first eligible compiled visit, removes all six active weapons
before either receiver takes damage. Both remain at 12 through t62.
Releasing on the corresponding CPU visit t53 still gives both hits.

## Reproduce

Use `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_DRILL_B2_MANAGED`
with the private `b278f85d` ordinary receiver projection. From
`tools/parity` run `python -B -m unittest -v test_x3_b167_bees_managed`.
That build retains logical Crablaster sequences and collision metadata
with placeholder images. It excludes `X3GravityWellLightTests.cs`
because `StepGravityPlatform` is missing (CS0103). The adapter supplies
an empty 49-frame sequence and reads the 240-byte timing and pointer
area at `$3F:8459` and 256-byte movement area at `$06:E10E` through
private standard input.

The probe uses `LadderGapPhysicsTests.PrepareCrablasterHost` and a
fixed invincible left-facing player. It restores charge
`(140,8,1,1,4,1,1)` and seeds Shot held. Both receivers enter at
(−83,−4) before t2. Visits run in weapon slot order, then the two
receiver bodies. Eight runs cover 496 visits and 48 births. This
isolates the compiled methods from room scheduling, charge buildup,
rendering and ordinary player motion.
