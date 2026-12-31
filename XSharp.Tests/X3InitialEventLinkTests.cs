using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class X3InitialEventLinkTests
{
    private const int Status = 0x10C, Dirty = Status + 0xC568, Data = Dirty + 0xC568;
    private const int Directory = 0x5AE46C + 0xF800, First = Directory / 4096;
    private const int At = Data + 4096 + Directory % 4096, Links = At + 514;

    private static byte[] DirectoryState(int count)
    {
        var state = new byte[Data + 3 * 4096 + 149];
        state[Dirty + 0x210] = 1; // The .invis page is omitted.
        state[Dirty + 0x5AE] = 1;
        state[Status + First] = state[Status + First + 1] = 2;
        state[Dirty + First] = state[Dirty + First + 1] = 1;
        for (int column = 0; column <= 256; column++)
            BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(At + 2 * column),
                (ushort)(0xFA02 + 5 * System.Math.Min(column, count)));
        return state;
    }

    [Fact]
    public void APartialSecondPageCannotSupplyTheRestOfTheDirectory()
    {
        byte[] state = DirectoryState(151);
        state[Links] = 1;
        state[Links + 5 * 80] = 0x87;
        state[Links + 5 * 81] = 1;
        state[Links + 5 * 150] = 0x87;
        var saved = BsnesCx4Waterbox.X3EventLinks(state);
        Assert.Equal(151, saved.Length);
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state.AsSpan(0, state.Length - 1)).IsEmpty);
        state[Dirty + First + 1] = 0;
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state).IsEmpty);
        state[Dirty + First + 1] = 1;
        state[Status + First] = 0;
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state).IsEmpty);
        state.AsSpan().Clear();
        Assert.Equal(1, saved.Span[0]);
        Assert.Equal(0x87, saved.Span[80]);
        Assert.Equal(1, saved.Span[81]);
        Assert.Equal(0x87, saved.Span[150]);
    }

    [Fact]
    public void AShortListFitsInOnePageAndInvalidColumnBoundsDoNotLeakLinks()
    {
        byte[] state = DirectoryState(80);
        state[Dirty + First + 1] = 0;
        Assert.Equal(80, BsnesCx4Waterbox.X3EventLinks(state).Length);
        state[At + 6]++;
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state).IsEmpty);
        state = DirectoryState(81);
        state[Dirty + First + 1] = 0; // The flag fits, the last four bytes do not.
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state).IsEmpty);
        state = DirectoryState(80);
        BinaryPrimitives.WriteUInt16LittleEndian(state.AsSpan(At + 6), 0xFA02);
        Assert.True(BsnesCx4Waterbox.X3EventLinks(state).IsEmpty);
        Assert.Equal(204, BsnesCx4Waterbox.X3EventLinks(DirectoryState(204)).Length);
        Assert.True(BsnesCx4Waterbox.X3EventLinks(DirectoryState(205)).IsEmpty);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void AStartWithoutTheDirectoryStillImportsLowRam(OriginalGame game)
    {
        byte[] ram = new byte[8192];
        ram[0x1D18] = 1;
        var movie = DemoMovieTests.SavedMovie(5, "|..|............|", ram, cx4Game: game);
        var start = MovieSceneTrace.RequireStartup(movie);
        Assert.Equal(game, start.Game);
        Assert.True(start.InitialX3EventLinks.IsEmpty);
        Assert.Equal(1, start.LowRam.Span[0x1D18]);
    }
}
