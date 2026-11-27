using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private sealed record BusterRuntimeState(byte Counter, byte Phase, byte PaletteLevel, byte PaletteTimer, byte PaletteIndex,
        byte FirstStored = 0, byte SecondStored = 0, X3ArmFiringControl.State Firing = default);
    // Optional scalar extension: no new serializable Player fields are inserted
    // into legacy save states or movie starting snapshots.
    private string CapturePlayerBusterRuntime()
    {
        if (Player?.UsesNativeX3Charge != true) return null;
        var charge = Player.NativeX3BusterChargeState; var firing = Player.NativeX3ArmFiringState;
        if (charge == default && firing == default) return null;
        return JsonSerializer.Serialize(new BusterRuntimeState(charge.Counter, charge.Phase, charge.PaletteLevel,
            charge.PaletteTimer, charge.PaletteIndex, charge.FirstStored, charge.SecondStored, firing));
    }

    private void RestorePlayerBusterRuntime(string json)
    {
        if (json == null) { Player?.RestoreNativeX3BusterCharge(default); Player?.RestoreNativeX3ArmFiring(default); return; }
        if (Player?.UsesNativeX3Charge != true)
            throw new InvalidDataException("X3 buster runtime state requires a player and the X3 buster profile.");
        try
        {
            var state = JsonSerializer.Deserialize<BusterRuntimeState>(json) ?? throw new InvalidDataException("Missing buster runtime state.");
            var charge = new X3BusterChargeControl.State(state.Counter, state.Phase, state.PaletteLevel, state.PaletteTimer,
                state.PaletteIndex, state.FirstStored, state.SecondStored);
            // Validate the whole optional extension before mutating the live player.
            new X3BusterChargeControl().Restore(charge);
            new X3ArmFiringControl().Restore(state.Firing);
            Player.RestoreNativeX3BusterCharge(charge);
            Player.RestoreNativeX3ArmFiring(state.Firing);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid buster runtime state.", error); }
    }
}
