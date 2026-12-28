namespace XSharp.Engine.Entities.Effects;

// X2 $01:E68F / $2F:A982 and X3 $01:F31C / $3F:8598 have the same
// 22 visible steps. Keep the original X3 importer separate from the emitter.
internal class BossDefeatExplosion : ExplosionEffect
{
    // Retain the original importer's IDs when reading an in-flight X3 effect.
    [XSharp.Serialization.SnapshotMember("XSharp.Engine.Entities.Effects.X3SmallExplosionEffect, XSharp/age")]
    private int age;
    [XSharp.Serialization.SnapshotMember("XSharp.Engine.Entities.Effects.X3SmallExplosionEffect, XSharp/submitted")]
    private bool submitted;

    public BossDefeatExplosion() => EffectSound = ExplosionEffectSound.NONE;
    public override byte? OriginalObjectPalette => 2;
    protected override byte? OriginalObjectQueue => 0;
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
        // $01:E695 / $01:F32D take the live player priority when +1 is zero.
        Layer = Engine.Player?.Layer ?? Engine.NativePlayerLayer;
    }

    protected virtual int InitialAge => 0;

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        KillOnOffscreen = Animating = false;
        CheckCollisionWithSolidSprites = false;
        age = InitialAge;
        Present();
    }

    internal void RestoreMotion(int elapsed, byte flags, byte attributes)
    {
        if (elapsed >= 0)
            Layer = (attributes >> 4) & 1;
        age = elapsed;
        RestoreImportedAge(elapsed + 1);
        submitted = elapsed >= 0 && (flags & 127) != 0;
        Visible = elapsed >= 0 && (flags & 128) != 0;
        CurrentAnimation.CurrentFrame = System.Math.Max(0, elapsed);
    }

    private void Present()
    {
        CurrentAnimation.CurrentFrame = age;
        var camera = Engine.Camera;
        if (camera == null)
        {
            submitted = Visible = true;
            return;
        }
        var view = Engine.EffectCameraLeftTop;
        int x = Origin.X.Floor() - view.X.Floor(), y = Origin.Y.Floor() - view.Y.Floor();
        int margin = NativeSoundGame == XSharp.Engine.Content.OriginalGame.X2 ? 16 : 32;
        submitted = Visible = x >= -32 && x < camera.Width.Floor() + 32 &&
            y >= -margin && y < camera.Height.Floor() + margin;
    }

    protected override void OnThink()
    {
        base.OnThink();
        AdvanceBurst();
    }

    internal void AdvanceBurst()
    {
        // $00:DB07 clears bit 7. $01:F342 tests the previous submission
        // before advancing the script, including after a failed draw.
        if ((age >= 0 && !submitted) || age == 21)
        {
            Kill();
            return;
        }
        if (age < 0)
            Layer = Engine.Player?.Layer ?? Engine.NativePlayerLayer;
        age++;
        Present();
    }

    protected override void DoPhysics() { }
}
