# Player armor and Neon Jump coverage

This audit compares the XSharp sources, test assertions and retained evidence. The startup and replay additions below were also exercised in a muted Release host. A controller trace checks the fields sampled during that interval. A host test checks integration under its fixture conditions. The [whole-scene reference registry](../parity/verified-movies.json) has no entries at this review.

## Highest priority

The ordinary **X3 helmet** has two outstanding functions. The [source ranges](../../tools/parity/extract_armor_source.py#L92) and [investigation notes](active-armor-followups.md#L460) distinguish them.

1. The stage-entry map resource gate at `00:A223` checks the helmet, checkpoint zero, a clear `1FE1/02` flag and a nonzero stage with a nonzero table entry. The retained table admits indices 1 through 7. Test both boundaries and the resource requests `98` then `CE` before inferring stage coverage.
2. The stage-select indicator at `03:84B1` uses actor `0DD8`, refreshes resources on selection changes and cycles collectible status at 16-update intervals. It needs its own selection and inventory tests.

I found neither controller in the runtime nor a dedicated regression for either. The [existing roadmap](player-armors.md#L233) already calls out the scanner. The helmet chip's recovery tests exercise a separate function.

## Coverage by part

| Part | Implemented behavior and regression evidence | Remaining boundary |
| --- | --- | --- |
| X1 helmet | [Head contact](../../XSharp/Engine/Entities/PlayerArmorTerrain.cs) breaks eligible terrain, holds motion and requests shake. [Terrain tests](../../XSharp.Tests/ArmorTerrainTests.cs) check placement, velocity and pose. [Debris tests](../../XSharp.Tests/X1TerrainDebrisTests.cs) compare motion, animation and RNG. | The isolated allocation checks do not establish competition with every native small actor or recycled slot fractions. |
| X1 body | [Damage policy](../../XSharp/Engine/Players/ArmorProfile.cs) halves positive integer damage, rounding up. [Rounding cases](../../XSharp.Tests/ArmorEquipmentTests.cs#L235) distinguish the three bodies. [Body swaps](../../XSharp.Tests/PlayerBodyBarrierIntegrationTests.cs#L45) clear an X3 barrier. | The rounding table calls the damage helper. Add a real incoming odd-damage hit with an X1 body on another base profile and assert HP and recovery. |
| X1 arms | [Charge dispatch](../../XSharp/Engine/Entities/PlayerX1BusterCharge.cs), [wave motion](../../XSharp.Tests/PlayerX1ArmFiringTests.cs) and [muzzle contact](../../XSharp.Tests/X1ArmMuzzleTests.cs) cover release, child order and repeated close hits. | The [Gun Volt comparison](../parity/x1-gunvolt/README.md) distinguishes five native approaches from the narrower automated contact and origin checks. Full approach timing and follow-up shots need an encounter replay. |
| X1 legs | [Profile rules](../../XSharp/Engine/Players/PlayerProfile.cs#L83) and [equipment tests](../../XSharp.Tests/ArmorEquipmentTests.cs) distinguish strict X1 boots from mixed boots. [Wall kicks](../../XSharp.Tests/ArmorTerrainTests.cs#L279) check the foot probe. [Command tests](../../XSharp.Tests/CommandDashTests.cs) cover reservation and removal. | The foot-probe matrix exercises X1 and X2 physics. Add the X3 base profile with X1 boots and foreign-boot controls. |
| X2 helmet | [Item Tracer](../../XSharp/Engine/NativeItemTracer.cs) gates the cursor on equipment. [Recorded scanner tests](../../XSharp.Tests/X2ItemTracerTests.cs) cover target selection and visibility. [Sponge smoke](../../tests/XSharp.LevelSmoke/X2ItemTracerSmoke.cs) checks one cursor, restore, removal and unchanged energy. | The [recorded comparison](../parity/x2-item-tracer/README.md) covers a specific marker sequence. Multi-marker activation order across stages remains open. |
| X2 body | [Damage policy](../../XSharp/Engine/Players/ArmorProfile.cs) subtracts one, with a second reduction when the intermediate value reaches five. [Giga Crush](../../XSharp/Engine/NativeGigaCrush.cs) has [resource and hit tests](../../XSharp.Tests/PlayerGigaCrushTests.cs), [attack traces](../../XSharp.Tests/X2GigaCrushTests.cs) and [window checks](../../XSharp.Tests/X2GigaWindowTests.cs). | [Giga layer selection](../../XSharp/Engine/PlayerArmorGraphics.cs#L60) only draws X2 parts. The [pose test](../../XSharp.Tests/ArmorGraphicsTests.cs#L33) covers full X2 and empty equipment. Add a mixed loadout to pin the fallback. |
| X2 arms | [Charge selection](../../XSharp/Engine/Entities/PlayerBusterCharge.cs), [two stocked shots](../../XSharp.Tests/PlayerX2ArmFiringTests.cs), [purple satellites](../../XSharp.Tests/X2ArmBusterTests.cs) and [wall shots](../../XSharp.Tests/PlayerWallArmFiringTests.cs) have dedicated checks. | [Pose evidence](../parity/player-armor-poses.md) leaves helmet, body and boot overlays on firing images 95 through 98 on authored fallback art. |
| X2 legs | [Air-dash control](../../XSharp/Engine/Players/ArmorAirDashControl.cs) separates stored vertical speed from motion. [Traces and player tests](../../XSharp.Tests/ArmorAirDashTests.cs) cover release, recovery and the dash-jump latch. | Add a submerged dash-to-shot reference with recovery, input, pose and stored velocity. The current launch windows do not exercise this combination. |
| X3 helmet | [Recovery](../../XSharp/Engine/Entities/PlayerHelmetRecovery.cs) requires the chip. [Clock tests](../../XSharp.Tests/X3HelmetRecoveryTests.cs) and [player tests](../../XSharp.Tests/PlayerHelmetRecoveryTests.cs) check idle healing, reserves, interruption, pause and restore. | The ordinary helmet's two missing functions are described above. |
| X3 body | [Barrier logic](../../XSharp/Engine/Players/X3BodyBarrierControl.cs) distinguishes pending, normal and enhanced protection. [Trace tests](../../XSharp.Tests/X3BodyBarrierTests.cs) and [integration tests](../../XSharp.Tests/PlayerBodyBarrierIntegrationTests.cs) cover damage, allocation, effect motion, swaps and snapshots. | [Host allocation](../../XSharp/Engine/Entities/PlayerBodyBarrier.cs) uses the global entity count. Native effect-pool contention at hurt recovery needs separate verification. |
| X3 arms | [Arm firing](../../XSharp/Engine/Entities/PlayerArmFiring.cs) has [orb and fusion traces](../../XSharp.Tests/X3ArmOrbTests.cs). The [Hyper Charge chip](../../XSharp/Engine/Entities/PlayerX3HyperCharge.cs) has [resource and equipment tests](../../XSharp.Tests/PlayerHyperChargeTests.cs) and [dash tests](../../XSharp.Tests/X3HyperChargeDashTests.cs). | [Wall-shot tests](../../XSharp.Tests/PlayerWallArmFiringTests.cs) check both games, but the captured wall sequence is X2. Add an X3 wall reference for both stocks. |
| X3 legs | [Air-dash adapter](../../XSharp/Engine/Entities/PlayerArmorDash.cs) and [tests](../../XSharp.Tests/ArmorAirDashTests.cs#L84) cover both axes, chip reuse, consumption before obstruction and reset on support. | The [upward pose test](../../XSharp.Tests/ArmorGraphicsTests.cs#L162) explicitly rejects a native hybrid pose with an X2 body. Check the final rendered fallback independently of movement. |

## Shared equipment and progression

The [loadout](../../XSharp/Engine/PlayerArmor.cs) preserves per-slot sources and chip flags. [Ladder tests](../../XSharp.Tests/ArmorLadderSpeedTests.cs) exercise mixed arms and legs. [Weapon cost tests](../../XSharp.Tests/NativeWeaponEnergyTests.cs) separate matching X2/X3 helmet-plus-body base discounts from helmet-only extra charge discounts. [Capsule ownership](../../XSharp.Tests/ArmorCapsulePersistenceTests.cs) survives ordinary swaps. [Explicit console removal](../../XSharp.Tests/ConsolePersistenceTests.cs#L163) also clears the slot's acquisition records, including the enhanced-boot toggle case.

The older [unfinished capsule list](player-armors.md#L233) predates the [X1](../../XSharp.Tests/X1CapsuleWorldTests.cs), [X2](../../XSharp.Tests/X2CapsuleWorldTests.cs) and [X3](../../XSharp.Tests/X3CapsuleWorldTests.cs) world tests and the [Hyper Chip host evidence](../parity/x3-hyper-chip.md). Keep native room scheduling and rendered-frame comparison separate from those functional checks.

## Neon Jump settings

All five [registered options](../../XSharp/Engine/Console/NeonJumpSettings.cs) default to `1`, require administrator write access, affect simulation and persist across maps. Each accepts `XSHARP_CVAR_` followed by its uppercase name. [Option tests](../../XSharp.Tests/NeonJumpOptionTests.cs#L150) check the metadata, environment import, independent selection and console state round-trip.

| Setting | Behavior checked |
| --- | --- |
| `sv_x2_neon_jump` | [Release](../../XSharp.Tests/PlayerArmFiringTests.cs) and [second-stock press](../../XSharp.Tests/StoredArmDashTests.cs) cover incoming dash phases, support loss and held-shot controls. |
| `sv_x3_neon_jump_horizontal` | [Arm release](../../XSharp.Tests/NeonJumpOptionTests.cs#L180) and [Hyper Charge](../../XSharp.Tests/X3HyperChargeDashTests.cs) check enabled and disabled impulse, including X2 boots. |
| `sv_x3_neon_jump_up` | The same tests check upward direction, retained action state and Hyper Charge during dash or recovery. |
| `sv_x3_saber_neon_horizontal` | [Saber option cases](../../XSharp.Tests/NeonJumpOptionTests.cs#L209) keep the slash active with the ordinary arm gate disabled. |
| `sv_x3_saber_neon_up` | [Saber action](../../XSharp/Engine/Entities/PlayerSaber.cs) uses its own saved direction. [Saber trace tests](../../XSharp.Tests/PlayerSaberNeonTests.cs) span both axes, dash and recovery, and input offsets from −2 through +4. |

The [six Moth and Catfish windows](../parity/x23-movies/neons.csv) contain 213 samples, including six initial states and seven repeats. The [player test](../../XSharp.Tests/NeonJumpOptionTests.cs#L23) initializes the dash and stocks, then checks 200 updates with position, stored velocity, action and active firing script clocks. [Trace scope](../parity/x23-movies/README.md#neon-jump-launch) excludes autonomous entry into the dash.

The [Sandbox integration test](../../tests/XSharp.LevelSmoke/SandboxProfileSwitchSmoke.cs) exercises all five [Neon Jump switches](../physics/neon-jump-options.md) across the X3 to X1 to X3 map route and explicit profile changes. It records two inputs with an upward Neon option change at tick 1. After inverting all five values, playback must restore the original values from the snapshot, preserve them on tick 0 and apply the change on tick 1.

[SaberNeonSmoke](../../tests/XSharp.LevelSmoke/SaberNeonSmoke.cs) records eight native XSharp movies with the ordinary arm and saber gates opposed on both axes. For each axis and weapon, it tests the impulse with the gate enabled and disabled and requires an actual weapon emission. It inverts the switches before playback and compares the initial state and all 18 updates, including player motion, animation frame, dash, firing and slash state, camera, options and emitted weapons. The scenario uses prepared free flight with terrain collision disabled. It checks recording fidelity within one build. Native timing remains covered separately by the trace tests.

The [console restore cases](../../XSharp.Tests/WeaponChargeSwitchingTests.cs) cover all three buster families when a previous console value disagrees with the loaded inventory. Reapplying an absent Z-Saber preserves the restored charge. Removing an equipped saber still cancels it.

## Regression runner

The [startup checks](../../tools/Test-Regressions.ps1#L247) and [Sandbox map switch](../../tools/Test-Regressions.ps1#L312) are conditional on host availability. [Startup binding tests](../../XSharp.Tests/PlayerHealthSettingsTests.cs#L22) cover slot precedence. [ArmorAbilityStartupSmoke](../../tests/XSharp.LevelSmoke/ArmorAbilityStartupSmoke.cs) starts a mixed loadout with Spin Wheel and each of Item Tracer, Giga Crush and Hyper Charge selected via `XSHARP_ARMOR_ABILITY`. It checks initial energy, standalone inventory and removal and re-equipment of the required part. Two more launches reject ordinary X3 arms for Hyper Charge and simultaneous `XSHARP_WEAPON` selection before applying any weapon grant.

The [regression runner](../../tools/Test-Regressions.ps1) invokes the following [LevelSmoke scenarios](../../tests/XSharp.LevelSmoke/Program.cs) when the host and packaged game assets are available. Check the individual phase results in `phases.json` for each run. The X3 capsule contact scenario uses Sponge's floor and ceiling to exercise both sides of the same capsule with X2 physics.

| Switch | Hosted assertion |
| --- | --- |
| [`--x1-armor-terrain`](../../tests/XSharp.LevelSmoke/X1ArmorTerrainSmoke.cs) | Imported breakable terrain and a player jump into it |
| [`--x2-item-tracer`](../../tests/XSharp.LevelSmoke/X2ItemTracerSmoke.cs) | Sponge target, explicit switch, restored cursor lifetime and helmet removal |
| [`--capsule-solid-contacts`](../../tests/XSharp.LevelSmoke/X3CapsuleContactSmoke.cs) | Side contact, wall jump, ceiling collision and restore |
| [`--x2-giga-crush`](../../tests/XSharp.LevelSmoke/X2GigaCrushSmoke.cs) | Attack and window state with prepared assets |
| [`--x3-helmet-recovery`](../../tests/XSharp.LevelSmoke/X3HelmetRecoverySmoke.cs) | First heal after 308 updates and the visible flash |
| [`--x3-hyper-charge`](../../tests/XSharp.LevelSmoke/X3HyperChargeSmoke.cs) | Energy debits, activation, projectiles and restored continuation |
