using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

internal readonly record struct X2EventScanBand(ushort Column, ushort Top, ushort Height) : XSharp.Engine.Levels.ICameraEventBand
{
    public bool Contains(ushort x, ushort y)
    {
        return (Column & 0xE000) == 0 &&
        (x & 0xFFE0) == Column && unchecked((ushort) (y - Top)) < Height;
    }
}

/// <summary>
/// X2 USA $00:DC50..DDB4 event streaming. Horizontal camera motion scans only a
/// newly entered 32-pixel column; vertical motion scans ten columns in a 32-pixel band.
/// Coordinates and subtraction retain the original unsigned 16-bit wrapping.
/// </summary>
[Serializable]
internal sealed class X2EventScanner
{
    private ushort previousX, previousY;
    private bool initialized;

    internal void Reset(ushort cameraX, ushort cameraY)
    {
        previousX = cameraX;
        previousY = cameraY;
        initialized = true;
    }

    internal X2EventScanBand[] Step(ushort cameraX, ushort cameraY)
    {
        var bands = new List<X2EventScanBand>(11);
        if (!initialized)
        {
            // A newly loaded engine level needs an initial viewport scan. Ordinary
            // updates below use the native moving-camera dispatcher exclusively.
            for (int column = 0; column < 10; column++)
                Add(cameraX - 32 + column * 32, cameraY - 32, 288);
            initialized = true;
        }
        else
        {
            if ((previousX & 0xFFE0) != (cameraX & 0xFFE0))
                Add(unchecked((short) (previousX - cameraX)) < 0 ? cameraX + 256 : cameraX, cameraY - 32, 288);
            if (cameraY != previousY)
                for (int column = 0; column < 10; column++)
                    Add(cameraX - 32 + column * 32,
                        unchecked((short) (cameraY - previousY)) < 0 ? cameraY - 32 : cameraY + 240, 32);
        }
        previousX = cameraX;
        previousY = cameraY;
        return bands.ToArray();

        void Add(int x, int top, ushort height) => bands.Add(new((ushort) (x & 0xFFE0), unchecked((ushort) top), height));
    }
}
