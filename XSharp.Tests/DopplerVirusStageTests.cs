using System.Runtime.InteropServices;
using System.Security.Cryptography;

using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DopplerVirusStageTests
{
    private sealed class WithFace : FactAttribute
    {
        public WithFace()
        {
            if (!typeof(DopplerVirusStageTests).Assembly.GetManifestResourceNames().Contains("Objects/X3/DopplerVirus.bin"))
                Skip = "Requires the final room and CX4 input lists.";
        }
    }

    [WithFace]
    public void TheOverlayPublishesTheTwoListsAfterSetupAndHidesOnExit()
    {
        using var stage = new PackagedStage(true);
        stage.LoadX3(13, 0, levelTest: true);
        var game = stage.Game;
        Assert.True(game.X3VirusAvailable);
        var virus = game.Entities.Create<DopplerSigmaVirus>().Target;
        virus.NotifySpawn();
        virus.PostSpawn();
        var overlay = Assert.IsAssignableFrom<ISceneOverlayEntity>(virus);
        var mock = Mock.Get(game);
        void Draw(string? expected)
        {
            mock.Invocations.Clear();
            overlay.RenderSceneOverlay(game);
            var submissions = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            if (expected == null)
            {
                Assert.Empty(submissions);
                return;
            }
            var call = Assert.Single(submissions);
            var box = Assert.IsType<Box>(call.Arguments[3]);
            Assert.Equal(new Box(1872, 2583, 96, 96), box);
            var image = Assert.IsAssignableFrom<ITexture>(call.Arguments[0]);
            var colors = Assert.IsAssignableFrom<Palette>(call.Arguments[1]);
            Assert.Equal(Format.L8, image.Format);
            Assert.Equal((96, 96), (image.Width, image.Height));
            Assert.Equal(Color.Transparent, colors.GetColor(0));
            for (int i = 1; i <= 3; i++) Assert.Equal(new Color(16, 216, 48, 255), colors.GetColor(i));
            byte[] bytes = new byte[96 * 96];
            var pixels = image.LockRectangle();
            try
            {
                for (int i = 0; i < 96; i++)
                    Marshal.Copy(IntPtr.Add(pixels.DataPointer, i * pixels.Pitch), bytes, i * 96, 96);
            }
            finally { image.UnlockRectangle(); }
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes)));
        }

        var control = virus.Control;
        void Step(int i) => control.Advance(control.Ready, (1792, 2560), default, i);
        for (int i = 0; i <= 128; i++) Step(i);
        Draw(null);
        Step(129);
        Draw("062DB6CC3877A780E71F4E0C073DA7FE1B8BBF563142DADF626DF23AAA2B087A");
        for (int i = 130; i <= 184; i++) Step(i);
        Draw("A4A7D02FC8DCEB58EB20B1617C1E37322A8D46E58958F90E3918AA8137D001CE");
        for (int i = 185; i <= 377; i++) Step(i);
        Draw("B1853F2504316E1CDFE111FE19CDF3F272640C364B16F1A923FBB445763A8373");
        control.Advance(false, (1792, 1536), default, 378);
        Draw(null);
    }
}
