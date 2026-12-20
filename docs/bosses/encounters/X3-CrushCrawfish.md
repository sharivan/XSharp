# X3 Crush Crawfish encounter integration

Static review of local USA SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
Addresses and IDs prefixed with `$` are hexadecimal. Coordinates are world pixels.

The [stage 06 implementation](../review/crush-crawfish/README.md) now
covers the ordinary encounter. The following integration notes describe
the original requirements, including the still-pending rematch.

## Admission and camera

- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel` contains type 3 event 127, ID `$54`, subtype 0, flags 4 at (6176,1664). Match `events/native.json` against `entities/entities.json` by ID, subtype and placement.
- Checkpoint 2 starts the camera at (5888,1536). Crossing X 6096 changes object tiles 9 → 10. Door events 119 and 125 at (5880,1639) and (6136,1639) use parameters `$0A/$8A`.
- `BossDoor.LockDestination` targets the second door's X + 8. With camera Y unchanged, `Engine.Camera.LeftTop` becomes (6144,1536) and `$03:D107` places the body at (6336,1504). Supply the event origin first for facing.
- `12.xlevel` event 63 at (2944,1152) shares its position with three other candidates. `$04:D8CF` tests stage `$0C`. `$03:D082` requires `$1FE0 == 9` and waits for `$09DA == 0` there. Ordinary ownership uses `$1FC2 & $40`.
- `SandboxContent.CreateModules` already loads `X3BossesModule`. In `XSharp.Bosses.X3/Module.cs`, register `OriginalGame.X3, 0x54` for subtype 0. `LevelEntityLoader` routes untagged `original_object` records through `AddObjectEvent` to the registry.
- Defer rematch selection until the active room is known. `BaseEngine.CreateBoss<T>(origin)` immediately replaces the single current boss and wires defeat. The ordinary door calls `StartBossBattle` on closing and owns the spawn delay. For a camera-admitted rematch use `Boss.TryBeginPlacedEncounter(true)` once the selector matches. Avoid scheduling a second spawn.
- Feed `CrushCrawfishInput.Gauntlet`, `SelectedForRematch`, `PlayerState`, `AlreadyCleared`, `RoomBusy` and `PlayerGrounded`. Rematch setup writes `$1F18 = 9` and calls `$00:B1DC` at `$03:D0C3`.

## Contact and receiver

- `$03:D126 → $06:EC65` defines a centered 68×48 body with terrain inset 4. Use separate `GetHitbox()` and `GetCollisionBox()` overrides. Contact includes touching edges at `$04:CC5C`.
- Resolve `INativeWeaponAttack.NativeWeaponIndex` against `Receiver` through `$04:CEDC` and `$06:E4A5`. Row `$17` at `$06:E809` gives columns `$00/$01/$03/$06` damage 1/1/2/1 and `$09/$0F/$1B/$12` damage 3/3/2/3. Only `$12` uses state 12.
- Row `$01` at `$06:E641` is zero except `$04 = $80`. `$04:CFEC` handles a blocked weapon and its side effects. Never debit 128 HP. `$02:DF64` restores the receiver before action, so the 90-tick recovery counter alone cannot determine immunity.
- `CrushCrawfishControl.Advance` consumes `WeaponId` and net `AcceptedDamage` after action and debits before checking cooldown. Resolve the same-update receiver at expiry. Keep HP in one place and reconcile `Boss.OnTakeDamage`, `OnDamaged`, `GetWeaponDamage` and persistent Saber pulses.

## Terrain and capture

- In the stage 06 foreground, the interior floor row starts at Y 1728 with collision `$3B`. The corresponding shared room in stage 12 starts its floor at Y 1216. Query live maps after door edits via `Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)` as in `HammaHamma.cs`.
- `$04:C0F7` probes the leading edge at Y and Y ± 20 first, then the floor at center and both sides. Supply corrected center `FloorY` or `WallX` for the prospective move. Avoid integrating the stored descent velocity again during horizontal actions.
- `$03:D301..D33F` checks player overlap after motion before wall correction. Gate `PlayerOverlap` through `Player.CanBeCapturedBy`. Map `GrabStarted`, `HoldPlayer`, `HeldPlayerOrigin` and `ReleasePlayer` to `TryCapture`, `SetCapturedPose` and `ReleaseCapture`. Preserve player fractions on integer offsets from `$06:EC6F`.
- `$03:D695` counts nonzero `$00AC | $00AD` once per update and checks at least eight in 30. Verify held versus edge input against `Player.Keys` and `LastKeys`. `HurtHeldPlayer` calls for 1 damage at `$03:D394`. Audit `DamageCaptured` audio and energy effects and release on lethal owner damage.
- `$03:D4FF` uses the player's low Y byte. Commit a shared RNG draw only when `RandomUsed` is true. Preserve `PlayerAboveMidpointAtWindup` for the claw's direction.

## Child slots, audio and exit

- Spawn only on `ProjectileCreated`. The eight-slot allocator at `$02:D8DE` feeds projectile `$24` via `$80:F920 → $80:F9ED → $08:A7CA`. Link offset `$38` to the owner. Factories `$03:D5F4..D694` select roles 0, 2, 4 and 6. Role 4 has no confirmed body caller.
- Claw role 0 at `$08:A81E..A8DC` doubles a vector from `$06:E18E`, reverses both components on terrain and restores owner `$3C` bit 7 before its final move. Feed `ClawReturned` only on this event. Failed allocation still detaches the claw at `$03:D467`.
- Volley role 2 at `$08:A8F4..A9E0` starts at ±4 px/update, counts eight terrain contacts and aims through `$04:D308`. Overlap carries the player vertically to local Y `$A8`. Reverse-dash role 6 at `$08:A9E5..AA51` carries horizontally opposite facing until side contact.
- Route `EntryCommand`, `SoundCommand` and `MusicCommand` through `PlayNativeSound` and `PlayNativeMusic`. Check cues `$71/$70/$72` at `$03:D388/D46B/D4C3`. The controller now emits hurt cue `$21` at `$03:D230` and the four-update dash effect `$10` at `$03:D5C8`.
- Start the external defeat task once on `RequestDefeatEffect`. `$02:E0E6 → $3F:E1C9` waits on sound state and additional holds before `DefeatEffectComplete`. `$03:D5AB` writes `$1FC2 = $FF` and increments `$1F36` normally, or calls `$04:D8E1` and sets `$1FDA` bit 7 on rematch. `BaseEngine.OnRematchDefeated` clears locks but still needs the checkpoint transition.

See the [body](../review/crush-crawfish/Timing.md), [projectiles](../review/crush-crawfish/Projectile.md)
and [contact](../review/crush-crawfish/Contact.md) tests and the packaged
checkpoint-2 regression in `tests/XSharp.LevelSmoke/CrushCrawfishSmoke.cs`.
