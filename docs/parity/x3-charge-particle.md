# X3 · The charge effect before terrain contact

The twelve small-effect records start at `$0B48` with stride 32. In
the six Catfish streams, only the first holds a charge effect, with
status `$FF` and ID 1. A charged start must preserve the occupied
slot, its fractional bytes, assembly family and current point in the
22-cell script. Climb begins on image 3 of family `$71`. Heart Tank
begins on image 18 of family `$70`.

| Recording | Active observations | Position before correction |
| --- | --- | --- |
| Begin | 22 | 0 |
| Climb | 283 | 16 |
| Heart Tank | 383 | 13 |
| Neons to Heart Tank | 244 | 30 |
| Frost Shield | 1,627 | 10 |
| Tornado Fang | 249 | 1 |

Across 11,455 observations there are 14 births, two inherited effects
and 15 retirements. The survey in `native-x3-catfish-followers` on the
shared research branch traces the 70 position differences to the
earlier copy at `$01:8554..855E`. There are 50 subsequent horizontal
corrections at `$04:C32D`, three downward corrections at `$04:C48B`
and 17 vertical corrections at `$04:C61E`. The fixed armor records
copy X later. Parenting the effect to X would silently apply both the
correction and the player's fractions.

## Owner and local state

The transition from phase two to phase four makes a single request
at `$04:AC0C`. A full bank consumes it. Initializing the effect sets
queue 2, family `$6F` and a one-tick loop. The store to `D+$33` at
`$01:84D0` reaches the following record's `+13`. It does not initialize
the local `+1F`. The managed retained write is confined to a following
vacant row. An active neighbor or a write past the pool still requires
a controller-specific study.

The first family transition occurs at an adjusted sample of `$50`.
An upgraded player can select the third at `$8C`. A stored saber can
clear the local flag at `$C8`. Matching weapons subtract one from the
raw counter, including a wrap at zero. A changed selection uses the raw
counter capped at `$8C`. The surviving path then stores the current
weapon at `+1F`. None of those transitions restarts the script. The
sample and the prior weapon are independent of the palette timer.
The release tests at `$01:84E5` and `$01:8509` check HP, weapon
`$12` and charge phase. A restricted small-effect scan can still
advance this negative-status actor while the player charge clock holds.

## Coverage

The six optional `X3ChargeParticleTests` cases use
`XSHARP_TEST_X3_CAPTURES`. They import the initial row and replay
the effect using the observed player registers and effect visit gate.
The test compares presence at every observation and the family, image,
cursor, selection and sample for all 2,808 occupied rows. It supplies
the player's charge state. It does not prove independently timed
charge initiation, terrain corrections or scene order. The separate
`X3ChargeParticleHostTests` read the two charged starts via
`XSHARP_TEST_MOVIES`. Synthetic tests exercise neighboring thresholds,
slot exhaustion, adjacent record ownership, subpixels and health holds.
The scene comparison reports actor fields separately from queue
ordering, sprite overlap and pixels on Windows.
