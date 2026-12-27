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
