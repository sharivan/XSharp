using System;

namespace XSharp.Engine.Timing;

/// <summary>Estimated extra work of X1 highway Crushers, falling decks, road collapses and cars. This
/// models main-task dispatch pressure, independently of task $60 decoding.
/// See docs/parity/x1-intro/highway-graphics.md for scope and calibration.</summary>
public struct X1HighwayMainWork
{
    private int clocks, actors, shots, bodies, submissions, wreckClocks;
    private bool wreck, deck;

    public readonly bool FallingDeck => wreck && deck;
    public bool HasRoadAttacker { readonly get; private set; }
    public bool CollapsingRoad { readonly get; private set; }

    // The controllers, collision sweeps and OBJ list are run even without
    // a host renderer. Rates are incremental over an ordinary stage dispatch.
    public readonly int Clocks(int columns, int priorTiles) =>
        submissions + 20300 * columns + 256 * priorTiles +
        (FallingDeck ? wreckClocks : clocks + 1270 * shots * actors);

    public readonly bool Overruns(int columns, int priorTiles) =>
        (bodies != 0 || FallingDeck || CollapsingRoad || HasRoadAttacker) && Clocks(columns, priorTiles) > X1HighwayWork.DispatchBudget;

    // $80:D6A7..D76A still visits rejected parts. Approximate the fraction
    // of a multi-part assembly that makes it past the horizontal tests,
    // in 32nds. This estimate never changes the sprite or its hit box.
    private static int Submission(int parts, int x)
    {
        int fraction = parts <= 4 ? (x is >= -16 and < 255 ? 32 : 0)
            : System.Math.Clamp(System.Math.Min((x + 32) * 32 / 24, 275 - x), 0, 32);
        return 1800 + parts * 970 + parts * fraction * (1640 - 970) / 32;
    }

    public void Submit(int parts, int x) => submissions += Submission(parts, x);

    // The two encounters have different controller costs. Only the submission
    // cost of the other sprites is shared. Keep the Crusher estimate unchanged.
    public void Explosion(long age, int x, bool visible)
    {
        clocks += Submission(4, x);
        if (visible)
        {
            // $AF:A85D, assembly $08, images 05,06,05,07,08,09,0A,0B,0D.
            int parts = age switch { >= 6 and <= 8 => 5, 18 or 19 => 6, >= 20 => 2, _ => 4 };
            wreckClocks += Submission(parts, x);
        }
    }

    // $81:EEB2 enqueues before testing the termination marker. The last
    // two pieces are still visited on the dispatch that frees the slot.
    public void BeeRetiredExplosions(int count) => wreckClocks += count * Submission(2, 128);

    // $80:D6A7..D7CD. The detached rotor and falling hull can still be
    // submitted with every part clipped vertically. Each pair below gives
    // the signed Y offset and multiplicity in the respective OBJ recipe.
    private void BeeAssembly(int x, int y, ReadOnlySpan<(int Offset, int Count)> rows)
    {
        int accepted = 0, rejected = 0;
        foreach (var (offset, count) in rows)
        {
            if (y + offset is >= -15 and < 224)
                accepted += count;
            else
                rejected += count;
        }
        wreckClocks += Submission(accepted, x) + rejected * 1100;
    }

    public void BeeRotor(int image, int y)
    {
        switch (image) // Assembly $36
        {
            case 0: BeeAssembly(128, y, [(-52, 6), (-49, 2), (-44, 2), (-41, 2)]); break;
            case 1 or 3: BeeAssembly(128, y, [(-51, 4), (-50, 3), (-42, 2)]); break;
            case 2: BeeAssembly(128, y, [(-49, 2), (-41, 2)]); break;
        }
    }

    public void BeeWreck(int x, int y, bool movedHorizontally)
    {
        wreck = true;
        // Incremental controller and collision work for the falling pair.
        // $82:BD58 can shift the wreck one pixel, triggering three extra
        // terrain queries at $84:92AC even when the OBJ count is unchanged.
        wreckClocks += 49500 + (movedHorizontally ? 8000 : 0);
        BeeAssembly(x, y, [(-32, 8), (-16, 7), (0, 7), (11, 2), (12, 1), (13, 1),
            (15, 1), (16, 3), (19, 1), (22, 2), (24, 1), (26, 2)]); // $2F/$11
    }

    public void BeeDeck(int x, int y)
    {
        deck = true;
        BeeAssembly(x, y, [(-24, 14), (-8, 14), (8, 14)]); // $27/$00
    }

    public void BeeDeckLanding()
    {
        // $82:E68D queues a map patch, two impacts and nine debris actors.
        // The debris can all retire before the end of that same update.
        deck = true;
        wreckClocks += 140000;
    }

    public void BeePlayer(bool movedHorizontally, bool enteringMotion)
    {
        // $81:9D67 shares the horizontal probe path. Starting pre-walk or
        // walk also runs $81:9934 and the animation setup at $84:8F07.
        if (movedHorizontally)
            wreckClocks += 8000;
        if (enteringMotion)
            wreckClocks += 3000;
    }

