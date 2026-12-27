# X2 opening background at the computer stage

## What went wrong

The imported foreground already has the sphere. At camera (0, 280), screen
(104, 70) reads foreground map 109, tile 131, palette index 54. The palette
program [small object $33](native-code/x2/x2-pool-f653-33.md) selects $0D
there. It writes six entries starting at 49, cycling every two visits. The
other opening placement selects $1B and starts at 25.

The missing area is on BG2. The package has no explicit background follower.
The fallback used the initial position as a permanent parallax pivot. With
the first checkpoint, camera Y 280 gave BG2 Y 140. The first 256 world rows
at X 16 are transparent, so screen row 115 still sampled transparency and
row 116 was the first band. Restoring CGRAM zero in `14f27af5` corrects the
backdrop seen through a hole. It cannot select the right BG2 row.

## Camera rule

The [checkpoint loader](native-code/x2/x2-checkpoint-loader.md) initializes
mode two at $00:E5E9 and installs the signed X and Y offsets at
$00:E645..E64D. Selector zero leaves that mode in place. In the
[secondary camera](native-code/x2/x2-event-0d.md), $00:DEDC snapshots the
previous coordinates while $1EAA is clear. $00:DF24 calls $00:E085 and
$00:E07B to form each target from half the integer foreground coordinate
plus the signed offset. The camera advances toward that target by at most
16 pixels for ordinary distances. At 264 pixels or more it moves to the
adjacent 256-pixel page first.

The [stage-five records](native-code/x2/x2-additional-checkpoints-05.md)
distinguish the stored position from the target. The first READY visit
starts at Y 136. At foreground Y 272 the target is 136 + 128. The eight
results are 152, 168, 184, 200, 216, 232, 248 and 264. At foreground Y 280
the new target is 268. Screen (16, 45) now samples background map 180,
tile 273 and palette index 95 beneath transparent foreground. This check
uses the installed stage, with its original tiles and palette programs.

## Runtime and timing coverage

- Level loading installs the existing half-speed follower when the
  selected native X2 point requests ordinary tracking and the checkpoint
  set contains a displaced page. A marker changes the respawn index
  without reloading the registers. For example, arriving from 05/2 at
  05/3 must leave the camera at (3584, 776). Restarting directly at 05/3
  starts from (3456, 648) and takes eight visits to reach that target.
  The same rule takes three visits to move X from 1360 to 1408 at 11/2.
- Authored follow and scroll controllers keep priority. The optional
  compatibility loader excludes the greenhouse and desert transitions
  using their type-two event IDs. No stage name or number selects the
  correction. During the fortress encounter Agile Flyer owns BG2.
- The ordinary renderer reads the follower after the foreground camera.
  Imported READY visits run it alongside the small palette tasks. A live
  mode-two import with $1EAA clear can resume between steps.
- The independent CPU work planner already computed the READY progression
  in `X2StageReadyTasks`. `X2NormalGameplayClock.FromInitialState` now
  retains $1EA2 and $1EA4 through the next normal tracking pass. This
  changes queue production and timing in that planner only. Its named
  snapshots carry the new signed offsets. Legacy positional snapshots
  retain the old zero-offset layout.

## Checks and remaining work

`X2CentipedeOpeningTests` exercises package loading, the changing phase of
the sphere, the two visible planes, interrupted READY, checkpoint changes,
scripted and settled neighbors, and Agile Flyer's BG2 takeover.
`X2ArmorAdmissionTests.ImportedHalfSpeedBackgroundRetainsBothSignedOffsets`
uses a synthetic normal admission and a named snapshot round trip.
The original build had no follower at 05/0, 05/3 or 11/2. Its normal clock
also moved a settled Y 268 back to 252 on the next call.

These checks cover selected source pixels, palette writes and camera state.
Compare final framebuffers on Windows during READY, after teleport and
through the checkpoint transitions. Full-frame comparison of the live
camera, X and every visible and invisible actor remains open.

### Comparing a movie

An X2 `BackgroundFollow` entry in the scene trace includes its mode, rise
flag, enabled and visible flags, scroll and offset in signed 16.16 units.
The `selected` flag identifies the source returned by the renderer. The
entry claims no native actor slot. A boss, a scripted scroll or an inactive
follower may leave no eligible background observation.

The offline comparator reports `x2BackgroundMode` and
`x2BackgroundScroll` for a unique live source in the corresponding
stage during READY or play. It recognizes selectors $02, $06 and $0C.
`x2BackgroundOffset` also requires half-speed tracking and an open
previous-position gate. Older traces missing these fields retain
unavailable observations. Each comparison is independent of the primary
camera and the combined motion, camera, health and RNG metric.

```sh
(cd tools/parity && python3 -B -m unittest test_movie_scene_x2_background)
XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X2BackgroundTrace|FullyQualifiedName~X2CentipedeOpening|FullyQualifiedName~X2ArmorAdmissionTests'
```
