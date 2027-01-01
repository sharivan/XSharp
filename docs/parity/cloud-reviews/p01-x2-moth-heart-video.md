# P01 · Heart Tank and wall effects on the two X2 entrances

The [previous comparison](p01-x2-moth-effects.md) stopped at Neons
627 and Burner 420. Display D is paired with low RAM D−1 and video
memories D. The captures are private. These comparisons use the
complete 256 by 224 RGB24 buffer at each display, including holds.

With player banks, X2ImportedScanoutTests now checks all 917 Neons
and 797 Burner displays, up from 846 and 646 exact matches in the
previous sweep. All 1,714 passed. The image hashes and movie inputs
remain unchanged. Without player banks, seven intervals are covered.

## Heart Tank

Slot $1518 selects sheet $38 with attributes $28 and tile offset $70.
Use extract_player_armor_pose_map.native_pixels at the following Neons
displays, with the integer slot position relative to the published camera.

| D | Pose | Assembly | Top | Opaque pixels |
|---|---|---|---|---|
| 636 | 00 | $0E:FEBD | −8 | 158 |
| 646 | 01 | $0E:FECE | −7 | 142 |
| 657 | 02 | $0E:FEDF | −6 | 116 |
| 668 | 03 | $0E:FEF0 | −7 | 142 |

The shared sprite was one pixel high. After translating it, the last two
crops still differed at eight and seven pixels on their top two rows.
X2HeartTankArtTests hashes the four rendered crops in a 16 by 17 slot
window, BGRA with zero transparency, using the shared atlas colors for
the corresponding OBJ indices. Each pose lasts 11 ticks. Only the X2
placed pickup draws the new frames. The original hitbox, trajectory,
slot clock and other two games retain the shared sequence.

The first art pass fixed Neons 627–687. The video tests still failed
at 771 and Burner 695. Both $09FF and $1FD1 read 26, 27, 27, 27, 27,
28, 28 starting one display before those failures. $01:E4CA..E501
increments both during the hold. Refresh the meter directly at each
grant while leaving the actor and HUD clocks suspended.

## Armor layers

Use the [walking procedure](p01-x2-moth-walk.md) with these additional
assemblies. Reflect x to −1−x for attributes $22 to compare with the
right-facing atlas. X2MotionArmorTests covers all three layers per pose.

| D | Cell | Pivot | Attributes | Helmet, arms, boots | Counts |
|---|---|---|---|---|---|
| Neons 857 | Walking 12 | 164,128 | $22 | $0D:F3DE, $10:A688, $10:B032 | 423,61,151 |
| Neons 861 | Walking 16 | 159,128 | $22 | $0D:F41C, $10:A69A, $10:B03C | 566,93,214 |
| Burner 425 | ShootJumping 3 | 128,132 | $62 | $0D:F717, $10:A7E9, $10:B1FA | 445,130,157 |

The helmet base for image $0A includes the unarmored boot. Its 23
occluded pixels also need index 8. No arm or boot layer changed.

## Burner

At 420 the surviving Disk Boy has $0D18 +$27 = $8F, with $21
attributes for one draw. Its crystal takes over at 421 with $2F.
Receivers using the mode 06 presentation restore their palette there.
The broken shield at 403 continues to use its ordinary colors.

The [magnetic transfer](p01-x2-moth-magnetic-transfer.md) was correctly
queued but never applied to the foreground. VRAM bytes $5000..51FF
hold page zero initially. Page one first appears at 459. The pages
alternate every two displays through 483, then page one remains
resident after release. The original map table at $18:9D20 references
tiles $180..18F in 18 maps. The second page is a one-row shift with
a new bottom row from the same packaged tiles. Check both full sets
of maps, adjacent static cells, flips and release in
X2MagneticTransferScrollsOnlyTheFieldTilesAndLeavesTheLastPageResident.

After the transfer correction, only (136,119) at 497 and 498 differed
with player banks. The $1838 kick uses $17:00 at (142,116) with
attributes $64. Its four OAM entries 47–50 precede the player's boots.
Assembly $0D:F07E is exactly the 68 opaque pixels of the weapon impact
cell when mirrored about its (6,6) pivot. Both flip directions are
tested. This flash still runs script $2F:C728. Ordinary weapon contacts
retain $2F:C6B2 and do not use the kick's facing.

## Reproduction and remaining checks

Enable XSHARP_TEST_MOVIES, XSHARP_TEST_X2_NEONS_VIDEO and
XSHARP_TEST_X2_BURNER_VIDEO as in the [previous note](p01-x2-moth-effects.md).
Run X2ImportedScanoutTests with the native camera bounds and the
indexed stage renderer. Keep the cases without player banks separate.
The last full sweep before the wall flash correction matched 835/917
in Neons and 651/797 in Burner without those banks. The next missing
bank comparisons start at 261 and 260. The fallbacks and Slope Jumps
remain separate investigations.

Do not register these as fully verified movies. The screen check
begins after stage startup. Frame zero, hidden actors and unmeasured
machine state still require independent comparisons. For CPU order,
retain the paired task source described in the
[submission review](p01-x2-moth-pending-order.md).

## Adjacent controls on 1 January

A stale private link prevented the X3 Catfish Heart Tank staging test
from opening its input. Rebuilt the isolated BSNES captures of Catfish
Heart Tank, Neons to Heart Tank and Climbing to Body Armor from the
approved local inputs. The low RAM checks reproduced 482, 702 and 1,364
records respectively. X2 Basic Movements supplied 6,843 records for the
held direction parser. The emulator reported the known Waterbox hash
and X11 BadMatch warnings. The recovered fixtures passed the digest
checks. No private input or output belongs in either repository.

Use Python 3.14 for x3_camera_work.py because the state reader imports
compression.zstd. With private output in XSHARP_TEST_X3_CLOCK the HC,
NC and AC exports reproduced 481, 701 and 1,355 visits. AC --dialogue
reproduced 307 bus records. X3CameraSequenceTests checks these exports.
Keep the [Frost Shield fork controls](p02-x3-clock-fork.md) separate.
Those six exports were again byte-identical under 3.12 and 3.14.

## Validation

The final focused Release selection passed 499 of 499 tests without
skips. It included the nine imported video cases, armor, pickups, Disk
Boy, Crystal Hunter, magnetic and volcanic tile transfers, X1 and X3
movement controls, Basic Movements, Catfish camera sequences, Frost
Shield admission and clock evidence. For the Basic Movements replay set
XSHARP_TEST_X2_BASIC_SCENE to the private scene-memory.bin or its parent.
The earlier missing Catfish source and the two omitted capture cases
were resolved before this run. The full repository matrix was not run.

The following independent CPU and adapter selection passed 26 tests
with Python 3.14 from tools/parity.

```sh
python3.14 -B -m unittest test_movie_scene_magnetic_x2 test_x2_magnetic_field_work \
  test_x2_magnetic_scrap test_x2_disk_boy_guard test_x2_disk_boy_ascent \
  test_movie_scene_disk_shield_x2 test_x2_burner_crystal
```
