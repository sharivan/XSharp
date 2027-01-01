using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA projectile 0B, $04:F62B..F767. Both launch paths live for at most 48 updates.</summary>
public sealed class HeadGunnerShot : ContentEnemy, INativeProjectileContact, IX3TaskActor
{
    // $04:F655
    public override bool IgnoresTriadThunderField => true;

    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x0B;
    public override EnemyDefinition Definition => IsCustom ? HeadGunnerCustomer.Data : HeadGunner.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => FlightTicks;
    public int FlightTicks { get; private set; }
    public bool IsCustom { get; private set; }
    public bool Reinforced { get; private set; }
    public bool IsBallistic { get; private set; }
    public int AnimationFrame { get; private set; }
    internal ushort SlotAddress { get; set; }
    // $04:F641. Both variants submit in the projectile walk.
    protected override byte? OriginalObjectQueue => Engine?.CurrentGame == OriginalGame.X3
        ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(SlotAddress);
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(SlotAddress);
    X3TaskActor IX3TaskActor.Visit => new(0x0B, (byte)(Reinforced && !IsBallistic && !retiring ? 2 : 0),
        FlightTicks, Stage: (byte)(steered ? 1 : 0));
    private Direction launchDirection;
    private bool steered, retiring, silentRemoval;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    private long initializedFrame;
    protected override bool AutomaticallyRetireOffscreen => SlotAddress == 0;

    [Precache]
    internal static void Precache()
    {
        // Both variants prepare their own sheet before creating shots.
    }

    internal void Configure(bool custom, bool reinforced, bool ballistic, Direction direction)
    {
        IsCustom = custom;
        Reinforced = reinforced;
        IsBallistic = ballistic;
        launchDirection = direction;
        SpriteSheetName = Definition.Key;
        PaletteName = HeadGunnerBase.PaletteFor(reinforced);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = launchDirection;
        Health = ContactDamage = 1;
        FlightTicks = 0;
        initializedFrame = SlotAddress != 0 ? Engine.FrameCounter : -1;
        retiring = silentRemoval = false;
        steered = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ShowPose();
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override Box GetHitbox() => IsBallistic ? new(-4, -4, 8, 8) : new(-8, -4, 16, 8);

    protected override void UpdateController()
    {
        if (retiring)
        {
            // $04:F75B requests the explosion and releases on the same dispatch.
            if (!silentRemoval)
            {
                if (Engine.CurrentGame == OriginalGame.X3)
                    Engine.EmitX3SmallExplosion(PixelOrigin, GetType().FullName);
                else
                    OnExplode();
            }
            Kill();
            return;
        }
        if (Engine.FrameCounter == initializedFrame)
        {
            initializedFrame = -1;
            Visible = false;
            return;
        }
        FlightTicks++;
        if (IsBallistic)
            Velocity += (0, FixedSingle.FromSubpixels(0x5A));
        Origin += Velocity;
        // $04:F6D5 checks submission before terrain, steering or smoke.
        if (SlotAddress != 0 && !X3ProjectileSlots.InDrawWindow(Origin))
        {
            Retire(silent: true);
            return;
        }
        Visible = true;
        if (HitsTerrain())
        {
            Retire();
            return;
        }
        if (!IsBallistic)
        {
            if (Reinforced && FlightTicks >= 10 && Engine.Player is { } player)
                Steer(player.Origin);
            // $04:F72E counts five movement passes even on allocation failure.
            if (FlightTicks % 5 == 0)
                X3MovementTrail.Emit(this, Direction == Direction.RIGHT ? -11 : 10, 0, riseSpeed: 0x50);
        }
        if (OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (retiring || MarkedToRemove) return;
        ShowPose();
        if (FlightTicks >= 48) Retire();
    }

    private void Retire(bool silent = false)
    {
        if (SlotAddress == 0)
        {
            Kill();
            return;
        }
        retiring = true;
        silentRemoval = silent;
        Visible = CheckTouchingEntities = false;
        ContactDamage = 0;
        HitResponse = HitResponse.IGNORE;
    }

    protected override bool OnBreak()
    {
        if (SlotAddress == 0) return base.OnBreak();
        Retire();
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    private bool HitsTerrain()
    {
        // $04:C0F7 sweeps each changed integer coordinate at the center and both corners.
        var before = Origin - Velocity;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int halfWidth = IsBallistic ? 4 : 8;
        if (x != before.X.Floor())
        {
            int edge = x + (Velocity.X < 0 ? -halfWidth : halfWidth);
            if (SolidAt(edge, y) || SolidAt(edge, y - 4) || SolidAt(edge, y + 4))
            {
                // $04:C316 rewrites the integer coordinate only. The next
                // occupant inherits the fraction reached before correction.
                int tile = edge & ~15;
                int corrected = Velocity.X < 0 ? tile + 16 + halfWidth : tile - 1 - halfWidth;
                Origin += (corrected - x, 0);
                return true;
            }
        }
        if (y == before.Y.Floor())
            return false;
        int vertical = y + (Velocity.Y < 0 ? -4 : 4);
        if (!SolidAt(x, vertical) && !SolidAt(x - halfWidth, vertical) && !SolidAt(x + halfWidth, vertical))
            return false;

        // $04:C481 and $04:C5EB correct integer Y without clearing the fraction.
        // $04:F6E5 masks +2B with 07, so ceiling bit 08 alone does not end flight.
        bool rising = Velocity.Y < 0;
        int correctedY = (vertical & ~15) + (rising ? 16 + 4 : -1 - 4);
        Origin += (0, correctedY - y);
        return !rising;
    }

    private static bool SolidAt(int x, int y)
    {
        var map = Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET);
        return map is not null && map.CollisionData.IsSolidBlock();
    }

    // $06:B42C octant lookup and $06:E18E quarter-wave speeds, in native subpixels.
    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    private void Steer(Vector target)
    {
        int angle = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            unchecked((ushort) target.X.Floor()), unchecked((ushort) target.Y.Floor()), static i => Octants[i]);
        if (angle is 0 or 16 || (angle > 16) != (Velocity.X < 0))
            return;

        ReadOnlySpan<int> speeds = [0, 124, 228, 307, 361, 409, 457, 496, 512];
        int distance = System.Math.Abs((angle & 15) - 8);
        int upward = speeds[distance] * (angle is > 8 and < 24 ? -1 : 1);
        if (steered && (upward < 0) != (Velocity.Y > 0))
            return;
        steered = true;
        Velocity = new Vector(Velocity.X, FixedSingle.FromSubpixels(-upward));
    }

    private void ShowPose()
    {
        // $3F:9626/962E omit the three detached pieces between the mortar poses.
        int phase = (FlightTicks / 2) & 3;
        AnimationFrame = IsBallistic ? phase == 0 ? 21 : 25 + phase : 19 + (phase & 1);
        SetCurrentAnimationByName("Original", AnimationFrame);
        Animating = false;
    }

    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player && damage > 0) Retire();
    }
}
