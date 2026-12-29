using XSharp.Enemies.Common.Native;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

public enum AcidPart { Normal, High, Low, Splash, Droplet }
public enum AcidSurface { Wall, Ceiling, Floor }

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3AcidBurstWeapon : X3SpecialWeapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheAcidBurstArt();

    private enum State { Travel, Dissolving, Splash, Hit, SplashContact, Cleanup }
    private State state;
    private NativeSpriteAnimation animation = new();
    private long launched;
    private int age, bounces, vertical;
    private bool emitted;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public AcidPart Part { get; set; }
    public AcidSurface Surface { get; set; }
    public int Droplet { get; set; }
    public bool Charged => Part is AcidPart.High or AcidPart.Low or AcidPart.Splash;
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Charged ? (byte)16 : Part == AcidPart.Droplet ? (byte)24 : (byte)7;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.AcidBurstWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.AcidBurstSheet;
        SetAnimationNames("Original");
    }

    // $06:B893. Vertical input takes priority, including on diagonals.
    internal static (int X, int Y) Launch(bool up, bool down, bool horizontal) =>
        up ? (0, -1280) : down ? (0, 1280) : horizontal ? (512, -640) : (288, -640);

    // $06:B8AD, B8C5, B8DD and B8F5, converted to screen Y. The
    // native code mirrors horizontal speed but adds the literal offsets.
    internal static (Vector Offset, int X, int Y) Fragment(AcidSurface surface, int index)
    {
        int i = 4 * (int)surface + index;
        return i switch
        {
            0 => ((0, -8), 64, -768),
            1 => ((-6, -6), 128, -512),
            2 => ((-10, -4), 256, -384),
            3 => ((-12, 0), 448, -256),
            4 => ((0, 0), 512, 64),
            5 => ((0, 0), 192, 64),
            6 => ((0, 0), -192, 64),
            7 => ((0, 0), -512, 64),
            8 => ((0, 0), 576, -512),
            9 => ((0, 0), 256, -768),
            10 => ((0, 0), -256, -576),
            11 => ((0, 0), -576, -384),
            _ => throw new System.ArgumentOutOfRangeException(nameof(index))
        };
    }

    private void SetSpeed(int x, int y)
    {
        vertical = y;
        Velocity = new(FixedSingle.FromSubpixels(Direction == Direction.RIGHT ? x : -x), FixedSingle.FromSubpixels(y));
    }

    private void SetPose(int selector)
    {
        animation.Set(0x3F836B, selector, Engine.ReadAcidBurst);
        SyncPose();
    }

    private void SyncPose()
    {
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    private int SplashPose => Surface switch { AcidSurface.Wall => 11, AcidSurface.Ceiling => 10, _ => 7 };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        launched = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        state = State.Travel;
        age = 0;
        emitted = false;
        bounces = 5;
        if (Part == AcidPart.Splash)
        {
            state = State.Splash;
            SetPose(SplashPose);
            PublishWeaponRecord(0xB889, (byte)Surface);
            return;
        }
        if (Part == AcidPart.Droplet)
        {
            var drop = Fragment(Surface, Droplet);
            SetSpeed(drop.X, drop.Y);
            Damage = 0;
            SetPose(4);
            PublishWeaponRecord(0xB8A3, null);
            return;
        }

        (Origin, Direction) = PlayerOwner.X3WeaponLaunch(Origin, Direction);
        if (Origin.Y.Floor() >= Engine.CurrentX3WaterReference)
        {
            state = State.Dissolving;
            Visible = false;
            Damage = 0;
            return;
        }
        if (Charged)
        {
            SetSpeed(Part == AcidPart.High ? 192 : 512, Part == AcidPart.High ? -1280 : -768);
            SetPose(12);
            PublishWeaponRecord(0xB875, 0);
            if (Part == AcidPart.High)
                Engine.SpawnAcid(PlayerOwner, Origin.RoundToFloor(), Direction, AcidPart.Low);
        }
        else
        {
            // $01:919C reads the current pad, before movement latency.
            var pad = PlayerOwner.Keys;
            var speed = Launch((pad & Keys.UP) != 0, (pad & Keys.DOWN) != 0, (pad & (Keys.LEFT | Keys.RIGHT)) != 0);
            SetSpeed(speed.X, speed.Y);
            SetPose(2);
            PublishWeaponRecord(0xB87F, null);
        }
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (state != State.Dissolving) SyncPose();
        else Visible = false;
    }

    // $02:D6F8 integrates with the new speed. $01:9200 and $01:956F
    // then clamp only its signed high byte, keeping the fractional byte.
    internal static (int Delta, int Stored) AdvanceVertical(AcidPart part, int speed)
    {
        bool charged = part is AcidPart.High or AcidPart.Low;
        int delta = speed + (charged ? 56 : part == AcidPart.Droplet ? 48 : 32);
        int limit = charged ? 1280 : 1536;
        return (delta, delta <= limit ? delta : limit - ((-delta) & 255));
    }

    private void Travel()
    {
        if (Charged)
        {
            if ((animation.Flags & 128) != 0 && animation.Frame == 0) SetPose(0);
            animation.Advance(0x3F0000, Engine.ReadAcidBurst);
        }
        var step = AdvanceVertical(Part, vertical);
        var displacement = new Vector(Velocity.X, FixedSingle.FromSubpixels(step.Delta));
        vertical = step.Stored;
        Velocity = new(Velocity.X, FixedSingle.FromSubpixels(vertical));
        var layout = Engine.World.ForegroundLayout;
        var requested = Origin + displacement;
        var material = layout.GetMapAtCell(requested.Y.Floor() >> 4, requested.X.Floor() >> 4)?.CollisionData;
        if (Part == AcidPart.Droplet && age <= 10)
        {
            Origin = requested;
            if (age == 10) Damage = GetBaseDamage();
        }
        else if (Part == AcidPart.Droplet && material is CollisionData.WATER or CollisionData.WATER_SURFACE)
        {
            Origin = requested;
            Impact();
            return;
        }
        else if (material == CollisionData.WATER_SURFACE)
        {
            Origin = new(requested.X, (requested.Y.Floor() & ~15) + requested.Y.FracPart);
            if (Charged) Kill();
            Splash(AcidSurface.Floor);
            return;
        }
        else if (Part == AcidPart.Droplet && (Engine.FrameCounter & 1) == 0)
            Origin = requested;
        else
        {
            var contact = X3ProjectileTerrain.ProbeBothAxes(layout, Origin, displacement, GetHitbox(), 5);
            Origin = contact.Position;
            if (contact.Flags != 0)
            {
                if (Part == AcidPart.Droplet) { Impact(); return; }
                var surface = (contact.Flags & 3) != 0 ? AcidSurface.Wall :
                    (contact.Flags & 4) != 0 ? AcidSurface.Floor : AcidSurface.Ceiling;
                Splash(surface);
                return;
            }
        }
        if (!Charged) animation.Advance(0x3F0000, Engine.ReadAcidBurst);
        SyncPose();
    }

    private void Splash(AcidSurface surface)
    {
        if (surface == AcidSurface.Wall) Direction = Direction.Oposite();
        if (Charged)
        {
            if (--bounces == 0) Kill();
            if (surface == AcidSurface.Wall) Velocity = (-Velocity.X, Velocity.Y);
            else SetSpeed(256, surface == AcidSurface.Floor ? -1280 : 1280);
            Engine.SpawnAcid(PlayerOwner, Origin.RoundToFloor(), Direction, AcidPart.Splash, surface);
        }
        else
        {
            state = State.Splash;
            Surface = surface;
            Damage = 0;
            SetPose(SplashPose);
            PublishWeaponRecord(null, (byte)surface);
        }
        Engine.PlayNativeSound(OriginalGame.X3, 0x42, "Acid Burst", GetType().FullName);
    }

    private void Dissolve()
    {
        // $01:935B emits three 0C/22 bubbles at each of five intervals.
        if (age > 60) { Kill(); return; }
        if (age > 20 || age % 4 != 0) return;
        for (int i = 0; i < 3; i++)
        {
            var bubble = Engine.CreateX3SmallEffect<X3FrostBubble>(Origin.RoundToFloor());
            if (bubble == null) break;
            bubble.Origin += ((Engine.RNG.NextValue() & 15) - 8, Engine.RNG.NextValue() & 7);
            bubble.Layer = Layer;
            bubble.RiseVertically = true;
            bubble.Spawn();
        }
    }

    private void AdvanceImpact()
    {
        if (state == State.Splash && !emitted && (animation.Flags & 1) != 0)
        {
            emitted = true;
            if (Part == AcidPart.Normal)
                for (int i = 0; i < 4; i++)
                    if (!Engine.SpawnAcid(PlayerOwner, Origin.RoundToFloor() + Fragment(Surface, i).Offset,
                        Direction, AcidPart.Droplet, Surface, i)) break;
        }
        if ((Engine.FrameCounter & 15) == 0)
        {
            for (int i = 0; i < 3; i++)
            {
                int x = Surface switch
                {
                    AcidSurface.Wall => i == 0 ? 0 : i == 1 ? -6 : -10,
                    AcidSurface.Floor when i == 2 => -4,
                    _ => 8 - i * 4
                };
                int y = Surface == AcidSurface.Wall ? -8 + i * 2 : 0;
                var vapor = Engine.CreateX3SmallEffect<X3HawkVapor>(Origin.RoundToFloor() + (x, y));
                if (vapor == null) break;
                vapor.RiseSpeed = 256 + (Engine.RNG.NextValue() & 255);
                vapor.Layer = Layer;
                vapor.Spawn();
            }
        }
        animation.Advance(0x3F0000, Engine.ReadAcidBurst);
        SyncPose();
        if ((animation.Flags & 128) != 0 && animation.Remaining == 1) FinishImpact();
    }

    private void FinishImpact()
    {
        // $01:92BC..92C7. A lethal response can still be replaced by
        // the enemy sweep between the cleanup request and the release.
        if (Damage <= 0) Kill();
        else
        {
            state = State.Cleanup;
            Visible = false;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == launched || MarkedToRemove) return;
        if (PlayerOwner is not { Alive: true, Dying: false } || !X3WeaponArea.Contains(Origin, Engine.Camera))
        {
            Kill();
            return;
        }
        age++;
        if (state == State.Travel) Travel();
        else if (state == State.Dissolving) Dissolve();
        else if (state == State.Cleanup) Kill();
        else if (state == State.SplashContact) FinishImpact();
        else AdvanceImpact();
    }

    private void Impact()
    {
        state = State.Hit;
        Damage = 0;
        Surface = AcidSurface.Floor;
        SetPose(Part == AcidPart.Droplet ? 5 : 6);
    }

    protected override FixedSingle GetBaseDamage() => Part == AcidPart.Droplet ? 5 : 9;
    protected override Box GetHitbox()
    {
        int radius = Part switch { AcidPart.Normal => 6, AcidPart.Splash => 8, _ => 4 };
        return new((0, 0), (-radius, -radius), (radius, radius));
    }
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool CanHit(Enemy enemy) => Damage > 0 && !MarkedToRemove && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        // $04:CF3D..CF60. A surviving receiver spends this record.
        // A kill changes its routine but leaves +$30 clear even when
        // another record of the same volley is also available.
        bool spent = enemy.Invincible || damage < enemy.Health;
        if (Part == AcidPart.Splash)
        {
            // $01:95FC sends an initialized splash to $01:9270.
            state = State.SplashContact;
            if (spent) Damage = 0;
        }
        else if (Part == AcidPart.Droplet)
        {
            // $01:9453..945D keeps the current flight script on enemy
            // contact. Only terrain ($01:944C) selects the new script.
            state = State.Hit;
            if (spent) Damage = 0;
        }
        else
        {
            Impact();
            if (!spent) Damage = GetBaseDamage();
        }
    }
    public override void Reflect()
    {
        if (Damage == 0) return;
        PlayReflectionSound();
        Impact();
    }
    protected override void DoPhysics() { }
}
