using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 ground dash dust, small effect $31/00. Positions use the shared pool's retained fractions.</summary>
public sealed class X3DashDust : SpriteEffect
{
    private int age;
    private long initialized;

    protected override byte? OriginalObjectQueue => 0;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    internal static void Emit(Player player, ref byte count)
    {
        // $04:8A5D calls $B42F before accepting jump, support loss or
        // release. The initial dispatch can also emit on this clock phase.
        if (!X3WallSlideDust.Supports(player) || count >= 6 || (player.X3LogicCounter & 3) != 0 ||
            player.NoClip || player.Static)
            return;

        var point = player.PixelOrigin;
        if (Engine.CurrentX3WaterReference is int line ? line != 0 && line < point.Y : player.Underwater)
            return;
        int column = point.X.Floor() >> 4, y = point.Y.Floor();
        var layout = Engine.World.ForegroundLayout;
        if (layout.GetMapAtCell((y + 34) >> 4, column)?.CollisionData == CollisionData.MUD ||
            layout.GetMapAtCell((y + 16) >> 4, column)?.CollisionData == CollisionData.MUD)
            return;

        // The $75 budget advances only when the reservation succeeds.
        if (Engine.Content.TryCreatePlayerEffect(OriginalGame.X3, PlayerEffectKind.DashSmoke, Engine, player, out var custom))
        {
            if (custom == null) return;
            custom.Spawn();
        }
        else
        {
            var dust = Engine.CreateX3SmallEffect<X3DashDust>(point + (0, 15));
            if (dust == null) return;
            dust.Spawn();
            dust.Direction = player.Direction;
        }
        count++;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        // Both dust controllers use group $17, sequence 0 at $A98E.
        if (Engine.GetSpriteSheetByName("X Effects")?.GetFrameSequence("WallSlideEffect")?.Count == 23)
        {
            SpriteSheetName = "X Effects";
            SetAnimationNames("WallSlideEffect");
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        age = 0;
        Velocity = Vector.NULL_VECTOR;
        Visible = Animating = KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceDust();
    }

    internal void AdvanceDust()
    {
        // $01:FE50 reads the terminal flag before advancing sequence,
        // speed and position. A failed submission only hides the particle.
        if (++age >= 25)
        {
            Kill();
            return;
        }
        Velocity = new Vector(0, FixedSingle.FromSubpixels(-16 * age));
        Origin += Velocity;
        if (CurrentAnimation == null) return;
        CurrentAnimation.CurrentFrame = X3WallSlideDust.FrameAt(age);
        Visible = Engine.Camera is { } camera &&
            X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
    }

    protected override void DoPhysics() { }
}
