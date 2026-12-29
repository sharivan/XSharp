using XSharp.Bosses.X3;
using XSharp.Engine.Content;
using Xunit;

namespace XSharp.Tests;

public sealed class X3DoctorAdmissionTests
{
    [Fact]
    public void DoctorDopplerIsOwnedByTheOptionalBossModule()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new Enemies.X3.X3EnemiesModule());
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X3, 0x48));
        registry.RegisterModule(new X3BossesModule());
        Assert.Equal("XSharp.Bosses.X3.DoctorDoppler", registry.GetDefaultActorType(OriginalGame.X3, 0x48)?.FullName);
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x48));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X1, 0x48));
    }
}
