using XSharp.Engine.Games;

namespace XSharp.LevelSandbox;

internal static class SandboxArmorOptions
{
    internal static ArmorParts ParseParts(string? value)
    {
        if (value == null || value.Equals("none", StringComparison.OrdinalIgnoreCase))
            return ArmorParts.None;

        if (value.Equals("all", StringComparison.OrdinalIgnoreCase))
            return ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs;

        ArmorParts result = ArmorParts.None;
        foreach (string name in value.Split(',', StringSplitOptions.TrimEntries))
        {
            result |= name.ToLowerInvariant() switch
            {
                "helmet" => ArmorParts.Helmet,
                "body" => ArmorParts.Body,
                "arms" => ArmorParts.Arms,
                "legs" => ArmorParts.Legs,
                _ => throw new ArgumentException(
                    $"Invalid armor part '{name}'. Use --armor=none, --armor=all or a list of helmet,body,arms,legs.")
            };
        }
        return result;
    }
}
