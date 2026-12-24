# Camera locks and dynamic splitters in X1, X2 and X3

The revision-pinned [source bytes](native-spatial-triggers-source.json)
retain bounded control spans for the same three ROMs as the
[native event root inventory](native-event-handlers-source.json).

### X2 camera enemy slots

The X2 camera reader at 00:DD4A indexes 00:DA75 by event type. Type
3 calls 00:DAE5 and takes the first free 64-byte slot from 0D18 through
10D7 (15 entries). With original slots enabled on X2 maps, the X2 enemy
module reserves that capacity during camera admission for its common
roster, Aclanda and Scriver. Linked parts still allocate during actor
initialization. Cannon Driver and Disk Boy reuse their body reservation.
The separate X2 scanner remains available for legacy and unlimited hosts.

Regression coverage includes an exhausted column, cancellation of a
pending spawn, re-entry into the freed slot and a Disk Boy shield created
after its neighboring placement. Direct scripted enemies outside the
camera reader still depend on their individual allocation paths.

### X2 streamed camera locks and shared controller slots

The same reader dispatches type 2 through 00:DA79 to 00:DACB. It scans
16 records of 16 bytes from 1D18 through 1E08 for the first empty word.
When all are occupied the reader skips the event. The standard pass at
00:D05E and restricted pass at 00:D07F both walk those records in ascending
order through the table at 00:F838. The restricted pass tests the sign
bit of the state byte. The slot-order regression covers ordinary updates.

Event 00 at 02:EB1C resolves its rectangle through 02:EBE9. The marker
in the event stream controls admission. At 02:EB53 the integer player
coordinates select which limits to write. At 02:EB99 the entire rectangle
determines retirement, with the same asymmetric edges as X3 below. For
example the first X2/00 marker is (1280,608), eight pixels below the
rectangle center. With scroll Y at 512 the marker enters on rightward
scroll from X=1023 to 1024. The rectangle ends at 1312, so it survives
at X=1376 and leaves at 1377. Returning left exposes its column at 1311.

The exporter writes relative markers for all 312 X2 camera locks.
Regeneration checks their order alongside 162 dynamic splitters,
32 checkpoints and six debris crossings in the package and recompiled
project. X2/12 has none. The debris hook inserts crossings in source order
even when two events share a column. The optional original slot limit
applies to these streamed controllers. The camera bands and retirement
test also apply with unlimited slots. Other native event types can still
occupy slots in the original, so this is not a complete occupancy trace.

### Admission order during diagonal scrolling

X1 00:DC61, X2 00:DC59 and X3 00:DE43 call their column readers at
offset +68 before checking vertical movement. The second call at +125
runs ten times from camera X minus 32, adding 32 each time. The first
matching band now determines admission in the common scanner and the
separate X2 enemy dispatcher. Candidates in the same band retain their
enumeration order. A corner placement receives one request per scan.

The diagonal regression moves the camera from (0,0) to (32,1). The
marker at (288,245) must precede (64,260) and (128,260) even if created
last. The X3 variant also checks admission with only one free slot.
Within a band, the entity factory enumerates in creation order. The X3
exporter creates shared terrain receivers once and emits each type 2
event 0C marker at the corresponding source row. Grouping entrances at
the start of the entity list had moved them ahead of other events.

The package regression checks the sequence of class and placement for
camera locks, checkpoint 0B, terrain entrances and dynamic splitters
across the 15 X3 maps. In X3/02, column 1408 has locks at Y 640, 640,
840 and 840 followed by a terrain entrance at 896. The engine test
loads the lock and entrance rows, scans from left 1151 to 1152 at top
660 and checks all five slot assignments, including the different limits
on coincident locks. This isolates the column with an empty pool. Other
event types and occupancy during full routes need separate validation.
This review covers camera event 00 and dynamic events 15..1A. Other type2
events, indirect extra actions and all placements still require review.

## X3 terrain groups (type 2, event 0C)

03:C7B3 uses the group to select actor, count and starting row at
06:E02B/E033/E03B. Approaches from different sides can reference the
same group. Export each row once, in descending order within its group.
X3/01 uses group 0, 02 uses 1, 03 uses 5, 06 uses 7 and 6, and 08
uses 4. Group 3 has the additional current outputs described below.

The 23 receivers, including both current motors, read positions and local bounds from 06:BE51 + 16 * row.
07:BA27 tests the first box with the actor resistance and then checks
the second with resistance 0F. Rows 4 and 5 have both boxes and share
one health pool. Rows 0 through 3 only have the second box. The importer
reads 25 attack columns per row from the ROM for the buster, Z-Saber,
Triad Thunder, Gravity Well, Frost Shield, Tornado Fang and Ride Armors.
Zero damage remains an explicit rule. A value of 80 hex omits the attack
from the allowlist so the receiver can reflect it. A third component in
a weapon:variant:part rule distinguishes the attached saber beam, second
cross shot, electric arc and ground discharge. Component rules take
precedence over variant and family rules, including on continuing contact.
Rows 0C, 0E and 0F of the 06:E4A5 directory distinguish armor-only
receivers from drill targets and fragile surfaces. 02:C411 resolves
foreground runs through 05:E739. Every receiver sends OnBreak to its
own env_map_patch with a four-update delay, independent of its lifetime.

The Ride Armor columns in the X3 resistance tables have the following
values. Column IDs and addresses are hexadecimal. Damage is decimal.

| Receiver | Fist 19 | Strike 1A | Extension 22 | Hawk 23 | Frog 24 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 0C at 06:E9D1, including both current motors | 16 | 16 | 16 | 16 | 16 |
| 0E at 06:E4EB, drill rocks | 16 | 32 | 48 | reflect | reflect |
| 0F at 06:E511, fragile areas | 16 | 32 | 30 | 1 | 7 |

01:C0B6 checks bit 08 for column 1A. The attached Kangaroo drill
uses column 19 even during the drill dash. Only the separate drill
actor uses column 22. The fist tests the individual target boxes
with inclusive edges. The first matching box selects the resistance,
including when the chassis and the fist overlap different regions.
The export regression checks the primary rules on all 23 placements
and both secondary regions across X3/01, 02, 03, 04, 06 and 08.

Run LevelSmoke with X3/02 and --terrain-blocks to check a loaded group,
its damage policy and the timed map edit after a forced break.
test_x3_terrain_geometry_and_foreground_runs compares all rectangles
and replacement cells against the supported US ROM. These checks do
not cover gameplay with every weapon, debris or vehicle variants.

The nine camera entrances use logic_camera_group. CameraEventSpawner
admits each marker through the usual moving camera bands. 03:C7C7
calls 04:D3E8 to exclude concurrent controllers. 03:C7D9 decrements
the remaining count and calls 03:C837 once per update, in reverse row
order. 03:C81A checks scroll 1E5D against the half-open range from
06:E043 + 4 * group after the last allocation. Outside the range the
next update retires the group at 03:C7E7. XSharp retires only the
named placements and retains their outputs. Destroyed members stay
absent as damage receivers.

### Terrain bursts and vertical shake

After setting the destruction flag, 07:BA8B requests 30 updates from
04:D5A2 with strength 1 and interval 1. The exporter reads the three
immediates and shares one env_shake named terrain_shake between the
receivers in each level. Its OnBreakEffects connections restart one
clock. The presentation offset is (0,1) on even updates 2 through 28
and zero on the remaining updates. X3/02 --terrain-blocks samples all
32 updates through expiry and checks that re-entry does not repeat it.

07:BAAA masks the byte at placement offset 0B with 7F. The result is
a byte offset into the signed X,Y pairs at 06:BE09. A zero word ends
the list. Each call to 02:DED5 adds both signed bytes to the integer
actor origin, requests small effect 02 with sheet 08 and selector 05
at 04:D6AE, then requests cue 23 even on failed allocation. The script
at 3F:8598 has nine visible entries with durations 1,2,3,3,3,3,3,2,2
followed by an 80 marker. XSharp steps an ExplosionEffect subclass, queues the
common explosion sound independently of the visual slot and uses the
retained slot fractions when the X3 pool is enabled. The exporter
stores the signed pairs in func_breakable.ExplosionOffsets. The ROM
regression verifies the ordered offsets for all 23 placements.

OnBreakEffects also runs on the first update of an imported state
04/00, just before the four-update countdown. State 04/01 and a
previously broken placement skip that request.

### X3 movie starts during terrain effects

The 40 small records at 1818 have a stride of 20 hex. For effect 02,
sheet 08, selector 05, 01:F31C initializes a pending record even when
the previous slot owner left a stale timer. In an initialized record,
the pointer at +14, remaining ticks at +13 and image at +17 locate
one of 22 updates. Image 05 occurs twice. Import resumes without
requesting the allocation cue. At 00:DB07 the dispatcher clears bit
7 of +0E. The next tick retires a burst if no low bits survived.
02:D636 tests integer coordinates against foreground scroll plus a
32-pixel margin, excluding the far edge.

00:DFC6 selects independent horizontal and vertical clocks with bits
0 and 1 of 1E88. 00:E317 and 00:E348 decrement duration (1E89/8A)
before sampling. A zero countdown (1E90/91) reloads the interval
(1E8E/8F) and toggles bit 7 of 1E94/95. A clear phase adds unsigned
1E92/93 to 1E5D/60. Subtract this active displacement once when
recovering the logical camera. Reuse the terrain receiver for a
matching vertical clock so the next impact restarts the same pulse.
During READY, 00:9C09 dispatches effects before camera motion. In
gameplay 00:DA0D runs camera motion first.

The ROM tests pin the routines and script. Managed tests construct
records for both update orders, all ages and repeat imports. The
four Catfish starts, Frost Shield and Tornado Fang sampled locally
contained no active matching burst or shake. A movie starting during
the effect remains necessary for visual and whole-scene validation.

### Destruction flags and re-entry

07:B9D8 reads a 16-byte row at 06:BE51 + 16 * index. The word at +0C
is the destruction mask for this stage. A fresh break at 07:BA73 sets
the bit in 1FE0 with TSB, starts a four-update countdown at actor +36
and then calls 07:BAC5. Initialization also calls 07:BAC5. When the
bit is already set it writes the foreground through 02:C411 immediately
and sets the state bytes at +01/+02 to 04/01. This bypasses the hit
and the normal delay. The two motors use masks 1 and 2, matching 39:BB9F.

