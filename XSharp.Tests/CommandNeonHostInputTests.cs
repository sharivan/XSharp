using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Input;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X2, "keyboard", false)]
    [InlineData(OriginalGame.X2, "keyboard", true)]
    [InlineData(OriginalGame.X2, "default", false)]
    [InlineData(OriginalGame.X2, "default", true)]
    [InlineData(OriginalGame.X2, "mapped", false)]
    [InlineData(OriginalGame.X2, "mapped", true)]
    [InlineData(OriginalGame.X2, "mixed", false)]
    [InlineData(OriginalGame.X2, "mixed", true)]
    [InlineData(OriginalGame.X3, "keyboard", false)]
    [InlineData(OriginalGame.X3, "keyboard", true)]
    [InlineData(OriginalGame.X3, "default", false)]
    [InlineData(OriginalGame.X3, "default", true)]
    [InlineData(OriginalGame.X3, "mapped", false)]
    [InlineData(OriginalGame.X3, "mapped", true)]
    [InlineData(OriginalGame.X3, "mixed", false)]
    [InlineData(OriginalGame.X3, "mixed", true)]
    public void CommandNeonReleaseHostPollingMatchesMovieLaunchWithAndWithoutStepping(
        OriginalGame game, string source, bool stepping)
    {
        // Moth 408 -> 428 and Catfish heart 339 -> 380. Drive the native
        // transfer from charged ascent through the first moving arm tick.
        bool x2 = game == OriginalGame.X2;
        var console = ConsoleForTest();
        var player = x2 ? StartMothCommandNeon(out _) : PrepareCommandNeonRelease(game);
        if (!x2)
        {
            player.AscendingJump(9);
            player.Direction = Direction.LEFT;
            player.Velocity = ArmorAirDashTests.Velocity(376, 915);
            player.RestoreNativeBusterCharge(new(139, 6, 2, 1, 0));
            player.PushKeys(Keys.JUMP | Keys.SHOT);
        }
        Vector start = player.Origin;
        var pad = new NeonGamepad();
        if (source != "keyboard")
        {
            Set("joystick", pad);
            console.Variables["joy_layout"].Set("xbox");
            if (source is "mapped" or "mixed")
                engine.BindGamepadAction(Keys.SHOT, 8);
            if (source == "mapped")
            {
                engine.BindGamepadAction(Keys.JUMP, 9);
                console.SetBinding("joy11", x2 ? "+right" : "+up");
            }
        }
        var keyboard = new Mock<IKeyboard>();
        var state = new ConsoleKeyboard([]);
        keyboard.Setup(k => k.GetCurrentState()).Returns(() => state);
        Set("keyboard", keyboard.Object);
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        Set("frameAdvance", stepping);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var poll = typeof(BaseEngine).GetMethod("HandleInput", flags)!;
        var stepRequest = typeof(BaseEngine).GetField("consoleStep", flags)!;
        var heldKeys = typeof(BaseEngine).GetProperty("ConsoleButtonState", flags)!;

        int held = x2 ? 5 : 4, secondTap = x2 ? 11 : 8, release = x2 ? 19 : 40;
        for (int age = 0; age <= release + 1; age++)
        {
            bool direction = age < held || age >= secondTap;
            bool shoot = age < release;
            bool jump = age < secondTap + (x2 ? 6 : 7) || age >= release;
            var keys = new List<Key>();
            if (source == "keyboard")
            {
                if (direction) keys.Add(x2 ? Key.Right : Key.Up);
                if (shoot) keys.Add(Key.V);
            }
            else
            {
                pad.Buttons[source == "default" ? 2 : 8] = shoot;
                if (source == "mapped")
                    pad.Buttons[10] = direction;
                else
                    pad.PointOfViewControllers[0] = !direction ? -1 : x2 ? 9000 : 0;
            }
            if (source is "keyboard" or "mixed")
            {
                if (jump) keys.Add(Key.C);
            }
            else
                pad.Buttons[source == "default" ? 0 : 9] = jump;

            // Read hardware while frozen too. Only a granted step consumes
            // console pulses or delivers an input to the player, as in OnFrame.
            for (int polls = stepping ? 2 : 0; polls >= 0; polls--)
            {
                if (stepping && polls == 0)
                    keys.Add(Key.Backslash);
                state = new ConsoleKeyboard(keys.ToArray());
                object[] args = [false];
                var input = (Keys)poll.Invoke(engine, args)!;
                bool granted = (bool)args[0] || (bool)stepRequest.GetValue(engine)!;
                Assert.Equal(polls == 0, granted);
                if (!granted)
                    continue;
                Set("consoleStep", false);
                input |= (Keys)heldKeys.GetValue(engine)!;
                Set("consolePressedButtons", Keys.NONE);
                var expected = (direction ? x2 ? Keys.RIGHT : Keys.UP : Keys.NONE)
                    | (shoot ? Keys.SHOT : Keys.NONE) | (jump ? Keys.JUMP : Keys.NONE);
                Assert.Equal(expected, input);
                player.Tick(input);
            }

            Assert.Equal(age == secondTap, player.CommandDashSnapshot.Started);
            Assert.Equal(age >= secondTap && age < release, player.AirDashing);
            Assert.Equal(age == release, player.PressedJump);
            Assert.False(player.PressedShot);
            if (age != release)
                continue;
            var arm = player.NativeArmFiringState;
            Assert.True(arm.Active && arm.Air && !arm.Second && arm.PendingSelector != 0);
            Assert.Equal(!x2, arm.UpwardDash);
            Assert.Equal(x2 ? 41971 : 52703, (int)arm.Script);
            Assert.Equal(2, (int)arm.Remaining);
            Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);
            Assert.Equal(ArmorAirDashTests.Velocity(x2 ? 885 : 0, 1363), player.Velocity);
            // Capture deltas preserve the original fractions in the translated world.
            Assert.Equal(start + new Vector(FixedSingle.FromSubpixels(x2 ? 8960 : 0),
                FixedSingle.FromSubpixels(x2 ? -3729 : -21616)), player.Origin);
        }
        Assert.Equal(ArmorAirDashTests.Velocity(x2 ? 376 : 0, 1299), player.Velocity);
    }
}
