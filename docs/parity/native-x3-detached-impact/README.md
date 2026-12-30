# P04 • The damage column at the second detached hit

At Frost Shield 5032, Crablaster has 12 HP and the detached shield
deals 9. Changing only the receiver-table index to the parent column
makes the hit lethal. The change introduces one more health drop,
delays the next charge and affects the game RNG until the end of
the recording.

## One change at $04:CEFB

The [probe](../../../tools/parity/native_x3_frost_detached_damage.py)
starts at the wait after observation 5031. $04:CEDC selects the
weapon in $1118 with ID $21 and parameter $80. D is $0D58, X is
$1118, DB is $06 and the accumulator and index registers are 16
bits wide at $04:CEFB. The receiver selects row two. See the
[controlled launch and row tests](../native-x3-detached-shield/README.md).

The reference run repeats 5032–5035 with all 8,192 low-WRAM bytes
checked each time. A second run changes Y once at $04:CEFB after
the table index is calculated. A remains $00D9. P stays $04. Both
the original weapon and the ID published at $1F2F stay $21. The
same Y controls the load at $04:CF0E and the subtraction at $04:CF3D.

| Observation | Recorded column | Parent column |
| --- | --- | --- |
| Y and table cell | $D9, $06:E57E | $CE, $06:E573 |
| Damage | 9 | 15 |
| Result and P before $04:CF40 | $03, $25 | $FD, $A4 |
| Weapon mode selected in the receiver | 8 | 6 |
| Hit point and child timer | (1933, 1176), 125 | (1933, 1176), 125 |
| Child lock after the late walk | 8 | 1 |
| Active ice fragments after the walk | 3 | 7 |
| Game RNG at 5032 | $18CD | $9786 |
| Game RNG at 5033 | $C64C | $9B07 |
| Game RNG at 5515 | $387B | $A69B |

Only the changed run executes the remaining CPU visits in this test.
All 484 of its RNG words differ from the recording. This control
keeps the original buttons and sampled scheduler wait positions.
There are no mid-task interrupt inputs in this interval. Changing a
register contributes no simulated instruction cost. The test does
not predict the beam position after the intervention.

## Following the free slots

After the lethal hit the body frees $0D58 at 5033. A small health
item appears at $1518. Its last observation is 5129, when the
retirement mode is 4 and the item phase is still 4. It was never
collected. Earth Commander takes $0D58 at 5059, where the recording
still has Crablaster. In the recording Earth Commander gets $0D98.

The count at $0A82 agrees with occupied ID $37 records at every
observation in both paths. In the changed run the final fragment
disappears at 5106. The parent and child enter phase one of mode 10
at 5107 and free both slots at 5108. The corresponding three
observations in the recording are 5055, 5056 and 5057.

| Player or weapon event | Recording | Changed run |
| --- | ---: | ---: |
| First new charge, +$57 reset to zero | 5058 | 5109 |
| Charge counter at the next release, 5294 | 201 | 184 |
| Final fragment disappears | 5461 | 5469 |
| Last shield leaves | 5463 | 5471 |

The test checks which bytes differ across the entire 192-byte
player record. The player's coordinates, velocity and HP agree
through 5515. The charge counter differs at 5058–5471.

## Repeating the comparison

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES` to the pinned
X3 USA image and the directory containing the private scene files.
Run the [four tests](../../../tools/parity/test_x3_frost_detached_damage.py)
from the repository root.

```sh
python -m unittest discover -s tools/parity -p test_x3_frost_detached_damage.py
```
