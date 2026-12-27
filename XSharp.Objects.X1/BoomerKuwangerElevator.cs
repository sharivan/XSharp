using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>X1 USA $87:ADD8..AF5C. Stage elevator formerly represented by the empty
/// core BKElevator class. Native floor pivot, boarding delay and altitude-dependent speed.</summary>
public sealed class BoomerKuwangerElevator : OriginalObjectSprite, IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new { phase, delay, motorDelay, motorInterval };

    public static OriginalObjectDefinition Data { get; } = new(typeof(BoomerKuwangerElevator));
    public override OriginalObjectDefinition Definition => Data;
    public Vector RouteOrigin { get; set; } = (0x580, 0x1180);
    public FixedSingle DestinationY { get; set; } = 0xACF;
    private byte phase, delay;
    private byte motorDelay, motorInterval;
    private bool arrivalCuePlayed;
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
        switch (phase)
        {
            case 0:
                if (HasRider())
                {
                    phase = 2;
                    delay = 60;
                    motorDelay = motorInterval = 64;
                    Engine.PlayNativeSound(OriginalGame.X1, 0x5E, "Kuwanger elevator boarding", GetType().FullName); // $87:AE31
                }
                break;
            case 2:
                if (--delay == 0)
                    phase = 3;
                break;
            case 3:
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
                    Engine.PlayNativeSound(OriginalGame.X1, 0x5D, "Kuwanger elevator arrival", GetType().FullName); // $87:AEB4
                }
                break;
        }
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
