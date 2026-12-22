# Drill Waying (X3, event 2B)

The existing `x3/2b-drill-waying` packet and `docs/enemies/native/projectile-source.json` identify the base and projectile 14. Static review used the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC.

- $07:F05A–F1AC and $02:D8DE probe four of eight projectile slots, restore the temporary marks, place one hub, and move the base down eight pixels. $06:E360 gives 15 HP, damage 3 and receiver 02. The hub starts five pixels above the original placement.
- $08:C26F–C430 and $08:C61E–C69B attach the bit and shaft. The shaft begins 59 pixels above the hub. $08:C430–C525 gates eight two-pixel steps on script 03, holds for the release transition, then advances four pixels per update. $04:BE4F probes seven pixels above the bit with mask 7F. The first hit selects seven two-pixel steps followed by a 48-count vibration. The hub is positioned before the final bit alignment.
- $08:C3ED–C42F loads a stored downward speed of 96/256, waits until the 48-count timer expires, then clamps to the starting integer Y. $3F:9CA4 supplies script timing for existing poses. $08:C526–C61D and $06:D2EF drive the extending shaft. The broken hub signals a 96-count blink before cleanup.

The focused tests cover admission at four versus three available slots, offsets, pose boundaries, open space versus a ceiling, contact travel, vibration, stored velocity and cleanup. The engine dispatches each linked part before the base. Without original slots the admission check counts live or pending IEnemyProjectile entities. The shaft caps at nine verified boxes. Hub contact, ordinary buster damage and release are covered below. No complete parity claim.

## Original projectile slots

$07:F184 probes four vacancies and clears the temporary marks as the
recursion unwinds. $07:F115 then reserves one record for the hub.
The engine reads the free count in the X3 projectile pool, including
occupied records imported without corresponding managed actors.

$08:C3A7 calls $08:C61E and $08:C65C separately after the handshake.
Each request searches the pool anew. The hub advances even if the bit
or shaft cannot be allocated. A missing shaft leaves a functional bit.
When both fail, the managed hub waits without retrying. The native
pointer still refers to the base in that case.

$08:C71E updates only integer Y. The hub, bit and shaft each retain
their own position fractions. $08:C51F marks the bit for release and
$08:C349 frees its record in the next pass. After the hold, $08:C406
moves the hub by 96/256 pixel until the integer home Y is reached.
The final write preserves the fractional remainder and stored velocity.

X3DrillWayingReviewTests covers imported occupancy, pressure between
requests, distinct fractions, the last vibration tick, release, return
and owner cleanup. The return writes +08 at $08:C41E. For example,
43 steps of 96/256 from Y=79 reach 95.125. Both schedulers now
retain the 0.125 fraction after reaching the integer target.

## Per-slot dispatch and destruction

The normal gameplay path calls $00:DC59 from $00:D9BB before the
enemy pass at $00:D9D5. It scans eight 64-byte projectile records
in ascending order from $1318. $07:F0F3 publishes the base handshake.
The hub consumes it on its next pass. If a lower slot became free
between admission and attachment, that part has already missed the
current scan. Its next pass only initializes it. A higher slot can
initialize in the attachment scan.

$08:C51F sets mode 04 at the end of vibration. A later hub can see it
and store its return speed immediately. An earlier hub sees it on
the next pass, before the bit releases its record at $08:C349. The
shaft starts its extension on integer hub displacement and stops
after the hub has observed vibration. Tests exercise both orders
and a layout with both children in lower slots.

$07:F0F8 observes the broken hub and arms a 96-count timer. $07:F159
submits the base on even counts down through 32, multiples of four
through 16, then multiples of eight. The projectile pass reads the
previous draw signal at $08:C749. At zero the base publishes signal 2
and releases its placement through $02:D917. The next projectile pass
frees the hub and runs the final shaft burst. The shaft frees one
pass later. Forced removal of the base still clears its parts directly.

$08:C5D9 uses the shaft index at +39. The nine reviewed vertical
offsets at $06:D38D start at 56 and end in two zeroes. The second
table at $06:D39F supplies the vertical mask input. $04:D6FB checks
the logic clock every 16 ticks for sound ($06:B471, cues 23/26) and
every eight for the existing small explosion. The X mask is $10.
The Y mask is the table value plus half that value, rounded down.
Both rolls precede effect allocation, even with all 40 slots occupied.
The managed adapter caps out-of-table indexes at the last reviewed row.
The burst tests use a controlled hub break. LevelSmoke exercises the
same cleanup after damage from five ordinary X3 buster shots.

## Shaft contact

The USA ROM dispatch at $08:C526 skips mode 06. Otherwise it sets
+2C bit 7, calls $04:DD5A, $04:CA30 and $04:BF72, then updates the
extension state. The part holds the previous descriptor through the
three tests. The first nine words of $06:D2EF point to the paired
rectangles at $06:D31F through $06:D36F. The next word is zero.
The two adjacent records after $06:D36F are not inferred extensions.

