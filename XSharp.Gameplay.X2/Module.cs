using XSharp.Engine.Content;

namespace XSharp.Gameplay.X2;

/// <summary>Optional X2 level simulation, independent of enemy/boss and visual/audio modules.</summary>
public sealed class X2GameplayModule : IGameContentModule
{
    public string Id => "XSharp.Gameplay.X2";
    public bool EnableNativeBuster { get; init; }
    public bool EnableNativeDust { get; init; }
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterLevelController(OriginalGame.X2, 2,
            "weather-selection", engine => (WeatherSelectionController)engine.Entities.Create<WeatherSelectionController>());
        if (!EnableNativeBuster && !EnableNativeDust) return;
        registry.RegisterGameController(OriginalGame.X2, "player-weapons", engine => (PlayerWeaponController)engine.Entities.Create<PlayerWeaponController>(new { EnableNativeDust }));
        if (EnableNativeDust)
        {
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.WallKick, (_, _) => null!);
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.DashSmoke, (_, _) => null!);
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.DashSpark, (_, _) => null!);
        }
        if (!EnableNativeBuster) return;
        foreach (var kind in Enum.GetValues<PlayerWeaponKind>())
            registry.RegisterPlayerWeapon(OriginalGame.X2, kind, (engine, player, _, dash) =>
                engine.Entities.OfType<PlayerWeaponController>().Single().Create(player, kind, dash));
    }
}
