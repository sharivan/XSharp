using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(96, 0)]
    [InlineData(-96, 0)]
    [InlineData(0, 64)]
    [InlineData(0, -64)]
    public void SlidameWaitsAtTheExcludedEdgeOfItsProximityWindow(int dx, int dy)
    {
        var body = SpawnSlidame(0);
        var player = Target();
        Vector start = body.Origin;
        player.Origin = start + (dx, dy);

        TickSlidame(body);
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        Assert.Equal("Idle", body.CurrentAnimationName);

        player.Origin = start + (dx - System.Math.Sign(dx), dy - System.Math.Sign(dy));
        TickSlidame(body);
        Assert.Equal(start, body.Origin);
        TickSlidame(body);
        Assert.Equal(start + (0, -FixedSingle.FromSubpixels(0x02A0)), body.Origin);
    }

    [Theory]
    [InlineData(0, 422, 105)]
    [InlineData(1, 294, 154)]
    [InlineData(2, 238, 175)]
    [InlineData(3, 238, 175)]
    [InlineData(4, 142, 212)]
    public void SlidameReachesItsSubtypeAnchorOnTheOriginalMovementUpdate(int subtype, int targetY, int updates)
    {
        var body = SpawnSlidame((ushort)subtype);
        var player = Target();
        player.Origin = body.Origin + (95, 63);
        var cues = new List<int>();
        engine.NativeSoundRequested += cue => cues.Add(cue.Command);

        TickSlidame(body);
        Assert.Equal(new Vector(100, 700), body.Origin);
        player.Origin = (0, 0);

        FixedSingle step = FixedSingle.FromSubpixels(0x02A0);
        for (int i = 1; i < updates; i++)
        {
            TickSlidame(body);
            Assert.Equal(new Vector(100, 700 - step * i), body.Origin);
            Assert.Equal(new Vector(0, -step), body.Velocity);
        }

        TickSlidame(body);
        Assert.Equal(new Vector(100, targetY), body.Origin);
        for (int frame = 0; frame < 3; frame++)
        {
            Assert.Equal(new Vector(0, -step), body.Velocity);
            TickSlidame(body);
            Assert.Equal(new Vector(100, targetY), body.Origin);
        }
        Assert.Empty(cues);
    }

    [Theory]
    [InlineData(0, 0x71, "Song-19", false)]
    [InlineData(0, 0x71, "Song-19", true)]
    [InlineData(9, 0x72, "Song-29", false)]
    public void SlidameSidesFollowTerrainAndQueueTheFieldCues(ushort stage, byte command, string context, bool originalMaps)
    {
        Set("currentLevel", stage);
        Floor();
        if (originalMaps) SetSlidameIntroPackage();
        var body = SpawnSlidame(0, new Vector(256, 688));
        var player = Target();
        player.Origin = (183, 688);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        for (int tick = 51; tick <= 365; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
            AdvanceSlidameEncounter(body);
            // The reference encounter started at x=6528, this fixture at x=256.
            var devices = engine.Entities.OfType<Sprite>()
                .Where(entity => entity.Alive && entity.GetType().Name == "SlidameSideDevice")
                .OrderBy(entity => (double)entity.Origin.X).ToArray();
            if (tick == 156) Assert.Equal(new Vector[] { (240, 415), (270, 415) }, devices.Select(d => d.Origin));
            if (tick == 190 || tick == 230)
                Assert.Equal(new Vector[] { (174, 415), (336, 415) }, devices.Select(d => d.Origin));
            if (tick == 364)
                Assert.Equal(new Vector[] { (240.5, 415), (269.5, 415) }, devices.Select(d => d.Origin));
        }

        var movement = requests.Where(r => r.Command == command).ToArray();
        Assert.Equal(16, movement.Length);
        Assert.All(movement, request => Assert.Equal(context, request.Context));
        Assert.Equal(Enumerable.Range(0, 8).SelectMany(i => Enumerable.Repeat(240L + 16L * i, 2)),
            movement.Select(request => request.Frame));
        var closure = requests.Where(r => r.Command == 0x5D).ToArray();
        Assert.Equal(Enumerable.Range(358, 8).Select(tick => (long)tick), closure.Select(request => request.Frame));
        Assert.All(closure, request => Assert.Equal("Common", request.Context));
        Assert.Equal(new Vector(256, 410), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.RequestedPhysicsOrigin - body.Origin);

        // The prototype's templates remain untouched. Only a revision-pinned
        // imported package uses the Slidame rows, at the field positions.
        var layout = engine.World.ForegroundLayout;
        string changes = layout.CaptureMapChanges();
        if (!originalMaps)
        {
            Assert.Equal("[]", changes);
            return;
        }

        using var cells = JsonDocument.Parse(changes);
        Assert.Equal(244, cells.RootElement.GetArrayLength());
        string canonical = string.Join("\n", cells.RootElement.EnumerateArray()
            .Select(cell => $"{cell.GetProperty("Row").GetInt32()},{cell.GetProperty("Col").GetInt32()},{cell.GetProperty("Map").GetInt32()}"));
        Assert.Equal("72825CAC007E86760CDB269582487A35FBABF90A8E40ECCE0F988294E3B991A4",
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))));
        layout.RestoreMapChanges(changes);
        Assert.Equal(changes, layout.CaptureMapChanges());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SlidameFieldContactHonorsNoClipInImportedLevels(bool noClip)
    {
        var body = PrepareSlidameContactEncounter(out var player);
        var field = Assert.Single(engine.Entities.OfType<SlidameField>(), field => field.FieldType == 1 && field.StartOffset < 0);
        player.NoClip = noClip;
        player.Origin = field.Origin + (12, 0);
        Vector before = player.Origin;
        AdvanceSlidameEncounter(body);
        Assert.Equal(before + (noClip ? 0 : 4, 0), player.Origin);
        Assert.Equal(32, (int)player.Health);
    }

    [Theory]
    [InlineData(ArmorParts.None, 10)]
    [InlineData(ArmorParts.Body, 12)]
    public void SlidamePairedFieldContactAppliesTheNativeCrushDamageThroughInvulnerability(ArmorParts parts, int hp)
    {
        var body = PrepareSlidameContactEncounter(out var player);
        var manager = new LevelTestGameManager(new LevelDefinition("slidame-contact", () => new MemoryStream()));
        manager.Context.Armor = parts;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var middle = engine.Entities.OfType<SlidameField>().Where(field => field.FieldType == 1).ToArray();
        Assert.Equal(2, middle.Length);
        var left = middle.Single(field => field.StartOffset < 0);
        var right = middle.Single(field => field.StartOffset > 0);
        for (int i = 232; i <= 358 && right.PixelOrigin.X - left.PixelOrigin.X > 28; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)i);
            AdvanceSlidameEncounter(body);
        }
        Assert.Equal(28, (int)(right.PixelOrigin.X - left.PixelOrigin.X));
        player.MakeInvincible();
        player.Health = 60;
        player.Origin = (left.Origin.X.Floor() + 14, 551);
        Vector before = player.Origin;
        AdvanceSlidameEncounter(body);
        Assert.Equal(before + (-1, 0), player.Origin);
        Assert.Equal(hp, (int)player.Health);
    }

    private Slidame PrepareSlidameContactEncounter(out Player player)
    {
        Floor();
        SetSlidameIntroPackage();
        var body = SpawnSlidame(0, (256, 688));
        player = Target();
        player.Origin = (183, 688);
        engine.Camera.LeftTop = (128, 512);
        engine.World.ForegroundLayout.AddMap((160, 400), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((336, 400), CollisionData.SOLID);

        for (int i = 51; i <= 231; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)i);
            AdvanceSlidameEncounter(body);
            player.Origin = (0, 0);
        }

        return body;
    }

    private void SetSlidameIntroPackage()
    {
        var package = LevelPackageTests.Fixture();
        package["level.json"]["game"] = "X2";
        package["level.json"]["stageId"] = 0;
        package["level.json"]["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        var tilemap = package["tilemaps/test.json"];
        package.Remove("tilemaps/test.json");
        package.Add("tilemaps/ForegroundTilemap.json", tilemap);
        tilemap["name"] = "ForegroundTilemap";
        package["blocks/blocks.json"][0]!["tilemap"] = "ForegroundTilemap";
        var maps = tilemap["maps"]!.AsArray();
        for (int id = 1; id <= 5; id++)
        {
            var copy = maps[0]!.DeepClone();
            copy["id"] = id;
            maps.Add(copy);
        }
        using var input = LevelPackageTests.Archive(package);
        Set("customLevelPackage", LevelPackage.Read(input));
    }

    private void AdvanceSlidameEncounter(Slidame body)
    {
        var actors = engine.Entities.Where(entity => entity.Alive && !entity.MarkedToRemove &&
            entity.GetType().Name.StartsWith("Slidame", StringComparison.Ordinal))
            .OrderBy(entity => entity.UpdateAfterCamera).ThenBy(entity => entity.ControllerPriority).ToArray();
        foreach (var actor in actors)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        foreach (var entity in engine.Entities.Where(entity => entity.Spawning).ToArray())
        {
            if (entity is Sprite sprite) sprite.CreateResources();
            entity.NotifySpawn();
            entity.PostSpawn();
        }
    }

    private void PrepareSlidameParts()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in typeof(Slidame).Assembly.GetTypes()
            .Where(type => type.Name.StartsWith("Slidame", StringComparison.Ordinal) && typeof(Entity).IsAssignableFrom(type))
            .Append(typeof(SnesObjectPoolController)))
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
    }

    private Slidame SpawnSlidame(ushort subtype, Vector? origin = null)
    {
        PrepareSlidameParts();
        Prepare(typeof(Slidame));
        Slidame body = engine.Entities.Create<Slidame>(new
        {
            Origin = origin ?? new Vector(100.5, 700.5), Subtype = subtype,
        });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickSlidame(Slidame body)
    {
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }
}