The exporter reads DestructionMask for 23 placements across X3/01, 02,
03, 04, 06 and 08. OnBreak retains the four-update delay. OnRestoreBroken
reapplies the same patch without firing OnBreak. On X3/04 the current
stops on OnBreak or OnRestoreDestruction as soon as the motor flag is set.
The dormant placement stores GroupBroken in its serialized parameters.

The normal enemy pass at 00:D9D5 calls 00:DCC0 before the call at
00:DA2D to the type 2 dispatcher at 00:DB5D. A broken member allocated
by 03:C837 therefore runs 07:B9D8 on the next update. It applies the
map during initialization. With native capacity enabled the slot stays
occupied even though the receiver cannot take damage. The initializer
at 02:E15C reloads HP at +27 and leaves +36 untouched. 07:BA9B uses
an 8-bit DEC, so an initial zero lasts 256 decrements. Retirement at
03:C7E7 preserves the unused countdown byte for the next allocation.
Completion via 02:D928 leaves the byte at zero.

### X3 movie starts inside a group

The partial BSNES importer first checks the 16 type 2 slots at 1D18.
It matches event 0C to the entrance by its coordinates. The dispatcher
at 03:C7B3 uses +01 and then +02. State 00/00 has not attempted any
members. State 00/02 has +0E rows left, including the next attempt.
State 02 waits for the scroll to leave the group. State 04 retires it
on the next update. A consumed row with no matching actor stays absent.
Reconstructing the cursor from the number of live members would retry
failed allocations and destroyed members.

The importer then checks the 15 enemy slots at 0D18. Before the first
actor update, 03:C849 has written the type and row at +0A/+0B but not
the position or row pointer. For those pending actors, the importer
uses the admitted names in reverse row order and the tables at 06:E02B,
06:E033 and 06:E03B. The next update initializes the receiver.
For an initialized record it checks the actor type, placement coordinates
and row pointer at +34. State 02/00 restores the remaining HP from +27
and fractions from +04/+07. The flag alone cannot distinguish the
following destruction states.

| State +01/+02 | HP | Flag | Remaining work |
| --- | --- | --- | --- |
| 04/00 | 0 | clear | Lethal contact at 04:CF5C and 07:BA49 has occurred. Set the flag next update, then wait four updates for the map. |
| 04/01 | 0 | set | Stop the current immediately. Apply the map after the remaining 1 to 4 updates from +36. |
| 04/01 | positive | set | The restored actor already applied the map. Only its slot timer remains. |
| No matching actor | any | set | Restore the settled foreground and motor state without claiming a slot. |

The importer releases the checkpoint group's old claims before assigning
the incoming ones. This handles swapped addresses and retires groups absent
from the movie. An unrelated owner keeps its slot. In that case, the
importer logs a warning and uses the first address vacant in both the movie
and the engine. If there is none, the actor cannot be restored in the
bounded pool. Neither fallback establishes exact slot parity. Reload the
stage first if the incoming state needs an intact block that has already
been broken.

### X3 stage entry and death

On the US ROM, 00:9B2E clears both bytes at 1FE0 only when the stage
marker at 1FB6 is zero. The loader then sets the marker to one. For X
with lives remaining, 00:9D1C decrements 1FB4 and returns to D1=04,
D2=D3=00 without clearing the marker. The no-lives branch at 00:9D56
selects D1=0A and the game-over path clears the marker at 00:A182.
The new-game and stage-exit paths also clear it at 00:99C0 and 00:9DA2.

XSharp carries the latched masks of grouped terrain across the death
reload of an X3 stage. A pending actor before the first flag write
contributes no bit. The new placements restore the effects and foreground
without repeating the hit or inheriting actor slots. A new stage load,
even of the same map, starts clean. This does not emulate the campaign
game-over flow or establish the first visible update of each tile during
the reload.

X3CameraSlotTests checks the last slot, the leading update, all four
countdown values, positive-HP wraparound, pool exhaustion and early
retirement. LevelSmoke --current-field saves and reloads a pending
upper motor while the lower one is already broken. It also kills X with
lives remaining and checks both motors, their tiles and all twelve current
volumes after respawn and after a fresh load. It saves and resumes an
entrance between its two allocations, beyond the original camera marker.
X3CameraSlotTests also covers swapped addresses, damaged motors, conflicting
owners, absent groups and consumed rows. The import cases use synthetic
records checked against the ROM code and loaded maps. The six available
X3 movies all start in X3/05 and provide no live terrain trace.

With UseOriginalObjectSlots enabled on an X3 map, camera-spawned enemies
and these terrain receivers share 15 slots at 0D18 (stride 40 hex).
00:DF3B dispatches type 3 through 02:D832 to 02:D8A7, the same allocator
called by 03:C837. A failed request consumes the row because 03:C7D9
decrements the cursor before calling the allocator. The integer writes
at 07:B9FC leave subpixels untouched. Type 2 camera group controllers
share the separate 16 slots at 1D18 (stride 10 hex) with streamed camera
locks, dynamic property splitters, player crossings and one-shot checkpoints.
Other type 2 actions and directly scripted enemy spawns remain outside
this accounting. The optional limit is independent of the player's physics profile.

X3 type 2 event 00 enters at 03:DD76. The event point controls admission.
03:DD89 resolves the rectangle from the stage table at 03:DE43.
03:DDAD tests the integer player position against the rectangle (left and
top inclusive, right and bottom exclusive) before the retirement check.
03:DDF3 compares the entire rectangle with the scroll coordinates at
1E5D and 1E60. On either axis a far edge below scroll minus 64 or a near
edge at or above scroll plus 320 releases the slot via 02:D917.

The regular dispatcher at 00:DB5D and the restricted pass at 00:DB7E
visit these slots from 1D18 to 1E08 in ascending address order. A newly
allocated low slot can run before a surviving higher slot. When both
write the same camera edge the higher slot wins. This ordering applies
to the X3 map even if another player profile is active.

The 15 exported X3 maps contain 26 overlapping pairs of lock placements,
including duplicate rectangles. Ten pairs specify conflicting edges.
In X3/01 at (1600,576), the wide region sets the right edge to 2304
and the narrow one sets it to 1792. Only the wide region sets the left
edge to 1280. The controller regression supplies both slot orders and
checks the two resulting edges. It does not establish which slots are
occupied on a particular gameplay route.

The exporter stores CameraEntryOffset relative to the region origin so
moving the region in a project also moves its marker. Omitting the offset
keeps authored locks and legacy X2 projects resident. The X1 Intro has
a separate native placement lookup. The X2 and X3 package tests reconstruct
each marker and check the original coordinates and order, including duplicates.

LevelSmoke --terrain-blocks checks both entrances of X3/02, the eight
successive admissions, both scroll edges, retirement, and re-entry after
breaking one block. --current-field enters the X3/04 marker from the right
before testing the motor outputs. Other routes need movie validation.

## X3/04 current and motors (type 2, events 0E and 0C)

39:BB61 filters repeated activation markers and 39:BB9F selects the
vertical interval using bits 0 and 1 of 1FE0. The upper and lower halves
are [1088,1152) and [1152,1216). With both bits set the current stops.
39:BBC0 uses the player's integer X to search the nine five-byte records
at 06:E06B backwards. 04:DB6F applies signed horizontal displacement
only when at least one stored velocity component is nonzero and the player
passes 04:DC23. The independent cosmetic path starts at 39:BBF2.

The X3/04 regeneration hook merges equal adjacent speeds and emits six
trigger_push volumes per half. The player origin selects half-open bounds.
The call at 04:DB77 branches out on a zero result from 04:DC23. The
routine masks HP at 09FF with 7F and rejects zero HP, then compares the
state at 09DA with 10, 12, 4A, 4C and 2C (hex). At 04:DB7E the OR of
09F2 and 09F4 rejects a stationary player. The generator sets OnlyMoving
and excludes wall jump, wall slide and both grounded arm firing poses.
Air shots remain eligible. Action 2C identifies the Ride Armor pilot.
The current and Gravity Beetle's field share this exclusion. XSharp uses
the player's vehicle link, which also works while the pilot is hidden.

### X3 Ride Armor action and external forces

On the US revision (SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC),
the Hangerter at 05:C5DC checks Chimera availability at 1FD7 bit 0.
05:C5FB activates the vehicle slot at 0CC8 and writes 2C to 0CCA.
That is the suspended vehicle state. The player's action at 09DA comes
from a separate write during boarding.

1. 00:DA67 dispatches vehicle type zero through 00:DA71 to 03:93ED.
   The vehicle action table at 03:9516 routes state zero to 03:960E.
   03:964A checks contact with player 09D8. After the boarding checks,
   03:967A sets pose 09 and calls 03:A149 to request AC at 0A7B.
2. The player reads offset A3 at 04:8227, masks AC with 7F and calls
   04:B900 to set action 2C and clear the substate. Table 04:824B
   resolves 2C to 04:A009, which reads the pilot pose at 0A53.
3. With vehicle offset 0B bit 40 set, 03:94F4 calls 03:A39E to copy
   integer X, Y and facing to the pilot. Ejection requests 86 at 03:A1E3.
   Once airborne and detached, X can be affected again.

The two callers at 04:DB77 and 04:DBE5 both branch on the zero flag
from 04:DC23. The last comparison is against 2C. Regression tests cover
the boarding request and dispatch bytes, horizontal current and vertical
pull before and after ejection. The host tests use a vehicle probe.

### X3/01 suspended Chimera

The ordinary Hangerter (enemy 4C in the US ROM) on Blast Hornet's map
is at (3744,1876). The existing placement supplies the anchor on every
export. No second event or per-map patch is needed. The linked variant
does not allocate a vehicle.

* 05:C5FB allocates type zero at 0CC8, sets action 2C, clears the
  substate and copies X and Y+32. 03:941B initializes 32 HP.
  03:95E5 holds the vehicle suspended. 05:C69A writes 04 to 0CCB on
  destruction. Leaving the area with the hanger intact grants nothing.
* 03:95FB selects the full box, ORs 01 into 1FD7 and requests action
  18. This is the unlock point. The inventory can already contain other
  models. Motion begins on a later dispatch. 03:9D79 and 03:9E37
  initialize the fall and cap downward speed at 0580 before acceleration
  (0040 dry or 0020 submerged, in 1/256 pixel units).
* Full body and terrain use center (0,-1), radii (15,33) at 06:B503.
  06:B50D separates the open cockpit sensor (10,0), radii (16,6),
  mirrored with facing, from the lower terrain box (0,9), radii (15,23).
  Both terrain boxes end 32 pixels below the origin.
