using System;

namespace XSharp.Engine.Entities;

/// <summary>A rejected allocation, already diagnosed by the factory. Entity callback boundaries recover from it.</summary>
public sealed class EntityCapacityException(string message) : InvalidOperationException(message);
