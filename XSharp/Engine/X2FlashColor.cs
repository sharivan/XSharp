namespace XSharp.Engine;

/// <summary>Inclusive screen coordinates in color window two ($2128..$2129).</summary>
public readonly record struct X2FlashWindow(byte Left, byte Right, byte Level)
{
    public bool YellowObjectCharge { get; init; }
    public (byte Red, byte Green, byte Blue)? ObjectSubtraction { get; init; }
}

public interface IX2FlashSource
{
    X2FlashWindow? ActiveFlash { get; }
}

public abstract partial class BaseEngine
{
    private bool ConfigureX2Flash(X2FlashWindow flash)
    {
        // During assembly $2131 selects subtraction on OBJ banks 4..7.
        if (flash.ObjectSubtraction is { } shade)
        {
            snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x90,
                shade.Red, shade.Green, shade.Blue, snesWindowOne, snesWindowTwo);
            return true;
        }

        // $2A:E318..E33E changes only the red and green fixed-color
        // channels. $2131 stays at $10. After the dialogue, $212C is
        // back to $13 (BG1, BG2 and OBJ).
        if (flash.YellowObjectCharge)
        {
            snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x10,
                flash.Level, flash.Level, 0, snesWindowOne, snesWindowTwo);
            return true;
        }

        // CF-0 $07:9978 enables addition inside window two, including BG
        // and the backdrop. The window edges are latched before growth.
        for (int i = 0; i < snesWindowTwo.Length; i += 2)
        {
            snesWindowTwo[i] = flash.Left;
            snesWindowTwo[i + 1] = flash.Right;
        }
        snesColor.Configure(0x17, 0, 0, 0, 0x80, 0, 0, 0x10, 0x37,
            flash.Level, flash.Level, flash.Level, snesWindowOne, snesWindowTwo);
        return true;
    }
}
