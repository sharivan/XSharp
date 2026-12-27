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
    public void BattonBone() => controllers += 27000;
    public void StationaryController() => controllers += 8000;
    public void Shot(int parts, int x) => shots.Shot(parts, x);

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
