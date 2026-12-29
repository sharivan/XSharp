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

Private builds derive the plane, carrier, rider and saber resources from the
local reference through `StageEffectResources.targets`. The five generated
banks are build inputs only. These checks cover actor and camera logic and a
subset of presentation state. They do not certify the final image, all layer
orders, unobserved entities, uninterrupted CPU timing or any later encounter.
