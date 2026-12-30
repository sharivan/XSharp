# X2 opening trail and the bike handoff

The [trail and follower listing](../native-code/x2/x2-shared-03eb84.md)
connects the [player's action $5A](../native-code/x2/x2-pool-f653-0a.md)
and [bike ID $14](../native-code/x2/x2-pool-f653-14.md)
to [Cannon Driver](../native-code/x2/x2-actor-cannon-driver.md).
The three writes at the publication boundary and all 617 sampled enemy
records agree with the retained captures under the setup below.

## Order within one visit

Visits start at one on the first stage-zero gameplay dispatch after Ready.
Coordinates in the table are decimal. The two bike children are small
ID $10 records with action $08. The periodic trail uses action $0A.

| Visit | Player and enemy pass | Small-object pass |
| ---: | --- | --- |
| 2 | Set phase two and reserve the pair of ID $14 records. | Both initializers clear $1F53. The bike is at (668,659). |
| 4 | Move to X 680, then create the first trail in $18B8 at (648,666). | Initialize the trail without moving it or sending it to the display queue. |
| 9 | Phase two continues. | After five moves the trail reaches X 675.5. Submit the first negative marker. |
| 10 | No new trail on this tick. | Clear the old header, action and display words. |
| 12 | Reuse $18B8 at integer X 696. | The slot still has its half-pixel fraction. |
| 456 | Phase four emits before moving to X 3392. | Equality at $0D40 creates followers $1918 and $1938. |
| 457 | Move to X 3398 because entry X still equals $0D40. | The followers copy the integer coordinates and keep their own fractions. |
| 458 | Enter phase $0C. | The bike still follows the player. |
| 528 | Move to (3748,658). | Detach at the second inclusive threshold. |
| 529 | Enter phase six. | Move the bike twelve pixels. |
| 555 | Cannon Driver still reads zero. | The 27th detached step leaves X 4072. |
| 556 | The enemy reads zero again. | At X 4072 write four to $1F53. Move once more. The followers end at X 4084.5 and 4084. |
| 557 | The enemy reads four and advances its step from two to four. | The bike clears before the two followers test its header. Both clear. |
| 558 | The enemy starts its jump. | The three released slots now hold ID $2B. |
| 572 | Floor contact starts the independent 120-visit player wait. | ID $0A initializes in $1C38 at (4064,624). |
| 605 | The player is still waiting. | First advance of the landing effect after 32 complete waiting visits. |
| 692 | Reset the player's action and phase. | The landing effect remains active. |
| 734–735 | Normal player updates. | Submit the terminal marker, then retire on the next visit. |

All 132 periodic trail births succeeded, four visits apart through 528.
The signed horizontal step is the player's stored speed minus 128 subpixels.
The 660 moves leave Y untouched. The allocator reused fractions on both axes.
Of 132 starting pairs, 49 were (0,0), 46 were (128,0), 19 were (0,240)
and 18 were (128,240), measured in 1/256 pixel units.

The checks also force a full pool, one available bike follower, a restricted
pass during the terminal marker, a different owner ID and competition for
the last slot before landing. The owner check accepts a nonzero header word
with matching ID even if the activation byte alone is zero. The restricted
pass can resubmit a positive slot while its script remains stopped.

## Capture comparison

Run `python -B tools/parity/test_x2_intro_effects.py` in XSharp with
`XSHARP_TEST_ROM_X2` pointing at the headerless X2 USA image, SHA-1
`637079014421563283cded6aeaa0604597b2e33c`. The study started at XSharp
`b92b4c05`. The test loads the [foreground](../native-layouts/README.md),
supplies a zero checkpoint and stage, sets the initial generator to $634B
and uses the task waits, port fixtures and presentation queue completion
from the rematch probe. Queue completion is also supplied on Ready visits.
The [crossing at X 3584](../native-code/x2/x2-event-15.md) requests set one.
After visit 496 the test supplies two bytes from the isolated
[object task](../native-object-programs/x2.md), $7F:8207 = 0 and $7F:8307 = $29.
These are the resource inputs read by the enemy initializer at visit 548.

The first two [scene writes](../../enemies/native/captures/cannon-driver-intro-scene-publisher.csv)
at frame 1177 align with visit 2. The same offset of 1175 is used throughout
the comparison. From visit 202, the fixture sets the player's invulnerability
timer to 60 each visit, following `MMX2_CannonDriver_IntroCapture.lua`.
It holds Y on observation indices at least 700 with remainder 0–44 modulo 70.
The probe reaches the last [actor sample](../../enemies/native/captures/cannon-driver-intro-actors.csv)
on visit 1163 and verifies release on 1164. All 617 rows match across the
slot, states, fixed-point coordinates, speed words, gravity, HP, timers,
animation, attributes, logic count and scene byte. The 440
[enemy input rows](../../enemies/native/captures/cannon-driver-intro-contexts.csv)
also match. At frame 1731 the enemy samples zero before the publication of four.

## XSharp scope

`X2IntroBikeSignal.Advance` and `CannonDriverBikeSignalTests` keep X 4072 at
release. That is the correct position at the write to $1F53. The CPU then
takes another step, which matters for the two followers. The managed signal
does not model that step or allocate the followers. This source comparison
does not measure XSharp's output. The CPU experiment also leaves interrupt
timing, asynchronous resource completion, visibility and all other entities
outside the comparison. It cannot certify a complete scene.
