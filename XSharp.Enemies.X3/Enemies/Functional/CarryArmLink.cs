using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Effects;

namespace XSharp.Enemies.X3;

/// <summary>Small slot $10, $07:B3AD. Its telescoping section runs in queue 6 ahead of the deck.</summary>
public sealed class CarryArmLink : SpriteEffect
{
    internal EntityReference<CarryArm> Owner { get; set; } = null!;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 6;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Engine.GetSpriteSheetByName(CarryArm.Deck) != null ? CarryArm.Deck : CarryArm.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName("Original", 1);
        Animating = Visible = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false, Encounter: { } arm } head)
        {
            Kill();
            return;
        }
        Visible = head.Visible;
        Origin = (Origin.X, arm.LinkY);
    }

    protected override void DoPhysics() { }
}

/// <summary>Small slot $04 at $01:F451. The rotor spins independently of the engine pose.</summary>
public sealed class CarryArmRotor : SpriteEffect
{
    internal EntityReference<CarryArmTransport> Owner { get; set; } = null!;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 5;
    protected override byte? OriginalObjectQueue => 4;
    public override int ControllerPriority => 2;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Engine.GetSpriteSheetByName(CarryArm.Carrier) != null ? CarryArm.Carrier : MetaCapsule.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        Layer = 1;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName("Original", 0);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } head)
        {
            Kill();
            return;
        }
        Origin += head.Origin.RoundToFloor() - Origin.RoundToFloor();
        SetCurrentAnimationByName("Original", head.ControllerAge / 3 % 8);
        Animating = false;
    }

    protected override void DoPhysics() { }
}

/// <summary>$04:F8B9..D2. Three requests for each fragment orientation.</summary>
public sealed class CarryArmFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }
    public override byte? OriginalObjectPriority => 3;
    public override byte? OriginalObjectPalette => 6;
    protected override byte? OriginalObjectQueue => 4;

    internal static void Emit(CarryArmPayload block) => EmitPieces<CarryArmFragment>(block, [3, 3, 3, 4, 4, 4]);
}
