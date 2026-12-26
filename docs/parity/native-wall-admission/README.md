# X3 stage $0A moving wall admission

The stage contains the moving wall and a nearby Head Gunner Customer
in both metadata streams. With the recorded sandbox modules the moving
wall added 0 entities. The control added 2,
including 1 Head Gunner Customer. The wall's object gate
was 1 and its registration flag was 0.

| Event | ID and subtype | Origin | CPU handler | Mode | Enabled | Registered | Added | Direct | Registry | Actor |
|---:|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 31 | `$18/$80` | (2272,1968) | `$07:C43F` | 2 | 1 | 1 | 2 | 1 | 1 | 1 |
| 32 | `$38/$00` | (2360,1727) | `$05:BBE6` | 2 | 1 | 0 | 0 | 0 | 0 | 0 |

Enabled is StageObjectEnabled. Registered counts a matching event or
event-plus-subtype registration as one. Added is the total change in
EntityFactory.Count for the one-row ApplyEntities call, including any
auxiliary entities. Direct means AddObjectEvent returned a non-null
object. Registry means Content.TryCreate reported a matching factory.
Actor means that factory returned a non-null sprite. The last two
checks run after measuring the first count.

## Inputs and boundaries

- For each event, the USA cartridge, `events/native.json` and
  `entities/entities.json` in X3/10.xlevel must agree on the scalar row.
  No game media enter the fixture. The original entity rows have no
  explicit game override, so LevelEntityLoader calls AddObjectEvent
  after its stage gate.
- The CPU trial supplies one active slot at $0D18 and starts the
  ordinary actor walker $00:DCC0. It observes one handler visit and the
  shared header reader $02:E15C. Player and completion flags are clear.
  The object camera is centered separately on each placement.
- Each managed scenario uses a fresh device-free engine test host with
  SandboxContent.CreateModules defaults, X3 selected and stage 10 set.
  A synthetic in-memory level provides the loader context, with the
  matching original_object row as its only entity. Head Gunner Customer
  has placeholder resources. There is no room traversal or renderer.
  The historical run compiled only the small .NET 9 fixture against
  prebuilt matching research assemblies, including XSharp.Tests.
- Check X3EnemyRoster.Register and the BaseEngine.AddObjectEvent fallback
  when implementing $38. Exercise the [wall contact and chain](../native-code/x3/x3-shared-04dd88.md)
  and [placement](../native-code/x3/x3-actor-38.md) tests separately from
  admission. A registered factory alone does not establish motion parity.

Use `python -B tools/parity/native_wall_admission.py` with
`XSHARP_TEST_ROM_X3` to verify historical rows. Add `--compare-managed`
for a new execution in the shared .NET fixture. Add `--write` with that
option to record the result. The common managed CSV has no header and
uses `case index id subtype x y enabled registered created head direct registry actor` in order.
