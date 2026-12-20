# Boomer Kuwanger presentation

Both placements in the supplied X1 USA image (SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`) use the same resources. The runtime reads an embedded image and generated tables in the optional X1 boss module. It does not need a ROM or another game's art.

## Resource chain

| Input | Verified source | Interpretation |
| --- | --- | --- |
| Object loading | $86:B2F4 (stage 07, set 10), $86:AF23 (stage 09, set 7) | Both records read `69 00 10 3C 01 40`. |
| Graphics | $86:F904 | ID $69 decompresses $1700 bytes from $A5:D797, producing 184 planar tiles. |
| Colors | $86:826F, $86:8659, $85:C4A0 | Offset $13C selects 64 bytes of BGR555. Body and horn take the first 16 colors. The trail takes the next 16 at $85:C4C0. Color 0 is transparent in each row. |
| Assemblies | $8D:9F9E..A01E | Assembly $75 has 43 poses. Each retains the signed part coordinates, flips, priority and 8/16-pixel size. The negative minimum X and Y give each frame's origin before mirroring. |
| Animation | $AF:D367..D4A1 | The 29 selector offsets share three-byte records. End markers use signed jumps relative to the displacement word. |
| Facing | $87:8AE7, $87:8F7E | Bit $40 represents right. The source poses face left. The unmirrored horn turns through its own script. |

The dash uses selector 13 or 26 with the horn away. Age 6 changes to pose 13 or 38 respectively. The trail reuses the body's pose with the second palette. Selector 21 reaches its throw event at age 38. Selector 22 animates the horn through poses 15 to 22 every 16 advances. Selector 23 freezes during the hold. Selector 24 reaches pose 29 at age 48. Selector 25 retains the breathing cycle without the horn.

## Regeneration

Run from the XSharp repository root, specifying the reviewed image in `XSHARP_TEST_ROM_X1`.

```powershell
$out = Join-Path $env:TEMP 'X1Kuwanger'
dotnet run --project EnemyExtractor -c Release -- --rom $env:XSHARP_TEST_ROM_X1 --x1-kuwanger-art --output $out
if ($LASTEXITCODE) { throw 'Extraction failed' }
Copy-Item "$out/Kuwanger.png" XSharp.Bosses.X1/Assets/Sprites/Enemies/Bosses/X1/
Copy-Item "$out/KuwangerArt.g.cs" XSharp.Bosses.X1/Controllers/
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X1KuwangerAtlasTests
```

The tests lock all 43 RGBA crops including dimensions and pivots, both color rows and the first 512 advances of every selector. The reference digests were derived with an independent planar decoder and script walk. When the supplied ROM is available, the tests also regenerate the sheet and compare decoded pixels and program bytes. Static evidence does not verify actual on-screen timing, flashing or OAM priority against a live fight.
