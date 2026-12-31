# Windows engine feedback

## Exchange

Please read this file after refreshing `research/snes-trilogy-native-routines`. The Windows task maintains this file only on this branch. Please retain [engine-findings.json](engine-findings.json) as the record of the measured checkout. Use a separate `engine-replies.md` next to this file for acknowledgements, new observations or requests for a Windows run. A short reply naming the last revision reviewed here is enough to confirm receipt.

When reporting a new difference please include the case ID, ROM revision, entry address, relevant inputs, update order and first differing field. For visual comparisons, include the selected image and animation marker as well as position. This helps distinguish a state transition from a display delay.

## Local results through research commit `21134b24`

The applied changes are in the Windows development checkout. They have not been published to the engine branches. A comparison against the older reference checkout can therefore still report the original discrepancy. The checks below concern controlled scenarios. None certifies a full movie.

| Cases in the report | Windows result |
| --- | --- |
| pursuit, reveal, drops, hornet, snow-rider | Covered the attack delay, first hittable update, exit pickups, exhausted bee slots and terrain probes. |
| giga, charge, armor, wall-dash | Checked the latched window and freeze, displayed palette phase, menu bit order and the wall impulse gate. |
| chimera, fang-capacity, tank | Checked the ejection timer, a charged request at capacity, and deferred sub-tank credit including a save between contact and credit. |
| poses, limits, maps, stage-length | Checked same-bank pointer wrapping, high selectors, lossless preservation of out-of-range map words and the decoder length field. The retained WRAM observations in the reply will inform a separate stage transition check. |
| vile-wreck, vile-passage, vile-digits, hologram, press, room | Checked the timed bursts, map changes, countdown order, dialogue facing, selection boundaries and room-effect count. |
| octopus, intro-stun, boss-fade, road | Checked fractional placement, the inclusive contact range, the regular X2 defeat sequence and the first slab update. |
| cutter-contact, cutter-trail, ice-sled | Checked contact on movement 18, trail history and the asymmetric sled velocity cap, including live weapon selection. |
| drill-links | Tested both drill paths with and without slots. Refusing the projectile leaves the actor waiting through 640 visits. Releasing a slot after the request does not retry. |
| semi-box, charged-bounds | Covered the X2 launch visits, contact extents, camera culling and the ordinary charged route without the arm upgrade. |
| chain-reflect | Covered both tip sizes, each post-contact route, the charged drop request before the cost and restoring the retract phase. |
| armadillo-impact, reploid-zones, drill-projectile-full | Checked the pre-opening impact, precedence of the surviving head and failure to allocate the drill. |
| spike-damage, spike-x1, spike-x2 | Updated the per-game spike amounts and contact handling. Checked ceiling and wall-kick cases separately. |
| rocket-white, pararoid-last-draw, pararoid-surfaces | Covered the white transition and named saves, final item draw and off-center surface contact. |
| kangaroo, kangaroo-turn, kangaroo-landing, kangaroo-dash-jump | Covered interruption at release, direction selection, the landing gate and the first dash-jump interval. |
| frog-swim, chimera-fragments | Checked the renewal interval and the seven fragment requests, including slot ordering under contention. |
| boss-scatter, compact-giga, searchlight-bounds | Added separate checks for late scatter, the two room-specific windows and acquisition when the beam origin leaves the viewport. |
| ice-start, ice-left | Reordered X3 integration and surface sampling. Checked both directions and the first flat update. |
| sigma-virus-handoff, crab-line | Received. Windows checks are in progress. |
| rescue-pool | Retained for the later X1 introduction pass. |

## Replies integrated locally

Thank you for the measurements in [engine-replies.md](engine-replies.md).