* 03:9D03 uses selector 0A on unpiloted landing. The opening sequence
  at 3F:D669 holds three poses for eight updates each. 03:960E selects
  the empty shape. 03:9624 checks support before accepting contact.
  03:9CD8 uses selector 09 at 3F:D658 for boarding (8,6,4,1 before
  the terminal pose). 03:A338 selects 0130 horizontal speed for Chimera.
  03:99BB and 03:A1E3 both write 0553 for the vertical launch impulse.
  03:A5EC uses the half-open camera window [-128,384) by [-96,320).

The muted LevelSmoke --chimera probe approaches the original placement,
retreats until the hanger and suspended vehicle are gone and verifies
that returning produces exactly one of each without granting the module.
It then applies lethal damage, checks ownership before displacement, waits for
landing and boards by contact. It drives left, jumps, ejects with Up +
Jump, then leaves and returns. Both object scheduling modes are covered.
The probe controls player and camera placement and uses synthetic damage.
It establishes a functional sequence, without full movie parity.

### X3/01 Chimera combat

On the same US revision, 03:9516 routes the three actions below.
Their entry paths allocate weapon 19 through 03:A5D4. For assembly 1E,
the pointer at 3F:805A leads to 3F:D589. Each record consists of a
duration, flags and pose. The last record uses flag 80.

| Action | Routine | Selector | Script | Durations | Active updates |
| --- | --- | --- | --- | --- | --- |
| 06 grounded | 03:97CE | 02 | 3F:D5EA | 3,3,6,3,3,6 | 1-11 |
| 0C airborne | 03:9ADA | 05 | 3F:D61A | 3,3,6,3,3,6 | 1-11 |
| 12 dash | 03:9C28 | 08 | 3F:D644 | 3,3,3,3,3,6 | 1-8 |

The input update selects an action. On its first dispatch 04:B967 loads
the script and 04:B94A already decrements the first duration. In the
ordinary unpaused path the weapon pass (00:DB9F) follows the vehicle.
01:C0AF tests bit 40 of 0CD7 and samples bits 4-5 after that decrement.
Thus the first box lasts two samples, the second three and the third
six or three. The two retract poses cannot hit. 04:CC5C uses inclusive
integer overlap. The left-facing data at 06:BB0A, in pixels, is

| Flags | Offset | Half extents |
| --- | --- | --- |
| 40 | -7, +7 | 21, 15 |
| 50 | -32, +2 | 21, 15 |
| 60 | -40, +4 | 21, 19 |

01:C0B6 changes weapon 19 to 1A only for bit 08. None of these scripts
sets it. The default row at 06:E537 gives 16 for 19 and 32 for 1A.
Receiver 02 gives 5 for 19. XSharp reports the original index to
receivers and uses the default row as fallback. 04:CF4D blocks further
hits with that slot after a surviving hit until 01:C0AF rearms it.
The native hit sound uses command 34. 03:9B05 allows steering the air
punch without turning and cancels upward speed on jump release.

03:A3B2 starts a 12-update horizontal edge timer. The second edge is
checked before expiration and 03:A401 restricts ordinary dash entry
to idle, walking and landing. 03:A419 also accepts the dash button.
03:A60D checks the held direction for a command dash or the button and
opposite direction for a button dash. 03:A78E reads speed 0400 and
timer 40 from 06:B53F and 06:B543. 03:9C40 decrements that timer even
when releasing the button has stopped forward motion during the strike.

04:CB59 checks for a vehicle and its contact guard. 04:CE8F rejects
high-bit damage, sets a 79 hex guard (121 updates), subtracts contact
damage and caps the opposing impulse at seven pixels. 03:A56C stores
the impulse and sets friction 0040. At zero HP, 03:9487 starts an
accelerating warning. 03:A4B7 decrements intervals 30 through 1 for
465 updates before 03:A4DB ejects the pilot. 03:A513 counts down 30
more updates and ends with the shared explosion at 04:D6E0. During
that countdown 04:D6FB gates small bursts every eight ticks and sound
every sixteen using 09CC. The implementation uses the engine clock.

The muted probe also checks a 32 HP target at the extended fist edge,
one pixel beyond it and during retraction. It exercises the air and
dash attacks, dash edge spacing, contact recoil, immunity, ejection,
and removal with an injected contact source and controlled final HP.
These tests do not measure total original-scene parity.

ChimeraRideArmor uses the X3 OBJ data and common vehicle/lift APIs.
See [assembly and animation checks](../parity/x3-presentation-checks.md).
Pilot poses, the dedicated weapon pool and native
slot ordering, simultaneous hits, recoil during other actions, debris,
ejection momentum and water transitions during deployment still need
review. The suspended vehicle follows hanger lifetime. The camera
window is applied independently after release.

#### X3 landing shake

03:9A6E requests a vertical shake on the first occupied landing dispatch.
03:9DD1 makes the same request on the unoccupied transition to opening.
Both load X=2, Y=1 and A=10 (decimal) before calling 04:D5A2. The call
sets bit 1 of 1E88, duration 1E8A, amplitude 1E93, period 1E8F and
countdown 1E91. It clears phase 1E95. With direct page 1E58, 00:E348
decrements the duration first, toggles bit 7 of the phase on expiration
of the period and adds the amplitude to Y only on the clear phase.
This yields a two-pixel offset on updates 2, 4, 6 and 8. Update 10
clears the request. XSharp uses the existing presentation clock without
moving the collision camera. The X3/01 test samples the offset on both
the released Chimera and a piloted Hawk. Concurrent shake sources and
the rendered background during landing have not been compared.

### X3 Ride Armor station placement audit

00:FA8D dispatches actor 2F to 00:FBF2 and then 03:D6B3. The native
event coordinates are activation anchors. At 03:D6EE, the initializer
uses four times (stage minus one) to read the station center from
06:B0BC and selects box 06:C463. The following decimal coordinates come
from the exported native events and the US ROM respectively.

| Map | Event index | Activation anchor | Station center |
| --- | --- | --- | --- |
| 01 | 15 | 1424,592 | 1712,432 |
| 02 | 0 | 304,928 | 1360,656 |
| 03 | 84 | 4656,1200 | 4784,1168 |
| 04 | 62 | 2896,624 | 2992,624 |
| 05 | 116 | 3032,864 | 2896,896 |
| 06 | 3 | 464,592 | 352,896 |
| 08 | 61 | 3120,624 | 3136,624 |
| 10 | 83 | 4024,400 | 4016,400 |
| 11 | 19 | 1680,1392 | 1712,1392 |
| 14 | 21 | 1680,1392 | 1712,1392 |

03:D75C requires 1FD7 bit 0 and rejects 1FE1 bit 2, which is set
on vehicle failure. 03:D8B1 tests Up and Down against the available
masks at 06:C46D (01,02,04,08) without wrapping. 03:DA02 clears the
previous slot. 03:DA30 initializes the selected model at station X,
Y minus 39 after the countdown. The word written at 03:DA5A is 2A00.
That selects action 2A at 03:9516, calling 03:95A6 and 03:A149 to put
the pilot directly in the cockpit. Waiting for a separate boarding
contact would leave X standing underneath the vehicle.

The exporter now emits func_ride_armor_station at the original event
column, with StationCenter and signed SelectorOffsetX from 06:B0F4.
The sprite moves after the engine restores its placement. The deck
uses the 98 by 24 box at relative (-49,-8). XSharp uses the actor's
hitbox for solid sprite contacts, including the offset between X's
terrain and sprite boxes. The station stays available after its
activation column scrolls away. On foot, a live vehicle blocks entry.
A pilot can drive onto the deck to change the current model. The
selector initializes once at 03:D6DB with Chimera or the mounted
model. It retains its row across cancellation and re-entry, handles
shot before jump, then up before down. Jump cancels. After either exit,
03:D955 waits for both
a cleared platform and horizontal separation before rearming.

03:D821 and 03:D91E use 52-count transitions. Confirmation starts
the beam (cue 4D). 03:D9B5 steps two lines at a time, then 03:D9EB
tests 29 through zero. The loader waits 120 ticks, then the deployment
counts 60 and a signed 30 through zero. The engine holds the pilot
during this sequence and preserves vehicle identity on a model change.
03:A338 sets Frog walk speed to 0040 versus 0130 for the other three.
Vehicle failure disables the station and X3 movie import reads 1FE1
bit 2 independently of the permanent 1FD7 module mask.

The deck, selector and vehicle use X3 assemblies. The selector and
deployment beam draw after the world and before the HUD. See
[the X3 presentation checks](../parity/x3-presentation-checks.md) for
the window data and pixel tests. Camera transitions, the exact dispatch
boundary of the beam and vehicle slot, intermediate savestate restoration
and full PPU comparison remain open. The following sections cover movement and attacks
for each model. Current checks cover placement and interaction separately
from complete movie parity.

### Station entry motion and shake gate

On the supplied X3 US revision, 03:D78A dispatches 04:D24B with the
station X coordinate. The on-foot path uses 0A88 and 04:A1BA. With
ground contact, 04:A1C9 initializes the action, 04:A1E9 selects walking
and loads signed 0178, and 04:A211 integrates through 04:B862 and
02:D7F3. When the absolute difference of the integer X coordinates is
below two, the walk ends facing right. Fractional X survives the stop.

For a mounted approach, 04:D289 selects action 26 and writes the target
to 0D04. The grounded non-Frog route sets facing at 03:9F87, then
03:A080 checks the distance before integrating the 0130 step from
03:A338. The mounted entry waits 20 updates after centering. The
station uses the ordinary Frog ground speed for that model. The
distinct Frog jump sequence through 03:A0AD is still unverified.

03:D7CE compares the integer distance, then current X at 09DD with
09FA (saved by 00:D957). Never open on the movement update. The
station also waits for the active shake mask 1E88 to clear. The two
pulse initializers at 04:D577 and 04:D599 set bits 0 and 1 separately.
Zero visible offset between pulses is not the end of a shake.

The packaged X3/01 station regression starts 12 pixels left of the
center, injects a 32-tick shake, checks the walking pose, first step,
stop and delay, and re-enters from 10 pixels right. It also walks a
mounted Hawk in from the right. X3/04 exercises a Frog deployment.
The camera is positioned by the test harness. Native camera bound
save and restore at 03:D809 and 03:DAA8, art, selector transitions
and whole-movie equivalence remain separate checks.

### X3 Ride Armor movement and flooding

