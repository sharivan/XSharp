using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class ManagedScene : IDisposable
    {
        private readonly PackagedStage stage = new(true);
        private BaseEngine Game => stage.Game;
        private int lastObject;
        public Palettes Colors { get; }
        public Commands Port { get; }
        public DrawLists Draw { get; }
        public MeterInputs Meters { get; }
        public Planes Scrolling { get; }
        public Placements Events { get; }
        public X3CapsuleDialogueHUD? Window { get; private set; }
        public int Requests { get; private set; }

        public ManagedScene(DemoMovie movie, byte[] image)
        {
            try
            {
                stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
                MovieSceneTrace.WaitForStand(Game, 1200);
                Game.Demo.StartPartialPlayback(movie);
                // Startup installs the saved resource selection. It never
                // schedules a new load merely because the package differed.
                lastObject = Game.CurrentResourceState.ObjectTile;
                Assert.Equal(movie.BizHawk!.LowRam.Span[0x1F18], lastObject);
                Assert.Equal(0, Game.Demo.CapturedHolds);
                Events = new(Game, movie.BizHawk);
                Scrolling = new(Game, movie.BizHawk.LowRam.Span);
                Meters = new(Game, movie.BizHawk.LowRam.Span);
                Draw = new(Game, image, movie.BizHawk.LowRam);
                Port = new(Game, movie.BizHawk.LowRam.Span);
                Colors = new(Game);
            }
            catch
            {
                stage.Dispose();
                throw;
            }
        }

        public byte? Visit(int sample, ReadOnlySpan<byte> expected)
        {
            Game.AdvanceMovieLogic();
            Assert.Equal(sample, Game.Demo.Position);
            Assert.Equal((expected[0x9CB], expected[0x9CC]), (Game.Player.X3TaskCounter, Game.Player.X3LogicCounter));
            Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(expected[0x9D6..]), Game.RNG.Value);
            Assert.Equal((BinaryPrimitives.ReadUInt16LittleEndian(expected[0x1E5D..]),
                BinaryPrimitives.ReadUInt16LittleEndian(expected[0x1E60..])), (Game.Camera.Left.Floor(), Game.Camera.Top.Floor()));
            Window = Game.Entities.OfType<X3CapsuleDialogueHUD>().SingleOrDefault(h => h.Alive && !h.MarkedToRemove);
            var current = Game.CurrentResourceState;
            Assert.Equal((expected[0x1F18], expected[0x1F19], expected[0x1F1A]),
                (current.ObjectTile, current.BackgroundTile, current.Palette));
            if (lastObject == current.ObjectTile) return null;
            Requests++;
            lastObject = current.ObjectTile;
            return checked((byte)lastObject);
        }

        public void Dispose()
        {
            Port.Dispose();
            try { Game.Demo.StopPlayback(); }
            finally { stage.Dispose(); }
        }
    }
}
