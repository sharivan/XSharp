using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidS38RemovalRetiresTheEntireChassisEvenAfterTheComponentPass(bool releaseFirst)
    {
        Prepare(typeof(PararoidS38));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(PararoidS38Junk), typeof(PararoidS38Components),
            typeof(PararoidS38Part), typeof(PararoidS38CenterVisual), typeof(PararoidS38Limb) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var data in new[] { PararoidS38Part.Data, PararoidS38CenterVisual.Data })
        {
            var sheet = new MemorySheet();
            XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, data);
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            Get<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
            sheets.Add(sheet);
            Get<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        }
        var body = engine.Entities.Create<PararoidS38>().Target;
        var chassis = engine.Entities.Create<PararoidS38Junk>().Target;
        chassis.Initialize(body, (100, 100));
        chassis.Spawn();
        chassis.NotifySpawn();
        chassis.PostSpawn();
        var components = engine.Entities.Create<PararoidS38Components>().Target;
        components.Initialize(chassis, (100, 100));
        components.Spawn();
        components.NotifySpawn();
        components.PostSpawn();
        components.Advance((100, 100), Direction.LEFT, 2);
        CompleteSpawns();
        var children = engine.Entities.Where(actor =>
            actor is PararoidS38Part or PararoidS38Limb or PararoidS38CenterVisual).ToArray();
        Assert.Equal(5, children.Length);
        components.PreThink();
        components.DoFrame();
        Assert.False(components.MarkedToRemove);

        // The factory can release the chassis after the component pass, before
        // the next OnThink. A late update must also tolerate an invalidated owner.
        if (!releaseFirst) chassis.Kill();
        engine.Entities.Remove(chassis);
        Assert.Null(components.Chassis.Target);
        if (releaseFirst)
        {
            components.PreThink();
            components.DoFrame();
        }
        Assert.True(components.MarkedToRemove);
        Assert.All(children, child => Assert.True(child.MarkedToRemove));
        Assert.False(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, 2976, 352, 0, 512, 2806, 256, PararoidS38Entrance.Assembly)]
    [InlineData(1, 4000, 1888, 2816, 256, 3830, 1792, PararoidS38Entrance.Underground)]
    public void PararoidS38SmokeEntersThePlacementColumnBeforePositioningTheCamera(
        int source, int eventX, int eventY, int startX, int startY,
        int targetX, int targetY, PararoidS38Entrance entrance)
    {
        PrepareX2CameraPool(false);
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 4096), 16, 32));
        Prepare(typeof(PararoidS38));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x12, engine,
            (ushort) source, (eventX, eventY), out var actor));
        var body = Assert.IsType<PararoidS38>(actor);
        Assert.Equal(entrance, body.Entrance);
        Assert.True(body.MatchesEncounterPlacement);
        Assert.True(body.SpawnOnCameraColumn);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());

        void Scan(int left, int top)
        {
            // Camera.Origin is the midpoint of the camera's square tracking area.
            engine.Camera.SetOrigin(left + 128, top + 128, false);
            Assert.Equal(new Vector(left, top), engine.Camera.LeftTop);
            scanner.OnCameraUpdated();
        }

        Scan(startX, startY);
        // The previous direct teleport skips the interior column. Waiting
        // at the target cannot expose the missing record.
        for (int i = 0; i < 20; i++)
            Scan(targetX, targetY);
        Assert.False(body.Spawning);
        Assert.False(body.Alive);

        Scan(startX, startY);
        int crossing = (eventX & ~31) - engine.Camera.Width.Floor();
        Scan(crossing - 1, targetY);
        Assert.False(body.Spawning);
        Scan(crossing, targetY);
        Assert.True(body.Spawning);
        Scan(targetX, targetY);
        Assert.True(body.Spawning);
        Assert.Equal(new Vector(eventX, eventY), body.Origin);
    }
}
