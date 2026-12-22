# Tunnel Rhino projectile $26

Reviewed against X3 SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. The body allocates at $3F:EC48, copies whole pixel coordinates, and stores the owner pointer. $08:AB9B dispatches creation separately from the first role update. Keep the child hidden until `Initialized`. A carry never draws.

## Motion and scripts

| Role and source | Placement relative to allocated coordinates | Initial velocity in XSharp subpixels | Selector |
| --- | --- | --- | --- |
| Line 1/2/3, $08:AC10 | X ±46, subtract 8 from low Y byte | (0, +256 / −256 / 0) | 15 then 12 |
| Spread 1, $08:AD70 | X ±40, Y −8 | (±512, 0) | 12 |
| Spread 2, $08:AD87 | X +14, Y −24 | (+361, −361) | 13 |
| Spread 3, $08:AD87 | X −18, Y −24 | (−361, −361) | 14 |
| Carry, $08:ACF6 | Player position | (±256, −1024) | None |

Spread allocation already adds ±4 to the low X byte in the body. Both diagonals clear the horizontal flip bit at $08:AD8F independently of the owner. Tables $86:EFD6, $86:EFE7 and $86:E18E select offset and velocity pairs. The scripts at $3F:B9FB through $3F:BA23 loop poses 26–28, 29–31, 32–34 and 35–36 respectively, with three updates per pose. $04:B94A consumes an update on selection.

Line 1 and 2 move vertically for 16 updates, then hold position for 96 without clearing the stored vertical speed until release. Line 3 waits 160. Selector 12 starts on the last wait update. Horizontal speed increases by 64 subpixels per update up to 1024 in magnitude.

## Shared projectile allocation

$02:D8DE scans eight $40-byte records at $1318..$14D8 in ascending order.
It checks the first word and returns the first free address. The init
routines write integer coordinates at offsets 5 and 8. The fractions at
4 and 7 survive $02:D933 and slot reuse. The normal dispatch at $00:DC59
visits these addresses in order before the boss pass.

| Projectile | Admission or setup in X3 USA |
| --- | --- |
| $20 Blizzard Buffalo | $03:CE0A, $03:CE31, $03:CE6D |
| $21 Blast Hornet | $39:A1A3, $39:A1DC, $39:A213, $39:A26E |
| $22 Gravity Beetle | $13:F87C, $13:F8A9, $13:F8E4, $13:F922, $13:F949 |
| $23 Toxic Seahorse | $13:E9DE, $13:E9EF, $13:EA06, $13:EA21 |
| $24 Crush Crawfish | $03:D5F6, $03:D61C, $03:D630, $03:D644, $03:D664 |
| $25 Neon Tiger | $13:E403, $13:E41B, $13:E461 |
| $26 Tunnel Rhino | $3F:EBE3, $3F:EC04, $3F:EC1A, $3F:EC48 |
| $27 Volt Catfish | $13:F119..F1BF |

With original slots enabled, X3BossProjectiles shares the enemy pool with
Snow Rider, its pilot, Head Gunner and Crablaster. The actor reserves its
record before spawning. The death event releases it. Pending or active X3
shots without a record still reduce the boss budget once. Only actors using
the shared allocator inherit addresses and fractions. Disabled native slots
keep the existing local eight-shot budget and ordinary launch coordinates.

$3F:EC1A allocates spread drills in descending order until the first
failure. $3F:EA7A still sets the owner's $3D to three and requests $70.
The strict stage 07 test fills seven records and leaves $13D8 with
fractions $40/$C0. Only drill 3 can spawn. After restoring the unrestricted
spread, it also checks physical ownership through the final submission
and across serialization. The mixed Snow Rider regression checks the
same budget from the Gravity Beetle host before and after pellet removal.

## Shared projectile visibility

The projectile pass ($00:DC59) runs before the camera update. The line
and spread handlers at $08:ABEA and $08:AD4C dispatch movement first.
For a surviving slot their tails call $04:CB74, $04:CB31, $02:D636 and
$04:B94A in order. Both contact checks read the old $0E. A fresh slot
has zero there because $02:D933 clears it. A damaging role can draw
its first pose before its first contact.

$02:D636 uses integer object coordinates and the previous foreground
scroll at $1E5D and $1E60, including any camera pulse. Add 32 to each
relative coordinate and compare the unsigned words against 320 and 288.
The accepted range is [−32,288) by [−32,256). X3ProjectileWindow models
this calculation independently of the display resolution. Callers keep
their own contact order. For example, Gravity Beetle's orb tests current
visibility while the drills test the preceding submission.

At $08:ACD3 and $08:ADEB an embedded drill moves before testing $0E.
A clear flag skips the pulse and reaches $08:AE02. This decrements the
owner reservation once and sets state 4. The handler returns through
the common submission and animation tail, so a receding shake can make
the last pose eligible again. $08:AE15 clears the slot on its next
dispatch through $02:D933. The level smoke test tracks the three spread
drills across a restore, including their margin, release and cleanup.

## Update order

1. Pass the previous visibility result as `Offscreen`. $02:D636 refreshes it after motion and contacts. Owner defeat retires initialized slots without releasing a count.
2. `ProbeTerrain` sees the attempted position after integration in flight or carry. Apply its correction once. Any terrain contact embeds a damaging shot. Line then uses +80 or −176 subpixels horizontally. Spread divides both signed registers by four with arithmetic shifts before converting positive-up Y to positive-down Y ($08:AE47).
3. Carry subtracts 64 from native vertical speed before motion. At $08:AD22..AD4B ground retires the slot immediately, including simultaneous wall contact. An airborne wall zeroes horizontal speed. On `MovePlayer`, copy only corrected integer X/Y and retain the player's fractions. Carry bypasses weapons, contact damage and animation.
4. Embedded drills move without probing. Leaving the visibility range releases the owner's count before sound. Otherwise $08:ACE6 and $08:ADFB request cue $73 on the first embedded move and every 32 moves thereafter, before $04:CB74 tests weapons. Check `PulseRequested` even on `Release`. Do not also play the compatibility `Pulse` result.
5. A lethal hit releases once. The ordinary receiver $0D has no positive damage columns, so the simultaneous lethal hit regression injects that result to test ordering. Call `NotifyDrillRemoved()` only for `Release`, never for `Retire`.

`X3TunnelRhinoDrillTests` covers these isolated control paths and named and positional saves with `BossSnapshot`. Probe and weapon results are injected. Audio playback, real map probes, scheduling, rendering and a complete encounter replay require separate integration coverage.
