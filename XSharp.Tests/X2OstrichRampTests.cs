using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 8, 64, 16, 64, "3BAD11D2A53E493D05EBCB6B14B9678A4D433C89FFBF0C8737AB8635963140C8")]
    [InlineData(1, 8, 49, 57, 57, "BF6BACDB84785513C387633842EB2768B822F4065A9015C14539D8527597DE72")]
    [InlineData(2, 4, 35, 66, 45, "65D3FB67D6D275B2D664129623F485E824D70FF7C08289FC3BC2E09D5F08C38E")]
    public void X2OstrichRampLoadsAllThreeGroup76Poses(int index, int x, int y, int w, int h, string digest)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/OstrichRamp.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 3, reader.ReadBytes(19 * 32), colors);
        Assert.Equal(stream.Length, stream.Position);
        var frame = group.Frames[index];
        Assert.Equal((x, y, w, h), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()))));
    }

    private (Enemy Ramp, SandAttackProbe Shot, Player Player) StartOstrichRamp(int index, bool terrain, bool useBanks = false)
    {
        var package = PalettePackage("X2", 7);
        var loader = new JsonLevelLoader(package);
        var events = package.Entries["events/native.json"];
        var row = events[index];
        Assert.Equal(3, row.GetProperty("type").GetInt32());
        Assert.Equal(0x52, row.GetProperty("id").GetInt32());
        int x = row.GetProperty("x").GetInt32(), y = row.GetProperty("y").GetInt32();
        var subtype = row.GetProperty("subtype").GetUInt16();
        PrepareEventSpawning();
        if (!useBanks) PrepareFacingSprite<OstrichRamp>("X2 Ostrich Ramp", "Original", 3);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(SandAttackProbe).AssemblyQualifiedName!] =
            new(typeof(SandAttackProbe)) { Called = true };
        if (terrain)
        {
            Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
                .Returns<int>(id => new Mock<Scene>(id).Object);
            loader.ApplyGeometry(engine);
        }
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new X2EnemiesModule());
        var player = Target();
        player.Origin = (x - 80, y - 16);
        typeof(Sprite).GetField("spriteCollider", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y - 24), false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x52, engine, subtype, (x, y), out var actor));
        var wall = Assert.IsAssignableFrom<Enemy>(actor);
        Assert.True(wall.SpawnOnNear);
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(wall.Alive);
        Assert.Equal(100, wall.ControllerPriority);
        TickSandActor(wall);
        Assert.Equal(new Vector(x - 16, y), wall.Origin);
        Assert.Equal((byte?)4, wall.OriginalObjectPalette);
        Assert.False(wall.Visible);
        var shot = engine.Entities.Create<SandAttackProbe>().Target;
        shot.Alive = true;
        shot.Bind(player);
        shot.Origin = wall.Origin + (0, -32);
        shot.Damage = 127;
        return (wall, shot, player);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 81)]
    [InlineData(false, 85)]
    public void X2OstrichPillarDrawsTheStandingTippingAndRampFrames(bool mounted, int marker)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        engine.PrecachePalette("flashingPalette", Enemy.FLASHING_PALETTE);
        var (wall, shot, player) = StartOstrichRamp(marker, true, useBanks: true);
        shot.Origin = player.Origin;
        TickSandActor(wall);
        AssertRoomDraw(wall, OstrichRamp.SheetName);
        Assert.Equal(0, wall.CurrentAnimation.CurrentFrame);
        shot.Origin = wall.Origin + (0, -32);
        shot.NativeWeaponIndex = 10;
        TickSandActor(wall);
        AssertRoomDraw(wall, OstrichRamp.SheetName, paletteName: "flashingPalette");
        Assert.Equal(1, wall.CurrentAnimation.CurrentFrame);
        for (int i = 0; i < 5; i++) TickSandActor(wall);
        AssertRoomDraw(wall, OstrichRamp.SheetName);
        Assert.Equal(2, wall.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 2)]
    public void X2OstrichRampReentryRetainsOnlyCompletedConversions(int waits, int expectedImage)
    {
        var (wall, shot, player) = StartOstrichRamp(1, true);
        var center = wall.Origin;
        shot.NativeWeaponIndex = 10;
        TickSandActor(wall);
        Assert.Equal(25, shot.LastDamage);
        TickSandActor(wall, waits);
        engine.Camera.SetOrigin(center + (196, 0), false);
        TickSandActor(wall);
        Assert.False(wall.MarkedToRemove);
        Assert.False(wall.Visible);
        TickSandActor(wall);
        Assert.True(wall.KilledOnOffscreen);
        FinishRemoval(wall);
        shot.Alive = false;
        player.Origin = center + (-72, 0);
        engine.Camera.SetOrigin(center, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(wall.Alive);
        TickSandActor(wall, 2);
        Assert.Equal(center, wall.Origin);
        Assert.Equal(expectedImage, wall.CurrentAnimation.CurrentFrame);
        Assert.Equal(15, wall.Health.Floor());
    }

    [Theory]
    [InlineData(1, 158, 0x1B, 0x23, 0x0314, 0x21)]
    [InlineData(81, 267, 0x2F, 0x27, 0x0313, 0x2B)]
    [InlineData(85, 267, 0x2F, 0x27, 0x0313, 0x2B)]
    public void X2OstrichRampUsesTheClassThreeRowAndCommitsTenCellsAfterTheFourCount(
        int index, int old, int cap, int middle, int seam, int foot)
    {
        var (wall, shot, player) = StartOstrichRamp(index, true);
        var center = wall.Origin;
        var solid = Assert.IsAssignableFrom<IPlayerSolidContactSource>(wall);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.Equal(15, wall.Health.Floor());
        Assert.Equal(new Box(center, (-8, -67), (8, 3)), wall.Hitbox);
        shot.NativeWeaponIndex = 7;
        TickSandActor(wall);
        Assert.Equal(1, shot.Reflections);
        Assert.Equal(15, wall.Health.Floor());
        Assert.True(wall.Visible);
        Assert.Equal(0, wall.CurrentAnimation.CurrentFrame);
        shot.NativeWeaponIndex = 0;
        for (int i = 1; i <= 4; i++)
        {
            TickSandActor(wall);
            Assert.Equal(3, shot.LastDamage);
            Assert.Equal(15 - 3 * i, wall.Health.Floor());
        }
        player.Origin = center + (-12, -32);
        TickSandActor(wall);
        Assert.Equal(0, wall.Health.Floor());
        Assert.False(wall.MarkedToRemove);
        Assert.Equal(Direction.RIGHT, solid.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(center + (-14, -32), player.Origin);
        Assert.Equal(1, wall.CurrentAnimation.CurrentFrame);
        Assert.Contains(cues, cue => cue.Command == 0x22);
        player.Origin = center + (31.5, -12.25);
        var before = player.Origin;
        void Check(int x, int y, int map) => Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", map),
            engine.World.ForegroundLayout.GetMapFrom(center + (x, y) + Consts.WORLD_OFFSET));
        for (int i = 0; i < 4; i++)
        {
            TickSandActor(wall);
            Check(0, -16, old);
            Assert.Equal(1, wall.CurrentAnimation.CurrentFrame);
            Assert.Equal(before, player.Origin);
            Assert.Equal(Direction.NONE, solid.GetPlayerSolidContact(player).BlockingSides);
        }
        TickSandActor(wall);
        Assert.Equal(before, player.Origin);
        Assert.Equal(2, wall.CurrentAnimation.CurrentFrame);
        Assert.Equal(center, wall.Origin);
        Check(32, -32, 0x1C);
        Check(48, -32, 0x1D);
        Check(64, -32, cap);
        for (int i = 0; i < 4; i++) Check(16 * i, -16, middle + i);
        Check(64, -16, seam);
        Check(0, 0, foot);
        Check(16, 0, foot + 1);
        TickSandActor(wall);
        Assert.Equal(center + (31.5, -38.25), player.Origin);
        Assert.Equal(Direction.DOWN, solid.GetPlayerSolidContact(player).BlockingSides);
    }

    [Theory]
    [InlineData(65)]
    [InlineData(71)]
    [InlineData(76)]
    public void X2OstrichRampAlreadyTippedUsesInclusiveIntegerContactAndKeepsFractions(int index)
    {
        var (wall, shot, player) = StartOstrichRamp(index, false);
        var solid = Assert.IsAssignableFrom<IPlayerSolidContactSource>(wall);
        shot.NativeWeaponIndex = 4;
        foreach (var dx in new[] { 0, 1, 2, 55, 56, 57 })
        foreach (var dy in new[] { 0, 1, 64, 65 })
        {
            var target = wall.Origin + (dx + .5, -24 - dx / 2 + .25);
            var before = target + (0, dy);
            player.Origin = before;
            player.Velocity = (2, -3);
            TickSandActor(wall);
            bool supported = dx is > 0 and <= 56 && dy is > 0 and <= 64;
            Assert.Equal(supported ? target : before, player.Origin);
            Assert.Equal(new Vector(2, -3), player.Velocity);
            if (supported) Assert.Equal(target.Y.Floor(), player.LastOrigin.Y.Floor());
            Assert.Equal(supported ? Direction.DOWN : Direction.NONE, solid.GetPlayerSolidContact(player).BlockingSides);
            Assert.Equal(2, wall.CurrentAnimation.CurrentFrame);
            Assert.Equal(0, shot.LastDamage);
        }
    }
}
