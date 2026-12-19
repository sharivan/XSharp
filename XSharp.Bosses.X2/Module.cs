using XSharp.Engine.Content;

namespace XSharp.Bosses.X2;

public sealed class X2BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X2";
    public void Register(EnemyContentRegistry registry)
    {
        registry.Register(OriginalGame.X2, 0x35, (engine, variant, origin) =>
        {
            // Only the primary body is placed. The other roles are born from its requests.
            if (variant != 0) return null;
            OverdriveOstrich body = engine.Entities.Create<OverdriveOstrich>(new { Origin = origin, SpawnOnCameraColumn = true, Rematch = engine.CurrentStage == 12 });
            body?.Place(respawnable: false);
            return body;
        }, typeof(OverdriveOstrich));
        registry.Register(OriginalGame.X2, 0x3E, (engine, variant, origin) =>
        {
            if (variant != 0) return null;
            OverdriveRocket rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = origin, SpawnOnCameraColumn = true });
            rocket?.Place(respawnable: false);
            return rocket;
        }, typeof(OverdriveRocket));
    }
}
