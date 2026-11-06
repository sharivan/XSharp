using XSharp.Engine.Content;

namespace XSharp.Gameplay.X2;

/// <summary>Optional X2 level simulation, independent of enemy/boss and visual/audio modules.</summary>
public sealed class X2GameplayModule : IGameContentModule
{
    public string Id => "XSharp.Gameplay.X2";
    public void Register(EnemyContentRegistry registry) => registry.RegisterLevelController(OriginalGame.X2, 2,
        "weather-selection", engine => (WeatherSelectionController)engine.Entities.Create<WeatherSelectionController>());
}
