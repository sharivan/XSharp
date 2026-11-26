# Level editor implementation

The level editor is being completed on `feature/level-editor`. This document
tracks implemented source contracts separately from the unfinished interface and
runtime entity-I/O work. The existing editor window is still a legacy viewer
until that interface replacement is validated.

## Source projects and assets

`XSharp.LevelEditing` provides a UI-independent .NET API. A `.xproject` is a
UTF-8 JSON document with format `xsharp.level-project`, version 1. It contains
map dimensions, linear foreground/background tile layers, metadata/checkpoints,
placed entities with stable GUIDs, their editable JSON properties and output
connections, and four-edge terrain definitions. World tiles are 16x16 pixels;
layer cells are row-major map IDs, with -1 meaning empty.

External asset references map runtime entry names to source file paths, relative
to the project file. Palettes, indexed 8x8 tile graphics, 16x16 tile definitions,
scripts and imported graphics snapshots live in separate editable files. The
project does not embed them. Save As copies assets beside the new project;
ordinary saves write changed asset files and then the source document.

`ProjectStorage.Import` opens an existing `.xlevel` without modifying it,
extracts its resources into a dedicated asset directory, and flattens its
map/block/scene hierarchy into editable layers. Native map IDs, palette banks,
flips, collision definitions, scripts, checkpoints, selectors and graphics
snapshots are retained. A layout currently uses one tilemap (matching all native
imports); importing a mixed-tilemap layout reports that restriction explicitly.

`ProjectCompiler` rebuilds the block/scene/layout hierarchy, deduplicating blocks
and scenes, preserving external resources, and writing a deterministic `.xlevel`.
It validates with the production `LevelPackage` reader before atomically replacing
the runtime output. Building never overwrites the source project or referenced
assets. Authoring-only visibility/lock/opacity are editor presentation settings.

## Editing commands

`MapDocument` provides pencil/line/rectangle/flood fill, bounded stamp copy/paste,
four-edge terrain reflow, entity/property/output edits and JSON resource edits.
Undo/redo tracks sparse changed cells per stroke, not copies of the entire map.
History is capped at 200 edits and a cell-change budget, while allowing one large
operation to remain undoable. The saved revision is tracked separately, including
undoing back to the saved state and branching history after undo.

Terrain masks use north=1, east=2, south=4, west=8. Painting/erasing updates the
edited cell and adjacent terrain cells in the same undoable stroke. All sixteen
edge patterns can be assigned independently, following the
[edge-terrain workflow in Tiled](https://doc.mapeditor.org/en/stable/manual/terrain/).

## Validation and remaining delivery

`XSharp.LevelEditing.Tests` covers deterministic runtime builds and production
preflight, external assets, import/atlas preservation, sparse undo/redo, terrain
adjacency, fill/stamps, entity properties/outputs in source documents, Save As,
source protection, invalid geometry and failed build preservation. These are
headless data/authoring tests; they do not establish native playability or
completed editor UI/runtime I/O behavior.

Remaining delivery includes the actual editing canvas/tools, resource authoring
dialogs, complete entity catalog/property/output UI, generic runtime entity
loading and persistent output scheduling, validation feedback, launching authored
levels in a muted test host, and native UI/play verification. The goal remains
active until those paths work together.

The next validated milestone adds `ROMExporter --format runtime|editable|both`,
package-to-project conversion, project compilation and two shared-asset
[Chill Penguin examples](../Examples/ChillPenguin/README.md). Native foreground
and background dimensions are retained independently, UTF-8 BOM-prefixed assets
remain editable, and camera trigger positions come from their bounds origin.
Authored maps can disable automatic original-game stage controllers with
`nativeControllers: false`; imported native stages retain the default behavior.
The examples' validation record compares geometry, checkpoints, all 92 entity
descriptors and eleven resource entries, and records successful muted native
startup/landing for both compiled projects. Full-stage completion and the new
editor UI are still pending.
