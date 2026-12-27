using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(Blecker), 18, "3C809EB568D0FDB7B1B4349F2402F3E5A04610BD15A7558F2931CD6D808590C9")]
    [InlineData(typeof(Installer), 11, "9512718A7D69893373B7EFB5FFAF1E3684E27BC847023FB90126D8D216D8531C")]
    public void CentipedeBlockPosesMatchTheLoadedTilesColorsAndPivots(Type type, int count, string expected)
    {
        var art = (type == typeof(Blecker) ? Blecker.Data : Installer.Data).Art;
        using var stream = type.Assembly.GetManifestResourceStream($"XSharp.Enemies.X2.Assets.Enemies.{type.Name}.png");
        var (width, _, pixels) = CommonEnemyArtTests.ReadPng(stream!);
        Assert.Equal(count, art.Frames.Length);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var frame in art.Frames)
        {
            int[] bounds = [frame.OriginX, frame.OriginY, frame.Width, frame.Height];
            hash.AppendData(MemoryMarshal.AsBytes(bounds.AsSpan()));
            for (int y = 0; y < frame.Height; y++)
                hash.AppendData(pixels.AsSpan(4 * ((frame.Top + y) * width + frame.Left), 4 * frame.Width));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Fact]
    public void BleckerShaftKeepsTheObjectBankPresentAtSpawn()
    {
        var (_, blocks) = LoadBleckerRecess(true);
        var trigger = engine.CurrentLevelPackage.Entries["entities/entities.json"].EnumerateArray()
            .Where(row => row.GetProperty("ClassName").GetString() == "trigger_change_dynamic_property")
            .Select(row => row.GetProperty("Properties"))
            .Single(row => row.GetProperty("prop").GetString() == "objectTile" &&
                row.GetProperty("origin").GetProperty("x").GetString() == "5952");
        Assert.Equal(8, trigger.GetProperty("forward").GetInt32());
        Assert.Equal(8, engine.ObjectTile);
        Assert.All(blocks, block => Assert.Equal((byte)6, block.OriginalObjectPalette));

        SetCentipedeObjectBank(5);
        TickBlecker(blocks[0]);
        Assert.Equal((byte)6, blocks[0].OriginalObjectPalette);
        var next = (Blecker)Spawn(typeof(Blecker));
        Assert.Equal((byte)7, next.OriginalObjectPalette);
        SetCentipedeObjectBank(8);
        Assert.Equal((byte)7, next.OriginalObjectPalette);
    }

    [Theory]
    [InlineData(0, 1761, 1816, 424, 4)]
    [InlineData(3, 2409, 2584, 392, 5)]
    [InlineData(7, 6481, 6568, 1320, 4)]
    public void InstallerAlarmColorAndLockFramesFollowTheActiveRoute(int pattern, int gate, int x, int y, byte palette)
    {
        var actor = StartInstaller(pattern, gate, new Box(x - 216, y - 120, 464, 512), false);
        Assert.Equal(new Vector(x, y), actor.Origin);
        Assert.Equal(palette, actor.OriginalObjectPalette);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.True(actor.Visible);
        Assert.Equal(48, actor.CollisionBox.Width.Floor());
        Assert.Equal(52, actor.Hitbox.Width.Floor());
        CheckInstallerPatch(x, y, false);
        // Move the player above the route. The gate still reads the integer X.
        engine.Player.Origin = (gate, y - 80);
        for (int t = 0; t < 240 && actor.CurrentAnimation.CurrentFrame == 0; t++)
            StepInstaller(actor);
        for (int t = 0; t < 11; t++)
        {
            Assert.Equal(3 + System.Math.Min(4, t / 2), actor.CurrentAnimation.CurrentFrame);
            Assert.True(actor.Visible);
            Assert.Equal(palette, actor.OriginalObjectPalette);
            StepInstaller(actor);
        }
        if (pattern == 7)
            Assert.True(actor.MarkedToRemove);
        else
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(-33, Direction.NONE)]
    [InlineData(-32, Direction.RIGHT)]
    [InlineData(32, Direction.LEFT)]
    [InlineData(33, Direction.NONE)]
    public void InstallerSidesUseTheReceiverInsteadOfThePaintedSquare(int dx, Direction side)
    {
        var (player, blocks) = LoadCentipedeBlocks<Installer>(true,
            new Box(1664, 192, 480, 320), (1816, 424), 0x39, 34);
        var actor = Assert.Single(blocks);
        Assert.Equal(CollisionData.SOLID, actor.CollisionData);
        var origin = actor.Origin + (dx, 0);
        FallAtX2Encounter(player, origin, side == Direction.LEFT ? Direction.LEFT : Direction.RIGHT);
        player.RefreshSolidContacts();
        player.Tick(Keys.NONE, true);
        StepInstaller(actor);
        Assert.Equal(origin.X, player.Origin.X);
        Assert.Equal(new PlayerSolidContact(side, side), actor.GetPlayerSolidContact(player));
        player.RefreshSolidContacts();
        player.Tick(Keys.JUMP, true);
        Assert.Equal(side != Direction.NONE, player.WallJumping);
    }
}
