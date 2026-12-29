using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 03, $02:D74F: fixed downward diagonal, then a damaging impact animation.</summary>
internal sealed class HangedReploidProjectile : Enemy, INativeProjectileContact
{
    public void OnWeaponDisplacement(Vector delta) => Motion?.Displace(delta);
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x03;
    private SnesObjectSlot slot;
    internal HangedReploidProjectileMotion Motion { get; private set; } = null!;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public override int ControllerPriority => -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    [Precache]
    internal static void Precache()
    {
    }
    internal void Initialize(Vector origin, Direction facing, SnesObjectSlot allocated)
    {
        slot = allocated;
        Direction = facing;
        Motion = new(slot.ApplyFractions(origin.RoundToFloor()), facing);
        Origin = Motion.Origin;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = HangedReploid.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 255;
        ContactDamage = 2;
        HitResponse = HitResponse.REFLECT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
        Visible = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        // Native terrain descriptor: center (0,-2), half extents (2,2).
        int x = PixelOrigin.X.Floor(), y = PixelOrigin.Y.Floor();
        bool Solid(int px, int py) => (Engine.World.ForegroundLayout.GetMapFrom(new Vector(px, py) + Consts.WORLD_OFFSET)?.CollisionData ?? 0).IsSolidBlock();
        Direction collision = Solid(x, y + 4) ? Direction.DOWN : Direction.NONE;
        int sideY = collision == Direction.DOWN ? ((y + 4) & ~15) - 3 : y - 2;
        if (Solid(x - 2, sideY))
            collision |= Direction.LEFT;
        if (Solid(x + 2, sideY))
            collision |= Direction.RIGHT;
        bool impact = Motion.Advance(collision);
        Sync();
        if (impact)
            PlayNativeSound(0x41, "Hanged Reploid projectile impact");
        int sx = PixelOrigin.X.Floor() - Engine.Camera.Left.Floor(), sy = PixelOrigin.Y.Floor() - Engine.Camera.Top.Floor();
        if (Motion.Finished || sx is < -64 or >= 320 || sy is < -64 or >= 288)
        {
            Kill();
            return;
        }
        Visible = sx is >= -32 and < 288 && sy is >= -16 and < 240;
    }
    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        ContactDamage = Motion.Damaging ? 2 : 0;
        SetCurrentAnimationByName("Original", Motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return Motion?.Burst == true ? new(-5, -8, 10, 8) : new(-5, -4, 10, 8);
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

[XSharp.Serialization.Serializable]
internal sealed class HangedReploidProjectileMotion
{
    internal void Displace(Vector delta) => Origin += delta;

    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity
    {
        get; private set;
    }
    internal bool Burst
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal bool Damaging
    {
        get; private set;
    }
    internal HangedReploidProjectileMotion(Vector origin, Direction facing)
    {
        Origin = origin + (5 * facing.GetHorizontalSignal(), -5);
        Velocity = (facing.GetHorizontalSignal(), 2);
        Set(9);
    }
    internal bool Advance(Direction terrainContact)
    {
        bool impact = false;
        Damaging = !Finished && (!Burst || (Animation.Flags & 128) == 0 && (Animation.Flags & 127) != 0);
        if (!Burst)
        {
            if (terrainContact != Direction.NONE)
            {
                int x = Origin.X.Floor(), y = Origin.Y.Floor();
                Vector fraction = Origin - Origin.RoundToFloor();
                if ((terrainContact & Direction.DOWN) != 0)
                    y = ((y + 4) & ~15) - 1;
                if ((terrainContact & Direction.LEFT) != 0)
                    x = ((x - 2) & ~15) + 18;
                else if ((terrainContact & Direction.RIGHT) != 0)
                    x = ((x + 2) & ~15) - 3;
                Origin = new Vector(x, y) + fraction;
                Burst = true;
                Set(10);
                impact = true;
                Damaging = false; // The transition does not execute D752.
            }
            else
                Origin += Velocity;
        }
        else if ((Animation.Flags & 128) != 0)
            Finished = true;
        var data = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
        return impact;
    }
    private void Set(int selector)
    {
        var data = HangedReploid.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
}
