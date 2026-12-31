# P04 • Stored arm shots across the six Catfish recordings

At Climb 100 the player switches from $06/02 to $4E/02. The charge
counter still reads 201 while its phase drops from 10 to zero. The
counter clears on 101. In the [local control](../../../tools/parity/test_x3_catfish_managed_arm.py)
with the current player, `Player.State` reads `FALL` on 100 and the
arm snapshot already owns the airborne action. That explains why
`movie_scene_controller_x3.dispatch` can identify `AIR_ARM_FIRST`
while the first `rawStateFamily` comparison is missing.

The ROM test starts at eight independent prior observations. Each CPU
run compares all 8,192 low-WRAM bytes through the visit after exit,
131 comparisons in total. The managed test checks the 115 active
updates and eight exits. The raw player labels are `FALL` throughout
the 48 first and 51 second airborne updates, and `STAND` on the 16
ground updates. Begin and Tornado Fang have no visits to these actions.

| Recording | Active updates | Action | Stock consumed | Exit request |
| --- | --- | --- | --- | --- |
| Climb | 100–120 | $4E | 107 | Fall on 121 |
| Climb | 205–222 | $50 | 214 | Slide on 223 |
| Climb | 451–455 | $4E | 456 | Slide on 456 |
| Climb | 832–847 | $50 | 834 | Fall on 848 |
| Heart Tank | 263 | $50 | 264 | Kick on 264 |
| Neons | 380–401 | $4E | 388 | Fall on 402 |
| Neons | 535–550 | $50 | 537 | Fall on 551 |
| Frost Shield | 1120–1135 | $4A | 1127 | Stand on 1136 |

## Timing and contacts

The four [dash exits](../native-x3-catfish-managed-air/README.md)
to stored shots pass through $4A or $4C on the way to $4E/00 or $50/00.
[The jump helper](../native-code/x3/x3-shared-04a873.md) at $04:986B
applies speed $0553 and leaves motion for a later visit. The first
shot at Neons 380 starts moving on 381. The second at Climb 205 holds
the position for one more update on 206. The two upward second shots
carry marker phase 3 into selector 76, which shortens the delay to
stock consumption.

The [allocation checks](../native-code/x3/x3-shared-049c31.md)
consume the first stock at $04:9C9A or the second at $04:9CC6 on six
ordinary paths. Climb 456 queues request 6 and clears the first stock.
Heart Tank 264 queues 8 and clears the second. The CPU consumes those
requests on 457 and 265. The [kick check](../native-x3-catfish-managed-kicks/README.md)
continues through the wall action.

On the Heart Tank route, the interrupted shot leaves its last image
visible during the first kick update. The published action is already
`WALL_JUMP` at 264. After $04:9C68 debits the second shot, $04:AD88
resets the palette. The loader leaves Y clear. $04:A786 stores $40 in
+$4F even though the physical contact was on the left. Facing stays left
through 264. On 265, $04:8858 loads that retained value into +$69,
$04:8871 publishes the new facing, and the new projectile faces right.
The ROM test follows the writes through the next dispatch. The player
tests cover both stock tiers, the preserved saber path and the mirrored
wall. See the [wall checks](../native-x3-catfish-managed-kicks/README.md)
for the following impulse and motion.

All 123 managed comparisons agree on exact displacement, controller
velocity, charge counter and phase, palette level, timer and index,
both stored tiers, saber stock and the pending arm request. This
includes the right wall correction at Climb 222 and the left one at
455. All active script addresses, image numbers and ticks agree. The
seven airborne exits retain the outgoing image and countdown. On the
ground exit at Frost Shield 1136 the native record retains image 85
with seven ticks. `TryGetNativeArmorPose` no longer supplies that pair
once the standing arm controller ends. The test does not infer a
rendered frame from its absence.

## Reproduction

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_arm
```

Use the [Catfish inputs](../native-x3-catfish-complete/README.md) and
X3 USA. For the optional player test set `XSHARP_TEST_X3_WALL_MANAGED`
to a trusted local .NET 9 build of the current test project. Each airborne
run places the player and a nine-column, fourteen-row material grid in
the no-display fixture, preserving both fractions. The ROM reader at
$04:BE53 supplies the grid from the preceding state. Both starts from
ascent use the fixture's age-eight jump. The ground test uses its
existing floor. The player receives the measured direction, velocity,
air speed, charge state, P1 history and active dash state where needed.
The following P1 words drive its updates. Later positions, wall sides
and stock consumption are checked only after the run. The test covers
the player controls and leaves projectile movement and continuous
full-stage replay separate.
