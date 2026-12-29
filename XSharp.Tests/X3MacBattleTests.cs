using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MacBattleTests
{
    private sealed class ProgramFact : FactAttribute
    {
        public ProgramFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    [Fact]
    public void TheSelectorRotatesTheFourCommandsEveryQuarter()
    {
        int[] expected = [0, 8, 14, 18, 8, 14, 18, 0, 14, 18, 0, 8, 18, 0, 8, 14];
        for (int value = 0; value < 256; value++)
            Assert.Equal(expected[value & 15], (int)X3MacBattleControl.Choose(value));
    }

    [ProgramFact]
    public void AllFourCommandsRespectLandingFacingAndLaunchOrder()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(0, 0);
        var layout = stage.Game.World.ForegroundLayout;
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            Assert.InRange(address, X3MacEntranceControl.Scripts, X3MacEntranceControl.Scripts + 184);
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }

        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        foreach (var (roll, distance, ticks) in new[]
        {
            (0, -96, 68), (1, -96, 185), (2, -96, 65), (3, -96, 58), (3, -128, 66),
            (3, -127, 58), (3, -64, 58), (3, -63, 42), (3, 96, 58), (3, 32, 42)
        })
        {
            int selections = 0;
            var body = new X3MacBattleControl();
            body.Start((6320, 592), Read);
            ushort Random()
            {
                selections++;
                return (ushort)roll;
            }
            for (int tick = 0; tick < 166; tick++)
            {
                if (tick != 0) body.Advance((6224, 679), layout, Random, Read);
                Assert.Equal(tick == 45, body.Release);
                if (tick == 45)
                {
                    Assert.Equal(new Vector(6320, 671.25), body.Origin);
                    Assert.Equal(120, body.Timer);
                }
            }
            Assert.Equal(1, selections);
            Assert.Equal(X3MacBattleControl.Stage.Attack, body.Phase);
            for (int tick = 0; tick < ticks; tick++)
            {
                body.Advance((6320 + distance, 679), layout, Random, Read);
                Assert.False(body.Release);
                var shot = body.Launch;
                int[] row =
                [
                    2, (int)body.Phase, (int)body.Command, body.Origin.X.Floor(), body.Origin.X.RawValue >> 8 & 255,
                    body.Origin.Y.Floor(), body.Origin.Y.RawValue >> 8 & 255, body.Velocity.X.RawValue >> 8,
                    -(body.Velocity.Y.RawValue >> 8), body.Timer, body.Rounds, body.Flash, body.Collision,
                    body.Flags, body.Remaining, body.Pose, body.Right ? 64 : 0, shot.HasValue ? shot.Value.Kind : -1,
                    shot?.Origin.X.Floor() ?? -1, shot?.Origin.Y.Floor() ?? -1,
                    shot.HasValue ? shot.Value.Velocity.X.RawValue >> 8 : -1,
                    shot.HasValue ? -(shot.Value.Velocity.Y.RawValue >> 8) : -1
                ];
                foreach (int field in row) writer.Write(field);
                if (body.Phase == X3MacBattleControl.Stage.Rest) break;
            }
            Assert.Equal(1, selections);
        }
        Assert.Equal("8280bae697b726e144b8bb2325ce1e51f081583eae825935d365bdba4c70f1dd",
            Convert.ToHexStringLower(SHA256.HashData(output.ToArray())));
    }
}
