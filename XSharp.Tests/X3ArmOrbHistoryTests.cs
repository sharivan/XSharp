using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X3ArmOrbHistoryRetainsFractionsAndSubmitsReadersInDescendingOrder()
    {
        var (core, children, effects) = StartOrbVolley("X3", 40);
        var pool = effects.Pool;
        var readers = engine.Entities.OfType<X3ArmOrbTrail>().ToArray();
        Assert.Equal(6, readers.Length);
        for (int i = 0; i < readers.Length; i++)
        {
            var reader = readers[i];
            Assert.True(pool.TryGetOwnedSlot(reader.Index, out var slot));
            Assert.Equal(0x1818 + 32 * i, slot.Address);
            Assert.Equal(3 - i / 2, reader.Producer.Variant);
            Assert.Equal(1 - i % 2, reader.Subtype);
            reader.NotifySpawn();
            reader.PostSpawn();
            Assert.False(reader.Submitted);
            Assert.Equal(new Vector(0x7F00 + 0.50, 0x7F00 + 0.25), reader.Origin);
        }

        static void Step(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        // Visit the producer first, then the small pool. After the second
        // visit subtype zero sees the first write. Subtype one follows later.
        Step(core);
        var samples = new Dictionary<(int Producer, int Tick), Vector>();
        for (int tick = 1; tick <= 3; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            Step(core);
            foreach (var child in children)
            {
                Step(child);
                samples[(child.Index, tick)] = child.PixelOrigin;
            }
            foreach (var reader in readers)
            {
                Step(reader);
                int visit = tick - 1 - reader.Subtype;
                Assert.Equal(visit > 0, reader.Submitted);
                var trail = Assert.IsAssignableFrom<Sprite>(reader);
                Assert.Equal(reader.Submitted, trail.Visible);
                Assert.Equal("X3/ArmTrail", trail.CurrentAnimation.Name);
                Assert.Equal(reader.Producer.Variant - 1, trail.CurrentAnimation.CurrentFrame);
                Assert.False(trail.Animating);
                Assert.Equal(Box.EMPTY_BOX, trail.Hitbox - trail.Origin);
                if (trail.Visible)
                    Assert.Equal(reader.Selector, trail.ReleasedQueue);
                if (visit > 0)
                    Assert.Equal(samples[(reader.Producer.Index, visit)] + new Vector(0.5, 0.25), reader.Origin);
            }
        }
        foreach (var child in children) child.Kill();
        foreach (var reader in readers)
        {
            Step(reader);
            Assert.True(reader.MarkedToRemove);
        }
        Assert.Equal(40, pool.FreeCount);
    }
}

