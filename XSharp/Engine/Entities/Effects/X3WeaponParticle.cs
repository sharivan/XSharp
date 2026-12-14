using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 $02:F263 effect 10, movement service $1C at $02:F414.</summary>
public abstract class X3WeaponParticle : SpriteEffect
{
    protected abstract string SheetName { get; }
    protected abstract byte AssemblyIndex { get; }
    protected abstract Vector InitialVelocity { get; }

    public SnesObjectSlot NativeSlot { get; set; }
    public byte Selector { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    private X3WeaponAnimation animation = new();
    private long initializedFrame;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = SheetName;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        var origin = NativeSlot.ApplyFractions(Origin);
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        initializedFrame = Engine.FrameCounter;
        Origin = origin;
        Velocity = InitialVelocity;
        animation.Set(AssemblyIndex, Selector);
        Sync(false);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        // $02:D58A checks the old coordinates. $02:D636 draws after moving.
        if (x < -64 || x >= camera.Width.Floor() + 64 || y < -64 || y >= camera.Height.Floor() + 64)
        {
            Kill();
            return;
        }
        animation.Advance();
        Origin += Velocity;
        x = Origin.X.Floor() - camera.Left.Floor();
        y = Origin.Y.Floor() - camera.Top.Floor();
        Sync(x >= -32 && x < camera.Width.Floor() + 32 && y >= -32 && y < camera.Height.Floor() + 32);
    }

    private void Sync(bool visible)
    {
        Visible = visible;
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnDeath()
    {
        if (NativeSlot.Address != 0)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        NativeSlot = default;
        base.OnDeath();
    }
}
