using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.LevelSandbox;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SnailCliffTests
{
    [Theory]
    [InlineData(313, "BC8538026F85136520DFEA713B255C969B716BB98A0BB39A6F35D254F948B845")]
    [InlineData(296, "5903D7E7EC412309EB55235A29F07D1C1A7F7DDE9D816F2B10A423D0A60D24FC")]
    [InlineData(0, "1B1E408DED1A94375E006187680F79EDB9DE35205A476F62A99B0DC213381065")]
    public void VerticalFollowThroughTheShaftUsesThePreviousRequest(int lastJump, string expected)
    {
        var options = Assert.Single(SandboxContent.CreateModules().OfType<X2GameplayModule>());
        Assert.True(options.EnableNativeCameraBounds);
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: options.EnableNativeCameraBounds);
        bool right = lastJump == 0;
        var controller = Start(stage, right);
        var camera = stage.Game.Camera;
        using var fields = new MemoryStream();
        using var words = new BinaryWriter(fields);
        using var route = new MemoryStream();
        using var sample = new BinaryWriter(route);
        for (int i = 1; i <= (right ? 180 : 400); i++)
        {
            stage.Tick(right ? i < 10 ? Keys.NONE : Keys.RIGHT : Approach(i, lastJump));
            var active = controller.EffectiveBounds;
            var requested = controller.RequestedBounds;
            int top = camera.Top.Floor();
            // test_x2_snail_passage compares the foreground including the
            // impact pulse, both sets of limits, player subpixels and HP.
            var player = stage.Game.Player;
            sample.Write((ushort)player.Origin.X.Floor());
            sample.Write((ushort)player.Origin.Y.Floor());
            sample.Write((ushort)camera.EventScroll.X.Floor());
            sample.Write((ushort)top);
            sample.Write((byte)(player.Origin.X.RawFracPart >> 8));
            sample.Write((byte)(player.Origin.Y.RawFracPart >> 8));
            sample.Write((ushort)active.MinX);
            sample.Write((ushort)active.MaxX);
            sample.Write((ushort)active.MinY);
            sample.Write((ushort)active.MaxY);
            sample.Write((ushort)requested.MinX);
            sample.Write((ushort)requested.MaxX);
            sample.Write((ushort)requested.MinY);
            sample.Write((ushort)requested.MaxY);
            sample.Write((byte)player.Health.Floor());
            if (right && i == 30) Assert.Equal(687, player.Origin.Y.Floor());
            if (!right && i == 267) Assert.Equal(136u, player.Origin.X.RawFracPart >> 8);
            if (lastJump == 296 && i == 312) Assert.Equal(14, player.Health.Floor());
            if (right && i == 155)
            {
                Assert.Equal((4866, 4866), ((int)active.MinX, (int)active.MaxX));
                Assert.Equal((5120, 5120), ((int)requested.MinX, (int)requested.MaxX));
            }
            if (!right && i is 286 or 287 or 288 or 298)
                Assert.Equal(i switch { 286 => 609, 287 => 607, 288 => 606, _ => 586 }, top);
            if (right && i is 1 or 2 or 3)
                Assert.Equal(i == 3 ? 573 : 575, top);
            words.Write((ushort)top);
            words.Write((ushort)active.MinY);
            words.Write((ushort)active.MaxY);
            words.Write((ushort)requested.MinY);
            words.Write((ushort)requested.MaxY);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(fields.ToArray())));
        Assert.Equal(lastJump switch
        {
            0 => "1DFD0D6C4E261EBE98A6E49C954D13CF7A7A20CAA4CEB23125447112D595D318",
            313 => "2B1F121132D3A35BC317E6B713C3A0A0F53B69F9EF75BDEB5B6E77A053A959AA",
            296 => "165C8F2F2EA01A66DA1FCAEBECE1B268E3A0BEDFA1E409CB0F7FFB9DE0BD47DC",
            _ => throw new ArgumentOutOfRangeException(nameof(lastJump))
        }, Convert.ToHexString(SHA256.HashData(route.ToArray())));
    }

    private static NativeCameraBoundsController Start(PackagedStage stage, bool right)
    {
        stage.LoadX2(6, 2);
        var game = stage.Game;
        for (int i = 0; i < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; i++)
            stage.Tick();
        var player = game.Player;
        Assert.Equal(new Vector(3184, 879), player.Origin);
        var camera = game.Camera;
        var controller = Assert.Single(game.Entities.OfType<NativeCameraBoundsController>());

        // One placement after READY. Rebuild columns at this viewport
        // before the first input. Do not reposition X during the approach.
        player.Origin = right ? (4960, 671) : (4840, 687);
        camera.SetOrigin(right ? (4960, 703) : (4840, 687), false);
        camera.FocusOn = player;
        game.NoCameraConstraints = camera.NoConstraints = false;
        var limits = new byte[X2SceneMemory.BytesPerFrame];
        void Word(int offset, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(limits.AsSpan(offset), value);
        Word(0x1E66, 4624);
        Word(0x1E68, 4864);
        Word(0x1E6A, 512);
        Word(0x1E6C, 1280);
        Word(0x1E6E, 4624);
        Word(0x1E70, 4864);
        Word(0x1E78, 512);
        Word(0x1E7E, 1280);
        controller.RestoreMovie(limits);
        game.RestartImportedCameraEvents([]);

        return controller;
    }

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 256)]
    [InlineData(true, 122)]
    public void StandardDoorIncludesBothEdgesAndFollowsTheCurrentWholePixel(bool slots, int offset)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        Start(stage, true);
        var game = stage.Game;
        var player = game.Player;
        for (int visit = 1; visit <= 102; visit++)
        {
            stage.Tick(visit < 10 ? Keys.NONE : Keys.RIGHT);
            VerifyImpact(visit);
        }
        var door = Assert.Single(game.Entities.OfType<BossDoor>(), d => d.Origin.X.Floor() == 5112);
        Assert.False(player.CrossingBossDoor);
        int contact = 5093 * 256 + offset;
        if (offset == 200)
        {
            Assert.Equal(contact - 376, player.Origin.X.RawValue >> 8);
            var walking = player.Hitbox;
            foreach (int fraction in new[] { 0, 255 })
                for (int x = -21; x <= 21; x++)
                    for (int y = -28; y <= 30; y++)
                    {
                        var sample = new Vector(FixedSingle.FromSubpixels(((5112 + x) << 8) + fraction),
                            FixedSingle.FromSubpixels(((679 + y) << 8) + fraction));
                        Assert.Equal(x is >= -19 and <= 19 && y is >= -25 and <= 27,
                            door.IntersectsHitbox(walking + (sample - player.Origin)));
                    }
        }
        else
        {
            // Preserve both incoming fractions from each of the two
            // jumping approaches before the last walking step.
            int y = offset == 256 ? 176019 : 175896;
            player.Origin = (FixedSingle.FromSubpixels(contact - 376), FixedSingle.FromSubpixels(y));
        }
        using var rows = new MemoryStream();
        using var stream = new BinaryWriter(rows);
        for (int age = 0; age <= 252; age++)
        {
            stage.Tick(Keys.RIGHT);
            Assert.Equal(age < 252, player.CrossingBossDoor);
            Assert.Equal(contact + 116 * System.Math.Clamp(age - 52, 0, 118), player.Origin.X.RawValue >> 8);
            Assert.Equal(687, player.Origin.Y.Floor());
            Assert.Equal(512, game.Camera.Top.Floor());
            Assert.Equal(age switch
            {
                < 52 => BossDoorState.OPENING,
                < 170 => BossDoorState.OPEN,
                < 252 => BossDoorState.CLOSING,
                _ => BossDoorState.READY
            }, door.State);
            VerifyImpact(103 + age);
            int left = game.Camera.Left.Floor();
            stream.Write((int)(player.Origin.X.RawValue >> 8));
            stream.Write((int)(player.Origin.Y.RawValue >> 8));
            stream.Write((ushort)left);
            stream.Write((ushort)game.Camera.Top.Floor());
            stream.Write((byte)door.State);
            if (offset == 200 && age is 101 or 102 or 103 or 104)
                Assert.Equal(4984 + 2 * (age - 101), left);
            if (age == 168) Assert.True(left < 5120);
            if (age >= 169) Assert.Equal(5120, left);
        }
        Assert.Equal(offset switch
        {
            200 => "B0D26F296D576C680C1DFB0009046F406550D6C8153FD09096DCD2E38C4911C3",
            256 => "0CE62D843D6941286A71DB20851AB52D9562B8F5B85F1BEA8C41F9A3A3319685",
            _ => "B5526A1D2CA2254CC7A142DEFC1BD6402CEA41B3929882509BDC1973859C7E3C"
        }, Convert.ToHexString(SHA256.HashData(rows.ToArray())));

        void VerifyImpact(int visit)
        {
            if (visit > 140 || offset != 200) return;
            int pulse = (visit is >= 50 and <= 76 or >= 100 and <= 126) && (visit & 1) == 0 ? 3 : 0;
            Assert.Equal(game.Camera.Left.Floor() + pulse, game.Camera.EventScroll.X.Floor());
        }
    }

    private static Keys Approach(int visit, int lastJump)
    {
        var pad = visit is >= 7 and < 40 or >= 155 ? Keys.RIGHT :
            visit is >= 40 and < 103 ? Keys.LEFT : Keys.NONE;
        if (visit is >= 51 and < 75 or >= 152 and < 177 or >= 271 and < 295 ||
            visit >= lastJump && visit < lastJump + 24)
            pad |= Keys.JUMP;
        return pad;
    }
}
