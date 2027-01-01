using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine
{
    public abstract partial class BaseEngine
    {
        // Only runs for an explicit partial import. A machine snapshot cannot
        // be restored by the native XSharp binary deserializer.
        internal Vector ValidateBizHawkStart(BizHawkStart start)
        {
            if (CurrentGame != start.Game || CurrentLevel != start.Stage)
                throw new InvalidDataException($"Load {start.Game} stage {start.Stage} before importing this movie.");
            if (Player is not { Alive: true, Dying: false } player || player.State != PlayerState.STAND)
                throw new InvalidDataException("Wait until the player is standing before importing a movie.");
            // The interrupted load still has the previous scene's HP.
            // X1 $80:E68E, X2 $00:9828 and X3 $00:E5CC install the checkpoint before spawning X.
            if (start.LoadingCheckpoint)
            {
                if (CurrentCheckpoint?.Point != 0 || start.HealthCapacity is < 16 or > 32 ||
                    CurrentCheckpoint.CameraPos != new Vector(start.CameraX, start.CameraY))
                    throw new InvalidDataException("Load the initial checkpoint for this stage opening.");
                return CurrentCheckpoint.CharacterPos;
            }
            bool hold = start is { Game: OriginalGame.X1, PlayerInitialized: true, PlayerState: 0x1E } &&
                UseOriginalObjectSlots && Content.SupportsX1EncounterHold(start.LowRam.Span, preparedEntityAssets);
            // $2C only owns the player while a prepared vehicle can restore
            // its fixed slot. Never reinterpret a missing cockpit as idle.
            bool mounted = start is { Game: OriginalGame.X1, PlayerInitialized: true, PlayerState: 0x2C } &&
                UseOriginalObjectSlots && Content.SupportsX1MountedPlayer(this, start.LowRam.Span, preparedEntityAssets);
            if ((!start.PlayerInitialized && start.ReadyFrames == 0) ||
                (!hold && !mounted && start.PlayerState is not (0 or 4 or 42)) || start.HP == 0)
                throw new InvalidDataException("This starting pose requires a separate import adapter.");
            if (start.HealthCapacity is < 16 or > 32 || start.HP > start.HealthCapacity)
                throw new InvalidDataException("The recorded health is outside the supported gameplay range.");
            var position = new Vector(FixedSingle.FromSubpixels(start.PlayerX256), FixedSingle.FromSubpixels(start.PlayerY256));
            var bounds = World.ForegroundLayout.BoundingBox;
            if (position.X < bounds.Left || position.Y < bounds.Top || position.X >= bounds.Right || position.Y >= bounds.Bottom)
                throw new InvalidDataException("The recorded player lies outside the current level.");
            if (start.Game == OriginalGame.X3 && start.PlayerInitialized)
            {
                var flags = BinaryPrimitives.ReadUInt16LittleEndian(start.LowRam.Span[0x1FE0..]);
                if (Entities.OfType<Breakable>().Any(b => b.SpawnWithGroup && b.GroupBroken &&
                    b.DestructionMask != 0 && (flags & b.DestructionMask) == 0))
                    throw new InvalidDataException("Reload the stage before importing a movie with intact terrain.");
            }
            return position;
        }

        // $83:DDB3 saves the placement X at +37 before the first chase.
        // Only replace the bootstrap scan when every live body is identified.
        private bool RestoreX1Jammingers(SnesObjectPoolController slots, ReadOnlySpan<byte> ram)
        {
            var placements = Entities.OfType<Jamminger>().Where(e => e.UseX1CameraEventSlot).ToArray();
            if (placements.Length == 0 || placements.Any(e => e.Alive || e.Spawning || e.MarkedToRemove))
                return false;

            var bodies = new System.Collections.Generic.List<(Jamminger Actor, ushort Address, X1JammingerControl Control)>();
            for (ushort address = 0x0E68; address < 0x1228; address += 64)
            {
                var record = ram.Slice(address, 64);
                if (record[0] == 0 || record[10] != 0x36)
                    continue;
                if (record[1] == 0 || (record[0x27] & 127) == 0)
                    return false;
                int home = BinaryPrimitives.ReadUInt16LittleEndian(record[0x37..]);
                var matches = placements.Where(e => e.ProximitySpawnOrigin.X.Floor() == home).ToArray();
                if (matches.Length != 1 || bodies.Any(b => b.Actor == matches[0]))
                    return false;
                bodies.Add((matches[0], address, X1JammingerControl.FromActiveRecord(record)));
            }
            foreach (var (actor, address, control) in bodies)
            {
                var record = ram.Slice(address, 64);
                if (!slots.TryRestoreUntilDeath(actor, address, record))
                    throw new InvalidDataException("The imported enemy slot already has an owner.");
                actor.Origin = control.Origin;
                SpawnImportedActor(actor);
                actor.RestoreActiveBody(control, record);
            }
            return bodies.Count > 0;
        }

        // $80:E184 has already applied the pulse to the saved screen Y.
        // Do not reject the horizontal limits when the pulse exceeds $1E5C.
        internal int RestoreX1CameraState(ReadOnlySpan<byte> ram, int x, int y, int focusX)
        {
            ResetHeadImpactShake();
            bool follow = ram[0x1E49] == 2 && Camera.Width == 256;
            byte remaining = ram[0x1E7A];
            if (follow && (ram[0x1E78] & 2) != 0 && remaining is > 0 and <= 48 &&
                ram[0x1E7F] == 1 && ram[0x1E81] == 1 && ram[0x1E83] == 3)
            {
                // WRAM contains the remaining length, not the initiating actor.
                headImpactShake.Restore(new(remaining, (ram[0x1E85] & 128) != 0, 48));
                y -= headImpactShake.OffsetY;
            }

            int left = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E56..]);
            int right = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E58..]);
            int top = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5A..]);
            int bottom = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5C..]);
            int? opening = null;
            (int Top, int Bottom, int? FocusY)? vertical = null;
            // $88:95C6 starts closing the view after the camera update.
            // The next left edge can already be two pixels ahead of the view.
            bool closing = follow && x < left && left - x <= 2 && left <= right &&
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5E..]) == right &&
                BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E60..]) == right;
            if ((left <= x || closing) && x <= right && top <= y && y <= bottom)
            {
                // $80:E1B5 can be midway through widening a pinned view.
                // Keep the effective pair for the first update and publish
                // the requested limits for subsequent movement.
                int min = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5E..]);
                int max = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E60..]);
                if (follow && min <= left && max >= right && (min < left || max > right))
                {
                    opening = left;
                    left = min;
                }
                else
                    max = right;
                int targetTop = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E68..]);
                int targetBottom = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E6E..]);
                if (follow && targetTop <= top && targetBottom >= bottom)
                {
                    // Retain the effective pair used by this follow. The
                    // world box publishes the request, which can be much wider.
                    if (Camera.Height == 224)
                        vertical = (top, bottom, ram[0xBA9] == 2
                            ? BinaryPrimitives.ReadUInt16LittleEndian(ram[0xBB0..]) : null);
                    top = targetTop;
                    bottom = targetBottom;
                }
                CameraConstraintsBox = new(left, top, max - left + Camera.Width, bottom - top + Camera.Height);
            }
            // Rev 1 $80:DE42/DE46 save the pre-scroll position, including any
            // carried pulse. Camera.SetOrigin replaces only the current position.
            Vector? previousScroll = follow
                ? new Vector(BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E6A..]),
                    BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E6C..]))
                : null;
            Camera.RestoreX1Follow(opening, right, focusX, previousScroll, vertical);
            if (follow && ram[0xBA9] == 2)
            {
                // $80:DEF9 snapshots the live BG position before computing
                // the next step. The checkpoint coordinates may be pages away.
                var backgrounds = Entities.OfType<Entities.Logical.BackgroundFollow>()
                    .Where(e => e.Alive && !e.MarkedToRemove && e.Enabled && !IsInterfaceEntity(e))
                    .Take(2).ToArray();
                if (backgrounds.Length == 1)
                    backgrounds[0].RestoreX1Tracking(ram[0x1E89],
                        new Vector(BinaryPrimitives.ReadInt16LittleEndian(ram[0x1E8D..]),
                            BinaryPrimitives.ReadInt16LittleEndian(ram[0x1E90..])),
                        new Vector(BinaryPrimitives.ReadInt16LittleEndian(ram[0x1E92..]),
                            BinaryPrimitives.ReadInt16LittleEndian(ram[0x1E94..])));
            }
            return y;
        }

        private void SpawnImportedActor(Entity actor)
        {
            actor.Spawn();
            spawnedEntities.Remove(actor);
            CompleteEntitySpawn(actor);
        }

        // Reserve the original actor record before the camera scanner can
        // allocate a new one. A rising body needs a separate terrain import.
        internal ArmorCapsule RestoreX1StationaryCapsule(SnesObjectPoolController slots, ReadOnlySpan<byte> ram)
        {
            if (slots == null || !slots.Pool.UsesNativeSlots || slots.StartAddress != 0xE68 ||
                slots.SlotSize != 64 || slots.Capacity != 15 || ram.Length < 0x1228 ||
                CurrentGame != OriginalGame.X1 || CurrentLevel >= X1CapsuleWorldData.Stages.Length ||
                X1CapsuleWorldData.Stages[CurrentLevel] is not { Rises: false, X: > 0 } stage)
                return null;

            ushort address = 0;
            int entry = 0;
            bool released = false;
            for (int i = 0; i < slots.Capacity; i++)
            {
                ushort at = (ushort)(slots.StartAddress + slots.SlotSize * i);
                var record = ram.Slice(at, slots.SlotSize);
                if (record[0] == 0 || record[10] != 0x4D) continue;
                if (address != 0 || !slots.Pool.IsVacant(i) || !X1ArmorCapsuleWorldControl.TryReadStationary(record, out released, out entry) ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != stage.X ||
                    BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != stage.Y)
                    return null;
                address = at;
            }
            if (address == 0) return null;
            var home = new Vector(stage.X, stage.Y);
            var matches = Entities.OfType<ArmorCapsule>().Where(body =>
                body.Game == OriginalGame.X1 && body.Part == stage.Part && body.UseX1CameraEventSlot &&
                body.ProximitySpawnOrigin.RoundToFloor() == home).ToArray();
            if (matches.Length != 1) return null;
            var capsule = matches[0];
            if (capsule.Alive || capsule.Spawning || capsule.MarkedToRemove || capsule.CameraEventSlotAddress != 0 ||
                !capsule.CanRestoreX1Body(released))
                return null;
            bool owned = InspectArmorCapsule(OriginalGame.X1, stage.Part) == ArmorCapsuleAdmission.AlreadyAcquired;
            if (released ? !owned : owned && capsule.CheckOwnership && capsule.GrantUpgrade)
                return null;
            var actor = ram.Slice(address, slots.SlotSize);
            if (!slots.TryRestoreUntilDeath(capsule, address, actor))
                throw new InvalidDataException("The imported capsule slot already has an owner.");
            capsule.Origin = home + new Vector(FixedSingle.FromSubpixels(actor[4]), FixedSingle.FromSubpixels(actor[7]));
            capsule.RestoreX1Body(released, entry, actor[19], SpawnImportedActor);
            return capsule;
        }

        private void RestoreX1SmallEffects(ReadOnlySpan<byte> ram)
        {
            var slots = X1SmallEffects;
            slots.Pool.RestoreVacantRecords(ram);
            for (int i = 0; i < slots.Capacity; i++)
            {
                ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
                var record = ram.Slice(address, slots.SlotSize);
                if (record[0] == 0 || !slots.Pool.IsVacant(i) ||
                    Content.GetX1EffectImporter(record[10], preparedEntityAssets) is not { } import)
                    continue;
                var actor = import(this, i, record);
                if (actor == null)
                    continue;
                if (!slots.TryRestoreUntilDeath(actor, address, record))
                    throw new InvalidDataException("The imported small-effect slot already has an owner.");
                SpawnImportedActor(actor);
            }
        }

        // $04:AFF0 cycles even offsets in +33 over $1FBA, testing bit 6
        // of each high byte. $01:AF5D tests both the six whole bits and
        // the preceding fractional byte. Bit 7 is cleared on first selection.
        internal void RestoreX3WeaponInventory(ReadOnlySpan<byte> ram, bool loadingCheckpoint)
        {
            if (GameManager?.Context is { } session)
            {
                // $1FD7 combines vehicle ownership with the four enhancement chips.
                // Replace the low nibble even at a checkpoint or when importing an empty inventory.
                session.RideArmors = (Games.RideArmorModels)(ram[0x1FD7] & 15);
                RestoreMovieWeapons(ram, loadingCheckpoint, OriginalGame.X3, X3MenuWeaponIds, 0x1FB9);
            }
            // The standing host selected its foreground before the movie inventory
            // was known. Reconcile it before importing terrain or scanning the view.
            customLevel?.ApplyForegroundVariants(this, importedX3Weapons: true);
        }

        // X1 $81:E052 and X2 $01:D2D6 read the high energy byte of the selected word.
        private void RestoreMovieWeapons(ReadOnlySpan<byte> ram, bool loadingCheckpoint, OriginalGame game,
            string[] ids, int baseAddress)
        {
            if (GameManager?.Context is not { } session) return;
            TrySelectWeapon(null);
            foreach (string id in OwnedWeaponIds().ToArray())
                if (game != OriginalGame.X1 || ids.Contains(id) && specialWeapons[id].Definition.SourceGame == game)
                    session.WeaponEnergy.Remove(id);

            // $08:BECC (X2) and $04:AFF0 (X3) cycle past the eight Maverick
            // slots. EquipArmor grants the remaining actions before this pass.
            int selected = loadingCheckpoint ? 0 : ram[game == OriginalGame.X1 ? 0xBDB : 0xA0B];
            for (int slot = 1; slot <= ids.Length; slot++)
            {
                int offset = slot * 2;
                int record = BinaryPrimitives.ReadUInt16LittleEndian(ram[(baseAddress + offset)..]);
                string id = ids[slot - 1];
                if ((record & 0x4000) == 0 || !specialWeapons.TryGetValue(id, out var weapon) ||
                    weapon.Definition.SourceGame != game)
                    continue;
                if (slot <= 8)
                {
                    if (!TryUnlockWeapon(id)) continue;
                }
                else if (!MatchesMovieArmorAction(game, weapon.Definition) ||
                    !IsEquipmentActionAvailable(weapon.Definition) || !session.WeaponEnergy.ContainsKey(id))
                    continue;

                // Item Tracer is reusable. Giga Crush and Hyper Charge have
                // fractional meters at $1FCA and $1FCB respectively.
                if (id != ItemTracerWeaponId)
                {
                    int energy = (record & 0x3FFF) * weapon.Definition.EnergyUnitsPerPoint / 256;
                    TrySetWeaponEnergy(id, System.Math.Min(energy, weapon.Definition.EnergyCapacity));
                }
                if (selected == offset) TrySelectWeapon(id);
            }
        }

        // Shared by playdemo and the one-time diagnostic clip alignment.
        // Occupied records require a matching importer. A vacant slot must
        // retain its subpixels before the camera scan assigns a new owner.
        internal SnesObjectPoolController RestoreX1SceneSlots(ReadOnlySpan<byte> ram)
        {
            SnesObjectPoolController enemies = null;
            // Restore in one bind before admitting actors. Crossing a trigger
            // here would restart a transfer and overwrite its saved side.
            if (customLevel != null && BizHawkStart.X1Resources(CurrentLevelPackage, ram) is { } resources)
                SetPackageResources(resources);

            // X1 $00:DD61 replaces integer coordinates but retains bytes
            // +04/+07. Restore before any camera band can claim a slot.
            if (UseOriginalObjectSlots)
            {
                enemies = SnesObjectPoolController.GetOrCreate(this, 0x0E68, 64, 15);
                enemies.Pool.RestoreVacantRecords(ram);
                // $82:833E scans the eight player shot slots separately.
                // The muzzle at $81:A578 also writes pixel words only.
                SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8).Pool.RestoreVacantRecords(ram);
                // $81:F36E and $83:D80D leave +04/+07 of small effects intact.
                RestoreX1SmallEffects(ram);
                // $00:DD61 also writes integer words to the item/terrain bank.
                SnesObjectPoolController.GetOrCreate(this, 0x1628, 48, 16).Pool.RestoreVacantRecords(ram);
                // Enemy projectiles use a third pool ($82:8358).
                SnesObjectPoolController.GetOrCreate(this, 0x1428, 64, 8).Pool.RestoreVacantRecords(ram);
                // The $80:D39B event bank has its own X1 address space. Only
                // copy free records here. RestoreX1CameraLocks identifies live
                // owners before it copies their records and starts dispatch.
                RestoreVacantX1Events(ram);
            }
            return enemies;
        }

        private void RestoreVacantX1Events(ReadOnlySpan<byte> ram) =>
            SnesObjectPoolController.GetOrCreate(this, 0x1D08, 16, 16, OriginalGame.X1)
                .Pool.RestoreVacantRecords(ram);

        private byte x2OpeningLogicCounter;

        internal void AlignX2LogicClock(byte counter)
        {
            x2OpeningLogicCounter = counter;
            foreach (var receiver in Entities.OfType<IX2LogicClockReceiver>())
                receiver.AlignLogicClock(counter);
        }

        // READY holds $09CC. Both teleport dispatches increment it while
        // FrameCounter is stationary. Subsequent ticks use the normal clock.
        internal void AdvanceX2OpeningClock() =>
            AlignX2LogicClock(unchecked((byte)(x2OpeningLogicCounter + 1)));

        internal void ApplyBizHawkStart(BizHawkStart start, Vector position)
        {
            ResetX1Transfers();
            var player = Player;
            int cameraY = start.CameraY;
            SnesObjectPoolController enemies = null;
            var ram = start.LowRam.Span;
            if (start.Game == OriginalGame.X1)
            {
                enemies = RestoreX1SceneSlots(ram);
                if (start.Stage == 0)
                    foreach (var light in Entities.OfType<Entities.Logical.HighwayLight>().ToArray())
                        light.RestoreIntro(ram, start.ReadyFrames > 0 ? new X1StageOpening(start.ReadyFrames) : null);
                cameraY = RestoreX1CameraState(ram, start.CameraX, start.CameraY, position.X.Floor());
            }
            else if (!start.LoadingCheckpoint && start.Game is OriginalGame.X2 or OriginalGame.X3)
            {
                // Restore one prepared selection before actor admission.
                // Replaying a marker here would post a fresh loader task.
                if (customLevel != null && (start.Game == OriginalGame.X2
                    ? BizHawkStart.X2Resources(CurrentLevelPackage, ram)
                    : BizHawkStart.X3Resources(CurrentLevelPackage, ram)) is { } resources)
                    SetPackageResources(resources);

                // X2 $01:892B and X3 $01:8BA0 replace only the pixel words.
                // Seed +04/+07 before the first shot. The pools share addresses
                // but not owners. An interrupted load still has the old scene.
                var weapons = start.Game == OriginalGame.X2 ? X2WeaponPool() : X3WeaponPool();
                weapons?.Pool.RestoreVacantRecords(ram);
            }
            // Changing the arm part can reset charge, so restore charge last.
            EquipArmor(start.Armor);
            if (start.Game == OriginalGame.X3)
                RestoreX3WeaponInventory(ram, start.LoadingCheckpoint);
            if (start.Game == OriginalGame.X2)
                RestoreMovieWeapons(ram, start.LoadingCheckpoint, OriginalGame.X2, X2MenuWeaponIds, 0x1FB8);
            if (!TryRestoreMovieInventory(start))
                PlayerMaxHealthOverride = start.HealthCapacity;
            player.ApplyBizHawkPlayer(start, position);
            if (start.Game == OriginalGame.X3)
                player.RestoreX3Story(ram, start.PlayerInitialized && !start.LoadingCheckpoint);
            if (start.Game == OriginalGame.X2)
                player.RestoreX2ArmorFollowers(start.PlayerInitialized && !start.LoadingCheckpoint ? ram : default, PlayerArmorEquipment);
            if (start.Game == OriginalGame.X3)
            {
                player.RestoreX3ArmorFollowers(start.PlayerInitialized && !start.LoadingCheckpoint ? ram : default, PlayerArmorEquipment);
                player.AlignX3TaskClock(ram[0x9CB]);
                player.AlignX3LogicClock(ram[0x9CC]);
                SnesObjectPoolController.X3EnemyProjectiles(this)?.Pool.RestoreVacantRecords(ram);
                SnesObjectPoolController.X3StageObjects(this)?.Pool.RestoreVacantRecords(ram);
            }
            player.Health = start.LoadingCheckpoint ? start.HealthCapacity : start.HP;
            if (start.Game == OriginalGame.X2 && !start.LoadingCheckpoint && start.PlayerInitialized)
                player.RestoreX2ChargeParticle(ram, SpawnImportedActor);
            if (start.Game == OriginalGame.X3 && !start.LoadingCheckpoint && start.PlayerInitialized)
                player.RestoreX3ChargeParticle(ram, SpawnImportedActor);
            RNG.UpdateSeed(BinaryPrimitives.ReadUInt16LittleEndian(ram[(start.PlayerSlot - 2)..]));
            // The checkpoint has already set both camera origins even
            // while its scenery tasks are still inactive.
            if (start.LoadingCheckpoint && start.Game == OriginalGame.X2)
                RestoreX2ScrollHistory(ram, Vector.NULL_VECTOR);
            var shake = start.LoadingCheckpoint ? Vector.NULL_VECTOR : start.Game switch
            {
                OriginalGame.X2 => RestoreX2Scenery(ram),
                OriginalGame.X3 => RestoreX3CameraShake(ram),
                _ => Vector.NULL_VECTOR
            };
            Camera.SetOrigin(new Vector(start.CameraX, cameraY) - shake + new Vector(Camera.Width, Camera.Width) * FixedSingle.HALF, false);
            Camera.StopMoving();
            if (start.Game == OriginalGame.X3)
            {
                Entities.OfType<X3CameraBoundsController>().SingleOrDefault()?.RestoreMovie(ram);
                if (CurrentStage == 9 && GameManager != null && ram[0xE0] is 2 or 5 or 6)
                    GameManager.Context.VileOrigin = new(ram[0xE0], Levels.StageVariant.Automatic);
                foreach (var lift in Entities.OfType<VerticalLift>())
                    lift.ImportProgress(ram);
                foreach (var station in Entities.OfType<RideArmorStation>())
                    station.Disabled = (ram[0x1FE1] & 4) != 0;
            }
            var restored = new System.Collections.Generic.HashSet<Type>();
            if (enemies != null && start.PlayerInitialized)
            {
                if (RestoreX1StationaryCapsule(enemies, ram) != null)
                    restored.Add(typeof(ArmorCapsule));
                if (X1FlammingleImport.Restore(this, enemies, ram, SpawnImportedActor))
                    restored.Add(typeof(Flammingle));
                if (X1IglooImport.Restore(this, enemies, ram, SpawnImportedActor))
                    restored.Add(typeof(Igloo));
                if (X1MegaTortoiseImport.Restore(this, enemies, ram, SpawnImportedActor))
                    restored.Add(typeof(MegaTortoise));
                if (RestoreX1Jammingers(enemies, ram))
                    restored.Add(typeof(Jamminger));
                foreach (var (type, import) in Content.GetX1ActorImporters(preparedEntityAssets))
                    if (import(this, enemies, ram, SpawnImportedActor))
                        restored.Add(type);
                if (start.PlayerState == 0x2C && player.MountedVehicle == null)
                    throw new InvalidDataException("Could not restore the mounted player's vehicle.");
                if (start.PlayerState == 0x1E && !player.EncounterHeld)
                    throw new InvalidDataException("Could not restore the owner of the player's encounter hold.");

                // The stored foreground position already includes the current
                // shake. Keep camera logic in world space and add it once at draw.
                RefreshEntityCameraShake();
                if (entityCameraShakeOffset != Vector.NULL_VECTOR)
                    Camera.SetOrigin(Camera.Origin - entityCameraShakeOffset, false);
                BombBeenBomb.RestoreActiveChildren(this, ram, SpawnImportedActor);
                X1DropImport.Restore(this, ram, SpawnImportedActor);
            }
            if (start.Game == OriginalGame.X3 && start.PlayerInitialized)
            {
                RestoreX3Terrain(ram);
                RestoreX3CameraEnemies(ram);
                // The enemy records already include every lift admitted in this view.
                restored.Add(typeof(VerticalLift));
                if (UseOriginalObjectSlots) restored.Add(typeof(X3GravityWellPlatform));
            }
            if (start.Game == OriginalGame.X2 && (start.PlayerInitialized || start.ReadyFrames > 0))
            {
                byte counter = ram[0x9CC];
                AlignX2LogicClock(counter);
                if (!start.LoadingCheckpoint)
                {
                    RestoreX2EnemySlots(ram);
                    RestoreX2WeatherSlots(ram);
                    RestoreX2RightodControllers(ram);
                }
                foreach (var weather in Entities.OfType<IX2WeatherSource>())
                    weather.RestoreWeather(ram, counter);
                RestoreX2Palettes(ram, opening: start.ReadyFrames > 0);
                if (start.PlayerInitialized)
                {
                    NativeCameraBoundsController.FindX2(this)?.RestoreMovie(ram);
                    RestoreOpenX2Capsule(ram);
                    if (!start.LoadingCheckpoint)
                    {
                        if (start.ReadyFrames == 0)
                            RestoreX2WaterEffects(ram);
                        X2HealthImport.Restore(this, ram, SpawnImportedActor);
                        if (UseOriginalObjectSlots)
                        {
                            X2VerticalDoorImport.Restore(this, ram, SpawnImportedActor);
                            restored.Add(typeof(X2VerticalDoor));
                            // A vacant record means the marker must re-enter a
                            // new camera band, even when it is already in view.
                            X2SinkingPlatformImport.Restore(this, ram, SpawnImportedActor);
                            restored.Add(typeof(X2SinkingPlatform));
                        }
                    }
                }
            }
            if (start.Game == OriginalGame.X3 && !start.LoadingCheckpoint && (start.PlayerInitialized || start.ReadyFrames > 0))
                RestoreX3SmallEffects(ram);
            RestoreX1EnemyPlacements(start);
            bool x2Scene = start.Game == OriginalGame.X2 && (start.PlayerInitialized ||
                start.ReadyFrames > 0 && !start.LoadingCheckpoint);
            bool x3Scene = start.Game == OriginalGame.X3 && start.PlayerInitialized && !start.LoadingCheckpoint;
            RestartImportedCameraEvents(restored, x2Scene || x3Scene || start.PlayerInitialized && enemies != null ? ram : default);
            if (start.LoadingCheckpoint && start.Game == OriginalGame.X3)
                PrepareX3OpeningPalettes();
            if (enemies != null && start.PlayerInitialized)
                RestoreX1DynamicLines(ram);
            RefreshImportedHudOrigins();
        }

        // The restored camera replaces the checkpoint before the first
        // gameplay tick. Re-anchor meters without advancing HUD controllers.
        internal void RefreshImportedHudOrigins()
        {
            foreach (var hud in Entities.OfType<Entities.HUD.HUD>())
            {
                if (!hud.Alive || hud.MarkedToRemove || IsInterfaceEntity(hud)) continue;
                if (CurrentGame is OriginalGame.X1 or OriginalGame.X2 && hud is Entities.HUD.PlayerHealthHUD meter)
                    meter.RefreshPlayerHealth();
                else
                    hud.RefreshScreenOrigin();
            }
        }

        internal void RestoreX1DynamicLines(ReadOnlySpan<byte> ram)
        {
            // $1D08 holds 16 event records. A newly reserved line (+1 = 0)
            // waits for its first dispatch. An initialized one already knows
            // which side was last observed, even if X has since moved.
            var lines = Entities.OfType<ChangeDynamicPropertyTrigger>().Where(e =>
                e.SpawnOnNear && e.SpawnOnCameraColumn && (e.Alive || e.Spawning) && !e.MarkedToRemove).ToList();
            for (int address = 0x1D08; address < 0x1E08 && lines.Count > 0; address += 16)
            {
                var record = ram.Slice(address, 16);
                if (record[0] == 0 || record[1] != 2 || record[2] is not (0 or 2))
                    continue;
                var line = MatchX1DynamicLine(lines, record);
                if (line == null)
                    continue;
                lines.Remove(line);
                if (line.Spawning && spawnedEntities.Remove(line))
                    CompleteEntitySpawn(line);
                if (line.Alive)
                    line.RestoreObservedSide(Player, record[2] == 0
                        ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD);
            }
        }

        internal void RestoreX1EnemyPlacements(BizHawkStart start)
        {
            if (start is not { Game: OriginalGame.X1, PlayerInitialized: true } || start.X1EventTable.IsEmpty ||
                customLevel == null || start.Stage != customLevel.Stage || CurrentGame != OriginalGame.X1)
                return;
            var spent = customLevel.ConsumedX1Enemies(start);
            if (spent.Count == 0) return;

            // A skipped first scan alone would bring the actor back the next
            // time its row enters the view. Remove only this level's placement.
            foreach (var group in Entities.OfType<Enemy>().Where(actor => actor.SpawnOnNear && actor.SpawnOnCameraColumn &&
                !IsInterfaceEntity(actor) && spent.ContainsKey(actor.ProximitySpawnOrigin)).GroupBy(actor => actor.ProximitySpawnOrigin))
            {
                if (group.Count() != 1) continue;
                var actor = group.First();
                if (actor.Alive || actor.Spawning || actor.Respawnable) continue;
                var placement = spent[group.Key];
                if (placement.MapClass != null)
                {
                    // LevelEntityLoader creates the built-in Gun Volt directly.
                    // Optional content registrations do not describe that factory.
                    var expectedType = placement.MapClass == X1PlacementState.GunVoltClass
                        ? typeof(Entities.Enemies.GunVolt.GunVolt)
                        : Content.GetDefaultActorType(OriginalGame.X1, placement.EventId);
                    if (expectedType != actor.GetType() ||
                        placement.MapClass != (actor.MapClassName ?? IO.EntitySelector.ClassName(actor.GetType())))
                        continue;
                }
                actor.Unplace();
            }
        }

        private void RetireDistantImportedTriggers()
        {
            // The standing host may have already scanned another room. Its last
            // band can still be pending. Neither dispatch nor observe a crossing
            // while releasing these slots for the imported viewport.
            foreach (var trigger in Entities.OfType<BaseTrigger>().Where(t => t.SpawnOnNear && t.SpawnOnCameraColumn &&
                (t.Alive || t.Spawning) && !t.MarkedToRemove && !IsInterfaceEntity(t)).ToArray())
            {
                bool outside = trigger switch
                {
                    CameraLockTrigger { CameraEntryOffset: not null } region =>
                        region.OutsideCameraRegion(Camera.Left.Floor(), Camera.Top.Floor()),
                    ChangeDynamicPropertyTrigger or PlayerCrossingTrigger or
                        CheckpointTriggerOnce { Activation: not CheckpointActivation.Touch } =>
                        trigger.KillOnOffscreen && !trigger.IsInLiveArea(VectorKind.ORIGIN),
                    _ => false
                };
                if (!outside) continue;
                trigger.RetireForProximity();
                if (removedEntities.Remove(trigger)) RemoveEntity(trigger);
            }
        }

        internal void RestartImportedCameraEvents(System.Collections.Generic.HashSet<Type> restored,
            ReadOnlySpan<byte> scene = default)
        {
            // The restored viewport replaces the checkpoint before sample zero.
            // Retire the old lines without advancing any gameplay callbacks.
            if (CurrentGame == OriginalGame.X1)
            {
                RetireX1Splitters(CameraParticipants());
                // The first pass could not touch a checkpoint-owned slot.
                // Restore newly free storage and any proven saved owners
                // before scanning the imported camera's first column.
                if (UseOriginalObjectSlots && !scene.IsEmpty)
                {
                    RestoreVacantX1Events(scene);
                    RestoreX1CameraLocks(scene);
                }
            }
            else if (CurrentGame is OriginalGame.X2 or OriginalGame.X3)
            {
                RetireDistantImportedTriggers();
                RestoreX2CameraTriggers(scene, restored);
                RestoreX3CameraTriggers(scene, restored);
                RestoreX2PlacedLives(scene);
            }
            // Filter the initial population only. A later camera crossing
            // can still admit a retired enemy or a dormant palette program.
            bool emptyX1Enemies = RestoreEmptyX1EnemyBankAtCamera(scene);
            bool emptyEnemies = EmptyX2EnemyBankAtRestoredCamera(scene);
            bool emptyPalettes = EmptyX2ReadyPaletteBank(scene);
            foreach (var spawner in Entities.OfType<CameraEventSpawner>().ToArray())
                spawner.RestartScan(restored.Count == 0 && !emptyX1Enemies && !emptyEnemies && !emptyPalettes ? null : entity =>
                    !(emptyX1Enemies && IsX1CameraEnemy(entity)) &&
                    !(emptyEnemies && entity.UseX2CameraEventSlot) &&
                    !(emptyPalettes && IsX2SmallPalettePlacement(entity)) && !restored.Contains(entity.GetType()));
        }
    }
}

