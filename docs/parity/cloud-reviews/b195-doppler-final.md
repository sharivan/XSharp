# B195 · The second form keeps the admitted body

ENG-20261229-15, R48, X3 USA. The stage program supplies one placement,
`$5E/00` at (1984,2576). The second form is a change to that live actor.
The moving scan does not need to find a separate `$5F` event.

## Which slot changes

Use the [hatch control](b194-doppler-hatch.md) through visit 192 with
the ordinary player, item and enemy walkers. The first enemy slot `$0D18`
still holds `$02/05` from compact record `$FA6B`. The next slot `$0D58`
contains `$5E/00`, secondary and tertiary 4 and 4. Both `$1F1F=$0D58`
and the body link at `$0D64=$FA98` persist across both openings and
the intervening lethal response. The occupancy byte `$7E:FA98` stays 1.

Each phase below has its own visit zero. The two openings run the enemy
and effect walkers with the player held at X 1856, grounded. Grant the
window and resource workers as in `test_x3_sigma_opening`. The defeat
phase uses the projectile rectangle, HP seed of 1, synthetic fade color
and independent palette worker statuses from `test_x3_sigma_defeat`.
The initial placement and body address are carried through unchanged.

| Phase | Local visit | Observation |
| --- | ---: | --- |
| Cap opening | 0 | First isolated update after publication, secondary and tertiary 4 and 6. |
| | 32 | Request `$32` via `$02:FCB1`. The `$30` worker runs from 124 to 449 inclusive. |
| | 500,566 | Start the refill state, then enter combat at (2000,2720) with HP `$A0`, damage row and `$1F57` both 31. |
| Lethal hit | 0 | Controlled contact through `$04:CF5C`. |
| | 698 | `$05:97F1` writes `$5F` at `$0D62`. The actor word is 1, secondary and tertiary are zero, subtype remains 8. No linked parts yet. |
| Kaiser opening | 0,17,27 | The resource waits reach secondary 2 and 4. |
| | 28 | `$05:9A28/2B/2E` request three `$44` parts in `$0D98`, `$0DD8`, `$0E18`. Subtypes are 4,0,2 in order. Each word at offset `$3E` points to `$0D58`. |
| | 128,761 | Request `$33`, then reach refill state. |
| | 827 | Enter combat at (1972,2688), HP `$A0`, row 32. All three parts show activity 1 and primary 2. |

`test_x3_doppler_final` uses the same opening, contact and defeat helpers
as the isolated `$0D18` tests. Their optional body and link parameters
only select the addresses read or targeted by the test. Allocation still
runs on the CPU. See the [transition](../native-code/x3/x3-shared-05979c.md) and
[part requests](../native-code/x3/x3-actor-44.md).
These controlled counts do not predict elapsed video frames or a
particular player route.

Run from `tools/parity` with the pinned private USA image in
`XSHARP_TEST_ROM_X3`.

```sh
python -B -m unittest -v test_x3_doppler_final test_x3_sigma_opening test_x3_sigma_defeat
```
