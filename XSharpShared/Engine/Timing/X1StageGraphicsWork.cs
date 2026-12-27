namespace XSharp.Engine.Timing;

/// <summary>Extra controller work measured during X1 stage 08 object loads.
/// The existing decoder models transfer pressure, scroll and X's current pose.
/// The units are estimated master clocks, independent of host rendering.</summary>
public struct X1StageGraphicsWork
{
    private int controllers;
    private X1HighwayMainWork shots;

    // Relative to the quiet slice. Include pursuit, collision, OBJ submission
    // and the bat's accompanying effects in a single estimate. Stationary
    // controllers still dispatch when the camera leaves their placements.
    public void BattonBone() => controllers += 34000;
    public void StationaryController() => controllers += 8000;

    // $81:B546 resumes late. The first interrupted $61 span covers 20
    // groups and 112 literals (40,560 clocks) plus the 5,000-clock launch.
    public static X1HighwayWork DoorMusicReturn => new()
    {
        MainClocks = X1HighwayWork.DispatchBudget - 46000
    };

    public void Shot(int parts, int x)
    {
        // A clipped lemon still visits the shot controller and the part
        // rejection path. The measured mean of 5,744 clocks on stage 08
        // supports those two terms without a separate list setup.
        if (parts == 1 && (x < -16 || x >= 255))
            controllers += 4700 + 970;
        else
            shots.Shot(parts, x);
    }

    // $AF:AB60, assembly $0E. Image zero loads 16 tiles on entry,
    // including the two consecutive entries at $AB66 and $AB69.
    // Image one uses six pieces without another upload.
    public static (int Parts, int Tiles) SemiChargeImpactPose(int remaining) => remaining switch
    {
        10 or 4 or 2 => (4, 16),
        9 or 3 or 1 => (4, 0),
        _ => (6, 0)
    };

    // $AF:A4BB and $AF:A4C9. Entry consumes one tick of the first
    // two-tick cell. A repeated image still requests DMA on reload.
    public static (int Parts, int Tiles) GroundDashPose(int age, bool postDash)
    {
        if (age < 1)
            return (8, 0);
        if (postDash)
            return (5, age <= 2 ? 32 : 0);
        return age switch
        {
            1 => (5, 32),
            2 or 3 => (4, 32),
            _ => (1, (age & 1) == 0 ? 32 : 0)
        };
    }

    public readonly X1HighwayWork Measure(int previousX, int previousY, int x, int y,
        int playerParts, bool charging, bool falling, int tileRequests)
    {
        // The foreground and half-speed background can both stream a row
        // or column on this update. The camera event band uses a different grid.
        int changes = X1HighwayWork.ChangedColumns(previousX, x) + X1HighwayWork.ChangedColumns(previousY, y);
        return new X1HighwayWork(changes, playerParts, charging, falling, 0, 0, 0, tileRequests)
        {
            AdditionalClocks = controllers + shots.Clocks(0, 0)
        };
    }
}
