using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Two-deck, one-way elevator in the underground factory, X3 $04:E054.</summary>
[Entity("func_vile_lift")]
public sealed class VileLift : Sprite, IPlayerSolidContactSource
{
    // $04:E06C submits both decks after the player in the OAM list.
    protected override byte? OriginalObjectQueue => 6;

    [Property] public int ShaftCenter { get; set; }
    private int home, ticks;
    private Direction contact;
    public enum Phase { Unpowered, Waiting, Starting, Rising, Stopped }
    public Phase State { get; private set; }
    public int Image => State switch
    {
        Phase.Waiting => ticks / 4 % 2,
        Phase.Starting or Phase.Rising => ticks / 2 % 4,
        _ => 0
    };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheVileLift();
        Engine.PrecacheCrawfishDebris();
        Engine.PrecacheEntityAssets<VileShaftRock>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(VileLift);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        // $04:E0C1 queues a draw through $02:D636 but never retires the
        // shaft when it is outside the view. Its center can be 320 pixels
        // beyond the left edge on the first update of the placement.
        KillOnOffscreen = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        home = ProximitySpawnOrigin.Y.Floor();
        // $04:E094 requests the stationary $16 controller once, even
        // when the lift has no power. Use the corrected shaft column.
        VileShaftRock.RequestGenerator(this, new Vector(ShaftCenter == 0 ? Origin.X.Floor() : ShaftCenter, home));
        State = Engine.HasStageWeapon("triad_thunder") ? Phase.Waiting : Phase.Unpowered;
        ticks = 0;
        contact = Direction.NONE;
        Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Present();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Keep the event column for subsequent scans. The placement origin
        // is restored by the base method before the native shaft correction.
        if (ShaftCenter != 0) Origin = new Vector(ShaftCenter, Origin.Y);
    }

    private void Present()
    {
        SetCurrentAnimationByName("Original", Image);
        Animating = false;
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-32, -36, 64, 70);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        contact = Direction.NONE;
        if (player is { Alive: true, Dying: false, NoClip: false, IsCaptured: false, CheckCollisionWithSolidSprites: true,
            MountedVehicle: null, PlayerSpawning: false, MarkedToRemove: false })
        {
            bool dash = player.Dashing;
            int dx = player.Origin.X.Floor() - Origin.X.Floor();
            int dy = player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor();
            var hit = X3VerticalLiftControl.FortressContact(dx, dy, dash);
            contact = hit.Side;
            if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
        }

        int before = Origin.Y.Floor();
        Advance(contact == Direction.DOWN);
        if (contact == Direction.DOWN && Origin.Y.Floor() != before)
            player.Origin += (0, Origin.Y.Floor() - before);
        Present();
    }

    internal void Advance(bool boarded)
    {
        if (State is Phase.Stopped or Phase.Unpowered) return;
        ticks++;
        switch (State)
        {
            case Phase.Waiting when boarded:
                State = Phase.Starting;
                ticks = 0;
                break;
            case Phase.Starting when ticks == 96:
                State = Phase.Rising;
                break;
            case Phase.Starting when !boarded:
                State = Phase.Waiting;
                ticks = 0;
                break;
            case Phase.Rising:
                // $04:E137 tests the integer distance before integrating the next step.
                if (home - Origin.Y.Floor() >= 0x33A)
                    State = Phase.Stopped;
                else
                    Origin -= (0, FixedSingle.FromSubpixels(0x180));
                break;
        }
    }
}
