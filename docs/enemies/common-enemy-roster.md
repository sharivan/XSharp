# Functional common-enemy roster

The current implementation targets usable game content. It does **not** certify
frame-by-frame native equivalence. Original frame geometry/palettes are extracted
from revision-pinned local ROM packets; animation selections, collision boxes,
attack timing, drops and movement are reviewed functional approximations unless
an actor explicitly supplies a translated native controller.

## Architecture

- `XSharp.Enemies.Common`: optional shared movement, aiming and projectile lifecycle.
  Its deterministic `EnemyBrain` has no graphics or audio dependency in its API.
- `XSharp.Enemies.X1`, `.X2`, `.X3`: named actors, game-scoped factories and assets.
  The engine does not reference these projects. Hosts opt into the relevant modules.
- Existing native Scriver/Aclanda controllers and implemented legacy X1 actors stay intact.
  Empty legacy core classes remain compatibility shells; ROM events select the new modules.
- Bosses, minibosses, vehicles without a hostile actor and level infrastructure are separate content.

## Extraction and provenance

Run the standalone C# tool after extracting original packets:

```powershell
dotnet run --project EnemyExtractor -- --packets <packet-root> --recipe docs/enemies/x1-art-recipes.json --output XSharp.Enemies.X1/Assets/Enemies
```

Recipes select body/attack/projectile assembly indices explicitly. Every selected
frame must have all its tiles, and packet images/metadata must match their SHA256
manifest entries. No ROM is needed at runtime. Runtime art JSON retains ROM SHA1,
source packet, original pivot and palette diagnostics for future editor reuse.
A diagnostic grayscale palette is identified explicitly and is not native-color parity.

## First X1 batch

23 formerly empty event handlers now have named content actors: Planty, Crusher,
Road Attacker, Dodge Blaster, Gulpfer, Mad Pecker, Amenhopper, Ball de Voux,
Mole Borer, Armor Soldier, Crag Man, Metal Wing, Hotarion, Compressor,
Ladder Yadder, Ray Field, Ray Trap, Missile, Flame Pillar, Sky Claw,
Rolling Gabyoall, Death Rogumer Cannon and Lift Cannon. Event 68 also resolves
to Mad Pecker. Additional unnamed original events and variants are under inventory.

## Validation

`CommonEnemyBrainTests` exercises launch/landing cooldowns, wall turns, bounded
trap movement, shield windows and turret burst timing. `CommonEnemyIntegrationTests`
creates each real actor through the entity factory, initializes its resources,
runs lifecycle/physics ticks and checks original event placement. Projectile spawn
velocity is tested after the base sprite reset, as well as finite lifetime.
`RuntimeArtExporterTests` checks checksum rejection, frame validation and metadata.
GPU presentation and complete native-stage playthroughs require separate runtime verification.
