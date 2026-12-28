using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum RaiderAction
{
    Select, Volley, NextVolley, Shoot, Delay, Jump, JumpShot, Windup, Rise,
    Hover, Descend, Recover, Special, SpecialShot
}

internal sealed partial class RaiderKiller
{
    internal RaiderAction Action { get; private set; }
    private EntityReference<RaiderProjectile>? linkedShot;
    private int rounds, ground;
    private bool high, hover;
    private FixedSingle gravity;

    // $03:A15F..A1A5. All four branches consume exactly one low nibble.
    internal static RaiderAction Choose(int scans, int roll) => (scans, roll & 15) switch
    {
        (< 2, < 10) => RaiderAction.JumpShot,
        (< 2, _) => RaiderAction.Volley,
        (2, < 6) => RaiderAction.Jump,
        (3, < 4) => RaiderAction.Special,
        (3, < 8) => RaiderAction.Jump,
        (_, < 13) => RaiderAction.JumpShot,
        _ => RaiderAction.Volley
    };

    private bool ChargedResponse(Player player) => Dispatcher.CompletedScans >= 3 &&
        linkedShot?.Target is not { MarkedToRemove: false } && player.NativeBusterChargePaletteLevel != 0;

    private void Fight(Player player)
    {
        switch (Action)
        {
            case RaiderAction.Select:
                Action = Choose(Dispatcher.CompletedScans, Engine.RNG.NextValue());
                break;
            case RaiderAction.Volley:
                ReadOnlySpan<int> lengths = [2, 3, 4, 4, 3, 2, 2, 3];
                rounds = lengths[Engine.RNG.NextValue() & 7];
                goto case RaiderAction.NextVolley;
            case RaiderAction.NextVolley:
                FaceToPlayer();
                high = Dispatcher.CompletedScans != 0 && (Engine.RNG.NextValue() & 15) >= 9;
                pose.Set(high ? (byte)7 : (byte)8);
                timer = 20;
                Action = RaiderAction.Shoot;
                break;
            case RaiderAction.Shoot:
                pose.Advance();
                if (pose.EndMarker) Action = RaiderAction.Delay;
                else if (pose.Flags != 0)
                {
                    PlayNativeSound(0x77, "Raider Killer cannon", SoundContext);
                    RaiderProjectile.Fire(this, high ? 0 : 1);
                }
                break;
            case RaiderAction.Delay:
                FaceToPlayer();
                if (--timer == 0) Action = --rounds == 0 ? RaiderAction.Select : RaiderAction.NextVolley;
                else if (ChargedResponse(player)) Action = RaiderAction.Special;
                break;
            case RaiderAction.Jump:
            case RaiderAction.JumpShot:
                FaceToPlayer();
                hover = Action == RaiderAction.JumpShot;
                pose.Set(1);
                Action = RaiderAction.Windup;
                break;
            case RaiderAction.Windup:
                pose.Advance();
                if (!pose.EndMarker) break;
                int sign = Direction.GetHorizontalSignal();
                gravity = FixedSingle.FromSubpixels(hover ? 0x30 : 0x40);
                Velocity = (FixedSingle.FromSubpixels(sign * (hover ? 0x1C0 : 0x300)), hover ? -6 : -5.5);
                pose.Set(2);
                Action = RaiderAction.Rise;
                break;
            case RaiderAction.Rise:
                pose.Advance();
                IntegrateJump();
                if (Velocity.Y <= 0) break;
                Action = hover ? RaiderAction.Hover : RaiderAction.Descend;
                pose.Set(hover ? (byte)5 : (byte)3);
                break;
            case RaiderAction.Hover:
                // $03:A362 suspends both integration and acceleration.
                pose.Advance();
                if (pose.EndMarker)
                {
                    pose.Set(3);
                    Action = RaiderAction.Descend;
                }
                else if (pose.Flags != 0)
                {
                    PlayNativeSound(0x76, "Raider Killer split shot", SoundContext);
                    RaiderProjectile.Fire(this, 2);
                }
                break;
            case RaiderAction.Descend:
                pose.Advance();
                IntegrateJump();
                if (!LandedInRoom()) break;
                pose.Set(4);
                PlayNativeSound(0x33, "Raider Killer landing");
                Action = RaiderAction.Recover;
                break;
            case RaiderAction.Recover:
                pose.Advance();
                if (!pose.EndMarker) break;
                FaceToPlayer();
                Action = ChargedResponse(player) ? RaiderAction.Special : RaiderAction.Volley;
                break;
            case RaiderAction.Special:
                int relative = (ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor());
                if (linkedShot?.Target is { MarkedToRemove: false } ||
                    (Direction == Direction.LEFT ? relative < 48 : relative >= 200))
                {
                    Action = RaiderAction.Select;
                    break;
                }
                pose.Set(9);
                Action = RaiderAction.SpecialShot;
                break;
            case RaiderAction.SpecialShot:
                pose.Advance();
                if (pose.EndMarker) Action = RaiderAction.Select;
                else if (pose.Flags != 0)
                    linkedShot = RaiderProjectile.Fire(this, 6);
                break;
        }
    }

    private void IntegrateJump()
    {
        Velocity += (0, gravity);
        Origin += Velocity;
    }

    private bool LandedInRoom()
    {
        // $08:CD5E probes the terrain below the descending body. Preserve
        // the fractional ordinate on integer correction. Authored stages
        // without collision data fall back to the original launch surface.
        int foot = Origin.Y.Floor() + 28;
        var map = Engine.World.ForegroundLayout.GetMapFrom((Origin.X.Floor(), foot));
        if (map?.CollisionData == CollisionData.SOLID) ground = foot - foot % Consts.MAP_SIZE - 28;
        else if (map != null || Origin.Y.Floor() < ground) return false;
        Origin += (0, ground - Origin.Y.Floor());
        Velocity = Vector.NULL_VECTOR;
        return true;
    }
}
