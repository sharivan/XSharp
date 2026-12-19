using System.Security.Cryptography;
using XSharp.Tools.Enemies;
using XSharp.Bosses.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FlameMammothControlTests
{
    private static readonly MammothInput Player = new(120, 112);
    private static readonly MammothInput Floor = Player with { Terrain = new(Ground: true, Y256: 160 << 8) };

    private static void Tick(FlameMammothControl body, int count, MammothInput? input = null)
    {
        for (int i = 0; i < count; i++)
            body.Advance(input ?? Player);
    }

    private static FlameMammothControl Battle(bool refight = false)
    {
        var body = new FlameMammothControl(100, 160, refight);
        Tick(body, 60 + 2 + 21 + 63 + 63);
        Assert.Equal(MammothPhase.Combat, body.Phase);
        Assert.Equal(32, body.Health);
        return body;
    }

    private static FlameMammothControl BeforeDecision()
    {
        var body = Battle();
        Tick(body, 1 + 17 + 29);
        Assert.Equal(6, body.Step);
        body.Advance(Floor);
        Tick(body, 10 + 59);
        Assert.Equal(1, body.Timer);
        return body;
    }

    [Fact]
    public void OpeningRetriesTrunkSlotAndRequiresPlayerWithinLeftwardRange()
    {
        var body = new FlameMammothControl(100, 160);
        Assert.False(body.Advance(Player with { TrunkSlotBusy = true }).SpawnTrunk);
        Assert.Equal(60, body.Timer);
        Assert.True(body.Advance(Player).SpawnTrunk);
        Assert.Equal(59, body.Timer);
        Tick(body, 58);
        Assert.Equal(MammothPhase.Waiting, body.Phase);
        body.Advance(Player);
        Assert.Equal(MammothPhase.Entrance, body.Phase);
        Assert.Equal((byte) 6, body.Advance(Player).TrunkAnimation);
        Assert.Equal(164 << 8, body.X256);
        Assert.False(body.Advance(Player with { PlayerX = 36 }).LockPlayer);
        Assert.False(body.Advance(Player with { PlayerX = 165 }).LockPlayer);
        Assert.True(body.Advance(Player with { PlayerX = 37 }).LockPlayer);
        Assert.Equal(12, body.Animation);
        Tick(body, 20);
        Assert.Equal(4, body.Step);
        body.Advance(Player);
        Assert.Equal(6, body.Step);
        Tick(body, 62);
        Assert.Equal(31, body.Health);
        body.Advance(Player);
        Assert.Equal(32, body.Health);
        Assert.Equal(63, body.Timer);
        Tick(body, 62);
        Assert.True(body.Advance(Player).ReleasePlayer);
        Assert.Equal(MammothPhase.Combat, body.Phase);
    }

    [Fact]
    public void FirstJumpMovesOnLaunchMarkerAndChangesToFallOnlyAfterVelocityTurnsNegative()
    {
        var body = Battle();
        body.Advance(Player);
        Assert.Equal(-176, body.Horizontal);
        Assert.Equal(1427, body.Upward);
        Tick(body, 16);
        Assert.Equal(164 << 8, body.X256);
        body.Advance(Player);
        Assert.Equal(4, body.Step);
        Assert.Equal(1379, body.Upward);
        Assert.Equal((164 << 8) - 176, body.X256);
        Assert.Equal((160 << 8) - 1379, body.Y256);
        Tick(body, 28);
        Assert.Equal(35, body.Upward);
        Assert.Equal(1, body.Animation);
        body.Advance(Player);
        Assert.Equal(-13, body.Upward);
        Assert.Equal(3, body.Animation);
        Assert.Equal(75, body.Advance(Floor).Shake);
        Assert.Equal(29, body.StunClock);
        Assert.Equal(160 << 8, body.Y256);
        Assert.Equal(29, body.Advance(Player with { PlayerGrounded = true }).Stun);
        Tick(body, 8);
        Assert.Equal(4, body.Animation);
        body.Advance(Player);
        Assert.Equal(60, body.Timer);
        Assert.Equal(0, body.Animation);
        Tick(body, 59);
        body.Advance(Player with { PlayerScreenY = 111 });
        Assert.Equal(MammothAttack.Jump, body.Attack);
        Assert.Equal(0, body.Step);
    }

    [Theory]
    [InlineData(79, true, 1, 0)]
    [InlineData(79, true, 2, 1)]
    [InlineData(79, true, 6, 2)]
    [InlineData(79, true, 12, 3)]
    [InlineData(80, true, 4, 0)]
    [InlineData(80, true, 5, 1)]
    [InlineData(127, true, 13, 2)]
    [InlineData(128, true, 11, 0)]
    [InlineData(128, true, 12, 1)]
    [InlineData(128, true, 14, 3)]
    [InlineData(79, false, 4, 2)]
    [InlineData(80, false, 9, 0)]
    [InlineData(127, false, 10, 2)]
    [InlineData(128, false, 255, 0)]
    public void ChoiceUsesDistanceBandAndTrunkStrength(int distance, bool trunk, byte roll, int expected)
    {
        Assert.Equal((MammothAttack) expected, FlameMammothControl.Pick(distance, trunk, roll));
    }

    [Fact]
    public void OilCapRerollsAndAnEdgeOnlyOverridesWithinSixtyFourPixels()
    {
        var body = BeforeDecision();
        var choices = new Queue<byte>([2, 6]);
        body.Advance(Player with { ActiveOil = 2, FirstSlotOilX = 192, RightEdge = 256 }, choices.Dequeue);
        Assert.Empty(choices);
        Assert.Equal(MammothAttack.Fire, body.Attack);
        body.Advance(Player, () => 0);
        body.Advance(Player with { FirstSlotOilX = 193, RightEdge = 256 });
        Assert.Equal(MammothAttack.Reverse, body.Attack);
        Assert.Equal(4, body.FireRemaining);
        body.Advance(Player);
        Tick(body, 20);
        Assert.Equal(2, body.Step);
        body.Advance(Player);
        Assert.Equal(60, body.Timer);
        Tick(body, 59);
        Assert.Equal((byte) 3, body.Advance(Player).StageScript);
        Assert.Equal(60, body.Timer);
        Tick(body, 59);
        body.Advance(Player);
        Assert.Equal(MammothAttack.Fire, body.Attack);
        body.Advance(Player);
        Assert.Equal(4, body.FireRemaining);
    }

    [Fact]
    public void OilLaunchFacesOnceAndReturnsOnTerminalMarker()
    {
        var body = BeforeDecision();
        body.Advance(Player, () => 2);
        body.Advance(Player);
        Tick(body, 39);
        var shot = body.Advance(Player with { PlayerX = 250 }).Spawn;
        Assert.Equal(new MammothSpawn(MammothProjectile.Oil, 96, 154, false), shot);
        Tick(body, 28);
        Assert.Equal(13, body.Animation);
        body.Advance(Player);
        Assert.Equal(60, body.Timer);
        Assert.Equal(0, body.Animation);
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(5, 3)]
    [InlineData(7, 5)]
    public void FireUsesOneRollAndConsumesEvenFailedAllocations(byte roll, int count)
    {
        var body = BeforeDecision();
        body.Advance(Player, () => 6);
        body.Advance(Player, () => roll);
        Assert.Equal(count, body.FireRemaining);
        for (int i = 0; i < count; i++)
        {
            Tick(body, i == 0 ? 18 : 44);
            var tick = body.Advance(Player with { PlayerX = 240, ShotSlotBusy = i == 0 });
            Assert.True(tick.FireAttempt);
            if (i == 0)
                Assert.Null(tick.Spawn);
            else
                Assert.Equal(new MammothSpawn(MammothProjectile.Fire, 184, 153, true), tick.Spawn);
            Assert.Equal(count - i - 1, body.FireRemaining);
        }
        Tick(body, 24);
        Assert.Equal(5, body.Animation);
        body.Advance(Player);
        Assert.Equal(90, body.Timer);
        Assert.Equal(0, body.Animation);
    }

    [Fact]
    public void TrunkNeedsThreeSeparatedCutterHitsAndSpecialColumnCanDefeatDuringImmunity()
    {
        var body = Battle();
        var hit = Player with { WeaponColumn = 13 };
        body.Advance(hit);
        Assert.Equal(31, body.Health);
        Assert.Equal(59, body.HitClock);
        Tick(body, 59, hit);
        Assert.Equal(2, body.TrunkStrength);
        body.Advance(hit with { WeaponColumn = 22 });
        Assert.Equal(29, body.Health);
        Tick(body, 59);
        Assert.True(body.Advance(hit).DetachTrunk);
        Assert.Equal(0, body.TrunkStrength);
        var defeat = body.Advance(hit with { WeaponColumn = 27 });
        Assert.True(defeat.StartDefeat);
        Assert.Equal((byte) 4, defeat.StageScript);
        Assert.Equal(0, body.Health);
        Assert.Equal(20, body.Animation);
        Assert.Equal(MammothPhase.Defeat, body.Phase);
        body.Advance(Player with { DefeatComplete = true });
        Assert.Equal(MammothPhase.Removed, body.Phase);
    }

    [Fact]
    public void RefightIgnoresOriginalClearFlagAndExitsOnlyAfterSharedDefeat()
    {
        var input = Player with { PreviouslyCleared = true };
        var original = new FlameMammothControl(100, 160);
        original.Advance(input);
        Assert.Equal(MammothPhase.Removed, original.Phase);
        var refight = new FlameMammothControl(100, 160, true);
        Assert.True(refight.Advance(input).SpawnTrunk);
        Tick(refight, 59 + 2 + 21 + 63 + 63);
        Assert.Null(refight.Advance(Player with { WeaponColumn = 4 }).StageScript);
        Assert.Equal(MammothPhase.Defeat, refight.Phase);
        Assert.False(refight.Advance(Player).EndRefight);
        Assert.True(refight.Advance(Player with { DefeatComplete = true }).EndRefight);
    }

    [Fact]
    public void SnapshotResumesBeforeShotWithRemainingBurstAndAnimationAge()
    {
        var body = BeforeDecision();
        body.Advance(Player, () => 6);
        body.Advance(Player, () => 1);
        Tick(body, 18);
        var restored = BossSnapshot.Restore(body);
        for (int i = 0; i < 118; i++)
        {
            var expected = body.Advance(Player);
            var actual = restored.Advance(Player);
            Assert.Equal(expected.Spawn, actual.Spawn);
            Assert.Equal(body.FireRemaining, restored.FireRemaining);
            Assert.Equal(body.Timer, restored.Timer);
            Assert.Equal(body.Animation, restored.Animation);
            Assert.Equal(body.Attack, restored.Attack);
        }
    }

    [Theory]
    [InlineData(79, true, 608)]
    [InlineData(80, false, -1088)]
    public void FireMovesImmediatelyAndImpactLastsUntilItsOwnMarker(ushort distance, bool right, int speed)
    {
        var shot = new FlameMammothShotControl(new(MammothProjectile.Fire, 100, 100, right));
        shot.Advance(new((ushort) (100 + distance)));
        Assert.Equal(speed, shot.Horizontal);
        Assert.Equal(-16, shot.Upward);
        Assert.Equal((100 << 8) + speed, shot.X256);
        shot.Advance(new(0, new(Side: true)));
        Assert.Equal(24, shot.Animation);
        for (int i = 0; i < 16; i++)
            Assert.True(shot.Advance(default).ContactCheck);
        Assert.False(shot.Advance(default).ContactCheck);
        Assert.Equal(MammothShotPhase.Removed, shot.Phase);
    }

    [Fact]
    public void OilDefersMotionAndIgnitedPuddleUsesTimedFlameContactAndExpiry()
    {
        var oil = new FlameMammothShotControl(new(MammothProjectile.Oil, 200, 150, false));
        oil.Advance(default, () => 255);
        Assert.Equal(-641, oil.Horizontal);
        Assert.Equal(200 << 8, oil.X256);
        Assert.True(oil.Advance(new(0, new(Ground: true, Y256: 170 << 8))).Splash);
        var puddle = oil.Advance(new(105, TouchingFire: true, TouchingPlayer: true, PreviousPlayerX: 100));
        Assert.Equal((ushort) 103, puddle.AdjustedPlayerX);
        Assert.True(puddle.Ignite);
        for (int i = 0; i < 10; i++)
            Assert.False(oil.Advance(default).ContactCheck);
        Assert.Equal(154 << 8, oil.Y256);
        for (int i = 1; i <= 14; i++)
        {
            var flame = oil.Advance(default);
            Assert.True(flame.ContactCheck);
            if (i == 6)
                Assert.Equal(12, flame.FlameContactOffset);
        }
        Assert.Equal(180, oil.BurnRemaining);
        for (int i = 0; i < 179; i++)
            Assert.True(oil.Advance(default).ContactCheck);
        Assert.False(oil.Advance(default).ContactCheck);
        Assert.Equal(MammothShotPhase.Removed, oil.Phase);
    }

    [Fact]
    public void OilSideContactAndParentDefeatRetireShotsBeforeDamage()
    {
        var oil = new FlameMammothShotControl(new(MammothProjectile.Oil, 100, 100, true));
        oil.Advance(default, () => 0);
        Assert.Equal(640, oil.Horizontal);
        oil.Advance(new(0, new(Ground: true)));
        Assert.False(oil.Advance(new(0, new(Side: true), TouchingFire: true)).Ignite);
        Assert.Equal(MammothShotPhase.Removed, oil.Phase);
        var fire = new FlameMammothShotControl(new(MammothProjectile.Fire, 100, 100, true));
        Assert.False(fire.Advance(new(0, ParentDefeated: true)).ContactCheck);
        Assert.Equal(MammothShotPhase.Removed, fire.Phase);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to check the local X1 source.";
        }
    }

    [SourceRomFact]
    public void DispatchControlAndMarkerReceiptsMatchThePinnedRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Equal(0x8791A7, rom.LogicEntry(12).Entry);
        Check(0x8791A7, 1517, "90BB1EF86AE6424CCAB939259AAB8CA20AC82C44987C7C0027713CE183ECB88E");
        Check(0x878637, 638, "9E2131153A120FDEE29369485EB6ED43B879B46273E016C0A28663F3F820FF37");
        Check(0xAFA637, 407, "A3A301D1A28CED71B08B58E74604703E0301659B3751052185A6565CD910BC7E");
        Check(0xAFAA93, 76, "FE801F5B47989BD33547EEE84D7F34300CF11731D32E2E021F4521F70E395507");
        for (int row = 0; row < 6; row++)
        {
            int distance = (row % 3) switch { 0 => 79, 1 => 80, _ => 128 };
            for (byte roll = 0; roll < 16; roll++)
                Assert.Equal(rom.Number(0x86C843 + 16 * row + roll),
                    2 * (int) FlameMammothControl.Pick(distance, row < 3, roll));
        }
        for (byte column = 0; column < 30; column++)
        {
            Assert.Equal(rom.Number(0x86F04F + column), FlameMammothControl.Damage(column, false));
            Assert.Equal(rom.Number(0x86EF9B + column), FlameMammothControl.Damage(column, true));
        }

        void Check(int address, int length, string hash)
        {
            Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
        }
    }
}
