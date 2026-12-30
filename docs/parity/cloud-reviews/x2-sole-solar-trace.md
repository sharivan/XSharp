# X2 · Sole Solar movie diagnostics

The enemy bank identifies the $1A body. Its stem and charge are two
distinct $10 effects. A selector by itself cannot tell them apart.
The [trace](../../../XSharp.Enemies.X2/Enemies/Functional/SoleSolar.MovieTrace.cs)
reports the live indices from the body. The reader resolves those
indices against unique owners of the effect bank. An inactive owner,
the body itself, a duplicate, a missing reference, a foreign selector
or the wrong attachment role cannot establish a match. After the
[lethal visit](x2-sole-solar-descent.md) the charge pointer can remain
valid even when the slot is free or has a new occupant. The pointer
does not confer ownership on the body.

The movie reader records the animation entry, remaining ticks, flags,
pose, facing, requested visibility and coordinates of each member.
It distinguishes charge and stem by the active $15 cursor after the
subtype byte has been consumed. The body also exposes its routine and
the choice of salvo or beam. The six debris selectors $AE–B3 use
the first fragment dispatcher ($2B). Older traces with no link
description retain their previous set of measured fields.

## Independent actor controls

A controlled comparison used three records at the end of every
visit, including initialization. The head becomes drawable on the
first main update. The stem becomes drawable one visit later. The old
engine requested the head on initialization. Both ordinary and
slot-limited controls failed that check. The first closing-volley
entry at $2F:B1AA lasts one tick. Entry $B1AD is already current on
the visit that initiates closing. The two entries share frame 16.

| Event | Input to the experiment | Visits | Records | Compared values | Differences |
| --- | --- | ---: | ---: | ---: | ---: |
| 10 | Lethal contact | 0–219 | 660 | 5,228 | 0 |
| 11 | Lethal contact | 0–219 | 660 | 5,228 | 0 |
| 11 | No shot from X | 0–419 | 1,260 | 9,844 | 0 |
| 10 | No shot from X | 0–419 | 1,260 | 9,500 | 148 |

The comparison counts occupancy at $0D18, $1818 and $1838 even for
an empty record. For active pairs it also compares dispatch, integer
coordinates as one pair, draw request, facing and the four animation
values, plus routine and salvo selection on the body. It translates
the actor setup to the managed fixture. In the lethal trials it
supplies the measured loss of eight HP before the main enemy visit.
The [separate weapon control](../../../XSharp.Tests/X2SoleSolarDefeatTests.cs)
uses a real semi-charged and a fully charged X2 buster.

The isolated comparison advances the body and the late effect bank.
It holds projectile records without simulating their full lifetime.
In the last row the first difference is the missing $02 explosion
from a seeker at $1838 on visits 241–262. The five-child limit then
shortens the following salvo. From 379 the head differs in 10 flag,
40 duration, 41 cursor and 27 pose values. Occupancy differs again
on 412–419. The other three records of results cannot establish
projectile parity. See the [flight controls](../native-solar-flight/README.md).

The [managed tests](../../../XSharp.Tests/X2SoleSolarTraceTests.cs) and
[reader tests](../../../tools/parity/test_movie_scene_solar_x2.py)
check these projections independently. The CPU record comparison
does not measure the visual result, OBJ saturation, layer order, full
scene state, player response or camera movement. It supplies no
additional full-movie pass.
