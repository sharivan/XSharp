using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareSaberSlots(int free)
    {
        var manager = new DemoGameManager("saber-test", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareSaberContactHost();
        player.Origin = (128.875, 112.25);
        player.Direction = Direction.RIGHT;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 64, 192], [0, 1, 0, 0, 0, 0, 128, 16]]);
        var slots = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 9; i++)
        {
            Assert.True(slots.TryAllocate(1000 + i, out _));
            slots.WriteRetainedByte(1000 + i, 0x3A, 60);
            slots.WriteRetainedWord(1000 + i, 0x20, 0xBA32);
        }
        for (int i = 0; i < free; i++)
            slots.Release(1000 + i, i == 0 ? new Vector(0.25, 0.75) : new Vector(0.5, 0.0625));
        return player;
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(2, true)]
    public void SaberUsesOneRecordPerPartAndNeverRetriesAFailedWave(int free, bool air)
    {
        var player = PrepareSaberSlots(free);
        var slots = engine.X3WeaponPool().Pool;
        var action = new X3SaberActionControl();
        action.Begin(air);
        typeof(Player).GetField("saberAction", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, action);
        action.Step(false, !air, true);
        Assert.Equal(free > 0, engine.SpawnSaberWeapon(player, false, player.Origin, player.Direction));
        if (free == 0)
        {
            Assert.Empty(engine.Entities.OfType<X3SaberWeapon>());
            return;
        }
        var sword = Assert.Single(engine.Entities.OfType<X3SaberWeapon>());
        Assert.Equal(free - 1, slots.FreeCount);
        sword.NotifySpawn();
        sword.PostSpawn();
        int first = air ? 0xB827 : 0xB817;
        for (int tick = 1; tick <= 11; tick++)
        {
            if (tick > 1)
            {
                player.Origin += (1, 0);
                AdvanceSpecialSlot(sword);
            }
            Assert.Equal(player.PixelOrigin + new Vector(0.25, 0.75), sword.Origin);
            Assert.Equal(first + System.Math.Min(tick / 2, 3) * 4, slots.ReadRetainedWord(sword.Index, 0x20));
            Assert.Equal(tick >= 9 ? 1 : 0, slots.ReadRetainedByte(sword.Index, 0x3A));
            Assert.Equal(tick < 8, sword.Damage > 0);
            if (tick == 9 && free == 1) slots.Release(1001, (0.5, 0.0625));
        }
        var waves = engine.Entities.OfType<X3SaberWeapon>().Where(w => w.Wave);
        if (free == 1) Assert.Empty(waves);
        else
        {
            var wave = Assert.Single(waves);
            wave.NotifySpawn();
            wave.PostSpawn();
            // $01:8E07 reads the blade's previous X before $01:8D9D copies X's position.
            Assert.Equal(new Vector(167.5, 112.0625), wave.Origin);
            Assert.Equal(0xB85F, slots.ReadRetainedWord(wave.Index, 0x20));
            Assert.Equal(0, slots.ReadRetainedByte(wave.Index, 0x3A));
            AdvanceSpecialSlot(wave);
            Assert.Equal(new Vector(175.5, 112.0625), wave.Origin);
        }
        AdvanceSpecialSlot(sword);
        Assert.False(sword.Visible);
        Assert.True(slots.TryGetOwnedSlot(sword.Index, out _));
        AdvanceSpecialSlot(sword);
        Assert.False(slots.TryGetOwnedSlot(sword.Index, out _));
        Assert.True(slots.TryAllocate(1050, out var reused));
        Assert.Equal(0x10D8, reused.Address);
        Assert.Equal(64, reused.FractionX);
        Assert.Equal(192, reused.FractionY);
        Assert.Equal(first + 12, slots.ReadRetainedWord(1050, 0x20));
        Assert.Equal(1, slots.ReadRetainedByte(1050, 0x3A));
    }

    [Fact]
    public void SaberWaveUsesPreviousSubmissionAndHoldsItsRecordAfterReflection()
    {
        var player = PrepareSaberSlots(1);
        var slots = engine.X3WeaponPool().Pool;
        Assert.True(engine.SpawnSaberWeapon(player, true, (128, 0), Direction.RIGHT));
        var wave = Assert.Single(engine.Entities.OfType<X3SaberWeapon>());
        wave.NotifySpawn();
        wave.PostSpawn();
        engine.Camera.LeftTop = (0, 64);
        Assert.Equal(64, engine.Camera.Top.Floor());
        AdvanceSpecialSlot(wave);
        Assert.Equal(new Vector(168.25, 0.75), wave.Origin);
        Assert.True(wave.Visible);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        void Set(string name, object value) =>
            typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
        wave.Reflect();
        Assert.False(wave.Visible);
        Assert.Equal(0, wave.Damage.Floor());
        Assert.Equal(0, slots.FreeCount);
        AdvanceSpecialSlot(wave);
        Assert.Equal(1, slots.FreeCount);
    }

    [Theory]
    [InlineData(-32, true)]
    [InlineData(-33, false)]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void SaberWaveUsesNativeVerticalMarginAndReleasesOnNextDispatch(int y, bool inRange)
    {
        var player = PrepareSaberSlots(1);
        var slots = engine.X3WeaponPool().Pool;
        Assert.True(engine.SpawnSaberWeapon(player, true, (128, y), Direction.RIGHT));
        var wave = Assert.Single(engine.Entities.OfType<X3SaberWeapon>());
        wave.NotifySpawn();
        wave.PostSpawn();
        AdvanceSpecialSlot(wave);
        Assert.Equal(inRange ? 168 : 160, wave.Origin.X.Floor());
        Assert.Equal(inRange, wave.Visible);
        Assert.Equal(0, slots.FreeCount);
        AdvanceSpecialSlot(wave);
        Assert.Equal(inRange ? 0 : 1, slots.FreeCount);
    }
}
