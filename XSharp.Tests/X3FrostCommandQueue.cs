using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    // Only the low command byte can change the cost of $7E:2409.
    // The second byte goes to the device and is outside this check.
    private sealed class FrostCommandQueue : IDisposable
    {
        private readonly BaseEngine game;
        private readonly X3CommandRing ring;
        public byte Cursor => ring.Cursor;
        public int Requests => ring.Requests;
        public int Accepted => ring.Accepted;

        public FrostCommandQueue(BaseEngine game, byte[] initial)
        {
            this.game = game;
            ring = new(initial);
            game.NativeSoundRequested += Enqueue;
        }

        public void Dispose() => game.NativeSoundRequested -= Enqueue;

        private void Enqueue(NativeSoundRequest request)
        {
            if (request.Game == OriginalGame.X3) ring.Submit(request.Command);
        }

        public void Project(TaskInput row, byte[] ram)
        {
            ring.Compare(row.Sample, row.Memory);
            ring.Publish(ram);
            ring.Respond(ready: true);
        }
    }
}
