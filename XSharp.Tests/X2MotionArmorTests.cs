using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2MotionArmorTests
{
    // Sheets $18, $5D and $5F in player coordinates, including occluded pixels.
    [Theory]
    [InlineData("Walking", 12,
        "9FF839549E447BA65BDCD6991F3242E1BFE1653608AD68E3FEAD3D26AF455D07",
        "2E4F61EAE75DFD486282BE73BEA47F491BEA17E29559117BB7877C4DAC433615",
        "BB49AEC448617E8D36DFB7558E0B04EFFA6D873DE2B8025FD1F2D4A53B205A4F")]
    [InlineData("Walking", 16,
        "B60561231B73068FA18858C51CB80B82E8A6438963D61EF95E266A7B39E61757",
        "AA41C3A4606CD07A86B78AAB081A8895875151398F7A8EB3AA5F8DD4091F6DA4",
        "4908BC0C38B96497D94EEB8A0779D3060D2030CC5DC1974B776B04607FB1F177")]
    [InlineData("ShootJumping", 3,
        "22DFFF7E37C947A59D96BF053194D152BF537C58FE845411F7561A29E8D74951",
        "102890AD10377649542C1D4437902974DE2452A167D2504FC17B0E621BB27F2C",
        "A91E932500F2A595D68E236D1326A0DC635826201F4E27C99998AEEAF6052819")]
    [InlineData("Walking", 0,
        "F830AD98B3EBD964E1C4AFE339309862A3E245272FA8FF25633164A8EBB0C31E",
        "B5928814F1E41A5E7C9FD6A7EDDD5B5D1A0109E1D2E3C958790E8D38044C13FF",
        "ACA515C9A8EB0ACAAD82428202899A73616A63435D707B0A6A1877E9DAF5E423")]
    [InlineData("Walking", 1,
        "1F5BB7D1ED86E8417928AA0CBC97C9B55A9F69B458F807E9F4D7FDA7E69A51F6",
        "03249422CEE5AA41119F98C269084174C2570355CFA85C1E5EBCA7C680F38B33",
        "C364DD22DAC9F72FEB4581AF34D567D89DB6D1AE9BA6EE9DE67068EFECD29644")]
    [InlineData("Walking", 3,
        "80871E30232FEE7754E1332ACBBC62CBC7806FD82B958502FA5625A7D5DFA408",
        "B125F26A153C0908CEC336C6708829C9769593189138503690FC38D63CBC58EE",
        "EC9A15D5BAD825FCB452A3FC9AD433E8B5C7A859818EBEE35B9B465AD98D79AA")]
    [InlineData("WallSliding", 5,
        "1D0E6C11FA816F23C4799974FBC26B2FFEE1FAC4E72640E9E1EFFCC1D22C5E1C",
        "C698383BC897D3ABFB47848E2F1E57D1003399BA9726B8BE5935D4DEB9AE4D0A",
        "9A706A6451F576279B97B7A7640C8347AB28F48B34AB1B8C5C515254E30A7D01")]
    [InlineData("WallJumping", 0,
        "8950807F5EDDFF2D77D7850D12AC6614DF5559BB0D50540A91CEDB2E22C175CD",
        "72F275DCAA0C0058E6277058DC5C92328FD70554C1DEBC5DAD2D9DBA7701F200",
        "4DEA473E9ADF232C737D6A47E0D72482765EA89BD0978F12ED53F088127BC1A5")]
    [InlineData("WallJumping", 3,
        "7B125C9D55F7635B3AF18999731B2912AFD341AEDC475E0C525AAFBB27C8537C",
        "DE86CD8A51D044B5532F6AB6267D90FFD9EF85FEC8A509C79A0CF8A66605C23C",
        "F28670D3CA04E770651031988E665E47A694517DA69585CD3D82DC528A4F905B")]
    public void MotionKeepsEachX2LayerAtItsOwnPivot(string sequence, int index, string helmet, string arms, string legs)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        var motion = game.GetSpriteSheetByName("X").GetFrameSequence(sequence);
        var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs, OriginalGame.X2);
        Assert.True(game.TryGetPlayerArmorLayers(motion[index], equipment, out var layers));
        Assert.Equal(helmet, Digest(layers.Base));
        Assert.Equal(arms, Digest(layers.Arms));
        Assert.Equal(legs, Digest(layers.Legs));
    }

    // X2 USA $05:9609 DMA and $0D:8210 assemblies, in player coordinates.
    [Theory]
    [InlineData("WallSliding", 0, "9C6A497BDB757FEE195A82E4A8E304B1A13DCA7FE0A88EED0F8BDC6351A37E75")]
    [InlineData("WallSliding", 5, "720964FA06075933FC7A3EBEC5380622D444F5F42D9C831E7412B2F0EF58D178")]
    [InlineData("WallSliding", 11, "B0E588C45B65288C9EB4708025E6854DDA067A9604677F646F0728862924A12E")]
    [InlineData("ShootWallSliding", 0, "F239FEBD15994183F1CC4ED808FCB69EF81794C8F00EDC0186962C66B8355639")]
    [InlineData("ShootWallSliding", 5, "9C295E9F87F90733CF53D688C3A1B95DBD121A1A67D7DC7FAE81BEF6DC376094")]
    [InlineData("ShootWallSliding", 11, "BAE6780D52392B7E21FB09521060083B68C0B0B76D72A29E13C0C2926DA81391")]
    public void WallCellsMatchTheUnarmoredX2Body(string sequence, int index, string expected)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(7, 1);
        var frame = stage.Game.GetSpriteSheetByName("X").GetFrameSequence(sequence)[index];
        Assert.Equal(expected, Digest(stage.Game.X2BlueFrame(frame)));
    }

    private static string Digest(SpriteSheet.Frame frame)
    {
        var texture = Assert.IsType<Texture>(frame.Texture);
        var plane = new byte[64 * 64];
        int left = 32 + frame.SourceBox.Mins.X.Floor();
        int top = 32 + frame.SourceBox.Mins.Y.Floor();
        for (int y = 0; y < texture.Height; ++y)
            texture.Bytes.AsSpan(y * texture.Pitch, texture.Width).CopyTo(plane.AsSpan((top + y) * 64 + left));
        return Convert.ToHexString(SHA256.HashData(plane));
    }
}
