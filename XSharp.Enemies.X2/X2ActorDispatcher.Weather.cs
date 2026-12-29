using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2WeatherHelperImporter, IX2WeatherEffects
{
    void IX2WeatherEffects.StartWind(Entity owner, ushort address)
    {
        PrepareEarlyPools();
        if (!projectileSlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var helper = Engine.Entities.Create<X2WeatherHelper>().Target;
        if (!projectileSlots.TryAllocate(helper.Index, out var slot))
            throw new InvalidOperationException("Weather projectile allocation changed during initialization.");
        helper.Origin = slot.ApplyFractions(helper.Origin);
        helper.Bind(owner, address);
        helper.DeathEvent += ReleaseExternalProjectile;
        helper.Spawn();
    }

    Entity? IX2WeatherEffects.RequestStormTransfer()
    {
        PrepareEarlyPools();
        if (!enemySlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return null;
        var effect = Engine.Entities.Create<X2StormTransfer>().Target;
        if (!enemySlots.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Storm transfer allocation changed during initialization.");
        effect.Bind(slot);
        effect.DeathEvent += ReleaseCameraEnemy;
        effect.Spawn();
        return effect;
    }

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