All addresses below use the US ROM. The four model assembly IDs at
06:B517 (1E, 22, 3B, 3C) share the script table at 3F:D589. Selector
03 at 3F:D5FE has two four-tick startup poses followed by flag 81.
03:99BB writes vertical impulse 0553. During startup 03:99EC advances
the animation and calls 02:D7F3, which integrates X only. The first
vertical displacement follows the pose marker with acceleration already
applied, 0513 upward on dry ground. This corrects an older functional
check which accepted a rise by the fourth tick.

* Chimera and Kangaroo keep rising on button release. Hawk tests the
  held jump bit at 03:9A44 and starts falling on release. 03:9D96
  starts a 40-tick counter. While falling, 03:9E14 spends one tick
  per held update and writes 0100 upward before acceleration. This
  gives 00C0 upward in air. Unheld updates conserve the remaining fuel.
* For Frog, 03:A277 selects 1E instead of 04. 03:9767 counts five
  steps at 0040 each and then requests action 20. 03:98DA starts
  the hop with 0178 horizontal and 0340 upward. Action 22 at 03:9913
  uses 0130 and 0553 for an ordinary jump or a dry dash. 03:997C
  gates midair steering on the submerged bit.
* 03:9B5A routes Frog dash to 03:9815. In water it enters action 24,
  with five follow-up strokes and a 16-update descent window. Each
  qualifying dash edge jumps back to 03:9840 and reloads the window,
  without spending another tick of gravity on that dispatch. Rising
  frames do not spend the window. The ascent ends naturally before
  the check for loss of water or remaining strokes.
* 03:A7BF samples Y minus 16 via 02:DF16. The water heights are shared
  with Frost Shield. 03:A7D9 exempts Frog and already overheating
  vehicles. Otherwise flag 04 disables normal steering. Initial entry
  sets the counter to FF and immediately subtracts 8 HP. Subsequent
  wet ticks decrement it and apply a further 8 HP when the low six bits
  become zero. Starting at 32 HP, hits occur on wet updates 0, 63, 127
  and 191, with the last one starting the failure warning and setting
  1FE1 bit 2. Dry updates do not clear the latch or spend the timer.

The X3/01 station probe checks Hawk release and thrust. The X3/04 probe
checks a dry hop, underwater dash, a second stroke, changing back to
Chimera and the water threshold at Y=975/976. Its water damage check
isolates the timer by preventing enemy contact damage. Both probes
use controlled placements and input. The station probe and the
separate suspended Chimera probe are registered in both scheduling
modes. Tests also follow the ROM dispatch, jump script and counters.
Remaining gaps include the native water enable flag at 1F53 across
stage transitions, per-action interruptions on flooding, exact dash
jump horizontal substeps, flight effects, projectiles, charged attacks,
original artwork and full scene replay.

### X3 Kangaroo charge and drill

03:94D9 dispatches 03:A74D after the dash command checks. Held shot on
model 01 loads 60 into offset 48 and sets state 49 to 02. The next 60
held updates decrement that counter. State 04 persists until release.
03:96A2 and 03:9706 check it in idle and walk. Action 1A is selected
on held tick 61 in idle. The first active dispatch follows on tick 62.
An ordinary press still performs a normal punch. A charge released
before completion is discarded.

* 03:9E48 dispatches six substates. 03:9E59 allocates attack 19 and
  starts selector 0B. 03:9E6F plays cue 35 on every sixteenth global
  update. 03:A389 permits turning in place. 03:A401 allows a dash
  command while holding the drill. 03:9F10 uses selector 0C, speed
  0400 and a 64-tick counter. It integrates before testing continuation,
  including the final step when the player lets go of dash.
* Both spinning selectors use flags 70/F0. 01:C0AF takes the fourth
  box at 06:BB16 (center -11,+8, radii 27,16). The attack remains 19
  for 16 common damage. 03:9EBF and 03:9F50 start selector 0D when
  charge clears. 03:A78E loads speed 0600, cue 30 and a 48-update
  timer. The release substate 03:9EDD does not integrate that speed.
* 0D advances once on entry. The fourth fist box remains active on
  release ticks 0..2 and box zero on 3..6. Tick 7 drops flag 40.
  On tick 8 the vehicle sees flag 20 and allocates attack 22 once.
  Its common damage is 30. Recovery uses selector 0E after 48 ticks.
  The terminal flag is checked 17 updates later.
* 01:C763 dispatches the head and companion. 01:C7D3 adds one unit
  per update up to seven. One setup update and 28 dwell updates follow.
  01:C803 decrements to zero before retirement on the next update.
  01:C85A places the head at 44 + 8 times the extension in the facing
  direction, Y+5, relative to the integer chassis position. A hit returns
  through 01:C7B3 to the saved substate. The companion starts at image
  09 and 01:C894 places it at distance 108, Y+6.

The X3/01 station test exercises the charge, turning, dash, release,
damage and recovery with a deployed Kangaroo. The head and shaft use
separate group 3D assemblies at different pivots.

With original slots enabled, 03:9E59 and 03:9EDD use 03:A5D4 to request
attack 19 and then 22 from the nine player weapon records at 10D8.
A failed allocation still allows the pose to play. 01:C792 independently
requests the shaft via 02:D8C4. A single free record therefore gives a
working head without a shaft. 01:C7A7 disables shaft contact. Counting
the first extension as update 1, the shaft retires on 43 and the head
on 44. The two pieces keep their own fractional coordinates.

01:C0AF writes 06:BB0A + 4 * punch stage into the fist's +20 field.
02:D933 leaves that field intact and 01:C772 does not replace it.
Normally the head inherits BB0A after the release gap. 04:CC5C rejects
a zero pointer. XSharp also recognizes the other three fist boxes and
the Hawk and Frog pointers BBEA and BBF2. The basic, stored and combined
X3 buster shots publish their last box in this same field. The head uses
the reviewed bank 06 records at B7FB, B7FF..B813, B867/B86B, BB1A/BB1E
and BB98/BB9C, mirrored for its own facing. Unmapped or misaligned
pointers produce no contact. Without native slots the
head uses the ordinary BB0A box. X3RideArmorSlotTests exercise capacity,
reuse and retirement. Live comparisons of unusual slot histories, sound
and knockback remain open.

The same sharing applies to Frost Shield and Tornado Fang. The slot
allocator at 02:D933 preserves +04/+07, +20 and +3A. These are the
coordinate fractions, collision pointer and a byte whose purpose depends
on the actor. Frog reads the last byte as its initial torpedo angle.

* Frost Shield (01:A6D6, A78B, A864, A8F5) uses B9EA before launch
  and during the falling spike, B9F4/B9FE in flight and BA08/BA12
  on the floor. The launch leaves +3A intact until flight begins.
  In Frost Shield.bk2, slot 10D8 still contains 32 at frame 168.
  The pointer changes from B9F4 to B9EA at 291 with +3A still 4.
* Charged Frost Shield (01:BB11) sets a 360-tick timer, low byte 104.
  The prior BA08 remains at 2760–2769. BACA replaces it at 2770.
  The water and child boxes are BACE and BAD8. The child starts at
  180 ticks. A retained pointer during formation does not enable damage.
* Normal Tornado Fang uses BA32 and initializes +3A to 60. The held
  drill writes BAEE through BB02 in steps of four for poses 12–17.
  Its graphics counter occupies +3A. Detachment keeps the final
  attachment box even as the release animation changes.

### X3 Ride Armor weapon dispatch and steering

Hawk and Frog use 03:A2F7 to test the live projectile count against six
once per volley. 03:A301 indexes 06:B545 by model minus two and attempts
slots 1 then 0. Five live shots can therefore become seven. XSharp counts
live and pending children belonging to the launcher, excluding retired
ones. Each child keeps the launch model even if the station changes it.

03:A301 calls 02:D8C4 separately for each shot. The allocator scans the
first word of nine 40-byte player weapon records from 10D8 up to 1318
(exclusive). A partial pair keeps the nearer shot. Even a full pool
allows the shooting animation. In original-slot mode these weapons now
share the X3 pool with other player weapons. Initialization replaces the
integer coordinates and keeps subpixels +04 and +07. Retirement at
02:D933 clears words +00, +02, +0E and +2C. Neither launch routine clears
+3A. A wet Frog lock writes its sector there. Reusing the slot preserves
that sector through failed locks and through an intervening Hawk bolt.
Without the original pool each launch starts with a zero target sector.

00:F7A8 entries 23 and 24 lead through 00:F899 and 00:F89E to 01:C8AF and
01:C97A. The common receiver at 06:E537 takes 1 and 7 damage respectively.
04:CF40 sends the shot to action 08 on survival or 06 on defeat. Both
dispatch to the same retirement handler for each of these two types.

* Ground action 1C at 03:97F4 uses selector 10. Its terminal flag follows
  2+2+1+10+2 ticks. 03:A2B6 starts the airborne selector 11 with bit 40
  in the vehicle flags. The dash path at 03:A2D7 uses selector 12 without
  setting that bit. The swim path at 03:986D checks admission and calls
  03:A301 directly, preserving the stroke.
* Hawk uses offsets -6 and -48, Y+2, speed -0600 and cue 51. The
  projectile moves horizontally at 01:C952.
* Frog uses offsets -2 and -28, Y-2, speed -0400 and cue 50. 01:8CA4
  mirrors both weapons on right-facing parents. Both use radii 9,5.
  02:D636 sets the visibility byte using a 32-pixel camera margin.
  An unset byte ends the next motion dispatch and decrements 0D15.
* 01:C989 writes 012C to the seek timer. 01:C9FF reads and decrements
  only its low byte, so the window closes at tick 44. The 16-tick delay
  is shared across water transitions. The first wet turn occurs on tick
  20 and the first dry turn on tick 24. With continuous submersion only
  tick 32 requests a target. Failure skips the turn on that tick. After
  timeout, wet turns continue every four ticks toward the stored sector.
  The dry path at 01:CA76 turns every eight ticks toward sector 8.
* 01:CAE0 enumerates visible active enemy slots from 0D18 through 1098
  in steps of 40, filtering zero entries in column 24. 01:CB43 selects
  candidate zero and seeds both distances with 7FFF. At 01:CB78 either
  smaller axis skips replacement, so the first eligible slot wins for
  ordinary stage distances. 04:D323 supplies the 32-way aim using the
  octants at 06:B42C (identical to X1 06:BB5A), then 01:CAB8 halves it.
  01:CA43 branches on the sign of the byte comparison against +3A and
  masks the heading to four bits. The result uses every second pair
  from 06:E18E, with inverted Y.

