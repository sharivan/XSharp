using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 217, 0xD875, 0x109C)]
    [InlineData(11, 222, 0xE285, 0xF373)]
    public void SeaCanthllerGraphicsYieldChangesBeamAcquisitionAndGateRandomDraws(
        int markers, int acquisition, ushort acquisitionSample, ushort finalSeed)
    {
        // X2 USA stage 03, native frame log SHA-256
        // 273EAA00A2BC46BDFFCFF3A460F54CCD359117700DC35DDA4156448C0FA21565.
        // $03:90D0 gates part 1. $03:9301 then draws once per narrow
        // sweep update. Count dispatched logic visits from the slot claim.
        // Eleven synthetic transfer markers reproduce the observed pending
        // interval. The shorter job exercises an independent acquisition.
        var loader = ObserveX2Graphics(3);
        byte[] image = SeaCanthllerTestLoadSet();
        int cursor = 0x2A * 0x8000 + 0xFC02 - 0x8000;
        for (int i = 0; i < markers; i++)
        {
            image[cursor++] = 255;
            image[cursor++] = 1;
            image[cursor++] = (byte) (i + 1 == markers ? 128 : 0);
        }

        void VisitSlotOne()
        {
            loader.PostDisplaySignal();
            loader.Visit(image);
            loader.DispatchDecoder();
            for (int i = 0; i < 128 && loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses; i++)
                loader.AdvanceDecoder();
            Assert.Equal(X2GraphicsDispatchBoundary.BetweenPasses, loader.DecoderBoundary);
        }

        var dispatcher = StartSeaCanthllerPool(0);
        dispatcher.AlignLogicClock(178);
        engine.NotifyX2ObjectGraphicsRequest(0);
        // Move the encounter up 64 map rows. Before X reaches the camera,
        // the wide beam cannot acquire. Keep the gate's landing position
        // throughout this isolated body/part test.
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((400, 239), false);
        Target().Origin = (313, 239);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var encounter = body.ActiveEncounter!;
        var route = encounter.Route;
        route.Reset((FixedSingle.FromPixelsAndSubPixels(384, 231), FixedSingle.FromPixelsAndSubPixels(192, 45)));
        body.Origin = route.Origin;
        encounter.Advance(313, false);
        CompleteSpawns();
        var beam = Assert.Single(engine.Entities.OfType<SeaCanthllerPart>(), p => p.Part == 1);
        VisitSlotOne();
        engine.RNG.UpdateSeed(0x04A9);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 257; visit++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            engine.RNG.NextValue();
            route.Advance(313, dispatcher.CurrentLogicCounter, engine.RNG.NextValue, false);
            body.Origin = route.Origin;
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
            CompleteSpawns();
            if (engine.X2ObjectGraphicsBusy)
                VisitSlotOne();

            if (visit == 216)
            {
                Assert.Equal(40, route.AttackCooldown);
                Assert.Equal(0xDB7E, engine.RNG.Value);
            }
            if (visit == 222)
                Assert.Equal(acquisitionSample, engine.RNG.Value);
            if (visit == 223)
                Assert.Equal(34, route.AttackCooldown);
            Assert.Equal(visit == acquisition ? 0x40 : 0, route.Attack);
        }
        Assert.Equal(0, route.AttackCooldown);
        Assert.Equal(finalSeed, engine.RNG.Value);
    }
}
