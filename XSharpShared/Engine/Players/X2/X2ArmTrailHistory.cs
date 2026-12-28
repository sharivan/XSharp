using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2ArmTrailPoint(ushort X, ushort Y, byte RenderClass)
{
    public bool Terminal => X == 0xFFFF;
    public static X2ArmTrailPoint Empty => new(0x7F00, 0x7F00, 0);
}

/// <summary>One $7F:B800 or $7F:B900 ring shared by a satellite and up to three readers.</summary>
[Serializable]
public sealed class X2ArmTrailHistory
{
    private X2ArmTrailPoint[] points = new X2ArmTrailPoint[32];

    public X2ArmTrailHistory()
    {
        // $2A:C4DF starts offscreen, distinct from the drain marker.
        Array.Fill(points, X2ArmTrailPoint.Empty);
    }

    internal void Store(byte cursor, X2ArmTrailPoint point) => points[cursor >> 3] = point;
    internal void End(byte cursor) => points[cursor >> 3] = points[cursor >> 3] with { X = 0xFFFF };

    /// <summary>$01:855B indexes relative to the next write, in eight-byte records.</summary>
    public X2ArmTrailPoint Read(byte cursor, int ordinal)
    {
        if ((uint)ordinal >= 3)
            throw new ArgumentOutOfRangeException(nameof(ordinal));
        return points[((cursor >> 3) - 2 - ordinal) & 31];
    }
}
