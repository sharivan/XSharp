using System.Text.Json;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Levels;

internal static class ConVarPolicySmoke
{
    internal static int Run(BaseEngine engine)
    {
        static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        var c = engine.Console;
        var transient = c.Register(new ConVar("policy_transient", "1") { Persistence = ConVarPersistence.None });
        var maps = c.Register(new ConVar("policy_maps", "2"));
        var sessions = c.Register(new ConVar("policy_sessions", "3") { Persistence = ConVarPersistence.AcrossSessions });
        transient.Set("8"); maps.Set("9"); sessions.Set("10");
        engine.ReloadLevel();
        Require(transient.String == "8", "Checkpoint reload reset a map-scoped convar.");
        int observed = 0;
        void Observe(BaseEngine host)
        {
            Require(transient.String == "1", "Map-scoped convar reset occurred after LevelLoading.");
            Require(maps.String == "9" && sessions.String == "10", "Persistent convars were lost during map transition.");
            observed++;
        }
        var original = engine.CurrentLevelDefinition;
        engine.LevelLoading += Observe;
        try { engine.LoadLevel(new LevelDefinition("policy/second-map", original.OpenPackage)); }
        finally { engine.LevelLoading -= Observe; }
        Require(observed == 1 && engine.Player != null, "New map did not finish loading.");
        Require(c.ExportConfig().Contains("policy_sessions \"10\"") && !c.ExportConfig().Contains("policy_transient"), "Config did not honor persistence metadata.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            convarPolicies = true, sameMapPreserved = true, beforeEntitiesReset = true,
            crossMapPreserved = true, archived = true, noRom = engine.ROMPath == null,
            muted = c.Variables["snd_mute"].Bool
        }));
        return 0;
    }
}
