using System.IO.Compression;
using System.Runtime.InteropServices;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;

internal sealed record MovieSceneTraceSmoke(string Movie, string Output)
{
    // A hidden top-level HWND on the session desktop lets D3D9 select the
    // active adapter. It is never shown, even if a render loop is called.
    internal sealed class TraceWindow : Form
    {
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOOLWINDOW = 0x80, WS_VISIBLE = 0x10000000;
                var parameters = base.CreateParams;
                parameters.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                parameters.Style &= ~WS_VISIBLE;
                return parameters;
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            if (value)
                throw new InvalidOperationException("A movie trace must not display a window.");
            base.SetVisibleCore(false);
        }
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern uint GetErrorMode();

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern uint SetErrorMode(uint mode);

    public static MovieSceneTraceSmoke? Parse(string[] args)
    {
        const string source = "--trace-movie=";
        const string destination = "--trace-output=";
        string? movie = args.SingleOrDefault(a => a.StartsWith(source, StringComparison.Ordinal))?[source.Length..];
        string? output = args.SingleOrDefault(a => a.StartsWith(destination, StringComparison.Ordinal))?[destination.Length..];
        if (movie == null && output == null)
            return null;

        // Only this short-lived trace process changes its dialog policy.
        const uint SEM_FAILCRITICALERRORS = 1, SEM_NOGPFAULTERRORBOX = 2, SEM_NOOPENFILEERRORBOX = 0x8000;
        SetErrorMode(GetErrorMode() | SEM_FAILCRITICALERRORS | SEM_NOGPFAULTERRORBOX | SEM_NOOPENFILEERRORBOX);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        if (string.IsNullOrWhiteSpace(movie) || string.IsNullOrWhiteSpace(output) ||
            !(output.EndsWith(".jsonl", StringComparison.OrdinalIgnoreCase) ||
              output.EndsWith(".jsonl.gz", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Expected --trace-movie=<movie.bk2> --trace-output=<new.jsonl[.gz]>.");
        // The smoke host switches its working directory to the content root.
        // Resolve both paths now, while they still refer to the caller's directory.
        return new(Path.GetFullPath(movie), Path.GetFullPath(output));
    }

    private BizHawkStart? animationStart;
    private bool transferTiming;

    public void ResolveLevel(string[] args)
    {
        const string option = "--trace-levels=";
        bool route = args[0].StartsWith(option, StringComparison.Ordinal);
        bool observe = args.Contains("--trace-x2-animation");
        transferTiming = args.Contains("--trace-x1-transfers");
        if (!route && !observe && !transferTiming)
            return;
        // Stage routing is based exclusively on the same reviewed BK2 decoder
        // as the importer. File names, external captures and user settings play no role.
        var movie = Bk2MovieFile.Read(Movie);
        Console.WriteLine($"MovieStart={movie.Start}");
        var start = MovieSceneTrace.RequireStartup(movie);
        if (transferTiming && (start.Game != XSharp.Engine.Content.OriginalGame.X1 || !args.Contains("--original-object-slots")))
            throw new ArgumentException("Use --trace-x1-transfers with X1 and original object slots.");
        if (observe)
        {
            if (start.Game != XSharp.Engine.Content.OriginalGame.X2 || !args.Contains("--original-object-slots") ||
                args.Contains("--native-player-animation"))
                throw new ArgumentException("Use --trace-x2-animation with X2, original slots and the normal player controller.");
            animationStart = start;
        }
        if (!route)
            return;
        string stage = FormattableString.Invariant($"{start.Game}/{start.Stage:D2}");
        Console.WriteLine($"MovieStage={stage}");
        args[0] = Path.Combine(Path.GetFullPath(args[0][option.Length..]), stage + ".xlevel");
        if (args.Length > 1 && args[1] == "--trace-checkpoint")
        {
            args[1] = MovieSceneTrace.StartupCheckpoint(start).ToString(System.Globalization.CultureInfo.InvariantCulture);
            Console.WriteLine($"MovieCheckpoint={args[1]}");
        }
    }

    public int Run(BaseEngine engine)
    {
        CheckIsolation(engine);
        if (transferTiming && (engine.PlayerPhysics is not StrictMegaManXPhysicsProfile || !engine.UpdatePlayerPhysicsBeforeActors))
            throw new InvalidOperationException("Autonomous X1 transfers require x1-strict with player physics before actors.");
        if (File.Exists(Output))
            throw new IOException($"Refusing to replace an existing trace: {Output}");
        Directory.CreateDirectory(Path.GetDirectoryName(Output)!);
        string temp = Output + "." + Guid.NewGuid().ToString("N") + ".partial";
        int states;
        var file = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (file)
            {
                using var gzip = Output.EndsWith(".gz", StringComparison.OrdinalIgnoreCase)
                    ? new GZipStream(file, CompressionLevel.Fastest, leaveOpen: true) : null;
                PlayerWeaponController? observer = null;
                if (animationStart != null)
                {
                    observer = engine.Entities.OfType<PlayerWeaponController>().Single();
                    observer.StartMovieAnimationTrace(animationStart.LowRam.Span);
                }
                bool priorTransfers = engine.UseX1TransferTiming;
                try
                {
                    // Scope the setting to the replay process. Neither the caller's
                    // preferences nor a reference hold list participate in playback.
                    engine.UseX1TransferTiming = transferTiming;
                    states = MovieSceneTrace.Replay(engine, Movie, (Stream?)gzip ?? file, startupLimit: 1200);
                }
                finally
                {
                    engine.UseX1TransferTiming = priorTransfers;
                    observer?.StopMovieAnimationTrace();
                }
            }
            CheckIsolation(engine);
            File.Move(temp, Output);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }

        if (transferTiming)
            Console.WriteLine("X1TransferTiming=1");
        Console.WriteLine($"Diagnostic trace: {states} states including frame zero, partial import, " +
            $"no reference cadence, whole-scene coverage incomplete. {Output}");
        return 0;
    }

    private static void CheckIsolation(BaseEngine engine)
    {
        if (engine is not DX9Engine { Control: TraceWindow { Visible: false, ContainsFocus: false, ShowInTaskbar: false } })
            throw new InvalidOperationException("Movie replay requires a hidden, unfocused trace window.");
        for (int i = 0; i < 8; i++)
            if (engine.GetSoundChannelByIndex(i) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                throw new InvalidOperationException($"Movie replay requires output-only mute on sound channel {i}.");
    }
}
