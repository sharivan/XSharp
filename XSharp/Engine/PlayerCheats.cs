using System.IO;
using System.Text.Json;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private string CapturePlayerGodRecoveryRuntime() => Player is { } player && player.GodRecoverySnapshot.Initialized
        ? JsonSerializer.Serialize(player.GodRecoverySnapshot) : null;

    private void RestorePlayerGodRecoveryRuntime(string json)
    {
        if (json == null) { Player?.RestoreGodRecovery(default); return; }
        if (Player == null) throw new InvalidDataException("God recovery state requires a player.");
        Player.RestoreGodRecovery(JsonSerializer.Deserialize<Player.GodRecoveryState>(json));
    }

    private bool playerGodMode;

    /// <summary>Session-wide player damage protection, independent of temporary
    /// invincibility owned by doors, hurt recovery, capsules and cutscenes.
    /// The sv_god binding serializes/restores this value with console state.</summary>
    public bool PlayerGodMode
    {
        get => playerGodMode;
        set
        {
            playerGodMode = value;
            if (value) Player?.ReleaseCaptureForCheat();
        }
    }
}
