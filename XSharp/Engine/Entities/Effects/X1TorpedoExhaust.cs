using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Stationary small effect $09/05. The first animation tick
/// occurs on the allocation visit. Its eighth visit releases the slot.</summary>
public sealed class X1TorpedoExhaust : SpriteEffect, IX1SmallPoolEffect
{
    [Precache] internal new static void Precache() { }
    public int NativeSlot { get; set; } = -1;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => 2;
    private int age;
    private long created;

    internal static void Emit(Vector position, int layer)
    {
        if (Engine.FindFreeX1SmallEffectSlot(31) is not int slot) return;
        X1TorpedoExhaust effect = Engine.Entities.Create<X1TorpedoExhaust>();
        if (effect == null) return;
        effect.NativeSlot = slot;
        effect.Origin = position;
        effect.Layer = layer;
        Engine.RetainX1SmallEffectPosition(effect, slot);
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.TorpedoExhaustSheet;
        SetAnimationNames("Exhaust");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction = Direction.LEFT;
        KillOnOffscreen = MirrorAnimationFromDirection = false;
        created = Engine.FrameCounter;
        age = 0;
        ShowCell();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == created) return;
        if (++age == 7) Kill();
        else ShowCell();
    }

    private void ShowCell()
    {
        SetCurrentAnimationByName("Exhaust", (age + 1) / 2);
        Animating = false;
        Visible = Engine.X1WeaponView.Contains(Origin);
    }

    protected override void DoPhysics() { }
}
