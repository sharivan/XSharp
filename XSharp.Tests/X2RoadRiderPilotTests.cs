using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using RiderEnemy = XSharp.Enemies.X2.RoadRider;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (RiderEnemy, Player) StartRoadRider(bool full = false, bool useBanks = false)
    {
        Prepare(typeof(RiderEnemy));
        PrepareEventSpawning();
        if (useBanks)
        {
            engine.Content.RegisterModule(new X2EnemiesModule());
            RoadRiderPilot.Precache();
        }
        else PrepareFacingSprite<RiderEnemy>(RoadRiderPilot.Sheet, "Original", 15);
        Floor();
        var player = Target();
        player.Origin = (84, 100);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < (full ? 40 : 2); i++)
            Assert.True(pool.TryAllocate(2000 + i, out _));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 63L);
        return ((RiderEnemy)Spawn(typeof(RiderEnemy)), player);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RoadRiderDrawsThePilotAboveBothSlopePoses(bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        var (machine, _) = StartRoadRider(useBanks: true);
        engine.spawnedEntities.Remove(machine); // StartRoadRider already ran the machine's spawn hooks.
        engine.CompleteGameplaySpawns();
        var pilot = Assert.Single(engine.Entities.OfType<RoadRiderPilot>());
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        foreach (int frame in new[] { 1, 2 })
        {
            machine.Direction = direction;
            machine.SetCurrentAnimationByName("Original", frame);
            AdvanceRider(pilot);
            Assert.Equal(direction, pilot.Direction);
            Assert.Equal(machine.Origin + (0, -12), pilot.Origin);
            AssertRoomDraw(pilot, RoadRiderPilot.Sheet, indexed: false);
        }
    }

    private static void AdvanceRider(Entity actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(0, 15, 27, 29, 45, "735F204A55CC2951CC1BEA93F0A74A19CABC4E8E16E176C48B707781319DE45A")]
    [InlineData(1, 10, 30, 26, 48, "533B2D7FB9DD8DDEDA30B82D75F16F8F8CE8650662197E4E932C297297D02132")]
    [InlineData(7, 15, 27, 29, 45, "5DC3DAACF9D82A1356E353A0B2833F993293BC8984002ED7F2F30F36E80F61EF")]
    [InlineData(13, 4, 4, 8, 8, "C0300328B9E86FFDA84491DD53CE1C756B3BB5750631A89FE026F030C10AF0F1")]
    public void X2RoadRiderPilotLoadsTheStageSevenCompanionBank(int image, int x, int y, int width, int height, string digest)
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X2/OstrichPilot.bin");
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 15, reader.ReadBytes(30 * 32), colors);
        Assert.Equal(stream.Length, stream.Position);
        var frame = group.Frames[image];
        Assert.Equal((x, y, width, height), (frame.X, frame.Y, frame.Width, frame.Height));
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(frame.Pixels.AsSpan()))));
    }

    [Fact]
    public void X2RoadRiderPilotIsMandatoryInTheSmallPoolAndOutlivesNeitherMachineNorSlot()
    {
        var (machine, player) = StartRoadRider();
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e != player && e != machine));
        Assert.True(pilot.UpdateAfterCamera);
        Assert.Equal(202, pilot.ControllerPriority);
        pilot.NotifySpawn();
        pilot.PostSpawn();
        AdvanceRider(pilot);
        Assert.Equal(new Vector(100, 88), pilot.Origin);
        Assert.Equal(Direction.LEFT, pilot.Direction);
        Assert.True(pilot.Visible);
        Assert.Equal(0, pilot.CurrentAnimation.CurrentFrame);
        Assert.Equal((byte?)6, pilot.OriginalObjectPalette);
        Assert.Equal((byte?)7, machine.OriginalObjectPalette);
        Assert.Empty(engine.Entities.OfType<INativeProjectileContact>());
        machine.Direction = Direction.RIGHT;
        machine.Origin = (114.5, 103.75);
        machine.SetCurrentAnimationByName("Original", 2);
        AdvanceRider(pilot);
        Assert.Equal(new Vector(114, 91), pilot.Origin);
        Assert.Equal(Direction.RIGHT, pilot.Direction);
        Assert.Equal(1, pilot.CurrentAnimation.CurrentFrame);
        machine.Kill();
        AdvanceRider(pilot);
        Assert.True(pilot.MarkedToRemove);
    }

    [Fact]
    public void X2RoadRiderPilotSlotFailureReleasesTheUnoccupiedBody()
    {
        var (machine, _) = StartRoadRider(full: true);
        Assert.True(machine.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<INativeProjectileContact>());
    }

    [Theory]
    [InlineData(99, 5, -6)]
    [InlineData(100, 7, 1)]
    [InlineData(150, 7, 1)]
    public void X2RoadRiderPilotUsesRelativeFacingAndTheSixtyFourTickClock(int x, int frame, int vx)
    {
        var (machine, player) = StartRoadRider();
        var pilot = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e != player && e != machine));
        pilot.NotifySpawn();
        pilot.PostSpawn();
        AdvanceRider(pilot);
        player.Origin = (x, 100);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 64L);
        AdvanceRider(pilot);
        Assert.Equal(frame, pilot.CurrentAnimation.CurrentFrame);
        var projectile = Assert.Single(engine.Entities.OfType<INativeProjectileContact>());
        Assert.Equal(0x1E, projectile.NativeProjectileId);
        var ball = Assert.IsAssignableFrom<Sprite>(projectile);
        ball.NotifySpawn();
        ball.PostSpawn();
        AdvanceRider(ball);
        Assert.Equal(new Vector(100 + vx, 88 - FixedSingle.FromSubpixels(1472)), ball.Origin);
        Assert.Equal(4, ball.Health.Floor());
        Assert.Equal(13, ball.CurrentAnimation.CurrentFrame);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 65L);
        AdvanceRider(pilot);
        Assert.Single(engine.Entities.OfType<INativeProjectileContact>());
    }
}
