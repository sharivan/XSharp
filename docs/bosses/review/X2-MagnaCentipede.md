# X2 Magna Centipede body

The supplied USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Event `34` has stage 05 placement 118 and stage 12 placement 18. The dispatch
at `04:AB67` selects body, tail, pull and throw at `04:AB76`, `04:B1FA`,
`04:B224` and `04:B28E`. This controller owns the body. It requests linked
actors and consumes their outcomes through an explicit host interface.

## Entry and decisions

- `04:AB83` and `08:E2DF` check stage 12 before checking bit 6 of
  `1FC7`. Pass that bit as `defeated` to `Begin`. A rematch is admitted
  even with the bit set. The initial transform starts on this call.
- `04:ABA8–ACA4` shrinks both scales, including the unit-size update,
  switches assembly 42 to 3F, requests the linked tail and waits 60 ticks.
  Animation 8 ends on marker bit 7. Animation 9 fills the gauge by one
  every other update. A separate two-update interval follows HP 32 before
  combat starts. Scale requests carry the sampled values because expansion
  samples before adding and contraction samples after subtracting.
- `04:AD7D–ADFA` checks the 60-tick jump timer before the 20-tick attack
  timer. Idle setup consumes a separate tick. The flip branch compares the
  player's integer Y against the body's page plus B0 and considers the
  current orientation. Attack choices use the low random nibble in the
  two 16-entry rows at `86:CED6`. The second row starts below 16 HP.
  Four completed drains replace the grab choice with a volley. A broken
  tail bypasses the draw.
- `04:ADFB–AED4`, `04:B3EB–B403` and `00:D919–D9E2` govern launches,
  gravity, the orientation change and landing. Position uses wrapped 16.8
  units, velocity uses signed 8.8 units and positive vertical speed points
  up. Ground and ceiling flags are observations from the prior collision
  pass. The [room adapter](magna-centipede/Contact.md) applies terrain correction before the weapon pass.
- `04:AED5–AF5F` requests up to three projectile 14 actors on a bit-6
  marker unless bit 7 ends the move first. The tail attack requests four
  projectile 16 actors and waits for `1F53 == F0` before restoring the
  tail. The descending role order is 2 through 0 and 3 through 0,
  respectively. Counts are requests before pool limits.
- `04:AFD4–B0C7` and `04:B5F4–B6A1` control the pull, capture, struggle
  threshold, drain and throw. The pull has 120 ticks. Arrival wins a tie
  with expiry. The 60th struggle update starts a drain before another
  struggle can be counted. `PositionCaptive` requests the host's grip
  adjustment after advancing the animation. Role 3 reports its release
  through `NotifyThrowReleased`.
- `04:ACAE–AD68` and `04:AF60–AFD3` consume the resolved weapon hit
  after the combat action. The host supplies remaining HP and weapon
  index only on accepted hits. Weapons 1B and 20 select the tail-break
  reaction while a tail remains. The hit countdown includes the hit tick.
  `04:B0C8–B1CD` handles the subsequent teleport, two independent
  direction draws, contact and the separate retry draw.
- `04:B1D2–B1F9` awaits a host defeat sequence. The stage result requests
  `1FC7 = 40` and the rematch result requests setting bit 4 of `1FD9`.
  Completion is emitted once.

## Host boundary and regressions

Call `Advance` once per update after `Begin`. Supply the current animation
marker, player and camera coordinates, contacts, child signals and a random
byte provider. Only actual decisions consume random bytes. If both animation
operations are requested, advance first unless `AdvanceAfterSet` is true.
Host-side animation, linked roles, allocation failure, player restrictions,
collision resolution, weapon damage, palette, audio playback, effects,
room state and defeat sequencing remain outside this controller. The step
reports sound requests for the modeled actions. It does not cover the
conditional music commands. The [stage 05 host](magna-centipede/README.md) now handles these requests. Full-fight parity remains open.

`X2MagnaCentipedeControlTests` covers admission, scale and gauge edges,
marker precedence, child return, HP 15/16 decisions, jump priority, gravity,
landing, both tail-break weapons, struggle and timeout ordering, drain pulse,
teleport save continuity, retry and single-route completion. Tests are
source-derived scenarios and do not compare a full live fight.
