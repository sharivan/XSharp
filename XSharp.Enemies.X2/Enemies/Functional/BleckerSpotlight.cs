using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Stage 05 event 55, $29:9975. Sweep and alarm for events 37 and 54.</summary>
internal sealed class BleckerSpotlight : CentipedeAlarmActor, IX2SpotlightColor
{
    private const string SheetName = "X2 Blecker Spotlight";
    protected override string Sheet => SheetName;
    public override byte? OriginalObjectPalette => 6;
    public byte? AlarmRed { get; private set; }

    // $06:D893. Native Y velocity is positive upward.
    private static readonly (Vector Velocity, int Period)[] Routes =
    [
        ((1, 0), 85), ((1, 0), 74), ((1.5, 0), 39), ((1, 0), 67), ((1.5, 0), 40),
        ((1, 0), 58), ((1.5, 0), 45), ((0, -1.5), 32), ((0, -2), 29), ((2, 0), 39)
    ];

    public Vector SweepVelocity { get; set; }
    public int SweepPeriod { get; set; }
    public ushort Route { get; set; }
    public bool Automatic { get; set; }
    private int remaining, recovery;
    private bool raised;

    internal static Sprite Create(BaseEngine engine, ushort source, Vector origin)
    {
        if (source >= Routes.Length && source != 0x80)
            return null!;
        bool automatic = source == 0x80;
        var route = automatic ? default : Routes[source];
        BleckerSpotlight light = engine.Entities.Create<BleckerSpotlight>(new
        {
            Origin = origin,
            Route = source,
            SweepVelocity = route.Velocity,
            SweepPeriod = route.Period,
            Automatic = automatic
        });
        light.Place();
        return light;
    }

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/CentipedeSpotlight.bin";
        if (Engine.AssetExistsForPrecache(path)) Engine.PrecacheObjectBank(path, [SheetName], 20, 1, 0);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-5B");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Velocity = SweepVelocity;
        remaining = SweepPeriod >> 1;
        raised = false;
        recovery = 0;
        AlarmRed = null;
    }

    // The original variable is shared by all receivers, including blocks
    // arriving during recovery. Avoid carrying a static alarm between levels.
    internal static int AlarmCount(BaseEngine engine) =>
        engine.Entities.OfType<BleckerSpotlight>().Count(s => s.Alive && !s.MarkedToRemove && s.raised);

    internal static bool AlarmRaised(BaseEngine engine) =>
        engine.Entities.OfType<BleckerSpotlight>().Any(s => s.Alive && !s.MarkedToRemove && s.raised);

    protected override void OnThink()
    {
        base.OnThink();
        Visible = false;
        AlarmRed = null;
        var player = Engine.Player;
        if (player != null && player.PixelOrigin.X >= 0x1BC0)
        {
            RetireForProximity();
            return;
        }

        if (recovery != 0)
        {
            // $29:9A77..9AA5. Each spotlight owns its recovery clock but
            // the first completion clears the shared alarm for every block.
            if (++recovery == 0x90)
            {
                recovery = 0;
                foreach (var source in Engine.Entities.OfType<BleckerSpotlight>())
                    source.raised = false;
            }
            else if ((recovery & 31) == 1)
                Engine.PlayNativeSound(OriginalGame.X2, 0x7A, "Spotlight alarm",
                    typeof(BleckerSpotlight).FullName, "Overlay-5B");
            AlarmRed = recovery == 0 ? (byte)0 : (byte)((recovery - 16) & 31);
            SubmitLight();
            return;
        }

        if (!Automatic)
            Origin += Velocity;
        if (Automatic || player is { Alive: true } && Touches(PixelOrigin, player.Hitbox) &&
            Engine.World.ForegroundLayout.GetMapFrom(player.PixelOrigin + Consts.WORLD_OFFSET)?.CollisionData
                != CollisionData.UNKNOW0F)
        {
            raised = true;
            recovery = 15;
            AlarmRed = 0;
        }
        else if (--remaining == 0)
        {
            Velocity = -Velocity;
            remaining = SweepPeriod;
        }

        if (!Automatic && Engine.Camera is { } camera &&
            (unchecked((ushort) (Origin.X.Floor() - camera.Left.Floor() + 160)) >= 576 ||
             unchecked((ushort) (Origin.Y.Floor() - camera.Top.Floor() + 160)) >= 544))
            RetireForProximity();
        else
            SubmitLight();
    }

    // $29:9A45 and $29:9AAB use the same parity gate during the sweep
    // and the stationary recovery. The automatic alarm has no image.
    private void SubmitLight()
    {
        if (!Automatic && ((ILogicClockSource.GetTick(this) + Route) & 1) != 0)
            Present(0);
    }

    // $08:D865 returns carry on inclusive overlap with the $06:D88F radii.
    internal static bool Touches(Vector point, Box target) =>
        point.X.Floor() + 16 >= target.Left.Floor() && point.X.Floor() - 16 <= target.Right.Floor() &&
        point.Y.Floor() + 16 >= target.Top.Floor() && point.Y.Floor() - 16 <= target.Bottom.Floor();

    protected override Box GetHitbox() => new(-16, -16, 32, 32);
}
