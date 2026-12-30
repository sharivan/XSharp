using System.Buffers.Binary;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (X2ActorDispatcher Actors, X2RightodLightning Bolt, X2TestWeather Weather) StartRightodGate(byte fractionX = 0, byte fractionY = 0)
    {
        PrepareX2CameraPool(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        Target().Origin = (3424, 400);
        var weather = SpawnTestController<X2TestWeather>();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        FinishSpawn(dispatcher);
        var type = typeof(X2RightodLightning);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        byte[] ram = new byte[8192];
        ram[0x1FAD] = 2;
        ram[RightodLightning] = 1;
        ram[RightodLightning + 1] = ram[RightodLightning + 3] = 2;
        ram[RightodLightning + 4] = fractionX;
        ram[RightodLightning + 7] = fractionY;
        ram[RightodLightning + 10] = 0x2B;
        ram[RightodLightning + 0x33] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(RightodLightning + 0x20), 0xCD6A);
        engine.RestoreX2RightodControllers(ram);
        return (dispatcher, Assert.Single(engine.Entities.OfType<X2RightodLightning>()), weather);
    }

    [Theory]
    [InlineData(0, false, false)]
    [InlineData(1, false, false)]
    [InlineData(2, false, false)]
    [InlineData(3, false, true)]
    [InlineData(3, true, false)]
    [InlineData(4, false, false)]
    public void RightodLightningReadsBothGatesOnlyAtExpiry(byte climate, bool blocked, bool select)
    {
        var (_, bolt, weather) = StartRightodGate();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        weather.AppliedWeather = 3;
        weather.LightningBlocked = !blocked;
        StepScenery(bolt);
        Assert.Equal(1, bolt.Remaining);
        Assert.Equal(2, bolt.Step);
        weather.AppliedWeather = climate;
        weather.LightningBlocked = blocked;
        StepScenery(bolt);
        Assert.True(bolt.WaitKnown);
        Assert.Equal(select ? 4 : 0, bolt.Step);
        Assert.Equal(0, bolt.Remaining);
        Assert.Equal(0, draws);

        weather.AppliedWeather = 1;
        weather.LightningBlocked = true;
        engine.Player.Origin = (0x1500, 400);
        StepScenery(bolt);
        Assert.True(bolt.Skipped);
        Assert.Equal(0, draws);
        Assert.Equal(select ? 4 : 0, bolt.Step);
        engine.Player.Origin = (0x14FF, 400);
        StepScenery(bolt);
        Assert.Equal(select ? 1 : 0, draws);
        Assert.Equal(!select, bolt.WaitKnown);
        if (!select)
        {
            Assert.Equal(2, bolt.Step);
            Assert.Equal(120, bolt.Remaining);
        }
    }

    private Rightod RightodAt(X2ActorDispatcher dispatcher, int dx, int y)
    {
        Prepare(typeof(Rightod));
        var target = (Rightod)Spawn(typeof(Rightod));
        target.Origin = (engine.Player.Origin.X.Floor() + dx, y);
        target.KillOnOffscreen = false;
        target.CheckTouchingEntities = false;
        Assert.True(dispatcher.AllocateLinkedEnemy(target, out _));
        return target;
    }

    private static void BeginRightodSelection(X2RightodLightning bolt, X2TestWeather weather)
    {
        weather.AppliedWeather = 3;
        for (int visit = 0; visit < 4; ++visit)
            StepScenery(bolt);
    }

    [Theory]
    [InlineData(-4, 48, 0xD18, 4)]
    [InlineData(30, -30, 0xD18, 30)]
    [InlineData(-30, 30, 0xD18, 30)]
    [InlineData(50, 3, 0xD98, 3)]
    [InlineData(0, 0, 0xD18, 0)]
    [InlineData(65534, 3, 0xD18, 2)]
    [InlineData(32766, -32767, 0xD18, 32766)]
    public void RightodLightningRanksHorizontalDistanceInSlotOrder(int first, int second, int chosen, int distance)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        var left = RightodAt(dispatcher, first, 20);
        var right = RightodAt(dispatcher, second, 400);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        BeginRightodSelection(bolt, weather);
        Assert.Equal(1, draws);
        var control = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.Equal(4, control.GetProperty("phase").GetInt32());
        Assert.Equal(2, control.GetProperty("attackStep").GetInt32());
        Assert.Equal(distance, control.GetProperty("distance").GetInt32());
        Assert.Equal(chosen, control.GetProperty("target").GetInt32());
        Assert.True(X2MovieActor(chosen == 0xD18 ? left : right, dispatcher)
            .GetProperty("controller").GetProperty("marked").GetBoolean());
        Assert.False(X2MovieActor(chosen == 0xD18 ? right : left, dispatcher)
            .GetProperty("controller").GetProperty("marked").GetBoolean());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32767)]
    [InlineData(32768)]
    [InlineData(-32767)]
    public void RightodLightningRunsTheFallbackThroughItsFirstNewTimer(int excluded)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        if (excluded != 0)
            RightodAt(dispatcher, excluded, 400);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        BeginRightodSelection(bolt, weather);
        var initial = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.Equal(2, initial.GetProperty("phase").GetInt32());
        Assert.Equal(0, initial.GetProperty("attackStep").GetInt32());
        Assert.Equal(0x7FFF, initial.GetProperty("distance").GetInt32());
        for (int visit = 4; visit <= 22; ++visit)
        {
            StepScenery(bolt);
            var control = X2MovieActor(bolt, dispatcher).GetProperty("controller");
            Assert.Equal(visit < 21 ? 2 : 0, control.GetProperty("phase").GetInt32());
            if (visit < 21)
                Assert.Equal(visit switch { 4 => 2, <= 10 => 4, 11 => 6, _ => 8 },
                    control.GetProperty("attackStep").GetInt32());
            Assert.Equal(visit switch { 4 => 16, >= 12 and <= 20 => 16 - 2 * (visit - 12), _ => 0 },
                control.GetProperty("brightness").GetInt32());
        }
        Assert.True(bolt.WaitKnown);
        Assert.Equal(120, bolt.Remaining);
        Assert.Equal(1, draws);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RightodLightningLosesTheMarkedSlotWithoutRetargeting(bool reuse)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        var target = RightodAt(dispatcher, 40, 400);
        RightodAt(dispatcher, 60, 400);
        BeginRightodSelection(bolt, weather);
        StepScenery(bolt);
        dispatcher.ReleaseEnemySlot(target);
        if (reuse)
            Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 85 }, out _));
        StepScenery(bolt);
        var control = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.Equal(2, control.GetProperty("phase").GetInt32());
        Assert.Equal(0, control.GetProperty("attackStep").GetInt32());
        Assert.Equal(40, control.GetProperty("distance").GetInt32());
        Assert.Equal(0xD18, control.GetProperty("target").GetInt32());
    }

    [Fact]
    public void RightodLightningMarkerCountsOnlyReceiverVisitsAndRestoresThePaletteMask()
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        var target = RightodAt(dispatcher, 20, 400);
        using var graphics = new StageGraphics(engine);
        engine.PrecachePalette("flashingPalette", Enemy.FLASHING_PALETTE);
        byte? original = target.OriginalObjectPalette;
        BeginRightodSelection(bolt, weather);
        weather.AppliedWeather = 2;
        for (int n = 0; n < 8; n++)
            StepScenery(bolt);
        Assert.Equal(2, X2MovieActor(bolt, dispatcher).GetProperty("controller").GetProperty("attackStep").GetInt32());
        for (int n = 1; n <= 61; ++n)
        {
            StepScenery(target);
            bool skip = n is 6 or 12 or 18 or 24 or 28 or 32 or 36 or 61 || n >= 42 && n < 60 && n % 2 == 0;
            Assert.Equal(skip ? original : (byte?)0, target.OriginalObjectPalette);
            Assert.Equal(skip ? Rightod.Data.Key : "flashingPalette", target.PaletteName);
            var targetState = X2MovieActor(target, dispatcher).GetProperty("controller");
            Assert.Equal(n < 60, targetState.GetProperty("marked").GetBoolean());
            Assert.Equal(20 - System.Math.Min(60, n) % 20, targetState.GetProperty("block").GetInt32());
            Assert.Equal(n switch { < 20 => 5, < 40 => 3, < 60 => 1, _ => 5 },
                targetState.GetProperty("reload").GetInt32());
        }
    }

    [Theory]
    [InlineData(0, 0, -19)]
    [InlineData(0x66, 0x44, -19)]
    [InlineData(0xFF, 0x80, -20)]
    public void RightodLightningUsesTheCurrentSlotAtReleaseAndRetainsBothFractions(int fx, int fy, int top)
    {
        var (dispatcher, bolt, weather) = StartRightodGate((byte)fx, (byte)fy);
        Floor();
        // Translate the observed center slope and its base together.
        // The reduced control uses a camera and a floor 240 pixels higher.
        engine.World.ForegroundLayout.AddMap((112, 192), CollisionData.UP_SLOPE_BASE);
        engine.World.ForegroundLayout.AddMap((112, 176), CollisionData.SLOPE_16_8);
        engine.Camera.SetOrigin(128, 128 + top, false);
        Assert.Equal(top, engine.Camera.EventScroll.Y.Floor());
        engine.Player.Origin = (80, 179);
        var original = RightodAt(dispatcher, 20, 40);
        BeginRightodSelection(bolt, weather);
        StepScenery(bolt);
        dispatcher.ReleaseEnemySlot(original);
        var replacement = RightodAt(dispatcher, 40, 40);
        replacement.Origin = ((FixedSingle)120.75, -200);
        int sound = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command == 0x2B) ++sound;
        };
        StepScenery(bolt);
        var launch = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        Assert.Equal(4, launch.GetProperty("attackStep").GetInt32());
        var launchOrigin = new Vector(FixedSingle.FromPixelsAndSubPixels(120, fx),
            FixedSingle.FromPixelsAndSubPixels(top - 32, fy));
        Assert.Equal(launchOrigin, bolt.Origin);
        Assert.Equal(1, sound);
        VerifyBolt(launch, 11, 16, 0xB805, 0x80, false);

        CompleteSpawns();
        var head = Assert.IsAssignableFrom<Sprite>(engine.Entities[launch.GetProperty("imageIndex").GetInt32()]);
        var expected = launchOrigin;
        int speed = 0x800;
        for (int visit = 6; visit <= 27; ++visit)
        {
            StepScenery(bolt);
            speed += 0x40;
            expected += (0, FixedSingle.FromSubpixels(speed));
            var state = X2MovieActor(bolt, dispatcher).GetProperty("controller");
            if (visit == 27)
                expected += (0, 179 - expected.Y.Floor());
            Assert.Equal(visit == 27 ? 6 : 4, state.GetProperty("attackStep").GetInt32());
            Assert.Equal(expected, bolt.Origin);
            Assert.Equal(-speed, state.GetProperty("verticalSpeed").GetInt32());
            if (visit < 27)
                VerifyBolt(state, 11, 16, 0xB805, 0x80, visit >= 7);
            else
                VerifyBolt(state, 11, 3, 0xB828, 0, true);
            Assert.Equal(visit == 27, state.GetProperty("grounded").GetBoolean());
        }

        for (int visit = 28; visit <= 53; ++visit)
        {
            StepScenery(bolt);
            var state = X2MovieActor(bolt, dispatcher).GetProperty("controller");
            Assert.Equal(visit switch { < 35 => 4, < 52 => 6, _ => 0 }, state.GetProperty("phase").GetInt32());
            Assert.Equal(visit < 53, state.GetProperty("grounded").GetBoolean());
            Assert.Equal(visit <= 35, head.Visible);
            if (visit <= 35) Assert.Equal(visit < 30 ? 11 : visit < 35 ? 14 : 15, head.CurrentAnimation.CurrentFrame);
            Assert.Equal(visit switch { 36 => 31, >= 44 and <= 51 => 31 - 4 * (visit - 44), _ => 0 },
                state.GetProperty("brightness").GetInt32());
            Assert.Equal(expected, bolt.Origin);
            if (visit < 30)
                VerifyBolt(state, 11, 30 - visit, 0xB828, 0, true);
            else if (visit < 35)
                VerifyBolt(state, 14, 35 - visit, 0xB82B, 0, true);
            else if (visit == 35)
                VerifyBolt(state, 15, 3, 0xB82E, 0x80, true);
            else Assert.False(state.GetProperty("drawRequested").GetBoolean());
        }
        Assert.True(bolt.WaitKnown);
        Assert.Equal(120, bolt.Remaining);
        Assert.Equal(1, sound);

        static void VerifyBolt(System.Text.Json.JsonElement state, int pose, int duration, int address,
            int flags, bool shown)
        {
            Assert.Equal(pose, state.GetProperty("animationFrame").GetInt32());
            Assert.Equal(duration, state.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(address, state.GetProperty("animationScript").GetInt32());
            Assert.Equal(flags, state.GetProperty("animationFlags").GetInt32());
            Assert.Equal(shown, state.GetProperty("drawRequested").GetBoolean());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RightodLightningVisitsTheMarkerInEnemySlotOrder(bool above)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        Floor();
        engine.Player.Origin = (80, 179);
        weather.AppliedWeather = 3;
        if (above)
            Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 90 }, out _));
        Prepare(typeof(Rightod));
        var target = engine.Entities.Create<Rightod>(new { Origin = new Vector(120, 179) }).Target;
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, target));
        target.Spawn();
        FinishSpawn(target);
        target.KillOnOffscreen = false;
        target.CheckTouchingEntities = false;
        Assert.True(target.UpdateAfterCamera);
        Assert.Equal(above ? 2 : 0, target.ControllerPriority);
        Assert.Equal((byte?)4, target.ReleasedQueue);
        Assert.Equal((byte?)7, target.OriginalObjectPalette);
        Assert.Equal((byte?)2, target.OriginalObjectPriority);
        for (int visit = 1; visit < 4; visit++) StepScenery(bolt);
        Entity[] ordered = [target, bolt];
        Array.Sort(ordered, (a, b) => a.ControllerPriority.CompareTo(b.ControllerPriority));
        foreach (var actor in ordered) StepScenery(actor);
        var marker = X2MovieActor(target, dispatcher).GetProperty("controller");
        Assert.True(marker.GetProperty("marked").GetBoolean());
        Assert.Equal(above ? 19 : 20, marker.GetProperty("block").GetInt32());
        weather.AppliedWeather = 2;
        for (int n = 1; n <= 60; n++)
        {
            foreach (var actor in ordered) StepScenery(actor);
            int release = X2MovieActor(bolt, dispatcher).GetProperty("controller").GetProperty("attackStep").GetInt32();
            Assert.Equal(n < 60 ? 2 : 4, release);
        }
    }

    [Fact]
    public void RightodLightningDrawsFromItsExistingSlotAndRetiresItsImageWithTheOwner()
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        Floor();
        engine.Player.Origin = (80, 179);
        var target = RightodAt(dispatcher, 40, 20);
        BeginRightodSelection(bolt, weather);
        dispatcher.ReleaseEnemySlot(target);
        RightodAt(dispatcher, 40, -200);
        var prior = engine.Entities.OfType<Sprite>().ToArray();
        StepScenery(bolt);
        var control = X2MovieActor(bolt, dispatcher).GetProperty("controller");
        int image = control.GetProperty("imageIndex").GetInt32();
        var head = Assert.Single(engine.Entities.OfType<Sprite>().Except(prior), actor => actor.Index == image);
        FinishSpawn(head);
        Assert.False(head.Visible);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(head));
        Assert.Equal(RightodLightning, X2MovieActor(bolt, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal((byte?)4, head.ReleasedQueue);
        Assert.Equal((byte?)6, head.OriginalObjectPalette);
        Assert.Equal((byte?)2, head.OriginalObjectPriority);
        Assert.Equal(Rightod.Data.Key, head.SpriteSheetName);
        Assert.Equal(11, head.CurrentAnimation.CurrentFrame);
        StepScenery(bolt);
        Assert.False(head.Visible);
        StepScenery(bolt);
        Assert.True(head.Visible);
        Assert.Equal(bolt.Origin, head.Origin);
        engine.Player.Origin = (0x1780, 179);
        StepScenery(bolt);
        Assert.True(bolt.MarkedToRemove);
        FinishRemoval(bolt);
        Assert.True(head.MarkedToRemove);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    public void RightodLightningTrailUsesThePriorStagePassAndStopsAtTheFirstAllocationFailure(int busy)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        Floor();
        engine.Camera.SetOrigin(128, 109, false);
        engine.Player.Origin = (80, 179);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
        for (int i = 0; i < busy; ++i)
            Assert.True(slots.Pool.TryAllocate(80 + i, out _));
        var target = RightodAt(dispatcher, 40, -200);
        BeginRightodSelection(bolt, weather);
        dispatcher.ReleaseEnemySlot(target);
        RightodAt(dispatcher, 40, -200);
        StepScenery(bolt);
        CompleteSpawns();

        var count = System.Math.Min(7, 16 - busy);
        var segments = Parts();
        Assert.Equal(count > 0 ? 1 : 0, segments.Length);
        if (count > 0)
        {
            Assert.Equal(new Vector(120, -67), segments[0].Origin);
            Assert.False(segments[0].Visible);
            StepScenery(segments[0]);
            CompleteSpawns();
        }
        StepScenery(bolt);
        segments = Parts();
        Assert.Equal(count, segments.Length);
        Assert.Equal(16 - busy - count, slots.Pool.FreeCount);
        for (int i = 0; i < count; i++)
        {
            var part = segments[i];
            Assert.Equal(new Vector(120, -67 - 32 * i), part.Origin);
            Assert.Equal(12, part.CurrentAnimation.CurrentFrame);
            Assert.False(part.Visible);
            Assert.Equal((byte?)4, part.ReleasedQueue);
            Assert.Equal((byte?)6, part.OriginalObjectPalette);
            Assert.Equal((byte?)2, part.OriginalObjectPriority);
            Assert.True(part.UpdateAfterCamera);
            Assert.True(part.ControllerPriority < bolt.ControllerPriority);
            Assert.True(slots.Pool.TryGetOwnedSlot(part.Index, out var record));
            Assert.Equal(0x1518 + (busy + i) * 48, record.Address);
        }

        for (int tick = 1; tick <= 21; ++tick)
        {
            foreach (var part in segments) StepScenery(part);
            StepScenery(bolt);
            for (int i = 0; i < count; ++i)
            {
                var expected = new Vector(120, -67 - 32 * i) + (0, FixedSingle.FromSubpixels(
                    tick * 0x800 + (tick * (tick + 1) / 2) * 64));
                Assert.Equal(expected, segments[i].Origin);
                Assert.Equal(12 + (tick / 2 & 1), segments[i].CurrentAnimation.CurrentFrame);
                Assert.Equal(expected.Y.Floor() >= -35, segments[i].Visible);
                Assert.False(segments[i].MarkedToRemove);
            }
        }
        Assert.Equal(183, bolt.Origin.Y.Floor());
        foreach (var part in segments)
        {
            StepScenery(part);
            Assert.True(part.MarkedToRemove);
            FinishRemoval(part);
        }
        Assert.Equal(16 - busy, slots.Pool.FreeCount);

        Sprite[] Parts() => engine.Entities.OfType<Sprite>()
            .Where(s => slots.Pool.TryGetOwnedSlot(s.Index, out _))
            .OrderBy(s => s.ControllerPriority).ToArray();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RightodLightningNamedSnapshotKeepsTheMarkedReceiverOrTheActiveTrail(bool falling)
    {
        var (dispatcher, bolt, weather) = StartRightodGate(0x66, 0x44);
        Floor();
        engine.Player.Origin = (80, 179);
        var receiver = RightodAt(dispatcher, 40, 20);
        BeginRightodSelection(bolt, weather);
        if (falling)
        {
            dispatcher.ReleaseEnemySlot(receiver);
            receiver = RightodAt(dispatcher, 40, -200);
            StepScenery(bolt);
            CompleteSpawns();
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
            var first = Assert.Single(engine.Entities.OfType<Sprite>(), actor => slots.Pool.TryGetOwnedSlot(actor.Index, out _));
            StepScenery(first);
            CompleteSpawns();
            StepScenery(bolt);
        }
        else
        {
            weather.AppliedWeather = 2;
            for (int n = 0; n < 39; ++n) StepScenery(receiver);
        }
        var recorded = X2MovieActor(bolt, dispatcher).GetRawText();
        var selected = X2MovieActor(receiver, dispatcher).GetRawText();
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }

        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        Assert.Equal(copy.Length, copy.Position);
        var restored = Assert.Single(engine.Entities.OfType<X2RightodLightning>());
        var owner = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var target = Assert.IsType<Rightod>(engine.Entities[receiver.Index]);
        Assert.NotSame(bolt, restored);
        Assert.Equal(recorded, X2MovieActor(restored, owner).GetRawText());
        Assert.Equal(selected, X2MovieActor(target, owner).GetRawText());
        if (falling)
        {
            StepScenery(restored);
            var controller = X2MovieActor(restored, owner).GetProperty("controller");
            var image = Assert.IsAssignableFrom<Sprite>(engine.Entities[controller.GetProperty("imageIndex").GetInt32()]);
            Assert.True(image.Visible);
            Assert.Equal(restored.Origin, image.Origin);
            Assert.Equal(11, image.CurrentAnimation.CurrentFrame);
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16);
            Assert.Equal(9, slots.Pool.FreeCount);
        }
        else
        {
            StepScenery(target);
            var marker = X2MovieActor(target, owner).GetProperty("controller");
            Assert.Equal(1, marker.GetProperty("reload").GetInt32());
            Assert.Equal(20, marker.GetProperty("block").GetInt32());
        }
    }

    [Theory]
    [InlineData(112, -19, 183)]
    [InlineData(108, -19, 183)]
    [InlineData(120, -19, 179)]
    [InlineData(126, -19, 176)]
    [InlineData(112, -13, 183)]
    [InlineData(114, -13, 183)]
    [InlineData(127, -13, 183)]
    [InlineData(120, -13, 194)]
    public void RightodLightningSamplesTheCurrentFootAtCenterThenBothEdges(int x, int top, int y)
    {
        var (dispatcher, bolt, weather) = StartRightodGate();
        Floor();
        if (top == -19)
        {
            engine.World.ForegroundLayout.AddMap((112, 192), CollisionData.UP_SLOPE_BASE);
            engine.World.ForegroundLayout.AddMap((112, 176), CollisionData.SLOPE_16_8);
        }
        else if (x != 112)
            engine.World.ForegroundLayout.AddMap((112, 192), CollisionData.NONE);

        engine.Camera.SetOrigin(128, 128 + top, false);
        engine.Player.Origin = (80, 179);
        var original = RightodAt(dispatcher, x - 80, 40);
        BeginRightodSelection(bolt, weather);
        dispatcher.ReleaseEnemySlot(original);
        RightodAt(dispatcher, x - 80, 40);
        StepScenery(bolt);
        for (int n = 1; n <= 21; ++n) StepScenery(bolt);
        Assert.Equal(new Vector(x, (FixedSingle)193.75 + top), bolt.Origin);
        Assert.False(bolt.Grounded);
        StepScenery(bolt);
        Assert.Equal(new Vector(x, (FixedSingle)0.25 + y), bolt.Origin);
        Assert.Equal(y != 194, bolt.Grounded);
    }
}
