using System.Security.Cryptography;
using XSharp.Bosses.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1StormEagleControlTests
{
    private static readonly StormEagleInput Input = new(new Vector(400, 230), new Vector(256, 128));
    private static ushort UnexpectedRandom() => throw new InvalidOperationException("Unexpected draw.");

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned local X1 source.";
        }
    }

    [SourceRomFact]
    public void X1StormEagleRoomDispatchDecisionWeightsAndMarkersMatchTheSuppliedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        string Hash(int address, int length) => Convert.ToHexString(SHA256.HashData(rom.Read(address, length)));
        Assert.Equal("B4F3B629C02E7D3F4449FC1F1522D2936BB709F674BD107E8A51A66C7FE6F722", Hash(0x87FD4F, 0x78));
        Assert.Equal(StormEagleRoomControl.BossId, (int)rom.Read(0x87FDBB, 1)[0]);
        Assert.Equal(0xFB61, rom.Number(0x80F8F3 + StormEagleRoomControl.BossId * 2, 2));
        Assert.Equal(0x87D85C, rom.Number(0x80FB62, 3));
        Assert.Equal("4BFFB8DD1EC095297B3C6BE35C3BE7D4608C0097291C1CE2DA71420BABDD7C38", Hash(0x87D85C, 0x637));
        Assert.Equal("62B8F3E93EB61C9E26CCF4828BA0FAD11C3F786518DFCAB5A5D7D7D74FB88BD9", Hash(0xAFDB1B, 0xAF));
        foreach (var previous in Enum.GetValues<StormEagleAttack>())
        {
            var row = rom.Read(0x86D41B + (int)previous * 4, 4);
            int draw = 0;
            for (int action = 3; action >= 0; action--)
                for (int i = 0; i < row[action]; i++)
                    Assert.Equal((StormEagleAttack)action, StormEagleControl.SelectAttack(previous, (ushort)draw++));
            Assert.Equal(32, draw);
        }
    }

    [Theory]
    [InlineData(7040, false, 7008)]
    [InlineData(4224, true, 4192)]
    public void Event20SkipsLateAdmissionAndRetriesOnlyAfterAlignment(int entrance, bool refight, int left)
    {
        var room = new StormEagleRoomControl();
        room.Initialize(entrance, refight);
        Assert.Equal(StormEagleRoomEvent.Retire, room.Advance(entrance + 1, left, true));
        room.Initialize(entrance, refight);
        Assert.Equal(StormEagleRoomEvent.None, room.Advance(entrance, left, true));
        Assert.Equal(StormEagleRoomEvent.None, room.Advance(entrance, left, true));
        Assert.Equal(StormEagleRoomEvent.HoldPlayer, room.Advance(entrance + 1, left - 1, true));
        Assert.Equal(left, room.RequestedLeft);
        Assert.Equal(refight ? (int?)null : 47, room.RequestedTop);
        Assert.Equal(StormEagleRoomEvent.None, room.Advance(entrance + 2, left - 1, true));
        Assert.Equal(StormEagleRoomEvent.None, room.Advance(entrance + 2, left, false));
        Assert.Equal(StormEagleRoomEvent.SpawnBoss, room.Advance(entrance + 2, left, true));
        Assert.Equal(StormEagleRoomEvent.None, room.Advance(entrance + 2, left, true));

        room.Initialize(entrance, refight);
        room.Advance(entrance, left, true);
        Assert.Equal(StormEagleRoomEvent.HoldPlayer | StormEagleRoomEvent.SpawnBoss,
            room.Advance(entrance + 1, left, true));
    }

    [Fact]
    public void ClearedStageSkipsTheActorButTheRefightCountsItsFirstUpdate()
    {
        var body = new StormEagleControl();
        var cleared = Input with { AlreadyCleared = true };
        body.Initialize(false);
        Assert.Equal(0, body.Advance(cleared, UnexpectedRandom).Music);
        Assert.Equal(StormEaglePhase.Retired, body.Phase);
        body.Initialize(true);
        Assert.Equal(0x2E, body.Advance(cleared, UnexpectedRandom).Music);
        Assert.Equal(59, body.Timer);
        Assert.Equal(StormEaglePhase.EntryDelay, body.Phase);
    }

    private static StormEagleStep Run(StormEagleControl body, int updates)
    {
        StormEagleStep step = default;
        for (int i = 0; i < updates; i++)
            step = body.Advance(Input, UnexpectedRandom);
        return step;
    }

    private static StormEagleControl Start(bool refight = false)
    {
        var body = new StormEagleControl();
        body.Initialize(refight, new Vector(0.25, 0.5));
        Run(body, 60);
        Assert.Equal(StormEaglePhase.Entrance, body.Phase);
        Run(body, 1);
        Assert.Equal(new Vector(464.25, 128.5), body.Origin);
        Assert.Equal(new Vector(0, 1), body.StoredVelocity);
        Assert.Equal(0x58, Run(body, 26).Sound);
        Run(body, 73);
        body.Advance(Input, UnexpectedRandom, position => position);
        Assert.Equal(new Vector(464.25, 228.5), body.Origin);
        Assert.Equal(11, body.Selector);
        Run(body, 46);
        Assert.Equal(StormEaglePhase.Landing, body.Phase);
        Run(body, 1);
        Assert.Equal(StormEaglePhase.Filling, body.Phase);
        for (int i = 1; i <= 62; i++)
            Assert.Equal(i % 2 == 1, Run(body, 1).HealthTick);
        Assert.Equal(31, body.Health);
        var full = Run(body, 1);
        Assert.Equal(32, body.Health);
        Assert.True(full.ChangeCameraBounds);
        Assert.Equal(0x0C, full.Sound);
        Assert.Equal(0x1E, full.Music);
        Assert.Equal((0, 512), (body.MinCameraX, body.MaxCameraX));
        Assert.False(Run(body, 29).ReleasePlayer);
        Assert.True(Run(body, 1).ReleasePlayer);
        Assert.Equal(StormEaglePhase.BeginAttack, body.Phase);
        return body;
    }

    [Theory]
    [InlineData(0, 120)]
    [InlineData(1, 240)]
    [InlineData(2, 360)]
    [InlineData(3, 240)]
    public void WindUsesTheFacingAndHeightGatesAndSeparateEffectClock(int draw, int duration)
    {
        var body = Start();
        body.Advance(Input, () => (ushort)draw);
        Assert.Equal(duration, body.Timer);
        Assert.Equal(-2, body.Advance(Input with { Player = new Vector(400, 243.75) }, UnexpectedRandom).PlayerShiftX);
        Assert.Equal(0, body.Advance(Input with { Player = new Vector(400, 244) }, UnexpectedRandom).PlayerShiftX);
        var effect = body.Advance(Input with { Player = new Vector(464, 230) }, UnexpectedRandom);
        Assert.Equal(0, effect.PlayerShiftX);
        Assert.Equal(StormEagleEmission.WindEffect, effect.Request);
        Assert.Equal(new Vector(464, 254), effect.RequestOrigin);
        Assert.Equal(0x59, Run(body, 15).Sound);
        Run(body, duration - 18);
        Assert.Equal(StormEaglePhase.WindRest, body.Phase);
        Assert.Equal(40, body.Timer);
    }

    private static StormEagleControl ChooseAfterWind(ushort draw)
    {
        var body = Start();
        body.Advance(Input, () => 0);
        Run(body, 159);
        body.Advance(Input, () => draw);
        Assert.Equal(StormEaglePhase.BeginAttack, body.Phase);
        return body;
    }

    [Fact]
    public void FinalHitSeesTheMovedBodyAndKeepsThePendingMarker()
    {
        var body = ChooseAfterWind(1);
        Run(body, 1);
        var start = body.Origin;
        body.Advance(Input, UnexpectedRandom, afterMotion: step =>
        {
            Assert.Equal(start + (0, -1), body.Origin);
            Assert.Equal(7, body.ReceiverRow);
            return 29;
        });
        Assert.Equal(29, body.Health);
        Assert.Equal(59, body.HitCooldown);
        Run(body, 89 + 77);
        var lethal = body.Advance(Input, UnexpectedRandom, afterMotion: step =>
        {
            Assert.Equal(StormEagleEmission.Egg, step.Request);
            Assert.Equal(StormEaglePhase.EggRelease, body.Phase);
            return 0;
        });
        Assert.True(lethal.StartDefeat && lethal.HitCue);
        Assert.Equal(StormEagleEmission.Egg, lethal.Request);
        Assert.Equal(StormEaglePhase.Defeat, body.Phase);
        Assert.Equal(0, body.Health);
    }

    [Fact]
    public void TornadoIsRequestedOnceEvenIfTheHostDoesNotAllocateIt()
    {
        var body = ChooseAfterWind(10);
        Run(body, 1);
        Assert.Equal(3, body.Selector);
        Run(body, 15);
        var marker = Run(body, 1);
        Assert.Equal(StormEagleEmission.Tornado, marker.Request);
        Assert.Equal(new Vector(425, 218), marker.RequestOrigin);
        for (int i = 17; i < 180; i++)
            Assert.Equal(StormEagleEmission.None, Run(body, 1).Request);
        body.Advance(Input, () => 6);
        Assert.Equal(StormEagleAttack.Dive, body.Attack);
    }

    [Fact]
    public void EggReleaseKeepsItsFacingAcrossTheMarkerAndWaitsTwentyUpdates()
    {
        var body = ChooseAfterWind(9);
        Run(body, 91);
        Assert.Equal(StormEaglePhase.EggRelease, body.Phase);
        Assert.Equal(new Vector(464.25, 138.5), body.Origin);
        Run(body, 77);
        var marker = body.Advance(Input with { Player = new Vector(540, 240) }, UnexpectedRandom);
        Assert.Equal(StormEagleEmission.Egg, marker.Request);
        Assert.Equal(new Vector(446, 132), marker.RequestOrigin);
        Assert.False(marker.RequestFacesRight);
        Run(body, 11);
        Assert.Equal(20, body.Timer);
        Assert.Equal(StormEaglePhase.EggRecovery, body.Phase);
        Run(body, 19);
        body.Advance(Input, () => 18);
        Assert.Equal(StormEagleAttack.Dive, body.Attack);
    }

    [Theory]
    [InlineData(0, 550.25, -4)]
    [InlineData(1, 250.25, 4)]
    public void OneDiveUsesTheSampledHeightAndRetainsHorizontalSpeedOnVerticalReturn(
        int side, double diveX, int velocity)
    {
        var body = ChooseAfterWind(14);
        body.Advance(Input, () => 3);
        Assert.Equal(0, body.PendingDives);
        Run(body, 98);
        Assert.Equal(StormEaglePhase.Climb, body.Phase);
        var dive = body.Advance(Input, () => (ushort)side);
        Assert.Equal(0x0E, dive.Sound);
        Assert.Equal(new Vector(diveX, 80), body.Origin);
        Assert.Equal(new Vector(velocity, 4), body.StoredVelocity);
        Run(body, 79);
        Assert.Equal(StormEaglePhase.Dive, body.Phase);
        Run(body, 1);
        Assert.Equal(StormEaglePhase.BelowScreen, body.Phase);
        Run(body, 40);
        Assert.Equal(new Vector(velocity, 1), body.StoredVelocity);
        var x = body.Origin.X;
        Run(body, 112);
        Assert.Equal(new Vector(x, 192), body.Origin);
        Assert.Equal(24, body.Timer);
        Run(body, 23);
        body.Advance(Input, () => 28);
        Assert.Equal(StormEagleAttack.Wind, body.Attack);
    }

    [Fact]
    public void RepeatedDiveRestoresTheHiddenCountAndDoesNotRedrawTheBatchLength()
    {
        var body = ChooseAfterWind(29);
        var random = new Queue<ushort>([4, 3]);
        body.Advance(Input, random.Dequeue);
        Assert.Empty(random);
        Assert.Equal(8, body.PendingDives);
        Run(body, 98);
        body.Advance(Input, () => 1);
        Run(body, 80);
        Run(body, 39);
        var restored = BossSnapshot.Restore(body);
        foreach (var eagle in new[] { body, restored })
        {
            Run(eagle, 2);
            Assert.Equal(7, eagle.PendingDives);
            Assert.Equal(StormEaglePhase.Climb, eagle.Phase);
            Assert.Equal(new Vector(570.25, 80), eagle.Origin);
        }
    }

    [Fact]
    public void WeaponPassRunsAfterActionAndRefightWaitsForTheCommonDefeatResult()
    {
        var body = Start(refight: true);
        var first = body.Advance(Input with { HealthAfterHit = 28 }, () => 0);
        Assert.True(first.HitCue);
        Assert.Equal(59, body.HitCooldown);
        Assert.Equal(5, body.ReceiverRow);
        Assert.False(body.Advance(Input with { HealthAfterHit = 27 }, UnexpectedRandom).HitCue);
        Run(body, 58);
        Assert.Equal(7, body.ReceiverRow);
        var lethal = body.Advance(Input with { HealthAfterHit = 0 }, UnexpectedRandom);
        Assert.True(lethal.StartDefeat);
        Assert.Equal(10, body.Selector);
        Assert.Equal(StormEaglePhase.Defeat, body.Phase);
        var done = body.Advance(Input with { DefeatFinished = true }, UnexpectedRandom);
        Assert.Equal(StormEaglePhase.Retired, body.Phase);
        Assert.True(done.ChangeCameraBounds);
        Assert.Equal((0x0D00, 0x1200), (body.MinCameraX, body.MaxCameraX));
    }

    [Theory]
    [InlineData(StormEagleAttack.Wind, 10, 4, 16, 2)]
    [InlineData(StormEagleAttack.Dive, 16, 10, 2, 4)]
    [InlineData(StormEagleAttack.Tornado, 6, 0, 10, 16)]
    [InlineData(StormEagleAttack.Egg, 2, 16, 4, 10)]
    public void EachSelectionRowConsumesTheFiveLowBitsInDescendingActionOrder(
        StormEagleAttack previous, int eggs, int tornadoes, int dives, int winds)
    {
        var expected = Enumerable.Repeat(StormEagleAttack.Egg, eggs)
            .Concat(Enumerable.Repeat(StormEagleAttack.Tornado, tornadoes))
            .Concat(Enumerable.Repeat(StormEagleAttack.Dive, dives))
            .Concat(Enumerable.Repeat(StormEagleAttack.Wind, winds)).ToArray();
        for (ushort draw = 0; draw < 32; draw++)
        {
            Assert.Equal(expected[draw], StormEagleControl.SelectAttack(previous, draw));
            Assert.Equal(expected[draw], StormEagleControl.SelectAttack(previous, (ushort)(0xFFE0 | draw)));
        }
    }
}
