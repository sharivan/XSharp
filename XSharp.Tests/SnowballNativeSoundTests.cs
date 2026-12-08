using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-4, false)]
    [InlineData(0, false)]
    [InlineData(2.75, false)]
    [InlineData(3, false)]
    [InlineData(3.00390625, true)]
    [InlineData(4, true)]
    [InlineData(7.75, true)]
    public void SnowballLandingSoundHasStrictNativeDownwardSpeedThreshold(double speed, bool audible)
    {
        var snow = PrepareSnowballAudioActor();
        snow.OriginalControl.Restore(snow.OriginalControl.Snapshot with
        { Contact=4, Upward=unchecked((short)(64-(((FixedSingle)speed).RawValue>>8))) });
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        typeof(Snowball).GetMethod("OnRolling", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(snow, [null, 0L]);
        if (!audible)
            Assert.Empty(requests);
        else
        {
            var request = Assert.Single(requests);
            Assert.Equal(0x57, request.Command);
            Assert.Equal(OriginalGame.X1, request.Game);
        }
    }

    private Snowball PrepareSnowballAudioActor()
    {
        foreach (var type in new[] { typeof(Snowball), typeof(SnowballDebrisEffect), typeof(SnowballDustEffect) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var sheet = new MemorySheet();
        foreach (string name in new[] { "Small", "Medium", "Big", "SmallestDebris", "SmallDebris", "MediumDebris", "BigDebris", "Dust" })
        {
            var sequence=sheet.AddFrameSquence(name);
            for(int i=0;i<(name is "Small" or "Medium" or "Big" ? 3 : 1);i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Snowball"] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")["snowballPalette"] = 0;
        Snowball snow = engine.Entities.Create<Snowball>(new
        {
            Origin = new Vector(100, 100)
        });
        snow.Spawn();
        snow.CreateResources();
        snow.NotifySpawn();
        snow.PostSpawn();
        return snow;
    }

    [Theory]
    [InlineData(null, 6)]
    [InlineData(4, 4)]
    [InlineData(0, 0)]
    public void SnowballBreakupQueuesAfterDebrisAttemptsEvenWhenSlotsAreExhausted(int? availableSlots, int expectedDebris)
    {
        var snow = PrepareSnowballAudioActor();
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        int countAtCue = -1;
        engine.NativeSoundRequested += r => { requests.Add(r); countAtCue = engine.Entities.OfType<SnowballDebrisEffect>().Count(); };
        try
        {
            if (availableSlots.HasValue)
                count.SetValue(engine.Entities, Consts.MAX_ENTITIES - availableSlots.Value);
            typeof(Snowball).GetMethod("OnExplode", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(snow, null);
            var request = Assert.Single(requests);
            Assert.Equal(0x57, request.Command);
            Assert.Equal("Snowball breakup", request.Action);
            Assert.Equal(expectedDebris, countAtCue);
            Assert.Equal(expectedDebris, engine.Entities.OfType<SnowballDebrisEffect>().Count());
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Fact]
    public void SnowballBreakLifecycleDoesNotRepeatTheCueOrAppendGenericExplosion()
    {
        var snow = PrepareSnowballAudioActor();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        snow.Break();
        snow.Break();
        Assert.True(snow.MarkedToRemove);
        Assert.Equal(0x57, Assert.Single(requests).Command);
        Assert.Equal(6, engine.Entities.OfType<SnowballDebrisEffect>().Count());
    }
}
