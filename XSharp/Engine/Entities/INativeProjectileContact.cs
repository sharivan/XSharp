using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

/// <summary>Incoming contact from an original projectile pool. Body event IDs
/// and player weapon IDs are different namespaces and must not be used here.</summary>
public interface INativeProjectileContact
{
    OriginalGame ProjectileGame
    {
        get;
    }
    byte NativeProjectileId
    {
        get;
    }
}
