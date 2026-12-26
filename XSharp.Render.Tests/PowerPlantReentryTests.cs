#nullable enable
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Render.Tests.StageRenderProbe;
using Firefly = XSharp.Enemies.X1.Hotarion;
using LightMask = XSharp.Enemies.X1.HotarionLightMask;
using Pixel = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class PowerPlantReentryTests
{
    [HostTheory]
    [InlineData("dx9")]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void HotarionReentryClearsTheAirportAndPreservesActorAndHudColors(string driver)
        => CheckStage(driver, "X1", "06", PlayerProfile.X1Strict, (engine, probe) =>
        {
            CheckPoweredCorridor(engine, probe);
            SwitchTo(5, new Pixel(219, 63, 143));
            CheckAirport(engine, probe);
            SwitchTo(6, new Pixel(79, 165, 223));
            CheckPoweredCorridor(engine, probe);

            void SwitchTo(int stage, Pixel firstColor)
            {
                engine.NoCameraConstraints = false;
                engine.LoadLevelPackage(Path.Combine("Assets", "Levels", "X1", $"{stage:00}.xlevel"));
                Assert.Same(engine, BaseEngine.Engine);
                Assert.Equal((ushort)stage, engine.CurrentStage);
                Assert.DoesNotContain(engine.Entities.OfType<LightMask>(), mask => mask.Alive || mask.Spawning);

                // Observe the first stage draw under the opening blackout. Hide only
                // the two layouts. IsolateWorld would replace the renderer's clear.
                engine.World.BackgroundLayout.Visible = engine.World.ForegroundLayout.Visible = false;
                engine.BackgroundColor = firstColor;
                BaseEngine.RunSingleFrame();
                var first = probe.ReadStage();
                Assert.True(first.Count(pixel => pixel == firstColor.ToBgra()) > first.Length * 3 / 4,
                    $"{driver} X1/{stage:00}: old scenery or lighting survived the first clear.");
                engine.BackgroundColor = Pixel.Black;
                engine.World.BackgroundLayout.Visible = engine.World.ForegroundLayout.Visible = true;

                for (int i = 1; i < 300; i++) BaseEngine.RunSingleFrame();
                Assert.True(engine.Player.Alive);
                engine.Player.GodMode = engine.Player.NoClip = true;
                engine.NoCameraConstraints = true;
                engine.Camera.FocusOn = null!;
            }
        });

    private static void CheckAirport(BaseEngine engine, IProbe probe)
    {
        engine.Camera.SetOrigin((128, 128), false);
        int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
        foreach (int x in new[] { 80, 176, 80 })
        {
            engine.World.BackgroundLayout.Visible = x == 80;
            engine.Player.Origin = (x, 128);
            BaseEngine.RunSingleFrame();
            var stage = probe.ReadStage();
            int expected = x == 80 ? unchecked((int)0xFF58B0F8) : Pixel.Black.ToBgra();
            bool HasInk(int center)
            {
                for (int row = 96 * height / 224; row < 160 * height / 224; row++)
                for (int col = (center - 24) * width / 256; col < (center + 24) * width / 256; col++)
                    if (stage[row * width + col] != expected) return true;
                return false;
            }
            Assert.True(HasInk(x), $"Missing X at {x}.");
            Assert.False(HasInk(256 - x), $"Vacated airport region did not return to {expected:X8}.");
        }
    }

    private static void CheckPoweredCorridor(BaseEngine engine, IProbe probe)
    {
        // Match the reviewed rightward flight used by HotarionSmoke.
        foreach (var enemy in engine.Entities.OfType<Enemy>().ToArray())
        {
            enemy.Respawnable = enemy.SpawnOnNear = false;
            enemy.Kill();
        }
        engine.Player.Origin = (1350, 676);
        engine.Player.Velocity = Vector.NULL_VECTOR;
        engine.Camera.SetOrigin((1308, 640), false);
        var marker = engine.Entities.OfType<PowerPlantLight>().Single(m => m.ActivationLeft == 304);
        if (!marker.Alive && !marker.Spawning) marker.Spawn();
        BaseEngine.RunSingleFrame();
        var body = engine.Entities.Create<Firefly>(new { Origin = new Vector(1220, 580), KillOnOffscreen = false }).Target;
        body.Spawn();
        for (int i = 0; i < 31; i++) BaseEngine.RunSingleFrame();
        // The NMI delivers the last completed window. During the next
        // update the actor already prepares a different pair for the next frame.
        var deliveredLeft = body.OriginalControl.Left.ToArray();
        var deliveredRight = body.OriginalControl.RightEdge.ToArray();
        BaseEngine.RunSingleFrame();
        Assert.True(!deliveredLeft.SequenceEqual(body.OriginalControl.Left) ||
            !deliveredRight.SequenceEqual(body.OriginalControl.RightEdge),
            "The sample must distinguish the displayed window from the next one.");
        Assert.True(marker.Subtraction > 0 && body.OriginalControl.LightingActive && body.Visible);
        Assert.Single(engine.Entities.OfType<LightMask>(), mask => mask.Alive && !mask.MarkedToRemove);

        var hud = engine.Entities.OfType<HUD>().Where(h => h.Alive && h.Visible).ToArray();
        var presentation = typeof(BaseEngine).GetField("presentationOnly", BindingFlags.Instance | BindingFlags.NonPublic)!;
        long tick = engine.FrameCounter;
        presentation.SetValue(engine, true);
        try
        {
            int[] Sample()
            {
                BaseEngine.RunSingleFrame();
                Assert.Equal(tick, engine.FrameCounter);
                return probe.ReadStage();
            }

            var shaded = Sample();
            marker.Enabled = false;
            var clear = Sample();
            int width = (int)engine.StageSize.X, height = (int)engine.StageSize.Y;
            bool InWindow(int index)
            {
                int x = index % width * 256 / width, y = index / width * 224 / height;
                return deliveredLeft[y] <= x && x <= deliveredRight[y];
            }

            int changed = 0, lit = 0;
            for (int i = 0; i < clear.Length; i++)
            {
                if (InWindow(i))
                {
                    if (clear[i] != shaded[i]) Assert.Fail("The light window itself was darkened.");
                    if ((clear[i] & 0xFFFFFF) != 0) lit++;
                }
                else if (clear[i] != shaded[i]) changed++;
            }
            Assert.True(lit > 100 && changed > 2000, $"Visible light pixels {lit}, shaded pixels {changed}.");

            void CheckSubject(string name, params Sprite[] sprites)
            {
                foreach (var sprite in sprites) sprite.Visible = false;
                int[] hidden;
                try { hidden = Sample(); }
                finally { foreach (var sprite in sprites) sprite.Visible = true; }
                int outside = 0;
                for (int i = 0; i < clear.Length; i++)
                {
                    if (clear[i] == hidden[i]) continue;
                    if (clear[i] != shaded[i])
                        Assert.Fail($"{name} at ({i % width},{i / width}) changed from {clear[i]:X8} to {shaded[i]:X8}.");
                    if (!InWindow(i)) outside++;
                }
                Assert.True(outside > 100, $"Not enough visible {name} pixels outside the light.");
            }

            CheckSubject("X", engine.Player);
            CheckSubject("Hotarion", body);
            CheckSubject("HUD", hud);
            // Switch levels while the real light pass is active.
            marker.Enabled = true;
            Assert.True(shaded.AsSpan().SequenceEqual(Sample()), "Lighting failed to resume on the same update.");
        }
        finally
        {
            marker.Enabled = true;
            presentation.SetValue(engine, false);
        }
    }
}
