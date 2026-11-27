using System;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Optional scalar extension: no new serializable Player fields are inserted
    // into legacy save states or movie starting snapshots.
    private string CapturePlayerBusterRuntime() => PlayerBuster is not MegaManX3BusterProfile || Player == null || Player.NativeX3BusterChargeState == default ? null :
        JsonSerializer.Serialize(Player.NativeX3BusterChargeState);

    private void RestorePlayerBusterRuntime(string json)
    {
        if (json == null) { Player?.RestoreNativeX3BusterCharge(default); return; }
        if (Player == null || PlayerBuster is not MegaManX3BusterProfile)
            throw new InvalidDataException("X3 buster runtime state requires a player and the X3 buster profile.");
        try { Player.RestoreNativeX3BusterCharge(JsonSerializer.Deserialize<X3BusterChargeControl.State>(json)); }
        catch (ArgumentException error) { throw new InvalidDataException("Invalid buster runtime state.",error); }
    }
}
