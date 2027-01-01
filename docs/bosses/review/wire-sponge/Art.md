# Wire Sponge artwork

The X2 boss package links the existing project sheet
`XSharp/Assets/Sprites/Enemies/Bosses/X2/Wire Sponge.png` as
`XSharp.Bosses.X2.Assets.WireSponge.png`. The source file stays unchanged.
The atlas uses the sheet's sprite pixels, with transparent blue and gray
background keys $5C8BB1 and $607070. Assembly and actor addresses below
refer to the supplied X2 USA image, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Values prefixed with $ are
hexadecimal. Pose numbers are decimal.

## Pose selection

The animation table at $2F:E932 contains 54 script offsets. The 113
assembly pointers at $0D:94EE cover all roles in group $3E. Each actor
plays the `Body` sequence at the raw assembly index. The default direction
is left. A hotspot marks the origin inside or outside the trimmed cut.

| Poses | Use |
| --- | --- |
| 0–41 | Body, throws, ascent, seed release, charge and hurt |
| 42–46 | Intact stance, hand details, vertical and horizontal hooks |
| 47–56 | Slash, split body, loose parts |
| 57–61 | Recovery |
| 62–63 | Horizontal and vertical links |
| 64–75 | Spin arcs and charge poses |
| 76–85 | Lightning and impact |
| 86–93 | Flash |
| 94–95 | Flying seed and small effect |
| 96–102 | Aura and sparks |
| 103–112 | Growth and seed direction variants |

$03:D63D, $03:D8BA and $03:D9A1 use the same group for hooks as the
body. $03:ED0D and $03:EEB9 select the link scripts. The direction
tables at $06:EA59 and $06:DF78 select the growth and subsequent seed
poses. $03:DC43 and $03:DCEE select lightning. The 192-pixel bolt starts
128 pixels above its origin. The initial 32-pixel bolt has that same
origin. Centering each cut independently would move the start point.

## Assembly and colors

$2A:B6FC and $2A:B702 load graphics $46 and $45. Decode the resources
at $21:B529 and $21:9D4C, respectively, as X2 compressed 4bpp tiles.
For the default actor, tile zero begins at the first tile of $45. For
poses 76–93 and 96–102, tile $48 begins at the first tile of $46.
For B211, $03:DA3B selects script $26 and $7F:8345 supplies attribute
$29, with zero tile bias. Pose 94 therefore reads tile $79 on the body
page. The 8 × 8 crop at (705, 418) has 52 opaque pixels. Using the
effect page here had selected a 36-pixel image at (47, 872).
`test_x2_sponge_thorns` checks the spawn and recomputes the atlas digest
from loaded VRAM and the two color rows.
Compose each assembly from last part to first, applying each horizontal
and vertical mirror flag before blending nonzero indices. Trim empty
margins while preserving the actor origin.

Palette descriptor $06:8501 supplies three rows at $05:B7A0 (body),
$05:B7C0 (dark) and $05:B7E0 (electric). The bolt starts from OBJ
palette bits $0A and toggles $06, selecting blue $0C on its first draw.
`WireSpongeAtlas.Dark` maps the electric colors to $101010. The charged
body swatch adds twelve red levels with saturation at 31. The same
fixed red value applies throughout the charging effect.

93 poses match direct crops of the supplied sheet. Twenty need assembly
in the unused top right of the temporary texture during precache.

* 28 uses the held-hook pose and the two raised legs.
* 42 excludes the slash seam that appears on the supplied split example.
* 55 and 56 reconstruct two small pieces without neighboring pixels.
* 76–84 alternate normal and mirrored $50 shaft, $52 tip, $54 short arc
  and $56 impact parts at the original offsets.
* 96–102 reuse isolated sparks from the lower left of the sheet.

## Charging color boundary

$04:A501 initializes $00CB to 12 for the fixed red component, clears
green and blue, and copies the HDMA channel descriptor at $06:C9DF into
$08DF. The channel targets CGADSUB ($2131). The pre-decrement timer in
$33 starts at 72. $04:A539 calls $04:A9B0 to write
`7E 00 <timer> 00 01 10 00` to $0962, and decrements the timer once
every four ticks when ($09CC & 3) is zero. The NMI path at $08:831D
copies this data into the HDMA table at $0912. The first 126 + timer
screen rows retain their original colors. Below those rows, bit $10
enables fixed color addition for eligible OBJ pixels. The boundary
moves from row 198 to row 139. At timer 12, $04:A55B disables the
channel and enables color addition across every row. $04:A5A2 clears
the effect on creation of the flash actor.

During precache, `Charge` captures the 55 possible boundaries on pose
34 and 51 on pose 35. The combined palette holds 15 ordinary and 15
red body colors plus transparency. Each successive frame replaces one
row from the bottom up, retaining the original anchor. `ChargeFrame`
uses the screen Y of the actor origin and the sampled counter. This
approximates the screen-space effect on the boss body only. Global
color math on overlapping sprites and exact scanline timing remain
unverified.

## Regression check

`X2WireSpongeAtlasTests.EmbeddedCropsAndPivotsMatchAllEncounterAssemblies`
decodes the embedded PNG, runs the runtime composition and compares all
113 cuts against the independently composed reference digest
`7A00EE314EF1B6EE5335040A7F268D061BC1AD6C20230859FAA34EC89BDAC0ED`.
For each pose in order, hash the width, height, hotspot X and hotspot Y,
then each pixel in row order. All fields are signed 32-bit little-endian
integers. Transparent pixels are zero, other pixels are $00RRGGBB using
the normal body and blue electric rows. This check covers static
geometry and pixels. Actor placement, timing, renderer blending and
overlap priority in an actual encounter still require live comparison.

`ChargeTracksScreenRowsAndSaturatesOnlyRedOnBothPoses` checks all
106 variants against independent saturated red arithmetic, including
transparent keys, a one-pixel camera offset, and the timer endpoints.
