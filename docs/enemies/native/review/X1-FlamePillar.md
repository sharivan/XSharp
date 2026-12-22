# X1 Flame Pillar return

The revision in [the source receipt](../flame-pillar-source.json) integrates Y
in $82:825D..827C, including its fraction at $07. The return path at
$87:BECE..BEF2 advances animation and compares the unsigned difference of
whole Y words. On underflow, $87:BEE2 copies the base into $08..09. It
leaves $07 and the upward velocity at $1C..1D untouched. Waiting skips
integration. Emergence replaces the stored velocity with +$0100.

Starting at Y 1059 on open terrain, 64 rising updates reach 931.5. Returning
64 times reaches 1059.5, with a whole-pixel difference of zero. One more
return reaches 1061.5 and the reset restores 1059.5. The former assertion
of 1059 lost this fraction. The next rise reaches 932 on update 64 and
930 on update 65, then the following return resets to exactly 1059.

The review tests pin both source spans, exercise these two cycles and check
the engine exposes downward speed 2 while stationary during the repeat wait.

## Stage and effects

The common dispatch at $87:BD75 tests bit 6 of $1F96 after the controller
returns. If the Penguin upgrade is present, the branch to $87:BDA6 frees
the actor before drawing it or testing contact. The sandbox omits the
eight $47 placements when loading this route. This gives the same absent
hazard without modeling the original transient allocation. Event $4C
has a separate handler.

The [terrain receipt](../../../parity/x1-terrain-debris-source.json)
includes the dispatch, warnings, animation table, fragment allocation,
speed tables and shake clock. Regenerate it and the managed tables with
`tools/parity/extract_x1_terrain.py --rom <X1-USA>`. All images below
are existing frames of assembly $7D.

| Remaining wait | Action after decrement |
| --- | --- |
| 19 | Allocate $36 at Y=990, start selector 8 without drawing, then advance images 10 to 12 every four ticks. Expire on decrement 140. |
| 18 | Emit two $35 sparks, selector 6, with no horizontal motion. |
| 16 | Emit the pair with selector 4 and inward velocities of one pixel per update. |
| 7 | Repeat with selector 7. |
| 0 | Play $3F and start the rise. |

The first spark starts at (X,985), the mirrored one at (X+16,997).
They start with upward speed $0200 and subtract $20 before moving on
the allocation update. Once upward speed was negative on entry, selectors
4 and 6 change to 5 and 7. The two warning heights follow the placed
event on custom maps.

At $87:BE81 the first floor edit restarts the horizontal camera pulse
for 32 updates at amplitude 6 and period 1. It runs independently of
the vertical impact channel. Both floor edits allocate up to five $2B
pieces at (X,Y-37), drawing two random values per successful allocation
and using gravity $40. The native bounce height $0C80 is outside this
room's visible and retirement bounds. The review covers the stage
encounter, not a full original movie or arbitrary relocated floors.
