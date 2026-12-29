# P04 • Air dash ownership and the first fall with Frost Shield

The [local test](../../../tools/parity/test_x3_catfish_managed_air.py)
checks every air dash in the six Catfish recordings against XSharp
`999a448e`. The first missing `rawStateFamily` fields in Heart Tank
at 82 and Neons at 190 fall on the first update of a horizontal dash.
`Player.State` says `FALL` on all 288 dash and recovery updates. In
`movie_scene_controller_x3.dispatch` the X3 phase and axis supply the
effective controller for these actions. The retained movement label
remains a separate field.

| Recording | First updates | Active rows | Requests to fall |
| --- | --- | ---: | ---: |
| Climb | 196, 802, 860 | 70 | 1 |
| Heart Tank | 82, 240 | 29 | 2 |
| Neons | 190, 348, 406, 504, 562 | 148 | 3 |
| Frost Shield | 4099, 5360 | 41 | 2 |

Begin and Tornado Fang have no active air dash. Of the twelve starts,
four use parsed commands and eight use the dash button. Neons 190 and
Frost Shield 4099 have a live command window when the button wins.
The native marker is player +$7E bit 6. XSharp exposes the opposite
polarity through `CommandDashSnapshot.Active`.

All 288 active rows and the next eight requests to fall agree on both
components of `Player.ControllerVelocity`, player displacement from the
start of each local run, action, substate, dash timer, applicable recovery
timer, image index and remaining image ticks. Horizontal motion retains a
vertical speed without applying it. The horizontal and upward counters
can underflow on the final moving update. The four exits into $4E or
$50 are boundaries of this comparison.

## Two cases with an attached shield

The CPU test starts separately from observations 4098 and 5359. It checks
all 8,192 bytes of low WRAM at each of the next 19 and 26 observations.
During the [dash](../native-code/x3/x3-air-dash.md), $04:A5E0 decrements
the firing timer +$50. The seven initialized horizontal recovery updates
use $04:A61B. The uninitialized recovery and fall requests skip both.
The [charged shield](../native-code/x3/x3-shared-01bad9.md) at $10D8
decrements its own timer at $01:BC09 and increments the player's +$50 at
$01:BBF1. Starting at 19, the latter reaches 20 on observation 5376 and
stays there through 5383.

The local test uses the managed weapon instance as the firing source.
Without this source and with the same starting timer, the generic
presentation switches from image 57 to 54 on 5380 and stays on 54 through
the fall request at 5384. With the attachment, all five agree.

Two differences are visible in these controls.

* The first shield retains primary mode 6 from 4099 through 4116.
  `X3ChargedFrostShieldControl.Step` restores mode 2 on the first update
  after `Contact()`. The second shield starts in mode 2. In the 45
  comparisons both controls agree on phase, timer, integer offset from
  the player, gun index and the shield's own image and ticks. The later
  [receiver-order control](../native-x3-catfish-shield-contact/README.md)
  forces mode 2 at the contact return. All eight impacts and both exits
  still match under the supplied controller and interrupt schedule.
* Fall begins on 4117 and 5385. $04:84F7 consumes +$87 bit 2 and binds
  the fall row directly, bypassing $04:8505. `FrostShieldGunPose` and
  the native lookup both see image 27 and enter mode 10 on that visit.
  The generic `Player.AirPresentation` exposes image 36 throughout
  4117–4128 and 5385–5397. In `PlayerBusterCharge.cs` the
  `UsesX3DashRecoveryFallRow` gate requires a null selected weapon.
  The local player still has Frost Shield selected. Image ticks, velocity
  and displacement agree on all 25 of those airborne visits. The test
  ends before the first floor corrections on 4129 and 5398. The
  [fall selector controls](../native-x3-catfish-fall-row/README.md)
  include both corrections and separate the pose from the timer.

## Reproduction and limits

Use the [private Catfish inputs](../native-x3-catfish-complete/README.md).
The CPU test needs the pinned X3 USA image. The managed control needs a
trusted .NET 9 build of the `999a448e` test project with its dependencies.
Set `XSHARP_TEST_X3_WALL_MANAGED` to that absolute binary directory.
The checks skip independently if their private prerequisites are absent.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_air
```

Each local run uses the existing no-display airborne fixture with X3
boots. It receives the prior fractions, direction, speeds, firing timer,
command window, P1 history and logic count. The measured P1 inputs drive
the following updates. The shield forms on a valid dry socket until its
prior timer is reached. The test supplies the prior contact mode and
steps the attached control after movement until socket loss. It omits
projectile interception, debris, terrain, the later weapon cleanup and
rendering. Image numbers describe control fields. The test does not
regenerate the historical full-stage movie report.
