using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x01, Direction.RIGHT)]
    [InlineData(0x08, Direction.RIGHT)]
    [InlineData(0x81, Direction.LEFT)]
    public void ImportedHoverPlatformUsesTheOriginalDirectionBit(ushort subtype, Direction expected)
    {
        PrepareFacingSprite<HoverPlatform>("HoverPlatform", "Moving", 1);
        var platform = Assert.IsType<HoverPlatform>(engine.AddObjectEvent(0x16, subtype, (128, 128)));
        platform.Spawn();

        Assert.Equal(expected, platform.Direction);
    }

    [Theory]
    [InlineData(0x00, Direction.LEFT, 192)]
    [InlineData(0x40, Direction.RIGHT, 64)]
    public void AclandaHeadSpawnsWithItsParentsFacing(byte subtype, Direction expected, int playerX)
    {
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(XSharp.Enemies.X2.X2ActorDispatcher).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(XSharp.Enemies.X2.X2ActorDispatcher)) { Called = true };
        Target().Origin = (playerX, 128);

        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        Aclanda body = engine.AddAclanda(subtype, (128, 128)).Target;
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(expected, body.Direction);

        var head = Assert.Single(engine.Entities.OfType<Aclanda>(), actor => actor.IsHead);
        head.NotifySpawn();
        Assert.Equal(expected, head.Direction);
        head.PostSpawn();
        Assert.Equal(expected, head.Direction);
    }

    [Theory]
    [InlineData(0x00, 64, false)]
    [InlineData(0x00, 192, false)]
    [InlineData(0x80, 64, true)]
    [InlineData(0x80, 192, true)]
    public void TrapperKeepsItsHorizontalOrientationAndUsesThePlacementVerticalFlip(ushort subtype, int playerX, bool upsideDown)
    {
        var definition = Prepare(typeof(XSharp.Enemies.X3.Trapper));
        Target().Origin = (playerX, 128);
        var trapper = XSharp.Enemies.Common.ContentEnemyRegistration.Create(engine, definition, subtype, (128, 128));
        trapper.Spawn();
        trapper.NotifySpawn();
        trapper.PostSpawn();

        Assert.Equal(trapper.DefaultDirection, trapper.Direction);
        Assert.Equal(upsideDown, trapper.UpsideDown);
    }

    private void PrepareFacingSprite<T>(string sheetName, string sequenceName, int frameCount)
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(T).AssemblyQualifiedName!] = new PrecacheAction(typeof(T)) { Called = true };
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence(sequenceName);
        for (int frame = 0; frame < frameCount; frame++)
            sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("spriteSheetsByName")[sheetName] = sheets.Count;
        sheets.Add(sheet);
    }
}
