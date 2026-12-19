# Sky Farmer flight and seed handoff

X2 USA event 21, packet `x2/21-sky-farmer`, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Static review of the supplied
revision and existing assembly frames. The old generic idle actor neither
carried a capsule nor executed its flight transitions.

- `$02:BCBD..BD30` initializes four HP, two contact damage, the rotor,
  an optional WeatherSeed and a 300-count patrol. Weather is sampled at
  allocation. The host supplies `Rainy`.
- `$02:BD31..BE45` and `$02:BF5D..BFD8` check for a lost capsule, select
  horizontal speed from the aim, test the drop before moving, and reverse
  after a wall or patrol limit. The ordinary placement tests an inclusive
  eight pixels. `DropAhead` uses the player's facing and an inclusive 72
  pixels. Expiry wins over release and starts the upward acceleration on
  the following update.
- `$06:A38D` selects animation set 2D at `$2F:B78D`. Selector 1 begins
  and advances on the triggering movement. The attachment follows the
  low-nibble offsets at `$06:C922`. Its release flag arrives on advance
  27, before copying a new position, so the last held offset is 25.
  Advance 33 ends the drop. Body destruction also releases the live seed.
- `$02:BE46..BEDB`, `$08:DD6A`, `$06:B04F` and `$06:F324` supply
  the 32-way approach, latched target height, strict 16-pixel test,
  30-count pause, separate turn and doubled diagonal escape.

The controller uses the host's existing solid-block queries and standard
damage, culling and child allocation. The patrol limits apply to placements
in the source weather zone. The independent rotor drawing, its separate
damage receiver and falling-body branch, native terrain resolution, slot
exhaustion, weather-driven spawn suppression and full weapon/drop behavior
remain open. A culled carrier removes its still-attached seed to avoid an
orphan. WeatherSeed owns fall and hatch behavior after release.

`X2SkyFarmerReviewTests.cs` exercises the placement mapping, approach
thresholds, held offsets and animation, release, pursuit and escape,
timeout acceleration, wall reversal, capsule loss, destruction and culling.
These are focused controller regressions. No live capture or scene parity
claim is made.
