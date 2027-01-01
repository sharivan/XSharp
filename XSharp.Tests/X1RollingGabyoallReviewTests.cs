using System.Security.Cryptography;
using XSharp.Enemies.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1RollingGabyoallUsesBothTransferRowsAndTheStagePalette()
    {
        var data = RollingGabyoall.Data;
        using var texture = new LevelReaderTests.MemoryTexture(256, 31, Format.A8R8G8B8);
        Array.Fill(texture.Bytes, (byte)0xAD);
        data.PrepareTexture!(texture);
        using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var opaque = new List<int>();
        var palette = data.PreparePalette!().Select(c => ((int)c.B, (int)c.G, (int)c.R, (int)c.A)).ToHashSet();
        foreach (var frame in data.Art.Frames)
        {
            int count = 0;
            for (int y = 0; y < frame.Height; y++)
            {
                int start = (frame.Top + y) * texture.Pitch + frame.Left * 4;
                digest.AppendData(texture.Bytes, start, frame.Width * 4);
                for (int x = start; x < start + frame.Width * 4; x += 4)
                {
                    var b = texture.Bytes;
                    if (b[x + 3] == 0) continue;
                    count++;
                    Assert.Contains(((int)b[x], (int)b[x + 1], (int)b[x + 2], (int)b[x + 3]), palette);
                }
            }
            opaque.Add(count);
        }
        // Stage 04, set 3. Independent composition from the two CPU transfers.
        Assert.Equal(new[] { 308, 328, 302, 328, 210, 210, 0, 308 }, opaque);
        Assert.Equal("89FAA1BEDC4F84C4C34E51A83DF401031331A15C6EC3D06A4D8F4D79C1F2403F",
            Convert.ToHexString(digest.GetHashAndReset()));
    }

    private RollingGabyoall SpawnRollingGabyoall(int playerX, ushort seed)
    {
        Prepare(typeof(RollingGabyoall));
        var player = Target();
        player.NoClip = true;
        player.Origin = (playerX, 200);
        var body = (RollingGabyoall) Spawn(typeof(RollingGabyoall));
        body.KillOnOffscreen = false;
        engine.RNG.UpdateSeed(seed);
        return body;
    }

    private static void AdvanceRollingGabyoall(RollingGabyoall body, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
    }

    [Theory]
    [InlineData(0, 0, 62, 53.5, 52.75, 53.5, -192)]
    [InlineData(200, 0.5, 63, 147.75, 148.5, 147.75, 192)]
    public void X1RollingGabyoallTurnsOnTheIntegerEdgeAndKeepsTheFraction(
        int playerX, double offset, int ticks, double before, double edge, double after, int speed)
    {
        var body = SpawnRollingGabyoall(playerX, 0); // Draw zero leaves the initial patrol running.
        body.Origin = new Vector(100 + offset, 100);
        var direction = body.Direction;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        Assert.Equal(FixedSingle.FromSubpixels(speed), body.Velocity.X);

        AdvanceRollingGabyoall(body, ticks);
        Assert.Equal(1, draws);
        Assert.Equal(new Vector(before, 100), body.Origin);
        Assert.Equal(direction, body.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(speed), body.Velocity.X);

        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(new Vector(edge, 100), body.Origin);
        Assert.NotEqual(direction, body.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(-speed), body.Velocity.X);

        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(new Vector(after, 100), body.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-speed), body.Velocity.X);
    }

    [Theory]
    [InlineData(69, -192)]
    [InlineData(70, 192)]
    public void X1RollingGabyoallLatchesIntegerAimOnDecisionAndChangesSpeedOnScriptEntry(
        int targetPixel, int speed)
    {
        var body = SpawnRollingGabyoall(0, 1);
        AdvanceRollingGabyoall(body, 39);
        var atDecision = new Vector(70.75, 100);
        Assert.Equal(atDecision, body.Origin);
        engine.Player.Origin = (targetPixel, 200);
        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(atDecision, body.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-192), body.Velocity.X);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);

        engine.Player.Origin = (speed > 0 ? 0 : 200, 200);
        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(atDecision, body.Origin);
        Assert.Equal(7, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(FixedSingle.FromSubpixels(speed), body.Velocity.X);
        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(atDecision + new Vector(FixedSingle.FromSubpixels(speed), 0), body.Origin);
    }

    [Fact]
    public void X1RollingGabyoallSeparatesPlayerAndShotChecksDuringBothTransformations()
    {
        var body = SpawnRollingGabyoall(200, 1); // Two successive short transformations.
        AdvanceRollingGabyoall(body, 51);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, body.ContactDamage.Floor());

        AdvanceRollingGabyoall(body, 1); // $22 suppresses player contact only.
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.True(body.ReflectShots);
        Assert.Equal(body.Origin + new Box(-10, -8, 20, 16), body.Hitbox);
        AdvanceRollingGabyoall(body, 8);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, body.ContactDamage.Floor());

        AdvanceRollingGabyoall(body, 60);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
        Assert.True(body.ReflectShots);
        Assert.Equal(3, body.ContactDamage.Floor());
        AdvanceRollingGabyoall(body, 1); // $31 suppresses both checks for five updates.
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(body.Origin + new Box(-9, -23, 18, 14), body.Hitbox);
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.True(body.IgnoreShots);
        AdvanceRollingGabyoall(body, 4);
        Assert.True(body.IgnoreShots);
        Assert.Equal(0, body.ContactDamage.Floor());
        AdvanceRollingGabyoall(body, 1);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, body.ContactDamage.Floor());
        Assert.True(body.ReflectShots);
        Assert.Equal(body.Origin + new Box(-9, 9, 18, 14), body.Hitbox);
    }
}
