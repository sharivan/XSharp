# Neon Tiger OBJ art

The supplied X3 USA image has SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Dollar signs mark hexadecimal
values. Counts, selector numbers and pose numbers are decimal.

## Body and ray geometry

Event $56 at $06:E437 selects assembly $79, graphics $26. The body has 46
poses in assembly order at $0D:AA87. Its unflipped pose faces left. The
factory at $13:E461 increments the assembly ID and retains the tile offset
for projectile $25. Assembly $7A at $0D:AB11 has six poses. Script 1
at $3F:BDAA displays poses 0, 1 and 2, two updates each. Claws use the
body's drawing. The contact slot skips animation setup at $08:AB07,
then the branch at $08:AB64 temporarily sets visibility for collision
and clears it again before returning.

The recipe groups name broad categories for extraction. The host selects
poses by script and age. The centered body and ray rectangles use the
first descriptors at $06:ECA1 and $06:EF9A respectively. The claw
rectangles are separate from the atlas.

## Graphics transfers

Stage 08 load 9 at $08:8E45 and stage $0C load $0B at $08:9076 start
with `26 00 10 22 01 40`. The descriptor at $06:F7F0 points to $1F:AA4E.
The compressed stream uses $1075 bytes and expands to $1600 bytes.
$08:DA63 gives the layout `40 64 FF 40 66 FF 40 68 FF 40 6A FF 40 6C FF 20 EE`.
After adding $1000, the six uploads cover VRAM words $7400 through $7EFF.
All nine distinct ray tile indices fall in this static range. Subtract
$40 from each index when reading the decompressed resource directly.

$13:DD7A stores $F23C at +$31. The drawing path at $13:DDA0 invokes
$04:BCA2. Indexing $05:F23C by twice the body pose gives three transfer
lists. Each copies data to $7000, $7100, $7200 and $7300 in order.
This supplies the missing tiles flagged by the original packet diagnostic
in both manifests. The body combines these transfers with the static
range for each pose independently.

| List offset | First source | Transfer lengths | Body poses |
| --- | --- | --- | --- |
| $5C | $3B:A3C0 | $200, $200, $100, $100 | 0–3, 5, 6, 13, 16–19, 38, 42 |
| $74 | $3B:A9C0 | $200, $200, $1E0, $1E0 | 4, 7, 8, 11, 12, 37, 43–45 |
| $8C | $3B:B180 | $200, $200, $200, $1E0 | 9, 10, 14, 15, 20–36, 39–41 |

## Colors

$13:DD56 sets +$11 and +$38 to $29. The descriptor for palette $0122 at
$86:85FF loads 32 words from $8C:EC08. The first 16 colors belong to the
body in OBJ row 4. At $13:E478 the child combines the parent's two fields
and adds two to select row 5, starting at $8C:EC28. Both PNGs use the
initial body row during indexing. The renderer binds the ray palette at
draw time. Color zero stays transparent.

$13:E3BF looks up +$36 modulo four in the two tables at $06:EC91 and
$06:EC99. The $C0 and $E0 arguments to $01:804A are CGRAM word offsets.
They start at OBJ rows 4 and 6. The $0122 upload also contains the next
row, including the ray colors from $8C:EC28.

| Charge | Row 4 descriptor | Row 4 source | Row 6 descriptor |
| --- | --- | --- | --- |
| 0 | $0122 | $8C:EC08 | $0124 |
| 1 | $0124 | $8C:EC48 | $0122 |
| 2 | $0126 | $8C:EC68 | $0122 |
| 3 | $0128 | $8C:EC88 | $0122 |

The entry at $13:E0F1 uses the ordinary body colors. The alternating
selector ($13:E109, $13:E3E8) uses row 6 when bit 1 of $09CB is set and
row 4 otherwise. Entry resets the counter without loading either row.
Row 6 is black on the first windup. A completed recovery leaves $0124
there for the next windup. $13:E106 uploads levels 1–3. At level 4
$13:E10D selects row 4 without replacing the gold colors of level 3.
These persist during the dash, ground claw, jump and landing. Recovery
($13:E26A and $13:E26F) and recoil ($13:E369) reload the rows without
running the alternating selector. Save the most recent upload separately
from the current charge counter.

## Low-health charge reference

For X3 USA on BSNESv115+, press Start on updates 636 and 720, select
stage 08 and checkpoint 2 ($1FAE/$1FAF/$1FB5 = 08/01/02) at the first
$00:9ABC on update 828, then hold Right from 1120 while X is below
7470. On the first $13:DE40 visit at 1806, set body +$27 to $89 to
exercise the low-health branch. The native decision selected a traverse
and then a charge. No trajectory, attack, pose or color writes were used.

Normal and paused runs at 100% matched on every image from 2070 through
2340 (271 frames, 256 by 224), on CPU site logs and on WRAM, VRAM, CGRAM,
OAM and APURAM hashes. Consecutive RGBA SHA-256
`ec9c2bccc2108a30cfd661842443ae555912394c14156266edbd512554932c57`.

