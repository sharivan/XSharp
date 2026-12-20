using XSharp.Engine.Entities;

namespace XSharp.Bosses.X1;

[XSharp.Serialization.Serializable]
internal sealed class KuwangerCapture
{
    private bool holding, atCeiling;
    private int pinX;

    internal KuwangerInput Prepare(Kuwanger owner, Player player, KuwangerInput input)
    {
        if (holding && (player.CaptureOwner != owner || player.GodMode || player.NoClip ||
            !player.Alive || player.MarkedToRemove || player.Dying))
        {
            Clear(owner, player);
            owner.Control.CancelCapture();
        }

        // Reach and Hold pin before the weapon sweep. Recoil can turn the
        // body on that same update, but it cannot move X to the other side.
        pinX = owner.Control.PinX;
        // $87:9131 requires both the player lock and global freeze to be clear.
        return input with
        {
            Grounded = player.Landed,
            GrabBlocked = !player.CanBeCapturedBy(owner) || player.IsDamageImmune || player.TakingDamage,
            AtCeiling = atCeiling
        };
    }

    internal void Handle(Kuwanger owner, Player player, KuwangerEvent events)
    {
        if ((events & KuwangerEvent.GrabPlayer) != 0)
        {
            if (!player.TryCapture(owner))
            {
                owner.Control.CancelCapture();
                return;
            }
            holding = true;
            player.ShowCapturedHurtPose(owner);
            owner.PlayCue(0x52);
        }
        if (!holding) return;

        var position = player.Origin;
        if ((events & KuwangerEvent.PinPlayer) != 0)
            position = KuwangerCaptureMotion.Pin(position, pinX);
        if ((events & KuwangerEvent.LiftPlayer) != 0)
            (position, atCeiling) = KuwangerCaptureMotion.Lift(position, Kuwanger.MaterialAt);
        player.SetCapturedPose(owner, position, hidden: false, allowWeapons: false);

        if ((events & (KuwangerEvent.CancelGrab | KuwangerEvent.StartDefeat)) != 0)
            Clear(owner, player);
        else if ((events & KuwangerEvent.CeilingHit) != 0)
        {
            // $87:9170 reads the contact from the previous lift. Release before
            // applying damage so the player's hurt animation and recoil survive.
            Clear(owner, player);
            owner.Hurt(player, BoomerKuwangerControl.CeilingDamage);
            owner.ShakeCeiling();
        }
    }

    internal void Clear(Kuwanger owner, Player? player)
    {
        holding = atCeiling = false;
        player?.ReleaseCaptureIntoFall(owner);
    }
}
