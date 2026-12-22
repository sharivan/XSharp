# Wild Tank, X3 event $1D

Reviewed the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) against `x3/1d-wild-tank`, `projectile-review.md` and `native/projectile-source.json`. This is a functional controller review. No live capture or scene parity is claimed.

- $07:D011..D0E7 selects a buried ambush for placement 0 or an exposed tank for placement 1. $02:DA99 accepts integer horizontal offsets from -16 through +15. $07:D164 moves upward by 32 subpixels before checking the 80-tick timer. Selector $19 resolves outside the regular table at $3F:94CF with its end flag set, so the next update moves once more before stopping. The adapter keeps a valid body pose for that transition.
- $07:D19B..D2C7 and $07:D379..D3E7 drive the 60-update wait, half-pixel patrol, leading-edge probes, three-shot volley, 48-update reloads and two-pixel charge. Integer distance must be below 64 and fewer than two shells can be live when entering a new volley. The original checks support after patrol motion and before charge motion starting on charge update 70.
- Assembly $29 at $3F:94D2 supplies the frame durations. Selector 04 enters the single launch event on update 24 and the final recoil pose on update 62. $07:D2C8 and $06:C10B select the mirrored muzzle. The three velocities at $06:D28F are used in reverse order, with one's complement for left shots.
- $04:F8DE..FB23 and $02:D7C2 advance projectile $0D. Gravity takes effect before motion. The launch pose lasts through update 14, the horizontal pose spans 15 through 26, the flipped launch pose spans 27 through 40 and the vertical pose follows. A planted shell waits for the owner's last recoil before its 127-update countdown and 16-update blink.

With original slots enabled, the marker at `$07:D248` is consumed even if
`$07:D2C8` fails to allocate. A successful request keeps the record fractions
and initializes without movement. The next active pass integrates before
submission. `$04:F970` handles release separately. `X3EnemyVolleySlotTests`
checks a full pool, the last free record, launch pose, velocity and owner loss.

`X3WildTankReviewTests.cs` covers placement, emergence and distance boundaries, unsupported tread reversal, directional velocity and pose changes, all three launches, the start of the charge, planting, timeout and owner removal. Combat uses engine damage, collision and death adapters. Exact weapon resistance, repeated parent damage, offscreen slot retention, dust, debris, audio, drop behavior and native slope resolution remain unverified. The planted weapon response still needs a live reference.
