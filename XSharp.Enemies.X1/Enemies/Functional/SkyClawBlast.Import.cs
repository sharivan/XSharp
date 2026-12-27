using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;

namespace XSharp.Enemies.X1;

public sealed partial class SkyClawBlast : IMovieActorState
{
    [XSharp.Serialization.NotSerializable] private bool? importedVisibility;

    // Enemy $4A is also created by Mega Tortoise projectile $25. Its
    // lifetime is independent of the shooter and its old projectile slot.
    internal static bool TryImport(BaseEngine engine, SnesObjectPoolController slots,
        ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (slots.StartAddress != 0xE68 || slots.SlotSize != 64 || slots.Capacity != 15 ||
            !slots.Pool.UsesNativeSlots || ram.Length < 0x1228)
            return false;

        var pending = new List<(ushort Address, X1SkyClawBlastControl Control)>();
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            var row = ram.Slice(address, 64);
            if (row[0] == 0 || row[10] != 0x4A) continue;
            if (!slots.Pool.IsVacant(i) || !X1SkyClawBlastControl.TryReadActive(row, out var control))
                return false;
            pending.Add((address, control));
        }

        if (pending.Count == 0 || engine.Entities.Count > Consts.MAX_ENTITIES - pending.Count)
            return false;
        foreach (var (address, control) in pending)
        {
            var row = ram.Slice(address, 64);
            var blast = engine.Entities.Create<SkyClawBlast>().Target;
            if (!slots.TryRestoreUntilDeath(blast, address, row))
                throw new InvalidDataException("The imported X1 blast slot already has an owner.");
            blast.Origin = (FixedSingle.FromPixelsAndSubPixels(row[5] | row[6] << 8, row[4]),
                FixedSingle.FromPixelsAndSubPixels(row[8] | row[9] << 8, row[7]));
            blast.OriginalControl = control;
            blast.importedVisibility = (row[14] & 128) != 0;
            spawn(blast);
        }
        return true;
    }

    object IMovieActorState.DescribeMovieActor()
    {
        var clock = OriginalControl.Animation;
        return new
        {
            phase = OriginalControl.Alive ? 2 : 0,
            script = new { image = clock.Frame, clock.Remaining, cursor = clock.ScriptAddress, clock.Flags }
        };
    }
}
