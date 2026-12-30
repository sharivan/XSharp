using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0xAE)]
    [InlineData(0xAF)]
    [InlineData(0xB0)]
    [InlineData(0xB1)]
    [InlineData(0xB2)]
    [InlineData(0xB3)]
    public void SoleSolarTraceMapsEachFragmentToTheFirstDispatcher(int subtype)
    {
        var chip = new X2EnemyDebris { FragmentSubtype = (byte)subtype };
        var state = X2MovieActor(chip, new X2ActorDispatcher());
        Assert.Equal(0x2B, state.GetProperty("dispatch").GetInt32());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoleSolarTraceJoinsTheTwoLinksAndKeepsTheOldChargeAddressAfterReuse(bool seeker)
    {
        var body = SpawnSolarWithLinks();
        PrepareSlidameDestruction();
        body.HomingBurst = seeker;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
        for (int step = 1; step <= 154; step++)
            RunSolarVisit(body);
        var slots = new MovieSceneActors.Frame(engine);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), part => part.ReleasedQueue == 4);
        var charge = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), part => part.ReleasedQueue == 0);
        Assert.Equal(0x1818, Assert.Single(slots.OwnedSlots(stem)));
        Assert.Equal(0x1838, Assert.Single(slots.OwnedSlots(charge)));
        Assert.Equal(38, pool.FreeCount);
        for (int pass = 0; pass < 2; ++pass)
        {
            var details = X2MovieActor(body, dispatcher);
            Assert.Equal(0x1A, details.GetProperty("dispatch").GetInt32());
            Assert.Equal(0x0D18, details.GetProperty("ownedSlots")[0].GetInt32());
            var control = details.GetProperty("controller");
            Assert.Equal(2, control.GetProperty("routine").GetInt32());
            Assert.Equal(seeker, control.GetProperty("homingBurst").GetBoolean());
            Assert.Equal(stem.Index, control.GetProperty("stemIndex").GetInt32());
            Assert.Equal(charge.Index, control.GetProperty("chargeIndex").GetInt32());
            Assert.Equal(0, control.GetProperty("releasedChargeAddress").GetInt32());
            CheckLink(stem, false, 35);
            CheckLink(charge, true, 39);
            Assert.Equal(38, pool.FreeCount);
        }

        body.Health = 0;
        RunSolarVisit(body);
        var falling = X2MovieActor(body, dispatcher).GetProperty("controller");
        Assert.Equal(4, falling.GetProperty("routine").GetInt32());
        Assert.Equal(stem.Index, falling.GetProperty("stemIndex").GetInt32());
        Assert.Equal(-1, falling.GetProperty("chargeIndex").GetInt32());
        Assert.Equal(0x1838, falling.GetProperty("releasedChargeAddress").GetInt32());
        CheckLink(stem, false, 44);
        Assert.Equal(39, pool.FreeCount);
        RunSolarVisit(body);
        var reused = X2MovieActor(body, dispatcher).GetProperty("controller");
        Assert.Equal(-1, reused.GetProperty("chargeIndex").GetInt32());
        Assert.Equal(0x1838, reused.GetProperty("releasedChargeAddress").GetInt32());
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), item => item.NativeSlotAddress == 0x1838);
        Assert.Equal(0x2B, X2MovieActor(chip, dispatcher).GetProperty("dispatch").GetInt32());
        Assert.Equal(33, pool.FreeCount);

        void CheckLink(SoleSolarLink link, bool spark, int pose)
        {
            var details = X2MovieActor(link, dispatcher);
            Assert.Equal("effect", details.GetProperty("pool").GetString());
            Assert.Equal(0x10, details.GetProperty("dispatch").GetInt32());
            Assert.Equal(JsonValueKind.Null, details.GetProperty("ownedSlots").ValueKind);
            var control = details.GetProperty("controller");
            Assert.Equal(spark, control.GetProperty("charge").GetBoolean());
            Assert.Equal(pose, control.GetProperty("animationFrame").GetInt32());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoleSolarAdmissionStartsHiddenBeforeTheFirstHeadAndStemRequests(bool limited)
    {
        var body = SpawnSolarWithLinks(limited);
        Assert.False(body.Visible);
        Assert.Empty(engine.Entities.OfType<SoleSolarLink>());
        RunSolarVisit(body);
        Assert.True(body.Visible);
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>());
        Assert.False(stem.Visible);
        RunSolarVisit(body);
        Assert.True(stem.Visible);
    }

    [Fact]
    public void SoleSolarTraceFollowsTheCurrentCursorAcrossTheChargeLoopAndClosingVolley()
    {
        var body = SpawnSolarWithLinks();
        PrepareSlidameDestruction();
        body.HomingBurst = true;
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
        for (int visit = 1; visit <= 286; visit++)
        {
            RunSolarVisit(body);
            switch (visit)
            {
                case 1:
                    Cursor(body, 0xB066, 0, 7, 0x80);
                    Cursor(Part(false), 0xB168, 35, 8, 0x80);
                    break;
                case 141:
                    Cursor(body, 0xB097, 7, 22, 0x80);
                    break;
                case 142:
                    Cursor(body, 0xB09C, 7, 50, 0);
                    Cursor(Part(true), 0xB16D, 36, 4, 0);
                    break;
                case 170:
                    Cursor(Part(true), 0xB182, 43, 4, 0x80);
                    break;
                case 174:
                    Cursor(Part(true), 0xB16D, 36, 4, 0);
                    break;
                case 211:
                    Cursor(body, 0xB110, 16, 1, 1);
                    break;
                case 252:
                    Cursor(body, 0xB113, 16, 9, 0x80);
                    break;
                case 253:
                    Cursor(body, 0xB1AD, 16, 4, 0);
                    break;
                case 284:
                    Cursor(body, 0xB1BC, 7, 6, 0x80);
                    break;
                case 286:
                    Cursor(body, 0xB09C, 7, 50, 0);
                    break;
            }
        }

        SoleSolarLink Part(bool charge) => Assert.Single(engine.Entities.OfType<SoleSolarLink>(),
            item => !item.MarkedToRemove && item.ReleasedQueue == (charge ? 0 : 4));

        void Cursor(Entity actor, int address, int frame, int remaining, int flags)
        {
            var state = X2MovieActor(actor, dispatcher).GetProperty("controller");
            Assert.Equal(address, state.GetProperty("animationScript").GetInt32());
            Assert.Equal(frame, state.GetProperty("animationFrame").GetInt32());
            Assert.Equal(remaining, state.GetProperty("animationRemaining").GetInt32());
            Assert.Equal(flags, state.GetProperty("animationFlags").GetInt32());
        }
    }
}
