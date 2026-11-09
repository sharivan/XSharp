# Independent level packages

Run `python samples/level-package/create_sample.py sample.xsharp.zip` from the repository root to create a small playable room. It contains a solid floor, indexed tiles and a spawn position, with all stage data inside the archive.

Load the room through the separate level test host:

```powershell
dotnet run --project XSharp.LevelSandbox/XSharp.LevelSandbox.csproj -- --level=sample.xsharp.zip
```

`XSharpDemo` remains the authored Penguin demo. Hosts without a game manager can
use `XSHARP_LEVEL_PACKAGE` as their initial source. Existing callers can also use
`BaseEngine.Engine.LoadLevelPackage(path, checkpoint)` or a `LevelDefinition`
opening a file, embedded resource or stream. `ReloadLevel` keeps the source;
file-backed save states require that file to remain available. See
[imported levels and game managers](../../docs/level-assets.md).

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

Resource IDs start at zero. A reference of `-1` represents an empty cell. Each map cell declares `tile`, `palette`, `flipped`, `mirrored` and `upLayer`. The palette bank is an offset in units of sixteen colors. Each layout can use one palette and up to 1024 maps in a 512 by 512 atlas. When any cell in the first map contains visible pixels in its selected palette bank, the loader reserves an empty map for the geometry used by empty layers, leaving capacity for 1023 package maps. A transparent native map zero keeps its original ID.

Entity aliases are listed in `XSharp/Engine/IO/LevelEntityLoader.cs`. They call the existing typed engine factories and preserve each entity implementation's current behavior. Standard aliases take an `origin` position and an optional `subid`. The historical exporter spellings `enemy_kamminger` and `boss_spirk_mandrill` are accepted together with `enemy_jamminger` and `boss_spark_mandrill`. Camera locks accept `boundingBox` and `extensions`, including the exporter's historical `boudingBox` spelling. Checkpoint triggers take an `id` and `origin`.

A checkpoint bounding box uses `origin`, `mins` and `maxs` positions. Optional `background`, `forceBackground` and `scroll` fields match the engine checkpoint data. Checkpoint zero is selected by default. The loader validates checkpoint triggers before constructing the world.

ROMExporter writes canonical palette names and creates a fresh archive on every
save. Imported native levels include shared graphics snapshots for checkpoint
and dynamic-property selectors; custom rooms without transitions need only their
base graphics. `original_object` events resolve through optional per-game content
modules. Every native event is also preserved as source metadata, including
events whose behavior is not yet implemented. Unknown authored entity aliases
and missing requested graphics states produce explicit errors.

Validation includes archive structure, missing references, ordered IDs, matrix sizes, pixel range, palette banks, collision bytes, entry duplication and resource limits. Resource validation and entity preparation precede world mutation. Graphics allocation errors release the texture being created, and level loading releases its loading flag on failure.

Run `dotnet test XSharp.Tests/XSharp.Tests.csproj` for package, atlas and headless world-loading tests.
