using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Gun, armor and cabin fragments. $2A:D034 allocates the small
/// record. The later small-object initializer owns both random draws.</summary>
public sealed class SergesTankFragment : Sprite
{
    private EntityReference<SergesTank>? owner;
    public SergesTank? Owner => owner?.Target;
    public int Subtype { get; private set; }
    public ushort NativeSlot { get; private set; }
    private int age;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1818) / 32);

    [Precache]
    internal static void Precache() { }

    internal static void Scatter(SergesTank tank, Vector origin, ReadOnlySpan<byte> selectors)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        foreach (byte selector in selectors)
        {
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<SergesTankFragment>(out var created)) continue;
            var part = created.Target;
            if (!pool.TryReserveUntilDeath(part, out var slot))
                throw new InvalidOperationException("The checked Serges Tank fragment slot became unavailable.");
            part.owner = Engine.Entities.GetReferenceTo(tank);
            part.NativeSlot = slot.Address;
            part.Origin = slot.ApplyFractions(origin.RoundToFloor());
            part.Subtype = selector | 0x80;
            part.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = SergesTankArt.Pilot;
        SetAnimationNames(SergesTankArt.Sequence);
        InitialAnimationName = SergesTankArt.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        age = 0;
        Velocity = X2FortressSlots.FragmentKick(Engine.RNG.NextValue(), Engine.RNG.NextValue());
        // +$11 = $3B for every piece except the last cabin fragment ($39).
        PaletteName = Subtype == 0xB1 ? SergesTankArt.Equipment : SergesTankArt.Pilot;
        int pose = Subtype switch
        {
            0xA7 => 31, 0xAC => 40, 0xAD => 41, 0xAE => 42, 0xB0 => 43, 0xB1 => 45,
            _ => throw new InvalidOperationException("Unknown Serges Tank fragment.")
        };
        SetCurrentAnimationByName(SergesTankArt.Sequence, pose);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        var step = X2FortressSlots.AdvanceFragment(Origin, Velocity, Engine.Camera.LeftTop, ++age, NativeSlot);
        if (!step.Alive || Owner is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        Velocity = step.Velocity;
        PlaceWithoutCollision(step.Origin);
        Visible = step.Visible;
    }
}
