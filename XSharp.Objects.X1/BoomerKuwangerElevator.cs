using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;

namespace XSharp.Objects.X1;

/// <summary>X1 USA $87:ADD8..AF5C. Stage elevator formerly represented by the empty
/// core BKElevator class. Native floor pivot, boarding delay and altitude-dependent speed.</summary>
public sealed class BoomerKuwangerElevator : OriginalObjectSprite
{
    public static OriginalObjectDefinition Data { get; } = new(typeof(BoomerKuwangerElevator));
    public override OriginalObjectDefinition Definition => Data;
    public Vector RouteOrigin { get; set; } = (0x580, 0x1180);
    public FixedSingle DestinationY { get; set; } = 0xACF;
    private byte phase, delay;
    public bool Arrived => phase == 4;
    [Precache] internal static void Precache() => OriginalObjectDefinition.Precache(Data);
    protected override void OnSpawn()
    {
        base.OnSpawn(); phase = delay = 0; Origin = RouteOrigin;
        CollisionData = CollisionData.SOLID; KillOnOffscreen = false;
        MirrorAnimationFromDirection = false; Velocity = Vector.NULL_VECTOR;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); Origin = RouteOrigin;
    }
    protected override void OnThink()
    {
        base.OnThink();
        switch (phase)
        {
            case 0:
                if (HasRider()) { phase = 2; delay = 60; }
                break;
            case 2:
                if (--delay == 0) phase = 3;
                break;
            case 3:
                // $86:D1A2: 0100,0180,0200,0100,0000 (native upward-positive 8.8).
                int y = Origin.Y.Floor();
                int raw = y >= 0x1040 ? 0x100 : y >= 0xF80 ? 0x180 : y >= 0xC80 ? 0x200 : Origin.Y >= DestinationY ? 0x100 : 0;
                if (raw == 0) { phase = 4; Origin = (Origin.X, DestinationY); Velocity = Vector.NULL_VECTOR; }
                else Velocity = (0, FixedSingle.FromSubpixels(-raw));
                break;
        }
    }
    private bool HasRider()
    {
        if (Engine.Player is not { Alive: true } player || player.Dying || player.Velocity.Y < 0) return false;
        Box box = player.Hitbox;
        FixedSingle top = Origin.Y - 19;
        return box.Right > Origin.X - 80 && box.Left < Origin.X + 80 && (box.Bottom - top).Abs <= 1;
    }
}
