# B353 · Wolf Sigma's first two projectile patterns

The two head attacks address the same eight records as the hand. With all
records free, the nine-shot fan peaks at **4 occupied slots** and
the 64-shot sweep at **7**. The hand can delay either sequence.
During the sweep a single failed allocation pushes every remaining pair
member by three visits. A failed hand request loses that shot entirely.

This extends the individual [hand](../native-code/x1/x1-pool-f793-30.md),
[fan](../native-code/x1/x1-pool-f793-31.md) and
[sweep](../native-code/x1/x1-pool-f793-32.md) routine listings with the
actual shared scan order after [Jedi conversion](b353-jedi-conversion.md).
Run all six cases against X1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The results cover
229 committed hostile records, 4,270 live record visits through
release and 3,618 entries to the player contact service. Times, positions
and counters are decimal. Address pairs give SNES bus and headerless ROM offset.

## Starting point and allocation order

Use the conversion checkpoint after u1192 with the same actor at $0E68,
the two $6B hands and their inherited state. Keep the low player HP zero
and the main contact gate closed. The fan is the unmodified decision.
For the sweep hold only $1F43 at zero on u1193 and u1194, restore it to one
before u1195 and leave the random stream alone. These are alternative
first actions. Both reach their selection at u1196. The one-visit hold
instead chooses a hand command outside these measurements.

For each visit from u1197 run the hostile pool from `80:D24D` / `00524D`
through `80:D25A` / `00525A` if occupied, then the regular and small pools
from `80:D267` / `005267`. Keep the conversion case's service boundaries,
counter resets and fixed player. The hostile slot stride is $40 from $1428
through $15E8. An object born during the regular pass has age zero and
+$01=0. Its first hostile visit comes one scan later. This ordering allows
a release and another allocation in the same visit.

| ID | $80:F793 + 2 × ID | Bank $80 thunk | JSL target |
|---|---|---|---|
| $30 | `80:F7F3` / `0077F3` | `80:F8E4` / `0078E4` | `88:E89E` / `04689E` |
| $31 | `80:F7F5` / `0077F5` | `80:F8E9` / `0078E9` | `88:D0B3` / `0450B3` |
| $32 | `80:F7F7` / `0077F7` | `80:F8EE` / `0078EE` | `88:D13B` / `04513B` |

The head timer is +$33 and the index is +$38. The u1226 fan starts with index
eight and requests every 16 visits. The u1256 sweep starts with 63 and
requests every three. The hand also requests a $30 at u1248 and u1351
from x57 and x26 in the fan case, at u1250 and u1353 from x58 and x27 in
the sweep case. Each hand shot fixes Y at 112.

## Capacity controls

For the smaller capacities put $0100 in the first word of each unavailable
trailing slot. Allocation requires a zero word. Dispatch sees a zero low
byte and skips those entries. Peak counts exclude these reservations.
Rescues count isolated copies of the failing regular scan in which clearing
just the competing hand shot's header admitted the requested head shot.
The main trials retain all actual occupants.

| ID | Usable | Peak | Born head / hand | Failed head / hand | Rescues | Last birth u | New +$33 | Last release u |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| $31 | 8 | 4 | 9 / 2 | 0 / 0 | 0 | 1354 | 50 | 1396 |
| $31 | 3 | 3 | 9 / 2 | 2 / 0 | 2 | 1386 | 75 | 1428 |
| $31 | 2 | 2 | 9 / 0 | 4 / 2 | 0 | 1418 | 73 | 1460 |
| $32 | 8 | 7 | 64 / 2 | 0 / 0 | 0 | 1445 | 25 | 1461 |
| $32 | 6 | 6 | 64 / 2 | 1 / 0 | 1 | 1448 | 35 | 1464 |
| $32 | 5 | 5 | 64 / 2 | 14 / 0 | 3 | 1487 | 22 | 1503 |

* With three records $31 fails at u1258 and u1354, holding indices six
  and one. Removing $30 in $14A8 before each request admits that angle.
  With two records the hand itself fails on both attempts, without a retry.
* With six records $32 fails only at u1355 with index 30. The hand has
  occupied $1528 since u1353. Freeing that one slot restores the request.
  In the main case it succeeds instead at u1358 with parameter 15.
* On failure +$33 has already reloaded, and +$38 is unchanged. On the last
  success the index wraps negative, action +$02 clears and the new wait
  is sampled. Its value depends on which visit ends the volley. Keep
  processing the remaining shots after this change.

## Positions and lifetime

