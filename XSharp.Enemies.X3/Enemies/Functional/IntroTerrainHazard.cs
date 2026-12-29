using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>The two Intro terrain events use enemy slots, even while their tiles hide the sprite.</summary>
public abstract class IntroTerrainHazard : Enemy, IX3WeaponTarget
{
    public override OriginalGame SoundGame => OriginalGame.X3;
    public override byte? OriginalObjectPriority => 2;
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    bool IX3WeaponTarget.ActiveForTargeting => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    protected static void LoadBank(string name, int tiles)
    {
        Engine.PrecacheObjectBank($"Objects/X3/{name}.bin", [name], tiles, 5, 0, 0, 64, 1, 64,
            typeof(IntroTerrainHazard).Assembly);
        Engine.CallPrecacheAction<IntroTerrainFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = MirrorAnimationFromDirection = false;
        SpriteSheetName = PaletteName = GetType().Name;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        Layer = 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Animating = Visible = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        Health = 5;
        ContactDamage = 0;
        Velocity = Vector.NULL_VECTOR;
        SetCurrentAnimationByName("Original", 0);
    }

    // $02:C411 addresses private 16-pixel cells, including those outside the current viewport.
    protected void Patch(Vector offset, ReadOnlySpan<int> maps)
    {
        if (Engine.CurrentGame != OriginalGame.X3 || Engine.CurrentStage != 0) return;
        var start = PixelOrigin + offset + Consts.WORLD_OFFSET;
        var layout = Engine.World.ForegroundLayout;
        for (int i = 0; i < maps.Length; i++)
        {
            var point = start + (16 * (i % 6), 16 * (i / 6));
            if (layout.GetSceneFrom(point) != null)
                layout.SetMapLocal(point, Engine.ResolveLevelMap("ForegroundTilemap", maps[i]));
        }
    }
}

/// <summary>$02:D96D takes four consecutive fragment selectors from each owner's sprite group.</summary>
public class IntroTerrainFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => SpriteSheetName == nameof(MineImpactWall) ? (byte)5 : (byte)6;
    protected override byte? OriginalObjectQueue => SpriteSheetName == nameof(MineImpactWall) ? (byte)8 : (byte)6;

    internal static void Emit(IntroTerrainHazard body)
    {
        if (body is FallingCeiling { Scripted: true })
            EmitPieces<ScriptedCeilingFragment>(body, [1, 2, 3, 4], randomOrientation: true);
        else
            EmitPieces<IntroTerrainFragment>(body, [1, 2, 3, 4], randomOrientation: true);
    }
}

public sealed class ScriptedCeilingFragment : IntroTerrainFragment
{
    protected override byte? OriginalObjectQueue => 4;
}
