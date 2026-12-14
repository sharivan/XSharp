# X1 Boomerang Cutter

Regenerate the reference data in an empty output directory with the X1 US 1.0 ROM.

```powershell
dotnet run --project EnemyExtractor -- --rom "$env:XSHARP_TEST_ROM_X1" --player-weapon x1-boomerang-cutter --output cutter-export
```

See [source metadata](native/source.json) and the ordinary, charged and trail
listings in the same directory. The X1 atlas builder applies partial transfers
from $85:ADA7 before decoding the projectile and player frames.

## Static findings

* $81:94A5 and $81:9525 dispatch weapon $0E to actors $0D and $16.
  Energy tables $86:BAA0 and $86:BAB2 charge one unit plus one for
  charging. $86:BABF gives the ordinary cap of three.
* $82:83B0 starts at the player's integer position. The initial horizontal
  speed is 4.5 pixels per update. The timer at $82:8456 prepares a turn
  before the new vector takes effect on update 19. Steering uses 32
  headings, the octant comparisons at $84:A07C and vectors at $86:EE37.
* $82:84B1 checks the return. A clear +$39 allows the refund at $1F94.
  $82:8538 scans item slots in reverse order. $84:AC63 lists ammo, health,
  extra lives, sub-tanks and hearts. The attached item follows the blade.
* $83:A1DB starts four blades a quarter turn apart. They travel out for
  ten updates at eight pixels per update, rotate for 28 updates and then
  leave along straight paths. $87:82CC draws the delayed trail.
  $86:BF68 and $86:C01C supply collision half sizes of 7 and 16.

## Coverage

BoomerangCutterTests covers the headless trajectory. The LevelSmoke
`--penguin 0 --boomerang-cutter` case expects all three packages and
`XSHARP_WEAPONS=all`. It checks selection, return, refund, transport of a
health drop, charged cost, blades, trails and cleanup. During charged rotation
it saves the engine, removes the inventory and reloads the state. The next
40 ticks must match the uninterrupted positions, stored velocities, animation
frames and visibility of the blades and trails. Finally it narrows the
inventory to Cutter and Frost Shield, equips the latter and reloads Penguin.
Ammo and selection must survive without repeating the startup grants.

The regression runner includes this case as `cross-game-weapon-replay` when
the Sandbox asset packages and native audio are available. These checks do not
establish frame parity against an emulator, boss-specific responses or
every item interaction. Phantom Grab remains outside this implementation.
