using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly X1HeadImpactShakeControl headImpactShake = new();
    private bool renderingShakenWorld;
    internal Vector HeadImpactShakeOffset => new(0, headImpactShake.OffsetY);
    private Vector RenderCameraLeftTop => Camera.LeftTop + (renderingShakenWorld ? HeadImpactShakeOffset : Vector.NULL_VECTOR);
    internal void BeginHeadImpactShake()
    {
        headImpactShake.Begin();
        headImpactShake.Advance(); // Native camera consumes the initial tick on the impact update.
    }
    internal void ResetHeadImpactShake()
    {
        headImpactShake.Restore(default);
    }

    internal EntityReference<X1TerrainDebrisEffect> SpawnX1TerrainDebris(Player player, bool boots, bool right)
    {
        // Reserve before drawing random values. Native31-slot ordering supplies
        // flicker parity; unrelated general-engine entities retain their own pool.
        bool[] occupied = new bool[31];
        foreach (var effect in Entities.OfType<X1TerrainDebrisEffect>())
            if ((effect.Alive || effect.Spawning) && !effect.MarkedToRemove && effect.NativeSlot is >= 0 and < 31)
                occupied[effect.NativeSlot] = true;
        EntityReference<X1TerrainDebrisEffect> last = null;
        int stage = CurrentGame == OriginalGame.X1 && CurrentStage < 13 ? CurrentStage : 0;
        for (int i = 0; i < 5; i++)
        {
            int slot = System.Array.FindIndex(occupied, value => !value);
            if (slot < 0 || Entities.Count >= Consts.MAX_ENTITIES)
                break;
            occupied[slot] = true;
            var emission = X1TerrainDebrisControl.Emit(stage, boots, right, player.Origin, RNG.NextValue);
            X1TerrainDebrisEffect effect = Entities.Create<X1TerrainDebrisEffect>(new
            {
                NativeSlot = slot,
                OriginalStage = emission.Stage,
                Variant = emission.Variant,
                Origin = emission.Origin,
                InitialVx = emission.Vx,
                InitialVy = emission.Vy,
                Layer = player.Layer
            });
            // Slot identity must be visible to another break on this same Player
            // update, before deferred Spawn applies its complete init parameters.
            effect.NativeSlot = slot;
            effect.Spawn();
            last = Entities.GetReferenceTo(effect);
        }
        return last;
    }
}
