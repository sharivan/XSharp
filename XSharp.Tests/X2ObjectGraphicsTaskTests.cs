using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2ObjectGraphicsLoader ObserveX2Graphics(int stage, string game = "X2", bool originalMotion = true,
        bool earlyMotion = true, bool originalSlots = true)
    {
        var package = LevelPackageTests.Fixture();
        package["level.json"]["game"] = game;
        package["level.json"]["stageId"] = stage;
        using var archive = LevelPackageTests.Archive(package);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) stage);
        engine.UseOriginalObjectSlots = originalSlots;
        engine.PlayerPhysics = originalMotion ? PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.Legacy;
        engine.UpdatePlayerPhysicsBeforeActors = earlyMotion;
        var loader = new X2ObjectGraphicsLoader();
        engine.X2ObjectGraphicsTask = loader;
        return loader;
    }

    [Theory]
    [InlineData("X2", 3, true, true, true, true)]
    [InlineData("X2", 4, true, true, true, true)]
    [InlineData("X2", 7, true, true, true, true)]
    [InlineData("X2", 3, false, true, true, false)]
    [InlineData("X2", 3, true, false, true, false)]
    [InlineData("X2", 3, true, true, false, false)]
    [InlineData("X1", 3, true, true, true, false)]
    [InlineData("X3", 3, true, true, true, false)]
    public void X2ObjectGraphicsTaskUsesOnlyTheCurrentOriginalSlotStage(string game, int stage,
        bool originalMotion, bool earlyMotion, bool originalSlots, bool admitted)
    {
        var loader = ObserveX2Graphics(stage, game, originalMotion, earlyMotion, originalSlots);
        // The synthetic package contains only 0-0-0. Dispatch the streamed selector separately.
        Assert.False(engine.X2ObjectGraphicsBusy);
        engine.NotifyX2ObjectGraphicsRequest(2);
        Assert.Equal(admitted, loader.Phase == X2ObjectGraphicsPhase.Requested);
        Assert.Equal(admitted, engine.X2ObjectGraphicsBusy);
        if (admitted)
            Assert.Equal((stage, 2), (loader.Stage, loader.LoadSet));

        loader.Request(stage + 1, 1);
        Assert.False(engine.X2ObjectGraphicsBusy);
        loader.Request(stage, 0);
        Assert.Equal(admitted, engine.X2ObjectGraphicsBusy);
        engine.X2ObjectGraphicsTask = null;
        engine.NotifyX2ObjectGraphicsRequest(2);
        Assert.False(engine.X2ObjectGraphicsBusy);
        Assert.Equal(0, loader.LoadSet);
    }

    private static byte[] SeaCanthllerTestLoadSet()
    {
        // Synthetic stage table with one short compressed job and an
        // explicit upload yield. No original object data is needed.
        var image = new byte[0x2B * 0x8000];
        void Put(int bank, int address, params byte[] bytes) =>
            bytes.CopyTo(image, bank * 0x8000 + address - 0x8000);
        Put(0x2A, 0xB2D4, 8, 0, 10, 0, 12, 0, 14, 0, 16, 0, 16, 0, 16, 0, 16, 0,
            1, 0, 0x11, 0, 0, 0x40, 255);
        Put(6, 0x817A, 0, 0x84);
        Put(6, 0xFA06, 0, 0x80, 1, 16, 0);
        Put(1, 0x8000, 0x60, 42, 28, 1, 32, 1);
        Put(0x2A, 0xFB04, 0, 1);
        Put(0x2A, 0xFC02, 255, 1, 128);
        return image;
    }

    [Fact]
    public void SeaCanthllerPartsClaimSlotsButWaitForSlotOneBeforeFollowingOrAttacking()
    {
        // X2 USA $03:90D0 tests $0040, not the decoder's $F5. Native
        // stage 03 claims at 204, initializes at 218, follows at 219.
        // Use a shorter synthetic load here to vary the dispatch interval.
        var loader = ObserveX2Graphics(3);
        var image = SeaCanthllerTestLoadSet();
        void Visit(X2ObjectGraphicsPhase expected)
        {
            loader.PostDisplaySignal();
            loader.Visit(image);
            loader.DispatchDecoder();
            for (int i = 0; i < 128 && loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses; i++)
                loader.AdvanceDecoder();
            Assert.Equal(X2GraphicsDispatchBoundary.BetweenPasses, loader.DecoderBoundary);
            Assert.Equal(expected, loader.Phase);
        }

        var dispatcher = StartSeaCanthllerPool(0);
        engine.NotifyX2ObjectGraphicsRequest(0);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        body.ActiveEncounter!.Advance(400, false);
        CompleteSpawns();
        var pieces = engine.Entities.OfType<SeaCanthllerPart>().OrderBy(p => p.Index).ToArray();
        Assert.Equal(8, pieces.Length);
        var origins = pieces.Select(p => p.Origin).ToArray();
        void TickParts()
        {
            body.Origin += (2, 0);
            foreach (var part in pieces)
            {
                part.PreThink();
                part.DoFrame();
                part.PostThink();
            }
        }
        void CheckWaiting()
        {
            Assert.True(engine.X2ObjectGraphicsBusy);
            Assert.Equal(origins, pieces.Select(p => p.Origin).ToArray());
            Assert.Empty(engine.Entities.OfType<SeaCanthllerSearchlight>());
            foreach (var part in pieces)
            {
                Assert.False(part.Visible);
                Assert.False(part.CheckTouchingEntities);
                Assert.True(part.IgnoreShots);
                Assert.Equal((FixedSingle) 0, part.ContactDamage);
                Assert.True(dispatcher.AllocateLinkedEnemy(part, out _));
            }
        }

        CheckWaiting();
        Visit(X2ObjectGraphicsPhase.WaitingForDecoder);
        Assert.False(loader.DecoderBusy);
        TickParts();
        CheckWaiting();
        pieces[0].Break();
        Assert.Equal(6, (int) body.Health);
        Visit(X2ObjectGraphicsPhase.ScriptMarker);
        TickParts();
        CheckWaiting();
        Visit(X2ObjectGraphicsPhase.NextResource);
        TickParts();
        CheckWaiting();
        Visit(X2ObjectGraphicsPhase.Inactive);
        Assert.False(engine.X2ObjectGraphicsBusy);
        TickParts();
        Assert.Equal(origins, pieces.Select(p => p.Origin).ToArray());
        Assert.Empty(engine.Entities.OfType<SeaCanthllerSearchlight>());
        Assert.All(pieces, part =>
        {
            Assert.True(part.AcceptShots && part.CheckTouchingEntities);
            Assert.Equal((FixedSingle) 3, part.ContactDamage);
            Assert.False(part.Visible);
        });
        Assert.Equal(new[] { 72, 12, 30, 120, 24, 30, 40, 12 }, pieces.Select(p => (int) p.Health));

        // Once +$01 is two, another load cannot suspend the active routine.
        engine.NotifyX2ObjectGraphicsRequest(0);
        TickParts();
        Assert.Single(engine.Entities.OfType<SeaCanthllerSearchlight>());
        foreach (var part in pieces)
        {
            Assert.True(part.Visible);
            Assert.True(dispatcher.AllocateLinkedEnemy(part, out var slot));
            Assert.Equal(slot.ApplyFractions(body.PixelOrigin), part.Origin);
        }
    }
}
