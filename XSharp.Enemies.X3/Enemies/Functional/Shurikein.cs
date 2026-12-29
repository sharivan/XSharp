using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Blast Hornet's projected enemy. $3C:BECE..C435 and $06:CDE3..CE04.</summary>
public sealed class Shurikein : ProjectionActor, IX3WeaponTarget, ISceneOverlayEntity
{
    internal enum Phase
    {
        Ground, Sound, Initialize, Expand, Align, Hold, StartSpin, Spin, StartRoll, Roll, Jump,
        Slow, Accelerate, Left, Up, Right, Down, Realign, Tilt, TakeOff, Bounce, UntilFlat, Defeat
    }

    internal static readonly Cx4Wireframe Surface = new(typeof(Shurikein).Assembly,
        "Objects/X3/ShurikeinGeometry.bin", 48, 28);
    internal EntityReference<Genjibo> Projector { get; set; }
    internal Phase Action { get; private set; }
    internal int ScaleFactor { get; private set; }
    internal byte Angle { get; private set; }
    internal byte Yaw { get; private set; }
    internal int Flash { get; private set; }
    internal int Timer { get; private set; }
    internal int Reflections { get; private set; }
    private int turns, spin, tilt, hop, lastHP;
    private Vector room;
    private bool hitMarker, recovering;
    private static ReadOnlySpan<int> Launch => [3, 4, 5, 6, 5, 4, 3, 2];

    public override bool InitializeInCurrentUpdate => true;
    protected override bool UsesSingleHitFlash => false;
    // $3C:C1F4 sets +$2F for the damage jump. The floor probe clears it on landing.
    public override bool IgnoresTriadThunderField => Action == Phase.Jump;
    bool IX3WeaponTarget.ActiveForTargeting => CheckTouchingEntities;
    bool IX3WeaponTarget.Submitted => Visible;
    public override OriginalGame SoundGame => OriginalGame.X3;

    [Precache]
    internal static void Precache()
    {
        _ = Surface;
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    protected override Box GetHitbox() => new(-24, -24, 48, 48);
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Respawnable = false;
        Action = Phase.Ground;
        Angle = Yaw = 0;
        Timer = ScaleFactor = Flash = Reflections = turns = spin = tilt = hop = 0;
        hitMarker = recovering = false;
        ContactDamage = 3;
        Health = lastHP = 18;
        room = Engine.Camera.LeftTop.RoundToFloor();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // TryLockSceneInput requires a live owner. The parent retains both
        // locks until the allocation actually joins the enemy list.
        if (Projector?.Target is { } parent) ContinueProjection(parent);
        Projector = null;
    }

