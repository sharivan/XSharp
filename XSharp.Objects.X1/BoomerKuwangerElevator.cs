using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>X1 USA $87:ADD8..AF5C. Stage elevator formerly represented by the empty
/// core BKElevator class. Native floor pivot, boarding delay and altitude-dependent speed.</summary>
public sealed class BoomerKuwangerElevator : OriginalObjectSprite, IMovieActorState, IPlayerSolidContactSource, ICameraShakeSource, IX1KuwangerGraphicsController
{
    void IX1KuwangerGraphicsController.Measure(ref X1KuwangerGraphicsWork work, int screenX, int screenY) =>
        work.Elevator(screenX, screenY);

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase, delay, motorDelay, motorInterval,
        step = phase switch
        {
            3 => motorInterval == 64 ? 2 : 4,
            4 when arrivalCuePlayed => 1,
            _ => 0
        },
        supported = UsesLateContact ? (bool?)supported : null
    };

    public static OriginalObjectDefinition Data { get; } = new(typeof(BoomerKuwangerElevator));
    public override OriginalObjectDefinition Definition => Data;
    public Vector RouteOrigin { get; set; } = (0x580, 0x1180);
    public FixedSingle DestinationY { get; set; } = 0xACF;
    private byte phase, delay;
    private byte motorDelay, motorInterval;
    private bool arrivalCuePlayed;
    private bool supported;
    private SteppedShakeControl shake = new();
    public Vector CameraShakeOffset => (0, shake.Offset);
    public bool CameraShakeActive => shake.Active;
    private bool TowerRoute => Engine.CurrentLevelPackage is not { NativeControllersEnabled: false } &&
        RouteOrigin.X.Floor() == 0x580 && RouteOrigin.Y.Floor() == 0x1180;
    private bool UsesLateContact => Engine.UpdatePlayerPhysicsBeforeActors &&
        Engine.Player is { Physics: StrictMegaManXPhysicsProfile } && TowerRoute;

    // The ordinary sprite sweep would end FALL before the elevator dispatch,
    // align the rider to the platform fraction and move both a second time.
    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        supported && UsesLateContact && player == Engine.Player
            ? new(Direction.DOWN) { CarriesUp = Velocity.Y < 0 }
            : default;

    public void AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        if (UsesLateContact && player == Engine.Player)
            solids.Add(this);
    }

    protected override void DoPhysics()
    {
        if (!UsesLateContact)
            base.DoPhysics();
    }

    public bool Arrived => phase == 4;
    [Precache]
    internal static void Precache()
    {
        OriginalObjectDefinition.Precache(Data);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        phase = delay = 0;
        supported = false;
        shake = new();
        Origin = RouteOrigin;
        motorDelay = motorInterval = 64;
        arrivalCuePlayed = false;
        CollisionData = CollisionData.SOLID;
        KillOnOffscreen = false;
        MirrorAnimationFromDirection = false;
        Velocity = Vector.NULL_VECTOR;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Origin = RouteOrigin;
    }
    protected override void OnThink()
    {
        base.OnThink();
        bool late = UsesLateContact;
        if (late && Engine.Camera is { } camera)
        {
            // $82:806E gates the controller with the earlier scroll. The
            // presentation window is wider and does not restart the motor.
            int x = Origin.X.Floor() - camera.Left.Floor();
            int y = Origin.Y.Floor() - camera.Top.Floor();
            if (!X1KuwangerGraphicsWork.DispatchElevator(x, y))
            {
                supported = false;
                AdvanceShake(shake.Offset);
                return;
            }
        }

        int previousPulse = shake.Offset;
        supported = late && HasControllerContact();
        switch (phase)
        {
            case 0:
                if (late ? supported : HasRider())
                {
                    phase = 2;
                    delay = 60;
                    motorDelay = motorInterval = 64;
                    if (TowerRoute)
                    {
                        CloseEntrance();
                        RequestCameraWindow(arrival: false);
                    }
                    Engine.PlayNativeSound(OriginalGame.X1, 0x5E, "Kuwanger elevator boarding", GetType().FullName); // $87:AE31
                }
                break;
            case 2:
                if (--delay == 0)
                    phase = 3;
                break;
            case 3:
                // $87:AE76 enters the first speed lookup on the same visit.
                if (late && motorInterval == 64)
                    shake.Begin(16, 3, 1);
                // $87:AE80 decrements 34 before reloading it from 35. The first pulse
                // takes 64 movement updates; AEDA then sets every subsequent interval to 16.
                if (--motorDelay == 0)
                {
                    motorDelay = motorInterval;
                    Engine.PlayNativeSound(OriginalGame.X1, 0x5F, "Kuwanger elevator motor pulse", GetType().FullName); // $87:AE8A
                }
                // $86:D1A2: 0100,0180,0200,0100,0000 (native upward-positive 8.8).
                int y = Origin.Y.Floor();
                int raw = y >= 0x1040 ? 0x100 : y >= 0xF80 ? 0x180 : y >= 0xC80 ? 0x200 : Origin.Y >= DestinationY ? 0x100 : 0;
                motorInterval = 16;
                if (raw == 0)
                {
                    phase = 4;
                    // $87:AE99 selects settlement without snapping Y yet.
                    if (!late)
                        Origin = (Origin.X, DestinationY);
                    Velocity = Vector.NULL_VECTOR;
                }
                else
                    Velocity = (0, FixedSingle.FromSubpixels(-raw));
                break;
            case 4:
                if (!arrivalCuePlayed)
                {
                    arrivalCuePlayed = true;
                    if (late)
                    {
                        // $87:AEBD replaces only the integer Y, one dispatch
                        // after speed zero. A supported rider receives +1.
                        Origin += (0, DestinationY.Floor() - Origin.Y.Floor());
                        shake.Begin(16, 1, 4);
                    }
                    if (TowerRoute) RequestCameraWindow(arrival: true);
                    Engine.PlayNativeSound(OriginalGame.X1, 0x5D, "Kuwanger elevator arrival", GetType().FullName); // $87:AEB4
                }
                break;
        }
        if (!late)
            return;

        // $87:AF10 first aligns the player's integer anchor to old Y - 32.
        // $82:C70E adds the platform's integer delta. Combining them leaves
        // both fractions and the player's independent velocity untouched.
        if (Velocity != Vector.NULL_VECTOR)
            Origin += Velocity;
        if (supported)
        {
            var player = Engine.Player;
            int delta = Origin.Y.Floor() - 32 - player.Origin.Y.Floor();
            if (delta != 0)
            {
                player.Origin += (0, delta);
                if (delta < 0)
                    player.ResolveX1CarriedCeiling();
            }
        }
        AdvanceShake(previousPulse);
    }

    private void AdvanceShake(int previous)
    {
        shake.Advance();
        if (previous != 0 || shake.Offset != 0)
            Engine.Camera?.CarryVerticalShake(previous, shake.Offset);
    }

    private void CloseEntrance()
    {
        // X1 Rev 1 $87:AE2B calls stage command zero. Its pointer at
        // $84:B953 selects the two vertical strips at $84:C870.
        var layout = Engine.World.ForegroundLayout;
        if (Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentStage != 7 ||
            layout.Width < 0x520 || layout.Height < 0x1160 || layout.GetMapByID(0x375) == null)
            return;

        // Resolve the source IDs against the prepared atlas before writing
        // either column. An edited stage can omit the original tilemap.
        ReadOnlySpan<int> ids = [0x370, 0x372, 0x374, 0xE4, 0x371, 0x373, 0x375, 0xE8];
        var maps = new XSharp.Engine.World.Map[ids.Length];
        try
        {
            for (int i = 0; i < ids.Length; i++)
            {
                maps[i] = Engine.ResolveLevelMap("ForegroundTilemap", ids[i]);
                if (maps[i] == null)
                    return;
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }

        Vector top = Consts.WORLD_OFFSET + (0x500, 0x1120);
        for (int i = 0; i < maps.Length; i++)
            layout.SetMapLocal(top + ((i >> 2) * 16, (i & 3) * 16), maps[i]);
    }

    private void RequestCameraWindow(bool arrival)
    {
        if (Engine.Camera is not { Width: var width, Height: var height } camera ||
            width != 256 || height != 224 || camera.FocusOn != Engine.Player ||
            Engine.Player is not { NoClip: false } player || camera.NoConstraints || Engine.NoCameraConstraints)
            return;

        // $87:AE44..AE5C and $87:AEC2..AED4. Keep the opposite vertical
        // edge and convert the maximum camera origins to world edges.
        var bounds = Engine.CameraConstraintsBox;
        var window = arrival
            ? new Box(bounds.Left, bounds.Top, 0x600 + width - bounds.Left, 0xA00 + height - bounds.Top)
            : new Box(0x500, 0xA00, width, bounds.Bottom - 0xA00);
        // The stage opens the shaft regardless of the order in which
        // contacts are resolved. Only the original camera pans the limits.
        if (player.Physics is StrictMegaManXPhysicsProfile && Engine.CameraFocusScreenBounds == null)
            camera.RequestX1FollowWindow(window, arrival ? 96 : 128);
        else
            Engine.CameraConstraintsBox = window;
    }

    private bool HasControllerContact()
    {
        if (Engine.Player is not { Alive: true, Dying: false, NoClip: false, CheckCollisionWithSolidSprites: true } player ||
            player.Health <= 0)
            return false;

        // $87:AF19..AF45 uses the player anchor, not the dash hitbox or
        // velocity. The limits are $0520 inclusive and $05DF exclusive.
        int x = player.Origin.X.Floor();
        int distance = player.Origin.Y.Floor() - Origin.Y.Floor();
        return x is >= 0x520 and < 0x5DF && distance is >= -32 and <= 45;
    }

    // X1 $87:ADD8 sets only the integer parts of X/Y. Both endpoints
    // retain the saved subpixels. At $87:AEA2 subphase 1 has already
    // emitted the arrival cue and released the rider.
    internal static bool TryImport(BaseEngine engine, SnesObjectPoolController slots, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (engine.CurrentStage != 7 || ram.Length < 0x1228)
            return false;

        ushort address = 0;
        for (ushort slot = 0xE68; slot < 0x1228; slot += 64)
        {
            if (ram[slot] == 0 || ram[slot + 10] != 0x3D) continue;
            if (address != 0) return false;
            address = slot;
        }
        if (address == 0) return false;
        var record = ram.Slice(address, 64);
        bool arrived = record[2] == 4 && record[3] == 1;
        if (record[0] != 1 || record[1] != 2 || (!arrived && (record[2] != 0 || record[3] != 0)) ||
            record[0x2C] != 0 || BinaryPrimitives.ReadInt32LittleEndian(record[0x1A..]) != 0)
            return false;

        var placements = engine.Entities.OfType<BoomerKuwangerElevator>().ToArray();
        int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
        if (placements.Length != 1 || placements[0] is not { Alive: false, Spawning: false, MarkedToRemove: false } lift ||
            lift.Subtype != record[11] || x != lift.RouteOrigin.X.Floor() ||
            y != (arrived ? lift.DestinationY : lift.RouteOrigin.Y).Floor())
            return false;

        if (!slots.TryRestoreUntilDeath(lift, address, record))
            return false;
        spawn(lift);
        lift.Origin = (FixedSingle.FromSubpixels((x << 8) + record[4]),
            FixedSingle.FromSubpixels((y << 8) + record[7]));
        lift.phase = record[2];
        lift.arrivalCuePlayed = arrived;
        return true;
    }

    private bool HasRider()
    {
        if (Engine.Player is not { Alive: true } player || player.Dying || player.Velocity.Y < 0)
            return false;
        Box box = player.Hitbox;
        FixedSingle top = Origin.Y - 19;
        return box.Right > Origin.X - 80 && box.Left < Origin.X + 80 && (box.Bottom - top).Abs <= 1;
    }
}
