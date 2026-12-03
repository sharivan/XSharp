using System;

namespace XSharp.Engine.Entities;

/// <summary>Use when a configurable entity explicitly prepares every selected
/// dependency in its Precache callback. Scanning all profile implementations
/// would incorrectly require optional, unmounted game content.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ExplicitAssetDependenciesAttribute : Attribute { }
