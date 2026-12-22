# Drill Waying (X3, event 2B)

The existing `x3/2b-drill-waying` packet and `docs/enemies/native/projectile-source.json` identify the base and projectile 14. Static review used the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC.

- $07:F05A–F1AC and $02:D8DE probe four of eight projectile slots, restore the temporary marks, place one hub, and move the base down eight pixels. $06:E360 gives 15 HP, damage 3 and receiver 02. The hub starts five pixels above the original placement.
- $08:C26F–C430 and $08:C61E–C69B attach the bit and shaft. The shaft begins 59 pixels above the hub. $08:C430–C525 gates eight two-pixel steps on script 03, holds for the release transition, then advances four pixels per update. $04:BE4F probes seven pixels above the bit with mask 7F. The first hit selects seven two-pixel steps followed by a 48-count vibration. The hub is positioned before the final bit alignment.
- $08:C3ED–C42F loads a stored downward speed of 96/256, waits until the 48-count timer expires, then clamps to the starting integer Y. $3F:9CA4 supplies script timing for existing poses. $08:C526–C61D and $06:D2EF drive the extending shaft. The broken hub signals a 96-count blink before cleanup.

The focused tests cover admission at four versus three available slots, offsets, pose boundaries, open space versus a ceiling, contact travel, vibration, stored velocity and cleanup. The engine schedules linked parts through the owner after deferred spawns. Without original slots the admission check counts live or pending IEnemyProjectile entities. The shaft caps at nine verified boxes. Effects 16/21, weapon ordering, drops, destruction effects and live replay remain unverified. No complete parity claim.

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
and owner cleanup. The owner still coordinates the motion of all parts.
The exact intra-frame order for fragmented slots and blinking after hub
destruction needs a separate dispatch trace.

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
map with both schedulers. It tests support, extension and release under
NoClip. Focused tests cover edge depths, facing, fractions, collapse,
armor states and the source table. These checks do not establish
whole-scene replay parity or simultaneous contact with several vehicles.
