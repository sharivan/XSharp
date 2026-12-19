using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public enum InstallerPattern
{
    EntranceStack, TallStack, SplitPair, BreakablePair, RightSlide, LeftSlidePair, TwinStacks,
    LowerLeft, LowerRight, LowerExit, InstalledSolid, InstalledBreakable, Inactive
}

internal enum InstallerPhase
{
    Waiting, Preparing, Right, Left, Falling, StartPause, Pausing, StartLock, Locking, Installed, Retired, Inactive
}

/// <summary>X2 USA $2A:C807. The route owns all movement, including the fractional
/// coordinates retained by integer-only snaps and block replacement.</summary>
[XSharp.Serialization.Serializable]
internal sealed class InstallerMotion
{
    internal readonly record struct Update(bool Impact = false, bool Replaced = false);
    private readonly record struct Move(InstallerPhase Phase, int Target);
    private sealed record Block(int X, int Y, bool Breakable, Move[] Moves);
    private sealed record Route(int EventX, int EventY, int TriggerX, Block[] Blocks);
    private static Move Left(int x) => new(InstallerPhase.Left, x);
    private static Move Right(int x) => new(InstallerPhase.Right, x);
    private static Move Down(int y) => new(InstallerPhase.Falling, y);

    // $06:D16E gates, $06:D182 routes. The translation anchor is the stage 05 event,
    // which need not coincide with the first moving block. Y bit 15 enables shot damage.
    private static readonly Route[] Routes =
    [
        new(1816, 424, 1760,
        [
            new(1816, 424, false, [Right(1976), Down(472)]),
            new(2072, 328, false, [Left(2024), Down(472)]),
            new(1976, 280, false, [Down(424)]),
            new(2024, 280, false, [Down(424)]),
            new(2024, 232, true, [Down(376)])
        ]),
        new(2120, 328, 2072,
        [
            new(2120, 328, false, [Right(2168), Down(472)]),
            new(2216, 280, false, [Down(472)]),
            new(2216, 232, false, [Down(424)]),
            new(2216, 232, false, [Down(376)]),
            new(2216, 232, true, [Down(328)])
        ]),
        new(2312, 280, 2320,
        [
            new(2312, 280, false, [Down(392), Left(2280)]),
            new(2424, 392, false, [Left(2328)])
        ]),
        new(2424, 392, 2408,
        [
            new(2584, 392, true, [Left(2424)]),
            new(2312, 232, true, [Down(344), Right(2376), Down(392)])
        ]),
        new(2648, 296, 2696, [new(2648, 296, false, [Down(392), Right(2744)])]),
        new(2648, 296, 2696,
        [
            new(2744, 296, false, [Down(440)]),
            new(2840, 296, true, [Down(392), Left(2792)])
        ]),
        new(2968, 296, 2912,
        [
            new(2968, 296, false, [Down(472)]),
            new(3016, 296, false, [Down(472)]),
            new(3016, 248, false, [Down(424)]),
            new(2968, 248, false, [Down(424)]),
            new(2968, 248, false, [Down(376)]),
            new(3016, 248, false, [Down(376)]),
            new(3224, 296, false, [Down(440), Right(3320), Down(616)])
        ]),
        new(6568, 1304, 6480, [new(6568, 1320, false, [Down(1464), Left(6488), Down(1640)])]),
        new(6616, 1304, 6656, [new(6616, 1320, false, [Down(1464), Right(6696), Down(1640)])]),
        new(7080, 1464, 7004, [new(7080, 1464, false, [Left(6984), Down(1640)])])
    ];

    private InstallerPattern pattern;
    private int offsetX, offsetY, block, move, timer;
    private Route CurrentRoute => Routes[(int) pattern];
    private Block CurrentBlock => CurrentRoute.Blocks[block];
    private Move CurrentMove => CurrentBlock.Moves[move];

