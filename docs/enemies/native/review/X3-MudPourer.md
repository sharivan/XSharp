# X3 Mud Pourer (event 3F)

Verified against the supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`, packet `x3/3f-mud-pourer`. The $07:F989–FBDA controller span has SHA-256 `168aca4e8dacb5fc4cd258d1fe8d2fb342a53ce6e4f370d8fcf1fae3eb597140`.

- $07:F99B overrides the initial $06:E3C4 enemy row with 16 HP and zero damage. The active dispatch calls contact helper $04:CB31 only during descent and spread. It has no ordinary weapon collision pass. $06:C6CB and $06:C6D5 describe the two contact shapes.
- $07:FA10–FA49 decrements two signed counters. Counting the first arm update as 1 gives warnings at 2, 13, 24, 35, 46 and 57. The next expiry selects growth at 68. The $3F:A588 script table uses two updates per image for growth, fall and spread. Entering a terminal image switches the selector in that same update. First descent occurs at 95.
- $07:FA61–FACA moves the mass down four pixels per update. $07:FB6E uses the actual Y delta for an overlapping player. $07:FB92 places overlapping players at body Y + 20 during spread. After 42 spread updates the body returns to the source. The 96-count delay precedes a fresh initialization and arm.
- $02:D859 allocates effects. $02:F65B handles alternating warning drops, $02:F6F6 the owner-linked puddle and $02:FD2B the paired fragments. $06:DAE6 and $06:DAF6 match the existing fragment controller tables. The packet's suggested shot images 16–19 belong to the body spread. Existing images 36–38 are used for effects. No hostile shot is created.

The focused `CommonEnemyIntegrationTests.MudPourer*` cases exercise placement, culling, warnings, animation boundaries, movement, contact, effects and restart. The previous generic idle actor could never enter this sequence.

## Terrain, contact and timing

- $07:F9EC tests the draw window before the active phase. Losing the draw flag selects removal on the following update. XSharp marks a proximity retirement and honors the object's offscreen setting. The body and warning drops use the active viewport.
- $04:C17B reads the second five-byte record at $06:C6D0. The first floor sample is one pixel right of the origin, followed by the sides at -12 and +14. The bottom is +34. With default lookahead 4, a flat floor starting at 192 can already trigger impact at Y=154. $04:C5EB corrects the integer origin to 157. Special materials can still fall back to the engine collider.
- $04:CB31 and $04:CC5C check contact. Zero damage returns success via $04:CD65. $07:FB6E and $07:FB92 write only integer words, preserving both player fractions. XSharp excludes immune players and mounted pilots from direct displacement. The separate armor branch at $04:CE8F remains open.
- $02:F667 initializes without integrating. $02:F6D9 submits even remaining counts before movement. $02:F6A5 selects mode 4, then $02:F6F1 releases the slot on the next dispatch. Puddles use the owner flag at $02:F717. XSharp keeps individual warning owners. Concurrent replacement of the shared native pointer at $7F:CD90 remains unverified.

## Scattered graphics and floor priority

Stage 07 load set 3 uses record $08:8D3D for resource $09 at word offset
$1700, palette $0002, OBJ row 6. The list at $08:D9B0, read by $00:B2DB,
writes 448 bytes to $7700 and 384 bytes to $7800. Relative tiles 14
and 15 are a gap between the two rows. The SHA-256 of the two VRAM
spans concatenated in upload order is
`1576b0ecbac1664afea545719b01ac562d37ebeba096dd7577c3338e8c04bff9`.
The source packet diagnostic describes its initial contiguous layout.
The [recipe](../../x3-art-recipes.json) opts into the static transfer
list, which validates every part of all 39 assemblies. Rebuild a packet
with EnemyExtractor using the supplied X3 image, `--ids 3F --all-palettes`,
then export the MudPourer entry with the same ROM.

$07:F9A1 starts the body in queue 4. $07:FA58 changes it to queue 2
for descent, spread and recovery. Warning drops and fragments also
use queue 2. The first pass at $02:F702 gives effect $16 queue 0 and
clears both priority bits. On subsequent passes it submits two opaque
16 by 16 pieces ($7A) behind BG1, at Y+32. The first OBJ at a pixel
wins even if a spike will hide it. Clip just the covered body rows while
the mask is visible. With no effect slot the whole body remains eligible.

### Original capture

In two muted BSNESv115+ runs of X3 USA, press Start at 636 and 720.
At $00:9ABC on update 828 select $1FAE/$1FAF/$1FB5 = 07/01/01. At
$00:A1FF set $1F18 to 3 and $1F1A to 1. At $00:E5CB place the camera
and both limits at (1792,1536), BG2 X at 1024. At $00:E5EA supply
(2000,1536) for X. No enemy or VRAM writes. This is a localized test
with a substitute background. The original stage entrance is outside
the comparison.

Normal and paused updates 1169–1380 matched at 100% across 212 images,
CPU site records and all WRAM, VRAM, CGRAM, OAM and APURAM hashes.
Consecutive 256 by 224 RGBA SHA-256
`e30bcdf26cd0dd6603bb570589df3b46485c3f846ab7d8590cb9eea5d79e63b0`.
For the placement at (1904,1624), descent starts on 1264, impact on
1277 resolves at Y=1677 and the source position returns on 1319.
The cover becomes visible on display update 1279, with its last
submission visible on 1320. Pose 35 is a terminal marker. Compose the
first displayed instance of poses 0–34 from the 16-pixel $2D/$6D pieces,
using their OAM order, flips and the live VRAM tile map. The 35,296
row-major index bytes match the corrected atlas. The regression
`MudPourerSecondRowStartsAfterTheTwoUnusedObjectCells` checks that
digest, all 512 indices of the mask and the regenerated files.

### Conveyor placement

Repeat the setup at (1536,1280), BG2 X 896, with X starting at
(1736,1280). This isolates the placement at (1664,1400). Normal and
paused runs matched for all 167 images at 1169–1335 and the same
memory and CPU checks. RGBA SHA-256
`980273af7651bad118d6720e51b82af6697bf811fa8ef7c654d2124852c1f2f9`.

At 1264 the body at $0D58 changes from growth to fall in queue 2.
At 1265 the first +4 motion, the bottom offset of 34 and the floor
lookahead of 4 reach material $38. $04:C92A adds $0080 to X after
resolving Y to 1405. The actor stays at (1664.5,1405) through pose
34. At 1307 $07:FAB3 and $07:FAB7 restore the original integer words
only. The low bytes survive, leaving X at 1664.5 and Y at 1400.
The native velocity word remains $FC00 even while movement is stopped.
The managed controller uses zero active velocity after landing.

## Regression scope

Level 07 contains all seven placement lifetimes. The muted level smoke test follows the placement at (1664, 1400) through first movement and impact at (1664.5, 1405) on update 95 and return after 42 spread ticks, both with and without original object slots. This exercises the exported map and XSharp scheduler. The native measurements above cover object art, priority and conveyor motion. A complete scene, the precise final submission on release and the Windows output have not been compared. Unknown placements use the first lifetime.
