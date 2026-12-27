using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public abstract class X1AnglergeParticle : SpriteEffect, IX1GravityPoolEffect, IMovieActorState
{
    public int NativeSlot { get; set; }
    public abstract byte StoredGravity { get; }
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected abstract string SheetName { get; }
    protected int elapsed, timer;
    protected bool retiring;
    protected int horizontal, upward;
    public byte Variant { get; set; }

    object IMovieActorState.DescribeMovieActor() => new
    {
        NativeSlot, Variant, elapsed, timer, retiring, horizontal, upward
    };

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = SheetName;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = Animating = false;
        retiring = false;
        elapsed = 0;
    }

    protected abstract int Advance();

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (retiring)
        {
            Kill();
            return;
        }
        SetCurrentAnimationByName("Original", Advance());
        Animating = false;
        Visible = InX1Viewport();
        SetSpeed();
    }

    protected void SetSpeed() => Velocity = (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));

    protected void Integrate()
    {
        SetSpeed();
        Origin += Velocity;
    }
}

/// <summary>Small $20 at $82:F4E0. The two speeds are independent draws.</summary>
public sealed class X1AnglergeSand : X1AnglergeParticle
{
    public const string Sheet = "X1 rising sand";
    public override byte StoredGravity => 4;
    protected override string SheetName => Sheet;

    [Precache]
    internal static void Precache() => X1OceanArt.PrepareNative(Engine, Sheet, 0x39);

    protected override int Advance()
    {
        if (elapsed == 0)
        {
            ReadOnlySpan<int> vx = [96, -64, 128, -128], vy = [128, 80, 160, 192];
            horizontal = vx[(Engine.RNG.NextValue() & 6) / 2];
            upward = vy[(Engine.RNG.NextValue() & 6) / 2];
            timer = 120;
        }
        upward -= StoredGravity;
        Integrate();
        retiring = --timer == 0;
        return ++elapsed / 8 % 6;
    }
}

/// <summary>Small $1B at $82:F196. A timed particle blows away from the
/// body. A nonnegative row accelerates back towards its point of emission.</summary>
public sealed class X1AnglergeBubble : X1AnglergeParticle
{
    public const string Sheet = "X1 Anglerge bubbles";
    public override byte StoredGravity => Variant == 255 ? (byte) 16 : (byte) 0;
    protected override string SheetName => Sheet;
    private int start, distance;

    [Precache]
    internal static void Precache() => X1OceanArt.PrepareNative(Engine, Sheet, 0x1A);

    protected override int Advance()
    {
        bool timed = Variant == 255;
        if (elapsed == 0)
        {
            if (timed)
            {
                ReadOnlySpan<int> vx = [-1024, -1280, -1280, -1312, -1952, -1296, -1840, -1696];
                ReadOnlySpan<int> vy = [-256, -384, -128, -512, 0, 32, 128, 16];
                horizontal = vx[(Engine.RNG.NextValue() & 28) / 4];
                upward = vy[(Engine.RNG.NextValue() & 28) / 4];
                timer = 60;
            }
            else
            {
                ReadOnlySpan<int> dx = [144, 144, 96, 96, 144, 64, 48, 48];
                ReadOnlySpan<int> dy = [48, -48, 40, -40, 0, 0, 16, -16];
                ReadOnlySpan<int> vy = [224, -224, 240, -240, 0, 0, 112, -112];
                int i = Variant / 4;
                distance = dx[i];
                Origin += (-distance, dy[i]);
                start = Origin.X.Floor();
                horizontal = 256;
                upward = vy[i];
            }
            elapsed++;
        }
        else
        {
            retiring = timed ? --timer == 0 : (byte) (Origin.X.Floor() - start) >= distance;
            horizontal += 16;
            upward += StoredGravity;
            Integrate();
            if (timed)
            {
                if (horizontal >= 0) horizontal &= 255;
                if (upward >= 768) upward = 512 + (upward & 255);
            }
            elapsed += timed ? 1 : 2;
        }
        ReadOnlySpan<int> images = [7, 8, 9, 8];
        return images[elapsed / 5 % 4];
    }
}
