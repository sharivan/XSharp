# Ganseki Mine (X3 event 1B)

The existing `x3/1b-ganseki-mine` entry identifies the USA image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Static review used that local
revision and the existing GansekiMine art. No new media is needed.

## Source and behavior

- $07:C777..C826 initializes left and right throws at 2.5 pixels per tick with
  half a pixel of upward speed. The placed vertical drop saves its starting
  coordinates and falls at four pixels per tick. Held variants wait for the
  carrier to supply the release signal at $07:CA07..CA50. The vertical release
  starts at rest. The carrier owns position updates and orphan cleanup.
- $02:D7C2 subtracts signed acceleration before moving. $07:C8CA..CA06
  handles wall complements, diminishing rebounds, rolling and loss of
  support. $07:CAC9 samples slope IDs 1/2 on the left and 3/4 on the right.
  Placed drops rebound once before selecting the slope or starting left.
  Carried drops stop on flat terrain.
- $06:E310 selects five HP, contact damage two, receiver 0C and animation
  table $3F:9C43. Selector zero holds frame zero. Left spin advances every
  four ticks and right spin runs in reverse every six. $06:C0CB gives the
  centered 17-pixel half extents. $04:CEDE indexes $06:E9D1 for HP damage.
- $02:D58A checks the live area before motion. $07:C885..C8A9 and
  $07:CA52..CA5F distinguish silent retirement from explosive death. Only a
  placed vertical drop waits 120 ticks and creates a new mine at its saved
  position ($07:CB0C). Its replacement receives the old placement.

## Coverage and limits

The `GansekiMine` cases in `X3GansekiMineReviewTests.cs` exercise placement,
stored speed, spin boundaries, held release, both flat-ground outcomes, wall
reversal, the right retirement boundary, the 119/120 replacement boundary
and receiver HP effects. These tests have not run in this isolated candidate.

Collision uses the engine world sweep. Per-pixel slope correction, unsupported
placement values, slot exhaustion, frame-by-frame carrier order, original
projectile rejection effects for response 80, impact debris, screen shake,
drop-table and death timing for thrown mines remain unverified. Unrecognized
placements are inert. No integrated run or whole-scene parity is claimed.
