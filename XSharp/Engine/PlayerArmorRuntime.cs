using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Store raw scalars in an optional extension. Adding serializable fields to
    // Player would shift all legacy entity snapshots and original movie starts.
    private sealed record ArmorRuntimeState(ArmorAirDashPhase Phase, bool Right, bool Initialized,
        byte Timer, byte RecoveryRemaining, int Vx, int Vy, int Dx, int Dy,
        OriginalGame Game = OriginalGame.X2, bool Upward = false, byte AnimationEntry = 0,
        byte AnimationRemaining = 0, bool BudgetInitialized = false, bool ExtraReady = false, bool SoundRequested = false);

    private string CapturePlayerArmorRuntime()
    {
        if (Player == null || Player.ArmorAirDashState == default) return null;
        var state = Player.ArmorAirDashState;
        return JsonSerializer.Serialize(new ArmorRuntimeState(state.Phase, state.Right, state.Initialized,
            state.Timer, state.RecoveryRemaining, state.Velocity.X.RawValue, state.Velocity.Y.RawValue,
            state.Motion.X.RawValue, state.Motion.Y.RawValue, state.Game, state.Upward,
            state.AnimationEntry, state.AnimationRemaining, state.BudgetInitialized, state.ExtraReady, state.SoundRequested));
    }

    private void RestorePlayerArmorRuntime(string json)
    {
        if (json == null) { Player?.RestoreArmorAirDash(default); return; }
        var state = JsonSerializer.Deserialize<ArmorRuntimeState>(json) ?? throw new InvalidDataException("Missing armor runtime state.");
        if (Player == null) throw new InvalidDataException("Armor runtime state requires a player.");
        try
        {
            Player.RestoreArmorAirDash(new(state.Phase, state.Right, state.Initialized, state.Timer, state.RecoveryRemaining,
                new Vector(FixedSingle.FromRawValue(state.Vx), FixedSingle.FromRawValue(state.Vy)),
                new Vector(FixedSingle.FromRawValue(state.Dx), FixedSingle.FromRawValue(state.Dy)), state.Game, state.Upward,
                state.AnimationEntry, state.AnimationRemaining, state.BudgetInitialized, state.ExtraReady, state.SoundRequested));
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid armor runtime state.", error); }
    }
}
