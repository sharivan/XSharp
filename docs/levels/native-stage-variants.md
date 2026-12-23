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

The X1 copy addresses are offsets into $7E:E800 with a 32-scene pitch,
even for Mandrill's packed width of 31. The exporter reads the expanded
scene cell IDs and retains the source ID with each replacement so an
authored edit can take precedence.

X3 checks two through seven acquired stage weapons and both $1FD8 bits
$30 clear for access. Bit and Byte require the low nibble equal to $0F.
Individual event flags in a future campaign still require campaign
progress tracking. The Doppler I gate uses the live $3A:FA48 trampoline
at $00:F7A2. The similar routine at $04:FF29 references different data.

The Vile lift keeps the event column for proximity checks, then reads
the shaft X from $06:C532. Deck centers are at +28 and -30, each with
half extents 32 by 6. A continuous boarding delay of 96 updates starts a
one-way ascent at $0180 subpixels per update. The controller tests the
integer 826-pixel distance before moving again. The build reads the
supplied X3 graphics $62, palette $011A, assembly $72 and four OBJ poses.
The extra effect $16 and exact frame timing of the complete encounter
still need comparison with a live reference.

## Runtime assembly

The exporter compares X3 layout directories 14, 15 and 16 against 2, 3
and 11 respectively. Each pair shares map and collision tables. Background
data also matches. The exporter stores the source directory number and
changed cells in `layouts/variants.json`. The loader applies replacements
only to cells still holding the expected base map. The game does not need
a ROM or another playable level file.

In Doppler II the event number and layout directory differ. With imported
X3 progress, bit 4 of $1FD8 clear selects event stream 14 and directory
16. With that bit set or no imported progress, the default is stream 11.
The explicit F8 choice takes precedence. For the live Vile route, the
loader reads `events/vile-alive.json` for event and entity lists, palette
programs, resource states and checkpoints before validating the spawn.
It reuses the base geometry and applies 3,846 map changes during loading.
The two routes can be loaded consecutively without mutating the source.
The Sandbox accepts `--game=X3 --stage=14` as a shortcut to this route.
Regeneration with `--game X3 --stage 14` rebuilds the shared stage 11.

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
These are static dispatch findings for implementing the fights.

## Regeneration and validation

Run `python tools/levels/regenerate_levels.py` to regenerate packages and
editable projects. The selector labels come from `tools/levels/native-levels.json`.
The script verifies the normalized variant data before publishing. The
managed tests compare changed cells, both routes, saved references,
original graphics bytes, lift contact and state transitions. The Windows
selector smoke covers F8 loading with the installed packages.

The upper corridor includes the [Press Disposer encounter](../bosses/encounters/X3-PressDisposer.md).
The lower corridor includes [Godkarmachine](../bosses/encounters/X3-Godkarmachine.md).
Doppler II stage 14 includes [Vile Mk-II](../bosses/encounters/X3-VileMkII.md)
with both armor and pilot. Stage 11 includes [Volt Kurageil](../bosses/encounters/X3-VoltKurageil.md)
in the flooded chamber. Stage 09
has its own vehicle and escape sequence, separate from the stage 14 boss.
Complete campaign event history and parity of all
enemy, lighting, water and animation states remain separate work. No
whole-movie parity is asserted by these tests.
