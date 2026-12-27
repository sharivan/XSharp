# X2 Croaker Hopper and the second toss

The companion returns one visit later in XSharp on the second vertical toss. Two decisions
contribute. The game keeps the child's fractional position when remounting. It also accepts
the edge where the child is exactly 12 whole pixels above the actor. The managed controller
copies the entire owner position and requires a smaller separation.

Paired values are CPU / XSharp. Visit zero is activation at (1416,900), stage 02. The player
is at the indicated horizontal offset with the same Y. Each comparison spans visits 1..179.
[Detailed observations](comparison.json) separate the first difference in each field.

| Player ΔX | Control | Child Y on 130 | Second return | Owner recovery | Visits differing |
|---:|---|---|---|---|---:|
| +64 | base | 888.125 / 887.625 | 130 / 131 | 131 / 132 | 137 |
| +64 | clear | 887.625 / 887.625 | 131 / 131 | 132 / 132 | 0 |
| +64 | carry | 888.125 / 888.125 | 130 / 131 | 131 / 132 | 99 |
| +64 | lower | 889.125 / 889.125 | 130 / 130 | 131 / 131 | 98 |
| -64 | base | 888.125 / 887.625 | 130 / 131 | 131 / 132 | 137 |
| -64 | clear | 887.625 / 887.625 | 131 / 131 | 132 / 132 | 0 |
| -64 | carry | 888.125 / 888.125 | 130 / 131 | 131 / 132 | 99 |
| -64 | lower | 889.125 / 889.125 | 130 / 130 | 131 / 131 | 98 |

* **base** runs each implementation unmodified after preparation. Both accept the first
  return on 42. At $07:AC79 on 43 the CPU copies the owner's integer Y and leaves the
  child's fraction at 128. Follow uses Origin = owner.Origin, dropping that half pixel.
* **clear** zeroes only child +$07 after each native mounted copy, starting at 43.
  This control tests what happens if that fraction is discarded on both paths.
* **carry** keeps the native path intact and supplies the missing half pixel to the host
  after setup on 92. Both reach Y=888.125 on 130. The CPU publishes reply 8 then.
  The managed height test still excludes the integer distance 12.
* **lower** repeats carry and moves the child down one pixel on both paths just before 130.
  Both accept 11. The control changes neither the earlier mounted position nor the later
  copy policy, so unrelated fractional differences still appear.

The owner processes replies in the next enemy scan. A normal descent first publishes 6
on 38 and 127. The owner starts pose 5 on 39 and 128. Rejoining does not immediately
clear that pose. Both implementations return to the decision state on 90 and 179.

## Independent overlap test

The test starts from the marker on 8, prepares zero speed and positions the companion
a quarter pixel above each desired center. The real gravity step then reaches that center.
The sweep covers 33 signed horizontal differences from -16 to 16 and 26 heights from -1
to 24. Both detect 792 points in the descent band. The CPU accepts
403 returns and XSharp accepts 348.
The 55 CPU-only points are the two sides at |dx|=15 and the
remaining top edge at height 12. The vertical run above reaches that height naturally
from the prepared inputs. The horizontal edges remain controlled geometry cases.

## Reproduction

The [stage weather setup](../native-croaker-weather/README.md) uses the reset store
at $00:809F..80A4 and a chosen prefix of 21 calls to $08:CB42, reaching seed $EAF9.
The CPU starts weather marker $19 in the small pool at tick zero. Body admission is
on 105 and weather 3 takes effect after the enemy scan on 106. The controlled prefix
does not establish an uninterrupted cold-start playthrough.

The actor draws on visits 2 and 91 before each weather selection. Draws 108 and 198 after
the prefix take $1A07 to $4E55 and $469C to $D36F. The two resulting selection nibbles,
5 and 6, both request toss. The managed fixture runs the same draw prefix and
X2WeatherSelection.TrySelect on every weather update. It uses the active body condition
and an empty flight lane. The CPU uses the original foreground and runs the actual
[body and companion](../native-code/x2/x2-actor-croaker-hopper.md). This comparison omits
moving players, automatic placement and presentation. A separate test exercises a real
Buster hit during the flight and the subsequent no-child redraws.

[Managed records](managed.csv) have a case ID followed by visit, action, frame, marker, childX, childY, returned, recovering, seed.
Positions are in units of 1/256 pixel. For the edges case the four columns instead give
the index, signed horizontal difference, descent mask and return mask. Bit h+1 represents
height h. Run `python -B tools/parity/native_croaker_toss.py` with the pinned X2 USA image.
Add `--compare-managed` to run a fresh assembly comparison.
