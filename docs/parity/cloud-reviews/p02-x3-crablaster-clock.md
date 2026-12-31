# P02 · Crablaster's first volley and lethal handoff

The [Frost windups](p02-x3-frost-windup.md) left 1,080,728 master clocks
outside the typed checks through 733. Initial control runs could not
identify the opening volley and its late receiver visit. The new
`Crabs` record keeps the native window, animation tick, receiver scan
and terminal pair linked to their existing intervals.

## US X3 CPU

The [actor](../native-code/x3/x3-actor-crablaster.md) decrements +37,
then attempts both allocations when the first timer expires. The first
successful reservation changes the search for the second. Each success
emits one command `$38`. The ceiling bit changes the muzzle selector
and Y offset. The second expiry returns to walking.

| Sample | Additional clocks | Observation |
| --- | ---: | --- |
| 242, 691 | 3,632 | Face left, start volley timer at 48 |
| 243, 692 | 1,290 | First visible tick |
| 289 | 1,290 | Decrement from two to one |
| 290 | 8,666 | Two shots, then lethal Frost Shield contact |
| 719 | 1,290 | Second body still intact |
| 720 | 4,154 | Lethal contact without a shot |

Both positive hits use the left edge of the receiver. Its X radius
is 23. Half of the horizontal overlap offsets the impact to 1930 and
1931 respectively. Y stays at the projectile's 1163. These visits
queue routine four and clear the action. Destruction itself at 291
and 721 remains outside this clock.

`test_x3_crablaster_work` also exercises the high byte of the occupancy
word, a wrapping command cursor, the facing decision at equality and
its neighbours, and a reversed ceiling muzzle. With one free slot at
the end of the pool, sample 290 spends 9,200 clocks. A full pool
takes 7,820 with no command. Audio stayed muted.

## XSharp

`X3CrablasterClockTests` and `X3TaskClockCaptureTests` check 1,002
bodies across the verified Frost export. Stripping only `Crabs`
preserves every field of all 5,541 prior records. Through 733, 79
bodies explain 116,834 clocks and 442 of 721 ordinary sweeps now have
zero residual. The remaining gap is 963,894 clocks. Sample 286
still has 888 unpriced clocks. These checks use measured actor
inputs. The first independent playback difference remains at 734.

The 146 Release checks passed with the previous and extended exports.
The 108 Python checks include four managed Tornado Fang controls with
the same Release build. See the [separate handoff](p04-x3-crablaster-handoff.md)
for the longer weapon comparison.