Hawk 01:C90D requests effect 10/0D eight pixels behind each bolt.
The vapor rises one pixel per update independently of its projectile.
Frog 01:C989 omits this allocation. A full 1818 pool suppresses the
effect without suppressing the shot.

04:CF40 selects actions 06 and 08 for lethal and nonlethal hits.
04:D781 saves the contact separately on each axis. Inclusive overlap
greater than the shot radius selects the shot origin. Otherwise the
point is half the overlap inward from the near edge of the receiver.
The next weapon update calls 04:D757 with this saved point. A blocked
shot instead takes action 04 through 04:CFEC, then 04:D6E0 emits a small
explosion at the shot itself with cue 23 even if allocation fails.
Leaving the view takes the silent retirement path.

The station scenarios exercise the ground pair in X3/01 and a
swimming pair in X3/04. The managed tests cover both facings, wet and
dry timing, failed locks, admission, contact axes and effect capacity.
Tests also cover zero, one and two free records, retained fractions,
retained aim, signed turning and the integer visibility boundaries.
#### Weapon scheduling and receiver submission

With 1F35 clear, 00:D9A1 calls 00:DB9F (weapons) before 00:D9D5
calls 00:DCC0 (enemies). With the flag set, 00:D9E7 dispatches the
pool after enemies. The Hawk and Frog keep the pilot who fired as the
weapon owner and retain the launcher separately for the volley count.
This keeps an in-flight shot eligible for 04:CB74 after a dismount.
The original tests slot occupancy +00, submission +0E and action +01
equal to 02 at 01:CAF5 before looking up the damage response. The
normal weapon pass therefore sees the *preceding* enemy submission,
even if the camera has scrolled since then.

The controllers below remember the integer visibility result from
02:D636 in simulation state. Streamed initialization alone does not
submit an actor. Retirement and the Tornado Fang stun dispatch do not
qualify as ordinary action 02. No graphics device is needed for a lock.

| Enemy | Submission | Weapon check | Receiver | Hawk / Frog damage |
| --- | --- | --- | --- | --- |
| Crablaster | 07:B718 | 07:B72D | 02 | 9 / 6 |
| Head Gunner | 07:C4FE | 07:C51F | 04 | 9 / 6 |
| Trapper | 05:BE36 | 05:BE52 | 0C | 16 / 16 |

Head Gunner also uses 02:D58A for retirement. Between 33 and 64 pixels
left of or above the camera it remains active outside the submission
window. Trapper's successful detection branches to 05:BE74, skipping
the weapon check and animation advance on that dispatch. Row 0C at
06:E9D1 also accepts columns 19, 1A and 22 for 16 damage. Its normal
five HP mask that amount. The regression uses a higher-health receiver
to measure the full debit.

Other controllers still approximate eligibility using current visibility
and camera position. Unmapped actors retain shot eligibility and entity
index ordering. The headless cases check contacts, a camera move between
passes and the receiver tables in the supplied X3 USA image.
No whole-movie parity claim follows from the code or map checks.

### X3 Ride Armor modules and session ownership

US X3 item type 00, event 17 selects 00:F51D via 00:F49B + 2*17
(hexadecimal), then calls 01:F0F5. 01:F101 tests the placement mask
against 1FD7. A matching model suppresses the item, regardless of
whether the other models have been collected. These are the three
field placements in the source events.

| Map | Item | Mask | Origin | Animation selector |
| --- | --- | --- | --- | --- |
| X3/03 Gravity Beetle | Frog | 08 | 2624, 2516 | 7 |
| X3/04 Toxic Seahorse | Kangaroo | 02 | 2864, 852 | 5 |
| X3/06 Crush Crawfish | Hawk | 04 | 976, 1188 | 6 |

The exporter writes item_ride_armor_module with a named Model,
SpawnOnNear and Respawnable. The original event stays in events/native.json.
Collecting a module before Chimera is allowed. The separate check at
03:D75C requires Chimera to use the station. The low four bits of 1FD7
replace session vehicle ownership on X3 BK2 import. The high four are
the chips already interpreted by the player equipment importer.

* 01:F12F selects the ordinary box at 06:D8A2 (centered, half extents 8).
  01:F2A6 switches to 06:D4DF (16 by 6 half extents) during retrieval.
  01:D69E checks player HP and the player slot. 01:F17D initializes
  acceleration 37/256. The first downward step resets stored speed.
  01:F1C4 integrates before clamping the stored fall speed at 5 pixels.
* 3F:9784 indexes the animation scripts in assembly 3E. The three scripts
  start at 3F:97C2, 97D6 and 97EA. Each uses relative images 1,0,2,3,2,0
  for two updates each. Initialization and the first downward step
  leave the script at its first image. 01:F1FE and 01:F22C then call
  04:B94A. The field items reuse the station's original group 3E,
  graphics 3B and palette 1C. The module indices start at 4, 8 and 12.
* 01:F23D sets the ownership bit and the processing gates, requests cue
  19 and writes 10 hex to the timer. 01:F273 decrements for 16 updates.
  01:F27C releases the gates on the next dispatch. The engine uses its
  gameplay freeze and the shared collection cue. Per-pool scheduling,
  retirement timing, attached-item physics and palette effects still
  need original frame comparisons.

The muted LevelSmoke --ride-armor-module checks on the three maps
approach the placement by camera bands, wait for landing, collect through
ordinary contact, verify the hold and re-enter the area. The probe
controls camera and player position. It is not a complete movie comparison.
The full set of model and chip combinations is tested for checkpoint
and in-stage imports.

### X3/04 sampling and displacement order

On a regular update 00:D98B calls the player at 04:8000. The foreground
and background camera routines run at 00:DA0D..DA15. Only then does
00:DA2D call the type-2 dispatcher at 00:DB5D. The entry at 00:F6EB
for event 0E reaches 39:BB61 through 00:F752. At 39:BBC4 the current
tests the resulting integer Y and selects one strength from integer X.
04:DB86 adds the signed 8.8 delta to 09DC..09DE with sign extension
and carry. Stored velocity is only read. There is no second sweep here.

The X3/04 export sets DisplaceAfterCamera on all twelve trigger_push
volumes. Each tests the origin after motion and camera tracking. The
late PostThink pass commits the position deltas after all strips have
sampled the player, avoiding a second push when crossing a strip boundary.
Ordinary authored currents retain external velocity by default.
test_native_event_handlers.py pins the call order, table and position
write. PushTriggerTests covers reversed strip order, fractional shifts,
velocity preservation, contact filters, outputs and save-state restoration.
Frame comparisons at solid walls remain open.

### Giant Dam spray and the small effect pool

The regular type-2 current handler at 39:BB7E tests player X in
[3008,4352) and bits 0/1 of 1FE0. A blocked player push does not
prevent 39:BBF2 from running. The emitter samples foreground camera
left + 128, regardless of player Y, and looks up the last applicable
06:E06B row. The table below uses decimal coordinates and speeds.

| Camera center X | Drift per update | Mask on first random draw |
| --- | ---: | ---: |
| [3200,3328) | -0.25 | 127 |
| [3328,3584) | -0.5 | 63 |
| [3584,3712) | -1 | 31 |
| [3712,3840) | -2 | 31 |
| [3840,3968) | -4 | 15 |
| [3968,4026) | -8 | 7 |

A zero velocity skips the draw. At 39:BC0B, 04:BE35 must return zero
after masking. Only then does 02:D859 search the 40 small-effect slots
at 1818, stride 32. Allocation failure consumes the first draw only.
39:BC41 clamps X to min(camera left + 272, 4026). 39:BC6A uses the
next draw masked by active height minus one. Both motors give Y in
[1088,1216), the upper motor alone [1088,1152), and the lower alone
[1152,1216). Integer writes preserve both slot fractions.

The effect pass at 00:DB07 precedes the type-2 pass. The first effect
dispatch is therefore on the following regular update. Effect 10 goes
through 00:F5FF to 02:F263. Selector 10 at 06:D91E selects animation
group 1A, script 2. The initialization pass sets the pose without
movement. Script 3F:AB50 has five ticks per image. Images 10,11,12,11
(decimal) lead into a repeating 7,8,9,8 cycle. The negative loop offset
is relative to the end of the last triplet.

Movement state 08 at 02:F2FE checks the old position against the
64-pixel margin via 02:D58A and retires on an expired FF countdown.
It then decrements the timer, advances animation, integrates the
original horizontal speed with zero acceleration and checks visibility
after movement using the 32-pixel margin at 02:D636. This permits at
most 255 moves. No additional velocity lookup occurs on strip changes.

The regeneration hook links a single env_current_particles to both
sets of trigger_push volumes. XSharp uses the actual viewport center and
right edge + 16 on non-native viewports. The table at $06:D91E selects
GFX $18, group $1A, script 2. All six poses share the existing X3 bubble
frames. Full scene and uninterrupted movie equivalence remain unverified.
The emitter uses the player interval and enabled rows, without
emulating contention for the original type-2 activation marker slot.
CurrentParticleTests covers pool pressure, RNG consumption, fractional
reuse, the full pose cycle and expiry. LevelSmoke exercises the two motor
states, both motors off, and save continuation of an existing particle.

For an initialized X3 movie start, the importer scans the 40 small effect
records from $1818 through $1D17 on maps containing a current emitter.
The allocation signature at 39:BC14 includes effect $10, motion $08,
selector $10 and a counter of $FF. After the first dispatch the selector
is zero and group $1A points into 3F:AB50. The next update number is
one plus the number of moves already made ($FF minus the counter).
A zero counter therefore still permits the last displayed pose at sample
zero. The next update retires the effect. The recorded visibility bit,
fractional coordinates and horizontal speed survive import without a
random draw. Repeat imports retire previously imported spray and keep
unrelated slot owners. X3MovieCurrentTests exercises constructed WRAM
records from these routines. No Giant Dam start was available in the
six X3 movies reviewed.

03:C7B3 group 3 allocates two 1A receivers using rows 12 and 11 at
06:BE51 + 16 * index. They share 07:B9C5 and set separate flags at
07:BA80. The map uses two func_breakable receivers with OnBreak wired
to Disable on the corresponding volume group. The 15 HP and 16 damage
for punch actors 19/1A come from 06:E30B and row 0C at 06:E9D1.
The foreground writes follow 05:EB58 relative to the center minus (32,32).
07:BA87 initializes the four-update counter at 36. The decrement at
07:BA9B eventually calls 07:BAC5 and the patch routine at 02:C411.
OnBreak disables that half immediately and schedules Apply on a separate
env_map_patch after 4/60 seconds. This preserves the edit after removal
of the receiver. MapReplacements uses the same ordered relative X,Y,map
triples and ReplacementTilemap lookup as func_breakable.

