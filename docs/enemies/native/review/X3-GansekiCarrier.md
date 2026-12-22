# Ganseki Carrier (X3 event $35)

Static review used the supplied X3 USA revision B226F7EC59283B05C1E276E2F433893F45027CAC, packet x3/35-ganseki-carrier, existing sheet and level event lists.

- $3C:AB43..AC3F and $02:E13F select the placement and face the player. The $00 patrol attaches a $1B mine at integer Y + 16. $3C:AD1A..AD9C and $B069..B135 move first, check the mine and terrain, reverse at 128 pixels, and gate fire on vertical distance below 16 and aim bit 4. X3 $06:B42C matches the shared X1 octants.
- $3C:AD9D..ADE4 and $3F:A312 give the stationary launch on update 1, four ticks per recoil frame, and alternating 30 and 80 update reload counters. $3C:AFA6 requests projectile $18 at Y - 17 and sound $13 on success. $08:C9FF and $08:CA91 move it three pixels per update and predecrement a 60 count before movement.
- $3C:AE6E..AF1A loads a left or right mine on the first update. The dive starts 144 pixels high and 50 pixels to the side. $B097 sets horizontal speed to half a pixel. The throw complements the vertical speed word, yielding an upward speed of 767/256. After retraction and a climb of at least 256 pixels the next carrier starts at the original anchor. $07:CA07 distinguishes a released mine from a missing carrier.

The supplied stage 00 uses the dive and stage 13 uses stationary guns. Unknown placements stay idle.

## Stage 07, carried rock

- Stage 07 places two carriers at (640, 1840) and (896, 1840). $3C:ABB9 and $3C:AF1B spawn event $33 with the carried-drop setting $82. At $3C:AD30 the carrier releases the rock at an absolute horizontal distance below 72 pixels, after movement and reversal checks but before firing. $3C:B136 selects script 3 starting on frame 1, with 18 ticks to the retracted pose.
- $02:E28B and $06:E388 identify a 32 HP, 4 contact damage actor using receiver 2. $02:E549 releases it when signaled or when its owner is destroyed. Ordinary owner removal clears the rock instead. $02:E65E sets downward acceleration to 32/256 per update. $02:E482 queues $49 on landing and branches on the carried flag directly to a 64-count expiration, bypassing the placed rock's rolling path. $02:E514 tests visibility before decrementing, and retires the rock on the next zero check.
- Stage 07 load set 0 lists graphics $AC and palette $014C at $08:8D0A. Events $33 and $34 share assembly $84 and graphics $AC. The separately catalogued Boulder event $39 uses $97 and $BD. The standalone rock below the rider on the supplied XSharp/Assets/Sprites/Enemies/X3/enemies1.png sheet occupies a 48 by 48 rectangle beginning at (2, 789). The child uses that existing pose and its eight foreground colors. No additional graphics were generated. The [hanging rock review](X3-HangingRock.md) confirms that this crop matches frame 1 of assembly $84.
- The carrier takes the empty branch at $3C:ABE8 if the sheet is missing or allocation fails. The new child is only for this carried form. [Independently placed rocks](X3-RollingRock.md) share the two shatter bursts at 64 and 32. Event $34 is a hanging rock with a separate terrain receiver.

## Shared projectile records

$3C:AFE6 asks for variant 1 of projectile $18. The attachment is also
present in ordinary play. Only the eight-record limit, retained fractions
and native scheduling require `--original-object-slots` for this helper.
It uses selector 8 for a mine, 9 for a rock and 12 for a stationary gun.
An empty patrol has no attachment. The dive checks for failure at $3C:AE98
and aborts. The stationary gun continues its cycle even when allocation fails.
$3C:B160 updates the attachment after movement. $08:CAB9 checks the owner and
retracts through selectors 10 or 11 to 12. The existing assembly frames
11 through 15 and their six-tick transitions come from $3F:A399..A3C6.

The moving variant competes with that attachment. $08:CA72 submits before the
timer test. A missed draw does not cancel a shot. $08:CB04 releases the record
on the following dispatch. `X3CarrierVictoroidSlotTests` checks the two variants,
zero through two available records, failed launches, retraction and cleanup.

## Carried actors, exhaust and defeat

- $3C:AF1B, $3C:AF4D and $3C:AF75 request a fresh enemy record via
  $02:D8A7. In original-slot mode, the rock, mine and next dive compete
  with map actors for 15 records. $3C:B178 writes only the integer X and Y
  of the cargo. The allocated record retains its own subpixels.
- A patrol that cannot load the cargo uses the empty branch. A dive needs
  the mine, the projectile-pool mount and the small effect in that order.
  A failed request aborts the dive. $07:CA07 checks for both the owner and
  its +3E link. The rock instead checks the owner's mode at $02:E549.
- $3C:B027 requests small effect 1E. $02:F730 checks the owner link and
  uses selector 0D ($3F:A3C7). The existing assembly cycles through frames
  16 through 21 every two ticks per pose. $02:F78C follows the carrier
  until +3E changes to 1 at the start of the hover. That pass sets upward
  speed to 3. The following pass moves the exhaust. Loss of the owner
  suppresses display and the next dispatch releases the effect.
- $06:E392 selects contact damage 4, HP 12 and receiver 02. A lethal hit
  sets owner mode 04 before the next body dispatch. The payload can read
  the signal before the explosion. $3C:ACBF calls $02:D96D four times.
  Each request consumes a random orientation, even for the skipped FF
  entries at $06:A773. Only selectors 11 and 12 emit parts (frames 25
  and 26). Row 4 supplies the default drop, with overrides 7/8 from
  $06:BC26. In a silent retirement no drop or shatter is requested.

## Existing atlas checks

The X3/00 load set 4 records at $08:88C8 and $08:88D4 bind graphics
31 (mine, palette 92) and 8A (carrier, palette 16E). $08:8D04 binds
the same carrier resources on X3/07 set 0. $08:8F44 binds the same
mine resources on X3/10 set 7. GansekiArtTests compares the 27 carrier
and 14 mine poses with the local USA ROM in each corresponding context.
The checks use the existing PNGs, frame rectangles, origins and palettes,
including the exhaust, smoke and destruction fragments. They sample the
original part list with flips and transparent indices at every pixel.
They do not render a new atlas or measure the PPU submission order.

## Regression coverage and limits

The focused cases exercise patrol and gun branches, the 71/72 rock boundary,
rock blinking, turns, reloads, shot lifetime and impact, exhaust animation
and detachment, allocation failures, subpixel retention, release, damage,
fragment poses and drop selection. The muted X3/00 smoke test uses checkpoint
2 and approaches (5760,584) through the camera event scanner. It checks
carrier position, velocity, poses and exhaust through ascent, mine tracking
and release, and the successor. The first pass reaches the target row on
update 49, signals release on 50 and shows the first free movement on 51.
Both normal and original-slot modes are exercised.

These counts are regression expectations in XSharp. A synchronized original
movie including invisible entities, reused low-slot scheduling, rendered
attachment alignment and exhaust timing has yet to be compared. Patrol
terrain still uses engine point probes. The carrier load still uses a single pose.
