namespace XSharp.Engine.Entities;

/// <summary>Optional game content may own player movement while mounted.
/// The player retains input history and camera/session identity; the vehicle
/// owns motion, presentation and its own damage rules.</summary>
public interface IPlayerVehicle
{
    void ReadRiderInput(Player player, Keys held, Keys pressed);
    void RiderDetached(Player player);
}
