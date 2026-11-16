using System;
using XSharp.Engine.Content;

namespace XSharp.Engine.Sound;

/// <summary>Declares a fixed original-game identity independently of the content assembly.
/// Level precache can prepare its bank without constructing the entity or running gameplay.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = true)]
public sealed class NativeSoundGameAttribute(OriginalGame game) : Attribute
{
    public OriginalGame Game { get; } = Enum.IsDefined(game) ? game : throw new ArgumentOutOfRangeException(nameof(game));
}
