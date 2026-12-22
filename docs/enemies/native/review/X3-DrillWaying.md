# Drill Waying (X3, event 2B)

The existing `x3/2b-drill-waying` packet and `docs/enemies/native/projectile-source.json` identify the base and projectile 14. Static review used the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC.

- $07:F05A–F1AC and $02:D8DE probe four of eight projectile slots, restore the temporary marks, place one hub, and move the base down eight pixels. $06:E360 gives 15 HP, damage 3 and receiver 02. The hub starts five pixels above the original placement.
- $08:C26F–C430 and $08:C61E–C69B attach the bit and shaft. The shaft begins 59 pixels above the hub. $08:C430–C525 gates eight two-pixel steps on script 03, holds for the release transition, then advances four pixels per update. $04:BE4F probes seven pixels above the bit with mask 7F. The first hit selects seven two-pixel steps followed by a 48-count vibration. The hub is positioned before the final bit alignment.
- $08:C3ED–C42F loads a stored downward speed of 96/256, waits until the 48-count timer expires, then clamps to the starting integer Y. $3F:9CA4 supplies script timing for existing poses. $08:C526–C61D and $06:D2EF drive the extending shaft. The broken hub signals a 96-count blink before cleanup.

The focused tests cover admission at four versus three available slots, offsets, pose boundaries, open space versus a ceiling, contact travel, vibration, stored velocity and cleanup. The engine schedules linked parts through the owner after deferred spawns. Without original slots the admission check counts live or pending IEnemyProjectile entities. The shaft uses engine solid collision and caps at nine verified boxes. Native player and ride armor push handling, effects 16/21, weapon ordering, drops, destruction effects and live replay remain unverified. No complete parity claim.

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
