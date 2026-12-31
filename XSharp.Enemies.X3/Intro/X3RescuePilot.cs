using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Presentation of the stage object's hanger, then each form
/// of its fixed companion. Neither consumes an ordinary enemy slot.</summary>
internal sealed class X3RescuePilot : Sprite
{
    internal enum Role { Hook, Captive, Partner }

    private EntityReference<X3RescueScene>? owner;
    private Role role;
    internal int Pose { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => role switch
    {
        Role.Captive => 0,
        Role.Partner => 6,
        _ => 4
    };
    public override byte? OriginalObjectPriority => role == Role.Hook ? (byte)2 : (byte)3;
    protected override byte? OriginalObjectQueue => 4;

    internal static EntityReference<X3RescuePilot>? Create(X3RescueScene source, Role role)
    {
        if (!Engine.Entities.TryCreate<X3RescuePilot>(out var reference)) return null;
        var actor = reference.Target;
        actor.owner = Engine.Entities.GetReferenceTo(source);
        actor.role = role;
        actor.SpriteSheetName = actor.PaletteName = role switch
        {
            Role.Hook => Hangerter.Data.Key,
            Role.Captive => Mac.CapturedSheet,
            _ => Player.X3ZeroBodySheet
        };
        actor.Origin = role == Role.Hook ? source.Anchor : source.Fixed!.Origin;
        actor.Spawn();
        return reference;
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null) SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = role == Role.Partner ? Direction.RIGHT : Direction.LEFT;
        DefaultDirection = role is Role.Captive or Role.Partner ? Direction.RIGHT : Direction.LEFT;
        Animating = Visible = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CanGoOutOfMapBounds = true;
        Layer = 0;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Present();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (role == Role.Captive)
            Engine.RenderScenePose(animation, target, X3IntroArmor.Pose(Engine, Mac.CapturedSheet, animation.CurrentFrame));
        else
            base.RenderAnimation(target, animation);
    }

    internal void Present()
    {
        if (!Alive || MarkedToRemove) return;
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } scene)
        {
            Kill();
            return;
        }
        int frame;
        if (role == Role.Hook)
        {
            Origin = scene.Anchor;
            Pose = frame = Hangerter.HangerImage((int)(scene.FrameCounter % 16));
            Visible = X3ProjectileSlots.InDrawWindow(Origin);
        }
        else if (scene.Fixed is { Retired: false } actor)
        {
            Origin = actor.Origin;
            Visible = actor.Submitted;
            Pose = actor.Pose;
            frame = role == Role.Partner ? Pose : Pose switch
            {
                51 => 3,
                52 => 4,
                27 => 12,
                _ => Pose
            };
        }
        else
        {
            Kill();
            return;
        }
        if (Visible && SpriteSheet?.GetFrameSequence("Original") != null)
            SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }
}
