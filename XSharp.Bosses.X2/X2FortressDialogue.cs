using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;

namespace XSharp.Bosses.X2;

/// <summary>The $02:E7B4 request and $1F3F bit 7 poll shared by the fortress rooms.</summary>
public static class X2FortressDialogue
{
    public static void Precache(BaseEngine engine)
    {
        if (engine.AssetExistsForPrecache("Objects/X2/FortressDialogue.bin"))
            engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
    }

    public static EntityReference<X2CapsuleDialogueHUD>? Request(BaseEngine engine, byte message)
    {
        if (message is < 0x38 or > 0x3A) throw new ArgumentOutOfRangeException(nameof(message));
        return X2CapsuleDialogueHUD.RequestFortressMessage(engine, message);
    }

    public static bool Open(EntityReference<X2CapsuleDialogueHUD>? reference) =>
        X2CapsuleDialogueHUD.FortressMessageOpen(reference);
}
