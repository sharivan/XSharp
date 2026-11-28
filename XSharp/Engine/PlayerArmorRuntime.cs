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
        byte AnimationRemaining = 0, bool BudgetInitialized = false, bool ExtraReady = false, bool SoundRequested = false,
        X3BodyBarrierControl.State Body = default, X3HelmetRecoveryControl.State Helmet = default,
        X1ArmorTerrainControl.State Terrain = default, X1HeadImpactShakeControl.State HeadShake = default);

    private string CapturePlayerArmorRuntime()
    {
        if (Player == null || Player.ArmorAirDashState == default && Player.BodyBarrierState == default && Player.HelmetRecoveryState == default && Player.ArmorTerrainState == default && headImpactShake.Snapshot==default) return null;
        var state = Player.ArmorAirDashState;
        return JsonSerializer.Serialize(new ArmorRuntimeState(state.Phase, state.Right, state.Initialized,
            state.Timer, state.RecoveryRemaining, state.Velocity.X.RawValue, state.Velocity.Y.RawValue,
            state.Motion.X.RawValue, state.Motion.Y.RawValue, state.Game, state.Upward,
            state.AnimationEntry, state.AnimationRemaining, state.BudgetInitialized, state.ExtraReady, state.SoundRequested, Player.BodyBarrierState, Player.HelmetRecoveryState, Player.ArmorTerrainState, headImpactShake.Snapshot));
    }

    private void RestorePlayerArmorRuntime(string json)
    {
        if (json == null) { ResetHeadImpactShake(); Player?.RestoreArmorAirDash(default); Player?.RestoreBodyBarrier(default); Player?.RestoreHelmetRecovery(default); Player?.RestoreArmorTerrain(default); return; }
        var state = JsonSerializer.Deserialize<ArmorRuntimeState>(json) ?? throw new InvalidDataException("Missing armor runtime state.");
        if (Player == null) throw new InvalidDataException("Armor runtime state requires a player.");
        try
        {
            var dash = new ArmorAirDashControl.State(state.Phase, state.Right, state.Initialized, state.Timer, state.RecoveryRemaining,
                new Vector(FixedSingle.FromRawValue(state.Vx), FixedSingle.FromRawValue(state.Vy)),
                new Vector(FixedSingle.FromRawValue(state.Dx), FixedSingle.FromRawValue(state.Dy)), state.Game, state.Upward,
                state.AnimationEntry, state.AnimationRemaining, state.BudgetInitialized, state.ExtraReady, state.SoundRequested);
            new ArmorAirDashControl().Restore(dash);
            new X3BodyBarrierControl().Restore(state.Body);
            new X3HelmetRecoveryControl().Restore(state.Helmet);
            new X1ArmorTerrainControl().Restore(state.Terrain);
            new X1HeadImpactShakeControl().Restore(state.HeadShake);
            Player.RestoreArmorAirDash(dash);
            Player.RestoreBodyBarrier(state.Body);
            Player.RestoreHelmetRecovery(state.Helmet);
            Player.RestoreArmorTerrain(state.Terrain);
            headImpactShake.Restore(state.HeadShake);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid armor runtime state.", error); }
    }
}
