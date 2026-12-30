# B72 and P04 • X3 Climb restores the camera before freeing actor $5C

The two [immediate changes](../native-x3-catfish-locks/README.md) come
from different enemy slots. The body at $0D58 saves the camera requests
on 920. The hologram at $0D98 restores them on 1313 and releases its
scene reference on 1314.

## The four words cross a task boundary

The [task check](../../../tools/parity/test_x3_catfish_restore.py)
starts the 920 task from observation 919. With D=$0D58 and DBR=$06 the
$4D body executes $13:C177. It stores (1024, 1024, 512, 1536) at
$7F:F000–F007 in the order minimum X, maximum X, minimum Y, maximum Y.
The stage 05 target sets both X limits to 1024 and both Y limits to 512.
The camera sees these requests on the same pass.

A second start from the first 8,192 bytes at 1312 lacks that high WRAM.
Leaving those four words zero makes the first low-WRAM difference on
1313 at $1E66. Carrying the eight saved bytes across the gap yields
complete low-WRAM agreement on 1313 and 1314, as on 920. These are two
separate task starts. The [continuous scheduler](../native-x3-catfish-complete/README.md)
also tests the intervening updates.

## Single actor from the initialized record

The [listing](../native-code/x3/x3-capsule-restore.md) follows the
[initializer](../native-code/x3/x3-shared-13c591.md). The continuous
actor test starts from 928. It carries its own state for all 386 later
visits. External inputs are the saved limit words, the prior dialogue
signals and the shared scene count. The service calls for commands,
window allocation, palette work and submission are opaque. The two
animation control routines execute on the CPU. No message text, image
content or audio is compared.

| Observation | Result after this visit |
|---|---|
| 928 | Hologram initialized, phase two, activity zero |
| 929–964 | First selection, then materialization countdown |
| 965–1057 | First window request on 965, awaiting visibility |
| 1058–1274 | First speech, gated separately by $1F3F and $0060 |
| 1275 | Check the continuation next |
| 1276 | No continuation, activity four with substate zero |
| 1277–1312 | Final selection, then dematerialization countdown |
| 1313 | Restore player and requests, schedule retirement |
| 1314 | Decrement $1F4F, clear slot, skip visibility work |

The test counts 19 selections, 238 advances, one window request and
289 visits to submission. $05:C89B tests the old +$36 visibility flag
before decrementing +$35. The active script advances even on a hidden
visit. The last marker on 1313 invokes $04:D1EF, which sees player
action $1E and $0A7D bit 4 clear. It writes $80 to $0A7B. The camera
restore at $05:C9E4 runs regardless of that helper's outcome.

Using the signals at the end of each update gives the first disagreement
at 1057. Substate +$03 becomes two instead of zero. The premature exit
then restores the camera on 1312 and frees the actor on 1313, one visit
early in both cases. Correct ordering holds the visible phase through
1057 and the busy phase through 1274.

## Managed control and reproduction

On XSharp `999a448e`, `X3ArmorCapsuleHologramControl` agrees on all
387 updates including initialization. The checks cover phase, selected
frame index and flags where active, submission decision, countdowns,
old mouth, release signals and removal. CPU and managed initialization
also agree on the stage 05, 06 and 0A facing choices. This observation
is revision-specific. Applying the release to the full managed player
and camera lies outside the controller call.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_capsule_restore test_x3_catfish_restore
```

The [standalone tests](../../../tools/parity/test_x3_capsule_restore.py)
need `XSHARP_TEST_ROM_X3`. They exercise acceptance, both valid refusal
reasons, visibility wrap to 255, speech holds and three player release
outcomes. The other tests use `XSHARP_TEST_X3_CAPTURES` for Climb and
optionally `XSHARP_TEST_X3_WALL_MANAGED` for the trusted test assemblies.
