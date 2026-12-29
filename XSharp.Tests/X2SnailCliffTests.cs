using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.LevelSandbox;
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
        bool right = lastJump == 0;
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

        using var fields = new MemoryStream();
        using var words = new BinaryWriter(fields);
        for (int i = 1; i <= (right ? 180 : 400); i++)
        {
            stage.Tick(right ? i < 10 ? Keys.NONE : Keys.RIGHT : Approach(i, lastJump));
            var active = controller.EffectiveBounds;
            var requested = controller.RequestedBounds;
            int top = camera.Top.Floor();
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
