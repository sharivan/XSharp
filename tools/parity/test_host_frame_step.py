"""R11. Probe host frame-step requests and the older raw Backslash hold independently."""
from pathlib import Path
import os
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents


CA = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/EngineConsoleTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Console/DebugBindings.cs",
    "XSharp/Engine/Console/EngineConsole.cs",
    "XSharp.Console/DeveloperConsole.cs",
    "XSharpShared/Engine/Consts.cs",
)
PROGRAM = r"""
using Moq;
using XSharp.Engine;
using XSharp.Engine.Input;
using System.Diagnostics;
""" + SYMBOL_CHECK + r"""
var fixture = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
foreach (string name in new[] { "default", "remap", "focus", "pause", "disabled", "legacy" })
{
    using var suite = (IDisposable)Activator.CreateInstance(fixture)!;
    var engine = (BaseEngine)fixture.GetField("engine", instance)!.GetValue(suite)!;
    var commands = fixture.GetMethod("ConsoleForTest", instance)!.Invoke(suite, null)!;
    var cls = commands.GetType();
    var keyboard = new Keyboard();
    FieldInfo Field(string id) => typeof(BaseEngine).GetField(id, instance)!;
    bool State(string id) => (bool)Field(id).GetValue(engine)!;
    Field("keyboard").SetValue(engine, keyboard);
    bool focused = true;
    Mock.Get(engine).Setup(x => x.IsFocused()).Returns(() => focused);
    var get = typeof(BaseEngine).GetMethod("HandleInput", instance)!;
    void Run(string text)
    {
        cls.GetMethod("Enqueue", new[] {typeof(string), typeof(bool)})!.Invoke(commands, new object[] { text, false });
        cls.GetMethod("Flush", Type.EmptyTypes)!.Invoke(commands, null);
    }
    string Read(params Key[] held)
    {
        keyboard.Held = held;
        object[] args = [false];
        get.Invoke(engine, args);
        bool step = State("consoleStep");
        string result = $"{((bool)args[0]?1:0)}{(step?1:0)}{(State("frameAdvance")?1:0)}" +
            $"{(State("wasPressingNextFrame")?1:0)}{((long)Field("frameAdvanceStartTime").GetValue(engine)!>0?1:0)}";
        // The OnFrame loop consumes this request before its next input poll.
        Field("consoleStep").SetValue(engine, false);
        return result;
    }
    var records = new List<string> { name };
    void Tick(params Key[] keys) => records.Add(Read(keys));
    Tick(Key.Pause);
    Tick();
    Key key = Key.Backslash;
    if (name is "disabled" or "remap") Run("unbind \"|\"");
    if (name == "remap")
    {
        Run("bind f6 host_framestep");
        Tick(Key.Backslash);
        Tick();
        key = Key.F6;
    }
    if (name == "legacy") cls.GetMethod("RemoveBinding")!.Invoke(commands, new object[] { "Backslash" });
    Tick(key);
    if (name is "default" or "remap")
    {
        int pulses = 0;
        for (int i = 0; i < 80; i++)
            if (Read(key)[..2] != "00") pulses++;
        records.Add(pulses.ToString());
        var timer = Stopwatch.StartNew();
        while (timer.ElapsedMilliseconds <= 1100)
            System.Threading.Thread.Sleep(20);
        Tick(key);
        Tick(key);
    }
    if (name == "focus")
    {
        focused = false;
        Tick(key);
        focused = true;
        Tick(key);
        Tick(key);
    }
    if (name == "pause")
    {
        Tick(key, Key.Pause);
        Tick(key, Key.Pause);
        Tick(key);
    }
    if (name == "legacy")
    {
        Field("frameAdvanceStartTime").SetValue(engine, DateTimeOffset.Now.ToUnixTimeMilliseconds()-2000L);
        Tick(key);
        Tick(key);
    }
    Tick();
    Tick(key);
    Tick();
    Console.WriteLine(string.Join(" ",records));
}

public sealed class Keyboard : IKeyboard, IKeyboardState
{
    public Key[] Held = [];
    public void Poll() {}
    public IKeyboardState GetCurrentState() => this;
    public bool IsPressed(Key key) => Held.Contains(key);
    public void Dispose() {}
}
"""


def observe(directory, revision):
    build = Path(directory).resolve(strict=True)
    return run_control(build, PROGRAM, documents(build, SOURCES, revision=revision), moq=True)


# Each poll encodes nextFrame, consoleStep, frameAdvance, the raw key latch and a nonzero raw timestamp.
# Standalone integers after the first step count any additional grants across the 80 immediate polls.
SEQUENCES = [
    "default 00100 00100 01100 0 00100 00100 00100 01100 00100",
    "remap 00100 00100 00100 00100 01100 0 00100 00100 00100 01100 00100",
    "focus 00100 00100 01100 00100 01100 00100 00100 01100 00100",
    "pause 00100 00100 01100 10000 10000 10000 10000 01100 00100",
    "disabled 00100 00100 00100 00100 00100 00100",
    "legacy 00100 00100 10111 10111 10111 00101 10111 00101",
]


class FrameStep(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Supply b278f85d .NET 9 test output")
    def test_bound_held_remapped_and_raw_keys_b278f85d(self):
        self.assertEqual(list(observe(os.environ["XSHARP_TEST_B2_BUILD"], B2)), SEQUENCES)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply ca446c28 .NET 9 test output")
    def test_bound_held_remapped_and_raw_keys_ca446c28(self):
        self.assertEqual(list(observe(os.environ["XSHARP_TEST_CA_BUILD"], CA)), SEQUENCES)


if __name__ == "__main__":
    unittest.main()
