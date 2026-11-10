using System.Text.Json;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Revision-pinned palettes, punch boxes and class-3 damage entries.
/// Source bytes and span hashes live in the embedded control document.</summary>
public static class NativeRideArmorData
{
    private static readonly Tables data = Load();
    public static int PunchDamage => data.PunchDamage;
    public static int DashPunchDamage => data.DashPunchDamage;
    public static int[][] GreenPalette => data.GreenPalette;
    public static Box PunchBox(int phase, Vector origin, int direction)
    {
        var b = data.PunchHitboxes[System.Math.Clamp(phase, 0, 2)];
        int x = direction < 0 ? b[0] : -b[0];
        return new(origin + (x, b[1]), (-b[2], -b[3]), (b[2], b[3]));
    }
    /// <summary>Player weapon 19, $81:A700, uses $86:C02A; these are larger than the enemy's fists.</summary>
    public static Box PlayerPunchBox(int phase, Vector origin, int direction)
    {
        var b = data.PlayerPunchHitboxes[System.Math.Clamp(phase, 0, 2)];
        int x = direction < 0 ? b[0] : -b[0];
        return new(new Vector(origin.X.Floor(), origin.Y.Floor()) + (x, b[1]), (-b[2], -b[3]), (b[2], b[3]));
    }
    private static Tables Load()
    {
        using var stream = typeof(RideArmor).Assembly.GetManifestResourceStream("XSharp.Objects.X1.Assets.Objects.RideArmor.control.json")
            ?? throw new InvalidDataException("Missing Ride Armor source data.");
        var result = JsonSerializer.Deserialize<Tables>(stream) ?? throw new InvalidDataException("Empty Ride Armor data.");
        if (result.RomSha1 != RideArmor.Data.Art.RomSha1 || result.GreenPalette.Length != 16 || result.PunchHitboxes.Length != 3 || result.PlayerPunchHitboxes.Length != 3)
            throw new InvalidDataException("Invalid Ride Armor source revision/tables.");
        return result;
    }
    private sealed class Tables
    {
        public Tables() { }
        public string RomSha1 { get; set; }
        public int PunchDamage { get; set; }
        public int DashPunchDamage { get; set; }
        public int[][] GreenPalette { get; set; } = [];
        public int[][] PunchHitboxes { get; set; } = [];
        public int[][] PlayerPunchHitboxes { get; set; } = [];
    }
}
