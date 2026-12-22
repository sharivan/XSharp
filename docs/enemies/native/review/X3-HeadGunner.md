# Head Gunner (X3 event 18)

The X3 USA placement entry at $07:C43F belongs to both gunner types. The existing roster
selects the variant. The low seven placement bits choose the initial facing. The body
moves up eight pixels, then remains stationary. $07:C717 compares integer X positions
each update. A player behind the gun pauses its attack countdown while the animation
continues. At equal X the left-facing gun advances.

$07:C59E..C64A alternates two firing heights. The first 48 updates arm the sequence.
After Blast Hornet the standard gun reloads for 48 and 96 updates in turn. The flagged fourth pose
of each five-pose animation spawns one shot. With the target always in front the first
two releases are updates 60 and 108. $3F:95B6 supplies the selectors and timing,
and $06:C0B3 supplies the two mirrored muzzle offsets. With reinforcement, $07:C5B6 and
$07:C5CE instead select 64 and 144 updates, poses 3 and 5, and the
mortar action. Both variants can take this path. In Catfish, a standard
placement at (1664, 2480) initializes at 746. It selects the first
reinforced attack at 794 and the second at 858, entering action 02.

$07:C64B and $04:F62B..F767 describe projectile 0B. Standard horizontal speed is
624 subpixels per update. The reinforced gun adds 256 and starts steering after ten
moves. The direction selector uses $06:B42C and $06:E18E. A correction cannot turn
the projectile backward or reverse an established vertical direction. The mortar
uses its launch velocity and adds 90 downward subpixels before each move. Both forms
expire on update 48. The existing projectile-source.json entries pin the launch and
animation evidence to X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC.

X3HeadGunnerReviewTests exercises the placement boundary, alternating release ticks,
the one-shot marker latch, position, velocity, cue, flight lifetime and steering.
The customer review tests cover the mortar cycle and signed launch arithmetic.

## Durability and drill recovery

$02:E15C reads the five-byte event record at $06:E301. The last
three bytes give contact 4, HP 12 and receiver 04. $07:C475..C4A5 adds
2 contact damage and 6 HP to the custom type and also to a standard
gun when $1FBE bit 6 (Blast Hornet) is clear. Both paths write 1 to
+38. This flag also selects the attack schedule, idle frame and collision
record. $07:C66A copies it to the shot for steering. The placement type
still selects the sheet. The initial update for a streamed placement
returns from routine 00 before starting the 48-update attack countdown.

$07:C51F calls $04:CB74 after the attack, using the weapon's current
phase. $04:CEDC selects the row at $06:E5A9 through receiver 04.
The extractor now checks this row alongside the existing default
and Crablaster rows. For positive numeric hits, ordinary and charged
Tornado Fang (0E and 17) remove 2 and 6 HP respectively. $04:CF68
sets routine 0A and a timer of 16 after a surviving drill impact.
$07:C4F5 calls $02:DDF6 instead of the attack and contact path.
The timer reaches zero on the sixteenth subsequent update, which
restores routine 02. The next update runs the attack again. The shot's
own delay is separate. In Catfish, a continuous overlap gives impacts
at 553 and 583, with no player damage or horizontal recoil.

## Ordered receivers and offscreen retirement

At $07:C50D, byte +38 selects the upper receiver. The native records
below use offsets from the adjusted gun origin and half extents. Mirror
the X offset when facing right.

| Record | Left-facing center | Half extents | Use |
| --- | --- | --- | --- |
| $06:C095 | (-3, -6) | (12, 8) | Reinforced gun, including the custom variant |
| $06:C09F | (0, -10) | (16, 11) | Standard gun after Blast Hornet |
| $06:C0A9 | (-4, 12) | (19, 12) | Base |

$07:C51F invokes $04:CB74 with the upper receiver first. Only a zero
result retries the pass with the base. The XSharp controller tests the
same snapshot of player shots on both passes. An earlier shot at the
base cannot take precedence over a later one at the top. Outside that
pass the broad box encloses both regions and precise overlap uses the
two separate parts.

$07:C502 checks $02:D58A before normal attack dispatch. The previous
camera scroll defines the visible area extended by 64 pixels on each
side, with exclusive right and bottom edges. In Catfish, scroll 1353
puts the gun at X 1288 one pixel beyond that margin. At sample 624 it
is inactive but occupies $0D98 in routine 04/02. The slot clears at 625.
The drill response bypasses the normal offscreen check.

## Projectile dispatch and effects

$04:F63D sets receiver 02, contact and HP 1, lifetime 48 and smoke
counter 5. With native slots enabled, the initialization dispatch does
not move or display the projectile. $04:F6D5 moves first, then checks
submission. A failed submission selects silent removal before terrain
or smoke. $04:F6E5 tests mask 07. On solid tiles the ceiling correction
at $04:C481 sets bit 08, which leaves flight active. The floor correction
at $04:C5EB sets bit 04. Both preserve fractional Y. On a lethal hit,
impact or timeout, $04:F75B requests an explosion and releases the
projectile on the next dispatch.

$04:F72E requests effect 10 every five horizontal flight updates.
$04:F768 uses signed offsets +10 and -11 from $06:D245 and sets
upward speed to 80 subpixels. A failed request still reloads the counter.
Mortars skip this trail. Instead $07:C620 calls $07:C728 even when
there is no projectile slot. This stationary effect uses body Y minus 17.

## Defeat and item selection

With native slots, lethal damage selects defeat for the next dispatch.
$07:C556 requests four pieces via $02:D96D. Each consumes one random
orientation before checking space. $06:A6FF selects scripts 9 through
12, frames 22 through 25 in the existing sheet. The explosion precedes
the drop. $07:C580 indexes $06:BC26 by the lethal weapon column.
The controller records this column's choice on the victim. The ROM
reads shared $1F2F, so simultaneous kills still need comparison.

| Weapon column (decimal) | Row | Low byte of fifth draw |
| --- | --- | --- |
| 13, 22, 33 | 7 | Small health below 128, otherwise big health |
| 7, 16 | 8 | Small ammo below 128, otherwise big ammo |
| Other | 0 | Nothing below 191, small health through 230, small ammo through 254, life at 255 |

$04:D5E5 consumes the draw before allocating an item. Tests exercise
the band boundaries, reduced effect capacity, both firing directions,
slot release, animation, ceiling and floor contact. Column 08 now
avoids an HP debit. Its link behavior, other special responses,
sloped terrain, exact simultaneous collision order and final rendered
frames remain open. The partial checks do not establish scene parity.
