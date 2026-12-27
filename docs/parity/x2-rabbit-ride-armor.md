# X2 Rabbit Ride Armor control

[The controller](../../XSharp.Objects.X2/RabbitRideArmorControl.cs) models the
player vehicle at `$0CC8` in X2 USA. [Rideroid G](native-code/x2/x2-actor-rideroid-g.md)
owns the enemy pilot. The host supplies held keys, new edges, previous floor,
ceiling and side contacts, and the simulation clock. A control step may change
the stored velocity without requesting motion. Integrate only `MovementX` and
`MovementY` on `MoveThisFrame`. Values are in 1/256 pixels, positive right and down.

## Action order

| Decision | Reviewed behavior |
| --- | --- |
| [Boarding and exit](native-code/x2/x2-shared-038128.md) | Test overlap after the supported idle callback has armed the open sensor. The exit chord queues release for the next action visit. The occupied terrain shape persists until the first idle update after settling. Launch X with zero horizontal velocity and upward speed `$0553`. The separate horizontal steering limit is `$0178` for the ordinary speed class and `$0375` otherwise. |
| [Walk and jump](native-code/x2/x2-shared-03818f.md) | Standing and walking test a change of gait before a jump or punch edge. The first jump movement is `-$0513`. Fall entry supplies forty powered updates. Releasing jump preserves unused hover time. The descent limit applies before gravity. |
| [Dash](native-code/x2/x2-shared-0383c9.md) | The first directional edge arms twelve further visits. A matching tap wins over a simultaneous button dash. The ordinary dash integrates on the zero-to-255 timer transition. A dash punch spends the same timer and can resume without another impulse. |
| [Charge](native-code/x2/x2-shared-038634.md) | The first held sample starts a sixty-update counter independent of an ordinary attack. A charged dash moves at four pixels per update. Release requests sixteen six-pixel steps. Opposition can cancel after displacement. |
| [Hit response](native-code/x2/x2-shared-03807a.md) | A two-point hit saves motion on the first update and moves seven pixels over the next eight. Input resumes before the 121-update contact cooldown expires. |
| [Terminal sequence](native-code/x2/x2-shared-03899a.md) | After recoil, a lethal hit still allows movement. The thirtieth pulse ejects a remaining rider on active update 494. The late countdown reaches zero on 524. The singleton clears on 525. |

[Pose timing](../../XSharp.Objects.X2/RabbitRideArmorControl.Poses.cs) uses
the same selector table at `$2F:D1E0` for sheets `$1E`, `$6A` and `$6B`.
[Selection and advance](native-code/x2/x2-service-08c690.md) are separate
operations. A change of action can leave the previous image visible for one
update. The [four punch constructors](native-code/x2/x2-pool-f90d-19.md)
request a weapon once on entry. A failed allocation leaves motion and the
script running. A charged release from a dash promotes the existing weapon
from `$19` to `$1A` on the extended frames. Damage values 16 and 32 correspond
to receiver row 3. Other receivers can use their own response row.

## Breakup and late explosions

At the end of the warning period, the player vehicle first launches any rider.
If the exit chord was queued one visit earlier, the ordinary exit has already
issued the launch. The breakup retains that request and uses the empty cockpit
position for subsequent bursts. A chord on the breakup visit itself leaves the
pilot seated until the forced exit.
[The first group](native-code/x2/x2-shared-038b11.md) requests sound `$29` and
nine small objects with parameters `$38` through `$40`.
[The tail](native-code/x2/x2-shared-038b7c.md) requests eight more, alternating
`$40` and `$3F`. The enemy pilot's separate `$37` pair is absent here. Each
group stops at its first failed search. Successful entries take two independent
velocity draws, retain slot subpixels and use the supplied velocities through
initialization. Only the first group clears the link word.

The [optional pilot module](../../XSharp.Enemies.X2/Enemies/Functional/RideroidGFragments.cs)
supplies the existing Rideroid G frames. For images 47 through 55, assembly
`$1E` and assembly `$86` point at the same records. The fragments reuse
the shared small-object flight and draw rules. A host missing the pilot
module or either required sequence keeps the single shared explosion.
A full slot pool suppresses visual births while ejection and retirement proceed.

[Late effects](../../XSharp.Objects.X2/RabbitRideArmor.Destruction.cs) test the
inner camera window and the source logic clock. On eligible eighth ticks,
the two spread draws occur before checking for a slot. Every sixteenth tick
adds a sound draw first. The thirtieth late visit requests a centered burst
without the spread, sound selection draw or inner camera check.

[Managed regressions](../../XSharp.Tests/RabbitRideArmorDestructionTests.cs)
cover slot pressure, ejection, launch speeds, motion, animation, retirement
and the fallback. The [CPU probes](../../tools/parity/test_x2_bank03_rabbit_fragments.py)
execute the launch, child and late routines on synthetic slot records.
Actual competing scene allocations, native palette attributes and final pixel
composition remain outside these checks.

## Reproducing the checks

[Control tests](../../XSharp.Tests/X2RabbitRideArmorControlTests.cs) exercise
the transitions with supplied contacts and independently check stored and
requested motion. The [source test](../../XSharp.Tests/X2RabbitRideArmorControlSourceTests.cs)
uses the existing extractor and script interpreter to compare the selected
images, weapon windows, collision records and damage with a local X2 USA image
when `XSHARP_TEST_ROM_X2` is set.

```powershell
dotnet test XSharp.Tests --filter FullyQualifiedName~X2Rabbit
python -B -m unittest discover -s tools/parity -p "test_x2_bank03_rabbit*.py"
```

The original [singleton](../../tools/parity/test_x2_bank03_rabbit.py) and
[attack](../../tools/parity/test_x2_bank03_rabbit_attacks.py) probes use
controlled placements, contacts and inputs. Weapon children are held pending
in the attack samples. These checks leave room for differences in terrain
sweeps, player update order, effect allocation, rendering and receiver-specific
damage. They establish no whole-scene movie result.