public sealed class X3ArmOrbHistoryTests
{
    [Fact]
    public void PairedReadsDoNotDoubleAdvanceAndRetireOneVisitApartAfterWrapping()
    {
        var page = new X3ArmOrbHistory();
        for (int i = 1; i <= 32; i++)
        {
            page.Advance(i, X3ArmOrbWrite.Position, (i + 0.5, 200 - i), (byte)i);
            page.Advance(i, X3ArmOrbWrite.Position, (i + 0.5, 200 - i), (byte)i);
        }
        Assert.Equal(0, page.Cursor);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(page);
        stream.Position = 0;
        page = (X3ArmOrbHistory)serializer.ReadObject();
        Assert.True(page.TryRead(1, out var position, out byte selector));
        Assert.Equal(new Vector(30, 170), position);
        Assert.Equal(30, selector);
        page.Advance(33, X3ArmOrbWrite.Terminator, default, 0);
        Assert.Equal(0, page.Cursor);
        page.Advance(34, X3ArmOrbWrite.Drain, default, 0);
        Assert.True(page.TryRead(0, out position, out selector));
        Assert.Equal(new Vector(32, 168), position);
        Assert.Equal(32, selector);
        page.Advance(35, X3ArmOrbWrite.Drain, default, 0);
        Assert.False(page.TryRead(0, out _, out _));
        Assert.True(page.TryRead(1, out _, out _));
        page.Advance(36, X3ArmOrbWrite.Drain, default, 0);
        Assert.False(page.TryRead(1, out _, out _));
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)", 592, 854, 822, 12)]
    [InlineData("Catfish Stage (neons to heart tank)", 263, 361, 344, 6)]
    [InlineData("Frost Shield", 231, 297, 276, 6)]
    public void CapturedLaunchesPredictOrbiterAndReaderLifetimes(
        string folder, int expectedProducers, int expected, int visible, int retired)
    {
        // Seed each volley with just its core launch, facing, retained
        // slot fractions and contact bytes. Use the admitted task clock and
        // pre-move camera. The readers submit against the post-move camera.
        string directory = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!;
        using var stream = File.OpenRead(Path.Combine(directory, folder, "scene-memory.bin"));
        byte[] previous = new byte[8192], current = new byte[8192];
        stream.ReadExactly(previous);
        var core = new X3ArmOrbControl();
        var orbiters = new Dictionary<int, X3ArmOrbControl>();
        var pages = new Dictionary<int, X3ArmOrbHistory>();
        var live = new HashSet<(int, int)>();
        int producers = 0, sampleCount = 0, submitted = 0, deaths = 0, observed = 0;
        int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(current.AsSpan(address));
        Vector Position(int address) => new(
            BinaryPrimitives.ReadInt16LittleEndian(current.AsSpan(address)),
            BinaryPrimitives.ReadInt16LittleEndian(current.AsSpan(address + 3)));
        Vector Origin(int slot) => Position(slot + 5) + new Vector(
            FixedSingle.FromSubpixels(current[slot + 4]), FixedSingle.FromSubpixels(current[slot + 7]));
        for (int sample = 1; stream.Position < stream.Length; sample++)
        {
            stream.ReadExactly(current);
            for (int slot = 0x1818; slot < 0x1D18; slot += 32)
                if (current[slot] != 0 && current[slot + 10] == 0x32) observed++;
            bool update = previous[0x9CB] != current[0x9CB];
            int cameraX = BinaryPrimitives.ReadInt16LittleEndian(previous.AsSpan(0x1E5D));
            int cameraY = BinaryPrimitives.ReadInt16LittleEndian(previous.AsSpan(0x1E60));
            const int root = 0x10D8;
            if (current[root] != 0 && current[root + 10] == 0x1D && current[root + 11] == 0 &&
                (previous[root] == 0 || previous[root + 10] != 0x1D))
            {
                bool right = (current[root + 17] & 64) != 0;
                core.InitializeCore(right, Origin(root), cameraX, cameraY);
                for (int i = 0; i < 3; i++)
                {
                    int slot = root + 64 * (i + 1);
                    var fraction = new Vector(FixedSingle.FromSubpixels(previous[slot + 4]),
                        FixedSingle.FromSubpixels(previous[slot + 7]));
                    var part = new X3ArmOrbControl();
                    part.InitializeOrbiter((byte)(3 - i), right, core.Origin.RoundToFloor() + fraction,
                        cameraX, cameraY, previous[slot + 0x30]);
                    orbiters[slot] = part;
                    pages[slot] = new();
                    Assert.True(live.Add((slot, 1)));
                    Assert.True(live.Add((slot, 0)));
                }
            }
            else if (update)
            {
                core.Step(cameraX, cameraY);
                foreach (var (slot, part) in orbiters)
                {
                    if (!part.Alive) continue;
                    var write = part.PendingHistoryWrite;
                    part.Step(cameraX, cameraY, core);
                    pages[slot].Advance(sample, write, part.Origin, part.OriginalState.RenderClass);
                }
            }
            foreach (var (owner, part) in orbiters)
            {
                bool active = current[owner] != 0 && current[owner + 10] == 0x1D && current[owner + 11] is >= 1 and <= 3;
                Assert.Equal(active, part.Alive);
                if (!active) continue;
                producers++;
                Assert.Equal(Origin(owner), part.Origin);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels((short)Word(owner + 26)),
                    FixedSingle.FromSubpixels(-(short)Word(owner + 28))), part.Velocity);
                var state = part.OriginalState;
                Assert.Equal(current[owner + 1], state.Routine);
                Assert.Equal(current[owner + 2], state.State);
                Assert.Equal(current[owner + 3], state.Substate);
                Assert.Equal(current[owner + 11], state.Variant);
                Assert.Equal(current[owner + 0x12], state.RenderClass);
                Assert.Equal(current[owner + 0x13], state.AnimationRemaining);
                Assert.Equal(Word(owner + 0x14), state.AnimationScript);
                Assert.Equal(current[owner + 0x0F], state.AnimationFlags);
                Assert.Equal(current[owner + 0x16], state.Sheet);
                Assert.Equal(current[owner + 0x17] & 0x7F, state.AnimationFrame);
                Assert.Equal(current[owner + 0x30], state.DamageFlags);
                Assert.Equal(current[owner + 0x37], state.PatternIndex);
                Assert.Equal(current[owner + 0x38], state.PatternTimer);
                var page = pages[owner];
                Assert.Equal(current[owner + 0x3D], page.Cursor);
                for (int type = 1; type >= 0; type--)
                {
                    if (!live.Contains((owner, type))) continue;
                    int slot = 0x1818;
                    while (slot < 0x1D18 && !(current[slot] != 0 && current[slot + 10] == 0x32 &&
                        current[slot + 11] == type && Word(slot + 12) == owner))
                        slot += 32;
                    if (!page.TryRead(type, out var point, out byte selector))
                    {
                        Assert.Equal(0x1D18, slot);
                        live.Remove((owner, type));
                        deaths++;
                        continue;
                    }
                    Assert.True(slot < 0x1D18, $"Missing $32 reader at sample {sample} for {owner:X4}/{type}");
                    Assert.Equal(0x0188, Word(slot));
                    Assert.Equal(Word(owner + 0x39), Word(slot + 0x1A));
                    Assert.Equal(Position(slot + 5), point);
                    Assert.Equal(current[slot + 0x12], selector);
                    bool submit = X3WeaponArea.Contains(point, Position(0x1E5D), 256, 224, 32);
                    Assert.Equal(submit ? 0x81 : 0, current[slot + 14]);
                    if (submit) submitted++;
                    sampleCount++;
                }
            }
            (current, previous) = (previous, current);
        }
        Assert.Empty(live);
        Assert.Equal(expectedProducers, producers);
        Assert.Equal(expected, observed);
        Assert.Equal(observed, sampleCount);
        Assert.Equal(visible, submitted);
        Assert.Equal(retired, deaths);
    }
}
