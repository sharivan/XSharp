# Stage variants in LevelSandbox

F8 lists 51 choices backed by 40 level packages and 41 native event streams.
Select the ordinary row to force the base route, or the adjacent row naming
the progression condition to force the alternative. Doppler I offers
checkpoints 0 and 1 in both versions, 2 for the lower corridor, and 3 for
the upper corridor. Both Doppler II rows load `X3/11.xlevel`. Switching
routes leaves inventory, ammunition and the chosen player profile alone.

Loading a file without an override keeps automatic progression. A weapon
with no remaining ammunition still counts as acquired. Save states retain
explicit route choices in the file reference. Old references to a missing
`X3/14.xlevel` resolve to the Vile-alive route in the shared package. Stage completion and checkpoint reloads reuse the
current definition. The selector simulates stage prerequisites locally.
It does not mark any other level as completed in a campaign.

Automatic loading also recognizes the campaign's recorded Maverick
defeats, scoped to the source game. A stage can therefore change before
the host supplies its weapon controller. This does not grant a weapon
or refill energy. Explicit F8 selections still override the dependency
of the selected map. X3 counts each stage once for fortress access and
the police encounters, even if the weapon and the defeat both exist.

For a partial BizHawk import on an automatic X3 route, the recorded acquisition
bits govern the eight Maverick weapon checks before the first input. They also
work when the host lacks the corresponding playable weapon. The importer
reconciles the existing foreground in Buffalo and Beetle before restoring
terrain and scanning camera events. A save tracks which replacements belong
to a weapon condition. Later script edits, temporary solid covers and older
unmarked replacements remain independent. Explicit F8 choices take precedence.
The [package tests](../../XSharp.Tests/LevelReaderTests.cs) cover every changed
cell at each of the three checkpoints in both maps. This does not recover the
elapsed clocks of palette actors already present on the screen.

Run LevelSmoke on X3/01 checkpoint 0 with --stage-variants. It unlocks
[Parasitic Bomb](../parity/x3-parasitic-bomb/README.md) and Triad Thunder
in turn, empties each weapon, compares the complete foreground to the
manual routes and reloads checkpoint 1. It checks all 117 substitutions
in Beetle and 154 in Buffalo without writing any level package.
It also loads both Doppler II routes from X3/11, compares 3,846 changes,
reverses the session outcome and tests both manual overrides. Returning
to automatic selection must restore the expected route without modifying
the outcome or refilling Acid Burst.

For automatic saves, X3/11 and X3/14 share a package path. The saved
stage number selects the event stream before the session is restored.
This preserves the authored Automatic setting for the next fresh load.
The smoke saves checkpoint 2 in each route, loads the other route,
restores the save and reloads the checkpoint. It checks the session,
stage, all foreground maps and resource selectors, including palette 1
for Volt Kurageil and palette 0 for Vile Mk-II.

Flame Mammoth has nine foreground map definitions that use the same
IDs for lethal and frozen lava. A save records the active collision in
the optional `xsharp-terrain-variant:v1` extension. Changing Shotgun Ice
before saving leaves the current floor intact. Reloading the checkpoint
then selects the floor for the restored inventory. Older saves have no
separate floor record, so their restored inventory selects the collision.
The stage smoke checks both states with and without a pending change,
including the palette, layout and absence or presence of all eight pillars.

## USA ROM logic

| Stage | Source | Observable change |
| --- | --- | --- |
| X1 02 Sting Chameleon | $80:BC72, $1F88 bit 6 | Launch Octopus unlocks the water route. Eight scene copies change 340 map cells. |
| X1 04 Flame Mammoth | $80:BC72, $1F96 bit 6 | Chill Penguin changes 16 cells and the palette. Lava $33 resolves as solid per $84:9430, $84:9581 and $84:98A1. The eight $47 Flame Pillars are absent per $87:BD75. |
| X1 06 Spark Mandrill | $80:BC72, $1F90 bit 6 | Storm Eagle changes 32 cells and the power palette, disables nine discharges and changes the [two lighting cycles](x1-power-plant.md). |
| X3 01 Blast Hornet | $07:B03B, $1FC6 bit 6 | Gravity Beetle removes the Carry Arm encounter ($0F). |
| X3 02 Blizzard Buffalo | $00:BE98, $1FC0 bit 6 | Volt Catfish selects directory 14, changing 154 cells and palette gates. |
| X3 03 Gravity Beetle | $00:BE98, $1FBE bit 6 | Blast Hornet selects directory 15, changing 117 cells. |
| X3 05 Volt Catfish | $07:E49B | The special downward elevator requires access to Vile. Other decks keep their own rules. |
| X3 06 Crush Crawfish | $01:CDAD, $02:C411 | Patch 7 closes four floor cells at row 108 when access is unavailable. |
| X3 09 Vile | $04:E054, $1FC0 bit 6 | Volt Catfish powers the two double-deck lifts. |
| X3 10 Doppler I | $3A:FA55, $06:E0A1, $05:E739 | Both Bit and Byte destroyed selects patches 7 and 8, changing 42 cells. The lower room uses $45 and the upper room $5A. |
| X3 11 / 14 Doppler II | $00:C4E9, $00:BD0D, $00:BE98 | Vile destroyed selects 11 (Volt Kurageil). Vile alive selects 14 (Vile Mk-II) with layout directory 16 for both layers. |

