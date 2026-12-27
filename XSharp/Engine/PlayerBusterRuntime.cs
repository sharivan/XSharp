using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using XSharp.CommandConsole;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X3;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private sealed record BusterRuntimeState(byte Counter, byte Phase, byte PaletteLevel, byte PaletteTimer, byte PaletteIndex,
        byte FirstStored = 0, byte SecondStored = 0, SnesArmFiringControl.State Firing = default,
        OriginalGame SourceGame = OriginalGame.X3, bool ArmFallRemainder = false,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] X1BusterChargeControl.State? X1Charge = null,
        X3HyperChargeControl.State Hyper = default, byte SaberStored = 0, byte? AppliedPalette = null,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] byte PendingX3ArmRequest = 0,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] byte PendingX2ArmRequest = 0);
    // Optional scalar extension: no new serializable Player fields are inserted
    // into legacy save states or movie starting snapshots.
    private string CapturePlayerBusterRuntime()
    {
        if (Player?.UsesX1Charge == true)
        {
            var x1 = Player.X1BusterChargeState;
            return x1 == default ? null : JsonSerializer.Serialize(new BusterRuntimeState(0, 0, 0, 0, 0,
                SourceGame: OriginalGame.X1, X1Charge: x1, AppliedPalette: Player.AppliedChargePalette));
        }
        if (Player?.UsesNativeCharge != true)
            return null;
        var charge = Player.NativeBusterChargeState;
        var firing = Player.NativeArmFiringState;
        if (charge == default && firing == default && !Player.NativeArmFallRemainder &&
            Player.PendingX3ArmRequest == 0 && Player.PendingX2ArmRequest == 0)
            return null;
        return JsonSerializer.Serialize(new BusterRuntimeState(charge.Counter, charge.Phase, charge.PaletteLevel,
            charge.PaletteTimer, charge.PaletteIndex, charge.FirstStored, charge.SecondStored, firing, Player.NativeChargeGame,
            Player.NativeArmFallRemainder, Hyper: Player.HyperChargeState, SaberStored: charge.SaberStored,
            AppliedPalette: Player.AppliedChargePalette, PendingX3ArmRequest: Player.PendingX3ArmRequest,
            PendingX2ArmRequest: Player.PendingX2ArmRequest));
    }

    // Session inventory can include weapons from optional modules. Restore the
    // selection before checking charge families, even in saves without a console.
    private bool ClearUnavailableSavedWeapon()
    {
        if (GameManager?.Context is not { SelectedWeaponId: { } id } session || specialWeapons.ContainsKey(id))
            return false;

        session.SelectedWeaponId = null;
        Console.Print($"Saved weapon '{id}' is unavailable. Selected Buster and retained its inventory entry.", ConsoleLineKind.Warning);
        return true;
    }

    private void RestorePlayerBusterRuntime(string json)
    {
        if (ClearUnavailableSavedWeapon())
        {
            // The abandoned charge belongs to the missing weapon. Its channel
            // may already have been reused for another cue.
            Player?.CancelBusterCharge();
            if (BusterChargeChannel is { Playing: true } channel && IsPreparedChargeSound(channel.Stream.Source))
                channel.Stop();
            json = null;
        }

        if (json == null)
        {
            Player?.RestoreX1BusterCharge(default);
            Player?.RestoreNativeBusterCharge(default);
            Player?.RestoreNativeArmFiring(default);
            Player?.RestorePendingX2ArmRequest(0);
            Player?.RestorePendingX3ArmRequest(0);
            Player?.RestoreNativeArmFallRemainder(false);
            Player?.RestoreHyperCharge(default);
            return;
        }
        if (Player?.UsesNativeCharge != true && Player?.UsesX1Charge != true)
            throw new InvalidDataException("Native buster runtime state requires a compatible equipped player/buster.");
        try
        {
            using var document = JsonDocument.Parse(json);
            var state = document.RootElement.Deserialize<BusterRuntimeState>() ?? throw new InvalidDataException("Missing buster runtime state.");
            if (state.SourceGame == OriginalGame.X1 || state.X1Charge.HasValue || Player.UsesX1Charge)
            {
                if (state.SourceGame != OriginalGame.X1 || !Player.UsesX1Charge || state.X1Charge is not { } x1 ||
                    state.Counter != 0 || state.Phase != 0 || state.PaletteLevel != 0 || state.PaletteTimer != 0 ||
                    state.PaletteIndex != 0 || state.FirstStored != 0 || state.SecondStored != 0 ||
                    state.Firing != default || state.ArmFallRemainder || state.Hyper != default || state.SaberStored!=0 ||
                    state.PendingX3ArmRequest != 0 || state.PendingX2ArmRequest != 0)
                    throw new InvalidDataException("X1 buster state requires its own charge representation and selected X1 controller.");
                new X1BusterChargeControl().Restore(x1, state.AppliedPalette);
                Player.RestoreX1BusterCharge(x1, state.AppliedPalette);
                return;
            }
            var game = state.SourceGame;
            // Before X2 arms were connected, an X3 base buster with an X2 arm
            // loadout could save only the shared basic charge, without a family tag.
            // Migrate that common subset; never reinterpret stored/firing scripts.
            if (!document.RootElement.TryGetProperty(nameof(BusterRuntimeState.SourceGame), out _) &&
                Player.NativeChargeGame == OriginalGame.X2 && state.Phase <= 6 &&
                state.FirstStored == 0 && state.SecondStored == 0 && state.Firing == default && !state.ArmFallRemainder)
                game = OriginalGame.X2;
            if (game != Player.NativeChargeGame)
                throw new InvalidDataException("Buster state belongs to a different source-game controller.");
            if (state.ArmFallRemainder && !Player.HasNativeArmUpgrade && !(game == OriginalGame.X3 && PlayerHasZSaber))
                throw new InvalidDataException("Native attack fall state requires an equipped arm upgrade or the X3 saber.");
            if (state.PendingX3ArmRequest != 0 && (game != OriginalGame.X3 || !Player.UsesX3ArmInterruptions ||
                state.PendingX3ArmRequest is not (2 or 6 or 8) || state.Firing != default || state.ArmFallRemainder ||
                state.FirstStored != 0 || state.PendingX3ArmRequest != 6 && state.SecondStored != 0))
                throw new InvalidDataException("Invalid interrupted X3 arm request.");
            if (state.PendingX2ArmRequest != 0 && (game != OriginalGame.X2 || !Player.UsesX2ArmInterruptions ||
                state.PendingX2ArmRequest is not (6 or 8) || state.Firing != default || state.ArmFallRemainder ||
                state.FirstStored != 0 || state.PendingX2ArmRequest == 6 && state.SecondStored != 0))
                throw new InvalidDataException("Invalid interrupted X2 arm request.");
            var charge = new SnesBusterChargeControl.State(state.Counter, state.Phase, state.PaletteLevel, state.PaletteTimer,
                state.PaletteIndex, state.FirstStored, state.SecondStored,state.SaberStored);
            // Validate the whole optional extension before mutating the live player.
            SnesBusterChargeControl chargeControl = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
            SnesArmFiringControl firingControl = game == OriginalGame.X2 ? new X2ArmFiringControl() : new X3ArmFiringControl();
            chargeControl.Restore(charge, state.AppliedPalette);
            firingControl.Restore(state.Firing);
            new X3HyperChargeControl().Restore(state.Hyper);
            if (state.Hyper != default && (game != OriginalGame.X3 || !UsesX3ArmChip || !NativeHyperChargeSelected))
                throw new ArgumentException("Hyper Charge state requires the equipped X3 arm chip and selected weapon.");
            Player.RestoreNativeBusterCharge(charge, state.AppliedPalette);
            Player.RestoreNativeArmFiring(state.Firing);
            Player.RestorePendingX2ArmRequest(state.PendingX2ArmRequest);
            Player.RestorePendingX3ArmRequest(state.PendingX3ArmRequest);
            Player.RestoreNativeArmFallRemainder(state.ArmFallRemainder);
            Player.RestoreHyperCharge(state.Hyper);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid buster runtime state.", error); }
    }
}
