# B61 · Body, player and buster contacts

Use the [marker 76 admission](README.md) and the
[original contact listing](../native-code/x2/x2-shared-02b98e.md).
The [CPU cases](../../../tools/parity/test_x2_morgun_contacts.py)
take the other object's integer origin minus the Morgun integer
origin **after movement**. A fresh copy of the same visit is used for
each contact. Player and buster offsets can therefore be tested without
an earlier hurt response or a previous shot removing the actor.

## First change at the two vents

On setup and on visit one, even a centered player and a centered shot
do no damage. Visit one ends with `+$0E = $81`. On visit two the actor
pass clears the high bit, leaving the contact gate open.

| Visit | Body before the action | Tail after the action | Ordinary player at (+16,0) | Normal buster at (+12,0) |
| --- | --- | --- | --- | --- |
| 2 | $C837 | $C882 | Hurt | Fatal hit |
| 3 | $C805 | $C882 | Safe | Miss |
| 37 | $C805 | $C85A | Safe | Miss |
| 38 | $C80F | $C85A | Hurt | Fatal hit |

The tail column applies to surviving controls. All descriptor pointers
are in bank six. Both camera approaches produce this table. Throughout
it the actor faces left. In XSharp `999a448e642383ac27becbd99b747a622864db12`,
`XSharp.Enemies.Common/ContentEnemy.cs:92–100` returns Definition.Hitbox
for both hit and collision bounds. The changing selector in
`XSharp.Enemies.X2/Enemies/Functional/Morgun.cs:301–315` belongs to the
gas check. A fixed body box cannot give both geometric results on visits
two and three with the same offsets. The controls isolate this difference
without assuming a specific XSharp player path or hurt timer.

## Resolve the wall visit

On visit 37 the origin remains (2649,297). Incoming marker `$41` selects
body `$C805`, centered at (-6,+2) with radii (10,11). The program
advances to frame 21 and marker two before player contact. The player
and shot still use the incoming body. At the prior tail center
(-32,+13) both miss. When the body survives, `$02:BC85` publishes
`$C85A` and sets `+$3B` before the two pipes run.

The CPU accepts equality on both axes. Each test moves the candidate
one pixel beyond each edge as a control. Charge refers to a real weapon
slot after its own setup, with its position supplied for the comparison.

| Other descriptor | Inclusive X | Inclusive Y | Result |
| --- | --- | --- | --- |
| Ordinary player $A153 | -22 to 10 | -22 to 28 | One HP |
| Dash $B045 | -22 to 10 | -22 to 16 | One HP |
| Normal shot $B5DA | -20 to 8 | -13 to 17 | Three damage |
| Intermediate $B5DE | -25 to 13 | -23 to 17 | Five damage |
| Full $B68C moving right | -31 to 37 | -27 to 31 | Eight damage |
| Full $B68C moving left | -49 to 19 | -27 to 31 | Eight damage |

## Simultaneous contact

On visit two with both candidates centered at the prior position,
`$02:B98E` reduces player HP from 16 to 15 with the high bit set.
The buster then kills the one-HP actor. A negative result at
`$02:B998` skips tail publication. The body pointer stays at `$C837`,
`+$3B` stays zero, and phase four releases the record next visit.
The shot enters phase six. With a controlled four HP, the same normal
shot leaves one, sends the shot to phase eight and allows publication.

The weapon scan starts at `$10D8`. If the first and ninth slots both
overlap, the first wins. Setting its reaction gate allows the ninth
at `$12D8` to win instead. The matrix also supplies all fourteen packed
selector indexes to left- and right-facing stage markers and checks the
seven possible body records. It does not assume every selector occurs
on a normal walk.
