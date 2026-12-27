# X1 Bomb Been slot order across camera admissions

The stage $00 foreground and the fixed vertical limits of checkpoint 1 at $86:A80F are used throughout. The selected starting column is already in view at age 0. All later claims use the original scanner after the controller pass. Marker numbers and visit counts are decimal. A claim is the creation of a pending record. Its first controller step comes one visit later.

## Observed reservations

The first pair of addresses belongs to the first bomb of the newly admitted carrier. The following pair belongs to the next projectile requested by any of the selected carriers. Each trial name gives the initial marker, the second carrier's claim age and the control.

| Trial | Request age | ROM | XSharp | Next age | ROM | XSharp | Changed rows / total |
|---|---:|---:|---:|---:|---:|---:|---:|
| order_57_68_legs | 184 | $14A8 | $14A8 | 187 | $1468 | $1468 | 0 / 1242 |
| order_57_69_legs | 185 | $1468 | $14A8 | 187 | $14A8 | $1468 | 42 / 1242 |
| order_57_70_legs | 186 | $1468 | $1468 | 187 | $14A8 | $14A8 | 0 / 1242 |
| order_57_69_stock | 185 | $14A8 | $14A8 | 187 | $14E8 | $14E8 | 0 / 1242 |
| order_64_45_target | 161 | $14A8 | $14A8 | 164 | $1428 | $1428 | 0 / 1274 |
| order_64_46_target | 162 | $1428 | $14A8 | 165 | $14A8 | $1428 | 37 / 1274 |
| order_64_47_target | 163 | $1428 | $1428 | 166 | $14A8 | $14A8 | 0 / 1274 |
| order_57_69_early | 185 | $1468 | $1468 | 187 | $14A8 | $14A8 | 0 / 1242 |
| order_64_46_early | 162 | $1428 | $1428 | 165 | $14A8 | $14A8 | 0 / 1274 |

The two central timings also test whether the inherited fractions persist to the first floor contact of the new carrier's projectile.

| Trial | ROM age | ROM X | ROM Y | XSharp age | XSharp X | XSharp Y |
|---|---:|---:|---:|---:|---:|---:|
| order_57_69_legs | 205 | 4166 | 361.25 | 205 | 4165.5 | 361.5 |
| order_64_46_target | 173 | 4471 | 329 | 173 | 4471 | 329.75 |

## Two carriers with player action updates

The marker at $85:84A0 (57) starts at (4192,286). The player starts idle at (4064,352) with ground contact. Hold Right for 69 visits, Left for one, then Left with Dash for 26 and release. The camera advances from (3936,256) to (4032,256), crossing the $85:84B7 column (60) on visit 69 with player X=4160.53125. Its controller runs on 70. The earlier claim starts X with fraction 240/256. The later claim inserts one neutral visit before Right.

The native movement trial runs $80:E559, the $81:813C contact sample, $81:8258 action dispatch, $81:818F facing publication and $81:9D5D terrain resolution. The initial values are supplied once. No subsequent position, action, timer or velocity is forced. The surrounding player wrapper, a secondary contact input and secondary background updates are isolated. This is a bounded controller experiment. It establishes no route from reset.

The stock trial has $1F99=0. The player stops at X=4120.875, to the right of the first carrier. Its first two bombs plant on the road. The legs trials deliberately grant $1F99=$08 in the intro. This is a synthetic equipment state. The leftward dash beginning at 71 in the claim-69 case puts the player at X=4069.1796875 on 114. The carrier aims left. The second projectile falls below the road and leaves $1468 on 185. The next reservation consumes the same record with fractions (128,192) and velocity (−384,2880). The third bomb of marker 57 requests a slot on 187.

## Three carriers with supplied target coordinates

The second setup starts marker 64 ($85:84D6) at (4528,272). Target X starts at 4384, moves 44 visits at 376/256 pixels per visit, holds two and retraces the displacement. Y stays at 272. These target coordinates are artificial. Walking and jumping controls on the original foreground reach an unmodelled device boundary at $81:8526 on visits 7 and 23 respectively. Both controls stop there.

With the middle timing the native camera reaches (4320,256) on 46. Marker 67 at $85:84ED runs on 47. Reversal claims marker 60 on the left on 49 and its first update is 50. The first projectile of 64 drops through the gap X=4384..4415. Its removal and the first request of 67 coincide on 162, recycling $1428 with fractions (0,64). Marker 60 requests its first projectile on 165. Moving the claim by one visit tests each side of the boundary.

## Controller ordering and limits

The ROM test traces each cleanup store at $82:83A5 and every successful request at $82:A043 with the current direct page, shot ordinal and actual slot address. $80:D257 runs projectiles before $80:D271 visits the carriers. $80:D28A then updates the camera and $80:9A9D scans newly exposed columns after the scheduler returns.

The .NET 9 fixture uses the real BombBeen and BombBeenBomb controllers with original object slots. It supplies the integer player positions and marker dispatch times, checking the coordinates against native rows. It uses stationary collision classes checked on the original foreground and inert animation sequences. In the ordinary controller order DoFrame can request the next slot before the old owner retires in PostThink. The early trials advance only that outgoing bomb before the reservation on the same visit. They verify its own death event frees the slot. No manual reassignment is made.

The affected cases test one actor ordering under explicit constraints. They do not measure managed player input, managed marker admission, a complete game loop, rendering or other titles. The stock trial is the equipment control for the particular buttons above. Live reachability of a conflicting request under ordinary intro conditions remains open.

Both CSV files use the column order in `native.csv`. The historical `managed.csv` omits the header. A marker with ordinal −1 identifies a body after its first dispatch. Child ordinals start at zero. Phase −1 means absent, and phase 0 means a reserved child awaiting initialization. Body addresses are outside the comparison and stored as zero. Addresses and phases are decimal. X, Y, VX and VY use 1/256 pixel with right and down positive. Target and camera coordinates use integer pixels. `comparison.json` keeps the input hashes and selected request and first-floor samples.

Set `XSHARP_TEST_ROM_X1` to the approved image for a native replay. The fresh managed comparison also requires .NET 9.

```sh
python -B tools/parity/native_bomb_slot_order.py
python -B tools/parity/native_bomb_slot_order.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_bomb_slot_order.py
```
