# Native type2 event roots and placement inventory

`native-event-handlers-source.json` pins the supported USA ROM revisions and
their type2 dispatch tables. Type2 is a native dispatcher category, not an
engine entity class: it includes spatial triggers, controller constructors and
other actions. This inventory does not claim that all extra actions are ported.

| Game | Directory | Selectors | Placed records | Distinct placed selectors |
| --- | --- | --- | --- | --- |
| X1 |80:F5B0 |35 |417 |26 |
| X2 |80:F838 |35 |529 |17 |
| X3 |80:F6CF |35 |673 |17 |

The41 packages contain1,619 type2 records. Each directory has70 bytes and ends
at its first trampoline. Entries are either a reviewed JSL/RTS veneer or an
immediate RTS; the source has zero/seven/two immediate-return selectors in
X1/X2/X3. Raw directory bytes, veneer bytes, target addresses and16-byte target
headers are retained. Headers are not complete routine disassemblies.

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
revision mismatches are rejected. The package's native-event bytes are hashed
separately from presentation assets, so changing an imported palette does not
invent a native-event change.

Every root stays `semanticReview=pending` in this extraction: the tool cannot
certify complete control flow, subtype/stage/world-state branches or I/O
behavior. Previously reviewed common camera/resource/emitter behavior remains
documented separately. Next are complete source reviews of the placed roots,
identification of verified extra actions, then regenerable Trigger outputs,
no-op placeholders and the corresponding filled scripts. Those behavioral
requirements are still open.
