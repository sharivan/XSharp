namespace XSharp.Engine;

/// <summary>Inclusive screen coordinates in color window two ($2128..$2129).</summary>
public readonly record struct X2FlashWindow(byte Left, byte Right, byte Level);

public interface IX2FlashSource
{
    X2FlashWindow? ActiveFlash { get; }
}

public abstract partial class BaseEngine
{
    private bool ConfigureX2Flash(X2FlashWindow flash)
    {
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
