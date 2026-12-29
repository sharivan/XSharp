using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Fortress parts share type 3 and projectile capacity with ordinary
/// enemies, including a still-pending dispatcher. Without that optional module,
/// the room can run against the engine's object pools.</summary>
public static class X2FortressSlots
{
    private static T? Provider<T>(BaseEngine engine) where T : class
    {
        foreach (var entity in engine.Entities)
            if ((entity.Alive || entity.Spawning) && !entity.MarkedToRemove && entity is T provider)
                return provider;
        return null;
    }

    public static bool ReserveActor(BaseEngine engine, Sprite actor, out SnesObjectSlot slot) =>
        Provider<IX2CameraActorSlotSource>(engine) is { } source
            ? source.TryReserveCameraActorUntilDeath(actor, out slot)
            : SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).TryReserveUntilDeath(actor, out slot);

    public static bool ActorOccupied(BaseEngine engine, ushort address, bool childAlive)
    {
        // $04:BC19 polls the low byte of the saved address. A new
        // occupant keeps the parent waiting even after the child died.
        if (!engine.UseOriginalObjectSlots || address == 0) return childAlive;
        int offset = address - 0x0D18;
        if ((uint)offset >= 15 * 64 || (offset & 63) != 0) return false;
        int index = offset / 64;
        return Provider<IX2CameraActorSlotSource>(engine) is { } source
            ? source.IsCameraActorSlotActive(index) ?? childAlive
            : SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).Pool.IsActive(index);
    }

    public static bool HasProjectileSlot(BaseEngine engine) =>
        Provider<IX2ProjectileSlotSource>(engine)?.HasFreeProjectileSlot ??
        SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool.HasFree;

    public static bool ReserveProjectile(BaseEngine engine, Sprite actor, out SnesObjectSlot slot) =>
        Provider<IX2ProjectileSlotSource>(engine) is { } source
            ? source.ReserveProjectile(actor, out slot)
            : SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).TryReserveUntilDeath(actor, out slot);

    // $01:F068 consumes exactly two draws per admitted fragment.
    public static Vector FragmentKick(ushort first, ushort second)
    {
        ReadOnlySpan<int> x = [-512, -256, 128, 384, -640, -384, 256, 512];
        ReadOnlySpan<int> y = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        return new(FixedSingle.FromSubpixels(x[(first & 14) >> 1]), FixedSingle.FromSubpixels(-y[(second & 14) >> 1]));
    }

    // $01:F0DF..F138 tests the wide $00:D813 removal rectangle before
    // motion, then alternates $00:D859 submissions in the tighter window.
    public static (bool Alive, Vector Origin, Vector Velocity, bool Visible) AdvanceFragment(
        Vector origin, Vector velocity, Vector camera, int age, ushort slot)
    {
        camera = camera.RoundToFloor();
        var offset = origin.RoundToFloor() - camera;
        if (offset.X < -64 || offset.X >= 320 || offset.Y < -64 || offset.Y >= 288)
            return (false, origin, velocity, false);

        velocity += (0, FixedSingle.FromSubpixels(48));
        origin += velocity;
        offset = origin.RoundToFloor() - camera;
        bool visible = (age & 1) != ((slot >> 5) & 1) &&
            offset.X >= -32 && offset.X < 288 && offset.Y >= -16 && offset.Y < 240;
        return (true, origin, velocity, visible);
    }
}
