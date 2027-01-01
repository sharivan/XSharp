using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities;

public static class X1ObjectSlotResources
{
    // docs/parity/native-object-programs/x1.json, stages $00..$0C.
    // Project only the destination word and adjustment for the keys
    // read here. An absent request does not imply a cleared resource cache.
    internal static bool TryResolve(int stage, int group, int key, out byte tile, out byte flags)
    {
        (int word, int adjustment) = (stage, group, key) switch
        {
            (0x01, 7, 0x36) => (0x1000, 0x40),
            (0x02, 2 or 10, 0x36) => (0x1400, 0x40),
            (0x03, 5, 0x36) => (0x1360, 0x60),
            (0x04, 5, 0x36) => (0x1B00, 0x40),
            (0x05, 0, 0x36) => (0x1D00, 0x70),
            (0x06, 5, 0x36) => (0x1700, 0x60),
            (0x07, 7 or 8, 0x36) => (0x1300, 0x70),
            (0x08, 4, 0x36) => (0x0600, 0x70),
            (0x00, 8, 0x49) => (0x1000, 0x40),
            (0x02, 5 or 6 or 7, 0x49) => (0x13A0, 0x50),
            (0x08, 4, 0x49) => (0x1400, 0x50),
            (0x09, 4, 0x49) => (0x1000, 0x40),
            (0x0A, 3 or 4, 0x49) => (0x1400, 0x70),
            (0x03, >= 0 and <= 6, 0x4A) => (0x0400, 0x50),
            (0x08, >= 0 and <= 3, 0x4A) => (0x1000, 0x50),
            (0x0A, 0 or 1 or 6, 0x4A) => (0x1000, 0x40),
            (0x0B, 2, 0x4A) => (0x1400, 0x50),
            (0x00, 6, 0x58) => (0x1D00, 0x50),
            (0x02, 6, 0x58) => (0x0400, 0x70),
            (0x06, 6, 0x58) => (0x1700, 0x60),
            (0x07, 3 or 4 or 5, 0x58) => (0x0400, 0x70),
            (0x08, 3, 0x58) => (0x1300, 0x40),
            (0x09, 1 or 2, 0x58) => (0x0500, 0x70),
            (0x09, 8, 0x58) => (0x1300, 0x60),
            (0x08, 6, 0x61) or (0x0A, 2, 0x61) => (0x1000, 0x40),
            (0x08, 6, 0x62) or (0x0A, 2, 0x62) => (0x0400, 0x50),
            (0x08, 5, 0x85) => (0x1300, 0x50),
            (0x05, 1 or 2, 0x87) => (0x1700, 0x70),
            (0x06, 4, 0x87) => (0x1D00, 0x70),
            (0x07, 7 or 8 or 9, 0x87) => (0x1E00, 0x50),
            (0x09, 1 or 2, 0x87) => (0x1E00, 0x50),
            (0x0A, 4, 0x87) => (0x1100, 0x60),
            (0x0B, 0, 0x87) => (0x1C00, 0x60),
            (0x0B, 8, 0x87) => (0x1000, 0x50),
            (0x02, 1 or 9, 0x25 or 0x7A or 0x92) => (0x0000, 0x40),
            (0x04, 1, 0x25 or 0x7B or 0x92) => (0x0000, 0x40),
            (0x05, 8, 0x1C or 0x25 or 0x92) => (0x0000, 0x40),
            (0x08, 2, 0x25 or 0x3C or 0x92) => (0x0000, 0x40),
            (0x07, 7 or 8 or 9, 0x93) => (0x1D00, 0x50),
            (0x09, 1 or 2, 0x93) => (0x0400, 0x50),
            (0x0A, 4, 0x93) => (0x1000, 0x60),
            (0x03, 7, 0x25 or 0x7B or 0x9E) => (0x0000, 0x60),
            _ => (-1, 0)
        };
        tile = flags = 0;
        if (word < 0) return false;
        // $80:B0A7 publishes the tile and attribute caches at $7F:8200/8300.
        tile = (byte)((word >> 4) & 0xFF);
        flags = (byte)(0x20 | (word >> 12) | (adjustment >> 3));
        return true;
    }

    private static bool Enabled(BaseEngine engine) =>
        engine.UseOriginalObjectSlots && engine.CurrentGame == OriginalGame.X1 &&
        engine.CurrentLevelPackage is { Game: OriginalGame.X1, NativeControllersEnabled: true } package &&
        package.Stage == engine.CurrentStage;

    /// <summary>Current X1 vehicle effect cache for the optional objects module.
    /// An absent $49 request leaves any existing fields unchanged.</summary>
    public static bool TryGetVehicleEffect(BaseEngine engine, out byte tile, out byte flags)
    {
        tile = flags = 0;
        return Enabled(engine) &&
            TryResolve(engine.CurrentStage, engine.CurrentResourceState.ObjectTile, 0x49, out tile, out flags);
    }

