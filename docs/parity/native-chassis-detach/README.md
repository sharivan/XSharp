# X2 Pararoid S-38 armor release

[Armor receiver](../native-code/x2/x2-shared-0489e9.md) ·
[Chassis fall](../native-code/x2/x2-shared-048994.md) ·
[Body handoff](../native-code/x2/x2-shared-01c918.md) ·
[CPU fixture](../../../tools/parity/test_x2_pararoid_release.py) ·
[Comparison fixture](../../../tools/parity/native_chassis_detach.py)

In the historical engine the armor starts one countdown at the lethal hit.
In the X2 USA CPU path the hit posts a request to the linked chassis.
Its current action controls when it accepts that request. The table counts
enemy passes from the hit at **t0**. The handoff is the first $01:C918
body visit in the CPU run and the first available free controller in C#.

| Action | Armor HP | Seed | Draw | CPU accepts | CPU posts $0E | CPU handoff | C# handoff | Visits in different modes |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 4 | 10 | 301 | 816 | 122 | 252 | 253 | 225 | 28 |
| 6 | 10 | 305 | 820 | 138 | 268 | 269 | 225 | 44 |
| 14 | 10 | 308 | 823 | 1 | 131 | 132 | 225 | 93 |
| 14 | 11 | 308 | 823 | — | — | — | — | 0 |

Actions 4, 6 and 14 are the short jump, long jump and wait respectively.
The values are decimal. A dash means that the event did not occur in the
286 visits measured. The one-HP survivor after the same debit is a control.
Health agreement alone cannot establish that the free controller starts
at the correct time.

## Conditions and order

- Start at the first arena's first fighting position in
  [the chassis fixture](../../../XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv),
  row 2799. Hold camera (2816,256), player (2890,432), integer body
  (3024,406) and initial chassis (3024,406 + 128/256). The CPU fixture
  uses the original stage terrain, initializes nine children through the
  two chassis calls and stages the selected body fields. It changes the
  seed immediately before the decision on logic tick 190. Both runs use
  the real decision functions and verify the resulting draw and action.
- At tick 191, t0, supply a single ID $02 weapon at (2996,406) in $10D8
  with descriptor $06:B5EA and remove it before t1. The enemy scan
  visits body $0D18, chassis $0D58 and armor $0E58 in that order, with
  other parts interleaved. The CPU uses its actual receiver. It removes
  ten HP and sets bit 0 in the chassis only on lethal contact. The
  subsequent controller needs bit 1 on the same pass to accept it.
- From the accepting pass G, locomotion gives way to the staged part
  requests at G+1, G+60 and G+90. A half-pixel fall starts at G+91.
  The chassis posts $0E to the body at G+130 after its earlier turn.
  The next enemy pass reaches $01:C918 at G+131. The chassis slot
  persists until G+258, the armor until G+259. The longer CPU regression
  checks those trailing events separately where they exceed t285.
- The managed fixture uses the in-memory test host, calls EnableCombat,
  selects the same action in PararoidS38JunkMotion and checks its first
  step. It applies the measured ten-point debit through Sprite.Health,
  so zero invokes the real OnBreak. It advances the armor alone through
  t285. It observes Detached, body invincibility, linked chassis removal
  and creation of PararoidS38Free. It does not simulate managed projectile
  collision, terrain, the rest of the jump or the full engine frame.

## Handoff to engine work

[PararoidS38Armor](../../../XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs)
sets 225 once and suppresses decrement on the destruction frame.
[The level smoke check](../../../tests/XSharp.LevelSmoke/PararoidS38Smoke.cs)
expects this count in its own scenario. Keep its input conditions separate.
For a general controller, preserve the destruction latch until the chassis
accepts it. Keep the body handoff, chassis retirement and center-slot
retirement as distinct events. Validate the action history before changing
any single expected count. These controlled tests do not establish a full
room replay, pixel visibility or equivalence across X1 and X3.

## Reproduction

Run `python -B tools/parity/native_chassis_detach.py` with the pinned X2 USA
image selected by `XSHARP_TEST_ROM_X2`. This replays the CPU against the
recorded .NET observations. Add `--compare-managed` to execute a new .NET
fixture in an isolated build. The [receipt](comparison.json) stores hashes
of the inputs to the historical recording. [Native samples](native.csv)
include the header words, chassis Y in 1/256 pixels and the one-visit
event flags. The [managed samples](managed.csv) have no header and use
`case t seed draw action hp remaining detached invincible bodyHP free junkRemoved` in that order.
