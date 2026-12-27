# X1 low WRAM actor inventory

Run `tools/parity/audit_x1_inventory.py` offline on a completed
`compare_movie_scene` diagnostic pair. It verifies the uncompressed trace
and scene digests in the selected receipt and checks consecutive unassisted
states, including frame zero. It relies on the original comparison for the
BK2 input check. It never advances the emulator or updates the verified
movie registry. Every report keeps `wholeSceneParity` false.

## Run one movie

From the repository root, point `$cohort` at the private directory containing
the 39-movie report and managed logs. Select one X1 row with status
`compared`. Use its matching low WRAM file and trace. The following examples
use the two retained Rev 1 references.

```powershell
$report = Join-Path $cohort 'report.json'
python -B tools/parity/audit_x1_inventory.py --report $report `
  --trace (Join-Path $cohort 'Iceless.jsonl.gz') `
  --scene docs/parity/iceless/native/scene.bin.gz --details --frame 400

python -B tools/parity/audit_x1_inventory.py --report $report `
  --trace (Join-Path $cohort 'X Physics Collision Regresion in XSharp.jsonl.gz') `
  --scene docs/parity/x1-collision-regression/native-scene.bin.gz --frame 620
```

For another X1 row, pass its own trace and `scene.bin` or `scene.bin.gz`.
The tool selects the receipt by movie hash. A missing or duplicate receipt,
a wrong core, incomplete sequence, different digest or unsupported game
stops the audit. Omit `--details` and `--frame` to print only the aggregate
JSON. The optional frame selects a diagnostic sample after verification of
the entire timeline. Its native slot keys are decimal addresses. The
interval history uses four-digit hexadecimal addresses and inclusive frame
numbers. An interval groups consecutive samples with the same recorded
metadata. It cannot establish that an allocation survived between samples.

To run the offline regressions, use
`python -B -m unittest discover -s tools/parity -p test_movie_scene_x1_inventory.py`.

## Reading the results

- `pools` counts all 110 records per state. `retained` is the subset of
  vacant slots with some nonzero storage. Selected phase, selector, parameter,
  pointer, fraction and speed bytes survive release. A stale pointer alone
  cannot claim a placement.
- `families` counts allocated records independently of the managed trace.
  Pending means the reviewed actor has yet to initialize. Sleeping means
  the sampled dispatch gates or the elevator's padded camera test would
  stop its controller. These conditions can coincide. The gate may change
  within one frame. A clear draw bit, an inactive controller and an absent
  sprite are three separate observations.
- `actorComparison` checks the six implemented managed pools. A match
  requires one eligible managed claimant at the slot, one claimed address
  and an independently established dispatch selector. Unknown selectors,
  unsupported pools, missing fields and multiple claims stay visible.
  `managedWithoutSlot` includes logical objects and HUD components.
- `metrics` separates exact fields from unavailable observations. Coordinates
  and velocities use signed 16.16 with positive Y down. Controller family
  compares the managed state name against reviewed names. During wall kick
  preparation the name can lag the independent kick clock. Saved action
  during a hold is reported separately. Camera limits use the full
  viewport edges after adding 256 and 224 to the two maximum origins.
- `TurnCannon.parentIndex` translates a validated reciprocal link to the
  unique managed platform's index and compares it with the cannon's parent.
  The older trace may lack ownership of small effects or a dispatch selector
  for resource lines. Positions and table order cannot replace those links.
  The final three records have no proven managed owner mapping here. The
  selector-zero pose fields follow `armor_terrain_probe.pose`.
- `snapshot(data)` in `movie_scene_x1_inventory.py` also exposes raw controller
  and slot fields without a managed row. Use it for investigation only.
  This inventory leaves high WRAM admission flags, native generation IDs,
  unreviewed script state, draw ordering and final pixels open.

## Review trail

The [dispatcher](native-code/x1/x1-service-80d2c1.md) defines the three
final records, twelve auxiliary records, fixed vehicle and selectors.
[Item](native-code/x1/x1-pool-f336-01.md), [effect](native-code/x1/x1-event-10.md)
and [logical event](native-code/x1/x1-event-00.md) reviews distinguish the
restricted paths. The [elevator](native-code/x1/x1-actor-3d.md),
[platform](native-code/x1/x1-actor-16.md) and [cannon](native-code/x1/x1-actor-17.md)
explain the camera gate, reciprocal addresses and script timing. The
[splitter](native-code/x1/x1-event-15.md), [camera](native-code/x1/x1-camera-scroll.md),
[player](native-code/x1/x1-player-states.md) and [pickup](native-code/x1/x1-life-cycle.md)
describe the remaining controller fields. See the [wall regression](x1-collision-regression/README.md),
[Iceless kick timing](iceless/wall-fix/README.md) and
[Iceless actor checks](iceless/landing-fix/README.md) for retained Rev 1
context. Static USA 1.0 reviews do not establish every revision-specific path.
