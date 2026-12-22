# Enemy controller reviews

The 103 actor reviews below cover actors and variants from all three games. The conversion ledger tracks reviews outside the historical inventory in `AdditionalControllerReviews`. Each link leads to the source evidence, test scope and remaining gaps. Some reviews confirm existing behavior or explain why a placement stays idle. The checks do not establish full gameplay parity.

X1 Intro work remains paused. The index covers the existing actor notes only.

## Placement and save compatibility

The X1 importer separates the Armor Soldier's initial armor from its live
occupant state. Dodge Blaster receives its initial facing, Flamer separates
carrier following from segment identity, and Ray Field receives a pattern,
charge delay flag and special event flag. Ball De Voux receives an entry
mode. Mad Pecker passes a launch speed to Creeper. After the Sine Faller
variant is selected, the ground controller needs no placement byte.

`X1PlacementTests` checks named and positional records, preservation of
explicit options, child launch choices and placement resets. The migration
tests for Slide Cannon, Mole Borer, Planty and Rolling Gabyoall simulate
missing fields in a named record. [X2 placement notes](X2-SemanticPlacement.md)
describe the equivalent import and recovery rules. X3 tests cover both
Trapper and Notor Banger and named records for eight former idle variants.
These tests do not certify every historical whole-stage snapshot. Unversioned
positional records with incompatible field layouts, missing linked actors
and mid-encounter conversions remain separate risks.

## X1 (32)

| Actor | Behavior reviewed | Main limits |
| --- | --- | --- |
| [Amenhopper](X1-Amenhopper.md) | Shots check the previous draw before contact with X or weapons. | Slot order and external damage. |
| [ArmorSoldier](X1-ArmorSoldier.md) | Alert range, jump direction and armor theft during a leap. | Stage collision timing. |
| [ArmorSoldierPilot](X1-ArmorSoldierPilot.md) | Foot gunner aim, integer muzzle position, firing and recovery. | Full projectile pools and hit ordering. |
| [BattonBone](X1-BattonBone.md) | Closed-body weapon contact before retirement. | Lethal drops and camera streaming. |
| [BattonM501](X1-BattonM501.md) | Wake distance, flight entry and vertical return. | Ceiling contact and the life reward versus drop row 6. |
| [Compressor](X1-Compressor.md) | Trigger distance, column push and underside contact on descent. | Crush flags and exact player displacement. |
| [CragMan](X1-CragMan.md) | Throw range, launch point and loss of floor support. | Moving platforms and landing effects. |
| [Creeper](X1-Creeper.md) | Existing parent-controlled release and first airborne animation loop. | Parent scheduling and terrain contact. |
| [DeathRogumerCannon](X1-DeathRogumerCannon.md) | Shot visibility checks after initialization, movement and contact. | Slot timing, smoke and debris. |
| [DodgeBlaster](X1-DodgeBlaster.md) | Vertical range, equal-row direction and 16-tick dodge. | Player firing signal and wall collision. |
| [FlamePillar](X1-FlamePillar.md) | Return height, retained fractions and speed during the repeat delay. | Warnings, debris and campaign flags. |
| [Flamer](X1-Flamer.md) | Unsigned attack range and timing of the first flame link. | Stage reachability and slot scheduling. |
| [GroundSineFaller](X1-GroundSineFaller.md) | Camera-relative pursuit and escape at the anchor limits. | The host supplies the anchor. Emitter timing is unverified. |
| [Gulpfer](X1-Gulpfer.md) | Facing and outward turns while carrying X. | Player update order and stage reachability. |
| [Hotarion](X1-Hotarion.md) | Light contraction and sound requests on retirement. | Light composition, scheduling and mixing. |
| [Iworm](X1-Iworm.md) | Emergence immunity, launch direction and airborne reset. | Crawling, terrain and weapon contact. |
| [LadderYadder](X1-LadderYadder.md) | Facing, position and hit response when changing sides. | Entry into the extension branches during normal climbing is unknown. |
| [LiftCannon](X1-LiftCannon.md) | Coordinates copied to the gun, shaft, shots and smoke. | Reused slot fractions and player pushout. |
| [MadPecker](X1-MadPecker.md) | Retry delay, population check and Creeper release marker. | Slot pressure and destruction order. |
| [MetalWing](X1-MetalWing.md) | Entry conditions, cart interaction and two bursts. | Task ordering and weapon damage. |
| [Missile](X1-Missile.md) | Weapon damage, lethal transition and first explosion pair. | Live collision order and variant 05 visuals. |
| [MoleBorer](X1-MoleBorer.md) | Wake logic, walking, drilling, falls and 180-update breakup. | Vertical tremor, effect scheduling and offscreen lifetime. |
| [Planty](X1-Planty.md) | Hidden and exposed hitboxes, launch marker and return to hiding. | Child movement, slot pressure and debris. |
| [RayField](X1-RayField.md) | Eight growth updates and 49 contact checks before expiration. | Exact contact edges and special event spawning. |
| [RayTrap](X1-RayTrap.md) | Body size, shot centering and impact velocity. | Retirement and player contact order. |
| [RollingGabyoall](X1-RollingGabyoall.md) | Direction choice, transitions, contact boxes and shot response. | Weapon damage and collision ordering. |
| [Scrap](X1-Scrap.md) | Idle. The proposed event 32 association was rejected. | Placement, art and behavior remain unidentified. |
| [ScrapRobo](X1-ScrapRobo.md) | Idle. Event 32 does not establish an independent robot. | Placement, patrol, beam and pile spawning are unverified. |
| [SeaAttacker](X1-SeaAttacker.md) | Body and emitter retirement at spawn, fatal-hit state reset. | Slot scheduling and palette timing. |
| [SkyClaw](X1-SkyClaw.md) | Blast contact before animation advance and end marker. | Player immunity and capture release order. |
| [SlideCannon](X1-SlideCannon.md) | Paired platform, slide timing and alternating laser stops. | External owner, pool pressure and drops. |
| [SlideCannonBase](X1-SlideCannonBase.md) | Solid platform patrol, flashing, reversal and survival after gun loss. | Owner validity, rider timing and pushout. |

