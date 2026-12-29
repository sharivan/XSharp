using Moq;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoadAttackerPicksTheOtherQueueWhenAPeerSurvives(bool freeOlder)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100, 160);
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        RoadAttacker Admit(int x, byte expected)
        {
            var car = engine.Entities.Create<RoadAttacker>(new
            {
                Origin = new Vector(x, 180), SpawnOnCameraColumn = true
            }).Target;
            Assert.True(slots.TryReserveUntilDeath(car, out _));
            SpawnImportedActor(car);
            var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>(), s => s.Owner.Target == car);
            engine.spawnedEntities.Remove(shell);
            FinishSpawn(shell);
            Assert.Equal<byte?>(expected, car.ReleasedQueue);
            Assert.Equal<byte?>((byte)(expected - 2), shell.ReleasedQueue);
            Assert.True(car.Priority < shell.Priority);
            return car;
        }

        var older = Admit(160, 6);
        var newer = Admit(208, 2);
        Assert.True(older.Priority < newer.Priority);
        var removed = freeOlder ? older : newer;
        var companion = Assert.Single(engine.Entities.OfType<RoadAttackerBody>(), s => s.Owner.Target == removed);
        removed.Kill();
        FinishRemoval(companion);
        FinishRemoval(removed);
        var replacement = Admit(176, freeOlder ? (byte)6 : (byte)2);
        if (freeOlder) Assert.True(replacement.Priority < newer.Priority);
        else Assert.True(older.Priority < replacement.Priority);
    }

    // The layer can submit both cars on the same plane. Give each image
    // a distinct blank texture to identify the actual draw commands.
    private sealed class HighwayOrderSheet(BaseEngine engine) : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = engine.CreateEmptyTexture((int)box.Width, (int)box.Height);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    [Theory]
    [InlineData(true, false, false, false)]
    [InlineData(false, false, false, false)]
    [InlineData(true, true, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(true, true, true, false)]
    [InlineData(false, true, true, false)]
    [InlineData(true, true, true, true)]
    [InlineData(false, true, true, true)]
    public void RoadAttackerDrawsBothImportedPairsAroundThePlayerInQueueOrder(
        bool right, bool second, bool lowInFront, bool highFirst)
    {
        using var graphics = new StageGraphics(engine);
        var slots = PrepareStoppedRoadAttacker(out var ram);
        var sheet = new HighwayOrderSheet(engine);
        EnemyDefinition.AddSequences(sheet, RoadAttacker.Data);
        var names = Get<Dictionary<string, int>>("spriteSheetsByName");
        Get<List<SpriteSheet>>("spriteSheets")[names[RoadAttacker.Data.Key]] = sheet;
        var sequence = sheet.GetFrameSequence("Original");
        var frames = Enumerable.Range(0, sequence.Count).ToDictionary(i => sequence[i].Texture, i => i);
        var player = engine.Player;
        engine.StageSize = (256, 224);
        engine.DrawScale = 1;
        engine.Camera.SetOrigin((128, 128), false);
        player.Visible = false;
        engine.UpdateSpriteLayer(player, player.Layer);

        const int low = 0x0EE8, high = low + 128;
        foreach (int record in new[] { low, low + 64 })
        {
            if (!right) ram[record + 0x11] ^= 64;
            if (!second) continue;
            int other = record + 128;
            ram.AsSpan(record, 64).CopyTo(ram.AsSpan(other));
            ram[other + 0x11] ^= 64;
            ram[other + 5] += 16;
            ram[other + 0x22] += 16;
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(
                ram.AsSpan(other + 0x33), (ushort)(other == high ? high + 64 : high));
        }
        if (second)
        {
            int front = lowInFront ? low : high;
            ram[front + 0x12] = 2;
            ram[front + 64 + 0x12] = 0;
        }
        if (highFirst)
        {
            ram[low] = ram[low + 64] = 0;
            Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
            ram[low] = ram[low + 64] = 1;
        }
        Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));

        int Address(Sprite actor) => actor == player ? 0x0BA8 :
            slots.Pool.TryGetOwnedSlot(actor.Index, out var slot) ? slot.Address : -1;
        var actors = engine.Entities.OfType<Sprite>().Where(s => s is RoadAttacker or RoadAttackerBody)
            .OrderBy(Address).ToArray();
        int back = lowInFront ? high : low, near = lowInFront ? low : high;
        int[] expected = second ? [back, back + 64, 0x0BA8, near, near + 64] : [back, back + 64, 0x0BA8];
        var layer = Get<List<Sprite>[]>("sprites")[player.Layer];
        var calls = Mock.Get(engine).Invocations;
        for (int visit = 0; visit < 5; visit++)
        {
            if (visit > 0)
                foreach (var actor in actors)
                {
                    actor.PreThink();
                    actor.DoFrame();
                    actor.PostThink();
                }
            Assert.Equal(expected, layer.Select(Address));
            foreach (var actor in actors)
            {
                Assert.Equal<byte?>(ram[Address(actor) + 0x12], actor.ReleasedQueue);
                Assert.Equal<byte?>(2, actor.OriginalObjectPriority);
                Assert.Equal(0, actor.ObjectPlane);
            }
            calls.Clear();
            engine.DrawWorldActors(0);
            var draws = calls.Where(c => c.Method.Name == "RenderSprite").Select(c =>
                (frames[(ITexture)c.Arguments[0]], ((Matrix)c.Arguments[4]).M11)).ToArray();
            var wanted = expected.Where(a => a != 0x0BA8).Select(a =>
            {
                bool wheels = a == low || a == high;
                int pose = wheels ? 14 : visit is 1 or 2 ? 2 : 3;
                return (pose, (ram[a + 0x11] & 64) != 0 ? -1f : 1f);
            });
            Assert.Equal(wanted, draws);
        }
    }
}
