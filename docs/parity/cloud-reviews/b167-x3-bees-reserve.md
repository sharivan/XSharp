# B167 · Charged Bomb with fewer slots or one unit remaining

The USA [reserve control](../../../tools/parity/test_x3_b167_bees_reserve.py)
uses the [two-Crablaster setup](b167-x3-bees.md) with Shot held.
**One whole unit at t1 funds two damaging children in this run.**
There is only one successful energy write. Exhausting all free
weapon slots before t34 instead prevents both children and still
spends two units from a full bar.

## One or two units at t1

| Weapon word `$1FBD` | First write t34 | Second attempt t40 | Child slots | Damage visits |
| --- | --- | --- | --- | --- |
| `$4100` | `$C000` | Already empty, no write | `$11D8`, `$1158` | 53 and 59 |
| `$4200` | `$C100` | Writes `$C000` | `$11D8`, `$1218` | 53 and 59 |

The player, four cursors, children and both receivers run from t1
through t59, with receivers inserted before t2. Both cases reach HP
(7,12) and then (2,12). With one unit, cursor one spends the last
unit at t34. The second cursor already holds a target. Its cancellation
byte `+$3E` becomes 1 on that same visit and reaches 7 at t40.
The two unassigned cursors switch to primary `$0A` on t34 and clear
at t35. The second child takes the newly free third slot at t40.
With two units, those cursors switch to `$0A` only on t40, after
the second child has already claimed `$1218`.

At `$01:AF68` an empty energy field leads to incrementing `+$3E`
and returning carry set. The caller in state 6 at `$01:AE1C` does
not branch on this carry. Its next gate compares `$0A85` with
`$49` in byte mode and tests N at `$01:AE24`. With just the
cursor dispatch invoked, `$48` and `$C9` admit the child. `$49`
and `$C8` send the cursor back to 4 without a request or a debit.
The supplied bytes are at the dispatch boundary because the player
also updates this field.

## Which requests consume energy

* The t1 check at `$04:B786` needs a whole unit. `$4000` and
  `$40FF` give no attempts. `$4100` admits four at no cost.
  Starting a separate case just before t34 with `$C001` or `$C0FF`
  reaches the zero clamp at `$04:A58D` and writes `$C000`.
  Starting at `$C000` still creates the first child but skips the store.
* The first miss at `$04:B791` stops further cursor requests.
  With 0, 1, 3, 4 or 9 free words, the respective attempt counts are
  1, 2, 4, 4 and 4. All three counters `$0A0D/$0A55/$0A61` equal
  the grants, capped at four. The supplied holds have a zero active
  byte and a nonzero high byte. They block the word read at
  `$02:D8C9` while keeping unrelated weapons out of the walker.
* In the full-energy branch, leave zero or one slot before t34.
  The child allocator misses at `$01:B004` on both visits or only
  on t40, respectively. Each request still reaches `$01:AE35` and
  spends one unit. A miss retains the old child pointer at `+$39`.
  Supplying a stale link to an inactive record whose second byte is
  0 or 2 keeps the cursor in state 8. With 4 or 8 there instead, it
  reaches state `$0A` with timer 30 at t35 and 29 at t36.

## Boundary for the host

The `b278f85d` source in `NativeParasiticBomb.SpawnBomb` checks
energy and pool space before granting the child. In
`X3ParasiticBombWeapon.UpdateCursor` the transition from Lock
to Waiting depends on a non-null result. The observations above
come from CPU execution. No compiled low-energy behavior or natural
room occupancy is inferred here.

Set `XSHARP_TEST_ROM_X3` to the private USA image. In `tools/parity`
run `python -B -m unittest -v test_x3_b167_bees_reserve`.
