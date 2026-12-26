# X2 arm release beside the first shaft walls

[ROM notes](../native-code/x2/x2-shared-08ae2b.md) ·
[Earlier storage question](../native-code/x2/x2-buster-storage.md) ·
[Isolated kick check](../native-arm-kick/README.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_arm_shaft.py) ·
[Managed test](../../../tools/parity/native_arm_shaft.py) ·
[Comparison](comparison.json)

The launch differs in 8 of 12 input sequences. Each
entry gives **visit · weapon ID · gun pose · (X,Y)** in decimal. Visit
zero is the release of the first stock or a new Y press for the second.
The four shorter approaches agree on the launch.

| Stock | Side | Input | X2 USA | .NET 9 |
| ---: | --- | --- | --- | --- |
| 1 | right | short jump | 7 · 1 · 120 · (168, 911) | 7 · 1 · 120 · (168, 911) |
| 1 | right | wall jump | 2 · 3 · 54 · (162, 894) | 7 · 1 · 120 · (171, 906) |
| 1 | right | hold side | 6 · 3 · 48 · (171, 894) | 5 · 1 · 120 · (177, 900) |
| 1 | left | short jump | 7 · 1 · 120 · (87, 911) | 7 · 1 · 120 · (87, 911) |
| 1 | left | wall jump | 2 · 3 · 54 · (93, 894) | 7 · 1 · 120 · (84, 906) |
| 1 | left | hold side | 6 · 3 · 48 · (84, 894) | 5 · 1 · 120 · (78, 900) |
| 2 | right | short jump | 8 · 29 · 132 · (168, 911) | 8 · 29 · 132 · (168, 911) |
| 2 | right | wall jump | 2 · 29 · 54 · (162, 893) | 8 · 29 · 132 · (171, 906) |
| 2 | right | hold side | 7 · 29 · 48 · (171, 894) | 6 · 29 · 132 · (177, 900) |
| 2 | left | short jump | 8 · 29 · 132 · (87, 911) | 8 · 29 · 132 · (87, 911) |
| 2 | left | wall jump | 2 · 29 · 54 · (123, 893) | 8 · 29 · 132 · (84, 906) |
| 2 | left | hold side | 7 · 29 · 48 · (84, 894) | 6 · 29 · 132 · (78, 900) |

## Controller sequence

Use stage 12, checkpoint zero. After 40 neutral gameplay visits at the
start, enable the arm upgrade with $1FD0=2. Begin facing right at
(128,943). Keep the level-one stock by holding Y for 141 visits.

- For stock 1, use the final 14 visits of this hold for the approach.
  Release Y on visit 0.
- For stock 2, release the first shot at rest for 43 neutral visits.
  Take 14 approach visits, then press Y on visit 0 only.
- During the approach hold the indicated direction for all 14 visits
  and B for the first 13. For the shorter control start both buttons
  two visits later. Keep the last approach visit free of B.
- In the jump cases release the direction on visit 0 and hold B from
  visit 1. For the slide cases hold the direction through visit 8 and
  leave B up. No other input is supplied.

## First different actions

The first stock becomes a normal level-one weapon 1 at pose 120 after
a short approach. Near a wall the fresh Jump on visit 1 takes $08:AE2B.
The kick queues request 8 and the next visit enters $08:B79A. That
request selects weapon 3 even with level one. The second stock goes
through $08:AF7D, queues 6 and also launches on visit 2. In the left
case the palette routine has changed Y, the CPU shoots right and the
kick heads left. The managed air scripts retain control until their
ordinary shots on visits 7 or 8.

Holding the direction yields another result. At the end of visit 4 or 5
the CPU sets +$2B to 1 on the right or 2 on the left. The next update
reads that value in +$5E. $08:AE9A or $08:AFEC consumes the stock,
writes +$59 and requests action 18. The following visit passes that byte
through the slide handler to $08:B6E7. The first stock again gives
weapon 3. Both roots have pose 48. In AdvanceNativeArmFiring the engine
emits immediately at the slide request with the airborne poses. The
first stock still yields weapon 1.

The [visit comparison](comparison.json) separates the launch from other
observations. With Left and B together, the CPU retains facing right
for the first jump visit. The host already faces left. They agree one
visit later. When the second action starts without direction on visit 0,
the CPU retains the approach speed for its deferred entry and the host
has cleared it. Neither moves horizontally on that visit. When holding
the side, the two velocity components also differ on the first slide
dispatch. Player positions agree in all four sliding sequences.

## Limits and reproduction

The [CPU rows](native.csv) come from the original map and the
[pad fixture](../../../tools/parity/test_x2_crab_rematch.py). Stage
selection and presentation queues are supplied separately. All inputs
from the start of charging pass through the gameplay loop. No further
writes force the actions or weapon choices.

The [managed rows](managed.csv) use the X2 physics profile with local
walls at X=80 and 160 and a floor at Y=320. Their inner edges are 96
and 160. Add 640 to Y for comparison. The player runs input, animation
and physics. The late-spawn calculation uses the real
X2ArmBusterControl.GunOrigin with ArmAttachmentOrigin and the captured
pose, facing and retained fractions. The two reserved coordinates are
the earlier allocation position. Comparing the later attachment matters
even in the four controls, where the allocation Y is two pixels higher.
This test omits the weapon entity update loop, rendering, hits and
subsequent flight. For stock 2 the fixture filters out the previous
first shot and observes only the purple root.

Columns after the case name in managed.csv are
`t x y vx vy facing first second state script remaining weapon pose playerState reservedX reservedY shotFacing rootX rootY`. Player position and speed use 1/256 pixels,
positive Y down. Shot positions use integer pixels and are compared
only at each side’s first reservation. Facing 64 means right. State is
16 for kick, 18 for slide, 78 or 80 for the airborne arm and zero for
other actions. Compare script and remaining duration while both run
the same air action. Both recordings retain visits −15 through 8.

Run `python -B tools/parity/native_arm_shaft.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to remeasure
and `--write` to update the recording.
