using System;

namespace XSharp.Engine.Timing;

/// <summary>Incremental master clocks for a pass with a Snow Shooter or Snowball.
/// See docs/parity/x1-penguin-end-boundary.md for the paths and margins.</summary>
public struct X1SnowMainWork
{
    private X1HighwayMainWork sprites;
    private int clocks, receivers, weaponChecks, bodies, censuses;
    private int stageServices;

    public bool HasBody { readonly get; private set; }

    public readonly int Clocks(in X1JammingerMainWork stage, in X1VehicleMainWork vehicle, int priorTiles) =>
        vehicle.ExtraClocks(stage, priorTiles) + sprites.Clocks(0, 0) +
        clocks + receivers * weaponChecks + 106 * censuses * bodies;

    public readonly bool Overruns(in X1JammingerMainWork stage, in X1VehicleMainWork vehicle, int priorTiles) =>
        HasBody && Clocks(stage, vehicle, priorTiles) > X1HighwayWork.DispatchBudget;

    // The normal estimate above covers an interrupted OBJ pass. In the
    // smaller post-yield window the task has already saved its cursor.
    // The scheduler has not yet cleared $0B9D. Charge the remaining stage
    // services against that deadline without suspending the OBJ worker.
    public readonly int DispatchClocks(in X1JammingerMainWork stage, in X1VehicleMainWork vehicle, int priorTiles) =>
        Clocks(stage, vehicle, priorTiles) + stageServices;

    public readonly bool MissesDispatch(in X1JammingerMainWork stage, in X1VehicleMainWork vehicle, int priorTiles) =>
        HasBody && stageServices != 0 && DispatchClocks(stage, vehicle, priorTiles) > X1HighwayWork.DispatchBudget;

    // Marginal costs over a vacant slot. See test_x1_snow_scheduler.py.
    // $81:DF70..E04A includes three floor probes and the collection branch.
    // $80:D585 still submits the final image on collection.
    public void FallingAmmo(bool collected) => stageServices += collected ? 21568 : 20014;

    // $81:E6FD performs the door's ordinary pre-contact test.
    public void ClosedDoor() => stageServices += 3096;

    // $81:F69B visits both in-range and inactive camera controllers.
    public void CameraRegion(bool applies) => stageServices += applies ? 1928 : 1262;

    // $80:DCF1 commits a new link and finds a free event record.
    public void AdmitCheckpoint() => stageServices += 1844;

    // $80:B636/B656 enqueue one pair for each changed 8-pixel band.
    // The 16-cell column and 18-cell row take different layout branches.
    public static int Scroll(int oldLeft, int oldTop, int left, int top)
    {
        int cost = 0;
        for (int shift = 0; shift <= 1; shift++) // foreground and half-speed background
        {
            int x = left >> shift, y = top >> shift;
            // $B645 and $B665 add the far edge displacement before building.
            if (x >> 3 != oldLeft >> (3 + shift))
                cost += (left > oldLeft ? 24560 : 24524) + ((y & 0xF0) != 0 ? 900 : 0);
            if (y >> 3 != oldTop >> (3 + shift))
                cost += (top > oldTop ? 30076 : 30040) + ((x & 0xF0) == 0xF0 ? 1818 : 0);
        }
        return cost;
    }

    public void Camera(int oldLeft, int oldTop, int left, int top) =>
        clocks += Scroll(oldLeft, oldTop, left, top);

    public void Player(int parts, int tiles, bool falling, bool rising)
    {
        // $81:9D5D uses the same terrain service as a rolling actor.
        // A center floor contact is in the ordinary dispatch budget.
        clocks += 2000 * parts + (falling ? 10010 - 4296 : rising ? 8782 - 4296 : 0);
        // $84:8FDE sets up this upload. The previous tiles occupy the bus separately.
        if (tiles > 0)
            clocks += 1528 + 972 * ((tiles - 1) / 16);
    }

    // $87:DE93. A hidden body still updates but skips the descriptor scan.
    public void Shooter(int phase, int image, int x, bool visible)
    {
        HasBody = true;
        bodies++;
        clocks += phase == 4 ? 6462 : 6304;
        if (!visible)
            return;
        receivers++;
        ReadOnlySpan<byte> parts = [10, 10, 11, 13, 15, 12, 14, 14, 10, 10]; // $88
        if ((uint)image < parts.Length)
            sprites.Submit(parts[image], x);
    }

    // $87:E11F/E167 and $84:91BE. $84:92AC compares integer X before
    // visiting three side probes. A subpixel change alone skips them.
    public void Ball(int image, int x, bool visible, bool moved, bool grounded, bool rolling)
    {
        HasBody = true;
        bodies++;
        clocks += (rolling ? 7714 : 7390) + 462 + (moved ? 9106 : 220) + (grounded ? 4296 : 10010);
        if (!visible)
            return;
        receivers++;
        ReadOnlySpan<byte> parts = [6, 6, 6, 4, 4, 4, 13, 18, 13]; // $8B
        if ((uint)image < parts.Length)
            sprites.Submit(parts[image], x);
    }

    public void Projectile(int x, bool visible)
    {
        clocks += 4786;
        if (visible)
            sprites.Submit(1, x);
    }

    public void Dust(int x, bool visible)
    {
        clocks += 1400;
        if (visible)
            sprites.Submit(1, x);
    }

    public void Debris(int image, int x, bool visible)
    {
        clocks += 2400;
        if (visible)
            sprites.Submit(image switch { 9 => 4, 10 or 11 => 2, _ => 1 }, x);
    }

    public void Charge(int image, int x)
    {
        sprites.RoadPlayer(false, false, true);
        sprites.Submit(System.Math.Min(8, 2 + 2 * (System.Math.Min(image, 21 - image) / 2)), x);
    }

    public void Weapon(bool excluded, int? freshSlot = null)
    {
        // $84:9B5F tests +$30 before trying the horizontal descriptor.
        // The existing shot estimate includes flight and OBJ, not admission.
        weaponChecks += excluded ? 44 : 2026;
        if (freshSlot is int slot)
            clocks += 4800 + 142 * slot;
    }

    // Replace the neighboring-pass averages only for the hidden paths
    // identified at $81:C119 and $87:E3F9. The igloo walks the regular
    // slots in phase 4 even when its own viewport flag is clear.
    public void Flammingle(bool visible, bool testsRange)
    {
        bodies++;
        if (!visible && testsRange)
            clocks += 5268 - X1JammingerMainWork.HiddenFlammingleClocks;
    }

    public void Igloo(int phase, int previousX, int previousY)
    {
        bodies++;
        if (X1VehicleMainWork.IglooVisible(previousX, previousY))
            return;
        if (phase == 4)
        {
            censuses++;
            clocks += 4276 - X1VehicleMainWork.HiddenIglooClocks;
        }
        else if (phase is 2 or 6)
            clocks += 1510 - X1VehicleMainWork.HiddenIglooClocks;
    }
}
