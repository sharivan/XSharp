using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X1;

public sealed class X1EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X1";
    public void Register(EnemyContentRegistry registry)
    {
        X1EnemyRoster.Register(registry);
        registry.RegisterEntityFactory("logic_sea_attacker_spawner", (engine, origin) =>
        {
            SeaAttackerSpawner emitter=engine.Entities.Create<SeaAttackerSpawner>(new { Origin=origin });
            emitter.Place();return emitter;
        });
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFaller));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFallerMotion));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.SineFallerState));
        // $81:D356 tests zero/nonzero; every nonzero native subtype selects group13.
        registry.Register(OriginalGame.X1, 0x10, (engine, subtype, origin) => subtype == 0 ? (XSharp.Engine.Entities.Sprite) engine.AddSineFaller(origin) : subtype <= byte.MaxValue ? XSharp.Enemies.Common.ContentEnemyRegistration.Create(engine, GroundSineFaller.Data, subtype, origin) : null);
    }
}
