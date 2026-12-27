# Native level palette animation and Gator presentation

This is a functional source-derived implementation, not complete SNES PPU,
transfer-budget, lag or whole-movie parity. The runtime reads imported assets;
it never opens the original ROM. The existing resource-change triggers still
select regional graphics sets; they are distinct from timed animation.

## X1 Sigma Fortress II progression

The type 2 event `22` in X1/10 arms at (2048, 1408). Its first update at
`$82:FF5C` compares the integer player X with the marker X. Entry from the
right retires the event without a write. Otherwise the first change waits
until X reaches 2176. Subsequent changes use 128-pixel steps through 3200.
Each dispatch can write at most one record. Standing still below the next
threshold or moving back preserves the last change. Reaching several new
thresholds in one update takes multiple dispatches to catch up. The ninth
write releases the controller and leaves the last colors in place.

`env_palette_animation` exposes this mode through `HorizontalStep`. Zero
selects timed playback. A positive value requires a single pass without
initial delay. The engine and editor share the same sequence state. In
bounded mode this placement consumes one of the sixteen type 2 records
at `$1D08`. The ordinary `33` actor uses the separate small-effect bank.

The exporter reads the selectors `$A6` through `$B6` at even offsets into
`$86:8133`. Each transfer descriptor selects sixteen words from bank
`$85` for color indices 80 through 95. The package stores the nine frames
in `animations/fortress-progress.json`. Regeneration independently checks
all 144 colors against the revision-pinned source, validates the placement
and flags, and recompiles the editable project. The spatial clock is tested
in both the engine and preview. This check covers the update logic and
stored values. Display timing during competing palette transfers remains
open.

## Original mechanisms

All three supported ROM revisions use type 1, ID `$33` for a palette actor.
The event's selector chooses a palette bytecode program.
The 41 native event streams contain 340 placements of this actor
(28 in X1, 123 in X2 and 189 in X3).
Several placements may request the same program; the original keeps one live
instance of each program. The decoded importer preserves the individual
activation positions and uses the existing proximity/column streaming policy.

| Game | Actor | Program directory | Color bank | Activation |
| --- | --- | --- | --- | --- |
| X1 |82:F9DA |85:8022 |85 | Initialize immediately; advance within player-X limits at86:E324/E360; retire/rearm below the lower limit |
| X2 |01:F1BB |05:8000 |05 | Wait for the player's XY rectangle at06:EE5B; stall outside it |
| X3 |02:FE6C |05:8000 |0C | Wait for the player's XY rectangle at06:DBE1; stall outside it |

The native bounds include left/top and exclude right/bottom. X1 has no Y gate. The update at `82:FA44` tests the low seven health bits
at `0BCF` before comparing the integer player X coordinate at `0BAD` with
both limits. Camera left is `1E4D` and can be far behind the player during
a lock. The exporter sets `HorizontalOnly` for the 28 X1 placements and
leaves `GateByCamera` off. Initialization remains immediate. After the first
update, zero health suspends both advancement and lower-bound retirement.
The X2 and X3 player rectangles retain their vertical tests.
Unsigned open upper bounds are clipped to the engine's positive signed16.16
coordinate domain; every extracted map fits that domain.

X1 has a one-byte header (first color index) and16 colors per frame. X2/X3
have a destination-byte-offset/color-count header. Each frame is a duration
byte plus a16-bit color-data pointer. A zero duration introduces a signed
relative jump back to an earlier frame. Intro frames, individual durations
and the loop target are retained in `animations/palette-XX.json`.

The interpreter entries are X1 `84:8F52/8F7D`, X2 `08:C92B/C956`, and
X3 `04:BC02/BC2D`. In particular, X3's script bank and color bank differ.
Native BGR555 values are converted to engine palette colors; each tile bank's
transparent entry remains transparent.

### Saved colors and graphics recovery

A snapshot may include `xsharp-level-palettes:v1`. It records the active
foreground and background banks, all 256 entries including unused ones,
their counts and the programs already bound to each bank. A shared bank
is written once. Restoring just the timers would lose colors left by a
stopped program or allow a held frame to overwrite a later writer.
Snapshots without this extension follow the previous restore path.

An inventory grant or removal may be newer than the currently displayed
colors. Only a complete bank pair prepared for the selected resource state
can be rebound. The next ordinary selection follows the restored inventory.
Device recreation keeps a CPU copy through a failed initialization and a
retry on the previous driver. The three desktop drivers are checked on the
first recovered frame, before the simulation advances.

### Camera admission and bounded slots

In the bounded profile, X2 and X3 type 1 effects use the 40 small records
at `$1818..$1D17` (32 bytes each). A reused record supplies the fractional
position. Occupied records delay admission until the camera scans the
placement again with space available. The X3 count includes 177 main-route
placements and 12 in the alternate X3/11 event source.

