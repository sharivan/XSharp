# P02 / P04. Catfish Gravity Well platform draw order

The [retained deck](../native-x3-gravity-deck/README.md) at `$0D18`
remains offscreen throughout Frost Shield. The camera check still
executes, exposing its selector to the
[live visibility comparison](p02-x3-live-motion.md). Before this change
the XSharp actor returned no queue. The failing package tests reproduced
that omission with the original pool limit enabled and disabled.

## US CPU

On the climb to the armor capsule, all 187 visible observations from
652 through 838 have OBJ priority 2 and selector 6. The pointer at
`$0800` is `$0D18`. The selector comes from `$01:CBC1`.

`test_x3_gravity_deck_order` also follows a controlled charged-field
trip. The test keeps the camera on the platform and isolates the
stack-consuming reaction return. The real `$02:D636` call runs on every
visit. Every entry retained priority 2 and selector 6.

| Caller | State | Visits |
| --- | --- | ---: |
| `$01:CBE7` | Rising, including release | 264 |
| `$01:CC24` | Holding | 60 |
| `$01:CC5A` | Descending and back at rest | 214 |

The same-position control appends a projectile, the platform, a later
enemy and a fragment to one list. It observes `$1318, $0D18, $0D58, $1818`
in insertion order. The earliest OBJ in the list wins an overlap.

## XSharp

The platform now uses the enemy submission index, so an earlier slot
also precedes a surviving higher slot on reuse. The live Frost check
reads the actor's queue directly. The stage tests verify precedence
with both pool modes and the integration test follows all 538 visits.
The focused selection passed 8 Python and 73 Release tests. The charged
trip is a controlled CPU case. The supplied climb shows the stationary
platform only.
