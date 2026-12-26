using System.Reflection;

using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, CampaignContext Context, SoundChannel Music) SignalX3Victory(
        byte variant = 0, bool repeat = false, bool airborne = false)
    {
        // Deliberately short host animations exercise the controller's own clock.
        foreach (string name in new[] { "Victory", "PreTeleporting" })
            engine.GetSpriteSheetByName("X").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
        var (player, boss) = PrepareX3VictoryRoom(2);
        var manager = new CampaignGameManager("victory", [new LevelDefinition("stage", () => new MemoryStream())], "stage")
            { SourceGame = OriginalGame.X3 };
        manager.Context.NativeStageVariant = variant;
        if (repeat) manager.RecordMaverickDefeat(OriginalGame.X3, 2);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var channels = (List<SoundChannel>) typeof(BaseEngine)
            .GetField("soundChannels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;

        player.Visible = true;
        player.Origin = (engine.Camera.Left.Floor() + 127, player.Origin.Y);
        if (airborne)
        {
            player.Origin -= new Vector(0, 24);
            player.Fall();
            player.Static = true; // Hold the unsupported player through the room timeout.
        }
        engine.Camera.Top = player.Origin.Y.Floor() - 140;
        boss.Visit();
        Assert.Contains(2, manager.Context.DefeatedMavericks[OriginalGame.X3]);
        return (player, manager.Context, channels[3]);
    }

    // X3 USA $04:9DB7, $04:9DF4 and $04:9E20 independently test the
    // variant. The original pause-free room deadline is counted separately.
    [Theory]
    [InlineData(0, 0, 0, false, 252, 310, 318)]
    [InlineData(5, 5, 5, false, 36, 36, 44)]
    [InlineData(0, 0, 0, true, 36, 36, 44)]
    [InlineData(0, 5, 5, false, 252, 252, 260)]
    [InlineData(5, 0, 0, false, 36, 94, 102)]
    [InlineData(4, 5, 4, false, 252, 310, 318)]
    public void X3VictoryCountsTheDelayAndBothMarkersBeforeIntegratingTheRise(
        byte seed, byte command, byte expiry, bool repeat, int endWait, int depart, int rise)
    {
        var (player, context, music) = SignalX3Victory(seed, repeat);
        Assert.Null(engine.DelayedAction);
        Assert.Equal(0L, music.PlaybackRevision);
        var origin = player.Origin;
        Assert.Equal(140, origin.Y.Floor() - engine.Camera.Top.Floor());
        for (int visit = 1; visit <= rise + 20; visit++)
        {
            if (visit == 4) context.NativeStageVariant = command;
            if (visit == endWait) context.NativeStageVariant = expiry;
            player.Tick(Keys.RIGHT | Keys.JUMP, animate: true);
            Assert.Equal(visit >= 4 && command != 5 && !repeat ? 1L : 0L, music.PlaybackRevision);
            Assert.Equal(480 - visit, player.VictoryTimer);
            Assert.True(player.StageExitActive && player.Invincible && player.InputLocked);
            Assert.Equal(visit >= endWait && visit < depart, player.VictoryPosing);
            Assert.Equal(visit >= depart && visit < rise, player.State == PlayerState.PRE_TELEPORTING);
            Assert.Equal(visit >= rise, player.Teleporting);
            Assert.Equal(origin.X, player.Origin.X);
            Assert.Equal(origin.Y - FixedSingle.FromSubpixels(2726 * System.Math.Max(0, visit - rise)), player.Origin.Y);
            Assert.Equal(visit < 2 ? Vector.NULL_VECTOR : visit < rise
                ? new Vector(FixedSingle.FromSubpixels(376), 0)
                : new Vector(0, FixedSingle.FromSubpixels(-2726)), player.ControllerVelocity);
            Assert.Equal(visit < rise + 20, player.Visible);
            Assert.False(engine.FadingControl.Fading);
        }
        var outside = player.Origin;
        player.Tick(Keys.NONE); // $00:9DA2 runs after the negative status.
        Assert.Equal(outside, player.Origin);
        Assert.True(engine.FadingControl.Fading);
        player.Tick(Keys.NONE);
        Assert.Equal(outside, player.Origin);
    }

    [Theory]
    [InlineData(-65, 0, false)]
    [InlineData(-64, 0, true)]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, -65, false)]
    [InlineData(0, -64, true)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    public void X3VictoryTestsBothIntegerViewportEdgesAfterTheMovement(int x, int y, bool inside)
    {
        var (player, _, _) = SignalX3Victory(5);
        for (int i = 0; i < 44; i++)
            player.Tick(Keys.NONE);
        var target = new Vector(engine.Camera.Left.Floor() + x + FixedSingle.FromSubpixels(255),
            engine.Camera.Top.Floor() + y + FixedSingle.FromSubpixels(255));
        player.Origin = target + (0, FixedSingle.FromSubpixels(2726));
        player.Tick(Keys.NONE);
        Assert.Equal(target, player.Origin);
        Assert.Equal(inside, player.Visible);
        player.Tick(Keys.NONE);
        Assert.Equal(!inside, engine.FadingControl.Fading);
    }

    [Fact]
    public void X3VictoryRoomTimeoutSkipsTheLastPlayerDispatch()
    {
        var (player, _, music) = SignalX3Victory(airborne: true);
        var origin = player.Origin;
        for (int visit = 1; visit <= 479; visit++)
            player.Tick(Keys.NONE);
        Assert.Equal(1, player.VictoryTimer);
        Assert.False(engine.FadingControl.Fading);
        player.Static = false;
        player.Tick(Keys.NONE);
        Assert.Equal(0, player.VictoryTimer);
        Assert.Equal(origin, player.Origin);
        Assert.False(engine.FadingControl.Fading || player.TeleportSequenceActive);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.True(engine.FadingControl.Fading);
        Assert.Equal(0L, music.PlaybackRevision);
    }

    private sealed class X3VictorySourceFactAttribute : FactAttribute
    {
        public X3VictorySourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the reviewed X3 source.";
        }
    }

    [X3VictorySourceFact]
    public void X3VictoryMarkersAndMotionAgreeWithTheUsaRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(480, rom.Number(0x009C92) | rom.Number(0x009C96) << 8);
        Assert.Equal(376, rom.Number(0x049D74, 2));
        Assert.Equal(64, rom.Number(0x06B2C4));
        Assert.Equal(32, rom.Number(0x049DD5));
        Assert.Equal(248, rom.Number(0x049DDD));
        Assert.Equal(2726, rom.Number(0x049E7D, 2));
        int table = rom.Number(0x3F8000, 3);
        int FirstTerminalVisit(int selector)
        {
            int address = table + rom.Number(table + 2 * selector, 2);
            int visit = 1; // $04:9E4A / $04:9E68 read the flags before stepping.
            for (int i = 0; i < 16; i++, address += 3)
            {
                if ((rom.Number(address + 1) & 0x80) != 0) return visit;
                visit += rom.Number(address);
            }
            throw new InvalidDataException("Missing terminal animation marker.");
        }
        Assert.Equal(58, FirstTerminalVisit(0x84));
        Assert.Equal(8, FirstTerminalVisit(0x7F));
    }
}
