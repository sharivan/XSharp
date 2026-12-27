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

Add `--coverage` for the [registration and retained-storage audit](x1-registration-coverage.md).
It accounts for every registered entity and measures available vacant records
alongside these native observations.

The offline suites run without a managed build.

```powershell
python -B -m unittest discover -s tools/parity -p test_movie_scene_x1_inventory.py
python -B -m unittest discover -s tools/parity -p test_x1_jamminger_diagnostics.py
python -B -m unittest discover -s tools/parity -p test_movie_scene_x1_shots.py
```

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

## Intro actor checks

- [Foreground edits](x1-intro/event-reservations.md) use event $1B with
  relative mode zero. For patches 1 and 2 the live record carries integer
  positions, phase, mode and a single patch byte. A leftover high byte can
  make patch 2 look like placement $FA02. The inventory never decodes this
  as a placement, and an authored MapPatch listener cannot own the record.
- [Highway light](native-code/x1/x1-event-11.md) event $11 stays active
  at phase zero. Its level, left anchor, right gap, wait and working
  parameter remain observable without a sprite or a placement claim.
  [Jamminger](native-code/x1/x1-actor-36.md) stores home X at +$37 and the
  previous contact at +$35. Bit 6 of +$11 gives the facing direction even
  when the actor is hidden. During slowdown, +$1F adjusts horizontal speed
  and +$1E adjusts upward speed. `X1JammingerSnapshotTests` resumes both
  axes against the existing Intro fixture through the following pause.
- [Lemon](native-code/x1/x1-pool-f6a5-00.md) and
  [semi-charge](native-code/x1/x1-pool-f6a5-01.md) samples compare
  the managed shooter against the active player's index only after a
  unique projectile link. The +$3C gun offset is already doubled.
  [Semi-charge cells](x1-intro/semicharged.md) depend on script and
  simulation age during muzzle and flight, then the impact countdown.
  A hidden exit differs from a pending hit. The impact effect's source
  address survives the shot and cannot establish a live parent.
  For live basic shots, `shotRecord` requires an initialized native pool
  and the current owner. The pre-dispatch words at +$22 and +$24 come
  from the last position. On the first visit, the old +$05 and +$08
  words still precede muzzle setup. The scan exclusion at +$30 and the
  signed contact words at +$33 and +$35 remain independently observable
  even if the shot has no pending impact.
  A lethal semi-charge contact selects phase six until the next dispatch
  at $81:A320 and preserves the action. A survivor selects phase eight
  and clears the action and latch at $84:9E7F. An offscreen shot instead
  queues action four and writes four to +$30 at $81:A339 before release.
  Older traces without a field count it as unavailable. The pellet clock
  excludes reflections. The terminal semi-charge pose is checked separately
  from its unverified script timing.
- A dropped [ammo pickup](native-code/x1/x1-pool-f336-01.md) can retain
  an earlier placement pointer. Its launch update can also withhold
  submission while the managed sprite's visibility flag stays true.
  The big pickup check combines that flag with `hiddenNext` and decodes
  all four script commands, including the two with the same image.
- `ChargingEffect` has no managed pool claim. The charge probe checks
  all twelve auxiliary entries. A single initialized $01 particle, an
  active [player charge](native-code/x1/x1-buster-charge.md), and a unique
  managed effect with that player's parent ID allow a separate
  `sample.chargeRole` comparison. It checks integer coordinates before
  terrain correction, direction, draw bit, sheet stage, image and the
  simulation-age clock. Conflicting claims or duplicate candidates
  leave the role unavailable. The auxiliary entry remains
  `unsupportedPool` in the address census. Older traces can lack explicit
  shooter, charger, particle stage and controller fields.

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