[charge.csv](charge.csv) covers all 236 updates from the decision at 2076
to the end of recovery at 2311. Read body $0D18 after each update, with
positions and stored velocities in units of 1/256 pixel and positive Y
downward. Clock is $09CB. Check +$11 against each body OAM piece on the
following display update and index that update's CGRAM row. Palette 255
means black, 0 means the base row and 1–3 mean the three charged rows.
The uploads begin at 2087, 2097 and 2107. The dash commits at 2117,
the ground claw starts at 2155 and the jump and landing occur at 2197 and
2260. The final level-zero upload is at 2310.
`ChargeThroughRecoveryMatchesTheBodyAndDisplayedPaletteOnEveryVisit`
replays these body measurements against stage terrain. A separate
controller test checks a subsequent windup after a snapshot round trip.
This reference covers the charge within one specific approach.

### Displayed palette and pixel coverage

Run `tools/parity/linux_x3_neon_tiger.py` once per mode (`normal`,
`paused`) in fresh private folders using `--emulator`, `--rom` and
`--cx4`. Use `compare` with the normal folder and `--paused` with the
second folder. For the automated check set `XSHARP_TEST_X3_TIGER` to
the parent of `normal` and `paused`. Keep recordings outside Git.

The test joins the 236 rows of `charge.csv` to body $0D18 in WRAM.
It checks the selected palette against every visible body OBJ entry on
the following video update. The 15 opaque colors match the base art,
black or one of the three charge rows. The ground claw uses the $25
contact slot without another visible claw sprite. At the recorded
integer anchor of each pose, the indexed body sheet and displayed colors
match 400,231 pixels. The test excludes 7,626 offscreen pixels or pixels
inside another object's bounding rectangle, including possible transparent
parts of that rectangle. This tests the original presentation and the
packaged art. It does not certify the entire engine framebuffer.

### Charge timing and the two claw paths

The controller-only regression supplies the task clock directly. In a
packaged stage the palette selector instead received the gameplay clock
$09CC. At 2078, $09CB is 248 and $09CC is 58. The game still uses row 4
while the old actor had already switched to black. This inverted the
selection on all 39 alternating updates. The actor now passes the task
clock to the selector at $13:E3E8. The separate hit flash keeps its
gameplay clock.

Prefix each capture command above with the `air` argument to the same
script to exercise the second path, for example
`python tools/parity/linux_x3_neon_tiger.py air normal <folder> ...`.
Set `XSHARP_TEST_X3_TIGER_AIR` to the parent of this second pair. It
uses Right and Dash together for six visits starting at 2155. Both
captures use the same setup and no further memory writes. Independent
continuous and paused runs agree on all 271 RGBA presentations and
five memory domains for each input. The video digest of the second pair
is `6286caa22562eb6dffe03b49244967f8ef01bbbc9d5fe7f5c98a4c882a03fb06`.

| Measurement | Ordinary approach | Six-update dash |
| --- | --- | --- |
| First damage to X | Ground claw at 2161, 16 to 8 HP | Body at 2160, 16 to 13 HP |
| Ground claw | 2155–2171, 10 active visits | 2155–2171, 10 active visits |
| Rising claw | Outside reach | 2198–2213, 12 active visits |
| Landing and return to base palette | 2260 and 2310 | 2258 and 2308 |
| Body pixels exposed | 403,849 | 402,380 |
| Hidden by X | 3,868 | 11,582 |
| Hidden by dash dust | 0 | 675 |
| Offscreen | 140 | 0 |

The raw OBJ uploads identify the winning pixel even inside transparent
areas of overlapping rectangles. The second route needs the SNES limit
of 34 eight-pixel columns on each scanline. Eight pixels of the gold
body show through the dust at 2167–2168. Both claws occupy hostile slot
$1318 with owner $0D18. Neither submits a second visible object. No
extra trail or ray appears in either charge.

`NeonTigerStageTests` walks into the fight on stage 08 at checkpoint 2.
Just before the first combat dispatch, the test sets 9 HP, task and
gameplay clocks 231 and 41, and RNG seed $4DF6. It sends only input
through the traverse, the charge and recovery. The comparison covers
236 consecutive updates per case. It checks the actual body draw at
256 × 224 before occlusion, all 3,540 opaque palette words, both clocks,
the RNG, X's position and health, the boss's position, stored speed, pose,
state and receiver, and the lifetime, location and contact of each claw.
The visiting X2 player with all four armor parts stays in range of the
rising claw without dashing. This case compares the same boss and claw
data. It checks the visitor's own damage separately and excludes the
visitor's position from the X3 reference.

The pixel counts refer to the original composition. The managed test
checks the submitted body and palettes. It does not claim a comparison
of the complete Windows framebuffer or other attacks.

## Reproduction

Run from this directory with fresh packet and output directories.

```text
EnemyExtractor --rom <supplied-X3> --ids 56 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

Set `XSHARP_TEST_ROM_X3` to run `X3DynamicSpriteTilesTests` against the
source. The tests regenerate both PNGs and both manifests and compare
the poses to independently decoded SHA-256 references. For each pose
in order, append 64 unpacked color indices per distinct tile in ascending
tile order. The body uses 223 distinct OBJ indices across 201,600 bytes.
The ray assembly uses nine across 576 bytes. These checks cover static
composition. The check above covers the charge and recovery.
Occlusion priority in other poses remains outside its scope.
