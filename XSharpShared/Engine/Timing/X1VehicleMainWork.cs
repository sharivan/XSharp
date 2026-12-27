using System;

namespace XSharp.Engine.Timing;

/// <summary>Extra X1 main-task work while X and the vacant armor are dispatched
/// separately. The OAM cursor measurement is in docs/parity/penguin-stage-ride-armor/main-task.md.</summary>
public struct X1VehicleMainWork
{
    private X1HighwayMainWork sprites;
    private int clocks, receivers;

    public bool HasVacantArmor { readonly get; private set; }

    // $83:8000 continues even after $83:8670 releases X. The following
    // four $4A images cover fall, the landing sequence and the empty body.
    // Each pair is a signed Y offset and a count, as in the highway wreck.
    public void Armor(int image, int x, int y, int damageCooldown)
    {
        switch (image)
        {
            case 12:
                Body(x, y, damageCooldown, [(-24, 5), (-18, 1), (-16, 2), (-14, 2), (-8, 7), (-6, 3),
                    (0, 4), (2, 4), (8, 1), (10, 4), (16, 1), (18, 4), (26, 3)]);
                break;
            case 26:
                Body(x, y, damageCooldown, [(-9, 5), (-3, 1), (-1, 2), (1, 2), (7, 6), (9, 4),
                    (15, 5), (17, 2), (23, 2), (25, 6), (31, 1)]);
                break;
            case 27:
                Body(x, y, damageCooldown, [(-14, 5), (-8, 1), (-6, 2), (-4, 2), (2, 6), (4, 3),
                    (9, 2), (10, 4), (12, 3), (15, 1), (17, 2), (18, 1), (25, 6), (26, 1)]);
                break;
            case 28:
                Body(x, y, damageCooldown, [(-18, 5), (-12, 1), (-10, 2), (-8, 2), (-2, 6),
                    (0, 1), (1, 2), (6, 6), (9, 3), (14, 1), (17, 2), (22, 1), (25, 6)]);
                break;
        }
    }

    private void Body(int x, int y, int damageCooldown, ReadOnlySpan<(int Offset, int Count)> rows)
    {
        HasVacantArmor = true;
        // Aggregate incremental cost of the split controllers, measured
        // before completing X's assembly. Includes the armor terrain pass.
        clocks += 34000;
        // $83:8100 tests +26 bit zero before calling $82:808F.
        if ((damageCooldown & 1) != 0 || x is < -96 or >= 352 || y is < -80 or >= 304)
            return;
        int accepted = 0;
        foreach (var (offset, count) in rows)
        {
            if (y + offset is >= -15 and < 224)
                accepted += count;
            else
                clocks += count * 1100;
        }
        sprites.Submit(accepted, x);
    }

    // $83:F9F4..FA32 follows the vehicle independently of its blink.
    // Only an admitted, initialized follower can reach this dispatch.
    public void DamageFlash(int image, int x, bool visible)
    {
        clocks += 1500;
        if (visible)
            sprites.Submit(image == 39 ? 4 : 6, x);
    }

    public void AirLegs(int image, int x)
    {
        // $80:D68B visits the extra $5F list independently of X's $00.
        int parts = image switch
        {
            0x17 or 0x1A or 0x20 or 0x23 or 0x2B or 0x30 => 1,
            0x18 or 0x19 or 0x1B or 0x21 or 0x22 or 0x24 or 0x2A or 0x2F => 4,
            _ => 0
        };
        if (parts != 0)
            sprites.Submit(parts, x);
    }

    internal const int HiddenIglooClocks = 5000;

    internal static bool IglooVisible(int previousX, int previousY) =>
        previousX is >= -32 and < 288 && previousY is >= -16 and < 240;

    public void Igloo(int x, int previousX, int previousY)
    {
        // $87:E3F9 counts $3A records even off screen. $84:9B53
        // skips the weapon scan when the viewport flag is clear.
        clocks += HiddenIglooClocks;
        // $82:80B4 runs before the camera. The OAM walk uses the new camera.
        if (IglooVisible(previousX, previousY))
        {
            clocks += 1700;
            receivers++;
            sprites.Submit(1, x); // $94 image 6
        }
    }

    public void Tombot(int phase, int image, int x, bool visible)
    {
        // $83:E404. During takeoff $83:E53B also integrates acceleration.
        clocks += phase == 4 ? 8200 : 7000;
        if (!visible)
            return;
        receivers++;
        ReadOnlySpan<byte> parts = [18, 20, 22, 22, 20, 12, 12, 12, 7, 10, 10, 9, 5, 10, 10, 10, 4, 10, 10, 9, 5, 3, 3, 6];
        if ((uint)image < parts.Length)
            sprites.Submit(parts[image], x);
    }

    public void TakeoffDust(int image, int x, bool visible)
    {
        clocks += 2400; // $82:F935
        if (visible)
            sprites.Submit(image == 31 ? 2 : 1, x);
    }

    public void TombotLoad(int image, int x, bool visible)
    {
        clocks += 2500;
        if (visible)
            sprites.Submit(image == 23 ? 6 : 3, x);
    }

    public readonly int ExtraClocks(in X1JammingerMainWork stage, int priorTiles) =>
        clocks + sprites.Clocks(0, 0) + stage.ExtraClocks(priorTiles, receivers);

    public readonly bool Overruns(in X1JammingerMainWork stage, int columns, int playerParts, int priorTiles)
    {
        if (!HasVacantArmor)
            return false;
        var quiet = new X1HighwayWork(columns, playerParts, false, false, 0, 0, 0, 0);
        return ExtraClocks(stage, priorTiles) > quiet.Available;
    }
}
