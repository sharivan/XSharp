using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum QuartzFlight { Sweep, Fire, Hold, Travel, Stop, Wait, Fall }

/// <summary>$29:8FC3. The linked enemy aims from a future waypoint,
/// crosses the room and emits a delayed shot on the last movement.</summary>
internal sealed class QuartzSatellite : X2RoomEnemy
{
    private static readonly byte[] Intervals =
        [3, 2, 2, 2, 2, 1, 1, 1, 2, 3, 3, 3, 3, 3, 3, 3, 4, 4, 5, 5, 5, 5, 4, 3, 2, 1];
    private static readonly byte[] Poses = [15, 16, 17, 18, 19, 18, 17, 16, 15, 14, 13, 12, 11, 12, 13, 14];
    protected override string Sheet => MagnaQuartz.SheetName;
    private QuartzAnimation pose = new();
    private int timer, segment;
    internal int Heading { get; private set; }
    internal byte Signal { get; set; }
    internal QuartzFlight Phase { get; private set; }
    internal Vector Waypoint { get; private set; }

    [Precache]
    internal static void Precache() { }

    [XSharp.Serialization.NamedSnapshotOnly] private bool initializeOnAllocation;
    public override bool InitializeInCurrentUpdate => initializeOnAllocation;

    internal void Launch(MagnaQuartz owner)
    {
        Origin = owner.PixelOrigin;
        ReserveLinked();
        // $00:D1C1 visits a higher enemy slot later in the same pass.
        // A recycled slot below the crystal waits until the following pass.
        initializeOnAllocation = ControllerPriority > owner.ControllerPriority;
        Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Phase = QuartzFlight.Sweep;
        ContactDamage = 2;
        Health = 127;
        HitResponse = HitResponse.REFLECT;
        CheckTouchingEntities = true;
        Heading = 4;
        timer = segment = Signal = 0;
        if (Engine.GetPaletteByName(Sheet) != null) PaletteName = Sheet;
        Orient();
        Velocity = VelocityForDirection(Heading);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!initializeOnAllocation) return;
        // Late spawns initialize without a controller update. $29:900C
        // moves and submits the first pose, still ineligible for reflection.
        AdvanceSweep();
        ShowPose(pose.Frame);
    }

    public override bool OwnsWeaponCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;
    protected override Box GetHitbox() => new(-5, -6, 12, 12);

    private void Orient()
    {
        int index = Heading >> 1;
        Direction = index is <= 4 or >= 13 ? Direction.RIGHT : Direction.LEFT;
        pose.Set(Poses[index]);
    }

    // $29:9298 and CA32 negate the second output. Screen Y grows down.
    internal static Vector VelocityForDirection(int heading)
    {
        Vector value = X2Cx4Geometry.Velocity(heading * 16, 0x400);
        return (value.X, -value.Y);
    }

    private void AdvanceSweep()
    {
        if (timer == 0)
        {
            if (segment == Intervals.Length)
            {
                Phase = QuartzFlight.Fire;
                return;
            }
            timer = Intervals[segment++];
            Heading = (Heading - 1) & 31;
        }
        timer--;
        // The old vector is integrated before the new angle is projected.
        Origin += Velocity;
        Orient();
        Velocity = VelocityForDirection(Heading);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Phase is QuartzFlight.Stop or QuartzFlight.Wait or QuartzFlight.Fall)
        {
            Shutdown();
            return;
        }
        switch (Phase)
        {
            case QuartzFlight.Sweep:
                AdvanceSweep();
                break;
            case QuartzFlight.Fire:
                timer = 1;
                goto case QuartzFlight.Travel;
            case QuartzFlight.Travel:
                Origin += Velocity;
                if ((Dispatcher.CurrentLogicCounter & 1) != 0) QuartzTrail.Emit(this, pose.Frame, false);
                if (--timer == 0)
                {
                    QuartzShot.Fire(this);
                    timer = 48;
                    Phase = QuartzFlight.Hold;
                }
                break;
            case QuartzFlight.Hold:
                if (--timer == 0) ChooseWaypoint();
                break;
        }
        // $29:900C tests after movement. A newly allocated satellite
        // has no previous submission and cannot intercept a shot yet.
        if (Visible && Signal == 0)
            SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);
        if (Signal != 0) Phase = QuartzFlight.Stop;
        ShowPose(pose.Frame);
    }

    private void ChooseWaypoint()
    {
        int x = Engine.Camera.Left.Floor() + 16 + ((Engine.RNG.NextValue() & 255) * 160 >> 8);
        int y = Engine.Camera.Top.Floor() + 16 + ((Engine.RNG.NextValue() & 255) * 96 >> 8);
        Waypoint = (x, y);
        var aim = Engine.Player.PixelOrigin - Waypoint;
        Heading = (X2Cx4Geometry.Heading(aim.X.Floor(), aim.Y.Floor()) & 511) >> 4;
        Orient();
        var delta = Waypoint - PixelOrigin;
        int dx = delta.X.Floor(), dy = delta.Y.Floor();
        double distance = System.Math.Sqrt(dx * dx + dy * dy);
        Velocity = distance == 0 ? Vector.NULL_VECTOR :
            (FixedSingle.FromSubpixels((int)(dx * 1024 / distance)), FixedSingle.FromSubpixels((int)(dy * 1024 / distance)));
        timer = (int)distance >> 2;
        if (timer == 0) timer = 16;
        Phase = QuartzFlight.Travel;
    }

    private void Shutdown()
    {
        if (Phase == QuartzFlight.Stop)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            CheckTouchingEntities = false;
            Velocity = Vector.NULL_VECTOR;
            Phase = QuartzFlight.Wait;
        }
        if (Phase == QuartzFlight.Wait)
        {
            if (Signal == 2) Phase = QuartzFlight.Fall;
        }
        else
        {
            Velocity += (0, FixedSingle.FromSubpixels(32));
            Origin += Velocity;
            var feet = PixelOrigin + (0, 6) + Consts.WORLD_OFFSET;
            if (Engine.World.ForegroundLayout.GetMapFrom(feet)?.CollisionData == CollisionData.SOLID)
            {
                Dispatcher.SpawnExplosion(PixelOrigin);
                Kill();
                return;
            }
            if (feet.Y >= Engine.World.ForegroundLayout.Height)
            {
                Kill();
                return;
            }
        }
        ShowPose(pose.Frame);
        Visible &= (Dispatcher.CurrentLogicCounter & 1) != 0;
    }
}
