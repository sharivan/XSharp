using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ZeroMovementStageTests
{
    private sealed record Capture(int Visits, string Position, string Pose);
    private static Capture Read(string name, bool right, [CallerFilePath] string file = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(file)!, "..", "docs", "parity", "cloud-reviews",
            "b449-zero-movement.json");
        var controls = JsonSerializer.Deserialize<Dictionary<string, Capture>>(File.ReadAllBytes(path),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })!;
        return controls[name + (right ? "-right" : "-left")];
    }

    private static Keys Input(string name, int t, bool right)
    {
        Keys forward = right ? Keys.RIGHT : Keys.LEFT;
        Keys back = right ? Keys.LEFT : Keys.RIGHT;
        return name switch
        {
            "ladder" => t < 145 ? Keys.UP : Keys.DOWN,
            "pause" when t is 22 or 51 or 90 or 142 => Keys.SHOT | (t is 22 or 90 ? back : forward),
            "pause" when t < 16 || t is >= 66 and < 106 => Keys.UP,
            "pause" => t is >= 32 and < 55 or >= 131 ? Keys.DOWN : Keys.NONE,
            "release" => t < 28 ? Keys.UP : t == 29 ? Keys.JUMP : Keys.NONE,
            "air-mount" => t < 12 ? Keys.JUMP : Keys.UP,
            "jump" => t < 53 ? Keys.JUMP : Keys.NONE,
            "turn-jump" => t < 7 ? back | Keys.JUMP : t < 52 ? Keys.JUMP : Keys.NONE,
            "tap" => t < 8 ? Keys.JUMP : Keys.NONE,
            "jump-shot" => (t < 53 ? Keys.JUMP : Keys.NONE) | (t is 3 or 20 ? Keys.SHOT : Keys.NONE),
            "jump-late" => (t < 52 ? Keys.JUMP : Keys.NONE) | (t is 9 or 39 ? Keys.SHOT : Keys.NONE),
            "air-pair" => (t >= 150 ? Keys.JUMP : Keys.NONE) | (t < 152 || t == 160 ? Keys.SHOT : Keys.NONE),
            "dash" => t < 34 ? Keys.DASH : Keys.NONE,
            "dash-cut" => t < 9 ? Keys.DASH : Keys.NONE,
            "dash-shot" => (t < 31 ? Keys.DASH : Keys.NONE) | (t is 2 or 16 ? Keys.SHOT : Keys.NONE),
            "dash-quick" => (t < 9 ? Keys.DASH : Keys.NONE) | (t == 5 ? Keys.SHOT : Keys.NONE),
            "idle" => t == 0 ? Keys.SHOT : Keys.NONE,
            "walk" => t < 32 ? forward : Keys.NONE,
            "walk-shot" => (t < 36 ? forward : Keys.NONE) | (t is 2 or 21 ? Keys.SHOT : Keys.NONE),
            "walk-jump" => (t < 20 ? forward : Keys.NONE) | (t is >= 16 and < 38 ? Keys.JUMP : Keys.NONE)
                | (t is 12 or 28 ? Keys.SHOT : Keys.NONE),
            "kick" or "kick-shot" => (t < 32 ? Keys.LEFT : Keys.RIGHT) | (t < 24 || t >= 32 ? Keys.JUMP : Keys.NONE)
                | (name == "kick-shot" && t is 29 or 46 ? Keys.SHOT : Keys.NONE),
            "wall-land" => t < 42 ? back | Keys.JUMP : t < 70 ? back : forward | Keys.JUMP,
            "wall-shot" => (t < 35 ? Keys.LEFT : Keys.RIGHT) | (t < 24 ? Keys.JUMP : Keys.NONE)
                | (t is 27 or 45 ? Keys.SHOT : Keys.NONE),
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };
    }

    [MacRoomFact]
    public void FiringRebindsTheLiveAirTimerButStartsAFreshLadderRow()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        X3ZeroCellStageTests.Start(stage, true);
        var control = new X3ZeroPoseControl();
        void Check(byte row, int image, int remaining, bool advance = true)
        {
            control.Advance(0, row, X3ZeroPresentation.Read, advance);
            Assert.Equal((image, remaining), (control.Pose, (int)control.Remaining));
        }

        Check(0x51, 23, 3);
        Check(0x51, 23, 2);
        Check(0x01, 32, 1);
        Check(0x01, 33, 4);
        Check(0x51, 24, 3);
        Check(0x55, 25, 3);
        Check(0x05, 34, 2);
        Check(0x05, 34, 1);
        Check(0x05, 102, 4);
        Check(0x55, 100, 3);
        Check(0x79, 71, 8, false);
        Check(0x79, 71, 7);
        Check(0x29, 74, 7);
        Check(0x29, 74, 6);
        Check(0x79, 71, 8, false);
    }

    [ZeroShotTheory]
    [InlineData("ladder", false)]
    [InlineData("ladder", true)]
    [InlineData("pause", false)]
    [InlineData("pause", true)]
    [InlineData("release", true)]
    [InlineData("air-mount", true)]
    [InlineData("jump", true)]
    [InlineData("tap", false)]
    [InlineData("jump-shot", false)]
    [InlineData("jump-shot", true)]
    [InlineData("jump-late", true)]
    [InlineData("air-pair", false)]
    [InlineData("air-pair", true)]
    [InlineData("dash", true)]
    [InlineData("dash-cut", true)]
    [InlineData("dash-shot", true)]
    [InlineData("dash-quick", false)]
    [InlineData("idle", true)]
    [InlineData("walk", true)]
    [InlineData("walk-shot", false)]
    [InlineData("walk-shot", true)]
    [InlineData("walk-jump", true)]
    [InlineData("kick", false)]
    [InlineData("kick-shot", false)]
    [InlineData("wall-shot", false)]
    [InlineData("turn-jump", false)]
    [InlineData("turn-jump", true)]
    [InlineData("wall-land", false)]
    [InlineData("wall-land", true)]
    public void TheActiveImageFacingAndPivotFollowEveryVisit(string name, bool right)
    {
        var reference = Read(name, right);
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var player = X3ZeroCellStageTests.Start(stage, right);
        var game = stage.Game;
        var renderer = Mock.Get(game);
        var actor = Assert.Single(game.Entities.OfType<X3ZeroPresentation>());
        var frames = game.GetSpriteSheetByName(Player.X3ZeroBodySheet).GetFrameSequence("Original");
        if (name is "ladder" or "pause" or "release" or "air-mount" or "kick" or "kick-shot" or "wall-shot" or "wall-land")
        {
            var bounds = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
            bounds.OnCameraConstraintsRequested(new Box(5120, 1280, 640, 384));
            player.Origin = name == "wall-land" && !right ? (5352, 1511) : (5432, 1575);
            var camera = game.Camera;
            camera.SetOrigin(camera.Origin + new Vector(5304, 1424) - camera.LeftTop, false);
        }
        else
            player.Origin = (2656, 1191);
        for (int i = 0; i < 3; i++) stage.Tick();
        using var positions = new MemoryStream();
        using var writer = new BinaryWriter(positions);
        var draws = new byte[2 * reference.Visits];
        for (int t = 0; t < reference.Visits; t++)
        {
            stage.TickAndRender(Input(name, t, right));
            writer.Write((ushort)player.PixelOrigin.X.Floor());
            writer.Write((ushort)player.PixelOrigin.Y.Floor());
            Assert.InRange(actor.Image, 0, 111);
            var draw = Assert.Single(renderer.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite) &&
                ReferenceEquals(c.Arguments[0], frames[actor.Image].Texture));
            float facing = Assert.IsType<Matrix>(draw.Arguments[4]).M11;
            Assert.True(facing is 1f or -1f);
            draws[2 * t] = (byte)actor.Image;
            draws[2 * t + 1] = (byte)(facing == 1f ? 1 : 0);
        }
        Assert.Equal(reference.Pose, Convert.ToHexString(SHA256.HashData(draws)));
        Assert.Equal(reference.Position, Convert.ToHexString(SHA256.HashData(positions.ToArray())));
    }
}