Signed 8.8 rates live at +$1A and +$1C. Each integration adds X and
subtracts Y from coordinates with low fractional bytes +$04 and +$07.
Allocation writes integer +$05 and +$08 and leaves those fractions
untouched. In a separate fork at the first integration, clear the two
fractions of just that record. Each first visit also has a direction
control toggling +$11 bit 6. All 73 flips reverse horizontal velocity
with unchanged vertical velocity, including zero-speed components.

### $31 fan

All nine start at (128,78) with bit 6 set. Read signed X then Y words
from `86:EE37` / `036E37` plus four times (12 + parameter), multiply both
by four and negate X only if the flag is clear. After ages 1–12 +$01
is two. Age 13 selects four without moving. The first integration is
age 14. Visible flight tests $D7B5 once per visit until +$0E becomes zero,
when the shot disappears before contact. Even with identical integer
origins the fraction control changes two first positions.

| Birth u | Slot | +$0B | Rates X,Y | Incoming fractions | First pixel | Zero fractions | Release u |
|---:|---|---:|---|---|---|---|---:|
| 1226 | $1428 | 8 | -1444, -1444 | (96, 64) | (122, 83) | (122, 83) | 1268 |
| 1242 | $1468 | 7 | -1228, -1636 | (0, 0) | (123, 84) | (123, 84) | 1281 |
| 1258 | $14E8 | 6 | -912, -1828 | (0, 0) | (124, 85) | (124, 85) | 1294 |
| 1274 | $1428 | 5 | -496, -1984 | (204, 212) | (126, 86) | (126, 85) | 1308 |
| 1290 | $1468 | 4 | 0, -2048 | (72, 40) | (128, 86) | (128, 86) | 1324 |
| 1306 | $14A8 | 3 | 496, -1984 | (0, 0) | (129, 85) | (129, 85) | 1340 |
| 1322 | $1428 | 2 | 912, -1828 | (28, 148) | (131, 85) | (131, 85) | 1358 |
| 1338 | $1468 | 1 | 1228, -1636 | (72, 40) | (133, 84) | (132, 84) | 1377 |
| 1354 | $14E8 | 0 | 1444, -1444 | (16, 60) | (133, 83) | (133, 83) | 1396 |

### $32 sweep

All start at (128,86) with bit 6 clear. Parameter +$0B is the index
shifted right once. The signed X rate is −64 × (parameter − 16), from
−960 to +1024 in repeated pairs. The signed Y rate is −2048. Age one
initializes. Ages 2–15 move and test $D7B9. Age 16 moves to y206 and a
negative +$0F releases the shot **before** another camera or contact
pass. All 64 retire this way. Forty-eight carry a nonzero fraction and
22 change their first integer point when reset. For example, u1271's
second parameter 29 starts moving to (125,94) instead of (124,94).

### $30 hand

Ages 1–6 test one shape, first $D86B and then $D86F for three visits each.
Ages 7–18 run two tests per visit. The first descriptor advances from
$D873 to $D893 and the second is always four bytes later. Age 19 sees
+$0F=$84 and releases without another shape test. The hand makes 30
contact calls per completed shot. A call alone does not establish a hit.

## Standing player controls

Fork each occupied baseline visit before its hostile pass with $0C32
clear, player HP 16, descriptor $A552 and Y=176. Stop on the first
arrival at `84:9D07` / `021D07` before the hurt handler. The x128 rows include
all such visits. The x26 rows sample visits with a live hand projectile
and show only those in which $30 itself reaches the handler first.
The last column is the raw source byte. These independent visits cannot
be added to predict successive HP loss.

| Pattern | Player X | Trigger | Count | Admitted u | First source | First +$20 | +$26 |
|---|---:|---|---:|---|---|---|---:|
| $31 | 128 | $31 | 5 | 1313–1317 | $1468 at (128,158) | $D7B5 | 10 |
| $31 | 26 | $30 | 11 | 1355–1365 | $14A8 at (26,112) | $D86F | 12 |
| $32 | 128 | $32 | 76 | 1314, 1320–1321, 1323–1324, 1326–1393, 1395–1396, 1401 | $1568 at (113,158) | $D7B9 | 14 |
| $32 | 26 | $30 | 11 | 1357–1367 | $1528 at (27,112) | $D86F | 12 |

## Executed checkpoints

