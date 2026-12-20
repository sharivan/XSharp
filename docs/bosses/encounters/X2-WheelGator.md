# Wheel Gator | X2 room integration

Static review of the supplied X2 USA image `637079014421563283CDED6AEAA0604597B2E33C`, level packages and C# controllers.
The notes below record the original integration plan. See the [stage 08 implementation and validation](../review/wheel-gator/README.md) and [door and timing audit](../review/wheel-gator/Timing.md) for current results and limits.

## Room ownership and camera

- In `events/native.json`, stage 08 records 142/143 place 45 then 3C at (3968,1384). Stage 12 records 20/21 place the pair at (896,1384).
  The corresponding `entities/entities.json` indices are 125/126 and 9/10. Both objects use type 3 and variant 0.
- Preserve that order. Pair on stage and placement coordinates, retaining separate lifetimes. Only 3C acquires the boss slot.
  Follow `OverdriveOstrich` for camera-column admission, `Place(respawnable: false)` and `TryBeginPlacedEncounter(rematch)`.
  Retry failed ownership before advancing past entry. `BaseEngine.TryBeginPlacedBoss` already selects the defeat callback.
- The stage 08 doors are at (3576,1383) and (3832,1383). Event 139 is 00/07/8F.
  $81:E0BD..E0EC requests both X limits at saved X + 8 (3584 and 3840), retains Y limits and waits for equality.
  Preserve `CameraBoundsController.OnCameraUpdated` ordering. The $81:E306 special branch needs a stage-specific check.
- $03:B67E checks $1F62 bit 7 for readiness and $1FC1 bit 6 for prior clearance.
  Set `Input.Rematch` from stage 12 ($08:E2DF). Rematches bypass these gates but still wait for `Loading`.
  `Signal.StartRoom` corresponds to task 01 at $00:AD18. Keep `Loading` true during busy word $0040.
- Project `Control.Health` onto the HUD on `FillHealth`. Call `Boss.OnStartBattle` on the introductory release only.
  Later releases end capture. On lethal damage release the capture binding even if only `StartDefeat | LockPlayer` is returned.
- At $03:BFAF..BFE3 ordinary clear and rematch handoff diverge. Pass `DefeatComplete` after explosion completion.
  `Boss` already notifies on explosion completion. Avoid a duplicate campaign award. $08:E2F1 and $1FD9 bit 7 still need a room-return test.

## Collision and weapon reception

- $03:B7DD..B809 orders action, player contact ($08:D752), then weapon processing ($08:D79A).
  Follow `OverdriveOstrich.OwnsWeaponCollisionPass` and `Weapon.CanHit`. The current input is prepared before motion.
  Add a post-action contact hook before hit processing in `Advance` so pose changes and recoil take effect on the same update.
- Index $06:F3A4 by twice the decimal receiver row and add its relative word to that base.
  Row 15 ($06:F643) takes 3/5 from Strike Chain columns $0C/$15. Guard row 16 ($06:F669) takes 5/5.
  Use X2 `INativeWeaponAttack.NativeWeaponIndex`. Supply a single accepted damage amount through `ResolvedHit`.
- $03:B818 and $03:BFE4 leave flash at 59 on the hit tick. Row 5 ($06:F430) takes 8 from $04 and 1 from $1D.
  $07 reflects, other columns absorb. Override the blanket invincibility from `Boss.OnDamaged`. Respect the sink gate at $03:B9B4.
- $08:D865 uses mirrored integer offsets. Left-facing combat tuples (center X,Y, half-width,height) are
  $06:D390 (-4,2,16,18), D3A4 (0,14,16,23), D3AE (0,0,25,10). Verify persistence at each transition.
- $03:BA7A and BB0A temporarily use D39A (0,-18,10,14) for capture, requiring $0A62 clear and positive masked player HP.
  $03:BEA1..BEEC checks D3B8 (-38,0,5,17) before ordinary damage. Retain the intercepted column on `ConsumeAttack`.
  D3C2 (-12,5,26,14) applies on the next swallow update. Keep bite damage ($03:BB67) separate from body contact.

## Child slots and sound

- $03:C008 requests projectile 1F through $00:DB1C. $00:FB33 dispatches to $03:E2C2.
  Map Splash, Lure, FirstWheel, SecondWheel, SpitA, SpitB and Submerged to variants 00/02/04/06/08/0A/0C.
  Consume each `Result.Spawn` once, including pool exhaustion. Track successful children for the $1F55 drill gate.
- $03:E332 centers the lure on the player's 16-pixel column. E640 clamps the submerged child to camera X +32..224.
  $03:E438/E467 share wheel movement at E4B3 (horizontal ±640, upward 1280, gravity 64 in 8.8 units).
  $03:E5B0/E5BD use ±1024 horizontally, upward 0 or 640 and damage 2. $06:E145 selects the spit pose from the retained column.
- $03:C043 requests small effect 37/10 via $00:DA97 at ±35 X. Consume its two random draws only on success.
- $03:B697 selects bank 5C. Check `Overlay-5C` against installed assets before using `PrecacheNativeSoundContext` and `PlayNativeSound`.
  $00:851E commands include 14 splash, 15 fill, 21 hit, 70 capture and 13 after the spit allocation attempt.
  $03:BDC4 sends 71 every 16 charge ticks, BE11 sends 72 on debris ticks, E742 sends 4D on wheel, lure and submerged initialization.

## Arena surface and drill

- Give 45 its own serialized `WheelGatorControl.Arena` ($05:8639). Queue `StartWave` for its next slot, once.
  Return `WaveActive` and `Sample(body.X)`. Use `AdjustPlayerY` with `Captured` for the $1F54 bypass. Suppression at $05:863D needs host input.
- Room origins are (3840,1280) and (768,1280), scenes 95 and 88. The interior is empty through Y 1535.
  Retain $03:C0B8's strict camera-top +181 landing fallback. Side walls are 3B except the stage 08 left door (3D).
- For `Phase.Charge`, sample 37 pixels ahead of the moved integer X using `ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET`.
  Neither initial room contains 3E, which skips grinding. Delay `Layout.SetMapLocal` edits until replacement IDs and door protection are verified.
- Extend `X2WheelGatorControlTests` with both map pairs, a failed child allocation, guard interception and save during a wave.
  The room host, edits, sound routing and full encounter have no live validation here.
