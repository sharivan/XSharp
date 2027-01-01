# X3 climb, camera marker and hologram

The [window replay](p04-x3-catfish-capsule-wait.md) left 924 enemy
records without an owner. The new replay assertion failed at 826
with a capsule record already occupied and no corresponding actor.

## Camera marker

An original type-three event with selector $4D supplies the
activation point. Its exported entity supplies the configured body
position. The loader binds a single event to the matching stage
and authored body, preserving a moved or custom capsule.

The climb activates at (1208,656). $00:DF53 writes the event
coordinates after $02:D8A7 selects an enemy record. On the next
visit $13:C0A1 and $13:C0A6 replace the integer words with
(1240,642). The previous occupant left 64 in the low Y byte.
The controller now keeps that fraction. The body selects priority
three and queue two, then starts its script on the next visit.

## Second actor

$13:C597 reserves a separate enemy record for $5C. The integer
coordinates come from the body and a ten-pixel vertical offset.
The fractions belong to the new slot. $05:C84E and $05:C869
select priority two and queue four. With the lower record free,
the speaker appears behind the dispatcher and has to wait one
visit. With the observed later record free, it initializes in the
current pass. Filling the pool prevents creation. The CPU tests
also seed both coordinate fractions independently.

## Checks

All seven `test_x3_climb_capsule_wait` tests pass with the private
recording, image, observations and the unassisted trace selected
by `XSHARP_TEST_X3_CATFISH_CLIMB_TRACE`. The audit links 538 body
records and 386 speaker records. It checks 924 coordinate pairs,
923 phases, draw flags and queues, and 921 script images, timers
and flags. Hidden speech frames retain their own script state.

All 15,451 occupied records now link uniquely. The full trace has
97,573 equal actor measurements, zero different and 4,602
unavailable. All 1,364 player positions, speeds, camera positions,
images, timers, task and charge counters remain equal. The saved
lists have 8,430 equal pairs and 2,964 unavailable. This does not
validate final rasterization or the acquisition after the recording.

The focused C# controls passed 230/230. The larger run passed
1,190/1,190 including X2 and X3 capsules, the camera event
loader, lifts, the shared slot allocator, X3 task admission,
Frost Shield, the arm and armor followers.
