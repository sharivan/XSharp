using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

public enum BladePart { Normal, Disc, Hub, Cable }

public sealed partial class X3SpinningBladeWeapon
{
    private EntityReference<X3SpinningBladeWeapon> leader;
    private X3ChargedBladeControl control;
    private Vector socket;

    public BladePart Part { get; set; }
    public X3SpinningBladeWeapon Leader { get => leader; set => leader = Engine.Entities.GetReferenceTo(value); }
    public bool Charged => Part != BladePart.Normal;
    private bool IsLink => Part is BladePart.Hub or BladePart.Cable;

    public bool HoldsFiringPose(Player player) => Part == BladePart.Disc && control?.Attached != false &&
        CanUseArm(player, BaseEngine.SpinningBladeWeaponId);

    private bool TrySocket(out Vector gun) => X3BusterControl.TryGunOrigin(PlayerOwner.ArmAttachmentOrigin,
        PlayerOwner.X3BladeGunPose, PlayerOwner.X3ArmFacing == Direction.RIGHT, out gun);

    private void BeginCharge()
    {
        Direction = InitialDirection;
        if (IsLink)
        {
            Damage = 0;
            CheckTouchingEntities = false;
        }
        else
        {
            control = new();
            if (!TrySocket(out socket)) socket = PlayerOwner.SpecialWeaponGunOrigin;
            socket += Origin - PixelOrigin;
            control.Begin(socket, Direction == Direction.RIGHT);
            PublishWeaponRecord(0xBA82, null);
            Engine.PlayNativeSound(OriginalGame.X3, 0x3F, "Spinning Blade", GetType().FullName);
        }
        SyncCharge();
    }

    private void StepCharge()
    {
        var player = PlayerOwner;
        if (player is not { Alive: true, Dying: false })
        {
            Kill();
            return;
        }
        if (!IsLink)
        {
            // $01:B753 releases a lethal response. $01:B75C redirects
            // a surviving hit or reflection into independent flight.
            if ((response is Response.Reflected or Response.Survived) && control.Attached)
                control.Reflect();
            if (response == Response.Lethal) response = Response.None;
            bool held = HoldsFiringPose(player) && TrySocket(out socket);
            if (held) socket += Origin - PixelOrigin;
            // $00:E4C4 copies the current directional nibble into $0A0F.
            // The blade reads both axes there, independently of ladder movement.
            var keys = player.InputLocked ? Keys.NONE : player.GetKeys(0);
            control.Step(held ? socket : null, keys.HasUp(), keys.HasDown());
            if (control.State == X3ChargedBladeControl.Phase.Done)
            {
                Kill();
                return;
            }
            if (!control.Attached)
            {
                var camera = Engine.Camera;
                if (response is Response.Reflected or Response.Survived)
                {
                    // $01:B699 reads the preceding draw flag. The
                    // first failed submission does not free the disc.
                    if (!Visible) response = Response.Cleanup;
                    SyncCharge();
                    var current = Origin.RoundToFloor() - camera.LeftTop.RoundToFloor();
                    Visible &= response != Response.Cleanup && current.X >= -32 && current.Y >= -32 &&
                        current.X < camera.Width + 32 && current.Y < camera.Height + 32;
                    return;
                }
                var relative = Origin.RoundToFloor() - camera.LeftTop.RoundToFloor();
                if (relative.X < -32 || relative.Y < -32 || relative.X >= camera.Width + 32 || relative.Y >= camera.Height + 32)
                {
                    Kill();
                    return;
                }
            }
        }
        SyncCharge();
    }

    private void SyncCharge()
    {
        int image;
        if (IsLink)
        {
            var parent = Leader;
            if (parent == null || parent.MarkedToRemove || parent.control is not { Attached: true } blade)
            {
                // $01:B53A schedules $0A for both links during the
                // owner's release pass. The next link visit frees them.
                if (parent?.response is Response.Survived or Response.Reflected)
                {
                    response = Response.Cleanup;
                    Visible = false;
                    return;
                }
                Kill();
                return;
            }
            // $01:B6F6 selects an absolute cable orientation during the orbit.
            bool rotating = Part == BladePart.Cable && blade.State == X3ChargedBladeControl.Phase.Rotate;
            Direction = rotating ? Direction.LEFT : parent.Direction;
            Origin = parent.socket;
            image = Part == BladePart.Hub ? blade.HubImage : blade.CableImage;
        }
        else
        {
            Origin = control.Origin;
            Velocity = control.Velocity;
            image = control.Image;
        }
        Visible = image >= 0;
        if (Visible) SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    public override void Reflect()
    {
        if (IsLink) return;
        response = Response.Reflected;
        Damage = 0;
        PlayReflectionSound();
    }
}
