# B167 · Ray Splasher before release and after a kill

X3 USA. **The held charged orb is eligible on the first shot visit.**
Its display byte is zero. A Crablaster at the future release point
loses 9 HP, from 12 to 3. The orb bursts on the next visit, interrupting
the shot before it can emit a ray.

The [CPU controls](../../../tools/parity/test_x3_b167_ray.py) select
weapon 10 for a stationary, left-facing player at (2495,1439).
Level 4 requests a charged release. Count t1 at the first shot input
through `$00:D98B`, including the weapon update in that same pass.
Each target is an ordinary `$11` body initialized through `$07:B68F`.
Use 12 HP normally and reduce to 1 only to put a lethal hit on the same
path. Insert each body immediately before the indicated visit.

## First contacts and the order of work

* The charged orb at `$10D8`, ID `$14`, starts at (2497,1395) with
  `+$0E=0` and `+$30=0`. At t1 `$01:B7B6` precedes the enemy scan.
  The [shared scanner](b167-x3-scanner.md) reads row 2, column `$14`
  at `$06:E571` from `$04:CF0E`, M=8, X=16 and DBR=6. Surviving
  damage sets mode 8 and gate 1. `$01:B890` runs at t2, leaves mode
  10 at (2505,1395) and t3 clears the record.
* In separate trials without the earlier body, the orb still debits
  9 at t2 and t36 while held, at t37 when the action first reaches 2,
  at t38 at Y 1392 and at t61 at Y 1360 when action reaches 4.
* The ordinary arm `$0B` has gate 1. At t7 `$01:A210` creates `$1C`
  in `$1118` at (2481,1435) **after** the enemy gate `$00:D9CB`.
  At t8 the Crablaster at (2465,1438) checks this slot before
  `$01:A243` moves it. Column `$1C` at `$06:E579` debits 5.
  The charged ray uses the same cell at t71 with the body at
  (2473,1383), after the weapon update.
* Setting receiver `+$30` on the first of two overlapping bodies
  lets the second take that hit. Forcing row 1 instead gives response
  0, sets the high HP bit and spends the shot. Forcing row 13 gives
  response 128, mode 4 and gate 1, with unchanged HP on both bodies.
  Neither row is claimed as the normal Crablaster pose.

At t69 the charged orb and its first ray occupy (2497,1360) before
the enemy walk. Two bodies at the same position let the first target
determine ownership of the second debit.

| Initial HP in slot order | First debit | Second debit | HP after t69 |
| --- | --- | --- | --- |
| 12,12 | Orb | Ray | 3,7 |
| 1,12 | Orb | Orb in mode 6 | 0,3 |
| 12,1 | Orb | Ray | 3,0 |

In the middle case the unspent ray kills the second body at t70.
The same order applies at isolated ray contacts. A first body at
1 HP leaves mode 6 with gate zero for a second debit. A first body
at 12 HP spends the hit, leaving the second untouched.

## How long does a stationary impact remain eligible?

The tests remove the emitter immediately after the selected ray
hit to suppress later spawns. They add a fresh body to an independent
copy at each boundary. Position remains fixed. After a surviving
hit the second body loses nothing in all four probes per ray.

| First lethal contact | Last sampled hit in mode 6 | Hit in mode 10 | First miss | Slot free |
| --- | ---: | ---: | ---: | ---: |
| Ordinary ray t8 | t30 | t31 | t32 | t40 |
| Charged ray t71 | t93 | t94 | t95 | t104 |

At `$01:A2FF` mode 10 starts on t30 and t94 respectively.
`$01:A316` increments `+$30` one update later. The ordinary
ray executes after the enemies and the charged ray executes before
them. Thus each final contact still sees gate zero. The orb has its
own shorter window. After a lethal t2 contact a new body can lose
9 HP during the t3 burst in mode 10. At t4 the slot has cleared.

Run `python -B -m unittest -v test_x3_b167_ray` from `tools/parity`
with `XSHARP_TEST_ROM_X3` set. These are scheduled CPU visits with
supplied clocks and target entries, independent of movie timing,
interrupts and rendered visibility.
