using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private CollisionData HunterMaterial(int x, int y) =>
        engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    [Fact]
    public void X2ViolenHunterMatchesTheBodyAndFlailBeforeAndAfterTheFirstGroundVolley()
    {
        X2EncounterTerrain("01", new Box(3840, 512, 256, 224));
        var rng = engine.RNG;
        rng.UpdateSeed(0x634B);
        var control = new ViolenControl();
        control.EnterHunterRoom(4048, 512, false);
        var input = new ViolenControl.Input(3920, 681, () => (byte)rng.NextValue(), HunterMaterial)
        {
            EditMaps = _ => throw new InvalidOperationException("Roaming Violen cannot edit the fortress blocks.")
        };
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var shots = new List<(int, int)>();
        for (int visit = 1; visit <= 700; visit++)
        {
            var output = control.Advance(input);
            if (output.Shot is int shot && visit <= 200) shots.Add((visit, shot));
            if (visit == 122)
            {
                Assert.True(output.StartFight);
                Assert.Equal(ViolenControl.Attack.Choose, control.Action);
            }
            var ball = control.Flail;
            int hits = (output.HorizontalImpact ? 1 : 0) + (output.VerticalImpact ? 1 : 0);
            for (int i = 0; i < 10 * hits; i++) rng.NextValue();
            foreach (int field in new[]
            {
                (int)control.Action, control.Step, control.X256, control.Y256, control.Horizontal,
                control.Upward, control.Health, control.Pose, (int)ball.Mode, ball.Step, ball.X256,
                ball.Y256, ball.Horizontal, ball.Upward, ball.Pose, rng.Value, ball.Timer, ball.Sector,
                ball.Direction, ball.Interval, control.Timer, hits
            }) writer.Write(field);
        }
        Assert.Equal(new[] { (163, 4), (172, 3), (181, 2), (190, 1), (199, 0) }, shots);
        Assert.Equal("BF7D1FB846272621AD40FCDCD59F70920240B2E8BCBE3A78D99F439E9A2B30F9",
            Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Fact]
    public void X2ViolenHunterSelectsTheRoamingColumnAndSkipsTheDrawForADeadTarget()
    {
        X2EncounterTerrain("01", new Box(3840, 512, 256, 224));
        int[] choices = [2, 2, 10, 12, 6, 10, 12, 2, 2, 6, 2, 12, 2, 2, 12, 2];
        for (int column = 0; column <= choices.Length; column++)
        {
            var control = new ViolenControl();
            control.EnterHunterRoom(4048, 512, false);
            int calls = 0;
            var input = new ViolenControl.Input(3920, 681, () =>
            {
                calls++;
                return (byte)(0xA0 | column);
            }, HunterMaterial);
            for (int visit = 1; visit <= 122; visit++) control.Advance(input);
            Assert.Equal(0, calls);
            bool dead = column == choices.Length;
            control.Advance(input with { PlayerDead = dead });
            Assert.Equal(dead ? 14 : choices[column], (int)control.Action);
            Assert.Equal(dead ? 0 : 1, calls);
        }
    }

    [Fact]
    public void X2ViolenFirstMeetingWaitsForTextAndThenRestartsThePoseBeforeFilling()
    {
        X2EncounterTerrain("01", new Box(3840, 512, 256, 224));
        var control = new ViolenControl();
        control.EnterHunterRoom(4048, 512, true);
        var input = new ViolenControl.Input(3920, 681, () => 4, HunterMaterial);
        for (int i = 1; i < 55; i++)
            Assert.Null(control.Advance(input).HunterMessage);
        Assert.Equal((byte)0x1C, control.Advance(input).HunterMessage);
        for (int i = 56; i <= 59; i++)
        {
            Assert.Null(control.Advance(input with { MessageOpen = true }).HunterMessage);
            Assert.Equal(ViolenControl.Phase.Opening, control.State);
        }
        control.Advance(input);
        Assert.Equal((1, 0), (control.Animation, control.AnimationAge));
        for (int i = 0; i < 19; i++)
            control.Advance(input);
        Assert.Equal(ViolenControl.Phase.Opening, control.State);
        control.Advance(input);
        Assert.Equal(ViolenControl.Phase.Fill, control.State);
        Assert.Equal(0, control.Health);
        control.Advance(input);
        Assert.Equal(0, control.Health);
        control.Advance(input);
        Assert.Equal(1, control.Health);
    }

    [Fact]
    public void X2ViolenHunterReleasesTheWeaponBeforeTheBodyAndNeverRequestsStageVictory()
    {
        X2EncounterTerrain("01", new Box(3840, 512, 256, 224));
        var control = new ViolenControl();
        control.EnterHunterRoom(4048, 512, false);
        var input = new ViolenControl.Input(3920, 681, () => 4, HunterMaterial);
        for (int i = 0; i < 123; i++) control.Advance(input);
        Assert.True(control.Strike(32));
        Assert.True(control.Advance(input).Freeze);
        for (int i = 2; i <= 60; i++) Assert.False(control.Advance(input).Release);
        var release = control.Advance(input);
        Assert.True(release.Release);
        Assert.True(release.Recovered);
        Assert.Equal((byte)0x1D, release.HunterMessage);
        Assert.Equal((11, 677), (control.Animation, control.Y));
        for (int i = 62; i <= 64; i++)
        {
            Assert.False(control.Advance(input with { MessageOpen = true }).Defeat);
            Assert.Equal(ViolenControl.Phase.Farewell, control.State);
        }
        control.Advance(input);
        Assert.Equal(ViolenControl.Phase.Retreat, control.State);
        Assert.Equal((3, 0, 0), (control.Animation, control.Horizontal, control.Upward));
        int start = control.Y256;
        for (int i = 66; i <= 103; i++)
        {
            Assert.False(control.Advance(input).RetireWeapon);
            int visits = i - 65;
            Assert.Equal(64 * visits, control.Upward);
            Assert.Equal(start - 32 * visits * (visits + 1), control.Y256);
        }
        var weapon = control.Advance(input with { WasVisible = false });
        Assert.Equal((482, 0x9C0), (control.Y, control.Upward));
        Assert.True(weapon.RetireWeapon);
        Assert.False(weapon.RetireBody);
        Assert.False(weapon.Defeat);
        Assert.True(control.Advance(input).RetireBody);
        Assert.Equal(ViolenControl.Phase.Inactive, control.State);
    }
}
