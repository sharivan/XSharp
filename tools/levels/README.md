# Reproducible native level regeneration

From the repository root, with the three locally owned supported ROMs in
`XSharp/Assets/ROMs`:

```powershell
python tools/levels/regenerate_levels.py
```

The script builds LevelImporter once, processes 41 native stage IDs, runs versioned
stage-specific hooks, validates the final packages through the engine reader,
then publishes them into `XSharp.LevelSandbox/Assets/Levels/{X1,X2,X3}`. It also
updates configured aliases such as the demo's Penguin package. It never pushes
or commits. No emulator or audio/graphics device is started.

Every extraction now also publishes an editable `.xproject` and its referenced
assets into `XSharp.LevelSandbox/Assets/LevelSources/{game}/{stage}`. The editable
product comes from the final hooked package, then is compiled again headlessly
before publication. Both products therefore include the same scripts and entity
properties. `--editable-output <directory>` chooses another source destination;
by default it is the sibling `LevelSources` directory of the runtime output.
These regenerable snapshots are ignored locally to avoid versioning a second
copy of every original asset. Copy a project directory elsewhere before editing.

The runtime and editable products share the catalog name. For example, X1
stage 8 creates `Levels/X1/08_Snow_Mountain_Stage_(Chill_Penguin).xlevel`
and `LevelSources/X1/08/08_Snow_Mountain_Stage_(Chill_Penguin).xproject`.
The project points to the matching `.assets` folder. The two-digit decimal ID
precedes the title and optional parenthesized boss, with spaces replaced by
underscores. X3/14 supplies the alternate route inside X3/11, so the Sandbox
publishes 40 packages. Selected catalog rows receive the new path and hash.
Explicit aliases and unselected rows keep their existing paths. Existing
numbered runtime files remain readable and are left in place.

If a native map word exceeds the 1,024-entry catalog, both readers preserve
its full value and source address in `MMXCore.UnresolvedMapWords`. The exporter
stores the records in `layouts/unresolved-map-words.json`. Each record has
the layer (`background`), original pixel coordinates (`x`, `y`), 16-bit
`word`, `scene` ID, row-major `cell` within the scene, and SNES `address`.
The records are source metadata. The ordinary block cell remains empty
until a native consumer or subsequent write establishes its meaning.

The X1/02 foreground has 104 such words, including `$9FB6` at `$96:8018`.
The two X2/09 words are `$04FE` at `$15:C6C4` and `$0BFE` at `$15:C88C`.
The field and address checks come from the local layouts and the native
layout review at `2c93aabe`. The editable round-trip check rejects lost
records and narrowing a word to its low ten bits.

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
LevelImporter CLI (`--format both`) as well as this automatic pipeline.

Each generated source directory has a `.generated.json` ownership/hash manifest.
Regeneration refuses edited, missing, unknown or linked files before publishing;
it never silently overwrites authoring work. Unchanged packages/converter binaries
retain the existing editable project and its editor identities. A converter
update regenerates the source even when the runtime bytes are unchanged. Only
unchanged, manifest-owned obsolete files can be removed; no recursive deletion is
used. `--check` verifies source integrity and freshness without replacing files.

ZIP entry order and timestamps, including nested graphics snapshot packages,
are normalized for repeatable comparisons. Semantic Gun Volt/Aclanda placement
counts, positions and options are checked against `events/native.json`; raw
native IDs/subtypes remain provenance rather than the reviewed entity API.
X1 ordinary part capsules and X3 ordinary/pink/gold capsules use the common
`func_capsule` entity with semantic `Game`, `Part`, `Enhanced` and `HyperChip`
properties, source table positions and optional camera targets. Packed event
fields remain only in native provenance. X2's native capsule scene backend is
still pending; it is not substituted with another game's controller.

Chameleon's X1 Body capsule is created by its room controller in the original,
not by an actor4D event. The versioned `hooks/chameleon.py` currently exposes
the reviewed body at the source position for testing while the RT-55J room's
defeat/output gate remains pending. This temporary admission is explicit and
regenerable. See `docs/development/configurable-capsules-and-dialogues.md`.
Other native controllers are migrated as their individual options are reviewed.

Game-wide hooks such as `X2/*` run before the exact stage's hooks. The
`x2_breakables.py` hook uses `x2-breakables.json`, also embedded by the C#
importer, to emit `func_breakable` for reviewed X2 actors64/66. Source variant
bits become damage policy, bounds and relative map replacements; they do not
become runtime entity properties. All31 placements across13 X2 stages are
covered. Other objects retain their own controllers until reviewed. Check the
ROM-derived resistance and recipes with
`python tools/parity/extract_breakable_source.py --check`.
