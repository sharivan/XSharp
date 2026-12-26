# X3 reward selection and slot admission

The CPU comparison uses the US revision and the managed comparison invokes
`X3WeaponDrops.SelectRow` and `Roll` directly. Neither side simulates a level.
The 25 literal long calls to `$04:D5E5` supply ten distinct row numbers.

- **Rows with producers** had 0 differences over 2,560 draw inputs.
- The indexed selector had 0 differences over 190 distinct input pairs.
- With 15 or 16 occupied slots there were 0 differences over 512 extra draws.
- **Synthetic row 9** had 65 differences over 256 inputs.
  Its first differing byte was 191. No tested producer selects it.

## What the table counts

Each count is the number of draw bytes producing that native result in an
empty pool. Comparison also checks the slot address and both coordinates.
These counts do not estimate how frequently a running game draws each byte.

| Input row | Empty | Small health | Big health | Small ammo | Big ammo | Life | Differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 191 | 40 | 0 | 24 | 0 | 1 | 0 |
| 1 | 0 | 60 | 85 | 50 | 45 | 16 | 0 |
| 2 | 190 | 42 | 24 | 0 | 0 | 0 | 0 |
| 3 | 220 | 0 | 0 | 24 | 12 | 0 | 0 |
| 4 | 128 | 88 | 40 | 0 | 0 | 0 | 0 |
| 5 | 178 | 0 | 0 | 48 | 30 | 0 | 0 |
| 6 | 160 | 0 | 0 | 0 | 0 | 96 | 0 |
| 7 | 0 | 128 | 128 | 0 | 0 | 0 | 0 |
| 8 | 0 | 0 | 0 | 128 | 128 | 0 | 0 |
| 9 (synthetic) | 255 | 1 | 0 | 0 | 0 | 0 | 65 |
| 10 | 190 | 33 | 0 | 33 | 0 | 0 | 0 |

The historical managed default applies row 0 to synthetic input 9. Native
row 9 has 255 empty results, then one small health. The direct synthetic
test of dispatch **result** 6 in [the allocator note](../native-code/x3/x3-shared-04d66f.md)
is a different control. No tested weight prefix generates result 6. In
particular, input row 6 produces only empty slots or extra lives.

## Reproduction and limits

1. `test_x3_drop_rows.selected_rows` executes the immediate arguments at
   14 sites and the conditional arguments at 11 sites with all 38 columns.
   The identical choices for repeated defaults collapse to 38 × 5 comparisons.
   Columns 13, 22 and 33 select row 7. Columns 7 and 16 select row 8.
   Every other tested column keeps the supplied default. The CPU reads
   `$1F2F` at the checked site. The managed fixture supplies an X3 attack
   of the same column. This does not establish when a live actor chooses
   its row relative to the final attack.
2. For byte i in 0..255, seed the RNG high byte with 171 × i modulo 256
   and the low byte with zero. Both tests check exactly one draw and
   end seed 257 × i. Compare the outcome of the actual CPU and managed
   allocators. The owner is at (118,72) plus fractions (58,127)/256.
   The native pool spans sixteen records from `$1518` at stride 48.
   A newly allocated pickup takes the destination fractions (167,61)/256.
   The last-vacancy and full controls use row 1, alternating occupied
   header words 1 and 256.
3. The historical .NET 9 fixture used prebuilt test assemblies, the
   CommonEnemyIntegrationTests memory sheets and original object slots.
   Release each reservation between draws. No physics, expiration, pickup,
   actor defeat, rendering or simultaneous allocation is measured.
4. Run `python -B tools/parity/native_drop_rows.py` with
   `XSHARP_TEST_ROM_X3` to replay the CPU comparison against the recording.
   Add `--compare-managed` for a clean managed run. Add `--write` to
   replace the recording after a fresh run.

Both CSV files have no header. The draw cases record the case, first and
last inclusive byte, item class (0..5 in table order), slot and X/Y in
1/256 pixels. The `selectors` case records the case, weapon column and
selected rows for default values 0, 2, 3, 4 and 5. All interval endpoints are checked.
