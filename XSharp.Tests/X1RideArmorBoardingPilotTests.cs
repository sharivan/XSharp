using System.Buffers.Binary;
using System.IO.Compression;
using System.Text.Json;
using Moq;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1PilotDrawsOnlyEquippedUpperBodyLayersWithoutChangingTheRiderClock()
    {
        using var trace = OpenRideTrace();
        var ram = new byte[8192];
        trace.ReadExactly(ram);
        PrepareX2Boots("x1");
        var (player, body) = ImportOccupiedRide(ram);
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "RideArmorRider"));
        var textures = new List<LevelReaderTests.MemoryTexture>();
        var mock = Mock.Get(engine);
        LevelReaderTests.PrepareMemoryGraphics(mock, textures);
        try
        {
            var normal = engine.PrecachePalette("x1NormalPalette", Player.PALETTE);
            player.PaletteName = normal.Name;
            using var cockpit = new PlayerColorSheet { CurrentPalette = normal };
            engine.BuildNativePlayerArmorGraphics(cockpit);
            var image = pilot.CurrentAnimation.CurrentFrame;
            foreach (var direction in new[] { Direction.RIGHT, Direction.LEFT })
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            foreach (var parts in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms,
                ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Body | ArmorParts.Legs })
            {
                var gear = ArmorLoadout.FromParts(parts, game);
                engine.EquipArmor(gear);
                pilot.Direction = direction;
                mock.Invocations.Clear();
                pilot.Render(null!);
                int draws = mock.Invocations.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
                Assert.Equal(1 + (gear.Arms != null ? 1 : 0) + (gear.Body != null ? 1 : 0), draws);
                Assert.Equal(image, pilot.CurrentAnimation.CurrentFrame);
                Assert.Same(body, player.MountedVehicle);
                Assert.Equal(gear, engine.PlayerArmorEquipment);
            }
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1BoardingActivatesThePilotOnContactAndReissuesItsFirstCellOnMountEntry(bool activateBeforeVisit)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-post-capsule", "native", "scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int frame = 0; frame <= 662; frame++)
            trace.ReadExactly(ram);

        // Reuse the translated floor and device-free sheets. Start with an
        // empty vehicle, before either the pilot or its clock exists.
        var (player, body) = PrepareRideImport(ram);
        var active = new EntitySet<Entity> { player };
        Set("aliveEntities", active);
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        body.Spawn();
        engine.CompleteGameplaySpawns();
        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
        player.Origin = new Vector(Word(0xBAD), Word(0xBB0));
        body.Origin = new Vector(Word(0xE1D), Word(0xE20));
        Assert.True(body.TryMount(player));
        Assert.Equal(PlayerState.RIDE_ARMOR, player.State);
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "RideArmorRider"));
        Assert.True(pilot.Spawning);
        if (activateBeforeVisit)
            engine.CompleteGameplaySpawns();

        // The contact and mount visits both select 09. The first transition
        // occurs only after the last tick of image 16. Continue through the
        // repeated image 10, the idle request, and the following idle loop.
        for (int frame = 663; frame <= 732; frame++)
        {
            trace.ReadExactly(ram);
            Assert.Equal(0, Word(0xBDE) & ~0x100);
            player.PushKeys(Word(0xBDE) == 0 ? Keys.NONE : Keys.RIGHT);
            foreach (var actor in active)
                actor.PreThink();
            engine.AdvanceEntityControllers(spritesFrozen: false);
            body.PostThink();

            Assert.True(pilot.Alive && !pilot.Spawning, $"Pilot inactive at sample {frame}");
            Assert.Same(body, player.MountedVehicle);
            Assert.Equal(0x2C, ram[0xBAA]);
            Assert.Equal(PlayerState.RIDE_ARMOR, player.State);
            Assert.Equal(ram[0xE1A], (byte)body.Control.State);
            Assert.Equal(ram[0xE2B], body.Control.Animation.Remaining);
            Assert.Equal(Word(0xE2C), body.Control.Animation.Pointer);
            AssertX1PilotPose(ram, body, pilot);
        }
    }

    [Fact]
    public void X1RideArmorFallReissuesTheJumpSelectorEvenWhenTheImageIsUnchanged()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, body) = ImportOccupiedRide(ram);
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "RideArmorRider"));
        for (int frame = 1; frame <= 57; frame++)
            trace.ReadExactly(ram);

        // Isolate the vertical jump and its pilot clock on the flat test floor.
        // The approach, dash speed and high ledge are outside this check.
        void Visit(Keys edge)
        {
            body.ReadRiderInput(player, Keys.JUMP, edge);
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }

        Visit(Keys.JUMP);
        Assert.Equal(RideArmorState.Jump, body.Control.State);
        for (int frame = 58; frame <= 82; frame++)
        {
            trace.ReadExactly(ram);
            Assert.NotEqual(0, ram[0xBDF] & 0x80);
            Visit(Keys.NONE);
            // Both runs enter Fall. Only the recorded body reaches the ledge
            // on the following visit, before the Land pose has been requested.
            if (frame < 82)
                Assert.Equal(ram[0xE1A], (byte)body.Control.State);
            AssertX1PilotPose(ram, body, pilot);
        }
    }

    private static void AssertX1PilotPose(byte[] ram, RideArmor body, Sprite pilot)
    {
        Assert.Equal(ram[0xC23], body.Control.RiderSelector);
        Assert.Equal(ram[0xBBF] & 127, pilot.CurrentAnimation.CurrentFrame);
        var owner = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, body));
        var script = owner.GetProperty("pilotScript");
        Assert.Equal(pilot.Index, owner.GetProperty("pilot").GetInt32());
        Assert.Equal(ram[0xBBF] & 127, script.GetProperty("image").GetInt32());
        Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC)), script.GetProperty("cursor").GetUInt16());
        Assert.Equal(ram[0xBBB], script.GetProperty("remaining").GetByte());
    }
}
