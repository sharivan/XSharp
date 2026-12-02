using System.Dynamic;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Sound;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            string renderer = args.FirstOrDefault() ?? "dx9";
            Type type = renderer switch
            {
                "dx9" => typeof(DX9Engine),
                "dx11" => typeof(DX11Engine),
                "opengl" => typeof(OpenGLEngine),
                _ => throw new ArgumentException("Expected dx9, dx11 or opengl.")
            };
            Environment.CurrentDirectory = args.FirstOrDefault(a => a.StartsWith("--content-root=")) is { } content ? Path.GetFullPath(content[15..]) : AppContext.BaseDirectory;
            using var form = new Form { ClientSize = new Size(900, 720), ShowInTaskbar = args.Contains("--interactive") };
            dynamic init = new ExpandoObject();
            init.control = form;
            var level = LevelDefinition.FromResource("X1/Penguin", System.Reflection.Assembly.Load("XSharpDemo"), "XSharp.Demo.Assets.Levels.Penguin.xlevel");
            BaseEngine.Initialize(type, (object) init, new IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Objects.X1.X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule()
            }, new DemoGameManager("XSharp.ConsoleSmoke", level), engine => engine.ConsoleAutoConfig = false);
            for (int i = 0; i < 8; i++)
                ((NAudioSoundChannel) BaseEngine.Engine.GetSoundChannelByIndex(i)).Muted = true;
            for (int tick = 0; tick < 420; tick++)
                BaseEngine.RunSingleFrame();
            int result = ConsoleSmoke.Run(form, BaseEngine.Engine, args.Contains("--interactive"));
            Console.WriteLine("Console renderer: " + renderer);
            return result;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }
}
