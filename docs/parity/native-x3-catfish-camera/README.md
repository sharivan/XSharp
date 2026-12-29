# B72 • X3 camera follow and the two horizontal player limits

The requested X3 comparison has no scroll or limit difference on
the measured Catfish paths under the controls below. Two controlled
approaches expose a separate difference in player X. Neither
substituted approach occurs in the recordings. The pictured X2
Crystal Snail door remains a separate case.

## Continuous primary scroll

The [recording checks](../../../tools/parity/test_x3_catfish_camera.py)
use one alignment per recording. Begin uses 239, immediately before
the first player logic advance on 240. The five other controls use
sample zero. Subsequent measured player positions, logic advances,
constraint requests and pickup contacts are inputs. No subsequent
camera coordinate or effective limit is fed back.

| Recording | Follow | Pickup gate closed | No logic advance | New requests |
|---|---:|---:|---:|---:|
| Begin | 1,108 | 0 | 7 | 6 |
| Climb | 1,355 | 0 | 8 | 4 |
| Heart | 392 | 89 | 0 | 2 |
| Neons | 701 | 0 | 0 | 6 |
| Frost Shield | 5,445 | 37 | 33 | 0 |
| Tornado Fang | 2,035 | 0 | 0 | 0 |
| Total | 11,036 | 126 | 48 | 18 |

The CPU test enters $00:DA08 with DB=$06 and byte registers.
$1F2B suppresses follow. Otherwise $00:DFC6 sets D=$1E58,
enters mode 2 and follows integer player Y between screen
coordinates 96 and 128, then X at 128. It caps both displacements
at eight pixels, applies the previous effective limits and then
advances requested limits. The test stops at $00:DFEA before
strip preparation. It checks saved scroll, player history, all
eight limits, player coordinates and scroll against the 11,210
observations, including the published words at $00B5/$00B7.
The sixteen ordinary requests enter after the limit update.
Climb 920 and 1313 use the capsule destination before it.

A second run drives the `999a448e` camera and
`X3CameraBoundsController` in the no-display observer fixture.
It sends the measured motion through `Player.OnBeforeMove`,
uses `HandleScreenEffects` and `IsRecoveryPassHeld` for pickup
timing and enables `UseOriginalObjectSlots`. Both scroll
coordinates, the eight limits, the player's fixed-point origin
and camera admission agree at every observation. This checks
bounds and camera motion independently of terrain resolution,
event discovery and player physics.

## First difference and return under changed conditions

Each negative control starts at the prior measured observation.
The last column marks the return to agreement on all
compared fields.

| Single change | First difference | Last differing visit | First clean visit |
|---|---|---:|---:|
| Admit the interrupted Begin 538 again | Top 2574, observed 2570 | 543 | 544 |
| Queue capsule entry as a stage request on Climb 920 | Effective bottom 1536, observed 554 | 942 | 943 |
| Queue capsule release as a stage request on Climb 1313 | Effective bottom 512, observed 514 | 1329 | 1330 |
| Disable the original-slot policy at Frost Shield 349 | Left 1814, observed 1811 | 357 | 358 |

Climb's first displaced screen rows occur one visit after the
incorrect bottom limit, on 921 and 1314. The pickup case exposes
a different order. On contact the player has already moved and
the item can still suppress the camera. On 358 the player is
still waiting when the camera catches up. The [pickup controls](../native-x3-catfish-managed-health/README.md)
cover the separate restoration clocks.

## Controlled approaches

The [CPU tests](../../../tools/parity/test_x3_camera_follow.py)
also cover the threshold carry, signed follow caps, old-limit
contraction, offset phases and expiry. For the horizontal limits
the two runs use the settled viewport, direction and measured
fraction from Begin 679 and Climb 174. They replace integer X
with a position one pixel inside the eight-pixel margin and
supply four outward targets and four return targets at a spacing
of 376/256 pixels. The targets are absolute, so earlier clipping
cannot change a later test input.

| Viewport and direction | Second target | CPU result | Managed result |
|---|---:|---:|---:|
| Begin, left 1536, moving right | 1786 + 6/256 | 1784 + 6/256 | 1786 |
| Climb, left 768, moving left | 774 + 139/256 | 776 + 139/256 | 774 + 139/256 |

On the right, $00:E2C3 writes only the integer X at maximum
scroll plus 248. On the left, $00:E2DF writes minimum scroll
plus eight. Both preserve the fractional byte and velocity.
The managed pre-move clamp uses the six-pixel hitbox, and the
X3 focus path does not run `ClipPlayerIntegerX` afterward.
Player X differs on targets 2–6 in both directions and agrees
on 1, 7 and 8. Camera scroll remains fixed. Neither native store
executes on any of the measured follow visits.

## Reproduction

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_camera_follow test_x3_catfish_camera
```

The first module requires X3 USA. The second requires the
[private Catfish recordings](../native-x3-catfish-complete/README.md)
and either X3 USA for its CPU run or `XSHARP_TEST_X3_WALL_MANAGED`
pointing to a trusted .NET 9 test build of `999a448e` for its
player and camera run.
