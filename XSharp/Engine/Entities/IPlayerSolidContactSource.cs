namespace XSharp.Engine.Entities;

/// <summary>Optional solid-controller contacts from the source's last update.
/// These complement geometry queries without exposing original-game flag bytes.</summary>
public interface IPlayerSolidContactSource
{
    PlayerSolidContact GetPlayerSolidContact(Player player);

    /// <summary>Geometry already resolved by this source for the given player.</summary>
    void AddResolvedSolids(Player player, EntitySet<Sprite> solids) { }
}

/// <param name="BlockingSides">Solid contact at the player's left/right, feet
/// (DOWN) or head (UP). This does not move the player or cancel a jump impulse.</param>
/// <param name="WallJumpSide">An authoritative object-wall contact, including
/// the controller's own clearance test. NONE leaves ordinary map/sprite probes
/// in charge. The last live nonempty source wins when objects overlap.</param>
public readonly record struct PlayerSolidContact(Direction BlockingSides,
    Direction WallJumpSide = Direction.NONE)
{
    /// <summary>The controller is lifting this rider. The vertical
    /// terrain probe must face the direction of the carried motion.</summary>
    public bool CarriesUp { get; init; }
}
