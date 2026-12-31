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

### Full armor during the two shots

[The private X2 capture](../../tools/parity/linux_x2_air_shot.py) uses
the first input of Basic Movements to enter stage 02. It stops the
movie, equips all four parts and uses controller input for the rest of
the run. BSNESv115+ at 100% and a separately paused run agree on all
823 presentations, the five memory domains, player updates and raw
OAM, CGRAM and VRAM for the first request of each of the 17 poses.
Both runs reported the same Waterbox warning on loading the starting
state and two X11 BadMatch messages. Those warnings did not change the
comparison. This is a separate experiment following entry.

The palette is OBJ row 1. The full 16-word row agrees with X2 USA
`$05:B100` or `$05:C2A0`. The following table associates each first
CPU request with the row seen one presentation later. The indices
use the same brown and white slots through both shots.

| Poses | First requests, in pose order | Requests showing the highlight |
| --- | --- | --- |
| 91–94 | 421, 422, 427, 429 | 429 |
| 95–98 | 444, 446, 451, 453 | 444 |
| 90, on landing | 459 | None |
| 82–85 | 723, 724, 729, 731 | 731 |
| 86–89 | 747, 748, 750, 755 | 747, 750, 755 |

The prepared lower body had a second problem. On image 95, the
16×16 piece at Y +4 and the boot below it are one pixel farther left
in helmet sheet `$18` than in sheet `$00` (`$0D:FE7A` and
`$0D:BE6F`). The same offset appears on the boot at Y +22 of image 96.
The image 95 leg overlay `$5F` also needs that shift, starting at
Y +2. The corrections apply while indexing the existing RGB cells.
The lower portion of these two bases and all four leg layers now match
the captured pivot-relative index maps. These checks do not assert
exact geometry for every upper-body piece or a final DX9 frame.

The packaged test runs the same two firing sequences in X2 stage 02
and with the X2 profile in Neon Tiger's stage. It checks all 15 visible
colors on the 17 requests. For updates 420–460 and 721–777 it compares
98 samples of relative X and Y (signed little-endian 32-bit values in
1/256 pixels), the arm image or zero, counter, phase and both stored
shot bytes against the native recording.

### Submitted player layers

On the first request of each image, the test now also captures all four
draws from the running player, in draw order. The common pivot is X's
integer pixel origin. The simulation retains its fractional position.
The test checks each visible palette lookup and the assembled indexed
planes. The comparison is against the actor decoded from OAM and VRAM,
before other objects such as the muzzle flash cover it.

In both stages all 17 complete 64 by 64 index maps match the recording,
including the landing and both ground shots. There are 9,785 opaque
samples in the assembled player. For the airborne follow-up the test
also compares all 16 component maps individually, including parts
hidden behind another layer. The motion, charge and palette checks are independent of these draw checks.

### Airborne helmet and torso

X2's second airborne shot uses sheet `$18` as the helmeted base and
`$5E` as the torso. The ordinary RGB atlas places some upper body samples
differently even after applying the lower-body shifts above. The two
missing layers now use the same indexed OBJ decoder as the dash. The
arm and leg layers already matched. At build time the X2 package reads
the corresponding pairs of transfers from the table at `$05:9609`
and both assembly lists selected through `$0D:8000`.

| Image | Descriptor | First transfer | Second transfer | Helmet | Torso |
| --- | --- | --- | --- | --- | --- |
| 95 | `$05:9A9E` | `$2C:89E0`, 416 B | `$2C:8B80`, 416 B | `$0D:FE7A` | `$10:AF09` |
| 96 | `$05:9AAA` | `$2C:8D20`, 448 B | `$2C:8EE0`, 416 B | `$0D:FE93` | `$10:AF0E` |
| 97 | `$05:9AB6` | `$2C:9080`, 512 B | `$2C:9280`, 384 B | `$0D:FEB0` | `$10:AF13` |
| 98 | `$05:9AC2` | `$2C:9400`, 448 B | `$2C:95C0`, 416 B | `$0D:FED9` | `$10:AF20` |

The two rows start at VRAM words `$6000` and `$6100`. All eight
transfers agree with the corresponding bytes in the following display.
The second row starts at tile 16 even when the first row is short.
The package retains this stride. Precache reads the prepared bank once
and replaces only the X2 helmet and torso layers for those images.
An X3 arm can still be equipped independently.

Without the X2 player bank, the existing authored cells remain available.
The fallback regression keeps the original colors and the prior geometry
for the full set of 17 poses. Fourteen match the source exactly.
The following differences apply only to that fallback.

| Airborne image | Extra opaque samples | Different index at an opaque sample |
| --- | ---: | ---: |
| 95 | 3 | 0 |
| 96 | 2 | 0 |
| 98 | 0 | 12 |

Run `linux_x2_air_shot.py` with `normal` and `paused` in two fresh
private directories. Supply `--movie`, `--rom`, `--cx4` and `--emulator`.
Run `compare` on the normal directory with `--paused` set to the second.
Set `XSHARP_TEST_X2_AIR_SHOT` to the parent of `normal` and `paused`
for [the optional comparison](../../tools/parity/test_linux_x2_air_shot.py).
