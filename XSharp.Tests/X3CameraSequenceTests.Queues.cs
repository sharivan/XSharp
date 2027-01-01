using System.Buffers.Binary;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed partial class DrawLists(BaseEngine game, byte[] cartridge, ReadOnlyMemory<byte> initial)
    {
        private readonly Dictionary<Sprite, BaseEngine.MovieDraw> queues = new();
        private readonly byte[] state = new byte[8192];
        private int pointers, orbiters, treads, released, pairs;
        internal (int, int, int, int, int) Totals => (pointers, orbiters, treads, released, pairs);

        private readonly record struct Draw(ushort Slot, byte Selector, Entity Actor)
        {
            public int Group => Sprite.ObjectDrawGroup(Selector)!.Value;
            public int Position => Sprite.X3SubmissionOrder(Slot)!.Value;
        }

        private IEnumerable<Draw> Collect(ActorInputs scene)
        {
            // XSharp composites several planes. Only actors on the
            // same plane compete for order in that render queue.
            var prior = new Dictionary<int, (int Group, int Position, int Count)>();
            foreach (var (slot, sprite) in X3ActorSubmissions.FrontToBack(game, queues))
            {
                bool player = sprite == game.Player;
                var draw = new Draw(slot, player ? (byte)0 : sprite.ReleasedQueue!.Value, sprite);
                int group = player ? Sprite.PlayerDrawGroup : draw.Group;
                int position = player ? 0 : draw.Position;
                int plane = queues[sprite].Layer + 2;
                Assert.Equal((scene.Expected[slot + 17] >> 4) & 3, plane);
                prior.TryGetValue(plane, out var previous);
                if (previous.Count != 0)
                {
                    Assert.True(group > previous.Group || group == previous.Group && position > previous.Position,
                        $"Submission ${slot:X4} is out of order on plane {plane}.");
                    pairs += previous.Count;
                }
                prior[plane] = (group, position, previous.Count + 1);
                if (player) state[0x9E6] = 1;
                else yield return draw;
            }
            foreach (var mount in queues.Keys.OfType<MetaCapsuleMount>())
            {
                if (mount.ReleasedSubmission == 0) continue;
                released++;
                yield return new(mount.ReleasedSubmission, mount.ReleasedQueue!.Value, mount);
            }
            // The history readers are logical effects. Caterkiller
            // draws the belt with its body. Both use separate records.
            foreach (var pool in game.Entities.OfType<SnesObjectPoolController>().Where(p => p.StartAddress == 0x1818))
            for (ushort slot = 0x1818; slot < 0x1D18; slot += 32)
            {
                if (!pool.Pool.TryGetOwner(slot, out int index)) continue;
                switch (game.Entities[index])
                {
                    case X3ArmOrbTrail { Submitted: true } trail:
                        orbiters++;
                        yield return new(slot, trail.Selector, trail);
                        break;
                    case Caterkiller.TreadRecord { Submitted: true } tread:
                        treads++;
                        yield return new(slot, 6, tread);
                        break;
                }
            }
        }

        public void Produce(ActorInputs scene, int sample)
        {
            state.AsSpan(0x700, 6 * 64).Clear();
            state.AsSpan(0xE8, 6).Clear();
            state[0x9E6] = 0;
            StartUploads();
            var draws = Collect(scene).OrderBy(entry => entry.Position).ToArray();
            foreach (var draw in draws)
            {
                int list = draw.Group < Sprite.PlayerDrawGroup ? draw.Group : draw.Group - 1;
                int at = 0x700 + 64 * list + 2 * state[0xE8 + list]++;
                BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(at), draw.Slot);
                state[draw.Slot + 18] = draw.Selector;
                CheckAndPublish(state, scene, sample, draw.Slot + 18, 1);
                PublishImage(scene, sample, draw.Slot, ProjectActor(draw.Actor));
                pointers++;
            }
            var armor = game.Player.X3Followers;
            foreach (var part in new[] { armor.Body, armor.Legs, armor.Arms })
            {
                state[part.Address] = part.Activation;
                state[part.Address + 14] = (byte)(part.Submitted ? 1 : 0);
                CheckAndPublish(state, scene, sample, part.Address, 1);
                CheckAndPublish(state, scene, sample, part.Address + 14, 1);
            }
            ProjectPlayer(scene, sample);
            // The small-actor list appends the font to this existing
            // queue. Player poses can still change during dialogue.
            uploads.WriteLengths(scene.Memory);
            state[0x1F38] = uploads.PoseUnits;
            CheckAndPublish(state, scene, sample, 0x1F38, 1);
            CheckAndPublish(state, scene, sample, 0x9E6, 1);
            CheckAndPublish(state, scene, sample, 0xE8, 6);
            for (int i = 0; i < 6; i++)
                CheckAndPublish(state, scene, sample, 0x700 + 64 * i, state[0xE8 + i] * 2);
            // Inactive suffixes are stale. Do not feed them to the clock.
            state.AsSpan(0x700, 6 * 64).CopyTo(scene.Memory.AsSpan(0x700));
        }
    }
}
