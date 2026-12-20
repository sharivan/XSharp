using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using KindId = XSharp.Bosses.X3.CrushCrawfishProjectile;

namespace XSharp.Bosses.X3;

/// <summary>X3 projectile $24. Construction selects the initial script and speed.
/// The invisible carrier's first terrain probe needs the live map on its first Advance.</summary>
[XSharp.Serialization.Serializable]
public sealed class CrushCrawfishProjectileControl
{
    public enum Phase { Outbound, Returning, Bouncing, Aimed, Attaching, Carrying, Probing, Retiring, Retired }

    public const int Group = 0x68;
    public KindId Kind { get; private set; }
    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Visible { get; private set; }
    public bool Retiring => State == Phase.Retiring;
    public bool Retired => State == Phase.Retired;
    public int RadiusX => Kind == KindId.Claw ? 22 : RadiusY;
    public int RadiusY => Kind == KindId.Volley ? 8 : 18;
    public int ContactDamage => Kind switch { KindId.Claw => 4, KindId.Contact => 6, _ => 0 };
    public int Health { get; private set; }
    public int Receiver => Kind == KindId.Claw ? 0x0D : 2;
    public int Script { get; private set; }
    public int Age { get; private set; }
    public byte DistanceTicks { get; private set; }
    public int ContactsLeft { get; private set; }
    public bool CapturePlayer { get; private set; }

    // One-update requests. Impact can write the last held position and release together.
    public bool ClawReturned { get; private set; }
    public bool HoldPlayer { get; private set; }
    public Vector HeldPlayerOrigin { get; private set; }
    public bool ReleasePlayer { get; private set; }
    public bool HitPlayer { get; private set; }

    // $3F:B659 selectors 7..10 and 16. A returning claw stays on its single record.
    public int Pose => Script switch
    {
        7 => 10,
        8 => 8 + (Age / 5 == 3 ? 1 : Age / 5),
        9 => 13,
        10 => 11 + (Age / 5 == 3 ? 1 : Age / 5),
        16 => 26 + Age / 3,
        _ => 0
    };

    public CrushCrawfishProjectileControl() { }

