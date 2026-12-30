# X2 · Sole Solar descent after lethal damage

The [support and attachment checks](x2-sole-solar-platform.md) end at
the falling stem. The new [defeat tests](../../../XSharp.Tests/X2SoleSolarDefeatTests.cs)
also check the body, the former charge slot, the small effects and the
item bank. Before this change a lethal contact retired the main actor
immediately and invoked the generic effect and drop on that visit.

## Reference and timing

The [source control](../../../tools/parity/test_x2_solar_descent.py)
admits stage 02 enemies $1A with parameters 2 and 0 from the event
table. A charged buster reaches row 3 at $06:F4CB for eight points.
The following numbers identify the visits in that experiment. The
controller uses relative phases and bank availability.

| Visit | Original handler | Observable effect |
| --- | --- | --- |
| 154 | $07:AE94 | The lethal hit cancels the head request. The stem and charge still advance and submit. The main record remains occupied. |
| 155 | $07:B225 | The charge retires and the stem selects pose 44. The parent retains the old charge address. |
| 156 | $07:B247 | The actor requests five fragments, then command $23 and a separate explosion. Neither position has descended. |
| 157–219 | $07:B29C, $07:B357 | The body and stem descend one pixel per visit. The old charge address receives the body's integer coordinates before the effect bank advances. |
| 220 | $07:B2A8, $08:DFF5 | The body takes the last step, releases the stem at $07:B2AC, releases the charge slot at $07:B2B6 and rolls the drop at its final position while the body still owns its record. The last coordinate copy to the old charge address is skipped. |

A separate $00:D859 check distinguishes the draw requests from bytes
left in the queue after the prior visit. The charge advances from frame
38 to 39 on the lethal visit, while the head cursor stops. On the next
visit only the stem remains, on frame 44.

Each admitted fragment uses a small record ($1818, stride 32). The
seeker requests selectors $B3 down to $AF and the beam requests $B2
down to $AE. Each record retains its fractional bytes and clears its
old $0C word. Assembly $15 uses frames 46, 45, 48, 49, 50 and 47 in
ascending selector order. Two velocity draws per admitted fragment
occur in the late pass. Zero to five fragments take seed $0D37 to
$0D37, $76D4, $2C64, $917A, $1C4A or $FD9B. A sixth vacancy admits
the explosion without another draw.

In the normal free-bank case the first fragment reuses $1838. Its
first two post-motion Y coordinates are 883 + 176/256 and 885 + 144/256
for the seeker at (904,888). At 219 it is at (906,957 + 128/256).
Replacing the occupant changes the target of the next write. The
address is resolved at use time. A zero pointer, an empty slot or a
record without a managed owner cannot target another entity.

## Release and limits

Additional controlled CPU runs with the same two placements left
the pickup bank empty, occupied its first record, or filled all 16
records. Starting the release with $FFFE produces $FFFD once in all
three cases. Large ammo occupies $1518 or $1548 in the first two
cases and cannot spawn in the third. The new Y word is 952 or 904,
one higher than the preceding value. Retained fractions belong to the
pickup slot. The low-byte thresholds are 220 and 244 for small and
large ammo. Values below 220 consume a draw without an item.

The managed tests use translated geometry, a silent channel fixture,
the X2 buster profile, both firing modes, an unrestricted allocation
control and a named snapshot restored mid-descent. The older generic
retirement still removes both attachments immediately when an external
caller cancels a live actor. An ordinary camera departure with positive
HP follows a separate source branch and is outside these checks.
The source runs exercise the actor routines. They do not establish
full-stage input, transfer scheduling, scanline priority, pixel output
or long-term compatibility of earlier saves.
