# Editor viewport rendering

The map canvas (foreground, background and camera preview), scrollable tile
palette and pixel/resource editing canvases use **hardware Direct2D** by default.
This is an editor adapter; the shared level-authoring API remains independent of
WinForms, Direct2D and the gameplay render backend.

Tiles and entity images are uploaded once per viewport and graphics-resource
generation. Panning, zooming, selection and ordinary document edits reuse those
textures. Palette/resource changes invalidate the affected image generation.
Device loss and window-handle recreation release target-bound resources before
creating another target. Resizing retains image caches. Sprites use nearest-neighbor
sampling and premultiplied alpha; vectors and labels use Direct2D/DirectWrite.

The HWND target explicitly requests `RenderTargetType.Hardware`. If hardware
creation is unsupported, the viewport falls back to GDI+. To force that fallback
for troubleshooting, start the editor with:

```powershell
$env:XSHARP_EDITOR_RENDERER = 'gdi'
```

Unset the variable to restore the default. The Visual Studio Designer and
`WM_PRINTCLIENT`/`DrawToBitmap` use the software path, so form design, printing
and bitmap exports do not depend on a live GPU window. Standard WinForms controls
and owner-drawn resource-browser list rows remain WinForms/GDI controls.

Document notifications are coalesced until the active property/output edit returns.
Tile categories are rebuilt only when the tilemap preview or tile-definition assets
change. Ordinary entity/tile/history edits preserve the active tile filter and CPU
image cache; unchanged asset lists are not cleared and repopulated.

## Validation

```powershell
dotnet build XSharpLevelEditor/XSharpLevelEditor.csproj
dotnet test XSharp.LevelEditing.Tests
& XSharpLevelEditor/bin/Debug/net9.0-windows7.0/XSharpLevelEditor.exe --self-test-rendering "$env:TEMP/xsharp-editor-hardware.log" --require-hardware
& XSharpLevelEditor/bin/Debug/net9.0-windows7.0/XSharpLevelEditor.exe --self-test "$env:TEMP/xsharp-editor-workflows.log"
```

The rendering test requires actual hardware presentation in the map, tile palette
and resource canvas when `--require-hardware` is specified. It checks cache reuse,
resize, target recreation, category/filter stability and software bitmap printing.
An additional Direct2D/WIC readback checks nearest-neighbor texels, semitransparent
alpha, transformed clipping, save/restore and mirrored sprites. WIC readback is an
offscreen pixel correctness check, separate from the HWND hardware assertions.
The same test can be rerun with `XSHARP_EDITOR_RENDERER=gdi` and without
`--require-hardware` to validate the fallback.

On the development machine, all three hardware targets and the forced software
path passed; the shared authoring suite passed 54 tests and the editor workflow
suite passed its 197-entry catalog and editing regressions. No measured speedup
percentage or live user-project performance guarantee is inferred from those tests.
