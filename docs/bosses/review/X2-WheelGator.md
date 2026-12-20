# X2 Wheel Gator logic review

The `WheelGatorControl` follows the placed 3C body in the supplied X2
USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The co-located
45 placement runs a separate arena service. Stage 08 uses the normal entry
gate. Stage 12 uses the rematch route.

## Source and decisions

- **03:B65D..B7DC, 08:E2DF.** Outside a rematch, wait for bit 7 of 1F62 and
  take the completion path if bit 6 of 1FC1 is already set. The task at
  00:AD18 supplies the normal room load. Wait for its busy word 0040 to clear.
  Initialize at camera plus (184, 240) and take a gravity step immediately.
  00:D98D subtracts 64 from the upward speed before integration. Starting at
  2048, the first negative speed is on movement update 33. 03:C0B8 adds a
  floor check strictly below camera Y + 181 to the terrain result. Health
  starts at zero. After 60 updates it fills by one every two updates and
  checks for 32 again before releasing the player.
- **03:B7DD..B95D, 06:D3CC.** The first action is a dive. The later chooser
  rejects the previous random choice. Its low nibble selects dive, volley
  or guard with weights 4/8/4. Below 16 HP and in rematches it selects dive,
  volley or drill with weights 3/5/8. The player condition at 0A0D nonzero
  and 0A07 zero can force guard once before rejection. Resolved weapon indices
  0C and 15 select recoil. Lethal damage enters the common defeat service.
  On recoil, 03:B92B calls 00:D98D before the surface check at 03:C0B8.
  Starting at Y 185, the first step moves up 481/256 pixels. Integer Y 183
  exceeds camera top + 181 for a top of 0 or 1. The branch at 03:B938
  clears upward velocity on that update. At a top of 2 it remains 481.
- **03:B95E..BC58.** Request the wave, wait for selector 4 to end, descend
  for 224 updates, then check 1F53. A player at or above camera Y + 160 with
  either low bit of 0A03 set gets the 112-update lure delay. Ambush tests
  capture while ascending and before landing, skipping the turn at the apex.
  The captured player follows at Y - 26. The hold counts updates with a
  nonzero CFF0 input mask. At 36, the escape lifts the player to camera
  Y + 184. Release consumes the first of 96 retry updates immediately.
- **03:BC59..BFAE, 06:D444.** Wheel count uses one draw. Selector 0 of the
  2F:BFD8 program signals throws at ages 126 and 170, then loops from 209
  to 85. Ages refer to the state before 08:C673 advances the program.
  The drill uses 2F:C14A for its alternate assembly. Motion probes terrain
  37 pixels ahead. Tile 3E skips the 60-update grind. Guard checks the
  incoming weapon for 60 updates, then closes. Eligible intercepted weapons
  produce four counter shots. The fifth marker interval closes the mouth.
  Interception and the transition to digestion advance the new selector
  immediately (03:BED8..BF14). The two programs at 2F:C071 and 2F:C07F
  take 35 and 79 further updates respectively. At update 114 after capture,
  03:BF16 selects the counter or returns to the decision state.
- **03:BFAF..BFE3.** The host reports completion of 2A:BFCB. Stage completion
  corresponds to the 1FC1 write. Rematch completion instead calls 08:E2F1
  and sets the high bit of 1FD9.
- **05:8639..87E5, 06:D591 and 06:D5C1.** The nested `Arena` processes 45
  separately. Its idle profile switches to five pulse profiles with repeat
  counts 1, 2, 1, 2 and 1. It acknowledges the wave on the last return.
  The outward subtraction at 05:8788 starts with carry clear. The two absolute
  increments at 05:8684 and 05:8687 address scratch 0001. The direct-page
  phase increments in 05:86E4 control the initial idle reload.

## Host contract and limits

Call each actor once in its assigned slot. Deliver `StartWave` to the arena
once. Feed `WaveActive` and the sample under the body back to its input.
Pass `Captured` to the player-height adjustment for the 1F54 bypass. The host
supplies the temporary movement suppression at 05:863D. Use a fresh arena per
placement. Body motion uses 256 units per pixel. The RNG callback must return
the next draw on each call, including rejected choices. Child results represent
allocation requests at integer coordinates. A rejected request consumes the
same action marker.

The host resolves terrain, player contact, weapon damage, common room and
defeat tasks, drill readiness, tile edits, capture damage, child allocation
and child simulation. Supply resolved hits only after the common receiver
service accepts them. `InterceptedWeapon` identifies a projectile acquired
by the guard scan. `DrillTile` is the sample after horizontal movement.
The stage-08 special door path at 81:E306, audio, display, palette, retained
slot fractions and global scheduling are outside this controller.

`X2WheelGatorControlTests` covers entry, timers, arena pulses, action choices,
marker offsets, capture and escape, drill contacts, guard, recoil, defeat and
save continuation. The [stage 08 integration](wheel-gator/README.md) exercises the packaged room separately. Whole-scene replay parity remains open.
