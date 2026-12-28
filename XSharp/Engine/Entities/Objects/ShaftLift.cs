using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Blast Hornet and Gravity Beetle, X3 $07:97CA. The shaft stays
/// allocated when the cabin has to come back for a player who fell off.</summary>
[Entity("func_shaft_lift")]
public sealed class ShaftLift : Sprite, IPlayerSolidContactSource
{
    public enum Phase { Waiting = 0, Rising = 2, Hidden = 4, Shaking = 6, Stopped = 8, Returning = 10 }

    [Property] public bool Beetle { get; set; }
    private int StopY => Beetle ? 0x5C0 : 0x2B0;
    private string Cabin => Beetle ? "Beetle" : "Hornet";
    public Phase State { get; private set; }
    public int Delay { get; private set; }

    private bool initializing, retiring, returnStop;
    private int home, cycle;
    private Direction contact;

    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => Beetle ? (byte)4 : (byte)6;
    protected override byte? OriginalObjectQueue => 10;

    [Precache]
    internal static void Precache() => Engine.PrecacheShaftLift();

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(ShaftLift);
        SetAnimationNames("Hornet", "Beetle");
        KillOnOffscreen = false;
    }

    protected override void OnSpawn()
    {
        InitialAnimationName = Cabin;
        base.OnSpawn();
        Layer = 0;
        Invincible = true;
        Visible = Animating = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        home = ProximitySpawnOrigin.Y.Floor();
        State = Phase.Waiting;
        Delay = cycle = 0;
        initializing = true;
        retiring = returnStop = false;
        contact = Direction.NONE;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Keep the original event column for a later camera scan.
        Origin = ProximitySpawnOrigin + (48, 0);
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-48, -2, 96, 32);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    private void ResolveContact(Player player)
    {
        contact = Direction.NONE;
        if (player is not { Alive: true, Dying: false, NoClip: false, IsCaptured: false, PlayerSpawning: false,
            MarkedToRemove: false, CheckCollisionWithSolidSprites: true, MountedVehicle: null }) return;

        bool dash = player.Dashing;
        var hit = X3VerticalLiftControl.ShaftContact(player.Origin.X.Floor() - Origin.X.Floor(),
            player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor(), dash);
        contact = hit.Side;
        if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
    }

    private void HideCabin()
    {
        State = Phase.Hidden;
        Delay = 96;
    }

    private void Stop(bool returning)
    {
        State = Phase.Shaking;
        returnStop = returning;
        Delay = 40;
    }

    private void AdvancePose()
    {
        // $3F:9AD6. The pose counter only runs in the three travel states.
        cycle = (cycle + 1) & 3;
        SetCurrentAnimationByName(Cabin, cycle == 3 ? 1 : cycle);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (retiring)
        {
            contact = Direction.NONE;
            RetireForProximity();
            return;
        }
        if (initializing)
        {
            initializing = false;
            return;
        }

        var player = Engine.Player;
        int y = Origin.Y.Floor(), top = Engine.Camera.Top.Floor();
        ResolveContact(player);
        switch (State)
        {
            case Phase.Waiting:
                if (contact == Direction.DOWN) State = Phase.Rising;
                break;
            case Phase.Rising:
                if (y + 48 < top) HideCabin();
                else if (y < StopY) Stop(false);
                else Origin -= (0, FixedSingle.FromSubpixels(0x80));
                AdvancePose();
                break;
            case Phase.Hidden:
                if (--Delay == 0)
                {
                    // Only the integer word changes. Subpixel Y survives.
                    Origin += (0, top + 256 - y);
                    State = top + 256 < home ? Phase.Rising : Phase.Returning;
                }
                AdvancePose();
                break;
            case Phase.Returning:
                if (y == home) Stop(true);
                else Origin -= (0, FixedSingle.FromSubpixels(0x80));
                AdvancePose();
                break;
            case Phase.Shaking:
                if (--Delay == 0)
                    State = returnStop ? Phase.Waiting : Phase.Stopped;
                else
                {
                    // $07:98BC changes just the low byte and explicitly
                    // moves a standing player by that same displacement.
                    int offset = ((y + ((Delay & 1) == 0 ? 2 : -2)) & 255) - (y & 255);
                    Origin += (0, offset);
                    if (contact == Direction.DOWN) player.Origin += (0, offset);
                }
                break;
            case Phase.Stopped:
                // $07:98DD compares the object load before the previous
                // frame's submission flag. Deallocation takes one more tick.
                if (Engine.ObjectTile == 2) retiring = true;
                else if (!Visible) HideCabin();
                break;
        }

        // $07:9931 submits the post-movement position.
        int dx = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int dy = Origin.Y.Floor() - top;
        Visible = State != Phase.Hidden && dx is >= -55 and <= 312 && dy is >= -32 and <= 255;
    }
}
