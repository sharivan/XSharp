using XSharp.Engine.Content;

namespace XSharp.Gameplay.X2;

/// <summary>Optional X2 level simulation, independent of enemy/boss and visual/audio modules.</summary>
public sealed class X2GameplayModule : IGameContentModule
{
    public string Id => "XSharp.Gameplay.X2";
    public bool EnableNativeBuster
    {
        get; init;
    }
    public bool EnableNativeDust
    {
        get; init;
    }
    /// <summary>Optional effective/requested camera-bound transitions; independent of player physics.</summary>
    public bool EnableNativeCameraBounds
    {
        get; init;
    }
    /// <summary>Experimental sprite-00 animation/transfer simulation; visual substitution and native pacing are separate.</summary>
    public bool EnableNativePlayerAnimation
    {
        get; init;
    }
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterX2ReadyAdmission(X2ReadyAdmission.Resume);
        registry.RegisterX2RematchMenu<X2StageReturnHUD>();
        registry.RegisterLevelController(OriginalGame.X2, 2,
            "weather-selection", engine => (WeatherSelectionController) engine.Entities.Create<WeatherSelectionController>());
        if (EnableNativeCameraBounds)
            registry.RegisterGameController(OriginalGame.X2, "camera-bounds", engine =>
                (CameraBoundsController) engine.Entities.Create<CameraBoundsController>());
        if (EnableNativePlayerAnimation)
            registry.RegisterGameController(OriginalGame.X2, "player-animation", engine => (PlayerAnimationController) engine.Entities.Create<PlayerAnimationController>());
        if (!EnableNativeBuster && !EnableNativeDust)
            return;
        registry.RegisterGameController(OriginalGame.X2, "player-weapons", engine => (PlayerWeaponController) engine.Entities.Create<PlayerWeaponController>(new { EnableNativeDust }));
        if (EnableNativeDust)
        {
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.WallKick, (_, _) => null!);
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.DashSmoke, (_, _) => null!);
            registry.RegisterPlayerEffect(OriginalGame.X2, PlayerEffectKind.DashSpark, (_, _) => null!);
        }
        if (!EnableNativeBuster)
            return;
        foreach (var kind in Enum.GetValues<PlayerWeaponKind>())
            registry.RegisterPlayerWeapon(OriginalGame.X2, kind, (engine, player, _, dash) =>
                engine.Entities.OfType<PlayerWeaponController>().Single().Create(player, kind, dash));
    }
}
