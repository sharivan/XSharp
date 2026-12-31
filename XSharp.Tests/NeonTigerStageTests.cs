using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class NeonTigerStageTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void LowHealthChargeUsesTheTaskClockWithNoSeparateVisibleClaw(bool airClaw, bool visiting)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
        {
            ProfileOverride = visiting ? PlayerProfile.X2 : PlayerProfile.X3
        };
        stage.LoadX3(8, 2);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        if (visiting)
            game.EquipArmor(ArmorLoadout.FromParts(
                ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs | ArmorParts.Body, OriginalGame.X2));
        void Walk()
        {
            var player = game.Player;
            stage.Tick(player?.Alive == true && player.Origin.X.Floor() < 7470 ? Keys.RIGHT : Keys.NONE);
        }

        NeonTiger? boss = null;
        for (int i = 0; i < 1200 && boss?.Control.Phase != NeonTigerPhase.Combat; i++)
        {
            Walk();
            boss = game.Entities.OfType<NeonTiger>().SingleOrDefault(b => b.Alive);
        }
        Assert.NotNull(boss);
        Assert.Equal(NeonTigerPhase.Combat, boss.Control.Phase);
        var x = game.Player;
        // Immediately before the first combat dispatch. The original
        // chooses a traverse and then a charge without further input.
        boss.Health = 9;
        x.AlignX3TaskClock(231);
        x.AlignX3LogicClock(41);
        game.RNG.UpdateSeed(0x4DF6);
        for (int i = 0; i < 270; i++) Walk();

        using var buffer = new MemoryStream();
        using var data = new BinaryWriter(buffer);
        void Point(Vector p)
        {
            data.Write(p.X.RawValue >> 8);
            data.Write(p.Y.RawValue >> 8);
        }

        using var pixels = new MemoryStream();
        using var colors = new BinaryWriter(pixels);
        using var plane = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var calls = Mock.Get(game).Invocations;
        var frames = boss.SpriteSheet.GetFrameSequence("Body");
        int claws = 0, active = 0;
        for (int n = 2076; n <= 2311; n++)
        {
            // The dash gets the native player back inside the vertical slash's
            // range. The armored X2 profile stays close without the dash.
            if (airClaw && !visiting && n is >= 2155 and <= 2160) stage.Tick(Keys.RIGHT | Keys.DASH);
            else Walk();
            var body = boss.Control;
            Assert.Equal(9, body.Health);
            Assert.Equal(body.Pose, boss.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Origin, boss.Origin);
            Assert.Equal(body.Velocity, boss.Velocity);
            if (visiting) Assert.Equal(n < 2161 ? 16 : 10, x.Health.Floor());
            else if (airClaw) Assert.Equal(n < 2160 ? 16 : 13, x.Health.Floor());
            else Assert.Equal(n < 2161 ? 16 : 8, x.Health.Floor());
            if (n == 2078)
            {
                Assert.Equal((248, 58), ((int)x.X3TaskCounter, (int)x.X3LogicCounter));
                Assert.Equal("X3.NeonTiger", boss.PaletteName);
            }

            calls.Clear();
            game.DrawWorldActors(boss.ObjectPlane);
            var texture = frames[body.Pose].Texture;
            var draw = Assert.Single(calls, call => call.Method.Name == nameof(BaseEngine.RenderSprite)
                && ReferenceEquals(call.Arguments[0], texture));
            Assert.NotNull(boss.Palette);
            Assert.Same(boss.Palette, draw.Arguments[1]);
            var inks = new byte[256 * 224];
            X2IndexedActorPlane.Compose(game, [draw], inks);
            plane.AppendData(inks);
            for (int i = 1; i < 16; i++)
            {
                var color = boss.Palette.GetColor(i);
                colors.Write((ushort)((color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10));
            }

            data.Write((int)x.X3TaskCounter);
            data.Write((int)x.X3LogicCounter);
            data.Write((int)game.RNG.Value);
            if (!visiting)
            {
                Point(x.Origin);
                data.Write(x.Health.Floor());
            }
            data.Write((int)body.Action);
            data.Write(body.Step);
            data.Write(boss.CurrentAnimation.CurrentFrame);
            Point(boss.Origin);
            Point(boss.Velocity);
            data.Write(body.ChargeLevel);
            data.Write(body.Timer);
            data.Write(body.Receiver);
            data.Write(boss.Visible ? 1 : 0);
            data.Write(boss.PaletteName switch
            {
                "X3.NeonTiger" => 0,
                "X3.NeonTiger.ChargeBlack" => 255,
                "X3.NeonTiger.Charge1" => 1,
                "X3.NeonTiger.Charge2" => 2,
                "X3.NeonTiger.Charge3" => 3,
                _ => throw new InvalidDataException($"Unexpected palette on update {n}.")
            });

            var shot = game.Entities.OfType<NeonTigerShot>().SingleOrDefault(q => !q.MarkedToRemove);
            if (shot == null)
            {
                data.Write(new byte[24]);
                continue;
            }
            claws++;
            Assert.Same(boss, shot.Owner);
            Assert.Equal(n < 2198 ? NeonTigerProjectileKind.GroundClaw : NeonTigerProjectileKind.AirClaw,
                shot.Control.Kind);
            Assert.False(shot.Alive && shot.Visible);
            if (shot.Control.Contact) active++;
            data.Write(shot.Control.Kind == NeonTigerProjectileKind.GroundClaw ? 1 : 2);
            Point(shot.Origin);
            data.Write(shot.Control.Initialized ? 1 : 0);
            data.Write(shot.Control.Contact ? 1 : 0);
            data.Write(shot.Control.Retiring ? 1 : 0);
        }
        Assert.Equal(airClaw ? (33, 22) : (17, 10), (claws, active));
        Assert.Equal(airClaw
            ? "c25132249add4a5ef52da0866e2ff7debc8493a4b69319704839d2b162131d8a"
            : "3913e87681c1bdb0534104d2b46dae0ee35a1b03d4a95b18318c901e86ee890f",
            Convert.ToHexStringLower(plane.GetHashAndReset()));
        Assert.Equal(airClaw
            ? "ceed3a06bd96a41f73a322550a2826cbbae871ce6dd1734a83d99fc2e16be76e"
            : "d71e838e0b585381cca3e77df27b705af3318c71f9f7c814977b9699365e525a",
            Convert.ToHexStringLower(SHA256.HashData(pixels.ToArray())));
        // linux_x3_neon_tiger.claw_fingerprint covers all 236 records.
        Assert.Equal(visiting
            ? "a1e91aaca96f012e221e7b1e4ffefc27e60f5375bc5f16c96c8ceab657e286c4"
            : airClaw ? "556deb6df5a5f12e5387b41bf297f50ed6ad143a4bb48dda4807883ea968dccb"
                      : "d0b4e19be63abb7dfff97f5ed03345e474a2f1ccfeae477e350044f4cd637f54",
            Convert.ToHexStringLower(SHA256.HashData(buffer.ToArray())));
    }
}
