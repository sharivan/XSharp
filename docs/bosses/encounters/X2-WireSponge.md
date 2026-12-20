# Wire Sponge | X2 room integration

For current results see the [stage 02 integration](../review/wire-sponge/README.md).
The following notes outline the original integration plan.

Static review of the supplied X2 USA image `637079014421563283CDED6AEAA0604597B2E33C`, level packages and C# controllers.
The entry hook supplies a concrete candidate for the external landing signal left open in `review/X2-WireSponge.md`.

## Room ownership and camera

- Add type 3, ID 23, variant 0 to `X2BossesModule.Register`. In `events/native.json`, stage 02 record 107 is at (6272,135).
  Stage 12 record 19 is at (896,1159). Use `SpawnOnCameraColumn` and `Place(respawnable: false)` as in the Overdrive factory.
- Stage 02 records 105/106 supply the second door at (6136,135) and a camera lock with minimum X 6144.
  $00:DC50..DDB4 scans camera bands. Preserve `CameraBoundsController.OnCameraUpdated` effective-limit order ($00:E166..E26C).
  The stage 12 record has no equivalent adjacent door or lock. Confirm which teleport activates the fight before claiming the room.
- Construct `WireSpongeControl(rematch, cleared)` once per body. Use stage 12 for the $08:E2DF route.
  $04:9A40 checks $1FC5 bit 6 only for the ordinary room. Check the stage 02 campaign clear mapping separately.
- Acquire `Boss.TryBeginPlacedEncounter(rematch)` once before consuming the one-shot entry request.
  Ordinary entry requests task 07 at $00:AD18. Map $0040 to `Input.Loading`, using whole-pixel `Engine.Camera.LeftTop`.
  On load completion the controller masks each axis with $1F00 and adds 208 or 192 to X.
- Let `FillPulse` drive health display. `ReleasePlayer` calls `Boss.OnStartBattle` once. Do not start another health timer.
  $04:A735..A756 distinguishes `AwardWeapon` from `ClearRematch`. Gate `DefeatComplete` on actual split or explosion completion.
  The default explosion already calls `NotifyDefeated`. Ensure the split route also hands off exactly once.

## Hit selection

- $04:9CC4..9CEB checks contact after the action, then weapons. Use `OwnsWeaponCollisionPass` and `CheckOriginalWeapons`.
  Add a post-action service point in `Advance` to resolve the current pose before consuming `RemainingHealth`.
  This input is accepted HP after damage. Feed it once and leave it absent on reflection or a miss.
- $08:DA9B uses relative offsets from $06:F3A4 and X2 `INativeWeaponAttack.NativeWeaponIndex`.
  Row 09 ($06:F560) takes 2/5 from $0B/$14. Both can cause recoil. Only lethal $0B selects split at $04:A757.
- $04:A507 selects row 00 ($06:F456), reflecting all 38 columns during charge. Distinguish $80 reflection from zero damage.
  $04:9CD1..9CE0 checks flash row 05 ($06:F430). It takes 8 from $04 and 1 from $1D, reflects $07 and absorbs the rest.
  $04:9D12 and A8ED leave 59 hit ticks immediately. Override blanket `Boss.OnDamaged` immunity. Retain $08:D79A eligibility checks.
- $08:D865 uses inclusive integer contact and mirrored X offsets. Left-facing tuples (center X,Y, half-width,height) are
  $06:C989 (0,0,17,25) normally, C993 (-8,-4,14,23) during pull through reverse and C99D (-1,-3,14,29) while ceiling-linked.
  $04:A6A3 restores the normal shape on recoil. Keep `GetHitbox` separate from `GetCollisionBox`.

## Hook acknowledgements and child scheduling

- Expand `Effects.Children` in order, honoring `Spawn.Count` and omitted Y. Use `SnesObjectPoolController.GetOrCreate`
  for projectile slots (base $1318, stride 64, count 8 at $00:DB1C) and small slots ($1818, 32, 40 at $00:DA97).
- Projectile 10 enters $03:D5C9. Pull, guard, ceiling and entry dispatch to D5DF/D6AF/D86E/D968.
  Small 1F links enter $03:ECBE, then ECD3/EDA0/EE88/EF88 in the same role order. $7F:CD90 tracks extension.
- **Landing handoff.** At $03:D9B8..D9D7 the entry hook compares its Y with owner Y minus 41.
  Strictly below that line (larger Y), it snaps to the owner and writes $80 to owner +$0F.
  Latch this as `Input.End` for `LandingEnd`. Test equality and the following pixel with the body and hook in actual slot order.
  $04:9C01 waits without advancing the script. Do not synthesize a timeout when the hook cannot allocate.
- Feed $7F:CD91 into `LinkSignal`. D692/D906 write 1 for contact, D744 writes FF on guard interruption,
  D85A/D956 write 2 on return. Honor `ReleaseLinks` and `CancelChildren` on the matching owner only.
- $03:DA27 launches a seed via $04:81C1 at speed $0600, gravity $40, HP 5 and contact damage 2.
  DB13 requests growth at $03:EFFC. Count successful allocations at $04:A455..A493 until $03:F159..F161.
  Use this lifetime for `ActiveSeeds` so a seed in growth still contributes to the climb gate.
- Storm and lightning enter $03:DC43/DCEE. Flash and aura use $03:F166/F19A. Split requests at $04:A7E8/A81F/A87D need separate handling.

## Terrain and audio

- `Input.Resolve` receives the integrated body. Probe `ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET`.
  Resolve X before Y ($08:CD5E), return integer corrections and keep fractions. C989/C993 share terrain (0,0,17,25), inset 4.
  C99D uses (-1,-3,14,29), inset 4, from $04:A35C to A4B0. Suppress floor lookahead when +$2F is set ($08:CDE2).
- $04:A969..A9AF consumes rejected lightning offsets outside camera-relative X [8,248). Keep this separate from map collision.
- $04:9A58 selects bank 58. Verify the installed `Overlay-58` binding before `BaseEngine.PlayNativeSound`.
  Commands 15/21/74 mark health, accepted hit and charge. $04:A576/A5C1/A606 queue 29/2B/2B before allocation.
  Hook launch queues 72 at $03:D64B/D7BD/D8C8, seed launch 73 at $03:DAA2.
- Extend `X2WireSpongeControlTests` with hook-driven landing, seed growth, failed slot allocation and split handoff.
  Actual room traversal, child scheduling, sound playback and full combat remain unverified.
