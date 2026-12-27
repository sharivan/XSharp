# X1 Shotgun Ice

The supported USA v1.0 image has SHA1
449A00631208FBCC8D58209E66D0D488674B7FB1. The extractor checks both
weapon stubs in the directory at $80:F6A5 and the effect stub at
$80:F777. Use a separate output directory.

~~~powershell
dotnet run --project EnemyExtractor -- --rom "$env:XSHARP_TEST_ROM_X1" --player-weapon x1-shotgun-ice --output <new-directory>
~~~

Copy X1ShotgunIceData.g.cs into XSharp/Engine/Players, ShotgunIceX1.json
into XSharp.Assets.X1/Weapons, and the remaining files into this
directory's native subdirectory. Keep both existing PNGs in place.
The export writes metadata only for the artwork. ShotgunIceSourceTests
compares two exports, the generated C# and all recorded spans against
the local image. The assembly listings follow reachable instructions
and omit some helpers. Use the bytes in source.json for those routines.

## Shared X1 special weapon input

$81:97C8 tests arm bit $02 at $1F99 when the selected weapon byte
is nonzero. Without it the charge clock is cancelled, while the initial
press can still fire. $81:9880 converts the palette level to a request
through $86:BA71 on release. $81:94F4 compares that request to $04,
so releases at 31 and 101 held updates still use the ordinary actor.
The upgraded actor becomes available at 179 held updates. The XSharp
adapter accepts mixed-game arm equipment for this gate and keeps the
X1 special clock independent of the relaxed buster setting.

X1BusterChargeTests covers these input boundaries and cancellation.
The X1 package supplies Profiles/X1/shotgun-ice.json. The special weapon
registry binds it at level precache. $81:9A43 indexes $86:BAB8 by half
the weapon byte ($10 / 2). $86:BAC0 gives one simultaneous shot, and
$83:9950 increments the live count for each reflected piece. The adapter
blocks another parent until all pieces retire. Initial sounds are $01
and $02 from $86:BB1E..BB1F via $81:9FFA.

## Graphics and player colors

$81:9A28 queues the weapon graphics through $80:8A7B. Weapon byte $10
plus $3E indexes $86:98C5. The list at $86:9A65 loads the HUD icon
($AE:FA00..FA7F) at VRAM words $6200/$6300, then six 8x8 tiles per
row from $AE:FA80/$AE:FB40 at $6220/$6320. The row pitch is 16 tiles.

The weapon ($83:981A..981C) and effect ($87:8243..8245) both store
$02 in +$18. The OAM writer at $80:D6C9 copies that byte to $10.
After the part passes $80:D780, $80:D735..D739 adds $10 to its tile
and writes the result to $0702,X. The first part at $8D:BAB2 therefore
uses tiles $22/$23/$32/$33. Reading tile $20 directly shows the icon.

The first row of `ShotgunIceX1.png` omits the base offset. The exporter
uses the leftmost adjusted tile of each image to select a crop in
`Sprites.X.Weapons.png`. The X1 metadata records both resource names,
the change at image 8, OAM pivots and the palette. During precache
the matte maps to transparent index zero. The demo references both
XSharp.Assets.Common and XSharp.Assets.X1.

| Image | Use | OBJ tiles after addition | Common crop (x, y, w, h) |
| --- | --- | --- | --- |
| 0 | Parent | $22, $23, $32, $33 | 367, 957, 16, 16 |
| 1..4 | Trail, four updates each | $24, $25, $34, $35 | 385/395/405/415, 961, 8, 8 |
| 5 | Sled debris, first four | $36 | 535, 939, 8, 8 |
| 6 | All reflected shots | $37 | 425, 961, 8, 8 |
| 7 | Sled debris, final two | $26, $27 | 535, 959, 16, 8 |

Actor $17 sets its +31 pointer to $B049 at $83:A406. The DMA routine
at $84:8FCA selects bank $85 for this table and indexes by twice the
image number. Sheet $95 images 0..4 and 9..11 use $85:B061, sourcing
$AE:FC00..FDFF. Images 5..8 use $85:B06B, sourcing $AE:FE00..FFFF.
The sled sets +$18 to $08 at $83:A3AF. $84:903C..9053 applies
the same displacement to the DMA destination, in units of 16 words.
It cancels out for the relative crops. All twelve packed sled cells
(8..19) match their OAM parts, including flips and overlap priority.