## X2 (34)

See [placement and Tubamail routing](X2-SemanticPlacement.md) for the import rules shared by Barite Laser, Morgun, Gas Pipe and Tubamail S.

| Actor | Behavior reviewed | Main limits |
| --- | --- | --- |
| [BariteLaser](X2-BariteLaser.md) | Beam growth, muzzle direction and 59 flight displacements. | Probe 8201-U attachment and collision order. |
| [BarrierAttacker](X2-BarrierAttacker.md) | Patrol, breakable field, rear core and shield recovery. | Crystal Hunter, fragments and drop selection. |
| [BarWaying](X2-BarWaying.md) | Surface patrol, sentry, linked tip and latch timing. | Slopes, tip damage and destruction effects. |
| [Beetron](X2-Beetron.md) | Vertical tracking, charge acceleration and wall rebound. | Linked actors, special terrain and encounter transitions. |
| [Blecker](X2-Blecker.md) | [Spotlight alarm](X2-BleckerSpotlight.md), fall, aimed fire and 12-pixel shot box. | Platform push, light graphics and scheduling. |
| [CannonDriver](X2-CannonDriver.md) | Opening bike signal, launch, impact, heavy shot and delayed blast. | Full bike sequence and global slot order are unverified. |
| [ChopRegister](X2-ChopRegister.md) | Arena entrance, three attacks, blade contact and defeat countdown. | Cx4 projection, locks and cleared-stage substitution. |
| [CrashRoader](X2-CrashRoader.md) | Charge, obstacle leap, reversal, recovery and fragments. | Wheel dust, slot contention and death timing. |
| [CroakerHopper](X2-CroakerHopper.md) | Mobile and stationary choices, companion toss and three-shot volley. | Weather input, companion damage and projectile allocation. |
| [DiskBoy08](X2-DiskBoy08.md) | Throw sound before allocation and tracking of an outstanding disk. | Pool exhaustion and actual sound playback. |
| [Fishern](X2-Fishern.md) | Placement shift, swim strokes, depth probes and turns. | Terrain resolution and global timer. |
| [GarakutaRobot](X2-GarakutaRobot.md) | Weapon responses across damaged and repaired layers. | Reflection order, terrain and drops. |
| [GasPipe](X2-GasPipe.md) | Fire and gas hitbox changes at ignition and closing markers. | Morgun overlap order and offscreen behavior. |
| [HangedReploid](X2-HangedReploid.md) | Torso impact, explosion and fragment requests. | Intact-body death, extra debris and drops. |
| [Installer](X2-Installer.md) | Ten block routes, locking and transfer of remaining health. | Solid sprites approximate map changes. Crushing and debris are unresolved. |
| [JellySeeker](X2-JellySeeker.md) | Continuous swim animation and discharge exit. | Companion, combat and death effects. |
| [MechaArm](X2-MechaArm.md) | Five-link approach, grip, carry and release of X. | Alternate targets and sequential teardown. |
| [Morgun](X2-Morgun.md) | Walking acceleration, integer aiming and the first two releases. | Later shots, terrain order and culling. |
| [PararoidR5](X2-PararoidR5.md) | Jump direction, detached hop collision box and wall interruption. | Native wall probes, weapon reaction and player overlap. |
| [PararoidS38](X2-PararoidS38.md) | Both openings, scrap contact, armor damage and defeat. | The level fixture uses checkpoint 1 and covers only the two arenas. |
| [PararoidV1](X2-PararoidV1.md) | Turn direction, arc boundaries and carry-sensitive attack range. | Caller carry on some phases, damage and drops. |
| [Refleczer](X2-Refleczer.md) | Emitter contact box, integer beam placement and terrain box. | Engine sweeps, trails and removal timing. |
| [RideroidG](X2-RideroidG.md) | Boarding, stranded pilot fire, mounted movement and fist attacks. | Empty armor stays idle. Vehicle creation and knockback are unresolved. |
| [Rightod](X2-Rightod.md) | Weather-driven opening, charge changes and periodic steering. | Applied weather, lightning receiver and population count. |
| [RoadRider](X2-RoadRider.md) | Rear entry, driving, slope limits and wall destruction. | Boost inputs, slope transitions and debris. |
| [Sabottein](X2-Sabottein.md) | Planting, weather transitions, growth and retracting hitboxes. | Applied weather, unusual terrain and population count. |
| [Scrambler](X2-Scrambler.md) | Admission limit, oscillation, dive, contact spin and drift. | Damage detection, fragments and slot retirement. |
| [SeaCanthller](X2-SeaCanthller.md) | Exit freezes part attacks, damage and animation and resets the searchlight. | Broken-part debris and color restoration. |
| [SkyFarmer](X2-SkyFarmer.md) | Capsule carrying, flight transitions and seed release. | Damage, falling carrier and weather suppression. |
| [Slidame](X2-Slidame.md) | Exit gate while waiting, approaching and arriving at the anchor. | Singleton behavior, attachment rendering and pool order. |
| [SoleSolar](X2-SoleSolar.md) | Light-dependent charging, retraction, beam and homing burst. | Beam presentation, terrain and projectile contacts. |
| [Tiranos](X2-Tiranos.md) | Ground patrol, ledge checks, targeting turns and single-shot launch. | Special terrain, secondary effects and weapon responses. |
| [TubamailS](X2-TubamailS.md) | Ascending and descending routes, height tests and acceleration limits. | Population count, failed allocations and death timing. |
| [WeatherSeed](X2-WeatherSeed.md) | Capsule release, fall, floor probes and weather-dependent hatching. | Host weather, population approximation and failure effects. |

