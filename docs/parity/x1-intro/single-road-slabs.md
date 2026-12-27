# Intro highway single slab contact

The single sections LowerLeft, UpperLeft and UpperRight replace their foreground
cells and spawn debris on release. With a standing player they first publish
support on the following falling update. Joined slabs have a separate path.

| USA 1.0 | USA 1.1 | Release work |
| --- | --- | --- |
| $82:E989 | $82:E990 | Increment the phase twice, load the debris selector from +$0B. |
| $82:E98F | $82:E996 | Call $EA55 / $EA5C to emit debris. |
| $82:E992 | $82:E999 | Call $84:9C0E with the allocator's final index, then skip the flag copy on clear carry. |

The release bytes match except for the relocated debris call. Also checked the
first 96 bytes of the debris helper and the first 48 bytes each of the small
allocator ($82:82D3) and overlap helper ($84:9C0E) in both images. The USA 1.0
probe in research commit b0ba76e9 varied the initial occupied small slots from
0 to 31. Its exceptional low-WRAM alias fixture is synthetic and is outside the
engine behavior covered here.

`HighwayCollapseMotionTests.SingleSlabDoesNotClaimSupportUntilTheFirstFallingUpdate`
places a standing player at (3984,345) on the slab at (3984,386). The second
visit arms 30 ticks. On visit 32 the foreground changes with +$2C and $0BD4
still clear. Visit 33 moves the slab down 48/256 px and reports 1 and 4.
Player displacement remains zero on both visits. This checks contact timing
only. It does not certify the whole falling-floor movie.

## Falling surfaces and display windows

[The earlier investigation](handoff.md) counted 121 occupied deck
records, 95 submissions, and another 262 falling slab records with 39
hidden. These counts describe the original. The [flight log](bee-blader.csv)
and the two landing ages in `IntroBeeBladerTests` separate those deck
totals by encounter. Each interval below includes its endpoints.

| Clip | Deck reserved | Initialized | Submitted | Hidden at end | Occupied | Submitted count |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| First Bee Blader | 2322 | 2323 | 2324–2374 | 2375–2385 | 64 | 51 |
| Second Bee Blader | 602 | 603 | 604–647 | 648–658 | 57 | 44 |

The ship reserves object `$08` by writing the allocation, selector and
doubled subtype. Until the stage dispatcher runs, the previous occupant's
position, velocity and `+$27` remain in the slot. Positions below use
1/256-pixel units. Vertical speed is positive down.

| Prior occupant of `$1628` | X | Y | VX | VY | `+$27` |
| --- | ---: | ---: | ---: | ---: | ---: |
| Small weapon energy pickup | 552960 | 85364 | 0 | 605 | 2 |
| First landed deck | 684032 | 157908 | 0 | 1280 | 1 |

The first stage-object dispatch `$82:E5E1` loads integer coordinates while
preserving both fractions. It clears both speeds, sets one HP and initializes
the deck without submitting it.
The next dispatch `$82:E62A` patches the foreground. The patch and fall
use the wide origin test at `$82:808F`. They allow 96 pixels past the
horizontal edges and 80 past the vertical edges. Each deck has six held
display updates while visible and eleven hidden updates before landing.
Moving the rider, landing and publishing map changes continue while the
deck is hidden.

The parameter for `$08` comes from the original placement. A deck 132
pixels left of the ship's starting X has parameter zero at a 48-pixel
surface offset and two at 80 pixels. Other configurations leave the
parameter unavailable. The position of the moving ship does not identify
the original event.

The landing probe uses the position before the surface correction. In
both releases the center misses, then the sample 111 pixels to the left
encounters material `$3B`. The vertical offset is 23 pixels and the
grounding byte permits four extra pixels in the second encounter. Both
releases leave `$91/$17` as the signed offsets and retain the integer
position from before the last movement in `+$22/+$24`. The pickup and
first deck left distinct positions there at the earlier setup dispatch.

For detached object `$09`, `$82:E79A` advances motion and contact.
`$82:806E` retires the actor outside a 64-pixel margin. The narrower
`$82:80B4` draw test allows 32 extra pixels horizontally and 16
vertically. Both tests use the previous scroll origin, include the left
and top limits and exclude the right and bottom.

The continuous `--check` pass in `tools/parity/compare_x1_intro.py`
checks occupancy and draw flags, including hidden updates. It pairs
surfaces by their fixed-point positions, stored speeds and pending status.
Deck HP and both motion words are included from reservation onward.

## Child and effect records

The burst at `$82:B9E0` reserves child `$0D` with parameter zero. The
integer muzzle coordinates change immediately. Fractions, both speed words
and `+$27` persist until initialization at `$82:8E8C`. In the first clip
the first two rounds inherit four HP from Crusher heads and the third
inherits zero from a vacant slot. All subsequent reservations in these
two clips inherit one HP. The original has 59 and 53 hidden reservations
respectively, then 542 and 489 submitted flight or impact observations.

The highway initializer `$82:E73E` loads the slab's object attributes
and tile base from `$7F:8335` and `$7F:8235`. The burst at `$82:EA5C`
copies both bytes to each fragment before dispatch. The falling-road
recording has `$2E` at `+$11` and `$40` at `+$18` across all 1,941
initialized slab and 3,880 moving fragment observations. Stationary
impacts instead receive the facing bit and initialize their own attributes.

The [movie scene comparison](../movie-scene-trace.md) additionally checks
unique ownership and dispatch in the stage, child and small-effect pools.
It distinguishes stationary impacts and moving road fragments (`$22/$23`)
from deck and wreck debris (`$24/$25`) using each controller's own type and
motion data. Hidden effects still have a script cursor, timer, flags and
velocity. Older managed traces without these identifiers cannot distinguish
the two dispatches of each effect class. Missile steering states and
rendered pixels remain outside these checks.
Historical receipts predate the new reservation checks.
