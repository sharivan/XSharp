using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(true, true, true)]
    public void CoveredPararoidBodyUsesItsPreviousAdmissionAndInclusiveEdge(bool right, bool armor, bool vertical)
    {
        PrepareX2EncounterPlayer();
        var (body, _, tip) = ArmPararoidReceiver(right, false, armor);
        tip.Alive = false;
        var session = new DemoGameManager("contact", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, session);
        var channel = new Mock<SoundChannel>(MockBehavior.Loose, 0f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        var player = NewX2EncounterPlayer();
        player.NoClip = false;
        player.CheckTouchingEntities = true;
        player.Health = 16;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(body.Origin, false);
        if (armor) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));

        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        int sign = right ? -1 : 1;
        void Visit(int offset, bool submitted)
        {
            player.Origin = body.Origin + (vertical ? new Vector(sign * 9, -52 - offset) : new Vector(sign * (23 + offset), -13));
            body.Visible = submitted;
            typeof(PararoidS38).GetMethod("UpdateController", flags)!.Invoke(body, null);
            if (!body.OwnsPlayerCollisionPass && body.CheckTouchingEntities &&
                (bool)typeof(Sprite).GetMethod("CheckTouching", flags)!.Invoke(body, [player])!)
                typeof(Enemy).GetMethod("OnTouching", flags)!.Invoke(body, [player]);
        }

        // The body still has its protective shell. The opening itself has
        // no player contact until +$33 clears and the draw gate opens.
        Assert.Equal(4, body.ContactDamage.Floor());
        Visit(-1, false);
        Assert.Equal(16, player.Health.Floor());
        Visit(1, true);
        Assert.Equal(16, player.Health.Floor());
        Visit(0, true);
        Assert.Equal(armor ? 13 : 12, player.Health.Floor());
        Visit(-1, true);
        Assert.Equal(armor ? 13 : 12, player.Health.Floor());
        Assert.Equal(30, body.Armor!.Health.Floor());
        Assert.Equal(36, body.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidChangesItsContactStrengthOnlyOnCompletingAttachment(bool underground)
    {
        var (body, _) = PreparePararoidEntry(true, underground);
        int waiting = 0;
        while (!body.ReflectShots && waiting < 500)
        {
            Assert.Equal(2, body.ContactDamage.Floor());
            Assert.False(body.CheckTouchingEntities);
            AdvancePararoidEntry(body);
            waiting++;
        }
        Assert.True(waiting > 0 && body.ReflectShots);
        Assert.True(body.CheckTouchingEntities);
        Assert.Equal(4, body.ContactDamage.Floor());
        AdvancePararoidEntry(body);
        Assert.Equal(4, body.ContactDamage.Floor());
    }
}
