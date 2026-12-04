using System;
namespace XSharp.Graphics;

/// <summary>Device-independent packing of signed logical-pixel scroll offsets.
/// RG stores a biased little-endian word; the authored scanlines stay centered
/// at their original logical size when a taller viewport is used.</summary>
public static class VerticalScanlineScroll
{
    /// <summary>Point-sampled source row for every destination pixel row.
    /// Logical offsets keep their authored size; only presentation is rescaled.</summary>
    public static void MapSourceRows(ReadOnlySpan<short> offsets,Span<int> sourceRows,int sourceHeight,float viewHeight)
    {
        if(sourceHeight<=0)throw new ArgumentOutOfRangeException(nameof(sourceHeight));
        if(!float.IsFinite(viewHeight)||viewHeight<=0)throw new ArgumentOutOfRangeException(nameof(viewHeight));
        for(int y=0;y<sourceRows.Length;y++)
        {
            double logicalY=(y+0.5)*viewHeight/sourceRows.Length;
            int row=(int)System.Math.Floor(logicalY+(offsets.Length-viewHeight)*0.5);
            int offset=(uint)row<offsets.Length?offsets[row]:0;
            sourceRows[y]=System.Math.Clamp((int)System.Math.Floor((logicalY+offset)*sourceHeight/viewHeight),0,sourceHeight-1);
        }
    }
    public static void EncodeRows(ReadOnlySpan<short> offsets,Span<int> pixels,float viewHeight)
    {
        if(!float.IsFinite(viewHeight)||viewHeight<=0)throw new ArgumentOutOfRangeException(nameof(viewHeight));
        for(int y=0;y<pixels.Length;y++)
        {
            int row=(int)System.Math.Floor((y+0.5)*viewHeight/pixels.Length+(offsets.Length-viewHeight)*0.5);
            int encoded=32768+((uint)row<offsets.Length?offsets[row]:0);
            pixels[y]=unchecked((int)0xFF000000)|((encoded&255)<<16)|(encoded&65280);
        }
    }
}