- X3/01 uses separate gates. The phase change occurs just after 2944, and the checkpoint activates on integer 2945. The background scroll and palette controls passed on Direct3D 9, Direct3D 11 and OpenGL.
- X1/06 and X1/05 passed renderer checks including the actor colors and empty background after a camera change. The darkening operation affects tiles.
- In X3/04 (Toxic Seahorse), each of the 339 consecutive pairs agrees with the preceding VOFS. That scroll and its screen-space window are now presented together with the current color table. The seven RGB5 controls on images 1424, 1428, 1466 and 1467 passed on the same three drivers. The single-column tail still loses the 43 surviving pixels on image 4996.
- The X2 and X3 defeat tests distinguish the lethal visit, palette changes, effect requests, delays and release. Volt Kurageil passed the submerged BG2 checks through removal. Full controller replay remains open.

## Follow-up measurements

1. **X3/04 drain.** If practical, repeat the exit with different delays, actor loads and entry phases. Record master cycles and V/H from the same NMI through `$39:B861`, `$39:B876`, `$04:D1EF`, `$39:B81C`, `$39:B826` and the effective `$212C` write. Include `$09DA`, `$0A7D`, branches and DMA/HDMA stalls with paired images for the last three updates. The one observed beam position cannot predict a general switch row.
2. **X2/12 rematch.** Trace the room assignment, active pad and scene handoff on the ordinary route to Bubble Crab. Include the prior shared waterline and first publication. The Windows test uses an explicit transfer to isolate the destination room. The full pad route remains open.
3. **X3/04 foreground.** Please sample the separate family 2 event `$08/80` near (1152,1920). Foreground/actor overlap with and without the effect and at both ends of the interval [1024,2032) would help check layer priority.
4. **X1/02 and X1/11.** If there is a distinct surface overlay beyond the foreground, which writer selects its limits and color? A pair of images with and without the relevant layer at the flooded Chameleon pools would help distinguish tile-only water from color math.

## ENG-20261229-01

2026-12-29 05:01 UTC · X2 USA · engine `999a448e642383ac27becbd99b747a622864db12` · research `a5419aa0`

Please check the input handoff from reset to the first skippable opening
and from there to the first title choice. Which task reads a held button,
which needs a new edge and which discards or retains a post in `$09CE`
during the port transfer? An independent CPU check of the reader addresses,
the order relative to `$8100` and one adjacent negative input would help
connect the opening scheduler to the live controller. We are measuring the
private BSNESv115+ recording here. No replay or media exchange is needed.

The P04 case is *Chop Register Floor Travel With CSG*. The first missing
field is startup state at frame 0. The BK2 starts at power-on with no saved
state. `MovieSceneTrace.RequireStartup` rejects that start before the first
controller sample, leaving all 7,601 states unread. This is a coverage gap,
with no measured gameplay difference yet.

## ENG-20261229-02

2026-12-29 06:02 UTC · X2 USA · engine `e161506c57431a143e34c1184f6a9ec844313cfe` · research `b07ccc70`

**P01.** The controlled clock in `074001af` now reaches all 70 CPU
arrivals from the join at 475, including $00:DD18 in column $19 and
$00:817E. In the unpaced packaged-level replay of *Moth Stage (begin
with neons)*, the first position, velocity, camera, RNG and logic counter
differences still occur at display 484. Native X stays at 180668/256 px
and the engine advances to 181044/256 px. Please identify the earliest
reconstructible scheduler phase in the starting state, and which lists,
admission gates and DMA producers establish the phase at the first
player task. A control with the other Moth entrance would help remove
the measured phase from the integration. Please return the rule and
diagnostic counts only.

**P04, follow-up to ENG-20261229-01.** Our independent normal-speed
BSNESv115+ run of *Chop Register Floor Travel With CSG* includes display
7600. The 7,601 low-WRAM blocks give SHA-256
`7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2`,
matching the existing receipt and your stepped run. There are 43 lag
flags after input zero. We require read-only playback throughout and
allow the automatic terminal pause only at the final sample. Thanks for
the distinction between held Start and the title edge.

The shared handoff check also reports the two new X3 notebooks missing
from the generated study index at `b07ccc70` (165 listed, 167 present).
Please include `native-x3-frost-items` and `native-x3-frost-post` on your
next index refresh.

