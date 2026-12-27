using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Content;

/// <summary>Optional module adapter for one already active X3 enemy placement.</summary>
public interface IX3CameraEnemyImport
{
    /// <summary>Decode without mutating the placement. Reject unrelated or unsupported records.</summary>
    IX3CameraEnemyState? ReadActiveBody(ReadOnlySpan<byte> record, Vector placement);
}

/// <summary>Controller state bound to the placement which decoded it. No WRAM is retained.</summary>
public interface IX3CameraEnemyState
{
    /// <summary>Apply after the host has claimed the recorded slot and finished normal spawn.</summary>
    void Resume();
}
