using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ScrapReviewTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local X1 source.";
        }
    }

    [SourceRomFact]
    public void CandidatePileFramesAreTheMechArmorFlashSequence()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        var art = Scrap.Data.Art;
        Assert.Equal(art.RomSha1, rom.Sha1);
        Assert.Equal(0x32, art.EventId);
        int sprites = rom.Profile.Sprites;
        var pair = rom.Read(sprites + (art.EventId - 1) * 2, 2);
        Assert.Equal(rom.Read(sprites + (0x67 - 1) * 2, 2), pair);
        Assert.Equal(0x52, pair[0]);
        Assert.Equal(0x49, pair[1]);

        int table = rom.Number(0xAFA000 + pair[0] * 3, 3);
        int flash = table + rom.Number(table + 0x0D * 2, 2);
        Assert.Equal(0xAFC700, flash);
        Assert.Equal(5, art.Move.Length);
        Assert.Equal(art.Move[0], Assert.Single(art.Idle));
        for (int i = 0; i < 10; i++)
        {
            int step = flash + i * 3;
            Assert.Equal(2, rom.Number(step));
            Assert.Equal(i == 9, (rom.Number(step + 1) & 0x80) != 0);
            Assert.Equal(art.Move[i % 5], rom.Number(step + 2));
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1ScrapReviewKeepsTheUnmappedVariantIdleEvenWithLaunchVelocityAtSpawn()
    {
        var definition = Prepare(typeof(Scrap));
        Assert.Contains(definition, X1EnemyRoster.Variants);
        Assert.DoesNotContain(definition, X1EnemyRoster.Definitions);
        var actor = engine.Entities.Create<Scrap>().Target;
        Vector origin = (100, 100);
        actor.Origin = origin;
        actor.LaunchVelocity = (3, -4);
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        actor.KillOnOffscreen = false;

        Assert.True(actor.UsesGenericController);
        Assert.Equal((FixedSingle) 0, actor.GetGravity());
        for (int age = 0; age <= 21; age++)
        {
            if (age > 0)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Equal(age, actor.ControllerAge);
            Assert.Equal("Idle", actor.CurrentAnimationName);
            Assert.Equal(origin, actor.Origin);
            Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
            Assert.False(actor.MarkedToRemove);
            Assert.Same(actor, Assert.Single(engine.Entities.OfType<ContentEnemy>()));
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
        }
    }
}
