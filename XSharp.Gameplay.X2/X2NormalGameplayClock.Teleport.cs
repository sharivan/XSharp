using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Gameplay.X2;

public sealed partial class X2NormalGameplayClock
{
    // $98D6 dispatches the first player before the regular $CEA8 scan.
    // READY has already consumed the pad and paid the first handler.
    internal static X2NormalGameplayClock FromSpawn(X2ReadyAdmission ready, X2MainControllerWork input,
        X2SpawnDispatch spawn, X2TeleportPlayer teleport, ReadOnlySpan<byte> memory, ReadOnlySpan<byte> bindings,
        Func<ushort, ushort, byte> readTile)
    {
        if (memory.Length != X2SceneMemory.BytesPerFrame)
            throw new ArgumentException("Expected the first 8 KiB of X2 work RAM.", nameof(memory));
        if (!ready.PlayerDispatched || !ReferenceEquals(ready.Loader.Queue, spawn.Queue))
            throw new InvalidOperationException("Expected the player dispatched by this READY task.");
        ready.Loader.PostDisplaySignal();
        var pose = teleport.Pose(0) with { HelmetEquipped = (memory[0x1FD0] & 1) != 0 };
        var run = new X2NormalGameplayClock(ready.Clock, ready.Loader, new(), bindings, input.Held, input.Seed,
            unchecked((byte)(memory[0x9CC] + 1)), pose, Word(memory, 0x1E5D), Word(memory, 0x1E60),
            Word(memory, 0x1E9D), Word(memory, 0x1EA0), spawn)
        {
            Pressed = input.Pressed,
            pendingArmor = spawn.ArmorSlots,
            weaponStock = memory.Slice(0x1FB9, 21).ToArray(),
            selectedWeapon = spawn.Weapon,
            selectedEnergy = spawn.Weapon == 0 ? null : memory[0x1FB9 + spawn.Weapon],
            backgroundOffsetX = unchecked((short)Word(memory, 0x1EA2)),
            backgroundOffsetY = unchecked((short)Word(memory, 0x1EA4))
        };
        run.previousX = run.X;
        run.previousY = run.Y;
        var terrain = X2LatePlayerWorkPlanner.Measure(run.X, run.Y, run.X, run.Y, 0, pose.Flags11,
            8, teleport.Skip, pose.Descriptor20, readTile);
        if (terrain.X != run.X || terrain.Y != run.Y || terrain.Contacts2B.GetValueOrDefault() != 0)
            throw new NotSupportedException("Expected a free X2 entrance before the teleport descent.");
        run.FinishTeleport(terrain, 0);
        return run;

        static ushort Word(ReadOnlySpan<byte> ram, int offset) =>
            BinaryPrimitives.ReadUInt16LittleEndian(ram[offset..]);
    }

    [XSharp.Serialization.NamedSnapshotOnly] private byte[] weaponStock = [];
    [XSharp.Serialization.NamedSnapshotOnly] private byte? selectedEnergy;
    [XSharp.Serialization.NamedSnapshotOnly] private byte selectedWeapon;

    internal X2TeleportVisit DispatchTeleport(X2TeleportPlayer teleport, ReadOnlySpan<byte> bank06,
        Func<ushort, ushort, byte> readTile, X2ChargeParticleTask particle, byte health, byte equipment)
    {
        Start(X2NormalGameplayPhase.Player);
        if (Player.Mode != 0x22 || Player.Motion.YRaw != teleport.YRaw)
            throw new InvalidOperationException("Expected an active X2 teleport.");
        previousX = X;
        previousY = Y;
        Charge(X2MainActorWorkPlanner.NormalEntryMasterCycles);
        LogicCounter = unchecked((byte)(LogicCounter + 1));
        byte oldPhase = teleport.Charge.Phase;
        var visit = teleport.Visit(new(Held, Pressed, Seed, 0), bank06, readTile, Loader.Queue);
        Charge(visit.IntrinsicMasterCycles);
        byte trigger = Player.Arm.TriggerA5;
        if (oldPhase == 2 && teleport.Charge.Phase == 4)
            trigger = particle.Request(trigger);
        trigger = particle.Visit(trigger, teleport.Charge, health, (equipment & 2) != 0,
            X, (ushort)(visit.RequestedYRaw >> 8), Player.Flags11, CameraX, CameraY);
        Player = teleport.Pose(teleport.Contacts == 4 ? readTile(X, (ushort)((teleport.YRaw >> 8) + 17)) : (byte)0) with
        {
            Arm = new() { TriggerA5 = trigger },
            AirDashEquipped = (equipment & 8) != 0,
            HelmetEquipped = (equipment & 1) != 0
        };
        selectedWeapon = teleport.Weapon;
        selectedEnergy = teleport.Weapon == 0 ? null : weaponStock[teleport.Weapon];
        FinishTeleport(visit.Terrain, particle.HandlerMasterCycles);
        return visit;
    }

    private void FinishTeleport(X2LatePlayerWork terrain, int effect)
    {
        Charge(X2MainActorWorkPlanner.BetweenPlayerCalls(pool0B48: effect == 0 ? [] : [effect]));
        Charge(terrain.IntrinsicMasterCycles);
        Charge(X2MainActorWorkPlanner.AfterLatePlayerMasterCycles);
        Phase = X2NormalGameplayPhase.Camera;
    }
}
