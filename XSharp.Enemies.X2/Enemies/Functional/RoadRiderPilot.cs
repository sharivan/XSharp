using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Type one $30. The pilot shares direction with the machine,
/// has a separate OBJ set, and owns the $03:F511 fire decision.</summary>
internal sealed class RoadRiderPilot : Sprite
{
    internal const string Sheet = "X2 Road Rider Pilot";
    private EntityReference<RoadRider>? body;
    private SnesObjectSlot slot;
    private int previousPose = -1;
    private int image, elapsed;
    private bool firing, releasing;

    public override byte? OriginalObjectPalette => 6;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    [Precache]
    internal static void Precache()
    {
        const string path = "Objects/X2/OstrichPilot.bin";
        if (Engine.AssetExistsForPrecache(path)) Engine.PrecacheObjectBank(path, [Sheet], 30, 15, 0);
        Engine.PrecacheEntityAssets<RoadRiderBall>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    internal static bool Attach(RoadRider machine)
    {
        if (Engine.Entities.Count == Consts.MAX_ENTITIES) return false;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<RoadRiderPilot>(out var reference)) return false;
        var pilot = reference.Target;
        if (!pool.TryReserveUntilDeath(pilot, out pilot.slot))
            throw new InvalidOperationException("The checked Road Rider pilot slot became unavailable.");
        // $02:AA2B stores the parent's direct page, just like its exhaust.
        if (pilot.slot.Address != 0)
            pool.Pool.WriteRetainedWord(pilot.Index, 0x0C, machine.BodyAddress);
        pilot.body = Engine.Entities.GetReferenceTo(machine);
        pilot.Origin = pilot.slot.ApplyFractions(machine.Origin + (0, -12));
        pilot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Engine.GetSpriteSheetByName(Sheet)?.GetFrameSequence("Original") == null) return;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Animating = Visible = KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FreezingSprites) return;
        if (releasing || body?.Target is not { Alive: true, MarkedToRemove: false } machine)
        {
            Kill();
            return;
        }
        Origin = slot.ApplyFractions(machine.Origin + (0, -12));
        Direction = machine.Direction;
        releasing = machine.Health <= 0;
        // $06:EE58 maps the two reachable machine poses 0 and 2 to
        // pilot selectors 0 and 1. Change pose before the fire decision.
        int pose = machine.CurrentAnimation?.CurrentFrame == 2 ? 1 : 0;
        if (pose != previousPose)
        {
            previousPose = image = pose;
            firing = false;
        }
        if ((ILogicClockSource.GetTick(this) & 63) == 0 && Engine.Player is { } player)
        {
            bool behind = (player.Origin.X.Floor() >= Origin.X.Floor()) != (Direction == Direction.RIGHT);
            image = 5 + 4 * pose + (behind ? 2 : 0);
            elapsed = behind ? -1 : 0;
            firing = true;
            RoadRiderBall.TryLaunch(this, behind);
        }
        // $03:F4E1 returns through the allocation call for the rear
        // throw. Forward fire falls through the animation step.
        if (firing)
        {
            if (++elapsed == 16) image++;
            if (elapsed >= 19) firing = false;
        }

        if (CurrentAnimation == null) return;
        SetCurrentAnimationByName("Original", image);
        Animating = false;
        Visible = X2ActorCulling.IsInsideDrawWindow(Origin.X.Floor(), Origin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }
}
