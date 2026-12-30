using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Presentation for the existing $2B record. The logical owner
/// keeps the original lifetime, timer and sole enemy-pool reservation.</summary>
internal sealed class X2RightodBoltImage : Sprite, INativeRecoilContact
{
    private ushort ownerAddress;
    private int frame;
    private bool requested;

    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => (ownerAddress - 0x0D18) / 64;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override int? ObjectSubmissionIndex => ownerAddress;

    [Precache]
    internal static void Precache()
    {
        // Every admitted receiver already owns group $2D.
    }

    internal static EntityReference<X2RightodBoltImage>? Create(ushort address)
    {
        if (!Engine.Entities.TryCreate<X2RightodBoltImage>(out var reference))
            return null;
        var image = reference.Target;
        image.ownerAddress = address;
        image.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        // The original slot and contact clocks do not depend on
        // whether a presentation sheet is loaded.
        if (Engine.GetSpriteSheetByName(Rightod.Data.Key) == null) return;
        SpriteSheetName = PaletteName = Rightod.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        SetFrame();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        SetFrame();
    }

    internal void Show(Vector origin, int cell, bool submit)
    {
        Origin = origin;
        frame = cell;
        requested = submit;
        if (Alive) SetFrame();
    }

    private void SetFrame()
    {
        if (SpriteSheet == null)
        {
            Visible = Animating = false;
            return;
        }
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = requested;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
}
