# X3 Blast Hornet encounter integration

The [stage actor](../../../XSharp.Bosses.X3/BlastHornet.cs) and its
[controller](../../../XSharp.Bosses.X3/Controllers/BlastHornetControl.cs) handle
event `$53/00` in X3/01. The module uses the existing exported event and second
door. Regenerating the map requires no hand edits. The [body review](../review/X3-BlastHornet.md)
and [integration notes](../review/X3-BlastHornet-details.md) describe US
revision `B226F7EC59283B05C1E276E2F433893F45027CAC`.

## Packaged regression

Use `XSharp.LevelSmoke X3/01.xlevel 2 --blast-hornet` with the content root
and asset packages listed in `tools/Test-Regressions.ps1`. The test walks
through the second door, checks camera settlement, music, first wing pose,
32 health pulses, input release, a seeded dive and a buster hit. It compares
the body, X, camera, HUD and RNG across a mid-dive restore through terrain
contact. It requires five live volley slots and fires Gravity Well with the
player's shot input, checking four HP pulses and resumption of flight.

The low-health route uses God Mode and places normal X3 buster shots against
the live body to reach the tracker, bee dispatch and lethal fall. It checks
the player lock on the first defeat update, the 30-update floor countdown,
a single victory event and retirement of the body and HUD. These are
controlled integration checks. The player route and every other actor still
need independent frame-by-frame comparison with a recorded reference.

Stage 12 remains unregistered pending teleporter selection. Open questions
include child reaction `$08 → $82`, exact effect-slot competition, interruption
palettes, draw order and the atlas aliases. The host uses the common boss
explosion sequence. A failed tracker allocation has no inferred timeout.


## Map admission and camera

- In `XSharp.LevelSandbox/Assets/Levels/X3`, `01.xlevel` record 123 is type 3, `$53/00`, flags 4, at (8096,2208). Record 83 in `12.xlevel` repeats the same role at (3968,1152). Coordinates here come from `events/native.json`.
- `LevelEntityLoader` and `BaseEngine.AddObjectEvent` resolve variant zero through `X3BossesModule.Register`. The stage actor preserves the placement until its entry update.
- Stage 01 doors 114 and 122 stand at (7672,2199) and (7928,2199). Checkpoint 2 opens on camera (7680,2048). Event 120 changes the object tile set from 11 to 12. Wait for `BossDoor.LockDestination`, camera settlement and player handoff before taking over the room.
- In stage 12, records 80–82 at the body are palette events. The second door at (2552,1079) precedes another boss. Require the active teleport destination and its camera lock before admission. A camera-column match alone can select the wrong Y room.
- `$39:9C7F` checks stage `$0C` via `$04:D8CF`. Supply `Input.Level = engine.CurrentStage`. On stage 01 map the `$1FBE` bit 6 clear flag to campaign ownership. During the refight wait on `$09DA` and request setup 04 through `$00:B1DC`.
- `$39:9CC7` waits for loading. The door owns stage admission and schedules the actor once. `$39:9CF4` samples facing from placement before using `Engine.Camera.LeftTop` for the camera offset.
- Translate `StartEncounter` and `ReleasePlayer` to `$04:D1CA/D1EF`, checking release ownership (`$09DA == $1E`). Drive the HUD from controller HP and call `OnStartBattle` once, suppressing default X1 music. `$39:9CAB` and `$39:9DE9` request tracks `$27` and `$1A` when enabled.

## Weapons and body contact

- `$39:9CCC` saves receiver `$12` from `$06:E428` and starts with collision pointer `$06:EAC7`. At `$39:9DF6` update immunity, dispatch movement, run the weapon pass `$04:CB74`, then test player contact via `$04:CB31` only if the weapon result is zero and HP remains.
- Selector 4 at `$39:9E0F..9E36` tests `$06:EADB`, center (2,22) ± (10,14), then `$06:EAD1`, center (2,−6) ± (18,18). Other selectors use `$06:EAC7`, center (0,0) ± (14,24). Preserve the incoming weapon pointer before these changes. Mirror signed X offsets and include the edges as in `$04:CC5C`. A merged rectangle adds false positives.
- `$04:CEDE` maps row `$12` to `$06:E74B`. Normal, semi, charged and dash buster damage is 1/1/2/1. Saber melee, beam and pulse deal 16/8/4. Columns `$0E/$17/$1E` take the special `$04:CFEC` path without HP debit.
- `$39:9E39` changes surviving hits to row `$01` for 60 ticks. `$02:DF64` decrements before scanning and restores row `$12` at zero. Row `$06:E641` blocks damage but still invokes the special response for column `$04`.
- Use `Enemy.OwnsWeaponCollisionPass`, `INativeWeaponAttack.NativeWeaponIndex` and `Boss.GetWeaponDamage` to resolve one post-move loss for `Input.Damage`. Keep receiver and timer in serializable state and mirror controller HP to the HUD. Prevent a second debit or independent blink timer in the generic boss path.
- Gravity Well columns `$0C/$15` terminate the scan at `$04:CBA2`. The field binds through the dedicated `Enemy.TryBindGravityField` hook. `$39:9BBC..9C63` applies periodic HP loss or a downward fall and six-point floor impact, then recovery or defeat.

