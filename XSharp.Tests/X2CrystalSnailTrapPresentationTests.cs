using System.Reflection;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CrystalSnailTrapPresentationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void OppositeVolleysCrossAndLeaveXVisibleInTheTrapByEitherWall(bool rematch, bool right)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(rematch ? 12 : 6, (ushort)(rematch ? 0 : 3));
        var game = stage.Game;
        // The landing animation still blocks capture after the beam disappears.
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        Assert.Equal(PlayerState.STAND, player.State);
        int left = rematch ? 0 : 5376;
        int top = rematch ? 1024 : 512;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        game.NoCameraConstraints = game.Camera.NoConstraints = true;
        game.Camera.FocusOn = null!;
        game.Camera.LeftTop = (left, top);

        // Run two opposing bursts in the loaded room, independently of the
        // boss's attack selection. All six use the regular projectile slots.
        game.PrecacheEntityAssets<CrystalSnail>();
        var boss = game.Entities.Create<CrystalSnail>().Target;
        boss.Origin = (left + 208, top + 128);
        boss.Spawn();
        game.CompleteGameplaySpawns();
        var fire = typeof(CrystalSnailShot).GetMethod("Handle", BindingFlags.Static | BindingFlags.NonPublic)!
            .CreateDelegate<Action<CrystalSnail, CrystalSnailControl.Output>>();
        foreach (bool east in new[] { false, true })
            fire(boss, new() { Shots = new((ushort)(left + (east ? 72 : 184)), (ushort)(top + 128), east, 3, 2, 1) });
        game.CompleteGameplaySpawns();
        var shots = game.Entities.OfType<CrystalSnailShot>().Where(s => s.Projectile != null)
            .OrderBy(s => s.ControllerPriority).ToArray();
        Assert.Equal(6, shots.Length);
        player.Origin = (left + 128, top + 175);
        static void Visit(Sprite sprite)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
        void AdvanceVolley()
        {
            foreach (var shot in shots)
                if (shot.Alive && !shot.MarkedToRemove) Visit(shot);
        }

        var crossings = new[] { (0, 5, 12), (1, 3, 19), (2, 2, 28) };
        for (int t = 0; t < 32; t++)
        {
            AdvanceVolley();
            Assert.False(player.IsCaptured);
            foreach (var (i, speed, crossing) in crossings)
            {
                if (System.Math.Abs(t - crossing) > 1) continue;
                var west = shots[i];
                var east = shots[i + 3];
                Assert.Equal((Phase.Flight, Phase.Flight), (west.Projectile!.State, east.Projectile!.State));
                Assert.Equal((left + 184 - t * speed, left + 72 + t * speed),
                    (west.Origin.X.Floor(), east.Origin.X.Floor()));
                Assert.Equal(west.Origin.Y, east.Origin.Y);
            }
        }

        // The fast pair reaches both walls together. Place X exactly 14 px
        // from one moved center for the last contact before wall correction.
        player.Origin = (left + (right ? 218 : 38), top + 129);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var crystal = shots[right ? 3 : 0];
        Assert.True(player.CanBeCapturedBy(crystal));
        AdvanceVolley();
        Assert.Same(crystal, Assert.Single(shots, s => s.Projectile!.Holding));
        Assert.Same(crystal, player.CaptureOwner);
        Assert.Equal(left + (right ? 229 : 26), crystal.Origin.X.Floor());
        for (int t = 1; t <= 80; t++)
        {
            Visit(player);
            AdvanceVolley();
            Assert.True(player.Visible && crystal.Visible);
            Assert.Equal("TakingDamage", player.CurrentAnimationName);
            Assert.Equal(t <= 8 ? 0 : 4, player.CurrentAnimation.CurrentFrame);
            if (t <= 7) X2SnailWestWallStageTests.CheckHeldFrame(game, t);
            if (t is not (8 or 9 or 11 or 17 or 22 or 39 or 63 or 80)) continue;
            Assert.Equal(t < 11 ? Phase.Grow : t < 63 ? Phase.Bounce : Phase.Hold, crystal.Projectile!.State);
            Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, player.Direction);
            CheckOverlap(game, crystal, t);
        }
        Assert.All(shots.Where(s => s != crystal), s => Assert.Equal(Phase.Removed, s.Projectile!.State));
    }

    private static void CheckOverlap(BaseEngine game, CrystalSnailShot crystal, int age)
    {
        var player = game.Player;
        Assert.Equal(11, crystal.CurrentAnimation.CurrentFrame);
        Assert.Equal(player.ObjectPlane, crystal.ObjectPlane);
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(player.ObjectPlane);
        var draws = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite) &&
            i.Arguments[1] is Palette { Name: "X2 Buster Player" or CrystalSnailAtlas.Sheet }).ToArray();
        var body = Assert.Single(draws, call => ReferenceEquals(player.Palette, call.Arguments[1]));
        var shell = Assert.Single(draws, call => ReferenceEquals(crystal.Palette, call.Arguments[1]) &&
            call.Arguments[0] is ITexture { Width: 32, Height: 40 });
        Assert.True(Array.IndexOf(draws, body) < Array.IndexOf(draws, shell));
        var xPixels = X2IndexedActorPlane.Compose(game, body);
        if (age is 8 or 9) CheckHeldCell(game, xPixels, age);
        var trapPixels = X2IndexedActorPlane.Compose(game, shell);
        var combined = X2IndexedActorPlane.Compose(game, draws);
        int x = (crystal.Origin.X - game.Camera.Left).Floor();
        int y = (crystal.Origin.Y - game.Camera.Top).Floor();
        Assert.Equal(0, trapPixels[y * 256 + x]);
        int exposed = 0, rim = 0;
        for (int v = y - 20; v < y + 20; v++)
        for (int u = x - 16; u < x + 16; u++)
        {
            int i = v * 256 + u;
            if (trapPixels[i] != 0)
            {
                Assert.Equal(trapPixels[i], combined[i]);
                rim++;
            }
            else if (xPixels[i] != 0 && System.Math.Abs(u - x) <= 6 && System.Math.Abs(v - y) <= 14)
            {
                Assert.Equal(xPixels[i], combined[i]);
                exposed++;
            }
        }
        Assert.True(exposed > 0 && rim > 0, $"At age {age}, {exposed} X pixels and {rim} crystal pixels were visible.");
    }

    // Normalize the complete player to left-facing coordinates in a 32x40
    // window centered at X. Both image pivots differ from ordinary recoil.
    private static void CheckHeldCell(BaseEngine game, int[] pixels, int age)
    {
        var player = game.Player;
        bool first = age == 8;
        Assert.Equal(first ? 51 : 52, player.X2CapturePresentation!.Value.Image);
        Assert.Equal(first ? 548 : 530, pixels.Count(p => p != 0));
        var colors = Enumerable.Range(1, 15).ToDictionary(i => player.Palette.GetColor(i).ToBgra(), i => (byte)i);
        colors[0] = 0;
        int x = (player.PixelOrigin.X - game.Camera.Left).Floor();
        int y = (player.PixelOrigin.Y - game.Camera.Top).Floor();
        var indices = new byte[32 * 40];
        for (int v = 0; v < 40; v++)
        for (int u = 0; u < 32; u++)
        {
            int sx = x + (player.Direction == Direction.RIGHT ? 15 - u : u - 16);
            indices[v * 32 + u] = colors[pixels[(y + v - 20) * 256 + sx]];
        }
        Assert.Equal(first ? "0F92D4118A347D8192681236F6349208BAD7D2E6F7E243F198DC6D840D8237D9"
            : "ADD74B98A01A8A89ECD08AFA3952361CFFF792A48DB3DC1738E237D83543468A",
            Convert.ToHexString(SHA256.HashData(indices)));
    }
}
