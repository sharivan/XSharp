using System;

namespace XSharp.Engine.Entities;

/// <summary>Editor metadata for a string containing a sound-root-relative audio asset path.
/// This does not change precache or playback; the entity remains responsible for using its asset.</summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public sealed class AudioAssetAttribute : Attribute
{
}
