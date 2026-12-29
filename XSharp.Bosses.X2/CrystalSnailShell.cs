using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Shell = XSharp.Bosses.X2.CrystalSnailShellControl;

namespace XSharp.Bosses.X2;

/// <summary>Detached shell $0D. The owner retains a reference until recovery or defeat.</summary>
public sealed class CrystalSnailShell : Enemy, ICameraShakeSource
{
    private EntityReference<CrystalSnail> owner;
    private Shell control;
    [XSharp.Serialization.NamedSnapshotOnly] private SnesObjectSlot slot;
    private SteppedShakeControl shake = new();

    public CrystalSnailControl.Shell Status => control.Status;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override bool OwnsWeaponCollisionPass => true;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => slot.Address != 0 ? slot.Address : null;
    public Vector CameraShakeOffset => new(shake.Offset, 0);

    [Precache]
    internal static void Precache() { }

    internal static EntityReference<CrystalSnailShell>? SpawnFor(CrystalSnail body)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<CrystalSnailShell>(out var reference)) return null;
        var actor = reference.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, actor, out actor.slot))
            throw new InvalidOperationException("Crystal Snail shell slot disappeared during allocation.");
        actor.owner = Engine.Entities.GetReferenceTo(body);
        actor.control = Shell.At(body.Control.Position, body.Control.Right,
            actor.slot.FractionX, actor.slot.FractionY);
        var position = actor.control.Position;
        actor.Origin = CrystalSnail.FromQ8(position.X, position.Y);
        actor.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = CrystalSnailAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        ContactDamage = 0;
        InitializeHealth(2);
        HitResponse = HitResponse.REFLECT;
        Direction = control.Right ? Direction.RIGHT : Direction.LEFT;
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, new Vector(-16, -21), new Vector(20, 17));
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.State >= CrystalSnailControl.Phase.Defeat)
        {
            Kill();
            return;
        }

        int cues = control.Advance(CrystalSnail.MaterialAt, ResolvePlayer);
        for (int i = 0; i < cues; i++) body.PlayCue(0x73);
        if (control.Shake) shake.Begin(30, 3, 1);
        shake.Advance();
        var position = control.Position;
        PlaceWithoutCollision(CrystalSnail.FromQ8(position.X, position.Y));
        Velocity = CrystalSnail.FromQ8(position.Horizontal, -position.Upward);
        SetCurrentAnimationByName("Body", CrystalSnailAnimation.Pose(false, control.Animation, 0));
        Visible = true;
        Animating = false;
    }

    private Shell.Player? ResolvePlayer()
    {
        var position = control.Position;
        PlaceWithoutCollision(CrystalSnail.FromQ8(position.X, position.Y));
        if (Engine.Player is not { Alive: true, Dying: false, NoClip: false } player || player.Health <= 0)
            return null;
        var box = player.Hitbox;
        var sample = new Shell.Player(box.Center.X.Floor(), box.Center.Y.Floor(),
            box.Width.Floor() / 2, box.Height.Floor() / 2, player.Velocity.X.RawValue >> 8, player.Direction == Direction.RIGHT);
        var push = control.Displacement(sample);
        if (push != default) player.Origin += new Vector(push.X, push.Y);
        CheckOriginalWeapons();
        return sample with { X = sample.X + push.X, Y = sample.Y + push.Y };
    }
}
