using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void RestoreX2WeatherSlots(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 || CurrentStage != 2 ||
            ram.Length != 8192 || ram[0x1FAD] != 2)
            return;
        ushort owner = X2WeatherSlots.FindOwner(ram);
        if (owner == 0) return;

        Entity weather = null;
        IX2WeatherHelperImporter projectiles = null;
        bool multipleDispatchers = false;
        foreach (var actor in Entities)
        {
            if (!actor.Alive || actor.MarkedToRemove || IsInterfaceEntity(actor)) continue;
            if (actor is IX2WeatherSource)
            {
                if (weather != null) return;
                weather = actor;
            }
            if (actor is IX2WeatherHelperImporter source)
            {
                multipleDispatchers |= projectiles != null;
                projectiles = source;
            }
        }
        if (weather == null || weather.CameraEventSlotAddress != 0) return;
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40);
        var record = ram.Slice(owner, 32);
        if (!slots.Pool.UsesNativeSlots || !slots.TryRestoreUntilDeath(weather, owner, record))
            return;

        // Preserve +04..09 for slot recycling. These two logical actors
        // never use those bytes for position or movement comparisons.
        weather.Origin = (Coordinate(record[4..]), Coordinate(record[7..]));
        if (projectiles == null || multipleDispatchers) return;
        ushort helper = X2WeatherSlots.FindHelper(ram, owner);
        if (helper == 0) return;
        var child = ram.Slice(helper, 64);
        projectiles.RestoreWeatherHelper(helper, child, (Coordinate(child[4..]), Coordinate(child[7..])), SpawnImportedActor);
    }
}
