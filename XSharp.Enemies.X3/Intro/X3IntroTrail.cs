using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Enemies.X3.X3IntroControl.Phase;

namespace XSharp.Enemies.X3;

/// <summary>Stage 00 small effect $10. Its first visit initializes the pose.
/// The stationary $0502 explosions use the existing shared effect.</summary>
internal sealed class X3IntroTrail : SpriteEffect
{
    internal const string Sheet = "X3.Opening.Trail";

    private static ReadOnlySpan<byte> Selectors => [0, 1, 2, 3, 4, 1, 2, 3, 4, 0, 2, 3, 4, 1, 2, 0];
    private static ReadOnlySpan<byte> Queues => [4, 8, 0, 4, 8];
    private static ReadOnlySpan<int> Steps => [8, 6, -18, -8, -6];
    private byte selector;

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;
    protected override byte? OriginalObjectQueue => Queues[selector];

    internal static void Emit(X3IntroControl flight, Phase before, byte task, int left, int top)
    {
        // $04:97C6 runs on the player pass, after the seed change but
        // before the camera scroll. The two waits omit this tail.
        if (before is Phase.Start or Phase.LaunchPlanes or Phase.ChangeBank or
            >= Phase.LaunchCarrier and <= Phase.Shoot)
        {
            if ((task & 7) == 0) TryLaunch(left, top);
            if ((Engine.RNG.NextValue() & 0x17) == 0) Sound(0x23);
        }

        // $07:BBFF sees the updated position. $0D18 precedes $0D98 on
        // the overlapping visits, even if both request an explosion.
        for (int i = flight.Planes.Length - 1; i >= 0; i--)
        {
            var plane = flight.Planes[i];
            if (!plane.Active || plane.Speed.Y <= 0) continue;
            if (i is 1 or 2) Burst(flight.Frame, plane.Origin, -15, -15, 31, 31);
            else Burst(flight.Frame, plane.Origin, -31, -31, 63, 63);
        }
        if (flight.CarrierPresent && flight.CarrierSpeed.Y > 0)
            Burst(flight.Frame, flight.Carrier, -63, 0, 127, 47);
    }

    private static void Sound(byte command) =>
        Engine.PlayNativeSound(OriginalGame.X3, command, "Opening aircraft explosion", nameof(X3IntroScene));

    // $07:FD20, $06:D0D4 and $06:D0E8. The second draw requires a free slot.
    private static void TryLaunch(int left, int top)
    {
        byte selected = Selectors[Engine.RNG.NextValue() & 15];
        var origin = selected < 2 ? new Vector(left - 128, top - 16) : new Vector(left + 128, top + 224);
        var effect = Engine.CreateX3SmallEffect<X3IntroTrail>(origin);
        if (effect == null) return;
        effect.selector = selected;
        effect.Origin += (Engine.RNG.NextValue() & 255, 0);
        effect.Spawn();
    }

    // $04:D6FB consumes both coordinate draws even when allocation fails.
    private static void Burst(int clock, Vector position, int dx, int dy, int maskX, int maskY)
    {
        if ((clock & 15) == 0) Sound((byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26));
        if ((clock & 3) != 0) return;
        dx += Engine.RNG.NextValue() & maskX;
        dy += Engine.RNG.NextValue() & maskY;
        Engine.EmitX3SmallExplosion(position.RoundToFloor() + (dx, dy));
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = Sheet;
    }

    protected override void OnCreateResources()
    {
        if (!ResourcesCreated && SpriteSheet?.GetFrameSequence("Original") != null)
            SetAnimationNames("Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        MirrorAnimationFromDirection = KillOnOffscreen = Animating = Visible = false;
        Layer = 0;
        int step = Steps[selector];
        Velocity = (step, step);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SetCurrentAnimationByName("Original", selector);
    }

    protected override void OnThink()
    {
        base.OnThink();
        // $02:F414 applies the larger margin before moving. $02:D636
        // can withhold a submission while the particle remains active.
        var camera = Engine.WorldCameraLeftTop;
        if (!Inside(camera, 64))
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Origin + Velocity);
        Visible = Inside(camera, 32);
    }

    private bool Inside(Vector camera, int margin) =>
        unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + margin)) < 256 + 2 * margin &&
        unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + margin)) < 224 + 2 * margin;
}
