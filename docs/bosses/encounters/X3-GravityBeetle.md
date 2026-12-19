# X3 Gravity Beetle encounter integration

Static review of local USA SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
Addresses and IDs prefixed with `$` are hexadecimal. Coordinates are world pixels.

The [integration report](../review/gravity-beetle/README.md) records the
packaged stage 03 test, art export receipt, source findings and remaining work.
The notes below describe the source requirements, including the separate
rematch route. The normal stage now uses the door and registered actor.

## Admission and camera

- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel` places type 3 event 128, ID `$59`, subtype 0, flags 4 at (6816,384). Checkpoint 2 spawns the player at (6528,256) and the camera at (6400,256).
- Door events 116 and 126 at (6392,391) and (6648,391) use parameters `$0B/$8B`. The tile selector changes 11 → 12 at X 6608. `BossDoor.LockDestination` targets X 6656 on the second door. With Y 256 preserved, `Tick` samples facing at the event origin and places the body at (6864,224).
- `12.xlevel` event 62 shares (2944,1152) with IDs `$56/$54/$57`. Portal event 20, type 0, ID `$0D`, subtype 6 at (808,1330) uses `$01:ECB7..ECCB` and `$06:D86A/D876` to set checkpoint `$1FB5 = 6`, selector `$1FE0 = 6` and transition `$1F36 = $80`. The package has checkpoints 0–2 and no entity at that portal. Supply the missing route and rematch camera separately.
- `$04:D8CF` tests stage `$0C`. Before constructing the room owner, `$13:F279..F296` checks ordinary clear bit `$1FC6 & $40`, or requires selector 6 and waits for `$09DA == 0` on rematch. `$13:F297..F2D4` locks the player, clears `$1F54..56` and requests rematch load 6 through `$00:B1DC`.
- `SandboxContent.CreateModules` loads `X3BossesModule`. Register `OriginalGame.X3, 0x59` for subtype 0 in `XSharp.Bosses.X3/Module.cs`. `LevelEntityLoader` sends untagged `original_object` entries through `AddObjectEvent`.
- `BaseEngine.CreateBoss<T>` immediately assigns the one current boss. Use the ordinary door’s delayed `StartBossBattle` or the placed path `Boss.TryBeginPlacedEncounter(rematch)` from the X2 Ostrich adapter. Scheduling both duplicates admission.
- `GravityBeetleControl.Tick` begins after those gates. Feed `EntryBlocked` from `$0040`, `PlayerGrounded` from `Engine.Player.Landed` and `Camera` from `Engine.Camera.LeftTop`. Drive HUD updates from `HealthPulse` and call `EndPlacedIntroduction()` on `ReleasePlayer` for the placed path. Generic health filling releases one pulse early.

## Contact and receiver

- `$06:ED06` gives centered 44×48 combat and terrain boxes. At `$06:ED10` the dash uses 44×40, with only the combat box shifted down four. Override `GetHitbox()` and `GetCollisionBox()` separately. `$13:F639` briefly uses `$06:ED1A`, a 28×28 player probe centered at (−32,+10) before facing mirroring. Give wall contact priority.
- `$04:CEDE` indexes `$06:E4A5` by receiver, then native weapon column. Row `$14` at `$06:E797` yields damage 1/1/16/2/8/4 for `$00..05`. Weakness columns `$0B/$14/$1C` yield 2/5/3.
- Recovery row `$01` at `$06:E641` is zero except `$04 = $80`. Dash row `$0D` at `$06:E667` dispatches `$80` except zero columns `$08/$0C/$15/$1E`. Normal `$0E/$17/$1E` also dispatch. `$04:CFEC` changes the shot state. Supply `ResolvedHit(weapon, 0, true)` for this response so weakness can interrupt a dash.
- `$13:F3EA` orders recovery, action, then weapon scan. `$02:DF64` restores the saved row on expiry. Add a post-action resolution hook or compute the effective row for transition updates. A blanket `Invincible` flag loses interruptions. Reconcile `Boss.OnTakeDamage`, `OnDamaged` and `GetWeaponDamage` to debit HP once.

## Terrain, field and player

- The stage 03 foreground interior spans [6672,6896) × [288,448). Collision `$3B` surrounds it and `$3D` marks the left door at Y 368–415. Stage 12 has a different floor at Y 1216. Sample live maps with `Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData`.
- `$02:D6F8` integrates before `$04:C0F7`. A post-motion terrain callback can supply `ResolvedOrigin`, `Grounded` and `Wall` without duplicating the private acceleration state. Suppress extra `DoPhysics()` motion. Verify native probe offsets and palette completion before setting `PaletteRestored`.
- Keep `RandomSeed` synchronized with the shared `$09D6` before and after each update. `$13:F56E` consumes a draw even with the field active. Provide the global `FrameCounter` for the four-update effect draws.
- The field at `$08:A64A/A730` rises until terrain contact, stores its center in `$7F:CD92/94` and requests effect `$23/0`. `$04:DBC6` pulls eligible airborne X upward by ⅛ pixel. The body switches to stronger jumps and dashes. Failed field allocation still latches `FieldActive`. Verify the source of `FieldCleared` before adding any expiry.

## Child slots, audio and exit

- The eight-slot pool at `$02:D8DE` begins at `$1318` with stride `$40`. Feed `ProjectilePoolFull` and spawn only when `Output.Shot.Allocated` is true. Projectile `$22` dispatches through `$80:F91C → $80:F9E3 → $08:A5BE`. Roles 0, 2 and 4 are dash capture, orb and field.
- `$08:A607/A66A` carries X upward at 6 px/update with 16 subpixels of gravity. Ceiling contact releases X and calls `$04:CD6A`. `$08:A62C/A69D/A762` grows orb damage 2 → 4 → 8, skips terrain checks for four updates after a bounce and disables them after bounce five. Bounce cue is `$70`.
- Use `PrecacheNativeSoundContext` and `PlayNativeSound`. Entry `$5A`, optional music `$27`, fill `$15`, hurt `$21`, landing `$48` and dash `$73` occur at `$13:F297..F2D4`, `$13:F3CD/F445/F552/F61B`. Dash sound uses every eighth global frame. Field defeat emits `$72` at `$08:A71A`.
- `$13:F53C/F83A` requests 20 updates of shake and mirrored dust. `$13:F7DA/F800` rotates and restores the dash palette. `$13:F979/F9A0` chooses effect `$2B` variants 4/5/6/5 or active-field `$23/2`. Avoid duplicating the controller’s RNG draw.
- On `Output.Defeated`, own the effect sequence before `NotifyDefeated()`. `$13:F7B4..F7D5` clears the field-related display flag, writes `$1FC6 = $FF` and increments `$1F36` normally. Rematch calls `$04:D8E1` for checkpoint 1 and transition `$80`, then sets `$1FDA` bit 5. `OnRematchDefeated` still needs this return transition.

`X3GravityBeetleControlTests` and `X3BossSnapshotTests` cover isolated state and continuation. Add actual door entry, portal selection, dash interruption, orb bounces and field cleanup tests. Art binding and live encounter timing remain unverified.
