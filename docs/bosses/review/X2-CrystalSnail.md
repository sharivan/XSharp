# Crystal Snail control

The standalone controller covers X2 event 1D in stage 06 and the stage 12 rematch.
Source review used the supplied USA revision with SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. The SHA-256 of the controller
range $07:B3D3..C09C is `a80a2b7984d8300131ae70e3c7647790bda83901e925e95b58e47bbf2935b29b`.

## Evidence

- $07:B3D3..B5DE checks $08:E2DF, bypasses the $1FBB completion bit in
  stage 12, waits on the room service and masks the camera coordinates.
  Entry uses a 30-update collision delay, a high-byte fall limit, five
  bounce contacts, two body scripts and 32 two-update health increments.
  The next two-update period releases control.
- $07:B5DF..B6BF dispatches 13 combat routes before damage resolution.
  The room condition $1F55 and weapon allocation pulse $1F1E feed the
  decision at $07:B6C0. The reactive path falls through the timer decrement.
  $07:B720..BAB0 covers hiding, recoil, rise, rotating dives, emergence,
  falling and volleys. The volley chooses one of four triples and allocates
  in descending order using $06:C634. $07:BAB0..BB4C starts the 600-count
  room effect. Its first decrement runs on the triggering update.
- $07:BB4D..BD49 and $07:BEAA..C020 separate the shell, apply wall damage,
  and recover by jumping or running. The horizontal capture window includes
  -16 and excludes +16. Rejoining forces the next special attack.
  $07:BD4A..BD71 delegates the common defeat sequence and chooses the
  stage or rematch completion.
- $2F:C978 and $2F:CB38 supply controller marker ages. $07:BDC6 advances
  rotation once per three parts. Motion follows $00:D919..DA21. Aiming and
  travel time follow $08:DD6A, $06:B04F, $06:F324 and $00:CC51 for arena
  distances. The controller now reads the same terminal flags as the atlas clock.

## Host contract and limits

Call `Advance` once per dispatched update with the game frame's low byte,
integer player coordinates and a lazy random-byte provider. Supply the
preceding sweep's contact flags and optional corrected 16.8 motion. Supply
resolved body damage and armor push separately. The native dislodging
weapon codes are 0D and 16. The host owns the independent shell slot and
must supply its coordinate and floor flag during pursuit. Process shot
requests in order and stop on allocation failure. The host owns child
updates, room locks, terrain, damage tables, collision rectangles, audio,
slowdown scheduling and the shared defeat handler. The two completion
requests leave campaign writes to that host.

`X2CrystalSnailControlTests` covers admission, subpixel velocity, the
collision delay, entry markers, health timing, allocation decisions,
shot order across a named snapshot, the low-health fork, dive timeout,
shell impact and retrieval boundaries and one-shot defeat completion.
These tests drive synthetic host inputs. See the [stage 06 integration](crystal-snail/README.md)
for the regular room, additional tests and the remaining visual and replay checks.
