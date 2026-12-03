using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static IEnumerable<object[]> SaberNeonWindows =>
        from upward in new[] { false, true } from recovery in new[] { false, true }
        from offset in Enumerable.Range(-2, 7) select new object[] { upward, recovery, offset };

    [Theory, MemberData(nameof(SaberNeonWindows))]
    public void SaberNeonMatchesOriginalFreeFlightAndItsWiderHeldJumpWindow(bool upward, bool recovery, int offset)
    {
        string name = (upward ? "up" : "horizontal") + (recovery ? "-recovery-" : "-dash-") + offset;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x3-saber-neon.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == name).ToArray();
        int N(string[] row, int i) => int.Parse(row[i], System.Globalization.CultureInfo.InvariantCulture);
        Vector Position(string[] row) => new(FixedSingle.FromSubpixels(N(row, 7)), FixedSingle.FromSubpixels(N(row, 8)));
        Vector Velocity(string[] row) => new(FixedSingle.FromSubpixels(N(row, 9)), FixedSingle.FromSubpixels(-N(row, 10)));
        var player = PrepareSaberNeonHost();
        var translation = Position(rows[0]) - player.Origin;
        player.Velocity = Velocity(rows[0]);
        player.SetAirSpeed(FixedSingle.FromSubpixels(N(rows[0], 11)));
        player.RestoreArmorAirDash(new(recovery ? ArmorAirDashPhase.Recovery : ArmorAirDashPhase.Dash,
            true, !recovery, 13, 0, player.Velocity, Vector.NULL_VECTOR, OriginalGame.X3, upward));
        player.RestoreNativeBusterCharge(new(80, 12, 1, 1, 8, 0, 0, 1));
        player.PushKeys(SaberTraceKeys(N(rows[0], 4)));
        foreach (var row in rows.Skip(1))
        {
            player.Tick(SaberTraceKeys(N(row, 4)));
            Assert.True(player.SaberSlashing, name + "/" + row[1]);
            Assert.Equal(Position(row), player.Origin + translation);
            Assert.Equal(Velocity(row), player.Velocity);
            Assert.Equal(FixedSingle.FromSubpixels(N(row, 11)), player.AirSpeed);
        }
        Assert.InRange(rows.Length, 14, 22); // The source window ends before its floor clips motion.
        var firstMoving = rows.Single(row => N(row, 1) == 26);
        Assert.Equal(offset <= 2, N(firstMoving, 10) > 0);
        player.Tick(Keys.RIGHT | Keys.JUMP); // release Dash before another edge
        player.Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
        Assert.False(player.AirDashing); // The active slash still owns movement.
        Assert.True(player.SaberSlashing);
    }

    [Theory, InlineData(false), InlineData(true)]
    public void WeaponSelectionCancelsSaberAndAllowsTheNextAirDashWithoutCyclingTwice(bool fromInput)
    {
        var player = PrepareSaberNeonHost();
        engine.RegisterSpecialWeapon(new("test", "Test", 28, 1), _ => true);
        Assert.True(engine.TryUnlockWeapon("test"));
        player.RestoreNativeBusterCharge(new(80, 12, 1, 1, 8, 0, 0, 1));
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 13, 0,
            new(ArmorAirDashControl.Speed, 1), Vector.NULL_VECTOR, OriginalGame.X3));
        player.SetAirSpeed(ArmorAirDashControl.Speed);
        player.Tick(Keys.SHOT | Keys.RIGHT | Keys.DASH);
        Assert.True(player.SaberSlashing);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        if (fromInput)
            player.Tick(Keys.RIGHT | Keys.JUMP | Keys.RWS | Keys.DASH);
        else
        {
            Assert.True(engine.TrySelectWeapon("test"));
            player.Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
        }
        Assert.False(player.SaberSlashing);
        Assert.Equal("test", engine.SelectedSpecialWeapon?.Id);
        Assert.True(player.AirDashing);
    }

    [Fact]
    public void AcceptedHurtCancelsTheSaberBeforeSelectingKnockback()
    {
        var player = PrepareSaberNeonHost();
        typeof(Player).GetMethod("BeginSaber", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(player, null);
        Assert.True(player.SaberSlashing);
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        player.DoHurtAnimation(Direction.LEFT);
        Assert.False(player.SaberSlashing);
        Assert.True(player.TakingDamage);
        Assert.False(player.NativeArmFallRemainder);
        Assert.Equal(player.Physics.RecoilSpeedY, player.Velocity.Y);
    }

    [Theory, InlineData(false), InlineData(true)]
    public void UpgradedArmsRetainTheSaberNeonWindowAfterBothStocksAreConsumed(bool enhanced)
    {
        var player = PrepareSaberNeonHost();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, enhanced));
        player.RestoreNativeBusterCharge(new(201, 12, 1, 1, 8, 0, 0, 128));
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 13, 0,
            new(ArmorAirDashControl.Speed, 1), Vector.NULL_VECTOR, OriginalGame.X3));
        player.SetAirSpeed(ArmorAirDashControl.Speed);
        player.Tick(Keys.SHOT | Keys.RIGHT | Keys.DASH);
        Assert.True(player.SaberSlashing);
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(0, player.NativeBusterChargeState.SaberStored);
        Assert.False(engine.TrySelectWeapon("unavailable"));
        Assert.True(player.SaberSlashing);
        player.Tick(Keys.RIGHT);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.Equal(FixedSingle.FromSubpixels(-0x513), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(0x178), player.AirSpeed);
    }

    private Probe PrepareSaberNeonHost()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("saber-neon", new LevelDefinition("test", () => new MemoryStream())));
        var player = PrepareSaberContactHost();
        engine.PlayerProfile = PlayerProfile.X3;
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        engine.PlayerHasZSaber = true;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName",
            BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        names[BaseEngine.SaberPlayerSheet] = names[BaseEngine.SaberWeaponSheet];
        player.ClearFloorContact(); player.Fall(); player.Origin = (128, 240);
        return player;
    }

    private static Keys SaberTraceKeys(int pad) => Keys.NONE |
        ((pad & 1) != 0 ? Keys.JUMP : 0) | ((pad & 2) != 0 ? Keys.DASH : 0) |
        ((pad & 4) != 0 ? Keys.RIGHT : 0) | ((pad & 8) != 0 ? Keys.SHOT : 0) |
        ((pad & 16) != 0 ? Keys.UP : 0);
}