The X3 background layout, scene and block directories at $06:8BDE,
$06:8C4D and $06:8CBC contain identical pointers for pairs 2/14, 3/15
and 11/16. The source test checks all nine pairs before relying on
the shared background. Palette programs and events are separate.

The X1 copy addresses are offsets into $7E:E800 with a 32-scene pitch,
even for Mandrill's packed width of 31. The exporter reads the expanded
scene cell IDs and retains the source ID with each replacement so an
authored edit can take precedence.

X3 checks two through seven acquired stage weapons and both $1FD8 bits
$30 clear for access. Bit and Byte require the low nibble equal to $0F.
The session keeps the two [officer outcomes](#nightmare-police-and-doppler-i)
separate from the fortress outcome. The Doppler I gate uses the live $3A:FA48 trampoline
at $00:F7A2. The similar routine at $04:FF29 references different data.

The Vile lift keeps the event column for proximity checks, then reads
the shaft X from $06:C532. Deck centers are at +28 and -30, each with
half extents 32 by 6. A continuous boarding delay of 96 updates starts a
one-way ascent at $0180 subpixels per update. The controller tests the
integer 826-pixel distance before moving again. The build reads the
supplied X3 graphics $62, palette $011A, assembly $72 and four OBJ poses.
The extra effect $16 and exact frame timing of the complete encounter
still need comparison with a live reference.

The slot remains occupied before the shaft enters the viewport. The
second marker at X=3664 is admitted at camera left 3392, but the
controller changes its X coordinate to 3712, exactly 320 pixels to
the right. $04:E0C1 calls $02:D636 to gate drawing, then runs the
controller even when the sprite is outside. Retiring it at that point
removes the platform from both stage variants before X can board it.

## Runtime assembly

For X3 the exporter keeps both foreground directories (2/14, 3/15 or
11/16) in the same package. Each source in `layouts/variants.json` holds
the grid of scene references and one 16-by-16 table of map IDs per used
scene. The decoder expands native blocks into these IDs. Map art and
collision data are shared by each pair. The background pointers also
match. For X1 the package holds one grid plus the ordered scene copy
operations. The loader executes these operations with the original
32-column address pitch, including on the 31-column Mandrill map.

The initial loader selects the active source from session progress or the
explicit Sandbox choice before tessellation. It resolves changed map IDs
against the shared tilemap, preserving authored edits and temporary
overlays. Each load uses the unmodified original source. No additional
playable level, ROM, or precomputed list of layout differences is required.
Native patch operations in Crawfish and Doppler I and older packages with
cell lists remain supported. The automated comparison checks all 4,505
positions and pairs of map IDs across the six source-based variants.

In Doppler II the event number and layout directory differ. With imported
X3 progress, bit 4 of $1FD8 clear selects event stream 14 and directory
16. With that bit set the game uses stream 11. Outside movie playback
the session remembers the result of the stage 09 battle. A retreat selects
14 and destruction selects 11. Both close automatic access to the fortress.
A fresh Sandbox session without progress defaults to stream 11.
The explicit F8 choice takes precedence. For the live Vile route, the
loader reads `events/vile-alive.json` for event and entity lists, palette
programs, resource states and checkpoints before validating the spawn.
It reuses the base geometry and applies 3,846 map changes during loading.
The two routes can be loaded consecutively without mutating the source.
The Sandbox accepts `--game=X3 --stage=14` as a shortcut to this route.
Regeneration with `--game X3 --stage 14` rebuilds the shared stage 11.

## Nightmare Police and Doppler I

X3 USA $07:8F85 (Bit) and $3C:C486 (Byte) test the current stage weapon
via $02:E27B and count the eight acquired weapon words via $02:E0FB.
Bit rolls at two or three and is guaranteed at four. Byte rolls at five
or six and is guaranteed at seven. An odd roll succeeds. A retry on the
remembered stage (low/high nibble of $1FD9) bypasses the roll. The result
mask in $1FD8 is checked afterwards, so a prior result can still consume
a roll. Type 3 events $46 and $47 share the room marker on stages 1–8.

The lethal damage column at $1F2F selects destruction or retreat. Bit
($07:9187) checks $0D, $16, $21, $09, $1B, $0F and $12. Byte ($3C:C6AB)
checks $0B, $14, $1C, $0E and $17. Destruction sets masks $03 and $0C
respectively. Retreat sets $01 or $04. Only both destructions select
Press Disposer. Otherwise the individual results affect Godkarmachine's
introduction. The engine preserves these session results across save and
restore. Imported starting RAM and explicit route selections take priority.

[Bit](../bosses/encounters/X3-Bit.md) and [Byte](../bosses/encounters/X3-Byte.md)
submit the lethal column from combat. Both room tests exercise retreat in
Buffalo and destruction in Hornet. With a prior Bit destruction, the Byte
tests also load Doppler I automatically and verify the boss selection.
Separate tests cover both officers’ results and all changed map cells.

## Vile and Doppler II

The X3 USA event stream uses type 0, ID $07 and bit 7 of the subtype
for the boss entrance. In both Doppler II versions the first shared
corridor ends at (4344, 359). Stage 11 has $84 there and starts the
Volt Kurageil encounter ($4A at 4384, 384, dispatch $3C:B5FD).
Stage 14 has $04 there. Its $84 door is at (4856, 679) and the room
contains $63 at (5024, 640), dispatch $05:AB30. The two layout
dimensions alone cannot distinguish the stages.

Do not substitute Vile Stage's $49 ($07:9474) for $63. At $07:975C the
former allocates a separate $61 with subtype 0, which switches to subtype
2 at $05:A446. Doppler II instead changes its own slot to $61 at $05:B00E
with subtype 2 at $05:B017. The shared dispatch at $05:A2D2 selects
$05:A44C for this phase and checks the stage ID at $05:A47D. The stage
9 and 14 introductions also request different messages ($1A and $1C).
See the [stage 09 encounter](../bosses/encounters/X3-VileFortress.md) for the attack and exit branches.

## Vile transporters (X3 USA)

The native type 0 event $1A uses $00:F4CF -> $00:F522 -> $01:ECEC.
The exporter already preserves all four placements in events/native.json.
LevelEntityLoader creates a VileTransporter from each native event at load
time. The actor requests a transfer after the last hidden update. The
engine prepares the numbered sibling package and switches only after
the old controllers and removals finish. No extra stage file is built.

| Origin | Position | Destination | Return checkpoint |
| --- | --- | --- | --- |
| 02 Blizzard Buffalo | 3912, 1914 | 09 checkpoint 0 | 1 |
| 05 Volt Catfish | 840, 2970 | 09 checkpoint 0 | 0 |
| 06 Crush Crawfish | 3144, 1930 | 09 checkpoint 0 | 1 |
| 09 Vile Stage | 5064, 378 | Saved origin | See above |

* $01:EBBC initializes the box using $06:D846. Stage 09 bypasses
  the access test. The other stages check the stage weapon count
  ($01:F0E6) and bits $30 of $1FD8. The object also requests effect
  $19 at its own coordinates via $01:F0C5.
* $01:EC15 checks $0A60, contact and $0A8E. $01:EC3B centers the
  player and locks input. $01:EC4C waits for $0A03 bit 2, then pins
  both horizontal limits to the current scroll. $01:EC72 alternates
  the sign of a growing horizontal offset, reaching counter 24 before
  the second 24-update delay.
* $01:ED00 saves the origin stage in $00E0 and requests stage 09
  checkpoint 0 on entry. On return it restores $00E0 to $1FAE and
  sets $1FB5 to 1 except for Volt Catfish. This requires a remembered
  origin. A standalone F8 visit to stage 09 has no such origin.
  In that case the Sandbox restarts stage 09 at checkpoint 0.
* The saved session carries the caller stage and its selector variant.
  An explicit Buffalo choice applies the same Catfish power setting
  inside the fortress and on return, even if the inventory says otherwise.
  Automatic visits keep reading the inventory. The Catfish and Crawfish
  access overrides affect only the gate and are consumed on return. A new F8 selection
  clears the caller. For an imported fortress start, $00E0 may supply
  one of the three caller IDs. The route never stores a file path.
* $00:F90A -> $00:F9B6 -> $08:CB73 dispatches the accompanying $19
  actor. $08:CB85 uses assembly $B7 with the static selector at
  $3F:E105. The 26 parts at $12:DFDD use graphics $D6 (22 tiles)
  and palette program $01D4 ($0C:F348). See the transfers at $08:8A0A,
  $08:8BCF and $08:8EC4. $08:CBC1 checks the lower deck at +27 (17 by 11
  half-extents) before the upper housing at -39 (17 by 15). Player
  feet rest on the deck with X's origin three pixels below the event.
  The engine keeps the trigger and static structure on one sprite.
  The original pooled allocation and vehicle contact still need review.

Run LevelSmoke with a packaged X3/02, 05 or 06 file, checkpoint 0 and
--vile-transport. The test places X at both ends, sets the encounter
result directly and checks the sequence, camera, return checkpoint,
inventory and closed entrance. Buffalo also serializes and restores the
engine on the twelfth oscillation of the return trip. Loading 11.xlevel
after that transfer must select stage 11 and Volt Kurageil.

Add --round-trip to --vile-transport on X3/02, 05 or 06. Each case uses
the X3 profile, 32 HP, body armor, no arm parts, the saber, Frost Shield
and Tornado Fang. The fixture places X on the caller's pad. Buffalo
simulates Catfish's defeat, so X rides both lifts. Catfish and Crawfish
only open the entrance. X climbs the first shaft with alternating dash
kicks around five shelves, then climbs the escape shaft along its right
wall. Both lifts must stay at their starting heights in those runs.

From contact until the caller's return checkpoint each test uses only
controller input. This covers the ladder, both approaches to the fight,
the armor and pilot, the elevated exit and the whole timed escape.
It checks saber animation starts in both phases. The pilot retreats.
After return the test places X back on the closed pad and loads 11.xlevel
without an override. This must select event stream 14 and Vile Mk-II.
The fixture does not play the preceding route to the pad or intervening
campaign stages. It is functional coverage, not a native input movie.

On Buffalo add --destroy-vile to --vile-transport --round-trip. This
substitutes [Spinning Blade](../parity/x3-spinning-blade/README.md)
for Tornado Fang. After a saber hit on the pilot, X switches weapons,
follows Vile across the room and aims normal blade pairs between damage
cooldowns. The test checks destruction, the farewell, the explosion,
ammunition through the return trip and automatic selection of stream
11 with Volt Kurageil. Both outcomes use the same Doppler II package.

## Fortress countdown

The stage 09 package contains type 3 event $40 at (2592, 544). Its
camera column activates in the escape corridor, independently of the
outcome of the fight. Starting at checkpoint 1 also reaches this column.
The selector and campaign use the same event data.

* $05:C138 sets $7F:CDA4 to 3000. $05:C199 decrements it once per update.
  $05:C21F tries to reserve a second enemy slot for the tens digit.
  $00:DCCC scans slots in ascending order. With units at $0D18 and
  tens at $0D58, as observed in the XSharp checkpoint 1 test, the tens
  role samples the decremented clock. $05:C208 skips the transfer at
  540, leaving a one visible until 539. A lower free slot initializes
  on the next scan and reads the pre-decrement clock. Relative to the
  end of the scan it skips at 539, writes zero at 538 and shifts the
  20 palette matches by one. The reversed order is a controlled test.
  The deadline and 26 alarm requests belong to the units role in both
  cases. Without slot tracking the units role runs first.
* $05:C2E8 queues transfer $CA. The resource builder reads the twenty
  2bpp tiles from graphics $BF and the transfer records at $06:C84E.
  $05:C32D writes to BG3 at $0890 and $088F. The HUD centers those
  two columns on wider viewports. The visible buffer starts one
  scanline into the BG3 tile grid. The two 8 by 16 crops therefore start
  at (120,31) and (128,31) on a 256 by 224 display.
* For a live check, start X3 USA on BSNESv115+ with Start at updates
  636 and 720. On the first $00:9ABC visit (828), set $1FAE/$1FAF/$1FB5
  to 09/01/01. From 1130 hold Right while X is below 2535. Normal and
  paused runs at 100%
  produced the same 241 images (1180 through 1420), CPU site log and
  WRAM, VRAM, CGRAM, OAM and APURAM hashes. Concatenated RGBA SHA-256
  `88687188b9ba810401ba387f5d9574b86b63a7f91af89368d2d5335e4e8320a3`.
  BG3 row zero has transparent index zero followed by $77BB, $7ACC and
  $18A5. Each visible digit pixel matches the tile planes with those
  colors, starting with 50 at 1185, 49 at 1244, 48 at 1304 and 47 at
  1364. The later stage tint starts at CGRAM entry 16 and leaves this
  row intact. The managed test checks the native atlas packing and
  both HUD locations. This is a cropped HUD regression.
* $05:C30D tests the alarm schedule at $06:C73C before decrementing.
  The interval includes 688. The final zero comes from the following
  color table. $05:C2B8 uses the post-decrement time for $06:C6FC.
  After 288, the next word is 4046. The sequential comparison therefore
  stops after 20 steps. $02:E016 moves CGRAM colors 16 through 127
  toward $06:C76E, one unit per component. $05:C247 requests one
  explosion per active record when the low four bits of $09CC are zero.
* At zero, $05:C1DD tests bit 1 of $1F5D, set at $01:EC5C after landing.
  Contact alone does not protect X. $04:D065 applies $7F damage through
  armor reduction, bypassing temporary invincibility. Sandbox GodMode
  and NoClip still protect the player.

Run LevelSmoke on X3/09 checkpoint 1 with --vile-countdown, optionally
with --original-object-slots. It checks camera admission, the digit
frames, palette schedule, sound requests and a restored deadline.
This test reaches the pad by controlled placement.

Run --vile-escape from the same checkpoint to traverse the route with
controller input alone. With Catfish defeated, X rides the second lift.
Add --unpowered to climb the shaft with wall jumps instead. Both runs
shoot the three drill hubs, jump across the collapsing floor, check all
26 replacement cells and reach the transporter before time expires.
Starting directly in the fortress returns X to checkpoint 0 of stage 09.
These tests do not compare visuals against a native movie.

## Collapsing escape floor

Type 3 event $39 uses $00:FA2F -> $00:FC24 -> $3C:B1B6. Its records
are already present in the stage package. $3C:B1C8 moves the center
one pixel up and installs the two 7 by 7 half-extent boxes at $06:C5E8.
The first record waits for the horizontal check at $02:DA99 regardless
of height. Intervals include the left limit and exclude the right.

| Center X | Radius | Blocks | Replacement map IDs |
| --- | --- | --- | --- |
| 3976 | 5 | 8 | $49, $49, $48, $49 twice |
| 4200 | 10 | 10 | $00 |
| 4504 | 14 | 8 | $00 |

The following update runs $3C:B2F0. It indexes $06:C5F2..C615 by
section and released column. Patches 0 through 2 at $05:EDE4, $05:EDED
and $05:EDF6 replace one foreground map each through $02:C411. The
next block uses a separate enemy slot 16 pixels to the right. Its
eight-update delay counts the current pass if that slot is still
ahead. Allocation failure stops the chain. $3C:B262 resolves player
contact and moves a rider with the block. Acceleration is 64 subpixels
per update and the terminal speed is four pixels per update.

$08:8EBD loads graphics $BD. Assembly $97, pose 0 at $0F:832E,
selects four 8 by 8 tiles. $3C:B33F copies stage palette 1 to OBJ
palette 6. The engine reads those indices from the current rendered
foreground palette to follow the countdown tint.

## Regeneration and validation

Run `python tools/levels/regenerate_levels.py` to regenerate packages and
editable projects. The selector labels come from `tools/levels/native-levels.json`.
The script verifies the normalized variant data before publishing.
The common export preflight checks every referenced pixel against its
primary palette. It also checks each layer against its inventory palette
in every resource snapshot, using the indices already baked into that
snapshot's atlas. A partial bank is valid when all referenced colors fit. The
managed tests compare changed cells, both routes, saved references,
original graphics bytes, lift contact and state transitions. The Windows
selector smoke covers F8 loading with the installed packages.

The upper corridor includes the [Press Disposer encounter](../bosses/encounters/X3-PressDisposer.md).
The lower corridor includes [Godkarmachine](../bosses/encounters/X3-Godkarmachine.md).
Doppler II stage 14 includes [Vile Mk-II](../bosses/encounters/X3-VileMkII.md)
with both armor and pilot. Stage 11 includes [Volt Kurageil](../bosses/encounters/X3-VoltKurageil.md)
in the flooded chamber. Stage 09
includes the Kangaroo, pilot, escape corridor, countdown and return transporter.
Complete campaign event history and parity of all
enemy, lighting, water and animation states remain separate work. No
whole-movie parity is asserted by these tests.