The five X2 Gator sunset placements use a different bank. Their type 2
controller at `$08:DE4A` uses one of 16 records starting at `$1D18` (16
bytes each). The exporter writes `UseControllerSlot=true`. Older packages
omit that setting, so the bounded X2 profile infers it from a positive
initial delay and a program that ends after a single pass. Set the property
explicitly to override the inference on custom maps. Pool exhaustion,
subpixel reuse and camera reentry have automated coverage. The
[Gator timer trace](#gator-timed-scenery-palette) now covers all three
observed changes after the initial 4,800-update wait.

### Restoring X2 palette programs at a movie start

The X2 US small effect dispatcher at $01:F1BB selects the state of actor
$33 in the 40 records at $1818..$1D17 (stride $20). Admission at
$01:F1C6 enforces one live placement per selector. State 2 at $01:F1FA
waits for a living player inside the half-open XY rectangle. State 4
at $01:F20A runs the effect. The Gator stage also checks $1F38 here.
The interpreter at $08:C92B tests $1F2C before advancing.

$08:C956 reads the two-byte header through the 75 little-endian pointers
at $05:8000. The first instruction follows the header. In a running
record, +$14 points at an instruction three bytes per step from that
start. Validate the alignment, frame, remaining count (+$13), destination
byte (+$0F) and color count (+$18) against the prepared level program.
Ignore residual instruction bytes in states 0 and 2. Match placement by
selector and integer coordinates before restoring both subpixel bytes
after spawn. A checkpoint placement of the same program must release its
claim before the recorded placement can start.

The store at $08:C9A3 writes to the shared palette at $0300,X. In
`Gap Jumps`, $06 and $05 target byte $34 with six ticks left but point to
frames 2 and 0 respectively. The buffer matches $06. Reading only the
last program in slot order would overwrite that range incorrectly. $07
also differs from its own instruction. In `Sea Canthller`, $08 has just
one tick left and its two colors also differ. The import takes the
visible range from WRAM and retains it through palette invalidation and
save/load until the next program write. Prepared frames remain immutable.

For BSNESv115+ partial starts with an initialized player, set
`XSHARP_TEST_X2_MOVIES` to the movie folder and run
`tools/Test-Regressions.ps1` with the graphics fixtures installed.
The packaged checks use the following selector and frame/remaining pairs.

| Movie | Initial clocks |
| --- | --- |
| Moth Stage (reaching the capsule) | $20 5/6 |
| Moth Stage (capsule) | $20 0/6 |
| Moth Stage (slope jumps) | $20 1/3 |
| Gap Jumps | $06 2/6, $05 0/6, $07 2/1 |
| Sea Canthller | $08 2/1, $0E 1/3, $09 and $0B waiting |
| Stag Final Climb | $29 1/4, $26 and $27 3/6 |

These six starts cover 13 controllers and 65 color comparisons including
shared destinations. When the shared colors differ, the test saves the
imported state and compares eight further engine updates with an
uninterrupted run. The input recordings remain external. Direct VRAM
tile writes, queue timing and whole-scene parity require separate
evidence. Existing editable and packaged programs supply the frame
data without a runtime ROM or map changes.

### X2 opening movies and the first streamed palette

The X2 US task at $00:9785 dispatches $00:984F in mode 02/04/02.
With $D3 = 1, slot $1CF8 holds effect $0A. Its $2F:C7D1 program
matches the X1 and X3 READY durations, including the delay at +$0C
and the terminal image. Basic Movements and Gator Capsule start with
11 ticks of delay left, 142 updates before READY releases the player.
Both packaged tests reach the first teleport dispatch and continue to
update 211. Separate [Gator controller tests](#gator-movie-import)
use the complete original low-WRAM reference.

The two Moth openings start earlier with $D3 = 0. $00:9846 indexes
$06:883A and calls $00:8465 for cue $12. The directory at $06:80AD
lists instrument banks $4D, $4F, $50, $53 and $5A. $00:837B resolves
transfer records through $09:8000. The stack saved during the $00:83DF
loop still reports the tail of bank $50 when the direct page already
points at $53. Its 142 pending bytes, the 5896-byte sample crossing
into bank $0C, the last two payloads of 12 and 548 bytes, and the
1934-byte song account for the remaining data. In these captures the
steady byte loop consumes 382 bytes per input. The model distinguishes
the ACK wait, payload loop and return to the stage dispatcher. It checks
the saved cursor against the expected block end and validates the call
chain. This is a timing estimate for these transfer phases only. The
tests check the remaining time at every captured suspension. Other
loading tasks and scripted entrances remain unsupported.

| Input update | Reference observation in both Moth captures |
| --- | --- |
| 0–23 | Player uninitialized. The old health byte is $A0. Use the checkpoint and the 26 HP capacity at $1FD1. |
| 24–188 | READY allocated at 24, enabled at 58 and retired at 188. Brightness rises every other tick from 1 to 15. No gameplay RNG calls. |
| 189–190 | $08:946D samples shoulder edges before player dispatch. $08:9602 first advances the charge controller on the following update. The teleport is stationary for both samples. |
| 191–224 | The beam descends eight pixels per update. The camera starts following vertically at 211. |
| 225–227 | The entering camera band exposes (128,896). The $33/$20 effect is allocated at 225. $01:F1C6 checks for duplicates at 226 and returns. $01:F1FA first writes frame 0 with 12 ticks remaining at 227. |
| 248–257 | X reaches Y 943 at 248, enters the landing pose at 249 and stands at 257. |

The original camera scan is described in [native spatial triggers](native-spatial-triggers.md).
Importing into a standing host must retire camera placements that were
only admitted during its previous descent. A surviving placement of
$20 had already reached frame 1 with six ticks left by the first
recorded write. An additional one-tick error remained until the
duplicate check was separated from the first color write.

X2 $08:BF2B and $08:BF51 test bit 6 of $1FB9 plus the even selector.
$01:D2D6 masks off the two upper bits for the energy check. Restore
the eight Maverick records with their fractional bytes at $1FB8 plus
selector. Equipment grants the extra slots. In the burner recording,
the first shoulder edge selects Item Tracer at 189 and the next selects
Speed Burner at 199. The arm check at $08:BBDB precedes the selected
slot check. X can build charge during the teleport with the helmet
tool selected. The neons recording retains the buster.

Use `playdemo "<movie path>" partial` after the initial checkpoint
finishes loading with the X2 profile. Set `XSHARP_TEST_X2_MOVIES`
to the BK2 folder and `XSHARP_TEST_X2_OPENINGS` to the parent of the
two Moth capture folders documented in [X2/X3 movie checks](../parity/x23-movies/README.md).
The latter enables digest checks and per-update comparisons of the two
WRAM traces. The packaged smoke compares input count, camera, player
dispatch, RNG, weapon, charge and the active palette clock, plus
position, stored velocity and pose after dispatch. Without captures the
two other opening tests still end 69 updates after READY.

### X2 Moth movement after READY

The two continuous Moth checks include sample zero and stop at 483
(neons) and 797 (burner), respectively. The existing movie starts and
low WRAM captures are the inputs. No player or camera samples are
injected during playback.

- At 258 in both recordings X requests a walk at (128, 943) with VX 0.
  X2 US $08:96FB–9717 reads the current direction and requests the
  walking action. The first step runs via $08:9753 on the next update.
  The neons route moves to 129 at 259, while the burner route dashes.
  For the separate Stag landing fixture, the $08:D618–D620 left probe
  at 2410 uses displacement $F9 (-7). Initialize facing left there,
  without changing the expected positions or velocities.
- $00:DEBD–DEDB keeps X between screen Y 96 and 128 at 224p.
  The upper edge matters at 294 (burner) and 295 (neons), where the
  scroll is (120, 760). The X2 fallback follows the same band with
  the native bounds controller disabled. Explicit focus regions win.
- $08:9868–987B tests the high byte of vertical speed and held jump.
  With jump released, fall control already runs at 307 on the neons
  route. The stored XSharp velocities are 885 and 64 subpixels.
- See [Speed Burner](../parity/x2-speed-burner/README.md) for the
  final horizontal step and the recovery update. Weapon switches
  through Strike Chain, buster and Crystal Hunter preserve the idle
  charge count in X2. $08:BF09–BF80 leaves +57 alone and $08:BC19
  clears it on starting phase 2. This does not grant a stored shot.
- The neons route reaches the air dash at 420 and the first airborne
  arm action ($4E) at 428. The inactive counter remains 200 at 429.

### X2 Moth weapon contacts and recovery

On the burner route Crystal Hunter ($07) breaks the shield at 402.
The shield row at $06:F5D1 + 7 accepts 1 damage without capture.
At 419 the exposed Disk Boy goes from 16 to 15 HP and is captured
($0D3F = $8F). X keeps 26 HP. The post-movement attachment at
$01:8D47 / $01:892B uses the image offsets at $06:B5F6. The horizontal
air dash uses image 44 at 401 (691, 912). The second launch uses the
startup pose 40 at 419 (725, 908) even as X enters the running dash.

On the neons route $01:8AED resolves the upgraded arm shot after
movement. During preparation $01:8B42 jumps to $01:8C07 and writes
only the horizontal coordinate. ID 01 also retains launch Y via
$01:88ED. The shot breaks the support at 437 and hits the released
body at 442. See [Hanged Reploid](../enemies/native/hanged-reploid-validation.md)
for the two subsequent updates.

At 450 $08:ADF6 / $08:BEB3 reads horizontal input before $08:AED0
branches to $08:BA25. X stores VX 376 without moving and enters
fall with VY -19 in XSharp units. That residual velocity does not
restart ascent. At 474 the second arm request starts phase 2 even
with stock at +8F. $08:BC19 tests held fire. The +7D gate at
$08:BBD7 freezes the counter at 9 after the projectile appears at 483.

The continuous checks cover X, camera, RNG, weapon selection, charge,
a palette clock and selected contacts. The burner check also follows
[Crystal Hunter](../parity/x2-crystal-hunter/README.md) through formation,
landing and the jump off the right edge. A second pass with original
object slots checks the recycled weapon fractions. On the neons route
sample 484 repeats the preceding state, including RNG $5BF3. No artificial
pause or sample offset is applied to match this recording.

#### Moth magnetic field

In the X2 US capture the field controller ($1B/00 at $1878) appears at
(896, 928) on sample 453, initializes at 454 and creates actor $02/07
and palette effect $33/$1C at 455. At 456, $29:D0AB sets $1F53 to 1.
$29:D298 checks player X against the interval [928, 1728) from $06:E9DA.
The gravity request is $20 inside and $40 outside. The timer at +11
counts down from 1. For this update the reference uses eight additional
random draws after $6515.

- $29:D2C9 checks capacity. $2F44 sets the timer to 5 and $8DD1 selects
  small effect $1A/80.
- $29:D11C tries player X + 2 * (random & 255) - 256 until the result
  falls inside the interval. From X 781 the first four candidates
  (769, 761, 739, 675) fail. $A0EB yields 995 at spawn Y 960.
- $04:D859 uses $E2CD and the base at $06:E9D5 to obtain vertical speed
  magnitude $010D. See $04:D8CA, $00:DA02, $04:D8E1 and $04:D901 for
  acceleration, movement, reversal and bounds. At 461 the next fragment
  is $1A/81 at (991, 960) with a timer of 29.

The exporter decodes the four nine-byte rows at $06:E9D9 into eight
`env_magnetic_field` entrances. Three start a steady upward field and
five request alternation. The neutral delays and active lengths come
from $06:E9FD. Only one entrance owns the field within a layout. The
192-pixel horizontal margin at $29:D25A keeps the emitter alive outside
the narrower gravity interval. The downward branch at $29:D152 requests
$80 inside. Releasing the field removes the gravity override and restores
the first three colors at index 93. The two palette programs use the
existing palette actor with frame lengths 9, 9, 9 and 13.

In original-slot mode the X2 dust clock resumes from the READY handoff.
The first dash smoke at 261 uses $1838. The puffs at 273 and 277 leave
fraction $40 in $18B8 and $18D8. The palette, Item Tracer marker and
field compete for the same small-object pool. At 456 and 461 the two
scraps inherit Y 960.25. Checks follow their slot, type, target, velocity
and position through 797, including suspension during the heart pickup.
Without slot retention the test compares vertical displacement instead.

Heavy scrap uses the eight enemy projectile slots. In the separate
reaching-the-capsule capture $1358 is allocated at 190. $02:D92B samples
$B0E0 at 191 and sets target 416. The first motion at 192 moves upward
by 8/256 pixel. A motion test covers this sequence independently of
continuous playback. Alternation and reversal have isolated tests.
Scrap uses the three images of group $3B and palette $9A. The transfer
list at $2A:FD8B splits the eight tiles between indices 0-5 and 16-17.
The secondary $02/07 effect, full scene composition, heavy impact behavior
and full alternating-room playback remain unverified.

These are partial logical regressions. The checks do not establish
rendered pixels, all entity states or whole-scene parity.

#### Moth ascent, heart pickup and horizontal camera edge

The burner movie continues through the following X2 US observations.

- At 540 the held charge passes from the Buster to Item Tracer. The
  counter advances from 120 to 121. It reaches phase 8 at 559, then
  carries into Speed Burner at 580. See [Item Tracer](../parity/x2-item-tracer/README.md).
- At 557 the foot sample on slope $02 corrects Y to 676 + 45/256.
  VX and VY in screen coordinates are still 885 and 576 subpixels.
  The side probes do not stop the ascent. $08:D26A..D351 resolve the
  slope before $08:98DC reads the saved support bit on the following
  update. At 558 X walks with VX 376 and VY 0. The isolated slope
  fixture translates the cells by whole tiles and checks 557..559.
- $01:E47F..E501 handles the heart. Contact at 610 sets $1F25..2B,
  saves the action and starts an 80-count followed by four-count HP
  intervals. Capacity and HP go from 26 to 27 at 694 and 28 at 698.
  The palette at $1818 keeps advancing. The magnetic scrap stops.
  At 699 $01:E502 clears the flags in time for small effects, after
  the player and weapon passes. The dash timer holds at 21 through
  699 and becomes 20 at 700. The X2 release consumes no extra RNG.
- At 704 the camera is pinned at X 768. The room ends at X 1024
  with no solid wall at the player's height. $00:E08F..E0CE bounds
  integer X at screen 8 and 248 after movement. X moves from
  1015 + 28/256 to 1019 + 145/256 before the camera writes 1016
  to $09DD. The next sample is 1016 + 6/256. This behavior requires
  a 256-wide X2 follow view without a custom focus region. Doors
  retain their own movement control.

At 608 the airborne burn reaches the platform lip. The current
floor flag (+2B bit 2) becomes set at Y 591 + 203/256. The prior
support byte +5E first sees it at 609 via $08:9436. Reversing on
the floor requests $20.00 at 716. The following jump, landing and
idle are covered through the last sample at 797. See the
[recovery trace](../parity/x2-speed-burner/README.md#moth-recovery).

The neons capture has repeated actor samples at 484 and 491. The reference
gameplay clock holds while other memory changes and the input log
alone does not identify the hold. Neither recording qualifies for
the full-scene parity registry.

### X3 camera admission and the first visible write

The two gameplay paths at `00:9C51` and `00:9CE5` run `00:D957` before
`00:DE3A` scans the new camera columns. Moving the camera during the
earlier update does not itself dispatch an effect. The type 1 allocator
at `02:D859` installs the new record. The small-effect pass at `00:DB07`
dispatches each record once and steps by 32 bytes. The entry for effect
`$33` at `00:F58D` reaches `02:FE6C` through `00:F6A4`.

On the first dispatch, `02:FE77` finishes initialization and returns at
`02:FED0`. The following dispatch can enter `02:FED1` and test the
player rectangle. An effect admitted on update N can therefore first
write on N+2 when the player is in range. Waiting outside the rectangle
does not consume the program's first frame.

The runtime and editor match the event coordinates and program together.
Custom placements and maps with native controllers disabled retain their
configured start. An imported movie supplies its own pending, waiting or
running state. The paired engine and editor tests cover default and
explicit controller settings, a different program at the same point,
a neighboring placement and entering the gate on the second update.
This is a source-based timing check, independent of whole-scene parity.

### Restoring X3 palette programs at a movie start

The BSNESv115+ adapter for X3 US reads running effect $33 records from
$1818 in steps of $20. A placement may be well behind the current camera.
Match the original integer coordinates and the exported program together.
Two effects at (384, 2688) in Catfish use different programs at once.

The dispatch at 02:FE6C enters the spatial gate in state 2 and runs the
sequence in state 4. In state 0 the first update enters the gate. Bytes
left in the clock and pointer by the previous slot owner do not apply.
04:BC2D loads the two-byte header through the $05:8000 directory.
The current instruction at +$14 must be an integral number of three-byte
steps from that first instruction. Validate +$0F (destination byte),
+$18 (length) and +$13 (remaining updates) against the level program.
Restore the clock and write the current colors before input sample zero.
The ordinary gate then controls subsequent advances. The source directory
test checks the first instruction addresses of all 104 entries through $67.

For example, the heart-tank start contains $36 at $84A0 with 25 updates
remaining and $35 at $846C with one. The latter loops on the next active
update. X3MoviePaletteTests retains small fixtures for both programs.
Set XSHARP_TEST_X3_MOVIES to a folder containing the Catfish heart tank,
neons to heart tank and climbing to body armor movies, plus Tornado Fang
and Frost Shield. The first four starts have running clocks. Frost Shield
has a pending $35 placement. LevelSmoke --catfish-palette-movie=<path>
checks both running clocks and all 19 foreground colors through the real
partial playback entry point on X3/05. These are start-state checks only.
They do not establish whole-scene or uninterrupted playback parity.

## Dynamic tile transfer lists

The three level loaders use a stage/selector directory of relative offsets.
Each selection points to a list of nine-byte records. A zero size ends the
list. The first seven bytes contain the byte count, VRAM word destination and
24-bit source. The last word goes to the palette routine. The native code
adds nine to X and jumps back to the length check after completing a record.

| Game | Directory | Size check | Advance and jump | Second ROM transfer |
| --- | --- | --- | --- | --- |
| X1 | 86:A1D5 | 00:B46E | 00:B4E7 | Stage 00, selector 1, AC:EC18 to VRAM word 4000, 1000 hex bytes |
| X2 | 86:9D6A | 00:B123 | 00:B19C | Stage 00, selector 2, 2B:AD60 to VRAM word 2700, 1140 hex bytes |
| X3 | 86:A085 | 00:B5EE | 00:B667 | Stage 02, selector 3, 3E:F580 to VRAM word 0800, 0800 hex bytes |

The exporter builds resource snapshots cumulatively and now follows each list
to its terminator. X1 Intro previously retained the tail of selector 0 instead
of replacing tiles 768 through 895. The regression independently decodes
4bpp bitplanes and follows 376 quadrant references in each layer for all four
selector-1 palette snapshots. X2 already retained identical bytes from the
previous selector. X3's second transfer is outside the decoded stage tile
window and the distributed stage 02 only selects bank 0.

Run `python tools/levels/regenerate_levels.py --game X1 --game X2 --stage 0`
to rebuild the Intro packages and editable projects. These are resource
switches. This does not establish a repeating animation clock or reproduce
native DMA timing.

### X3 staged tile transfers

The source $7F:0000 is the output of the object graphics loader. At $00:B1FC
the stage and object selector index the two directories relative to $08:8623.
The first byte selects a five-byte graphics descriptor at $06:F732 + ID * 5.
$00:B730 starts the LZ decode into bank $7F. The object destination $8000
bypasses the usual object tile remapping at $00:B2DB.

| Stage | Tile selector | Object selector | Graphics ID | Compressed source | Bytes | VRAM word |
| --- | --- | --- | --- | --- | --- | --- |
| 00 | 1 | 0F | 81 | 27:8799 | 1960 | 4000 |
| 00 | 2 | 10 | 82 | 27:99F4 | 2000 | 4000 |
| 00 | 3 | 11 | A2 | 28:B8C2 | 18A0 | 0000 |
| 00 | 4 | 12 | A3 | 28:BFF4 | 1000 | 07FC |
| 03 | 1 | 13 | 55 | 22:9E17 | 1000 | 5800 |

$03:ACB6 selects object 0F and waits before requesting tile bank 1.
$03:C526 pairs object 13 with tile bank 1 in stage 03. Only the first two
Intro destinations overlap the regular 4bpp map window. The third plane
uses a different format and is exported separately.

### X3 event-controlled scenery

Stage 00 event 10 at (6784,384) dispatches through $80:F757 to $39:BC7B.
After admission, $39:BCDF waits for player X >= $1A10. The fade increments
a counter to 124 (counter >> 2 equals 31), then waits eight updates. $39:BD15
selects BG3SC $09. The table at $39:BCC3 invokes $39:BD2D, followed by three
pairs of $39:BD53/$39:BD64. Object bank $10 and selector 2 start the sequence.
Each pair waits for $0040 to clear, increments the object bank, requests a
tile transfer, waits for bit 2 of $1F5D to clear and advances the tile selector.
This proves the pairings 10/2, 11/3 and 12/4. $39:BD80 restores the saved object
selector and clears the tile selector. $39:BE40 targets half camera X minus
$A00 and half camera Y minus $80 with step and wrap corrections.

The Intro BG2 switch at $39:BD19 calls $39:BDE2 after 124 + 8 updates.
This clears both scroll registers and positions and replaces the offsets
at $1EA2/$1EA4 with ($100,$3F0). With direct page $1E98, $00:E112
uses $00:E298 and $00:E28E to add these offsets to half camera Y and X
respectively, then applies the same 16-pixel step and 264-pixel wrap
threshold as BG3. At camera ($1A00,$100) this targets ($E00,$470).
Comparing decoded 8x8 pixel arrays at each map cell for object 5, palette 6
and tile banks 0 and 2 (exported tile IDs are deduplicated), the final
two scene columns change in 512 BG2 cells at Y $500..$5FF and 496 BG1
cells at Y $200..$2FF. The latter are below the camera at Y $100.
The exported plane selects bank 2 when
the fade back in begins, keeping it resident when the ROM resets the selector
without another map graphics transfer.

The Intro boss uses dispatch index $50 ($00:FACF -> $00:FC97 -> $02:E7DE).
$02:E846 initializes its Y to $1D8. $39:BDB5 sets $7F:CDA0 after the
30-update post-fade wait. $02:E923 checks both that flag and player
X >= $1AFE, then changes state. On subsequent updates $02:E95C decrements
Y and increments $1EA4 while Y >= $13C, including the last step to $13B.
The exported plane models 157 one-pixel steps and does not reverse on retreat.
The controller counts the first eligible update after the flag is set.
Relative scheduling of these actors still needs a live frame comparison.

At $39:BDC7, when the first actor slot state $0D19 equals 4, BG3 stops
tracking. $0058 must also equal 4 to restore BG2 offsets ($80,$180) via
$39:BDFF. The palette effect increments $0058 at $00:9747, $00:976F,
$00:97AB and $00:97DA. RestoreBackground lets a controller freeze BG3 and
retarget BG2 at that point. The boss is still an untranslated object in this
map. Automatic defeat signaling, the earlier freeze and changes to BG2
during its attack cycle remain pending.

Stage 03 event 1E at (2688,2688) and (3968,2112) reaches $04:E1E5.
$04:E366 admits camera X in [$A00,$E00) below Y $AC0 or [$E00,$F80)
below Y $880 (numeric Y less than the threshold). The active setup writes
$09 to BG3SC. The cleanup writes $08, so the active width is 512 pixels.
$04:E28B and $04:E2A3 request selectors 2 and 3 from ROM. $04:E393 adds
current camera X minus previous camera X minus two to the horizontal offset.
The plane uses sub-screen color math and changes three palette entries.

Buffalo (stage 02) has three type 02 events with ID 03, at (3968,800),
(5120,640) and (5120,896). $03:C186 uses $04:D3E8 to reject duplicates.
The exporter preserves three camera placements sharing one target name.
Only one can run. The strict camera top-left tests at $03:C392 read
$06:DF70 in groups of four words (maximum X, minimum X, maximum Y, minimum Y).
In inclusive integer pixels, activation covers X 3841..5087 and Y 513..768,
continued visibility covers X 3825..5103 and Y 497..784, and presence covers
X 3521..5151 and Y 193..832. The controller can retire and rearm outside
presence. The turbine's OnKilled output requests StopSnowfall for all three
placements, corresponding to the $1F53 latch at $07:E26F. Only the waiting
and steady states sample it. An ongoing rise finishes before the decay.

$03:C260..C291 requests selectors 1, 2 and 3. BG3SC $08 selects one
256x256 page. The final map at $3E:F580 indexes tiles 24..39 in palette
bank 1. Selector 1 provides 32 tiles at $2C:82E0. The snapshot leaves
unwritten tiles 32..39 clear. Palette entries 5..7 map to indices 1..3.
$03:C292 darkens in 64 steps. $03:C2D4 and $03:C2FD run 30 updates each,
adjusting the channels individually between 1 and the targets at $06:DF88.
$03:C35D adds the camera delta and (1,-1) each visible tick.
$03:C339 restores brightness over 64 updates with a 60-update re-entry delay.

The engine preloads the transfers and charges one tick per selector. It
does not emulate DMA stalls. The transition subtracts from BG1 and BG2.
The active pass approximates $2131=$7F by blending the plane and black
backdrop at alpha 128 before HUD drawing. OBJ exclusions, exact five-bit
rounding, initial VRAM contents and frame alignment still need a live trace.

All three packages include animations/scenery.json with width, height and base64
row-major palette indices. Zero selects the backdrop for Buffalo and is transparent
elsewhere. The two-bit graphics start at
VRAM word zero, the map at $0800. The Intro transfer starts four words before
the map, leaving four final cells outside the transfer. A clean snapshot
treats those cells as empty. The regression compares every index of all
three planes against independent planar decodes.

Stage 03 exports one persistent env_scrolling_overlay for the two camera
regions. Image names an indexed three-tone plane prepared at load. ActivationBounds
and AdditionalBounds are half-open camera rectangles. StartDelay counts
simulation updates, then ScrollStep adds to the horizontal camera delta.
The 12-step rise increments shades starting at steps 0, 4 and 5. Leaving
the region starts a 16-update decay with a floor of one per channel.
The overlay repeats across the viewport after the world and before the HUD.
The desktop backends use saturated additive blending. This approximates the
SNES sub-screen and does not distinguish OBJ palette exclusions or quantize
the main screen to five bits. The SDL tests read back the result and the
following normal draw. With XSHARP_TEST_GRAPHICS_HOST set, Dx9SceneryTests
starts a muted hidden X1 graphics host and loads the X3 stage 03 plane from
the repository package. The DX9 test checks saturated addition and destination
blend restoration across page boundaries using synthetic bands, then checks
every RGB pixel of a 256x224 viewport at offsets 0, 256 and 511 against the
stored indices at two intensities. This isolates rendering from stage events.
No timing was added for DMA waits or event allocation.
Stage 00 exports env_parallax_plane behind BG2. ActivationX latches once
the player reaches $1A10. StartDelay counts 140 controller updates (124 for
the old plane fade, eight for the hold, one setup, three pairs of requests
and one transition). This is a minimum without scheduler stalls. The plane
starts at InitialScroll (192,0), assuming a cleared previous BG3 scroll.
CameraScale and CameraOffset set the target. MaxStep limits changes to 16
pixels on each axis. At absolute differences of at least 264 pixels the
controller subtracts one signed WrapCorrection of 256 from the target instead.
FadeFrames starts at 127 and the decremented counter shifted right twice
controls darkness. At $39:BC88 the controller selects fixed color and sets
CGADSUB to $A6, subtracting from BG2, BG3 and the backdrop. The exported
BackgroundFadeOutFrames value of 124 raises BG2 darkness every four updates,
holds at 31 during the transfer sequence and then follows the BG3 ramp.
The engine subtracts in five-bit channel space on a separate palette,
preserving alpha and the original map colors. It reuses that palette until
the intensity, source palette or its contents change. The level fade still
applies after subtraction. For the Intro, BackdropRgb preserves the first
CGRAM color separately from transparent tile indices. The base palette
record at $86:846D points to $8C:BB00 and selector 7 writes $8C:BD40 to
slot zero via $00:B6F6. Both contain $2046, exported as RGB $301040
using the same channel expansion as the map. The plane paints this color
behind both layers even before BG3 appears. Fixed-color subtraction uses
the BG2 ramp. Unconfigured planes leave the previous clear color intact.
This models the palette uploads, not later arbitrary writes to CGRAM.

The DX9 test also draws the packaged Intro plane with a controlled palette
and compares a 256x224 region across both negative scroll boundaries
at darkness 8 and 0. SDL tests cover live palette changes at constant darkness. It
does not verify the live palette, cutscene actor timing, changes to BG2
graphics, prior VRAM contents or the entire composited scene.

The trailing palette request is always $000C across the reviewed directories
(7 X1, 3 X2 and 17 X3 records counting shared references). The callees at
$82:8011, $01:8011 and $01:805B read through the data bank. The corresponding
tables at $86:8133, $06:817A and $06:8180 resolve that offset to $86:835B,
$06:83A2 and $06:83A8. Each starts with a zero count. The routine signals
a palette upload through $A1 but writes no colors for these requests.

## X1 inventory-dependent base palettes

X1 saves processor status at $80:B4FD. REP #$30 at $80:B4FE selects a
16-bit accumulator. For stage 04, BIT $1F95 at $80:B51E and the following
BVC test bit 14 of the word, or bit 6 of $1F96 (Shotgun Ice). Stage 06
uses BIT $1F8F at $80:B512 and tests bit 6 of $1F90 (Storm Tornado).
Ownership adds ten bytes to the selector
offset in the $86:A260 directory. The original selector still ranges from
0 to 4. The second set of five lists supplies 16-color writes from bank
$85. The analogous X2 and X3 code branches past these checks at $00:B1B7
and $00:B689. This is independent of the animated program selection.

The exporter stores the two additional named palettes in each relevant
snapshot. The optional `layouts/palette-variant.json` binds the weapon ID
to the foreground and background names. Snapshot identity includes the
alternate colors, since stage 04 selectors 0 and 4 share ordinary colors
but have different alternatives. The loader precaches both sets and binds
them after startup inventory resolution, on resource switches and after
restoring the session. Ownership includes an empty weapon. Decorative
layers keep their assigned palettes.

Run `python tools/levels/regenerate_levels.py --game X1 --stage 4 --stage 6`.
ROM-backed tests verify all 1,280 explicit color entries across both layers
with transparent bank starts. The cumulative snapshot convention retains
earlier colors in slots omitted by a later list. Live checkpoint histories
and acquisition through campaign rewards remain unverified.

## Resource switches and palette playback

Level palettes are mutable. The loader keeps the original colors for every
prepared palette, including empty slots, and restores them when reloading
a level or returning from a different palette. Resource aliases that still
use the same palette leave the current animation intact. An active actor
observes the restore revision on its next update and writes its current
frame even if both resource switches occurred between updates. A held frame
keeps its countdown. Restoring colors does not allocate another texture.

## Reusable entities

`env_palette_animation` references a prepared program through `Program`.
`ActivationBounds`, `GateByCamera`, `InitializeImmediately`,
`RetireBeforeLeftBoundary`, `AffectForeground`, `AffectBackground` and
`StartEnabled` describe its policy. Enable/Disable/Toggle/Reset inputs work
through normal entity I/O. Data is decoded while preparing the level, before
the proximity instance can spawn. Live updates only advance the clock and
write the changed palette range. Resource-selector changes are picked up
without resetting the sequence. State serialization includes the program and
clock; transient palette references are reacquired after load.

`env_background_scroll` combines `Speed`, `CameraScale`, `InitialScroll`,
`WrapSize`, `CheckpointHorizontalOrigin`, `RepeatHorizontally` and
`SampleBeforeCameraUpdate`. Enable/Disable/Toggle/Reset operate independently
of the player and physics. It supplies background camera coordinates through
`IBackgroundScrollSource`; ordinary checkpoint parallax remains the fallback.

`env_shake` uses the stepped native camera algorithm: decrease the duration,
toggle the phase at `Period`, then alternate between `Amplitude` and zero.
`Duration`, `DurationVariationMask`, `RepeatInterval`, `ClockOffset`,
`MaximumPlayerX`, `AffectBackground`, `StartOnSpawn` and `UseSourceLogicClock`
are configurable. StartShake/StopShake and inherited Enable/Disable/Toggle
are regular inputs. It implements `ICameraShakeSource`. World rendering samples
the presentation offset once; it does not move collision, proximity activation
or HUD coordinates. The optional `ILogicClockSource` carries a replay's
imported counter phase rather than guessing it from an unrelated host timer.

## Wheel Gator

The measured stage presentation controller is at `03:EA4B..EABE`. It enables a
custom background controller, moves X by0100 (one pixel per update), masks the
visible X to1FFF, and sets background Y to camera Y shifted right once. The
camera value is sampled **before** that update's camera-follow pass. This order
is observable in the retained trace when the camera starts moving vertically.

Before player X reaches0F00 (3840), each logic counter divisible by64 requests
a horizontal shake: `(RNG &31)+32` updates, amplitude2, period1. `08:DF90`
initializes it; `00:E104` consumes the first decrement/toggle in the same
update. The background continues its own scroll, without that horizontal shake.
The importer emits one `env_background_scroll` and one configured `env_shake`;
the renderer contains no Gator stage-number check.

### Controller and layout regression

`StageEffectsTests` loads the actual `env_background_scroll` and `env_shake`
placements from X2/08 through the level loader. It puts another logic clock
in a menu before the gameplay clock and checks the resulting background
coordinates and shake offsets on all 1,058 rows of
`docs/parity/native-level-animation/gator-presentation.csv`. The stage issues 16
requests. A separate boundary check rejects a request at player X = 3840.
The capture supplies player X, prior camera Y, logic counter and the low five
random bits derived from each recorded request duration. The test checks the
number of RNG draws and the visible pulse sequence. It does not establish
the global RNG schedule, pixel output or whole-scene movie parity.

StartOnSpawn now initializes the shake after the enable state is known and
before synchronous spawn handlers. A StartShake or StopShake in such a handler
takes effect immediately. Source clock selection and periodic player checks
stay in the controller's own layout.

### Gator movie import

The [BSNESv115+ source receipt](../parity/gator-capsule-source.json)
covers states 0 through 7,395. At the start, slot `$1518` has selector
`$16` and dispatch state 0. The placement X is 128. The initial
horizontal background coordinate is 0. The first teleport dispatch
at 143 initializes the actor and leaves the scroll unchanged. The next
dispatch at 144 publishes X = 1 before regular host gameplay resumes.

Partial import restores the published background coordinates from
`$1E9D` and `$1EA0`. This preserves the preceding camera sample
even if the current foreground has moved. The horizontal pulse clock
comes from `$1E88..1E94`. Its current visible offset is removed once
from the tracking coordinate. The enemy dispatcher and standalone
source-clock shake both resume the phase of `$09CC`.

`X2GatorSceneryImportTests` exercises the scene controllers with and
without the optional enemy dispatcher. From the opening seed, the
first three requests at 181, 245 and 309 use the ordinary RNG, with
each pulse checked against the retained presentation fixture through
351. At 352 an additional enemy draw enters the original schedule.
A separate component test starts from the active pulse at 906 and
includes the request at 949. These intervals isolate the scroll and
shake from player movement and enemy behavior.

### Gator timed scenery palette

The shake and scroll update at `03:EA4B` is separate from type 2 selector
`$12`. The historical capture label conflated them. The event dispatch at
`80:D06E` uses the directory at `80:F838`. Its selector `$12` reaches
`04:DDB0..DE23`, a timed palette writer. The helper at `08:DE4A` scans the
16-byte slots at `1D18..1E17` for other active instances of the same selector.
The exporter shares one program across all five placements so the existing
single-instance rule applies. This event does not require a Lua trigger output.

Initialization stores `$12C0` in the local timer and the placement byte in the
directory cursor. Four placements start at offset 0. The one at (3712, 1392)
starts at offset 8, meaning zero-based frame 4. The update skips when `1F2C`
is nonzero or the low seven bits of `09FF` are zero. On eligible updates it
checks zero before decrementing. The first write follows 4,800 countdown
updates. Later writes are 1,201 eligible updates apart (reload `$04B0`).
The word directory at `06:F1A0` has eleven offsets and a negative terminator.
Each write copies 64 bytes from `05:B100 + offset` to `03A0..03DF`, starting
at color 80 relative to `0300`, then increments the palette upload request.

The generated `animations/gator-sunset.json` uses `LoopFrame = -1` to hold
the final colors. The generic `env_palette_animation` exposes `InitialDelay`
and `StartFrame`. Tests pin the routine, directory and all 352 color words,
exercise gated countdown and verify the five exported placements.

The full low-WRAM recording keeps selector `$12` at `$1D18` in state
zero through READY. At 143, initialization replaces its placement X
bytes with the timer and directory cursor. At 144 the countdown starts.
`X2GatorSunsetImportTests` compares the SHA-256 of all 7,253 consecutive
three-byte records `$1D1C..1D1E` from 143 through 7,395. It also checks
the hashes of all 64 bytes at `$03A0..03DF` after each observed write.

| State | Timer after update | Directory cursor | Event |
| ---: | ---: | ---: | --- |
| 143 | 4,800 | 0 | Initialization |
| 144 | 4,799 | 0 | First decrement |
| 4,943 | 0 | 0 | First write due on next update |
| 4,944 | 1,200 | 2 | First palette |
| 6,145 | 1,200 | 4 | Second palette |
| 7,346 | 1,200 | 6 | Third palette |

All initialized rows have the global freeze gate clear and a living
player. The clock comparison therefore covers continued eligible updates.
The separate 1,200-input [presentation capture](../parity/native-level-animation/gator-source.json)
includes earlier palette and graphics observations. The long recording
does not establish PPU upload timing, the first visible image, behavior
during competing spawns or whole-scene parity.

## Regeneration

### Additional stage-controller palettes

The common small33 actors reference 171 distinct game/program pairs before
inventory substitutions. X2 stage 07's type1/id32 controller at
`03:F55D..F5E7` contributes one more. Its separate program 21 at `05:833B`
rotates colors 5..7 in three five-update frames. The five Gator sunset
placements share one sequence. X1 adds seven inventory-dependent sequences.

The controller initializes immediately and can consume its first active tick
in that same update. It advances only for player X in `[2560,5312)`, remains
present in `[1472,7392)`, rearms after leaving to the left, and completes
permanently on the right. Its palette branch has no player-health gate.
The importer translates these conditions to the existing palette entity:

- `PresenceBounds` supplies an optional lifetime rectangle, independent of
  `ActivationBounds`; an empty rectangle leaves lifetime unconstrained.
- `RetireBeforeLeftBoundary` uses the presence left edge when configured,
  otherwise its existing activation left edge. Left retirement preserves the
  existing proximity-rearm marker. Other presence exits use ordinary `Kill` and
  the entity's existing `Respawnable` policy; this stage placement sets it false.
- `AdvanceOnInitialization` enables the source init-then-step case.
  `RequireLivingPlayer` can be disabled for this stage controller. Their defaults
  preserve the existing small33 behavior.

The optional configuration uses the entity's already serialized placement
dictionary. It adds no positional snapshot fields. The old field order has a
regression, alongside real full-snapshot continuation tests; this is not a claim
that every historical snapshot archive has been replayed.

The source receipt/extractor are
`docs/parity/native-level-animation/x2-stage07-overlay-source.json` and
`tools/parity/extract_x2_stage07_presentation.py`. The first working note named
this controller Stag incorrectly. The retained `Stag Final Climb` trace actually
records stage04; stage07 is kept under its verified numeric identity. No player
physics or historical Stag movie results are changed by this palette port.

`additional-palette-calls-source.json` also retains the X1 stage01/type1/id16
calls at `81:F499/F4E1/F531` (initialize programs1/0/1) and `81:F4CC/F550`
(advance). Its player/child/effect state machine still needs adaptation. The
bounded placed-type1 call sweep is not an exhaustive proof about every enemy,
type2-created controller or direct-VRAM graphics effect.

BG3 raster/window offsets, masks, sound74 and the native `1F53` lifecycle gate
of the stage07 controller remain separate work. Importing its palette does not
port the complete overlay or certify native PPU/cadence parity.

```powershell
python tools/levels/regenerate_levels.py
python tools/levels/regenerate_levels.py --check --no-build
```

The first command rebuilds the importer, extracts the three games, applies
versioned stage hooks, validates every palette placement/program and Gator
controller, then publishes runtime `.xlevel` assets and editable `.xproject`
sources. `--check` performs the same extraction/validation without replacing
destinations. The editable round trip retains program resources and semantic
entity properties. No runtime `subid` property was introduced.

### Palette programs checked during regeneration

The [51 stage choices](native-stage-variants.md) use 40 packages and
[41 native event streams](native-event-handlers.md). The table counts each
stream's programs and frames once. Doppler II stores both routes in
`X3/11.xlevel`. Its primary stream has 10 palette actors. The X3/14 route in
`events/vile-alive.json` contributes 12 more actors, six embedded program
entries and 54 frame records.

| Game | Streams with palette actors | Placements | Program entries | Distinct programs per game | Frame records |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 9 | 29 | 28 | 28 | 130 |
| X2 | 12 | 129 | 64 | 64 | 288 |
| X3 | 15 | 189 | 95 | 91 | 618 |
| Total | 36 | 347 | 187 | 183 | 1,036 |

The [census](../parity/native-level-animation/census.json) records 340
placements and 171 distinct programs for actor `$33`. It reaches 341
placements with the X2/07 overlay. This table also counts five X2/08
sunset activations and the X1/10 fortress sequence, bringing the total to
347. The program counts include
the two magnetic field programs and seven inventory alternatives. A frame
record can last multiple updates. Scenery checks cover three additional
X3 files separately.

A full run of `tools/levels/regenerate_levels.py` reports `40 levels validated`.
It counts selected packages and checks both Doppler II streams when processing
X3/11. Selecting `--game X3 --stage 14` resolves to that same package.
The destination count can include editable sources, runtime files, an alias
and the catalog. The [December 11 receipt](../parity/native-level-animation/validation.json)
records the earlier 41-level layout. Its final 41 updates refreshed editable
manifests while the runtime files were already current.

`tools/levels/palette_programs.py` reads the revision-checked image independently
of the C# decoder. It checks the destination color, each duration and color
word, the terminator and relative loop target, and the bounds of primary
programs. The sunset uses its own end marker and fixed interval. Regeneration
rejects unused palette programs and fractional placement drift. The editable
comparison checks every animation JSON asset, including scenery, after
recompilation. The [round-trip tests](../../tools/levels/test_animation_roundtrip.py)
check stored data. The [Doppler II tests](../../tools/levels/test_event_source_triggers.py)
remove or shift one of three activations of program `$42` in each stream.
The remaining actors still reference the program, so counting files alone
would miss these errors.
Visible update timing still depends on scheduling and transfer gates.

### Scenery checked during regeneration

The regeneration tool checks X3 scenery twice, after applying the stage hooks
and after compiling the editable project. It verifies the dimensions and the
digest of the decoded palette indices, the original event placements and the
controller settings for the Intro plane, Buffalo snow and the stage 03 overlay.
Buffalo also requires a single turbine with an immediate `OnKilled` connection
to `buffalo_snow.StopSnowfall`. Unrelated X3 stages reject stray planes and
controllers. These checks cover the stored scenery and controller wiring.
Renderer and camera behavior still require separate tests.

## Remaining precision boundaries

- Gator's palette actor additionally stalls when native graphics-work counter
  `1F38` is nonzero. Captured frames239 and242 demonstrate this without a lag
  frame. The shared sequence regression supplies that source gate explicitly;
  the general engine does not yet emulate the SNES transfer queue. This is an
  optional high-precision scheduler follow-up, not proof of full native timing.
- Native cutscene/global freeze gates `1F1A/1F2C`, X3's `1F5F` gate and campaign
  world changes are not fully mapped to engine policies.

## X3 stage02 inventory gates

At `02:FE77` the small33 initializer checks stage `1FAE` and bit 6 of
`1FC0` (weapon slot 3, Triad Thunder). The event selector determines whether
the actor survives initialization. No ammo test is involved.

| Selector | Condition | Placements |
| --- | --- | ---: |
| 00..10 | Triad Thunder absent | 9 |
| 11..1F or 58 and above | Triad Thunder acquired | 11 |
| 20..57 | Either | 3 |

The importer sets `RequiredWeapon` or `ExcludedWeapon` on the relevant
placements. Rejection precedes duplicate suppression and the first palette
write. The native exit at `02:D902` writes 87 to the event marker instead of
clearing it as `02:D917` does. XSharp removes the rejected placement for
this level instance. A fresh level load evaluates inventory again. Accepted
actors still use the normal activation rectangle and enable/disable inputs.
This covers palette admission, not the entire stage transformation.

## X1 inventory-dependent programs

  X1's eight acquired-weapon flags occupy bit 6 at `1F88 + 2 * (slot - 1)`.
  The recorded pause menu probes use the same flags. Slots 8 and 5 are
  Shotgun Ice and Storm Tornado respectively, independent of current ammo.
  The initializer at `82:F9DA` skips the remap when `00D2 == 02`. Otherwise
  stage04 tests bit 6 of `1F96` at `82:FA30` and adds 10 to program IDs
  4 through 8. Stage06 tests bit 6 of `1F90` at `82:FA24` and adds 14 to
  IDs 12 and 13. Only the initialization call uses the sum. Subsequent
  bounds checks still index by the original selector.

  The stage04 and stage06 exporters include seven additional sequences for
  ten placements. The optional pair `AlternateProgram` and `AlternateWeapon`
  lets a palette actor select its prepared sequence when spawning, based on
  membership in the GameManager inventory. Changes during playback only
  affect the next spawn. The primary program remains the duplicate key.
  The `00D2 == 02` exception belongs to the pre-stage sequence. Dispatch
  at `80:953F` routes 02 to `80:9579`, where the substate table at `80:958E`
  ends at `80:991B`. The sequence temporarily adds 13 to the stage number
  for a separate resource load at `80:961E`, then restores it. Its last
  substate sets D2 to 04 at `80:996D`, entering the stage dispatcher at
  `80:9976`. The first opening frame in `pause-menus/x1-full-timing.csv`
  records D2=04 and D3=04. Playable levels, including checkpoint starts,
  should keep the inventory rule. A future pre-stage presentation should
  use the original programs without the inventory override.
  The tests supply inventory entries directly, including zero energy.
  They do not exercise the campaign reward path or the complete stage
  transformations such as terrain or weather.

## Additional precision boundaries
- Palette animation changes tile appearance without replacing tile pixels.
  The Gator capture window240..400 shows palette changes; its observed VRAM
  writes also include scrolling tilemaps and player graphics. Those writes must
  not be mislabeled as animated level tile pixels. A complete census/port of
  separate direct-VRAM graphics programs remains open. The editor camera
  preview runs palette sequences, including the delayed Gator sunset. It
  does not simulate every animated effect across the 41 event streams.
- Native object allocation, global RNG call order and lag can change phase and
  duration in a full replay. Functional entity tests and a source clock fixture
  do not certify full scene/RNG parity with `Gator Capsule.bk2`.

## X3 foreground selection at level load

The calls at `$00:BD12` and `$00:BD56` use `$00:BE98` to select a foreground
directory entry. Stage 02 uses entry 14 when bit 6 of `$1FC0` is set
(Triad Thunder, 154 changed cells). Stage 03 uses entry 15 when bit 6 of
`$1FBE` is set (Parasitic Bomb, 117 changed cells). Each pair shares its map
and collision definitions. The background directories are unchanged.

Regenerate with `python tools/levels/regenerate_levels.py --game X3 --stage 2 --stage 3`.
The exporter stores [both scene directories](native-stage-variants.md#runtime-assembly) in `layouts/variants.json`. The loader
checks inventory after startup options and before tessellation. Zero ammo
still counts as ownership. A cell edited away from its source ID is preserved.
The regression compares row-major little-endian 16-bit foreground map IDs
against independently decoded ROM directories. It does not test obtaining
the weapons during live play or visual parity of the rendered scenes.

The level regeneration check validates the decoded variant data both after
stage hooks and after compiling the editable project. The pinned digests in
`tools/levels/regenerate_levels.py` cover ordered cell changes and inventory
conditions. Recheck the ROM directories before updating these digests.
`LevelReaderTests` loads each checkpoint's resources and checks the complete
foreground before and after restoring empty and populated map change sets.

## Shared banks during layer changes

A bank stays live while any layer uses it. If foreground and background
start with separate banks and one switches to the other, restoring the
source colors would erase active palette effects on the unchanged layer.
The loader binds each newly active bank once. A bank that leaves every
layer receives its source colors again when it returns.

The in-memory map in `JoiningPaletteBanksPreservesActiveColorsAndResetsOnlyTheReturningBank`
checks both directions at slot 251. It does not assume that each shipped
stage contains that particular layer combination.
