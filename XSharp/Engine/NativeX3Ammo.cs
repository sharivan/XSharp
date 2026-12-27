using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal void ApplyX3ImmediateAmmo(byte points)
    {
        if (points == 0 || !UseOriginalObjectSlots || CurrentGame != OriginalGame.X3 || GameManager?.Context is not { } session)
            return;
        if (SelectedSpecialWeapon is { } selected && !NativeHyperChargeSelected &&
            (selected.SourceGame != OriginalGame.X3 || !selected.NativeEnergyCosts))
            return;

        // $01:D625..D679 scans acquired Maverick slots 02,04,...,10.
        // Credit and deficits are in 1/256 points. The surplus advances
        // in slot order, with no change of selection or recovery freeze.
        int remaining = points << 8;
        bool continueScan = false;
        for (int slot = 0; slot < 8; slot++)
        {
            string id = X3MenuWeaponIds[slot];
            if (!session.WeaponEnergy.TryGetValue(id, out int energy) ||
                !specialWeapons.TryGetValue(id, out var registered) ||
                registered.Definition is not { SourceGame: OriginalGame.X3, AcceptEnergyDrops: true,
                    NativeEnergyCosts: true, EnergyUnitsPerPoint: 256, EnergyCapacity: 0x1C00 } ||
                energy >= 0x1C00)
                continue;

            // $01:D654..D66C leaves $0002 intact on an exact fit.
            // After a prior overflow the next eligible slot clears
            // $0002 at $D676 but still gets a write and sound at zero credit.
            int sum = energy + remaining;
            if (sum != 0x1C00)
                continueScan = sum > 0x1C00;
            session.WeaponEnergy[id] = System.Math.Min(sum, 0x1C00);
            remaining = System.Math.Max(0, sum - 0x1C00);
            PlayNativeSound(OriginalGame.X3, 0x16, "Weapon energy pickup", nameof(ApplyX3ImmediateAmmo));
            if (!continueScan)
                break;
        }
    }
}