LevelSmoke --current-field on X3/04 exercises loaded motion with both
X2 and X3 players and a forced lower motor break. It checks all ten cells
before and after the delay. A probe starting at Y=1087 moves into the
current and receives a push on that same update. After the lower motor
breaks, a probe crossing from Y=1151 into the disabled half receives no
push. Both player schedules check activation counts, stored X velocity
and absence of residual external velocity.
A separate test drives the available X1 Ride Armor's normal and dash fist
against a configured receiver. LevelSmoke --ride-armor-station on X3/04
activates the camera group, boards Frog and fires a pair of rockets
at the intact lower motor. It checks that the lower current switches
off while the upper motor remains intact. X3/02 --terrain-blocks checks
the damage and reflection policies on a drill rock.

Both motor rows have byte 00 at offset 0B. They request explosions
at (-16,-16), (16,-4), (-20,8) and (24,16) in that order. At 07:BAF7
the accumulator is zero, so BIT followed by BEQ skips all four calls
to 02:D96D. These motors do not launch separate fragments. The behavior
of that conditional branch on other terrain rows, rendered explosion
pixels and frame-by-frame parity of all vehicle attacks remain unverified.

## Recurring airborne Sine Faller (X1 type 2, event 05)

X1 81:FC47 initializes the event countdown to one. The check at 81:FCA4
requires absolute integer differences below 128 on both axes. Time outside
the square does not decrement the counter. When it reaches zero, 82:8321
attempts to allocate an enemy slot. Both success and exhaustion reload
01A4 (420 eligible updates). The event then checks camera lifetime via
82:806E. X2 and X3 dispatch the same event number elsewhere.

The event creates object 10 at camera left + 144 and camera top. It
retains the marker position separately in offsets 37 and 39. At 81:D4F8
the airborne controller tests that anchor against the player's position
for escape at absolute distances of 256 horizontally or 192 vertically.
The shared instance limit remains in the actor's initialization.

The exporter emits logic_sine_faller_spawner for 2 placements in X1/07,
3 in X1/09, 4 in X1/10 and 3 in X1/11. The LevelSmoke option
`--sine-faller-emitter` on X1/11 checkpoint 0 exercises camera activation
and falling in the loaded map. Native slot ordering and exact first-frame
alignment have not been compared against a movie.

## Respawn markers (type 2, event 0B)

The 78-byte handlers at X1 81:FF12, X2 01:FC64 and X3 3D:FF1D share
the same control flow. The checkpoint byte is 1F81, 1FB4 and 1FB5
respectively. Bits 0 through 5 select the point. Initialization rejects
points at or below the current one. Bit 6 selects Y instead of X. CMP
compares the event coordinate against the integer player coordinate.
ROR transfers carry into bit 7, then XOR selects the accepted side.

| High bits | Position that advances the respawn marker |
| --- | --- |
| 00 | Player X > marker X |
| 40 | Player Y > marker Y |
| 80 | Player X <= marker X |
| C0 | Player Y <= marker Y |

The side test precedes the camera retention check. It writes only the
respawn index. It does not request new camera limits or reload graphics.
XSharp also checks progression at delivery to prevent a stale waiting
marker from rolling back a later checkpoint. This is an engine safeguard.

The loader pairs the exported origin and point with the native event
record already carried in both project formats. It sets a semantic
`CheckpointActivation` and streams the marker through the camera bands.
Unmatched authored checkpoints retain their touch behavior. All 80 records
(20 X1, 32 X2, 28 X3) match the existing packages, including X1 stage 04
at (4192, 544) with parameter C1. No existing marker uses point bits 4 or 5.
The ROM and placement regression is in `test_native_event_handlers.py`.
`StreamedCheckpointTests` exercises all four sides, integer equality,
progression, camera retention and reentry. Movie timing remains open.

## X1 fortress gates (type 2, event 02)

The seven placements in decimal stages 9, 10 and 11 use 87:F797. The
exporter reads three foreground map words per row at 86:E41A, the maximum
camera origin at 86:E444 (add 256 for the right edge) and the signed
checkpoint byte at 86:E452. It exports these properties on
`logic_clear_gate`. Older packages are upgraded in memory only when their
native event, origin and old index match. Authored touch markers still work.

* 87:F7A4 checks the current checkpoint. An already-cleared gate sets the
  left camera bound to the next 16-pixel column and exits. Stage 9 uses FF,
  which bypasses this shortcut and leaves the respawn point unchanged.
* Otherwise the gate waits for all 15 enemy slots at 0E68..1227 to clear.
  Once clear the countdown runs independently of subsequent arrivals.
* 87:F7F1, 87:F829 and 87:F861 replace foreground maps at Y, Y+16 and
  Y+32 after 60, 70 and 80 updates. The final step releases the right
  camera bound and records the nonnegative respawn point.

The Python regression pins the routine and compares all exported rows
against the ROM. FortressCheckpointTests checks timing, occupied slots,
reentry, respawn and legacy loading. The engine also considers active
enemy actors without reserved slots. This approximation and the ordering
relative to boss retirement need movie validation. The 84:A4AB helper before
each write uses the shared small explosion and sound 23. Tests verify
three effect requests and their coordinates, not mixed audio timing.

## Background crossings (type 2, event 04)

X3 has 39 placements in 14 stages. Stage 13 has none. The 14 standalone
packages contain 37 crossings and 26 checkpoint triggers. The alternate
event stream in X3/11 supplies the other two crossings and two checkpoints.
Its compact event array retains the historical stage 14 digest. Both routes
are inspected after hooks. Regeneration checks the background driver,
checkpoint modes, axis, signed offsets and mode decisions independently
for each crossing and both directions.

The entry at
03:C473 dispatches initialization and monitoring. Both sample player
minus event position using the byte at 86:DFBE + parameter (05 selects X,
08 selects Y). A negative result selects the backward side. Equality is
forward. Entry only establishes the side. A later change calls through
03:F50C (backward) or 03:F566 (forward) before the distance check.
These indexed JSR tables use the program bank. The axis table uses the
data bank. There are 45 rows, some unused. Unplaced row 15 has a mode-only
branch, outside the offset-writing pattern used by the 39 placements.

The selected function writes signed offsets at 1EA2/1EA4. A further store
to 1E99 changes the follow mode. Without that store the previous mode
survives. At startup 00:E552 reads the mode from byte 31 of the checkpoint
record, independent of the earlier scroll flag. It seeds 1E9D/1EA0 with
the checkpoint background coordinates and 1EA2/1EA4 with its offsets.
The 00:E0C6 dispatcher uses direct page 1E98.

| Value | Editor mode | Camera scale X | Camera scale Y |
| --- | --- | --- | --- |
| 02 | Half | 1/2 | 1/2 |
| 04 | Full | 1 | 1 |
| 0C | Hold | keep previous | keep previous |
| 0E | HalfX | 1/2 | 1 |
| 10 | HalfY | 1 | 1/2 |

00:E28E and 00:E298 halve integer coordinates before adding offsets.
00:E118 approaches each target independently by up to 16 pixels. At a
distance of 264 or greater, use the target corrected by one 256-pixel
page toward the previous coordinate. The existing parallax plane now
shares this calculation. Its scripted takeover has priority over ordinary
following during the X3 intro transition.

The importer emits one `env_background_follow` per affected map and a
`trigger_background_scroll` at each line. Each direction has an offset
and optional mode. The persistent driver keeps the result after the
trigger retires. No source index is required at runtime. These are the
primary actions of the crossing. The splitter output remains available
for additional authored actions.

Regression references include `test_native_event_handlers.py`,
`BackgroundFollowTests` and the muted LevelSmoke option
`--background-crossing` on X3/00 checkpoint 0. The latter is a controlled
camera placement, not a movie comparison. Exact display timing and
other stage-specific background overrides still need verification.

X2 places no event 04. Its dispatcher at 01:F7B9 and X1 at 81:F91A
have similar side tests but distinct actions. X1's 18 placements now use
the shaft, blend and platform actions described below. Row 00 relocates the camera, player and
two slot ranges on the forward crossing at (7936, 1712) in stage 03.
Rows 01/02 and 0B change layer and color math state. Rows 03 through
0A add or remove groups with IDs 0E, 0F, 13 and 14 in the 1628..1927
slot range. Do not apply X3 background offsets to these records.

## Opening camera and gameplay handoff (X3 stage 00)

The old teleport path treated checkpoint 0 as playable. In the idle trace
the player appeared on update 275 at (384,264), descended past the bottom
of the camera and had zero HP by update 310. There is no supporting map
in that column. The first native event at (384,384) is type 1, ID 12.
Its 00:F609 veneer calls 02:F55C. The common tail at 02:F59A adds two
to the horizontal camera limit 1E6E, clamps it at 0A00, sets 1E7E to
0400, resets presentation registers and retires the event. Before that
threshold the routine adds 12 to 00BD on each update.

The importer matches (0A00,0400) to checkpoint 1's camera coordinates
and exports a reusable `logic_camera_intro`. Only a start at StartPoint
runs the pan. It defers READY until DestinationPoint, updates camera
bounds, background following and event scanning, then uses the regular
spawn and collision countdown. Selecting checkpoint 1 directly bypasses
the pan. The checkpoint handoff is an engine translation inferred from
the camera coordinates. This routine alone does not prove a checkpoint
write. The extra plane at 00BD, dialogue, actor choreography, music
transitions and exact native skip timing remain outside this controller.

Run muted LevelSmoke on X3/00 at point 0 with `--background-crossing`
for the full 1152 horizontal steps or `--intro-skip` for Start on step
11. Both check grounded play with foot Y=1215 before using NoClip to
test the subsequent crossing. `--trace-startup` logs the ordinary path.
The smoke host budgets the pan separately from its 420 startup frames.

## Camera region

X1 81:F69B, X2 02:EB1C and X3 03:DD76 dispatch initialization then check
the integer player origin against the selected rectangle. Right and bottom
are exclusive. Left and top are inclusive. No sprite hitbox overlap is used.
An accepted region writes the camera control timer (X1 1E52, X2/X3 1E62)
to 2. It then walks zero-terminated selectors, loading destination address
and value from the game's lock table. This happens on every admitted
update inside the rectangle, not only on entry.

