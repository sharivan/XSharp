# P04 · X3 CX4 vertical clipping

The [opening CPU projection](p04-x3-catfish-wall-kicks.md) matched eight
measured CPU fronts. Its first inaccurate device estimate was the clear
post after 832. Relative to the scrolled camera, the upper Head Gunner
was three pixels below the top. The initial bound omitted all twenty
components. The command accepts seventeen, adding 648 device cycles.

## Work counted by command zero

A component is accepted when its top edge lies between −15 and 223
inclusive. A vertical mirror negates its displacement and subtracts its
height. Each mirror axis also adds one clock per examined component,
including clipped components. Every fourth accepted component changes
the cost of writing the high table. The unused entries still need to be
cleared. The command can therefore be priced from aggregate counts as
long as the supported list leaves room in OAM.

The runtime keeps the existing interior shortcut. Near a boundary it
counts rows of equal displacement and height for the gunner, its missile,
the smoke family and the health pickups. Other families still use the
conservative bound for uncertain rows. No runtime source image or
recorded sample is needed.

| Completed display | Examined | Accepted before | Accepted now | Device cycles before | Device cycles now | Next post |
| ---: | ---: | ---: | ---: | ---: | ---: | --- |
| 537 | 65 | 65 | 65 | 8,977 | 8,977 | hold |
| 832 | 74 | 54 | 71 | 9,245 | 9,893 | advance |
| 877 | 69 | 41 | 61 | 8,277 | 9,042 | hold |
| 880 | 69 | 41 | 57 | 8,277 | 8,889 | hold |
| 883 | 70 | 41 | 50 | 8,412 | 8,754 | hold |
| 886 | 67 | 42 | 44 | 8,247 | 8,323 | hold |
| 890 | 73 | 47 | 47 | 8,911 | 8,911 | hold |
| 894 | 54 | 48 | 48 | 7,658 | 7,658 | hold |

## Checks

Run the [row tests](../../../XSharp.Tests/X3CatfishSpriteRowsTests.cs)
and the [opening playback](../../../XSharp.Tests/X3CatfishStageTaskTests.cs)
in Release. Set `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_CLOCK` to the private sources described in the
[admission review](p04-x3-catfish-live-admission.md). Include
`X3StageClockEvidenceTests`, `X3TaskClockCaptureTests` and
`X3StageTaskAdmissionTests` for adjacent CPU and device budgets.

The source check walks every component in 17 images for 352 vertical
origins and four combinations of mirror axes. It compares the examined
and accepted counts and the total device cycles in 23,936 cases. The
playback checks all eight fronts and device costs without feeding the
observed timing to the game. The independent clock captures retain the
polls, interrupt vectors and subsequent fetches.

Before the change the first device assertion failed on the 833 advance.
With this calculation the eight device and CPU observations agree. The
unassisted opening, climb and Frost Shield reports preserve all player,
camera and actor measurements from the [drill contact
revision](p04-x3-catfish-drill-contact.md). This includes the seven held
displays in the opening, the first climb motion difference at 155 and the
21 holds across the 5,516 Frost Shield states. These checks cover timing.
The actor gaps in those scenes remain open.