## X3 (37)

| Actor | Behavior reviewed | Main limits |
| --- | --- | --- |
| [Atareeter](X3-Atareeter.md) | Five stage 8 placements, jaw, terrain, effects, receiver 04 and defeat. | Linked weapon response and exact rendering. |
| [Blady](X3-Blady.md) | Receiver 06, grounded deployment, dust, wall probes, defeat effects and drops. | Linked attack, special surfaces and final rendering. |
| [CarryArm](X3-CarryArm.md) | Stage 01 arena, payloads, capsule requests, camera and input release. | Other placements require explicit binding. Ride timing and effects are unverified. |
| [Caterkiller](X3-Caterkiller.md) | Wall patrol, dive, twin charges, contact order, stun and defeat timing. | Linked attack, terrain, hit visuals and helper ordering. |
| [Crablaster](X3-Crablaster.md) | Discharge turns, limited projectile slots, sound count, contact suppression and ring tracking. | Original captures of later turns and allocation failure. |
| [DrillWaying](X3-DrillWaying.md) | Hub contact and weapon priority, shaft support, drilling, vibration, effects and no-drop collapse. | Nine verified shaft boxes. Other weapon reactions, draw priority and replay remain open. |
| [DrimoleW](X3-DrimoleW.md) | Patrol, separate drill bounds, lob impact, slots, debris, drops, wall impact and flying chips in X3/07. | PPU timing and full-scene comparison. |
| [EarthCommander](X3-EarthCommander.md) | Flight, rotor loss, ground pursuit, independent receiver 03 checks, spark boxes and staged defeat. | Terrain, attack linkage and failed rotor allocation. |
| [Escanail](X3-Escanail.md) | Shell loss, stun, fragments, rider transfer in X3/11 and X3/14 and direct release. | X3/14 reachability, linked weapons and rendering. |
| [GansekiCarrier](X3-GansekiCarrier.md) | Patrol, gun, cargo, exhaust, damage, fragments, drops and X3/00 dive through replacement. | Reused slot order, terrain and PPU comparison. |
| [HellCrusher](X3-HellCrusher.md) | X3/07 room entry, wall, drills, mobile base, damage and defeat. | Arm links, track graphics, simultaneous hits and movie validation. |
| [RollingRock](X3-RollingRock.md) | X3/07 release, terrain, resistance, effects, rolling, ledge falls and expiration. | Missing spin images, slot reuse and original movie validation. |
| [HangingRock](X3-HangingRock.md) | Triad Thunder field, two supports, projectile, landing patches and fragments on X3/07. | Falling pose, impact submission and synchronized movie. |
| [GansekiMine](X3-GansekiMine.md) | Held, thrown and placed mines, terrain, receiver, drops, smoke, debris and shake in X3/10. | Carrier order, allocation, hidden replacement motion and complete movie comparison. |
| [HammaHamma](X3-HammaHamma.md) | Guard wake, paired throws, chain movement, projectile and effect slots, ordered recalls and stage 06 entrance. | Flat entrance terrain, detached links and alternate defeat. |
| [Hangerter](X3-Hangerter.md) | Chimera suspension, retreat and unlock, linked health, receiver 02, debris and explosion. | Linked scene orchestration, audio commands and contextual graphics loads. |
| [HeadGunner](X3-HeadGunner.md) | Alternating shots, ordered receivers, projectile slots, smoke, debris and drops. | Special weapon links, slopes and simultaneous contacts. |
| [HeadGunnerCustomer](X3-HeadGunnerCustomer.md) | Steering shots, three-round volley, mortar smoke, ceiling contact and drops. | Live timing and simultaneous contacts. |
| [Helit](X3-Helit.md) | Approaches, reloads, missile slots, receiver 03, drill recovery, defeat timing and effects. | Terrain snapping, linked weapon responses and final pixels. |
| [Hotareeca](X3-Hotareeca.md) | Stage 04 entrance, terrain, contact order, volleys, receiver 1A and staged defeat. | Helper 1E, palette effects, room restoration and live timing. |
| [IceDeVoux](X3-IceDeVoux.md) | Hanging pieces, fall, bounce, impact debris, shell and core timing, contact, defeat and spike bursts. | Captured pose composition, special terrain and simultaneous hits. |
| [IwanDeVoux](X3-IwanDeVoux.md) | Stage variant, proximity shake, both falls, debris and shared shell and core poses. | Captured animation timing and child lifetimes. |
| [MetaCapsule](X3-MetaCapsule.md) | Mount, damage rows, spark split and wall turns, debris and drops. | Weapon link 84, event bits and special terrain. |
| [MineTortoise](X3-MineTortoise.md) | Steering, two damage rows, mine release, terrain, drops and debris on 04 and 11. | Splash artwork, dynamic water and full replay. |
| [MudPourer](X3-MudPourer.md) | Warning effects, floor probes, carry, spread and reset on 07. | Mounted contact, concurrent owners and full replay. |
| [NotorBanger](X3-NotorBanger.md) | Object-set retention, aim, jump, terrain, cannon, smoke, ordered collisions, damage, debris and drops. | Special weapon links, retained muzzle index across slots and live timing. |
| [SnowRider](X3-SnowRider.md) | Mounted patrol, trail, damage, slot transfer, projectile limits, terrain, freeze and fragments. | Playable Zero anchor and special terrain. |
| [SnowRiderPilot](X3-SnowRiderPilot.md) | Ejection, shared slot, damage, landing, tracking, firing under slot pressure, contact, retirement and fragments. | Terrain edges and full-scene timing remain unverified. |
| [Tombort](X3-Tombort.md) | Hover, flight, linked wings, rider transfer, volley, weapon reactions, falling parts and drops. | Shared shot count, special terrain, effect ordering and whole-scene replay. |
| [Trapper](X3-Trapper.md) | Body, scanner, beam contacts and flash timing in Catfish. | Shared effect slot order, final pixels and additional player damage cases. |
| [Victoroid](X3-Victoroid.md) | Facing, alternating arms, contact and weapon boxes, defeat and drops. | Terrain, special weapon modes and live timing remain open. |
| [VictoroidCustomer](X3-VictoroidCustomer.md) | Grenade sequence, receiver 0D, upper shots and timed armor destruction. | Airborne detection is approximate. Palette changes and melee timing remain open. |
| [WalkBlaster](X3-WalkBlaster.md) | Gait, crouch receivers, dust, projectile slots, blinking, retirement and drops. | Inferred player shot count, special weapons and rendered pixels. |
| [WallCancer](X3-WallCancer.md) | Wall crawl, raw charge, volleys, first ricochet, damage, drops and exit timing. | Special weapon links, slope impacts and visual synchronization. |
| [WallShock](X3-WallShock.md) | Aim, patrol, pose loop, draw window, post-motion contact on foot or in Chimera and proximity retirement. | Simultaneous attackers, rendered output and live synchronization. |
| [WildTank](X3-WildTank.md) | Emergence, patrol, volley, two-axis shell contact, slopes, planting, repeated damage and retirement on 08. | Conveyors, slope bases, response 84 and palette timing. |
| [WindTurbine](X3-WindTurbine.md) | Buffalo housing, gust timing, lift, receiver 02, fragments, slot limits, terrain and snow shutdown. | Pixel parity and competing effects in full scenes. |
