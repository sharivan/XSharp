# X2 Sole Solar projectile flight

## Reserved beam in XSharp

The [native-slot beam](../../../XSharp.Enemies.X2/Enemies/Functional/SoleSolarBeam.cs)
uses the projectile pass before the plant. Its first visit sets up the
shot at the muzzle. Later visits check the outer camera window, move four
pixels and test X against the moved box. Damage does not retire the beam.
The last visit still moves and checks X. The narrower draw window and
the final flicker affect the display independently of contact. The
controller derives the remaining life from the existing entity counter.

The [managed regression](../../../XSharp.Tests/X2SoleSolarBeamFlightTests.cs)
initially found X coordinate 1044 instead of 1040 on the first visit.
It now checks 12 trajectories, 16 edges and 28 single-contact branches.
The last group includes the first movement after hidden setup, all four
direction and lighting combinations around the blink threshold, and the
two last visits. Under the same conditions as the CPU controls, the first
hit is on 9 or 11. The right and left shots retire on 48 and 49, or 97
with a tracking camera. The older generic projectile remains available
to scenes outside the native slot model.

## Reserved seeker in XSharp

The [seeker](../../../XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs)
used to move 1½ pixels on the first visit. The X2 projectile pass reserves
that visit for setup. On later visits the heading turns by three quarters
of a sector when the logic clock is divisible by four. The terrain probe
uses the old position. If clear, the shot moves, checks weapons before
the player using the preceding submission bit, then tests the larger range
window. Leaving the window suppresses the explosion. Terrain, lethal damage,
a successful player hit and timeout each produce one explosion. Selection
hides the shot immediately. Release and the debit at the raw parent address
wait for the next projectile pass.

The [managed trials](../../../XSharp.Tests/X2SoleSolarSeekerFlightTests.cs)
compare 733 visits across six paths. The [CPU checks](../../../tools/parity/test_x2_solar_flight.py)
produce the same six digests from signed little-endian 32-bit X, Y, velocity
components (all four in 1/256 pixel), frame, player HP and active submission.
The tests also cover the eight player edges and eight camera limits of the
rightward case, including the first pixel outside each limit.

For a charged Strike Chain launched on visit 3, the first pass through
`$00:D0F0` sets `$1F35` to `$FF`. The CPU reaches that dispatcher again
after the items on the same visit. Visits 4–37 keep the late pass. The
managed control uses this order explicitly, a fixed gun at offset (0,+6), a clear
path and the body's ordinary contact callback. One tip hits two seekers
twice each. The second inherits fractions 160 and 24 from the first.
The lethal hit on 24 allows a body hit on the same visit. Twelve contacts
consume eleven debits. [Item requests](../native-solar-chain/README.md)
occur on 19 and 37. This isolates the receivers and chain state machine.
The next trial checks automatic dispatch with a different gun pose.

## Weapon edges on the plant

The body points at `$06:C525`. Its center is (+1,−3) facing left
and (−1,−3) facing right. Horizontal and vertical radii are 11 and 13.
The earlier art box in the right-facing case reached X 913 and Y 894
at (904,888). The native box reaches X 914 and Y 898. Its top is Y 872.
The standing support check already used these numbers. The body now
exposes the same edges to player weapons.

The [CPU trial](../../../tools/parity/test_x2_solar_chain.py) initializes
both hooks through the falling attack. It replays `$08:D865` with the
active plant and hook descriptors at the last included and first excluded
pixels along each axis. The [host test](../../../XSharp.Tests/X2SoleSolarWeaponBoundsTests.cs)
checks all 32 cases through the hook's own overlap predicate. All four
direction and charge combinations failed before the change.

## Automatic pass with the falling gun

In the [X2 USA dispatcher](../../../tools/parity/test_x2_bank01_special.py),
`$00:CEAB` tests the weapon gate and `$00:CEF1` reads it again. On the
first visit, `$01:9855` or `$01:A6DB` sets `$1F35` to `$FF` while preparing
the hook. This gives the tip an initialization visit and a late visit on
launch. Subsequent visits use the late pass. Both Spin Wheel variants leave
the gate clear and advance before enemy projectiles.

