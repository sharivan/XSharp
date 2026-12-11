using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private AxeMax PrepareAxeMaxAudioActor(int trunks)
    {
        foreach (var type in new[] { typeof(AxeMax), typeof(AxeMaxTrunkBase), typeof(AxeMaxTrunk), typeof(AxeMaxLumberjack), typeof(AxeMaxTrunkHurtbox) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var sheet = new MemorySheet();
        foreach (string name in new[] { "TrunkBase", "TrunkIdle", "TrunkThrown", "Idle", "Laughing", "Throwing" })
        {
            var sequence=sheet.AddFrameSquence(name);
            for(int i=0;i<(name.StartsWith("Trunk")?1:14);i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["AxeMax"] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")["axeMaxPalette"] = 0;
        AxeMax actor = engine.Entities.Create<AxeMax>(new
        {
            Origin = new Vector(100, 100),
            TrunkCount = trunks
        });
        actor.Spawn();
        return actor;
    }

    private void InitializePendingAxeMaxSprites()
    {
        for (int pass = 0; pass < 8; pass++)
        {
            var pending = engine.Entities.OfType<Sprite>().Where(sprite => sprite.Spawning).ToArray();
            if (pending.Length == 0)
                return;
            foreach (var sprite in pending)
            {
                sprite.CreateResources();
                sprite.NotifySpawn();
                sprite.PostSpawn();
            }
        }
        Assert.Fail("Axe Max's pending sprite initialization did not terminate.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void AxeMaxQueuesFormationForBaseAndEachLogButNotWhenThrowing(int logs)
    {
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var actor = PrepareAxeMaxAudioActor(logs);
        InitializePendingAxeMaxSprites();
        Assert.Equal(logs + 1, requests.Count);
        Assert.Single(requests, r => r.Source == typeof(AxeMaxTrunkBase).FullName);
        Assert.Equal(logs, requests.Count(r => r.Source == typeof(AxeMaxTrunk).FullName));
        Assert.All(requests, r => { Assert.Equal(OriginalGame.X1, r.Game); Assert.Equal(0x7D, r.Command); Assert.Equal("Axe Max log formation", r.Action); });
        var trunk = actor.TrunkBase.TrunkPile[0].Target;
        trunk.Throw(Direction.LEFT);
        trunk.Throw(Direction.LEFT);
        Assert.True(trunk.Thrown);
        Assert.Equal(logs + 1, requests.Count);
    }

    [Fact]
    public void AxeMaxRegeneratingLogRequestsOnlyItsOwnFormationCue()
    {
        var actor = PrepareAxeMaxAudioActor(2);
        InitializePendingAxeMaxSprites();
        typeof(AxeMaxTrunkBase).GetProperty(nameof(AxeMaxTrunkBase.FirstRegenerating))!.SetValue(actor.TrunkBase, false);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        AxeMaxTrunk log = engine.Entities.Create<AxeMaxTrunk>(new
        {
            TrunkBase = actor.TrunkBase,
            TrunkIndex = -1,
            Origin = actor.Origin
        });
        log.Spawn();
        InitializePendingAxeMaxSprites();
        var request = Assert.Single(requests);
        Assert.Equal(0x7D, request.Command);
        Assert.Equal(typeof(AxeMaxTrunk).FullName, request.Source);
        Assert.True(log.Rising);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(3, 1)]
    [InlineData(4, 2)]
    public void AxeMaxFormationDoesNotCreateALogWithoutRoomForItsHurtbox(int slots, int expectedLogs)
    {
        PrepareAxeMaxAudioActor(2);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            count.SetValue(engine.Entities, Consts.MAX_ENTITIES - slots);
            InitializePendingAxeMaxSprites();
            Assert.Equal(expectedLogs, engine.Entities.OfType<AxeMaxTrunk>().Count());
            Assert.Equal(expectedLogs, engine.Entities.OfType<AxeMaxTrunkHurtbox>().Count());
            Assert.Equal(expectedLogs + 1, requests.Count);
            Assert.All(requests, r => Assert.Equal(0x7D, r.Command));
        }
        finally { count.SetValue(engine.Entities, previous); }
    }
}
