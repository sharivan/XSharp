using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // The base X2 profile uses the elapsed buster clock in Player. It has
    // no phase byte or palette countdown. Keep the full, unwrapped count.
    internal object ObserveMovieX2BaseCharge() =>
        Engine.PlayerBuster is MegaManX2BusterProfile && Engine.SelectedSpecialWeapon == null &&
        !UsesX1Charge && !UsesNativeCharge
            ? new { active = charging, elapsed = chargingFrameCounter } : null;
}
