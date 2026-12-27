# X1 Chameleon cave

## Reproduction

The shipped Sandbox X1/02 package has a pair of events at each mouth of the cave.
Before registration the four admission checks in `X1CaveTests.cs` found no active
pair at the column crossing. They use both original and unrestricted object
slots. The fixture retains the package's foreground geometry and isolates the
relevant records to avoid unrelated collisions or random draws.

| Record indices | Family, selector | Role | Strict first allocation |
| --- | --- | --- | --- |
| 19, 31 | 3, $18 subtype 1 | Stationary weapon scanner | $0E68 |
| 20, 32 | 0, $0D | Falling-rock producer | $1628 |
| 23 | 2, $1D | Armor room | Camera event pool |
| Produced | 3, $18 subtype 0 | Rock | $0EA8 with only the scanner present |

Only these reviewed types were enabled. A second marker cannot double the
production rate. The producer runs ahead of the scanner. Both require camera
left in [1088,3232). Only production also requires top at least 320.

## Production and terrain

The [producer review](native-code/x1/x1-pool-f336-0d.md) and
[actor review](native-code/x1/x1-actor-18.md) separate the 30-visit timer from
allocation and the later actor filters. Admission selects an excluded high
nibble and consumes the first count. Each attempt reloads before the terrain
or pool checks. The candidate X is the 16-pixel-aligned camera left plus 136
and a signed high nibble distinct from the previous draw. An all-zero fixed
point on custom seeds skips the stalled attempt. A missing ceiling on a custom
map retires the rock at the map edge.

The producer rejects a solid probe 32 pixels below the candidate. The rock
checks its horizontal range [1504,3104), the extra random gate within 24
pixels of X and a ceiling probe nine pixels above, climbing in 16-pixel steps.
Material $34 rejects the candidate. Higher values start the emergence script.

With seed $1234 and X held 256 pixels from camera left after admission the
following controls use the real stage geometry. The visit numbers are test
observations. Production code uses local counters and collision rules.

| Visit | Observation |
| --- | --- |
| 1 | Exclusion $60, timer 29 |
| 30 | Left 1536 produces (1672,616). Left 2848 climbs four rows to (2984,552). X at 2976 rejects the latter before climbing. |
| 45 / 46 | The first rock waits, then the animation marker arms the fall at two pixels per visit. |
| 60 | The second selection is $F0 and X is 1656. |
| 69 | First rebound at Y 728, upward speed 496/256. |
| 81 / 82 | The right foreground map changes from $287 to $227. |
| 111 / 112 | The left foreground map changes from $286 to $227. |

The scanner walks nine probes for each eligible shot. A class-$34 hit
immediately writes $226, attempts four fragments and continues scanning.
A pellet at X 1663 or 1665 edits both cells from right to left. At 1664
only the right one changes. The last successful probe supplies one impact
position. Three or zero free effect slots still allow both edits.

The existing terrain extractor now verifies four cave variants, four animation
selectors and the signed fragment velocities. The group $4E build resource
uses the local asset source. Its 14 poses are compared to the independent
compositor. No level package, ROM, image or capture was changed.

## Armor room and outstanding work

The [room review](native-code/x1/x1-event-1d.md) gates release on entry and
the subsequent room sequence. The package exposes a physical Body capsule.
The bridge checks ownership only after the room's unsigned X-minus-48 gate.
It counts the 180 initial visits, five further 20-visit intervals and the
255-visit tail before suppressing both producers for the current player life.
The scanner remains available. Pre-owned armor alone does not silence the
unvisited cave. Tests exercise capsule acquisition, pre-owned armor, return
on the same life and a replacement player who still owns Body.

The complete RT-55J encounter, room lock, entrance pieces and six row effects
remain separate work. The capsule bridge provides a release signal in the
current package. It does not establish the original encounter duration.
Full-stage Windows playback still needs to check all live and invisible slots,
camera and shake timing, X, weapon contacts, room transitions and death reload.

The isolated suite covers 26 cave cases. The independent Python controls
`test_x1_cave` and `test_x1_rt55j` cover 18 cases. The terrain extractor's
`--check` reproduces the JSON and generated C# tables. These are bounded
controls, with full movie coverage still open.
