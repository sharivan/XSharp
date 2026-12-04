using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static IEnumerable<object[]> TechniqueRecoveryInputs() =>
        from right in new[] { false, true }
        from command in new[] { Keys.NONE, Keys.LEFT, Keys.RIGHT, Keys.JUMP, Keys.DASH }
        select new object[] { right, command };

    [Theory]
    [InlineData("hadouken")] [InlineData("shoryuken")] [InlineData("saber")]
    public void CommandDashDoesNotOverrideTheTechniqueThatOwnsPlayerControl(string technique)
    {
        var player = PrepareHadoukenRegressionHost();
        Assert.True(engine.CanPlayerDash);
        Assert.True(player.Landed && player.Standing);
        var state = player.TechniqueSnapshot;
        if (technique == "hadouken") state = state with { Action = new X1HadoukenActionControl().Snapshot, Image = 82 };
        else if (technique == "shoryuken")
        {
            var action = new X2ShoryukenActionControl(true);
            state = state with { ShoryukenAction = action.Snapshot, ShoryukenImage = action.Image };
        }
        else
        {
            var action = new X3SaberActionControl(); action.Begin(false);
            state = state with { SaberAction = action.Snapshot, SaberImage = action.Image };
        }
        player.RestoreTechniques(state); player.PushKeys(Keys.RIGHT);
        var before = (player.State, player.Velocity, player.Direction);
        var start = typeof(Player).GetMethod("TryStartCommandDash", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.False((bool)start.Invoke(player, [Keys.RIGHT])!);
        Assert.Equal(before, (player.State, player.Velocity, player.Direction));
    }

    [Theory, MemberData(nameof(TechniqueRecoveryInputs))]
    public void ShoryukenReturnsControlWithoutSlidingAfterCommandsDuringItsAnimation(bool right, Keys command)
    {
        var player = PrepareHadoukenRegressionHost();
        engine.PlayerHasHadouken = false; engine.PlayerHasShoryuken = true;
        engine.PlayerBuster = BusterProfile.X2; player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.ConfirmFloorContact();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        foreach (string animation in new[] { "PreDashSparkEffect", "DashSparkEffect" })
            sheets[names["X Effects"]].AddFrameSquence(animation).AddFrame(new Box(0, 0, 16, 16), Box.EMPTY_BOX, 4, true);
        foreach (var source in new[] { (BaseEngine.ShoryukenPlayerSheet, 20), (BaseEngine.ShoryukenFlameSheet, 5) })
        {
            var sheet = new Sheet(); var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < source.Item2; i++) sequence.AddFrame(new Box(-16, -16, 32, 32), Box.EMPTY_BOX, 1, true);
            names[source.Item1] = sheets.Count; sheets.Add(sheet);
        }
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X2ShoryukenWeapon), typeof(X2ShoryukenTrailEffect), typeof(SpriteEffect) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        Keys forward = right ? Keys.RIGHT : Keys.LEFT;
        void Tick(Keys keys) => player.Tick(keys, animate: true);
        Tick(forward); Tick(Keys.DOWN); Tick(Keys.DOWN | forward); Tick(Keys.SHOT);
        Assert.True(player.Shoryukening, $"state={player.State}, hp={player.Health}, owned={engine.PlayerHasShoryuken}, prepared={engine.ShoryukenPrepared}, command={player.TechniqueSnapshot.ShoryukenCommand}, floor={player.Landed}");
        for (int tick = 0; player.Shoryukening && tick < 200; tick++) Tick(tick < 15 ? command : Keys.NONE);
        Assert.False(player.Shoryukening);
        Assert.True(player.Landed);
        Assert.True(player.Standing);
        var stopped = player.Origin;
        for (int tick = 0; tick < 10; tick++) Tick(Keys.NONE);
        Assert.Equal(stopped.X, player.Origin.X);
        Assert.Equal(0, player.Velocity.X);
    }

    [Theory, MemberData(nameof(TechniqueRecoveryInputs))]
    public void SaberPreservesItsOwnJumpRulesAndReturnsWithoutResidualSliding(bool right, Keys command)
    {
        foreach (bool dashEntry in new[] { false, true })
        {
            var player = PrepareSaberContactHost(); player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
            for (int x = 0; x < 512; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 128), XSharp.Engine.Collision.CollisionData.SOLID);
            player.Origin = (256, 128 - Consts.HITBOX.Bottom);
            player.Direction = right ? Direction.RIGHT : Direction.LEFT;
            if (dashEntry)
            {
                player.Dash(player.Direction);
                player.Velocity = (right ? player.Physics.DashSpeed : -player.Physics.DashSpeed, 0);
            }
            typeof(Player).GetMethod("BeginSaber", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(player, null);
            Assert.True(player.SaberSlashing);
            bool jumped = false;
            for (int tick = 0; tick < 200 && (player.SaberSlashing || !player.Landed); tick++)
            {
                player.Tick(tick < 8 ? command : Keys.NONE, animate: true);
                jumped |= !player.Landed;
            }
            Assert.False(player.SaberSlashing);
            Assert.True(player.Landed);
            if (command == Keys.JUMP) Assert.True(jumped); // Saber can accept a jump during the slash.
            var stopped = player.Origin;
            for (int tick = 0; tick < 10; tick++) player.Tick(Keys.NONE, animate: true);
            Assert.Equal(stopped.X, player.Origin.X);
            Assert.Equal(0, player.Velocity.X);
            foreach (var shot in engine.Entities.OfType<X3SaberWeapon>().ToArray()) shot.Kill();
        }
    }
}
