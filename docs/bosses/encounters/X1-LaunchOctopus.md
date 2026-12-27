# X1 Launch Octopus encounter

X1 USA `449A00631208FBCC8D58209E66D0D488674B7FB1`. Stages and native event numbers are decimal. IDs and subtypes are hex. The source checklist below predates the
[packaged tests](../review/X1-LaunchOctopus.md#packaged-encounters).
The running adapter uses the shared boss door and defeat services. The checklist
records investigation targets and does not certify whole-scene parity.

## Capture position

The hold writes only the two integer words. Keeping the player's low bytes
on each placement also preserves them on the last drain and release.

```asm
81:C7AB  REP #$20       ; Select a 16-bit accumulator
81:C7AD  LDA $05        ; Boss X, integer part
81:C7AF  STA $0BAD      ; Keep the player's fraction at $0BAC
81:C7B2  LDA $08        ; Boss Y, integer part
81:C7B4  CLC
81:C7B5  ADC #$0020     ; Anchor 32 pixels below the boss
81:C7B8  STA $0BB0      ; Keep $0BAF
```

The CPU fixture in research snapshot `3710007c` initializes both origins
at (128,112) with player fractions (17,233). The integer writes yield
(32785,37097) in 1/256 units. `PlayerCaptureTests` exercises the controller
and player through 481 visits and the lethal branch. `OctopusSmoke` checks the
moving anchor, release and restore in stages 1 and 11. Other owners retain
their existing placement rules.

## Admission, camera and room exit

- The Sandbox X1 packages contain two type 3 `07/00` bodies. Both are `original_object` entries, 192 pixels right of their room's left edge.
- **01** has first door #60 at (7160,679), checkpoint 2 at (7168,680), second door #64 at (7416,679), object tiles 7 to 8 at #65 and body #66 at (7616,512). The checkpoint restores the player at (7296,512) with camera (7168,512).
- **11** has door #50 at (2296,935), object tiles 6 to 7 at #51 and body #52 at (2496,768). `BossDoor.LockDestination` sets horizontal bounds [2304,2560] here and [7424,7680] in 01.
- Register a `Boss` adapter in `X1BossesModule.Register` before the `BaseEngine.AddLaunchOctupus` fallback. Preserve the loader spelling `boss_launch_octupus`. Select the room's actor at second-door closure before `StartBossBattle` can schedule another room's boss.
- At $81:C436, $84:AAD3 checks bit 6 of the stage reward byte only below stage 9. Map regular clearance to retirement and release the door lock. For an admitted live actor, call `TryBeginPlacedEncounter(rematch)` once and consume the first delay count immediately (59 left).
- Drive `LaunchOctopusControl.Advance` once per actor update. Mirror HP to `HealthHUD` using `InitializeHealth`. On `UnlockPlayer`, call `EndPlacedIntroduction` and release the player without running the separate `Boss.StartHealthFilling` clock.
- After $84:A66D, set `Input.Defeat.Finished`. Dispatch `NotifyDefeated` once, accounting for the call already in `Boss.OnThink`. Stage 11 needs rematch cleanup and release of the native enemy slot. Event #53, type 2 `02/05`, is a `logic_clear_gate` at (2552,920). Verify `ClearGate.OnThink` waits for both actors and slots, opens three rows at 60/70/80, extends camera right to 2816 and records checkpoint 4.

## Weapon receiver, geometry and player contact

- Use `OwnsWeaponCollisionPass`. Add a post-motion hook before `Receive` so `Weapon.CanHit` sees the new pose. $81:C530 and $84:9B43 scan eight weapon slots in increasing order from $1228. Preserve one accepted response and one HP debit.
- $86:C607 and $86:C611 give the same combat center (0,-3) and radii (12,19). Terrain changes from (0,3)/(12,23) to (0,11)/(12,31). Separate `GetHitbox` and `GetCollisionBox`. Test inclusive edge contact per $84:9C0E.
- Feed X1 `INativeWeaponAttack` columns only when `UsesOriginalWeaponDamage` is true. Normal row 12 at $86:F0C7, recovery row 5 at $86:EF9B and extended row 0 at $86:EFB9 match the control's 30-column policies.
- Extended row 0 reflects via `Weapon.Reflect` except columns 27/28 (127/16 damage). Recovery still admits 27. Ordinary immune impacts retain their projectile response. A nonlethal hit leaves 59 ticks after the first decrement. Avoid a second timer in `Boss.OnDamaged`.
- The third accepted cutter in columns 13/22 severs the arms ($81:C580, $81:CAA7). Preserve animation save/resume around recoil. Exercise mixed charged and ordinary cutters with a rejected hit between them.
- Outside drain, `Effects.CheckContact` requests contact for 4. At $81:C766 use `Player.CanBeCapturedBy`, overlap and relative height. Route drain through `Player.DamageCaptured` and distinguish the finishing hit for 2 at $81:C7E4 from the ordinary release lift.

## Independent children and audio

- Bind the allocation callback to separate native pools. $82:8358 has eight projectile slots at $1428 for torpedo `1E` and vortex `1D`. $82:8321 has fifteen enemy slots at $0E68 for homing actor `08`. $82:82D3 has 31 effects at $1928. Stop each descending batch on first allocation failure.
- Give each `Projectile` its own clock. Torpedoes (radii 6,3) check player before weapon at $87:8572. Missiles (offset 4,4 and radii 4,4) check owner HP first, then weapon before player at $81:CBE6. Both deal 2. A missile retires silently on player contact. For `Outcome.Exploded`, queue 23 before `SpawnX1ImpactExplosion`.
- `Vortex` starts at camera top + 80. Queue 31 on pulse 2 and every 30 thereafter ($87:843F). Apply the last pull on owner loss. A failed spawn still changes the body collider.
- `LoseArms` attempts fragments 3 through 0 at $81:CAD2. Pair `FindFreeX1SmallEffectSlot` with `RetainX1SmallEffectPosition` before the next reservation. The host is now `OctopusFragment` in `OctopusShot.cs`. No separate cut cue was found in this allocation routine.
- Precache X1 Common with `PrecacheNativeSoundContext`. Request 1E via `PlayNativeSound` once after any successful torpedo ($81:CA5C), but before the first homing attempt ($81:C8E2) even at zero capacity. Track the successful torpedo count separately. Queue 4F on `DrainOne` even at the HP cap, 0C on fill and 13 on qualifying damage, once each.
- Use `PrecacheNativeMusic` and `PlayNativeMusic` for 2E ($81:C455) and 1E ($81:C52B) under the music gate. On refight completion $81:C9C4 resumes 1C with F5/03. Override `OnPlayBossBattleOST` and `PlayExplosionLoop` so legacy audio cannot replace the native track.
- Extend `X1LaunchOctopusControlTests` through the map host. Check partial pools, simultaneous projectile contacts, drain at the HP cap, snapshot restore with active children and exactly one victory or gate transition. Audit `NativeSoundRequested` and `NativeMusicRequested` without a device.
