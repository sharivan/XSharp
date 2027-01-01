using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public partial class LifeUp
{
    private enum Visit : byte { Setup, Launch, Apex, Falling, Supported, FallingAfterSupport }

    [NamedSnapshotOnly] private Visit x2Visit;

    // $01:D921 clears +$12 during setup. The stage scan at $00:CEE1
    // visits placed lives in slot order. Dynamic drops have no placement.
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress != 0 && X2PlacedLife
        ? X2PreEnemySubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    protected override byte? OriginalObjectQueue => CameraEventSlotAddress != 0 && X2PlacedLife
        ? (byte)0 : base.OriginalObjectQueue;

    internal int X2Phase => Spawning || x2Visit == Visit.Setup ? 0 : Collected ? 4 : 2;
    internal int X2Movement => Spawning ? 0 : x2Visit switch
    {
        Visit.Supported => 4,
        Visit.Falling or Visit.FallingAfterSupport => 2,
        _ => 0
    };
    internal bool X2Launched => !Spawning && x2Visit is not (Visit.Setup or Visit.Launch);
    internal bool X2Attached => HasCollectionCarrier;

    protected override bool AutomaticallyRetireOffscreen => !X2PlacedLife && base.AutomaticallyRetireOffscreen;

    // $01:DA96 selects $06:E34D. The attached path uses Item's $06:E282.
    protected override Box GetHitbox() => X2PlacedLife && !HasCollectionCarrier
        ? new(Vector.NULL_VECTOR, (-5, -11), (7, 7)) : base.GetHitbox();

    private static bool CanCollect(Player player) =>
        player is { Dying: false } && (player.Health.Floor() & 0x7F) != 0;

    protected override bool CheckTouching(Entity entity) =>
        (!X2PlacedLife || entity is not Player player || HasCollectionCarrier && CanCollect(player)) &&
        base.CheckTouching(entity);

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // The stage object uses OBJ palette 1, including the player's
        // current weapon and charge. Keep the item clock and hitbox.
        if (X2PlacedLife && SpriteSheet.GetFrameSequence("X2/LifeUp") is { } images &&
            (uint)animation.CurrentFrame < images.Count && Engine.Player is { Palette: not null } player)
            animation.Render(target, images[animation.CurrentFrame], presentationPalette: Engine.WorldSpritePalette(player));
        else
            base.RenderAnimation(target, animation);
    }

    private void StartX2Life()
    {
        x2Visit = Visit.Setup;
        CurrentAnimation.Offset = -CurrentAnimation.CurrentFrameHitbox.Center;
        Animating = Visible = false;
        if (CameraEventSlotAddress != 0)
            Velocity = StageObjects().RetainedVelocity(this);
    }

    private static SnesObjectPoolController StageObjects() =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);

    internal void ResumeX2Life(Vector velocity, int movement, bool launched, bool wideProbe, byte contact, bool visible, int frame)
    {
        Velocity = velocity;
        ReadX2HealthContact(contact);
        Visible = visible;
        if (Spawning) return;
        x2Visit = movement switch
        {
            0 => launched ? Visit.Apex : Visit.Launch,
            4 => Visit.Supported,
            _ => wideProbe ? Visit.FallingAfterSupport : Visit.Falling
        };
        CurrentAnimation.CurrentFrame = frame;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X2PlacedLife || Collected || HasCollectionCarrier) return;

        if (x2Visit == Visit.Setup)
        {
            // $01:D91D leaves the prior speeds and contact bits intact.
            if (CameraEventSlotAddress != 0)
                StageObjects().Pool.WriteRetainedByte(Index, 0x26, 0xFF);
            Visible = InsideX2HealthDrawWindow();
            x2Visit = Visit.Launch;
            return;
        }
        Visible = false;
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            RetireForProximity(); // $00:DB4B rearms the placement immediately.
            return;
        }
        if (x2Visit == Visit.Launch)
        {
            Velocity = Vector.NULL_VECTOR;
            x2Visit = Visit.Apex;
            return;
        }

        var gravity = new Vector(0, FixedSingle.FromSubpixels(0x37));
        if (x2Visit == Visit.Apex)
        {
            // $01:D982 skips integration on a retained ceiling bit. Both
            // branches return before terrain, player contact and animation.
            if (!X2HealthCeilingContact)
            {
                Origin += gravity;
                Visible = InsideX2HealthDrawWindow();
            }
            x2Visit = Visit.Falling;
            return;
        }

        var previous = Origin;
        bool supported = x2Visit == Visit.Supported;
        if (!supported)
        {
            // $01:D9BD latches the old support bit before one last move.
            if (X2HealthFloorContact)
            {
                x2Visit = Visit.Supported;
                if (CameraEventSlotAddress != 0)
                    StageObjects().Pool.WriteRetainedWord(Index, 0x26, 0x00F0);
            }
            Velocity += gravity;
            Origin += Velocity;
            if (Velocity.Y > 5) Velocity = (0, 5);
            Visible = InsideX2HealthDrawWindow();
        }

        // $06:E352 shares the player-contact center and extents at $06:E34D
        // but insets its terrain samples by three pixels.
        bool wideProbe = x2Visit is Visit.Supported or Visit.FallingAfterSupport;
        ReadX2HealthContact(ProbeRecoveryTerrain(previous, wideProbe, new(1, -2, 6, 9, 3)).Contact);
        if (supported)
        {
            if (!X2HealthFloorContact)
            {
                // $01:DA21 clears speed without restoring +$2F or drawing.
                x2Visit = Visit.FallingAfterSupport;
                Velocity = Vector.NULL_VECTOR;
                return;
            }
            Visible = InsideX2HealthDrawWindow();
        }
        if (CanCollect(Engine.Player))
            CheckRecoveryContact();
        if (!Collected && CurrentAnimation.SequenceLength != 0)
            CurrentAnimation.CurrentFrame = (CurrentAnimation.CurrentFrame + 1) % CurrentAnimation.SequenceLength;
    }
}
