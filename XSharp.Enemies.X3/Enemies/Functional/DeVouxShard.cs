using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 $08:C0C0 and $08:C1FF. Returning shell pieces have contact damage only in flight.</summary>
public sealed class DeVouxShard : Enemy, INativeProjectileContact
{
    private EntityReference<DeVoux> owner;
    private Vector launch;
    private int settle;
    private bool detached, retiring;

    public override bool OwnsPlayerCollisionPass => true;
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override bool AutomaticallyRetireOffscreen => CameraEventSlotAddress == 0;

    public override OriginalGame SoundGame => OriginalGame.X3;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x13;

    [Precache]
    internal static void Precache() { }

    internal static void SpawnAround(DeVoux body)
    {
        // $06:C2F5, $06:C305. Diagonal components use 3 * $0169.
        for (int i = 0; i < 4; i++)
        {
            int x = (i & 1) == 0 ? 1 : -1;
            int y = (i & 2) == 0 ? 1 : -1;
            var origin = body.Origin + (288 * x, 288 * y);
            if (!X3ProjectileSlots.TryCreate(origin, out DeVouxShard shard))
                return;
            shard.owner = Engine.Entities.GetReferenceTo(body);
            shard.launch = (FixedSingle.FromSubpixels(-1083 * x), FixedSingle.FromSubpixels(-1083 * y));
            shard.SpriteSheetName = body.Definition.Key;
            shard.PaletteName = body.Definition.Key;
            shard.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        Health = ContactDamage = 2;
        settle = 0;
        detached = retiring = false;
        SetCurrentAnimationByName("Original", 5);
        Animating = false;
        Velocity = launch;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = launch;
    }

    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        // $08:C1FF submits before moving. Incoming pieces deliberately start
        // outside the window. Only the detached state culls on a missed draw.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (settle != 0)
        {
            if (--settle == 0)
            {
                if (CameraEventSlotAddress == 0) Kill();
                else retiring = true;
            }
            return;
        }
        if (detached)
        {
            if (CameraEventSlotAddress != 0 && !Visible)
            {
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
            Velocity += (0, FixedSingle.FromSubpixels(64));
            Origin += Velocity;
            return;
        }
        Origin += Velocity;
        if (owner?.Target is not { Alive: true, MarkedToRemove: false, Retiring: false } body)
        {
            detached = true;
            KillOnOffscreen = true;
            ContactDamage = 0;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
        if (System.Math.Abs(Origin.X.Floor() - body.Origin.X.Floor()) < 10)
        {
            settle = 16;
            ContactDamage = 0;
            Velocity = Vector.NULL_VECTOR;
        }
    }

    protected override void DropItems() { }
}