    public CrushCrawfishProjectileControl(KindId kind, Vector origin, bool facingRight, bool playerAboveMidpointAtWindup = false)
    {
        Kind = kind;
        Origin = origin.RoundToFloor();
        FacingRight = facingRight;
        switch (kind)
        {
            case KindId.Claw:
                // $08:A81E reads the owner's saved $35, not the player's current height.
                int angle = playerAboveMidpointAtWindup ? 4 : 8;
                Velocity = BlastHornetControl.VelocityFor(facingRight ? angle : 32 - angle) * 2;
                Health = 4;
                Script = playerAboveMidpointAtWindup ? 10 : 8;
                State = Phase.Outbound;
                break;
            case KindId.Volley:
                Velocity = (facingRight ? 4 : -4, 0);
                ContactsLeft = 8;
                Script = 16;
                State = Phase.Bouncing;
                break;
            case KindId.Contact:
                Velocity = (facingRight ? -4 : 4, 0);
                State = Phase.Probing;
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
        Age = 1;
    }

    // $03:D62E has no known caller. Its role 4 dispatch at $08:A9E1 immediately frees the slot.
    public static CrushCrawfishProjectileControl FromRole(byte role, Vector origin, bool facingRight, bool above) => role switch
    {
        0 => new(KindId.Claw, origin, facingRight, above),
        2 => new(KindId.Volley, origin, facingRight),
        4 => new() { State = Phase.Retired },
        6 => new(KindId.Contact, origin, facingRight),
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };

    public void Advance(Vector camera, CrushCrawfishControl owner, Vector player, Func<int, int, CollisionData> materialAt,
        bool playerOverlap = false, bool playerAlive = true, Func<CrushCrawfishProjectileControl, int>? weapon = null)
    {
        ClawReturned = HoldPlayer = ReleasePlayer = HitPlayer = false;
        HeldPlayerOrigin = default;
        if (Retiring || Retired)
        {
            Visible = false;
            State = Phase.Retired;
            return;
        }

        if (owner.Removed || owner.Mode == 4 || (!playerAlive && (CapturePlayer || Kind == KindId.Contact)))
        {
            ReleasePlayer = CapturePlayer;
            CapturePlayer = Visible = false;
            State = Phase.Retired;
            return;
        }

        switch (Kind)
        {
            case KindId.Claw:
                MoveClaw(materialAt);
                break;
            case KindId.Volley:
                MoveVolley(player, playerAlive && playerOverlap, materialAt);
                break;
            case KindId.Contact:
                MoveCarrier(player, materialAt);
                return;
        }

        // $02:D636 updates $0E after the motion handler. Aimed flight tests last update's value.
        int x = Origin.X.Floor() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        Visible = x is >= -32 and < 288 && y is >= -32 and < 256;
        if (Kind == KindId.Claw && Visible && Health > 0 && weapon != null)
            Health = System.Math.Max(0, Health - weapon(this));
        Age = (Age + 1) % (Script switch { 8 or 10 => 20, 16 => 9, _ => 255 });
    }

    private void MoveClaw(Func<int, int, CollisionData> materialAt)
    {
        if (State == Phase.Returning)
        {
            // $08:A8B7 acknowledges the final count without integrating another move.
            if (--DistanceTicks == 0)
            {
                ClawReturned = true;
                State = Phase.Retiring;
            }
            else
                Origin += Velocity;
            return;
        }

        DistanceTicks++;
        var hit = CrushCrawfishTerrain.ResolveProjectile(Origin + Velocity, Velocity, Kind, materialAt);
        Origin = hit.Position;
        if (!hit.Any) return;
        Velocity = (-Velocity.X, -Velocity.Y);
        Script--;
        Age = 0;
        State = Phase.Returning;
    }

    private void MoveVolley(Vector player, bool overlap, Func<int, int, CollisionData> materialAt)
    {
        if (State == Phase.Attaching)
        {
            Origin = player.RoundToFloor() + (0, 14);
            Velocity = (0, -1);
            State = Phase.Carrying;
            CheckHeight();
            return;
        }
        if (State == Phase.Carrying)
        {
            Velocity += (0, FixedSingle.FromSubpixels(64));
            Origin += Velocity;
            if (!CheckHeight())
                PlacePlayer(Origin - (0, 14), player);
            return;
        }

        // $08:A92A/A970 checks overlap before moving, including the update after contact eight.
        if (overlap)
        {
            CapturePlayer = true;
            ContactsLeft = 0;
            State = Phase.Attaching;
            return;
        }
        Origin += Velocity;
        if (State == Phase.Aimed)
        {
            if (!Visible) State = Phase.Retiring;
            return;
        }
        if (ContactsLeft == 0)
        {
            Velocity = BlastHornetControl.VelocityFor(BlastHornetControl.Aim(Origin, player)) * 2;
            State = Phase.Aimed;
            return;
        }

        var hit = CrushCrawfishTerrain.ResolveProjectile(Origin, Velocity, Kind, materialAt);
        Origin = hit.Position;
        if (!hit.Any) return;
        ContactsLeft--;
        // $08:AA89. The first wall starts vertical travel. Earlier floor hits still count.
        if (Velocity.X != 0)
        {
            if (hit.Wall) Velocity = (0, -4);
        }
        else if (hit.Grounded || hit.Ceiling)
            Velocity = (0, hit.Grounded ? -4 : 4);
    }

    private bool CheckHeight()
    {
        if ((Origin.Y.Floor() & 255) < 0xA8) return false;
        CapturePlayer = false;
        ReleasePlayer = true;
        State = Phase.Retiring;
        return true;
    }

    private void MoveCarrier(Vector player, Func<int, int, CollisionData> materialAt)
    {
        bool first = State == Phase.Probing;
        if (!first)
        {
            Origin += Velocity;
            PlacePlayer(Origin, player);
        }

        // $08:AA0F decrements previous X to force a right probe even for a leftward launch.
        var hit = CrushCrawfishTerrain.ResolveProjectile(Origin, first ? new Vector(1, 0) : Velocity, Kind, materialAt);
        Origin = hit.Position;
        if (hit.Wall)
        {
            ReleasePlayer = CapturePlayer;
            CapturePlayer = false;
            HitPlayer = true;
            State = Phase.Retiring;
        }
        else
        {
            CapturePlayer = true;
            State = Phase.Carrying;
        }
    }

    private void PlacePlayer(Vector anchor, Vector player)
    {
        HeldPlayerOrigin = anchor.RoundToFloor() + (player - player.RoundToFloor());
        HoldPlayer = true;
    }
}
