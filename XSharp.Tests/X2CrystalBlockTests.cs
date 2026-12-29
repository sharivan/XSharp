using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareCrystalBlock(bool useBanks = false)
    {
        if (!useBanks) PrepareFacingSprite<CrystalBlock>(CrystalBlock.SheetName, "Original", 5);
        foreach (var type in new[] { typeof(CrystalImpact), typeof(X2EnemyDebris) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
    }

    private CrystalBlock EnterCrystalBlock(ushort route, int gate, bool useBanks = false)
    {
        PrepareX2CameraPool(true);
        PrepareCrystalBlock(useBanks);
        var area = route switch
        {
            0 => new Box(1536, 1152, 320, 384),
            1 => new Box(3184, 752, 768, 544),
            2 => new Box(4304, 832, 448, 352),
            _ => new Box(4848, 688, 160, 160)
        };
        var package = X2EncounterTerrain("06", area);
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x51 &&
            e.GetProperty("subtype").GetInt32() == route);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Target().Origin = (gate, anchor.Y + 80);
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x51, engine, route, anchor, out var placed));
        var block = Assert.IsType<CrystalBlock>(placed);
        block.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(block.Spawning);
        engine.CompleteGameplaySpawns();
        return block;
    }

    private void StepCrystalRoom(Entity actor, int visits = 1)
    {
        for (int i = 0; i < visits; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            engine.CompleteGameplaySpawns();
        }
    }

    private void CrystalMap(Vector position, int expected) =>
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", expected),
            engine.World.ForegroundLayout.GetMapFrom(position + Consts.WORLD_OFFSET));

    [Theory]
    [InlineData(0, 1712, 135, 1600.69921875, 1648.5078125)]
    [InlineData(1, 3222, 203, 3872.4140625, 1207.453125)]
    [InlineData(2, 4624, 241, 4352.8828125, 1104.8828125)]
    [InlineData(3, 4880, 50, 4896.08984375, 784.9453125)]
    public void CrystalBlockDetachesOnlyPastTheGateAndFollowsItsWholeRoute(
        ushort route, int gate, int duration, double endX, double endY)
    {
        var block = EnterCrystalBlock(route, gate);
        var start = block.Origin;
        var top = start - (32, 32);
        StepCrystalRoom(block);
        Assert.Equal(CrystalAction.Wait, block.Action);
        Assert.Equal(start, block.Origin);
        Assert.Equal(route == 1 ? Direction.RIGHT : Direction.LEFT, block.Direction);
        CrystalMap(top, route == 1 ? 36 : 20);
        engine.Player.Origin += (1, 0);
        StepCrystalRoom(block);
        Assert.Equal(CrystalAction.Shake, block.Action);
        Assert.Equal(start, block.Origin);
        CrystalMap(top, route == 1 ? 0 : 55);
        CrystalMap(top + (48, 64), route == 1 ? 0 : 66);
        StepCrystalRoom(block);
        Assert.Equal(start + (2, 0), block.Origin);
        StepCrystalRoom(block, 46);
        Assert.Equal(CrystalAction.Shake, block.Action);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        StepCrystalRoom(block);
        Assert.Equal(route == 1 ? CrystalAction.Fall : CrystalAction.Left, block.Action);
        Assert.Equal(start, block.Origin);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(9, pieces.Length);
        Assert.All(pieces, p =>
        {
            Assert.Equal(start + (route == 1 ? 31 : -31, 36), p.Origin);
            Assert.InRange(p.FragmentSubtype, (byte)0x85, (byte)0x88);
            Assert.Equal(p.FragmentSubtype - 0x84, p.CurrentAnimation.CurrentFrame);
        });
        var impact = Assert.Single(engine.Entities.OfType<CrystalImpact>());
        Assert.True(impact.CameraShakeActive);
        Assert.Equal(Vector.NULL_VECTOR, impact.CameraShakeOffset);
        for (int i = 1; i <= duration; i++)
        {
            StepCrystalRoom(block);
            if (route == 2)
            {
                if (i == 49) CrystalMap((4544, 960), 18);
                if (i == 113) CrystalMap((4448, 960), 0);
                if (i == 155) CrystalMap((4384, 1072), 75);
            }
        }
        Assert.Equal(new Vector(endX, endY), block.Origin);
        Assert.Equal(route == 0 ? CrystalAction.Finish : CrystalAction.Install, block.Action);
        StepCrystalRoom(block);
        Assert.Equal(CrystalAction.Retire, block.Action);
        if (route == 0) CrystalMap((1568, 1312), 16);
        else CrystalMap(block.PixelOrigin - (32, 48), route == 1 ? 36 : 20);
        StepCrystalRoom(block);
        Assert.True(block.MarkedToRemove);
        Assert.False(block.KilledOnOffscreen);
        Assert.Equal(32, engine.Player.Health.Floor());
    }

    [Fact]
    public void CrystalBlockCarriesWholePixelMotionAndKeepsTheUnoccupiedSideHarmless()
    {
        var block = EnterCrystalBlock(3, 4881);
        var player = engine.Player;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = block.Origin - (36.75, 9);
        StepCrystalRoom(block);
        Assert.Equal(Direction.RIGHT, block.GetPlayerSolidContact(player).WallJumpSide);
        Assert.Equal(32, player.Health.Floor());
        player.Origin = block.Origin + (0.25, -61.5);
        StepCrystalRoom(block);
        Assert.Equal(Direction.DOWN, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()).BlockingSides);
        Assert.Equal(block.Origin + (0.25, -61.5), player.Origin);
        StepCrystalRoom(block, 76);
        Assert.Equal(block.PixelOrigin + (0.25, -61.5), player.Origin);
        Assert.True(block.Origin.X.Floor() < 4960);
        Assert.True(block.Origin.Y.Floor() > 751);
    }

    [Fact]
    public void CrystalBlockLimitedFragmentsDoNotCancelTheSlideOrItsTerrain()
    {
        var block = EnterCrystalBlock(3, 4881);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 38; i++) Assert.True(pool.TryAllocate(600 + i, out _));
        StepCrystalRoom(block, 49);
        Assert.Equal(2, engine.Entities.OfType<X2EnemyDebris>().Count());
        Assert.False(pool.HasFree);
        StepCrystalRoom(block, 51);
        Assert.Equal(CrystalAction.Retire, block.Action);
        CrystalMap(block.PixelOrigin - (32, 48), 20);
    }

    [Fact]
    public void CrystalBlockUntriggeredExitPreservesTheSourceAndRearmsTheEvent()
    {
        var block = EnterCrystalBlock(0, 1712);
        engine.Camera.SetOrigin((1008, 1263), false);
        StepCrystalRoom(block);
        Assert.True(block.MarkedToRemove);
        Assert.True(block.KilledOnOffscreen);
        CrystalMap((1760, 1231), 20);
    }
}
