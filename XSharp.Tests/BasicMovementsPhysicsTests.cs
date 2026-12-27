using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_MOVIES")]
    [InlineData("Basic Movements.bk2")]
    public void BasicMovementsFirstWalkJumpAndWallKick(string name)
    {
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES")!, name);
        string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(fixtures, "movie-captures.json")));
        var pin = source.RootElement.GetProperty("captures").EnumerateArray()
            .Single(entry => entry.GetProperty("movie").GetString() == name);
        Assert.Equal(pin.GetProperty("movie_sha256").GetString(), Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))));
        var movie = Bk2MovieFile.Read(path);

        engine.GetSpriteSheetByName("X Effects").AddFrameSquence("WallSlideEffect")
            .AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 4, false);

        // Local flat floor and left wall. Move both the ground and X up by
        // 640 pixels to fit the device-free world. Begin in idle at input 188.
        const int offsetY = 640;
        for (int x = 32; x < 176; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        for (int y = 160; y < 320; y += 16)
            engine.World.ForegroundLayout.AddMap((16, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 943 - offsetY) });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.PushKeys(movie[186]);
        player.PushKeys(movie[187]);
        Assert.True(player.Landed);

        // Each digest is SHA-256 of consecutive native X,Y,VX,-VY values,
        // scaled by 256 into little-endian signed 16.16. No rounding on replay.
        using var buffer = new MemoryStream();
        using var output = new BinaryWriter(buffer);
        for (int frame = 189; frame <= 303; frame++)
        {
            player.Tick(movie[frame - 1], animate: true);
            bool action = frame switch
            {
                <= 193 => player.PreWalking,
                <= 248 => player.WalkingOnly,
                <= 270 => player.State is PlayerState.JUMP or PlayerState.GOING_UP,
                <= 289 => player.WallSliding,
                <= 302 => player.WallJumping,
                _ => player.State is PlayerState.JUMP or PlayerState.GOING_UP
            };
            Assert.True(action, $"Unexpected action {player.State} at {frame}, {player.Origin}, {player.Velocity}.");
            output.Write(player.Origin.X.RawValue);
            output.Write(player.Origin.Y.RawValue + (offsetY << 16));
            output.Write(player.Velocity.X.RawValue);
            output.Write(player.Velocity.Y.RawValue);
            string? expected = frame switch
            {
                248 => "BA7DFBB2765ECA32D0BCFE15231369FA719172037C0E615B34AEEA7D9074A407",
                271 => "7EC9FEE00392BB2142F60C23AC3BAE92BB2792812D3AC2905C3B84BB26742A38",
                303 => "84B2265A9134E05F47AE25DF4807D97DE10EF94047A032DE23EB95D045C3097D",
                _ => null
            };
            if (expected == null)
                continue;
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(buffer.ToArray())));
            buffer.SetLength(0);
        }
    }
}