The calls at $81:9A50 and $81:9A5F use the descriptor table $86:8133
with indices $50 and $110 respectively. $86:8400 supplies $85:BEA0
for the weapon and $86:85E3 supplies $85:CC80 for the player.
The latter is also used to restore the selected colors after charging.

## Ordinary shot

$81:94A5..9535 selects actor $0E for weapon byte $10 and actor $17
when adding nine for charged fire. Costs at $86:BA92 and $86:BAA4
are indexed by byte offset. The base is 256 and the addition is 128
in units of 1/256 of a bar segment. A positive partial balance suffices.

$83:9816 uses sheet $44. $86:BE39 stores gun X magnitudes and signed Y
offsets. The parent moves eight pixels horizontally each update. After
moving it requests trail effect 02 on updates 1, 5, 9 and so on, before
checking the world. Terrain contact takes $83:98CD to $83:98F0, skipping
sound $78. The entity impact path through $83:98E3 requests that sound.
Both use $83:9924 to walk five directions in descending table order
starting at index four for rightward travel or nine for leftward travel.
Each child uses four times its $86:EE37 vector and moves without a
terrain test. $83:9821..9828 copies the player's facing into +$11
before the fragment branch, so the reflected velocity does not set
the image flip. $80:D6BD and $80:D743 apply bit 6 to the OBJ flags.
Offscreen retirement does not request a fan.

## Charged sled

| Phase | Entry | Behavior |
| --- | --- | --- |
| 0 | $83:A450 | Advance selector 0 until the first marked frame after 50 updates. |
| 2 | $83:A463 | Fall with gravity 64/256, then limit stored downward speed to six. |
| 4 | $83:A490 | Wait 30 updates on the floor and process rider contact. |
| 6 | $83:A4A7 | Animate and accelerate by 16/256 horizontally, switching to phase 8 at an edge. |
| 8 | $83:A4CD | Preserve horizontal speed while falling and resume phase 6 on landing. |

$83:A508 moves before limiting stored horizontal speed to four. The positive
comparison clears +$1F on reaching +1024 subpixels. The negative comparison
clears it only below -1024. Ground movement 65 therefore travels +1024 to
the right or -1040 to the left. Both coast at magnitude 1024 from movement
66 onward. $83:A4E6 restores acceleration on landing, so a sled already at
the cap takes one 1040-subpixel step in either direction and then coasts.
The regression checks displacement separately from stored speed and pose.
Side contact schedules
routine 4. $83:A4F5 requests sound $4C and six debris records. $82:806E
allows a 64-pixel retirement margin. $82:80B4 has smaller draw margins
of 32 horizontally and 16 vertically.

$84:AB77 moves an existing rider by the difference between current and
previous integer sled coordinates unless the player's contact flags
already include bit 2. It clears the latch and tests overlap for the
next update. The adapter uses the world collider and moves the rider through
the same displacement pass as other moving supports. Its contact
test uses the engine's existing foot tolerance and upward-velocity gate.
Exact native latch timing at ledges and against ceilings is unverified.

## Effects and test scope

$87:8236 handles both trails and shatter debris. The trail lasts 30
updates with 29 movements. Debris consumes two RNG draws per allocated
record. Four pieces use selector 2 and two use selector 4. The initial
direction alternates. The effect pool at $0C98 has twelve 32-byte slots.
The player weapon pool at $1228 has eight 64-byte slots.

ShotgunIceTests exercises headless movement, timing, impacts, visibility,
trail and debris. The controller reports requested children before slot
allocation.

Run the muted in-level regression with the X1 package rebuilt:

~~~powershell
dotnet run --project tests/XSharp.LevelSmoke -- --penguin 0 --shotgun-ice
~~~

It selects the weapon with X1 arms, checks ammunition costs and the
first trail, invokes reflection to check five child shots, and releases
a held charge. Jump and right inputs mount the sled without moving the
player by hand. The test compares integer displacement while riding,
jumps off and invokes reflection again to check six debris actors.
It checks all twenty precached indexed textures, padding, pivots and
the selected player and shot palette names. Images 0..7 are checked
against SHA-256 of each row-major OAM image (one byte per palette
index, no padding), independently of the stale packed crops. The
reference comes from the pinned ROM and `native/frames.json`.

The DX9 smoke also draws each new image and direction from the live
actors into an isolated target and checks the visible colors and placement
against the source-derived digests. The route requires right-facing images
0 through 13 and both left-facing debris poses (5 and 7). It also checks
any additional sled poses reached on the way. Enemy-specific hit responses,
audible playback and a full scene comparison with an original PPU recording
remain unverified.