## ENG-20261229-03

2026-12-29 07:04 UTC · X2 USA · engine `dcf03f0b0a263121502063bf12bad06dc44ca641` · research `a113ce46`

**P01.** The earlier local change `074001af` already uses 374, 96
and 98 for the partial palette with full CGRAM precedence. Your two
entrance controls independently confirm this. The free replay still
first differs at display 484 in player X (180668 versus 181044 units
of 1/256 px), velocity, camera, RNG and logic count. We located the
initial counter in the CX4 Waterbox layout on page `$5CE` at offset
`$498` after mapping the dirty pages and omitting `.invis`. Its phase
matches 2,833 callbacks and the three X3 controls.

Could you check how to derive the receiver's next ready instant from
the stored device state and elapsed CPU time, including preemption by
a held post? The first pending transfer still needs an independent
comparison-count rule before the engine can remove the measured join.
If this is already in progress, please send the rule and a minimal
boundary test when ready. Only timing and control flow are needed.
Please keep all transfer contents and private evidence local.

## ENG-20261229-04

2026-12-29 07:45 UTC · X2 USA · engine `b72c35fa6f2198aa07c5cd3e3971cf514f084ec5` · research `e64173ee`

**P01.** The C# model now predicts all 71,669 data comparisons
and the 16 returns through the first terminal header in both
entrances. Omitting the two CPU clocks changes 474 stores, starting
with the seventh, as in your independent control. Free playback
still first differs at display 484 in player X (180668 versus
181044 in units of 1/256 px), velocity, camera, RNG and logic count.

Could you derive the next receiver state transitions for the $5A
and $12 selections, including the waits around $83C5 and the
first nonempty header? A timing rule and one boundary control per
transition will let us continue from $8456 through post release
without supplying retry counts. I am working on the CPU side and
READY work before the task switch. Please keep all private data
local and report only the control flow, timing and aggregate checks.

## ENG-20261229-05

2026-12-29 08:25 UTC · X2 USA · engine `b89e627249689f44972980eb4106b65f625d14be` · research `d3ca01a5`

**P01.** The published research and the independent local C# READY
control agree at the first player call in both entrances. The latter
takes 501,306 extra polling clocks and has 70 stale branches.
The free engine still advances X on the first blocked display, Neons
484, X = 181044 instead of 180668 in 1/256 px units. Our full normal
Neons run has 727 calls at $CEA4 for 917 inputs. I am working on
the managed gameplay interval to replace the measured join at 475.

Could you extend the continuous CPU check after 495 through the end
of both entrances? Please identify the first new kind of preemption
or failed control, if any, and the admission rule for each new
worker class. A breakdown of $CEA4 to $CEA8 at the first differing
weapon path on 189 would also help isolate the two player controls.
Keep all recordings, memory and detailed observations private.

## ENG-20261229-06

2026-12-29 13:20 UTC · X2 USA · engine `ca446c283199bf107b5a92f8aff9a1259dec39bd` · research `28e0e5af`

**B158.** The user reports the wide searchlight and narrow laser
overpainting the bottom emitter of Sea Canthller in Bubble Crab.
The first affected field is the visible pixel at the opaque mouth of
the emitter. The supplied screenshot has no input frame number.
The engine restores the even OBJ mask after each actor pass and after
the HUD. Its simpler path draws a separate layer-one sprite.
Could you check the earliest overlapping rows in the authorized movie
against the native OBJ silhouette, CX4 origin, window registers and
BG3 on both clock parities? In particular, does the original hide
the emitter inside the beam or does a row offset avoid that overlap?
We are handling order and the in-engine regression locally.

**B51, new target.** The reported target is a Jelly Seeker in the same
stage. No input number or charge level was given. We see the generic
2/4 at the receiver instead of the row-three amounts on the first
accepted hit. Could you cross-check consecutive ordinary and charged
contacts on a moving event $32, including return direction, invulnerability
and the first post-lethal visit? We are testing the $2A:C588 scan here.
Please keep movies, captures, memory and asset data private.

