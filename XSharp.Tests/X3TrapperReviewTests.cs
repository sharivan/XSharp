using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3TrapperKeepsBothTurnHoldsAndRearmsAfterAnEmptySweep()
    {
        Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = (Trapper) Spawn(typeof(Trapper));
        var origin = trapper.Origin;
        var velocity = trapper.Velocity;
        player.Origin = origin + (80, 16);

        // The angle changes after the detection check of each listed update.
        (int Update, int Before, int After)[] turns =
        [
            (41, 16, 17), (59, 17, 18), (148, 18, 17), (160, 17, 16),
            (178, 16, 15), (196, 15, 14), (285, 14, 15), (297, 15, 16)
        ];
        foreach (var (update, before, after) in turns)
        {
            AdvanceX3Trapper(trapper, update - 1 - trapper.ControllerAge);
            Assert.Equal(before, trapper.ScanAngle);
            AdvanceX3Trapper(trapper, 1);
            Assert.Equal(after, trapper.ScanAngle);
            Assert.False(trapper.AlarmTriggered);
        }

        AdvanceX3Trapper(trapper, 365 - trapper.ControllerAge);
        Assert.Equal(0x0E, trapper.ActionCode);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal(0x12, trapper.ActionCode);
        player.Origin = origin + (0, 48);
        AdvanceX3Trapper(trapper, 95);
        Assert.Equal(0x12, trapper.ActionCode);
        Assert.False(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal(0x00, trapper.ActionCode);
        Assert.False(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(463, trapper.ControllerAge);
        Assert.Equal(origin, trapper.Origin);
        Assert.Equal(velocity, trapper.Velocity);
    }

    [Theory]
    [InlineData(0x00, 48, 8)]
    [InlineData(0x01, 48, 6)]
    [InlineData(0x02, 48, 4)]
    [InlineData(0x80, -48, 8)]
    [InlineData(0x81, -48, 6)]
    [InlineData(0x82, -48, 4)]
    public void X3TrapperWaitsForThePlacementAlarmAndRecoveryBeforeDetectingAgain(ushort subtype, int dy, int duration)
    {
        var definition = Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var trapper = Assert.IsType<Trapper>(ContentEnemyRegistration.Create(engine, definition, subtype, (128, 128)));
        trapper.Spawn();
        trapper.NotifySpawn();
        trapper.PostSpawn();
        player.Origin = trapper.Origin + (0, dy);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;

        AdvanceX3Trapper(trapper, 1);
        Assert.False(trapper.AlarmTriggered);
        Assert.Empty(cues);
        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(0x2E, Assert.Single(cues).Command);
        AdvanceX3Trapper(trapper, duration - 1);
        Assert.Equal(0x10, trapper.ActionCode);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal(0x12, trapper.ActionCode);
        AdvanceX3Trapper(trapper, 149);
        Assert.Equal(0x12, trapper.ActionCode);
        Assert.True(trapper.AlarmTriggered);
        AdvanceX3Trapper(trapper, 1);
        Assert.Equal(0x00, trapper.ActionCode);
        Assert.False(trapper.AlarmTriggered);
        Assert.Single(cues);

        AdvanceX3Trapper(trapper, 1);
        Assert.True(trapper.AlarmTriggered);
        Assert.Equal(0x10, trapper.ActionCode);
        Assert.Equal(2, cues.Count);
        Assert.Equal(0x2E, cues[1].Command);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X3TrapperPacksItsEffectsByQueueAndReusedSmallSlotBeforeTheSensor()
    {
        var definition = Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        EnableX3ProjectileSlots();
        var pool = ReserveCarrierRecords(8, effects: true);
        var sensor = Assert.IsType<Trapper>(ContentEnemyRegistration.Create(engine, definition, 1, (128, 128)));
        sensor.Spawn();
        sensor.CreateResources();
        sensor.NotifySpawn();
        sensor.PostSpawn();
        player.Origin = sensor.Origin + (0, 48);
        AdvanceX3Trapper(sensor, 3);
        CompleteSpawns();
        var scanner = Assert.Single(engine.Entities.OfType<TrapperLight>(), e => e.Part == TrapperLight.Kind.Scanner);
        var flash = Assert.Single(engine.Entities.OfType<TrapperLight>(), e => e.Part == TrapperLight.Kind.Flash);
        var beam = Assert.Single(engine.Entities.OfType<TrapperLight>(), e => e.Part == TrapperLight.Kind.Segment);
        Assert.Equal<byte?>(6, sensor.ReleasedQueue);
        Assert.Equal<byte?>(4, scanner.ReleasedQueue);
        Assert.Equal<byte?>(4, beam.ReleasedQueue);
        Assert.Equal<byte?>(2, flash.ReleasedQueue);
        Assert.Equal<byte?>(0, flash.OriginalObjectPriority);
        foreach (var part in new Sprite[] { sensor, beam, scanner })
        {
            Assert.Equal<byte?>(2, part.OriginalObjectPriority);
            Assert.Equal<byte?>(7, part.OriginalObjectPalette);
        }
        Assert.Equal<byte?>(7, flash.OriginalObjectPalette);
        Assert.Equal(0, sensor.GetSpawnPriority([beam, scanner, flash]));
        Assert.Equal(0, beam.GetSpawnPriority([scanner, flash]));
        Assert.Equal(-1, flash.GetSpawnPriority([sensor, beam, scanner]));

        // The second beam can take a lower slot than the first one.
        pool.Release(3000, (0.25, 0.5));
        AdvanceX3Trapper(sensor, 1);
        CompleteSpawns();
        var earlier = Assert.Single(engine.Entities.OfType<TrapperLight>(),
            e => e.Part == TrapperLight.Kind.Segment && e != beam);
        Assert.Equal(-1, earlier.GetSpawnPriority([sensor, beam, scanner]));
        Assert.Equal(0, scanner.GetSpawnPriority([earlier]));
        AdvanceX3Trapper(sensor, 4);
        var frame = typeof(XSharp.Engine.BaseEngine).GetProperty(nameof(XSharp.Engine.BaseEngine.FrameCounter))!;
        frame.SetValue(engine, engine.FrameCounter + 1);
        StepGansekiCarrier(scanner);
        Assert.Equal<byte?>(12, scanner.ReleasedQueue);
        Assert.False(scanner.Visible);
        AdvanceX3Trapper(sensor, 150);
        StepGansekiCarrier(scanner);
        Assert.Equal<byte?>(4, scanner.ReleasedQueue);
    }

    [Fact]
    public void TrapperRequiresItsScannerButCanAlarmWithNoFreeEffectSlot()
    {
        Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        byte[] ram = new byte[8192];
        for (int i = 0; i < 39; i++) ram[0x1818 + 32 * i] = 1;
        pool.ImportInitialState(ram);
        var sensor = (Trapper) Spawn(typeof(Trapper));
        Assert.False(pool.HasFree);
        Assert.False(sensor.Retiring);
        var other = (Trapper) Spawn(typeof(Trapper));
        Assert.True(other.Retiring);
        Assert.False(other.Visible);
        Assert.False(other.CheckTouchingEntities);
        player.Origin = sensor.Origin + (0, 48);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceX3Trapper(sensor, 9);
        Assert.True(sensor.AlarmTriggered);
        Assert.Equal(0x12, sensor.ActionCode);
        Assert.Equal(0x2E, Assert.Single(cues).Command);
        Assert.Equal(TrapperLight.Kind.Scanner, Assert.Single(engine.Entities.OfType<TrapperLight>()).Part);
    }

    [Theory]
    [InlineData(0, 128, 8)]
    [InlineData(1, 96, 6)]
    [InlineData(2, 64, 4)]
    [InlineData(0x80, -128, 8)]
    [InlineData(0x81, -96, 6)]
    [InlineData(0x82, -64, 4)]
    public void TrapperBuildsOneBeamSegmentPerAlarmTick(ushort placement, int height, int count)
    {
        var definition = Prepare(typeof(Trapper));
        Floor();
        var player = Target();
        var sensor = Assert.IsType<Trapper>(ContentEnemyRegistration.Create(engine, definition, placement, (128, 128)));
        sensor.Spawn();
        sensor.CreateResources();
        sensor.NotifySpawn();
        sensor.PostSpawn();
        int sign = System.Math.Sign(height);
        player.Origin = sensor.Origin + (0, sign * 48);
        AdvanceX3Trapper(sensor, 1);
        Assert.Equal(30, sensor.ScanTicks);
        Assert.Equal(3, sensor.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, sensor.AnimationTicks);
        Assert.Equal(sensor.Origin + (0, sign * 55), Assert.Single(engine.Entities.OfType<TrapperLight>()).Origin);
        AdvanceX3Trapper(sensor, 1);
        Assert.True(sensor.AlarmTriggered);
        Assert.Equal(2, sensor.AnimationTicks);
        var light = Assert.Single(engine.Entities.OfType<TrapperLight>(), e => e.Part == TrapperLight.Kind.Flash);
        Assert.Equal(sensor.Origin + (0, height), light.Origin);
        // $01:FBF4 clears both OBJ priority bits only on the endpoint.
        Assert.Equal(-2, light.ObjectPlane);
        Assert.Equal(0, Assert.Single(engine.Entities.OfType<TrapperLight>(),
            e => e.Part == TrapperLight.Kind.Scanner).ObjectPlane);
        for (int i = 0; i < count; i++)
        {
            AdvanceX3Trapper(sensor, 1);
            var segments = engine.Entities.OfType<TrapperLight>().Where(e => e.Part == TrapperLight.Kind.Segment).ToArray();
            Assert.Equal(i + 1, segments.Length);
            Assert.All(segments, segment => Assert.Equal(0, segment.ObjectPlane));
            Assert.Contains(segments, e => e.Origin == sensor.Origin + (0, sign * (8 + i * 16)));
        }
        Assert.Equal(0x12, sensor.ActionCode);
        Assert.Equal(0, sensor.CurrentAnimation.CurrentFrame);
        Assert.Equal(25, sensor.AnimationTicks);
    }

    private sealed class X3ContactTarget : Player
    {
        public List<int> Contacts { get; } = [];
        public bool AcceptContact { get; set; }

        protected override bool OnTakeDamage(Sprite attacker, ref XSharp.Math.Fixed.FixedSingle damage)
        {
            Contacts.Add((int)damage);
            return AcceptContact;
        }
    }

    private X3ContactTarget CreateX3ContactTarget()
    {
        var type = typeof(X3ContactTarget);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<X3ContactTarget>().Target;
        player.Health = 32;
        player.Alive = player.CheckTouchingEntities = true;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        return player;
    }

    [Fact]
    public void TrapperChecksBeamReachAndTargetAngleOnlyDuringTheDischarge()
    {
        Prepare(typeof(Trapper));
        Floor();
        var player = CreateX3ContactTarget();
        var sensor = (Trapper)Spawn(typeof(Trapper));
        player.Origin = sensor.Origin + (0, 48);
        AdvanceX3Trapper(sensor, 3);
        Assert.True(sensor.AlarmTriggered);
        Assert.Empty(player.Contacts);
        AdvanceX3Trapper(sensor, 1);
        Assert.Equal(1, Assert.Single(player.Contacts));
        player.Origin += (20, 0);
        AdvanceX3Trapper(sensor, 4);
        Assert.Single(player.Contacts);
        player.Origin -= (20, 0);
        AdvanceX3Trapper(sensor, 1);
        Assert.Equal(0x12, sensor.ActionCode);
        Assert.Equal(2, player.Contacts.Count);
        AdvanceX3Trapper(sensor, 10);
        Assert.Equal(2, player.Contacts.Count);
    }

    private static void AdvanceX3Trapper(Trapper trapper, int count)
    {
        for (int i = 0; i < count; i++)
        {
            trapper.PreThink();
            trapper.DoFrame();
            trapper.PostThink();
        }
    }
}
