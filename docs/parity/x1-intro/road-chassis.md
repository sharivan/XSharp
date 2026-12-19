# Road Attacker wheels and upper shell

The USA Rev 1 controller dispatches the wheels ($11) at `$81:D551`.
After damage and retirement checks, `$81:D5CC` jumps to `$82:80B4`.
The upper shell ($12) copies the attributes at `$81:DCE0`, applies its
suspension offset and makes its own jump at `$81:DD19`. Both test the
integer origin against the preceding camera before the scroll. The
accepted horizontal range is −32 through 287 at native resolution.

The wheel sprite had remained visible for 445 hidden samples, starting
at TAScar 188. These wheels were already outside the displayed area.
The correction leaves both controllers active. The stopped pair in
[the engine test](../../../XSharp.Tests/RoadAttackerChassisTests.cs)
retains both slots and advances the upper animation across −32 and −33.

The [slot check](../../../tools/parity/x1_road_chassis.py) compares
fixed-point X/Y, image, visibility, direction and OBJ palette as a
multiset. The continuous replay matches 4,116/4,116 initialized records
in [TAScar](frame-advance-tascar.json) and 832/832 in
[cars before Vile](frame-advance-cars.json), excluding repeated frame
zero. Assembly $1F's animation table at `$AF:B18F` matches all 240
bytes of the project's animation stream.

For these recordings every visible wheel and shell submits a draw and
hidden ones submit none. The comparison also checks that wheels draw
before the matching shell. The shell discards the subpixel part of X,
so the ordering check uses columns with one visible pair. It skips the
ordering assertion in ambiguous columns while keeping every actor in
the position and visibility comparison.

## Right-edge clipping

`$80:D76A` rejects an OBJ whose left edge is at X=255. The
[recipe](../../enemies/x1-art-recipes.json) now retains the original
part bounds for shell images 4 and 5 and wheel image 16. Their records
at `$8E:8748`, `$8E:879D` and `$8E:8B4C` match between USA and USA
Rev 1. The existing atlas still supplies the colors.

| TAScar update | Shell image | Previous opaque pixels | Matching after clipping |
| ---: | ---: | ---: | ---: |
| 170 | 4 | 464 | 448/448 |
| 171 | 5 | 516 | 506/506 |
| 175 | 5 | 645 | 635/635 |

These are unobstructed comparisons at slot $0FA8 against each next
displayed PNG. Wheel image 16 reaches X=238 at 184. Its +17 anchor
is covered by the same submission rule in the engine test. The
vehicle flashes at that point, so this sample is excluded from RGB
claims.

The [pixel regression](../../../tools/parity/test_x1_road_chassis.py)
also checks eleven wheel/shell composites across the two movies.
All 12,484 projected RGB555 texels agree. In eight composites, drawing
the wheels last would change 291 texels in total. The host records the
shell submitted after the wheels in all eight. These tests project
existing assets at recorded origins. They do not certify every
occlusion, flash, or the complete graphics backend.

Set `XSHARP_TEST_X1_INTRO_VIDEO` to the folder containing `4/normal`
and `5/normal`, and `XSHARP_TEST_X1_INTRO_REPLAY` to a continuous
run containing `scene.jsonl.gz`. Run
`python -B -m unittest tools.parity.test_x1_road_chassis`.
