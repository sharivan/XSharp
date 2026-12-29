# X1 · Storm Tornado against Mole Borer

The two receivers in this control overlap deliberately. They isolate
how a single weapon can reach the next target without claiming that
the two Mole Borer placements in stage 03 overlap during ordinary play.
See the [moving histories](https://github.com/sharivan/XSharp/blob/819a7d09/docs/parity/cloud-reviews/b167-x1-storm.md)
for separate approaches from the front, behind and above.

## Which result survives

At $83:BF55 the body saves its HP, then $83:BF5B calls the weapon
scanner. Row 9 charges one point for an ordinary tornado and two for
a charged one. At $83:BF6B the actor can restore its previous HP.
The weapon keeps the result of the earlier lookup. Recovery advances
even on a visit that restores HP. With sustained overlap, the same body
can lose HP on visits zero and six.

| Prior HP | Shot | Recovery | HP after visit | Response | Next body |
| ---: | --- | --- | ---: | --- | --- |
| 60 | Ordinary | Clear | 59 | 8 | Protected |
| 60 | Charged | Set | 60 | 8 | Protected |
| 2 | Ordinary | Set | 2 | 8 | Protected |
| 2 | Charged | Set | 2 | 6 | Loses 2 HP |
| 1 | Ordinary | Set | 1 | 6 | Loses 1 HP |
| 1 | Ordinary | Clear | 0 | 6 | Loses 1 HP |

Before the change, recording the first impact while skipping the
weapon pass on the next visit gave the second body 59 or 58 HP during
ordinary recovery. The converse failure happened on a lethal hit.
The first body broke and the second kept all 60 HP. The controller
now leaves the weapon eligible on a lethal result. An invincible
receiver still consumes the contact without starting breakup.

## Body and drill edges

The scanner compares integer centers and includes both end pixels.
The charged upper half reaches the body at a horizontal separation of
67 pixels, the sum of 40 and 27. The initial drill reaches 107 in the
forward direction. In the shared area the body takes priority. Just
beyond its end the drill can still reflect the shot. Previously a shot
at 67 could miss the rear edge or reach the drill alone from the front.

Run [the original scanner controls](../../../tools/parity/test_x1_storm_recovery.py)
with a local X1 USA image. The tests cover 108 combinations of weapon, HP,
charge and recovery and six signed distances near the body edge.
[The managed controls](../../../XSharp.Tests/X1MoleBorerStormTests.cs)
also cover both facings, separation, the outer drill edge and the
nonlethal neighbor of each lethal case. These checks isolate contact
and recovery. They omit stage rendering and audio playback.
