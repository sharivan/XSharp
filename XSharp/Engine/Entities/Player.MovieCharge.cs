using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X2 profiles with custom timing still use the elapsed clock. Native
    // timing publishes the live phase, byte counter and timer instead.
    internal object ObserveMovieX2BaseCharge() =>
        Engine.PlayerBuster is MegaManX2BusterProfile && Engine.SelectedSpecialWeapon == null &&
        !UsesX1Charge && !UsesNativeCharge
            ? new { active = charging, elapsed = chargingFrameCounter } : null;
}
