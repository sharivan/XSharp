# Import an Aseprite animation

The Windows level editor converts one sprite timeline into two files. The
`.xanim` manifest records frame rectangles, durations, pivots and named animation
tags. Its sibling `.png` holds the untrimmed frames. Keep the two files together.
The importer reads your files directly and does not launch Aseprite.

## Preview and import

1. Choose **File > Import Aseprite Animation...**. Drop one `.ase`, `.aseprite`
   or `.json` file on the dialog, or use **Browse** beside **Source**.
2. For a JSON export, leave **PNG override** blank to read the image named in
   `meta.image` beside the JSON. If that field is absent, the importer looks
   for the same stem with a `.png` extension. Browse for a local PNG to use
   a different file.
3. Choose **Save as**. For example, `Beacon.xanim` also creates `Beacon.png`.
   Use a fresh name for both files. A standalone JSON import suggests
   `Beacon.imported.xanim` to keep `Beacon.png` available as an input.
4. Optionally select **Set pivot for all frames** and enter X and Y in pixels
   from the top-left of the full canvas. Leave it off to use animated slice
   pivots. A **Columns** value of zero lets the importer arrange the frames.
5. Select **Preview**, choose a **Tag**, pause or replay it, and use
   **Previous** and **Next** to step through frames in tag order. Toggle
   **Show pivot** to inspect the origin. Preview uses the runtime
   frame sequence and writes no files. Changing the sprite, PNG, pivot or
   column count clears the preview. Preview again to inspect the new settings.
6. With a project open, optionally check **Add both files to ... as project
   assets**. Check **Place sprite** as well to put the animation on the map.
7. Choose **Import** to read the current source and write both files. The
   editor reports the frame count, frame size and tag count. Check **Output**
   for any import warnings.

### Include the animation in a level

Open a source project before importing and check **Add both files to ... as
project assets**. If the output name is still automatic, the editor suggests
`<project>.assets/animations/<name>.xanim`. A manually selected path is
preserved. The open project references the two exported files under
`animations/<name>.xanim` and `animations/<name>.png`. Existing asset entries
and source file references are protected, even when the linked file is missing.

**Place sprite** starts unchecked and is available only while attaching
both files. Choose **Preview** and select the tag you want the sprite to play.
When you import, the editor creates a `prop_sprite`, selects it, and opens
**Properties**. The sprite's pivot lands at the center of the visible foreground
area, snapped to the eight-pixel entity grid. If the view is entirely outside
the map, the editor moves to the nearest in-bounds grid point.

For `Beacon.xanim`, **Animation > AnimationAsset** is
`animations/Beacon.xanim`. **AnimationTag** stores the selected tag if it still
exists when the editor reads the source again. With no preview, or if the tag
disappeared, the sprite follows the first tag. The editor leaves the local tag
unset unless a blank override is needed to clear an inherited tag.
If the selected tag disappeared, double-click the warning in **Output** to
locate the imported sprite. An untagged timeline uses `Default`.

The map shows the first playback frame for the tag. Enable **View > Camera
preview** to animate it. With the map focused, press **P** to pause and **period** (`.`)
to step one simulation tick. To place another copy, press **Ctrl+Alt+X**,
search for `prop_sprite`, press **Enter**, click the map and choose the same
**AnimationAsset** in **Properties**. Each copy can play its own tag.

If your project maps the name `prop_sprite` to another runtime class, leave
**Place sprite** unchecked. Attach the files, then place a class that maps to
the runtime `prop_sprite` and select the asset in its properties.

Custom classes mapped to `prop_sprite` also get the animation pickers. They
show inherited values from the class or imported placement. Resetting the asset
removes both local overrides. Resetting the tag restores a compatible inherited
tag or follows the first sequence on the selected sheet.

The map uses the placed sprite's `Direction`, `DefaultDirection`,
`MirrorAnimationFromDirection`, `UpsideDown` and quarter-turn `Rotation`.
Without a direction override, a sprite faces its default direction (right). Set
`Animating` to false for a still pose. In camera preview, a sprite with
`Visible` set to false keeps a selectable marker. The editor shows its artwork
when camera preview is off. The preview uses the initial properties and does
not run gameplay inputs, entity outputs or proximity triggers.

Imported sheets contain RGBA pixels. Indexed sources use each source frame's
palette during conversion. While `AnimationAsset` is set, `AnimationTag` selects
the starting sequence. The inspector hides legacy animation selectors and
`PaletteName`. Their values remain stored for use if you detach the animation.

Use **Ctrl+S** to save and **Ctrl+B** to build the `.xlevel`. One undo removes
both references and the optional sprite. The exports remain on disk. **Save As**
copies attached assets into the new project's asset directory. If export
succeeds and attachment fails, the dialog reports the two paths.

### Load the animation in a custom sprite

The built-in `prop_sprite` needs no custom code. For a custom sprite, register
the sheet during per-level precaching or in the level's `OnLoaded` callback.
These methods belong in an existing `Sprite` subclass using
`XSharp.Engine.Graphics`. Suppose the source has two tags named `Idle` and
`Pulse`.

