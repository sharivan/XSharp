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

## Armor room and RT-55J

An isolated entry on the earlier implementation failed five checks. The
regular $09 actor and two sprite groups were absent, X had no wait request
and a pre-owned Body upgrade immediately started the 535-visit release.
The [room review](native-code/x1/x1-event-1d.md) places that check after
the battle and the physical capsule admission.

With the X1 boss module loaded, room $1D owns admission of the Body
capsule in its own 256-pixel square. The camera lock and temporary wait
belong to that room. The six entrance pieces fall through the original
terrain and edit it on contact. They do not appear as a completed wall on
entry. The last request releases X and creates the boss while the last
piece is still falling.

| Isolated visit | Observation |
| --- | --- |
| 2 | The seal has six requests left and 60 visits until the first. |
| 61–62 | The first request commits at 62. A full item lane retries on the next visit. |
| 115, 169, 223, 276, 326, 375 | Successive landings occur at Y 432, 400, 368, 336, 304 and 272. |
| 361–362 | The sixth piece and the regular actor at (1744,224) are pending on 362. |
| 408 | The body touches the ground at (1744,415). |
| 544–545 | The claw request precedes its first visit and ten links. |

The table uses the native item bank. Vacating $1628 leaves the two
coordinate fractions intact. Clearing just those bytes on the vacant
record in a second CPU run moves the second and third landings to 170
and 224. The other four landings keep their visits. This control matches
the unrestricted allocator, where each new object starts at an integer.

A live or pending body keeps the room closed. Its removal starts a
96-visit delay, then the capsule must obtain its own regular slot.
The ownership check follows that request even if X already had Body on
entry. Once acquired, the first opening takes 180 visits. Five more
20-visit intervals and a 255-visit tail complete the release. Only the
current player's life suppresses the generators. The scanner remains
available. The optional object module without an encounter provider
keeps its independent ownership and per-life controls.

### Weapon contact at the seam

Both passes test integer centers and include their outer endpoints.
A weapon using the $86:C0BC rectangle previously missed the body at
vertical offsets −39 and +39. At −16 and +34 it passed through the
guard and reached the body. The guard now reflects that column at
both limits. Offsets −17 and +35 still reach the body and ±40 still
miss. Damage row five lasts 30 visits after the accepted body hit.
Only receivers that select closed endpoints in the standard weapon
test opt in. The test compares each part separately, so a gap between
two rectangles is still a gap.

### Exhaustion

At $87:FBFE a failed body reservation leaves both counters at zero.
The first decrement underflows. At $87:FC37 a failed capsule reservation
prepares the opening but reaches an unmatched short return. The managed
code preserves the measured counter states and limits recovery to valid
map commands, ending the room hold safely. No CPU equivalence is claimed
past the undefined continuation. Independent tests cover early removal
and restoring the prior camera limits.

### Repeatable checks

`Rt55JControlTests` and `test_x1_rt55j_motion.py` compare body and claw
coordinates, fractions, speeds, phases and pose clocks. The return, jump,
throw and defeat branches contain 369, 240, 290 and 166 actor observations.
These are controlled branches with a stationary player and explicit stimuli.
`Rt55JEncounterTests`, `Rt55JContactTests`, `X1CaveTests` and
`test_x1_rt55j_barrier.py` cover the room, hitbox boundaries, terrain,
item capacity and effects separately. The local build reads sprite groups
$14 and $16 from the approved source and checks their full digests.
The independent compositor checks each pose.

Full-stage playback still needs to verify X, live and invisible slots,
interleaved weapon contacts, camera shake, layers, submission order and
the transition across player death. No complete movie is certified here.
