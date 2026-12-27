# Importing a Tiled map

1. Save an **orthogonal** map in Tiled as `.tmj`, `.json` or `.tmx`. Keep any
   external `.tsj`, `.json` or `.tsx` tilesets and PNG files in the map folder
   or its subfolders. Each relative path starts at the file containing it.
   A tileset in `sets/` can use `../art/terrain.png` inside the same map tree.
2. In XSharp Level Editor, choose **File > Import Tiled map...**, select the
   game and choose an unused `.xproject` name. Its sibling `.assets` path
   must also be unused. The editor checks the runtime package before saving.
3. Review **Output** for conversion warnings. Check the foreground collision,
   spawn and object placement before playtesting. Save edits in the new project.
   Keep its `.assets` directory alongside the `.xproject` when moving it.

The conversion is one-way. The original Tiled files stay intact. Each
tileset PNG is copied into `images/` under the new asset directory. The
editable palette, 8 × 8 tiles and 16 × 16 maps are generated from **placed**
tiles, including their flips and offsets. Identical pixels with identical
collision share a map. Unused sheet regions remain available in the PNG.
Changing that PNG does not regenerate the indexed resources.

## Grids and artwork

- Define each tileset inline or reference an external file with `firstgid`
  and `source`. For an external tileset, keep its images, tile definitions,
  offsets and properties in that file. Import stops if these declarations
  appear alongside `source`, if a JSON field repeats in the same object, or
  if an XML tile has duplicate animation or collision groups.
