using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Players;

namespace XSharp.Demo;

/// <summary>Penguin demo host defaults. Gameplay profiles remain independently configurable.</summary>
public static class PenguinDemoConfiguration
{
    /// <summary>A fresh demo session has no equipment. Keep the strict X1 rules
    /// independent of explicit profile equipment and startup convar overrides.</summary>
    public static void ConfigurePlayer(BaseEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);
        engine.PlayerProfile = PlayerProfile.X1Strict;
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
