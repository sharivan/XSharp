using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2WeatherHelperImporter
{
    void IX2WeatherHelperImporter.RestoreWeatherHelper(ushort address, ReadOnlySpan<byte> record,
        Vector retainedOrigin, Action<Entity> spawn)
    {
        if (!Engine.UseOriginalObjectSlots || address is < 0x1318 or >= 0x1518 ||
            (address - 0x1318) % 64 != 0 || record.Length != 64 || record[0] != 1 || record[10] != 0x19 ||
            Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        ushort owner = BinaryPrimitives.ReadUInt16LittleEndian(record[0x37..]);
        if (!X2WeatherSlots.HasOwner(Engine, owner)) return;

        PrepareEarlyPools();
        if (!projectileSlots.UsesNativeSlots || !projectileSlots.IsVacant((address - 0x1318) / 64))
            return;
        var helper = Engine.Entities.Create<X2WeatherHelper>().Target;
        if (!projectileSlots.TryRestoreOwner(helper.Index, address, record))
            throw new InvalidOperationException("Weather helper allocation changed during import.");
        helper.Origin = retainedOrigin;
        helper.Restore(owner, record[0x28]);
        helper.DeathEvent += ReleaseExternalProjectile;
        spawn(helper);
    }
}
