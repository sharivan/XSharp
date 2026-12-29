using System.Buffers.Binary;
using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Beetron Body, X2ActorDispatcher Dispatcher, byte[] Ram) PrepareWaitingBeetron()
    {
        PrepareX2CameraPool(true);
        PrepareBeetronEffects();
        Prepare(typeof(Beetron));
        Floor();
        Target();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        var type = typeof(X2BeetronCompanion);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x22, engine, 0, (168, 128), out var sprite));
        var body = Assert.IsType<Beetron>(sprite);
        body.CreateResources();
        engine.CompleteGameplaySpawns();

        // Translate all three placements together. Retain distinct small-slot clocks.
        var ram = new byte[8192];
        ram[0x1FAD] = 4;
        ram[0x9D9] = 2;
        foreach (int address in new[] { 0x0D58, 0x1A18, 0x1A38 })
        {
            ram[address] = 1;
            ram[address + 5] = 168;
            ram[address + 8] = 128;
            ram[address + 22] = 0x32;
        }
        var row = ram.AsSpan(0x0D58, 64);
        row[2] = 4;
        row[10] = 0x22;
        row[39] = 0x30;
        row[0x34] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x20..], 0xC928);
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x36..], 0x1A18);
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x38..], 0x1A38);
        foreach (int address in new[] { 0x1A18, 0x1A38 })
        {
            var link = ram.AsSpan(address, 32);
            link[1] = 1;
            link[2] = 12;
            link[10] = 0x10;
            bool second = address == 0x1A38;
            link[15] = second ? (byte)0 : (byte)128;
            link[19] = second ? (byte)2 : (byte)7;
            BinaryPrimitives.WriteUInt16LittleEndian(link[20..], second ? (ushort)0xE84D : (ushort)0xE7F7);
            link[23] = second ? (byte)0x94 : (byte)0x8C;
        }
        return (body, Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()), ram);
    }

    [Fact]
    public void X2BeetronWaitRestoresTheExistingBodyAndBothIndependentClocks()
    {
        var (body, dispatcher, ram) = PrepareWaitingBeetron();
        engine.Camera.SetOrigin(640, 480, false);
        engine.RestoreX2EnemySlots(ram);
        Assert.Same(body, Assert.Single(engine.Entities.OfType<Beetron>()));
        Assert.True(body.Alive && body.WaitingForContact);
        Assert.False(body.Visible || body.CheckTouchingEntities || body.KillOnOffscreen);
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.Equal(48, body.Health.Floor());
        var links = engine.Entities.OfType<X2BeetronCompanion>().OrderBy(actor => actor.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, links.Length);
        var state = X2MovieActor(body, dispatcher);
        Assert.Equal(0x0D58, state.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0x1A18, state.GetProperty("controller").GetProperty("firstLink").GetInt32());
        Assert.Equal(0x1A38, state.GetProperty("controller").GetProperty("secondLink").GetInt32());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out var first));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 71 }, out var next));
        Assert.Equal(0x0D18, first.Address);
        Assert.Equal(0x0D98, next.Address);
        for (int i = 1; i <= 67; i++)
        {
            AdvanceBeetron(body);
            foreach (var link in links)
            {
                link.PreThink();
                link.DoFrame();
            }
            Assert.True(body.WaitingForContact && !body.MarkedToRemove);
            Assert.Equal(new Vector(168, 128), body.Origin);
            Assert.Equal(16 - (9 + i) % 16, links[0].Remaining);
            Assert.Equal(12, links[0].IdleCell);
            Assert.Equal(2 - i % 2, links[1].Remaining);
            Assert.Equal(20 + i / 2 % 2, links[1].IdleCell);
        }
        body.Kill();
        Assert.All(links, link => Assert.True(link.MarkedToRemove));
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(small.IsVacant(16) && small.IsVacant(17));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 72 }, out var reused));
        Assert.Equal(0x0D58, reused.Address);
    }

    [Theory]
    [InlineData(Direction.NONE, CollisionData.LAVA, false)]
    [InlineData(Direction.LEFT, CollisionData.LAVA, false)]
    [InlineData(Direction.RIGHT, CollisionData.SOLID, false)]
    [InlineData(Direction.RIGHT, CollisionData.NON_LETHAL_SPIKE, false)]
    [InlineData(Direction.RIGHT, CollisionData.LAVA, true)]
    public void X2BeetronWaitRequiresResolvedHorizontalContactWithTheSpecificMaterial(
        Direction side, CollisionData material, bool wakes)
    {
        var (body, _, ram) = PrepareWaitingBeetron();
        var player = engine.Player;
        engine.World.ForegroundLayout.AddMap((128, 96), material);
        var collider = new SpriteCollider(player, new Box(112, 96, 16, 16), true);
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(Sprite).GetField("worldCollider", fields)!.SetValue(player, collider);
        typeof(Player).GetField("originalWallContact", fields)!.SetValue(player, side);
        engine.Camera.SetOrigin(128, 320, false);
        engine.RestoreX2EnemySlots(ram);
        body.PreThink();
        body.DoFrame();
        Assert.Equal(!wakes, body.WaitingForContact);
        Assert.Equal(wakes, body.Visible);
        Assert.Equal(wakes, body.CheckTouchingEntities);
        Assert.Equal(new Vector(168, wakes ? 160 : 128), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        foreach (var link in engine.Entities.OfType<X2BeetronCompanion>())
        {
            link.PreThink();
            link.DoFrame();
            Assert.Equal(body.Origin, link.Origin);
            Assert.Equal(wakes, link.Tracking);
        }
    }

    [Theory]
    [InlineData(0x0D59, 2)]
    [InlineData(0x0D5A, 2)]
    [InlineData(0x0D5D, 169)]
    [InlineData(0x0D78, 0)]
    [InlineData(0x0D90, 0x18)]
    [InlineData(0x1A1A, 0)]
    [InlineData(0x1A38, 0)]
    [InlineData(0x1A4B, 3)]
    [InlineData(0x1A4F, 0x96)]
    public void X2BeetronWaitRejectsUnknownOrInconsistentTriples(int address, byte value)
    {
        var (body, dispatcher, ram) = PrepareWaitingBeetron();
        ram[address] = value;
        engine.RestoreX2EnemySlots(ram);
        Assert.False(body.Alive || body.Spawning);
        Assert.Empty(engine.Entities.OfType<X2BeetronCompanion>());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out _));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 71 }, out var next));
        Assert.Equal(0x0D58, next.Address);
    }
}
