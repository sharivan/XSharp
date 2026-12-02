using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X2;

/// <summary>X2 USA $29:B7F6..BA32. Original subtype routes and launch vectors,
/// boarding-triggered direction changes and the eight-tick down/up response.</summary>
public sealed class LiftPlatform : OriginalObjectSprite
{
    public static OriginalObjectDefinition Data { get; } = new(typeof(LiftPlatform));
    public override OriginalObjectDefinition Definition => Data;
    private static readonly RouteData Route = LoadRoute();
    private byte mode, timer, routeIndex, kind;
    private bool hadRider, initializedContact;
    private short vx, vy;
    private EntityReference<LiftPlatformThruster>[] thrusters = new EntityReference<LiftPlatformThruster>[3];
    private bool helperCapacityWarning;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override void Place(bool respawnable = true, Direction spawnOnlyOnDirection = Direction.BOTH)
    {
        SpawnOnCameraColumn = true;
        base.Place(respawnable, spawnOnlyOnDirection);
    }
    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
        BaseEngine.Engine.CallPrecacheAction<LiftPlatformThruster>();
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Subtype >= Route.Routes.Length)
            throw new ArgumentOutOfRangeException(nameof(Subtype), "Native Lift Platform variants are 0..4.");
        mode = timer = routeIndex = 0;
        kind = 1;
        vx = vy = 0;
        hadRider = initializedContact = false;
        CollisionData = CollisionData.SOLID;
        CheckCollisionWithWorld = true;
        // The original allocates all three stage effects before admitting the platform.
        if (Engine.Entities.Count > Consts.MAX_ENTITIES - 3)
        {
            if (!helperCapacityWarning)
                Engine.LogWarning("Lift Platform could not allocate its three thrusters.", GetType().FullName);
            helperCapacityWarning = true;
            RetireForProximity();
            return;
        }
        helperCapacityWarning = false;
        for (int index = 0; index < thrusters.Length; index++)
        {
            LiftPlatformThruster helper = Engine.Entities.Create<LiftPlatformThruster>(new
            {
                Owner = this,
                Side = index,
                Origin
            });
            thrusters[index] = Engine.Entities.GetReferenceTo(helper);
            helper.Spawn();
        }
        SelectFrame(false);
    }
    protected override void OnThink()
    {
        base.OnThink();
        //29:B8AA calls00:D813 before movement. Unsigned word comparisons
        // admit [-64,320) x [-64,288) relative to the native camera corner.
        if (KillOnOffscreen &&
            (unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 64)) >= 384 ||
             unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64)) >= 352))
        {
            RetireForProximity();
            return;
        }
        bool rider = HasRider();
        switch (mode)
        {
            case 0:
                kind = (byte) Route.Routes[Subtype][routeIndex];
                var step = Route.Steps[kind - 1];
                vx = step.VelocityX;
                vy = step.VelocityY;
                for (int index = 0; index < thrusters.Length; index++)
                    thrusters[index]?.Target?.Request(step.Thrusters[index].Selector, step.Thrusters[index].Visible);
                mode = 2;
                break;
            case 2:
                Move();
                if (initializedContact && rider && !hadRider)
                {
                    vx = 0;
                    vy = -0x140;
                    timer = 8;
                    mode = 4;
                    routeIndex = (byte) ((routeIndex + 1) % Route.Routes[Subtype].Length);
                    kind = (byte) Route.Routes[Subtype][routeIndex];
                }
                break;
            case 4:
                Move();
                if (--timer == 0)
                {
                    vy = 0x140;
                    timer = 8;
                    mode = kind == 3 ? (byte) 0 : (byte) 6;
                }
                break;
            case 6:
                Move();
                if (--timer == 0)
                    mode = 0;
                break;
        }
        if (rider && (Engine.FrameCounter & 3) == 0)
            Engine.PlayNativeSound(XSharp.Engine.Content.OriginalGame.X2, 0x0B, "Lift Platform rider movement", GetType().FullName); // $29B8DA.
        SelectFrame(rider);
        hadRider = rider;
        initializedContact = true;
    }
    private void Move()
    {
        Velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        base.DoPhysics();
        if (BlockedLeft || BlockedRight)
            vx = 0;
        if (BlockedUp || Landed)
            vy = 0;
    }
    protected override void DoPhysics()
    {
    } // Movement is ordered by the original state routine above.
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp)
    {
        return Velocity;
    }

    protected override void OnDeath()
    {
        foreach (var helper in thrusters)
            helper?.Target?.Kill();
        base.OnDeath();
    }
    private bool HasRider()
    {
        if (Engine.Player is not { Alive: true } player || player.Dying || player.Velocity.Y < 0)
            return false;
        var hitbox = player.Hitbox;
        return hitbox.Right > Origin.X - 18 && hitbox.Left < Origin.X + 18 && (hitbox.Bottom - (Origin.Y - 10)).Abs <= 1;
    }
    private void SelectFrame(bool rider)
    {
        var step = Route.Steps[kind - 1];
        // The extracted horizontal frame points right without a global flip.
        // Native $29:BA07..BA0E copies flag40 directly into OBJ X mirroring.
        Direction = (step.Flags & 64) != 0 ? Direction.LEFT : Direction.RIGHT;
        UpsideDown = (step.Flags & 128) != 0;
        SetCurrentAnimationByName("Original", rider ? step.RiderFrame : step.IdleFrame);
        Animating = false;
    }
    private static RouteData LoadRoute()
    {
        using var stream = typeof(LiftPlatform).Assembly.GetManifestResourceStream("XSharp.Objects.X2.Assets.Objects.LiftPlatform.control.json")
            ?? throw new InvalidDataException("Missing original platform route.");
        var data = JsonSerializer.Deserialize<RouteData>(stream) ?? throw new InvalidDataException("Missing platform control metadata.");
        if (data.RomSha1 != Data.Art.RomSha1 || data.Steps.Length != 4 || data.Routes.Length != 5 ||
            data.Routes.Any(r => r.Length == 0 || r.Any(v => v is < 1 or > 4)) ||
            data.Steps.Any(step => step.Thrusters.Length != 3 || step.Thrusters.Any(t => t.Selector is < 0 or > 3)))
            throw new InvalidDataException("Invalid original platform route.");
        return data;
    }
    private sealed class RouteData
    {
        public RouteData()
        {
        }
        public string RomSha1
        {
            get; set;
        }
        public int[][] Routes { get; set; } = [];
        public RouteStep[] Steps { get; set; } = [];
    }
    private sealed class RouteStep
    {
        public RouteStep()
        {
        }
        public short VelocityX
        {
            get; set;
        }
        public short VelocityY
        {
            get; set;
        }
        public int Flags
        {
            get; set;
        }
        public int IdleFrame
        {
            get; set;
        }
        public int RiderFrame
        {
            get; set;
        }
        public ThrusterRequest[] Thrusters { get; set; } = [];
    }
    private sealed record ThrusterRequest(int Selector, bool Visible);
}
