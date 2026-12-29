using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$07:FE55 projectile $11. The variants split on the first floor bounce.</summary>
public sealed class WormSeekerShot : WormSeekerPart, INativeProjectileContact
{
    internal EntityReference<WormSeeker> Head { get; set; }
    internal bool Second { get; set; }
    internal int Remaining { get; private set; }
    private byte queue;
    private bool retiring;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x11;
    public override bool IgnoresTriadThunderField => true;
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    protected override ReadOnlySpan<byte> Responses => X3EnemyDamageData.Receiver02;
    protected override byte? OriginalObjectQueue => queue;
    protected override Box GetHitbox() => new(-5, -5, 10, 10);

    [Precache]
    internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // Neither $39:973E nor $07:FE67 writes the submission queue.
        queue = CameraEventSlotAddress == 0 ? (byte)0 :
            SnesObjectPoolController.X3EnemyProjectiles(Engine).Pool.ReadRetainedByte(Index, 0x12);
        Health = 10;
        ContactDamage = 2;
        Remaining = 8;
        retiring = false;
        Show(17);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        int vx = (PixelOrigin.X.Floor() & 255) < 119 ? 224 : -224;
        Velocity = (FixedSingle.FromSubpixels(vx), -0.5);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (retiring)
        {
            Engine.EmitX3SmallExplosion(PixelOrigin, nameof(WormSeekerShot));
            Kill();
            return;
        }
        if (FrameCounter == 0) return;

        // $02:D636 queues the slot before $02:D7C2 advances it. Packing
        // later reads the new position, just like the head and links.
        Vector previous = Origin;
        Visible = X3ProjectileSlots.InDrawWindow(previous);
        SetContacts(Visible);
        Flashing = false;
        Velocity += (0, 0.25);
        Origin += Velocity;
        if (Head?.Target is not { Alive: true, MarkedToRemove: false } head ||
            head.Action == WormSeeker.Phase.Defeat)
        {
            Retire();
            return;
        }
        X3EnemyContact.CheckPlayer(this, Hitbox);
        if (retiring) return;
        var health = Health;
        if (CheckTouchingEntities) CheckFirstX3Weapon();
        if (retiring) return;
        Flashing = health != Health;
        Show(17);

        byte flags = X3ProjectileTerrain.CheckContacts(Engine.World.ForegroundLayout, previous, Velocity,
            GetHitbox(), inset: 0);
        if ((flags & 4) != 0)
        {
            var vx = Velocity.X;
            var vy = -Velocity.Y;
            if (Remaining == 8)
            {
                if (Second)
                {
                    int up = (-(vy * 256)).Floor() & 0xFFFF;
                    vy = FixedSingle.FromSubpixels(-((up >> 1) + (up >> 2)));
                }
                else vx = -vx;
            }
            Velocity = (vx, vy);
        }
        else if ((flags & 3) != 0)
            Velocity = (-Velocity.X, Velocity.Y);
        else return;
        if (--Remaining == 0) Retire();
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (damage > 0 && (victim is Player || victim == Engine.Player?.MountedVehicle))
            Retire();
    }

    protected override bool OnBreak()
    {
        Retire();
        return false;
    }

    private void Retire()
    {
        retiring = true;
        SetContacts(false);
    }
}
