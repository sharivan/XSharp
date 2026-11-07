using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
namespace XSharp.Gameplay.X2;

public readonly record struct X2WallDustOriginalState(byte AnimationRemaining, byte AnimationFlags,
    byte AnimationFrame, ushort AnimationScript);

/// <summary>Static wall dust whose native animation, lifetime and RNG-selected placement belong to simulation.</summary>
public sealed class NativeWallSlideDust : SpriteEffect
{
    public override bool InitializeInCurrentUpdate => true;
    private NativeAnimation animation = new(23,0);
    private SnesObjectSlot slot;
    public bool FacingRight { get; set; }
    public ushort NativeSlotAddress => slot.Address;
    public X2WallDustOriginalState OriginalState => new(animation.Remaining, animation.Flags, animation.Frame, animation.Address);
    internal void AssignSlot(SnesObjectSlot value) => slot = value;
    protected override void OnCreate() { base.OnCreate(); SpriteSheetName = "X Effects"; SetAnimationNames("WallSlideEffect"); }
    protected override void OnSpawn()
    {
        base.OnSpawn(); KillOnOffscreen = false;
        Direction = FacingRight ? XSharp.Engine.Direction.RIGHT : XSharp.Engine.Direction.LEFT;
        animation.Set(23,0); Animating = false;
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Origin = slot.ApplyFractions(Origin); }
    protected override void OnThink()
    {
        base.OnThink();
        if (animation.Marker) { Kill(); return; }
        animation.Advance();
        SetCurrentAnimationByName("WallSlideEffect", System.Math.Min(animation.Frame == 31 ? 5 : animation.Frame - 3, 5));
        Animating = false;
    }
    protected override void DoPhysics() { }
    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine,0x1818,32,40).Pool.Release(Index,Origin);
        base.OnDeath();
    }
}
