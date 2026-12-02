using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA $2F:F653..F78B: subtype-oriented emitter with a script-controlled shot and 60-tick recovery.
/// The projectile adapter follows $2F:F797..F845, including its four-contact lifetime.</summary>
public sealed class Refleczer : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Refleczer), new(EnemyMotion.Stationary, EnemyAttack.Aimed, Health: 5, Damage: 2, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    private byte timer;
    private bool preparing;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        if (Subtype > 7)
            throw new ArgumentOutOfRangeException(nameof(Subtype), "Refleczer native variants are 0..7.");
        timer = 1;
        preparing = false;
        Direction = (Subtype & 1) != 0 ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = (Subtype & 2) != 0;
        SetOriginalAnimation((Subtype >> 2) + 10);
    }
    protected override void ThinkOriginalControl()
    {
        if (!preparing)
        {
            if (--timer == 0)
            {
                SetOriginalAnimation((Subtype >> 2) + 2);
                preparing = true;
            }
            return;
        }
        AdvanceOriginalAnimation();
        if ((OriginalAnimation.Flags & 128) == 0)
            return;
        if (Engine.Entities.Count < Consts.MAX_ENTITIES - 8)
        {
            var data = Definition.Art.OriginalAnimation;
            int index = Subtype * 4, vector = data.Read(0x06D583 + Subtype, true);
            short rawX = (short) data.Read(0x06F324 + vector, false), rawY = (short) data.Read(0x06F326 + vector, false);
            RefleczerBeam beam = Engine.Entities.Create<RefleczerBeam>();
            beam.Origin = Origin + ((short) data.Read(0x06D563 + index, false), (short) data.Read(0x06D565 + index, false));
            beam.NativeVelocityX = (short) (rawX + (rawX >> 1));
            beam.NativeVelocityY = (short) (rawY + (rawY >> 1));
            beam.Facing = Direction;
            beam.Flipped = UpsideDown;
            beam.Spawn();
        }
        PlayNativeSound(0x2F, "Refleczer beam shot"); // $2FF6FF, even if allocation fails.
        timer = 60;
        preparing = false;
        SetOriginalAnimation((Subtype >> 2) + 10);
    }
}

internal sealed class RefleczerBeam : OriginalAnimatedEnemy
{
    public RefleczerBeam()
    {
    }
    public override EnemyDefinition Definition => Refleczer.Data;
    public short NativeVelocityX
    {
        get; set;
    }
    public short NativeVelocityY
    {
        get; set;
    }
    public Direction Facing
    {
        get; set;
    }
    public bool Flipped
    {
        get; set;
    }
    private bool active;
    private byte contacts;
    [Precache]
    internal static void Precache()
    {
    } // Shares the emitter's precached resources.
    protected override void InitializeOriginalControl()
    {
        active = false;
        contacts = 0;
        Health = 1;
        ContactDamage = 0;
        Invincible = true;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        Direction = Facing;
        UpsideDown = Flipped;
        SetOriginalAnimation(5);
    }
    protected override void ThinkOriginalControl()
    {
        if (!active)
        {
            AdvanceOriginalAnimation();
            if ((OriginalAnimation.Flags & 128) != 0)
            {
                active = true;
                ContactDamage = 1;
                SetOriginalAnimation(4);
            }
            return;
        }
        short x = NativeVelocityX, y = NativeVelocityY;
        MoveOriginal(x, y);
        bool vertical = y > 0 && BlockedUp || y < 0 && Landed;
        bool horizontal = x < 0 && BlockedLeft || x > 0 && BlockedRight;
        if (!vertical && !horizontal)
            return;
        if (++contacts == 4)
        {
            Kill();
            return;
        }
        if (vertical)
            NativeVelocityY = (short) -y;
        else
            NativeVelocityX = (short) -x;
        // X2 USA $2F:F83F..F845: the fourth contact removes the beam before this cue.
        PlayNativeSound(0x2E, "Refleczer beam reflection");
        // The original's short-lived trail objects are presentation helpers, tracked separately from beam control.
    }
    protected override Box GetHitbox()
    {
        return new(-2, -2, 4, 4);
    }

    protected override Box GetCollisionBox()
    {
        return GetHitbox();
    }
}