    // The high BG3 page covers OBJ2, including the projector beam, X and
    // the terminal explosions. There is no OBJ submission for this slot.
    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (Visible && ScaleFactor > 0 && Surface.Available)
            Surface.Render(Engine, FadingControl, Origin, 0, Yaw, Angle, ScaleFactor, (Flash & 2) != 0, usePivot: false);
    }

    protected override void OnThink()
    {
        base.OnThink();
        switch (Action)
        {
            case Phase.Ground:
                if (Engine.Player is { Landed: false }) return;
                Origin -= (0, 8);
                PlayNativeSound(0xA2, "Projection");
                Timer = 60;
                Action = Phase.Sound;
                return;
            case Phase.Sound:
                if (--Timer != 0) return;
                PlayNativeSound(0xA4, "Projection complete");
                Action = Phase.Initialize;
                return;
            case Phase.Initialize:
                Action = Phase.Expand;
                Visible = CheckTouchingEntities = true;
                HitResponse = HitResponse.ACCEPT;
                return;
            case Phase.Defeat:
                // $3C:C344 alternates BG3 on the physical clock. Effects
                // keep using the logic counter even on the final update.
                Visible = ((Engine.Player?.X3TaskCounter ?? (byte)Engine.FrameCounter) & 2) == 0;
                EmitX3DestructionBurst(-16, 32, 7);
                if (--Timer == 0)
                {
                    Visible = false;
                    ReleaseRoom();
                    Kill();
                }
                return;
        }

        AdvanceMotion();
        // $04:CB76 strips the previous +$27 high bit after the motion
        // pass. $04:CF44 sets it again even for a zero damage debit.
        hitMarker = false;
        CheckFirstX3Weapon();
        if (Action == Phase.Defeat) return;
        X3EnemyContact.CheckPlayer(this, Hitbox);
        if (Flash > 0) Flash--;
        else recovering = false;
    }

    private void AdvanceMotion()
    {
        switch (Action)
        {
            case Phase.Expand:
                Angle = (byte)((Angle + 3) & 127);
                if (++ScaleFactor == 48) Action = Phase.Align;
                return;
            case Phase.Align:
                Angle += 3;
                if (Angle < 128) return;
                Angle = 0;
                Timer = 120;
                Action = Phase.Hold;
                return;
            case Phase.Hold:
                if (--Timer != 0) return;
                ReleasePlayer();
                Action = Phase.StartSpin;
                return;
            case Phase.StartSpin:
                spin = 1;
                turns = 3;
                Timer = 20;
                Action = Phase.Spin;
                return;
            case Phase.Spin:
                if (--Timer == 0)
                {
                    spin++;
                    Timer = 20;
                    if (--turns == 0) Action = Phase.StartRoll;
                }
                break;
            case Phase.StartRoll:
                Velocity = (-4, 0);
                lastHP = Health.Floor();
                Action = Phase.Roll;
                goto case Phase.Roll;
            case Phase.Roll:
                var ground = MoveOnTerrain();
                if ((hitMarker || lastHP != Health.Floor()) && ground)
                {
                    Velocity = (Velocity.X, -6);
                    Action = Phase.Jump;
                }
                else if (Reflections == 8)
                {
                    Reflections = 0;
                    Action = Phase.Slow;
                }
                lastHP = Health.Floor();
                break;
            case Phase.Jump:
                if (MoveOnTerrain())
                {
                    Velocity = (Velocity.X, 0);
                    Action = Phase.Roll;
                }
                break;
            case Phase.Slow:
                if (Ramp(ref spin, 1))
                {
                    Timer = 20;
                    Action = Phase.Accelerate;
                }
                break;
            case Phase.Accelerate:
                if (Ramp(ref spin, 8)) Action = Phase.Left;
                break;
            case Phase.Left:
                Origin -= (3, 0);
                if (Origin.X <= room.X + 44)
                {
                    Origin = (room.X + 44, Origin.Y);
                    Action = Phase.Up;
                }
                break;
            case Phase.Up:
                Origin -= (0, 3);
                if (Origin.Y <= room.Y + 44)
                {
                    Origin = (Origin.X, room.Y + 44);
                    Action = Phase.Right;
                }
                break;
            case Phase.Right:
                Origin += (3, 0);
                if (Origin.X > room.X + 216)
                {
                    Origin = (room.X + 216, Origin.Y);
                    Action = Phase.Down;
                }
                break;
            case Phase.Down:
                Origin += (0, 3);
                if (Origin.Y > room.Y + 152)
                {
                    Origin = (Origin.X, room.Y + 152);
                    Action = Phase.Realign;
                }
                break;
            case Phase.Realign:
                if (Ramp(ref spin, 1) && (Angle & 31) == 0)
                {
                    if (Health >= 9) Action = Phase.StartSpin;
                    else
                    {
                        Angle = 0;
                        Action = Phase.Tilt;
                        Timer = 20;
                        return;
                    }
                }
                break;
            case Phase.Tilt:
                // Both branches reach $C2BE, including the 19 visits
                // between each speed change.
                if (--Timer == 0)
                {
                    Timer = 20;
                    if (++tilt == 8)
                    {
                        hop = 0;
                        Velocity = (-2, 0);
                        Action = Phase.TakeOff;
                    }
                }
                Yaw = unchecked((byte)(Yaw + tilt));
                return;
            case Phase.TakeOff:
                Velocity = (Velocity.X, -Launch[hop]);
                Action = Phase.Bounce;
                goto case Phase.Bounce;
            case Phase.Bounce:
                if (MoveOnTerrain()) EndHop();
                Yaw = unchecked((byte)(Yaw + tilt));
                return;
            case Phase.UntilFlat:
                if (Ramp(ref tilt, 1) && (Yaw & 63) == 0)
                {
                    Action = Phase.StartSpin;
                    Yaw = 0;
                }
                else Yaw = unchecked((byte)(Yaw + tilt));
                return;
        }
        Angle = unchecked((byte)(Angle + spin));
    }

    // $C0C5, $C0F1, $C245, $C30F test zero before decrement, unlike the
    // initial spin-up, which consumes the last count on the same visit.
    private bool Ramp(ref int speed, int target)
    {
        if (Timer > 0)
        {
            Timer--;
            return false;
        }
        if (speed == target) return true;
        speed += System.Math.Sign(target - speed);
        Timer = 20;
        return false;
    }

    private void EndHop() => Action = ++hop == 8 ? Phase.UntilFlat : Phase.TakeOff;

    private bool MoveOnTerrain()
    {
        bool jumping = Action != Phase.Roll;
        if (jumping) Velocity += (0, FixedSingle.FromSubpixels(64));
        var result = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout, Origin, Velocity,
            GetCollisionBox(), 4, Action == Phase.Jump ? 0 : 4);
        Origin = result.Position;
        bool landed = (result.Flags & 4) != 0;
        if ((result.Flags & 3) != 0 && !(jumping && landed))
        {
            Reflections++;
            spin = -spin;
            Velocity = (-Velocity.X, Velocity.Y);
        }
        return landed;
    }

    // $06:E82F, receiver $18. $3C:C404 uses receiver $01 while flashing.
    private static ReadOnlySpan<byte> DamageTable =>
    [
        1, 1, 16, 2, 8, 4, 1, 3, 128, 128, 1, 1, 0, 1, 128, 128, 5, 1, 2,
        1, 2, 0, 1, 128, 2, 2, 3, 128, 1, 2, 128, 3, 2, 1, 2, 1, 1, 0
    ];

    private int Reaction(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true,
            WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column } && column < DamageTable.Length
            ? recovering ? column == 4 ? 0x80 : 0 : DamageTable[column] : -1;

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        Reaction(attacker, damage) switch
        {
            -1 => base.GetWeaponDamage(attacker, damage),
            0x80 => 0,
            var amount => amount
        };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!CheckTouchingEntities) return false;
        int reaction = Reaction(attacker, damage);
        if (reaction == 0x80 && attacker is Weapon weapon)
        {
            weapon.ReflectionSoundGame = OriginalGame.X3;
            weapon.Reflect();
        }
        hitMarker |= reaction is >= 0 and < 0x80;
        if (!recovering && reaction is not (0 or 0x80)) return base.OnTakeDamage(attacker, ref damage);
        damage = 0;
        return false;
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        if (Health > 0)
        {
            recovering = true;
            Flash = 60;
            return;
        }
        Action = Phase.Defeat;
        Flash = 0;
        Timer = 240;
        ReleasePlayer();
        CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
    }

    protected override bool OnBreak() => Action != Phase.Defeat && base.OnBreak();
}
