# X1 fortress, armor carry after capture

The [capture gate](x1-fortress-armor.md) could correctly enter action
$16, but the next dispatch returned before advancing it. [Five
neighboring controls](../../XSharp.Tests/X1FortressCarryTests.cs)
exercise both directions and the bypass at the left of the room.

## Action $16

[The original route test](../../tools/parity/test_x1_armor_carry.py)
uses USA X1 1.0 at $83:EC91..EE50 with a flat floor. The player is
already ready for capture and the room has already cleared the initial
dialogue. Each visit records the action, substep, two full positions,
two speeds, pose, delay, direction, queue, hold, countdown, player
integer coordinates, requested player action, attachment and partner
signal. [The controller test](../../XSharp.Tests/X1FortressCarryRouteTests.cs)
compares these fields over six uninterrupted sequences.

| Initial player X | Initial armor X | First lift visit | Partner signal |
|---:|---:|---:|---:|
| 2735 | 2863 or 2864 | Bypassed | 62 |
| 2736 | 2864 | 182 | 367 |
| 2816 | 2864 | 128 | 367 |
| 2831 or 2832 | 2864 | 122 | 367 |

The normal path waits 120 visits, then walks until the target at X + 32
is in the half-open interval from −8 through +7 relative to the armor.
Equality selects positive speed on entry. The lift changes the queue
before the first attachment. The animation flags supply the offsets to
$83:EECE. An integer attachment leaves the player's fractions intact.
The carry tests X before moving, so the first drop pose still takes a
horizontal step. The return preserves the armor fraction as it aligns
to X = 2864 and takes one last full step. After 60 waiting visits the
armor signals its partner and remains allocated until the separate
response arrives.

These controls exercise the action with supplied player readiness and
terrain. They do not cover the preceding hit, the player's concurrent
movement controller, admission and scheduling of the other actors,
or the composed image.