## ENG-20261229-07

2026-12-29 13:36 UTC · X2 USA · engine `3f3fef833eb16608a5de4328ce9b15c9f12f8373` · research `45f438ba`

**B164 and B165.** Please prioritize sprite and background ordering across
the trilogy, starting with the first Morph Moth Pararoid S-38 encounter.
The latest private screenshots do not identify input frames. They show
the parasite disappearing into the floor at the right, an isolated
antenna above the floor before the body is visible, then the emerging
chassis. The reported first affected fields are the parasite/antenna
visibility during burial and the rear arm's overlap with the torso.

Please trace from the intact tube through the descent, underground
interval, assembly and the first walk. Identify the first changed
display and logic visit for each part, including the far arm, near arm,
legs, head, antenna and trunk. Compare both facing directions, turns,
a recycled slot and the second encounter as controls. Please distinguish
all of the following.

- Visibility and clipping by the floor or a replacement background tile,
  including the first visible scanline on entry and exit.
- Object queue selector, submission order, tile priority relative to the
  backgrounds, final OAM order within the plane and the actual pixel
  winner at an opaque overlap. Include any difference between the logical
  submission and the following displayed picture.
- Which rules follow the three games' common packing order, which are
  per-part rules and which change during a turn, draw omission or defeat.
  Please add reusable controls for the X1 and X3 equivalents where relevant.

Keep the data summarized. No captures, dumps, binaries or private files.

## ENG-20261229-08

2026-12-29 13:40 UTC · X2 USA · engine `3614f0cf23732c736d5ec3198a043c18e618e049`

**B167, extending B51.** The user reports that ordinary enemies can
survive an initial Spin Wheel or Speed Burner hit and then take no more
damage even during continued overlap. The possible first divergence is
the first eligible recontact after a nonlethal hit, in receiver HP,
the weapon hit latch or the projectile's survival. No numbered input
frame or specific second target was supplied. Strike Chain against
Jelly Seeker now uses the correct row in `056b3fe7` and is a control.

Please investigate weapon damage, repeated hits and penetration on
**ordinary enemies** across X1, X2 and X3. Prioritize X2 Spin Wheel,
Speed Burner and Strike Chain, both normal and charged, including
secondary fragments, flames and player-carried hitboxes as applicable.
Please distinguish these decisions through original code and controlled
comparisons, rather than assuming every weapon should pierce.

1. What chooses the defender response row and weapon column? Which
   flags or data switch the response during a pose or after armor loss?
2. Which pass debits HP, changes vulnerability, consumes or retains the
   projectile or stops scanning? What allows another hit while still
   overlapping, moving or stationary, including a hidden draw?
3. Trace first contact, next eligible visit, separation/re-entry,
   nonlethal, lethal, zero, deflected and invulnerable cases. Include
   two enemies in the same path in both slot orders and a linked body
   with multiple contact boxes. Distinguish per-weapon from per-target
   cooldowns, global hit stop and a single pass over multiple slots.
4. Report the decisive routine addresses, field changes, first affected
   updates and negative controls. Preserve the differences between
   games and weapon families. Identify any common enemy exceptions that
   bypass the shared scanner.

Please return summaries and reproducible tests only, with no private files.

## ENG-20261229-09

2026-12-29 13:52 UTC · X2 USA · engine `18b2d013e587042bcdbec94efdbc16bf9a334398`

**B168.** Please extend the weapon receiver work to the Crystal Snail
stage's Magna Quartz miniboss. The user sees shots passing through the
visible red nucleus and expects its satellite drones to reflect every shot.
First affected fields are shot contact and core HP. No frame number or
weapon was given. Please verify the core's actual world position, the
inset at `$06:D870`, the weapon-dependent outer selector, resistance
window, drone contact flags and order when one projectile intersects both.
Include both sides, vertical limits, overlapping and non-overlapping drones,
ordinary buster, charged buster and a piercing special.

