using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private sealed record BusterRuntimeState(byte Counter, byte Phase, byte PaletteLevel, byte PaletteTimer, byte PaletteIndex,
        byte FirstStored = 0, byte SecondStored = 0, SnesArmFiringControl.State Firing = default,
        OriginalGame SourceGame = OriginalGame.X3, bool ArmFallRemainder = false);
    // Optional scalar extension: no new serializable Player fields are inserted
    // into legacy save states or movie starting snapshots.
    private string CapturePlayerBusterRuntime()
    {
        if (Player?.UsesNativeCharge != true) return null;
        var charge = Player.NativeBusterChargeState; var firing = Player.NativeArmFiringState;
        if (charge == default && firing == default && !Player.NativeArmFallRemainder) return null;
        return JsonSerializer.Serialize(new BusterRuntimeState(charge.Counter, charge.Phase, charge.PaletteLevel,
            charge.PaletteTimer, charge.PaletteIndex, charge.FirstStored, charge.SecondStored, firing, Player.NativeChargeGame, Player.NativeArmFallRemainder));
    }

    private void RestorePlayerBusterRuntime(string json)
    {
        if (json == null) { Player?.RestoreNativeBusterCharge(default); Player?.RestoreNativeArmFiring(default); Player?.RestoreNativeArmFallRemainder(false); return; }
        if (Player?.UsesNativeCharge != true)
            throw new InvalidDataException("Native buster runtime state requires a compatible equipped player/buster.");
        try
        {
            using var document = JsonDocument.Parse(json);
            var state = document.RootElement.Deserialize<BusterRuntimeState>() ?? throw new InvalidDataException("Missing buster runtime state.");
            var game = state.SourceGame;
            // Before X2 arms were connected, an X3 base buster with an X2 arm
            // loadout could save only the shared basic charge, without a family tag.
            // Migrate that common subset; never reinterpret stored/firing scripts.
            if (!document.RootElement.TryGetProperty(nameof(BusterRuntimeState.SourceGame),out _) &&
                Player.NativeChargeGame == OriginalGame.X2 && state.Phase <= 6 &&
                state.FirstStored == 0 && state.SecondStored == 0 && state.Firing == default && !state.ArmFallRemainder)
                game = OriginalGame.X2;
            if(game != Player.NativeChargeGame) throw new InvalidDataException("Buster state belongs to a different source-game controller.");
            if (state.ArmFallRemainder && !Player.HasNativeArmUpgrade)
                throw new InvalidDataException("Arm fall state requires an equipped native arm upgrade.");
            var charge = new SnesBusterChargeControl.State(state.Counter, state.Phase, state.PaletteLevel, state.PaletteTimer,
                state.PaletteIndex, state.FirstStored, state.SecondStored);
            // Validate the whole optional extension before mutating the live player.
            SnesBusterChargeControl chargeControl = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
            SnesArmFiringControl firingControl = game == OriginalGame.X2 ? new X2ArmFiringControl() : new X3ArmFiringControl();
            chargeControl.Restore(charge); firingControl.Restore(state.Firing);
            Player.RestoreNativeBusterCharge(charge);
            Player.RestoreNativeArmFiring(state.Firing);
            Player.RestoreNativeArmFallRemainder(state.ArmFallRemainder);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid buster runtime state.", error); }
    }
}
