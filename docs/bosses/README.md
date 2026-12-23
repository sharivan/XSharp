# Boss implementation status

The [X1](X1.md), [X2](X2.md) and [X3](X3.md) inventories record the starting
point at `8421a792`. Each entry identifies the available encounter evidence,
the code or resources found in the checkout and the remaining work. Counts
refer to the scopes in each inventory. A variant, a separate form and a
miniboss may be listed separately. The [X1 Intro](../parity/x1-intro/handoff.md)
remains paused. See the [ordinary enemy review](../enemies/native/review/index.md)
for the preceding controller work.

[December 19 progress and validation](../development/goal-status-2026-12-19.md)
summarizes the integrated fights and the [Gravity Beetle handoff](review/gravity-beetle/README.md).

## Host integration

The LevelSandbox and its level smoke tests now share
[`SandboxContent.CreateModules`](../../XSharp.LevelSandbox/SandboxContent.cs).
It includes all three optional boss modules. The standalone Penguin demo
keeps its X1 content list. `SandboxContentTests` exercises both values of
the native player animation option and checks the module IDs and existing
Aclanda setting.

[Storm Eagle](encounters/X1-StormEagle.md) uses type 2 event `20` in X1/05 and X1/10.
The optional X1 module supplies the room and combat actors to both packages.

[Overdrive Ostrich](review/X2-OverdriveOstrich.md) now uses the optional X2
module on stages 07 and 12. Its two packaged-map regressions complement
the controller tests. [Flame Stag](review/flame-stag/README.md) uses the
same module for the stage 04 room. [Wire Sponge](review/wire-sponge/README.md)
uses the stage 02 door and its linked entry hook. [Morph Moth](review/morph-moth/README.md)
enters through the stage 01 door and changes form in the same arena.
[Bubble Crab](review/bubble-crab/README.md) runs in the stage 03 room with a moving waterline.
[Magna Centipede](review/magna-centipede/README.md) uses the stage 05 door.
[Crystal Snail](review/crystal-snail/README.md) uses stage 06 and its second door.
[Wheel Gator](review/wheel-gator/README.md) uses the stage 08 door and a separate arena event.
[Blast Hornet](encounters/X3-BlastHornet.md) on stage
01, [Blizzard Buffalo](encounters/X3-BlizzardBuffalo.md) on stage 02,
[Gravity Beetle](review/gravity-beetle/README.md) on stage 03,
[Toxic Seahorse](review/toxic-seahorse/README.md) on stage 04,
[Volt Catfish](review/volt-catfish/README.md) on stage 05,
[Crush Crawfish](review/crush-crawfish/README.md) on stage 06,
[Tunnel Rhino](review/tunnel-rhino/README.md) on stage 07 and
[Neon Tiger](review/neon-tiger/README.md) on stage 08 use the optional
X3 module with packaged checkpoint tests.

### Playable encounter inventory

| Game | Integrated stage or fortress fights | Other encounters with gameplay code |
| --- | --- | --- |
| [X1](X1.md) | Chill Penguin (08 and [10](encounters/X1-PenguinRematch.md)), [Storm Eagle](review/X1-StormEagle.md) (05 and 10), [Sting Chameleon](review/X1-StingChameleon.md) (02 and 11), [Launch Octopus](review/X1-LaunchOctopus.md) (01 and 11), [Flame Mammoth](review/flame-mammoth/README.md) (04 and 11), [Armored Armadillo](review/armored-armadillo/README.md) (03 and 11), [Spark Mandrill](review/spark-mandrill/README.md) (06 and 11), [Boomer Kuwanger](review/boomer-kuwanger/README.md) (07 and 09), Bosspider, [Rangda Bangda](encounters/X1-Rangda.md) | Bee Blader (miniboss) and the scripted Vile encounter in the Intro. First-form Sigma has incomplete combat. |
| [X2](X2.md) | Morph Moth (01), Wire Sponge (02), Bubble Crab (03), Flame Stag (04), Magna Centipede (05), Crystal Snail (06), Overdrive Ostrich (including stage 12), Wheel Gator (08) | Pararoid S-38, Sea Canthller and Chop Register use the enemy module. |
| [X3](X3.md) | Blast Hornet, Blizzard Buffalo, Gravity Beetle, Toxic Seahorse, Volt Catfish, Crush Crawfish, Tunnel Rhino, Neon Tiger, [Godkarmachine](encounters/X3-Godkarmachine.md), [Press Disposer](encounters/X3-PressDisposer.md), [Vile Mk-II](encounters/X3-VileMkII.md), [Volt Kurageil](encounters/X3-VoltKurageil.md) | Stage 12 rematch routing remains open. |

