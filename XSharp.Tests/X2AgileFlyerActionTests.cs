using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Move = XSharp.Bosses.X2.AgileFlyerAction;
using Phase = XSharp.Bosses.X2.AgileFlyerPhase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void NextAgileDraw(byte sample)
    {
        for (int seed = 0; seed <= ushort.MaxValue; seed++)
        {
            var value = (ushort)seed;
            if ((byte)new RNG(value).NextValue() != sample) continue;
            engine.RNG.UpdateSeed(value);
            return;
        }
        throw new InvalidOperationException("The random sample cannot be produced.");
    }

    private AgileFlyer SelectAgileAction(byte sample, bool text = false)
    {
        var boss = EnterAgileRoom(text: text);
        for (int i = 0; i < 180 && boss.Control.Phase != Phase.Active; i++) TickAgile(boss);
        Assert.Equal(Phase.Active, boss.Control.Phase);
        // Eight segments, seven stationary movements. No controller state
        // or private timer is patched between the door and the attack.
        NextAgileDraw(0);
        TickAgile(boss);
        NextAgileDraw(12);
        TickAgile(boss, 56);
        Assert.Equal((Move.Drift, 3192), (boss.Control.Action, boss.Control.X));
        TickAgile(boss);
        Assert.Equal(Move.Choose, boss.Control.Action);
        NextAgileDraw(sample);
        TickAgile(boss);
        return boss;
    }

    [Theory]
    [InlineData(3072, 0x6B, Move.Extend)]
    [InlineData(3072, 0x6C, Move.Charge)]
    [InlineData(528, 0xA9, Move.Charge)]
    [InlineData(528, 0xAA, Move.Volley)]
    [InlineData(512, 0x2F, Move.Charge)]
    [InlineData(512, 0x30, Move.Volley)]
    public void AgileFlyerChangesItsDrawOnlyAtTheLastFloor(int top, byte sample, Move move) =>
        Assert.Equal(move, AgileFlyerControl.Choose(top, sample));

    [Theory]
    [InlineData(3160, 1, 6)]
    [InlineData(3176, 2, 5)]
    [InlineData(3192, 3, 4)]
    [InlineData(3208, 4, 3)]
    [InlineData(3224, 5, 2)]
    [InlineData(3240, 6, 1)]
    public void AgileFlyerArmLengthsFollowAllSixColumns(int x, int left, int right)
    {
        Assert.Equal(left, AgileFlyerArm.Length(x, false));
        Assert.Equal(right, AgileFlyerArm.Length(x, true));
        Assert.Equal(left, AgileFlyerArm.Length(x + 15, false));
        Assert.Equal(right, AgileFlyerArm.Length(x + 15, true));
    }

    [Fact]
    public void AgileFlyerChargeReflectsUntilTheReturnFadeAndTurnsAtTheRealWall()
    {
        var boss = SelectAgileAction(0x6C);
        var c = boss.Control;
        Assert.Equal(Move.Charge, c.Action);
        TickAgile(boss);
        Assert.Equal((2, 512, 0), (c.Step, c.VelocityX, c.Receiver));
        TickAgile(boss, 15);
        Assert.Equal((30, 0, 0), boss.BackgroundAddition);
        TickAgile(boss);
        Assert.Equal((4, 31), (c.Step, c.Brightness));
        TickAgile(boss);
        Assert.Equal((3194 * 256 + 32, 544), (c.X256, c.VelocityX));
        TickAgile(boss, 22);
        Assert.Equal(4, c.Step);
        TickAgile(boss);
        Assert.Equal((6, 3271, -1024), (c.Step, c.X, c.VelocityX));
        Assert.True(boss.CameraShakeActive);
        Assert.Equal(new Vector(3, 0), boss.CameraShakeOffset);
        TickAgile(boss, 46);
        Assert.Equal((8, 3192, 0), (c.Step, c.X, c.Receiver));
        TickAgile(boss);
        Assert.Equal((Move.Extend, 0, 0x1E), (c.Action, c.Brightness, c.Receiver));
    }

    private AgileFlyer AgileDrop()
    {
        var boss = SelectAgileAction(0x6B);
        var left = boss.LeftArm!;
        var right = boss.RightArm!;
        TickAgile(boss);
        Assert.True(left.Visible && right.Visible);
        Assert.Equal((3160, 3224, 3115), (left.Origin.X.Floor(), right.Origin.X.Floor(), left.Origin.Y.Floor()));
        TickAgile(boss, 15);
        Assert.Equal(2, boss.Control.LeftCommand);
        TickAgile(boss);
        Assert.Equal((4, 2), (boss.Control.LeftCommand, boss.Control.RightCommand));
        Assert.Equal(0, Assert.Single(engine.Entities.OfType<AgileFlyerShot>()).Variant);
        TickAgile(boss, 4);
        Assert.Equal((4, 4), (boss.Control.LeftCommand, boss.Control.RightCommand));
        Assert.Equal((3096, 3304), (left.Origin.X.Floor(), right.Origin.X.Floor()));
        TickAgile(boss);
        Assert.Equal(Move.Align, boss.Control.Action);
        Assert.Equal((6, 6), (left.Selector, right.Selector));
        Assert.Contains(engine.Entities.OfType<AgileFlyerShot>(), s => s.Variant == 2);
        Assert.Contains(engine.Entities.OfType<AgileFlyerShot>(), s => s.Variant == 4);
        TickAgile(boss);
        Assert.Equal(Move.Drop, boss.Control.Action);
        NextAgileDraw(0);
        TickAgile(boss);
        NextAgileDraw(12);
        TickAgile(boss, 25);
        Assert.Equal((6, 6), (boss.Control.LeftCommand, boss.Control.RightCommand));
        Assert.Equal((3, 4), (left.Selector, right.Selector));
        return boss;
    }

    [Fact]
    public void AgileFlyerBuildsBothPlatformsThenRaisesTheTerrainAndCamera()
    {
        var boss = AgileDrop();
        var left = boss.LeftArm!;
        var right = boss.RightArm!;
        TickAgile(boss);
        Assert.Equal((3116, 3116), (left.Origin.Y.Floor(), right.Origin.Y.Floor()));
        TickAgile(boss, 28);
        Assert.Equal(3117, left.Origin.Y.Floor());
        TickAgile(boss);
        Assert.Equal(3115, left.Origin.Y.Floor());
        TickAgile(boss);
        Assert.Equal(new Vector(3096, 3117.5), left.Origin);
        TickAgile(boss, 24);
        Assert.Equal((6, 6), (boss.Control.LeftCommand, boss.Control.RightCommand));
        CrystalMap((3088, 3248), 189);
        TickAgile(boss);
        Assert.Equal((0, 0), (boss.Control.LeftCommand, boss.Control.RightCommand));
        Assert.Equal(new Vector(3096, 3255.25), left.Origin);
        Assert.Equal(new Vector(0, 3), boss.CameraShakeOffset);
        Assert.True(left.Visible && right.Visible);
        for (int x = 3088; x <= 3296; x += 16)
            CrystalMap((x, 3248), x <= 3136 || x >= 3232 ? 143 : 189);
        TickAgile(boss);
        Assert.False(left.Visible || right.Visible);
        Assert.Equal((6, 8), (boss.Control.Step, boss.Control.Timer));
        for (int i = 1; i <= 8; i++)
        {
            TickAgile(boss);
            Assert.Equal(3072 - i * 2, boss.Control.Top);
            Assert.Equal(3072 - i * 2, engine.CameraConstraintsBox.Top.Floor());
        }
        Assert.Equal(Move.Drift, boss.Control.Action);
        for (int x = 3088; x <= 3296; x += 16)
        {
            CrystalMap((x, 3296), 185);
            CrystalMap((x, 3312), 189);
        }
    }

    [Fact]
    public void AgileFlyerContactBreaksTheDroppingPairWithoutAddingTiles()
    {
        var boss = AgileDrop();
        TickAgile(boss, 30);
        var player = engine.Player;
        player.NoClip = false;
        player.Origin = (3112, 3118);
        player.Invincible = true;
        TickAgile(boss);
        Assert.Equal((8, 8), (boss.Control.LeftCommand, boss.Control.RightCommand));
        Assert.Equal((2, 3), (boss.LeftArm!.RetirementBursts, boss.RightArm!.RetirementBursts));
        TickAgile(boss);
        Assert.Equal((Move.Drift, 3072), (boss.Control.Action, boss.Control.Top));
        CrystalMap((3088, 3248), 189);
        CrystalMap((3296, 3248), 189);
    }
}
