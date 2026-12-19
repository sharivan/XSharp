using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

/// <summary>Enemy shots can interact with defensive weapons independently
/// of the way they respond to direct damage from player shots.</summary>
public interface IEnemyProjectile
{
    /// <summary>Skip this slot during shield intersection tests (X3 actor flag $40).</summary>
    bool ExcludeFromShieldScan => false;

    /// <summary>Native +$28 for shots that handle player contact themselves.
    /// Null uses the enemy's ContactDamage. Zero stops a matching X3 scan.</summary>
    byte? ShieldResponse => null;

    /// <summary>Notify the owner before the shield removes the intercepted slot.</summary>
    void OnShieldIntercepted() { }
}

/// <summary>Incoming contact from an original projectile pool. Body event IDs
/// and player weapon IDs are different namespaces and must not be used here.</summary>
public interface INativeProjectileContact : IEnemyProjectile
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
