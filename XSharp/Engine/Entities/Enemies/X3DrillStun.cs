using XSharp.Engine.Content;

namespace XSharp.Engine.Entities.Enemies;

/// <summary>X3 $04:CF91 enters mode $0A with a timer of 16.</summary>
public static class X3DrillStun
{
    public const int InitialTicks = 17;

    public static bool Applies(Sprite attacker) => attacker is INativeWeaponAttack
        { WeaponGame: OriginalGame.X3, UsesOriginalWeaponDamage: true, NativeWeaponIndex: 0x0E or 0x17 };

    // $02:DE07 reads the selected weapon on every visit. The normal
    // countdown includes zero. Selected Tornado Fang resumes one visit earlier.
    public static int Advance(int ticks) =>
        ticks == 2 && Entity.Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId ? 0 : ticks - 1;
}