The widths below are checked against the executed P flags. D denotes a
regular actor on allocation and the active hostile record on update.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
| `88:E880` / `046880` | 8/8 | `JSL $828358` | D is a $6B hand. Request one record from the common allocator. |
| `88:E884` / `046884` | 8/16 | `BNE $88:E89B` | Z clear skips this hand shot. X is a slot only on success. |
| `88:CCA9` / `044CA9` | 8/8 | `STA $33` | D=$0E68. Reload 16 before testing for space. |
| `88:CCAB` / `044CAB` | 8/8 | `JSL $828358` | Ask for a $31 slot. |
| `88:CCAF` / `044CAF` | 8/16 | `BNE $88:CCE6` | Z clear skips child initialization and index decrement. |
| `88:CCD5` / `044CD5` | 8/8 | `DEC $38` | Decrement the angle. N set ends this sequence. |
| `88:CCE9` / `044CE9` | 8/8 | `DEC $33` | In action $06 decrement until Z is set. |
| `88:CCEF` / `044CEF` | 8/8 | `STA $33` | Reload three even if the pool is full. |
| `88:CCF1` / `044CF1` | 8/8 | `JSL $828358` | Use the same allocator for $32. |
| `88:CCF5` / `044CF5` | 8/16 | `BNE $88:CD2D` | Z clear exits with the counter unchanged. |
| `88:CD01` / `044D01` | 8/16 | `LSR A` | A is the remaining index. Halve it for +$0B in the new slot. |
| `88:CD1C` / `044D1C` | 8/16 | `DEC $38` | Consume one index only after a successful birth. |
| `88:D0DE` / `0450DE` | 16/8 | `LDA $EE39,X` | D now identifies $31. DB=$86. Read the upward component. |
| `88:D0EC` / `0450EC` | 16/8 | `BCS $88:D0F2` | C takes bit 6 of +$11. When set keep the table X. |
| `88:D0F4` / `0450F4` | 16/8 | `STA $1A` | Save the scaled horizontal velocity. |
| `88:D10D` / `04510D` | 8/8 | `JSL $848EEA` | Advance the waiting sequence once. |
| `88:D113` / `045113` | 8/8 | `BPL $88:D11F` | N clear leaves the shot waiting. |
| `88:D117` / `045117` | 8/8 | `STA $01` | Commit phase four. Integration starts next visit. |
| `88:D123` / `045123` | 8/8 | `JSL $82820A` | Move before visibility and contact. |
| `88:D131` / `045131` | 8/8 | `BEQ $88:D137` | Z set from +$0E skips contact. |
| `88:D137` / `045137` | 8/8 | `JML $8283A3` | Tail call releases $31. |
| `88:D156` / `045156` | 16/8 | `ADC #$FC00` | For $32 subtract 1024 from the scaled parameter. |
| `88:D15F` / `04515F` | 16/8 | `BCS $88:D169` | C clear selects negation in both baseline groups of 32. |
| `88:D16C` / `04516C` | 16/8 | `STA $1C` | Signed $F800 moves down eight pixels per integration. |
| `88:D195` / `045195` | 8/8 | `JSL $82820A` | Move before advancing the sequence. |
| `88:D19F` / `04519F` | 8/8 | `BMI $88:D1AD` | N set on +$0F skips the camera and contact. |
| `88:D1A9` / `0451A9` | 8/8 | `JML $849B03` | Tail call tests +$20 against the player. |
| `88:D1AD` / `0451AD` | 8/8 | `JML $8283A3` | Release $32 in the terminating visit. |
| `88:E8DE` / `0468DE` | 8/8 | `JSL $849B03` | For $30 test the current shape before presentation. |
| `88:E924` / `046924` | 8/8 | `JSL $849B03` | Test the first of the paired shapes. |
| `88:E934` / `046934` | 8/8 | `JSL $849B03` | Test the adjacent shape in the same visit. |
| `88:E90D` / `04690D` | 8/8 | `JSL $8283A3` | A negative marker releases the hand shot. |

## Engine handoff and limits

At `8a7af9301` the [WolfSigma class](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs) specializes
the buster response only. The previous [compiled handoff](b353-jedi-conversion.md)
reports a victory after the preceding form. No late encounter clock is
claimed for that build. A future comparison can first check the newborn
phase, residual fractions, independent hand requests and slot pressure,
then test the player contact boundaries above. No host damage, movie,
rendered image, worker timing or X2/X3 counterpart is inferred here.

```sh
python -B tools/parity/native_x1_wolf_volleys.py --write
python -B tools/parity/test_x1_wolf_volleys.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image and make the
historical source object available locally. Omit `--write` to check the page.
