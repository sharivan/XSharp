# Flame Stag selector timing

This study uses the supplied X2 USA image with SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Dollar signs indicate
hexadecimal values. Selector numbers, poses and ages are decimal.

## First placement and entrance

`$04:BEB4` checks the stage and previous clear flag. Stage 04 bypasses
the player mode check. Stage 12 waits for mode zero. The routine requests
the room lock and returns. On a later update `$04:BEF8` waits for `$0040`
to clear.

The same successful load update writes the body origin twice.

1. `$04:BF40` takes the scroll coordinates masked with `$1F00`, adds 208
   to X and installs the air descriptor. The routine allocates the head
   flame at `$04:BF64`.
2. Execution falls through `$04:BF7D` with substate zero. The first
   handler at `$04:BF93` replaces the integer position with player X and
   player Y minus 128. It sets horizontal speed +7, upward speed zero,
   gravity 64/256 and right-facing orientation. The returned pose is 35
   from selector 12 at age zero.

`$04:BFBF` first moves on the following update. Gravity precedes motion.
Terrain correction precedes the fall-speed clamp. Floor contact wins a
corner over wall contact. Both branches advance the new animation, so
landing and wall contact return at age one. `$04:BFFB` reads the previous
terminal marker, turns and selects air at speed -4.5 with zero vertical
velocity. Movement resumes on the following update.

Landing, raise and swing follow `$04:C01F`, `$04:C032` and `$04:C049`.
The first health tick takes 60 updates, then the gauge rises every two
updates. Each increment returns before animation advance. Unlock occurs
two updates after reaching 32 HP, with idle selected and advanced once.
The first combat behavior is the wall jump.

Later, the wall drop and grab apex tests compare against `$1E78` at
`$04:C38B` and `$04:C80E`. This is the requested minimum camera Y.
Current scroll Y lives at `$1E60` and may differ when the camera follows
the player vertically.

## Decoding

`$08:C690` resolves a selector through the group pointer at
`$2F:A000 + 3 × group`, then reads a relative word offset. Each triple
holds duration, flags and pose. `$08:C673` decrements the duration. When
it reaches zero, the address advances three bytes. A terminal flag
(`$80`) on the preceding step adds the signed word at that address.
Both groups use either a full restart or an indefinite one-update hold.
An age counts completed advances and can differ from elapsed game frames.

`$04:C98C` uses the low six body flag bits to index 38 four-byte head
anchors at `$06:D0CC`. The selected head script restarts only if it changed,
then advances on the same update. The swing at ages 6 and 7 shows pose 28
with anchor 33. Only age 7 adds flag `$40`, consumed at `$04:C7B9`.
The trail at `$04:CA90` indexes the collision descriptors at `$06:D06C`
using the low nibble. It retires on the first terminal check at age 54,
before the nominal 59-update loop.

## Selector boundaries

The first terminal age is when the flag becomes visible to the next
controller check. The final column gives the age after the back edge.

| Group | Selector | First terminal age | Duration | Loop age |
| --- | ---: | ---: | ---: | ---: |
| `$58` | 0 | 14 | 23 | 0 |
| `$58` | 1 | 3 | 4 | 0 |
| `$58` | 2 | 3 | 6 | 0 |
| `$58` | 3 | 4 | 6 | 0 |
| `$58` | 4 | 0 | 16 | 0 |
| `$58` | 5 | 3 | 4 | 0 |
| `$58` | 6 | 24 | 25 | 24 |
| `$58` | 7 | 19 | 20 | 19 |
| `$58` | 8 | 107 | 108 | 0 |
| `$58` | 9 | 0 | 1 | 0 |
| `$58` | 10 | 0 | 1 | 0 |
| `$58` | 11 | 7 | 8 | 7 |
| `$58` | 12 | 0 | 16 | 0 |
| `$58` | 13 | 15 | 16 | 15 |
| `$58` | 14 | 15 | 16 | 15 |
| `$58` | 15 | 0 | 16 | 0 |
| `$58` | 16 | 31 | 32 | 31 |
| `$58` | 17 | 11 | 12 | 11 |
| `$58` | 18 | 12 | 13 | 12 |
| `$58` | 19 | 0 | 1 | 0 |
| `$58` | 20 | 20 | 21 | 20 |
| `$58` | 21 | 8 | 10 | 0 |
| `$58` | 22 | 22 | 23 | 22 |
| `$58` | 23 | 12 | 16 | 0 |
| `$58` | 24 | 14 | 18 | 0 |
| `$58` | 25 | 6 | 8 | 0 |
| `$58` | 26 | 6 | 8 | 0 |
| `$59` | 0 | 21 | 22 | 21 |
| `$59` | 1 | 10 | 14 | 0 |
| `$59` | 2 | 6 | 7 | 6 |
| `$59` | 3 | 2 | 3 | 2 |
| `$59` | 4 | 12 | 16 | 0 |
| `$59` | 5 | 12 | 16 | 0 |
| `$59` | 6 | 54 | 59 | 0 |
| `$59` | 7 | 52 | 59 | 0 |

## Regression scope

`X2FlameStagAnimationTests` covers both entry variants, wall transitions,
the grab signal, linked flames and trail collision markers. With
`XSHARP_TEST_ROM_X2` set it follows each selector through two backward
branches and compares 720 body-group and 363 effect-group samples.
The [revision-pinned catalog](../../../../MegaEDXCore/Research/mmx2-flame-stag.json)
records source spans. The original body study hashes only selectors
0 through 22. This catalog also covers 23 through 26 and the complete
second group. Selector presence does not establish use in this battle.
These are static and controller checks. A live display, audio and
whole-encounter comparison remains separate.
