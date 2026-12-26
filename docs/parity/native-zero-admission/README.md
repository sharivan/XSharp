# X1 stage 09 Zero admission

Both Zero events pass the stage gate. Neither has a matching numeric factory, and the loader creates no Zero instance. The control adds two entities, including one Ball de Voux.

| Event | Bus | File | Entry | ID / argument | Position | CPU entry | Gate | Registered | Added | Zero | Ball | Direct | Registry | Actor | Name |
|---:|---|---|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 2 | `$85:9CF8` | `$029CF8` | CP3 | `$33/$00` | (160, 1296) | `$88:A382` | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 |
| 3 | `$85:9CFF` | `$029CFF` | CP0 | `$33/$00` | (160, 2320) | `$88:A382` | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 |
| 32 | `$85:9DE1` | `$029DE1` | control | `$27/$80` | (2130, 1728) | `$82:D1DE` | 1 | 1 | 2 | 0 | 1 | 1 | 1 | 1 | 1 |

## Reading the evidence

Both Zero placements are present as type 3 events in the cartridge and as
`original_object` entities in the same X1/09 level package. The checked
coordinates, IDs and arguments agree between those records and the exported
native event stream. Event indices are zero-based. File offsets omit any
copier header. The two CPU trials claim the actor on camera scan one, then
execute its first dispatch at slot `$0E68`. They use the camera preload of
checkpoint 3 on the victory route and checkpoint 0 on ordinary stage entry.
The [actor study](../native-code/x1/x1-shared-88a40b.md) follows the later
dialogue and departure visits.

Event 32 is a separate control from the same stage. Its position is outside
both initial camera windows. Its CPU trial explicitly seeds one slot with the
verified event fields and centers the camera there. The dispatch selects
[Ball de Voux](../native-code/x1/x1-actor-27.md) in rolling mode. The
`checkpoint` column in [native.csv](native.csv) records -1 for this control.

Each managed trial starts a fresh test host with the sandbox modules, X1
selected and stage 9 set. The test applies one original object through
`JsonLevelLoader.ApplyEntities` in an in-memory fixture. Only the scalar
properties of that event are supplied. The test host prepares placeholder
resources for the control. This measures registration and creation before
gameplay. It does not run the stage camera, physics, dialogue or renderer.

- Gate is `StageObjectEnabled`. Registered checks the applicable numeric ID
  and subtype in `RegisteredObjects`.
- Added counts all entities added by the loader. Zero and Ball count the
  two specific types before either direct creation call.
- Direct records a non-null `BaseEngine.AddObjectEvent` result. Registry is
  the boolean result of numeric `Content.TryCreate`. Actor checks its output.
- Name checks that the separate `namedEntities` dictionary contains
  `npc_zero_x1`. This lookup does not instantiate the named factory.
  The two stage records use numeric ID `$33`.

For engine work, check the numeric X1 registration and the
`BaseEngine.AddObjectEvent` fallback first. The named factory in
`X1EnemiesModule.Register` places an NPC. The NPC leaves scene progression
to its caller. Recheck both placements and the separate stage latch even
after numeric admission succeeds.

## Reproduction

Run `python -B tools/parity/native_zero_admission.py` with the pinned X1
image to verify the packet and historical managed rows. Use
`--compare-managed` for a new .NET 9 measurement. Add `--write` to that
option to replace the report. The historical run used a small fixture
against matching prebuilt research assemblies. The command for a fresh
measurement uses the shared source build. [comparison.json](comparison.json)
records the inputs and outputs. The headerless [managed.csv](managed.csv)
uses `case index id subtype x y enabled registered created zero ball direct registry actor zeroNamed` in that order.
