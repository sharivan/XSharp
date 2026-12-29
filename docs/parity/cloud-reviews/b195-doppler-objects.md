# B190–195 · Which Doppler events reach a managed object

ENG-20261229-14/15, X3 USA, host `b278f85d`. Compare the native placements,
the two level packages and a direct call to the compiled object dispatcher.
This isolates the empty-room reports from the separate camera, clearance
and music controls.

## Package boundary

`test_x3_doppler_objects` checks the affected rows of `events/native.json`
against the private image and searches `entities/entities.json` by origin.
The two packages match the named host revision. The totals below count all
records and entities, including unrelated entries.

| Stage | Native records / entities | Observed rows |
| --- | ---: | --- |
| `$0D` | 31 / 28 | Type-zero `$06/82` at (1911,2760) survives as record 17, with no entity at that origin. Records 21 and 30 keep `original_object` entries for `$02/05` and `$5E/00`. |
| `$0C` | 84 / 75 | Records 12,29,54 are `boss_door` entities. Only 54 sets `secondDoor`. Records 53 and 56 keep `original_object` entries for `$48/01` and `$48/00`. |

`MegaEDXCore/MegaEDX/BossDoorMaps.cs` handles X2 event 6 and X3 event
`$11` in its table switch. The stage `$0D` type-zero event 6 has a
different [vertical controller](b194-doppler-hatch.md).

## Dispatch boundary

The original-object rows have no per-object game override.
`XSharp/Engine/IO/LevelEntityLoader.cs` checks `StageObjectEnabled` and
routes these rows to `BaseEngine.AddObjectEvent`. The control registers
the actual X3 enemies and bosses modules, sets the stage, queries that
gate, checks both general and subtype-specific registry keys and calls
the dispatcher. Positive controls return Hotareeca for `$42` and
VoltKurageil for `$4A` in the registry.

| Stage and ID/subtype | Origin | Gate | Registry match | Dispatcher result |
| --- | --- | --- | --- | --- |
| `$0D 02/05` | 1920,2624 | true | none | null |
| `$0D 5E/00` | 1984,2576 | true | none | null |
| `$0D 5F/08` | 2000,2720 | true | none | null |
| `$0C 48/01` | 2512,1088 | true | none | null |
| `$0C 48/00` | 2688,1152 | true | none | null |

The `$5F/08` call is a separate diagnostic at the transition state.
[Native Kaiser](b195-doppler-final.md) inherits the first body's live
slot. There is no second placement to export. In the empty-room cases,
fixing the camera or the win mask alone leaves the observed factory
gap for `$5E` and both `$48` rows.

## Reproduce

From `tools/parity`, run `python -B -m unittest -v test_x3_doppler_objects`.
The metadata test uses `XSHARP_TEST_ROM_X3`. The compiled test also needs
`XSHARP_TEST_X3_DOPPLER_B2_MANAGED` set to the private .NET 9
`XSharp.Tests` output directory with the matching X3 modules and
`XSharp.Tests.dll`. This build excluded `X3GravityWellLightTests.cs`
because `StepGravityPlatform` was unavailable (CS0103). No engine source
was modified. The test uses `CommonEnemyIntegrationTests` with a level
proxy supplying X3 and the selected stage on the host. It does not run
the complete scene, test object visibility or instantiate a live room.
