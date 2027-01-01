using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>$05:9145. The bridge is foreground, with a vehicle-only trigger.</summary>
internal sealed class CrystalBridge : X2RoomEnemy
{
    protected override string Sheet => string.Empty;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<CrystalBlock>();

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (subtype != 0 || engine.CurrentStage != 6 || engine.CurrentGame != OriginalGame.X2 ||
            engine.CurrentLevelPackage?.NativeControllersEnabled == false) return null!;
        X2EnemyFactories.EnsureDispatcher(engine);
        var bridge = engine.Entities.Create<CrystalBridge>(new { Origin = origin }).Target;
        bridge.Place();
        return bridge;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        var camera = Engine.Camera;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (X2ActorCulling.IsOutsideCamera(x, y, camera.Left.Floor(), camera.Top.Floor()))
        {
            RetireForProximity();
            return;
        }
        // $08:D865 compares both descriptor radii inclusively. The hull
        // can reach the trigger before the floor sweep reports a landing.
        foreach (var armor in Engine.Entities.OfType<RabbitRideArmor>())
        {
            if (!armor.Alive || armor.MarkedToRemove) continue;
            var hull = armor.Hitbox.RoundOriginToFloor();
            if (hull.Width <= 0 || hull.Height <= 0 || hull.Right < x - 64 || hull.Left > x + 64 ||
                hull.Bottom < y - 16 || hull.Top > y + 16) continue;

            PlayNativeSound(0x2C, "Crystal bridge fracture");
            CrystalTerrain.ClearBridge(Engine);
            CrystalBlock.Scatter((1408, y), 13, 8);
            Kill();
            return;
        }
    }
}
