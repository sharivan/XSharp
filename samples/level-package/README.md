# Independent level packages

Run `python samples/level-package/create_sample.py sample.xsharp.zip` from the repository root to create a small playable room. It contains a solid floor, indexed tiles and a spawn position, with all stage data inside the archive.

Set `XSHARP_LEVEL_PACKAGE` to the absolute archive path before starting XSharpDemo. The engine reads this setting during initialization. Existing callers can also use `BaseEngine.Engine.LoadLevelPackage(path, checkpoint)` to load a package. `ReloadLevel` keeps the package source. Save states record the package path in the existing source field and restore the selected checkpoint. Keep the package available when restoring a state.

The package uses ZIP compression with UTF-8 JSON entries. Entry order is arbitrary. `level.json` declares `version` as `1` and optional `spawn` and `camera` positions. Positions use objects with `x` and `y` components. Numeric strings from ROMExporter are also accepted.

The resource graph follows the existing ROMExporter schema.

| Entry | Contents |
| --- | --- |
| `palettes/<name>.json` | `name` and up to 256 packed `#AABBGGRR` colors |
| `tilesets/<name>.json` | `name`, `palette` and ordered `tiles` with `id` and an 8 by 8 matrix of 4-bit pixels |
| `tilemaps/<name>.json` | `name`, `tileset` and ordered `maps` with `id`, `collision` and 2 by 2 `cells` |
| `blocks/blocks.json` | Ordered blocks with `id`, `tilemap` and a 2 by 2 matrix of map IDs |
| `scenes/scenes.json` | Ordered scenes with `id` and an 8 by 8 matrix of block IDs |
| `layouts/layouts.json` | `ForegroundLayout` and optional `BackgroundLayout`, each with width, height and a matrix of scene IDs |
| `entities/entities.json` | Optional objects with `ClassName` and `Properties` |
| `checkpoints/checkpoints.json` | Optional ordered checkpoints with `id`, `boundingBox`, `spawn` and `camera` |

Resource IDs start at zero. A reference of `-1` represents an empty cell. Each map cell declares `tile`, `palette`, `flipped`, `mirrored` and `upLayer`. The palette bank is an offset in units of sixteen colors. Each layout can use one palette and up to 1024 maps in a 512 by 512 atlas. When the first map contains visible pixels in its first tile, the loader reserves an empty map for the geometry used by empty layers, leaving capacity for 1023 package maps.

Entity aliases are listed in `XSharp/Engine/IO/LevelEntityLoader.cs`. They call the existing typed engine factories and preserve each entity implementation's current behavior. Standard aliases take an `origin` position and an optional `subid`. The historical exporter spellings `enemy_kamminger` and `boss_spirk_mandrill` are accepted together with `enemy_jamminger` and `boss_spark_mandrill`. Camera locks accept `boundingBox` and `extensions`, including the exporter's historical `boudingBox` spelling. Checkpoint triggers take an `id` and `origin`.

A checkpoint bounding box uses `origin`, `mins` and `maxs` positions. Optional `background`, `forceBackground` and `scroll` fields match the engine checkpoint data. Checkpoint zero is selected by default. The loader validates checkpoint triggers before constructing the world.

ROMExporter now writes the palette name selected by its native loader and creates a fresh archive on every save. It still exports native dynamic-property triggers and some native events whose independent resource transitions need further implementation. Such events produce an explicit load error. Authors can create custom rooms with the supported resource graph and entity aliases today.

Validation includes archive structure, missing references, ordered IDs, matrix sizes, pixel range, palette banks, collision bytes, entry duplication and resource limits. Resource validation and entity preparation precede world mutation. Graphics allocation errors release the texture being created, and level loading releases its loading flag on failure.

Run `dotnet test XSharp.Tests/XSharp.Tests.csproj` for package, atlas and headless world-loading tests.
