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

## Terrain, impact and defeat

- $07:C83F checks the live area ($02:D58A) before motion. The draw and
  contact window has a 32-pixel margin, the live area has 64. The terrain
  descriptor at $06:C0D0 uses 17-pixel half extents with a four-pixel
  vertical inset on the side samples. Flight and rolling resolve the wall
  response first. A drop checks the floor. The two samples at $07:CAC9
  use (-11,+18) for classes 1/2 and (+17,+18) for 3/4.
- Wall contact calls $04:D577 and spawns effect 21 at horizontal offset
  +18 or -13. $02:F873 raises the smoke by half a pixel per update.
  A strong landing emits selectors 04..06 and calls $04:D599. The two
  independent shake clocks ($00:E317 and $00:E348) restart on impact and
  affect display scroll only. A new impact on one axis leaves the other
  running.
- Receiver 0C ignores columns 8, 12, 17, 21 and 30 without a hit sound.
  Columns 25, 26, 34, 35 and 36 deal 16. All remaining entries in the
  38-byte row reflect. A lethal throw resolves on the next dispatch
  ($07:C8B8), emitting selectors 07,08,09,09 and requesting drop row 06
  ($06:B4A3, 160/256 empty and 96/256 health). A destroyed placed drop
  shatters immediately and waits for replacement without a pickup.

## Coverage and limits

The Ganseki Mine review tests include deployment, carrier release, spin,
terrain, wall reversals, both shake axes, debris, smoke, receiver responses,
drop boundaries and replacement. The muted X3/10 smoke test approaches the
first placed drop through camera movement, with both ordinary and original
object slots. It checks activation, fall, rebound at age 27, three pieces,
display displacement, roll and exit from the slope. These are engine
regression checks. No full original movie comparison is claimed.

Open items include original slot exhaustion, exact carrier update order,
motion of the hidden replacement record, conveyors, the global impact
flag at $7F:CD90, overlapping terrain shake sources and PPU timing.
Unrecognized placements remain inert.