```csharp
[Precache(PerLevel = true)]
public static void Prepare() =>
    Engine.PrecacheLevelSpriteAnimation("Beacon", "animations/Beacon.xanim");

protected override void OnCreate()
{
    base.OnCreate();
    SpriteSheetName = "Beacon";
    SetAnimationNames("Idle", "Pulse");
}
```

The first supplied name is the initial animation. Use the exact tag names
from the preview. Retrieve the sheet later with
`Engine.GetSpriteSheetByName("Beacon")`. For a pair packaged in a mounted
asset assembly, call
`Engine.PrecacheSpriteAnimation("Beacon", "Sprites/Beacon.xanim")` during
`[Precache]`. The assembly path is relative to the mounted asset root.

## Batch conversion

Run these PowerShell commands from the repository root with the .NET 9 SDK.
The DLL invocation keeps standard output, standard error and the exit code
available to the calling script. Substitute paths to your own files.

```powershell
dotnet build XSharpLevelEditor
$editor = '.\XSharpLevelEditor\bin\Debug\net9.0-windows7.0\XSharpLevelEditor.dll'
dotnet $editor --import-aseprite '.\Art\Beacon.aseprite' '.\Converted\Beacon.xanim'
if ($LASTEXITCODE -ne 0) { throw 'Beacon import failed' }

dotnet $editor --import-aseprite '.\Art\Pulse.json' '.\Converted\Pulse.xanim' --pivot 8 16 --columns 4
if ($LASTEXITCODE -ne 0) { throw 'Pulse import failed' }
```

| Option | Effect |
| --- | --- |
| `--image <file.png>` | Select the PNG for a JSON export. Use a bare filename beside the JSON or an absolute local file path. |
| `--pivot <x> <y>` | Set both pivot coordinates for every frame. Signed whole pixels are accepted within engine bounds. |
| `--columns <count>` | Force a positive column count up to the number of frames. Omit for automatic layout. |
| `--overwrite` | Allow replacing the output pair. The source and the JSON input PNG remain protected. |
| `--help` | Show usage when placed immediately after `--import-aseprite`. |

The command runs without opening the editor or changing a project. It cannot
check an open project's references. Use `--overwrite` only for files intended
for regeneration. A successful conversion exits with `0` and emits one JSON
object with `ManifestPath`, `SheetPath`, `Width`, `Height`, `FrameCount`,
`TagNames` and `Warnings`. Conversion or file errors exit with `1`. Invalid
command syntax exits with `2`. Errors go to standard error.

## Preparing sources

- Native files support RGBA, grayscale with alpha and indexed pixels, including
  linked cels. Convert tilemap layers to image layers first. Reference layers
  are excluded. External files, custom color profiles and gamma corrections
  are ignored. Precise cel bounds use integer pixel positions.
- For JSON, export a single timeline as an array or hash with one PNG. Keep
  all frames in timeline order, include durations in milliseconds, and include
  tags and slices for animation ranges and pivots. Trimmed frames require both
  `sourceSize` and `spriteSourceSize`. If present, `meta.size` must match the
  PNG. Supply a plain filename in `meta.image`. Directory traversal, network
  paths and symbolic links are rejected for the companion image.
- The importer prefers a pivot-bearing slice named `pivot`, then `origin`,
  then the first slice with pivot keys. Without an applicable key the pivot
  defaults to the frame center. A user override takes priority over all keys.
- With no tags the importer creates a looping `Default` sequence for the whole
  timeline. Named tags preserve forward, reverse and ping-pong directions.
  A positive ping-pong repeat count measures directional passes. The
  manifest stores source durations in milliseconds. Playback rounds the
  cumulative duration of the requested passes, or one continuous loop, to
  60 ticks per second. A 42 ms frame followed by an 8 ms frame takes three
  ticks, two for the first frame and one for the second. Reversing the tag
  swaps those holds. If the rounded duration is shorter than the number of
  frame visits, each visit still gets one tick.
- Keep the canvas and sheet within 8,192 pixels per axis. The reconstructed
  frames together and the packed PNG sheet each have a 16,777,216-pixel limit.
  If a chosen column count cannot fit the sheet, use automatic layout.

## Regression checks

```powershell
dotnet test XSharp.LevelEditing.Tests --filter 'FullyQualifiedName~Aseprite|FullyQualifiedName~SpriteAnimation|FullyQualifiedName~DesignerSourceTests'
dotnet test XSharp.Tests --filter 'FullyQualifiedName~SpriteAnimationRuntimeTests'
dotnet build XSharpLevelEditor
dotnet .\XSharpLevelEditor\bin\Debug\net9.0-windows7.0\XSharpLevelEditor.dll --self-test-aseprite
Get-Content "$env:TEMP\xsharp-editor-aseprite-smoke.log"
```

Run the editor’s full `--self-test` command to check map drawing, selection,
rotation and the animation pickers for mapped classes. It also runs the
focused Aseprite smoke, which uses a synthetic two-frame JSON timeline
and two PNGs. It exercises CLI validation, source protection, preview
selection and invalidation,
placement with a selected, absent or stale tag, viewport clipping, selection,
undo, redo and project persistence. Managed tests exercise conflicts and
package loading. These checks do not launch the Visual Studio designer or a
rendering backend.
