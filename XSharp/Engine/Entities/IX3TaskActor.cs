namespace XSharp.Engine.Entities;

/// <summary>Pool dispatch information supplied by the active X3 enemy
/// assembly. The scheduler reads it before the next actor sweep.</summary>
public interface IX3TaskActor
{
    X3TaskActor Visit { get; }
}

public readonly record struct X3TaskActor(byte Family, byte Phase = 0, int Volley = 0,
    ushort Parent = 0, byte Stage = 0);
