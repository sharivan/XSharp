using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Doppler III, type 0/$0D. This marker holds a stage-object
/// slot. Its oscillation moves the player and has no sprite of its own.</summary>
public sealed class DopplerPad : Entity, IRoomTransferSource, IX3RoomDoorLock
{
    private enum Step { Start, Waiting, Landing, Moving, Queued, Disabled }
    private Step step;
    private int age;
    private bool wasInvincible;
    private X3RoomStock stock;
    private Vector center;
    private Box previousBounds;

    public byte Pad { get; internal set; }
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => new(-2, -20, 4, 40);
    bool IX3RoomDoorLock.BlocksRoomDoor => step != Step.Start && Engine.DopplerCompletionMask != 255;

    internal static bool Touches(Vector origin, Box hitbox) =>
        hitbox.Left <= origin.X + 2 && hitbox.Right >= origin.X - 2 &&
        hitbox.Top <= origin.Y + 20 && hitbox.Bottom >= origin.Y - 20;

    internal static (bool Hide, int? Offset, bool Transfer) Motion(int age, bool odd)
    {
        // Neither handoff commits another X. The old write remains visible
        // at magnitude 24 and again when its countdown reaches zero.
        if (age == 24) return (true, null, false);
        if (age >= 48) return (false, null, true);
        int magnitude = System.Math.Min(age, 24);
        return (false, odd ? -magnitude : magnitude, false);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        step = Step.Start;
        age = 0;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (DopplerRoute.Select(Pad) is not { } route || step == Step.Disabled) return;
        bool complete = (Engine.DopplerCompletionMask & route.Mask) != 0;
        if (step == Step.Start)
        {
            if (complete)
            {
                Unplace();
                Kill();
            }
            else step = Step.Waiting;
            return;
        }
        if (Engine.Player is not { Alive: true, Dying: false } player || player.Health <= 0) return;
        switch (step)
        {
            case Step.Waiting:
                if (complete || player.InputLocked || player.PlayerSpawning || player.Teleporting ||
                    player.IsCaptured || player.NoClip || player.MountedVehicle != null || player.CrossingBossDoor ||
                    !Touches(Origin.RoundToFloor(), player.Hitbox.RoundOriginToFloor())) return;
                // BeginEncounterHold cancels live charge. The reload
                // must retain the stored pair from before that lock.
                stock = player.CaptureRoomStock();
                wasInvincible = player.Invincible;
                player.Invincible = player.InputLocked = true;
                player.Origin += Origin.RoundToFloor() - player.Origin.RoundToFloor();
                player.StopMoving();
                player.ResetExternalVelocity();
                step = Step.Landing;
                break;

            case Step.Landing:
                if (!player.Landed) return;
                player.BeginEncounterHold(this);
                if (!player.IsEncounterHeldBy(this))
                {
                    Release(player);
                    return;
                }
                center = player.Origin;
                previousBounds = Engine.CameraConstraintsBox;
                Engine.Camera.FocusOn = null;
                Engine.Camera.StopMoving();
                Engine.CameraConstraintsBox = new Box(Origin.X.Floor() - 128, previousBounds.Top,
                    256, previousBounds.Height);
                step = Step.Moving;
                break;

            case Step.Moving:
                var motion = Motion(++age, (player.X3LogicCounter & 1) != 0);
                if (motion.Hide) player.Visible = false;
                if (motion.Offset is int dx) player.Origin = center + (dx, 0);
                if (motion.Transfer)
                {
                    if (Engine.RequestRoomTransfer(this)) step = Step.Queued;
                    else Release(player);
                }
                break;
        }
    }

    void IRoomTransferSource.Complete()
    {
        if (step == Step.Queued && !Engine.TryEnterDopplerRoom(Pad, stock))
            Release(Engine.Player);
    }

    private void Release(Player player)
    {
        if (step is Step.Moving or Step.Queued)
        {
            Engine.CameraConstraintsBox = previousBounds;
            Engine.Camera.FocusOn = player;
            if (player != null) player.Origin = center;
        }
        if (player != null)
        {
            player.EndEncounterHold(this);
            player.Invincible = wasInvincible;
            player.InputLocked = false;
            player.Visible = true;
        }
        step = Step.Disabled;
    }
}
