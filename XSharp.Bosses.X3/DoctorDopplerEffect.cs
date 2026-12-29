using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;

namespace XSharp.Bosses.X3;

/// <summary>The $03:DBEB effects use the separate small-object pool.</summary>
public sealed class DoctorDopplerEffect : SpriteEffect
{
    private EntityReference<DoctorDoppler> owner;
    private long issued;
    public DoctorDopplerEffectControl Control { get; private set; } = new();
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Start(DoctorDoppler body, DopplerEffect kind)
    {
        var actor = Engine.CreateX3SmallEffect<DoctorDopplerEffect>(body.Origin.RoundToFloor());
        if (actor == null) return;
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.Direction = body.Direction;
        actor.SpriteSheetName = actor.PaletteName = kind == DopplerEffect.Lens
            ? DoctorDoppler.Sheet : DoctorDoppler.ShotSheet;
        actor.issued = Engine.FrameCounter;
        actor.Control = new(kind, actor.Origin, body.Direction == Direction.RIGHT,
            body.EffectOwner, DoctorDoppler.Read);
        actor.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = DoctorDoppler.ShotSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        Present();
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Control.State == 4 || owner?.Target is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }
        if (Engine.FrameCounter == issued) return;
        Control.Advance(body.Origin, body.Control.Step, body.Defeated, Engine.WorldCameraLeftTop,
            Engine.Player.X3LogicCounter, DoctorDoppler.Read);
        Present();
    }

    private void Present()
    {
        PlaceWithoutCollision(Control.Origin);
        int offset = Control.Kind == DopplerEffect.Lens ? 0 : 25;
        SetCurrentAnimationByName("Original", offset + Control.Pose);
        Visible = Control.Submitted;
        Animating = false;
    }
}
