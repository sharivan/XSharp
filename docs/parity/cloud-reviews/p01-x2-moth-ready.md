# P01 · Resume the X2 transfer and READY in the playback host

## Scope

For a supported unassisted X2 entrance the gameplay module registers
`X2ReadyAdmission` with the engine. It accepts the stage-one normal loading
path, a verified suspended port comparison, an initialized meter and empty
actor pools. The input-independent transfer runs to its first normal post
before the host commits to the import. The number of interrupts on that
run replaces the estimated transfer length. Unsupported starts and modules
without this service retain the existing import. Paired playback continues
to use its explicit clock. Cancelling the entrance releases the service.

The first post runs `$9851` and allocates the READY task on the original
clock. Each subsequent consumed input advances exactly one post through
the fade task, list preparation, CX4 command and scheduler return. The
clock stops on the first `$CEA4` request. The engine still owns the gameplay
update. This step alone cannot account for the later two extra player calls.

## Source-independent command work

The group `$19` directory at `$0D:8AB6` has fourteen frames. The centered
READY record has no mirrors, 1–11 components with vertical offsets from
−8 to 1, and 16 reserved entries. All components are accepted together,
or rejected together when the camera and object straddle the signed word
boundary. With exact examined and accepted counts and spare OAM capacity,
the common CX4 count formula is exact. Empty commands keep the original
empty path. The independent image reader remains available to the tests.

## Verification

The unassisted host previously supplied no entrance clock in either movie.
The timing path also failed on the first visible READY record without an
image. Both host runs now agree with 993 private CPU observations apiece,
including every vector, return address, post, list, command, command return,
post clear and first `$CEA4` through that request. Both use 24 transfer
interrupts, then 165 commands, 130 of them visible. The resulting player
entry is at master clock 2,295,685,302. The runtime reads no later capture
state and requires no ROM or media device. Slope Jumps begins with a live
player and stays outside this path. This is an entrance timing check only.

The ROM comparison covers all fourteen frames at five camera words, including
both sides of the signed wrap. Cancellation first failed the import's standing
precondition. The test now waits for the ordinary teleport to finish before
starting a second import. Unassisted traces for all 2,285 states were byte for
byte identical to the previous three runs, including both later Neons gaps.
