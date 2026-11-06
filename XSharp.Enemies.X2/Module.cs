using XSharp.Engine;
using XSharp.Engine.Content;

namespace XSharp.Enemies.X2;

public sealed class X2EnemiesModule : IGameContentModule
{
    public string Id => "XSharp.Enemies.X2";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.Scriver));
        registry.RegisterLegacyType("XSharp", typeof(XSharp.Engine.Entities.Enemies.ScriverState));
        registry.Register(OriginalGame.X2, 0x09, (engine, subtype, origin) => (XSharp.Engine.Entities.Sprite)engine.AddScriver(subtype, origin));
        // Aclanda's components stay unregistered until its actor/collision/lifecycle adapter is validated.
    }
}
