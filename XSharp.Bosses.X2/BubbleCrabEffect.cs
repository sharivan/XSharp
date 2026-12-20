using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Small slot $1C. The landing and summon animations outlive their owner's pose.</summary>
public sealed class BubbleCrabEffect : Sprite
{
    private int script;
    private int age;
    private bool initialized;
    public override int ControllerPriority => 2;

    [Precache]
    internal static void Precache() { }

    internal static void Request(BubbleCrab owner, bool summon)
    {
        var pool = BubbleCrabShot.Small;
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<BubbleCrabEffect>(out var reference)) return;
        var effect = reference.Target;
        if (!pool.TryReserveUntilDeath(effect, out _))
            throw new InvalidOperationException("Bubble Crab effect slot disappeared during allocation.");
        effect.script = summon ? 22 : 21;
        effect.Origin = BubbleCrab.FromQ8(owner.Control.X & 0xFFFF00, owner.Control.Y & 0xFFFF00)
            + (summon ? new Vector(-4, -16) : Vector.NULL_VECTOR);
        effect.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BubbleCrabAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = script == 22 ? BubbleCrabAtlas.Shielded : BubbleCrabAtlas.Sheet;
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Animating = initialized = false;
        age = 0;
        SetCurrentAnimationByName("Body", BubbleCrabAnimation.Pose(0x33, script, age));
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (!initialized)
        {
            initialized = true;
            return;
        }
        if (BubbleCrabAnimation.Terminal(0x33, script, age))
        {
            Kill();
            return;
        }
        age = BubbleCrabAnimation.Advance(0x33, script, age);
        SetCurrentAnimationByName("Body", BubbleCrabAnimation.Pose(0x33, script, age));
    }
}
