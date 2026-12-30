# P04 • The Frost Shield hit after Crablaster walks

Twelve animation shifts account for a 48 pixel difference in the
return attack. In the Frost Shield recording, Crablaster moves
left from X 2128 to 2104. Reversing the two sign decisions in the
[patrol](../native-x3-crab-walk/README.md) moves the enemy right to
2152. The same Frost Shield deals lethal damage 19 updates earlier.

## Controlled CPU experiment

The [test](../../../tools/parity/test_x3_frost_patrol_turn.py) starts
from the unmodified scheduler wait at 1119. At $07:B8D7 and $07:B908,
only when D is $0D58, the probe reverses the zero flag before BEQ.
The ROM, animation, enemy position, orientation and collision records
receive no external writes. This is a diagnostic perturbation of one
actor. It preserves the original buttons and scheduler wait samples.
There are no mid-task interruption positions in 1120–1416.

The first branch runs twelve times with A16, index registers eight
bits wide, X register 2, original Z clear and +$11 = $6D. The second
runs five times in byte mode with X register 24. The corresponding
horizontal terrain offset is +24 instead of −24 after 1149. Both
paths use the same walk and rest states until the attack.

| Event | Original | Reversed sign decisions |
| --- | --- | --- |
| X at 1120 | 2126 | 2130 |
| X at 1394 | 2104 | 2152 |
| New spark X at 1395 | 2088 and 2120 | 2136 and 2168 |
| Lethal response $07:B74F | 1414 | 1395 |
| Burst $07:B7CB | 1415 | 1396 |
| New health drop | Large, +$0B = 00 | Small, +$0B = 02 |

The ordinary replay of 1395–1416 checks all 8,192 low-WRAM bytes at
each observation. A separate repeat starts from the original wait at
1394 and adds only the measured difference to Crablaster's integer
X word. This reproduces the changed hit and drop with the original
terrain offset. The comparison covers the game RNG, the 192-byte
player record, the body except its horizontal probe offset, the nine
weapon slots, the projectile pool and the first stage-item slot.

The game RNG differs at 1396–1414 and agrees again at 1415. This
agreement leaves the two already selected item sizes distinct.
The only changed player byte through 1416 is the shared effect count
$0A82, which reads 4 instead of 0 during the same nineteen visits.
Player motion and HP agree. The experiment ends before collection
and makes no claim about later pickups, graphics or interrupt cost.

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES` to the pinned
X3 USA image and the directory containing the private Frost Shield
recording. In `tools/parity` run
`python3 -B -m unittest test_x3_frost_patrol_turn`.
