using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Separate scrap shot emitted by the type 14/00 chassis.</summary>
internal sealed class PararoidS38Scrap : Enemy, INativeProjectileContact
{
    // $04:CD15 uses one RNG index for both the selector and the $06:DE5C box pointer.
    // The two middle choices share a collision record.
    private static readonly (int Frame, int LegacyFrame, Box Hitbox)[] ScrapPoses =
    [
        (0, 54, new(-4, -3, 8, 6)),
        (1, 55, new(-6, -5, 12, 10)),
        (1, 56, new(-6, -5, 12, 10)),
        (2, 61, new(-8, -7, 16, 14))
    ];
    private SnesObjectSlot slot;
    private bool hit;
    private bool bouncing;
    internal Direction LaunchFacing
    {
        get; set;
    }
    internal void AssignSlot(SnesObjectSlot value)
    {
        slot = value;
    }

    public override OriginalGame SoundGame => OriginalGame.X2;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 6;
    public byte? ShieldResponse => 3;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override byte? OriginalObjectQueue => 0;
    public override int ControllerPriority => -100 + (slot.Address - 0x1318) / 64;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        // The late fragments use the same three group $14 images. Keep
        // the former indices readable when loading a legacy package.
        if (Engine.GetSpriteSheetByName(PararoidS38Debris.Sheet) != null)
        {
            SpriteSheetName = PararoidS38Debris.Sheet;
            DefaultDirection = Direction.LEFT;
        }
        else
            SpriteSheetName = PaletteName = PararoidS38.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 4;
        ContactDamage = 2;
        Direction = LaunchFacing;
        Origin = slot.ApplyFractions(Origin);
        Velocity = (FixedSingle.FromSubpixels(0x380 * LaunchFacing.GetHorizontalSignal()), FixedSingle.FromSubpixels(0x30));
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        KillOnOffscreen = false;
        var pose = ScrapPoses[(Engine.RNG.NextValue() & 6) >> 1];
        SetCurrentAnimationByName("Original", SpriteSheetName == PararoidS38Debris.Sheet ? pose.Frame : pose.LegacyFrame);
        Visible = false;
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (hit && !bouncing)
        {
            bouncing = true;
            CheckTouchingEntities = false;
            ContactDamage = 0;
            Velocity = (-Velocity.X * FixedSingle.HALF, Velocity.Y);
        }
        if (bouncing)
        {
            Velocity += (0, FixedSingle.FromSubpixels(0x40));
            Visible = (X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter & 1) == 0;
        }
        Origin += Velocity;
        if (!bouncing)
        {
            // $04:CD95 tests terrain before the player. The contact gate
            // still sees the preceding submission at +$0E, clear on entry.
            if (Engine.World.ForegroundLayout.GetMapFrom(PixelOrigin + Consts.WORLD_OFFSET)?.CollisionData == CollisionData.SOLID)
                hit = true;
            else if (Visible && Engine.Player is { Alive: true, Dying: false, NoClip: false, MountedVehicle: null } player &&
                Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS))
                Hurt(player, ContactDamage);
        }
        var scroll = Engine.Camera.EventScroll;
        Visible = (!bouncing || Visible) && X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            scroll.X.Floor(), scroll.Y.Floor());
        var screen = PixelOrigin - Engine.Camera.LeftTop;
        if (screen.X < -64 || screen.X >= Engine.Camera.Width + 64 ||
            screen.Y < -64 || screen.Y >= Engine.Camera.Height + 64)
            Kill();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player)
            hit = true;
    }

    protected override void DoPhysics()
    {
    }
    protected override Box GetHitbox()
    {
        // The frozen pose already persists the choice in older saves. The bounce
        // controller at $04:CDD5 no longer runs player or weapon collision.
        if (!hit && CurrentAnimation is { } animation)
            foreach (var pose in ScrapPoses)
                if ((SpriteSheetName == PararoidS38Debris.Sheet ? pose.Frame : pose.LegacyFrame) == animation.CurrentFrame)
                    return pose.Hitbox;
        return Box.EMPTY_BOX;
    }

    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseProjectileSlot(this);
        base.OnDeath();
    }
}
