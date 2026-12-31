# B167 · Admission of a streamed Earth Commander and its rotor

The [original collision study](b167-x3-bomb.md) remains valid. Three
of the 39 Parasitic Bomb checks regressed after the streamed rotor
started waiting through its allocation and initialization visits.
A close shot still captured the body. Its next attack missed the rotor
in the isolated fixture. Both orders with two bodies missed as well.

## CPU check

The [US X3 control](../../../tools/parity/test_x3_b167_bomb.py) runs
the original projectile and enemy dispatches. The following timeline
uses player-relative coordinates and a shot fired left on visit 1.
The body is admitted at (−14,−4). Submission is bit 0 of +$0E.

| Visit | Body | Rotor | Contact |
| ---: | --- | --- | --- |
| 2 | Initializes at y = −4 | Allocated after its sweep, +$01 = 0 | Neither submitted |
| 3 | Submitted at y = −5 | Initializes with 12 HP, follows body | None |
| 4 | Held at y = −6 | First submission at y = −6 | Column 8 captures the body |
| 5 | Held, 5 HP | Defeated | Column 30 deals 15 to the rotor |
| 7 | Held | Slot released | None |
| 10 | Slot released | Absent | None |

The control with x = −55 captures the rotor on visit 7 and hits the
body on visit 8. Two overlapping bodies were checked in both allocation
orders. The last captive supplies the origin for both rotor hits.

## Host check

The packaged stage fired the selected weapon and received one controlled
camera event at the muzzle. Before the test change it already matched
the close case through visit 10. The host initializes the rotor's health
during allocation, one visit earlier than the native slot. Its first
submission and first eligible contact still occur at visits 4 and 5.

The isolated fixture used to enumerate rotors before calling the body's
spawn hook. The rotor missed its hidden first visit. In the stage,
`CompleteGameplaySpawns` drains the children created by that hook before
the actor sweep. The fixture now activates both parts before advancing
the weapon, rotors and bodies. The production dispatch is unchanged.
The original damage, capture order and retirement assertions remain.
A separate packaged check runs the same admission without manual visits.

Reproduce with the private X3 source by running
`python -B tools/parity/test_x3_b167_bomb.py` and the
`ParasiticBomb` filter in XSharp.Tests.
