# Wire Sponge – lightning selection and drawing (B90)

The [carrier and capsule](x2-weather-children.md) allocate the leeches.
This check follows the logical enemy with selector $2B and a possible
receiver with selector $27. The controls use the X2 USA routines and the
coordinator's authorized observations. Relative visit numbers describe
the controls and do not identify a movie or a game frame.

## Admission and selection

At $02:C866 the unsigned player X comparison retires the controller from
$1780 and suspends it from $1500. The first eligible setup visit precedes
the 120-visit wait. On expiry $02:C8CA requires applied weather 3 and a
clear secondary gate. The next eligible visit consumes one random number
at $02:C8E1 even though the following instruction fixes the choice. A
later change of weather does not cancel it.

$02:CA22 minimizes horizontal distance over live enemy records with
selector $27, with a strict $7FFF upper bound and lower address winning a
tie. It writes a marker on the receiver. $02:C967 follows the selected
address, including a replacement with the same selector. Loss of the
record or a different selector enters the short flash and leaves the
pointer untouched. Searching again would incorrectly target a neighbor.

The receiver runs $02:C5FF on its own visits. The 20-visit blocks use
reloads 5, 3 and 1. A divider underflow reloads without masking the palette.
The end of each block applies the mask, including the visit that clears
the marker and restores the counters. With the sender on either side of
the receiver in the enemy pass, selection occurred at visit 124 and
release at 184. This depends on both actors using their respective slots.

## Strike and helpers

On release the caller samples the current receiver X and the top of the
camera minus 32, preserving both recycled fractions. The head starts at
vertical speed −$800. Each subsequent moving visit subtracts $40 from the
signed speed and subtracts that speed from Y. Group $2D holds image 11
while falling. $00:D211 first samples the current integer position. Its
absence in an isolated call incorrectly allowed a horizontal correction.

$08:CDE2 uses a foot eight pixels below the origin. Flag 4 suppresses the
extra vertical advance. The center, left and right probe offsets are −1,
−7 and +5. The first supported surface stops the search. A center hit on
$39 at $08:D432 follows the slope one tile above. At camera top 221 the
sample at visit 205 was below the contact threshold. Visit 206 corrected
X 3452 and 3456 to Y 423.25 on flat ground, X 3464 to Y 419.25 and X 3470
to Y 416.25 on the slope. The tests translate this layout together,
change the camera height, remove individual support tiles, and change the
incoming fractions. The ground flag remains set until the timer restarts.

Action $0A at $2F:B828 holds image 11 for three visits and 14 for five.
The end flag belongs to the entry into image 15. The head still draws on
that visit and disappears on the first flash. The ordinary and impact
flashes peak at 16 and 31, hold black for six decrements, restore the peak
and then decrease by two and four respectively until underflow. These
values describe the logical fixed color only.

$02:CA8C first requests one type-zero helper in the $1518 pool, at Y−16.
The stage pass precedes the enemy pass. The following setup visits at
$02:CB01 request the next helper 32 pixels higher through subtype seven,
using the next available slot. On a full pool there is no helper. With
only $17E8 available the chain has one member. Higher records can start in
the same pass. A newly allocated lower record waits. Images 12 and 13
alternate in pairs. The helpers are still eligible in the landing pass
and retire in the following stage pass.

## Presentation

The $00:DA22 loader supplies $2D in +$11 and $80 in +$18 for the
discharge in both reviewed outdoor sets. The head and helpers therefore
use OBJ priority 2 and palette 6. The receiver uses $2F, priority 2 and
palette 7. Its marked visits that clear bits $0E use palette 0. Each of
these actors submits to the $EB list. The final attributes came from
the loaded object set. A probe without this setup would have reported
priority zero. An earlier Gap Jumps trace also retained the loaded $2D
attribute across the 4,187 observed controller states. Those states do
not establish that every point in a discharge was visible.

## Coverage

`X2RightodWeatherGateTests` exercises the expiry gates, receptor order,
address changes, marker, head, terrain, trail, pressure, and named saves
during marking and descent. The controller keeps its previous entity
type and one enemy reservation. Its visual has no original slot. The
trail uses separate stage records. New controller and receptor fields
are named-only for compatibility with the positional reader. The tests
round-trip new snapshots. A historical player save was not replayed.

`test_movie_scene_rightod_x2.py` checks the clocks, pointer, animation and
draw requests separately. For priority and same-layer order a controller
may use the unique live image at its recorded index. Multiple owners,
duplicate indices, an orphan, a pending image, another type or an image
with a slot of its own cannot supply the draw. A logical owner remains
logical in the census. Traces without this field retain their old scope.

These checks leave the direct hit and forced receiver response, resolved
palette pixels, color blending with the subscreen, complete
visibility and every pixel of the trail to separate checks. No complete
movie or stage parity is claimed.
