using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly X1HeadImpactShakeControl headImpactShake = new();
    private readonly SteppedShakeControl pillarShake = new();
    private bool renderingShakenWorld;
    private Vector entityCameraShakeOffset;
    private Vector entityBackgroundShakeOffset;
    internal Vector BackgroundShakeOffset => HeadImpactShakeOffset + entityBackgroundShakeOffset;
    internal Vector BackgroundShakeCorrection => renderingShakenWorld ? WorldShakeOffset - BackgroundShakeOffset : Vector.NULL_VECTOR;
    internal Vector HeadImpactShakeOffset => new(pillarShake.Offset, headImpactShake.OffsetY);
    internal Vector WorldShakeOffset => HeadImpactShakeOffset + entityCameraShakeOffset;
    /// <summary>Foreground view origin including the shake sampled for the current draw.</summary>
    public Vector WorldCameraLeftTop => Editing ? Camera.LeftTop : Camera.LeftTop + WorldShakeOffset;
    private Vector RenderCameraLeftTop => renderingShakenWorld ? WorldCameraLeftTop : Camera.LeftTop;
    // Gameplay effects run after camera motion. Sample once for the whole
    // pass, and only when an effect actually needs the shaken viewport.
    private bool effectScrollPending;
    internal Vector EffectCameraLeftTop
    {
        get
        {
            if (effectScrollPending) RefreshEntityCameraShake();
            return WorldCameraLeftTop;
        }
    }

    private void RefreshEntityCameraShake()
    {
        effectScrollPending = false;
        (entityCameraShakeOffset, entityBackgroundShakeOffset) = SampleEntityCameraShake();
    }

    // A logical movie tick can finish before Render or without drawing at
    // all. Observe the live pulse without consuming the pending effect pass.
    internal Vector ObserveForegroundScroll() => Editing ? Camera.LeftTop :
        Camera.LeftTop + HeadImpactShakeOffset + SampleEntityCameraShake().Foreground;

    private (Vector Foreground, Vector Background) SampleEntityCameraShake()
    {
        var foreground = Vector.NULL_VECTOR;
        var background = Vector.NULL_VECTOR;
        foreach (var entity in aliveEntities)
            if (entity.Alive && !entity.MarkedToRemove && !IsInterfaceEntity(entity) && entity is ICameraShakeSource source)
            {
                var offset = source.CameraShakeOffset;
                foreground += offset;
                background += source.GetBackgroundShakeOffset(offset);
            }
        return (foreground, background);
    }

    internal void BeginHeadImpactShake()
    {
        headImpactShake.Begin();
        headImpactShake.Advance(); // Native camera consumes the initial tick on the impact update.
    }
    // The drill can be removed while the shared X1 camera pulse is still active.
    public void BeginCrusherImpactShake()
    {
        headImpactShake.BeginCrusherImpact();
        headImpactShake.Advance();
    }

    public void BeginBeeBladerImpactShake(bool landing)
    {
        headImpactShake.BeginBeeBladerImpact(landing);
        headImpactShake.Advance();
    }

    // X1 $84:A31A restarts the horizontal channel independently of vertical impacts.
    public void BeginPillarImpactShake()
    {
        pillarShake.Begin(32, 6, 1);
        pillarShake.Advance();
    }

    internal void ResetHeadImpactShake()
    {
        pillarShake.Begin(0, 6, 1);
        headImpactShake.Restore(default);
    }

    internal EntityReference<X1TerrainDebrisEffect> SpawnX1TerrainDebris(Player player, bool boots, bool right)
    {
        // Reserve before drawing random values. Native31-slot ordering supplies
        // flicker parity; unrelated general-engine entities retain their own pool.
        EntityReference<X1TerrainDebrisEffect> last = null;
        int stage = CurrentGame == OriginalGame.X1 && CurrentStage < 13 ? CurrentStage : 0;
        for (int i = 0; i < 5; i++)
        {
            if (FindFreeX1SmallEffectSlot(31) is not { } slot)
                break;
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
