# X1 Intro portrait artwork

The [actor trace](dialogue-portraits.md) describes the positions and scripts.
The [normal-speed Vile capture](frame-advance-vile.json) also establishes the
display sample. Numbering starts at zero, including the initial state.
The portrait in WRAM sample *n* appears in PNG *n + 1*.

The USA Rev 1 assembly table entry at `$8D:816E` points to `$8D:A18D`.
The first nine pointers below select the poses used by the Intro scripts.
Each crop is 32 × 32, with origin (16, 16). The atlas is already oriented
as seen on screen, including X facing right.

| Image | Assembly | Existing sheet | Crop left, top | Screen left, top | Matching PNGs |
| ---: | --- | --- | --- | --- | ---: |
| 0 | `$90:F025` | X | 798, 2992 | 48, 88 | 16 |
| 1 | `$90:F036` | X | 832, 2992 | 48, 88 | 0 |
| 2 | `$90:F04B` | X | 866, 2992 | 48, 88 | 4 |
| 3 | `$90:F064` | X | 900, 2992 | 48, 88 | 20 |
| 4 | `$90:F07D` | Vile | 179, 80 | 176, 72 | 132 |
| 5 | `$90:F08E` | Zero | 6, 236 | 176, 88 | 253 |
| 6 | `$90:F09F` | Zero | 74, 236 | 176, 88 | 0 |
| 7 | `$90:F0B8` | Zero | 108, 236 | 176, 88 | 0 |
| 8 | `$90:F0D1` | Zero | 40, 236 | 176, 88 | 18 |

Vile appears in PNGs 1082–1213, X in 2293–2332 and Zero in 2333–2603.
All 453,632 pixels across the 443 visible samples agree in RGB555.
Three poses have static evidence only. Compared with image 0, image 1 adds
tile `$48` at (16, 24) in crop coordinates. Compared with image 5, images
6 and 7 add eyelid tiles `$4A/$4B` and `$48/$49` at (7, 11) and (15, 11).
Image 8 is the mouth at (12, 22), tile `$4C`. This explains why Zero's second
atlas cell belongs last in the sequence.

`IntroPortraitArt` loads the existing `Sprites.X.ArmorAtlas.png` from
`XSharp.Assets.Common` and the two existing enemy and NPC resources in
`XSharp.Enemies.X1`. X needs a portrait palette containing gray `#808080`.
Vile and Zero reuse the color tables of their gameplay art. All three have
separate palette names so dialogue can prepare them independently.

## Recheck

Set `XSHARP_TEST_X1_INTRO_VIDEO` to the parent of `6/normal` and run
`python -B -m unittest tools.parity.test_x1_intro_portrait_pixels`. This checks
the normal capture against its receipt, scans all enemy slots for visible
`$3C` records and compares every displayed crop. The C# tests in
`X1IntroPortraitArtTests` check sequence order, origins and color coverage
without requiring the movie or ROM. These checks cover the source art and
its coordinates. A separate renderer test is needed to detect occlusion or
palette changes after composition.
