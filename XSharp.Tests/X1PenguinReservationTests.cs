using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void PenguinBreathReservesThePuffBeforeEitherSculpture(int free)
    {
        var boss = PreparePenguinEntry();
        engine.UseOriginalObjectSlots = true;
        boss.CameraEventSlotAddress = 0x0E68;
        boss.Origin = (184, 64);
        boss.Direction = Direction.LEFT;
        const BindingFlags lookup = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, lookup)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(PenguinSnow), typeof(PenguinSculpture) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")["ChillPenguin"] = sheets.Count;
        var sheet = new Sheet();
        sheet.AddFrameSquence("Snow").AddFrame(new Box(0, 0, 8, 8), ChillPenguin.PENGUIN_SNOW_HITBOX, 1, true);
        sheet.AddFrameSquence("Sculpture").AddFrame(new Box(0, 0, 8, 8),
            ChillPenguin.PENGUIN_SCULPTURE_HITBOX, 1, true);
        sheets.Add(sheet);

        var first = engine.Entities.Create<PenguinSculpture>(new { Shooter = boss });
        var second = engine.Entities.Create<PenguinSculpture>(new { Shooter = boss });
        typeof(ChillPenguin).GetField("sculpture1", lookup)!.SetValue(boss, first);
        typeof(ChillPenguin).GetField("sculpture2", lookup)!.SetValue(boss, second);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 8 - free; i++)
            Assert.True(pool.TryAllocate(7000 + i, out _));

        typeof(ChillPenguin).GetMethod("OnBlowing", lookup)!.Invoke(boss,
            [null, (long)ChillPenguin.PENGUIN_BLOW_FRAMES_TO_SPAWN_SCULPTURES]);
        Assert.Equal(0, pool.FreeCount);
        var puffs = engine.Entities.OfType<PenguinSnow>().ToArray();
        Assert.Equal(free > 0 ? 1 : 0, puffs.Length);
        Assert.Equal(free > 1, first.Target.Spawning);
        Assert.Equal(free > 2, second.Target.Spawning);
        if (free == 0) return;
        var slots = new Sprite[] { puffs[0], first.Target, second.Target };
        int[] expectedX = [158, 136, 104];
        for (int i = 0; i < free; i++)
        {
            var actor = slots[i];
            Assert.True(actor.Spawning);
            Assert.True(pool.TryGetOwnedSlot(actor.Index, out var slot));
            Assert.Equal(0x1428 + (8 - free + i) * 64, slot.Address);
            Assert.Equal(slot.Address, actor.CameraEventSlotAddress);
            Assert.Equal(expectedX[i], actor.Origin.X.Floor());
        }
    }

    [Theory]
    [InlineData(31, 0)]
    [InlineData(29, 2)]
    [InlineData(26, 4)]
    public void PenguinIceBurstConsumesRandomStepsOnlyForReservedShards(int occupied, int count)
    {
        var boss = PreparePenguinEntry();
        boss.CameraEventSlotAddress = 0x0EA8;
        engine.UseOriginalObjectSlots = true;
        var type = typeof(PenguinIceExplosionEffect);
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")["ChillPenguin"] = sheets.Count;
        var sheet = new Sheet();
        sheet.AddFrameSquence("IceFragment").AddFrame(new Box(0, 0, 8, 8),
            ChillPenguin.PENGUIN_ICE_FRAGMENT_HITBOX, 1, true);
        sheets.Add(sheet);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(7000 + i, out _));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x84C9));
        PenguinIce.SpawnFragments((120, 64), boss, 27);

        var expected = new RNG(0x84C9);
        var shards = engine.Entities.OfType<PenguinIceExplosionEffect>().OrderBy(s => s.NativeSlot).ToArray();
        Assert.Equal(count, shards.Length);
        Assert.Equal(31 - occupied - count, pool.FreeCount);
        for (int i = 0; i < count; i++)
        {
            var shard = shards[i];
            Assert.Equal(occupied + i, shard.NativeSlot);
            Assert.Equal(shard.NativeSlot > 27, shard.InitializeInCurrentUpdate);
            Assert.True(shard.Spawning);
            Assert.Same(boss, shard.Owner);
            Assert.Equal(4 - i, shard.Subtype);
            Assert.Equal(0x0EA8, pool.ReadRetainedWord(shard.Index, 12));
            Assert.Equal(8 | (4 - i) << 8, pool.ReadRetainedWord(shard.Index, 10));
            Assert.Equal(PenguinIce.FragmentVelocity(expected, i), shard.Velocity);
        }
        Assert.Equal(expected.Value, engine.RNG.Value);
    }

    // Isolate camera admission, pending ownership and the first available
    // physics visit. The room HUD, mist and animation assets are unnecessary.
    private sealed class PenguinReservationProbe : ChillPenguin
    {
        public int PhysicsVisits { get; private set; }
        public int PoseVisits { get; private set; }

        protected override void OnCreate()
        {
            typeof(Sprite).GetProperty(nameof(Animations))!.SetValue(this, new AnimationFactory(this));
            SetupStateArray<ChillPenguinState>();
            RegisterState(ChillPenguinState.INTRODUCING, -1);
        }

        protected override void OnSpawn()
        {
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            CheckTouchingEntities = false;
            State = ChillPenguinState.INTRODUCING;
            Visible = true;
        }

        protected override void OnThink() { }
        protected override void DoPhysics() => PhysicsVisits++;
        protected override void OnPostRender() => PoseVisits++;
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void PenguinReservationHoldsTheCameraSlotUntilTheDoorAndEntryTimerFinish(bool timed, bool slots)
    {
        PreparePenguinEntry(timed);
        engine.UseOriginalObjectSlots = slots;
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(PenguinReservationProbe), typeof(CameraEventSpawner), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };

        const int sceneX = 7424;
        var boss = engine.Entities.Create<PenguinReservationProbe>(new { Origin = new Vector(7888 - sceneX, 264) }).Target;
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
        var scanner = engine.Entities.Create<CameraEventSpawner>().Target;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        engine.CompleteGameplaySpawns();
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.FreezeSprites(engine.Player);
        engine.Player.StartBossDoorCrossing();
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= 220; i++)
            source.ReadExactly(ram);
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
        if (slots)
            pool.RestoreVacantRecords(ram);
        void Scroll()
        {
            engine.Camera.SetOrigin(Word(0x1E4D) - sceneX + 256, Word(0x1E50) + 256, false);
            scanner.OnCameraUpdated();
        }
        Scroll();
        Assert.False(boss.Spawning);
        source.ReadExactly(ram);
        Scroll();
        if (!timed || !slots)
        {
            Assert.False(boss.Spawning);
            Assert.Equal(0, boss.CameraEventSlotAddress);
            return;
        }

        void CheckPending()
        {
            Assert.Equal(1, ram[0x0E68]);
            Assert.Equal(0, ram[0x0E68 + 1]);
            Assert.Equal(2, ram[0x0E68 + 10]);
            Assert.Equal(0xFBC9, Word(0x0E68 + 12));
            Assert.True(boss.Spawning);
            Assert.False(boss.Alive || boss.Visible);
            Assert.True(engine.spawnedEntities.Contains(boss));
            Assert.True(pool.TryGetOwnedSlot(boss.Index, out var slot));
            Assert.Equal(0x0E68, slot.Address);
            Assert.Equal(slot.Address, boss.CameraEventSlotAddress);
            Assert.Equal(14, pool.FreeCount);
            Assert.Equal(Word(0x0E68 + 5) - sceneX, boss.Origin.X.Floor());
            Assert.Equal(Word(0x0E68 + 8), boss.Origin.Y.Floor());
            Assert.Equal(FixedSingle.FromPixelsAndSubPixels(7888 - sceneX, ram[0x0E68 + 4]), boss.Origin.X);
            Assert.Equal(FixedSingle.FromPixelsAndSubPixels(264, ram[0x0E68 + 7]), boss.Origin.Y);
            Assert.Equal(ram[0x0E68 + 0x27] & 127, (int)boss.Health);
        }
        CheckPending();
        for (int i = 222; i <= 337; i++)
        {
            source.ReadExactly(ram);
            Scroll();
            engine.CompleteGameplaySpawns();
            CheckPending();
        }
        engine.Player.StopBossDoorCrossing();
        engine.UnfreezeSprites();
        engine.StartBossBattle();
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);
        var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        source.ReadExactly(ram);
        Assert.Equal(60, ram[0x0E68 + 0x34]);
        CheckPending();
        Assert.Equal((byte?)0x2E, engine.PendingX1MusicCommand);
        for (int visit = 0; visit < 4; visit++)
        {
            source.ReadExactly(ram);
            Assert.False(advance());
            CheckPending();
        }

        Assert.Equal(59, ram[0x0E68 + 0x34]);
        // The music return has already consumed the first decrement.
        // The graphics queue and its separate repeat have their own test.
        for (int remaining = 58; remaining >= 1; remaining--)
        {
            effects();
            engine.CompleteGameplaySpawns();
            CheckPending();
        }
        // Independently check the pending interval, including the repeat.
        // No reference row above controls the managed dispatch count.
        for (int i = 343; i <= 401; i++)
        {
            source.ReadExactly(ram);
            CheckPending();
        }
        Assert.Equal(1, ram[0x0E68 + 0x34]);
        effects();
        Assert.Null(engine.DelayedAction);
        Assert.True(engine.spawnedEntities.Remove(boss));
        boss.NotifySpawn();
        boss.PostSpawn();
        Assert.False(boss.Spawning);
        Assert.True(boss.Alive);
        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(7888 - sceneX, 0x30),
            FixedSingle.FromPixelsAndSubPixels(264, 0x62));
        for (int visit = 0; visit < 2; visit++)
        {
            source.ReadExactly(ram);
            Assert.Equal(2, ram[0x0E68 + 1]);
            Assert.Equal(0, ram[0x0E68 + 0x34]);
            boss.PreThink();
            boss.DoFrame();
            boss.PostThink();
            Assert.Equal((ram[0x0E68 + 14] & 128) != 0, boss.Visible);
            Assert.Equal(visit, boss.PhysicsVisits);
            Assert.Equal(visit, boss.PoseVisits);
            Assert.Equal(origin, boss.Origin);
            Assert.Equal(0x0E68, boss.CameraEventSlotAddress);
            Assert.Equal(14, pool.FreeCount);
        }
    }
}
