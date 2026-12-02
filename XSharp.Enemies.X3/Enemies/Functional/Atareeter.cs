using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:DC00..DE17: delayed jaw opening, slow advance, terrain consumption and terminal jaw close.
/// Dust/debris and the weapon-specific disable callback remain presentation/combat adapters.</summary>
public sealed class Atareeter : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Atareeter), new(EnemyMotion.Stationary, Health: 30, Damage: 8, Speed: 0.125), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, timer;
    private short velocityX;
    public bool TerrainEatingEnabled
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        mode = 0;
        timer = 16;
        velocityX = 0;
        TerrainEatingEnabled = true;
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        // The original common movement call precedes animation/state dispatch.
        if (velocityX != 0)
            MoveOriginal(velocityX, 0);
        AdvanceOriginalAnimation();
        switch (mode)
        {
            case 0:
                if (--timer == 0)
                {
                    SetOriginalAnimation(1);
                    mode = 2;
                }
                break;
            case 2:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    velocityX = Direction == Direction.RIGHT ? (short) 0x20 : (short) -0x20;
                    SetOriginalAnimation(3);
                    mode = 4;
                }
                break;
            case 4:
                if (TerrainEatingEnabled)
                    EatTerrain();
                int forward = Direction.GetHorizontalSignal();
                byte high = (byte) (CollisionAt(Origin + (forward * 21, -5)) & 127);
                byte low = (byte) (CollisionAt(Origin + (forward * 22, 2)) & 127);
                // The engine supplies solid-map contact in place of the native per-pixel probe service.
                bool obstruction = high >= 0x34 || (forward < 0 ? BlockedLeft : BlockedRight);
                bool support = low is 3 or 4 || low >= 0x34 || Landed;
                if (obstruction || !support)
                {
                    velocityX = 0;
                    SetOriginalAnimation(4);
                    mode = 6;
                }
                break;
            case 6:
                if ((OriginalAnimation.Flags & 128) != 0)
                {
                    SetOriginalAnimation(0);
                    mode = 8;
                }
                break;
        }
    }
    private void EatTerrain()
    {
        Vector point = Origin + (0, 8) + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        var map = layout.GetMapFrom(point);
        if (map is null || (byte) map.CollisionData is not (0x15 or 0x16 or 0x18 or 0x19))
            return;
        // Change the placed cell, never mutate a shared map definition used by the rest of the level.
        layout.SetMap(new Vector(point.X.Floor() & ~15, point.Y.Floor() & ~15), null);
    }
}
