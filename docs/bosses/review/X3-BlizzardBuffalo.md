# X3 Blizzard Buffalo body control

Event `52` in the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) dispatches through `$80:FCA1` to `$03:C861`. The controller consumes one dispatched body update per call. The host provides the original placement and whether the encounter is in the stage 0C rematch. The camera and player inputs are world coordinates.

## Reviewed behavior

- `$03:C896..C9F6` distinguishes the cleared room and rematch, waits for resource readiness and faces X before moving to the entrance. The Y high byte comes from the camera. Motion uses the stored speed of −2 from `$02:D78E` until the body reaches camera X + 192. The speed remains stored through the brake and introduction. HP rises every second dispatch. The next alternate tick after reaching 32 unlocks the player.
- `$03:C9F7..CB2D` separates the wait, the player-state 74 suspension and the choice tables. The first charge samples one random low bit. Later choices depend on the previous visibility, live shards, wall contact and bit 7 of the low player Y byte. `$06:EAA5` selects a wall charge or the conditional beam path when offscreen. The second table at `$06:EAA7` has four entries. A failed special attack condition falls back to a timed charge and draws again.
- `$03:CB2E..CC1D` covers charge, impact pause, recovery and three throw attempts. The marker at selector 0A is checked before advancing. Each attempt queues 70, including a failed allocation. `$03:CE2F` counts successful ordinary shots and records the bias in pixels. At `$08:9D00` the projectile uses the bias with the launch distance. The host calls `RetireShard` once per normal ordinary child cleanup at `$08:9F5E`.
- `$03:CC1E..CD79` and `$03:CF4D..CFD8` govern grabbing, room-dependent turn, held position, struggle sampling, wall release, the 180-tick beam and stagger. Carrying and charge reuse timer fields. The body writes a player anchor before terrain correction. A beam uses the other projectile 20 branch, a 26-pixel horizontal offset and no ordinary live-shard increment.
- `$03:CA5F` handles accepted hits. Columns 08, 11 and 1E interrupt the dispatch. The temporary receiver and recovery clock follow `$02:DF64`. The supplied `docs/parity/x3-saber-damage-source.json` confirms the ordinary receiver row 13. The caller supplies a resolved hit with remaining health, so weapon arbitration and rejection logic stay outside this control.
- The timing table uses assembly 61 at `$3F:B4B7` with 15 selectors. `$04:B967` changes the current selector immediately. `$04:B94A` decrements the current duration after the body dispatch, including selector changes during the active update. The loading state exits before that decrement. Script 0A loops to its sixth entry and script 0E holds its final entry.

## Static source checks

| Start | Length | SHA-256 |
| --- | ---: | --- |
| `03:C861` | 2012 | 7d014ed9376e9d1cc34170a15a3afe35b761ddbf77502a39a9e5723ed5f812a2 |
| `06:EA8D` | 30 | 9c2db9fdba87833d168308f0dc58c17aab2f5f07fc01165d8e10f8ed71c386d2 |
| `3F:B4B7` | 229 | b79ca21bb8d851653ab84c688628daa2afdebfe096fdbd5f728348b6beee6499 |
| `08:9CE6` | 683 | c2b2cf7d7dc089e9900b55aca2f12a3d5b23fa27d57e9cbc321022a1c4917637 |

## Coverage and limits

The tests cover entry gates, the two camera-relative start heights, adjacent marker updates, HP fill, suspended wait, charge timeout and wall impact, all four visible random choices, live shots, a failed middle throw, snapshot continuation, grab priority, the 16/17 HP boundary, failed beam allocation and weakness recovery.

The host resolves player-state and collision flags, terrain correction, allocation results and accepted weapon hits. Audio, player locking, trail effects and shot requests are outputs. Actual projectile flight and collisions, graphics and window effects, external damage or stun dispatch, global player-death handling, shared defeat effects and progression are outside the model. The final body hit emits a defeat handoff. See the [stage 02 integration](../encounters/X3-BlizzardBuffalo.md) for the live host, its packaged regression and the outstanding rematch. Complete original playback remains unverified.