The [order tests](../../../XSharp.Tests/X2StrikeChainDispatchTests.cs) check
these two orders with and without original slot limits. During a chain,
enemy shots, items and bodies precede the player weapon records at
`$10D8`. The links at `$0B48` follow the weapons. Small effects and type-2
camera records then run. A second weapon reusing a lower slot goes first,
and the last link sees the moved tip on that same visit.

For the [CPU comparison](../../../tools/parity/test_x2_solar_chain.py),
the seeker is reserved on tick 212. Age 1 is its first visit. At age 3,
`$08:98CD` prepares the falling shot with pose `$08`. The player stays at
(968,888) or (840,888) facing the plant at (904,888). The tip starts at
(943,880) or (865,880). Results for the first 24 visits agree on both sides.

| Hook | Seeker hits | Slot free from | Plant hits | Remaining plant HP | Energy after launch spent on hits |
| --- | --- | --- | --- | --- | --- |
| Held normal | 8 | 9 | 13 | 3 | 2 × 128 |
| Charged | 10, 11 | 12 | 19 through 24 | 2 | 8 × 16 |

The [managed comparison](../../../XSharp.Tests/X2SoleSolarWeaponPassTests.cs)
admits a prepared hook through the real controller loop. Initially all
four trials advanced the tip before the receiver could react. They now
check the tip position, phase, receiver HP changes, slot count and debit
on each visit. A replacement seeker is reserved on visit 20. The test
holds the falling player still and permits simultaneous weapon families
to isolate dispatch. It leaves input, player movement and the complete
stage encounter for separate tests.

## Contact and end of flight in the baseline recording

The table below preserves the earlier generic host measurements. It
predates both reserved controllers.

Paired ages are CPU / XSharp. Age 1 is setup, one tick after reservation.
The first difference covers all 11 shared fields, including source frame.
A dash means no hit or no difference during the common lifetime.

| Shot | Direction | Light | Test | First HP loss | Last age | First difference |
| --- | --- | ---: | --- | ---: | ---: | ---: |
| Seeker | Right | 0 | Contact | 29 / 31 | 29 / 201 | 29 |
| Seeker | Right | 0 | Blocked | — / — | 201 / 201 | — |
| Seeker | Left | 0 | Contact | 29 / 31 | 29 / 72 | 29 |
| Seeker | Left | 0 | Blocked | — / — | 72 / 72 | — |
| Seeker | Right | 1 | Blocked | — / — | 201 / 201 | — |
| Seeker | Right | 2 | Blocked | — / — | 201 / 201 | — |
| Beam | Right | 0 | Contact | 9 / 13 | 48 / 13 | 1 |
| Beam | Right | 0 | Blocked | — / — | 48 / 48 | 1 |
| Beam | Right | 0 | Follow | — / — | 97 / 97 | 1 |
| Beam | Right | 1 | Contact | 11 / 13 | 48 / 13 | 11 |
| Beam | Right | 1 | Blocked | — / — | 48 / 48 | — |
| Beam | Right | 1 | Follow | — / — | 97 / 97 | 97 |
| Beam | Left | 0 | Contact | 9 / 13 | 49 / 13 | 1 |
| Beam | Left | 0 | Blocked | — / — | 49 / 49 | 1 |
| Beam | Left | 0 | Follow | — / — | 97 / 97 | 1 |
| Beam | Left | 1 | Contact | 11 / 13 | 49 / 13 | 11 |
| Beam | Left | 1 | Blocked | — / — | 49 / 49 | — |
| Beam | Left | 1 | Follow | — / — | 97 / 97 | 97 |

