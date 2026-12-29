using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3MacRescueTests
{
    private sealed class ProgramFact : FactAttribute
    {
        public ProgramFact()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA program.";
        }
    }

    [ProgramFact]
    public void IntegerSwapPrecedesTheTextAndFullHealthFollowsTheLastHiddenDisplacement()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        X3MacStageTests.Arrival(stage);
        var engine = stage.Game;
        var layout = engine.World.ForegroundLayout;
        var owner = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        var player = engine.Player;
        Assert.True(player.TryLockSceneInput(owner));
        Assert.True(player.TryEnterX3IntroZero(owner, (6204, 679)));
        player.ReleaseSceneInput(owner);
        player.Health = 11;
        player.Origin = new Vector(6204, 679) + Fractions(217, 97);
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool one)
        {
            int offset = (address >> 16 & 127) * 32768 + (address & 32767);
            return one ? image[offset] : image[offset] | image[offset + 1] << 8;
        }

        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        void Record(Vector point)
        {
            writer.Write((ushort)point.X.Floor());
            writer.Write((ushort)((point.X.RawValue >> 8) & 255));
            writer.Write((ushort)point.Y.Floor());
            writer.Write((ushort)((point.Y.RawValue >> 8) & 255));
        }

        Vector camera = (6144, 512), velocity = default;
        var walk = new X3PlayerApproachControl();
        var facing = Direction.RIGHT;
        X3CapsuleDialogueWindowControl? window = null;
        X3CapsuleDialogueTextControl? text = null;
        bool printing = false;
        bool Swap(ref Vector captive) => player.TryRestoreX3IntroPilot(owner, ref captive);
        var actor = new X3MacRescueControl();
        actor.Start(new Vector(6272, 592) + Fractions(18, 199), Read);
        for (int i = 0; i < 9; i++)
            actor.Advance(camera, layout, false, false, false, Swap, Read, Read);
        Assert.Equal(52, actor.Pose);
        actor.Wake();
        for (int tick = 0; tick < 410; tick++)
        {
            if (tick > 0)
            {
                actor.Advance(camera, layout, walk.Stationary, printing,
                    text?.Snapshot is { Visible: 1, Mouth: 0 }, Swap, Read, Read);
                if (actor.StartWalk) walk.Begin(engine, owner, camera.X.Floor() + 80);
                if (!actor.Zero)
                {
                    var result = walk.Tick(player.Origin.X.Floor(), true, velocity, facing);
                    velocity = result.Frame.Velocity;
                    facing = result.Direction;
                    player.Origin += result.Frame.Motion;
                }
            }
            if (actor.Speak)
            {
                Assert.Equal(30, tick);
                printing = true;
                window = new();
            }
            if (window?.Active == true)
            {
                var step = window.Advance(new(ResourceBusy: actor.Speak, TextRunning: text?.Active == true));
                Assert.Equal(tick == 31, step.RequestFont);
                Assert.Equal(tick == 122, step.BeginText);
                if (step.BeginText) text = new(image.AsSpan(0x39 * 0x8000 + 0x6460, 162));
                if (step.FinishPrinting) printing = false;
            }
            if (text?.Active == true)
                text.Advance(new(AdvanceRequested: true, Frame: unchecked((byte)tick)));
            if (actor.Retired)
            {
                Assert.Equal(409, tick);
                Assert.True(player.TryFinishX3Intro(owner));
                walk.End(owner, cancelled: true);
            }
            Record(player.Origin);
            Record(actor.Origin);
            writer.Write((byte)actor.Phase);
            writer.Write((byte)(actor.Zero ? 0x4A : 0));
            writer.Write((byte)actor.Pose);
            writer.Write((byte)actor.Flags);
            writer.Write((byte)actor.Remaining);
            Assert.Equal(tick < 30, player.PlayingX3Zero);
            Assert.Equal(tick < 409 ? 11 : 16, (int)player.Health);
        }
        Assert.True(actor.Retired);
        Assert.False(player.InputLocked);
        Assert.Equal("8652AAE0C3CC643E70FD2481F0446C3341565860CF3D1A65136E84B1FB97E62C",
            Convert.ToHexString(SHA256.HashData(output.ToArray())));

        static Vector Fractions(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }
}
