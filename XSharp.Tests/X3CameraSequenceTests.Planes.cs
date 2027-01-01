using System.Buffers;
using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed record ScrollReport(int Visits, int Cycles, int QueueBytes, string Digest);

    private sealed class Planes
    {
        private readonly BaseEngine game;
        private readonly X3CameraBoundsController bounds;
        private readonly byte[] state;
        private readonly ArmorCapsule? capsule;
        private readonly ArrayBufferWriter<byte> costs = new();
        private bool pinned;
        private int visits, cycles, queue;
        public ScrollReport Report => new(visits, cycles, queue, Convert.ToHexString(SHA256.HashData(costs.WrittenSpan)));
        public int Held { get; private set; }

        public Planes(BaseEngine game, ReadOnlySpan<byte> boot)
        {
            this.game = game;
            bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
            capsule = game.Entities.OfType<ArmorCapsule>().SingleOrDefault(c => c.CameraTarget.HasValue);
            pinned = capsule is { PlayerControlled: true };
            state = boot.ToArray();
        }

        private void Word(int at, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(at), unchecked((ushort)value));

        private void Request(X2CameraLimits target)
        {
            Word(0x1E6E, target.MinX);
            Word(0x1E70, target.MaxX);
            Word(0x1E78, target.MinY);
            Word(0x1E7E, target.MaxY);
        }

        public void Produce(byte[] scene, int sample)
        {
            var player = game.Player;
            // The player keeps the previous words through release.
            // The camera stops on contact and resumes on release.
            if (!game.DispatchingX3HeartTank)
            {
                state.AsSpan(0x9DD, 2).CopyTo(state.AsSpan(0x9FA));
                state.AsSpan(0x9E0, 2).CopyTo(state.AsSpan(0x9FC));
            }
            Word(0x9DD, player.Origin.X.Floor());
            Word(0x9E0, player.Origin.Y.Floor());
            state[0x9FF] = (byte)player.Health.Floor();
            state[0x1F2B] = game.AcquiringX3HeartTank ? (byte)1 : (byte)0;
            Held += state[0x1F2B];

            // $13:C179 pins the view and $05:C9E6 releases it before
            // the camera runs. Streamed regions publish their requests
            // after the limit update.
            bool own = capsule is { PlayerControlled: true };
            if (own != pinned) Request(bounds.RequestedBounds);
            pinned = own;
            var work = X3CameraVisitClock.Advance(state);
            Request(bounds.RequestedBounds);
            visits++;
            cycles += work.CpuMasterCycles;
            queue += work.Strips.QueueBytes;
            var measurement = costs.GetSpan(12);
            BinaryPrimitives.WriteInt32LittleEndian(measurement, sample);
            BinaryPrimitives.WriteInt32LittleEndian(measurement[4..], work.CpuMasterCycles);
            BinaryPrimitives.WriteInt32LittleEndian(measurement[8..], work.Strips.QueueBytes);
            costs.Advance(12);

            // These scenes have no other writer in the tile queue.
            Word(0xA6, work.Strips.QueueBytes);
            Publish(0xA6, 2);
            Publish(0x1F2B, 1);
            Publish(0x1E58, 128);
            Publish(0xB5, 8);
            Publish(0x9DD, 2);
            Publish(0x9E0, 2);
            Publish(0x9FA, 4);
            Assert.Equal(bounds.EffectiveBounds, X2SceneMemory.DecodeCameraLimits(state));
            Assert.Equal(bounds.RequestedBounds, X2SceneMemory.DecodeRequestedCameraLimits(state));

            void Publish(int address, int count)
            {
                for (int i = address; i < address + count; i++)
                    if (scene[i] != state[i])
                        Assert.Fail($"Input {sample} at ${i:X4}, expected {scene[i]}, got {state[i]}.");
                state.AsSpan(address, count).CopyTo(scene.AsSpan(address));
            }
        }
    }
}
