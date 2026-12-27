using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Firefly = XSharp.Enemies.X1.Hotarion;
using LightMask = XSharp.Enemies.X1.HotarionLightMask;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void HotarionMatchesTheStage06ActorAndAllDeliveredWindowsOnTheEarlyExit()
    {
        // The stage 06 job ($60), not the early intro upload. The camera is
        // one pixel farther right than in the separate 1248 control below.
        using var reference = JsonDocument.Parse(File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "Fixtures/Hotarion/glow.json")));
        var lamp = reference.RootElement.GetProperty("lamp");
        Assert.Equal("60", lamp.GetProperty("route").GetProperty("job").GetProperty("resource").GetString());
        var frames = lamp.GetProperty("frames").EnumerateArray()
            .Where(row => row.GetProperty("frame").GetInt32() is >= 2767 and <= 2842).ToArray();
        Assert.Equal(76, frames.Length);

        Prepare(typeof(Firefly));
        engine.Camera.SetOrigin((384, 384), false);
        Vector view = engine.Camera.LeftTop;
        Target().Origin = view + (128, 128);
        Firefly body = engine.Entities.Create<Firefly>(new { Origin = view + (277, 41) });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        var mask = Assert.Single(engine.Entities.OfType<LightMask>());
        mask.NotifySpawn();
        mask.PostSpawn();

        int total = 0;
        for (int visit = 0; visit < frames.Length; visit++)
        {
            var sample = frames[visit];
            Assert.Equal(2767 + visit, sample.GetProperty("frame").GetInt32());
            if (visit > 0)
            {
                mask.PreThink();
                if (!body.MarkedToRemove) StepHotarion(body);
                mask.DoFrame();
                mask.PostThink();
            }

            var actor = sample.GetProperty("actor");
            if (actor.ValueKind == JsonValueKind.Object)
            {
                var control = body.OriginalControl;
                var cpu = sample.GetProperty("cpu");
                Assert.True(control.Alive && !body.MarkedToRemove);
                Assert.Equal(view + (actor.GetProperty("x").GetInt32(), actor.GetProperty("y").GetInt32()), body.Origin);
                Assert.Equal(actor.GetProperty("step").GetByte(), control.LightPhase);
                Assert.Equal(actor.GetProperty("frameByte").GetInt32() & 0x7F, control.Animation.Frame);
                Assert.Equal(control.Animation.Frame, body.CurrentAnimation.CurrentFrame);
                Assert.Equal(actor.GetProperty("buffer").GetByte() != 0, control.BufferBank);
                Assert.Equal(cpu.GetProperty("inset").GetInt32(), control.ClosingInset);
                Assert.Equal(cpu.GetProperty("hp").GetInt32(), body.Health.Floor());
                if (control.Closing)
                {
                    Assert.False(body.Visible);
                    Assert.Equal(0, body.ContactDamage.Floor());
                }
            }
            else Assert.True(body.MarkedToRemove);

            var windows = new PowerPlantWindows();
            windows.Begin(sample.GetProperty("subtract").GetInt32());
            mask.CollectWindows(windows, 256, 224);
            var expected = sample.GetProperty("bands").EnumerateArray().Select(band =>
                new PowerPlantBand(band[2].GetInt32(), band[0].GetInt32(), band[3].GetInt32() + 1, band[1].GetInt32() + 1));
            var actual = windows.Bands.ToArray();
            Assert.Equal(expected, actual);
            int pixels = actual.Sum(b => (b.Right - b.Left) * (b.Bottom - b.Top));
            Assert.Equal(sample.GetProperty("protected").GetInt32(), pixels);
            total += pixels;
        }
        Assert.Equal(384290, total);
        Assert.True(mask.MarkedToRemove);
    }


    // X1 USA, da44bd2a docs/parity/cloud-reviews/linux-x1-light.json, hot.observations.
    // Hash each inclusive pair in display order (224 rows, FF/00 when inactive).
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HotarionDisplaysTheDeliveredPairThroughTheLastOwnerUpdate(bool restore)
    {
        var samples = new Dictionary<int, (int Dots, string Edges)>
        {
            [2694] = (1070, "14f92745c2e8ec7d797e80549d14cfba6b8b7fc336f16f1bd2c24f97a43614c3"),
            [2695] = (1070, "14f92745c2e8ec7d797e80549d14cfba6b8b7fc336f16f1bd2c24f97a43614c3"),
            [2696] = (1070, "14f92745c2e8ec7d797e80549d14cfba6b8b7fc336f16f1bd2c24f97a43614c3"),
            [2697] = (1364, "984d35157f5bc5417f39e9e1504e26c02efc05b097e130a641313fc3f465a1a9"),
            [2702] = (2834, "683df23eac1b5b34b03a3a1a99cb581afc88cc334e45acd30957cafb5b68b8ac"),
            [2718] = (7538, "d398a378922c20f231ea992306a52be8797c56855e12dd4cb68faf0ba26ffb08"),
            [2731] = (11360, "169b301ceebf2c5864797a797b761fa93949940c6b0f37302eb9aa3a12340a8f"),
            [2751] = (208, "3650e6ffbf9f024c4008d610b9f538176865801d87a2ff940cf291136d04d73e"),
            [2757] = (64, "cda5873c5546b84b4b66d5f4faa70ff191c6c095e5ca2527d885de142cbc1d1a"),
            [2758] = (40, "09b4b3dbf9d8f67efdc3f0b7edfadbea5679700e073f0c5ed961ad2e6be69e93"),
        };
        Prepare(typeof(Firefly));
        engine.Camera.SetOrigin((384, 384), false);
        // Translate the stable camera (1248,527) into the fixture's smaller world.
        Vector view = engine.Camera.LeftTop;
        Target().Origin = view + (128, 128);
        Firefly body = engine.Entities.Create<Firefly>(new { Origin = view + (278, 41) });
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn(); // 2683, first visit to $87:A45F
        var mask = Assert.Single(engine.Entities.OfType<LightMask>());
        mask.NotifySpawn();
        mask.PostSpawn();

        for (int frame = 2684; frame <= 2759; frame++)
        {
            mask.PreThink();
            if (frame < 2759) StepHotarion(body);
            mask.DoFrame();
            mask.PostThink();
            if (frame is 2692 or 2693 or 2694 or 2718)
            {
                int x = frame switch { 2692 => 224, 2693 => 218, 2694 => 212, _ => 68 };
                Assert.Equal(view + (x, 41), body.Origin);
                Assert.Equal(new Vector(-6, 0), body.Velocity);
                Assert.Equal(frame switch { 2692 => 0, 2693 => 2, _ => 4 }, body.OriginalControl.LightPhase);
            }

            if (frame == 2758)
            {
                Assert.False(body.OriginalControl.Alive);
                Assert.True(body.MarkedToRemove);
                Assert.False(mask.MarkedToRemove);
            }
            if (frame == 2759) Assert.True(mask.MarkedToRemove);

            var delivered = Read();
            Assert.Equal(delivered, Read()); // Rendering without advancing consumes nothing.
            if (frame <= 2693 || frame == 2759)
            {
                Assert.Empty(delivered);
                continue;
            }
            if (samples.TryGetValue(frame, out var sample))
            {
                var edges = new byte[448];
                for (int y = 0; y < 224; y++) edges[2 * y] = 255;
                int dots = 0;
                foreach (var band in delivered)
                {
                    for (int y = band.Top; y < band.Bottom; y++)
                    {
                        edges[2 * y] = (byte)band.Left;
                        edges[2 * y + 1] = (byte)(band.Right - 1);
                        dots += band.Right - band.Left;
                    }
                }
                Assert.Equal(sample.Dots, dots);
                Assert.Equal(sample.Edges, Convert.ToHexStringLower(SHA256.HashData(edges)));
            }
            if (frame == 2718)
            {
                Assert.Equal(96, body.OriginalControl.Left[56]);
                Assert.Contains(new PowerPlantBand(102, 56, 256, 58), delivered);
                Assert.Contains(new PowerPlantBand(107, 63, 256, 64), delivered);
                Assert.Contains(new PowerPlantBand(108, 64, 256, 65), delivered);
            }
            if (frame == 2758)
                Assert.Equal(new PowerPlantBand(0, 42, 40, 43), Assert.Single(delivered));

            if (restore && frame is 2718 or 2758)
            {
                int index = body.Index;
                LoadHotarionScene(WriteHotarionScene(true, false), true, 0);
                body = Assert.IsType<Firefly>(engine.Entities[index]);
                mask = Assert.Single(engine.Entities.OfType<LightMask>());
                Assert.Equal(delivered, Read());
            }
        }

        PowerPlantBand[] Read()
        {
            var windows = new PowerPlantWindows();
            windows.Begin(22);
            mask.CollectWindows(windows, 256, 224);
            return windows.Bands.ToArray();
        }
    }

    [Fact]
    public void HotarionDeliversBothPriorPairsWhenTheSharedGateOpens()
    {
        var (first, last, mask) = PrepareHotarionSave();
        mask.NotifySpawn();
        mask.PostSpawn();
        for (int visit = 2; visit <= 4; visit++)
        {
            mask.PreThink();
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var body in new[] { first, last }) { body.PreThink(); body.DoFrame(); body.PostThink(); }
            mask.DoFrame();
            mask.PostThink();
            var windows = new PowerPlantWindows();
            windows.Begin(22);
            mask.CollectWindows(windows, 256, 224);
            Assert.Equal(0x20, windows.MathSelect);
            var row = new bool[256];
            foreach (var band in windows.Bands)
                if (band.Top <= 110 && 110 < band.Bottom)
                    row.AsSpan(band.Left, band.Right - band.Left).Fill(true);
            // CPU trial, event 86 then 87. Visit 2 copies the last writer into
            // both work pairs. That copy is delivered on visit 3.
            for (int x = 0; x < 256; x++)
                Assert.Equal(visit == 3 ? x >= 235 : x <= 40 || x >= 235, row[x]);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PowerPlantDeliversThePreviousFixedColorBeforeAndAfterLateEffects(bool drawBeforeEffects)
    {
        foreach (var type in new[] { typeof(PowerPlantLight), typeof(PowerPlantPulse) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PowerPlantLight light = engine.Entities.Create<PowerPlantLight>();
        PowerPlantPulse pulse = engine.Entities.Create<PowerPlantPulse>();
        light.Alive = pulse.Alive = true;
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(PowerPlantLight).GetField("pulse", hidden)!.SetValue(light, engine.Entities.GetReferenceTo(pulse));
        Set("plantLights", new[] { light });
        var draw = typeof(BaseEngine).GetMethod("PreparePowerPlantLighting", hidden)!;
        pulse.Control.Initialize(false);
        for (int tick = 0; tick <= 48; tick++)
        {
            int oldColor = pulse.Control.Subtraction;
            light.PreThink();
            if (drawBeforeEffects) Check(oldColor);
            pulse.Control.Advance(true, false, false);
            Assert.Equal(System.Math.Min(22, tick / 2), light.Subtraction);
            Check(oldColor);
            Check(oldColor);
            if (tick != 44) continue;
            // As in advances 2645/2646, the pending 22 must not replace 21 on reload.
            int index = light.Index;
            LoadHotarionScene(WriteHotarionScene(true, false), true, 0);
            light = Assert.IsType<PowerPlantLight>(engine.Entities[index]);
            pulse = Assert.Single(engine.Entities.OfType<PowerPlantPulse>());
            Set("plantLights", new[] { light });
            Check(21);
        }
        light.Enabled = false;
        Check(0);

        void Check(int level)
        {
            draw.Invoke(engine, new object[] { XSharp.Graphics.Color.Black });
            var windows = Get<PowerPlantWindows>("plantWindows");
            Assert.Equal(level, windows.SubtractionFor(SnesColorLayer.Backdrop));
            Assert.Equal(level, windows.SubtractionFor(SnesColorLayer.Bg1));
            Assert.Equal(level, windows.SubtractionFor(SnesColorLayer.Bg2));
            Assert.Equal(0, windows.SubtractionFor(SnesColorLayer.ObjectHigh));
        }
    }
}
