using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Box GatorBarrierApproach = new(256, 1536, 768, 416);

    private WheelGatorBarrier EnterGatorBarrier(bool packaged = false)
    {
        PrepareReinforcedBlocks(0x42, packaged);
        var package = X2EncounterTerrain("08", new Box(400, 1584, 224, 192));
        var record = package.Entries["events/native.json"][9];
        Assert.Equal(0x42, record.GetProperty("id").GetInt32());
        Vector point = (record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(512, 1696), point);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = GatorBarrierApproach;
        engine.StageSize = (256, 224);
        engine.Camera.SetOrigin(point, false);
        Target().Origin = (448, 1696);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x42, engine, 0, point, out var placed));
        var body = Assert.IsType<WheelGatorBarrier>(placed);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        engine.CompleteGameplaySpawns();
        StepCrystalRoom(body);
        Assert.True(body.Visible);
        Assert.Equal(32, body.Health.Floor());
        return body;
    }

    private sealed class BarrierSheet : SpriteSheet
    {
        internal int[] Pixels { get; private set; } = [];

        public override Frame AddFrame(Box box, Box hitbox)
        {
            // Reproduce the indexed crop, including the source pitch and
            // the renderer's transparent index when a color has no match.
            var source = Assert.IsType<LevelReaderTests.MemoryTexture>(CurrentTexture);
            var colors = new HashSet<int>();
            for (int i = 1; i < CurrentPalette.Count; i++)
                colors.Add(CurrentPalette.GetColor(i).ToBgra());
            Pixels = new int[(int)box.Width * (int)box.Height];
            int cursor = 0;
            for (int y = (int)box.Top; y < box.Bottom; y++)
            for (int x = (int)box.Left; x < box.Right; x++)
            {
                int color = BitConverter.ToInt32(source.Bytes, y * source.Pitch + x * 4);
                Pixels[cursor++] = colors.Contains(color) ? color : 0;
            }
            var texture = Mock.Of<ITexture>(t => t.Width == (int)box.Width && t.Height == (int)box.Height);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WheelGatorBarrierDrawsTheIntactOpeningUntilTheBreakingAttack(bool withAssets)
    {
        using var graphics = new StageGraphics(engine);
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new BarrierSheet());
        mock.Setup(e => e.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>())).CallBase();
        Get<HashSet<Type>>("preparedEntityAssets").Add(typeof(X2ActorDispatcher));
        if (withAssets) engine.RegisterAssetAssembly(GetType().Assembly);
        var barrier = EnterGatorBarrier(true);
        engine.Camera.LeftTop = (496, 1568);
        StepCrystalRoom(barrier);
        var sheet = Assert.IsType<BarrierSheet>(engine.GetSpriteSheetByName(WheelGatorBarrier.SheetName));
        using var reader = new BinaryReader(GetType().Assembly.GetManifestResourceStream("Objects/X2/WheelGatorBarrier.bin")!);
        var colors = NativeObjectArt.ReadColors(reader);
        var group = NativeObjectArt.ReadGroup(reader, "Original", 1, reader.ReadBytes(24 * 32), colors, 64);
        Assert.Equal(Assert.Single(group.Frames).Pixels, sheet.Pixels);
        Assert.Contains(barrier, engine.GetSprites(barrier.Layer));
        Assert.Equal("actors", engine.Stage.EntityLayer(barrier));
        var draw = typeof(BaseEngine).GetMethod("DrawWorldActors", BindingFlags.Instance | BindingFlags.NonPublic)!;
        mock.Invocations.Clear();
        draw.Invoke(engine, [barrier.Layer]);
        var call = Assert.Single(mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)));
        var palette = engine.GetPaletteByName(WheelGatorBarrier.SheetName);
        Assert.NotNull(palette);
        Assert.Same(palette, call.Arguments[1]);
        Assert.Equal(new Box(480, 1664, 64, 64), Assert.IsType<Box>(call.Arguments[3]));
        TestReinforcedAttack(0x25).Hit(barrier);
        StepCrystalRoom(barrier);
        Assert.Equal(BarrierPhase.Columns, barrier.Phase);
        Assert.False(barrier.Visible);
        mock.Invocations.Clear();
        // The demolition pass now contains separate explosion actors.
        barrier.Render(engine);
        Assert.DoesNotContain(mock.Invocations, i => i.Method.Name == nameof(BaseEngine.RenderSprite));
    }

    [Fact]
    public void WheelGatorBarrierIsSolidUntilItBreaksAndNeverDealsContactDamage()
    {
        var barrier = EnterGatorBarrier();
        var player = engine.Player;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (512, 1652.25);
        StepCrystalRoom(barrier);
        Assert.Equal(Direction.DOWN, barrier.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(512, 1651.25), player.Origin);
        player.Origin = (476.5, 1696);
        StepCrystalRoom(barrier);
        Assert.Equal(new Vector(473.5, 1696), player.Origin);
        Assert.Equal(Direction.RIGHT, barrier.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(32, player.Health.Floor());
        TestReinforcedAttack(0x25).Hit(barrier);
        Assert.Equal(Direction.NONE, barrier.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(BarrierPhase.Columns, barrier.Phase);
    }

    [Fact]
    public void WheelGatorBarrierRestoresOnlyTheOverlappingVehiclesIntegerX()
    {
        var barrier = EnterGatorBarrier();
        var armor = ReinforcedArmor(new Vector(468.75, 1688.25));
        armor.Origin = (463.25, 1680);
        armor.Origin = (486.75, 1688.25);
        StepCrystalRoom(barrier);
        Assert.Equal(new Vector(463.75, 1688.25), armor.Origin);
        Assert.Equal(32, armor.Health.Floor());
        Assert.Equal(32, barrier.Health.Floor());
        armor.Origin = (463, 1696);
        armor.Origin = (440.75, 1696.5);
        StepCrystalRoom(barrier);
        Assert.Equal(new Vector(440.75, 1696.5), armor.Origin);
    }

    [Fact]
    public void WheelGatorBarrierUsesTheRabbitsPromotedFistAndIgnoresItsGenericDamage()
    {
        var barrier = EnterGatorBarrier();
        var armor = ReinforcedArmor(new Vector(448, 1696));
        var control = armor.Control;
        void Advance(Keys held = Keys.NONE, Keys pressed = Keys.NONE) =>
            control.Step(held, pressed, true, false, false);
        Advance();
        Advance();
        Assert.True(control.Mount());
        for (int i = 0; i < 31; i++) Advance();
        for (int t = 0; t <= 73; t++)
        {
            Advance((t < 68 ? Keys.SHOT : Keys.NONE) | (t >= 64 ? Keys.DASH : Keys.NONE),
                t == 0 ? Keys.SHOT : t == 64 ? Keys.DASH : Keys.NONE);
            if (t != 61 && t != 73) continue;
            Assert.True(control.PunchActive);
            Assert.Equal(t == 61 ? 0x19 : 0x1A, armor.NativeWeaponIndex);
            StepCrystalRoom(barrier);
            armor.Hurt(barrier, control.PunchDamage);
            Assert.Equal(t == 61 ? 31 : 29, barrier.Health.Floor());
        }
        for (int i = 0; i < 15; i++)
        {
            StepCrystalRoom(barrier);
            armor.Hurt(barrier, control.PunchDamage);
        }
        Assert.Equal(BarrierPhase.Columns, barrier.Phase);
        Assert.Equal(0, barrier.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WheelGatorBarrierDemolishesFourColumnsAndUpdatesBoundsOnTheLastOne(bool full)
    {
        var barrier = EnterGatorBarrier();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(i + 700, out _));
        PrepareFacingSprite<X2ShoryukenWeapon>(BaseEngine.ShoryukenFlameSheet, "Original", 8);
        var flame = engine.Entities.Create<X2ShoryukenWeapon>().Target;
        flame.Alive = true;
        flame.Damage = 127;
        flame.Hit(barrier);
        Assert.Equal(16, barrier.Health.Floor());
        Assert.Equal(BarrierPhase.Intact, barrier.Phase);
        CrystalMap((552, 1736), 10);
        StepCrystalRoom(barrier);
        flame.Hit(barrier);
        Assert.Equal(0, barrier.Health.Floor());
        Assert.Equal(BarrierPhase.Columns, barrier.Phase);
        CrystalMap((552, 1736), 16);
        CrystalMap((536, 1736), 8);
        for (int visit = 1; visit <= 13; visit++)
        {
            StepCrystalRoom(barrier);
            int count = (visit - 1) / 4 + 1;
            Assert.False(barrier.Visible);
            var effects = engine.Entities.OfType<X2EnemyExplosion>().ToArray();
            Assert.Equal(full ? 0 : count * 4, effects.Length);
            if (visit < 13) Assert.Equal(GatorBarrierApproach, engine.CameraConstraintsBox);
            for (int i = 0; i < 4; i++)
            {
                int x = 536 - 16 * i;
                CrystalMap((x, 1736), i < count ? i is 0 or 3 ? 14 : 15 : i is 0 or 3 ? 8 : 9);
                CrystalMap((x, 1656), i < count ? i switch { 0 => 19, 3 => 18, _ => 17 } :
                    i switch { 0 => 13, 3 => 11, _ => 12 });
                if (full || i >= count) continue;
                for (int row = 0; row < 4; row++)
                    Assert.Equal(new Vector(x, 1728 - row * 16), effects[4 * i + row].Origin);
            }
        }
        Assert.Equal(BarrierPhase.Explosions, barrier.Phase);
        Assert.Equal(new Vector(288, 1568), barrier.PixelOrigin);
        Assert.Equal(240, barrier.Remaining);
        Assert.Equal(new Box(256, 1536, 512, 480), engine.CameraConstraintsBox);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        dispatcher.AlignLogicClock(15);
        engine.RNG.UpdateSeed(1);
        StepCrystalRoom(barrier, 239);
        Assert.False(barrier.MarkedToRemove);
        Assert.Equal(1, barrier.Remaining);
        StepCrystalRoom(barrier);
        Assert.True(barrier.MarkedToRemove);
        Assert.False(barrier.KilledOnOffscreen);
        // 120 + 60 coordinate pairs. Each band also requests one command
        // on 15 visits, even after the shared effect pool has filled.
        var expected = new RNG(1);
        for (int draw = 0; draw < 390; draw++) expected.NextValue();
        Assert.Equal(expected.Value, engine.RNG.Value);
    }

    [Fact]
    public void WheelGatorBarrierRearmsWithoutEditingTheStageOnUnbrokenExit()
    {
        var barrier = EnterGatorBarrier();
        engine.Camera.SetOrigin(128, 1696, false);
        StepCrystalRoom(barrier);
        Assert.True(barrier.MarkedToRemove);
        Assert.True(barrier.KilledOnOffscreen);
        Assert.Equal(GatorBarrierApproach, engine.CameraConstraintsBox);
        CrystalMap((552, 1736), 10);
    }
}
