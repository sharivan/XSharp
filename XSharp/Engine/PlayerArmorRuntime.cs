using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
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
        X1ArmorTerrainControl.State Terrain = default, X1HeadImpactShakeControl.State HeadShake = default,
        X2GigaCrushControl.State Giga = default, bool GigaFreeze = false, X2GigaWindowControl.State GigaWindow = null,
        Player.CommandDashState CommandDash = default, byte PillarShakeRemaining = 0);

    private string CapturePlayerArmorRuntime()
    {
        if (Player == null || Player.CommandDashSnapshot == default && Player.ArmorAirDashState == default && Player.BodyBarrierState == default && Player.HelmetRecoveryState == default && Player.ArmorTerrainState == default && headImpactShake.Snapshot == default && !pillarShake.Active && Player.GigaCrushState == default)
            return null;
        var state = Player.ArmorAirDashState;
        return JsonSerializer.Serialize(new ArmorRuntimeState(state.Phase, state.Right, state.Initialized,
            state.Timer, state.RecoveryRemaining, state.Velocity.X.RawValue, state.Velocity.Y.RawValue,
            state.Motion.X.RawValue, state.Motion.Y.RawValue, state.Game, state.Upward,
            state.AnimationEntry, state.AnimationRemaining, state.BudgetInitialized, state.ExtraReady, state.SoundRequested, Player.BodyBarrierState, Player.HelmetRecoveryState, Player.ArmorTerrainState, headImpactShake.Snapshot, Player.GigaCrushState, Player.GigaOwnsFreeze, Player.GigaCrushing ? Player.GigaWindow?.Snapshot : null, Player.CommandDashSnapshot, (byte)pillarShake.Remaining));
    }

    private void RestorePlayerArmorRuntime(string json)
    {
        if (json == null)
        {
            ResetHeadImpactShake();
            Player?.RestoreCommandDash(default);
            Player?.RestoreArmorAirDash(default);
            Player?.RestoreBodyBarrier(default);
            Player?.RestoreHelmetRecovery(default);
            Player?.RestoreArmorTerrain(default);
            Player?.RestoreGigaCrush(default, false);
            Player?.RestoreGigaWindow(null);
            return;
        }
        var state = JsonSerializer.Deserialize<ArmorRuntimeState>(json) ?? throw new InvalidDataException("Missing armor runtime state.");
        if (Player == null)
            throw new InvalidDataException("Armor runtime state requires a player.");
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
            if (state.PillarShakeRemaining > 32) throw new ArgumentException("Invalid X1 pillar shake duration.");
            var giga = state.Giga;
            if (giga.Phase == 16 && state.GigaWindow != null)
            {
                // Older saves stored +$91 only in the raster state.
                if (giga.CenterX.HasValue && giga.CenterX != state.GigaWindow.CenterX)
                    throw new ArgumentException("Giga Crush window and clock have different centers.");
                ushort center = Player.GigaWindowCenter(unchecked((short) state.GigaWindow.CenterX));
                giga = giga with { CenterX = center };
                state = state with { GigaWindow = state.GigaWindow with { CenterX = center } };
            }
            new X2GigaCrushControl().Restore(giga);
            new CommandDashControl().Restore(state.CommandDash.Parser);
            if (state.CommandDash.WallRemaining > 10 || state.CommandDash.Upward && !state.CommandDash.Active || state.CommandDash.Started && !state.CommandDash.Active)
                throw new ArgumentException("Invalid player command dash state.");
            X2GigaWindowControl window = null;
            if (state.GigaWindow != null)
            {
                if (!state.Giga.Active)
                    throw new ArgumentException("Giga window requires an active attack.");
                window = new();
                window.Restore(state.GigaWindow);
            }
            if (state.GigaFreeze && (!state.Giga.Active || !state.Giga.WorldFrozen))
                throw new ArgumentException("Invalid Giga Crush freeze ownership.");
            Player.RestoreArmorAirDash(dash);
            Player.RestoreCommandDash(state.CommandDash);
            Player.RestoreBodyBarrier(state.Body);
            Player.RestoreHelmetRecovery(state.Helmet);
            Player.RestoreArmorTerrain(state.Terrain);
            headImpactShake.Restore(state.HeadShake);
            pillarShake.Restore(state.PillarShakeRemaining, 6, 1, 1, (state.PillarShakeRemaining & 1) != 0);
            Player.RestoreGigaCrush(giga, state.GigaFreeze);
            Player.RestoreGigaWindow(window);
        }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid armor runtime state.", error); }
    }
}
