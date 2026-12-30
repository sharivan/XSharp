# B167 · Spending the last unit removes the compiled children

The [compiled budget control](../../../tools/parity/test_x3_b167_bees_reserve_managed.py)
changes energy and slot availability in the
[held-input setup](b167-x3-bees-managed.md) at `b278f85d`.
With one or two units at launch the host leaves both Crablasters
at 12 HP. The [CPU control](b167-x3-bees-reserve.md) ends at
2 and 12 HP in both cases. The player holds Shot throughout.

## Leave one subunit after the debit

One complete charge unit here is 256. These are initial host
energy amounts. Child times record actual admission.

| Energy | Children | Damage visits through t62 |
| --- | --- | --- |
| 255 | No cursors | None |
| 256 | t33 | None |
| 257 | t33 | t49 |
| 512 | t33, t36 | None |
| 513 | t33, t36 | t49, t52 |

With 256 at entry, only the first cursor and child remain after t33.
With 512, the first two cursors and both children remain after t36.
In each case the following visit leaves the active set empty.
`X3ParasiticBombWeapon.UpdateCursor` kills the cursor at zero energy.
`UpdateBee` requires a live, valid cursor. Leaving one subunit keeps
the existing child eligible. The second cursor is still locked on
t36 in the 257 case because `SpawnBomb` requires at least 256 for
another admission. A separate 256 refill before t37 after exhaustion
restarts four cursors on t37–40 and gives no damage through t62.

## Hold slots before t33

All three controls start at 7168 energy. The harness assigns
temporary pool owners to empty weapon slots without creating
additional entities.

* Occupying all five residual slots keeps both targeting cursors
  in Lock and energy at 7168 through t62. The native miss at t34
  still spends one unit and enters the waiting state.
* Leaving only `$12D8` free grants that slot twice. The first
  child appears on t33, hits on t49 and the second takes the same
  address on t50. Only one hit has occurred by t62.
* Releasing all five after the initial miss, before t34, grants
  `$11D8` at t34 and `$1218` at t36. Damage follows on t50 and t52.

## Reproduce

Use `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_DRILL_B2_MANAGED`
for the same private `b278f85d` ordinary receiver projection.
From `tools/parity` run
`python -B -m unittest -v test_x3_b167_bees_reserve_managed`.
The probe imports the held-input program and adds only the new
scenario selection and energy or slot operations. Both injection
points must occur exactly once. Nine runs cover 558 visits.

The .NET 9 projection omitted `X3GravityWellLightTests.cs` due to
CS0103 on `StepGravityPlatform`. It uses logical collision metadata,
placeholder images and a blank bomb sequence. As in the original
control, timing and movement data arrive through private standard
input. The player stays fixed. The weapon walker and the two receivers
run explicitly. Slot pressure and the refill are supplied controls.
