using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional game content may own player movement while mounted.
/// The player retains input history and camera/session identity; the vehicle
/// owns motion, presentation and its own damage rules.</summary>
public interface IPlayerVehicle
{
    /// <summary>Optional local sensor used while the player is hidden in the vehicle.</summary>
    Box? RiderHitbox => null;
    /// <summary>Whether boarding selects X1's separate pilot action.</summary>
    bool UsesX1PilotAction => false;
    /// <summary>Read weapon selection while the vehicle owns movement and firing.</summary>
    bool AllowsWeaponSwitch => false;
    /// <summary>Duration of the player's protection on release. Zero clears the timer.</summary>
    int DismountInvincibilityFrames => 64;
    void ReadRiderInput(Player player, Keys held, Keys pressed);
    void RiderDetached(Player player);
}
