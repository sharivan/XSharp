# P04 · Sea Canthller's first movement follows projectile setup

The first position difference in the two-part control occurs on
display **509**. The three turret shots occupy their slots on 508.
The cartridge initializes them on 509 and moves them on 510.
In the compiled controller pass, completing their spawns on 509 also
lets them move that turn. All three are 511/256 pixel too high.

The [comparison](../../../tools/parity/test_x2_sea_linked_managed.py)
uses the private b278f85d build, which excludes
`X3GravityWellLightTests.cs` because of CS0103.
The two [observed intervals](p04-sea-bubble.md) supply 588 samples
from 218 through 805, including setup on 218 and 449 subsequent
player admissions. This is a selected actor test. It does not
reproduce the whole game's scheduling or rendering.

## A controlled change to the first visit

Both passes call `CompleteGameplaySpawns` before the selected
actors' `PreThink`, `DispatchRemainingActors` and `PostThink`.
Both order the actors by their controller priorities. The second
pass omits just the freshly completed shots from those three actor
calls for one admitted turn. Their spawn handlers still run.

Positions in the table are in 1/256 pixel units. Velocities use
positive Y down. A held display advances neither pass.

| Display | Slot and field | Cartridge | Compiled pass | Hold fresh shots |
| ---: | --- | --- | --- | --- |
| 508 | `$1318` X / Y | 97280 / 302336 | 97280 / 302336 | 97280 / 302336 |
| 509 | `$1318` Y / vertical speed | 302336 / 0 | 301825 / −511 | 302336 / 0 |
| 538 | `$1318` and `$1358` | Flying | Pending removal | Flying |
| 540 | Live volley count | 3 | 1 | 3 |
| 542 | Live volley count | 1 | 1 | 1 |
| 705 | `$1318` X / Y | 129503 / 303027 | 129618 / 303000 | 129503 / 303027 |
| 705 | `$1318` velocity | 123 / −31 | 0 / −27 | 123 / −31 |
| 804 | `$1358` X / Y | 119228 / 297891 | 119228 / 297380 | 119228 / 297891 |

The [turret initializer](../native-code/x2/x2-pool-fa37-13.md)
returns at `$03:DE08` without a movement step.
The [bubble initializer](../native-code/x2/x2-pool-fa37-12.md)
copies the linked velocity and returns at `$01:D0C4`. Its first
integration on **707** gives the position already seen on **705**
in the compiled pass. A projectile's first active visit is therefore
a useful place to check the order of initialization and movement.

Across all 588 displays the latch, body command, part positions,
HP, flags and timers agree in both passes. Only the live volley
count differs on 540 and the held display 541. The compiled pass
produces 460 flying position differences. The control agrees on
all 468 initialized shot positions, including the four samples
pending removal. The surviving `$1398` projectile continues steering
during this comparison.

Two field-level differences remain even with the controlled delay.

* At 703–704 the pending bubble still exposes the launcher's
  fractions (168, 61) in the engine. Native allocation retains
  (223, 179) in `$1318`. At 802–803 the pending `$1358` exposes
  (0, 0) before setup applies (188, 163). These four samples
  precede the respective spawn callbacks.
* At 804–805 the initialized `$1358` still holds the previous
  projectile's velocity (166, −482) in WRAM. Setup leaves both
  words alone. Managed initialization gives (0, 0). The comparison
  ends before the first moving visit of that new shot.

## Scope and reproduction

The test follows the part setup in `SeaCanthllerLinkedTests.cs`
and uses the stage 03 foreground from the matching level package.
It supplies the body motion, camera, player coordinates and external
orders. Parts 6 and 2 own the latch, clocks, slot allocation and
volley releases. Only the two child origins are seeded from display
218. No shot positions, lifetimes, steer timers, velocities or
release times are imported. The body command is supplied before
the actors on 432, 508, 509, 713, 802 and 804. The external
searchlight updates it after the actors on 431 and 711. Player
contact is outside this control. The synthetic one-turn hold
establishes a timing sensitivity in this build. A live field run
is still needed to determine the first discrepancy in a complete
engine playback.

Set `XSHARP_TEST_B2_BUILD` to the private b278f85d Release/net9.0
test output built with `X3GravityWellLightTests.cs` excluded for
CS0103. Set `XSHARP_TEST_SEA_TIMING` and `XSHARP_TEST_SEA_BUBBLE`
as in [the continuation instructions](p04-sea-bubble.md). The test
checks assembly symbols, the selected sources and the stage package.

```sh
python -B -m unittest discover -s tools/parity -p test_x2_sea_linked_managed.py
```

## Motion words during allocation

After the historical host run, an additional CPU control in
[`test_x2_sea_attacks.py`](../../../tools/parity/test_x2_sea_attacks.py)
sent the turret and delayed bubble requests through `$03:90C5`, with
positive and negative values installed in vacant projectile records.
Both allocators set the leading word to `0001` and assign the ID,
leaving `+$1A..+$1D` unwritten. These words are observable even while
the projectile awaits its first dispatch. In the paired captures the
bubble slot `$1318` still contains (−173, 479) on displays 703 and 704.
The second turret slot `$1358` contains (166, 482) on displays 802 and
803. These pairs use native positive-up vertical speed in 1/256 pixel
units. These samples precede the setup dispatches at `$01:D0C4`
and `$03:DE08` where the projectile-specific rules take effect.
