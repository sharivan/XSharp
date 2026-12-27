# XSharp LevelImporter

The ROMExporter project builds the reusable level extraction/compilation console
tool. It exports a runtime package, an editable project, or both in one ROM
extraction. Runtime levels and the editor do not need the ROM after extraction.

| Option | Product |
| --- | --- |
| --format runtime or binary | .xlevel engine package (default for ROM input) |
| --format editable or project | .xproject JSON plus separate referenced asset files |
| --format both | Both products, using the same extraction |

From the repository root:

~~~powershell
# Extract both products with native stage names. The stage number is decimal.
dotnet run --project ROMExporter -- --rom "C:\Games\local.sfc" --stage 8 --format both --output "C:\Levels/"

# Extract every supported stage; output is organized by source game.
dotnet run --project ROMExporter -- --rom "C:\Games\local.sfc" --all --format both --output "C:\Levels"

# Decompile an existing engine package to editable source; no ROM is required.
dotnet run --project ROMExporter -- --package XSharpDemo/Assets/Levels/Penguin.xlevel --format editable --output "C:\Levels\Penguin.xproject"

# Compile edited source back to the engine package.
dotnet run --project ROMExporter -- --project "C:\Levels\Penguin.xproject" --output "C:\Levels\Penguin.xlevel"
~~~

An existing output folder or a trailing directory separator selects automatic
naming for `--stage`, `--package` and `--project`. With `--all` the importer
also creates a subfolder for each game. Explicit output files keep the chosen
name. For example, X1 stage 8 produces these three siblings with `--format both`.

* `08_Snow_Mountain_Stage_(Chill_Penguin).xlevel`
* `08_Snow_Mountain_Stage_(Chill_Penguin).xproject`
* `08_Snow_Mountain_Stage_(Chill_Penguin).assets/`

The two-digit ID, title and optional boss come from the native game and
[stage catalog](../tools/levels/native-levels.json). Only spaces become
underscores. X2 stage 12 has no boss suffix. Raw X3 stage 14 uses the
alternate Doppler Stage 2 title and boss. The editor suggests these names
when importing a numbered package or building a numbered project.

The binary/runtime product is the engine's packaged .xlevel format. The textual
source product flattens maps/blocks/scenes into independently sized tile layers
and preserves native indexed graphics, palette banks, flips, collision,
checkpoints, entity placement/subtypes, script files and graphics-state snapshots.
External assets are written beside the project in a .assets directory.
An occupied extraction directory is rejected to protect existing edits.
Compile to a separate path; source files cannot be overwritten by a runtime build.

Mixed-tilemap layouts report an explicit import limitation. Native imports use
one tilemap per layer. Imported graphics-state snapshots are retained as runtime
assets; editing every original-game transition is a separate task from editing
the initial terrain resources.

Use ProjectStorage, ProjectCompiler, LevelExport and MapDocument from other
tooling without starting a graphics/audio backend. See
[editor workflow](../docs/level-editor.md) and the
[Chill Penguin example projects](../Examples/ChillPenguin/README.md).

For repeatable full-trilogy updates, run
`python tools/levels/regenerate_levels.py` from the repository root. The
[regeneration pipeline](../tools/levels/README.md) builds this importer, applies
versioned per-stage hooks (including Penguin's authored Lua/music), validates all
selected products before publication and updates the Sandbox/demo assets. Edit
`tools/levels/native-levels.json` and its hook modules when a level needs special
treatment. `--check` verifies without replacing generated packages.

The regeneration pipeline also produces editable snapshots beside the runtime
output, in the sibling `LevelSources` directory. It recompiles each final hooked
project before publishing and protects previously generated source with ownership
and content manifests. Copy a generated project elsewhere before authoring edits.
See the pipeline README for `--editable-output` and source freshness checks.

Ordinary X3 capsules are exported as `func_capsule_x3` with a named `Sequence`,
authored origin and optional `CameraTarget`, translated from the original stage
tables. The engine entity has no packed `subid` property. The X3 Hyper Chip and
the X1/X2 capsule programs remain separate implementation work.
