using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:DC00..DE17. Dust, debris and special hit dispatch remain engine adapters.</summary>
public sealed class Atareeter : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Atareeter), new(EnemyMotion.Stationary, Health: 30, Damage: 8, Speed: 0.125), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte mode, timer;
    private bool originalTerrain;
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
        // $02:E13F samples integer X once. A tie faces right.
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        mode = 0;
        timer = 16;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        TerrainEatingEnabled = true;
        originalTerrain = Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 8 &&
            Engine.CurrentLevelPackage is { } package && package.Entries["level.json"].TryGetProperty("sourceSha1", out var source) &&
            string.Equals(source.GetString(), Data.Art.RomSha1, StringComparison.OrdinalIgnoreCase);
        SetOriginalAnimation(0);
    }

    protected override void ThinkOriginalControl()
    {
        // $02:D78E adds the stored velocity before the animation and jaw decisions.
        // $04:BE4F reads native map coordinates directly, without a body sweep.
        if (mode == 4)
            Origin += Velocity;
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
                    Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x20), 0);
                    SetOriginalAnimation(3);
                    mode = 4;
                }
                break;
            case 4:
                if (TerrainEatingEnabled && originalTerrain)
                    EatTerrain();
                int forward = Direction.GetHorizontalSignal();
                // $07:DD26..DD4B: any upper contact or lower codes 0/3/4 close the jaw.
                if (Probe(forward * 21, -5) != 0 || Probe(forward * 22, 2) is 0 or 3 or 4)
                {
                    Velocity = Vector.NULL_VECTOR;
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

    private int Probe(int dx, int dy)
    {
        // CollisionAt applies WORLD_OFFSET once, so native Y=95 stays in row 5.
        return CollisionAt(Origin + (dx, dy)) & 0x7F;
    }

    private void EatTerrain()
    {
        // $07:DD14 checks collision first. $04:BEF3 then returns the actual map ID.
        if (Probe(0, 8) is 0 or 0x3F)
            return;
        var layout = Engine.World.ForegroundLayout;
        Vector point = Origin + (0, 8) + Consts.WORLD_OFFSET;
        var map = layout.GetMapFrom(point);
        const string tilemap = "ForegroundTilemap";
        if (map != Engine.ResolveLevelMap(tilemap, 0x15) && map != Engine.ResolveLevelMap(tilemap, 0x16) &&
            map != Engine.ResolveLevelMap(tilemap, 0x18) && map != Engine.ResolveLevelMap(tilemap, 0x19))
            return;
        // Stage 8 patch 1 ($05:EDC9) writes one map from offset $19 ($05:EDE2).
        layout.SetMapLocal(point, Engine.ResolveLevelMap(tilemap, 0x17));
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $06:E5A9 row 04 matches row 02 except for column 08. Its $84 command
        // dispatches through $04:D00E without subtracting HP.
        if (damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } &&
            column < X3EnemyDamageData.Receiver02.Length)
            return column == 8 ? 0 : X3EnemyDamageData.Receiver02[column];
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $07:DC6B..DC7B clears the eating flag only for a surviving column 09 hit.
        if (damage > 0 && Health > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: 9 })
            TerrainEatingEnabled = false;
    }
}
