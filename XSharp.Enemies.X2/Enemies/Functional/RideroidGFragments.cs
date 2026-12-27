using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>$03:89E1 shares both $2B groups with the pilot, skipping
/// $03:8B02 and its two enemy-only $37 requests.</summary>
internal sealed class RideroidGFragmentsAttribute : RabbitRideArmorEffectsAttribute
{
    public override bool TryStart(BaseEngine engine, RabbitRideArmor armor)
    {
        if (engine.GetSpriteSheetByName(RideroidG.Data.Key)?.GetFrameSequence("Original") is not { Count: >= 56 } ||
            engine.GetSpriteSheetByName("X2 Enemy Explosion")?.GetFrameSequence("Original") is not { Count: >= 9 })
            return false;

        // $03:8B11 sends the command once, even if the first search fails.
        engine.PlayNativeSound(OriginalGame.X2, 0x29, "Vehicle Breakup", typeof(RabbitRideArmor).FullName);
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;

        // A failed search exits just that group. The alternating tail gets
        // its own first search and begins with $40, independently of facing.
        for (int i = 0; i < 9; i++)
            if (!Emit((byte) (0x38 + i), tail: false))
                break;
        for (int i = 7; i >= 0; i--)
            if (!Emit((byte) (0x3F + (i & 1)), tail: true))
                break;
        return true;

        bool Emit(byte subtype, bool tail)
        {
            if (!pool.HasFree || !engine.Entities.TryCreate<X2EnemyDebris>(out var reference, new
                {
                    FragmentSubtype = subtype,
                    armor.Direction,
                    armor.Origin
                }))
                return false;
            var piece = reference.Target;
            if (!pool.TryAllocate(piece.Index, out var slot))
                throw new InvalidOperationException("Rabbit debris allocation changed during creation.");
            if (!tail && pool.UsesNativeSlots)
                pool.WriteRetainedWord(piece.Index, 0x0C, 0);
            var speed = Launch(tail, armor.Random.NextValue(), armor.Random.NextValue());
            piece.AssignNativeSlot(slot);
            piece.InitializeRabbit(speed.X, speed.Up);
            piece.Spawn();
            return true;
        }
    }

    // $06:B2C8..B2E7. The two independent draws each select an even
    // byte offset into a four-word table. Native positive vertical speed is up.
    internal static (short X, short Up) Launch(bool tail, ushort horizontal, ushort vertical)
    {
        ReadOnlySpan<short> x = tail ? [704, 512, -352, -544] : [192, 256, -96, -32];
        ReadOnlySpan<short> up = tail ? [768, 1216, 896, 960] : [512, 448, 384, 704];
        return (x[(horizontal & 6) >> 1], up[(vertical & 6) >> 1]);
    }

    public override void Burst(BaseEngine engine, Vector origin, byte command)
    {
        bool handled = command == 0 ||
            engine.PlayNativeSound(OriginalGame.X2, command, "Vehicle explosion", typeof(RabbitRideArmor).FullName);
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || !engine.Entities.TryCreate<X2EnemyExplosion>(out var reference, new { Origin = origin }))
            return;
        var effect = reference.Target;
        if (!pool.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Rabbit explosion allocation changed during creation.");
        effect.AssignSlot(slot);
        effect.SetPreparedSound(handled);
        effect.Spawn();
    }
}
