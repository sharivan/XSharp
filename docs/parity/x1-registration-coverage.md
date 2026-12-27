# X1 registration and retained-storage audit

Use `--coverage` with the [offline X1 inventory](x1-inventory.md). Select
one X1 entry with status `compared` in the 39-movie cohort. Use its original
low WRAM file and the corresponding managed trace. From the repository root
with `$cohort` pointing to the private run directory, an Iceless check is

```powershell
python -B tools/parity/audit_x1_inventory.py --report (Join-Path $cohort 'report.json') `
  --trace (Join-Path $cohort 'Iceless.jsonl.gz') `
  --scene docs/parity/iceless/native/scene.bin.gz --coverage --details --frame 229

python -B -m unittest discover -s tools/parity -p test_movie_scene_x1_coverage.py
```

The report includes frame zero. Both uncompressed digests and the complete
timeline must pass the inventory checks. Older traces remain readable.
Missing fields and missing pool providers leave their checks unavailable.
The new trace fields are read by `MovieSceneTrace` during diagnostic replay.
The ordinary demo writer has no dependency on the registration audit.

## Read the coverage object

- `managed` counts observations of entries in `entities`. The camera and
  player have their own diagnostics. A unique identity includes the entity
  index and generation. `lifecycle` distinguishes pending, alive, removing,
  dead, dormant and older entries with unknown inactive state.
- `withoutSlot` partitions all eligible registrations without address claims.
  Pool controllers, checkpoints, door triggers, terrain listeners, scanners
  and HUDs have separate roles. Interface membership needs a positive layout
  flag. A panel needs a unique live door referenced by its explicit door
  index. A pending interface control never creates a native actor claim.
- `missingNative` requires a reviewed managed type and a single resolved
  pool and selector absent from the occupied native records. `missingManaged`
  requires an unlinked native family with no eligible counterpart of the
  reviewed type. These results describe the captured representation.
  `unresolvedOwner` includes cases where a counterpart might exist.
  Unknown, ambiguous and unreviewed types remain separate.
- `nativeOutcomes` covers all 110 scheduled records per state. Only
  `matched` counts exact single-owner, single-address, selector-verified
  links in the six shared pools. `nativeGates` describes overlapping gates.
  A pending record can already be held. The elevator can be outside its
  camera gate while the item acquisition also restricts its dispatcher.
  Unchanged managed age alone cannot identify a dispatcher hold.
- `storage` compares allocator availability separately from activity. A
  zero status byte and nonzero phase still block allocation. Each vacant
  record in an initialized managed pool supplies little-endian words,
  including zeroes. All bytes of each mutually vacant record are compared.
  Duplicate providers leave the whole bank unavailable. Occupied records
  supply no retained byte array. Reading the trace never creates a pool.
- `variables` records the native decoder fields with an exact corresponding
  actor measurement. `decodedOnly` means the decoder has a value without
  an equivalent comparison. `roles` keeps independent projections separate.
  `memory` counts every low WRAM sample and the addresses ever nonzero or
  ever changed. These statistics cannot establish the meaning of each byte.
- `--details` adds inclusive registration intervals and address ranges.
  `--frame` adds one frame of all registrations, occupied outcomes and
  differing or unavailable vacant records. Difference pairs list native
  then managed bytes. JSON address and offset keys in this sample are decimal.

## Player projections

The [charge role](x1-inventory.md) and the boots-only presentation layer
remain outside the actor link totals. The [final sweep](native-code/x1/x1-service-80d2c1.md)
visits three records. `armor_terrain_probe.py` reads their parameter and
sheet, while `PlayerArmorGraphics.cs` renders the leg overlay within the
player. The [wall reference](x1-collision-regression/README.md) and
[Iceless](iceless/README.md) use the boots-only configuration.

`playerLegProjection` requires an initialized player, both equipment masks
equal to 8, and a single active final-pass record at `$0C78` with status 1,
phase 1, selector 0, parameter 2 and sheet `$5F`. Conflicting address claims
or another eligible player block this role. It checks signed pixel words,
image and horizontal facing independently. The two fraction bytes remain
outside the pixel comparison. During a wall pose, absent managed wall-facing
evidence leaves the facing check unavailable. None of these projections
establishes sprite visibility, pixels, physical ownership or complete actor
state. Every report keeps `wholeSceneParity` false.
