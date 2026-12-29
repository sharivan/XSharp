using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>$87:ED8D. The regular object owns the wall edits and holds
/// a link to the persistent effect in a different pool.</summary>
public sealed class X1VileCapsule : Sprite, IMovieActorState
{
    internal const string Sheet = "X1 Fortress prison";
    private long initialized;
    private EntityReference<X1PrisonField> link;
    public byte Phase { get; private set; }
    public byte Delay { get; private set; }
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 0;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }

    internal static Sprite Create(BaseEngine engine, ushort subtype, Vector origin)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 9 || subtype != 0)
            return null;
        var capsule = engine.Entities.Create<X1VileCapsule>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        capsule.Place(respawnable: false);
        return capsule;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(X1VileCapsule).Assembly, Sheet, "X1Fortress.9D.bin", maxHeight: 80);
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CanGoOutOfMapBounds = true;
        Visible = Animating = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Phase = Delay = 0;
        link = null;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initialized = Engine.FrameCounter;
        if (X1FortressEncounter.For(Engine).Progress >= 2)
        {
            OpenWall();
            return;
        }
        Phase = 2;
        link = X1OceanActors.CreateSmall<X1PrisonField>(Engine, Origin, slot => new { NativeSlot = slot });
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || initialized == Engine.FrameCounter || MarkedToRemove)
            return;
        switch (Phase)
        {
            case 2:
                if (X1FortressEncounter.For(Engine).Release == 0)
                    return;
                Phase = 4;
                Delay = 32;
                break;
            case 4:
                if (--Delay != 0)
                    return;
                Phase = 6;
                Engine.PlayNativeSound(OriginalGame.X1, 0x1B, "Prison field", GetType().FullName);
                ReleaseField();
                break;
            case 6:
                for (int i = 0; i < 20; i++)
                {
                    if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) == null)
                        break;
                    var item = X1TerrainDebrisControl.EmitCapsuleWall(i, Origin);
                    if (X1OceanActors.CreateSmall<X1PrisonFragment>(Engine, item.Origin, slot => new
                    {
                        NativeSlot = slot, item.Variant, item.Vx, item.Vy,
                        DefaultDirection = (i & 1) == 0 ? Direction : Direction.RIGHT
                    }) is null)
                        break;
                }
                OpenWall();
                break;
        }
    }

    private void ReleaseField()
    {
        // A failed small allocation owns no child. Do not release an
        // unrelated occupant via the residual pointer in the regular slot.
        if (link?.Target is { MarkedToRemove: false } child)
            child.Kill();
        link = null;
    }

    protected override void OnDeath()
    {
        ReleaseField();
        base.OnDeath();
    }

    // $84:BA22, stage 09 action 2. All four horizontal strips are
    // absolute, even for the second marker. There is no center strip.
    private void OpenWall()
    {
        X1CaveRock.Replace((2904, 1384), 16);
        X1CaveRock.Replace((2920, 1384), 171);
        X1CaveRock.Replace((2904, 1400), 173);
        X1CaveRock.Replace((2920, 1400), 271);
        X1CaveRock.Replace((2904, 1432), 161);
        X1CaveRock.Replace((2920, 1432), 162);
        X1CaveRock.Replace((2904, 1448), 212);
        X1CaveRock.Replace((2920, 1448), 213);
        Kill();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        Phase, Delay, linkedSlot = link?.Target?.NativeSlot, image = 0, cursor = 0xE49A,
        remaining = 16, flags = 128
    };
}