CameraLockTrigger used OnStartTrigger, leaving an overlapping lock's values
in place when the player remained inside another region. OnStartTrigger still applies immediately on entry. OnTrigger now
reapplies constraints while touched. Box.Contains already implements the
same four edge rules and vector touching floors the player origin.
CameraConstraintObserverTests retains a failing-before/fixed-after overlap
case. Native update ordering among multiple simultaneous regions and the
timer's complete camera consequences remain part of the replay audit.

The exporter converts the original register writes into signed extensions.
Edges not present in the list retain their previous destinations. The
previous partial-request review remains applicable. Effective smoothing
limits and requested limits must be compared independently.

## Exported edge identity under review

A static diagnostic compared native write registers with the exporter's
signed-extension representation. The representation infers the destination
edge from the offset's sign relative to the trigger center. That loses edge
identity if a native minimum is equal to or beyond the center, or a maximum
is behind it. Confirmed source-table examples in the pinned revisions:

| Game | Stage | Parameter | Native edge | Value | Exported delta |
| --- | --- | --- | --- | --- | --- |
| X1 | 02 | 00 | minimum Y | 512 | 0 |
| X2 | 02 | 01 | minimum Y | 768 | +112 |
| X3 | 01 | 0E | maximum camera X | 2304 | -120 after adding 256 |

The X3 world maximum should be 2560, retaining the maximum-X identity.
A zero extension currently selects the engine's right edge. Positive Y
selects bottom and negative X selects left, so these require an explicit
edge representation and regenerated packages. The exporter now emits explicit optional MinimumX/MaximumX/MinimumY/MaximumY
world limits. Null leaves that edge unchanged; legacy extensions remain supported.
The engine sends the original edge mask and scalars to camera policies. The
editor uses the same limits and permits them to lie beyond the activation
center. It still enforces the viewport minimum when an author resizes a region.
The generated-map test compared all available native camera records in
all 41 regenerated maps with their exported edge identities and values
(165 X1 placements, 312 X2 placements and 405 X3 placements).
Runtime packages, the demo alias and editable snapshots were regenerated
using tools/levels/regenerate_levels.py. The diagnostic also found
unreviewed X1 stage-11 entries; they are not counted as verified problems.

## Editor preview and package validation

The preview tests camera locks with inclusive left/top and exclusive right/bottom
edges. Movement along an excluded edge does not enter a lock. A swept segment
still detects thin regions between pointer samples. At the endpoint, locks are
applied in placement order, including previously occupied regions unless
`ReapplyWhileTouching` is false. This lets a surrounding lock reclaim its limits
when the pointer leaves a nested lock. The dynamic splitter preview also excludes
the far end of the activation span.

The regeneration validator compares each type 2 selector `$15..$1A` against
its exported dynamic splitter, including coordinates, orientation, resource,
both direction values and multiplicity. The 2026-12-16 check matched 147 X1,
162 X2 and 167 X3 placements in 41 packages against the retained event inventory.
This verifies the mapping. It does not measure activation timing or reproduce
native actor slot order in the editor.

### Editable controller checks

`tools/levels/regenerate_levels.py` recompiles each generated project and
compares the entity index, class, effective origin and remaining properties
for `trigger_*`, `env_*`, `logic_*` and `boss_door`. This covers 2,104 rows
across 41 packages, including 476 dynamic splitters, 882 camera locks and
115 boss doors. The comparison accepts numeric coordinate strings, implicit
zero origins and the historical `boudingBox` spelling. It checks box extents,
camera extensions, directional values and outputs. These checks protect
the conversion from package to project and back. Native activation timing
requires separate runtime tests.

The importer retains explicit editor identities. For records lacking them,
it derives stable IDs from the level identity and record kind, using the
entity ordinal and class, block or scene index, or tilemap name. Moving
records in the original list can change synthesized IDs. Rebuilding the
converter alone leaves an unchanged generated snapshot in place. Manual
edits still stop regeneration before publication.

## Splitter state

All six dynamic events share a body in each game. Entry is X1 83:FD7B,
X2 01:FD1F and X3 39:BF8D. Initialization records the side in local state
02. It does not immediately load either resource. Subsequent updates compare
the integer player coordinate with the event coordinate using a signed
16-bit subtraction. A negative result is the backward side. Equality is
forward. A side transition updates the latch and dispatches by event ID.
The low subtype nibble selects forward, the high nibble backward. The
three handlers set object graphics, background graphics or palette.

XSharp's integer/equality convention and nibble translation agree with
these comparisons. Its SplitterTrigger checks current and immediately
previous player positions during touching. The original remembers the
last observed side in the event instance. These differ when a trigger
initializes or becomes active after movement, or observation has a gap.
SplitterTrigger now retains a per-activator observed-side latch. Entry
establishes its baseline, repeated same-side observations do not fire, and
leaving the region discards that baseline. Automated tests cover vertical
and horizontal crossings, equality, multiple position corrections, return
to the region and independent activators. The host's finite touch region,
native event allocation/retirement region, complete teleport/respawn cases
and output ordering still require movie-based comparisons before claiming
complete parity. CheckpointSplitterTrigger is a separate engine convenience
and is not proof of the native checkpoint event's semantics.

### X2 debris boundaries (type 2, events 1C and 1D)

The same dispatcher 01:FD1F handles two additional X2 lines. Axis bytes
06:F1BF and 06:F1C0 select X and Y respectively. Backward entries at
01:FD9F/A1 call 01:FDF4 (upper nibble), forward entries at 01:FDB1/B3
call 01:FDFB (lower nibble). Both write 1F1B without a graphics upload.
00:9D8D initializes that selector from checkpoint byte 3 before play.

The regular and charged Silk Shot actors 09 and 12 dispatch through
00:F986 and 00:F9B3 to 01:9181 and 01:A122. At 01:91D0 and 01:A15E
they copy 1F1B to local byte 38. Selectors 5 and 6 take a separate
path. In particular, charged state 0C at 01:A362 starts a 30-tick
countdown, then branches to 08:E036 for selector 5 (item 02) or
08:DFCB for selector 6 (item 01). This describes the ROM. The weapon
and its item-producing behavior still need to consume this state in XSharp.

The regeneration hook creates one env_debris_material per X2 map.
CheckpointMaterials supplies the initial selector by checkpoint ID.
The six trigger_player_crossing entities use SetMaterial via OnForward
and OnBackward. The material remains set when a line leaves the camera.
Use LevelSmoke with X2/06 checkpoint 0 and `--debris-material` to test
the Y boundary at (4230,944), including equality in both directions.
This check moves the camera through entering columns before testing the
line. Direct teleportation to its center can skip the column scan.

## Dynamic splitter lifetime

The three dispatchers call the side routine before the camera test. A carry
clear skips the rearm call. The latter clears the placement byte in bank 7E
when the placement pointer at offset 0C is nonzero, then clears local state.

| Game | Dispatcher | Camera test | Rearm |
| --- | --- | --- | --- |
| X1 | 83:FD7B | 82:806E | 82:8387 |
| X2 | 01:FD1F | 00:D813 | 00:DB4B |
| X3 | 39:BF8D | 02:D58A | 02:D917 |

Both unsigned 16-bit comparisons must pass to retain the instance.
The X test is event X minus camera left plus 64 below 384. The Y test is
event Y minus camera top plus 64 below 352. This gives the standard 256 by
224 viewport a 64-pixel margin with exclusive right and bottom edges.
The loader matches the retained type 2 events 15 through 1A by position,
axis and resource kind. This works for existing and regenerated packages.
The camera scanner activates the placement. While active, the player side
is sampled independently of the finite touch box, including the final
update before retirement. Ordinary touch outputs retain their geometry.
Custom view sizes use the engine live box. Unmatched authored splitters
retain the original touch-driven behavior.

The ROM checks in test_native_event_handlers.py pin both helper spans and
dispatch order. StreamedSplitterTests exercises crossing, retirement and a
fresh baseline after camera reentry. This is static and simulated evidence.
Live movie timing remains to verify.

## Package graphics switching

Level loading and graphics device reset prepare one CPU atlas per layout and
distinct snapshot, with palette bindings shared through the engine cache.
Selectors that alias the same snapshot share the prepared layers. Changing a
selector updates existing texture rows only when the indexed pixels differ.
This trades additional loading work and resident CPU memory for removing
archive reads, entity preparation and new texture allocation from a crossing.

LevelReaderTests checks different pixel and palette values in a synthetic
archive, including two aliases and return to the base. Its imported-level
test starts at the last listed state, cycles all available selectors and
checks both texture identities, pixel buffers and the foreground palette on
return. The 2026-12-16 inventory had 1,701 states across 41 levels with 176
distinct per-level snapshots including the base. These are memory texture
checks. They do not establish real driver latency or the correct original
frame for a given selector change.

The geometry uses stable map IDs across all snapshots. If the first map is
visible in even one variant, the layout reserves transparent slot zero in
every variant, including when starting at a checkpoint with a transparent
first map. If every variant starts transparent, native 1,024-map layouts
keep their full capacity. Runtime preflight rejects changes to the ranges of
map IDs. The transparency regression uses a synthetic palette change.

### X1 stage 03 shaft transfer

The type 2 event with ID 04 and parameter 00 at (7936, 1712) uses the
horizontal comparison in 81:F91A. The backward entry 81:F9A6 returns.
The forward entry 81:F9A7 places the foreground camera at (256, 2048)
and locks its horizontal range to one viewport. The vertical limits survive.
The existing half-speed checkpoint scroll with offset (0, -128) gives
the destination background (128, 896). The checkpoint itself stays unchanged.

The exporter emits a reusable `trigger_scene_transfer`. It latches the initial
side and translates the player and independent live player weapons by the
camera displacement. The new position also becomes the previous position
so collision does not interpret the move as a sweep across the level.
The camera event scanner restarts at the destination. Child entities already
move with their parent.

The original adds the displacement to the eight slots at $1228. For the
player and slots at $0C98 it combines viewport-relative integer coordinates
with the destination using bitwise OR. Translation agrees for player offsets
in the visible 256-pixel page. Off-page effects and exact slot scheduling
remain unverified. The managed test checks direction, fractional coordinates,
velocity and bounds. Run LevelSmoke on X1/03 checkpoint 1 with
`--scene-transfer` to exercise the exported event during camera descent.

### X1 stage 02 foreground composition