    private static ContentObjectSlotPool Slot(Entity actor, int start = 0x0E68, int size = 64, int count = 15)
    {
        if (actor.CameraEventSlotAddress == 0) return null;
        var pool = actor.OwnedX1ObjectPool(start, size, count);
        return pool != null && pool.TryGetOwnedSlot(actor.Index, out var slot) &&
            slot.Address == actor.CameraEventSlotAddress ? pool : null;
    }

    // $82:827D reads the actor header and resource cache once, at setup.
    // Never replace the fields of an already-dispatched imported record.
    internal static void Initialize(Entity actor)
    {
        var engine = Entity.Engine;
        if (!Enabled(engine)) return;
        var (key, sheet) = actor switch
        {
            Jamminger => (0x58, 0x59),
            HoverPlatform => (0x93, 0x9C),
            TurnCannon => (0x87, 0x8D),
            HeartTank { NativeTiming: true } => (0x36, 0x38),
            X1ArmorCapsuleHologramEffect { Stage: 3 } or X1CapsulePortraitHUD { Stage: 3 } => (0x9E, 0xAC),
            X1ArmorCapsuleHologramEffect or X1CapsulePortraitHUD => (0x92, 0x9A),
            _ => (0, 0)
        };
        if (key == 0 || !TryResolve(engine.CurrentStage, engine.CurrentResourceState.ObjectTile, key, out var tile, out var flags))
            return;
        var pool = actor is HeartTank ? Slot(actor, 0x1628, 48, 16) : Slot(actor);
        int owner = actor.Index;
        if (pool == null || pool.ReadRetainedByte(owner, 1) != 0) return;
        switch (actor)
        {
            case X1ArmorCapsuleHologramEffect:
            case X1CapsulePortraitHUD:
                // $88:A79E replaces the tile. Only the world form reaches
                // the stage-four facing toggle at $88:A7D9.
                tile = 0x20;
                if (actor is X1ArmorCapsuleHologramEffect { Stage: 4, IsPortrait: false })
                    flags ^= 0x40;
                pool.WriteRetainedByte(owner, 0x10, (byte)key);
                pool.WriteRetainedByte(owner, 0x12, 4);
                break;
            case Jamminger:
                pool.WriteRetainedByte(owner, 0x33, (byte)(flags & 0x0E)); // $83:DDBB
                break;
            case HeartTank:
                // $81:E9AE combines the cache with player bits $30. Bit 5
                // already comes from the cache. Preserve the unknown bit 4.
                flags |= (byte)(pool.ReadRetainedByte(owner, 0x11) & 0x10);
                break;
            case TurnCannon cannon:
                if (cannon.Parent is HoverPlatform platform)
                {
                    // $87:98FF gets the tile from $87, but $87:990B
                    // copies the attribute byte from the live platform.
                    var parent = Slot(platform);
                    if (parent == null || parent.ReadRetainedByte(platform.Index, 0x16) != 0x9C)
                        return;
                    flags = parent.ReadRetainedByte(platform.Index, 0x11);
                }
                pool.WriteRetainedByte(owner, 0x36, (byte)(flags & 0x0E));
                pool.WriteRetainedWord(owner, 0x20, 0xCA4D);
                break;
        }
        pool.WriteRetainedByte(owner, 0x11, flags);
        pool.WriteRetainedByte(owner, 0x16, (byte)sheet);
        pool.WriteRetainedByte(owner, 0x18, tile);
    }

    // $82:ED9E reads row $86:DD51. Only the low nibble of the
    // resource attributes replaces the previous slot's draw flags.
    public static byte InitializeBattonTrail(Sprite trail)
    {
        var engine = Entity.Engine;
        if (!TryResolve(engine.CurrentStage, engine.CurrentResourceState.ObjectTile, 0x4A, out var tile, out var flags))
            return 0x2B;
        if (!Enabled(engine) || trail is not IX1SmallPoolEffect effect) return flags;
        var pool = trail.OwnedX1ObjectPool(0x1928, 32, 31);
        if (pool == null || !pool.TryGetOwnedSlot(trail.Index, out var slot) ||
            slot.Address != 0x1928 + effect.NativeSlot * 32)
            return flags;
        int owner = trail.Index;
        byte attributes = (byte)((pool.ReadRetainedByte(owner, 0x11) & 0x70) | (flags & 15));
        pool.WriteRetainedByte(owner, 10, 0x10);
        pool.WriteRetainedByte(owner, 11, 0x0C);
        pool.WriteRetainedByte(owner, 0x11, attributes);
        pool.WriteRetainedByte(owner, 0x12, 6);
        pool.WriteRetainedByte(owner, 0x16, 0x4B);
        pool.WriteRetainedByte(owner, 0x18, tile);
        return attributes;
    }

