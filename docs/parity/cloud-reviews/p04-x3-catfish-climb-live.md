# X3 climb, active lists through the capsule

The [capsule run](p04-x3-catfish-capsule-slots.md) leaves 2,964
pairs without a usable index in saved RAM. The live check reads
the six lists just before $03:8EB3 consumes them.

Of fourteen interruption points, eight hold both task and logic
counters. The other six occur inside $00:B7xx. The worker resumes
and a new actor sweep still completes in that display. Treating
every vector as a hold desynchronized the list stream at 530.
The check now uses the two observed counters to select the active
pass. The CPU iterator independently requires the same display
and a single pack. A repeated display keeps its actor checks and
adds no new live pair.

The private suite `test_x3_climb_actor_slots` makes one pass over
the unassisted trace and CPU replay. It freezes results at 236,
320 and the last recorded display. The earlier two limits passed
10/10 on the prior trace. The expanded suite passed 11/11.
A damaged fifth JSON line raised a decode error after the initial
observation and three CPU yields. The generator closed immediately.

The initial eleven records and all 15,440 subsequent records
match. All 2,728 armor pending bits agree. Across 1,355 active
passes the 5,034 entries give 10,790 matching comparable pairs,
no duplicate slots, no inversions and no missing live indices.

The [camera submission fix](p04-x3-camera-queues.md) retains all
10,787 earlier pairs. Three pairs become comparable on display 374.
The live prefix is $0B48, $1318, $1358 in group 2. $02:D6B3 appends
each Caterkiller shot before $04:EE2E sets mode 4. $02:D937 releases
both slots on the following visit. On 374 both shots precede X
($09D8), and $1318 precedes $1358. The active-list test checks these
three results individually and retains the previous count separately.

The saved-list comparison remains separate. Neither comparison
establishes pixel parity.
