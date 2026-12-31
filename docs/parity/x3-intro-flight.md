# X3 opening flight

The original camera event (type 1, ID $12, variant 0) at the first arrival in
stage 00 selects a scripted entrance. The optional X3 module claims the event
only for the native package, its original pan and the initial checkpoint.
The event position is compared with its package record. No recording name,
absolute camera crossing or elapsed movie time selects this path. Custom pans,
free movement, editing, missing resources and hosts without the controller keep
the ordinary camera action.

## Order of operations

* READY moves the scenery and aircraft before X becomes active. The player
  routine at $04:9592 and its continuations use the **previous** carrier
  position. The plane updates later. During the last ride the offset is
  (−32, −16). The exact camera equality that creates the fixed actor and the
  word comparison advancing X are separate tests at $04:96xx.
* The small actor at $0CC8 also reads its owner through the retained pointer.
  Its detachment test uses the signed camera difference. The two riders apply
  vertical displacement before checking the descending speed and floor. The
  camera finishes horizontal travel first and follows the vertical fall next.
* The player issues ordinary pellets through $04:A407/$04:A450. The fixed
  actor issues a saber attack. Newly allocated slots can hit during this pass.
  Attacks already in flight advance before the target reads their contact
  boxes. A saber can claim the target before a simultaneous pellet.
* The partner opens message $30. Direct portrait assignment consumes its
  operand and yields even with advance held. Printing gates the final wait.
  The scene restores the saved random seed and gives control back at CP0.
  The next checkpoint belongs to ordinary gameplay.

## Pilot, impacts and speech

The private BSNESv115+ check begins at power-on and supplies only buttons.
It compares updates 1720–2950, including the visible flight and the
conversation on the ground. The normal and paused runs give the same
1,231 video buffers, CPU visits and hashes of WRAM, VRAM, CGRAM, OAM
and APURAM. WRAM completed on update n feeds the display on n+1.
The player routine first runs on 1219. Numbers in the following table
refer to completed updates in that run.

| Update | Measurement |
| --- | --- |
| 1969 | X becomes visible. All nine assemblies point right with the hardware horizontal flip. The original OBJ group is authored facing left. |
| 2098–2194 | Thirteen pellets make contact eight visits apart. The next weapon pass releases effect 09/01 at the saved overlap, starting at (2452, 366). Its three cells last 4, 2 and 1 updates. |
| 2197–2221 | Zero's saber reads OBJ row 7. The two adjacent color rows begin at `$0C:B580` for Zero and `$0C:B5A0` for the blade. The earlier blade bank had used `$0C:A460`. The fourteenth pellet loses contact priority to the slash and creates no flash. |
| 2414–2417 | The window requests its font. The transfer list at `$A4` still contains eight bytes on the next visit. The window then backs up the palette and begins opening. |
| 2508–2834 | `$03:BAD1` advances group `$4A` script `$87` while `$1F50 = 1` and `$1F51 = 0`. On a pause the second cell finishes and the first cell retains its remaining delay. Each cell lasts eight advances. |

`linux_x3_flight.py` gets the pilot's tile data from `$05:CE45` and
the pivots and ordering from OAM. It checks transferred tiles against
the retained VRAM samples every eighth update. On all visible updates
486,487 opaque points match the displayed RGB values. The comparison
excludes 22,898 points covered by earlier OBJ rectangles. The digest
of the signed bounds and every index in all nine images also checks
the packaged pilot frames. A separate test verifies the three CGRAM
rows and the palette selection during the ride, shooting and landing.

The live runs pulse advance twice every six visits while the window is
active. They check the four changing pixels on Zero's face and eleven
mouth openings. The CPU test and the packaged stage hold advance. They
observe six openings and retain the original actor trace digest. These
input schedules have different text durations.

