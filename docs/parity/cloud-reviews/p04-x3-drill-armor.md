# P04. Armor copies and Crablaster ring in Tornado Fang

## CPU observations

The US recording has 2,035 inputs and 2,036 low-WRAM states. The US CPU
test in `test_x3_drill_armor.py` visits 854–1128 and 1424–1514. The wall
side at `$04:89BA` combines with the cell flip. At `$04:80AA` the player
has already cached image 45 or 46 when the sustained drill writes
`$A8` or `$A9` at `$01:BEE6` later that visit. This happened 3 and
35 times, respectively. The fixed armor copies take the late image and
its request bit. The following transfer sees the earlier cache.

Sample 1428 rebinds recoil image 52 on consecutive one-tick cells.
The protection gate at `$04:81EC` reads the incoming timer. The recoil
exit writes 60 after the gate. Sample 1454 is the first hidden pair and
1512 is the last. The isolated test covers the zero and one boundaries
and both wall sides with each flip.

At 1484 the enemy reserved `$1318`. Setup at `$04:F094` leaves the
attached ring hidden through 1485. The CPU first submits it at 1486 and
submits it 26 times through retirement. `test_x3_drill_submission.py`
checks the request bit against the transient queue before cleanup.

## XSharp

The first failed armor check was 860 at `$0AE8`. The game had attributes
`$62` and a clear pending bit where the CPU had `$22` and a set bit.
Across both followers the old trace disagreed on 442 attributes, 330
pending bits and 60 draw gates. An intermediate build still exposed
the final hidden pair at 1512. The generic blink ended a visit before
the protection timer did. The ring had one early draw request at 1485.

The Release package now agrees on all 4,072 active armor copies,
including 60 hidden copies, and the ring gate. The 32 player, camera
and random-state checks agree over the whole recording. The [submission
order control](p04-x3-drill-debris.md) checks 16,132 mapped pairs against
the live lists. A further 2,416 effect observations use unmapped
selectors. This result does not establish full-scene or pixel equality.

The adjacent Release selection passed 965 tests with audio muted.
Independent Frost Shield playback retains 12,927 ordered pairs and
7,914 actor checks through sample 733. It still advances one update
early at 734.
