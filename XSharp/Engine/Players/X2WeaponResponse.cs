namespace XSharp.Engine.Players;

/// <summary>Impact responses for Sonic Slicer, Magnet Mine and Silk Shot.
/// The routine alone does not determine whether another target may be hit.</summary>
internal readonly record struct X2WeaponResponse(byte Routine, bool Inhibit)
{
    // $08:DB13..DB31 and $08:DB7D. A lethal hit preserves both action
    // bytes, reflection clears the first and a survivor clears both.
    public static readonly X2WeaponResponse Reflected = new(4, true);
    public static readonly X2WeaponResponse Lethal = new(6, false);
    public static readonly X2WeaponResponse Nonlethal = new(8, true);

    // $02:AD62..AD74 uses the same action as a nonlethal hit, without
    // testing or changing the scan inhibit. Bursts and retiring slots stay put.
    public static readonly X2WeaponResponse MineChain = new(8, false);

    public bool ClearsPhase => Routine != 6;
    public bool ClearsSubstep => Routine == 8;

    public bool AppliesTo(byte routine, bool canDamage) =>
        this == MineChain ? routine is 2 or 4 or 6 : canDamage;
}