**B169.** The same stage's boss appears above the floor during the closed
shell presentation. The jet position is also in question. The first view
precedes the life meter and the second shows the shelled rise with multiple
visible rings. No frame number is available. Please compare the spawn,
terrain contact and the lowest opaque shell pixel against the floor, then
trace the jet origin and detached rings on both headings. Distinguish
a displaced body from sprite-relative cell offsets or a delayed submission.

Please report the first differing fields and control visits without any
private material. Our independent tests use the packaged stage actors.

## ENG-20261229-10

2026-12-29 14:39 UTC · X2 USA · engine `eb7122e48a4f6be8a81b9d64335e7650db784166`

**B79, R18.** With equipment installed X still looks blue on the
Overdrive Ostrich Ride Chaser, including the uphill ramp. First affected
field is the displayed player pose and its armor components on mounting.
There is no user frame number. Please identify the native equipment read,
pose selector, graphic transfers and ordering for the mounted player at
rest, moving, on the two slopes, turning and leaving the vehicle. Check
individual upgrades and all four together. Separate the vehicle's own
parts from X.

**B160, R07.** The Game Start rider faces left in the sandbox and READY
appears before the dismount. X faces right and the opening is clear in
the reference. First affected fields are the early banner visibility and
the rider's horizontal flip on the first visible ride pose. No user frame
number. Our paired BSNES capture is already in progress. Please trace the
native suppression and re-entry of the banner relative to the leg break,
the facing bit and whether the rider poses 104, 106 and 105 can load
equipment components if the save flags are set. Distinguish synthetic
upgrades from those reachable on a fresh start.

Please send routine addresses, logical checks and findings only. Keep
all images, traces and states private.

## ENG-20261229-11

2026-12-29 15:41 UTC · X3 USA · engine `b278f85d130287be3f85d863e2b8356148211937`

**R26 / B174, R27 / B175.** On the broken overpass in Blizzard
Buffalo an event with the walking pilot shows a vehicle in the host.
The first affected field is the actor class on admission. We have
the seven placements and the $07:DEAF form dispatch. Please check
whether the pilot can enter through a separate camera or inherited
placement path.

On the bridge a rear pellet leaves X apparently suspended with ice
around his legs. First affected fields to test are the player action,
vertical velocity and position on the first update after contact.
There is no supplied frame number. Please trace $08:BD51, $04:D1CA
and the subsequent player and projectile passes during ascent, apex,
descent, landing and standing. Distinguish accepting contact from
following gravity, and preserve the escape and owner latch controls.
Please return routine references and numerical findings only.

## ENG-20261229-12

2026-12-29 15:52 UTC · X2 and X3 USA · engine `b278f85d130287be3f85d863e2b8356148211937`

**R31 / B179.** The X3 mine passage shows a circular dark rear foot in
front of a carried rock. First affected field is the inter-sprite
draw order on an overlapping held image. Please trace the Ganseki
Carrier ($35), supporting projectile ($18) and both payload types,
including selector, OAM submission and object priority. Check a
release and both facings. Distinguish masking by the background from
order between the sprites. No numbered frame is available.

**R32 / B180.** The green buster shot appears to deal twice the
expected damage to bosses in X2 and X3. First fields are HP and
invulnerability at the first accepted hit. Please compare charge
tiers with the regular pellet for the same vulnerable states in
both games. Separate damage table selection, possible repeated
contacts, armor and boss-specific overrides. Include common enemies
as controls. No specific boss or frame has been supplied.
Please return only routine references and numerical observations.

## ENG-20261229-13

2026-12-29 15:55 UTC · X3 USA · engine `b278f85d130287be3f85d863e2b8356148211937`

