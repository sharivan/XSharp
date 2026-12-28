using XSharp.Engine.Content;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Small effect $09/$80. X2 $01:EA2F and X3 $01:F4DE advance
/// group $17 on entry. Motion, rather than its last image, retires the slot.</summary>
internal sealed class BossDefeatSmoke : Smoke
{
    internal bool DriftRight { get; set; }
    internal OriginalGame Game { get; set; }
    private int age;
    public override byte? OriginalObjectPalette => 2;
    protected override byte? OriginalObjectQueue => 0xFF;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.DefeatEffectSheet is { } name && Engine.GetSpriteSheetByName(name) != null)
            SpriteSheetName = PaletteName = name;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // $01:EA37 / $01:F4E6 sample the player's OBJ plane once.
        Layer = Engine.Player?.Layer ?? Engine.NativePlayerLayer;
        Animating = KillOnOffscreen = MirrorAnimationFromDirection = false;
        age = 0;
        Velocity = (FixedSingle.FromSubpixels(DriftRight ? 192 : -192), -2);
        AdvanceSmoke();
    }

    protected override void OnThink()
    {
        base.OnThink();
        age++;
        AdvanceSmoke();
    }

    private void AdvanceSmoke()
    {
        // $01:EA99 / $01:F548 integrate first. The right branch survives
        // zero once, while the left branch exits as soon as it reaches zero.
        PlaceWithoutCollision(Origin + Velocity);
        var speed = Velocity.X + FixedSingle.FromSubpixels(DriftRight ? -6 : 6);
        if (DriftRight ? speed < 0 : speed >= 0)
        {
            Kill();
            return;
        }

        Velocity = (speed, -2);
        // $2F:C69B holds images for 6/5/5/3/3/2 ticks. The first DEC
        // already ran on creation, and both terminal records use image $1F.
        CurrentAnimation.CurrentFrame = System.Math.Min(age, 21);
        CurrentAnimation.Mirrored = !DriftRight;
        var camera = Engine.EffectCameraLeftTop;
        int margin = Game == OriginalGame.X2 ? 16 : 32;
        Visible = unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + margin)) < 224 + 2 * margin;
    }

    protected override void DoPhysics() { }
}