These 30 integrated fights count each opponent once. All 24 stage Mavericks now have
a Sandbox encounter, including the 23-controller batch below. The other six fights cover
two X1 fortress bosses and both routes of Doppler I and Doppler II. This count measures encounter availability. Full-scene
parity requires separate evidence for every frame.
The table describes coverage in the Sandbox. The single-stage demo retains
its own content scope. Each inventory details missing actions or presentation
work. See the [Intro handoff](../parity/x1-intro/handoff.md) for the separate
Vile route. The [X3 stage 09 fight](encounters/X3-VileFortress.md)
includes the Kangaroo, ejection and passage to the escape corridor.
[X3 fortress transporters](../levels/native-stage-variants.md) support entry and return.
The X3 [escape countdown](../levels/native-stage-variants.md#fortress-countdown) starts in the corridor. The X1 fortress encounter with Vile remains open.

A module can be loaded while its registry is empty. Activation also requires the level and door
handoff, presentation, collisions, child entities, audio, and defeat or
cleanup path. Check save and restore during the encounter. Register a
movie as verified only when the [regression requirements](../development/regression-testing.md)
hold for the whole scene.

## Controller coverage

The room notes link source addresses to stage events, rematches, damage
responses, projectiles and missing host services. The notes are static
findings and implementation guidance. A mapped event does not establish
that the encounter is available to play. See the packaged tests above
for the integrated encounters.

The 23 bodies below are in the optional boss projects. The first column
links to the evidence and remaining work for each. The tests drive the
controllers with explicit inputs for the room, terrain and other services.
They do not exercise a complete encounter. Chill Penguin already has
a separate implementation and is outside this batch.

| Source review | Examples of covered logic | Implementation | Regression |
| --- | --- | --- | --- |
| [X1 Armored Armadillo](review/X1-ArmoredArmadillo.md) · [Room](encounters/X1-ArmoredArmadillo.md) | Rolling, ricochet, guard, shock and armor loss | [Code](../../XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs) | [Tests](../../XSharp.Tests/X1ArmoredArmadilloControlTests.cs) |
| [X1 Boomer Kuwanger](review/X1-BoomerKuwanger.md) · [Room](encounters/X1-BoomerKuwanger.md) | Rush, teleport, capture and boomerang return | [Code](../../XSharp.Bosses.X1/Controllers/BoomerKuwangerControl.cs) | [Tests](../../XSharp.Tests/X1BoomerKuwangerControlTests.cs) |
| [X1 Flame Mammoth](review/X1-FlameMammoth.md) · [Room](encounters/X1-FlameMammoth.md) | Belt reversal, jump, oil, burst and trunk damage | [Code](../../XSharp.Bosses.X1/Controllers/FlameMammothControl.cs) | [Tests](../../XSharp.Tests/X1FlameMammothControlTests.cs) |
| [X1 Launch Octopus](review/X1-LaunchOctopus.md) · [Room](encounters/X1-LaunchOctopus.md) | Attack selection, capture, arm loss and whirlpool | [Code](../../XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs) | [Tests](../../XSharp.Tests/X1LaunchOctopusControlTests.cs) |
| [X1 Spark Mandrill](review/X1-SparkMandrill.md) · [Room](encounters/X1-SparkMandrill.md) | Climb, charge, freeze and discharge | [Code](../../XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs) | [Tests](../../XSharp.Tests/X1SparkMandrillControlTests.cs) |
| [X1 Sting Chameleon](review/X1-StingChameleon.md) · [Room](encounters/X1-StingChameleon.md) | Movement, combat markers, projectiles and hit responses | [Code](../../XSharp.Bosses.X1/Controllers/StingChameleonControl.cs) | [Tests](../../XSharp.Tests/X1StingChameleonControlTests.cs) |
| [X1 Storm Eagle](review/X1-StormEagle.md) · [Room](encounters/X1-StormEagle.md) | Room allocation, wind, dive, tornado and egg release | [Code](../../XSharp.Bosses.X1/Controllers/StormEagleControl.cs) | [Tests](../../XSharp.Tests/X1StormEagleControlTests.cs) |
| [X2 Bubble Crab](review/X2-BubbleCrab.md) · [Room](encounters/X2-BubbleCrab.md) | Barrier, motion and attack selection | [Code](../../XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs) | [Tests](../../XSharp.Tests/X2BubbleCrabControlTests.cs) |
| [X2 Crystal Snail](review/X2-CrystalSnail.md) · [Room](encounters/X2-CrystalSnail.md) | Shell recovery, combat and slowdown requests | [Code](../../XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs) | [Tests](../../XSharp.Tests/X2CrystalSnailControlTests.cs) |
| [X2 Flame Stag](review/X2-FlameStag.md) · [Room](encounters/X2-FlameStag.md) | Attack choices, capture, damage response and defeat | [Code](../../XSharp.Bosses.X2/Controllers/FlameStagControl.cs) | [Tests](../../XSharp.Tests/X2FlameStagControlTests.cs) |
| [X2 Magna Centipede](review/X2-MagnaCentipede.md) · [Room](encounters/X2-MagnaCentipede.md) | Teleport, tail, capture and throw | [Code](../../XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs) | [Tests](../../XSharp.Tests/X2MagnaCentipedeControlTests.cs) |
| [X2 Morph Moth](review/X2-MorphMoth.md) · [Room](encounters/X2-MorphMoth.md) | Cocoon transition, flight, dive and beam | [Code](../../XSharp.Bosses.X2/Controllers/MorphMothControl.cs) | [Tests](../../XSharp.Tests/X2MorphMothControlTests.cs) |
| [X2 Overdrive Ostrich](review/X2-OverdriveOstrich.md) | Run, jump, volleys and Crystal Hunter recoil | [Code](../../XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs) | [Tests](../../XSharp.Tests/X2OverdriveOstrichControlTests.cs) |
| [X2 Wheel Gator](review/X2-WheelGator.md) · [Room](encounters/X2-WheelGator.md) | Dive, capture, guard, drill, counter and arena waves | [Code](../../XSharp.Bosses.X2/Controllers/WheelGatorControl.cs) | [Tests](../../XSharp.Tests/X2WheelGatorControlTests.cs) |
| [X2 Wire Sponge](review/X2-WireSponge.md) · [Room](encounters/X2-WireSponge.md) | Range decisions, jump, hook, guard, seeds and charge | [Code](../../XSharp.Bosses.X2/Controllers/WireSpongeControl.cs) | [Tests](../../XSharp.Tests/X2WireSpongeControlTests.cs) |
| [X3 Blast Hornet](review/X3-BlastHornet.md) · [Room](encounters/X3-BlastHornet.md) | Stage 01, dive, volley, tracker, bees, Gravity Well and defeat | [Code](../../XSharp.Bosses.X3/Controllers/BlastHornetControl.cs) | [Tests](../../XSharp.Tests/X3BlastHornetControlTests.cs) |
| [X3 Blizzard Buffalo](review/X3-BlizzardBuffalo.md) · [Room](encounters/X3-BlizzardBuffalo.md) | Rush, grab, volleys, beam and interruptions | [Code](../../XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs) | [Tests](../../XSharp.Tests/X3BlizzardBuffaloControlTests.cs) |
| [X3 Crush Crawfish](review/X3-CrushCrawfish.md) · [Room](encounters/X3-CrushCrawfish.md) | Descent, dash, capture, escape, claw and shots | [Code](../../XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs) | [Tests](../../XSharp.Tests/X3CrushCrawfishControlTests.cs) |
| [X3 Gravity Beetle](review/X3-GravityBeetle.md) · [Room](encounters/X3-GravityBeetle.md) | Jump, landing decisions, rush and throws | [Code](../../XSharp.Bosses.X3/Controllers/GravityBeetleControl.cs) | [Tests](../../XSharp.Tests/X3GravityBeetleControlTests.cs) |
| [X3 Neon Tiger](review/X3-NeonTiger.md) · [Room](encounters/X3-NeonTiger.md) | Guard, charge, recoil, beams and claws | [Code](../../XSharp.Bosses.X3/Controllers/NeonTigerControl.cs) | [Tests](../../XSharp.Tests/X3NeonTigerControlTests.cs) |
| [X3 Toxic Seahorse](review/X3-ToxicSeahorse.md) · [Room](encounters/X3-ToxicSeahorse.md) | Jumps, shots, liquid form and hit responses | [Code](../../XSharp.Bosses.X3/Controllers/ToxicSeahorseControl.cs) | [Tests](../../XSharp.Tests/X3ToxicSeahorseControlTests.cs) |
| [X3 Tunnel Rhino](review/X3-TunnelRhino.md) · [Room](encounters/X3-TunnelRhino.md) | Charge, brake and drill patterns | [Code](../../XSharp.Bosses.X3/Controllers/TunnelRhinoControl.cs) | [Tests](../../XSharp.Tests/X3TunnelRhinoControlTests.cs) |
| [X3 Volt Catfish](review/X3-VoltCatfish.md) · [Room](encounters/X3-VoltCatfish.md) | Jump, pulse, charge and rush | [Code](../../XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs) | [Tests](../../XSharp.Tests/X3VoltCatfishControlTests.cs) |

### Save continuity

[BossSnapshot](../../XSharp.Tests/BossSnapshot.cs) uses the engine serializer,
a separate reader and a trailing marker. It checks both the positional and
named formats. Controller tests and the additional
[X1](../../XSharp.Tests/X1BossSnapshotTests.cs) and
[X3](../../XSharp.Tests/X3BossSnapshotTests.cs) cases cover all 23 bodies.
The cases include mid-attack restoration. The host still has to restore
random state, child slots and ownership. A body waiting for a child to
return cannot recover that child from a counter alone.

Run the focused tests from the repository root with the local source
fixtures described in the regression guide. The filter also includes other
controllers and the existing host and content checks.

```powershell
dotnet test XSharp.Tests -c Release --filter "FullyQualifiedName~ControlTests|FullyQualifiedName~BossSnapshotTests|FullyQualifiedName~SandboxContentTests|FullyQualifiedName~EnemyContentRegistryTests|FullyQualifiedName~BossMusicTests"
```
