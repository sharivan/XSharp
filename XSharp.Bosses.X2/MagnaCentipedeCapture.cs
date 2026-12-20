using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

[XSharp.Serialization.Serializable]
internal sealed class MagnaCentipedeCapture
{
    private MagnaCentipedeCaptureControl motion = new();
    private bool holding;

    internal MagnaCentipedeInput Prepare(MagnaCentipede owner, Player? player, MagnaCentipedeInput input)
    {
        bool struggle = motion.Struggle(player?.PhysicalKeys ?? default);
        return input with { Struggle = struggle, CaptiveArrived = motion.Arrived && CanPull(owner, player) };
    }

    private static bool CanPull(MagnaCentipede owner, Player? player) =>
        player != null && player.CanBeCapturedBy(owner) && !player.IsDamageImmune && !player.TakingDamage;

    internal void Handle(MagnaCentipede owner, Player? player, MagnaCentipedeStep step)
    {
        var body = owner.Control;
        if (player == null || player.Dying || !player.Alive || step.BeginDefeat)
        {
            Clear(owner, player);
            return;
        }

        if (body.State == MagnaCentipedeState.Grab && body.Phase == 8 && step.SetAnimation)
            player.CancelMagneticCharge();
        if (step.Release || step.BreakTail || player.GodMode || player.NoClip ||
            (holding && player.CaptureOwner != owner) ||
            (body.State != MagnaCentipedeState.Grab && !motion.Throwing))
        {
            if (holding || motion.Pulling || motion.Arrived || step.Release)
                Release(owner, player);
            return;
        }

        var pos = player.Origin;
        if (step.SpawnPull && CanPull(owner, player))
            motion.BeginPull(pos.X.Floor(), pos.Y.Floor(), body.PullX, body.PullY);
        else if (motion.Pulling)
        {
            if (!CanPull(owner, player) || body.Phase != 4) motion.Cancel();
            else if (motion.Pull(player.MagneticResistance, player.Keys))
                player.Origin = Position;
        }

        if (step.Capture)
        {
            motion.Cancel();
            if (!player.TryCapture(owner))
            {
                body.NotifyThrowReleased();
                return;
            }
            holding = true;
            player.ShowMagneticCapture(owner);
            motion.Grip(body.X, body.Y, 2, body.FacingRight, body.Inverted);
        }
        if (!holding) return;
        if (motion.Throwing)
        {
            if (!motion.Throw(MagnaCentipede.MaterialAt))
            {
                Release(owner, player);
                return;
            }
        }
        else if (step.PositionCaptive)
        {
            byte marker = MagnaCentipedeAnimation.Flags(body.Assembly, body.Animation, owner.AnimationAge);
            motion.Grip(body.X, body.Y, marker, body.FacingRight, body.Inverted);
        }
        if (step.SpawnThrow && !motion.Throwing)
            motion.BeginThrow(body.FacingRight);

        player.SetCapturedPose(owner, Position, false, false, MagnaCentipede.FromQ8(motion.SpeedX, motion.SpeedY));
    }

    private Vector Position => MagnaCentipede.FromQ8(motion.X256, motion.Y256);

    private void Release(MagnaCentipede owner, Player? player)
    {
        motion.Cancel();
        holding = false;
        player?.ReleaseCaptureIntoFall(owner);
        owner.Control.NotifyThrowReleased();
    }

    internal void Clear(MagnaCentipede owner, Player? player)
    {
        Release(owner, player);
    }
}