* **Contact** uses a stationary 16 HP target, an unarmored X descriptor on
  the CPU and a Player subclass in the X2 host profile. Its receiver accepts
  one hit and vetoes repeats. It retains the real entity contact callbacks
  and health subtraction. The ROM leaves the hurt flags set. There is no
  free player motion, recoil simulation or test of the host damage timer.
* **Blocked** disables player contact with $1F1D on the CPU and excludes the
  host player from contact queries. Aim still sees the player.
* **Follow** adds horizontal camera tracking before each blocked beam update.
  It isolates the 96-move timer from range retirement.

The native beam has damage 5 or 3 and horizontal half-width 20 or 11.
It hits on age 9 or 11. The generic host EnemyShot first touches on 12 and
requests damage on 13, then marks itself for removal before moving. The
bright beam selects frames 19 through 22. The host uses frame 18 at either
strength. In Follow both stop on 97. The CPU makes the last four-pixel step,
while the host ends one step earlier in space. Odd global ticks with 1..15
remaining skip the native display submission after movement and decrement.
No pixel comparison is made here.

The native seeker hits on 29. Its owner count drops on 30. The host first
touches on 30 and requests damage on 31. With contact blocked, every compared
field agrees on all four seeker paths. Going left, a pre-move probe at
(799,897) reads material $3B on age 72 and stops. Going right the seeker spends
200 moves, visits all 32 heading records and submits once before expiry.

## Exact contact controls

The X2 USA CPU test in `test_x2_solar_flight.py` now places standing X on
both axes at every inclusive edge and at the next pixel. Each comparison
branches from age two, before the projectile's move. The reference move
determines the new integer origin. Differences below are X's origin minus
that of the moved projectile, in pixels, with positive Y going down.

| Attack | Projectile box | Horizontal | Vertical |
| --- | --- | --- | --- |
| Beam in full light | `$DEA2` | −26 to 26 | −18 to 20 |
| Beam in partial light | `$DE98` | −17 to 17 | −17 to 19 |
| Seeker | `$DEAC` | −12 to 12 | −19 to 21 |

All 48 edge cases check both the player HP byte and entry into `$08:D963`.
They cover left and right fire against player box `$A153`. The bounds
include both boxes. They are not dimensions to assign to the shot alone.

A further 24 branches check ages 82–85 and 96–97 for beams in both lighting
conditions and directions. A hidden beam can still hurt X. The pass that
clears the slot can also take five or three HP, even though it does not
submit a sprite. Each branch starts without damage from earlier probes.

## Setup and limits

The [Sole Solar study](../native-code/x2/x2-actor-sole-solar.md) maps the real
stage 02 markers. The actor starts at (904,952) for seekers or (1032,904)
for beams. The target is 64 pixels to the indicated side and 80 or 64 pixels
above the actor respectively. Camera center starts on the marker. Under a
fixed light, the first beam is reserved on tick 206 or 249 and the first
seeker on 212, 255 or 425. After that reservation only the projectile steps.
The CPU uses the original stage map. The host supplies the single solid cell
at (784,896) reached on the left path and leaves the other sampled cells
empty. The observations do not establish behavior at other map boundaries.

A separate CPU test starts a left-facing charged Strike Chain on age 3.
The same weapon deals one point on ages 18 and 19, the first seeker releases
its slot on 20 and the next seeker reuses both fractions. It is hit on 23
and 24. The chain also damages the plant on 24..29 and 36..37. The request
is prepared directly. The managed receiver check is described above.

Run `python -B tools/parity/native_solar_flight.py` with the pinned X2 USA
image. Add `--compare-managed` to measure matching controller sources.
The [recording](managed.csv) columns after the case name are
age, tick, x256, y256, vx256, vy256, frame, power, hp, active, heading, events, requested. Positions and velocities
use 1/256 pixel, positive right and down. Heading retains the low 13 bits
or −1 for beams. Events use bits 0..2 for touch start, continuation and end.
Active ends at CPU retirement selection or host removal request. The
[comparison](comparison.json) counts differing samples only through the
earlier endpoint and records both endpoints separately.
