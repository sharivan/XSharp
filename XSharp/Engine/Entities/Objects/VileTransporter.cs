using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>X3 type 0 event $1A, dispatched at $01:ECEC.</summary>
public sealed class VileTransporter : Sprite, IPlayerSolidContactSource, IRoomTransferSource
{
    private enum Step { Waiting, Landing, Oscillating, Hidden, Disabled }
    private Step step;
    internal bool Escaping => step is Step.Oscillating or Step.Hidden;
    private int ticks;
    private bool wasInvincible;
    private Vector center;

    private Direction contact;

    [Precache]
    internal static void Precache() => Engine.PrecacheVileTransporter();

    protected override void OnCreate()
    {
        base.OnCreate();
        MirrorAnimationFromDirection = false;
        SpriteSheetName = nameof(VileTransporter);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-32, -56, 64, 96);
    public PlayerSolidContact GetPlayerSolidContact(Player player) => new(contact);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Invincible = true;
        Visible = Animating = false;
        step = Step.Waiting;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var player = Engine.Player;
        contact = Direction.NONE;
        if (step == Step.Disabled || player == null || !player.Alive || player.Dying) return;
        if (step == Step.Waiting)
        {
            if (IsOffscreen(BoxKind.HITBOX))
            {
                if (Visible) Visible = false;
                return;
            }
            if (!Visible && (Engine.CurrentStage == 9 || Engine.VileStageAccessible())) Visible = true;
            if (!Visible) return;
        }
        if ((step is Step.Waiting or Step.Landing) && player is { NoClip: false, PlayerSpawning: false,
            CheckCollisionWithSolidSprites: true, MountedVehicle: null, IsCaptured: false })
        {
            bool dash = player.Dashing;
            var hit = X3VerticalLiftControl.TransportContact(player.Origin.X.Floor() - Origin.X.Floor(),
                player.Origin.Y.Floor() + (dash ? 5 : -1) - Origin.Y.Floor(), dash);
            contact = hit.Side;
            if (hit.X != 0 || hit.Y != 0) player.Origin += (hit.X, hit.Y);
        }
        switch (step)
        {
            case Step.Waiting:
                // $04:CC5C compares inclusive distances between integer centers.
                if (player.InputLocked || player.PlayerSpawning || player.Teleporting || player.NoClip ||
                    player.IsCaptured || player.TakingDamage || player.MountedVehicle != null ||
                    player.CrossingBossDoor || player.State == PlayerState.SPAWN_END ||
                    !Touches(player.Hitbox.RoundOriginToFloor())) return;
                wasInvincible = player.Invincible;
                player.Invincible = player.InputLocked = true;
                player.Origin = Origin;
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
                center = (Origin.X, player.Origin.Y);
                Engine.Camera.FocusOn = null;
                Engine.Camera.StopMoving();
                ticks = 0;
                step = Step.Oscillating;
                break;
            case Step.Oscillating:
                if (++ticks < 24)
                {
                    int offset = (player.X3LogicCounter & 1) != 0 ? -ticks : ticks;
                    player.Origin = center + (offset, 0);
                    return;
                }
                player.Visible = false;
                ticks = 24;
                step = Step.Hidden;
                break;
            case Step.Hidden:
                if (--ticks == 0) Engine.QueueVileTransfer(this);
                break;
        }
    }

    private bool Touches(Box box) =>
        box.Left <= Origin.X + 2 && box.Right >= Origin.X - 2 &&
        box.Top <= Origin.Y + 20 && box.Bottom >= Origin.Y - 20;

    void IRoomTransferSource.Complete() => Complete();

    internal void Complete()
    {
        if (!Engine.TryTransferVileStage()) Release(Engine.Player);
    }

    private void Release(Player player)
    {
        if (step is Step.Oscillating or Step.Hidden)
        {
            player.Origin = center;
            Engine.Camera.FocusOn = player;
        }
        player.EndEncounterHold(this);
        player.Invincible = wasInvincible;
        player.InputLocked = false;
        player.Visible = true;
        Visible = false;
        step = Step.Disabled;
    }
}
