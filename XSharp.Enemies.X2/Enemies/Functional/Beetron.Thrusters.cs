using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class Beetron
{
    [NamedSnapshotOnly] private byte jetDirection;

    // $07:D25F and D2A3 only replace the jet script on an edge. Repeating
    // the request every visit would hold the first pose indefinitely.
    private void SelectJet(bool up)
    {
        byte selector = up ? (byte)1 : (byte)0;
        if (selector == jetDirection) return;
        jetDirection = selector;
        secondCompanion?.Target?.Request((byte)(0x0C + selector));
    }

    // $07:D5B3 hides the first partner on even visits after gravity starts.
    internal bool ShowDrill => flightPhase != FlightPhase.Falling || phaseUpdatesRemaining == FallUpdates ||
        (X2EnemyFactories.EnsureDispatcher(Engine).CurrentLogicCounter & 1) != 0;
}

public sealed partial class X2BeetronCompanion
{
    [NamedSnapshotOnly] private BeetronPartnerAnimation? pose;
    [NamedSnapshotOnly] private byte requested;

    [Precache]
    internal static void Precache() { }

    internal int Cell => pose?.Frame ?? IdleCell;
    internal int ClockRemaining => pose?.Remaining ?? Remaining;
    internal void Request(byte selector) => requested = selector;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Beetron.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    partial void SetupCompanionArt()
    {
        pose = null;
        requested = 0;
        Tracking = false;
        Direction = Direction.RIGHT;
        Visible = Animating = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        SetCurrentAnimationByName("Original", IdleCell);
    }

    partial void AdvanceCompanionArt()
    {
        if (!Tracking)
        {
            SetCurrentAnimationByName("Original", IdleCell);
            return;
        }
        if (pose == null)
        {
            // Retain a waiting slot's clock and the second jet cell, including
            // the case where an imported cell expires on the wake-up visit.
            pose = new BeetronPartnerAnimation();
            pose.Set(alternating ? (byte)0x0C : (byte)0x08);
            int elapsed = (secondCell ? 2 : 0) + (alternating ? 2 : 16) - Remaining;
            for (int i = 0; i < elapsed; i++) pose.Advance();
        }

        // $03:EB98..EBAF consumes a request instead of advancing that visit.
        if (requested != 0)
        {
            pose.Set(requested);
            requested = 0;
        }
        else pose.Advance();
        SetCurrentAnimationByName("Original", pose.Frame);
        Tracking = alternating || owner!.Target.ShowDrill;
        Visible = Tracking &&
            X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    protected override void DoPhysics() { }
}

// Group $32, $2F:E762. The two eleven-visit cells in programs three
// and four gate the forward and reverse transitions independently.
[XSharp.Serialization.Serializable]
internal sealed class BeetronBodyAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript[] Scripts =
    [
        new(0xE796, [new(16, 128, 0)], 0),
        new(0xE79B, [new(5, 0, 5), new(5, 0, 1), new(6, 0, 2), new(4, 0, 3), new(3, 0, 2), new(14, 128, 3)], 0),
        new(0xE7AF, [new(5, 0, 3), new(5, 0, 2), new(5, 0, 1), new(22, 128, 5)], 0),
        new(0xE7BD, [new(11, 0, 0), new(11, 0, 4), new(27, 128, 5)], 0),
        new(0xE7C8, [new(11, 0, 5), new(11, 0, 4), new(16, 128, 0)], 0),
        new(0xE7D3, [new(5, 0, 3), new(4, 0, 6), new(16, 128, 3)], 0),
        new(0xE7DE, [new(6, 0, 3), new(4, 0, 7), new(16, 128, 3)], 0),
        new(0xE7E9, [new(16, 0, 8), new(5, 0, 9), new(5, 0, 10), new(5, 128, 11)], 1)
    ];

    protected override X2AnimationScript Script(byte id) => Scripts[id];
}

// Group $32, $2F:E762, selectors $08..$10. The ramp scripts repeat only
// their trailing poses. Entries use the checked-in native animation graph.
[XSharp.Serialization.Serializable]
internal sealed class BeetronPartnerAnimation : X2AnimationCursor
{
    private static readonly X2AnimationScript[] Scripts =
    [
        new(0xE7F7, [new(16, 128, 12)], 0),
        new(0xE7FC,
        [
            new(5, 0, 12), new(5, 0, 13), new(5, 0, 14), new(4, 0, 15), new(4, 0, 12), new(4, 0, 13),
            new(3, 0, 14), new(3, 0, 15), new(2, 0, 16), new(2, 0, 17), new(2, 0, 18), new(2, 128, 19)
        ], 8),
        new(0xE822, [new(1, 0, 16), new(1, 0, 17), new(1, 0, 18), new(1, 128, 19)], 0),
        new(0xE830,
        [
            new(2, 0, 16), new(2, 0, 17), new(3, 0, 18), new(3, 0, 19), new(3, 0, 12), new(4, 0, 13),
            new(4, 0, 14), new(5, 0, 15), new(16, 128, 12)
        ], 8),
        new(0xE84D, [new(2, 0, 20), new(2, 128, 21)], 0),
        new(0xE855,
        [
            new(2, 0, 20), new(2, 0, 21), new(2, 0, 22), new(2, 0, 23), new(2, 0, 22), new(2, 0, 23),
            new(2, 128, 22)
        ], 0),
        new(0xE86C,
        [
            new(2, 0, 26), new(2, 0, 27), new(2, 0, 28), new(2, 0, 29), new(2, 0, 28), new(2, 0, 29),
            new(2, 128, 28)
        ], 0),
        new(0xE883,
        [
            new(2, 0, 20), new(2, 0, 21), new(2, 0, 20), new(2, 0, 21), new(2, 0, 24), new(2, 0, 25),
            new(2, 0, 24), new(2, 0, 25), new(2, 0, 24), new(2, 0, 25), new(2, 0, 26), new(2, 0, 27),
            new(2, 0, 26), new(2, 0, 27), new(2, 0, 26), new(2, 0, 27), new(2, 0, 26), new(2, 0, 27),
            new(2, 0, 26), new(2, 0, 27), new(2, 0, 26), new(2, 0, 27), new(2, 0, 26), new(2, 128, 27)
        ], 22),
        new(0xE8CD,
        [
            new(2, 0, 26), new(2, 0, 27), new(2, 0, 26), new(2, 0, 27), new(2, 0, 24), new(2, 0, 25),
            new(2, 0, 24), new(2, 0, 25), new(2, 0, 24), new(2, 0, 25), new(2, 0, 20), new(2, 0, 21),
            new(2, 0, 20), new(2, 0, 21), new(2, 0, 20), new(2, 0, 21), new(2, 0, 20), new(2, 128, 21)
        ], 16),
    ];

    protected override X2AnimationScript Script(byte id) => Scripts[id - 8];
}
