# Native type2 event roots and placement inventory

The [dispatch review](../parity/native-events/README.md) links all 105 slots
to their immediate return or annotated 65C816 entry. Its [camera tables](../parity/native-camera-locks/README.md)
resolve the region records separately from the coordinates where a trigger
enters the object list. The [runtime matrix](type2-runtime-coverage.md)
records which actions are available during play.

`native-event-handlers-source.json` pins the supported USA ROM revisions and
their type2 dispatch tables. Type2 is a native dispatcher category, not an
engine entity class: it includes spatial triggers, controller constructors and
other actions. This inventory does not claim that all extra actions are ported.

The [51 stage choices](native-stage-variants.md) use 40 `.xlevel` packages
and 41 native event streams. The inventory counts each stream once.
The 40 primary `events/native.json` arrays contain 1,584 type 2 records.
Doppler II adds 35 from the X3/14 route in `X3/11.xlevel`, bringing the
total to 1,619. The X3/11 primary stream contributes 38 of the 1,584.

| Game | Directory | Selectors | Packages | Streams | Placed records | Distinct placed selectors |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 80:F5B0 | 35 | 13 | 13 | 417 | 26 |
| X2 | 80:F838 | 35 | 13 | 13 | 529 | 17 |
| X3 | 80:F6CF | 35 | 14 | 15 | 673 | 17 |

Each directory has 70 bytes and ends at its first trampoline. Entries are
either a reviewed JSL/RTS veneer or an immediate RTS. X1, X2 and X3 have
zero, seven and two immediate-return selectors respectively. The inventory
retains directory bytes, veneer bytes, target addresses and the first 16
bytes of each target. Full routine disassembly remains outside its scope.

Selectors15..1A all dispatch to one shared routine per game: X1 `83:FD7B`,
X2 `01:FD1F`, X3 `39:BF8D`. Therefore different behavior can depend on the
selector and packed parameter even when the target address is equal. X1's
selector0F reaches `82:FB6D`, the reviewed Sea Attacker emitter. X2 selector `$12` reaches `04:DDB0`.
The [Gator timed palette review](native-level-animation.md#gator-timed-scenery-palette)
covers all five placements and their exported controller. The independently
measured scroll and shake routine runs at `03:EA4B`.

Placements retain the source parameter explicitly as offline research data.
That does not introduce a runtime entity `subid` property. The importer must
continue translating reviewed bits into meaningful entity settings.

Regenerate the inventory without starting an emulator or an engine:

```powershell
python tools/parity/extract_native_event_handlers.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --rom XSharp/Assets/ROMs/BestGame.mmx --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --levels XSharp.LevelSandbox/Assets/Levels --output docs/levels/native-event-handlers-source.json
python -m unittest discover -s tools/parity -p test_native_event_handlers.py
```

Unsupported revisions, unexpected table extents/veneers and package/source
revision mismatches are rejected. The extractor hashes each primary event
array separately from presentation assets. For X3/14 it hashes the compact
JSON encoding of the `events` array in `events/vile-alive.json`. This preserves
the earlier standalone stream's digest when the wrapper or palette changes.

The extractor keeps `semanticReview=pending` for each dispatch root.
It records source locations and cannot certify full control flow across
stages, parameters, world state and I/O. The following manual reviews
separate verified branches from behavior still awaiting implementation.

- [X1 events](x1-event-review.md) cover timed effects, background changes
  and encounter resources. [Fortress progression](native-level-animation.md#x1-sigma-fortress-ii-progression)
  documents the separate distance-driven palette controller.
- [X2 events](x2-event-review.md) cover the introductory constructors,
  staged background changes and shared ice-block initialization.
- [X3 events](x3-event-review.md) cover scenery admission, snow,
  conditional scrolling and the color pulse.

The [crossing hook](../../tools/levels/hooks/x1_crossings.py) provides
reviewed actions for individual X1 crossings. Additional output bindings,
stubs and filled scripts still require checks against the owning routine.
An update that persists across multiple frames needs its own controller.
