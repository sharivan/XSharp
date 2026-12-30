using System.Reflection;
using System.Security.Cryptography;
using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Box ChopApproach = new(2816, 256, 1536, 512);
    private static readonly Box ChopRoom = new(3584, 280, 256, 224);

    private ChopRegister EnterChopRoom(bool inputLocked = false, Action? beforeGate = null)
    {
        PrepareX2CameraPool(false);
        Prepare(typeof(ChopRegister));
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = ChopApproach;
        engine.Camera.SetOrigin(3712, 408, false);
        engine.StageSize = (256, 224);
        var player = Target();
        player.InputLocked = inputLocked;
        player.Origin = (3615.75, 440);
        var body = engine.Entities.Create<ChopRegister>(new { Origin = new Vector(3704, 392) }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        TickChop(body);
        Assert.Equal(ChopPhase.Waiting, body.Motion.Phase);
        Assert.Equal(ChopApproach, engine.CameraConstraintsBox);
        Assert.Equal(inputLocked, player.InputLocked);
        beforeGate?.Invoke();
        player.Origin = (3616, 440);
        TickChop(body);
        return body;
    }

    private void TickChop(ChopRegister actor)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    public sealed class CentipedeCamera : NativeCameraBoundsController { }

    [Fact]
    public void ChopRegisterRestoresThePendingDestinationInsteadOfThePublishedBounds()
    {
        CentipedeCamera controller = null!;
        var destination = new Box(3072, 256, 1280, 384);
        var actor = EnterChopRoom(beforeGate: () =>
        {
            engine.Camera.NoConstraints = engine.NoCameraConstraints = false;
            engine.Camera.FocusOn = engine.Player;
            var type = typeof(CentipedeCamera);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
            controller = engine.Entities.Create<CentipedeCamera>().Target;
            controller.Spawn();
            controller.NotifySpawn();
            controller.PostSpawn();
            controller.PreThink();
            controller.DoFrame();
            controller.OnCameraConstraintsRequested(destination);
            Assert.Equal(destination, controller.RequestedSceneBounds);
        });
        Assert.Equal(ChopRoom, controller.RequestedSceneBounds);
        Assert.Equal(ChopApproach, engine.CameraConstraintsBox);
        Assert.False(controller.HasPendingBoundsRequest);
        actor.Kill();
        Assert.Equal(destination, controller.RequestedSceneBounds);
        Assert.False(controller.HasPendingBoundsRequest);
    }

    [Theory]
    [InlineData(0x0000, typeof(SmallHealthRecover), false)]
    [InlineData(0x1400, typeof(BigHealthRecover), false)]
    [InlineData(0xDB00, typeof(SmallAmmoRecover), false)]
    [InlineData(0x4100, typeof(BigAmmoRecover), false)]
    [InlineData(0x5000, typeof(LifeUp), false)]
    [InlineData(0x0000, typeof(SmallHealthRecover), true)]
    [InlineData(0x5000, typeof(LifeUp), true)]
    public void ChopRegisterRetainsTheRoomUntilTheLastDestructionTick(ushort seed, Type expected, bool full)
    {
        var actor = EnterChopRoom();
        PrepareDropSheet(expected);
        if (full)
        {
            engine.UseOriginalObjectSlots = true;
            var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
            for (int i = 0; i < 16; i++) Assert.True(items.TryAllocate(2000 + i, out _));
        }
        Assert.Equal(1, actor.Layer);
        Assert.Equal(ChopRoom, engine.CameraConstraintsBox);
        Assert.True(engine.Player.InputLocked);
        for (int i = 0; i < 470 && actor.Motion.Phase != ChopPhase.Resting; i++)
        {
            Assert.True(engine.Player.InputLocked);
            TickChop(actor);
        }
        Assert.Equal(ChopPhase.Resting, actor.Motion.Phase);
        Assert.False(engine.Player.InputLocked);
        actor.Break();
        for (int i = 0; i < 254; i++) TickChop(actor);
        Assert.Equal(ChopRoom, engine.CameraConstraintsBox);
        Assert.Empty(engine.Entities.OfType<Item>());
        var position = actor.Motion.Center.RoundToFloor();
        // The next clock has no random burst. Only the terminal draw remains.
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 514L);
        var restored = new Box(3584, 256, 768, 512);
        int draws = 0;
        engine.RNG.UpdateSeed(seed);
        engine.RNG.Advanced += (_, _) =>
        {
            draws++;
            Assert.False(actor.MarkedToRemove);
            Assert.Equal(restored, engine.CameraConstraintsBox);
        };
        TickChop(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(restored, engine.CameraConstraintsBox);
        Assert.Equal(1, draws);
        if (full)
            Assert.Empty(engine.Entities.OfType<Item>());
        else
        {
            var item = Assert.Single(engine.Entities.OfType<Item>());
            Assert.IsType(expected, item);
            Assert.Equal(position, item.Origin);
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ChopRegisterAbandonmentReleasesOnlyItsOwnLocks(bool lockedBefore, bool redirected)
    {
        var actor = EnterChopRoom(lockedBefore);
        Assert.Equal(ChopRoom, engine.CameraConstraintsBox);
        Assert.True(engine.Player.InputLocked);
        if (redirected)
            engine.SetCameraConstraints((3840, 512), (-128, 0), (128, 0), (0, -112), (0, 112));
        actor.Kill();
        Assert.Equal(lockedBefore, engine.Player.InputLocked);
        Assert.Equal(redirected ? new Box(3712, 400, 256, 224) : ChopApproach, engine.CameraConstraintsBox);
    }

    [Fact]
    public void ChopRegisterProjectsTheBladeAndHubInBothRoomColors()
    {
        var actor = EnterChopRoom();
        for (int i = 0; i < 470 && actor.Motion.Phase != ChopPhase.Resting; i++) TickChop(actor);
        Assert.Equal(ChopPhase.Resting, actor.Motion.Phase);
        var sheet = Get<List<SpriteSheet>>("spriteSheets")[Get<Dictionary<string, int>>("spriteSheetsByName")[ChopRegister.Data.Key]];
        var frame = sheet.GetFrameSequence("Original")[actor.CurrentAnimation.CurrentFrame];
        typeof(SpriteSheet.Frame).GetField("<Texture>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(frame, new Mock<ITexture>().Object);
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        int age = actor.ControllerAge;
        actor.Render(null!);
        var strokes = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.FillRectangle)).ToArray();
        Assert.NotEmpty(strokes);
        var colors = strokes.Select(i => (Color)i.Arguments[1]).Distinct().ToArray();
        Assert.Equal(2, colors.Length);
        Assert.Contains(Color.FromBgra(SnesTileRenderer.Color(0x7D08)), colors);
        Assert.Contains(Color.FromBgra(SnesTileRenderer.Color(0x23E8)), colors);
        Assert.DoesNotContain(mock.Invocations, i => i.Method.Name == nameof(BaseEngine.RenderSprite));
        Assert.Equal(age, actor.ControllerAge);
    }

    // Independent CPU model in tools/parity/native_cx4_geometry.py. Cover
    // a growing pose, both full-length axes and a tilted combat rotation.
    [Theory]
    [InlineData(32, 0, 122, 1, "4DB83FBEDCF55F1F121F5CA4710DF024C8EC5A69A4C3D6F07F08F22C8A8A4FB2")]
    [InlineData(32, 0, 64, 72, "6539B3D4BBB4A150D79CB62CA973BFF002C4C736D44BF1B11964F39B0F5C3560")]
    [InlineData(32, 0, 32, 72, "CA8CC4F85C00FA7F281B0D922B28B2734A1824DFC2D1E85EA92C52D4D4B18774")]
    [InlineData(48, 37, 112, 72, "214F438F19C06B36A30E5FDA1BCC6D456DB0843E44711A1EA30889D6DF879B78")]
    public void ChopRegisterSubmitsEveryProjectedSegmentAndCombinesBothBitplanes(
        int pitch, int yaw, int angle, int scale, string expected)
    {
        Assert.True(ChopWireframe.Available);
        var pixels = new byte[96 * 96];
        Array.Fill(pixels, (byte)0xFF);
        ChopWireframe.Surface.Draw(pitch, yaw, angle, scale, pixels);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(pixels)));
    }
}
