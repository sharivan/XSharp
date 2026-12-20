# Counter inputs, limits and delayed replies

The reference is Valve's Source SDK 2013 revision
`3e957b70b167929f120360115d359d1ecb4c1699`. See
[CMathCounter](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L1351-L1646)
and [event delivery](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/cbase.cpp#L946-L955).

## Configuration and events

XSharp accepts the following pairs of property names in a level or through
`AddOutput`. Use one spelling per property. The editor keeps the spelling
already in a project and uses the canonical name for new fields.

| XSharp | Source spelling | Meaning |
| --- | --- | --- |
| InitialValue | startvalue | Value restored on spawn and by Reset |
| MinValue | min | Lower limit |
| MaxValue | max | Upper limit |

The existing XSharp defaults are 0, 0 and 100 respectively. Both limits
set to zero make the range unbounded. A reversed pair is sorted on spawn.
`StartDisabled` prevents arithmetic and assignments until enabled.
`SetHitMin` and `SetHitMax` still update a disabled counter. Crossing the
opposite bound moves it to the new bound and reevaluates the current value.

The raw arithmetic result determines the maximum and minimum contacts,
in that order. Each limit fires once until an ordinary update leaves it.
The clamped result goes to `OutValue` on every ordinary update, including
repeated values. `SetValueNoFire` changes the stored value silently and
leaves both contact flags untouched. The flags survive a save and reset on
a fresh spawn. A zero divisor publishes the current value. XSharp warns
once per lifetime for division by zero and separately for nonfinite data.
A nonfinite update is skipped so later connections remain usable.

## Queries

A disabled counter can answer `GetValue`. For example, a requester can
call `score.GetValue` through an output, then receive the result through
a connection on `score` with output `OnGetValue`, target `!caller` and
input `SetValue`. The value, original requester and activator are captured
at emission. The queue resolves the requester by identity at delivery.
Reusing an entity slot cannot redirect the response. Cancellation uses
the forwarded caller. Fire limits and runtime action ownership stay on
the counter.

The older `OutGetValue` channel still uses the counter as caller. Connect
one channel for each intended response. XSharp retains fractional start
values, the legacy value property, reset and increment/decrement inputs,
and the two changed-from-limit outputs as extensions.

## Regression coverage

`SourceMathCounterTests` covers packaged properties, limits, cancellation,
identity reuse, binary restoration and error handling. The editor self-test
covers an imported spelling, editing and reset. The packaged LevelSmoke
case `X1/08 2 --entity-io` checks a delayed reply and a silent assignment
after hitting the upper bound. It compares 40 updates following a binary
save and 40 more during XSharp BK2 playback, including both counter values,
the target timer, frame, RNG and queue depth. These comparisons measure replay determinism within XSharp.