Type 2 ID 04 uses vertical lines at (5184,384) and (6976,384).
The axis table at 86:E45B selects X for parameters 02 and 01. Both
direction tables (81:F976 and 81:F98E) reference the same pair of routines
in opposite order. 81:FA66 writes 13/10/02/4B to C0/C1/C9/CA, enabling
half-add against an object subscreen. 81:FA7D restores 17/00/00/00.
The stage checkpoints at X 128, 4544 and 7808 all start outside the interval.

Each trigger_foreground_blend changes an env_foreground_blend controller.
The controller retains the setting while the lines are out of range.
Run LevelSmoke on X1/02 checkpoint 1 with --foreground-blend for both directions.
The supported desktop render paths reuse the composition targets to average
upper foreground and covered lower actors in five-bit RGB. Transparent areas
retain the other layer. The arithmetic and event state have separate tests. With a complete
XSHARP_TEST_GRAPHICS_HOST, ForegroundCompositionTests loads X1/02, places the
camera at (5376,256) and the player at (5504,448), then captures both layers
and the output texture on DX9, SDL Direct3D 11 and SDL OpenGL. For every
opaque overlap of distinct colors it checks all RGB channels of each pixel
in the enlarged 4x4 output. It also switches to a 320-wide camera and back.

For integer scaling of the standard viewport the two inputs and their CPU
composition use 256x224 targets. Other viewports and active vertical distortions
keep full stage resolution. DX9 needs a separate D3DXSprite scale and a
half-pixel adjustment on the final copy. At 1024x896 this reduces transferred
pixels by 16x. The test reports 50-frame timings after warmup, without
hardware-specific timing assertions. It validates captured layer composition,
not the SNES priority order or the exclusion of BG3 from the native scene.

### X1 stage 11 camera lock and upper background

The pinned event 00 tables contain 165 placements in X1, 312 in X2
and 405 in X3. Only one record writes anything beyond the four camera
edges. The exporter identifies it by its two video writes and names the
lock for the script hook independently of its position. This audit covers
direct table writes only. Indirect handler effects need separate checks.

The camera record at 86:EC82 covers (1664,656) to (1712,704). Its four
indices 3E,3F,2E,0A select records from 86:ECD0. The first two write
17/15 to C0/C1 and 02/7F to C9/CA. The last two write minimum X 1536
and maximum camera top 768. The generated camera lock preserves both
edges and calls EnableFortressBlend via OnApplyLimits. The X1 routine at
81:F6A8 falls through to 81:F6CC on entry and checks player coordinates
0BAD and 0BB0 each update. The output runs on entry and each player
reapplication. A projectile can raise ordinary touch events without
changing the fortress blend.
The line at (2816,624) calls DisableFortressBlend on forward crossing
(81:FC3B) and EnableFortressBlend on return (81:FC24). Both use the
same logic_script scope. The state starts off until an enabling event.
No separate initial checkpoint write has been confirmed.

Compared with the subscreen mask 15, the main mask 17 additionally
includes BG2. The 7F setting enables half addition. The exported BG2
high-priority tiles occupy row 3 from columns 4 to 10, while the space
near the exit line itself is empty. BlendUpperBackground on
env_foreground_blend keeps the low background behind the scene and
places the high background over low foreground and lower actors. Upper
foreground and higher actors stay above the effect. The desktop paths
reuse the same RGB555 operation and render targets as stage 02.
This approximates priority with the engine's two actor layers. It does
not model every OBJ palette exception, BG3, or fixed-color backdrop.

LevelSmoke --fortress-blend at checkpoint 0 checks initial state,
continued camera lock contact and both directions at the exit.
ForegroundCompositionTests uses the camera lock before sampling the
overlapping layers around (1920,896). These controlled tests measure
engine compositing, not a full SNES video comparison.

### X1 checkpoint background initialization

At 80:E612 the loader selects state 02 in 1E89, then passes checkpoint
byte 27 to 81:80E3. The interpreter at 81:80E7 indexes the pointer table
at 86:A6DE by **byte offset**. Each group specifies a record count and a
write width followed by address/value records. Zero terminates the program.
All nonempty programs used by the current X1 checkpoints write one byte to
1E89. The exporter verifies this shape before decoding the follow mode.

| Offset | Program | State | Follow rule | Stages |
| --- | --- | --- | --- | --- |
| 00 | 86:A6F0 | 02 | half both axes | default |
| 0C | 86:A76E | 0E | half X, full Y | 01, 02, 05 point 0 |
| 0E | 86:A774 | 04 | full both axes | 07, 11 points 0 through 5 |
| 10 | 86:A77A | 0C | hold checkpoint background | 05 point 1 |

80:DEF5 sets direct page to 1E88. The dispatch table at 80:DF1E
selects 80:DFDD for state 0E. It calls 80:E0E0 for half horizontal speed
and rejoins the full vertical calculation at 80:DFD2. State 04 enters
80:DFCA, and state 0C goes directly to RTS at 80:DF38. Arithmetic uses
integer camera coordinates before division and then adds signed offsets.
The movement correction at 80:DF3F uses a 16 pixel step and a 256 pixel page.

The X1 fortress gate parameter selects an entry in 86:E452. Entry 06
selects checkpoint 05. Treating it as checkpoint 06 had exported the
first record of stage 12 into stage 11 at Y=1536, outside its 1024-pixel
layout. The 86:A780 directory gives six pointers for stage 11, at
86:A7E4 through 86:A7EF. Stage 12 begins at 86:A7F0.

The exporter reuses env_background_follow for maps with nonempty programs.
LevelSmoke --x1-checkpoint-background with the X1 asset package exercises
the active driver during camera movement. This tests initialization from
selected checkpoints. Subsequent boss or scripted writes to the state
register require independent review.

### Directional outputs and scripted X1 boundaries

A splitter emits OnForward when crossing to X or Y greater than or equal
to its coordinate and OnBackward when returning to the smaller side.
The first observation seeds the side without emitting a crossing. The
activator is the crossing entity. trigger_player_crossing observes the
player while the camera event is resident, including the retirement frame.
TriggerEvent still reports ordinary touch and SplitterTriggerEvent still
supplies the direction to existing listeners.

The x1_crossings.py regeneration hook converts the remaining X1 type 2
ID 04 lines to paired CallScriptFunction connections in the package.
The axis byte is 05 for all these entries. The two pointer tables at
81:F976 and 81:F98E give the following backward and forward handlers.

| Stage | X | Backward | Forward |
| --- | --- | --- | --- |
| 05 | 256 | FA8E remove | FAB5 create |
| 05 | 944 | FAB5 create | FA8E remove |
| 05 | 1600 | FB33 remove | FAF7 create |
| 05 | 3424 | FAF7 create | FB33 remove |
| 09 | 1024 | FB98 remove | FB5A create |
| 09 | 1920 | FB5A create | FB98 remove |
| 10 | 208 | FBFD remove | FBBF create |
| 10 | 1024 | FBBF create | FBFD remove |
| 11 | 2816 | FC24 enable blend | FC3B disable blend |

All rows at different Y coordinates are preserved. Group handlers scan
slots 1628 through 1927 in hex steps of 30. Creation returns early when
the group already exists. The first stage 05 group uses item 0E and ten
indices descending from 9, setting bit 7 for indices 6 through 9. The
second uses 0F and twelve indices descending from 11. Stages 09 and 10
use items 13 and 14 with seven and three entries read in reverse from
86:E467 and 86:E46E respectively.

The stage scripts now supply all functions listed above. To supply another stage implementation, add Crossings.lua in
tools/levels/hooks/X1/NN with the same callback names and regenerate both
products. The per-stage file replaces the generated functions as a unit.

### X1 stage 05 moving platforms

Item table 80:F336 sends 0E to 83:EFFE and 0F to 83:F137. The stage hook
emits point_path_platform entities in descending order. The versioned
Crossings.lua file calls StartPath and StopPath by shared target name.
A second start while a child is pending or alive leaves its phase intact.
Leaving removes the solid sprite. Reentry creates a new one at the authored
position. The point remains alive outside the viewport.

Route segments use dx,dy,frames separated by semicolons. StartSegment is
zero-based and InitialFrames overrides only the first duration. Tables
86:DAB5..DAFA select six rectangular paths and four paths with a diagonal
climb. The rectangle takes 1152 ticks and the other circuit takes 704.
86:DB03..DB45 initializes the second group with alternating vertical
velocities, 128-pixel strokes and 30-tick holds. Index 11 reads across
the table boundary at X 728, Y 2 and starts two ticks into its descent.
The ROM regression checks each point against its original initial phase.

LevelSmoke --airport-platforms on X1/05 checkpoint zero follows the camera
bands uphill, checks both directions and counts, then lets the engine
carry the player for 16 ticks. This is a controlled camera and player
fixture. It does not demonstrate full movie parity. The existing platform
sheet supplies a shared animation. Exact frame art, separate side contact
rectangles, slot pressure, the 83:F137 secondary spawn of actor 38 and
native RNG effects remain unverified or unimplemented.

### X1 fortress platform groups

X1/09 and X1/10 now use the same point_path_platform inputs as X1/05.
The versioned Crossings.lua in each stage calls StartPath or StopPath on
fortress_platforms. Both editable and runtime packages carry the script.
The first group activates between X 1024 and 1920, the second between
208 and 1024. Entering from either direction creates a fresh group.

For X1/09, 83:F27D dispatches initialization, horizontal travel and dwell.
86:E467 gives seven selectors. Bits 2 through 4 index centers, elevations
and signed displacements at 86:DB66, DB74 and DB82. The two low bits index
the signed 8.8 speeds at DB90. Movement adds the speed before comparing
the integer part of X with center plus or minus 64. Direction changes
toggle bit 1. The next 64 ticks hold position including the overshoot.
The route grammar accepts decimal velocities and an absolute X boundary
in place of the frame count. For example, -1.5,0,x1328 moves left until
integer X is at most 1328. An endpoint of 1327.5 stays at 1327.5.
The collision deck uses the outer rectangle at 86:DB62.

For X1/10, 83:F360 dispatches three paths using selectors 00, 82 and 84
at 86:E46E. The low nibble is a byte offset into 86:DBA0, DBA6 and DBAC.
Each leg lasts 64 ticks. Bit 7 reverses only horizontal movement.

The ROM tests verify placement, phase and route parameters. The managed
tests verify travel and both holds over two cycles. LevelSmoke with
--fortress-platforms at checkpoint 0 checks the live groups in both
directions and the top edge of each animated solid. Camera and player
positions are controlled by the test. The existing graphic is shared
with the airport pending sprite-specific validation. The separate center
and edge contact rules and native pool exhaustion are still open.
