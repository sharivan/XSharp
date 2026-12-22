# Toxic Seahorse hostile acid projectiles

The X3 USA image `B226F7EC59283B05C1E276E2F433893F45027CAC` dispatches
hostile projectile `$23` via `$80:F9E9` to `$39:A559`. The body requests
one shot or a pair at `$13:E9DC..EA66`. Droplets re-enter the same pool
at `$39:A9F8`. Animation group `$93` points to `$3F:B8A0`. This group
is one greater than the body group at `$06:E43C`. It is independent of
the assembly and graphics selectors. The stage recipe binds all ten images from assembly $93 against
the shared static page and renders them with the fixed liquid palette.

| Dispatch | Initialization | Collision half extents and side inset | HP / contact | Animation scripts |
| --- | --- | --- | --- | --- |
| Single | `$39:A590` | `$06:EF50` 9 × 9, inset 2 | 16 / 4 | 1, 2, 3 |
| Droplet | `$39:A5B8` | `$06:EF5A` 4 × 4, inset 1 | 2 / 2 | 0 |
| Pair | `$39:A5F0` | `$06:EF64` 9 × 9, inset 1 | 16 / 4 | 3, 2 |

## Timing and movement

Construct one controller on the first slot dispatch. Advance it once
per subsequent projectile update. Supply the owner's mode, action and
substep at that instant, before the next body update. Resolve corrected
origin plus terrain bits for sides (1/2), floor (4) and ceiling (8).
The original uses upward-positive Y velocity. The controller uses
downward-positive XSharp values. A native unit is 1/256 pixel.

- `$39:A661` waits for script 1's end marker after twelve animation
  updates. The next dispatch selects script 2. A later dispatch with
  owner substep 6 or action 10 launches at ±2 pixels per update, with
  motion beginning on the following dispatch.
- `$39:A6A8` tests ceiling priority. On other collisions the parent turns,
  acquires horizontal magnitude 496 and upward 124, and requests two
  droplets. Ceiling contact requests four droplets starting at index 2,
  one splash at Y−4 and retirement. Allocate only the successful prefix
  in order. The parent slot remains occupied through the collision.
- `$39:A70C` applies gravity 64 before motion, then horizontal drag 16
  unless floor contact retires the droplet. `$06:EF6E` supplies signed
  integer speeds −2, −3, −2, −3, +2, +3, negated when facing right.
- `$39:A78C` sets ±4 and script 2. `$39:A7B4` advances the script and
  visibility before returning to the common pass, which runs those
  helpers again. Falling wall contact forces bit 6 on and reverses
  horizontal speed. Floor wins at a corner. The first orb gets ±336
  and upward 1152 on landing. The second aims at X with magnitude 384
  on the following preparation update. Equality chooses right.
- `$39:A8AA` retires the first orb on a subsequent wall bounce and
  reverses the second. Each successive floor hit consumes an extra
  reset update and a preparation update. Only the second counts down
  from six. The initial floor hit is outside this counter.

## Weapon, player and cleanup ordering

`$39:A638` and `$39:A73D` use receiver 2 (`$06:E55D`) before player
contact. Return the accepted X3 weapon column from the host's weapon
callback. The controller applies the table exactly once. A lethal hit
or surviving columns 4/5 request four ordinary fragments. Surviving
columns 13/22/33 request four frozen fragments. A successful touch
retires a paired orb and requests spray. A single does not retire on
touch. Droplets never scan weapons. They inherit receiver 3 from
`$02:D8DE` and test player contact with refreshed visibility, including
the last floor dispatch. Offscreen visibility alone never retires a slot.

`$39:A61C` checks the owner's defeat before motion. `$39:A95F` frees
the slot on the next update and requests the shared explosion only
when substep +03 was nonzero. Local retirement paths clear +03.
Each spray from `$39:AA37` requests effect `$10/0D` at X offsets 0,
+4, −4, in order. Consume one RNG draw per successful small-slot
allocation to set upward velocity to 256 plus the low random byte.
Splash requests at `$39:A9AD` use script 4, with attribute `$3B` at
Y−4 on ceiling or `$BB` at Y+5 on floor.

## Slot order and fractional contact

`$00:DC59..DC7A` visits the eight projectile records from `$1318` through
`$14D8` in ascending steps of `$40`. The loop reads each active flag on
arrival. A droplet allocated by `$39:A9F8` ahead of its parent therefore
runs `$39:A5B8` during the split update and first moves at `$39:A6FD` on
the next update. A record behind the cursor starts a tick later. The
stage regression covers both cases with original object slots enabled.
The first failing case placed a child at `$1358` from `$1318` on local
update 620 and detected the missing motion on 621.

`$02:D933` and `$02:D8DE` preserve fractions at +04 and +07. Paired
allocation at `$13:EA21` writes integer XY. Three horizontal steps add
11 + 208/256 pixels to a rightward orb. A reused X fraction of `$30`
carries into the next integer pixel, while `$2F` does not. The inclusive
integer test at `$04:CC5C` compares the buster half width 4 (`$06:B7FB`)
and pair half width 9 (`$06:EF64`). With vertical overlap, horizontal
separation 13 hits and 14 misses. The controller test covers both sides
of the carry. In the packaged test this explains four misses with
original slots at local updates 3779, 4219, 4439 and 4879.

The source test checks the dispatcher, descriptors, velocity table,
script table, allocation path and receiver bytes. Component tests
provide terrain and callbacks explicitly. The host still owns slot
residue and ordering, weapon-side effects, special shared hit modes,
small-effect allocation and rendering, the spray scratch Y offset
at `$0002`, audio and actual room checks. No whole-scene parity claim.
