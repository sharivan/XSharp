# Meta Capsule (X3 event $16)

Static review of the supplied USA image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, identified by `x3/16-meta-capsule`. The previous generic controller held idle and could never reach the firing state.

* $07:C064..C12A and $06:E2F7 initialize the stationary body with 5 HP and 2 contact damage. The placement bits select ceiling mounting and automatic single use. $07:C1A0 compares the absolute integer X distance strictly below 112 for the reusable mount. There is no second range test for later shots.
* $07:C1C0..C24D reads the end marker before the animation update. The two-tick script steps in $3F:9650 reach the last opening, extension, firing and retraction frames after 20, 14, 4 and 14 updates respectively. Selector 4 decrements the 48-count hold on entry. $07:C2E8 draws the generator at opening completion and after retraction. The second draw selects 176 updates for odd results or 240 for even results. Single-use mounts transition to selector 13 and retire.
* $07:C24E..C2A6 allocates projectile $0A at the signed Y offsets in $06:C087 and sends cue $2F on success. $04:F242..F62A and $04:D308 hold it for 30 updates, select a direction once, then spend the first of 120 travel ticks before movement. The first impact creates an opposite-moving copy. The copies follow the terrain and slow down during the final 48 ticks. The angular lookup and speed components use $06:B42C and $06:E18E.
* `X3MetaCapsuleReviewTests.cs` covers both trigger edges, mounting direction, shield transitions, shot cue and time, rearming, automatic withdrawal, suspended-owner loss, initial split and free-flight expiry.

## Spark allocation and dispatch

With original object slots, both the mount at `$07:C24E` and the first
terrain impact at `$04:F44E` call `$02:D8DE`. Failure consumes the attempt.
A missed launch also skips the cue. The surviving spark follows its surface
without another split attempt if there was no free slot. Allocation copies
the integer position and keeps each record's own coordinate fractions.

The initial `$04:F254` dispatch returns before moving, displaying or
decrementing the timer. Selector 7 at `$3F:96DD` holds poses 20, 21, 20
and 22 for two ticks each. The first submission already accounts for
one script advance. The following 30 dispatches hold and aim the
spark. The reflected copy inherits the surface, opposite tangent speed
and pre-decrement lifetime. `$04:F4B3` submits it immediately. The ascending
scan at `$00:DC59` initializes a later record in the same update. A lower
record must still spend its next dispatch initializing. Neither advances
the animation during initialization.

`$04:F5AE` tests the remaining time after the decrement, including a final
submission at zero. `$04:F2D3` selects mode 4 and `$04:F2E2` returns the
record on the next dispatch. The [Carry Arm gate](X3-CarryArm.md#shared-projectile-slots)
sees that last occupied record. Tests cover exhausted pools, both split
orders, first motion and pose, expiry, fractional reuse and the arena gate.

## Mount and contact order

`$07:C2A7` requests effect 16, using the signed displacement at
`$06:C083`. The independent effect uses selector 08 (pose 23) while
the body waits, opens or closes. Its owner releases it via +3B at
`$02:F717`. Failure to reserve a small-effect record leaves the firing
sequence intact. TDC at the launch site transfers the direct page of the
owner into the spark's +3E. The analogous effect field is +1E.
`$04:F40F` checks the owner during suspension only.

The player box at `$06:C079` is centered two pixels below the body
origin on the floor and two above it on the ceiling. Sprite handles
the vertical flip. Dormant bodies skip contact. When the body is
active, `$07:C0DC` dispatches the state before selecting receiver 0D
(`$06:E667`) or 04 (`$06:E5A9`). Columns 08, 0C, 15 and 1E bypass
reflection on 0D. The tests cover all 38 columns on each side of
the transition. A lethal hit skips the remaining contact pass.

## Retirement and debris

`$07:C12B` processes the exit on the next dispatch. Withdrawal and
offscreen release are silent. A lethal exit requests seven fragments
using selectors 09 through 0C at `$06:A6F7`, a small explosion and a
drop. Each fragment consumes an orientation draw before allocation,
even with all 40 slots occupied. The vertical flip combines with the
mount orientation. Row 03 at `$06:B48B` gives 220 empty outcomes, 24
small ammo and 12 large ammo. Weapon overrides at `$06:BC26` select
health or ammo instead.

## Spark contacts

`$04:F2EB..F40E` moves the spark before checking player contact.
The player test uses the previous submission flag. A skipped blink
retains the flag. The first impact selects a tangent, with side contact
taking priority. A floor approach uses four pixels of lookahead.
A spark leaving a wall can return to diagonal flight. The original
spark and its copy have already spent their split opportunity.
The tests cover a floor-to-wall turn, a wall exit and a later impact.

## Floor and ceiling occlusion

The six placements in stage 08, object set 4 use a queue 6 body at OBJ
priority 2 and a queue 0 mount at priority 0. The branch at `$07:C2A7`
offsets the mount 32 pixels toward the terrain. `$02:F702` preserves the
orientation. The earlier mount wins overlapping OBJ pixels even where
BG1 wins the final comparison. Moving the whole capsule behind the map
would also hide the deployed body. The renderer crops the covered part
at local Y +16 before the flip, only while the matching mount is drawn.
`test_x3_meta_mount.py` runs the initialization and queue selection on
the supplied image. The managed tests check the actual draw region.

A muted BSNESv115+ pair used checkpoint 1 and repositioned the player
and camera on updates 1250 and 1300 to reach both mounts. No capsule
writes were made. Across 1284–1480 inclusive, 197 consecutive 256×224
RGBA buffers, the dispatch log and the WRAM, VRAM, CGRAM, OAM and APURAM
hashes agreed at normal speed and paused frame advance. Both runs logged
two X11 BadMatch messages and zero Waterbox hash mismatches. At 1294
the floor mount's four 16×16 tiles start at OAM 16, tile `$DE`, flags
`$0D` before horizontal mirroring, Y 97–128. The lip ends at Y 96.
At 1340 the ceiling mount uses `$8D`, Y 4–35 and the lip starts at 36.
The RGBA stream SHA-256 is
`85a808698e88c6030fcbb2c787bb28f6c009d8c54a4b430779e22e9050ba65c5`.
The deliberate moves can leave unrelated scenery stale. This comparison
covers the native OBJ order and geometry only.

## Limits

The 84 response is treated as zero damage. The full weapon link still
needs validation. The arena uses entity references for ownership and
occupancy. Recycled native pointers and raw event-bit transitions have
no direct test. Special materials, outside ceiling turns and subpixel
corner corrections still need trace comparisons. Complete runtime parity
remains unverified.
