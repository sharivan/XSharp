# Wheel Gator combat and terrain

The US X2 image used here has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
All ROM addresses below are SNES addresses. Positions denote integer pixels
unless stated otherwise.

## Collision descriptor lifetime

The pointer at +$20 survives transitions until a routine explicitly writes
another descriptor. Each row below gives the signed horizontal and vertical
center offsets followed by half-width and half-height for a left-facing actor.
$08:D865 mirrors each horizontal offset independently and includes edge contact.

| Address | Combat | Terrain radii, inset | Assignment |
| --- | --- | --- | --- |
| $06:D390 | -4, 2, 16, 18 | 22, 22, 6 | Initialization and accepted decisions at $03:B8CE |
| $06:D39A | 0, -18, 10, 14 | 1, 22, 0 | Only during the two player capture probes |
| $06:D3A4 | 0, 14, 16, 23 | 1, 22, 0 | Ambush, retry jump and unblocked drill launch |
| $06:D3AE | 0, 0, 25, 10 | 22, 22, 6 | Drill alignment threshold reached |
| $06:D3B8 | -38, 0, 5, 17 | 22, 22, 6 | Active interception scan |
| $06:D3C2 | -12, 5, 26, 14 | 22, 22, 6 | Next swallow tick, retained into digestion and counterfire |

At $03:BA79 and $03:BB09 the player probe runs at the moved body position.
Both restore $D3A4 before acting on the result. At $03:BEA1 the guard
instead keeps $D3B8 for the remainder of the tick, even if it intercepts a
weapon. The following $03:BEF3 writes $D3C2. A timeout goes to the closing
animation without executing that write. Likewise the recoil at $03:B8E1
keeps its preceding descriptor. Selecting the box by animation number alone
would lose these distinctions.

## Damage dispatch

$03:B7DD runs the action, player contact and ordinary weapon scan in that
order. $08:DA9B resolves each damage row relative to $06:F3A4. Row numbers
are decimal. Column numbers below are hexadecimal.

| Row | Address | Behavior |
| --- | --- | --- |
| 15 | $06:F643 | Regular. Strike Chain $0C and $15 deal 3 and 5. |
| 16 | $06:F669 | Guard. Both chain columns deal 5. Many ordinary shots reflect. |
| 5 | $06:F430 | Flash overrides both. $04 deals 8, $1D deals 1 and $07 reflects. All other columns return zero. |

The guard capture scan uses its own gate before the body scan. A chain hit
can trigger recoil after the action has already changed pose. The flash
timer is decremented on that same update. During a dive, $03:B9B4 sets
+$30 and clears it on the final sink movement.

## Terrain

$03:C0B8 calls the flat-terrain service $08:CD5E, then adds a separate
landing condition when the corrected integer Y exceeds camera top plus
181. There is no solid floor across the center of either packaged room.
The ordinary side probes and vertical correction preserve fractional X/Y.
The drill at $03:BDB7 moves first, then asks $08:CB5C for the raw byte
37 pixels ahead of the new X. Any nonzero result stops movement and only
$3E bypasses grinding. In the extracted stage 08 room the closed left door
returns $3D at Y 1384. Stage 12 returns $3B there.

`X2WheelGatorContactTests` covers all 114 receiver values against the
supplied source, six collision descriptors, the guard and capture boundaries,
save/restore before the digest shape change and both packaged wall layouts.
These checks do not establish a full original-game replay or admission to
the stage 12 rematch.
