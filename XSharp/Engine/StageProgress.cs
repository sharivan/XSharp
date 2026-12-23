using XSharp.Engine.Content;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public StageVariant CurrentStageVariant => CurrentLevelDefinition?.Variant ?? StageVariant.Automatic;

    // Override only the dependency of the selected map. Other weapons and
    // the player's actual ammunition remain available to gameplay.
    internal bool HasStageWeapon(string weapon)
    {
        if (CurrentStageVariant != StageVariant.Automatic)
        {
            var required = (CurrentGame, CurrentStage, weapon) switch
            {
                (OriginalGame.X1, 2, "homing_torpedo") => StageVariant.OctopusDefeated,
                (OriginalGame.X1, 4, "shotgun_ice") => StageVariant.PenguinDefeated,
                (OriginalGame.X1, 6, "storm_tornado") => StageVariant.EagleDefeated,
                (OriginalGame.X3, 1, "gravity_well") => StageVariant.BeetleDefeated,
                (OriginalGame.X3, 3, "parasitic_bomb") => StageVariant.HornetDefeated,
                (OriginalGame.X3, 2 or 9, "triad_thunder") => StageVariant.CatfishDefeated,
                _ => StageVariant.Automatic
            };
            if (required != StageVariant.Automatic) return CurrentStageVariant == required;
        }
        return GameManager?.Context.WeaponEnergy.ContainsKey(weapon) == true;
    }

    private byte ImportedProgress => Demo.ImportedStart is { Game: OriginalGame.X3 } start
        ? start.LowRam.Span[0x1FD8] : (byte)0;

    // Imported movies own the initial progress. Explicit F8 choices are
    // applied separately by ForStageVariant and VileStageAccessible.
    internal byte? X3StoryProgress => Demo.ImportedStart is { Game: OriginalGame.X3 } ? ImportedProgress :
        GameManager?.Context.VileDestroyed switch { true => 0x30, false => 0x20, null => null };

    internal bool BitAndByteDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (ImportedProgress & 15) == 15;

    public bool BitDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (ImportedProgress & 2) != 0;
    public bool ByteDestroyed => CurrentStageVariant == StageVariant.BitAndByteDestroyed ||
        CurrentStageVariant == StageVariant.Automatic && (ImportedProgress & 12) == 12;

    internal bool StageObjectEnabled(ushort id) => (CurrentGame, CurrentStage, id) switch
    {
        (OriginalGame.X1, 4, 0x47) => !HasStageWeapon("shotgun_ice"),
        (OriginalGame.X3, 1, 0x0F) => !HasStageWeapon("gravity_well"),
        (OriginalGame.X3, 10, 0x45) => !BitAndByteDestroyed,
        (OriginalGame.X3, 10, 0x5A) => BitAndByteDestroyed,
        _ => true
    };

    internal bool VileStageAccessible()
    {
        // Buffalo's power state is independent of the fortress gate.
        if (CurrentStage is 5 or 6 && CurrentStageVariant != StageVariant.Automatic)
            return CurrentStageVariant == StageVariant.VileAccessible;
        int acquired = 0;
        for (int stage = 1; stage <= 8; stage++)
            if (HasNativeStageExitWeapon(OriginalGame.X3, stage)) acquired++;
        return X3VerticalLiftControl.CanStart(true, acquired, (X3StoryProgress.GetValueOrDefault() & 0x30) != 0);
    }
}
