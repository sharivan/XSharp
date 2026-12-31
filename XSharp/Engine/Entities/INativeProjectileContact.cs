using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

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

/// <summary>Both a body and its shots can post a hurt request after X has moved.</summary>
public interface INativeRecoilContact
{
    OriginalGame RecoilGame { get; }

    /// <summary>Accept damage in the actor pass and enter recoil on the next player update.</summary>
    bool DefersPlayerRecoil => false;

    /// <summary>Choose the recoil side from whole pixels before player terrain correction.</summary>
    bool UsesPreTerrainContact(Player player) => false;
}

/// <summary>Incoming contact from an original projectile pool. Body event IDs
/// and player weapon IDs are different namespaces and must not be used here.</summary>
public interface INativeProjectileContact : IEnemyProjectile, INativeRecoilContact
{
    OriginalGame INativeRecoilContact.RecoilGame => ProjectileGame;

    /// <summary>The weapon already moved the entity. Keep any independent
    /// projectile position in sync without changing velocity or age.</summary>
    void OnWeaponDisplacement(Vector delta) { }

    OriginalGame ProjectileGame
    {
        get;
    }
    byte NativeProjectileId
    {
        get;
    }
}
