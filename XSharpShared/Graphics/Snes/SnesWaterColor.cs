namespace XSharp.Graphics.Snes;

/// <summary>
/// Color math for one uniform BG3 fill or a group of 32 mixed surface pixels.
/// Weights count pixels in slots 1 and 3. The remainder use slot 2.
/// </summary>
public readonly record struct SnesWaterColor(Color First, Color Second, Color Third, int FirstCount, int ThirdCount)
{
    public SnesWaterColor(Color fill) : this(default, fill, default, 0, 0) { }

    public int SecondCount => 32 - FirstCount - ThirdCount;

    // CGADSUB half-add drops the low bit of the six-bit sum before
    // expanding its five-bit result to the output channel.
    private static int Half(int world, int water)
    {
        int five = ((world >> 3) + (water >> 3)) >> 1;
        return (five << 3) | (five >> 2);
    }

    private byte Channel(byte world, byte first, byte second, byte third)
    {
        int sum = FirstCount * Half(world, first) + SecondCount * Half(world, second) + ThirdCount * Half(world, third);
        return (byte)((sum + 16) >> 5);
    }

    public Color Apply(Color world) => new(
        Channel(world.R, First.R, Second.R, Third.R),
        Channel(world.G, First.G, Second.G, Third.G),
        Channel(world.B, First.B, Second.B, Third.B),
        world.A);
}
