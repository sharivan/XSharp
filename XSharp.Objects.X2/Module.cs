using XSharp.Engine.Content;

namespace XSharp.Objects.X2;

public sealed class X2ObjectsModule : IGameContentModule
{
    public string Id => "XSharp.Objects.X2";
    public void Register(EnemyContentRegistry registry)
    {
        registry.Register(OriginalGame.X2, 0x62, (engine, subtype, origin) =>
        {
            LiftPlatform platform = engine.Entities.Create<LiftPlatform>(new
            {
                Origin = origin,
                Subtype = subtype
            });
            platform.Place();
            return platform;
        });
    }
}
