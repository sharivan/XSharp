using System;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void AdvanceX2OpeningEffects(int remaining)
    {
        if (remaining is -1 or -2 && CurrentGame == OriginalGame.X2 && UseOriginalObjectSlots)
            AdvanceX2OpeningHearts();
        AdvanceX2OpeningPalettes(remaining);
        // $00:98B9 runs the camera once per admitted READY visit. This
        // post-dispatch count includes the release and excludes allocation.
        if (CurrentGame == OriginalGame.X2 && remaining is >= 0 and < StageReadySequence.Allocated)
            foreach (var actor in Entities)
                if (actor is BackgroundFollow { X2CheckpointTracking: true, Alive: true, MarkedToRemove: false } follow &&
                    !IsInterfaceEntity(follow))
                    follow.AdvanceX2ReadyCamera();
        if (remaining >= StageReadySequence.Allocated || CurrentGame != OriginalGame.X2 || CurrentStage != 2)
            return;

        // $00:98B9 -> $00:D008 keeps the small pool active during READY.
        // The weather owner calls $07:FF03 even when the queue is steady.
        // Enemy, projectile and player updates still use their own admission.
        IX2WeatherSource owner = null;
        foreach (var actor in Entities)
        {
            if (actor is not IX2WeatherSource weather || !actor.Alive || actor.MarkedToRemove || IsInterfaceEntity(actor))
                continue;
            if (owner != null) return;
            owner = weather;
        }
        owner?.AdvanceOpeningWeather();
    }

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
