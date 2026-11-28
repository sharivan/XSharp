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
# Extract both products from a local supported ROM (stage number is decimal).
dotnet run --project ROMExporter -- --rom "C:\Games\local.sfc" --stage 8 --format both --output "C:\Levels\Penguin.xlevel"

# Extract every supported stage; output is organized by source game.
dotnet run --project ROMExporter -- --rom "C:\Games\local.sfc" --all --format both --output "C:\Levels"

# Decompile an existing engine package to editable source; no ROM is required.
dotnet run --project ROMExporter -- --package XSharpDemo/Assets/Levels/Penguin.xlevel --format editable --output "C:\Levels\Penguin.xproject"

# Compile edited source back to the engine package.
dotnet run --project ROMExporter -- --project "C:\Levels\Penguin.xproject" --output "C:\Levels\Penguin.xlevel"
~~~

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
