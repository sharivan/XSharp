namespace XSharp.Engine.Entities;

/// <summary>A separate controller follows its body's gameplay suspension.
/// Independent projectiles retain their own updates when their emitter is suspended.</summary>
public interface IEntityUpdateOwner
{
    Entity UpdateOwner { get; }
}
