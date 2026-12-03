using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Players;

namespace XSharp.Demo;

/// <summary>Penguin demo host defaults. Gameplay profiles remain independently configurable.</summary>
public static class PenguinDemoConfiguration
{
    /// <summary>The standalone demo starts unequipped and unlocks native dash
    /// through the X1 Legs capsule. Sandbox equipment is configured separately.</summary>
    public static void ConfigurePlayer(BaseEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.GameManager.Context.Armor = XSharp.Engine.Games.ArmorParts.None;
        bool firstLoad = true;
        engine.LevelLoading += host =>
        {
            // Startup convar environment imports occur after host configuration.
            // Clear only the first spawn; acquired parts survive death/reloads.
            if (!firstLoad) return;
            host.GameManager.Context.Armor = XSharp.Engine.Games.ArmorParts.None;
            firstLoad = false;
        };
    }

    /// <summary>Mount the small X1 menu package during initialization. Explicit host/player
    /// menu choices keep priority, and a supplied full X1 package is reused without overlap.</summary>
    public static void ConfigurePauseMenu(BaseEngine engine, bool useDefaultMenu = true)
    {
        ArgumentNullException.ThrowIfNull(engine);
        try
        {
            using var existing = engine.OpenAssetForPrecache("Menus/X1/equipment.xmenu");
        }
        catch (FileNotFoundException)
        {
            engine.RegisterAssetAssembly(Assembly.Load("XSharp.Assets.X1.Menus"));
        }
        if (useDefaultMenu && engine.PauseMenu == null)
            engine.PauseMenu = PauseMenuProfile.X1;
    }
}
