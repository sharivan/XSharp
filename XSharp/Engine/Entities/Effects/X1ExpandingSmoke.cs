using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities.Effects;

// $81:F001 primes the sequence and advances it in the same update.
// The final $FDFF branch returns to the last two-tick entry.
internal readonly record struct X1SmokeFrame(int Age)
{
    internal int Step => Age switch
    {
        < 0 => 0,
        < 15 => Age / 5,
        < 21 => 3 + (Age - 15) / 3,
        < 23 => 5,
        _ => 6
    };
    internal int Cell => Step < 5 ? Step : 5;
    internal int Image => Step < 5 ? Step + 3 : 31;
    internal int Remaining => Age switch
    {
        < 0 => 6,
        < 15 => 5 - Age % 5,
        < 21 => 3 - (Age - 15) % 3,
        _ => 2 - (Age - 21) % 2
    };
    internal int Cursor => 0xAE40 + Step * 3;
    internal int Flags => Step == 6 ? 128 : 0;
    internal bool DustFinished => Flags != 0 && Remaining == 1;
}

/// <summary>Sprite $17, sequence 0 for stationary armor dust and drifting smoke.</summary>
public abstract class X1ExpandingSmoke : Smoke, IX1SmallPoolEffect, ICameraUpdateObserver
{
    public int NativeSlot { get; set; }
    protected virtual bool PrimeWithoutAdvancing => false;
    private int age;
    private X1SmokeFrame Frame => new(age);
    public int Image => Frame.Image;
    public int Remaining => Frame.Remaining;
    public int Cursor => Frame.Cursor;
    public int Flags => Frame.Flags;
    public override byte? OriginalObjectPalette => 2;

    [Precache]
    new internal static void Precache() => Engine.PrecacheEntityAssets<TombotTakeoffDust>();

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "TombotDust";
        PaletteName = null;
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Expand");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = Animating = false;
        age = PrimeWithoutAdvancing ? -1 : 0;
        AdvanceSmoke(true);
    }

    protected override void OnThink()
    {
        base.OnThink();
        age++;
        AdvanceSmoke(false);
    }

    // $81:F051 removes stationary dust when the terminal timer reaches one.
    // The drifting variant instead updates its velocity before submission.
    protected virtual void AdvanceSmoke(bool initial)
    {
        if (Frame.DustFinished)
            Kill();
        else
            ShowSmoke(false);
    }

    protected void ShowSmoke(bool mirror)
    {
        CurrentAnimation.CurrentFrame = Frame.Cell;
        CurrentAnimation.Mirrored = mirror;
        Visible = InX1Viewport();
    }

    // The armor sweep must release slots before the post-camera pass.
    // Its draw decision, however, uses the camera after this frame's scroll.
    void ICameraUpdateObserver.OnCameraUpdated()
    {
        if (!UpdateAfterCamera)
            Visible = InX1Viewport();
    }
}