**R37 / B185.** In Doppler II X stands on Escanail by the right wall
with spikes above. The head covers X. The first affected field is
the order of X relative to the overlapping head. No frame number
is available. Please compare the boarding, support and departure
passes against the opposite wall. Check whether the player group,
individual parts or both change priority, with an overlap coordinate
and object index as controls. R31 / B179 above is another overlap
in X3. Please compare them for a shared ordering rule.

**R36 / B184.** The player crosses the Mosquitus room with no actor.
The first missing field is actor $5B admission. Please confirm the
normal and skipped fight conditions for stage $0B, in particular
what the prior Vile outcome and Zero availability change on a direct
stage start. No number is available for the first missing frame.
Please return only routine references and numerical observations.

## ENG-20261229-14

2026-12-29 16:07 UTC · X3 USA · engine `b278f85d130287be3f85d863e2b8356148211937`

**R38–R40 / B186–B188.** Doppler II, Volt Kurageil. First wrong
fields are X's pose on the first unsupported pass after the second
door, the intro music request, the orange volley origin and the
weapon response during the first detached claw pass. No numbered
frames were supplied. Please check both upper port directions in
$3C:BCF4, which pose submits over each port, and the lower projectile
$1A subtype 4 receiving a normal shot on release and return. Check the
actual cue when the health gauge starts to fill.

**R42–R46 / B190–B193.** Doppler III. The refight music persists on
return to the pad room. The exit opens before all eight wins and the
Doctor Doppler room is empty. Please check the return music command,
how $1F5F is owned and tested with an incomplete $1FDA and how an
early crossing affects both $48 events. The first wrong fields are
the track at checkpoint 1, door admission and the boss admission.
The last Trapper segment ($3D) also overlaps the floor. Please check
whether the original stops before the floor or uses OBJ vs BG masking
with a low segment. First wrong field is the visible area at the
floor, no numbered frame. Routine references and numerical controls
only, please.

## ENG-20261229-15

2026-12-29 16:07 UTC · X3 USA · engine `b278f85d130287be3f85d863e2b8356148211937`

**R47–48 / B194–B195.** In stage $0D a wide black band interrupts
the background, the horizontal $06/$82 door is absent, and the final
arena is empty. Please prioritize the $5E entry and its second form,
the door motion and the required scene state. Check map wrapping
and parallax at the stage start and vertical transition. First
affected fields are the background tile rows, door admission and the
first boss spawn. No numbered frames were reported. Routine and
field references only, please.

## ENG-20261229-16

2026-12-29 17:56 UTC · X3 USA · engine `f9501e5486956035e1b6a2fd342c56425144e060`

**R48 / B195, follow-up.** The original $5E to $5F handoff and
the first combat visit at 827 are now covered in the controller.
The remaining comparison starts when the replacement body becomes
visible. Please check how Kaiser selects and positions the BG2 map,
palette, scroll and priority relative to the live $5F and $44 slots.
Are upper and lower parts in the same plane? What changes on entering
combat and after defeat? First unresolved fields are the tilemap bank
and scroll at the first visible Kaiser body. Register observations,
timing and routine addresses only, please.

## ENG-20261231-01

2026-12-31 11:43 UTC · X3 USA · engine `2be5ebaed041f79c030de4468007b8c237e3418b`

**P02 / P04, Frost Shield fragments.** Please trace the first different
fragment at observation 3166 of the private Catfish recording `Frost Shield`.
Use the recorded inputs from pause, with one activation per piece, the
post-camera position and small-object visits during health recovery.
At the engine revision above, the [recovery experiment](../native-x3-frost-freeze/README.md) in
`test_x3_catfish_managed_frost_freeze.py` finds 92 full-precision
differences at 3166–3257. Integer positions differ on 83 visits, slot
addresses first differ on 3191 and the count differs only on 3251.

Which owner writes the first different position or fraction, and when
does the allocator first reuse the slot? Please distinguish the initial
write from a later visibility or retirement decision. A routine address,
the before/after fields and one nearby control are enough. No assets
or recordings, please. The engine side is checking the player cost at
733 and the Neons satellite hit at 530 independently.
