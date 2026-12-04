using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeChargeParticleTests
{
    [Theory]
    [InlineData(false, true)] [InlineData(true, true)]
    [InlineData(false, false)] [InlineData(true, false)]
    public void X1LongChargeUsesPinkOnlyForTheReadyArmUpgrade(bool arms, bool originalTiming)
    {
        var charge = new X1BusterChargeControl();
        int stage = 0;
        for (int update = 0; update < 400; update++)
        {
            charge.Step(true, arms, originalTiming: originalTiming);
            stage = NativeChargeParticles.StageX1(stage, charge.Snapshot, arms, originalTiming);
            if (!arms) Assert.InRange(stage, 0, 2);
            if (charge.Snapshot.PaletteLevel == 1) Assert.Equal(3, stage);
        }
        Assert.Equal(arms ? 3 : 2, stage);
        Assert.Equal(arms ? 4 : 8, charge.Step(false, arms, originalTiming: originalTiming).WeaponRequest);
    }

    [Theory, InlineData(false), InlineData(true)]
    public void X1ParticleSelectionMatchesTheOriginalArmGateForEveryCountdown(bool arms)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Armor", "player-armor-source.json")));
        var span = receipt.RootElement.GetProperty("games").GetProperty("X1").GetProperty("ranges")
            .EnumerateArray().Single(r => r.GetProperty("address").GetString() == "81A1B5");
        byte[] code = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(code)));
        for (int countdown = 0; countdown < 256; countdown++)
        {
            int pc = 0xA1D8 - 0xA1B5, a = 0, x = 0, sheet = 0x70, attributes = 4;
            bool zero = false;
            for (int budget = 0; pc != 0xA1FF - 0xA1B5 && budget < 24; budget++)
            {
                switch (code[pc++])
                {
                    case 0xA2: x = code[pc++]; zero = x == 0; break;
                    case 0xAD:
                        int address = code[pc++] | code[pc++] << 8;
                        a = address switch { 0x0BFF => countdown, 0x1F99 => arms ? 2 : 0,
                            _ => throw new InvalidDataException("Unexpected particle gate read.") };
                        zero = a == 0; break;
                    case 0xC9: zero = a == code[pc++]; break;
                    case 0x89: zero = (a & code[pc++]) == 0; break;
                    case 0xF0: case 0xD0: case 0x80:
                        byte branch = code[pc - 1]; int delta = (sbyte)code[pc++];
                        if (branch == 0x80 || branch == 0xF0 && zero || branch == 0xD0 && !zero) pc += delta;
                        break;
                    case 0x86:
                        Assert.Equal(0x16, code[pc++]); sheet = x; break;
                    case 0xA9: a = code[pc++]; zero = a == 0; break;
                    case 0x04:
                        Assert.Equal(0x10, code[pc++]); zero = (a & attributes) == 0; attributes |= a; break;
                    default: throw new InvalidDataException("Unexpected particle gate opcode.");
                }
            }
            Assert.Equal(0xA1FF - 0xA1B5, pc);
            Assert.Equal(sheet - 0x6E, NativeChargeParticles.StageX1(2,
                new((byte)countdown, 4, 0, 0, 0, false), arms));
        }
    }

    [Fact]
    public void X1ParticleSheetFollowsItsCountdownWithoutResettingTheImageClock()
    {
        int stage = 0, age = 0;
        var stages = new HashSet<int>();
        foreach (var row in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x1-charge-particles.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[4] == "1"))
        {
            int N(int i) => int.Parse(row[i], CultureInfo.InvariantCulture);
            Assert.Equal(0, N(2));
            stage = NativeChargeParticles.StageX1(stage, new((byte) N(17), (byte) N(18), 0, 0, 0, false), arms: true);
            Assert.Equal(N(8) - 110, stage);
            Assert.Equal(N(9) & 127, NativeChargeParticles.Image(age));
            Assert.Equal(stage == 1 ? 0 : stage == 2 ? 2 : 3, N(10) >> 1 & 7);
            age++;
            stages.Add(stage);
        }
        Assert.Equal(195, age);
        Assert.Equal(new[] { 1, 2, 3 }, stages.Order().ToArray());
        Assert.Equal(0, NativeChargeParticles.StageX1(3, default, arms: true));
        Assert.Equal(3, NativeChargeParticles.StageX1(3, new(0, 4, 1, 1, 4, true), arms: true));
    }

    [Fact]
    public void PlayerPrecacheDeclaresTheParticleActorBeforeAnyChargeInput()
    {
        Assert.Contains(typeof(XSharp.Engine.Entities.Effects.ChargingEffect),
            XSharp.Engine.Entities.EntityAssetDependencies.For(typeof(XSharp.Engine.Entities.Player)));
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void SourceChargeEffectSheetAndEveryImageMatchAcrossAllThreeStages(OriginalGame game)
    {
        int stage = 0, age = 0;
        var stages = new HashSet<int>();
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", game.ToString().ToLowerInvariant() + "-charge-particles.csv");
        foreach (var row in File.ReadLines(path).Skip(1).Select(line => line.Split(',')))
        {
            int N(int column) => int.Parse(row[column], CultureInfo.InvariantCulture);
            Assert.Equal(0, N(2)); // This controlled source window has no skipped simulation updates.
            stage = NativeChargeParticles.Stage(game, stage, new((byte) N(17), (byte) N(18), 0, 0, 0));
            Assert.Equal(N(8) - 110, stage);
            Assert.Equal(N(9) & 127, NativeChargeParticles.Image(age));
            stages.Add(stage);
            age++;
        }
        Assert.Equal(205, age);
        Assert.Equal(new[] { 1, 2, 3 }, stages.Order().ToArray());
        Assert.Equal(0, NativeChargeParticles.Stage(game, stage, new(200, 0, 1, 2, 4, 0, 2)));
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void AllSixtySixPackagedParticleImagesRetainNativeAssemblyAndPaletteEvidence(OriginalGame game)
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Armor", game.ToString().ToLowerInvariant() + "-charge-particles.json")));
        var frames = receipt.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(receipt.RootElement.GetProperty("traceSha256").GetString(),
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
                "Fixtures", "Armor", game.ToString().ToLowerInvariant() + "-charge-particles.csv")))).ToLowerInvariant());
        Assert.Equal(66, frames.Length);
        foreach (var animation in receipt.RootElement.GetProperty("animations").EnumerateArray())
        {
            var bytes = Convert.FromHexString(animation.GetProperty("bytes").GetString()!);
            Assert.Equal(68, bytes.Length);
            for (int image = 0; image < 22; image++)
            {
                Assert.Equal(1, bytes[image * 3]);
                Assert.Equal(image == 21 ? 128 : 0, bytes[image * 3 + 1]);
                Assert.Equal(image, bytes[image * 3 + 2]);
            }
            Assert.Equal(-66, (short) (bytes[66] | bytes[67] << 8));
        }
        foreach (var frame in frames)
        {
            int stage = frame.GetProperty("stage").GetInt32();
            Assert.InRange(stage, 1, 3);
            Assert.InRange(frame.GetProperty("image").GetInt32(), 0, 21);
            Assert.Equal(110 + stage, int.Parse(frame.GetProperty("capture").GetProperty("sheet").GetString()!));
            int expectedPalette = stage == 1 ? 0 : stage == 3 && game != OriginalGame.X3 ? 3 : 2;
            int attributes = int.Parse(frame.GetProperty("capture").GetProperty("attributes").GetString()!);
            Assert.Equal(expectedPalette, attributes >> 1 & 7);
            Assert.True(frame.GetProperty("opaquePixels").GetInt32() > 0);
        }
    }

    [Fact]
    public void ALongUnarmoredChargeRetainsItsSheetAcrossCounterWrapAndStockHasNoParticles()
    {
        int stage = NativeChargeParticles.Stage(OriginalGame.X3, 0, new(81, 6, 2, 2, 0));
        Assert.Equal(2, stage);
        for (int counter = 0; counter < 256; counter++)
            Assert.Equal(2, NativeChargeParticles.Stage(OriginalGame.X3, stage, new((byte) counter, 6, 2, 2, 0)));
        Assert.Equal(0, NativeChargeParticles.Stage(OriginalGame.X3, 3, new(201, 0, 1, 2, 4, 0, 2)));
    }
}