    // $81:BE28 always reads the $62 attributes. Only the shards
    // substitute $61's tile and select the upper page with bit zero.
    internal static void InitializePenguinIce<T>(T effect, bool shard) where T : Sprite, IX1SmallPoolEffect
    {
        var engine = Entity.Engine;
        if (effect.NativeSlot < 0 || !Enabled(engine)) return;
        var pool = effect.OwnedX1ObjectPool(0x1928, 32, 31);
        if (pool == null || !pool.TryGetOwnedSlot(effect.Index, out var slot) ||
            slot.Address != 0x1928 + effect.NativeSlot * 32 || pool.ReadRetainedByte(effect.Index, 1) != 0)
            return;
        int group = engine.CurrentResourceState.ObjectTile;
        if (!TryResolve(engine.CurrentStage, group, 0x62, out var tile, out var flags)) return;
        if (shard && !TryResolve(engine.CurrentStage, group, 0x61, out tile, out _)) return;
        int owner = effect.Index;
        pool.WriteRetainedByte(owner, 0x11, (byte)(flags | (shard ? 1 : 0)));
        pool.WriteRetainedByte(owner, 0x12, (byte)(shard ? 0 : 2));
        // Neither $81:BE93 nor $81:BEFB advances the script after setup.
        pool.WriteRetainedByte(owner, 0x13, (byte)(shard ? 4 : 16));
        pool.WriteRetainedWord(owner, 0x14, (ushort)(shard ? 0xD09C : 0xD10E));
        pool.WriteRetainedWord(owner, 0x16, (ushort)(shard ? 0x9667 : 0x8468));
        pool.WriteRetainedByte(owner, 0x18, tile);
    }

    internal static void InitializeSnowballEffect<T>(T effect) where T : Sprite, IX1SmallPoolEffect
    {
        // Dust and $2B fragments use the same $85 snow resource.
        // Resolve it once, before the first draw.
        var engine = Entity.Engine;
        if (!Enabled(engine) ||
            !TryResolve(engine.CurrentStage, engine.CurrentResourceState.ObjectTile, 0x85, out var tile, out var flags))
            return;
        var pool = effect.OwnedX1ObjectPool(0x1928, 32, 31);
        if (pool == null || !pool.TryGetOwnedSlot(effect.Index, out var slot) ||
            slot.Address != 0x1928 + effect.NativeSlot * 32 || pool.ReadRetainedByte(effect.Index, 1) != 0)
            return;
        pool.WriteRetainedByte(effect.Index, 0x11, flags);
        pool.WriteRetainedByte(effect.Index, 0x18, tile);
    }

    internal static void InitializeBeam(X1ArmorCapsuleParticleEffect beam)
    {
        // $82:FA84 clears +18 and loads only the attribute cache from
        // $7F:8325. Later resource changes do not recolor a live particle.
        var engine = Entity.Engine;
        if (beam.NativeSlot < 0 || !Enabled(engine) ||
            !TryResolve(engine.CurrentStage, engine.CurrentResourceState.ObjectTile, 0x25, out _, out var flags))
            return;
        var pool = beam.OwnedX1ObjectPool(0x1928, 32, 31);
        if (pool != null && pool.TryGetOwnedSlot(beam.Index, out var slot) &&
            slot.Address == 0x1928 + beam.NativeSlot * 32 && pool.ReadRetainedByte(beam.Index, 1) == 0)
            pool.WriteRetainedByte(beam.Index, 0x11, flags);
    }

    private static ContentObjectSlotPool CannonSlot(TurnCannon cannon)
    {
        var engine = Entity.Engine;
        if (!Enabled(engine)) return null;
        int group = engine.CurrentResourceState.ObjectTile;
        if (!TryResolve(engine.CurrentStage, group, 0x87, out var tile, out var attributes))
            return null;
        if (cannon.Parent is HoverPlatform && !TryResolve(engine.CurrentStage, group, 0x93, out _, out attributes))
            return null;
        var pool = Slot(cannon);
        int owner = cannon.Index;
        return pool != null && pool.ReadRetainedByte(owner, 0x16) == 0x8D &&
            pool.ReadRetainedByte(owner, 0x18) == tile && pool.ReadRetainedWord(owner, 0x20) == 0xCA4D &&
            pool.ReadRetainedByte(owner, 0x36) == (attributes & 0x0E) ? pool : null;
    }

    internal static void SetMountedFacing(TurnCannon cannon, Direction movement)
    {
        if (cannon.Parent is not HoverPlatform || CannonSlot(cannon) is not { } pool) return;
        // $87:987A / $87:98B3 update bit six only on an actual reversal.
        int flags = pool.ReadRetainedByte(cannon.Index, 0x11);
        pool.WriteRetainedByte(cannon.Index, 0x11, (byte)(movement == Direction.LEFT ? flags | 0x40 : flags & 0xBF));
    }

    internal static void CopyToShot(TurnCannon cannon, TurnCannonShot shot)
    {
        if (CannonSlot(cannon) is not { } source || Slot(shot, 0x1428, 64, 8) is not { } target) return;
        // $87:9A93 / $87:9ADE copy from the emitter before either dispatch.
        int flags = source.ReadRetainedByte(cannon.Index, 0x11) | source.ReadRetainedByte(cannon.Index, 0x36);
        target.WriteRetainedByte(shot.Index, 0x11, (byte)flags);
        target.WriteRetainedByte(shot.Index, 0x16, source.ReadRetainedByte(cannon.Index, 0x16));
        target.WriteRetainedByte(shot.Index, 0x18, source.ReadRetainedByte(cannon.Index, 0x18));
    }
}
