using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Enemies.Snowball;

/// <summary>Small-pool10/program27: sprite8B selector7. Eight drawn updates,
/// no movement/RNG, then removal on the update after the terminal script flag.</summary>
public sealed class SnowballDustEffect : SpriteEffect, IX1SmallPoolEffect
{
    private long initializedFrame;
    private byte age;
    public int NativeSlot { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    [Precache]
    internal new static void Precache() => Engine.CallPrecacheAction<Snowball>();
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = "Snowball"; PaletteName = "snowballPalette";
        DefaultDirection = Direction.LEFT; SetAnimationNames("Dust");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter; age = 0;
        KillOnOffscreen = false; CheckCollisionWithSolidSprites = false; Animating = false; Visible = false;
        SetCurrentAnimationByName("Dust");
    }
    protected override void OnThink()
    {
        base.OnThink(); if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        if (++age > 8) { Kill(); return; }
        Visible = unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) < Engine.Camera.Width.Floor() + 64
            && unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) < Engine.Camera.Height.Floor() + 32;
    }
    protected override void DoPhysics() { }
}
