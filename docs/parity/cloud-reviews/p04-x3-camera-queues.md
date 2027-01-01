# P04 X3 camera submissions

The continuous test now builds the six active list prefixes, their
counts and the queue selectors from the running stage. It sets the
fixed X gate and the three follower activation and submission flags.
The clock receives these values after a byte comparison with the
camera producer. Unused list tails are cleared.

| Scene | Visits | Fixed entries | Other pointers | Pairs on the same plane |
| --- | ---: | ---: | ---: | ---: |
| Heart Tank | 481 | 1,443 | 855 | 1,947 |
| Neons | 701 | 2,103 | 1,819 | 3,933 |
| Climb | 1,355 | 4,065 | 5,034 | 11,910 |
| Total | 2,537 | 7,611 | 7,708 | 17,790 |

The pair check uses the actual actor queues before culling. It covers
distinct visible sprites on the same XSharp plane. X and its armor
share a draw. The 1,148 orbital history readers are logical effects
and the 139 tread records draw with Caterkiller. The two released
mount pointers are checked separately. These records still enter the
list clock in physical dispatch order. The armor capsule is on a
different plane from X, as is the mount from the dust.

## First failures and execution order

* In Neons the first excess pointer was Head Gunner at 102. The
  body uses the camera before scrolling at $02:D661. Its draw
  margin is 32 pixels even while the actor can live at 64. This
  clears 19 excess Neons entries and 30 on the climb.
* In Heart Tank the first excess was a charged trail at 284. Small
  effects run after $00:E0A6. At 285 the relative X of $1898
  changes from 285 to 289 before $02:D65A. Applying the second
  camera and the live test to the trail clears 24 excess Heart Tank
  entries and 15 on the climb. A Zero charge in each direction
  checks the retirement path where the wrapper survives until cleanup.
* The climb first differed at 63 with Head Gunner. The streamed
  Meta Capsule then has an initialization pass at $07:C08A. Its
  mount initializes separately at $02:F70A. At 100 and 144 the
  mount is already on the list at $02:D69E when $02:D92C clears
  its slot. Only that submission remains drawable. A snapshot test
  restores before and after release, reuses the same slot, renders
  repeatedly and checks cleanup on advance, death and level reload.
* A lethal contact removes Caterkiller at 172 while the belt
  remains on the list. The two shots sent at 374 enter mode 4 at
  $04:EE15 and still submit through $04:EE2E. They retire on the
  next visit through $02:D937. This restores the two comparisons
  with X and the comparison between the shots in the separate
  [live actor audit](p04-x3-catfish-climb-live.md).
* In the climb at 194 and Neons at 443 the first orbiter leaves
  through $01:C303 without a draw. Two visits later the other
  two pass $01:C327, enter 10/0 and submit the existing image.
  The following $01:C394 removes their display in 10/1.

Use the same three camera exports and the climb dialogue export as
for the meter check. Run X3CameraSequenceTests, X3QueuedMountTests,
X3ArmOrbTests, X3ZeroBusterStageTests and X3FrostSubmissionOrderTests.
The timing proof still uses observed actor execution costs, geometry
and competing uploads. It does not certify final pixels or whole demos.