namespace XSharp.Engine.Entities
{
    public abstract partial class Entity
    {
        internal void RestoreImportedAge(int age) => FrameCounter = age;
    }

    public partial class Player
    {
        internal void AdvanceImportedTeleportClock() =>
            x1WallDustPhase = unchecked((byte)(x1WallDustPhase + 1));

        // The world frame is held until descent starts. $00:D970 first
        // counts gameplay on the two teleport setup dispatches.
        internal void AdvanceImportedX3Task(bool teleport)
        {
            x3TaskPhase = unchecked((byte)(x3TaskPhase + 1));
            if (teleport) x3LogicPhase = unchecked((byte)(x3LogicPhase + 1));
        }

        // $08:946D tests shoulder edges before dispatching the player.
        // $08:9602 first runs the charge controller in the next update.
        internal void AdvanceImportedX2SpawnInput(Keys keys, bool initializing)
        {
            PushKeys(keys);
            if (initializing)
            {
                SeedX2ArmorFollowers();
                ReadWeaponSwitchInput();
            }
            else UpdateWeaponInput();
            Engine.RefreshImportedX2WeaponMeter();
        }

        internal void BeginImportedTeleport()
        {
            SeedX3ArmorFollowers();
            Direction = Direction.RIGHT;
            spawning = true;
            spawnSoundPlayed = false;
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            spawnCollisionUpdatesRemaining = SpawnCollisionDelay;
            Velocity = Physics.TeleportSpeed * Vector.DOWN_VECTOR;
            SetState(PlayerState.SPAWN, 0);
        }

