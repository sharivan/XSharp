# Player colors with a weapon selected

## Stag and Speed Burner

The X2 palette selector [at $08:C400](native-code/x2/x2-buster-storage.md)
adds the selected weapon byte to $100. Speed Burner uses selection $10
and program $110. During charge, [the timer at $08:BE18](native-code/x2/x2-shared-08be18.md)
continues to alternate a highlight with the selected weapon. A weapon
selection can be correct even if the input to the palette lookup is wrong.

The static player row in the shared atlas uses RGB (224, 224, 224) at
index 1. The X2 player program instead puts SNES $048E, RGB (112, 32, 8),
at index 1. X2 uses index 13 for both whites in the common artwork.
The generic cropper discarded brown pixels as transparent. It also
assigned the darker white to the brown slot when a weapon was selected.

Comparing the first standing cell of `Sprites.X.ArmorAtlas.png` with
`CapsuleWaitX2` exposed 120 differing input pixels across the four source
layers. The native packet includes the layer pivots and distinct color
indices. Each comparison uses the corresponding pivot before compositing.

| Layer | Missing brown pixels | White pixels assigned to brown |
| --- | ---: | ---: |
| Helmet and base | 5 | 30 |
| Arms | 12 | 7 |
| Legs | 12 | 35 |
| Body | 4 | 15 |

The renderer now prepares X2 indices once from the RGB sources. The
unhelmeted base has its own X2 crop. Returning to the Buster restores
all 15 visible colors of program $100 at $05:B100. Already indexed dash
and extracted arm poses retain their own indexing. The pilot uses its
existing separate brown swatch. The source textures and files stay intact.

## Coverage

`PlayerWeaponPresentationPaletteTests` compares the Speed Burner draw
calls with and without the helmet, without armor and after re-equipping.
It also checks the private pilot projection after returning to the Buster.

A separate test reads every packaged special weapon profile and the
corresponding palette. It checks each visible color, palette selection,
the four armor draws, removing and replacing the body, 96 visits holding
Shot and return to the Buster. The 17 profiles comprise four X1 weapons,
five X2 weapons and eight X3 weapons. Bubble Splash uses its prepared
binary. The other weapons read JSON rows. X3 preserves its existing
exchange of indices 1 and 13.

These are device-free tests with production palette lookup, armor
selection and draw submission. They do not show that the reported Stag
screenshot arose from a stale selection. The selected row was already
present on all four submissions. The exact pixel comparison covers the
first standing image. Additional poses, mixed equipment, the other
capture states and the final Windows render still need comparison.

## Airborne second shot

The X2 USA table at `$2F:A222` points selector `$42` to `$2F:A3C8`
and buffered selector `$36` to `$2F:A3B4`. Both scripts visit images
95, 96, 97 and 98. After the deferred entry the successive images last
2, 5, 2 and 12 ticks. The attack flag is on the first tick of image 97.
The terminal marker retains image 98.

For these four poses [the X2 native layers](armor-poses/x2-native-layers.json)
supply the blue player and the arm. The three remaining parts still use
the authored RGB panel. Across those twelve crops, the ordinary conversion
dropped 180 brown pixels and assigned 230 whites to the brown slot. The
X2 mapper now also indexes shared layers for the firing sheets. The
already indexed layers keep their original loader and pivots.

`X2AirShotArmorTests` loads stage 08 of X3 with the X2 profile. It checks
both scripts and the actual padded textures against the source pixels
and palette program `$100` at `$05:B100`. It also checks the native arm
and all four native parts of image 94 against their indexed artwork.
The image and palette checks use the packaged assets. They do not certify
the geometry of those twelve fallback crops against a full-armor PPU
capture or compare the final DX9 image.