    // $84:8182 splits a row at a 256-pixel page boundary. All highway
    // edits have four rows and span at most eight 16-pixel cells.
    internal static int PatchSegments(int left, int width) =>
        (left & 0xF0) + width * 16 > 256 ? 8 : 4;

    public void CollapsePatch(int left, int width)
    {
        // Approximate master clocks at $84:8011, $84:8107 and $84:8241.
        // Row setup includes the first segment. A split adds only a header.
        CollapsingRoad = true;
        clocks += 1000 + 3160 * 4 + 4034 * 4 * width + 2030 * (PatchSegments(left, width) - 4);
    }

    public void RoadSection(int x, bool falling)
    {
        clocks += 1400; // $82:E727 also dispatches neighboring, hidden sections.
        if (falling)
        {
            clocks += 18500; // $82:E79A, contact and support checks
            Submit(10, x); // $37/00
        }
    }

    public void RoadEffect(int x, bool visible, bool chip, int image, int? allocatedSlot)
    {
        // $82:F63E integrates on both draw phases. $82:EA5C searches the
        // pool from slot zero for each new piece, even when it stays hidden.
        clocks += 1554;
        if (allocatedSlot is int slot)
            clocks += 2466 + slot * 142;
        if (!visible)
            return;
        clocks += 790;
        if (chip)
            Submit(1, x);
        else
        {
            ReadOnlySpan<byte> parts = [4, 4, 6, 6, 6, 2, 2]; // $17/08..0E
            if ((uint)(image - 8) < parts.Length)
                Submit(parts[image - 8], x);
        }
    }

    public void BombBeen(int x, bool bomb, bool dropping = false)
    {
        clocks += 7000;
        if (x is >= -32 and < 288)
            Submit(bomb ? 3 : dropping ? 13 : 10, x);
    }

    public void Carrier(bool patrol)
    {
        bodies++;
        actors++;
        clocks += 10100;
        if (patrol)
            clocks += 18300; // $82:97A0 patrol, including terrain collision
    }

    public void Head(bool drilling)
    {
        actors++;
        clocks += 7100;
        if (drilling)
            clocks += 8100;
    }

    public void GunVolt(int image, int x)
    {
        actors++;
        clocks += 12700;
        ReadOnlySpan<byte> counts = [37, 37, 38, 38, 37, 37, 36, 36, 36, 34, 32, 34, 34];
        Submit((uint)image < counts.Length ? counts[image] : 37, x);
    }

    public void Shot(int parts, int x)
    {
        shots++;
        clocks += 4700;
        Submit(parts, x);
    }

    // $81:D551 updates both halves of each car. Each has its own OBJ
    // submission, including the shell of a car that has lost its driver.
    private void RoadAssembly(int image, int x)
    {
        // Assembly $1F, low seven bits of the image number.
        ReadOnlySpan<byte> parts = [18, 14, 10, 10, 21, 25, 25, 25, 25, 21, 21, 21, 28, 24, 9, 9, 9, 4, 4, 6, 4, 4, 2, 2, 2, 2, 1, 11, 11, 34, 13, 1, 6, 5, 6, 5, 7];
        if ((uint)image < parts.Length)
            Submit(parts[image], x);
    }

    public void RoadAttacker(int x, int phase, bool passenger, int wheels, int shell)
    {
        HasRoadAttacker = true;
        clocks += phase switch { 2 => 25000, 4 => 26800, 6 => 14000, 8 => 6500, _ => 6200 };
        if (passenger && phase is 4 or 6)
            clocks += 8000;
        RoadAssembly(wheels, x);
        RoadAssembly(shell, x);
    }

    public void RoadShot(int x)
    {
        clocks += 3800;
        Submit(2, x);
    }

    public void RoadDebris(int x, int image, bool visible, int? allocatedSlot)
    {
        clocks += 1600;
        if (visible)
        {
            clocks += 450;
            RoadAssembly(image, x);
        }
        if (allocatedSlot is int slot)
            clocks += 2800 + 140 * slot;
    }

    public void RoadPlayer(bool walking, bool falling, bool charging)
    {
        if (walking)
            clocks += 8000;
        else if (falling)
            clocks += 5200;
        if (charging)
            clocks += 7400;
    }

    public void Link() => clocks += 1725;

    public void Debris(bool visible, int? allocatedSlot)
    {
        clocks += 1525;
        if (visible)
            clocks += 450;
        // $82:82D3 searches from slot zero for each individual reservation.
        if (allocatedSlot is int slot)
            clocks += 1600 + 140 * slot;
    }

    // $82:89B9..8B62. The center probes overlap the drill work above.
    // Rebuilding a broken neighbor takes three *additional* map lookups.
    public void BreakTerrain(int columns, int neighbors) => clocks += 7200 * columns + 9950 * neighbors;
}