    internal InstallerPhase Phase { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal bool Breakable { get; private set; }
    internal int RetireAtX { get; private set; }
    internal int Frame => Phase == InstallerPhase.Locking ? 3 + System.Math.Min(4, timer / 2) : 0;

    internal void Reset(InstallerPattern pattern, Vector placement, int installedExit = int.MaxValue)
    {
        this.pattern = pattern;
        Origin = placement;
        Velocity = Vector.NULL_VECTOR;
        block = move = timer = 0;
        RetireAtX = installedExit;
        if ((uint) pattern >= Routes.Length)
        {
            Breakable = pattern == InstallerPattern.InstalledBreakable;
            Phase = pattern is InstallerPattern.InstalledSolid or InstallerPattern.InstalledBreakable
                ? InstallerPhase.Installed : InstallerPhase.Inactive;
            return;
        }

        offsetX = placement.X.Floor() - CurrentRoute.EventX;
        offsetY = placement.Y.Floor() - CurrentRoute.EventY;
        RetireAtX = (int) pattern < 7 ? offsetX + 0xE20 : int.MaxValue;
        StartBlock();
        Phase = InstallerPhase.Waiting;
    }

    private void StartBlock()
    {
        Origin += (offsetX + CurrentBlock.X - Origin.X.Floor(), offsetY + CurrentBlock.Y - Origin.Y.Floor());
        Breakable = CurrentBlock.Breakable;
        move = 0;
        Phase = InstallerPhase.Preparing;
    }

    internal Update Advance(int? playerX)
    {
        // $2A:CB5C is checked before dispatch, including while waiting.
        if (playerX >= RetireAtX)
            Phase = InstallerPhase.Retired;
        switch (Phase)
        {
            case InstallerPhase.Waiting:
                if (playerX > offsetX + CurrentRoute.TriggerX)
                    Phase = InstallerPhase.Preparing;
                break;
            case InstallerPhase.Preparing:
                Phase = CurrentMove.Phase;
                Velocity = Phase == InstallerPhase.Falling ? new Vector(0, 2)
                    : new Vector(Phase == InstallerPhase.Right ? 2.5 : -2.5, Velocity.Y);
                break;
            case InstallerPhase.Right:
            case InstallerPhase.Left:
                // $00:D9E3 integrates only X. The leftward comparison accepts equality.
                Origin += (Velocity.X, 0);
                int x = offsetX + CurrentMove.Target;
                if (Phase == InstallerPhase.Right ? Origin.X.Floor() > x : Origin.X.Floor() <= x)
                {
                    Origin += (x - Origin.X.Floor(), 0);
                    FinishMove();
                }
                break;
            case InstallerPhase.Falling:
                // $00:D919 applies gravity before integration, with positive Y down in the host.
                Velocity += (0, 0.25);
                Origin += Velocity;
                int y = offsetY + CurrentMove.Target;
                if (Origin.Y.Floor() > y)
                {
                    Origin += (0, y - Origin.Y.Floor());
                    FinishMove();
                }
                break;
            case InstallerPhase.StartPause:
                timer = 8;
                Phase = InstallerPhase.Pausing;
                break;
            case InstallerPhase.Pausing:
                if (--timer == 0)
                    Phase = InstallerPhase.Preparing;
                break;
            case InstallerPhase.StartLock:
                timer = 0;
                Phase = InstallerPhase.Locking;
                return new(Impact: true);
            case InstallerPhase.Locking:
                // $2F:CF4F selector 1 holds frames 3..7 for two updates each.
                // $2A:C9B0 samples the following frame-7 marker before advancing.
                if (++timer <= 10)
                    break;
                if (++block < CurrentRoute.Blocks.Length)
                {
                    StartBlock();
                    return new(Replaced: true);
                }
                Phase = InstallerPhase.Installed;
                Velocity = Vector.NULL_VECTOR;
                break;
        }
        return default;
    }

    private void FinishMove()
    {
        Phase = ++move < CurrentBlock.Moves.Length ? InstallerPhase.StartPause : InstallerPhase.StartLock;
    }
}
