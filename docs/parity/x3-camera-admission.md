# X3 camera admission and capsule timing

[Request regression](../../XSharp.Tests/X3CameraRequestTests.cs) ·
[Native lock directory](native-camera-locks/x3.md) ·
[Slot regression](../../XSharp.Tests/X3RestoredCameraSlotTests.cs)

## Which request belongs to the current visit?

The six private BSNES captures of X3 stage 05 cover 11,455 low-WRAM
states including all six initial samples. The camera check supplies the
integer player and camera positions, the two execution gates, the
**previous** type-two admissions and the two capsule mode transitions.
It reads the requested and effective boundaries only for the initial
alignment and for assertions thereafter. It obtains all forty rectangles
and their partial writes from the packaged level, resolving selectors
against the native placement list. This extends the 610-window limit
test, which supplies destination changes directly.

The late type-two pass produces sixteen destination changes across the
four Catfish routes. Apply only markers already present before the pass,
in ascending record order. At Begin 640 the newly admitted markers have
no initialized pointer. Traversing the output bank instead advances the
requested left edge from 256 to 768 on 640 and the effective left edge
on 641. The measured changes are one visit later for both edges.

The capsule runs before the limit update. In Climb, the transition of
the capsule at 920 saves all four requested limits at `$7F:F000`
(`$13:C177`). It pins the camera to the destination from the level.
The hologram transition at 1313 restores those four limits (`$05:C9E4`).
The effective maximum Y changes to 554 on entry and to 514 on release.
The controller can therefore start both transitions on the visit of the
scene change. These checks reproduce the independent B72 control from
research revision `d3ca01a5`. They leave the X2 Snail report open.

Set `XSHARP_TEST_X3_CAPTURES` to the private X3 capture folder for
the request tests. Each subdirectory named after a recording contains
its own verified `scene-memory.bin`. This does not prove the player's
path, the camera's scroll, event admission after a movement, the capsule
script, or the rendered scene.

## Preserve resident records at a stationary start

An empty camera stream on load starts scanning the current columns.
That cannot recover the order of earlier admissions, particularly
when vacant records separate two owners. Research revision
`60ddf7b9` documents the same distinction in the Catfish controls.
The packaged regression imports a stationary start using native camera
bounds, then checks all sixteen admission records before advancing input.
A prior run missed one or two actors on four routes. Passing the scene
span only for X2 or when an X1 enemy bank existed reproduced the same
miss even with the new marker reader registered. Active X3 starts now
supply their own span. The checkpoint path has no resident bank.

| Recording | Earlier owner count | Required owner count |
| --- | ---: | ---: |
| Heart Tank | 3 | 4 |
| Climbing to Body Armor | 4 | 6 |
| Neons to Heart Tank | 2 | 2 |
| Frost Shield | 2 | 3 |
| Tornado Fang | 4 | 5 |

Each record at `$1D18 + 16 * slot` retains a reference to its
five-byte admission row at +`$0C`. Match the package entry by ordinal,
type, ID and subtype. A live lock has already replaced its coordinates
with a rectangle pointer and margins. Validate those margins against
the saved camera top. Other markers and pending locks retain their
coordinates. Two distinct entries can share a point.

The [reader tests](../../XSharp.Tests/X3CameraAdmissionTests.cs) reject
unsupported markers, incomplete references and inconsistent records.
Reject the entire bank before retiring a checkpoint actor if a match is
ambiguous or a destination belongs to a different actor. The importer
applies only to the reviewed US revision with a stationary camera.
Moving starts such as Catfish Begin still need their native initialization
path. Restoring the owners does not prove later event timing.
