using System.Globalization;
using Xunit;

namespace XSharp.Tests;

internal static class PauseNavigationCapture
{
    public static IEnumerable<object[]> Read(int game, int expectedCount)
    {
        string resource = $"Fixtures/x{game}-native-menu-navigation.csv";
        using var reader = new StreamReader(typeof(PauseNavigationCapture).Assembly.GetManifestResourceStream(resource)!);
        if (reader.ReadLine() != "layout,from,button,to,phase,mapped,raw")
            throw new InvalidDataException($"Unexpected header in {resource}.");
        var seen = new HashSet<(string Layout, int From, string Button)>();
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int from = int.Parse(row[1], CultureInfo.InvariantCulture);
            if (row[4] != "2" || !seen.Add((row[0], from, row[2])))
                throw new InvalidDataException($"Inactive or repeated cursor capture in {resource}: {line}");
            yield return [row[0], from, row[2], ushort.Parse(row[6], CultureInfo.InvariantCulture),
                ushort.Parse(row[5], CultureInfo.InvariantCulture), int.Parse(row[3], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture)];
        }
        if (seen.Count != expectedCount)
            throw new InvalidDataException($"Incomplete X{game} cursor table.");
    }

    public static void VerifyInput(string requested, ushort raw, ushort mapped)
    {
        // These captures used opposing-direction filtering before the SNES input port.
        ushort port = requested switch
        {
            "up" or "up-down" => 0x0800,
            "down" => 0x0400,
            "left" or "left-right" => 0x0200,
            "right" => 0x0100,
            _ => throw new InvalidDataException($"Unknown captured input {requested}.")
        };
        Assert.Equal(port, raw);
        Assert.Equal(raw, mapped);
    }
}
