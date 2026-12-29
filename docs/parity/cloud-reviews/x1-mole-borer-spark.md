# X1 · Which shot the drill accepts

Mole Borer checks the body and the drill separately after movement.
At $83:BF5B the body uses row 9. At $83:BFA0 the drill uses row zero.
Each scan starts at the first available player weapon in $1228..$13E8
and stops on its first eligible contact. The same shot can be in reach
of both parts. The second scan sees the response to the first one.
Without original slot limits the controller keeps the incoming weapon
order.

Damage and the weapon response have different lifetimes. The
[Storm Tornado control](x1-mole-borer-storm.md) explains the HP restore.
A tentative lethal hit returns 6 with the inhibit byte clear even if
the body restores its HP. A nonlethal hit returns 8 and closes the
slot. A reflection returns 4. The following debit amounts come from the
original X1 USA scanner with two overlapping receivers.

| Attack | Ordinary | Charged | Next receiver after a lethal result |
|---|---:|---:|---|
| Storm Tornado | 1 | 2 | Same column |
| Electric Spark | 1 | 2 | Same column |
| Fire Wave | 3 | 4 | Same column |
| Homing Torpedo | 1 | 2 | Same column before impact retirement |

## Electric Spark

On the ordinary shot, $83:96A4 keeps the secondary gate closed after
a drill reflection. Rechecking every time the sprite overlaps the
drill used to restart the six-visit delay. A terrain-triggered split
still allows contact during its countdown. A reflected fragment
continues moving with its existing velocity. A charged spark reopens
on the next sweep at $83:A127. The [moving receiver controls](https://github.com/sharivan/XSharp/blob/9265a286/docs/parity/cloud-reviews/b167-x1-electric-spark.md)
also distinguish two adjacent bodies and the inclusive 39-pixel edge.

## Fire Wave

At a horizontal separation of 38, the charged child's last pixel
touches the body (27 + 11). At 39 it misses. Two children at the drill
give one reflection on that visit. The other slot stays eligible.
These are the two contacts isolated by the [moving wave study](https://github.com/sharivan/XSharp/blob/9265a286/docs/parity/cloud-reviews/b167-x1-fire-wave.md).

## Homing Torpedo

The final drill scan leaves zero at +$28. $83:9067 skips a zero row
when acquiring a lock. $83:90AF keeps an existing lock if that row
changes without invalidating the target. A receiver with no exported
row retains its previous eligibility. There is no check for the
receiver's type.

For the [rear release](https://github.com/sharivan/XSharp/blob/fe9eb219/docs/parity/cloud-reviews/b167-x1-homing-torpedo.md)
at (328,2452), the first steering step diverged at age 7. Following
the body led to a hit at age 27. With the last row respected, the
shot remains at Y 2449, crosses above the body at 27 and reaches the
drill at 39. The actor retains 60 HP.

## Reproduction

Use the approved X1 image for `test_x1_storm_recovery.py` and
`test_x1_spark_inhibit.py` in `tools/parity`. The managed controls are
`X1MoleBorerStormTests`, `X1MoleBorerContactTests`, `X1SparkContactTests`
and `X1TorpedoReceiverTests`. They exercise scanner boundaries and
individual weapon callbacks, including recovery and a second target.
The synthetic overlaps do not establish a complete stage replay.