        internal void RestoreWalkingPresentation(ReadOnlySpan<byte> slot)
        {
            // $04/00 has only requested a walk. Its old image still belongs to the previous state.
            int phase = slot[0x0F] & 15;
            if (!WalkingOnly || slot[3] != 2 || phase >= X1WalkingDurations.Length || slot[0x13] is 0 or > 3)
                return;

            x1WalkGunFrame = (byte)phase;
            x1WalkGunRemaining = slot[0x13];
            Shooting = slot[0x6F] == 0 && slot[0x50] <= Consts.SHOT_DURATION;
            shotFrameCounter = Shooting ? Consts.SHOT_DURATION - slot[0x50] : 0;
            RefreshAnimation();
        }

        internal void ApplyBizHawkPlayer(BizHawkStart start, Vector position)
        {
            var ram = start.LowRam.Span;
            var slot = ram[start.PlayerSlot..];
            Direction = (slot[0x11] & 64) != 0 ? Direction.RIGHT : Direction.LEFT;
            ResetKeys();
            Origin = position;
            bool mounted = start is { Game: OriginalGame.X1, PlayerState: 0x2C };
            if (!mounted)
                SetStandState(Direction);
            if (start.PlayerState == 42)
                SetState(PlayerState.LADDER, Direction, -1);
            if (start.PlayerState == 4)
                SetState(PlayerState.WALK, Direction, 0);
            Origin = position;
            Velocity = (FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(slot[26..])),
                FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(slot[28..])));
            if (UsesOriginalWalkClock && (start.Game == OriginalGame.X2 && Physics is MegaManX2PhysicsProfile ||
                start.Game == OriginalGame.X3 && Physics is MegaManX3PhysicsProfile))
                RestoreWalkingPresentation(slot);
            if (start.Game == OriginalGame.X1)
            {
                // Preserve the X1/01 adjustment across ordinary visits. $1F2E
                // belongs to a transient camera pointer cleared at $80:D57F.
                WaterReference = start.Stage == 1 ? ram[0x1F2D] : 0;
                WalkingResumeUpdatesRemaining = ram[0xBF7];
                AlignX1LogicClock(ram[0xB9C]);
                fireWaveRepeat = slot[0x78];
                byte phase = slot[0x58];
                if (phase == 0)
                {
                    // Rev 1 $81:97FC clears +58/+5B/+5A only. The first
                    // hold writes +57, but +82 survives until $81:9885.
                    bool idle = start.PlayerInitialized && slot[0x57] <= 180 && slot[0x5A] == 0 &&
                        slot[0x5B] == 0 && slot[0x82] is 0 or 2 or 4 or 6;
                    RestoreX1BusterCharge(idle ? new(slot[0x57], 0, 0, 0, slot[0x82], false) : default);
                }
                x1DashShotArmed = slot[0x55] != 0;
                if (mounted)
                {
                    // $83:8002 copies held input from the player. The first
                    // new input must compare against this mask, including B
                    // and A, without replaying the preceding button edges.
                    PushKeys(X1MountedKeys(BinaryPrimitives.ReadUInt16LittleEndian(slot[0x38..])));
                    PushKeys(X1MountedKeys(BinaryPrimitives.ReadUInt16LittleEndian(slot[0x36..])));
                    return;
                }
                RestoreX1StandPresentation(slot);
                RestoreX1LadderPresentation(slot);
                if (Physics is StrictMegaManXPhysicsProfile && slot[2] == 0 && slot[3] == 0 && slot[0x17] is >= 3 and <= 0x16)
                {
                    x1RequestImage = slot[0x17];
                    x1MovementRequestTicks = slot[0x13];
                }
                if (WalkingOnly && Physics is StrictMegaManXPhysicsProfile && slot[3] == 2 &&
                    (slot[0x0F] & 15) < X1WalkingDurations.Length)
                {
                    x1WalkGunFrame = (byte)(slot[0x0F] & 15);
                    x1WalkGunRemaining = slot[0x13];
                }
                PushKeys((ram[0xBDF] & 64) != 0 ? Keys.SHOT : Keys.NONE);
                if (phase != 0)
                    RestoreX1BusterCharge(new(slot[0x57], phase, slot[0x5B], slot[0x5A], slot[0x82], phase == 4),
                        MovieChargePalette(start.Game, ram));
                if (X1BusterChargeState.PaletteLevel != 0)
                    UpdateX1ChargeEffects();
            }
            else
            {
                CancelBusterCharge();
                if (start.PlayerInitialized)
                {
                    // WaitForStand can stop at the teleport's pending idle.
                    // The imported slot supplies +$5C and the last terrain sweep.
                    // Leave the solid actors' separate contact byte out of +$2B.
                    if (start.Game == OriginalGame.X2 && Physics is MegaManX2PhysicsProfile)
                    {
                        baseHSpeed = FixedSingle.FromSubpixels(BinaryPrimitives.ReadUInt16LittleEndian(slot[0x5C..]));
                        originalWallContact = ((slot[0x2B] & 1) != 0 ? Direction.RIGHT : Direction.NONE) |
                            ((slot[0x2B] & 2) != 0 ? Direction.LEFT : Direction.NONE);
                    }
                    RestoreMovieCharge(start.Game, slot, MovieChargePalette(start.Game, ram));
                    if (MovieIdleFrame(start.Game, slot) is { } frame)
                    {
                        if (Shooting)
                        {
                            Shooting = false;
                            shotFrameCounter = 0;
                            RefreshAnimation();
                        }
                        if (CurrentAnimationName == "Stand")
                        {
                            // WaitForStand can stop on the teleport's $00/00
                            // request. The imported $00/02 already owns its idle
                            // cell and must not rebind it on the next input.
                            if (start.Game == OriginalGame.X2 && Physics is MegaManX2PhysicsProfile)
                                x1RequestImage = x2MovementRequestTicks = null;
                            else if (start.Game == OriginalGame.X3 && UsesX3GroundPresentation)
                            {
                                x1RequestImage = x2MovementRequestTicks = null;
                                x3WalkIdlePending = x3IdleInitializing = false;
                                x3StandingShotAge = null;
                                // $04:8376 -> $A617 advances the imported row
                                // unless +$50 underflows and rebinds it once.
                                x3NeutralRecoilExpiry = slot[0x50] == 0;
                            }
                            CurrentAnimation.Start(frame);
                        }
                    }
                }
            }
        }

        private static Keys X1MountedKeys(ushort mask)
        {
            ReadOnlySpan<Keys> buttons = [Keys.RWS, Keys.LWS, Keys.WEAPON, Keys.DASH,
                Keys.RIGHT, Keys.LEFT, Keys.DOWN, Keys.UP, Keys.START, Keys.SELECT, Keys.SHOT, Keys.JUMP];
            Keys result = Keys.NONE;
            for (int i = 0; i < buttons.Length; i++)
                if ((mask & (0x10 << i)) != 0)
                    result |= buttons[i];
            return result;
        }

        // The same image occurs at several different points in the blink.
        // Resolve the live script cursor and countdown, not just the image ID.
        internal static int? MovieIdleFrame(OriginalGame game, ReadOnlySpan<byte> slot)
        {
            if (slot[1] != 2 || slot[2] != 0 || slot[3] != 2)
                return null;

            int cursor = BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]);
            // Only the first five X2 idle cells and all twelve X3 cells
            // have matching cursor/image pairs in the paired captures.
            int offset = game switch
            {
                OriginalGame.X2 when cursor < 0xA4E0 => cursor - 0xA4D1,
                OriginalGame.X3 => cursor - 0xCEBD,
                _ => -1
            };
            var cells = StandCells(StandScript.Idle);
            if (offset < 0 || offset % 3 != 0 || offset / 3 >= cells.Length / 2)
                return null;

            int cell = offset / 3 * 2;
            int remaining = slot[0x13];
            if (remaining == 0 || remaining > cells[cell] || cells[cell + 1] != (slot[0x17] & 127))
                return null;
            int elapsed = cells[cell] - remaining;
            for (int i = 0; i < cell; i += 2)
                elapsed += cells[i];
            return elapsed;
        }

        // +$82 is the next request. Recover the current program from the
        // player's WRAM palette, including the frame of a weapon or tier change.
        // Unknown signatures fall back to the ordinary selector pair.
        internal static byte? MovieChargePalette(OriginalGame game, ReadOnlySpan<byte> ram)
        {
            if (ram.Length < 0x42C)
                return null;
            uint pair = BinaryPrimitives.ReadUInt32LittleEndian(ram[0x428..]);
            return pair switch
            {
                0x7B6A7BD4 => 0, // $0136
                0x7ED97F9C => game == OriginalGame.X3 ? (byte) 12 : (byte) 4, // $0138
                0x3E9E4F5F when game == OriginalGame.X3 => 4, // $0144
                0x53897BFA when game == OriginalGame.X3 => 8, // $013A
                0x7A8A7B6F when game == OriginalGame.X1 => SnesChargePalette.Normal,
                _ when game != OriginalGame.X1 && BinaryPrimitives.ReadUInt16LittleEndian(ram[0x420..]) == 0x35D0
                    => SnesChargePalette.Normal,
                _ => null
            };
        }

        internal void RestoreMovieCharge(OriginalGame game, ReadOnlySpan<byte> slot, byte? appliedPalette = null)
        {
            // $0A0E is the player's mapped held input. A held Y at the
            // boundary of the savestate must not become a second shot edge.
            PushKeys((slot[0x37] & 0x40) != 0 ? Keys.SHOT : Keys.NONE);
            if (!UsesNativeCharge)
            {
                // A custom X2 timing policy still uses the elapsed-time controller.
                if (game == OriginalGame.X2 && Engine.PlayerBuster is MegaManX2BusterProfile &&
                    Engine.SelectedSpecialWeapon == null && slot[0x58] is 2 or 4 or 6)
                {
                    charging = true;
                    chargingFrameCounter = chargingFrameCounter2 = slot[0x57];
                }
                return;
            }
            if (NativeChargeGame != game || Engine.NativeHyperChargeSelected)
                return;

            // Charge, palette and stock are independent. In particular a
            // second shot can still be stored when the charge phase is zero.
            // X2 $08:BF56 also preserves both markers on an idle special
            // when the first one is present. The saved bytes are post-switch.
            bool stock = HasNativeArmUpgrade && (Engine.SelectedSpecialWeapon == null ||
                game == OriginalGame.X2 && Engine.UsesSpecialChargeClock || slot[0x58] is 8 or 10);
            bool saber = game == OriginalGame.X3 && Engine.PlayerHasZSaber &&
                Engine.SaberPrepared && Engine.SelectedSpecialWeapon == null;
            if (slot[0x58] == 12 && !saber)
                return;
            try
            {
                RestoreNativeBusterCharge(new(slot[0x57], slot[0x58], slot[0x5B], slot[0x5A], slot[0x82],
                    stock ? slot[0x8E] : (byte)0, stock ? slot[0x8F] : (byte)0, saber ? slot[0xB7] : (byte)0),
                    appliedPalette);
            }
            catch (ArgumentException error)
            {
                throw new InvalidDataException("Invalid charge state in the movie's player slot.", error);
            }
            UpdateNativeChargeEffects();
        }
    }
}
