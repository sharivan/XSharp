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
        if (!X2CapsuleDialogueHUD.HasPreparedMessage(engine, message)) return null;
        // The text task and its previous palette are global. Retain a
        // live window when the caller would otherwise poll its busy bit.
        foreach (var active in engine.Entities.OfType<X2CapsuleDialogueHUD>())
            if (!active.MarkedToRemove && (active.Alive || active.Spawning))
                return engine.Entities.GetReferenceTo(active);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !engine.Entities.TryCreate<X2CapsuleDialogueHUD>(out var hud,
            new { InitialMessageId = message, Layer = 0 })) return null;
        if (!pool.TryReserveUntilDeath(hud.Target, out _))
            throw new InvalidOperationException("The checked X2 dialogue slot became unavailable.");
        hud.Target.Spawn();
        return hud;
    }

    // $02:E642 clears the busy bit one visit before freeing the slot.
    public static bool Open(EntityReference<X2CapsuleDialogueHUD>? reference) =>
        reference?.Target is { MarkedToRemove: false } hud &&
        (hud.Spawning || hud.Alive && hud.DialogueSignals.Printing);
}
