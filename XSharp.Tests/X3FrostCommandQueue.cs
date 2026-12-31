using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // Only the low command byte can change the cost of $7E:2409.
    // The second byte goes to the device and is outside this check.
    private sealed class FrostCommandQueue : IDisposable
    {
        private readonly BaseEngine game;
        private readonly byte[] entries = new byte[32];
        private byte write, read;
        public byte Cursor => write;
        public int Requests { get; private set; }
        public int Accepted { get; private set; }

        public FrostCommandQueue(BaseEngine game, byte[] initial)
        {
            this.game = game;
            write = initial[0x9D3];
            read = initial[0x9D4];
            Assert.Equal(write, read);
            Assert.Equal(0, write & ~0x1E);
            game.NativeSoundRequested += Enqueue;
        }

        public void Dispose() => game.NativeSoundRequested -= Enqueue;

        private static byte Next(int offset) => (byte)((offset + 2) & 31);

        private void Enqueue(NativeSoundRequest request)
        {
            if (request.Game != OriginalGame.X3) return;
            Assert.NotEqual(Next(write), read);
            entries[write] = request.Command;
            write = Next(write);
            Requests++;
        }

        public void Project(TaskInput row, byte[] ram)
        {
            Assert.True((row.Memory[0x9D3], row.Memory[0x9D4]) == (write, read),
                $"Task {row.Sample}. Expected command cursors {row.Memory[0x9D3]},{row.Memory[0x9D4]}, got {write},{read}.");
            ram[0x9D3] = write;
            ram[0x9D4] = read;
            for (int at = read; at != write; at = Next(at))
            {
                Assert.Equal(row.Memory[0x9A2 + at], entries[at]);
                ram[0x9A2 + at] = entries[at];
            }
            if (read == write) return;
            // One pending request advances in the following ready NMI.
            read = Next(read);
            Accepted++;
        }
    }
}
