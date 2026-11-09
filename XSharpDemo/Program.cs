using SharpDX.Windows;
using System.Dynamic;
using XSharp.Engine;
using static XSharp.Engine.Consts;

namespace XSharp;

internal static class Program
{
    static private void Form_Load(object sender, EventArgs e)
    {
        if (BaseEngine.Engine is SdlEngine renderer)
            renderer.LoadConfig();
        else
            DX9Engine.Engine.LoadConfig();
    }

    static private void Form_Resize(object sender, EventArgs e)
    {
        //if (engine != null)
        //    engine.UpdateScale();
    }

    static private void Form_Closing(object sender, EventArgs e)
    {
        if (BaseEngine.Engine is SdlEngine renderer)
            renderer.SaveConfig();
        else
            DX9Engine.Engine.SaveConfig();
        BaseEngine.DisposeEngine();
    }

    /// <summary>
    /// Ponto de entrada principal para o aplicativo.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        var form = new RenderForm("X#")
        {
            StartPosition = FormStartPosition.Manual,
            ClientSize = new Size((int) DEFAULT_CLIENT_WIDTH, (int) DEFAULT_CLIENT_HEIGHT)
        };

        form.Load += new EventHandler(Form_Load);
        form.Resize += new EventHandler(Form_Resize);
        form.FormClosing += new FormClosingEventHandler(Form_Closing);

        dynamic initializers = new ExpandoObject();
        initializers.control = form;

        try
        {
            string renderer = args.FirstOrDefault(argument => argument.StartsWith("--renderer=", StringComparison.OrdinalIgnoreCase))?[11..]
                ?? Environment.GetEnvironmentVariable("XSHARP_RENDERER") ?? "dx9";
            Type engineType = renderer.ToLowerInvariant() switch
            {
                "dx9" => typeof(DX9Engine),
                "dx11" => typeof(DX11Engine),
                "opengl" => typeof(OpenGLEngine),
                _ => throw new ArgumentException($"Unknown renderer '{renderer}'. Expected dx9, dx11 or opengl.")
            };
            BaseEngine.Initialize(engineType, initializers, new XSharp.Engine.Content.IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(),
                new XSharp.Objects.X1.X1ObjectsModule(),
                new XSharp.Objects.X2.X2ObjectsModule(),
                new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true },
                new XSharp.Enemies.X3.X3EnemiesModule(),
                new XSharp.Gameplay.X2.X2GameplayModule(),
                new XSharp.Bosses.X1.X1BossesModule()
            });
            BaseEngine.Run();
        }
#if !DEBUG
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
            Console.WriteLine(e.StackTrace);
        }
#endif
        finally
        {
            BaseEngine.DisposeEngine();
        }
    }
}
