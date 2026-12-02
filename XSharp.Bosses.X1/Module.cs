using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

namespace XSharp.Bosses.X1;

public sealed class X1BossesModule : IGameContentModule
{
    public string Id => "XSharp.Bosses.X1";
    public void Register(EnemyContentRegistry registry)
    {
        registry.RegisterLegacyType("XSharp", typeof(Bosspider));
        registry.RegisterLegacyType("XSharp", typeof(BosspiderState));
        registry.RegisterLegacyType("XSharp", typeof(Petitpider));
        registry.RegisterLegacyType("XSharp", typeof(PetitpiderState));
        registry.Register(OriginalGame.X1, 0x63, (engine, subtype, origin) => (Sprite) engine.AddBosspider(subtype, origin));
    }
}
