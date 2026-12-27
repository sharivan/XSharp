using System;
using System.Collections.Generic;

namespace XSharp.MegaEDX;

public partial class MMXCore
{
    /// <summary>Source-only diagnostic. Coordinates are in pixels in the original
    /// layout, Cell is row-major within Scene, Address is the SNES block-word address.</summary>
    public readonly record struct UnresolvedMapWord(
        bool Background, int X, int Y, ushort Word, byte Scene, int Cell, uint Address);

    private readonly List<UnresolvedMapWord> unresolvedMapWords = [];

    public IReadOnlyList<UnresolvedMapWord> UnresolvedMapWords => unresolvedMapWords;

    // Both the exporter and the optional direct reader visit the same
    // expanded scene grid. A word outside the map catalog is not a tile
    // descriptor. Masking it to ten bits can introduce unrelated terrain.
    protected void VisitLayoutMaps(bool background, int capacity, Action<int, int, ushort> place)
    {
        unresolvedMapWords.RemoveAll(item => item.Background == background);
        int grid = 0;
        for (int sy = 0; sy < levelHeight; sy++)
        for (int sx = 0; sx < levelWidth; sx++)
        {
            byte scene = sceneLayout[grid++];
            int first = scene << 8;
            for (int cell = 0; cell < 256; cell++)
            {
                ushort word = mapping[first + cell];
                int x = cell & 15, y = cell >> 4;
                int column = 16 * sx + x, row = 16 * sy + y;
                if (word < capacity)
                    place(column, row, word);
                else if (Type < 3)
                {
                    uint blockIndex = pScenes + (uint)(scene * 128 + (y >> 1) * 16 + (x >> 1) * 2);
                    uint offset = pBlocks + (uint)(ReadWord(blockIndex) * 8 + (y & 1) * 4 + (x & 1) * 2);
                    uint address = Pc2snes(offset);
                    if (Type != 0)
                        address &= 0x7FFFFF;
                    unresolvedMapWords.Add(new(background, column * 16, row * 16, word, scene, cell, address));
                }
            }
        }
    }
}
