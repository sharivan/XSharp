using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;
using Texture = XSharp.Tests.LevelReaderTests.MemoryTexture;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WalkArmorTests
{
    // Sheets $18, $5D and $5F in player coordinates, including occluded pixels.
    [Theory]
    [InlineData(0,
        "E45D58BE4B01220288423AC22D23BB0A74BD22564E24FF8D2F72DF752620AB39",
        "BF24D9239F3782C3AD3E86E47802D55BB426D894330794FBFE17204632799507",
        "809307A22EE647395978968E00FC8F3B80931514DF189D87301420AFD99EC754")]
    [InlineData(1,
        "451FEFE3F271C6AB65CDBE1DF6D392B4C7A1D77224E5E6E59765790C257D3510",
        "746897E4A1140B3D1068A8586A02C84A07F60FD644FDB85A14CB8ECD8CFF0839",
        "9612DBB308C4C0E7B8FCE7E8F199E2F28DA68A6CA2ED49CDF3CC16621B3D1C7C")]
    [InlineData(3,
        "2D9CB99A78DD7BB9A161036019304C0F889BB0DBA1C475FCF1C2C8AC30F44FBD",
        "08A01A30C73A526A7C50B344C8F0AB600266448E9DFDC10E2E827FE0168D959E",
        "A4D3843B13B1ED01966326237EA48FE72E4AAA5C5226D3CB563ACE9036C3026A")]
    public void WalkingKeepsEachX2LayerAtItsOwnPivot(int index, string helmet, string arms, string legs)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        var walk = game.GetSpriteSheetByName("X").GetFrameSequence("Walking");
        var equipment = ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms | ArmorParts.Legs, OriginalGame.X2);
        Assert.True(game.TryGetPlayerArmorLayers(walk[index], equipment, out var layers));
        Assert.Equal(helmet, Digest(layers.Base));
        Assert.Equal(arms, Digest(layers.Arms));
        Assert.Equal(legs, Digest(layers.Legs));
    }

    private static string Digest(SpriteSheet.Frame frame)
    {
        var texture = Assert.IsType<Texture>(frame.Texture);
        var plane = new byte[48 * 48];
        int left = 24 + frame.SourceBox.Mins.X.Floor();
        int top = 24 + frame.SourceBox.Mins.Y.Floor();
        for (int y = 0; y < texture.Height; ++y)
            texture.Bytes.AsSpan(y * texture.Pitch, texture.Width).CopyTo(plane.AsSpan((top + y) * 48 + left));
        return Convert.ToHexString(SHA256.HashData(plane));
    }
}