## Children and audio

- Use `SnesObjectPoolController.GetOrCreate` or equivalent slot accounting. Entry effect `$1D` uses 40 slots from `$1818` via `$02:D859`. Request `$21` uses eight projectile slots from `$1318` via `$02:D8DE`. Save the parent link from `$39:A26E` and restore callbacks before the next body update.
- `$08:A11F` maps `ShotBatch.Kind` to volley `$08:A1A4`, tracker `$08:A125` or bee `$08:A15C`. Allocate only `Count` successful requests. Preserve `FirstArgument` and increment it per success for a volley.
- `$08:A22F..A2EA` attaches a volley shot to terrain or X for 180 updates. The player offset mirrors on turns. The detonation marker doubles damage. Owner byte `$36` starts at zero and has no positive write on the reviewed path. Live shots do not block a second volley.
- `$08:A312..A376` retargets every ten updates with a 300-count timeout. Keep expiry `$40` and lock `$80` separate until combining them for `TrackerFinished`. Both release bees. Only lock advances their 20-count homing delay at `$08:A3EA..A4C7`.
- `$08:A55F..A5BD` orbits bees using two seven-bit indices and signed offsets at `$06:EE9D`. Forward each retirement at `$08:A50E` once via `ReturnedBees`. The fourth sets the completion bit.
- Route `FillPulse` to native cue `$15` at `$39:9DCC`, tracker contact to `$72` at `$08:A336`, and nonlethal damage to `$21` at `$39:9E3B`. Use `BaseEngine.PlayNativeSound` and verify the `NativeSoundRequested` stream.

## Terrain, flight and completion

### Failed tracker allocation

The owner can run out of bees before receiving the tracker expiry or
target signal. In the sweep recorded at `3710007c`, dispatch occurs on
66, 93, 120 and 147. Step eight resumes at 173 and holds on 174 through
199. A notification on visit 200 permits the next step. The managed test
also restores the controller during the wait.

```asm
39:A091  LDA $3F
39:A093  BIT #$C0      ; Tracker expiry or target lock
39:A095  BEQ $A09D     ; Without either signal test capacity
39:A097  LDA $3B
39:A099  CMP #$04      ; Initial count differs from a completed return ($84)
39:A09B  BNE $A0A9     ; Signal received after dispatch
39:A09D  LDA $3B
39:A09F  BEQ $A0A8     ; No capacity, preserve step eight
```

- Foreground scenes 287 (stage 01) and 79 (stage 12) begin floor collision `$3B` at world Y 2224 and 1216. The stage 01 left doorway also contains `$3D`. Probe `Engine.World.ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET`. Test the two floors separately.
- `Input.LogicCounter` comes from the gameplay clock. The controller draws RNG only at a decision. `PlaceWithoutCollision` projects the position without a second physics pass. Orbit and entry displacements differ from stored velocity.
- `$39:9EFF` accepts any terrain flag after `$04:C0F7`. Defeat at `$39:A110` requires floor bit `$04`. Supply phase-specific `Contact` and `CorrectedOrigin` after integration. A synchronous probe avoids predicting the new position from stale velocity.
- `$39:A120` bypasses the countdown in free fall. `AdvanceDefeat` keeps 30 until landing, decrements to 29 on contact and enters the explosion sequence on the update after zero. See `DefeatResetsVelocityBeforeFallingAndRequiresBothFloorAndCompletion`.
- After shared defeat effects finish, `DefeatComplete` advances to the exit. A cleared stage branches from `$39:9C8C` directly to `$39:A143`, the same exit that writes stage ownership and advances `$1F36`. Skip the fight effects but retain completion. The rematch path would instead call `$04:D8E1` and set `$1FDA` bit 0.
