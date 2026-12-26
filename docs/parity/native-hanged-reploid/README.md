# Hanged Reploid support and head priority in X2

Zone selection differs in 41 of 243 trials. Each row combines consecutive integer Y positions with the same native outcome and managed selection. Both endpoints are included. The [complete intervals](comparison.json) retain every trial.

| Step | Shot Y | Native | Managed | Count | Native routine/state/step | Item selector called |
| ---: | ---: | --- | --- | ---: | --- | ---: |
| 0 | 810–813 | None | None | 4 | 2/8/2 | 0 |
| 0 | 814 | Support | **None** | 1 | 2/8/10 | 0 |
| 0 | 815–861 | Support | Support | 47 | 2/8/10 | 0 |
| 0 | 862 | Support | **Head** | 1 | 2/8/10 | 0 |
| 0 | 863–872 | Head | Head | 10 | 2/8/12 | 0 |
| 0 | 873 | Head | **None** | 1 | 2/8/12 | 0 |
| 0 | 874–890 | None | None | 17 | 2/8/2 | 0 |
| 6 | 810–813 | None | None | 4 | 2/8/6 | 0 |
| 6 | 814 | Support | **None** | 1 | 2/8/10 | 0 |
| 6 | 815–844 | Support | Support | 30 | 2/8/10 | 0 |
| 6 | 845–861 | Head | **Support** | 17 | 4/4/6 | 1 |
| 6 | 862–872 | Head | Head | 11 | 4/4/6 | 1 |
| 6 | 873 | Head | **None** | 1 | 4/4/6 | 1 |
| 6 | 874–890 | None | None | 17 | 2/8/6 | 0 |
| 8 | 810–813 | None | None | 4 | 2/8/8 | 0 |
| 8 | 814 | Support | **None** | 1 | 2/8/10 | 0 |
| 8 | 815–844 | Support | Support | 30 | 2/8/10 | 0 |
| 8 | 845–861 | Head | **Support** | 17 | 4/4/8 | 1 |
| 8 | 862–872 | Head | Head | 11 | 4/4/8 | 1 |
| 8 | 873 | Head | **None** | 1 | 4/4/8 | 1 |
| 8 | 874–890 | None | None | 17 | 2/8/8 | 0 |

## Controlled shot

Reach state 8 from the original hanging actor by applying a body hit and running `$00:D211` to step 0, 6 or 8. The actor stands at (374,872) with facing byte `$2B`. Hold player X at 324 for steps 0 and 6, or 341 for step 8. Clone each state before every trial. The ID 2 projectile in slot `$1118` uses descriptor `$06:B5EA`, shot X=374, facing 0 and integer Y from 810 through 890. Its offset (−6,0) and half extents (19,9) give an absolute box at (349,Y−9) of size 38 by 18.

The [native response](../native-code/x2/x2-shared-01c192.md) is identified by the actual branch taken. The .NET fixture calls `HangedReploid.SelectHitZone` with the same box and state using the existing collision library. Positions are supplied independently. There is no managed weapon movement, attack resolution, item draw or enemy update in this comparison.

## Two effects to test independently

- **Order.** At step 0, the support owns 814–862 and the head owns 863–873. At steps 6 and 8 the support owns 814–844 and the head owns 845–873. The shared interval 845–862 changes winner. Use Y=859 to distinguish the two orders away from the edges.
- **Edges.** Test 813/814/815, 844/845, 861/862/863 and 872/873/874 separately. At 862, an exclusive support edge can hide the order mismatch at steps 6 and 8. Do not add the number of order changes and boundary changes as independent differences.

At step 0 the support routes to step 10 and the head to step 12. The effect request also occurs on the step 0 miss. At steps 6 and 8 a head hit reaches routine/state 4/4, issues command `$23` and calls the item selector. Initial word `$00D0` becomes `$02D2` and the first item word is `$0202`. These are native requests. The JSON records the post-dispatch values of the routine, state, step, burst and item calls, item word, RNG word, support link, HP byte and command number. The zone codes are 0 none, 1 support and 2 head.

## Verification

Run `python -B tools/parity/native_hanged_reploid.py` with the pinned X2 image. Use `--compare-managed` to recompile the original selector in a temporary .NET 9 project and check the existing small-box controls. Use `--compare-managed --write` to publish a reviewed measurement.
