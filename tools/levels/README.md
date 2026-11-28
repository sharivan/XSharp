# Reproducible native level regeneration

From the repository root, with the three locally owned supported ROMs in
`XSharp/Assets/ROMs`:

```powershell
python tools/levels/regenerate_levels.py
```

The script builds LevelImporter once, extracts all41 stages, runs versioned
stage-specific hooks, validates the final packages through the engine reader,
then publishes them into `XSharp.LevelSandbox/Assets/Levels/{X1,X2,X3}`. It also
updates configured aliases such as the demo's Penguin package. It never pushes
or commits. No emulator or audio/graphics device is started.

```powershell
# Limit a development pass; stage numbers are decimal.
python tools/levels/regenerate_levels.py --game X2 --stage 2

# Verify generated assets without replacing files.
python tools/levels/regenerate_levels.py --game X1 --stage 8 --check

# Use private input/output directories, without touching the shipped aliases.
python tools/levels/regenerate_levels.py --rom-root C:\Games\ROMs --output C:\Levels

python -m unittest discover -s tools/levels -p test_regenerate_levels.py
```

The source filenames, SHA1 revisions, stage counts, ordered hook lists and
additional package aliases live in `native-levels.json`. Add a stage-specific
Python module in `hooks/` with `apply(entries, repo)` and list it under the
`Xn/NN` identity. Modules receive the freshly extracted ZIP entries, before final
runtime validation. Their source assets must be versioned, not recovered from a
previously generated binary. They may add scripts, outputs, semantic properties,
metadata and other stage-specific content without hand-editing packages.

The Penguin hook reads its music, `logic_script` entity, script manifest and Lua
source from `Examples/ChillPenguin/ChillPenguin.xproject` and its referenced asset
files. It retains newly extracted geometry, checkpoints and native event records.
The hook is idempotent. Levels with no configured hook receive no extra scripts.

ROM revisions and requested stage ranges are checked before work begins. All
selected extraction and hook validation must succeed before any destination is
changed. Each destination replacement is atomic; the publication of multiple
files is not a filesystem transaction. Outputs must be generated-asset folders,
not manually edited projects. Editable output remains available through the
LevelImporter CLI (`--format both`) and can be added as a pipeline product later.

ZIP entry order and timestamps, including nested graphics snapshot packages,
are normalized for repeatable comparisons. Semantic Gun Volt/Aclanda placement
counts, positions and options are checked against `events/native.json`; raw
native IDs/subtypes remain provenance rather than the reviewed entity API.
Other native controllers are migrated as their individual options are reviewed.
