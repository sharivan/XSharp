using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

public sealed class StageEffectArtTests
{
    [Theory]
    [InlineData("Objects/X2/X2DefeatEffects.bin", "BDE11C2EF9748829D2046989E4DF91DC83D28DDDF5F488FF84BA5E636A3ED842")]
    [InlineData("Objects/X3/CrawfishDebris.bin", "32555851882F48AC3A5892430C7062C1900E2A64AA2774DC42451E3573A41846")]
    [InlineData("Objects/X3/ToxicPropellers.bin", "8FB10E2BA20BD64D976FED28AA6C67CBDF22304BF8DFEFBD71A592D4F9619178")]
    [InlineData("Objects/X3/X3DefeatEffects.bin", "C2FB1DE8F8BFCECEFF7E272E13CF3E2B2BE48760B7570F0B06FA892B124586B0")]
    [InlineData("Objects/X1/ThunderSlimer.bin", "C4D3E2C79C8D39530CD3E79200F547407D6115C75E3FED31F0D3D8D0AC962838")]
    [InlineData("Objects/X1/ElectricDischarge.bin", "A64CA825E11E554DDFA4FC334F835FD16A9FBD4A3FBA0BE53DF19723218EF78E")]
    [InlineData("Objects/X2/MagneticScrap.bin", "27880CB76470E77693E242BE3A46333D40C9006850F2E7947C68E93728838DBF")]
    [InlineData("Objects/X3/BeetleSky.bin", "67E74574384233A1C82D820ED04175A6F4F1DD34E93343D277D1707B1BC0380C")]
    [InlineData("Objects/X3/ShaftLift.bin", "95DCC09DB9FA201558A2CA5522DF019DFE1563AC643AA2D5663BFED384235FC3")]
    [InlineData("Objects/X3/VerticalLift.bin", "619A0BE73E2270FD246E8DE1A16F56C9849F25A554A190F1DE20301016A21F9C")]
    [InlineData("Objects/X3/VileFloor.bin", "F55A4A4DB8D259993701704A23A3FEFC6700189E7D16A249BE691CBF267A5282")]
    [InlineData("Objects/X3/VileCountdown.bin", "61B914BC826BC6B78575B5F9CDA80E2042F649947958B78ABC8D07925E5352FA")]
    [InlineData("Objects/X3/VileTransporter.bin", "12FE448CE27237B51BBD0335BB8DFFB75E622CCF607F4143A616653C38057456")]
    [InlineData("Objects/X3/GravityWellPlatform.bin", "0BFA2D90A49F3E27A9A7CAD8B20CA502DE788082C3AAF6918EBF6190F3E81C3E")]
    [InlineData("Objects/X3/VileLift.bin", "7911E6C83E00B06885176F2553E6CBF4BE2FB1ED04BFEB880D66CE67066FCA91")]
    public void PackageContainsOriginalEffectData(string path, string expected)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream(path);
        Assert.NotNull(stream);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream)));
    }

    // Independent 4bpp and OBJ decode, including origin, palette and overlap priority.
    [Theory]
    [InlineData(true, 0, "C1C460C813149E0F28D07C2A9A3CEAD3288BF38E25F2F6A7050A1D88F484C250")]
    [InlineData(true, 1, "B2646AAA6E502A465EFEC04F163A92269415843B12381C5EBA5B57F69DB1075A")]
    [InlineData(true, 2, "C763E92288386D606FC755193C746B32058682C3AA2A226F89F8A9873F23503C")]
    [InlineData(true, 3, "6115B7AD4C55CB9C8D2ACB7091BA31168B9CC3148E43C7D8DE291B5CF4E114AB")]
    [InlineData(true, 4, "C0A01F820CD7E65DDC7D8E6904C3D2BA92A57C7827D1C9566340970BA26CDC5F")]
    [InlineData(true, 5, "F9182EB3AB4F5186A7F2353D8235E4C1B5844EA72E3353995386EAA5AD223433")]
    [InlineData(true, 6, "AA666220211225A01D9A1EC1303C258D50D8EE9B8D00677B3071FF29A9983965")]
    [InlineData(true, 7, "EAC87AE1A0F6C88C12C005734081B897406E56766D70D0AE15EE3A3E451DE780")]
    [InlineData(true, 8, "0E184B576B7A20FC11B51B181652F730330E6A4DB183C434E0C7ED6B89C8BA8E")]
    [InlineData(false, 0, "DA5BE7D0441A51DC35A5ECAF316A936556077F27483E0BD559AA82A3C9429341")]
    [InlineData(false, 1, "5CB7AC162B4B1FAF8F5AA5CF6481940D3C38FE5C29D24E22654F5D6D8FFD6321")]
    [InlineData(false, 2, "11D0E8A9A5EBC9FFFEC3EDE841FFE1DDA768DD4DFA1E81C9A46A60935F407C52")]
    public void EachPoseMatchesTheOriginalTiles(bool lift, int pose, string expected)
    {
        string path = lift ? "Objects/X3/VerticalLift.bin" : "Objects/X2/MagneticScrap.bin";
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream(path);
        Assert.NotNull(stream);
        var frame = BaseEngine.ReadStageEffect(stream, lift).Frames[pose];
        CheckFrame(frame, expected);
    }

    [Theory]
    [InlineData(0, "6FEF6819FE377D5122412772F02E38FFE540A6173DCE664114912C38DAB484E2")]
    [InlineData(1, "3B67638BEF04374AB829A070279759FB605AAEC7C04A7F1FB1C05F1C5BA7787F")]
    [InlineData(2, "425DC4443D5DCF948D1D5683183BCD928002A1ECC9779A933A143EECA7ECEF46")]
    public void DischargeUsesThePowerPlantPaletteAndOriginalAssembly(int pose, string expected)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X1/ElectricDischarge.bin");
        Assert.NotNull(stream);
        CheckFrame(BaseEngine.ReadElectricDischarge(stream).Frames[pose], expected);
    }

    [Fact]
    public void FortressTransporterCombinesAll26OriginalParts()
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/VileTransporter.bin");
        Assert.NotNull(stream);
        CheckFrame(BaseEngine.ReadVileTransporter(stream), "3FF42EB78E260A3981BB1E17F17D47401AA1B1885C818CFD357A526086CFF88F");
    }

    [Fact]
    public void FallingFloorUsesTheFourOriginalTilesInStagePaletteOne()
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/VileFloor.bin");
        var indices = BaseEngine.ReadVileFloor(stream);
        Assert.Equal("5C5C3003C7333DDA9195A5DE9FB3D53EE79517EE4A5CA04A481F22F9F0D7F02A",
            Convert.ToHexString(SHA256.HashData(indices)));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0x0D18, 0x0D58, 0)]
    [InlineData(0x0D58, 0x0D18, 1)]
    public void CountdownTensReadTheDeadlineOnTheirOwnSlotVisit(int owner, int child, int lag)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/VileCountdown.bin");
        var data = new BaseEngine.CountdownData(stream);
        int[] changes = [2400,2160,1944,1714,1566,1404,1260,1134,1017,907,810,729,648,576,513,459,405,360,324,288];
        int counter = 60, digit = 5, steps = 0, skipped = 0;
        for (int remaining = 2999; remaining >= 0; remaining--)
        {
            var sample = VileCountdown.SampleTens(remaining + 1, remaining, (ushort)owner, (ushort)child);
            Assert.Equal(remaining + lag, sample.Deadline);
            // Model the private +34 counter, initially 60, then 600 per ten seconds.
            bool skip = false;
            if (remaining < 3000 - lag && digit != 0 && --counter == 0)
            {
                counter = 600;
                skip = --digit == 0;
            }
            if (skip)
            {
                Assert.Equal(540 - lag, remaining);
                Assert.Null(sample.Digit);
                skipped++;
            }
            else Assert.Equal(digit, sample.Digit);
            if (data.ChangeColor(steps, sample.Deadline))
            {
                Assert.Equal(changes[steps] - lag, remaining);
                steps++;
            }
        }
        Assert.Equal(1, skipped);
        Assert.Equal(20, steps);
        Assert.Equal((0, (int?)0), VileCountdown.SampleTens(0, 0, (ushort)owner, (ushort)child));
    }

    [Fact]
    public void CountdownUsesOriginalBgTransfersAndOnlyTintsStageBanks()
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/VileCountdown.bin");
        var data = new BaseEngine.CountdownData(stream);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int digit = 0; digit < 10; digit++)
        {
            var frame = data.ReadDigit(digit);
            Assert.Equal((0, 0, 8, 16), (frame.X, frame.Y, frame.Width, frame.Height));
            // BG3 row zero is $77BB, $7ACC, $18A5 in live CGRAM.
            Assert.Contains(new XSharp.Graphics.Color(216, 232, 232, 255).ToBgra(), frame.Pixels);
            Assert.Contains(new XSharp.Graphics.Color(96, 176, 240, 255).ToBgra(), frame.Pixels);
            Assert.Contains(new XSharp.Graphics.Color(40, 40, 48, 255).ToBgra(), frame.Pixels);
            hash.AppendData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(frame.Pixels.AsSpan()));
        }
        Assert.Equal("90F321B183BDD5CFBA2B08324624ED02CC91E4F111518216E7F261403E98E955",
            Convert.ToHexString(hash.GetHashAndReset()));

        var colors = new XSharp.Graphics.Color[256];
        var original = new XSharp.Graphics.Color(128, 128, 128, 255);
        System.Array.Fill(colors, original);
        colors[32] = default;
        data.Tint(colors, 1);
        Assert.Equal(original, colors[15]);
        Assert.Equal(new XSharp.Graphics.Color(120, 120, 120, 255), colors[16]);
        Assert.Equal(new XSharp.Graphics.Color(136, 120, 120, 255), colors[17]);
        Assert.Equal(default, colors[32]);
        Assert.Equal(original, colors[128]);
        data.Tint(colors, 31);
        Assert.Equal(new XSharp.Graphics.Color(232, 80, 32, 255), colors[17]);
    }

    [Theory]
    [InlineData(0, "B155F17CE809F4C73AFA592AFE94EAD0F160E0AE0CD7C2D2A1114A8259E53A44")]
    [InlineData(1, "94C79FE80F03EFA9B545B97BF0EA6785EC0FC90663481FC9368B6A7C0C3DEE55")]
    [InlineData(2, "AA955A152117256803AAB72100F0D47A5D109DCFE07EDFA203DF67A59128D746")]
    [InlineData(3, "653219041F32FB2CC9089F4386AD3A3604E9F21FB26363E738CE3976BD1FF299")]
    [InlineData(4, "382EF0FB8EEF7F2953C90CE2B6C19A82E9ED18B05D805C72007D76BA40DC86D9")]
    [InlineData(5, "406C94688D73A83AD5B0BA804DB3C4EFB8387F0E750EB8106F69D86ACF7BFC95")]
    [InlineData(6, "7E798E099CA5A74EF898195605D815E131F6827D1F6BDED96ED62797F91C5522")]
    public void GravityPlatformIncludesBothScatteredRowsAndKeepsTheLightInFront(int pose, string expected)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/GravityWellPlatform.bin");
        Assert.NotNull(stream);
        var (deck, script) = BaseEngine.ReadGravityPlatform(stream);
        CheckFrame(deck.Frames[pose], expected);
        Assert.Equal(107, script.Length);
        Assert.Equal(stream.Length, stream.Position);
    }

    [Theory]
    [InlineData("X2", 0x3B9F)]
    [InlineData("X3", 0x5FBF)]
    public void SmallPoolPosesKeepEveryPaletteIndexAtItsOriginalAnchor(string game, int second)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream($"Objects/{game}/{game}DefeatEffects.bin");
        var (burst, smoke, colors) = BaseEngine.ReadDefeatEffects(stream!);
        Assert.Equal(stream!.Length, stream.Position);
        Assert.Equal(9, burst.Frames.Length);
        Assert.Equal(6, smoke.Frames.Length);
        Assert.Equal(XSharp.Graphics.Color.Transparent, colors[0]);
        Assert.Equal(new XSharp.Graphics.Color((second & 31) << 3, (second >> 5 & 31) << 3,
            (second >> 10 & 31) << 3, 255), colors[2]);

        // Independently decoded fixture. Transparent margins and the repeated
        // third image count too. The two normal palettes differ.
        var indices = new byte[15 * 64 * 64];
        int pose = 0;
        foreach (var frame in burst.Frames.Concat(smoke.Frames))
        {
            for (int y = 0; y < frame.Height; y++)
            for (int x = 0; x < frame.Width; x++)
            {
                int pixel = frame.Pixels[y * frame.Width + x];
                if (pixel == 0) continue;
                int index = Array.FindIndex(colors, color => color.ToBgra() == pixel);
                Assert.InRange(index, 1, 15);
                indices[pose * 4096 + (32 + y - frame.Y) * 64 + 32 + x - frame.X] = (byte)index;
            }
            pose++;
        }
        Assert.Equal("090891F08407EE4785CFD60635A98E7ABE96823F53266BA154AE210CFA5F4D88",
            Convert.ToHexString(SHA256.HashData(indices)));
    }

    // Captured OAM poses on three consecutive BSNES frames. The graphics
    // used here were resident in VRAM before the platform started moving.
    [Theory]
    [InlineData(0, "6E1DB44E5B60EDEEB1F2711C8F3F9B6869BFD48D3C716A90BCF3BFE4A2423773", "B82B17724B0DEA8CBD9EC0644369B13B841A549B6B7FEC14EBAA257181466F95")]
    [InlineData(1, "750BA5F68BFA5BC0A88A69DBE711BF13A59AD3F334B3767E8E6D1618AE4559B0", "0805E3870D49EE3E32C7C42DF1D1E0DC3FD640F28D9851D08C30BC42A2FAEFE7")]
    [InlineData(2, "F0917E4C3B364CB13681A5504B3287BDF1462DA301BF96774811F6849D37EA57", "0D5A246A7D53BE311A356A2391BB2F95AD90E1F15CDE11A50ABB34017201B0DE")]
    public void X3ShaftLiftMatchesTheAssembledCabinWithBothEndPosts(int pose, string hornet, string beetle)
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/ShaftLift.bin");
        Assert.NotNull(stream);
        var cabin = BaseEngine.ReadShaftLift(stream);
        Assert.Equal(stream.Length, stream.Position);
        CheckFrame(cabin.Hornet.Frames[pose], hornet);
        CheckFrame(cabin.Beetle.Frames[pose], beetle);
    }

    [Fact]
    public void X3BeetleSkyMatchesBothLowPriorityPagesAndIndexedColors()
    {
        using var stream = typeof(StageEffectArtTests).Assembly.GetManifestResourceStream("Objects/X3/BeetleSky.bin");
        Assert.NotNull(stream);
        var source = BaseEngine.ReadBeetleScenery(stream);
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal((512, 256), (source.Width, source.Height));
        Assert.Equal("6DD138AE5F1E6A30F9A3AAEF4A8163360EAF7BE7C8E4A6DE85C754A93AEBD2B3",
            Convert.ToHexString(SHA256.HashData(source.Indices)));
        Assert.DoesNotContain(source.Indices, index => index < 17 || index > 31);
    }

    private static void CheckFrame(NativeObjectArt.Frame frame, string expected)
    {
        var canvas = new int[192 * 192];
        for (int y = 0; y < frame.Height; y++)
            Array.Copy(frame.Pixels, y * frame.Width, canvas, (96 - frame.Y + y) * 192 + 96 - frame.X, frame.Width);
        var bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(canvas.AsSpan());
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes)));
    }
}