- Use PNG atlases, [image collections](https://doc.mapeditor.org/en/stable/reference/tmx-map-format/#tileset)
  or a mix of the two. Collections can have gaps in their local IDs. A
  painted tile, active tile object or animation frame must reference an
  existing image. The importer records the original IDs in `metadata.tiled`
  and saves each PNG under `images/`. Atlas margins, spacing and transparent
  RGB keys are supported. Individual image crops require adjustment in Tiled.
- By default, the tile keeps its native size and sits at the bottom left of
  the map cell. Flips act on the artwork before padding. A diagonal flip
  swaps the displayed width and height, following
  [Tiled's transform order](https://doc.mapeditor.org/en/stable/reference/global-tile-ids/).
  A painted tile must fit its cell after transformation. Larger images
  can still supply object anchors or animation frames.
- To resize tiles to the map grid, set `tilerendersize` to `grid` in the
  tileset. The importer uses nearest-neighbor sampling. The default
  `fillmode` of `stretch` fills both axes. With `preserve-aspect-fit`,
  artwork is centered and unused space stays transparent.
- Smaller or larger map cells are assembled into 16 × 16 maps with
  transparent padding at partial edges. Partial alpha uses
  a threshold of 128. Each 8 × 8 tile can use up to 15 opaque colors. An
  import can use up to 16 palette banks, 1,024 distinct indexed tiles and
  1,023 distinct maps plus the reserved transparent map.
- Both [JSON layers](https://doc.mapeditor.org/en/stable/reference/json-map-format/)
  and [TMX layers](https://doc.mapeditor.org/en/stable/reference/tmx-map-format/)
  accept arrays or CSV as appropriate, plus base64 data with no compression,
  zlib or gzip. TMX also accepts individual `tile` elements. Resave zstd
  layers in a supported encoding.
- Negative chunk coordinates and gaps are preserved. Infinite grids become
  finite at the combined tile layer bounds, with up to 15 pixels of extra
  padding on the left and top to align collision or animated cells. Finite maps expand
  to retain offset layers and keep the original grid aligned. Objects share
  the same translation. The original pixel origin and layer names are in
  `metadata.tiled`. Object placement alone does not enlarge the grid.
- Layer groups flatten in source order. Visibility, locking, opacity and
  offsets accumulate down the hierarchy. A tile layer's final offset must
  land on whole pixels. Object coordinates may be fractional.
- Per-tileset drawing offsets and nonorthogonal maps
  require conversion in Tiled first. Warnings identify skipped image layers,
  tint, blend modes, parallax and terrain rules. The map background color
  remains in metadata only.

## Choosing collision and drawing order

Name the gameplay layer `ForegroundLayout` or `Foreground`. Name the main
background `BackgroundLayout` or `Background`. Without a named foreground,
the importer takes the first eligible tile layer outside the background
that is below actors. If needed it creates an empty foreground. Layers
before an explicit foreground normally become background grids. The native
renderer draws each base layout before its extra grids, with separate
passes for graphics below and above actors.

The editor opens the foreground tab even when the first Tiled layer is a
background. In Camera Preview, visible background grids remain visible when
their base grid is hidden. Imported checkpoints and new checkpoints use
`scroll` bit `0x02` to keep both layouts aligned as the camera moves. This
matches [Tiled's default parallax factor of 1](https://doc.mapeditor.org/en/stable/manual/layers/#parallax-scrolling-factor).
Custom parallax factors produce a warning and use the same default.

| Where | Custom property | Effect |
| --- | --- | --- |
| Map | `name` (string) | Overrides the map filename as the level title. |
| Map | `stageId` (integer) | Sets the native stage ID, from 0 to 65535. Default 8. The game selected during import takes precedence over a `game` property. |
| Extra layer or group | `parentLayout` (string) | Selects `ForegroundLayout` or `BackgroundLayout`. |
| Extra layer or group | `aboveActors` (boolean) | Draws an additional grid in the upper pass. |
| Tile | `solid` (boolean) | True selects solid block collision `0x3B`. |
| Tile | `collision` (integer) | Selects an explicit native code from 0 to 255. |

Choose one collision property per tile. With neither property, a single
rectangle becomes a solid block if it fills the entire map cell after
scaling. Other shapes generate a warning. Only **ForegroundLayout** supplies
gameplay collision. A native 16 × 16 cell needs one collision code covering
the whole cell. Partial or conflicting coverage stops the import. Graphic flips
keep the authored code, so review slope and conveyor orientation.

## Animating foreground tiles

1. In Tiled, select the tile you intend to paint. Open the
   [Tile Animation Editor](https://doc.mapeditor.org/en/stable/manual/editing-tilesets/#tile-animation-editor),
   add frames from that tileset in playback order and set each duration in
   milliseconds. Save both the tileset and the map.
2. Paint the **animated tile** on `ForegroundLayout`. Its collision and flip
   flags apply to every frame. A frame may use any local tile in the same
   tileset. Frames render at the placed tile's size or the map grid size
   when grid rendering is enabled. The tileset's fill mode applies.
3. Import the map. The initial foreground shows the first frame. Each
   changing sequence produces an `env_map_animation` controller with the
   imported `ReplacementTilemap`. Playback loops at the authored durations,
   retaining the fractional part of an update across frames and loops. The
   renderer samples the timeline at 60 updates per second.

Use tiles whose width and height are multiples of 16 pixels and keep the
combined layer and group offsets aligned to the native 16-pixel grid. A
32 × 16 tile yields two synchronized cells. Constant cells use the first
frame without a controller. Background, extra or unaligned grids keep the
placed tile's own image without animation and generate a warning.

The controller stores `Frames` as alternating native map IDs and durations
in milliseconds. `Cells` alternates X and Y pixel offsets relative to its
origin. Repeated placements with the same transform share a controller,
up to 2,048 positions each. Longer lists are divided across controllers.
A frame lasting over 65,535 ms uses consecutive holds of the same map.
The limit is 2,048 map/duration pairs after splitting. Animated positions
must fit the engine's signed coordinate range, up to 32,752 pixels on
either axis. If you move, repaint or remove an animated foreground tile,
keep its controller's offsets and first map consistent with the edited grid.

## Placing objects

Set a Tiled object's class to an editor classname such as `logic_timer` or
`trigger_once`. The importer checks `xsharp.classname`, `classname`, `class`
and the legacy `type` in that order. An alias such as `Custom.Clock` can use
the property `runtimeClass` set to `logic_timer`. The object's name supplies
`targetname` unless overridden. Use typed custom properties for entity
keyvalues. Object references can point to other layers.

- A tile placed as an object uses its anchor as a point. It
  [inherits its class and custom properties from the tile](https://doc.mapeditor.org/en/stable/manual/custom-properties/#tile-property-inheritance).
  The object's own class and properties take precedence. Tile properties
  `solid` and `collision` apply to the grid only. Painting the same tile on a
  tile layer never instantiates its object class. Include class defaults in
  the map or tileset. The importer does not load a `.tiled-project` file.
- `spawn`, `player_spawn` and `info_player_start` set the initial spawn and
  checkpoint zero. `checkpoint` adds a restart point. Use `checkpointId` or
  `id` to specify a unique consecutive number from 0 to 255. Otherwise new
  checkpoints take the next available number in map order.
- `spawnX`, `spawnY`, `cameraX` and `cameraY` on markers use layer-local
  pixel coordinates. A marker rectangle supplies camera limits.
- Rectangular triggers supply a hitbox. A `trigger_camera_lock` rectangle
  supplies a bounding box and can use `MinimumX`, `MinimumY`, `MaximumX`
  and `MaximumY`.
- For an output, set a string property such as `OnTimer` to
  `console:Print::0.125:1`, or use an `outputs` JSON string such as
  `[{"output":"OnTimer","target":"!self","input":"Disable","once":true}]`.
  A numeric target resolves a Tiled object ID. Strings use XSharp selectors.

The importer retains the original object groups in `metadata.tiledObjectLayers`.
Hidden, untyped, unrecognized, rotated, template, text and unsupported shaped
objects remain inactive with warnings. Inherited tile definitions are stored
in `metadata.tiledObjectTiles` by global ID with the flip flags removed.
File properties and templates never load external resources.

## Headless use and limits

```csharp
using XSharp.LevelEditing;

var result = TiledMapImporter.Import("source/room.tmj", "build/room.xproject", "X2");
foreach (string warning in result.Warnings)
    Console.WriteLine(warning);
ProjectCompiler.Build(result.Project, "build/room.xproject", "build/room.xlevel");
```

The importer accepts up to 32 MiB per source file and 128 MiB combined.
It rejects absolute resource paths, URLs, links, junctions and references
outside the map tree. The total PNG budget is 16,777,216 decoded pixels.
The map may reference up to 4,096 images, 256 tilesets and 256 layers including groups.
The project permits 4,096 cells per axis and 1,048,576 cells per layer.
Both the source grids, including chunk gaps, and the assembled project
grids have separate totals of 4,194,304 cells. Object layer metadata is
limited to 4 MiB, including inherited definitions counted per placement,
and 16,384 source objects. Runtime limits include 1,788
entities and 4,096 outputs.
