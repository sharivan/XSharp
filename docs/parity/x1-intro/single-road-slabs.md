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

The ship reserves object `$08`. The first stage-object dispatch
`$82:E5E1` sets one HP and initializes the deck without submitting it.
The next dispatch `$82:E62A` patches the foreground. The patch and fall
use the wide origin test at `$82:808F`. They allow 96 pixels past the
horizontal edges and 80 past the vertical edges. Each deck has six held
display updates while visible and eleven hidden updates before landing.
Moving the rider, landing and publishing map changes continue while the
deck is hidden.

For detached object `$09`, `$82:E79A` advances motion and contact.
`$82:806E` retires the actor outside a 64-pixel margin. The narrower
`$82:80B4` draw test allows 32 extra pixels horizontally and 16
vertically. Both tests use the previous scroll origin, include the left
and top limits and exclude the right and bottom.

The continuous `--check` pass in `tools/parity/compare_x1_intro.py`
checks occupancy and draw flags, including hidden updates. It pairs
initialized surfaces by their fixed-point positions and stored speeds
and checks deck HP. The pending deck's stale position, velocity and HP,
slot identity, and the rendered pixels remain outside this comparison.
