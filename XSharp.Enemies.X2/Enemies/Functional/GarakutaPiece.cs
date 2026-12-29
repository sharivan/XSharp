using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Linked projectile 04. It returns to the invisible body, independently of terrain.</summary>
internal sealed class GarakutaPiece : Enemy, INativeProjectileContact
{
    internal EntityReference<GarakutaRobot> Body { get; private set; } = null!;

    private SnesObjectSlot slot;
    private byte subtype;
    private Direction facing;
    private long initializedFrame;
    internal bool Arrived => Motion?.Arrivals > 0;
    internal GarakutaPieceMotion Motion { get; private set; } = null!;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 4;
    public byte? ShieldResponse => 0;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override byte? OriginalObjectQueue => 2;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(GarakutaRobot owner, byte value, SnesObjectSlot allocated)
    {
        Body = Engine.Entities.GetReferenceTo(owner);
        subtype = value;
        slot = allocated;
        facing = owner.Direction;
        Origin = slot.ApplyFractions(owner.Origin);
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = GarakutaRobot.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 1;
        ContactDamage = 1;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Motion = new(Origin, facing, subtype, Engine.RNG.NextValue);
        // $07:E561 returns before either the player or the draw queue.
        Visible = false;
        initializedFrame = Engine.FrameCounter;
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Body.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        if (initializedFrame == Engine.FrameCounter)
            return;
        Motion.Advance(owner.Origin);
        Sync();

        // $07:E5AD reaches the status test with a word when the X
        // distance is at least two. In that case the animation flags
        // can admit the first home step before any previous submission.
        bool word = System.Math.Abs(owner.PixelOrigin.X.Floor() - PixelOrigin.X.Floor()) >= 2;
        if ((Visible || word && Motion.Animation.Flags != 0) &&
            Engine.Player is { Alive: true, Dying: false, NoClip: false, MountedVehicle: null } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS))
            Hurt(player, ContactDamage);

        var scroll = Engine.Camera.EventScroll;
        Visible = X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            scroll.X.Floor(), scroll.Y.Floor());
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        Direction = Motion.Facing;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        var data = GarakutaRobot.Data.Art.OriginalAnimation;
        int pointer = data.Read(0x06DE1E + subtype * 2, false);
        int x = unchecked((sbyte) data.Read(0x060000 | pointer, true)), y = unchecked((sbyte) data.Read(0x060000 | (pointer + 1), true));
        int w = data.Read(0x060000 | (pointer + 2), true), h = data.Read(0x060000 | (pointer + 3), true);
        // Entity.Hitbox applies the facing to this right-facing local box.
        return new(-x - w, y - h, w * 2, h * 2);
    }
    protected override void DoPhysics()
    {
    }
    protected override void OnDeath()
    {
        Engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault()?.ReleaseProjectileSlot(this);
        base.OnDeath();
    }
}
