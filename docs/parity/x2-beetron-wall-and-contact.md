# Beetron at the Flame Stag ledges

B57, B59 and B60 use the same action, contact and small-object order.
The [original CPU controls](https://github.com/sharivan/XSharp/tree/26639f6d64175db0ce12ea99b4b589be3152b949/docs/parity/native-beetron)
include stage entrances, wall materials, receiver bounds and lethal hits.
The three test modules `test_x2_beetron_walls`, `test_x2_beetron_contacts`
and `test_x2_beetron_defeat` ran 23 cases on the private USA image.

## Trigger, flight and map replacement

The early control advanced after 13 visits. Script three at $2F:E762
holds two cells for eleven visits each. The incoming marker selects
thrust on relative visit 23. Visit 24 integrates the first 24/256
pixel step. A rider can request lift from above. Side and underside
contact cannot. After rebound the two incoming animation markers
control recovery.

The packaged checks follow the actual solid and lava tiles. The sweep
reads the current material on every pass. On impact the next action
can still be cancelled by a lethal weapon hit before any edit.

| Placement | Camera top | First damage to X | Impact | Write | Removal | Lower cap |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| First | 2640 | 150 | 154 | 155 | 156 | 6 |
| Second | 1200 | 143 | 149 | 150 | 151 | 22 |
| Second | 1456 | 143 | 149 | 150 | 151 | 6 |

$07:D717 reserves C4, C5, C6, C7, C8, CB and CA in that order.
The edit replaces only the six maps of the struck column. The middle
four lose solidity. Sixteen attempts at CC precede the explosion.
Only successful attempts advance the vertical cursor by four pixels
and draw the horizontal scatter. No free record is needed to edit the
maps. The upper strip has a different lower cap.

## Damage and retirement

$06:C928..C950 supplies separate body, rear and horn descriptors.
While spinning, the horn checks reflection before the body. Weapon
contact includes each integer endpoint. The player damage pass
retains the rear descriptor only on the damaging path. These checks
are independent of rider support and of the visible sprite frame.

At $07:D1EE a lethal hit may release the jet and start a fall. During
the fall, $08:E10B samples the global counter. Every sixteenth count
draws a sound selector, every eighth draws two offsets, even if the
small bank then refuses the explosion. A completed wall edit persists.
The controls include hits on three successive visits around the edit,
a full bank, partial allocation and both drawing phases of debris.

## Verification boundary

The managed Beetron group passed 91 tests. The initial failures
included premature movement, false lift, receiver edges and immediate
deletion on damage. The tests inspect sound commands with muted
channels. A rendered pass through the ledges and the complete stage
recording still need comparison, including OAM ties and other actors.
