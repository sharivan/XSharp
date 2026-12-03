using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.LevelSandbox;

/// <summary>Apply X1 movement/equipment rules before each level precache. Other
/// game selections retain their startup overrides; leaving an X1 startup uses
/// the selected game's native defaults.</summary>
internal static class SandboxPlayerProfiles
{
    internal static void Configure(BaseEngine engine, OriginalGame initialGame)
    {
        var player = engine.PlayerProfile;
        var physics = engine.PlayerPhysics;
        var buster = engine.PlayerBuster;
        var audio = engine.CommonAudio;
        var armor = engine.PlayerArmor;
        var menu = engine.PauseMenu;
        bool applied = false;
        engine.LevelLoading += host =>
        {
            if (host.CurrentGame == OriginalGame.X1)
            {
                host.PlayerProfile = PlayerProfile.X1Strict;
                applied = true;
            }
            else if (applied)
            {
                if (initialGame == OriginalGame.X1)
                    host.PlayerProfile = PlayerProfile.FromName(host.CurrentGame.ToString());
                else
                {
                    host.PlayerProfile = player;
                    host.PlayerPhysics = physics;
                    host.PlayerBuster = buster;
                    host.CommonAudio = audio;
                    host.PlayerArmor = armor;
                    host.PauseMenu = menu;
                }
                applied = false;
            }
        };
    }
}
