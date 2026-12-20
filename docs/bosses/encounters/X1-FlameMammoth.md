# X1 Flame Mammoth integration

See the [packaged implementation and regression scope](../review/flame-mammoth/README.md).
The following source notes record the requirements used for that integration.

## Room admission, events and camera

- The X1 USA directory at `$85:82C2` agrees with both sandbox packages. Type 3 ID `0C/00`, flags 4, appears in `04.xlevel` event 94 at (7935,672) (`$85:91A0`) and `11.xlevel` event 82 at (3839,672) (`$85:A535`). Set `refight` from the room. `PreviouslyCleared` removes the ordinary encounter before trunk allocation.
- Stage 04 checkpoint 2 uses camera (7424,512). Doors 87/93 stand at (7416,647) and (7672,647). Tile set 4 enters at X=7664. In 11, door 79 stands at (3576,647) and event 81 switches object tiles 9 forward, 8 backward.
- `BossDoor.LockDestination` yields horizontal bounds [7680,7936) and [3584,3840) for the second doors at `$85:9198/$85:A51E`. `FlameMammothControl.Enter` adds 64 to the event X. Keep the actor alive 63 pixels beyond the right edge until it enters.
- Register an adapter inside `XSharp.Bosses.X1` for the internal controllers. `BaseEngine.AddObjectEvent` consults module registrations before `AddFlameMammoth`, which otherwise replaces the global boss and subscribes to stage victory during map load.
- Both doors have `secondDoor=true`. Select the matching room before close. For a live actor use `Boss.TryBeginPlacedEncounter(refight)` and suppress the other delayed `StartBossBattle` spawn. Wire `LockPlayer`, `ReleasePlayer`, `StartDefeat` and `EndRefight` to the host. Notify defeat once.
- Stage 11 gate 83 at (3944,632), `$85:A53D`, starts its 60/10/10 countdown on the first empty check. Keep an enemy or regular slot occupied during admission. After clearance `ClearGate` extends `CameraRight` to 4352 and records checkpoint 5 at camera (4096,512). D-Rex has its own door at X=4344.
- In the packaged X1/11 test the arena floor is Y=704 and the corridor floor is Y=672. Holding right alone stops at the ledge. A short jump enters the 48-pixel opening. The smoke test now follows the player from the cleared arena through the last door, checks checkpoint 5, and verifies that the camera settles at (4352,512) with the previously suspended boss as the delayed spawn target. See [room handoff](../../levels/boss-room-entry.md) for reload and save coverage.

## Weapons, contact and immunity

- `$87:9215..9220` assigns 4 contact damage and `$86:C839`, centered (0,+3) with half-extents (19,29). Gate contact on `MammothResult.ContactCheck` and previous draw eligibility.
- `$87:9309..9316` acts before scanning weapons. `$84:9B43..9B79` checks the prior draw flag and eight slots from `$1228` at stride `$40`. First eligible overlap wins even for zero damage. A precomputed `MammothInput.WeaponColumn` risks using the previous box. Resolve it after movement, potentially through a callback.
- Own the pass with `Enemy.OwnsWeaponCollisionPass`. `CheckOriginalWeapons()` uses entity order and can continue after a blocked hit. For X1 native attacks require `UsesOriginalWeaponDamage` and `NativeWeaponIndex` in 0..29. Keep custom damage separate.
- `$86:F04F` gives Buster columns 0/6/1/3 damage 1/2/1/2. Hadouken column 4 deals 32. `X1BoomerangCutterWeapon` columns 13/22 deal 1/2 and three accepted nonfatal cuts detach the trunk. Column numbers here are decimal.
- Let the controller own HP and `HitClock`. `$87:9350..937E` sets 60, decrements to 59 immediately and blinks every fourth count. Body contact continues. `$86:EF9B` still permits column 27 for 127 damage. Generic `Boss.OnDamaged` invincibility would mask it.
- Fire `$86:C365` and burning oil `$86:C383` both deal 2, with (center Y, half-width, half-height) of (+2,6,5) and (+8,10,9). For rising fire use `$86:C38D + FlameContactOffset` per `$87:8828..8840`. Byte offsets 0/4/8/12 give Y 8/0/-8/-16, half-heights 9/17/24/32 and half-width 10.

## Children and sound

- `$87:91DA/$82:8321` allocates trunk `0E` in the 15-slot regular enemy pool. `TrunkSlotBusy` stalls admission. Honor `SpawnTrunk` once and include that update in the 60-tick timer. `$82:963D..967F` copies parent state, facing and integer position. On `DetachTrunk` start state `0A`, animation 18, horizontal 0, upward -256 and gravity 16.
- Reserve shot slots with `SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8)` and `TryReserveUntilDeath`. Only `MammothResult.Spawn` creates a `FlameMammothShotControl` for oil `21` or fire `20` (`$87:94A5/$87:954E`). Use `Engine.RNG.NextAccumulatorValue` on demand.
- Count every active oil slot for `ActiveOil` (`$87:96C8`). Only physical slot `$1428` supplies `FirstSlotOilX` for reversal (`$87:973C`). Check all eight slots for overlapping fire (`$87:8795..87CF`). Set `ParentDefeated` before shot contact (`$87:8637/$87:86E2`).
- Fire initialization, splash and ignition request `5B/56/5C` at `$87:86AA/$87:876B/$87:87B8`. Suppress launch audio on allocation failure. Landing, accepted damage and HP increments request `4D/13/0C` at `$87:9433/$87:935A/$87:92B1`, with lethal damage at `$87:934B`.
- Reverse step 2 to 4 requests `A1` at `$87:95EE`, 60 updates before the belt script changes. Audit `PlayNativeSound` through `NativeSoundRequested`. The API lacks horizontal panning from `$80:88A2`. Commands `0C/A1` use the centered path `$80:88CD`.
- The packaged tests cover gate occupancy, offscreen admission and reverse cue timing. Competing weapon order, full traversal and audio playback remain unverified.