To reproduce, run `tools/parity/linux_x3_flight.py` in `normal` and
`paused` mode with separate new folders outside Git, supplying `--rom`,
`--cx4` and `--emulator`. Set `XSHARP_TEST_ROM_X3` to the same
headerless USA image. For `compare`, pass the normal folder and
`--paused` with the other folder. Set `XSHARP_TEST_X3_FLIGHT` to
the private parent of `normal` and `paused` to enable the recording
test in `test_linux_x3_flight.py`. Keep images and dumps private.

## Trails and falling aircraft

The [two producers](cloud-reviews/b355-aircraft-trails.md) are independent
of the pellet impact. The controller samples the initial camera for the
diagonal launch, before the new camera position is applied. The task clock
$09CB controls its admission. The command roll uses a separate draw even
with all forty slots busy. Falling planes and the carrier use the new
integer parent position and the gameplay clock $09CC. A full pool still
consumes the two position draws. The optional sound draw precedes both.
At the overlap, plane $0314 requests its burst before plane $0114.

`test_x3_intro_flight` retains the earlier task phase and runs a second
pass starting at $09CB = $F6 on visit zero, as in the cold start.
`FlightEffectsUseIndependentClocksAndRetireAfterTheLastCameraMove` supplies
this initial phase once, then lets both clocks advance. Both slot modes
match the CPU producer for 1,160 consecutive updates. Each record covers
the kind, 8.8 coordinates, pose, integrated velocities, visibility, queue,
palette and priority. The check counts 2,219 diagonal and 1,681 stationary
submissions and includes active records denied a submission. It ignores
the unused retained speeds of a stationary burst. The seed is compared
through 1,137. The carrier hits the ground on 1,138, triggering a separate
set of draws outside the two producers.

The paired capture in `test_linux_x3_flight` independently covers the last
660 updates of that interval. The visible totals for this overlap are
1,233 and 1,142. The five diagonal poses and their pivots are checked with
the uploaded tiles and OBJ row 5. From video 1721 through 2249, 1,534
on-screen parts match the next OAM sample. The two additional in-bounds
parts expected from WRAM at 2215 and 2223 are absent from OAM. The
[hardware check](cloud-reviews/b355-aircraft-trails.md#two-different-display-limits)
counts 113 and 117 pieces for 112 places after the 16 reserved HUD slots.
Each missing part is the last piece, owned by $1898. On display 2360
the per-line tile budget instead hides parts of $0CC8, leaving the
effects intact. The test checks the eight resulting changes in visible
ownership and color. Absolute slot reuse, hardware budgets in the
managed renderer, crash debris and color math over BG3 remain open.

## Verification

Run `python -m unittest test_x3_intro_flight test_x3_story_dialogue` in
`tools/parity` with the private X3 reference available. The probe calls the
original stage setup and gameplay passes with scheduler grants. It supplies
advance only to the text job, then Right after the scene. The reference uses
164 ready visits, gameplay visits 0–1824, and a later checkpoint transition.
These indices describe the fixture. Dialogue timing and geometry drive the
runtime. Delaying the printing latch by 60 visits delays the final release by
60 and preserves the seed.

The managed controls are `X3IntroControlTests`, `X3IntroFallbackTests`,
`X3IntroShotTests`, `X3StoryDialogueTests` and `X3IntroStageTests`. The last
loads the packaged level with native camera bounds and mutes channels at
creation. Before checking live and spawning attacks together, the first
carrier flash was one visit late (880) and only seven saber contacts survived.
The original has thirteen pellet flashes starting at 879, eight visits apart,
and eight consecutive saber flashes at 983–990. The fourteenth pellet still
launches at 983. The saber retains the velocity words of the last pellet occupying its slot.
The initial packaged comparison cleared X velocity for all 25 saber visits.
The stage check covers both shot slots and the flash on every
visit from 878 through 1015. It also checks the release position (2656.5,
1199), camera (2560, 1024), checkpoint and input.

Private builds derive the plane, carrier, rider, trail and saber resources from the
local reference through `StageEffectResources.targets`. The six generated
banks are build inputs only. These checks cover actor and camera logic and a
subset of presentation state. They do not certify the final image, all layer
orders, unobserved entities, uninterrupted CPU timing or any later encounter.
