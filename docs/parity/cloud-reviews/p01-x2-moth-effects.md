# P01 · X2 stage effects and wall poses

Continue from [the last Reploid draw](p01-x2-moth-last-hit.md).
All display numbers refer to scanout D, using CPU record D−1
and video memories D. No ROM, recording or dump is included.

## Neons

The first enemy burst occupies small slot $1838 on sheet $08.
The first two images have 208 and 812 opaque pixels and sit 13 pixels
above the centred fallback. Moving the whole effect still failed at
450 because the smoke masks differ. The packaged X2DefeatEffects
sequence already has the required indexed cells and palette
($0D:CABF..CB42). Select its cell by elapsed script ticks to preserve
the repeated $05. Images 05,06,05,07,08,09,0A,0B,0D last
1,2,3,3,3,3,3,2,2 ticks. All 22 displays from 444 through 465
match with the packaged art. Compact builds retain their fallback
with corrected pivots. Its smoke masks are still approximate.

See [wall poses](p01-x2-moth-walk.md#wall-poses) for the layer
checks at 541, 546 and 590.

## Burner

At 403, Disk Boy's shield in $0DD8 has +$27 = $80. The last draw
after $05:8EE3 uses attributes $2F. Clear the shield's hit flash on
break without changing its allocated slot or the surviving body.

At 404 the projectile impact sits at (168,147), small slot $1838,
dispatch $09 subtype $01. Script $2F:C6B2 selects sheet $17 images
00,01,02 for 4,2,1 ticks. The three assemblies at $0D:F07E,
$0D:F08F and $0D:F0A0 have 68,60,52 opaque pixels. The unflipped
weapon impact crops match at pivots (6,6), (7,7), (8,8), using
indices 11 and 1. The wall kick puff remains available to hosts
without those weapon cells.

## Coverage

Run X2MotionArmorTests, X2ExplosionTests, CommonEnemyIntegrationTests.DiskBoyShield,
X2ImpactArtTests and X2ImportedScanoutTests. Enable the imported
video cases with XSHARP_TEST_MOVIES, XSHARP_TEST_X2_NEONS_VIDEO
and XSHARP_TEST_X2_BURNER_VIDEO. See the
[resume guide](RETOMADA.md) for the rest of the fixture setup.

The 1 January focused Release run passed all 296 managed cases,
including all seven imported video intervals. This was a selected
suite, not the entire repository test matrix.

These are full RGB24 display matches before and after this batch,
relative to 3ce83d8a4. No previously exact display was lost.

| Recording | With player banks | Without player banks | Continuous prefix with banks |
|---|---|---|---|
| Neons | 791 → 846 of 917 | 725 → 777 | 1–626 |
| Burner | 634 → 646 of 797 | 515 → 521 | 1–419 |

The imported test enforces both prefixes and Neons 528–621 without
player banks. The totals are a local measurement across both full
recordings, not an assertion of complete video parity. At Burner
497–498, pixel (136,119) still differs from the expected yellow in
both modes. Without player banks there are residual differences in
the impact area at 404–408 as well.

## Next check

* Neons 627–687. Trace Heart Tank slot $1518, sheet $38. Compare
  poses 00–03 at 636,646,657,668 with attributes $28, tile offset
  $70 and lists $0E:FEBD, FECE, FEDF, FEF0. Check PlacedTankItem's
  visual offset and the lower edges of the last two crops. The
  first poses appear one pixel too high. Verify against Burner
  before changing any shared pickup code. Keep collision separate.
* Burner 420. Compare the surviving Disk Boy's flash ($0D18,
  attributes $21) separately from the shield's final draw.
* Later Neons checks include HUD 771–775 and movement at 857–858
  and 861–863. Keep both bank modes in the comparison.

## Contact evidence

After the CPU probe update in 62d187c62, rerun
`python -B tools/parity/native_contact_followup.py --write`
with local fixtures. On 1 January all 44 source cases reproduced
the same rows. Only the probe digest changed. Stores and rectangles
were 26/26 for X1, 26/23 for X2 and 10/10 for X3. The seven
native contact follow-up tests passed after the refresh.
