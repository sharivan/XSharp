# Passing traffic on the X1 highway

The small effects pool carries these noninteractive cars ($21). They are
separate from the Road Attacker enemy and its child. The first Intro
movie passes all three models, including two cars on different planes.

## Regeneration

Use the X1 USA image accepted by EnemyExtractor. Run the following from
the repository root, then build the X1 content module.

```powershell
dotnet run --project EnemyExtractor -c Release -- --x1-highway-car-art --rom "$env:XSHARP_TEST_ROM_X1" --output XSharp.Enemies.X1/Assets/Enemies
```

The initialization routine ($82:F54D in USA, $82:F554 in Rev 1) uses
bits 4 and 5 of the placement parameter to choose a model. The three
used selectors index $86:DE9B for graphics. The pose assembly starts at
$3A. The resource descriptors below belong to level 0, load set 0.
The table uses hexadecimal IDs.

| Model | Descriptor | Graphics | Assembly | VRAM word | Palette | OBJ bank | Image cycle |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Standard | $86:B647 | 39 | 3A | 14C0 | 9C | 5 | 0,1 |
| Compact | $86:B64D | 3A | 3B | 17C0 | 9E | 6 | 0,1 |
| Damaged | $86:B653 | 3B | 3C | 1BC0 | C0 | 7 | 0,1,2,1 |

The extractor writes three atlases and `HighwayCars.json`. Each frame
includes margins, origin and ordered OBJ rectangles. Their placement
changes even between neighboring frames of one model. The X1 content
module prepares the palettes and rectangles during level precache.
Each frame uses the existing $AF:BEDC–BEFD cycle and the existing
$80:D76A edge test. No ROM or file reads are needed during playback.

## Evidence and limits

* `X1HighwayCarTests` verifies the seven frame geometries and regenerates
  the embedded assets with the local source. `PassingCarsCheckThePlayerOnlyOnFirstDispatch`
  checks the selected animation and palette through the damaged car cycle.
* `test_x1_highway_cars.py` compares 16,065 opaque RGB555 pixels on the
  first normal-speed movie. It checks samples 306, 308, 352, 357, 416,
  419 and 462 on the next displayed image. The light controller reduces
  red and green by its current level and blue by half that level, rounding
  down and saturating each component at zero. Two damaged poses use
  partial, unobstructed entry views. Other samples show overlaps and
  uncovered differences along certain scanlines. These checks do not
  establish complete raster or sprite overflow parity.
* `carDrawState` compares the submitted source rectangles, pivots,
  mirroring, animation, visibility and palette by initialized slot.
  There are 408 observations over 220 updates containing traffic,
  including 19 draws split into separate pieces at the viewport edge.
  The motion and script checks also cover allocation before initialization.
