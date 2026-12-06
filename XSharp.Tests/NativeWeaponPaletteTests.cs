using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeWeaponPaletteTests
{
    [Theory]
    [InlineData(OriginalGame.X1)] [InlineData(OriginalGame.X2)] [InlineData(OriginalGame.X3)]
    public void OnlyX3SwapsTheTwoNativeWhiteIndicesToMatchTheAuthoredPlayerCarrier(OriginalGame game)
    {
        var raw=new byte[32];
        // Distinct native red intensities make a white-slot exchange observable,
        // without needing an engine, renderer or source ROM in this regression.
        for(int i=1;i<16;i++)raw[i*2]=(byte)i;
        var colors=BaseEngine.BuildNativeWeaponPlayerPalette(raw,game);
        Assert.Equal(Player.PALETTE.Length,colors.Length);
        Assert.Equal(Color.Transparent,colors[0]);
        for(int i=1;i<16;i++)
        {
            int native=game==OriginalGame.X3?i switch{1=>13,13=>1,_=>i}:i;
            Assert.Equal(new Color(native*8,0,0,255),colors[i]);
        }
        for(int i=16;i<colors.Length;i++)Assert.Equal(Player.PALETTE[i],colors[i]);
    }
    [Fact]
    public void NativeWeaponPlayerPaletteRejectsAnIncompleteColorRow()
    {
        Assert.Throws<InvalidDataException>(()=>BaseEngine.BuildNativeWeaponPlayerPalette(new byte[30],OriginalGame.X2));
    }
}