- $04:CC5C counts touching edges as depth one. $04:DD71 tests
  horizontal depth >= 8 before resolving vertically. On top X moves up
  by at most four pixels. Below, X moves down by the full depth only
  for depths 1 through 5. At greater depth the head flag still applies.
- $04:DDB5 compares the corrected feet and the shaft top in byte
  arithmetic. A difference of five or more permits a lateral push of
  up to four pixels. The sign comes from contact. The blocking flag
  also depends on bit 6 of +11. When clear on a rightward push, the
  register still holds $09D8, whose low nibble sets the head flag.
  $04:CA30 probes again for the wall-jump side at the corrected position.
- $04:BF72 advances the armor descriptor by five bytes for the terrain
  box and calls $04:BFCF. The empty boarding sensor is smaller. The
  armor keeps contact flags for one physics pass and resynchronizes the
  pilot on displacement. Neither pass transfers hub motion to the rider.

The exported X3 maps contain 13 type 3, ID 2B placements (07/08/09/10
have 5/3/3/2). The muted LevelSmoke check exercises one placement per
map with both schedulers. It tests support, extension, release under
NoClip, the countdown and the final two cleanup passes. Focused tests cover edge depths, facing, fractions, collapse,
armor states and the source table. These checks do not establish
whole-scene replay parity or simultaneous contact with several vehicles.

## Release and ceiling effects

- After eight spin steps, $08:C48C calls $08:C6DC. A free small-effect
  record receives ID 21, the bit's integer X and Y + 20, a zero Y
  velocity and selector 05. Only a successful reservation queues cue
  13. $00:F64F dispatches $02:F873. Its update draws, advances the
  script and retires on culling or the flagged last pose. Unlike the
  Ganseki Mine caller, this plume stays at the release position.
- The first masked ceiling hit at $08:C4CC calls $08:C69C independently.
  Effect 16 starts at the bit's integer X and Y - 12. $00:F61D
  dispatches $02:F6F6. $02:F717 checks the base's release signal.
  The mark keeps its position while the bit advances and the hub
  retracts. It stays through blinking and clears on base release.
- The existing Drill Waying sheet contains both sequences. $3F:9CA4
  selects script 05 at $3F:9CFF (poses 5 through 13, two counts each)
  and script 08 at $3F:9D59 (fixed pose 28). No artwork was changed.
  The ROM-backed atlas test compares dimensions, origins and every RGBA
  pixel of all 33 embedded frames to assembly 58, graphics 4F and palette
  EE from the supplied revision. All 33 matched.
  The tests check the script bytes, both positions, cue admission, the
  stationary plume, the last flagged pose, mark cleanup, and zero,
  one and two free small-effect records. LevelSmoke checks the plume
  on the four maps under both schedulers. Layer order and the exact
  image submitted on the retirement frame still need video comparison.

## Hub, weapon priority and item release

The moving hub alone calls $04:CB31, after its motion and before
$02:E13F faces X and $04:CB74 checks weapons. $08:C367 calls $02:D5DA
with a 64-pixel margin *before* that motion. The original limits are
[-64, 320) on both axes, relative to the camera's top left. XSharp
extends these with the configured viewport. Both $06:D301 rectangles
are centered with half extents 9 and 4. The fixed base has immunity at
+30 and never calls the player contact helper. It still supplies
contact damage 3 and HP 15 to the hub. The bit and shaft have immunity.

The scan at $04:CB86 starts at $10D8 and visits nine records in ascending
address order, ending before $1318. $04:CBB0 transfers the first overlap
directly to $04:CEDC. With original records enabled, reusing a lower
record takes priority over the older shot. Unnumbered attacks keep host
order after the numbered ones. $04:CBA2 exits on an enabled Gravity Well
record ($0C or $15) before testing overlap. $01:A4BD and $01:B9BD clear
the respective inhibition bytes. The test uses an active field probe.
The X3 hub opts into this pass when the player is dispatched first.

On a lethal hit $08:C392 selects mode 04. $08:C448 tests that mode
*after* the bit's last movement. $07:F0F8 copies facing before testing
the mode. The blink ends at $07:F0E3 with signal 2 and a direct call
to $02:D917. That routine frees the event without a drop roll. The hub
and shaft use the record release at $02:D933.

LevelSmoke creates five ordinary NativeX3Buster shots at the moving
hub on maps 07, 08, 09 and 10 in both scheduling modes. It checks HP
12, 9, 6, 3, 0, the untouched base, collapse and cleanup. The probes
exercise the in-engine weapon controller at contact. Player-initiated
flight, other weapon-specific reactions, frozen dispatch, final draw
priority and full movie parity still need independent comparison.
