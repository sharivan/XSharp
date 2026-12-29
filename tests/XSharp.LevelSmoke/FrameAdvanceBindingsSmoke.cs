using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Input;

internal static class FrameAdvanceBindingsSmoke
{
    private sealed class Keyboard : IKeyboard, IKeyboardState
    {
        internal Key[] Held = [];
        public void Poll() { }
        public IKeyboardState GetCurrentState() => this;
        public bool IsPressed(Key key) => Held.Contains(key);
        public void Dispose() { }
    }
    internal static int Run(BaseEngine engine, Action<bool> readKeyboard)
    {
        var field = typeof(BaseEngine).GetField("keyboard", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var start = typeof(BaseEngine).GetField("frameAdvanceStartTime", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var original = field.GetValue(engine);
        var keyboard = new Keyboard();
        int checks = 0;
        void Tick(long expected, params Key[] keys)
        {
            keyboard.Held = keys;
            BaseEngine.RunSingleFrame();
            if (engine.FrameCounter != expected)
                throw new InvalidOperationException($"Frame advance expected {expected}, got {engine.FrameCounter} ({string.Join(',', keys)}).");
            checks++;
        }
        try
        {
            field.SetValue(engine, keyboard); readKeyboard(true);
            long frame = engine.FrameCounter;
            Tick(frame, Key.Pause);
            for (int i = 0; i < 80; i++) Tick(frame, Key.Pause);
            Tick(frame);
            Tick(++frame, Key.Backslash);
            start.SetValue(engine, Environment.TickCount64 - 500);
            Tick(++frame, Key.Backslash);
            Tick(++frame, Key.Backslash);
            Tick(frame);
            engine.Console.Enqueue("unbind \"|\"; bind f6 host_framestep"); engine.Console.Flush();
            Tick(frame, Key.Backslash); Tick(frame);
            Tick(++frame, Key.F6);
            start.SetValue(engine, Environment.TickCount64 - 500);
            Tick(++frame, Key.F6);
            Tick(frame);
            Tick(++frame, Key.Pause); Tick(++frame);
            if (engine.Paused) throw new InvalidOperationException("Frame advance opened the game pause menu.");
            Console.WriteLine(JsonSerializer.Serialize(new { frameAdvanceBindings = true, checks,
                singleStep = true, holdToRun = true, rebind = true, gamePauseIndependent = true, muted = true }));
            return 0;
        }
        finally { readKeyboard(false); field.SetValue(engine, original); }
    }
}
