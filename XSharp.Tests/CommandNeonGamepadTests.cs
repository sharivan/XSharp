using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Input;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class NeonGamepad : IJoystick, IJoystickState, ICapabilities
    {
        public bool[] Buttons { get; } = new bool[12];
        public int[] PointOfViewControllers { get; } = [-1];
        public int ButtonCount => Buttons.Length;
        public int PointOfViewCount => PointOfViewControllers.Length;
        public ICapabilities Capabilities => this;
        public IJoystickState GetCurrentState() => this;
        public bool Disconnected { get; set; }
        public void Poll()
        {
            if (Disconnected)
                throw new IOException("Gamepad disconnected.");
        }
        public void Dispose() { }
    }

    private NeonGamepad ConnectNeonGamepad()
    {
        var pad = new NeonGamepad();
        Set("joystick", pad);
        var console = ConsoleForTest();
        console.SetBinding("joy9", "+attack");
        console.SetBinding("joy10", "+jump");
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        return pad;
    }

    private Keys ReadNeonInput(params Key[] keys)
    {
        var keyboard = new Mock<IKeyboard>();
        keyboard.Setup(k => k.GetCurrentState()).Returns(new ConsoleKeyboard(keys));
        Set("keyboard", keyboard.Object);
        // Exercise the host's keyboard + gamepad polling order. As in OnFrame,
        // consume transient console presses once per accepted input sample.
        var input = (Keys)typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, [false])!;
        Set("consolePressedButtons", Keys.NONE);
        return input;
    }

    [Theory]
    [InlineData(OriginalGame.X2, Keys.RIGHT, 9000, 5, 6, 8, 6)]
    [InlineData(OriginalGame.X3, Keys.UP, 0, 4, 4, 32, 7)]
    public void RemappedGamepadCommandNeonReleaseCombinesFreshJumpWithShotUp(
        OriginalGame game, Keys tap, int pov, int held, int neutral, int dashTicks, int jumpTicks)
    {
        // Moth and Catfish tap lengths, starting from an isolated charged fall.
        // Joy9 and Joy10 are custom binds. Direction comes from the POV hat.
        var pad = ConnectNeonGamepad();
        var player = PrepareCommandNeonRelease(game);
        pad.Buttons[8] = true;
        pad.Buttons[9] = true;
        pad.PointOfViewControllers[0] = pov;
        for (int i = 0; i < held; i++)
            player.Tick(ReadNeonInput());
        pad.PointOfViewControllers[0] = -1;
        for (int i = 0; i < neutral; i++)
            player.Tick(ReadNeonInput());

        pad.PointOfViewControllers[0] = pov;
        for (int i = 0; i < dashTicks; i++)
        {
            pad.Buttons[9] = i < jumpTicks;
            player.Tick(ReadNeonInput());
            Assert.True(player.AirDashing && player.CommandDashSnapshot.Active);
            Assert.Equal(tap | Keys.SHOT | (i < jumpTicks ? Keys.JUMP : Keys.NONE), player.PhysicalKeys);
        }
        var position = player.Origin;
        pad.Buttons[8] = false;
        pad.Buttons[9] = true;
        player.Tick(ReadNeonInput());
        Assert.Equal(tap | Keys.JUMP, player.PhysicalKeys);
        Assert.True(player.WasPressingShot && !player.PressingShot && player.PressedJump);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: false, Air: true, PendingSelector: > 0 });
        Assert.Equal(tap == Keys.UP, player.NativeArmFiringState.UpwardDash);
        Assert.Equal(position, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        player.Tick(ReadNeonInput());
        Assert.False(player.PressedJump);
        Assert.Equal(FixedSingle.FromSubpixels(-1299), player.Velocity.Y);
        Assert.Equal(position.Y + player.Velocity.Y, player.Origin.Y);
    }

    [Theory]
    [InlineData(OriginalGame.X2, "+left", Keys.LEFT)]
    [InlineData(OriginalGame.X3, "+up", Keys.UP)]
    public void RemappedGamepadCommandNeonReleaseRetainsOneNeutralUpdate(OriginalGame game, string bind, Keys tap)
    {
        var pad = ConnectNeonGamepad();
        engine.Console.SetBinding("joy11", bind);
        var player = PrepareCommandNeonRelease(game);
        pad.Buttons[8] = true;
        pad.Buttons[10] = true;
        player.Tick(ReadNeonInput());
        Assert.Equal(tap | Keys.SHOT, player.Keys);
        pad.Buttons[10] = false;
        player.Tick(ReadNeonInput());
        Assert.Equal(Keys.SHOT, player.Keys);
        pad.Buttons[10] = true;
        pad.Buttons[8] = false;
        pad.Buttons[9] = true;
        player.Tick(ReadNeonInput());
        Assert.Equal(tap | Keys.JUMP, player.Keys);
        Assert.True(player.CommandDashSnapshot.Started);
        Assert.True(player.NativeArmFiringState is { Active: true, Second: false, Air: true });
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }

    [Fact]
    public void RemappedGamepadReleaseRetainsKeyboardHoldsAndDefaultButtons()
    {
        var pad = ConnectNeonGamepad();
        pad.Buttons[8] = true;
        Assert.Equal(Keys.SHOT | Keys.LEFT, ReadNeonInput(Key.Left, Key.V));
        pad.Buttons[8] = false;
        pad.Buttons[0] = true; // Default Jump.
        Assert.Equal(Keys.SHOT | Keys.JUMP | Keys.LEFT, ReadNeonInput(Key.Left, Key.V));
        Assert.Equal(Keys.JUMP | Keys.LEFT, ReadNeonInput(Key.Left));
        pad.Buttons[8] = true;
        Assert.Equal(Keys.SHOT | Keys.JUMP, ReadNeonInput());
        pad.Disconnected = true;
        Assert.Equal(Keys.RIGHT, ReadNeonInput(Key.Right));
        Assert.Equal(Keys.NONE, ReadNeonInput());
    }
}
